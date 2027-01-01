using MountainMaster.Tests.Entscheiden;
using MountainMaster.Kern;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Leiten;
using MountainMaster.Tests.Welt;

namespace MountainMaster.Tests.Leiten;

/// <summary>EICHEN-N Punkte 1 bis 4: wem die Expedition gehört, was jeder selbst will, vier Ruhetage nach einem Versuch.</summary>
public static class WillenTests
{
    private static Expedition Baue(int nr, Traegerschaft wem, int spieler = -1, int leute = 8, double gefahr = .3, Func<int, Wesen>? wesen = null, int versprochen = -1, Func<int, bool>? gast = null) =>
        ExpeditionTests.Baue(nr, leute, 0, gefahr: gefahr, flasche: false, koennen: 6, tage: 60, basis: 4600, gipfel: 7200, gehoert: wem, wesen: wesen, versprochen: versprochen, gast: gast, spieler: spieler).E;
    private static void Trauert(Expeditionsteilnehmer x, int bis) => typeof(Expeditionsteilnehmer).GetProperty(nameof(Expeditionsteilnehmer.TrauertBis))!.SetValue(x, bis);
    private static void Laufe(Expedition e, Action? jeden = null, Func<bool>? halt = null) { for (int i = 0; i < 200 && e.Stand == Expeditionsstand.Laeuft && halt?.Invoke() != true; i++) { jeden?.Invoke(); e.Tag(); } }

    [Pruefung]
    public static void Nach_dem_ersten_Gipfel_zaehlt_wem_sie_gehoert()
    {
        var oben = new Dictionary<Traegerschaft, int>(); var versuche = new Dictionary<Traegerschaft, int>();
        foreach (var wem in Enum.GetValues<Traegerschaft>()) for (int nr = 1; nr <= 30; nr++)
        {
            var e = Baue(nr, wem); int erster = -1, neue = 0; Gipfelangriff? alt = null; Laufe(e, () => { if (e.Gipfel.Count > 0 && erster < 0) { erster = e.TagNr; alt = e.Angriff; } if (erster >= 0 && e.Angriff is { } a && !ReferenceEquals(a, alt)) { alt = a; neue++; if (wem == Traegerschaft.Auftraggeber) Ist.Wahr(a.Leute.Select(e.Von).All(x => x.Wo >= Math.Max(1, e.Letztes - 1) || x.Versprochen), "beim Auftraggeber geht danach nur noch, wer schon oben steht oder einen Platz hat"); } });
            oben[wem] = oben.GetValueOrDefault(wem) + e.Oben.Count; versuche[wem] = versuche.GetValueOrDefault(wem) + neue; if (e.Oben.Count > 0) Ist.Gleich(Expeditionsstand.Fertig, e.Stand, "wer oben war, ist fertig");
        }
        Console.WriteLine("       " + string.Join(", ", oben.Select(o => $"{o.Key}: {o.Value} oben, {versuche[o.Key]} Versuche nach dem ersten Gipfel"))); Ist.Wahr(oben[Traegerschaft.Freunde] > oben[Traegerschaft.Auftraggeber] && oben[Traegerschaft.Firma] > oben[Traegerschaft.Auftraggeber], "Freunde und Gäste gehen weiter, ein Auftrag ist erfüllt");
    }

    [Pruefung]
    public static void Ein_versprochener_Platz_gilt_auch_danach()
    {
        int ging = 0, fehlte = 0; for (int nr = 1; nr <= 40; nr++)
        {
            // Er ist der Letzte in der Reihe und beim ersten Mal noch nicht so weit, deshalb fehlt er im ersten Team
            var e = Baue(nr, Traegerschaft.Auftraggeber, versprochen: 8); bool nicht = false; Laufe(e, () => { if (e.Gipfel.Count == 0 && e.Angriff is null) Trauert(e.Von(8), 99); else if (e.Gipfel.Count > 0) { nicht |= !e.Von(8).WarOben; Trauert(e.Von(8), 0); } }); if (!nicht || !e.Von(8).M.Lebt) continue; fehlte++; if (e.Von(8).Angriffe > 0 || e.Von(8).WarOben) ging++; else Console.WriteLine($"         {nr}: {e.Stand} Tag {e.TagNr}, Runden {e.Von(8).Runden}, Obergrenze {e.Von(8).M.Koerper.Obergrenze:0}, genug {e.Von(8).HatGenug}, unten {e.Von(8).BleibtUnten}, erster {e.Gipfel[0].Tag.DayNumber - e.Beginn.DayNumber}");
        }
        Console.WriteLine($"       {ging} von {fehlte} bekamen ihren Versuch noch"); Ist.Wahr(fehlte > 10 && ging > fehlte / 2, "wem ein Platz versprochen ist, der bekommt ihn meistens noch");
    }

