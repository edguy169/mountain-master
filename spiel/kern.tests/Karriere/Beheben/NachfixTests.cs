using MountainMaster.Kern.Karriere;
using static MountainMaster.Tests.Karriere.Fix11.Innen;

namespace MountainMaster.Tests.Karriere.Beheben;

/// <summary>WM-NACHFIX, Zeile 5A. Die Nummern sind die aus den Berichten NACHKONTROLLE_WM_5B, 5E und 5I.</summary>
public static class NachfixTests
{
    [Pruefung]
    public static void E_N2_die_Trennung_wird_einmal_gefragt_und_einmal_bezahlt()
    {
        var k = Griffe.Welt(17); int ich = k.Spieler, sie = k.Passend(ich); k.Allein(ich, sie); k.Sauber(ich, 300_000); k.Sauber(sie, 0);
        Ist.Wahr(k.Geld.KaufeWohnung(ich, Wohnung.Klein, 0), "gekauft"); k.Paar(ich, sie);
        // So meldet die Familie eine Trennung: einmal je Partner
        k.Verteiler.Schritt(() => { k.Verteiler.Melde(new Getrennt(ich, sie)); k.Verteiler.Melde(new Getrennt(sie, ich)); });
        var offen = k.Fragen.Offen.Where(f => f.Art == "geld/haus_trennung").ToArray(); Ist.Gleich(1, offen.Length, "eine Frage zum Haus");
        int mein = k.Geld.Konto(ich), haelfte = (int)offen[0].Zahl; k.Verteiler.Schritt(() => k.Fragen.Beantworte(offen[0].Nr, 1)); Ist.Gleich(mein - haelfte, k.Geld.Konto(ich), "einmal bezahlt");
    }

    [Pruefung]
    public static void B_N3_wer_mehrmals_dort_bleibt_zahlt_die_Miete_nur_einmal_die_Woche()
    {
        var k = Griffe.Welt(21); int ich = k.Spieler; k.Allein(ich); k.Sauber(ich, 300_000);
        var f = k.Fahrt("OBJ_ALASKA_YUKON_ALASKA_RANGE_DENALI", 400, 40, Fahrtart.Expedition, ich, ich);
        int Laufen() => k.Vormerkliste.Fuer(ich).Count(v => v.Art == "planung/dort");
        k.Verteiler.Schritt(() => { k.Verteiler.Melde(new BleibtDort(f, ich)); k.Verteiler.Melde(new BleibtDort(f, ich)); });
        Ist.Gleich(1, Laufen(), "eine Wochenabrechnung");
        k.Verteiler.Schritt(() => k.Verteiler.Melde(new BleibtDort(f, ich)));
        Ist.Gleich(1, Laufen(), "auch beim dritten Bleiben nur eine");
    }

    [Pruefung]
    public static void E_C26_nach_dem_grossen_Projekt_hilft_es_mehr_auch_wenn_das_Ziel_schon_gestrichen_ist()
    {
        var k = Griffe.Welt(23); var e = k.Kern.Eigenschaften.Finde("AMBITIOUS")!;
        var wer = k.Freie(2, w => k.Bestand[w].Kletterer.Hat(e));
        var f = k.Fahrt("OBJ_ALASKA_YUKON_ALASKA_RANGE_DENALI", 400, 40, Fahrtart.Expedition, wer[0], wer[0], wer[1]);
        var krank = Feld<object>(k.Leute, "_krank");
        double Nachlass(int w, int projekt)
        {
            var g = krank.GetType().GetMethod("Finde")!.Invoke(krank, new object[] { w }); if (g is null) { g = Activator.CreateInstance(krank.GetType().GetGenericArguments()[0])!; krank.GetType().GetProperty("Item")!.SetValue(krank, g, new object[] { w }); } Setze(g, "Trauer", 50.0); Setze(g, "TrauerAm", k.Heute.DayNumber); Setze(g, "Projekt", projekt);
            k.Verteiler.Schritt(() => Rufe(k.Leute, "TrauerNachTour", w, f)); return 50 - k.Leute.Trauer(w);
        }
        double gross = Nachlass(wer[0], f.Nr), klein = Nachlass(wer[1], 0);
        Ist.Wahr(gross > klein, $"nach dem großen Projekt mehr, {gross} statt {klein}");
    }

    [Pruefung]
    public static void I_N41_der_Lohn_fuer_die_Verletzung_geht_mit_dem_Monatslohn_ab()
    {
        var k = Griffe.Welt(25); int ich = k.Spieler; k.Allein(ich); k.Sauber(ich, 20_000); ((Kern.Karriere.Geld.Geldthema)k.Geld).BeginneMit(ich, Kern.Karriere.Geld.Berufe.Handwerk, 20_000);
        int vorher = k.Geld.Konto(ich), zeilen = k.Merkposten();
        k.Verteiler.Schritt(() => Rufe(k.Geld, "LiegtKrank", ich, k.Geldstand(ich), k.Heute.AddDays(60)));
        Ist.Gleich(vorher, k.Geld.Konto(ich), "nichts geht auf einen Schlag ab");
        var tage = Feld<System.Collections.IDictionary>(k.Geldstand(ich), "FehlTage"); Ist.Wahr(tage.Count > 20, "die Tage sind gemerkt, " + tage.Count);
        Ist.Wahr(k.Tagebuch(zeilen).Contains("karriere_geld.er_lohn_abzug"), "und es steht im Tagebuch");
    }
}
