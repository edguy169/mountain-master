using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Gefahren;

/// <summary>Eine kleine Lawine: wann, von welchem Hang und welche Linie hinunter.</summary>
public readonly record struct KleineLawine(double Uhr, uint Hang, IReadOnlyList<int> Felder);

/// <summary>
/// Kleine Lawinen (LAWINEN L4). Sie kommen nur von selbst, machen den Hang nicht leer und ändern seine Stufe nicht. Jeder Hang ab 35 Grad hat eine Linie, die steilste hinunter, bis es flacher wird als der Auslauf.
/// Dadurch sammeln sie sich in den Rinnen. Hänge gleicher Höhe und Richtung bilden eine Flanke, denn dort sind Schnee und Sonne gleich. Gewürfelt wird je Flanke und Tag, wie viele abgehen, und erst dann, welche Hänge es waren.
/// Es hängt nur an Welt und Datum und wird nie gespeichert.
/// </summary>
public sealed class KleineLawinen
{
    private readonly record struct Linie(uint Hang, int[] Felder);
    private sealed class Flanke { public required int Stufe, Richtung, Nr; public readonly List<Linie> Linien = new(); public readonly int[] Tage = Enumerable.Repeat(int.MinValue, 8).ToArray(); public readonly double[] JeStunde = new double[8 * 24]; }

    private readonly Gelaende _g;
    private readonly Gefahrenregeln _r;
    private readonly WeltAmBerg _welt;
    private readonly Verhaeltnisse _v;
    private readonly FesterWurf _wieViele, _wann, _welche;
    private readonly Lazy<(Flanke[] Flanken, Dictionary<int, (Flanke F, int Zahl)[]> AmFeld)> _karte;
    private readonly Dictionary<int, KleineLawine[]> _tage = new();
    private readonly Dictionary<(int Stufe, int Richtung, int Schritt), double> _chance = new();
    private readonly object _schloss = new();

    internal KleineLawinen(Gelaende g, Gefahrenregeln r, Verhaeltnisse v)
    {
        (_g, _r, _v, _welt) = (g, r, v, v.Welt); string saat = $"{_welt.Wetter.Saat}|kleine Lawine"; (_wieViele, _wann, _welche) = (new FesterWurf(saat), new FesterWurf(saat + " wann"), new FesterWurf(saat + " welche")); _karte = new(Baue);
    }

    // ---- Karte ------------------------------------------------------------------------------------------------------------------------------

    private (Flanke[], Dictionary<int, (Flanke, int)[]>) Baue()
    {
        // Je Hang beginnt sie auf seinem steilsten Feld
        var von = new Dictionary<uint, int>(); for (int f = 0; f < _g.N; f++) if (_g.LawinenHang[f] is not 0 and var h && _g.Steil[f] >= _r.Klein.AbGrad && (!von.TryGetValue(h, out int bisher) || _g.Steil[f] > _g.Steil[bisher])) von[h] = f;
        var flanken = new SortedDictionary<(int, int), Flanke>(); foreach (var (h, f) in von.OrderBy(p => p.Key)) { _welt.Schnee.HangVon(f, out _, out int stufe, out int richtung); if (!flanken.TryGetValue((stufe, richtung), out var x)) flanken[(stufe, richtung)] = x = new Flanke { Stufe = stufe, Richtung = richtung, Nr = (stufe + 50) * 16 + richtung }; x.Linien.Add(new(h, Hinunter(f))); }
        var am = new Dictionary<int, Dictionary<Flanke, int>>(); foreach (var x in flanken.Values) foreach (var l in x.Linien) foreach (int f in l.Felder) { if (!am.TryGetValue(f, out var d)) am[f] = d = new(); d[x] = d.GetValueOrDefault(x) + 1; }
        return (flanken.Values.ToArray(), am.ToDictionary(p => p.Key, p => p.Value.Select(q => (q.Key, q.Value)).ToArray()));
    }

