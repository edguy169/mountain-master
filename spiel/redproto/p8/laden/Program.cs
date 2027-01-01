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
    string[] ziel = { "Eiger", "1966", "July", "West" };
    Sende("start", "neue_tour", new JsonObject()); seite = "ziel"; Frage();
    for (int g = 0; g < 60; g++) { if (Zeile("berg") is { } zb && zb["liste"] is JsonArray l && l.Any(x => x!.ToString().Contains(ziel[0]))) { Nimm("berg", ziel[0]); break; } Sende("ziel", "zeile_aendern", new JsonObject { ["zeile"] = "gebiet", ["richtung"] = 1 }); Frage(); }
    Nimm("jahr", "1966"); Nimm("route", "West"); Nimm("stil", "Alpine style"); Console.WriteLine("  tod vorher " + Zeile("tod")?.ToJsonString() + " seite " + seite); Sende("ziel", "zeile_aendern", new JsonObject { ["zeile"] = "tod", ["richtung"] = 1 }); Frage(); Console.WriteLine("  tod nachher " + Zeile("tod")?.ToJsonString()); Sende("ziel", "weiter", new JsonObject()); Frage();
    for (int q = 0; q < 12 && seite != "berg"; q++) { var al = kern.Bruecke.Seiten.Single(x => x.Name == seite).Auswahlen.Select(a => a.Art).ToList(); if (seite == "frage") { var k = werte["knoepfe"] as JsonArray ?? werte["wahl"] as JsonArray; Console.WriteLine("  frage: " + string.Join(",", al) + " | " + werte.ToJsonString()[..Math.Min(400, werte.ToJsonString().Length)]); Sende(seite, "antwort", new JsonObject { ["nr"] = 0 }); Frage(); continue; } var art = al.Contains("los") ? "los" : al.Contains("ja") ? "ja" : al.Contains("trotzdem") ? "trotzdem" : al.Contains("losgehen") ? "losgehen" : al.Contains("weiter") ? "weiter" : al[0]; Sende(seite, art, new JsonObject()); Frage(); }
    string Stand() => $"{seite} | {werte["titel"]} | {werte["leiste"]?.ToJsonString()} | {werte["jetzt"]?.ToJsonString()}"[..];
    void Klick() { if (seite == "expedition") { if (werte["jetzt"] is JsonArray ja && ja.FirstOrDefault(j => j!["knoepfe"] is JsonArray { Count: > 0 }) is { } j1) Sende(seite, "jetzt", new JsonObject { ["nr"] = (int)j1["nr"]!, ["knopf"] = 0 }); Frage(); return; } var w = werte["wahl"] as JsonArray; if (w is { Count: > 0 }) Sende("berg", "wahl", new JsonObject { ["nr"] = (int?)w[0]!["nr"] ?? 0 }); else Sende("berg", "weiter", new JsonObject()); Frage(); }
    void Menue(string art) { string vor = seite; antworten.Clear(); kern.Bruecke.VonOberflaeche(Bruecke.Nachricht("menue", art, new JsonObject())); var z = antworten.LastOrDefault(x => (string)x["art"]! == "zeige"); var m = antworten.LastOrDefault(x => (string)x["art"]! == "werte")?["daten"]?["meldung"]; Console.WriteLine($"  Menue {art}: zeige={z?["daten"]?["seite"]} meldung={m} frage={kern.Rueckfrage?.Art}"); if (z is not null) seite = (string)z["daten"]!["seite"]!; }
    void Antwort(int a) { antworten.Clear(); kern.Bruecke.VonOberflaeche(Bruecke.Nachricht("rueckfrage", "antwort", new JsonObject { ["nr"] = a })); var z = antworten.LastOrDefault(x => (string)x["art"]! == "zeige"); if (z is not null) seite = (string)z["daten"]!["seite"]!; Console.WriteLine($"  Antwort {a} -> {seite} frage={kern.Rueckfrage?.Art}"); Frage(); }
    Console.WriteLine($"=== saat {saat} kannSp={kern.KannSpeichern} kannL={kern.KannLaden} selbst={kern.SpeichertVonSelbst} problem={kern.SpielstandProblem}");
    Klick(); Klick(); Console.WriteLine("  vor Speichern " + Stand());
    Menue("speichern"); Frage(); Console.WriteLine($"  nach Speichern selbst={kern.SpeichertVonSelbst} kannL={kern.KannLaden} dateien={string.Join(",", Directory.GetFiles(ordner, "*", SearchOption.AllDirectories).Select(Path.GetFileName))}");
    if (Environment.GetEnvironmentVariable("P8_KAPUTT") == "1")
    {
        string datei = Directory.GetFiles(ordner, "*.json", SearchOption.AllDirectories).First(p => !p.EndsWith("einstellungen.json")); var roh = File.ReadAllText(datei);
        var faelle = new (string, Action)[] { ("halb", () => File.WriteAllText(datei, roh[..(roh.Length / 2)])), ("leer", () => File.WriteAllText(datei, "")), ("klammern", () => File.WriteAllText(datei, "{}")), ("zahl_als_wort", () => File.WriteAllText(datei, roh.Replace("\"version\":", "\"version\":\"x\",\"alt\":"))),
            ("gesperrt_ordner", () => { File.Delete(datei); Directory.CreateDirectory(datei); }), ("weg", () => { Directory.Delete(datei); }) };
        foreach (var (name, tu_) in faelle) { try { tu_(); } catch (Exception e) { Console.WriteLine("  " + name + " nicht machbar " + e.Message); } Klick(); antworten.Clear(); Menue("laden"); if (kern.Rueckfrage is not null) Antwort(0); Console.WriteLine($"  {name}: seite={seite} problem={(kern.SpielstandProblem is { } sp ? kern.Texte.Hole(sp.Schluessel) : "")} meldung={antworten.LastOrDefault(x => (string)x["art"]! == "werte")?["daten"]?["meldung"]}"); Sende("menue", "schliessen", new JsonObject()); Frage(); }
    }
    Directory.Delete(ordner, true);
}
