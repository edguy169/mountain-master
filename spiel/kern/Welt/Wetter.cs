using System.Text.Json;

namespace MountainMaster.Kern.Welt;

public enum Phase : byte { Gut, Schlecht, Sturm }

/// <summary>Windstufen in der Reihenfolge von daten/wetter.json.</summary>
public enum Windstufe : byte { Windstill, Leicht, Kraeftig, Sturm, Orkan }

/// <summary>Das Wetter von acht Stunden an einem Ort und in einer Höhe. Schritt 0 geht bis 8 Uhr, 1 bis 16 Uhr, 2 bis Mitternacht.</summary>
public readonly record struct Wetterschritt(double Grad, int WindKmh, Windstufe Wind, double Gefuehlt, int RegenMm, int SchneeCm, bool Gewitter, bool Nebel, Phase Phase, byte NassVon = 0, byte NassBis = 8, bool Bewoelkt = false)
{
    /// <summary>Ein Schauer: Es regnet oder schneit nicht die ganzen acht Stunden, nur von <see cref="NassVon"/> bis <see cref="NassBis"/>, gezählt ab Beginn des Schritts (B5).</summary>
    public bool Kurz => NassBis - NassVon < 8;
    /// <summary>Dasselbe Wetter zu dieser Uhrzeit. Vor und nach einem Schauer ist es trocken. Die Gefahr durch Blitze bleibt acht Stunden.</summary>
    public Wetterschritt Zur(double stunde) { if (!Kurz) return this; double h = stunde - Math.Floor(stunde / 8) * 8; return h >= NassVon && h < NassBis ? this : this with { RegenMm = 0, SchneeCm = 0, NassVon = 0, NassBis = 8 }; }
    /// <summary>Nebel, Regen, Schneefall oder Sturm nehmen die Sicht (P104, P303).</summary>
    public bool SchlechteSicht => Nebel || SchneeCm > 0 || RegenMm > 0 || Wind >= Windstufe.Sturm;
}

/// <summary>Eine gute oder schlechte Phase einer Großwetterlage. Beginn und Ende in Tagen seit dem Start der Welt.</summary>
public readonly record struct Wetterphase(double Von, double Bis, Phase Art, double Staerke, double Grad);

/// <summary>Eine Wetterzone aus daten/wetter.json.</summary>
public sealed record Wetterzone(string Id, string Lage, double Breite, double[] FensterTage, double[] Niederschlag, double[] Sturm, double[] Wind)
{
    /// <summary>So viel mehr schneit es hier je Monat, als das grobe Messraster zeigt (EICHEN-D und EICHEN-G, Annapurna nach Putkonen 2004).</summary>
    public double[] SchneeMal { get; init; } = Enumerable.Repeat(1.0, 12).ToArray();
    /// <summary>Ausgleich, damit im Monat so viel Schnee fällt wie vor den großen Schneefällen (LAWINEN L2).</summary>
    public double SchneefallMal { get; init; } = 1;
    /// <summary>Für diese Höhe gilt der Niederschlag der Zone, 0 wenn er nicht von der Höhe abhängt (EICHEN-I, werkzeug/wetter_chelsa.py).</summary>
    public double HoeheBezug { get; init; }
    /// <summary>Gemessene Monatswerte am Boden, null wo die übliche Rechnung passt (FIX-W).</summary>
    public Bodenwerte? Boden { get; init; }
    /// <summary>Im Monsun, je Monat: wie oft es auch in guten Phasen nachmittags oder abends leicht schneit und wie viel weniger dafür sonst auf einmal fällt, damit die Menge im Monat bleibt (W2). null, wo es keinen gibt.</summary>
    public (double[] Chance, double[] MengeMal)? Monsun { get; init; }
}

/// <summary>Gemessene Temperatur je Monat auf einigen Höhen, von unten nach oben. TagNachtMal: Am Pol geht die Sonne nicht jeden Tag auf und unter, dort gibt es kaum einen Unterschied.</summary>
public sealed record Bodenwerte(double[] Hoehen, double[][] Grad, double TagNachtMal);

/// <summary>
/// Das Wetter der Welt (S1.3, P302). Es hängt nur an der Welt (Saat) und am Datum, wird also nie gespeichert und kommt beim Neuladen wieder genauso heraus.
/// Gegenstück zu verfahren/spiel/wetter.py. Die Phasen einer Großwetterlage werden einmal erzeugt und bei Bedarf verlängert, danach wird nur nachgeschlagen,
/// ein Tag im Jahr 2020 kostet deshalb so viel wie einer im Jahr 1963.
/// </summary>
public sealed class Wetter
{
    /// <summary>Der erste Tag der Welt. Von hier an zählen die Tage, egal in welchem Jahr eine Tour spielt.</summary>
    public static readonly DateOnly Weltbeginn = new(1963, 1, 1);

    public long Saat { get; }
    private readonly Dictionary<string, Wetterzone> _zonen;
    private readonly Dictionary<string, string> _zoneAmBerg;
    private readonly Dictionary<string, Lage> _lagen = new(StringComparer.Ordinal);
    private readonly System.Collections.Concurrent.ConcurrentDictionary<(double Breite, int Tag), (double, double)?> _hell = new();

