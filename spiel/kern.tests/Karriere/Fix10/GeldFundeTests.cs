using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Geld;
using MountainMaster.Tests.Karriere.Geld;
using static MountainMaster.Tests.Karriere.Geld.Geldprobe;

namespace MountainMaster.Tests.Karriere.Fix10;

/// <summary>Was RED 3 am Geld gefunden hat. Jede Prüfung war vor FIX-10 rot.</summary>
public static class GeldFundeTests
{
    private static Fahrt Plane(Geldprobe p, Fahrtart art, string ziel, DateOnly ab, int tage, params int[] leute) => p.K.Fahrten.Plane(new Fahrtplan("geld", art, ziel, "", leute[0], leute, ab, tage)).Fahrt ?? throw new InvalidOperationException("Es fährt niemand");
    private static int Lohn(Geldprobe p, DateOnly tag) => p.G.Buchungen(p.Ich).Where(b => b.Was == "Lohn" && b.Tag == tag).Sum(b => b.Betrag);

    [Pruefung]
    public static void Eigener_Urlaub_und_Fahrt_zaehlen_jeden_Tag_nur_einmal()       // RED3-C, B1
    {
        var p = Neu(spieler: true, leute: 10);
        p.G.BeginneMit(p.Ich, Berufe.Hilfsarbeit, 5000);
        p.Bis(1963, 1, 7);
        var bis = p.K.Heute;       // elf Urlaubstage sollen übrig bleiben, wie im Bericht
        for (int zuviel = p.G.Urlaubsrest(p.Ich, 1963) - 11; zuviel > 1; zuviel--) do bis = bis.AddDays(1); while (bis.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday);
        p.G.NimmFrei(p.Ich, p.K.Heute, bis);
        Ist.Gleich(11, p.G.Urlaubsrest(p.Ich, 1963), "Urlaub übrig");
        p.Bis(1963, 3, 1);
        int voll = p.G.Lohn(p.Ich), urlaub = p.G.Urlaubsrest(p.Ich, 1963);
        p.G.NimmFrei(p.Ich, T(1963, 3, 4), T(1963, 3, 15));
        var f = Plane(p, Fahrtart.Klettergarten, Eiger, T(1963, 3, 11), 9, p.Ich);
        var zurueck = T(1963, 1, 1); p.K.Verteiler.Hoere<FahrtVorbei>("pruefung", m => { if (m.Fahrt == f) zurueck = m.Tag; });
        p.Bis(1963, 4, 1);
        Ist.Gleich(T(1963, 3, 21), zurueck, "zurück am 21. März");
        // 4. bis 8., 11. bis 15. und 18. bis 20. März sind 13 Arbeitstage
        Etwa(voll - Math.Max(0, 13 - urlaub) * voll / 21.7, Lohn(p, T(1963, 4, 1)), .01, $"Lohn für März mit {urlaub} Urlaubstagen");
        Ist.Gleich(0, p.G.Urlaubsrest(p.Ich, 1963), "der Urlaub ist weg, mehr nicht");
        // Wird die Fahrt abgesagt, bleibt der eigene Urlaub stehen
        p.G.NimmFrei(p.Ich, T(1964, 3, 2), T(1964, 3, 6));
        var g = Plane(p, Fahrtart.Klettergarten, Eiger, T(1964, 3, 3), 1, p.Ich);
        p.K.Fahrten.SageAb(g, Platzgrund.Abgesagt); p.K.Weiter(1);
        Ist.Wahr(!p.G.Arbeitet(p.Ich, T(1964, 3, 3)), "den Urlaub hat er trotzdem genommen");
    }

