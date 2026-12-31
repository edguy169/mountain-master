using System.Collections;
using MountainMaster.Kern.Karriere;
namespace Redwm;

public static partial class Befehle
{
    /// <summary>Vertragsgeld in der Fahrtkasse: nach dem Bezahlen absagen, mit und ohne vorheriges Verschieben ums Jahr.</summary>
    public static void Topffund(int saat, bool schieben)
    {
        var w = Welt.Neu(saat, 300);
        FragtSeiten.Fragt = false;
        w.K.Weiter(365 * 5);
        int gezeigt = 0;
        for (int runde = 0; runde < 200 && gezeigt < 3; runde++)
        {
            var geld = Thema(w.K, "Geld");
            var vertraege = ((IDictionary)Feld(geld, "_vertraege")).Values.Cast<object>().ToArray();
            foreach (var f in w.K.Fahrten.Alle.Where(f => f.Stand == Fahrtstand.Geplant && f.Art != Fahrtart.Klettergarten && f.Abreise.Year == w.K.Heute.Year && f.Abreise > w.K.Heute.AddDays(5)).ToArray())
            {
                if (gezeigt >= 3 || f.Stand != Fahrtstand.Geplant) continue;
                var meine = vertraege.Where(v => f.Leute.Contains((int)Feld(v, "Wer")) && (int)Feld(v, "Rest") > 0 && !(bool)Feld(v, "Angebot")).ToArray();
                if (meine.Length == 0) continue;
                var kasse = Ruf(geld, "Kasse", f.Nr); if (kasse is null || (bool)Feld(kasse, "Bezahlt")) continue;
                var vorher = meine.Select(v => (int)Feld(v, "Rest")).ToArray();
                Ruf(geld, "FuelleVertraege", f, kasse);
                var imTopf = meine.Select((v, i) => vorher[i] - (int)Feld(v, "Rest")).ToArray();
                if (imTopf.All(x => x == 0)) continue;
                var ab = f.Abreise; string schob = "";
                if (schieben) { w.K.Fahrten.Verschiebe(f, f.Abreise.AddYears(1)); schob = $", verschoben auf {f.Abreise}"; if (f.Stand != Fahrtstand.Geplant) continue; }
                w.K.Fahrten.SageAb(f, Platzgrund.Abgesagt);
                for (int i = 0; i < meine.Length; i++) if (imTopf[i] != 0)
                    Console.WriteLine($"Saat {saat} am {w.K.Heute}: Fahrt {f.Nr} (Abreise {ab}{schob}) abgesagt. Vertrag {Feld(meine[i], "Nr")} von Mensch {Feld(meine[i], "Wer")}: Rest vorher {vorher[i]}, in der Kasse {imTopf[i]}, nach der Absage Rest {Feld(meine[i], "Rest")}, Vorgriff {Feld(meine[i], "Vorgriff")}");
                gezeigt++;
            }
            w.K.Weiter(20);
        }
        if (gezeigt == 0) Console.WriteLine("Saat " + saat + ": kein passender Fall");
    }
}