    // Zahlen aus daten/wetter.json
    private readonly double _pGrund, _pNiederschlag, _pSturm, _sturmMal;
    private readonly (double Breite, double Mittel, double Hub)[] _auf5500;
    private readonly double _je1000, _guteGrad, _schlechteGrad, _zufallPhase, _tagNachtTief, _tagNachtHoch, _tagNachtMal, _bodenUebergang;
    private readonly (double Von, double Bis)[] _windMal;
    private readonly double _windZufall;
    private readonly double[] _windAb;
    private readonly double _nassSturm, _nassGrund, _nassMal, _schneeUnter;
    private readonly (double Von, double Bis) _cmNormal, _cmSturm;
    /// <summary>Über rund 2.500 m nimmt der Niederschlag wieder ab (daten/wetter.json, niederschlag, hoehenfaktor).</summary>
    private readonly (double Hoehe, double Mal)[] _hoehenfaktor;
    private double Hoehenfaktor(double h)
    {
        var t = _hoehenfaktor; if (h <= t[0].Hoehe) return t[0].Mal;
        for (int i = 1; i < t.Length; i++) if (h <= t[i].Hoehe) return t[i - 1].Mal + (t[i].Mal - t[i - 1].Mal) * (h - t[i - 1].Hoehe) / (t[i].Hoehe - t[i - 1].Hoehe);
        return t[^1].Mal;
    }
    // Wenige große Schneefälle statt jeden zweiten Tag ein bisschen (LAWINEN L2): je Stärke der Phase, wie viel fällt und mit welcher Chance es überhaupt schneit
    private readonly double[] _fallBis; private readonly (double[] Menge, double[] Chance) _fallSchlecht, _fallSturm;
    private readonly double _monsunLeicht, _schauerAnteil, _tropenBis; private readonly int _schauerVon, _schauerBis; private readonly bool[] _sommer = new bool[12];
    private readonly double _nullGrad, _blitzGut, _blitzSchlecht, _nebel, _dunkelGrad;

    private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Datenbestand, Wetter> _vorbilder = new();
    /// <summary>Das Wetter einer Welt. Die Gegenden und Berge aus der Datei werden nur beim ersten Mal gelesen, danach teilen sie sich alle Welten, denn ferne Touren bauen ständig neue (WM-E).</summary>
    public static Wetter Aus(Datenbestand daten, long saat) => new(daten["wetter"], saat, _vorbilder.GetValue(daten, d => new Wetter(d["wetter"], 0)));

