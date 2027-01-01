using System.Text.Json;

namespace MountainMaster.Kern;

// Kälte (P63): Erfrierungen und Unterkühlung werden getrennt gerechnet. Dazu Hitze und Schneeblindheit (P65).
public sealed partial class Koerperregeln
{
    private double[] _kaltUnter = null!, _frostTage = null!, _unterkuehltAb = null!;
    private double[] _frostBewegung = null!, _frostFrei = null!, _frostZelt = null!;
    private double[][] _kuehlt = null!; private double _sackBisGrad, _sackJeStunde;
    private double _frostHoch, _frostHochAb, _frostErschoepft, _frostNass, _frostDurst, _frostDurstAb, _handschuh, _kunststoff, _haende, _frostGlueckVon, _frostGlueckBis, _taubAb, _warmJeStunde, _kuehltErschoepft, _kuehltNass, _warmesLager, _todBei100;
    private double[] _erfrorenAb = null!;
    private int _kunststoffAb;
    private double _heiss, _sehrHeiss, _heissStunden, _blendLeicht, _blendSchwer;
    private double[] _blindTage = null!;
    private int _hitzeTage, _hitzschlagTage;

    private void LiesKaelte(JsonElement d)
    {
        static double Z(JsonElement o, string n) => o.GetProperty(n).GetDouble();
        double[] L(JsonElement o, string n) => o.GetProperty(n).EnumerateArray().Select(x => x.GetDouble()).ToArray();
        _kaltUnter = L(d, "stufen_unter_grad");
        var f = d.GetProperty("frost_je_stunde");
        _frostBewegung = L(f, "bewegung"); _frostFrei = L(f, "im_freien"); _frostZelt = L(f, "zelt");
        var x = d.GetProperty("frost_mal");
        _frostHoch = Z(x, "ueber_7500_ohne_flasche"); _frostHochAb = Z(d, "frost_ueber_m"); _frostErschoepft = Z(x, "erschoepft"); _frostNass = Z(x, "nass"); (_frostDurst, _frostDurstAb) = (Z(x, "durstig"), Z(d, "frost_durstig_ab_tagen")); _handschuh = Z(x, "handschuh_weg"); _kunststoff = Z(x, "kunststoffschuhe"); _haende = Z(x, "haende");
        _kunststoffAb = d.GetProperty("kunststoffschuhe_ab_jahr").GetInt32();
        (_frostGlueckVon, _frostGlueckBis) = (d.GetProperty("frost_glueck")[0].GetDouble(), d.GetProperty("frost_glueck")[1].GetDouble());
        var a = d.GetProperty("frost_ab");
        _taubAb = Z(a, "taub"); _erfrorenAb = new[] { Z(a, "leicht"), Z(a, "mittel"), Z(a, "schwer") };
        _frostTage = L(d, "frost_heilt_tage"); _warmJeStunde = Z(d, "warm_werden_je_stunde");
        var k = d.GetProperty("kuehlt_je_stunde");
        _kuehlt = new[] { L(k, "unterwegs"), L(k, "biwaksack"), L(k, "im_freien"), L(k, "zelt"), Enumerable.Repeat(Z(d, "warmes_lager_je_stunde"), 5).ToArray() };
        var sa = d.GetProperty("zelt_mit_schlafsack"); _sackBisGrad = Z(sa, "bis_grad"); _sackJeStunde = Z(sa, "je_stunde");
        var km = d.GetProperty("kuehlt_mal");
        _kuehltErschoepft = Z(km, "erschoepft"); _kuehltNass = Z(km, "nass");
        _warmesLager = Z(d, "warmes_lager_je_stunde");
        _unterkuehltAb = L(d, "unterkuehlt_ab"); _todBei100 = Z(d, "tod_nach_stunden_bei_100");
    }

    /// <summary>Zeile der Kältetabellen: 0 bis minus 10 Grad, 4 ist kälter als minus 45.</summary>
    private int Zeile(double gefuehlt)
    {
        int i = 0;
        while (i < _kaltUnter.Length && gefuehlt < _kaltUnter[i]) i++;
        return i;
    }

    /// <summary>Im Zelt und in der Schneehöhle weht kein Wind, dort zählt nur, wie kalt die Luft ist (P63, entschieden 24.12.2026). Sonst zählt die gefühlte Temperatur.</summary>
    private int ZeileAn(Kaelteort ort, in Umgebung u) => Zeile(ort == Kaelteort.Zelt ? u.Grad : u.Gefuehlt);

