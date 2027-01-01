using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Linien;

/// <summary>Wer eine Linie sucht, nur das, was dafür zählt.</summary>
/// <param name="Haken">Sind Haken und Trittleitern in der Packliste? Dann geht er schweren Fels mit Haken an, wo er Risse kennt (P126, P325).</param>
/// <param name="Bohrzeug">Kann er auch bohren, wo sonst nichts hält?</param>
/// <param name="HakenZeit">Wie viel schneller neueres Material ist, 1 heißt wie 1963.</param>
public readonly record struct Plankopf(Blick Blick, double Ausdauer = 5, bool Haken = false, bool Bohrzeug = false, double HakenZeit = 1)
{
    /// <summary>Er plant mit dem, was Alter und Verschleiß übrig lassen (Auftrag ALTER).</summary>
    public static Plankopf Von(Entscheiden.Mitglied m, bool haken = false, bool bohrzeug = false, double hakenZeit = 1) => new(m.Blick, m.Koerper.MitAlter(Faehigkeit.Ausdauer), haken, bohrzeug, hakenZeit);
    /// <summary>Dasselbe vor der Tour, wenn es noch keinen Körper gibt.</summary>
    public static Plankopf Von(Kletterer k, Eigenschaften alle, Koerperregeln regeln, DateOnly tag, bool haken = false) => new(Blick.Von(k, alle).MitAlter(k, regeln, tag), regeln.MitAlter(k, Faehigkeit.Ausdauer, tag), haken);
    public static Plankopf Von(Kletterer k, Eigenschaften alle, bool haken = false, bool bohrzeug = false, double hakenZeit = 1) => new(Blick.Von(k, alle), k[Faehigkeit.Ausdauer], haken, bohrzeug, hakenZeit);
}

/// <summary>
/// Der Berg, wie ihn einer gerade sieht, fertig für die Suche (S4.3, P168, P179): geschätzte Schwierigkeit und Gefahr je Feld, was grau ist, wo er mit Haken muss und was ihm zu schwer ist.
/// Mit dem echten Berg rechnet hier niemand. Kosten und Grenzen sind dieselben wie in <see cref="Wegsuche"/>, dazu kommen Haken und die Suche in einem kleinen Gebiet.
/// Die Arbeitslisten werden wiederverwendet, ein Objekt gehört deshalb immer nur einem Rechengang.
/// </summary>
public sealed class Bergbild
{
    private readonly Gelaende _g;
    private readonly Berg _b;
    private readonly Wissensregeln _w;
    private readonly Feldschaetzung _feld;
    private readonly Bewegungsregeln _r;
    private readonly byte[] _nurEis, _riss;
    private readonly double[] _schwer, _gefahr;
    private readonly double[] _mal;
    private readonly float[] _aufschlag;
    private readonly bool[] _grau, _zu, _mitHaken;
    private readonly int[] _sperre, _ziel;
    private readonly Knoten[] _k;
    private (double Weit, int Feld)[] _haufen;
    /// <summary>Alles, was die Suche zu einem Feld braucht, liegt beieinander, sonst wartet sie vor allem auf den Speicher.</summary>
    private struct Knoten { public double Weit, Mal; public int Vor, Runde, Platz; public bool Grau, Zu; }
    private readonly List<int> _teurer = new();
    private Dictionary<int, Pendel[]>? _pendel;
    private int _rundeNr, _sperreNr = 1, _zielNr, _laenge;

    public Plankopf Wer { get; private set; }
    public EigeneKarte Karte { get; private set; } = null!;
    /// <summary>Seine Schätzung, 1 bis 10. Graues hat die Annahme.</summary>
    public double[] Schwer => _schwer;
    /// <summary>Wie oft dort nach seiner Meinung etwas kommt, 0 bis 10.</summary>
    public double[] Gefahr => _gefahr;
    public bool[] Grau => _grau;
    /// <summary>Dort klettert er mit Haken, weil es frei zu selten klappt.</summary>
    public bool[] MitHaken => _mitHaken;
    /// <summary>So weit über seinem Können, dass er dort nicht hingeht.</summary>
    public bool[] ZuSchwer => _zu;
    public Gelaende Gelaende => _g;

