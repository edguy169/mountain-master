using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Geld;
using static MountainMaster.Tests.Karriere.Geld.Geldprobe;

namespace MountainMaster.Tests.Karriere.Geld;

/// <summary>Haushalt (WM5.2): Wohnen, Leben, Familie, Kredit, Schulden und die Absicherung für die Rettung.</summary>
public static class HaushaltTests
{
    [Pruefung]
    public static void Was_die_Familie_kostet_wie_in_P202()
    {
        var p = Neu();
        var r = p.G.R;
        double Uebrig(double lohn, Lebensart a, int erwachsene, int kinder) => lohn - r.Miete(kinder == 0 ? Wohnung.Klein : r.Mindestens(kinder)) - r.Leben(a, erwachsene, kinder);
        foreach (var (name, lohn, e, k, normal, sparsam) in new[] { ("allein", 600, 1, 0, 260, 440), ("beide arbeiten", 1200, 2, 0, 580, 940), ("Partner zuhause, zwei Kinder", 600, 2, 2, -360, 180), ("beide arbeiten, zwei Kinder", 1200, 2, 2, 240, 780) })
            Ist.Gleich((normal, sparsam), ((int)Uebrig(lohn, Lebensart.Normal, e, k), (int)Uebrig(lohn, Lebensart.Sparsam, e, k)), name);
        int allein = p.Dazu(Berufe.Hilfsarbeit), paar = p.Dazu(Berufe.Hilfsarbeit, partner: true), kinder = p.Dazu(Berufe.Hilfsarbeit, partner: true, kinder: 2), klettert = p.Dazu(Berufe.Hilfsarbeit, wichtig: Bedeutung.Lebensinhalt);
        p.K.Weiter(1);
        Ist.Gleich((260, 580, 180, 440), (p.G.Ueberschuss(allein), p.G.Ueberschuss(paar), p.G.Ueberschuss(kinder), p.G.Ueberschuss(klettert)), "andere leben normal, sparsam wenn es sonst nicht reicht oder Klettern alles ist");
        Ist.Gleich((Wohnung.Gross, Lebensart.Sparsam), (p.G.Haushalt(kinder).Wohnung, p.G.Haushalt(kinder).Lebensart), "mit zwei Kindern die große Wohnung");
        int konto = p.G.Konto(allein);
        p.Bis(1963, 12, 30);
        Etwa(konto + 12 * 260 * 363 / 365.25, p.G.Konto(allein), .01, "nach einem Jahr, ohne dass jemand gerechnet hat");
    }

    [Pruefung]
    public static void Lebensstandard_wie_in_der_Probe()
    {
        var r = Neu().G.R;
        // Dieselben Fälle wie in verfahren/spiel/lebensstandard_probe.py
        foreach (var (name, lohn, w, a, soll) in new[] { ("Ein Hilfsarbeiter", 600, Wohnung.Klein, Lebensart.Sparsam, (0, 0, 1)), ("Zwei, sparsam", 1200, Wohnung.Klein, Lebensart.Sparsam, (1, 2, 3)), ("Zwei, normal", 1200, Wohnung.Klein, Lebensart.Normal, (0, 0, 1)),
            ("Arzt, klein", 2000, Wohnung.Klein, Lebensart.Normal, (0, 1, 2)), ("Arzt, Haus, gut", 2000, Wohnung.Haus, Lebensart.Gut, (0, 0, 0)) })
        {
            double x = r.IstAnteil(lohn, w, a, false);
            Ist.Gleich(soll, (r.FehlendeStufen(0, x, w, a), r.FehlendeStufen(-1, x, w, a), r.FehlendeStufen(-2, x, w, a)), name);
        }
        Ist.Gleich(r.IstAnteil(2000, Wohnung.Haus, Lebensart.Normal, false), r.IstAnteil(2000, Wohnung.Haus, Lebensart.Normal, false, imEigenen: true), "ein abbezahltes Haus zählt wie die Miete");
        Ist.Gleich((0, -1), (r.Wohnpunkte(new[] { "starr" }, false, true), r.Wohnpunkte(new[] { "starr", "gesellig" }, false, true)), "der Häusliche ist im Eigenen einen Punkt zufriedener");
        var p = Neu();
        int zwei = p.Dazu(Berufe.Hilfsarbeit, wichtig: Bedeutung.Lebensinhalt, partner: true);
        Ist.Gleich((1, 3), (p.G.FehltAmLeben(zwei, new[] { "treu" }, 60), p.G.FehltAmLeben(zwei, new[] { "stolz", "starr" }, 60)), "dasselbe in der laufenden Welt");
    }

