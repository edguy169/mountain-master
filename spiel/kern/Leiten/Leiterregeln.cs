using System.Text.Json;
using MountainMaster.Kern.Entscheiden;

namespace MountainMaster.Kern.Leiten;

/// <summary>Was mit einem Höhenkranken geschieht (P175).</summary>
public enum Krankenrat : byte { Nichts, NichtHoeher, Runter, SofortRunter }

/// <summary>Worum es geht, wenn der Leiter mit jemandem redet (P175). Die Reihenfolge ist auch die Dringlichkeit.</summary>
public enum Gespraechsart : byte { StreitKlaeren, MutMachen, Reden }

/// <summary>Mit wem der Leiter redet, beim Streit mit zweien.</summary>
public readonly record struct Gespraech(Gespraechsart Art, int Wer, int? Mit = null);

/// <summary>Wie der Leiter die Hochträger dazu bringt, zu gehen (P176).</summary>
public enum Traegerantwort : byte { Gehen, AndererWeg, DoppelterLohn, BleibenUnten }

public enum Gipfelstart : byte { Los, Warten, ZuSpaet }

/// <summary>Ob jemand unter diesem Leiter noch mitmacht (P181).</summary>
public enum Mitmachen : byte { MachtMit, NichtMitIhmHoch, BleibtUnten, GehtHeim }

/// <summary>Warum jemand nicht allein heimgehen kann.</summary>
public enum Heimgrund : byte { Keiner, KrankNichtAllein, ZuWeitAllein, ZuWenigEssen, KeinGeld }

/// <summary>Was man einem anderen Team bietet, wenn man seine Seile oder sein Lager benutzen will (P180).</summary>
[Flags]
public enum Angebot : byte { Nichts = 0, HilftSeileLegen = 1, Material = 2, Geld = 4, Wissen = 8 }

/// <summary>
/// Alle Regeln, nach denen ein Leiter oder eine Gruppe ohne Chef eine Tour führt (P175 bis P182, Vorlage leiten.py). Die Zahlen stehen in daten/leiten.json.
/// Gewürfelt wird nur, wo jemand etwas bemerken muss. Sonst gibt die Lage die Antwort.
/// </summary>
public sealed class Leiterregeln
{
    public Entscheidung E { get; }
    public Krisenregeln Krise { get; }
    private readonly JsonElement _d;
    private readonly (double Ab, double Zahl)[] _jeTag, _warten;
    private readonly Dictionary<Wesen, double> _krank, _verschweigen, _fuehrer, _absprache, _teilen;
    private readonly double[] _zielVerschweigen, _zielAbsprache;
    private readonly double _grenzeKrank, _sofort, _nichtHoeher, _arztV, _arztK, _verschweigenAb, _vJe, _kJe, _sichtbar, _nachbar, _freund;
    private readonly double _merkt, _verfUnter, _streitUnter, _vertrUnter, _gfFuehrung, _gfVertrauen, _gfLeiter, _gfStreit;
    private readonly double _ankunft, _gefroren, _frueheste, _spaeter, _depot, _traegerWeigern, _seileTage;
    private readonly double _abGrund, _abFuehrung, _o2Steigen, _o2Schlaf, _o2Stunden, _o2Flasche;
    private readonly int _fensterKurz, _fensterNormal, _fensterLang, _ungeduldig, _geduldig, _eng, _warten8000;
    private readonly double _zweiterEnergie, _zweiterVerletzt, _ruhetage, _freieRisiko, _abGrundwert, _abVertrauen, _noch1, _noch2, _abEhrgeiz, _abRivale;
    private readonly double _alOhne, _alEnergie, _alKrank, _alEnttaeuscht, _alEng, _alFreund, _alRivale;
    private readonly double _teGrund, _teSympathie, _teSeile, _teMaterial, _teGeld, _teWissen, _teRivalen, _zzEnergie, _zzMindestens, _ausHoch, _ausUnten, _ausHeim, _heimTage, _heimErfahren, _heimUeberleben, _abbauEnergie, _abbauKg, _trainM, _trainE;
    private readonly Zielgewicht _abbauZiel;
    private readonly double _rmTempo, _rmPacken, _rmKg, _rmGetragen, _rmGeht, _rmTraeger, _rmLeer;
    /// <summary>So oft wird eine Meldung über Funk versucht, bevor sie als verpasst gilt.</summary>
    public int Funkversuche { get; }
    /// <summary>Kontrollierende reden so oft am Tag in eine abgegebene Aufgabe hinein.</summary>
    public double RedetReinJeTag { get; }
    public double VertrauenBeiBruch { get; }
    public double VertrauenBeiBruchGutGegangen { get; }
    public double AufgeflogenVertrauen { get; }
    public double RedenAlleTage => 7;
    /// <summary>So lange ruhen die, die gerade oben waren, vor dem nächsten Versuch.</summary>
    public double Ruhetage => _ruhetage;