    public Bergbild(WeltAmBerg welt, Bewegungsregeln regeln)
    {
        _g = welt.Gelaende; _b = _g.Berg; _w = welt.Regeln; _feld = welt.Feldschaetzung; _r = regeln;
        int n = _g.N;
        _nurEis = new byte[n]; _riss = new byte[n];
        var form = _g.Bausteine.Select(x => (byte)regeln.Sichern.RissOhneAngabe(x)).ToArray();
        for (int f = 0; f < n; f++) { _nurEis[f] = _g.Eis[f] > _g.Fels[f] ? (byte)1 : (byte)0; _riss[f] = _g.Haken[f] > 0 ? _g.Haken[f] : form[_g.Baustein[f]]; }
        _schwer = new double[n]; _gefahr = new double[n]; _mal = new double[n]; _aufschlag = new float[n]; Array.Fill(_aufschlag, 1f);
        _grau = new bool[n]; _zu = new bool[n]; _mitHaken = new bool[n];
        _k = new Knoten[n]; _haufen = new (double, int)[n]; _sperre = new int[n]; _ziel = new int[n];
    }

    private (int Fassung, int Tag)? _gelesen;
    /// <summary>So oft wurde wirklich eine Karte eingelesen.</summary>
    public int Eingelesen { get; private set; }

    /// <summary>Liest seine Karte ein. Danach beziehen sich alle Fragen auf ihn und diesen Tag. Ist sie eben erst gelesen und weiß er seitdem nichts Neues, bleibt alles, wie es ist, denn das Einlesen kostet am meisten.</summary>
    /// <param name="nur">Nur diese Felder lesen, zum Beispiel die einer Linie. Alle anderen stimmen danach nicht, und das nächste Lesen fängt von vorn an.</param>
    public Bergbild Lies(EigeneKarte karte, in Plankopf wer, int tag = 0, IReadOnlyList<int>? nur = null)
    {
        if (!ReferenceEquals(karte.Berg, _b)) throw new ArgumentException("Die Karte gehört zu einem anderen Berg", nameof(karte));
        if (_gelesen == (karte.Fassung, tag) && ReferenceEquals(Karte, karte) && Wer == wer) return this;
        _gelesen = null; Wer = wer; Karte = karte; Eingelesen++;
        karte.Schaetze(wer.Blick, _w, tag, _schwer, _gefahr, _feld, Nur(nur));
        double gew = _w.GewichtGefahr(wer.Blick);
        for (int i = 0, alle = nur?.Count ?? _g.N; i < alle; i++)
        {
            int f = nur is null ? i : nur[i]; _grau[f] = karte.Grau(f);
            double drueber = _schwer[f] - Koennen(f), m = 1 + .25 * Math.Max(0, _schwer[f] - 1);
            bool zu = drueber >= _w.ZuSchwerAb, haken = false;
            if (wer.Haken && drueber > -1 && _g.Fels[f] >= 3 && _nurEis[f] == 0 && !_grau[f] && _g.Art[f] == Gelaende.Klettern && _r.Klappt(-drueber) <= _r.Haken.ErlaubtBis)
            {
                int riss = Riss(f);
                double wert = _r.Haken.Wert(riss);
                if ((riss < 4 || wer.Bohrzeug) && wert < _schwer[f] && wert - HakenKoennen < _w.ZuSchwerAb)
                {
                    haken = true; zu = false;
                    m *= Math.Max(1, HakenStunden(riss) / (_r.KletterMinuten(Seilart.Gesichert, Ganz(_schwer[f])) / 60));     // so viel langsamer als frei
                }
            }
            _zu[f] = zu; _mitHaken[f] = haken; _mal[f] = m + gew * _gefahr[f]; ref var k = ref _k[f]; k.Mal = _mal[f] * _aufschlag[f]; k.Grau = _grau[f]; k.Zu = zu;
        }
        if (nur is null) _gelesen = (karte.Fassung, tag);
        return this;
    }

    private IReadOnlyList<int>? _nurListe; private bool[]? _nurFeld;
    private bool[]? Nur(IReadOnlyList<int>? felder) { if (felder is null) return null; if (!ReferenceEquals(felder, _nurListe)) { _nurFeld = new bool[_g.N]; foreach (int f in felder) _nurFeld[f] = true; _nurListe = felder; } return _nurFeld; }

