using System.Text.Json.Nodes;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Linien;
using MountainMaster.Kern.Welt;
using Linie = MountainMaster.Kern.Linien.Linie;

namespace MountainMaster.Kern.Seiten;

// Der freie Einstieg am Wandfuß (SPIELTEST-2, Punkt 3) und die Linie, die nach oben fertig wird (Punkt 13)
public sealed partial class Bergansicht
{
    private readonly Dictionary<(int, int), int[]> _fusswege = new();
    private bool Klettert(int f) => G.Art[f] == Gelaende.Klettern && Math.Max(G.Fels[f], G.Eis[f]) >= _kern.Unterwegs.Regeln.KletternAb;

    /// <summary>
    /// Der Weg vom Lager zum ersten Feld der gemalten Linie, außen herum und so leicht es geht, ohne dieses Feld. Leer, wenn die Linie am Lager anfängt, beim Umplanen am Berg und in der Kindheit, dort geht man vom Anfang der Linie los.
    /// </summary>
    private int[] Fussweg(Bergfrage q, Linie l)
    {
        if (_fest > 0 || _kern.Kindheit is not null || Ausgangspunkt(q) is not (>= 0 and var lager) || lager == l.Start || l.Route is not null) return Array.Empty<int>();
        if (!_fusswege.TryGetValue((lager, l.Start), out var w)) _fusswege[(lager, l.Start)] = w = Kern.Bewegung.Fussweg.Suche(G, lager, l.Start)?[..^1] ?? Array.Empty<int>();
        return w;
    }
    private double Weit(IReadOnlyList<int> felder) { double m = 0; for (int i = 1; i < felder.Count; i++) m += Math.Sqrt(Math.Pow(G.X[felder[i]] - G.X[felder[i - 1]], 2) + Math.Pow(G.Y[felder[i]] - G.Y[felder[i - 1]], 2) + Math.Pow(G.Z[felder[i]] - G.Z[felder[i - 1]], 2)); return m; }

    /// <summary>Was geplant wird: der Fußweg vom Lager und die gemalte Linie. Höhe und Name kommen nur von der Linie.</summary>
    private Planlinie MitFussweg(Bergfrage q, Linie l)
    {
        var p = Plan(q, l); var w = Fussweg(q, l); if (w.Length == 0) return p;
        int zu = Array.FindIndex(w, Klettert); p.Zustieg = zu < 0 ? w.Length : zu; p.Davor = w.Length; p.Ergaenzt = Enumerable.Range(0, w.Length).Concat(p.Ergaenzt.Select(i => i + w.Length)).ToArray(); p.Felder = w.Concat(p.Felder).ToArray();
        return p;
    }

    /// <summary>Beim Umplanen steht man noch unten im Gehgelände: Dann führt der Weg zum nächsten Punkt zu Fuß außen herum statt durch die Wand.</summary>
    private Linie? ZuFussDavor(Linie l, int nach)
    {
        if (_fest == 0 || l.Anzahl != _fest || G.Art[l.Ziel] > Gelaende.Gehgelaende || G.SindNachbarn(l.Ziel, nach) || Kern.Bewegung.Fussweg.Suche(G, l.Ziel, nach) is not { Length: > 2 } w || w[..^1].Any(Klettert)) return null;
        return Linie.Neu(G, _kern.Linienbuch.NeueId(), Linienart.Gezeichnet, l.Felder.Concat(w[1..^1]).ToArray(), Enumerable.Range(0, l.Anzahl).Select(l.Ergaenzt).Concat(Enumerable.Repeat(true, w.Length - 2)).ToArray(), l.Von, auchZurueck: true);
    }

    /// <summary>Beim Umplanen am Berg ist der Fußweg schon in der Linie. Er zählt nicht zur Route.</summary>
    private Linie NurRoute(Linie l)
    {
        int ein = _fest > 0 ? _kern.Werte.Tourort is { Linie: { Davor: > 0 and var davor } da } && l.Felder.Take(davor).SequenceEqual(da.Felder.Take(davor)) ? davor : Wandende.Einstieg(G, l.Felder, G.Gipfel.Any(o => G.Orte[o].Feld == l.Ziel)) : 0; if (ein <= 0 || ein >= l.Anzahl - 1) return l;
        return Linie.Neu(G, "", Linienart.Gezeichnet, l.Ab(ein), Enumerable.Range(ein, l.Anzahl - ein).Select(l.Ergaenzt).ToArray(), l.Von, auchZurueck: true);
    }

    // ---- Nach oben fertig machen ---------------------------------------------------------------------------------------------------------------------------