    public Wetter(JsonElement daten, long saat) : this(daten, saat, null) { }
    private Wetter(JsonElement daten, long saat, Wetter? vorbild)
    {
        Saat = saat; _daten = daten;
        static (double, double) Paar(JsonElement e) => (e[0].GetDouble(), e[1].GetDouble());
        var ph = daten.GetProperty("phasen");
        var an = ph.GetProperty("anteil_schlecht");
        _pGrund = an.GetProperty("grund").GetDouble(); _pNiederschlag = an.GetProperty("niederschlag").GetDouble(); _pSturm = an.GetProperty("sturm").GetDouble();
        _sturmMal = ph.GetProperty("sturmphase_anteil_mal").GetDouble();
        var t = daten.GetProperty("temperatur");
        _auf5500 = t.GetProperty("auf_5500_m").EnumerateArray().Select(e => (e[0].GetDouble(), e[1].GetDouble(), e[2].GetDouble())).ToArray();
        _je1000 = t.GetProperty("je_1000_m").GetDouble(); _guteGrad = t.GetProperty("gute_phase").GetDouble(); _schlechteGrad = t.GetProperty("schlechte_phase").GetDouble();
        _zufallPhase = t.GetProperty("zufall_je_phase").GetDouble(); var lw = t.GetProperty("luftwechsel"); _luftMonsun = lw.GetProperty("monsun").GetDouble(); _vollerMonsun = lw.GetProperty("voller_monsun_ab_chance").GetDouble(); _luftTropen = lw.GetProperty("tropen").GetDouble(); _bodenUebergang = t.TryGetProperty("boden_uebergang_m", out var ueber) ? ueber.GetDouble() : 1000;
        var tn = t.GetProperty("tag_nacht");
        _tagNachtTief = tn.GetProperty("bis_2000_m").GetDouble(); _tagNachtHoch = tn.GetProperty("ab_4000_m").GetDouble(); _tagNachtMal = tn.GetProperty("bei_schlechtem_wetter_mal").GetDouble();
        var w = daten.GetProperty("wind_kmh");
        _windMal = new[] { Paar(w.GetProperty("gut")), Paar(w.GetProperty("schlecht")), Paar(w.GetProperty("sturm")) };
        _windZufall = w.GetProperty("zufall_je_schritt").GetDouble();
        _windAb = daten.GetProperty("windstufen_kmh").EnumerateObject().Select(p => p.Value.GetDouble()).ToArray();
        var n = daten.GetProperty("niederschlag");
        _nassSturm = n.GetProperty("in_der_sturmphase").GetDouble(); _hoehenfaktor = n.GetProperty("hoehenfaktor").EnumerateArray().Select(e => (e[0].GetDouble(), e[1].GetDouble())).ToArray(); _schneeUnter = n.GetProperty("schnee_unter_grad").GetDouble();
        _nassGrund = n.GetProperty("chance_je_schritt").GetProperty("grund").GetDouble(); _nassMal = n.GetProperty("chance_je_schritt").GetProperty("niederschlag").GetDouble();
        _cmNormal = Paar(n.GetProperty("cm_schnee").GetProperty("normal")); _cmSturm = Paar(n.GetProperty("cm_schnee").GetProperty("sturm"));
        var fall = n.GetProperty("schneefall"); double[] Fall(string art, string was) => fall.GetProperty(art).GetProperty(was).EnumerateArray().Select(e => e.GetDouble()).ToArray();
        _fallBis = fall.GetProperty("staerke_bis").EnumerateArray().Select(e => e.GetDouble()).ToArray(); _fallSchlecht = (Fall("schlecht", "menge_mal"), Fall("schlecht", "chance_mal")); _fallSturm = (Fall("sturm", "menge_mal"), Fall("sturm", "chance_mal"));
        _monsunLeicht = n.GetProperty("monsun_leicht").GetDouble(); var sch = n.GetProperty("schauer"); _schauerAnteil = sch.GetProperty("anteil").GetDouble(); _tropenBis = sch.GetProperty("tropen_bis_grad").GetDouble(); (_schauerVon, _schauerBis) = (sch.GetProperty("stunden")[0].GetInt32(), sch.GetProperty("stunden")[1].GetInt32()); foreach (var e in sch.GetProperty("sommer_monate").EnumerateArray()) _sommer[e.GetInt32() - 1] = true;
        var g = daten.GetProperty("gewitter");
        _nullGrad = g.GetProperty("null_grad_grenze_mindestens_m").GetDouble(); _blitzGut = g.GetProperty("gut").GetDouble(); _blitzSchlecht = g.GetProperty("schlecht").GetDouble();
        _nebel = daten.GetProperty("nebel_chance_bei_schlechtem_wetter_ohne_niederschlag").GetDouble();
        _dunkelGrad = daten.GetProperty("licht").GetProperty("dunkel_wenn_sonne_unter_horizont_grad").GetDouble();

        if (vorbild is null) _wuerfe = new Wurfsatz?[Wuerfeplaetze]; else { var teil = vorbild._geteilt; if (teil is null || teil.Item1 != saat) vorbild._geteilt = teil = Tuple.Create(saat, new Wurfsatz?[Wuerfeplaetze]); _wuerfe = teil.Item2; }
        (_zonen, _zoneAmBerg) = vorbild is null ? (new(StringComparer.Ordinal), new(StringComparer.Ordinal)) : (vorbild._zonen, vorbild._zoneAmBerg);
        if (vorbild is not null) { foreach (var l in vorbild._lagen) _lagen.Add(l.Key, l.Value.Fuer(this)); return; }
        foreach (var p in daten.GetProperty("zonen").EnumerateObject())
        {
            double[] Monate(string name) => p.Value.GetProperty(name).EnumerateArray().Select(e => e.GetDouble()).ToArray();
            var z = new Wetterzone(p.Name, p.Value.GetProperty("grosswetterlage").GetString()!, p.Value.GetProperty("breite").GetDouble(), Monate("fenster_tage"), Monate("niederschlag"), Monate("sturm"), Monate("wind"))
            {
                SchneeMal = !p.Value.TryGetProperty("schnee_mal", out var sm) ? Enumerable.Repeat(1.0, 12).ToArray() : sm.ValueKind == JsonValueKind.Array ? sm.EnumerateArray().Select(e => e.GetDouble()).ToArray() : Enumerable.Repeat(sm.GetDouble(), 12).ToArray(),
                Boden = p.Value.TryGetProperty("boden", out var bo) ? new Bodenwerte(bo.GetProperty("hoehen").EnumerateArray().Select(e => e.GetDouble()).ToArray(), bo.GetProperty("grad").EnumerateArray().Select(g => g.EnumerateArray().Select(e => e.GetDouble()).ToArray()).ToArray(), bo.GetProperty("tag_nacht_mal").GetDouble()) : null,
                SchneefallMal = p.Value.TryGetProperty("schneefall_mal", out var sf) ? sf.GetDouble() : 1,
                HoeheBezug = p.Value.TryGetProperty("hoehe_bezug", out var hb) ? hb.GetDouble() : 0,
                Monsun = p.Value.TryGetProperty("monsun", out var mo) ? (mo.GetProperty("chance").EnumerateArray().Select(e => e.GetDouble()).ToArray(), mo.GetProperty("menge_mal").EnumerateArray().Select(e => e.GetDouble()).ToArray()) : null
            };
            _zonen.Add(z.Id, z);
            if (!_lagen.TryGetValue(z.Lage, out var l)) _lagen.Add(z.Lage, l = new Lage(this, z.Lage));
            l.Zonen.Add(z);
        }
        foreach (var l in _lagen.Values) l.Mitteln();
        foreach (var p in daten.GetProperty("berge").EnumerateObject()) _zoneAmBerg[p.Name] = p.Value.GetString()!;
    }

