using MountainMaster.Kern;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Notfall;
using MountainMaster.Tests.Bewegung;
using MountainMaster.Tests.Entscheiden;
using MountainMaster.Kern.Welt;
using MountainMaster.Tests.Welt;

namespace MountainMaster.Tests.Notfall;

/// <summary>S4.4: die Zahlen aus P72, P151, P178, P179, P192 und P308.</summary>
public static class NotfallregelnTests
{
    private static Notfallregeln R => NotfallHilfe.Regeln;
    private static void Nah(double soll, double ist, double weit, string t) => BewegungHilfe.Nahe(soll, ist, weit, t);

    [Pruefung]
    public static void Hinunterbringen_braucht_so_viele_Helfer_und_so_lange()
    {
        void Ist_(Transport? t, int helfer, double h, string was) { Ist.Wahr(t is not null, was); Ist.Gleich(helfer, t!.Value.Helfer, was + ", Helfer"); Nah(h, t.Value.Stunden, 1e-6, was + ", Stunden"); }
        Ist_(R.Bringe(Bergegelaende.Flach, 3000, 0, 2, false), 6, 4, "flach tragen, halb so schnell"); Ist_(R.Bringe(Bergegelaende.Schnee, 3000, -300, .2, false), 4, 1, "Schnee, 300 m je Stunde"); Ist_(R.Bringe(Bergegelaende.Steil, 3000, -300, .2, false), 3, 2, "steil, 150 m je Stunde");
        Ist_(R.Bringe(Bergegelaende.Steil, 7500, -150, .2, false), 5, 2, "über 7.000 m zwei mehr und halb so schnell"); Ist.Wahr(R.Bringe(Bergegelaende.Steil, 8500, -100, .2, false) is null, "über 8.000 m ohne Mithilfe nie"); Ist_(R.Bringe(Bergegelaende.Schnee, 8500, -100, .2, true), 6, 2, "über 8.000 m höchstens 50 m je Stunde"); Nah(4, R.GehtMit(2), 1e-9, "wer noch geht, braucht doppelt so lang");
        // Beinbruch am Südsattel auf 7.900 m, bis 6.400 m abgelassen: fünf Leute, rund zwei Tage (P72)
        double h = 0; int n = 0; for (int z = 7900; z > 6400; z -= 100) { var t = R.Bringe(Bergegelaende.Steil, z, -100, 0, false)!.Value; h += t.Stunden; n = Math.Max(n, t.Helfer); } Ist.Gleich(5, n, "fünf Leute"); Ist.Wahr(h / R.StundenAmTag is > 1.3 and < 2.3, $"rund zwei Tage, es sind {h / R.StundenAmTag:0.0}");
    }