    [Pruefung]
    public static void Vier_Ruhetage_fuer_jeden()
    {
        for (int nr = 1; nr <= 40; nr++)
        {
            var e = Baue(nr, Traegerschaft.Freunde, gefahr: 1); Gipfelangriff? alt = null; Laufe(e, () => { if (e.Angriff is not { } a || ReferenceEquals(a, alt)) return; alt = a; foreach (var x in a.Leute.Select(e.Von)) Ist.Wahr(e.TagNr >= x.LetzterAngriff + 4, $"Lauf {nr}: Nr. {x.Nummer} ruht nach seinem Versuch vier Tage"); });
        }
    }

    [Pruefung]
    public static void Der_Charakter_des_Einzelnen_zaehlt()
    {
        // Vier verschiedene Leute im selben Team unter demselben gewöhnlichen Leiter
        var art = new[] { Wesen.Vorsichtig, Wesen.Ehrgeizig, Wesen.Stur, Wesen.Waghalsig, Wesen.Keines }; var oben = new int[5]; var ging = new int[5]; var tot = new int[5];
        for (int nr = 1; nr <= 150; nr++) { var e = Baue(nr, Traegerschaft.Freunde, leute: 11, gefahr: 1.5, wesen: n => n == 1 ? Wesen.Keines : art[(n - 2) % 5]); Laufe(e); foreach (var x in e.Leute.Where(x => x.Nummer > 1)) { int i = (x.Nummer - 2) % 5; if (x.WarOben) oben[i]++; ging[i] += x.Angriffe; if (!x.M.Lebt) tot[i]++; } }
        for (int i = 0; i < 5; i++) Console.WriteLine($"       {art[i]}: {ging[i]} Versuche, {oben[i]} oben, {tot[i]} tot von 300"); Ist.Wahr(ging[0] < ging[4] && ging[4] <= ging[3] + 15, "Vorsichtige gehen seltener, Waghalsige nicht seltener");
    }

    [Pruefung]
    public static void Der_Spieler_wird_gefragt()
    {
        int leiter = 0, mitglied = 0, fragen = 0; for (int nr = 1; nr <= 30; nr++)
        {
            var e = Baue(nr, Traegerschaft.Auftraggeber, spieler: 1); Laufe(e, null, () => e.Fragt is not null); if (e.Fragt == Expeditionsstand.Fertig && e.Gipfel.Count > 0 && e.KannNochmal) { leiter++; Ist.Wahr(e.AuftragErfuellt, "er weiß, dass der Auftrag erfüllt ist"); e.NochEinVersuch(); Ist.Wahr(!e.AuftragErfuellt && e.Fragt is null, "er darf trotzdem weitermachen"); }
            e = Baue(nr, Traegerschaft.Freunde, spieler: 5, gefahr: 1); Laufe(e, null, () => e.MitmachFrage?.Grund == Mitmachgrund.NachVersuch); if (e.MitmachFrage is { Grund: Mitmachgrund.NachVersuch }) { mitglied++; e.AntworteMitmachen(Mitmachen.BleibtUnten); Ist.Wahr(e.Von(5).HatGenug && !e.Von(5).BleibtUnten && e.KannWiederMit(5), "er hilft weiter mit und kann es sich anders überlegen"); }
            e = Baue(nr, Traegerschaft.Auftraggeber, spieler: 5, versprochen: 8); Laufe(e, null, () => e.DarfFragen(5)); if (e.Stand == Expeditionsstand.Laeuft && e.DarfFragen(5)) { fragen++; bool ja = e.FragtNachGipfel(5).Ja; Ist.Wahr(e.Von(5).Erlaubt == ja && !e.DarfFragen(5), "gefragt wird einmal"); }
        }
        Console.WriteLine($"       als Leiter {leiter}, nach dem Versuch {mitglied}, darf fragen {fragen} von 30"); Ist.Wahr(leiter > 5 && fragen > 0, "der Spieler wird gefragt");
    }
}

