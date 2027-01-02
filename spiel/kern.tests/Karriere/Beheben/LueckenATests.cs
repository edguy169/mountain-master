using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Geld;
using MountainMaster.Kern.Karriere.Beziehungen;
using MountainMaster.Kern.Seiten.Karriere;
using MountainMaster.Tests.Karriere.Fix11;
using static MountainMaster.Tests.Karriere.Fix11.Innen;

namespace MountainMaster.Tests.Karriere.Beheben;

/// <summary>WM-LÜCKEN, Teil A: Was beim Spieler nicht ankam. Die Nummern sind die aus BERICHT_REDWM_K1.md und K2.</summary>
public static class LueckenATests
{
    private static LeuteseitenTests.Klicker Auf(Karrierewelt k, string seite) { var s = new LeuteseitenTests.Klicker(k.Kern); s.Oeffne(seite); return s; }
    private static IEnumerable<JsonNode> Bloecke(LeuteseitenTests.Klicker s) => s.Werte["bloecke"]!.AsArray().Select(b => b!);
    private static IEnumerable<JsonNode> Zeilen(LeuteseitenTests.Klicker s, string block) => Bloecke(s).Where(b => (string)b["id"]! == block).SelectMany(b => b["zeilen"]!.AsArray().Select(z => z!));
    private static void Druecke(LeuteseitenTests.Klicker s, string id) => s.Tu("knopf", new() { ["id"] = id });

    [Pruefung]
    public static void F15_vor_dem_Kauf_waehlt_er_wie_viel_er_leiht_und_sieht_was_bleibt()
    {
        var k = Griffe.Welt(15); int ich = k.Spieler; k.Allein(ich); k.Sauber(ich, 60_000); var s = Auf(k, Karriereseitennamen.Wohnung);
        Druecke(s, "kauf_Klein"); Ist.Wahr(!k.Geld.Haushalt(ich).Eigen, "Ansehen kauft noch nichts"); var z = Zeilen(s, "kauf").ToArray(); Ist.Wahr(z.Length >= 5, "er sieht Preis, Umzug, Kredit, Rest im Monat und was auf dem Konto bleibt");
        var kredit = z.First(x => (string)x["id"]! == "kredit"); Ist.Wahr(kredit["liste"]!.AsArray().Count > 2, "er kann wählen, wie viel"); Ist.Wahr((int)kredit["stelle"]! == kredit["liste"]!.AsArray().Count - 1, "vorgeschlagen ist, was die Bank höchstens gibt");
        s.Tu("zeile_waehlen", new() { ["zeile"] = "kredit", ["nr"] = 0 }); Druecke(s, "kaufen"); Druecke(s, "kaufen");
        Ist.Wahr(k.Geld.Haushalt(ich).Eigen, "gekauft"); Ist.Gleich(0, k.Kredite(ich).Count, "ohne Kredit gekauft heißt ohne Kredit");
    }

    [Pruefung]
    public static void F15_auch_wenn_der_Partner_den_Kauf_anregt_waehlt_er_den_Kredit()
    {
        var k = Griffe.Welt(16); int ich = k.Spieler, sie = k.Passend(ich); k.Allein(ich, sie); k.Sauber(ich, 80_000); k.Sauber(sie, 0); k.Paar(ich, sie);
        var w = k.Geld.KannKaufen(ich); Ist.Wahr(w is not null, "er kann kaufen"); var privat = k.Beziehungen; Rufe(privat, "FragtNachKauf", w!.Value);
        var q = k.Fragen.Offen.Last(f => f.Art == "beziehungen/kaufen"); k.Verteiler.Schritt(() => k.Fragen.Beantworte(q.Nr, 0)); Ist.Wahr(!k.Geld.Haushalt(ich).Eigen, "mit dem Ja allein ist noch nichts unterschrieben");
        var zwei = k.Fragen.Offen.Last(f => f.Art == "beziehungen/kredit"); Ist.Wahr(zwei.Antworten.Count >= 3, "voll, ohne und doch nicht"); k.Verteiler.Schritt(() => k.Fragen.Beantworte(zwei.Nr, zwei.Antworten.Count - 2));
        Ist.Wahr(k.Geld.Haushalt(ich).Eigen && k.Kredite(ich).Count == 0, "ohne Kredit gekauft");
    }

