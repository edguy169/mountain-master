using MountainMaster.Kern;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Welt;
using static MountainMaster.Tests.KoerperHilfe;

namespace MountainMaster.Tests;

/// <summary>Durchnässt und wieder trocken (S3.8, P338).</summary>
public static class NaesseTests
{
    private static readonly Rastplatz Sack = new(Platzart.OhneSchutz, true), Huette = new(Platzart.Huette), Hoehle = new(Platzart.Schneehoehle), Matte = new(Platzart.Haengematte, true);
    private static Umgebung L(Himmel h, double grad = 5, double? gefuehlt = null) => new(Mai1963, 3000, grad, gefuehlt ?? grad, false, h);
    private static Koerper Nass(int ueberleben = 5) => Neu(Mensch(5, ueberleben: ueberleben), ("naesse", 1), ("durchnaesst", 1));
    private static void Raste(Koerper k, double h, Rastplatz p, Umgebung u, List<Koerpermeldung>? m = null) => Regeln.Raste(k, h, p, u, new Zufall(1), m);

    [Pruefung]
    public static void So_lange_dauert_das_Trocknen()
    {
        // Überleben, Sonne, Hütte, Zelt. Unter 2 und über 8 bleibt es bei 2 und 8, dazwischen gerade
        foreach (var (u, sonne, huette, zelt) in new (int, double, double, double)[] { (1, 5, 7.5, 15), (2, 5, 7.5, 15), (3, 5 - 1 / 3.0, 7, 14), (5, 4, 6, 12), (8, 3, 4.5, 9), (10, 3, 4.5, 9) })
            foreach (var (name, platz, luft, h) in new[] { ("Sonne", Draussen, L(Himmel.Sonne), sonne), ("Hütte", Huette, L(Himmel.Regen), huette), ("Tal", new Rastplatz(Platzart.Basislager), L(Himmel.Regen), huette), ("Zelt", ImZelt, L(Himmel.Regen), zelt), ("Zelt bei Frost", ImZelt, L(Himmel.Trueb, -20), zelt), ("Schneehöhle", Hoehle, L(Himmel.Schnee, -5), zelt) })
            {
                Nah(h, Regeln.TrockenNach(Nass(u), platz, luft), 1e-9, $"{name} mit Überleben {u}");
                var k = Nass(u); Raste(k, h - .01, platz, luft); Ist.Wahr(k.Durchnaesst, $"{name}, kurz vorher noch durchnässt"); Raste(k, .01, platz, luft); Ist.Wahr(!k.Durchnaesst && k.Naesse == 0, $"{name}, dann trocken");
            }
        foreach (var (name, luft) in new[] { ("Regen", L(Himmel.Regen)), ("Schneefall", L(Himmel.Schnee, .5)), ("Frost", L(Himmel.Trueb, -1)), ("Frost mit Sonne", L(Himmel.Sonne, -1)) })
            foreach (var platz in new[] { Draussen, Sack, Matte, new Rastplatz(Platzart.Windmauer) }) { var k = Nass(8); Raste(k, 48, platz, luft); Ist.Wahr(k.Durchnaesst && k.Naesse == 1, $"{name}, draußen trocknet nichts"); }
        Nah(12, Regeln.TrockenNach(Nass(), Draussen, L(Himmel.Trueb)), 1e-9, "ohne Sonne wie im Zelt (Annahme)");
        var geht = Nass(); Regeln.Bewege(geht, Gang(4), L(Himmel.Sonne), new Zufall(1)); Ist.Wahr(!geht.Durchnaesst, "auch beim Gehen in der Sonne");
    }

