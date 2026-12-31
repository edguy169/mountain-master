using System.Text.Json;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern;

// Anpassung, Höhenkrankheit und Ödem (P64). Es zählt immer die gelernte Fähigkeit Höhe, die Krankheit macht nicht noch anfälliger.
public sealed partial class Koerperregeln
{
    private Tabelle _luecke = null!, _grenze = null!, _vertraegt = null!, _oedemChance = null!;
    private double _nurOben, _untenM, _untenAnteil, _glueckVon, _glueckBis, _glueckMeist, _glueckVoll, _glueckNull, _krankJe1000, _gesundJeTag, _oedemTod, _oedemTiefer, _restM, _restChance, _restLuecke, _restEnergie, _flascheAb, _zoneM, _zoneChance, _zoneSofort;
    private int _restDinge;
    private double[] _krankAb = null!;
    private double[][] _krankKostet = null!;

    private double _anmarschVon;
    private int _anmarschTage;

    private void LiesHoehe(JsonElement d)
    {
        _anmarschVon = d.GetProperty("anmarsch").GetProperty("von_m").GetDouble(); _anmarschTage = d.GetProperty("anmarsch").GetProperty("tage").GetInt32();
        double Z(string n) => d.GetProperty(n).GetDouble();
        _luecke = new Tabelle(d.GetProperty("luecke_je_woche")); _grenze = new Tabelle(d.GetProperty("grenze_m")); _vertraegt = new Tabelle(d.GetProperty("vertraegt_m")); _oedemChance = new Tabelle(d.GetProperty("oedem_je_tag"));
        _nurOben = Z("nur_am_tag_oben_mal");
        _untenM = d.GetProperty("unten_verloren").GetProperty("unter_m").GetDouble(); _untenAnteil = d.GetProperty("unten_verloren").GetProperty("anteil_je_woche").GetDouble();
        var g = d.GetProperty("glueck");
        _glueckVon = g.GetProperty("von").GetDouble(); _glueckBis = g.GetProperty("bis").GetDouble(); _glueckMeist = g.GetProperty("meistens").GetDouble();
        _glueckVoll = g.GetProperty("voll_bis_koennen").GetDouble(); _glueckNull = g.GetProperty("null_ab_koennen").GetDouble();
        _krankJe1000 = Z("krank_je_1000_m"); _gesundJeTag = Z("gesund_hoechstens_je_tag"); _krankAb = Jahreswerte.Zahlen(d.GetProperty("krank_ab"));
        _krankKostet = d.GetProperty("krank_kostet").EnumerateArray().Select(Punkte).ToArray();
        _oedemTod = Z("oedem_tod_je_tag"); _oedemTiefer = Z("oedem_gerettet_tiefer_m"); _flascheAb = Z("flasche_halbiert_luecke_ueber_m");
        var zone = d.GetProperty("todeszone"); _zoneM = zone.GetProperty("ueber_m").GetDouble(); _zoneChance = zone.GetProperty("je_tag").GetDouble(); _zoneSofort = zone.GetProperty("zu_schnell").GetDouble();
        var r = d.GetProperty("kleiner_rest");
        _restM = r.GetProperty("ueber_m").GetDouble(); _restDinge = r.GetProperty("mindestens").GetInt32(); _restChance = r.GetProperty("je_tag").GetDouble(); _restLuecke = r.GetProperty("luecke_m").GetDouble(); _restEnergie = r.GetProperty("energie_unter").GetDouble();
    }

    /// <summary>Meistens 1, bis Höhe 5 zwischen 0,75 und 1,35, danach mit jedem Punkt enger, mit 10 immer 1.</summary>
    public double ZieheHoehenGlueck(int koennen, Zufall r)
    {
        double b = koennen > _glueckVoll ? Math.Max(0, (_glueckNull - koennen) / (_glueckNull - _glueckVoll)) : 1;
        return 1 + (r.Triangular(_glueckVon, _glueckBis, _glueckMeist) - 1) * b;
    }

    /// <summary>So viel höher als seine Anpassung verträgt er.</summary>
    public double Vertraegt(Koerper k) => _vertraegt[k.Wer[Faehigkeit.Hoehe]];

    /// <summary>Wie hoch er nach diesem Tag angepasst ist, ohne etwas zu verändern.</summary>
    /// <remarks>Das Glück der Tour zählt auch hier. Wer es schlecht verträgt, passt sich um denselben Teil langsamer an.</remarks>
    public double AnpassungNach(Koerper k, double schlaf, double hoch) => AnpassungNach(k, k.Anpassung, schlaf, hoch);

