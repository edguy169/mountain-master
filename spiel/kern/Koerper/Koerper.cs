using System.Text.Json.Nodes;

namespace MountainMaster.Kern;

/// <summary>
/// Der Körper eines Kletterers, nur der Stand von jetzt (P63 bis P65, P322). Alles am Berg fragt hier, wie viel schlechter und langsamer jemand gerade ist.
/// Verändert wird er nur von <see cref="Koerperregeln"/>.
/// </summary>
public sealed partial class Koerper
{
    /// <summary>Wem er gehört. Die gelernten Werte stehen dort und ändern sich hier nie.</summary>
    public Kletterer Wer { get; }
    internal Koerperregeln Regeln { get; }
    internal Koerpermerkmale Merkmale { get; }

    /// <summary>Kondition im Moment, 0 bis <see cref="Obergrenze"/>.</summary>
    public double Energie { get; internal set; } = 100;
    /// <summary>So voll kann die Energie noch werden. Sinkt durch die Auszehrung (P60), nie unter 30.</summary>
    public double Obergrenze { get; internal set; } = 100;
    /// <summary>Reserve für den Kopf, 0 bis 100. Was sie sinken lässt (P54), kommt mit den Entscheidungen am Berg.</summary>
    public double Verfassung { get => _verfassung; set => _verfassung = Math.Clamp(value, 0, 100); }
    private double _verfassung = 100;

    /// <summary>Fehlende Tagesrationen.</summary>
    public double Hunger { get; internal set; }
    /// <summary>Tage ohne Wasser.</summary>
    public double Durst { get; internal set; }
    /// <summary>Heiße Tage hintereinander, ab 35 und ab 40 Grad.</summary>
    public int HitzeTage { get; internal set; }
    public int StarkeHitzeTage { get; internal set; }

    /// <summary>Unterkühlung von 0 bis 100 (P63).</summary>
    public double Unterkuehlung { get; internal set; }
    /// <summary>Stunden, die er schon bei 100 ist. Nach drei stirbt er.</summary>
    public double StundenBei100 { get; internal set; }
    /// <summary>Frostpunkte der Füße (P63).</summary>
    public double FrostFuesse { get; internal set; }
    /// <summary>Frostpunkte der Hände (P63), bei verlorenem Handschuh die der nackten Hand.</summary>
    public double FrostHaende { get; internal set; }
    /// <summary>Wie nass er ist, 0 trocken bis 1 (P338). Zählen tut es erst, wenn er durchnässt ist.</summary>
    public double Naesse { get; internal set; }
    /// <summary>Völlig durchnässt, dann zählt die Kälte doppelt. Bleibt so, bis er wieder ganz trocken ist.</summary>
    public bool Durchnaesst { get; internal set; }
    /// <summary>Handschuh verloren, bis er Ersatz hat.</summary>
    public bool HandschuhWeg { get; set; }
    /// <summary>Seine letzte Tour ist gescheitert (P297). Gilt bis zur nächsten, die klappt.</summary>
    public bool NachScheitern { get; set; }
    /// <summary>Seine Schneebrille ist weg, bis zum Ende der Tour (P65, P125).</summary>
    public bool BrilleWeg { get; set; }
    /// <summary>Er ist erfroren und weiß es noch nicht, weil er nichts spürt.</summary>
    public bool FrostUnbemerkt { get; internal set; }

    /// <summary>Auf diese Höhe ist er angepasst, in Metern (P64).</summary>
    public double Anpassung { get; internal set; } = 2500;
    /// <summary>Höhenkrankheit von 0 bis 100 (P64).</summary>
    public double Hoehenkrankheit { get; internal set; }
    /// <summary>In dieser Höhe hat ihn das Ödem erwischt, 0 wenn er keins hat. Gerettet ist er 1.000 m tiefer.</summary>
    public double OedemHoehe { get; internal set; }
    /// <summary>So viele Stunden halten Flasche oder Medizin das Ödem heute auf.</summary>
    internal double OedemAufgehalten { get; set; }
    /// <summary>Glück der Tour bei der Höhe und bei der Kälte, einmal je Tour gezogen.</summary>
    public double HoehenGlueck { get; internal set; } = 1;
    public double FrostGlueck { get; internal set; } = 1;
    /// <summary>Tage über 5.000 m hintereinander, für den Höhenhusten.</summary>
    internal double TageOben { get; set; }
    /// <summary>Tage unter 4.500 m hintereinander, dann geht der Husten weg.</summary>
    internal double TageUnten { get; set; }