    public Wetterzone Zone(string id) => _zonen[id];
    public IReadOnlyCollection<string> Zonen => _zonen.Keys;
    /// <summary>Wetterzone eines Bergs (Kennung OBJ_...), null wenn er keine hat.</summary>
    public string? ZoneAmBerg(string ziel) => _zoneAmBerg.GetValueOrDefault(ziel);

    /// <summary>Die Zone einer Gegend: die, zu der die meisten ihrer Berge mit Routen gehören.</summary>
    public string? ZoneVon(Gelaende g) =>
        g.Routen.Select(r => ZoneAmBerg(r.Ziel)).Where(z => z is not null).GroupBy(z => z, StringComparer.Ordinal).OrderByDescending(x => x.Count()).ThenBy(x => x.Key, StringComparer.Ordinal).FirstOrDefault()?.Key;

    /// <summary>Was man über einen Monat (1 bis 12) vorher weiß: wie viel der Zeit gutes Wetter ist, und ob es in dieser Höhe auch an einem gewöhnlichen guten Tag stürmt.</summary>
    public (double Gut, bool SturmAuchBeiGut) Jahreszeit(string zone, double hoehe, int monat)
    {
        var z = _zonen[zone]; var (lo, hi) = _windMal[(int)Phase.Gut]; return (_lagen[z.Lage].Gut(monat - 1), Stufe((8 + 8 * hoehe / 1000) * (.15 + 1.5 * Math.Pow(z.Wind[monat - 1], 1.5)) * (lo + hi) / 2) >= Windstufe.Sturm);
    }
    public static int TagNr(DateOnly tag) => tag.DayNumber - Weltbeginn.DayNumber;

    // ---- Phasen je Großwetterlage --------------------------------------------------------------------------------------------------

    private sealed class Lage(Wetter wetter, string name)
    {
        public readonly List<Wetterzone> Zonen = new();
        private readonly double[] _fenster = new double[12], _schlecht = new double[12], _sturm = new double[12];
        private readonly List<Wetterphase> _phasen = new(); private volatile Wetterphase[] _fertig = Array.Empty<Wetterphase>();
        private Zufall? _r;
        private double _t;
        private bool _gut = true;

        /// <summary>Dieselbe Großwetterlage für eine andere Welt. Die Mittel der Gegenden sind schon gerechnet, gewürfelt ist noch nichts.</summary>
        public Lage Fuer(Wetter w) { var l = new Lage(w, name); l.Zonen.AddRange(Zonen); _fenster.CopyTo(l._fenster, 0); _schlecht.CopyTo(l._schlecht, 0); _sturm.CopyTo(l._sturm, 0); return l; }

        public void Mitteln()
        {
            for (int m = 0; m < 12; m++)
            {
                _fenster[m] = Mittel(z => z.FensterTage[m]);
                _sturm[m] = Mittel(z => z.Sturm[m]);
                _schlecht[m] = wetter._pGrund + wetter._pNiederschlag * Mittel(z => z.Niederschlag[m]) + wetter._pSturm * _sturm[m];
            }
        }

        // sum() rechnet in Python ab 3.12 mit Fehlerausgleich (Neumaier). Hier genauso, damit auch das letzte Bit stimmt.
        private double Mittel(Func<Wetterzone, double> f)
        {
            double s = 0, c = 0;
            foreach (var z in Zonen)
            {
                double x = f(z), t = s + x;
                c += Math.Abs(s) >= Math.Abs(x) ? s - t + x : x - t + s;
                s = t;
            }
            return (s + c) / Zonen.Count;
        }

        /// <summary>So viel der Zeit ist in diesem Monat (0 bis 11) gutes Wetter, im Schnitt.</summary>
        public double Gut(int m) => 1 - _schlecht[m];
        /// <summary>Die Phase, die zu diesem Zeitpunkt läuft (Tage seit Weltbeginn).</summary>
        public Wetterphase An(double zeit)
        {
            // Fertige Phasen ändern sich nie. Gesperrt wird nur, wenn neue dazukommen, lesen dürfen alle zugleich
            var l = _fertig;
            if (l.Length == 0 || l[^1].Bis <= zeit) lock (_phasen) { while (_phasen.Count == 0 || _phasen[^1].Bis <= zeit + 400) Weiter(); _fertig = l = _phasen.ToArray(); }
            int lo = 0, hi = l.Length - 1;         // die erste, die später endet
            while (lo < hi)
            {
                int m = (lo + hi) / 2;
                if (l[m].Bis <= zeit) lo = m + 1; else hi = m;
            }
            return l[lo];
        }

