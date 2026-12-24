using System.Text.Json;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern;

// Hunger, Durst und Krankheiten (P65, P192, P210)
public sealed partial class Koerperregeln
{
    private double[] _hungerAb = null!, _hungerPunkteAb = null!, _durstAb = null!;
    private double[][] _hungerPunkte = null!;
    private double _hungerTod, _satt, _essenBis, _essenJe, _durstTod, _durstHeiss, _durstMal, _trinkt;
    private double _durchfallAnmarsch, _durchfallLager, _durchfallErholung, _hustenAb, _hustenNacht, _hustenRippe, _hustenWegM, _hustenWegTage, _lungeChance, _lungeAusdauer, _lungeOben, _lungeTodAb, _lungeTod, _wundeWoche;
    private int _hustenWoche;
    private double[] _durchfallTage = null!, _lungeTage = null!;
    private Tabelle _husten = null!, _infarkt = null!;
    private double _infarktKlettern, _infarkt8000, _schlagMal, _schlagAb, _schlagChance, _schlagVerdoppelt;
    private double[] _aufputsch = null!, _schmerz = null!;
    private Stufe[] _giftStufe = null!;

    /// <summary>So viele Tagesrationen dürfen jemandem fehlen, bis der Hunger schwer wird.</summary>
    public double HungerSchwerAb => _hungerAb[(int)Stufe.Schwer - 1];

    private void LiesKrankheiten(JsonElement d, JsonElement schlag)
    {
        static double Z(JsonElement o, string n) => o.GetProperty(n).GetDouble();
        var h = d.GetProperty("hunger");
        _hungerAb = Jahreswerte.Zahlen(h.GetProperty("stufen_ab")); _hungerTod = Z(h, "tod_ab"); _satt = Z(h, "satt_macht_gut_je_tag");
        var hk = h.GetProperty("kostet_ab").EnumerateObject().Select(p => (double.Parse(p.Name, System.Globalization.CultureInfo.InvariantCulture), Punkte(p.Value))).OrderBy(p => p.Item1).ToArray();
        _hungerPunkteAb = hk.Select(p => p.Item1).ToArray(); _hungerPunkte = hk.Select(p => p.Item2).ToArray();
        _essenBis = Z(h.GetProperty("essen_finden"), "bis_m"); _essenJe = Z(h.GetProperty("essen_finden"), "je_punkt_ueberleben_ueber_2");
        var t = d.GetProperty("durst");
        _durstAb = Jahreswerte.Zahlen(t.GetProperty("stufen_ab_tagen")); _durstTod = Z(t, "tod_ab_tagen"); _durstHeiss = Z(t, "heiss_ab_grad"); _durstMal = Z(t, "heiss_mal"); _trinkt = Z(t, "trinken_macht_gut_je_tag");
        var hi = d.GetProperty("hitze");
        _heiss = Z(hi, "ab_grad"); _sehrHeiss = Z(hi, "stark_ab_grad"); _heissStunden = Z(hi, "ganzer_tag_stunden"); _hitzeTage = hi.GetProperty("leicht_nach_tagen").GetInt32(); _hitzschlagTage = hi.GetProperty("hitzschlag_nach_tagen").GetInt32();
        var b = d.GetProperty("schneeblind");
        _blendLeicht = Z(b, "leicht_nach_stunden"); _blendSchwer = Z(b, "schwer_nach_stunden"); _blindTage = Jahreswerte.Zahlen(b.GetProperty("tage"));
        var k = d.GetProperty("krankheiten");
        var x = k.GetProperty("durchfall");
        _durchfallAnmarsch = Z(x, "anmarsch_je_woche"); _durchfallLager = Z(x, "basislager_je_woche"); _durchfallTage = Jahreswerte.Zahlen(x.GetProperty("tage")); _durchfallErholung = Z(x, "erholung_mal");
        x = k.GetProperty("husten");
        _hustenAb = Z(x, "ueber_m"); _hustenWoche = x.GetProperty("ab_woche").GetInt32(); _husten = new Tabelle(x.GetProperty("je_woche")); _hustenNacht = Z(x, "nacht_mal"); _hustenRippe = Z(x, "rippe_je_woche"); _hustenWegM = Z(x, "weg_unter_m"); _hustenWegTage = Z(x, "weg_nach_tagen");
        x = k.GetProperty("lungenentzuendung");
        _lungeChance = Z(x, "chance"); _lungeAusdauer = Z(x, "ausdauer"); _lungeTage = Jahreswerte.Zahlen(x.GetProperty("tage")); _lungeOben = Z(x, "oben_ab_m"); _lungeTodAb = Z(x, "tod_ab_tag"); _lungeTod = Z(x, "tod_je_tag");
        _wundeWoche = Z(k.GetProperty("wunde_entzuendet_sich"), "schlimmer_nach_tagen");
        x = k.GetProperty("herzinfarkt");
        _infarkt = new Tabelle(x.GetProperty("je_jahr")); _infarktKlettern = Z(x, "beim_klettern_mal"); _infarkt8000 = Z(x, "ueber_8000_mal"); _schlagMal = Z(x, "schlaganfall_mal");
        _schlagAb = Z(schlag, "ab_m"); _schlagChance = Z(schlag, "chance_je_tag_bei_ab_m"); _schlagVerdoppelt = Z(schlag, "verdoppelt_je_m");
        var g = d.GetProperty("tabletten");
        _aufputsch = Jahreswerte.Zahlen(g.GetProperty("aufputsch_fuehlt_sich_an")); _schmerz = Jahreswerte.Zahlen(g.GetProperty("schmerz_kostet_weniger"));
        _giftStufe = g.GetProperty("vergiftung").EnumerateArray().Select(s => Enum.Parse<Stufe>(s.GetString()!)).ToArray();
    }

