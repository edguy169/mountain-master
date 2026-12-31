using MountainMaster.Kern;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Geld;
using MountainMaster.Kern.Welt;
using static MountainMaster.Tests.Karriere.Geld.Geldprobe;

namespace MountainMaster.Tests.Karriere.Geld;

/// <summary>Ausrüstung kaufen (WM5.3) und was eine Fahrt kostet: Markt, Zustand, flicken, Bilder, Kasse.</summary>
public static class AusruestungTests
{
    [Pruefung]
    public static void Markt_wie_in_Muenchen_1980_und_was_es_wo_gibt()
    {
        var r = Neu().G.R;
        int[] P(string land, int jahr, string teil) => r.Angebote(land, jahr).Where(a => a.Teil == teil).Select(a => a.Preis).ToArray();
        Ist.Folge(new[] { 90, 63, 45 }, P("Deutschland", 1980, "seil"), "Seil neu, altes Modell und gebraucht (P141)");
        Ist.Folge(new[] { 220, 70, 35 }, P("Deutschland", 1980, "felssicherung"), "Felssicherung");
        Ist.Folge(new[] { 40, 20 }, P("Deutschland", 1980, "steigeisen"), "Steigeisen");
        string M(string land, int jahr, string teil) => r.Angebote(land, jahr).FirstOrDefault(a => a.Teil == teil)?.Modell ?? "nichts";
        Ist.Gleich(("fels_1963", "eis_1963"), (M("Chile", 1970, "felssicherung"), M("Chile", 1970, "eisgeraete")), "zehn Jahre alt, 1970");
        Ist.Gleich(("seil_1963", "fels_1970", "daune", "haengematte", "nichts"), (M("Chile", 1980, "seil"), M("Chile", 1980, "felssicherung"), M("Chile", 1980, "schlafsack"), M("Chile", 1980, "schlafplatz"), M("Chile", 1980, "suchgeraet")), "zehn Jahre alt, 1980");
        Ist.Gleich("portaledge", M("Pakistan", 1990, "schlafplatz"), "1990 Portaledge ohne Sturmzelt");
        Ist.Gleich("seil_1980", M("Pakistan", 2000, "seil"), "2000 noch die Modelle von 1980");
        Ist.Gleich((0, 6, 0), (r.Angebote("Nepal", 1963).Count, r.Angebote("Indien", 1963).Count, r.Angebote("Russland", 1975).Count), "nichts in Nepal, nur sechs gebrauchte Teile in Indien, nichts in der Sowjetunion");
        Ist.Wahr(r.Angebote("Indien", 1963).All(a => a.Gebraucht), "alles gebraucht");
    }