        private void Weiter()
        {
            if (_r is null) { _r = new Zufall($"{wetter.Saat}|{name}"); _t = -_r.Random() * 5; }
            var r = _r;
            int m = Weltbeginn.AddDays(GanzeTage(Math.Max(0, _t))).Month - 1;
            double g = _fenster[m], p = _schlecht[m];
            double l = (_gut ? g : g * p / (1 - p)) * r.Uniform(.3, 1.7);
            var art = _gut ? Phase.Gut : r.Random() < wetter._sturmMal * _sturm[m] ? Phase.Sturm : Phase.Schlecht;
            double staerke = r.Random();
            _phasen.Add(new Wetterphase(_t, _t + l, art, staerke, (_gut ? wetter._guteGrad : wetter._schlechteGrad) + r.Uniform(-1, 1) * wetter._zufallPhase));
            _t += l;
            _gut = !_gut;
        }

        // Python rundet eine Zeitspanne auf Millionstel Sekunden, bevor es die ganzen Tage nimmt
        private static int GanzeTage(double t)
        {
            double ganz = Math.Floor(t);
            return (int)ganz + (Math.Round((t - ganz) * 86400e6, MidpointRounding.ToEven) >= 86400e6 ? 1 : 0);
        }
    }

    /// <summary>Die Phase in der Zone am Anfang dieses Schritts.</summary>
    public Wetterphase PhaseAn(string zone, DateOnly tag, int schritt) => _lagen[_zonen[zone].Lage].An(TagNr(tag) + schritt / 3.0);

    /// <summary>Wie viele Stunden es bis zum nächsten Umschwung dauert und was danach kommt. So weit vorher man es am Himmel merkt, sagt <see cref="Vorhersage.MerktUmschwungStunden"/>.</summary>
    public (double Stunden, Phase Danach) Umschwung(string zone, DateOnly tag, double stunde)
    {
        var l = _lagen[_zonen[zone].Lage];
        double jetzt = TagNr(tag) + stunde / 24;
        var p = l.An(jetzt);
        return ((p.Bis - jetzt) * 24, l.An(p.Bis).Art);
    }

    // ---- Das Wetter eines Schritts ----------------------------------------------------------------------------------------------------

    /// <summary>Die ersten Würfe eines Schritts. Dieselben acht Stunden werden für viele Höhen gebraucht, den Würfel dafür jedes Mal neu zu füllen, war das Teuerste am Wetter.</summary>
    private sealed record Wurfsatz(string Zone, int Tag, int Schritt, double A, double B, double C, double D, double E)
    {
        private double _fall = -1;
        /// <summary>Ob es in einem Schritt mit Schnee wirklich schneit. Ein eigener Würfel, damit Wind und Temperatur bleiben, wie sie sind, und erst gerechnet, wenn es darauf ankommt.</summary>
        public double Schneefall(long saat) { double x = Volatile.Read(ref _fall); if (x < 0) Volatile.Write(ref _fall, x = new Zufall($"schneefall|{saat}|{Zone}|{Tag}|{Schritt}").Random()); return x; }
    }
    private const int Wuerfeplaetze = 1 << 15;
    private readonly Wurfsatz?[] _wuerfe;
    // Alle Kerne einer Welt haben dieselbe Saat und damit dieselben Würfe. Sie stehen nur einmal da, ein fertiger Satz ändert sich nie, deshalb dürfen mehrere zugleich nachsehen und eintragen
    private Tuple<long, Wurfsatz?[]>? _geteilt;
    private Wurfsatz Wuerfe(string zone, int d, int schritt)
    {
        int i = (int)((uint)(zone.GetHashCode() * 31 + d * 3 + schritt) % Wuerfeplaetze); if (_wuerfe[i] is { } w && w.Tag == d && w.Schritt == schritt && w.Zone == zone) return w;
        var r = new Zufall($"{Saat}|{zone}|{d}|{schritt}"); return _wuerfe[i] = new Wurfsatz(zone, d, schritt, r.Random(), r.Random(), r.Random(), r.Random(), r.Random());
    }
    private struct Wurfreihe(Wurfsatz w)
    {
        private int _i;
        public double Random() => _i++ switch { 0 => w.A, 1 => w.B, 2 => w.C, 3 => w.D, 4 => w.E, _ => throw new InvalidOperationException("Mehr Würfe, als ein Schritt braucht") };
        public double Uniform(double a, double b) => a + (b - a) * Random();
    }

    /// <summary>Gibt es für diesen Tag schon Wetter? Vor dem Beginn der Welt nicht.</summary>
    public bool Hat(DateOnly tag) => TagNr(tag) >= 0;

