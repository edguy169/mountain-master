using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Seiten;

namespace Red5;

/// <summary>Die Expedition selbst abbrechen, geklickt (Planung, absagen, ja): Was steht im Bericht?</summary>
public static class Abbrechen
{
    private sealed class Fertig : Exception { }
    public static void Lauf(int ab, int zahl)
    {
        int proben = 0; var ausgaenge = new SortedDictionary<string, int>();
        for (int saat = ab; saat < ab + zahl; saat++)
        {
            using var t = new Zwilling(saat, false); bool drin = false;
            t.Aufbau = () =>
            {
                t.Klick("gegend"); t.Klick("nehmen", ("gegend", "massiv_06_eiger_moench_jungfrau"), ("berg", ""));
                for (int i = 0; i < 7 && t.Zustand["Stil"]?.ToString() != "0"; i++) t.Klick("zeile_aendern", ("zeile", "stil"), ("richtung", 1));
                t.Klick("weiter"); t.Klick("team_wuerfeln");
            };
            t.Nach = z =>
            {
                var x = z.Kern.Expedition;
                if (!drin && z.Seite == Seitennamen.Expedition && x is { Stand: Expeditionsstand.Laeuft, TagNr: >= 2 })
                {
                    drin = true; z.Klick("seite", ("id", Seitennamen.Planung)); if (z.Werte["kann_absagen"]?.GetValue<bool>() != true) throw new Fertig();
                    z.Klick("absagen"); z.Klick("antwort", ("nr", 0));
                }
                if (drin && z.Seite == Seitennamen.Bericht) { proben++; var q = z.Werte["zeilen"]!.AsArray()[0]!; string a = q["wert"]!.ToString(); ausgaenge[a] = ausgaenge.GetValueOrDefault(a) + 1; throw new Fertig(); }
            };
            try { t.Spiele(); } catch (Fertig) { } catch (Exception ex) { Console.WriteLine($"Saat {saat}: {ex.GetType().Name} {ex.Message.Split('\n')[0]}"); }
        }
        Console.WriteLine($"{proben} mal geklickt abgebrochen. Ausgang im Bericht: {string.Join(", ", ausgaenge.Select(p => $"„{p.Key}“ {p.Value}"))}");
    }
}
