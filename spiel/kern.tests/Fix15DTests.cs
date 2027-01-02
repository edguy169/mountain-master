using System;
using System.Linq;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Leiten;
using System.Text.Json.Nodes;

namespace MountainMaster.Tests;

/// <summary>FIX-15 Teil D: die Reste vom Prototyp.</summary>
public static class Fix15DTests
{
    private static Expedition Ex(GanzeTour t) => t.Kern.Expedition!;

    /// <summary>F22: Auch Seile, an denen niemand hängt und um die sich keiner kümmert, reißen Lawinen, Eis und Steine weg.</summary>
    [Pruefung]
    public static void F22_Seile_ohne_Leute_reissen_auch()
    {
        using var t = Fix13BKnoepfeTests.Everest(3); var k = t.Kern; var g = k.Gelaende!; var fix = k.Unterwegs.Fixseile; var heute = Ex(t).Heute;
        // Seile an allen Routen außer der eigenen, dort kommt in diesen Wochen niemand vorbei
        var eigene = Ex(t).Plan; int stellen = 0;
        foreach (var r in g.Routen)
            foreach (var st in Weg.Auf(g, r, k.Unterwegs.Regeln).Stellen.Where(s => s.Klettern)) { fix.Lege(st, heute); stellen++; }
        var felder = fix.Stuecke.Select(s => s.Nr).ToHashSet(); int vorher = felder.Count;
        Fix13BKnoepfeTests.Tage(t, 30);
        int noch = fix.Stuecke.Count(s => felder.Contains(s.Nr));
        Console.WriteLine($"       {stellen} Stellen, {vorher} Stücke, nach {Ex(t).Heute.DayNumber - heute.DayNumber} Tagen noch {noch}");
        Ist.Wahr(noch < vorher * .97, "in 30 Tagen nimmt der Berg einen Teil mit");
    }

    /// <summary>F23: Kein Leiter schickt jemanden allein ohne Seil über Spalten, zu zweit geht es.</summary>
    [Pruefung]
    public static void F23_Niemand_allein_ueber_Spalten()
    {
        int nichtAllein = 0, zuZweit = 0;
        foreach (int saat in new[] { 3, 4, 5 })
        {
            foreach (int wieviele in new[] { 1, 2 })
            {
                using var t = Fix13BKnoepfeTests.Everest(saat); var x = Ex(t); var wer = x.Da.Where(l => !l.M.Spieler && !l.Hochtraeger && l.Wo == 0 && l.Nummer != x.Leiter).Take(wieviele).Select(l => l.Nummer).ToArray();
                x.Tag(wer.Select(n => new Tagesauftrag(n, Tagwerk.Runde, 0, 1, 7)).ToArray());
                int oben = wer.Count(n => x.Von(n).Wo > 0 || x.Von(n).Runden > 0);
                Console.WriteLine($"       Saat {saat}, {wieviele} geschickt: {oben} gegangen, Spalten {x.Berg.SpaltenOhneSeil(1, x.Heute)}");
                if (wieviele == 1) nichtAllein += oben; else zuZweit += oben;
            }
        }
        Ist.Gleich(0, nichtAllein, "allein geht keiner über die Spalten");
        Ist.Wahr(zuZweit > 0, "zu zweit schon");
    }

    /// <summary>F23: Auf der Seite steht der Grund, und der Knopf OK schickt ihn nicht los.</summary>
    [Pruefung]
    public static void F23_Die_Seite_nennt_den_Grund()
    {
        using var t = Fix13BKnoepfeTests.Everest(3); var x = Ex(t); t.Klick("aendern", ("gruppe", 1));
        var auf = t.Werte["am_berg"]!.AsArray()[0]!; string grund = (string)auf["warnung"]!;
        Console.WriteLine($"       {auf["name"]}: {grund}");
        Ist.Wahr(grund.StartsWith("Not alone, ", StringComparison.Ordinal), "der Grund steht an der Aufgabe");
        t.Klick("aufgabe", ("id", (string)auf["id"]!)); t.Klick("fertig");
        Ist.Gleich(MountainMaster.Kern.Seiten.Seitennamen.Morgen, t.Drueber ?? t.Seite, "OK schickt ihn nicht los");
    }

    /// <summary>F30: Funk hängt am Jahr und ist im Sturm halb so gut.</summary>
    [Pruefung]
    public static void F30_Funk_je_Jahr_und_Sturm()
    {
        using var t = Fix13BKnoepfeTests.Everest(3); var x = Ex(t); var jahr = t.Kern.Welt!.Jahr;
        Console.WriteLine($"       Jahr {jahr.Jahr}: je Versuch {x.FunkKommtDurch:0.00}, Meldung {x.FunkChance(false):0.000}, im Sturm {x.FunkChance(true):0.000}");
        Ist.Wahr(x.FunkKommtDurch == jahr.FunkspruchKommtDurch, "der Wert des Jahres");
        Ist.Wahr(x.FunkChance(true) < x.FunkChance(false) - .02, "im Sturm kommt weniger durch");
    }
}