    /// <summary>Wetter von acht Stunden. schritt: 0 Nacht bis 8 Uhr, 1 Tag bis 16 Uhr, 2 Abend bis Mitternacht.</summary>
    public Wetterschritt Schritt(string zone, double hoehe, DateOnly tag, int schritt)
    {
        if (schritt is < 0 or > 2) throw new ArgumentOutOfRangeException(nameof(schritt));
        var z = _zonen[zone];
        int d = TagNr(tag);
        if (d < 0) throw new ArgumentOutOfRangeException(nameof(tag), "vor dem Beginn der Welt");
        var ph = _lagen[z.Lage].An(d + schritt / 3.0);
        var wuerfe = Wuerfe(zone, d, schritt); var r = new Wurfreihe(wuerfe);
        int m = tag.Month - 1;
        double km = hoehe / 1000;
        bool gut = ph.Art == Phase.Gut;
        double am = _tagNachtTief + (_tagNachtHoch - _tagNachtTief) * Math.Min(1, Math.Max(0, (hoehe - 2000) / 2000));
        am *= gut ? 1 : _tagNachtMal;
        if (z.Boden is { } boden) am *= boden.TagNachtMal;
        double t = Grundtemperatur(z, hoehe, tag) + ph.Grad * Luftwechsel(z, m) + (schritt == 0 ? -am : schritt == 1 ? am : 0);
        var (lo, hi) = _windMal[(int)ph.Art];
        double v = (8 + 8 * km) * (.15 + 1.5 * Math.Pow(z.Wind[m], 1.5)) * (lo + (hi - lo) * ph.Staerke) * (1 + r.Uniform(-1, 1) * _windZufall);
        bool nass = !gut && r.Random() < (ph.Art == Phase.Sturm ? _nassSturm : _nassGrund + _nassMal * z.Niederschlag[m]);
        bool leicht = gut && schritt > 0 && z.Monsun is { } mo && mo.Chance[m] > 0 && r.Random() < mo.Chance[m];         // im Monsun schneit es auch in guten Phasen fast jeden Nachmittag kurz (W2)
        bool warm = t + 6.5 * (km - _nullGrad / 1000) > 0;
        bool blitz = schritt > 0 && warm && r.Random() < (gut ? _blitzGut : _blitzSchlecht) * z.Niederschlag[m];
        nass |= blitz;
        double a = 0, hm = z.HoeheBezug > 0 ? Hoehenfaktor(hoehe) / Hoehenfaktor(z.HoeheBezug) : 1;
        if (nass)
        {
            var (ca, cb) = ph.Art == Phase.Sturm || blitz ? _cmSturm : _cmNormal;
            a = r.Uniform(ca, cb) * (.3 + .8 * z.Niederschlag[m]) * (z.Monsun?.MengeMal[m] ?? 1) * z.SchneeMal[m] * hm;
        }
        else if (leicht) { a = _monsunLeicht * z.SchneeMal[m] * hm; nass = true; }
        if (nass && z.HoeheBezug > 0) a = Math.Max(1, a);                                                              // auch wo es wenig schneit, bleibt ein nasser Tag ein nasser Tag (EICHEN-I)
        bool bewoelkt = false;
        if (nass && !gut && !blitz && t < _schneeUnter)
        {
            var (mal, chance) = ph.Art == Phase.Sturm ? _fallSturm : _fallSchlecht; int i = 0; while (i < _fallBis.Length && ph.Staerke >= _fallBis[i]) i++;
            a = a * mal[i] * z.SchneefallMal / chance[i]; if (z.HoeheBezug > 0) a = Math.Max(1, a); bewoelkt = wuerfe.Schneefall(Saat) >= chance[i];
        }
        bool nebel = !gut && !nass && r.Random() < _nebel;
        nass &= !bewoelkt;                                                                                             // es bleibt grau, aber es fällt nichts
        int menge = (int)Math.Round(a, MidpointRounding.ToEven);
        int regen = nass && t >= _schneeUnter ? menge : 0; var (von, bis) = leicht || regen > 0 ? Schauer(z, m, ph.Art, blitz || leicht, ref r) : (0, 8);
        return MitRegie(tag, schritt * 8 + 4, hoehe, new Wetterschritt(AufZehntel(t), (int)Math.Round(v, MidpointRounding.ToEven), Stufe(v), AufZehntel(Gefuehlt(t, v)), regen, nass && t < _schneeUnter ? menge : 0, blitz, nebel, ph.Art, (byte)von, (byte)bis, bewoelkt));
    }

    private readonly double _luftMonsun, _vollerMonsun, _luftTropen;
    /// <summary>Wie weit ein Umschwung andere Luft bringt, 1 bis 0 (WETTER Punkt 2). In den mittleren Breiten bringt schlechtes Wetter Kaltluft. Im Monsun und in den Tropen regnet es aus derselben warmen Luft, sonst fiele dort weit unten Schnee statt Regen. Wo am Boden gemessen ist, steckt der Umschwung schon in den Monatswerten.</summary>
    /// <param name="m">Monat, 0 bis 11.</param>
    private double Luftwechsel(Wetterzone z, int m) => z.Boden is not null ? 1 : Math.Abs(z.Breite) < _tropenBis ? _luftTropen : z.Monsun is { } mo ? 1 - (1 - _luftMonsun) * Math.Min(1, mo.Chance[m] / _vollerMonsun) : 1;

    /// <summary>
    /// Von wann bis wann es in diesen acht Stunden regnet (B5). Ein Teil des Regens im Sommer dauert nur zwei bis drei Stunden, ebenso Gewitterregen und die leichten Niederschläge im Monsun. Die Menge ist dieselbe.
    /// ANNAHME (FIX-7, Frage): die Hälfte, Sommer sind die drei wärmsten Monate, in den Tropen ist immer Sommer, und in einer Sturmphase regnet es durch.
    /// </summary>
    private (int Von, int Bis) Schauer(Wetterzone z, int m, Phase art, bool immer, ref Wurfreihe r)
    {
        double p = immer ? 1 : art != Phase.Sturm && (Math.Abs(z.Breite) < _tropenBis || _sommer[z.Breite >= 0 ? m : (m + 6) % 12]) ? _schauerAnteil : 0; if (p == 0) return (0, 8);
        double x = r.Random(); if (x >= p) return (0, 8); double y = x / p * (_schauerBis - _schauerVon + 1); int dauer = _schauerVon + (int)y, von = (int)((y - (int)y) * (9 - dauer)); return (von, von + dauer);
    }

