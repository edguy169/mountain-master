using System.Text.Json;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Karriere.Leute;

/// <summary>Eine feste Tour der Kindheit, wie sie auf unseren Karten liegt (WM-KIND). Steht in daten/kindheit.json unter touren_auf_den_karten.</summary>
/// <param name="Karte">Ordner der Karte.</param>
/// <param name="Route">Kennung der Route, leer wenn das Spiel den leichtesten Weg sucht.</param>
/// <param name="Ziel">Ohne Route: Name des Orts auf der Karte, zu dem es geht.</param>
/// <param name="Start">Ohne Route: Name des Orts, an dem es losgeht, leer sucht das Spiel selbst einen.</param>
/// <param name="Hoehenmeter">Ohne Start: ungefähr so viele Höhenmeter.</param>
/// <param name="Ueber">Ohne Route: ein Ort, über den es gehen soll, sonst leer.</param>
/// <param name="Gletscher">Ohne Route: Es soll über den Gletscher gehen, sonst geht es möglichst daran vorbei.</param>
/// <param name="Klettergarten">Nur die nächsten leichten Felsen bei diesem Ort, ein kurzes Stück zum Üben.</param>
/// <param name="Berg">Eigenname fürs Schild oben, leer gilt der Name des Bergs der Route.</param>
public sealed record Kindertour(string Karte, string Route, string Ziel, string Start, double Hoehenmeter, string Berg, string Ueber = "", bool Gletscher = false, bool Klettergarten = false);

/// <summary>Sucht zu einer festen Tour ohne Route den leichtesten Weg auf der Karte. Das ist Vorbereitung wie das Zeichnen einer Route, am Berg gelten danach die normalen Regeln.</summary>
public static class Kindertouren
{
    private const double GehtKmh = 4, SteigtJeStunde = 400;
    /// <summary>So viele Stunden Umweg ist es wert, eine Stelle dieser Schwierigkeit zu meiden. Der leichteste Weg zählt, nicht der kürzeste.</summary>
    private static readonly double[] Meidet = { 0, 0, .15, 1.5, 6, 25, 80, 200, 400, 800, 1600 };
    private const double Gletscherscheu = .5;

    public static Kindertour? Hole(JsonElement kindheit, string region, string alter) =>
        kindheit.GetProperty("touren_auf_den_karten").TryGetProperty(region, out var r) && r.TryGetProperty(alter, out var t) ? Lies(t) : null;
    public static Kindertour Lies(JsonElement t)
    {
        string S(string n) => t.TryGetProperty(n, out var x) ? x.GetString()! : "";
        return new(S("karte"), S("route"), S("ziel"), S("start"), t.TryGetProperty("hoehenmeter", out var h) ? h.GetDouble() : 0, S("berg"), S("ueber"), t.TryGetProperty("gletscher", out var e) && e.GetBoolean(), t.TryGetProperty("klettergarten", out var f) && f.GetBoolean());
    }

    private static int Feld(Gelaende g, string name) => g.Orte.Where(o => o.Name == name && o.Feld >= 0).OrderBy(o => o.Art == "gipfel" ? 0 : 1).Select(o => o.Feld).FirstOrDefault(-1);

