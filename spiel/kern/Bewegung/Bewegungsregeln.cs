using System.Text.Json;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Bewegung;

/// <summary>Wie eine Seilschaft eine Stelle geht (P37).</summary>
public enum Seilart : byte { OhneSeil, Gleichzeitig, Gesichert }

/// <summary>
/// Alle Zahlen aus daten/bewegung.json mit den kleinen Formeln dazu (P44, P58, P71, P96, P99, P124, P125). Einmal beim Start gebaut, danach nur noch nachgeschlagen.
/// Wer rechnen will, geht über <see cref="Stellenrechnung"/>, <see cref="Sicherung"/> und <see cref="Unterwegs"/>.
/// </summary>
public sealed class Bewegungsregeln
{
    // ---- Gehen
    public double KletternAb { get; }
    private readonly double[] _auf, _eben, _wertMal, _spuren, _inSpur, _boden;
    private readonly double _ab;
    private readonly (double Ausdauer, double Eis, double Orientierung, double Kraft) _mischWeg, _mischSchnee, _mischSeil;

    // ---- Klettern
    private readonly double[][] _minuten;
    private readonly Stufen _jahr;
    private readonly double _schnellVoll, _schnellObenAb, _schnellObenAnteil;
    private readonly Tabelle _summeZeit, _schnell;
    private readonly double[] _fehler;
    public double VorsichtigZeit { get; }
    public double VorsichtigAb { get; }
    public int EisgeraeteAb { get; }
    public double AbkletternPunkte { get; }
    public double AbkletternZeit { get; }
    private readonly double _firnHinauf, _firnHinunter; private readonly int _firnBis;
    /// <summary>Wievielmal so lang ein Firnhang dauert wie dieselbe Strecke im Fels. Dort tritt man Stufen, hinunter geht man oft einfach (EICHEN-B).</summary>
    public double FirnMal(int eis, bool abwaerts) => eis > _firnBis ? 1 : abwaerts ? _firnHinunter : _firnHinauf;
    private readonly double _flachAb, _flachMin;
    /// <summary>Auf Firn und Eis bis Wert 4 zählt, wie steil es ist: Die Minuten der Tabelle gelten für einen richtigen Hang. Ist der Grat fast eben, geht man dort und hackt nicht Meter für Meter (EICHEN-C). Hinunter steckt ein Teil davon schon im Firn.</summary>
    public double FlachMal(int eis, bool abwaerts, double laenge, double hoehe) => eis > _firnBis ? 1 : Math.Clamp(Math.Abs(hoehe) / Math.Max(1, laenge) / _flachAb, abwaerts ? (1 + _flachMin) / 2 : _flachMin, 1);
    private readonly double _gehenBis, _kletternAb;
    /// <summary>Welcher Teil auf Firn und Eis bis Wert 4 Kraft kostet wie Gehen auf festem Firn. Auf einem mäßig steilen Hang geht man mit Steigeisen, erst wo er richtig steil wird, braucht man die Arme (EICHEN-C).</summary>
    public double GehAnteil(double laenge, double hoehe) => 1 - Math.Clamp((Math.Abs(hoehe) / Math.Max(1, laenge) - _gehenBis) / (_kletternAb - _gehenBis), 0, 1);
    public int FirnBis => _firnBis;
    public double ZuDrittMal { get; }
    public Eisanteilregeln Eisanteil { get; }
    /// <summary>Wer gestützt wird und wer ihn hält, brauchen so viel länger (P322).</summary>
    public double GestuetztZeit { get; }
    /// <summary>So oft geht nach einem Fehlversuch etwas verloren (P125), und mit tauben Fingern.</summary>
    public double Verliert { get; }
    public double VerliertTaub { get; }
    /// <summary>Bis zu diesem Jahr braucht das Material zum Sichern im Fels einen Hammer.</summary>
    public int HammerBis { get; }
    public double FehlversuchStunden { get; }
    public double ZiehenStunden { get; }
    public double UmstellenStunden { get; }
    private readonly double _steht2, _steht3;
    public (double Fels, double Ausdauer) MischFels { get; }
    public (double Eis, double Ausdauer) MischEis { get; }

    // ---- Höhe und Last
    private readonly Tabelle _hoeheOhne, _hoeheMit, _last;
    private readonly double _kannGrund, _kannKraft, _lastSchnee, _lastSteil, _lastBigwall;
    private readonly Stufen _lastHoehe;
    public double BigwallAb { get; }
    public double LastHoechstens { get; }
    public double LastSchwerAb { get; }

    // ---- Chance
    private readonly Kurve _klappt, _sturz;
    private readonly double _immerAb, _darunter, _neun, _zehn;
    private readonly double[] _absturz;
    public double NurVerletztBis { get; }
    public double SchwerBis { get; }
    private readonly Tabelle _nerven;
    private readonly double[] _griff, _griffHaelt;
    private readonly double _ueberAb, _ueberMal, _bruechigMindestens;
    /// <summary>So oft rutscht je 100 m Kletterei ein Fuß oder eine Hand ab (Merkliste 38). 0 heißt ausgeschaltet. Setzbar nur für die Vergleiche in den Prüfungen.</summary>
    public double RutschtJe100 { get; set; }
    /// <summary>Am Seil kostet ein Ausrutscher so viel von einem Fehlversuch, an Zeit und an Kraft.</summary>
    public double RutschtFehlversuch { get; }

