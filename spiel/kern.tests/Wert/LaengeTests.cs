using MountainMaster.Kern;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Linien;
using MountainMaster.Kern.Welt;
using MountainMaster.Kern.Wert;
using MountainMaster.Tests.Bewegung;
using MountainMaster.Tests.Welt;
using Linie = MountainMaster.Kern.Linien.Linie;

namespace MountainMaster.Tests.Wert;

/// <summary>Länge zählt mit, Routen dürfen in der Wand enden (S4.5b, P340). Je Regel eine Prüfung.</summary>
public static class LaengeTests
{
    private const string Mescalito = "ROUTE_EL_CAPITAN_MESCALITO", ElCap = "El Capitan";
    private static readonly int[] Zwei = { 1, 2 };
    private static (int, Tourrolle)[] Freunde => new[] { (1, Tourrolle.Teilnehmer), (2, Tourrolle.Teilnehmer) };

    private static Personenwert Geh(TourwertungTests.Buehne b, string berg, string? plan, IReadOnlyList<int> felder, bool merke = false, Func<Tourstueck, Tourstueck>? anders = null, bool gipfel = false)
    {
        int jahr = b.U.Welt.Jahr.Jahr; var s = new TourwertungTests.Schreiber(b, new(jahr, 7, 20), false, berg, plan, Freunde).Klettere(felder, Zwei, linie: plan, anders: anders); if (gipfel) s.Oben(berg, Zwei);
        var w = b.W.Rechne(s.V).Leute[0]; if (merke) b.W.Merke(s.V); return w;
    }
    private static Linie Plan(TourwertungTests.Buehne b, int[] felder) => b.Linien.Merke(Linie.Neu(b.G, b.Linien.NeueId(), Linienart.Gezeichnet, felder));
    /// <summary>Glieder einer Route, an denen sie mitten in der Wand steht und ein Haken hält oder eben nicht.</summary>
    private static int[] Mitten(TourwertungTests.Buehne b, Route r, bool haelt = true)
    {
        var l = new Linienregeln(JahrTests.Daten["linien"]);
        return Enumerable.Range(2, r.Felder.Length - 3).Where(i => Wandende.Von(b.G, r.Felder[i], l) == Linienende.InDerWand && Wandende.KannAbseilen(b.G, r.Felder[i], b.U.Rechnung.Risse(r.Felder[i]), false, Wandende.StehtStand(b.G, r.Felder[i], x => b.W.Buch.AnRoute(x.Id).Begangen > 0), l) == haelt).ToArray();
    }

    [Pruefung]
    public static void Unter_500_Hoehenmetern_zaehlt_eine_Route_anteilig()
    {
        var r = WertTests.R.Value; BewegungHilfe.Nahe(.5, r.Laenge(250), 1e-9, "250 m sind die Hälfte"); Ist.Wahr(r.Laenge(500) == 1 && r.Laenge(1700) == 1 && r.Laenge(-34) == 0, "ab 500 m voll, mehr gibt es nicht");
        Leistung L(Bergangabe b, int stufe, double hoch, double preis = 0) => new(new[] { new Gipfelleistung(b, -1, "r", true, true, new(stufe, 0, 0, 0, 0, 0, 0), new[] { new Rekord(Rekordart.Route, Rekordstufe.Erster, 3) }) { Laenge = r.Laenge(hoch), Hoehenmeter = hoch } }, 4, 1, 1, null, preis > 0 ? new[] { new Preis("p", preis) } : Array.Empty<Preis>());
        var rum = new Bergangabe("", "Wie im Beispiel", 1754, 25, 25, false, false, true, 30);
        foreach (var (was, stufe, hoch, soll) in new[] { ("Towering Inferno", 7, 388.0, 116), ("Inferno", 7, 140, 42), ("Goldfinger", 6, 108, 16) }) BewegungHilfe.Nahe(soll, L(rum, stufe, hoch).Wert(r), .5, was + " wie in der Tabelle im Konzept");
        var eiger = r.Angabe("Eiger", 3967); BewegungHilfe.Nahe(630, L(eiger, 8, 1600).Wert(r), .01, "die Eiger-Nordwand bleibt bei 630");
        BewegungHilfe.Nahe(100 * 3 * .5, L(eiger, 8, 250).RuhmPunkte(r), .01, "beim Ruhm genauso"); BewegungHilfe.Nahe(315 + 1500, L(eiger, 8, 250, 1500).Wert(r), .01, "große Preise bleiben ganz");
    }

