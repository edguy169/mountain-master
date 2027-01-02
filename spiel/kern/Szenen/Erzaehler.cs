using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Seiten;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Szenen;

/// <summary>
/// Ein Satz, der erzählt wird. Namen, Orte und Uhrzeiten bleiben Nummern, bis ihn <see cref="Erzaehler.Text(Satz)"/> liest.
/// </summary>
/// <param name="Schluessel">Die ausgesuchte Fassung in den Sprachdateien.</param>
/// <param name="Um">Uhrzeit, 0 bis unter 24.</param>
/// <param name="Ort">Nummer eines Orts, sonst -1 minus Feld.</param>
/// <param name="Gesprochen">Das sagt <paramref name="Wer"/> wörtlich, mit seinem Bild über der Auswahl.</param>
public sealed record Satz(string Kennung, string Schluessel, DateOnly Tag, double Um, int Feld, int? Wer = null, int? Wen = null, int? Ort = null, double? Uhr = null, string? Linie = null, bool Gesprochen = false)
{
    /// <summary>Die Werte, die in diesem Satz stehen. Gespeichert wird nur, was er braucht (TEXTWERTE).</summary>
    public IReadOnlyDictionary<string, object>? Angaben { get; init; }
    public DateTime Zeit => Tag.ToDateTime(TimeOnly.MinValue).AddHours(Um);
    internal JsonArray Speichern() { var a = new JsonArray(Kennung, Schluessel, Tag.DayNumber, Um, Feld, Wer, Wen, Ort, Uhr, Linie, Gesprochen); if (Bergereignis.Speichern(Angaben) is { } w) a.Add(w); return a; }
    internal static Satz Laden(JsonNode n) { var a = n.AsArray(); return new(a[0]!.GetValue<string>(), a[1]!.GetValue<string>(), DateOnly.FromDayNumber(a[2]!.GetValue<int>()), a[3]!.GetValue<double>(), a[4]!.GetValue<int>(), a[5]?.GetValue<int>(), a[6]?.GetValue<int>(), a[7]?.GetValue<int>(), a[8]?.GetValue<double>(), a[9]?.GetValue<string>(), a[10]!.GetValue<bool>()) { Angaben = a.Count > 11 ? Bergereignis.LadenAngaben(a[11]) : null }; }
}