    private static (Karrierewelt K, int Ich, int Sie, Kern.Karriere.Geld.Geldthema G) PaarMitHaus(int saat, int geld)
    {
        var k = Griffe.Welt(saat); int ich = k.Spieler, sie = k.Passend(ich); k.Allein(ich, sie); k.Sauber(ich, geld); k.Sauber(sie, 0);
        Ist.Wahr(k.Geld.KaufeWohnung(ich, Wohnung.Klein, 0), "gekauft"); k.Paar(ich, sie);
        return (k, ich, sie, (Kern.Karriere.Geld.Geldthema)k.Geld);
    }
    private static Karrierefrage Trenne(Karrierewelt k, Kern.Karriere.Geld.Geldthema g, int ich, int sie) { k.Verteiler.Schritt(() => Rufe(g, "Trennen", ich, sie)); return k.Fragen.Offen.Last(f => f.Art == "geld/haus_trennung"); }

    [Pruefung]
    public static void F7_nach_der_Trennung_entscheidet_er_ob_er_das_Haus_behaelt()
    {
        var (k, ich, sie, g) = PaarMitHaus(17, 300_000); var q = Trenne(k, g, ich, sie); Ist.Wahr(k.Geld.Haushalt(ich).Eigen, "noch ist nichts verkauft");
        int haelfte = (int)q.Zahl, mein = k.Geld.Konto(ich), ihr = k.Geld.Konto(sie); Ist.Wahr(haelfte > 0 && q.Antworten.Count == 2, "behalten oder verkaufen"); k.Verteiler.Schritt(() => k.Fragen.Beantworte(q.Nr, 1));
        Ist.Wahr(k.Geld.Haushalt(ich).Eigen, "er behält es"); Ist.Gleich(mein - haelfte, k.Geld.Konto(ich), "und zahlt"); Ist.Gleich(ihr + haelfte, k.Geld.Konto(sie), "an sie");

        var (k2, ich2, sie2, g2) = PaarMitHaus(18, 300_000); var q2 = Trenne(k2, g2, ich2, sie2); int m2 = k2.Geld.Konto(ich2), s2 = k2.Geld.Konto(sie2), erloes = k2.Geld.VerkaufWohnung(ich2);
        // Wer vor der Antwort über die Wohnungsseite verkauft, teilt trotzdem
        k2.Verteiler.Schritt(() => k2.Geld.VerkaufeWohnung(ich2)); Ist.Wahr(k2.Fragen.Finde(q2.Nr) is null, "die Frage hat sich erledigt"); Ist.Gleich(m2 + erloes - erloes / 2, k2.Geld.Konto(ich2), "ihm bleibt die Hälfte"); Ist.Gleich(s2 + erloes / 2, k2.Geld.Konto(sie2), "sie bekommt ihre");
    }

    [Pruefung]
    public static void F18_bei_Wohnung_und_Essen_steht_was_es_mit_der_Erholung_macht()
    {
        var k = Griffe.Welt(19); int ich = k.Spieler; k.Allein(ich); k.Sauber(ich, 60_000); var s = Auf(k, Karriereseitennamen.Wohnung);
        var haus = Zeilen(s, "haus").Select(z => z.ToJsonString()).ToArray(); Ist.Wahr(haus.Any(z => z.Contains("10 %") || z.Contains("10%")), "beim Wohnen steht die Wirkung");
        var leben = Bloecke(s).First(b => (string)b["id"]! == "leben")["wahl"]!.ToJsonString(); Ist.Wahr(leben.Contains("%") || leben.Contains("normal"), "beim Essen auch");
    }