    // ---- Punkte
    public (double Fels, double Kraft) KoennenFels { get; }
    public (double Fels, double Kraft) KoennenFelsKraft { get; }
    public (double Eis, double Kraft) KoennenEis { get; }
    public double SchwaechereSeite { get; }
    public Punktwerte Punkte { get; }
    private readonly HashSet<string> _kraftFormen, _duennFormen;

    public Hakenregeln Haken { get; }
    public Sicherungsregeln Sichern { get; }
    public Abseilregeln Abseilen { get; }
    public Pendelregeln Pendeln { get; }
    public Fixseilregeln Fixseil { get; }
    public Etappenregeln Etappen { get; }
    public Nassregeln Nass { get; }
    public double BlitzJeStunde { get; }
    public double BlitzTot { get; }
    public double FesterSchneeBisGrad { get; }
    public double OhneEisgeraeteZeit { get; }
    public double LeiternAltZeit { get; }
    public double NachzugAltZeit { get; }
    public double SteigklemmenRutschen { get; }

    // ---- Seilschaften (P309)
    public (int Von, int Bis) SeilFels { get; }
    public (int Von, int Bis) SeilFirn { get; }
    public (int Von, int Bis) SeilGletscher { get; }
    public double Waghalsig { get; }
    public double VorsichtigCharakter { get; }

