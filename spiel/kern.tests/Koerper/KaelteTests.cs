using MountainMaster.Kern;
using MountainMaster.Kern.Bewegung;
using static MountainMaster.Tests.KoerperHilfe;

namespace MountainMaster.Tests;

/// <summary>S3.3: Erfrierung, Unterkühlung, Hitze und grelle Sonne an festen Lagen (P63, P65).</summary>
public static class KaelteTests
{
    private const double Sturm = -50, Windstill = -35;

    [Pruefung]
    public static void Die_Tabellen_der_Kaelte()
    {
        double[] grad = { -5, -15, -25, -40, -50 };
        double[][] frost = { new[] { 0, 0, .5, 1.5, 5 }, new double[] { 0, 0, 3, 6, 9 }, new double[] { 0, 3, 6, 9, 15 }, new[] { 0, 0, 0, 0, .5 }, new double[5] };
        double[][] kalt = { new[] { -1, -.7, 0, .6, 2.8 }, new[] { -1, .1, .6, 1.2, 3.4 }, new[] { -1, .3, 1.9, 3.5, 10.2 }, new[] { -1, -.2, .1, .2, .8 }, Enumerable.Repeat(-1.4, 5).ToArray() };
        var k = Neu(5);
        for (int o = 0; o < 5; o++) for (int z = 0; z < 5; z++)
        {
            Nah(frost[o][z], Regeln.FrostJeStunde(k, (Kaelteort)o, Luft(5000, grad[z]), false), 1e-9, $"Frost {(Kaelteort)o} bei {grad[z]}"); Nah(frost[o][z] / 2, Regeln.FrostJeStunde(k, (Kaelteort)o, Luft(5000, grad[z]), false, true), 1e-9, "Hände die Hälfte");
            Nah(kalt[o][z], Regeln.AuskuehlenJeStunde(k, (Kaelteort)o, Luft(5000, grad[z])), 1e-9, $"Auskühlen {(Kaelteort)o} bei {grad[z]}");
        }
        var l = Luft(8000, -40);
        Nah(9 * 1.5, Regeln.FrostJeStunde(k, Kaelteort.ImFreien, l, false), 1e-9, "über 7.500 m ohne Flasche"); Nah(9, Regeln.FrostJeStunde(k, Kaelteort.ImFreien, l, true), 1e-9, "mit Flasche nicht");
        Nah(9 * 1.5, Regeln.FrostJeStunde(Neu(5, ("energie", 29)), Kaelteort.ImFreien, Luft(5000, -40), false), 1e-9, "völlig erschöpft"); Nah(18, Regeln.FrostJeStunde(k, Kaelteort.ImFreien, Luft(5000, -40, nass: true), false), 1e-9, "nass");
        Nah(9 * .7, Regeln.FrostJeStunde(k, Kaelteort.ImFreien, Luft(5000, -40, new DateOnly(1980, 1, 1)), false), 1e-9, "Kunststoffschuhe ab 1980"); k.HandschuhWeg = true; Nah(9 * 2, Regeln.FrostJeStunde(k, Kaelteort.ImFreien, Luft(5000, -40), false, true), 1e-9, "Handschuh weg, viermal");
        Nah(9 * .88, Regeln.FrostJeStunde(Neu(Mensch(5, eigenschaften: "COLD_RESISTANT")), Kaelteort.ImFreien, Luft(5000, -40), false), 1e-9, "kälteresistent"); Nah(3.5 * 1.12, Regeln.AuskuehlenJeStunde(Neu(Mensch(5, eigenschaften: "COLD_SENSITIVE")), Kaelteort.ImFreien, Luft(5000, -40)), 1e-9, "kälteempfindlich");
        Nah(3.5 * 1.2 * 2, Regeln.AuskuehlenJeStunde(Neu(5, ("energie", 20)), Kaelteort.ImFreien, Luft(5000, -40, nass: true)), 1e-9, "erschöpft und durchnässt");
    }

    /// <summary>So viele Leute mit eigenem Glück in derselben Lage. Gibt die Anteile leicht, tief und schwer erfroren an den Füßen und die Toten.</summary>
    private static (double Taub, double Leicht, double Tief, double Schwer, double Tot, double Kalt) Viele(int anzahl, Action<Koerper, Zufall> tun, int koennen = 9)
    {
        var r = new Zufall(4); var n = new int[5]; double kalt = 0; var wer = Mensch(koennen);
        for (int i = 0; i < anzahl; i++)
        {
            var k = Neu(wer, ("angepasst", 7000)); Regeln.BeginneTour(k, r);
            tun(k, r);
            var s = k.Wie(Zustandsart.ErfroreneZehen);
            n[(int)s]++; if (k.Tot && k.Ursache == Todesursache.Kaelte) n[4]++; kalt += k.Unterkuehlung;
        }
        double P(int i) => 100.0 * n[i] / anzahl;
        return (P(0), P(1), P(2), P(3), P(4), kalt / anzahl);
    }

