using System.Text.Json;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Karriere.Planung;

// Saison, Route, Versuche, Angebote, Mitkommen und Absagen: die Rechnungen ohne die Welt, so wie in den Vorlagen (P217 bis P231, P233, P247, P298)
public sealed partial class Planungsregeln
{
    private static readonly string[] Wichtig = { "hobby", "sehr_wichtig", "lebensinhalt" };

    // ---- Saison (P217) ------------------------------------------------------------------------------------------------------------------
    public int NeuNachdenken { get; private set; } public int VorausJahre { get; private set; } public int FragtTour { get; private set; } public int FragtExpedition { get; private set; } public int WartetWochenenden { get; private set; }
    private int[] _wochenenden = null!, _touren = null!; private int _traut, _trautMutig, _trautVorsichtig, _antwortWochenende, _antwortTour, _antwortExped, _antwortExped2000; public int FesteSchritteFehlen { get; private set; }
    public double SparenMal { get; private set; } public double GeldLuft { get; private set; } public double MitHoffnungAb { get; private set; } public int PruefenVorFrist { get; private set; } public int FristTour { get; private set; } public int FristExpedition { get; private set; }
    public int Wochenenden(Bedeutung b) => _wochenenden[(int)b];
    public int Touren(Bedeutung b) => _touren[(int)b];
    /// <summary>So viele Schritte dürfen noch fehlen, damit er sich an seinen Traum traut (P217, Vorlage saison_probe).</summary>
    public int TrautSich(UInt128 w) => Hat(w, "waghalsig") ? _trautMutig : Hat(w, "vorsichtig") ? _trautVorsichtig : _traut;
    /// <summary>Bis dahin muss man jemanden gefragt haben (P84).</summary>
    public DateOnly FragenBis(DateOnly ab, int tage, bool expedition) => expedition ? ab.AddMonths(-_spaetExped) : ab.AddDays(tage <= 3 ? -_spaetWochenende : -_spaetTour); private int _spaetWochenende, _spaetTour, _spaetExped;
    /// <summary>So viele Tage dauert eine Antwort (P84).</summary>
    public int Antwort(Vorhabenart art, bool expedition, int jahr) => art == Vorhabenart.Wochenende ? _antwortWochenende : !expedition ? _antwortTour : jahr >= 2000 ? _antwortExped2000 : _antwortExped;

