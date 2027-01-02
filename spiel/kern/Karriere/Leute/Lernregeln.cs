using System.Text.Json;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Karriere.Leute;

/// <summary>Wie man lernt und wie die Form nachlässt (P55, P56, P57, P62). Reine Rechnung, für den Spieler und alle anderen gleich.</summary>
public sealed partial class Leuteregeln
{
    private double[] _noetig = null!, _talent = null!;
    private double _haupt, _verwandt, _bremseAb, _bremse;
    private (double Bis, double Mal)[] _passung = null!;
    public double PunkteJeTrainingstag { get; private set; }
    private readonly double[] _daheim = Enumerable.Repeat(0.0, Begriffe.AnzahlFaehigkeiten).ToArray();
    private int[] _eisMonate = null!;

    // Form, in der Reihenfolge Fels, Eis, Ausdauer, Kraft wie in Faehigkeit
    private readonly double[] _rostet = new double[4], _hoechstensWeg = new double[4];
    private double _zurueckMal;
    public int TourHaelt { get; private set; }
    /// <summary>So viele Tage hält ein ganzer Trainingstag die Form in dieser einen Fähigkeit.</summary>
    public double TrainingHaelt { get; private set; }

    /// <summary>Was jemand im Jahr tut, dem das Klettern so viel bedeutet: Trainingstage und Bergtage (P145, P267).</summary>
    private readonly double[] _trainingImJahr = new double[3], _bergtageImJahr = new double[3], _schwerer = new double[3];
    private readonly double[] _teile = new double[Begriffe.AnzahlFaehigkeiten], _jeBergtag = new double[Begriffe.AnzahlFaehigkeiten], _hoechstensSchwer = new double[Begriffe.AnzahlFaehigkeiten];

    // Gesundheit
    public double SchlaganfallTot { get; private set; } public double LagerhoeheMal { get; private set; } public double TrauertAb { get; private set; } public double EngAb { get; private set; }
    private Tabelle _sterben = null!; private double _frauenMal, _infarktMal, _schlagMal, _aelterJe, _aelterHoechstens;
    /// <summary>Trauer, die im Monat vergeht, nach Charakter, und was eine Tour dazu tut (P54).</summary>
    public double TrauerMonat { get; private set; } public double TrauerVerschlossen { get; private set; } public double TrauerGesellig { get; private set; } public double TrauerEhrgeizig { get; private set; } public double TrauerNachTour { get; private set; } public double TrauerNachProjekt { get; private set; } public double TrauerHoechstens { get; private set; }

