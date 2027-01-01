namespace MountainMaster.Kern.Welt;

/// <summary>Eine Linie auf der Karte dessen, der sie sucht. Alle Zahlen sind seine Schätzung.</summary>
/// <param name="Grau">Anteil der Felder, die er nie gesehen hat.</param>
/// <param name="Luecken">Zusammenhängende graue Stücke, dort müsste man erst nachsehen.</param>
/// <param name="Geht">Ist wenig genug unbekannt, dass er sich traut?</param>
public sealed record Linie(int[] Felder, double Stunden, double Gefahr, double Schwerste, double Grau, IReadOnlyList<int[]> Luecken, bool Geht);

/// <summary>Ein Ausweg, wenn auf einer Expedition etwas kaputtgeht, so wie ihn der Leiter auf seiner Karte sieht (P171, P178).</summary>
public sealed record AuswegAufDerKarte(Auswegart Art, double Tage, double Gefahr, int[] Felder);
public enum Auswegart { Reparieren, WenigerLager, AndereRoute, ErstErkunden }

/// <summary>Eine Möglichkeit unterwegs, aus der eigenen Karte (P170).</summary>
public sealed record WegUnterwegs(Unterwegsart Art, int[] Felder, double Stunden, double Chance, double Summe, bool Nacht)
{
    public bool ZumZiel => Art != Unterwegsart.Zurueck;
}
public enum Unterwegsart { Weiter, Umweg, Zurueck }

/// <summary>
/// Die Wegsuche auf der eigenen Karte (P168, P179): derselbe Planer für Spieler, Partner und alle anderen, jeder mit seinem Wissen und Können.
/// Gegenstück zu wege, auswege und unterwegs in verfahren/spiel/karte.py. Die Arbeitslisten werden wiederverwendet, deshalb gehört ein Objekt immer nur einem Rechengang.
/// </summary>
public sealed class Wegsuche
{
    private readonly Berg _b;
    private readonly Wissensregeln _w;
    private readonly Feldschaetzung? _feld;
    private readonly byte[]? _nurEis;
    private readonly double[] _schwer, _gefahr, _mal, _aufschlag, _k, _weit;
    private readonly bool[] _zu, _grau;
    private readonly int[] _vor, _runde, _haufen, _platz;
    private int _rundeNr, _haufenLaenge;

    /// <summary>
    /// Feste Länge je Schritt in Metern für die Stunden einer Linie. Das braucht nur das Testgelände mit seinem Raster von 60 m, am echten Berg zählt die echte Länge.
    /// </summary>
    public double? FesteSchrittlaenge { get; init; }

    public Wegsuche(Berg berg, Wissensregeln regeln)
    {
        _b = berg; _w = regeln;
        int n = berg.N;
        _schwer = new double[n]; _gefahr = new double[n]; _mal = new double[n]; _aufschlag = new double[n]; _k = new double[n]; _weit = new double[n];
        _zu = new bool[n]; _grau = new bool[n]; _vor = new int[n]; _runde = new int[n]; _haufen = new int[n]; _platz = new int[n];
    }

    /// <summary>Für eine Gegend: Können zählt je Feld für Fels oder Eis, und Schweres schätzt man aus der Ferne nach Steilheit und Form.</summary>
    public Wegsuche(Gelaende g, Feldschaetzung feld, Wissensregeln regeln) : this(g.Berg, regeln)
    {
        _feld = feld;
        _nurEis = new byte[g.N];
        for (int f = 0; f < g.N; f++) _nurEis[f] = g.Eis[f] > g.Fels[f] ? (byte)1 : (byte)0;
    }

    /// <summary>Wie er die Felder schätzt, nach dem letzten <see cref="Lies"/>.</summary>
    public double[] Schwer => _schwer;
    public double[] Gefahr => _gefahr;

    /// <summary>Liest seine Karte ein.</summary>
    public void Lies(EigeneKarte karte, Blick wer, int tag)
    {
        karte.Schaetze(wer, _w, tag, _schwer, _gefahr, _feld);
        for (int f = 0; f < _b.N; f++) _grau[f] = karte.Grau(f);
    }

    private double Koennen(Blick wer, bool? eis, int feld) => wer.Fuer(eis ?? _nurEis is not null && _nurEis[feld] == 1, _schwer[feld]);

    // ---- Kürzester Weg -----------------------------------------------------------------------------------------------------------------------

    private bool Kleiner(int a, int b) => _weit[a] < _weit[b];