    private void LiesSaison(Datenbestand d)
    {
        var s = D.GetProperty("saison"); (NeuNachdenken, VorausJahre, WartetWochenenden, FesteSchritteFehlen) = (I(s, "neu_nachdenken_tage"), I(s, "voraus_jahre"), I(s, "schoenes_wochenende_warten"), I(s, "feste_schritte_fehlen_hoechstens"));
        var sp = s.GetProperty("spaetestens_fragen"); (_spaetWochenende, _spaetTour, _spaetExped) = (I(sp, "wochenende"), I(sp, "tour"), I(sp, "expedition_monate")); var f = s.GetProperty("fragen_tage_vorher"); (FragtTour, FragtExpedition) = (I(f, "tour"), I(f, "expedition")); var a = s.GetProperty("antwort_tage"); (_antwortWochenende, _antwortTour, _antwortExped, _antwortExped2000) = (I(a, "wochenende"), I(a, "tour"), I(a, "expedition"), I(a, "expedition_ab_2000"));
        _wochenenden = Wichtig.Select(n => I(s.GetProperty("wochenenden_im_halben_jahr"), n)).ToArray(); _touren = Wichtig.Select(n => I(s.GetProperty("touren_im_halben_jahr"), n)).ToArray(); var t = s.GetProperty("traut_sich"); (_traut, _trautMutig, _trautVorsichtig) = (I(t, "normal"), I(t, "waghalsig"), I(t, "vorsichtig"));
        var g = D.GetProperty("geld"); (SparenMal, GeldLuft, MitHoffnungAb, PruefenVorFrist) = (Z(g, "sparen_mal"), Z(g, "luft"), Z(g, "mit_hoffnung_ab"), I(g, "pruefen_vor_frist_tage")); var ff = d["geld"].GetProperty("fahrt").GetProperty("frist_tage"); (FristTour, FristExpedition) = (I(ff, "tour"), I(ff, "expedition"));

        var b = d["bedeutung_des_kletterns"]; var be = b.GetProperty("bedeutung"); (_bedPlus, _bedMinus, _abLeben, _abWichtig) = (Woerter(be.GetProperty("plus")), Woerter(be.GetProperty("minus")), I(be, "lebensinhalt_ab"), I(be, "sehr_wichtig_ab")); (_talentElite, _talentAusser) = (I(be.GetProperty("talent"), "elite"), I(be.GetProperty("talent"), "aussergewoehnlich"));
        var fa = b.GetProperty("familie_und_risiko"); (_famPlus, _famMinus, _famHobby, _famLeben, _nurPartner) = (Woerter(fa.GetProperty("plus")), Woerter(fa.GetProperty("minus")), I(fa, "hobby"), I(fa, "lebensinhalt"), Z(fa, "nur_partner")); var we = fa.GetProperty("weniger_gefahr_mit_kindern"); _famWeniger = new[] { Z(we, "0"), Z(we, "1"), Z(we, "2") };
        var pr = b.GetProperty("profi_muss_verdienen"); (_knappMal, KnappMonate) = (Z(pr, "dann_familie_mal"), I(pr, "reicht_nicht_monate")); var wo = b.GetProperty("wo_und_wovon"); UmziehenJahre = I(wo, "frueh_wieder_umziehen_jahre"); UmziehenMal = Z(D.GetProperty("umziehen"), "besser_mal"); UmziehenGeldMonate = I(D.GetProperty("umziehen"), "geld_monate");
        var n = d["nach_erlebnis"]; _nachErlebnis = Woerter(n.GetProperty("traum_neu_pruefen").GetProperty("immer")); _nachTotem = Woerter(n.GetProperty("traum_neu_pruefen").GetProperty("toter im team")); _zurueckAnDenBerg = Woerter(n.GetProperty("ziel_am_selben_berg"));
        _flaschenAb = d["fern"].GetProperty("expedition").GetProperty("flaschen_ab_hoehe").GetDouble();
        _hoeheFrueher = Paare(D.GetProperty("besser_werden").GetProperty("hoehe_nach_koennen"));
    }
    public int KnappMonate { get; private set; } public int UmziehenJahre { get; private set; } public double UmziehenMal { get; private set; } public int UmziehenGeldMonate { get; private set; }
    private UInt128 _nachErlebnis, _nachTotem, _zurueckAnDenBerg; private (double, double)[] _hoeheFrueher = null!;
    /// <summary>Fragt er sich nach diesem schlimmen Erlebnis, ob ihm sein Traum das noch wert ist (P248)?</summary>
    public bool FragtSichNachErlebnis(UInt128 w, bool toterImTeam) => (w & _nachErlebnis) != 0 || toterImTeam && (w & _nachTotem) != 0;
    /// <summary>Zieht es ihn nach einem Unglück genau an diesen Berg zurück (P248)?</summary>
    public bool WillZurueck(UInt128 w) => (w & _zurueckAnDenBerg) != 0;
    public double HoeheVonFrueher(double koennen) => Ab(_hoeheFrueher, koennen);

    // ---- Route aussuchen (P219, P220, P222) -----------------------------------------------------------------------------------------------

