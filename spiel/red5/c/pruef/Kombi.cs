using System.Diagnostics;
using System.Text.Json.Nodes;
using MountainMaster.Kern.Leiten;

namespace Red5;

/// <summary>150 ganze Touren über die echten Klicks, die Wahlen so verteilt, dass jedes Paar vorkommt.</summary>
public static class Kombi
{
    static readonly (string Name, string[] Werte)[] Wahlen =
    {
        ("gegend", new[] { "massiv_01_everest", "massiv_03_k2", "massiv_06_eiger_moench_jungfrau", "massiv_07_matterhorn", "massiv_09_yosemite", "massiv_14_denali", "massiv_47_saechsische_schweiz", "massiv_88_cordillera_blanca_huascaran_sur" }),
        ("stil", new[] { "0", "1", "2", "3", "4", "5" }), ("frei", new[] { "0", "1" }), ("flaschen", new[] { "0", "1" }), ("traeger", new[] { "wenig", "viel" }),
        ("monat", new[] { "1", "4", "7", "10" }), ("jahr", new[] { "1963", "1985", "2020" }), ("route", new[] { "0", "1", "2", "-1" }), ("leute", new[] { "1", "2", "5", "10" }), ("zweites", new[] { "nein", "ja" }), ("tod", new[] { "0", "1" }),
    };

    static List<int[]> Plan(int zahl)
    {
        var r = new Random(1); var offen = new HashSet<(int, int, int, int)>();
        for (int a = 0; a < Wahlen.Length; a++) for (int b = a + 1; b < Wahlen.Length; b++) for (int i = 0; i < Wahlen[a].Werte.Length; i++) for (int j = 0; j < Wahlen[b].Werte.Length; j++) offen.Add((a, b, i, j));
        var l = new List<int[]>();
        while (l.Count < zahl)
        {
            int[] best = null; int gut = -1;
            for (int k = 0; k < 200; k++)
            {
                var z = Wahlen.Select(w => r.Next(w.Werte.Length)).ToArray(); int n = offen.Count(p => z[p.Item1] == p.Item3 && z[p.Item2] == p.Item4);
                if (n > gut) (gut, best) = (n, z);
            }
            offen.RemoveWhere(p => best[p.Item1] == p.Item3 && best[p.Item2] == p.Item4); l.Add(best);
        }
        return l;
    }

    public static void Lauf(int ab, int zahl)
    {
        var plan = Plan(150);
        if (Environment.GetEnvironmentVariable("KOMBI_EXTRA") is { } extra)   // gezielte Zusatzspiele für Paare, die der Plan nicht traf
        {
            plan = extra.Split(';').Select((teil, n) => { var z = (int[])plan[n].Clone(); foreach (var kv in teil.Split(',').Select(x => x.Split('='))) { int a = Array.FindIndex(Wahlen, w => w.Name == kv[0]); z[a] = Array.IndexOf(Wahlen[a].Werte, kv[1]); } return z; }).ToList(); ab = 0; zahl = plan.Count;
        } var da = new HashSet<(string, string, string, string)>(); var uhr = Stopwatch.StartNew(); int gut = 0, rot = 0;
        for (int nr = ab; nr < Math.Min(ab + zahl, plan.Count); nr++)
        {
            if (uhr.Elapsed.TotalSeconds > 1100) { Console.WriteLine($"Zeit um bei {nr}"); break; }
            var w = Wahlen.Select((x, i) => (x.Name, x.Werte[plan[nr][i]])).ToDictionary(x => x.Name, x => x.Item2);
            using var t = new Zwilling(nr, false); var ist = new Dictionary<string, string>(w); string fehler = null; var start = uhr.Elapsed.TotalSeconds;
            t.Aufbau = () => Stelle(t, w, ist);
            try { t.Spiele(); gut++; }
            catch (Exception e) { rot++; fehler = e.GetType().Name + ": " + (e.Message.Length > 300 ? e.Message[..300] : e.Message) + " @ " + e.StackTrace?.Split('\n').FirstOrDefault(z => z.Contains("MountainMaster.Kern."))?.Trim(); }
            var text = string.Join(" ", ist.Select(x => $"{x.Key}={x.Value}"));
            Console.WriteLine($"{(fehler is null ? "gut" : "ROT")} {nr} [{text}] {t.Spur.Count} Klicks {uhr.Elapsed.TotalSeconds - start:0} s {fehler}");
            if (fehler is not null) Console.WriteLine("     Weg: " + string.Join(" ", t.Spur.TakeLast(6).Select(s => s.Klick)));
        }
        Console.WriteLine($"{gut} durch, {rot} mit Fehler, {uhr.Elapsed.TotalSeconds:0} s");
    }

    static void Stelle(Zwilling t, Dictionary<string, string> w, Dictionary<string, string> ist)
    {
        void Pfeil(string z) => t.Klick("zeile_aendern", ("zeile", z), ("richtung", 1));
        string Z(string n) => t.Zustand[n]?.ToJsonString().Trim('"');
        t.Klick("wuerfeln");
        t.Klick("gegend"); try { t.Klick("nehmen", ("gegend", w["gegend"]), ("berg", "")); } catch (Exception) { t.Klick("schliessen"); }
        for (int i = 0; i < 120 && Z("Jahr") != w["jahr"]; i++) Pfeil("jahr");
        for (int i = 0; i < 12 && Z("Monat") != w["monat"]; i++) Pfeil("monat");
        for (int i = 0; i < int.Parse(w["route"]); i++) Pfeil("route"); if (w["route"] == "-1") t.Klick("zeile_aendern", ("zeile", "route"), ("richtung", -1));
        // Stil zuerst: die Stil-Zeile darf nach dem Zusammenstellen nicht mehr bewegt werden (Allein leert die Gruppe)
        for (int i = 0; i < 6 && Z("Stil") != w["stil"]; i++) Pfeil("stil");
        if (Z("Stil") != "5" && (Z("Frei") == "true") != (w["frei"] == "1")) Pfeil("frei");
        if (Z("Stil") is "0" or "1") { if ((Z("Flaschen") == "true") != (w["flaschen"] == "1")) Pfeil("flaschen"); if (w["traeger"] == "viel") for (int i = 0; i < 7; i++) Pfeil("traeger"); }
        if ((Z("EndgueltigerTod") == "true") != (w["tod"] == "1")) Pfeil("tod");
        t.Klick("weiter");
        int soll = int.Parse(w["leute"]); int Zahl() => t.Zustand["Teams"][0]["Leute"].AsArray().Count;
        if (Z("Stil") is not ("4" or "5"))
        {
            t.Klick("team_wuerfeln");
            for (int i = 0; i < 40 && Zahl() > soll; i++) t.Klick("weg", ("nr", Zahl() - 1));
            for (int i = 0; i < 40 && Zahl() < soll; i++) t.Klick("gewuerfelt");
        }
        if (w["zweites"] == "ja") { t.Klick("team_dazu"); t.Klick("team_wuerfeln"); }
        ist["gegend"] = Z("Gebiet"); ist["stil"] = Z("Stil"); ist["jahr"] = Z("Jahr"); ist["monat"] = Z("Monat"); ist["frei"] = Z("Frei") == "true" ? "1" : "0"; ist["flaschen"] = Z("Stil") is "0" or "1" ? (Z("Flaschen") == "true" ? "1" : "0") : "-"; ist["traeger"] = Z("Hochtraeger"); ist["leute"] = Zahl().ToString(); ist["tod"] = Z("EndgueltigerTod") == "true" ? "1" : "0"; ist["route"] = Z("Route") ?? "?";
    }
}
