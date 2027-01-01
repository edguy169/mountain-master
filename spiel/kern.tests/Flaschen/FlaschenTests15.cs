using System.Text.Json;
using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Karriere.Geld;
using MountainMaster.Kern.Leiten;
using MountainMaster.Tests.Karriere;
using MountainMaster.Tests.Karriere.Geld;
using MountainMaster.Tests.Leiten;

namespace MountainMaster.Tests;

/// <summary>EICHEN-P Punkte 1 bis 3: Jeder entscheidet für sich, ob er mit oder ohne Flasche geht, und gemischte Teams gehen. Vorher gab es das nur für alle oder keinen.</summary>
public static class Flaschen15Tests
{
    private static Person P(int nr, int hoehe, int ausdauer, Wesen w = Wesen.Keines, double vertraut = 50) => new(Enumerable.Range(0, 10).Select(i => i == (int)Faehigkeit.Hoehe ? (double)hoehe : i == (int)Faehigkeit.Ausdauer ? ausdauer : 6).ToArray()) { Nummer = nr, Wesen = w, Vertraut = _ => vertraut };
    private static void Setze(object von, string name, object wert) => von.GetType().GetProperty(name)!.SetValue(von, wert);
    private const double Everest = 8849, Annapurna = 8091;

    /// <summary>Punkt 3: Mit 8 gehen am Everest nur die, die viel in Kauf nehmen, die meisten erst mit 9, Vorsichtige auch dann lieber mit. Planung und Expedition fragen dieselbe Stelle.</summary>
    [Pruefung]
    public static void Ab_wann_einer_ohne_geht_haengt_an_seinem_Charakter()
    {
        var f = KletterHilfe.Kern.Flaschenwahl; foreach (var (w, ab) in new[] { (Wesen.Waghalsig, 8), (Wesen.Ehrgeizig, 8), (Wesen.Keines, 9), (Wesen.Stur, 9), (Wesen.Vorsichtig, 11) }) for (int k = 5; k <= 10; k++) Ist.Gleich(k >= ab, f.WillOhne(P(1, k, k, w), Everest), $"{w} mit {k} und {k}");
        Ist.Wahr(!f.WillOhne(P(1, 9, 7, Wesen.Waghalsig), Everest) && !f.WillOhne(P(1, 10, 7), Everest) && f.WillOhne(P(1, 9, 9), Everest), "auch die Ausdauer zählt"); Ist.Wahr(f.WillOhne(P(1, 6, 3), Annapurna) && !f.WillOhne(P(1, 5, 9, Wesen.Waghalsig), Annapurna), "am kleinen Achttausender gilt Höhe 6");
        var k2 = Weltprobe.Neu(20); foreach (var (w, name) in new[] { (Wesen.Waghalsig, "waghalsig"), (Wesen.Keines, ""), (Wesen.Vorsichtig, "vorsichtig") }) foreach (int punkte in name == "vorsichtig" ? new[] { 7, 8 } : new[] { 5, 8 }) { var x = Geldprobe.Mensch(k2.Kern, "GERMAN", "München", 30, name.Length == 0 ? Array.Empty<string>() : new[] { name }); for (int i = 0; i < 10; i++) x.Koennen[i] = (byte)punkte; k2.Bestand.Nimm(x); ((Geldthema)k2.Geld).BeginneMit(x.Nummer, Berufe.Buero, 5000); int nr = x.Nummer; Ist.Gleich(f.WillOhne(P(1, punkte, punkte, w), 8167), k2.Planung.WasDenktEr(nr, Kern.Karriere.Kopfblock.OhneFlasche, 8167) == Kern.Karriere.Ansicht.WillEs, $"die Planung sagt bei {name} mit {punkte} dasselbe"); }
    }

