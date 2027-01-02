using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

namespace MountainMaster.Kern;

/// <summary>Ein Text, der noch nicht in eine Sprache gebracht ist: sein Schlüssel und die Werte für die Lücken wie {datei}.</summary>
public sealed record TextRef(string Schluessel, IReadOnlyDictionary<string, string> Werte)
{
    public static TextRef Von(string schluessel, params (string Name, object Wert)[] werte) => new(schluessel, Texte.Werte(werte));
    public override string ToString() => Werte.Count == 0 ? Schluessel : $"{Schluessel} ({string.Join(", ", Werte.Select(w => $"{w.Key}={w.Value}"))})";
}

/// <summary>
/// Alle Texte, die man im Spiel sieht, stehen in Sprachdateien (spiel/texte/en.json und de.json, P330), nie im Code.
/// Englisch ist die Grundsprache (P40) und muss vollständig sein. Fehlt in der anderen Sprache ein Text oder ist er leer, gilt der englische.
/// Ein Schlüssel hat die Form seite.name, die Seite vorn sagt, zu welcher Seite der Oberfläche der Text gehört (allgemein gilt für alle).
/// </summary>
public sealed class Texte
{
    public const string Grundsprache = "en";
    public const string Allgemein = "allgemein";
    private const string VonS6 = "seite.";
    public static readonly IReadOnlyList<string> Sprachen = new[] { "en", "de" };

    /// <summary>So endet ein Text für genau eins.</summary>
    public const string Einzahl = "_eins";
    private static readonly Regex Luecke = new(@"\{([a-z_0-9]+)(?:!([a-z]+)|\?((?:[^|{}]|\{[^{}]*\})*)\|((?:[^{}]|\{[^{}]*\})*))?\}", RegexOptions.Compiled);

    private Dictionary<string, string> _en = new(StringComparer.Ordinal);
    private Dictionary<string, string> _de = new(StringComparer.Ordinal);
    private readonly List<string> _fehlend = new();

    public string Sprache { get; private set; } = Grundsprache;

    /// <summary>Die Texte der Ereignisse am Berg aus berg.en.json, je Kennung mehrere Fassungen (S5.2).</summary>
    public Bergtexte Berg { get; private set; } = new();
    /// <summary>Die Texte der Abenteuer ohne Klettern aus abenteuer.en.json (S8.1b), gebaut wie die am Berg.</summary>
    public Bergtexte Abenteuer { get; private set; } = new();
    private bool Viele(string schluessel, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out string? en, out string? de) { en = de = null; return schluessel.StartsWith(Bergtexte.Vorsilbe, StringComparison.Ordinal) ? Berg.Satz(schluessel, out en, out de) : schluessel.StartsWith(Bergtexte.VorsilbeAbenteuer, StringComparison.Ordinal) && Abenteuer.Satz(schluessel, out en, out de); }

    /// <summary>Schlüssel, nach denen gefragt wurde, die es auf Englisch nicht gibt. Im Spiel erscheint dann [schlüssel], die Tests schlagen an.</summary>
    public IReadOnlyList<string> Fehlende => _fehlend;

    public IReadOnlyCollection<string> Schluessel => _en.Keys;

    /// <summary>Gibt es den Schlüssel auf Englisch? Zählt auch die Ereignisse am Berg, mit und ohne Nummer der Fassung.</summary>
    /// <summary>Wer allein ist, wird mit du angesprochen und nicht mit ihr (FIX-14, Fund 13). Gibt es den Satz dafür nicht, gilt der für alle.</summary>
    public string Fuer(string schluessel, bool allein) { if (!allein) return schluessel; string k = "szene.allein_" + schluessel[(schluessel.IndexOf('.') + 1)..]; return _en.ContainsKey(k) ? k : schluessel; }
    public bool Gibt(string schluessel) => _en.ContainsKey(schluessel) || Berg.Gibt(schluessel) || Abenteuer.Gibt(schluessel);

