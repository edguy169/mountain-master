using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Beispiel;
using MountainMaster.Kern.Karriere.Platzhalter;

namespace MountainMaster.Tests.Karriere;

/// <summary>Das Gerüst des World Mode für sich, immer mit Platzhaltern, damit es grün bleibt, während die Themen gebaut werden.</summary>
public static class GeruestTests
{
    private static readonly Themenwahl Platz = Themenwahl.NurPlatzhalter;
    private const string Eiger = "OBJ_ALPS_BERNESE_ALPS_EIGER", Everest = "OBJ_HIMALAYA_KHUMBU_MAHALANGUR_HIMAL_MOUNT_EVEREST";

    /// <summary>Ein Thema, das nur tut, was die Prüfung sagt.</summary>
    private sealed class Probethema(Action<Probethema> verbinde, int version = 1) : Thema
    {
        public override string Kennung => "probe";
        public override int Version => version;
        public Karrierewelt Welt => K;
        public int Nachgetragen;
        public string Inhalt = "";
        protected override void Verbinde() => verbinde(this);
        protected override void Nachtragen() => Nachgetragen++;
        protected override void Schreibe(JsonObject teil) => teil["inhalt"] = Inhalt;
        protected override void Lies(JsonObject teil) => Inhalt = teil["inhalt"]!.GetValue<string>();
        protected override JsonObject Hebe(JsonObject teil, int von) { teil["inhalt"] = teil["inhalt"]!.GetValue<string>() + "+" + (von + 1); return teil; }
        public void Tue(string art, Action<Vormerkung> tun) => Faellig(art, tun);
        public void Hoere<T>(Action<T> tun) where T : Meldung => Auf(tun);
        public double Wurf() => Wuerfel.Random();
        public double Feste(string anlass, int wer) => Fest(anlass, wer);
    }

    private static (Karrierewelt K, Probethema P) MitProbe(Action<Probethema> verbinde, bool spieler = false, int leute = 160)
    {
        Probethema? p = null;
        var k = Weltprobe.Neu(leute, 1, Platz.Und(() => p = new Probethema(verbinde)), spieler);
        return (k, p!);
    }

    private sealed class SpielerSeiten : SeitenPlatzhalter { public bool Fragt = true, Spielt = true; public override bool FragtSpieler => Fragt; public override bool SpieltAmBerg => Spielt; }

    // ---- Jahreszeiten (P246) -----------------------------------------------------------------------------------------------------

    [Pruefung]
    public static void Jahreszeiten_wie_in_der_Probe()
    {
        var j = KletterHilfe.Kern.Karriereregeln.Jahreszeiten;
        // Dieselben neun echten Winter wie in verfahren/spiel/jahreszeit_probe.py
        foreach (var (name, breite, tag, soll) in new[] { ("Everest", 27.99, "1980-02-17", true), ("Dhaulagiri, zu früh", 28.70, "1982-12-13", false), ("Dhaulagiri", 28.70, "1985-01-21", true), ("Eiger", 46.58, "1961-03-12", true),
            ("Lhotse", 27.96, "1988-12-31", true), ("Broad Peak", 35.81, "2013-03-05", true), ("K2", 35.88, "2021-01-16", true), ("Fitz Roy", -49.27, "1985-07-27", true), ("Huascarán", -9.12, "1970-07-10", false) })
        {
            var t = DateOnly.ParseExact(tag, "yyyy-MM-dd");
            Ist.Gleich(soll, j.Winterbegehung(breite, t), name);
            Ist.Gleich(KletterHilfe.Kern.Wertregeln.IstWinter(t, breite), j.Winterbegehung(breite, t), name + " wie bei der Wertung am Berg");
        }
        Ist.Gleich((Jahreszeit?)Jahreszeit.Winter, j.Am(28, new DateOnly(1982, 12, 1)), "Genehmigung in Nepal, Winter ab 1. Dezember");
        Ist.Gleich((Jahreszeit?)Jahreszeit.Sommer, j.Am(-49, new DateOnly(1982, 12, 1)), "Patagonien im Dezember");
        Ist.Gleich(null, j.Am(-9, new DateOnly(1982, 12, 1)), "Tropen");
    }

    [Pruefung]
    public static void Laender_Berufe_und_Berge_passen_zu_den_Daten()
    {
        var r = KletterHilfe.Kern.Karriereregeln;
        var lohn = KletterHilfe.Kern.Daten!["lohn_und_leben"].GetProperty("laender");
        foreach (string l in KletterHilfe.Kern.Anlage.Laender) Ist.Wahr(lohn.TryGetProperty(r.LandDeutsch(l), out _), "kein Lohn für " + l);
        foreach (var f in r.Figuren.Values) _ = r.Beruf(f.GetProperty("job_id").GetString()!);
        Ist.Gleich(149, r.Figuren.Count, "vorgefertigte Figuren");
        Ist.Gleich(8849.0, r.Berge[Everest].Hoehe, "Everest");
        Ist.Wahr(r.Berge.In("Nepal").Contains(r.Berge[Everest]) && r.Berge.In("China").Contains(r.Berge[Everest]), "ein Berg auf der Grenze zählt zu beiden Ländern");
        Ist.Wahr(r.Berge.Finde(Eiger) is not null, "Eiger");
        var teacher = r.Beruf("TEACHER");
        Ist.Gleich((2, .5), (teacher.FreieTage, teacher.Abend), "Lehrer, zwei freie Tage, der Abend zählt halb (P77)");
    }