    public Leiterregeln(JsonElement leiten, JsonElement schiefgeht, Entscheidung e)
    {
        E = e; _d = leiten; Krise = new Krisenregeln(schiefgeht, e);
        static double Z(JsonElement x, string n) => x.GetProperty(n).GetDouble();
        static (double, double)[] T(JsonElement x) => x.EnumerateArray().Select(y => (y[0].GetDouble(), y[1].GetDouble())).ToArray();
        static Dictionary<Wesen, double> Zuege(JsonElement x, params string[] nur) => x.EnumerateObject().Where(p => p.Value.ValueKind == JsonValueKind.Number && Wesenszuege.NachName(p.Name) != 0 && (nur.Length == 0 || nur.Contains(p.Name))).ToDictionary(p => Wesenszuege.NachName(p.Name), p => p.Value.GetDouble());
        static double[] Ziel(JsonElement x) { x = x.GetProperty("ziel"); return new[] { Z(x, "training"), Z(x, "normal"), Z(x, "gross"), Z(x, "traum") }; }
        var a = leiten.GetProperty("training"); _trainM = Z(a, "hoechstens_m"); _trainE = Z(a, "energie_ab");
        a = leiten.GetProperty("krank_runter"); _grenzeKrank = Z(a, "grenze"); _sofort = Z(a, "sofort_ab"); _nichtHoeher = Z(a, "nicht_hoeher_ab"); _arztV = Z(a, "arzt_vertrauen_je"); _arztK = Z(a, "arzt_koennen_je"); _krank = Zuege(a);
        a = leiten.GetProperty("verschweigen"); _verschweigenAb = Z(a, "ab"); _zielVerschweigen = Ziel(a); _verschweigen = Zuege(a); _vJe = Z(a, "vertrauen_je"); _kJe = Z(a, "krank_je"); _sichtbar = Z(a, "sichtbar_ab"); _nachbar = Z(a, "nachbar_je_punkt"); _freund = Z(a, "freund_sagt_ab"); AufgeflogenVertrauen = Z(a, "aufgeflogen_vertrauen");
        a = leiten.GetProperty("reden"); _jeTag = T(a.GetProperty("je_tag")); _merkt = Z(a, "merkt_je_punkt"); _verfUnter = Z(a, "verfassung_unter"); _streitUnter = Z(a, "streit_sympathie_unter"); _vertrUnter = Z(a, "vertrauen_unter");
        a = leiten.GetProperty("gruppenfuehrer"); _gfFuehrung = Z(a, "fuehrung"); _gfVertrauen = Z(a, "vertrauen"); _gfLeiter = Z(a, "leiter_vertrauen"); _gfStreit = Z(a, "streit"); _fuehrer = Zuege(a);
        a = leiten.GetProperty("aufbruch"); _ankunft = Z(a, "ankunft_spaetestens"); _gefroren = Z(a, "gefroren_bis"); _frueheste = Z(a, "frueheste"); _spaeter = Z(a, "undiszipliniert_spaeter");
        Funkversuche = leiten.GetProperty("funk").GetProperty("versuche_je_meldung").GetInt32(); _depot = Z(leiten.GetProperty("depot"), "energie_unter"); _traegerWeigern = Z(leiten, "hochtraeger_weigern_unter"); _seileTage = Z(leiten, "seile_pruefen_alle_tage");
        a = leiten.GetProperty("abgeben"); _abGrund = Z(a, "grund"); _abFuehrung = Z(a, "je_fuehrung"); RedetReinJeTag = Z(a, "redet_rein_je_tag");
        a = leiten.GetProperty("sauerstoff"); _o2Steigen = Z(a, "steigen"); _o2Schlaf = Z(a, "schlaf"); _o2Stunden = Z(a, "schlaf_stunden"); _o2Flasche = Z(a, "flasche");
        a = leiten.GetProperty("gipfelstart"); var f = a.GetProperty("fenster"); _fensterKurz = (int)Z(f, "waghalsig"); _fensterNormal = (int)Z(f, "normal"); _fensterLang = (int)Z(f, "vorsichtig"); _ungeduldig = (int)Z(a, "ungeduldig"); _geduldig = (int)Z(a, "geduldig"); _eng = (int)Z(a, "eng_ab_reserve_tage");
        _warten = T(leiten.GetProperty("warten")); _warten8000 = (int)Z(leiten, "warten_mit_sauerstoff_8000");
        a = leiten.GetProperty("zweiter_versuch"); _zweiterEnergie = Z(a, "energie_grenze_ab"); _zweiterVerletzt = Z(a, "verletzt_hoechstens"); _ruhetage = Z(a, "ruhe_tage"); _freieRisiko = Z(leiten.GetProperty("freie_hand"), "risiko_ab");
        a = leiten.GetProperty("absprache"); _abGrundwert = Z(a, "grund"); _abVertrauen = Z(a, "vertrauen_je"); _zielAbsprache = Ziel(a); _noch1 = Z(a, "noch_1_stunde"); _noch2 = Z(a, "noch_2_stunden"); _abEhrgeiz = Z(a, "ehrgeizig"); _abRivale = Z(a, "rivale"); VertrauenBeiBruch = Z(a, "vertrauen_bei_bruch"); VertrauenBeiBruchGutGegangen = Z(a, "vertrauen_bei_bruch_gut_gegangen");
        _absprache = Zuege(a, "diszipliniert", "undiszipliniert", "verantwortungsbewusst", "verantwortungslos", "unabhaengig", "stur", "egoistisch", "treu");
        a = leiten.GetProperty("alleingang"); _alOhne = Z(a, "ohne_auftrag"); _alEnergie = Z(a, "energie_ab"); _alKrank = Z(a, "krank_unter"); _alEnttaeuscht = Z(a, "enttaeuscht"); f = a.GetProperty("vorne"); _alEng = Z(f, "eng"); _alFreund = Z(f, "freund"); _alRivale = Z(f, "rivale");
        a = leiten.GetProperty("teilen"); _teGrund = Z(a, "grund"); _teSympathie = Z(a, "sympathie_je"); _teSeile = Z(a, "hilft_seile_legen"); _teMaterial = Z(a, "material"); _teGeld = Z(a, "geld"); _teWissen = Z(a, "wissen"); _teRivalen = Z(a, "rivalen"); _teilen = Zuege(a);
        a = leiten.GetProperty("zweites_ziel"); _zzEnergie = Z(a, "energie_grenze_ab"); _zzMindestens = Z(a, "mindestens");
        a = leiten.GetProperty("aussteigen"); _ausHoch = Z(a, "nicht_mit_ihm_hoch"); _ausUnten = Z(a, "bleibt_unten"); _ausHeim = Z(a, "geht_heim");
        a = leiten.GetProperty("heimgehen"); _heimTage = Z(a, "allein_tage"); _heimErfahren = Z(a, "allein_tage_erfahren"); _heimUeberleben = Z(a, "erfahren_ueberleben");
        a = leiten.GetProperty("abbau"); _abbauEnergie = Z(a, "energie_ab"); _abbauKg = Z(a, "kg_je_person"); _abbauZiel = Enum.GetValues<Zielgewicht>()[Array.IndexOf(new[] { "training", "normal", "gross", "traum" }, a.GetProperty("ziel").GetString())];
        a = leiten.GetProperty("rueckmarsch"); _rmTempo = Z(a, "tempo_mal"); _rmPacken = Z(a, "packen_tage"); _rmKg = Z(a, "kg_je_traeger"); _rmGetragen = Z(a, "verletzter_getragen_tempo_mal"); _rmGeht = Z(a, "verletzter_geht_tempo_mal"); _rmTraeger = Z(a, "traeger_fuer_verletzten"); _rmLeer = Z(a, "traeger_leer_tempo_mal");
    }

