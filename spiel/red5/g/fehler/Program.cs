// Liste 5, Teil 1: kaputte Spielstände. Aufruf im Ordner des Projekts: dotnet run -c Release --project spiel/red5/g/fehler -- <ausgabe.tsv>
using System.Text.Json.Nodes;
using MountainMaster.Kern;

string repo = Directory.GetCurrentDirectory(), aus = args[0];
string ordner = Path.Combine(Path.GetTempPath(), "mm_red5g_fehler_" + Environment.ProcessId);
Directory.CreateDirectory(ordner);
File.WriteAllText(Path.Combine(ordner, "einstellungen.json"), "{\"version\":1,\"sprache\":\"de\",\"einheiten\":\"meter\"}");
var antworten = new List<JsonObject>();
Spielkern kern = null!;
void Frisch()
{
    kern?.Dispose(); File.Delete(Path.Combine(ordner, "spielstand.json"));
    kern = new Spielkern(repo, 7, null, ordner); kern.Starte(); kern.Bruecke.AnOberflaeche += t => antworten.Add(JsonNode.Parse(t)!.AsObject());
}
Frisch();
string seite = "start"; var fehler = new List<string>();
void Sende(string p, string a, JsonObject? d = null)
{
    antworten.Clear(); kern.Bruecke.VonOberflaeche(Bruecke.Nachricht(p, a, d ?? new JsonObject()));
    foreach (var m in antworten)
    {
        if ((string)m["seite"]! == "bruecke") fehler.Add((string)m["daten"]!["grund"]!);
        if ((string)m["art"]! == "zeige") seite = (string)m["daten"]!["seite"]!;
    }
}
string pfad = Path.Combine(ordner, "spielstand.json");
var vorlagen = new List<(string Name, string Json, string Seite)>();
void Merke(string name)
{
    if (!kern.Speichere()) { Console.WriteLine($"{name}: speichern ging nicht {kern.SpielstandProblem}"); return; }
    var j = File.ReadAllText(pfad); vorlagen.Add((name, j, (string?)JsonNode.Parse(j)!["stand"]!["seite"] ?? ""));
    Console.WriteLine($"{name}: Seite {seite}, Teile {string.Join(" ", JsonNode.Parse(j)!["stand"]!.AsObject().Select(k => k.Key))}");
}
void Weiter() => Sende(seite, "weiter", seite is "expedition" or "abenteuer" && kern.Bergtour is null ? new JsonObject { ["wie"] = "tag" } : null);
void Neu(bool abenteuer, int stil, int gebiete = 0)
{
    Frisch(); fehler.Clear();
    seite = "start"; Sende("start", "neue_tour"); if (seite == "rueckfrage") Sende("rueckfrage", "ja"); seite = "ziel"; Sende("ziel", "start_fragen");
    for (int i = 0; i < gebiete; i++) Sende("ziel", "zeile_aendern", new JsonObject { ["zeile"] = "gebiet", ["richtung"] = 1 });
    if (abenteuer) Sende("ziel", "zeile_aendern", new JsonObject { ["zeile"] = "art", ["richtung"] = 1 });
    Sende("ziel", "zeile_aendern", new JsonObject { ["zeile"] = "tod", ["richtung"] = 1 });   // freies Speichern und Laden
    for (int i = 0; i < stil; i++) Sende("ziel", "zeile_aendern", new JsonObject { ["zeile"] = "stil", ["richtung"] = 1 });
    Sende("ziel", "weiter"); for (int i = 0; i < 3; i++) Sende("team", "gewuerfelt");
    Sende("team", "weiter"); Sende("packliste", "los"); if (seite == "rueckfrage") Sende("rueckfrage", "ja");
}
Neu(false, 0); for (int i = 0; i < 6; i++) Weiter(); Merke("tour");
for (int s = 1; s < 7 && kern.Expedition is null; s++) Neu(false, s, 2);      // Everest, Stil so oft weiter, bis es eine Expedition ist
for (int i = 0; i < 6; i++) Weiter(); Merke(kern.Expedition is null ? "keine_expedition" : "expedition");
Neu(true, 0); for (int i = 0; i < 4; i++) Weiter(); Merke("abenteuer");

