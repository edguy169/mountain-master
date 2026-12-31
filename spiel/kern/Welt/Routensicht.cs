using System.Runtime.CompilerServices;

namespace MountainMaster.Kern.Welt;

/// <summary>
/// Was man von jeder Route aus sieht (P221, P222), Klasse Sicht in verfahren/spiel/wissen_lernen.py. Fünf Punkte je Route stehen für ihre Abschnitte.
/// Das ist Bauarbeit für die ganze Gegend und wird erst gerechnet, wenn jemand danach fragt. Im fertigen Spiel gehört das Ergebnis in die Dateien des Massivs.
/// </summary>
public sealed class Routensicht
{
    private static readonly double[] Punkte = { 0, .25, .5, .75, 1 };

    private readonly Gelaende _g;
    private readonly Sicht _sicht;

    /// <summary>Nummern der Routen mit Verlauf, in der Reihenfolge der Zeilen unten. Eine Route, von der nur der Name bekannt ist, kommt nicht vor.</summary>
    public int[] Routen { get; }
    /// <summary>Alle Felder, über die eine Route geht, nach Nummer sortiert.</summary>
    public int[] Felder { get; }
    /// <summary>Von wie vielen Abschnitten der Route man das Feld sieht.</summary>
    public int[][] Zahl { get; }
    /// <summary>Auf der Route oder direkt daneben.</summary>
    public bool[][] Neben { get; }
    /// <summary>Stellen in <see cref="Felder"/>, über die die Route geht.</summary>
    public int[][] Linien { get; }
    public bool[] Steinschlag { get; }
    /// <summary>Bergseite je Feld: nächster Gipfel mal 4 plus Himmelsrichtung (Nord, Ost, Süd, West).</summary>
    public int[] Seite { get; }
    /// <summary>Bergseiten, die am besten sichtbare zuerst. In dieser Reihenfolge gibt es Bilder zu kaufen (P223).</summary>
    public int[] Reihe { get; }
    private readonly Dictionary<int, (double Mittel, bool[] Zeigt, int Route)> _bilder = new();
    private readonly (double X, double Y)[] _gipfel;

    public Routensicht(Gelaende g, Sicht sicht)
    {
        _g = g; _sicht = sicht;
        Routen = g.Routen.Where(r => r.Felder.Length > 0 && r.Linie.Length > 0).Select(r => r.Nr).ToArray();
        int n = Routen.Length;
        Felder = Routen.SelectMany(r => g.Routen[r].Felder).Distinct().OrderBy(f => f).ToArray();
        var stelle = new Dictionary<int, int>();
        for (int i = 0; i < Felder.Length; i++) stelle[Felder[i]] = i;
        // Nach Kacheln von 1 km, damit man von einem Punkt aus nur ansieht, was überhaupt nah genug liegt
        var kacheln = Enumerable.Range(0, Felder.Length).GroupBy(i => (X: (int)Math.Floor(g.X[Felder[i]] / Kachel), Y: (int)Math.Floor(g.Y[Felder[i]] / Kachel))).Select(x => (x.Key.X, x.Key.Y, Stellen: x.ToArray())).ToArray();
        Zahl = new int[n][]; Neben = new bool[n][]; Linien = new int[n][];
        Parallel.For(0, n, k =>
        {
            var r = g.Routen[Routen[k]];
            var z = Zahl[k] = new int[Felder.Length];
            foreach (double q in Punkte)
            {
                var p = Sicht.Augen(r.Linie[(int)(q * (r.Linie.Length - 1))]);
                Zaehle(p, kacheln, z);
            }
            var w = Neben[k] = new bool[Felder.Length];
            foreach (int f in r.Felder)
            {
                w[stelle[f]] = true;
                foreach (int b in g.Nachbarn(f)) if (stelle.TryGetValue(b, out int i)) w[i] = true;
            }
            Linien[k] = r.Felder.Select(f => stelle[f]).Distinct().OrderBy(i => i).ToArray();
        });
        Steinschlag = Felder.Select(f => g.StufeStein[f] >= 2).ToArray();
        _gipfel = g.Gipfel.Select(o => (g.Orte[o].X, g.Orte[o].Y)).ToArray();
        Seite = Felder.Select(SeiteVon).ToArray();
        foreach (int q in Seite.Distinct().OrderBy(x => x))
        {
            var m = Enumerable.Range(0, Felder.Length).Where(i => Seite[i] == q).ToArray();
            int beste = 0, meiste = -1;
            long alle = 0;
            for (int k = 0; k < n; k++)
            {
                int c = m.Count(i => Zahl[k][i] > 0);
                alle += c;
                if (c > meiste) { meiste = c; beste = k; }
            }
            var zeigt = new bool[Felder.Length];
            foreach (int i in m) zeigt[i] = Zahl[beste][i] > 0;
            _bilder[q] = ((double)alle / ((long)n * m.Length), zeigt, beste);
        }
        Reihe = _bilder.Keys.OrderBy(q => q).OrderByDescending(q => _bilder[q].Mittel).ToArray();      // OrderBy hält Gleiche in ihrer Reihenfolge
    }