    [Pruefung]
    public static void Kredit_wie_in_den_Beispielen()
    {
        var p = Neu();
        var r = p.G.R;
        foreach (var (jahre, soll) in new[] { (1, 1700), (3, 4800), (5, 7100), (25, 25700) }) Etwa(soll, 150 * r.JeRate(jahre), .03, $"600 M Lohn, {jahre} Jahre");
        int a = p.Dazu(Berufe.Hilfsarbeit, 5000), legende = p.Dazu(Berufe.Arbeitslos, 100000);
        int Fuenf(int w) => p.G.Kreditrahmen(w).Single(k => k.Jahre == 5).Hoechstens;
        Etwa(7100, Fuenf(a), .01, "Hilfsarbeiter");
        Ist.Wahr(p.G.KaufeFahrzeug(a, Fahrzeug.KleinesAuto), "Auto gekauft");
        Etwa(9100, Fuenf(a), .01, "mit kleinem Auto");
        p.G.VerkaufeFahrzeug(a);
        p.G.Bekomme(a, 20000, Einnahme.Sonstiges);
        Ist.Wahr(p.G.KaufeWohnung(a, Wohnung.Klein, 0), "Wohnung gekauft");
        Etwa(18600, Fuenf(a), .01, "mit abbezahlter kleiner Wohnung");
        p.Ruhm[legende] = 6000;
        Ist.Wahr(p.G.KaufeWohnung(legende, Wohnung.Haus, 0), "Haus gekauft");
        Etwa(100900, Fuenf(legende), .01, "Legende ohne Einnahmen mit abbezahltem Haus");
        Ist.Wahr(!p.G.Kreditrahmen(p.Dazu(Berufe.Hilfsarbeit)).Any(k => k.Jahre == 25), "25 Jahre nur mit eigener Wohnung");
        foreach (var (zug, gross, traum) in new[] { ("vorsichtig", 3000, 3800), ("treu", 3900, 5000), ("waghalsig", 5500, 7000) })
        {
            int w = p.Dazu(Berufe.Hilfsarbeit, zuege: zug);
            Etwa(gross, p.G.TrautSichKredit(w, false), .02, zug + ", großes Projekt (P220)"); Etwa(traum, p.G.TrautSichKredit(w, true), .02, zug + ", Lebenstraum");
        }
        int k1 = p.Dazu(Berufe.Hilfsarbeit, 0);
        Ist.Wahr(!p.G.NimmKredit(k1, 8000, 5) && p.G.NimmKredit(k1, 6000, 5), "mehr als die Bank gibt, geht nicht");
        Ist.Gleich(6000, p.G.Konto(k1), "das Geld ist da");
        p.K.Weiter(1);
        Etwa(260 - r.Rate(6000, 5), p.G.Ueberschuss(k1), .02, "und die Rate geht jeden Monat ab");
        Ist.Wahr(Fuenf(k1) < 1200, "der nächste fällt kleiner aus");
        p.Bis(1968, 1, 3);
        Ist.Gleich((260, 0), (p.G.Ueberschuss(k1) + p.G.Haushalt(k1).Auto, p.G.Haushalt(k1).Kreditrest), "nach fünf Jahren abbezahlt");
    }

    [Pruefung]
    public static void Umziehen_kostet_so_viel_wie_in_den_Beispielen()
    {
        int Umzug(string von, string nach, bool partner, int kinder, Wohnung w)
        {
            var p = Neu();
            int x = p.Dazu(Berufe.Buero, 9000, ort: von, partner: partner, kinder: kinder);
            if (p.G.Haushalt(x).Wohnung != w) p.G.MieteWohnung(x, w);
            int vorher = p.G.Konto(x);
            p.K.Leute.ZiehtUm(x, nach);
            return vorher - p.G.Konto(x);
        }
        Etwa(514, Umzug("Berlin", "München", false, 0, Wohnung.Klein), .03, "Berlin nach München, allein");
        Etwa(546, Umzug("München", "Innsbruck", true, 2, Wohnung.Gross), .03, "München nach Innsbruck, zu viert");
        Etwa(1452, Umzug("München", "Chamonix", true, 2, Wohnung.Haus), .05, "München nach Chamonix, zu viert, Haus");
        Etwa(2202, Umzug("München", "Vancouver", false, 0, Wohnung.Klein), .05, "München nach Vancouver, allein");
    }

