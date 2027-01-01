using System.Globalization;
using System.Text.Json.Nodes;
using MountainMaster.Kern.Entscheiden;
using Bergereignis = MountainMaster.Kern.Entscheiden.Bergereignis;

namespace MountainMaster.Kern.Szenen;

/// <summary>
/// Was auf dieser Tour schon geschehen ist, damit ein späterer Text darauf zurückkommen kann (TEXTWERTE Punkt 4, Textregeln Abschnitt 10): das angeschlagene Knie, die verlorene Brille, die Leute von gestern.
/// Gemerkt wird jede Kennung, die der Kletterer des Spielers mitbekommt, auch wenn kein Satz dazu kam, dazu die Kennung mit Verletzung, Teil oder Ursache und die Wörter, die sich ein Text selbst merkt.
/// </summary>
public sealed class Tourgedaechtnis
{
    // Je Wort und Person, wann es zuerst und zuletzt war, in Stunden seit dem ersten Tag des Kalenders. Person 0 heißt, es ging um niemanden oder um alle
    private readonly Dictionary<(string Was, int Wer), (double Zuerst, double Zuletzt)> _war = new(); private readonly HashSet<string> _einmal = new(StringComparer.Ordinal);

    public void Merke(string was, int? wer, double wann)
    {
        foreach (int p in wer is > 0 and var w ? new[] { 0, w } : new[] { 0 }) _war[(was, p)] = _war.TryGetValue((was, p), out var x) ? (x.Zuerst, Math.Max(x.Zuletzt, wann)) : (wann, wann);
    }
    internal void Merke(Bergereignis e)
    {
        double wann = e.Tag.DayNumber * 24 + e.Uhr; var wer = e.Beteiligte.Count == 0 ? new int?[] { null } : e.Beteiligte.Select(x => (int?)x).ToArray(); var worte = new List<string> { e.Kennung };
        for (int i = 0; i < e.Art.Werte.Count; i++) if (e.Art.Werte[i] is "verletzung" or "teil" or "ursache") worte.Add(e.Kennung + ":" + Erzaehler.Wort(e.Werte[i])); foreach (string n in new[] { "verletzung", "ding" }) if (e.Angaben?.GetValueOrDefault(n) is string s && !worte.Contains(e.Kennung + ":" + s)) worte.Add(e.Kennung + ":" + s);
        foreach (string was in worte) foreach (var p in wer) Merke(was, p, wann); if (Verluste.Contains(e.Kennung)) Merke("verlust", null, wann); else if (Ungluecke.Contains(e.Kennung)) Merke("unglueck", null, wann);
    }
    /// <summary>Auf einem Abenteuer, aus dem Tagebuch. Dort steht alles, was ihnen geschah.</summary>
    internal void Merke(string kennung, IReadOnlyList<int> leute, string? verletzung, double wann) { foreach (string was in verletzung is null ? new[] { kennung } : new[] { kennung, kennung + ":" + verletzung }) { if (leute.Count == 0) Merke(was, null, wann); else foreach (int p in leute) Merke(was, p, wann); } }
    /// <param name="wer">Um wen es jetzt geht.</param>
    public bool Gilt(Vorherbedingung v, int? wer, double jetzt)
    {
        // Was gerade eben erst geschieht, ist noch nicht vorher. Verlangt ein Text, dass etwas nicht geschah, zählt auch das von eben
        bool da = (!v.Derselbe || wer is not null) && _war.TryGetValue((v.War, v.Derselbe ? wer!.Value : 0), out var x) && (jetzt - (x.Zuletzt < jetzt ? x.Zuletzt : x.Zuerst)) is var h && (h > 0 || v.Nicht && h == 0) && h >= v.StundenAb && h <= v.StundenBis; return da != v.Nicht;
    }
    /// <summary>Diese zwei Wörter merkt sich jede Tour von selbst: „verlust“, wenn jemand tot, zurückgelassen oder verschollen ist, „unglueck“ nach einer schweren Verletzung oder Notlage. Ein Text, der dann nicht mehr passt, sagt vorher mit nicht.</summary>
    public static readonly IReadOnlySet<string> VonSelbst = new HashSet<string>(StringComparer.Ordinal) { "verlust", "unglueck" };
    private static readonly HashSet<string> Verluste = new(StringComparer.Ordinal) { "berg.tot", "berg.absturz", "berg.absturz_seilschaft", "berg.seilschaft_tot", "berg.zurueckgelassen", "berg.suche_aufgegeben", "berg.zurueck_ohne", "berg.rettung_gescheitert", "berg.gefunden_tot" }, Ungluecke = new(StringComparer.Ordinal) { "berg.verletzt_schwer", "berg.braucht_hilfe", "berg.sitzt_fest", "berg.verschuettet", "berg.in_der_spalte", "berg.vermisst" };
    /// <summary>Wann und bei wem ein Wort zuletzt vorkam, in Stunden seit dem ersten Tag des Kalenders.</summary>
    internal (int Wer, double Wann)? Letztes(string was) => _war.Where(x => x.Key.Was == was).Select(x => ((int, double)?)(x.Key.Wer, x.Value.Zuletzt)).OrderByDescending(x => x!.Value.Item2).ThenByDescending(x => x!.Value.Item1).FirstOrDefault();
    /// <summary>Das erste Mal auf dieser Tour?</summary>
    internal bool Erstmals(string was) => _einmal.Add(was);
    public bool Verlust => _war.ContainsKey(("verlust", 0));
    /// <summary>Kam diese auffällige Fassung auf dieser Tour schon?</summary>
    public bool Schon(string einmal) => _einmal.Contains(einmal);
    internal void Gelesen(Bergfassung f, int? wer, double wann) { if (f.Einmal is { } e) _einmal.Add(e); if (f.Merkt is { } m) Merke(m, wer, wann); }