    private static void Zeige(string name, (double Taub, double Leicht, double Tief, double Schwer, double Tot, double Kalt) x, string konzept) =>
        Console.WriteLine($"       {name}: heil oder taub {x.Taub:0} %, leicht {x.Leicht:0} %, tief {x.Tief:0} %, schwer {x.Schwer:0} %, tot {x.Tot:0} %, Unterkühlung {x.Kalt:0} (Konzept: {konzept})");

    [Pruefung]
    public static void Sturm_auf_8300_m()
    {
        var u = Luft(8300, Sturm);
        // Ohne Schutz: nach 12 Stunden tot
        var k = Neu(9, ("angepasst", 7000)); double h = 0;
        while (!k.Tot) { Regeln.Raste(k, .25, Draussen, u, new Zufall(1)); h += .25; }
        Nah(12, h, 1.5, "im Sturm ohne Schutz tot nach Stunden"); Ist.Gleich(Todesursache.Kaelte, k.Ursache, "Ursache");
        var ruhig = Neu(9, ("angepasst", 7000)); Regeln.Raste(ruhig, 12, Draussen, Luft(8300, Windstill), new Zufall(1)); Ist.Gleich(Stufe.Leicht, ruhig.Wie(Zustandsart.Unterkuehlung), "in ruhiger Nacht nur leicht unterkühlt");
        var sack = Neu(9, ("angepasst", 7000)); Regeln.Raste(sack, 12, new Rastplatz(Platzart.OhneSchutz, true), u, new Zufall(1)); Ist.Gleich(Stufe.Leicht, sack.Wie(Zustandsart.Unterkuehlung), "12 Stunden Sturm im Biwaksack");

        void Tage(int tage, Rastplatz platz, Koerper x, Zufall r) { for (int d = 0; d < tage && !x.Tot; d++) { Regeln.SitzeFest(x, platz, u, r); Regeln.Tagesende(x, new Tageslage(Mai1963, 8300), r); } }
        var zwei = Viele(4000, (x, r) => Tage(2, ImZelt, x, r)); Zeige("2 Tage auf 8.300 m im Zelt, die Luft selbst minus 50", zwei, "31 % leicht erfroren, der Rest taub, leicht unterkühlt");
        Nah(31, zwei.Leicht, 3, "leicht erfroren"); Nah(0, zwei.Tief + zwei.Schwer + zwei.Tot, .01, "schlimmer wird es nicht"); Ist.Wahr(zwei.Kalt is >= 34 and < 60, "leichte Unterkühlung");
        var fuenf = Viele(1000, (x, r) => Tage(5, ImZelt, x, r)); Zeige("5 Tage", fuenf, "lebensgefährlich"); Ist.Wahr(fuenf.Kalt >= 82 || fuenf.Tot > 0, "fünf Tage sind lebensgefährlich");
    }

