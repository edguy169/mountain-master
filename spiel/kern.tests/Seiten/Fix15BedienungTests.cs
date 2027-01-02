using System.Linq;
using System.Text.Json.Nodes;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Seiten;

namespace MountainMaster.Tests;

/// <summary>FIX-15 C: Bedienung auf der Expedition.</summary>
public static class Fix15BedienungTests
{
    private static string S(JsonNode? n) => n!.GetValue<string>();
    private static Expedition Ex(GanzeTour t) => t.Kern.Expedition!;
    private static Expeditionsteilnehmer Ich(GanzeTour t) => Ex(t).Da.First(p => p.M.Spieler);
    private static string[] Ids(GanzeTour t, string feld) => t.Werte[feld]!.AsArray().Where(a => a!["grund"] is null || S(a!["grund"]).Length == 0).Select(a => S(a!["id"])).ToArray();

    /// <summary>Öffnet das Blatt der Gruppe mit der eigenen Figur und wählt nur sie.</summary>
    private static void NurIch(GanzeTour t)
    {
        t.Zeig("expedition"); var ich = Ich(t);
        var nr = t.Werte["gruppen"]!.AsArray().First(g => g!["aendern"]!.GetValue<bool>() && g!["leute"]!.ToJsonString().Contains(ich.M.Wer.Vorname))!["nr"]!; t.Klick("aendern", ("gruppe", nr.DeepClone()));
        string selbst = ich.Nummer.ToString(); bool An(string id) => t.Werte["leute"]!.AsArray().Any(l => S(l!["id"]) == id && l!["an"]!.GetValue<bool>());
        if (!An(selbst)) t.Klick("person", ("id", selbst)); foreach (var l in t.Werte["leute"]!.AsArray().Select(l => S(l!["id"])).ToArray()) if (l != selbst && An(l)) t.Klick("person", ("id", l));
    }

    [Pruefung]
    public static void Fund_19_Der_Haken_fuer_ruhige_Tage_fuellt_die_Liste()
    {
        using var t = Fix13BKnoepfeTests.Everest(3); NurIch(t);
        var id = Ids(t, "im_lager").FirstOrDefault(i => (Tagwerk)int.Parse(i.Split('_')[0]) is not (Tagwerk.Ruhen or Tagwerk.Reden or Tagwerk.MutMachen or Tagwerk.StreitKlaeren or Tagwerk.Erkunden)) ?? throw new PruefungFehlt("nichts zu tun im Lager");
        var was = (Tagwerk)int.Parse(id.Split('_')[0]); t.Klick("aufgabe", ("id", id)); if (!t.Werte["ruhig"]!.GetValue<bool>()) t.Klick("ruhig"); t.Klick("fertig");
        Ist.Wahr(Ich(t).Dauerliste.Contains(was), $"{was} steht auf der Liste");
        NurIch(t); var zeile = t.Werte["im_lager"]!.AsArray().First(a => S(a!["id"]) == id)!; Ist.Gleich("on quiet days", S(zeile["zeit"]), "man sieht, was auf der Liste steht");
        t.Klick("fertig"); t.Lade(); Ist.Wahr(Ich(t).Dauerliste.Contains(was), "auch nach dem Laden");
        NurIch(t); t.Klick("aufgabe", ("id", id)); if (t.Werte["ruhig"]!.GetValue<bool>()) t.Klick("ruhig"); t.Klick("fertig"); Ist.Wahr(!Ich(t).Dauerliste.Contains(was), "ohne Haken wieder weg");
    }

    [Pruefung]
    public static void Fund_15_Anpassen_wird_angeboten_wenn_das_naechste_Lager_steht()
    {
        using var t = Fix13BKnoepfeTests.Everest(5); Fix13BKnoepfeTests.Tage(t, 12); var ich = Ich(t); var x = Ex(t);
        for (int i = 0; i < 30 && Ich(t).Wo > 0; i++) Fix13BKnoepfeTests.Tage(t, 1);
        x = Ex(t); ich = Ich(t); Ist.Wahr(ich.Wo == 0 && x.Lager[1].Steht, "er ist unten, Lager 1 steht");
        Fix13BKnoepfeTests.Setze(ich, "Runden", 7); NurIch(t);                                          // er braucht keine Runde mehr, will aber
        Ist.Wahr(Ids(t, "am_berg").Contains($"{(int)Tagwerk.Runde}_1"), "Anpassen steht zur Wahl: " + string.Join(" ", Ids(t, "am_berg")));
    }

    [Pruefung]
    public static void Fund_25_Die_erste_Runde_kann_auf_den_Nachbarberg_gehen()
    {
        using var t = Fix13BKnoepfeTests.Everest(3); var x = Ex(t); Fix13BKnoepfeTests.Setze(x, "Leiter", Ich(t).Nummer); t.Zeig("expedition"); t.Klick("plan");
        var zeile = t.Werte["zeilen"]!.AsArray().FirstOrDefault(z => S(z!["id"]) == "nachbar") ?? throw new PruefungFehlt("keine Zeile zum Nachbarberg");
        t.Klick("aendern", ("id", "nachbar")); var wert = S(t.Werte["zeilen"]!.AsArray().First(z => S(z!["id"]) == "nachbar")!["wert"]); Console.WriteLine($"       {wert}");
        Ist.Wahr(wert.StartsWith("Acclimatise on ", System.StringComparison.Ordinal), wert); t.Lade(); Ist.Wahr(Ex(t).Nachbar is not null, "auch nach dem Laden"); t.Zeig("expedition");
        var drueben = new HashSet<int>(); var angepasst = new HashSet<int>();
        for (int i = 0; i < 30 && angepasst.Count == 0; i++) { Fix13BKnoepfeTests.Tage(t, 1); foreach (var p in Ex(t).Da) { if (p.AmNachbarn) { drueben.Add(p.Nummer); Ist.Gleich(0, p.Wo, "er schläft nicht in unseren Lagern"); } else if (drueben.Contains(p.Nummer) && p.Runden > 0) angepasst.Add(p.Nummer); } if (i == 1) t.Lade(); }
        Console.WriteLine($"       drüben {drueben.Count}, angepasst {angepasst.Count}"); Ist.Wahr(drueben.Count > 0, "jemand geht hinüber"); Ist.Wahr(angepasst.Count > 0, "und kommt angepasst zurück");
    }
}
