using System;
using System.Linq;
using System.Text.Json.Nodes;
namespace MountainMaster.Tests;

public static class OhneBergTests
{
    [Pruefung] public static void Losziehen_und_erst_dort_den_Berg_waehlen()
    {
        foreach (var (name, karte, berg, jahr, stil) in new[] { ("elcap", "massiv_09_yosemite", Spieltest.ElCap, 1968, "Camps and fixed ropes"), ("eiger", "massiv_06_eiger_moench_jungfrau", "OBJ_ALPS_BERNESE_ALPS_EIGER", 1968, "Alpine style"), ("everest", "massiv_01_everest", Spieltest.Everest, 1975, "Siege") })
        {
            using var t = new GanzeTour(1); t.Klick("neue_tour"); t.Klick("gegend"); t.Klick("nehmen", ("gegend", karte), ("berg", berg));
            string Zeile(string id) => t.Werte["zeilen"]!.AsArray().FirstOrDefault(z => z!["id"]!.GetValue<string>() == id)?["wert"]?.GetValue<string>() ?? "";
            for (int i = 0; i < 100 && Zeile("jahr") != jahr.ToString(); i++) t.Klick("zeile_aendern", ("zeile", "jahr"), ("richtung", 1));
            for (int i = 0; i < 40 && Zeile("berg") != "Decide there"; i++) t.Klick("zeile_aendern", ("zeile", "berg"), ("richtung", -1));
            Ist.Gleich("Decide there", Zeile("berg"), name); var starts = t.Werte["zeilen"]!.AsArray().First(z => z!["id"]!.GetValue<string>() == "ausgang")!;
            Console.WriteLine($"       {name}: {starts.ToJsonString()}"); Ist.Gleich("", Zeile("route"), "noch keine Route"); t.Lade(); Ist.Gleich("Decide there", Zeile("berg"), "nach dem Laden");
            if (name == "eiger") { t.Kern.Speichere(); System.IO.Directory.CreateDirectory("/tmp/shot_ob1"); System.IO.File.Copy(t.Kern.SpielstandPfad!, "/tmp/shot_ob1/spielstand.json", true); }
            t.Klick("weiter"); t.Klick("weiter"); t.Klick("los"); Ist.Gleich("frage", t.Drueber ?? t.Seite, name + ": vor dem Losgehen die Frage nach dem Berg");
            var antworten = t.Werte["antworten"]!.AsArray(); Console.WriteLine($"       {t.Werte["titel"]} {antworten.ToJsonString()}");
            if (name == "eiger") { t.Kern.Speichere(); System.IO.Directory.CreateDirectory("/tmp/shot_ob2"); System.IO.File.Copy(t.Kern.SpielstandPfad!, "/tmp/shot_ob2/spielstand.json", true); }
            t.Klick("antwort", ("nr", Math.Min(1, antworten.Count - 1))); if ((t.Drueber ?? t.Seite) == "frage") { Console.WriteLine($"       {t.Werte["titel"]} {t.Werte["antworten"]!.ToJsonString()}"); t.Klick("antwort", ("nr", 0)); }
            Ist.Gleich("packliste", t.Drueber ?? t.Seite, name);
            Console.WriteLine($"       danach fehlt: {t.Werte["fehlt"]?.ToJsonString()}");
            t.Klick("los"); if ((t.Drueber ?? t.Seite) == "frage") t.Klick("antwort", ("nr", 0)); Console.WriteLine($"       {t.Drueber ?? t.Seite} {t.Werte["leiste"]?["datum"]} {t.Werte["leiste"]?["ort"]}");
        }
    }
}
