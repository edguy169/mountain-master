using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Planung;
using MountainMaster.Kern.Seiten;
using MountainMaster.Kern.Seiten.Karriere;
using MountainMaster.Tests.Karriere.Expeditionen;
using MountainMaster.Tests.Karriere.Fix11;
using MountainMaster.Tests.Seiten;
using static MountainMaster.Tests.Karriere.Beheben.LueckenBTests;
using static MountainMaster.Tests.Karriere.Beheben.Funde3Tests;

namespace MountainMaster.Tests.Karriere.Beheben;

/// <summary>Planen, Reise und Genehmigung aus der Nachkontrolle (AUFTRAG_WM_NACHFIX, Zeile S6).</summary>
public static class Nachfix6Tests
{
    private const string Pumori = Karrierestart.Pumori;
    private static string S(GanzeTour t, string schluessel, params (string, object)[] w) => t.Kern.Texte.Hole(schluessel, w);
    private static string Wert(GanzeTour t, string schluessel) => Zeile(t, S(t, schluessel));
    private static string Alles(GanzeTour t) => t.Werte.ToJsonString(new System.Text.Json.JsonSerializerOptions { Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping });
    private static int Zahl(string m) => int.Parse(new string(m.Where(char.IsDigit).ToArray()), System.Globalization.CultureInfo.InvariantCulture);
    private static void Seite(GanzeTour t) => Console.WriteLine($"       {t.Seite}: " + string.Join(" | ", Funde3Tests.Zeilen(t.Werte).Select(z => z["name"] + ": " + z["wert"])));
    private static void Suche(GanzeTour t, string berg) { t.Zeig(Karriereseitennamen.Vorhaben); Druecke(t, "neu"); t.Klick("suchen", ("text", berg)); Druecke(t, "berg0"); }
    private static Fahrt Fremde(Karrierewelt k) => k.Expeditionen.Genehmigte(Pumori).First(g => g.Leiter != k.Spieler);

    [Pruefung]
    public static void N25_N26_N27_Wer_zugesagt_bekommt_geht_auf_dessen_Genehmigung()
    {
        var t = Auf(kern => Karrierestart.Bringe(kern, "mitlauf frage")); var k = t.Kern.Karrierewelt!; int ich = k.Spieler; var g = Fremde(k); t.Zeig(Karriereseitennamen.Genehmigung); t.Klick("suchen", ("text", "Pumori")); Druecke(t, "berg_" + Pumori);
        t.Klick("knopf", ("id", "team" + g.Nr)); var q = k.Offen("expeditionen/mitlauf") ?? throw new PruefungFehlt("die Frage kommt"); k.Fragen.Beantworte(q.Nr, 0); t.Zeig(Karriereseitennamen.Genehmigung); t.Klick("suchen", ("text", "Pumori")); Druecke(t, "berg_" + Pumori);
        // N27: Die Anfrage läuft, und ein zweites Mal geht nicht
        Ist.Gleich(S(t, "karriere_fahrt.gefragt"), Grund(t, "team" + g.Nr), "schon gefragt"); Ist.Wahr(k.Expeditionen.MitlaufAntwortBis(g.Nr) > k.Heute, "bis wann er antwortet"); k.Verteiler.Schritt(() => Ist.Wahr(!k.Expeditionen.FrageEigenesTeam(g.Nr, 0), "nicht zweimal")); int ja = 0;
        for (int i = 0; i < 90 && k.Expeditionen.Zugesagt(Pumori) is null; i++) { if (k.Offen("expeditionen/mitlauf") is { } gegen) { k.Fragen.Beantworte(gegen.Nr, 0); ja++; } k.Weiter(1); } Ist.Wahr(k.Expeditionen.Zugesagt(Pumori) is not null, "er sagt zu"); Expeditionsprobe.Raeume(k);
        // N26: Schon vor dem Planen steht, auf wessen Genehmigung es geht und was es kostet
        t.Zeig(Karriereseitennamen.Genehmigung); t.Klick("suchen", ("text", "Pumori")); Druecke(t, "berg_" + Pumori); Druecke(t, "zusage" + g.Nr); Seite(t); string permit = Wert(t, "karriere_tour.genehmigung"), name = k.Bestand[g.Leiter].Kletterer.Nachname; Ist.Wahr(permit.Contains(name, StringComparison.Ordinal), permit); int vorher = Zahl(Wert(t, "karriere_tour.kosten"));
        Ist.Wahr(!Alles(t).Contains(S(t, "karriere_planung.fehlt_genehmigung"), StringComparison.Ordinal), "es fehlt keine Genehmigung");
        t.Klick("knopf", ("id", "planen")); var f = k.Fahrten.Von(ich).First(x => x.Ziel == Pumori); Console.WriteLine("       offen: " + string.Join(", ", k.Fragen.Offen.Select(x => x.Art))); Ist.Wahr(k.Offen("expeditionen/leer") is null && k.Offen("expeditionen/antrag") is null, "niemand fragt nach der Genehmigung"); Ist.Wahr(k.Expeditionen.DarfLos(f.Nr), "sie gilt"); Ist.Gleich(g.Nr, k.Expeditionen.Mitlauf(f.Nr)!.Value.Dach, "die des anderen");
        Expeditionsprobe.Raeume(k); t.Zeig(Karriereseitennamen.Fahrt); Seite(t); Ist.Gleich(vorher, Zahl(Wert(t, "karriere_fahrt.fuer_dich")), "dasselbe wie beim Planen"); for (int i = 0; i < 30; i++) { k.Weiter(1); foreach (var x in k.Fragen.Offen.ToArray()) k.Fragen.Beantworte(x.Nr, x.OhneAntwort); } Ist.Gleich(Fahrtstand.Geplant, f.Stand, "nach 14 Tagen wird nichts abgesagt");
    }