    private void LiesLernen(Karriereregeln r)
    {
        static double Z(JsonElement e, string n) => e.GetProperty(n).GetDouble();
        static double[] Zahlen(JsonElement e) => e.EnumerateArray().Select(x => x.GetDouble()).ToArray();
        static void Je(JsonElement e, double[] l) { foreach (var p in e.EnumerateObject()) l[(int)Enum.Parse<Faehigkeit>(p.Name)] = p.Value.GetDouble(); }
        LiesAlltag();
        var d = D.GetProperty("lernen");
        (_noetig, _talent, _haupt, _verwandt, _bremseAb, _bremse) = (Zahlen(d.GetProperty("noetig")), Zahlen(d.GetProperty("talent")), Z(d, "hauptfeld"), Z(d, "verwandt"), Z(d, "bremse_ab"), Z(d, "bremse_je_punkt"));
        _passung = d.GetProperty("passung").EnumerateArray().Select(x => (x[0].GetDouble(), x[1].GetDouble())).ToArray();
        PunkteJeTrainingstag = Z(d, "training_punkte_am_tag");
        _daheim[(int)Faehigkeit.Ausdauer] = _daheim[(int)Faehigkeit.Kraft] = 10;
        Je(d.GetProperty("daheim_hoechstens"), _daheim);
        _eisMonate = d.GetProperty("eis_monate").EnumerateArray().Select(x => x.GetInt32()).ToArray();

        var f = D.GetProperty("form");
        Je(f.GetProperty("je_monat"), _rostet); Je(f.GetProperty("hoechstens"), _hoechstensWeg);
        (_zurueckMal, TourHaelt, TrainingHaelt) = (Z(f, "zurueck_mal"), (int)Z(f, "tour_haelt_tage"), Z(f, "tour_haelt_tage") * 2 / Z(f, "trainingstage_im_monat_fuer_zwei"));

        var a = D.GetProperty("alltag"); var berg = r.Daten["bedeutung_des_kletterns"].GetProperty("bedeutung").GetProperty("bergtage_im_jahr");
        foreach (var b in Enum.GetValues<Bedeutung>())
        {
            _trainingImJahr[(int)b] = Z(a.GetProperty("training_im_jahr"), b.ToString()); _schwerer[(int)b] = Z(a.GetProperty("schwerer_als_koennen"), b.ToString());
            _bergtageImJahr[(int)b] = Z(berg, b switch { Bedeutung.Hobby => "hobby", Bedeutung.SehrWichtig => "sehr_wichtig", _ => "lebensinhalt" });
        }
        Je(a.GetProperty("teile"), _teile); Je(a.GetProperty("hoechstens_schwer"), _hoechstensSchwer);
        var stunden = new double[Begriffe.AnzahlFaehigkeiten]; Je(a.GetProperty("stunden_je_bergtag"), stunden); Je(a.GetProperty("punkte_je_stunde"), _jeBergtag);
        for (int i = 0; i < stunden.Length; i++) _jeBergtag[i] *= stunden[i];

        var g = D.GetProperty("gesundheit");
        (SchlaganfallTot, LagerhoeheMal, TrauertAb, EngAb) = (Z(g, "schlaganfall_am_berg_tot"), Z(g, "lager_hoehe_mal"), Z(g, "trauert_ab_sympathie"), Z(g, "eng_ab"));
        var s = r.Daten["altern"];
        _sterben = new Tabelle(s.GetProperty("chance_im_jahr"));
        (_frauenMal, _infarktMal, _schlagMal, _aelterJe, _aelterHoechstens) = (Z(s, "frauen_mal"), Z(s.GetProperty("vorerkrankung_mal"), "Herzinfarkt"), Z(s.GetProperty("vorerkrankung_mal"), "Schlaganfall"), Z(s, "dauerschaden_macht_aelter_jahre"), Z(s, "dauerschaden_hoechstens_jahre"));
        var t = r.Daten["verfassung"].GetProperty("trauer");
        (TrauerHoechstens, TrauerMonat, TrauerVerschlossen, TrauerGesellig, TrauerEhrgeizig, TrauerNachTour) = (Z(t, "hoechstens"), Z(t, "im_monat"), Z(t, "verschlossen_in_ruhe"), Z(t, "gesellig_mit_freund"), Z(t, "ehrgeizig_oder_abenteuerlustig"), Z(t, "nach_tour")); TrauerNachProjekt = Z(t, "nach_grossem_projekt");
    }

    // ---- Lernen ------------------------------------------------------------------------------------------------------------------------------------

    /// <summary>Wie viel von der Zeit hängen bleibt, wenn es so viel schwerer oder leichter war als das eigene Können.</summary>
    public double Passung(double schwererAlsKoennen) { foreach (var (bis, mal) in _passung) if (schwererAlsKoennen <= bis) return mal; return _passung[^1].Mal; }

    /// <summary>So viele Lernpunkte braucht es von diesem Wert zum nächsten.</summary>
    public double Noetig(double koennen) => _noetig[Math.Clamp((int)(koennen + 1e-9), 1, 9) - 1];

    /// <summary>Talent mal Schwerpunkt mal Bremse bei diesem Können.</summary>
    public double Tempo(Talentstufe t, Schwerpunkt s, Faehigkeit f, double koennen) =>
        _talent[(int)t] * (Hoechstwerte.Hauptfeld(s).Contains(f) ? _haupt : Verwandt(s, f) ? _verwandt : 1) * (koennen <= _bremseAb ? 1 : 1 - _bremse * (koennen - _bremseAb));

    /// <summary>Die Spalte Verwandt aus der Tabelle der Schwerpunkte.</summary>
    public static bool Verwandt(Schwerpunkt s, Faehigkeit f) => s switch
    {
        Schwerpunkt.Allrounder => f is not (Faehigkeit.Kraft or Faehigkeit.Hoehe),
        Schwerpunkt.FelsBigWall => f is Faehigkeit.Nerven or Faehigkeit.Risiko or Faehigkeit.Ueberleben or Faehigkeit.Ausdauer,
        Schwerpunkt.EisMixed => f is Faehigkeit.Ueberleben or Faehigkeit.Nerven or Faehigkeit.Kraft,
        Schwerpunkt.Hoehe => f is Faehigkeit.Nerven or Faehigkeit.Ueberleben or Faehigkeit.Risiko,
        Schwerpunkt.AusdauerTempo => f is Faehigkeit.Orientierung or Faehigkeit.Risiko or Faehigkeit.Kraft,
        Schwerpunkt.UeberlebenEntdecken => f is Faehigkeit.Nerven or Faehigkeit.Ausdauer or Faehigkeit.Fuehrung,
        _ => f is Faehigkeit.Nerven or Faehigkeit.Orientierung or Faehigkeit.Ueberleben,
    };

