using System.Globalization;
using System.Text.Json;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern;

/// <summary>Was die Eigenschaften eines Kletterers am Körper ändern, einmal nachgeschlagen.</summary>
internal sealed record Koerpermerkmale(double Frost, double Auskuehlen, double Hitze, double Reserven, double Erholung, double Rueckfall, double Dauerschaden, double Durchfall, double Auszehrung, double Schlaf, double MerktGefahr);

/// <summary>
/// Alle Regeln für den Körper (S3.3 und S3.4) mit ihren Zahlen aus daten/koerper.json. Einmal gebaut, danach wird nur nachgeschlagen, keine Datei gelesen.
/// Hat selbst keinen Stand, darum können viele Rechnungen dieselben Regeln benutzen.
/// </summary>
public sealed partial class Koerperregeln
{
    private const int F = Begriffe.AnzahlFaehigkeiten;
    private static readonly int Arten = Enum.GetValues<Zustandsart>().Length;

    private readonly Func<string, byte> _eigenschaft;

    // Energie
    private readonly double[] _boden, _fertigeSpur;
    private readonly double[][] _spuren;
    private readonly double _klettern, _gesichert, _hakenMal, _abseilen, _gehenObenAb, _gehenObenMal, _zusatzSitzen, _vorsichtigEnergie, _vorsichtigZeit, _fehlversuch, _zieht, _gezogen, _erschoepftUnter;
    private readonly Tabelle _ausdauer, _hoeheOhne, _hoeheMit, _mehrverbrauch, _zusatz, _last, _schnell, _schnellZeit;
    private readonly double _schnellVoll, _schnellObenAb, _schnellObenAnteil;
    private readonly double[] _mixWeg, _mixSchnee, _mixFels;
    // Erholung
    private readonly double[] _pause, _platz;
    private readonly double _nachtStunden, _ohneEssen;
    private readonly double[] _schlafsack;
    private readonly Tabelle _nachtOhne, _nachtMit, _alterErholung, _alterKraft, _alterAusdauer, _alterWand, _alterTritt;
    private readonly double _dauerJahre, _dauerJahreBis;
    // Auszehrung
    private readonly double[] _zehrAb, _zehr, _festAb, _fest;
    private readonly double _zehrFlasche, _zehrNie, _festHoehle, _basisBis;
    /// <summary>So oft wacht man nachts rechtzeitig auf, wenn man normal schläft.</summary>
    internal double RechtzeitigWach { get; }
    private readonly Tabelle _zehrKoennen;
    private readonly double[] _zurueckAb, _zurueck;
    // Klettern
    private readonly Tabelle _energieAbzug;
    private readonly Tabelle[] _hoehenAbzug;
    private readonly double[] _hoehenAbzugM;
    private readonly double _abzugAb, _abzugFlasche, _nichtAngepasst, _angepasstBis;
    /// <summary>Höher passt sich niemand an.</summary>
    public double AngepasstBis => _angepasstBis;
    private readonly double _zoegertUnter, _zoegertZeit, _schlechterUnter, _schlechter;

    public Koerperregeln(Datenbestand daten, Eigenschaften eigenschaften) : this(name => daten[name], code => eigenschaften.Finde(code)!.Nr) { }

