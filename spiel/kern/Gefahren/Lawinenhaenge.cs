using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Gefahren;

/// <summary>
/// Welche Felder die Lawine eines Hangs erreicht (P101). In der Karte steht je Feld nur, wie viele Hänge es treffen, aber nicht welche. Deshalb wird es für die wenigen Hänge, auf die es ankommt, hier nachgerechnet:
/// Sie läuft in der Falllinie bergab und bleibt liegen, wo die Linie von ihrem Anfang flacher fällt als der Auslauf ihrer Stufe. Felder, auf denen laut Karte nie eine ankommt, zählen nicht.
/// Jeder Hang wird einmal gerechnet und dann nachgeschlagen.
/// </summary>
public sealed class Lawinenhaenge
{
    private readonly record struct Hang(int[] Felder, double X, double Y, double Oben, int Richtung);

    private readonly Gelaende _g;
    private readonly Gefahrenregeln _r;
    private readonly Lazy<Dictionary<uint, Hang>> _haenge;
    private readonly Dictionary<uint, Dictionary<int, double>> _weite = new();
    private readonly object _schloss = new();

    public Lawinenhaenge(Gelaende g, Gefahrenregeln r) { _g = g; _r = r; _haenge = new(Sammle); }

    private Dictionary<uint, Hang> Sammle()
    {
        var felder = new Dictionary<uint, List<int>>();
        for (int f = 0; f < _g.N; f++) if (_g.LawinenHang[f] is var h and not 0) { if (!felder.TryGetValue(h, out var l)) felder[h] = l = new(); l.Add(f); }
        return felder.ToDictionary(p => p.Key, p =>
        {
            double o = 0, n = 0; foreach (int f in p.Value) if (_g.Richtung[f] != 255) { var (s, c) = Math.SinCos(_g.Richtung[f] * Math.PI / 90); o += s * _g.Flaeche[f]; n += c * _g.Flaeche[f]; }
            // In der Karte steht die Richtung als Nord, Ost, Süd oder West
            int viertel = (int)Math.Floor((Math.Atan2(o, n) * 180 / Math.PI + 360 + 45) / 90) % 4;
            return new Hang(p.Value.ToArray(), p.Value.Average(f => (double)_g.X[f]), p.Value.Average(f => (double)_g.Y[f]), p.Value.Max(f => (double)_g.Z[f]), viertel * 2);
        });
    }

    /// <summary>Aus welcher der acht Richtungen er zählt, 0 Nord, 2 Ost, 4 Süd, 6 West.</summary>
    public int Richtung(uint hang) => _haenge.Value[hang].Richtung;
    /// <summary>Alle Hänge der Karte.</summary>
    public IReadOnlyCollection<uint> Alle => _haenge.Value.Keys;
    /// <summary>Irgendein Feld darin. Der Schnee ist im ganzen Hang derselbe.</summary>
    public int Feld(uint hang) => _haenge.Value[hang].Felder[0];

    /// <summary>Kommt eine Lawine dieser Stufe von diesem Hang bis zu diesem Feld?</summary>
    public bool Trifft(uint hang, int feld, Lawinenstufe stufe) => Weite(hang).TryGetValue(feld, out double t) && t >= _r.Auslauf(stufe) && _g.Lawinen[(int)stufe][feld] > 0;
    /// <summary>Jedes Feld, das er überhaupt erreicht.</summary>
    internal IEnumerable<int> Erreicht(uint hang) => Weite(hang).Keys;

    /// <summary>Je Feld, wie steil die Linie vom Anfang der Lawine dorthin fällt, höchstens. Im Hang selbst unendlich.</summary>
    private Dictionary<int, double> Weite(uint hang) => Weite(hang, _r.Auslauf(Lawinenstufe.SehrGross), _weite);
    private readonly Dictionary<uint, Dictionary<int, double>> _nochWeiter = new();
    private Dictionary<int, double> Weite(uint hang, double flach, Dictionary<uint, Dictionary<int, double>> gemerkt)
    {
        lock (_schloss)
        {
            if (gemerkt.TryGetValue(hang, out var w)) return w;
            w = new(); var offen = new Queue<(int Feld, int Von)>();
            foreach (int f in _haenge.Value[hang].Felder) { w[f] = double.PositiveInfinity; offen.Enqueue((f, f)); }
            while (offen.TryDequeue(out var x))
            {
                double steilstes = 0; foreach (int n in _g.Nachbarn(x.Feld)) steilstes = Math.Max(steilstes, Gefaelle(x.Feld, n));
                if (steilstes <= 0) continue;
                foreach (int n in _g.Nachbarn(x.Feld))
                {
                    if (Gefaelle(x.Feld, n) < steilstes / 2) continue;                    // sie folgt der Falllinie und läuft nicht quer
                    double t = Gefaelle(x.Von, n);
                    if (t < flach || w.TryGetValue(n, out double alt) && t < alt * 1.05) continue;
                    w[n] = t; offen.Enqueue((n, x.Von));
                }
            }
            // Neuere Karten zählen auch, was neben dem Weg liegt (KARTEN-S). Dann reicht die Bahn hier genauso weit zur Seite. Ob dort laut Karte wirklich eine ankommt, prüft Trifft
            if (_g.LawineBreitM > 0)
                foreach (var (f, t) in w.ToArray())
                {
                    var rand = new Queue<int>(); rand.Enqueue(f);
                    while (rand.TryDequeue(out int a))
                        foreach (int n in _g.Nachbarn(a))
                        {
                            double dx = (double)_g.X[n] - _g.X[f], dy = (double)_g.Y[n] - _g.Y[f]; double neu = double.IsInfinity(t) ? Math.Max(Gefaelle(f, n), flach) : t;
                            if (dx * dx + dy * dy > _g.LawineBreitM * _g.LawineBreitM || w.TryGetValue(n, out double alt) && alt >= neu) continue;
                            w[n] = neu; rand.Enqueue(n);
                        }
                }
            return gemerkt[hang] = w;
        }
    }
    private double Gefaelle(int a, int b) { double dx = (double)_g.X[a] - _g.X[b], dy = (double)_g.Y[a] - _g.Y[b], d = Math.Sqrt(dx * dx + dy * dy); return d <= 0 ? 0 : ((double)_g.Z[a] - _g.Z[b]) / d; }