    [Pruefung]
    public static void Der_Erste_auf_einem_Gipfel_bekommt_immer_alles()
    {
        // Der Normalweg auf den Trugberg am Mönch hat unter 500 Höhenmeter. Einmal ist es der Mönch, einmal ein Berg, auf dem noch niemand war
        var moench = new TourwertungTests.Buehne(Ort.Eiger, 1966); var weg = moench.G.Routen.First(r => r.Name.StartsWith("Ostflanke vom Ewigschneefeld")); string berg = moench.R.AngabeZu(weg.Ziel)!.Name;
        var normal = Geh(moench, berg, weg.Id, weg.Felder, gipfel: true).Leistungen[0].Gipfel[0]; BewegungHilfe.Nahe(normal.Hoehenmeter / 500, normal.Laenge, 1e-9, "die Länge zählt anteilig"); Ist.Wahr(normal.Laenge < .95, $"der Weg ist kurz, {normal.Hoehenmeter:0} m");
        var frei = new TourwertungTests.Buehne(Ort.Eiger, 1963, berg, new("", "Unbestiegen", 4100, 25, 40, false, false, false, 30));
        var erster = Geh(frei, berg, weg.Id, weg.Felder, merke: true, gipfel: true).Leistungen[0].Gipfel[0]; Ist.Wahr(erster.Laenge == 1 && erster.Rekorde.Any(r => r.Art == Rekordart.Berg && r.Mal == 5), "wer als Erster oben steht, bekommt alles, egal wie kurz der Weg war");
        Ist.Wahr(Geh(frei, berg, weg.Id, weg.Felder, gipfel: true).Leistungen[0].Gipfel[0].Laenge < .95, "der Nächste nicht mehr");
    }

    [Pruefung]
    public static void In_einem_Zug_zaehlt_die_Laenge_nur_bis_zum_ersten_Gipfel()
    {
        var b = new TourwertungTests.Buehne(Ort.Eiger, 1966); var g = b.G; int eiger = g.Orte[b.Ort("Eiger")].Feld, moench = g.Orte[b.Ort("Mönch")].Feld; var alles = new EigeneKarte(g.Berg, "alles"); alles.Lerne(Enumerable.Range(0, g.N), 3);
        var grat = new Bergbild(b.U.Welt, BewegungHilfe.Regeln).Lies(alles, new Plankopf(new Blick(8, 8), 8)).Suche(new[] { moench }, new[] { eiger }, new Bergbild.Suchart())!; var weg = g.Routen.First(r => r.Name.StartsWith("Ostflanke vom Ewigschneefeld"));
        var l = b.W.Rechne(new TourwertungTests.Schreiber(b, new(1966, 7, 20), false, "Eiger", null, Freunde).Klettere(weg.Felder, Zwei).Oben("Mönch", Zwei).Klettere(grat, Zwei).Oben("Eiger", Zwei).V).Leute[0].Leistungen.Single();
        Ist.Wahr(l.Gipfel.Count == 2 && l.Gipfel[0].Laenge < 1 && l.Gipfel[1].Laenge == 1, "der erste Gipfel anteilig, danach voll");
    }

