using System.Diagnostics;
using System.Text.Json;
using MountainMaster.Kern;
using MountainMaster.Kern.AndereTeams;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Welt;
using static MountainMaster.Tests.AndereTeams.TeamHilfe;

namespace MountainMaster.Tests.AndereTeams;

/// <summary>Firmen am Everest (P166) und Teams mit Lagern auf der echten Karte aus dem Kartenprojekt (S4.6). Fehlt sie, fallen die Prüfungen aus.</summary>
public static class EverestTeamsTests
{
    internal const string Sued = "ROUTE_MOUNT_EVEREST_SOUTHEAST_RIDGE_SOUTH_COL";
    internal static Spielkern Everest(int jahr, long saat = 3) { var k = KletterHilfe.Neu(saat); if (Ort.Karte(Ort.Everest) is not { } p) throw new PruefungFaelltAus("die Karte massiv_01_everest liegt nur in mountain-master-maps und ist hier nicht da"); Ist.Wahr(k.Betrete(p).Ok, "Everest lädt"); k.BaueWelt(jahr, saat); return k; }
    internal static Mitglied[] Bergleute(Spielkern k, int zahl, int stufe, DateOnly tag, params string[] charakter)
    {
        double basis = k.Gelaende!.Z[k.Gelaende.Route(Sued)!.Felder[0]]; return Leute(k, zahl, stufe, charakter).Select(nr => { k.Koerperregeln.BeginneTour(k.Koerper(nr), k.Wuerfel, tag, basis); var m = k.Mitglied(nr, Ausstattung.Neueste(k.Welt!.Jahr, Teil.Seil, Teil.Steigeisen, Teil.Pickel, Teil.Eisgeraete, Teil.Helm, Teil.Felssicherung, Teil.Steigklemmen, "biwaksack", "schlafsack"), 6); m.Ziel = Zielgewicht.Gross; return m; }).ToArray();
    }

    [Pruefung]
    public static void Ab_1995_richten_Firmen_den_Weg_her()
    {
        foreach (int jahr in new[] { 1994, 2005 })
        {
            using var k = Everest(jahr); var g = k.Gelaende!; var weg = Weg.Auf(g, g.Route(Sued)!, k.Unterwegs.Regeln, false, k.Welt!.Jahr.Steht); var klettern = weg.Stellen.Where(s => s.Klettern).ToArray(); var x = k.BeginneMitAnderen(new DateOnly(jahr, 4, 1), false); var uhr = Stopwatch.StartNew(); int wege = 0; for (int i = 0; i < 65; i++) { k.NeuerTagAmBerg(x.Heute.AddDays(1)); wege += x.Firmen.Sum(f => f.Heute.Count); }
            double s = uhr.Elapsed.TotalSeconds; Console.WriteLine($"       {jahr}: {x.Firmen.Count} Firmenteams, {x.Firmen.Count(f => f.Gipfel is not null)} oben, meist am {x.Firmen.Where(f => f.Gipfel is not null).GroupBy(f => f.Gipfel).OrderByDescending(q => q.Count()).FirstOrDefault()?.Key:dd.MM.}, Tote {x.Firmen.Sum(f => f.Unfaelle.Count(u => u.Tot))}, {klettern.Count(k.Unterwegs.Fixseile.Liegt)} von {klettern.Length} Kletterstellen mit Seil, 65 Tage in {s:0.0} s");
            if (jahr < 1995) { Ist.Gleich(0, x.Firmen.Count, "vorher gibt es keine"); Ist.Gleich(0, k.Unterwegs.Fixseile.Anzahl, "und keine Seile"); continue; }
            Ist.Wahr(x.Firmen.Count > 5 && wege > 100, "sie sind unterwegs"); Ist.Wahr(klettern.All(k.Unterwegs.Fixseile.Liegt), "Seile an allen Kletterstellen bis oben"); Ist.Wahr(klettern.All(q => x.SeilBesitzer(q.FeldVon) == Gemeinschaft.Firma), "sie gehören den Firmen"); Ist.Wahr(x.Firmen.Count(f => f.Gipfel is not null) > x.Firmen.Count / 2, "die meisten kommen hinauf"); Ist.Wahr(s < 10, "ein Tag kostet fast nichts");
            // Jeder darf daran klettern, auch ohne zu fragen
            var wir = Bergleute(k, 2, 7, x.Heute, Neutral); Ist.Wahr(klettern.All(q => k.Vorausschau.DarfAnsSeil!(wir, q)), "an Firmenseilen darf jeder klettern");
            string stand = JsonSerializer.Serialize(k.Speicherstand()); Ist.Wahr(stand.Contains("\"firmen\""), "sie stehen im Spielstand");
            k.BeendeMitAnderen(); k.BaueWelt(jahr, 5); x = k.BeginneMitAnderen(GuterTag(k, new DateOnly(jahr, 4, 28), 7000), false); var team = k.LegeTeamAn(Leute(k, 2, 8, Neutral), Sued, x.Heute); int schritte = 0; Bis(k, Um(x.Heute, 72), () => schritte++ > 400 || team.Tour!.Verlauf.Stuecke.Count(q => q.Fixseil != Fixseilherkunft.Keins) > 3); var am = team.Tour!.Verlauf.Stuecke.Where(q => q.Fixseil != Fixseilherkunft.Keins).ToArray(); Console.WriteLine($"       ein Zweierteam: {team.Tour.Verlauf.Stuecke.Count} Stücke, {am.Length} am Fixseil, {x.Gewartet} mal gewartet"); Ist.Wahr(am.Length > 0 && am.All(q => q.Fixseil == Fixseilherkunft.Fremdes), "sie nehmen die Seile, und im Verlauf steht, dass es fremde waren");
        }
    }