    // ---- Vormerkliste -----------------------------------------------------------------------------------------------------------

    [Pruefung]
    public static void Vorgemerktes_kommt_am_richtigen_Tag_in_der_richtigen_Reihenfolge()
    {
        var log = new List<string>();
        var (k, p) = MitProbe(p => p.Tue("probe/a", v => log.Add($"{p.Welt.Heute:MM-dd} {v.Angabe}")));
        var l = k.Vormerkliste;
        l.Merke(new DateOnly(1963, 1, 5), "probe/a", angabe: "zweitens spaeter vorgemerkt");
        l.Merke(new DateOnly(1963, 1, 3), "probe/a", angabe: "frueher");
        long weg = l.Merke(new DateOnly(1963, 1, 5), "probe/a", angabe: "gestrichen");
        l.Merke(new DateOnly(1963, 1, 5), "probe/a", angabe: "danach");
        Ist.Wahr(l.Streiche(weg) && !l.Streiche(weg), "streichen geht genau einmal");
        k.Weiter(3);
        Ist.Folge(new[] { "01-03 frueher" }, log, "bis zum 4. Januar");
        k.Weiter(10);
        Ist.Folge(new[] { "01-03 frueher", "01-05 zweitens spaeter vorgemerkt", "01-05 danach" }, log, "in der Reihenfolge des Vormerkens");
        Ist.Wirft<ArgumentException>(() => l.Merke(k.Heute.AddDays(-1), "probe/a"), "gestern geht nicht");
        Ist.Wirft<ArgumentException>(() => l.Merke(k.Heute, "probe/fremd"), "ohne dass jemand weiß, was zu tun ist, geht es nicht");
        Ist.Wirft<ArgumentException>(() => MitProbe(p => p.Tue("geld/lohn", _ => { })), "niemand merkt unter fremdem Namen vor");
    }

    [Pruefung]
    public static void Heute_Vorgemerktes_geht_nicht_verloren_und_Tote_fallen_weg()
    {
        var log = new List<string>();
        var (k, _) = MitProbe(p => p.Tue("probe/a", v =>
        {
            log.Add($"{p.Welt.Heute:MM-dd} {v.Angabe}");
            if (v.Angabe == "kette") p.Welt.Vormerkliste.Merke(p.Welt.Heute, "probe/a", angabe: "noch heute");
        }));
        k.Vormerkliste.Merke(k.Heute, "probe/a", angabe: "am Morgen dazugelegt");
        k.Vormerkliste.Merke(k.Heute.AddDays(2), "probe/a", angabe: "kette");
        int a = k.Bestand.Lebende[0].Nummer;
        k.Vormerkliste.Merke(k.Heute.AddDays(3), "probe/a", a, angabe: "fuer einen Toten");
        k.Vormerkliste.Merke(k.Heute.AddDays(3), "probe/a", a, angabe: "trotzdem", auchTot: true);
        k.Leute.Stirbt(a, Todesart.Unfall);
        k.Weiter(5);
        Ist.Folge(new[] { "01-01 am Morgen dazugelegt", "01-03 kette", "01-03 noch heute", "01-04 trotzdem" }, log, "Ablauf");
    }

    [Pruefung]
    public static void Ein_Kreis_aus_Vormerkungen_wird_gemeldet_statt_ewig_zu_laufen()
    {
        var (k, _) = MitProbe(p => p.Tue("probe/a", _ => p.Welt.Vormerkliste.Merke(p.Welt.Heute, "probe/a")));
        k.Vormerkliste.Merke(k.Heute.AddDays(1), "probe/a");
        var e = Ist.Wirft<InvalidOperationException>(() => k.Weiter(2), "endlos am selben Tag");
        Ist.Enthaelt(e.Message, "probe/a", "der Schuldige steht dabei");
    }

    // ---- Meldungen --------------------------------------------------------------------------------------------------------------

    private sealed record Eins(int Nr) : Meldung;
    private sealed record Zwei(int Nr) : Meldung;

    [Pruefung]
    public static void Meldungen_kommen_der_Reihe_nach_und_erst_nach_dem_laufenden_Schritt()
    {
        var log = new List<string>();
        var (k, _) = MitProbe(p =>
        {
            p.Hoere<Eins>(m => { log.Add("eins " + m.Nr); if (m.Nr == 1) { p.Welt.Verteiler.Melde(new Zwei(1)); log.Add("eins fertig"); } });
            p.Hoere<Zwei>(m => log.Add($"zwei {m.Nr} am {m.Tag:MM-dd}"));
            p.Hoere<Meldung>(m => { if (m is Eins or Zwei) log.Add("alle " + m.GetType().Name); });
        });
        k.Verteiler.Schritt(() => { k.Verteiler.Melde(new Eins(1)); k.Verteiler.Melde(new Eins(2)); log.Add("Schritt fertig"); });
        Ist.Folge(new[] { "Schritt fertig", "eins 1", "eins fertig", "alle Eins", "eins 2", "alle Eins", "zwei 1 am 01-01", "alle Zwei" }, log, "Reihenfolge");
    }

