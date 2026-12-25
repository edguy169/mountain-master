using System.Diagnostics;
using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Fern;

namespace MountainMaster.Tests.Karriere.Fern;

/// <summary>Eine Welt, in der jeden Tag Leute zu Bergen mit Etappenblatt fahren.</summary>
public static class Fernwelt
{
    public sealed class Zaehler { public int Fahrten, Gipfel, Tote, Verletzt, Neu, Expeditionen, Gelernt; public double Punkte; public readonly List<string> Was = new(); }
    /// <summary>Hört mit, ohne etwas zu tun.</summary>
    public sealed class Ohr : Thema
    {
        public override string Kennung => "ohr"; public readonly Zaehler Z = new(); public readonly List<Meldung> Alles = new();
        protected override void Verbinde()
        {
            Auf<FerneTourVorbei>(m => { Z.Fahrten++; if (m.Expedition) Z.Expeditionen++; Alles.Add(m); }); Auf<Gipfel>(m => { Z.Gipfel++; Alles.Add(m); }); Auf<Gestorben>(m => { Z.Tote++; Alles.Add(m); }); Auf<AmBergVerletzt>(m => { Z.Verletzt++; Alles.Add(m); });
            Auf<RouteEroeffnet>(m => { Z.Neu++; Alles.Add(m); }); Auf<AmBergGelernt>(m => { Z.Gelernt++; Z.Punkte += m.Was.Sum(w => w.Punkte); Alles.Add(m); }); Auf<VomBergZurueck>(m => Alles.Add(m));
        }
    }

    /// <summary>Plant nichts von selbst, damit nur losgeht, wen die Prüfung schickt.</summary>
    public sealed class Ruhe : Kern.Karriere.Platzhalter.PlanungPlatzhalter { protected override void Verbinde() { } protected override void Kommt(Mensch p) { } protected override void NeueWelt() { } }
    public static Themenwahl Themen => Themenwahl.Nur("fern").Statt("planung", () => new Ruhe());
    public static (Karrierewelt K, Ohr O) Neu(int leute, long saat = 1) { Ohr? o = null; var k = Weltprobe.Neu(leute, saat, Themen.Und(() => o = new Ohr())); return (k, o!); }
    public static IFern Fern(Karrierewelt k) => k.Fern;
    /// <summary>Alle Ziele mit Blatt, die leichteren zuerst.</summary>
    public static string[] Ziele(Karrierewelt k) => Blattregal.Von(k.Kern).Karten.SelectMany(x => x.Ziele).Distinct().Where(k.Fern.HatBlatt).Where(z => k.Regeln.Berge.Finde(z) is not null).OrderBy(z => z, StringComparer.Ordinal).ToArray();

    /// <summary>Schickt so viele Teams los, wie gewünscht, mit Leuten, die gerade nichts vorhaben.</summary>
    public static int Schicke(Karrierewelt k, string[] ziele, int zahl, Zufall w, bool linien = false)
    {
        int los = 0; var frei = k.Bestand.Lebende.Where(p => k.Leute.KannKlettern(p.Nummer) && k.Fahrten.Von(p.Nummer).Count == 0).Select(p => p.Nummer).ToList();
        for (int i = 0; i < zahl && frei.Count >= 2; i++)
        {
            string ziel = ziele[(int)w.RandRange(ziele.Length)]; var b = k.Regeln.Berge[ziel]; int n = Math.Min(frei.Count, b.Hoehe >= 6500 ? 4 + (int)w.RandRange(5) : 2 + (int)w.RandRange(2)); var leute = new int[n]; for (int j = 0; j < n; j++) { int x = (int)w.RandRange(frei.Count); leute[j] = frei[x]; frei[x] = frei[^1]; frei.RemoveAt(frei.Count - 1); }
            var art = b.Hoehe >= 6500 ? Fahrtart.Expedition : Fahrtart.Tour; string route = ""; if (linien && k.Fern.Routen(ziel).Where(r => !r.Bekannt).ToArray() is { Length: > 0 } neu) route = neu[(int)w.RandRange(neu.Length)].Id; if (k.Fahrten.Plane(new Fahrtplan("probe", art, ziel, route, leute[0], leute, k.Heute, k.Zeit.Bergtage(ziel, art))).Fahrt is not null) los++;
        }
        return los;
    }

