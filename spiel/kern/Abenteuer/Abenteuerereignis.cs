using System.Globalization;
using System.Text.Json.Nodes;
using MountainMaster.Kern.Entscheiden;

namespace MountainMaster.Kern.Abenteuer;

/// <summary>
/// Etwas hat sich geändert, dann gibt es eine Szene (P39). Kennungen mit berg. stehen in der festen Liste am Berg und haben dort schon Sätze, die mit abenteuer. gibt es nur hier.
/// </summary>
/// <param name="Beteiligte">Nummern in der Kartei, in der Reihenfolge der Liste.</param>
/// <param name="Werte">In der Reihenfolge der Liste. ort ist die Nummer aus <see cref="Abenteuerkarte.Orte"/> oder -1, dann zählt nur der Kilometer.</param>
public sealed record Abenteuerereignis(string Kennung, DateOnly Tag, double Uhr, double Km, int Gruppe, IReadOnlyList<int> Beteiligte, IReadOnlyList<object> Werte)
{
    /// <summary>Krankheit oder Verletzung, um die es geht. Danach richtet sich der Satz.</summary>
    public Zustandsart? Zustand { get; init; }
    /// <summary>Was dem Satz sonst noch mitgegeben ist, mit denselben Namen wie am Berg (TEXTWERTE Punkt 7).</summary>
    public IReadOnlyDictionary<string, object>? Angaben => _angaben; private Dictionary<string, object>? _angaben;
    public Abenteuerereignis Mit(params (string Name, object? Wert)[] werte) { Bergereignis.Trage(ref _angaben, werte); return this; }
    public bool WieAmBerg => Kennung.StartsWith("berg.", StringComparison.Ordinal);
    public static Abenteuerereignis Neu(string kennung, DateOnly tag, double uhr, double km, int gruppe, IReadOnlyList<int>? leute = null, IReadOnlyList<object>? werte = null)
    {
        leute ??= Array.Empty<int>(); werte ??= Array.Empty<object>(); var (l, w) = Abenteuerereignisse.Luecken(kennung);
        if (leute.Count != l || werte.Count != w) throw new ArgumentException($"{kennung} braucht {l} Beteiligte und {w} Werte, nicht {leute.Count} und {werte.Count}", nameof(kennung)); return new(kennung, tag, uhr, km, gruppe, leute, werte);
    }
    internal JsonArray Speichern() => new(Kennung, Tag.DayNumber, Uhr, Km, Gruppe, new JsonArray(Beteiligte.Select(x => (JsonNode?)x).ToArray()), new JsonArray(Werte.Select(x => (JsonNode?)(x is string s ? JsonValue.Create(s) : JsonValue.Create(Convert.ToDouble(x, CultureInfo.InvariantCulture)))).ToArray()), Zustand is { } z ? (int)z : null, Bergereignis.Speichern(_angaben));
    internal static Abenteuerereignis Laden(JsonNode n) { var a = n.AsArray(); return new(a[0]!.GetValue<string>(), DateOnly.FromDayNumber(a[1]!.GetValue<int>()), a[2]!.GetValue<double>(), a[3]!.GetValue<double>(), a[4]!.GetValue<int>(), a[5]!.AsArray().Select(x => x!.GetValue<int>()).ToArray(), a[6]!.AsArray().Select(x => x!.GetValueKind() == System.Text.Json.JsonValueKind.String ? (object)x.GetValue<string>() : x.GetValue<double>()).ToArray()) { Zustand = a.Count > 7 && a[7] is { } z ? (Zustandsart)z.GetValue<int>() : null, _angaben = a.Count > 8 ? Bergereignis.LadenAngaben(a[8]) : null }; }
}

