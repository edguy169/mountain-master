using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Linien;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Karriere.Fern;

/// <summary>
/// Sucht zu einer fertigen Karte alle möglichen neuen Linien (P222, P340, P345): auf jeden Berg, durch jede Wand, für Leute von mittel bis zum besten Können, frei und mit Haken, dazu kurze Linien, die in der Wand enden, und Verbindungen von Gipfel zu Gipfel.
/// Gesucht wird mit dem Linienplaner des Spiels, nur dass hier jemand sucht, der den ganzen Berg kennt. Lieber zu viele als zu wenige: Was niemand geht, bleibt einfach liegen.
/// </summary>
public static class Liniensucher
{
    // ANNAHMEN: Fünf Stufen des Könnens frei, zwei mit Haken. Je Stufe und Wand bis zu drei Linien, je Berg und Stufe höchstens 8 (die für die Besten zuerst), kurze unter 100 m nur an kleinen Felsen, Verbindungen zu den zwei nächsten Gipfeln bis 3 km
    private static readonly (double Fels, double Eis, bool Haken)[] Koepfe = { (10, 10, false), (4, 3, false), (7, 6.5, false), (9, 8, true), (5.5, 5, false), (8.5, 8, false), (6, 5, true) };
    private const int JeWand = 3, JeStufe = 8, Verbindungen = 2; private const double VerbindungBisM = 3000, GleichAb = .7, MindestensM = 100, KleinerFelsM = 250, WandGehoertBisM = 4000;

