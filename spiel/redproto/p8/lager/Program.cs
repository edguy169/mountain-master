// REDPROTO-8: Expedition am Everest (oder Argument) starten, Lager mit Höhen lesen, vorspulen, jede Änderung melden. Aufruf: lager <repo> <berg> <jahr> <monat> <von-saat> <bis-saat> [tage]
using System.Text.Json.Nodes;
using MountainMaster.Kern;
var (repo, berg, jahr, monat) = (args[0], args[1], args[2], args[3]);
for (long saat = long.Parse(args[4]); saat <= long.Parse(args[5]); saat++)
{
    string ordner = Path.Combine(Path.GetTempPath(), "mm_p8lager_" + saat + "_" + Environment.ProcessId); Directory.CreateDirectory(ordner);
    File.WriteAllText(Path.Combine(ordner, "einstellungen.json"), "{\"version\":1,\"sprache\":\"en\",\"einheiten\":\"meter\"}");
    using var kern = new Spielkern(repo, saat, null, ordner); kern.Starte();
    var antworten = new List<JsonObject>(); kern.Bruecke.AnOberflaeche += t => antworten.Add(JsonNode.Parse(t)!.AsObject());
    string seite = "start"; JsonObject werte = new();
    void Sende(string s, string a, JsonObject d) { antworten.Clear(); kern.Bruecke.VonOberflaeche(Bruecke.Nachricht(s, a, d)); var z = antworten.LastOrDefault(x => (string)x["art"]! == "zeige"); if (z is not null) seite = (string)z["daten"]!["seite"]!; var w = antworten.LastOrDefault(x => (string)x["art"]! == "werte"); if (w is not null && z is null) werte = w["daten"]!.AsObject(); }
    void Frage() { Sende(seite, "start_fragen", new JsonObject()); var w = antworten.LastOrDefault(x => (string)x["art"]! == "werte"); werte = w?["daten"]?.AsObject() ?? new JsonObject(); }
    JsonObject Zeile(string id) => werte["zeilen"] is JsonArray za ? za.OfType<JsonObject>().FirstOrDefault(x => (string)x["id"]! == id) : null;
    bool Nimm(string id, string soll)
    {
        for (int i = 0; i < 80; i++) { var z = Zeile(id); if (z is null) return false; if (((string)z["wert"]!).Contains(soll)) return true; Sende(seite, "zeile_aendern", new JsonObject { ["zeile"] = id, ["richtung"] = 1 }); Frage(); }
        return false;
    }
    Sende("start", "neue_tour", new JsonObject()); seite = "ziel"; Frage();
    Nimm("jahr", jahr);
    bool da = false; for (int g = 0; g < 60 && !da; g++) { if (Zeile("berg") is { } zb && zb["liste"] is JsonArray l && l.Any(x => x!.ToString().Contains(berg))) { da = Nimm("berg", berg); break; } Sende("ziel", "zeile_aendern", new JsonObject { ["zeile"] = "gebiet", ["richtung"] = 1 }); Frage(); }
    if (!da && Zeile("berg") is { } zz) da = Nimm("berg", berg);
    Nimm("monat", monat); if (Environment.GetEnvironmentVariable("P8_STIL") is { } st) Nimm("stil", st); if (Environment.GetEnvironmentVariable("P8_ROUTE") is { } rt) Nimm("route", rt);
    string kopf = $"saat {saat}: {Zeile("berg")?["wert"]} | {Zeile("route")?["wert"]} | {Zeile("stil")?["wert"]} | {Zeile("monat")?["wert"]} {Zeile("jahr")?["wert"]}";
    Sende("ziel", "weiter", new JsonObject()); Frage(); Sende("team", "aus_vorlage", new JsonObject()); Sende("team", "weiter", new JsonObject()); Frage(); Sende("packliste", "los", new JsonObject()); Frage();
    for (int q = 0; q < 6 && seite is "frage" or "rueckfrage" or "morgen" or "blatt"; q++) { if (Environment.GetEnvironmentVariable("P8_DUMP") == "1") Console.WriteLine("  " + seite + ": " + werte.ToJsonString()); var al = kern.Bruecke.Seiten.Single(x => x.Name == seite).Auswahlen.Select(a => a.Art).ToList(); var art = al.Contains("ja") ? "ja" : al.Contains("trotzdem") ? "trotzdem" : al.Contains("antwort") ? "antwort" : al[0]; Sende(seite, art, art == "antwort" ? new JsonObject { ["nr"] = 0 } : new JsonObject()); Frage(); }
    Console.WriteLine(kopf + $" | Seite {seite} | Expedition {(kern.Expedition is not null)}");
    if (kern.Expedition is null) continue;
    string Lagerzeilen()
    {
        var x = kern.Expedition; var prof = new List<string>();
        void Lauf(JsonNode n) { if (n is JsonObject o) { if (o["name"] is JsonValue && o["name"]!.ToString() is var nm && (nm.StartsWith("Camp") || nm.StartsWith("Base")) && o["hoehe"] is not null) prof.Add(nm + " " + o["hoehe"] + " " + o["art"]); foreach (var (_, v) in o) if (v is not null) Lauf(v); } else if (n is JsonArray a) foreach (var v in a) if (v is not null) Lauf(v); }
        Lauf(werte); return string.Join(" ; ", prof.Distinct()) + "  ##Felder " + string.Join(" ", x.Lager.Select((l, i) => i + ":" + Math.Round(kern.Gelaende!.Z[l.Feld]) + (l.Steht ? "" : "?")));
    }
    if (saat == long.Parse(args[4]) && Environment.GetEnvironmentVariable("P8_DUMP") == "1") Console.WriteLine(werte.ToJsonString());
    string zuletzt = "";
    int tage = args.Length > 6 ? int.Parse(args[6]) : 60;
    for (int t = 0; t < tage && kern.Expedition is { } x; t++)
    {
        var z = Lagerzeilen(); if (z != zuletzt) { Console.WriteLine($"  tag {t} {x.Heute:yyyy-MM-dd}: {z}"); zuletzt = z; }
        if (seite != "expedition") { break; }
        // offene Fragen mit der ersten Antwort beantworten, sonst ein Tag
        if (werte["wahl"] is JsonArray { Count: > 0 }) Sende("expedition", "wahl", new JsonObject { ["nr"] = 0 }); else Sende("expedition", "weiter", new JsonObject { ["wie"] = "tag" });
        Frage();
    }
    Directory.Delete(ordner, true);
}
