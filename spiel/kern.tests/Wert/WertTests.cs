using MountainMaster.Kern;
using MountainMaster.Kern.Wert;
using MountainMaster.Tests.Bewegung;
using MountainMaster.Tests.Welt;

namespace MountainMaster.Tests.Wert;

/// <summary>Die Tabellen und Beispiele aus dem Konzept zu P127, P189 bis P191 und P316 bis P318.</summary>
public static class WertTests
{
    internal static readonly Lazy<Wertregeln> R = new(() => new Wertregeln(JahrTests.Daten));
    private static readonly Bergangabe Eiger = R.Value.Angabe("Eiger", 3967), Everest = R.Value.Angabe("Mount Everest", 8849), K2 = R.Value.Angabe("K2", 8611), Matterhorn = R.Value.Angabe("Matterhorn", 4478),
        ElCap = R.Value.Angabe("El Capitan", 2308), CerroTorre = R.Value.Angabe("Cerro Torre", 3128), G4 = R.Value.Angabe("Gasherbrum IV", 7925), Shisha = R.Value.Angabe("Shishapangma", 8027), Lhotse = R.Value.Angabe("Lhotse", 8516), LhotseShar = R.Value.Angabe("Lhotse Shar", 8383, "x"),
        Siebentausender = new("", "7000er", 7100, 25, 50, false, false, false, 30), KaumBekannt = new("", "6000er", 6100, 5, 10, false, false, false, 30);

    private static Gipfelleistung G(Bergangabe b, int stufe, params double[] mal) =>
        new(b, 0, "r", false, false, new Stufenrechnung(stufe, 0, 0, 0, 0, 0, 0), mal.Select(m => new Rekord(Rekordart.Berg, Rekordstufe.Erster, m)).ToArray());
    private static double W(Bergangabe b, int stufe, double[] mal, double rang = 1, double preis = 0) => new Leistung(new[] { G(b, stufe, mal) }, 4, rang, 1, null, preis > 0 ? new[] { new Preis("p", preis) } : Array.Empty<Preis>()).Wert(R.Value);

    [Pruefung]
    public static void Bergwerte_und_Ansehen_wie_im_Konzept()
    {
        foreach (var (b, ruhm, szene) in new[] { (Everest, 100, 100), (Lhotse, 50, 100), (Eiger, 100, 70), (ElCap, 100, 70), (CerroTorre, 100, 70), (G4, 50, 70), (LhotseShar, 25, 70), (R.Value.Angabe("Mönch", 4110), 50, 70), (R.Value.Angabe("Jungfrau", 4158), 100, 70), (R.Value.Angabe("Punkt 2.962", 2962, "OBJ_ALPS_BERNESE_ALPS_BIETSCHHORN"), 5, 10) })
        { Ist.Gleich((double)ruhm, b.Ruhm, b.Name + " für den Ruhm"); Ist.Gleich((double)szene, b.Szene, b.Name + " fürs Ansehen"); }
        Ist.Wahr(Eiger.Erschlossen && ElCap.Erschlossen && !Everest.Erschlossen && Everest.Hauptgipfel8000 && !LhotseShar.Hauptgipfel8000 && LhotseShar.Nebengipfel, "Lage und Art");
    }