    [Pruefung]
    public static void Wer_krank_ist_verliert_mit_und_ohne_geplante_Fahrt_denselben_Lohn()       // RED3-C, B2
    {
        int[] weg = new int[2];
        for (int i = 0; i < 2; i++)
        {
            var p = Neu(leute: 10);
            int a = p.Dazu(Berufe.Hilfsarbeit, 5000);
            p.Bis(1963, 1, 3);
            if (i == 1) Plane(p, Fahrtart.Klettergarten, Eiger, T(1963, 3, 11), 8, a);
            p.K.Verteiler.Melde(new Verletzt(a, T(1963, 4, 30), 3)); p.K.Weiter(1);
            foreach (var f in p.K.Fahrten.Von(a).ToArray()) p.K.Fahrten.Heraus(f, a, Ausfallgrund.Verletzt);
            p.Bis(1963, 5, 2);
            weg[i] = p.G.Konto(a);
        }
        Ist.Wahr(Math.Abs(weg[0] - weg[1]) <= 1, $"ohne Fahrt {weg[0]}, mit geplanter Fahrt {weg[1]}");
    }

    [Pruefung]
    public static void Der_selbst_gewaehlte_Beruf_bleibt()       // RED3-C, B3
    {
        var p = Neu(spieler: true, leute: 10);
        p.G.BeginneMit(p.Ich, Berufe.Lehrer, 5000);
        p.Bis(1963, 5, 1);
        p.K.Bestand[p.Ich].Kletterer.Heimat = "Denver";
        p.K.Verteiler.Melde(new Umgezogen(p.Ich, "München", "Denver")); p.K.Weiter(1);
        Ist.Gleich(Berufe.Hilfsarbeit, p.G.Beruf(p.Ich), "bis der Abschluss gilt");
        Ist.Wahr(p.G.WechsleBeruf(p.Ich, Berufe.Bau), "er geht auf den Bau");
        p.Bis(1964, 6, 1);
        Ist.Gleich(Berufe.Bau, p.G.Beruf(p.Ich), "und bleibt dort");
    }

    [Pruefung]
    public static void Eine_Fahrt_im_naechsten_Jahr_nimmt_den_Beitrag_des_naechsten_Jahres()       // RED3-C, B4 und Vermutung 1
    {
        var p = Neu(leute: 20);
        p.Bis(1970, 6, 1);
        int a = p.Dazu(Berufe.Arzt, 60000, zuege: "Mag Himalaya");
        (p.Ansehen[a], p.Ruhm[a]) = (4000, 3000);
        p.Bis(1971, 11, 10);
        var vorher = p.G.Vertraege(a).Sum(v => v.BeitragRest);
        Ist.Wahr(vorher > 5000, "Beitrag für 1971: " + vorher);
        Plane(p, Fahrtart.Expedition, Everest, T(1972, 1, 10), 40, a);
        p.Bis(1971, 12, 20);
        Ist.Gleich(vorher, p.G.Vertraege(a).Sum(v => v.BeitragRest), "der Beitrag für 1971 ist noch da");
        p.Bis(1972, 1, 5);
        var jetzt = p.G.Vertraege(a).Where(v => v.Von.Year < 1972).ToArray();
        Ist.Wahr(jetzt.Length > 0 && jetzt.Sum(v => v.BeitragRest) < jetzt.Sum(v => v.Beitrag), $"der für 1972 ist angebrochen: {jetzt.Sum(v => v.BeitragRest)} von {jetzt.Sum(v => v.Beitrag)}");
    }

    [Pruefung]
    public static void Bei_einer_Absage_kommt_auch_das_Geld_aus_dem_Vertrag_zurueck()       // RED3-C, Vermutung 1
    {
        var p = Neu(leute: 20);
        p.Bis(1970, 6, 1);
        int a = p.Dazu(Berufe.Arzt, 60000, zuege: "Mag Himalaya");
        (p.Ansehen[a], p.Ruhm[a]) = (4000, 3000);
        p.Bis(1971, 1, 10);
        int vorher = p.G.Vertraege(a).Sum(v => v.BeitragRest);
        var f = Plane(p, Fahrtart.Expedition, Everest, T(1971, 5, 1), 40, a);
        p.Bis(1971, 3, 20);     // bezahlt ist sie seit dem 2. März
        var kosten = p.G.Kosten(a, Everest, Fahrtart.Expedition, 1, f.Abreise, 40);
        int weg = kosten.Posten.Where(x => x.Was is Zahlgrund.Traeger or Zahlgrund.Reise or Zahlgrund.Genehmigung).Sum(x => x.Betrag);
        p.K.Fahrten.SageAb(f, Platzgrund.Abgesagt); p.K.Weiter(1);
        Etwa(vorher - weg, p.G.Vertraege(a).Sum(v => v.BeitragRest), .02, "nur Träger, Fracht und Genehmigung sind weg");
    }

