using MountainMaster.Kern;
using MountainMaster.Kern.AndereTeams;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Tests.AndereTeams;

/// <summary>Wer sonst noch da ist (S4.6): Hobbyleute (P91), wie viel los ist (P80), Konkurrenten (P285), Firmen (P166).</summary>
public static class AndrangTests
{
    [Pruefung]
    public static void Hobbyleute_wie_im_Konzept()
    {
        var r = KletterHilfe.Kern.Teamregeln; var w = new Zufall(1); const int n = 60000; var schnitt = new double[n]; int fuenf = 0, sechs = 0, zwei = 0, max = 0;
        for (int i = 0; i < n; i++) { var k = Hobbyleute.Koennen(r, w); schnitt[i] = k.Average(x => (double)x); int f = k.Count(x => x == 5); if (f > 0) fuenf++; if (f == 2) zwei++; if (k.Contains((byte)6)) { sechs++; Ist.Wahr(k.Count(x => x >= 5) == 1, "neben einer 6 keine zweite Stärke"); } Ist.Wahr(f <= 2, "höchstens zweimal eine 5"); max = Math.Max(max, k.Max()); }
        Array.Sort(schnitt); Console.WriteLine($"       Schnitt {schnitt.Average():0.00}, 5 bis 95 % {schnitt[n / 20]:0.0} bis {schnitt[n * 19 / 20]:0.0}, höchstens {schnitt[^1]:0.0}, mit einer 5 {fuenf * 100.0 / n:0.0} %, mit einer 6 {sechs * 100.0 / n:0.0} %");
        Ist.Wahr(Math.Abs(schnitt.Average() - 3) < .07, "im Schnitt 3"); Ist.Wahr(schnitt[n / 20] is >= 1.7 and <= 2.0 && schnitt[n * 19 / 20] is >= 3.7 and <= 4.0, "meist 1,8 bis 3,9"); Ist.Wahr(schnitt[^1] <= 4.3, "höchstens rund 4,2"); Ist.Wahr(Math.Abs(fuenf / (double)n - 1 / 6.0) < .01, "jeder Sechste hat eine 5"); Ist.Wahr(Math.Abs(sechs / (double)n - .0225) < .004, "jeder Fünfzigste eine 6"); Ist.Gleich(6, max, "mehr als 6 kann keiner");
        for (int s = 1; s <= 6; s++) { var g = Hobbyleute.Gruppe(r, w, s, Math.Min(4, s))!; Ist.Wahr(g.Count is >= 1 and <= 5 && Hobbyleute.Passt(g[0], s, Math.Min(4, s), true) && g.All(k => Hobbyleute.Passt(k, s, Math.Min(4, s), false)), $"zur Stufe {s} passt die ganze Gruppe"); } Ist.Wahr(Hobbyleute.Gruppe(r, w, 7, 0) is null, "für Stufe 7 gibt es keine Hobbyleute");
    }

    [Pruefung("gegend")]
    public static void Wie_viele_es_wo_sind()
    {
        // Die Werte je Region aus dem Konzept
        var r = KletterHilfe.Kern.Teamregeln; double Region(string teil, int jahr) => KletterHilfe.Kern.Daten!["wie_viel_los"].GetProperty("ziele").EnumerateObject().Where(p => p.Name.Contains(teil)).Sum(p => r.Los(p.Name, jahr).Gruppen);
        foreach (var (teil, a, b) in new[] { ("PENNINE", 31, 68), ("MONT_BLANC", 25, 55), ("BERNESE", 19, 42), ("DOLOMIT", 15, 32), ("HIMALAYA", 0, 0), ("KARAKORAM", 0, 0) }) { double x = Region(teil, 1963), y = Region(teil, 2020); Console.WriteLine($"       {teil} {x:0.0} und {y:0.0}"); Ist.Wahr(Math.Abs(x - a) <= 1.3 && Math.Abs(y - b) <= 3.1, $"{teil} rund {a} und {b}"); }
        Ist.Gleich(1.0, r.Schwere(3), "bis Stufe 3"); Ist.Gleich(.6, r.Schwere(4), "Stufe 4"); Ist.Gleich(.03, r.Schwere(6), "Stufe 6"); Ist.Gleich(0.0, r.Schwere(7), "darüber niemand"); Ist.Gleich(1.0, r.Zustieg(2), "zwei Stunden"); Ist.Gleich(.2, r.Zustieg(8), "acht Stunden"); Ist.Gleich(.05, r.Zustieg(9), "weiter");
    }

