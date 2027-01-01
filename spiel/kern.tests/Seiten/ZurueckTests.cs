using System.Linq;
using System.Text.Json.Nodes;
namespace MountainMaster.Tests;

public static class ZurueckTests
{
    private static string[] Knoepfe(GanzeTour t) => (t.Werte["jetzt"] as JsonArray ?? new JsonArray()).SelectMany(j => j!["knoepfe"]!.AsArray().Select(k => k!.GetValue<string>())).ToArray();
    private static bool Druecke(GanzeTour t, string knopf)
    {
        foreach (var j in t.Werte["jetzt"] as JsonArray ?? new JsonArray()) { var k = j!["knoepfe"]!.AsArray().Select(x => x!.GetValue<string>()).ToList(); if (k.IndexOf(knopf) is >= 0 and var i) { t.Klick("jetzt", ("nr", j["nr"]!.GetValue<int>()), ("knopf", i)); return true; } }
        return false;
    }
    /// <summary>Bis die Frage am Ausgangspunkt kommt oder der Bericht.</summary>
    private static string Klettere(GanzeTour t)
    {
        for (int n = 0; n < 4000; n++)
        {
            string hier = t.Drueber ?? t.Seite;
            if (hier == "bericht" || hier == "expedition" && Knoepfe(t).Contains("Go home")) return hier;
            if (hier == "frage") t.Klick("antwort", ("nr", 0));
            else if (hier == "expedition") { if (!Druecke(t, Knoepfe(t).FirstOrDefault(k => k != "Open the plan" && k != "Change the route") ?? "") && t.Werte["kann_vorspulen"]?.GetValue<bool>() == true) t.Klick("vorspulen", ("wie", "tag")); }
            else if (hier == "berg") { var w = t.Werte["wahl"]!.AsArray().Where(x => x!["geht"]!.GetValue<bool>()).ToList(); var go = w.FirstOrDefault(x => x!["name"]!.GetValue<string>() is "Go on" or "Keep going down") ?? w.First(); t.Klick("wahl", ("nr", go!["nr"]!.DeepClone())); }
            else return hier;
        }
        return "kein Ende";
    }
    [Pruefung] public static void Nach_dem_Gipfel_zurueck_und_weiter()
    {
        using var t = new GanzeTour(1); Spieltest.StelleEin(t, Spieltest.Plaene["ostleiste_solo"]); t.Klick("los");
        System.Console.WriteLine(Klettere(t) + " | " + string.Join(", ", Knoepfe(t)));
        foreach (var k in Knoepfe(t).Where(k => k != "Go home")) System.Console.WriteLine("Knopf " + k);
        Ist.Wahr(Druecke(t, "With other people"), "andere Leute"); System.Console.WriteLine("Seite " + (t.Drueber ?? t.Seite)); t.Klick("gewuerfelt"); t.Klick("weiter"); System.Console.WriteLine("Seite " + (t.Drueber ?? t.Seite)); t.Klick("los");
        System.Console.WriteLine("Seite " + (t.Drueber ?? t.Seite) + " | " + string.Join(", ", Knoepfe(t)));
        System.Console.WriteLine(Klettere(t) + " | " + string.Join(", ", Knoepfe(t)));
        if (Druecke(t, "Another mountain here")) { System.Console.WriteLine((t.Drueber ?? t.Seite) + " " + t.Werte["antworten"]!.ToJsonString()); t.Klick("antwort", ("nr", 0)); System.Console.WriteLine("Seite " + (t.Drueber ?? t.Seite)); t.Klick("los"); System.Console.WriteLine((t.Drueber ?? t.Seite) + " | " + string.Join(", ", Knoepfe(t))); System.Console.WriteLine(Klettere(t) + " | " + string.Join(", ", Knoepfe(t))); }
        if ((t.Drueber ?? t.Seite) == "expedition") Ist.Wahr(Druecke(t, "Go home"), "nach Hause");
        System.Console.WriteLine((t.Drueber ?? t.Seite) + " " + string.Join(" / ", t.Werte["zeilen"]!.AsArray().Select(z => z!["name"] + ": " + z["wert"])));
    }
    [Pruefung] public static void Auch_nach_der_Expedition_ein_anderer_Berg()
    {
        foreach (var plan in new[] { "nose", "everest" })
        {
            using var t = new GanzeTour(1); Spieltest.StelleEin(t, Spieltest.Plaene[plan]); t.Klick("los"); string hier = Klettere(t);
            System.Console.WriteLine($"{plan}: {hier} | {string.Join(", ", Knoepfe(t))}"); if (hier != "expedition" || !Druecke(t, "Another mountain here")) continue;
            t.Klick("antwort", ("nr", 0)); t.Klick("los"); System.Console.WriteLine("  " + string.Join(" || ", t.Werte["jetzt"]!.AsArray().Select(j => j!["titel"] + " / " + j["grund"]))); System.Console.WriteLine($"  {t.Drueber ?? t.Seite} {t.Werte["leiste"]?["datum"]} {t.Werte["leiste"]?["ort"]} | {string.Join(", ", Knoepfe(t))}");
            hier = Klettere(t); System.Console.WriteLine($"  {hier} | {string.Join(", ", Knoepfe(t))}"); if (hier == "expedition") { Druecke(t, "Go home"); for (int i = 0; i < 60 && (t.Drueber ?? t.Seite) == "expedition"; i++) t.Klick("vorspulen", ("wie", "tag")); }
            System.Console.WriteLine("  " + (t.Drueber ?? t.Seite) + " " + string.Join(" / ", (t.Werte["zeilen"] as JsonArray ?? new JsonArray()).Select(z => z!["name"] + ": " + z["wert"])));
        }
    }
}