    [Pruefung]
    public static void Geburtstage_Monate_und_Jahre_kommen_zur_richtigen_Zeit()
    {
        var geburtstage = new Dictionary<int, int>(); var monate = new List<string>(); var jahre = new List<int>();
        var (k, _) = MitProbe(p =>
        {
            p.Hoere<Geburtstag>(m => { geburtstage[m.Wer] = geburtstage.GetValueOrDefault(m.Wer) + 1; Ist.Gleich(p.Welt.Bestand.Alter(m.Wer), m.Alter, "Alter am Geburtstag"); });
            p.Hoere<MonatVorbei>(m => monate.Add($"{m.Tag:yyyy-MM-dd} {m.Jahr}-{m.Monat}"));
            p.Hoere<JahrBeginnt>(m => jahre.Add(m.Jahr));
        });
        var alle = k.Bestand.Lebende.Select(p => p.Nummer).ToList();
        k.BisZu(new DateOnly(1965, 1, 1));
        foreach (int w in alle.Where(k.Bestand.Lebt)) Ist.Gleich(k.Bestand[w].Kletterer.Geburtstag is { Month: 1, Day: 1 } ? 3 : 2, geburtstage.GetValueOrDefault(w), "Geburtstage in zwei Jahren von " + k.Bestand[w].Name);
        Ist.Gleich(24, monate.Count, "Monate"); Ist.Gleich("1963-02-01 1963-1", monate[0], "der erste"); Ist.Gleich("1965-01-01 1964-12", monate[^1], "der letzte");
        Ist.Folge(new[] { 1964, 1965 }, jahre, "Jahre");
        Ist.Gleich(new DateOnly(1965, 3, 1), Bestand.NaechsterGeburtstag(new DateOnly(1940, 2, 29), new DateOnly(1965, 1, 1)), "29. Februar ohne Schaltjahr");
        Ist.Gleich(new DateOnly(1964, 2, 29), Bestand.NaechsterGeburtstag(new DateOnly(1940, 2, 29), new DateOnly(1964, 1, 1)), "29. Februar im Schaltjahr");
    }

    [Pruefung]
    public static void Wer_neu_kommt_ist_schon_ueberall_angelegt_wenn_es_gemeldet_wird()
    {
        int neu = 0;
        var (k, _) = MitProbe(p => p.Hoere<PersonDazu>(m => { neu++; _ = (p.Welt.Geld.Beruf(m.Wer), p.Welt.Ruhm.Ansehen(m.Wer)); }));
        Ist.Gleich(0, neu, "beim Bauen der Welt kommt keine Meldung");
        k.Bestand.Nimm(Weltprobe.Spieler(k.Kern));
        Ist.Gleich(1, neu, "danach schon");
        Ist.Wirft<ArgumentException>(() => k.Bestand.Nimm(new Kletterer { Nummer = 77777 }), "wer nicht in der Kartei steht, kommt nicht hinein");
    }

    // ---- Der Tag des Spielers (P77) ---------------------------------------------------------------------------------------------

    private static LeutePlatzhalter Leute(Karrierewelt k) => (LeutePlatzhalter)k.Leute;

    [Pruefung]
    public static void Freie_Tage_zaehlen_voll_geteilte_halb_und_Abende_nach_dem_Beruf()
    {
        var k = Weltprobe.Neu(160, 1, Platz.Statt("geld", () => new Lehrergeld()), mitSpieler: true);
        int ich = k.Spieler;
        var ausdauer = new Tat("training", "endurance"); var fels = new Tat("training", "rock_climbing");
        foreach (var t in Enum.GetValues<DayOfWeek>()) k.Kalender.SetzeWochentag(t, new Tagesplan(ausdauer));
        k.Kalender.SetzeWochentag(DayOfWeek.Sunday, new Tagesplan(ausdauer, fels));
        // Der 1. Januar 1963 ist ein Dienstag. Eine Woche hat fünf Abende, einen ganzen und einen geteilten Tag
        k.Weiter(7);
        Ist.Gleich(5 * .5 + 1 + .5, Leute(k).Trainingstage(ich, Faehigkeit.Ausdauer), "Ausdauer in einer Woche als Lehrer");
        Ist.Gleich(.5, Leute(k).Trainingstage(ich, Faehigkeit.Fels), "Fels am halben Sonntag");
        // Ein einzelner Tag anders, danach gilt wieder der Wochenplan
        k.Kalender.SetzeTag(k.Heute, new Tagesplan(fels));
        k.Weiter(2);
        Ist.Gleich(1.0, Leute(k).Trainingstage(ich, Faehigkeit.Fels), "ein Abend Fels dazu");
        Ist.Gleich(4 + .5, Leute(k).Trainingstage(ich, Faehigkeit.Ausdauer), "am Tag danach wieder Ausdauer");
        Ist.Wahr(!k.Kalender.Einzeln(k.Heute.AddDays(-2)), "der vergangene Tag ist aufgeräumt");
        Ist.Wirft<ArgumentException>(() => k.Kalender.SetzeWochentag(DayOfWeek.Monday, new Tagesplan(new Tat("zaubern"))), "was niemand anbietet, geht nicht");
        Ist.Wirft<ArgumentException>(() => k.Kalender.SetzeTag(k.Heute.AddDays(-1), new Tagesplan(fels)), "gestern lässt sich nicht mehr ändern");
        // Im Urlaub ist jeder Tag frei
        double vorher = Leute(k).Trainingstage(ich, Faehigkeit.Ausdauer);
        k.Geld.NimmFrei(ich, k.Heute, k.Heute.AddDays(1));
        k.Weiter(2);
        Ist.Gleich(vorher + 2, Leute(k).Trainingstage(ich, Faehigkeit.Ausdauer), "zwei ganze Tage im Urlaub");
    }