    public Bewegungsregeln(JsonElement d, JsonElement entscheiden)
    {
        var g = d.GetProperty("gehen");
        KletternAb = Z(g, "klettern_ab_wert"); _auf = L(g, "bergauf_m"); _eben = L(g, "eben_km"); _ab = Z(g, "bergab_mal"); _wertMal = L(g, "wert_mal"); _spuren = L(g, "spuren_mal"); _inSpur = L(g, "in_der_spur_mal");
        var b = g.GetProperty("boden_mal");
        _boden = new[] { Z(b, "fest"), Z(b, "schutt"), Z(b, "bruchharsch"), Z(b, "blankeis"), Z(b, "sand"), Z(b, "packeis"), Z(b, "dschungel") };
        static (double, double, double, double) Misch(JsonElement e) => (Zd(e, "ausdauer"), Zd(e, "eis"), Zd(e, "orientierung"), Zd(e, "kraft"));
        _mischWeg = Misch(g.GetProperty("mischung_weg")); _mischSchnee = Misch(g.GetProperty("mischung_schnee")); _mischSeil = Misch(g.GetProperty("mischung_fixseil"));

        var k = d.GetProperty("klettern");
        _minuten = new[] { L(k, "ohne_seil"), L(k, "gleichzeitig"), L(k, "gesichert") };
        _summeZeit = Tab(k.GetProperty("summe_zeit")); _jahr = new Stufen(k.GetProperty("jahr_mal")); EisgeraeteAb = (int)Z(k, "eisgeraete_ab_wert");
        AbkletternPunkte = Z(k.GetProperty("abklettern"), "punkte"); AbkletternZeit = Z(k.GetProperty("abklettern"), "zeit"); (_firnHinauf, _firnHinunter, _firnBis) = (Z(k.GetProperty("firn_mal"), "hinauf"), Z(k.GetProperty("firn_mal"), "hinunter"), (int)Z(k.GetProperty("firn_mal"), "bis_wert")); (_flachAb, _flachMin) = (Z(k.GetProperty("firn_mal"), "flach_unter"), Z(k.GetProperty("firn_mal"), "flach_mindestens")); (_gehenBis, _kletternAb) = (Z(k.GetProperty("firn_mal"), "gehen_bis_hm_je_m"), Z(k.GetProperty("firn_mal"), "klettern_ab_hm_je_m")); ZuDrittMal = Z(k, "zu_dritt_mal");
        var vl = k.GetProperty("verliert"); (Verliert, VerliertTaub, HammerBis) = (Z(vl, "chance"), Z(vl, "taub"), (int)Z(vl, "hammer_bis_jahr"));
        GestuetztZeit = Z(k, "gestuetzt_zeit_mal"); FehlversuchStunden = Z(k, "fehlversuch_minuten") / 60; ZiehenStunden = Z(k, "ziehen_minuten") / 60; UmstellenStunden = Z(k, "umstellen_minuten") / 60;
        _steht2 = Z(k.GetProperty("steht_am_stand"), "2"); _steht3 = Z(k.GetProperty("steht_am_stand"), "3");
        MischFels = (Z(k.GetProperty("mischung_fels"), "fels"), Z(k.GetProperty("mischung_fels"), "ausdauer")); MischEis = (Z(k.GetProperty("mischung_eis"), "eis"), Z(k.GetProperty("mischung_eis"), "ausdauer"));

        var a = d.GetProperty("gangart");
        _schnell = new Tabelle(a.GetProperty("schnell_zeit")); { var h = a.GetProperty("schnell_hoehe"); _schnellVoll = Z(h, "voll_bis_m"); _schnellObenAb = Z(h, "oben_ab_m"); _schnellObenAnteil = Z(h, "oben_anteil"); } VorsichtigZeit = Z(a, "vorsichtig_zeit"); VorsichtigAb = Z(a, "vorsichtig_ab_summe"); _fehler = JeGangart(a.GetProperty("fehler_mal"));

        _hoeheOhne = new Tabelle(d.GetProperty("hoehe_zeit").GetProperty("ohne_flasche")); _hoeheMit = new Tabelle(d.GetProperty("hoehe_zeit").GetProperty("mit_flasche"));
        var l = d.GetProperty("last");
        _kannGrund = L(l, "kann_kg")[0]; _kannKraft = L(l, "kann_kg")[1]; _lastHoehe = new Stufen(l.GetProperty("hoehe_mal")); _lastSchnee = Z(l, "schnee_mal"); _lastSteil = Z(l, "steil_mal"); _lastBigwall = Z(l, "bigwall_mal");
        BigwallAb = Z(l, "bigwall_ab_grad"); _last = new Tabelle(l.GetProperty("zeit_mal")); LastHoechstens = Z(l, "hoechstens"); LastSchwerAb = Z(l, "schwer_ab");

        var c = d.GetProperty("chance");
        _klappt = new Kurve(c.GetProperty("klappt")); _sturz = new Kurve(c.GetProperty("sturz")); _immerAb = Z(c, "immer_ab"); _darunter = Z(c, "darunter"); _neun = Z(c, "wert_9_zaehlt"); _zehn = Z(c, "wert_10_zaehlt");
        _absturz = Enumerable.Range(0, 11).Select(w => Z(c.GetProperty("ohne_seil_absturz"), Math.Clamp(w, 3, 9).ToString(System.Globalization.CultureInfo.InvariantCulture))).ToArray();
        NurVerletztBis = Z(c, "ohne_seil_nur_verletzt_bis_m"); SchwerBis = Z(c, "ohne_seil_schwer_bis_m"); _nerven = new Tabelle(d.GetProperty("nerven_ohne_seil"));
        _griff = L(d.GetProperty("griff_bricht"), "je_100_m"); _griffHaelt = JeGangart(d.GetProperty("griff_bricht").GetProperty("haelt_sich"));
        RutschtJe100 = Z(d.GetProperty("kleine_fehler"), "je_100_m"); RutschtFehlversuch = Z(d.GetProperty("kleine_fehler"), "am_seil_anteil_fehlversuch");
        { var u = d.GetProperty("griff_bricht").GetProperty("ueber_der_stelle"); _ueberAb = Z(u, "ab_punkten"); _ueberMal = Z(u, "je_punkt_mal"); _bruechigMindestens = Z(u, "bruechig_mindestens"); }

        var m = d.GetProperty("mischung_koennen");
        KoennenFels = (L(m, "fels")[0], L(m, "fels")[1]); KoennenFelsKraft = (L(m, "fels_kraft")[0], L(m, "fels_kraft")[1]); KoennenEis = (L(m, "eis")[0], L(m, "eis")[1]); SchwaechereSeite = Z(m, "schwaechere_seite");
        _kraftFormen = W(m.GetProperty("fels_kraft_formen")); _duennFormen = W(d.GetProperty("punkte").GetProperty("eis_duenn_formen"));
        Punkte = new Punktwerte(d.GetProperty("punkte"), Z(l, "schwer_punkte"));
        Haken = new Hakenregeln(d.GetProperty("mit_haken"));
        Sichern = new Sicherungsregeln(d.GetProperty("sicherung"), d.GetProperty("gleichzeitig"), d.GetProperty("sturz_im_firn"));
        Abseilen = new Abseilregeln(d.GetProperty("abseilen")); Pendeln = new Pendelregeln(d.GetProperty("pendeln")); Fixseil = new Fixseilregeln(d.GetProperty("fixseil")); Etappen = new Etappenregeln(d.GetProperty("etappen")); Nass = new Nassregeln(d.GetProperty("nass")); Eisanteil = new Eisanteilregeln(d.GetProperty("eisanteil"));
        { var w = d.GetProperty("wind"); _windPunkte = L(w, "punkte"); _windGehen = L(w, "gehen_mal"); WirftUmJe100 = Z(w, "orkan_wirft_um_je_100_m"); WirftUmAb = Z(w, "ausgesetzt_ab_grad"); }
        BlitzJeStunde = Z(d.GetProperty("blitz"), "je_stunde"); BlitzTot = Z(d.GetProperty("blitz"), "tot"); FesterSchneeBisGrad = Z(d.GetProperty("fester_schnee"), "hoechstens_grad");

        var z = d.GetProperty("ausruestung_zeit");
        OhneEisgeraeteZeit = Z(z, "ohne_eisgeraete_mal"); LeiternAltZeit = Z(z, "trittleitern_angeschlagen_mal"); NachzugAltZeit = Z(z, "nachzug_angeschlagen_mal"); SteigklemmenRutschen = Z(z, "steigklemmen_rutschen");

        var s = entscheiden.GetProperty("seilschaft");
        static (int, int) Paar(JsonElement e) => (e[0].GetInt32(), e[1].GetInt32());
        SeilFels = Paar(s.GetProperty("fels_und_steiles_eis")); SeilFirn = Paar(s.GetProperty("grat_und_firn")); SeilGletscher = Paar(s.GetProperty("gletscher"));
        Waghalsig = Z(entscheiden.GetProperty("grenze"), "waghalsig"); VorsichtigCharakter = Z(entscheiden.GetProperty("grenze"), "vorsichtig");
    }