    public static List<Blattbauer.Rohlinie> Suche(Spielkern k, Action<string>? sage = null)
    {
        var g = k.Gelaende!; k.BaueWelt(2020, 1); var plan = k.Linienplaner; var bild = plan.Bild; var aus = new List<Blattbauer.Rohlinie>();
        // Er kennt jedes Feld genau
        var szene = new Szenewissen(g.Berg); Array.Fill(szene.Felder, Wissen.Packe(3, 3, true, Gefahrenart.Keine)); var karte = new EigeneKarte(g.Berg, "etappenblatt|" + g.Ordner, szene);
        var berge = g.Routen.Where(r => r.Felder.Length > 1 && !r.Versuch).GroupBy(r => r.Ziel, StringComparer.Ordinal).OrderBy(b => b.Key, StringComparer.Ordinal).Select(b => new Berg(b.Key, Oben(g, b), Starts(g, b), b.Select(plan.WandDer).Where(w => w >= 0).Distinct().ToList())).Where(b => b.Oben >= 0 && b.Starts.Length > 0).ToArray();
        if (berge.Length == 0) return aus;
        // Jede Wand gehört auch zu dem Berg, dessen Gipfel ihrem oberen Rand am nächsten ist, selbst wenn dort noch niemand geklettert ist
        var raender = Enumerable.Range(0, g.Wandnetze.Count).Select(plan.Rand).ToArray(); for (int w = 0; w < raender.Length; w++) { var (unten, oben) = raender[w]; if (unten.Length == 0 || oben.Length == 0) continue; int hoch = oben.MaxBy(f => g.Z[f]); var b = berge.MinBy(x => Weit(g, x.Oben, hoch))!; if (Weit(g, b.Oben, hoch) < WandGehoertBisM && !b.Waende.Contains(w)) b.Waende.Add(w); }
        var schon = berge.ToDictionary(b => b.Ziel, _ => new List<HashSet<int>>(), StringComparer.Ordinal); var zahl = new Dictionary<string, int>(StringComparer.Ordinal); var stufe = new Dictionary<string, int>(StringComparer.Ordinal);

        void Dazu(Berg b, IReadOnlyList<int> felder, bool auchBekannt, int von = -1, int nach = -1)
        {
            if (felder.Count < 3 || !auchBekannt && stufe.GetValueOrDefault(b.Ziel) >= JeStufe || !auchBekannt && g.Z[felder[^1]] - g.Z[felder[0]] < (g.Z[b.Oben] - b.Starts.Min(s => g.Z[s]) > KleinerFelsM ? MindestensM : 10) || felder.Distinct().Count() != felder.Count) return;
            if (!auchBekannt && (!Neuheit.Klettert(g, felder, k.Unterwegs.Regeln.KletternAb) || Neuheit.NeueFelder(g, felder, _ => true) < plan.Regeln.NeuAb)) return;
            var z = Neuheit.Zaehlt(g, felder); if (schon[b.Ziel].Any(o => z.Count(o.Contains) > GleichAb * z.Count && z.Count(o.Contains) > GleichAb * o.Count)) return;
            schon[b.Ziel].Add(z); stufe[b.Ziel] = stufe.GetValueOrDefault(b.Ziel) + 1; int nr = zahl[b.Ziel] = zahl.GetValueOrDefault(b.Ziel) + 1; aus.Add(new Blattbauer.Rohlinie($"{(auchBekannt ? "VERBINDUNG" : "LINIE")}_{b.Ziel}_{nr}", b.Ziel, felder.ToArray(), Wandende.Von(g, felder[^1], plan.Regeln) == Linienende.InDerWand, von, nach));
        }

        var mal = k.Welt!.Regeln.AndereLinieAufschlag;
        // Gesucht wird nur in der Gegend zwischen Ausgangspunkt und Gipfel. Einmal um das halbe Massiv geht niemand auf einen Berg, und die Suche ist so zehnmal schneller
        Func<int, bool> Dort(int a, int b) { double hoechstens = 1.4 * Weit(g, a, b) + 1500; return f => Weit(g, f, a) + Weit(g, f, b) <= hoechstens; }
        int[]? Weg(int von, int nach) => von == nach ? new[] { von } : bild.Suche(new[] { von }, new[] { nach }, new Bergbild.Suchart { ZuSchwerMal = plan.Regeln.ZuSchwerMal, Darf = Dort(von, nach) });
        // Zustieg, Linie und das Stück zum Gipfel werden eine Kette. Trifft der Zustieg die Linie weiter oben, geht es dort los
        int[]? Zusammen(int[]? hin, int[] l, int[]? weiter)
        {
            var platz = new Dictionary<int, int>(); for (int i = 0; i < l.Length; i++) platz[l[i]] = i; if (hin is null || weiter is null) return null;
            int h = Array.FindIndex(hin, platz.ContainsKey), w = Array.FindLastIndex(weiter, platz.ContainsKey); if (h < 0 || w < 0) return null; int a = platz[hin[h]], b = platz[weiter[w]]; if (b <= a) return null;
            return hin[..h].Concat(l[a..(b + 1)]).Concat(weiter[(w + 1)..]).ToArray();
        }

        foreach (var (fels, eis, haken) in Koepfe)
        {
            stufe.Clear(); bild.Lies(karte, new Plankopf(new Blick(fels, eis, 10, 10), 7, haken), 0);
            foreach (var b in berge)
            {
                foreach (int w in b.Waende)
                {
                    if (stufe.GetValueOrDefault(b.Ziel) >= JeStufe) break;
                    var (unten, oben) = raender[w]; if (unten.Length == 0) continue; int start = b.Starts.MinBy(s => Weit(g, s, unten[0])); var inDerWand = new Bergbild.Suchart { Pendeln = true, Darf = f => g.Wand[f] == w + 1 };
                    if (oben.Length > 0)
                    {
                        bild.OhneAufschlag(); var funde = new List<int[]>(); for (int i = 0; i < JeWand && bild.Suche(unten, oben, inDerWand) is { Length: > 1 } l; i++) { funde.Add(l); bild.Verteuere(l, mal); } bild.OhneAufschlag();
                        foreach (var l in funde) if (Zusammen(Weg(start, l[0]), l, Weg(l[^1], b.Oben)) is { } ganz) Dazu(b, ganz, false);
                    }
                    foreach (var v in plan.KurzeRouten(karte, new Plankopf(new Blick(fels, eis, 10, 10), 7, haken), w, Array.Empty<int>(), wieviele: 2)) if (Zusammen(Weg(start, v.Linie.Start), v.Linie.Felder.ToArray(), new[] { v.Linie.Ziel }) is { } kurz) Dazu(b, kurz, false);
                }
                foreach (int s in b.Starts)
                {
                    if (stufe.GetValueOrDefault(b.Ziel) >= JeStufe) break; bild.OhneAufschlag(); var hier = new Bergbild.Suchart { Pendeln = true, Darf = Dort(s, b.Oben) };
                    for (int i = 0; i < 2 && bild.Suche(new[] { s }, new[] { b.Oben }, hier) is { Length: > 1 } l; i++) { Dazu(b, l, false); bild.Verteuere(l, mal); }
                }
            }
        }
        bild.OhneAufschlag();
        // Verbindungen: über den Grat zum Nachbarn, so leicht es geht. Damit gibt es auch weit weg Überschreitungen und Umwege
        bild.Lies(karte, new Plankopf(new Blick(6, 6, 10, 10), 7), 0);
        for (int i = 0; i < berge.Length; i++)
            foreach (int j in Enumerable.Range(0, berge.Length).Where(j => j != i && berge[j].Oben != berge[i].Oben && Weit(g, berge[i].Oben, berge[j].Oben) < VerbindungBisM).OrderBy(j => Weit(g, berge[i].Oben, berge[j].Oben)).Take(Verbindungen))
                if (Weg(berge[i].Oben, berge[j].Oben) is { } grat) Dazu(berge[j], grat, true, i, j);
        sage?.Invoke($"{berge.Length} Berge, {aus.Count} Linien, davon {aus.Count(l => l.InDerWand)} in der Wand zu Ende und {aus.Count(l => l.Von >= 0)} Verbindungen"); return aus;
    }