    [Pruefung]
    public static void B12_das_Haus_kann_er_beleihen_aber_nie_heimlich()
    {
        var k = Griffe.Welt(20); int ich = k.Spieler; k.Allein(ich); k.Sauber(ich, 300_000); Ist.Wahr(k.Geld.KaufeWohnung(ich, Wohnung.Klein, 0), "gekauft"); k.Hat(ich, 0);
        var lang = k.Geld.Kreditrahmen(ich).Last(); Ist.Wahr(lang.Jahre > 5 && lang.Hoechstens > 0, "auf das Haus gibt es einen langen Kredit"); int betrag = lang.Hoechstens;
        Ist.Wahr(k.Geld.KreditAufsHaus(ich, betrag, lang.Jahre) is { Haftet: true, PartnerSagtNein: false }, "allein entscheidet er selbst");
        int erloes = k.Geld.VerkaufWohnung(ich); k.Verteiler.Schritt(() => k.Geld.NimmKredit(ich, betrag, lang.Jahre)); k.Verteiler.Schritt(() => k.Geld.VerkaufeWohnung(ich));
        Ist.Wahr(k.Kredite(ich).Count == 0 && k.Geld.Konto(ich) > erloes - 10, "beim Verkauf wird der Kredit aufs Haus abgelöst");

        var k2 = Griffe.Welt(21); int er = k2.Spieler, sie = k2.Passend(er); k2.Allein(er, sie); k2.Sauber(er, 300_000); k2.Sauber(sie, 0); Ist.Wahr(k2.Geld.KaufeWohnung(er, Wohnung.Klein, 0), "gekauft"); k2.Paar(er, sie);
        var l2 = k2.Geld.Kreditrahmen(er).Last(); if (k2.Beziehungen.GeldGrenze(er, false) >= (int)Geldstufe.KreditAufsHaus) return;
        k2.Verteiler.Schritt(() => k2.Geld.NimmKredit(er, l2.Hoechstens, l2.Jahre)); Ist.Gleich(0, k2.Kredite(er).Count, "ohne ihre Unterschrift kein Kredit");
        var s = Auf(k2, Karriereseitennamen.Kredit); Ist.Wahr(Bloecke(s).Any(), "die Seite steht");
    }

    [Pruefung]
    public static void C3_muss_er_aus_dem_Zelt_erfaehrt_er_es_und_waehlt_die_Wohnung()
    {
        var k = Griffe.Welt(22); int ich = k.Spieler; k.Allein(ich); k.Sauber(ich, 5_000); var g = (Kern.Karriere.Geld.Geldthema)k.Geld; var s = k.Geldstand(ich); Setze(s, "Wohnung", Wohnung.Camping);
        // Ein Kind kommt, während er im Zelt lebt
        int sie = k.Passend(ich); k.Allein(sie); k.Sauber(sie, 0); k.Paar(ich, sie); foreach (var f in k.Fragen.Offen.ToArray()) k.Fragen.NimmZurueck(f.Nr); Setze(s, "Wohnung", Wohnung.Camping);
        k.Verteiler.Schritt(() => k.Kind(sie));
        var q = k.Fragen.Offen.Last(f => f.Art == "geld/auszug"); Ist.Wahr(q.Antworten.Count >= 2, "er hat die Wahl"); Ist.Gleich(0, q.Vorschlag, "vorgeschlagen ist, was das Spiel bisher nahm");
        int vorher = k.Geld.Konto(ich); k.Verteiler.Schritt(() => k.Fragen.Beantworte(q.Nr, 1)); Ist.Wahr(k.Geld.Haushalt(ich).Wohnung > Wohnung.Klein, "er nimmt die größere"); Ist.Gleich(vorher, k.Geld.Konto(ich), "und zahlt den Umzug nicht zweimal");
    }

    [Pruefung]
    public static void F29_beim_Kauf_mit_einem_Knopf_waehlt_er_auch_das_billigste()
    {
        var k = Griffe.Welt(23); int ich = k.Spieler; k.Allein(ich); k.Sauber(ich, 20_000);
        var teile = k.Geld.Braucht(ich, "OBJ_HIMALAYA_KHUMBU_MAHALANGUR_HIMAL_MOUNT_EVEREST", "", Fahrtart.Expedition).Where(t => !k.Geld.Hat(ich, t, "OBJ_HIMALAYA_KHUMBU_MAHALANGUR_HIMAL_MOUNT_EVEREST")).ToArray();
        Ist.Wahr(teile.Length > 0, "es fehlt etwas"); int neu = k.Geld.Preis(ich, teile), billig = k.Geld.Preis(ich, teile, true); Ist.Wahr(billig <= neu, "das billigste kostet nicht mehr");
        int vorher = k.Geld.Konto(ich); k.Verteiler.Schritt(() => k.Geld.KaufeFehlendes(ich, teile, "OBJ_HIMALAYA_KHUMBU_MAHALANGUR_HIMAL_MOUNT_EVEREST", true)); Ist.Gleich(billig, vorher - k.Geld.Konto(ich), "er zahlt den angezeigten Preis");
    }