    [Pruefung]
    public static void Eine_eigene_Linie_darf_in_der_Wand_enden_wenn_es_so_geplant_war()
    {
        var b = new TourwertungTests.Buehne(Ort.Yosemite, 1963); var r = b.G.Route(Mescalito)!;                    // in echt erst 1973, 1963 also freies Gelände
        int i = Mitten(b, r).First(n => n >= r.Felder.Length / 3); var bis = r.Felder[..(i + 1)]; var kurz = Plan(b, bis);
        var w = Geh(b, ElCap, kurz.Id, bis); var g = w.Leistungen.Single().Gipfel.Single();
        Ist.Wahr(g.NeueRoute && g.InDerWand && g.Ort == -1 && g.Weg == kurz.Id && g.Berg.Name == ElCap, "eine neue Route ohne Gipfel"); BewegungHilfe.Nahe(b.G.Z[bis[^1]] - b.G.Z[bis[0]], g.Hoehenmeter, .01, "vom Einstieg bis zum Ende");
        BewegungHilfe.Nahe(70 * b.R.StufeMal(g.Stufe) * g.Hoehenmeter / 500 * 3, w.Leistungen[0].OhnePreise(b.R), .01, "Berg mal Stufe mal Länge mal 3"); Ist.Wahr(w.Ruhm > 0, "auch Ruhm");
        // Umkehren bleibt ein Versuch
        Ist.Gleich(0, Geh(b, ElCap, Mescalito, bis).Leistungen.Count, "wer nach oben wollte und umkehrt, hat keine neue Route"); Ist.Gleich(0, Geh(b, ElCap, null, bis).Leistungen.Count, "ohne Plan auch nicht");
        Ist.Gleich(0, Geh(b, ElCap, Plan(b, r.Felder).Id, bis).Leistungen.Count, "und wer seine eigene Linie nicht zu Ende klettert, auch nicht");
        // Ein Stück einer bekannten Route ist nichts Neues
        var nose = b.G.Route("ROUTE_EL_CAPITAN_THE_NOSE")!; var stueck = nose.Felder[..(Mitten(b, nose)[^1] + 1)]; Ist.Gleich(0, Geh(b, ElCap, Plan(b, stueck).Id, stueck).Leistungen.Count, "ein Teil von The Nose zählt nicht als Route");
        // Eine zweite Seilschaft auf derselben Linie ist die erste Wiederholung, auch wenn sie bei ihr anders heißt
        Geh(b, ElCap, kurz.Id, bis, merke: true); Ist.Wahr(Geh(b, ElCap, Plan(b, bis).Id, bis).Leistungen.Single().Gipfel[0] is { NeueRoute: false } z && z.Weg == kurz.Id && z.Rekorde.Any(x => x.Art == Rekordart.Route && x.Stufe == Rekordstufe.Wiederholung), "erste Wiederholung");
    }

    [Pruefung]
    public static void Das_Ende_muss_dort_liegen_wo_man_abseilen_kann()
    {
        var b = new TourwertungTests.Buehne(Ort.Yosemite, 1963); var (r, i) = b.G.Routen.Where(x => x.Wand == "e01elcap" && x.Felder.Length > 10 && b.W.Buch.AnRoute(x.Id).Begangen == 0).Select(x => (x, Mitten(b, x, false).FirstOrDefault(n => b.G.RoutenAmFeld(x.Felder[n]).All(k => b.W.Buch.AnRoute(b.G.Routen[k].Id).Begangen == 0)))).First(x => x.Item2 > 3);
        var bis = r.Felder[..(i + 1)]; var l = Plan(b, bis); Ist.Wahr(b.U.Rechnung.Risse(bis[^1]) >= 3, "dort hält kein Haken");
        Ist.Gleich(0, Geh(b, ElCap, l.Id, bis).Leistungen.Count, "ohne Stand zählt die Route nicht"); Ist.Gleich(1, Geh(b, ElCap, l.Id, bis, anders: s => s.Felder.Contains(bis[^1]) ? s with { BohrhakenAmStand = 2 } : s).Leistungen.Count, "mit zwei Bohrhaken am Stand schon");
    }