    /// <summary>Verletzungen und Krankheiten, die heilen müssen.</summary>
    public IReadOnlyList<Leiden> Leiden => _leiden;
    internal readonly List<Leiden> _leiden = new();
    /// <summary>Was von Verletzungen für immer blieb. Der Verschleiß steht am Kletterer selbst und zählt genauso.</summary>
    public IReadOnlyList<Dauerschaden> Dauerschaeden => _dauer;
    internal int DauerZahl => _dauer.Count + Wer.Verschleiss.Count;
    internal Dauerschaden Dauer(int i) => i < _dauer.Count ? _dauer[i] : Wer.Verschleiss[i - _dauer.Count];
    internal readonly List<Dauerschaden> _dauer = new();
    /// <summary>Hatte er schon einen Schlaganfall, ist Höhe für immer gefährlich (P210).</summary>
    public bool HatteSchlaganfall { get; set; }
    /// <summary>Ein Herzschaden bleibt, die Ausdauer kommt nur noch auf 7,5.</summary>
    public bool Herzschaden { get; internal set; }

    /// <summary>Tabletten seit dem letzten Schlaf.</summary>
    public int Aufputschmittel { get; internal set; }
    public int Schmerztabletten { get; internal set; }

    /// <summary>Atmet er gerade aus der Flasche?</summary>
    public bool Flasche { get; set; }
    /// <summary>Was in seinen Flaschen ist. Ist sie leer, geht <see cref="Flasche"/> von selbst aus.</summary>
    public Sauerstoff Sauerstoff { get; } = new();

    public bool Tot => Ursache != Todesursache.Keine;
    public Todesursache Ursache { get; internal set; }

    /// <summary>Alter in Jahren, sobald es zählen kann (über 32), sonst 0. Kraft, Ausdauer und die Spitze in Fels und Eis lassen dann nach.</summary>
    internal int Alt { get; set; }

    // Was nur über einen Tag oder eine Rast läuft
    internal double RastStunden { get; set; }
    internal double HoechsterHeute { get; set; }
    internal double HitzeStunden { get; set; }
    internal double StarkeHitzeStunden { get; set; }
    internal double BlendStunden { get; set; }
    internal double KletterStunden { get; set; }
    internal double Ueber8000 { get; set; }
    /// <summary>Anteil der letzten Nacht mit Sauerstoff aus der Flasche, 0 bis 1.</summary>
    internal double SchliefMitFlasche { get; set; }
    internal bool WarErschoepft { get; set; }
    /// <summary>Heute nichts gegessen, dann hilft eine Rast weniger.</summary>
    public bool OhneEssen { get; set; }
    /// <summary>Anteil der Zeit, die ein Verletzter schon festsitzt, bei 1 stirbt er (Tabelle bei P178).</summary>
    public double Durchgehalten { get; internal set; }

    public Koerper(Kletterer wer, Koerperregeln regeln)
    {
        Wer = wer;
        Regeln = regeln;
        Merkmale = regeln.MerkmaleVon(wer);
    }

    // ---- Spielstand: nur der Stand von jetzt, und nur, was vom gesunden Körper abweicht --------------------------------------------------

    private IEnumerable<(string Name, double Grund, Func<double> Hole, Action<double> Setze)> Zahlen()
    {
        yield return ("energie", 100, () => Energie, v => Energie = v);
        yield return ("grenze", 100, () => Obergrenze, v => Obergrenze = v);
        yield return ("kopf", 100, () => Verfassung, v => Verfassung = v);
        yield return ("hunger", 0, () => Hunger, v => Hunger = v);
        yield return ("durst", 0, () => Durst, v => Durst = v);
        yield return ("hitze", 0, () => HitzeTage, v => HitzeTage = (int)v);
        yield return ("hitze40", 0, () => StarkeHitzeTage, v => StarkeHitzeTage = (int)v);
        yield return ("kalt", 0, () => Unterkuehlung, v => Unterkuehlung = v);
        yield return ("kalt100", 0, () => StundenBei100, v => StundenBei100 = v);
        yield return ("fuesse", 0, () => FrostFuesse, v => FrostFuesse = v);
        yield return ("haende", 0, () => FrostHaende, v => FrostHaende = v);
        yield return ("naesse", 0, () => Naesse, v => Naesse = v);
        yield return ("durchnaesst", 0, () => Durchnaesst ? 1 : 0, v => Durchnaesst = v != 0);
        yield return ("brille_weg", 0, () => BrilleWeg ? 1 : 0, v => BrilleWeg = v != 0);
        yield return ("handschuh_weg", 0, () => HandschuhWeg ? 1 : 0, v => HandschuhWeg = v != 0);
        yield return ("gescheitert", 0, () => NachScheitern ? 1 : 0, v => NachScheitern = v != 0);
        yield return ("frost_unbemerkt", 0, () => FrostUnbemerkt ? 1 : 0, v => FrostUnbemerkt = v != 0);
        yield return ("angepasst", 2500, () => Anpassung, v => Anpassung = v);
        yield return ("krank", 0, () => Hoehenkrankheit, v => Hoehenkrankheit = v);
        yield return ("oedem_m", 0, () => OedemHoehe, v => OedemHoehe = v);
        yield return ("oedem_halt", 0, () => OedemAufgehalten, v => OedemAufgehalten = v);
        yield return ("glueck_hoehe", 1, () => HoehenGlueck, v => HoehenGlueck = v);
        yield return ("glueck_frost", 1, () => FrostGlueck, v => FrostGlueck = v);
        yield return ("tage_oben", 0, () => TageOben, v => TageOben = v);
        yield return ("tage_unten", 0, () => TageUnten, v => TageUnten = v);
        yield return ("schlaganfall", 0, () => HatteSchlaganfall ? 1 : 0, v => HatteSchlaganfall = v != 0);
        yield return ("herz", 0, () => Herzschaden ? 1 : 0, v => Herzschaden = v != 0);
        yield return ("aufputsch", 0, () => Aufputschmittel, v => Aufputschmittel = (int)v);
        yield return ("schmerz", 0, () => Schmerztabletten, v => Schmerztabletten = (int)v);
        yield return ("flasche", 0, () => Flasche ? 1 : 0, v => Flasche = v != 0);
        yield return ("tot", 0, () => (int)Ursache, v => Ursache = Enum.IsDefined((Todesursache)(byte)v) ? (Todesursache)(byte)v : throw new FormatException("tot"));
        yield return ("alt", 0, () => Alt, v => Alt = (int)v);
        yield return ("rast", 0, () => RastStunden, v => RastStunden = v);
        yield return ("hoch", 0, () => HoechsterHeute, v => HoechsterHeute = v);
        yield return ("heiss_h", 0, () => HitzeStunden, v => HitzeStunden = v);
        yield return ("heiss40_h", 0, () => StarkeHitzeStunden, v => StarkeHitzeStunden = v);
        yield return ("blend_h", 0, () => BlendStunden, v => BlendStunden = v);
        yield return ("kletter_h", 0, () => KletterStunden, v => KletterStunden = v);
        yield return ("ueber_8000_h", 0, () => Ueber8000, v => Ueber8000 = v);
        yield return ("schlief_flasche", 0, () => SchliefMitFlasche, v => SchliefMitFlasche = v);
        yield return ("erschoepft", 0, () => WarErschoepft ? 1 : 0, v => WarErschoepft = v != 0);
        yield return ("ohne_essen", 0, () => OhneEssen ? 1 : 0, v => OhneEssen = v != 0);
        yield return ("haelt_durch", 0, () => Durchgehalten, v => Durchgehalten = v);
    }

