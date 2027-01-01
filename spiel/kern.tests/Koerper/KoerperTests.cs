using MountainMaster.Kern;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Welt;
using static MountainMaster.Tests.KoerperHilfe;

namespace MountainMaster.Tests;

/// <summary>S3.3: Energie, Schlaf, Hunger, Durst, Höhe und Flasche. Jede Regel mit einer festen Lage, erwartet wird, was im Konzept steht.</summary>
public static class KoerperTests
{
    private static readonly Zufall R = new(1);

    [Pruefung]
    public static void Gehen_und_Klettern_kosten_Energie_wie_in_der_Tabelle()
    {
        foreach (var (a, je) in new[] { (2, 8.8), (4, 6.7), (6, 5.4), (8, 4.5), (10, 3.8) })
            Nah(je, Regeln.Kosten(Neu(Mensch(5, ausdauer: a)), Gang(1, 2000, Stueckart.Klettern)), 1e-9, $"eine Stunde Klettern mit Ausdauer {a}");
        // Ausdauer 5 liegt in der Mitte von 6,7 und 5,4
        double f = 6.05 / 6;
        var k = Neu(5);
        void Kostet(double je, Stueck s, string was) => Nah(je * f, Regeln.Kosten(k, s), 1e-9, was);
        var g = Gang(1, 2000);
        Kostet(4, g, "guter Weg"); Kostet(5, g with { Boden = Untergrund.Schutt }, "Schutt"); Kostet(6, g with { Boden = Untergrund.Bruchharsch }, "Bruchharsch"); Kostet(6, g with { Boden = Untergrund.Blankeis }, "Blankeis");
        Kostet(4.5, Gang(1, 2000, Stueckart.Klettern) with { Gesichert = true }, "gesichertes Klettern"); Kostet(3, Gang(1, 2000, Stueckart.Klettern) with { MitHaken = true, Gesichert = true }, "mit Haken halb so viel wie frei");
        double[][] platz = { new[] { 5, 4.5, 4, 4 }, new[] { 9, 6, 4.5, 4.5 }, new[] { 10, 7, 5.5, 5 }, new[] { 11, 8, 6.5, 5.5 } };
        for (int tief = 1; tief <= 4; tief++)
        {
            for (int p = 1; p <= 4; p++) Kostet(platz[tief - 1][p - 1], g with { Art = Stueckart.Spuren, Schnee = (Schneestufe)tief, PlatzInReihe = p }, $"Schnee {tief}, Platz {p}");
            Kostet(new[] { 4, 4.5, 5, 5.5 }[tief - 1], g with { Schnee = (Schneestufe)tief, FertigeSpur = true }, $"fertige Spur in Schnee {tief}");
        }
        foreach (var (last, mal) in new[] { (0, 1.0), (.25, 1.02), (.5, 1.05), (.75, 1.17), (1, 1.35) }) Kostet(4 * mal, g with { LastAnteil = last }, $"Last {last}");
        Nah(4 * f * 2.2, Regeln.Kosten(k, g with { LastAnteil = 4 / 3.0 }), .001, "ein Drittel zu viel");
        Nah(4 * f + 9, Regeln.Kosten(k, g with { Fehlversuche = 3 }), 1e-9, "ein Fehlversuch kostet 3");
        Nah(4 * f + 4, Regeln.Kosten(k, g with { Ziehen = Ziehen.Zieht }), 1e-9, "Ziehen kostet den Vorderen 4"); Nah(4 * f + 2, Regeln.Kosten(k, g with { Ziehen = Ziehen.WirdGezogen }), 1e-9, "und den Zweiten 2");
    }

    [Pruefung]
    public static void Schnell_und_vorsichtig_kosten_auf_derselben_Strecke_mehr()
    {
        foreach (var (a, mal, zeit) in new[] { (4, 1.5, 1.0), (5, 1.45, .92), (7, 1.35, .75), (10, 1.2, .45) })
        {
            var k = Neu(a);
            Nah(mal, Regeln.Kosten(k, Gang(zeit, 2000) with { Gangart = Gangart.Schnell }) / Regeln.Kosten(k, Gang(1, 2000)), 1e-9, $"schnell mit Ausdauer {a}");
        }
        var n = Neu(5);
        Nah(1.1, Regeln.Kosten(n, Gang(1.5, 2000) with { Gangart = Gangart.Vorsichtig }) / Regeln.Kosten(n, Gang(1, 2000)), 1e-9, "vorsichtig");
    }