    [Pruefung]
    public static void N25_Passt_der_Plan_nicht_bleibt_die_Zusage_und_er_erfaehrt_warum()
    {
        var kern = KletterHilfe.Neu(7); var k = Karrierestart.Bringe(kern, "mitlauf frage"); int ich = k.Spieler; var g = Fremde(k); k.Verteiler.Schritt(() => k.Expeditionen.FrageEigenesTeam(g.Nr, 0)); k.Fragen.Beantworte(k.Offen("expeditionen/mitlauf")!.Nr, 0); for (int i = 0; i < 90 && k.Expeditionen.Zugesagt(Pumori) is null; i++) { if (k.Offen("expeditionen/mitlauf") is { } gegen) k.Fragen.Beantworte(gegen.Nr, 0); k.Weiter(1); } Expeditionsprobe.Raeume(k);
        var z = k.Expeditionen.Zusage(ich, Pumori, g.Route, g.Abreise, 1, 30)!; Ist.Gleich("", z.Grund, "mit einem Monat passt es"); int wochen = k.Expeditionen.Genehmigung(ich, Pumori, g.Abreise, 1).Wochen; Console.WriteLine($"       {z}, {wochen} Wochen"); if (wochen == 0) return; Ist.Gleich("dauer", k.Expeditionen.Zusage(ich, Pumori, g.Route, g.Abreise, 1, wochen * 7 + 1)!.Grund, "zu lang");
        Fahrt? f = null; k.Verteiler.Schritt(() => f = k.Planung.Plane(ich, new Tourvorschlag(Vorhabenart.Tour, Pumori, g.Route, g.Abreise, wochen * 7 + 7, 0, Array.Empty<int>()))); Ist.Wahr(f is not null && !k.Expeditionen.DarfLos(f.Nr), "zu lang, gilt nicht"); Ist.Wahr(k.Expeditionen.Zugesagt(Pumori) is not null, "die Zusage bleibt"); Ist.Wahr(k.Offen("expeditionen/leer") is not null, "er wird gefragt");
    }

