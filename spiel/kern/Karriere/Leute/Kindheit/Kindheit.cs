using System.Text.Json;
using System.Text.Json.Nodes;
using MountainMaster.Kern.Karriere.Fern;

namespace MountainMaster.Kern.Karriere.Leute;

/// <summary>Womit eine Kindheit beginnt. Alles davon wählt man selbst (P188).</summary>
/// <param name="Region">Eine der sieben Startregionen aus <see cref="Kindheit.Regionen"/>.</param>
/// <param name="Ort">Ein Wohnort dieser Region.</param>
/// <param name="Eigenschaften">Kennungen, drei bis sechs vom Charakter und höchstens zwei vom Körper.</param>
public sealed record Kindheitsangaben(string Region, string Ort, string Vorname, string Nachname, AussehenWahl Aussehen, Talentstufe Talent, Schwerpunkt Schwerpunkt, IReadOnlyList<string> Eigenschaften, long Saat = 1);

/// <summary>Eine Szene der Kindheit mit ihrer Frage.</summary>
/// <param name="Kennung">Zum Beispiel tour_11.</param>
/// <param name="Ziel">Wohin es geht, der Name aus daten/kindheit.json, leer zuhause.</param>
/// <param name="Antworten">Mindestens eine. Bei nur einer geht es einfach weiter.</param>
public sealed record Kindheitsszene(string Kennung, int Alter, DateOnly Tag, string Ziel, IReadOnlyList<TextRef> Text, IReadOnlyList<TextRef> Antworten, int Vorschlag)
{
    /// <summary>Die feste Tour, die man hier wirklich geht (WM-KIND), sonst leer.</summary>
    public string Tour { get; init; } = "";
}

public enum Kindheitsstand : byte { Laeuft, Fertig, Gestorben }

/// <summary>
/// Kindheit und Jugend, das Tutorial (WM1.5: P35, P186, P188). Eine durchgehende Geschichte von 1949 bis zum 1. Januar 1963, mit festen Touren und immer mehr eigenen Entscheidungen. Hier ist nur
/// der Kern: Szene, Frage, Folge. Die Welt gibt es noch nicht, bis Ende 1962 läuft sie nach der echten Geschichte. Ist man 18, übernimmt <see cref="Leutethema"/> alles in die neue Welt.
/// </summary>
public sealed partial class Kindheit
{
    private readonly Spielkern _kern; private readonly Leuteregeln _r; private readonly JsonElement _d, _e; private readonly Jugend _jugend;
    private Zufall _w;