    [Pruefung]
    public static void F20_in_den_Alpenverein_kann_er_eintreten_und_vor_der_ersten_Alpentour_wird_er_gefragt()
    {
        var k = Griffe.Welt(24); int ich = k.Spieler; k.Allein(ich); k.Sauber(ich, 10_000); var s = Auf(k, Karriereseitennamen.Arbeit);
        Ist.Wahr(Zeilen(s, "verein").Any(), "die Zeile steht da"); int vorher = k.Geld.Konto(ich); Druecke(s, "verein"); Druecke(s, "verein"); Ist.Wahr(k.Geld.Alpenverein(ich).Mitglied, "beigetreten"); Ist.Gleich(vorher - k.Geld.Alpenverein(ich).Beitrag, k.Geld.Konto(ich), "Beitrag bezahlt");

        var k2 = Griffe.Welt(25); int er = k2.Spieler; k2.Allein(er); k2.Sauber(er, 10_000); foreach (var f in k2.Fragen.Offen.ToArray()) k2.Fragen.NimmZurueck(f.Nr);
        k2.Fahrt("OBJ_ALPS_PENNINE_ALPS_VALAIS_ALPS_MATTERHORN", 40, 3, Fahrtart.Tour, er, new[] { er });
        var q = k2.Fragen.Offen.Last(f => f.Art == "geld/alpenverein"); Ist.Gleich(1, q.Vorschlag, "von allein tritt er nicht bei, wie bisher"); k2.Verteiler.Schritt(() => k2.Fragen.Beantworte(q.Nr, 0)); Ist.Wahr(k2.Geld.Alpenverein(er).Mitglied, "mit dem Ja ist er dabei");
    }

    [Pruefung]
    public static void F24_wo_Schutzgeld_verlangt_wird_weiss_er_es_vorher()
    {
        var k = Griffe.Welt(26); const string berg = "OBJ_HIMALAYA_DHAULAGIRI_HIMAL_DHAULAGIRI_I";
        Ist.Gleich(30, k.Zeit.SchutzgeldDort(berg, new DateOnly(1998, 4, 1)), "Nepal 1998"); Ist.Gleich(0, k.Zeit.SchutzgeldDort(berg, new DateOnly(1975, 4, 1)), "früher nicht");
    }

    [Pruefung]
    public static void F27_B7_Lehrer_Student_und_Lehrling_wissen_beim_Planen_was_das_Wegsein_kostet()
    {
        var k = Griffe.Welt(27); for (int saat = 28; k.Geld.Beruf(k.Spieler) == Berufe.Staat; saat++) k = Griffe.Welt(saat);
        int ich = k.Spieler; k.Allein(ich); var s = k.Geldstand(ich); var von = new DateOnly(1964, 10, 5);
        Setze(s, "Beruf", Berufe.Lehrer); var l = k.Geld.Urlaub(ich, von, von.AddDays(20)); Ist.Wahr(l.SchuleWieder > von.AddDays(60), "drei Wochen weg, und er unterrichtet erst wieder nach den Sommerferien");
        Setze(s, "Beruf", Berufe.Lehre); Ist.Wahr(k.Geld.Urlaub(ich, von, von.AddDays(120)).LehrjahrWeg, "der Lehrling verliert das Jahr");
    }

