using System.Reflection;
using MountainMaster.Kern;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Linien;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Tests.Leiten;

/// <summary>FIX-13 Teil B, Gruppe 5: die übrigen Funde der Expedition.</summary>
public static class Fix13BKleineTests
{
    private const BindingFlags Alles = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;

    /// <summary>59, 69, 125 und Warten: eine ganze Saison am Everest auf der echten Karte. Nach Sturm und viel Neuschnee prüft jemand die Seile, versteckte Schäden bleiben manchmal unentdeckt, und ausgebessert wird nur, was kaputt war.</summary>
    [Pruefung]
    public static void Seile_pruefen_und_Warten()
    {
        using var k = EverestKarte.Kern() ?? throw new PruefungFaelltAus("die Karte vom Everest ist hier nicht da"); int auftraege = 0, fraglich = 0, gefunden = 0, uebersehen = 0, schlecht = 0, nurWolken = 0, gesehen = 0; for (int nr = 0; nr < 12; nr++)
        {
            var (e, v, _) = EverestKarte.Beginne(k, nr, 12, 20, 7); int ab = 0; while (e.Stand == Expeditionsstand.Laeuft)
            {
                foreach (var a in e.Vorschlag().Where(a => a.Was == Tagwerk.SeilePruefen).GroupBy(a => a.Nach)) { auftraege++; if (e.Lager[a.Key].SeileFraglich) fraglich++; }
                if (e.Berg.Wetter(e.Heute) == Phase.Schlecht) { schlecht++; if (Enumerable.Range(1, e.Letztes).Any(i => e.Berg.Hindert(i, e.Heute) == Wetterhindernis.Nichts)) nurWolken++; }
                bool schoen = e.Berg.Wetter(e.Heute) == Phase.Gut; var heil = Enumerable.Range(1, e.Letztes).Where(i => e.Lager[i].Steht && !e.Lager[i].SeileFraglich).ToArray();
                k.RechneTag(); if (schoen) gesehen += heil.Count(i => e.Lager[i].SeileFraglich && !e.Ereignisse.Skip(ab).Any(x => x.Kennung.Contains("lawine", StringComparison.Ordinal))); var neu = e.Ereignisse.Skip(ab).Select(x => x.Kennung).ToArray(); ab = e.Ereignisse.Count; int aus = neu.Count(x => x == "berg.fixseil_ausgebessert"), da = neu.Count(x => x is "berg.altes_fixseil" or "berg.fixseile_weg"); Ist.Wahr(aus <= da, "ausgebessert nur, was kaputt war"); gefunden += aus;
                for (int i = 1; i < e.NaechstesLager && i <= e.Letztes; i++) if (e.Lager[i].SeileSeit == 0 && v.Karte.Seile(i, e.Heute).Beschaedigt) uebersehen++;
            }
        }
        Console.WriteLine($"       {auftraege} mal geprüft, {fraglich} davon nach Sturm, Schnee oder gesehenem Schaden, {gefunden} mal ausgebessert, {uebersehen} mal blieb danach ein Schaden; an schönen Tagen sah {gesehen} mal einer im Vorbeigehen einen Schaden; {schlecht} schlechte Tage, an {nurWolken} davon ist es wenigstens in einem Lager nur bewölkt");
        Ist.Wahr(fraglich > 0, "nach einem Sturm wird geprüft"); Ist.Wahr(gesehen > 0, "wer vorbeigeht, sieht einen offenen Schaden"); Ist.Wahr(auftraege > gefunden, "nicht jede Prüfung findet etwas"); Ist.Wahr(nurWolken > 0, "Wolken allein halten keinen auf");
    }