/// <summary>
/// Kurze englische Namen von Orten und Routen aus daten/namen_am_berg.json, bis die Karte selbst welche hat (K836). Zuerst gilt, was dort für diese Karte steht, dann das erste Muster, das passt.
/// Eigennamen bleiben, wie sie sind. Ist ein Name eine deutsche Beschreibung und passt kein Muster, gibt es keinen englischen, dann steht im Satz etwas Allgemeines.
/// </summary>
public sealed class Bergnamen
{
    private readonly Dictionary<string, (Dictionary<string, string> Orte, Dictionary<string, string> Routen)> _karten = new(StringComparer.Ordinal);
    private readonly (Regex Muster, string Wird)[] _orte, _routen; private readonly Regex _deutscherOrt, _deutscheRoute; private readonly Dictionary<(string, bool), string?> _schon = new();
    public Bergnamen(JsonElement d)
    {
        static Dictionary<string, string> L(JsonElement e) => e.EnumerateObject().ToDictionary(x => x.Name, x => x.Value.GetString()!, StringComparer.Ordinal);
        static (Regex, string)[] M(JsonElement e) => e.EnumerateArray().Select(x => (new Regex(x[0].GetString()!, RegexOptions.CultureInvariant), x[1].GetString()!)).ToArray();
        foreach (var k in d.GetProperty("karten").EnumerateObject()) _karten[k.Name] = (L(k.Value.GetProperty("orte")), L(k.Value.GetProperty("routen")));
        var me = d.GetProperty("menschen"); _menschen = L(me.GetProperty("namen")); _weitere = me.TryGetProperty("weitere", out var wn) ? L(wn) : new(); _unsicher = me.GetProperty("unsicher").EnumerateArray().Select(x => x.GetString()!).ToHashSet(StringComparer.Ordinal); _stelle = new(@"(" + me.GetProperty("stellen").GetString() + ")", RegexOptions.CultureInvariant); _orte = M(d.GetProperty("muster_orte")); _routen = M(d.GetProperty("muster_routen")); _deutscherOrt = new(d.GetProperty("deutsch_orte").GetString()!, RegexOptions.CultureInvariant); _deutscheRoute = new(d.GetProperty("deutsch_routen").GetString()!, RegexOptions.CultureInvariant);
    }
    private readonly Dictionary<(string Karte, string Name), string> _hier = new();
    /// <summary>Namen, die es nur in dieser Welt oder in diesem Jahr gibt, mit ihrem englischen Namen (Merkliste 54).</summary>
    internal void Merke(string karte, IEnumerable<Welt.Ortsname> namen) { foreach (var k in _hier.Keys.Where(k => k.Karte == karte).ToArray()) _hier.Remove(k); foreach (var n in namen) if (n.En.Length > 0) { _hier[(karte, n.De)] = n.En; _hier[(karte, Kurz(n.De))] = Kurz(n.En); } }
    /// <summary>Echte Namen von Menschen in Routen und Stellen und wie sie im Spiel heißen (P211). In den Einstellungen kann man auf die echten umstellen.</summary>
    internal Func<bool>? Echt { get; set; }
    private readonly Dictionary<string, string> _menschen; private readonly HashSet<string> _unsicher; private readonly Regex _stelle; private static readonly Regex Wort = new(@"[\p{L}]+(?:'[\p{L}]+)?", RegexOptions.Compiled);
    public string Menschen(string name, string? erstbegeher = null) => Echt?.Invoke() == true ? name : Wort.Replace(name, m => Mensch(m.Value, erstbegeher));
    private readonly Dictionary<string, string> _weitere; private readonly System.Collections.Concurrent.ConcurrentDictionary<string, string?> _gesucht = new(StringComparer.Ordinal);
    private static readonly Regex Zusammen = new(@"^(\p{Lu}\p{L}{2,}?)(s|route|weg|pfeiler|couloir|rinne|kamin|riss|kante|wand|grat|band|platte|verschneidung|führe|quergang|sporn|rippe)$", RegexOptions.Compiled | RegexOptions.CultureInvariant);
    /// <summary>Der Name aus dem Spiel für ein Wort. Die weiteren Namen stehen nur unter einem Kennzeichen in der Liste, nie neben dem echten. Ein Fragezeichen heißt, dass der Mensch als Erstbegeher dabeistehen muss. „Scotts“ und „Preußkamin“ gelten ebenso nur dann.</summary>
    private string Mensch(string wort, string? wer)
    {
        if (_menschen.TryGetValue(wort, out var n) && (!_unsicher.Contains(wort) || wer?.Contains(wort, StringComparison.Ordinal) == true)) return n;
        if (Weiterer(wort) is { } w && (w[0] != '?' || Dabei(wort, wer))) return w.TrimStart('?');
        if (wer is not null && Zusammen.Match(wort) is { Success: true } z && Dabei(z.Groups[1].Value, wer) && (_menschen.GetValueOrDefault(z.Groups[1].Value) ?? Weiterer(z.Groups[1].Value)?.TrimStart('?')) is { } v) return v + z.Groups[2].Value;
        return wort;
    }
    private string? Weiterer(string wort) => wort.Length < 3 || !char.IsUpper(wort[0]) ? null : _gesucht.GetOrAdd(wort, w => _weitere.GetValueOrDefault(Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes("mountain master " + w)))[..12].ToLowerInvariant()));
    private static bool Dabei(string wort, string? wer) => wer is not null && Wort.Matches(wer).Any(m => m.Value == wort);
    private string Stelle(string name) => _stelle.IsMatch(name) ? Menschen(name) : name;
    private static readonly Regex Klammer = new(@"\s*\([^)]*\)", RegexOptions.Compiled), Punkt = new(@"^Punkt (\d)\.?(\d{3})$", RegexOptions.Compiled);
    /// <summary>Wie in der Karte, ohne das, was in Klammern steht.</summary>
    public static string Kurz(string name) { string s = Klammer.Replace(name, "").Split(" / ")[0].Trim(); return s.Length == 0 ? name : s; }
    /// <summary>Wie der Ort auf den Seiten heißt. Wer nicht in der Liste steht, heißt wie in der Karte.</summary>
    public string Ort(string karte, string name, bool englisch) => Stelle(Masse(!englisch ? Kurz(name) : _hier.TryGetValue((karte, name), out var neu) ? neu : _karten.TryGetValue(karte, out var k) && k.Orte.TryGetValue(name, out var n) ? n : Ganz(Kurz(name))));
    /// <summary>Steht in einem Namen eine Höhe, kommt sie in der eingestellten Einheit (FIX-13, Fund 119).</summary>
    internal Func<double, string>? Hoehe { get; set; } internal Func<bool>? InFuss { get; set; } private bool Fuss => InFuss?.Invoke() == true;
    private static readonly Regex Meter = new(@"\b(\d{1,2}[.,]?\d{3}) ?m\b", RegexOptions.Compiled), Fuesse = new(@"\b(\d{1,2}[.,]?\d{3}) ?(Fuß|Fuss|ft|feet)\b", RegexOptions.Compiled);
    internal string Masse(string name)
    {
        if (Hoehe is null) return name; static double Zahl(Match m) => double.Parse(m.Groups[1].Value.Replace(".", "").Replace(",", ""), CultureInfo.InvariantCulture);
        return Fuss ? Meter.Replace(name, m => Hoehe(Zahl(m))) : Fuesse.Replace(name, m => Hoehe(Math.Round(Zahl(m) * .3048 / 10) * 10));
    }
    private static readonly Regex Lagername = new(@"^(Vorgeschobenes Basislager|Basislager|Sturmlager|Hochlager|Zwischenlager|Lager|Biwakplatz|Biwak)\b(?: (\d{1,2}|[IVX]+)\b(?![.,]?\d))?(?:.*?\b(1[89]\d\d|20\d\d)\b)?", RegexOptions.Compiled), NochDeutsch = new(@"[äöüß]|\b(der|die|das|des|dem|den|vom|am|im|auf|unter|über|an|bei|und|mit|von|zum|zur|Lager|Basislager|Biwak|Kopf|Seite|Gletscher|\w*gletscher|\w*moräne)\b", RegexOptions.Compiled);
    /// <summary>
    /// Ganz oder gar nicht (FIX-14, Fund 53): Lässt sich ein beschreibender Name nicht ganz übersetzen, gilt die kurze Beschreibung, die auch in den Sätzen steht, etwa Junction oder Southwest Col. Gibt es auch die nicht, bleibt der deutsche Name, wie er ist. Halb und halb gibt es nie.
    /// Ein Lager heißt dann nur Camp, Base Camp oder Bivouac, mit Nummer und Jahr. Die richtigen Namen kommen mit den Karten.
    /// </summary>
    private string Ganz(string kurz)
    {
        string wird = Seiten.Spiel.Titel.Englisch(Punkt.Replace(kurz, "Point $1$2"), true); if (!NochDeutsch.IsMatch(wird) || wird == kurz && !Lagername.IsMatch(kurz)) return wird;
        if (Lagername.Match(kurz) is { Success: true } m) { string art = m.Groups[1].Value switch { "Vorgeschobenes Basislager" => "Advanced Base Camp", "Basislager" => "Base Camp", "Sturmlager" or "Hochlager" => "High Camp", "Zwischenlager" => "Intermediate Camp", "Lager" => "Camp", _ => "Bivouac" }; return art + (m.Groups[2].Success ? " " + m.Groups[2].Value : "") + (m.Groups[3].Success ? " " + m.Groups[3].Value : ""); }
        foreach (var (muster, x) in _orte) if (muster.IsMatch(kurz)) { string s = muster.Replace(kurz, x, 1); if (s.StartsWith("the ", StringComparison.Ordinal)) s = s[4..]; return NochDeutsch.IsMatch(s) || s.Length == 0 ? kurz : char.ToUpperInvariant(s[0]) + s[1..]; } return kurz;
    }
    public string Route(string karte, Route r, bool englisch) => r.NurHier ? r.Name : Menschen(englisch && _karten.TryGetValue(karte, out var k) && k.Routen.TryGetValue(r.Id, out var n) ? n : englisch ? Seiten.Spiel.Titel.Englisch(Kurz(r.Name)) : Kurz(r.Name), r.Erstbegeher);
    /// <summary>Wie er in einem Satz heißt, dort steht nie eine deutsche Beschreibung im englischen Text. null heißt, dafür gibt es keinen Namen.</summary>
    public string? OrtImSatz(string karte, string name, bool englisch) => name.Length == 0 ? null : !englisch || _hier.ContainsKey((karte, name)) || _karten.TryGetValue(karte, out var k) && k.Orte.ContainsKey(name) ? Ort(karte, name, englisch) : Uebersetzt(Kurz(name), true) is { } o ? Stelle(o) : null;
    public string? RouteImSatz(string karte, Route r, bool englisch) => r.NurHier || !englisch || _karten.TryGetValue(karte, out var k) && k.Routen.ContainsKey(r.Id) ? Route(karte, r, englisch) : Uebersetzt(Kurz(r.Name), false) is { } o ? Menschen(o, r.Erstbegeher) : null;
    private string? Uebersetzt(string kurz, bool ort)
    {
        if (_schon.TryGetValue((kurz, ort), out var da)) return da is null ? null : Masse(da); string? wird = null; bool passt = false;
        foreach (var (muster, x) in ort ? _orte : _routen) if (muster.IsMatch(kurz)) { (wird, passt) = (muster.Replace(kurz, x, 1), true); break; }
        return Mit(_schon[(kurz, ort)] = passt ? wird : (ort ? _deutscherOrt : _deutscheRoute).IsMatch(kurz) ? null : ort ? kurz : Seiten.Spiel.Titel.Englisch(kurz)); string? Mit(string? n) => n is null ? null : Masse(n);
    }
}