    [Pruefung]
    public static void Stufen_und_Umstaende()
    {
        var r = R.Value; double[] soll = { .2, .2, .5, 1, 2, 3, 5, 7, 10, 15, 23, 34.5, 51.75 };
        for (int s = 3; s <= 15; s++) BewegungHilfe.Nahe(soll[s - 3], r.StufeMal(s), 1e-9, "Stufe " + s);
        Ist.Folge(new[] { 0, 1, 1, 1, 0, 1, 2, 3 }, new[] { r.HoeheStufen(6999, true), r.HoeheStufen(7000, true), r.HoeheStufen(8027, true), r.HoeheStufen(8849, true), r.HoeheStufen(6999, false), r.HoeheStufen(7999, false), r.HoeheStufen(8027, false), r.HoeheStufen(8500, false) }, "Höhe mit und ohne Flasche");
        Ist.Folge(new[] { 0, 1, 1, 2, 3 }, new[] { .0099, .01, .029, .03, .06 }.Select(r.GefahrStufen).ToArray(), "Gefahr"); Ist.Wahr(r.WinterStufen(4000) == 1 && r.WinterStufen(8027) == 2, "Winter");
        Ist.Wahr(r.IstWinter(new(1961, 3, 20), 46.5) && !r.IstWinter(new(1961, 3, 21), 46.5) && r.IstWinter(new(1962, 12, 21), 46.5) && !r.IstWinter(new(1962, 12, 20), 46.5), "Winter im Norden (P246)");
        Ist.Wahr(r.IstWinter(new(1985, 7, 1), -49) && !r.IstWinter(new(1985, 1, 1), -49) && !r.IstWinter(new(1985, 7, 1), -9), "im Süden und in den Tropen");
        Ist.Folge(new[] { 2, 2, 1.5, 1.5, 1 }, new[] { 9, 49, 50, 199, 200 }.Select(r.WenigeOben).ToArray(), "solange erst wenige oben waren (P318)"); Ist.Gleich(9, r.MenschenOben("Mount Everest", 1962), "am Everest neun Menschen");
        Ist.Folge(new[] { 1.25, 2, 2, 1.1, 1.5, 1 }, new[] { r.Frei(Rekordstufe.Erster, false, 0), r.Frei(Rekordstufe.Erster, false, 15), r.Frei(Rekordstufe.Erster, false, 99), r.Frei(Rekordstufe.Wiederholung, false, 0), r.Frei(Rekordstufe.Wiederholung, false, 15), r.Frei(Rekordstufe.Danach, false, 15) }.Select(x => Math.Round(x, 9)).ToArray(), "frei auf der Route");
        Ist.Folge(new[] { 1.5, 2.25, 1.35, 1.75 }, new[] { r.Frei(Rekordstufe.Erster, true, 0), r.Frei(Rekordstufe.Erster, true, 15), r.Frei(Rekordstufe.Wiederholung, true, 0), r.Frei(Rekordstufe.Wiederholung, true, 15) }.Select(x => Math.Round(x, 9)).ToArray(), "frei auf dem Berg");
        Ist.Folge(new[] { 1, 1.05, 1.1, 1.25, 1.5, 1.5 }, Enumerable.Range(1, 6).Select(x => r.RangMal(x, 8000)).ToArray(), "Art der Expedition am hohen Berg"); Ist.Folge(new[] { 1, 1, 1, 1, 1.5, 1.5 }, Enumerable.Range(1, 6).Select(x => r.RangMal(x, 4000)).ToArray(), "in den Alpen zählt nur allein");
    }

    [Pruefung]
    public static void Alle_Beispiele_aus_dem_Konzept()
    {
        double[] keine = Array.Empty<double>();
        foreach (var (was, soll, ist) in new (string, double, double)[]
        {
            ("Nose, erste Begehung mit Haken", 210, W(ElCap, 6, new[] { 3.0 })), ("Nose mit Haken", 70, W(ElCap, 6, keine)), ("Nose, erste freie Begehung", 420, W(ElCap, 8, new[] { 2.0 })), ("Nose später frei", 210, W(ElCap, 8, keine)),
            ("Matterhorn an den Fixseilen", 35, W(Matterhorn, 5, keine)), ("Kaum bekannter 6.000er, Erstbesteigung", 50, W(KaumBekannt, 6, new[] { 5.0 })), ("Leichter 7.000er", 50, W(Siebentausender, 6, keine)), ("Everest an fremden Fixseilen", 50, W(Everest, 5, keine)),
            ("Everest mit Sauerstoff", 100, W(Everest, 6, keine)), ("Eiger-Nordwand", 210, W(Eiger, 8, keine)), ("Leichter 7.000er, Erstbesteigung", 250, W(Siebentausender, 6, new[] { 5.0 })), ("Everest ohne Sauerstoff", 450, W(Everest, 8, new[] { 1.5 })),
            ("Eiger-Nordwand, neue Route", 630, W(Eiger, 8, new[] { 3.0 })), ("Eiger, Direttissima", 945, W(Eiger, 8, new[] { 3, 1.5 })), ("Dasselbe im Winter", 1417.5, W(Eiger, 8, new[] { 3, 1.5, 1.5 })), ("Nebengipfel ab 8.000 m", 700, W(LhotseShar, 7, new[] { 5.0 })), ("Cerro Torre", 1050, W(CerroTorre, 8, new[] { 5.0 })),
            ("Gasherbrum IV, selbstständig", 1155, W(G4, 8, new[] { 5.0 }, 1.1)), ("Everest als Erster im Winter", 2100, W(Everest, 8, new[] { 2.0 }, 1, 1500)), ("Matterhorn-Nordwand wie Bonatti", 2917.5, W(Matterhorn, 8, new[] { 3, 1.5 }, 1.5, 1500)), ("Shishapangma", 5500, W(Shisha, 6, new[] { 5.0 }, 1, 5000)),
            ("K2-Südwand", 8437.5, W(K2, 12, new[] { 3, 1.5 }, 1.25)), ("K2 im Winter", 17200, W(K2, 11, new[] { 2.0 }, 1.1, 15000)), ("K2 im Winter ohne Sauerstoff", 22590, W(K2, 13, new[] { 2, 1.5 }, 1.1, 15000)), ("Everest als Erster ohne Sauerstoff", 26050, W(Everest, 9, new[] { 2.0 }, 1.05, 25000)),
            ("El Capitan ohne Seil", 26050, W(ElCap, 9, new[] { 2.0 }, 1.5, 25000)), ("Everest 1963", 400, W(Everest, 7, new[] { 2.0 })),
        }) BewegungHilfe.Nahe(soll, ist, .5, was);
    }