    [Pruefung("gegend")]
    public static void Am_Eiger_im_Sommer()
    {
        using var k = TeamHilfe.Kern(1990); var a = k.Andrang; var g = k.Gelaende!; Ist.Wahr(a.Ziele.Count > 20, "es gibt Routen für sie"); foreach (var z in a.Ziele) Ist.Wahr(Math.Max(z.Route.WertFels, z.Route.WertEis) <= 6 && k.Welt!.Jahr.Kennt(z.Route.Nr) && z.Route.Folgt is null, "nur bekannte Routen bis Stufe 6, jede einmal");
        double Schnitt(int monat) => Enumerable.Range(1, 28).Average(d => a.Erwartet(new DateOnly(1990, monat, d))); Ist.Gleich(0.0, Schnitt(1), "im Januar niemand"); Ist.Wahr(Schnitt(7) > 5, "im Juli viele");
        var gut = TeamHilfe.GuterTag(k, new DateOnly(1990, 7, 1)); Ist.Wahr(a.Erwartet(gut) >= a.Schoen, "am schönen Tag mehr als im Schnitt"); var sturm = Enumerable.Range(0, 120).Select(i => new DateOnly(1990, 5, 20).AddDays(i)).FirstOrDefault(d => k.Welt!.Vorhersage.Tagesphase(k.Welt.Zone, d) == Phase.Sturm && k.Welt.Wetter.PhaseAn(k.Welt.Zone, d, 0).Art == Phase.Sturm); if (sturm != default) Ist.Gleich(0.0, a.Erwartet(sturm), "im Sturm niemand");
        // Verteilt wird nach dem Gewicht, und ein Tag ist immer derselbe
        int leicht = 0, schwer = 0; for (int i = 0; i < 400; i++) foreach (var z in a.Heute(gut, new Zufall(i))) if (z.Route.Ziel.EndsWith("_EIGER")) { if (Math.Max(z.Route.WertFels, z.Route.WertEis) <= 3) leicht++; else schwer++; } double w3 = a.Ziele.Where(z => z.Route.Ziel.EndsWith("_EIGER") && Math.Max(z.Route.WertFels, z.Route.WertEis) <= 3).Sum(z => z.Gewicht), w4 = a.Ziele.Where(z => z.Route.Ziel.EndsWith("_EIGER")).Sum(z => z.Gewicht) - w3; Ist.Wahr(Math.Abs(leicht / (double)(leicht + schwer) - w3 / (w3 + w4)) < .04, "leichte Routen so oft, wie ihr Gewicht sagt");
        Ist.Folge(a.Heute(gut, new Zufall(5)).Select(z => z.Route.Nr).ToArray(), a.Heute(gut, new Zufall(5)).Select(z => z.Route.Nr).ToArray(), "derselbe Tag, dieselben Gruppen");
        // An beliebten Wegen liegt im Sommer eine Spur, an einer abgelegenen Wand nie (P115)
        int mit = a.LegeSpuren(gut); var spur = k.Welt!.Spuren; bool Hat(string route) => g.Route(route)!.Felder.Any(f => spur.Stand(f, gut, 6) != Spurstand.Keine); Console.WriteLine($"       {mit} Routen mit Spur, Westflanke {Hat(TeamHilfe.Westflanke)}"); Ist.Wahr(Hat(TeamHilfe.Westflanke), "auf der Westflanke war jemand"); Ist.Wahr(!Hat("ROUTE_EIGER_NORTH_FACE_GHILINI_PIOLA_DIRETTISSIMA") || g.Route("ROUTE_EIGER_NORTH_FACE_GHILINI_PIOLA_DIRETTISSIMA")!.Felder.Where(f => spur.Stand(f, gut, 6) != Spurstand.Keine).All(f => a.Ziele.Any(z => z.Route.Felder.Contains(f))), "in der Wand liegt nur dort eine Spur, wo sie sich mit einem beliebten Weg trifft");
    }