    // ---- Lesen ------------------------------------------------------------------------------------------------------------------------------

    internal static double Z(JsonElement e, string n) => e.GetProperty(n).GetDouble();
    private static double Zd(JsonElement e, string n) => e.TryGetProperty(n, out var v) ? v.GetDouble() : 0;
    internal static double[] L(JsonElement e, string n) => e.GetProperty(n).EnumerateArray().Select(x => x.GetDouble()).ToArray();
    internal static HashSet<string> W(JsonElement e) => e.EnumerateArray().Select(x => x.GetString()!).ToHashSet(StringComparer.Ordinal);
    internal static Tabelle Tab(JsonElement paare) => new(paare.EnumerateArray().Select(x => x[0].GetDouble()).ToArray(), paare.EnumerateArray().Select(x => x[1].GetDouble()).ToArray());
    private static double[] JeGangart(JsonElement e) => new[] { Z(e, "normal"), Z(e, "schnell"), Z(e, "vorsichtig") };

    // ---- Gehen ------------------------------------------------------------------------------------------------------------------------------

    /// <summary>Der Wert fürs Tempo beim Gehen: auf Weg und Geröll, auf Schnee und Gletscher oder am Fixseil.</summary>
    public double GehMischung(double ausdauer, double eis, double orientierung, bool schnee) =>
        schnee ? _mischSchnee.Ausdauer * ausdauer + _mischSchnee.Eis * eis + _mischSchnee.Orientierung * orientierung : _mischWeg.Ausdauer * ausdauer + _mischWeg.Orientierung * orientierung;
    public double SeilMischung(double ausdauer, double kraft) => _mischSeil.Ausdauer * ausdauer + _mischSeil.Kraft * kraft;

    /// <summary>Stunden auf gutem Weg ohne alles (P96). Die längere Zeit zählt ganz, die kürzere halb. <paramref name="hoehenmeter"/> unter 0 heißt bergab.</summary>
    public double GehStunden(double wert, double meter, double hoehenmeter)
    {
        double auf = _auf[0] + _auf[1] * wert, h = hoehenmeter >= 0 ? hoehenmeter / auf : -hoehenmeter / (auf * _ab), s = meter / 1000 / (_eben[0] + _eben[1] * wert);
        return Math.Max(h, s) + Math.Min(h, s) / 2;
    }

    /// <summary>Wievielmal so lang wie auf einem guten Weg. Liegt tiefer Schnee, ist der Schutt darunter begraben.</summary>
    public double BodenMal(int wert, Untergrund boden, Schneestufe schnee, bool fertigeSpur)
    {
        double w = _wertMal[Math.Clamp(wert, 0, 2)];
        return schnee == Schneestufe.Keiner ? Math.Max(w, _boden[(int)boden]) : w * SchneeMal(schnee, fertigeSpur);
    }
    public double SchneeMal(Schneestufe schnee, bool fertigeSpur) => (fertigeSpur ? _inSpur : _spuren)[(int)schnee];

    /// <summary>Höhe fürs Tempo (P96). Beim Klettern und bergab zählt nur die Hälfte von dem, was dazukommt.</summary>
    public double HoeheMal(double hoehe, bool flasche, bool halb) { double m = (flasche ? _hoeheMit : _hoeheOhne)[hoehe]; return halb ? 1 + (m - 1) / 2 : m; }

    /// <summary>Wie viel vom Zeitgewinn (und vom Mehrverbrauch) beim schnellen Gehen in dieser Höhe noch bleibt (EICHEN-E).</summary>
    public static double SchnellAnteil(double hoehe, double voll, double obenAb, double obenAnteil) => 1 - (1 - obenAnteil) * Math.Clamp((hoehe - voll) / (obenAb - voll), 0, 1);
    /// <summary>Schnell gehen: Anteil der eigenen normalen Zeit nach dem Wert in der Mischung fürs Tempo. In dünner Luft bringt es immer weniger, ganz oben nichts mehr (EICHEN-E).</summary>
    public double GangartZeit(Gangart g, double mischung, double hoehe = 0) => g switch { Gangart.Schnell => 1 - (1 - _schnell[mischung]) * SchnellAnteil(hoehe, _schnellVoll, _schnellObenAb, _schnellObenAnteil), Gangart.Vorsichtig => VorsichtigZeit, _ => 1 };
    public double FehlerMal(Gangart g) => _fehler[(int)g];

    // ---- Last -------------------------------------------------------------------------------------------------------------------------------

    public enum Lastgelaende { Weg, Schnee, Steil, Bigwall }

    /// <summary>Wie viel Kilo jemand tragen kann (P66).</summary>
    public double KannTragen(double kraft, double hoehe, Lastgelaende wo) =>
        (_kannGrund + _kannKraft * kraft) * _lastHoehe[hoehe] * (wo switch { Lastgelaende.Schnee => _lastSchnee, Lastgelaende.Steil => _lastSteil, Lastgelaende.Bigwall => _lastBigwall, _ => 1 });
    /// <summary>Wievielmal so lang mit dieser Last. 1 heißt voll beladen, mehr als vier Drittel geht nicht.</summary>
    public double LastZeit(double anteil) => anteil > LastHoechstens + 1e-9 ? double.PositiveInfinity : _last[anteil];

