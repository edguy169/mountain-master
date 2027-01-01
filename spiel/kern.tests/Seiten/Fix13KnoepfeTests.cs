using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Seiten;

namespace MountainMaster.Tests;

/// <summary>FIX-13 Teil A über die echten Knöpfe, vom Start bis zum Bericht.</summary>
public static class Fix13KnoepfeTests
{
    private const string Eiger = "massiv_06_eiger_moench_jungfrau", Yosemite = "massiv_09_yosemite", GipfelEiger = "OBJ_ALPS_BERNESE_ALPS_EIGER";
    private static string S(JsonNode? n) => n!.GetValue<string>();
    private static readonly Spieltest.Plan Wand = new(Eiger, GipfelEiger, "1938", 1975, 7, "Alpine style", false, 2), West = new(Eiger, GipfelEiger, "West Flank", 1975, 7, "Alpine style", false, 2), Nose = new(Yosemite, Spieltest.ElCap, "Nose", 1985, 6, "Alpine style", false, 2), Allein = new(Yosemite, Spieltest.ElCap, "East Ledges", 2016, 6, Spieltest.Freisolo, true, 1);

    /// <summary>Spielt mit dem Rat der Figur. Ab der Szene <paramref name="umAb"/> drückt er auf umkehren, sobald es geht.</summary>
    private static (string Bericht, int Um, List<string> Weg) Spiele(GanzeTour t, Spieltest.Plan p, int umAb, Action<Berggruppe>? danach = null)
    {
        Spieltest.StelleEin(t, p); t.Klick("los"); int um = 0, szenen = 0; var weg = new List<string>(); for (int n = 0; n < 3000; n++)
        {
            string hier = t.Drueber ?? t.Seite; if (hier == Seitennamen.Bericht) break; if (hier == Seitennamen.Frage) { weg.Add("Frage: " + S(t.Werte["titel"])); t.Klick("antwort", ("nr", 0)); continue; }
            if (hier == Seitennamen.AmBerg)
            {
                szenen++; var w = t.Werte["wahl"]!.AsArray().Where(x => x!["geht"]!.GetValue<bool>()).ToList(); Ist.Wahr(w.Count > 0, "Sackgasse"); weg.Add($"{S(t.Werte["leiste"]!["uhr"])} {S(t.Werte["titel"])}: {string.Join(" / ", w.Select(x => S(x!["name"])))}");
                if (um == 0 && umAb >= 0 && szenen >= umAb && w.FirstOrDefault(x => S(x!["name"]).StartsWith("Turn", StringComparison.Ordinal)) is { } q) { um++; weg.Add("  GEDRÜCKT " + S(q["name"])); t.Klick("wahl", ("nr", q["nr"]!.DeepClone())); while ((t.Drueber ?? t.Seite) == Seitennamen.Frage) { weg.Add("Frage: " + t.Werte.ToJsonString()); t.Klick("antwort", ("nr", 0)); } if (t.Kern.Bergtour is { } tour && tour.Gruppen.FirstOrDefault(g => g.Leute.Any(l => l.Spieler)) is { } g) danach?.Invoke(g); continue; }
                t.Klick("wahl", ("nr", (w.FirstOrDefault(x => S(x!["art"]).Length == 0) ?? w[0])!["nr"]!.DeepClone())); continue;
            }
            var j = t.Werte["jetzt"]!.AsArray(); if (szenen > 0 && j.FirstOrDefault(x => x!["knoepfe"]!.AsArray().Any(k => S(k) == "Go home")) is { } heim) { weg.Add("Seite: " + Spieltest.Jetzt(t)); t.Klick("jetzt", ("nr", heim["nr"]!.DeepClone()), ("knopf", heim["knoepfe"]!.AsArray().Select(S).ToList().IndexOf("Go home"))); continue; }
            var erster = j.FirstOrDefault(x => x!["knoepfe"]!.AsArray() is { Count: > 0 } k && S(k[0]) != "Open the plan"); weg.Add("Seite: " + Spieltest.Jetzt(t)); if (erster is null) t.Klick("vorspulen", ("wie", "tag")); else t.Klick("jetzt", ("nr", erster["nr"]!.DeepClone()), ("knopf", 0));
        }
        return (string.Join("; ", t.Werte["zeilen"]!.AsArray().Select(z => $"{z!["name"]}: {z["wert"]}")) + " | " + t.Werte["text"]?.ToJsonString(), um, weg);
    }

    /// <summary>Wer auf umkehren drückt, geht hinunter und war nicht oben.</summary>
    [Pruefung("test")]
    public static void Umkehren_ueber_den_Knopf()
    {
        foreach (var (p, ab) in new[] { (Wand, 4), (Wand, 2), (Nose, 3) }) { bool? runter = null; string b = ""; int um = 0; List<string> weg = new(); for (int saat = 5; saat < 10 && um == 0; saat++) { using var t = new GanzeTour(saat); (b, um, weg) = Spiele(t, p, ab, g => runter = g.Abwaerts || g.Stand != Gruppenstand.Unterwegs); }          /* nicht jede Tour hat so viele Entscheidungen */ Ist.Gleich(1, um, "einmal gedrückt: " + string.Join("; ", weg)); Ist.Wahr(runter == true, "danach geht es hinunter"); Ist.Wahr(!b.Contains("Summit:", StringComparison.Ordinal) && !b.Contains("Top of the route:", StringComparison.Ordinal), b); }
    }

    /// <summary>The Nose endet weit unter dem höchsten Punkt: Es zählt die Route, und hinunter geht es ins Tal.</summary>
    [Pruefung("test")]
    public static void Die_Nose_zaehlt_als_Route_und_endet_im_Tal()
    {
        using var t = new GanzeTour(5); var (b, _, weg) = Spiele(t, Nose, -1); Ist.Wahr(b.Contains("Top of the route:", StringComparison.Ordinal) && !b.Contains("Summit:", StringComparison.Ordinal), b); Ist.Wahr(weg[^1].Contains("1,280 m", StringComparison.Ordinal), "zuletzt unten im Tal: " + weg[^1]);
    }

    public static void Zeige(TextWriter aus)
    {
        foreach (var (name, p, um) in new[] { ("Nordwand, umkehren", Wand, 4), ("Nordwand", Wand, -1), ("Westflanke, umkehren", West, 3), ("Nose", Nose, -1), ("allein ohne Seil", Allein, -1) })
        {
            using var t = new GanzeTour(5); aus.WriteLine("== " + name); string b; List<string> weg; try { (b, _, weg) = Spiele(t, p, um, g => aus.WriteLine($"   danach abwärts {g.Abwaerts}, Stelle {g.Stelle}")); } catch (Exception e) { aus.WriteLine(e.ToString()[..Math.Min(900, e.ToString().Length)] + t.Weg[Math.Max(0, t.Weg.Length - 600)..]); continue; } foreach (var z in weg) aus.WriteLine("   " + (z.Length > 330 ? z[..330] : z)); aus.WriteLine("   BERICHT " + b); aus.WriteLine("   " + t.Werte.ToJsonString()[..Math.Min(1500, t.Werte.ToJsonString().Length)]);
        }
    }
}