    private void Hoch(int i)
    {
        int f = _haufen[i];
        while (i > 0)
        {
            int p = (i - 1) >> 2;
            if (!Kleiner(f, _haufen[p])) break;
            _haufen[i] = _haufen[p]; _platz[_haufen[i]] = i;
            i = p;
        }
        _haufen[i] = f; _platz[f] = i;
    }

    private int Naechstes()
    {
        int oben = _haufen[0], f = _haufen[--_haufenLaenge];
        _platz[oben] = -1;
        if (_haufenLaenge > 0)
        {
            int i = 0;
            while (true)
            {
                int c = (i << 2) + 1;
                if (c >= _haufenLaenge) break;
                int m = c;
                for (int j = c + 1; j < Math.Min(c + 4, _haufenLaenge); j++) if (Kleiner(_haufen[j], _haufen[m])) m = j;
                if (!Kleiner(_haufen[m], f)) break;
                _haufen[i] = _haufen[m]; _platz[_haufen[i]] = i;
                i = m;
            }
            _haufen[i] = f; _platz[f] = i;
        }
        return oben;
    }

    private void Beginne(int start)
    {
        _rundeNr++;
        _haufenLaenge = 0;
        Trage(start, 0, -1);
    }

    private void Trage(int f, double weit, int vor)
    {
        if (_runde[f] != _rundeNr) { _runde[f] = _rundeNr; _platz[f] = _haufenLaenge; _haufen[_haufenLaenge++] = f; _weit[f] = weit; _vor[f] = vor; Hoch(_platz[f]); }
        else if (_platz[f] >= 0 && weit < _weit[f]) { _weit[f] = weit; _vor[f] = vor; Hoch(_platz[f]); }
    }

    /// <summary>Sucht vom Start aus, bis das Ziel erreicht ist. Durch zu Schweres führt kein Weg, nur vom Start weg darf man.</summary>
    private int[]? Kuerzester(int start, int ziel)
    {
        Beginne(start);
        while (_haufenLaenge > 0)
        {
            int f = Naechstes();
            if (f == ziel)
            {
                int n = 1;
                for (int x = f; _vor[x] >= 0; x = _vor[x]) n++;
                var weg = new int[n];
                for (int x = f, i = n - 1; i >= 0; x = _vor[x], i--) weg[i] = x;
                return weg;
            }
            if (_zu[f] && f != start) continue;
            double kf = _k[f], w = _weit[f];
            for (int s = _b.NachbarVon[f]; s < _b.NachbarVon[f + 1]; s++)
            {
                int g = _b.Nachbar[s];
                if (!_zu[g]) Trage(g, w + _b.Stunden[s] * (kf + _k[g]) / 2, f);
            }
        }
        return null;
    }

    // ---- Linien -------------------------------------------------------------------------------------------------------------------------------

    /// <summary>
    /// Bis zu drei verschiedene Linien auf seiner Karte, die beste zuerst. Er macht Umwege um das Graue, bis wenig genug unbekannt ist.
    /// </summary>
    /// <param name="eis">Welches Können zählt: ja Eis, nein Fels, ohne Angabe je Feld das passende.</param>
    /// <param name="meiden">Felder, über die er nicht will.</param>
    /// <param name="spur">Felder mit Spur, dort geht es schneller.</param>
    /// <param name="grauEgal">Zurück geht es immer, auch durch Unbekanntes.</param>
    public List<Linie> Wege(EigeneKarte karte, Blick wer, int start, int ziel, bool? eis = null, IEnumerable<int>? meiden = null, int wieviele = 3, IEnumerable<int>? spur = null, bool grauEgal = false, int tag = 0)
    {
        Lies(karte, wer, tag);
        int n = _b.N;
        double gew = _w.GewichtGefahr(wer), erlaubt = _w.GrauHoechstens(wer);
        for (int f = 0; f < n; f++)
        {
            _zu[f] = _schwer[f] - Koennen(wer, eis, f) >= _w.ZuSchwerAb;
            _mal[f] = 1 + .25 * Math.Max(0, _schwer[f] - 1) + gew * _gefahr[f];
        }
        if (meiden is not null) foreach (int f in meiden) _zu[f] = true;
        if (spur is not null) foreach (int f in spur.Distinct()) _mal[f] *= _w.SpurStundenMal;
        Array.Fill(_aufschlag, 1.0);
        var aus = new List<Linie>();
        var gesehen = new List<HashSet<int>>();
        var umwege = grauEgal ? new[] { 0 } : new[] { 0, 1, 3, 10, 40 };
        for (int versuch = 0; versuch < wieviele * 2; versuch++)
        {
            int[]? beste = null;
            double anteil = 0;
            foreach (int extra in umwege)
            {
                for (int f = 0; f < n; f++) _k[f] = _mal[f] * _aufschlag[f] * (1 + (_grau[f] ? extra : 0));
                var l = Kuerzester(start, ziel);
                if (l is null) break;
                int grau = 0;
                foreach (int f in l) if (_grau[f]) grau++;
                double a = (double)grau / l.Length;
                if (beste is null || a < anteil - .001) { beste = l; anteil = a; }
                if (a <= erlaubt) break;
            }
            if (beste is null) break;
            foreach (int f in beste) _aufschlag[f] *= _w.AndereLinieAufschlag;
            if (gesehen.Any(o => beste.Count(o.Contains) > .7 * beste.Length)) continue;
            gesehen.Add(beste.ToHashSet());
            aus.Add(new Linie(beste, Stunden(beste), LinieGefahr(beste), beste.Max(f => _schwer[f]), anteil, Luecken(beste), anteil <= erlaubt));
            if (aus.Count == wieviele) break;
        }
        return aus;
    }