    private double AnpassungNach(Koerper k, double a, double schlaf, double hoch)
    {
        int h = k.Wer[Faehigkeit.Hoehe];
        double d = 1 - Math.Pow(1 - _luecke[h], 1.0 / 7), g = _grenze[h];
        d *= 2 - k.HoehenGlueck;
        if (schlaf > a) a += Math.Min(g, schlaf) > a ? d * (Math.Min(g, schlaf) - a) : 0;
        else if (hoch > a) a += _nurOben * d * Math.Max(0, Math.Min(g, hoch) - a);
        if (schlaf < _untenM) a -= (a - _beginnM) * _untenAnteil / 7;
        return a;
    }
    private const double _beginnM = 2500;
    /// <summary>Darunter braucht sich keiner an die Höhe zu gewöhnen.</summary>
    public const double BeginnM = _beginnM;

    /// <summary>
    /// Um so viel ändert sich die Höhenkrankheit an einem Tag, wenn er hier schläft und auf <paramref name="anpassung"/> angepasst ist. Unter null wird er gesund.
    /// Mit Flasche zählt der Teil der Lücke über 6.000 m nur halb.
    /// </summary>
    public double KrankAenderung(Koerper k, double schlaf, double anpassung, bool flasche)
    {
        double luecke = schlaf - anpassung;
        if (flasche && luecke > 0) luecke -= Math.Max(0, schlaf - Math.Max(anpassung, _flascheAb)) / 2;
        return Math.Max(-_gesundJeTag, _krankJe1000 * (luecke * k.HoehenGlueck - Vertraegt(k)) / 1000);
    }

    /// <summary>Ab hier hat er Kopfweh.</summary>
    public double KopfwehAb => _krankAb[0];
    /// <summary>Ab hier ist ihm übel und schwindlig, dann muss er hinunter.</summary>
    public double UebelAb => _krankAb[1];
    // ANNAHME: Vorsichtshalber plant er für einen, der die Höhe etwas schlechter verträgt als üblich
    private const double PlanGlueck = 1.2;
    /// <summary>Eine Nacht weiter gerechnet, ohne etwas zu verändern: so gut wäre er dann angepasst und so krank. Sein Glück mit der Höhe kennt er vorher nicht, deshalb rechnet er vorsichtig (EICHEN-C).</summary>
    public (double Anpassung, double Krank) NachNacht(Koerper k, double anpassung, double krank, double schlaf)
    {
        double gl = k.HoehenGlueck; k.HoehenGlueck = PlanGlueck; try { double a = AnpassungNach(k, anpassung, schlaf, schlaf); return (a, Math.Clamp(krank + KrankAenderung(k, schlaf, a, false), 0, 100)); } finally { k.HoehenGlueck = gl; }
    }

    /// <summary>Wie höhenkrank er wäre, wenn er so viele Nächte in dieser Höhe bleibt, ohne etwas zu verändern. Damit rechnet er, bevor er oben auf besseres Wetter wartet (P170).</summary>
    public Stufe KrankNach(Koerper k, double schlaf, int naechte, bool flasche)
    {
        double a = k.Anpassung, krank = k.Hoehenkrankheit; for (int i = 0; i < naechte; i++) { a = AnpassungNach(k, a, schlaf, schlaf); krank = Math.Clamp(krank + KrankAenderung(k, schlaf, a, flasche), 0, 100); } return StufeAb(_krankAb, krank);
    }

    /// <summary>
    /// So hoch ist er angepasst, wenn er nach einem normalen Anmarsch am Ausgangspunkt der Tour steht (P323, P64). Zählt mit seinem Glück der Tour. Unter 2.500 m sind es 2.500 m wie bei jedem.
    /// </summary>
    public double NachAnmarsch(Koerper k, double ausgangspunktM)
    {
        double a = _beginnM;
        if (ausgangspunktM <= a) return a;
        for (int i = 1; i <= _anmarschTage; i++)
        {
            double schlaf = ausgangspunktM <= _anmarschVon ? ausgangspunktM : _anmarschVon + (ausgangspunktM - _anmarschVon) * Math.Min(1, i / (_anmarschTage - 1.0));
            a = AnpassungNach(k, a, schlaf, schlaf);
        }
        return a;
    }

