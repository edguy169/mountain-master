using System.Text.Json;

namespace MountainMaster.Kern;

/// <summary>
/// In welcher Lage ein Ereignis am Berg erzählt wird. Was nicht bekannt ist, bleibt leer, dann passt keine Fassung, die es verlangt.
/// Was die Wörter heißen, steht in daten/ereignisliste.json unter am_berg.bedingungen.
/// </summary>
/// <param name="Person">du (der Spieler ist wer), dich (der Spieler ist wen) oder er (es geht um andere).</param>
/// <param name="Wetter">Alles, was gerade gilt, etwa schneefall und wind.</param>
/// <param name="Eigenschaften">Eigenschaften dessen, der spricht oder um den es geht.</param>
/// <param name="Zustaende">Verletzung oder Krankheit, um die es geht, beim Versorgen verbunden oder geschient.</param>
public sealed record Berglage(
    string? Person = null, string? Gelaende = null, IReadOnlyCollection<string>? Wetter = null, string? Zeit = null, IReadOnlyCollection<string>? Eigenschaften = null,
    bool? Allein = null, int? Jahr = null, double? Hoehe = null, string? Richtung = null, bool SchneeLiegt = false, string? Schnee = null, string? Teil = null,
    IReadOnlyCollection<string>? Zustaende = null, string? Unterkunft = null, string? Ursache = null, string? Stelle = null, string? Hilfe = null)
{
    /// <summary>Nur auf Abenteuern: eis, packeis, wueste, dschungel oder land.</summary>
    public string? Gegend { get; init; }
    /// <summary>Nur auf Abenteuern: welches Tier oder welche Leute, das Wort aus daten/abenteuer.json.</summary>
    public string? Wer { get; init; }
    /// <summary>Was sie dabeihaben oder was gerade war: seil, zelt, schlitten, handschuhe, kocher, geschlafen, raeuber_gestern. Eine Fassung mit „mit“ passt nur, wenn alles davon stimmt (FIX-13, Fund 100 und 102).</summary>
    public IReadOnlyCollection<string>? Mit { get; init; }
    /// <summary>So viele sind beisammen, der Spieler mitgezählt. Fehlt sie, passt keine Fassung, die genau zwei oder mindestens drei verlangt.</summary>
    public int? Zahl { get; init; }
    /// <summary>Was dem Ereignis sonst noch mitgegeben ist, für „wenn“ und für die Lücken (TEXTWERTE). Die Namen stehen in Bergangaben.</summary>
    public IReadOnlyDictionary<string, object>? Angaben { get; init; }
    /// <summary>Was auf dieser Tour schon geschehen ist, für „vorher“ und „einmal“.</summary>
    public Szenen.Tourgedaechtnis? Gedaechtnis { get; init; }
    /// <summary>Um wen es geht, und wann, in Stunden seit dem ersten Tag des Kalenders.</summary>
    public int? Um { get; init; } public double Wann { get; init; }
    /// <summary>Kann dieser kleine Verlust hier wirklich eintreten? Ohne Antwort passt keine Fassung, die etwas wegnimmt.</summary>
    public Func<string, bool>? Kann { get; init; }
}

/// <summary>Eine Bedingung unter „wenn“: ein Wort, das stimmen muss, eine Zahl von bis, oder nur, ob es den Wert gibt.</summary>
public sealed record Wertbedingung(string Name, string[]? Worte, double Ab = double.MinValue, double Bis = double.MaxValue, bool? Da = null)
{
    public bool Gilt(IReadOnlyDictionary<string, object>? a)
    {
        object? w = null; bool da = a?.TryGetValue(Name, out w) == true; if (Da is { } soll) return (da && w is not Entscheiden.Bergangaben.Ich) == soll; if (!da) return false;
        return Worte is not null ? w is string s && Array.IndexOf(Worte, s) >= 0 : w is not string && Convert.ToDouble(w, System.Globalization.CultureInfo.InvariantCulture) is var z && z >= Ab && z <= Bis;
    }
}
/// <summary>Eine Bedingung unter „vorher“: Das muss auf dieser Tour schon geschehen sein.</summary>
/// <param name="War">Eine Kennung (berg.sturz), eine Kennung mit Verletzung, Teil oder Ursache (berg.verletzt_leicht:knie) oder ein Wort, das sich eine andere Fassung mit „merkt“ gemerkt hat.</param>
/// <param name="Derselbe">Es muss dieselbe Person sein wie jetzt.</param>
/// <param name="Nicht">Es darf gerade nicht geschehen sein.</param>
public sealed record Vorherbedingung(string War, bool Derselbe = false, double StundenAb = 0, double StundenBis = double.MaxValue, bool Nicht = false);