    private const double Kachel = 1000;
    private static double Weg(double p, int k) => Math.Max(0, Math.Max(k * Kachel - p, p - (k + 1) * Kachel));
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    private void Zaehle((double X, double Y, double Z) p, (int X, int Y, int[] Stellen)[] kacheln, int[] z)
    {
        double weit = _sicht.Weit + 10; foreach (var (kx, ky, stellen) in kacheln) { double x = Weg(p.X, kx), y = Weg(p.Y, ky); if (x * x + y * y > weit * weit) continue; foreach (int i in stellen) if (_sicht.Entfernung(p, Felder[i]) >= 0) z[i]++; }
    }

    public bool Sieht(int zeile, int stelle) => Zahl[zeile][stelle] > 0;

    private readonly System.Collections.Concurrent.ConcurrentDictionary<(int, int), int[]> _naechste = new();
    /// <summary>Welche Gipfel für ein Feld in diesem Quadrat von 1 km überhaupt der nächste sein können, in ihrer Reihenfolge.</summary>
    private int[] InDerNaehe(int kx, int ky) => _naechste.GetOrAdd((kx, ky), k =>
    {
        double Fern(double p, int q) => Math.Max(Math.Abs(p - q * Kachel), Math.Abs(p - (q + 1) * Kachel)); double hoechstens = double.PositiveInfinity; foreach (var (x, y) in _gipfel) { double a = Fern(x, k.Item1), b = Fern(y, k.Item2); hoechstens = Math.Min(hoechstens, a * a + b * b); }
        return Enumerable.Range(0, _gipfel.Length).Where(i => { double a = Weg(_gipfel[i].X, k.Item1), b = Weg(_gipfel[i].Y, k.Item2); return a * a + b * b <= hoechstens; }).ToArray();
    });

    /// <summary>Bergseite eines beliebigen Felds, auch abseits der Routen. Ohne Gipfel zählt nur die Himmelsrichtung.</summary>
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    public int SeiteVon(int feld)
    {
        int g = 0; double nah = double.PositiveInfinity, fx = _g.X[feld], fy = _g.Y[feld];
        foreach (int i in InDerNaehe((int)Math.Floor(fx / Kachel), (int)Math.Floor(fy / Kachel)))
        {
            double dx = fx - _gipfel[i].X, dy = fy - _gipfel[i].Y, d = dx * dx + dy * dy;
            if (d < nah) { nah = d; g = i; }
        }
        return g * 4 + (_g.Richtung[feld] * 2 + 45) % 360 / 90;
    }

    /// <summary>Von diesen Bergseiten gibt es Bilder zu kaufen, wenn es sie vom Anteil aller Seiten gibt (P80).</summary>
    public IReadOnlyList<int> GibtBild(double anteil) => Reihe[..(int)Math.Round(anteil * Reihe.Length, MidpointRounding.ToEven)];
    /// <summary>Was das Bild einer Seite von den Routenfeldern zeigt.</summary>
    public bool[] Bild(int seite) => _bilder[seite].Zeigt;

    /// <summary>Welchen Anteil der Seite man im Schnitt von einer Route aus sieht.</summary>
    public double Sichtbarkeit(int seite) => _bilder[seite].Mittel;

    /// <summary>Welche Routenfelder auf den käuflichen Bildern zu sehen sind.</summary>
    public bool[] Foto(double anteil)
    {
        var w = new bool[Felder.Length];
        foreach (int q in GibtBild(anteil)) { var b = Bild(q); for (int i = 0; i < w.Length; i++) w[i] |= b[i]; }
        return w;
    }

    public int Beste(int seite) => Routen[_bilder[seite].Route];
    private readonly Dictionary<int, int[]> _ganzeSeite = new();

    /// <summary>Alles, was man auf dem Bild einer Bergseite sieht, auch abseits der Routen: die ganze Seite, so wie man sie vom besten Platz sieht.</summary>
    public IReadOnlyList<int> BildFelder(int seite)
    {
        lock (_ganzeSeite)
        {
            if (!_ganzeSeite.TryGetValue(seite, out var f)) _ganzeSeite[seite] = f = Zeige(_g.Routen[Routen[_bilder[seite].Route]].Linie, seite);
            return f;
        }
    }

    private int[]? _seiten;
    private int[] AlleSeiten() { var s = new int[_g.N]; Parallel.For(0, _g.N / 4096 + 1, t => { for (int f = t * 4096; f < Math.Min(_g.N, (t + 1) * 4096); f++) s[f] = SeiteVon(f); }); return s; }

