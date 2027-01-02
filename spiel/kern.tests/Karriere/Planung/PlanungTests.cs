using MountainMaster.Kern;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Geld;
using MountainMaster.Kern.Karriere.Planung;
using MountainMaster.Kern.Karriere.Platzhalter;
using MountainMaster.Tests.Karriere.Geld;

namespace MountainMaster.Tests.Karriere.Planung;

/// <summary>Das Thema Planung in einer Welt, in der alle Themen echt sind.</summary>
public static class PlanungTests
{
    private const string Eiger = Geldprobe.Eiger, Everest = Geldprobe.Everest, ElCapitan = "OBJ_NORTH_AMERICA_WESTERN_CORDILLERA_SIERRA_NEVADA_EL_CAPITAN", Zugspitze = "ZUGSPITZE", Matterhorn = "OBJ_ALPS_PENNINE_ALPS_VALAIS_ALPS_MATTERHORN";
    private static DateOnly T(int j, int m, int t) => new(j, m, t);
    private sealed class Fragt : Kern.Seiten.Karriere.Seitenthema { public override bool FragtSpieler => true; public override bool SpieltAmBerg => false; }
    private static Themenwahl MitFragen => Themenwahl.Echt.Statt("seiten", () => new Fragt());
    private static int Dazu(Karrierewelt k, string beruf, int geld, string[]? wesen = null, int koennen = 6, string land = "GERMAN", string ort = "München", int alter = 30)
    {
        var x = Geldprobe.Mensch(k.Kern, land, ort, alter, wesen ?? Array.Empty<string>()); for (int i = 0; i < 10; i++) x.Koennen[i] = (byte)koennen; k.Bestand.Nimm(x); ((Geldthema)k.Geld).BeginneMit(x.Nummer, beruf, geld); return x.Nummer;
    }
    /// <summary>Eine Welt mit einem Spieler, der gefragt wird. Er kann etwas und hat Geld.</summary>
    private static Karrierewelt MitSpieler(int leute = 150, int koennen = 7)
    {
        var kern = KletterHilfe.Neu(3); kern.Texte.WaehleSprache("de"); var x = Geldprobe.Mensch(kern, "GERMAN", "München", 26, "mag Alpen", "mag große Höhe", "ehrgeizig"); for (int i = 0; i < 10; i++) x.Koennen[i] = (byte)koennen; var k = kern.BeginneKarriere(new Karriereangaben(leute, x.Nummer, 3, MitFragen)); ((Geldthema)k.Geld).BeginneMit(x.Nummer, Berufe.Buero, 9000); return k;
    }
    private static string Satz(Karrierewelt k, TextRef t) { string s = k.Kern.Texte.Hole(t); Ist.Wahr(!s.StartsWith('[') && !s.Contains('{') && !s.Contains('–'), t.Schluessel + ": " + s); return s; }

    [Pruefung]
    public static void Zu_allem_was_die_Planung_sagt_gibt_es_einen_Text()
    {
        var k = Weltprobe.Neu(20); var alle = Enumerable.Range(1, 173).Select(Planungstexte.Ziel).Concat(Enumerable.Range(1, 12).Select(Planungstexte.Monat)).Concat(Enum.GetValues<Neingrund>().Select(Planungstexte.Nein)).Concat(Enum.GetValues<Jagrund>().Select(Planungstexte.Ja)).Concat(Enum.GetValues<Zielgroesse>().Select(Planungstexte.Von)).Concat(Enum.GetValues<Bedeutung>().Select(Planungstexte.Von)).Concat(Enum.GetValues<Vorhabenart>().Select(Planungstexte.Von))
            .Concat(Enum.GetValues<Zielweg>().Select(Planungstexte.Von)).Concat(Enum.GetValues<Versuchsantwort>().Select(Planungstexte.Von)).Concat(Enum.GetValues<Angebotsantwort>().Select(Planungstexte.Von)).Concat(Enum.GetValues<Ansicht>().Select(Planungstexte.Von)).Concat(Planungstexte.Von((Fehlt)0x7ff)).ToArray(); foreach (var t in alle) foreach (string en in new[] { "en", "de" }) { k.Kern.Texte.WaehleSprache(en); Satz(k, t); } Ist.Wahr(Planungstexte.Von((Fehlt)0x7ff).Count == 11, "elf Dinge können fehlen");
    }

