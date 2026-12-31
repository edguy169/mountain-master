using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Tests.Karriere.Geld;

namespace MountainMaster.Tests.Karriere.Fix11;

/// <summary>Die Funde bei der Planung aus RED4-K: F5 bis F8, F11, F15, F18 und F19.</summary>
public static class PlanungFundeTests
{
    private const string Eiger = Geldprobe.Eiger, Everest = Geldprobe.Everest, Matterhorn = "OBJ_ALPS_PENNINE_ALPS_VALAIS_ALPS_MATTERHORN", MontBlanc = "OBJ_ALPS_MONT_BLANC_MASSIF_MONT_BLANC";
    private static object Kopf(Karrierewelt k, int wer) => Innen.Feld<System.Collections.IDictionary>(k.Planung, "_kopf")[wer]!;
    private static System.Collections.IList Kleine(Karrierewelt k, int wer) => Innen.Feld<System.Collections.IList>(Kopf(k, wer), "Kleine");
    private static object Ziel(int nr, int seit, string berg = "") { var t = typeof(Karrierewelt).Assembly.GetType("MountainMaster.Kern.Karriere.Planung.Vorsatzstand")!; var v = System.Runtime.CompilerServices.RuntimeHelpers.GetUninitializedObject(t); Innen.Setze(v, "Nr", nr); Innen.Setze(v, "Berg", berg); Innen.Setze(v, "Route", ""); Innen.Setze(v, "Zahl", 1); Innen.Setze(v, "Seit", seit); Innen.Setze(v, "Geschafft", new List<(string Was, int Tag)>()); return v; }
    private static int[] Nummern(Karrierewelt k, int wer) => Kleine(k, wer).Cast<object>().Select(v => Innen.Feld<int>(v, "Nr")).ToArray();
    private static int Dazu(Karrierewelt k, int koennen, int geld, string[]? wesen = null, int alter = 30, string beruf = "WEALTHY", string land = "GERMAN", string ort = "München") { var x = Geldprobe.Mensch(k.Kern, land, ort, alter, wesen ?? Array.Empty<string>()); for (int i = 0; i < 10; i++) x.Koennen[i] = (byte)koennen; k.Bestand.Nimm(x); ((Kern.Karriere.Geld.Geldthema)k.Geld).BeginneMit(x.Nummer, beruf, geld); return x.Nummer; }
    private static int[] Fragbare(Karrierewelt k, int wer) => ((IEnumerable<int>)Innen.Rufe(k.Planung, "Fragbare", wer, "")!).ToArray();
    private static void Denkt(Karrierewelt k, int wer) => Innen.Tue(k, k.Planung, "Nachdenken", wer);

    // ---- F5 ----

    [Pruefung]
    public static void Was_jemand_drei_Jahre_nicht_angeht_hat_er_nicht_mehr_vor()
    {
        var k = Weltprobe.Neu(100); int wer = Dazu(k, 7, 9000, new[] { "mag Alpen", "ehrgeizig" }); var l = Kleine(k, wer); l.Clear(); l.Add(Ziel(55, k.Heute.DayNumber - 4 * 365)); l.Add(Ziel(60, k.Heute.DayNumber - 300)); Denkt(k, wer); var nr = Nummern(k, wer); Ist.Gleich(2, nr.Length, "zwei kleine Ziele"); Ist.Wahr(!nr.Contains(55), "das alte ist weg"); Ist.Wahr(nr.Contains(60), "das neue bleibt");
    }

    [Pruefung]
    public static void Fuer_ein_Winterziel_plant_man_eine_Tour_im_Winter()
    {
        var k = Weltprobe.Neu(100); Weltprobe.Laufe(k, new DateOnly(1963, 9, 1)); int winter = 0; for (int i = 0; i < 12; i++)
        {
            int wer = Dazu(k, 8, 20000, new[] { "mag Alpen", "mag Winter", "stur" }); var l = Kleine(k, wer); l.Clear(); l.Add(Ziel(71, k.Heute.DayNumber)); l.Add(Ziel(70, k.Heute.DayNumber)); Denkt(k, wer); if (k.Planung.Jahresplan(wer).Any(p => p.Art == Vorhabenart.Tour && p.Ziel.Length > 0 && k.Regeln.Jahreszeiten.Winterbegehung(k.Regeln.Berge[p.Ziel].Breite, p.Ab.AddDays(p.Tage / 3)))) winter++;
        }
        Console.WriteLine($"  {winter} von 12 planen eine Tour im Winter"); Ist.Wahr(winter >= 6, "die meisten planen es: " + winter);
    }