    public static int Ganz(double wert) => (int)Math.Round(wert, MidpointRounding.AwayFromZero);

    /// <summary>Das Können, das an diesem Feld zählt: Eis, wo das Eis schwerer ist, sonst Fels.</summary>
    public double Koennen(int f) => Wer.Blick.Fuer(_nurEis[f] == 1, _schwer[f]);
    private double HakenKoennen => _r.Haken.Fels * Wer.Blick.Fels + _r.Haken.Risiko * Wer.Blick.Risiko + _r.Haken.Ausdauer * Wer.Ausdauer;
    private double HakenStunden(int riss) => _r.Haken.Stunden(riss, Wer.HakenZeit);

    /// <summary>
    /// Was er für die Risse dort hält: 1 gute, 2 dünne, 3 kaum, 4 nur Bohrhaken. Sieht er keine (P224), rechnet er mit kaum Rissen und, wo ihm die Wand
    /// wie eine 9 vorkommt, mit Bohrhaken, denn spiegelglatter Fels geht nur so (P128, Annahme).
    /// </summary>
    public int Riss(int f) => Karte.KenntGriffe(f) ? _riss[f] : Ganz(_schwer[f]) >= 9 ? 4 : 3;

    /// <summary>Der Wert, der für ihn zählt: mit Haken der Hakenwert, sonst die Stelle frei.</summary>
    public double Wert(int f) => _mitHaken[f] ? Math.Min(_schwer[f], _r.Haken.Wert(Riss(f))) : _schwer[f];
    /// <summary>So weit liegt ein Feld über seinem Können (unter 0 ist es leicht für ihn).</summary>
    public double Drueber(int f) => _mitHaken[f] ? Wert(f) - HakenKoennen : _schwer[f] - Koennen(f);

    // ---- Zeit nach seiner Meinung ----------------------------------------------------------------------------------------------------

    /// <summary>Stunden für eine Kette von Feldern, wie er sie schätzt: gehen, gesichert klettern oder mit Haken. Ohne Last, Pausen und Gefahren, genau rechnet die Bewegung (S3).</summary>
    /// <param name="steckt">Anteil des Felds, in dem Haken stecken, von denen er weiß.</param>
    public double Stunden(IReadOnlyList<int> felder, int jahr, Func<int, double>? steckt = null)
    {
        if (felder.Count < 2) return 0;
        double t = 0, gehen = _r.GehMischung(Wer.Ausdauer, Wer.Blick.Eis, Wer.Blick.Orientierung, false);
        int vorher = -1;
        foreach (var x in Weg.Glieder(_g, felder, 1))
        {
            int f = x.Feld; if (vorher >= 0 && !_g.SindNachbarn(vorher, f) && _g.PendelVon(vorher, f) is not null) { vorher = f; t += _r.Pendeln.Ablassen + _r.Pendeln.Versuch + _r.Pendeln.Hinueberlassen; continue; }
            vorher = f;
            if (_mitHaken[f])
            {
                double da = steckt?.Invoke(f) ?? 0;
                t += x.LaengeM / 100 * (da * HakenStunden(0) + (1 - da) * HakenStunden(Riss(f)));
            }
            else if (_schwer[f] < _r.KletternAb) t += _r.GehStunden(gehen, x.LaengeM, x.Hoehenmeter) * _r.BodenMal(Math.Min(2, Ganz(_schwer[f])), Untergrund.Fest, Schneestufe.Keiner, false);
            else t += x.LaengeM / 100 * _r.KletterMinuten(Seilart.Gesichert, Ganz(_schwer[f])) / 60 * _r.SummeZeit(-Drueber(f)) * _r.JahrMal(jahr);
        }
        return t;
    }

    /// <summary>Gefahr einer Linie von 0 bis 100, wie in <see cref="Wegsuche.LinieGefahr"/>.</summary>
    public double LinieGefahr(IReadOnlyList<int> felder)
    {
        double summe = 0, hoch = 0;
        foreach (int f in felder) { summe += _gefahr[f]; hoch = Math.Max(hoch, _gefahr[f]); }
        return Math.Clamp(summe / felder.Count * 6 + hoch * 4, 0, 100);
    }

    // ---- Suche ---------------------------------------------------------------------------------------------------------------------------

