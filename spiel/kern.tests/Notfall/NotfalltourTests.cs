using MountainMaster.Kern;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Notfall;
using MountainMaster.Kern.Welt;
using MountainMaster.Tests.Bewegung;
using MountainMaster.Tests.Entscheiden;
using MountainMaster.Tests.Welt;

namespace MountainMaster.Tests.Notfall;

/// <summary>S4.4: ganze Touren, auf denen etwas passiert ist. Keine endet mehr mit "braucht Hilfe".</summary>
public static class NotfalltourTests
{
    internal const string Nordwand = "ROUTE_EIGER_NORTH_FACE_HECKMAIR_ROUTE_1938_ROUTE", Westflanke = "MM_NEU_EIGER_ABSTIEG";
    internal sealed record Lage(Spielkern Kern, Bergtour Tour, Berggruppe Gruppe) : IDisposable { public Gelaende G => Kern.Gelaende!; public void Dispose() => Kern.Dispose(); public int Hat(string k) => Tour.Ereignisse.Count(e => e.Kennung == k) + Tour.Notmeldungen.Count(e => e.Schluessel == k); }

    /// <summary>Eine Gruppe am Eiger, die schon ein Stück oben ist. Danach kann man jemandem etwas zustoßen lassen.</summary>
    /// <param name="stelle">Anteil des Wegs, 0 bis 1.</param>
    internal static Lage Eiger(long saat, int leute, int jahr = 1966, string auf = Westflanke, double stelle = .5, int koennen = 7, Spielweise weise = Spielweise.Ueberspringen, bool schoen = true, Naehe naehe = Naehe.Team, bool funk = false)
    {
        var k = KletterHilfe.Neu(saat); Ist.Wahr(k.Betrete(Ort.Eiger).Ok, "Gegend"); k.BaueWelt(jahr, saat); var g = k.Gelaende!; var tag = new DateTime(jahr, 7, 5).AddDays(saat % 30); while (schoen && !Enumerable.Range(0, 3).All(i => Wetter.GuterTag(k.Welt!.Wetter.Tag(k.Welt.Zone, 3900, DateOnly.FromDateTime(tag.AddDays(i)))))) tag = tag.AddDays(1);
        var t = k.NeueTour(new Tourverlauf { Gegend = Ort.Eiger, Beginn = DateOnly.FromDateTime(tag), BeginnUhr = 5, Ausgangspunkt = g.Route(auf)!.Felder[auf == Westflanke ? ^1 : 0] }); t.Spielweise = weise;
        var weg = auf == Westflanke ? Weg.Ueber(g, g.Route(auf)!.Felder[0] is var a && g.Z[a] > g.Z[g.Route(auf)!.Felder[^1]] ? g.Route(auf)!.Felder.Reverse().ToArray() : g.Route(auf)!.Felder, k.Unterwegs.Regeln, k.Welt!.Jahr.Steht, auf) : Weg.Auf(g, g.Route(auf)!, k.Unterwegs.Regeln, false, k.Welt!.Jahr.Steht);
        var gr = new Berggruppe { Auf = weg, Ab = weg.Zurueck(), Beginn = tag.AddHours(5), Funk = funk };
        for (int i = 0; i < leute; i++)
        {
            var p = k.NeuerKletterer(new Vorlage(Schwerpunkt.EisMixed, (Vorlagenstufe)koennen), jahr).Fertig(k.Kartei, k.Wuerfel); p.Eigenschaften.Clear(); var m = k.Mitglied(p.Nummer, Ausstattung.Neueste(k.Welt.Jahr, Teil.Seil, Teil.Steigeisen, Teil.Pickel, Teil.Eisgeraete, Teil.Helm, Teil.Felssicherung, "biwaksack", "schlafsack"), 7.5);
            gr.Leute.Add(new Mitglied(m.Geher, Wesen.Keines) { Karte = m.Karte, Blick = m.Blick, Ziel = Zielgewicht.Normal, Rationen = 4, Spieler = i == 0 && weise != Spielweise.Ueberspringen, Steht = _ => naehe });
        }
        t.Beginne(gr); int bis = (int)(stelle * gr.Auf.Stellen.Count); while (gr.Stelle < bis && !gr.Abwaerts && (t.Frage is { } f ? Antwort(f) : t.Schritt() || t.Frage is not null)) { } t.Ereignisse.Clear(); return new(k, t, gr);
        bool Antwort(Spielerfrage f) { t.Antworte(f.Rat.Nr); return true; }
    }
    internal static void Bricht(Lage l, int wer, Stufe s = Stufe.Schwer, Zustandsart art = Zustandsart.Beinbruch) => l.Kern.Koerperregeln.Verletze(l.Gruppe.Leute[wer].Koerper, art, s);
    internal static void Laufe(Lage l, int hoechstens = 6000) { int n = 0; while (l.Tour.Schritt()) Ist.Wahr(++n < hoechstens, "hört nicht auf: " + string.Join(", ", l.Tour.Gruppen.Select(g => $"{g.Stand} {g.Jetzt:dd.MM. HH:mm} Stelle {g.Stelle} Not {g.Not?.Art} {g.Not?.Unterwegs}"))); }
    internal static string Kurz(Lage l) => string.Join(" | ", l.Tour.Gruppen.Select(g => $"{g.Stand} {(g.Jetzt - l.Gruppe.Beginn).TotalHours:0} h, {string.Join("", g.Leute.Select(m => m.Lebt ? "o" : "x"))}")) + " :: " + string.Join(" ", l.Tour.Ereignisse.Where(e => e.Art.Gruppe == Ereignisgruppe.Not || e.Kennung is "berg.umkehr" or "berg.besser" or "berg.funk_stumm").Select(e => (T: e.Tag.DayNumber * 24 + e.Uhr, K: e.Kennung[5..])).Concat(l.Tour.Notmeldungen.Select(e => (T: e.Tag.DayNumber * 24 + e.Uhr, K: e.Schluessel[8..]))).OrderBy(e => e.T).Select(e => $"{e.T - (l.Gruppe.Beginn.Date - DateTime.MinValue).TotalHours:0}h:{e.K}"));

    [Pruefung("test")]
    public static void Probe()
    {
        foreach (int jahr in new[] { 1966, 1985 }) foreach (int leute in new[] { 1, 2, 3, 5 }) foreach (var (auf, st) in new[] { (Westflanke, .5), (Nordwand, .5) })
        {
            using var l = Eiger(leute + jahr + 3, leute, jahr, auf, st, auf == Nordwand ? 8 : 7); Bricht(l, leute - 1, Stufe.SehrSchwer); Console.WriteLine($"-- {jahr} {leute} Leute {(auf == Nordwand ? "Nordwand" : "Westflanke")} {l.G.Z[l.Gruppe.Feld]:0} m"); try { Laufe(l); } catch (PruefungFehlt e) { Console.WriteLine("!! " + e.Message); } Console.WriteLine("   " + Kurz(l)); Console.WriteLine("   Einsätze: " + string.Join(", ", l.Kern.Einsaetze.Select(e => $"{e.Stufe} {e.Fluege} Flüge {e.KostenM:0} M gerettet {e.Gerettet}")));
        }
    }
}
