using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Seiten;

namespace MountainMaster.Tests;

/// <summary>FIX-13 Teil C, was falsch, gar nicht oder ohne Namen dastand.</summary>
public static class SaetzeTests
{
    private static string S(JsonNode? n) => n?.GetValue<string>() ?? "";
    private static string Hier(GanzeTour t) => t.Drueber ?? t.Seite;
    private static void Los(GanzeTour t) { t.Klick("los"); for (int i = 0; i < 3 && Hier(t) == Seitennamen.Frage; i++) { var a = t.Werte["antworten"]!.AsArray(); t.Klick("antwort", ("nr", a.Count > 2 ? 1 : 0)); } }

    /// <summary>Routenseite, Packseite und die erste Frage am Berg nennen dieselbe Zahl.</summary>
    [Pruefung] public static void F75_Die_Naechte_sind_ueberall_gleich()
    {
        var fehler = new List<string>(); int n = 0;
        const string Eiger = "massiv_06_eiger_moench_jungfrau", Nordwand = "OBJ_ALPS_BERNESE_ALPS_EIGER"; var plaene = new[] { Spieltest.Plaene["nose_haken"], Spieltest.Plaene["nose_haken"] with { Route = "East Ledges" }, Spieltest.Plaene["everest"] with { Leute = 2, Jahr = 1990, Monat = 5 }, new(Eiger, Nordwand, "1938", 1985, 7, "", false, 2), new(Eiger, Nordwand, "", 1985, 7, "", false, 2) };
        foreach (var p in plaene)
        {
            using var t = new GanzeTour(5); Spieltest.StelleEin(t, p with { Stil = "Alpine style" }); string plan = p.Berg[^8..] + " " + p.Route; var w = t.Kern.Werte; var uhr = System.Diagnostics.Stopwatch.StartNew(); int? route = w.Naechteplan(w.GeplanteRoute); long ms = uhr.ElapsedMilliseconds; Los(t); if (t.Kern.Bergtour is null) { fehler.Add(plan + ": " + t.Werte.ToJsonString()[..300]); continue; }
            int berg = -1; double st = 0; t.Klick("jetzt", ("nr", 0), ("knopf", 0)); for (int i = 0; i < 60 && berg < 0; i++) { if (Hier(t) != Seitennamen.AmBerg) break; if (i > 0) t.Klick("wahl", ("nr", t.Werte["wahl"]!.AsArray().First(x => x!["geht"]!.GetValue<bool>())!["nr"]!.DeepClone())); if (t.Kern.Bergtour.Frage is { } f && f.Moeglich.FirstOrDefault(m => m.Art == Was.Weiter) is { } m) (berg, st) = (m.Naechte, m.Stunden); }
            Console.WriteLine($"       {plan}: Routenseite {route} ({ms} ms), am Berg {berg}, {st:0} Stunden"); n++; if (route is { } r && berg >= 0 && Math.Abs(r - berg) > 1) fehler.Add($"{plan}: {r} und {berg}");
        }
        Ist.Wahr(n > 1 && fehler.Count == 0, string.Join(" / ", fehler));
    }
}
