using System.Text.Json.Nodes;
using MountainMaster.Kern.Entscheiden;

namespace MountainMaster.Kern.Leiten;

/// <summary>
/// Was auf einer Tour zwischen den Leuten geschieht (P94, P130): Schwere Tage schweißen zusammen oder bringen auseinander, jeder Anlass je Paar einmal, und wer oft im selben Trupp ist, arbeitet gut zusammen. Das gilt auf jeder Tour, auch auf einer Expedition.
/// </summary>
public sealed class Zusammenhalt
{
    /// <summary>ANNAHME (Nachtrag S4e, Punkt 7): an so vielen Tagen einer Woche im selben Trupp.</summary>
    public const int TageImTrupp = 3;
    private readonly HashSet<int>[] _hatte = Enum.GetValues<Tourlage>().Select(_ => new HashSet<int>()).ToArray(); private readonly Dictionary<(int, int), int> _streit = new(), _tage = new(); private DateOnly _woche;
    private static (int, int) Paar(int a, int b) => a < b ? (a, b) : (b, a);
    /// <summary>So oft haben sich die zwei auf dieser Tour schon schwer gestritten und noch nicht vertragen.</summary>
    public int Streit(int a, int b) => _streit.GetValueOrDefault(Paar(a, b));
    public void Vertragen(int a, int b) { _streit.Remove(Paar(a, b)); _worum.Remove(Paar(a, b)); if (_zelt.GetValueOrDefault(Paar(a, b)) < 0) _zelt.Remove(Paar(a, b)); }
    /// <summary>Worum es beim letzten Streit der zwei ging, null, wenn er von vor der Tour ist.</summary>
    public Tourlage? Worum(int a, int b) => _worum.TryGetValue(Paar(a, b), out var l) ? l : null; private readonly Dictionary<(int, int), Tourlage> _worum = new();

    private readonly SortedSet<int> _tote = new();
    /// <summary>Um diesen Toten ging es auf dieser Tour noch nicht.</summary>
    public bool NeuerToter(int nummer) => _tote.Add(nummer);

    /// <summary>Ein schwerer Tag: Jedes Paar, das ihn zum ersten Mal erlebt, wächst zusammen, zerstreitet sich, oder es bleibt, wie es ist.</summary>
    /// <param name="folge">Wer mit wem, was, und wie stark es zählt.</param>
    public void Schwer(Tourlage lage, IEnumerable<Mitglied> wer, Beziehungsregeln r, Zufall w, Action<int, int, Folgeart, double> folge, Action<string, int[], (string, object?)[]> melde)
    {
        var hatte = _hatte[(int)lage]; var t = wer.Where(x => x.Lebt).ToArray(); if (t.Length < 2 || t.All(x => hatte.Contains(x.Nummer))) return;
        for (int i = 0; i < t.Length; i++) for (int j = i + 1; j < t.Length; j++)
        {
            int a = t[i].Nummer, b = t[j].Nummer; if (hatte.Contains(a) && hatte.Contains(b)) continue; var (zusammen, streit) = r.Chance(lage, t[i].Wesen, t[j].Wesen); double wurf = w.Random();
            if (lage == Tourlage.Sturmtage) { if (wurf < streit) _zelt[Paar(a, b)] = -1; else if (wurf < streit + zusammen) _zelt[Paar(a, b)] = 1; }
            if (wurf < streit) { int schon = Streit(a, b); _streit[Paar(a, b)] = schon + 1; folge(a, b, Folgeart.SchwererStreit, r.StreitMal(t[i].Wesen, t[j].Wesen, schon)); _worum[Paar(a, b)] = lage; melde("berg.streit", new[] { a, b }, new (string, object?)[] { ("grund", lage), ("wieder", schon > 0 ? true : null) }); if (lage == Tourlage.Sturmtage) melde("berg.zelt_eng", new[] { a }, new (string, object?)[] { ("mit", b) }); }
            else if (wurf < streit + zusammen) { folge(a, b, Folgeart.Zusammengewachsen, 1); if (lage == Tourlage.Sturmtage) melde("berg.zelt_freunde", new[] { a }, new (string, object?)[] { ("mit", b) }); }
        }
        foreach (var x in t) hatte.Add(x.Nummer);
    }