    /// <summary>Auf der Karte sind sie als Menge zu sehen, jeder zu jeder Stunde an genau einem Platz, an engen Stellen mit Stau (SPIELTEST-2, Punkt 19).</summary>
    [Pruefung]
    public static void Leute_von_Firmen_sind_als_Menge_zu_sehen()
    {
        foreach (var (karte, jahr, monat) in new[] { (Ort.Everest, 1996, 4), (Ort.Everest, 2015, 4), ("massiv_02_rolwaling_cho_oyu", 2000, 9) })
        {
            using var k = KletterHilfe.Neu(3); if (Ort.Karte(karte) is not { } p) throw new PruefungFaelltAus(karte + " ist hier nicht da"); Ist.Wahr(k.Betrete(p).Ok, "lädt"); k.BaueWelt(jahr, 3); var x = k.BeginneMitAnderen(new DateOnly(jahr, monat, 1), false); int unterwegs = 0, stau = 0, lager = 0, meiste = 0; var oben = new HashSet<int>();
            for (int i = 0; i < 60; i++)
            {
                k.NeuerTagAmBerg(x.Heute.AddDays(1)); int da = x.Firmen.Where(f => f.Stand != Firmenstand.Fertig).Sum(f => f.Leute);
                foreach (double h in new[] { 0.5, 5, 8, 10, 12, 16, 22 })
                {
                    var o = x.Firmenorte(x.Heute.ToDateTime(TimeOnly.MinValue).AddHours(h)); Ist.Gleich(da, o.Sum(q => q.Leute), $"am {x.Heute:dd.MM.} um {h} sind alle irgendwo"); Ist.Wahr(o.All(q => q.Felder.Length > 0 && (q.Unterwegs || q.Felder.Length == 1 && !q.Stau)), "im Lager stehen sie an einem Platz"); unterwegs += o.Count(q => q.Unterwegs); lager += o.Count(q => !q.Unterwegs); stau += o.Count(q => q.Stau); meiste = Math.Max(meiste, o.Where(q => q.Stau).Select(q => q.Leute).DefaultIfEmpty(0).Max()); foreach (var q in o) foreach (int f in q.Felder) oben.Add(f);
                }
            }
            Console.WriteLine($"       {karte} {jahr}: {x.Firmen.Count} Firmen, {x.Firmen.Count(f => f.Gipfel is not null)} oben, {unterwegs} mal unterwegs, davon {stau} mal Stau mit bis zu {meiste} Leuten, {lager} mal im Lager"); Ist.Wahr(x.Firmen.Count > 0 && unterwegs > 20 && stau > 0 && lager > 20, "sie sind da, unterwegs und stehen an"); Ist.Wahr(x.Firmen.Any(f => f.Gipfel is not null), "und jemand kommt hinauf");
        }
    }

