// Prüfer K2: Ein einfaches Mitglied teilt sich über das Morgenblatt selbst ein. Ändert nichts am Spiel.
using System.Text.Json.Nodes;
using MountainMaster.Kern.Seiten;
using MountainMaster.Tests;

public static class AlsMitglied
{
    public static void Lauf(int nr, int tage)
    {
        using var t = new GanzeTour(nr);
        void K(string a, params (string, JsonNode)[] d) => t.Klick(a, d);
        string Wert(string id) => (string)t.Werte["zeilen"]!.AsArray().First(z => (string)z!["id"] == id)!["wert"];
        K("neue_tour"); K("gegend"); K("nehmen", ("gegend", Environment.GetEnvironmentVariable("K2GEGEND") ?? "massiv_01_everest"), ("berg", ""));
        for (int i = 0; i < 6 && Wert("stil") != Environment.GetEnvironmentVariable("K2STIL"); i++) K("zeile_aendern", ("zeile", "stil"), ("richtung", 1));
        K("weiter"); K("team_wuerfeln"); K("leiter", ("nr", 1)); K("weiter"); K("los");
        var x = t.Kern.Expedition!; int ich = x.Leute.First(l => l.M.Spieler).Nummer;
        if (x.Leiter == ich) { Console.WriteLine("Spieler ist Leiter, anderer Lauf"); return; }
        int eigen = 0, gipfel = 0;
        for (int i = 0; i < tage && (t.Drueber ?? t.Seite) != Seitennamen.Bericht; i++)
        {
            var s = t.Drueber ?? t.Seite; if (x.NaechstesLager > x.Letztes) Console.WriteLine($"fertig {x.Heute} Angriff {(x.Angriff is null ? "keins" : "ja")} Seite {s}");
            if (s == Seitennamen.Frage) { K("antwort", ("nr", 0)); continue; }
            if (s == Seitennamen.AmBerg) { var w = t.Werte["wahl"]!.AsArray().Where(z => (bool)z!["geht"]!).ToArray(); if (w.Length > 0) K("wahl", ("nr", w[0]!["nr"]!.DeepClone())); continue; }
            if (s != Seitennamen.Expedition) break;
            var g = t.Werte["gruppen"]!.AsArray().FirstOrDefault(z => (bool)z!["aendern"]!);
            if (g is not null && gipfel == 0 && x.Angriff is null && x.NaechstesLager > x.Letztes)
            {
                var vorher = (string)g["morgen"]!; K("aendern", ("gruppe", g["nr"]!.DeepClone()));
                var berg = t.Werte["am_berg"]!.AsArray(); var lager = t.Werte["im_lager"]!.AsArray();
                var liste = string.Join(" | ", berg.Select(a => (string)a!["name"]!).Concat(lager.Where(a => (string)a!["grund"]! == "").Select(a => (string)a!["name"]!)));
                var wahl = berg.FirstOrDefault(a => ((string)a!["name"]!).Contains("summit", StringComparison.OrdinalIgnoreCase)) ?? lager.FirstOrDefault(a => !(bool)a!["an"]! && (string)a["grund"]! == "");
                bool zumGipfel = wahl is not null && ((string)wahl["name"]!).Contains("summit", StringComparison.OrdinalIgnoreCase);
                
                if (wahl is not null) { K("aufgabe", ("id", wahl["id"]!.DeepClone())); }
                K("fertig");
                var g2 = (t.Drueber ?? t.Seite) == Seitennamen.Expedition ? t.Werte["gruppen"]!.AsArray().FirstOrDefault(z => (bool)z!["aendern"]!) : null;
                Console.WriteLine($"Tag {i}: Befehl '{vorher}', angeboten [{liste}], gewählt '{(wahl is null ? "" : (string)wahl["name"]!)}', danach '{(g2 is null ? "" : (string)g2["morgen"]!)}', Lager fertig, Gipfelteam {(x.Angriff is null ? "keins" : string.Join(",", x.Angriff.Leute))} (ich {ich}, Leiter {x.Leiter})");
                eigen++; if (zumGipfel) { gipfel++; }
            }
            if ((bool)t.Werte["kann_vorspulen"]!) { try { K("vorspulen", ("wie", "tag")); } catch (Exception e) { Console.WriteLine("!! " + e.Message.Split('\n')[0]); break; } } else break;
        }
        Console.WriteLine($"Ende {t.Drueber ?? t.Seite}, Tag {x.Heute}; Gipfel: {string.Join(" ; ", x.Gipfel.Select(g => g.Tag + " wer " + string.Join(",", g.Leute)))}; Leiter oben: {x.Chef.WarOben}; ich oben: {x.Von(ich).WarOben}");
    }
}
