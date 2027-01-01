// RED Prototyp, Prüfer 6: Expedition am K2, immer „1 week“ vorspulen und jeden Tod mit Lager und Vorrat ausgeben. Aufbau wie helfen. Vorlage REDPROTO-8: wie probe_rettung.py, aber über die Brücke: Tour Eiger Westflanke, mitten drin eine Notlage (kern.tests Rettung/Notprobe), dann helfen und jede Berg-Karte ausgeben.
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
    string[] ziel = (Environment.GetEnvironmentVariable("P8_ZIEL") ?? "K2;1986;June;;").Split(';');
    bool da = false; for (int g = 0; g < 60 && !da; g++) { if (Zeile("berg") is { } zb && zb["liste"] is JsonArray l && l.Any(x => x!.ToString().Contains(ziel[0]))) { da = Nimm("berg", ziel[0]); break; } Sende("ziel", "zeile_aendern", new JsonObject { ["zeile"] = "gebiet", ["richtung"] = 1 }); Frage(); }
    Nimm("jahr", args.Length > 5 ? args[5] : ziel[1]); Nimm("monat", ziel[2], "Juli"); Nimm("route", ziel[3]); Nimm("stil", Environment.GetEnvironmentVariable("G6_STIL") ?? "Siege", "Belager");
    if (ziel[4] is "solo" or "freisolo") { Nimm("solo", "olo", "lone"); if (ziel[4] == "freisolo") Nimm("freisolo", "Yes"); }
    Console.WriteLine($"    {Zeile("berg")?["wert"]} | {Zeile("route")?["wert"]} | {Zeile("stil")?["wert"]} | {Zeile("monat")?["wert"]} {Zeile("jahr")?["wert"]}"); if (Environment.GetEnvironmentVariable("G6_TR") is { } tr) Console.WriteLine("    traeger " + Nimm("traeger", tr) + " " + Zeile("traeger")?["wert"]); Console.WriteLine("    flaschen-zeile " + Zeile("flaschen")?["wert"]); Sende("ziel", "weiter", new JsonObject()); Frage(); if (!(ziel[4] is "solo" or "freisolo")) Sende("team", "aus_vorlage", new JsonObject()); Sende("team", "weiter", new JsonObject()); Frage(); Console.WriteLine($"    PACK {seite} {werte.ToJsonString()}"); Sende("packliste", "los", new JsonObject()); Frage();
    Nimm("flaschen", "No"); for (int q = 0; q < 6 && seite != "expedition"; q++) { Console.WriteLine($"    PACK {seite} {(werte["lager"] ?? werte["lagerbedarf"])?.ToJsonString()}"); var al = kern.Bruecke.Seiten.Single(x => x.Name == seite).Auswahlen.Select(a => a.Art).ToList(); var art = al.Contains("ja") ? "ja" : al.Contains("trotzdem") ? "trotzdem" : al.Contains("antwort") ? "antwort" : al.Contains("vorlage") && q < 1 ? "vorlage" : "weiter"; Sende(seite, art, new JsonObject { ["nr"] = 0 }); Frage(); }
    int G = int.Parse(Environment.GetEnvironmentVariable("G6_LAGER") ?? "1"), N = int.Parse(Environment.GetEnvironmentVariable("G6_N") ?? "3"); bool gesetzt = false;
    var tot = new HashSet<int>(); string[] worte = (Environment.GetEnvironmentVariable("G6_KN") ?? "Set out,Wait a day").Split(',');
    Console.WriteLine($"=== saat {saat} seite {seite}");
    for (int i = 0; i < 90 && (seite == "expedition" || seite == "berg" || seite == "frage") && kern.Expedition is { } x; i++)
    {
        if (seite == "frage") { Sende("frage", "antwort", new JsonObject { ["nr"] = int.Parse(Environment.GetEnvironmentVariable("G6_ANTWORT") ?? "0") }); Frage(); continue; }
        if (seite == "berg") { var wahl = werte["wahl"] as JsonArray; if (wahl is { Count: > 0 }) Sende("berg", "wahl", new JsonObject { ["nr"] = (int?)wahl[0]!["nr"] ?? 0 }); else Sende("berg", "weiter", new JsonObject()); Frage(); continue; }
        if (x.Lager.Count > G && x.Lager[G].Steht && !gesetzt) { gesetzt = true;   // Einteilung selbst übernehmen, den Spieler und zwei ohne Essen nach Lager 1 stellen (wie im Bild von F54)
            Sende("expedition", "einteilen", new JsonObject()); Frage();
            const System.Reflection.BindingFlags B = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic;
            foreach (var p in x.Da.OrderByDescending(p => p.M.Spieler).Take(N).ToArray()) { p.GetType().GetProperty("Wo", B)!.SetValue(p, G); Console.WriteLine($"    nach Lager {G}: {p.M.Wer.Name} spieler={p.M.Spieler}"); }
            x.Lager[G].GetType().GetProperty("Rationen", B)!.SetValue(x.Lager[G], Convert.ChangeType(0, x.Lager[G].Rationen.GetType()));
        }
        if (i == 0) Console.WriteLine($"    PLAN sauerstoff={x.Plan.Flaschen} " + string.Join(" ; ", x.Plan.Bedarf.Select(b => b.ToString())));
        var heute = x.Heute; Sende("expedition", "vorspulen", new JsonObject { ["wie"] = "woche" }); Frage();
        if (seite == "expedition" && x.Heute == heute && werte["jetzt"] is JsonArray ja && ja.OfType<JsonObject>().FirstOrDefault(j => j["knoepfe"] is JsonArray { Count: > 0 }) is { } j0) { var kn = j0["knoepfe"]!.AsArray().Select(k => k!.ToString()).ToList(); int k0 = kn.FindIndex(k => worte.Any(w => k.StartsWith(w))); Sende("expedition", "jetzt", new JsonObject { ["nr"] = (int)j0["nr"]!, ["knopf"] = Math.Max(0, k0) }); Frage(); }
        var lager = string.Join(" ", x.Lager.Select((l, n) => l.Steht ? $"L{n}:{l.Hoehe:0}m/{l.Rationen:0}R/{l.Flaschen:0}F/{x.Leute.Count(p => p.Da && p.Wo == n)}P" : null).Where(t => t != null));
        Console.WriteLine($"{i,3} {x.Heute:dd.MM} {seite} | {lager}");
        foreach (var p in x.Leute.Where(p => !p.M.Lebt && tot.Add(p.Nummer))) Console.WriteLine($"    TOT {p.M.Wer.Name} spieler={p.M.Spieler} Wo={p.Wo} Ursache={p.M.Koerper.Ursache} Rationen dort={(p.Wo < x.Lager.Count ? x.Lager[p.Wo].Rationen : -1):0} Basis={x.Lager[0].Rationen:0} gefragt: {werte["jetzt"]?.ToJsonString().Length}");
    }
    if (seite == "bericht") { Frage(); var a1 = werte.ToJsonString(); Sende("bericht", "danach", new JsonObject()); Frage(); Sende("bericht", "danach", new JsonObject()); Frage(); Console.WriteLine($"BERICHT gleich={a1 == werte.ToJsonString()}"); }
    foreach (var p in x2(kern)) Console.WriteLine(p);
    if (seite == "bericht") { Frage(); for (int r = 0; r < 3; r++) { Console.WriteLine($"    BERICHT {r} " + string.Join(" ; ", (werte["zeilen"] as JsonArray)?.Select(z => $"{z!["name"]}={z["wert"]}") ?? Array.Empty<string>())); Sende("bericht", "danach", new JsonObject()); Frage(); } }
    Directory.Delete(ordner, true);
}
static IEnumerable<string> x2(Spielkern k) => k.Expedition?.Leute.Where(p => p.Wo == 1).Select(p => $"    am Ende in Lager 1: {p.M.Wer.Name} lebt={p.M.Lebt}") ?? Array.Empty<string>();
