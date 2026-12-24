using MountainMaster.Kern;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Leiten;
using MountainMaster.Tests.Entscheiden;
using MountainMaster.Kern.Welt;
using MountainMaster.Tests.Welt;

namespace MountainMaster.Tests.Leiten;

/// <summary>S4.2: Expedition planen, Runden zum Anpassen, Leute einteilen. Zahlen aus den Tabellen im Konzept.</summary>
public static class ExpeditionTests
{
    private static Akklimatisierungsplaner Akk => new(JahrTests.Daten["expedition"], KoerperHilfe.Regeln);
    public static readonly Lazy<Expeditionsplaner> Planer = new(() => new Expeditionsplaner(KletterHilfe.Kern.Lagerplaner, LagerplanProbe.A.Value, Akk, new Gipfelwahl(JahrTests.Daten["expedition"]), Umkehrtouren.L.Value));

    /// <summary>Everest-Südseite wie in verfahren/spiel/lagerplan/planer.py: alle 50 m ein guter Platz, außer im Eisbruch und in der Lhotse-Flanke.</summary>
    public static Bergprofil Everest(double tempo = 5, bool flasche = true, double basis = 5300, double gipfel = 8850, double gelaende = 1.3, Gipfelgelaende oben = Gipfelgelaende.SteilOderUnbekannt, params (double Von, double Bis)[] kein)
    {
        if (kein.Length == 0 && basis == 5300) kein = new[] { (5500.0, 5950.0), (6700, 7200) };
        var h = new List<double> { basis }; for (double x = basis + 50; x < gipfel - 50; x += 50) h.Add(x); var pl = h.Select((x, i) => new Platzangebot(i, x, kein.Any(k => x > k.Von && x < k.Bis) ? 0 : 3, true, true, x > 6700 && basis == 5300)).ToList();
        double Zeit(double v, double a, double b, double last, bool o2) => EverestTests.Stunden(v, a, b, 0, o2) * gelaende * last * 1.15;
        return new Bergprofil(pl, (a, b) => Zeit(tempo, h[a], h[b], 1.17, false), (a, b) => LagerplanProbe.Stunden(tempo, h[a], h[b], gelaende), a => Zeit(tempo, h[a], gipfel, 1, flasche) + Zeit(tempo, gipfel, h[a], 1, flasche), oben);
    }
    public static List<Expeditionsmitglied> Team(int kletterer, int traeger, Zufall w, int koennen = 5, Zielgewicht ziel = Zielgewicht.Gross, params Wesen[] leiter)
    {
        var l = new List<Expeditionsmitglied>();
        for (int i = 0; i < kletterer + traeger; i++)
        {
            var k = KoerperHilfe.Mensch(koennen); k.Nummer = i + 1; for (int f = 0; f < 10; f++) k[(Faehigkeit)f] = (int)Math.Clamp(koennen + w.RandInt(-1, 1), 1, 10); if (i == 0) k[Faehigkeit.Fuehrung] = 6;
            var p = new Person(k.Koennen.Select(x => (double)x).ToArray()) { Nummer = k.Nummer, Wesen = i == 0 && leiter.Length > 0 ? leiter[0] : Wesen.Keines }; l.Add(new Expeditionsmitglied(p, k, i >= kletterer, 4 - k[Faehigkeit.Eis], ziel, Leiter: i == 0));
        }
        return l;
    }

    [Pruefung]
    public static void Der_grobe_Plan()
    {
        foreach (var (kl, tr) in new[] { (4, 0), (8, 4), (12, 20), (19, 37) }) foreach (var wesen in new[] { Wesen.Keines, Wesen.Waghalsig, Wesen.Vorsichtig })
        {
            var t = Team(kl, tr, new Zufall(1), 5, Zielgewicht.Gross, wesen); var uhr = System.Diagnostics.Stopwatch.StartNew(); var p = Planer.Value.Plane(t[0].Person, t, Everest(), 1963, true)!;
            Console.WriteLine($"       Everest {kl}+{tr} {wesen}: {p.Zahl}, Lager {string.Join(" ", p.Hoehen)}, groß {p.Gross + 1}, {p.Kg:0} kg, Gipfel {p.Gipfelgruppen} mal {p.Gipfelgruppe}, Aufbau {p.Aufbau.Mitte} ({p.Aufbau.Von} bis {p.Aufbau.Bis}), Runden {p.RundenTage}, alles {p.Tage:0} Tage, zu schwach für die Höhe {p.ZuWenigHoehe.Count}, {uhr.ElapsedMilliseconds} ms; " + string.Join(", ", p.Leute.GroupBy(l => (l.Rolle, l.Gruppe)).OrderBy(g => g.Key).Select(g => $"{g.Key.Rolle} {g.Key.Gruppe + 1}: {g.Count()}")));
        }
        foreach (var (n, b, g, kl) in new[] { ("7.000er", 4600.0, 7200.0, 4), ("6.500er", 4500, 6500, 2) }) { var t = Team(kl, 0, new Zufall(1)); var p = Planer.Value.Plane(t[0].Person, t, Everest(5, false, b, g, 1.3, Gipfelgelaende.GratUndFirn), 1963, false)!; Console.WriteLine($"       {n} zu {kl}: Lager {string.Join(" ", p.Hoehen)}, Aufbau {p.Aufbau.Mitte} ({p.Aufbau.Von} bis {p.Aufbau.Bis}), Runden {p.RundenTage}, alles {p.Tage:0} Tage"); }
    }

    [Pruefung]
    public static void Runden_nach_der_Hoehe()
    {
        (string Name, double Basis, double[] L)[] berge = { ("Everest 1953, acht Lager", 5460, new double[] { 5900, 6200, 6460, 6700, 7000, 7300, 7900, 8500 }), ("Everest, vier Lager", 5364, new double[] { 6065, 6400, 7200, 7900 }), ("Everest, drei Lager", 5364, new double[] { 6400, 7200, 7900 }), ("Everest, zwei Lager", 5364, new double[] { 6400, 7900 }), ("7.000er, fünf Lager", 4600, new double[] { 5000, 5400, 5800, 6200, 6600 }), ("7.000er, zwei Lager", 4600, new double[] { 5500, 6400 }), ("6.000er", 4300, new double[] { 5100 }) };
        foreach (var (n, b, l) in berge) foreach (int h in new[] { 3, 4, 5, 6, 8 })
            Console.WriteLine($"       {n}, Höhe {h}: " + string.Join(" | ", new[] { 1.0, 1.15, 1.3 }.Select(v => { var p = Akk.Plane(KoerperHilfe.Mensch(h), b, l, v); return $"{p.Runden.Count} ({string.Join(",", p.Runden.Select(r => l[r.Lager]))}) {p.Tage} Tage krank {p.KrankBeimGipfel:0}"; })));
    }
}