    public static IReadOnlyDictionary<string, string> Werte(params (string Name, object Wert)[] werte) =>
        werte.ToDictionary(w => w.Name, w => Convert.ToString(w.Wert, CultureInfo.InvariantCulture) ?? "");

    /// <summary>Liest en.json und de.json, die Dateien der Themen im World Mode, dazu berg.en.json und, wenn es sie gibt, berg.de.json. Probleme kommen mit Dateiname in den Bericht, der Kern läuft trotzdem.</summary>
    public static Texte Lade(string ordner, LadeBericht bericht)
    {
        var t = new Texte();
        t._en = LeseDatei(ordner, "en", bericht, fehlendIstFehler: true);
        t._de = LeseDatei(ordner, "de", bericht, fehlendIstFehler: false);
        if (t._en.Count == 0) t._en = new(t._de.Where(p => p.Value.Length > 0), StringComparer.Ordinal);   // ohne Englisch bleibt Deutsch, sonst könnte niemand lesen, was kaputt ist
        LeseKarriere(ordner, "en", t._en, bericht);
        LeseKarriere(ordner, "de", t._de, bericht);
        foreach (var (schluessel, text) in t._de.ToList())
        {
            if (text.Length == 0) { t._de.Remove(schluessel); continue; }   // leer heißt: noch nicht übersetzt
            if (!t._en.TryGetValue(schluessel, out var en))
            {
                bericht.Hinweis("texte/de.json", "texte.unbekannter_schluessel", ("schluessel", schluessel));
                t._de.Remove(schluessel);
            }
            else if (!Luecken(en).SetEquals(Luecken(text)))
            {
                bericht.Hinweis("texte/de.json", "texte.luecken", ("schluessel", schluessel));
                t._de.Remove(schluessel);
            }
        }
        foreach (string name in Gebaut) if (!File.Exists(Path.Combine(ordner, name + ".json")) && name is not (Grundsprache or "de") && !(name.EndsWith("." + Grundsprache, StringComparison.Ordinal) && !name.StartsWith("karriere", StringComparison.Ordinal) && name != "gegenden." + Grundsprache)) bericht.Warnung($"texte/{name}.json", "laden.fehlt");
        t.Berg = Bergtexte.Lade(ordner, bericht); t.Abenteuer = Bergtexte.Lade(ordner, bericht, "abenteuer");
        return t;
    }

    /// <summary>Die Sprachdateien, die es gab, als das Spiel gebaut wurde. Fehlt später eine, sagt es die Startseite (FIX-13, Fund 130).</summary>
    public static IReadOnlyList<string> Gebaut { get; } = typeof(Texte).Assembly.GetCustomAttributes(typeof(System.Reflection.AssemblyMetadataAttribute), false).Cast<System.Reflection.AssemblyMetadataAttribute>().FirstOrDefault(a => a.Key == "Sprachdateien")?.Value?.Split(',', StringSplitOptions.RemoveEmptyEntries) ?? Array.Empty<string>();

    /// <summary>Texte aus dem Speicher, für Tests.</summary>
    public static Texte Aus(IDictionary<string, string> en, IDictionary<string, string>? de = null)
    {
        var t = new Texte { _en = new(en, StringComparer.Ordinal) };
        if (de is not null) t._de = new(de.Where(p => p.Value.Length > 0), StringComparer.Ordinal);
        return t;
    }

