using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Seiten;

namespace MountainMaster.Tests;

/// <summary>
/// FIX-13 Teil C: Zwei Spiele mit demselben Würfel und denselben Klicks, eines davon wird unterwegs immer wieder gespeichert, zugemacht und neu geladen.
/// Danach muss auf jeder Seite dasselbe stehen, nicht nur gleich nach dem Laden. So fällt alles auf, was im Spielstand fehlt (Funde 18, 42, 115, 118).
/// </summary>
public static class ZwillingTests
{
    private static string S(JsonNode? n) => n?.GetValue<string>() ?? "";
    private static string Hier(GanzeTour t) => t.Drueber ?? t.Seite;
    private static JsonArray L(GanzeTour t, string n) => t.Werte[n]!.AsArray();

    /// <summary>Ein Klick, der nur von der Seite und der Zahl abhängt. Falsch, wenn die Tour vorbei ist.</summary>
    internal static (string Art, (string, JsonNode)[] Daten)? Naechster(GanzeTour t, Random r)
    {
        int Z(int n) => r.Next(n);
        switch (Hier(t))
        {
            case Seitennamen.AmBerg: { var w = L(t, "wahl").Where(x => x!["geht"]!.GetValue<bool>()).ToList(); return ("wahl", new (string, JsonNode)[] { ("nr", w[Z(4) > 0 ? 0 : Z(w.Count)]!["nr"]!.DeepClone()) }); }
            case Seitennamen.Frage: return ("antwort", new (string, JsonNode)[] { ("nr", Z(Math.Max(1, L(t, "antworten").Count))) });
            case Seitennamen.Abenteuer: { var w = L(t, "wahl"); if (w.Count > 0) return ("wahl", new (string, JsonNode)[] { ("nr", w[Z(w.Count)]!["nr"]!.DeepClone()) }); if (!t.Werte["ende"]!.GetValue<bool>() && Z(30) == 0 && L(t, "sonst") is { Count: > 0 } so) return ("sonst", new (string, JsonNode)[] { ("id", so[0]!["id"]!.DeepClone()) }); return ("weiter", new (string, JsonNode)[] { ("wie", Z(5) == 0 ? "tag" : "ereignis") }); }
            case Seitennamen.Expedition:
            {
                var j = L(t, "jetzt").SelectMany(x => Enumerable.Range(0, x!["knoepfe"]!.AsArray().Count).Select(k => (Nr: x["nr"]!.GetValue<int>(), K: k, Name: S(x["knoepfe"]![k])))).Where(x => !x.Name.Contains("route", StringComparison.OrdinalIgnoreCase) && !x.Name.Contains("mountain", StringComparison.OrdinalIgnoreCase) && !x.Name.Contains("people", StringComparison.OrdinalIgnoreCase)).ToList();
                if (j.Count > 0 && Z(3) > 0) { var (nr, k, _) = j[Z(3) > 0 ? 0 : Z(j.Count)]; return ("jetzt", new (string, JsonNode)[] { ("nr", nr), ("knopf", k) }); } if (t.Werte["kann_vorspulen"]!.GetValue<bool>()) return ("vorspulen", new (string, JsonNode)[] { ("wie", Z(3) == 0 ? "tag" : "ereignis") }); if (j.Count > 0) return ("jetzt", new (string, JsonNode)[] { ("nr", j[^1].Nr), ("knopf", j[^1].K) }); return null;
            }
            default: return null;
        }
    }