    public Koerperregeln(Func<string, JsonElement> daten, Func<string, byte> eigenschaft)
    {
        _eigenschaft = eigenschaft;
        var d = daten("koerper");
        var e = d.GetProperty("energie");
        double Z(JsonElement o, string n) => o.GetProperty(n).GetDouble();
        _boden = Enum.GetNames<Bewegung.Untergrund>().Select(n => Z(e.GetProperty("boden_je_stunde"), n)).ToArray();
        var sp = e.GetProperty("spuren_je_stunde");
        _spuren = new[] { "knoecheltief", "knietief", "huefttief", "brusttief" }.Select(n => Jahreswerte.Zahlen(sp.GetProperty(n))).ToArray();
        _fertigeSpur = Jahreswerte.Zahlen(e.GetProperty("fertige_spur_je_stunde"));
        _klettern = Z(e, "klettern_je_stunde"); _gesichert = Z(e, "gesichert_je_stunde"); _hakenMal = Z(e, "mit_haken_mal"); _abseilen = Z(e, "abseilen_je_stunde");
        _gehenObenAb = Z(e.GetProperty("gehen_oben"), "ab_m"); _gehenObenMal = Z(e.GetProperty("gehen_oben"), "mal");
        _ausdauer = new Tabelle(e.GetProperty("ausdauer_klettern_je_stunde")); _hoeheOhne = new Tabelle(e.GetProperty("hoehe_ohne_flasche")); _hoeheMit = new Tabelle(e.GetProperty("hoehe_mit_flasche"));
        _mehrverbrauch = new Tabelle(e.GetProperty("mehrverbrauch_nach_koennen")); _zusatz = new Tabelle(e.GetProperty("zusatz_je_stunde")); _last = new Tabelle(e.GetProperty("last"));
        _schnell = new Tabelle(e.GetProperty("schnell_mal")); _schnellZeit = new Tabelle(e.GetProperty("schnell_anteil_der_zeit")); { var sh = e.GetProperty("schnell_hoehe"); _schnellVoll = Z(sh, "voll_bis_m"); _schnellObenAb = Z(sh, "oben_ab_m"); _schnellObenAnteil = Z(sh, "oben_anteil"); }
        _zusatzSitzen = Z(e, "zusatz_im_sitzen_mal"); _vorsichtigEnergie = Z(e.GetProperty("vorsichtig"), "energie"); _vorsichtigZeit = Z(e.GetProperty("vorsichtig"), "zeit");
        _fehlversuch = Z(e, "fehlversuch"); _zieht = Z(e, "ziehen"); _gezogen = Z(e, "wird_gezogen"); _erschoepftUnter = Z(e, "voellig_erschoepft_unter");
        var mix = d.GetProperty("tempo_mischung");
        _mixWeg = Punkte(mix.GetProperty("weg")); _mixSchnee = Punkte(mix.GetProperty("schnee")); _mixFels = Punkte(mix.GetProperty("fels"));

        var r = d.GetProperty("erholung");
        _pause = Jahreswerte.Zahlen(r.GetProperty("pause")); _nachtStunden = Z(r, "nacht_stunden"); _ohneEssen = Z(r, "ohne_essen_mal");
        var pl = r.GetProperty("platz");
        _platz = Enum.GetNames<Platzart>().Select(n => Z(pl, n == nameof(Platzart.Basislager) ? nameof(Platzart.Zelt) : n)).ToArray();
        _nachtOhne = new Tabelle(r.GetProperty("nacht_ohne_flasche")); _nachtMit = new Tabelle(r.GetProperty("nacht_mit_flasche")); _alterErholung = new Tabelle(r.GetProperty("alter"));
        _schlafsack = new[] { 1, Z(r, "schlafsack_angeschlagen_mal"), Z(r, "ohne_schlafsack_mal") };
        double erholung = Z(r, "schnell_langsam"), schlaf = Z(r, "schlaf_gestoert");
        _alterKraft = new Tabelle(d.GetProperty("alter_hoechstens").GetProperty("Kraft")); _alterAusdauer = new Tabelle(d.GetProperty("alter_hoechstens").GetProperty("Ausdauer"));
        _alterWand = new Tabelle(d.GetProperty("alter_hoechstens").GetProperty("SteileWand")); _alterTritt = new Tabelle(d.GetProperty("alter_hoechstens").GetProperty("Frontzacken"));
        _dauerJahre = Z(d.GetProperty("alter_hoechstens"), "je_dauerschaden_jahre"); _dauerJahreBis = Z(d.GetProperty("alter_hoechstens"), "dauerschaden_hoechstens_jahre");
        double merktLeicht = Z(r.GetProperty("merkt_gefahr_mal"), "leicht"), merktTief = Z(r.GetProperty("merkt_gefahr_mal"), "tief"); RechtzeitigWach = Z(r.GetProperty("merkt_gefahr_mal"), "rechtzeitig_wach");

        var a = d.GetProperty("auszehrung");
        (_zehrAb, _zehr) = Reihe(a.GetProperty("je_woche_ab_m")); (_festAb, _fest) = Reihe(a.GetProperty("festsitzen_je_tag_ab_m")); (_zurueckAb, _zurueck) = Reihe(a.GetProperty("zurueck_je_woche"));
        _zehrKoennen = new Tabelle(a.GetProperty("nach_koennen")); _zehrFlasche = Z(a, "mit_flasche_mal"); _basisBis = Z(a, "basislager_bis_m"); _zehrNie = Z(a, "nie_unter"); _festHoehle = Z(a, "festsitzen_schneehoehle_ohne_schlafsack_mal");
        double appetit = Z(a, "appetit");

        _energieAbzug = new Tabelle(d.GetProperty("energie_abzug_klettern"));
        var h = d.GetProperty("hoehe").GetProperty("abzug_klettern");
        _abzugAb = Z(h, "ab_m"); _hoehenAbzugM = Jahreswerte.Zahlen(h.GetProperty("bei_m")); _abzugFlasche = Z(h, "mit_flasche_mal"); _nichtAngepasst = Z(h, "je_1000_m_nicht_angepasst"); _angepasstBis = Z(h, "angepasst_hoechstens_m");
        var (kx, ky) = (h.GetProperty("je_koennen").EnumerateObject().Select(p => double.Parse(p.Name, CultureInfo.InvariantCulture)).ToArray(), h.GetProperty("je_koennen").EnumerateObject().Select(p => Jahreswerte.Zahlen(p.Value)).ToArray());
        _hoehenAbzug = Enumerable.Range(0, _hoehenAbzugM.Length).Select(i => new Tabelle(kx, ky.Select(y => y[i]).ToArray())).ToArray();
        var v = d.GetProperty("verfassung");
        _zoegertUnter = Z(v, "zoegert_unter"); _zoegertZeit = Z(v, "zoegert_zeit"); _schlechterUnter = Z(v, "klettert_schlechter_unter"); _schlechter = Z(v, "klettert_schlechter");

        LiesKaelte(d.GetProperty("kaelte"));
        LiesNaesse(d.GetProperty("naesse"));
        LiesHoehe(d.GetProperty("hoehe"));
        LiesKrankheiten(d, daten("schlaganfall"));
        LiesZustaende(d);
        LiesVerletzungen(d, daten("versorgen_am_berg"), daten("wenn_es_schiefgeht"));

        double reserven = Z(d, "reserven"), frostGut = Z(d.GetProperty("kaelte").GetProperty("frost_mal"), "resistent"), frostSchlecht = Z(d.GetProperty("kaelte").GetProperty("frost_mal"), "empfindlich"),
            kuehlGut = Z(d.GetProperty("kaelte").GetProperty("kuehlt_mal"), "resistent"), kuehlSchlecht = Z(d.GetProperty("kaelte").GetProperty("kuehlt_mal"), "empfindlich"),
            heissGut = Z(d.GetProperty("hitze"), "resistent"), heissSchlecht = Z(d.GetProperty("hitze"), "empfindlich"),
            robust = Z(d.GetProperty("heilen"), "robust"), anfaellig = Z(d.GetProperty("heilen"), "anfaellig"),
            magenGut = Z(d.GetProperty("krankheiten").GetProperty("durchfall"), "starker_magen"), magenSchlecht = Z(d.GetProperty("krankheiten").GetProperty("durchfall"), "schwacher_magen");
        byte kalt = eigenschaft("COLD_RESISTANT"), kaltS = eigenschaft("COLD_SENSITIVE"), heiss = eigenschaft("HEAT_TOLERANT"), heissS = eigenschaft("HEAT_SENSITIVE"), tief = eigenschaft("DEEP_RESERVES"), flach = eigenschaft("SHALLOW_RESERVES"),
            schnell = eigenschaft("FAST_RECOVERY"), langsam = eigenschaft("SLOW_RECOVERY"), rob = eigenschaft("INJURY_RESISTANT"), anf = eigenschaft("FRAGILE"), mag = eigenschaft("STRONG_STOMACH"), magS = eigenschaft("WEAK_STOMACH"),
            isst = eigenschaft("ALTITUDE_APPETITE"), isstNicht = eigenschaft("LOW_APPETITE_AT_ALTITUDE"), leicht = eigenschaft("LIGHT_SLEEPER"), fest = eigenschaft("HEAVY_SLEEPER");
        _merkmale = w =>
        {
            double Mal(byte gut, byte schlecht, double g, double s) => w.Eigenschaften.Contains(gut) ? g : w.Eigenschaften.Contains(schlecht) ? s : 1;
            double rueck = Mal(rob, anf, robust, anfaellig);
            return new Koerpermerkmale(Mal(kalt, kaltS, frostGut, frostSchlecht), Mal(kalt, kaltS, kuehlGut, kuehlSchlecht), Mal(heiss, heissS, heissGut, heissSchlecht), Mal(tief, flach, 1 - reserven, 1 + reserven),
                Mal(schnell, langsam, 1 + erholung, 1 - erholung), rueck, rueck, Mal(mag, magS, magenGut, magenSchlecht), Mal(isst, isstNicht, 1 - appetit, 1 + appetit), Mal(fest, leicht, 1 - schlaf, 1 + schlaf), Mal(leicht, fest, merktLeicht, merktTief));
        };
    }

