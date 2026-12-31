using System.Globalization;
using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;

namespace MountainMaster.Tests.Karriere;

/// <summary>
/// Die gemeinsamen Prüfungen der ganzen Welt. Sie laufen immer mit allen echten Themen und gehören allen: Wird hier etwas rot, steht in der Meldung, welches Thema es am ehesten war.
/// </summary>
public static class WeltTests
{
    /// <summary>Rot ist alles darüber (Plan v5).</summary>
    private const double ZweiWochenHoechstens = 2;

    [Pruefung]
    public static void Welt_ohne_Spieler_laeuft_von_1963_bis_1965_und_nach_dem_Laden_genau_gleich_weiter()
    {
        var k = Weltprobe.Neu(1000);
        Ist.Gleich(1000, k.Bestand.AnzahlLebende, "Leute am Anfang");
        int gipfel = 0, tote = 0, geplatzt = 0, fahrten = 0;
        k.Verteiler.Hoere<Gipfel>("pruefung", _ => gipfel++);
        k.Verteiler.Hoere<Gestorben>("pruefung", _ => tote++);
        k.Verteiler.Hoere<FahrtBeginnt>("pruefung", _ => fahrten++);
        k.Verteiler.Hoere<FahrtGeplatzt>("pruefung", _ => geplatzt++);
        double s = Weltprobe.Laufe(k, new DateOnly(1964, 7, 15));        // mitten im Sommer speichern, wenn viele unterwegs sind
        bool Unterwegs() => k.Fahrten.Alle.Any(f => f.Stand == Fahrtstand.AmBerg) && k.Fahrten.Alle.Any(f => f.Stand == Fahrtstand.Hinreise);
        for (int i = 0; i < 30 && !Unterwegs(); i++) s += Weltprobe.Laufe(k, k.Heute.AddDays(1));      // an manchen Tagen reist gerade niemand an
        Ist.Wahr(Unterwegs(), "beim Speichern ist jemand unterwegs");
        var geladen = Weltprobe.NachDemLaden(k);
        Ist.Gleich(Weltprobe.Stand(k), Weltprobe.Stand(geladen), "gleich nach dem Laden");
        s += Weltprobe.Laufe(k, new DateOnly(1965, 12, 31));
        Weltprobe.Laufe(geladen, new DateOnly(1965, 12, 31));
        Ist.Gleich(Weltprobe.Stand(k), Weltprobe.Stand(geladen), "gleich nach anderthalb weiteren Jahren");
        Ist.Wahr(fahrten > 500 && gipfel > 200, $"es passiert etwas ({fahrten} Fahrten, {gipfel} mal ein Gipfel)");
        Ist.Wahr(tote is > 0 and < 150, $"Tote in drei Jahren: {tote}");
        Console.WriteLine(string.Create(CultureInfo.InvariantCulture, $"  Drei Jahre in {s:0.0} s: {fahrten} Fahrten, {geplatzt} geplatzt, {gipfel} mal ein Gipfel, {tote} Tote, {k.Bestand.AnzahlLebende} leben, {k.Ruhm.ChronikAnzahl} Einträge in der Chronik"));
    }

    [Pruefung]
    public static void Zwei_Wochen_mit_tausend_Leuten_dauern_hoechstens_zwei_Sekunden()
    {
        var k = Weltprobe.Neu(1000);
        var (ruhig, sommer, unterwegs, langsam) = Weltprobe.ZweiWochen(k, 1963);
        Console.WriteLine(string.Create(CultureInfo.InvariantCulture, $"  Ruhige Woche {ruhig * 1000:0} ms, Hochsommer {sommer * 1000:0} ms mit {unterwegs} Leuten unterwegs. Am längsten: {langsam}"));
        Ist.Wahr(ruhig + sommer <= ZweiWochenHoechstens, string.Create(CultureInfo.InvariantCulture, $"zwei Wochen dauern {ruhig + sommer:0.00} s, am längsten: {langsam}"));
    }

