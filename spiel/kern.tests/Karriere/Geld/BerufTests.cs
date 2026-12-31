using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Geld;
using static MountainMaster.Tests.Karriere.Geld.Geldprobe;

namespace MountainMaster.Tests.Karriere.Geld;

/// <summary>Beruf und Urlaub (WM5.1): Lohn je Land, freinehmen, zu spät kommen, führen, kündigen und Profi werden.</summary>
public static class BerufTests
{
    [Pruefung]
    public static void Urlaub_wie_in_der_Tabelle_und_dazwischen_gleichmaessig()
    {
        var r = Neu().G.R;
        Ist.Gleich((17, 25, 28, 30, 30), (r.Urlaubstage("Deutschland", 1963), r.Urlaubstage("Deutschland", 1975), r.Urlaubstage("Deutschland", 1980), r.Urlaubstage("Deutschland", 1990), r.Urlaubstage("Deutschland", 2015)), "Deutschland, 1975 sind es 25 (P79)");
        Ist.Gleich((9, 0, 10, 22, 14), (r.Urlaubstage("USA", 1963), r.Urlaubstage("China", 1970), r.Urlaubstage("Nepal", 1963), r.Urlaubstage("Peru", 1990), r.Urlaubstage("Chile", 2020)), "andere Länder");
        var p = Neu();
        int w = p.Dazu(Berufe.Hilfsarbeit);
        Ist.Gleich(17, p.G.Urlaubsrest(w, 1963), "neue Stelle am 1. Januar, das ganze Jahr kommt noch");
        // 15 Urlaubstage am Stück sind mit den Wochenenden 23 freie Tage: Freitagabend bis Sonntag in drei Wochen
        Ist.Gleich(0, p.G.Urlaub(w, T(1963, 7, 6), T(1963, 7, 28)).VerlorenerLohn, "23 Tage am Stück mit 15 Urlaubstagen");
        p.G.NimmFrei(w, T(1963, 7, 6), T(1963, 7, 28));
        Ist.Gleich(2, p.G.Urlaubsrest(w, 1963), "danach bleiben zwei Tage");
        Ist.Wahr(!p.G.Arbeitet(w, T(1963, 7, 10)) && p.G.Arbeitet(w, T(1963, 7, 29)), "im Urlaub frei, danach wieder Arbeit");
        Etwa(3 * 600 / 21.7, p.G.Urlaub(w, T(1963, 9, 2), T(1963, 9, 6)).VerlorenerLohn, .01, "aufgebraucht heißt unbezahlt, je Tag ein 21,7tel");
        int halb = p.Dazu(Berufe.Teilzeit11), arzt = p.Dazu(Berufe.Arzt), ski = p.Dazu(Berufe.Bau);
        Ist.Gleich((9, 0, 0), (p.G.Urlaubsrest(halb, 1963), p.G.Urlaubsrest(arzt, 1963), p.G.Urlaubsrest(ski, 1963)), "halbe Stelle, Arzt, Saison");
        p.Bis(1963, 5, 1);
        int neu = p.Dazu(Berufe.Fabrik);
        Ist.Gleich((int)Math.Round(17 * 8 / 12.0), p.G.Urlaubsrest(neu, 1963), "neue Stelle im Mai, acht Zwölftel");
        p.Bis(1964, 1, 1);
        Ist.Gleich(18, p.G.Urlaubsrest(w, 1964), "am 1. Januar neuer Urlaub, der alte ist verfallen");
    }