    [Pruefung]
    public static void Nach_zwei_Stunden_Regen_ist_man_durchnaesst()
    {
        var m = new List<Koerpermeldung>(); var k = Neu();
        for (int i = 0; i < 9; i++) Regeln.Bewege(k, Gang(.2), L(Himmel.Regen), new Zufall(1), m);
        Ist.Wahr(!k.Durchnaesst, "nach 1,8 Stunden noch nicht"); Regeln.Bewege(k, Gang(.2), L(Himmel.Regen), new Zufall(1), m); Ist.Wahr(k.Durchnaesst, "nach 2 Stunden"); Regeln.Bewege(k, Gang(3), L(Himmel.Regen), new Zufall(1), m);
        Ist.Gleich(1, m.Count(x => x.Was == Koerperereignis.Durchnaesst), "einmal gemeldet");
        var halb = Neu(); Raste(halb, 1, Draussen, L(Himmel.Regen)); Raste(halb, 2, Draussen, L(Himmel.Sonne)); Nah(0, halb.Naesse, 1e-9, "halb nass ist in der halben Zeit trocken"); Raste(halb, 1.9, Draussen, L(Himmel.Regen)); Ist.Wahr(!halb.Durchnaesst, "und fängt dann von vorn an");
        foreach (var (name, platz, luft) in new[] { ("im Zelt", ImZelt, L(Himmel.Regen)), ("in der Hütte", Huette, L(Himmel.Regen)), ("in der Schneehöhle", Hoehle, L(Himmel.Regen)), ("im Portaledge mit Sturmzelt", new Rastplatz(Platzart.PortaledgeSturm), L(Himmel.Regen)), ("im Biwaksack", Sack, L(Himmel.Regen)), ("im Schneefall", Draussen, L(Himmel.Schnee, -3)) }) { var t = Neu(); Raste(t, 24, platz, luft); Nah(0, t.Naesse, 0, name + " wird man nicht nass"); }
        foreach (var p in new[] { Draussen, new Rastplatz(Platzart.ImSeil), new Rastplatz(Platzart.Windmauer), Matte }) { var t = Neu(); Raste(t, 2, p, L(Himmel.Regen)); Ist.Wahr(t.Durchnaesst, $"{p.Art} schützt nicht vor Regen"); }
        k = Nass(); Regeln.BeginneTour(k, new Zufall(1)); Ist.Wahr(!k.Durchnaesst && k.Naesse == 0, "eine neue Tour beginnt trocken");
        // Der Spielstand behält beides
        k = Neu(); Raste(k, 1.5, Draussen, L(Himmel.Regen)); var zurueck = Koerper.Laden(k.Speichern(), k.Wer, Regeln); Nah(.75, zurueck.Naesse, 1e-9, "halb nass geladen"); Ist.Wahr(Koerper.Laden(Nass().Speichern(), k.Wer, Regeln).Durchnaesst && Neu().Speichern().Count == 0, "durchnässt geladen, Trockene stehen nicht darin");
    }

