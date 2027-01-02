namespace MountainMaster.Kern.Welt;

/// <summary>
/// Das Gelände einer Gegend (S1.1, P109, P312), fertig nachgeschlagen im Speicher: Angaben je Feld, Nachbarn, Routen, Orte, Wandnetze.
/// Keine Frage hier sucht in einer langen Liste, und keine liest eine Datei. Gebaut wird es einmal beim Betreten der Gegend.
/// </summary>
public sealed class Gelaende
{
    private static readonly int[] Keine = Array.Empty<int>();

    public string Name { get; }
    public string Ordner { get; }
    public string Stueck { get; }
    public int Version { get; }
    public int N { get; }
    public bool Suedhalbkugel { get; }
    public double HauptwindGrad { get; }
    public double Baumgrenze { get; }
    public double Schneegrenze { get; }
    /// <summary>Siehe <see cref="Massiv.LawineBreitM"/>.</summary>
    public double LawineBreitM { get; }

    /// <summary>Felder, Nachbarn, Schwierigkeit und Gefahr für die Wegsuche.</summary>
    public Berg Berg { get; }
    /// <summary>Höhenunterschied je Schritt in Metern, an derselben Stelle wie <see cref="Berg.Nachbar"/>.</summary>
    public short[] SchrittHoehe { get; }
    public IReadOnlyList<Route> Routen { get; private set; }
    /// <summary>Was seit 1963 in dieser Karriere geschah, null bei einer einzelnen Tour. Dann gilt die echte Geschichte.</summary>
    public Weltgeschichte? Geschichte { get; private set; }
    /// <summary>Dasselbe Gelände mit den Routen aus den Büchern.</summary>
    public Gelaende Grund { get; private set; }
    /// <summary>Was nur an den Feldern hängt, wird hier einmal gerechnet und gilt für alle, die sich diese Felder teilen.</summary>
    internal Gelaende Feldgrund { get; private set; }
    public IReadOnlyList<Bergort> Orte { get; private set; }
    public IReadOnlyList<Wandnetz> Wandnetze { get; }
    public Hoehengitter? Hoehen { get; }
    /// <summary>Wie geschützt jedes Feld liegt, wenn das Gelände aus einem Etappenblatt kommt und keine Höhen hat (WM-E), sonst null.</summary>
    internal byte[]? Schutz { get; init; }
    /// <summary>Steht im Etappenblatt neben dem Windschutz, wenn das Feld tief im Tal liegt (<see cref="Talwind"/>).</summary>
    internal const byte TalImBlatt = 4;
    /// <summary>Hier ist man im Tal, an Straße, Bahn oder Ort (<see cref="Bewegung.Abstiegssuche.Talorte"/>).</summary>
    internal const byte TalortImBlatt = 8;
    /// <summary>Was <see cref="Talwind"/> schon nachgesehen hat, 0 noch nicht, 1 nein, 2 ja.</summary>
    internal byte[] ImTal => _imTal ?? Interlocked.CompareExchange(ref _imTal, new byte[N], null) ?? _imTal; private byte[]? _imTal;
    /// <summary>Was <see cref="Talwind.Seite"/> schon nachgesehen hat, 0 noch nicht, sonst die Seite plus 2.</summary>
    internal byte[] Windseite => _windseite ?? Interlocked.CompareExchange(ref _windseite, new byte[N], null) ?? _windseite; private byte[]? _windseite;
    /// <summary>Auf einem Etappenblatt steht hier zu jedem Feld seine Nummer auf der Karte und wie viele Felder die Karte hat. Feste Würfe nehmen immer die Nummer der Karte, damit fern derselbe Stein zur selben Minute fällt wie nah (P116).</summary>
    internal (int[] Nummern, int N)? VonKarte { get; init; }
    internal int WurfNr(int feld) => VonKarte is { } k ? k.Nummern[feld] : feld;
    internal int WurfN => VonKarte?.N ?? N;