    [Pruefung]
    public static void Nach_fuenfzig_Jahren_ist_die_Welt_nicht_langsamer_und_der_Spielstand_waechst_nur_mit_Leuten_und_Chronik()
    {
        // Mit 400 statt 1.000 Leuten, sonst dauert sie über 20 Minuten. Wie schnell tausend Leute laufen, misst die Prüfung darüber
        var k = Weltprobe.Neu(400);
        var messung = new List<(int Jahr, double Zeit, int Groesse, int Leute, int Chronik, double JeStueck)>();
        foreach (int jahr in new[] { 1963, 1973, 1993, 2013 })
        {
            var (a, b, _, langsam) = Weltprobe.ZweiWochen(k, jahr);
            Console.WriteLine($"  {jahr} am längsten: {langsam}");
            Weltprobe.Laufe(k, new DateOnly(jahr + 1, 1, 1));
            // Zum World Mode gehört auch die Kartei, in der die Leute mit Namen und Können stehen
            int groesse = k.Kern.Speicherstand().Stand.ToJsonString().Length;
            messung.Add((jahr, a + b, groesse, k.Bestand.Anzahl, k.Ruhm.ChronikAnzahl, groesse / (double)(k.Bestand.Anzahl + k.Ruhm.ChronikAnzahl)));
        }
        string zeilen = string.Join("\n", messung.Select(m => string.Create(CultureInfo.InvariantCulture, $"  Ende {m.Jahr}: zwei Wochen {m.Zeit * 1000:0} ms, Spielstand {m.Groesse / 1e6:0.00} MB, {m.Leute} Leute je, {m.Chronik} in der Chronik, {m.JeStueck:0} Byte je Stück")));
        Console.WriteLine(zeilen);
        var (erst, letzt) = (messung[0], messung[^1]);
        Ist.Wahr(letzt.Zeit <= ZweiWochenHoechstens, "nach fünfzig Jahren zu langsam\n" + zeilen);
        // Unter 0,2 Sekunden schwankt die Messung mehr, als sie sagt
        Ist.Wahr(letzt.Zeit <= Math.Max(.2, erst.Zeit * 1.5), "nach fünfzig Jahren langsamer als am Anfang\n" + zeilen);
        Ist.Wahr(letzt.JeStueck <= erst.JeStueck * 1.1, "der Spielstand wächst schneller als Leute und Chronik\n" + zeilen);
    }

    [Pruefung]
    public static void Welt_geht_nicht_staendig_alle_durch()
    {
        var k = Weltprobe.Neu(300);
        long vorher = k.Bestand.Durchgaenge;
        Weltprobe.Laufe(k, new DateOnly(1965, 1, 1));
        long mal = k.Bestand.Durchgaenge - vorher;
        Ist.Wahr(mal <= 24, $"in zwei Jahren wurde {mal} mal die ganze Liste der Leute durchgegangen, höchstens einmal im Monat ist in Ordnung (P343)");
    }

    [Pruefung]
    public static void Fragen_aendert_nichts()
    {
        var still = Weltprobe.Neu(200);
        var gefragt = Weltprobe.Neu(200);
        for (int monat = 0; monat < 18; monat++)
        {
            var bis = still.Heute.AddMonths(1);
            Weltprobe.Laufe(still, bis);
            Weltprobe.Laufe(gefragt, bis);
            FrageAlles(gefragt);
        }
        Ist.Gleich(Weltprobe.Stand(still), Weltprobe.Stand(gefragt), "wer viel nachschaut, bekommt dieselbe Welt");
    }