    private readonly Func<Kletterer, Koerpermerkmale> _merkmale;
    internal Koerpermerkmale MerkmaleVon(Kletterer k) => _merkmale(k);

    /// <summary>Punkte je Fähigkeit aus einem Objekt wie {"Fels": 1, "Kraft": 0.5}.</summary>
    private static double[] Punkte(JsonElement o)
    {
        var p = new double[F];
        if (o.ValueKind == JsonValueKind.Object) foreach (var x in o.EnumerateObject()) p[(int)Enum.Parse<Faehigkeit>(x.Name)] = x.Value.GetDouble();
        return p;
    }

    /// <summary>Stufen ab einer Höhe, von unten nach oben.</summary>
    private static (double[] Ab, double[] Wert) Reihe(JsonElement o)
    {
        var p = o.EnumerateObject().Where(x => x.Name != "_").Select(x => (Ab: double.Parse(x.Name, CultureInfo.InvariantCulture), Wert: x.Value.GetDouble())).OrderBy(x => x.Ab).ToArray();
        return (p.Select(x => x.Ab).ToArray(), p.Select(x => x.Wert).ToArray());
    }

    private static double Ab(double[] ab, double[] wert, double x, double sonst = 0)
    {
        for (int i = ab.Length - 1; i >= 0; i--) if (x >= ab[i]) return wert[i];
        return sonst;
    }

