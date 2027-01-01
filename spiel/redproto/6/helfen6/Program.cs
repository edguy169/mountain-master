// REDPROTO-8: wie probe_rettung.py, aber über die Brücke: Tour Eiger Westflanke, mitten drin eine Notlage (kern.tests Rettung/Notprobe), dann helfen und jede Berg-Karte ausgeben.
// Aufruf: helfen <repo> <en|de> <von-saat> <bis-saat> <notlage> [jahr]
using System.Reflection;
using System.Text.Json.Nodes;
using MountainMaster.Kern;
var repo = args[0]; string sprache = args[1];
var tu = Assembly.LoadFrom(Path.Combine(repo, "spiel/kern.tests/bin/Release/net10.0/MountainMaster.Tests.dll")).GetType("MountainMaster.Tests.Rettung.Notprobe").GetMethod("Tu");
for (long saat = long.Parse(args[2]); saat <= long.Parse(args[3]); saat++)
{
    string ordner = Path.Combine(Path.GetTempPath(), "mm_p8helf_" + saat + "_" + Environment.ProcessId); Directory.CreateDirectory(ordner);
    File.WriteAllText(Path.Combine(ordner, "einstellungen.json"), $"{{\"version\":1,\"sprache\":\"{sprache}\",\"einheiten\":\"meter\"}}");
    using var kern = new Spielkern(repo, saat, null, ordner); kern.Starte();
    var antworten = new List<JsonObject>(); kern.Bruecke.AnOberflaeche += t => antworten.Add(JsonNode.Parse(t)!.AsObject());
    string seite = "start"; JsonObject werte = new();
    void Sende(string s, string a, JsonObject d) { antworten.Clear(); kern.Bruecke.VonOberflaeche(Bruecke.Nachricht(s, a, d)); var z = antworten.LastOrDefault(x => (string)x["art"]! == "zeige"); if (z is not null) seite = (string)z["daten"]!["seite"]!; var w = antworten.LastOrDefault(x => (string)x["art"]! == "werte"); if (w is not null && z is null) werte = w["daten"]!.AsObject(); }
    void Frage() { antworten.Clear(); kern.Bruecke.VonOberflaeche(Bruecke.Nachricht(seite, "start_fragen", new JsonObject())); var w = antworten.LastOrDefault(x => (string)x["art"]! == "werte"); werte = w?["daten"]?.AsObject() ?? new JsonObject(); }
    JsonObject Zeile(string id) => werte["zeilen"] is JsonArray za ? za.OfType<JsonObject>().FirstOrDefault(x => (string)x["id"]! == id) : null;
    bool Nimm(string id, params string[] soll) { for (int i = 0; i < 80; i++) { var z = Zeile(id); if (z is null) return false; if (soll.Any(s => ((string)z["wert"]!).Contains(s))) return true; Sende(seite, "zeile_aendern", new JsonObject { ["zeile"] = id, ["richtung"] = 1 }); Frage(); } return false; }
    Sende("start", "neue_tour", new JsonObject()); seite = "ziel"; Frage();
    string[] ziel = (Environment.GetEnvironmentVariable("P8_ZIEL") ?? "Eiger;1966;July;West;").Split(';');
    bool da = false; for (int g = 0; g < 60 && !da; g++) { if (Zeile("berg") is { } zb && zb["liste"] is JsonArray l && l.Any(x => x!.ToString().Contains(ziel[0]))) { da = Nimm("berg", ziel[0]); break; } Sende("ziel", "zeile_aendern", new JsonObject { ["zeile"] = "gebiet", ["richtung"] = 1 }); Frage(); }
    Nimm("jahr", args.Length > 5 ? args[5] : ziel[1]); Nimm("monat", ziel[2], "Juli"); Nimm("route", ziel[3]); Nimm("stil", "Alpine style", "Alpinstil", "One push");
    if (ziel[4] is "solo" or "freisolo") { Nimm("solo", "olo", "lone"); if (ziel[4] == "freisolo") Nimm("freisolo", "Yes"); }
    Console.WriteLine($"    {Zeile("berg")?["wert"]} | {Zeile("route")?["wert"]} | {Zeile("stil")?["wert"]} | {Zeile("monat")?["wert"]} {Zeile("jahr")?["wert"]}"); Sende("ziel", "weiter", new JsonObject()); Frage(); if (!(ziel[4] is "solo" or "freisolo")) Sende("team", "aus_vorlage", new JsonObject()); Sende("team", "weiter", new JsonObject()); Frage(); Sende("packliste", "los", new JsonObject()); Frage();
    for (int q = 0; q < 6 && seite != "berg"; q++) { var al = kern.Bruecke.Seiten.Single(x => x.Name == seite).Auswahlen.Select(a => a.Art).ToList(); var art = al.Contains("ja") ? "ja" : al.Contains("trotzdem") ? "trotzdem" : al.Contains("antwort") ? "antwort" : al[0]; Sende(seite, art, art == "antwort" ? new JsonObject { ["nr"] = 0 } : new JsonObject()); Frage(); }
    for (int q = 0; q < 14 && seite == "expedition"; q++) { if (werte["jetzt"] is JsonArray ja && ja.Any(j => j!["knoepfe"] is JsonArray { Count: > 0 })) Sende(seite, "jetzt", new JsonObject { ["nr"] = (int)ja.First(j => j!["knoepfe"] is JsonArray { Count: > 0 })!["nr"]!, ["knopf"] = 0 }); else Sende(seite, "vorspulen", new JsonObject { ["wie"] = "tag" }); Frage(); }
    Console.WriteLine($"=== saat {saat} {seite} {Zeile("route")?["wert"]}");
    string[] worte = { "Go and help", "Hingehen", "Everyone", "Alle", "Take everything", "Alles", "Treat", "Versorg", "Take care", "Carry", "Trag", "Bring", "Help", "Climb down", "Go on", "Weiter", "Shout", "Ruf" };
    string letzte = ""; int gezeigt = 0;
    for (int i = 0; i < 140 && seite == "berg"; i++)
    {
        if (werte["abbrechen"] is JsonValue av && av.GetValue<bool>() && Environment.GetEnvironmentVariable("G6_AB") is { } ab && i >= int.Parse(ab)) { Console.WriteLine($"    !ABBRUCH {werte["titel"]} | {werte["text"]}"); Sende("berg", "einsatz_abbrechen", new JsonObject()); Frage(); if (seite != "berg") { var al2 = kern.Bruecke.Seiten.Single(x => x.Name == seite).Auswahlen.Select(a => a.Art).ToList(); Console.WriteLine($"    !FRAGE {seite} {werte.ToJsonString()}"); Sende(seite, al2.Contains("ja") ? "ja" : "antwort", al2.Contains("ja") ? new JsonObject() : new JsonObject { ["nr"] = 0 }); Frage(); } Environment.SetEnvironmentVariable("G6_AB", null); Console.WriteLine($"    !danach {seite} {werte["titel"]} | {werte["text"]}"); if (kern.Bergtour is { } bdy) foreach (var gx in bdy.Gruppen) Console.WriteLine($"    !G {gx.Nr} {gx.Stand} St.{gx.Stelle} {(gx.Abwaerts ? "ab" : "auf")} " + string.Join(", ", gx.Leute.Select(l => l.Wer.Vorname + (l.Lebt ? "" : "+") + " [" + string.Join(";", new[] { l.Koerper.Wie(MountainMaster.Kern.Zustandsart.Beinbruch).ToString() }) + "]"))); continue; }
        var wahl = werte["wahl"] as JsonArray ?? new JsonArray();
        var namen = wahl.Select(x => (string)x!["name"]!).ToList();
        if (namen.Count > 0)
        {
            var k = $"{werte["ziel"]} || {werte["titel"]} || {werte["text"]} || {string.Join(" / ", wahl.Select(x => $"{x!["name"]} [{x["meinung"]}]"))}";
            if (namen.Count != namen.Distinct().Count()) Console.WriteLine($"    !DOPPELT {wahl.ToJsonString()}");
            if (k != letzte) { letzte = k; Console.WriteLine($"{i,3} {werte["leiste"]?["ort"]} {werte["leiste"]?["wetter"]} {werte["leiste"]?["uhr"]} | {k}"); }
        }
        if (Environment.GetEnvironmentVariable("P8_E") == "1" && kern.Bergtour is { } bt) foreach (var e in bt.Ereignisse.Skip(gezeigt)) { Console.WriteLine($"        !E {e.Tag:dd.MM} {e.Uhr} {e.Kennung} {string.Join(",", e.Beteiligte)}"); gezeigt++; }
        if (i == int.Parse(Environment.GetEnvironmentVariable("P8_WANN") ?? "4") && args[4] != "nichts") { try { Console.WriteLine("    !not " + args[4] + " " + tu.Invoke(null, new object[] { kern, args[4] })); } catch (Exception e) { Console.WriteLine("    !not fehlgeschlagen " + e.InnerException?.Message); } Frage(); continue; }
        int nr = 0; foreach (var w in (Environment.GetEnvironmentVariable("P8_WAHL")?.Split(',') ?? Array.Empty<string>()).Concat(worte)) { int t = namen.FindIndex(n => n.StartsWith(w)); if (t >= 0) { nr = t; break; } }
        if (namen.Count > 0) Sende("berg", "wahl", new JsonObject { ["nr"] = (int?)wahl[nr]!["nr"] ?? nr }); else Sende("berg", "weiter", new JsonObject());
        Frage();
    }
    if (kern.Bergtour is { } bdx) foreach (var gx in bdx.Gruppen) Console.WriteLine($"    !G {gx.Nr} {gx.Stand} St.{gx.Stelle} {(gx.Abwaerts ? "ab" : "auf")} " + string.Join(", ", gx.Leute.Select(l => l.Wer.Vorname + (l.Lebt ? "" : "+") + " [" + string.Join(";", new[] { l.Koerper.Wie(MountainMaster.Kern.Zustandsart.Beinbruch).ToString() }) + "]")));
    if (kern.Bergtour is { } b9) { try { Console.WriteLine("    ende " + tu.Invoke(null, new object[] { kern, "zeig" })); } catch (Exception e) { Console.WriteLine("    ende ? " + e.InnerException?.Message); } foreach (var g in b9.Gruppen) Console.WriteLine($"    gruppe {g.Nr} {g.Stand} tot: {string.Join(",", g.Leute.Where(l => !l.Lebt).Select(l => l.Wer.Vorname))} spieler: {string.Join(",", g.Leute.Where(l => l.Spieler).Select(l => l.Wer.Vorname + " " + l.Lebt))}"); }
    Console.WriteLine($"    seite am Ende {seite} {(seite == "berg" ? "" : werte.ToJsonString()[..Math.Min(1500, werte.ToJsonString().Length)])}");
    Directory.Delete(ordner, true);
}