    private List<int[]> Luecken(int[] l)
    {
        var r = new List<int[]>();
        for (int i = 0; i < l.Length; i++)
        {
            if (!_grau[l[i]]) continue;
            int j = i;
            while (j + 1 < l.Length && _grau[l[j + 1]]) j++;
            r.Add(l[i..(j + 1)]);
            i = j;
        }
        return r;
    }

    /// <summary>Gefahr einer Linie von 0 bis 100, grob aus Mittel und schlimmster Stelle. Die Chance je Feld kommt später aus P102 bis P104.</summary>
    public double LinieGefahr(ReadOnlySpan<int> l)
    {
        var g = new double[l.Length];
        double hoch = double.MinValue;
        for (int i = 0; i < l.Length; i++) { g[i] = _gefahr[l[i]]; hoch = Math.Max(hoch, g[i]); }
        return Math.Clamp(Summe(g) / l.Length * 6 + hoch * 4, 0, 100);
    }

    /// <summary>Stunden für eine Linie nach seiner Schätzung, ohne Last und Pausen.</summary>
    public double Stunden(ReadOnlySpan<int> l)
    {
        if (l.Length < 2) return 0;
        var t = new double[l.Length - 1];
        for (int i = 0; i < t.Length; i++)
        {
            int a = l[i], b = l[i + 1];
            double mal = 1 + .25 * Math.Max(0, (_schwer[b] + _schwer[a]) / 2 - 1);
            if (FesteSchrittlaenge is double m)
            {
                double dz = (double)_b.Hoehe[b] - _b.Hoehe[a];
                t[i] = (Math.Max(dz, 0) / 350 + Math.Max(-dz, 0) / 900 + m / 3500) * mal;
            }
            else
            {
                int s = _b.Schritt(a, b);
                if (s < 0) throw new ArgumentException($"Feld {a} und {b} sind keine Nachbarn");
                t[i] = _b.Stunden[s] * mal;
            }
        }
        return Summe(t);
    }

    /// <summary>Summe in Paaren wie bei numpy, damit auch das letzte Bit gleich ist.</summary>
    private static double Summe(ReadOnlySpan<double> a)
    {
        int n = a.Length;
        if (n < 8) { double r = 0; foreach (double x in a) r += x; return r; }
        if (n <= 128)
        {
            double r0 = a[0], r1 = a[1], r2 = a[2], r3 = a[3], r4 = a[4], r5 = a[5], r6 = a[6], r7 = a[7];
            int i = 8;
            for (; i < n - n % 8; i += 8) { r0 += a[i]; r1 += a[i + 1]; r2 += a[i + 2]; r3 += a[i + 3]; r4 += a[i + 4]; r5 += a[i + 5]; r6 += a[i + 6]; r7 += a[i + 7]; }
            double r = r0 + r1 + (r2 + r3) + (r4 + r5 + (r6 + r7));
            for (; i < n; i++) r += a[i];
            return r;
        }
        int h = n / 2;
        h -= h % 8;
        return Summe(a[..h]) + Summe(a[h..]);
    }

    // ---- Auswege in einer Krise (P171, P178) -----------------------------------------------------------------------------------------------------

