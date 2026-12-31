using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using Expedition = MountainMaster.Kern.Leiten.Expedition;
using MountainMaster.Tests.Karriere.Fix11;
using MountainMaster.Tests.Karriere.Fix9;
using static MountainMaster.Tests.Karriere.Expeditionen.Expeditionsprobe;

namespace MountainMaster.Tests.Karriere.Expeditionen;

/// <summary>Große fremde Expeditionen bauen ihre Lager auf der Karte des Spielers (Anfrage 22).</summary>
public static class NachbarTests
{
    private const string Jungfrau = "OBJ_ALPS_BERNESE_ALPS_JUNGFRAU", Route = "ROUTE_JUNGFRAU_GUGGI_ROUTE";
    [Pruefung]
    public static void Eine_fremde_Expedition_klettert_neben_dem_Spieler_mit_Lagern()
    {
        if (Ort.Karte(Ort.Eiger) is null) throw new PruefungFaelltAus("die Karte vom Eiger ist hier nicht da"); var (k, o) = Probe9.Neu(300, 21, true, "leute", "expeditionen"); k.Geld.Bekomme(k.Spieler, 50000, Einnahme.Sonstiges); var alle = Probe9.Freie(k, 7); foreach (int w in alle.Append(k.Spieler)) for (int f = 0; f < 10; f++) k.Bestand[w].Kletterer.Koennen[f] = 8; k.Bestand[k.Spieler].Kletterer.Heimat = "München"; foreach (int w in alle) k.Bestand[w].Kletterer.Heimat = "München";
        k.BisZu(new DateOnly(1963, 7, 1)); Probe9.Schicke(k, Jungfrau, "", new[] { k.Spieler, alle[0] }, 3, 70, Fahrtart.Tour); var ihre = Probe9.Schicke(k, Jungfrau, Route, alle[1..6], 6, 40, Fahrtart.Expedition); k.Verteiler.Schritt(() => k.Expeditionen.Stelle(ihre.Nr, new Aufstellung(Expeditionsart.Selbststaendig, 5, 3, 0, new int[4], 0))); while (k.SpielerAmBerg is null) k.Weiter(); Ist.Wahr(k.Kern.KarriereBetrittBerg(), "er steht auf der Karte"); Expedition? e = null; Spielstand? s = null; int lager = 0;
        for (int t = 0; t < 60 && ihre.Stand is not (Fahrtstand.Rueckreise or Fahrtstand.Vorbei); t++) { k.FolgeDemBerg(k.Heute.AddDays(1)); if (k.Kern.Gemeinschaft!.Teams.FirstOrDefault(x => x.Expedition is not null) is { } g) { e = g.Expedition; lager = Math.Max(lager, e!.Lager.Count(x => x.Steht)); if (s is null && lager > 1) s = k.Kern.Speicherstand(); } }
        Ist.Wahr(e is not null, "sie sind auf seiner Karte"); Ist.Wahr(lager > 1, "und bauen Lager"); Ist.Wahr(ihre.Stand is Fahrtstand.Rueckreise or Fahrtstand.Vorbei, "irgendwann sind sie fertig, jetzt " + ihre.Stand); var ende = o.Von<VomBergZurueck>().Single(x => x.Fahrt == ihre).Ergebnis; Console.WriteLine($"  {lager} Lager, oben {ende.Oben.Count}, zurück am {k.Heute}"); Ist.Gleich(e!.Leute.Count(x => x.WarOben), ende.Oben.Count, "wer oben war, zählt"); Ist.Wahr(o.Von<FerneTourVorbei>().Any(x => x.Fahrt == ihre && x.Expedition), "die anderen Themen erfahren es");
        Ist.Wahr(s is not null, "mittendrin gespeichert"); var neu = KletterHilfe.Neu(77); string pfad = Path.GetTempFileName(); try { SpielstandDatei.Speichern(pfad, s!); neu.Uebernehme(SpielstandDatei.Laden(pfad).Spielstand); } finally { File.Delete(pfad); } var h = neu.Karrierewelt!; Ist.Wahr(neu.Gemeinschaft!.Teams.Any(x => x.Expedition is not null), "nach dem Laden sind sie noch da"); for (int t = 0; t < 60 && h.Fahrten.Finde(ihre.Nr) is { Stand: Fahrtstand.AmBerg }; t++) h.FolgeDemBerg(h.Heute.AddDays(1)); Ist.Wahr(h.Fahrten.Finde(ihre.Nr) is not { Stand: Fahrtstand.AmBerg }, "und werden fertig");
    }

    [Pruefung]
    public static void Geht_der_Spieler_heim_klettern_sie_zu_Ende()
    {
        if (Ort.Karte(Ort.Eiger) is null) throw new PruefungFaelltAus("die Karte vom Eiger ist hier nicht da"); var (k, o) = Probe9.Neu(300, 22, true, "leute", "expeditionen"); k.Geld.Bekomme(k.Spieler, 50000, Einnahme.Sonstiges); var alle = Probe9.Freie(k, 7); foreach (int w in alle.Append(k.Spieler)) { for (int f = 0; f < 10; f++) k.Bestand[w].Kletterer.Koennen[f] = 8; k.Bestand[w].Kletterer.Heimat = "München"; }
        k.BisZu(new DateOnly(1963, 7, 1)); var meine = Probe9.Schicke(k, Jungfrau, "", new[] { k.Spieler, alle[0] }, 3, 70, Fahrtart.Tour); var ihre = Probe9.Schicke(k, Jungfrau, Route, alle[1..6], 4, 40, Fahrtart.Expedition); k.Verteiler.Schritt(() => k.Expeditionen.Stelle(ihre.Nr, new Aufstellung(Expeditionsart.Selbststaendig, 5, 3, 0, new int[4], 0))); while (k.SpielerAmBerg is null) k.Weiter(); k.Kern.KarriereBetrittBerg(); for (int t = 0; t < 40 && k.Kern.Gemeinschaft!.Teams.All(x => x.Expedition is null); t++) k.FolgeDemBerg(k.Heute.AddDays(1)); Ist.Wahr(k.Kern.Gemeinschaft!.Teams.Any(x => x.Expedition is not null), "sie sind da"); k.Verteiler.Schritt(() => k.Zeit.BeendeBerg(meine, Bergergebnis.Umgekehrt)); k.Weiter(60); Ist.Wahr(o.Von<VomBergZurueck>().Any(x => x.Fahrt == ihre), "sie kommen auch heim"); Ist.Wahr(k.Kern.Gelaende is null, "die Karte ist zu");
    }
}