    [Pruefung]
    public static void Kaufen_flicken_verkaufen_und_bestellen()
    {
        var p = Neu();
        var g = p.G;
        int w = p.Dazu(Berufe.Hilfsarbeit, 1000), nepal = p.Dazu(Berufe.Hilfsarbeit, 1000, "NEPALESE", "Kathmandu");
        Marktangebot A(string teil, bool gebraucht = false) => g.Markt(w).First(a => a.Teil == teil && a.Gebraucht == gebraucht);
        Ist.Wahr(!g.Hat(w, "eisgeraete") && g.Kaufe(w, A("eisgeraete")) && g.Hat(w, "eisgeraete"), "Eisgeräte gekauft");
        Ist.Gleich(930, g.Konto(w), "70 M");
        var tour = g.FuerDenBerg(w);
        tour["eisgeraete"]!.Zustand = Geraetezustand.Angeschlagen;
        g.NachDerTour(w, tour);
        Ist.Wahr(g.Ausruestung(w).Single(s => s.Teil == "eisgeraete") is { Zustand: Geraetezustand.Angeschlagen, Verkaufswert: 0 }, "angeschlagen vom Berg zurück, das kauft keiner");
        Ist.Wahr(g.Flicke(w, "eisgeraete") && g.Ausruestung(w).Single(s => s.Teil == "eisgeraete").Verkaufswert == 35, "geflickt, für die Hälfte zu verkaufen");
        Ist.Wahr(g.Verkaufe(w, "eisgeraete") && g.Konto(w) == 965 && !g.Hat(w, "eisgeraete"), "verkauft");
        g.Kaufe(w, A("eisgeraete", true));
        Ist.Wahr(!g.Flicke(w, "eisgeraete") && !g.Verkaufe(w, "eisgeraete"), "Gebrauchtes lässt sich weder flicken noch verkaufen");
        tour = g.FuerDenBerg(w);
        tour.Verliere("eisgeraete");
        g.NachDerTour(w, tour);
        Ist.Wahr(!g.Hat(w, "eisgeraete"), "Verlorenes ist weg (Anfrage 6)");
        int geld = g.Konto(nepal);
        var paket = g.Bestellbar(nepal, true).First(a => a.Teil == "eisgeraete");
        Ist.Wahr(g.Markt(nepal).Count == 0 && g.Kaufe(nepal, paket), "in Nepal geht nur bestellen");
        Ist.Gleich((geld - 71, false), (g.Konto(nepal), g.Hat(nepal, "eisgeraete")), "mit einem halben M Schiffsfracht je Kilo, und noch ist es nicht da");
        p.K.Weiter(50);
        Ist.Wahr(g.Hat(nepal, "eisgeraete"), "nach sieben Wochen ist es da");
        p.Bis(1983, 6, 1);
        Ist.Wahr(g.Ausruestung(nepal).Single(s => s.Teil == "eisgeraete") is { ZuAlt: true, Zustand: Geraetezustand.Angeschlagen }, "nach zwanzig Jahren zu alt");
    }

    [Pruefung]
    public static void Neue_Modelle_stehen_am_ersten_Januar_in_den_News()
    {
        var p = Neu();
        var neu = new List<string>();
        p.K.Verteiler.Hoere<NeuesModell>("pruefung", m => neu.Add($"{m.Tag.Year}-{m.Tag.Month}:{m.Modell}"));
        p.Bis(1987, 1, 1);
        Ist.Folge(new[] { "1970-1:eis_1970", "1970-1:fels_1970", "1980-1:seil_1980", "1980-1:fels_1980", "1980-1:kunstfaser", "1980-1:portaledge", "1980-1:such_1980", "1986-1:portaledge_sturm" }, neu, "alles Neue bis 1986");
    }

    [Pruefung]
    public static void Vor_einer_Fahrt_kaufen_die_anderen_was_fehlt_und_der_Kader_bekommt_es_vom_Staat()
    {
        var p = Neu();
        int a = p.Dazu(Berufe.Ingenieur, 5000), b = p.Dazu(Berufe.Hilfsarbeit, 400), ru = p.Dazu(Berufe.Hilfsarbeit, 100, "RUSSIAN", "Moskau");
        foreach (int w in new[] { a, b, ru }) { var alles = p.G.FuerDenBerg(w); foreach (var (t, _) in alles.Alle.ToList()) alles.Verliere(t); p.G.NachDerTour(w, alles); }
        var f = p.K.Fahrten.Plane(new Fahrtplan("pruefung", Fahrtart.Tour, Eiger, "", a, new[] { a, b, ru }, T(1963, 7, 1), 5)).Fahrt!;
        int fehlt = p.G.FehlendeAusruestung(a, Eiger, Fahrtart.Tour);
        Ist.Wahr(fehlt > 100 && p.G.FehlendeAusruestung(ru, Eiger, Fahrtart.Tour) == 0, $"dem einen fehlt etwas für {fehlt} M, für den Kader zahlt der Staat");
        p.Bis(1963, 7, 2);
        Ist.Gleich(3, f.Leute.Count, "alle dabei");
        foreach (string t in new[] { "pickel", "steigeisen", "helm" }) Ist.Wahr(p.G.Hat(a, t) && p.G.Hat(b, t) && p.G.Hat(ru, t), "jeder hat " + t);
        Ist.Wahr(f.Leute.Count(w => p.G.Hat(w, "felssicherung")) == 1, "die Felssicherung bringt einer für alle mit");
        Ist.Wahr(p.G.Ausruestung(ru).All(s => s.Verkaufswert == 0), "Geschenktes darf man nicht verkaufen (P142)");
        Ist.Gleich(0, p.G.FehlendeAusruestung(b, Eiger, Fahrtart.Tour) - 160, "dem zweiten fehlt für eine eigene Tour noch Seil und Sicherung");
    }