    [Pruefung]
    public static void F29_Im_Auto_eines_anderen_kostet_es_ueberall_dasselbe()
    {
        int autos = 0; foreach (string berg in new[] { "Zugspitze", "Watzmann", "Eiger" })
        {
            var t = Auf(kern => { var (k, _, fr) = Karrierestart.Welt(kern, geld: 200000); foreach (int w in fr) { k.Bestand[w].Kletterer.Heimat = "München"; Haushaltsauto(k, w); } return k; }); var k = t.Kern.Karrierewelt!; int ich = k.Spieler; while (k.Heute < new DateOnly(1963, 6, 10)) { k.Weiter(1); foreach (var q in k.Fragen.Offen.ToArray()) k.Fragen.Beantworte(q.Nr, q.OhneAntwort); } Suche(t, berg); { var z = Funde3Tests.Zeilen(t.Werte).First(x => x["name"]!.GetValue<string>() == S(t, "karriere_tour.abreise")); for (int i = 0; i < 5; i++) t.Klick("zeile_aendern", ("zeile", z["id"]!.GetValue<string>()), ("richtung", 1)); }
            foreach (var x in Knoepfe(t.Werte).Where(x => x["id"]!.GetValue<string>().StartsWith("mit", StringComparison.Ordinal) && x["grund"]!.GetValue<string>().Length == 0).Take(1).ToArray()) Druecke(t, x["id"]!.GetValue<string>());
            Seite(t); int plan = Zahl(Wert(t, "karriere_tour.kosten")); Druecke(t, "planen"); var f = k.Fahrten.Von(ich).First(); Seite(t); Ist.Gleich(plan, Zahl(Wert(t, "karriere_fahrt.fuer_dich")), berg + ": beim Planen und danach"); int reise = 0; bool auto = false; var mit = "";
            for (int i = 0; i < 300 && f.Stand == Fahrtstand.Geplant; i++) { reise = k.Planung.WasKostetEs(ich, f).Reise; auto = k.Zeit.Reisewege(f)!.Hin.First(z => z.An).Fahrer > 0; mit = string.Join(" ", f.Leute); k.Weiter(1); foreach (var q in k.Fragen.Offen.ToArray()) k.Fragen.Beantworte(q.Nr, q.OhneAntwort); } int gezahlt = -k.Geld.Buchungen(ich).Where(x => x.Was == "Reise" && x.Tag >= f.Abreise).Sum(x => x.Betrag); Console.WriteLine($"       {berg}: Reise {reise}, abgebucht {gezahlt}, {f.Leute.Count} Leute, im Auto {auto}"); if (auto) autos++; if (mit != string.Join(" ", f.Leute)) continue; /* einer ist am letzten Tag abgesprungen */ Ist.Gleich(reise, gezahlt, berg + ": abgebucht");
        }
        Ist.Wahr(autos > 0, "mindestens einmal im Auto eines anderen");
    }
    private static void Haushaltsauto(Karrierewelt k, int w) { var g = Innen.Rufe(Innen.Feld<object>(k.Geld, "_geld"), "get_Item", w)!; Innen.Setze(g, "Fahrzeug", Fahrzeug.GrossesAuto); }

    [Pruefung]
    public static void N4_Kosten_und_Kaufknopf_rechnen_gleich()
    {
        var t = Auf(kern => { var (k, ich, _) = Karrierestart.Welt(kern, geld: 200000); var g = Innen.Rufe(Innen.Feld<object>(k.Geld, "_geld"), "get_Item", ich)!; ((System.Collections.IList)Innen.Feld<object>(g, "Sachen")).Clear(); return k; }); var k = t.Kern.Karrierewelt!; Suche(t, "Eiger"); Seite(t); int vorher = Zahl(Wert(t, "karriere_tour.kosten")); var kauf = Knopf(t, "kaufen"); int preis = Zahl((kauf["text"] ?? kauf["name"])!.GetValue<string>()); int konto = k.Geld.Konto(k.Spieler); Druecke(t, "kaufen"); Ist.Gleich(preis, konto - k.Geld.Konto(k.Spieler), "der Knopf"); Seite(t); int danach = Zahl(Wert(t, "karriere_tour.kosten")); Console.WriteLine($"       {vorher} minus {preis} ist {danach}"); Ist.Gleich(vorher - preis, danach, "die Kosten enthalten genau den Kauf");
    }

