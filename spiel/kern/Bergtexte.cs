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
}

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
    public int Genau { get; }
    /// <summary>Alle Bedingungen mit Wörtern, für die Prüfung.</summary>
    public IReadOnlyList<(string Was, string[] Werte)> Worte => _worte;
    public int JahrAb => _jahrAb;
    public int JahrBis => _jahrBis;
    public int HoeheAb => _hoeheAb;

    internal Bergfassung(string schluessel, string? person, bool gesprochen, IReadOnlyList<(string, string[])> worte, int jahrAb, int jahrBis, int hoeheAb)
    {
        Schluessel = schluessel; Person = person; Gesprochen = gesprochen; _worte = worte.ToArray(); _jahrAb = jahrAb; _jahrBis = jahrBis; _hoeheAb = hoeheAb;
        Genau = _worte.Length + (jahrAb > int.MinValue || jahrBis < int.MaxValue ? 1 : 0) + (hoeheAb > int.MinValue ? 1 : 0);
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
        return true;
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
    };

    /// <summary>Dazu kommen diese in abenteuer.en.json (S8.1b).</summary>
    public static readonly IReadOnlySet<string> NurAufAbenteuern = new HashSet<string>(StringComparer.Ordinal) { "gegend", "wer" };
    public const string VorsilbeAbenteuer = "abenteuer.";

    private readonly Dictionary<string, Bergfassung[]> _fassungen = new(StringComparer.Ordinal);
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
                        if (Fassung(k, p.Value, !berg, out string text) is Bergfassung f) { liste.Add(f); t._en[k] = text; }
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
                            if (Texte.Luecken(englisch).SetEquals(Texte.Luecken(satz))) t._de[k] = satz;
                            else b.Hinweis(deDatei, "texte.luecken", ("schluessel", k));
                        }
                    }
                }
        return t;
    }

    /// <summary>Liest eine Fassung. null heißt, sie hat keinen Text oder eine Bedingung, die das Spiel nicht kennt.</summary>
    private static Bergfassung? Fassung(string schluessel, JsonElement e, bool abenteuer, out string text)
    {
        text = "";
        if (e.ValueKind == JsonValueKind.String) { text = e.GetString()!; return text.Length == 0 ? null : new Bergfassung(schluessel, null, false, Array.Empty<(string, string[])>(), int.MinValue, int.MaxValue, int.MinValue); }
        if (e.ValueKind != JsonValueKind.Object) return null;
        string? person = null; bool spricht = false; int jahrAb = int.MinValue, jahrBis = int.MaxValue, hoeheAb = int.MinValue;
        var worte = new List<(string, string[])>();
        foreach (var p in e.EnumerateObject())
        {
            var v = p.Value;
            if (p.Name == "text") { if (v.ValueKind != JsonValueKind.String) return null; text = v.GetString()!; continue; }
            if (!Bedingungen.Contains(p.Name) && !(abenteuer && NurAufAbenteuern.Contains(p.Name))) return null;
            switch (p.Name)
            {
                case "person": if (v.ValueKind != JsonValueKind.String) return null; person = v.GetString(); break;
                case "spricht": if (v.ValueKind is not (JsonValueKind.True or JsonValueKind.False)) return null; spricht = v.GetBoolean(); break;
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
        return text.Length == 0 ? null : new Bergfassung(schluessel, person, spricht, worte, jahrAb, jahrBis, hoeheAb);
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