    [Pruefung]
    public static void Wer_verlaengert_und_wieder_in_der_Wand_aufhoert_bekommt_nur_die_neuen_Meter()
    {
        var b = new TourwertungTests.Buehne(Ort.Yosemite, 1963); var r = b.G.Route(Mescalito)!; var m = Mitten(b, r); int i = m.First(n => n >= r.Felder.Length / 3), j = m.Last(n => n > i + 3);
        var kurz = r.Felder[..(i + 1)]; var mehr = r.Felder[..(j + 1)]; Geh(b, ElCap, Plan(b, kurz).Id, kurz, merke: true);
        var g = Geh(b, ElCap, Plan(b, mehr).Id, mehr).Leistungen.Single().Gipfel[0]; double neu = b.G.Z[mehr[^1]] - b.G.Z[kurz[^1]];
        Ist.Wahr(g.NeueRoute && g.InDerWand, "eine Verlängerung ist neu"); BewegungHilfe.Nahe(neu, g.Hoehenmeter, .01, "nur die neuen Meter"); BewegungHilfe.Nahe(Math.Min(1, neu / 500), g.Laenge, 1e-6, "anteilig");
        Ist.Gleich(mehr.Skip(i + 1).Max(f => Math.Max((int)b.G.Fels[f], b.G.Eis[f])), g.Rechnung.Stelle, "auch die schwerste Stelle nur dort");
        // Ohne die kurze davor zählt alles
        var leer = new TourwertungTests.Buehne(Ort.Yosemite, 1963); BewegungHilfe.Nahe(b.G.Z[mehr[^1]] - b.G.Z[mehr[0]], Geh(leer, ElCap, Plan(leer, mehr).Id, mehr).Leistungen[0].Gipfel[0].Hoehenmeter, .01, "war dort noch niemand, zählt die ganze Linie");
    }

    [Pruefung]
    public static void Wer_verlaengert_bekommt_mindestens_so_viel_wie_fuer_die_Wiederholung()
    {
        var b = new TourwertungTests.Buehne(Ort.Yosemite, 1963); var r = b.G.Route(Mescalito)!; var m = Mitten(b, r); int i = m.First(n => n >= r.Felder.Length / 3), j = m.First(n => n > i);
        var kurz = r.Felder[..(i + 1)]; var mehr = r.Felder[..(j + 1)]; Geh(b, ElCap, Plan(b, kurz).Id, kurz, merke: true); var wieder = Geh(b, ElCap, Plan(b, kurz).Id, kurz); var w = Geh(b, ElCap, Plan(b, mehr).Id, mehr); var g = w.Leistungen.Single().Gipfel.Single();
        Ist.Wahr(g.NeueRoute && g.Hoehenmeter < 60, "ein kleines Stück mehr, und es ist neu"); Ist.Wahr(b.R.StufeMal(g.Stufe) * g.Laenge * g.RekordeMal * 70 < wieder.Ansehen, "die neuen Meter allein wären weniger als die Wiederholung"); BewegungHilfe.Nahe(wieder.Ansehen, w.Ansehen, .01, "er bekommt so viel wie für die Wiederholung"); BewegungHilfe.Nahe(wieder.Ruhm, w.Ruhm, .01, "beim Ruhm auch");
        Geh(b, ElCap, Plan(b, mehr).Id, mehr, merke: true); Ist.Wahr(Geh(b, ElCap, Plan(b, mehr).Id, mehr).Leistungen.Single().Gipfel[0] is { NeueRoute: false }, "die längere Route gibt es danach trotzdem");
    }

    [Pruefung]
    public static void Den_grossen_Preis_fuer_den_schwersten_Grad_gibt_es_nur_bis_oben()
    {
        var b = new TourwertungTests.Buehne(Ort.Yosemite, 1963); var r = b.G.Route(Mescalito)!; int i = Mitten(b, r).First(n => n >= r.Felder.Length / 3); var bis = r.Felder[..(i + 1)];
        Ist.Wahr(Geh(b, ElCap, Mescalito, r.Felder).Leistungen[0].Preise.Any(p => p.Name.StartsWith("weltgrenze")), "bis oben frei mit Grad 8, das konnte 1963 niemand"); var k = Geh(b, ElCap, Plan(b, bis).Id, bis).Leistungen[0]; Ist.Wahr(k.Gipfel[0].Rechnung.Stelle == 8 && k.Preise.Count == 0, "genauso schwer, aber in der Wand zu Ende, kein Preis");
    }