    [Pruefung]
    public static void N6_N7_N8_Krank_kurz_vor_der_Abreise()
    {
        var t = Auf(kern => Karrierestart.Welt(kern, geld: 200000).K); var k = t.Kern.Karrierewelt!; int ich = k.Spieler; while (k.Heute < new DateOnly(1963, 6, 3)) { k.Weiter(1); foreach (var q in k.Fragen.Offen.ToArray()) k.Fragen.Beantworte(q.Nr, q.OhneAntwort); }
        // Ein Bruch, mit dem man noch gehen kann, wenn man es will
        k.Verteiler.Schritt(() => k.Leute.Verletze(ich, k.Heute.AddDays(20), 2)); Ist.Wahr(k.Leute.KannKlettern(ich), "er dürfte trotzdem"); Suche(t, "Matterhorn"); var ab = k.Heute.AddDays(1); Fahrt? f = null; k.Verteiler.Schritt(() => f = k.Fahrten.Plane(new Fahrtplan("planung", Fahrtart.Tour, Karrierestart.Matterhorn, "", ich, new[] { ich }, ab, 3)).Fahrt); Ist.Wahr(k.Offen("leute/verletzt_los") is not null, "er wird gleich gefragt");
        // Was schon fällig ist, trägt kein Datum von gestern
        t.Zeig(Karriereseitennamen.Vorhaben); Druecke(t, Knoepfe(t.Werte).First(x => x["id"]!.GetValue<string>().EndsWith(f!.Nr.ToString(System.Globalization.CultureInfo.InvariantCulture), StringComparison.Ordinal))["id"]!.GetValue<string>()); Ist.Gleich(S(t, "karriere_fahrt.zahltag_heute"), Wert(t, "karriere_fahrt.zahltag"), "jetzt fällig"); k.Fragen.Beantworte(k.Offen("leute/verletzt_los")!.Nr, 1); Ist.Gleich(Fahrtstand.Geplatzt, f!.Stand, "abgesagt");
        // Im Krankenhaus kommt er nicht los, und das steht da
        k.Verteiler.Schritt(() => k.Leute.Erkrankt(ich, Zustandsart.Lungenentzuendung, Stufe.Schwer)); foreach (var q in k.Fragen.Offen.ToArray()) k.Fragen.Beantworte(q.Nr, 0); Console.WriteLine($"       krank bis {k.Leute.KrankBis(ich)}, kann klettern {k.Leute.KannKlettern(ich)}"); Ist.Wahr(!k.Leute.KannLos(ich, k.Heute.AddDays(1)), "morgen nicht"); var bis = k.Leute.KrankBis(ich)!.Value; Ist.Wahr(k.Leute.KannLos(ich, bis), "gesund geht es"); Suche(t, "Matterhorn"); while (k.Heute.AddDays(8) is var w && true) { var z = Funde3Tests.Zeilen(t.Werte).First(x => x["name"]!.GetValue<string>() == S(t, "karriere_tour.abreise")); string vor = Alles(t); t.Klick("zeile_aendern", ("zeile", z["id"]!.GetValue<string>()), ("richtung", -1)); if (vor == Alles(t)) break; } Seite(t); Ist.Wahr(Wert(t, "karriere_zuhause.gesundheit").Length > 1, "die Gesundheit steht da");
        // Allein sagt niemand, dass die anderen ohne einen fahren
        Fahrt? a = null; k.Verteiler.Schritt(() => a = k.Fahrten.Plane(new Fahrtplan("planung", Fahrtart.Tour, Karrierestart.Matterhorn, "", ich, new[] { ich }, k.Heute.AddDays(1), 3)).Fahrt); var gehoert = new List<string>(); for (int i = 0; i < 5 && a!.Stand == Fahrtstand.Geplant; i++) foreach (var h in k.Weiter(1).Halte) if (h.Text is { } x) gehoert.Add(x.Schluessel); Console.WriteLine("       " + string.Join(", ", gehoert)); Ist.Gleich(Fahrtstand.Geplatzt, a!.Stand, "er kann nicht"); Ist.Wahr(gehoert.Contains("karriere_planung.allein_nicht_gesund") && !gehoert.Any(x => x.StartsWith("karriere_planung.ohne_dich", StringComparison.Ordinal)), "ohne andere");
    }

