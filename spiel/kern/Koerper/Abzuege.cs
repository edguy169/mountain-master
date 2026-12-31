using System.Text.Json;

namespace MountainMaster.Kern;

// Was die Zustände kosten und was man damit noch kann (Kapitel "Die Zustände und was sie kosten", P322)
public sealed partial class Koerperregeln
{
    /// <summary>Punkte je Zustand und Stufe, null wo es die Stufe nicht gibt.</summary>
    private double[]?[][] _punkte = null!;
    private readonly record struct Weg(Kann Kann, double Zeit);
    private Weg[]?[] _gehen = null!, _klettertMit = null!;
    private Stufe[] _benommenAb = null!, _kaumAb = null!;
    private bool[] _keinAbseilen = null!, _schienbar = null!;
    private string?[] _koerperteil = null!;
    private double _dauerAbWert, _herzHoechstens;

    internal double TaubAb => _taubAb;

    private void LiesZustaende(JsonElement d)
    {
        _punkte = new double[]?[Arten][];
        for (int i = 0; i < Arten; i++) _punkte[i] = new double[]?[4];
        foreach (var z in d.GetProperty("zustaende").EnumerateObject().Where(z => z.Name != "_"))
        {
            int s = 0;
            foreach (var x in z.Value.EnumerateArray()) _punkte[(int)Enum.Parse<Zustandsart>(z.Name)][s++] = x.ValueKind == JsonValueKind.Null ? null : Punkte(x);
        }
        // Schlaganfall und Herzinfarkt wirken am Berg wie ein schweres Hirnödem (P65)
        foreach (var z in new[] { Zustandsart.Schlaganfall, Zustandsart.Herzinfarkt }) _punkte[(int)z][3] = _punkte[(int)Zustandsart.Hirnoedem][2];
        // Durchfall und Husten kosten nur Erholung, die Lungenentzündung Ausdauer
        var lunge = new double[F]; lunge[(int)Faehigkeit.Ausdauer] = _lungeAusdauer;
        _punkte[(int)Zustandsart.Lungenentzuendung][2] = lunge;

        Stufe[] Ab(string name)
        {
            var a = new Stufe[Arten];
            foreach (var p in d.GetProperty(name).EnumerateObject()) a[(int)Enum.Parse<Zustandsart>(p.Name)] = Enum.Parse<Stufe>(p.Value.GetString()!);
            return a;
        }
        _benommenAb = Ab("benommen_ab"); _kaumAb = Ab("kaum_ansprechbar_ab");
        var f = d.GetProperty("fortkommen");
        Weg[]?[] Wege(string name)
        {
            var a = new Weg[]?[Arten];
            foreach (var p in f.GetProperty(name).EnumerateObject())
                a[(int)Enum.Parse<Zustandsart>(p.Name)] = p.Value.EnumerateArray().Select(x => x.ValueKind == JsonValueKind.Number ? new Weg(Kann.Selbst, x.GetDouble()) : new Weg(x.GetString() == "nein" ? Kann.GehtNicht : Kann.NurGestuetzt, 1)).ToArray();
            return a;
        }
        _gehen = Wege("gehen"); _klettertMit = Wege("klettern");
        _keinAbseilen = Menge(f.GetProperty("abseilen_nein_wegen")); _schienbar = Menge(f.GetProperty("schienen"));
        var b = d.GetProperty("dauerschaden");
        _dauerAbWert = b.GetProperty("fels_und_eis_zaehlen_ab_wert").GetDouble(); _herzHoechstens = b.GetProperty("herz_ausdauer_hoechstens").GetDouble();
        _koerperteil = new string?[Arten];
        foreach (var p in b.GetProperty("koerperteil").EnumerateObject()) _koerperteil[(int)Enum.Parse<Zustandsart>(p.Name)] = p.Value.GetString();
    }

    private static bool[] Menge(JsonElement liste)
    {
        var a = new bool[Arten];
        foreach (var x in liste.EnumerateArray()) a[(int)Enum.Parse<Zustandsart>(x.GetString()!)] = true;
        return a;
    }

    /// <summary>Gibt es diesen Zustand in dieser Stufe?</summary>
    public bool Gibt(Zustandsart z, Stufe s) => s != Stufe.Keine && _punkte[(int)z][(int)s - 1] is not null;

    /// <summary>Verletzungen gegen Krankheit und Kälte. Nur gegen Verletzungen helfen Schmerztabletten, und nur bei ihnen droht ein Rückfall.</summary>
    internal static bool IstVerletzung(Zustandsart z) => z <= Zustandsart.Blitz;