    /// <summary>Was bei einer Suche gilt.</summary>
    public sealed class Suchart
    {
        /// <summary>So viel mal teurer ist Graues, 0 heißt gleich.</summary>
        public double GrauExtra { get; init; }
        /// <summary>Nur über Felder, die er kennt.</summary>
        public bool NurBekanntes { get; init; }
        /// <summary>Zu Schweres geht zur Not auch und kostet so viel mal mehr. 0 heißt nie.</summary>
        public double ZuSchwerMal { get; init; }
        /// <summary>Nur Felder, für die das stimmt.</summary>
        public Func<int, bool>? Darf { get; init; }
        /// <summary>Denkt er auch ans Hinüberpendeln (P346)? Wer eine Linie durch eine Wand sucht, ja, wer einen Weg zu Fuß sucht, nicht.</summary>
        public bool Pendeln { get; init; }
        /// <summary>Weiter wird nicht gesucht.</summary>
        public double HoechstensKosten { get; init; } = double.PositiveInfinity;
        /// <summary>Was es von jedem Feld bis zum Ziel mindestens kostet. Felder, über die der Weg zu lang würde, schaut sie dann gar nicht erst an.</summary>
        internal double[]? Mindestens { get; init; }
    }

    /// <summary>Kosten einer Kette wie in der Suche, um zwei Wege zu vergleichen.</summary>
    public double Kosten(ReadOnlySpan<int> felder, Suchart art)
    {
        double t = 0;
        for (int i = 1; i < felder.Length; i++)
        {
            int s = _b.Schritt(felder[i - 1], felder[i]); if (s < 0) { t += _g.PendelVon(felder[i - 1], felder[i]) is { } p ? PendelKosten(p) : 0; continue; }
            t += _b.Stunden[s] * (K(felder[i - 1], art) + K(felder[i], art)) / 2;
        }
        return t;
    }

    /// <summary>Was ein Pendel in der Suche kostet. Es dauert eine feste Zeit und zählt wie eine Stelle mit seinem Wert, dazu kommt, was das Ziel für ihn besonders macht.</summary>
    private double PendelKosten(Pendel p) => _r.Pendeln.SuchStunden * (1 + .25 * (_r.Pendeln.Wert(p.SeitlichM) - 1)) * _aufschlag[p.Nach];
    /// <summary>So weit liegt ein Pendel über seinem Können.</summary>
    public double PendelDrueber(Pendel p) => _r.Pendeln.Wert(p.SeitlichM) - Wer.Blick.Fels;

    /// <summary>Über diese Felder geht keine Suche, dort ist der Fels weg (WM-KIND). Ohne Kindheit immer leer.</summary>
    public IReadOnlySet<int>? Gesperrt { get; set; }

    private double K(int f, Suchart a) => _mal[f] * _aufschlag[f] * (_grau[f] ? 1 + a.GrauExtra : 1) * (_zu[f] && a.ZuSchwerMal > 0 ? a.ZuSchwerMal : 1);

    private static double K(in Knoten k, double grau, double zu) => k.Mal * (k.Grau ? grau : 1) * (k.Zu ? zu : 1);

    /// <summary>Diese Felder sind bis zum nächsten Aufruf gesperrt.</summary>
    public void Sperre(IEnumerable<int> felder) { _sperreNr++; foreach (int f in felder) _sperre[f] = _sperreNr; }
    /// <summary>Über diese Felder geht er beim nächsten Mal weniger gern, damit eine andere Linie herauskommt.</summary>
    public void Verteuere(IEnumerable<int> felder, double mal) { foreach (int f in felder) { if (_aufschlag[f] == 1f) _teurer.Add(f); _aufschlag[f] = (float)(_aufschlag[f] * mal); _k[f].Mal = _mal[f] * _aufschlag[f]; } }
    public void OhneAufschlag() { foreach (int f in _teurer) { _aufschlag[f] = 1f; _k[f].Mal = _mal[f]; } _teurer.Clear(); _sperreNr++; }

    private Func<int, bool>? Mit(Func<int, bool>? darf) => Gesperrt is not { Count: > 0 } weg ? darf : f => !weg.Contains(f) && (darf is null || darf(f));

