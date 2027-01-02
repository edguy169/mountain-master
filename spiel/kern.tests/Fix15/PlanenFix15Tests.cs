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
}