    private static double Misch(Koerper k, double[] mix)
    {
        double s = 0;
        for (int i = 0; i < F; i++) if (mix[i] > 0) s += mix[i] * k.Koennen((Faehigkeit)i);
        return s;
    }

    /// <summary>Das Glück der Tour bei Höhe und Kälte, einmal je Tour und Person (P63, P64).</summary>
    /// <param name="ausgangspunktM">Höhe von Basislager, Hütte oder Zeltplatz, an dem die Tour beginnt (P323).</param>
    public void BeginneTour(Koerper k, Zufall r, DateOnly? tag = null, double? ausgangspunktM = null)
    {
        if (tag is { } t) Altert(k, t);
        k.HoehenGlueck = ZieheHoehenGlueck(k.Wer[Faehigkeit.Hoehe], r);
        k.FrostGlueck = r.Uniform(_frostGlueckVon, _frostGlueckBis);
        k.Naesse = 0; k.Durchnaesst = false; k.HandschuhWeg = k.BrilleWeg = false;      // für jede Tour packt man neu
        if (ausgangspunktM is { } m) k.Anpassung = NachAnmarsch(k, m);
    }

    // ---- Energie ------------------------------------------------------------------------------------------------------------------------

    /// <summary>Wievielmal so viel Energie eine Stunde in dieser Höhe kostet, wenn man angepasst ist.</summary>
    public double HoehenVerbrauch(Koerper k, double hoehe, bool flasche)
    {
        double f = (flasche ? _hoeheMit : _hoeheOhne)[hoehe];
        return 1 + (f - 1) * _mehrverbrauch[k.Koennen(Faehigkeit.Hoehe)];
    }

    /// <summary>Was dieses Stück an Energie kostet, ohne etwas zu verändern. Damit schätzt man auch, ob die Kraft noch reicht.</summary>
    public double Kosten(Koerper k, Bewegung.Stueck s) => Kosten(k, s, k.Flasche);

    public double Kosten(Koerper k, Bewegung.Stueck s, bool flasche)
    {
        double hoehe = (s.HoeheVon + s.HoeheBis) / 2, zusatz = _zusatz[hoehe];
        if (s.Art is Bewegung.Stueckart.Warten or Bewegung.Stueckart.Sichern) return zusatz * _zusatzSitzen * s.Stunden + (s.Fehlversuche + s.Ausgerutscht) * _fehlversuch;
        bool gehen = s.Art is Bewegung.Stueckart.Gehen or Bewegung.Stueckart.Spuren && !s.AmFixseil;
        double je = JeStunde(s, hoehe > _gehenObenAb);
        if (gehen && !s.AmFixseil && hoehe > _gehenObenAb) je *= _gehenObenMal;
        je *= _ausdauer[k.Koennen(Faehigkeit.Ausdauer)] / _klettern * HoehenVerbrauch(k, hoehe, flasche) * _last[s.LastAnteil];
        if (s.Gangart == Bewegung.Gangart.Schnell)
        {
            // Dieselbe Strecke kostet mehr, dauert aber kürzer. Also erst zurück auf die normale Zeit. In dünner Luft bleibt von beidem weniger (EICHEN-E)
            double duenn = Bewegung.Bewegungsregeln.SchnellAnteil(hoehe, _schnellVoll, _schnellObenAb, _schnellObenAnteil), zeit = _schnellZeit[Misch(k, !gehen ? _mixFels : s.Schnee > 0 || s.Boden is Bewegung.Untergrund.Bruchharsch or Bewegung.Untergrund.Blankeis ? _mixSchnee : _mixWeg)];
            je *= (1 + (_schnell[k.Koennen(Faehigkeit.Ausdauer)] - 1) * duenn) / (1 - (1 - zeit) * duenn);
        }
        else if (s.Gangart == Bewegung.Gangart.Vorsichtig) je *= _vorsichtigEnergie / _vorsichtigZeit;
        return (je + zusatz) * s.Stunden + (s.Fehlversuche + s.Ausgerutscht) * _fehlversuch + s.Ziehen switch { Bewegung.Ziehen.Zieht => _zieht, Bewegung.Ziehen.WirdGezogen => _gezogen, _ => 0 };
    }