    [Pruefung]
    public static void Bilder_und_Buecher_kommen_nach_einer_Woche_mit_der_Post()
    {
        var p = Neu();
        var g = p.G;
        double Anteil(Func<Berginfo, bool> wo) { var l = p.K.Regeln.Berge.Alle.Where(wo).SelectMany(b => new[] { "nord", "ost", "sued", "west" }.Select(s => g.GibtBild(b.Id, s))).ToList(); return l.Count(x => x) / (double)l.Count; }
        Etwa(.8, Anteil(b => b.Laender.Contains("Schweiz")), .07, "Alpen 1963"); Etwa(.4, Anteil(b => b.Laender.Contains("Nepal")), .1, "Himalaya"); Etwa(.2, Anteil(b => b.Laender.Contains("Norwegen")), .25, "anderswo");
        int w = p.Dazu(Berufe.Buero), freund = p.Dazu(Berufe.Buero), stolz = p.Dazu(Berufe.Buero, zuege: "egoistisch");
        string seite = new[] { "nord", "ost", "sued", "west" }.First(s => g.GibtBild(Eiger, s));
        var post = new List<PostVomBerg>();
        p.K.Verteiler.Hoere<PostVomBerg>("pruefung", post.Add);
        Ist.Wahr(g.BestelleBild(w, Eiger, seite) && !g.HatBild(w, Eiger, seite) && g.BestelleBuch(w, Eiger), "bestellt");
        p.K.Weiter(7);
        Ist.Wahr(g.HatBild(w, Eiger, seite) && g.HatBuch(w, Eiger) && post.Count == 2, "nach einer Woche da (P223)");
        Ist.Gleich(Bildantwort.HatKeins, g.FragtNachBild(w, freund, Eiger, seite), "wer keins hat");
        foreach (int x in new[] { freund, stolz }) g.BestelleBild(x, Eiger, seite);
        p.K.Weiter(7);
        int neu = p.Dazu(Berufe.Buero);
        p.Sympathie[(freund, neu)] = 55; p.Sympathie[(stolz, neu)] = 55;
        Ist.Gleich((Bildantwort.Ja, Bildantwort.MagNicht), (g.BitteUmBild(neu, freund, Eiger, seite), g.FragtNachBild(neu, stolz, Eiger, seite)), "Egoistische geben es nur engen Freunden");
        p.Sympathie[(stolz, neu)] = 70;
        Ist.Gleich(Bildantwort.Ja, g.FragtNachBild(neu, stolz, Eiger, seite), "ab 68 schon");
        p.K.Weiter(7);
        Ist.Wahr(g.HatBild(neu, Eiger, seite) && post[^1].VonWem == freund, "das vom Freund ist angekommen");
    }

    [Pruefung]
    public static void Wer_zahlt_was_wie_im_Beispiel_vom_Everest()
    {
        Ist.Gleich(new Aufteilung(2000, 0, 0), Geldthema.Teile(127000, 110000, 5000, 11, 3700, true), "der Verein hat 110.000 M, der Star will 5.000 M (P149)");
        var zwei = Geldthema.Teile(127000, 60000, 5000, 11, 3700, true);
        Ist.Gleich((2, 10000), (zwei.Gaeste, zwei.JeGast), "bei 60.000 M zwei Gäste");
        Etwa(4700, zwei.JeZahler, .01, "und die elf zahlen mehr als ihre Selbstkosten");
        Etwa(10600, Geldthema.Teile(127000, 0, 0, 12, 3700, true).JeZahler, .01, "ohne Verein durch alle geteilt");
        Ist.Gleich(new Aufteilung(0, 0, 0), Geldthema.Teile(127000, 140000, 5000, 11, 3700, true), "reicht das Geld, fahren alle frei mit");
    }

