using System.Diagnostics;
using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;

namespace Redwm;
public static partial class Befehle
{
    public static void Weitere(string[] args)
    {
        if (args[0] == "gleich") Gleich(int.Parse(args[1]), int.Parse(args[2]), int.Parse(args[3]), int.Parse(args[4]));
        else if (!Mehr(args)) Console.WriteLine("unbekannt");
    }

    public static string Json(Spielkern k) => k.Speicherstand().Stand.ToJsonString();

    public static List<string> JsonUnterschiede(JsonNode a, JsonNode b, int hoechstens = 6)
    {
        var aus = new List<string>();
        void Geh(JsonNode x, JsonNode y, string weg)
        {
            if (aus.Count >= hoechstens) return;
            if (x is JsonObject xo && y is JsonObject yo)
            {
                foreach (var (k, v) in xo) { if (!yo.ContainsKey(k)) aus.Add($"{weg}.{k} fehlt danach ({Graph.Kurz(v?.ToJsonString() ?? "null", 80)})"); else Geh(v, yo[k], weg + "." + k); }
                foreach (var (k, v) in yo) if (!xo.ContainsKey(k)) aus.Add($"{weg}.{k} neu ({Graph.Kurz(v?.ToJsonString() ?? "null", 80)})");
            }
            else if (x is JsonArray xa && y is JsonArray ya)
            {
                if (xa.Count != ya.Count) aus.Add($"{weg} Länge {xa.Count} gegen {ya.Count}: {Graph.Kurz(xa.ToJsonString(), 100)} / {Graph.Kurz(ya.ToJsonString(), 100)}");
                else for (int i = 0; i < xa.Count; i++) Geh(xa[i], ya[i], weg + "[" + i + "]");
            }
            else if ((x?.ToJsonString() ?? "null") != (y?.ToJsonString() ?? "null")) aus.Add($"{weg}: {Graph.Kurz(x?.ToJsonString() ?? "null", 80)} gegen {Graph.Kurz(y?.ToJsonString() ?? "null", 80)}");
        }
        Geh(a, b, "");
        return aus;
    }

    /// <summary>Liste 1, Teil a: an vielen Stellen einer Karriere speichern, laden, alle Felder vergleichen und beide weiterlaufen lassen.</summary>
    public static void Gleich(int ab, int sekunden, int leute, int jahr)
    {
        var uhr = Stopwatch.StartNew(); var felder = new SortedDictionary<string, string>(); var weiter = new SortedDictionary<string, string>(); var json = new SortedDictionary<string, string>();
        int proben = 0, offen = 0, reise = 0, frist = 0;
        for (int s = ab; uhr.Elapsed.TotalSeconds < sekunden; s++)
        {
            FragtSeiten.AmBerg = s % 3 == 0;
            var w = Welt.Neu(s, leute, s % 2 == 0, 18 + s % 6);
            while (w.K.Heute.Year <= jahr && uhr.Elapsed.TotalSeconds < sekunden)
            {
                for (int i = 3 + w.R.Next(12); i > 0; i--) { if (!w.K.SpielerLebt && !w.Weiterspielen()) break; w.Schritt(); }
                if (!w.K.SpielerLebt && !w.Weiterspielen()) break;
                proben++; if (w.K.Fragen.Offen.Count > 0) offen++; if (w.K.Fahrten.Laufende(w.Ich) is not null) reise++; if (w.K.Fragen.Offen.Any(f => f.Bis <= w.K.Heute.AddDays(1))) frist++;
                Spielkern b;
                try { b = Welt.Geladen(w.Kern, s); }
                catch (Exception x) { w.Melde("laden", x); foreach (var t in w.Fehler.Values) Console.WriteLine("FEHLER " + t); break; }
                string wann = $"Saat {s} {w.K.Heute} Spieler {w.Ich}";
                string va = Json(w.Kern), vb = Json(b);
                if (va != vb) foreach (var u in JsonUnterschiede(JsonNode.Parse(va), JsonNode.Parse(vb))) json.TryAdd(System.Text.RegularExpressions.Regex.Replace(u.Split(':')[0].Split(' ')[0], @"\[\d+\]", "[]"), wann + " " + u);
                foreach (var u in Graph.Vergleiche(w.K, b.Karrierewelt).Concat(Graph.Vergleiche(w.Kern.Kartei, b.Kartei)))
                    felder.TryAdd(u.Feld, $"{wann} {u.Pfad}: {u.Vorher} -> {u.Nachher}");
                // Beide ohne Zutun weiterlaufen lassen
                if (proben % 4 == 0)
                {
                    FragtSeiten.Fragt = true;
                    try
                    {
                        for (int i = 0; i < 6; i++) { if (w.K.SpielerAmBerg is not null && FragtSeiten.AmBerg) break; w.K.Weiter(20); b.Karrierewelt.Weiter(20); }
                        string x = Json(w.Kern), y = Json(b);
                        if (x != y) foreach (var u in JsonUnterschiede(JsonNode.Parse(x), JsonNode.Parse(y))) weiter.TryAdd(System.Text.RegularExpressions.Regex.Replace(u.Split(':')[0].Split(' ')[0], @"\[\d+\]", "[]"), wann + " " + u);
                    }
                    catch (Exception x) { w.Melde("weiter nach Laden", x); }
                }
            }
            foreach (var t in w.Fehler.Values.Where(t => !t.Contains("Argument"))) Console.WriteLine("FEHLER " + t);
            Console.WriteLine($"Saat {s} bis {w.K.Heute} ({uhr.Elapsed.TotalSeconds:0} s), Proben {proben}");
        }
        Console.WriteLine($"FERTIG Proben {proben}, mit offener Frage {offen}, mitten in einer Reise {reise}, Frist heute oder morgen {frist}");
        foreach (var (f, t) in felder) Console.WriteLine($"FELD {f} | {t}");
        foreach (var (f, t) in json) Console.WriteLine($"JSON {f} | {t}");
        foreach (var (f, t) in weiter) Console.WriteLine($"WEITER {f} | {t}");
    }
}