    [Pruefung]
    public static void Was_eine_grosse_Tour_Hilfsarbeiter_und_Lehrer_kostet()
    {
        var p = Neu();
        int arbeiter = p.Dazu(Berufe.Hilfsarbeit), lehrer = p.Dazu(Berufe.Lehrer);
        int V(int w, int m1, int m2, int t2) => p.G.Urlaub(w, T(1963, m1, m1 == 7 ? 11 : 1), T(1963, m2, t2)).VerlorenerLohn;
        // Die vier Zeilen aus P218
        Ist.Gleich((0, 0), (V(arbeiter, 7, 7, 31), V(lehrer, 7, 7, 31)), "Alpen, drei Wochen im Juli");
        Etwa(1330, V(arbeiter, 6, 8, 31), .03, "Hilfsarbeiter im Karakorum, Juni bis August"); Etwa(2700, V(lehrer, 6, 8, 31), .02, "Lehrer im Karakorum");
        Etwa(1330, V(arbeiter, 3, 5, 31), .03, "Hilfsarbeiter in Nepal, März bis Mai"); Etwa(5400, V(lehrer, 3, 5, 31), .02, "Lehrer in Nepal im Frühjahr");
        Etwa(1330, V(arbeiter, 9, 11, 30), .03, "Hilfsarbeiter in Nepal, September bis November"); Etwa(10800, V(lehrer, 9, 11, 30), .02, "Lehrer in Nepal im Herbst, ein ganzes Jahr");
        int vorher = p.G.Konto(lehrer);
        p.G.NimmFrei(lehrer, T(1963, 3, 1), T(1963, 5, 31));
        Etwa(5400, vorher - p.G.Konto(lehrer), .02, "und so viel geht ab");
        Ist.Wahr(!p.G.Arbeitet(lehrer, T(1963, 6, 12)) && p.G.Arbeitet(lehrer, T(1963, 9, 2)), "bis zum neuen Schuljahr ohne Dienst");
    }

    [Pruefung]
    public static void Studium_verschiebt_sich_nach_langen_Touren_und_endet_im_Beruf()
    {
        var p = Neu();
        int w = p.Dazu(Berufe.Lehrer, alter: 19);
        Ist.Gleich(Berufe.Student, p.G.Beruf(w), "mit 19 studiert er noch (P159)");
        p.G.NimmFrei(w, T(1963, 10, 1), T(1963, 11, 30));
        p.Bis(1965, 1, 3);
        Ist.Gleich(Berufe.Student, p.G.Beruf(w), "wegen der Tour noch nicht fertig (P218)");
        p.Bis(1965, 12, 10);
        Ist.Gleich(Berufe.Lehrer, p.G.Beruf(w), "elf Monate später fertig");
        int lehrling = p.Dazu(Berufe.Buero);
        Ist.Gleich(Berufshindernis.KeinAbitur, p.G.DarfBeruf(lehrling, Berufe.Arzt), "mit Lehre kein Studium (P300)");
        int frei = p.Dazu(Berufe.Hilfsarbeit);
        Ist.Wahr(p.G.WechsleBeruf(frei, Berufe.Kamera) && p.G.Beruf(frei) == Berufe.Student, "Kameramann braucht ein Jahr Ausbildung");
        p.Bis(1966, 12, 20);
        Ist.Gleich(Berufe.Kamera, p.G.Beruf(frei), "nach einem Jahr");
    }