/// <summary>
/// Sucht zu dem, was passiert ist, einen passenden Satz und liest ihn vor (P39). Er merkt sich, was schon dran war, damit sich nichts schnell wiederholt. Gewürfelt wird mit festen Würfen, das Spiel merkt davon nichts.
/// </summary>
public sealed class Erzaehler
{
    private readonly Spielkern _k; private readonly Bergnamen _namen; private readonly Szenenregeln _r; private readonly Formate _fmt; private readonly FesterWurf _wurf;
    private readonly Dictionary<string, int> _dran = new(StringComparer.Ordinal); private int _zahl;           // Fassung und wann sie zuletzt kam, gezählt in Sätzen
    private readonly Dictionary<int, string[]> _eig = new(); private readonly List<int> _leute = new();
    /// <summary>Der Kletterer des Spielers. Er wird mit "you" angesprochen.</summary>
    public int Spieler { get; }
    /// <summary>Was auf dieser Tour schon war, auf einer Expedition über alle Etappen hinweg (TEXTWERTE Punkt 4).</summary>
    public Tourgedaechtnis Gedaechtnis { get; internal set; } = new();
    /// <summary>Kann dieser kleine Verlust wirklich eintreten: wer und was (TEXTWERTE Punkt 6).</summary>
    internal Func<int?, string, bool>? KannVerlieren { get; init; }

    public Erzaehler(Spielkern kern, Szenenregeln regeln, Bergnamen namen, int spieler, IEnumerable<int> leute)
    {
        _k = kern; _r = regeln; _namen = namen; _fmt = new Formate(kern); Spieler = spieler; _leute.AddRange(leute.Distinct()); _wurf = new FesterWurf($"szenen|{kern.Welt?.Wetter.Saat}|{spieler}");
    }
    /// <summary>Alle, von denen die Rede sein kann. Haben zwei denselben Vornamen, heißen sie mit ganzem Namen.</summary>
    public IReadOnlyList<int> Leute => _leute;
    internal void Kommt(int wer) { if (!_leute.Contains(wer)) _leute.Add(wer); }