    private double JeStunde(Bewegung.Stueck s, bool oben)
    {
        double Teils(double klettern) => klettern + (Math.Min(klettern, _boden[0] * (oben ? _gehenObenMal : 1)) - klettern) * s.GehAnteil;
        if (s.AmFixseil) return Teils(_klettern);
        switch (s.Art)
        {
            case Bewegung.Stueckart.Klettern: return s.MitHaken ? _klettern * _hakenMal : Teils(s.Gesichert ? _gesichert : _klettern);
            case Bewegung.Stueckart.Abseilen: return _abseilen;
        }
        int tief = (int)s.Schnee;       // 0 keiner, 1 knöcheltief und so weiter
        if (tief == 0) return _boden[(int)s.Boden];
        return s.FertigeSpur ? _fertigeSpur[tief - 1] : _spuren[tief - 1][Math.Clamp(s.PlatzInReihe, 1, 4) - 1];
    }

    private void Nimm(Koerper k, double kosten, List<Koerpermeldung>? m)
    {
        double vorher = k.Energie;
        k.Energie = Math.Clamp(k.Energie - kosten, 0, k.Obergrenze);
        if (vorher >= _erschoepftUnter && k.Energie < _erschoepftUnter) { k.WarErschoepft = true; m?.Add(new(k.Wer.Nummer, Koerperereignis.Erschoepft)); }
        if (vorher > 0 && k.Energie <= 0) m?.Add(new(k.Wer.Nummer, Koerperereignis.Zusammengebrochen));
    }

    /// <summary>
    /// Ein Stück unterwegs: Energie, Kälte, Hitze, Flasche und was ihm dabei zugestoßen ist. Wer im Stück stirbt, ist danach tot.
    /// </summary>
    public void Bewege(Koerper k, Bewegung.Stueck s, in Umgebung u, Zufall r, List<Koerpermeldung>? m = null, bool helm = false, bool helmAngeschlagen = false)
    {
        if (k.Tot) return;
        if (s.Art == Bewegung.Stueckart.Warten && s.Unfaelle.Count == 0) { Raste(k, s.Stunden, new Rastplatz(Platzart.OhneSchutz), u, r, m); return; }
        bool mit = k.Flasche;
        double reicht = mit ? Atme(k, s.Stunden, false, m) : 0, anteil = s.Stunden > 0 ? reicht / s.Stunden : mit ? 1 : 0;
        double kosten = anteil >= 1 ? Kosten(k, s, true) : anteil <= 0 ? Kosten(k, s, false) : anteil * Kosten(k, s, true) + (1 - anteil) * Kosten(k, s, false);
        Nimm(k, kosten, m);
        double steht = s.Art == Bewegung.Stueckart.Sichern ? s.Stunden : Math.Min(s.StehtStunden, s.Stunden);
        Friere(k, s.Stunden - steht, Kaelteort.Unterwegs, u, anteil, m);
        Friere(k, steht, Kaelteort.ImFreien, u, anteil, m);
        k.RastStunden = 0;
        k.HoechsterHeute = Math.Max(k.HoechsterHeute, Math.Max(s.HoeheVon, s.HoeheBis));
        if (s.Art == Bewegung.Stueckart.Klettern) k.KletterStunden += s.Stunden;
        ZaehleOben(k, s.Stunden, s.HoeheBis);
        Schwitze(k, s.Stunden, u);
        PruefeRettung(k, s.HoeheBis, m);
        foreach (var x in s.Unfaelle) { if (k.Tot) break; Verunglueckt(k, x, r, m, helm, helmAngeschlagen); }
        HaeltDurch(k, s.Stunden, s.HoeheBis, Kaelteort.Unterwegs, false, m);
    }

    /// <summary>Stunden über 8.000 m, dort kommt ein Herzinfarkt öfter. Auch wer oben rastet, schläft oder festsitzt, ist oben.</summary>
    private static void ZaehleOben(Koerper k, double stunden, double hoehe) { if (hoehe > 8000) k.Ueber8000 += stunden; }

    /// <summary>
    /// Arbeit im Lager wie Zelt aufstellen, Schneehöhle graben oder freilegen. Annahme: Eine Stunde kostet so viel wie eine Stunde auf gutem Weg, und man bewegt sich dabei.
    /// </summary>
    public void Arbeite(Koerper k, double stunden, in Umgebung u, Zufall r, List<Koerpermeldung>? m = null) =>
        Bewege(k, new Bewegung.Stueck { Kletterer = k.Wer.Nummer, Tag = u.Tag, Uhr = 0, Stunden = stunden, FeldVon = -1, FeldBis = -1, HoeheVon = u.Hoehe, HoeheBis = u.Hoehe, Art = Bewegung.Stueckart.Gehen }, u, r, m);

