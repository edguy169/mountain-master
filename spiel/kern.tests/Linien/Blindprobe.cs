using System.Diagnostics;
using MountainMaster.Kern;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Linien;
using MountainMaster.Kern.Welt;
using MountainMaster.Tests.Bewegung;
using MountainMaster.Tests.Welt;

namespace MountainMaster.Tests.Linien;

/// <summary>
/// Wie gut ist die Suche (P136, Auftrag S4)? An El Capitan und an der Eiger-Nordwand suchen verschiedene Kletterer Linien, ohne dass die Szene eine einzige Route kennt.
/// Danach wird verglichen. Gefunden ist eine echte Route, wenn weniger als 30 % der Felder anders sind. Nur ein Bericht, gedreht wird nichts.
/// </summary>
public static class Blindprobe
{
    private sealed record Wer(string Name, Plankopf Kopf);
    // Dieselben sechs wie in verfahren/linien_suchen.py
    private static readonly Wer[] Leute =
    {
        new("Vorsichtige Bergsteigerin", new(new Blick(3, 3, 5, 5, Zug.Vorsichtig), 5)), new("Solider Alpinist", new(new Blick(5, 4, 5, 5), 5, true)), new("Eisgeher", new(new Blick(4, 6, 5, 5), 6, true)),
        new("Felskletterer", new(new Blick(7, 3, 6, 6), 6, true)), new("Waghalsiger Neuling", new(new Blick(6, 5, 3, 3, Zug.Waghalsig), 5, true)), new("Spitzenkletterer", new(new Blick(8, 7, 8, 7, Zug.Waghalsig), 8, true, true)),
        new("Einer, der jedes Feld kennt", new(new Blick(8, 7, 8, 7), 8, true, true)),       // nur zum Vergleich: Liegt es am Wissen oder an der Suche?
    };