    [Pruefung]
    public static void Ueberschreitungen_wie_in_der_Vorlage()
    {
        var r = R.Value; var l = new Leistung(new[] { G(Lhotse, 7, 2), G(LhotseShar, 8, 5), G(LhotseShar, 7, 5) }, 1, 1, 2, Rekordstufe.Erster, new[] { new Preis("p", r.Preis("ueberschreitung_achttausender").Preis) });
        BewegungHilfe.Nahe(9300, l.Wert(r), .01, "Lhotse mit Sauerstoff als Erster"); BewegungHilfe.Nahe(700, (l with { Preise = Array.Empty<Preis>() }).RuhmPunkte(r), .01, "Ruhm");
        var o = new Leistung(new[] { G(Lhotse, 9, 4), G(LhotseShar, 9, 10), G(LhotseShar, 8, 10) }, 1, 1, 2, Rekordstufe.Erster, new[] { new Preis("a", 1500), new Preis("b", 5000) });
        BewegungHilfe.Nahe(21700, o.Wert(r), .01, "ohne Sauerstoff"); BewegungHilfe.Nahe(6890, new Leistung(new[] { G(Everest, 8, 3) }, 2, 1.05, 2, Rekordstufe.Erster, new[] { new Preis("p", 5000) }).Wert(r), .01, "Everest über den Westgrat");
    }

    [Pruefung]
    public static void Ruhm_wie_in_der_Vorlage()
    {
        var r = R.Value; double P(Leistung l, bool drama = false, bool land = false) => l.RuhmPunkte(r, drama, land);
        BewegungHilfe.Nahe(2700, P(new Leistung(new[] { G(Everest, 9, 2) }, 2, 1.05, 1, null, new[] { new Preis("p", 25000) })), .01, "erster Everest ohne Sauerstoff");
        BewegungHilfe.Nahe(0, P(new Leistung(new[] { G(Eiger, 8) }, 4, 1, 1, null, Array.Empty<Preis>())), 0, "die Eiger-Nordwand ohne Rekord bringt draußen nichts");
        BewegungHilfe.Nahe(200, P(new Leistung(new[] { G(Eiger, 8) }, 4, 1, 1, null, Array.Empty<Preis>()), true), .01, "ein Drama zählt mal 2");
        var wenige = new Gipfelleistung(Everest, 0, "r", false, false, new(7, 0, 0, 0, 0, 0, 0), new[] { new Rekord(Rekordart.WenigeOben, Rekordstufe.Wiederholung, 2) });
        BewegungHilfe.Nahe(500, P(new Leistung(new[] { wenige }, 1, 1, 1, null, Array.Empty<Preis>()), false, true), .01, "der Erste aus seinem Land zählt mal 5 und nicht noch einmal mal 2");
        var frau = wenige with { Rekorde = new[] { new Rekord(Rekordart.ErsteFrau, Rekordstufe.Erster, 2) } };
        BewegungHilfe.Nahe(500, P(new Leistung(new[] { frau }, 1, 1, 1, null, Array.Empty<Preis>())), .01, "die erste Frau zählt draußen wie eine Erstbesteigung");
        // Vermarktung ist im Prototyp nur die Schlagzeile
        BewegungHilfe.Nahe(108, 2700 * r.Oben * r.NurSchlagzeile, .01, "der andere geht nach Hause und hat 108");
    }
}