    private readonly JsonElement _daten; private Wetter? _klimawelt; private readonly Dictionary<(string, int, int, bool, double), double[]> _windklima = new();
    /// <summary>
    /// Wie oft in diesem Monat auf dieser Höhe welcher Wind geht, je Windstufe ein Anteil. So viel weiß jeder, der sich vorher erkundigt (FIX-16).
    /// Gezählt wird wie bei den Abenteuern in einer anderen Welt mit demselben Klima, das echte Wetter verrät es nicht. Es zählen nur Tage, an denen sie gehen, also keine Sturmtage und keiner mit Orkan an diesem Platz.
    /// </summary>
    /// <param name="nurGute">Nur Tage mit gutem Wetter, sonst alle außer Sturmtagen.</param>
    /// <param name="mal">So viel vom Wind kommt an dem Platz an.</param>
    public IReadOnlyList<double> Windklima(string zone, double hoehe, int monat, bool nurGute, double mal)
    {
        int h = (int)Math.Round(hoehe / 500); var key = (zone, h, monat, nurGute, mal); lock (_windklima) if (_windklima.TryGetValue(key, out var x)) return x;
        _klimawelt ??= new Wetter(_daten, 19630101, this); var oft = new double[5]; double n = 0;
        for (int j = 0; j < KlimaJahre; j++) for (var t = new DateOnly(1963 + j, monat, 1); t.Month == monat; t = t.AddDays(1))
        {
            var art = _klimawelt.PhaseAn(zone, t, 1).Art; if (art == Phase.Sturm || nurGute && art != Phase.Gut) continue;
            var w = Weniger(_klimawelt.Schritt(zone, h * 500, t, 1), mal).Wind; if (w == Windstufe.Orkan) continue; oft[(int)w]++; n++;
        }
        if (n > 0) for (int i = 0; i < 5; i++) oft[i] /= n; else oft[(int)Windstufe.Sturm] = 1;          // geht dort in diesem Monat immer ein Orkan, rechnen sie mit Sturm
        lock (_windklima) return _windklima[key] = oft;
    }
    private const int KlimaJahre = 10;

    /// <summary>Dasselbe Wetter, wo nur ein Teil vom Wind ankommt (<see cref="Talwind"/>).</summary>
    public Wetterschritt Weniger(in Wetterschritt s, double mal) { if (mal == 1) return s; double v = s.WindKmh * mal; return s with { WindKmh = (int)Math.Round(v, MidpointRounding.ToEven), Wind = Stufe(v), Gefuehlt = AufZehntel(Gefuehlt(s.Grad, v)) }; }

    /// <summary>Das Wetter zu einer Uhrzeit.</summary>
    public Wetterschritt Um(string zone, double hoehe, DateOnly tag, double stunde) => MitRegie(tag, stunde, hoehe, Schritt(zone, hoehe, tag, stunde < 8 ? 0 : stunde < 16 ? 1 : 2).Zur(stunde));
    /// <summary>Auf den festen Touren der Kindheit gehört das Wetter zur Geschichte (P188). Sonst ist hier nichts, und das Wetter ist, wie es ist.</summary>
    public Func<DateOnly, double, double, Wetterschritt, Wetterschritt>? Regie { get => _regie; set { if (_regie is null && value is null) return; _regie = value; Fassung++; } }
    private Func<DateOnly, double, double, Wetterschritt, Wetterschritt>? _regie;
    /// <summary>Zählt, wie oft sich das erzählte Wetter geändert hat. Wer sich Wetter merkt, rechnet dann neu (FIX-14 E, Fund 6).</summary>
    internal int Fassung { get; private set; }
    /// <summary>Die Geschichte will ab jetzt ein anderes Wetter. Es gilt sofort.</summary>
    internal void GeschichteGeaendert() => Fassung++;
    /// <summary>Was die Geschichte zu dieser Uhrzeit will, auch wenn das gemerkte Wetter für acht Stunden gilt.</summary>
    internal Wetterschritt Erzaehlt(DateOnly tag, double stunde, double hoehe, Wetterschritt w) => MitRegie(tag, stunde, hoehe, w);
    private Wetterschritt MitRegie(DateOnly tag, double stunde, double hoehe, Wetterschritt w) => Regie is null ? w : Regie(tag, stunde, hoehe, w);

    /// <summary>Die drei Schritte eines Tages.</summary>
    public Wetterschritt[] Tag(string zone, double hoehe, DateOnly tag) => new[] { Schritt(zone, hoehe, tag, 0), Schritt(zone, hoehe, tag, 1), Schritt(zone, hoehe, tag, 2) };