using var w = new StreamWriter(aus) { AutoFlush = true };
int nr = 0;
void Fall(string vorlage, string was, string inhalt)
{
    nr++; fehler.Clear();
    // laufender Stand davor: die unbeschädigte Vorlage
    var (_, gut, gs) = vorlagen.First(v => v.Name == vorlage);
    File.WriteAllText(pfad, gut);
    string Stand() { if (!kern.Speichere(mitKoepfen: false)) return "nicht speicherbar: " + kern.SpielstandProblem; var o = JsonNode.Parse(File.ReadAllText(pfad))!; return o["stand"]!.ToJsonString() + o["wuerfel"]?.ToJsonString(); }
    string erg;
    try
    {
        if (!kern.Lade()) { w.WriteLine($"{nr}\t{vorlage}\t{was}\tVORLAGE LAEDT NICHT {kern.SpielstandProblem?.Schluessel}"); return; }
        string vorher = Stand();
        File.WriteAllText(pfad, inhalt);
        if (!kern.Lade())
        {
            var p = kern.SpielstandProblem;
            string nachher = Stand();
            erg = (p is null ? "STILL abgelehnt" : "gemeldet " + p.Schluessel) + (nachher == vorher ? "" : "\tSTAND VERÄNDERT");
        }
        else
        {
            seite = gs; fehler.Clear(); Sende(seite, "start_fragen");
            string nachher = Stand();
            bool gleich = nachher == vorher;
            for (int i = 0; i < 3 && fehler.Count == 0; i++) { Weiter(); fehler.RemoveAll(f => f.Contains("nimmt keine Auswahl") || f.Contains("Angabe")); }
            erg = "geladen" + (gleich ? "\tgleich" : "\tanders") + (fehler.Count > 0 ? "\tDANACH FEHLER " + fehler[0] : "");
        }
    }
    catch (Exception e) { erg = "ABSTURZ " + e.GetType().Name + " " + e.Message.Replace('\n', ' ').Replace('\t', ' '); }
    w.WriteLine($"{nr}\t{vorlage}\t{was}\t{erg}");
}
string Mit(string gut, Action<JsonObject> f) { var o = JsonNode.Parse(gut)!.AsObject(); f(o); return o.ToJsonString(); }
(string, Func<JsonNode?>)[] ersatz = { ("Zahl", () => 5), ("Text", () => "x"), ("leere Liste", () => new JsonArray()), ("leeres Objekt", () => new JsonObject()), ("null", () => null) };
var t = vorlagen[0];
Fall(t.Name, "Datei leer", ""); Fall(t.Name, "Datei halb", t.Json[..(t.Json.Length / 2)]); Fall(t.Name, "kein JSON", "hallo"); Fall(t.Name, "Liste statt Objekt", "[1]");
Fall(t.Name, "Eintrag doppelt", "{\"version\":1,\"version\":1}"); Fall(t.Name, "ohne version", Mit(t.Json, o => o.Remove("version"))); Fall(t.Name, "version 999", Mit(t.Json, o => o["version"] = 999));
foreach (var (name, json, _) in vorlagen)
{
    foreach (var k in new[] { "stand", "wuerfel", "art", "angaben" })
    {
        Fall(name, $"{k} fehlt", Mit(json, o => o.Remove(k)));
        foreach (var (en, e) in ersatz) Fall(name, $"{k} = {en}", Mit(json, o => o[k] = e()));
    }
    foreach (var (k, v) in JsonNode.Parse(json)!["stand"]!.AsObject())
    {
        Fall(name, $"{k} fehlt", Mit(json, o => o["stand"]!.AsObject().Remove(k)));
        foreach (var (en, e) in ersatz) Fall(name, $"{k} = {en}", Mit(json, o => o["stand"]![k] = e()));
        if (v is JsonObject vo) foreach (var (c, _) in vo.Take(30).ToArray())
        {
            Fall(name, $"{k}.{c} fehlt", Mit(json, o => o["stand"]![k]!.AsObject().Remove(c)));
            Fall(name, $"{k}.{c} = Text", Mit(json, o => o["stand"]![k]![c] = "x"));
        }
    }
}
Console.WriteLine($"{nr} Faelle");
Directory.Delete(ordner, true);
