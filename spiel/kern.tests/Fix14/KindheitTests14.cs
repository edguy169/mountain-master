using System.Globalization;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using MountainMaster.Kern;
using MountainMaster.Kern.Seiten;

namespace MountainMaster.Tests.Fix14;

/// <summary>FIX-14 B, die Punkte zur Kindheit, über die echten Seiten gespielt.</summary>
public static class Kindheit14Tests
{
    private static string S(JsonNode? n) => n?.GetValue<string>() ?? "";
    /// <summary>Punkte 46, 57, 69 und 105: Wer genannt wird, ist dabei, keine Meter bei Fuß, die Temperatur springt nicht, und eine geführte Übungstour ist keine Erstbegehung.</summary>
    [Pruefung] public static void Uebungstouren_mit_richtigen_Leuten_Zahlen_und_Bericht()
    {
        foreach (var (region, fuss) in new[] { ("Bayern", false), ("Schweiz", true) })
        {
            using var g = new GanzeKindheit(fuss ? 2 : 0, true, null, fuss ? "en" : "de") { Stark = true }; if (fuss) g.Kern.Einstellungen.Einheiten = Einstellungen.EinheitenFuss; int opa = 0, berichte = 0; (string Tag, int Uhr, double Grad, double Hoehe)? vor = null;
            g.Gesehen = k =>
            {
                string alles = k.Werte.ToJsonString(); if (k.Gezeigt is Seitennamen.AmBerg or Seitennamen.Expedition or Seitennamen.Kindheit && fuss) Ist.Wahr(!Regex.IsMatch(S(k.Werte["text"] as JsonValue) + S(k.Werte["titel"]), "\\bmet(re|er)s?\\b"), "Meter trotz Fuß: " + k.Werte["text"]);
                if (k.Gezeigt == Seitennamen.Bericht && k.Kern.Kindheit?.Lehrtour is { Plan.Id: not "18" } t) { berichte++; string zeilen = string.Join("; ", k.Werte["zeilen"]!.AsArray().Select(z => z!["name"] + ": " + z["wert"])); Console.WriteLine($"     {t.Plan.Id}: {zeilen}"); Ist.Wahr(!zeilen.Contains(k.Kern.Texte.Hole("szene.eigene_linie"), StringComparison.Ordinal), "geführt, und trotzdem die eigene Linie: " + zeilen); Ist.Wahr(k.Werte["taufe"] is not JsonObject { Count: > 0 } taufe || !taufe.ToJsonString().Contains("true"), "der Weg einer Übungstour bekommt keinen Namen: " + k.Werte["taufe"]); }
                if (k.Gezeigt != Seitennamen.AmBerg) { vor = null; return; } var leute = k.Werte["leute"]!.AsArray().Select(l => S(l!["name"])).ToArray(); string o = k.Kern.Texte.Hole("karriere_kindheit.opa");
                if (k.Kern.Kindheit?.Lehrtour is { Plan.Id: "11" } && Regex.IsMatch(S(k.Werte["text"]), "\\b" + o + "\\b")) { opa++; Ist.Wahr(leute.Contains(o), $"{o} steht im Satz, dabei sind {string.Join(", ", leute)}"); }
                if (k.Werte["leiste"] is JsonObject l && Regex.Match(S(l["wetter"]), "^([-−]?\\d+)") is { Success: true } m && Regex.Match(S(l["uhr"]), "\\d+") is { Success: true } u && Regex.Match(S(l["ort"]).Replace(",", ".", StringComparison.Ordinal), "([\\d.]+) (m|ft)") is { Success: true } h)
                {
                    double grad = double.Parse(m.Groups[1].Value.Replace('−', '-'), CultureInfo.InvariantCulture), hoch = double.Parse(h.Groups[1].Value.Replace(".", "", StringComparison.Ordinal), CultureInfo.InvariantCulture) * (fuss ? .3048 : 1); int uhr = int.Parse(u.Value) % (fuss ? 12 : 24) + (S(l["uhr"]).Contains("pm") ? 12 : 0); string tag = S(l["datum"]);
                    if (vor is { } v && v.Tag == tag && uhr - v.Uhr is 0 or 1 && Math.Abs(hoch - v.Hoehe) < 250) Ist.Wahr(Math.Abs(grad - v.Grad) <= (fuss ? 12 : 7), $"{tag} von {v.Grad} auf {grad} Grad zwischen {v.Uhr} und {uhr} Uhr"); vor = (tag, uhr, grad, hoch);
                }
            };
            g.Spiele(region); Ist.Wahr(berichte > 3, "zu wenige Berichte"); Console.WriteLine($"     {region}: {berichte} Berichte, {opa} Mal Opa im Satz");
        }
    }
    /// <summary>Punkt 23: Wer mit dem kranken Freund absteigt, bekommt danach keinen Notfall mehr und keinen Gipfel.</summary>
    [Pruefung] public static void Zusammen_absteigen_beendet_die_Notlage()
    {
        using var g = new GanzeKindheit(2, true) { Nur = "15", Stark = true }; g.Will.Add("15_warten_absteigen"); g.Spiele("Bayern"); Ist.Wahr(g.Gemacht.Contains("berg/15_warten_absteigen"), "er stieg ab"); int i = g.Gemacht.IndexOf("berg/15_warten_absteigen"); var danach = g.Gemacht.Skip(i + 1).Where(x => x.StartsWith("berg/15_", StringComparison.Ordinal)).ToArray();
        Ist.Wahr(danach.All(x => x.StartsWith("berg/15_heim", StringComparison.Ordinal)), "nach dem Absteigen kam noch " + string.Join(", ", danach));
    }
    /// <summary>Punkt 107: Klappt es mit 16 nicht, hört man mit 17 am selben Ort nicht wörtlich dasselbe.</summary>
    [Pruefung] public static void Die_zweite_Pruefung_klingt_anders()
    {
        for (int nr = 0; nr < 6; nr++)
        {
            using var g = new GanzeKindheit(nr, true) { Nur = "16", Stark = true }; foreach (string w in new[] { "16_stelle_aufgeben", "16_stelle_versuchen" }) g.Will.Add(w); var je = new Dictionary<int, HashSet<string>>(); g.Gesehen = k => { if (k.Gezeigt == Seitennamen.AmBerg && k.Kern.Kindheit is { Lehrtour: { Plan.Id: "16", Jetzt: { } j } } kind) { if (!je.TryGetValue(kind.Alter, out var s)) je[kind.Alter] = s = new(); s.Add(j.Id + "|" + S(k.Werte["text"])); } };
            g.Spiele("Bayern"); if (je.Count < 2) continue; var a = je[16]; var b = je[17]; var gleich = a.Intersect(b).ToArray(); Console.WriteLine($"     {a.Count} und {b.Count} Karten, {gleich.Length} gleich"); Ist.Wahr(gleich.All(x => !x.StartsWith("treffen", StringComparison.Ordinal) && !x.StartsWith("heim_nicht", StringComparison.Ordinal)), "wörtlich gleich: " + string.Join(" / ", gleich)); return;
        }
        throw new PruefungFehlt("nie zweimal dort");
    }
}