/// <summary>EICHEN-N Punkt 11: Niemand verhungert oder verdurstet still im Lager.</summary>
public static class HungerTests
{
    /// <summary>Alle sitzen oben, der Spieler teilt selbst ein und gibt keinem einen Auftrag. Das Essen geht aus, und trotzdem stirbt niemand daran.</summary>
    [Pruefung]
    public static void Wer_gehen_kann_steigt_ab()
    {
        int gefragt = 0, lagen = 0; for (int nr = 1; nr <= 30; nr++)
        {
            var (e, _, _) = ExpeditionTests.Baue(nr, 8, 6, gefahr: .1, spieler: 1); for (int i = 0; i < 60 && e.Stand == Expeditionsstand.Laeuft && e.Da.Count(x => x.Wo > 0) < 3; i++) e.Tag();
            if (e.Stand != Expeditionsstand.Laeuft || e.Da.All(x => x.Wo == 0)) continue; lagen++; e.SelbstEinteilen = true; foreach (var l in e.Lager.Skip(1)) typeof(Expeditionslager).GetProperty(nameof(Expeditionslager.Rationen))!.SetValue(l, 0.0);
            for (int i = 0; i < 12 && e.Stand == Expeditionsstand.Laeuft; i++) { var a = e.Da.Select(x => new Tagesauftrag(x.Nummer, Tagwerk.Ruhen, x.Wo, x.Wo)).ToArray(); if (e.EssenFrage(a)) { gefragt++; if (nr % 2 == 0) e.BleibtOhneEssen(); } e.Tag(a); }
            Ist.Wahr(e.Leute.All(x => x.M.Spieler || x.M.Koerper.Ursache is not (Todesursache.Durst or Todesursache.Hunger)), $"Lauf {nr}: niemand verdurstet"); if (nr % 2 == 1) Ist.Wahr(e.Leute.All(x => x.M.Koerper.Ursache is not (Todesursache.Durst or Todesursache.Hunger)), $"Lauf {nr}: auch der Spieler nicht, wenn er nicht ausdrücklich bleibt");
        }
        Console.WriteLine($"       {lagen} Lagen, {gefragt} mal gefragt"); Ist.Wahr(lagen > 10, "es gab genug solche Lagen");
    }
}

/// <summary>EICHEN-N Punkt 9: Wer Flaschen nimmt, hängt an Berg, Jahr und Ansicht.</summary>
public static class FlaschenwahlTests
{
    private static Person P(int hoehe, Wesen w, int nr = 1, int ausdauer = 8) => new(Enumerable.Range(0, 10).Select(i => i == (int)Faehigkeit.Hoehe ? (double)hoehe : i == (int)Faehigkeit.Ausdauer ? ausdauer : 6).ToArray()) { Nummer = nr, Wesen = w, Vertraut = _ => 50 };
    [Pruefung]
    public static void Berg_Jahr_und_Ansicht()
    {
        var k = KletterHilfe.Kern; var f = k.Flaschenwahl; var g = k.Glaube; bool Denkbar(int jahr, double m) => !g.GiltAlsUnmoeglich(Unmoegliches.OhneFlasche, jahr, m);
        foreach (var (berg, m) in new[] { ("Annapurna", 8091.0), ("Dhaulagiri", 8167), ("Makalu", 8485), ("Everest", 8849) }) foreach (var w in new[] { Wesen.Keines, Wesen.Vorsichtig, Wesen.Ehrgeizig, Wesen.Waghalsig }) Console.WriteLine($"       {berg} {w}: " + string.Join(", ", new[] { 5, 6, 7, 8, 9, 10 }.Select(h => $"Höhe {h} {(f.WillOhne(P(h, w), m) ? "ohne" : "mit")}")));
        Ist.Wahr(!Denkbar(1977, 8849) && Denkbar(1979, 8849), "am Everest war es bis 1978 undenkbar (P195)"); Ist.Wahr(Denkbar(1965, 8091) && Denkbar(1965, 8485), "an Annapurna und Makalu war es 1965 denkbar");
        Ist.Wahr(!f.Nimmt(P(9, Wesen.Keines), new[] { P(9, Wesen.Keines) }, 7900, _ => true), "unter 8.000 m nimmt niemand Flaschen"); Ist.Wahr(f.Nimmt(P(10, Wesen.Waghalsig), new[] { P(10, Wesen.Waghalsig) }, 8849, _ => false), "wer es für unmöglich hält, nimmt welche");
        Ist.Wahr(f.WillOhne(P(8, Wesen.Ehrgeizig), 8485) && !f.WillOhne(P(8, Wesen.Vorsichtig), 8485), "Ehrgeizige wollen es eher als Vorsichtige"); Ist.Wahr(f.Nimmt(P(8, Wesen.Ehrgeizig), new[] { P(8, Wesen.Ehrgeizig), P(3, Wesen.Vorsichtig, 2), P(3, Wesen.Vorsichtig, 3), P(3, Wesen.Vorsichtig, 4) }, 8167, _ => true), "gegen die meisten setzt der Leiter es nicht durch");
    }