    // ---- Klettern ---------------------------------------------------------------------------------------------------------------------------

    /// <summary>Minuten je 100 m, wenn man einen Punkt besser ist.</summary>
    public double KletterMinuten(Seilart art, int wert) => _minuten[(int)art][Math.Clamp(wert, 3, 9) - 3];
    public double SummeZeit(double summe) => _summeZeit[summe];
    public double JahrMal(int jahr) => _jahr[jahr];
    public double StehtAmStand(int leute) => leute < 2 ? 0 : leute == 2 ? _steht2 : _steht3;

    /// <summary>Eine 9 zählt beim Klettern wie eine 11 und eine 10 wie eine 13, im Eis genauso.</summary>
    public double Schwere(int wert) => wert == 9 ? _neun : wert >= 10 ? _zehn : wert;

    /// <summary>Chance, dass die Stelle beim nächsten Versuch klappt (P44).</summary>
    public double Klappt(double summe, Gangart g = Gangart.Normal)
    {
        if (summe >= _immerAb) return 1;
        double p = summe < _klappt.Von ? _darunter : _klappt[summe];
        return g == Gangart.Normal ? p : Math.Max(Math.Min(p, _darunter), 1 - (1 - p) * FehlerMal(g));
    }
    /// <summary>Chance auf einen Sturz bei einem Versuch.</summary>
    public double Sturz(double summe, Gangart g = Gangart.Normal) => summe >= _immerAb ? 0 : Math.Min(1 - Klappt(summe, g), _sturz[summe] * FehlerMal(g));

    /// <summary>Ohne Seil: wie oft ein Fehlversuch zum Absturz wird, nach dem Grad der Stelle.</summary>
    public double AbsturzOhneSeil(int wert) => _absturz[Math.Clamp(wert, 0, 10)];
    /// <summary>Abzug für die Nerven ohne Seil, so weit einen die Stelle fordert.</summary>
    public double NervenAbzug(double nerven, double summe) => _nerven[nerven] * Math.Clamp(1 - summe / 3, 0, 1);

    public double GriffBricht(int fest, double meter) => 1 - Math.Pow(1 - _griff[Math.Clamp(fest, 0, 3)], meter / 100);
    public double GriffHaelt(Gangart g) => _griffHaelt[(int)g];
    /// <summary>Wie oft er sich nicht halten kann, wenn ein Griff bricht: nach der Gangart, und wer weit über der Stelle steht, viel seltener (EICHEN-E).</summary>
    public double HaeltNicht(Gangart g, double summe, int fest) => (1 - _griffHaelt[(int)g]) * Math.Max(fest >= 2 ? _bruechigMindestens : 0, Math.Pow(_ueberMal, Math.Max(0, summe - _ueberAb)));

    /// <summary>Rutscht ihm auf dieser Strecke ein Fuß oder eine Hand ab? Das passiert jedem gleich oft, mit und ohne Seil.</summary>
    public double Rutscht(double meter) => RutschtJe100 <= 0 ? 0 : 1 - Math.Pow(1 - RutschtJe100, meter / 100);
    /// <summary>Und wie oft kann er sich dann nicht halten? Dieselbe Rechnung wie beim Griff in festem Fels: Abstand zum eigenen Können samt Müdigkeit, Nässe und Einüben, und die Gangart.</summary>
    public double RutschtWeg(Gangart g, double summe) => HaeltNicht(g, summe, 0);

    // ---- Wind (WETTER Punkt 1) ----------------------------------------------------------------------------------------------------------------
    private readonly double[] _windPunkte, _windGehen;
    /// <summary>So viele Punkte kostet das Wetter beim Klettern: der Wind, der ankommt, oder das Gewitter wie bisher. Es zählt nur das Schlimmere.</summary>
    public double WindPunkte(in Wetterlage w) => Math.Min(_windPunkte[(int)w.AmMann], w.Gewitter ? Punkte.Sturm : 0);
    /// <summary>So viel länger dauert das Gehen in diesem Wind.</summary>
    public double WindGehen(Windstufe w) => _windGehen[(int)w];
    /// <summary>So oft wirft ihn im Orkan je 100 m eine Bö um, auf Graten und wo es ausgesetzt und mindestens so steil ist.</summary>
    public double WirftUmJe100 { get; }
    public double WirftUmAb { get; }

    public bool BrauchtKraft(string baustein) => _kraftFormen.Contains(baustein);
    public bool DuennesEis(string baustein) => _duennFormen.Contains(baustein);
}

/// <summary>Werte, die ab einem Jahr oder einer Höhe gelten, dazwischen bleibt der frühere.</summary>
public sealed class Stufen
{
    private readonly double[] _ab, _wert;
    public Stufen(JsonElement paare) { _ab = paare.EnumerateArray().Select(x => x[0].GetDouble()).ToArray(); _wert = paare.EnumerateArray().Select(x => x[1].GetDouble()).ToArray(); }
    public double this[double x] { get { int i = _ab.Length - 1; while (i > 0 && x < _ab[i]) i--; return _wert[i]; } }
}