    /// <summary>Kommt die Lawine nach einem Beben bis hierher? Dann läuft sie um so viele Stufen weiter aus als sonst, auch dorthin, wo laut Karte nie eine ankommt (LAWINEN L6).</summary>
    /// <param name="auslauf">So steil muss die Linie noch fallen, wenn es über die größte Stufe hinausgeht.</param>
    public bool ErreichtImBeben(uint hang, int feld, Lawinenstufe stufe, int weiter, double auslauf)
    {
        if (_g.LawinenHang[feld] == hang) return true; var h = _haenge.Value[hang]; double dx = h.X - _g.X[feld], dy = h.Y - _g.Y[feld], hoch = h.Oben - _g.Z[feld]; if (hoch <= 0 || Math.Max(0, Math.Sqrt(dx * dx + dy * dy) - _r.HangM - _g.LawineBreitM) * auslauf * .8 > hoch) return false;
        int s = (int)stufe + weiter; return s <= (int)Lawinenstufe.SehrGross ? Erfasst(hang, feld, (Lawinenstufe)s) : Erfasst(hang, feld, Lawinenstufe.SehrGross) || Weite(hang, auslauf, _nochWeiter).ContainsKey(feld);
    }

    /// <summary>Alle Hänge, deren Lawinen dieses Feld erreichen können.</summary>
    public IReadOnlyList<uint> Ueber(int feld)
    {
        lock (_schloss)
        {
            if (_ueber.TryGetValue(feld, out var r)) return r;
            double flach = _r.Auslauf(Lawinenstufe.SehrGross) * .8, x = _g.X[feld], y = _g.Y[feld], z = _g.Z[feld]; uint eigen = _g.LawinenHang[feld]; int maske = _g.LawinenRichtung[feld];
            if (_ueber.Count > 20000) _ueber.Clear();
            return _ueber[feld] = _haenge.Value.Where(p => p.Key == eigen || (maske >> p.Value.Richtung & 1) != 0 && p.Value.Oben > z && Math.Max(0, Math.Sqrt((p.Value.X - x) * (p.Value.X - x) + (p.Value.Y - y) * (p.Value.Y - y)) - _r.HangM) * flach <= p.Value.Oben - z)
                .Select(p => p.Key).Where(h => Weite(h).ContainsKey(feld)).OrderBy(h => h).ToArray();
        }
    }
    private readonly Dictionary<int, uint[]> _ueber = new();

    /// <summary>
    /// Für wie viele der Hänge, die laut Karte aus dieser Richtung kommen, steht dieser eine, höchstens für einen. Wo mehr Hänge infrage kommen, als die Karte zählt, steht jeder nur für einen Teil. Der Hang, in dem das Feld selbst liegt, zählt immer ganz.
    /// </summary>
    /// <param name="jeRichtung">So viele zählt die Karte aus seiner Richtung.</param>
    public double Anteil(uint hang, int feld, Lawinenstufe stufe, double jeRichtung)
    {
        if (!Trifft(hang, feld, stufe)) return 0;
        uint eigen = _g.LawinenHang[feld]; if (hang == eigen) return Math.Min(1, jeRichtung);
        int r = Richtung(hang), viele = 0; bool selbst = false;
        foreach (uint h in Ueber(feld)) if (Richtung(h) == r) { if (h == eigen) selbst = true; else if (Trifft(h, feld, stufe)) viele++; }
        return Math.Clamp((jeRichtung - (selbst ? 1 : 0)) / Math.Max(1, viele), 0, 1);
    }

    /// <summary>Läuft die Lawine dieses Hangs, wenn er gerade abgeht, auch über dieses Feld? Wo mehr Hänge infrage kommen, als die Karte zählt, nur, wenn er mindestens für einen halben steht.</summary>
    public bool Erfasst(uint hang, int feld, Lawinenstufe stufe) => _g.LawinenHang[feld] == hang || Trifft(hang, feld, stufe) && Anteil(hang, feld, stufe, (double)_g.Lawinen[(int)stufe][feld] / Math.Max(1, System.Numerics.BitOperations.PopCount(_g.LawinenRichtung[feld]))) >= .5;
}