    /// <summary>Punkt 1: Jeder entscheidet für sich, der Leiter kann es ausreden oder verbieten.</summary>
    [Pruefung]
    public static void Jeder_entscheidet_fuer_sich_und_der_Leiter_redet_mit()
    {
        var f = KletterHilfe.Kern.Flaschenwahl; int[] Ohne(Person chef, params Person[] l) => f.Ohne(chef, l.Prepend(chef).ToArray(), Everest, _ => true);
        Ist.Gleich("2,4", string.Join(",", Ohne(P(1, 6, 6), P(2, 9, 9), P(3, 7, 7), P(4, 8, 8, Wesen.Waghalsig))), "der Leiter nimmt eine, zwei andere gehen ohne"); Ist.Gleich("1", string.Join(",", Ohne(P(1, 9, 9), P(2, 6, 6, vertraut: 90))), "wer sie braucht, nimmt sie, auch wenn er dem Leiter vertraut");
        // Mit 8 ist es einem gewöhnlichen Leiter zu riskant
        var wag = P(2, 8, 8, Wesen.Waghalsig, 70); Ist.Gleich(Flaschenwort.RedetEsAus, f.Wort(P(1, 9, 9), wag, Everest, true), "wer ihm vertraut, hört auf ihn"); wag = P(2, 8, 8, Wesen.Waghalsig, 40); Ist.Gleich(Flaschenwort.Laesst, f.Wort(P(1, 9, 9), wag, Everest, true), "sonst lässt er ihn"); Ist.Gleich(Flaschenwort.Verbietet, f.Wort(P(1, 9, 9, Wesen.Kontrollierend), wag, Everest, true), "manche verbieten es"); Ist.Gleich(Flaschenwort.Laesst, f.Wort(P(1, 9, 9, Wesen.Waghalsig | Wesen.Kontrollierend), wag, Everest, true), "wem es selbst nicht zu riskant ist, der sagt nichts"); Ist.Gleich(Flaschenwort.Verbietet, f.Wort(P(1, 9, 9, Wesen.Vorsichtig), P(2, 10, 10), Everest, false), "wer es für unmöglich hält, ist dagegen");
        Ist.Gleich(4, f.Ohne(P(1, 9, 9), new[] { P(1, 3, 3), P(2, 3, 3), P(3, 3, 3), P(4, 3, 3) }, 7900, _ => true).Length, "unter 8.000 m nimmt niemand welche");
    }

    /// <summary>Punkt 1: Geplant und gekauft wird nur für die, die welche nehmen, und für jeden ohne eine für den Notfall.</summary>
    [Pruefung]
    public static void Der_Leiter_plant_Flaschen_nur_fuer_die_die_welche_nehmen()
    {
        double Fl(Expedition e) => e.Plan.Bedarf[^1].Flaschen; var alle = ExpeditionTests.Baue(1, 6, 8, koennen: 9).E; var halb = ExpeditionTests.Baue(1, 6, 8, koennen: 9, ohne: new[] { 2, 3, 4 }).E;
        Console.WriteLine($"       oberstes Lager {Fl(alle):0.0}, {Fl(halb):0.0}, unten gekauft {alle.Lager[0].Flaschen:0}, {halb.Lager[0].Flaschen:0}"); Ist.Wahr(Fl(halb) < Fl(alle) && halb.Lager[0].Flaschen < alle.Lager[0].Flaschen && halb.Lager[0].Flaschen > 10, "weniger als für alle"); Ist.Wahr(halb.Plan.Bedarf.Sum(b => b.Kg) < alle.Plan.Bedarf.Sum(b => b.Kg), "und weniger zu tragen");
    }