/// <summary>Chancen, zwischen denen über das Verhältnis von Klappen zu Nichtklappen gerechnet wird, nach oben mit derselben Steigung weiter.</summary>
public sealed class Kurve
{
    private readonly double[] _x, _l;
    public double Von => _x[0];
    public Kurve(JsonElement paare)
    {
        _x = paare.EnumerateArray().Select(e => e[0].GetDouble()).ToArray();
        _l = paare.EnumerateArray().Select(e => Math.Log(e[1].GetDouble() / (1 - e[1].GetDouble()))).ToArray();
    }
    public double this[double x]
    {
        get
        {
            int n = _x.Length, i = 0;
            if (x < _x[0]) x = _x[0];
            while (i < n - 2 && x > _x[i + 1]) i++;
            double l = _l[i] + (_l[i + 1] - _l[i]) * (x - _x[i]) / (_x[i + 1] - _x[i]);
            return 1 / (1 + Math.Exp(-l));
        }
    }
}

/// <summary>Was beim Klettern an Punkten dazukommt und abgeht.</summary>
public sealed class Punktwerte
{
    public readonly double Sturm, Dunkel, DunkelBekannt, EinuebenBis6, EinuebenMax, Nass, Vereist, VereistOhneEisen, Bruechig, KlammeFinger, GrosseKaelte, EisWeich, EisDuenn, NeuschneeAufEis, GuteStufen, SchneeWeich, Bruchharsch, BruchharschStunden, SteigeisenAb, LastSchwer, OhneSteigeisen, OhnePickel, Angeschlagen, TeilFehlt, Notbehelf, NotbehelfAb, FirnGriffig, BlankeisStattFirn, Flash;
    private readonly Tabelle _geuebt;
    private readonly Tabelle _eisKalt;
    private readonly double _eisKaltAb;
    private readonly double[] _eisOhne;
    internal Punktwerte(JsonElement d, double lastSchwer)
    {
        double Z(string n) => Bewegungsregeln.Z(d, n);
        Sturm = Z("sturm"); Dunkel = Z("dunkel"); DunkelBekannt = Z("dunkel_bekannt_oder_firn"); EinuebenBis6 = Z("einueben_bis_grad_6"); EinuebenMax = Z("einueben_hoechstens"); Nass = Z("fels_nass");
        Vereist = Z("fels_vereist"); VereistOhneEisen = Z("fels_vereist_ohne_eisen"); Bruechig = Z("fels_bruechig"); KlammeFinger = Z("klamme_finger"); GrosseKaelte = Z("grosse_kaelte_grad"); EisWeich = Z("eis_weich"); EisDuenn = Z("eis_duenn");
        NeuschneeAufEis = Z("neuschnee_auf_eis"); GuteStufen = Z("gute_stufen"); SchneeWeich = Z("schnee_weich"); Bruchharsch = Z("bruchharsch"); BruchharschStunden = Z("bruchharsch_stunden"); SteigeisenAb = Z("steigeisen_ab_grad"); LastSchwer = lastSchwer; OhneSteigeisen = Z("ohne_steigeisen"); OhnePickel = Z("ohne_pickel"); Angeschlagen = Z("angeschlagen");
        TeilFehlt = Z("teil_fehlt"); Notbehelf = Z("notbehelf"); NotbehelfAb = Z("notbehelf_ab_ueberleben"); FirnGriffig = Z("firn_griffig"); BlankeisStattFirn = Z("blankeis_statt_firn"); Flash = Bewegungsregeln.Z(d.GetProperty("einueben"), "flash"); _geuebt = new Tabelle(d.GetProperty("einueben").GetProperty("tage"));
        var e = d.GetProperty("eis_sehr_kalt").EnumerateArray().Select(x => (X: x[0].GetDouble(), Y: x[1].GetDouble())).OrderBy(x => x.X).ToArray();
        _eisKalt = new Tabelle(e.Select(x => x.X).ToArray(), e.Select(x => x.Y).ToArray()); _eisKaltAb = e[^1].X; _eisOhne = Bewegungsregeln.L(d, "eis_ohne_geraete_ab_5");
    }
    /// <summary>Punkte, weil man diese Route kennt oder eingeübt hat (P71), noch ohne die Grenze bei leichten Stellen.</summary>
    public double Geuebt(Einuebung e) => e.Tage >= 1 ? _geuebt[e.Tage] : e.Geklettert ? _geuebt[1] : e.VonAnderen ? Flash : 0;
    /// <summary>Punkte weniger im Eis ab Wert 5 ohne Eisgeräte, wie mit geraden. Dass ein wichtiges Teil fehlt, kommt noch dazu.</summary>
    public double EisOhneGeraete(int wert) => wert < 5 ? 0 : _eisOhne[Math.Min(wert, 7) - 5];
    public double EisKalt(double grad) => grad > _eisKaltAb ? 0 : _eisKalt[grad];
}