    public double MalVorliebe { get; private set; } public double MalEigenschaft { get; private set; } public double MalErstes { get; private set; } public double MalFreund { get; private set; } public double MalIdee { get; private set; } public int MerklisteHoechstens { get; private set; }
    private int _ideenSucher, _ideenMag, _ideenAndere; private (double, double)[] _passt = null!; private double _grauVorsichtig, _grauNormal, _grauMutig; public double SchonGemacht { get; private set; } public double BildVerdeckt { get; private set; } public double FreundVerdeckt { get; private set; } public int BergeGenau { get; private set; } public double KenntKleine { get; private set; } public double ProjektLuftAb { get; private set; }
    private (double, double)[] _hoeheBraucht = null!; public double HoeheBraucht(double m) => Ab(_hoeheBraucht, m);
    public double Passt(double luft) => Ab(_passt, Math.Floor(luft));
    /// <summary>So viele eigene Ideen holt er beim Planen hervor (P219).</summary>
    public int Ideen(Neugier n) => n == Neugier.Sucher ? _ideenSucher : n == Neugier.MagNeueRouten ? _ideenMag : _ideenAndere;
    public Neugier Neugierig(UInt128 w) => !Hat(w, "mag neue routen") ? Neugier.Andere : Hat(w, "abenteuerlustig") || Hat(w, "visionär") ? Neugier.Sucher : Neugier.MagNeueRouten;
    /// <summary>So viel darf ihm an einer neuen Linie noch unbekannt sein (P222).</summary>
    public double Grau(UInt128 w) => Hat(w, "vorsichtig") ? _grauVorsichtig : Hat(w, "abenteuerlustig") ? _grauMutig : _grauNormal;

    // ---- Wie gefährlich, wie viel in Kauf (P170) ----------------------------------------------------------------------------------------------

    private double _flaschenAb; private double _grund, _jeKnapp, _knappUnter, _jeZuSchwer, _jeHoeheUeber5, _neu, _jeStufeGefahr, _winterDazu, _alleinDazu, _krieg; private (double, double)[] _hoeheDazu = null!; private double[] _zielGrenze = null!; private double _deckel, _gWag, _gVor, _gEhr, _gOhne, _gAben;
    /// <param name="luft">Können minus schwerste Stelle.</param>
    /// <summary>So hoch geht man mit Flaschen, außer man nimmt sich ausdrücklich etwas anderes vor. Mit Flasche wiegt alles, was die Höhe ausmacht, nur halb, und das Können entscheidet kaum (Konzept, In der Höhe, Probe am Everest).</summary>
    public bool MitFlasche(double hoehe) => hoehe >= _flaschenAb;
    public double Gefahr(double luft, double hoehe, double koennenHoehe, bool neu, double stufeGefahr, bool winter, bool allein, bool krieg, bool ohneFlasche = false)
    {
        double g = _grund + _jeKnapp * Math.Clamp(_knappUnter - luft, 0, _knappUnter) + _jeZuSchwer * Math.Max(0, -luft); double h = hoehe < _hoeheDazu[0].Item1 ? 0 : Ab(_hoeheDazu, hoehe); if (MitFlasche(hoehe) && !ohneFlasche) h /= 2;      // mit Flasche trifft einen die Höhe nur halb
        if (h > 0) g += Math.Max(h / 3, h - _jeHoeheUeber5 * (koennenHoehe - 5)); return Math.Min(100, g + (neu ? _neu : 0) + _jeStufeGefahr * stufeGefahr + (winter ? _winterDazu : 0) + (allein ? _alleinDazu : 0) + (krieg ? _krieg : 0));
    }
    /// <summary>Bei den Abenteuern ohne Klettern zählt Ehrgeiz immer, nicht nur bei großen Zielen (P213).</summary>
    public double GrenzeAbenteuer(UInt128 w, Entscheiden.Zielgewicht z, double familie = 1) => Math.Min(_deckel, _zielGrenze[(int)z] * (Hat(w, "waghalsig") ? _gWag : 1) * (Hat(w, "vorsichtig") ? _gVor : 1) * (Hat(w, "ehrgeizig") ? _gEhr : 1) * (Hat(w, "ohne ehrgeiz") ? _gOhne : 1) * familie);
    public double Grenze(UInt128 w, Entscheiden.Zielgewicht z, bool neuland = false, double familie = 1)
    {
        double x = _zielGrenze[(int)z]; if (Hat(w, "waghalsig")) x *= _gWag; if (Hat(w, "vorsichtig")) x *= _gVor; if (z >= Entscheiden.Zielgewicht.Gross) { if (Hat(w, "ehrgeizig")) x *= _gEhr; if (Hat(w, "ohne ehrgeiz")) x *= _gOhne; } if (neuland && Hat(w, "abenteuerlustig")) x *= _gAben; return Math.Min(_deckel, x * familie);
    }