    /// <summary>Dasselbe wie <see cref="VonRoute"/>, nur gleich auf eine Bergseite beschränkt. So muss nicht erst die ganze Gegend angesehen werden.</summary>
    private int[] Zeige((double X, double Y, double Z)[] linie, int seite)
    {
        const int Stueck = 4096; if (linie.Length == 0) return Array.Empty<int>(); var augen = Punkte.Select(q => (int)(q * (linie.Length - 1))).Distinct().Select(i => Sicht.Augen(linie[i])).ToArray(); double weit = _sicht.Weit + 10; var teile = new List<int>[_g.N / Stueck + 1]; var seiten = _seiten ??= AlleSeiten();
        Parallel.For(0, teile.Length, t =>
        {
            var l = teile[t] = new List<int>();
            for (int f = t * Stueck; f < Math.Min(_g.N, (t + 1) * Stueck); f++)
            {
                if (seiten[f] != seite) continue; bool da = false;
                foreach (var p in augen)
                {
                    double x = _g.X[f] - p.X, y = _g.Y[f] - p.Y; if (x * x + y * y > weit * weit) continue; if (_sicht.Entfernung(p, f) >= 0) { da = true; break; }
                }
                if (da) l.Add(f);
            }
        });
        return teile.SelectMany(x => x).ToArray();
    }

    /// <summary>Alle Felder, die man von fünf Punkten einer Route aus sieht. Das zeigen die Bilder eines Freunds, der dort war (P221).</summary>
    public IReadOnlyList<int> VonRoute(int route)
    {
        var l = _g.Routen[route].Linie;
        return l.Length == 0 ? Array.Empty<int>()
            : Punkte.Select(q => (int)(q * (l.Length - 1))).Distinct().SelectMany(i => _sicht.Sichtbar(Sicht.Augen(l[i])).Select(x => x.Feld)).Distinct().OrderBy(f => f).ToArray();
    }
}

/// <summary>
/// Der kurze Weg für alle weit weg (P222): je Linie nur eine Zahl, wie viel Prozent ihnen noch unbekannt sind. Einmal beim Bauen gerechnet, danach braucht das Spiel für andere keine Felder mehr.
/// </summary>
public sealed class Vorrat
{
    public double[] Offen { get; }
    /// <summary>[von Route, Linie]</summary>
    public double[][] Daneben { get; }
    public double[][] Sichtbar { get; }
    private readonly Wissensregeln _regeln;

    public Vorrat(Routensicht s, double fotoAnteil, Wissensregeln regeln)
    {
        _regeln = regeln;
        var p = s.Foto(fotoAnteil);
        int n = s.Linien.Length;
        Offen = new double[n];
        Daneben = Enumerable.Range(0, n).Select(_ => new double[n]).ToArray();
        Sichtbar = Enumerable.Range(0, n).Select(_ => new double[n]).ToArray();
        for (int j = 0; j < n; j++)
        {
            var u = s.Linien[j].Where(i => !p[i]).ToArray();
            Offen[j] = (double)u.Length / s.Linien[j].Length;
            if (u.Length == 0) continue;
            for (int o = 0; o < n; o++)
            {
                Daneben[o][j] = (double)u.Count(i => s.Neben[o][i]) / u.Length;
                Sichtbar[o][j] = (double)u.Count(i => s.Sieht(o, i) && !s.Neben[o][i]) / u.Length;
            }
        }
    }

    /// <summary>Wie viel von dieser Linie ihm noch unbekannt ist, 0 bis 1.</summary>
    /// <param name="chronik">Route und wie oft er dort war, mit freier Sicht.</param>
    /// <param name="bild">Hat er sich die Bilder besorgt?</param>
    /// <param name="freunde">Routen, von denen ihm Freunde Bilder geben.</param>
    /// <param name="erzaehlt">Anteil, den jemand erzählt, und dessen eigenes Unbekanntes.</param>
    public double Unbekannt(int linie, IEnumerable<(int Route, int Oft)> chronik, Neugier art, bool bild = true, IReadOnlyCollection<int>? freunde = null, IEnumerable<(double Anteil, double Fremd)>? erzaehlt = null)
    {
        double a = _regeln.Nebenbei(art), g = bild ? Offen[linie] : 1;
        foreach (var (o, n) in chronik)
            if (freunde is null || !freunde.Contains(o)) g *= 1 - Daneben[o][linie] - Sichtbar[o][linie] * (1 - Math.Pow(1 - a, n));
        if (freunde is not null) foreach (int o in freunde.Distinct()) g *= 1 - Daneben[o][linie] - Sichtbar[o][linie];
        if (erzaehlt is not null) foreach (var (an, fremd) in erzaehlt) g *= 1 - an * (1 - fremd);
        return g;
    }
}