/// <summary>Eine Fassung eines Ereignisses: ihr Schlüssel (Kennung und Nummer) und wann sie passt.</summary>
public sealed class Bergfassung
{
    private readonly (string Was, string[] Werte)[] _worte;
    private readonly int _jahrAb, _jahrBis, _hoeheAb;

    public string Schluessel { get; }
    /// <summary>Der Satz ist wörtlich gesprochen, von wer.</summary>
    public bool Gesprochen { get; }
    /// <summary>du, dich, er oder null, wenn sie für alle passt.</summary>
    public string? Person { get; }
    /// <summary>So viele Bedingungen hat sie, die Person nicht mitgezählt. Mehr heißt, sie passt genauer.</summary>
    public int Genau => _grund + Wenn.Count + 2 * Vorher.Count; private readonly int _grund;
    /// <summary>Alle Bedingungen mit Wörtern, für die Prüfung.</summary>
    public IReadOnlyList<(string Was, string[] Werte)> Worte => _worte;
    public int JahrAb => _jahrAb;
    public int JahrBis => _jahrBis;
    public int HoeheAb => _hoeheAb;
    public IReadOnlyList<Wertbedingung> Wenn { get; internal init; } = Array.Empty<Wertbedingung>();
    public IReadOnlyList<Vorherbedingung> Vorher { get; internal init; } = Array.Empty<Vorherbedingung>();
    /// <summary>Höchstens einmal je Tour. Fassungen mit demselben Wort zählen zusammen.</summary>
    public string? Einmal { get; internal init; }
    /// <summary>Das merkt sich die Tour, wenn dieser Satz gelesen wird.</summary>
    public string? Merkt { get; internal init; }
    /// <summary>Das nimmt das Spiel wirklich weg, wenn dieser Satz gelesen wird: hammer, handschuh, brille, pickel oder essen.</summary>
    public string? Verlust { get; internal init; }
    /// <summary>Werte, die im Satz stehen. Fehlt einer, passt die Fassung nicht, so bleibt nie eine Lücke leer.</summary>
    public IReadOnlyList<string> Luecken { get; internal set; } = Array.Empty<string>();
    /// <summary>Steht darin, wo es geschah?</summary>
    public bool MitOrt { get; internal set; }

    internal Bergfassung(string schluessel, string? person, bool gesprochen, IReadOnlyList<(string, string[])> worte, int jahrAb, int jahrBis, int hoeheAb)
    {
        Schluessel = schluessel; Person = person; Gesprochen = gesprochen; _worte = worte.ToArray(); _jahrAb = jahrAb; _jahrBis = jahrBis; _hoeheAb = hoeheAb;
        _grund = _worte.Length + (jahrAb > int.MinValue || jahrBis < int.MaxValue ? 1 : 0) + (hoeheAb > int.MinValue ? 1 : 0);
    }

    public bool Passt(Berglage l)
    {
        if (Person is not null && Person != l.Person) return false;
        if ((_jahrAb > int.MinValue || _jahrBis < int.MaxValue) && !(l.Jahr >= _jahrAb && l.Jahr <= _jahrBis)) return false;
        if (_hoeheAb > int.MinValue && !(l.Hoehe >= _hoeheAb)) return false;
        foreach (var (was, werte) in _worte)
        {
            bool ja = was switch
            {
                "gelaende" => Eins(werte, l.Gelaende), "wetter" => Mehrere(werte, l.Wetter), "zeit" => Eins(werte, l.Zeit), "eigenschaft" => Mehrere(werte, l.Eigenschaften),
                "leute" => werte[0] switch { "zweit" => l.Zahl == 2, "viele" => l.Zahl >= 3, _ => l.Allein is bool a && werte[0] == (a ? "allein" : "gruppe") }, "richtung" => Eins(werte, l.Richtung), "boden" => l.SchneeLiegt == (werte[0] == "schnee"),
                "schnee" => Eins(werte, l.Schnee), "teil" => Eins(werte, l.Teil), "zustand" => Mehrere(werte, l.Zustaende), "unterkunft" => Eins(werte, l.Unterkunft),
                "ursache" => Eins(werte, l.Ursache), "stelle" => Eins(werte, l.Stelle), "hilfe" => Eins(werte, l.Hilfe), "gegend" => Eins(werte, l.Gegend), "wer" => Eins(werte, l.Wer), "mit" => l.Mit is { } m && Array.TrueForAll(werte, w => m.Contains(w)),
                _ => false,
            };
            if (!ja) return false;
        }
        foreach (var w in Wenn) if (!w.Gilt(l.Angaben)) return false; foreach (string n in Luecken) if (!Entscheiden.Bergangaben.Nennbar(l.Angaben, n)) return false;
        foreach (var v in Vorher) if (!(l.Gedaechtnis?.Gilt(v, l.Um, l.Wann) ?? v.Nicht)) return false; if (Einmal is not null && l.Gedaechtnis?.Schon(Einmal) == true) return false;
        return Verlust is null || l.Kann?.Invoke(Verlust) == true;
    }

