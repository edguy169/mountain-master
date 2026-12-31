using MountainMaster.Kern;

namespace MountainMaster.Tests;

public static class NeuerKlettererTests
{
    private static readonly int[] Jahre = { 1963, 1968, 1985, 1995, 2014 };

    [Pruefung]
    public static void Das_Beispiel_aus_dem_Konzept_Hoehe_mit_50_Punkten()
    {
        var r = new Zufall(3);
        var vierer = new HashSet<int>();
        for (int i = 0; i < 300; i++)
        {
            var w = Profile.Verteile(r, 50, Profile.Gewichte("HIGH_ALTITUDE"), Enumerable.Repeat(7, 10).ToArray());
            Ist.Gleich(6, (int)w[(int)Faehigkeit.Hoehe], "Höhe");
            Ist.Gleich(6, (int)w[(int)Faehigkeit.Ausdauer], "Ausdauer");
            Ist.Gleich(4, (int)w[(int)Faehigkeit.Fels], "Fels");
            Ist.Gleich(50, Startregeln.Kosten(w), "Punkte");
            Ist.Gleich(2, w.Count(x => x == 4), "zwei Vierer");
            vierer.Add(Enumerable.Range(1, 9).First(j => w[j] == 4));
        }
        Ist.Wahr(vierer.Contains((int)Faehigkeit.Eis) && vierer.Count >= 4, "bei Gleichstand entscheidet das Los");
    }

    [Pruefung]
    public static void Die_Punkte_gehen_immer_genau_auf()
    {
        var r = new Zufall(4);
        var profile = KletterHilfe.Kern.Anlage.Profile.Alle;
        foreach (string p in profile)
            foreach (int punkte in new[] { 14, 20, 30, 40, 50, 65, 80, 100 })
                foreach (var t in Enum.GetValues<Talentstufe>())
                    foreach (var s in Enum.GetValues<Schwerpunkt>())
                    {
                        var grenzen = Enum.GetValues<Faehigkeit>().Select(f => Startregeln.Hoechstwert(punkte, t, s, f)).ToArray();
                        if (grenzen.Sum(Startregeln.Kosten) < punkte) continue;   // mehr Punkte, als das Talent fassen kann
                        var w = Profile.Verteile(r, punkte, Profile.Gewichte(p), grenzen);
                        Ist.Gleich(punkte, Startregeln.Kosten(w), $"{p} {punkte}");
                        for (int i = 0; i < 10; i++) Ist.Wahr(w[i] >= 1 && w[i] <= grenzen[i], $"{p} {punkte}: über der Grenze");
                    }
    }

    [Pruefung]
    public static void Gewuerfelte_neue_Kletterer_sind_immer_gueltig()
    {
        var kern = KletterHilfe.Neu(21);
        var r = new Zufall(8);
        int sherpas = 0;
        for (int i = 0; i < 4000; i++)
        {
            var n = NeuerKletterer.Gewuerfelt(kern.Anlage, kern.Kartei, r, Jahre[i % Jahre.Length]);
            n.Frau = i % 3 == 0;
            n.WuerfleName(r);
            n.WuerfleAussehen(r);
            var e = n.Pruefe();
            Ist.Wahr(e.Count == 0, $"{n.Land} {n.Heimat} {n.Jahr}: " + string.Join("; ", e.Select(x => x.Text.ToString())));
            var k = n.Fertig(kern.Kartei, r);
            Ist.Gleich(n.Alter, n.Jahr - k.Geburtstag.Year - (k.Geburtstag is { Month: 1, Day: 1 } ? 0 : 1), "am 1. Januar so alt wie gewählt");
            Ist.Gleich(n.Alter, k.Alter(new DateOnly(n.Jahr, 1, 1)), "Alter am 1. Januar");
            Ist.Wahr(Hoechstwerte.Passt(k.Talent, k.Schwerpunkt, k.Koennen), "Grenzen des Talents");
            if (k.Namensliste == Namen.Sherpa) sherpas++;
        }
        Ist.Gleich(kern.Kartei.Anzahl, kern.Kartei.Alle.Select(k => k.Name).Distinct().Count(), "kein Name doppelt");
        Ist.Wahr(sherpas > 10, "es kommen auch Sherpas vor");

        // und sie überstehen Speichern und Laden
        var neu = KletterHilfe.Neu(1);
        neu.Uebernehme(kern.Speicherstand());
        foreach (var k in kern.Kartei.Alle) KletterHilfe.Gleich(k, neu.Kartei[k.Nummer]);
    }

