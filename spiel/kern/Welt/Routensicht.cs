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
        Zahl = new int[n][]; Neben = new bool[n][]; Linien = new int[n][];
        Parallel.For(0, n, k =>
        {
            var r = g.Routen[Routen[k]];
            var z = Zahl[k] = new int[Felder.Length];
            foreach (double q in Punkte)
            {
                var p = Sicht.Augen(r.Linie[(int)(q * (r.Linie.Length - 1))]);
                for (int i = 0; i < Felder.Length; i++) if (sicht.Entfernung(p, Felder[i]) >= 0) z[i]++;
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

    public bool Sieht(int zeile, int stelle) => Zahl[zeile][stelle] > 0;

    /// <summary>Bergseite eines beliebigen Felds, auch abseits der Routen. Ohne Gipfel zählt nur die Himmelsrichtung.</summary>
    public int SeiteVon(int feld)
    {
        int g = 0;
        double nah = double.PositiveInfinity;
        for (int i = 0; i < _gipfel.Length; i++)
        {
            double dx = _g.X[feld] - _gipfel[i].X, dy = _g.Y[feld] - _gipfel[i].Y, d = dx * dx + dy * dy;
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

    private readonly Dictionary<int, int[]> _ganzeSeite = new();

    /// <summary>Alles, was man auf dem Bild einer Bergseite sieht, auch abseits der Routen: die ganze Seite, so wie man sie vom besten Platz sieht.</summary>
    public IReadOnlyList<int> BildFelder(int seite)
    {
        lock (_ganzeSeite)
        {
            if (!_ganzeSeite.TryGetValue(seite, out var f)) _ganzeSeite[seite] = f = VonRoute(Routen[_bilder[seite].Route]).Where(x => SeiteVon(x) == seite).ToArray();
            return f;
        }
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
