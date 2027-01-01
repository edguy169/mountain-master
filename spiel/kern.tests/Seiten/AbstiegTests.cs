using System.Linq;
using System.Text.Json.Nodes;
namespace MountainMaster.Tests;

public static class AbstiegTests
{
    [Pruefung] public static void Oben_den_Weg_hinunter_aendern()
    {
        foreach (var plan in new[] { "nose", "ostleiste_solo", "everest" })
        {
            using var t = new GanzeTour(1); Spieltest.StelleEin(t, Spieltest.Plaene[plan]); t.Klick("los"); bool gewaehlt = false; string ende = "";
            for (int n = 0; n < 6000 && ende == ""; n++)
            {
                string hier = t.Drueber ?? t.Seite;
                var k = (t.Werte["jetzt"] as JsonArray ?? new JsonArray()).SelectMany(j => j!["knoepfe"]!.AsArray().Select((x, i) => (Nr: j["nr"]!.GetValue<int>(), I: i, Name: x!.GetValue<string>()))).ToList();
                if (hier == "bericht" || hier == "expedition" && k.Any(x => x.Name == "Go home")) ende = hier;
                else if (hier == "frage") t.Klick("antwort", ("nr", 0));
                else if (hier == "expedition") { var w = k.FirstOrDefault(x => x.Name != "Open the plan" && x.Name != "Change the route"); if (w.Name is not null) t.Klick("jetzt", ("nr", w.Nr), ("knopf", w.I)); else t.Klick("vorspulen", ("wie", "tag")); }
                else if (hier == "berg")
                {
                    if (!gewaehlt && t.Werte["hinunter"]!.GetValue<bool>())
                    {
                        t.Klick("umplanen"); var a = t.Werte["antworten"]!.AsArray().Select(x => x!.GetValue<string>()).ToList(); System.Console.WriteLine($"{plan}: {string.Join(" | ", a)}"); gewaehlt = true;
                        t.Klick("antwort", ("nr", 0)); System.Console.WriteLine($"  dann {t.Drueber ?? t.Seite}: {t.Werte["titel"]}"); t.Lade();
                        continue;
                    }
                    var w = t.Werte["wahl"]!.AsArray().Where(x => x!["geht"]!.GetValue<bool>()).ToList(); var go = w.FirstOrDefault(x => x!["name"]!.GetValue<string>() is "Go on" or "Keep going down") ?? w.First(); t.Klick("wahl", ("nr", go!["nr"]!.DeepClone()));
                }
                else ende = hier;
            }
            System.Console.WriteLine($"  {plan} Ende {ende}, gewählt {gewaehlt} " + (ende == "bericht" ? string.Join(" / ", t.Werte["zeilen"]!.AsArray().Select(z => z!["name"] + ": " + z["wert"])) : ""));
        }
    }
}