    private sealed class Lehrergeld : GeldPlatzhalter { public override string Beruf(int wer) => "TEACHER"; }

    [Pruefung]
    public static void Vorspulen_haelt_an_Terminen_und_was_abgeschaltet_ist_stoert_nicht()
    {
        var k = Weltprobe.Neu(160, 1, Platz.Statt("planung", () => new NiemandPlant()), mitSpieler: true);
        var text = TextRef.Von("karriere_planung.antwort_ja");
        k.Kalender.Trage(new DateOnly(1963, 1, 10), "probe", text);
        long weg = k.Kalender.Trage(new DateOnly(1963, 1, 12), "probe", text);
        k.Kalender.Trage(new DateOnly(1963, 1, 20), "probe", text);
        Ist.Wahr(k.Kalender.Streiche(weg), "Termin gestrichen");
        var v = k.Weiter(31);
        Ist.Gleich(new DateOnly(1963, 1, 10), v.Bis, "hält am Termin"); Ist.Gleich(Anhaltegrund.Termin, v.Halte.Single().Grund, "wegen des Termins");
        v = k.Weiter(31);
        Ist.Gleich(new DateOnly(1963, 1, 20), v.Bis, "der gestrichene hält nicht mehr");
        k.Leute.Verletze(k.Spieler, new DateOnly(1963, 2, 5), 2);
        v = k.BisZu(new DateOnly(1963, 2, 20));
        Ist.Gleich((new DateOnly(1963, 2, 5), Anhaltegrund.VerletzungVerheilt), (v.Bis, v.Halte.Single().Grund), "wieder gesund");
        k.Kalender.SetzeHalt(Anhaltegrund.VerletzungVerheilt, false);
        k.Leute.Verletze(k.Spieler, new DateOnly(1963, 2, 25), 2);
        v = k.BisZu(new DateOnly(1963, 3, 20));
        Ist.Gleich(new DateOnly(1963, 3, 20), v.Bis, "abgeschaltet hält es nicht mehr"); Ist.Gleich(0, v.Halte.Count, "ohne Grund am Ziel");
        Ist.Wirft<ArgumentException>(() => k.Kalender.SetzeHalt(Anhaltegrund.Termin, false), "Termine lassen sich nicht abschalten (P77)");
        Ist.Wahr(k.Geld.Zahle(k.Spieler, k.Geld.Konto(k.Spieler), Zahlgrund.Reise), "alles ausgegeben");
        Ist.Gleich(Anhaltegrund.GeldAus, k.Weiter(5).Halte.Single().Grund, "Geld aus");
        Ist.Wahr(!k.Geld.Zahle(k.Spieler, 1_000_000, Zahlgrund.Reise), "mehr als da ist, geht nicht");
    }

    private sealed class NiemandPlant : PlanungPlatzhalter { protected override void Kommt(Mensch p) { base.Kommt(p); } public override Zusage KaemeMit(int wer, int fragt, string ziel, DateOnly von, DateOnly bis) => new(false, Neingrund.KeineZeit); }

    [Pruefung]
    public static void Fragen_warten_bis_zur_Frist_und_danach_gilt_die_Antwort_ohne_Antwort()
    {
        var antworten = new List<string>();
        var themen = Platz.Statt("seiten", () => new SpielerSeiten()).Und(() => new Probethema(p => p.Welt.Fragen.BeiAntwort("probe/frage", (f, wahl) => antworten.Add($"{p.Welt.Heute:MM-dd} {f.Zahl} {wahl}"))));
        var k = Weltprobe.Neu(160, 1, themen, mitSpieler: true);
        var ja = TextRef.Von("karriere_planung.antwort_ja"); var nein = TextRef.Von("karriere_planung.antwort_nein");
        Karrierefrage Stelle(int zahl, int tage) => k.Fragen.Stelle("probe/frage", ja, new[] { ja, nein }, 0, 1, k.Heute.AddDays(tage), zahl: zahl);
        var f = Stelle(1, 5);
        Ist.Gleich((k.Heute, Anhaltegrund.Frage), (k.Weiter(1).Bis, Anhaltegrund.Frage), "hält noch am selben Tag an");
        var v = k.Weiter(20);
        Ist.Gleich(new DateOnly(1963, 1, 6), v.Bis, "am letzten Tag hält es noch einmal"); Ist.Gleich(0, antworten.Count, "noch keine Antwort");
        k = Weltprobe.NeuGeladen(k, themen);
        Ist.Gleich(1, k.Fragen.Offen.Count, "die Frage übersteht das Laden");
        k.Weiter(1);
        Ist.Folge(new[] { "01-07 1 1" }, antworten, "die Frist ist vorbei, es gilt die Antwort ohne Antwort");
        f = Stelle(2, 5);
        Ist.Wahr(k.Fragen.Beantworte(f.Nr, 0) && !k.Fragen.Beantworte(f.Nr, 1), "antworten geht genau einmal");
        k.Weiter(1); k.Weiter(20);
        Ist.Folge(new[] { "01-07 1 1", "01-07 2 0" }, antworten, "nach der Antwort kommt keine Frist mehr");
    }

