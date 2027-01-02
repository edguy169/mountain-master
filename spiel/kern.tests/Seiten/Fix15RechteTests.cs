using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Seiten;

namespace MountainMaster.Tests;

/// <summary>FIX-15 C, wer darf was auf der Expedition: F13, F14, F17, F18, F20. Gespielt über die Knöpfe.</summary>
public static class Fix15RechteTests
{
    private static GanzeTour Everest(int saat) => Fix13BKnoepfeTests.Everest(saat);
    private static Expedition Ex(GanzeTour t) => Fix13BKnoepfeTests.Ex(t);
    private static int Ich(Expedition x) => x.Leute.First(p => p.M.Spieler).Nummer;
    private static string Hier(GanzeTour t) => t.Drueber ?? t.Seite;
    private static void Setze(object o, string was, object? wert) => Fix13BKnoepfeTests.Setze(o, was, wert);
    /// <summary>Die eigene Figur ist nur Mitglied.</summary>
    private static int Mitglied(Expedition x) { int ich = Ich(x); if (x.Leiter == ich) Setze(x, "Leiter", x.Da.First(p => p.Nummer != ich && !p.Hochtraeger).Nummer); return ich; }
    private static void Oeffne(GanzeTour t, int wer) { var x = Ex(t); var nr = t.Werte["gruppen"]!.AsArray().First(g => g!["leute"]!.AsArray().Any(l => l!.ToJsonString().Contains(x.Leute.First(p => p.Nummer == wer).M.Wer.Vorname)) || wer == Ich(x))!["nr"]!; t.Klick("aendern", ("gruppe", nr.DeepClone())); Ist.Gleich(Seitennamen.Morgen, Hier(t), "das Blatt ist offen"); }
    private static string[] Ids(GanzeTour t, string liste) => t.Werte[liste]!.AsArray().Select(a => a!["id"]!.GetValue<string>()).ToArray();
    /// <summary>Nur was man wirklich wählen kann, grau steht nur da, warum nicht.</summary>
    private static string[] Waehlbar(GanzeTour t) => t.Werte["im_lager"]!.AsArray().Where(a => a!["grund"]!.GetValue<string>().Length == 0).Select(a => a!["id"]!.GetValue<string>()).ToArray();
    private static int Art(string id) => int.Parse(id.Split('_')[0]);

    /// <summary>F18: Für andere stehen Reden, Mut machen und Streit klären nicht zur Wahl.</summary>
    [Pruefung]
    public static void Reden_kann_man_niemanden_lassen()
    {
        using var t = Everest(6); var x = Ex(t); int ich = Ich(x); Setze(x, "Leiter", ich); t.Zeig("expedition"); t.Klick("aendern", ("gruppe", t.Werte["gruppen"]!.AsArray()[1]!["nr"]!.DeepClone())); Ist.Gleich(Seitennamen.Morgen, Hier(t), "das Blatt ist offen"); Ist.Wahr(t.Werte["leute"]!.AsArray().All(l => l!["id"]!.GetValue<string>() != ich.ToString()), "ein anderer");
        var reden = new[] { (int)Tagwerk.Reden, (int)Tagwerk.MutMachen, (int)Tagwerk.StreitKlaeren }; var da = Waehlbar(t).Select(Art).Where(reden.Contains).ToArray(); Ist.Gleich(0, da.Length, "niemand wird zum Reden eingeteilt");
    }

    /// <summary>F13: Wer nicht leitet und seinen Tag anders verbringt als verlangt, hat abgelehnt, einmal am Tag.</summary>
    [Pruefung]
    public static void Wer_etwas_anderes_tut_hat_abgelehnt()
    {
        for (int saat = 2; saat <= 8; saat++)
        {
            using var t = Everest(saat); var x = Ex(t); int ich = Mitglied(x);
            for (int tag = 0; tag < 12 && t.Kern.Expedition is { Stand: Expeditionsstand.Laeuft } && Hier(t) == Seitennamen.Expedition; tag++)
            {
                var befehl = x.Vorschlag().FirstOrDefault(a => a.Wer == ich);
                if (befehl.Wer != ich || befehl.Nach == befehl.Von) { t.Klick("vorspulen", ("wie", "tag")); while (Hier(t) == Seitennamen.Frage) t.Klick("antwort", ("nr", 0)); continue; }
                Oeffne(t, ich); var ruhen = Ids(t, "im_lager").FirstOrDefault(id => Art(id) == (int)Tagwerk.Ruhen); if (ruhen is null) { t.Klick("fertig"); break; } t.Klick("aufgabe", ("id", ruhen)); var heute = x.Heute; t.Klick("fertig"); t.Klick("vorspulen", ("wie", "tag"));
                Ist.Gleich(1, x.Folgen.Count(f => f.Wer == ich && f.Art == Folgeart.EgoistischGehandelt), $"er sollte {befehl.Was} nach {befehl.Nach} und blieb liegen"); return;
            }
        }
        throw new PruefungFehlt("kein Tag mit einem Auftrag gefunden");
    }