    // ---- Angaben je Feld, Bedeutung in FORMAT.md ------------------------------------------------------------------------------

    public float[] X { get; }
    public float[] Y { get; }
    public float[] Z { get; }
    public float[] ZMin { get; }
    public float[] ZMax { get; }
    public float[] Flaeche { get; }
    public byte[] Steil { get; }
    public byte[] SteilLeicht { get; }
    public byte[] SteilSchwer { get; }
    /// <summary>Himmelsrichtung in Schritten von 2 Grad (0 Nord, 45 Ost), 255 flach.</summary>
    public byte[] Richtung { get; }
    public byte[] Art { get; }
    public byte[] Baustein { get; }
    public byte[] Boden { get; }
    public byte[] Gletscher { get; }
    public byte[] Gestein { get; }
    public byte[] Griffe { get; }
    public byte[] Fest { get; }
    public byte[] Fels { get; }
    public byte[] Eis { get; }
    public byte[] Haken { get; }
    public byte[] AnteilEis { get; }
    public byte[] Lager { get; }
    public byte[] Grat { get; }
    /// <summary>Begehbares Band in der Wand: 0 keins, 1 ein schmales Band läuft über das Feld, 2 das ganze Feld ist ein Band. Siehe <see cref="Massiv.Band"/>.</summary>
    public byte[] Band { get; }
    public uint[] LawinenHang { get; }
    public ushort[][] Lawinen { get; }
    /// <summary>Aus welchen Richtungen die Lawinen kommen, 0 wenn keine kommt. Je zwei Bit für Nord, Ost, Süd und West, wie viel von dort kommt (<see cref="LawinenAnteil(byte, int)"/>).</summary>
    public byte[] LawinenRichtung { get; }
    private static readonly double[] Gewicht = { 0, 1, 3, 9 };
    private static readonly double[] Anteile = Enumerable.Range(0, 1024).Select(i => { int m = i >> 2; double ganz = 0; for (int d = 0; d < 8; d += 2) ganz += Gewicht[m >> d & 3]; return ganz <= 0 ? 0 : Gewicht[m >> 2 * (i & 3) & 3] / ganz; }).ToArray();
    /// <summary>Welcher Teil der Lawinen aus dieser Richtung kommt: 0 Nord, 2 Ost, 4 Süd, 6 West, sonst nichts (WETTER Punkt 3). Auf älteren Karten steht überall dasselbe, dann verteilt es sich gleich.</summary>
    public static double LawinenAnteil(byte richtung, int von) => (von & 1) != 0 ? 0 : Anteile[richtung << 2 | von >> 1];
    public byte[] LawinenWand { get; }
    public float[] Serac { get; }
    public float[] Stein { get; }
    public byte[] Spalten { get; }
    public byte[] SpaltenRichtung { get; }
    public byte[] Randkluft { get; }
    public byte[] Wechte { get; }
    public byte[] WechteRichtung { get; }
    public byte[] WechteMittel { get; }
    public byte[] WechteGross { get; }
    /// <summary>Stufe 0 bis 3 für die Anzeige, je Lawine, Steinschlag und Serac.</summary>
    public byte[] StufeLawine { get; }
    public byte[] StufeStein { get; }
    public byte[] StufeSerac { get; }
    /// <summary>0 Gelände, sonst Nummer des Wandnetzes plus 1.</summary>
    public ushort[] Wand { get; }

    public IReadOnlyList<string> Bausteine { get; }
    public IReadOnlyList<string> Boeden { get; }
    public IReadOnlyList<string> Gesteine { get; }

    public const byte Wanderweg = 0, Gehgelaende = 1, Klettern = 2, Wasser = 3;

