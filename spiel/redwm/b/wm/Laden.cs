// Prüfer 4: Läuft eine gespeicherte und neu geladene Welt genauso weiter? Vergleich des ganzen Spielstands.
using System.Text.Json.Nodes;
using MountainMaster.Kern.Karriere;
using MountainMaster.Tests.Karriere;
public static class Laden
{
    public static void Zeige(int leute, long saat, int erst, int dann)
    {
        var (a, _) = Gleich.Welt(Art.Spieler, leute, saat);
        var (b, _) = Gleich.Welt(Art.Spieler, leute, saat);
        Gleich.Bis(a, new DateOnly(erst, 5, 15)); Gleich.Bis(b, new DateOnly(erst, 5, 15));
        Console.WriteLine($"Saat {saat}: vor dem Speichern beide gleich: {Weltprobe.Stand(a) == Weltprobe.Stand(b)}");
        b = Weltprobe.NachDemLaden(b);
        Vergleiche("direkt nach dem Laden", a, b);
        foreach (int j in new[] { 1, dann })
        {
            Gleich.Bis(a, new DateOnly(erst + j, 5, 15)); Gleich.Bis(b, new DateOnly(erst + j, 5, 15));
            Vergleiche($"{j} Jahre weiter", a, b);
        }
    }
    static void Vergleiche(string wann, Karrierewelt a, Karrierewelt b)
    {
        var x = JsonNode.Parse(Weltprobe.Stand(a))!.AsObject(); var y = JsonNode.Parse(Weltprobe.Stand(b))!.AsObject();
        var anders = new List<string>();
        void Lauf(JsonNode? p, JsonNode? q, string pfad, int tiefe)
        {
            if (p?.ToJsonString() == q?.ToJsonString()) return;
            if (tiefe < 3 && p is JsonObject o && q is JsonObject r) { foreach (var n in o.Select(e => e.Key).Union(r.Select(e => e.Key))) Lauf(o[n], r[n], pfad + "/" + n, tiefe + 1); return; }
            string s = p?.ToJsonString() ?? "fehlt", t = q?.ToJsonString() ?? "fehlt"; int i = 0; while (i < Math.Min(s.Length, t.Length) && s[i] == t[i]) i++;
            anders.Add($"{pfad} (Länge {s.Length}/{t.Length}) ab Zeichen {i}: ohne Laden …{s.Substring(Math.Max(0, i - 40), Math.Min(100, s.Length - Math.Max(0, i - 40)))} | geladen …{t.Substring(Math.Max(0, i - 40), Math.Min(100, t.Length - Math.Max(0, i - 40)))}");
        }
        Lauf(x, y, "", 0);
        Console.WriteLine($"  {wann}: {(anders.Count == 0 ? "gleich" : anders.Count + " Teile verschieden")}");
        foreach (var z in anders.Take(8)) Console.WriteLine("    " + z);
    }
}