    [Pruefung]
    public static void Lohn_nach_Land_und_Staatsgehalt_bis_1989()
    {
        var p = Neu();
        int us = p.Dazu(Berufe.Hilfsarbeit, land: "AMERICAN", ort: "Denver"), np = p.Dazu(Berufe.Hilfsarbeit, land: "NEPALESE", ort: "Kathmandu"), de = p.Dazu(Berufe.Ingenieur), pl = p.Dazu(Berufe.Lehrer, land: "POLISH", ort: "Krakau"),
            ddr = p.Dazu(Berufe.Hilfsarbeit, ort: "Dresden"), ch = p.Dazu(Berufe.Hilfsarbeit, land: "GERMAN", ort: "Zürich");
        Ist.Gleich((720, 210, 1200, 900, 450, 720), (p.G.Lohn(us), p.G.Lohn(np), p.G.Lohn(de), p.G.Lohn(pl), p.G.Lohn(ddr), p.G.Lohn(ch)), "USA, Nepal, Deutschland, Polen, DDR und ein Deutscher in Zürich (P160, es zählt der Wohnort)");
        Ist.Gleich(Berufe.Staat, p.G.Beruf(pl), "in Polen zahlt der Staat, niemand hat einen Beruf (P159)");
        Ist.Wahr(!p.G.ImKader(pl) && p.G.ImKader(p.Dazu(Berufe.Hilfsarbeit, land: "RUSSIAN", ort: "Moskau")), "nur in der Sowjetunion und in China gibt es den Kader (P83)");
        Ist.Gleich((310, 260, 40), (Rest("AMERICAN", "Denver"), Rest("GERMAN", "München"), Rest("NEPALESE", "Kathmandu")), "das bleibt einem Hilfsarbeiter");
        int Rest(string land, string ort) { int w = p.Dazu(Berufe.Hilfsarbeit, land: land, ort: ort); double u = p.G.Ueberschuss(w); return (int)Math.Round(u / 10.0, MidpointRounding.AwayFromZero) * 10; }
        p.Bis(1990, 1, 2);
        Ist.Gleich((Berufe.Lehrer, 450), (p.G.Beruf(pl), p.G.Lohn(pl)), "ab 1990 zählt der eigene Beruf, Lohnstufe niedrig");
    }

    [Pruefung]
    public static void Bergfuehrer_verdienen_nach_Lebenswerk_und_fuehren_hoechstens_180_Tage()
    {
        var p = Neu(true);
        var k = p.K.Kern.Kartei[p.Ich];
        foreach (var (f, w) in new[] { (Faehigkeit.Orientierung, 5), (Faehigkeit.Risiko, 5), (Faehigkeit.Fuehrung, 5), (Faehigkeit.Fels, 4), (Faehigkeit.Eis, 4), (Faehigkeit.Ueberleben, 4) }) k[f] = w;
        p.G.BeginneMit(p.Ich, Berufe.Hilfsarbeit, 0);
        Ist.Gleich(Berufshindernis.KannZuWenig, p.G.DarfBeruf(p.Ich, Berufe.Bergfuehrer), "Ausdauer fehlt noch");
        k[Faehigkeit.Ausdauer] = 4;
        Ist.Wahr(p.G.WechsleBeruf(p.Ich, Berufe.Bergfuehrer), "jetzt darf er (P89)");
        foreach (var (lw, imJahr) in new[] { (0, 9000), (300, 11700), (1000, 14400), (2500, 18000), (3000, 22500), (7000, 27000) }) { p.Lebenswerk[p.Ich] = lw; Ist.Gleich(imJahr, p.G.Lohn(p.Ich) * 12, "im Jahr höchstens bei Lebenswerk " + lw); }
        p.Lebenswerk[p.Ich] = 3500;
        var fuehrungen = new List<Fuehrung>();
        p.K.Verteiler.Hoere<Gefuehrt>("pruefung", m => fuehrungen.Add(m.Fuehrung));
        for (int i = 0; i < 7; i++) p.K.Kalender.SetzeWochentag((DayOfWeek)i, new Tagesplan(new Tat("arbeit")));
        p.K.Kalender.SetzeHalt(Anhaltegrund.GeldAus, false);
        p.Bis(1964, 1, 2);
        Ist.Gleich(180 * 125, p.G.Buchungen(p.Ich).Where(b => b.Was == nameof(Einnahme.Fuehren) && b.Tag.Year == 1963).Sum(b => b.Betrag), "wer jeden Tag führen will, führt 180 Tage im Jahr");
        Ist.Wahr(fuehrungen.Count > 60 && fuehrungen.All(f => f.Kunden.Count is >= 1 and <= 3 && f.Stufe <= 6), $"mit Kunden und Ziel, {fuehrungen.Count} Führungen");
        Ist.Wahr(fuehrungen.Any(f => f.Skikurs) && fuehrungen.Count(f => !f.Skikurs) > 30, "im Winter die Hälfte Skikurs");
        Ist.Wahr(fuehrungen.Where(f => !f.Skikurs).All(f => Geldregeln.Km(p.G.R.Lage("München")!.Value, (p.K.Regeln.Berge[f.Ziel].Breite, p.K.Regeln.Berge[f.Ziel].Laenge)) <= 250), "höchstens 250 km weit");
        Console.WriteLine($"  Führungen im ersten Jahr: {fuehrungen.Count}, davon Skikurs {fuehrungen.Count(f => f.Skikurs)}, Stufe 5 {fuehrungen.Count(f => f.Stufe == 5)}, Stufe 6 {fuehrungen.Count(f => f.Stufe == 6)}, zum Beispiel {string.Join(", ", fuehrungen.Where(f => !f.Skikurs).Take(4).Select(f => p.K.Regeln.Berge[f.Ziel].Name))}");
    }