    // ---- Versuche, erkunden, weiterziehen (P225, P226, P231) ----------------------------------------------------------------------------------

    private double _verfassungTraining, _verfassungSonst, _energieAb, _erkundenAnteil, _heimUnter; private int _verletztHoechstens, _ruhetage, _zuSchwerAb; private double[] _ohnePlanB = null!; private double _zimmer, _leben;
    /// <summary>Noch ein Versuch (P225, Vorlage versuche_probe)?</summary>
    public Versuchsantwort NochEinVersuch(double verfassung, double energie, int verletzt, double zuSchwer, int tageUebrig, int tageVersuch, int tageHeim, Entscheiden.Zielgewicht ziel, bool umwegOderHaken = false) =>
        tageUebrig < _ruhetage + tageVersuch + tageHeim ? Versuchsantwort.KeineZeit : verfassung < (ziel == Entscheiden.Zielgewicht.Training ? _verfassungTraining : _verfassungSonst) ? Versuchsantwort.WillNichtMehr : energie < _energieAb || verletzt > _verletztHoechstens ? Versuchsantwort.KannNichtMehr : zuSchwer >= _zuSchwerAb && !umwegOderHaken ? Versuchsantwort.ZuSchwer : Versuchsantwort.Ja;
    /// <summary>Fährt er hin, obwohl er über die Linie zu wenig weiß (P225)?</summary>
    public bool FaehrtHin(double kosten, double erspartes, Entscheiden.Zielgewicht ziel, UInt128 w, bool planB, bool inDerGegend)
    {
        if (planB) return true; if (Hat(w, "vorsichtig") && !inDerGegend) return false; int i = Math.Max(0, (int)ziel - 1); if (!Hat(w, "abenteuerlustig")) i = Math.Max(0, i - 1); return kosten <= _ohnePlanB[i] * erspartes;
    }
    /// <summary>Lohnt sich vorher eine Reise nur zum Erkunden (P231)? Gibt das Geld für das ganze Ziel.</summary>
    public (double Budget, bool Erkunden) Budget(double expedition, double erkundung, bool weissGenug) => weissGenug || erkundung > _erkundenAnteil * expedition ? (expedition, false) : (expedition + erkundung, true);
    public bool HeimMitVerfassung(double v) => v < _heimUnter;
    /// <summary>Was ein Monat unterwegs kostet, mal den Lebenskosten des Landes (P226).</summary>
    public double UnterwegsImMonat(string land, int jahr) { int i = Math.Max(0, Array.FindLastIndex(_lebenJahre, j => j <= jahr)); return (_zimmer + _leben) * _lebenMal[_lebenLand.TryGetValue(land, out var st) ? st[i] : "arm"]; }
    private int[] _lebenJahre = null!; private Dictionary<string, double> _lebenMal = null!; private Dictionary<string, string[]> _lebenLand = null!;