    [Pruefung]
    public static void Nach_einer_Trennung_ist_der_Kredit_noch_ganz_da()       // RED3-C, C1
    {
        var p = Neu(leute: 10);
        int a = p.Dazu(Berufe.Buero, 3000), b = p.Dazu(Berufe.Buero, 3000);
        Ist.Wahr(p.G.NimmKredit(a, 1000, 5), "Kredit");
        p.K.Verteiler.Melde(new Getrennt(a, b)); p.K.Weiter(1);
        Ist.Gleich(1000, p.G.Haushalt(a).Kreditrest + p.G.Haushalt(b).Kreditrest, "beide zusammen schulden dasselbe");
        Ist.Gleich(500, p.G.Haushalt(b).Kreditrest, "jeder die Hälfte (P202)");
    }

    [Pruefung]
    public static void Studenten_verlieren_beim_Zuspaetkommen_nur_Tage_vom_Nebenjob()       // RED3-C, C2
    {
        var p = Neu(spieler: true, leute: 10);
        p.G.BeginneMit(p.Ich, Berufe.Lehrer, 5000);
        p.K.Bestand[p.Ich].Kletterer.Geburtstag = T(1943, 6, 1);
        p.G.BeginneMit(p.Ich, Berufe.Student, 5000);
        p.G.SetzeNebenjob(p.Ich, 5);
        p.Verspaetung = 5;
        var f = Plane(p, Fahrtart.Klettergarten, Eiger, T(1963, 2, 25), 4, p.Ich);
        Ist.Wahr(f.Rueckkehr is { Month: 3, Day: <= 4 }, "Rückkehr geplant am " + f.Rueckkehr);
        p.Bis(1963, 3, 11);
        // Die ersten Werktage im Monat sind Studientage, dort verdient er nichts
        Ist.Gleich(0, p.G.Buchungen(p.Ich).Where(b => b.Was == "Lohn" && b.Betrag < 0).Sum(b => b.Betrag), "kein Abzug für Studientage");
        // Vom 18. bis 22. März arbeitet er. Fehlt er davon Tage, kostet jeder ein Fünftel vom Nebenlohn
        p.Verspaetung = 3; var zu = 0; p.K.Verteiler.Hoere<Fehltage>("pruefung", m => zu = m.Tage); Plane(p, Fahrtart.Klettergarten, Eiger, T(1963, 3, 13), 3, p.Ich); p.Bis(1963, 3, 28);
        int voll = p.G.Buchungen(p.Ich).First(b => b.Was == "Lohn").Betrag; Ist.Wahr(zu > 0, "er kommt zu spät"); Ist.Gleich(-(int)Math.Round(zu * voll / 5.0), p.G.Buchungen(p.Ich).Where(b => b.Was == "Lohn" && b.Betrag < 0).Sum(b => b.Betrag), $"Abzug für {zu} Tage");
    }

    [Pruefung]
    public static void Eine_neue_Lebensart_gilt_ab_dem_naechsten_Monat()       // RED3-K, R14
    {
        var p = Neu(spieler: true, leute: 10);
        p.G.BeginneMit(p.Ich, Berufe.Arzt, 20000);
        p.Bis(1963, 2, 10);
        p.G.SetzeLebensart(p.Ich, Lebensart.Gut);
        Ist.Gleich(Lebensart.Normal, p.G.Haushalt(p.Ich).Lebensart, "in diesem Monat noch nicht");
        p.Bis(1963, 3, 2);
        Ist.Gleich(Lebensart.Gut, p.G.Haushalt(p.Ich).Lebensart, "im nächsten schon");
        int Essen(int monat) => -p.G.Buchungen(p.Ich).Where(b => b.Was == "Essen" && b.Tag == T(1963, monat, 1)).Sum(b => b.Betrag);
        p.Bis(1963, 4, 2);
        Ist.Gleich(2 * Essen(3), Essen(4), "der Februar kostet normal, der März gut");
    }

