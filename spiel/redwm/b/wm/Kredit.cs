using System;
using System.Collections.Generic;
using System.Linq;
using MountainMaster.Kern.Karriere;

// Dieselbe Figur, dieselbe Saat: was leiht die Bank dem Spieler und was dem anderen Kletterer? Und gibt es mit Schulden noch einen Kredit?
static class Kreditprobe
{
    public static void Zeige(int leute, int saat)
    {
        foreach (var art in new[] { Art.Spieler, Art.Anderer })
        {
            var (k, x) = Gleich.Welt(art, leute, saat);
            var f = new Dictionary<string, int>();
            string Rahmen() => string.Join(" ", k.Geld.Kreditrahmen(x).Select(a => $"{a.Jahre}J:{a.Hoechstens}"));
            foreach (var t in new[] { new DateOnly(1963, 2, 1), new DateOnly(1963, 7, 1), new DateOnly(1964, 2, 1) })
            {
                Gleich.Bis(k, t, f);
                Console.WriteLine($"{art} {t:yyyy-MM}: Konto {k.Geld.Konto(x)}, Beruf {k.Geld.Beruf(x)}, Kreditrahmen {Rahmen()}");
            }
            var a5 = k.Geld.Kreditrahmen(x).FirstOrDefault(a => a.Jahre == 5);
            bool genommen = a5 is not null && a5.Hoechstens >= 100 && k.Geld.NimmKredit(x, 100, 5);
            k.Geld.BezahleRettung(new[] { x }, "OBJ_ALASKA_YUKON_ALASKA_RANGE_DENALI", 60000);
            Console.WriteLine($"{art}: Kredit 100 genommen {genommen}; nach einer teuren Rechnung Konto {k.Geld.Konto(x)}, Kreditrahmen [{Rahmen()}]");
        }
    }
}