    [Pruefung]
    public static void Fahrten_haben_eine_Route_genug_Tage_und_platzen_selten_am_Geld()       // P217, P219, P247, Anfragen 11 und 39
    {
        var k = Weltprobe.Neu(300); int geplant = 0, ohneRoute = 0, kurz = 0, platzt = 0, geld = 0, los = 0, oben = 0, umgezogen = 0, traum = 0, weiter = 0; var arten = new HashSet<Vorhabenart>(); var krieg = new List<string>();
        k.Verteiler.Hoere<FahrtGeplant>("pruefung", m => { geplant++; if (m.Fahrt.Von != "planung") return; if (m.Fahrt.Route.Length == 0 && k.Fern.HatBlatt(m.Fahrt.Ziel)) ohneRoute++; var v = k.Planung.Jahresplan(m.Fahrt.Leiter).FirstOrDefault(x => x.FahrtNr == m.Fahrt.Nr); if (v is null && m.Fahrt.Stand == Fahrtstand.Geplatzt) return; /* noch im selben Schritt wieder abgesagt */ arten.Add(v!.Art); });
        k.Verteiler.Hoere<FahrtBeginnt>("pruefung", m => { los++; if (m.Fahrt.Von != "planung" || m.Fahrt.Art == Fahrtart.Abenteuer) return; var v = k.Planung.Jahresplan(m.Fahrt.Leiter).FirstOrDefault(x => x.FahrtNr == m.Fahrt.Nr); if (v is not null && v.Art is not (Vorhabenart.Wochenende or Vorhabenart.Erkundung) && m.Fahrt.Art == Fahrtart.Tour && v.Tage < k.Planung.Bergtage(m.Fahrt.Ziel, m.Fahrt.Route) - 1) kurz++; if (k.Zeit.Sicherheit(m.Fahrt.Ziel, k.Heute) == Unsicherheit.Krieg) foreach (int w in m.Fahrt.Leute) { var e = k.Bestand[w].Kletterer; if (!new[] { "RECKLESS", "FEARLESS" }.Any(x => e.Eigenschaften.Contains(k.Kern.Eigenschaften.Finde(x)!.Nr))) krieg.Add(k.Bestand[w].Name); } });
        k.Verteiler.Hoere<FahrtGeplatzt>("pruefung", m => { platzt++; if (m.Grund == Platzgrund.KeinGeld) geld++; }); k.Verteiler.Hoere<Gipfel>("pruefung", _ => oben++); k.Verteiler.Hoere<Umgezogen>("pruefung", _ => umgezogen++); k.Verteiler.Hoere<TraumErfuellt>("pruefung", _ => traum++); k.Verteiler.Hoere<ZiehtWeiter>("pruefung", _ => weiter++); Weltprobe.Laufe(k, T(1965, 1, 1));
        Console.WriteLine($"  geplant {geplant}, los {los}, oben {oben}, geplatzt {platzt}, davon am Geld {geld}, umgezogen {umgezogen}, Träume erfüllt {traum}, weitergezogen {weiter}, {string.Join(" ", arten)}"); Ist.Gleich(0, ohneRoute, "geplant ohne Route"); Ist.Gleich(0, kurz, "zu wenig Tage"); Ist.Wahr(geld <= geplant / 100 && platzt <= geplant / 12, $"von {geplant} platzen {platzt}, davon {geld} am Geld"); Ist.Wahr(oben * 10 >= los * 3, "mindestens drei von zehn kommen hinauf"); Ist.Wahr(umgezogen > 0 && traum > 0 && weiter > 0, "Umzüge, erfüllte Träume und Weiterziehen kommen vor"); Ist.Wahr(krieg.Count == 0, "nicht mutig, aber im Krieg: " + string.Join(", ", krieg));
    }