    /// <summary>Im World Mode hat jedes Thema seine eigenen Dateien, etwa karriere_geld.en.json, damit acht Chats nicht an derselben schreiben. Ihre Schlüssel beginnen wie die Datei. Genauso die Namen der Gegenden (S6).</summary>
    private static void LeseKarriere(string ordner, string sprache, Dictionary<string, string> ziel, LadeBericht b)
    {
        if (!Directory.Exists(ordner)) return;
        foreach (string pfad in Directory.GetFiles(ordner, $"karriere_*.{sprache}.json").Concat(Directory.GetFiles(ordner, $"gegenden.{sprache}.json")).Order(StringComparer.Ordinal))
        {
            string name = Path.GetFileNameWithoutExtension(pfad), anfang = name[..^(sprache.Length + 1)] + ".";
            foreach (var (k, w) in LeseDatei(ordner, name, b, fehlendIstFehler: sprache == Grundsprache))
                if (!k.StartsWith(anfang, StringComparison.Ordinal) || !ziel.TryAdd(k, w)) b.Hinweis($"texte/{name}.json", "texte.unbekannter_schluessel", ("schluessel", k));
        }
    }

    private static Dictionary<string, string> LeseDatei(string ordner, string kuerzel, LadeBericht b, bool fehlendIstFehler)
    {
        string anzeige = $"texte/{kuerzel}.json";
        var leer = new Dictionary<string, string>(StringComparer.Ordinal);
        string pfad = Path.Combine(ordner, kuerzel + ".json");
        void Melde(string schluessel, params (string, object)[] w) { if (fehlendIstFehler) b.Fehler(anzeige, schluessel, w); else b.Warnung(anzeige, schluessel, w); }
        if (!File.Exists(pfad)) { Melde("laden.fehlt"); return leer; }
        byte[] roh;
        try { roh = File.ReadAllBytes(pfad); }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { Melde("laden.nicht_lesbar", ("grund", e.Message)); return leer; }
        b.DateienGelesen++;
        b.BytesGelesen += roh.Length;
        // Ist Deutsch leer, gilt Englisch. Ohne Englisch gäbe es im ganzen Spiel keinen Text
        void Leer() => Melde("laden.leer");
        if (roh.Length == 0) { Leer(); return leer; }
        try
        {
            using var doc = JsonDocument.Parse(roh);
            if (doc.RootElement.ValueKind != JsonValueKind.Object) { Melde("laden.falsche_form_objekt"); return leer; }
            var d = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (var p in doc.RootElement.EnumerateObject())
            {
                if (p.Value.ValueKind == JsonValueKind.String) d[p.Name] = p.Value.GetString() ?? "";
                else b.Hinweis(anzeige, "texte.kein_text", ("schluessel", p.Name));
            }
            if (d.Count == 0) Leer();
            return d;
        }
        catch (JsonException e)
        {
            var (schluessel, werte) = KaputtArt("laden.kaputt", "laden.kaputt_stelle", e);
            Melde(schluessel, werte);
            return leer;
        }
    }

    /// <summary>Welcher Schlüssel und welche Werte zu einem kaputten JSON passen: mit Zeile und Stelle, wenn bekannt.</summary>
    internal static (string Schluessel, (string, object)[] Werte) KaputtArt(string ohneStelle, string mitStelle, JsonException e) =>
        e.LineNumber is long z && e.BytePositionInLine is long s
            ? (mitStelle, new (string, object)[] { ("zeile", z + 1), ("stelle", s + 1), ("grund", e.Message) })
            : (ohneStelle, new (string, object)[] { ("grund", e.Message) });

    /// <summary>Stellt die Sprache ein. Unbekannte Kürzel gelten nicht, es bleibt bei der bisherigen.</summary>
    public bool WaehleSprache(string kuerzel)
    {
        if (!Sprachen.Contains(kuerzel)) return false;
        Sprache = kuerzel;
        return true;
    }

    public string Hole(string schluessel, params (string Name, object Wert)[] werte) => Hole(schluessel, Werte(werte));