    [Pruefung]
    public static void Bis_oben_verlaengert_ist_eine_eigene_neue_Route()
    {
        var b = new TourwertungTests.Buehne(Ort.Yosemite, 1963); var r = b.G.Route(Mescalito)!; int j = Mitten(b, r)[^1]; var kurz = r.Felder[..(j + 1)];
        var k = Neuheit.Zaehlt(b.G, r.Felder); Ist.Wahr(k.Count(f => !kurz.Contains(f)) < .3 * k.Count, "über der kurzen Route fehlt weniger als 30 %");
        Geh(b, ElCap, Plan(b, kurz).Id, kurz, merke: true); var g = Geh(b, ElCap, Mescalito, r.Felder).Leistungen.Single().Gipfel[0];
        Ist.Wahr(g.NeueRoute && !g.InDerWand && g.Weg == Mescalito && g.Rekorde.Any(x => x.Art == Rekordart.Route && x.Mal == 3), "trotzdem eine eigene neue Route"); Ist.Wahr(g.Laenge == 1 && g.Hoehenmeter > 700, "mit der ganzen Höhe");
    }

    [Pruefung]
    public static void Steckt_eine_Route_in_einer_laengeren_zaehlt_nur_die_lange()
    {
        var b = new TourwertungTests.Buehne(Ort.Yosemite, 1963); var r = b.G.Route(Mescalito)!; int i = Mitten(b, r).First(n => n >= r.Felder.Length / 3); var kurz = r.Felder[..(i + 1)];
        Geh(b, ElCap, Plan(b, kurz).Id, kurz, merke: true); Geh(b, ElCap, Mescalito, r.Felder, merke: true);
        var w = Geh(b, ElCap, Mescalito, r.Felder); Ist.Wahr(w.Leistungen.Single().Gipfel.Single() is { NeueRoute: false } g && g.Weg == Mescalito && g.Rekorde.Any(x => x.Art == Rekordart.Route && x.Stufe == Rekordstufe.Wiederholung), "die lange, einmal, als erste Wiederholung");
    }

    [Pruefung]
    public static void Wadi_Rum_Goldfinger_Inferno_und_Towering_Inferno()
    {
        const string gold = "ROUTE_JEBEL_RUM_GOLDFINGER", inferno = "ROUTE_JEBEL_RUM_INFERNO", towering = "MM_NEU_JEBEL_RUM_TOWERING_INFERNO", rum = "Jebel Rum";
        var b = new TourwertungTests.Buehne(Ort.WadiRum, 1985); int[] F(string id) => b.G.Route(id)!.Felder; var berg = b.R.AngabeZu(b.G.Route(gold)!.Ziel)!;
        void Neu(string id, int stufe, double hoch, bool wand)
        {
            var w = Geh(b, rum, id, F(id)); var g = w.Leistungen.Single().Gipfel.Single(); Ist.Wahr(g.NeueRoute && g.Weg == id && g.InDerWand == wand, id + " ist 1985 neu und wird erkannt"); Ist.Gleich(stufe, g.Stufe, id + " Stufe"); BewegungHilfe.Nahe(hoch, g.Hoehenmeter, .5, id + " Höhe wie in der Karte");
            BewegungHilfe.Nahe(berg.Szene * b.R.StufeMal(stufe) * hoch / 500 * 3, w.Ansehen, .01, id + " Wert");
        }
        Neu(gold, 6, 108, true); Neu(inferno, 7, 140, true); Neu(towering, 7, 388, false);
        Ist.Gleich(0, Geh(b, rum, towering, F(inferno)).Leistungen.Count, "wer Towering Inferno wollte und am Ende von Inferno umkehrt, hat keine neue Route");
        // Towering Inferno fängt auf Inferno an und geht bis oben
        Geh(b, rum, inferno, F(inferno), merke: true); var t = Geh(b, rum, towering, F(towering)).Leistungen.Single().Gipfel[0]; Ist.Wahr(t.NeueRoute && t.Weg == towering, "Towering Inferno ist eine eigene Route"); BewegungHilfe.Nahe(388, t.Hoehenmeter, .5, "mit der ganzen Höhe");
        Geh(b, rum, towering, F(towering), merke: true); Ist.Gleich(towering, Geh(b, rum, towering, F(towering)).Leistungen.Single().Gipfel.Single().Weg, "danach zählt nur die lange"); Ist.Gleich(inferno, Geh(b, rum, inferno, F(inferno)).Leistungen.Single().Gipfel.Single().Weg, "und wer nur Inferno klettert, hat Inferno");
    }
}