    /// <summary>Frostpunkte der Füße je Stunde, hier und jetzt. Null heißt, sie bleiben warm. Hände sammeln halb so viele, eine ohne Handschuh viermal so viele.</summary>
    public double FrostJeStunde(Koerper k, Kaelteort ort, in Umgebung u, bool flasche, bool haende = false, bool trockenerSack = false)
    {
        int z = ZeileAn(ort, u);
        double p = ort switch { Kaelteort.Unterwegs => _frostBewegung[z], Kaelteort.ImFreien => _frostFrei[z], Kaelteort.Biwaksack => _frostFrei[Math.Max(0, z - 1)], Kaelteort.Zelt => _frostZelt[z], _ => 0 };
        if (p == 0) return 0;
        if (u.Hoehe > _frostHochAb && !flasche) p *= _frostHoch;
        if (k.Energie < _erschoepftUnter) p *= _frostErschoepft;
        if ((u.Nass || k.Durchnaesst) && !trockenerSack) p *= _frostNass;
        if (k.Durst >= _frostDurstAb) p *= _frostDurst;          // wer nichts trinkt, bei dem kommt weniger Blut in Füße und Hände (P348)
        p *= k.Merkmale.Frost * k.FrostGlueck;
        if (haende) return p * _haende * (k.HandschuhWeg ? _handschuh : 1);
        return u.Tag.Year >= _kunststoffAb ? p * _kunststoff : p;
    }

    /// <summary>Wie schnell der ganze Körper auskühlt, je Stunde. Unter null wird er wärmer.</summary>
    /// <param name="imSack">Er liegt im Zelt oder in der Schneehöhle im Schlafsack und hat Essen und Gas. Dann wird ihm bis minus 40 Grad normal warm. Einen passenden Schlafsack hat jede Expedition und Polartour dabei.</param>
    public double AuskuehlenJeStunde(Koerper k, Kaelteort ort, in Umgebung u, bool trockenerSack = false, bool imSack = false)
    {
        if (imSack && ort == Kaelteort.Zelt && u.Grad >= _sackBisGrad) return _sackJeStunde;
        double v = _kuehlt[(int)ort][ZeileAn(ort, u)];
        if (v <= 0) return v;
        if (k.Energie < _erschoepftUnter) v *= _kuehltErschoepft;
        if ((u.Nass || k.Durchnaesst) && !trockenerSack) v *= _kuehltNass;
        return v * k.Merkmale.Auskuehlen;
    }

    /// <summary>
    /// Wie schlimm ihm die Kälte nach so vielen Stunden zusetzt, in denselben Stufen wie beim Entscheiden: das Schlimmere von Unterkühlung und Erfrierungen (EICHEN-N Punkt 7). Es ändert nichts und würfelt nicht.
    /// Wie anfällig er gerade ist, weiß keiner vorher, gerechnet wird mit dem Mittel.
    /// </summary>
    /// <param name="luft">Die Luft so viele Stunden nach jetzt.</param>
    /// <param name="merkt">So weit voraus merkt er einen Umschwung. Danach glaubt er, dass der Wind so bleibt, wie kalt die Nacht wird, weiß er.</param>
    public Kaeltefolge KaltNach(Koerper k, double stunden, Kaelteort ort, Func<double, Umgebung> luft, double merkt, bool flasche, Rastplatz? platz = null) => KaltNach(k, new[] { new Kaltstueck(stunden, ort, luft, merkt, platz) }, flasche);
    /// <summary>Dasselbe über mehrere Stücke hintereinander, etwa Tage in der Wand und die Nächte dazwischen (EICHEN-O Punkt 4). Was in einer Nacht nicht weggeht, zählt in der nächsten weiter.</summary>
    public Kaeltefolge KaltNach(Koerper k, IEnumerable<Kaltstueck> stuecke, bool flasche)
    {
        double fuss = k.FrostFuesse, hand = k.FrostHaende, kalt = k.Unterkuehlung, mal = k.FrostGlueck > 0 ? (_frostGlueckVon + _frostGlueckBis) / 2 / k.FrostGlueck : 1;
        foreach (var (stunden, ort, luft, merkt, platz) in stuecke)
        {
            bool trocken = platz?.Kunstfaser ?? false, sack = platz is { Schlafsack: not Schlafsack.Keiner } && !k.OhneEssen; Umgebung? dort = null;
            for (double t = 0; t < stunden - 1e-9; t += 3)
            {
                double h = Math.Min(3, stunden - t), mitte = t + h / 2; var u = luft(mitte); if (mitte > merkt) { var m = dort ??= luft(merkt); u = u with { Gefuehlt = u.Grad + m.Gefuehlt - m.Grad, Nass = m.Nass }; }
                double f = FrostJeStunde(k, ort, u, flasche, false, trocken) * mal, a = FrostJeStunde(k, ort, u, flasche, true, trocken) * mal; bool warm = ort is Kaelteort.Zelt or Kaelteort.Warm || Zeile(u.Gefuehlt) == 0;
                fuss = Math.Max(0, fuss + h * (f > 0 ? f : warm ? -_warmJeStunde : 0)); hand = Math.Max(0, hand + h * (a > 0 ? a : warm ? -_warmJeStunde : 0)); kalt = Math.Clamp(kalt + h * AuskuehlenJeStunde(k, ort, u, trocken, sack), 0, 100);
            }
        }
        int erfroren = (int)StufeAb(_erfrorenAb, Math.Max(fuss, hand)); return new(Math.Min(3, Math.Max((int)StufeAb(_unterkuehltAb, kalt), Math.Min(2, erfroren))), Math.Min(3, erfroren));
    }