    private static double JeTag(double jeWoche) => 1 - Math.Pow(1 - jeWoche, 1.0 / 7);

    // ---- Essen und Trinken ---------------------------------------------------------------------------------------------------------------

    /// <summary>So viel einer Tagesration findet er unter 4.000 m selbst, im Winter nichts (P192).</summary>
    public double FindetEssen(Koerper k, double hoehe, bool winter) => winter || hoehe >= _essenBis ? 0 : Math.Max(0, k.Koennen(Faehigkeit.Ueberleben) - 2) * _essenJe;

    private void IssUndTrink(Koerper k, in Tageslage t, List<Koerpermeldung>? m)
    {
        var (h, d) = (StufeAb(_hungerAb, k.Hunger), StufeAb(_durstAb, k.Durst));
        k.Hunger = t.Rationen >= 1 ? Math.Max(0, k.Hunger - _satt) : k.Hunger + 1 - Math.Max(0, t.Rationen);
        k.Durst = t.Wasser ? Math.Max(0, k.Durst - _trinkt) : k.Durst + (t.GradMax > _durstHeiss ? _durstMal : 1);
        k.OhneEssen = t.Rationen <= 0;
        var (h2, d2) = (StufeAb(_hungerAb, k.Hunger), StufeAb(_durstAb, k.Durst));
        if (h2 > h) m?.Add(new(k.Wer.Nummer, Koerperereignis.Krank, Zustandsart.Hunger, h2));
        if (d2 > d) m?.Add(new(k.Wer.Nummer, Koerperereignis.Krank, Zustandsart.Durst, d2));
        if (k.Durst >= _durstTod) Stirbt(k, Todesursache.Durst, m);
        else if (k.Hunger >= _hungerTod) Stirbt(k, Todesursache.Hunger, m);
    }

    // ---- Krankheiten ---------------------------------------------------------------------------------------------------------------------

    /// <summary>Chance auf Höhenhusten je Woche über 5.000 m, ab der dritten.</summary>
    public double HustenJeWoche(Koerper k) => _husten[k.Wer[Faehigkeit.Hoehe]];

    /// <summary>Chance auf einen Herzinfarkt an einem Tag ohne Klettern, ein Schlaganfall ist halb so häufig (P65).</summary>
    public double InfarktJeTag(Koerper k, DateOnly tag) => _infarkt[k.Wer.Alter(tag)] / 365;

    /// <summary>Dasselbe für den heutigen Tag: In den Stunden beim Klettern 2,25-mal so oft, über 8.000 m noch einmal 3-mal.</summary>
    public double InfarktHeute(Koerper k, DateOnly tag) =>
        InfarktJeTag(k, tag) * (1 + Math.Min(1, k.KletterStunden / 24) * (_infarktKlettern - 1)) * (1 + Math.Min(1, k.Ueber8000 / 24) * (_infarkt8000 - 1));

    /// <summary>Chance auf einen Schlaganfall an diesem Tag. Wer schon einen hatte, für den ist Höhe für immer gefährlich (P210).</summary>
    public double SchlaganfallJeTag(Koerper k, DateOnly tag, double hoch) =>
        k.HatteSchlaganfall && hoch >= _schlagAb ? Math.Min(1, _schlagChance * Math.Pow(2, (hoch - _schlagAb) / _schlagVerdoppelt)) : InfarktJeTag(k, tag) * _schlagMal;

