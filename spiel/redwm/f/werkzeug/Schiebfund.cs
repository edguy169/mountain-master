using System.Collections;
using MountainMaster.Kern.Karriere;
namespace Redwm;

public static partial class Befehle
{
    /// <summary>Fahrt ums Jahr verschieben (der richtige Weg über die Planung): wandert der Urlaub mit?</summary>
    public static void Schiebfund(int saat)
    {
        var w = Welt.Neu(saat, 300);
        FragtSeiten.Fragt = false;
        w.K.Weiter(365 * 4);
        int gezeigt = 0; var gesehen = new HashSet<int>();
        for (int runde = 0; runde < 300 && gezeigt < 4; runde++)
        {
            foreach (var f in w.K.Fahrten.Alle.Where(f => f.Stand == Fahrtstand.Geplant).ToArray())
            {
                if (gezeigt >= 4 || gesehen.Contains(f.Nr) || !w.K.Planung.GehtEinJahrSpaeter(f.Nr)) continue;
                var mit = f.Leute.Select(n => (n, g: StandVon(w.K, n))).Select(p => (p.n, p.g, x: ((IList)Feld(p.g, "Frei")).Cast<object>().FirstOrDefault(x => (int)Feld(x, "Fahrt") == f.Nr)))
                    .Where(p => p.x is not null && ((IEnumerable)Feld(p.x, "Urlaub")).Cast<(int Jahr, int Tage)>().Any()).ToArray();
                if (mit.Length == 0) continue;
                gesehen.Add(f.Nr);
                var p0 = mit[0]; int jahr = f.Abreise.Year; var alt = f.Abreise;
                int vorher = w.K.Geld.Urlaubsrest(p0.n, jahr);
                string urlaubVorher = string.Join(",", ((IEnumerable)Feld(p0.x, "Urlaub")).Cast<(int Jahr, int Tage)>().Select(u => $"{u.Jahr}:{u.Tage}"));
                var zahltag = w.K.Geld.Zahltag(f); bool schonBezahlt = w.K.Geld.IstBezahlt(f.Nr);
                if (!w.K.Planung.VerschiebeUmEinJahr(f.Nr)) continue;
                Console.WriteLine($"  Zahltag vorher {zahltag}, nach dem Verschieben {w.K.Geld.Zahltag(f)}, schon bezahlt {schonBezahlt}");
                var x = ((IList)Feld(StandVon(w.K, p0.n), "Frei")).Cast<object>().FirstOrDefault(y => (int)Feld(y, "Fahrt") == f.Nr);
                Console.WriteLine($"Saat {saat} am {w.K.Heute}: Fahrt {f.Nr} {f.Art} von {alt} auf {f.Abreise} verschoben. Mensch {p0.n}{(p0.n == w.Ich ? " (Spieler)" : "")}: Urlaubsrest {jahr} vorher {vorher}, nachher {w.K.Geld.Urlaubsrest(p0.n, jahr)} (gebucht {urlaubVorher}); Freizeit zur Fahrt steht noch ab {(x is null ? "keine" : Feld(x, "Von").ToString())}");
                // Danach: bis nach dem alten Termin laufen
                if (!w.K.Geld.IstBezahlt(f.Nr))
                {
                    var leute = f.Leute.ToArray(); var davor = leute.ToDictionary(n => n, n => w.K.Geld.Konto(n)); var t0 = w.K.Heute;
                    while (!w.K.Geld.IstBezahlt(f.Nr) && f.Stand == Fahrtstand.Geplant && w.K.Heute < alt) w.K.Weiter(1);
                    Console.WriteLine($"    offen beim Verschieben am {t0}; kassiert am {w.K.Heute}: {w.K.Geld.IstBezahlt(f.Nr)}, Abreise erst {f.Abreise}; vorher {leute.Length} Leute, jetzt {f.Leute.Count}; Konten {string.Join(" ", leute.Select(n => $"{n}:{davor[n]}>{w.K.Geld.Konto(n)}{(f.Leute.Contains(n) ? "" : " (raus)")}"))}");
                }
                var ziel = alt.AddDays(40);
                while (w.K.Heute < ziel && w.K.Heute.Year == jahr && f.Stand == Fahrtstand.Geplant) w.K.Weiter(5);
                x = ((IList)Feld(StandVon(w.K, p0.n), "Frei")).Cast<object>().FirstOrDefault(y => (int)Feld(y, "Fahrt") == f.Nr);
                Console.WriteLine($"    am {w.K.Heute} (Fahrt {f.Stand}, dabei {f.Leute.Contains(p0.n)}, bezahlt {w.K.Geld.IstBezahlt(f.Nr)}, Abreise {f.Abreise}, Leute {f.Leute.Count}): Urlaubsrest {jahr} {w.K.Geld.Urlaubsrest(p0.n, jahr)}, Freizeit ab {(x is null ? "keine" : Feld(x, "Von").ToString())}, frei genommen nur dafür");
                gezeigt++;
            }
            w.K.Weiter(15);
        }
        if (gezeigt == 0) Console.WriteLine("Saat " + saat + ": kein Fall");
    }
}