/// <summary>Ereignisse, die es am Berg nicht gibt. Die Sätze dazu stehen in spiel/texte/abenteuer.en.json (S8.1b).</summary>
public static class Abenteuerereignisse
{
    /// <param name="Leute">Lücken für Beteiligte.</param>
    /// <param name="Werte">Lücken für Werte: ort, km, tage, zahl. begegnung ist keine Lücke, sondern das Wort aus gefahr_regeln, nach dem sich der Satz richtet.</param>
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
        new("abenteuer.handschuh_weg", false, new[] { "wer" }, Array.Empty<string>(), "Der Wind nimmt ihm einen Handschuh"),
        new("abenteuer.brille_weg", false, new[] { "wer" }, Array.Empty<string>(), "Seine Schneebrille ist weg"),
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
        // Die elf Gefahren (S8.1b)
        new("abenteuer.fluss", false, Keine, Keine, "Ein Fluss liegt quer im Weg"),
        new("abenteuer.wildwasser", false, Keine, Keine, "Reißendes Wasser liegt im Weg"),
        new("abenteuer.rinne", false, Keine, Keine, "Offenes Wasser zwischen den Schollen"),
        new("abenteuer.furt", false, Keine, Keine, "Sie finden eine gute Stelle über den Fluss"),
        new("abenteuer.feste_stelle", false, Keine, Keine, "Sie finden eine Stelle, an der das Eis trägt"),
        new("abenteuer.fluss_umweg", false, Keine, Keine, "Sie gehen am Fluss entlang, bis es besser geht, das kostet rund einen Tag"),
        new("abenteuer.fluss_durch", false, Keine, Keine, "Sie gehen hindurch, alle sind nass und heil"),
        new("abenteuer.mitgerissen", false, new[] { "wer" }, Keine, "Das Wasser reißt ihn mit"),
        new("abenteuer.rinne_umweg", false, Keine, Keine, "Sie gehen um das offene Wasser herum"),
        new("abenteuer.rinne_drueber", false, Keine, Keine, "Sie gehen über das dünne Eis, und es hält"),
        new("abenteuer.eingebrochen", false, new[] { "wer" }, Keine, "Er bricht durch das Eis ins Wasser"),
        new("abenteuer.drift_zurueck", false, Keine, new[] { "km" }, "Das Eis hat sie in der Nacht zurückgetrieben"),
        new("abenteuer.drift_vor", false, Keine, new[] { "km" }, "Das Eis hat sie in der Nacht nach vorn getrieben"),
        new("abenteuer.steil", false, Keine, Keine, "Ein steiles Stück, es geht gut"),
        new("abenteuer.abgerutscht", false, new[] { "wer" }, Keine, "Er rutscht an einer steilen Stelle ab"),
        new("abenteuer.eis_am_weg", false, Keine, Keine, "Der Weg ist vereist, es geht gut"),
        new("abenteuer.ausgerutscht", false, new[] { "wer" }, Keine, "Er rutscht auf dem Eis aus und fällt"),
        new("abenteuer.tier", true, Keine, new[] { "begegnung" }, "Sie sehen ein Tier, und nichts passiert"),
        new("abenteuer.tier_greift_an", false, new[] { "wer" }, new[] { "begegnung" }, "Ein Tier greift ihn an oder beißt ihn"),
        new("abenteuer.menschen", true, Keine, new[] { "begegnung" }, "Leute mit Waffen, und nichts passiert"),
        new("abenteuer.ueberfall", false, Keine, new[] { "begegnung" }, "Sie werden ausgeraubt und verlieren einen Teil der Vorräte"),
        new("abenteuer.angegriffen", false, new[] { "wer" }, Keine, "Er wird dabei verletzt"),
        new("abenteuer.kamel_tot", false, Keine, new[] { "zahl" }, "Kamele sterben, weil sie zu lange kein Wasser hatten"),
        new("abenteuer.essen_zurueck", false, Keine, new[] { "zahl" }, "Sie können nicht mehr alles tragen und lassen Essen zurück, zahl sind die Rationen"),
        new("abenteuer.wartet_am_brunnen", false, Keine, Keine, "Sie kommen vom Brunnen nicht mehr weg und warten dort auf Hirten"),
        new("abenteuer.hirten", false, Keine, Keine, "Hirten kommen zum Brunnen und nehmen sie mit, das Abenteuer ist vorbei"),
        new("abenteuer.holt_hilfe", false, new[] { "wer" }, Keine, "Er geht allein zum nächsten Dorf und holt Leute"),
        new("abenteuer.hilfe_aus_dorf", false, Keine, Keine, "Leute aus dem Dorf kommen und tragen den Verletzten hinaus, das Abenteuer ist vorbei"),
        new("abenteuer.auf_kamel", false, new[] { "wen" }, Keine, "Ein Kamel trägt einen, der nicht mehr gehen kann"),
    };
    private static readonly Dictionary<string, Art> _nach = Alle.ToDictionary(a => a.Kennung, StringComparer.Ordinal);
    public static Art? Finde(string kennung) => _nach.GetValueOrDefault(kennung);
    internal static (int Leute, int Werte) Luecken(string k) => _nach.TryGetValue(k, out var a) ? (a.Leute.Count, a.Werte.Count) : Bergereignisse.Hole(k) is var b ? (b.Leute.Count, b.Werte.Count) : default;
}
