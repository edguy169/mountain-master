using System.Text.Json.Nodes;

namespace Red5;

/// <summary>Gruppe zusammenstellen, zurück zum Ziel und den Stil einmal ganz durchblättern: was bleibt?</summary>
public static class StilProbe
{
    public static void Lauf(int ab, int zahl)
    {
        int betroffen = 0, gruppeWeg = 0, freiBleibt = 0, flaschenWeg = 0, traegerAnders = 0;
        foreach (var gegend in new[] { "massiv_01_everest", "massiv_07_matterhorn" })
            for (int saat = ab; saat < ab + zahl; saat++)
            {
                using var t = new Zwilling(saat, false);
                t.Aufbau = () =>
                {
                    string Z(string n) => t.Zustand[n]?.ToJsonString().Trim('"');
                    int Zahl() => t.Zustand["Teams"][0]["Leute"].AsArray().Count;
                    string Namen() => string.Join("/", t.Zustand["Teams"][0]["Leute"].AsArray().Select(x => x.GetValue<int>()));
                    void Stil() => t.Klick("zeile_aendern", ("zeile", "stil"), ("richtung", 1));
                    void Bild(string wo) { if (saat == ab) Console.WriteLine($"  {wo}: stil={Z("Stil")} frei={Z("Frei")} flaschen={Z("Flaschen")} träger={Z("Hochtraeger")} Gruppe={Namen()}"); }
                    t.Klick("gegend"); t.Klick("nehmen", ("gegend", gegend), ("berg", ""));
                    for (int i = 0; i < 6 && Z("Stil") != "3"; i++) Stil();
                    t.Klick("weiter"); t.Klick("team_wuerfeln"); for (int i = 0; i < 40 && Zahl() < 5; i++) t.Klick("gewuerfelt");
                    t.Klick("zurueck");
                    if (Z("Stil") != "3") for (int i = 0; i < 6 && Z("Stil") != "3"; i++) Stil();
                    if (Z("Flaschen") == "false" && Z("Stil") == "0") t.Klick("zeile_aendern", ("zeile", "flaschen"), ("richtung", 1));
                    int vorher = Zahl(); string frei = Z("Frei"); Bild("vor dem Blättern");
                    int k = 0; do { Stil(); Bild("Pfeil " + ++k); } while (Z("Stil") != "3" && k < 8);
                    betroffen++; if (Zahl() < vorher) gruppeWeg++; if (frei != Z("Frei")) freiBleibt++;
                    throw new Fertig();
                };
                try { t.Spiele(); } catch (Fertig) { }
                if (saat == ab) Console.WriteLine($"  ({gegend})");
            }
        Console.WriteLine($"{betroffen} Proben: Gruppe geschrumpft {gruppeWeg}, „frei“ umgestellt {freiBleibt}");
    }
    private sealed class Fertig : Exception { }
}