    /// <summary>Unter diesem Namen steht ein Lager in den Ständen der eigenen Karte.</summary>
    public static string Lager(int feld) => "lager|" + feld.ToString(System.Globalization.CultureInfo.InvariantCulture);
    public const string Steht = "steht", Weg = "weg";

    /// <summary>
    /// Was der Leiter tun könnte, nur aus dem, was er weiß: reparieren, weniger Lager oder eine andere Route, mit Tagen und Gefahr.
    /// </summary>
    /// <param name="linie">Die geplante Linie vom Basislager zum Gipfel.</param>
    /// <param name="lager">Felder der geplanten Lager, von unten nach oben.</param>
    /// <param name="kaputt">Felder, die er für zerstört hält.</param>
    public List<AuswegAufDerKarte> Auswege(EigeneKarte karte, Blick leiter, int basis, int gipfel, int[] linie, IReadOnlyList<int> lager, IReadOnlyCollection<int> kaputt, int tag, bool? eis = null)
    {
        Lies(karte, leiter, tag);
        var pos = new Dictionary<int, int>();
        for (int i = 0; i < linie.Length; i++) pos[linie[i]] = i;
        var steht = lager.Where(f => karte.Staende.TryGetValue(Lager(f), out var s) && s.Zustand == Steht).ToHashSet();
        double Tage(int[] l, IReadOnlyList<int> lg, int neuAb) =>
            Math.Max(1, Stunden(l.AsSpan(neuAb)) * _w.WegbauTageJeStunde) + lg.Count(f => !steht.Contains(f)) * _w.LastenTageJeLager + lg.Count + _w.GipfelgangTageExtra;
        int ab = kaputt.Where(pos.ContainsKey).Select(f => pos[f]).DefaultIfEmpty(linie.Length - 1).Min();
        double gef = LinieGefahr(linie);
        var wen = lager.Where((_, i) => i % 2 == 1 || i == lager.Count - 1).ToArray();
        var aus = new List<AuswegAufDerKarte>
        {
            new(Auswegart.Reparieren, Tage(linie, lager, ab), gef, linie),
            new(Auswegart.WenigerLager, Tage(linie, wen, ab), Math.Min(100, gef + 7), linie),
        };
        foreach (var r in Wege(karte, leiter, basis, gipfel, eis, kaputt, spur: linie[..ab], tag: tag))
        {
            var l = r.Felder;
            int gem = 0;
            while (gem < Math.Min(l.Length, linie.Length) && l[gem] == linie[gem]) gem++;
            int[] lg;
            if (gem < 5) lg = new[] { .3, .5, .7, .85 }.Select(x => l[(int)(l.Length * x)]).ToArray();
            else
            {
                var unten = l[..gem].ToHashSet();
                lg = lager.Where(unten.Contains).Concat(new[] { .4, .8 }.Select(x => l[(int)(gem + (l.Length - gem) * x)])).ToArray();
            }
            double t = Tage(l, lg, gem);
            aus.Add(r.Geht ? new(Auswegart.AndereRoute, t, r.Gefahr, l) : new(Auswegart.ErstErkunden, t + _w.ErkundenTage, r.Gefahr, l));
        }
        return aus;
    }

    // ---- Unterwegs (P170) ------------------------------------------------------------------------------------------------------------------------------

    /// <summary>
    /// Weiter wie geplant, Umweg oder zurück, aus seiner eigenen Karte. Einen Umweg gibt es nur, wenn er ihn kennt oder sieht. Rückweg und Reserve rechnet S4.1 dazu.
    /// </summary>
    /// <param name="chance">Wie wahrscheinlich in einem Feld mit dieser geschätzten Gefahr etwas kommt.</param>
    public List<WegUnterwegs> Unterwegs(EigeneKarte karte, Blick wer, int hier, int gipfel, int lager, int[]? linie, Func<double, double> chance, int tag = 0, double tageslicht = 8, bool? eis = null)
    {
        Lies(karte, wer, tag);
        var aus = new List<WegUnterwegs>();
        void Dazu(Unterwegsart art, int[] l)
        {
            double t = Stunden(l), heil = 1;
            foreach (int f in l) heil *= 1 - chance(_gefahr[f]);
            int schwerste = 0;
            for (int i = 1; i < l.Length; i++) if (_schwer[l[i]] - Koennen(wer, eis, l[i]) > _schwer[l[schwerste]] - Koennen(wer, eis, l[schwerste])) schwerste = i;
            aus.Add(new WegUnterwegs(art, l, t, 1 - heil, Koennen(wer, eis, l[schwerste]) - _schwer[l[schwerste]], t > tageslicht));
        }
        if (linie is { Length: > 1 }) Dazu(Unterwegsart.Weiter, linie);
        var gewarnt = karte.Warnungen.Where(p => tag <= p.Value.Bis).Select(p => p.Key).ToHashSet();      // wo gerade etwas abging, will er nicht hin
        var meiden = gewarnt.Count > 0 && !gewarnt.Contains(hier) ? gewarnt : null;
        foreach (var r in Wege(karte, wer, hier, gipfel, eis, meiden, 1, tag: tag)) if (r.Geht) Dazu(Unterwegsart.Umweg, r.Felder);
        foreach (var r in Wege(karte, wer, hier, lager, eis, wieviele: 1, grauEgal: true, tag: tag)) Dazu(Unterwegsart.Zurueck, r.Felder);
        return aus;
    }

