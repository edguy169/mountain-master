// Prüfer K2: viele Touren über die Knöpfe, mitgeschrieben wird, was auf den Seiten steht. Ändert nichts am Spiel.
using System.Text.Json.Nodes;
using MountainMaster.Kern.Seiten;
using Red5F;

var lang = new Dictionary<string, int>(); var grau = new Dictionary<string, int>(); var ohneDauer = new Dictionary<string, int>(); var doppelt = new Dictionary<string, int>();
var titel = new Dictionary<string, int>(); int szenen = 0, wahlen = 0;
void Zaehl(Dictionary<string, int> d, string k) => d[k] = d.GetValueOrDefault(k) + 1;
Laeufe.Haken = t =>
{
    var w = t.Werte; string seite = t.Drueber ?? t.Seite;
    if (seite == Seitennamen.AmBerg)
    {
        szenen++;
        string text = (string)w["text"] ?? ""; int s = System.Text.RegularExpressions.Regex.Matches(text, @"[.!?](\s|$)").Count;
        if (s > 4) Zaehl(lang, $"{w["titel"]} | {s} | {text}");
        foreach (var x in w["wahl"]!.AsArray())
        {
            wahlen++;
            var o = x!.AsObject(); bool geht = (bool)o["geht"]!;
            string rest = string.Join(",", o.Where(p => p.Key is not ("nr" or "geht" or "name")).Select(p => $"{p.Key}={p.Value?.ToJsonString()}"));
            if (!geht && !o.Any(p => p.Key is "grund" or "dauer" or "unter" or "hinweis" or "zeit" && p.Value is JsonValue v && v.ToString().Length > 0)) Zaehl(grau, $"{o["name"]} | {rest}");
            if (geht && !o.Any(p => p.Key is "dauer" or "unter" or "zeit" && p.Value is JsonValue v && v.ToString().Length > 0)) Zaehl(ohneDauer, $"{o["name"]}");
        }
    }
    // doppelte Sätze auf derselben Seite
    var alle = new List<string>();
    void Sammle(JsonNode n, string key) { if (n is JsonObject o) foreach (var p in o) { if (p.Key is "leiste" or "gesicht" or "profil" or "leute" or "liste" or "karte" or "relief" or "bild" or "menue") continue; Sammle(p.Value, p.Key); } else if (n is JsonArray a) foreach (var e in a) Sammle(e, key); else if (n is JsonValue v && v.TryGetValue(out string str) && str.Length > 30) alle.Add(str); }
    Sammle(w, "");
    foreach (var g in alle.GroupBy(x => x).Where(g => g.Count() > 1)) Zaehl(doppelt, seite + " | " + g.Key); if (Environment.GetEnvironmentVariable("K2ZEIG") == seite) { Console.WriteLine(w.ToJsonString().Substring(0, Math.Min(3000, w.ToJsonString().Length))); Environment.Exit(0); }
};
if (args[0] == "blick") { Blick.Lauf(int.Parse(args[1]), int.Parse(args[2]), args.Length > 3); return; }
if (args[0] == "mitglied") { AlsMitglied.Lauf(int.Parse(args[1]), int.Parse(args[2])); return; }
if (args[0] == "funk") { OhneFunk.Lauf(int.Parse(args[1])); return; }
if (args[0] == "everest") { Everest.Lauf(int.Parse(args[1]), 0); return; }
int von = int.Parse(args[0]), bis = int.Parse(args[1]); var uhr = System.Diagnostics.Stopwatch.StartNew(); int laeufe = 0;
for (int nr = von; nr < bis && uhr.Elapsed.TotalMinutes < 14; nr++) { try { Laeufe.Knoepfe(nr, null, (k, s) => { }, 500); laeufe++; } catch (Exception e) { Console.WriteLine($"!! {nr}: {e.Message.Split('\n')[0]}"); } }
Console.WriteLine($"Läufe {laeufe}, Szenen {szenen}, Wahlen {wahlen}");
foreach (var (n, d) in new[] { ("LANG", lang), ("GRAU", grau), ("OHNEDAUER", ohneDauer), ("DOPPELT", doppelt) })
{ Console.WriteLine($"== {n} {d.Count}"); foreach (var p in d.OrderByDescending(p => p.Value).Take(25)) Console.WriteLine($"{p.Value}x {p.Key}"); }