    private double Schwelle(Person p, string tabelle, string normal) => _d.GetProperty(tabelle).GetProperty(p.Wesen.Hat(Wesen.Kontrollierend) ? "kontrollierend" : p.Wesen.Hat(Wesen.Gelassen) ? "gelassen" : normal).GetDouble();
    private static double Summe(Dictionary<Wesen, double> t, Wesen w) => Entscheidungsregeln.Summe(t, w);

    /// <summary>Wie viel er überall drauflegt: 0,1, 0,3 oder 0,5 (P68). Sture rechnen mit der Hälfte.</summary>
    public double Reserve(Person p) => Krise.Reserve(p);

    // ---- Leute fit machen (P175) --------------------------------------------------------------------------------------------------------------

    /// <summary>Höher bringt Trainieren nichts.</summary>
    public double TrainierenBis => _trainM;
    /// <summary>Mögen sich zwei so wenig, dann haben sie Streit.</summary>
    public double StreitUnter => _streitUnter;
    /// <summary>Ab hier hat einer Kopfweh von der Höhe und geht nicht höher.</summary>
    public double NichtHoeherAb => _nichtHoeher;
    public bool DarfTrainieren(Person p, double hoehe, double krank = 0, bool aufgabe = false) => hoehe <= _trainM && p.Energie >= _trainE && krank < _nichtHoeher && p.Verletzt == 0 && !aufgabe;

    /// <summary>Was der Leiter mit einem Höhenkranken macht, soweit er davon weiß.</summary>
    /// <param name="krank">0 bis 100 auf der Krankheitsskala (P64).</param>
    /// <param name="nachtVorher">Wie krank er am Abend davor war, null wenn es neu ist.</param>
    public Krankenrat Kranker(Person leiter, double krank, double? nachtVorher = null, bool oedem = false, Person? arzt = null)
    {
        if (oedem || krank >= _sofort) return Krankenrat.SofortRunter;
        if (krank < _nichtHoeher) return Krankenrat.Nichts;
        double x = krank + (arzt is null ? 0 : (leiter.Vertrauen(arzt) - 50) / _arztV + _arztK * (arzt[Faehigkeit.Ueberleben] - 5)), g = _grenzeKrank;
        foreach (var (e, f) in _krank) if (leiter.Wesen.Hat(e)) g *= f;
        return x >= g || krank >= nachtVorher && x >= g - 10 ? Krankenrat.Runter : Krankenrat.NichtHoeher;
    }

