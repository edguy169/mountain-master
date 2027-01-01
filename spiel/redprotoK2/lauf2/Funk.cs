// Prüfer K2: Ohne Funk als Leiter: sieht und befiehlt man Gruppen in anderen Lagern? Ändert nichts am Spiel.
using System.Text.Json.Nodes;
using MountainMaster.Kern.Seiten;
using MountainMaster.Tests;

public static class OhneFunk
{
    public static void Lauf(int nr)
    {
        using var t = new GanzeTour(nr);
        void K(string a, params (string, JsonNode)[] d) => t.Klick(a, d);
        string Wert(string id) => (string)t.Werte["zeilen"]!.AsArray().First(z => (string)z!["id"] == id)!["wert"];
        K("neue_tour"); K("gegend"); K("nehmen", ("gegend", "massiv_01_everest"), ("berg", ""));
        for (int i = 0; i < 6 && Wert("stil") != "Camps and fixed ropes"; i++) K("zeile_aendern", ("zeile", "stil"), ("richtung", 1));
        K("weiter"); K("team_wuerfeln"); K("leiter", ("nr", 0)); K("weiter"); K("los");
        var x = t.Kern.Expedition!;
        for (int i = 0; i < 12; i++) { var s = t.Drueber ?? t.Seite; if (s == Seitennamen.Frage) K("antwort", ("nr", 0)); else if (s == Seitennamen.Expedition && (bool)t.Werte["kann_vorspulen"]!) K("vorspulen", ("wie", "tag")); else if (s == Seitennamen.AmBerg) { var w = t.Werte["wahl"]!.AsArray().Where(z => (bool)z!["geht"]!).ToArray(); if (w.Length > 0) K("wahl", ("nr", w[0]!["nr"]!.DeepClone())); } else break; if (x.Da.Select(l => l.Wo).Distinct().Count() > 1 && (t.Drueber ?? t.Seite) == Seitennamen.Expedition) break; }
        Console.WriteLine($"Seite {t.Drueber ?? t.Seite}, Funk {x.Funk}, Leiter ist Spieler {x.Chef.M.Spieler}, mein Lager {x.Leute.First(l => l.M.Spieler).Wo}");
        foreach (var g in t.Werte["gruppen"]!.AsArray()) Console.WriteLine($"  {g!["ort"]}: {string.Join(", ", g["leute"]!.AsArray().Select(m => (string?)m!["name"]))} | heute '{g["morgen"]}' | aendern {g["aendern"]}");
    }
}
