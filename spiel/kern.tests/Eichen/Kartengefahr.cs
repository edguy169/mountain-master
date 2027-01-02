using MountainMaster.Kern;
using MountainMaster.Kern.Karriere.Fern;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Tests.Karriere.Fern;

namespace MountainMaster.Tests.Eichen;

/// <summary>Was die Karte an Eis und Steinen auf einer Messroute sagt, ohne dass jemand geht (EICHEN-Q): je Stelle die Chance, dort einmal getroffen zu werden, und wo das meiste herkommt. Zum Suchen der Ursache, wenn ein Berg danebenliegt.</summary>
public static class Kartengefahr
{
    public static void Zeige(string nur, TextWriter aus)
    {
        using var haupt = Bergmessung.Haupt(); foreach (var b in Messberge.Alle(nur))
        {
            var k = Vergleich.FuerBlatt(haupt, Blattregal.Von(haupt).Hole(b.Karte), b.Jahr, 9000); var g = k.Gelaende!; var R = k.Vorausschau.U.Gefahren.R; var weg = MountainMaster.Kern.Linien.Linie.Aus(g.Route(b.Route)!).Weg(g, k.Unterwegs.Regeln);
            var l = weg.Stellen.SelectMany(s => s.Glieder.Select(x => (x.Feld, H: s.Minuten / 60 * (s.LaengeM > 0 ? x.LaengeM / s.LaengeM : 1.0 / s.Glieder.Count())))).GroupBy(x => x.Feld).Select(x => (Feld: x.Key, H: x.Sum(y => y.H))).ToArray();
            // Wechten über dem Weg: im Schnitt der Saison mittags, mit allem, was noch hängt
            var tage = Enumerable.Range(0, 60).Select(i => new DateOnly(b.Jahr, b.Monate.Von, 1).AddDays(i)).ToArray(); var gef = k.Vorausschau.U.Gefahren; double W(int f) => g.WechteMittel[f] + g.WechteGross[f] == 0 ? 0 : tage.Average(t => gef.Wechten.BrichtJeTag(f, t, 12) is var (mi, gr) ? (mi * g.WechteMittel[f] + gr * g.WechteGross[f]) / 24 : 0);
            aus.WriteLine($"{b.Name} Wechten von oben: {100 * l.Sum(x => W(x.Feld) * x.H):0.0000} von 100, unter {l.Count(x => g.WechteMittel[x.Feld] + g.WechteGross[x.Feld] > 0)} Stellen: " + string.Join("; ", l.OrderByDescending(x => W(x.Feld) * x.H).Take(5).Select(x => $"Feld {x.Feld} {g.Z[x.Feld]:0} m {g.WechteMittel[x.Feld]}+{g.WechteGross[x.Feld]} {x.H * 60:0} min, je Tag {2400 * W(x.Feld):0.000} %")));
            // Wie weit Sonne, Nachmittag und Leute darüber die Steine gegen den Kartenwert verschieben, je Uhrzeit
            var steinig = l.OrderByDescending(x => g.Stein[x.Feld] * x.H).Take(5).Select(x => x.Feld).ToArray(); aus.WriteLine($"{b.Name} Steine mal Kartenwert um " + string.Join(", ", new[] { 2, 5, 8, 11, 14, 17, 20 }.Select(h => $"{h} Uhr {steinig.Average(f => tage.Average(t => gef.Echt(f, t, h).Stein / Math.Max(1e-12, g.Stein[f] * R.SteinKarte))):0.00}")));
            foreach (var (name, je) in new (string, Func<int, double>)[] { ("Eis", f => g.Serac[f] * R.SeracKarte / 24), ("Steine", f => g.Stein[f] * R.SteinKarte) })
            {
                double ganz = l.Sum(x => je(x.Feld) * x.H); aus.WriteLine($"{b.Name} {name}: {100 * ganz:0.0000} von 100 je Weg hinauf, {l.Count(x => je(x.Feld) > 0)} von {l.Length} Feldern. Am meisten: " + string.Join("; ", l.OrderByDescending(x => je(x.Feld) * x.H).Take(6).Select(x => $"Feld {x.Feld} {g.Z[x.Feld]:0} m {g.Bausteine[g.Baustein[x.Feld]]} {x.H * 60:0} min, Wert {(name == "Eis" ? g.Serac[x.Feld] : g.Stein[x.Feld]):0.#####}, {100 * je(x.Feld) * x.H:0.0000}")));
            }
        }
    }
}
