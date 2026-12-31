using System.Text.Json;
using System.Text.Json.Nodes;
using MountainMaster.Kern;

namespace Red5;

/// <summary>Leute entfernen (wegschicken, Team auflösen, Tod) und danach im ganzen Spielstand und auf den Seiten nach ihnen suchen.</summary>
public static class Entfernt
{
    static void Toete(Koerper k, List<Koerpermeldung> m)
    {
        var st = typeof(Koerperregeln).GetMethod("Stirbt", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
        var art = st.GetParameters()[1].ParameterType; st.Invoke(null, new object[] { k, Enum.GetValues(art).GetValue(1), m });
    }

    static void Gehe(JsonNode n, string pfad, HashSet<int> ids, Dictionary<string, int> treffer)
    {
        void Zaehle(string p) { treffer.TryGetValue(p, out var a); treffer[p] = a + 1; }
        if (n is JsonObject o) foreach (var (k, v) in o) { bool istId = int.TryParse(k, out var i) && ids.Contains(i); if (istId) Zaehle(pfad + ".{Schlüssel}"); Gehe(v, pfad + "." + (int.TryParse(k, out _) ? "*" : k), ids, treffer); }
        else if (n is JsonArray a) foreach (var v in a) Gehe(v, pfad + "[]", ids, treffer);
        else if (n is JsonValue w && w.GetValueKind() == JsonValueKind.Number && w.ToJsonString() is var s && int.TryParse(s, out var z) && ids.Contains(z)) Zaehle(pfad);
    }
    static JsonNode Stand(Zwilling t) => JsonNode.Parse(JsonSerializer.Serialize(t.Kern.Speicherstand()))["stand"];
    static void Suche(Zwilling t, string wann, HashSet<int> ids, Dictionary<string, string> namen, Dictionary<string, (int Mal, string Wo)> funde, string wo)
    {
        if (ids.Count == 0) return;
        var treffer = new Dictionary<string, int>(); var stand = Stand(t); Gehe(stand, "", ids, treffer);
        foreach (var (p, n) in treffer) Merke(funde, $"{wann}: Nummer unter {p}", wo);
        var da = t.Kern.Kartei.Alle.Select(k => k.Name).ToHashSet(); string text = stand.ToJsonString(new JsonSerializerOptions { Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping });
        foreach (var (id, name) in namen) if (!da.Contains(name) && text.Contains(name, StringComparison.Ordinal)) { Merke(funde, $"{wann}: Name steht noch im Spielstand", wo + " " + name); break; }
    }
    static void Merke(Dictionary<string, (int Mal, string Wo)> f, string was, string wo) { f.TryGetValue(was, out var a); f[was] = (a.Mal + 1, a.Mal == 0 ? wo : a.Wo); }

    public static void Lauf(int ab, int zahl, bool sterben)
    {
        var funde = new Dictionary<string, (int Mal, string Wo)>(); int weg = 0, tot = 0, laeufe = 0, rot = 0, naechste = 0; var uhr = System.Diagnostics.Stopwatch.StartNew();
        string[] gegenden = { "massiv_01_everest", "massiv_03_k2", "massiv_07_matterhorn", "massiv_88_cordillera_blanca_huascaran_sur" };
        for (int nr = ab; nr < ab + zahl && uhr.Elapsed.TotalSeconds < 1000; nr++)
        {
            var r = new Random(nr * 17 + 3); var ids = new HashSet<int>(); var namen = new Dictionary<string, string>(); var gesehen = new Dictionary<int, string>(); var tote = new HashSet<int>(); string letzte = "";
            using var t = new Zwilling(nr, false); string wo = $"Saat {nr}";
            try
            {
                if (!sterben) t.Aufbau = () =>
                {
                    string Z(string n) => t.Zustand[n]?.ToJsonString().Trim('"');
                    List<int> Gruppe() => t.Zustand["Teams"].AsArray().SelectMany(x => x["Leute"].AsArray()).Select(x => x.GetValue<int>()).ToList();
                    void Merk() { foreach (int n in Gruppe()) if (t.Kern.Kartei.Finde(n) is { } k) gesehen[n] = k.Name; }
                    var g = gegenden[nr % gegenden.Length]; t.Klick("gegend"); t.Klick("nehmen", ("gegend", g), ("berg", ""));
                    int stil = r.Next(4); for (int i = 0; i < 6 && Z("Stil") != stil.ToString(); i++) t.Klick("zeile_aendern", ("zeile", "stil"), ("richtung", 1));
                    t.Klick("weiter");
                    for (int i = 0; i < 25; i++) { t.Klick("team_wuerfeln"); Merk(); }
                    for (int i = 0; i < 2 && t.Zustand["Teams"][0]["Leute"].AsArray().Count > 2; i++) t.Klick("weg", ("nr", 1));
                    t.Klick("gewuerfelt"); Merk(); t.Klick("team_dazu"); t.Klick("team_wuerfeln"); Merk(); t.Klick("team_weg"); t.Klick("team_dazu"); t.Klick("team_wuerfeln"); Merk(); t.Klick("team_zeigen", ("team", 0));
                    var jetzt = Gruppe().ToHashSet(); foreach (var (n, name) in gesehen) if (!jetzt.Contains(n)) { ids.Add(n); namen[n.ToString()] = name; weg++; }
                    ids.RemoveWhere(n => n < 20);    // kleine Zahlen kommen überall vor
                    Suche(t, "gleich nach dem Entfernen", ids, namen, funde, wo);
                };
                else t.Nach = z =>
                {
                    if (Environment.GetEnvironmentVariable("ENT_SPUR") is not null && tote.Count > 0) { var b = string.Join(" ", tote.Select(n => z.Kern.Kartei.Finde(n) is null ? $"{n}:fort" : $"{n}:tot={z.Kern.Koerper(n).Tot}")) + $" tour={z.Kern.Bergtour is not null} ex={z.Kern.Expedition is not null}"; if (b != letzte) { letzte = b; Console.WriteLine($"  {z.Seitenname} nach {z.Spur.LastOrDefault().Klick}: {b}"); } }
                    if (z.Seitenname is not ("berg" or "frage") || !(z.Spur.LastOrDefault().Klick ?? "").StartsWith("berg/wahl") || z.Kern.Bergtour is not { Fertig: false } tour || tour.Gruppen.Count == 0 || r.Next(40) != 0) return;
                    var opfer = tour.Gruppen.SelectMany(g => g.Leute).Where(m => m.Lebt && !m.Spieler).ToArray(); if (opfer.Length == 0) return;
                    var m = opfer[r.Next(opfer.Length)]; if (Environment.GetEnvironmentVariable("ENT_SPUR") is not null) Console.WriteLine($"  töte {m.Nummer} nach {z.Spur.LastOrDefault().Klick}, Spieler {string.Join(",", tour.Gruppen.SelectMany(g => g.Leute).Where(x => x.Spieler).Select(x => x.Nummer))}"); Toete(m.Koerper, tour.Meldungen); tote.Add(m.Nummer); if (z.Kern.Kartei.Finde(m.Nummer) is { } k) gesehen[m.Nummer] = k.Name; tot++;
                };
                t.Spiele(); laeufe++; t.Nach = null;
                if (!sterben) Suche(t, "am Ende der Tour", ids, namen, funde, wo);
                string bericht = t.Seitenname;
                if (sterben) foreach (int n in tote) if (t.Kern.Kartei.Finde(n) is null) { ids.Add(n); namen[n.ToString()] = gesehen.GetValueOrDefault(n, "?"); } else Merke(funde, "nach neue Tour: Toter noch in der Kartei", wo + " Figur " + n);
                var gr = t.Zustand["Teams"].AsArray().SelectMany(x => x["Leute"].AsArray()).Select(x => x.GetValue<int>()).ToArray();
                foreach (int n in gr) if (tote.Contains(n) || ids.Contains(n)) Merke(funde, "nach neue Tour: Entfernter steht in der Gruppe", wo + " Figur " + n);
                if (Environment.GetEnvironmentVariable("ENT_SPUR") is not null && ids.Count > 0) { var s = Stand(t); Console.WriteLine($"  nach neue Tour, entfernt {string.Join(",", ids)}: notfall={s["notfall"]?.ToJsonString()} seilpartner={s["seilpartner"]?.ToJsonString()} beziehungen={s["beziehungen"]?.ToJsonString()} leute={string.Join(",", t.Kern.Kartei.Alle.Select(k => k.Nummer))}"); }
                Suche(t, "nach neue Tour", ids, namen, funde, wo);
                for (int i = 0; i < 5; i++) t.Klick("zeile_aendern", ("zeile", "jahr"), ("richtung", 1));
                t.Klick("weiter"); t.Klick("team_wuerfeln"); Suche(t, "5 Jahre später", ids, namen, funde, wo);
            }
            catch (Exception e) { rot++; Merke(funde, $"ROT {e.GetType().Name}: {(e.Message.Length > 200 ? e.Message[..200] : e.Message)} @ {e.StackTrace?.Split('\n').FirstOrDefault(z => z.Contains("MountainMaster.Kern."))?.Trim()}", wo + " nach " + string.Join(" ", t.Spur.TakeLast(4).Select(s => s.Klick))); }
        }
        Console.WriteLine($"{laeufe} Touren durch, {weg} weggeschickt, {tot} gestorben, {rot} mit Fehler, {uhr.Elapsed.TotalSeconds:0} s");
        foreach (var (w, a) in funde.OrderBy(x => x.Key)) Console.WriteLine($"{a.Mal,4} mal  {w}\n          {a.Wo}");
    }
}