    /// <summary>Entschieden am 24.12.2026: Ins Zelt weht kein Wind, und mit Schlafsack, Essen und Gas wird einem dort bis minus 40 Grad warm.</summary>
    [Pruefung]
    public static void Im_Zelt_zaehlt_kein_Wind_und_mit_Schlafsack_wird_einem_warm()
    {
        // 25 Grad unter null, mit Sturm gefühlt minus 50
        var u = Luft(5000, -50, grad: -25); var k = Neu(5); var ohneSack = ImZelt with { Schlafsack = Schlafsack.Keiner };
        Nah(.1, Regeln.AuskuehlenJeStunde(k, Kaelteort.Zelt, u), 1e-9, "Tabelle bei minus 25 statt minus 50"); Nah(0, Regeln.FrostJeStunde(k, Kaelteort.Zelt, u, false), 1e-9, "die Füße erfrieren im Zelt nicht am Wind");
        Nah(3.4, Regeln.AuskuehlenJeStunde(k, Kaelteort.Biwaksack, u), 1e-9, "im Biwaksack wie bisher"); Nah(10.2, Regeln.AuskuehlenJeStunde(k, Kaelteort.ImFreien, u), 1e-9, "im Freien wie bisher"); Nah(15, Regeln.FrostJeStunde(k, Kaelteort.ImFreien, u, false), 1e-9, "Frost im Freien wie bisher");
        double Nach(Rastplatz p, double grad, bool essen = true, double kalt = 50) { var x = Neu(5, ("kalt", kalt)); x.OhneEssen = !essen; Regeln.Schlafe(x, 8, p, Luft(5000, -60, grad: grad), new Zufall(1)); return x.Unterkuehlung - kalt; }
        foreach (var platz in new[] { ImZelt, new Rastplatz(Platzart.Schneehoehle), new Rastplatz(Platzart.PortaledgeSturm) })
        {
            Nah(-8, Nach(platz, -25), 1e-9, $"{platz.Art}: mit Schlafsack wird einem warm"); Nah(-8, Nach(platz, -40), 1e-9, "bis minus 40 Grad"); Nah(1.6, Nach(platz, -42), 1e-9, "darunter kühlt man langsam aus"); Nah(6.4, Nach(platz, -50), 1e-9, "und noch kälter schneller");
            Nah(.8, Nach(platz, -25, essen: false), 1e-9, "ohne Essen und Gas gilt die Tabelle, aber ohne Wind"); Nah(.8, Nach(platz with { Schlafsack = Schlafsack.Keiner }, -25), 1e-9, "ohne Schlafsack auch");
        }
        // Hütte und Basislager waren schon immer warm, egal wie es draußen stürmt
        foreach (var art in new[] { Platzart.Huette, Platzart.Basislager }) Nah(-8 * 1.4, Nach(new Rastplatz(art), -50), 1e-9, $"{art}");
        // Ein kaputtes Zelt schützt wie ein Biwaksack
        var reste = Neu(5); Regeln.LiegtInDenResten(reste, 4, ImZelt, u); Nah(4 * 3.4, reste.Unterkuehlung, 1e-9, "im kaputten Zelt zählt der Wind");
        // Sechs Wochen am Südpol: gefühlt minus 40, in der Luft minus 30. Früher starb man nach ein paar Tagen im Zelt
        var pol = Neu(5); for (int d = 0; d < 42; d++) { for (int i = 0; i < 8; i++) Regeln.Bewege(pol, Gang(1, 2800), Luft(2800, -40, grad: -30), new Zufall(d)); Regeln.Raste(pol, 8, ImZelt, Luft(2800, -40, grad: -30), new Zufall(d)); Regeln.Schlafe(pol, 8, ImZelt, Luft(2800, -40, grad: -30), new Zufall(d)); Regeln.Tagesende(pol, new Tageslage(Mai1963, 2800), new Zufall(d)); }
        Ist.Wahr(!pol.Tot && pol.Wie(Zustandsart.Unterkuehlung) == Stufe.Keine, $"sechs Wochen unterwegs und nicht unterkühlt ({pol.Unterkuehlung:0})");
    }

    /// <summary>Wer seit mindestens einem Tag nichts getrunken hat, sammelt überall 1,5 mal so viele Frostpunkte (P348).</summary>
    [Pruefung]
    public static void Durst_macht_Erfrierungen_schlimmer()
    {
        var u = Luft(5000, -50, grad: -25); var satt = Neu(5); var k = Neu(5); double Frost(Koerper x, Kaelteort ort, bool haende = false) => Regeln.FrostJeStunde(x, ort, u, false, haende);
        Regeln.Tagesende(k, new Tageslage(Mai1963, 5000, Wasser: false), new Zufall(1)); Nah(1, k.Durst, 1e-9, "ein Tag ohne Wasser");
        foreach (var ort in new[] { Kaelteort.Unterwegs, Kaelteort.ImFreien, Kaelteort.Biwaksack }) foreach (bool haende in new[] { false, true }) Nah(1.5 * Frost(satt, ort, haende), Frost(k, ort, haende), 1e-9, $"{ort}: 1,5 mal so viel");
        Nah(0, Frost(k, Kaelteort.Zelt), 1e-9, "im Zelt erfriert man dabei nicht"); Regeln.Tagesende(k, new Tageslage(Mai1963, 5000), new Zufall(1)); Ist.Wahr(k.Durst < 1, "getrunken"); Nah(Frost(satt, Kaelteort.ImFreien), Frost(k, Kaelteort.ImFreien), 1e-9, "wer wieder trinkt, für den gilt wieder die Tabelle");
    }