    private void LiesRoute(Datenbestand d)
    {
        var r = d["route_aussuchen"]; var i = r.GetProperty("ideen"); var je = i.GetProperty("je_planung"); (_ideenSucher, _ideenMag, _ideenAndere, MerklisteHoechstens) = (I(je, "sucher"), I(je, "mag_neue_routen"), I(je, "andere"), I(i, "merkliste_hoechstens")); var g = r.GetProperty("gefallen"); (MalVorliebe, MalEigenschaft, MalErstes, MalFreund, MalIdee) = (Z(g, "vorliebe"), Z(g, "eigenschaft"), Z(g, "erstes"), Z(g, "freund"), Z(g, "eigene_idee_und_mag_neues"));
        var gr = d["wissen_lernen"].GetProperty("grau_hoechstens"); (_grauVorsichtig, _grauNormal, _grauMutig) = (Z(gr, "vorsichtig"), Z(gr, "normal"), Z(gr, "abenteuerlustig")); var nb = d["wissen_lernen"].GetProperty("nach_bildern_fragen"); BildSympathie = I(nb, "sympathie_ab"); BildPreis = I(d["wissen_lernen"].GetProperty("bild"), "preis_m");
        var p = D.GetProperty("route"); (_passt, SchonGemacht, BildVerdeckt, FreundVerdeckt, BergeGenau, KenntKleine, ProjektLuftAb) = (Paare(p.GetProperty("passt_nach_luft")), Z(p, "schon_gemacht_mal"), Z(p, "bild_verdeckt"), Z(p, "freund_verdeckt_mal"), I(p, "berge_genau"), Z(p, "kennt_kleine_berge"), Z(p, "projekt_luft_ab")); _hoeheBraucht = Paare(p.GetProperty("hoehe_braucht"));
        var x = D.GetProperty("gefahr"); (_grund, _jeKnapp, _knappUnter, _jeZuSchwer, _jeHoeheUeber5, _neu, _jeStufeGefahr, _winterDazu, _alleinDazu, _krieg, _hoeheDazu) = (Z(x, "grund"), Z(x, "je_punkt_knapp"), Z(x, "knapp_unter"), Z(x, "je_punkt_zu_schwer"), Z(x, "je_hoehe_ueber_5"), Z(x, "neu"), Z(x, "je_stufe_gefahr"), Z(x, "winter"), Z(x, "allein"), Z(x, "krieg"), Paare(x.GetProperty("hoehe")));
        var e = d["entscheiden_am_berg"]; var z = e.GetProperty("ziel"); _zielGrenze = new[] { Z(z, "training"), Z(z, "normal"), Z(z, "gross"), Z(z, "traum") }; var gg = e.GetProperty("grenze"); (_deckel, _gWag, _gVor, _gEhr, _gOhne, _gAben) = (Z(e, "deckel"), Z(gg, "waghalsig"), Z(gg, "vorsichtig"), Z(gg, "ehrgeizig"), Z(gg, "ohne_ehrgeiz"), Z(gg, "abenteuerlustig"));
        var v = d["versuche"]; (_verfassungTraining, _verfassungSonst, _energieAb, _verletztHoechstens, _ruhetage, _zuSchwerAb) = (Z(v.GetProperty("verfassung_ab"), "training"), Z(v.GetProperty("verfassung_ab"), "sonst"), Z(v, "energie_obergrenze_ab"), I(v, "verletzt_hoechstens"), I(v, "ruhetage"), I(v, "zu_schwer_ab")); var a = v.GetProperty("ohne_plan_b").GetProperty("anteil_erspartes"); _ohnePlanB = new[] { Z(a, "normal"), Z(a, "gross"), Z(a, "traum") }; _erkundenAnteil = Z(v.GetProperty("erkunden"), "hoechstens_anteil_expedition");
        var ll = d["lohn_und_leben"]; _lebenJahre = ll.GetProperty("jahre").EnumerateArray().Select(j => j.GetInt32()).ToArray(); _lebenMal = ll.GetProperty("stufen").EnumerateObject().Where(o => o.Value.ValueKind == JsonValueKind.Object).ToDictionary(o => o.Name, o => Z(o.Value, "leben")); _lebenLand = ll.GetProperty("laender").EnumerateObject().Where(o => o.Value.ValueKind == JsonValueKind.Array).ToDictionary(o => o.Name, o => o.Value.EnumerateArray().Select(e => e.GetString()!).ToArray());
        var w = d["weiterziehen"]; (_heimUnter, _zimmer, _leben) = (Z(w, "geht_heim_bei_verfassung_unter"), Z(w, "zimmer_m_im_monat"), Z(w, "food_und_lifestyle_sparsam")); var am = d["am_selben_berg"].GetProperty("ziel_geht_nicht_mehr"); _heimUnter = Math.Max(_heimUnter, Z(am, "sofort_heim_unter_verfassung"));
    }
    public int BildSympathie { get; private set; } public int BildPreis { get; private set; }

    // ---- Besseres Angebot (P227, Vorlage umplanen_probe) ------------------------------------------------------------------------------------