    [Pruefung]
    public static void F11_fehlt_dem_Leiter_Geld_kann_er_auch_verschieben()
    {
        var k = Griffe.Welt(29); int ich = k.Spieler; var team = k.Freie(2); k.Allein(ich); k.Sauber(ich, 100); foreach (var f0 in k.Fragen.Offen.ToArray()) k.Fragen.NimmZurueck(f0.Nr);
        var f = k.Fahrt("OBJ_ALASKA_YUKON_ALASKA_RANGE_DENALI", 400, 40, Fahrtart.Expedition, ich, new[] { ich, team[0], team[1] });
        var g = (Kern.Karriere.Geld.Geldthema)k.Geld; k.Verteiler.Schritt(() => Rufe(g, "GeldFehltIhm", new GeldFehlt(ich, f, 5_000)));
        var q = k.Fragen.Offen.Last(x => x.Art == "geld/geld_fehlt"); var wahl = q.Angabe.Split('|')[0].Split(',').ToList(); Ist.Wahr(wahl.Contains("fahrt_jahr"), "verschieben steht zur Wahl: " + q.Angabe);
        var vorher = f.Abreise; k.Verteiler.Schritt(() => k.Fragen.Beantworte(q.Nr, wahl.IndexOf("fahrt_jahr"))); Ist.Wahr(k.Fahrten.Finde(f.Nr)!.Abreise > vorher.AddDays(300), "ein Jahr später");
    }

    [Pruefung]
    public static void F12_die_Lesetage_kann_er_selbst_aussuchen()
    {
        var k = Griffe.Welt(30); int ich = k.Spieler; k.Allein(ich); var urlaub = k.Geld.Urlaubsrest(ich, k.Heute.Year);
        foreach (var f0 in k.Fragen.Offen.ToArray()) k.Fragen.NimmZurueck(f0.Nr);
        var q = k.Fragen.Stelle("ruhm/lesung", TextRef.Von("karriere_ruhm.frage_lesung_buch"), new[] { TextRef.Von("a"), TextRef.Von("b"), TextRef.Von("c") }, 0, 2, k.Heute.AddDays(14), 0, 1, "lesung_halten,lesung_selbst,lesung_ausfallen|buch");
        k.Verteiler.Schritt(() => k.Fragen.Beantworte(q.Nr, 1)); Ist.Gleich(urlaub, k.Geld.Urlaubsrest(ich, k.Heute.Year), "kein Urlaubstag verplant");
        Ist.Wahr(k.Beziehungen.Tagebuch.Any(t => t.Text.Schluessel == "karriere_ruhm.lesung_selbst_notiert"), "er weiß, dass er selbst einträgt");
    }

    [Pruefung]
    public static void F8_mit_allen_Kindern_auf_einmal_und_der_Tag_laesst_sich_blaettern()
    {
        var k = Griffe.Welt(31); int ich = k.Spieler, sie = k.Passend(ich); k.Allein(ich, sie); k.Paar(ich, sie); int frau = k.Bestand[ich].Kletterer.Frau ? ich : sie; k.Kind(frau); k.Kind(frau);
        // Acht Jahre weiter ist jedes Kind alt genug
        foreach (var kind in Innen.Feld<System.Collections.IEnumerable>(k.Leute, "_kinder")) Innen.Setze(kind, "Geboren", k.Heute.AddYears(-9).DayNumber);
        foreach (var f in k.Fragen.Offen.ToArray()) k.Fragen.Beantworte(f.Nr, f.OhneAntwort);
        var s = Auf(k, Kern.Seiten.Karriere.Karriereseitennamen.Familie); var k1 = s.Werte["bloecke"]!.ToJsonString(); Ist.Wahr(k1.Contains("kinderalle") && k1.Contains("kinderwann"), "ein Knopf für alle und der Tag zum Blättern");
        bool Frei(DateOnly t) => !k.Geld.Arbeitet(ich, t) && !k.Kalender.Einzeln(t) && k.Fahrten.Frei(ich, t, t.AddDays(1));
        var erster = Enumerable.Range(1, 29).Select(i => k.Heute.AddDays(i)).First(Frei);
        s.Tu("zeile_aendern", new() { ["zeile"] = "kinderwann", ["richtung"] = 1 }); Druecke(s, "kinderalle");
        var tage = Enumerable.Range(1, 90).Select(i => k.Heute.AddDays(i)).Where(t => k.Kalender.Am(t).Erste is { Was: "kind" } e && e.Angabe == "1,2").ToArray();
        Ist.Gleich(1, tage.Length, "beide an einem Tag"); Ist.Wahr(tage[0] > erster, "nicht der erste freie Tag, sondern der geblätterte");
    }

