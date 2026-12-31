using MountainMaster.Kern;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Fern;
using MountainMaster.Kern.Karriere.Zeit;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Linien;

namespace MountainMaster.Tests.Karriere.Fix9;

/// <summary>FIX-9, Punkt 2: Von einer Expedition, die der Spieler selbst macht, bringen alle so viel mit nach Hause wie von einer fernen.</summary>
public static class ExpeditionslernenTests
{
    private const string Route = "ROUTE_JUNGFRAU_GUGGI_ROUTE", Jungfrau = "OBJ_ALPS_BERNESE_ALPS_JUNGFRAU";

    [Pruefung]
    public static void Von_der_Expedition_des_Spielers_bringen_alle_Lernpunkte_mit()
    {
        if (Ort.Karte(Ort.Eiger) is null) throw new PruefungFaelltAus("die Karte vom Eiger ist hier nicht da");
        var (k, o) = Probe9.Neu(300, 21, true, "leute"); k.Geld.Bekomme(k.Spieler, 50000, Einnahme.Sonstiges); var leute = Probe9.Freie(k, 3).Prepend(k.Spieler).ToArray(); foreach (int w in leute) for (int f = 0; f < 10; f++) k.Bestand[w].Kletterer.Koennen[f] = 6; k.Bestand[k.Spieler].Kletterer.Heimat = "München";
        var fahrt = Probe9.Schicke(k, Jungfrau, "", leute, 3, 60, Fahrtart.Expedition); while (k.SpielerAmBerg is null) k.Weiter(); Ist.Wahr(k.Kern.KarriereBetrittBerg(), "er steht auf der Karte"); var kern = k.Kern; var route = kern.Gelaende!.Route(Route)!; var linie = Linie.Aus(route);
        var l = leute.Select(w => { kern.Koerperregeln.BeginneTour(kern.Koerper(w), kern.Wuerfel, k.Heute, 1000); return kern.Mitglied(w, Ausstattung.Neueste(kern.Welt!.Jahr, Teil.Seil, Teil.Steigeisen, Teil.Pickel, Teil.Eisgeraete, Teil.Helm, Teil.Felssicherung, "biwaksack", "schlafsack"), 6); }).ToArray(); var ht = new HashSet<int>();
        kern.BeginneExpedition(kern.PlaneExpedition(k.Spieler, l, ht, linie, k.Heute) ?? throw new Probe9.PruefungFehlt("kein Plan"), l, ht, k.Spieler, k.Heute, 40, 2); for (int i = 0; i < 4 && kern.Expedition!.Stand == Expeditionsstand.Laeuft; i++) kern.RechneTag();
        var s = kern.Speicherstand(); var h = KletterHilfe.Neu(77); string pfad = Path.GetTempFileName(); try { SpielstandDatei.Speichern(pfad, s); h.Uebernehme(SpielstandDatei.Laden(pfad).Spielstand); } finally { File.Delete(pfad); }
        while (kern.Expedition!.Stand == Expeditionsstand.Laeuft) kern.RechneTag(); while (h.Expedition!.Stand == Expeditionsstand.Laeuft) h.RechneTag();
        Ist.Gleich(kern.Speicherstand().Stand["expeditionslernen"]!.ToJsonString(), h.Speicherstand().Stand["expeditionslernen"]!.ToJsonString(), "nach dem Laden zählt es gleich weiter"); var leben = leute.Where(w => !kern.Koerper(w).Tot).ToArray();
        double vorher = k.Bestand[k.Spieler].Kletterer.Koennen.Sum(b => (int)b); kern.BeendeExpedition(); k.Verteiler.Schritt(() => k.Zeit.BeendeBerg(fahrt, Bergergebnis.Umgekehrt)); var gelernt = o.Von<AmBergGelernt>().ToArray();
        foreach (int w in leben) Ist.Wahr(gelernt.Any(x => x.Wer == w && x.Was.Count > 0), "jeder hat etwas gelernt, auch der Spieler"); var ich = gelernt.First(x => x.Wer == k.Spieler).Was; Ist.Wahr(ich.Any(x => x.Faehigkeit == Faehigkeit.Fuehrung), "wer leitet, lernt führen");
        Console.WriteLine($"       der Spieler: {string.Join(", ", ich.Select(x => $"{x.Faehigkeit} {x.Punkte}"))}, Können zusammen {vorher} vorher, {k.Bestand[k.Spieler].Kletterer.Koennen.Sum(b => (int)b)} danach");
    }
}
