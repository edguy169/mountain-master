using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Linien;

/// <summary>Wer eine Linie sucht, nur das, was dafür zählt.</summary>
/// <param name="Haken">Sind Haken und Trittleitern in der Packliste? Dann geht er schweren Fels mit Haken an, wo er Risse kennt (P126, P325).</param>
/// <param name="Bohrzeug">Kann er auch bohren, wo sonst nichts hält?</param>
/// <param name="HakenZeit">Wie viel schneller neueres Material ist, 1 heißt wie 1963.</param>
public readonly record struct Plankopf(Blick Blick, double Ausdauer = 5, bool Haken = false, bool Bohrzeug = false, double HakenZeit = 1)
{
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
    private readonly double[] _schwer, _gefahr, _weit;
    private readonly double[] _mal;
    private readonly float[] _aufschlag;
    private readonly bool[] _grau, _zu, _mitHaken;
    private readonly int[] _vor, _runde, _haufen, _platz, _sperre, _ziel;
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
        _schwer = new double[n]; _gefahr = new double[n]; _weit = new double[n]; _mal = new double[n]; _aufschlag = new float[n]; Array.Fill(_aufschlag, 1f);
        _grau = new bool[n]; _zu = new bool[n]; _mitHaken = new bool[n];
        _vor = new int[n]; _runde = new int[n]; _haufen = new int[n]; _platz = new int[n]; _sperre = new int[n]; _ziel = new int[n];
    }

    private (int Fassung, int Tag)? _gelesen;
    /// <summary>So oft wurde wirklich eine Karte eingelesen.</summary>
    public int Eingelesen { get; private set; }

    /// <summary>Liest seine Karte ein. Danach beziehen sich alle Fragen auf ihn und diesen Tag. Ist sie eben erst gelesen und weiß er seitdem nichts Neues, bleibt alles, wie es ist, denn das Einlesen kostet am meisten.</summary>
    public Bergbild Lies(EigeneKarte karte, in Plankopf wer, int tag = 0)
    {
        if (!ReferenceEquals(karte.Berg, _b)) throw new ArgumentException("Die Karte gehört zu einem anderen Berg", nameof(karte));
        if (_gelesen == (karte.Fassung, tag) && ReferenceEquals(Karte, karte) && Wer == wer) return this;
        _gelesen = null; Wer = wer; Karte = karte; Eingelesen++;
        karte.Schaetze(wer.Blick, _w, tag, _schwer, _gefahr, _feld);
        double gew = _w.GewichtGefahr(wer.Blick);
        for (int f = 0; f < _g.N; f++)
        {
            _grau[f] = karte.Grau(f);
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
            _zu[f] = zu; _mitHaken[f] = haken; _mal[f] = m + gew * _gefahr[f];
        }
        _gelesen = (karte.Fassung, tag);
        return this;
    }

    public static int Ganz(double wert) => (int)Math.Round(wert, MidpointRounding.AwayFromZero);

    /// <summary>Das Können, das an diesem Feld zählt: Eis, wo das Eis schwerer ist, sonst Fels.</summary>
    public double Koennen(int f) => _nurEis[f] == 1 ? Wer.Blick.Eis : Wer.Blick.Fels;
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

    private double K(int f, Suchart a) => _mal[f] * _aufschlag[f] * (_grau[f] ? 1 + a.GrauExtra : 1) * (_zu[f] && a.ZuSchwerMal > 0 ? a.ZuSchwerMal : 1);

    /// <summary>Diese Felder sind bis zum nächsten Aufruf gesperrt.</summary>
    public void Sperre(IEnumerable<int> felder) { _sperreNr++; foreach (int f in felder) _sperre[f] = _sperreNr; }
    /// <summary>Über diese Felder geht er beim nächsten Mal weniger gern, damit eine andere Linie herauskommt.</summary>
    public void Verteuere(IEnumerable<int> felder, double mal) { foreach (int f in felder) { if (_aufschlag[f] == 1f) _teurer.Add(f); _aufschlag[f] = (float)(_aufschlag[f] * mal); } }
    public void OhneAufschlag() { foreach (int f in _teurer) _aufschlag[f] = 1f; _teurer.Clear(); _sperreNr++; }

    /// <summary>Der günstigste Weg von einem der Startfelder zu einem der Ziele, null wenn es keinen gibt.</summary>
    public int[]? Suche(ReadOnlySpan<int> starts, ReadOnlySpan<int> ziele, Suchart art)
    {
        _rundeNr++; _zielNr++; _laenge = 0;
        foreach (int z in ziele) _ziel[z] = _zielNr;
        foreach (int s in starts) Trage(s, 0, -1);
        bool nieZuSchwer = art.ZuSchwerMal <= 0;
        while (_laenge > 0)
        {
            int f = Naechstes();
            double w = _weit[f];
            if (w > art.HoechstensKosten) return null;
            if (_ziel[f] == _zielNr)
            {
                int n = 1;
                for (int x = f; _vor[x] >= 0; x = _vor[x]) n++;
                var weg = new int[n];
                for (int x = f, i = n - 1; i >= 0; x = _vor[x], i--) weg[i] = x;
                return weg;
            }
            double kf = K(f, art);
            for (int s = _b.NachbarVon[f], e = _b.NachbarVon[f + 1]; s < e; s++)
            {
                int g = _b.Nachbar[s];
                if (_runde[g] == _rundeNr && _platz[g] < 0) continue;
                if (_sperre[g] == _sperreNr || (nieZuSchwer && _zu[g]) || (art.NurBekanntes && _grau[g]) || (art.Darf is not null && !art.Darf(g))) continue;
                Trage(g, w + _b.Stunden[s] * (kf + K(g, art)) / 2, f);
            }
            // Wohin er pendelt, das muss er gesehen haben
            if (art.Pendeln && (_pendel ??= Pendelnetz.Von(_g, _r.Pendeln)).TryGetValue(f, out var drueben))
                foreach (var p in drueben)
                {
                    int g = p.Nach; if (_runde[g] == _rundeNr && _platz[g] < 0) continue;
                    if (_sperre[g] == _sperreNr || _grau[g] || (nieZuSchwer && (_zu[g] || PendelDrueber(p) >= _w.ZuSchwerAb)) || (art.Darf is not null && !art.Darf(g))) continue;
                    Trage(g, w + PendelKosten(p), f);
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
    public bool Erreicht(int f) => _runde[f] == _rundeNr && _platz[f] < 0;
    public int[]? WegZu(int f)
    {
        if (!Erreicht(f)) return null;
        var l = new List<int>();
        for (int x = f; x >= 0; x = _vor[x]) l.Add(x);
        l.Reverse();
        return l.ToArray();
    }

    private void Trage(int f, double weit, int vor)
    {
        if (_runde[f] != _rundeNr) { _runde[f] = _rundeNr; _platz[f] = _laenge; _haufen[_laenge++] = f; _weit[f] = weit; _vor[f] = vor; Hoch(_platz[f]); }
        else if (_platz[f] >= 0 && weit < _weit[f]) { _weit[f] = weit; _vor[f] = vor; Hoch(_platz[f]); }
    }

    private void Hoch(int i)
    {
        int f = _haufen[i];
        while (i > 0)
        {
            int p = (i - 1) >> 2;
            if (!(_weit[f] < _weit[_haufen[p]])) break;
            _haufen[i] = _haufen[p]; _platz[_haufen[i]] = i;
            i = p;
        }
        _haufen[i] = f; _platz[f] = i;
    }

    private int Naechstes()
    {
        int oben = _haufen[0], f = _haufen[--_laenge];
        _platz[oben] = -1;
        if (_laenge > 0)
        {
            int i = 0;
            while (true)
            {
                int c = (i << 2) + 1;
                if (c >= _laenge) break;
                int m = c;
                for (int j = c + 1; j < Math.Min(c + 4, _laenge); j++) if (_weit[_haufen[j]] < _weit[_haufen[m]]) m = j;
                if (!(_weit[_haufen[m]] < _weit[f])) break;
                _haufen[i] = _haufen[m]; _platz[_haufen[i]] = i;
                i = m;
            }
            _haufen[i] = f; _platz[f] = i;
        }
        return oben;
    }
}