    /// <summary>
    /// Rechnet Lernpunkte in Können um. Unterwegs ändern sich Passung und Bremse mit dem Können, deshalb geht es in Zehntelschritten.
    /// </summary>
    /// <param name="schwere">null heißt immer passend schwer, wie beim Training.</param>
    /// <param name="grenze">Höher geht es nicht, durch Talent oder weil man dort nicht mehr lernt.</param>
    /// <param name="mal">Zum Beispiel die Hälfte bis 14, je Wert, den man gerade hat.</param>
    public double Lerne(double koennen, double punkte, double? schwere, double grenze, Talentstufe t, Schwerpunkt s, Faehigkeit f, Func<double, double>? mal = null)
    {
        double v = koennen;
        while (punkte > 1e-9 && v < grenze - 1e-9)
        {
            double faktor = Tempo(t, s, f, v) * (schwere is { } x ? Passung(x - v) : 1) * (mal?.Invoke(v) ?? 1);
            if (faktor <= 0) break;
            double bis = Math.Min(grenze, Math.Floor(v * 10 + 1e-6) / 10 + .1), noetig = _noetig[Math.Clamp((int)(v + 1e-9), 1, 9) - 1], kostet = (bis - v) * noetig / faktor;
            if (kostet > punkte) { v += punkte * faktor / noetig; break; }
            punkte -= kostet; v = bis;
        }
        return v;
    }

    /// <summary>Bis zu diesem Wert lernt man das zuhause, 0 heißt gar nicht. Eis gibt es daheim nur im Winter (P56).</summary>
    public double Daheim(Faehigkeit f, int monat) => f == Faehigkeit.Eis && Array.IndexOf(_eisMonate, monat) < 0 ? 0 : _daheim[(int)f];
    public double DaheimImWinter(Faehigkeit f) => _daheim[(int)f];

    public double TrainingstageImJahr(Bedeutung b) => _trainingImJahr[(int)b];
    public double TrainingImJahr(Bedeutung b, Faehigkeit f) => _trainingImJahr[(int)b] * _teile[(int)f] * PunkteJeTrainingstag;
    public double BergtageImJahr(Bedeutung b) => _bergtageImJahr[(int)b];
    public double PunkteJeBergtag(Faehigkeit f) => _jeBergtag[(int)f];
    /// <summary>Wer ernst macht, sucht sich Stellen, die etwas schwerer sind, als er kann.</summary>
    public double Suchtschwere(Bedeutung b, Faehigkeit f, double koennen) => Math.Min(_hoechstensSchwer[(int)f], koennen + _schwerer[(int)b]);

    // ---- Form (P62) --------------------------------------------------------------------------------------------------------------------------------

    private const double TageImMonat = 365.25 / 12;
    internal double Fehlt(Form f, int i, int tag)
    {
        double x = f.Fehlt; int haelt = Math.Max(f.Am, f.Haelt);
        if (tag <= haelt) return Math.Max(0, x - (tag - f.Am) * _zurueckMal * _rostet[i] / TageImMonat);
        x = Math.Max(0, x - (haelt - f.Am) * _zurueckMal * _rostet[i] / TageImMonat);
        return Math.Max(x, Math.Min(_hoechstensWeg[i], x + (tag - haelt) * _rostet[i] / TageImMonat));
    }

    // ---- Sterben im Alter (P299) ---------------------------------------------------------------------------------------------------------------------

    /// <summary>Chance, in diesem Lebensjahr eines natürlichen Todes zu sterben.</summary>
    public double Sterbechance(double alter, bool frau, bool infarkt, bool schlaganfall, int dauerschaeden)
    {
        if (alter < 40) return 0;
        double c = _sterben[alter + Math.Min(_aelterHoechstens, _aelterJe * dauerschaeden)] * (frau ? _frauenMal : 1);
        return Math.Min(1, c * (infarkt ? _infarktMal : 1) * (schlaganfall ? _schlagMal : 1));
    }
}