    private int _stufenGroesser, _wortHalbMonate; private double _verlustNormal, _verlustGross, _verlustTraum; private UInt128 _wortNurTraum;
    public Angebotsantwort Angebot(Entscheiden.Zielgewicht alt, Entscheiden.Zielgewicht neu, bool beidesGeht, double verlust, double erspartes, double kostenNeu, double darfAusgeben, bool zugesagt, UInt128 w, bool einemFreund = false)
    {
        if (beidesGeht) return Angebotsantwort.Beides; if (neu - alt < _stufenGroesser) return Angebotsantwort.BleibtNichtGroesser; double h = neu switch { Entscheiden.Zielgewicht.Normal => _verlustNormal, Entscheiden.Zielgewicht.Gross => _verlustGross, Entscheiden.Zielgewicht.Traum => _verlustTraum, _ => 0 }; if (verlust > h * erspartes || kostenNeu > darfAusgeben) return Angebotsantwort.BleibtZuTeuer;
        // Treue brechen es einem Freund gegenüber gar nicht (P297)
        return zugesagt && (w & _wortNurTraum) != 0 && (neu != Entscheiden.Zielgewicht.Traum || einemFreund && Hat(w, "treu")) ? Angebotsantwort.BleibtWortGegeben : Angebotsantwort.Wechselt;
    }
    /// <summary>Mehr als drei Monate vorher zählt ein gebrochenes Wort nur halb (P84).</summary>
    public double WortMal(int tageVorher) => tageVorher > _wortHalbMonate * 30.4 ? .5 : 1;

    // ---- Mitkommen (P149, P233, P235, P298) -------------------------------------------------------------------------------------------------

    public double VertrauenAb { get; private set; } public double FreundAb { get; private set; } public double TrainingLeichter { get; private set; } public int ZuSchwerAb { get; private set; } public int ZuLeichtAb { get; private set; } public int GefragtHoechstens { get; private set; } public int ExpeditionLeute { get; private set; } public int TourLeute { get; private set; } public double EigenesTeamSympathie { get; private set; } public double EngeFreunde { get; private set; }
    private double[] _lohnMal = null!, _gefahrPunkte = null!; private int _stufeKostet, _verkauft, _verkauftVorsichtig, _verkauftMutig, _hoechsteStufe;

    /// <summary>
    /// Wann einer Ja sagt (P298, Vorlage einladung_probe). Ein Grund reicht, bei mehreren zählt der, für den er am meisten in Kauf nimmt. Zeit, Geld und Gesundheit sind da schon geprüft.
    /// </summary>
    /// <param name="ziel">Großes Projekt oder Lebenstraum, wenn die Tour das für ihn ist, sonst Normal.</param>
    /// <param name="luft">Sein Können minus schwerste Stelle.</param>
    public (Neingrund Nein, Jagrund Grund, Entscheiden.Zielgewicht Gewicht) Antwort(Func<Entscheiden.Zielgewicht, double> grenze, bool magEs, double gefahr, double vertrauen, double sympathie, Entscheiden.Zielgewicht ziel, double luft, bool expedition, bool fuerGrossesZiel)
    {
        if (vertrauen < VertrauenAb) return (Neingrund.MagIhnNicht, Jagrund.Keiner, default); var gewicht = Entscheiden.Zielgewicht.Training; var grund = Jagrund.Keiner;
        if ((fuerGrossesZiel || luft <= TrainingLeichter) && !(expedition && !fuerGrossesZiel)) grund = Jagrund.Training; if (sympathie >= FreundAb) (grund, gewicht) = (Jagrund.Freund, Entscheiden.Zielgewicht.Normal); if (magEs) (grund, gewicht) = (Jagrund.Mag, Entscheiden.Zielgewicht.Normal); if (ziel >= Entscheiden.Zielgewicht.Gross) (grund, gewicht) = (Jagrund.Ziel, ziel);
        return grund == Jagrund.Keiner ? (luft >= ZuLeichtAb ? Neingrund.ZuLeicht : Neingrund.KeineLust, grund, gewicht) : gefahr <= grenze(gewicht) ? (Neingrund.Keiner, grund, gewicht) : (Neingrund.ZuGefaehrlich, grund, gewicht);
    }

