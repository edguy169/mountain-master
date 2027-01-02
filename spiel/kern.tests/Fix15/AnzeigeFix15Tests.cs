using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using MountainMaster.Kern.Seiten;
using MountainMaster.Tests.Rettung;
using static MountainMaster.Tests.Fix14.Notprobe14;

namespace MountainMaster.Tests.Fix15;

/// <summary>FIX-15 Teil B, Anzeige auf der Tour (Funde 10 und 29).</summary>
public static class AnzeigeFix15Tests
{
    private static readonly Spieltest.Plan[] Touren =
    {
        new("massiv_09_yosemite", Spieltest.ElCap, "Nose", 1975, 8, "Alpine style", false, 3, "Strong"),
        new("massiv_09_yosemite", Spieltest.ElCap, "Nose", 1975, 8, "Alpine style", false, 2, "Beginner"),
    };

    /// <summary>Fund 10: Eine Szene hat höchstens vier Sätze, und "Turn back" nennt neben den anderen Wahlen auch seine Dauer.</summary>
    [Pruefung]
    public static void Szenen_sind_kurz_und_Umkehren_nennt_die_Dauer()
    {
        int szenen = 0, laengste = 0, ohne = 0, mit = 0; string schlimm = "", wahlen = "";
        foreach (var plan in Touren)
            for (int nr = 1; nr <= 6; nr++)
            {
                using var t = new GanzeTour(nr); Spieltest.Stufe = plan.Stufe; try { Spieltest.StelleEin(t, plan); } finally { Spieltest.Stufe = null; } t.Klick("los");
                for (int n = 0; n < 250 && Hier(t) != Seitennamen.Bericht; n++)
                {
                    if (Hier(t) == "frage") { t.Klick("antwort", ("nr", 0)); continue; }
                    if (Hier(t) != Seitennamen.AmBerg) { if (Hier(t) != Seitennamen.Expedition) break; var j = t.Werte["jetzt"]!.AsArray().FirstOrDefault(x => x!["knoepfe"]!.AsArray().Count > 0); if (j is null) break; t.Klick("jetzt", ("nr", j["nr"]!.DeepClone()), ("knopf", 0)); continue; }
                    szenen++; var texte = new[] { t.Werte["text"]!.GetValue<string>() }.Concat(t.Werte["zitate"]!.AsArray().Select(z => z!["text"]!.GetValue<string>())).ToArray();
                    int saetze = texte.Sum(x => Regex.Split(x.Trim(), @"(?<=[.!?][""“”’]?)\s+(?=\p{Lu}|[""“])").Count(s => s.Length > 0)); if (saetze > laengste) { laengste = saetze; schlimm = string.Join(" | ", texte); }
                    var w = t.Werte["wahl"]!.AsArray().Where(x => x!["geht"]!.GetValue<bool>()).ToList(); var zurueck = w.FirstOrDefault(x => x!["name"]!.GetValue<string>().StartsWith("Turn back", StringComparison.Ordinal));
                    if (zurueck is not null && w.Count > 1) { if (zurueck["zeit"]!.GetValue<string>().Length == 0 && !Regex.IsMatch(zurueck["name"]!.GetValue<string>(), @"\d|hour|day")) { ohne++; var gr = t.Kern.Bergtour!.Gruppen.First(x => x.Leute.Any(l => l.Nummer == t.Kern.Szenen!.Erzaehler.Spieler)); wahlen += string.Join(" / ", w.Select(x => x!["name"] + " [" + x["zeit"] + "]")) + $" @ {gr.Feld} stelle {gr.Stelle}; "; } else mit++; }
                    // Ab und zu umkehren, sonst das Erste
                    t.Klick("wahl", ("nr", (zurueck is not null && n > 6 + nr * 3 ? zurueck : w[0])!["nr"]!.DeepClone()));
                }
            }
        Console.WriteLine($"       {szenen} Szenen, längste {laengste} Sätze, Umkehren mit Dauer {mit}, ohne {ohne}\n       {schlimm}\n       {wahlen}");
        Ist.Wahr(szenen > 100 && mit + ohne > 20, "genug gesehen"); Ist.Wahr(laengste <= 4, $"höchstens vier Sätze, nicht {laengste}"); Ist.Gleich(0, ohne, "Umkehren ohne Dauer");
    }

    /// <summary>Fund 29: Bei der Wahl des Weges hinunter steht je Weg die Gefahr, und genau einer ist als der sicherste bekannte markiert.</summary>
    [Pruefung]
    public static void Beim_Abstieg_steht_die_Gefahr_und_der_sicherste_Weg()
    {
        int gefragt = 0;
        foreach (var plan in new[] { "nose", "ostleiste_solo" })
        {
            using var t = new GanzeTour(1); Spieltest.StelleEin(t, Spieltest.Plaene[plan]); t.Klick("los"); bool da = false;
            for (int n = 0; n < 6000 && !da && Hier(t) != Seitennamen.Bericht; n++)
            {
                if (Hier(t) == "frage") { t.Klick("antwort", ("nr", 0)); continue; }
                if (Hier(t) == Seitennamen.Expedition)
                {
                    var k = (t.Werte["jetzt"] as JsonArray ?? new JsonArray()).SelectMany(j => j!["knoepfe"]!.AsArray().Select((x, i) => (Nr: j["nr"]!.GetValue<int>(), I: i, Name: x!.GetValue<string>()))).ToList();
                    if (k.Any(x => x.Name == "Go home")) break;
                    var jetzt = k.FirstOrDefault(x => x.Name != "Open the plan" && x.Name != "Change the route"); if (jetzt.Name is not null) t.Klick("jetzt", ("nr", jetzt.Nr), ("knopf", jetzt.I)); else t.Klick("vorspulen", ("wie", "tag")); continue;
                }
                if (Hier(t) != Seitennamen.AmBerg) break;
                if (t.Werte["hinunter"]!.GetValue<bool>())
                {
                    t.Klick("umplanen"); var a = t.Werte["antworten"]!.AsArray().Select(x => x!.GetValue<string>()).ToList(); Console.WriteLine($"       {plan}: {string.Join("\n         ", a)}"); da = true; gefragt++;
                    Ist.Wahr(a.Count >= 2 && a.All(x => x.Contains("you feel fine") || x.Contains("might work") || x.Contains("too dangerous") || x.Contains("out of the question")), "je Weg steht die Gefahr");
                    Ist.Gleich(1, a.Count(x => x.Contains("safest way")), "genau einer ist der sicherste"); t.Lade(); Ist.Folge(a, t.Werte["antworten"]!.AsArray().Select(x => x!.GetValue<string>()).ToList(), "nach dem Laden dasselbe");
                    t.Klick("antwort", ("nr", 0)); break;
                }
                var w = t.Werte["wahl"]!.AsArray().Where(x => x!["geht"]!.GetValue<bool>()).ToList(); var go = w.FirstOrDefault(x => x!["name"]!.GetValue<string>() is "Go on" or "Keep going down") ?? w.First(); t.Klick("wahl", ("nr", go!["nr"]!.DeepClone()));
            }
        }
        Ist.Wahr(gefragt > 0, "die Frage kommt vor");
    }
}
