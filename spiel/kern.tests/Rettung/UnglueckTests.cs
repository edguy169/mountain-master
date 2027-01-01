using System.Text.Json;
using MountainMaster.Kern;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Gefahren;
using MountainMaster.Kern.Notfall;
using MountainMaster.Kern.Welt;
using MountainMaster.Tests.Entscheiden;

namespace MountainMaster.Tests.Rettung;

/// <summary>RETTUNG Punkt 5: Nach Lawine, Spaltensturz und Absturz eines Partners entscheidet der Spieler, dann erst geschieht es.</summary>
public static class UnglueckTests
{
    private const string Westflanke = "MM_NEU_EIGER_ABSTIEG";
    private static Wand Am(long saat, int leute, Spielweise weise) { var l = Wand.Stelle(Ort.Eiger, Westflanke, 1985, saat, leute, true, (_, w) => w.Stellen.Count / 2, weise: weise, monat: 7); return l; }
    /// <summary>Der Letzte der Gruppe liegt unter dem Schnee.</summary>
    private static void Begrabe(Wand l, Verschuettung lage) => Begrabe(l.Gruppe, lage);
    internal static void Begrabe(Berggruppe g, Verschuettung lage)
    {
        var u = new Unglueck { Art = Unglueckart.Lawine }; var liste = typeof(Unglueck).GetProperty("Opfer", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!.GetValue(u)!; liste.GetType().GetMethod("Add")!.Invoke(liste, new object[] { (g.Leute[^1].Nummer, lage, Unfallfolge.Heil, false) }); Wand.Setze(g, "Unglueck", u);
    }

    /// <summary>Einer unter dem Schnee, einmal mit einem Helfer, einmal mit vier. Gerechnet wird nach P72, und was der Spieler tut, zählt.</summary>
    [Pruefung("test")]
    public static void Verschuettet_mit_einem_und_mit_vier_Helfern()
    {
        const int N = 4; var lebt = new Dictionary<(int, Nothandlung?), double>(); var dauer = new Dictionary<(int, Nothandlung?), double>();
        foreach (int helfer in new[] { 1, 4 }) foreach (Nothandlung? will in new Nothandlung?[] { null, Nothandlung.Graben, Nothandlung.ErstSchauen, Nothandlung.HilfeRufen, Nothandlung.InSicherheit })
        {
            int n = 0; double h = 0; using var l = Am(9, helfer + 1, will is null ? Spielweise.Ueberspringen : Spielweise.Selbst); if (l.Tour.Frage is { } vorher) l.Tour.Antworte(vorher.Rat.Nr); string stand = JsonSerializer.Serialize(l.Kern.Speicherstand());
            for (int i = 0; i < N; i++)
            {
                using var x = Neu(l, stand, i); Begrabe(x, i % 2 == 0 ? Verschuettung.Flach : Verschuettung.Tief); var ab = x.Gruppe.Jetzt; var m = x.Gruppe.Leute[^1]; x.Tour.Schritt();
                if (will is { } w) { Ist.Wahr(x.Tour.Notfrage is { } q && ReferenceEquals(q.Opfer, m) && m.Lebt, "erst die Frage"); Ist.Gleich(0, x.Hat("berg.graben") + x.Hat("berg.ausgegraben") + x.Hat("berg.tot"), "vor der Antwort geschieht nichts"); Ist.Gleich(ab, x.Gruppe.Jetzt, "die Uhr steht"); int nr = x.Tour.Notfrage!.Moeglich.ToList().FindIndex(o => o.Was == w); x.Tour.AntworteNotfall(nr); x.Tour.Schritt(); } else Ist.Wahr(x.Tour.Notfrage is null, "beim Überspringen entscheidet die Figur");
                if (m.Lebt) n++; h += (x.Gruppe.Jetzt - ab).TotalMinutes; Ist.Gleich(m.Lebt ? 0 : 1, x.Hat("berg.tot"), "das Ergebnis steht da");
            }
            lebt[(helfer, will)] = 100.0 * n / N; dauer[(helfer, will)] = h / N; Console.WriteLine($"       {helfer} Helfer, {will?.ToString() ?? "Figur"}: {lebt[(helfer, will)]:0} % leben, {dauer[(helfer, will)]:0} Minuten");
        }
        foreach (int k in new[] { 1, 4 }) { Ist.Wahr(Math.Abs(dauer[(k, null)] - dauer[(k, Nothandlung.Graben)]) < 1, "die Figur gräbt sofort"); Ist.Wahr(Math.Abs(dauer[(k, Nothandlung.ErstSchauen)] - dauer[(k, Nothandlung.Graben)] - 5) < 1, "wer erst schaut, fängt fünf Minuten später an"); Ist.Wahr(k == 1 ? dauer[(k, Nothandlung.InSicherheit)] < 1 : dauer[(k, Nothandlung.InSicherheit)] > 5, "wer sich in Sicherheit bringt, gräbt nicht, die anderen entscheiden für sich"); } Ist.Wahr(dauer[(4, Nothandlung.Graben)] < dauer[(1, Nothandlung.Graben)], "vier sind schneller");
        // Wie viele es überleben, viele Male mit denselben Regeln: flach und tief, ohne Suchgerät
        using var s = Am(9, 5, Spielweise.Ueberspringen); var u = s.Kern.Unterwegs; var g = s.Gruppe.Leute.Select(m => m.Geher).ToArray(); var w0 = new Zufall("graben"); double Quote(int helfer, double erst, Verschuettung lage) { int ok = 0; for (int i = 0; i < 4000; i++) { double min = erst; if (u.Grabe(g[4], lage, Unfallfolge.Heil, g.Take(helfer).ToList(), w0, ref min).Folge != Unfallfolge.Tot) ok++; } return ok / 40.0; }
        foreach (var lage in new[] { Verschuettung.Flach, Verschuettung.Tief }) { double eins = Quote(1, 0, lage), vier = Quote(4, 0, lage), spaeter = Quote(4, 5, lage), keiner = Quote(0, 0, lage); Console.WriteLine($"       {lage}: ein Helfer {eins:0} %, vier {vier:0} %, vier nach fünf Minuten {spaeter:0} %, keiner {keiner:0} %"); Ist.Wahr(vier >= eins && spaeter <= vier + 1.5 && keiner <= eins, "mehr Helfer retten mehr, Warten kostet"); }
    }
    private static Wand Neu(Wand l, string stand, int saat)
    {
        var k = KletterHilfe.Neu(1); k.Uebernehme(JsonSerializer.Deserialize<Spielstand>(stand)!); for (int i = 0; i <= saat; i++) k.Wuerfel.Random(); var t = k.Bergtour!; t.Spielweise = l.Tour.Spielweise; return new(k, t, t.Gruppen[0]);
    }

    /// <summary>Die Frage steht im Spielstand. Nach dem Laden kommt genau sie wieder.</summary>
    [Pruefung("test")]
    public static void Die_Frage_uebersteht_das_Speichern()
    {
        using var l = Am(9, 3, Spielweise.Selbst); if (l.Tour.Frage is { } f) l.Tour.Antworte(f.Rat.Nr); Begrabe(l, Verschuettung.Flach); l.Tour.Schritt(); Ist.Wahr(l.Tour.Notfrage is not null, "Frage"); string text = JsonSerializer.Serialize(l.Kern.Speicherstand()); var b = KletterHilfe.Neu(1); b.Uebernehme(JsonSerializer.Deserialize<Spielstand>(text)!); var t = b.Bergtour!; if (t.Notfrage is null) t.Schritt();
        Ist.Wahr(t.Notfrage is { } q && q.Moeglich.Select(m => m.Was).SequenceEqual(l.Tour.Notfrage!.Moeglich.Select(m => m.Was)), "dieselbe Frage"); t.AntworteNotfall(0); t.Schritt(); l.Tour.AntworteNotfall(0); l.Tour.Schritt(); Ist.Gleich(l.Gruppe.Leute[^1].Lebt, t.Gruppen[0].Leute[^1].Lebt, "und dasselbe Ergebnis"); Ist.Gleich(l.Gruppe.Jetzt, t.Gruppen[0].Jetzt, "zur selben Zeit"); b.Dispose();
    }

    /// <summary>Eine echte Lawine, die jemanden erfasst: Solange niemand entschieden hat, liegt er da. Ist niemand mehr auf den Beinen, wird sofort gerechnet.</summary>
    [Pruefung("test")]
    public static void Eine_echte_Lawine_wartet_auf_die_Antwort()
    {
        int offen = 0, sofort = 0; using var l = Am(9, 4, Spielweise.Ueberspringen); var u = l.Kern.Unterwegs; var leute = l.Gruppe.Leute.Select(m => m.Geher).ToArray(); int feld = Enumerable.Range(0, l.G.N).First(f => l.G.LawinenWand[f] == 0 && l.G.Steil[f] is > 25 and < 40); var tag = DateOnly.FromDateTime(l.Gruppe.Jetzt);
        for (int i = 0; i < 1200; i++) { var w = new Zufall("lawine" + i); u.GrabenOffen = i % 2 == 0; var e = u.VonLawineErfasst(leute, feld, tag, 12, w); u.GrabenOffen = false; foreach (var x in e.Stuecke.SelectMany(s => s.Unfaelle)) if (x.Offen) { offen++; Ist.Wahr(x.Lage >= Verschuettung.Flach && x.Folge != Unfallfolge.Tot && x.Retter is null, "er lebt noch, und keiner hat gegraben"); } else if (x.Lage >= Verschuettung.Flach) sofort++; }
        Console.WriteLine($"       {offen} warten auf eine Entscheidung, {sofort} waren sofort entschieden"); Ist.Wahr(offen > 30 && sofort > 30, "beides kommt vor");
    }
}