    [Pruefung]
    public static void Wer_von_aussen_kommt_haengt_an_Gegend_und_Jahr()
    {
        Rettungsstufe S(string r, int j) => R.Dienst(r, j).Stufe;
        Ist.Folge(new[] { Rettungsstufe.Niemand, Rettungsstufe.Selten, Rettungsstufe.Selten, Rettungsstufe.Selten, Rettungsstufe.Schnell, Rettungsstufe.Schnell }, new[] { 1963, 1970, 1980, 2000, 2010, 2020 }.Select(j => S("Nepal", j)).ToArray(), "Nepal"); Ist.Gleich(Rettungsstufe.Niemand, S("Nepal", 1969), "bis 1969 niemand");
        foreach (int j in new[] { 1963, 1990, 2020 }) { Ist.Gleich(Rettungsstufe.Bergrettung, S("Alpen", j), "Alpen"); Ist.Gleich(Rettungsstufe.Bergrettung, S("Yosemite", j), "Yosemite"); Ist.Gleich(Rettungsstufe.Niemand, S("Tibet", j), "Tibet"); }
        Ist.Gleich(Rettungsstufe.ZuFuss, S("Patagonien", 2000), "Patagonien"); Ist.Gleich(Rettungsstufe.ZuFuss, S("Pyrenäen", 1975), "Pyrenäen"); Ist.Gleich(Rettungsstufe.Bergrettung, S("Pyrenäen", 1980), "Pyrenäen ab 1980"); Ist.Gleich(Rettungsstufe.Schnell, S("Alaska", 1990), "Alaska");
        // Welche Karte zu welcher Zeile gehört
        foreach (var (nr, soll) in new[] { (6, "Alpen"), (9, "Yosemite"), (1, "Nepal"), (3, "Pakistan"), (10, "Patagonien"), (14, "Alaska"), (100, "Mount Rainier"), (68, "Tatra"), (71, "Pyrenäen"), (2, "Tibet"), (171, "Kilimandscharo"), (169, "Antarktis"), (98, "Anden"), (74, "Kaukasus"), (56, "Neuseeland") }) Ist.Gleich(soll, R.Region(nr), "Karte " + nr);
        Ist.Gleich("Tibet", R.Region(1, "China"), "Everest von Norden"); foreach (var m in JahrTests.Daten["massivliste"].EnumerateArray()) R.Region(m.GetProperty("nr").GetInt32());
        // Der Hubschrauber: Höhe, landen oder Seil, Preis
        var a63 = R.Dienst("Alpen", 1963); var a70 = R.Dienst("Alpen", 1970); Ist.Wahr(!R.KannHolen(a63, 3000, 60) && R.KannHolen(a63, 3000, 5) && !R.KannHolen(a63, 4300, 5), "1963 nur mit Landung bis 4.200 m"); Ist.Wahr(R.KannHolen(a70, 3000, 90) && !R.KannHolen(a70, 4900, 5), "ab 1970 am Seil bis 4.800 m");
        Nah(11000, a63.Kosten(1), 1e-9, "10.000 M und ein Flug zu 1.000 M"); Nah(11100, R.Dienst("Nepal", 2020).Kosten(2), 1e-9, "2020 mit zwei Flügen"); Nah(10000, a63.Kosten(0), 1e-9, "auch ein vergeblicher Einsatz kostet");
        // Beinbruch am Everest auf 6.400 m, Südseite (P151)
        Ist.Wahr(!R.KannHolen(R.Dienst("Nepal", 1963), 5364, 3), "1963 kommt niemand"); Ist.Wahr(!R.KannHolen(R.Dienst("Nepal", 1980), 6400, 5) && R.KannHolen(R.Dienst("Nepal", 1980), 5364, 3), "1980 erst im Basislager"); Ist.Wahr(R.KannHolen(R.Dienst("Nepal", 2020), 6400, 40) && R.Dienst("Nepal", 2020).Stufe == Rettungsstufe.Schnell, "2020 direkt dort oben am selben Tag");
        var schoen = Kern.Bewegung.Wetterlage.Schoen; Ist.Wahr(Notfallregeln.Fliegt(schoen) && !Notfallregeln.Fliegt(schoen with { Dunkel = true }) && !Notfallregeln.Fliegt(schoen with { Nebel = true }) && !Notfallregeln.Fliegt(schoen with { Niederschlag = true }) && !Notfallregeln.Fliegt(schoen with { Wind = Windstufe.Sturm }), "nur bei Tag und gutem Wetter");
    }

    [Pruefung]
    public static void Vermisste_finden_wie_in_P179()
    {
        var w = new Wissensregeln(JahrTests.Daten["wissen_und_wege"], JahrTests.Daten["wissen_lernen"]); double F(double ort, double felder, Bergwetter wetter = Bergwetter.Gut, double h = 4) => 100 * R.Findet(w, 6, 6, w.VermisstOrt(ort == 1 ? "gesehen_heute" : ort == .7 ? "plan_bekannt" : ort == .3 ? "nur_richtung" : "nichts"), h, wetter, felder);
        Nah(84, F(1, 1), .6, "heute gesehen"); Nah(80, F(.7, 200), .6, "Plan und letzte Meldung"); Nah(38, F(.3, 1600), .6, "nur die Richtung, doppelt so viele Felder, wie man schafft"); Nah(3, F(0, 19200), .3, "gar nichts");
        // Felder je Stunde: 200, Wind 160, Wind mit Schnee 60, Schneefall oder Nebel 80, Sturm 40
        foreach (var (wetter, felder) in new[] { (Bergwetter.Gut, 200), (Bergwetter.Wind, 160), (Bergwetter.WindSchnee, 60), (Bergwetter.Schnee, 80), (Bergwetter.Nebel, 80), (Bergwetter.Sturm, 40) }) { double alle = F(1, felder * 4, wetter); Nah(alle / 2, F(1, felder * 8, wetter), .01, "doppelt so viele Felder, halbe Chance bei " + wetter); Nah(alle, F(1, 1, wetter), .01, "so viele schafft man bei " + wetter); }
        Ist.Wahr(F(1, 1, Bergwetter.Sturm) < F(1, 1, Bergwetter.Schnee) && F(1, 1, Bergwetter.Schnee) < F(1, 1, Bergwetter.Wind), "Wetter");
    }