    private Dictionary<string, Route> _routeNachId;
    private Dictionary<string, int[]> _routenAmZiel;
    // Diese drei werden erst nachgeschlagen, wenn jemand fragt. Auf einem Etappenblatt stehen hunderte mögliche Linien, gefragt wird nach einer (FIX-9)
    private Dictionary<int, int[]>? _routenAmFeld;
    private Dictionary<int, int>?[] _platzInRoute;
    private int[]?[] _abschnittJeGlied;
    private readonly Dictionary<int, int[]> _orteAmFeld;
    private readonly Dictionary<string, Wandnetz> _wandNachKurz;
    private readonly Umkreis _felderNah, _orteNah;
    private readonly int[] _gipfel;

    /// <summary>Beim Montblanc steht in ein paar Feldern die Zahl der Haken statt der Güte der Risse (FORMAT.md kennt nur 0 bis 4). Das zählt wie nicht bekannt, sonst stürzt jede Tour dort ab (gefunden mit WM-E).</summary>
    /// <summary>
    /// Nur zum Ausprobieren (EICHEN-J Punkt 3), im Spiel aus: MM_BREITE=lawine,eis,stein macht diese Bahnen an jeder Seite ein Feld breiter, etwa 45 m. Jedes Feld bekommt das Höchste aus sich und seinen Nachbarn.
    /// </summary>
    private void Verbreitere(string was)
    {
        void Breit<T>(T[] a) where T : IComparable<T> { var alt = (T[])a.Clone(); for (int f = 0; f < N; f++) foreach (int n in Nachbarn(f)) if (alt[n].CompareTo(a[f]) > 0) a[f] = alt[n]; }
        if (was.Contains("lawine")) { foreach (var l in Lawinen) Breit(l); Breit(StufeLawine); var r = (byte[])LawinenRichtung.Clone(); for (int f = 0; f < N; f++) foreach (int n in Nachbarn(f)) for (int d = 0; d < 8; d += 2) if ((r[n] >> d & 3) > (LawinenRichtung[f] >> d & 3)) LawinenRichtung[f] = (byte)(LawinenRichtung[f] & ~(3 << d) | r[n] & 3 << d); }          // die Richtung gehört zur Bahn, sonst zählt das neue Feld nicht
        if (was.Contains("eis")) { Breit(Serac); Breit(StufeSerac); }
        if (was.Contains("stein")) { Breit(Stein); Breit(StufeStein); }
    }

    private static byte[] Hoechstens4(byte[] h) => Array.Exists(h, x => x > 4) ? Array.ConvertAll(h, x => x > 4 ? (byte)0 : x) : h;