    [Pruefung]
    public static void N10_Im_Staatskader_zahlt_und_entscheidet_der_Staat()
    {
        var t = Auf(kern => { var k = Karrierestart.Welt(kern).K; var x = k.Bestand[k.Spieler].Kletterer; (x.Land, x.Heimat) = ("CHINESE", "Peking"); return k; }); var k = t.Kern.Karrierewelt!; Ist.Wahr(k.Geld.ImKader(k.Spieler), "im Kader"); Suche(t, "Matterhorn"); Seite(t); Ist.Gleich(S(t, "karriere_tour.gen_staat"), Wert(t, "karriere_tour.genehmigung"), "die Genehmigung"); Ist.Gleich(S(t, "karriere_tour.zahlt_staat"), Wert(t, "karriere_tour.kosten"), "das Geld"); Ist.Gleich("-", Wert(t, "karriere_tour.hast_du"), "kein 0 M"); Ist.Wahr(!Alles(t).Contains(S(t, "karriere_planung.fehlt_genehmigung"), StringComparison.Ordinal), "kein Widerspruch");
    }

    [Pruefung]
    public static void N19_Fracht_heisst_nicht_wie_die_eigene_Reise()
    {
        var t = Auf(kern => { var (k, ich, fr) = Karrierestart.Welt(kern, geld: 200000); Karrierestart.Plane(k, ich, Pumori, Fahrtart.Expedition, fr.Append(ich).ToArray()); return k; }); var k = t.Kern.Karrierewelt!; t.Zeig(Karriereseitennamen.Vorhaben); var f = k.Fahrten.Von(k.Spieler).First(); Druecke(t, Knoepfe(t.Werte).First(x => x["id"]!.GetValue<string>().EndsWith(f.Nr.ToString(System.Globalization.CultureInfo.InvariantCulture), StringComparison.Ordinal))["id"]!.GetValue<string>()); t.Zeig(Karriereseitennamen.Leiten); Seite(t); Ist.Wahr(Wert(t, "karriere_leiten.fracht") != "-" || Wert(t, "karriere_leiten.fracht_helfer") != "-", "Fracht");
    }

    [Pruefung]
    public static void N43_Auch_unterwegs_steht_wer_auf_der_Genehmigung_mitkommt()
    {
        foreach (string szene in new[] { "mitlauf", "mitlauf_leiter" })
        {
            var t = Auf(kern => Karrierestart.Bringe(kern, szene)); var k = t.Kern.Karrierewelt!; var f = k.Fahrten.Laufende(k.Spieler)!; t.Zeig(Karriereseitennamen.Reise); bool da = ((JsonArray)t.Werte["bloecke"]!).Any(b => b!["id"]!.GetValue<string>() == "mitlauf"); Console.WriteLine($"       {szene} {f.Stand}: " + string.Join(", ", ((JsonArray)t.Werte["bloecke"]!).Select(b => b!["id"] + " " + b["titel"]))); Ist.Wahr(da, szene + " bei der Ankunft");
            Druecke(t, "zum_berg"); Console.WriteLine("       Marsch: " + string.Join(", ", ((JsonArray)t.Werte["bloecke"]!).Select(b => b!["id"] + " " + b["titel"]))); Ist.Wahr(((JsonArray)t.Werte["bloecke"]!).Any(b => b!["id"]!.GetValue<string>() == "mitlauf"), szene + " auf dem Marsch");
        }
    }