    [Pruefung]
    public static void Helfen_und_den_Weg_wiederfinden_wie_in_P170()
    {
        var E = Umkehrtouren.E.Value; Person P(Wesen w = 0) => new(5, 5, 5, 5, 5, 5, 5, 5, 5, 5) { Wesen = w }; double G(Naehe n, Zielgewicht z = Zielgewicht.Normal, HilfeAussicht a = HilfeAussicht.Gut, Wesen w = 0) => E.GrenzeRettung(P(w), n, z, a);
        foreach (var (n, gut, gross, traum, gering) in new[] { (Naehe.Fremder, 50, 45, 40, 35), (Naehe.Bekannter, 60, 55, 50, 45), (Naehe.Team, 85, 85, 85, 75), (Naehe.Freund, 90, 90, 90, 80), (Naehe.Eng, 100, 100, 100, 100) }) { Nah(gut, G(n), 1e-9, n + ""); Nah(gross, G(n, Zielgewicht.Gross), 1e-9, n + " beim großen Projekt"); Nah(traum, G(n, Zielgewicht.Traum), 1e-9, n + " beim Lebenstraum"); Nah(gering, G(n, a: HilfeAussicht.Gering), 1e-9, n + " bei geringer Aussicht"); }
        Nah(100, G(Naehe.Team, w: Wesen.Treu), 1e-9, "Treue gehen bis 100"); Nah(67.5, G(Naehe.Fremder, w: Wesen.Aufopfernd), 1e-9, "Aufopfernde 1,35-mal"); Nah(25, G(Naehe.Fremder, w: Wesen.Egoistisch | Wesen.Gefuehlskalt), 1e-9, "nie unter der Hälfte");
        Ist.Wahr(Entscheidung.Aussicht(10, 10) == HilfeAussicht.Gut && Entscheidung.Aussicht(6, 10) == HilfeAussicht.Gering && Entscheidung.Aussicht(4, 10) == HilfeAussicht.Keine, "Aussicht");
        // Zurück auf den Weg: 18 % plus 6,5 je Punkt Orientierung, 2,5 je Stunde, 3,5 je Punkt Gegend
        double W(double o, double b, double h, Bergwetter w = Bergwetter.Gut, bool n = false) => 100 * E.R.FindetWeg(o, b, h, w, n); Nah(18 + 32.5 + 2.5, W(5, 0, 1), 1e-6, "Orientierung 5"); Nah(18 + 32.5 + 2.5 + 7, W(5, 2, 1), 1e-6, "Gegend 2"); Nah(53 - 8, W(5, 0, 1, Bergwetter.Wind), 1e-6, "Wind"); Nah(53 - 20, W(5, 0, 1, Bergwetter.Nebel), 1e-6, "Nebel"); Nah(53 - 30, W(5, 0, 1, Bergwetter.Sturm), 1e-6, "Sturm"); Nah(53 - 12, W(5, 0, 1, n: true), 1e-6, "Nacht"); Nah(96, W(10, 8, 8), 1e-6, "nie über 96 %"); Nah(4, W(1, 0, 0, Bergwetter.Sturm, true), 1e-6, "nie unter 4 %");
        // Wie lange er durchhält, schätzt jeder mit einem Irrtum nach seinem Überleben
        Nah(5, R.Schaetzt(5, 5, 0), 1e-9, "ohne Irrtum"); Ist.Wahr(R.Schaetzt(5, 3, 1) > R.Schaetzt(5, 8, 1) && R.Schaetzt(5, 3, -1) < R.Schaetzt(5, 8, -1), "wer sich auskennt, irrt sich weniger");
    }

