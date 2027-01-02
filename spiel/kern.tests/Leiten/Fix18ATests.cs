using MountainMaster.Kern;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Tests.Leiten;

/// <summary>FIX-18 Teil A: Gäste einer Firma tragen nicht, ihre Führer, Auswege nach einer Krise, gemischte Teams mit und ohne Flasche.</summary>
public static class Fix18ATests
{
    private static void Laufe(Expedition e, Action jeden) { for (int i = 0; i < 200 && e.Stand == Expeditionsstand.Laeuft; i++) { jeden(); e.Tag(); } }

    [Pruefung]
    public static void Gaeste_einer_Firma_tragen_nicht()
    {
        bool Gast(int n) => n is > 2 and <= 8; var arbeit = new[] { Tagwerk.WegVorbereiten, Tagwerk.LastenTragen, Tagwerk.SeilePruefen, Tagwerk.Abbauen }; int arbeiter = 0, oben = 0, runden = 0;
        for (int nr = 1; nr <= 8; nr++)
        {
            var (e, _, _) = ExpeditionTests.Baue(nr, 8, 12, gefahr: .3, koennen: 7, basis: 4800, gipfel: 7900, gehoert: Traegerschaft.Firma, gast: Gast);
            Laufe(e, () => { foreach (var a in e.Vorschlag()) { bool gast = Gast(a.Wer); Ist.Wahr(!gast || !arbeit.Contains(a.Was), $"Gast {a.Wer}: {a.Was}"); if (!gast && arbeit.Contains(a.Was)) arbeiter++; if (gast && a.Was == Tagwerk.Runde) runden++; } Ist.Wahr(e.Angriff?.Helfer.Any(Gast) != true, "Gäste sind keine Helfer"); });
            foreach (var x in e.Leute.Where(x => Gast(x.Nummer))) { Ist.Gleich(0, x.Lasten, "keine Last"); if (x.WarOben) oben++; Ist.Wahr(!e.DarfArbeiten(x, Tagwerk.LastenTragen) && e.DarfArbeiten(x, Tagwerk.Runde), "auch der Spieler kann ihnen keine Last geben"); }
        }
        Console.WriteLine($"       {arbeiter} mal arbeiten Führer und Hochträger, {runden} mal passt sich ein Gast an, {oben} Gäste oben"); Ist.Wahr(arbeiter > 100 && runden > 20 && oben > 5, "die Arbeit wird trotzdem gemacht, und Gäste kommen hinauf");
    }

    [Pruefung]
    public static void Eine_Firma_hat_so_viele_nepalesische_Fuehrer_wie_im_Konzept()
    {
        var fehlt = new List<string>(); using var k = KletterHilfe.Neu(18); k.Betrete("massiv_01_everest"); var regeln = k.Teamregeln.Firmen;
        foreach (var w in regeln.Wege.Where(w => w.Ziel is not null)) foreach (int jahr in new[] { w.Jahr, 2020 })
        {
            k.BaueWelt(jahr, 18); var g = regeln.Gruppe(w, jahr); int da = k.HeureFirmenfuehrer(w.Ziel!, g.FuehrerNepal).Count; if (da != g.FuehrerNepal) fehlt.Add($"{w.Name} {jahr}: {da} von {g.FuehrerNepal}"); k.EntlasseHochtraeger();
        }
        Ist.Wahr(fehlt.Count == 0, string.Join("; ", fehlt)); Ist.Gleich(7, regeln.Everest(1995, "sued").FuehrerNepal, "1995 sieben"); Ist.Gleich(15, regeln.Everest(2020, "sued").FuehrerNepal, "2020 fünfzehn");
    }

    [Pruefung]
    public static void Ist_der_Weg_nur_gerade_zu_gefaehrlich_wird_gewartet()
    {
        int weg = 0, weiter = 0; for (int nr = 1; nr <= 20; nr++)
        {
            var (e, berg, _) = ExpeditionTests.Baue(nr, 12, 20, gefahr: .3); berg.Weg = 20; while (e.Stand == Expeditionsstand.Laeuft && e.Ereignisse.All(x => x.Kennung != "berg.lager_weg") && e.TagNr < 30) e.Tag(); if (e.Stand != Expeditionsstand.Laeuft || e.ZiehtAb || e.Ereignisse.All(x => x.Kennung != "berg.lager_weg")) continue;
            weg++; berg.Gefaehrlich = 2000; e.Tag(); berg.Gefaehrlich = 1; if (e.Stand == Expeditionsstand.Laeuft && !e.ZiehtAb) weiter++;
        }
        Console.WriteLine($"       {weg} mal ein Lager weg, {weiter} machen weiter"); Ist.Wahr(weg > 10 && weiter > .8 * weg, "wegen eines schlechten Tages fährt keiner heim");
    }

    [Pruefung]
    public static void Gehen_die_meisten_ohne_Flasche_tragen_sie_ihr_Zelt_selbst_hinauf()
    {
        var (viele, _, _) = ExpeditionTests.Baue(1, 8, 8, ohne: new[] { 1, 2, 3, 4, 5 }); var (wenige, _, _) = ExpeditionTests.Baue(1, 8, 8, ohne: new[] { 1, 2 }); var (alle, _, _) = ExpeditionTests.Baue(1, 8, 8);
        Ist.Gleich(alle.Letztes, alle.Fest, "mit Flaschen werden alle Lager vorher gebaut"); Ist.Gleich(wenige.Letztes, wenige.Fest, "auch wenn nur zwei ohne gehen"); Ist.Wahr(viele.Fest < viele.Letztes, "gehen die meisten ohne, endet der Aufbau tiefer"); Ist.Wahr(viele.Plan.Bedarf[viele.Fest - 1].Flaschen >= 9 && viele.Plan.Bedarf[^1].Flaschen == 0, "die Flaschen der drei anderen liegen im letzten festen Lager");
    }
}