    [Pruefung]
    public static void F22_der_feste_Partner_wird_gefragt_und_sagt_ab()
    {
        var k = Griffe.Welt(32); int ich = k.Spieler, er = k.Passend(ich); k.Allein(ich, er); k.Beziehungen.LerntKennen(ich, er, Kennenlernort.Tour);
        k.Beziehungen.Aendere(er, ich, 20, 20); bool ja = false; k.Verteiler.Schritt(() => ja = k.Planung.FragtSeilpartner(er));
        Ist.Wahr(ja && k.Beziehungen.Tagebuch.Any(z => z.Text.Schluessel == "karriere_planung.seilpartner_ja"), "er sagt Ja");
        k.Beziehungen.Aendere(er, ich, -100, -100); k.Verteiler.Schritt(() => ja = k.Planung.FragtSeilpartner(er));
        Ist.Wahr(!ja && k.Beziehungen.Tagebuch.Any(z => z.Text.Schluessel == "karriere_planung.seilpartner_nein"), "er sagt Nein");
        foreach (var f in k.Fragen.Offen.ToArray()) k.Fragen.Beantworte(f.Nr, f.OhneAntwort);
        k.Kalender.SetzeTag(k.Heute.AddDays(1), new Tagesplan(new Tat("seilpartner", er.ToString()))); k.Weiter(2);
        Ist.Wahr(k.Beziehungen.Tagebuch.Any(z => z.Text.Schluessel.StartsWith("karriere_planung.seilpartner_fehlt_")), "er kommt nicht und das steht da");
    }

    [Pruefung]
    public static void F23_ein_Monat_ein_Datum_und_was_anhaelt_waehlt_er()
    {
        var k = Griffe.Welt(33); foreach (var f in k.Fragen.Offen.ToArray()) k.Fragen.Beantworte(f.Nr, f.OhneAntwort);
        var s = Auf(k, Kern.Seiten.Karriere.Karriereseitennamen.Zuhause); var zeit = s.Werte["kopf"]!["zeit"]!;
        Ist.Wahr((int)zeit["monat_tage"]! is >= 28 and <= 31 && (string)zeit["datum"]! != "", "ein Monat und bis Datum stehen oben");
        var halte = s.Werte["halte"]!.AsArray(); Ist.Wahr(halte.Any(h => !(bool)h!["fest"]! && (string)h["name"]! != ""), "was man abschalten kann, hat einen Namen");
        s.Tu("halt_setzen", new() { ["grund"] = "verletzungverheilt", ["an"] = false }); Ist.Wahr(!k.Kalender.HaeltBei(Anhaltegrund.VerletzungVerheilt), "abgeschaltet");
        k.Verteiler.Schritt(() => k.Halte(Anhaltegrund.VerletzungVerheilt, k.Spieler)); Ist.Wahr(k.Beziehungen.Tagebuch.Any(z => z.Text.Schluessel == "karriere_zuhause.halt_verletzungverheilt"), "er erfährt es trotzdem");
        var von = k.Heute; s.Tu("weiter_bis", new() { ["datum"] = von.AddDays(3).ToString("yyyy-MM-dd") }); Ist.Wahr(k.Heute > von && k.Heute <= von.AddDays(3), "bis zum Datum");
    }

    [Pruefung]
    public static void F26_einzelne_Urlaubstage_klickt_er_im_Kalender_an()
    {
        var k = Griffe.Welt(34); int ich = k.Spieler; foreach (var f in k.Fragen.Offen.ToArray()) k.Fragen.Beantworte(f.Nr, f.OhneAntwort); k.Verteiler.Schritt(() => ((Kern.Karriere.Geld.Geldthema)k.Geld).BeginneMit(ich, "OFFICE_ADMIN", 9000));
        var tag = Enumerable.Range(1, 30).Select(i => k.Heute.AddDays(i)).First(t => k.Geld.Arbeitet(ich, t)); int rest = k.Geld.Urlaubsrest(ich, tag.Year);
        Ist.Wahr(rest > 0, $"er hat Urlaub {rest} {k.Geld.Beruf(ich)} {tag} {k.Heute}");
        var s = Auf(k, Kern.Seiten.Karriere.Karriereseitennamen.Kalender); var datum = tag.ToString("yyyy-MM-dd");
        s.Tu("urlaubstag", new() { ["datum"] = datum }); Ist.Wahr(!k.Geld.Arbeitet(ich, tag) && k.Geld.Urlaubsrest(ich, tag.Year) == rest - 1, "ein Tag frei");
        s.Tu("urlaubstag", new() { ["datum"] = datum }); Ist.Wahr(k.Geld.Arbeitet(ich, tag) && k.Geld.Urlaubsrest(ich, tag.Year) == rest, "und wieder zurück");
    }