    public string Hole(string schluessel, IReadOnlyDictionary<string, string> werte)
    {
        // Eine Stelle für Einzahl und Mehrzahl: Gibt es einen Text mit _eins, gilt er, sobald die Zahl eins ist (FIX-13, Fund 120)
        if ((werte.TryGetValue("zahl", out var eins) || werte.TryGetValue("stunden", out eins)) && eins == "1" && _en.ContainsKey(schluessel + Einzahl)) schluessel += Einzahl; string? deutsch = null;
        schluessel = Fassung(schluessel, werte);
        if (!_en.TryGetValue(schluessel, out var englisch) && !Viele(schluessel, out englisch, out deutsch))
        {
            if (!_fehlend.Contains(schluessel)) _fehlend.Add(schluessel);
            return "[" + schluessel + "]";
        }
        string text = Geschlecht(Sprache != Grundsprache ? _de.GetValueOrDefault(schluessel) ?? deutsch ?? englisch : englisch, werte);
        bool inEnglisch = Sprache == Grundsprache || !_de.ContainsKey(schluessel) && deutsch is null;
        return Fuelle(Laengen(Fuesse(text, werte, inEnglisch), inEnglisch), InWorte(werte, inEnglisch && Sprache != Grundsprache, text), inEnglisch ? ',' : '.');
    }
    /// <summary>So endet eine zweite, dritte oder spätere Fassung eines Satzes, der oft kommt: frage_mitkommen_fassung2 (TEXTE 3).</summary>
    public const string WeitereFassung = "_fassung";
    private Dictionary<string, int>? _fassungen;
    /// <summary>Gibt es mehrere Fassungen, entscheiden die Werte, welche kommt. Derselbe Brief heißt deshalb immer gleich, auch nach dem Laden, und gewürfelt wird nichts.</summary>
    private string Fassung(string schluessel, IReadOnlyDictionary<string, string> werte)
    {
        _fassungen ??= _en.Keys.Select(k => (k, i: k.LastIndexOf(WeitereFassung, StringComparison.Ordinal))).Where(x => x.i > 0 && int.TryParse(x.k.AsSpan(x.i + WeitereFassung.Length), out _)).GroupBy(x => x.k[..x.i]).ToDictionary(g => g.Key, g => g.Count() + 1, StringComparer.Ordinal);
        if (!_fassungen.TryGetValue(schluessel, out int zahl)) return schluessel; uint h = 2166136261; foreach (var (k, w) in werte.OrderBy(x => x.Key, StringComparer.Ordinal)) foreach (char c in w) h = unchecked((h ^ c) * 16777619);
        h ^= h >> 15; int nr = (int)(h % (uint)zahl); return nr == 0 ? schluessel : schluessel + WeitereFassung + (nr + 1).ToString(CultureInfo.InvariantCulture);
    }
    /// <summary>
    /// Ein Wert wird erst hier zu Worten, in der Sprache, die gerade gilt (REDWM 77 bis 80). Mit @ vorn ist er selbst ein Text, mit Zeilenumbruch mehrere (ganze Sätze hintereinander, alles andere mit Komma), und mit |name=wert hat er eigene Werte.
    /// Ein Tag wie 1977-07-24 wird ausgeschrieben, und 1.5 bekommt auf Deutsch ein Komma.
    /// </summary>
    private IReadOnlyDictionary<string, string> InWorte(IReadOnlyDictionary<string, string> werte, bool englisch, string text)
    {
        bool deutsch = Sprache != Grundsprache && !englisch; if (!werte.Values.Any(w => w.Length > 0 && (w[0] == '@' || IstTag(w) || w.Contains(Trenner) || !deutsch && Bergenglisch.ContainsKey(w) || deutsch && Komma.IsMatch(w)))) return werte;
        // Ein eingesetzter Text am Anfang eines ganzen Satzes beginnt groß (5I N40)
        return werte.ToDictionary(w => w.Key, w => Wort(w.Value) is { Length: > 0 } x && w.Value[0] == '@' && char.IsLower(x[0]) && text.StartsWith("{" + w.Key + "}", StringComparison.Ordinal) && text[^1] is ('.' or '!' or '?') ? char.ToUpperInvariant(x[0]) + x[1..] : Wort(w.Value), StringComparer.Ordinal);
        string Wort(string w)
        {
            if (w.Length == 0) return w; if (w.IndexOf(Trenner) is >= 0 and var i) return deutsch ? w[..i] : w[(i + 1)..]; if (w[0] == '@') return w.Split('\n').Select(Innen).Aggregate((a, b) => a + (a.Length > 0 && a[^1] is '.' or '!' or '?' ? " " : ", ") + b);
            if (IstTag(w)) { var t = DateOnly.ParseExact(w, "yyyy-MM-dd", CultureInfo.InvariantCulture); return Hole("seite.fmt_tag_monat_jahr", ("tag", t.Day), ("monat", Hole(Seiten.Formate.Monatsname(t.Month))), ("jahr", t.Year)); }
            return deutsch ? Komma.IsMatch(w) ? w.Replace('.', ',') : w : Bergenglisch.GetValueOrDefault(w, w);
        }
        string Innen(string w) { if (!w.StartsWith('@')) return w; var t = w[1..].Split('|'); return Hole(new TextRef(t[0], t.Skip(1).Select(x => x.Split('=', 2)).ToDictionary(x => x[0], x => x[1]))); }
    }
    /// <summary>
    /// In {wer:Leiterin|Leiter} steht das erste Wort, wenn die Person hinter dem Wert eine Frau ist, sonst das zweite (TEXTE 3). Der Wert ist ihr Name oder 1 und 0.
    /// Fehlt er, gilt {ich:...} und {frau:...} für den Spieler und {leiter:...} für den Leiter der laufenden Expedition.
    /// </summary>
    private string Geschlecht(string text, IReadOnlyDictionary<string, string> werte) => !text.Contains(':', StringComparison.Ordinal) ? text : NachPerson.Replace(text, m =>
        (werte.TryGetValue(m.Groups[1].Value, out var w) ? w == "1" || w.Length > 1 && IstFrau?.Invoke(w, true) == true : IstFrau?.Invoke(m.Groups[1].Value, false) == true) ? m.Groups[2].Value : m.Groups[3].Value);
    private static readonly Regex NachPerson = new(@"\{([a-z_]+):((?:[^|{}]|\{[^{}]*\})*)\|((?:[^|{}]|\{[^{}]*\})*)\}", RegexOptions.Compiled | RegexOptions.CultureInvariant);
    /// <summary>Ist das eine Frau? Mit einem Namen (ja) oder mit „ich“, „frau“ und „leiter“ (nein).</summary>
    public Func<string, bool, bool>? IstFrau { get; set; }
    private const char Trenner = '\u2064';
    /// <summary>Ein Name, der in beiden Sprachen verschieden ist und in keiner Liste steht, etwa der einer Stelle am Berg. Gezeigt wird der in der Sprache, die gerade gilt.</summary>
    public static string Zweisprachig(string deutsch, string englisch) => deutsch + Trenner + englisch;
    /// <summary>Ein Name, wie er in der Sprache heißt, die gerade gilt, auch wenn er zweisprachig ist.</summary>
    public string Name(string name) => name.IndexOf(Trenner) is >= 0 and var i ? Sprache != Grundsprache ? name[..i] : name[(i + 1)..] : Sprache == Grundsprache && Bergenglisch.TryGetValue(name, out var en) ? en : name;
    /// <summary>Berge, deren Name in den Daten eine deutsche Wendung ist, mit ihrem englischen Namen (daten/namen_am_berg.json, „berge“). Für Listen, Endseite und Sätze.</summary>
    public IReadOnlyDictionary<string, string> Bergenglisch { get; set; } = new Dictionary<string, string>();
    /// <summary>1.5, aber nicht 199.315, das ist schon eine fertige deutsche Zahl mit Punkt für die Tausender.</summary>
    private static readonly Regex Komma = new(@"^(?!-?[1-9]\d{0,2}\.\d{3}$)-?\d+\.\d+$", RegexOptions.CultureInvariant);
    private static bool IstTag(string w) => w.Length == 10 && w[4] == '-' && w[7] == '-' && DateOnly.TryParseExact(w, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _);

