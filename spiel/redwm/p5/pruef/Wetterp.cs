using MountainMaster.Kern;
using MountainMaster.Kern.Welt;
namespace Pruef;

// Wetter der Zonen an bekannten Bergen: Monatsmittel am Gipfel, nasse Tage, guter Tag, Wind.
public static class Wetterp
{
    public static void Lauf()
    {
        var k = Bau.Neu(1, 200, "profi", false);
        var w = Wetter.Aus(k.Kern.Daten, 7);
        int jahre = 10; int ohne = 0; var zonen = new SortedDictionary<string, int>();
        foreach (var b in k.Regeln.Berge.Alle) { var z = w.ZoneAmBerg(b.Id); if (z is null) ohne++; else zonen[z] = zonen.GetValueOrDefault(z) + 1; }
        Console.WriteLine($"Berge {k.Regeln.Berge.Alle.Count()} ohne Zone {ohne} Zonen benutzt {zonen.Count}");
        var weit = new List<(double, string)>(); var namen = new List<string>();
        foreach (var b in k.Regeln.Berge.Alle) { var z = w.ZoneAmBerg(b.Id) ?? k.Regeln.Berge.Alle.Where(x => x.Gebiet == b.Gebiet && w.ZoneAmBerg(x.Id) != null).OrderBy(x => Math.Pow(x.Breite - b.Breite, 2) + Math.Pow((x.Laenge - b.Laenge) * Math.Cos(b.Breite / 57.3), 2)).Select(x => w.ZoneAmBerg(x.Id)).FirstOrDefault(); if (z is null) { namen.Add(b.Name); continue; } double d = Math.Abs(w.Zone(z).Breite - b.Breite); if (d > 7) weit.Add((d, $"{b.Name} ({b.Breite:0.0}) Zone {z} ({w.Zone(z).Breite:0.0}) eigen {w.ZoneAmBerg(b.Id) != null}")); }
        Console.WriteLine($"Zone mehr als 7 Breitengrade weg: {weit.Count}; ohne Zone im Gebiet: {namen.Count} {string.Join(", ", namen.Take(8))}");
        foreach (var x in weit.OrderByDescending(x => x.Item1).Take(25)) Console.WriteLine("  " + x.Item2);
        foreach (var n in new[] { "Kili", "Kibo", "Carstensz", "Kenya", "Vinson", "Toubkal" }) foreach (var b in k.Regeln.Berge.Alle.Where(x => x.Name.Contains(n)).Take(2)) Console.WriteLine($"{n}: {b.Name} {b.Hoehe} {b.Id} {w.ZoneAmBerg(b.Id)}");
        foreach (var name in new[] { "Mount Everest", "K2", "Mont Blanc", "Eiger", "El Capitan", "Fitz Roy", "Aconcagua", "Denali", "Kilimandscharo", "Stetind", "Ojos del Salado", "Elbrus", "Mount Vinson", "Mount Cook", "Jbel Toubkal", "Triglav", "Ben Nevis", "Kibo", "Puncak Jaya", "Batian", "Vinson", "Toubkal" })
        {
            var b = k.Regeln.Berge.Alle.FirstOrDefault(x => x.Name == name) ?? k.Regeln.Berge.Alle.FirstOrDefault(x => x.Name.Contains(name)); if (b is null) { Console.WriteLine(name + ": nicht gefunden"); continue; }
            var z = w.ZoneAmBerg(b.Id); if (z is null) { Console.WriteLine(name + ": ohne Zone"); continue; }
            var s = $"{b.Name,-22} {b.Hoehe,5} {z,-28}";
            foreach (int m in new[] { 1, 4, 7, 10 })
            {
                int n = 0, gut = 0, nass = 0; double grad = 0, wind = 0;
                for (int y = 0; y < jahre; y++) for (int d = 1; d <= 28; d++) { var t = w.Tag(z, b.Hoehe, new DateOnly(1963 + y, m, d)); n++; if (Wetter.GuterTag(t)) gut++; if (t.Any(x => x.RegenMm + x.SchneeCm > 0)) nass++; grad += t[1].Grad; wind += t[1].WindKmh; }
                s += $" | M{m} {grad / n,4:0}C w{wind / n,3:0} gut{100 * gut / n,3}% nass{100 * nass / n,3}%";
            }
            Console.WriteLine(s);
        }
    }
}
