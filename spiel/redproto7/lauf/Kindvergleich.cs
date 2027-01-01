using System.Linq;
using System.Reflection;
using MountainMaster.Kern;
using MountainMaster.Kern.Seiten;
using MountainMaster.Tests;
namespace Red5F;
/// <summary>Dieselbe Kindheit zweimal mit denselben Würfeln des Treibers: ohne und mit Neuladen. Wo gehen sie zum ersten Mal auseinander?</summary>
public static class Kindvergleich
{
    const BindingFlags I = BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance;
    public static string LadeBei; public static bool Oeffnen; public static string Verletzte = ""; public static System.Collections.Generic.List<string> Wunden = new(); public static System.Collections.Generic.List<string> Wuerfelspur = new(); static System.Collections.Generic.List<string> _linie = new();
    static System.Collections.Generic.List<(string Bild, bool Geladen)> Spiel(int nr, int laden, string sprache, out string ende)
    {
        string[] regionen = { "Bayern", "Österreich", "Schweiz", "Norditalien", "Französische Alpen", "Rockies", "Kalifornien" };
        var aus = new System.Collections.Generic.List<(string, bool)>(); ende = "fertig";
        using var g = new GanzeKindheit(nr, nr % 3 != 2, null, sprache) { Stark = nr % 4 == 1, EigeneHoechstens = nr % 5 == 0 ? 2 : 0 };
        var t = typeof(GanzeKindheit); object Ruf(string n, params object[] a) => t.GetMethods(I).First(m => m.Name == n && m.GetParameters().Length == a.Length).Invoke(g, a);
        void K(string art, params (string, System.Text.Json.Nodes.JsonNode)[] d) => g.Klick(art, d);
        try
        {
            K("karriere"); K("kindheit"); Ruf("WaehleRegion", regionen[nr % 7]); for (int i = 0; i < nr / 7 % 2; i++) K("zeile_aendern", ("zeile", "ort"), ("richtung", 1));
            while (g.Seite != Seitennamen.Kindheit) { if (g.Stark && g.Seite == Seitennamen.Talent) { for (int i = 0; i < 12 && g.Werte["zeilen"]!.AsArray().First(z => z!["id"]!.GetValue<string>() == "talent")!["wert"]!.GetValue<string>() != g.Kern.Texte.Hole(Bezeichnungen.Schluessel(MountainMaster.Kern.Talentstufe.Elite)); i++) K("zeile_aendern", ("zeile", "talent"), ("richtung", 1)); } if (!g.Werte["kann_weiter"]!.GetValue<bool>()) { K("wuerfeln"); continue; } K("weiter"); }
            bool geladen = false, einmal = false;
            for (int n = 0; n < 5000; n++)
            {
                aus.Add(((g.Drueber ?? g.Seite) + " " + g.Werte.ToJsonString(), geladen)); geladen = false;
                if (g.Seite == Seitennamen.Kindheit && g.Drueber is null && g.Werte["art"]!.GetValue<string>() != "szene") return aus;
                if (LadeBei != null && !einmal && g.Drueber is null && g.Werte["titel"]?.ToString() == LadeBei) { einmal = true; Ruf("Lade"); geladen = true; }
                if ((int)Ruf("Zufall", 100) < laden && g.Drueber is null) { Ruf("Lade"); geladen = true; n--; if (aus.Count > 20000) break; continue; }
                // Wie die echte Oberfläche: auf der Linienseite den Berg öffnen und die Seite neu holen
                if (Oeffnen && (g.Drueber ?? g.Seite) is "linie" or "berg" && g.Kern.Werte.Berg3D is { } q3) { bool auf = g.Kern.Ansicht.Oeffne(q3); g.Kern.Ansicht.Bild(Seitennamen.Linie, q3, null); Ruf("Hole"); if (_linie.Count < 3) _linie.Add($"Berg geöffnet: {auf}, felder='{g.Werte["felder"]}'"); }
                if ((g.Drueber ?? g.Seite) == "linie" && _linie.Count < 12) { var w = g.Werte; _linie.Add($"Schritt {n}: Mentor zeigt='{g.Lehre?["zeigt"]}' aktiv='{g.Lehre?["aktiv"]}' sagt='{g.Lehre?["text"]}' | Seite: {w.ToJsonString()[..System.Math.Min(420, w.ToJsonString().Length)]}"); }
                if (g.Kern.Bergtour is { } bw) { var w = g.Werte["titel"] + " => " + string.Join("; ", bw.Gruppen.SelectMany(x => x.Leute).Select(m => m.Wer.Name + ": " + string.Join(",", m.Koerper.Leiden.Select(y => y.Art + " " + y.Stufe + " " + System.Text.Json.JsonSerializer.Serialize(y))))); if (w.Contains("Wunde") && (Wunden.Count == 0 || Wunden[^1] != w)) Wunden.Add(w); }
                Wuerfelspur.Add((g.Drueber ?? g.Seite) + " | " + g.Werte["titel"] + " | " + System.Text.Json.JsonSerializer.Serialize(g.Kern.Wuerfel.Zustand, new System.Text.Json.JsonSerializerOptions { IncludeFields = true }) + " | " + (g.Kern.Bergtour is { } bz ? string.Join(";", bz.Gruppen.Select(x => x.Jetzt.ToString("MM-dd HH:mm") + " " + x.Stelle + " " + x.Stand + " " + string.Join(",", x.Leute.Select(m => $"{m.Koerper.Energie:F2}")))) : ""));
                Ruf("Mach", true);
            }
            ende = "nach 5000 Klicks nicht fertig";
        }
        catch (System.Exception e) { while (e.InnerException != null) e = e.InnerException; ende = e.Message[..System.Math.Min(300, e.Message.Length)]; Verletzte = g.Kern.Bergtour is { } bt ? string.Join("; ", bt.Gruppen.SelectMany(x => x.Leute).Select(m => m.Wer.Name + ": " + string.Join(",", m.Koerper.Leiden.Select(y => y.Art + " " + y.Stufe)) + (m.Lebt ? "" : " tot"))) : ""; }
        return aus;
    }
    public static int Gezielt(int nr, string titel)
    {
        Oeffnen = true;
        foreach (var t in new[] { null, titel })
        {
            LadeBei = t; Verletzte = ""; Wunden.Clear(); var a = Spiel(nr, 0, "en", out var ende); _linie.Clear();
            System.Console.WriteLine($"{nr} {(t == null ? "ohne Laden" : "einmal geladen bei '" + t + "'")}: {a.Count} Schritte, {ende} [{Verletzte}]");
            foreach (var w in Wunden.Take(8)) System.Console.WriteLine("    W " + w);
            if (t == "x") return 0;
            int i = a.FindIndex(a.FindIndex(x => x.Bild.Contains("You are 14")), x => x.Bild.Contains("\"titel\":\"" + titel + "\""));
            if (i >= 0) foreach (var x in a.Skip(i).Take(7)) { var o = System.Text.Json.Nodes.JsonNode.Parse(x.Bild[(x.Bild.IndexOf(' ') + 1)..])!.AsObject(); var txt = o["text"]?.ToJsonString() ?? ""; var leiste = o["leiste"]?.ToJsonString() ?? ""; System.Console.WriteLine($"    {o["titel"]} | {txt[..System.Math.Min(170, txt.Length)]} | {leiste[..System.Math.Min(200, leiste.Length)]}"); }
        }
        return 0;
    }
    public static int AltGezielt(int nr, string titel)
    {
        foreach (var t in new[] { null, titel })
        {
            _linie.Clear(); LadeBei = t; var a = Spiel(nr, 0, "en", out var ende);
            System.Console.WriteLine($"{nr} {(t == null ? "ohne Laden" : "einmal geladen bei '" + t + "'")}: {a.Count} Schritte, {ende}");
            int i = a.FindIndex(x => x.Bild.Contains(titel)); if (i >= 0) foreach (var x in a.Skip(i).Take(9)) { int s = x.Bild.IndexOf(' '); var o = System.Text.Json.Nodes.JsonNode.Parse(x.Bild[(s + 1)..])!.AsObject(); System.Console.WriteLine($"    {x.Bild[..s]} | {o["titel"]} {(x.Geladen ? "(geladen)" : "")}"); }
            foreach (var z in _linie) System.Console.WriteLine("      " + z);
        }
        return 0;
    }
    /// <summary>Viele Spiele mit Neuladen, der Berg wird wie in der Oberfläche geöffnet. Nur wo eines nicht fertig wird, läuft es zum Vergleich ohne Laden.</summary>
    public static int Enden(int ab, int zahl)
    {
        Oeffnen = true; var uhr = System.Diagnostics.Stopwatch.StartNew(); int spiele = 0, rot = 0;
        for (int nr = ab; nr < ab + zahl && uhr.Elapsed.TotalSeconds < 1000; nr++)
        {
            if (nr == 53) continue; _linie.Clear(); var b = Spiel(nr, 15, "en", out var eb); spiele++;
            if (eb != "fertig") { rot++; var a = Spiel(nr, 0, "en", out var ea); System.Console.WriteLine($"{nr} mit Laden: {eb} || ohne Laden: {ea}"); }
            System.Console.WriteLine($"# {spiele} Spiele, {b.Count(x => x.Geladen)} Ladungen in {nr}, {rot} nicht fertig, {uhr.Elapsed.TotalSeconds:F0} s");
        }
        return 0;
    }
    /// <summary>Genau ein Neuladen, nacheinander auf jeder Bergseite ab 14. So verschieben sich die Würfel des Treibers nicht.</summary>
    public static int Jede(int nr)
    {
        Oeffnen = true; LadeBei = null; var a = Spiel(nr, 0, "en", out var ea); System.Console.WriteLine($"{nr} ohne Laden: {ea}, {a.Count} Schritte");
        var titel = a.Skip(System.Math.Max(0, a.FindIndex(x => x.Bild.Contains("You are 14")))).Where(x => x.Bild.StartsWith("berg ")).Select(x => System.Text.Json.Nodes.JsonNode.Parse(x.Bild[5..])!["titel"]!.ToString()).Distinct().ToList();
        var uhr = System.Diagnostics.Stopwatch.StartNew();
        foreach (var t in titel) { if (uhr.Elapsed.TotalSeconds > 900) break; LadeBei = t; var b = Spiel(nr, 0, "en", out var eb); System.Console.WriteLine($"{nr} geladen bei '{t}': {eb}, {b.Count} Schritte"); _linie.Clear(); }
        return 0;
    }
    public static int Spur(int nr, string titel)
    {
        Oeffnen = true; LadeBei = null; Wuerfelspur.Clear(); Spiel(nr, 0, "en", out _); var a = Wuerfelspur.ToList(); LadeBei = titel; Wuerfelspur.Clear(); Spiel(nr, 0, "en", out _); var b = Wuerfelspur.ToList();
        for (int i = 0; i < System.Math.Min(a.Count, b.Count); i++) if (a[i] != b[i]) { System.Console.WriteLine($"erste Abweichung bei Schritt {i}"); for (int q = System.Math.Max(0, i - 2); q <= System.Math.Min(i + 1, b.Count - 1); q++) { System.Console.WriteLine($"ohne {q}: {a[q]}"); System.Console.WriteLine($"mit  {q}: {b[q]}"); } return 0; }
        System.Console.WriteLine("keine Abweichung"); return 0;
    }
    /// <summary>Genau ein Neuladen auf jeder Bergseite, dann Ablauf und Würfel mit dem Spiel ohne Laden vergleichen.</summary>
    public static int Wuerfeljede(int ab, int zahl)
    {
        Oeffnen = true; var uhr = System.Diagnostics.Stopwatch.StartNew(); int spiele = 0, ladungen = 0, anders = 0;
        for (int nr = ab; nr < ab + zahl && uhr.Elapsed.TotalSeconds < 1000; nr++)
        {
            if (nr == 53) continue; LadeBei = null; Wuerfelspur.Clear(); var a = Spiel(nr, 0, "en", out var ea); var wa = Wuerfelspur.ToList(); _linie.Clear(); spiele++;
            var titel = a.Where(x => x.Bild.StartsWith("berg ")).Select(x => System.Text.Json.Nodes.JsonNode.Parse(x.Bild[5..])!["titel"]!.ToString()).Distinct().ToList();
            foreach (var t in titel)
            {
                if (uhr.Elapsed.TotalSeconds > 1000) break; LadeBei = t; Wuerfelspur.Clear(); Spiel(nr, 0, "en", out var eb); _linie.Clear(); ladungen++;
                int i = 0; while (i < System.Math.Min(wa.Count, Wuerfelspur.Count) && wa[i] == Wuerfelspur[i]) i++;
                if (i < System.Math.Min(wa.Count, Wuerfelspur.Count) || ea != eb) { anders++; string wo = i < wa.Count ? wa[i].Split(" | ")[1] : "Ende"; System.Console.WriteLine($"{nr} geladen bei '{t}': läuft anders ab '{wo}'{(ea != eb ? ", Ende: " + eb : "")}"); }
                System.Console.WriteLine($"# {spiele} Spiele, {ladungen} Ladungen, {anders} anders, {uhr.Elapsed.TotalSeconds:F0} s (Spiel {nr}: {titel.Count} Seiten)");
            }
        }
        return 0;
    }
    public static int Lauf(int nr, int laden)
    {
        var a = Spiel(nr, 0, "en", out var ea); var b = Spiel(nr, laden, "en", out var eb);
        System.Console.WriteLine($"{nr} ohne Laden: {a.Count} Schritte, {ea}"); System.Console.WriteLine($"{nr} mit Laden: {b.Count} Schritte, {eb}");
        for (int i = 0; i < 0; i++) System.Console.WriteLine($"{i,3} {(i < a.Count ? Kurz(a[i]) : ""),-75} || {(i < b.Count ? Kurz(b[i]) : "")}");
        // Nach dem Laden steht derselbe Bildschirm noch einmal da, der fällt beim Vergleich heraus
        string Kurz((string Bild, bool Geladen) x) { int s = x.Bild.IndexOf(' '); var o = System.Text.Json.Nodes.JsonNode.Parse(x.Bild[(s + 1)..])!.AsObject(); return $"{x.Bild[..s]} | {o["titel"]} | {o["art"]} {(x.Geladen ? "(neu geladen)" : "")}"; }
        int ab14 = b.FindIndex(x => x.Bild.Contains("You are 14"));
        for (int i = System.Math.Max(0, ab14); i < b.Count; i++) System.Console.WriteLine($"mit {i,3} {Kurz(b[i])}");
        for (int i = System.Math.Max(0, a.FindIndex(x => x.Bild.Contains("You are 14"))); i < a.Count; i++) System.Console.WriteLine($"ohne {i,3} {Kurz(a[i])}");
        var c = b.Where((x, n) => !(x.Geladen && n > 0 && b[n - 1].Bild == x.Bild)).ToList(); int letzteLadung = -1, j = 0;
        for (int i = 0; i < System.Math.Min(a.Count, c.Count); i++)
        {
            while (j < b.Count && b[j].Bild != c[i].Bild) j++; for (int q = 0; q <= j && q < b.Count; q++) if (b[q].Geladen) letzteLadung = q;
            if (a[i].Bild != c[i].Bild)
            {
                int k = 0; while (k < a[i].Bild.Length && k < c[i].Bild.Length && a[i].Bild[k] == c[i].Bild[k]) k++;
                System.Console.WriteLine($"erste Abweichung bei Schritt {i}"); for (int q = System.Math.Max(0, i - 4); q < i; q++) System.Console.WriteLine($"  vorher {q}: {a[q].Bild[..System.Math.Min(160, a[q].Bild.Length)]}");
                System.Console.WriteLine($"  ohne: {a[i].Bild[System.Math.Max(0, k - 150)..System.Math.Min(a[i].Bild.Length, k + 200)]}"); System.Console.WriteLine($"  ohne Anfang: {a[i].Bild[..System.Math.Min(200, a[i].Bild.Length)]}");
                System.Console.WriteLine($"  mit:  {c[i].Bild[System.Math.Max(0, k - 150)..System.Math.Min(c[i].Bild.Length, k + 200)]}"); System.Console.WriteLine($"  mit Anfang: {c[i].Bild[..System.Math.Min(200, c[i].Bild.Length)]}");
                return 0;
            }
        }
        System.Console.WriteLine("keine Abweichung im gemeinsamen Teil");
        for (int i = System.Math.Max(0, c.Count - 6); i < System.Math.Min(a.Count, c.Count + 6); i++) System.Console.WriteLine($"{i,3} {Kurz(a[i]),-75} || {(i < c.Count ? Kurz(c[i]) : "")}");
        return 0;
    }
}