    /// <summary>Atmet aus der Flasche und gibt, wie viele Stunden es gereicht hat. Ist alles leer, geht es ohne weiter.</summary>
    private static double Atme(Koerper k, double stunden, bool imSchlaf, List<Koerpermeldung>? m)
    {
        double reicht = k.Sauerstoff.Atme(stunden, imSchlaf);
        k.OedemAufgehalten += reicht;
        if (k.Sauerstoff.Summe <= 1e-9 && reicht < stunden) { k.Flasche = false; m?.Add(new(k.Wer.Nummer, Koerperereignis.FlascheLeer)); }
        return reicht;
    }

    // ---- Rast und Schlaf ----------------------------------------------------------------------------------------------------------------

    /// <summary>Was die Höhe von einer Rast oder Nacht übrig lässt, 1 bis 6.000 m, darüber fast nichts.</summary>
    public double ErholungInDerHoehe(double hoehe, bool flasche) => flasche ? _nachtMit[hoehe] / _nachtMit[0] : _nachtOhne[hoehe] / _nachtOhne[0];

    private double ErholungVon(Koerper k, DateOnly tag)
    {
        double f = _alterErholung[k.Wer.Alter(tag) + DauerJahre(k)] * k.Merkmale.Erholung;
        if (Hat(k, Zustandsart.Durchfall)) f *= _durchfallErholung;
        return k.OhneEssen ? f * _ohneEssen : f;
    }

    /// <summary>Was so viele Stunden Pause bringen. Die erste Stunde 8, die zweite und dritte je 4, danach je 2.</summary>
    public double PauseBringt(Koerper k, double stunden, in Umgebung u, bool flasche, double? schonGerastet = null)
    {
        double von = schonGerastet ?? k.RastStunden, bis = von + stunden, s = 0;
        for (int i = 0; von < bis - 1e-12; i++)
        {
            double ende = i < _pause.Length - 1 ? i + 1 : double.PositiveInfinity;
            if (von >= ende) continue;
            double t = Math.Min(bis, ende) - von;
            s += t * _pause[i]; von += t;
        }
        return s * ErholungInDerHoehe(u.Hoehe, flasche) * ErholungVon(k, u.Tag);
    }

    /// <summary>Eine Pause. Die Stunden zählen weiter, bis er wieder geht oder schläft.</summary>
    public void Raste(Koerper k, double stunden, in Rastplatz platz, in Umgebung u, Zufall r, List<Koerpermeldung>? m = null)
    {
        if (k.Tot || stunden <= 0) return;
        ZaehleOben(k, stunden, u.Hoehe);
        bool mit = k.Flasche;
        // Nur solange die Flasche reicht, hilft sie
        double reicht = mit ? Atme(k, stunden, true, m) : 0, plus = 0;
        if (reicht > 0) { plus += PauseBringt(k, reicht, u, true); k.RastStunden += reicht; }
        if (reicht < stunden) { plus += PauseBringt(k, stunden - reicht, u, false); k.RastStunden += stunden - reicht; }
        if (platz.Kaelte is Kaelteort.ImFreien or Kaelteort.Biwaksack) plus -= _zusatz[u.Hoehe] * _zusatzSitzen * stunden;
        Nimm(k, -plus, m);
        Friere(k, stunden, platz.Kaelte, u, reicht / stunden, m, platz);
        PruefeRettung(k, u.Hoehe, m);
        HaeltDurch(k, stunden, u.Hoehe, platz.Kaelte, true, m);
    }

    /// <summary>Was so viele Stunden Schlaf an diesem Platz bringen. Acht Stunden sind eine ganze Nacht, mehr bringt nichts dazu.</summary>
    public double NachtBringt(Koerper k, double stunden, in Rastplatz platz, in Umgebung u, bool flasche)
    {
        double voll = Math.Max(0, _platz[(int)platz.Art] - platz.Weniger), v = voll * ErholungInDerHoehe(u.Hoehe, flasche);
        double wieZelt = _platz[(int)Platzart.Zelt];
        if (v < wieZelt) v = Math.Max(0, wieZelt - (wieZelt - v) * k.Merkmale.Schlaf);
        if (platz.Art is not (Platzart.Huette or Platzart.Basislager)) v *= _schlafsack[(int)platz.Schlafsack];
        if (Hat(k, Zustandsart.Hoehenhusten)) v *= _hustenNacht;
        return v * Math.Min(1, stunden / _nachtStunden) * ErholungVon(k, u.Tag);
    }