    [Pruefung]
    public static void Nach_einem_Jahr_Schulden_geht_es_nur_eine_Stufe_tiefer()       // RED3-K, R15
    {
        var p = Neu(leute: 10);
        int a = p.Dazu(Berufe.Arzt, 40000);
        Ist.Wahr(p.G.KaufeWohnung(a, Wohnung.Haus, 30000), "ein Haus auf Kredit");
        p.G.Kuendige(a); p.G.BeginneMit(a, Berufe.Hilfsarbeit, 0); p.G.Muss(a, 60000, Zahlgrund.Sonstiges);
        var gewechselt = new List<WohnungGewechselt>();
        p.K.Verteiler.Hoere<WohnungGewechselt>("pruefung", m => { if (m.Wer == a) gewechselt.Add(m); });
        p.Bis(1964, 2, 1);
        Ist.Wahr(gewechselt.Count == 1 && p.G.Haushalt(a).Wohnung == Wohnung.Gross, "vom Haus in die große Wohnung: " + p.G.Haushalt(a).Wohnung);
        // Ohne offene Raten bleibt ihm das Auto
        int b = p.Dazu(Berufe.Hilfsarbeit, 1000);
        Ist.Wahr(p.G.KaufeFahrzeug(b, Fahrzeug.Motorrad), "ein Motorrad");
        p.G.Muss(b, 20000, Zahlgrund.Sonstiges);
        p.Bis(1965, 4, 1);
        Ist.Gleich(Fahrzeug.Motorrad, p.G.Haushalt(b).Fahrzeug, "das Motorrad geht nur bei offenen Raten weg");
    }

    [Pruefung]
    public static void Der_Alpenverein_kostet_im_ersten_Jahr_nur_einmal()       // RED3-K, R16
    {
        var p = Neu(spieler: true, leute: 10);
        p.G.BeginneMit(p.Ich, Berufe.Arzt, 20000);
        p.Bis(1963, 5, 1);
        p.G.SetzeAlpenverein(p.Ich, true);
        int Mal() => p.G.Buchungen(p.Ich).Count(b => b.Was == "Versicherung");
        p.Bis(1964, 2, 1);
        Ist.Gleich(1, Mal(), "1963 einmal");
        p.Bis(1965, 2, 1);
        Ist.Gleich(2, Mal(), "1964 wieder");
    }

    [Pruefung]
    public static void Ins_Zelt_geht_es_nicht_wenn_der_Partner_voll_arbeitet()       // RED3-K, R17
    {
        var p = Neu(leute: 10);
        int allein = p.Dazu(Berufe.Teilzeit5, 3000), zuZweit = p.Dazu(Berufe.Teilzeit5, 3000, partner: true);
        Ist.Wahr(p.G.MieteWohnung(allein, Wohnung.Camping), "allein geht es");
        Ist.Wahr(!p.G.MieteWohnung(zuZweit, Wohnung.Camping), "mit einem Partner in voller Stelle nicht");
    }

    [Pruefung]
    public static void Eine_Stiftung_will_die_Route_wissen()       // RED3-K, R18
    {
        var p = Neu(spieler: true, leute: 10, land: "SWISS", ort: "Bern");
        p.G.BeginneMit(p.Ich, Berufe.Arzt, 60000);
        for (int i = 0; i < 10; i++) p.K.Bestand[p.Ich].Kletterer.Koennen[i] = 8;
        string schweiz = p.G.R.Geber.Single(g => g.Art == "stiftung" && g.Land == "Schweiz").Id;
        var f = Plane(p, Fahrtart.Expedition, Everest, T(1964, 4, 1), 40, p.Ich);
        Ist.Gleich("PlanNichtFertig", p.G.WasSagtDieStiftung(schweiz, f.Nr).ToString(), "ohne Route");
        p.K.Fahrten.SetzeZiel(f, Everest, "ROUTE_MOUNT_EVEREST_SOUTHEAST_RIDGE_SOUTH_COL");
        Ist.Gleich("Keins", p.G.WasSagtDieStiftung(schweiz, f.Nr).ToString(), "mit Route");
    }

