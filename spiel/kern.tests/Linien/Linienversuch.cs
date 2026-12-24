using System.Diagnostics;
using MountainMaster.Kern;
using MountainMaster.Kern.Linien;
using MountainMaster.Kern.Welt;
using MountainMaster.Tests.Bewegung;

namespace MountainMaster.Tests.Linien;

/// <summary>Zum Ansehen: was der Planer an einem Berg macht. Aufruf mit linien und dem Namen der Gegend.</summary>
public static class Linienversuch
{
    public static void Zeige(string gegend, TextWriter aus)
    {
        var kern = new Spielkern(Ort.Wurzel(), 1); kern.Starte(gegend); var welt = kern.BaueWelt(1966, 1); var g = welt.Gelaende;
        var p = kern.Linienplaner;
        var uhr = Stopwatch.StartNew();
        int spitze = g.Orte.First(o => o.Art == "gipfel" && o.Name == (gegend == Ort.Eiger ? "Eiger" : "El Capitan")).Feld;
        foreach (var r in g.Routen.Where(r => r.Felder.Length > 1 && r.Ziel.EndsWith(gegend == Ort.Eiger ? "_EIGER" : "EL_CAPITAN"))) { var d = Direttissima.Miss(g, r.Felder, spitze, p.Regeln); if (d.Wand >= 0 && d.WandhoeheM >= 300) aus.WriteLine($"  Gerade? {r.Name,-46} {r.Jahr} Wand {d.WandhoeheM:0} m, weicht {d.AbweichungM:0} m ab, {(d.Gerade ? "Direttissima" : "nein")}"); }
        void Zeit(string was) { aus.WriteLine($"  [{was} {uhr.Elapsed.TotalMilliseconds:0} ms]"); uhr.Restart(); }
        var wer = new Plankopf(new Blick(7, 7, 6, 6), 7, true);
        var karte = new EigeneKarte(g.Berg, "versuch", welt.Szene);
        var ziel = gegend == Ort.Eiger ? "Eiger" : "El Capitan";
        int gipfel = g.Orte.First(o => o.Art == "gipfel" && o.Name == ziel).Feld;
        int start = gegend == Ort.Eiger ? g.Orte.First(o => o.Name.StartsWith("Kleine Scheidegg")).Feld : g.Orte.First(o => o.Name.StartsWith("Camp 4")).Feld;
        if (start < 0) start = g.FelderInDerNaehe(g.Orte.First(o => o.Name.StartsWith("Kleine Scheidegg")).X, g.Orte.First(o => o.Name.StartsWith("Kleine Scheidegg")).Y, 200)[0];
        uhr.Restart(); p.Bild.Lies(karte, wer); Zeit("lesen"); p.Bild.Lies(karte, wer); Zeit("lesen 2");
        void Alle(string wie)
        {
            aus.WriteLine(wie);
            foreach (var v in p.Vorschlaege(karte, wer, new[] { start }, new[] { gipfel }))
            {
                aus.WriteLine($"  {v.Linie.Anzahl} Felder, {(v.Route?.Name ?? (v.Neu ? "NEU" : "Weg"))}, {v.Meinung.Stunden:0.0} h, schwerste {v.Meinung.Schwerste:0.0} {v.Meinung.Zutrauen}, Gefahr {v.Meinung.Gefahr:0}, grau {v.Meinung.Unbekannt:P0}, {string.Join(" ", v.Meinung.Saetze)}");
            }
            Zeit("Vorschlaege");
        }
        Alle("Nur was alle wissen");
        int n = welt.Lernen.Fernglas(karte, wer.Blick, start, 1, true); Zeit($"Fernglas {n}");
        Alle("Nach einem Blick mit dem Fernglas");
        int netz = g.Routen.First(r => r.Felder.Length > 20 && (r.Name.Contains("Heckmair") || r.Name.Contains("Nose"))).Felder.Where(f => g.Wand[f] > 0).GroupBy(f => g.Wand[f] - 1).OrderByDescending(x => x.Count()).First().Key;
        uhr.Restart();
        foreach (var v in p.DurchDieWand(karte, wer, netz, start, gipfel))
        {
            aus.WriteLine($"  Wand {g.Wandnetze[netz].Kurz}: {v.Linie.Anzahl} Felder, {(v.Route?.Name ?? (v.Neu ? "NEU" : "Weg"))}, {v.Meinung.Stunden:0.0} h, schwerste {v.Meinung.Schwerste:0.0} {v.Meinung.Zutrauen}, Gefahr {v.Meinung.Gefahr:0}, grau {v.Meinung.Unbekannt:P0}, {string.Join(" ", v.Meinung.Saetze)}");
        }
        Zeit("durch die Wand");
        var unbekannt = Kern.Linien.Linie.Aus(g.Routen.First(r => r.Felder.Length > 20 && !welt.Jahr.Kennt(r.Nr) && r.Felder.Count(karte.Grau) > 5)); uhr.Restart();
        foreach (var a in p.WoErkunden(unbekannt, karte, wer, start)) aus.WriteLine($"  Erkunden für {unbekannt.Route!.Name}: Feld {a.Feld} auf {g.Z[a.Feld]:0} m sieht {a.Sieht} von {a.Unbekannt}, {a.Stunden:0.0} h, {a.Tage} Tage");
        Zeit("erkunden");
        foreach (var r in g.Routen.Where(r => r.Felder.Length > 2 && welt.Jahr.Kennt(r.Nr) && (r.Name.Contains("Heckmair") || r.Name.Contains("Nose") || r.Name.Contains("Salath"))))
        {
            var l = Kern.Linien.Linie.Aus(r); uhr.Restart(); var m = p.Beurteile(l, karte, wer); Zeit("Meinung");
            aus.WriteLine($"{r.Name}: {m.Stunden:0} h, {m.Schwerste:0.0} {m.Zutrauen} {string.Join(" ", m.Saetze)}");
            var st = p.Markiere(l, karte, wer); Zeit("Markieren");
            foreach (var s in st)
            {
                uhr.Restart(); var u = p.Umwege(l, s, karte, wer);
                aus.WriteLine($"  {s.Art} {s.Von}-{s.Bis} Wert {s.Wert:0.0} auf {g.Z[s.Feld]:0} m, Umwege {u.Count}: {string.Join(" | ", u.Select(x => $"{x.Von}-{x.Bis} durch {x.Felder.Count} Felder, {x.MehrStunden:+0.0;-0.0} h, schwer {x.Schwerste:0.0}, Gefahr {x.Gefahr:0.0}, {string.Join(" ", x.Saetze)}"))}"); Zeit("Umwege");
            }
            // Strich: jedes achte Feld der Route
            uhr.Restart(); var strich = r.Felder.Where((_, i) => i % 6 == 0).Append(r.Felder[^1]).ToArray(); var z = p.AusStrich(strich, karte, wer)!; Zeit("Strich");
            var gemeinsam = z.Felder.Count(f => r.Felder.Contains(f)); aus.WriteLine($"  Strich aus {strich.Length} Feldern: {z.Anzahl} Felder, davon {gemeinsam} auf der Route ({r.Felder.Length}), Stücke {z.Stuecke(karte).Count}");
        }
    }
}
