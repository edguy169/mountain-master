// Prüfer 4: Nimmt ein Freund auf eine kleine Tour auch die eigene Figur mit? Dieselbe Welt zweimal, dieselben Touren, einmal ist die Figur der Spieler, einmal eine andere.
using MountainMaster.Kern.Karriere;
public static class Mitbringen
{
    public static void Zeige(int leute, long saat)
    {
        var a = Lauf(leute, saat, true);
        var b = Lauf(leute, saat, false);
        Console.WriteLine($"Saat {saat}: als anderer geplant {b.Touren} Touren, Figur mitgenommen {b.Dabei}x | als Spieler geplant {a.Touren} Touren, Figur mitgenommen {a.Dabei}x, dazu gefragt {a.Fragen}x");
    }
    static (int Touren, int Dabei, int Fragen) Lauf(int leute, long saat, bool alsSpieler)
    {
        var (k, ich) = Gleich.Welt(Art.Spieler, leute, saat);
        Gleich.Bis(k, new DateOnly(1963, 5, 1), new Dictionary<string, int>());
        // Vorlage: eine kleine Tour, die die Welt selbst angelegt hat
        var muster = k.Fahrten.Alle.First(f => f.Art == Fahrtart.Tour && f.Leute.Count >= 2 && f.Route.Length > 0);
        int tage = muster.BergBis.DayNumber - muster.BergAb.DayNumber + 1;
        var ab = k.Heute.AddDays(40); var bis = ab.AddDays(tage + 10);
        var npc = Enumerable.Range(1, 400).Where(w => w != ich && k.Bestand.Lebt(w) && k.Leute.KannKlettern(w) && k.Fahrten.Frei(w, ab, bis)).ToList();
        int touren = 0, dabei = 0, fragen = 0;
        k.Spieler = 0;
        var mit = npc.Where(w => k.Beziehungen.Freunde(w).Count == 0).Take(60).ToList();
        var leiter = npc.Except(mit).ToList();
        k.Spieler = ich;
        for (int i = 0; i < mit.Count && i < leiter.Count; i++)
        {
            int w = mit[i], l = leiter[i];
            k.Beziehungen.LerntKennen(w, ich, Kennenlernort.Tour); k.Beziehungen.LerntKennen(l, ich, Kennenlernort.Tour);
            foreach (var (x, y) in new[] { (w, ich), (ich, w), (l, ich), (ich, l) }) k.Beziehungen.Aendere(x, y, 100, 100);
            // Stufe "enger Freund" direkt setzen, sonst bräuchte es Jahre gemeinsamer Touren
            var finde = k.Beziehungen.GetType().GetMethod("FindePaar", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!;
            var paar = finde.Invoke(k.Beziehungen, new object[] { w, ich })!;
            paar.GetType().GetField("Stufe")!.SetValue(paar, Freundschaft.EngerFreund);
            if (!k.Fahrten.Frei(ich, ab, bis)) continue;
            if (!alsSpieler) k.Spieler = 0;
            int vorher = k.Fragen.Offen.Count;
            var f = k.Fahrten.Plane(new Fahrtplan("pruefung", Fahrtart.Tour, muster.Ziel, muster.Route, l, new[] { l, w }, ab, tage)).Fahrt;
            if (f is not null)
            {
                touren++;
                if (!alsSpieler && touren <= 8) { var km = k.Planung.KaemeMit(ich, w, f.Ziel, f.Abreise, f.Rueckkehr); Console.WriteLine($"  Lage {touren}: Leute {f.Leute.Count}, Freunde von w {k.Beziehungen.Freunde(w).Count} (enge {k.Beziehungen.Freunde(w, Freundschaft.EngerFreund).Count}), Figur kann klettern {k.Leute.KannKlettern(ich)}, kaeme mit {km.Ja} {km.Grund}, frei {k.Fahrten.Frei(ich, f.Abreise, f.Rueckkehr)}"); }
                if (f.Leute.Contains(ich)) dabei++;
                if (k.Fragen.Offen.Count > vorher) fragen++;
                // Figur und Beteiligte wieder freigeben, damit die nächste Lage gleich ist
                foreach (int x in f.Leute.ToArray()) if (f.Stand == Fahrtstand.Geplant) k.Fahrten.Heraus(f, x, Ausfallgrund.Abgesagt);
            }
            k.Spieler = ich;
        }
        Console.WriteLine($"  freie andere {npc.Count}, davon ohne Freunde {mit.Count}");
        return (touren, dabei, fragen);
    }
}