    /// <summary>Schlägt alles einmal nach. Die Nachbarpaare des Massivs werden danach freigegeben.</summary>
    public Gelaende(Massiv m)
    {
        Name = m.Name; Ordner = Path.GetFileName(m.Ordner.TrimEnd('/', '\\')); Stueck = m.Stueck; Version = m.Version; N = m.N;
        Suedhalbkugel = m.Suedhalbkugel; HauptwindGrad = m.HauptwindGrad; Baumgrenze = m.Baumgrenze; Schneegrenze = m.Schneegrenze; LawineBreitM = m.LawineBreitM;
        Routen = m.Routen; Orte = m.Orte; Wandnetze = m.Wandnetze; Hoehen = m.Hoehen;
        X = m.F4("x"); Y = m.F4("y"); Z = m.F4("z"); ZMin = m.F4("zmin"); ZMax = m.F4("zmax"); Flaeche = m.F4("flaeche");
        Steil = m.U1("steil"); SteilLeicht = m.U1("steil_leicht"); SteilSchwer = m.U1("steil_schwer"); Richtung = m.U1("richtung");
        Art = m.U1("art"); Baustein = m.U1("baustein"); Boden = m.U1("boden"); Gletscher = m.U1("gletscher"); Gestein = m.U1("gestein");
        Griffe = m.U1("griffe"); Fest = m.U1("fest"); Fels = m.U1("fels"); Eis = m.U1("eis"); Haken = Hoechstens4(m.U1("haken")); AnteilEis = m.U1("anteil_eis");
        Lager = m.U1("lager"); Grat = m.U1("grat"); Band = m.Band();
        LawinenHang = m.U4("law_hang"); Lawinen = new[] { m.U2("law_1"), m.U2("law_2"), m.U2("law_3"), m.U2("law_4") };
        LawinenRichtung = m.U1("law_richtung"); LawinenWand = m.U1("law_wand"); Serac = m.F4("serac"); Stein = m.F4("stein");
        Spalten = m.U1("spalten"); SpaltenRichtung = m.U1("spalten_richtung"); Randkluft = m.U1("randkluft");
        Wechte = m.U1("wechte"); WechteRichtung = m.U1("wechte_richtung"); WechteMittel = m.U1("wechte_mittel"); WechteGross = m.U1("wechte_gross");
        StufeLawine = m.U1("gefahr_law"); StufeStein = m.U1("gefahr_stein"); StufeSerac = m.U1("gefahr_serac"); Wand = m.U2("wand");
        string[] Liste(string n) => m.Verzeichnis.TryGetValue(n, out var l) ? l : Array.Empty<string>();
        Bausteine = Liste("baustein"); Boeden = Liste("boden"); Gesteine = Liste("gestein");

        (Berg, SchrittHoehe) = BaueBerg(m.Nachbarn);
        if (Environment.GetEnvironmentVariable("MM_BREITE") is { Length: > 0 } breite) Verbreitere(breite);
        m.PaareFreigeben();

        Grund = this; Feldgrund = this; SchlageRoutenNach();
        _orteAmFeld = Orte.Where(o => o.Feld >= 0 && o.Art != "verweis").GroupBy(o => o.Feld).ToDictionary(g => g.Key, g => g.Select(o => o.Nr).ToArray());
        _wandNachKurz = new Dictionary<string, Wandnetz>(StringComparer.Ordinal);
        foreach (var w in Wandnetze) _wandNachKurz.TryAdd(w.Kurz, w);
        _felderNah = new Umkreis(X, Y, 100);
        _orteNah = new Umkreis(Orte.Select(o => (float)o.X).ToArray(), Orte.Select(o => (float)o.Y).ToArray(), 1000);
        _gipfel = Orte.Where(o => o.Art == "gipfel").Select(o => o.Nr).ToArray();
    }

    /// <summary>
    /// Dasselbe Gelände mit den Routen dieser Welt. Felder, Nachbarn und Orte sind dieselben im Speicher, nur die Routen sind neu nachgeschlagen (FIX-9).
    /// </summary>
    public Gelaende Mit(Weltgeschichte geschichte)
    {
        var g = (Gelaende)Grund.MemberwiseClone(); g.Geschichte = geschichte; g._pendel = new(Grund._pendel); var routen = geschichte.Anwenden(Grund.Routen);
        // Eine Route, die keine Karte kennt, bekommt ihre Werte von den Feldern
        for (int i = Grund.Routen.Count; i < routen.Length; i++) { var f = routen[i].Felder; double lang = 0, hoch = 0; foreach (var x in Bewegung.Weg.Glieder(g, f, 1)) { lang += x.LaengeM; hoch += Math.Max(0, x.Hoehenmeter); } routen[i] = routen[i].MitWerten(f.Max(x => (int)Fels[x]), f.Max(x => (int)Eis[x]), lang, hoch); }
        g.Routen = routen; g._festeSeile = null; g.SchlageRoutenNach(); g.Umbenannt(geschichte.Stellen); return g;
    }
    /// <summary>Diese Orte heißen hier anders als auf der Karte (Merkliste 54), alle übrigen wie dort. Plätze und Nummern bleiben.</summary>
    internal void Umbenannt(IReadOnlyDictionary<int, Ortsname> namen)
    {
        if (namen.Count == 0) { if ((_echteOrte ?? Grund._echteOrte) is { } echt) Orte = echt; return; } var l = (Grund == this ? _echteOrte ??= Orte : Grund._echteOrte ?? Grund.Orte).ToArray(); foreach (var (nr, n) in namen) if (nr < l.Length) l[nr] = l[nr] with { Name = n.De, Lage = n.Wo ?? l[nr].Lage, LageEnglisch = n.WoEn ?? l[nr].LageEnglisch }; Orte = l;
    }
    private IReadOnlyList<Bergort>? _echteOrte;