    [Pruefung]
    public static void In_der_Hoehe_kostet_alles_mehr()
    {
        var k = Neu(5);
        foreach (var (h, ohne, mit) in new[] { (6000, 1.3, 1.3), (7000, 1.7, 1.2), (8000, 2.3, 1.4), (8850, 2.9, 1.5) })
        {
            Nah(ohne, Regeln.HoehenVerbrauch(k, h, false), 1e-9, $"ohne Flasche auf {h} m"); Nah(mit, Regeln.HoehenVerbrauch(k, h, true), 1e-9, $"mit Flasche auf {h} m");
        }
        Nah(1 + 1.3 * .8, Regeln.HoehenVerbrauch(Neu(8), 8000, false), 1e-9, "mit Höhe 8 ein Fünftel weniger Mehrverbrauch"); Nah(1 + 1.3 * 1.25, Regeln.HoehenVerbrauch(Neu(1), 8000, false), 1e-9, "mit Höhe 1 ein Viertel mehr");
        Nah(4 * .72 * 6.05 / 6 * 2.3 + .4, Regeln.Kosten(k, Gang(1, 8000)), 1e-9, "eine Stunde auf 8.000 m, langsam und gleichmäßig, dazu der Verlust je Stunde");
        Nah(.4 * .8, Regeln.Kosten(k, Gang(1, 8000, Stueckart.Sichern)), 1e-9, "im Sitzen ein Fünftel weniger");
        // Abzug beim Klettern
        foreach (var (w, a) in new[] { (1, new[] { .9, 2.7, 4.5 }), (3, new[] { .7, 2.1, 3.5 }), (5, new[] { .5, 1.5, 2.5 }), (7, new[] { .4, 1.1, 1.9 }), (8, new[] { .3, .9, 1.5 }), (10, new[] { .2, .6, 1 }) })
        {
            var x = Neu(w, ("angepasst", 7000));
            for (int i = 0; i < 3; i++) Nah(a[i], x.Stellenabzug(new[] { 7000, 8000, 8800 }[i]), 1e-9, $"Abzug mit Höhe {w}, Zeile {i}");
            Nah(0, x.Stellenabzug(6000), 1e-9, "bis 6.000 m kein Abzug"); Nah(a[0] / 2, x.Stellenabzug(6500), 1e-9, "dazwischen gleichmäßig");
            x.Flasche = true; Nah(a[1] / 2, x.Stellenabzug(8000), 1e-9, "mit Flasche die Hälfte");
        }
        Nah(1.5 + 2, Neu(5, ("angepasst", 5000)).Stellenabzug(8000), 1e-9, "je fehlende 1.000 m bis 7.000 m noch ein Punkt");
    }

    [Pruefung]
    public static void Wer_muede_ist_klettert_schlechter()
    {
        foreach (var (e, p) in new[] { (100, 0), (40, 0), (30, .5), (20, 1), (10, 2), (0, 2.5) }) Nah(p, Neu(5, ("energie", e)).Stellenabzug(2000), 1e-9, $"Energie {e}");
        Nah(.82, Neu(Mensch(5, eigenschaften: "DEEP_RESERVES"), ("energie", 20)).Stellenabzug(2000), 1e-9, "tiefe Reserven"); Nah(1.18, Neu(Mensch(5, eigenschaften: "SHALLOW_RESERVES"), ("energie", 20)).Stellenabzug(2000), 1e-9, "flache Reserven");
        Nah(1, Neu(5, ("kopf", 19)).Stellenabzug(2000), 1e-9, "Verfassung unter 20"); Nah(1.25, Neu(5, ("kopf", 39)).Gehen.Zeit, 1e-9, "Verfassung unter 40 braucht ein Viertel länger"); Nah(1, Neu(5, ("kopf", 40)).Gehen.Zeit, 1e-9, "ab 40 merkt man nichts");
        Ist.Gleich(Kann.GehtNicht, Neu(5, ("energie", 0)).Gehen.Kann, "ohne Energie bleibt man sitzen");
    }

    [Pruefung]
    public static void Pause_und_Nacht_bringen_was_das_Konzept_sagt()
    {
        var k = Neu(5, ("energie", 10));
        double e = k.Energie;
        foreach (double plus in new[] { 8, 4, 4, 2, 2.0 }) { Regeln.Raste(k, 1, Draussen, Luft(3000), R); Nah(plus, k.Energie - e, 1e-9, "Pause Stunde für Stunde"); e = k.Energie; }
        var p = Neu(5, ("energie", 10)); Regeln.Raste(p, 5, Draussen, Luft(3000), R); Nah(e, p.Energie, 1e-9, "fünf Stunden am Stück sind dasselbe");
        foreach (var (art, wert) in new[] { (Platzart.ImSeil, 10), (Platzart.OhneSchutz, 25), (Platzart.Windmauer, 30), (Platzart.Haengematte, 30), (Platzart.Schneehoehle, 40), (Platzart.Zelt, 40), (Platzart.Portaledge, 40), (Platzart.Huette, 60) })
            Nah(wert, Regeln.NachtBringt(k, 8, new Rastplatz(art), Luft(3000), false), 1e-9, $"Nacht, {art}");
        foreach (var (h, ohne, mit) in new[] { (6000, 40, 40), (7300, 12, 22), (7900, 4, 17), (8400, 0, 10) })
        {
            Nah(ohne, Regeln.NachtBringt(k, 8, ImZelt, Luft(h), false), 1e-9, $"Nacht im Zelt auf {h} m"); Nah(mit, Regeln.NachtBringt(k, 8, ImZelt, Luft(h), true), 1e-9, $"mit Flasche auf {h} m");
        }
        Nah(20, Regeln.NachtBringt(k, 4, ImZelt, Luft(3000), false), 1e-9, "Schlaf zählt nach Stunden");
        // Ein Ruhetag im Basislager samt Nacht bringt rund 70 (P119)
        var b = Neu(5, ("energie", 0)); Regeln.Raste(b, 10, new Rastplatz(Platzart.Basislager), Luft(5300), R); Regeln.Schlafe(b, 8, new Rastplatz(Platzart.Basislager), Luft(5300), R); Nah(70, b.Energie, 1e-9, "Ruhetag im Basislager");
        Nah(40 * 1.12, Regeln.NachtBringt(Neu(Mensch(5, eigenschaften: "FAST_RECOVERY")), 8, ImZelt, Luft(3000), false), 1e-9, "schnelle Erholung"); 
        Nah(40 * .92, Regeln.NachtBringt(Neu(Mensch(5, alter: 45)), 8, ImZelt, Luft(3000), false), 1e-9, "mit 45 noch 92 %");
    }