    /// <summary>Die beiden Eichfälle aus P63 mit der Luft, die dabei wirklich herrscht (Wetter im Spiel an Sturmtagen). Seit dem 24.12.2026 zählt im Zelt der Wind nicht mehr, deshalb passen sie nicht mehr ganz. Die Zahlen stehen im Bericht FIX-W.</summary>
    [Pruefung]
    public static void Eichfaelle_im_Sturm_mit_echter_Luft()
    {
        var u = Luft(8300, -47, grad: -26); void Sturm(int tage, Koerper x, Zufall r, double hoehe, Umgebung luft, bool essen) { for (int d = 0; d < tage && !x.Tot; d++) { Regeln.SitzeFest(x, ImZelt, luft, r); Regeln.Tagesende(x, new Tageslage(Mai1963, hoehe, Rationen: essen ? 1 : 0, Wasser: essen), r); } }
        var zwei = Viele(2000, (x, r) => Sturm(2, x, r, 8300, u, true)); Zeige("2 Tage Sturm auf 8.300 m im Zelt mit Gas", zwei, "31 % leicht erfroren, leicht unterkühlt");
        var ohne = Viele(2000, (x, r) => Sturm(2, x, r, 8300, u, false)); Zeige("dasselbe ohne Gas", ohne, "31 % leicht erfroren, leicht unterkühlt");
        // K2 1986: Gipfeltag, fünf Tage Sturm auf 7.900 m, das Gas ist nach zwei Tagen aus, dann im Sturm hinunter
        var kalt = Luft(7900, -45, grad: -24); foreach (bool hinunter in new[] { false, true })
        {
            var k2 = Viele(2000, (x, r) => { for (int i = 0; i < 16; i++) Regeln.Bewege(x, Gang(1, 8300), Luft(8300, -35, grad: -24), r); Sturm(2, x, r, 7900, kalt, true); Sturm(3, x, r, 7900, kalt, false); if (hinunter) for (int i = 0; i < 10; i++) Regeln.Bewege(x, Gang(1, 7300), Luft(7300, -46, grad: -26), r); }, 8);
            Zeige(hinunter ? "K2 1986 samt Abstieg" : "K2 1986, nur die Tage im Zelt", k2, "alle schwer erfroren, fünf Tage lebensgefährlich");
        }
    }

    [Pruefung]
    public static void Biwak_auf_8500_m_wie_1963()
    {
        // Stunden grob nach dem echten Verlauf: von morgens bis nach Mitternacht unterwegs, dann ein windstilles Biwak ohne Schutz bis zum Hellwerden, dann hinunter
        var x = Viele(4000, (k, r) =>
        {
            k.Sauerstoff.Lade(); k.Sauerstoff.Lade(); k.Flasche = true;       // zwei Flaschen, abends sind sie leer
            for (int i = 0; i < 35; i++) Regeln.Bewege(k, Gang(.5, 8600), Luft(8600, -28), r);
            Regeln.Raste(k, 5.5, Draussen, Luft(8500, Windstill), r);
            for (int i = 0; i < 8; i++) Regeln.Bewege(k, Gang(.5, 8300), Luft(8300, -28), r);
        });
        Zeige("Everest 1963, Gipfeltag und Biwak auf 8.500 m", x, "46 % schwer erfroren, 51 % tief, 3 % leicht");
        Ist.Wahr(x.Tot == 0, "und trotzdem lebt jeder"); Ist.Wahr(x.Schwer + x.Tief > 80, "fast alle tief oder schwer erfroren");
        var normal = Viele(2000, (k, r) => { for (int i = 0; i < 10; i++) k.Sauerstoff.Lade(); k.Flasche = true; EverestTests.Weg(k, 7900, 8850, 1.7, 1, r, -25); EverestTests.Weg(k, 8850, 7900, 1.7, 1, r, -25); }, 5);
        Zeige("Normaler Gipfeltag mit Flasche", normal, "höchstens taub"); Nah(100, normal.Taub, .01, "höchstens taub");
        foreach (int w in new[] { 9, 8, 7 })
        {
            var ohne = Viele(2000, (k, r) => { EverestTests.Weg(k, 7900, 8850, 1.7, 1, r, -35); EverestTests.Weg(k, 8850, 7900, 1.7, 1, r, -35); }, w);
            Zeige($"Normaler Gipfeltag ohne Flasche, mit {w}", ohne, "42 % leicht erfroren, der Rest taub"); Ist.Wahr(ohne.Tief + ohne.Schwer == 0, "nie schlimmer als leicht");
        }
    }