    /// <summary>Kälte und Nässe über diese Stunden. Wird er mittendrin nass oder trocken, zählt jeder Teil für sich.</summary>
    /// <param name="anteilFlasche">So viel der Zeit reicht der Sauerstoff, danach geht es ohne weiter.</param>
    /// <param name="platz">Wo er rastet oder schläft, null unterwegs.</param>
    private void Friere(Koerper k, double stunden, Kaelteort ort, in Umgebung u, double anteilFlasche, List<Koerpermeldung>? m, Rastplatz? platz = null)
    {
        double mit = stunden * Math.Clamp(anteilFlasche, 0, 1);
        Friere(k, mit, ort, u, true, m, platz);
        Friere(k, stunden - mit, ort, u, false, m, platz);
    }

    private void Friere(Koerper k, double stunden, Kaelteort ort, in Umgebung u, bool flasche, List<Koerpermeldung>? m, Rastplatz? platz = null)
    {
        if (stunden <= 0 || k.Tot) return;
        bool sack = platz?.Kunstfaser ?? false, warm = platz is { Schlafsack: not Schlafsack.Keiner } && !k.OhneEssen;
        if (WirdNass(k, stunden, platz, u, m) is not { } bis) { FriereGleich(k, stunden, ort, u, flasche, sack, warm, m); return; }
        FriereGleich(k, bis, ort, u, flasche, sack, warm, m);
        k.Durchnaesst = !k.Durchnaesst;
        if (k.Durchnaesst && !k.Tot) m?.Add(new(k.Wer.Nummer, Koerperereignis.Durchnaesst));
        FriereGleich(k, stunden - bis, ort, u, flasche, sack, warm, m);
    }

    private void FriereGleich(Koerper k, double stunden, Kaelteort ort, in Umgebung u, bool flasche, bool sack, bool imSack, List<Koerpermeldung>? m)
    {
        if (stunden <= 0 || k.Tot) return;
        // Warm werden die Füße im Zelt, in der Hütte und wo es nicht kälter als minus 10 Grad ist
        bool warm = ort is Kaelteort.Zelt or Kaelteort.Warm || Zeile(u.Gefuehlt) == 0;
        double fuss = FrostJeStunde(k, ort, u, flasche, false, sack), hand = FrostJeStunde(k, ort, u, flasche, true, sack);
        double vorFuss = k.FrostFuesse, vorHand = k.FrostHaende;
        k.FrostFuesse = Math.Max(0, vorFuss + stunden * (fuss > 0 ? fuss : warm ? -_warmJeStunde : 0));
        k.FrostHaende = Math.Max(0, vorHand + stunden * (hand > 0 ? hand : warm ? -_warmJeStunde : 0));
        Erfriert(k, Zustandsart.ErfroreneZehen, vorFuss, k.FrostFuesse, m);
        Erfriert(k, Zustandsart.ErfroreneFinger, vorHand, k.FrostHaende, m);

        double vor = k.Unterkuehlung, je = AuskuehlenJeStunde(k, ort, u, sack, imSack), neu = vor + je * stunden;
        if (je > 0 && neu >= 100) k.StundenBei100 += stunden - (100 - vor) / je;
        else if (je == 0 && vor >= 100) k.StundenBei100 += stunden;
        k.Unterkuehlung = Math.Clamp(neu, 0, 100);
        if (k.Unterkuehlung < 100) k.StundenBei100 = 0;
        var (a, b) = (StufeAb(_unterkuehltAb, vor), StufeAb(_unterkuehltAb, k.Unterkuehlung));
        if (b > a) m?.Add(new(k.Wer.Nummer, Koerperereignis.Unterkuehlt, Zustandsart.Unterkuehlung, b));
        if (k.StundenBei100 >= _todBei100) Stirbt(k, Todesursache.Kaelte, m);
    }