    /// <summary>Eine Nacht. Die Tabletten lassen danach nach. Danach kommt <see cref="Tagesende"/>.</summary>
    public void Schlafe(Koerper k, double stunden, in Rastplatz platz, in Umgebung u, Zufall r, List<Koerpermeldung>? m = null)
    {
        if (k.Tot || stunden <= 0) return;
        ZaehleOben(k, stunden, u.Hoehe);
        bool mit = k.Flasche;
        double reicht = mit ? Atme(k, stunden, true, m) : 0, anteil = reicht / stunden;
        Nimm(k, -(anteil <= 0 ? 0 : anteil * NachtBringt(k, stunden, platz, u, true)) - (anteil >= 1 ? 0 : (1 - anteil) * NachtBringt(k, stunden, platz, u, false)), m);
        k.SchliefMitFlasche = anteil;
        k.RastStunden = 0;
        k.Aufputschmittel = 0;
        k.Schmerztabletten = 0;
        Friere(k, stunden, platz.Kaelte, u, anteil, m, platz);
        PruefeRettung(k, u.Hoehe, m);
        HaeltDurch(k, stunden, u.Hoehe, platz.Kaelte, true, m);
    }

    /// <summary>In der Nacht gibt das Zelt nach, und er schläft weiter: Den Rest liegt er in den Resten, die für die Energie wie eine Windmauer und gegen die Kälte wie ein Biwaksack zählen (P118). Gerechnet nach <see cref="Schlafe"/>, das die Nacht im Zelt schon gutgeschrieben hat.</summary>
    public void LiegtInDenResten(Koerper k, double stunden, in Rastplatz zelt, in Umgebung u, List<Koerpermeldung>? m = null)
    {
        if (k.Tot || stunden <= 0) return; var reste = new Rastplatz(Platzart.Windmauer, true, zelt.Schlafsack);
        Nimm(k, Math.Max(0, NachtBringt(k, _nachtStunden, zelt, u, false) - NachtBringt(k, _nachtStunden, reste, u, false)) * Math.Min(1, stunden / _nachtStunden), m); Friere(k, stunden, reste.Kaelte, u, false, m, reste); HaeltDurch(k, stunden, u.Hoehe, reste.Kaelte, true, m);
    }

    /// <summary>Ab dieser Höhe zehrt es, oben festzusitzen (P61).</summary>
    public double FestsitzenAb => _festAb[0];
    /// <summary>Was ein ganzer Tag samt Nacht hier oben an Energie kostet (P61). Unter 7.000 m nichts.</summary>
    public double FestsitzenKostet(Koerper k, in Rastplatz platz, double hoehe, bool flasche)
    {
        double e = Ab(_festAb, _fest, hoehe) * _zehrKoennen[k.Wer[Faehigkeit.Hoehe]];
        if (platz.Schlafsack == Schlafsack.Keiner) e *= _festHoehle;
        return flasche ? e * _zehrFlasche : e;
    }

    /// <summary>
    /// Ein ganzer Tag im Zelt samt Nacht, etwa im Sturm. Ab 7.000 m zehrt er (P61), darunter ist es Rast mit einer Nacht. Danach kommt <see cref="Tagesende"/>.
    /// </summary>
    /// <param name="stunden">Ab 7.000 m auch ein Stück eines solchen Tags, anteilig.</param>
    public void SitzeFest(Koerper k, in Rastplatz platz, in Umgebung u, Zufall r, List<Koerpermeldung>? m = null, double stunden = 24)
    {
        if (k.Tot || stunden <= 0) return;
        if (u.Hoehe < _festAb[0]) { Raste(k, 24 - _nachtStunden, platz, u, r, m); Schlafe(k, _nachtStunden, platz, u, r, m); return; }
        ZaehleOben(k, stunden, u.Hoehe);
        bool mit = k.Flasche;
        double reicht = mit ? Atme(k, stunden, true, m) / stunden : 0;
        Nimm(k, (reicht * FestsitzenKostet(k, platz, u.Hoehe, true) + (1 - reicht) * FestsitzenKostet(k, platz, u.Hoehe, false)) * stunden / 24, m);
        k.SchliefMitFlasche = reicht;
        k.RastStunden = 0; k.Aufputschmittel = 0; k.Schmerztabletten = 0;
        Friere(k, stunden, platz.Kaelte, u, reicht, m, platz);
        HaeltDurch(k, stunden, u.Hoehe, platz.Kaelte, true, m);
    }

    // ---- Der Tag ------------------------------------------------------------------------------------------------------------------------