    /// <summary>Sagt er nichts davon, dass es ihm schlecht geht?</summary>
    public bool Verschweigt(Person p, double krank, Zielgewicht ziel, Person leiter, bool platzInGefahr = true) =>
        krank < _sichtbar && krank >= _nichtHoeher && platzInGefahr && _zielVerschweigen[(int)ziel] + Summe(_verschweigen, p.Wesen) - (p.Vertrauen(leiter) - 50) / _vJe - (krank - _nichtHoeher) / _kJe >= _verschweigenAb;

    public enum WerMerktEs : byte { Niemand, Jeder, Arzt, Zeltnachbar }

    /// <summary>Ein Tag: Wer merkt es und sagt es dem Leiter?</summary>
    public WerMerktEs FaelltAuf(double krank, Person? arzt, Person? nachbar, Naehe naehe, Zufall w)
    {
        if (krank >= _sichtbar) return WerMerktEs.Jeder;
        if (arzt is not null && w.Random() < .1 * arzt[Faehigkeit.Ueberleben]) return WerMerktEs.Arzt;
        if (nachbar is not null && w.Random() < _nachbar * nachbar[Faehigkeit.Ueberleben])
        {
            double ab = nachbar.Wesen.Hat(Wesen.Verantwortungsbewusst) ? _nichtHoeher : nachbar.Wesen.Hat(Wesen.Konfliktscheu) ? _sichtbar : naehe >= Naehe.Freund ? _freund : _nichtHoeher;
            if (krank >= ab) return WerMerktEs.Zeltnachbar;
        }
        return WerMerktEs.Niemand;
    }

    /// <summary>Mit wem der Leiter heute redet, das Dringendste zuerst.</summary>
    /// <param name="sympathie">Je Paar, wie gern sie sich haben.</param>
    /// <param name="zuletzt">Je Nummer der Tag des letzten Gesprächs.</param>
    public IReadOnlyList<Gespraech> MitWemReden(Person leiter, IReadOnlyList<Person> leute, IReadOnlyList<(Person A, Person B, double Sympathie)> sympathie, Func<int, int?> zuletzt, int tag, Zufall w)
    {
        double n = 0; foreach (var (ab, zahl) in _jeTag) if (leiter[Faehigkeit.Fuehrung] >= ab) { n = zahl; break; }
        if (leiter.Wesen.Hat(Wesen.Gesellig)) n++; if (leiter.Wesen.Hat(Wesen.Verschlossen)) n--;
        var wo = new List<(Gespraech G, double Wert)>(); bool Sieht() => w.Random() < _merkt * leiter[Faehigkeit.Fuehrung];
        foreach (var (a, b, s) in sympathie) if (s < _streitUnter && Sieht()) wo.Add((new(Gespraechsart.StreitKlaeren, a.Nummer, b.Nummer), s));
        foreach (var p in leute)
        {
            if (tag - (zuletzt(p.Nummer) ?? -99) < RedenAlleTage) continue;
            if (p.Verfassung < _verfUnter && Sieht()) wo.Add((new(Gespraechsart.MutMachen, p.Nummer), p.Verfassung));
            else if (p.Vertrauen(leiter) < _vertrUnter && Sieht()) wo.Add((new(Gespraechsart.Reden, p.Nummer), p.Vertrauen(leiter)));
        }
        return wo.OrderBy(x => x.G.Art).ThenBy(x => x.Wert).Take(Math.Max(0, (int)n)).Select(x => x.G).ToArray();
    }

    // ---- Aufbauen (P176) ------------------------------------------------------------------------------------------------------------------------

    /// <summary>Wer diese Gruppe führt: der mit der besten Führung, der den Weg selbst schafft.</summary>
    /// <param name="schwerste">Wert der schwersten Stelle.</param>
    /// <param name="streit">Haben die beiden gerade Streit?</param>
    public Person Gruppenfuehrer(IReadOnlyList<Person> gruppe, double schwerste, Person leiter, bool eis = true, Func<Person, Person, bool>? streit = null)
    {
        var f = eis ? Faehigkeit.Eis : Faehigkeit.Fels; var kann = gruppe.Where(p => p[f] >= schwerste).ToArray();
        if (kann.Length == 0) return Erster(gruppe, p => p[f]);
        return Erster(kann, p =>
        {
            double x = _gfFuehrung * p[Faehigkeit.Fuehrung] + _gfLeiter * (leiter.Vertrauen(p) - 50) + Summe(_fuehrer, p.Wesen), v = 0; int n = 0; bool st = false;
            foreach (var o in gruppe) if (!ReferenceEquals(o, p)) { v += o.Vertrauen(p); n++; st |= streit?.Invoke(o, p) == true; }
            return x + (n > 0 ? _gfVertrauen * (v / n - 50) : 0) + (st ? _gfStreit : 0);
        });
    }
    internal static Person Erster(IReadOnlyList<Person> g, Func<Person, double> wert) { Person b = g[0]; double x = wert(b); for (int i = 1; i < g.Count; i++) if (wert(g[i]) is var y && y > x) (b, x) = (g[i], y); return b; }