    public static void Zeige(int leute, int jeWoche, int wochen, bool linien, TextWriter aus, double hoechstens = 9000)
    {
        var uhr = Stopwatch.StartNew(); var (k, o) = Neu(leute); var z = Ziele(k).Where(x => k.Regeln.Berge[x].Hoehe <= hoechstens).ToArray(); aus.WriteLine($"{leute} Leute, {z.Length} Ziele mit Blatt, Welt in {uhr.Elapsed.TotalSeconds:0.0} s, Regal gelesen in {Blattregal.Von(k.Kern).Ladezeit:0} ms, {Blattregal.Von(k.Kern).Bytes / 1048576.0:0.0} MB"); var w = new Zufall("fernwelt"); k.BisZu(new DateOnly(1963, 6, 1)); k.Messung.An = true;
        for (int i = 0; i < wochen; i++) { var u = Stopwatch.StartNew(); int los = 0; double bauen = 0; for (int t = 0; t < 7; t++) { var q = Stopwatch.StartNew(); los += Schicke(k, z, jeWoche / 7 + (t < jeWoche % 7 ? 1 : 0), w, linien); bauen += q.Elapsed.TotalMilliseconds; k.Weiter(); } aus.WriteLine($"Woche {i + 1}: {los} los, {u.Elapsed.TotalMilliseconds - bauen:0} ms, {k.Fahrten.Alle.Count} unterwegs"); }
        foreach (var m in k.Messung.Zeiten.Where(m => m.Thema == "fern")) aus.WriteLine($"  {m.Was}: {m.Ms:0} ms, {m.Mal} mal");
        aus.WriteLine($"  belegt {GC.GetTotalMemory(true) / 1048576} MB"); k.Weiter(90); var x = o.Z; aus.WriteLine($"{x.Fahrten} Fahrten ({x.Expeditionen} Expeditionen), {x.Gipfel} mit Gipfel, {x.Tote} Tote, {x.Verletzt} Verletzungen, {x.Neu} neue Routen, {x.Gelernt} lernten zusammen {x.Punkte:0} Punkte"); aus.WriteLine($"Spielstand {Weltprobe.Stand(k).Length / 1024} KB"); foreach (var g in o.Alles.OfType<VomBergZurueck>().GroupBy(m => (m.Fahrt.Art, Hoch: k.Regeln.Berge[m.Fahrt.Ziel].Hoehe switch { < 3000 => "unter 3.000", < 5000 => "bis 5.000", < 6500 => "bis 6.500", < 8000 => "bis 8.000", _ => "Achttausender" })).OrderBy(g => g.Key)) aus.WriteLine($"  {g.Key.Art} {g.Key.Hoch}: {g.Count()} Fahrten, {100.0 * g.Count(m => m.Ergebnis.Oben.Count > 0) / g.Count():0} % oben, {g.Average(m => m.Fahrt.BergBis.DayNumber - m.Fahrt.BergAb.DayNumber + 1):0.0} Tage, Tote {o.Alles.OfType<Gestorben>().Count(t => g.Any(m => m.Fahrt.Leute.Contains(t.Wer)))} von {g.Sum(m => m.Fahrt.Leute.Count)}");
        foreach (var g in o.Alles.OfType<FerneTourVorbei>().GroupBy(m => m.Versuche).OrderBy(g => g.Key)) aus.WriteLine($"  {g.Key} Versuche: {g.Count()} mal, mit Gipfel {g.Count(m => m.Stunden > 0)}");
        foreach (var m in o.Alles.OfType<FerneTourVorbei>().Where(m => !m.Expedition).Take(12)) { var r = k.Fern.Routen(m.Fahrt.Ziel).FirstOrDefault(r => r.Id == m.Fahrt.Route); double B(Faehigkeit f) => m.Fahrt.Leute.Max(w => k.Leute.Koennen(w, f)); aus.WriteLine($"  {m.Fahrt.Route}: Fels {r?.Fels}, Eis {r?.Eis}, {r?.Hoehenmeter:0} hm, beste Fels {B(Faehigkeit.Fels):0} Eis {B(Faehigkeit.Eis):0} Ausdauer {B(Faehigkeit.Ausdauer):0}, {m.Versuche} Versuche, höchster Punkt {m.Hoechster:0} von {k.Regeln.Berge[m.Fahrt.Ziel].Hoehe:0}, {m.Stunden:0.0} h"); }
        double Luft(FerneTourVorbei m, Func<IEnumerable<double>, double> wie) { var r = k.Fern.Routen(m.Fahrt.Ziel).First(r => r.Id == m.Fahrt.Route); return Math.Min(wie(m.Fahrt.Leute.Select(w => (double)k.Bestand[w].Kletterer[Faehigkeit.Fels])) - r.Fels, wie(m.Fahrt.Leute.Select(w => (double)k.Bestand[w].Kletterer[Faehigkeit.Eis])) - r.Eis); }
        foreach (var (name, wie) in new (string, Func<IEnumerable<double>, double>)[] { ("der Beste", x => x.Max()), ("der Schwächste", x => x.Min()) }) aus.WriteLine($"  {name} über der Route: " + string.Join(", ", o.Alles.OfType<FerneTourVorbei>().Where(m => !m.Expedition && m.Versuche > 0).GroupBy(m => Math.Round(Luft(m, wie))).OrderBy(g => g.Key).Select(g => $"{g.Key}: {g.Count(m => m.Stunden > 0)}/{g.Count()}, gleich um {g.Count(m => m.Hoechster == 0)}")));
        foreach (var m in o.Alles.OfType<RouteEroeffnet>().Take(6)) aus.WriteLine($"  {m.Am:dd.MM.yyyy} {m.Name} am {k.Regeln.Berge[m.Ziel].Name} ({m.Route})"); foreach (var m in o.Alles.OfType<AmBergGelernt>().Take(3)) aus.WriteLine("  lernt " + string.Join(", ", m.Was.Select(s => $"{s.Faehigkeit} {s.Punkte:0.0} bei {s.Schwere}")));
    }