    /// <summary>Stellt jede Frage der Anschlüsse. Kommt eine dazu, gehört sie hier hinein.</summary>
    internal static void FrageAlles(Karrierewelt k)
    {
        const string everest = "OBJ_HIMALAYA_KHUMBU_MAHALANGUR_HIMAL_MOUNT_EVEREST";
        var (heute, spaeter) = (k.Heute, k.Heute.AddDays(40));
        _ = (k.Zeit.GuteMonate(everest), k.Zeit.Bergtage(everest, Fahrtart.Expedition), k.Zeit.WerIstAm(everest), k.Ruhm.SchonGeschafft(everest), k.Ruhm.ChronikAm(everest), k.Expeditionen.Genehmigung(everest, spaeter, 6), k.Fern.HatBlatt(everest), k.Fern.Routen(everest), k.Fern.SeileBis("massiv_01_everest"), k.Fern.Bestzeit(""), k.Fern.SeitenNachSicht(everest), k.Fern.SeiteVon(everest, "ROUTE_MOUNT_EVEREST_SOUTHEAST_RIDGE_SOUTH_COL"), k.Fern.SiehtSeite(everest, "ROUTE_MOUNT_EVEREST_SOUTHEAST_RIDGE_SOUTH_COL", "sued"), k.Fern.Packt(everest, "ROUTE_MOUNT_EVEREST_SOUTHEAST_RIDGE_SOUTH_COL", 5, 5, spaeter));
        _ = (k.Zeit.Monatswerte(everest), k.Zeit.Anmarsch(everest, heute.Year, true), k.Zeit.Weiterreise(everest, everest, heute), k.Zeit.Sicherheit(everest, spaeter), k.Zeit.Freigepaeck(Reiseart.Bahn, 32), k.Zeit.InDerNaehe());
        foreach (var f in k.Fahrten.Alle) _ = (k.Expeditionen.DarfLos(f.Nr), k.Zeit.Entfuehrt(f.Nr));
        _ = (k.Geld.AlleGeber(heute.Year), k.Geld.Geberkasse("verein_01"));
        _ = (k.Ruhm.TourenAm(everest), k.Ruhm.Begehungen(everest, ""), k.Ruhm.ToteAm(everest), k.Ruhm.NochOffen(everest), k.Ruhm.HallOfFame, k.Ruhm.Rueckblick(k.Bestand.Lebende[0].Nummer), k.Ruhm.Nachfolger, k.Ruhm.Zeitung, k.Ruhm.NewsUeber(everest), k.Ruhm.Post, k.Ruhm.Routenname(everest, ""));
        foreach (var f in k.Fahrten.Alle) _ = (k.Geld.WasSagtDieStiftung("stiftung_06", f.Nr), k.Geld.Bietet(f.Leiter, f.Nr, Medium.Buch), k.Geld.Rechte(f.Nr), k.Geld.DarfVermarkten(f.Leute[^1], f.Nr, Vermarktung.Buch), k.Geld.VerhandeltRechte(f.Nr, f.Leute[^1], false, false));
        var leute = k.Bestand.Lebende;
        for (int i = 0; i < leute.Count; i++)
        {
            int w = leute[i].Nummer, x = leute[(i + 1) % leute.Count].Nummer;
            foreach (var f in Enum.GetValues<Faehigkeit>()) _ = (k.Leute.Koennen(w, f), k.Leute.FehltForm(w, f));
            _ = (k.Leute.Rolle(w), k.Leute.Stelle(w), k.Leute.Berufsvorgabe(w), k.Leute.StandAmAnfang(w), k.Leute.Vorgeschichte(w), k.Leute.PartnerAmAnfang(w), k.Leute.MentorenAmAnfang(w), k.Leute.HoertNichtAuf(w), k.Leute.Elternteil(w), k.Leute.KoerperFuerTour(w), k.Leute.KoerperAmBerg(w));
            _ = (k.Leute.Verfassung(w), k.Leute.Trauer(w), k.Leute.Dauerschaeden(w), k.Leute.HatteSchlaganfall(w), k.Leute.Eingeuebt(w, ""), k.Leute.Wohnland(w), k.Leute.WohntDortSeit(w), k.Leute.Umzug(w, k.Leute.Wohnorte[i % k.Leute.Wohnorte.Count]), k.Leute.NimmtFrauMit(w, x, true), k.Leute.WillFrauenexpedition(w), k.Leute.Kind(w, 1));
            _ = (k.Leute.KrankBis(w), k.Leute.KannKlettern(w), k.Zeit.Reise(w, everest, spaeter), k.Zeit.Reisearten(w, everest, spaeter), k.Zeit.Fracht(w, everest, spaeter, true), k.Zeit.IstHausberg(w, everest), k.Zeit.Hausberge(w), k.Zeit.WohnenNah(w, x));
            _ = (k.Beziehungen.Vertrauen(w, x), k.Beziehungen.Sympathie(w, x), k.Beziehungen.Kennt(w, x), k.Beziehungen.Bekannte(w), k.Beziehungen.HatPartner(w), k.Beziehungen.Kinder(w), k.Beziehungen.WasSagtDieFamilie(w, everest, heute, spaeter), k.Beziehungen.Mentor(w));
            _ = (k.Beziehungen.WieStehen(w, x), k.Beziehungen.Freunde(w), k.Beziehungen.Rivalen(w), k.Beziehungen.Ruf(w), k.Beziehungen.KenntRuf(w, x), k.Beziehungen.Schaetzt(w, x, Faehigkeit.Fels), k.Beziehungen.KenntZuege(w, x), k.Beziehungen.InWorten(w, x), k.Beziehungen.Mentoren(w), k.Beziehungen.Schuetzlinge(w));
            _ = (k.Beziehungen.Stand(w), k.Beziehungen.PartnerNummer(w), k.Beziehungen.Partnerarbeit(w), k.Beziehungen.KontoBei(w), k.Beziehungen.BleibtZuhause(w), k.Beziehungen.KinderVon(w), k.Beziehungen.Babypause(w), k.Beziehungen.ZiehtMit(w, k.Leute.Wohnorte[i % k.Leute.Wohnorte.Count]), k.Beziehungen.GeldGrenze(w, true));
            _ = (k.Beziehungen.HaeltFuerMoeglich(w, x, Wagnis.OhneFlasche, 8800), k.Beziehungen.WuerdeMentor(w, x), k.Beziehungen.WuerdeTricksen(w, Trick.PlanVerheimlichen, x, true), k.Beziehungen.Partner, k.Beziehungen.Tagebuch, k.Beziehungen.OffenFuer);
            _ = (k.Planung.Bedeutung(w), k.Planung.Lebenstraum(w), k.Planung.Ziele(w), k.Planung.KaemeMit(w, x, everest, heute, spaeter));
            _ = (k.Planung.Zielstaende(w), k.Planung.Traumvorschlaege(w), k.Planung.WieWichtig(w, everest), k.Planung.Jahresplan(w), k.Planung.Auskunft(w, everest, "", spaeter), k.Planung.Routen(w, everest), k.Planung.Merkliste(w), k.Planung.WillUmziehen(w), k.Planung.Zurueckgelegt(w), k.Planung.WasDenktEr(w, Kopfblock.OhneFlasche, 8800));
            if (i % 20 == 0) _ = (k.Planung.Vorschlaege(w), k.Planung.WerKaemeMit(w, everest, "", heute, spaeter), k.Planung.Wochenendziele(w), k.Planung.VerlangtAlsPro(w, everest, "", heute, spaeter), k.Planung.NochEinVersuch(w, everest, "", 30, 8, 10));
            _ = (k.Expeditionen.Verein(w), k.Expeditionen.Organisiert(w), k.Expeditionen.Eingelagert(w, everest));
            _ = (k.Geld.Beruf(w), k.Geld.Arbeitet(w, heute), k.Geld.Lohn(w), k.Geld.Konto(w), k.Geld.Ueberschuss(w), k.Geld.Urlaub(w, heute, spaeter), k.Geld.Hat(w, "seil"), k.Geld.FehlendeAusruestung(w, everest, Fahrtart.Expedition));
            _ = (k.Geld.Urlaubsrest(w, heute.Year), k.Geld.DarfBeruf(w, "MOUNTAIN_GUIDE"), k.Geld.Rat(w), k.Geld.Fuehrt(w, heute), k.Geld.Klettergeld(w), k.Geld.Buchungen(w), k.Geld.Haushalt(w), k.Geld.Kreditrahmen(w), k.Geld.TrautSichKredit(w, true),
                k.Geld.FehltAmLeben(w, new[] { "stolz" }, 60), k.Geld.KannKaufen(w), k.Geld.Versicherung(w, everest, 6, false, false, spaeter));
            _ = (k.Geld.Ausruestung(w), k.Geld.Markt(w), k.Geld.Bestellbar(w, true), k.Geld.Braucht(w, everest, "", Fahrtart.Expedition), k.Geld.FuerDenBerg(w), k.Geld.GibtBild(everest, "nord"), k.Geld.HatBild(w, everest, "nord"), k.Geld.HatBuch(w, everest),
                k.Geld.FragtNachBild(w, x, everest, "nord"), k.Geld.Kosten(w, everest, Fahrtart.Expedition, 4, spaeter, 60), k.Geld.KannBezahlen(w, everest, Fahrtart.Expedition, 4, spaeter, 60));
            _ = (k.Geld.Vertraege(w), k.Geld.VereinNimmt("verein_01", w, true), k.Geld.Passt(w, Foerderziel.Hoehe), k.Geld.Trifft(everest, "", Fahrtart.Expedition, new[] { w, x }), k.Geld.Unterschreibt(w, Geberart.Firma), k.Geld.VeroeffentlichtTrotzdem(w, x, true, true));
            _ = (k.Ruhm.Ansehen(w), k.Ruhm.Ruhm(w), k.Ruhm.Lebenswerk(w), k.Ruhm.Stand(w), k.Ruhm.ChronikVon(w), k.Ruhm.Bekannt(w), k.Ruhm.Gehoer(w), k.Ruhm.Leistungen(w), k.Ruhm.Sammlungen(w), k.Ruhm.TourenVon(w), k.Ruhm.NachIhmBenannt(w));
            _ = (k.Ruhm.Einstellung(w), k.Ruhm.Lust(w), k.Ruhm.ZielInHalbrente(w), k.Ruhm.Ehrung(w), k.Ruhm.NameImMonat(w), k.Ruhm.Vermarktungswege(w), k.Ruhm.Vermarktungsarbeiten(w), k.Ruhm.Buecher(w), k.Ruhm.Lesungen(w), k.Ruhm.AbendeFrei(w), k.Geld.Medienvertraege(w), k.Geld.BietetDanach(w, 300, Medium.Buch));
        }
    }