    [Pruefung]
    public static void Wer_kein_Geld_hat_plant_nicht_und_kommt_nicht_mit()       // P217, P218, Anfrage 39
    {
        var k = Weltprobe.Neu(60); int arm = Dazu(k, Berufe.Hilfsarbeit, 50), reich = Dazu(k, Berufe.Reich, 90000); k.Beziehungen.LerntKennen(arm, reich, Kennenlernort.Klettergarten); var ab = T(1963, 7, 6); var a = k.Planung.Auskunft(arm, ElCapitan, "", T(1963, 5, 10))!; var r = k.Planung.Auskunft(reich, Matterhorn, "", ab)!;
        Ist.Wahr((a.Fehlt & Fehlt.Geld) != 0 && a.Kosten > a.HatDafuer, "dem Armen fehlt für Amerika das Geld"); Ist.Wahr((r.Fehlt & Fehlt.Geld) == 0 && r.Bergtage >= 5, $"der Reiche hat es, {r.Bergtage} Tage am Matterhorn"); Ist.Wahr(a.JahreSelbst > r.JahreSelbst, "und er braucht länger bis dahin"); var z = k.Planung.KaemeMit(arm, reich, ElCapitan, T(1963, 5, 10), T(1963, 6, 5)); Ist.Wahr(!z.Ja, "er kommt nicht mit: " + z.Grund);
    }

    [Pruefung]
    public static void Der_Spieler_waehlt_seinen_Traum_und_bekommt_Touren_vorgeschlagen()       // P216, P217, P219, P298
    {
        var k = MitSpieler(); int ich = k.Spieler; Weltprobe.Laufe(k, T(1963, 1, 8)); var f = k.Fragen.Offen.Single(x => x.Art == "planung/traum"); Console.WriteLine("  " + Satz(k, f.Text) + " " + string.Join(" / ", f.Antworten.Select(x => Satz(k, x)))); Ist.Gleich(6, f.Antworten.Count, "fünf Vorschläge und ohne Traum"); k.Fragen.Beantworte(f.Nr, 1); var traum = k.Planung.Lebenstraum(ich); Ist.Wahr(traum is not null, "der Traum steht");
        var t = k.Fragen.Offen.Single(x => x.Art == "planung/tour"); Console.WriteLine("  " + Satz(k, t.Text) + " " + string.Join(" / ", t.Antworten.Select(x => Satz(k, x)))); Ist.Wahr(t.Antworten.Count >= 2, "mindestens ein Vorschlag"); var neu = Weltprobe.NachDemLaden(k); Ist.Gleich(Weltprobe.Stand(k), Weltprobe.Stand(neu), "mit offenen Fragen gespeichert und geladen"); int vorher = k.Fahrten.Von(ich).Count; k.Fragen.Beantworte(t.Nr, 0); Ist.Wahr(k.Fahrten.Von(ich).Count == vorher + 1, "die Tour ist geplant"); var v = k.Planung.Jahresplan(ich); Ist.Wahr(v.Count >= 1 && v[0].Route.Length > 0, "und steht im Plan");
        k.Planung.SetzeTraum(ich, new Vorsatz(1, "")); Ist.Gleich(new Vorsatz(1, Everest), k.Planung.Lebenstraum(ich), "er kann sich auch selbst einen nehmen"); k.Planung.SetzeTraum(ich, null); k.Planung.SetzeTraum(ich, new Vorsatz(14, "")); Ist.Wahr(k.Planung.Lebenstraum(ich) is { Berg: Eiger, Route: var wand } && wand.Contains("NORTH_FACE"), "zur Eiger-Nordwand gehört auch die Route"); Ist.Wahr(k.Planung.Zielstaende(ich).Count >= 1, "wie weit er ist"); k.Planung.SetzeTraum(ich, null); Ist.Wahr(k.Planung.Lebenstraum(ich) is null, "oder ohne spielen");
    }

