using System.Diagnostics;

namespace Red5;

/// <summary>Dieselbe Tour zweimal mit denselben Klicks, einmal ohne, einmal mit Speichern und Laden dazwischen. Jeder Schritt wird verglichen: Anzeige und Spielstand samt Körper.</summary>
public static class ZwillingLauf
{
    public static void Lauf(int ab, int zahl, bool abenteuer, string nur, bool ohne = false)
    {
        int texte = 0; bool nurtext = false; int rot = 0, abstuerze = 0, klicks = 0, geladen = 0; var uhr = Stopwatch.StartNew();
        for (int nr = ab; nr < ab + zahl; nr++)
        {
            if (uhr.Elapsed.TotalSeconds > 1100) { Console.WriteLine($"Zeit um bei {nr}"); break; }
            var a = Spiele(nr, false, abenteuer, nur); var b = Spiele(nr, !ohne, abenteuer, nur);
            klicks += a.Spur.Count; geladen += b.Geladen;
            string erst = null; string text = null;
            for (int i = 0; i < Math.Min(a.Spur.Count, b.Spur.Count); i++)
            {
                if (a.Spur[i].Klick != b.Spur[i].Klick) { erst = $"Klick {i + 1} ist ein anderer: {a.Spur[i].Klick} / {b.Spur[i].Klick}"; break; }
                if (!b.Spur[i].Werte.Contains("\"laedt\":true") && OhneText(a.Spur[i].Werte) != OhneText(b.Spur[i].Werte)) { erst = $"Klick {i + 1} {a.Spur[i].Klick}, Anzeige: {Vergleich.Json(a.Spur[i].Werte, b.Spur[i].Werte)}"; break; }
                if (text is null && a.Spur[i].Werte != b.Spur[i].Werte) text = $"Klick {i + 1} {a.Spur[i].Klick}: {Vergleich.Json(a.Spur[i].Werte, b.Spur[i].Werte)}";
                if (Vergleich.Stand(a.Spur[i].Stand) != Vergleich.Stand(b.Spur[i].Stand)) { erst = $"Klick {i + 1} {a.Spur[i].Klick}, Stand: {Vergleich.Json(Vergleich.Stand(a.Spur[i].Stand), Vergleich.Stand(b.Spur[i].Stand))}"; break; }
            }
            if (erst is null && a.Spur.Count != b.Spur.Count) erst = $"ohne Laden {a.Spur.Count} Klicks, mit {b.Spur.Count}";
            if (text is not null) { texte++; if (texte <= 6 || nurtext) Console.WriteLine($"TEXT {nr}: {(text.Length > 900 ? text[..900] : text)}"); }
            if (a.Fehler != b.Fehler) { abstuerze++; Console.WriteLine($"FEHLER {nr}: ohne Laden: {a.Fehler ?? "gut"}\n          mit Laden: {b.Fehler ?? "gut"}"); }
            else if (a.Fehler is not null) { abstuerze++; Console.WriteLine($"FEHLER {nr} in beiden: {a.Fehler}"); }
            if (erst is not null || b.Anders.Any(z => !z.Contains("Anzeige"))) { rot++; Console.WriteLine($"ANDERS {nr} ({b.Titel}): {erst}"); foreach (var z in b.Anders.Where(z => !z.Contains("Anzeige")).Take(3)) Console.WriteLine("      beim Laden " + (z.Length > 700 ? z[..700] : z)); }
            else Console.WriteLine($"gleich {nr} ({b.Titel}) {a.Spur.Count} Klicks, {b.Geladen} mal geladen");
        }
        Console.WriteLine($"{klicks} Klicks verglichen, {geladen} mal geladen, {rot} Läufe anders, {texte} mit anderem Text, {abstuerze} mit Fehler, {uhr.Elapsed.TotalSeconds:0} s");
    }
    // Erzählsätze (text, heute) für sich
    static string OhneText(string w)
    {
        int i = w.IndexOf('{'); if (i < 0) return w; var o = System.Text.Json.Nodes.JsonNode.Parse(w[i..]); Weg(o); return w[..i] + o.ToJsonString();
        static void Weg(System.Text.Json.Nodes.JsonNode n)
        {
            if (n is System.Text.Json.Nodes.JsonObject x) { x.Remove("text"); if (x["heute"] is not null) x.Remove("heute"); foreach (var y in x.ToList()) Weg(y.Value); }
            else if (n is System.Text.Json.Nodes.JsonArray a) foreach (var y in a) Weg(y);
        }
    }
    record Erg(List<(string Klick, string Werte, string Stand, string Vorher)> Spur, List<string> Anders, string Fehler, int Geladen, string Titel);
    static Erg Spiele(int nr, bool laden, bool abenteuer, string nur)
    {
        using var t = new Zwilling(nr, laden); string fehler = null, titel = "";
        try { if (abenteuer) titel = t.SpieleAbenteuer(null, false, false); else t.Spiele(nur is null ? null : int.Parse(nur)); }
        catch (Exception e) { fehler = e.GetType().Name + ": " + (e.Message.Length > 300 ? e.Message[..300] : e.Message) + " @ " + e.StackTrace?.Split('\n').FirstOrDefault(z => z.Contains("MountainMaster.Kern."))?.Trim(); }
        try { titel = t.Kern.Werte.Ziel()["titel"] + ", " + string.Join(", ", t.Kern.Werte.Ziel()["zeilen"].AsArray().Take(4).Select(z => z["wert"])) + " " + titel; } catch { }
        return new(t.Spur, t.Anders, fehler, t.Geladen, titel.Length > 160 ? titel[..160] : titel);
    }
}