    // ---- Vermisste (P178) ----------------------------------------------------------------------------------------------------------------------------------

    /// <summary>Unter diesem Namen steht eine Gruppe in den Ständen der eigenen Karte.</summary>
    public static string Gruppe(string name) => "gruppe|" + name;
    public const string Gesehen = "gesehen", Meldung = "meldung";

    /// <summary>Wo er die Vermissten suchen muss und wie gut er den Ort kennt (0 bis 1). Die wahrscheinlichsten Felder zuerst.</summary>
    public (IReadOnlyList<int> Felder, double OrtBekannt) WoSuchen(EigeneKarte karte, string gruppe, int[]? linie, int tag)
    {
        if (!karte.Staende.TryGetValue(Gruppe(gruppe), out var s)) return (Enumerable.Range(0, _b.N).ToArray(), _w.VermisstOrt("nichts"));
        if (s.Tag >= tag && s.Zustand == Gesehen) return (new[] { s.Feld }, _w.VermisstOrt("gesehen_heute"));
        if (linie is { Length: > 0 })                             // Plan bekannt: ab der letzten Meldung die Linie hinauf
        {
            int i = Array.IndexOf(linie, s.Feld);
            if (i < 0) i = NaechstesGlied(linie, s.Feld);
            return (linie[i..], _w.VermisstOrt("plan_bekannt"));
        }
        double r = _w.SucheUmkreisMJeTag * Math.Max(1, tag - s.Tag);     // nur die Richtung: jeden Tag wird der Umkreis größer
        var felder = new List<int>();
        Beginne(s.Feld);
        while (_haufenLaenge > 0)
        {
            int f = Naechstes();
            felder.Add(f);
            for (int k = _b.NachbarVon[f]; k < _b.NachbarVon[f + 1]; k++)
            {
                double w = _weit[f] + _b.Laenge[k];
                if (w <= r) Trage(_b.Nachbar[k], w, f);
            }
        }
        return (felder, _w.VermisstOrt("nur_richtung"));
    }

    /// <summary>Steht die letzte Meldung nicht auf der Linie, zählt das Glied mit dem kürzesten Weg dorthin.</summary>
    private int NaechstesGlied(int[] linie, int feld)
    {
        var glied = new Dictionary<int, int>();
        for (int i = 0; i < linie.Length; i++) glied.TryAdd(linie[i], i);
        Beginne(feld);
        while (_haufenLaenge > 0)
        {
            int f = Naechstes();
            if (glied.TryGetValue(f, out int i)) return i;
            for (int k = _b.NachbarVon[f]; k < _b.NachbarVon[f + 1]; k++) Trage(_b.Nachbar[k], _weit[f] + _b.Laenge[k], f);
        }
        return 0;
    }

    /// <summary>
    /// Sucht heute so viele Felder ab, wie bei dieser Sicht zu schaffen sind, und merkt sie sich. Gibt den geschafften Anteil und die Felder.
    /// </summary>
    public (double Anteil, IReadOnlyList<int> Felder) SucheAb(EigeneKarte karte, IReadOnlyList<int> felder, double stunden, string sicht)
    {
        var offen = felder.Where(f => !karte.Abgesucht.Contains(f)).ToList();
        if (offen.Count == 0) return (0, offen);
        int n = (int)(_w.SucheFelderJeStunde * _w.SucheSicht(sicht) * stunden);
        double anteil = Math.Min(1, (double)n / offen.Count);
        var heute = offen.Take(n).ToList();
        karte.Abgesucht.UnionWith(heute);
        return (anteil, heute);
    }
}
