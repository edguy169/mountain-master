using System.Collections;
using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Tests.Karriere.Fix11;
using static MountainMaster.Tests.Karriere.Fix11.Innen;

namespace MountainMaster.Tests.Karriere.Beheben;

/// <summary>Die angenommenen Fragen 2 bis 4 aus BERICHT_WM_EXPEDITIONEN: zuerst erkunden, so lange bleiben wie ausgerechnet, nach einem Fehlschlag erst im nächsten Jahr wieder.</summary>
public static class PlanBehebenTests
{
    /// <summary>Zwei Jahre Welt. Gesammelt wird jede Expedition, die losfährt, und was aus ihr wurde.</summary>
    [Pruefung]
    public static void Fragen_3_und_4_eine_Welt_von_1963_bis_1965()
    {
        var k = Weltprobe.Neu(int.TryParse(Environment.GetEnvironmentVariable("MM_LEUTE"), out int zahl) ? zahl : 1000, 5, WeiterspielenTests.MitFragen); var los = new SortedDictionary<int, (Fahrt F, int Geplant, int Jahr, DateOnly Seit)>(); var platzt = new Dictionary<string, int>(); var erkundet = new List<(string Verein, string Ziel, string Linie, int Nr)>(); var uhr = System.Diagnostics.Stopwatch.StartNew();
        var exp = Feld<IDictionary>(k.Expeditionen, "_exp"); var vereine = Feld<IDictionary>(k.Expeditionen, "_vereine"); var seit = new Dictionary<int, DateOnly>(); var bekannt = new HashSet<int>(); var nochmal = new List<string>();
        k.Verteiler.Hoere<FahrtGeplatzt>("probe", m => { if (m.Fahrt.Art == Fahrtart.Expedition) platzt[m.Grund.ToString()] = platzt.GetValueOrDefault(m.Grund.ToString()) + 1; });
        while (k.Heute < new DateOnly(int.TryParse(Environment.GetEnvironmentVariable("MM_BIS"), out int bis) ? bis : 1965, 1, 1))
        {
            k.Weiter(1); foreach (var f in k.Fahrten.Alle.Where(f => f.Art == Fahrtart.Expedition).ToArray())
            {
                seit.TryAdd(f.Nr, k.Heute); if (bekannt.Add(f.Nr) && exp[f.Nr] is { } x && Feld<IDictionary>(x, "Marken").Contains("erkundung")) foreach (var v in vereine.Values) if (Feld<int>(v!, "Fahrt") == f.Nr) erkundet.Add((Feld<string>(v!, "Id"), f.Ziel, Feld<string>(v!, "Route"), f.Nr));
                if (f.Stand == Fahrtstand.Hinreise && !los.ContainsKey(f.Nr)) { los[f.Nr] = (f, f.BergBis.DayNumber - f.BergAb.DayNumber + 1, k.Heute.Year, seit[f.Nr]); foreach (var (a, _, _, _) in los.Values.Where(y => y.F.Nr != f.Nr && y.F.Ziel == f.Ziel && y.F.Leiter == f.Leiter && y.Jahr == k.Heute.Year)) if (!k.Ruhm.TourenVon(f.Leiter).Any(t => t.Ziel == f.Ziel && t.Oben.Count > 0 && t.Tag.Year == k.Heute.Year)) nochmal.Add($"{f.Von} {f.Leiter} {f.Ziel} {a.Abreise} {f.Abreise}"); }
            }
        }
        var gerechnet = los.Values.Where(y => y.F.Leute.Count >= 4 && y.Seit > new DateOnly(1963, 1, 10) && k.Fern.Hoehen(y.F.Ziel, y.F.Route) is { Count: > 0 } && k.Regeln.Berge[y.F.Ziel].Hoehe >= 5000).ToArray(); int anders = gerechnet.Count(y => y.Geplant != k.Planung.Bergtage(y.F.Ziel, y.F.Route));
        Console.WriteLine($"  {uhr.Elapsed.TotalSeconds:0} s, {bekannt.Count} Expeditionen geplant, {los.Count} losgefahren, geplatzt: {string.Join(", ", platzt.Select(p => p.Key + " " + p.Value))}; erkundet {erkundet.Count}: {string.Join(", ", erkundet.Select(e => e.Ziel + " für " + e.Linie))}"); Console.WriteLine("  Tage: " + string.Join(" ", los.Values.Select(y => $"{y.F.Ziel[4..Math.Min(22, y.F.Ziel.Length)]}/{y.F.Leute.Count}:{y.Geplant}").Take(60)));
        Ist.Gleich(0, nochmal.Count, "nicht zweimal im selben Jahr an denselben Berg: " + string.Join(", ", nochmal)); Ist.Wahr(erkundet.GroupBy(e => e.Verein + e.Linie).All(g => g.Count() == 1), "jede Linie nur einmal"); Console.WriteLine($"  {anders} von {gerechnet.Length} nach dem Plan des Leiters"); Ist.Wahr(anders * 2 > gerechnet.Length && anders > 0, "die Dauer kommt vom Leiter, nicht vom Berg");
    }