    /// <summary>Zu dieser Lage gibt es keinen einzigen Satz. Nur für die Prüfungen, im Spiel ist es leer (TEXTWERTE Punkt 9).</summary>
    public static Action<Bergereignis, Berglage>? OhneSatz { get; set; }

    // ---- Satz suchen ------------------------------------------------------------------------------------------------------------------------------

    /// <summary>Die Fassung, die am besten passt und am längsten nicht dran war. null, wenn es für diese Lage keine gibt oder sie eben erst kam.</summary>
    /// <param name="belegt">Sätze, die schon für die nächste Szene vorgemerkt sind.</param>
    /// <param name="zustand">Krankheit oder Verletzung, um die es geht, wenn sie nicht im Ereignis steht.</param>
    /// <param name="zahl">So viele sind gerade beisammen, der Spieler mitgezählt.</param>
    /// <param name="muss">Auch wenn er vor nicht langer Zeit dran war, denn ohne ihn stünde da nichts. Kurz hintereinander kommt trotzdem keiner zweimal.</param>
    public Satz? Finde(Bergereignis e, bool allein, string? richtung, IReadOnlyList<Satz> belegt, bool muss = false, bool gesprochen = false, string? zustand = null, string? unterkunft = null, int? zahl = null)
    {
        // Für manches gibt es ein genaueres Ereignis, aber noch keinen Text. Bis dahin gilt der Satz von vorher (TEXTWERTE Punkt 10)
        if (_k.Texte.Berg.Fassungen(e.Kennung).Count == 0 && Bergereignisse.Solange(e) is { } alt) e = alt;
        int? wer = null, wen = null, ort = null; double? uhr = null; string? linie = null, teil = null, ursache = null; var zustaende = new List<string>();
        for (int i = 0; i < e.Art.Leute.Count; i++) if (e.Art.Leute[i] == "wer") wer = e.Beteiligte[i]; else wen = e.Beteiligte[i];
        for (int i = 0; i < e.Art.Werte.Count; i++)
            switch (e.Art.Werte[i])
            {
                case "ort": ort = Convert.ToInt32(e.Werte[i], CultureInfo.InvariantCulture); break;
                case "uhr": uhr = Convert.ToDouble(e.Werte[i], CultureInfo.InvariantCulture); break;
                case "linie": linie = e.Werte[i] as string; break;
                case "teil": teil = Wort(e.Werte[i]); break;
                case "ursache": ursache = Wort(e.Werte[i]); break;
                case "verletzung": zustaende.Add(Wort(e.Werte[i])); break;
            }
        if (zustand is not null) zustaende.Add(zustand);
        return Finde(e, Berglage(e.Feld, e.Tag, e.Uhr, wer, wen, ort, allein, richtung, teil, zustaende, ursache) with { Unterkunft = unterkunft, Zahl = zahl, Angaben = Entscheiden.Bergangaben.OhneSelbst(e.Angaben, Spieler, wer, wen), Gedaechtnis = Gedaechtnis, Um = wer, Wann = e.Tag.DayNumber * 24 + e.Uhr, Kann = was => KannVerlieren?.Invoke(wer, was) == true }, wer, wen, ort, uhr, linie, belegt, muss, gesprochen);
    }

    internal Satz? Finde(Bergereignis e, Berglage lage, int? wer, int? wen, int? ort, double? uhr, string? linie, IReadOnlyList<Satz> belegt, bool muss, bool gesprochen)
    {
        var alle = _k.Texte.Berg.Passende(e.Kennung, lage); if (alle.Count == 0) { OhneSatz?.Invoke(e, lage); return null; }
        // Hat die Stelle keinen Namen, passt ein Satz ohne Ort besser
        bool namenlos = ort is < 0 and var ohne && Lager?.Invoke(-1 - ohne) is null; if (namenlos && alle.Any(f => !HatLuecke(f, "ort"))) alle.RemoveAll(f => HatLuecke(f, "ort"));
        if (linie is null) alle.RemoveAll(f => HatLuecke(f, "linie")); if (gesprochen && alle.Any(f => f.Gesprochen)) alle.RemoveAll(f => !f.Gesprochen);
        Bergfassung? best = null; (int Neu, double Wert) wert = default;
        foreach (var f in alle)
        {
            if (belegt.Any(s => s.Schluessel == f.Schluessel)) continue; int alter = _dran.TryGetValue(f.Schluessel, out int n) ? _zahl - n : int.MaxValue; if (alter < (muss ? _r.WiederholungMindestens : _r.Wiederholung)) continue;
            // Zuerst, was noch nie dran war, dann was am genauesten passt. Der Wurf bringt Abwechslung zwischen fast gleich guten
            (int, double) w = (alter == int.MaxValue ? 2 : alter >= _r.Wiederholung ? 1 : 0, alter < _r.Wiederholung ? alter : f.Genau + 1.6 * _wurf[(uint)_zahl * 4096L + Streu(f.Schluessel)]);
            if (best is null || w.CompareTo(wert) > 0) (best, wert) = (f, w);
        }
        return best is null ? null : new Satz(e.Kennung, best.Schluessel, e.Tag, e.Uhr, e.Feld, wer, wen, ort, uhr, linie, best.Gesprochen) { Angaben = Nur(e.Angaben, best) };
    }
    /// <summary>Nur die Werte, die in diesem Satz vorkommen. Ein Ort braucht dazu, ob sie dort sind oder darunter.</summary>
    private static Dictionary<string, object>? Nur(IReadOnlyDictionary<string, object>? a, Bergfassung f)
    {
        if (a is null) return null; Dictionary<string, object>? r = null; foreach (string n in f.Luecken) if (a.TryGetValue(n, out var w)) (r ??= new(StringComparer.Ordinal))[n] = w; if (f.MitOrt) foreach (string n in new[] { "ort_hier", "ort_lage" }) if (a.TryGetValue(n, out var w)) (r ??= new(StringComparer.Ordinal))[n] = w; return r;
    }
    private static uint Streu(string s) { uint h = 2166136261; foreach (char c in s) h = unchecked((h ^ c) * 16777619); return h % 4096; }
    private readonly Dictionary<string, bool> _luecke = new(StringComparer.Ordinal);
    private bool HatLuecke(Bergfassung f, string name) { string k = name + "|" + f.Schluessel; if (!_luecke.TryGetValue(k, out bool ja)) _luecke[k] = ja = _k.Texte.Hole(f.Schluessel).Contains("{" + name + "}", StringComparison.Ordinal); return ja; }

