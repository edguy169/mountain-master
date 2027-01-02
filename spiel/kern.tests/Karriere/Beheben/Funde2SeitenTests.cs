using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Seiten;
using MountainMaster.Kern.Seiten.Karriere;
using MountainMaster.Tests.Seiten;

namespace MountainMaster.Tests.Karriere.Beheben;

/// <summary>WM-FUNDE Teil 2: Anzeige und Speichern, über die echten Knöpfe.</summary>
public static class Funde2SeitenTests
{
    private static GanzeTour Heim() => new(1, k => Karrierestart.Bringe(k, "heim"));
    private static void Zu(GanzeTour t) { for (int i = 0; i < 20 && t.Drueber == Karriereseitennamen.Frage; i++) t.Klick("schliessen"); }
    private static void Seite(GanzeTour t, string id) { Zu(t); t.Klick("seite", ("id", id)); Zu(t); }
    private static void Arbeit(GanzeTour t) { Seite(t, Karriereseitennamen.Zuhause); t.Klick("knopf", ("id", "zu_arbeit")); Zu(t); }
    private static JsonNode[] Bloecke(GanzeTour t) => t.Werte["bloecke"]!.AsArray().Select(b => b!).ToArray();
    private static JsonNode[] Knoepfe(GanzeTour t) => Bloecke(t).SelectMany(b => b["knoepfe"]!.AsArray().Concat(b["zeilen"]!.AsArray().SelectMany(z => z!["knoepfe"]!.AsArray()))).Concat(t.Werte["oben"]?.AsArray() ?? new JsonArray()).Select(x => x!).ToArray();
    private static JsonNode? Knopf(GanzeTour t, string id) => Knoepfe(t).FirstOrDefault(x => (string)x["id"]! == id);
    private static void Druecke(GanzeTour t, string id) { Zu(t); t.Klick("knopf", ("id", id)); }

    /// <summary>O F36: Wer die Seite verlässt oder Zeit vergehen lässt, hat auf „Really?“ Nein gesagt.</summary>
    [Pruefung]
    public static void Die_Nachfrage_verfaellt_beim_Weggehen()
    {
        using var t = Heim(); Arbeit(t); var k = t.Kern.Karrierewelt!; var beruf = k.Geld.Beruf(k.Spieler);
        Ist.Wahr(Knopf(t, "kuendigen") is not null, "er hat Arbeit"); Druecke(t, "kuendigen"); Ist.Gleich("warn", (string)Knopf(t, "kuendigen")!["ton"]!, "fragt nach");
        Arbeit(t); Ist.Gleich("", (string)Knopf(t, "kuendigen")!["ton"]!, "nach dem Weggehen fragt er nicht mehr");
        Druecke(t, "kuendigen"); t.Klick("weiter", ("tage", 1)); Zu(t); Arbeit(t); Ist.Gleich("", (string)Knopf(t, "kuendigen")!["ton"]!, "auch nach einem Tag nicht"); Ist.Gleich(beruf, k.Geld.Beruf(k.Spieler), "nichts gekündigt");
    }

    /// <summary>O F20: Nach einem Knopf, der etwas ändert, fragt Beenden nach.</summary>
    [Pruefung]
    public static void Nach_einem_Knopf_fragt_Beenden()
    {
        using var t = Heim(); Arbeit(t); var k = t.Kern.Karrierewelt!;
        Druecke(t, "kuendigen"); Ist.Wahr(t.Kern.Speichere(), "gespeichert, während er noch fragt"); Druecke(t, "kuendigen");
        Ist.Wahr(!t.Kern.Beende() && t.Kern.Rueckfrage is { Art: Rueckfragenart.Beenden }, "fragt nach dem Kündigen");
    }

    /// <summary>O F6: Wer die Wochenseite verlässt, ohne zu behalten, sieht danach wieder, was wirklich gilt.</summary>
    [Pruefung]
    public static void Der_Wochenentwurf_verfaellt_beim_Weggehen()
    {
        using var t = Heim(); Seite(t, Karriereseitennamen.Zuhause); Druecke(t, "zu_woche"); Zu(t); var k = t.Kern.Karrierewelt!; var vorher = k.Kalender.Woche.ToArray();
        var wahl = Bloecke(t).First(b => (string)b["id"]! == "wahl")["wahl"]!.AsArray().SelectMany(w => w!["knoepfe"]!.AsArray()).First(x => !(bool)x!["an"]! && (string)x["grund"]! == "")!;
        Druecke(t, (string)wahl["id"]!); Ist.Wahr(Knopf(t, "behalten") is not null, "ein Entwurf"); Seite(t, Karriereseitennamen.Zuhause); Druecke(t, "zu_woche"); Zu(t); Ist.Wahr(Knopf(t, "behalten") is null, "nach dem Weggehen gilt wieder die alte Woche"); Ist.Wahr(vorher.SequenceEqual(k.Kalender.Woche), "nichts geändert");
    }
}