    /// <summary>F17: Ohne Funk steht ein anderes Lager nur mit dem letzten Stand da, und befehlen kann man ihm nichts.</summary>
    [Pruefung]
    public static void Ohne_Funk_nur_der_letzte_Stand()
    {
        using var t = Everest(7); var x = Ex(t); int ich = Ich(x); Setze(x, "Leiter", ich); x.Funk = false; var fern = x.Da.First(p => p.Nummer != ich && !p.Hochtraeger); var oben = x.Lager.Count - 1; Setze(fern, "Wo", 1); t.Klick("einteilen"); t.Klick("einteilen");
        var gruppen = t.Werte["gruppen"]!.AsArray(); var seine = gruppen.Where(g => g!["leute"]!.ToJsonString().Contains(fern.M.Wer.Vorname)).ToArray(); Ist.Gleich(1, seine.Length, "er steht einmal da"); Console.WriteLine($"       {seine[0]!["ort"]}: {seine[0]!["morgen"]}");
        Ist.Wahr(!seine[0]!["ort"]!.GetValue<string>().StartsWith("Camp", StringComparison.Ordinal), "dort, wo man ihn zuletzt sah"); Ist.Wahr(!seine[0]!["aendern"]!.GetValue<bool>(), "ohne Funk kein Befehl"); Ist.Wahr(oben > 0, "es gibt ein Lager darüber");
    }

    /// <summary>F20: Leitet der Spieler, redet seine Figur nicht ungefragt.</summary>
    [Pruefung]
    public static void Die_eigene_Figur_redet_nicht_von_selbst()
    {
        int reden = 0, tage = 0;
        for (int saat = 2; saat <= 6; saat++)
        {
            using var t = Everest(saat); var x = Ex(t); int ich = Ich(x); Setze(x, "Leiter", ich); foreach (var p in x.Da) { p.M.Koerper.Verfassung = 30; x.Beziehungen!.Setze(p.Nummer, ich, 5, 50); }
            for (int tag = 0; tag < 6 && t.Kern.Expedition is { Stand: Expeditionsstand.Laeuft } && Hier(t) == Seitennamen.Expedition; tag++) { t.Klick("vorspulen", ("wie", "tag")); tage++; while (Hier(t) == Seitennamen.Frage) t.Klick("antwort", ("nr", 0)); reden += x.Leute.Count(p => (int)typeof(Expeditionsteilnehmer).GetField("ZuletztGeredet", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.GetValue(p)! == x.TagNr); }
        }
        Console.WriteLine($"       {tage} Tage, {reden} Gespräche"); Ist.Gleich(0, reden, "geredet wird nur, wenn er es wählt");
    }

    /// <summary>F14: Vertraut der Leiter dem Materialchef, teilt der die Lasten ein, und nur die.</summary>
    [Pruefung]
    public static void Der_Materialchef_plant_die_Lasten()
    {
        using var t = Everest(9); var x = Ex(t); int ich = Mitglied(x); x.Beziehungen!.Setze(x.Leiter, ich, 95, 95); x.GibRolle(Teamrolle.Materialchef, ich); Setze(x.Lager[1], "Steht", true);
        var andere = x.Da.First(p => p.Nummer != ich && p.Nummer != x.Leiter && !p.Hochtraeger && p.Wo == 0); x.Funk = true; t.Klick("einteilen"); t.Klick("einteilen");
        var fremd = t.Werte["gruppen"]!.AsArray().FirstOrDefault(g => g!["leute"]!.ToJsonString().Contains(andere.M.Wer.Vorname) && g!["aendern"]!.GetValue<bool>()); if (fremd is null) throw new PruefungFehlt("er darf die anderen einteilen"); t.Klick("aendern", ("gruppe", fremd["nr"]!.DeepClone()));
        // Das Blatt steht erst auf der eigenen Figur, wenn sie in derselben Gruppe ist: dann die andere dazu und sich selbst heraus
        bool An(int n) => t.Werte["leute"]!.AsArray().Any(l => l!["id"]!.GetValue<string>() == n.ToString() && l!["an"]!.GetValue<bool>()); if (!An(andere.Nummer)) t.Klick("person", ("id", andere.Nummer.ToString())); if (An(ich)) t.Klick("person", ("id", ich.ToString()));
        Console.WriteLine("       " + string.Join(", ", t.Werte["am_berg"]!.AsArray().Select(a => a!["name"]))); Ist.Wahr(Ids(t, "am_berg").All(id => Art(id) == (int)Tagwerk.LastenTragen) && Ids(t, "am_berg").Length > 0, "Lasten, sonst nichts"); Ist.Gleich(0, Waehlbar(t).Length, "im Lager bestimmt weiter der Leiter");
    }
}