    [Pruefung]
    public static void Eine_kleine_Expedition_kostet_so_viel_wie_in_der_Geldprobe_und_wer_es_nicht_hat_bleibt_da()
    {
        var p = Neu();
        p.Weg = new Reiseweg(10, 10, 1000, 8);
        int[] arm = { p.Dazu(Berufe.Teilzeit5, 300) }, reich = Enumerable.Range(0, 4).Select(_ => p.Dazu(Berufe.Arzt, 20000)).ToArray();
        var k = p.G.Kosten(reich[0], Everest, Fahrtart.Expedition, 4, T(1963, 9, 1), 60);
        // geld_probe: 4 Leute, 60 Tage: Vorräte 3.630, Träger 2.000, Übergepäck 640
        Etwa(3630 + 2000 + 640, k.Summe, .01, "ohne Reise und Genehmigung");
        Ist.Wahr(p.G.KannBezahlen(reich[0], Everest, Fahrtart.Expedition, 4, T(1963, 9, 1), 60) && !p.G.KannBezahlen(arm[0], Everest, Fahrtart.Expedition, 4, T(1963, 9, 1), 60), "der Arzt kann, die Teilzeitkraft auch mit Kredit nicht");
        var fehlt = new List<int>();
        p.K.Verteiler.Hoere<GeldFehlt>("pruefung", m => fehlt.Add(m.Wer));
        var f = p.K.Fahrten.Plane(new Fahrtplan("pruefung", Fahrtart.Expedition, Everest, "", reich[0], reich.Concat(arm).ToArray(), T(1963, 9, 1), 60)).Fahrt!;
        p.Bis(1963, 7, 4);
        Ist.Folge(arm, fehlt, "sechzig Tage vorher muss das Geld da sein");
        Ist.Wahr(!f.Leute.Contains(arm[0]) && f.Stand == Fahrtstand.Geplant, "er fährt nicht mit, die anderen schon");
        int vorher = p.G.Konto(reich[1]);
        p.K.Fahrten.SageAb(f, Platzgrund.Wetter);
        int zurueck = p.G.Konto(reich[1]) - vorher;
        Ist.Wahr(zurueck > 700 && zurueck < 1100, $"nach der Absage kommt ein Teil zurück, Träger und Fracht sind weg ({zurueck})");
    }

    [Pruefung]
    public static void Ausruestung_nutzt_sich_auf_fernen_Touren_ab()
    {
        var p = Neu();
        p.Weg = new Reiseweg(1, 1, 0, .5);
        int neu = 0, touren = 0;
        for (int i = 0; i < 40; i++)
        {
            int w = p.Dazu(Berufe.Reich, 90000);
            p.G.Kaufe(w, p.G.Markt(w).First(a => a.Teil == "seil"));
            var f = p.K.Fahrten.Plane(new Fahrtplan("pruefung", Fahrtart.Tour, Eiger, "", w, new[] { w }, p.K.Heute.AddDays(8), 60)).Fahrt!;
            p.K.Weiter(75);
            touren++;
            if (!p.G.Hat(w, "seil") || p.G.Ausruestung(w).Any(s => s.Teil == "seil" && s.Zustand != Geraetezustand.Gut)) neu++;
            _ = f;
        }
        Console.WriteLine($"  Nach {touren} Touren mit 60 Tagen am Berg war das Seil {neu} mal hin");
        Ist.Wahr(neu < 10, "angeschlagen wird geflickt, ganz kaputt geht selten etwas");
    }

    [Pruefung]
    public static void Nach_einem_Raub_ist_die_Ausruestung_weg()
    {
        var p = Neu(leute: 20);
        int a = p.Dazu("TEACHER", 500);
        p.G.KaufeFehlendes(a, new[] { "seil" });
        var f = p.K.Fahrten.Plane(new Fahrtplan("geld", Fahrtart.Tour, Eiger, "", a, new[] { a }, p.K.Heute.AddDays(1), 5)).Fahrt!;
        Ist.Wahr(p.G.Ausruestung(a).Count > 0, "vorher hat er etwas");
        p.K.Verteiler.Melde(new Zwischenfall(f, Zwischenfallart.Raub, Array.Empty<int>()));
        Ist.Gleich(0, p.G.Ausruestung(a).Count, "danach nichts mehr (P76)");
    }
}