    /// <summary>Was es kostet, ein Blatt aufzuschlagen: auspacken, Gelände, Linien als Routen, Rechenkern.</summary>
    public static void Aufschlagen(TextWriter aus)
    {
        using var k = KletterHilfe.Neu(1); var r = Blattregal.Von(k); var u = new Stopwatch(); var z = new double[5]; double T() { double t = u.Elapsed.TotalMilliseconds; u.Restart(); return t; } var um = typeof(Etappenblatt).GetMethod("ZumRechnen", (System.Reflection.BindingFlags)(-1))!; Func<string, (int, string, string)?> nie = _ => null;
        foreach (int runde in new[] { 0, 1, 2, 3, 4, 5 })
        {
            Array.Clear(z); int n = 0; long vorher = GC.GetTotalMemory(true); var halt = new List<object>();
            foreach (var x in r.Karten)
            {
                u.Restart(); var b = Blattdatei.Lies(File.ReadAllBytes(Path.Combine(k.Wurzel, "daten", "etappen", x.Ordner + Blattdatei.Endung))); z[0] += T(); var c = (Etappenblatt)um.Invoke(b, new object[] { nie })!; z[1] += T(); _ = c.Gelaende; z[2] += T(); Spielkern kern; try { kern = Vergleich.FuerBlatt(k, c, 1963, 1); } catch (System.Reflection.TargetInvocationException) { continue; } z[3] += T(); _ = kern.Unterwegs.Rechnung; z[4] += T(); n++; halt.Add(kern);
            }
            aus.WriteLine($"{n} Blätter, je Blatt: auspacken {z[0] / n:0.0} ms, Linien {z[1] / n:0.0}, Gelände {z[2] / n:0.0}, Kern {z[3] / n:0.0}, unterwegs {z[4] / n:0.0}; {(GC.GetTotalMemory(true) - vorher) / 1048576.0 / n:0.0} MB je Kern"); GC.KeepAlive(halt);
        }
    }

    /// <summary>Wie viele Tage im Monat gutes Wetter ist, und wie oft drei Tage am Stück.</summary>
    public static void Wettertage(TextWriter aus)
    {
        using var k = KletterHilfe.Neu(1); foreach (string karte in new[] { "massiv_06_eiger_moench_jungfrau", "massiv_05_mont_blanc", "massiv_09_yosemite", "massiv_01_everest" }) { var w = Vergleich.FuerBlatt(k, Blattregal.Von(k).Hole(karte), 1963, 1).Welt!; aus.WriteLine(karte + ": " + string.Join(", ", new[] { 1, 5, 7, 9 }.Select(m => { int gut = 0, drei = 0, n = 0; for (int j = 1963; j < 1983; j++) for (var t = new DateOnly(j, m, 1); t.Month == m; t = t.AddDays(1)) { bool G(int d) => w.Vorhersage.Tagesphase(w.Zone, t.AddDays(d)) == Kern.Welt.Phase.Gut; n++; if (G(0)) { gut++; if (G(1) && G(2)) drei++; } } return $"Monat {m} {100.0 * gut / n:0} % gut, {100.0 * drei / n:0} % drei am Stück"; }))); }
    }
}