    [Pruefung]
    public static void Auszehrung_und_Festsitzen_in_der_Todeszone()
    {
        // Warten auf 6.400 m: nach vier Wochen 70, 80, 92 und 98
        foreach (var (w, soll) in new[] { (3, 70), (5, 80), (8, 92), (10, 98) })
        {
            var k = Neu(w, ("angepasst", 6400));
            for (int d = 0; d < 28; d++) Regeln.TagNurHoehe(k, 6400, 6400, false);
            Nah(soll, k.Obergrenze, .01, $"vier Wochen auf 6.400 m mit Höhe {w}");
            for (int d = 0; d < 7; d++) Regeln.TagNurHoehe(k, 5300, 5300, false);
            Nah(Math.Min(100, soll + 10), k.Obergrenze, .01, "im Basislager kommen 10 je Woche zurück");
        }
        foreach (var (w, soll) in new[] { (5, new[] { 5.0, 19, 38, 60 }), (8, new[] { 2, 7.6, 15.2, 24 }), (9, new[] { 1.25, 4.75, 9.5, 15 }), (10, new[] { .5, 1.9, 3.8, 6 }) })
            for (int i = 0; i < 4; i++) Nah(soll[i], Regeln.FestsitzenKostet(Neu(w), ImZelt, new[] { 7200, 7700, 8300, 8600 }[i], false), 1e-9, $"ein Tag im Zelt mit Höhe {w}, Zeile {i}");
        Nah(76, Regeln.FestsitzenKostet(Neu(5), new Rastplatz(Platzart.Schneehoehle, false, Schlafsack.Keiner), 8300, false), 1e-9, "Schneehöhle ohne Schlafsack doppelt"); Nah(19, Regeln.FestsitzenKostet(Neu(5), ImZelt, 8300, true), 1e-9, "mit Flasche die Hälfte");
    }

    [Pruefung]
    public static void Anpassen_und_krank_werden_beim_Anmarsch_zum_Everest()
    {
        // 14 Tage ab Lukla mit Pausen, danach eine Woche im Basislager (P64)
        foreach (var (w, an, spaeter) in new[] { (1, 4250, 4880), (3, 4390, 4990), (5, 4520, 5080), (8, 4710, 5180), (10, 4840, 5230) })
        {
            var k = Neu(w);
            foreach (double h in Anmarsch(14)) Regeln.TagNurHoehe(k, h, h, false);
            double a = k.Anpassung;
            for (int d = 0; d < 7; d++) Regeln.TagNurHoehe(k, 5364, 5364, false);
            Console.WriteLine($"       Höhe {w}: angepasst bei Ankunft {a:0} m (Konzept {an}), eine Woche später {k.Anpassung:0} m ({spaeter})");
            // Den genauen Weg der Probe nennt das Konzept nicht, hier steigt es gleichmäßig
            Nah(an, a, 100, "angepasst bei Ankunft"); Nah(spaeter, k.Anpassung, 75, "eine Woche später");
        }
        // So oft wird man krank, in Prozent
        (string Name, double[] Tour, int[] Soll)[] touren =
        {
            ("Everest-Basislager in 14 Tagen", Anmarsch(14), new[] { 83, 40, 9, 0, 0, 0 }),
            ("Dasselbe gehetzt in 7 Tagen", Anmarsch(7), new[] { 97, 80, 49, 1, 0, 0 }),
            ("Direkt auf 5.300 m geflogen", Enumerable.Repeat(5300.0, 14).ToArray(), new[] { 100, 96, 86, 68, 36, 0 }),
            // A38: Das Konzept nennt für alle zusammen rund 25 %, je Können gibt es keine Zahl
            ("Eine Nacht auf dem Monte Rosa, echt rund 25 % von allen", new[] { 3611.0, 4559 }, Array.Empty<int>()),
        };
        foreach (var (name, tour, soll) in touren)
        {
            var r = new Zufall(3); var ist = new List<int>();
            foreach (int w in new[] { 1, 3, 5, 8, 9, 10 })
            {
                int krank = 0;
                for (int i = 0; i < 2000; i++)
                {
                    var k = Neu(Mensch(5, hoehe: w), ("glueck_hoehe", Regeln.ZieheHoehenGlueck(w, r)));
                    double hoechste = 0;
                    foreach (double h in tour) { Regeln.TagNurHoehe(k, h, h, false); hoechste = Math.Max(hoechste, k.Hoehenkrankheit); }
                    if (hoechste >= 24) krank++;
                }
                ist.Add((int)Math.Round(krank / 20.0));
            }
            Console.WriteLine($"       {name}: krank mit Höhe 1, 3, 5, 8, 9, 10 {string.Join(", ", ist)} %{(soll.Length > 0 ? $" (Konzept {string.Join(", ", soll)})" : "")}");
            for (int i = 1; i < ist.Count; i++) Ist.Wahr(ist[i] <= ist[i - 1], "wer die Höhe besser verträgt, wird seltener krank");
            Ist.Gleich(0, ist[5], "mit Höhe 10 nie");
        }
        // Zwei Zeilen der Tabelle mit den Wegen aus der Vorlage, ohne Flasche
        foreach (var (name, vor, gipfel, soll, alles) in new[] { ("Normale Everest-Expedition", KoerperProbe.Echt[1].Vor, KoerperProbe.Echt[1].Gipfel, "90, 63, 33, fast nie, nie, nie", true), ("Vom Basislager in 4 Tagen auf 8.000 m", KoerperProbe.Echt[3].Vor, KoerperProbe.Echt[3].Gipfel[..4], "98, 88, 67, 8, fast nie, nie", false) })
        {
            var r = new Zufall(3); var ist = new List<int>();
            foreach (int w in new[] { 1, 3, 5, 8, 9, 10 })
            {
                int krank = 0;
                for (int i = 0; i < 1000; i++)
                {
                    var k = Neu(Mensch(5, hoehe: w), ("glueck_hoehe", Regeln.ZieheHoehenGlueck(w, r))); double hoechste = 0;
                    foreach (double h in vor) { Regeln.TagNurHoehe(k, h, h, false); if (alles) hoechste = Math.Max(hoechste, k.Hoehenkrankheit); }
                    foreach (double h in gipfel) { Regeln.TagNurHoehe(k, h, h, false); hoechste = Math.Max(hoechste, k.Hoehenkrankheit); }
                    if (hoechste >= 24) krank++;
                }
                ist.Add((int)Math.Round(krank / 10.0));
            }
            Console.WriteLine($"       {name}: krank mit Höhe 1, 3, 5, 8, 9, 10 {string.Join(", ", ist)} % (Konzept {soll})");
        }
    }

