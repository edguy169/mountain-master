// Liste 5, Teil 3: die übrigen Auffangstellen gezielt auslösen. Läuft nur in der Kopie mit Zählmarken (fang.py), dort dürfen Dateien beschädigt werden.
// Aufruf in /tmp/kopie7: dotnet run -c Release --project spiel/red5/g/fang
using System.Net.Http;
using System.Text.Json.Nodes;
using MountainMaster.Kern;

string repo = Directory.GetCurrentDirectory();
if (!repo.StartsWith("/tmp/")) { Console.WriteLine("nur in der Kopie"); return; }
string ordner = Path.Combine(Path.GetTempPath(), "mm_red5g_fang"); if (Directory.Exists(ordner)) Directory.Delete(ordner, true); Directory.CreateDirectory(ordner);
var antworten = new List<JsonObject>();
Spielkern Neu() { var k = new Spielkern(repo, 7, null, ordner); k.Starte(); k.Bruecke.AnOberflaeche += t => antworten.Add(JsonNode.Parse(t)!.AsObject()); return k; }
FileStream Sperre(string p) => new(p, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);
string Meld(LadeBericht b) => b.Meldungen.Count == 0 ? "keine Meldung" : string.Join("; ", b.Meldungen.Take(2).Select(m => $"{m.Schwere} {m.Datei} {m.Text.Schluessel}"));
void Fall(string name, Func<string> f) { string e; try { e = f(); } catch (Exception x) { e = "ABSTURZ " + x.GetType().Name + " " + x.Message.Split('\n')[0] + " | " + string.Join(" < ", (x.StackTrace ?? "").Split('\n').Where(z => z.Contains("MountainMaster")).Take(5).Select(z => z.Trim().Split('(')[0].Replace("at MountainMaster.Kern.", ""))); } Console.WriteLine($"{name}\t{e}"); }
void Sende(Spielkern k, string p, string a, JsonObject? d = null) => k.Bruecke.VonOberflaeche(Bruecke.Nachricht(p, a, d ?? new JsonObject()));
string Bruecke_() => string.Join("; ", antworten.Where(m => (string)m["seite"]! == "bruecke").Select(m => (string)m["daten"]!["grund"]!).Take(2));

// ---- gesperrte Dateien des Spiels ----
foreach (var rel in new[] { "spiel/texte/en.json", "spiel/texte/berg.en.json", "daten/koerper.json", "massive/index.json" })
    Fall($"gesperrt {rel}", () => { using var s = Sperre(Path.Combine(repo, rel)); using var k = new Spielkern(repo, 7, null, ordner); return Meld(k.Starte()); });