    /// <summary>Den ganzen Tag trocken, ohne Nebel und unter 60 km/h.</summary>
    public static bool GuterTag(IEnumerable<Wetterschritt> tag) => tag.All(x => x.SchneeCm + x.RegenMm == 0 && !x.Nebel && x.WindKmh < 60);

    /// <summary>
    /// Temperatur im Mittel an diesem Tag. Über Eis und in engen kalten Tälern liegt die kälteste Luft am Boden, dort gelten die gemessenen Monatswerte der Zone, dazwischen gleichmäßig.
    /// Ragt ein Berg darüber hinaus, geht es auf 1.000 m in die übliche Rechnung über (P302, FIX-W).
    /// </summary>
    /// <param name="monat">Mitte des Monats, 1 bis 12.</param>
    public double Monatsmittel(string zone, double hoehe, int monat) => Grundtemperatur(_zonen[zone], hoehe, new DateOnly(2001, monat, 15));
    private double Grundtemperatur(Wetterzone z, double hoehe, DateOnly tag)
    {
        if (z.Boden is not { } b || hoehe >= b.Hoehen[^1] + _bodenUebergang) return Auf5500(z.Breite, tag) + _je1000 * (hoehe / 1000 - 5.5);
        var h = b.Hoehen;
        double x = (tag.DayOfYear - 15.5) * 12 / 365, unten = Math.Floor(x), f = x - unten;
        int m = ((int)unten + 12) % 12, n = (m + 1) % 12;
        double G(int j) => b.Grad[j][m] + (b.Grad[j][n] - b.Grad[j][m]) * f;
        if (hoehe <= h[0]) return G(0) + _je1000 * ((hoehe - h[0]) / 1000);
        if (hoehe >= h[^1])
        {
            double o = h[^1] + _bodenUebergang, g = G(h.Length - 1);
            return g + (Auf5500(z.Breite, tag) + _je1000 * (o / 1000 - 5.5) - g) * ((hoehe - h[^1]) / (o - h[^1]));
        }
        int k = 0;
        while (h[k + 1] <= hoehe) k++;
        double u = G(k);
        return u + (G(k + 1) - u) * ((hoehe - h[k]) / (h[k + 1] - h[k]));
    }

    /// <summary>Temperatur auf 5.500 m im Mittel an diesem Tag.</summary>
    private double Auf5500(double breite, DateOnly tag)
    {
        int i = 0;
        while (!(_auf5500[i].Breite <= breite && breite <= _auf5500[i + 1].Breite)) i++;
        var (a, b) = (_auf5500[i], _auf5500[i + 1]);
        double f = (breite - a.Breite) / (b.Breite - a.Breite), m = a.Mittel + (b.Mittel - a.Mittel) * f, am = a.Hub + (b.Hub - a.Hub) * f;
        return m + am * Math.Cos(2 * Math.PI * (tag.DayOfYear - (breite >= 0 ? 206 : 25)) / 365);
    }

    public static double Gefuehlt(double grad, double kmh)
    {
        if (kmh < 5 || grad > 10) return grad;
        double h = Math.Pow(kmh, .16);
        return 13.12 + .6215 * grad - 11.37 * h + .3965 * grad * h;
    }

    private Windstufe Stufe(double v)
    {
        int s = 0;
        for (int i = 0; i < _windAb.Length; i++) if (v >= _windAb[i]) s = i;
        return (Windstufe)s;
    }

    /// <summary>Rundet auf eine Stelle nach dem Komma, genau wie round(x, 1) in Python (richtig gerundet, bei Gleichstand zur geraden Ziffer).</summary>
    public static double AufZehntel(double x)
    {
        double n = Math.Floor(x * 10), rest = Math.FusedMultiplyAdd(x, 10, -(n + .5));     // rest ist genau, nur sein Vorzeichen zählt
        if (rest > 0 || (rest == 0 && n % 2 != 0)) n++;
        return n / 10;
    }

    // ---- Tageslicht ---------------------------------------------------------------------------------------------------------------------

    /// <summary>Von wann bis wann es in dieser Zone hell ist. (0, 24) heißt immer, null heißt nie.</summary>
    public (double Von, double Bis)? Hell(string zone, DateOnly tag)
    {
        double b = _zonen[zone].Breite;
        // Viele ferne Touren fragen gleichzeitig, gerechnet kommt für denselben Tag immer dasselbe heraus
        if (!_hell.TryGetValue((b, tag.DayOfYear), out var h)) _hell[(b, tag.DayOfYear)] = h = Tageslicht.Hell(b, tag, _dunkelGrad);
        return h;
    }

    public double Breite(string zone) => _zonen[zone].Breite;
    public bool Dunkel(string zone, DateOnly tag, double stunde) => Tageslicht.Sonne(_zonen[zone].Breite, tag, stunde) < -_dunkelGrad;

    /// <summary>Kann man jetzt weit sehen? Bei Nacht, Nebel, Niederschlag und Sturm nicht (P104).</summary>
    public bool FreieSicht(string zone, double hoehe, DateOnly tag, double stunde) => !Dunkel(zone, tag, stunde) && !Um(zone, hoehe, tag, stunde).SchlechteSicht;
}