    [Pruefung]
    public static void Durchnaesst_zaehlt_die_Kaelte_doppelt_und_nur_so_lange()
    {
        var kalt = L(Himmel.Trueb, -20, -40);
        (double Frost, double Kuehl) Lauf(Koerper k, double h, Rastplatz p, Umgebung u) { Raste(k, h, p, u); return (k.FrostFuesse, k.Unterkuehlung); }
        var (f1, u1) = Lauf(Neu(), 2, Draussen, kalt); var (f2, u2) = Lauf(Nass(), 2, Draussen, kalt); Nah(18, f1, 1e-9, "trocken"); Nah(2 * f1, f2, 1e-9, "Erfrierungen doppelt"); Nah(2 * u1, u2, 1e-9, "Auskühlen doppelt");
        // Mittendrin nass: zwei Stunden einfach, zwei Stunden doppelt. In kleinen Schritten kommt dasselbe heraus
        var regen = L(Himmel.Regen, 1, -40); var (f3, u3) = Lauf(Neu(), 4, Draussen, regen); Nah(2 * 9 + 2 * 18, f3, 1e-9, "erst ab der dritten Stunde doppelt"); Nah(3 * u1, u3, 1e-9, "auch beim Auskühlen");
        var klein = Neu(); for (int i = 0; i < 40; i++) Raste(klein, .1, Draussen, regen); Nah(f3, klein.FrostFuesse, 1e-6, "in kleinen Schritten gleich"); Nah(u3, klein.Unterkuehlung, 1e-6, "auch hier");
        // Im Zelt bei Sturm ganz oben 0,8 je Stunde, zwölf Stunden doppelt, dann trocken
        var (_, u4) = Lauf(Nass(), 24, ImZelt, L(Himmel.Trueb, -40, -60)); Nah(.8 * 2 * 12 + .8 * 12, u4, 1e-9, "im Zelt wird man trocken und kühlt dann langsamer aus");
        // Kunstfaser schützt im Sack, am Morgen ist man trotzdem noch nass
        var (platz, nass) = KletterHilfe.Kern.Lagerregeln.Nacht(Unterkunft.Haengematte, true, Schlafsack.Gut, true, false, kunstfaser: true); var kf = Neu(); Regeln.Schlafe(kf, 8, platz, kalt with { Nass = nass }, new Zufall(1));
        var (dp, dn) = KletterHilfe.Kern.Lagerregeln.Nacht(Unterkunft.Haengematte, true, Schlafsack.Gut, true, false); var da = Neu(); Regeln.Schlafe(da, 8, dp, kalt with { Nass = dn }, new Zufall(1));
        Nah(2 * kf.FrostFuesse, da.FrostFuesse, 1e-9, "Daune doppelt, Kunstfaser nicht"); Ist.Wahr(kf.Durchnaesst && da.Durchnaesst, "durchnässt sind beide"); double vor = kf.FrostFuesse; Raste(kf, 1, Draussen, kalt); Nah(18, kf.FrostFuesse - vor, 1e-9, "draußen zählt es dann auch für ihn");
    }

    [Pruefung]
    public static void Im_echten_Wetter_am_Eiger()
    {
        // Zehn Sommer und zehn Winter, zehn Stunden am Tag unterwegs, die Nacht im Zelt
        var w = KletterHilfe.Kern.Daten!["wetter"];
        foreach (var (monat, name) in new[] { (7, "Juli"), (1, "Januar") })
            foreach (double hoehe in new[] { 2000.0, 3000, 3900 })
            {
                int nass = 0, tage = 0, morgens = 0;
                for (int saat = 1; saat <= 10; saat++)
                {
                    var wetter = new Wetter(w, saat); var k = Neu();
                    for (int d = 0; d < 31; d++)
                    {
                        var tag = new DateOnly(1966, monat, 1).AddDays(d); bool heute = false; tage++; if (k.Durchnaesst) morgens++;
                        for (int s = 6; s < 16; s++) { Regeln.Bewege(k, Gang(1, hoehe), Umgebung.Aus(wetter, "BERNESE_ALPS", hoehe, tag, s + .5), new Zufall(1)); heute |= k.Durchnaesst; }
                        foreach (double s in new[] { 17.0, 20 }) Regeln.Raste(k, 3, ImZelt, Umgebung.Aus(wetter, "BERNESE_ALPS", hoehe, tag, s), new Zufall(1));
                        Regeln.Schlafe(k, 8, ImZelt, Umgebung.Aus(wetter, "BERNESE_ALPS", hoehe, tag.AddDays(1), 2), new Zufall(1)); if (heute) nass++;
                        k = Neu(5, ("naesse", k.Naesse), ("durchnaesst", k.Durchnaesst ? 1 : 0));        // jeden Tag wieder ausgeruht und warm
                    }
                }
                Console.WriteLine($"       {name}, {hoehe:0} m: an {100.0 * nass / tage:0} % der Tage durchnässt, am Morgen noch nass {100.0 * morgens / tage:0} %");
                Ist.Wahr(monat == 1 && hoehe > 2500 ? nass == 0 : nass < tage, "im Winter oben schneit es nur");
            }
    }
}