    [Pruefung]
    public static void Eine_Einladung_kommt_beim_Spieler_an_und_seine_Zusage_setzt_ihn_auf_die_Fahrt()
    {
        var k = Weltprobe.Neu(200, 1, Platz.Statt("seiten", () => new SpielerSeiten()), mitSpieler: true);
        var andere = k.Bestand.Lebende.Where(p => p.Nummer != k.Spieler && k.Leute.KannKlettern(p.Nummer) && k.Fahrten.Von(p.Nummer).Count == 0).Take(2).Select(p => p.Nummer).ToArray();
        var fahrt = k.Fahrten.Plane(new Fahrtplan("probe", Fahrtart.Tour, Eiger, "", andere[0], andere, new DateOnly(1963, 3, 1), 4)).Fahrt!;
        k.Expeditionen.LadeEin(fahrt.Nr, k.Spieler);
        Ist.Gleich(Anhaltegrund.Einladung, k.Weiter(5).Halte.First().Grund, "das Spiel hält wegen der Einladung");
        k.Fragen.Beantworte(k.Fragen.Offen.Single().Nr, 0);
        Ist.Wahr(!fahrt.Leute.Contains(k.Spieler), "eingetragen wird er im Lauf des Tages");
        k.Weiter(1);
        Ist.Wahr(fahrt.Leute.Contains(k.Spieler), "jetzt steht er auf der Fahrt");
    }

    // ---- Zuhause, Reise, Berg (P78) ----------------------------------------------------------------------------------------------

    [Pruefung]
    public static void Der_Spieler_reist_geht_an_den_Berg_und_kommt_zurueck_ohne_dass_ein_Tag_fehlt()
    {
        var k = Weltprobe.Neu(200, 1, Platz.Statt("seiten", () => new SpielerSeiten()).Statt("zeit", () => new FesteReise()), mitSpieler: true);
        var frei = k.Bestand.Lebende.First(p => p.Nummer != k.Spieler && k.Leute.KannKlettern(p.Nummer)).Nummer;
        var fahrt = k.Fahrten.Plane(new Fahrtplan("probe", Fahrtart.Tour, Eiger, "", k.Spieler, new[] { k.Spieler, frei }, new DateOnly(1963, 1, 10), 6)).Fahrt!;
        Ist.Gleich((new DateOnly(1963, 1, 12), new DateOnly(1963, 1, 17), new DateOnly(1963, 1, 20)), (fahrt.BergAb, fahrt.BergBis, fahrt.Rueckkehr), "zwei Tage hin, sechs am Berg, zwei zurück");
        Ist.Gleich(Lebenslage.Zuhause, k.Lage, "vorher zuhause");
        double Training() => Leute(k).Trainingstage(k.Spieler, Faehigkeit.Ausdauer);
        k.BisZu(new DateOnly(1963, 1, 11));
        Ist.Gleich(Lebenslage.Reise, k.Lage, "unterwegs");
        double t = Training();
        var v = k.Weiter(30);
        Ist.Gleich((new DateOnly(1963, 1, 12), Anhaltegrund.AmBerg, Lebenslage.Berg), (v.Bis, v.Halte.Single().Grund, k.Lage), "am Berg hält das Spiel an");
        Ist.Gleich(k.Heute, k.Weiter(5).Bis, "am Berg vergeht zuhause keine Zeit von selbst");
        k.FolgeDemBerg(new DateOnly(1963, 1, 19));
        Ist.Gleich(new DateOnly(1963, 1, 19), k.Heute, "die Welt zieht nach, auch wenn es länger dauert");
        k.Kern.KarriereVomBerg(new Bergergebnis(new[] { k.Spieler }, new DateOnly(1963, 1, 15)));
        Ist.Gleich((Lebenslage.Reise, new DateOnly(1963, 1, 21)), (k.Lage, fahrt.Rueckkehr), "die Heimreise beginnt am selben Tag");
        Ist.Gleich(t, Training(), "wer weg ist, trainiert nicht zuhause");
        k.BisZu(new DateOnly(1963, 1, 22));
        Ist.Gleich(Lebenslage.Zuhause, k.Lage, "wieder zuhause");
        Ist.Wahr(Training() > t, "ab dem Tag der Rückkehr läuft der Wochenplan weiter");
        Ist.Wahr(k.Fahrten.Finde(fahrt.Nr) is null, "vorbei ist vorbei");
        Ist.Wahr(k.Ruhm.Ansehen(k.Spieler) > 0, "der Gipfel hat sich herumgesprochen");
    }

    private sealed class FesteReise : ZeitPlatzhalter { public override Reiseweg Reise(int wer, string ziel, DateOnly tag) => new(2, 2, 50, 1); }

    [Pruefung]
    public static void Stirbt_der_Spieler_am_Berg_laeuft_die_Welt_weiter()
    {
        var k = Weltprobe.Neu(200, 1, Platz.Statt("seiten", () => new SpielerSeiten()).Statt("zeit", () => new FesteReise()), mitSpieler: true);
        k.Fahrten.Plane(new Fahrtplan("probe", Fahrtart.Tour, Eiger, "", k.Spieler, new[] { k.Spieler }, new DateOnly(1963, 1, 10), 6));
        while (k.Lage != Lebenslage.Berg) k.Weiter(1);
        k.Weiter(1);
        k.Leute.Stirbt(k.Spieler, Todesart.AmBerg, Eiger, Todesursache.Steinschlag);
        k.FolgeDemBerg(k.Heute.AddDays(2));
        k.Kern.KarriereVomBerg(Bergergebnis.Umgekehrt);
        Ist.Gleich(Anhaltegrund.Gestorben, k.Weiter(1).Halte.Single().Grund, "das Spiel sagt es");
        Ist.Wahr(!k.SpielerLebt, "tot");
        Weltprobe.Laufe(k, new DateOnly(1963, 6, 1));
        Ist.Wahr(k.Fahrten.Von(k.Spieler).Count == 0, "seine Fahrt ist zu Ende");
        Ist.Gleich(Weltprobe.Stand(k), Weltprobe.Stand(Weltprobe.NeuGeladen(k, Platz.Statt("seiten", () => new SpielerSeiten()).Statt("zeit", () => new FesteReise()))), "und lässt sich speichern");
    }