    private static NeuerKletterer Gueltig(Spielkern kern, int jahr = 1963)
    {
        var n = NeuerKletterer.Gewuerfelt(kern.Anlage, kern.Kartei, new Zufall(31), jahr);
        n.SetzeHeimat("GERMAN", "München");
        n.Alter = 20;
        n.Frau = false;
        n.Vorname = "Anton";
        n.Nachname = "Beispielmann";
        n.WuerfleAussehen(new Zufall(32));
        n.Talent = Talentstufe.Gut;
        n.Schwerpunkt = Schwerpunkt.FelsBigWall;
        n.Punkte = 30;
        n.Werte = new byte[] { 5, 3, 3, 4, 2, 3, 3, 3, 3, 1 };
        n.Eigenschaften.Clear();
        n.Eigenschaften.AddRange(new[] { "STUBBORN", "AMBITIOUS", "ADVENTUROUS", "FAST_RECOVERY" });
        return n;
    }

    [Pruefung]
    public static void Ungueltige_Angaben_weist_der_Kern_ab()
    {
        var kern = KletterHilfe.Neu(22);
        var gut = Gueltig(kern);
        Ist.Wahr(gut.Pruefe().Count == 0, "der Ausgangspunkt ist gültig: " + string.Join("; ", gut.Pruefe().Select(x => x.Text.ToString())));

        void Falsch(string erwartet, Action<NeuerKletterer> aendern, int jahr = 1963)
        {
            var n = Gueltig(kern, jahr);
            aendern(n);
            var e = n.Pruefe();
            Ist.Wahr(e.Any(x => x.Text.Schluessel == "kletterer." + erwartet), erwartet + " fehlt, gemeldet: " + string.Join("; ", e.Select(x => x.Text.ToString())));
            int vorher = kern.Kartei.Anzahl;
            Ist.Wirft<UngueltigeAngaben>(() => n.Fertig(kern.Kartei, new Zufall(1)), erwartet);
            Ist.Gleich(vorher, kern.Kartei.Anzahl, "nichts angelegt");
        }

        Falsch("fehler_land", n => n.SetzeHeimat("MARS", "München"));
        Falsch("fehler_ort", n => n.SetzeHeimat("GERMAN", "Wien"));
        Falsch("fehler_alter", n => n.Alter = 17);
        Falsch("fehler_alter", n => n.Alter = 24);
        Falsch("fehler_vorname", n => n.Vorname = "  ");
        Falsch("fehler_name_zeichen", n => n.Vorname = "R2D2");
        Falsch("fehler_name_zeichen", n => n.Nachname = new string('a', 31));
        Falsch("fehler_name_echt", n => { n.Vorname = "Reinhold"; n.Nachname = "Messner"; });
        Falsch("fehler_name_vergeben", n => { n.Vorname = "Vittorio"; n.Nachname = "Bernaschi"; });
        Falsch("fehler_gesicht", n => n.Aussehen = n.Aussehen with { Gesicht = 30 });
        Falsch("fehler_gesicht", n => n.Aussehen = n.Aussehen with { Typ = "marsianer" });
        Falsch("fehler_frisur", n => n.Aussehen = n.Aussehen with { Frisur = "Man bun" });
        Falsch("fehler_haarfarbe", n => n.Aussehen = n.Aussehen with { Haarfarbe = "GREY" });
        Falsch("fehler_bart", n => { n.Frau = true; n.Aussehen = n.Aussehen with { Bart = "vollbart" }; });
        Falsch("fehler_kopf", n => n.Aussehen = n.Aussehen with { Kopf = "krone" });
        Falsch("fehler_punkte", n => n.Punkte = 14);                       // 14 gibt es nur mit 18 und 19
        Falsch("fehler_punkte", n => { n.Alter = 19; n.Punkte = 50; });
        Falsch("fehler_wert", n => n.Werte = new byte[] { 6, 3, 3, 3, 2, 3, 3, 3, 3, 1 });
        Falsch("fehler_summe", n => n.Werte = new byte[] { 5, 3, 3, 4, 2, 3, 3, 3, 3, 2 });
        Falsch("fehler_nur_fels", n => { n.Eigenschaften.Add("ROCK_PURIST"); n.Schwerpunkt = Schwerpunkt.Hoehe; });
        Falsch("fehler_gegensatz", n => { n.Eigenschaften.Add("COLD_RESISTANT"); n.Eigenschaften.Add("COLD_SENSITIVE"); });
        Falsch("fehler_charakter", n => n.Eigenschaften.RemoveAll(c => c != "STUBBORN"));
        Falsch("fehler_koerper", n => n.Eigenschaften.AddRange(new[] { "COLD_RESISTANT", "HEAT_TOLERANT" }));
        Falsch("fehler_eigenschaft", n => n.Eigenschaften.Add("FLIEGT"));
        Falsch("fehler_eigenschaft", n => n.Eigenschaften.Add("STUBBORN"));
        Falsch("fehler_china_zu", n => n.SetzeHeimat("CHINESE", kern.Anlage.Namen.Orte("CHINESE").First()), 1968);
    }

