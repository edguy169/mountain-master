using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Geld;
namespace Redwm;

public static partial class Befehle
{
    /// <summary>Kredit eines anderen Menschen: Restschuld vor und nach dem Spielerwechsel.</summary>
    public static void Kreditfund(int saat)
    {
        var w = Welt.Neu(saat, 200);
        FragtSeiten.Fragt = false;
        w.K.Weiter(365 * 3);
        int ich = w.Ich, gezeigt = 0;
        foreach (var p in w.K.Bestand.Lebende.ToArray())
        {
            int n = p.Nummer;
            if (n == ich || w.K.Bestand.Alter(n) is < 22 or > 35) continue;
            int betrag = 0;
            for (int b = 20000; b >= 500; b -= 500) if (w.K.Geld.NimmKredit(n, b, 5)) { betrag = b; break; }
            if (betrag == 0) continue;
            var seit = w.K.Heute;
            w.K.Weiter(365 * 4);
            if (!w.K.Bestand.Lebt(n) || !w.K.SpielerLebt) continue;
            var vorher = w.K.Geld.Haushalt(n);
            if (vorher.Kreditrest == 0) continue;
            var nachher0 = vorher;
            if (!w.Weiterspielen(n)) continue;
            nachher0 = w.K.Geld.Haushalt(n);
            Console.WriteLine($"Saat {saat}: Mensch {n} nimmt am {seit} {betrag} M auf 5 Jahre. Am {w.K.Heute} als anderer: Restschuld {vorher.Kreditrest}, Raten {vorher.Raten}/Monat. Ab jetzt gespielt: Restschuld {nachher0.Kreditrest}, Raten {nachher0.Raten}.");
            var ab = w.K.Heute; int gezahlt = 0; var gesehen = new HashSet<(DateOnly, int)>();
            for (int m = 0; m < 75 && w.K.SpielerLebt; m++)
            {
                w.K.Weiter(30);
                foreach (var x in w.K.Geld.Buchungen(n)) if (x.Was == "Kreditrate" && gesehen.Add((x.Tag, x.Betrag))) gezahlt -= x.Betrag;
                if (m is 11 or 23 or 47 or 74) { var h = w.K.Geld.Haushalt(n); Console.WriteLine($"   Monat {m + 1} als Spieler: Restschuld {h.Kreditrest}, Raten {h.Raten}, bisher Raten gebucht {gezahlt}"); }
            }
            if (++gezeigt == 2) break;
            break;
        }
        if (gezeigt == 0) Console.WriteLine("Saat " + saat + ": kein passender Fall");
    }
}