    [Pruefung]
    public static void Am_Ausgangspunkt_ist_man_schon_angepasst()
    {
        // P323: wie nach einem normalen Anmarsch, P64 nennt dafür die Zahlen am Everest-Basislager
        foreach (var (w, soll) in new[] { (1, 4250), (3, 4390), (5, 4520), (8, 4710), (10, 4840) })
        {
            var r = new Zufall(4); double summe = 0; int krank = 0; const int n = 400;
            for (int i = 0; i < n; i++)
            {
                var k = Neu(w); Regeln.BeginneTour(k, r, Mai1963, 5364); summe += k.Anpassung;
                Regeln.Tagesende(k, new Tageslage(Mai1963, 5364, Aufenthalt.Basislager), new Zufall(i)); if (k.Wie(Zustandsart.Hoehenkrankheit) != Stufe.Keine) krank++;
            }
            Nah(soll, summe / n, 100, $"angepasst am Everest-Basislager mit Höhe {w}"); Ist.Wahr(krank < n * (w <= 1 ? .5 : w <= 3 ? .12 : .05), $"am ersten Tag wird kaum jemand krank, Höhe {w}, {krank} von {n}");
        }
        double Start(double? m) { var k = Neu(5, ("angepasst", 6000)); Regeln.BeginneTour(k, new Zufall(1), Mai1963, m); return k.Anpassung; }
        Nah(2500, Start(1200), 1e-9, "im Tal 2.500 m wie jeder"); Nah(2500, Start(2500), 1e-9, "auf 2.500 m auch"); Nah(6000, Start(null), 1e-9, "ohne Angabe bleibt es, wie es ist"); double huette = Start(3450); Ist.Wahr(huette is > 3100 and < 3450, $"an einer hohen Hütte fast an ihre Höhe, {huette:0}");
        double vor = 0; for (double m = 2000; m <= 6500; m += 100) { double a = Start(m); Ist.Wahr(a >= vor && a <= Math.Max(2500, m), $"höher los heißt höher angepasst, nie über dem Ausgangspunkt, {m}"); vor = a; }
        // Über den Kern: alle zusammen, Höhe aus dem Feld
        var kern = KletterHilfe.Neu(5); kern.Betrete(Ort.Eiger); kern.BaueWelt(1966, 5); Teams.Mitkletterer(kern.Anlage, kern.Kartei, kern.Wuerfel, 4); var g = kern.Gelaende!;
        int oben = Enumerable.Range(0, g.N).First(f => g.Z[f] is > 3400 and < 3500); var leute = kern.Kartei.Alle.Select(k => k.Nummer).ToArray(); kern.BeginneTour(leute, oben, new DateOnly(1966, 8, 1));
        foreach (int nr in leute) Ist.Wahr(kern.Koerper(nr).Anpassung is > 3000 and < 3500 && kern.Koerper(nr).HoehenGlueck != 1 | kern.Kartei[nr][Faehigkeit.Hoehe] == 10, "über den Kern angepasst und mit Glück der Tour");
    }

    private static double[] Anmarsch(int tage) => Enumerable.Range(0, tage).Select(i => 2800 + (5364 - 2800) * Math.Min(1, (i + 1.0) / (tage - 1))).ToArray();