    private static bool Eins(string[] werte, string? ist) => ist is not null && Array.IndexOf(werte, ist) >= 0;
    private static bool Mehrere(string[] werte, IReadOnlyCollection<string>? ist)
    {
        if (ist is null) return false;
        foreach (string w in ist) if (Array.IndexOf(werte, w) >= 0) return true;
        return false;
    }
}

/// <summary>
/// Die Texte der Ereignisse am Berg (P39, P258). Sie stehen in spiel/texte/berg.en.json, je Kennung mehrere Fassungen mit Nummer.
/// Eine Fassung ist ein Satz oder ein Objekt mit text und den Bedingungen, wann sie passt. In berg.de.json (kommt mit S7.3) stehen
/// unter derselben Kennung und Nummer nur die Sätze, solange einer fehlt, gilt der englische. Gelesen wird nur beim Start.
/// </summary>
public sealed class Bergtexte
{
    public const string Vorsilbe = "berg.";
    public static readonly IReadOnlySet<string> Bedingungen = new HashSet<string>(StringComparer.Ordinal)
    {
        "person", "spricht", "gelaende", "boden", "wetter", "zeit", "eigenschaft", "leute", "richtung", "schnee", "hoehe_ab", "jahr_ab", "jahr_bis", "teil", "zustand", "unterkunft", "ursache", "stelle", "hilfe", "mit",
        "wenn", "vorher", "einmal", "merkt", "verlust",
    };
    /// <summary>Diese Lücken gibt es überall, sie brauchen keinen eigenen Wert: die festen und die Wörter für er und sie.</summary>
    public static readonly IReadOnlySet<string> FesteLuecken = new HashSet<string>(StringComparer.Ordinal) { "wer", "wen", "ort", "uhr", "linie", "km", "tage_reise" };
    private static readonly System.Text.RegularExpressions.Regex Luecke = new(@"\{(\w+)\}", System.Text.RegularExpressions.RegexOptions.Compiled);
    /// <summary>{Wo} und {wo} ist dieselbe Lücke, nur groß geschrieben.</summary>
    internal static string Klein(string luecke) => luecke.Length > 0 && char.IsUpper(luecke[0]) ? char.ToLowerInvariant(luecke[0]) + luecke[1..] : luecke;
    internal static bool MitOrt(string satz) => Luecke.Matches(satz).Any(m => Szenen.Ortswendungen.Lueckenwert(Klein(m.Groups[1].Value)) == "");
    /// <summary>Die Werte, die ein Satz über die festen Lücken hinaus braucht.</summary>
    internal static string[] Gebraucht(string satz) => Luecke.Matches(satz).Select(m => Klein(m.Groups[1].Value)).Where(x => !FesteLuecken.Contains(x) && !Szenen.Fuerwort.Ist(x)).Select(x => Szenen.Ortswendungen.Lueckenwert(x) ?? x).Where(x => x.Length > 0).Distinct().ToArray();

    /// <summary>Dazu kommen diese in abenteuer.en.json (S8.1b).</summary>
    public static readonly IReadOnlySet<string> NurAufAbenteuern = new HashSet<string>(StringComparer.Ordinal) { "gegend", "wer" };
    public const string VorsilbeAbenteuer = "abenteuer.";

    private readonly Dictionary<string, Bergfassung[]> _fassungen = new(StringComparer.Ordinal);
    private readonly Dictionary<string, HashSet<string>> _braucht = new(StringComparer.Ordinal);
    /// <summary>Kommt dieser Wert in einer Fassung dieser Kennung vor? Was teuer ist, wird nur dann ausgerechnet.</summary>
    public bool Braucht(string kennung, string name) => _braucht.TryGetValue(kennung, out var b) && b.Contains(name);