    internal Stufe StufeVon(Koerper k, Zustandsart z) => z switch
    {
        Zustandsart.Unterkuehlung => StufeAb(_unterkuehltAb, k.Unterkuehlung),
        Zustandsart.Hoehenkrankheit => StufeAb(_krankAb, k.Hoehenkrankheit),
        Zustandsart.Hunger => StufeAb(_hungerAb, k.Hunger),
        Zustandsart.Durst => StufeAb(_durstAb, k.Durst),
        Zustandsart.Hitze => HitzeStufe(k),
        _ => Finde(k, z)?.Stufe ?? Stufe.Keine,
    };

    private double SchmerzMal(Koerper k) => 1 - _schmerz[Math.Min(k.Schmerztabletten, _schmerz.Length - 1)];

    internal double Abzug(Koerper k, Faehigkeit f, double feldwert)
    {
        int i = (int)f;
        double s = 0;
        foreach (var l in k._leiden)
            if (_punkte[(int)l.Art][(int)l.Stufe - 1] is { } p && p[i] > 0) s += p[i] * l.Rest * (IstVerletzung(l.Art) ? SchmerzMal(k) : 1);
        void Dazu(Zustandsart z) { var st = StufeVon(k, z); if (st != Stufe.Keine && _punkte[(int)z][(int)st - 1] is { } p) s += p[i]; }
        if (k.Unterkuehlung > 0) Dazu(Zustandsart.Unterkuehlung);
        if (k.Durst > 0) Dazu(Zustandsart.Durst);
        if (k.HitzeTage > 0) Dazu(Zustandsart.Hitze);
        if (StufeAb(_krankAb, k.Hoehenkrankheit) is var h and not Stufe.Keine) s += _krankKostet[(int)h - 1][i];
        if (k.Hunger > 0) for (int j = _hungerPunkteAb.Length - 1; j >= 0; j--) if (k.Hunger >= _hungerPunkteAb[j]) { s += _hungerPunkte[j][i]; break; }
        if (k._dauer.Count > 0 && (f is not (Faehigkeit.Fels or Faehigkeit.Eis) || feldwert >= _dauerAbWert)) s += DauerAbzug(k, i);
        // Mehr als das Alter oder ein Herzschaden zulässt, geht nicht
        if (f == Faehigkeit.Ausdauer && k.Herzschaden) s = Math.Max(s, k.Wer[f] - _herzHoechstens);
        if (k.Alt > 0)
        {
            // ANNAHME: Lange steile Wände und kleine Tritte sind Fels und Eis ab Wert 5, dieselbe Grenze wie bei verlorenen Zehen und Fingern (P121)
            var hoechstens = f switch { Faehigkeit.Kraft => _alterKraft, Faehigkeit.Ausdauer => _alterAusdauer, Faehigkeit.Fels when feldwert >= _dauerAbWert => _alterWand, Faehigkeit.Eis when feldwert >= _dauerAbWert => _alterTritt, _ => null };
            if (hoechstens is not null) s = Math.Max(s, k.Wer[f] - hoechstens[k.Alt + DauerJahre(k)]);
        }
        // Wer lange nichts getan hat, dem fehlt Form (P62). Sie kommt zu allem anderen dazu, nur in der Karriere (FIX-9)
        if (k.FormFehlt is { } form && i < form.Length) s += form[i];
        return s;
    }

    /// <summary>Mehrere Dauerschäden zählen zusammen, am selben Körperteil nur der größte.</summary>
    private double DauerAbzug(Koerper k, int f)
    {
        double s = 0;
        for (int a = 0; a < k._dauer.Count; a++)
        {
            double p = DauerPunkte(k._dauer[a], f);
            bool groesster = p > 0;
            for (int b = 0; b < k._dauer.Count && groesster; b++)
                if (b != a && _koerperteil[(int)k._dauer[b].Art] == _koerperteil[(int)k._dauer[a].Art])
                {
                    double q = DauerPunkte(k._dauer[b], f);
                    if (q > p || (q == p && b < a)) groesster = false;
                }
            if (groesster) s += p;
        }
        return s;
    }

    private double DauerPunkte(Dauerschaden d, int f) => _punkte[(int)d.Art][(int)d.Stufe - 1]![f];