    private bool _alleQuer;         // dasselbe gilt für alle Vorschläge
    private bool _quer;             // er musste weit zur Seite, weil es darüber nicht geht
    /// <summary>Die Wand, in oder an der die Linie gerade aufhört, minus 1 wenn keine.</summary>
    private int WandAmEnde(Linie l)
    {
        if (G.Wand[l.Ziel] > 0) return G.Wand[l.Ziel] - 1;
        return G.Nachbarn(l.Ziel).ToArray().Where(n => G.Wand[n] > 0 && G.Z[n] > G.Z[l.Ziel]).GroupBy(n => G.Wand[n] - 1).OrderByDescending(x => x.Count()).ThenBy(x => x.Key).Select(x => (int?)x.Key).FirstOrDefault() ?? -1;
    }

    /// <summary>Die Wand, durch die der größte Teil dieser Linie geht, minus 1 wenn sie mehr als die Hälfte außerhalb verläuft.</summary>
    private int WandDurch(Linie l) => l.Felder.Where(f => G.Wand[f] > 0).GroupBy(f => G.Wand[f] - 1).OrderByDescending(x => x.Count()).ThenBy(x => x.Key).FirstOrDefault() is { } w && w.Count() * 2 > l.Anzahl ? w.Key : -1;

    private readonly Dictionary<int, Dictionary<int, double>> _seiten = new();
    /// <summary>Wie weit ein Feld dieser Wand seitlich von einem anderen liegt, entlang der Wand gemessen, auch um Kanten herum. Felder außerhalb der Wand zählen wie ihr nächster Nachbar in ihr.</summary>
    public Func<int, double> Seitlich(int netz, int feld)
    {
        if (!_seiten.TryGetValue(netz, out var wo))
        {
            var w = G.Wandnetze[netz]; var summe = new Dictionary<int, (double S, int N)>();
            for (int i = 0; i < w.FeldJePunkt.Length; i++) if (w.FeldJePunkt[i] is >= 0 and var f && G.Wand[f] == netz + 1) { var (s, n) = summe.GetValueOrDefault(f); summe[f] = (s + i % w.Saeulen * w.SchrittS, n + 1); }
            _seiten[netz] = wo = summe.ToDictionary(x => x.Key, x => x.Value.S / x.Value.N);
        }
        double Wo(int f) { if (wo.TryGetValue(f, out double d)) return d; foreach (int n in G.Nachbarn(f)) if (wo.TryGetValue(n, out d)) return d; return double.NaN; }
        double hier = Wo(feld); return f => double.IsNaN(hier) || double.IsNaN(Wo(f)) ? 0 : Wo(f) - hier;
    }

    /// <summary>So weit zur Seite gehen die bekannten Routen dieser Wand von dieser Höhe bis zu ihrem Ausstieg, von der geradesten bis zur schrägsten.</summary>
    public double[] Abweichungen(int netz, int feld)
    {
        var seit = Seitlich(netz, feld); var aus = new List<double>();
        foreach (var r in G.Routen.Where(r => !r.Versuch && r.Felder.Length > 1 && Welt.Jahr.Kennt(r.Nr) && Planer.WandDer(r) == netz))
        {
            var drin = r.Felder.Where(f => G.Wand[f] == netz + 1).ToArray(); if (G.Z[drin[^1]] <= G.Z[feld]) continue;
            aus.Add(Math.Abs(seit(drin[^1]) - seit(drin.MinBy(f => Math.Abs(G.Z[f] - G.Z[feld])))));
        }
        aus.Sort(); return aus.ToArray();
    }

    /// <summary>
    /// Von hier durch die Wand hinauf zu ihrem oberen Rand, jeder Punkt des Rands zählt. Zuerst fast gerade, dann so schräg wie die schrägste bekannte Route, und erst wenn es darüber nach seiner Meinung nicht geht, irgendwohin.
    /// </summary>
    private int[]? Hinauf(Bergfrage q, Linie l, int netz)
    {
        var rand = Planer.Rand(netz).Oben.Where(f => G.Z[f] > G.Z[l.Ziel]).ToArray(); if (rand.Length == 0) return null;
        var seit = Seitlich(netz, l.Ziel); var ab = Abweichungen(netz, l.Ziel); double rest = rand.Max(f => (double)G.Z[f]) - G.Z[l.Ziel];
        var weiten = ab.Length == 0 ? new[] { rest, double.PositiveInfinity } : new[] { ab[ab.Length / 2], ab[^1], double.PositiveInfinity }; var schon = l.Felder.Take(l.Anzahl - 1).ToHashSet(); int[]? erster = null;
        foreach (double w in weiten)
        {
            var ziele = rand.Where(f => Math.Abs(seit(f)) <= w).ToArray(); if (ziele.Length == 0) continue;
            var v = Planer.Vorschlaege(Karte(q), q.Kopf, new[] { l.Ziel }, ziele, q.Wer, 1, darf: f => G.Wand[f] == netz + 1 && Math.Abs(seit(f)) <= w && !schon.Contains(f)); if (v.Count == 0) continue;
            if (v[0].Meinung.Zutrauen != Zutrauen.ZuSchwer) { _quer = double.IsInfinity(w); return v[0].Linie.Felder.ToArray(); }
            if (erster is null) (erster, _quer) = (v[0].Linie.Felder.ToArray(), double.IsInfinity(w));
        }
        return erster;
    }