    [Pruefung]
    public static void Mit_einem_Oedem_muss_man_hinunter()
    {
        var r = new Zufall(5);
        var lage = new Tageslage(Mai1963, 6400);
        Nah(.15, Regeln.OedemChance(Neu(5, ("krank", 72), ("angepasst", 6400)), lage), 1e-9, "ab 72 sind es 15 % am Tag"); Nah(.3, Regeln.OedemChance(Neu(5, ("krank", 100), ("angepasst", 6400)), lage), 1e-9, "bei 100 sind es 30 %"); Nah(0, Regeln.OedemChance(Neu(5, ("krank", 71), ("angepasst", 6400)), lage), 1e-9, "darunter keins");
        // Der kleine Rest: zwei Dinge gleichzeitig, auch mit Höhe 10
        Nah(.002, Regeln.OedemChance(Neu(10, ("energie", 19), ("angepasst", 6400)), lage with { Wasser = false }), 1e-9, "zwei Dinge laufen schief"); Nah(0, Regeln.OedemChance(Neu(10, ("energie", 19), ("angepasst", 6400)), lage), 1e-9, "eins allein macht nichts");
        int tot = 0, gerettet = 0, geblieben = 0;
        for (int i = 0; i < 4000; i++)
        {
            var k = MitOedem(i % 2 == 0 ? "Lungenoedem" : "Hirnoedem");
            Ist.Wahr(k.WillSofortHinunter, "jeder mit Ödem will hinunter"); Ist.Gleich(i % 2 == 0 ? Kann.Selbst : Kann.NurGestuetzt, k.Gehen.Kann, "mit Hirnödem ist man benommen");
            Regeln.Tagesende(k, lage, r);
            geblieben++; if (k.Tot) { tot++; Ist.Gleich(Todesursache.Oedem, k.Ursache, "Ursache"); }
            else Ist.Gleich(Stufe.SehrSchwer, k.Leiden[0].Stufe, "am zweiten Tag sehr schwer");
            var unten = MitOedem("Hirnoedem"); Regeln.Tagesende(unten, lage with { Schlafhoehe = 5400 }, r); if (!unten.Tot && !Koerperregeln.HatOedem(unten)) gerettet++;
            var flasche = MitOedem("Hirnoedem"); for (int f = 0; f < 4; f++) flasche.Sauerstoff.Lade(); flasche.Flasche = true;
            Regeln.SitzeFest(flasche, ImZelt, Luft(6400), r); Regeln.Raste(flasche, 24, ImZelt, Luft(6400), r); Regeln.Tagesende(flasche, lage, r); Ist.Wahr(!flasche.Tot && flasche.Leiden[0].Stufe == Stufe.Schwer, "eine Flasche hält es auf");
        }
        Nah(.5, tot / (double)geblieben, .03, "wer oben bleibt, stirbt jeden Tag mit 50 %"); Ist.Gleich(4000, gerettet, "1.000 m tiefer ist man gerettet");
        // Mit Flasche zählt die Lücke über 6.000 m nur halb
        var x = Neu(5); Nah(45 * (1000 + 1000 - 1450) / 1000.0, Regeln.KrankAenderung(x, 8000, 5000, true), 1e-9, "Lücke mit Flasche"); Nah(45 * (3000 - 1450) / 1000.0, Regeln.KrankAenderung(x, 8000, 5000, false), 1e-9, "Lücke ohne Flasche");
    }

    [Pruefung]
    public static void So_hoch_kommt_der_Koerper_im_Alter_noch()
    {
        // Tabelle aus dem Konzept (§ 10.6): Kraft, Ausdauer, steile Wände (Fels ab 5), Frontzacken (Eis ab 5). Dazwischen gleichmäßig, über 80 wie mit 80
        (double, double, double, double) Werte(int alter, int dauer = 0, int koennen = 10)
        {
            var o = new System.Text.Json.Nodes.JsonObject(); if (dauer > 0) o["dauer"] = new System.Text.Json.Nodes.JsonArray(Enumerable.Range(0, dauer).Select(_ => (System.Text.Json.Nodes.JsonNode)new System.Text.Json.Nodes.JsonArray("Gehirnerschuetterung", 1)).ToArray());
            var k = Koerper.Laden(o, Mensch(koennen, alter: alter), Regeln); Regeln.BeginneTour(k, new Zufall(1), Mai1963); return (k.Koennen(Faehigkeit.Kraft), k.Koennen(Faehigkeit.Ausdauer), k.Koennen(Faehigkeit.Fels, 9), k.Koennen(Faehigkeit.Eis, 9));
        }
        foreach (var (alter, kraft, ausdauer, wand, tritt) in new (int, double, double, double, double)[] { (20, 10, 10, 10, 10), (35, 10, 10, 10, 10), (40, 9.95, 10, 10, 10), (45, 9.9, 10, 10, 10), (50, 9.7, 9.9, 9.9, 9.95), (55, 9.5, 9.8, 9.8, 9.9), (60, 9.2, 9.7, 9.35, 9.75), (65, 8.9, 9.6, 8.9, 9.6), (70, 8.5, 9.2, 8.2, 9), (75, 8, 8.8, 7.6, 8.4), (80, 7.6, 8.4, 6.9, 7.9), (90, 7.6, 8.4, 6.9, 7.9) })
        {
            var (a, b, c, d) = Werte(alter); Nah(kraft, a, 1e-9, $"Kraft höchstens mit {alter}"); Nah(ausdauer, b, 1e-9, $"Ausdauer höchstens mit {alter}"); Nah(wand, c, 1e-9, $"lange steile Wände höchstens mit {alter}"); Nah(tritt, d, 1e-9, $"Frontzacken höchstens mit {alter}");
        }
        // Jeder Dauerschaden macht 0,3 Jahre älter, höchstens 3 Jahre. Mit 62 und zehn davon ist der Körper 65
        Nah(8.9, Werte(62, 10).Item1, 1e-9, "zehn Dauerschäden machen drei Jahre"); Nah(8.9, Werte(62, 25).Item1, 1e-9, "mehr werden es nicht"); Nah(8.9 + .18, Werte(62).Item1, 1e-9, "ohne Dauerschäden"); Nah(8.9, Werte(62, 10).Item3, 1e-9, "auch in steilen Wänden");
        var alt = Neu(Mensch(10, alter: 70)); Regeln.BeginneTour(alt, new Zufall(1), Mai1963); Nah(10, alt.Koennen(Faehigkeit.Fels, 4), 1e-9, "in leichtem Fels zählt es nicht"); Nah(10, alt.Koennen(Faehigkeit.Orientierung), 1e-9, "Orientierung altert nicht"); Nah(6 * .82, Werte(70, 0, 6).Item3, 1e-9, "auch wer 6 hat, verliert seinen Anteil"); Nah(6 * .76, Werte(80, 0, 6).Item1, 1e-9, "Kraft 6 ist mit 80 noch 4,6");
    }

