// REDPROTO-8: spielt das Spiel über die Brücke wie die Oberfläche und schreibt jeden gezeigten Text mit. Ändert nichts am Spiel.
// Aufruf: lauf <repo> <sprache en|de> <einheiten meter|fuss> <saat> <klicks> <art tour|expedition|abenteuer|kindheit|alles> <ausgabe.tsv>
using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Entscheiden;

// namen <repo> <Liste ordner<TAB>name>: die englischen Ortsnamen, wie das Spiel sie bildet
if (args[0] == "namen") { using var k0 = new Spielkern(args[1], 1, null, Path.Combine(Path.GetTempPath(), "mm_redp8_namen")); k0.Starte(); foreach (var z in File.ReadLines(args[2])) { var t = z.Split('\t'); Console.WriteLine(z + "\t" + k0.Bergnamen.Ort(t[0], t[1], true)); } return; }
var (repo, sprache, einheiten, saat, klicks, art, aus) = (args[0], args[1], args[2], long.Parse(args[3]), int.Parse(args[4]), args[5], args[6]);
string ordner = Path.Combine(Path.GetTempPath(), $"mm_redp8_{sprache}_{einheiten}_{saat}_{art}_{Environment.ProcessId}");
if (Directory.Exists(ordner)) Directory.Delete(ordner, true);
Directory.CreateDirectory(ordner);
File.WriteAllText(Path.Combine(ordner, "einstellungen.json"), $"{{\"version\":1,\"sprache\":\"{sprache}\",\"einheiten\":\"{einheiten}\"}}");
using var kern = new Spielkern(repo, saat, null, ordner);
kern.Starte();
var antworten = new List<JsonObject>();
kern.Bruecke.AnOberflaeche += t => antworten.Add(JsonNode.Parse(t)!.AsObject());
var r = new Random((int)saat * 7919 + 17);
using var w = new StreamWriter(aus);
var gemeldet = new HashSet<object>(ReferenceEqualityComparer.Instance);
var gelesenK = new Dictionary<object, int>(); int zuletztZahl = 0, notWarte = 0;
string seite = "start"; JsonObject werte = new(); int schritt = 0, fehler = 0, neue = 0;
var besucht = new Dictionary<string, int>();

