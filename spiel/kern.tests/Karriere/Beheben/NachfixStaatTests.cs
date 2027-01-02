using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Seiten;
using MountainMaster.Kern.Seiten.Karriere;
using MountainMaster.Tests.Seiten;
using static MountainMaster.Tests.Karriere.Beheben.LueckenBTests;
using static MountainMaster.Tests.Karriere.Fix11.Innen;

namespace MountainMaster.Tests.Karriere.Beheben;

/// <summary>WM-NACHFIX 3: die zweite Weigerung im Staatskader (5B N6) und was nach dem Rauswurf kommt (5B N7).</summary>
public static class NachfixStaatTests
{
    private const string Art = "expeditionen/staat", Raus = "karriere_expeditionen.staat_nein_raus", Lohn = "karriere_expeditionen.staat_nein", Grund = "karriere_expeditionen.staat_nein_grund";
    private const string MontBlanc = "OBJ_ALPS_MONT_BLANC_MASSIF_MONT_BLANC";
    private static Karrierewelt Im(Spielkern kern)
    {
        var (k, ich, _) = Karrierestart.Welt(kern, geld: 30000); string alt = k.Bestand[ich].Kletterer.Land; (k.Bestand[ich].Kletterer.Land, k.Bestand[ich].Kletterer.Heimat) = ("RUSSIAN", "Moskau"); k.Verteiler.Schritt(() => k.Planung.NeuesLand(ich, alt)); k.Kern.Texte.WaehleSprache("de"); return k;
    }
    /// <summary>Zwei Staatsfahrten, und zu beiden ist schon gefragt.</summary>
    private static Fahrt[] Zwei(Karrierewelt k)
    {
        int ich = k.Spieler; foreach (var x in k.Fahrten.Von(ich).ToArray()) k.Verteiler.Schritt(() => k.Fahrten.SageAb(x, Platzgrund.Wetter)); foreach (var q in k.Fragen.Offen.ToArray()) k.Fragen.NimmZurueck(q.Nr);
        var andere = k.Bestand.Lebende.Select(p => p.Nummer).Where(w => w != ich && k.Leute.KannKlettern(w)).ToArray(); var l = new List<Fahrt>();
        foreach (int tage in new[] { 40, 80 }) { var ab = k.Heute.AddDays(tage); int er = andere.First(w => k.Fahrten.Frei(w, ab, ab.AddDays(20)) && l.All(f => !f.Leute.Contains(w))); Fahrt? f = null; k.Verteiler.Schritt(() => f = k.Fahrten.Plane(new Fahrtplan("expeditionen", Fahrtart.Tour, MontBlanc, "", er, new[] { er, ich }, ab, 5)).Fahrt); l.Add(f!); }
        foreach (var f in l) Tue(k, k.Expeditionen, "StaatFragtJeden", f.Nr); foreach (var q in k.Fragen.Offen.Where(q => q.Art != Art).ToArray()) k.Fragen.NimmZurueck(q.Nr); return l.ToArray();
    }
    private static Karrierefrage Zu(Karrierewelt k, Fahrt f) => k.Fragen.Offen.Single(q => q.Art == Art && q.Zahl == f.Nr);
    private static string Nein(Karrierewelt k, Fahrt f) => Zu(k, f).Antworten[1].Schluessel;

