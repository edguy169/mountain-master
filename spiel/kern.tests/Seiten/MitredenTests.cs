using System;
using System.Text.Json.Nodes;
namespace MountainMaster.Tests;

public static class MitredenTests
{
    [Pruefung] public static void Ohne_Chef_sagen_die_anderen_ihre_Meinung()
    {
        foreach (var (name, plan, schwach) in new[] {
            ("elcap", new Spieltest.Plan("massiv_09_yosemite", Spieltest.ElCap, "Nose", 1968, 6, "Alpine style", false, 3), false),
            ("elcap_schwach", new Spieltest.Plan("massiv_09_yosemite", Spieltest.ElCap, "Nose", 1968, 6, "Alpine style", false, 3), true),
            ("eiger", new Spieltest.Plan("massiv_06_eiger_moench_jungfrau", "OBJ_ALPS_BERNESE_ALPS_EIGER", "1938", 1968, 8, "Alpine style", false, 3), false),
            ("eiger_schwach", new Spieltest.Plan("massiv_06_eiger_moench_jungfrau", "OBJ_ALPS_BERNESE_ALPS_EIGER", "1938", 1968, 8, "Alpine style", false, 3), true) })
        {
            using var t = new GanzeTour(1); Spieltest.StelleEin(t, plan);
            if (schwach) { var leute = t.Kern.Werte.Stand()["vorher"]!["Teams"]![0]!["Leute"]!.AsArray(); foreach (var n in new[] { leute[1], leute[2] }) { var k = t.Kern.Kartei.Finde(n!.GetValue<int>())!; for (int i = 0; i < k.Koennen.Length; i++) k.Koennen[i] = Math.Min(k.Koennen[i], (byte)2); } }
            var uhr = System.Diagnostics.Stopwatch.StartNew(); t.Klick("los"); Console.WriteLine($"       {name}: {uhr.Elapsed.TotalSeconds:0.0} s, {t.Drueber ?? t.Seite}");
            if (schwach) Ist.Gleich("frage", t.Drueber ?? t.Seite, name + ": schwache Partner sagen etwas");
            if ((t.Drueber ?? t.Seite) != "frage") continue;
            string titel = t.Werte["titel"]!.GetValue<string>(); var gruende = t.Werte["gruende"]!.AsArray().Select(x => x!.GetValue<string>()).ToArray(); foreach (string z in gruende) Console.WriteLine("         " + z);
            Ist.Wahr(titel.Length is > 0 and <= 60 && gruende.Length > 0 && gruende.Distinct().Count() == gruende.Length, "kurze Überschrift, die Gründe einzeln darunter (FIX-14, Punkt 99)");
            Console.WriteLine($"       {t.Werte["titel"]} -> {t.Werte["antworten"]!.ToJsonString()}");
            t.Klick("antwort", ("nr", 0)); Console.WriteLine($"       danach {t.Drueber ?? t.Seite}");
        }
    }
}
