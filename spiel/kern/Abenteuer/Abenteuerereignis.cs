using System.Globalization;
using System.Text.Json.Nodes;
using MountainMaster.Kern.Entscheiden;

namespace MountainMaster.Kern.Abenteuer;

/// <summary>
/// Etwas hat sich geändert, dann gibt es eine Szene (P39). Kennungen mit berg. stehen in der festen Liste am Berg und haben dort schon Sätze, die mit abenteuer. gibt es nur hier, ihre Sätze fehlen noch.
/// </summary>
/// <param name="Beteiligte">Nummern in der Kartei, in der Reihenfolge der Liste.</param>
/// <param name="Werte">In der Reihenfolge der Liste. ort ist die Nummer aus <see cref="Abenteuerkarte.Orte"/> oder -1, dann zählt nur der Kilometer.</param>
public sealed record Abenteuerereignis(string Kennung, DateOnly Tag, double Uhr, double Km, int Gruppe, IReadOnlyList<int> Beteiligte, IReadOnlyList<object> Werte)
{
    /// <summary>Krankheit oder Verletzung, um die es geht. Danach richtet sich der Satz.</summary>
    public Zustandsart? Zustand { get; init; }
    public bool WieAmBerg => Kennung.StartsWith("berg.", StringComparison.Ordinal);
    public static Abenteuerereignis Neu(string kennung, DateOnly tag, double uhr, double km, int gruppe, IReadOnlyList<int>? leute = null, IReadOnlyList<object>? werte = null)
    {
        leute ??= Array.Empty<int>(); werte ??= Array.Empty<object>(); var (l, w) = Abenteuerereignisse.Luecken(kennung);
        if (leute.Count != l || werte.Count != w) throw new ArgumentException($"{kennung} braucht {l} Beteiligte und {w} Werte, nicht {leute.Count} und {werte.Count}", nameof(kennung)); return new(kennung, tag, uhr, km, gruppe, leute, werte);
    }
    internal JsonArray Speichern() => new(Kennung, Tag.DayNumber, Uhr, Km, Gruppe, new JsonArray(Beteiligte.Select(x => (JsonNode?)x).ToArray()), new JsonArray(Werte.Select(x => (JsonNode?)(x is string s ? JsonValue.Create(s) : JsonValue.Create(Convert.ToDouble(x, CultureInfo.InvariantCulture)))).ToArray()), Zustand is { } z ? (int)z : null);
    internal static Abenteuerereignis Laden(JsonNode n) { var a = n.AsArray(); return new(a[0]!.GetValue<string>(), DateOnly.FromDayNumber(a[1]!.GetValue<int>()), a[2]!.GetValue<double>(), a[3]!.GetValue<double>(), a[4]!.GetValue<int>(), a[5]!.AsArray().Select(x => x!.GetValue<int>()).ToArray(), a[6]!.AsArray().Select(x => x!.GetValueKind() == System.Text.Json.JsonValueKind.String ? (object)x.GetValue<string>() : x.GetValue<double>()).ToArray()) { Zustand = a.Count > 7 && a[7] is { } z ? (Zustandsart)z.GetValue<int>() : null }; }
}