    [Pruefung]
    public static void Fahrten_nehmen_nur_wer_frei_ist_und_platzen_wenn_zu_wenige_bleiben()
    {
        var gemeldet = new List<string>();
        var (k, _) = MitProbe(p => { p.Hoere<NichtDabei>(m => gemeldet.Add($"ohne {m.Wer} {m.Grund}")); p.Hoere<FahrtGeplatzt>(m => gemeldet.Add($"geplatzt {m.Fahrt.Nr} {m.Grund}")); });
        var l = k.Bestand.Lebende.Where(p => k.Leute.KannKlettern(p.Nummer)).Take(4).Select(p => p.Nummer).ToArray();
        Fahrtplan Plan(int leiter, int[] leute, DateOnly ab, Fahrtart art = Fahrtart.Tour) => new("probe", art, Eiger, "", leiter, leute, ab, 5);
        var tag = new DateOnly(1963, 2, 1);
        var a = k.Fahrten.Plane(Plan(l[0], new[] { l[0], l[1] }, tag)).Fahrt!;
        var nein = k.Fahrten.Plane(Plan(l[2], new[] { l[2], l[1] }, tag.AddDays(3)));
        Ist.Wahr(nein.Fahrt is null, "niemand ist zweimal weg"); Ist.Folge(new[] { l[1] }, nein.Verhindert, "das Ergebnis nennt, wer nicht kann");
        Ist.Wahr(k.Fahrten.Plane(Plan(l[2], new[] { l[2], l[1] }, a.Rueckkehr)).Fahrt is not null, "am Tag der Rückkehr geht es wieder");
        Ist.Wahr(k.Fahrten.Dazu(a, l[3]) && !k.Fahrten.Frei(l[3], tag, tag.AddDays(1)), "dazugekommen und damit belegt");
        Ist.Wahr(k.Fahrten.Verschiebe(a, a.Rueckkehr).Contains(l[1]) && a.Abreise == tag, "verschieben geht nicht, wenn jemand dann schon weg ist");
        k.Leute.Stirbt(l[0], Todesart.Unfall);
        Ist.Wahr(a.Stand == Fahrtstand.Geplant && a.Leute.Contains(a.Leiter) && !a.Leute.Contains(l[0]), "ohne den Leiter führt ein anderer");
        Ist.Wirft<ArgumentException>(() => k.Fahrten.Plane(Plan(l[2], new[] { l[1] }, tag)), "der Leiter muss mitfahren");
        k.Fahrten.Heraus(a, l[1], Ausfallgrund.Abgesagt); k.Fahrten.Heraus(a, l[3], Ausfallgrund.Abgesagt);
        Ist.Gleich(Fahrtstand.Geplatzt, a.Stand, "ohne Leute keine Fahrt");
        Ist.Folge(new[] { $"ohne {l[0]} Gestorben", $"ohne {l[1]} Abgesagt", $"ohne {l[3]} Abgesagt", $"geplatzt {a.Nr} NiemandDa" }, gemeldet, "Meldungen");
        Ist.Wahr(k.Fahrten.Frei(l[3], tag, tag.AddDays(1)), "danach ist jeder wieder frei");
    }

    [Pruefung]
    public static void Eine_Tour_in_der_Karriere_nimmt_der_Welt_niemanden_weg()
    {
        // Mit den echten Themen, denn nach dem Laden sind sie es auch. Sonst fehlte dem Stand jedes, das inzwischen fertig ist
        var k = Weltprobe.Neu(200, 1, mitSpieler: true);
        var kern = k.Kern;
        k.Weiter(5);
        string vorher = Weltprobe.Stand(k);
        int welt = kern.Kartei.Anzahl; Ist.Gleich(k.Bestand.Anzahl, welt, "nur die Leute der Welt"); Ist.Wahr(welt is >= 200 and <= 205, "200, dazu Organisatoren, die der Staat sich am Anfang holt (P161, P279)");
        kern.Werte.NeueTour();
        Ist.Gleich(welt + 2, kern.Kartei.Anzahl, "die Welt und die zwei des neuen Teams");
        kern.Werte.NeueTour();
        Ist.Gleich(welt + 2, kern.Kartei.Anzahl, "die zwei vom letzten Mal sind weg");
        k.Bestand[k.Bestand.Lebende[7].Nummer].Kletterer.Koennen[0] = 5;
        foreach (var p in k.Bestand.Alle) Ist.Wahr(kern.Kartei.Finde(p.Nummer) == p.Kletterer, p.Name + " steht noch in der Kartei");
        Ist.Gleich(vorher, Weltprobe.Stand(k), "an der Welt hat sich nichts geändert");
        Ist.Gleich(vorher, Weltprobe.Stand(Weltprobe.NachDemLaden(k)), "und sie lässt sich speichern");
        Ist.Wahr(kern.NeuerSpielstand(), "eine einzelne Tour hat ihren eigenen Spielstand"); kern.Werte.NeueTour();
        Ist.Gleich(2, kern.Kartei.Anzahl, "dort ist von der Karriere niemand mehr da");
    }