    [Pruefung]
    public static void Verschwundene_und_wer_sie_findet()
    {
        var v = R.Verschollen; Nah(.5, v.SiehtIhn(10, false), 1e-9, "bis 20 m"); Nah(.2, v.SiehtIhn(60, false), 1e-9, "bis 100 m"); Nah(0, v.SiehtIhn(150, false), 1e-9, "weiter weg"); Nah(.2, v.SiehtIhn(3, true), 1e-9, "Nebel bis 5 m"); Nah(0, v.SiehtIhn(10, true), 1e-9, "Nebel darüber"); Nah(0, v.SiehtIhn(10, false, true), 1e-9, "zugedeckt");
        Nah(.2, v.LiegtAufRoute(Todesursache.Sturz), 1e-9, "abgestürzt"); Nah(.9, v.LiegtAufRoute(Todesursache.Kaelte), 1e-9, "erfroren"); Nah(.5, v.FindetFern(true), 1e-9, "auf der Route"); Nah(.005, v.FindetFern(false), 1e-9, "daneben");
        // Große Wand, eine Gruppe im Jahr: Von den 1970 Abgestürzten sind bis 2020 rund 37 % gefunden (P308)
        var w = new Zufall("verschollen"); int n = 4000, da = 0, spalte = 0; for (int i = 0; i < n; i++) foreach (var u in new[] { Todesursache.Sturz, Todesursache.Spalte })
        {
            var alle = new Verschollene(); alle.Dazu(new ToterAmBerg { Nummer = 1, Gegend = "x", Linie = "wand", Feld = 0, Tag = new DateOnly(1970, 7, 1), Ursache = u, ZuletztFeld = 0, ZuletztTag = new DateOnly(1970, 7, 1), HoechsterGesehenM = 2000, HoechsterWirklichM = 3000, BegrabenBis = Verschollenregeln.Begraben(u) ? v.FreiAb(1970, w) : null, AufRoute = w.Random() < v.LiegtAufRoute(u) });
            for (int j = 1971; j <= 2020; j++) if (alle.FernVorbei(v, "wand", j, w).Count > 0) { if (u == Todesursache.Sturz) da++; else { spalte++; Ist.Wahr(j >= 2010, "erst der Gletscher gibt ihn frei"); } break; }
        }
        Nah(.37, (double)da / n, .03, "Abgestürzte bis 2020"); Ist.Wahr(spalte < n * .05, "aus der Spalte kaum einer");
        var t = new ToterAmBerg { Nummer = 7, Gegend = "x", Feld = 3, Tag = new DateOnly(1970, 7, 1), Ursache = Todesursache.Sturz, ZuletztFeld = 1, ZuletztTag = new DateOnly(1970, 6, 30), HoechsterGesehenM = 2000, HoechsterWirklichM = 3000, WarOben = true }; Ist.Gleich("notfall.tod_verschwunden", t.Todesart, "verschwunden"); Nah(2000, t.HoechsterPunkt, 1e-9, "nur der höchste gesehene Punkt");
        int wieWeit = 0; for (int i = 0; i < 2000; i++) { Verschollene.Gefunden(v, t, new DateOnly(1980, 7, 1), w); if (t.WieWeitGeklaert) wieWeit++; } Nah(.5, wieWeit / 2000.0, .04, "in der Hälfte der Fälle, wie weit er kam"); Ist.Gleich(Koerpertexte.Schluessel(Todesursache.Sturz), t.Todesart, "die Ursache immer");
        var liste = new Verschollene(); liste.Dazu(t); var neu = Verschollene.Laden(liste.Speichern()).Alle[0]; Ist.Wahr(neu.Nummer == 7 && neu.Bekannt && neu.GefundenAm == t.GefundenAm && neu.WarOben && neu.HoechsterPunkt == t.HoechsterPunkt && neu.ZuletztTag == t.ZuletztTag, "speichern und laden");
    }