    [Pruefung]
    public static void Der_Spieler_wird_gefragt_ob_er_mitkommt()       // P298, P84
    {
        var k = MitSpieler(); int ich = k.Spieler, freund = Dazu(k, Berufe.Buero, 9000, koennen: 7); k.Beziehungen.LerntKennen(ich, freund, Kennenlernort.Klettergarten); Weltprobe.Laufe(k, T(1963, 5, 1)); foreach (var o in k.Fragen.Offen.ToArray()) k.Fragen.Beantworte(o.Nr, o.Antworten.Count - 1); var antworten = new List<string>(); k.Verteiler.Hoere<Zugesagt>("pruefung", m => { if (m.Wer == ich) antworten.Add("ja"); }); k.Verteiler.Hoere<Abgesagt>("pruefung", m => { if (m.Wer == ich) antworten.Add("nein"); });
        k.Planung.Frage(ich, freund, Matterhorn, T(1963, 7, 20), T(1963, 7, 30), "planung/dazu", 0); var f = k.Fragen.Offen.Single(x => x.Art == "planung/mitkommen"); string text = Satz(k, f.Text); Console.WriteLine("  " + text + " " + string.Join(" / ", f.Antworten.Select(x => Satz(k, x)))); Ist.Wahr(text.Contains("Juli") && text.Contains(k.Bestand[freund].Name), "wer, wann und wohin"); k.Fragen.Beantworte(f.Nr, 0); Ist.Folge(new[] { "ja" }, antworten, "seine Antwort");
    }

    [Pruefung]
    public static void Am_Wochenende_geht_es_dorthin_wo_es_sich_lohnt()       // P85
    {
        var k = Weltprobe.Neu(40); int m = Dazu(k, Berufe.Buero, 5000); var l = k.Planung.Wochenendziele(m); Ist.Wahr(l.Any(x => x.Ziel.Contains(Zugspitze) && x.Klettertage == 2), "die Zugspitze schafft man von München am Freitagabend"); Ist.Wahr(l.All(x => !k.Regeln.IstExpedition(x.Ziel)) && l.Any(x => x.Klettertage == 1), "weiter weg bleibt ein Tag"); Ist.Wahr(!l.Any(x => x.Ziel == Everest), "der Everest ist nichts fürs Wochenende");
    }

    [Pruefung]
    public static void Linien_kommen_auf_die_Merkliste_und_hoechstens_zehn()       // P219, P222
    {
        var k = Weltprobe.Neu(40); int m = Dazu(k, Berufe.Buero, 5000, koennen: 9); var frei = k.Fern.Routen(Eiger).Where(r => !r.Bekannt && !r.InDerWand).Take(12).ToArray(); Ist.Wahr(frei.Length == 12, "am Eiger sind Linien frei"); foreach (var r in frei) k.Planung.MerkeLinie(m, Eiger, r.Id); var l = k.Planung.Merkliste(m); Ist.Gleich(10, l.Count, "auf der Liste"); Ist.Wahr(!l.Any(x => x.Route == frei[0].Id), "die älteste fällt weg"); k.Planung.MerkeLinie(m, Eiger, frei[5].Id, true); Ist.Gleich(9, k.Planung.Merkliste(m).Count, "gestrichen");
        var routen = k.Planung.Routen(m, Eiger); Ist.Wahr(routen.Count > 0 && routen.Any(r => l.Any(x => x.Route == r)), "seine eigenen Ideen stehen mit bei den Routen"); var neu = Weltprobe.NachDemLaden(k); Ist.Folge(k.Planung.Merkliste(m).Select(x => x.Route).ToArray(), neu.Planung.Merkliste(m).Select(x => x.Route).ToArray(), "auch nach dem Laden");
    }