    /// <summary>Was die Höhe beim Klettern abzieht (Kapitel "In der Höhe"). Bis 6.000 m nichts.</summary>
    public double HoehenAbzug(Koerper k, double hoehe, bool flasche)
    {
        if (hoehe <= _abzugAb) return 0;
        double koennen = k.Koennen(Faehigkeit.Hoehe), vorM = _abzugAb, vor = 0, s = 0;
        for (int i = 0; i < _hoehenAbzugM.Length; i++)
        {
            double y = _hoehenAbzug[i][koennen];
            if (hoehe <= _hoehenAbzugM[i]) { s = vor + (y - vor) * (hoehe - vorM) / (_hoehenAbzugM[i] - vorM); vorM = double.NaN; break; }
            (vorM, vor, s) = (_hoehenAbzugM[i], y, y);
        }
        s += _nichtAngepasst * Math.Max(0, Math.Min(hoehe, _angepasstBis) - k.Anpassung) / 1000;
        return flasche ? s * _abzugFlasche : s;
    }

    internal double Stellenabzug(Koerper k, double hoehe, bool flasche) =>
        _energieAbzug[GefuehlteEnergie(k)] * k.Merkmale.Reserven + HoehenAbzug(k, hoehe, flasche) + (k.Verfassung < _schlechterUnter ? _schlechter : 0);

    internal bool Benommen(Koerper k) => AbStufe(k, _benommenAb);

    // Bei null Energie bleibt man erst sitzen und wird dann bewusstlos. Wann, sagt das Konzept nicht. Annahme: wenn er dabei mindestens mittel auskühlt.
    internal bool KaumAnsprechbar(Koerper k) => AbStufe(k, _kaumAb) || (k.Energie <= 0 && k.Unterkuehlung >= _unterkuehltAb[1]);

    private bool AbStufe(Koerper k, Stufe[] ab)
    {
        foreach (var l in k._leiden) if (ab[(int)l.Art] is var s and not Stufe.Keine && l.Stufe >= s) return true;
        return Ueber(Zustandsart.Unterkuehlung) || Ueber(Zustandsart.Hitze);
        bool Ueber(Zustandsart z) => ab[(int)z] is var s and not Stufe.Keine && StufeVon(k, z) >= s;
    }

    /// <summary>Kann er gehen oder klettern, und wie viel langsamer (P322)? Mehrere Faktoren werden malgenommen, geht nicht gilt immer.</summary>
    internal Fortkommen Fortkommen(Koerper k, bool klettern)
    {
        if (k.Tot || KaumAnsprechbar(k) || k.Energie <= 0) return new(Kann.GehtNicht, 1);
        var kann = Benommen(k) ? klettern ? Kann.GehtNicht : Kann.NurGestuetzt : Kann.Selbst;
        double zeit = k.Verfassung < _zoegertUnter ? _zoegertZeit : 1, schmerz = SchmerzMal(k);
        foreach (var l in k._leiden)
        {
            if ((klettern ? _klettertMit : _gehen)[(int)l.Art] is not { } wege) continue;
            var w = wege[Wirkt(l) - 1];
            if (w.Kann > kann) kann = w.Kann;
            zeit *= 1 + (w.Zeit - 1) * l.Rest * (IstVerletzung(l.Art) ? schmerz : 1);
        }
        return new(kann, zeit);
    }

    /// <summary>Geschient zählt es fürs Gehen und Klettern eine Stufe leichter (P326).</summary>
    private static int Wirkt(Leiden l) => l.Geschient ? Math.Max(1, (int)l.Stufe - 1) : (int)l.Stufe;

    internal bool KannAbseilen(Koerper k)
    {
        if (k.Tot || k.Energie <= 0 || Benommen(k) || KaumAnsprechbar(k)) return false;
        foreach (var l in k._leiden) if (_keinAbseilen[(int)l.Art] && _klettertMit[(int)l.Art]![Wirkt(l) - 1].Kann == Kann.GehtNicht) return false;
        return true;
    }

    internal bool WillHinunter(Koerper k)
    {
        if (HatOedem(k) || StufeVon(k, Zustandsart.Unterkuehlung) >= Stufe.Schwer) return true;
        foreach (var l in k._leiden) if (l.Stufe >= Stufe.Schwer && (IstVerletzung(l.Art) || l.Art is Zustandsart.ErfroreneFinger or Zustandsart.ErfroreneZehen && !k.FrostUnbemerkt || l.Art is Zustandsart.Schlaganfall or Zustandsart.Herzinfarkt)) return true;
        return false;
    }
}