    public JsonObject Speichern()
    {
        var o = new JsonObject();
        foreach (var (name, grund, hole, _) in Zahlen()) if (hole() != grund) o[name] = hole();
        if (Sauerstoff.Teile.Count > 0) { var l = new JsonArray(); foreach (double t in Sauerstoff.Teile) l.Add((JsonNode)t); o["flaschen"] = l; }
        if (_leiden.Count > 0)
        {
            var l = new JsonArray();
            foreach (var x in _leiden)
                l.Add((JsonNode)new JsonArray(x.Art.ToString(), (int)x.Stufe, x.Rest, x.Heiltage, x.Tage, (x.Geschient ? 1 : 0) + (x.Verbunden ? 2 : 0) + (x.Entzuendet ? 4 : 0) + (x.Geprueft ? 8 : 0), x.Behandler, x.Krankenhaustage));
            o["leiden"] = l;
        }
        if (_dauer.Count > 0) { var l = new JsonArray(); foreach (var d in _dauer) l.Add((JsonNode)new JsonArray(d.Art.ToString(), (int)d.Stufe)); o["dauer"] = l; }
        if (FormFehlt is { } form) o["form"] = new JsonArray(form.Select(x => (JsonNode?)Math.Round(x, 4)).ToArray());
        return o;
    }

    public static Koerper Laden(JsonObject o, Kletterer wer, Koerperregeln regeln)
    {
        var k = new Koerper(wer, regeln);
        foreach (var (name, _, _, setze) in k.Zahlen()) if (o[name] is JsonNode n) setze(n.GetValue<double>());
        if (o["form"] is JsonArray fo) k.FormFehlt = fo.Select(x => x!.GetValue<double>()).ToArray();
        if (o["flaschen"] is JsonArray f) foreach (var t in f) k.Sauerstoff.Lade(t!.GetValue<double>());
        if (o["leiden"] is JsonArray l)
            foreach (var x in l)
            {
                int m = x![5]!.GetValue<int>();
                k._leiden.Add(new Leiden { Art = Enum.Parse<Zustandsart>(x[0]!.GetValue<string>()), Stufe = (Stufe)x[1]!.GetValue<int>(), Rest = x[2]!.GetValue<double>(), Heiltage = x[3]!.GetValue<double>(), Tage = x[4]!.GetValue<double>(), Geschient = (m & 1) != 0, Verbunden = (m & 2) != 0, Entzuendet = (m & 4) != 0, Geprueft = (m & 8) != 0, Behandler = x[6]!.GetValue<double>(), Krankenhaustage = x[7]!.GetValue<int>() });
            }
        if (o["dauer"] is JsonArray d) foreach (var x in d) k._dauer.Add(new Dauerschaden(Enum.Parse<Zustandsart>(x![0]!.GetValue<string>()), (Stufe)x[1]!.GetValue<int>()));
        return k;
    }
}