    [Pruefung]
    public static void Wer_ein_Jahr_Schulden_hat_verliert_eine_Wohnstufe()
    {
        var p = Neu();
        var weg = new List<WohnungGewechselt>(); var leer = new List<int>();
        p.K.Verteiler.Hoere<WohnungGewechselt>("pruefung", m => { if (m.Alt != m.Neu) weg.Add(m); });
        p.K.Verteiler.Hoere<GeldAus>("pruefung", m => leer.Add(m.Wer));
        int w = p.Dazu(Berufe.Hilfsarbeit, 1000);
        p.G.MieteWohnung(w, Wohnung.Gross);
        weg.Clear();
        List<WohnungGewechselt> Weg() => weg.Where(m => m.Wer == w).ToList();
        Ist.Wahr(!p.G.Zahle(w, 9000, Zahlgrund.Reise), "was nicht da ist, kann man nicht ausgeben");
        p.G.Muss(w, 9000, Zahlgrund.Rettung);
        Ist.Wahr(p.G.Konto(w) < -8000 && p.G.Haushalt(w) is { Schulden: true, Lebensart: Lebensart.Sparsam }, "eine Rechnung bleibt als Schuld stehen, und er lebt sparsam");
        Ist.Gleich(1, leer.Count(x => x == w), "einmal gemeldet");
        p.Bis(1963, 12, 28);
        Ist.Gleich(0, Weg().Count, "noch kein Jahr");
        p.Bis(1964, 1, 5);
        Ist.Wahr(Weg().Count == 1 && Weg()[0] is { Neu: Wohnung.Klein, WegenSchulden: true }, "nach zwölf Monaten eine Stufe tiefer");
        p.Bis(1966, 1, 5);
        Ist.Wahr(p.G.Konto(w) > 0 && !p.G.Haushalt(w).Schulden && p.G.Haushalt(w).Lebensart == Lebensart.Normal, "irgendwann ist alles abbezahlt und er lebt wieder normal");
        Ist.Gleich(1, Weg().Count, "die kleine Wohnung verliert man nie");
        int arbeitslos = p.Dazu(Berufe.Arbeitslos, 500);
        p.K.Weiter(400);
        Ist.Wahr(p.G.Beruf(arbeitslos) != Berufe.Arbeitslos && leer.Count(x => x == w) == 1, "wer keine Arbeit und bald kein Geld mehr hat, sucht sich eine");
    }

    [Pruefung]
    public static void Beim_Spieler_steht_jede_Buchung_da_und_unterwegs_spart_er_am_Essen()
    {
        var p = Neu(true);
        p.G.BeginneMit(p.Ich, Berufe.Hilfsarbeit, 1000);
        p.Bis(1963, 2, 1);
        var b = p.G.Buchungen(p.Ich);
        Ist.Gleich((600, -60, -280), (b.Single(x => x.Was == "Lohn").Betrag, b.Single(x => x.Was == "Wohnen").Betrag, b.Single(x => x.Was == "Essen").Betrag), "Lohn, Miete und Leben im Januar");
        Ist.Gleich(1260, p.G.Konto(p.Ich), "260 M bleiben");
        p.Weg = new Reiseweg(10, 10, 0, .5);
        var f = p.K.Fahrten.Plane(new Fahrtplan("pruefung", Fahrtart.Tour, Eiger, "", p.Ich, new[] { p.Ich }, T(1963, 3, 1), 30)).Fahrt!;
        p.Bis(1963, 5, 1);
        var essen = p.G.Buchungen(p.Ich).Where(x => x.Was == "Essen" && x.Betrag is < 0 and > -300).ToDictionary(x => x.Tag.Month, x => x.Betrag);
        Ist.Wahr(!essen.ContainsKey(4) && essen[5] is -140 or -70 or -210, $"im März endeten vier volle Wochen, im April noch ein paar ({string.Join(", ", essen)})");
        Ist.Wahr(p.G.Buchungen(p.Ich).Where(x => x.Was == "Lohn").Any(x => x.Betrag < 600), "und wo der Urlaub nicht reicht, fehlt Lohn");
        // Alles nach dem Laden genau gleich, mitten im Monat und mit Kredit
        p.G.NimmKredit(p.Ich, 1000, 1);
        p.K.Weiter(9);
        var kopie = p.K.Kern.Karrierewelt!;
        var neu = Karrierewelt.Laden(p.K.Kern, System.Text.Json.Nodes.JsonNode.Parse(Weltprobe.Stand(kopie))!.AsObject(), p.Wahl());
        Ist.Gleich(Weltprobe.Stand(kopie), Weltprobe.Stand(neu), "gleich nach dem Laden");
        _ = f;
    }