    /// <summary>Die Felder von unten nach oben, null wenn es auf dieser Karte keinen Weg gibt.</summary>
    public static int[]? Felder(Gelaende g, Kindertour t)
    {
        if (t.Route.Length > 0) return g.Route(t.Route)?.Felder; if (t.Klettergarten) return Felsen(g, Feld(g, t.Ziel)); if (t.Ueber.Length == 0) return Suche(g, t);
        return Suche(g, t with { Ziel = t.Ueber, Ueber = "" }) is { } erst && Suche(g, t with { Start = t.Ueber, Ueber = "" }) is { } dann ? erst.Concat(dann.Skip(1)).ToArray() : null;
    }
    private static int[]? Suche(Gelaende g, Kindertour t)
    {
        int ziel = Feld(g, t.Ziel), start = t.Start.Length > 0 ? Feld(g, t.Start) : -1; if (ziel < 0 || t.Start.Length > 0 && start < 0) return null;
        var kosten = new double[g.N]; var vor = new int[g.N]; Array.Fill(kosten, double.MaxValue); Array.Fill(vor, -1); var fertig = new bool[g.N];
        var haufen = new PriorityQueue<int, double>(); kosten[ziel] = 0; haufen.Enqueue(ziel, 0); double unten = g.Z[ziel] - t.Hoehenmeter; int bester = -1; double wieGut = double.MaxValue;
        while (haufen.TryDequeue(out int f, out double k))
        {
            if (fertig[f]) continue; fertig[f] = true; if (f == start) break;
            if (start < 0 && k < wieGut)
            {
                // Am liebsten an einer Hütte oder einem Platz mit Namen, sonst an einem Weg in der passenden Höhe
                double daneben = Math.Abs(g.Z[f] - unten); bool ort = g.OrteAmFeld(f).Any(o => g.Orte[o].Art is "huette" or "lager" or "ort");
                if (daneben < (ort ? t.Hoehenmeter * .4 : 25) && g.Art[f] <= Gelaende.Gehgelaende && k + daneben / 200 + (ort ? 0 : 1.5) is var x && x < wieGut) (bester, wieGut) = (f, x);
            }
            foreach (int n in g.Nachbarn(f))
            {
                if (fertig[n] || g.Art[n] == Gelaende.Wasser) continue; double hoch = Math.Abs(g.Z[f] - g.Z[n]), weit = Math.Sqrt(Math.Pow(g.X[f] - g.X[n], 2) + Math.Pow(g.Y[f] - g.Y[n], 2));
                double neu = k + weit / 1000 / GehtKmh + hoch / SteigtJeStunde + Meidet[Math.Clamp((int)Math.Max(g.Fels[n], g.Eis[n]), 0, 10)] + (t.Gletscher == (g.Gletscher[n] == 0) ? Gletscherscheu * weit / 100 : 0); if (neu >= kosten[n]) continue; kosten[n] = neu; vor[n] = f; haufen.Enqueue(n, neu);
            }
        }
        if (start < 0) start = bester; if (start < 0 || !fertig[start]) return null;
        var l = new List<int>(); for (int f = start; f >= 0; f = vor[f]) l.Add(f); return l.Count > 1 ? l.ToArray() : null;
    }

    /// <summary>So schwer sind die Felsen zum Üben höchstens, und so hoch klettert man dort.</summary>
    private const int Uebungsschwer = 4; private const double Uebungshoch = 60;
    /// <summary>Geht von diesem Ort aus, bis neben einem Platz zum Stehen leichter Fels anfängt, und klettert dort ein Stück hinauf.</summary>
    private static int[]? Felsen(Gelaende g, int bei)
    {
        if (bei < 0) return null; bool Steht(int f) => g.Art[f] <= Gelaende.Gehgelaende && g.Fels[f] <= 1 && g.Eis[f] == 0 && g.Gletscher[f] == 0; bool Fels(int f) => g.Fels[f] is >= 3 and <= Uebungsschwer && g.Eis[f] == 0;
        var weit = new Dictionary<int, double> { [bei] = 0 }; var haufen = new PriorityQueue<int, double>(); haufen.Enqueue(bei, 0); var fertig = new HashSet<int>();
        while (haufen.TryDequeue(out int f, out double k))
        {
            if (!fertig.Add(f)) continue;
            if (Steht(f)) foreach (int n in g.Nachbarn(f)) if (Fels(n) && g.Z[n] > g.Z[f])
            {
                var l = new List<int> { f, n }; while (g.Z[l[^1]] - g.Z[f] < Uebungshoch) { int hoch = -1; foreach (int x in g.Nachbarn(l[^1])) if (g.Z[x] > g.Z[l[^1]] + 3 && g.Fels[x] <= Uebungsschwer && g.Eis[x] == 0 && !l.Contains(x) && (hoch < 0 || g.Fels[x] * 100 - g.Z[x] / 100 > g.Fels[hoch] * 100 - g.Z[hoch] / 100)) hoch = x; if (hoch < 0) break; l.Add(hoch); }
                int davor = -1; foreach (int x in g.Nachbarn(f)) if (Steht(x) && !l.Contains(x) && (davor < 0 || g.Z[x] < g.Z[davor])) davor = x;
                if (davor >= 0 && g.Z[l[^1]] - g.Z[f] >= Uebungshoch / 3) { l.Insert(0, davor); return l.ToArray(); }
            }
            foreach (int n in g.Nachbarn(f)) { if (fertig.Contains(n) || g.Art[n] == Gelaende.Wasser) continue; double neu = k + Math.Sqrt(Math.Pow(g.X[f] - g.X[n], 2) + Math.Pow(g.Y[f] - g.Y[n], 2)) + 3 * Math.Abs(g.Z[f] - g.Z[n]); if (neu < weit.GetValueOrDefault(n, double.MaxValue)) { weit[n] = neu; haufen.Enqueue(n, neu); } }
        }
        return null;
    }
}
