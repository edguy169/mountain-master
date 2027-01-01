using System.Reflection;
using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Tests;

namespace Red5F;

/// <summary>Dasselbe Spiel zweimal: einmal am Stück, einmal mit Speichern und Laden zwischendurch. Nach jedem Klick muss derselbe Bildschirm dastehen.</summary>
public static class Gleich
{
    public static void Lauf(string art, int ab, int sekunden, int jeder, bool ohneText = false)
    {
        var uhr = System.Diagnostics.Stopwatch.StartNew(); var lade = typeof(GanzeTour).GetMethod("Lade", BindingFlags.NonPublic | BindingFlags.Instance);
        int spiele = 0, ladungen = 0, klicks = 0, abweichend = 0;
        for (int nr = ab; uhr.Elapsed.TotalSeconds < sekunden; nr++)
        {
            var a = new List<string>(); string endeA = null, endeB = null;
            try
            {
                Laeufe.Haken = t => a.Add(Bild(t, ohneText));
                try { Spiele(art, nr); } catch (Exception e) { endeA = Graph.Kurz((e.InnerException ?? e).Message, 300); }
                int i = 0; bool gemeldet = false; var r = new Random(nr * 31 + 5); string nachLaden = null; bool war = false;
                Laeufe.Haken = t =>
                {
                    string jetzt = Bild(t, ohneText);
                    if (!gemeldet && i < a.Count && a[i] != jetzt) { gemeldet = true; abweichend++; Console.WriteLine($"ABWEICHUNG {art} {nr}, Klick {i}, zuletzt geladen nach {nachLaden}: {Stelle(a[i], jetzt)}"); }
                    bool ist = t.Kern.Bergtour?.Notfrage is not null; bool beantwortet = war && !ist; war = ist;
                    if ((jeder < 0 ? beantwortet : r.Next(jeder) == 0) && !gemeldet && (jeder < 0 || t.Drueber is null || t.Drueber == "frage"))
                    {
                        ladungen++; nachLaden = "Klick " + i + " auf " + (t.Drueber ?? t.Seite);
                        try { lade.Invoke(t, null); }
                        catch (TargetInvocationException e) { gemeldet = true; abweichend++; Console.WriteLine($"LADEN {art} {nr}, {nachLaden}: {e.InnerException.Message[..Math.Min(150, e.InnerException.Message.Length)]} ... {e.InnerException.Message[Math.Max(0, e.InnerException.Message.Length - 300)..]} | Weg: {t.Weg[Math.Max(0, t.Weg.Length - 300)..]}"); }
                    }
                    i++; klicks++;
                };
                try { Spiele(art, nr); } catch (Exception e) { endeB = Graph.Kurz((e.InnerException ?? e).Message, 300); }
                if (!gemeldet && endeA != endeB) { abweichend++; Console.WriteLine($"ENDE {art} {nr}, zuletzt geladen nach {nachLaden}: ohne Laden '{endeA}', mit Laden '{endeB}'"); }
                spiele++; if (a.Count == 0) { Console.WriteLine($"kein Klick: {endeA}"); return; }
            }
            catch (Exception e) { Console.WriteLine($"{art} {nr}: {Graph.Kurz(e.Message, 200)}"); }
            Console.Error.WriteLine($"{art} {nr} fertig, {spiele} Spiele, {klicks} Klicks, {ladungen} Ladungen, {abweichend} abweichend, {uhr.Elapsed.TotalSeconds:F0} s");
        }
        Console.WriteLine($"FERTIG {art} ab {ab}: {spiele} Spiele, {klicks} Klicks, {ladungen} Ladungen, {abweichend} abweichend");
    }

    static readonly string[] Worte = { "text", "zitate", "heute", "meinung", "tagebuch", "szene" };

    /// <summary>Der Bildschirm als Zeile. Ohne Text bleiben Zahlen, Knöpfe und Stand übrig. Die Routenseite zählt nicht, sie füllt sich erst, wenn die Oberfläche sie öffnet.</summary>
    static string Bild(GanzeTour t, bool ohneText)
    {
        string seite = t.Drueber ?? t.Seite; if (seite == "route") return "route";
        var w = t.Werte.DeepClone(); if (ohneText) Streiche(w);
        return seite + " " + w.ToJsonString();
    }

    static void Streiche(JsonNode n)
    {
        if (n is JsonObject o) foreach (var k in o.Select(p => p.Key).ToArray()) { if (Worte.Contains(k)) o.Remove(k); else if (o[k] is { } u) Streiche(u); }
        else if (n is JsonArray a) foreach (var u in a) if (u is not null) Streiche(u);
    }

    static void Spiele(string art, int nr)
    {
        if (art == "knopf") Laeufe.Knoepfe(nr, nr % 4 == 3 ? null : nr % 4, (_, _) => { });
        else Laeufe.Abenteuer(nr, null, (_, _) => { });
    }

    static string Stelle(string x, string y)
    {
        int i = 0; while (i < Math.Min(x.Length, y.Length) && x[i] == y[i]) i++;
        return $"ohne Laden '{x[Math.Max(0, i - 120)..Math.Min(x.Length, i + 120)]}' / mit Laden '{y[Math.Max(0, i - 120)..Math.Min(y.Length, i + 120)]}'";
    }
}
