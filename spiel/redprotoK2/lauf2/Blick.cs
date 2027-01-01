// Prüfer K2: Expedition über die Knöpfe, zeigt Unterseiten an bestimmten Tagen. Ändert nichts am Spiel.
using System.Text.Json.Nodes;
using MountainMaster.Kern.Seiten;
using MountainMaster.Tests;

public static class Blick
{
    static string Kurz(JsonNode w) { var o = w.DeepClone().AsObject(); o.Remove("leiste"); var s = o.ToJsonString(new System.Text.Json.JsonSerializerOptions { Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping }); s = System.Text.RegularExpressions.Regex.Replace(s, "\"gesicht\":\\{.*?\\}\\}[,}]?|\"(form|angaben|profil|karte|relief|bild|wand|umriss|toene|offen|begangen|weg|fehlt)\":(\\[[^\\]]*\\]|\\{[^}]*\\}|\"[^\"]*\")", "\"~\":0"); s = System.Text.RegularExpressions.Regex.Replace(s, "\\[(\\[-?\\d+,-?\\d+\\],?)+\\]", "[]"); return s.Length > 3500 ? s[..3500] : s; }
    public static void Lauf(int nr, int tage, bool selbst)
    {
        using var t = new GanzeTour(nr);
        void K(string a, params (string, JsonNode)[] d) => t.Klick(a, d);
        string Wert(string id) => (string)t.Werte["zeilen"]!.AsArray().First(z => (string)z!["id"] == id)!["wert"];
        K("neue_tour"); K("gegend"); K("nehmen", ("gegend", "massiv_01_everest"), ("berg", ""));
        for (int i = 0; i < 6 && Wert("stil") != "Camps and fixed ropes"; i++) K("zeile_aendern", ("zeile", "stil"), ("richtung", 1));
        K("weiter"); K("team_wuerfeln"); if (selbst) K("leiter", ("nr", 0)); K("weiter"); K("los");
        void Zeig(string name) { Console.WriteLine($"## {name} {t.Drueber ?? t.Seite}\n{Kurz(t.Werte)}"); }
        void Weiter() { var s = t.Drueber ?? t.Seite; if (s == Seitennamen.Frage) { Zeig("frage"); K("antwort", ("nr", 0)); } else if (s == Seitennamen.AmBerg) { var w = t.Werte["wahl"]!.AsArray().Where(x => (bool)x!["geht"]!).ToArray(); if (w.Length > 0) K("wahl", ("nr", w[0]!["nr"]!.DeepClone())); } else if (s == Seitennamen.Expedition && (bool)t.Werte["kann_vorspulen"]!) K("vorspulen", ("wie", "tag")); else if (s == Seitennamen.Expedition) K("seite", ("id", Seitennamen.AmBerg)); }
        for (int i = 0; i < tage && (t.Drueber ?? t.Seite) != Seitennamen.Bericht; i++)
        {
            try { Weiter(); } catch (Exception e) { Console.WriteLine("!! " + e.Message.Split('\n')[0]); break; }
        }
        Zeig("stand");
        if ((t.Drueber ?? t.Seite) == Seitennamen.Expedition)
        {
            foreach (var knopf in new[] { "plan", "vorraete" }) { try { K(knopf); Zeig(knopf); K("schliessen"); } catch (Exception e) { Console.WriteLine($"!! {knopf} {e.Message.Split('\n')[0]}"); } }
            try { K("aendern", ("gruppe", 0)); Zeig("aendern"); K("schliessen"); } catch (Exception e) { Console.WriteLine("!! aendern " + e.Message.Split('\n')[0]); }
        }
    }
}