    [Pruefung]
    public static void Was_fuer_unmoeglich_gilt_glauben_erst_Visionaere()       // P59, P195, P242
    {
        var k = Weltprobe.Neu(40); int normal = Dazu(k, Berufe.Buero, 5000), seher = Dazu(k, Berufe.Buero, 5000, new[] { "visionär" }); Ist.Gleich(Ansicht.GehtNicht, k.Planung.WasDenktEr(normal, Kopfblock.OhneFlasche, 8849), "1963 ohne Flaschen auf den Everest"); Ist.Wahr(k.Planung.WasDenktEr(seher, Kopfblock.OhneFlasche, 8849) != Ansicht.GehtNicht, "ein Visionär hält es für möglich");
    }

    [Pruefung]
    public static void Alle_nennen_der_Stiftung_eine_Route()       // P252, Frage 1 aus FIX-10
    {
        var k = Weltprobe.Neu(60); int a = Dazu(k, Berufe.Arzt, 60000, koennen: 8, land: "SWISS", ort: "Bern"); var f = k.Fahrten.Plane(new Fahrtplan("pruefung", Fahrtart.Expedition, Everest, "", a, new[] { a }, T(1964, 4, 1), 60)).Fahrt!; Ist.Wahr(f.Route.Length > 0, "der Leiter sucht sich eine Route aus"); string schweiz = ((Geldthema)k.Geld).R.Geber.Single(g => g.Art == "stiftung" && g.Land == "Schweiz").Id; Ist.Wahr(k.Geld.WasSagtDieStiftung(schweiz, f.Nr) != Stiftungsnein.PlanNichtFertig, "der Plan ist fertig"); k.Fahrten.SetzeZiel(f, Everest, ""); Ist.Gleich(Stiftungsnein.PlanNichtFertig, k.Geld.WasSagtDieStiftung(schweiz, f.Nr), "ohne Route bekommt niemand etwas");
    }

    private sealed class AlleRuhiger : RuhmPlatzhalter, IRuhm { Einstellung IRuhm.Einstellung(int wer) => Einstellung.Ruhiger; }

    [Pruefung]
    public static void Wer_ruhiger_wird_sucht_keinen_neuen_Traum()       // P289, Anfrage 49
    {
        var k = Weltprobe.Neu(60, 1, Themenwahl.Echt.Statt("ruhm", () => new AlleRuhiger())); int neu = 0; k.Verteiler.Hoere<TraumGeaendert>("pruefung", m => { if (m.Neu is not null) neu++; }); foreach (var p in k.Bestand.Lebende.ToArray()) k.Planung.SetzeTraum(p.Nummer, null); neu = 0; Weltprobe.Laufe(k, T(1963, 8, 1)); Ist.Gleich(0, neu, "neue Träume"); Ist.Wahr(k.Bestand.Lebende.Sum(p => k.Planung.Jahresplan(p.Nummer).Count) > 0, "geklettert wird trotzdem");
    }