    public Kindheitsstand Stand { get; private set; }
    public string Region { get; private set; } = "";
    public DateOnly Geboren => DateOnly.ParseExact(_e.GetProperty("geboren").GetString()!, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
    public int Alter { get; private set; } = 4;
    /// <summary>Die eigene Figur, der beste Freund und der erste Mentor stehen in der Kartei. Freund 0 heißt, er lebt nicht mehr.</summary>
    public int Spieler { get; private set; }
    public int Freund { get; private set; }
    public int Mentor { get; private set; }
    /// <summary>Wer der zweite Mentor ist oder wäre, eine der vorgefertigten Figuren.</summary>
    public string ZweiterMentor { get; private set; } = "";
    public bool PruefungGeschafft { get; private set; }
    public bool FreundGeschafft { get; private set; }
    /// <summary>Schule bis zum Abitur, sonst die Kennung des Berufs, den man gelernt hat (P300).</summary>
    public string Beruf { get; private set; } = "";
    public bool Abitur => Beruf.Length == 0;
    /// <summary>Mit 14 schenkt einem der Mentor sein altes Seil und ein paar Haken.</summary>
    public bool SeilGeschenkt { get; private set; }
    /// <summary>Hat man schon eine Route mit Wert 100 oder mehr geschafft, mag einen der zweite Mentor von Anfang an mehr.</summary>
    public bool Spektakulaer { get; private set; }
    /// <summary>Was man einmal gemacht hat, für das, was das Spiel später noch erklären muss.</summary>
    public IReadOnlyCollection<string> Gelernt => _gelernt;
    /// <summary>Eigene Touren vor 1963 mit Jahr und Schwierigkeit, sie zählen für das Ansehen am Anfang.</summary>
    public IReadOnlyList<FruehereTour> Touren => _touren;
    /// <summary>Trainingstage im Monat in Fels, Eis, Ausdauer und Kraft, der Rest der freien Tage ist Erholung.</summary>
    public IReadOnlyList<double> Training => _training;
    public int FreieTageImMonat => _e.GetProperty("freie_tage_im_monat").GetInt32();
    /// <summary>Man hat den Freund ins Training eingetragen, er übt dann an denselben Tagen mit (P188, FIX-15 F09).</summary>
    public bool FreundTrainiertMit { get; set; }
    /// <summary>Über den Knopf der Startseite angefangen: Solange der World Mode zu ist, geht es danach nicht in die Welt (FIX-15).</summary>
    public bool OhneWelt { get; set; }

    /// <summary>
    /// Was der Freund im Jahr übt: immer mindestens so viel wie in der Spalte Normal. Ist er eingetragen, macht er außerdem mit, was man selbst öfter macht.
    /// Mehr als die freien Tage werden es nicht, dann wird nur der Teil über Normal kleiner.
    /// </summary>
    private double[] Freundestraining(double training)
    {
        var normal = _jugend.Aufgeteilt(Alter < 13 ? 0 : training * 12); if (!FreundTrainiertMit || Alter < 13) return normal;
        var mehr = normal.Select((n, i) => Math.Max(0, _training[i] * 12 - n)).ToArray(); double platz = FreieTageImMonat * 12 - normal.Sum(), summe = mehr.Sum(), mal = summe > platz ? platz / summe : 1;
        return normal.Select((n, i) => n + mehr[i] * mal).ToArray();
    }

    private readonly SortedSet<string> _gelernt = new(StringComparer.Ordinal);
    private readonly List<FruehereTour> _touren = new();
    private double[] _koennen, _freundKoennen;
    private double[] _training = { 0, 0, 0, 0 };
    private int _szene; private bool _allein; private double _verletzt, _gespielt; private int _schwere, _tage;

    private Kletterer Ich => _kern.Kartei[Spieler];
    private Kletterer? DerFreund => Freund == 0 ? null : _kern.Kartei[Freund];
    /// <summary>Was man gerade kann, mit Komma.</summary>
    public double Koennen(Faehigkeit f) => _koennen[(int)f];
    public double KoennenFreund(Faehigkeit f) => _freundKoennen[(int)f];

    private Kindheit(Spielkern kern, long saat)
    {
        _kern = kern; _r = Leuteregeln.Von(kern.Karriereregeln, kern.Anlage); _d = kern.Karriereregeln.Daten["kindheit"]; _e = _r.D.GetProperty("kindheit"); _jugend = new Jugend(_d, _r); _w = new Zufall($"{saat}/kindheit");
        _koennen = _jugend.Anfang(); _freundKoennen = _jugend.Anfang();
    }

    /// <summary>Region und ihre Wohnorte (P81).</summary>
    public static IReadOnlyDictionary<string, IReadOnlyList<string>> Regionen(Spielkern kern) =>
        Leuteregeln.Von(kern.Karriereregeln, kern.Anlage).D.GetProperty("kindheit").GetProperty("startregionen").EnumerateObject().ToDictionary(r => r.Name, r => (IReadOnlyList<string>)r.Value.GetProperty("orte").EnumerateObject().Select(o => o.Name).ToArray(), StringComparer.Ordinal);

    /// <summary>Land und Namensliste zu einem Wohnort dieser Region.</summary>
    public static (string Land, string Liste) Heimat(Spielkern kern, string region, string ort) { var r = Leuteregeln.Von(kern.Karriereregeln, kern.Anlage).D.GetProperty("kindheit").GetProperty("startregionen").GetProperty(region); return (r.GetProperty("land").GetString()!, r.GetProperty("orte").GetProperty(ort).GetString()!); }

    // ---- Anfang ----------------------------------------------------------------------------------------------------------------------------------------------

    public static Kindheit Beginne(Spielkern kern, Kindheitsangaben a)
    {
        var k = new Kindheit(kern, a.Saat) { Region = a.Region };
        if (!k._e.GetProperty("startregionen").TryGetProperty(a.Region, out var region) || !region.GetProperty("orte").TryGetProperty(a.Ort, out var liste)) throw new ArgumentException("Dort beginnt keine Kindheit: " + a.Region + ", " + a.Ort);
        string land = region.GetProperty("land").GetString()!;
        // Dieselben Regeln wie für jeden neuen Kletterer, nur ein Junge und noch ohne Können
        var n = new NeuerKletterer(kern.Anlage, kern.Kartei) { Alter = 18, Frau = false, Vorname = a.Vorname, Nachname = a.Nachname, Talent = a.Talent, Schwerpunkt = a.Schwerpunkt, Aussehen = a.Aussehen };
        n.SetzeHeimat(land, liste.GetString()!);
        n.Eigenschaften.AddRange(a.Eigenschaften);
        var ich = n.Fertig(kern.Kartei, k._w);
        (ich.Heimat, ich.Geburtstag, ich.Koennen) = (a.Ort, k.Geboren, k.Ganze(k._koennen, a.Talent, a.Schwerpunkt));
        k.Spieler = ich.Nummer;
        k.ErschaffeFreund(ich, land, liste.GetString()!, a.Ort);
        k.ErschaffeMentor(land, liste.GetString()!, a.Ort);
        int spalte = a.Schwerpunkt is Schwerpunkt.EisMixed or Schwerpunkt.Hoehe or Schwerpunkt.AusdauerTempo or Schwerpunkt.UeberlebenEntdecken ? 1 : 0;
        k.ZweiterMentor = k._d.GetProperty("mentor_2").GetProperty("wer").GetProperty(a.Region)[spalte].GetString()!;
        return k;
    }

    /// <summary>Gleich alt, gleicher Schwerpunkt, und sein Charakter passt: kein Paar, das sich streitet, und wenn es geht, eine Eigenschaft, die zusammenschweißt.</summary>
    private void ErschaffeFreund(Kletterer ich, string land, string liste, string ort)
    {
        var talent = ich.Talent == Talentstufe.Niedrig || _w.Random() < .5 ? ich.Talent : ich.Talent - 1;
        var w = new Wuerfler(_kern.Anlage, _kern.Kartei, _r); var e = _kern.Eigenschaften; byte wetteifernd = e.Finde("COMPETITIVE")!.Nr;
        var f = w.Wuerfle(_w, Karriereangaben.Beginn, land, false, new Vorgabe(18, Ort: liste, Liste: "", Feld: ich.Schwerpunkt, Talent: talent, Werte: Ganze(_freundKoennen, talent, ich.Schwerpunkt), Frau: false));
        var tag = Geboren.AddDays((int)_w.RandRange(365)); (f.Heimat, f.Geburtstag) = (ort, tag);
        bool kannPassen = ich.Eigenschaften.Any(x => _r.PasstZu(x).Any()); string region = Startregeln.TalentRegion(land, f.Namensliste);
        for (int i = 0; i < 2000; i++)
        {
            bool streit = _r.HatGegensatz(ich, f) || ich.Eigenschaften.Contains(wetteifernd) && f.Eigenschaften.Contains(wetteifernd);
            if (!streit && (!kannPassen || _r.HatPassendes(ich, f) || i > 1500)) break;
            f.Eigenschaften = e.Wuerfle(_w, region, f.Schwerpunkt);
        }
        Freund = f.Nummer;
    }

    /// <summary>Ein Bekannter vom Opa, 35 bis 45, wenn man ihn mit 7 trifft, seine beste Fähigkeit ist eine 5.</summary>
    private void ErschaffeMentor(string land, string liste, string ort)
    {
        var m = _d.GetProperty("mentor_1"); var a = m.GetProperty("alter_beim_ersten_treffen"); int damals = m.GetProperty("trifft_man_mit").GetInt32();
        var w = new Wuerfler(_kern.Anlage, _kern.Kartei, _r).Wuerfle(_w, Karriereangaben.Beginn, land, false, new Vorgabe((int)_w.RandInt(a[0].GetInt32(), a[1].GetInt32()) + 18 - damals, _e.GetProperty("mentor_1_punkte").GetInt32(), m.GetProperty("beste_faehigkeit").GetInt32(), Ort: liste, Liste: "", Frau: false));
        w.Heimat = ort; Mentor = w.Nummer;
    }

    private byte[] Ganze(double[] v, Talentstufe t, Schwerpunkt s) => v.Select((x, i) => (byte)Math.Clamp((int)(x + 1e-9), 1, Hoechstwerte.Fuer(t, s, (Faehigkeit)i))).ToArray();

    // ---- Was man entscheidet -------------------------------------------------------------------------------------------------------------------------------------

    /// <summary>Der Wochenplan ab 13: Trainingstage im Monat. Er läuft bis 18 weiter, und man kann ihn jederzeit ändern.</summary>
    public void SetzeTraining(double fels, double eis, double ausdauer, double kraft)
    {
        if (Alter < _d.GetProperty("wochenplan_ab").GetInt32()) throw new InvalidOperationException("Einen Wochenplan gibt es erst mit 13");
        if (fels < 0 || eis < 0 || ausdauer < 0 || kraft < 0 || fels + eis + ausdauer + kraft > FreieTageImMonat) throw new ArgumentException($"Im Monat sind {FreieTageImMonat} Tage frei");
        _training = new[] { fels, eis, ausdauer, kraft };
    }

    /// <summary>
    /// Ab 15 kann man eigene Touren wirklich spielen, mit derselben Planung und denselben Bergen wie als Erwachsener. Was dabei herauskam, zählt statt der Pauschale für dieses Jahr.
    /// </summary>
    /// <param name="wert">Punkte der Route für das Ansehen, ab 100 staunt der zweite Mentor.</param>
    public void EigeneTour(IReadOnlyList<Lernstoff> gelernt, double tage, int stufe, double wert, bool gestorben = false, bool freundGestorben = false)
    {
        if (Alter < 15 || Stand != Kindheitsstand.Laeuft) throw new InvalidOperationException("Eigene Touren gibt es von 15 bis 17");
        var ich = Ich;
        foreach (var l in gelernt) _koennen[(int)l.Faehigkeit] = _r.Lerne(_koennen[(int)l.Faehigkeit], l.Punkte, l.Schwere, Math.Min(l.Hoechstens, Hoechstwerte.Fuer(ich.Talent, ich.Schwerpunkt, l.Faehigkeit)), ich.Talent, ich.Schwerpunkt, l.Faehigkeit);
        _gespielt += tage; if (stufe > 0) _touren.Add(new(Jahr, stufe)); Spektakulaer |= wert >= _d.GetProperty("mentor_2").GetProperty("bonus").GetProperty("einzelne_leistung_ab_wert").GetDouble();
        if (freundGestorben) FreundStirbt();
        if (gestorben) Stand = Kindheitsstand.Gestorben;
    }

    private int Jahr => Geboren.Year + Alter;

    /// <summary>Darf man bei diesem Wetter los? Bis 18 verbietet der Mentor Sturm, Gewitter, Dauerregen, starken Schneefall und Lawinenhänge in den zwei Tagen nach einem Sturm, sonst nichts.</summary>
    public static bool MentorVerbietet(int alter, bool sturm, bool gewitter, bool dauerregen, bool starkerSchneefall, bool lawinenhang, int tageNachSturm) =>
        alter < 18 && (sturm || gewitter || dauerregen || starkerSchneefall || lawinenhang && tageNachSturm <= 2);

    private void FreundStirbt() { if (Freund != 0) { _kern.Kartei.Entferne(_kern.Kartei[Freund]); Freund = 0; FreundGeschafft = false; } }

    // ---- Ein Jahr vergeht ---------------------------------------------------------------------------------------------------------------------------------------------

    /// <summary>Rechnet, was man in diesem Lebensjahr gelernt hat, und wird ein Jahr älter.</summary>
    private void EinJahr()
    {
        var ich = Ich; double mal = 1 - _verletzt;
        if (Alter >= 7)
        {
            var tour = Alter < 15 ? _jugend.Touren(_jugend.VonSelbst(Alter), Alter, Jugend.SchwereVonSelbst(Alter)) : _jugend.Touren(Math.Max(0, _tage - _gespielt) * mal, Alter, _schwere);
            _jugend.Jahr(_koennen, Alter, tour, _training.Select(t => t * 12 * mal).ToArray(), ich.Talent, _jugend.Tempo(ich.Talent, ich.Schwerpunkt), f => Hoechstwerte.Fuer(ich.Talent, ich.Schwerpunkt, f));
            if (DerFreund is { } f)
            {
                // Der Freund übt immer mindestens so viel wie in der Spalte Normal. Wer mehr mit ihm unternimmt, macht ihn noch besser
                var (training, touren, schwere) = _jugend.Spalte("normal"); bool mit = !_allein && _tage > touren;
                var t = Alter < 15 ? _jugend.Touren(_jugend.VonSelbst(Alter) - (Alter is 9 or 10 ? 2 : 0), Alter, Jugend.SchwereVonSelbst(Alter)) : _jugend.Touren(mit ? _tage : touren, Alter, mit ? Math.Max(schwere, _schwere) : schwere);
                _jugend.Jahr(_freundKoennen, Alter, t, Freundestraining(training), f.Talent, _jugend.Tempo(f.Talent, f.Schwerpunkt), x => Hoechstwerte.Fuer(f.Talent, f.Schwerpunkt, x));
                f.Koennen = Ganze(_freundKoennen, f.Talent, f.Schwerpunkt);
            }
        }
        ich.Koennen = Ganze(_koennen, ich.Talent, ich.Schwerpunkt);
        (_verletzt, _gespielt) = (0, 0);
        Alter++;
    }

    /// <summary>Ein ganzes Jahr eigene Touren von 15 bis 17, als Pauschale. Ab da kann auch etwas passieren (P186).</summary>
    private void PlaneEigene(int wieOft, int wieSchwer, bool allein)
    {
        var s = _jugend.Spalte(wieOft == 0 ? "wenig" : wieOft == 1 ? "normal" : "alles");
        (_tage, _schwere, _allein) = ((int)s.Touren, wieSchwer switch { 0 => 4, 1 => 5, _ => 7 }, allein || Freund == 0);
        double tage = Math.Max(0, _tage - _gespielt) / 20; var g = _e.GetProperty("gefahr_je_20_tage").GetProperty(wieSchwer switch { 0 => "leicht", 1 => "passend", _ => "schwer" }); var a = _e.GetProperty("allein_mal");
        double verletzt = 1 - Math.Pow(1 - g[0].GetDouble() * (_allein ? a[0].GetDouble() : 1), tage), tot = 1 - Math.Pow(1 - g[1].GetDouble() * (_allein ? a[1].GetDouble() : 1), tage);
        if (_ruhig) (verletzt, tot) = (0, 0); if (_w.Random() < tot) { Stand = Kindheitsstand.Gestorben; return; }
        if (_w.Random() < verletzt) _verletzt = _e.GetProperty("verletzt_kostet").GetDouble();
        if (!_allein && _w.Random() < tot) { FreundStirbt(); _was.Add("freund_tot"); }
        if (_verletzt > 0) _was.Add("verletzt");
        // Die zwei schwersten Touren des Jahres bleiben im Gedächtnis
        int stufe = (int)Math.Min(_schwere, Math.Max(_koennen[(int)Faehigkeit.Fels], _koennen[(int)Faehigkeit.Eis]) + 1);
        if (tage > 0) { _touren.Add(new(Jahr, stufe)); _touren.Add(new(Jahr, Math.Max(1, stufe - 1))); }
    }

    private readonly List<string> _was = new();

    /// <summary>
    /// Die Prüfung mit 16 oder 17: eine Stelle, einen Punkt schwerer als das eigene Können. Fünf Versuche, sterben kann man dabei nicht. Wer ehrlich nein sagt, hat bestanden.
    /// </summary>
    private bool Besteht(double[] koennen, bool versucht)
    {
        if (!GutGenug(koennen)) return false;
        if (!versucht) return true;
        var p = _e.GetProperty("pruefung");
        for (int i = 0; i < p.GetProperty("versuche").GetInt32(); i++) { if (_w.Random() < p.GetProperty("chance_je_versuch").GetDouble()) return true; if (_w.Random() < p.GetProperty("verletzt_je_sturz").GetDouble()) return false; }
        return false;
    }
    private bool GutGenug(double[] k) => Math.Max(k[(int)Faehigkeit.Fels], k[(int)Faehigkeit.Eis]) >= _d.GetProperty("mentor_2").GetProperty("fels_oder_eis_mindestens").GetInt32();

    // ---- Spielstand -------------------------------------------------------------------------------------------------------------------------------------------------------

    private const int Version = 1;
    public JsonObject Speichern() => new()
    {
        ["v"] = Version, ["stand"] = (int)Stand, ["region"] = Region, ["alter"] = Alter, ["szene"] = _szene, ["leute"] = new JsonArray(Spieler, Freund, Mentor), ["zweiter"] = ZweiterMentor, ["beruf"] = Beruf,
        ["ja"] = new JsonArray(PruefungGeschafft, FreundGeschafft, SeilGeschenkt, Spektakulaer, _allein), ["zahlen"] = new JsonArray(_verletzt, _gespielt, (double)_schwere, (double)_tage, (double)_oft, (double)_schwer, (double)_bestandenMit), ["folge"] = _folge, ["gelernt"] = Texte(_gelernt), ["was"] = Texte(_was),
        ["koennen"] = Zahlen(_koennen), ["freund"] = Zahlen(_freundKoennen), ["training"] = Zahlen(_training), ["mit"] = FreundTrainiertMit, ["ohne_welt"] = OhneWelt, ["touren"] = new JsonArray(_touren.Select(t => (JsonNode?)new JsonArray(t.Jahr, t.Stufe)).ToArray()), ["wuerfel"] = Wuerfelstand.Schreibe(_w), ["lehrtour"] = Lehrtour?.Speichern(), ["art"] = (int)Weg, ["neu"] = new JsonArray(NeueRoute, NeueRouteAusgang),
    };
    private static JsonArray Zahlen(IEnumerable<double> l) => new(l.Select(x => (JsonNode?)x).ToArray());
    private static JsonArray Texte(IEnumerable<string> l) => new(l.Select(x => (JsonNode?)x).ToArray());

    /// <summary>Die Kartei muss schon geladen sein, die drei Leute stehen dort.</summary>
    public static Kindheit Laden(Spielkern kern, JsonObject o)
    {
        if (o["v"]!.GetValue<int>() > Version) throw new SpielstandException("spielstand.zu_neu", ("version", o["v"]!.GetValue<int>()), ("ziel", Version));
        double[] Z(string n) => o[n]!.AsArray().Select(x => x!.GetValue<double>()).ToArray(); bool J(int i) => o["ja"]![i]!.GetValue<bool>();
        var k = new Kindheit(kern, 0)
        {
            Stand = (Kindheitsstand)o["stand"]!.GetValue<int>(), Region = o["region"]!.GetValue<string>(), Alter = o["alter"]!.GetValue<int>(), _szene = o["szene"]!.GetValue<int>(), Spieler = o["leute"]![0]!.GetValue<int>(), Freund = o["leute"]![1]!.GetValue<int>(), Mentor = o["leute"]![2]!.GetValue<int>(),
            ZweiterMentor = o["zweiter"]!.GetValue<string>(), Beruf = o["beruf"]!.GetValue<string>(), PruefungGeschafft = J(0), FreundGeschafft = J(1), SeilGeschenkt = J(2), Spektakulaer = J(3), _allein = J(4),
            _koennen = Z("koennen"), _freundKoennen = Z("freund"), _training = Z("training"), _w = Wuerfelstand.Lies(o["wuerfel"]!.GetValue<string>()),
        };
        k.FreundTrainiertMit = o["mit"]?.GetValue<bool>() ?? false; k.OhneWelt = o["ohne_welt"]?.GetValue<bool>() ?? false;
        var z = Z("zahlen"); (k._verletzt, k._gespielt, k._schwere, k._tage, k._oft, k._schwer, k._bestandenMit, k._folge) = (z[0], z[1], (int)z[2], (int)z[3], (int)z[4], (int)z[5], (int)z[6], o["folge"]!.GetValue<string>());
        foreach (var x in o["gelernt"]!.AsArray()) k._gelernt.Add(x!.GetValue<string>());
        foreach (var x in o["was"]!.AsArray()) k._was.Add(x!.GetValue<string>());
        foreach (var x in o["touren"]!.AsArray()) k._touren.Add(new(x![0]!.GetValue<int>(), x[1]!.GetValue<int>()));
        k.Weg = (Kindheitsart)(o["art"]?.GetValue<int>() ?? 0); if (o["neu"] is JsonArray neu) (k.NeueRoute, k.NeueRouteAusgang) = (neu[0]!.GetValue<int>(), neu[1]!.GetValue<string>()); if (o["lehrtour"] is JsonObject lt) k.Lehrtour = Lehrtour.Laden(kern, k, lt);
        return k;
    }
}