    private readonly Dictionary<string, string> _en = new(StringComparer.Ordinal), _de = new(StringComparer.Ordinal);

    public IReadOnlyCollection<string> Kennungen => _fassungen.Keys;
    public bool Gibt(string schluessel) => _fassungen.ContainsKey(schluessel) || _en.ContainsKey(schluessel);
    public IReadOnlyList<Bergfassung> Fassungen(string kennung) => _fassungen.TryGetValue(kennung, out var f) ? f : Array.Empty<Bergfassung>();

    /// <summary>Alle Fassungen, die in dieser Lage stimmen. Welche davon kommt, entscheidet die Szene (S5.1), damit sich nichts schnell wiederholt.</summary>
    public List<Bergfassung> Passende(string kennung, Berglage lage)
    {
        var l = new List<Bergfassung>();
        foreach (var f in Fassungen(kennung)) if (f.Passt(lage)) l.Add(f);
        return l;
    }

    /// <summary>Die Fassung zu einem Schlüssel mit Nummer, null wenn es keine vom Berg ist.</summary>
    public Bergfassung? Fassung(string schluessel) { int i = schluessel.LastIndexOf('_'); if (i < 0) return null; foreach (var f in Fassungen(schluessel[..i])) if (f.Schluessel == schluessel) return f; return null; }

    /// <summary>Der englische Satz einer Fassung, egal welche Sprache eingestellt ist.</summary>
    public string Englisch(string fassung) => _en[fassung];

    /// <summary>
    /// Der englische und der deutsche Satz zu einem Schlüssel. Bei einer Kennung ohne Nummer ist es die erste Fassung, die in jeder Lage stimmt,
    /// sonst die erste. Der deutsche ist null, solange es ihn nicht gibt.
    /// </summary>
    internal bool Satz(string schluessel, out string en, out string? de)
    {
        if (_fassungen.TryGetValue(schluessel, out var f)) schluessel = (Array.Find(f, x => x.Genau == 0 && x.Person is null) ?? f[0]).Schluessel;
        de = _de.GetValueOrDefault(schluessel);
        return _en.TryGetValue(schluessel, out en!);
    }

    /// <param name="name">berg oder abenteuer.</param>
    internal static Bergtexte Lade(string ordner, LadeBericht b, string name = "berg")
    {
        var t = new Bergtexte();
        string enDatei = $"texte/{name}.en.json", deDatei = $"texte/{name}.de.json"; bool berg = name == "berg";
        if (Lies(Path.Combine(ordner, name + ".en.json"), enDatei, b, berg) is JsonDocument en)
            using (en)
                foreach (var ereignis in en.RootElement.EnumerateObject())
                {
                    if (ereignis.Value.ValueKind != JsonValueKind.Object) { b.Hinweis(enDatei, "texte.kein_text", ("schluessel", ereignis.Name)); continue; }
                    var liste = new List<Bergfassung>();
                    foreach (var p in ereignis.Value.EnumerateObject())
                    {
                        string k = ereignis.Name + "_" + p.Name;
                        if (Fassung(k, p.Value, !berg, out string text) is Bergfassung f) { liste.Add(f); t._en[k] = text; if (berg) { f.Luecken = Gebraucht(text); f.MitOrt = MitOrt(text); } if (f.Luecken.Count + f.Wenn.Count > 0) { if (!t._braucht.TryGetValue(ereignis.Name, out var br)) t._braucht[ereignis.Name] = br = new(StringComparer.Ordinal); br.UnionWith(f.Luecken); br.UnionWith(f.Wenn.Select(w => w.Name)); } }
                        else b.Hinweis(enDatei, "texte.kein_text", ("schluessel", k));
                    }
                    if (liste.Count > 0) t._fassungen[ereignis.Name] = liste.ToArray();
                }
        if (File.Exists(Path.Combine(ordner, name + ".de.json")) && Lies(Path.Combine(ordner, name + ".de.json"), deDatei, b, false) is JsonDocument de)
            using (de)
                foreach (var ereignis in de.RootElement.EnumerateObject())
                {
                    if (ereignis.Value.ValueKind != JsonValueKind.Object) { b.Hinweis(deDatei, "texte.kein_text", ("schluessel", ereignis.Name)); continue; }
                    foreach (var p in ereignis.Value.EnumerateObject())
                    {
                        string k = ereignis.Name + "_" + p.Name;
                        if (p.Value.ValueKind != JsonValueKind.String) b.Hinweis(deDatei, "texte.kein_text", ("schluessel", k));
                        else if (!t._en.TryGetValue(k, out string? englisch)) b.Hinweis(deDatei, "texte.unbekannter_schluessel", ("schluessel", k));
                        else if (p.Value.GetString() is { Length: > 0 } satz)   // leer heißt: noch nicht übersetzt
                        {
                            if (Gleich(englisch, satz, berg)) t._de[k] = satz;
                            else b.Hinweis(deDatei, "texte.luecken", ("schluessel", k));
                        }
                    }
                }
        return t;
    }

