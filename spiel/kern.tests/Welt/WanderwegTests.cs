using System.Text.Json;
using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Linien;
using MountainMaster.Kern.Welt;
using MountainMaster.Tests.Bewegung;

namespace MountainMaster.Tests.Welt;

/// <summary>Auf einem eingetragenen Weg geht man, man klettert nicht (FIX-13 Teil E, Funde 22 und 76).</summary>
public static class WanderwegTests
{
    /// <summary>Diese Stücke nennen selbst Drahtseile oder Ketten, sie behalten ihre Schwierigkeit (wie in verfahren/wanderwege.py).</summary>
    private static readonly System.Text.RegularExpressions.Regex Seil = new(@"drahtseil|stahlseil|fixseil|fixed rope|\bketten?\b|klettersteig|versichert|\bleitern?\b|ferrata|attrezzata", System.Text.RegularExpressions.RegexOptions.IgnoreCase);

    [Pruefung]
    public static void Auf_keiner_Karte_klettert_man_auf_einem_Weg()
    {
        int wege = 0, karten = 0; var falsch = new List<string>();
        foreach (string d in new[] { Path.Combine(Ort.Wurzel(), "massive"), Path.Combine(Ort.Wurzel(), "..", "mountain-master-maps") }.Where(Directory.Exists).SelectMany(x => Directory.GetDirectories(x, "massiv_*")).Where(x => File.Exists(Path.Combine(x, "routen.json"))).OrderBy(x => x, StringComparer.Ordinal))
        {
            using var kopf = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(d, "felder.json"))); int n = kopf.RootElement.GetProperty("n").GetInt32(); karten++;
            byte[] alles = kopf.RootElement.TryGetProperty("datei", out var dt) ? Packung.FelderAus(File.ReadAllBytes(Path.Combine(d, dt.GetString()!)), kopf.RootElement)! : File.ReadAllBytes(Path.Combine(d, "felder.bin"));
            byte[] Spalte(string name) { int von = kopf.RootElement.GetProperty("spalten").EnumerateArray().First(c => c.GetProperty("name").GetString() == name).GetProperty("von").GetInt32(); return alles[von..(von + n)]; }
            byte[] fels = Spalte("fels"), eis = Spalte("eis");
            using var routen = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(d, "routen.json")));
            foreach (var r in routen.RootElement.EnumerateArray())
            {
                var felder = r.GetProperty("felder").EnumerateArray().Select(x => x.GetInt32()).ToArray(); if (felder.Length == 0) continue;
                foreach (var a in r.GetProperty("abschnitte").EnumerateArray())
                {
                    int Z(string was) => a.TryGetProperty(was, out var z) && z.ValueKind == JsonValueKind.Number ? z.GetInt32() : 0;
                    if (a.GetProperty("baustein").GetString() != "Weg und Geröll" || a.TryGetProperty("abseilen", out var ab) && ab.ValueKind == JsonValueKind.True || Seil.IsMatch(a.GetProperty("name").GetString()!)) continue;
                    wege++; int erlaubt = Math.Max(2, Math.Max(Z("fels"), Z("eis")));
                    for (int i = Math.Max(0, Z("felder_von")); i <= Z("felder_bis"); i++) if (Math.Max(fels[felder[i]], eis[felder[i]]) > erlaubt) falsch.Add($"{Path.GetFileName(d)}: {r.GetProperty("name").GetString()}, {a.GetProperty("name").GetString()}, Feld {felder[i]}");
                }
            }
        }
        Console.WriteLine($"       {karten} Karten, {wege} Wegabschnitte"); Ist.Wahr(falsch.Count == 0, $"{falsch.Count} Kletterfelder auf Wegen: " + string.Join(" / ", falsch.Take(10)));
    }

    [Pruefung]
    public static void Einen_Wanderweg_traut_sich_jeder_zu()
    {
        foreach (var (gegend, route) in new[] { ("massiv_66_snowdonia", "Llanberis Path"), ("massiv_60_ben_nevis_und_glencoe", "Mountain Track"), ("massiv_16_wetterstein_und_karwendel", "Durch das Reintal") })
        {
            var w = BewegungHilfe.Welt(gegend, 1963, 1); var g = w.Gelaende; var p = new Linienplaner(w, BewegungHilfe.Regeln, new Linienregeln(JahrTests.Daten["linien"]), new Linienbuch(g)); var r = g.Routen.First(x => x.Felder.Length > 1 && x.Name.StartsWith(route));
            foreach (var zug in new[] { Zug.Keiner, Zug.Pessimistisch })
                foreach (string stufe in new[] { "szene", "bild" })
                {
                    var karte = new EigeneKarte(g.Berg, "wanderer|" + zug, w.Szene); var kopf = new Plankopf(new Blick(1, 1, 3, 5, zug));
                    if (stufe == "bild") w.Lernen.Fernglas(karte, kopf.Blick, r.Felder[0], 1, true);
                    var m = p.Beurteile(Kern.Linien.Linie.Aus(r), karte, kopf); Ist.Gleich(Zutrauen.Schafft, m.Zutrauen, $"{route}, {zug}, {stufe}, schwerste Stelle {m.Schwerste:0.0}"); Ist.Wahr(m.Schwerste < 3, $"{route}: nirgends Klettern ({m.Schwerste:0.0})");
                }
        }
    }

    /// <summary>Ein Spielstand von unterwegs, und seitdem läuft die Route auf der Karte ein Stück anders: Sie stehen nach dem Laden am selben Ort und kommen an. So war es bei jeder Route, die FIX-13 E verlegt hat.</summary>
    [Pruefung]
    public static void Ein_alter_Spielstand_laedt_auch_wenn_die_Route_jetzt_anders_laeuft()
    {
        using var k = MountainMaster.Tests.AndereTeams.TeamHilfe.Kern(1975, 5); var tag = MountainMaster.Tests.AndereTeams.TeamHilfe.GuterTag(k, new DateOnly(1975, 7, 1)); MountainMaster.Tests.AndereTeams.TeamHilfe.Spieler(k, MountainMaster.Tests.AndereTeams.TeamHilfe.Mittellegi, tag, 4, 7, Kern.Entscheiden.Spielweise.Ueberspringen, MountainMaster.Tests.AndereTeams.TeamHilfe.Neutral);
        var t = k.Bergtour!; while (t.Gruppen[0].Stelle < 3 && t.Schritt()) { } var g = t.Gruppen[0]; Ist.Wahr(g.Stelle >= 3, "sie sind unterwegs"); int feld = g.Feld; var wann = g.Jetzt;
        var alt = JsonNode.Parse(JsonSerializer.Serialize(k.Speicherstand()))!.AsObject(); var x = alt.First(p => p.Value is JsonObject q && q.ContainsKey("bergtour")).Value!["bergtour"]!["gruppen"]![0]!.AsObject();
        // Früher hatte die Linie am Anfang fünf Stellen mehr
        x["stelle"] = x["stelle"]!.GetValue<int>() + 5; for (int w = 0; w < 3; w++) { x["schlafplatz"]![w] = "-----" + x["schlafplatz"]![w]!.GetValue<string>(); var h = x["plan"]![w]!["h"]!.AsArray(); for (int i = 0; i < 5; i++) { h.Insert(0, 99.0); x["plan"]![w]!["e"]!.AsArray().Insert(0, x["plan"]![w]!["e"]![0]!.DeepClone()); } }
        using var neu = MountainMaster.Tests.AndereTeams.TeamHilfe.Kern(1975, 6); neu.Uebernehme(JsonSerializer.Deserialize<Spielstand>(alt.ToJsonString())!); var m = neu.Bergtour!.Gruppen[0];
        Ist.Gleich(feld, m.Feld, "sie stehen, wo sie waren"); Ist.Gleich(wann, m.Jetzt, "zur selben Zeit"); neu.Bergtour.Spielweise = Kern.Entscheiden.Spielweise.Ueberspringen; neu.Bergtour.Laufe();
        Ist.Wahr(neu.Bergtour.Gruppen.All(y => y.Stand != Kern.Entscheiden.Gruppenstand.Unterwegs), "die Tour geht zu Ende");
    }
}