    /// <summary>
    /// Setzt die Werte in die Lücken. Steht hinter einer ein Wort wie in {ziel!the}, kommt der Artikel des Bergs dazu (<see cref="Bergartikel"/>), am Anfang eines Satzes groß.
    /// In {jahre?Jahr|Jahre} steht das erste Wort, wenn der Wert genau eins ist, sonst das zweite (REDWM 72). Bei einem Land setzt {land!satz} es groß an den Anfang, {land!in} macht „in der Schweiz“ daraus, und mit {land!ohne} fällt der Artikel weg, etwa auf einem Briefkopf.
    /// </summary>
    private static string Fuelle(string text, IReadOnlyDictionary<string, string> werte, char tausender) => MitKomma(Luecke.Replace(text, m =>
    {
        if (!werte.TryGetValue(m.Groups[1].Value, out var w)) return m.Value; if (m.Groups[3].Success) return Luecke.Replace(w == "1" ? m.Groups[3].Value : m.Groups[4].Value, x => werte.GetValueOrDefault(x.Groups[1].Value, x.Value)); if (!m.Groups[2].Success || w.Length == 0) return Geldbetrag.IsMatch(w) && VorMark.IsMatch(text[(m.Index + m.Length)..]) ? Tausender.Replace(w, tausender.ToString()) : w;
        string s = m.Groups[2].Value switch { "satz" => w, "tag" => Jahreszahl.Replace(w, ""), "in" => Bergartikel.InLand(w), "ohne" => OhneArtikel.Replace(w, ""), var wie => Bergartikel.Mit(w, wie) };
        bool anfang = text[..m.Index].TrimEnd() is var davor && (davor.Length == 0 || davor[^1] is '.' or '!' or '?' or ':'); return anfang ? char.ToUpperInvariant(s[0]) + s[1..] : s;
    }));