    /// <summary>Mit <paramref name="datei"/> kommen die gefundenen Linien am El Capitan samt Feldern in eine JSON-Datei (zweiter Test nach P319).</summary>
    public static void Lauf(TextWriter aus, string? datei = null)
    {
        foreach (var (gegend, berg, route, titel, zumGipfel) in new[] { (Ort.Yosemite, "El Capitan", "Nose", "El Capitan", false), (Ort.Eiger, "Eiger", "Heckmair", "Eiger-Nordwand", true) })
        {
            if (datei is not null && gegend != Ort.Yosemite) continue;
            var welt = BewegungHilfe.Welt(gegend, 1963, 1); var g = welt.Gelaende;
            int netz = g.Routen.First(r => r.Felder.Length > 20 && r.Name.Contains(route)).Felder.Where(f => g.Wand[f] > 0).GroupBy(f => g.Wand[f] - 1).OrderByDescending(x => x.Count()).First().Key;
            int gipfel = g.Orte.First(o => o.Art == "gipfel" && o.Name == berg).Feld;
            var echte = g.Routen.Where(r => r.GleichWie is null && r.Felder.Length > 1 && r.Felder.Count(f => g.Wand[f] == netz + 1) > .5 * r.Felder.Length).ToArray();
            var plan = new Linienplaner(welt, BewegungHilfe.Regeln, new Linienregeln(JahrTests.Daten["linien"]), new Linienbuch(g));
            var (unten, oben) = plan.Rand(netz);
            // Am Eiger muss die Linie bis zum Gipfel, am El Capitan reicht der obere Rand der Wand
            if (zumGipfel) oben = new[] { gipfel };
            bool Darf(int f) => g.Wand[f] == netz + 1 || (zumGipfel && Math.Abs(g.X[f] - g.X[gipfel]) < 300 && Math.Abs(g.Y[f] - g.Y[gipfel]) < 300);
            // Abschnitte am Wandfuß von je 150 m, in jedem darf man einsteigen
            double sx = 0, sy = 0; foreach (int f in g.Wandnetze[netz].FeldJePunkt.Where(f => f >= 0).Distinct()) if (g.Richtung[f] != 255) { double a = g.Richtung[f] * Math.PI / 90; sx += Math.Sin(a); sy -= Math.Cos(a); }
            var fuesse = unten.GroupBy(f => (int)Math.Floor((g.X[f] * -sy + g.Y[f] * sx) / Math.Sqrt(sx * sx + sy * sy) / 150)).OrderBy(x => x.Key).Select(x => x.ToArray()).ToArray();
            aus.WriteLine($"{titel}: {echte.Length} echte Routen in der Wand, {fuesse.Length} Einstiege{(zumGipfel ? ", jede Linie bis zum Gipfel" : "")}");
            var gefunden = new List<(int[] Felder, HashSet<int> Zaehlt, string Wer)>(); var uhr = Stopwatch.StartNew(); int suchen = 0;
            foreach (var w in Leute)
            {
                // Er hat sich die Wand gut angesehen, mit dem Fernglas von fünf Plätzen davor. Was man von dort nicht sieht, bleibt grau
                var k = new EigeneKarte(g.Berg, "blind|" + w.Name);
                if (w == Leute[^1]) k.Lerne(g.Wandnetze[netz].FeldJePunkt.Where(f => f >= 0).Distinct(), 3);
                else foreach (int p in Plaetze(g, netz, sx, sy)) welt.Lernen.Fernglas(k, w.Kopf.Blick, p, 1, true);
                int neu = 0;
                foreach (var fuss in fuesse)
                {
                    suchen++;
                    foreach (var v in plan.Vorschlaege(k, w.Kopf, fuss, oben, darf: Darf))
                    {
                        var z = Neuheit.Zaehlt(g, v.Linie.Felder);
                        if (gefunden.Any(o => Neuheit.Neu(z, o.Zaehlt) < plan.Regeln.NeuAb)) continue;
                        gefunden.Add((v.Linie.Felder.ToArray(), z, w.Name)); neu++;
                    }
                }
                aus.WriteLine($"  {w.Name}: {neu} verschiedene Linien");
            }
            aus.WriteLine($"  {suchen} Suchen in {uhr.Elapsed.TotalSeconds:0.0} s, zusammen {gefunden.Count} Linien");
            if (datei is not null)
                File.WriteAllText(datei, System.Text.Json.JsonSerializer.Serialize(new
                {
                    stand = "Zweiter Test am El Capitan (P319), gesucht vom Spiel (spiel/kern.tests, blindprobe), bevor die neu recherchierten Routen in der Karte standen",
                    regel = "Gefunden gilt eine echte Route, wenn weniger als 30 % der Felder anders sind", wand = g.Wandnetze[netz].Kurz, routen_in_der_karte = echte.Select(r => r.Id).ToArray(),
                    linien = gefunden.Select((l, i) => new { nr = i + 1, kletterer = l.Wer, fels = l.Felder.Max(f => g.Fels[f]), felder = l.Felder }).ToArray(),
                }, new System.Text.Json.JsonSerializerOptions { Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping }));
            var am = echte.Select(r => (Route: r, Beste: gefunden.Select(l => (l.Wer, Gleich: 1 - Neuheit.Neu(l.Zaehlt, r.Felder.ToHashSet()))).OrderByDescending(x => x.Gleich).FirstOrDefault(),
                Daneben: gefunden.Select(l => l.Zaehlt.Count(f => r.Felder.Contains(f) || r.Felder.Any(x => g.SindNachbarn(x, f))) / (double)l.Zaehlt.Count).DefaultIfEmpty(0).Max())).ToArray();
            aus.WriteLine($"  Echte Routen gefunden: {am.Count(x => x.Beste.Gleich > 1 - plan.Regeln.NeuAb)} von {echte.Length}. Auf der Route oder direkt daneben (mindestens 70 %): {am.Count(x => x.Daneben > 1 - plan.Regeln.NeuAb)}");
            foreach (var x in am.OrderByDescending(x => x.Beste.Gleich)) aus.WriteLine($"    {x.Route.Name,-46} {x.Beste.Gleich,5:P0} gleich, {x.Daneben,5:P0} mit Nachbarfeldern, {x.Beste.Wer}");
            int leicht = echte.Min(r => r.Felder.Max(f => Math.Max(g.Fels[f], g.Eis[f])));
            aus.WriteLine($"  Leichteste echte Route in der Wand: Wert {leicht}. Leichtere gefundene Linien: {gefunden.Count(l => l.Felder.Max(f => Math.Max(g.Fels[f], g.Eis[f])) < leicht)}. Über Felder mit 9 oder 10: {gefunden.Count(l => l.Felder.Any(f => Math.Max(g.Fels[f], g.Eis[f]) >= 9))}");
        }
    }

    /// <summary>Fünf Plätze zwei Kilometer vor der Wand, über ihre Breite verteilt, je das höchste begehbare Feld in der Nähe.</summary>
    private static IEnumerable<int> Plaetze(Gelaende g, int netz, double sx, double sy)
    {
        var f = g.Wandnetze[netz].FeldJePunkt.Where(x => x >= 0).Distinct().ToArray(); double l = Math.Sqrt(sx * sx + sy * sy), nx = sx / l, ny = sy / l;
        var quer = f.Select(x => g.X[x] * -ny + g.Y[x] * nx).OrderBy(x => x).ToArray(); double mitte = f.Average(x => g.X[x] * nx + g.Y[x] * ny);
        foreach (double q in new[] { .05, .25, .5, .75, .95 })
        {
            double u = quer[(int)(q * (quer.Length - 1))], v = mitte + 2000;
            var nah = g.FelderInDerNaehe(u * -ny + v * nx, u * nx + v * ny, 400);
            if (nah.Count > 0) yield return nah.OrderByDescending(x => g.Art[x] == Gelaende.Klettern ? 0 : g.Z[x]).First();
        }
    }
}