    [Pruefung]
    public static void Beim_Spielen_wird_keine_Datei_angefasst()
    {
        var k = Weltprobe.Neu(200);
        var (gelesen, geschrieben) = (Dateizugriff.Gelesen, Dateizugriff.Geschrieben);
        Weltprobe.Laufe(k, new DateOnly(1964, 1, 1));
        Ist.Gleich((gelesen, geschrieben), (Dateizugriff.Gelesen, Dateizugriff.Geschrieben), "Zugriffe auf Dateien");
    }

    [Pruefung]
    public static void Niemand_ist_auf_zwei_Fahrten_zugleich_und_Tote_fahren_nicht()
    {
        var k = Weltprobe.Neu(400);
        while (k.Heute < new DateOnly(1965, 1, 1))
        {
            k.Weiter(13);
            var je = new Dictionary<int, List<Fahrt>>();
            foreach (var f in k.Fahrten.Alle)
            {
                Ist.Wahr(f.Leute.Contains(f.Leiter), "der Leiter ist dabei");
                foreach (int w in f.Leute.Except(Fix11.Innen.Feld<IEnumerable<int>>(f, "Geblieben")))       // wer nach der Tour dort blieb, ist für die nächste frei (P226)
                {
                    if (f.Stand == Fahrtstand.Geplant) Ist.Wahr(k.Bestand.Lebt(w), $"ein Toter steht auf einer geplanten Fahrt am {k.Heute}");
                    if (f.Geblieben.Contains(w)) continue;          // Er blieb nach dem Berg dort, die Heimreise machen nur die anderen (P226)
                    if (!je.TryGetValue(w, out var l)) je[w] = l = new();
                    l.Add(f);
                }
            }
            foreach (var (w, l) in je)
            {
                Ist.Wahr(l.Count(f => f.Laeuft) <= 1, $"{w} ist zweimal unterwegs");
                Ist.Folge(l.Select(f => f.Nr).Order().ToList(), k.Fahrten.Von(w).Select(f => f.Nr).Order().ToList(), "das Verzeichnis je Person stimmt");
            }
        }
    }
}