    /// <summary>Der günstigste Weg von einem der Startfelder zu einem der Ziele, null wenn es keinen gibt.</summary>
    public int[]? Suche(ReadOnlySpan<int> starts, ReadOnlySpan<int> ziele, Suchart art)
    {
        _rundeNr++; _zielNr++; _laenge = 0;
        foreach (int z in ziele) _ziel[z] = _zielNr;
        foreach (int s in starts) Trage(ref _k[s], s, 0, -1);
        bool nieZuSchwer = art.ZuSchwerMal <= 0, nurBekanntes = art.NurBekanntes; double grau = 1 + art.GrauExtra, zuMal = nieZuSchwer ? 1 : art.ZuSchwerMal; var darf = Mit(art.Darf); int runde = _rundeNr; var rest = art.Mindestens; double bis = art.HoechstensKosten;
        var pendel = art.Pendeln ? _pendel ??= Pendelnetz.Von(_g, _r.Pendeln) : null; var (von, nachbar, stunden) = (_b.NachbarVon, _b.Nachbar, _b.Stunden);
        while (_laenge > 0)
        {
            int f = Naechstes();
            ref var kf = ref _k[f]; double w = kf.Weit;
            if (w > art.HoechstensKosten) return null;
            if (_ziel[f] == _zielNr)
            {
                int n = 1;
                for (int x = f; _k[x].Vor >= 0; x = _k[x].Vor) n++;
                var weg = new int[n];
                for (int x = f, i = n - 1; i >= 0; x = _k[x].Vor, i--) weg[i] = x;
                return weg;
            }
            double k1 = K(kf, grau, zuMal);
            for (int s = von[f], e = von[f + 1]; s < e; s++)
            {
                int g = nachbar[s]; ref var kg = ref _k[g];
                if (kg.Runde == runde && kg.Platz < 0) continue;
                if (_sperre[g] == _sperreNr || nieZuSchwer && kg.Zu || nurBekanntes && kg.Grau) continue; if (rest is not null && w + rest[g] * Sicher > bis) continue; if (darf is not null && !darf(g)) continue;
                Trage(ref kg, g, w + stunden[s] * (k1 + K(kg, grau, zuMal)) / 2, f);
            }
            // Wohin er pendelt, das muss er gesehen haben
            if (pendel is not null && pendel.TryGetValue(f, out var drueben))
                foreach (var p in drueben)
                {
                    int g = p.Nach; ref var kg = ref _k[g]; if (kg.Runde == runde && kg.Platz < 0) continue;
                    if (_sperre[g] == _sperreNr || kg.Grau || nieZuSchwer && (kg.Zu || PendelDrueber(p) >= _w.ZuSchwerAb) || darf is not null && !darf(g)) continue;
                    Trage(ref kg, g, w + PendelKosten(p), f);
                }
        }
        return null;
    }

    /// <summary>Von einem Feld zu vielen Zielen in einem Zug, je Ziel der günstigste Weg oder null.</summary>
    public int[]?[] SucheAlle(int start, IReadOnlyList<int> ziele, Suchart art)
    {
        SucheAlles(new[] { start }, art);
        var aus = new int[ziele.Count][];
        for (int k = 0; k < aus.Length; k++) if (WegZu(ziele[k]) is { } w) aus[k] = w;
        return aus;
    }

    /// <summary>Sucht alles, was er von dort erreicht. Danach sagt <see cref="WegZu"/> den günstigsten Weg zu jedem Feld, bis zur nächsten Suche.</summary>
    public void SucheAlles(ReadOnlySpan<int> starts, Suchart art) => Suche(starts, ReadOnlySpan<int>.Empty, art);     // ohne Ziel läuft sie durch, bis alles Erreichbare gefunden ist
    public bool Erreicht(int f) => _k[f].Runde == _rundeNr && _k[f].Platz < 0;
    public int[]? WegZu(int f)
    {
        if (!Erreicht(f)) return null;
        var l = new List<int>();
        for (int x = f; x >= 0; x = _k[x].Vor) l.Add(x);
        l.Reverse();
        return l.ToArray();
    }

    private void Trage(ref Knoten k, int f, double weit, int vor)
    {
        if (k.Runde != _rundeNr) { k.Runde = _rundeNr; k.Platz = _laenge++; }
        else if (k.Platz < 0 || !(weit < k.Weit)) return;
        k.Weit = weit; k.Vor = vor; Hoch(k.Platz, weit, f);
    }

