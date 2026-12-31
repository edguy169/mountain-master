using MountainMaster.Kern.Karriere;
namespace Redwm;

public static partial class Befehle
{
    /// <summary>Gleich vom Berg zum nächsten: Gutschrift für die gesparte Fahrt, dann fällt die neue Fahrt aus.</summary>
    public static void Weiterfund(int saat)
    {
        var w = Welt.Neu(saat, 400);
        FragtSeiten.Fragt = false;
        var uhr = System.Diagnostics.Stopwatch.StartNew(); var bekannt = new HashSet<int>(); int gezeigt = 0;
        while (uhr.Elapsed.TotalSeconds < 300 && gezeigt < 4)
        {
            var vorher = w.K.Bestand.Lebende.ToDictionary(p => p.Nummer, p => w.K.Geld.Konto(p.Nummer));
            w.K.Weiter(1);
            foreach (var f in w.K.Fahrten.Alle.ToArray())
            {
                if (!bekannt.Add(f.Nr) || f.Stand != Fahrtstand.Geplant) continue;
                var von = w.K.Fahrten.Alle.FirstOrDefault(a => a.Nr != f.Nr && a.Stand is not (Fahrtstand.Geplant or Fahrtstand.Geplatzt or Fahrtstand.Vorbei) && a.Leiter == f.Leiter && a.Rueckkehr == f.Abreise && a.Ziel != f.Ziel);
                if (von is null || gezeigt >= 4) continue;
                int l = f.Leiter; int jetzt = w.K.Geld.Konto(l); int plus = jetzt - vorher.GetValueOrDefault(l);
                int hin = w.K.Zeit.Reise(l, f.Ziel, f.Abreise).Kosten;
                w.K.Fahrten.SageAb(f, Platzgrund.Abgesagt);
                var wr = w.K.Zeit.Weiterreise(von.Ziel, f.Ziel, w.K.Heute); int gespart = (w.K.Zeit.Reise(l, von.Ziel, von.Abreise).Kosten + hin) / 2 - (wr.Count > 0 ? wr.Min(a => a.Preis) : 0);
                Console.WriteLine($"  Gutschrift nach Formel {gespart}");
                Console.WriteLine($"Saat {saat} am {w.K.Heute}: Mensch {l} zieht von {von.Ziel} weiter nach {f.Ziel} (Fahrt {f.Nr}). Kontoänderung an dem Tag {plus}; Hin und zurück zum neuen Ziel {hin}. Nach der Absage Konto {jetzt} -> {w.K.Geld.Konto(l)}");
                gezeigt++;
            }
        }
        Console.WriteLine($"Saat {saat} bis {w.K.Heute}: {gezeigt} Fälle");
    }
}
