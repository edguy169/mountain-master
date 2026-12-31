using System.Reflection;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Seiten;

namespace Red5;

/// <summary>Jemand wird für tot gehalten und die Suche aufgegeben (erzwungen), dann Abbruch, Bericht, neue Tour: ist er wieder dabei?</summary>
public static class Vermisst
{
    private sealed class Fertig : Exception { }
    public static void Lauf(int ab, int zahl)
    {
        int proben = 0, wieder = 0;
        for (int saat = ab; saat < ab + zahl; saat++)
        {
            using var t = new Zwilling(saat, false); int weg = 0; string bericht = null, name = null, zeile = null;
            t.Aufbau = () =>
            {
                t.Klick("gegend"); t.Klick("nehmen", ("gegend", "massiv_06_eiger_moench_jungfrau"), ("berg", ""));
                for (int i = 0; i < 7 && t.Zustand["Stil"]?.ToString() != "0"; i++) t.Klick("zeile_aendern", ("zeile", "stil"), ("richtung", 1));
                t.Klick("weiter"); t.Klick("team_wuerfeln");
            };
            t.Nach = z =>
            {
                var k = z.Kern; var x = k.Expedition;
                if (weg == 0 && z.Seite == Seitennamen.Expedition && x is { Stand: Expeditionsstand.Laeuft } && x.TagNr >= 2 && x.Da.FirstOrDefault(l => !l.M.Spieler && l.M.Lebt && !l.Hochtraeger) is { } o)
                {
                    weg = o.Nummer; name = k.Kartei.Finde(weg)!.Vorname;
                    typeof(Expedition).GetMethod("HaeltFuerTot", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public)!.Invoke(x, new object[] { weg });
                    x.BrichAb();
                }
                if (weg != 0 && bericht is null && z.Seite == Seitennamen.Bericht) bericht = string.Join(" | ", z.Werte["zeilen"]!.AsArray().Select(q => $"{q!["name"]}: {q["wert"]}"));
                if (weg != 0 && bericht is not null && z.Seite == Seitennamen.Ziel)
                {
                    var team = z.Zustand["Teams"]![0]!["Leute"]!.AsArray().Select(q => q!.GetValue<int>()).ToList(); proben++; bool da = team.Contains(weg); if (da) wieder++;
                    zeile = $"Saat {saat}: {name} (Figur {weg}) für tot gehalten; nach neuer Tour im Team: {da}, Körper tot: {(k.Kartei.Finde(weg) is null ? "weg" : k.Koerper(weg).Tot.ToString())}\n  Bericht: {bericht}";
                    throw new Fertig();
                }
            };
            try { t.Spiele(); } catch (Fertig) { } catch (Exception ex) { zeile = $"Saat {saat}: {ex.GetType().Name} {ex.Message}"; }
            if (zeile is not null) Console.WriteLine(zeile);
        }
        Console.WriteLine($"{proben} Proben, {wieder} mal ist der Aufgegebene bei der nächsten Tour wieder im Team");
    }
}