void Schreibe(string p, string art, JsonNode? n, string pfad)
{
    if (n is JsonObject o) foreach (var (k, v) in o) { if (k is "bild" or "schluessel" or "gesicht" or "jacke" or "pulli" or "hutton") continue; Schreibe(p, art, v, pfad + "." + k); }
    else if (n is JsonArray a) for (int i = 0; i < a.Count; i++) Schreibe(p, art, a[i], pfad + "[" + i + "]");
    else if (n is JsonValue x && x.TryGetValue(out string? s) && s.Length > 0 && !s.StartsWith("data:"))
        w.WriteLine($"{schritt}\t{p}\t{art}\t{pfad}\t{s.Replace("\\", "\\\\").Replace("\n", "\\n").Replace("\t", " ")}");
}
string letzteSchilder = "";
bool Sende(string p, string a, JsonObject d)
{
    antworten.Clear();
    try { kern.Bruecke.VonOberflaeche(Bruecke.Nachricht(p, a, d)); }
    catch (Exception e) { w.WriteLine($"{schritt}\t{p}\t{a}\t!ABSTURZ\t{e.GetType().Name} {e.Message.Replace('\n', ' ')}"); return false; }
    foreach (var m in antworten)
    {
        string ms = (string)m["seite"]!, ma = (string)m["art"]!;
        if (ma == "texte") continue;
        if (ms == "bruecke") { fehler++; w.WriteLine($"{schritt}\t{p}\t{a}\t!FEHLER\t{m["daten"]?["grund"]} {d.ToJsonString()}"); return false; }
        Schreibe(ms, ma, m["daten"], "");
        // Nummern auf den Lagerschildern am Berg gegen die Lager der Expedition (G_SCHILD=1)
        if (Environment.GetEnvironmentVariable("G_SCHILD") == "1" && m["daten"] is JsonObject md && md["schilder"] is JsonArray sa)
        {
            var camps = sa.OfType<JsonObject>().Where(o => o["art"]?.ToString() == "lager" && System.Text.RegularExpressions.Regex.IsMatch(o["name"]!.ToString(), "^Camp [0-9]+$")).Select(o => (Name: o["name"]!.ToString(), Feld: (int?)o["feld"] ?? -1)).ToArray();
            var z = string.Join(",", camps.Select(c => c.Name));
            if (camps.Length > 0 && z != letzteSchilder)
            {
                letzteSchilder = z;
                var x = kern.Expedition;
                w.WriteLine($"{schritt}\t!SCHILD\tSchilder={string.Join(",", camps.Select(c => c.Name + "@" + c.Feld))}\tExpeditionslager={(x is null ? "keine" : string.Join("/", x.Lager.Select((l, i) => i + "@" + l.Feld)))}\tLagerbuch={string.Join("/", kern.Lagerbuch.Alle.Where(l => !l.Weg && l.Zelte.Count > 0).Select(l => l.Nr + "@" + l.Feld + ":" + l.Besitzer))}");
            }
        }
    }
    return true;
}
void Frage()
{
    antworten.Clear();
    if (!Sende(seite, "start_fragen", new JsonObject())) return;
    var m = antworten.LastOrDefault(x => (string)x["art"]! == "werte");
    werte = m?["daten"]?.AsObject() ?? new JsonObject();
}
IEnumerable<JsonObject> Alle(JsonNode? n)
{
    if (n is JsonObject o) { yield return o; foreach (var (_, v) in o) foreach (var x in Alle(v)) yield return x; }
    else if (n is JsonArray a) foreach (var v in a) foreach (var x in Alle(v)) yield return x;
}
List<string> Ids(JsonNode? n) => Alle(n).Where(o => o["id"] is JsonValue v && v.TryGetValue(out string? _)).Select(o => (string)o["id"]!).ToList();
T Eins<T>(IReadOnlyList<T> l) => l[r.Next(l.Count)];

// Wie gern etwas gedrückt wird. Alles, was nicht hier steht, hat 2.
int Gewicht(string p, string a) => a switch
{
    "beenden" or "speichern" or "laden" or "karriere" or "kindheit" or "name_schreiben" or "achtzehn" => 0,
    "start_fragen" => 0,
    "weiter" when p is "abenteuer" => 30,
    "weiter" or "los" => 14,
    "zurueck" or "schliessen" => p is "menue" or "blatt" or "profil" or "einstellungen" or "frage" or "morgen" or "gegend" or "rueckfrage" or "rollen" ? 8 : 1,
    "menue" => p is "menue" ? 0 : 1,
    "einstellungen" => 0,
    "wahl" or "antwort" or "jetzt" => 30,
    "vorspulen" => 14,
    "neue_tour" => 20,
    "gewuerfelt" => 3,
    "team_dazu" or "aus_vorlage" or "neu" or "absagen" or "neu_packen" => 1,
    "zeile_aendern" => p == "ziel" ? 24 : 4,
    "seite" => 3,
    _ => 2,
};