    /// <summary>
    /// Manchmal steht ein Satz erst Stunden später da. Redet er vom Wetter oder von der Tageszeit, muss das dann noch stimmen (FIX-14, Fund 34 und 45): Seine Bedingungen für beides werden neu geprüft, und was nur vom Wetter handelt, gilt nur, solange es so ist.
    /// </summary>
    internal bool StimmtNoch(Satz s, int feld, DateOnly tag, double uhr)
    {
        if (s.Kennung.Length == 0) return true; var l = Berglage(feld, tag, uhr); var w = l.Wetter!; if (_k.Texte.Berg.Fassung(s.Schluessel) is { } f) foreach (var (was, werte) in f.Worte) if (was == "wetter" && !werte.Any(w.Contains) || was == "zeit" && Array.IndexOf(werte, l.Zeit) < 0) return false;
        return s.Kennung switch { "berg.regen" => w.Contains("regen"), "berg.schneefall" => w.Contains("schneefall"), "berg.nebel" => w.Contains("nebel"), "berg.gewitter" => w.Contains("gewitter"), "berg.sturm" => w.Contains("sturm"), "berg.wind" => w.Contains("wind") || w.Contains("sturm"), "berg.wetter_besser" => w.Contains("gut"), "berg.sturm_vorbei" => !w.Contains("sturm"), "berg.sicht_frei" => !w.Contains("nebel"), "berg.grosse_kaelte" or "berg.firn_hart" or "berg.fels_vereist" => w.Contains("frost"), "berg.nacht" or "berg.dunkel_weiter" => l.Zeit is "nacht" or "frueh" or "morgen", _ => true };
    }

    /// <summary>War dieser Text eben erst dran?</summary>
    public bool EbenErst(string schluessel) => _dran.TryGetValue(schluessel, out int n) && _zahl - n < _r.WiederholungMindestens;
    /// <summary>Wann er zuletzt dran war, gezählt in Sätzen, noch nie ist 0.</summary>
    internal int ZuletztDran(string schluessel) => _dran.GetValueOrDefault(schluessel);
    /// <summary>Der Satz wird jetzt gelesen.</summary>
    public void Gelesen(Satz s) { _dran[s.Schluessel] = ++_zahl; if (s.Kennung.Length > 0 && _k.Texte.Berg.Fassung(s.Schluessel) is { } f) Gedaechtnis.Gelesen(f, s.Wer, s.Tag.DayNumber * 24 + s.Um); }

    /// <summary>Ein Wert steht als Schlüssel, als Kürzel oder als Aufzählung im Ereignis. Gebraucht wird das kurze Wort dahinter.</summary>
    internal static string Wort(object w)
    {
        string s = w switch { Zustandsart z => Koerpertexte.Schluessel(z), Todesursache t => Koerpertexte.Schluessel(t), _ => Convert.ToString(w, CultureInfo.InvariantCulture)! };
        return s.Contains('.') ? s[(s.IndexOf('_') + 1)..] : s;
    }

    // ---- Die Lage in Worten (daten/ereignisliste.json, am_berg.bedingungen) ----------------------------------------------------------------------------

    public Berglage Berglage(int feld, DateOnly tag, double uhr, int? wer = null, int? wen = null, int? ort = null, bool? allein = null, string? richtung = null, string? teil = null, IReadOnlyCollection<string>? zustaende = null, string? ursache = null)
    {
        var welt = _k.Welt!; var g = _k.Gelaende!; var u = _k.Unterwegs; (tag, uhr) = Bewegung.Verhaeltnisse.Zeit(tag, uhr); var w = u.Rechnung.V.Um(feld, tag, uhr); var schnee = u.Rechnung.V.Schnee(tag, uhr).Stufe(feld);
        return new Berglage(wer == Spieler ? "du" : wen == Spieler ? "dich" : wer is null && wen is null ? null : "er", g.Bausteine.Count > g.Baustein[feld] ? g.Bausteine[g.Baustein[feld]] : null, Wetterworte(feld, tag, uhr, w), Zeitwort(tag, uhr),
            (wer ?? wen) is { } x ? Eigenschaften(x) : null, allein, welt.Jahr.Jahr, g.Z[feld], richtung, u.Rechnung.AufSchnee(feld, tag, schnee), schnee switch { Schneestufe.Knoecheltief => "knoecheltief", Schneestufe.Knietief => "knietief", Schneestufe.Huefttief => "hueftief", Schneestufe.Brusttief => "brusttief", _ => null },
            teil, zustaende, null, ursache, ort is >= 0 ? g.Orte[ort.Value].Name : null) { Mit = Mit?.Invoke(tag, uhr) };
    }
    /// <summary>Was die Gruppe gerade dabeihat und ob sie eben geschlafen hat, für die Bedingung „mit“.</summary>
    internal Func<DateOnly, double, IReadOnlyCollection<string>>? Mit { get; init; }