    /// <summary>Bis dahin will man spätestens oben sein, und so früh geht man höchstens los.</summary>
    public double Ankunft => _ankunft;
    public double Frueheste => _frueheste;

    /// <summary>Uhrzeit zum Losgehen, unter 0 heißt am Abend davor. null heißt, es geht sich an einem Tag nicht aus.</summary>
    /// <param name="gefrorenStunden">Gehstunden bis hinter die letzte Stelle, die gefroren sein muss.</param>
    public double? Aufbruch(Person p, double stunden, double gefrorenStunden = 0, double? ankunft = null)
    {
        double f = 1 + Reserve(p), t = (ankunft ?? _ankunft) - stunden * f;
        if (gefrorenStunden > 0) t = Math.Min(t, _gefroren - gefrorenStunden * f);
        if (t < _frueheste) return null;
        return Math.Floor(Math.Min(t, 7) * 2) / 2 + (p.Wesen.Hat(Wesen.Undiszipliniert) ? _spaeter : 0);
    }

    /// <summary>Legt er seine Last unterwegs ab?</summary>
    public bool Depot(Person p, double stundenMitLast, double stundenOhne, double bisDunkel, bool kehrtUm = false) => kehrtUm || p.Energie < _depot || stundenMitLast > bisDunkel && bisDunkel >= stundenOhne;
    public bool SeilePruefen(double tageSeit, bool sturm = false, bool lawine = false, double neuschneeCm = 0, bool vorjahr = false) => vorjahr || sturm || lawine || neuschneeCm >= 30 || tageSeit >= _seileTage;

    /// <summary>Ist einem Hochträger das heute zu viel? Darunter geht er nicht.</summary>
    public double TraegerRechnung(Person traeger, Person leiter, Moeglichkeit m, double mehr = 0) => E.Grenze(traeger, new Zielumstand(Zielgewicht.Normal)) - E.Gefahr(traeger, m) + E.Zuschlag(traeger, new[] { leiter }, leiter, true) + mehr;
    public bool TraegerGeht(double rechnung) => rechnung >= _traegerWeigern;

    /// <summary>Gehen die Hochträger? Sonst versucht der Leiter es der Reihe nach: anderer Weg, mehr Lohn, lassen. Ab der Hälfte bleiben alle unten, ein Einzelner bleibt allein unten.</summary>
    /// <returns>Die Antwort und bei einem anderen Weg dessen Nummer.</returns>
    public (Traegerantwort Was, int Weg) Weigern(IReadOnlyList<Person> traeger, Person leiter, Moeglichkeit plan, IReadOnlyList<Moeglichkeit>? andere = null, bool geld = true)
    {
        bool Geht(Moeglichkeit m, double mehr = 0) { int nein = 0; foreach (var p in traeger) if (!TraegerGeht(TraegerRechnung(p, leiter, m, mehr))) nein++; return nein < traeger.Count / 2.0; }
        if (Geht(plan)) return (Traegerantwort.Gehen, -1);
        for (int i = 0; i < (andere?.Count ?? 0); i++) if (Geht(andere![i])) return (Traegerantwort.AndererWeg, i);
        return geld && Geht(plan, Krise.MehrLohn) ? (Traegerantwort.DoppelterLohn, -1) : (Traegerantwort.BleibenUnten, -1);
    }

    /// <summary>Wie viele Aufgaben am Tag er selbst schafft, wer eine bekommt und wie viele liegen bleiben.</summary>
    public (int Selbst, IReadOnlyList<Person> An, int Bleibt) Abgeben(Person leiter, int aufgaben, IReadOnlyList<Person> leute)
    {
        int selbst = (int)(_abGrund + _abFuehrung * leiter[Faehigkeit.Fuehrung]), rest = Math.Max(0, aufgaben - selbst); double ab = Schwelle(leiter, "abgeben", "vertrauen_ab");
        var an = leute.Where(p => leiter.Vertrauen(p) >= ab).OrderByDescending(leiter.Vertrauen).Take(rest).ToArray();
        return (selbst, an, rest - an.Length);
    }

    /// <summary>Volle Flaschen samt Reserve.</summary>
    /// <param name="leute">Je Person Stunden Steigen und Nächte mit Flasche.</param>
    public int Flaschen(Person planer, IEnumerable<(double Stunden, double Naechte)> leute) => Flaschen(Reserve(planer), leute);
    /// <param name="reserve">Was überall draufkommt, 0,1, 0,3 oder 0,5.</param>
    public int Flaschen(double reserve, IEnumerable<(double Stunden, double Naechte)> leute) => (int)Math.Ceiling(leute.Sum(x => x.Stunden * _o2Steigen + x.Naechte * _o2Stunden * _o2Schlaf) * (1 + reserve) / _o2Flasche);

    // ---- Warten und Gipfel (P177) -----------------------------------------------------------------------------------------------------------------