    /// <summary>Beide Sätze brauchen dieselben Werte. Wie ein Ort oder er und sie darin stehen, darf verschieden sein, denn die Sätze sind anders gebaut.</summary>
    private static bool Gleich(string en, string de, bool berg)
    {
        static HashSet<string> Nur(string s) => Texte.Luecken(s).Select(Klein).Where(x => !Szenen.Fuerwort.Ist(x) && !Szenen.Ortswendungen.Ist(x)).ToHashSet(StringComparer.Ordinal); if (berg) return Nur(en).SetEquals(Nur(de)) && Gebraucht(de).All(Gebraucht(en).Contains);
        // Auf dem Abenteuer dürfen sich nur die Fürwörter unterscheiden, im Deutschen braucht man sie an anderen Stellen
        static HashSet<string> Ohne(string s) => Texte.Luecken(s).Where(x => !Szenen.Fuerwort.Ist(Klein(x))).ToHashSet(StringComparer.Ordinal); return Ohne(en).SetEquals(Ohne(de)) && Gebraucht(de).All(Gebraucht(en).Contains);
    }

    /// <summary>Liest „wenn“. Der Name allein verlangt ein Wort, mit _ab und _bis eine Zahl, mit true oder false, dass es den Wert gibt.</summary>
    private static List<Wertbedingung>? Wenn(JsonElement v)
    {
        if (v.ValueKind != JsonValueKind.Object) return null; var l = new List<Wertbedingung>();
        foreach (var p in v.EnumerateObject())
            if (p.Value.ValueKind == JsonValueKind.Number) { bool ab = p.Name.EndsWith("_ab", StringComparison.Ordinal), bis = p.Name.EndsWith("_bis", StringComparison.Ordinal); string n = ab ? p.Name[..^3] : bis ? p.Name[..^4] : p.Name; double z = p.Value.GetDouble(); l.Add(new(n, null, bis ? double.MinValue : z, ab ? double.MaxValue : z)); }
            else if (p.Value.ValueKind is JsonValueKind.True or JsonValueKind.False) l.Add(new(p.Name, null, Da: p.Value.GetBoolean()));
            else if (p.Value.ValueKind == JsonValueKind.String) l.Add(new(p.Name, new[] { p.Value.GetString()! }));
            else if (p.Value.ValueKind == JsonValueKind.Array && p.Value.GetArrayLength() > 0 && p.Value.EnumerateArray().All(x => x.ValueKind == JsonValueKind.String)) l.Add(new(p.Name, p.Value.EnumerateArray().Select(x => x.GetString()!).ToArray())); else return null;
        return l;
    }
    /// <summary>Liest „vorher“: ein Wort, ein Objekt mit war, derselbe, stunden_ab, stunden_bis und nicht, oder mehrere davon.</summary>
    private static List<Vorherbedingung>? Vorher(JsonElement v)
    {
        var l = new List<Vorherbedingung>(); foreach (var x in v.ValueKind == JsonValueKind.Array ? v.EnumerateArray().ToArray() : new[] { v })
        {
            if (x.ValueKind == JsonValueKind.String) { l.Add(new(x.GetString()!)); continue; } if (x.ValueKind != JsonValueKind.Object || !x.TryGetProperty("war", out var war) || war.ValueKind != JsonValueKind.String) return null; var b = new Vorherbedingung(war.GetString()!);
            foreach (var p in x.EnumerateObject()) { switch (p.Name) { case "war": break; case "derselbe": b = b with { Derselbe = p.Value.GetBoolean() }; break; case "nicht": b = b with { Nicht = p.Value.GetBoolean() }; break; case "stunden_ab": b = b with { StundenAb = p.Value.GetDouble() }; break; case "stunden_bis": b = b with { StundenBis = p.Value.GetDouble() }; break; default: return null; } } l.Add(b);
        }
        return l;
    }