    private int[] Hinunter(int f)
    {
        var l = new List<int> { f }; int oben = f;
        while (true)
        {
            int hier = l[^1], n = -1; double steil = 0; foreach (int x in _g.Nachbarn(hier)) if (Gefaelle(hier, x) is var s && s > steil) (n, steil) = (x, s);
            if (n < 0 || l.Contains(n) || Gefaelle(oben, n) < _r.Klein.Auslauf) return l.ToArray(); l.Add(n);
        }
    }
    private double Gefaelle(int a, int b) { double dx = (double)_g.X[a] - _g.X[b], dy = (double)_g.Y[a] - _g.Y[b], d = Math.Sqrt(dx * dx + dy * dy); return d <= 0 ? 0 : ((double)_g.Z[a] - _g.Z[b]) / d; }

    // ---- Wie oft ----------------------------------------------------------------------------------------------------------------------------

    /// <summary>Liegt Schnee, der rutschen kann? Wie bei den großen Lawinen zählt lockerer Schnee oder Boden über der Schneegrenze des Monats.</summary>
    private bool Schnee(double hoehe, double neuschnee, DateOnly tag) => neuschnee >= _r.Klein.SchneeAb || hoehe >= _v.Schneegrenze(tag.Month);          // ob er fest gefroren ist, zählt hier nicht: Kleine Rutsche kommen auch aus altem Schnee, den die Sonne weich macht (EICHEN-Q)
    /// <summary>Chance je Hang und Tag in diesem Schritt von acht Stunden, ohne die Sonne: viel Neuschnee am Tag davor oder ein gewöhnlicher Tag, null ohne Schnee.</summary>
    private double Chance(int stufe, int richtung, int tag, int schritt)
    {
        var k = (stufe, richtung, tag * 3 + schritt); if (_chance.TryGetValue(k, out double p)) return p; if (_chance.Count > 5000) _chance.Clear();
        return _chance[k] = !Schnee(_welt.Schnee.Mitte(stufe), _welt.Schnee.Werte(stufe, tag, schritt * 8 + 4)[3 * richtung + 2], Wetter.Weltbeginn.AddDays(tag)) ? 0 : _welt.Schnee.Neu24(stufe, tag, schritt) >= _r.Klein.NeuAb ? _r.Klein.Viel : _r.Klein.Normal;
    }
    /// <summary>Ist es kein Tag mit viel Neuschnee, macht die Sonne den Hang in dieser Zeit weich, dann kommen über den Tag so viele wie nach viel Neuschnee, alle in diesen Stunden.</summary>
    private (double Von, double Bis)? Sonne(Flanke f, int tag) => _welt.Schnee.SonneAuf(f.Stufe, f.Richtung, tag) is { } s && Chance(f.Stufe, f.Richtung, tag, 1) == _r.Klein.Normal ? s : null;

    /// <summary>Wie viele kleine Lawinen je Stunde über dieses Feld laufen.</summary>
    public double JeStunde(int feld, DateOnly tag, double uhr)
    {
        lock (_schloss)
        {
            if (!_karte.Value.AmFeld.TryGetValue(feld, out var l)) return 0; int nr = Wetter.TagNr(tag); double summe = 0;
            foreach (var (f, zahl) in l) summe += zahl * JeStunde(f, nr, uhr); return summe;
        }
    }
    /// <summary>Dasselbe zur vollen Stunde, je Flanke für die letzten Tage gemerkt. Ferne Touren fragen das für jedes Feld.</summary>
    internal double JeStunde(int feld, int tagNr, int stunde)
    {
        lock (_schloss)
        {
            if (!_karte.Value.AmFeld.TryGetValue(feld, out var l)) return 0; double summe = 0; int platz = tagNr & 7;
            foreach (var (f, zahl) in l)
            {
                if (f.Tage[platz] != tagNr) { f.Tage[platz] = tagNr; Array.Fill(f.JeStunde, -1, platz * 24, 24); }
                ref double p = ref f.JeStunde[platz * 24 + stunde]; if (p < 0) p = JeStunde(f, tagNr, stunde); summe += zahl * p;
            }
            return summe;
        }
    }
    private double JeStunde(Flanke f, int tagNr, double uhr) { double p = Chance(f.Stufe, f.Richtung, tagNr, Math.Min(2, (int)(uhr / 8))) / 24; return Sonne(f, tagNr) is var (von, bis) && uhr >= von && uhr < bis ? p + _r.Klein.Viel / (bis - von) : p; }
    /// <summary>Läuft hier überhaupt je eine herunter?</summary>
    public bool Kommt(int feld) { lock (_schloss) return _karte.Value.AmFeld.ContainsKey(feld); }