    private void Krankheiten(Koerper k, in Tageslage t, double hoch, Zufall r, List<Koerpermeldung>? m)
    {
        int nr = k.Wer.Nummer;
        // Durchfall
        double p = t.Wo switch { Aufenthalt.Anmarsch => _durchfallAnmarsch, Aufenthalt.Basislager => _durchfallLager, _ => 0 };
        if (p > 0 && !Hat(k, Zustandsart.Durchfall) && r.Random() < JeTag(p) * k.Merkmale.Durchfall) { Setze(k, Zustandsart.Durchfall, Stufe.Leicht, r.RandInt((long)_durchfallTage[0], (long)_durchfallTage[1])); m?.Add(new(nr, Koerperereignis.Krank, Zustandsart.Durchfall, Stufe.Leicht)); }

        // Höhenhusten: je Woche über 5.000 m, ab der dritten
        k.TageOben = t.Schlafhoehe > _hustenAb ? k.TageOben + 1 : t.Schlafhoehe < _hustenWegM ? 0 : k.TageOben;
        k.TageUnten = t.Schlafhoehe < _hustenWegM ? k.TageUnten + 1 : 0;
        if (Hat(k, Zustandsart.Hoehenhusten))
        {
            if (k.TageUnten >= _hustenWegTage) { k._leiden.RemoveAll(l => l.Art == Zustandsart.Hoehenhusten); m?.Add(new(nr, Koerperereignis.Geheilt, Zustandsart.Hoehenhusten)); }
            else if (r.Random() < JeTag(_hustenRippe)) { Verletze(k, Zustandsart.Rippen, Stufe.Mittel); m?.Add(new(nr, Koerperereignis.Verletzt, Zustandsart.Rippen, Stufe.Mittel)); }
        }
        else if (t.Schlafhoehe > _hustenAb && k.TageOben > (_hustenWoche - 1) * 7 && r.Random() < JeTag(HustenJeWoche(k))) { Setze(k, Zustandsart.Hoehenhusten, Stufe.Leicht, 0); m?.Add(new(nr, Koerperereignis.Krank, Zustandsart.Hoehenhusten, Stufe.Leicht)); }

        // Lungenentzündung nach völliger Erschöpfung oder schwerer Unterkühlung
        var lunge = Finde(k, Zustandsart.Lungenentzuendung);
        if (lunge is null)
        {
            if ((k.WarErschoepft || k.Unterkuehlung >= _unterkuehltAb[2]) && r.Random() < _lungeChance) { Setze(k, Zustandsart.Lungenentzuendung, Stufe.Schwer, r.Uniform(_lungeTage[0], _lungeTage[1])); m?.Add(new(nr, Koerperereignis.Krank, Zustandsart.Lungenentzuendung, Stufe.Schwer)); }
        }
        else if (t.Schlafhoehe >= _lungeOben)
        {
            lunge.Rest = 1;         // Oben wird sie nicht besser
            if (lunge.Tage >= _lungeTodAb && r.Random() < _lungeTod) { Stirbt(k, Todesursache.Lungenentzuendung, m); return; }
        }

        // Herzinfarkt und Schlaganfall, kein Soforttod
        double tag = InfarktHeute(k, t.Tag);
        if (tag > 0 || k.HatteSchlaganfall)
        {
            double schlag = k.HatteSchlaganfall && hoch >= _schlagAb ? SchlaganfallJeTag(k, t.Tag, hoch) : tag * _schlagMal;
            if (!Hat(k, Zustandsart.Herzinfarkt) && r.Random() < tag) { Setze(k, Zustandsart.Herzinfarkt, Stufe.SehrSchwer, _heiltage[3]); m?.Add(new(nr, Koerperereignis.Krank, Zustandsart.Herzinfarkt, Stufe.SehrSchwer)); }
            if (!Hat(k, Zustandsart.Schlaganfall) && r.Random() < schlag) { k.HatteSchlaganfall = true; Setze(k, Zustandsart.Schlaganfall, Stufe.SehrSchwer, _heiltage[3]); m?.Add(new(nr, Koerperereignis.Krank, Zustandsart.Schlaganfall, Stufe.SehrSchwer)); }
        }
    }

    // ---- Tabletten -----------------------------------------------------------------------------------------------------------------------

    /// <summary>So viel Energie fühlt er. Aufputschmittel machen frischer, die echte Energie bleibt.</summary>
    public double GefuehlteEnergie(Koerper k) => Math.Min(100, k.Energie + _aufputsch[Math.Min(k.Aufputschmittel, _aufputsch.Length - 1)]);

    /// <summary>Ein Aufputschmittel. Kostet eine Einheit Medizin. Ab dem zweiten vergiftet es, beim vierten bricht er zusammen.</summary>
    public void NimmAufputschmittel(Koerper k, List<Koerpermeldung>? m = null) { k.Aufputschmittel++; Vergifte(k, m); if (k.Aufputschmittel >= 4) Nimm(k, k.Energie, m); }

    /// <summary>Eine Schmerztablette. Kostet eine Einheit Medizin und wirkt bis zum nächsten Schlaf.</summary>
    public void NimmSchmerztablette(Koerper k, List<Koerpermeldung>? m = null) { k.Schmerztabletten++; Vergifte(k, m); if (k.Schmerztabletten >= 4) Nimm(k, k.Energie, m); }

    private void Vergifte(Koerper k, List<Koerpermeldung>? m)
    {
        Stufe a = _giftStufe[Math.Min(k.Aufputschmittel, 4)], b = _giftStufe[Math.Min(k.Schmerztabletten, 4)], s = a > b ? a : b;
        if (s == Stufe.Keine) return;
        if (a != Stufe.Keine && b != Stufe.Keine && s < Stufe.SehrSchwer) s++;       // Von beiden Arten vergiftet, dann eine Stufe schlimmer
        if (Finde(k, Zustandsart.Vergiftung) is { } l && l.Stufe >= s) return;
        Setze(k, Zustandsart.Vergiftung, s, _heiltage[(int)s - 1]);
        m?.Add(new(k.Wer.Nummer, Koerperereignis.Krank, Zustandsart.Vergiftung, s));
    }
}