    private void PasseAn(Koerper k, double schlaf, double hoch, double anteilFlasche, List<Koerpermeldung>? m)
    {
        if (!Hat(k, Zustandsart.Durchfall)) k.Anpassung = AnpassungNach(k, schlaf, hoch);        // Mit Durchfall steht sie still (P65)
        var vor = StufeAb(_krankAb, k.Hoehenkrankheit);
        k.Hoehenkrankheit = Math.Min(100, Math.Max(0, k.Hoehenkrankheit + (1 - anteilFlasche) * KrankAenderung(k, schlaf, k.Anpassung, false) + anteilFlasche * KrankAenderung(k, schlaf, k.Anpassung, true)));
        var s = StufeAb(_krankAb, k.Hoehenkrankheit);
        if (s > vor) m?.Add(new(k.Wer.Nummer, Koerperereignis.Hoehenkrank, Zustandsart.Hoehenkrankheit, s));
    }

    // ---- Ödem -----------------------------------------------------------------------------------------------------------------------------

    /// <summary>Hat er gerade ein Ödem, das ihn umbringen kann?</summary>
    public static bool HatOedem(Koerper k) => k.OedemHoehe > 0;

    /// <summary>Chance auf ein Ödem an diesem Tag, wenn er hier schläft. Ohne zu würfeln.</summary>
    public double OedemChance(Koerper k, in Tageslage t)
    {
        if (HatOedem(k)) return 0;
        double p = k.Hoehenkrankheit >= _krankAb[2] ? _oedemChance[k.Hoehenkrankheit] : 0;
        if (t.Schlafhoehe > _restM)
        {
            int dinge = (t.Schlafhoehe - k.Anpassung > _restLuecke ? 1 : 0) + (k.Energie < _restEnergie ? 1 : 0) + (k.Unterkuehlung >= _unterkuehltAb[1] ? 1 : 0)
                + (Hat(k, Zustandsart.Hoehenhusten) || Hat(k, Zustandsart.Lungenentzuendung) ? 1 : 0) + (t.Wasser ? 0 : 1);
            if (dinge >= _restDinge) p = 1 - (1 - p) * (1 - _restChance);
        }
        if (t.Schlafhoehe > _zoneM) p = 1 - (1 - p) * (1 - _zoneChance);          // in der Todeszone auch ohne dass etwas schiefläuft (EICHEN-H)
        return p;
    }

    /// <summary>Chance, an diesem Tag am Ödem zu sterben, wenn er oben bleibt. Stunden mit Flasche oder Medizin zählen nicht.</summary>
    public double OedemTod(Koerper k) => HatOedem(k) ? 1 - Math.Pow(1 - _oedemTod, Math.Max(0, 24 - k.OedemAufgehalten) / 24) : 0;

    private void Oedem(Koerper k, in Tageslage t, Zufall r, List<Koerpermeldung>? m)
    {
        PruefeRettung(k, t.Schlafhoehe, m);
        if (HatOedem(k))
        {
            if (k.OedemAufgehalten >= 24) return;
            var l = Finde(k, Zustandsart.Lungenoedem) ?? Finde(k, Zustandsart.Hirnoedem)!;
            if (l.Stufe < Stufe.SehrSchwer) { l.Stufe = Stufe.SehrSchwer; l.Heiltage = _heiltage[3]; m?.Add(new(k.Wer.Nummer, Koerperereignis.Schlimmer, l.Art, l.Stufe)); }
            l.Rest = 1;
            if (r.Random() < OedemTod(k)) Stirbt(k, Todesursache.Oedem, m);
            return;
        }
        double p = OedemChance(k, t);
        if (p <= 0 || r.Random() >= p) return;
        var art = r.Random() < .5 ? Zustandsart.Lungenoedem : Zustandsart.Hirnoedem;
        k.OedemHoehe = Math.Max(1, t.Schlafhoehe);
        Setze(k, art, Stufe.Schwer, _heiltage[2]);
        m?.Add(new(k.Wer.Nummer, Koerperereignis.Oedem, art, Stufe.Schwer));
        // In der Todeszone geht es manchmal so schnell, dass niemand ihn mehr hinunterbringt (EICHEN-H, ANNAHME)
        if (t.Schlafhoehe > _zoneM && r.Random() < _zoneSofort) Stirbt(k, Todesursache.Oedem, m);
    }

    /// <summary>Wer 1.000 m tiefer ist, ist gerettet. Was es gekostet hat, heilt dann wie anderes auch.</summary>
    private void PruefeRettung(Koerper k, double hoehe, List<Koerpermeldung>? m)
    {
        if (!HatOedem(k) || hoehe > k.OedemHoehe - _oedemTiefer) return;
        k.OedemHoehe = 0;
        m?.Add(new(k.Wer.Nummer, Koerperereignis.OedemVorbei));
    }
}