    /// <summary>Liest eine Fassung. null heißt, sie hat keinen Text oder eine Bedingung, die das Spiel nicht kennt.</summary>
    private static Bergfassung? Fassung(string schluessel, JsonElement e, bool abenteuer, out string text)
    {
        text = "";
        if (e.ValueKind == JsonValueKind.String) { text = e.GetString()!; return text.Length == 0 ? null : new Bergfassung(schluessel, null, false, Array.Empty<(string, string[])>(), int.MinValue, int.MaxValue, int.MinValue); }
        if (e.ValueKind != JsonValueKind.Object) return null;
        string? person = null; bool spricht = false; int jahrAb = int.MinValue, jahrBis = int.MaxValue, hoeheAb = int.MinValue;
        var worte = new List<(string, string[])>(); List<Wertbedingung>? wenn = null; List<Vorherbedingung>? vorher = null; string? einmal = null, merkt = null, verlust = null;
        foreach (var p in e.EnumerateObject())
        {
            var v = p.Value;
            if (p.Name == "text") { if (v.ValueKind != JsonValueKind.String) return null; text = v.GetString()!; continue; }
            if (!Bedingungen.Contains(p.Name) && !(abenteuer && NurAufAbenteuern.Contains(p.Name))) return null;
            switch (p.Name)
            {
                case "person": if (v.ValueKind != JsonValueKind.String) return null; person = v.GetString(); break;
                case "spricht": if (v.ValueKind is not (JsonValueKind.True or JsonValueKind.False)) return null; spricht = v.GetBoolean(); break;
                case "wenn": if ((wenn = Wenn(v)) is null) return null; break;
                case "vorher": if ((vorher = Vorher(v)) is null) return null; break;
                case "einmal": if (v.ValueKind == JsonValueKind.True) einmal = schluessel; else if (v.ValueKind == JsonValueKind.String) einmal = v.GetString(); else return null; break;
                case "merkt": if (v.ValueKind != JsonValueKind.String) return null; merkt = v.GetString(); break;
                case "verlust": if (v.ValueKind != JsonValueKind.String) return null; verlust = v.GetString(); break;
                case "jahr_ab": if (v.ValueKind != JsonValueKind.Number || !v.TryGetInt32(out jahrAb)) return null; break;
                case "jahr_bis": if (v.ValueKind != JsonValueKind.Number || !v.TryGetInt32(out jahrBis)) return null; break;
                case "hoehe_ab": if (v.ValueKind != JsonValueKind.Number || !v.TryGetInt32(out hoeheAb)) return null; break;
                default:
                    if (v.ValueKind == JsonValueKind.String) worte.Add((p.Name, new[] { v.GetString()! }));
                    else if (v.ValueKind == JsonValueKind.Array && v.GetArrayLength() > 0 && v.EnumerateArray().All(x => x.ValueKind == JsonValueKind.String)) worte.Add((p.Name, v.EnumerateArray().Select(x => x.GetString()!).ToArray()));
                    else return null;
                    break;
            }
        }
        return text.Length == 0 ? null : new Bergfassung(schluessel, person, spricht, worte, jahrAb, jahrBis, hoeheAb) { Wenn = wenn ?? (IReadOnlyList<Wertbedingung>)Array.Empty<Wertbedingung>(), Vorher = vorher ?? (IReadOnlyList<Vorherbedingung>)Array.Empty<Vorherbedingung>(), Einmal = einmal, Merkt = merkt, Verlust = verlust };
    }

    private static JsonDocument? Lies(string pfad, string anzeige, LadeBericht b, bool fehlendIstFehler)
    {
        void Melde(string schluessel, params (string, object)[] w) { if (fehlendIstFehler) b.Fehler(anzeige, schluessel, w); else b.Warnung(anzeige, schluessel, w); }
        if (!File.Exists(pfad)) { Melde("laden.fehlt"); return null; }
        byte[] roh;
        try { roh = Dateizugriff.LiesAlles(pfad); }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { Melde("laden.nicht_lesbar", ("grund", e.Message)); return null; }
        b.DateienGelesen++;
        b.BytesGelesen += roh.Length;
        try
        {
            var doc = JsonDocument.Parse(roh);
            if (doc.RootElement.ValueKind == JsonValueKind.Object) return doc;
            doc.Dispose();
            Melde("laden.falsche_form_objekt");
        }
        catch (JsonException e)
        {
            var (schluessel, werte) = Texte.KaputtArt("laden.kaputt", "laden.kaputt_stelle", e);
            Melde(schluessel, werte);
        }
        return null;
    }
}