    /// <summary>Dieselben Felder mit anderen Routen, für ein Etappenblatt. Geteilt wird alles, was sich nie ändert.</summary>
    internal Gelaende MitRouten(IReadOnlyList<Route> routen) { var g = (Gelaende)MemberwiseClone(); g.Grund = g; g.Feldgrund = Feldgrund; g._pendel = new(); g.Routen = routen; g._festeSeile = null; g.SchlageRoutenNach(); return g; }

    [System.Diagnostics.CodeAnalysis.MemberNotNull(nameof(_routeNachId), nameof(_routenAmZiel), nameof(_platzInRoute), nameof(_abschnittJeGlied))]
    private void SchlageRoutenNach()
    {
        _routeNachId = new Dictionary<string, Route>(StringComparer.Ordinal);
        foreach (var r in Routen) _routeNachId.TryAdd(r.Id, r);
        _routenAmZiel = Routen.GroupBy(r => r.Ziel, StringComparer.Ordinal).ToDictionary(g => g.Key, g => g.Select(r => r.Nr).ToArray(), StringComparer.Ordinal);
        _platzInRoute = new Dictionary<int, int>?[Routen.Count]; _abschnittJeGlied = new int[]?[Routen.Count]; _routenAmFeld = null;
        foreach (var r in Routen) foreach (var p in r.Pendel) _pendel.TryAdd((r.Felder[p.Glied], r.Felder[p.Glied + 1]), p.Als(r));
    }
    private Dictionary<int, int> PlaetzeIn(int route)
    {
        if (_platzInRoute[route] is { } da) return da; var f = Routen[route].Felder; var platz = new Dictionary<int, int>(f.Length); for (int i = 0; i < f.Length; i++) platz.TryAdd(f[i], i); return _platzInRoute[route] = platz;
    }
    private int[] AbschnitteIn(int route)
    {
        if (_abschnittJeGlied[route] is { } da) return da; var r = Routen[route]; var glied = new int[r.Felder.Length]; Array.Fill(glied, -1);
        for (int a = 0; a < r.Abschnitte.Length; a++) for (int i = Math.Max(0, r.Abschnitte[a].FelderVon); i <= Math.Min(r.Abschnitte[a].FelderBis, glied.Length - 1); i++) glied[i] = a; return _abschnittJeGlied[route] = glied;
    }
    private Dictionary<int, int[]> AmFeld()
    {
        if (_routenAmFeld is { } da) return da; var l = new Dictionary<int, List<int>>(); foreach (var r in Routen) foreach (int f in r.Felder) { if (!l.TryGetValue(f, out var x)) l[f] = x = new List<int>(); if (x.Count == 0 || x[^1] != r.Nr) x.Add(r.Nr); }
        return _routenAmFeld = l.ToDictionary(p => p.Key, p => p.Value.ToArray());
    }

