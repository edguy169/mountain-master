using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Karriere.Leute;
using MountainMaster.Kern.Seiten;

namespace MountainMaster.Tests.Fix15;

/// <summary>FIX-15 A, die Punkte zur Kindheit, über die echten Seiten gespielt.</summary>
public static class KindheitFix15Tests
{
    private static int Antworten(GanzeKindheit g) => g.Werte["antworten"]!.AsArray().Count;
    private static void Antwort(GanzeKindheit g, int nr) => g.Klick("antwort", ("nr", nr));

    /// <summary>F04: Der selbst gesetzte Plan gilt schon für das Jahr von 13 auf 14.</summary>
    [Pruefung] public static void Der_eigene_Trainingsplan_zaehlt_sofort()
    {
        (double Fels, double Eis) Nach(string zeile)
        {
            using var g = new GanzeKindheit(1, true, null, "de"); g.Spiele("Bayern", touren: false, bis: "wochenplan"); var k = g.Kern.Kindheit!;
            for (int i = 0; i < 12; i++) g.Klick("zeile_aendern", ("zeile", zeile), ("richtung", 1));
            Antwort(g, 0); Ist.Gleich(14, k.Alter, "ein Jahr weiter"); Ist.Gleich(12.0, k.Training.Sum(), "der Plan bleibt stehen");
            return (k.Koennen(Faehigkeit.Fels), k.Koennen(Faehigkeit.Eis));
        }
        var fels = Nach("fels"); var eis = Nach("eis");
        Ist.Wahr(fels.Fels > eis.Fels && eis.Eis > fels.Eis, $"mit 14 ist es egal, was man trainiert hat: nur Fels {fels.Fels:0.00}/{fels.Eis:0.00}, nur Eis {eis.Fels:0.00}/{eis.Eis:0.00}");
    }

    /// <summary>F05: Vor „jeden freien Tag, das Schwerste, allein“ warnt der Mentor und fragt noch einmal. Alles andere geht wie vorher.</summary>
    [Pruefung] public static void Vor_der_gefaehrlichsten_Wahl_warnt_der_Mentor()
    {
        foreach (var (nochmal, sprache) in new[] { (false, "de"), (true, "en") })
        {
            using var g = new GanzeKindheit(1, true, null, sprache); g.Spiele("Bayern", touren: false, bis: "wie_oft_15"); var k = g.Kern.Kindheit!; Ist.Wahr(k.Freund != 0, "der Freund lebt");
            Antwort(g, 2); Antwort(g, 2); Ist.Gleich("mit_wem_15", k.Jetzt!.Kennung, "vor der letzten Frage");
            Antwort(g, 1); Ist.Gleich(15, k.Alter, "noch ist nichts geschehen"); Ist.Gleich("mit_wem_15", k.Jetzt!.Kennung, "er fragt noch einmal");
            string text = g.Werte["text"]!.ToJsonString(); Ist.Wahr(text.Contains(g.Kern.Kartei[k.Mentor].Vorname, StringComparison.Ordinal), "der Mentor warnt: " + text); Ist.Gleich(2, Antworten(g), "trotzdem oder neu");
            if (nochmal) { Antwort(g, 1); Ist.Gleich("wie_oft_15", k.Jetzt!.Kennung, "zurück zur ersten Frage"); Ist.Gleich(3, Antworten(g), "wie oft"); }
            else { Antwort(g, 0); Ist.Wahr(k.Stand == Kindheitsstand.Gestorben || k.Alter == 16, "er bleibt dabei"); }
        }
        // Wer anders wählt, wird nicht gefragt
        foreach (var (oft, schwer, wem) in new[] { (2, 2, 0), (2, 1, 1), (1, 2, 1) })
        {
            using var g = new GanzeKindheit(1, true, null, "de"); g.Spiele("Bayern", touren: false, bis: "wie_oft_15"); var k = g.Kern.Kindheit!;
            Antwort(g, oft); Antwort(g, schwer); Antwort(g, wem); Ist.Wahr(k.Stand == Kindheitsstand.Gestorben || k.Jetzt!.Kennung != "mit_wem_15", $"ohne Warnung weiter bei {oft} {schwer} {wem}");
        }
    }
}