var index = Path.Combine(repo, "massive", "index.json"); var altIndex = File.ReadAllBytes(index);
Fall("massive/index.json kein JSON", () => { File.WriteAllText(index, "{ kaputt"); using var k = new Spielkern(repo, 7, null, ordner); return Meld(k.Starte()); });
File.WriteAllBytes(index, altIndex);
// ---- Einstellungen ----
string ein = Path.Combine(ordner, "einstellungen.json");
Fall("einstellungen kein JSON", () => { File.WriteAllText(ein, "{ kaputt"); using var k = new Spielkern(repo, 7, null, ordner); return Meld(k.Starte()); });
Fall("einstellungen falscher Wert", () => { File.WriteAllText(ein, "{\"sprache\":\"xx\",\"einheiten\":5}"); using var k = new Spielkern(repo, 7, null, ordner); var b = k.Starte(); return $"{Meld(b)}; gilt {k.Einstellungen.Sprache}/{k.Einstellungen.Einheiten}"; });
Fall("einstellungen gesperrt", () => { using var s = Sperre(ein); using var k = new Spielkern(repo, 7, null, ordner); return Meld(k.Starte()); });
File.Delete(ein);
Fall("einstellungen nicht schreibbar", () => { Directory.CreateDirectory(ein); using var k = Neu(); antworten.Clear(); bool ok = k.Einstellungen.Speichere(); Directory.Delete(ein, true); return "Speichere gibt " + ok; });
Fall("einstellungen nicht schreibbar, im Menü gewechselt", () => { Directory.CreateDirectory(ein); try { using var k = Neu(); antworten.Clear(); Sende(k, MountainMaster.Kern.Seiten.Seitennamen.Einstellungen, "zeile_aendern", new JsonObject { ["zeile"] = "einheiten", ["richtung"] = 1 }); var m = antworten.LastOrDefault(x => (string)x["art"]! == "werte")?["daten"]; return $"jetzt {k.Einstellungen.Einheiten}, Meldung auf der Seite '{m?["meldung"]}', Protokoll {Meld(k.Bericht)}"; } finally { Directory.Delete(ein, true); } });
// ---- Brücke ----
Fall("Brücke kein JSON", () => { using var k = Neu(); antworten.Clear(); k.Bruecke.VonOberflaeche("kein json"); return Bruecke_(); });
// ---- Spielstand schreiben und lesen ----
string stand = Path.Combine(ordner, "spielstand.json");
void Tour(Spielkern k) { Sende(k, "start", "neue_tour"); Sende(k, "ziel", "zeile_aendern", new JsonObject { ["zeile"] = "tod", ["richtung"] = 1 }); Sende(k, "ziel", "weiter"); Sende(k, "team", "weiter"); Sende(k, "packliste", "los"); }
string Problem(Spielkern k) => k.SpielstandProblem?.Schluessel ?? "kein Problem gemeldet";
Fall("speichern: Ziel ist ein Ordner", () => { using var k = Neu(); Tour(k); File.Delete(stand); Directory.CreateDirectory(stand); bool ok = k.Speichere(); string r = $"{ok} {Problem(k)}"; Directory.Delete(stand, true); return r; });
Fall("laden: Datei gesperrt", () => { using var k = Neu(); Tour(k); k.Speichere(); using var s = Sperre(stand); bool ok = k.Lade(); return $"{ok} {Problem(k)}"; });
Fall("Start mit kaputtem Stand", () => { File.WriteAllText(stand, "{ kaputt"); using var k = Neu(); antworten.Clear(); Sende(k, "start", "start_fragen"); var m = antworten.LastOrDefault(x => (string)x["art"]! == "werte")?["daten"]; return $"kann_laden={m?["kann_laden"]} meldungen={m?["meldungen"]?.ToJsonString()}"; });
string spielstaende = Path.Combine(ordner, "spielstaende");
Fall("zweiter Stand kaputt: LadeStand", () => { File.Delete(stand); using var k = Neu(); Directory.CreateDirectory(spielstaende); File.WriteAllText(Path.Combine(spielstaende, "aaa.json"), "{\"version\":1,\"stand\":5}"); bool ok = k.LadeStand("aaa"); return $"{ok} {Problem(k)}; Liste: " + string.Join(",", k.Spielstaende.Select(x => $"{x.Kennung} lesbar={x.Lesbar}")); });
Fall("Stand ohne Angaben kaputt: KopiereStand", () => { using var k = Neu(); var r = k.KopiereStand("aaa"); return $"Kopie={(r is null ? "keine" : "ja")} {Problem(k)}"; });
Fall("Stand gesperrt: Liste", () => { using var s = Sperre(Path.Combine(spielstaende, "aaa.json")); using var k = Neu(); return string.Join(",", k.Spielstaende.Select(x => $"{x.Kennung} lesbar={x.Lesbar}")); });
Fall("Kopieren: Ordner gesperrt", () => { using var k = Neu(); Directory.Delete(spielstaende, true); Tour(k); k.Speichere(); var eins = k.Spielstaende.First().Kennung; File.WriteAllText(spielstaende, "x"); var r = k.KopiereStand(eins); string e = $"Kopie={(r is null ? "keine" : "ja")} {Problem(k)}"; File.Delete(spielstaende); return e; });
Fall("eigener Stand: Ziel ist ein Ordner", () => { File.Delete(stand); using var k = Neu(); k.NeuerSpielstand(); Tour(k); var kenn = k.Standkennung; if (kenn is null || kenn == "spielstand") return "Kennung " + kenn; var p = Path.Combine(spielstaende, kenn + ".json"); if (File.Exists(p)) File.Delete(p); Directory.CreateDirectory(p); bool ok = k.SpeichereStand(); Directory.Delete(p, true); return $"{ok} {Problem(k)}"; });
Fall("Versionsschritt wirft", () => { File.WriteAllText(stand, "{\"version\":1,\"stand\":{}}"); try { MountainMaster.Kern.SpielstandDatei.Laden(stand, new Dictionary<int, Func<JsonObject, JsonObject>> { [1] = o => throw new InvalidOperationException("probe") }, 2); return "geladen"; } catch (SpielstandException x) { return x.Text.Schluessel; } });
// ---- Teile, die in den drei Vorlagen fehlten ----
File.Delete(stand); if (Directory.Exists(spielstaende)) Directory.Delete(spielstaende, true);
using (var k = Neu())
{
    Tour(k); k.Speichere(); var gut = File.ReadAllText(stand);
    foreach (var teil in new[] { "lager", "linien", "beziehungen", "szenen", "szenen_lager", "marsch", "heimkehr", "teams", "expedition", "abenteuer" })
        foreach (var (was, wert) in new (string, string)[] { ("Text", "\"x\""), ("fremdes Objekt", "{\"x\":\"y\"}"), ("Liste in allem", "{\"alle\":\"x\",\"paare\":\"x\",\"linien\":\"x\",\"buch\":\"x\",\"leute\":\"x\",\"eigene\":\"x\"}") })
            Fall($"Teil {teil} = {was}", () => { File.WriteAllText(stand, gut); if (!k.Lade()) return "Vorlage " + Problem(k); var o = JsonNode.Parse(gut)!.AsObject(); o["stand"]![teil] = JsonNode.Parse(wert); File.WriteAllText(stand, o.ToJsonString()); bool ok = k.Lade(); return ok ? "geladen ohne Meldung" : Problem(k); });
}
// ---- Köpfe ----
Fall("Köpfe-Datei kaputt und nicht schreibbar", () => { var kopf = Path.Combine(ordner, "koepfe.json"); foreach (var n in new[] { "koepfe.json", "gesichter.json" }) File.WriteAllText(Path.Combine(ordner, n), "{ kaputt"); File.Delete(stand); using var k = Neu(); Sende(k, "start", "neue_tour"); k.Koepfe.Merke("a", "data:image/png;base64,AAAA"); foreach (var n in new[] { "koepfe", "gesichter" }) foreach (var f in Directory.GetFiles(ordner, n + "*")) Console.WriteLine("   Datei " + Path.GetFileName(f)); return "Anzahl " + k.Koepfe.Anzahl; });
// ---- Karte beschädigt ----
string karte = Path.Combine(repo, "massive", "massiv_09_yosemite");
if (new DirectoryInfo(Path.Combine(repo, "massive")).LinkTarget is not null) Console.WriteLine("massive ist noch eine Verknuepfung, Karten-Faelle fallen weg");
else foreach (var f in Directory.GetFiles(karte, "*", SearchOption.AllDirectories).GroupBy(x => Path.GetDirectoryName(x) == karte ? Path.GetFileName(x) : Path.GetDirectoryName(x)).Select(g => g.OrderBy(x => x).First()).OrderBy(x => x))
{
    var alt = File.ReadAllBytes(f);
    foreach (var (was, neu) in new (string, byte[]?)[] { ("fehlt", null), ("halb", alt[..(alt.Length / 2)]), ("kein JSON", "{ kaputt"u8.ToArray()), ("leeres Objekt", "{}"u8.ToArray()), ("Zahl statt Liste", "{\"felder\":5,\"routen\":5,\"orte\":5,\"waende\":5}"u8.ToArray()) })
        Fall($"Karte {Path.GetRelativePath(karte, f)} {was}", () => { if (neu is null) File.Delete(f); else File.WriteAllBytes(f, neu); try { using var k = Neu(); var b = k.Betrete("massiv_09_yosemite"); antworten.Clear(); Sende(k, "start", "neue_tour"); Sende(k, "ziel", "weiter"); Sende(k, "team", "weiter"); Sende(k, "packliste", "los"); for (int i = 0; i < 3; i++) Sende(k, "berg", "weiter"); var br = Bruecke_(); return Meld(b) + (br.Length > 0 && !br.Contains("nimmt keine") ? " | beim Spielen: " + br : ""); } finally { File.WriteAllBytes(f, alt); } });
}
// ---- Nachtrag: die acht noch fehlenden Stellen ----
Fall("Köpfe nicht schreibbar", () => { var d = Path.Combine(ordner, "koepfe_ziel"); Directory.CreateDirectory(Path.Combine(d, "koepfe.json.neu")); var s = MountainMaster.Kern.Seiten.Kopfspeicher.Lade(d); s.Merke("a", "data:image/jpeg;base64,AAAA"); s.Speichere(); return $"Anzahl {s.Anzahl}, Datei da: {File.Exists(Path.Combine(d, "koepfe.json"))}"; });
var karte2 = Path.Combine(repo, "massive", "massiv_09_yosemite");
void Berg(string name, Action vorher, Action nachher) => Fall(name, () => { vorher(); try { using var k = Neu(); var b = k.Betrete("massiv_09_yosemite"); return Meld(b); } finally { nachher(); } });
void MitInhalt(string name, string[] dateien, Func<byte[], byte[]> f) { var alt = dateien.Select(File.ReadAllBytes).ToArray(); Berg(name, () => { for (int i = 0; i < dateien.Length; i++) File.WriteAllBytes(dateien[i], f(alt[i])); }, () => { for (int i = 0; i < dateien.Length; i++) File.WriteAllBytes(dateien[i], alt[i]); }); }
byte[] Muell(byte[] a) { var x = (byte[])a.Clone(); for (int i = 8; i < x.Length; i += 3) x[i] ^= 0x5A; return x; }
MitInhalt("Wandnetze verfälscht", new[] { Path.Combine(karte2, "waende", "netze.mmw") }, Muell);
MitInhalt("Wandnetze halb", new[] { Path.Combine(karte2, "waende", "netze.mmw") }, a => a[..(a.Length / 2)]);
MitInhalt("Höhenkacheln halb", Directory.GetFiles(Path.Combine(karte2, "gelaende"), "*.mmk"), a => a[..(a.Length / 2)]);
MitInhalt("Höhenkacheln verfälscht", Directory.GetFiles(Path.Combine(karte2, "gelaende"), "*.mmk"), Muell);
MitInhalt("massiv.json falsche Form", new[] { Path.Combine(karte2, "massiv.json") }, a => { var j = JsonNode.Parse(a).AsObject(); j["pyramide"]["stufen"][0]["res"] = "x"; return System.Text.Encoding.UTF8.GetBytes(j.ToJsonString()); });
Fall("Kartendatei gesperrt", () => { using var s = Sperre(Path.Combine(karte2, "felder.mmf")); using var k = Neu(); var b = k.Betrete("massiv_09_yosemite"); return Meld(b); });
Fall("massive/index.json kaputt, dann Zielwahl", () => { File.WriteAllText(index, "{ kaputt"); try { using var k = Neu(); antworten.Clear(); Sende(k, "start", "neue_tour"); return Bruecke_() + " | " + string.Join(",", antworten.Select(x => (string)x["seite"])); } finally { File.WriteAllBytes(index, altIndex); } });
Fall("massive/index.json kaputt, Routenliste lesen", () => { using var k = Neu(); File.WriteAllText(index, "{ kaputt"); File.SetLastWriteTimeUtc(Path.Combine(repo, "massive", "massiv_09_yosemite", "routen.json"), DateTime.UtcNow); try { var r = new MountainMaster.Kern.Seiten.Spiel.Reiseziele(repo, k.Daten); return $"Gebiete {r.Gebiete.Count}, keine Meldung"; } finally { File.WriteAllBytes(index, altIndex); } });
var routenDatei = Path.Combine(karte2, "routen.json"); var altRouten = File.ReadAllBytes(routenDatei);
foreach (var (was, inhalt) in new[] { ("heil", null), ("kaputt", "{ kaputt"), ("leer", "{}"), ("fehlt", "WEG") })
    Fall($"Berg in der Tourauswahl, routen.json {was}", () => { if (inhalt is null) File.SetLastWriteTimeUtc(routenDatei, DateTime.UtcNow); else if (inhalt == "WEG") File.Delete(routenDatei); else File.WriteAllText(routenDatei, inhalt); try { using var k = Neu(); var r = new MountainMaster.Kern.Seiten.Spiel.Reiseziele(repo, k.Daten); var berge = r.Gebiete.SelectMany(g => g.Berge).SelectMany(b => b.Routen).Count(x => x.Id.Contains("EL_CAPITAN")); return $"Routen am El Capitan in der Auswahl {berge}; Start: {Meld(k.Bericht)}"; } finally { File.WriteAllBytes(routenDatei, altRouten); } });