    [Pruefung]
    public static void Sonderfaelle_Sherpa_Staatskader_und_Frauen()
    {
        var kern = KletterHilfe.Neu(23);
        var n = Gueltig(kern);
        n.SetzeHeimat("INDIAN", "Darjeeling");
        n.SherpaGewaehlt = false;
        Ist.Wahr(n.SherpaMoeglich && !n.Sherpa && n.Namensliste != Namen.Sherpa, "in Darjeeling darf man wählen");
        n.SherpaGewaehlt = true;
        Ist.Wahr(n.Sherpa && n.Namensliste == Namen.Sherpa, "Sherpa gewählt");
        Ist.Folge(new[] { 20, 30, 40, 50, 65 }, n.PunkteWahl, "Sherpa mit 20");
        n.Alter = 18;
        Ist.Folge(new[] { 20, 30 }, n.PunkteWahl, "Sherpa mit 18");
        n.SetzeHeimat("NEPALESE", "SUB_ASIA__HIMALAYA__KHUMBU_MAHALANGUR_HIMAL");
        n.SherpaGewaehlt = false;
        Ist.Wahr(n.SherpaMoeglich && !n.Sherpa, "im Khumbu kann man wählen");
        Ist.Folge(new[] { 14, 20, 30 }, n.PunkteWahl, "kein Sherpa mit 18");

        n.SetzeHeimat("RUSSIAN", kern.Anlage.Namen.Orte("RUSSIAN").First());
        n.Alter = 20;
        n.Talent = Talentstufe.Normal;
        Ist.Wahr(n.Hinweise().Any(), "der Staatskader wird angesagt");
        Ist.Folge(new[] { 30, 40, 50 }, n.PunkteWahl, "Punkte im Staatskader");
        Ist.Wahr(n.Pruefe().Any(x => x.Text.Schluessel == "kletterer.fehler_talent_kader"), "normales Talent gesperrt");
        var spaeter = Gueltig(kern, 1990);
        spaeter.SetzeHeimat("RUSSIAN", kern.Anlage.Namen.Orte("RUSSIAN").First());
        Ist.Wahr(!spaeter.Hinweise().Any(), "ab 1990 kein Staatskader mehr in Russland");

        var frau = Gueltig(kern);
        frau.Frau = true;
        frau.Vorname = "Gertrud";
        frau.WuerfleAussehen(new Zufall(9));
        Ist.Wahr(frau.Pruefe().Count == 0 && frau.Aussehen.Bart == "", "Frauen ohne Bart");
    }