    // ---- Geleitete Suche für die Suchreihe ------------------------------------------------------------------------------------------------

    /// <summary>Rechnet beim Betreten schon aus, was sonst die erste Suche aufhält.</summary>
    public void Bereite()
    {
        _pendel ??= Pendelnetz.Von(_g, _r.Pendeln); _pendelHer ??= _pendel.Values.SelectMany(x => x).GroupBy(p => p.Nach).ToDictionary(x => x.Key, x => x.ToArray()); _hin ??= new double[_g.N]; _hinRunde ??= new int[_g.N];
        _knapp ??= Knappe.GetValue(_g.Feldgrund, _ =>
        {
            var knapp = new List<(int, int, double)>(); var (von, nachbar, stunden) = (_b.NachbarVon, _b.Nachbar, _b.Stunden);
            for (int f = 0; f < _g.N; f++) for (int s = von[f]; s < von[f + 1]; s++) if (stunden[s] < Luft * Geradeaus(f, nachbar[s])) knapp.Add((f, nachbar[s], stunden[s])); return knapp.ToArray();
        });
    }

    /// <summary>So viel von der geraden Strecke rechnet die erste Suche als Mindestes. Die Felder liegen selten näher beieinander, als ihre Mitten vermuten lassen, die wenigen stehen in _knapp.</summary>
    private const double Luft = .9;
    private (int Von, int Nach, double Stunden)[]? _knapp; private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Welt.Gelaende, (int Von, int Nach, double Stunden)[]> Knappe = new();
    /// <summary>Stunden für den geraden Weg über leichtes Gelände, wie in Gelaende.BaueBerg ohne das Hinunter. Schneller geht es nirgends.</summary>
    private double Geradeaus(int a, int b) { double x = _g.X[a] - _g.X[b], y = _g.Y[a] - _g.Y[b]; return Math.Max(0, _g.Z[b] - _g.Z[a]) / 350.0 + Math.Sqrt(x * x + y * y) / 3500; }

    /// <summary>Was es von jedem Feld bis zum nächsten Ziel mindestens kostet, bevor jemand gesucht hat: der gerade Weg. Kein Schritt kommt dem Ziel näher, als er kostet, das braucht die geleitete Suche.</summary>
    internal double[] Luftlinie(int ziel)
    {
        // Hängt nur am Gelände. Ferne Seilschaften suchen auf derselben Route immer wieder um dieselbe Stelle herum
        if (_luft.TryGetValue(ziel, out var h)) return h; if (_luft.Count >= 24) _luft.Clear(); return _luft[ziel] = Luftlinie(new[] { ziel });
    }
    private readonly Dictionary<int, double[]> _luft = new();
    internal double[] Luftlinie(int[] ziele)
    {
        Bereite(); var h = new double[_g.N]; var (X, Y, Z) = (_g.X, _g.Y, _g.Z); double x0 = ziele.Min(z => X[z]), x1 = ziele.Max(z => X[z]), y0 = ziele.Min(z => Y[z]), y1 = ziele.Max(z => Y[z]), tief = ziele.Min(z => Z[z]);
        // Bei mehreren Zielen bis zu dem Rechteck, in dem sie liegen, und bis zur Höhe des tiefsten
        for (int f = 0; f < h.Length; f++) { double x = Math.Max(0, Math.Max(x0 - X[f], X[f] - x1)), y = Math.Max(0, Math.Max(y0 - Y[f], Y[f] - y1)); h[f] = Luft * (Math.Max(0, tief - Z[f]) / 350 + Math.Sqrt(x * x + y * y) / 3500); }
        var offen = new Stack<int>(); foreach (var (a, b, std) in _knapp!) if (h[a] > std + h[b]) { h[a] = std + h[b]; offen.Push(a); }
        while (offen.TryPop(out int f))
        {
            for (int s = _b.NachbarVon[f], e = _b.NachbarVon[f + 1]; s < e; s++) { int g = _b.Nachbar[s]; double neu = h[f] + _b.Stunden[s] + _g.SchrittHoehe[s] * Umgekehrt; if (h[g] > neu) { h[g] = neu; offen.Push(g); } }
            if (_pendelHer!.TryGetValue(f, out var her)) foreach (var p in her) if (h[p.Von] > h[f] + _r.Pendeln.SuchStunden) { h[p.Von] = h[f] + _r.Pendeln.SuchStunden; offen.Push(p.Von); }
        }
        return h;
    }
    /// <summary>Je Meter Höhe so viele Stunden mehr, wenn man einen Schritt andersherum geht: aus hinauf wird hinunter.</summary>
    private const double Umgekehrt = 1 / 900.0 - 1 / 350.0;