    private List<string> Wetterworte(int feld, DateOnly tag, double uhr, Bewegung.Wetterlage w)
    {
        var l = new List<string>(3); var welt = _k.Welt!; bool trocken = !w.Niederschlag && !w.Gewitter && !w.Nebel; var u = welt.Luft(feld, tag, uhr);
        if (trocken) l.Add(welt.Wetter.Um(welt.Zone, _k.Gelaende!.Z[feld], tag, uhr).Phase == Phase.Gut ? "klar" : "trueb"); if (trocken && !w.Sturm) l.Add("gut"); if (w.Sturm) l.Add("sturm"); else if (w.Wind == Windstufe.Kraeftig) l.Add("wind"); else if (w.Wind == Windstufe.Windstill) l.Add("windstill");
        if (w.Niederschlag) l.Add(w.Grad > 1 ? "regen" : "schneefall"); if (w.Nebel) l.Add("nebel"); if (w.Gewitter) l.Add("gewitter"); if (w.Gefroren) l.Add("frost"); if (u.Gefuehlt < _r.KaelteUnter) l.Add("kalt"); return l;
    }

    public string Zeitwort(DateOnly tag, double uhr)
    {
        if (_k.Welt!.Wetter.Hell(_k.Welt.Zone, tag) is not var (von, bis)) return "nacht"; if (Math.Abs(uhr - von) <= 1) return "frueh"; if (uhr < von || uhr >= bis) return "nacht";
        return uhr >= bis - 1 ? "abend" : uhr < 11 ? "morgen" : uhr < 14 ? "mittag" : "nachmittag";
    }

    private string[] Eigenschaften(int wer)
    {
        if (!_eig.TryGetValue(wer, out var e)) _eig[wer] = e = _k.Kartei.Finde(wer) is { } k ? k.Eigenschaften.Select(n => Wort(Bezeichnungen.Schluessel(_k.Eigenschaften[n]))).ToArray() : Array.Empty<string>(); return e;
    }

    // ---- Vorlesen -----------------------------------------------------------------------------------------------------------------------------------

    private static readonly Regex Luecke = new(@"\{(\w+)\}", RegexOptions.Compiled);

    /// <summary>Der fertige Satz in der eingestellten Sprache, mit Namen, Orten und Uhrzeiten.</summary>
    public string Text(Satz s)
    {
        string roh = _k.Texte.Hole(s.Schluessel); bool englisch = _k.Texte.IstEnglisch(s.Schluessel);
        return Texte.MitKomma(Luecke.Replace(roh, m =>
        {
            string wert = m.Groups[1].Value switch
            {
                "wer" when s.Wer is { } w => Name(w), "wen" when s.Wen is { } w => Name(w), "ort" when s.Ort is { } o => Ortsname(o, englisch, s.Kennung is not ("berg.lager_steht" or "berg.lager_weg")), "uhr" => Uhr(s.Uhr ?? s.Um, englisch), "linie" when s.Linie is { } l => Linienname(l, englisch), var x => Wert(s, x, englisch) ?? m.Value,
            };
            // Am Anfang eines Satzes steht ein großer Buchstabe
            int i = m.Index - 1; while (i >= 0 && (roh[i] == ' ' || roh[i] == '"' || roh[i] == '“')) i--; return (i < 0 || roh[i] is '.' or '!' or '?' or ':') && wert.Length > 0 ? char.ToUpper(wert[0], CultureInfo.InvariantCulture) + wert[1..] : wert;
        }));
    }

