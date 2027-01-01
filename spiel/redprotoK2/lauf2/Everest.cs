// Prüfer K2: Everest-Expedition über die Knöpfe, schreibt die Tagebuchtexte mit. Ändert nichts am Spiel.
using System.Text.Json.Nodes;
using MountainMaster.Kern.Seiten;
using MountainMaster.Tests;

public static class Everest
{
    public static void Lauf(int nr, int tage)
    {
        using var t = new GanzeTour(nr); var r = new Random(nr);
        void K(string a, params (string, JsonNode)[] d) => t.Klick(a, d);
        string Wert(string id) => (string)t.Werte["zeilen"]!.AsArray().First(z => (string)z!["id"] == id)!["wert"];
        void Bis(string id, string soll) { for (int i = 0; i < 8 && Wert(id) != soll; i++) { K("zeile_aendern", ("zeile", id), ("richtung", 1)); Console.WriteLine($"  -> {Wert(id)}"); } Console.WriteLine($"{id}: {Wert(id)}"); }
        K("neue_tour"); K("gegend"); 
        var g = t.Werte; Console.WriteLine(g.ToJsonString().Length > 600 ? g.ToJsonString()[..600] : g.ToJsonString());
        K("nehmen", ("gegend", "massiv_01_everest"), ("berg", ""));
        Console.WriteLine($"{Wert("gebiet")} {Wert("berg")}"); Bis("stil", "Camps and fixed ropes"); K("weiter"); K("team_wuerfeln"); K("weiter"); K("los");
        var gesehen = new HashSet<string>();
        for (int i = 0; i < 400 && t.Klicks < 900; i++)
        {
            string s = t.Drueber ?? t.Seite; var w = t.Werte;
            if (s == Seitennamen.Bericht) break;
            string text = (w["heute"] ?? w["text"]) is JsonValue v2 ? v2.ToString() : (w["heute"] ?? w["text"])?.ToJsonString() ?? "";
            if (text.Length > 0 && gesehen.Add(text)) Console.WriteLine($"[{s}] {text}");
            if (w["abend"] is JsonArray a && a.Count > 0) { var x = a.ToJsonString(); if (gesehen.Add(x)) Console.WriteLine($"[abend] {x}"); }
            if (s == Seitennamen.Frage) K("antwort", ("nr", 0));
            else if (s == Seitennamen.AmBerg) { var wahl = w["wahl"]!.AsArray().Where(x => (bool)x!["geht"]!).ToArray(); if (wahl.Length == 0) break; K("wahl", ("nr", wahl[0]!["nr"]!.DeepClone())); }
            else if (s == Seitennamen.Expedition) { var j = w["jetzt"]!.AsArray(); if (j.Count > 0 && r.Next(3) == 0) K("jetzt", ("nr", j[0]!["nr"]!.DeepClone()), ("knopf", 0)); else if ((bool)w["kann_vorspulen"]!) K("vorspulen", ("wie", "tag")); else K("seite", ("id", Seitennamen.AmBerg)); }
            else break;
        }
        Console.WriteLine($"Ende auf {t.Drueber ?? t.Seite} nach {t.Klicks} Klicks"); if (t.Kern.Lagerszenen is { } ls) foreach (var sz in ls.Tagebuch) foreach (var q in sz.Jetzt) Console.WriteLine($"SATZ {(q.Wer is null ? "-" : q.Wer == ls.Erzaehler.Spieler ? "ich" : "andere")} {q.Kennung} {q.Schluessel} {t.Kern.Texte.Hole(q.Schluessel)}");
    }
}