    /// <summary>EICHEN-O Punkt 2: eine Untergrenze für alle, ab 8.400 m Höhe 8 und Ausdauer 8, darunter Höhe 6. Planung und Expedition sagen dasselbe.</summary>
    [Pruefung]
    public static void Eine_Untergrenze_fuer_alle()
    {
        var f = KletterHilfe.Kern.Flaschenwahl; foreach (var (h, a, m, geht) in new[] { (8, 8, 8849.0, true), (8, 7, 8849, false), (10, 7, 8848, false), (7, 9, 8516, false), (6, 3, 8399, true), (5, 9, 8091, false), (3, 3, 7900, true) }) Ist.Gleich(geht, f.KannOhne(h, a, m), $"Höhe {h}, Ausdauer {a} auf {m} m");
        foreach (var w in Enum.GetValues<Wesen>()) { Ist.Wahr(!f.WillOhne(P(10, w, 1, 7), 8849, Zielgewicht.Traum), $"{w}: unter der Grenze geht niemand ohne"); Ist.Wahr(!f.WillOhne(P(5, w), 8091, Zielgewicht.Traum), $"{w}: auch am kleinen Achttausender"); } Ist.Wahr(f.WillOhne(P(8, Wesen.Waghalsig), 8849), "Waghalsige gehen schon mit 8 und 8");
    }
}

/// <summary>EICHEN-N Punkte 6 und 7: Gipfelwind in der Vorhersage, Kälte vorausgerechnet.</summary>
public static class VorausblickTests
{
    [Pruefung]
    public static void Kaelte_wird_vorausgerechnet()
    {
        var r = KoerperHilfe.Regeln; var k = new Koerper(KoerperHilfe.Mensch(6), r); Umgebung U(double grad, double gefuehlt) => new(new DateOnly(1980, 5, 1), 8000, grad, gefuehlt); double vorher = k.Unterkuehlung + k.FrostFuesse + k.FrostHaende;
        int mild = r.KaltNach(k, 10, Kaelteort.Unterwegs, _ => U(-5, -8), 2, false).Kalt, kurz = r.KaltNach(k, 1, Kaelteort.ImFreien, _ => U(-35, -60), 2, false).Kalt, lang = r.KaltNach(k, 20, Kaelteort.ImFreien, _ => U(-35, -60), 2, false).Kalt, umschwung = r.KaltNach(k, 20, Kaelteort.ImFreien, h => h < 3 ? U(-5, -8) : U(-5, -50), 2, false).Kalt;
        Console.WriteLine($"       mild {mild}, eine Stunde Sturm {kurz}, zwanzig Stunden Sturm {lang}, Umschwung nach drei Stunden {umschwung}"); Ist.Gleich(0, mild, "bei milder Luft droht nichts"); Ist.Wahr(lang == 3 && kurz < lang, "je länger, desto schlimmer"); Ist.Gleich(0, umschwung, "was er noch nicht merkt, rechnet er nicht"); Ist.Gleich(vorher, k.Unterkuehlung + k.FrostFuesse + k.FrostHaende, "es ändert nichts");
        var p = new Person(Enumerable.Repeat(6.0, 10).ToArray()); var e = KletterHilfe.Kern.Entscheidung; Ist.Wahr(e.Gefahr(p, new Moeglichkeit(Was.Weiter) { KaltDanach = new(2, 0) }) > e.Gefahr(p, new Moeglichkeit(Was.Weiter)), "und es zählt beim Entscheiden");
    }
}

/// <summary>EICHEN-N Punkt 5: Spuren kostet auf der Expedition Kraft wie auf der einzelnen Tour.</summary>
public static class SpurTests
{
    [Pruefung("test")]
    public static void Tiefer_Schnee_kostet_Kraft()
    {
        (int Oben, double Kraft, int Tag) Lauf(Schneeteil[]? schnee) { int oben = 0, n = 0, tage = 0; double kraft = 0; for (int nr = 1; nr <= 30; nr++) { var (e, berg, _) = ExpeditionTests.Baue(nr, 8, 8, tage: 75, koennen: 7); berg.Schnee = schnee; while (e.Stand == Expeditionsstand.Laeuft) { e.Tag(); if (e.TagNr <= 15) foreach (var x in e.Da) { kraft += x.M.Koerper.Energie; n++; } } oben += e.Leute.Count(x => x.WarOben); tage += e.TagNr; } return (oben, kraft / n, tage / 30); }
        Schneeteil[] S(MountainMaster.Kern.Welt.Schneestufe t, bool spur) => new[] { new Schneeteil(t, spur, MountainMaster.Kern.Bewegung.Untergrund.Fest, 1) }; var fest = Lauf(S(MountainMaster.Kern.Welt.Schneestufe.Keiner, false)); var tief = Lauf(S(MountainMaster.Kern.Welt.Schneestufe.Huefttief, false)); var spur = Lauf(S(MountainMaster.Kern.Welt.Schneestufe.Huefttief, true));
        Console.WriteLine($"       fest {fest}, hüfttief {tief}, hüfttief mit Spur {spur}"); Ist.Wahr(tief.Kraft < spur.Kraft - .3 && tief.Oben < fest.Oben, "wer spurt, ist müder, und es kommen weniger hinauf"); Ist.Wahr(spur.Kraft <= fest.Kraft + 1, "in der Spur geht es fast wie auf festem Boden");
    }
}