    [Pruefung]
    public static void Ein_grosses_Projekt_geschafft_heisst_etwas_zu_Ende_gebracht()
    {
        var k = Weltprobe.Neu(100); int wer = Dazu(k, 7, 9000); Innen.Setze(Kopf(k, wer), "Stufe", 4); var l = Kleine(k, wer); l.Clear(); l.Add(Ziel(152, k.Heute.DayNumber)); l.Add(Ziel(157, k.Heute.DayNumber)); var geschafft = new List<int>(); k.Verteiler.Hoere<ZielErreicht>("pruefung", m => { if (m.Wer == wer) geschafft.Add(m.Ziel.Nr); });
        string route = k.Fern.Routen(Eiger).First(r => r.Bekannt && r.Fels >= 5).Id; var f = k.Fahrten.Plane(new Fahrtplan("planung", Fahrtart.Tour, Eiger, route, wer, new[] { wer }, k.Heute.AddDays(3), 5)).Fahrt!; k.Verteiler.Schritt(() => k.Verteiler.Melde(new VomBergZurueck(f, new Bergergebnis(new[] { wer }, k.Heute, route)))); Ist.Wahr(geschafft.Contains(152), "das große Projekt zählt"); Ist.Wahr(!geschafft.Contains(157), "gerettet hat er niemanden");
    }

    [Pruefung]
    public static void Mit_Schueler_oder_Rivalen_gibt_es_die_Ziele_dazu()
    {
        var k = Weltprobe.Neu(200); int ich = Dazu(k, 7, 9000), er = Dazu(k, 7, 9000, alter: 32); var nur = (string was) => (bool)Innen.Rufe(k.Planung, "Nur", ich, Suche(k, was))!; Ist.Wahr(!nur("112") && !nur("128"), "ohne Rivale und Schüler nicht");
        k.Beziehungen.LerntKennen(ich, er, Kennenlernort.Tour); k.Beziehungen.VerliertGegen(ich, er, Verlorenart.Unfair); k.Beziehungen.VerliertGegen(ich, er, Verlorenart.Unfair); Ist.Wahr(k.Beziehungen.Rivalen(ich).Contains(er), "Rivale"); int stark = k.Bestand.Lebende.Select(p => p.Nummer).MaxBy(k.Ruhm.Ansehen); k.Beziehungen.LerntKennen(ich, stark, Kennenlernort.Tour); k.Beziehungen.VerliertGegen(ich, stark, Verlorenart.Unfair); k.Beziehungen.VerliertGegen(ich, stark, Verlorenart.Unfair); Ist.Wahr(nur("112"), "besser als der Rivale");
        int mentor = k.Bestand.Lebende.Select(p => p.Nummer).First(w => w != ich && w != er && k.Bestand[w].Art == Personenart.Kletterer); Innen.Tue(k, k.Beziehungen, "Nimm", mentor, ich); Ist.Wahr((bool)Innen.Rufe(k.Planung, "Nur", mentor, Suche(k, "128"))!, "einen Jungen groß machen");
    }
    private static object Suche(Karrierewelt k, string nr) => Innen.Feld<object>(Innen.Rufe(Innen.Feld<object>(k.Planung, "R"), "Ziel", int.Parse(nr))!, "Suche");

    // ---- F6 und F7 ----

    [Pruefung]
    public static void Man_sucht_was_etwas_schwerer_ist_als_das_eigene_Koennen()       // P55, P217
    {
        var k = Weltprobe.Neu(400); int n = 0, schwerer = 0, gleich = 0, leicht = 0; k.Verteiler.Hoere<FahrtGeplant>("pruefung", m =>
        {
            if (m.Fahrt.Von != "planung" || m.Fahrt.Route.Length == 0 || k.Fern.Routen(m.Fahrt.Ziel).FirstOrDefault(r => r.Id == m.Fahrt.Route) is not { } r) return; var x = k.Bestand[m.Fahrt.Leiter].Kletterer; int d = Math.Min(r.Fels > 0 ? x[Faehigkeit.Fels] - r.Fels : 9, r.Eis > 0 ? x[Faehigkeit.Eis] - r.Eis : 9); n++; if (d < 0) schwerer++; else if (d == 0) gleich++; else if (d >= 3) leicht++;
        });
        Weltprobe.Laufe(k, new DateOnly(1964, 7, 1)); Console.WriteLine($"  {n} Fahrten, schwerer {100.0 * schwerer / n:0} %, gleich schwer {100.0 * gleich / n:0} %, drei Punkte leichter und mehr {100.0 * leicht / n:0} %"); Ist.Wahr(schwerer >= n * .15, "etwas Schwereres kommt oft vor"); Ist.Wahr(schwerer + gleich >= n * .5, "die Hälfte fordert ihn wirklich"); Ist.Wahr(leicht <= n * .1, "viel zu Leichtes selten");
    }

