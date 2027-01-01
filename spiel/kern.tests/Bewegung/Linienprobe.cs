using MountainMaster.Kern;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Linien;
using MountainMaster.Kern.Welt;
using Linie = MountainMaster.Kern.Linien.Linie;

namespace MountainMaster.Tests.Bewegung;

/// <summary>300 neue Linien an 30 Bergen (Merkliste 50): gemalt und von der Figur vorgeschlagen, mit Ende auf dem Gipfel, auf dem Grat und in der Wand, dazu gekürzte Routen. Zu jeder der Weg hinunter.</summary>
public static class Linienprobe
{
    public static void Lauf(int berge, int je, TextWriter aus)
    {
        var alle = Karten.Ordner(Ort.Wurzel()).SelectMany(Directory.GetDirectories).Select(x => Path.GetFileName(x)!).Where(x => x.StartsWith("massiv_") && !x.StartsWith("massiv_probe")).Distinct().Order(StringComparer.Ordinal).ToArray(); int gut = 0, zahl = 0; var fest = new[] { "massiv_06_eiger_moench_jungfrau", "massiv_09_yosemite", "massiv_07_matterhorn", "massiv_05_mont_blanc", "massiv_08_tre_cime" };
        foreach (string karte in fest.Concat(alle.Where(x => !fest.Contains(x)).Where((_, i) => i % Math.Max(1, alle.Length / (berge * 2)) == 0)))
        {
            if (gut >= berge) break;
            try
            {
                using var k = KletterHilfe.Neu(1); if (!k.Betrete(karte).Ok) continue; var w = k.BaueWelt(1975, 1); var g = k.Gelaende!; var p = k.Linienplaner; var wer = new Plankopf(new Blick(8, 8, 7, 7), 8, true); var eigen = new EigeneKarte(g.Berg, "probe", w.Szene);
                var wand = g.Routen.Where(r => r.Felder.Length > 12 && !r.Versuch && Math.Max(r.WertFels, r.WertEis) >= 4 && r.Felder.Count(f => g.Wand[f] > 0) > 6).OrderByDescending(r => r.Hoehenmeter).FirstOrDefault(); if (wand is null) continue; gut++;
                int netz = wand.Felder.Where(f => g.Wand[f] > 0).GroupBy(f => g.Wand[f] - 1).OrderByDescending(x => x.Count()).First().Key; eigen.Lerne(g.Wandnetze[netz].FeldJePunkt.Where(f => f >= 0).Distinct().ToArray(), 3); var gipfel = k.ZumGipfel(Weg.Auf(g, wand, k.Unterwegs.Regeln)) is { } o ? g.Orte[o.Ort].Feld : wand.Felder[^1];
                var linien = new List<(string Wie, Linie L)>(); var (unten, oben) = p.Rand(netz); int start = wand.Felder[0];
                foreach (var v in p.Vorschlaege(eigen, wer, new[] { start }, new[] { gipfel })) linien.Add(("vorschlag", v.Linie)); foreach (var v in p.KurzeRouten(eigen, wer, netz, unten.Take(40).ToArray())) linien.Add(("vorschlag kurz", v.Linie));
                // Gemalt: Punkte in der Wand, dann bis zum Rand, bis zum Gipfel oder gar nicht weiter
                var drin = g.Wandnetze[netz].FeldJePunkt.Where(f => f >= 0 && g.Wand[f] == netz + 1).Distinct().OrderBy(f => g.Z[f]).ToArray(); var zufall = new Random(karte.Length * 7 + g.N);
                for (int n = 0; n < 40 && linien.Count(x => x.Wie.StartsWith("gemalt")) < je - 4 && drin.Length > 20; n++)
                {
                    var punkte = new List<int> { unten.Length > 0 && n % 2 == 0 ? unten[zufall.Next(unten.Length)] : start, drin[zufall.Next(drin.Length / 4, drin.Length / 2)] }; string wie = (n % 3) switch { 0 => "gemalt gipfel", 1 => "gemalt grat", _ => "gemalt wand" };
                    if (n % 3 == 0) punkte.Add(gipfel); else if (n % 3 == 1 && oben.Length > 0) punkte.Add(oben[zufall.Next(oben.Length)]); else punkte.Add(drin[zufall.Next(drin.Length / 2, drin.Length * 4 / 5)]); if (p.AusStrich(punkte, eigen, wer) is { Anzahl: > 3 } l && g.Z[l.Ziel] > g.Z[l.Start] + 40) linien.Add((wie, l));
                }
                // Gekürzt: dieselbe Route hört früher auf
                foreach (double t in new[] { .6, .85 }) if (p.AusStrich(wand.Felder.Take((int)(wand.Felder.Length * t)).ToArray(), eigen, wer) is { Anzahl: > 3 } l) linien.Add(("gekuerzt", l));
                foreach (var (wie, l) in linien)
                {
                    zahl++; var (auf, ab) = ((Weg, Weg))Karriere.Fix11.Innen.Rufe(k, "Wege", l, true)!; var ende = Wandende.Von(g, l.Ziel, p.Regeln); int an = ab.Stellen[^1].FeldBis; bool tal = Abstiegssuche.Talorte(g).Contains(an); double hin = Abstiegsprobe.Hinauf(g, ab), eh = Abstiegsprobe.Hinauf(g, auf.Hinunter()), h = Abstiegsprobe.Stunden(ab, true), eig = Abstiegsprobe.Stunden(auf.Hinunter(), true);
                    aus.WriteLine($"{(hin > eh + 100 || h > eig * 1.25 || !tal && an != l.Start ? "SIEH" : "GUT")}|{karte}|{wie}|{ende}|auf {Abstiegsprobe.Stunden(auf):0.0}|ab {h:0.0}|eigen {eig:0.0}|hinauf {hin:0}|eigen {eh:0}|{(an == l.Start ? "Start" : tal ? "Tal" : "FALSCH")}|{(k.GipfelVon(auf) is >= 0 and var q ? g.Orte[q].Name : "kein Gipfel")}|{(auf.Dazu.Length > 0 ? "Stueck " + auf.Dazu.Length : "")}");
                }
            }
            catch (Exception e) { aus.WriteLine($"FEHLER|{karte}|{e.GetType().Name} {e.Message} {e.StackTrace?.Split('\n').FirstOrDefault()}"); }
            aus.Flush(); GC.Collect();
        }
        aus.WriteLine($"{zahl} Linien an {gut} Bergen");
    }
}
