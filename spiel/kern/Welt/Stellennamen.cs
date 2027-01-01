using System.Text.Json;

namespace MountainMaster.Kern.Welt;

/// <summary>Wie ein Ort in dieser Welt heißt, in beiden Sprachen, leer, wenn er hier keinen Namen hat. Bei Lagerplätzen dazu, wo er ist.</summary>
public sealed record Ortsname(string De, string En, string? Wo = null, string? WoEn = null);

/// <summary>
/// Stellen am Berg, die nach Menschen heißen (Merkliste 54, KARTEN-S 7), aus daten/stellen.json: Rinnen, Risse, Quergänge, Stufen, Pfeiler und Bänder. Bis jemand sie klettert, heißen sie nach ihrer Lage.
/// Lagerplätze und Punkte, in deren Namen so eine Stelle steckt, holen ihn sich von ihr. Berge, Hütten, Pässe und Gletscher stehen nicht darin, die behalten ihren echten Namen.
/// </summary>
public sealed class Stellennamen
{
    /// <param name="Ort">Nummer des Orts auf der Karte.</param>
    /// <param name="Ab">Seit wann sie in echt so heißt, 0, wenn sie nur beschrieben ist.</param>
    /// <param name="De">Muster für einen Namen, {Name} ist der Platz, leer ohne.</param>
    /// <param name="Routen">Die Routen der Karte, die hindurchgehen.</param>
    /// <param name="An">Sie gehört zu dieser Stelle und wechselt den Namen mit, sonst -1.</param>
    public sealed record Stelle(string Karte, int Ort, string Name, int Feld, int Ab, string Lage, string LageEn, string De, string En, int An, string Text, string TextEn, string Wo, string WoEn, string WoVorher, string WoVorherEn, string[] Routen)
    {
        /// <summary>Wer die erste Route durch sie klettert, nach dem kann sie heißen.</summary>
        public bool Frei => De.Length > 0 && An < 0 && (Ab == 0 || Ab >= Startregeln.ErstesJahr);
        public Ortsname Nach(string mensch) => new(De.Replace("{Name}", mensch, StringComparison.Ordinal), En.Replace("{Name}", mensch, StringComparison.Ordinal));
        /// <summary>So heißt sie, bevor sie jemand geklettert ist.</summary>
        public Ortsname NachLage => Lage.Length > 0 ? new(Lage, LageEn.Length > 0 ? LageEn : Lage) : new(Name, "");
    }
    private readonly Dictionary<string, Stelle[]> _karten = new(StringComparer.Ordinal);
    public Stellennamen(JsonElement d)
    {
        static string S(JsonElement e, string n) => e.TryGetProperty(n, out var v) ? v.GetString()! : ""; static int I(JsonElement e, string n, int sonst) => e.TryGetProperty(n, out var v) ? v.GetInt32() : sonst;
        foreach (var k in d.GetProperty("karten").EnumerateObject()) _karten[k.Name] = k.Value.EnumerateArray().Select(e => new Stelle(k.Name, I(e, "ort", -1), S(e, "name"), I(e, "feld", -1), I(e, "ab", 0), S(e, "lage"), S(e, "lage_en"), S(e, "de"), S(e, "en"), I(e, "an", -1), S(e, "text"), S(e, "text_en"), S(e, "wo"), S(e, "wo_en"), S(e, "wo_vorher"), S(e, "wo_vorher_en"), e.TryGetProperty("routen", out var r) ? r.EnumerateArray().Select(x => x.GetString()!).ToArray() : Array.Empty<string>())).ToArray();
    }
    public IReadOnlyList<Stelle> Auf(string karte) => _karten.GetValueOrDefault(karte) ?? Array.Empty<Stelle>();
    public IEnumerable<string> Karten => _karten.Keys;

    /// <summary>Eine einzelne Tour: der echte Name ab dem echten Jahr, vorher nach der Lage. Gibt nur, was anders heißt als auf der Karte.</summary>
    public IReadOnlyDictionary<int, Ortsname> FuerJahr(string karte, int jahr) => Alle(karte, s => s.Ab <= jahr ? null : s.NachLage, false);
    /// <summary>Die Karriere: Was vor 1963 benannt war, trägt den Namen aus dem Spiel, alles andere den dessen, der die erste Route hindurch geklettert ist, und bis dahin heißt es nach der Lage.</summary>
    /// <param name="wer">Der Nachname dazu, nichts, wenn die Stelle noch niemand benannt hat.</param>
    public IReadOnlyDictionary<int, Ortsname> FuerWelt(string karte, Func<Stelle, string?> wer) => Alle(karte, s => s.De.Length == 0 ? s.Ab is > 0 and < Startregeln.ErstesJahr ? new("", "") : s.Ab == 0 ? null : s.NachLage : wer(s) is { Length: > 0 } name ? s.Nach(name) : s.Ab == 0 ? null : s.NachLage, true);

    private IReadOnlyDictionary<int, Ortsname> Alle(string karte, Func<Stelle, Ortsname?> heisst, bool welt)
    {
        var aus = new Dictionary<int, Ortsname>(); var l = Auf(karte); foreach (var s in l) if (s.An < 0 && heisst(s) is { } n) aus[s.Ort] = n;
        foreach (var s in l)
        {
            if (s.An < 0) continue; var stelle = l.FirstOrDefault(x => x.Ort == s.An); if (stelle is null) { if (heisst(s with { An = -1, De = "" }) is { } selbst) aus[s.Ort] = selbst; continue; }
            if (!aus.TryGetValue(stelle.Ort, out var n)) continue;
            // Heißt die Stelle hier noch nach der Lage, hat die Karte dafür eine eigene Wendung, sonst wird der neue Name eingesetzt
            if (n == stelle.NachLage || n.De.Length == 0) { aus[s.Ort] = s.Lage.Length > 0 ? new(s.Lage, s.LageEn, s.WoVorher.Length > 0 ? s.WoVorher : null, s.WoVorherEn.Length > 0 ? s.WoVorherEn : null) : n; continue; }
            string Ein(string text, string name) => text.Replace("{Stelle}", name, StringComparison.Ordinal); string? Oder(string text, string name) => text.Length > 0 ? Ein(text, name) : null;
            aus[s.Ort] = new(s.Text.Length > 0 ? Ein(s.Text, n.De) : n.De, s.TextEn.Length > 0 ? Ein(s.TextEn, n.En) : n.En, Oder(s.Wo, n.De), Oder(s.WoEn, n.En));
        }
        return aus;
    }
}