    internal void Wie(Tourgedaechtnis alt) { foreach (var (k, v) in alt._war) _war[k] = v; _einmal.UnionWith(alt._einmal); }
    internal JsonObject Speichern() => new() { ["war"] = new JsonArray(_war.OrderBy(x => x.Key.Was, StringComparer.Ordinal).ThenBy(x => x.Key.Wer).Select(x => (JsonNode?)new JsonArray(x.Key.Was, x.Key.Wer, x.Value.Zuerst, x.Value.Zuletzt)).ToArray()), ["einmal"] = new JsonArray(_einmal.Order(StringComparer.Ordinal).Select(x => (JsonNode?)x).ToArray()) };
    internal void Laden(JsonNode? n) { _war.Clear(); _einmal.Clear(); if (n is not JsonObject o) return; foreach (var x in o["war"]!.AsArray()) _war[(x![0]!.GetValue<string>(), x[1]!.GetValue<int>())] = (x[2]!.GetValue<double>(), x[3]!.GetValue<double>()); foreach (var x in o["einmal"]!.AsArray()) _einmal.Add(x!.GetValue<string>()); }
}

/// <summary>Die Wörter für er und sie. {er}, {ihn}, {ihm}, {sein}, {seine}, {seinen}, {seinem}, {seiner} und {sich} meinen den, um den es geht (wer), mit _wen dahinter den anderen, mit dem Namen eines Werts den, der dort steht ({er_helfer}).</summary>
public static class Fuerwort
{
    private static readonly Dictionary<string, (string M, string F, string He, string She)> Worte = new(StringComparer.Ordinal)
    {
        ["er"] = ("er", "sie", "he", "she"), ["ihn"] = ("ihn", "sie", "him", "her"), ["ihm"] = ("ihm", "ihr", "him", "her"), ["sich"] = ("sich", "sich", "himself", "herself"),
        ["sein"] = ("sein", "ihr", "his", "her"), ["seine"] = ("seine", "ihre", "his", "her"), ["seinen"] = ("seinen", "ihren", "his", "her"), ["seinem"] = ("seinem", "ihrem", "his", "her"), ["seiner"] = ("seiner", "ihrer", "his", "her"),
    };
    private static (string Wort, string Wer) Teile(string luecke) { int i = luecke.IndexOf('_'); return i < 0 ? (luecke, "wer") : (luecke[..i], luecke[(i + 1)..]); }
    public static bool Ist(string luecke) => Worte.ContainsKey(Teile(luecke).Wort);
    /// <summary>Von wem dieses Wort redet: wer, wen oder der Name eines Werts.</summary>
    public static string Von(string luecke) => Teile(luecke).Wer;
    public static string Hole(string luecke, bool frau, bool englisch) { var w = Worte[Teile(luecke).Wort]; return englisch ? frau ? w.She : w.He : frau ? w.F : w.M; }
    public static IEnumerable<string> Alle => Worte.Keys;
}