    [Pruefung]
    public static void Gespart_wird_auch_drei_Jahre_im_Voraus()       // P217
    {
        // Er muss noch gut zwei Jahre sparen. Bis dahin scheitern viele Termine nur am Geld, der richtige kommt trotzdem dran
        var k = Weltprobe.Neu(60); int gefunden = 0, moeglich = 0; foreach (string berg in new[] { "OBJ_ANDES_PRINCIPAL_CORDILLERA_ACONCAGUA", "OBJ_ALASKA_YUKON_ALASKA_RANGE_DENALI", "OBJ_CAUCASUS_GREATER_CAUCASUS_MOUNT_ELBRUS", "OBJ_NORTH_AMERICA_WESTERN_CORDILLERA_SIERRA_NEVADA_EL_CAPITAN" })
        {
            var g = Kern.Entscheiden.Zielgewicht.Gross; string[] art = { "mag große Höhe", "mag Himalaya", "waghalsig", "ehrgeizig" }; object? Termin(int wer, out Fehlt fehlt) { fehlt = default; var kopf = Kopf(k, wer); var x = Innen.Rufe(k.Planung, "BesteRoute", wer, berg, g, null, 0, false); if (x is null) return null; int tage = k.Planung.Bergtage(berg, ""); var mit = new object?[] { wer, kopf, x, g, 4, tage, 205, 3 * 365, null, 0L }; var r = Innen.Rufe(k.Planung, "Termin", mit); fehlt = mit[8] is Fehlt f ? f : default; return r; }
            int reich = Dazu(k, 9, 400000, art, beruf: "FACTORY_INDUSTRIAL"); if (Termin(reich, out _) is null) { Console.WriteLine("  " + berg + " geht auch mit Geld nicht"); continue; }
            int braucht = (int)Innen.Rufe(k.Planung, "Braucht", reich, berg, k.Regeln.Berge[berg].Hoehe >= 6000 ? Fahrtart.Expedition : Fahrtart.Tour, 4, k.Heute.AddYears(2), k.Planung.Bergtage(berg, ""), null)!, imJahr = (int)(k.Geld.Ueberschuss(reich) * .8 * 12); if (imJahr <= 0 || imJahr * 2.3 > braucht) { Console.WriteLine($"  {berg}: braucht {braucht}, spart {imJahr} im Jahr"); }
            int arm = 0; for (int i = 0; i < 40 && (arm == 0 || k.Geld.Ueberschuss(arm) * .8 * 12 < imJahr * .9); i++) arm = Dazu(k, 9, Math.Max(0, braucht - (int)(imJahr * 2.2)), art, beruf: "FACTORY_INDUSTRIAL");      // er muss so viel sparen können wie der andere, manche geben alles aus
             moeglich++; var t = Termin(arm, out var warum); Console.WriteLine($"  {berg}: braucht {braucht}, hat {k.Geld.Konto(arm)}, spart {imJahr} im Jahr, Termin {t} {(t is null ? warum : "")}"); if (t is not null) gefunden++;
        }
        Ist.Wahr(moeglich >= 2, "genug Berge"); Ist.Gleich(moeglich, gefunden, "jeder bekommt seinen Termin");
    }

    // ---- F8 ----

    [Pruefung]
    public static void Fuer_etwas_Groesseres_springt_auch_mal_einer_ab()       // P227, P84
    {
        var k = Weltprobe.Neu(400); int ab = 0; var alt = new HashSet<int>(); k.Verteiler.Hoere<NichtDabei>("pruefung", m => { if (m.Grund == Ausfallgrund.Abgesagt) ab++; }); int wort = 0; k.Verteiler.Hoere<WortGebrochen>("pruefung", m => wort++); Weltprobe.Laufe(k, new DateOnly(1965, 1, 1)); Console.WriteLine($"  in zwei Jahren {ab} abgesagt, {wort} Mal das Wort gebrochen"); Ist.Wahr(wort > 0, "jemand lässt etwas Kleineres fallen");
    }

