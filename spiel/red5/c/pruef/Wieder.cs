using System.Text.Json;
using System.Text.Json.Nodes;
using MountainMaster.Kern;

namespace Red5;

/// <summary>Tour 1: einer stirbt am Berg. Danach dieselbe Route noch einmal: taucht er auf?</summary>
public static class Wieder
{
    public static void Lauf(int ab, int zahl, bool allein = false)
    {
        var st = typeof(Koerperregeln).GetMethod("Stirbt", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
        var art = st.GetParameters()[1].ParameterType;
        int mitTotem = 0, gefunden = 0, rot = 0; var uhr = System.Diagnostics.Stopwatch.StartNew();
        for (int nr = ab; nr < ab + zahl && gefunden < 3 && uhr.Elapsed.TotalSeconds < 1000; nr++)
        {
            using var t = new Zwilling(nr, false); int tot = -1, tour = 1, wahlen = 0; bool gesehen = false, gelegt = false;
            try
            {
                string Z(string n) => t.Zustand[n]?.ToJsonString().Trim('"');
                t.Aufbau = () =>
                {
                    t.Klick("gegend"); t.Klick("nehmen", ("gegend", "massiv_07_matterhorn"), ("berg", ""));
                    for (int i = 0; i < 6 && Z("Stil") != (allein ? "4" : "3"); i++) t.Klick("zeile_aendern", ("zeile", "stil"), ("richtung", 1));
                    t.Klick("weiter"); if (!allein) t.Klick("team_wuerfeln");
                };
                t.Nach = z =>
                {
                    if (z.Kern.Bergtour is not { Fertig: false } bt || z.Seitenname != "berg" || !(z.Spur.LastOrDefault().Klick ?? "").StartsWith("berg/wahl")) return;
                    if (tour == 1 && tot < 0 && ++wahlen >= 6)
                    {
                        var opfer = bt.Gruppen.SelectMany(g => g.Leute).Where(m => m.Lebt && m.Spieler == allein).ToArray(); if (opfer.Length == 0) return;
                        var m = opfer[0]; st.Invoke(null, new object[] { m.Koerper, Enum.GetValues(art).GetValue(1), bt.Meldungen }); tot = m.Nummer;
                    }
                };
                t.Spiele();
                var stand = JsonNode.Parse(JsonSerializer.Serialize(t.Kern.Speicherstand()))["stand"];
                var liste = stand["notfall"]?["tote"]?.AsArray();
                if (tot < 0 || liste is null || !liste.Any(x => x["nr"].GetValue<int>() == tot)) continue;
                mitTotem++; var t0 = t.Kern.Verschollene.Alle.First(x => x.Nummer == tot);
                // Ein Vermisster (niemand sah ihn sterben): denselben Stand herstellen, den das Spiel dafür schreibt
                foreach (var (name, wert) in new (string, object)[] { ("Bekannt", false), ("GefundenAm", null) }) typeof(MountainMaster.Kern.Notfall.ToterAmBerg).GetProperty(name).SetValue(t0, wert);
                var rec = JsonNode.Parse(JsonSerializer.Serialize(t.Kern.Speicherstand()))["stand"]["notfall"]["tote"].AsArray().First(x => x["nr"].GetValue<int>() == tot);
                tour = 2; t.OhneNeu = true;
                t.Aufbau = () => { if (allein) for (int i = 0; i < 6 && Z("Stil") != "4"; i++) t.Klick("zeile_aendern", ("zeile", "stil"), ("richtung", 1)); t.Klick("weiter"); if (!allein) t.Klick("team_wuerfeln"); Console.WriteLine($"Saat {nr}: zweite Tour, neue Figuren {string.Join(",", t.Kern.Kartei.Alle.Select(k => k.Nummer))}, Toter gespeichert als {tot}: {rec["ja"]}"); };
                t.Nach = z =>
                {
                    if (gesehen) return;
                    if (!gelegt && z.Kern.Bergtour is { Fertig: false } b2 && z.Seitenname == "berg" && b2.Gruppen.Count > 0)
                    {   // Er liegt ein Stück voraus auf dem Weg, damit die Gruppe sicher an ihm vorbeikommt
                        var g = b2.Gruppen[0]; var feld = g.Weg.Stellen[Math.Min(g.Stelle + 2, g.Weg.Stellen.Count - 1)].Glieder[^1].Feld;
                        var tt = z.Kern.Verschollene.Alle.FirstOrDefault(x => x.Nummer == tot); if (tt is not null) { typeof(MountainMaster.Kern.Notfall.ToterAmBerg).GetProperty("Feld").SetValue(tt, feld); rec = JsonNode.Parse(JsonSerializer.Serialize(z.Kern.Speicherstand()))["stand"]["notfall"]["tote"].AsArray().First(x => x["nr"].GetValue<int>() == tot); gelegt = true; }
                        return;
                    }
                    var s = JsonNode.Parse(JsonSerializer.Serialize(z.Kern.Speicherstand()))["stand"]["notfall"]?["tote"]?.AsArray().FirstOrDefault(x => x["nr"].GetValue<int>() == tot);
                    if (s is not null && s.ToJsonString() != rec.ToJsonString())
                    {
                        gesehen = true; gefunden++;
                        Console.WriteLine($"Saat {nr}: gefunden. Figur {tot}, in der Kartei: {z.Kern.Kartei.Finde(tot) is not null}, Seite {z.Seitenname}, vorher {rec["tag"]}, jetzt {s.ToJsonString()}");
                        var werte = z.Zustand?.ToJsonString() ?? ""; 
                    }
                };
                t.Spiele();
                Console.WriteLine($"     gelegt={gelegt} gesehen={gesehen} jetzt={JsonNode.Parse(JsonSerializer.Serialize(t.Kern.Speicherstand()))["stand"]["notfall"]?["tote"]?.AsArray().FirstOrDefault(x => x["nr"].GetValue<int>() == tot)?.ToJsonString()}");
                if (gesehen) foreach (var satz in t.Spur.Select(x => x.Stand).SelectMany(x => System.Text.RegularExpressions.Regex.Matches(x, "\"[^\"]*(?:tot|Tot|Leiche|liegt|liegen)[^\"]*\"").Select(m => m.Value)).Distinct().Take(8)) Console.WriteLine("     Text: " + satz);
            }
            catch (Exception e) { rot++; Console.WriteLine($"ROT Saat {nr} Tour {tour} Toter {tot}: {e.GetType().Name} {(e.Message.Length > 300 ? e.Message[..300] : e.Message)} @ {e.StackTrace?.Split('\n').FirstOrDefault(z => z.Contains("MountainMaster.Kern."))?.Trim()}\n     {string.Join(" ", t.Spur.TakeLast(4).Select(s => s.Klick))}"); }
        }
        Console.WriteLine($"{zahl} Saaten, {mitTotem} mit liegengebliebenem Toten, {gefunden} wiedergefunden, {rot} mit Fehler, {uhr.Elapsed.TotalSeconds:0} s");
    }
}