    [Pruefung]
    public static void Eine_Expedition_laesst_andere_an_ihre_Seile_und_Zelte_oder_nicht()
    {
        using var k = Everest(1978); var g = k.Gelaende!; var tag = new DateOnly(1978, 4, 5); var x = k.BeginneMitAnderen(tag, false); var ihre = Bergleute(k, 8, 7, tag, Neutral); var traeger = k.StelleHochtraeger(g.Route(Sued)!.Ziel, Spielkern.Hochtraegerwunsch(6), g.Z[g.Route(Sued)!.Felder[0]], tag, "Nepal"); var alle = ihre.Concat(traeger).ToArray();
        var ex = k.LegeExpeditionAn(ihre[0].Nummer, alle, traeger.Select(t => t.Nummer).ToHashSet(), Sued, tag, 60, flaschen: true); Ist.Wahr(ex is { Expedition: not null, AmBerg: true }, "auf der Normalroute ist Platz für Lager"); int tage = 0; while (tage++ < 45 && ex!.AmBerg && (k.Unterwegs.Fixseile.Anzahl == 0 || ex.Expedition!.Lager.Count(l => l.Steht) < 2)) k.NeuerTagAmBerg(x.Heute.AddDays(1));
        var e = ex!.Expedition!; var weg = Weg.Auf(g, g.Route(Sued)!, k.Unterwegs.Regeln, false, k.Welt!.Jahr.Steht); var mitSeil = weg.Stellen.Where(s => s.Klettern && k.Unterwegs.Fixseile.Liegt(s)).ToArray(); var lager = e.Lager.Select((l, i) => (l, i)).Where(p => p.i > 0 && p.l.Steht).ToArray(); Console.WriteLine($"       nach {tage} Tagen {lager.Length} Lager und {mitSeil.Length} Kletterstellen mit Seil, {e.Stand}");
        Ist.Wahr(mitSeil.Length > 0 && lager.Length > 0, "sie haben Seile gelegt und Lager gebaut"); Ist.Wahr(mitSeil.All(s => x.SeilBesitzer(s.FeldVon) == ex.Nr), "die Seile gehören ihnen");
        var frei = lager.Where(p => e.Schlafplaetze(p.i) - e.Da.Count(l => l.Wo == p.i) >= 2).ToArray(); Ist.Wahr(frei.Length > 0, "irgendwo ist etwas frei");
        foreach (var (sympathie, darf) in new[] { (90.0, true), (5.0, false) })
        {
            var a = Leute(k, 2, 7, Neutral); foreach (int nr in a) { k.Beziehungen.Setze(ihre[0].Nummer, nr, sympathie, sympathie); k.Beziehungen.Setze(nr, ihre[0].Nummer, 50, 50); } var t = k.LegeTeamAn(a, Sued, x.Heute); var wir = t.Leute.ToArray(); Ist.Wahr(ReferenceEquals(ex.Sprecher(), e.Chef.M), "der Leiter entscheidet");
            Ist.Gleich(darf, k.Vorausschau.DarfAnsSeil!(wir, mitSeil[0]), $"bei Sympathie {sympathie} an die Seile"); Ist.Gleich(darf, k.Vorausschau.FremdesZelt!(wir, frei[0].l.Feld), $"bei Sympathie {sympathie} in die Zelte"); Ist.Wahr(!k.Vorausschau.FremdesZelt!(wir, mitSeil[0].FeldVon == frei[0].l.Feld ? weg.Stellen[0].FeldVon : mitSeil[0].FeldVon), "wo kein Lager steht, ist auch kein Zelt");
            if (!darf) { k.Koerperregeln.Verletze(wir[0].Koerper, Zustandsart.Beinbruch, Stufe.Schwer); Ist.Wahr(k.Vorausschau.FremdesZelt!(wir, frei[0].l.Feld) && k.Vorausschau.DarfAnsSeil!(wir, mitSeil[0]), "in Not fragt keiner"); }
        }
        // Nebenan steht noch ein Basislager, man kann sich besuchen und erzählt sich etwas
        Ist.Gleich(Lagergrund.NiemandDa, e.KannHeute(ihre[0].Nummer, Tagwerk.Besuchen), "bisher ist kein anderes Basislager da"); var zweite = Bergleute(k, 4, 6, x.Heute, Neutral); var ex2 = k.LegeExpeditionAn(zweite[0].Nummer, zweite, new HashSet<int>(), Sued, x.Heute, 40); Ist.Wahr(ex2 is not null, "die zweite Expedition hat einen Plan"); Ist.Wahr(ex2 is not null && ex2.Expedition!.AndereDa!(x.Heute), "die beiden sind Nachbarn"); k.Beziehungen.Setze(ihre[0].Nummer, zweite[1].Nummer, 80, 80);
        var felder = weg.Stellen.SelectMany(z => z.Glieder).Select(z => z.Feld).ToArray(); int Weiss(Mitglied m) => felder.Sum(f => (int)m.Karte!.Schwierigkeit(f) + (int)m.Karte.Gefahr(f)); int vorher = Weiss(zweite[1]); Ist.Wahr(ex2!.Expedition!.BesucheAndere!(ex2.Expedition, ex2.Expedition.Leute[1]), "er geht hinüber"); Console.WriteLine($"       nach dem Besuch weiß er {Weiss(zweite[1])} statt {vorher}"); Ist.Wahr(Weiss(zweite[1]) >= vorher, "schlauer oder gleich");
        // Ist die Expedition zu Ende, darf sich jeder bedienen (P118)
        while (ex.AmBerg && tage++ < 120) k.NeuerTagAmBerg(x.Heute.AddDays(1)); var rest = e.Lager.Select((l, i) => (l, i)).Where(q => q.i > 0 && q.l.Steht && e.Schlafplaetze(q.i) >= 2).ToArray(); Ist.Wahr(!ex.AmBerg, "sie ist zu Ende"); Console.WriteLine($"       zu Ende nach {tage} Tagen, {rest.Length} Lager blieben stehen");
        if (rest.Length > 0) { var fremd = Bergleute(k, 2, 7, x.Heute, Neutral); foreach (var m in fremd) k.Beziehungen.Setze(ihre[0].Nummer, m.Nummer, 5, 5); var t = k.LegeTeamAn(fremd.Select(m => m.Nummer).ToArray(), Sued, x.Heute); Ist.Wahr(k.Vorausschau.FremdesZelt!(t.Leute.ToArray(), rest[0].l.Feld), "auch wen der Leiter nicht mochte"); Ist.Wahr(k.Vorausschau.DarfAnsSeil!(t.Leute.ToArray(), mitSeil[0]), "und die Seile auch"); }
    }