    /// <summary>Ein mitgegebener Wert in Worten. null heißt, den gibt es nicht.</summary>
    private string? Wert(Satz s, string luecke, bool en)
    {
        bool gross = char.IsUpper(luecke[0]); string n = Bergtexte.Klein(luecke); string? t = null; var w = _k.Ortswendungen; var g = _k.Gelaende!;
        if (Fuerwort.Ist(n)) { string von = Fuerwort.Von(n); int? wer = von == "wer" ? s.Wer : von == "wen" ? s.Wen : s.Angaben?.GetValueOrDefault(von) as int?; t = wer is { } p ? Fuerwort.Hole(n, _k.Kartei.Finde(p)?.Frau == true, en) : null; }
        else if (Ortswendungen.Lueckenwert(n) is { } ort) t = ort.Length == 0 ? Wendung(s, Ortswendungen.Form(n), en) : s.Angaben?.GetValueOrDefault(ort) is int o ? Ortswendung(o, Ortswendungen.Form(n), en) : null;
        else if (s.Angaben?.GetValueOrDefault(n) is { } x) t = Zahlwort(n, x, en);
        return t is not null && gross && t.Length > 0 ? char.ToUpper(t[0], CultureInfo.InvariantCulture) + t[1..] : t;
    }
    /// <summary>Wo es geschah, so gut es geht: am Ort mit Namen, im Gelände, oder in welcher Höhe.</summary>
    private string Wendung(Satz s, string form, bool en)
    {
        var g = _k.Gelaende!; var w = _k.Ortswendungen; string? lage = s.Angaben?.GetValueOrDefault("ort_lage") as string;
        if (s.Angaben?.GetValueOrDefault("ort_hier") is int o && Ortswendung(o, form == "wo" && lage is "darunter" or "darueber" ? lage : form, en) is { } name) return name;
        return w.Gelaende(Lagewerte.Baustein(g, s.Feld), form, en) ?? w.Mass("hoehe", _fmt.Meter(Math.Round(g.Z[s.Feld] / 10.0) * 10), en);
    }
    private string Ortswendung(int ort, string form, bool en)
    {
        var g = _k.Gelaende!; var w = _k.Ortswendungen; int feld = ort >= 0 ? g.Orte[ort].Feld : -1 - ort; if (ort >= 0 && g.Orte[ort].Name.Length == 0) ort = -1 - feld;
        if (Lager?.Invoke(feld) is { } lager) { string n = lager == 0 ? w.Mass("basislager", "", en) : _k.Texte.HoleIn(en, "szene.lager", ("zahl", lager)); return Ortswendungen.Frei(n, en ? "at" : "in", form, en); }
        if (ort >= 0) { string name = Bergnamen.Kurz(g.Orte[ort].Name); if (w.Ort(g.Ordner, name, form, en) is { } fertig) return fertig; string heisst = _namen.Ort(g.Ordner, g.Orte[ort].Name, en); return Ortswendungen.Frei(g.Orte[ort].Art == "gipfel" ? en ? Bergartikel.Mit(heisst, "the") : Bergartikel.Mit(heisst, "der") : heisst, en ? "at" : "an", form, en); }
        return w.Gelaende(Lagewerte.Baustein(g, feld), form, en) ?? w.Mass("hoehe", _fmt.Meter(Math.Round(g.Z[feld] / 10.0) * 10), en);
    }
    private string? Zahlwort(string name, object x, bool en)
    {
        if (!Bergangaben.Namen.TryGetValue(name, out var was)) return null;
        return was.Art switch { Angabeart.Person => Name(Convert.ToInt32(x, CultureInfo.InvariantCulture)), Angabeart.Ort => Ortsname(Convert.ToInt32(x, CultureInfo.InvariantCulture), en), Angabeart.Uhr => Uhr(Convert.ToDouble(x, CultureInfo.InvariantCulture), en), Angabeart.Name => x is string l ? Linienname(l, en) : null, _ => Zahlwort(_k, _fmt, name, x, en) };
    }
    /// <summary>Ein Wert in Worten, soweit er keine Karte und keine Leute braucht. Das Abenteuer nimmt dasselbe (TEXTWERTE Punkt 7).</summary>
    internal static string? Zahlwort(Spielkern k, Formate fmt, string name, object x, bool en)
    {
        if (!Bergangaben.Namen.TryGetValue(name, out var was)) return null; double z = x is string ? 0 : Convert.ToDouble(x, CultureInfo.InvariantCulture);
        return was.Art switch
        {
            Angabeart.Meter => fmt.Meter(Runde(z)), Angabeart.Kilo => fmt.Gewicht(Math.Max(1, Math.Round(z))), Angabeart.Zentimeter => fmt.Zentimeter(Math.Max(5, Math.Round(z / 5) * 5)),
            Angabeart.Zahl => z is >= 2 and <= 12 && !name.EndsWith("lager", StringComparison.Ordinal) /* Camp 3 steht überall gleich */ && z == Math.Floor(z) ? k.Texte.HoleIn(en, Zahlen[(int)z]) : ((long)Math.Round(z)).ToString(CultureInfo.InvariantCulture),
            Angabeart.Teil => x is string t ? k.Texte.HoleIn(en, t is "atemgeraet" ? "szene.teil_atemgeraet" : t is "hammer" ? "szene.teil_hammer" : t is "handschuh" ? "szene.teil_handschuh" : t is "brille" ? "szene.teil_brille" : "welt.teil_" + t) : null,
            Angabeart.Zustand => x is string v ? k.Texte.HoleIn(en, "koerper.zustand_" + v) : null, _ => x is string m && k.Ortswendungen.Masse.ContainsKey(m) ? k.Ortswendungen.Mass(m, "", en) : null,
        };
        static double Runde(double m) => m < 20 ? Math.Round(m) : m < 100 ? Math.Round(m / 5) * 5 : Math.Round(m / 10) * 10;
    }
    private static readonly string[] Zahlen = { "", "", "szene.zahl_2", "szene.zahl_3", "szene.zahl_4", "szene.zahl_5", "szene.zahl_6", "szene.zahl_7", "szene.zahl_8", "szene.zahl_9", "szene.zahl_10", "szene.zahl_11", "szene.zahl_12" };

    /// <summary>Der Vorname, bei zwei Leuten mit demselben Vornamen der ganze.</summary>
    public string Name(int wer) { if (_k.Kartei.Finde(wer) is not { } k) return "?"; foreach (int l in _leute) if (l != wer && _k.Kartei.Finde(l)?.Vorname == k.Vorname) return k.Name; return k.Vorname; }