    private static Stufe StufeAb(double[] ab, double x)
    {
        int s = 0;
        while (s < ab.Length && x >= ab[s]) s++;
        return (Stufe)s;
    }

    /// <summary>Was ab 40 Punkten erfroren ist, bleibt erfroren, auch wenn es wieder warm wird.</summary>
    private void Erfriert(Koerper k, Zustandsart art, double vor, double nach, List<Koerpermeldung>? m)
    {
        if (nach <= vor) return;
        if (vor < _taubAb && nach >= _taubAb) m?.Add(new(k.Wer.Nummer, Koerperereignis.Taub, art));
        var s = StufeAb(_erfrorenAb, nach);
        if (s == Stufe.Keine) return;
        var l = Finde(k, art);
        if (l is not null && l.Stufe >= s) return;
        if (l is null) k._leiden.Add(l = new Leiden { Art = art });
        l.Stufe = s; l.Rest = 1; l.Tage = 0; l.Heiltage = _frostTage[(int)s - 1];
        k.FrostUnbemerkt = true;        // Wer nichts mehr spürt, merkt nichts, bis jemand nachsieht
    }

    /// <summary>Jemand sieht nach Füßen und Händen. Erst jetzt weiß er, was erfroren ist.</summary>
    public void Nachsehen(Koerper k, List<Koerpermeldung>? m = null)
    {
        if (!k.FrostUnbemerkt) return;
        k.FrostUnbemerkt = false;
        foreach (var l in k._leiden) if (l.Art is Zustandsart.ErfroreneFinger or Zustandsart.ErfroreneZehen) m?.Add(new(k.Wer.Nummer, Koerperereignis.Erfroren, l.Art, l.Stufe));
    }

    /// <summary>Einer wärmt dem anderen im Biwak die Füße am Bauch. Dessen Punkte sinken zusätzlich um 5 je Stunde.</summary>
    public void WaermeFuesse(Koerper wem, double stunden) => wem.FrostFuesse = Math.Max(0, wem.FrostFuesse - _warmJeStunde * stunden);

    // ---- Hitze und grelle Sonne -----------------------------------------------------------------------------------------------------------

    private void Schwitze(Koerper k, double stunden, in Umgebung u)
    {
        if (u.Grad < _heiss) return;
        k.HitzeStunden += stunden * k.Merkmale.Hitze;
        if (u.Grad >= _sehrHeiss) k.StarkeHitzeStunden += stunden * k.Merkmale.Hitze;
    }

    private void HitzeAmTag(Koerper k, List<Koerpermeldung>? m)
    {
        var vor = HitzeStufe(k);
        k.HitzeTage = k.HitzeStunden >= _heissStunden ? k.HitzeTage + 1 : Math.Max(0, k.HitzeTage - 1);
        k.StarkeHitzeTage = k.StarkeHitzeStunden >= _heissStunden ? k.StarkeHitzeTage + 1 : Math.Max(0, k.StarkeHitzeTage - 1);
        k.HitzeStunden = k.StarkeHitzeStunden = 0;
        var s = HitzeStufe(k);
        if (s > vor) m?.Add(new(k.Wer.Nummer, Koerperereignis.Krank, Zustandsart.Hitze, s));
    }

    internal Stufe HitzeStufe(Koerper k) => k.StarkeHitzeTage >= _hitzschlagTage ? Stufe.Schwer : k.StarkeHitzeTage == _hitzschlagTage - 1 ? Stufe.Mittel : k.HitzeTage >= _hitzeTage ? Stufe.Leicht : Stufe.Keine;

    /// <summary>In der Sonne auf Schnee ohne Brille. Nach 5 Stunden brennen die Augen, nach einem ganzen Tag sieht man 1 bis 3 Tage fast nichts.</summary>
    public void OhneBrille(Koerper k, double stunden, Zufall r, List<Koerpermeldung>? m = null)
    {
        double vor = k.BlendStunden;
        k.BlendStunden += stunden;
        var s = k.BlendStunden >= _blendSchwer ? Stufe.Schwer : k.BlendStunden >= _blendLeicht ? Stufe.Leicht : Stufe.Keine;
        var alt = vor >= _blendSchwer ? Stufe.Schwer : vor >= _blendLeicht ? Stufe.Leicht : Stufe.Keine;
        if (s <= alt) return;
        Setze(k, Zustandsart.Schneeblindheit, s, r.Uniform(_blindTage[0], _blindTage[1]));
        m?.Add(new(k.Wer.Nummer, Koerperereignis.Krank, Zustandsart.Schneeblindheit, s));
    }
}