    /// <summary>Hören die bekannten Routen dieser Wand oben am Rand auf und nicht erst auf einem Gipfel? So ist es am El Capitan, am Eiger geht es weiter zum Gipfel.</summary>
    private bool RandIstEnde(int netz)
    {
        var hier = G.Routen.Where(r => !r.Versuch && r.Felder.Length > 1 && Welt.Jahr.Kennt(r.Nr) && Planer.WandDer(r) == netz).ToArray();
        return hier.Count(r => !G.OrteAmFeld(r.Felder[^1]).Any(o => G.Orte[o].Art == "gipfel") && Wandende.Von(G, r.Felder[^1], Planer.Regeln) != Linienende.InDerWand) * 2 > hier.Length;
    }
    /// <summary>Steht man hier auf der Kante über einer Wand, an der die Routen oben zu Ende sind?</summary>
    private bool AufDerKante(int f) => G.Wand[f] == 0 && G.Nachbarn(f).ToArray().Where(n => G.Wand[n] > 0 && G.Z[n] < G.Z[f]).GroupBy(n => G.Wand[n] - 1).Any(x => RandIstEnde(x.Key) && Planer.Rand(x.Key).Oben.Intersect(x).Any());

    /// <summary>Oben am Rand der Wand ist man nicht immer am Gipfel. Ist die Kante das Ende, macht man den letzten Schritt hinauf, sonst geht es weiter, ohne wieder in die Wand zu steigen.</summary>
    private int[] BisOben(Bergfrage q, int[] weg, int netz)
    {
        int von = weg[^1]; if (KommtOben(q, von)) return weg;
        if (RandIstEnde(netz)) { int[] raus = G.Nachbarn(von).ToArray().Where(n => G.Wand[n] == 0 && G.Z[n] > G.Z[von]).OrderBy(n => G.Art[n] <= Gelaende.Gehgelaende ? 0 : 1).ThenByDescending(n => G.Z[n]).ToArray(); return raus.Length == 0 ? weg : weg.Append(raus[0]).ToArray(); }
        int gipfel = Gipfelort(q); var ziele = gipfel >= 0 && G.Orte[gipfel].Feld >= 0 ? new[] { G.Orte[gipfel].Feld } : Oben(q).Where(f => G.Z[f] >= G.Z[von]).ToArray(); if (ziele.Length == 0) return weg;
        var v = Planer.Vorschlaege(Karte(q), q.Kopf, new[] { von }, ziele, q.Wer, 1, darf: f => f == von || G.Wand[f] != netz + 1);
        return v.Count == 0 ? weg : weg.Concat(v[0].Linie.Felder.Skip(1)).ToArray();
    }

    /// <summary>Vorschläge, die quer durch die Wand ziehen, sucht er noch einmal gerade hinauf. Geht das nicht, fallen sie weg, solange es andere gibt.</summary>
    private IReadOnlyList<Vorschlag> OhneQuergaenge(Bergfrage q, IReadOnlyList<Vorschlag> alle, int netz)
    {
        var gut = new List<Vorschlag>(); var quer = new List<Vorschlag>();
        foreach (var v in alle)
        {
            var drin = v.Linie.Felder.Where(f => G.Wand[f] == netz + 1).ToArray(); if (drin.Length == 0) { gut.Add(v); continue; }
            bool Schraeg(int von, int bis) { var ab = Abweichungen(netz, von); return ab.Length > 0 && Math.Abs(Seitlich(netz, von)(bis)) > ab[^1]; }
            if (!Schraeg(drin[0], drin[^1])) { gut.Add(v); continue; }
            int k = v.Linie.Platz(drin[0]); var davor = v.Linie.Felder.Take(Math.Max(2, k + 1)).ToArray(); if (davor.Length < 2 || G.Wand[davor[^1]] != netz + 1) { quer.Add(v); continue; }
            var l = Linie.Neu(G, "", Linienart.Gesucht, davor, null, q.Wer); bool merk = _quer; var weg = Hinauf(q, l, netz); bool nichts = weg is null || _quer; _quer = merk; if (nichts) { quer.Add(v); continue; }
            var ganz = Linie.Neu(G, _kern.Linienbuch.NeueId(), Linienart.Gesucht, davor.Concat(BisOben(q, weg!, netz).Skip(1)).ToArray(), null, q.Wer); var m = Planer.Beurteile(ganz, Karte(q), q.Kopf);
            if (m.Zutrauen == Zutrauen.ZuSchwer && v.Meinung.Zutrauen != Zutrauen.ZuSchwer) quer.Add(v); else gut.Add(v with { Linie = ganz, Meinung = m });
        }
        _alleQuer = gut.Count == 0 && quer.Count > 0; return gut.Count > 0 ? gut : quer;
    }
}
