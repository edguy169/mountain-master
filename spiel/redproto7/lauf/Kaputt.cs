using System.Text.Json;
using System.Text.Json.Nodes;
using MountainMaster.Kern;

namespace Red5F;

/// <summary>Ein laufendes Spiel lädt eine beschädigte Datei. Danach muss es genau so dastehen wie vorher.</summary>
public static class Kaputt
{
    /// <summary>Jeder Wert der Datei bis zur vierten Ebene, je einmal durch Unsinn ersetzt.</summary>
    private static IEnumerable<List<object>> Wege(JsonNode n, int tiefe)
    {
        if (tiefe == 0) yield break;
        if (n is JsonObject o) foreach (var p in o.ToArray()) { if (p.Value is null) continue; yield return new() { p.Key }; foreach (var w in Wege(p.Value, tiefe - 1)) { w.Insert(0, p.Key); yield return w; } }
        if (n is JsonArray a && a.Count > 0) { int i = a.Count - 1; if (a[i] is not null) { yield return new() { i }; foreach (var w in Wege(a[i], tiefe - 1)) { w.Insert(0, i); yield return w; } } }
    }

    public static void Lauf(int sekunden)
    {
        var uhr = System.Diagnostics.Stopwatch.StartNew(); var ziele = new List<string>(); using (var k0 = Laeufe.Neu(1)) ziele = k0.Abenteuerliste.Select(x => x.Ziel).ToList();
        int versuche = 0, abgelehnt = 0, angenommen = 0, fremd = 0, veraendert = 0; var gemeldet = new Dictionary<string, int>(); var teile = new HashSet<string>();
        foreach (var (art, nr, wann) in new[] { ("knopf", 1, 12), ("knopf", 2, 40), ("expedition", 1, 8), ("expedition", 3, 30), ("szenen", 1, 3), ("abenteuer", 1, 15), ("abenteuer", 4, 25) })
        {
            int n = 0; bool fertig = false;
            void Halt(Spielkern k, string wo)
            {
                if (fertig || ++n < wann) return; fertig = true;
                var gut = JsonSerializer.Serialize(k.Speicherstand()); var basis = JsonNode.Parse(gut)!;
                var ziel = k; int hier = 0;
                foreach (var w in Wege(basis["stand"]!, 4).ToList())
                {
                    if (uhr.Elapsed.TotalSeconds > sekunden) break;
                    var kopie = basis.DeepClone(); JsonNode p = kopie["stand"]!; for (int i = 0; i + 1 < w.Count; i++) p = w[i] is string s ? p[s]! : p[(int)w[i]]!;
                    var alt = w[^1] is string ls ? p[ls] : p[(int)w[^1]];
                    JsonNode neu = alt switch { JsonObject => JsonValue.Create("kaputt"), JsonArray => JsonValue.Create(5), JsonValue v when v.GetValueKind() == JsonValueKind.Number => JsonValue.Create(-987654), JsonValue v when v.GetValueKind() == JsonValueKind.String => JsonValue.Create("zz_unbekannt"), _ => JsonValue.Create("kaputt") };
                    if (w[^1] is string l2) p[l2] = neu; else p[(int)w[^1]] = neu;
                    var pfad = string.Join("/", w.Select(x => x is int ? "#" : (string)x)); Spielstand st; try { st = JsonSerializer.Deserialize<Spielstand>(kopie.ToJsonString()); } catch { continue; }
                    versuche++; hier++; teile.Add((string)w[0]);
                    var vorher = JsonSerializer.Serialize(ziel.Speicherstand()); string fehler = null;
                    try { ziel.Uebernehme(st); angenommen++; ziel.Uebernehme(JsonSerializer.Deserialize<Spielstand>(gut)); continue; }
                    catch (SpielstandException) { abgelehnt++; }
                    catch (Exception e) { fremd++; fehler = $"andere Ausnahme {e.GetType().Name}: {Graph.Kurz(e.Message, 150)}"; }
                    string nachher; try { nachher = JsonSerializer.Serialize(ziel.Speicherstand()); } catch (Exception e) { nachher = "SPEICHERN GEHT NICHT " + e.GetType().Name + " " + Graph.Kurz(e.Message, 150); }
                    if (nachher != vorher || fehler != null)
                    {
                        veraendert += nachher != vorher ? 1 : 0;
                        int q = 0; while (q < Math.Min(vorher.Length, nachher.Length) && vorher[q] == nachher[q]) q++;
                        var key = (string)w[0] + " " + (fehler ?? ""); gemeldet[key] = gemeldet.GetValueOrDefault(key) + 1;
                        if (gemeldet[key] <= 2) Console.WriteLine($"{art} {nr} {wo}: kaputt an {pfad}: {fehler} {(nachher == vorher ? "" : "DANACH ANDERS: " + Graph.Kurz(vorher[Math.Max(0, q - 100)..Math.Min(vorher.Length, q + 60)], 170) + " <> " + Graph.Kurz(nachher[Math.Max(0, q - 30)..Math.Min(nachher.Length, q + 90)], 170))}");
                        try { ziel.Uebernehme(JsonSerializer.Deserialize<Spielstand>(gut)); }
                        catch (Exception e) { Console.WriteLine($"   danach lädt auch die gute Datei nicht mehr: {e.GetType().Name} {Graph.Kurz((e.InnerException ?? e).Message, 200)}"); ziel = Laeufe.Neu(3); ziel.Uebernehme(JsonSerializer.Deserialize<Spielstand>(gut)); }
                    }
                }
                Console.WriteLine($"-- {art} {nr} {wo}: {hier} beschädigte Dateien");
                throw new OperationCanceledException();
            }
            try
            {
                switch (art) { case "knopf": Laeufe.Knoepfe(nr, nr % 3, Halt); break; case "abenteuer": Laeufe.Abenteuer(nr, ziele[nr % ziele.Count], Halt); break; case "expedition": Laeufe.Expedition(nr, Halt); break; case "szenen": Laeufe.Szenen(nr, Halt); break; }
            }
            catch (OperationCanceledException) { }
            catch (Exception ex) { Console.WriteLine($"SPIEL {art} {nr}: {ex.GetType().Name} {Graph.Kurz(ex.Message, 200)}"); }
        }
        Console.WriteLine($"SUMME: {versuche} beschädigte Dateien, {abgelehnt} abgelehnt, {angenommen} trotzdem geladen, {fremd} andere Ausnahme, {veraendert} danach verändert. Teile: {string.Join(",", teile.OrderBy(x => x))}. {uhr.Elapsed.TotalSeconds:0} s");
        foreach (var (k, v) in gemeldet.OrderByDescending(x => x.Value)) Console.WriteLine($"  {v}x {Graph.Kurz(k, 200)}");
    }
}