    /// <summary>Etwas weniger als das Mindeste, damit das Runden nie einen besseren Weg verdeckt.</summary>
    private const double Sicher = 1 - 1e-9;
    /// <summary>Ab so vielen angesehenen Feldern behält die geleitete Suche ihre eigenen Messungen. Ausprobiert am Everest, K2, Manaslu und Minya Konka.</summary>
    private const int VielAb = 20_000;
    private Dictionary<int, Pendel[]>? _pendelHer;
    private double[]? _hin; private int[]? _hinRunde; private readonly List<int> _fertig = new();

    /// <summary>
    /// Derselbe Weg wie mit <see cref="Suche"/> (mit Pendeln, Graues kostet mehr), aber zuerst wird dort gesucht, wo der ganze Weg am kürzesten werden kann. null, wenn es keinen gibt.
    /// Mindestens sagt zu jedem Feld, was es bis dorthin mindestens kostet, von den Zielen oder von den Starts aus. Gesucht wird von der anderen Seite her. Danach ist Mindestens genauer: Wo sie war, kostet es bis dorthin so viel wie der ganze Weg ohne den Rest.
    /// Hat sie viel angesehen, lohnt es sich, stattdessen das zu behalten, was sie dabei gemessen hat, dann gilt Mindestens ab jetzt von der anderen Seite.
    /// </summary>
    internal (int[]? Weg, double Kosten) SucheGeleitet(int[] starts, int[] ziele, double grauExtra, Func<int, bool>? darf, double[] mindestens, ref bool vonZielen, bool erste = false)
    {
        darf = Mit(darf);
        Bereite(); var (hin, hinRunde, her, hinaus) = (_hin!, _hinRunde!, _pendelHer!, _pendel!); bool vor = vonZielen;
        int runde = ++_rundeNr; _zielNr++; _laenge = 0; _fertig.Clear(); double grau = 1 + grauExtra, kosten = -1; var (von, nachbar, stunden, hoch) = (_b.NachbarVon, _b.Nachbar, _b.Stunden, _g.SchrittHoehe);
        double Noch(int f) => Math.Max(0, mindestens[f]) * Sicher;
        bool Betretbar(int f) => !_k[f].Zu && (darf is null || darf(f)) || !vor && _ziel[f] == _zielNr;                  // wo er losgeht, steht er schon
        foreach (int s in vor ? ziele : starts) _ziel[s] = _zielNr;
        foreach (int z in vor ? starts : ziele) if (vor || Betretbar(z)) Nimm(ref _k[z], z, 0, -1, mindestens);
        while (_laenge > 0)
        {
            int f = Naechstes(); ref var kf = ref _k[f]; double w = kf.Weit; hin[f] = w; hinRunde[f] = runde; _fertig.Add(f); if (_ziel[f] == _zielNr) { kosten = w; break; }
            double k1 = K(kf, grau, 1);
            for (int s = von[f], e = von[f + 1]; s < e; s++)
            {
                int g = nachbar[s]; ref var kg = ref _k[g]; if (kg.Runde == runde && kg.Platz < 0 || !Betretbar(g)) continue;
                double std = stunden[s]; if (!vor) std += hoch[s] * Umgekehrt;
                Nimm(ref kg, g, w + std * (k1 + K(kg, grau, 1)) / 2, f, mindestens);
            }
            if ((vor || !kf.Grau) && (vor ? hinaus : her).TryGetValue(f, out var pendel))
                foreach (var p in pendel)
                {
                    int g = vor ? p.Nach : p.Von; ref var kg = ref _k[g]; if (kg.Runde == runde && kg.Platz < 0 || vor && kg.Grau || PendelDrueber(p) >= _w.ZuSchwerAb || !Betretbar(g)) continue; Nimm(ref kg, g, w + PendelKosten(p), f, mindestens);
                }
        }
        if (kosten < 0) return (null, 0); double ganz = kosten * (1 - 1e-12);
        if (!erste && _fertig.Count <= VielAb) foreach (int f in _fertig) mindestens[f] = Math.Max(mindestens[f], ganz - hin[f]);
        else { for (int f = 0; f < mindestens.Length; f++) mindestens[f] = hinRunde[f] == runde ? hin[f] : ganz - Noch(f); vonZielen = !vor; }
        if (vor) return (WegZu(_fertig[^1])!, kosten);

        // Rückwärts ist die Summe anders gerundet. Zwischen gleich guten Wegen entscheidet deshalb immer die Suche vorwärts, jetzt nur noch über die Felder, die eben drankamen
        int zurueck = runde; runde = ++_rundeNr; _zielNr++; _laenge = 0; foreach (int z in ziele) _ziel[z] = _zielNr;
        foreach (int s in starts) if (hinRunde[s] == zurueck) Nimm(ref _k[s], s, 0, -1, hin);
        while (true)
        {
            int f = Naechstes(); ref var kf = ref _k[f]; double w = kf.Weit; if (_ziel[f] == _zielNr) return (WegZu(f)!, kosten); double k1 = K(kf, grau, 1);
            for (int s = von[f], e = von[f + 1]; s < e; s++)
            {
                int g = nachbar[s]; if (hinRunde[g] != zurueck) continue; ref var kg = ref _k[g]; if (kg.Runde == runde && kg.Platz < 0 || kg.Zu || darf is not null && !darf(g)) continue;
                Nimm(ref kg, g, w + stunden[s] * (k1 + K(kg, grau, 1)) / 2, f, hin);
            }
            if (hinaus.TryGetValue(f, out var drueben))
                foreach (var p in drueben) { int g = p.Nach; if (hinRunde[g] != zurueck) continue; ref var kg = ref _k[g]; if (kg.Runde == runde && kg.Platz < 0 || kg.Grau || kg.Zu || PendelDrueber(p) >= _w.ZuSchwerAb || darf is not null && !darf(g)) continue; Nimm(ref kg, g, w + PendelKosten(p), f, hin); }
        }
    }