    /// <summary>Ein Betrag ab tausend bekommt sein Zeichen, 12.000 M und auf Englisch 12,000 M. Jahre und Nummern stehen nie vor dem M.</summary>
    private static readonly Regex Geldbetrag = new(@"^-?\d{4,}$", RegexOptions.CultureInvariant), VorMark = new(@"^ [Mm](?!\w)", RegexOptions.CultureInvariant), Tausender = new(@"(?<=\d)(?=(\d{3})+$)", RegexOptions.CultureInvariant);
    /// <summary>{ab!tag} lässt das Jahr weg: „vom 6. Juli bis 18. Juli 1964“ (TEXTE 3).</summary>
    private static readonly Regex Jahreszahl = new(@",? \d{4}$", RegexOptions.CultureInvariant);
    private static readonly Regex OhneArtikel = new("^(the|die) ", RegexOptions.CultureInvariant);

    /// <summary>Steht hinter einem Namen mit einem Zusatz wie „Lager 2, unter dem House-Kamin“. Geht der Satz danach weiter, kommt dort ein Komma hin, sonst nichts.</summary>
    public const char Beisatz = '\u2063';
    private static readonly Regex NachBeisatz = new("\u2063+(?=\\s+[\\p{L}\\p{N}(])", RegexOptions.CultureInvariant);
    public static string MitKomma(string text) => text.Contains(Beisatz) ? NachBeisatz.Replace(text, ",").Replace(Beisatz.ToString(), "", StringComparison.Ordinal) : text;
    /// <summary>Hat der Spieler Fuß eingestellt?</summary>
    public Func<bool>? InFuss { get; set; }
    private static readonly System.Text.RegularExpressions.Regex Laenge = new(@"\{([Ll])aenge_(\d+)\}", System.Text.RegularExpressions.RegexOptions.Compiled);
    /// <summary>Kleine Längen mitten im Satz, {laenge_10} wird „zehn Meter“ oder „dreißig Fuß“, mit großem L am Satzanfang (FIX-14, Punkt 57).</summary>
    /// <summary>Steht in einem Satz „{hoehe} m“ und hat der Spieler Fuß eingestellt, wird daraus die Höhe in Fuß.</summary>
    private string Fuesse(string text, IReadOnlyDictionary<string, string> werte, bool englisch) => InFuss?.Invoke() != true ? text : Meterzahl.Replace(text, m => werte.TryGetValue(m.Groups[1].Value, out var w) && int.TryParse(w, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out int meter) ? Math.Round(meter / .3048).ToString("#,0", CultureInfo.InvariantCulture).Replace(",", englisch ? "," : ".") + " ft" : m.Value);
    private static readonly Regex Meterzahl = new(@"\{([a-z_]+)\} m(?!\w)", RegexOptions.CultureInvariant);
    private string Laengen(string text, bool englisch = false) => !text.Contains("aenge_", StringComparison.Ordinal) ? text : Laenge.Replace(text, m =>
    {
        string k = (InFuss?.Invoke() == true ? "allgemein.fuss_" : "allgemein.meter_") + m.Groups[2].Value, w = (englisch || Sprache == Grundsprache ? null : _de.GetValueOrDefault(k)) ?? _en[k]; return m.Groups[1].Value == "L" ? char.ToUpper(w[0]) + w[1..] : w;
    });
    public string Hole(TextRef t) => Hole(t.Schluessel, t.Werte);

