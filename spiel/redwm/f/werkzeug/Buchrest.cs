using System.Collections;
using MountainMaster.Kern.Karriere;
namespace Redwm;

public static partial class Befehle
{
    public static void Buchrest(int saat)
    {
        var w = Welt.Neu(saat, 250); FragtSeiten.Fragt = false; var k = w.K; var geld = Thema(k, "Geld");
        var medium = Art("Medium"); int faelle = 0;
        for (int runde = 0; runde < 80 && faelle < 4; runde++)
        {
            k.Weiter(45);
            foreach (var f in k.Fahrten.Alle.Where(f => f.Stand == Fahrtstand.Geplant && f.Art != Fahrtart.Klettergarten).ToArray())
            {
                if (faelle >= 4 || !k.Bestand.Lebt(f.Leiter)) continue;
                object? a = Enum.GetValues(medium).Cast<object>().Select(m => Ruf(geld, "Bietet", f.Leiter, f.Nr, m)).FirstOrDefault(x => x is not null && Feld(x, "Art")!.ToString() == "NurFuerDieTour");
                if (a is null) continue;
                int vorschuss = (int)Feld(a, "Vorschuss")!; int nr = 0; var was = Feld(a, "Was");
                Setze(StandVon(k, f.Leiter), "Stand", 100000); int v0 = k.Geld.Konto(f.Leiter);
                k.Verteiler.Schritt(() => nr = (int)Ruf(geld, "VerkaufeVorab", f.Leiter, f.Nr, was!)!);
                if (nr == 0) continue;
                faelle++;
                var kassen = (IDictionary)Feld(geld, "_kassen")!; var kasse = kassen[f.Nr]!;
                var z = ((IEnumerable)Feld(kasse, "Topf")!).Cast<object>().First(x => (string)Feld(x, "Geber")! == "m" + nr);
                int rest = (int)Feld(z, "Rest")!;
                k.Verteiler.Schritt(() => Ruf(geld, "TopfZurueck", f, kasse, null!));     // die Tour ist vorbei, nichts ausgegeben
                int v1 = k.Geld.Konto(f.Leiter);
                var medien = (IDictionary)Feld(geld, "_medien")!;
                if (!medien.Contains(nr)) { Console.WriteLine($"Fahrt {f.Nr}: Vertrag schon weg"); continue; }
                k.Verteiler.Schritt(() => Ruf(geld, "NichtGeliefert", medien[nr]!));
                Console.WriteLine($"Fahrt {f.Nr} Leiter {f.Leiter}: Vorschuss {vorschuss}, unverbraucht zurück an den Verlag {rest}, bei ihm davon {v1 - v0}; nicht geliefert, er zahlt {v1 - k.Geld.Konto(f.Leiter)}");
            }
        }
        Console.WriteLine($"Fälle {faelle}");
    }
}
