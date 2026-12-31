// Liste 5: ein kaputtes Abenteuer unter vielen. Läuft nur auf Kopien der Karten in /tmp, das Spiel und das Kartenprojekt bleiben unberührt.
// Aufruf im Projektordner: dotnet run -c Release --project spiel/red5/g/abent
using System.Text.Json.Nodes;
using MountainMaster.Kern;

string repo = Directory.GetCurrentDirectory(), quelle = Environment.GetEnvironmentVariable("MM_KARTEN");
string ordner = Path.Combine(Path.GetTempPath(), "mm_red5g_abent"), karten = Path.Combine(ordner, "karten");
if (Directory.Exists(ordner)) Directory.Delete(ordner, true); Directory.CreateDirectory(karten);
File.Copy(Path.Combine(quelle, "index.json"), Path.Combine(karten, "index.json"));
var alle = Directory.GetDirectories(quelle, "abenteuer_*").OrderBy(x => x, StringComparer.Ordinal).ToArray();
foreach (var a in alle) { var z = Path.Combine(karten, Path.GetFileName(a)); Directory.CreateDirectory(z); foreach (var f in Directory.GetFiles(a)) File.Copy(f, Path.Combine(z, Path.GetFileName(f))); }
Environment.SetEnvironmentVariable("MM_KARTEN", karten);
var antworten = new List<JsonObject>();
string speicher = ordner;
Spielkern Neu() { var k = new Spielkern(repo, 7, null, speicher); k.Starte(); k.Bruecke.AnOberflaeche += t => antworten.Add(JsonNode.Parse(t).AsObject()); return k; }
// 1: jede karte.json einzeln kaputt, startet das Spiel?
int tot = 0, n1 = 0;
foreach (var a in alle)
{
    var p = Path.Combine(karten, Path.GetFileName(a), "karte.json"); if (!File.Exists(p)) continue; var alt = File.ReadAllBytes(p); File.WriteAllText(p, "{ kaputt"); n1++;
    try { using var k = Neu(); Console.WriteLine($"{Path.GetFileName(a)}\tstartet, Abenteuer {k.Abenteuerliste.Count}"); }
    catch (Exception x) { tot++; Console.WriteLine($"{Path.GetFileName(a)}\tStart bricht ab: {x.GetType().Name}: {x.Message.Split('\n')[0]}"); }
    File.WriteAllBytes(p, alt);
}
Console.WriteLine($"Start abgebrochen bei {tot} von {n1}");
// 2: route.json ohne Inhalt, was passiert nach der Wahl?
foreach (var fall in new[] { "zum Vergleich heil", "route.json leer", "gelaende.mma fehlt" })
{
    var ziel = Path.Combine(karten, "abenteuer_gobi"); var r = Path.Combine(ziel, "route.json"); var g = Path.Combine(ziel, "gelaende.mma"); var ar = File.ReadAllBytes(r); var ag = File.ReadAllBytes(g);
    if (fall == "route.json leer") File.WriteAllText(r, "{}"); if (fall == "gelaende.mma fehlt") File.Delete(g); Console.WriteLine(fall);
{
    speicher = Path.Combine(ordner, "stand " + fall); Directory.CreateDirectory(speicher);
    using var k = Neu();
    void Sende(string p, string a, JsonObject d = null) { antworten.Clear(); k.Bruecke.VonOberflaeche(Bruecke.Nachricht(p, a, d ?? new JsonObject())); Console.WriteLine($"  {p}/{a} {d?.ToJsonString()} -> " + (antworten.Count == 0 ? "keine Antwort" : string.Join(", ", antworten.Select(m => (string)m["seite"] + ":" + (string)m["art"] + ((string)m["seite"] == "bruecke" ? " [" + (string)m["daten"]["grund"] + "]" : (string)m["daten"]?["titel"] is { } tt ? " '" + tt + "'" : ""))))); }
    Sende("start", "neue_tour"); Sende("ziel", "zeile_aendern", new JsonObject { ["zeile"] = "art", ["richtung"] = 1 });
    var werte = antworten.LastOrDefault(x => (string)x["art"] == "werte")?["daten"];
    for (int i = 0; i < 25 && !((string)werte?["titel"] + werte?.ToJsonString()).Contains("Gobi"); i++) { Sende("ziel", "zeile_aendern", new JsonObject { ["zeile"] = "gebiet", ["richtung"] = 1 }); werte = antworten.LastOrDefault(x => (string)x["art"] == "werte")?["daten"] ?? werte; if (antworten.Any(x => (string)x["seite"] == "bruecke")) break; }
    Console.WriteLine("  auf dem Schirm steht noch: " + (string)werte?["titel"] + " | " + werte?["zeilen"]?.AsArray().FirstOrDefault(z => (string)z["id"] == "gebiet")?.ToJsonString());
    Sende("ziel", "weiter"); Sende("team", "weiter"); Sende("packliste", "los");
    var wahl = typeof(Spielkern); Console.WriteLine("  gestartet: " + (k.Abenteuer is null ? "kein Abenteuer" : "Abenteuer " + k.Abenteuer.GetType().Name) + " | " + string.Join(" ", antworten.Select(m => m["daten"]?.ToJsonString()).Select(s => s?[..Math.Min(250, s.Length)])));
    foreach (var m in antworten.Where(x => (string)x["daten"]?["seite"] == "rueckfrage" || k.Abenteuer is null)) Console.WriteLine("  Rueckfrage: " + m.ToJsonString(new System.Text.Json.JsonSerializerOptions { Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping }));
    antworten.Clear(); k.Bruecke.VonOberflaeche(Bruecke.Nachricht("seite", "bereit", new JsonObject()));
    File.WriteAllBytes(r, ar); File.WriteAllBytes(g, ag);
}
}
Directory.Delete(ordner, true);
