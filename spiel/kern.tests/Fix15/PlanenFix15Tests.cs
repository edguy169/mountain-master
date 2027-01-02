using System.Text.Json.Nodes;
using MountainMaster.Kern.Seiten;
using MountainMaster.Tests.Rettung;
using static MountainMaster.Tests.Fix14.Notprobe14;

namespace MountainMaster.Tests.Fix15;

/// <summary>FIX-15 Teil B, Planen in der Gruppe (Funde 2 und 5).</summary>
public static class PlanenFix15Tests
{
    private static readonly Spieltest.Plan Nose = new("massiv_09_yosemite", Spieltest.ElCap, "Nose", 1975, 8, "Alpine style", false, 3, "Strong");
    private static void Stelle(GanzeTour t) { Spieltest.Stufe = "Strong"; try { Spieltest.StelleEin(t, Nose); } finally { Spieltest.Stufe = null; } t.Klick("los"); }

    /// <summary>Fund 2: Wem die Idee nicht passt, der schlägt seinen Weg vor. Der Spieler kann ihn nehmen, auch nach dem Laden. Wer nichts ändert, geht los wie bisher.</summary>
    [Pruefung]
    public static void Die_Begleiter_machen_einen_Gegenvorschlag()
    {
        int gegen = 0, genommen = 0;
        for (int nr = 1; nr <= 4 && gegen < 2; nr++)
        {
            using var t = new GanzeTour(nr); Stelle(t); if (Hier(t) != "frage") continue;
            var antworten = t.Werte["antworten"]!.AsArray().Select(a => a!.GetValue<string>()).ToArray(); if (antworten.Length < 3) continue;
            gegen++; Console.WriteLine($"       {string.Join(" / ", antworten)}"); Ist.Wahr(antworten[1].Contains("Triple Direct", StringComparison.Ordinal), "der Vorschlag nennt den Weg");
            t.Lade(); Ist.Folge(antworten, t.Werte["antworten"]!.AsArray().Select(a => a!.GetValue<string>()).ToArray(), "nach dem Laden dieselben Antworten");
            t.Klick("antwort", ("nr", gegen == 1 ? 1 : 0));
            if (gegen == 1) { Ist.Gleich(Seitennamen.Packliste, Hier(t), "für den neuen Weg wird neu angesehen, was mitkommt"); t.Klick("los"); if (Hier(t) == "frage") t.Klick("antwort", ("nr", 0)); }
            string ziel = t.Kern.Bergtour!.Verlauf.Ziellinie ?? ""; Console.WriteLine($"       unterwegs auf {ziel}");
            Ist.Gleich(gegen == 1, ziel.Contains("TRIPLE", StringComparison.Ordinal), gegen == 1 ? "sie gehen den vorgeschlagenen Weg" : "ohne Wahl bleibt es beim eigenen Plan"); genommen++;
        }
        Ist.Wahr(gegen == 2 && genommen == 2, "der Gegenvorschlag kommt vor");
    }

    /// <summary>Fund 5: Nach einer gescheiterten Tour stehen die Vorschläge in der Reihenfolge des Konzepts am Bericht, auch nach dem Laden, und jeder führt dorthin, wo man es ändert.</summary>
    [Pruefung]
    public static void Nach_dem_Umkehren_kommen_die_Vorschlaege_in_der_Reihenfolge_des_Konzepts()
    {
        var erwartet = new[] { "Start earlier", "Take more reserves", "Take more or stronger", "Try another route", "Try another summit", "Go at another time" };
        var seiten = new[] { Seitennamen.Ziel, Seitennamen.Packliste, Seitennamen.Team, Seitennamen.Ziel, Seitennamen.Ziel, Seitennamen.Ziel };
        for (int nr = 0; nr < 5; nr++)
        {
            using var t = new GanzeTour(1); Stelle(t); if (Hier(t) == "frage") t.Klick("antwort", ("nr", 0)); double vorher = t.Kern.Bergtour!.Verlauf.BeginnUhr; Umkehren(t);
            var knoepfe = t.Werte["nochmal"]!.AsArray().Select(a => a!["name"]!.GetValue<string>()).ToArray(); Console.WriteLine($"       {string.Join(" / ", knoepfe)}");
            var stellen = knoepfe.Select(k => Array.FindIndex(erwartet, e => k.StartsWith(e, StringComparison.Ordinal))).ToArray(); Ist.Wahr(knoepfe.Length >= 4 && stellen[0] == 0 && stellen.Zip(stellen.Skip(1)).All(x => x.First < x.Second), "in der Reihenfolge des Konzepts");
            t.Lade(); Ist.Folge(knoepfe, t.Werte["nochmal"]!.AsArray().Select(a => a!["name"]!.GetValue<string>()).ToArray(), "nach dem Laden dieselben Vorschläge");
            t.Klick("nochmal", ("nr", nr)); Ist.Gleich(seiten[stellen[nr]], Hier(t), knoepfe[nr]);
            for (int i = 0; i < 4 && Hier(t) is Seitennamen.Ziel or Seitennamen.Team or Seitennamen.Packliste; i++) t.Klick(Hier(t) == Seitennamen.Packliste ? "los" : "weiter"); if (Hier(t) == "frage") t.Klick("antwort", ("nr", 0)); Ist.Wahr(Hier(t) is Seitennamen.AmBerg or Seitennamen.Expedition, $"nach {knoepfe[nr]} geht es wieder los, nicht {Hier(t)}");
            if (nr == 0) { double jetzt = t.Kern.Bergtour!.Verlauf.BeginnUhr; Console.WriteLine($"       früher: vorher {vorher:0.#} Uhr, jetzt {jetzt:0.#} Uhr"); Ist.Wahr(jetzt <= vorher - 0.5 || jetzt >= vorher + 12, "wirklich früher"); }
        }
    }
    private static void Umkehren(GanzeTour t)
    {
        if (Hier(t) == "frage") t.Klick("antwort", ("nr", 0));
        for (int n = 0; n < 300 && Hier(t) != Seitennamen.Bericht; n++)
        {
            if (Hier(t) == "frage") { t.Klick("antwort", ("nr", 0)); continue; }
            if (Hier(t) != Seitennamen.AmBerg) { var j = t.Werte["jetzt"]!.AsArray().First(x => x!["knoepfe"]!.AsArray().Count > 0)!; t.Klick("jetzt", ("nr", j["nr"]!.DeepClone()), ("knopf", 0)); continue; }
            var w = t.Werte["wahl"]!.AsArray().Where(x => x!["geht"]!.GetValue<bool>()).ToList(); var zurueck = w.FirstOrDefault(x => x!["name"]!.GetValue<string>().StartsWith("Turn back", StringComparison.Ordinal));
            t.Klick("wahl", ("nr", (zurueck ?? w[0])!["nr"]!.DeepClone()));
        }
        Ist.Gleich(Seitennamen.Bericht, Hier(t), "die Tour ist zu Ende");
    }
}