    /// <summary>Der echte Anmarsch aus S4e führt den Tag, und die Welt zieht nach.</summary>
    [Pruefung]
    public static void Am_Berg_fuehrt_der_vorhandene_Kern_und_die_Welt_zieht_nach()
    {
        var themen = Platz.Statt("seiten", () => new SpielerSeiten()).Statt("zeit", () => new FesteReise());
        var kern = KletterHilfe.Neu(1);
        Ist.Wahr(kern.Betrete(Ort.Eiger).Ok, "die Gegend ist da");
        kern.BaueWelt(1963, 1);
        var ich = Weltprobe.Spieler(kern);
        var k = kern.BeginneKarriere(new Karriereangaben(200, ich.Nummer, 1, themen));
        var fahrt = k.Fahrten.Plane(new Fahrtplan("probe", Fahrtart.Expedition, Everest, "", ich.Nummer, new[] { ich.Nummer }, new DateOnly(1963, 2, 1), 60)).Fahrt!;
        while (k.SpielerAmBerg is null) k.Weiter(31);
        Ist.Gleich(null, kern.Bergtag, "am Berg läuft noch nichts");
        kern.KarriereFolgtDemBerg();
        Ist.Gleich(fahrt.BergAb, k.Heute, "dann bleibt der Tag stehen");
        var leute = new[] { kern.Mitglied(ich.Nummer, MountainMaster.Kern.Bewegung.Ausstattung.Neueste(kern.Welt!.Jahr, "biwaksack", "schlafsack"), 6) };
        var m = kern.BeginneAnmarsch(kern.Marschregeln.Weg("Everest Süd", 1963)!, leute, ich.Nummer, k.Heute, 0, 60);
        for (int tag = 0; !m.Angekommen && tag < 80; tag++)
        {
            while (m.Frage is { } f) kern.BeantworteMarschfrage(f.Wahlen[0]);
            kern.MarschTag();
            kern.KarriereFolgtDemBerg();
            Ist.Gleich(m.Heute, k.Heute, "derselbe Tag im Tal und in der Welt");
        }
        Ist.Wahr(k.Heute > fahrt.BergAb.AddDays(10), "es sind Tage vergangen");
        kern.KarriereVomBerg(Bergergebnis.Umgekehrt); kern.BeendeMarsch();
        Ist.Gleich(Lebenslage.Reise, k.Lage, "danach geht es heim");
    }

    // ---- Spielstand --------------------------------------------------------------------------------------------------------------

    [Pruefung]
    public static void Aeltere_Teile_werden_gehoben_fehlende_nachgetragen_und_neuere_abgewiesen()
    {
        Probethema? p = null;
        Themenwahl Mit(int version) => Platz.Und(() => p = new Probethema(x => x.Tue("probe/a", _ => { }), version));
        var k = Weltprobe.Neu(160, 1, Mit(2));
        p!.Inhalt = "alt";
        k.Vormerkliste.Merke(k.Heute.AddDays(4), "probe/a");
        Weltprobe.NeuGeladen(k, Mit(4));
        Ist.Gleich("alt+3+4", p!.Inhalt, "Schritt für Schritt auf die neue Version");
        var e = Ist.Wirft<SpielstandException>(() => Weltprobe.NeuGeladen(k, Mit(1)), "ein neuerer Teil wird nicht angefasst");
        Ist.Gleich("spielstand.zu_neu", e.Schluessel, "mit einem Satz für den Spieler");
        // Ein Stand, in dem das Thema noch ein Platzhalter war oder ganz fehlt
        var ohne = Weltprobe.Neu(160, 1, Mit(0));
        ohne.Vormerkliste.Merke(ohne.Heute.AddDays(4), "probe/a");
        var geladen = Weltprobe.NeuGeladen(ohne, Mit(1));
        Ist.Gleich(1, p!.Nachgetragen, "aus dem Platzhalter wird ein neues Thema"); Ist.Wahr(!geladen.Vormerkliste.Fuer(0).Any(v => v.Art == "probe/a"), "was der Platzhalter vorgemerkt hat, ist weg");
        var jung = Weltprobe.NeuGeladen(Weltprobe.Neu(160, 1, Platz), Mit(1));
        Ist.Gleich(1, p!.Nachgetragen, "ein ganz neues Thema wird nachgetragen");
        jung.Weiter(30);
        // Und umgekehrt: Ein Thema, das es nicht mehr gibt, stört nicht
        Weltprobe.NeuGeladen(k, Platz).Weiter(30);
    }

    [Pruefung]
    public static void Spielstand_ohne_World_Mode_laedt_und_ein_kaputter_laesst_alles_wie_es_war()
    {
        var kern = KletterHilfe.Neu(5);
        var alt = kern.Speicherstand();
        Ist.Wahr(alt.Stand["karriere"] is null, "ohne Karriere steht nichts im Spielstand");
        var k = kern.BeginneKarriere(new Karriereangaben(160, Themen: Platz));
        k.Weiter(40);
        string vorher = Weltprobe.Stand(k);
        var kaputt = JsonNode.Parse(kern.Speicherstand().Stand.ToJsonString())!.AsObject();
        kaputt["karriere"]!["bestand"]![3]![0] = 999999;
        var s = kern.Speicherstand(); s.Stand = kaputt;
        Ist.Wirft<SpielstandException>(() => kern.Uebernehme(s), "kaputter Bestand");
        Ist.Gleich(vorher, Weltprobe.Stand(kern.Karrierewelt!), "nach dem Fehler läuft die alte Welt unverändert");
        kern.Karrierewelt!.Weiter(10);
        kern.Uebernehme(alt);
        Ist.Wahr(kern.Karrierewelt is null, "ein Stand ohne Karriere beendet sie");
    }