    [Pruefung]
    public static void Leichter_und_tiefer_Schlaf()
    {
        foreach (var (e, nacht, gefahr) in new[] { ("LIGHT_SLEEPER", 1.15, 1.2), ("HEAVY_SLEEPER", .85, .78), ("", 1.0, 1.0) })
        {
            var k = Neu(e == "" ? Mensch(5) : Mensch(5, eigenschaften: e), ("energie", 10)); Nah(gefahr, k.MerktNachtsGefahrMal, 1e-9, $"{e}: merkt nachts Gefahren so viel öfter"); Nah(40 - 15 * nacht, Regeln.NachtBringt(k, 8, Draussen, Luft(3000), false), 1e-9, $"{e}: so stören schlechte Nächte");
        }
    }

    [Pruefung]
    public static void Nur_die_Zeit_mit_Sauerstoff_zaehlt_mit()
    {
        // Eine volle Flasche hat 16 Teile, im Sitzen und Schlafen reicht ein Teil eine Stunde, beim Gehen drei
        (double Energie, double Frost, double Kalt) Lauf(double? teile, Action<Koerper> was) { var k = Neu(5, ("energie", 40), ("angepasst", 7000)); if (teile is { } t) { k.Sauerstoff.Lade(t); k.Flasche = true; } was(k); return (k.Energie, k.FrostFuesse, k.Unterkuehlung); }
        var kalt = Luft(8000, -50); var wuerfel = new Zufall(1);
        foreach (var (name, was, stunden, je) in new (string, Action<Koerper>, double, double)[]
        {
            ("Rast im Zelt", k => Regeln.Raste(k, 8, ImZelt, kalt, wuerfel), 8, 1), ("Rast draußen", k => Regeln.Raste(k, 4, Draussen, kalt, wuerfel), 4, 1), ("Nacht im Zelt", k => Regeln.Schlafe(k, 8, ImZelt, kalt, wuerfel), 8, 1),
            ("Tag im Sturm", k => Regeln.SitzeFest(k, ImZelt, kalt, wuerfel), 24, 1), ("Gehen", k => Regeln.Bewege(k, Gang(3, 8000), kalt, wuerfel), 3, 3),
        })
        {
            double voll = stunden * je; var ohne = Lauf(null, was); var mit = voll <= 16 ? Lauf(voll, was) : (Energie: double.NaN, Frost: double.NaN, Kalt: 0.0); var fast = Lauf(.05, was); var halb = Lauf(Math.Min(16, voll) / 2, was);
            Nah(ohne.Energie, fast.Energie, .3, $"{name}: drei Minuten Sauerstoff helfen fast nichts"); Nah(ohne.Frost, fast.Frost, .5, $"{name}: auch nicht gegen die Kälte");
            if (double.IsNaN(mit.Energie)) { Ist.Wahr(halb.Energie > ohne.Energie && halb.Frost < ohne.Frost, $"{name}: acht Stunden helfen"); continue; }
            Ist.Wahr(mit.Energie > ohne.Energie && mit.Frost < ohne.Frost, $"{name}: eine volle hilft"); Nah((ohne.Frost + mit.Frost) / 2, halb.Frost, 1e-6, $"{name}: halbe Zeit, halber Schutz"); Ist.Wahr(halb.Energie > ohne.Energie && halb.Energie < mit.Energie, $"{name}: halbe Zeit liegt dazwischen");
        }
        // Auch Höhenkrankheit und Auszehrung am Tag danach: jede Stunde Schlaf mit Sauerstoff zählt, ein Rest für drei Minuten nicht
        (double Krank, double Grenze) Morgen(double teile, bool sturm) { var k = Neu(5, ("angepasst", 4500)); if (teile > 0) { k.Sauerstoff.Lade(teile); k.Flasche = true; } if (sturm) Regeln.SitzeFest(k, ImZelt, Luft(8000), wuerfel); else Regeln.Schlafe(k, 8, ImZelt, Luft(8000), wuerfel); Regeln.Tagesende(k, new Tageslage(Mai1963, 8000), new Zufall(5)); return (k.Hoehenkrankheit, k.Obergrenze); }
        var nie = Morgen(0, false); var ganz = Morgen(8, false); Ist.Wahr(ganz.Krank < nie.Krank && ganz.Grenze > nie.Grenze, "mit Flasche geschlafen hilft");
        for (int h = 0; h <= 8; h++) { var x = Morgen(h, false); Nah(nie.Krank + (ganz.Krank - nie.Krank) * h / 8, x.Krank, 1e-6, $"Höhenkrankheit nach {h} Stunden mit Flasche"); Nah(nie.Grenze + (ganz.Grenze - nie.Grenze) * h / 8, x.Grenze, 1e-6, $"Auszehrung nach {h} Stunden mit Flasche"); }
        Nah(nie.Krank + (ganz.Krank - nie.Krank) * 12 / 24, Morgen(12, true).Krank, 1e-6, "ein Tag im Sturm, zwölf von 24 Stunden");
        // Zwei Hälften nacheinander sind dasselbe wie am Stück
        var a = Neu(5, ("energie", 40)); a.Sauerstoff.Lade(3); a.Flasche = true; Regeln.Raste(a, 8, ImZelt, kalt, wuerfel); var b = Neu(5, ("energie", 40)); b.Sauerstoff.Lade(3); b.Flasche = true; Regeln.Raste(b, 3, ImZelt, kalt, wuerfel); Regeln.Raste(b, 5, ImZelt, kalt, wuerfel);
        Nah(b.Energie, a.Energie, 1e-9, "am Stück und geteilt gleich"); Nah(b.FrostFuesse, a.FrostFuesse, 1e-9, "auch beim Frieren");
    }