    /// <summary>
    /// Einmal am Tag, nach der Nacht: Anpassung, Höhenkrankheit, Auszehrung, Hunger, Durst, Krankheiten und Heilung.
    /// </summary>
    public void Tagesende(Koerper k, in Tageslage t, Zufall r, List<Koerpermeldung>? m = null)
    {
        if (k.Tot) return;
        Altert(k, t.Tag);
        double hoch = Math.Max(t.Schlafhoehe, t.HoechsterPunkt ?? k.HoechsterHeute);
        PasseAn(k, t.Schlafhoehe, hoch, k.SchliefMitFlasche, m);
        Oedem(k, t, r, m);
        if (!k.Tot) Zehre(k, t.Wo == Aufenthalt.Basislager && t.Schlafhoehe <= _basisBis ? Math.Min(t.Schlafhoehe, 5000) : t.Schlafhoehe, k.SchliefMitFlasche);          // im Basislager kommt es zurück, auch wenn es wie am Cho Oyu etwas über 5.500 m liegt (P60, EICHEN-C)
        if (!k.Tot) IssUndTrink(k, t, m);
        if (!k.Tot) HitzeAmTag(k, m);
        if (!k.Tot) Krankheiten(k, t, hoch, r, m);
        if (!k.Tot) Heile(k, t, r, m);
        if (!k.Tot && k.FrostUnbemerkt && r.Random() < k.Koennen(Faehigkeit.Ueberleben) * _merktJePunkt) Nachsehen(k, m);
        k.SchliefMitFlasche = 0; k.HoechsterHeute = 0; k.OedemAufgehalten = Math.Max(0, k.OedemAufgehalten - 24); k.BlendStunden = 0; k.KletterStunden = 0; k.Ueber8000 = 0; k.WarErschoepft = false;
    }

    /// <summary>So viele Jahre älter machen Dauerschäden den Körper, je 0,3 und höchstens 3 (§ 10.6).</summary>
    private double DauerJahre(Koerper k) => Math.Min(_dauerJahreBis, _dauerJahre * k._dauer.Count);

    /// <summary>
    /// Was der Körper in diesem Alter höchstens noch kann (§ 10.6). Bei Fels und Eis gilt es nur in langen steilen Wänden und auf kleinen Tritten.
    /// Null, wenn das Alter hier nichts senkt.
    /// </summary>
    public double? Altersgrenze(Faehigkeit f, int alter) => alter > AltAb && f switch { Faehigkeit.Kraft => _alterKraft, Faehigkeit.Ausdauer => _alterAusdauer, Faehigkeit.Fels => _alterWand, Faehigkeit.Eis => _alterTritt, _ => null } is { } t ? t[alter] : null;

    /// <summary>Kraft oder Ausdauer mit dem, was das Alter davon übrig lässt.</summary>
    public double MitAlter(Kletterer k, Faehigkeit f, DateOnly tag) => f is Faehigkeit.Kraft or Faehigkeit.Ausdauer && Altersgrenze(f, k.Alter(tag)) is { } h ? Math.Min(k[f], h) : k[f];

    /// <summary>Merkt sich das Alter, wenn es zählt. Geschieht von selbst an jedem Tagesende und zu Beginn einer Tour.</summary>
    private static void Altert(Koerper k, DateOnly tag) => k.Alt = k.Wer.Alter(tag) is var a and > AltAb ? a : 0;
    private const int AltAb = 32;       // mit 35 geht es los, Dauerschäden machen bis zu 3 Jahre älter

    /// <summary>Nur Anpassung, Höhenkrankheit und Auszehrung eines Tages, ohne Würfel. Damit plant man die Tage zum Anpassen (P172, P173).</summary>
    public void TagNurHoehe(Koerper k, double schlaf, double hoch, bool flasche)
    {
        PasseAn(k, schlaf, hoch, flasche ? 1 : 0, null);
        Zehre(k, schlaf, flasche ? 1 : 0);
    }

    /// <summary>Die Obergrenze der Energie sinkt über 5.500 m und kommt unten zurück (P60). Es zählt, wo man schläft.</summary>
    private void Zehre(Koerper k, double schlaf, double anteilFlasche)
    {
        double z = Ab(_zehrAb, _zehr, schlaf) * _zehrKoennen[k.Wer[Faehigkeit.Hoehe]] / 7;
        if (z > 0) k.Obergrenze = Math.Max(_zehrNie, Math.Min(100, k.Obergrenze - z * k.Merkmale.Auszehrung * (1 + anteilFlasche * (_zehrFlasche - 1))));
        else k.Obergrenze = Math.Min(100, k.Obergrenze + Ab(_zurueckAb, _zurueck, schlaf) / 7);
        k.Energie = Math.Min(k.Energie, k.Obergrenze);
    }

    private static void Stirbt(Koerper k, Todesursache woran, List<Koerpermeldung>? m)
    {
        if (k.Tot) return;
        k.Ursache = woran;
        m?.Add(new(k.Wer.Nummer, Koerperereignis.Tot));
    }

    internal static bool Hat(Koerper k, Zustandsart art)
    {
        foreach (var l in k._leiden) if (l.Art == art) return true;
        return false;
    }

    internal static Leiden? Finde(Koerper k, Zustandsart art)
    {
        foreach (var l in k._leiden) if (l.Art == art) return l;
        return null;
    }
}