    /// <summary>Was ein Pro verlangt, nichts, wenn er es für kein Geld macht (P233, Vorlage mitkommen_probe).</summary>
    /// <param name="lust">0 keine, 1 normale Tour, 2 großes Projekt, 3 Lebenstraum.</param>
    public int? Preis(double lohn, double monate, int lust, double gefahr, UInt128 w, bool brauchtGeld, bool familie)
    {
        double mal = Hat(w, "waghalsig") ? _gWag : Hat(w, "vorsichtig") ? _gVor : 1; int i = lust, s = 0; while (_gefahrPunkte[i] * mal < gefahr) { i++; s++; if (i > _hoechsteStufe) return null; }
        int darf = Hat(w, "vorsichtig") || Hat(w, "verantwortungsbewusst") && familie ? _verkauftVorsichtig : Hat(w, "waghalsig") || Hat(w, "verantwortungslos") ? _verkauftMutig : _verkauft; if (s > 0 && (!brauchtGeld || s > darf)) return null;
        return (int)Math.Round(_lohnMal[lust] * lohn * monate + s * _stufeKostet * lohn);
    }
    /// <summary>Er tut so, als hätte er eine Stufe weniger Lust.</summary>
    public int? Forderung(double lohn, double monate, int lust, double gefahr, UInt128 w, bool brauchtGeld, bool familie)
    {
        if (Preis(lohn, monate, lust, gefahr, w, brauchtGeld, familie) is not { } echt) return null; int tut = Math.Max(0, lust - (lust == 3 ? 2 : 1)); return echt + (int)Math.Round((_lohnMal[tut] - _lohnMal[lust]) * lohn * monate);
    }

    // ---- Absagen (P247, Vorlage absagen_probe) ------------------------------------------------------------------------------------------------

    private double _abMonatslohn, _abJahreslohn; private int _trotzdemAb, _stur, _ungeduldig, _traumPunkt, _vorsichtig;
    /// <summary>Es fehlt etwas, und kein Ersatz hilft. Fährt er trotzdem, weil sonst zu viel eigenes Geld weg wäre?</summary>
    public bool FaehrtTrotzdem(double weg, double monatslohn, UInt128 w, bool lebenstraum)
    {
        double m = weg / Math.Max(1, monatslohn); int s = m < _abMonatslohn ? 0 : m <= _abJahreslohn ? 1 : 2; return s > 0 && s + (Hat(w, "stur") ? _stur : 0) + (Hat(w, "ungeduldig") ? _ungeduldig : 0) + (lebenstraum ? _traumPunkt : 0) + (Hat(w, "vorsichtig") ? _vorsichtig : 0) >= _trotzdemAb;
    }

    // ---- Selbst organisieren (P241, Vorlage organisieren_probe) ---------------------------------------------------------------------------------

    private int _grenzeJahre; private double _jeSchritt, _fuehrungKlein, _fuehrungBelagerung; private double _denkbarDazu; private UInt128 _fuerSelbst, _fuerMit;
    public double NoetigeFuehrung(bool expedition, bool belagerung, UInt128 w) => (belagerung ? _fuehrungBelagerung : expedition ? _fuehrungKlein : 0) + (expedition ? (Hat(w, "unsicher") ? 1 : 0) - (Hat(w, "selbstsicher") ? 1 : 0) - (Hat(w, "geborener anführer") ? 1 : 0) : 0);
    /// <summary>Wie viele Jahre es dauert, es zählt, was am längsten dauert.</summary>
    public double Jahre(double kosten, double gespart, double spartImJahr, int schritte, int traut) => Math.Max(spartImJahr > 0 ? Math.Max(0, kosten - gespart) / spartImJahr : kosten <= gespart ? 0 : 99, Math.Max(0, schritte - traut) * _jeSchritt);
    /// <param name="selbst">Jahre oder nichts, wenn er es nicht organisieren kann oder so nicht für möglich hält.</param>
    public Zielweg Weg(double? selbst, double? mit, UInt128 w, bool eigeneRoute, bool fuehrungKnapp)
    {
        bool s = selbst <= _grenzeJahre, m = mit <= _grenzeJahre; if (s && m) { int p = Zahl(w & _fuerSelbst) + (eigeneRoute ? 1 : 0) - Zahl(w & _fuerMit) - (fuehrungKnapp ? 1 : 0); return p > 0 || p == 0 && selbst <= mit ? Zielweg.Selbst : Zielweg.Mitgehen; } return s ? Zielweg.Selbst : m ? Zielweg.Mitgehen : Zielweg.InPosition;
    }
    /// <summary>So viel höher als das, was schon jemand geschafft hat, kann man denken (P195, P242).</summary>
    public double Denkbar(double hoechster) => hoechster + _denkbarDazu;