/// <summary>Ereignisse, die es am Berg nicht gibt. Die Sätze dazu fehlen noch, <see cref="Alle"/> ist zugleich die Liste für den Bericht S8.</summary>
public static class Abenteuerereignisse
{
    /// <param name="Leute">Lücken für Beteiligte.</param>
    /// <param name="Werte">Lücken für Werte: ort, km, tage, zahl.</param>
    /// <param name="Anlass">Wann es kommt, kein Text für den Spieler.</param>
    public sealed record Art(string Kennung, bool Haeufig, IReadOnlyList<string> Leute, IReadOnlyList<string> Werte, string Anlass);
    private static readonly string[] Keine = Array.Empty<string>();
    public static readonly IReadOnlyList<Art> Alle = new Art[]
    {
        new("abenteuer.los", false, Keine, new[] { "ort", "km" }, "Sie gehen am Start los, km ist die ganze Strecke"),
        new("abenteuer.tag_eis", true, Keine, new[] { "km" }, "Ein ruhiger Tag auf Eis oder Schnee, km ist die Tagesstrecke"),
        new("abenteuer.tag_packeis", true, Keine, new[] { "km" }, "Ein ruhiger Tag im Packeis"),
        new("abenteuer.tag_wueste", true, Keine, new[] { "km" }, "Ein ruhiger Tag in der Wüste"),
        new("abenteuer.tag_dschungel", true, Keine, new[] { "km" }, "Ein ruhiger Tag im Dschungel"),
        new("abenteuer.tag_land", true, Keine, new[] { "km" }, "Ein ruhiger Tag über Geröll, Fels oder auf einem Weg"),
        new("abenteuer.kurzer_tag", true, new[] { "wer" }, new[] { "km" }, "Sie hören früher auf, weil einer nicht mehr kann"),
        new("abenteuer.abschnitt", false, Keine, new[] { "km" }, "Der Boden ändert sich, ein neuer Abschnitt beginnt"),
        new("abenteuer.ort", false, Keine, new[] { "ort" }, "Sie kommen an einem Punkt mit Namen vorbei"),
        new("abenteuer.nachschub", false, Keine, new[] { "ort", "tage" }, "Der bestellte Nachschub liegt da, tage ist, wie lange er reicht"),
        new("abenteuer.dorf", true, Keine, new[] { "tage" }, "Ein Dorf, sie bekommen Essen"),
        new("abenteuer.brunnen", true, Keine, Keine, "Ein Brunnen, die Kanister sind wieder voll"),
        new("abenteuer.wasser_knapp", false, Keine, Keine, "Das Wasser reicht nicht bis zum nächsten Brunnen"),
        new("abenteuer.wasser_leer", false, Keine, Keine, "Kein Wasser mehr"),
        new("abenteuer.sandsturm", true, Keine, Keine, "Sturm in der Wüste, sie bleiben liegen"),
        new("abenteuer.nachts_gehen", false, Keine, Keine, "Es ist zu heiß, ab jetzt gehen sie in der Nacht los"),
        new("abenteuer.zweimal_gehen", false, Keine, Keine, "Die Last ist zu schwer, sie holen den Rest nach und gehen das Stück mehrmals"),
        new("abenteuer.zieht_ihn", false, Keine, new[] { "zahl" }, "Sie bringen einen mit, der nicht mehr gehen kann, zahl ist, wie viele helfen"),
        new("abenteuer.aufgeben", false, new[] { "wer" }, new[] { "ort" }, "Sie geben auf und gehen zum nächsten Ort, von dem man wegkommt"),
        new("abenteuer.aufgegeben", false, Keine, new[] { "ort", "tage" }, "Sie sind dort, das Abenteuer ist vorbei"),
        new("abenteuer.halb", false, Keine, Keine, "Die Hälfte der Strecke ist geschafft"),
        new("abenteuer.letzter_tag", false, Keine, Keine, "Heute können sie ankommen"),
        new("abenteuer.ziel", false, Keine, new[] { "ort", "tage" }, "Sie sind am Ziel"),
        new("abenteuer.erste", false, Keine, new[] { "ort" }, "Sie sind die Ersten, die das je geschafft haben"),
    };
    private static readonly Dictionary<string, Art> _nach = Alle.ToDictionary(a => a.Kennung, StringComparer.Ordinal);
    public static Art? Finde(string kennung) => _nach.GetValueOrDefault(kennung);
    internal static (int Leute, int Werte) Luecken(string k) => _nach.TryGetValue(k, out var a) ? (a.Leute.Count, a.Werte.Count) : Bergereignisse.Hole(k) is var b ? (b.Leute.Count, b.Werte.Count) : default;
}