    /// <summary>Punkt 2: Gemischte Teams gehen. Wer ohne geht, geht mit anderen ohne am Seil, und eine Flasche nimmt er nur, wenn er krank oder verletzt ist.</summary>
    [Pruefung("test")]
    public static void Gemischte_Teams_gehen_in_eigenen_Seilschaften()
    {
        int mitOben = 0, ohneOben = 0, getrennt = 0, gemischt = 0, teams = 0; var falsch = new List<string>();
        for (int nr = 1; nr <= 24; nr++)
        {
            var ohne = new HashSet<int> { 2, 3, 4, 5 }; var (e, berg, _) = ExpeditionTests.Baue(nr, 9, 12, koennen: 9, ohne: ohne); var gesund = new HashSet<int>();
            berg.Nachsehen = () => { foreach (var x in e.Leute) if (ohne.Contains(x.Nummer) && x.M.Lebt && x.M.Koerper.Flasche && gesund.Contains(x.Nummer) && x.M.Koerper.Hoehenkrankheit < 46 && Koerperregeln.Schlimmste(x.M.Koerper) < Stufe.Mittel) falsch.Add($"{nr}: Nummer {x.Nummer} an Tag {e.TagNr}"); };
            while (e.Stand == Expeditionsstand.Laeuft) { gesund.Clear(); foreach (var x in e.Da) if (Koerperregeln.Schlimmste(x.M.Koerper) < Stufe.Mittel && x.M.Koerper.Hoehenkrankheit < 46) gesund.Add(x.Nummer); e.Tag(); }
            foreach (var (_, leute) in e.Gipfel) { teams++; int o = leute.Count(ohne.Contains); ohneOben += o; mitOben += leute.Length - o; if (o == 0 || o == leute.Length) getrennt++; else gemischt++; }
        }
        Console.WriteLine($"       {teams} Seilschaften oben, {getrennt} nur eine Art, {gemischt} gemischt, Leute mit {mitOben}, ohne {ohneOben}, {falsch.Count} mal falsch"); Ist.Wahr(falsch.Count == 0, string.Join(", ", falsch.Take(3))); Ist.Wahr(ohneOben > 3 && mitOben > 10, "beide kommen hinauf"); Ist.Wahr(getrennt > 4 * gemischt, "fast immer in eigenen Seilschaften");
    }

    /// <summary>Punkt 2: Im Notfall bekommt auch er eine Flasche, wenn oben eine übrig ist.</summary>
    [Pruefung]
    public static void Im_Notfall_bekommt_auch_er_eine_wenn_eine_da_ist()
    {
        foreach (bool da in new[] { true, false })
        {
            var (e, berg, _) = ExpeditionTests.Baue(3, 6, 8, koennen: 9, ohne: new[] { 2, 3 }); for (int i = 1; i <= e.Letztes; i++) { var l = e.Lager[i]; Setze(l, "Steht", true); Setze(l, "MaterialKg", 200.0); Setze(l, "Rationen", 60.0); Setze(l, "Flaschen", da ? 5.0 : 0); } if (!da) Setze(e.Lager[0], "Flaschen", 0.0); var x = e.Von(2); foreach (int n in new[] { 1, 2, 3 }) { Setze(e.Von(n), "Wo", e.Letztes); Setze(e.Von(n).M.Koerper, "Anpassung", 7000.0); } Setze(x.M.Koerper, "Hoehenkrankheit", 60.0); Setze(x, "Bekannt", true); bool nahm = false, gesund = false; berg.Nachsehen = () => { nahm |= x.M.Koerper.Flasche; gesund |= e.Von(3).M.Koerper.Flasche; }; e.Tag(); Ist.Gleich(da, nahm, da ? "krank bekommt er eine" : "es war keine mehr da"); Ist.Wahr(!gesund, "der Gesunde ohne nimmt keine");
        }
    }

    /// <summary>Wer ohne geht, bleibt nach dem Speichern dabei. Alte Spielstände kennen das nicht, dann gehen alle gleich.</summary>
    [Pruefung]
    public static void Nach_dem_Laden_gilt_es_weiter()
    {
        var (e, berg, w) = ExpeditionTests.Baue(5, 8, 10, koennen: 9, ohne: new[] { 2, 5 }); for (int i = 0; i < 3; i++) e.Tag(); var o = e.Speichern(m => new JsonObject { ["nr"] = m.Nummer }); string text = o.ToJsonString(); Ist.Wahr(text.Contains("\"Ohne\":[2,5]", StringComparison.Ordinal), "es steht im Spielstand");
        var gemerkt = JsonNode.Parse(text.Replace(",\"Ohne\":[2,5]", "", StringComparison.Ordinal))!.AsObject(); foreach (var (stand, soll) in new[] { (JsonNode.Parse(text)!.AsObject(), 2), (gemerkt, 0) }) { var n = Expedition.Laden(stand, e.P, e.K, e.G, e.Basislager, berg, w, m => e.Von(m["nr"]!.GetValue<int>()).M, null, null, 1); Ist.Gleich(soll, n.Plan.Ohne.Count, "ohne Flasche"); Ist.Wahr(n.Plan.Flaschen, "das Team hat welche"); }
    }
}