var namenDatei = Path.Combine(repo, "daten", "namen.json"); var altNamen = File.ReadAllBytes(namenDatei);
Fall("Namen alle vergeben, neu würfeln", () => { var j = JsonNode.Parse(altNamen).AsObject(); foreach (var l in j["listen"].AsObject()) foreach (var g in l.Value.AsObject().ToList()) l.Value[g.Key] = g.Key == "n" ? new JsonArray("Meier") : new JsonArray("Peter", "Hans"); File.WriteAllText(namenDatei, j.ToJsonString()); try { using var k = Neu(); var z = new Zufall(1); int n0 = 0; try { for (; n0 < 30; n0++) MountainMaster.Kern.NeuerKletterer.Gewuerfelt(k.Anlage, k.Kartei, z, 1970).Fertig(k.Kartei, z); } catch (NamenAusgegangen) { } var n = new MountainMaster.Kern.NeuerKletterer(k.Anlage, k.Kartei, 1970); return $"{n0} Personen angelegt, neu würfeln gibt {n.WuerfleName(z)}, Name '{n.Vorname} {n.Nachname}'"; } finally { File.WriteAllBytes(namenDatei, altNamen); } });
// ---- Kartenprojekt beschädigt (MM_KARTEN zeigt auf eine Kopie) ----
string karten = Path.Combine(ordner, "karten"), quelle = Environment.GetEnvironmentVariable("MM_KARTEN")!;
Directory.CreateDirectory(Path.Combine(karten, "abenteuer_gobi"));
foreach (var f in Directory.GetFiles(Path.Combine(quelle, "abenteuer_gobi"))) File.Copy(f, Path.Combine(karten, "abenteuer_gobi", Path.GetFileName(f)));
File.Copy(Path.Combine(quelle, "index.json"), Path.Combine(karten, "index.json"));
Environment.SetEnvironmentVariable("MM_KARTEN", karten);
foreach (var (datei, inhalt) in new[] { ("zum_vergleich.txt", "nichts beschaedigt"), ("index.json", "{ kaputt"), ("abenteuer_gobi/karte.json", "{ kaputt"), ("abenteuer_gobi/karte.json", "{}"), ("abenteuer_gobi/route.json", "{}"), ("abenteuer_gobi/karte.json", "OHNE_LAENGE") })
    Fall($"Kartenprojekt {datei} = {inhalt}", () => { var p = Path.Combine(karten, datei); var alt = File.Exists(p) ? File.ReadAllBytes(p) : null; if (inhalt == "OHNE_LAENGE") { var j = JsonNode.Parse(alt).AsObject(); j.Remove("laenge_km"); File.WriteAllText(p, j.ToJsonString()); } else File.WriteAllText(p, inhalt); try { using var k = Neu(); antworten.Clear(); Sende(k, "start", "neue_tour"); Sende(k, "ziel", "zeile_aendern", new JsonObject { ["zeile"] = "art", ["richtung"] = 1 }); Sende(k, "ziel", "start_fragen"); var w = antworten.LastOrDefault(x => (string)x["art"]! == "werte")?["daten"]?["zeilen"]?.ToJsonString() ?? ""; var br = Bruecke_(); return Meld(k.Bericht) + $" | Abenteuer in der Liste: {k.Abenteuerliste.Count}" + (br.Length > 0 ? " | " + br : ""); } finally { if (alt is null) File.Delete(p); else File.WriteAllBytes(p, alt); } });