    private sealed record Berg(string Ziel, int Oben, int[] Starts, List<int> Waende);
    private static double Weit(Gelaende g, int a, int b) { double x = g.X[a] - g.X[b], y = g.Y[a] - g.Y[b]; return Math.Sqrt(x * x + y * y); }
    private static int Oben(Gelaende g, IEnumerable<Route> r) => r.Where(x => x.Felder.Length > 1).GroupBy(x => x.Felder[^1]).OrderByDescending(x => x.Count(y => y.LeichtesterWeg) * 100 + x.Count()).ThenByDescending(x => g.Z[x.Key]).Select(x => x.Key).FirstOrDefault(-1);
    /// <summary>Bis zu vier Ausgangspunkte, die wirklich an verschiedenen Seiten liegen.</summary>
    private static int[] Starts(Gelaende g, IEnumerable<Route> r)
    {
        var aus = new List<int>(); foreach (int s in r.GroupBy(x => x.Felder[0]).OrderByDescending(x => x.Count()).ThenBy(x => x.Key).Select(x => x.Key)) if (aus.Count < 4 && aus.All(a => Weit(g, a, s) > 800)) aus.Add(s); return aus.ToArray();
    }

    /// <summary>
    /// Was man von einer Route oder Linie aus von jeder Linie weiß (P222): welcher Teil direkt daneben liegt und welchen man von fünf Punkten aus sieht. Von den Linien zählt eine Probe von höchstens 16 Feldern.
    /// </summary>
    /// <remarks>Gesehen werden kann auch eine Route, die in Wirklichkeit erst ab 1963 geklettert wurde. In dieser Welt ist sie zuerst nur eine mögliche Linie wie jede andere (P6).</remarks>
    /// <returns>Wer schaut: zuerst zählen die Routen in ihrer Reihenfolge, danach die Linien. Was er sieht: zuerst die Linien, danach die Routen.</returns>
    public static List<Einblick> Einblicke(Spielkern k, IReadOnlyList<Blattbauer.Rohlinie> linien)
    {
        var g = k.Gelaende!; var sicht = new Sicht(g, k.Welt!.Regeln); int nr = g.Routen.Count; var offen = g.Routen.Select((r, i) => (r, i)).Where(x => x.r.OffenAmAnfang && x.r.Felder.Count(f => f >= 0) > 1).ToArray(); var was = linien.Select((l, j) => (Felder: l.Felder, Nr: j, Selbst: nr + j)).Concat(offen.Select(x => (Felder: x.r.Felder.Where(f => f >= 0).ToArray(), Nr: linien.Count + x.i, Selbst: x.i))).ToArray();
        var ziele = was.Select(l => l.Felder.Length <= 16 ? l.Felder : Enumerable.Range(0, 16).Select(i => l.Felder[(int)((long)i * (l.Felder.Length - 1) / 15)]).ToArray()).ToArray();
        var mitte = ziele.Select(z => (X: z.Average(f => (double)g.X[f]), Y: z.Average(f => (double)g.Y[f]))).ToArray(); var teile = new List<Einblick>[nr + linien.Count];
        Parallel.For(0, teile.Length, o =>
        {
            var l = teile[o] = new(); var felder = o < nr ? g.Routen[o].Felder.Where(f => f >= 0).ToArray() : linien[o - nr].Felder; if (felder.Length < 2) return;
            var neben = new HashSet<int>(felder); foreach (int f in felder) foreach (int n in g.Nachbarn(f)) neben.Add(n); var augen = new[] { 0, .25, .5, .75, 1 }.Select(q => sicht.AugenAuf(felder[(int)(q * (felder.Length - 1))])).ToArray();
            for (int j = 0; j < was.Length; j++)
            {
                if (o == was[j].Selbst) continue; double nah = augen.Min(a => { double x = a.X - mitte[j].X, y = a.Y - mitte[j].Y; return x * x + y * y; }); if (nah > 4000.0 * 4000) continue; int d = 0, s = 0;
                foreach (int f in ziele[j]) if (neben.Contains(f)) d++; else foreach (var a in augen) if (sicht.Entfernung(a, f) >= 0) { s++; break; }
                if (d + s > ziele[j].Length / 20) l.Add(new Einblick(o, was[j].Nr, (float)d / ziele[j].Length, (float)s / ziele[j].Length));
            }
        });
        return teile.SelectMany(t => t).ToList();
    }
}
