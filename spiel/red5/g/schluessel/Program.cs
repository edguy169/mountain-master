// Liste 5, Teil 4: in einer KOPIE unter /tmp jeden Eintrag der oberen Ebene einzeln weglassen: merkt es jemand? Das Spiel selbst bleibt unverändert.
// Aufruf im Ordner des Projekts: dotnet run -c Release --project spiel/red5/g/schluessel -- <ausgabe.tsv> <teil> <von wie vielen>
using System.Text.Json.Nodes;
using MountainMaster.Kern;

string repo = Directory.GetCurrentDirectory(), aus = args[0];
string kopie = Path.Combine(Path.GetTempPath(), "mm_red5g_dat_" + Environment.ProcessId);
var dateien = new List<string>();
foreach (var teil in new[] { "daten", Path.Combine("spiel", "texte") })
    foreach (var f in Directory.GetFiles(Path.Combine(repo, teil), "*", SearchOption.AllDirectories))
    {
        var rel = Path.GetRelativePath(repo, f); var ziel = Path.Combine(kopie, rel); Directory.CreateDirectory(Path.GetDirectoryName(ziel)!); File.Copy(f, ziel);
        if (f.EndsWith(".json")) dateien.Add(rel);
    }
dateien.Sort(StringComparer.Ordinal);
Directory.CreateSymbolicLink(Path.Combine(kopie, "massive"), Path.Combine(repo, "massive"));   // nur gelesen
string nutzer = Path.Combine(kopie, "nutzer"); Directory.CreateDirectory(nutzer);
using var w = new StreamWriter(aus) { AutoFlush = true };

string Spielen(Spielkern kern)
{
    var fehler = new List<string>(); var antworten = new List<JsonObject>(); string seite = "start";
    kern.Bruecke.AnOberflaeche += t => antworten.Add(JsonNode.Parse(t)!.AsObject());
    void S(string p, string a, JsonObject? d = null)
    {
        antworten.Clear(); kern.Bruecke.VonOberflaeche(Bruecke.Nachricht(p, a, d ?? new JsonObject()));
        foreach (var m in antworten)
        {
            if ((string)m["seite"]! == "bruecke") { var g = (string)m["daten"]!["grund"]!; if (!g.Contains("nimmt keine") && !g.Contains("Angabe")) fehler.Add(g); }
            if ((string)m["art"]! == "zeige") seite = (string)m["daten"]!["seite"]!;
        }
    }
    foreach (var (abenteuer, stil, gebiete) in new[] { (false, 0, 0), (false, 2, 2), (true, 0, 0) })
    {
        S("start", "neue_tour"); if (seite == "rueckfrage") S("rueckfrage", "ja"); seite = "ziel"; S("ziel", "start_fragen");
        for (int i = 0; i < gebiete; i++) S("ziel", "zeile_aendern", new JsonObject { ["zeile"] = "gebiet", ["richtung"] = 1 });
        if (abenteuer) S("ziel", "zeile_aendern", new JsonObject { ["zeile"] = "art", ["richtung"] = 1 });
        for (int i = 0; i < stil; i++) S("ziel", "zeile_aendern", new JsonObject { ["zeile"] = "stil", ["richtung"] = 1 });
        S("ziel", "weiter"); S("team", "gewuerfelt"); S("team", "weiter"); S("packliste", "los"); if (seite == "rueckfrage") S("rueckfrage", "ja");
        for (int i = 0; i < 6 && fehler.Count == 0; i++) { S(seite, "start_fragen"); S(seite, "weiter", seite is "expedition" or "abenteuer" && kern.Bergtour is null ? new JsonObject { ["wie"] = "tag" } : null); }
        if (fehler.Count > 0) break;
    }
    return fehler.Count == 0 ? "spielt" : "Fehler beim Spielen: " + fehler[0].Replace('\n', ' ');
}

void Lauf(string datei, string was)
{
    string erg;
    try
    {
        using var kern = new Spielkern(kopie, 7, null, nutzer); var b = kern.Starte();
        var f = b.Meldungen.Where(m => m.Schwere.ToString() == "Fehler").Select(m => m.Datei + " " + m.Text.Schluessel).ToList();
        string spiel;
        try { spiel = Spielen(kern); } catch (Exception e) { spiel = "ABSTURZ " + e.GetType().Name + " " + e.Message.Replace('\n', ' '); }
        var h = b.Meldungen.Where(m => m.Schwere.ToString() != "Fehler" && m.Datei.Contains(Path.GetFileName(datei))).Select(m => m.Text.Schluessel).FirstOrDefault();
        erg = (f.Count > 0 ? "beim Start gemeldet: " + f[0] : h is not null ? "beim Start Hinweis: " + h : "KEINE Meldung beim Start") + "\t" + spiel;
    }
    catch (Exception e) { erg = "ABSTURZ beim Start: " + e.GetType().Name + " " + e.Message.Replace('\n', ' '); }
    foreach (var g in Directory.GetFiles(nutzer, "*", SearchOption.AllDirectories)) File.Delete(g);
    w.WriteLine($"{datei}\t{was}\t{erg}");
}
int nr = int.Parse(args[1]), von = int.Parse(args[2]);
var karriere = new System.Text.RegularExpressions.Regex("karriere|kindheit|familie|heirat|kinder|beziehung|geld|lebens|lohn|privat|saisonarbeit|umziehen|weiterziehen|ruhm|hall_of|mentor|kennen|verein|organis|planung|ruhiger|bekannte|neuerungen|einladung|einlagern|absagen|altern|partner|mitkommen|markt|nach_erlebnis|personen_gesch|leute|fern|bedeutung|lebenstraum|startansehen|frauen");
var faelle = new List<(string Datei, string Schluessel)>();
foreach (var d in dateien.Where(d => d.StartsWith("daten") && !karriere.IsMatch(Path.GetFileName(d)) && Path.GetFileName(d) != "routen.json"))
    if (JsonNode.Parse(File.ReadAllText(Path.Combine(kopie, d))) is JsonObject o) foreach (var k in o) if (k.Value is not JsonValue v || !v.TryGetValue<string>(out _)) faelle.Add((d, k.Key));
var uhr = System.Diagnostics.Stopwatch.StartNew(); int n = 0;
for (int i = nr; i < faelle.Count; i += von)
{
    if (uhr.Elapsed.TotalMinutes > 17) { w.WriteLine($"ABGEBROCHEN bei Fall {i} von {faelle.Count}"); break; }
    var (d, k) = faelle[i]; var p = Path.Combine(kopie, d); var alt = File.ReadAllBytes(p);
    var o = (JsonObject)JsonNode.Parse(File.ReadAllText(p))!; o.Remove(k); File.WriteAllText(p, o.ToJsonString());
    Lauf(d, k); File.WriteAllBytes(p, alt); n++;
}
Console.WriteLine($"{n} von {faelle.Count} Faellen in diesem Teil, {uhr.Elapsed.TotalSeconds:0} s");
Directory.Delete(Path.Combine(kopie, "massive"));
Directory.Delete(kopie, true);