    /// <summary>Die Tabelle aus P285, wie oft sich zwei zusammentun, die beide als Erste hinaufwollen.</summary>
    [Pruefung]
    public static void Konkurrenten()
    {
        var kern = KletterHilfe.Kern; var k = kern.Teamregeln.Konkurrenz; var w = new Zufall(5); var kartei = new Kartei(); var wesen = Enumerable.Range(0, 6000).Select(_ => { var n = NeuerKletterer.Gewuerfelt(kern.Anlage, kartei, w, 1963, true); var p = n.Fertig(kartei, w); var e = Wesenszuege.Von(p, kern.Eigenschaften); return e; }).ToArray();
        double Ja(Zielgewicht z, double s, Konkurrenz.Lage a) => Enumerable.Range(0, 3000).Count(i => k.Ja(k.Punkte(wesen[2 * i], z, s, a)) && k.Ja(k.Punkte(wesen[2 * i + 1], z, s, a))) / 30.0; var S = Konkurrenz.Lage.AlleinZuSchwer; var R = Konkurrenz.Lage.Rivale;
        foreach (var (z, s, l, soll) in new[] { (Zielgewicht.Gross, 50.0, Konkurrenz.Lage.Keine, 1.0), (Zielgewicht.Traum, 50, Konkurrenz.Lage.Keine, 0), (Zielgewicht.Gross, 70, Konkurrenz.Lage.Keine, 38), (Zielgewicht.Traum, 70, Konkurrenz.Lage.Keine, 4), (Zielgewicht.Gross, 50, S, 81), (Zielgewicht.Traum, 50, S, 67), (Zielgewicht.Gross, 70, S, 98), (Zielgewicht.Traum, 70, S, 94), (Zielgewicht.Gross, 50, S | R, 4), (Zielgewicht.Traum, 50, S | R, 1) })
        { double ist = Ja(z, s, l); Console.WriteLine($"       {z} Sympathie {s} {l}: {ist:0} % (Konzept {soll} %)"); Ist.Wahr(Math.Abs(ist - soll) <= 7, $"{z} {s} {l}"); }
        Ist.Gleich(Konkurrenz.Zusammen.WieSonst, k.TunSichZusammen(Zielart.Hinauf, Zielart.Hinauf, -9, -9, false), "wer nur hinauf will"); Ist.Gleich(Konkurrenz.Zusammen.Nein, k.TunSichZusammen(Zielart.AlleinOderSchneller, Zielart.Hinauf, 9, 9, false), "allein heißt allein"); Ist.Gleich(Konkurrenz.Zusammen.Geteilt, k.TunSichZusammen(Zielart.AlsErster, Zielart.AlsErster, 3, 0, false), "beide auf null oder mehr"); Ist.Gleich(Konkurrenz.Zusammen.Nein, k.TunSichZusammen(Zielart.AlsErster, Zielart.AlsErster, 3, -1, false), "einer darunter");
        Ist.Gleich(Konkurrenz.Zusammen.WieSonst, k.TunSichZusammen(Zielart.ErsterDesLandes, Zielart.ErsterDesLandes, -5, -5, false), "aus verschiedenen Ländern"); Ist.Gleich(Konkurrenz.Zusammen.Nein, k.TunSichZusammen(Zielart.ErsterDesLandes, Zielart.ErsterDesLandes, -5, -5, true), "aus demselben Land");
    }