    /// <summary>In einer Expedition: Welches Lager steht an diesem Feld? 0 ist das Basislager.</summary>
    internal Func<int, int?>? Lager { get; set; }
    /// <summary>Name des Orts. Ohne Namen nennt er die Höhe.</summary>
    /// <param name="kurz">Nur die Nummer des Lagers. Wo es liegt, steht in der Überschrift und wenn es neu ist, nicht in jedem Satz (TEXTE 2).</param>
    public string Ortsname(int ort, bool? englisch = null, bool kurz = false)
    {
        bool en = englisch ?? _k.Texte.Sprache == Texte.Grundsprache; var g = _k.Gelaende!; int feld = ort >= 0 ? g.Orte[ort].Feld : -1 - ort; if (ort >= 0 && g.Orte[ort].Name.Length == 0) ort = -1 - feld;
        // Ein Lager heißt nach seiner Nummer in dieser Expedition, dahinter steht, wo es ist (Merkliste 53). Der Platz selbst hat keine Nummer
        if (Lager?.Invoke(feld) is { } lager) return lager == 0 ? _k.Texte.HoleIn(en, "szene.basislager") : _k.Texte.HoleIn(en, "szene.lager", ("zahl", lager)) + (!kurz && g.Lagerlage(feld, en) is { } wo ? ", " + _k.Bergnamen.Masse(wo) + Texte.Beisatz : "");
        if (ort >= 0 && g.Orte[ort] is { Art: "lager" } platz && platz.Name.Contains("lager", StringComparison.OrdinalIgnoreCase) && (en ? platz.LageEnglisch : platz.Lage) is { } lage) return _k.Texte.HoleIn(en, "szene.ort_lage", ("lage", _k.Bergnamen.Masse(lage)));
        if (ort >= 0 && _namen.OrtImSatz(g.Ordner, g.Orte[ort].Name, en) is { } name) return name; if (ort >= 0) ort = -1 - feld;
        return _k.Texte.HoleIn(en, "szene.ort_hoehe", ("hoehe", _fmt.Meter(Math.Round(g.Z[-1 - ort] / 10.0) * 10)));
    }
    /// <summary>Der Name als Überschrift oder in einer Zeile für sich. Dort steht lieber ihr eigener Name in der Sprache der Erstbegeher als „the route“.</summary>
    public string Linientitel(string linie) => _k.Gelaende!.Route(linie) is { } r ? _namen.RouteImSatz(_k.Gelaende.Ordner, r, _k.Texte.Sprache == Texte.Grundsprache) ?? _namen.Route(_k.Gelaende.Ordner, r, _k.Texte.Sprache == Texte.Grundsprache) : Linienname(linie);
    public string Linienname(string linie, bool? englisch = null) { bool en = englisch ?? _k.Texte.Sprache == Texte.Grundsprache; return _k.Gelaende!.Route(linie) is { } r ? _namen.RouteImSatz(_k.Gelaende.Ordner, r, en) ?? _k.Texte.HoleIn(en, "szene.die_route") : _k.Werte.Tourort?.Linie is { Eigene: true } l && (l.Umgeht.Length > 0 ? l.Umgeht : l.GleichWie) is { Length: > 0 } wie && _k.Gelaende.Route(wie) is { } fast ? _namen.RouteImSatz(_k.Gelaende.Ordner, fast, en) ?? _k.Texte.HoleIn(en, "szene.die_route") : _k.Werte.Uebungstour ? _k.Texte.HoleIn(en, "szene.uebungsweg", ("ziel", _k.Werte.Uebungsziel)) : _k.Texte.HoleIn(en, "szene.eigene_linie"); }

    /// <summary>Gerechnet wird in Minuten, gezeigt werden volle Stunden (P38).</summary>
    public string Uhr(double uhr, bool? englisch = null)
    {
        int h = (int)Math.Round(uhr, MidpointRounding.AwayFromZero) % 24; bool en = englisch ?? _k.Texte.Sprache == Texte.Grundsprache; return _k.Texte.HoleIn(en, h < 12 ? "seite.fmt_uhr_vormittag" : "seite.fmt_uhr_nachmittag", ("stunde", en ? (h + 11) % 12 + 1 : h));
    }

    internal void WieBisher(Erzaehler alt) { _zahl = alt._zahl; foreach (var (k, v) in alt._dran) _dran[k] = v; }
    internal void WieBisher(JsonObject alt) { _zahl = alt["zahl"]!.GetValue<int>(); foreach (var (k, v) in alt["dran"]!.AsObject()) _dran[k] = v!.GetValue<int>(); }
    internal JsonObject Speichern() => new() { ["zahl"] = _zahl, ["tour"] = Gedaechtnis.Speichern(), ["leute"] = new JsonArray(_leute.Select(x => (JsonNode?)x).ToArray()), ["dran"] = new JsonObject(_dran.Where(x => _zahl - x.Value < 4000).OrderBy(x => x.Value).Select(x => KeyValuePair.Create(x.Key, (JsonNode?)x.Value))) };
    internal void Laden(JsonObject o) { Gedaechtnis.Laden(o["tour"]); _zahl = o["zahl"]!.GetValue<int>(); _leute.Clear(); _leute.AddRange(o["leute"]!.AsArray().Select(x => x!.GetValue<int>())); _dran.Clear(); foreach (var (k, v) in o["dran"]!.AsObject()) _dran[k] = v!.GetValue<int>(); }
}