    [Pruefung]
    public static void BF14_Keiner_kann_vorsteigen_steht_in_der_Einladung_und_am_Berg()
    {
        var t = Auf(kern => { var (k, ich, fr) = Karrierestart.Welt(kern, koennen: 2); string schwer = k.Fern.Routen(Karrierestart.Eiger).Where(r => r.Bekannt).OrderByDescending(r => r.Fels + r.Eis).First().Id; Fahrt? f = null; k.Verteiler.Schritt(() => f = k.Fahrten.Plane(new Fahrtplan("planung", Fahrtart.Tour, Karrierestart.Eiger, schwer, fr[0], new[] { fr[0] }, k.Heute.AddDays(30), 4)).Fahrt); Ist.Wahr(!k.Planung.KannVor(new[] { ich, fr[0] }, f!.Ziel, schwer), "zu schwer für beide"); k.Verteiler.Schritt(() => k.Fragen.Stelle("planung/mitkommen", TextRef.Von("karriere_planung.keiner_vor"), new[] { TextRef.Von("karriere_planung.antwort_nein"), TextRef.Von("karriere_planung.antwort_nein") }, 0, 1, k.Heute.AddDays(5), fr[0], f.Nr, f.Ziel + "|expeditionen/antwort")); return k; }); var k = t.Kern.Karrierewelt!; string satz = S(t, "karriere_planung.keiner_vor");
        var q = k.Offen("planung/mitkommen")!; t.Zeig(Karriereseitennamen.Post); foreach (var x in Knoepfe(t.Werte).Where(x => x["id"]!.GetValue<string>().EndsWith(q.Nr.ToString(System.Globalization.CultureInfo.InvariantCulture), StringComparison.Ordinal)).Take(1).ToArray()) Druecke(t, x["id"]!.GetValue<string>()); Seite(t); Ist.Wahr(Funde3Tests.Zeilen(t.Werte).Any(z => z["unten"]?.ToString() == satz), "in der Einladung");
        var f2 = k.Fahrten.Finde((int)q.Zahl)!; k.Verteiler.Schritt(() => Ist.Wahr(k.Fahrten.Dazu(f2, k.Spieler), "er kommt mit")); foreach (var x in k.Fragen.Offen.ToArray()) k.Fragen.Beantworte(x.Nr, x.OhneAntwort); Bis(k, f2, Fahrtstand.AmBerg); t.Zeig(Karriereseitennamen.Reise); Seite(t); Ist.Wahr(Funde3Tests.Zeilen(t.Werte).Any(z => z["unten"]?.ToString() == satz), "auf der Reiseseite am Berg");
    }

    [Pruefung]
    public static void EN8_Ein_Wochenendziel_wird_als_Wochenende_geplant()
    {
        var t = Auf(kern => Karrierestart.Welt(kern, geld: 200000).K); var k = t.Kern.Karrierewelt!; t.Zeig(Karriereseitennamen.Vorhaben); Druecke(t, "neu"); int tage = Zahl(Funde3Tests.Zeilen(t.Werte).First(z => z["knoepfe"]!.ToJsonString().Contains("\"woche0\"", StringComparison.Ordinal))["wert"]!.GetValue<string>()); Druecke(t, "woche0"); Seite(t); Ist.Gleich(tage, Zahl(Wert(t, "karriere_tour.bergtage")), "so viele Klettertage"); Ist.Wahr(!Alles(t).Contains("4 weeks", StringComparison.Ordinal), "keine vier Wochen Frist");
        Ist.Wahr(Knoepfe(t.Werte).Any(x => x["id"]!.GetValue<string>().StartsWith("mit", StringComparison.Ordinal) && x["grund"]!.GetValue<string>().Length == 0), "man kann noch jemanden fragen");
    }

    [Pruefung]
    public static void EN13_Kein_Schiff_wenn_schon_der_Weg_zum_Hafen_weiter_ist()
    {
        var kern = KletterHilfe.Neu(7); var k = Karrierestart.Welt(kern).K; var r = new MountainMaster.Kern.Karriere.Zeit.Reiseregeln(k.Regeln.Daten); var tag = new DateOnly(1963, 6, 1); var kathmandu = new MountainMaster.Kern.Karriere.Zeit.Reisepunkt("Kathmandu", "Nepal", 27.7, 85.3); var everest = k.Regeln.Berge.Alle.First(b => b.Name == "Mount Everest"); var ziel = new MountainMaster.Kern.Karriere.Zeit.Reisepunkt("Everest", "Nepal", everest.Breite, everest.Laenge);
        Ist.Wahr(r.Angebote(kathmandu, ziel, tag).All(a => a.Art != Reiseart.Schiff), "kein Schiff im Land"); var da = r.Angebote(r.Heimat("München")!, ziel, tag); Console.WriteLine("       " + string.Join(", ", da.Select(a => $"{a.Art} {a.Preis} M {a.Tage} Tage {a.Hafen} {a.Zielhafen}"))); Ist.Wahr(da.Any(a => a.Art == Reiseart.Schiff), "aus Europa fährt es weiter"); Ist.Wahr(r.Angebote(r.Heimat("München")!, new("Yosemite", "USA", 37.7, -119.6), tag).Any(a => a.Art == Reiseart.Schiff), "nach Amerika auch");
    }
}