    /// <summary>28: Kein Lager steht auf dem Gipfel, am Nanga Parbat auf keiner Route.</summary>
    [Pruefung]
    public static void Fund_28_Kein_Lager_auf_dem_Gipfel()
    {
        if (Ort.Karte("massiv_13_nanga_parbat") is not { } p) throw new PruefungFaelltAus("die Karte ist hier nicht da"); using var k = KletterHilfe.Neu(1); Ist.Wahr(k.Betrete(p).Ok, "Karte"); int plaene = 0; double naechstes = 1e9; foreach (var r in k.Gelaende!.Routen.Where(r => r.Felder.Length > 1).Take(8))
        {
            (Expedition E, Spielkern.Expeditionsvorhaben V, double S) x; try { x = EverestKarte.Beginne(k, 3, 8, 6, 7, route: r.Id); } catch (Exception q) when (q is InvalidOperationException or NullReferenceException) { continue; } plaene++; double gipfel = x.V.Karte.Hinauf.Stellen[^1] is var s ? k.Gelaende.Z[s.FeldBis] : 0; foreach (var l in x.E.Lager) { Ist.Wahr(l.Feld != x.V.Karte.Hinauf.Stellen[^1].FeldBis, $"{r.Id}: ein Lager auf dem Gipfel"); naechstes = Math.Min(naechstes, gipfel - l.Hoehe); }
            Ist.Wahr(x.V.Karte.Zeltplaetze().All(f => f != x.V.Karte.Hinauf.Stellen[^1].FeldBis), $"{r.Id}: auch kein Zeltplatz dort");
        }
        Console.WriteLine($"       {plaene} Pläne, das höchste Lager steht {naechstes:0} m unter dem Gipfel"); Ist.Wahr(plaene > 0, "es gab Pläne");
    }

    /// <summary>30, 66, 71 und 105.</summary>
    [Pruefung]
    public static void Essen_Abbrechen_Flaschen_und_Zusammenhalt()
    {
        var (e, _, _) = ExpeditionTests.Baue(2, 12, 20, spieler: 1); for (int i = 0; i < 25; i++) e.Tag(); { var l = e.Lage(1).Lager[0]; Ist.Wahr(Math.Abs(l.EssenTage - l.Rationen / e.Da.Count()) < 1e-9, "das Essen im Basislager gilt für alle, die noch da sind"); } Ist.Wahr(e.Lage(1).Lager[0].EssenTage < 110, "und reicht nicht 900 Tage");
        e.BrichAb(); while (e.Stand == Expeditionsstand.Laeuft) e.Tag(); Ist.Wahr(e.Stand is Expeditionsstand.Abgebrochen or Expeditionsstand.Fertig, $"selbst abgebrochen heißt auch so, nicht {e.Stand}"); Ist.Gleich("expedition.stand_abgebrochen", Leitentexte.Schluessel(Expeditionsstand.Abgebrochen), "mit eigenem Satz");
        // Die Woche im Trupp geht beim Laden nicht verloren
        var z = new Zusammenhalt(); var tag = new DateOnly(1970, 5, 1); z.ImTrupp(tag, new[] { 1 }, (_, _, _, _) => { }); var neu = new Zusammenhalt(); neu.Laden(z.Speichern()); int a = 0, b = 0; foreach (int t in new[] { 5, 6, 7, 8 }) { z.ImTrupp(tag.AddDays(t), new[] { 1, 2 }, (_, _, _, _) => a = a * 10 + t); neu.ImTrupp(tag.AddDays(t), new[] { 1, 2 }, (_, _, _, _) => b = b * 10 + t); } Ist.Gleich(a, b, "nach dem Laden zählt dieselbe Woche");
    }
    [Pruefung]
    public static void Fund_71_Flaschen_werden_leichter()
    {
        using var k = EverestKarte.Kern() ?? throw new PruefungFaelltAus("die Karte vom Everest ist hier nicht da"); double Je(int jahr) { var (_, v, _) = EverestKarte.Beginne(k, 1, 12, 20, 7, jahr); Ist.Wahr(Math.Abs(v.Plan.FlascheKg - k.Welt!.Jahr.SauerstoffflascheKg) < 1e-9, "das Gewicht des Jahres"); var o = v.Plan.Bedarf[^1]; return (o.Kg - o.MaterialKg - o.Rationen * k.Lagerregeln.RationKg) / o.Flaschen; }
        double frueh = Je(1963), spaet = Je(1996); Console.WriteLine($"       1963 wiegt eine {frueh:0.0} kg, 1996 {spaet:0.0} kg"); Ist.Wahr(spaet < frueh, "sie werden leichter");
    }

