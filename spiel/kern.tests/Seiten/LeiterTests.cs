using System.Linq;
using System.Text.Json.Nodes;
namespace MountainMaster.Tests;

public static class LeiterTests
{
    /// <summary>Im Team lässt sich ein anderer als Leiter wählen. Dann plant und entscheidet er, und man selbst darf nur noch sich einteilen (SPIELTEST-2, Punkt 5).</summary>
    [Pruefung] public static void Ein_anderer_leitet()
    {
        using var t = new GanzeTour(1); Spieltest.StelleEin(t, Spieltest.Plaene["everest"]);
        bool Team() => t.Werte["leute"] is JsonArray a && a.Count > 0 && a[0]!["kann_leiten"] is not null;
        int zurueck = 0; while (!Team() && zurueck < 5) { t.Klick("zurueck"); zurueck++; }
        t.Klick("leiter", ("nr", 1)); Ist.Wahr(t.Werte["leute"]![1]!["leitet"]!.GetValue<bool>(), "der Zweite leitet");
        for (int i = 0; i < zurueck; i++) t.Klick("weiter");
        t.Klick("los"); var x = t.Kern.Expedition!; int ich = x.Leute.First(l => l.M.Spieler).Nummer; Ist.Wahr(x.Leiter != ich, "nicht man selbst");
        if ((t.Drueber ?? t.Seite) == "frage") t.Klick("antwort", ("nr", 0));
        var gesehen = new System.Collections.Generic.HashSet<string>(); var andere = t.Werte["gruppen"]!.AsArray().Count(g => !g!["aendern"]!.GetValue<bool>());
        t.Klick("plan"); var zeilen = t.Werte["zeilen"]!.AsArray().Where(z => z!["aendern"]!.GetValue<bool>()).Select(z => z!["id"]!.GetValue<string>()).ToList(); t.Klick("zurueck");
        for (int i = 0; i < 90 && (t.Drueber ?? t.Seite) != "bericht"; i++)
        {
            string hier = t.Drueber ?? t.Seite;
            if (hier == "frage") { t.Klick("antwort", ("nr", 0)); continue; }
            if (hier != "expedition") break;
            foreach (var j in t.Werte["jetzt"]!.AsArray()) { gesehen.Add(j!["titel"]!.GetValue<string>() + " [" + string.Join("|", j["knoepfe"]!.AsArray().Select(k => k!.GetValue<string>())) + "]"); }
            var melden = t.Werte["jetzt"]!.AsArray().FirstOrDefault(j => j!["knoepfe"]!.AsArray().Any(k => k!.GetValue<string>().StartsWith("I want")));
            if (melden is not null) t.Klick("jetzt", ("nr", melden["nr"]!.GetValue<int>()), ("knopf", 0));
            if (t.Werte["kann_vorspulen"]?.GetValue<bool>() == true) t.Klick("vorspulen", ("wie", "tag")); else if (t.Werte["jetzt"]!.AsArray().FirstOrDefault(j => j!["knoepfe"]!.AsArray().Count > 0) is { } erstes) t.Klick("jetzt", ("nr", erstes["nr"]!.GetValue<int>()), ("knopf", 0)); else break;
        }
        System.Console.WriteLine($"fremde Gruppen {andere}, änderbar: {string.Join(",", zeilen)}, Ende {t.Drueber ?? t.Seite}, {x.TagNr} Tage, {x.Stand}");
        foreach (var g in gesehen.Take(25)) System.Console.WriteLine("   " + g);
    }
}