    /// <summary>Geht er heute los?</summary>
    /// <param name="vorhersage">Für heute und die nächsten Tage.</param>
    /// <param name="tageHin">Wer heute losgeht, ist an diesem Tag am Gipfel.</param>
    /// <param name="tageRest">So viele Tage braucht der ganze Gipfelgang samt Abstieg.</param>
    public Gipfelstart Start(Person p, IReadOnlyList<Welt.Phase> vorhersage, int tageHin, int tageUebrig, int tageRest)
    {
        int luft = tageUebrig - tageRest; if (luft < 0) return Gipfelstart.ZuSpaet;
        int n = Math.Max(1, (p.Wesen.Hat(Wesen.Waghalsig) ? _fensterKurz : p.Wesen.Hat(Wesen.Vorsichtig) ? _fensterLang : _fensterNormal) + (p.Wesen.Hat(Wesen.Geduldig) ? _geduldig : 0) + (p.Wesen.Hat(Wesen.Ungeduldig) ? _ungeduldig : 0));
        if (luft <= _eng) n = 1;                          // es wird eng, jetzt reicht der Gipfeltag
        bool gut = true, sturm = false; int bekannt = 0;
        for (int i = 0; i < n; i++)
        {
            int d = tageHin - (n >= 2 ? 1 : 0) + i; if (d < 0) d = 0; if (d >= vorhersage.Count) continue;      // ab 2 Tagen zählt der Tag davor mit, ab 3 auch der Abstieg
            bekannt++; gut &= vorhersage[d] == Welt.Phase.Gut; sturm |= vorhersage[d] == Welt.Phase.Sturm;
        }
        return gut && bekannt > 0 || luft == 0 && !sturm ? Gipfelstart.Los : Gipfelstart.Warten;
    }

    /// <summary>Wie viele Tage man auf besseres Wetter wartet, null heißt so lange, bis es geht.</summary>
    public double? WieLangeWarten(double hoehe, double essenTage, double sauerstoffTage = 0, bool abstiegGefaehrlicher = false)
    {
        if (abstiegGefaehrlicher) return null;
        double t = _warten[^1].Zahl; foreach (var (bis, tage) in _warten) if (hoehe <= bis) { t = tage; break; }
        if (hoehe is > 7500 and <= 8100 && sauerstoffTage >= 2) t = _warten8000;
        return Math.Min(t, essenTage);
    }

    /// <summary>Die Uhrzeit, zu der man spätestens umkehrt: die Dunkelheit minus Abstieg mit Reserve.</summary>
    public double Umkehrzeit(Person p, double dunkel, double abstiegStunden) => Math.Floor((dunkel - abstiegStunden * (1 + Reserve(p))) * 2) / 2;

    /// <summary>Mit wem es noch einmal geht, leer wenn es keinen zweiten Versuch gibt.</summary>
    /// <param name="leute">Je Person die Obergrenze ihrer Energie.</param>
    /// <param name="frisch">Die Nächsten waren nicht mit oben und brauchen keine Pause.</param>
    /// <param name="allein">Ist er allein unterwegs, reicht einer.</param>
    public IReadOnlyList<Person> ZweiterVersuch(Person leiter, Vorrat stand, double tageRest, double flaschen, IReadOnlyList<(Person Wer, double Obergrenze)> leute, bool frisch = false, bool allein = false)
    {
        if (tageRest + (frisch ? 0 : _ruhetage) > stand.Tage || flaschen * (1 + Reserve(leiter)) > stand.Flaschen) return Array.Empty<Person>();
        var ok = leute.Where(x => FitFuerGipfel(x.Wer, x.Obergrenze)).Select(x => x.Wer).ToArray();
        return ok.Length >= (allein ? 1 : 2) ? ok : Array.Empty<Person>();
    }
    /// <summary>Obergrenze der Energie ab 70 und höchstens leicht verletzt.</summary>
    public bool FitFuerGipfel(Person p, double obergrenze) => obergrenze >= _zweiterEnergie && p.Verletzt <= _zweiterVerletzt;

    /// <summary>Ab dieser Sympathie ist jemand ein Freund (P297).</summary>
    public const double FreundAb = 58;
    /// <summary>So sehr vertraut er ihm, dass er ihm eine Aufgabe überlässt.</summary>
    public bool Ueberlaesst(Person leiter, Person wer) => leiter.Vertrauen(wer) >= Schwelle(leiter, "abgeben", "vertrauen_ab");
    public bool FreieHand(Person leiter, Person fuehrer) => leiter.Vertrauen(fuehrer) >= Schwelle(leiter, "freie_hand", "vertrauen_ab") && fuehrer[Faehigkeit.Risiko] >= _freieRisiko;

    /// <summary>
    /// Hält er sich an Umkehrzeit und Nachfragen? Bricht er sie, entscheidet danach immer noch P170, ob er sich das zutraut.
    /// </summary>
    /// <param name="leiter">null, wenn er selbst leitet oder es keinen gibt.</param>
    public bool HaeltAbsprache(Person p, Person? leiter, Zielgewicht ziel, double stundenBisGipfel, bool rivale = false, bool leiterIstFreund = false)
    {
        if (leiter is not null && p.Wesen.Hat(Wesen.Treu) && leiterIstFreund) return true;                  // P297
        double b = _abGrundwert + (leiter is null ? 0 : (p.Vertrauen(leiter) - 50) / _abVertrauen) + Summe(_absprache, p.Wesen);
        return b >= _zielAbsprache[(int)ziel] + (stundenBisGipfel <= 1 ? _noch1 : stundenBisGipfel <= 2 ? _noch2 : 0) + (p.Wesen.Hat(Wesen.Ehrgeizig) ? _abEhrgeiz : 0) + (rivale ? _abRivale : 0);
    }