/// <summary>Klettern mit Haken (P70, P126). Stelle im Feld: 0 stecken schon, 1 gute, 2 dünne, 3 kaum Risse, 4 nur Bohrhaken.</summary>
public sealed class Hakenregeln
{
    public readonly double Fels, Risiko, Ausdauer, ErlaubtBis, NeueLinie, MeterJeTeil;
    private readonly double[] _wert, _stunden;
    internal Hakenregeln(JsonElement d)
    {
        var m = d.GetProperty("mischung");
        Fels = Bewegungsregeln.Z(m, "fels"); Risiko = Bewegungsregeln.Z(m, "risiko"); Ausdauer = Bewegungsregeln.Z(m, "ausdauer");
        _wert = Bewegungsregeln.L(d, "wert"); _stunden = Bewegungsregeln.L(d, "stunden"); ErlaubtBis = Bewegungsregeln.Z(d, "erlaubt_bis_chance"); NeueLinie = Bewegungsregeln.Z(d, "neue_linie_mal"); MeterJeTeil = Bewegungsregeln.Z(d, "meter_je_teil");
    }
    public int Wert(int riss) => (int)_wert[riss];
    /// <summary>Stunden je 100 m mit dem Material von 1963. Wo Haken stecken oder nur Bohrhaken gehen, hilft neueres Material nicht.</summary>
    public double Stunden(int riss, double dauerMal) => _stunden[riss] * (riss is 0 or 4 ? 1 : dauerMal);
}

public sealed class Sicherungsregeln
{
    public readonly double SeillaengeM, Leicht, Normal, Schwer, LeichtAb, SchwerBis, DuennesEis, BohrhakenMinuten, StecktMinuten, BruechigMal, WeichesEisMal, AngeschlagenMal, JeAusgerissen, KraftJePunkt, KraftAb, SeilReisst, SeilLeidet;
    public readonly int StandTeile;
    public readonly double Felsgrat, Firngrat, FirnJePunkt, Hart, Glatt, TeilJeM, FirnVon, FirnBis, FaengtWeich, FaengtHart, FaengtJePunkt;
    private readonly double[] _riss;
    private readonly Stufen _eisen, _bohr;
    private readonly Dictionary<string, int> _ohneAngabe;
    internal Sicherungsregeln(JsonElement s, JsonElement g, JsonElement f)
    {
        double Z(string n) => Bewegungsregeln.Z(s, n);
        SeillaengeM = Z("seillaenge_m"); Leicht = Z("minuten_leicht"); Normal = Z("minuten_normal"); Schwer = Z("minuten_schwer"); LeichtAb = Z("leicht_ab_summe"); SchwerBis = Z("schwer_bis_summe"); DuennesEis = Z("duennes_eis_dauer_mal");
        BohrhakenMinuten = Z("bohrhaken_minuten"); StecktMinuten = Z("steckt_minuten"); BruechigMal = Z("bruechig_haelt_mal"); WeichesEisMal = Z("weiches_eis_haelt_mal"); AngeschlagenMal = Z("angeschlagen_haelt_mal"); JeAusgerissen = Z("je_ausgerissenes_mal"); StandTeile = (int)Z("stand_teile");
        KraftJePunkt = Z("kraft_haelt_je_punkt"); KraftAb = Z("kraft_ab"); SeilReisst = Z("seil_reisst_angeschlagen"); SeilLeidet = Z("seil_leidet");
        _riss = Bewegungsregeln.L(s, "riss_dauer_mal"); _eisen = new Stufen(s.GetProperty("eisen_minuten")); _bohr = new Stufen(s.GetProperty("bohrhaken_haelt"));
        _ohneAngabe = s.GetProperty("risse_ohne_angabe").EnumerateObject().Where(p => p.Value.ValueKind == JsonValueKind.Number).ToDictionary(p => p.Name, p => p.Value.GetInt32(), StringComparer.Ordinal);
        Felsgrat = Bewegungsregeln.Z(g, "felsgrat"); Firngrat = Bewegungsregeln.Z(g, "firngrat"); FirnJePunkt = Bewegungsregeln.Z(g, "firn_weich_je_punkt_eis"); Hart = Bewegungsregeln.Z(g, "harter_firn_oder_eis"); Glatt = Bewegungsregeln.Z(g, "glatte_wand"); TeilJeM = Bewegungsregeln.Z(g, "ein_teil_je_m");
        FirnVon = Bewegungsregeln.L(g, "firn_weich")[0]; FirnBis = Bewegungsregeln.L(g, "firn_weich")[1];
        FaengtWeich = Bewegungsregeln.Z(f, "weich"); FaengtHart = Bewegungsregeln.Z(f, "hart"); FaengtJePunkt = Bewegungsregeln.Z(f, "je_punkt_eis_ueber_5");
    }
    /// <summary>Dünne Risse dauern 1,5-mal, kaum Risse 3-mal so lang.</summary>
    public double RissDauer(int riss) => _riss[Math.Clamp(riss, 1, 3) - 1];
    public double EisMinuten(int jahr) => _eisen[jahr];
    public double BohrhakenHaelt(int jahr) => _bohr[jahr];
    public int RissOhneAngabe(string baustein) => _ohneAngabe.TryGetValue(baustein, out int r) ? r : _ohneAngabe["sonst"];
}