    // ---- Was wirklich abgeht ------------------------------------------------------------------------------------------------------------------

    /// <summary>Alle kleinen Lawinen eines Tages, nach der Uhrzeit.</summary>
    public IReadOnlyList<KleineLawine> Tag(DateOnly tag)
    {
        // Ist ein Hang gerade leer, kommt von dort nichts, bis neuer Schnee liegt. Das hängt daran, was in dieser Tour schon abging, deshalb wird es nicht gemerkt
        var alle = Gewuerfelt(tag); if (alle.Count == 0 || _welt.Schnee.AbgegangeneHaenge.Count == 0) return alle;
        return alle.Where(k => _welt.Schnee.Lage(tag, k.Uhr) is var l && (!l.Abgegangen(k.Hang) || l.Neuschnee(k.Felder[0]) >= _r.Klein.SchneeAb)).ToArray();
    }
    private IReadOnlyList<KleineLawine> Gewuerfelt(DateOnly tag)
    {
        int nr = Wetter.TagNr(tag);
        lock (_schloss)
        {
            if (_tage.TryGetValue(nr, out var t)) return t; if (_tage.Count > 60) _tage.Clear(); var aus = new List<KleineLawine>();
            foreach (var f in _karte.Value.Flanken)
            {
                for (int s = 0; s < 3; s++) Ziehe(f, s, Chance(f.Stufe, f.Richtung, nr, s) / 3, s * 8, s * 8 + 8);
                if (Sonne(f, nr) is var (von, bis)) Ziehe(f, 3, _r.Klein.Viel, von, bis);
            }
            aus.Sort((a, b) => a.Uhr != b.Uhr ? a.Uhr.CompareTo(b.Uhr) : a.Hang.CompareTo(b.Hang)); return _tage[nr] = aus.ToArray();

            void Ziehe(Flanke f, int teil, double p, double von, double bis)
            {
                if (p <= 0) return; long stelle = ((long)nr * 4 + teil) * 2048 + f.Nr; double u = _wieViele[stelle], mittel = p * f.Linien.Count, c = Math.Exp(-mittel); int n = 0; for (double q = c; u >= c && n < 2000;) { n++; q *= mittel / n; c += q; }
                for (int i = 0; i < n; i++) { long x = stelle * 256 + i; var l = f.Linien[(int)(_welche[x] * f.Linien.Count)]; aus.Add(new(von + (bis - von) * _wann[x], l.Hang, l.Felder)); }
            }
        }
    }

    /// <summary>Wann in dieser Zeit kleine Lawinen über dieses Feld laufen, in Stunden ab dem Anfang.</summary>
    public void Einschlaege(int feld, DateOnly tag, double uhr, double stunden, List<double> ziel)
    {
        ziel.Clear(); if (stunden <= 0 || !Kommt(feld)) return;
        for (int d = (int)Math.Floor(uhr / 24); d * 24 < uhr + stunden; d++) foreach (var k in Tag(tag.AddDays(d))) { double t = d * 24 + k.Uhr - uhr; if (t > 0 && t <= stunden && k.Felder.Contains(feld)) ziel.Add(t); }
    }
}