    /// <summary>Kennt der Organisator die Linie nicht, fahren zuerst vier Leute auf einer bekannten Route hin. Das Ziel bleibt, und danach geht es richtig los.</summary>
    [Pruefung]
    public static void Frage_2_Vereine_erkunden_zuerst()
    {
        var k = Weltprobe.Neu(400, 5, WeiterspielenTests.MitFragen); k.Weiter(3); var e = k.Expeditionen; var v = Feld<IDictionary>(e, "_vereine").Values.Cast<object>().First(x => Feld<int>(x, "Chef") > 0 && Feld<int>(x, "Fahrt") == 0); int chef = Feld<int>(v, "Chef"); var g = k.Geld.AlleGeber(1963).First(x => x.Kennung == Feld<string>(v, "Id"));
        var P = e.GetType().GetProperty("P", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.GetValue(e)!; var ab = new DateOnly(1963, 7, 1); object? da = null; string linie = "";
        foreach (var info in k.Regeln.Berge.Alle.Where(b => b.Hoehe is > 5500 and < 7000 && k.Fern.HatBlatt(b.Id) && k.Zeit.GuteMonate(b.Id).Contains(7) && k.Expeditionen.Genehmigung(chef, b.Id, ab, 4).Stand == Genehmigungsstand.Unnoetig))
        {
            var b = Rufe(P, "Berg", info.Id)!; if (!Feld<bool>(b, "Expedition") || !k.Fern.Routen(info.Id).Any(r => r.Bekannt) || k.Fern.Routen(info.Id).FirstOrDefault(r => !r.Bekannt && !r.InDerWand) is not { } neu || k.Planung.KenntGenug(chef, info.Id, neu.Id)) continue;
            Setze(v, "Ziel", info.Id); Setze(v, "Route", neu.Id); Setze(v, "Neu", true); Setze(v, "Erkundet", ""); Setze(v, "Versuche", 0); var wen = k.Bestand.Alle.Where(p => p.Art == Personenart.Kletterer && p.Lebt).Select(p => p.Nummer).ToArray(); bool ja = false; k.Verteiler.Schritt(() => ja = (bool)Rufe(e, "Erkundet", v, g, b, 1e7, ab, wen, false)!); if (ja && k.Fahrten.Finde(Feld<int>(v, "Fahrt")) is not null) { da = v; linie = neu.Id; break; }
        }
        Ist.Wahr(da is not null, "es gibt einen Berg dafür"); var f = k.Fahrten.Finde(Feld<int>(v, "Fahrt"))!; Ist.Wahr(f.Leute.Count is 4, "zu viert: " + f.Leute.Count); Ist.Wahr(k.Fern.Routen(f.Ziel).First(r => r.Id == f.Route).Bekannt, "auf einer bekannten Route"); string ziel = f.Ziel; 
        while (k.Heute < ab.AddDays(200) && Feld<int>(v, "Fahrt") == f.Nr) k.Weiter(1); Ist.Gleich(0, Feld<int>(v, "Versuche"), "das war noch kein Versuch"); Ist.Gleich(ziel, Feld<string>(v, "Ziel"), "das Ziel bleibt"); Ist.Gleich(linie, Feld<string>(v, "Route"), "die Linie auch");
        var noch = Rufe(P, "Berg", ziel)!; bool wieder = true; k.Verteiler.Schritt(() => wieder = (bool)Rufe(e, "Erkundet", v, g, noch, 1e7, k.Heute.AddDays(200), Array.Empty<int>(), false)!); Ist.Wahr(!wieder, "erkundet wird einmal");
    }
}