    /// <summary>Spielt beide nebeneinander. Gibt den ersten Unterschied, leer ohne.</summary>
    internal static string Spiele(int nr, Action<GanzeTour> start, int klicks, int ladeAlle, out int gespielt)
    {
        using var a = new GanzeTour(nr); using var b = new GanzeTour(nr); start(a); start(b); gespielt = 0; string weg = "";
        for (int i = 0; i < klicks; i++)
        {
            if (Unterschied(a, b) is { } u) return $"nach Klick {i} ({weg}): {u}"; if (i % ladeAlle == ladeAlle - 1) b.Lade(); if (Naechster(a, new Random(nr * 1000 + i)) is not { } k) { b.Lade(); return Unterschied(a, b) is { } zuletzt ? $"auf der letzten Seite: {zuletzt}" : ""; } weg = $"{Hier(a)}/{k.Art}"; gespielt = i + 1;
            a.Klick(k.Art, k.Daten.Select(d => (d.Item1, d.Item2.DeepClone())).ToArray()); b.Klick(k.Art, k.Daten.Select(d => (d.Item1, d.Item2.DeepClone())).ToArray());
        }
        return "";
    }
    private static string? Unterschied(GanzeTour a, GanzeTour b)
    {
        if (Hier(a) != Hier(b)) return $"Seite {Hier(a)} statt {Hier(b)}"; string x = a.Werte.ToJsonString(), y = b.Werte.ToJsonString(); if (x == y) return null; int i = 0; while (i < Math.Min(x.Length, y.Length) && x[i] == y[i]) i++; return $"auf {Hier(a)}: {x[Math.Max(0, i - 120)..Math.Min(x.Length, i + 160)]} GELADEN {y[Math.Max(0, i - 20)..Math.Min(y.Length, i + 160)]}";
    }

    private static void Alle(string was, IEnumerable<(int Nr, Action<GanzeTour> Start)> faelle, int klicks, int ladeAlle)
    {
        var rot = new List<string>(); int n = 0, summe = 0; foreach (var (nr, start) in faelle) { n++; string u = Spiele(nr, start, klicks, ladeAlle, out int g); summe += g; if (u.Length > 0) { rot.Add($"{was} {nr} {u}"); Console.WriteLine("       " + rot[^1][..Math.Min(700, rot[^1].Length)]); } }
        Console.WriteLine($"       {was}: {n} Spiele, {summe} Klicks, {rot.Count} verschieden"); Ist.Gleich(0, rot.Count, rot.FirstOrDefault() ?? "");
    }
    private static void Los(GanzeTour t) { t.Klick("los"); for (int i = 0; i < 3 && Hier(t) == Seitennamen.Frage; i++) t.Klick("antwort", ("nr", 0)); }
    private static Spieltest.Plan Alpin(int nr) => nr % 2 == 0 ? new("massiv_06_eiger_moench_jungfrau", "OBJ_ALPS_BERNESE_ALPS_EIGER", "", 1970 + nr, 7, "Alpine style", false, 2 + nr % 3) : new("massiv_05_mont_blanc", "MONT_BLANC", "", 1970 + nr, 8, "Alpine style", false, 2 + nr % 3);

    [Pruefung("test")] public static void Nach_dem_Laden_geht_die_Tour_gleich_weiter() => Alle("Tour", Enumerable.Range(1, 12).Select(nr => (nr, (Action<GanzeTour>)(t => { Spieltest.StelleEin(t, Alpin(nr) with { Frei = nr % 3 == 0 }); Los(t); }))), 60, 3);
    [Pruefung("test")] public static void Nach_dem_Laden_geht_die_Expedition_gleich_weiter() => Alle("Expedition", Enumerable.Range(1, 4).Select(nr => (nr, (Action<GanzeTour>)(t => { Spieltest.StelleEin(t, Spieltest.Plaene["everest"] with { Frei = nr % 2 == 0 }); Los(t); }))), 50, 4);
    [Pruefung("test")] public static void Nach_dem_Laden_geht_das_Abenteuer_gleich_weiter()
    {
        string[] ziele; using (var s = new SeitenTests.Spieler()) ziele = s.Kern.Abenteuerliste.Select(x => x.Ziel).ToArray();
        Alle("Abenteuer", ziele.Select((z, i) => (i + 1, (Action<GanzeTour>)(t => { t.Klick("neue_tour"); t.Klick("zeile_aendern", ("zeile", "art"), ("richtung", 1)); t.Klick("gegend"); t.Klick("nehmen", ("gegend", z), ("berg", "")); t.Klick("weiter"); t.Klick("team_wuerfeln"); t.Klick("weiter"); t.Klick("los"); }))), 70, 2);
    }
}