    [Pruefung]
    public static void F28_ins_Krankenhaus_oder_daheim_waehlt_er()
    {
        var k = Griffe.Welt(35); int ich = k.Spieler; foreach (var f in k.Fragen.Offen.ToArray()) k.Fragen.Beantworte(f.Nr, f.OhneAntwort);
        k.Verteiler.Schritt(() => k.Leute.Erkrankt(ich, Zustandsart.Beinbruch, Stufe.Schwer));
        var q = k.Fragen.Offen.FirstOrDefault(f => f.Art == "leute/krankenhaus"); Ist.Wahr(q is not null && q.Antworten.Count == 2, "er wird gefragt");
        int vorher = int.Parse(q!.Antworten[0].Werte["prozent"]), daheim = int.Parse(q.Antworten[1].Werte["prozent"]); Ist.Wahr(daheim > vorher, "daheim bleibt eher etwas zurück");
        k.Verteiler.Schritt(() => k.Fragen.Beantworte(q.Nr, 1));
        Ist.Wahr(k.Beziehungen.Tagebuch.Any(z => z.Text.Schluessel == "karriere_leute.bleibt_daheim"), "er bleibt daheim");
        var geladen = Karrierewelt.Laden(k.Kern, System.Text.Json.Nodes.JsonNode.Parse(k.Speichern().ToJsonString())!.AsObject()); Ist.Wahr(geladen.Speichern().ToJsonString() == k.Speichern().ToJsonString(), "der Spielstand behält es");
    }

    [Pruefung]
    public static void F30_auf_der_Tourseite_kauft_er_Bild_und_Fuehrer_mit_Preis_und_Ankunft()
    {
        var k = Griffe.Welt(30); int ich = k.Spieler; k.Allein(ich); k.Sauber(ich, 1_000); var s = Auf(k, Karriereseitennamen.Tour);
        Druecke(s, "vorschlag0");
        var preis = k.Geld.Bildpreise; var kaufbar = Zeilen(s, "bilder").Where(z => z["knoepfe"]!.AsArray().Count > 0).ToArray(); Ist.Wahr(kaufbar.Length > 0, "es gibt etwas zu kaufen");
        var b = kaufbar[0]["knoepfe"]![0]!; string id = (string)b["id"]!;
        Ist.Wahr(((string)b["text"]!).Contains((id == "fuehrer" ? preis.Buch : preis.Bild).ToString()), "mit Preis");
        Ist.Wahr(((string)Bloecke(s).First(x => (string)x["id"]! == "bilder")["titel"]!).Contains(preis.Tage.ToString()), "und wann es da ist");
        int konto = k.Geld.Konto(ich); Druecke(s, id);
        Ist.Wahr(k.Geld.Konto(ich) < konto, "bezahlt");
        var danach = Zeilen(s, "bilder").First(z => (string?)z["id"] == id); Ist.Gleich(0, danach["knoepfe"]!.AsArray().Count, "nicht zweimal"); string unterwegs = (string)danach["wert"]!;
        for (int i = 0; i <= preis.Tage; i++) { k.Weiter(1); foreach (var q in k.Fragen.Offen.ToArray()) k.Fragen.Beantworte(q.Nr, q.OhneAntwort); }
        s.Oeffne(Karriereseitennamen.Tour); var spaeter = (string)Zeilen(s, "bilder").First(z => (string?)z["id"] == id)["wert"]!;
        Ist.Wahr(spaeter.Length > 0 && spaeter != unterwegs, "die Post hat es gebracht");
    }
}