    [Pruefung]
    public static void Die_eigene_Figur_wird_auch_gefragt_wenn_sie_schon_etwas_vorhat()
    {
        var k = Weltprobe.Neu(150, 3, WeiterspielenTests.MitFragen, true); WeiterspielenTests.Laufe(k, 5); int ich = k.Spieler, freund = Dazu(k, 7, 9000), anderer = Dazu(k, 7, 9000); k.Beziehungen.LerntKennen(ich, freund, Kennenlernort.Tour); k.Beziehungen.LerntKennen(ich, anderer, Kennenlernort.Tour);
        var ab = k.Heute.AddDays(80); Ist.Wahr(k.Fahrten.Frei(ich, ab.AddDays(-9), ab.AddDays(30)), "frei"); var alt = k.Fahrten.Plane(new Fahrtplan("planung", Fahrtart.Tour, Matterhorn, "", anderer, new[] { anderer, ich }, ab, 5)).Fahrt!; var neu = k.Fahrten.Plane(new Fahrtplan("planung", Fahrtart.Tour, MontBlanc, "", freund, new[] { freund }, ab.AddDays(2), 6)).Fahrt!;
        k.Verteiler.Schritt(() => k.Planung.Frage(ich, freund, neu.Ziel, neu.Abreise, neu.Rueckkehr, "planung/dazu", neu.Nr)); var f = k.Offen("planung/mitkommen"); Ist.Wahr(f is not null, "die Frage kommt"); k.Kern.Texte.WaehleSprache("de"); string ja = k.Kern.Texte.Hole(f!.Antworten[0]); Console.WriteLine("  " + ja); Ist.Wahr(ja.Contains("Matterhorn", StringComparison.Ordinal), "dabei steht, was sie dafür absagt");
        k.Fragen.Beantworte(f.Nr, 0); WeiterspielenTests.Laufe(k, 3); Console.WriteLine($"  alte Fahrt {alt.Stand}, neue Fahrt {neu.Stand} mit {neu.Leute.Count}, frei {k.Fahrten.Frei(ich, neu.Abreise, neu.Rueckkehr, neu)}"); Ist.Wahr(!alt.Leute.Contains(ich), "aus der alten Fahrt ist sie heraus"); Ist.Wahr(neu.Leute.Contains(ich), "bei der neuen ist sie dabei");
    }

    // ---- F11 und F18 ----

    [Pruefung]
    public static void Auf_einen_Weltstar_hoeren_auch_Fremde_im_Ausland()       // P84
    {
        var k = Weltprobe.Neu(300); int star = k.Bestand.Lebende.Where(p => p.Art == Personenart.Kletterer && !Startregeln.Staatskader(p.Kletterer.Land, 1963)).Select(p => p.Nummer).MaxBy(k.Ruhm.Gehoer); string land = k.Bestand[star].Kletterer.Land; var bekannt = k.Beziehungen.Bekannte(star).ToHashSet(); foreach (int x in bekannt.ToArray()) bekannt.UnionWith(k.Beziehungen.Bekannte(x));
        int fremd = 0; for (int i = 0; i < 50; i++) fremd += Fragbare(k, star).Count(x => !bekannt.Contains(x) && k.Bestand[x].Kletterer.Land != land); Console.WriteLine($"  {k.Bestand[star].Name}, Gehör {k.Ruhm.Gehoer(star):0}: in 50 Versuchen {fremd} Unbekannte aus dem Ausland"); Ist.Wahr(k.Ruhm.Gehoer(star) >= 3000, "ein Star"); Ist.Wahr(fremd > 50, "er erreicht sie");
        int keiner = Dazu(k, 5, 1000); for (int i = 0; i < 30; i++) Ist.Wahr(Fragbare(k, keiner).All(x => k.Beziehungen.Kennt(keiner, x) || k.Beziehungen.Bekannte(keiner).Any(b => k.Beziehungen.Kennt(b, x))), "ohne Namen nur über Bekannte");
    }