    [Pruefung]
    public static void Wer_zu_spaet_kommt_wird_verwarnt_und_ab_zehn_Tagen_gekuendigt()
    {
        var p = Neu();
        var fehlt = new List<Fehltage>();
        p.K.Verteiler.Hoere<Fehltage>("pruefung", fehlt.Add);
        int a = p.Dazu(Berufe.Hilfsarbeit), b = p.Dazu(Berufe.Hilfsarbeit), arzt = p.Dazu(Berufe.Arzt);
        Zurueck(a, 2); Zurueck(b, 1); Zurueck(arzt, 20);
        Ist.Gleich((Fehlfolge.Spruch, Fehlfolge.Spruch, Fehlfolge.NurDerLohn), (Folge(a), Folge(b), Folge(arzt)), "zwei Tage, ein Tag, und der Arzt hat keinen Chef");
        Zurueck(a, 3);
        Ist.Gleich(Fehlfolge.Verwarnung, Folge(a), "zusammen fünf in zwölf Monaten");
        Zurueck(b, 12, true);
        Ist.Gleich(Fehlfolge.NurDerLohn, Folge(b), "wer gerettet wurde, ist entschuldigt");
        Zurueck(a, 6);
        Ist.Gleich((Fehlfolge.Kuendigung, Berufe.Arbeitslos), (Folge(a), p.G.Beruf(a)), "zusammen elf");
        p.K.Weiter(32);
        Ist.Gleich(Berufe.Hilfsarbeit, p.G.Beruf(a), "nach einem Monat hat er wieder Arbeit");
        Fehlfolge Folge(int w) => fehlt.Last(f => f.Wer == w).Folge;

        void Zurueck(int w, int spaet, bool gerettet = false)
        {
            // Ab an einem Montag, zwei Tage am Berg, und dann dauert es länger
            var ab = p.K.Heute.AddDays(1);
            while (ab.DayOfWeek != DayOfWeek.Monday) ab = ab.AddDays(1);
            var f = p.K.Fahrten.Plane(new Fahrtplan("pruefung", Fahrtart.Tour, Eiger, "", w, new[] { w }, ab, 2)).Fahrt!;
            var plan = f.Rueckkehr;
            // Am Berg ist man schon am Morgen des letzten Tags fertig, deshalb einer mehr. Wochenenden zählen nicht
            int tage = 1;
            for (int n = 0; n < spaet; tage++) if (plan.AddDays(tage - 1).DayOfWeek is not (DayOfWeek.Saturday or DayOfWeek.Sunday)) n++;
            p.Verspaetung = tage;
            if (gerettet) { p.K.BisZu(ab.AddDays(1)); p.G.Entschuldige(w, f.Nr); }
            int bisher = fehlt.Count;
            while (p.K.Fahrten.Finde(f.Nr) is not null || fehlt.Count == bisher && p.K.Heute < plan.AddDays(60)) p.K.Weiter();
        }
    }

