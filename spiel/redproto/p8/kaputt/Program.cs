// REDPROTO-8, Fehlerwege: Kern starten, ein paar Seiten aufrufen und alles ausgeben, was Spieler oder Protokoll erfahren.
using System.Text.Json.Nodes;
using MountainMaster.Kern;
var ordner = args[1];
try
{
    using var kern = new Spielkern(args[0], 1, null, ordner);
    var ant = new List<JsonObject>(); kern.Bruecke.AnOberflaeche += t => ant.Add(JsonNode.Parse(t)!.AsObject());
    kern.Starte();
    void S(string s, string a, JsonObject d) { ant.Clear(); kern.Bruecke.VonOberflaeche(Bruecke.Nachricht(s, a, d)); var w = ant.LastOrDefault(x => (string)x["art"]! == "werte")?["daten"]; Console.WriteLine($"  {s}/{a}: " + string.Join(" ", ant.Select(x => (string)x["art"]!)) + (w?["meldung"] is { } m ? " meldung=" + m : "")); foreach (var f in ant.Where(x => (string)x["art"]! == "fehler")) Console.WriteLine("    FEHLER " + f["daten"]?.ToJsonString()); if (s == "start" && a == "start_fragen") Console.WriteLine("    STARTSEITE " + w?.ToJsonString()); if (w?["zeilen"] is JsonArray z && a == "start_fragen") Console.WriteLine("    zeilen " + z.Count); }
    S("start", "start_fragen", new JsonObject());
    S("start", "neue_tour", new JsonObject()); S("ziel", "start_fragen", new JsonObject());
    S("start", "abenteuer", new JsonObject()); S("abenteuer", "start_fragen", new JsonObject());
    foreach (var m in kern.Bericht.Meldungen) Console.WriteLine("  BERICHT " + m.ToString());
    var p = kern.Bericht.GetType().GetProperties(); Console.WriteLine("  Berichtfelder " + string.Join(",", p.Select(x => x.Name)));
}
catch (Exception e) { Console.WriteLine("  ABSTURZ " + e.GetType().Name + " " + e.Message.Split('\n')[0]); }
