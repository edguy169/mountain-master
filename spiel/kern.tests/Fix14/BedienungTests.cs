using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Seiten;
using static MountainMaster.Tests.SeitenTests;

namespace MountainMaster.Tests.Fix14;

/// <summary>Bedienung und Anzeige aus FIX-14, soweit der Kern sie bestimmt. Was nur die Oberfläche zeigt, prüft probe_fix14.py.</summary>
public static class Fix14BedienungTests
{
    private static JsonObject Pfeil(string zeile, int richtung) => new() { ["zeile"] = zeile, ["richtung"] = richtung };
    private static string Wert(Spieler s, string id) => s.Werte("ziel")["zeilen"]!.AsArray().FirstOrDefault(z => z!["id"]!.GetValue<string>() == id)?["wert"]?.GetValue<string>() ?? "";

    /// <summary>Punkt 93: In jeder Zeile bringt der linke Pfeil zurück, was der rechte geändert hat.</summary>
    [Pruefung]
    public static void Der_linke_Pfeil_geht_in_jeder_Zeile_zurueck()
    {
        using var s = new Spieler(null, 7); s.Sende("start", "neue_tour"); int mehr = 0; foreach (string id in s.Werte("ziel")["zeilen"]!.AsArray().Where(z => z!["frei"]!.GetValue<bool>()).Select(z => z!["id"]!.GetValue<string>()).ToArray())
        {
            string erst = Wert(s, id); s.Sende("ziel", "zeile_aendern", Pfeil(id, 1)); string dann = Wert(s, id); s.Sende("ziel", "zeile_aendern", Pfeil(id, -1)); Ist.Gleich(erst, Wert(s, id), id + ": vor und wieder zurück"); if (dann != erst) mehr++;
        }
        Ist.Wahr(mehr >= 6, "genug Zeilen bewegen sich");
    }

    /// <summary>Punkt 94: Solo bleibt Solo, auch wenn man sich die anderen Stile ansieht.</summary>
    [Pruefung]
    public static void Wer_allein_gehen_will_bleibt_allein_wenn_er_durch_die_Stile_blaettert()
    {
        foreach (bool ohneSeil in new[] { false, true }) foreach (int richtung in new[] { 1, -1 })
        {
            using var s = new Spieler(null, 7); s.Sende("start", "neue_tour"); s.Sende("ziel", "zeile_aendern", Pfeil("gebiet", 1)); for (int i = 0; i < 6 && Wert(s, "solo").Length == 0; i++) s.Sende("ziel", "zeile_aendern", Pfeil("stil", 1)); s.Sende("ziel", "zeile_aendern", Pfeil("solo", 1)); if (ohneSeil) s.Sende("ziel", "zeile_aendern", Pfeil("freisolo", 1)); string solo = Wert(s, "solo"), seil = Wert(s, "freisolo"), stil = Wert(s, "stil"); int n = 0;
            do { s.Sende("ziel", "zeile_aendern", Pfeil("stil", richtung)); n++; } while (Wert(s, "stil") != stil && n < 9); Ist.Wahr(n > 1, "es gibt andere Stile"); Ist.Gleich(solo, Wert(s, "solo"), "Solo ist noch gewählt"); Ist.Gleich(seil, Wert(s, "freisolo"), "und ob mit oder ohne Seil"); Ist.Gleich(1, s.Kern.Werte.Stand()["vorher"]!["Teams"]![0]!["Leute"]!.AsArray().Count, "er ist allein");
        }
    }
}