    /// <summary>Steht dieser Satz gerade auf Englisch da? Im deutschen Spiel ist das so, solange es am Berg noch keinen deutschen gibt. Dann passen auch Namen und Uhrzeit darin.</summary>
    public bool IstEnglisch(string schluessel)
    {
        if (Sprache == Grundsprache) return true;
        if (_en.ContainsKey(schluessel)) return !_de.ContainsKey(schluessel);
        return !Viele(schluessel, out _, out string? deutsch) || deutsch is null;
    }

    /// <summary>Ein Text auf Englisch oder in der eingestellten Sprache.</summary>
    public string HoleIn(bool englisch, string schluessel, params (string Name, object Wert)[] werte)
    {
        if (!englisch || Sprache == Grundsprache || !_en.TryGetValue(schluessel, out var text)) return Hole(schluessel, werte);
        return Fuelle(Laengen(Geschlecht(text, Werte(werte)), true), InWorte(Werte(werte), true, text), ',');
    }

    /// <summary>
    /// Gehört der Schlüssel zu dieser Seite? Das sind seite.name (Einstellungen), seite.NAME_text für die Seiten aus S6 (der Strang steht vorn),
    /// seite.alle_text für alle diese Seiten und die allgemeinen.
    /// </summary>
    public static bool GehoertZu(string schluessel, string seite) =>
        schluessel.StartsWith(seite + ".", StringComparison.Ordinal) || schluessel.StartsWith(VonS6 + seite + "_", StringComparison.Ordinal)
        || schluessel.StartsWith(VonS6 + "alle_", StringComparison.Ordinal) || schluessel.StartsWith(Allgemein + ".", StringComparison.Ordinal);

    /// <summary>Alle Texte einer Seite und die allgemeinen, in der gewählten Sprache. Das schickt der Kern der Oberfläche.</summary>
    public JsonObject FuerSeite(string seite)
    {
        var o = new JsonObject();
        foreach (var k in _en.Keys.Where(k => GehoertZu(k, seite)).OrderBy(k => k, StringComparer.Ordinal))
            o[k] = Hole(k, new Dictionary<string, string>());
        return o;
    }

    internal static HashSet<string> Luecken(string text) => Luecke.Matches(text).Select(m => m.Groups[1].Value).ToHashSet();
}