    [Pruefung]
    public static void Firmen_am_Everest()
    {
        var f = KletterHilfe.Kern.Teamregeln.Firmen; foreach (var (jahr, sued, nord, kunden, aus, nepal) in new[] { (1995, 2, 2, 8, 3, 7), (2000, 3, 3, 8, 2, 8), (2010, 7, 3, 10, 1, 12), (2020, 12, 3, 10, 1, 15) }) { var s = f.Everest(jahr, "sued"); Ist.Wahr(s == new Firmenregeln.Groesse(sued, kunden, aus, nepal), $"Süden {jahr}: {s}"); Ist.Gleich(nord, f.Everest(jahr, "nord").Teams, $"Norden {jahr}"); }
        Ist.Gleich(0, f.Everest(1994, "sued").Teams, "vor 1995 keine"); const string sud = "ROUTE_MOUNT_EVEREST_SOUTHEAST_RIDGE_SOUTH_COL"; Ist.Wahr(f.Hergerichtet(sud, new DateOnly(1995, 4, 10)) is not null, "im Frühjahr 1995 hergerichtet"); Ist.Wahr(f.Hergerichtet(sud, new DateOnly(1994, 4, 10)) is null && f.Hergerichtet(sud, new DateOnly(1995, 10, 10)) is null && f.Hergerichtet("ROUTE_MOUNT_EVEREST_SOUTHWEST_FACE", new DateOnly(2010, 4, 10)) is null, "davor, im Herbst und in der Südwestwand nicht");
        // Eine Saison, jedes Team ist eine Gruppe mit einem Wurf je Etappe
        var h = new[] { 5300.0, 6060, 6400, 7250, 7950 }; int oben = 0, unfaelle = 0, tot = 0, teams = 0; var uhr = System.Diagnostics.Stopwatch.StartNew(); var gipfel = new List<int>();
        for (int nr = 0; nr < 60; nr++)
        {
            var w = new Zufall("firma" + nr); var von = new DateOnly(2010, 4, 1); var berg = new Leiten.ExpeditionTests.Testberg(h, 8849, von, w); int namen = 0;
            foreach (int _ in Enumerable.Range(0, 7)) { var t = new Firmenteam { Nr = ++teams, Route = sud, Groesse = f.Everest(2010, "sued"), Hoehen = h, Beginn = von, Bis = new DateOnly(2010, 5, 31) }; int tage = 0; for (var d = von; t.Tag(d, berg, KletterHilfe.Kern.Expeditionsplaner.Hoehe, k => ++namen, w); d = d.AddDays(1)) { Ist.Wahr(++tage < 90, "hört auf"); Ist.Wahr(t.Lager >= 0 && t.Lager < h.Length, "steht in einem Lager"); if (tage == 20) t = Firmenteam.Laden(System.Text.Json.Nodes.JsonNode.Parse(t.Speichern().ToJsonString())!.AsObject()); } if (t.Gipfel is { } g) { oben++; gipfel.Add(g.DayNumber - von.DayNumber); } unfaelle += t.Unfaelle.Count; tot += t.Unfaelle.Count(u => u.Tot); }
        }
        gipfel.Sort(); Console.WriteLine($"       {teams} Teams in {uhr.ElapsedMilliseconds} ms, oben {oben}, Unfälle {unfaelle}, Tote {tot} (je 100 Leute {tot * 100.0 / (teams * 23):0.0}), Gipfel meist um Tag {gipfel[gipfel.Count / 2]}"); Ist.Wahr(oben > teams * .7, "die meisten kommen in einer Saison hinauf"); Ist.Wahr(gipfel[gipfel.Count / 2] is > 25 and < 60, "nach vier bis acht Wochen Anpassung"); Ist.Wahr(uhr.ElapsedMilliseconds < 3000, "das kostet fast nichts");
        Ist.Gleich(2.0, Firmenteam.Besetzt(1, 4, 5), "fünf Leute an vier Stücken Seil"); Ist.Gleich(1.0, Firmenteam.Besetzt(1, 4, 1), "einer allein");
    }
}