    /// <summary>Wer vorne geht, wenn jemand ohne Auftrag losgeht.</summary>
    public enum Vorne : byte { Niemand, Freund, Rivale, Eng }

    /// <summary>Geht er ohne Auftrag zum Gipfel (P178)?</summary>
    /// <param name="allein">Allein weiterzugehen, so wie er es einschätzt.</param>
    public bool Alleingang(Person p, Zielumstand ziel, Moeglichkeit allein, Person leiter, double krank = 0, bool enttaeuscht = false, Vorne vorne = Vorne.Niemand)
    {
        if (p.Energie < _alEnergie || krank >= _alKrank || allein.Wetter is not (Bergwetter.Gut or Bergwetter.Wind) || E.Verboten(p, allein)) return false;
        if (p.Wesen.Hat(Wesen.Teamspieler | Wesen.Treu | Wesen.Verantwortungsbewusst) && vorne != Vorne.Eng) return false;
        if (vorne == Vorne.Niemand && !(enttaeuscht && p.Wesen.Hat(Wesen.Ehrgeizig | Wesen.Wetteifernd | Wesen.Egoistisch | Wesen.Unabhaengig))) return false;      // es braucht einen Grund
        return E.Grenze(p, ziel) - E.Gefahr(p, allein) - E.R.AbstandNormal - _alOhne - Math.Max(0, E.Zuschlag(p, new[] { leiter }, leiter, true)) + (enttaeuscht ? _alEnttaeuscht : 0) + (vorne switch { Vorne.Eng => _alEng, Vorne.Freund => _alFreund, Vorne.Rivale => _alRivale, _ => 0 }) > 0;
    }

    // ---- Andere Expeditionen (P180) ------------------------------------------------------------------------------------------------------------------

    /// <summary>Dürfen wir ihre Seile, ihre Spur oder ihr Lager mitbenutzen?</summary>
    public bool DarfMitbenutzen(Person gefragt, double sympathie, Angebot bietet = Angebot.Nichts, bool rivalen = false, bool not = false) =>
        not || _teGrund + (sympathie - 50) / _teSympathie + (bietet.HasFlag(Angebot.HilftSeileLegen) ? _teSeile : 0) + (bietet.HasFlag(Angebot.Material) ? _teMaterial : 0) + (bietet.HasFlag(Angebot.Geld) ? _teGeld : 0) + (bietet.HasFlag(Angebot.Wissen) ? _teWissen : 0) + Summe(_teilen, gefragt.Wesen) + (rivalen ? _teRivalen : 0) >= 0;

    /// <summary>In welcher Reihenfolge die Teams gehen, je einen Tag später. Wer am wenigsten Zeit hat, zuerst, bei Gleichstand wer länger wartet.</summary>
    public static IReadOnlyList<int> WerZuerst(IReadOnlyList<(int Team, double TageUebrig, double WartetSeit)> teams) => teams.OrderBy(t => t.TageUebrig).ThenByDescending(t => t.WartetSeit).Select(t => t.Team).ToArray();

    /// <summary>Ein anderes Team war zuerst oben. Was davon noch nie geschafft war, ist ihm danach einen Schritt weniger wert, wenn es ihm darum ging (P280).</summary>
    public static (Zielgewicht Gipfel, Zielgewicht Route) ErsteVerloren(Zielgewicht gipfel, Zielgewicht route, bool dieRoute, bool nurErste)
    {
        Zielgewicht F(Zielgewicht z) => nurErste && z > 0 ? z - 1 : z;
        return dieRoute ? (gipfel, F(route)) : (F(gipfel), route);
    }

    // ---- Schluss (P181) --------------------------------------------------------------------------------------------------------------------------------

    /// <summary>Geht sich noch ein zweites Ziel aus?</summary>
    public bool ZweitesZiel(Person leiter, Vorrat stand, double tageNoetig, double kosten, bool genehmigt, IReadOnlyList<(double Obergrenze, bool Will)> leute) =>
        genehmigt && kosten <= stand.Geld && tageNoetig * (1 + Reserve(leiter)) <= stand.Tage && leute.Count(x => x.Obergrenze >= _zzEnergie && x.Will) >= _zzMindestens;

    public Mitmachen MachtNochMit(Person p, Person leiter) { double v = p.Vertrauen(leiter); return v < _ausHeim ? Mitmachen.GehtHeim : v < _ausUnten ? Mitmachen.BleibtUnten : v < _ausHoch ? Mitmachen.NichtMitIhmHoch : Mitmachen.MachtMit; }