    [Pruefung]
    public static void Was_erfroren_ist_bleibt_erfroren_und_man_merkt_es_nicht()
    {
        var k = Neu(5); var m = new List<Koerpermeldung>();
        Regeln.Raste(k, 5, Draussen, Luft(5000, -25), new Zufall(1), m);         // 30 Punkte
        Ist.Wahr(k.TaubeFuesse && !k.TaubeHaende, "Füße taub, Hände noch nicht"); Ist.Gleich(1, m.Count(x => x.Was == Koerperereignis.Taub), "das Spiel meldet, wenn es taub wird");
        Regeln.Raste(k, 8, Draussen, Luft(5000, -25), new Zufall(1), m);         // 78 Punkte
        Ist.Gleich(Stufe.Mittel, k.Wie(Zustandsart.ErfroreneZehen), "tief erfroren"); Ist.Wahr(k.FrostUnbemerkt && !m.Any(x => x.Was == Koerperereignis.Erfroren), "danach kommt nichts mehr");
        Nah(1, k.Abzug(Faehigkeit.Eis), 1e-9, "tief erfrorene Zehen kosten Eis 1"); Nah(1.4, k.Gehen.Zeit, 1e-9, "und Gehen dauert 1,4-mal so lang");
        Regeln.Nachsehen(k, m); Ist.Wahr(m.Any(x => x is { Was: Koerperereignis.Erfroren, Zustand: Zustandsart.ErfroreneZehen, Stufe: Stufe.Mittel }), "bis jemand nachsieht");
        double vor = k.FrostFuesse; Regeln.Raste(k, 4, ImZelt, Luft(5000, -25), new Zufall(1)); Nah(vor - 20, k.FrostFuesse, 1e-9, "warm werden nimmt 5 je Stunde"); Ist.Gleich(Stufe.Mittel, k.Wie(Zustandsart.ErfroreneZehen), "erfroren bleibt erfroren");
        // Unsoeld wärmt Hornbein die Füße am Bauch: Dessen Punkte sinken um 5 je Stunde, seine eigenen steigen normal
        var h = Neu(5); var w = Neu(5); for (int i = 0; i < 6; i++) { Regeln.Raste(h, 1, Draussen, Luft(5000, -25), new Zufall(1)); Regeln.Raste(w, 1, Draussen, Luft(5000, -25), new Zufall(1)); Regeln.WaermeFuesse(h, 1); }
        Nah(6, h.FrostFuesse, 1e-9, "gewärmt"); Nah(36, w.FrostFuesse, 1e-9, "der andere nicht");
    }

    [Pruefung]
    public static void Hitze_und_grelle_Sonne()
    {
        var k = Neu(5); var tag = new Tageslage(Mai1963, 1200);
        Regeln.Bewege(k, Gang(8, 1200), Luft(1200, grad: 36), new Zufall(1)); Regeln.Tagesende(k, tag, new Zufall(1)); Ist.Gleich(Stufe.Leicht, k.Wie(Zustandsart.Hitze), "nach einem ganzen Tag Gehen leicht erschöpft"); Nah(1, k.Abzug(Faehigkeit.Ausdauer), 1e-9, "Ausdauer 1");
        for (int d = 0; d < 3; d++) { Regeln.Bewege(k, Gang(8, 1200), Luft(1200, grad: 41), new Zufall(1)); Regeln.Tagesende(k, tag, new Zufall(1)); }
        Ist.Gleich(Stufe.Schwer, k.Wie(Zustandsart.Hitze), "ab 40 Grad nach mehreren Tagen Hitzschlag"); Ist.Wahr(k.KaumAnsprechbar, "und kaum ansprechbar");
        for (int d = 0; d < 4; d++) Regeln.Tagesende(k, tag, new Zufall(1)); Ist.Gleich(Stufe.Keine, k.Wie(Zustandsart.Hitze), "kühle Tage helfen");
        var s = Neu(5); Regeln.OhneBrille(s, 5, new Zufall(1)); Ist.Gleich(Stufe.Leicht, s.Wie(Zustandsart.Schneeblindheit), "nach 5 Stunden brennen die Augen"); Regeln.OhneBrille(s, 5, new Zufall(1)); Ist.Gleich(Stufe.Schwer, s.Wie(Zustandsart.Schneeblindheit), "nach einem ganzen Tag sieht man fast nichts"); Nah(4, s.Abzug(Faehigkeit.Orientierung), 1e-9, "Orientierung 4");
        int tage = 0; while (s.Wie(Zustandsart.Schneeblindheit) != Stufe.Keine) { Regeln.Tagesende(s, tag, new Zufall(1)); tage++; } Ist.Wahr(tage is >= 1 and <= 3, "1 bis 3 Tage");
    }
}