    [Pruefung]
    public static void Offene_Raten_kosten_nach_einem_Jahr_das_Auto()
    {
        var p = Neu(true);
        p.G.BeginneMit(p.Ich, Berufe.Hilfsarbeit, 6000);
        p.G.KaufeFahrzeug(p.Ich, Fahrzeug.KleinesAuto);
        p.K.Kalender.SetzeHalt(Anhaltegrund.GeldAus, false);
        p.Bis(1964, 1, 1);
        Ist.Wahr(p.G.NimmKredit(p.Ich, 5000, 5), "Kredit");
        p.G.Kuendige(p.Ich);
        p.G.Muss(p.Ich, p.G.Konto(p.Ich), Zahlgrund.Sonstiges);
        p.Bis(1964, 6, 1);
        Ist.Gleich(0, p.G.Kreditrahmen(p.Ich).Count, "wer eine Rate offen hat, bekommt keinen neuen (P79)");
        Ist.Gleich(Fahrzeug.KleinesAuto, p.G.Haushalt(p.Ich).Fahrzeug, "das Auto hat er noch");
        p.Bis(1965, 3, 2);
        Ist.Gleich(Fahrzeug.Keins, p.G.Haushalt(p.Ich).Fahrzeug, "nach zwölf Monaten ist es weg (P138)");
    }

    [Pruefung]
    public static void Versicherung_wie_in_den_Beispielen_und_wer_die_Rettung_zahlt()
    {
        var p = Neu();
        int w = p.Dazu(Berufe.Arzt, 30000);
        string Ziel(string name) => p.K.Regeln.Berge.Alle.First(b => b.Name == name).Id;
        Versicherungsauskunft V(string name, int stelle, int jahr, bool allein = false, bool winter = false) => p.G.Versicherung(w, Ziel(name), stelle, allein, winter, T(jahr, 7, 1));
        Ist.Gleich((15, 75, 75, 90), (V("Kilimanjaro", 1, 1963).ImMonat, V("Denali", 4, 1963).ImMonat, V("Cerro Torre", 8, 2000).ImMonat, V("Mount Everest", 6, 1970).ImMonat), "vier Preise aus P151");
        Ist.Gleich(Versicherungsnein.ZuGefaehrlich, V("Annapurna I", 7, 1970).Nein, "Annapurna, schwerste Stelle 7");
        Ist.Gleich(Versicherungsnein.ZuGefaehrlich, V("Cerro Torre", 8, 2000, true, true).Nein, "Cerro Torre allein im Winter");
        Ist.Gleich(Versicherungsnein.NiemandKommt, V("Mount Everest", 6, 1963).Nein, "1963 kommt dort niemand");
        int konto = p.G.Konto(w);
        p.G.BezahleRettung(new[] { w }, Eiger, 11000);
        Ist.Gleich(11000, konto - p.G.Konto(w), "ohne Absicherung zahlt man alles");
        p.G.SetzeAlpenverein(w, true);
        konto = p.G.Konto(w);
        p.G.BezahleRettung(new[] { w }, Eiger, 11000);
        Ist.Gleich(konto, p.G.Konto(w), "der Alpenverein zahlt eine im Jahr");
        p.G.BezahleRettung(new[] { w }, Eiger, 11000);
        Ist.Gleich(konto - 11000, p.G.Konto(w), "die zweite nicht mehr");
    }
}