Environment.SetEnvironmentVariable("MM_KARTEN", quelle);
// ---- Dateiserver ----
var fehlt = new List<string>();
using (var d = new MountainMaster.Kern.Dateiserver(repo, null))
{
    d.Fehlt += x => fehlt.Add(x.Split('/').Last()); using var h = new HttpClient();
    Fall("Dateiserver: Datei fehlt", () => { var r = h.GetAsync(d.Adresse + "daten/gibt_es_nicht.json").Result; return $"{(int)r.StatusCode} gemeldet: {string.Join(",", fehlt)}"; });
    Fall("Dateiserver: Datei gesperrt", () => { fehlt.Clear(); using var s = Sperre(Path.Combine(repo, "daten/koerper.json")); var r = h.GetAsync(d.Adresse + "daten/koerper.json").Result; return $"{(int)r.StatusCode} gemeldet: {string.Join(",", fehlt)}"; });
    Fall("Dateiserver: Browser legt auf", () => { var c = new System.Net.Sockets.TcpClient("127.0.0.1", d.Port); var q = System.Text.Encoding.ASCII.GetBytes($"GET /{d.Schluessel}/daten/massivliste.json HTTP/1.1\r\n\r\n"); c.GetStream().Write(q); c.Client.LingerState = new(true, 0); c.Close(); Thread.Sleep(500); return "läuft weiter: " + (int)h.GetAsync(d.Adresse + "daten/koerper.json").Result.StatusCode; });
}
Directory.Delete(ordner, true);
