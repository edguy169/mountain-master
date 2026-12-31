using System.Globalization;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Fern;

namespace MountainMaster.Tests.Karriere.Zeit;

/// <summary>Zum Ansehen, keine Prüfung: eine Welt ohne Spieler über viele Jahre, und wie lange eine Woche im Hochsommer dauert (Auftrag WM-ZEIT, Paket 4 und Probe am Ende).</summary>
public static class Zeitprobe
{
    private sealed class Jahr { public int Touren, Expeditionen, Gipfel, Leute, Verletzt, Schwer, TotBerg, TotSonst, Zwischenfaelle, Reisetage, Neu; public long Kosten; }

    public static int Welt(int von, int bis, int leute, long saat, TextWriter aus)
    {
        var k = Weltprobe.Neu(leute, saat); var je = new SortedDictionary<int, Jahr>(); Jahr J() { if (!je.TryGetValue(k.Heute.Year, out var j)) je[k.Heute.Year] = j = new(); return j; } var ursache = new SortedDictionary<string, int>(StringComparer.Ordinal); var berg = new Dictionary<string, (int Touren, int Gipfel, int Tote)>(StringComparer.Ordinal); void B(string z, int t, int g, int d) { var x = berg.GetValueOrDefault(z); berg[z] = (x.Touren + t, x.Gipfel + g, x.Tote + d); }
        k.Verteiler.Hoere<VomBergZurueck>("probe", m => { var j = J(); if (k.Regeln.Berge[m.Fahrt.Ziel].Hoehe >= 6500) j.Expeditionen++; else j.Touren++; j.Leute += m.Fahrt.Leute.Count; if (m.Ergebnis.Oben.Count > 0) j.Gipfel++; B(m.Fahrt.Ziel, 1, m.Ergebnis.Oben.Count > 0 ? 1 : 0, 0); }); k.Verteiler.Hoere<Verletzt>("probe", _ => J().Verletzt++); k.Verteiler.Hoere<AmBergVerletzt>("probe", m => { if ((int)m.Stufe >= 3) J().Schwer++; });
        k.Verteiler.Hoere<Gestorben>("probe", m => { if (m.Art is Todesart.AmBerg or Todesart.Verschollen) { J().TotBerg++; B(m.Ziel, 0, 0, 1); ursache[m.Ziel + "|" + m.Ursache] = ursache.GetValueOrDefault(m.Ziel + "|" + m.Ursache) + 1; } else J().TotSonst++; }); k.Verteiler.Hoere<Zwischenfall>("probe", _ => J().Zwischenfaelle++); k.Verteiler.Hoere<RouteEroeffnet>("probe", _ => J().Neu++); k.Verteiler.Hoere<FahrtBeginnt>("probe", m => { var r = k.Zeit.Reise(m.Fahrt.Leiter, m.Fahrt.Ziel, m.Fahrt.Abreise); J().Reisetage += r.TageHin; J().Kosten += r.Kosten; });
        double s = Weltprobe.Laufe(k, new DateOnly(bis + 1, 1, 1)); aus.WriteLine(string.Create(CultureInfo.InvariantCulture, $"Welt ohne Spieler, {leute} Leute, {von} bis {bis}, {s:0} Sekunden")); aus.WriteLine("| Jahr | Touren | auf Berge ab 6.500 m | mit Gipfel | verletzt | davon schwer | tot am Berg | tot sonst | neue Routen | Reisetage hin | Kosten je Fahrt |"); aus.WriteLine("|---|---|---|---|---|---|---|---|---|---|---|");
        foreach (var (jahr, j) in je) if (jahr >= von) { int n = Math.Max(1, j.Touren + j.Expeditionen); aus.WriteLine(string.Create(CultureInfo.InvariantCulture, $"| {jahr} | {j.Touren} | {j.Expeditionen} | {100.0 * j.Gipfel / n:0} % | {j.Verletzt} | {j.Schwer} | {j.TotBerg} | {j.TotSonst} | {j.Neu} | {(double)j.Reisetage / n:0.0} | {j.Kosten / n} M |")); }
        string Name(string z) => k.Regeln.Berge.Finde(z)?.Name ?? z; aus.WriteLine(); aus.WriteLine("| Berg | Touren | mit Gipfel | Tote |"); aus.WriteLine("|---|---|---|---|"); foreach (var (z, x) in berg.OrderByDescending(b => b.Value.Tote).ThenByDescending(b => b.Value.Touren).Take(12)) aus.WriteLine($"| {Name(z)} | {x.Touren} | {x.Gipfel} | {x.Tote}, {string.Join(", ", ursache.Where(u => u.Key.StartsWith(z + "|", StringComparison.Ordinal)).Select(u => u.Key[(z.Length + 1)..] + " " + u.Value))} |"); aus.WriteLine(); foreach (var (z, x) in berg.OrderByDescending(b => b.Value.Touren).Take(8)) aus.WriteLine($"| {Name(z)} | {x.Touren} | {x.Gipfel} | {x.Tote} |"); aus.WriteLine($"{berg.Count} verschiedene Berge"); return 0;
    }

    /// <summary>Eine ruhige und eine volle Woche in jedem dieser Jahre, einmal wie die Welt sie von selbst füllt und einmal mit so vielen zusätzlichen fernen Teams.</summary>
    public static int Tempo(int[] jahre, int leute, int dazu, TextWriter aus)
    {
        var k = Weltprobe.Neu(leute); foreach (int jahr in jahre)
        {
            var (ruhig, sommer, unterwegs, langsam) = Weltprobe.ZweiWochen(k, jahr); aus.WriteLine(string.Create(CultureInfo.InvariantCulture, $"{jahr}: ruhig {ruhig * 1000:0} ms, Hochsommer {sommer * 1000:0} ms, {unterwegs} Leute unterwegs. {langsam}")); if (dazu == 0) continue;
            var ziele = Fern.Fernwelt.Ziele(k).Where(z => k.Regeln.Berge[z].Hoehe < 6500).ToArray(); var w = new Kern.Zufall("tempo" + jahr); int los = 0; k.Messung.Leeren(); k.Messung.An = true; double s = 0; for (int t = 0; t < 7; t++) { los += Fern.Fernwelt.Schicke(k, ziele, dazu / 7, w); s += Weltprobe.Laufe(k, k.Heute.AddDays(1)); } k.Messung.An = false; double fern = k.Messung.Zeiten.Where(z => z.Thema == "fern").Sum(z => z.Ms), zeit = k.Messung.Zeiten.Where(z => z.Thema == "zeit").Sum(z => z.Ms);
            aus.WriteLine(string.Create(CultureInfo.InvariantCulture, $"{jahr} mit {los} Fahrten mehr in einer Woche: {s * 1000:0} ms, davon fern {fern:0} ms, Thema Zeit {zeit:0} ms. {Weltprobe.Zeiten(k)}")); k.Messung.Leeren();
        }
        return 0;
    }
}