    /// <summary>Wie <see cref="Trage"/>, nur kommt zuerst dran, wo bisher und noch zusammen am wenigsten sind. Zwischen gleich guten Vorgängern gilt der nähere, so wie es ohne Leitung wäre.</summary>
    private void Nimm(ref Knoten k, int f, double weit, int vor, double[] mindestens)
    {
        if (k.Runde != _rundeNr) { k.Runde = _rundeNr; k.Platz = _laenge++; }
        else if (k.Platz < 0 || !(weit < k.Weit)) { if (k.Platz >= 0 && weit == k.Weit && vor >= 0 && k.Vor >= 0 && _k[vor].Weit < _k[k.Vor].Weit) k.Vor = vor; return; }
        k.Weit = weit; k.Vor = vor; Hoch(k.Platz, weit + Math.Max(0, mindestens[f]) * Sicher, f);
    }

    private void Hoch(int i, double weit, int f)
    {
        var h = _haufen; var k = _k;
        while (i > 0)
        {
            int p = (i - 1) >> 2;
            if (!(weit < h[p].Weit)) break;
            h[i] = h[p]; k[h[i].Feld].Platz = i;
            i = p;
        }
        h[i] = (weit, f); k[f].Platz = i;
    }

    private int Naechstes()
    {
        var h = _haufen; var k = _k; int oben = h[0].Feld, n = --_laenge; var (weit, f) = h[n];
        k[oben].Platz = -1;
        if (n > 0)
        {
            int i = 0;
            while (true)
            {
                int c = (i << 2) + 1;
                if (c >= n) break;
                int m = c;
                for (int j = c + 1, e = Math.Min(c + 4, n); j < e; j++) if (h[j].Weit < h[m].Weit) m = j;
                if (!(h[m].Weit < weit)) break;
                h[i] = h[m]; k[h[i].Feld].Platz = i;
                i = m;
            }
            h[i] = (weit, f); k[f].Platz = i;
        }
        return oben;
    }
}