    private static readonly double[] _jeMeter = Enumerable.Range(0, 65536).Select(l => l / 3500.0).ToArray();
    private (Berg, short[]) BaueBerg(NachbarPaar[] paare)
    {
        // Stunden wie in karte.py: 3,5 km oder 350 m hinauf oder 900 m hinunter je Stunde
        var jeMeter = _jeMeter;
        static double Hoehe(int dz) => dz > 0 ? dz / 350.0 : -dz / 900.0;
        var ab = new int[N + 1];
        foreach (var p in paare) { ab[p.A + 1]++; ab[p.B + 1]++; }
        for (int i = 0; i < N; i++) ab[i + 1] += ab[i];
        var frei = (int[])ab.Clone();
        int k = paare.Length * 2;
        var ziel = new int[k]; var std = new double[k]; var lang = new float[k]; var hoch = new short[k];
        foreach (var p in paare)
        {
            int a = frei[p.A]++;
            ziel[a] = (int)p.B; hoch[a] = p.Dz; std[a] = jeMeter[p.L] + Hoehe(p.Dz); lang[a] = Math.Max((ushort)1, p.L);
        }
        foreach (var p in paare)
        {
            int b = frei[p.B]++;
            ziel[b] = (int)p.A; hoch[b] = (short)-p.Dz; std[b] = jeMeter[p.L] + Hoehe(-p.Dz); lang[b] = Math.Max((ushort)1, p.L);
        }
        var schwer = new byte[N]; var gefahr = new float[N]; var platz = new bool[N];
        var steg = new bool[N]; foreach (var r in Routen) foreach (int f in r.Felder) steg[f] = true;        // führt ein Weg über einen Bach, gibt es dort eine Brücke oder Furt, und man geht (FIX-13 E, Funde 22 und 76)
        for (int i = 0; i < N; i++)
        {
            schwer[i] = Art[i] == Wasser ? steg[i] ? (byte)1 : (byte)10 : Math.Max((byte)1, Math.Max(Fels[i], Eis[i]));
            gefahr[i] = Math.Min(8f, 2f * StufeLawine[i] + 1.5f * StufeStein[i] + 2.5f * StufeSerac[i]);
            platz[i] = Lager[i] >= 2;
        }
        return (new Berg(ab, ziel, std, lang, schwer, gefahr, Z, platz), hoch);
    }

    // ---- Fragen ------------------------------------------------------------------------------------------------------------------

    public ReadOnlySpan<int> Nachbarn(int feld) => Berg.NachbarnVon(feld);
    public bool SindNachbarn(int a, int b) => Berg.Schritt(a, b) >= 0;
    /// <summary>Kommt man mit einem Pendel von a nach b (P346)? Was in einer Route steht, gilt, sonst zählt das Gelände. Sonst null.</summary>
    public Bewegung.Pendel? PendelVon(int a, int b) => _pendel.TryGetValue((a, b), out var p) ? p : Pendeln?.Von(this, a, b);
    /// <summary>Die Regeln dafür. Sie kommen dazu, sobald sich hier jemand bewegt.</summary>
    internal Bewegung.Pendelregeln? Pendeln { get; set; }
    internal bool PendelInRoute(int a, int b) => _pendel.ContainsKey((a, b));
    internal IEnumerable<Bewegung.Pendel> PendelInRouten => _pendel.Values;
    private Dictionary<(int, int), Bewegung.Pendel> _pendel = new();

    public Route? Route(string id) => _routeNachId.GetValueOrDefault(id);
    /// <summary>Hängt an diesem Feld ein festes Seil, das zur Route gehört, etwa am Großen Turm des Mittellegigrats? Es steht in der Karte, altert nicht und reißt nicht ab (EICHEN-D).</summary>
    public bool FestesSeil(int feld) => (_festeSeile ??= Routen.SelectMany(r => r.Abschnitte.Where(a => a.Fixseile && a.FelderVon >= 0).SelectMany(a => r.Felder.Skip(a.FelderVon).Take(a.FelderBis - a.FelderVon + 1))).ToHashSet()).Contains(feld);
    private HashSet<int>? _festeSeile;
    /// <summary>Nummern der Routen an einem Berg (Kennung OBJ_...).</summary>
    public IReadOnlyList<int> RoutenAmZiel(string ziel) => _routenAmZiel.GetValueOrDefault(ziel) ?? Keine;
    /// <summary>Die Berge, zu denen es in dieser Gegend Routen gibt.</summary>
    public IReadOnlyCollection<string> Ziele => _routenAmZiel.Keys;
    /// <summary>Nummern der Routen, die über dieses Feld gehen.</summary>
    public IReadOnlyList<int> RoutenAmFeld(int feld) => AmFeld().GetValueOrDefault(feld) ?? Keine;
    /// <summary>Das wievielte Glied der Route das Feld ist, -1 wenn die Route dort nicht läuft.</summary>
    public int PlatzInRoute(int route, int feld) => PlaetzeIn(route).GetValueOrDefault(feld, -1);
    /// <summary>Der Abschnitt, zu dem ein Glied der Route gehört, null wenn keiner.</summary>
    public Abschnitt? AbschnittAn(int route, int glied) => AbschnitteIn(route)[glied] is int a and >= 0 ? Routen[route].Abschnitte[a] : null;

