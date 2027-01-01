using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
namespace Pruef;

// Fahrt verschoben: bleibt der alte Urlaub stehen? Kontrolle: absagen gibt ihn zurueck.
public static class Urlaub
{
    public static void Lauf()
    {
        int faelle = 0, altBleibt = 0, absageBleibt = 0, restFehlt = 0;
        for (long saat = 1; saat <= Start.Zahl("--zahl", 30); saat++)
        {
            foreach (var verschieben in new[] { true, false })
            {
                var k = Bau.Neu(saat, 100, "jung"); int ich = k.Spieler;
                var ziel = k.Regeln.Berge.Alle.First(b => b.Name.Contains("Mont Blanc")).Id;
                var ab = new DateOnly(1963, 6, 3);
                int rest0 = k.Geld.Urlaubsrest(ich, 1963);
                bool[] vorher = Enumerable.Range(0, 20).Select(i => k.Geld.Arbeitet(ich, ab.AddDays(i))).ToArray();
                if (vorher.All(x => !x)) break;
                var pl = k.Fahrten.Plane(new Fahrtplan("planung", Fahrtart.Tour, ziel, "", ich, new[] { ich }, ab, 12));
                if (pl.Fahrt is null) break; var f = pl.Fahrt; k.Weiter(1);
                if (k.Fahrten.Finde(f.Nr) is not { Stand: Fahrtstand.Geplant }) break;
                int rest1 = k.Geld.Urlaubsrest(ich, 1963);
                if (verschieben) k.Fahrten.Verschiebe(f, new DateOnly(1964, 6, 2)); else k.Fahrten.SageAb(f, Platzgrund.Abgesagt);
                k.Weiter(1);
                bool[] nachher = Enumerable.Range(0, 20).Select(i => k.Geld.Arbeitet(ich, ab.AddDays(i))).ToArray();
                bool gleich = vorher.SequenceEqual(nachher); int rest2 = k.Geld.Urlaubsrest(ich, 1963);
                if (verschieben) { faelle++; if (!gleich) altBleibt++; if (rest2 != rest0) restFehlt++; if (saat <= 2) Console.WriteLine($"  saat {saat} Urlaubsrest vorher {rest0} geplant {rest1} verschoben {rest2}; Arbeitstage im alten Zeitraum {vorher.Count(x => x)} -> {nachher.Count(x => x)}"); }
                else if (!gleich || rest2 != rest0) absageBleibt++;
            }
        }
        Console.WriteLine($"faelle {faelle} alte Tage bleiben frei {altBleibt} Urlaubsrest bleibt gekuerzt {restFehlt} Kontrolle Absage mit Resten {absageBleibt}");
    }
}