public sealed class Abseilregeln
{
    public readonly double StundenZuZweit, StundenJeWeiterer, Klemmt, KlemmtSchlecht, Fehler, WenigEnergieMal, WenigEnergie, DunkelMal, SturmMal;
    internal Abseilregeln(JsonElement d)
    {
        double Z(string n) => Bewegungsregeln.Z(d, n);
        StundenZuZweit = Z("minuten_zu_zweit") / 60; StundenJeWeiterer = Z("je_weiterer_minuten") / 60; Klemmt = Z("klemmt"); KlemmtSchlecht = Z("klemmt_sturm_oder_bruechig"); Fehler = Z("fehler");
        WenigEnergieMal = Z("fehler_wenig_energie_mal"); WenigEnergie = Z("wenig_energie"); DunkelMal = Z("fehler_dunkel_mal"); SturmMal = Z("fehler_sturm_mal");
    }
}

public sealed class Fixseilregeln
{
    public readonly double StueckM, SteilAb, HinunterMal, LegenMal, LegenAb, AusbessernMal, EisbruchMal, GeschuetztMal, Reisst, Versteckt, SchlechteSicht, SturzAb, BegrabenAb, AusgrabenMal;
    public readonly double[] AnkerFolge;
    public readonly Stufen Kg, JeWoche, Anker;
    public readonly Tabelle FindetVersteckte;
    internal Fixseilregeln(JsonElement d)
    {
        double Z(string n) => Bewegungsregeln.Z(d, n);
        StueckM = Z("stueck_m"); SteilAb = Z("steil_ab_grad"); HinunterMal = Z("hinunter_mal"); LegenMal = Z("legen_mal"); LegenAb = Z("legen_ab_summe"); AusbessernMal = Z("ausbessern_mal"); EisbruchMal = Z("im_eisbruch_mal"); GeschuetztMal = Z("geschuetzte_felswand_mal");
        Reisst = Z("reisst_angeschlagen"); Versteckt = Z("versteckt"); SchlechteSicht = Z("schlechte_sicht_mal"); AnkerFolge = Bewegungsregeln.L(d, "anker_haelt_folge"); SturzAb = Z("sturz_ab_grad"); BegrabenAb = Z("begraben_ab_cm"); AusgrabenMal = Z("ausgraben_mal");
        Kg = new Stufen(d.GetProperty("kg")); JeWoche = new Stufen(d.GetProperty("schlechter_je_woche")); Anker = new Stufen(d.GetProperty("anker_haelt")); FindetVersteckte = new Tabelle(d.GetProperty("findet_versteckte"));
    }
}

public sealed class Etappenregeln
{
    public readonly double StelleM, HoechstensMin, ZuKurzMin, NeuAbPunkten, GefahrAb, BergaufM, BergabM, EbenM;
    internal Etappenregeln(JsonElement d)
    {
        double Z(string n) => Bewegungsregeln.Z(d, n);
        StelleM = Z("stelle_m"); HoechstensMin = Z("hoechstens_minuten"); ZuKurzMin = Z("zu_kurz_minuten"); NeuAbPunkten = Z("neu_ab_punkten"); GefahrAb = Z("gefahr_ab_stufe"); BergaufM = Z("gehen_bergauf_m"); BergabM = Z("gehen_bergab_m"); EbenM = Z("gehen_eben_m");
    }
}

public sealed class Nassregeln
{
    public readonly double Schauer, Dauerregen, WolkenMal, Vereist; public readonly int DauerregenAb, RueckblickTage;
    internal Nassregeln(JsonElement d)
    {
        double Z(string n) => Bewegungsregeln.Z(d, n);
        Schauer = Z("schauer_stunden"); Dauerregen = Z("dauerregen_stunden"); WolkenMal = Z("wolken_mal"); Vereist = Z("vereist_stunden"); DauerregenAb = (int)Z("dauerregen_ab_schritten"); RueckblickTage = (int)Z("rueckblick_tage");
    }
}

/// <summary>Wie sich der Anteil Eis eines Felds mit Fels und Eis im Jahr verschiebt (P97).</summary>
public sealed class Eisanteilregeln
{
    public readonly double WinterDazu, WinterUnter, Sommer, TrockenUeber, KeinsUnter;
    public readonly int Tage, TrockenTage;
    internal Eisanteilregeln(JsonElement d)
    {
        double Z(string n) => Bewegungsregeln.Z(d, n);
        WinterDazu = Z("winter_dazu"); WinterUnter = Z("winter_unter_grad"); Sommer = Z("sommer_grad"); TrockenUeber = Z("trocken_ueber_grad"); KeinsUnter = Z("keins_unter"); Tage = (int)Z("tage"); TrockenTage = (int)Z("trocken_tage");
    }
    /// <summary>Von 1 (voller Winter) über 0 (wie in der Karte) bis -1 (warm und trocken).</summary>
    public double Lage(double mittel, bool trocken) => mittel < Sommer ? Math.Min(1, (Sommer - mittel) / (Sommer - WinterUnter)) : trocken ? -Math.Min(1, (mittel - Sommer) / (TrockenUeber - Sommer)) : 0;
    public double Anteil(double karte, double lage) { double a = lage >= 0 ? karte + lage * (1 - karte) * WinterDazu : karte * (1 + lage); return a < KeinsUnter ? 0 : a; }
}