    [Pruefung]
    public static void Der_Spieler_uebersteht_Speichern_und_Laden_mit_Plan_Terminen_und_Haltegruenden()
    {
        var k = Weltprobe.Neu(160, 1, mitSpieler: true);
        k.Kalender.SetzeTag(new DateOnly(1963, 2, 3), new Tagesplan(new Tat("training", "strength"), new Tat("familie")));
        k.Kalender.SetzeHalt(Anhaltegrund.UnfallBeiFreunden, false);
        k.Kalender.Trage(new DateOnly(1963, 5, 1), "probe", TextRef.Von("karriere_planung.frage_mitkommen", ("wer", "A"), ("ziel", "B")));
        k.Weiter(20);
        k.Halte(Anhaltegrund.GeldAus, k.Spieler);
        var neu = Weltprobe.NachDemLaden(k);
        Ist.Gleich(Weltprobe.Stand(k), Weltprobe.Stand(neu), "alles gleich");
        Ist.Gleich(k.Kalender.Am(new DateOnly(1963, 2, 3)), neu.Kalender.Am(new DateOnly(1963, 2, 3)), "der einzelne Tag");
        Ist.Gleich(Anhaltegrund.GeldAus, neu.Weiter(1).Halte.Single().Grund, "ein Grund, der noch nicht gezeigt wurde, kommt nach dem Laden");
        k.Weiter(1);
        foreach (var x in new[] { k, neu }) Weltprobe.Laufe(x, new DateOnly(1963, 12, 1));
        Ist.Gleich(Weltprobe.Stand(k), Weltprobe.Stand(neu), "und geht genau gleich weiter");
    }

    // ---- Würfel und Beispiel -------------------------------------------------------------------------------------------------------

    [Pruefung]
    public static void Jedes_Thema_hat_seinen_eigenen_Wuerfel()
    {
        var (a, pa) = MitProbe(_ => { }); var (b, pb) = MitProbe(_ => { });
        for (int i = 0; i < 100; i++) pa.Wurf();
        a.Weiter(200); b.Weiter(200);
        Ist.Gleich(a.Themen[0].GetType(), b.Themen[0].GetType(), "gleiche Themen");
        JsonObject Teil(Karrierewelt k, string t) => k.Speichern()["themen"]![t]!.AsObject();
        foreach (string t in Themenwahl.Kennungen) Ist.Gleich(Teil(a, t).ToJsonString(), Teil(b, t).ToJsonString(), $"hundert Würfe in einem Thema ändern nichts bei {t}");
        Ist.Wahr(pa.Feste("x", 1) == pb.Feste("x", 1) && pa.Feste("x", 1) != pa.Feste("x", 2) && pa.Feste("x", 1) != pa.Feste("y", 1), "feste Zahlen sind je Frage gleich und sonst verschieden");
        var c = Weltprobe.NeuGeladen(a, Platz.Und(() => new Probethema(_ => { })));
        Ist.Gleich(pa.Wurf(), ((Probethema)c.Themen[^1]).Wurf(), "nach dem Laden geht der Würfel an derselben Stelle weiter");
    }

    [Pruefung]
    public static void Das_Beispiel_aus_der_Anleitung_laeuft()
    {
        Postkarten? p = null;
        var themen = Platz.Und(() => p = new Postkarten());
        var k = Weltprobe.Neu(300, 1, themen);
        Weltprobe.Laufe(k, new DateOnly(1963, 12, 31));
        int karten = k.Bestand.Alle.Sum(x => p!.Karten(x.Nummer));
        Ist.Wahr(karten > 20, $"es kommen Karten an ({karten})");
        var geladen = Weltprobe.NeuGeladen(k, themen);
        Ist.Gleich(karten, geladen.Bestand.Alle.Sum(x => p!.Karten(x.Nummer)), "nach dem Laden dieselben");
        // Ein Stand aus Version 1 des Beispiels, in der nur die Zahl stand
        var alt = JsonNode.Parse(Weltprobe.Stand(k))!.AsObject();
        var teil = alt["themen"]!["beispiel"]!; teil["v"] = 1;
        foreach (var n in teil["angaben"]!["karten"]!.AsArray()) n![1] = n[1]![0]!.GetValue<int>();
        var gehoben = Karrierewelt.Laden(k.Kern, alt, themen);
        Ist.Gleich(karten, gehoben.Bestand.Alle.Sum(x => p!.Karten(x.Nummer)), "aus der alten Version übernommen");
        // Ein Stand, in dem es das Beispiel noch gar nicht gab
        var ohne = Weltprobe.NeuGeladen(Weltprobe.Neu(300, 1, Platz), themen);
        Weltprobe.Laufe(ohne, new DateOnly(1963, 12, 31));
        Ist.Wahr(ohne.Bestand.Alle.Sum(x => p!.Karten(x.Nummer)) > 20, "auch in einer Welt, die es noch nicht kannte");
    }
}