    private readonly Dictionary<(int, int), int> _zelt = new();
    /// <summary>Je länger sie im Sturm im selben Zelt sitzen, desto stärker (P50): Nach dem dritten Tag wächst jeden Tag noch einmal ein Stück davon dazu, was da zwischen ihnen geschehen ist. ANNAHME: je Tag ein Drittel, weil drei Tage einen Anlass ergeben.</summary>
    public void NochEinTag(IEnumerable<Mitglied> wer, Action<int, int, Folgeart, double> folge)
    {
        var t = wer.Where(x => x.Lebt).Select(x => x.Nummer).ToHashSet(); foreach (var ((a, b), wie) in _zelt.OrderBy(x => x.Key).ToArray()) if (t.Contains(a) && t.Contains(b)) folge(a, b, wie > 0 ? Folgeart.Zusammengewachsen : Folgeart.SchwererStreit, 1.0 / 3);
    }

    /// <summary>Sie waren heute im selben Trupp unterwegs. Beim dritten Tag einer Woche zählt es, danach erst wieder in der nächsten.</summary>
    public void ImTrupp(DateOnly tag, IReadOnlyList<int> wer, Action<int, int, Folgeart, double> folge)
    {
        if (_woche == default) _woche = tag; if (tag.DayNumber - _woche.DayNumber >= 7) { _tage.Clear(); _woche = _woche.AddDays((tag.DayNumber - _woche.DayNumber) / 7 * 7); }
        for (int i = 0; i < wer.Count; i++) for (int j = i + 1; j < wer.Count; j++) if ((_tage[Paar(wer[i], wer[j])] = _tage.GetValueOrDefault(Paar(wer[i], wer[j])) + 1) == TageImTrupp) folge(wer[i], wer[j], Folgeart.GutZusammengearbeitet, 1);
    }

    private static JsonArray Feld(Dictionary<(int, int), int> d) => new(d.OrderBy(x => x.Key).Select(x => (JsonNode?)new JsonArray(x.Key.Item1, x.Key.Item2, x.Value)).ToArray());
    public JsonObject? Speichern() => _streit.Count + _tage.Count + _zelt.Count + _hatte.Sum(h => h.Count) + _tote.Count == 0 && _woche == default ? null : new() { ["streit"] = Feld(_streit), ["tage"] = Feld(_tage), ["woche"] = _woche.DayNumber, ["hatte"] = new JsonArray(_hatte.Select(h => (JsonNode?)new JsonArray(h.Order().Select(n => (JsonNode?)n).ToArray())).ToArray()), ["tote"] = new JsonArray(_tote.Select(n => (JsonNode?)n).ToArray()), ["worum"] = Feld(_worum.ToDictionary(x => x.Key, x => (int)x.Value)), ["zelt"] = Feld(_zelt) };
    public void Laden(JsonObject? o)
    {
        if (o is null) return; static void In(JsonNode? n, Dictionary<(int, int), int> d) { foreach (var x in n!.AsArray()) d[(x![0]!.GetValue<int>(), x[1]!.GetValue<int>())] = x[2]!.GetValue<int>(); }
        In(o["streit"], _streit); In(o["tage"], _tage); _woche = DateOnly.FromDayNumber(o["woche"]!.GetValue<int>()); var h = o["hatte"]!.AsArray(); for (int i = 0; i < h.Count; i++) foreach (var n in h[i]!.AsArray()) _hatte[i].Add(n!.GetValue<int>()); if (o["zelt"] is JsonArray ze) In(ze, _zelt); if (o["tote"] is JsonArray to) foreach (var n in to) _tote.Add(n!.GetValue<int>()); if (o["worum"] is JsonArray wo) foreach (var n in wo) _worum[(n![0]!.GetValue<int>(), n[1]!.GetValue<int>())] = (Tourlage)n[2]!.GetValue<int>();
    }
}
