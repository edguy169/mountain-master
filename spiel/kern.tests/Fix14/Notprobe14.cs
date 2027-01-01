using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Tests.Rettung;

namespace MountainMaster.Tests.Fix14;

/// <summary>Stellt die Funde der Prüfung am Prototyp über die echten Knöpfe nach (FIX-14, Teil B).</summary>
internal static class Notprobe14
{
    public static string S(JsonNode? n) => n?.GetValue<string>() ?? "";
    public static string Hier(GanzeTour t) => t.Drueber ?? t.Seite;
    public static List<(int Nr, string Name, string Meinung)> Wahl(GanzeTour t) => (t.Werte["wahl"] as JsonArray ?? new()).Where(x => x!["geht"]?.GetValue<bool>() != false).Select(x => (x!["nr"]!.GetValue<int>(), S(x["name"]), S(x["zeit"]) + ", " + S(x["meinung"]))).ToList();

    /// <summary>Wer immer hilft, drückt den ersten Knopf aus dieser Liste, der dasteht.</summary>
    public static readonly string[] Hilft = { "Break off", "Go and help", "Everyone", "Take everything", "Treat", "Take care", "Bring", "Carry", "Climb down", "Leave", "Go down", "Go on", "Continue" };
    public static Bergtour? Letzte, Davor;
    public static string Lage(GanzeTour t) => Lage(t.Kern.Bergtour);
    public static string Lage(Bergtour? b) => b is null ? "keine Tour" : string.Join(" | ", b.Gruppen.Select(x => $"{x.Nr} {x.Stand} {x.Jetzt:dd. HH:mm} St.{x.Stelle}/{x.Weg.Stellen.Count} {(x.Abwaerts ? "ab" : "auf")} [{string.Join(",", x.Leute.Select(l => l.Nummer + l.Wer.Vorname + (l.Lebt ? "" : "+") + (l.Koerper.Gehen.Kann == Kann.Selbst ? "" : "!")))}]{(x.Not is { } n ? " Not " + n.Art + " " + n.Wer : "")}"));

    /// <summary>Spielt weiter, bis <paramref name="ende"/> gilt. Am Berg gilt der erste Knopf, dessen Anfang in der Liste steht.</summary>
    public static string Spiele(GanzeTour t, string[] worte, Func<GanzeTour, bool>? ende = null, Action<string>? sag = null, int hoechstens = 400)
    {
        for (int i = 0; i < hoechstens; i++)
        {
            if (t.Kern.Bergtour is { } bt && !ReferenceEquals(bt, Letzte)) { if (Letzte is { } alt) Davor = alt; Letzte = bt; }
            string hier = Hier(t); if (hier == "bericht" || ende?.Invoke(t) == true) return hier;
            if (hier == "frage") { sag?.Invoke($"{i} FRAGE {t.Werte["text"]} {t.Werte["antworten"]?.ToJsonString()}"); t.Klick("antwort", ("nr", 0)); continue; }
            if (hier == "berg")
            {
                var w = Wahl(t); sag?.Invoke($"{i} {t.Werte["leiste"]?["uhr"]} {t.Werte["leiste"]?["ort"]} | {t.Werte["titel"]} | {t.Werte["text"]} || {string.Join(" / ", w.Select(x => x.Name + " [" + x.Meinung + "]"))}");
                var gut = worte.Select(x => w.FindIndex(y => y.Name.Contains(x, StringComparison.Ordinal))).FirstOrDefault(x => x >= 0, 0); t.Klick("wahl", ("nr", w[gut].Nr)); continue;
            }
            if (hier == "expedition") { var j = (t.Werte["jetzt"] as JsonArray ?? new()).FirstOrDefault(x => x!["knoepfe"]!.AsArray().Count > 0); if (j is null) t.Klick("vorspulen", ("wie", "tag")); else t.Klick("jetzt", ("nr", j["nr"]!.DeepClone()), ("knopf", 0)); continue; }
            return hier;
        }
        return "kein Ende";
    }
}