    [Pruefung]
    public static void Berufe_der_Gewuerfelten_wie_in_der_Tabelle_von_1963()
    {
        var p = Neu();
        var r = p.G.R;
        var zahl = new Dictionary<string, double>();
        var wuerfel = new Zufall(7);
        const int n = 3000;
        for (int i = 0; i < n; i++)
        {
            var k = NeuerKletterer.Gewuerfelt(p.K.Kern.Anlage, p.K.Kern.Kartei, wuerfel, 1963, wieAndere: true).Fertig(p.K.Kern.Kartei, wuerfel);
            if (r.Staatsland(r.Land(k, 1963), 1963)) continue;
            var (g, w) = r.Berufswuerfel(k, 1963);
            string b = wuerfel.Choices(g, w)[0];
            zahl[b] = zahl.GetValueOrDefault(b) + 1;
        }
        double alle = zahl.Values.Sum();
        Console.WriteLine("  Von 100: " + string.Join(", ", zahl.OrderByDescending(z => z.Value).Select(z => $"{z.Key} {100 * z.Value / alle:0}")));
        foreach (var (b, soll) in new[] { ("Büro", 19), ("Handwerk", 15), ("Hilfsarbeit", 15), ("Lehrer", 12), ("Bergführer", 10), ("Ingenieur", 9), ("Saisonarbeit", 6), ("Teilzeit", 4), ("Arzt", 4), ("Anwalt", 2), ("Kameramann", 3), ("Reich", 1) })
            Ist.Wahr(Math.Abs(100 * zahl.GetValueOrDefault(b) / alle - soll) <= 3.5, $"{b}: soll {soll}, ist {100 * zahl.GetValueOrDefault(b) / alle:0.0}");
    }

    [Pruefung]
    public static void Freie_Tage_und_was_uebrig_bleibt_wie_in_P268()
    {
        var p = Neu();
        var r = p.G.R;
        Ist.Gleich((121, 261, 233), (p.G.FreieTage(Berufe.Hilfsarbeit, "Deutschland"), p.G.FreieTage(Berufe.Ski, "Deutschland"), p.G.FreieTage(Berufe.Teilzeit11, "Deutschland")), "freie Tage im Jahr");
        double Jahr(string b, Wohnung w) => 12 * (r.Durchschnittslohn(b, "Deutschland", 1963, 0) - r.Miete(w) - r.Leben(Lebensart.Sparsam, 1, 0));
        Ist.Gleich((5280.0, 4560.0, 2160.0, 1680.0), (Jahr(Berufe.Hilfsarbeit, Wohnung.Klein), Jahr(Berufe.Ski, Wohnung.Camping), Jahr(Berufe.Teilzeit11, Wohnung.Camping), Jahr(Berufe.Teilzeit11, Wohnung.Klein)), "so viel bleibt im Jahr übrig");
        Ist.Wahr(r.GibtArbeit("SUB_EUROPE__ALPS__WETTERSTEIN_MOUNTAINS", Berufe.Ski, 1963) && !r.GibtArbeit("Berlin", Berufe.Ski, 1963) && !r.GibtArbeit("Kathmandu", Berufe.Ski, 2000), "Skiarbeit gibt es nur an bestimmten Orten (P158)");
        Ist.Wahr(!r.GibtArbeit("SUB_AFRICA__DRAKENSBERG__DRAKENSBERG", Berufe.Ski, 1969) && r.GibtArbeit("SUB_AFRICA__DRAKENSBERG__DRAKENSBERG", Berufe.Ski, 1970), "in den Drakensbergen ab 1970");
        Ist.Wahr(r.InSaison(Berufe.Ski, 1, false) && !r.InSaison(Berufe.Ski, 1, true) && r.InSaison(Berufe.Ski, 7, true), "im Süden sechs Monate verschoben");
    }

