using System.Collections;
using System.Diagnostics;
using System.Globalization;
using System.Reflection;
using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Welt;
using static MountainMaster.Tests.KoerperHilfe;

namespace MountainMaster.Tests;

/// <summary>S3b: Spielstand, Zeit, Dateizugriffe und Texte des Körpers.</summary>
public static class KoerperStandTests
{
    /// <summary>Alles, was im Körper steht, auch das Interne. Kommt ein Feld dazu und wird nicht gespeichert, fällt es hier auf.</summary>
    private static string Bild(object o)
    {
        var l = new List<string>();
        foreach (var p in o.GetType().GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic).Where(p => p.GetIndexParameters().Length == 0 && p.Name is not ("Wer" or "RastStunden" or "Regeln" or "Merkmale" or "EqualityContract")))
            l.Add(p.Name + "=" + Wert(p.GetValue(o)));
        return string.Join(";", l);
        static string Wert(object? w) => w switch { null => "-", string s => s, IEnumerable e => "[" + string.Join(",", e.Cast<object>().Select(Wert)) + "]", Leiden or Sauerstoff => "{" + Bild(w) + "}", IFormattable f => f.ToString(null, CultureInfo.InvariantCulture), _ => w.ToString() ?? "-" };
    }

    [Pruefung]
    public static void Der_Koerper_kommt_nach_dem_Laden_genau_so_zurueck()
    {
        var kern = KletterHilfe.Neu(5);
        var a = Teams.Mitkletterer(kern.Anlage, kern.Kartei, kern.Wuerfel, 40);
        Ist.Wahr(kern.Speicherstand().Stand[Spielkern.KoerperImStand] is null, "Gesunde stehen nicht im Spielstand");
        Tag(kern, kern.Kartei.Alle.Select(k => k.Nummer).ToArray(), 6, new Wetter(kern.Daten!["wetter"], 3), 7900, true);
        foreach (var k in kern.Kartei.Alle.Take(5)) { kern.Koerperregeln.Verletze(kern.Koerper(k.Nummer), Zustandsart.Beinbruch, Stufe.Schwer); kern.Koerper(k.Nummer).Sauerstoff.Lade(7); }
        var stand = JsonNode.Parse(kern.Speicherstand().Stand.ToJsonString())!.AsObject();
        var neu = KletterHilfe.Neu(1);
        neu.Uebernehme(Spielstand.Von(kern.Wuerfel, stand));
        foreach (var k in kern.Kartei.Alle) Ist.Gleich(Bild(kern.Koerper(k.Nummer)), Bild(neu.Koerper(k.Nummer)), $"Körper von {k.Name}");
        // Von da an geht es gleich weiter
        Tag(kern, kern.Kartei.Alle.Select(k => k.Nummer).ToArray(), 2, new Wetter(kern.Daten!["wetter"], 3), 7000, true); Tag(neu, kern.Kartei.Alle.Select(k => k.Nummer).ToArray(), 2, new Wetter(kern.Daten!["wetter"], 3), 7000, true);
        foreach (var k in kern.Kartei.Alle) Ist.Gleich(Bild(kern.Koerper(k.Nummer)), Bild(neu.Koerper(k.Nummer)), $"Körper von {k.Name} zwei Tage später");
        neu.Uebernehme(Spielstand.Von(kern.Wuerfel, new JsonObject { ["kletterer"] = stand["kletterer"]!.DeepClone() }));
        Nah(100, neu.Koerper(kern.Kartei.Alle[0].Nummer).Energie, 0, "ein älterer Spielstand ohne Körper lädt, alle sind gesund");
        stand["koerper"]!.AsObject().First().Value!["leiden"] = new JsonArray((JsonNode)new JsonArray("Unsinn", 1));
        Ist.Wirft<SpielstandException>(() => neu.Uebernehme(Spielstand.Von(kern.Wuerfel, stand)), "ein kaputter Eintrag wird gemeldet");
    }

    /// <summary>Tage am Berg: acht Stunden in Stücken von zwölf Minuten, drei Pausen, eine Nacht und der Abschluss.</summary>
    private static void Tag(Spielkern kern, int[] leute, int tage, Wetter w, double hoehe, bool gefahr)
    {
        var regeln = kern.Koerperregeln; var r = new Zufall(8); var m = new List<Koerpermeldung>();
        for (int d = 0; d < tage; d++)
        {
            var tag = new DateOnly(1966, 7, 20).AddDays(d);
            var luft = Enumerable.Range(0, 3).Select(s => { var x = w.Schritt("BERNESE_ALPS", hoehe, tag, s); return new Umgebung(tag, hoehe, x.Grad, x.Gefuehlt); }).ToArray();
            foreach (int nr in leute)
            {
                var k = kern.Koerper(nr);
                for (int i = 0; i < 40; i++)
                    regeln.Bewege(k, new Stueck { Kletterer = nr, Tag = tag, Uhr = 6, Stunden = .2, FeldVon = i, FeldBis = i + 1, HoeheVon = hoehe, HoeheBis = hoehe + 30, Art = i % 3 == 0 ? Stueckart.Gehen : Stueckart.Klettern, Gesichert = true, LastAnteil = .4, StehtStunden = .08,
                        Unfaelle = gefahr && r.Random() < .002 ? new[] { new Unfall(Unfallursache.Steinschlag, Unfallfolge.Leicht, 0, true) } : Array.Empty<Unfall>() }, luft[1], r, m);
                for (int p = 0; p < 3; p++) regeln.Raste(k, 1, new Rastplatz(Platzart.OhneSchutz), luft[2], r, m);
                regeln.Schlafe(k, 8, new Rastplatz(Platzart.Zelt), luft[0], r, m);
                regeln.Tagesende(k, new Tageslage(tag, hoehe, Bergtag: true), r, m);
            }
        }
    }

    [Pruefung]
    public static void Ein_Tag_am_Eiger_fuer_2_20_und_100_Leute()
    {
        var kern = KletterHilfe.Neu(5);
        Teams.Mitkletterer(kern.Anlage, kern.Kartei, kern.Wuerfel, 100);
        var nummern = kern.Kartei.Alle.Select(k => k.Nummer).ToArray();
        var w = new Wetter(kern.Daten!["wetter"], 3);
        Tag(kern, nummern, 30, w, 3500, false);        // warm laufen
        long gelesen = Dateizugriff.Gelesen, geschrieben = Dateizugriff.Geschrieben;
        double Miss(int n)
        {
            double beste = double.MaxValue;
            for (int i = 0; i < 5; i++) { var u = Stopwatch.StartNew(); Tag(kern, nummern[..n], 20, w, 3500, false); beste = Math.Min(beste, u.Elapsed.TotalSeconds / 20); }
            return beste;
        }
        double a = Miss(2), b = Miss(20), c = Miss(100);
        Console.WriteLine($"       Ein Tag für den Körper: 2 Leute {a * 1000:0.000} ms, 20 Leute {b * 1000:0.000} ms, 100 Leute {c * 1000:0.000} ms");
        Ist.Wahr(c < b * 5 * 1.6 + .0005, "die Zeit wächst nur mit der Zahl der Leute"); Ist.Wahr(c < .05, "100 Leute unter 0,05 s");
        Ist.Gleich(gelesen, Dateizugriff.Gelesen, "keine Datei gelesen"); Ist.Gleich(geschrieben, Dateizugriff.Geschrieben, "keine Datei geschrieben");
        Ist.Wahr(kern.Kartei.Alle.All(k => !kern.Koerper(k.Nummer).Tot), "alle leben noch, gemessen wurde also wirklich gerechnet");
        // Der Spielstand hängt an der Zahl der Leute, nicht an der Zahl der Tage
        int Groesse() => kern.Speicherstand().Stand[Spielkern.KoerperImStand]?.ToJsonString().Length ?? 0;
        Tag(kern, nummern, 200, w, 3500, false); int vor = Groesse(); Tag(kern, nummern, 400, w, 3500, false); int nach = Groesse();
        Console.WriteLine($"       Spielstand für 100 Körper: nach 200 Tagen {vor / 1024.0:0.0} KB, nach 600 Tagen {nach / 1024.0:0.0} KB");
        Ist.Wahr(nach < vor * 1.3, "der Spielstand wächst nicht mit den Tagen");
        Ist.Wahr(nach < 100 * 1200, "je Körper höchstens 1,2 KB");
    }

    [Pruefung]
    public static void Alle_Texte_des_Koerpers_gibt_es_in_beiden_Sprachen()
    {
        var kern = KletterHilfe.Kern; var t = kern.Texte;
        var s = Enum.GetValues<Zustandsart>().Select(Koerpertexte.Schluessel).Concat(Enum.GetValues<Stufe>().Select(Koerpertexte.Schluessel)).Concat(Enum.GetValues<Todesursache>().Select(Koerpertexte.Schluessel))
            .Concat(Enum.GetValues<Koerperereignis>().Select(e => new Koerpermeldung(1, e).Text)).ToList();
        Ist.Gleich("koerper.zustand_offene_wunde", Koerpertexte.Schluessel(Zustandsart.OffeneWunde), "die Reihenfolge stimmt"); Ist.Gleich("koerper.zustand_herzinfarkt", Koerpertexte.Schluessel(Zustandsart.Herzinfarkt), "bis zum Ende"); Ist.Gleich("koerper.tod_verletzung", Koerpertexte.Schluessel(Todesursache.Verletzung), "auch hier");
        foreach (string k in s) Ist.Wahr(t.Schluessel.Contains(k), "Text fehlt: " + k);
    }
}
