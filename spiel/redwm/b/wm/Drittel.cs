// Reihenfolge: Anfangsleute nach Nummer in drei Dritteln, mit Alter und Können zum Start und Touren bis zum Endjahr.
using MountainMaster.Kern.Karriere;
using MountainMaster.Tests.Karriere;
public static class Drittel
{
    public static void Lauf(int leute, long saat, int bisJahr)
    {
        var k = Weltprobe.Neu(leute, saat, mitSpieler: true);
        int ab = int.Parse(Environment.GetEnvironmentVariable("AB_NUMMER") ?? "0");
        var anfang = k.Bestand.Alle.Where(p => p.Art == Personenart.Kletterer && p.Nummer != k.Spieler && p.Nummer > ab).OrderBy(p => p.Nummer).ToList();
        var start = anfang.ToDictionary(p => p.Nummer, p => (Alter: k.Bestand.Alter(p.Nummer), Koennen: p.Kletterer!.Koennen.Sum(x => x)));
        Console.WriteLine($"Spielernummer {k.Spieler}, kleinste {anfang[0].Nummer}, größte {anfang[^1].Nummer}");
        Weltprobe.Laufe(k, new DateOnly(bisJahr, 1, 1));
        var junge = anfang.Where(p => start[p.Nummer].Alter is >= 18 and <= 35).ToList();
        foreach (var band in junge.GroupBy(p => start[p.Nummer].Koennen / 10).Where(x => x.Count() >= 6).OrderBy(x => x.Key))
        {
            var l = band.OrderBy(p => p.Nummer).ToList(); var a = l.Take(l.Count / 2).ToList(); var b = l.Skip(l.Count - l.Count / 2).ToList();
            Console.WriteLine($"BAND Saat {saat} Können {band.Key * 10}+: je {a.Count}, Touren frühe Nummern {a.Average(p => k.Ruhm.TourenVon(p.Nummer).Count):0.0} (Können {a.Average(p => (double)start[p.Nummer].Koennen):0.0}), späte {b.Average(p => k.Ruhm.TourenVon(p.Nummer).Count):0.0} (Können {b.Average(p => (double)start[p.Nummer].Koennen):0.0})");
        }
        // Nur Gleiche vergleichen: gleiches Land, gleiche Könnensstufe, 18 bis 35
        double sa = 0, sb = 0; int n = 0, felder = 0, frueher = 0, spaeter = 0;
        foreach (var f in junge.GroupBy(p => (p.Kletterer!.Land, start[p.Nummer].Koennen / 10)).Where(x => x.Count() >= 4))
        {
            var l = f.OrderBy(p => p.Nummer).ToList(); var a = l.Take(l.Count / 2).ToList(); var b = l.Skip(l.Count - l.Count / 2).ToList();
            double ma = a.Average(p => k.Ruhm.TourenVon(p.Nummer).Count), mb = b.Average(p => k.Ruhm.TourenVon(p.Nummer).Count);
            sa += ma * a.Count; sb += mb * a.Count; n += a.Count; felder++; if (ma > mb) frueher++; else if (mb > ma) spaeter++;
        }
        Console.WriteLine($"GLEICH Saat {saat}: {felder} Gruppen, je {n} Leute, Touren frühe {sa / n:0.0}, späte {sb / n:0.0}; Gruppen mit mehr für frühe {frueher}, für späte {spaeter}");
        for (int d = 0; d < 3; d++)
        {
            var g = anfang.Skip(d * anfang.Count / 3).Take(anfang.Count / 3).ToList();
            var jung = g.Where(p => start[p.Nummer].Alter is >= 18 and <= 35).ToList();
            Console.WriteLine($"Saat {saat} Drittel {d + 1}: {g.Count} Leute, Alter {g.Average(p => start[p.Nummer].Alter):0.0}, Können {g.Average(p => (double)start[p.Nummer].Koennen):0}, Touren {g.Average(p => k.Ruhm.TourenVon(p.Nummer).Count):0.0}; nur 18 bis 35: {jung.Count} Leute, Können {jung.Average(p => (double)start[p.Nummer].Koennen):0}, Touren {jung.Average(p => k.Ruhm.TourenVon(p.Nummer).Count):0.0}");
        }
    }
}