    [Pruefung]
    public static void Gefragt_wird_zuerst_wer_vom_Charakter_her_passt()       // P84, P204
    {
        var k = Weltprobe.Neu(60); int ich = Dazu(k, 7, 9000, new[] { "gesellig", "streitlustig", "ungeduldig", "ehrgeizig" }), streit = 0, passt = 0; var alle = k.Bestand.Lebende.Where(p => p.Art == Personenart.Kletterer && p.Nummer != ich).Select(p => p.Nummer).ToArray(); double P(int x) => Punkte(k, ich, x); var sortiert = alle.OrderBy(P).ThenBy(x => x).ToArray(); (streit, passt) = (sortiert[0], sortiert[^1]); Ist.Wahr(P(streit) < P(passt), "verschieden passend"); k.Allein(ich, streit, passt);
        foreach (int x in new[] { streit, passt }) { k.Beziehungen.LerntKennen(ich, x, Kennenlernort.Tour); } k.Beziehungen.Aendere(ich, streit, 0, 8); var f = Fragbare(k, ich); Ist.Wahr(k.Beziehungen.Sympathie(ich, streit) > k.Beziehungen.Sympathie(ich, passt), "den Streitbaren mag er etwas mehr"); Ist.Wahr(Array.IndexOf(f, passt) < Array.IndexOf(f, streit), "gefragt wird zuerst, wer passt");
    }
    private static double Punkte(Karrierewelt k, int a, int b) { var r = Innen.Feld<Kern.Karriere.Leute.Leuteregeln>(k.Leute, "R"); return r.Paarpunkte(k.Bestand[a].Kletterer, k.Bestand[b].Kletterer, 1, -2); }

    [Pruefung]
    public static void Ueber_einen_Bekannten_dauert_die_Antwort_doppelt_so_lange()       // P84
    {
        var k = Weltprobe.Neu(150, 3, WeiterspielenTests.MitFragen, true); WeiterspielenTests.Laufe(k, 5); int ich = k.Spieler, freund = Dazu(k, 7, 9000), fremd = Dazu(k, 7, 9000); k.Beziehungen.LerntKennen(ich, freund, Kennenlernort.Tour); int Frist(int wer) { var ab = k.Heute.AddDays(100); var f = k.Fahrten.Plane(new Fahrtplan("planung", Fahrtart.Tour, MontBlanc, "", wer, new[] { wer }, ab, 6)).Fahrt!; k.Verteiler.Schritt(() => k.Planung.Frage(ich, wer, f.Ziel, f.Abreise, f.Rueckkehr, "planung/dazu", f.Nr)); var q = k.Fragen.Offen.Last(x => x.Art == "planung/mitkommen"); return q.Bis.DayNumber - k.Heute.DayNumber; }
        int a = Frist(freund), b = Frist(fremd); Ist.Gleich(2 * a, b, "doppelt so lange");
    }

    // ---- F15 ----

    [Pruefung]
    public static void Mit_Kindern_ist_kein_neuer_Traum_gefaehrlicher_als_die_eigene_Grenze()       // P269
    {
        var k = Weltprobe.Neu(500); Weltprobe.Laufe(k, new DateOnly(1963, 3, 1)); int n = 0, zu = 0, keiner = 0; foreach (int w in k.Bestand.Lebende.Where(p => p.Art == Personenart.Kletterer && k.Beziehungen.Kinder(p.Nummer) > 0 && k.Ruhm.Einstellung(p.Nummer) == Einstellung.VollDabei).Select(p => p.Nummer).ToArray())
        {
            for (int i = 0; i < 5; i++) { if (k.Ruhm.Einstellung(w) != Einstellung.VollDabei) break; Innen.Tue(k, k.Planung, "NeuerTraum", w, Kopf(k, w), 0); if (Innen.Feld<object?>(Kopf(k, w), "Traum") is not { } t) { keiner++; break; } n++; double g = (double)Innen.Rufe(k.Planung, "TraumGefahr", w, Kopf(k, w), t)!, grenze = (double)Innen.Rufe(k.Planung, "Grenze", w, Kern.Karriere.Planung.Planungsregeln.Wesen(k.Bestand[w].Kletterer), Kern.Entscheiden.Zielgewicht.Traum, false)!; if (g > grenze) zu++; }
        }
        Console.WriteLine($"  {n} Träume von Eltern, {zu} zu gefährlich, {keiner} ohne Traum"); Ist.Wahr(n > 100, "genug Träume"); Ist.Gleich(0, zu, "keiner zu gefährlich");
    }
}
