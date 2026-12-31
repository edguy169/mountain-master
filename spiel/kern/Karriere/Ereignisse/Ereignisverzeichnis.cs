using System.Text.Json;

namespace MountainMaster.Kern.Karriere.Ereignisse;

/// <summary>Ein Ereignis zuhause, wie es in daten/ereignisliste.json steht (WM7.3).</summary>
/// <param name="Kennung">Zum Beispiel zuhause.trennung.</param>
/// <param name="Wege">Wie der Spieler davon erfährt: frage, tagebuch, post, zeitung, rueckblick oder halt.</param>
/// <param name="Werte">Was der Text einsetzen oder unterscheiden kann: wer, wo, wann, wie viel, warum.</param>
/// <param name="Bedingungen">Danach geht das Ereignis anders aus oder klingt anders. Ohne Liste gilt jeder Wert.</param>
public sealed record Hausereignis(int Nr, string Kennung, IReadOnlyList<string> Wege, IReadOnlyList<string> Texte, IReadOnlyList<string> Antworten, IReadOnlyList<string> Werte, IReadOnlyDictionary<string, IReadOnlyList<string>> Bedingungen);

/// <summary>Sagt zu jedem Text, den der Spieler zuhause zu sehen bekommt, welches Ereignis das ist. Die Seiten und der Textchat gehen danach.</summary>
public sealed class Ereignisverzeichnis
{
    private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Datenbestand, Ereignisverzeichnis> Schon = new();
    public static Ereignisverzeichnis Von(Datenbestand d) => Schon.GetValue(d, x => new Ereignisverzeichnis(x));

    public IReadOnlyList<Hausereignis> Alle { get; }
    private readonly ILookup<string, Hausereignis> _nachText;

    private Ereignisverzeichnis(Datenbestand d)
    {
        static string[] L(JsonElement e) => e.EnumerateArray().Select(x => x.GetString()!).ToArray();
        Alle = d["ereignisliste"].GetProperty("ereignisse").EnumerateArray().Where(e => e.TryGetProperty("kennung", out var k) && k.GetString()!.StartsWith("zuhause.", StringComparison.Ordinal))
            .Select(e => new Hausereignis(e.GetProperty("nr").GetInt32(), e.GetProperty("kennung").GetString()!, L(e.GetProperty("weg")), L(e.GetProperty("texte")), L(e.GetProperty("antworten")), L(e.GetProperty("werte")),
                e.GetProperty("bedingungen").EnumerateObject().ToDictionary(p => p.Name, p => (IReadOnlyList<string>)L(p.Value), StringComparer.Ordinal))).ToArray();
        _nachText = Alle.SelectMany(e => e.Texte.Select(t => (t, e))).ToLookup(x => x.t, x => x.e, StringComparer.Ordinal);
    }

    /// <summary>Welches Ereignis ist das? Gehört ein Text zu mehreren, entscheiden die Bedingungen. Nichts, wenn der Text kein Ereignis ist, etwa der Name eines Berufs.</summary>
    public Hausereignis? Zu(TextRef t) => _nachText[t.Schluessel].FirstOrDefault(e => e.Bedingungen.All(b => b.Value.Count == 0 || !t.Werte.TryGetValue(b.Key, out string? w) || b.Value.Contains(w)));
}