    [Pruefung]
    public static void Beim_Film_bekommt_der_Kameramann_seinen_Tageslohn()       // RED3-K, R19
    {
        var p = Neu(leute: 20);
        int a = p.Dazu(Berufe.Arzt, 60000), b = p.Dazu(Berufe.Kamera, 60000);
        p.Ruhm[a] = 2500;
        var f = Plane(p, Fahrtart.Expedition, Everest, T(1963, 6, 1), 40, a, b);
        Ist.Wahr(p.G.VerkaufeVorab(a, f.Nr, Medium.Film) > 0, "der Film ist verkauft");
        var ohne = Neu(leute: 20);
        int a2 = ohne.Dazu(Berufe.Arzt, 60000), b2 = ohne.Dazu(Berufe.Kamera, 60000);
        Plane(ohne, Fahrtart.Expedition, Everest, T(1963, 6, 1), 40, a2, b2);
        p.Bis(1963, 7, 25); ohne.Bis(1963, 7, 25);
        Ist.Wahr(p.G.Konto(b) - ohne.G.Konto(b2) >= 40 * 50, $"rund 50 M am Tag, bekommen hat er {p.G.Konto(b) - ohne.G.Konto(b2)} mehr");
    }

    [Pruefung]
    public static void Erspartes_haengt_an_Alter_und_Land()       // RED3-K, R20
    {
        double Mittel(int alter, string land, string ort)
        {
            double s = 0;
            var p = Neu(leute: 10);
            for (int i = 0; i < 300; i++) { var k = Mensch(p.K.Kern, land, ort, alter); p.K.Bestand.Nimm(k); int w = k.Nummer; var (von, bis) = p.G.R.Erspartes(p.G.Beruf(w)); s += p.G.Konto(w) / ((von + bis) / 2.0); }
            return s / 300;
        }
        double jung = Mittel(19, "GERMAN", "München"), mitte = Mittel(30, "GERMAN", "München"), alt = Mittel(60, "GERMAN", "München"), nepal = Mittel(30, "NEPALESE", "Kathmandu");
        Etwa(.65, jung / mitte, .12, "mit 19 rund zwei Drittel"); Etwa(1.55, alt / mitte, .12, "mit 60 gut das Anderthalbfache");
        Ist.Wahr(nepal < mitte * .8, $"in Nepal weniger, {nepal:0.00} gegen {mitte:0.00}");
    }

    [Pruefung]
    public static void Auch_der_Baltoro_Kangri_ist_schon_bezahlt()       // RED3-K, R21
    {
        var k = Weltprobe.Neu(1000);
        var f = k.Fahrten.Alle.Single(x => k.Leute.Startexpedition(x.Nr) is { Stand: "antrag_laeuft" });
        var leute = f.Leute.ToArray(); var fehlt = new List<int>();
        k.Verteiler.Hoere<GeldFehlt>("pruefung", m => { if (m.Fahrt == f) fehlt.Add(m.Wer); });
        int gezahlt = 0; k.Verteiler.Hoere<FahrtBeginnt>("pruefung", m => { if (m.Fahrt == f) gezahlt = m.Fahrt.Leute.Count; });
        // Wer kein Geld hat, darf deshalb nicht herausfallen
        foreach (int w in leute) if (k.Geld.Konto(w) > 0) k.Geld.Zahle(w, k.Geld.Konto(w), Zahlgrund.Sonstiges);
        Weltprobe.Laufe(k, f.Abreise.AddDays(1));
        Ist.Wahr(fehlt.Count == 0 && gezahlt > 0, $"niemandem fehlt Geld, {gezahlt} fahren los");
    }
}