    [Pruefung]
    public static void N6_die_wartende_zweite_Frage_sagt_den_Rauswurf_an()
    {
        Karrierewelt k = null!; Auf(kern => k = Im(kern)); var f = Zwei(k); Ist.Gleich((Lohn, Lohn), (Nein(k, f[0]), Nein(k, f[1])), "beim ersten Mal kostet jede einen Monatslohn");
        long nr = Zu(k, f[1]).Nr; k.Fragen.Beantworte(Zu(k, f[0]).Nr, 1); Ist.Gleich((nr, Raus), (Zu(k, f[1]).Nr, Nein(k, f[1])), "dieselbe Frage, aber jetzt steht da, was wirklich passiert"); Console.WriteLine("       " + k.Kern.Texte.Hole(Zu(k, f[1]).Antworten[1]));
        var w = Weltprobe.NachDemLaden(k); Ist.Gleich(Raus, Nein(w, f[1]), "auch nach dem Laden");
        // Ein Spielstand von vorher hat noch den alten Knopf
        k.Fragen.Aendere(nr, new[] { Zu(k, f[1]).Antworten[0], TextRef.Von(Lohn, ("m", 5)) }, 0); w = Weltprobe.NachDemLaden(k); Ist.Gleich(Raus, Nein(w, f[1]), "ein alter Spielstand wird berichtigt");
    }
    [Pruefung]
    public static void N6_wer_sich_nach_der_Frage_verletzt_liest_dass_es_nichts_kostet()
    {
        Karrierewelt k = null!; Auf(kern => k = Im(kern)); var f = Zwei(k); int ich = k.Spieler; k.Verteiler.Schritt(() => k.Leute.Verletze(ich, k.Heute.AddDays(5), 1)); k.Weiter(1); foreach (var x in f) if (k.Fragen.Offen.Any(q => q.Art == Art && q.Zahl == x.Nr)) Ist.Gleich(Grund, Nein(k, x), "mit gutem Grund");
        var weg = f.Where(x => x.Leute.Contains(ich)).ToArray(); if (weg.Length == 0) return; k.Verteiler.Schritt(() => k.Fahrten.SageAb(weg[0], Platzgrund.Wetter)); Ist.Wahr(k.Fragen.Offen.All(q => q.Zahl != weg[0].Nr), "fällt die Fahrt aus, fragt auch niemand mehr danach");
    }
    [Pruefung]
    public static void N7_nach_dem_Rauswurf_steht_da_warum_und_es_fragt_niemand_mehr()
    {
        Karrierewelt k = null!; var t = Auf(kern => k = Im(kern)); var f = Zwei(k); t.Zeig(Karriereseitennamen.Zuhause); k.Fragen.Beantworte(Zu(k, f[0]).Nr, 1); foreach (var q in k.Fragen.Offen.Where(q => q.Art != Art).ToArray()) k.Fragen.NimmZurueck(q.Nr);
        k.Fragen.Stelle("beziehungen/offen", TextRef.Von("karriere_beziehungen.frage_offen"), new[] { TextRef.Von("karriere_beziehungen.offen_niemand"), TextRef.Von("karriere_beziehungen.offen_frauen") }, 0, 0, k.Heute.AddDays(30));
        Weg(t); t.Klick("knopf", ("id", "frage" + Zu(k, f[1]).Nr)); t.Klick("antwort", ("nr", 1)); Ist.Gleich((Karriereseitennamen.Ende, Karrierestand.Rente), (t.Seite, k.Ruhm.Stand(k.Spieler)), "gleich nach der Antwort kommt das Ende"); string schluss = t.Werte["wer"]!["schluss"]!.GetValue<string>(); Console.WriteLine("       " + schluss); Ist.Wahr(schluss.Contains("aus dem Kader geflogen"), "und sagt, warum");
        Ist.Gleich(0, k.Fragen.Offen.Count, "nichts ist mehr offen"); var q2 = k.Fragen.Stelle("beziehungen/offen", TextRef.Von("karriere_beziehungen.frage_offen"), new[] { TextRef.Von("karriere_beziehungen.offen_niemand"), TextRef.Von("karriere_beziehungen.offen_frauen") }, 0, 0, k.Heute.AddDays(30)); Ist.Wahr(k.Fragen.Finde(q2.Nr) is null, "und es kommt nichts mehr nach");
        t.Zeig(Karriereseitennamen.Zuhause); var jetzt = t.Werte["bloecke"]!.AsArray().First(b => b!["id"]?.GetValue<string>() == "jetzt")!; Console.WriteLine("       " + jetzt["zeilen"]!.AsArray()[0]!["name"]); Ist.Wahr(jetzt.ToJsonString().Contains(k.Kern.Texte.Hole("karriere_zuhause.nichts")) is false, "nicht: Du hast nichts geplant"); Druecke(t, "rueckblick_ende"); Ist.Gleich(Karriereseitennamen.Ende, t.Seite, "von dort geht es zum Rückblick");
        var w = Weltprobe.NachDemLaden(k); Ist.Gleich((0, Karrierestand.Rente), (w.Fragen.Offen.Count, w.Ruhm.Stand(w.Spieler)), "auch nach dem Laden");
    }
    [Pruefung]
    public static void N7_unterwegs_gilt_der_Rauswurf_ab_der_Heimkehr()
    {
        var k = Weltprobe.Neu(300, 7, Fix11.WeiterspielenTests.MitFragen, true); int ich = k.Spieler; string alt = k.Bestand[ich].Kletterer.Land; (k.Bestand[ich].Kletterer.Land, k.Bestand[ich].Kletterer.Heimat) = ("RUSSIAN", "Moskau"); k.Verteiler.Schritt(() => k.Planung.NeuesLand(ich, alt)); var f = Zwei(k);
        k.Fragen.Beantworte(Zu(k, f[0]).Nr, 0); long zweite = Zu(k, f[1]).Nr; Feld<SortedDictionary<int, int>>(k.Expeditionen, "_weigert")[ich] = k.Heute.Year; for (int i = 0; i < 60 && k.Fahrten.Laufende(ich) is null; i++) { k.Fragen.Aendere(zweite, k.Fragen.Finde(zweite)?.Antworten ?? Array.Empty<TextRef>(), 0); k.Weiter(1); foreach (var q in k.Fragen.Offen.Where(q => q.Art != Art).ToArray()) k.Fragen.Beantworte(q.Nr, q.OhneAntwort); }
        if (k.Fahrten.Laufende(ich) is null) { Console.WriteLine("       er ist nicht losgefahren"); return; } Tue(k, k.Expeditionen, "Weigert", f[1], ich); Ist.Wahr(k.Ruhm.Stand(ich) != Karrierestand.Rente, "solange er unterwegs ist, geht es weiter"); var halt = k.Weiter(1).Halte; Ist.Wahr(halt.Any(h => h.Text?.Schluessel == "karriere_expeditionen.staat_raus_unterwegs"), "er erfährt es gleich");
        bool gesagt = false; for (int i = 0; i < 90 && k.Ruhm.Stand(ich) != Karrierestand.Rente; i++) { gesagt = k.Weiter(1).Halte.Any(h => h.Text?.Schluessel == "karriere_expeditionen.staat_raus"); foreach (var q in k.Fragen.Offen.ToArray()) k.Fragen.Beantworte(q.Nr, q.OhneAntwort); } Ist.Gleich((true, Karrierestand.Rente, 0), (gesagt, k.Ruhm.Stand(ich), k.Fragen.Offen.Count), "zuhause ist Schluss, und das Spiel hält dafür an");
    }
}