    [Pruefung]
    public static void In_Nepal_sind_zwei_von_drei_Kletterern_Sherpas()
    {
        // P207: 90 % von ihnen wohnen im Khumbu, der Rest in Kathmandu. In Indien wohnen sie alle in Darjeeling
        var kern = KletterHilfe.Neu(26); var r = new Zufall(6);
        int nepal = 0, sherpas = 0, khumbu = 0, kathmandu = 0, indien = 0, darjeeling = 0;
        for (int i = 0; i < 400000 && nepal < 6000; i++)
        {
            var n = new NeuerKletterer(kern.Anlage, kern.Kartei); n.WuerfleHeimat(r);
            if (n.Land == "INDIAN" && n.Sherpa) { indien++; if (n.Heimat == "Darjeeling") darjeeling++; }
            if (n.Land != "NEPALESE") continue;
            nepal++; if (!n.Sherpa) continue;
            sherpas++; if (n.Heimat.Contains("KHUMBU")) khumbu++; if (n.Heimat == "Kathmandu") kathmandu++;
        }
        Ist.Wahr(Math.Abs(sherpas / (double)nepal - .67) < .025, $"zwei von drei, gefunden {sherpas} von {nepal}"); Ist.Wahr(Math.Abs(khumbu / (double)sherpas - .9) < .02, $"90 % aus dem Khumbu, gefunden {khumbu} von {sherpas}");
        Ist.Gleich(sherpas, khumbu + kathmandu, "der Rest wohnt in Kathmandu"); Ist.Wahr(indien > 300 && darjeeling == indien, $"in Indien alle in Darjeeling, {darjeeling} von {indien}");
    }

    [Pruefung]
    public static void Junge_Sherpas_haben_schon_30_bis_65_Punkte()
    {
        var a = KletterHilfe.Kern.Anlage; var r = new Zufall(7);
        foreach (int alter in new[] { 18, 19, 20, 21, 22, 23 })
        {
            var zahl = Enumerable.Range(0, 4000).Select(_ => a.WuerflePunkte(r, "NEPALESE", true, alter, 1963)).GroupBy(p => p).ToDictionary(g => g.Key, g => g.Count());
            if (alter < 20) { Ist.Folge(new[] { 20, 30 }, zahl.Keys.Order().ToArray(), $"mit {alter} 20 oder 30"); continue; }
            Ist.Folge(new[] { 30, 40, 50, 65 }, zahl.Keys.Order().ToArray(), $"mit {alter} 30 bis 65"); Ist.Wahr(zahl[30] > zahl[40] && zahl[40] > zahl[50] && zahl[50] > zahl[65] && zahl[65] > 200, "je mehr, desto seltener");
            Ist.Folge(new[] { 20, 30, 40, 50, 65 }, Startregeln.Punkte("NEPALESE", true, alter, 1963), "der Spieler darf auch 20 wählen (P186)");
        }
    }

    [Pruefung]
    public static void In_Darjeeling_wird_gut_die_Haelfte_Sherpa()
    {
        var kern = KletterHilfe.Neu(25);
        var r = new Zufall(3);
        int sherpas = 0, da = 0;
        for (int i = 0; i < 200000 && da < 1000; i++)
        {
            var n = new NeuerKletterer(kern.Anlage, kern.Kartei);
            n.WuerfleHeimat(r);
            if (n.Land != "INDIAN" || n.Heimat != "Darjeeling") continue;
            da++;
            if (n.Sherpa) sherpas++;
        }
        Ist.Wahr(da >= 200 && sherpas > da * .45 && sherpas < da * .65, $"{sherpas} von {da}");
    }

    [Pruefung]
    public static void Fehlermeldungen_stehen_in_beiden_Sprachen_lesbar_da()
    {
        var kern = KletterHilfe.Neu(24);
        var n = Gueltig(kern);
        n.Werte = new byte[] { 6, 3, 3, 3, 2, 3, 3, 3, 3, 1 };
        var einwand = n.Pruefe().Single(x => x.Text.Schluessel == "kletterer.fehler_wert");
        kern.Texte.WaehleSprache("en");
        Ist.Gleich("Rock can be 5 at most.", einwand.In(kern.Texte), "englisch");
        kern.Texte.WaehleSprache("de");
        Ist.Gleich("Fels geht höchstens bis 5.", einwand.In(kern.Texte), "deutsch");
    }
}