    private void LiesMitkommen(Datenbestand d)
    {
        var e = d["einladung"]; VertrauenAb = Z(e, "vertrauen_ab"); FreundAb = Z(e.GetProperty("gruende").GetProperty("freund"), "sympathie_ab"); TrainingLeichter = Z(e.GetProperty("gruende").GetProperty("training"), "hoechstens_leichter"); var m = D.GetProperty("mitkommen"); (ZuSchwerAb, ZuLeichtAb, GefragtHoechstens, ExpeditionLeute, TourLeute, EngeFreunde) = (I(m, "zu_schwer_ab"), I(m, "zu_leicht_ab"), I(m, "gefragt_hoechstens"), I(m, "expedition_leute"), I(m, "tour_leute"), Z(m, "kennt_sich_sympathie_eng"));
        var k = d["mitkommen"]; var p = k.GetProperty("pro"); var l = p.GetProperty("lohn_mal"); var g = p.GetProperty("gefahr_punkte"); string[] lust = { "keine", "normal", "gross", "traum" }; _lohnMal = lust.Select(n => Z(l, n)).ToArray(); _gefahrPunkte = lust.Select(n => Z(g, n)).ToArray(); _stufeKostet = I(p, "stufe_kostet_monatsloehne"); _hoechsteStufe = Array.IndexOf(lust, p.GetProperty("hoechste_verkaufte_stufe").GetString());
        var v = p.GetProperty("verkauft_stufen"); (_verkauft, _verkauftVorsichtig, _verkauftMutig) = (I(v, "sonst"), I(v, "vorsichtig"), I(v, "waghalsig")); EigenesTeamSympathie = Z(k.GetProperty("eigenes_team"), "freund_ab_sympathie");
        var a = d["absagen"]; (_abMonatslohn, _abJahreslohn, _trotzdemAb) = (Z(a.GetProperty("stufen"), "1"), Z(a.GetProperty("stufen"), "2"), I(a, "faehrt_trotzdem_ab")); var q = a.GetProperty("punkte"); (_stur, _ungeduldig, _traumPunkt, _vorsichtig) = (I(q, "stur"), I(q, "ungeduldig"), I(q, "lebenstraum"), I(q, "vorsichtig"));
        var u = d["umplanen"].GetProperty("angebot"); var h = u.GetProperty("verlust_hoechstens"); (_stufenGroesser, _verlustNormal, _verlustGross, _verlustTraum, _wortHalbMonate) = (I(u, "stufen_groesser"), Z(h, "normal"), Z(h, "gross"), Z(h, "traum"), I(u, "wort_halb_ab_monaten")); _wortNurTraum = Woerter(u.GetProperty("wort_brechen_nur_fuer_traum"));
        var o = d["organisieren"]; (_grenzeJahre, _jeSchritt) = (I(o, "grenze_jahre"), Z(o, "je_fehlender_schritt_jahre")); var f = o.GetProperty("fuehrung_noetig"); (_fuehrungKlein, _fuehrungBelagerung) = (Z(f, "kleine Expedition"), Z(f, "Belagerung")); var b = o.GetProperty("beides_geht"); (_fuerSelbst, _fuerMit) = (Woerter(b.GetProperty("selbst")), Woerter(b.GetProperty("mit"))); var al = o.GetProperty("alpinstil_block"); _denkbarDazu = Z(al, "denkbar_bis_hoeher_als_hoechster");
    }
}