    [Pruefung]
    public static void Heimweg_allein_wie_in_der_Tabelle()
    {
        var h = R.Heimweg; double D(string b) => h.DorfGehtage(b)!.Value; Ist.Gleich(1.0, D("Nanga Parbat"), "Nanga Parbat"); Ist.Gleich(7.0, D("K2"), "K2"); Ist.Gleich(3.0, D("Mount Everest"), "sonst"); Ist.Wahr(h.DorfGehtage("Vinson", true) is null, "unbewohnt");
        foreach (var (berg, z, von, bis, lebt) in new[] { ("Nanga Parbat", Heimzustand.Gesund, .5, 1.0, true), ("Nanga Parbat", Heimzustand.KannGehen, 1, 2, true), ("Nanga Parbat", Heimzustand.Kriecht, 5, 5, true), ("Everest", Heimzustand.Gesund, 2, 2.5, true), ("Everest", Heimzustand.KannGehen, 4, 5, true), ("Everest", Heimzustand.Kriecht, 15, 15, true), ("K2", Heimzustand.Gesund, 5, 5.5, true), ("K2", Heimzustand.KannGehen, 10, 11, true), ("K2", Heimzustand.Kriecht, 35, 35, false) })
        { var b = h.Allein(D(berg), z, 2); Ist.Wahr(b.Tage >= von - .01 && b.Tage <= bis + .01, $"{berg} {z}: {b.Tage:0.0} Tage"); Ist.Gleich(lebt, b.Ueberlebt, $"{berg} {z}"); }
        Nah(.3, h.Findet(5, 3000, false), 1e-9, "Überleben 5"); Nah(.6, h.Findet(8, 3000, false), 1e-9, "Überleben 8"); Nah(0, h.Findet(8, 3000, true), 1e-9, "Winter"); Nah(0, h.Findet(8, 4500, false), 1e-9, "über 4.000 m");
        Ist.Wahr(Heimwegregeln.NochDa(5, 3, 2) && !Heimwegregeln.NochDa(6, 3, 2) && Heimwegregeln.NochDa(7, 5, 2), "3 Tage Pause, enge Freunde 5, 2 Tage packen"); Nah(4, h.BoteErreicht(4, 10)!.Value, 1e-9, "doppelt so schnell"); Ist.Wahr(h.BoteErreicht(8, 5) is null, "zu spät");
        var u = h.Verletzt(Stufe.Schwer, true, 5, "USA", 1980); Ist.Wahr(u is { Krankenhaustage: 5, Begleiter: 1, MussFliegen: true, Plaetze: 2, KrankenhausM: 1750 }, "schwer verletzt in den USA 1980"); var l = h.Verletzt(Stufe.Mittel, false, 0, "Nepal", 1980); Ist.Wahr(l is { Krankenhaustage: 0, Begleiter: 0, MussFliegen: false, Plaetze: 1 }, "mittel verletzt fährt gleich heim"); Nah(300, h.Verletzt(Stufe.SehrSchwer, true, 10, "Nepal", 1980).KrankenhausM, 1e-9, "30 M am Tag");
        // Mit dem echten Körper: gesund vom K2 schafft es jeder, kriechend mit gebrochenem Bein keiner
        var w = new Zufall("heimweg"); int gut = 0, schlecht = 0; for (int i = 0; i < 20; i++)
        {
            foreach (bool bruch in new[] { false, true })
            { var k = BewegungHilfe.Mensch(5).Koerper; KoerperHilfe.Regeln.BeginneTour(k, w, new DateOnly(1963, 7, 1), 4500); if (bruch) KoerperHilfe.Regeln.Verletze(k, Zustandsart.Beinbruch, Stufe.Schwer); var t = h.Gehe(KoerperHilfe.Regeln, k, 7, 2, new DateOnly(1963, 7, 1), false, (z, d) => new Umgebung(d, z, 5, 3), a => 5000 - 2000 * a, w); if (bruch) { if (t is null) schlecht++; } else if (t is <= 7) gut++; }
        }
        Ist.Wahr(gut >= 18, $"gesund kommen fast alle an, {gut} von 20"); Ist.Gleich(20, schlecht, "kriechend vom K2 schafft es keiner");
    }
}