Frage();
// Was der Bildschirm gerade über diesen Menschen sagt: sein Eintrag in den Listen und jeder Satz mit seinem Namen
string Person(int nr)
{
    var name = kern.Kartei.Finde(nr)?.Vorname ?? "?";
    var eintrag = Alle(werte).Where(o => o["name"] is JsonValue v && v.TryGetValue(out string n) && n == name).Select(o => (string)(o["text"]?.ToString() ?? "")).Where(x => x.Length > 0);
    var saetze = Alle(werte).SelectMany(o => o.Select(kv => kv.Value)).OfType<JsonValue>().Select(v => v.TryGetValue(out string t) ? t : null).Where(t => t != null && t.Length > name.Length + 8 && t.Contains(name));
    var kk = kern.Koerper(nr); var leiden = string.Join(",", kk.Leiden.Select(l => $"{l.Art}:{l.Stufe}")); return $"Name {name}; Nr {nr}; Leiden [{leiden}] Energie {kk.Energie:0}; Zustand in der Liste: {string.Join("/", eintrag.Distinct())}; Sätze mit Namen: {string.Join(" | ", saetze.Distinct().Take(6))}";
}
// Gezielt in eine Expedition mit eigenen Lagern, wie es die Prüfungen des Spiels tun (GeheLos)
void Expedition()
{
    seite = "start"; Sende("start", "neue_tour", new JsonObject()); seite = "ziel"; Frage();
    string Zeile(string id) => werte["zeilen"] is JsonArray za ? (string)za.FirstOrDefault(x => (string)x!["id"]! == id)?["wert"] : null;
    int gebiete = r.Next(1, 30); for (int i = 0; i < gebiete; i++) { Sende("ziel", "zeile_aendern", new JsonObject { ["zeile"] = "gebiet", ["richtung"] = 1 }); } Frage();
    for (int i = r.Next(12); i > 0; i--) Sende("ziel", "zeile_aendern", new JsonObject { ["zeile"] = "monat", ["richtung"] = 1 });
    Frage(); for (int i = 0; i < 8 && Zeile("stil") is not ("On our own" or "Auf eigene Faust"); i++) { Sende("ziel", "zeile_aendern", new JsonObject { ["zeile"] = "stil", ["richtung"] = 1 }); Frage(); }
    Sende("ziel", "weiter", new JsonObject()); for (int i = r.Next(2, 7); i > 0; i--) Sende("team", "gewuerfelt", new JsonObject());
    Sende("team", "weiter", new JsonObject()); Sende("packliste", "los", new JsonObject());
    var z = antworten.LastOrDefault(x => (string)x["art"]! == "zeige"); seite = z is null ? "packliste" : (string)z["daten"]!["seite"]!; Frage();
    w.WriteLine($"{schritt}\t!EXPEDITION\t{kern.Expedition is not null}\t{seite}\t{Zeile("stil")}");
}
// Gezielt in ein Abenteuer: Ziel-Seite, Zeile "art" weiter, Ziel und Monat wechseln, Team, Vorräte, los
void Abenteuer()
{
    seite = "start"; Sende("start", "neue_tour", new JsonObject()); seite = "ziel"; Frage();
    if (werte["abenteuer"]?.ToString() != "true") { Sende("ziel", "zeile_aendern", new JsonObject { ["zeile"] = "art", ["richtung"] = 1 }); Frage(); }
    for (int i = r.Next(14); i > 0; i--) { Sende("ziel", "zeile_aendern", new JsonObject { ["zeile"] = "ziel", ["richtung"] = 1 }); } Frage();
    if (werte["zeilen"] is JsonArray za) foreach (var id in za.Select(x => (string)x!["id"]!).Where(x => x != "art").ToArray()) for (int i = r.Next(3); i > 0; i--) Sende("ziel", "zeile_aendern", new JsonObject { ["zeile"] = id, ["richtung"] = 1 });
    Frage(); Sende("ziel", "weiter", new JsonObject()); var z = antworten.LastOrDefault(x => (string)x["art"]! == "zeige"); seite = z is null ? "ziel" : (string)z["daten"]!["seite"]!; Frage();
}
void Tour()
{
    seite = "start"; Sende("start", "neue_tour", new JsonObject()); seite = "ziel"; Frage();
    foreach (var id in new[] { "berg", "jahr", "monat", "route", "stil" }) for (int i = r.Next(5); i > 0; i--) Sende("ziel", "zeile_aendern", new JsonObject { ["zeile"] = id, ["richtung"] = 1 });
    Frage(); Sende("ziel", "weiter", new JsonObject()); seite = "team"; Frage(); for (int i = r.Next(1, 4); i > 0; i--) Sende("team", "aus_vorlage", new JsonObject());
    Sende("team", "weiter", new JsonObject()); seite = "packliste"; Frage(); Sende("packliste", "los", new JsonObject());
    var z = antworten.LastOrDefault(x => (string)x["art"]! == "zeige"); seite = z is null ? "packliste" : (string)z["daten"]!["seite"]!; Frage();
}
void Kindheit()
{
    seite = "start"; Sende("start", "karriere", new JsonObject()); Sende("karriere", r.Next(5) == 0 ? "achtzehn" : "kindheit", new JsonObject());
    var z = antworten.LastOrDefault(x => (string)x["art"]! == "zeige"); seite = z is null ? "start" : (string)z["daten"]!["seite"]!; Frage();
}
// G_ABBRUCH=1: Expedition beginnen, abbrechen wie der Knopf "Call it off" (SpielwerteExpedition: x.BrichAb()) und den Bericht zeigen
if (Environment.GetEnvironmentVariable("G_ABBRUCH") == "1") { schritt = 1; Expedition(); kern.Expedition?.BrichAb(); seite = "bericht"; Frage(); return; }
for (schritt = 1; schritt <= klicks; schritt++)
{
    besucht[seite] = besucht.GetValueOrDefault(seite) + 1;
    var s = kern.Bruecke.Seiten.SingleOrDefault(x => x.Name == seite);
    if (s is null) break;
    var wahlen = s.Auswahlen.Select(a => (a, g: Gewicht(seite, a.Art))).Where(x => x.g > 0).ToList();
    if (wahlen.Count == 0) { seite = "start"; Frage(); continue; }
    int summe = wahlen.Sum(x => x.g), z = r.Next(summe); var auswahl = wahlen[0].a;
    foreach (var x in wahlen) { if (z < x.g) { auswahl = x.a; break; } z -= x.g; }
    var d = new JsonObject();
    var ids = Ids(werte);
    foreach (var a in auswahl.Angaben)
    {
        d[a.Name] = a.Name switch
        {
            "richtung" => r.Next(2) == 0 ? -1 : 1,
            "zeile" => werte["zeilen"] is JsonArray zz && zz.Count > 0 ? (string)zz[r.Next(zz.Count)]!["id"]! : "berg",
            "id" when auswahl.Art == "seite" && werte["leiste"]?["seiten"] is JsonArray sa && sa.Count > 0 => (string)sa[r.Next(sa.Count)]!["id"]!,
            "id" when auswahl.Art == "sonst" && werte["sonst"] is not null && Ids(werte["sonst"]).Count > 0 => Eins(Ids(werte["sonst"])),
            "id" => ids.Count > 0 ? Eins(ids) : "",
            "gegend" => werte["gegenden"] is JsonArray g && g.Count > 0 ? (string)g[r.Next(g.Count)]!["id"]! : "",
            "berg" => "",
            "wie" => Eins(seite == "abenteuer" ? new[] { "tag", "ereignis" } : new[] { "tag", "woche", "ereignis" }),
            "nr" or "gruppe" or "knopf" or "team" or "teil" or "von" or "nach" or "tragtiere" => r.Next(0, a.Name is "nr" && seite is "packliste" or "proviant" ? 8 : 4),
            "frau" or "nah" => r.Next(2) == 0,
            "feld" => r.Next(0, 4000),
            _ => r.Next(3),
        };
    }
    // Das Ziel: oft dorthin stellen, wo die gewünschte Art steht
    if (art == "expedition" && (schritt == 1 || kern.Expedition is not { } le || le.Stand != MountainMaster.Kern.Leiten.Expeditionsstand.Laeuft) && schritt % 50 == 1) { Expedition(); continue; }
    if (art == "expedition" && auswahl.Art is "neue_tour") continue;
    if (art == "abenteuer" && (schritt == 1 || (seite is "start" or "ziel" or "bericht") && kern.Abenteuer is null && r.Next(3) == 0 || schritt % 250 == 1)) { Abenteuer(); continue; }
    if (art == "abenteuer" && auswahl.Art is "neue_tour") continue;
    if (art == "tour" && (schritt == 1 || seite is "start" or "ziel" or "bericht" || kern.Bergtour is null && r.Next(20) == 0)) { Tour(); continue; }
    if (art == "tour" && auswahl.Art is "neue_tour") continue;
    if (art == "kindheit" && (schritt == 1 || seite == "start")) { Kindheit(); continue; }
    if (art == "kindheit" && (auswahl.Art is "beenden" || auswahl.Art is "neue_tour" && seite != "bericht")) continue;
    if (!Sende(seite, auswahl.Art, d)) { Frage(); continue; }
    if (antworten.Any(x => (string)x["seite"]! == "lehre" && x["daten"]?["wartet"]?.ToString() == "true")) { Sende("lehre", "gedreht", new JsonObject()); }
    var zeige = antworten.LastOrDefault(x => (string)x["art"]! == "zeige");
    if (zeige is not null) { seite = (string)zeige["daten"]!["seite"]!; Frage(); }
    else if (antworten.LastOrDefault(x => (string)x["art"]! == "werte") is { } m2) werte = m2["daten"]!.AsObject();
    else Frage();
    // Jede Uhrzeit, die in einem Ereignis am Berg steht: liegt sie außerhalb eines Tages?
    if (Environment.GetEnvironmentVariable("G_UHR") == "1" && kern.Expedition is { } ex) foreach (var e in ex.Ereignisse) if (e.Kennung.StartsWith("berg.umkehrzeit") && gemeldet.Add(e)) w.WriteLine($"{schritt}\t!UHR\t{e.Kennung}\t{e.Uhr}\t{(e.Werte is { } vv && vv.Count > 0 ? vv[0] : "")}");
    if (Environment.GetEnvironmentVariable("G_AB") is { } ab && schritt >= int.Parse(ab.Split('-')[0]) && schritt <= int.Parse(ab.Split('-')[1]) && kern.Bergtour is { } bt)
    {
        foreach (var e in bt.Ereignisse) if (gemeldet.Add(e)) w.WriteLine($"{schritt}\t!EREIGNIS\t{e.Kennung}\t{e.Tag:yyyy-MM-dd}\t{e.Uhr:0.00} werte={string.Join(",", e.Werte)}");
        foreach (var g in bt.Gruppen) w.WriteLine($"{schritt}\t!GRUPPE\tjetzt={g.Jetzt:yyyy-MM-dd HH:mm}\tumkehr={g.Umkehrzeit:yyyy-MM-dd HH:mm}\tauf={!g.Abwaerts}");
    }
    // Meldungen der Körper in der Expedition: Was steht danach auf dem Bildschirm?
    if (Environment.GetEnvironmentVariable("G_KOERPER") == "1" && kern.Expedition is { } x2)
        foreach (var m in x2.Meldungen.Skip(gelesenK.GetValueOrDefault(x2)).ToArray())
        {
            bool ich = x2.Leute.Count > 0 && m.Kletterer == kern.Lagerszenen?.Erzaehler.Spieler;
            var szene = kern.Lagerszenen?.Tagebuch.Count > 0 ? string.Join(" ", kern.Lagerszenen.Tagebuch[^1].Jetzt.Select(kern.Lagerszenen.Erzaehler.Text)) : "";
            w.WriteLine($"{schritt}\t!KOERPER\t{(ich ? "ich" : "anderer")}\t{m.Was} {m.Zustand} {m.Stufe}\tSeite {seite}; Zustand oben: {werte["leiste"]?["zustand"]?["text"]}; letzte Lagerszene: {szene}\t{Person(m.Kletterer)}");
        }
    if (kern.Expedition is { } x4) gelesenK[x4] = x4.Meldungen.Count;
    if (Environment.GetEnvironmentVariable("G_KOERPER") == "1" && kern.Expedition is { } x3 && x3.Heute.DayNumber != zuletztZahl) { zuletztZahl = x3.Heute.DayNumber; w.WriteLine($"{schritt}\t!ZAHL\t{x3.Meldungen.Count}\t{x3.Ereignisse.Count}\tda={x3.Leute.Count(l => l.Da)}\t{x3.Heute}\t{seite}\t{x3.Stand}"); }
    if (Environment.GetEnvironmentVariable("G_HOCH") == "1" && seite == "bericht" && kern.Expedition is { } x5 && x5.Gipfel.Count == 0 && gemeldet.Add(x5))
    {
        var um = kern.Lagerszenen?.Tagebuch.SelectMany(t => t.Jetzt).Where(q => q.Kennung.StartsWith("berg.umkehr") && q.Kennung != "berg.umkehrzeit_ausgemacht").Select(q => q.Kennung).Distinct().ToArray() ?? Array.Empty<string>();
        var zeile = Alle(werte).FirstOrDefault(o => o["name"]?.ToString() is "Highest point" or "Höchster Punkt");
        w.WriteLine($"{schritt}\t!HOCH\tAnzeige={zeile?["wert"]}\tLager={string.Join("/", x5.Lager.Select(l => Math.Round(l.Hoehe)))}\tnaechstes={x5.NaechstesLager}\tZiel={x5.Berg.GetType().Name}\tumkehr-Sätze={string.Join(",", um)}");
    }
    // Dauer im Expeditionsbericht gegen Kalender und Tageszähler (G_DAUER=1)
    if (Environment.GetEnvironmentVariable("G_DAUER") == "1" && seite == "bericht" && kern.Expedition is { } x6 && gemeldet.Add(x6))
    {
        var zd = Alle(werte).FirstOrDefault(o => o["name"]?.ToString() is "Time" or "Dauer");
        w.WriteLine($"{schritt}\t!DAUER\tAnzeige={zd?["wert"]}\tTagNr={x6.TagNr}\tBeginn={x6.Beginn:yyyy-MM-dd}\tHeute={x6.Heute:yyyy-MM-dd}\tFrist={x6.Frist}\tStand={x6.Stand}");
    }
    if (Environment.GetEnvironmentVariable("G_ESSEN") == "1" && seite == "berg" && kern.Szenen?.Tour.Gruppen.Count > 0 && werte["essen"]?.ToString() is { Length: > 0 } es)
    {
        var le2 = kern.Szenen.Tour.Gruppen[0].Lebende.Select(l => l.Rationen).ToArray();
        if (le2.Length > 1 && le2.Max() - le2.Min() >= 1) w.WriteLine($"{schritt}\t!ESSEN\tAnzeige={es}\tRationen={string.Join("/", le2.Select(x => x.ToString("0.0")))}");
    }
    // Wie die 3D-Ansicht: öffnen und einzelne Felder anklicken (G_FELD=1)
    if (Environment.GetEnvironmentVariable("G_FELD") == "1" && schritt % 15 == 0 && seite is "ziel" or "route" or "linie" or "berg" or "expedition" or "planung")
    {
        antworten.Clear(); Sende("berg3d", "offen", new JsonObject { ["seite"] = seite, ["ordner"] = "", ["stand"] = "" });
        var felder = antworten.SelectMany(m => Alle(m["daten"])).SelectMany(o => o.Where(kv => kv.Key is "feld" or "felder").Select(kv => kv.Value)).SelectMany(v => v is JsonArray fa ? fa.ToArray() : new[] { v }).OfType<JsonValue>().Select(v => v.TryGetValue(out double f) ? (int)f : -1).Where(f => f >= 0).Distinct().ToList();
        for (int i = 0; i < 25 && felder.Count > 0; i++) Sende("berg3d", "feld", new JsonObject { ["seite"] = seite, ["feld"] = Eins(felder) + r.Next(-2, 3) });
    }
    if (Environment.GetEnvironmentVariable("G_SCHILD") == "1" && schritt % 25 == 0 && kern.Expedition is { Stand: MountainMaster.Kern.Leiten.Expeditionsstand.Laeuft } xs)
    {
        var buch = kern.Lagerbuch.Alle.Where(l => !l.Weg).ToArray();
        if (buch.Length > 0)
        {
            antworten.Clear(); Sende("berg3d", "offen", new JsonObject { ["seite"] = seite, ["ordner"] = "", ["stand"] = "" });
            var sch = antworten.SelectMany(m => Alle(m["daten"])).Where(o => o["art"]?.ToString() is "lager" or "depot" && o["wichtig"]?.ToString() == "true").Select(o => o["name"] + "@" + o["feld"]).Distinct();
            var lampe = antworten.SelectMany(m => Alle(m["daten"])).Select(o => o["lampe"]?.ToString()).FirstOrDefault(v => v != null);
            w.WriteLine($"{schritt}\t!LAGER\tseite={seite}\tlampe={lampe}\tich={kern.Szenen?.Tour.Gruppen.Count}\tSchilder={string.Join(",", sch)}\tBuch={string.Join("/", buch.Select(l => l.Nr + "@" + l.Feld + ":" + l.Zelte.Count))}\tExpLager={string.Join("/", xs.Lager.Select((l, i) => i + "@" + l.Feld))}");
        }
    }
    // Jedes Ereignis, das wirklich passiert (G_E=1), für Liste 2
    if (Environment.GetEnvironmentVariable("G_E") == "1")
    {
        if (kern.Bergtour is { } t7) foreach (var e in t7.Ereignisse) if (gemeldet.Add(e)) w.WriteLine($"{schritt}\t!E\ttour\t{e.Kennung}");
        if (kern.Expedition is { } x7) foreach (var e in x7.Ereignisse) if (gemeldet.Add(e)) w.WriteLine($"{schritt}\t!E\texpedition\t{e.Kennung}");
        if (kern.Abenteuer is { } a7) foreach (var e in a7.Ereignisse) if (gemeldet.Add(e)) w.WriteLine($"{schritt}\t!E\tabenteuer\t{e.Kennung}");
    }
    // G_NOT=partner: mitten in jeder Tour eine Notlage herstellen (kern.tests Rettung/Notprobe)
    if (Environment.GetEnvironmentVariable("G_NOT") is { } notart && kern.Bergtour is { } nt && seite == "berg" && !gemeldet.Contains(nt)) { if (++notWarte >= 3) { gemeldet.Add(nt); notWarte = 0; try { var tp = System.Reflection.Assembly.LoadFrom(Path.Combine(args[0], "spiel/kern.tests/bin/Release/net10.0/MountainMaster.Tests.dll")).GetType("MountainMaster.Tests.Rettung.Notprobe"); var arten = notart.Split(','); var was = arten[r.Next(arten.Length)]; w.WriteLine($"{schritt}\t!NOT\t{was}\t{tp.GetMethod("Tu").Invoke(null, new object[] { kern, was })}"); Sende(seite, "start_fragen", new JsonObject()); if (antworten.LastOrDefault(x => (string)x["art"]! == "werte") is { } mn) werte = mn["daten"]!.AsObject(); } catch (Exception exn) { w.WriteLine($"{schritt}\t!NOTFEHLER\t{exn.InnerException?.Message ?? exn.Message}"); } } }
    if (werte["relief"]?["schluessel"] is JsonValue rs && r.Next(10) == 0) Sende("relief", "holen", new JsonObject { ["schluessel"] = (string)rs! });
}
Console.WriteLine($"{sprache} {einheiten} saat {saat}: {schritt - 1} Klicks, {fehler} abgelehnt, Seiten {string.Join(" ", besucht.OrderBy(x => x.Key).Select(x => x.Key + ":" + x.Value))}");
kern.Dispose();
try { Directory.Delete(ordner, true); } catch { }
