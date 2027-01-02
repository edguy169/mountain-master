using MountainMaster.Kern;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Tests;

/// <summary>FIX-18 Teil B: Anlässe für Vertrauen und verlassene Zelte.</summary>
public static class Fix18BTests
{
    [Pruefung]
    public static void Verlassene_Zelte_trifft_der_Berg()
    {
        using var t = Fix13BKnoepfeTests.Everest(3); var k = t.Kern; var g = k.Gelaende!; var heute = k.Expedition!.Heute;
        var welt = k.Unterwegs.Welt;
        // Die Felder, über die in zwei Monaten von selbst etwas kommt, und eine Kontrolle ohne den Berg
        var treffer = new List<(int Feld, DateOnly Wann)>();
        for (int f = 0; f < g.N && treffer.Count < 20; f += 997)
            for (int d = 1; d <= 60; d++) if (k.Unterwegs.TrifftLager(f, heute.AddDays(d))) { treffer.Add((f, heute.AddDays(d))); break; }
        Ist.Wahr(treffer.Count >= 5, $"Felder mit Lawine oder Eis: {treffer.Count}");
        var buch = new Lagerbuch(welt, k.Lagerregeln, .04) { Herunter = k.Unterwegs.TrifftLager };
        var ohne = new Lagerbuch(welt, k.Lagerregeln, .04);
        int weg = 0;
        foreach (var (f, wann) in treffer)
        {
            var a = buch.Baue(f, 1, heute, 1); var b = ohne.Baue(f, 1, heute, 1);
            buch.HoleNach(a, wann.AddDays(-0)); buch.HoleNach(a, wann.AddDays(1)); ohne.HoleNach(b, wann.AddDays(1));
            if (a.Weg) weg++;
            Ist.Wahr(a.Weg, "leeres Zelt ist nach dem Tag weg");
        }
        Console.WriteLine($"       {treffer.Count} Felder, {weg} Zelte weg, ohne Berg {ohne.Alle.Count(l => l.Weg)}");
    }

    [Pruefung]
    public static void Alte_Lager_laden_und_werden_weiter_gerechnet()
    {
        using var t = Fix13BKnoepfeTests.Everest(3); var k = t.Kern; var heute = k.Expedition!.Heute;
        var buch = new Lagerbuch(k.Unterwegs.Welt, k.Lagerregeln, .04);
        var a = buch.Baue(1000, 1, heute, 2);
        var o = (System.Text.Json.Nodes.JsonObject)buch.Speichern().DeepClone();
        var neu = new Lagerbuch(k.Unterwegs.Welt, k.Lagerregeln, .04); neu.Laden(o);
        var b = neu[a.Nr];
        Ist.Wahr(!b.Weg && b.WegAm == 0 && b.Zelte.Count == 2, "alter Stand ohne neue Felder");
    }
}
