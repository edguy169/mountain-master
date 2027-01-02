using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Seiten;
using MountainMaster.Kern.Seiten.Karriere;
using MountainMaster.Tests.Karriere.Fix11;

namespace MountainMaster.Tests.Seiten;

/// <summary>Ein echter Tod am Berg, über die Knöpfe gespielt: vom Rucksack bis zum Rückblick, zu „What happened after“ und weiter als eigenes Kind (Nacharbeit zu WM-SEITEN C, Punkt 9).</summary>
public static class TodAmBergTests
{
    [Pruefung]
    public static void Bis_zum_Rueckblick_und_weiter_als_eigenes_Kind()
    {
        for (int nr = 1; nr <= 12; nr++) if (Spiele(nr, false)) { Ist.Wahr(Spiele(nr, true), "dieselbe Tour noch einmal"); return; } Ist.Wahr(false, "in zwölf Versuchen ist niemand gestorben");
    }

    private static bool Spiele(int nr, bool alsKind)
    {
        using var t = new GanzeTour(nr, k => Karrierestart.Bringe(k, "tod"), Console.Out); var k = t.Kern.Karrierewelt!; int ich = k.Spieler, geld = k.Geld.Konto(ich); string berg = k.SpielerAmBerg!.Ziel; t.Klick("seite", ("id", Karriereseitennamen.Reise));
        for (int i = 0; i < 60 && t.Seite != Seitennamen.Packliste; i++) { if (t.Drueber is not null) { t.Klick("antwort", ("nr", 0)); continue; } var b = t.Werte["bloecke"]!.ToJsonString(); t.Klick("knopf", ("id", b.Contains("\"zum_berg\"") ? "zum_berg" : b.Contains("\"wahl0\"") ? "wahl0" : b.Contains("\"da\",\"text\"") ? "da" : b.Contains("\"packen\"") ? "packen" : (b.Contains("tag_gehen", StringComparison.Ordinal) ? "tag_gehen" : "ein_tag"))); }
        t.Klick("los"); bool bericht = t.BisZumBericht(); if (!bericht || !t.Kern.Koerper(ich).Tot) { Console.WriteLine($"  Versuch {nr}: Bericht {bericht}, er lebt"); return false; }
        Console.WriteLine($"  Versuch {nr}: " + string.Join("; ", t.Werte["zeilen"]!.AsArray().Select(z => $"{z!["name"]}: {z["wert"]}"))); Ist.Wahr(!t.Werte["danach"]!["geht"]!.GetValue<bool>(), "auf dem Bericht steht noch nicht, was danach geschah"); t.Klick("neue_tour");
        for (int i = 0; i < 30 && t.Seite != Karriereseitennamen.Ende; i++) { if (t.Drueber is not null) { t.Klick("antwort", ("nr", 0)); continue; } t.Klick("weiter", ("tage", 1)); }
        k = t.Kern.Karrierewelt!; Ist.Gleich(Karriereseitennamen.Ende, t.Seite, "der Rückblick"); Ist.Wahr(!k.SpielerLebt, "er ist tot"); string schluss = t.Werte["wer"]!["schluss"]!.GetValue<string>(); Console.WriteLine("  " + schluss); Ist.Wahr(schluss.Contains("the Eiger"), "mit Artikel: " + schluss);
        var th = (Seitenthema)k.Seiten; Ist.Wahr(th.Nachspiel.Count > 0, "was danach geschah, ist gerechnet"); foreach (var z in th.Nachspiel) Console.WriteLine($"  danach {z.Tag}: {k.Kern.Texte.Hole(z.Text)}"); Ist.Wahr(!t.Werte["danach"]!["geht"]!.GetValue<bool>(), "erst nach dem Beenden");
        // Der Bericht der letzten Tour bleibt zum Nachlesen
        var tour = k.Ruhm.TourenVon(ich).Last(); Ist.Gleich(berg, tour.Ziel, "steht im Tourenbuch"); var buch = th.Bericht(ich, tour.Ziel, tour.Tag); Ist.Wahr(buch is { Zeilen.Length: > 0, Teile.Length: > 0 }, "mit Bericht und Tagebuch"); Console.WriteLine($"  Bericht: {buch!.Zeilen.Length} Zeilen, Tagebuch: {buch.Teile.Sum(x => x.Zeilen.Length)} Sätze an {buch.Teile.Length} Tagen");
        t.Klick("ich"); Ist.Gleich(Karriereseitennamen.Leute, t.Seite, "seine Seite"); t.Klick("reiter", ("id", "geschichte")); int zeile = t.Werte["geschichte"]!["zeilen"]!.AsArray().Select(z => z!["nr"]!.GetValue<int>()).Max(); t.Klick("lesen", ("nr", zeile)); Ist.Wahr(t.Werte["tour"]!["teile"]!.AsArray().Count == buch.Teile.Length, "das Tagebuch liegt auf dem Blatt"); t.Klick("rueckblick");
        string stand = Karriere.Weltprobe.Stand(k); int danach = ((Seitenthema)Karriere.Weltprobe.NachDemLaden(k).Seiten).Berichte.Count; Ist.Gleich(th.Berichte.Count, danach, "auch nach dem Laden");
        if (!alsKind) { t.Klick("beenden"); t.Klick("beenden"); Ist.Wahr(t.Werte["danach"]!["geht"]!.GetValue<bool>(), "jetzt geht es"); t.Klick("danach"); Ist.Gleich(th.Nachspiel.Count, t.Werte["danach"]!["zeilen"]!.AsArray().Count, "alles steht da"); return true; }
        // Weiter als eigenes Kind
        var kind = k.Ruhm.Nachfolger.First(); string heisst = k.Leute.Kind(ich, kind.Nummer)!.Name; t.Klick("kind", ("nr", kind.Nummer)); var w = t.Kern.Karrierewelt!; Ist.Wahr(w.SpielerLebt && w.Spieler != ich && w.Leute.Elternteil(w.Spieler) == ich, "er spielt als sein Kind weiter"); Ist.Gleich(heisst, w.Bestand[w.Spieler].Kletterer.Vorname, "und es heißt wie auf dem Knopf");  Console.WriteLine($"  weiter als {w.Bestand[w.Spieler].Name}, {w.Bestand.Alter(w.Spieler)}, der Vater hatte {geld} M, sie hat {w.Geld.Konto(w.Spieler)} M"); return true;
    }
}