    /// <summary>94: Im Sturm wird einmal gefragt, bis er vorbei ist, und am Morgen steht da, was es gebracht hat.</summary>
    [Pruefung]
    public static void Fund_94_Sturm_einmal_fragen()
    {
        int stuerme = 0, fragen = 0, naechte = 0; for (int nr = 1; nr <= 30; nr++)
        {
            var (e, berg, _) = ExpeditionTests.Baue(nr, 12, 20, spieler: 2); bool imSturm = false, gefragt = false; while (e.Stand == Expeditionsstand.Laeuft)
            {
                bool sturm = berg.Wetter(e.Heute) == Phase.Sturm; if (sturm && !imSturm) { stuerme++; gefragt = false; } imSturm = sturm; if (e.Sturmfrage is not null) { Ist.Wahr(!gefragt, $"Lauf {nr}: im selben Sturm nicht noch einmal"); gefragt = true; fragen++; e.AntworteSturm(nr % 2 == 0); }
                bool oben = sturm && e.Leute.First(l => l.M.Spieler) is { Da: true, Wo: > 0 }; e.Tag(); if (e.Sturmnacht is not null) naechte++; if (e.MitmachFrage is not null) e.AntworteMitmachen(Mitmachen.MachtMit);
            }
        }
        Console.WriteLine($"       {stuerme} Stürme, {fragen} Fragen, {naechte} Nächte mit Bericht"); Ist.Wahr(fragen > 0 && naechte > 0, "beides kommt vor");
    }

    /// <summary>Nachtrag: Trifft eine Lawine Leute, die der Spieler nicht begleitet, merkt sich das Spiel, wen und wer vorn ging.</summary>
    [Pruefung]
    public static void Lawinen_ohne_den_Spieler()
    {
        if (Ort.Karte("massiv_11_annapurna") is not { } p) throw new PruefungFaelltAus("die Karte ist hier nicht da"); using var k = KletterHilfe.Neu(1); Ist.Wahr(k.Betrete(p).Ok, "Karte"); string route = k.Gelaende!.Routen.First(r => r.Id.Contains("1950", StringComparison.Ordinal)).Id; int lawinen = 0, tote = 0, gemerkt = 0; for (int nr = 0; nr < 40 && lawinen < 3; nr++)
        {
            var (e, _, _) = EverestKarte.Beginne(k, nr, 12, 20, 6, 1970, route: route); int ab = k.Berglawinen.Count; while (e.Stand == Expeditionsstand.Laeuft) k.RechneTag(); var neu = k.Berglawinen.Skip(ab).ToArray(); lawinen += neu.Length;
            foreach (var l in neu) { Ist.Wahr(l.Was.Erfasst.Length > 0 && l.Was.Vorn > 0, "wen sie traf und wer vorn ging"); Ist.Wahr(l.Was.Erfasst.Intersect(l.Was.Daneben).Count() == 0, "keiner ist beides"); Ist.Wahr(l.Tag >= e.Beginn && l.Tag <= e.Heute, "an welchem Tag"); }
            foreach (var x in e.Leute.Where(x => x.M.Koerper.Ursache == Todesursache.Lawine && x.Unfallort is not null)) { tote++; if (neu.Any(l => l.Was.Erfasst.Contains(x.Nummer))) gemerkt++; }
        }
        Console.WriteLine($"       {lawinen} Lawinen, {tote} Tote darin, {gemerkt} davon im Hergang"); Ist.Wahr(lawinen > 0, "es gab welche"); Ist.Wahr(gemerkt >= tote, "jeder Tote steht im Hergang");
    }
}