    private static Koerper MitOedem(string art)
    {
        var o = new System.Text.Json.Nodes.JsonObject { ["oedem_m"] = 6400.0, ["angepasst"] = 6400.0, ["leiden"] = new System.Text.Json.Nodes.JsonArray((System.Text.Json.Nodes.JsonNode)new System.Text.Json.Nodes.JsonArray(art, 3, 1.0, 90.0, 0.0, 0, 0.0, 0)) };
        return Koerper.Laden(o, Mensch(5), Regeln);
    }

    [Pruefung]
    public static void Hunger_und_Durst()
    {
        foreach (var (h, a, kr, n) in new (double, double, double, double)[] { (1.4, 0, 0, 0), (1.5, .5, 0, 0), (3, .5, .5, .5), (5, 1, 1, .5), (10, 2, 2, .5) })
        {
            var k = Neu(5, ("hunger", h));
            Nah(a, k.Abzug(Faehigkeit.Ausdauer), 1e-9, $"{h} Rationen fehlen, Ausdauer"); Nah(kr, k.Abzug(Faehigkeit.Kraft), 1e-9, "Kraft"); Nah(n, k.Abzug(Faehigkeit.Nerven), 1e-9, "Nerven");
        }
        var x = Neu(5); int tage = 0;
        while (!x.Tot) { Regeln.Tagesende(x, new Tageslage(Mai1963, 2600, Aufenthalt.Berg, Rationen: 0), R); tage++; }
        Ist.Gleich(20, tage, "nach 20 fehlenden Rationen verhungert"); Ist.Gleich(Todesursache.Hunger, x.Ursache, "Ursache");
        foreach (var (grad, soll) in new[] { (0, 5), (36, 3) })
        {
            var d = Neu(5); tage = 0; var stufen = new List<Stufe>();
            while (!d.Tot) { Regeln.Tagesende(d, new Tageslage(Mai1963, 2600, Wasser: false, GradMax: grad), R); tage++; stufen.Add(d.Wie(Zustandsart.Durst)); }
            Ist.Gleich(soll, tage, $"ohne Wasser bei {grad} Grad"); Ist.Gleich(grad > 35 ? Stufe.Mittel : Stufe.Leicht, stufen[0], "nach einem Tag"); Ist.Gleich(Todesursache.Durst, d.Ursache, "Ursache");
        }
        Nah(.3, Regeln.FindetEssen(Neu(5), 3000, false), 1e-9, "mit Überleben 5 drei Zehntel am Tag"); Nah(.6, Regeln.FindetEssen(Neu(8), 3000, false), 1e-9, "mit 8 sechs Zehntel"); Nah(0, Regeln.FindetEssen(Neu(8), 3000, true), 1e-9, "im Winter nichts");
    }

    [Pruefung]
    public static void Die_Flasche_reicht_gut_fuenf_Stunden_und_geht_dann_aus()
    {
        var k = Neu(5, ("angepasst", 7000)); k.Sauerstoff.Lade(); k.Flasche = true;
        Nah(16 / 3.0, k.Sauerstoff.Reicht(false), 1e-9, "gehend"); Nah(16, k.Sauerstoff.Reicht(true), 1e-9, "im Schlaf");
        double mit = Regeln.Kosten(k, Gang(1, 8000), true), ohne = Regeln.Kosten(k, Gang(1, 8000), false);
        var m = new List<Koerpermeldung>();
        Regeln.Bewege(k, Gang(4, 8000), Luft(8000), R, m); Nah(100 - 4 * mit, k.Energie, 1e-9, "vier Stunden mit Flasche"); Nah(4, k.Sauerstoff.Summe, 1e-9, "zwölf Teile weg"); Ist.Gleich(Fuellstand.Viertel, Sauerstoff.Anzeige(k.Sauerstoff.Summe), "Anzeige");
        double e = k.Energie; Regeln.Bewege(k, Gang(2, 8000), Luft(8000), R, m); Nah(e - 4 / 3.0 * mit - 2 / 3.0 * ohne, k.Energie, 1e-9, "die Flasche ist unterwegs leer"); Ist.Wahr(!k.Flasche && m.Any(x => x.Was == Koerperereignis.FlascheLeer), "und das wird gemeldet");
        Ist.Folge(new[] { Fuellstand.Leer, Fuellstand.Viertel, Fuellstand.Halb, Fuellstand.DreiViertel, Fuellstand.Voll }, new[] { 0, 3, 7, 11, 16.0 }.Select(Sauerstoff.Anzeige).ToList(), "nur fünf Anzeigen");
    }

