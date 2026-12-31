namespace MountainMaster.Tests;

public static class ZielGewichtTests
{
    /// <summary>Gipfel, Route und Beides dürfen nicht gleich wirken (P183): jede Wahl gibt am Berg andere Gewichte.</summary>
    [Pruefung] public static void Gipfel_Route_und_Beides_wiegen_verschieden()
    {
        var gesehen = new System.Collections.Generic.List<string>();
        for (int klicks = 0; klicks < 4; klicks++)
        {
            using var t = new GanzeTour(1); Spieltest.StelleEin(t, Spieltest.Plaene["everest"]);
            bool Ziel() => t.Werte["zeilen"] is System.Text.Json.Nodes.JsonArray z && System.Linq.Enumerable.Any(z, x => x!["id"]?.GetValue<string>() == "worum");
            int zurueck = 0; while (!Ziel() && zurueck < 5) { t.Klick("zurueck"); zurueck++; }
            for (int i = 0; i < klicks; i++) t.Klick("zeile_aendern", ("zeile", "worum"), ("richtung", 1));
            for (int i = 0; i < zurueck; i++) t.Klick("weiter");
            t.Klick("los"); gesehen.Add(t.Kern.Expedition!.Gewichte.ToString()!);
        }
        System.Console.WriteLine(string.Join(" | ", gesehen));
        Ist.Gleich(4, System.Linq.Enumerable.Count(System.Linq.Enumerable.Distinct(gesehen)), "vier Wahlen, vier verschiedene Gewichte");
    }
}