    /// <summary>Dieselben Fälle wie in verfahren/spiel/profi_probe.py, hier in der laufenden Welt.</summary>
    [Pruefung]
    public static void Wann_jemand_kuendigt_und_vom_Klettern_lebt()
    {
        var p = Neu();
        int buch = p.Dazu(Berufe.Buero), gut = p.Dazu(Berufe.Buero), vorsichtig = p.Dazu(Berufe.Buero, zuege: "vorsichtig"), arzt = p.Dazu(Berufe.Arzt), arztWichtig = p.Dazu(Berufe.Arzt, wichtig: Bedeutung.SehrWichtig),
            aussteiger = p.Dazu(Berufe.Hilfsarbeit, geld: 0, wichtig: Bedeutung.Lebensinhalt), kinder = p.Dazu(Berufe.Handwerk, wichtig: Bedeutung.SehrWichtig, partner: true, kinder: 2);
        foreach (int w in new[] { buch, aussteiger }) p.G.Bekomme(w, 6200, Einnahme.Buch);
        var weg = new Dictionary<int, int>();
        p.K.Verteiler.Hoere<BerufGewechselt>("pruefung", m => { if (m.Neu == Berufe.Profi) weg.TryAdd(m.Wer, m.Tag.Year - 1962); });
        for (int jahr = 1963; jahr < 1970; jahr++)
        {
            foreach (var (w, m) in new[] { (gut, 20000), (vorsichtig, 20000), (arzt, 20000), (arztWichtig, 20000), (kinder, 10000) }) p.G.Bekomme(w, m, Einnahme.Vortrag);
            p.Bis(jahr + 1, 1, 1);
        }
        Ist.Wahr(!weg.ContainsKey(buch) && !weg.ContainsKey(arzt) && !weg.ContainsKey(kinder), "ein Buchvertrag, der Hobbyarzt und der Vater mit zwei Kindern bleiben im Job");
        Ist.Gleich((2, 3, 2, 1), (weg[gut], weg[vorsichtig], weg[arztWichtig], weg[aussteiger]), "so viele Jahre muss es reichen (P271)");
        Ist.Wahr(p.G.Beruf(aussteiger) != Berufe.Profi, "und wenn das Geld kein halbes Jahr mehr reicht, arbeitet er wieder");
        p.K.Verteiler.Hoere<BerufGewechselt>("pruefung", _ => { });
    }

    [Pruefung]
    public static void Umzug_ins_Ausland_kostet_einen_Monat_und_Lehrer_ein_Jahr()
    {
        var p = Neu();
        int arbeiter = p.Dazu(Berufe.Hilfsarbeit, 5000), lehrer = p.Dazu(Berufe.Lehrer, 5000), inland = p.Dazu(Berufe.Lehrer, 5000, ort: "Berlin");
        foreach (int w in new[] { arbeiter, lehrer }) p.K.Leute.ZiehtUm(w, "Innsbruck");
        p.K.Leute.ZiehtUm(inland, "München");
        Ist.Wahr(!p.G.Arbeitet(arbeiter, T(1963, 1, 15)) && p.G.Arbeitet(arbeiter, T(1963, 2, 4)) && p.G.Arbeitet(inland, T(1963, 1, 15)), "ein Monat ohne Arbeit im Ausland, keiner im Inland (P205)");
        Ist.Gleich((Berufe.Hilfsarbeit, Berufe.Lehrer), (p.G.Beruf(lehrer), p.G.Beruf(inland)), "der Lehrer arbeitet erst als Hilfsarbeiter");
        Ist.Gleich(12, p.G.Urlaubsrest(arbeiter, 1963), "Urlaub nach dem neuen Land");
        p.Bis(1964, 1, 3);
        Ist.Gleich(Berufe.Lehrer, p.G.Beruf(lehrer), "nach zwölf Monaten anerkannt");
    }

    [Pruefung]
    public static void Wer_als_Student_anfaengt_wird_irgendwann_fertig()
    {
        var p = Neu(leute: 10);
        int a = p.Dazu(Berufe.Student, 200, alter: 19);
        Ist.Wahr(p.G.Beruf(a) == Berufe.Student && p.G.Ueberschuss(a) > -400, "er studiert und arbeitet nebenbei");
        p.Bis(1966, 2, 1);
        Ist.Gleich(Berufe.Lehrer, p.G.Beruf(a), "nach dem Studium");
    }
}