    public (bool Ja, Heimgrund Grund) KannHeim(Person p, double gehtage, bool begleitung, double essenTage, double geld, double reisekosten, double krank = 0)
    {
        double allein = p[Faehigkeit.Ueberleben] >= _heimUeberleben ? _heimErfahren : _heimTage;
        var g = krank >= _nichtHoeher && !begleitung ? Heimgrund.KrankNichtAllein : gehtage > allein && !begleitung ? Heimgrund.ZuWeitAllein : essenTage < gehtage ? Heimgrund.ZuWenigEssen : geld < reisekosten ? Heimgrund.KeinGeld : Heimgrund.Keiner;
        return (g == Heimgrund.Keiner, g);
    }

    /// <summary>Was in einem Lager liegt und was es kostet, es zu holen.</summary>
    public readonly record struct Abbaulager(int Lager, double Kg, double Gefahr, double Tage);

    /// <summary>Welche Lager sie holen und was oben bleibt, von oben nach unten.</summary>
    public (IReadOnlyList<(int Lager, double Kg)> Holt, IReadOnlyList<(int Lager, double Kg)> Bleibt) Abbauen(Person leiter, IReadOnlyList<Abbaulager> lager, double tage, IReadOnlyList<Person> leute)
    {
        double g = E.Grenze(leiter, new Zielumstand(_abbauZiel)); int fit = leute.Count(p => p.Energie >= _abbauEnergie); var holt = new List<(int, double)>(); var bleibt = new List<(int, double)>();
        foreach (var l in lager)
        {
            double kg = l.Kg;
            if (fit > 0 && l.Gefahr <= g && l.Tage <= tage) { tage -= l.Tage; double m = Math.Min(kg, _abbauKg * fit); holt.Add((l.Lager, m)); kg -= m; }
            if (kg > 0) bleibt.Add((l.Lager, kg));
        }
        return (holt, bleibt);
    }

    /// <summary>Träger, Tage bis es losgeht und Gehtage für den Rückmarsch (P184).</summary>
    public (int Traeger, int Wartetage, int Gehtage) Rueckmarsch(double gehtage, double restKg, int getragen = 0, int geht = 0, double tageBisBestellt = 0, bool funk = false) { var r = Rueckmarsch(gehtage, restKg, getragen, geht, tageBisBestellt, funk, null, Tragtier.Keins); return (r.Traeger, r.Wartetage, r.Gehtage); }
    /// <summary>Dasselbe mit Tragtieren (P349): Ein Tier trägt einen Verletzten statt seiner Last, dafür braucht es keine sechs Träger.</summary>
    /// <param name="tiere">Null, wenn es dort keine gibt.</param>
    public (int Traeger, int Tiere, int Wartetage, int Gehtage) Rueckmarsch(double gehtage, double restKg, int getragen, int geht, double tageBisBestellt, bool funk, Marschregeln? tiere, Tragtier art)
    {
        int tr, tie = 0; if (tiere is null || art == Tragtier.Keins) tr = (int)(Math.Ceiling(restKg / _rmKg) + _rmTraeger * getragen); else { var k = tiere.Kolonne(Math.Max(0, restKg - getragen * tiere.TraegerKg), art); (tr, tie) = (k.Traeger + getragen, k.Tiere + getragen); }
        double bote = (funk ? 0 : gehtage / 2) + gehtage * _rmLeer, warten = tr > 0 ? Math.Max(_rmPacken, Math.Min(tageBisBestellt, bote)) : _rmPacken;
        return (tr, tie, (int)Math.Ceiling(warten), (int)Math.Ceiling(gehtage * (_rmTempo * (getragen > 0 ? _rmGetragen : geht > 0 ? _rmGeht : 1))));
    }

    // ---- Gruppen ohne Chef (P182) ----------------------------------------------------------------------------------------------------------------------

    /// <summary>
    /// Eine Gruppe einigt sich auf einen Plan. Der erste ist der Vorschlag, dahinter stehen Änderungen. Anders als am Berg zählt nicht das Schnellste, sondern was am nächsten an der Idee bleibt.
    /// </summary>
    /// <returns>Nummer des Plans, wer mitkommt und wer absagt.</returns>
    public (int Plan, IReadOnlyList<Person> Kommt, IReadOnlyList<Person> SagtAb, Beschluss Beschluss) PlanEinigen(IReadOnlyList<Person> gruppe, IReadOnlyList<IReadOnlyList<Moeglichkeit>> plaene, Person planer, IReadOnlyList<double> grenzen, (Person Wer, int Nr)? spieler = null)
    {
        var p = plaene.Select(l => (IReadOnlyList<Moeglichkeit>)l.Select((m, i) => m with { Stunden = i }).ToArray()).ToArray();
        var b = E.Einigen(gruppe, p, grenzen, Lagenart.Planen, planer, Gruppenart.Freunde, spieler: spieler, letztesWort: false);
        var ab = Enumerable.Range(0, gruppe.Count).Where(i => b.Haltungen[i] == Haltung.WeigertSich).ToHashSet();
        return (b.Plan, gruppe.Where((_, i) => !ab.Contains(i)).ToArray(), gruppe.Where((_, i) => ab.Contains(i)).ToArray(), b);
    }
}