    /// <summary>Die Höhe, die man dem Spieler nennt. Auf einem Gipfel ist es seine wirkliche, das Feld darunter ist im Modell ein paar Meter niedriger. Sonst hätte derselbe Gipfel zwei Höhen (FIX-13, Fund 97).</summary>
    public double Hoehenangabe(int feld) { foreach (int i in OrteAmFeld(feld)) if (Orte[i] is { Art: "gipfel", Z: > 0 and var z }) return z; return Z[feld]; }
    private const double LagerlageBis = 120, LagerlageHoehe = 60;
    /// <summary>Wo ein Lager auf diesem Feld steht, in Worten, die hinter „Lager 2“ passen. Steht das Zelt gleich neben dem Platz der Karte, gilt dessen Name. null, wenn die Karte dort keinen Platz kennt.</summary>
    /// <remarks>ANNAHME: Bis 120 m daneben und 60 m höher oder tiefer ist es noch derselbe Platz.</remarks>
    public string? Lagerlage(int feld, bool englisch)
    {
if (feld < 0) return null; return OrteInDerNaehe(X[feld], Y[feld], LagerlageBis).Select(n => Orte[n]).Where(o => o.Art == "lager" && o.Lage is not null && Math.Abs(o.Z - Z[feld]) <= LagerlageHoehe).Select(o => englisch ? o.LageEnglisch : o.Lage).FirstOrDefault(l => l is not null);
    }
    /// <summary>Nummern der Orte (Gipfel, Hütten, Lager ...) auf diesem Feld.</summary>
    public IReadOnlyList<int> OrteAmFeld(int feld) => _orteAmFeld.GetValueOrDefault(feld) ?? Keine;
    /// <summary>Nummern der Orte höchstens so viele Meter entfernt (Luftlinie auf der Karte), der nächste zuerst.</summary>
    public IReadOnlyList<int> OrteInDerNaehe(double x, double y, double meter)
    {
        var l = _orteNah.Suche(x, y, meter);
        double Weit(int i) { double dx = Orte[i].X - x, dy = Orte[i].Y - y; return dx * dx + dy * dy; }
        l.RemoveAll(i => Orte[i].Art == "verweis"); l.Sort((a, b) => Weit(a) is var u && Weit(b) is var v && u != v ? u.CompareTo(v) : a.CompareTo(b));
        return l;
    }
    /// <summary>Nummern aller Gipfel samt Nebengipfeln.</summary>
    public IReadOnlyList<int> Gipfel => _gipfel;
    /// <summary>Felder, deren Mitte höchstens so viele Meter entfernt liegt (auf der Karte gemessen), nach Nummer sortiert.</summary>
    public List<int> FelderInDerNaehe(double x, double y, double meter) => _felderNah.Suche(x, y, meter);

    /// <summary>Das Wandnetz, zu dem ein Feld gehört, null wenn es Gelände von oben ist.</summary>
    public Wandnetz? WandVon(int feld) => Wand[feld] is var w and > 0 && w <= Wandnetze.Count ? Wandnetze[w - 1] : null;
    public Wandnetz? WandNachKurz(string kurz) => _wandNachKurz.GetValueOrDefault(kurz);
}