    [Pruefung]
    public static void Krankheiten_kommen_so_oft_wie_im_Konzept()
    {
        // Zehn Leute mit Höhe 5, drei Monate Himalaya: drei bis vier haben Durchfall, fast jeder Zweite hustet. Mit Höhe 8 gut jeder Fünfte
        var r = new Zufall(9);
        foreach (int w in new[] { 5, 8 })
        {
            const int n = 3000; int durchfall = 0, husten = 0;
            for (int i = 0; i < n; i++)
            {
                var k = Neu(w); var m = new List<Koerpermeldung>();
                for (int d = 0; d < 90; d++)
                {
                    // Drei Wochen Anmarsch, gut acht Wochen Basislager, der Rest Rückweg
                    Regeln.Tagesende(k, new Tageslage(Mai1963.AddDays(d), d < 21 ? 2800 + d * 120 : d >= 80 ? 3500 : 5364, d < 21 ? Aufenthalt.Anmarsch : d < 80 ? Aufenthalt.Basislager : Aufenthalt.Berg), r, m);
                }
                if (m.Any(x => x is { Was: Koerperereignis.Krank, Zustand: Zustandsart.Durchfall })) durchfall++;
                if (m.Any(x => x is { Was: Koerperereignis.Krank, Zustand: Zustandsart.Hoehenhusten })) husten++;
            }
            Console.WriteLine($"       Höhe {w}, 90 Tage Himalaya: Durchfall {100.0 * durchfall / n:0} %, Höhenhusten {100.0 * husten / n:0} %");
            Nah(35, 100.0 * durchfall / n, 5, "Durchfall"); Nah(w == 5 ? 46 : 21, 100.0 * husten / n, 7, "Höhenhusten");
        }
        // Lungenentzündung nach völliger Erschöpfung, oben tödlich ab der zweiten Woche
        int krank = 0, tot = 0;
        for (int i = 0; i < 20000; i++) { var k = Neu(5, ("erschoepft", 1), ("angepasst", 5000)); Regeln.Tagesende(k, new Tageslage(Mai1963, 5300), r); if (k.Wie(Zustandsart.Lungenentzuendung) != Stufe.Keine) krank++; }
        Nah(5, krank / 200.0, .6, "5 % nach völliger Erschöpfung");
        for (int i = 0; i < 8000; i++)
        {
            var k = Koerper.Laden(new() { ["angepasst"] = 5300.0, ["leiden"] = new System.Text.Json.Nodes.JsonArray((System.Text.Json.Nodes.JsonNode)new System.Text.Json.Nodes.JsonArray("Lungenentzuendung", 3, 1.0, 20.0, 0.0, 0, 0.0, 0)) }, Mensch(5), Regeln);
            Nah(3, k.Abzug(Faehigkeit.Ausdauer), 1e-9, "kostet 3 Ausdauer");
            for (int d = 0; d < 7; d++) Regeln.Tagesende(k, new Tageslage(Mai1963, 5300), r);
            Ist.Wahr(!k.Tot, "eine Woche geht es gut"); Regeln.Tagesende(k, new Tageslage(Mai1963, 5300), r); if (k.Tot) { tot++; Ist.Gleich(Todesursache.Lungenentzuendung, k.Ursache, "Ursache"); }
        }
        Nah(10, tot / 80.0, 1, "danach jeden Tag 10 %");
        // Nach einem Schlaganfall (P210): am Everest 45 Tage im Basislager 36 %
        var s = Neu(5); s.HatteSchlaganfall = true;
        foreach (var (h, p) in new[] { (4300, .005), (5300, .01), (6300, .02), (7300, .04), (8300, .08) }) Nah(p, Regeln.SchlaganfallJeTag(s, Mai1963, h), 1e-9, $"Schlaganfall auf {h} m");
        Nah(36, 100 * (1 - Math.Pow(1 - Regeln.SchlaganfallJeTag(s, Mai1963, 5300), 45)), 1, "45 Tage Basislager");
    }

    [Pruefung]
    public static void Tabletten()
    {
        var k = Neu(5, ("energie", 20));
        foreach (var (n, plus, gift) in new[] { (1, 20, Stufe.Keine), (2, 28, Stufe.Leicht), (3, 30, Stufe.Schwer) }) { Regeln.NimmAufputschmittel(k); Nah(20 + plus, Regeln.GefuehlteEnergie(k), 1e-9, $"{n} Aufputschmittel"); Nah(20, k.Energie, 1e-9, "die echte Energie bleibt"); Ist.Gleich(gift, k.Wie(Zustandsart.Vergiftung), "Vergiftung"); }
        Regeln.NimmAufputschmittel(k); Ist.Gleich(Stufe.SehrSchwer, k.Wie(Zustandsart.Vergiftung), "beim vierten sehr schwer"); Nah(0, k.Energie, 1e-9, "er bricht zusammen");
        var b = Neu(5); Regeln.NimmAufputschmittel(b); Regeln.NimmAufputschmittel(b); Regeln.NimmSchmerztablette(b); Regeln.NimmSchmerztablette(b); Ist.Gleich(Stufe.Mittel, b.Wie(Zustandsart.Vergiftung), "von beiden vergiftet, eine Stufe schlimmer");
        Regeln.Schlafe(b, 8, ImZelt, Luft(3000), R); Ist.Gleich(0, b.Aufputschmittel + b.Schmerztabletten, "nach dem Schlaf ist es vorbei");
    }
}