    [Pruefung]
    public static void Fuer_den_Lebenstraum_bricht_einer_sein_Wort()       // P227, P84
    {
        var k = Weltprobe.Neu(40); int er = Dazu(k, Berufe.Reich, 200000, new[] { "mag große Höhe", "mag Himalaya", "waghalsig" }, 9), klein = Dazu(k, Berufe.Reich, 90000, koennen: 8), gross = Dazu(k, Berufe.Reich, 900000, koennen: 9); foreach (int x in new[] { klein, gross }) k.Beziehungen.LerntKennen(er, x, Kennenlernort.Klettergarten); k.Planung.SetzeTraum(er, new Vorsatz(1, Everest));
        string zug = k.Regeln.Berge.Alle.First(b => b.Id.Contains(Zugspitze)).Id; var tour = k.Fahrten.Plane(new Fahrtplan("pruefung", Fahrtart.Tour, zug, "", klein, new[] { klein, er }, T(1963, 4, 20), 5)).Fahrt!; WortGebrochen? wort = null; bool ja = false; k.Verteiler.Hoere<WortGebrochen>("pruefung", m => wort = m); k.Verteiler.Hoere<Zugesagt>("pruefung", m => ja |= m.Wer == er && m.Fragt == gross);
        var z = k.Planung.BesseresAngebot(er, tour, Everest, "", 5000); k.Planung.Frage(er, gross, Everest, T(1963, 3, 10), T(1963, 6, 10), "planung/dazu", 0); Weltprobe.Laufe(k, k.Heute.AddDays(1)); Ist.Gleich(Angebotsantwort.Wechselt, z, "das Neue ist größer"); Ist.Wahr(ja && wort is { Gegen: var g, Mal: .5 } && g == klein, $"er sagt zu und bricht sein Wort, mehr als drei Monate vorher nur halb ({ja}, {wort})"); Ist.Wahr(!tour.Leute.Contains(er), "bei der kleinen Tour ist er nicht mehr dabei");
    }

    [Pruefung]
    public static void Wer_nicht_leiten_kann_sucht_jemanden_der_dorthin_faehrt()       // P235, P241
    {
        int mitgesucht = 0, exped = 0; for (int saat = 1; saat <= 4 && mitgesucht == 0; saat++) { var k = Weltprobe.Neu(300, saat); k.Verteiler.Hoere<FahrtGeplant>("pruefung", m => { if (m.Fahrt.Art != Fahrtart.Expedition || m.Fahrt.Von != "planung") return; exped++; foreach (int w in m.Fahrt.Leute) if (w != m.Fahrt.Leiter && !k.Beziehungen.Kennt(m.Fahrt.Leiter, w)) mitgesucht++; }); Weltprobe.Laufe(k, T(1964, 7, 1)); } Console.WriteLine($"  {exped} Expeditionen, {mitgesucht} Leute dabei, die den Leiter vorher nicht kannten"); Ist.Wahr(exped > 0 && mitgesucht > 0, "auch Fremde finden zusammen");
    }

    [Pruefung]
    public static void Mit_offenen_Fragen_geht_es_nach_dem_Laden_genau_gleich_weiter()
    {
        // Anderthalb Jahre mit Spieler, der immer nimmt, was seine Figur vorschlägt. Einmal am Stück, einmal alle zwei Monate gespeichert und geladen, solange Fragen offen sind
        var gefragt = new SortedDictionary<string, int>(StringComparer.Ordinal); int touren = 0; string Lauf(bool laden)
        {
            var k = MitSpieler(80); for (var bis = T(1963, 2, 1); bis < T(1964, 7, 1); bis = bis.AddMonths(1)) { while (k.Heute < bis) k.Weiter(1); if (laden && bis.Month % 2 == 0) k = Weltprobe.NeuGeladen(k, MitFragen); foreach (var f in k.Fragen.Offen.ToArray()) { if (laden) gefragt[f.Art] = gefragt.GetValueOrDefault(f.Art) + 1; Satz(k, f.Text); foreach (var a in f.Antworten) Satz(k, a); k.Fragen.Beantworte(f.Nr, f.Vorschlag); } } touren = k.Ruhm.TourenVon(k.Spieler).Count; return Weltprobe.Stand(k);
        }
        string mit = Lauf(true); Console.WriteLine("  " + string.Join(", ", gefragt.Select(g => g.Key + " " + g.Value)) + $", {touren} Touren"); Ist.Wahr(gefragt.Keys.Count(x => x.StartsWith("planung/", StringComparison.Ordinal)) >= 2 && touren >= 2, "der Spieler wird gefragt und fährt"); Ist.Gleich(mit, Lauf(false), "mit und ohne Laden");
    }
}