    [Pruefung]
    public static void Wer_weniger_Zeit_hat_geht_zuerst()
    {
        using var k = TeamHilfe.Kern(); var tag = GuterTag(k, new DateOnly(1966, 7, 1)); var x = k.BeginneMitAnderen(tag, false); var a = k.LegeTeamAn(Leute(k, 2, 7, Neutral), Mittellegi, tag, tageUebrig: 5); var b = k.LegeTeamAn(Leute(k, 2, 7, Neutral), Mittellegi, tag, tageUebrig: 2); var c = k.LegeTeamAn(Leute(k, 2, 7, Neutral), Mittellegi, tag, tageUebrig: 9);
        Ist.Folge(new[] { (b.Nr, 0), (a.Nr, 1), (c.Nr, 2) }, x.WerZuerst(new[] { a, b, c }).Select(p => (p.Team.Nr, p.TageSpaeter)).ToArray(), "wer am wenigsten Tage hat, zuerst, die anderen je einen Tag später"); k.BeendeMitAnderen();
        x = k.BeginneMitAnderen(tag, false); a = k.LegeTeamAn(Leute(k, 2, 7, Neutral), Mittellegi, tag, will: Zielart.AlsErster, tageUebrig: 5); b = k.LegeTeamAn(Leute(k, 2, 7, Neutral), Mittellegi, tag, will: Zielart.AlsErster, tageUebrig: 2); Ist.Wahr(x.WerZuerst(new[] { a, b }).All(p => p.TageSpaeter == 0), "Konkurrenten sprechen sich nicht ab");
    }
}
