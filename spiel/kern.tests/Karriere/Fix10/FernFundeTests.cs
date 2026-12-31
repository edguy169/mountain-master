using System.Reflection;
using MountainMaster.Kern;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Fern;
using MountainMaster.Kern.Karriere.Geld;
using MountainMaster.Kern.Karriere.Zeit;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Notfall;
using MountainMaster.Kern.Welt;
using MountainMaster.Tests.Karriere.Fern;
using MountainMaster.Tests.Karriere.Geld;
using MountainMaster.Tests.Karriere.Zeit;

namespace MountainMaster.Tests.Karriere.Fix10;

/// <summary>Was RED 3 an den fernen Touren, am Reisen und an den Anfragen gefunden hat.</summary>
public static class FernFundeTests
{
    private const string Eiger = Geldprobe.Eiger, Everest = Geldprobe.Everest;
    private const BindingFlags Alles = (BindingFlags)(-1);
    private static DateOnly T(int j, int m, int t) => new(j, m, t);
    private sealed class Ohr : Thema { public override string Kennung => "ohr"; public readonly List<Meldung> Was = new(); protected override void Verbinde() => Auf<Meldung>(Was.Add); }
    private sealed class Selbst : Kern.Karriere.Platzhalter.SeitenPlatzhalter { public override bool SpieltAmBerg => true; }
    private static Themenwahl Echt => Themenwahl.Nur("leute", "geld", "zeit", "fern").Statt("planung", () => new Fernwelt.Ruhe());
    private static Geldthema G(Karrierewelt k) => (Geldthema)k.Geld;
    private static int Dazu(Karrierewelt k, string beruf, string land = "GERMAN", string ort = "München", int geld = 100000) { var x = Geldprobe.Mensch(k.Kern, land, ort, 30); k.Bestand.Nimm(x); G(k).BeginneMit(x.Nummer, beruf, geld); return x.Nummer; }

    // ---- Lernen auf Tour ---------------------------------------------------------------------------------------------------------------------------------

    private static Lernstoff[] Zettel(string name, params object?[] a)
    {
        using var k = KletterHilfe.Neu(1); var r = new Fernregeln(k.Daten!["fern"]); var typ = typeof(Fernregeln).GetNestedType("Zettel", BindingFlags.NonPublic)!; var z = Activator.CreateInstance(typ)!; var m = typeof(Fernregeln).GetMethod(name, Alles)!;
        var alle = a.Prepend(z).ToList(); foreach (var p in m.GetParameters().Skip(alle.Count)) alle.Add(p.DefaultValue is DBNull ? null : p.DefaultValue); m.Invoke(r, alle.ToArray()); return (Lernstoff[])typ.GetMethod("Fertig")!.Invoke(z, null)!;
    }

    [Pruefung]
    public static void Mit_Flasche_lernt_man_ab_7000_Metern_halb_so_viel()       // RED3-K, R6
    {
        var x = Zettel("Hoehentag", 7500.0, true).Single(); Ist.Wahr(x.Punkte == 20 && x.Schwere == 6.5, $"7.500 m mit Flasche: {x}"); var y = Zettel("Hoehentag", 7500.0, false).Single(); Ist.Wahr(y.Punkte == 40 && y.Schwere == 7, $"ohne: {y}"); var z = Zettel("Hoehentag", 6900.0, true).Single(); Ist.Wahr(z.Punkte == 10 && z.Schwere == 5.5, $"unter 7.000 m wie immer: {z}");
    }

    [Pruefung]
    public static void Genau_sechs_und_genau_zehn_Stunden_zaehlen_zur_leichteren_Stufe()       // RED3-K, R12
    {
        double S(double h) => Zettel("Unterwegs", h, 0.0).Single().Schwere; Ist.Gleich("4 6 6 7.5", string.Join(" ", new[] { 6, 6.1, 10, 10.1 }.Select(h => S(h).ToString(System.Globalization.CultureInfo.InvariantCulture))), "6, 6,1, 10 und 10,1 Stunden");
    }

    private static (Fernregeln R, Tourverlauf V, Gelaende G, Mitglied[] L) Klein(Spielkern k)
    {
        if (Ort.Karte(Ort.Eiger) is null) throw new PruefungFaelltAus("die Karte vom Eiger ist hier nicht da"); Ist.Wahr(k.Betrete(Ort.Eiger).Ok, "die Karte"); k.BaueWelt(1963, 1); var g = k.Gelaende!; var leute = Enumerable.Range(0, 2).Select(_ => k.NeuerKletterer().Fertig(k.Kartei, k.Wuerfel)).ToArray(); var m = leute.Select(l => k.Mitglied(l.Nummer, Ausstattung.Neueste(k.Welt!.Jahr, new[] { Teil.Seil }), 0)).ToArray();
        return (new Fernregeln(k.Daten!["fern"]), new Tourverlauf { Gegend = g.Ordner, Beginn = T(1963, 7, 1), Ausgangspunkt = 0 }, g, m);
    }
    private static Tourstueck Stueck(Mitglied[] l, int feld, double h, bool geschafft) => new() { Leute = l.Select(x => x.Nummer).ToArray(), Tag = T(1963, 7, 1), Uhr = 8, Stunden = h, Art = Fortbewegung.Frei, Felder = new[] { feld }, Wert = 5, HoechsterPunkt = 2500, Geschafft = geschafft };

    [Pruefung]
    public static void Wer_scheitert_lernt_ein_Viertel_und_wer_hilft_lernt_fuers_Ueberleben()       // RED3-K, R11 und R9
    {
        using var k = KletterHilfe.Neu(1); var (r, v, g, l) = Klein(k); v.Stuecke.Add(Stueck(l, 5, 2, true)); double ganz = r.Gelernt(v, g, l, l[0].Nummer)[l[0].Nummer].Where(x => x.Faehigkeit is Faehigkeit.Fels or Faehigkeit.Eis).Sum(x => x.Punkte);
        v.Stuecke[0] = Stueck(l, 5, 2, false); double halb = r.Gelernt(v, g, l, l[0].Nummer)[l[0].Nummer].Where(x => x.Faehigkeit is Faehigkeit.Fels or Faehigkeit.Eis).Sum(x => x.Punkte); Ist.Wahr(ganz > 0 && Math.Abs(halb - ganz / 4) < .011, $"geschafft {ganz}, gescheitert {halb}");
        v.Geholfen.Add(l[1].Nummer); var h = r.Gelernt(Tourverlauf.Laden(v.Speichern()), g, l, l[0].Nummer); Ist.Wahr(h[l[1].Nummer].Any(x => x is { Faehigkeit: Faehigkeit.Ueberleben, Punkte: 60, Schwere: 7 }) && h[l[0].Nummer].All(x => x.Faehigkeit != Faehigkeit.Ueberleben), "60 Punkte für den, der geholfen hat");
    }

    [Pruefung]
    public static void Auch_auf_einer_Expedition_lernt_man_aus_Notlagen()       // RED3-K, R9
    {
        int mitNot = 0, fuehrer = 0, fahrten = 0;
        // Notlagen sind selten, deshalb mehrere Welten, bis es welche gab
        for (int saat = 5; saat < 13 && (mitNot == 0 || fuehrer == 0); saat++)
        {
        var o = new Ohr(); var k = Weltprobe.Neu(300, saat, Fernwelt.Themen.Und(() => o)); k.BisZu(T(1963, 3, 1));
        string[] ziele = { "_DHAULAGIRI_I", "_NANGA_PARBAT", "_K2" };
        for (int i = 0; i < 15; i++)
        {
            var l = k.Bestand.Lebende.Where(p => k.Leute.KannKlettern(p.Nummer) && k.Fahrten.Von(p.Nummer).Count == 0).Take(6).Select(p => p.Nummer).ToArray(); foreach (int n in l) for (int f = 0; f < 10; f++) k.Bestand[n].Kletterer.Koennen[f] = 4;
            if (k.Fahrten.Plane(new Fahrtplan("probe", Fahrtart.Expedition, ReisenTests.Finde(ziele[i % 3]), "", l[0], l, k.Heute, 100)).Fahrt is not null) fahrten++;
        }
        k.Weiter(260); foreach (var m in o.Was.OfType<AmBergGelernt>()) { if (m.Was.Any(x => x is { Faehigkeit: Faehigkeit.Ueberleben, Schwere: 8 } && x.Punkte >= 120)) mitNot++; if (m.Was.Any(x => x is { Faehigkeit: Faehigkeit.Fuehrung, Schwere: 8 } && x.Punkte >= 80)) fuehrer++; }
        }
        Console.WriteLine($"  {fahrten} Expeditionen mit Leuten, die es nicht können: {mitNot} haben eine Notlage überstanden, {fuehrer} haben ihr Team durchgeführt"); Ist.Wahr(mitNot > 0 && fuehrer > 0, "aus einer Notlage lernt man");
    }

    // ---- Was unterwegs passiert ist, weiß die Welt (Punkt 5) ---------------------------------------------------------------------------------------------

    [Pruefung]
    public static void Ferne_Verletzungen_legen_einen_flach_und_nach_dem_Laden_passiert_nichts_doppelt()
    {
        var o = new Ohr(); var k = Weltprobe.Neu(600, 4, Fernwelt.Themen.Und(() => o)); k.BisZu(T(1963, 6, 20)); var ziele = Fernwelt.Ziele(k).Where(z => k.Regeln.Berge[z].Hoehe is > 3500 and < 6500).ToArray(); var w = new Zufall("verletzt"); int verletzt = 0, geprueft = 0; string? stand = null; int ab = 0;
        for (int t = 0; t < 120; t++)
        {
            Fernwelt.Schicke(k, ziele, 4, w); int vorher = o.Was.Count; k.Weiter();
            foreach (var m in o.Was.Skip(vorher).OfType<AmBergVerletzt>().Where(m => m.Stufe >= Stufe.Mittel && k.Bestand.Lebt(m.Wer)).ToArray()) { verletzt++; Ist.Wahr(k.Leute.KrankBis(m.Wer) is not null, $"{m.Wer} fällt mit {m.Art} aus"); }
            if (stand is null && t > 20 && Bekannt(k) > 0) { stand = Weltprobe.Stand(k); ab = o.Was.Count; break; }
        }
        Ist.Wahr(stand is not null, "irgendwann weiß die Welt schon etwas von einer Tour, die noch läuft"); var o2 = new Ohr(); var g = Karrierewelt.Laden(k.Kern, System.Text.Json.Nodes.JsonNode.Parse(stand!)!.AsObject(), Fernwelt.Themen.Und(() => o2)); Ist.Gleich(Bekannt(k), Bekannt(g), "bekannt nach dem Laden");
        k.Weiter(40); g.Weiter(40); string Was(IEnumerable<Meldung> l) => string.Join(", ", l.Where(m => m is AmBergVerletzt or Gestorben or Verletzt).Select(m => m.ToString())); geprueft = o.Was.Skip(ab).Count(m => m is AmBergVerletzt); Ist.Gleich(Was(o.Was.Skip(ab)), Was(o2.Was), "danach passiert dasselbe");
        Console.WriteLine($"  {verletzt} Verletzte bis zum Speichern, {geprueft} danach");
        static int Bekannt(Karrierewelt k) { var f = (System.Collections.IDictionary)k.Fern.GetType().GetField("_fahrten", Alles)!.GetValue(k.Fern)!; int n = 0; foreach (var x in f.Values) n += (int)x!.GetType().GetField("Bekannt")!.GetValue(x)!; return n; }
    }

    [Pruefung]
    public static void Raeuber_nehmen_Geld_und_in_Nepal_kostet_es_Schutzgeld()
    {
        var k = Weltprobe.Neu(20, 1, Echt.Statt("fern", () => new Kern.Karriere.Platzhalter.FernPlatzhalter())); int a = Dazu(k, Berufe.Reich, geld: 500000), b = Dazu(k, Berufe.Reich, geld: 500000), c = Dazu(k, Berufe.Reich, geld: 500000); k.BisZu(T(1963, 6, 1));
        var f = k.Fahrten.Plane(new Fahrtplan("probe", Fahrtart.Tour, Eiger, "", a, new[] { a, b }, T(1963, 6, 3), 20)).Fahrt!; while (f.Stand != Fahrtstand.AmBerg) k.Weiter(); int vor = k.Geld.Konto(a), still = k.Geld.Konto(c); k.Vormerkliste.Merke(k.Heute.AddDays(1), "zeit/zwischenfall", 0, f.Nr, "Raub"); k.Weiter(1); k.Weiter(1);
        int weg = vor - k.Geld.Konto(a) - (still - k.Geld.Konto(c)); Ist.Wahr(weg >= 190, $"der Raub kostet 200 M, weg sind {weg}");
        var n = Weltprobe.Neu(20, 1, Echt.Statt("fern", () => new Kern.Karriere.Platzhalter.FernPlatzhalter())); n.BisZu(T(1998, 9, 1)); string ziel = n.Regeln.Berge.Alle.First(x => n.Zeit.Sicherheit(x.Id, n.Heute) == Unsicherheit.Schutzgeld).Id; int d = Dazu(n, Berufe.Reich, geld: 500000), e = Dazu(n, Berufe.Reich, geld: 500000);
        var h = n.Fahrten.Plane(new Fahrtplan("probe", Fahrtart.Tour, ziel, "", d, new[] { d }, n.Heute.AddDays(2), 20)).Fahrt!; while (h.Stand == Fahrtstand.Geplant) n.Weiter(); while (h.Stand == Fahrtstand.Hinreise && n.Heute < h.BergAb.AddDays(-1)) n.Weiter(); int vorher = n.Geld.Konto(d) - n.Geld.Konto(e); while (h.Stand == Fahrtstand.Hinreise) n.Weiter(); int schutz = vorher - (n.Geld.Konto(d) - n.Geld.Konto(e)); Ist.Wahr(schutz > 0, $"das Schutzgeld ist bezahlt, {schutz} M");
    }

    // ---- Gute Monate, Lager und eigenes Auto ----------------------------------------------------------------------------------------------------------------

    [Pruefung]
    public static void Im_Yosemite_klettert_man_im_Fruehjahr_und_Herbst()       // RED3-K, R25
    {
        var k = Weltprobe.Neu(20, 1, Echt); foreach (string n in new[] { "EL_CAPITAN", "HALF_DOME" }) Ist.Gleich("4 5 6 9 10", string.Join(" ", k.Zeit.GuteMonate(ReisenTests.Finde("SIERRA_NEVADA_" + n))), n);
        var regeln = k.Zeit.GetType().GetField("Z", Alles)?.GetValue(k.Zeit) ?? k.Zeit.GetType().GetProperty("Z", Alles)!.GetValue(k.Zeit)!; var zone = regeln.GetType().GetMethod("Zone", new[] { typeof(string) })!; var da = k.Regeln.Berge.Alle.Select(b => (string)zone.Invoke(regeln, new object[] { b.Id })!).ToHashSet();
        var alle = k.Regeln.Daten["massivliste"].EnumerateArray().SelectMany(m => m.GetProperty("ziele").EnumerateArray()).Select(z => z.GetProperty("id").GetString()!).ToHashSet(); var wetter = k.Regeln.Daten["wetter"].GetProperty("berge").EnumerateObject().Where(p => alle.Contains(p.Name)).Select(p => p.Value.GetString()!).ToHashSet();
        foreach (var z in k.Regeln.Daten["reisezeit"].GetProperty("von_hand").GetProperty("zonen").EnumerateObject()) Ist.Wahr(da.Contains(z.Name) || wetter.Contains(z.Name), $"in der Zone {z.Name} liegt kein Ziel");
    }

    [Pruefung]
    public static void Ab_4850_Metern_ohne_Huette_geht_es_mit_Lagern()       // Punkt 6
    {
        var k = Weltprobe.Neu(300, 1, Themenwahl.Nur("leute", "geld", "zeit")); bool E(string n) => k.Regeln.IstExpedition(ReisenTests.Finde(n));
        foreach (string n in new[] { "ALASKA_RANGE_DENALI", "MOUNT_LOGAN", "VINSON_MASSIF", "MOUNT_EVEREST", "ALPAMAYO" }) Ist.Wahr(E(n), n + " mit Lagern"); foreach (string n in new[] { "MONT_BLANC", "KILIMANJARO", "MOUNT_ELBRUS", "BATIAN", "BERNESE_ALPS_EIGER" }) Ist.Wahr(!E(n), n + " ohne Lager");
        int mitte = 0; k.Verteiler.Hoere<FahrtGeplant>("pruefung", m => { var b = k.Regeln.Berge[m.Fahrt.Ziel]; if (m.Fahrt.Von != "planung") return; Ist.Gleich(k.Regeln.Fahrtart(b.Id), m.Fahrt.Art, b.Name); if (b.Hoehe < 6500 && m.Fahrt.Art == Fahrtart.Expedition) mitte++; }); Weltprobe.Laufe(k, T(1965, 1, 1)); Ist.Wahr(mitte > 0, "auch zwischen 4.850 und 6.500 m planen sie Expeditionen"); Console.WriteLine($"  {mitte} Expeditionen auf Berge unter 6.500 m in zwei Jahren");
    }

    [Pruefung]
    public static void Das_eigene_Auto_faehrt_mit_und_man_teilt_sich_das_Benzin()       // Anfrage 37
    {
        string ziel = ReisenTests.Finde("_GROSSGLOCKNER"); int Konto(int fahren)
        {
            var k = Weltprobe.Neu(20, 1, Echt); int a = Dazu(k, Berufe.Reich, geld: 500000), b = Dazu(k, Berufe.Reich, geld: 500000); Ist.Wahr(k.Zeit.Reisearten(a, ziel, k.Heute).All(x => x.Art != Reiseart.Auto), "ohne Auto"); Ist.Wahr(G(k).KaufeFahrzeug(a, Fahrzeug.GrossesAuto), "er kauft eins"); Ist.Wahr(k.Zeit.Reisearten(a, ziel, k.Heute).Any(x => x.Art == Reiseart.Auto), "jetzt geht es damit");
            k.Weiter(3); if (fahren > 0) Ist.Wahr(k.Fahrten.Plane(new Fahrtplan("probe", Fahrtart.Klettergarten, ziel, "", a, new[] { a, b }[..fahren], k.Heute.AddDays(1), 1)).Fahrt is not null, "sie fahren"); k.Weiter(3); return k.Geld.Konto(a);
        }
        int daheim = Konto(0), allein = daheim - Konto(1), zuZweit = daheim - Konto(2); Console.WriteLine($"  Allein {allein} M, zu zweit {zuZweit} M"); Ist.Wahr(zuZweit < allein && zuZweit > 0, "zu zweit kostet es jeden weniger");
    }

    [Pruefung]
    public static void Fuer_den_Umzug_gibt_es_einen_Fahrpreis()       // Anfrage 30
    {
        var k = Weltprobe.Neu(20, 1, Echt); int bahn = k.Zeit.Fahrpreis("München", "Berlin", k.Heute), flug = k.Zeit.Fahrpreis("München", "Vancouver", k.Heute); Ist.Wahr(bahn is > 30 and < 80 && flug > 500, $"Berlin {bahn} M, Vancouver {flug} M"); int a = Dazu(k, Berufe.Reich); Ist.Gleich(bahn, k.Leute.Umzug(a, "Berlin").Fahrt, "so rechnet auch der Umzug");
    }

    // ---- Am Berg des Spielers (Anfragen 30, 36, 37 und R10) ----------------------------------------------------------------------------------------------------

    private static (Karrierewelt K, Ohr O, Fahrt F, int Mit) AmEiger(string wohnt)
    {
        if (Ort.Karte(Ort.Eiger) is null) throw new PruefungFaelltAus("die Karte vom Eiger liegt nur in mountain-master-maps und ist hier nicht da"); var o = new Ohr(); var k = Weltprobe.Neu(60, 4, Echt.Statt("seiten", () => new Selbst()).Und(() => o), true); var ich = k.Bestand[k.Spieler].Kletterer; (ich.Land, ich.Heimat, ich.Geburtstag) = ("SWISS", wohnt, T(1935, 1, 1)); int mit = Dazu(k, Berufe.Hilfsarbeit, "GERMAN", "Berlin", 60000); G(k).BeginneMit(k.Spieler, Berufe.Hilfsarbeit, 60000);
        k.BisZu(T(1963, 7, 5)); var f = k.Fahrten.Plane(new Fahrtplan("probe", Fahrtart.Tour, Eiger, "", k.Spieler, new[] { k.Spieler, mit }, k.Heute.AddDays(3), 10)).Fahrt!; while (k.SpielerAmBerg is null) k.Weiter(); Ist.Wahr(k.Kern.KarriereBetrittBerg(), "die Karte ist da"); return (k, o, f, mit);
    }

    [Pruefung]
    public static void Seine_Hausberge_kennt_man_fast_ganz()       // RED3-K, R10
    {
        (double Ich, double Mit) Kennt(string wohnt, bool gerade = false)
        {
            var (k, _, _, mit) = AmEiger(wohnt); var g = k.Kern.Gelaende!; var w = k.Kern.Welt!; var felder = g.Routen.Where(r => w.Jahr.Routen[r.Nr] == Routenstand.Bekannt && r.Ziel == Eiger).SelectMany(r => r.Felder).Distinct().ToArray();
            double Anteil(int n) => felder.Count(f => w.Karte(n).Schwierigkeit(f) == Wissensstufe.Bekannt) / (double)felder.Length; return (Anteil(k.Spieler), Anteil(mit));
        }
        var (ich, mit) = Kennt("Bern"); Console.WriteLine($"  In Bern kennt er {ich:P0} der Felder bekannter Routen am Eiger, der aus Berlin {mit:P0}"); Ist.Wahr(ich is > .86 and < .94, $"zuhause 90 %, es sind {ich:P0}"); Ist.Wahr(mit < .2, $"der andere wohnt weit weg, {mit:P0}");
    }

    [Pruefung]
    public static void Vom_Berg_kommt_alles_mit_nach_Hause()       // Anfragen 30, 36 und 37
    {
        var (k, o, f, mit) = AmEiger("Bern"); int ich = k.Spieler; var kern = k.Kern; var x = kern.Koerper(ich); x.Verfassung = 40; typeof(Koerper).GetProperty("Obergrenze")!.SetValue(x, 70.0); kern.VergissKoerper(); Ist.Wahr(ReferenceEquals(x, kern.Koerper(ich)), "vor einer neuen Tour am selben Berg behält er seinen Körper");
        // Er packt, was er wirklich hat, und am Berg geht ein Teil kaputt
        k.Geld.Bekomme(ich, 20000, Einnahme.Sonstiges); var angebot = k.Geld.Markt(ich).First(m => m.Teil == Teil.Pickel && !m.Gebraucht); if (!k.Geld.Hat(ich, Teil.Pickel)) Ist.Wahr(k.Geld.Kaufe(ich, angebot), "ein Pickel"); var a = kern.AusstattungAusDerWelt(ich)!; Ist.Wahr(a.Hat(Teil.Pickel), "er steckt im Rucksack"); var pickel = a[Teil.Pickel]!;
        var route = kern.Gelaende!.Routen.First(r => r.Ziel == Eiger && kern.Welt!.Jahr.Routen[r.Nr] == Routenstand.Bekannt && r.Felder.Length > 1); var tour = (Bergtour)typeof(Spielkern).GetMethod("BeginneFern", Alles)!.Invoke(kern, new object?[] { new[] { k.Bestand[ich].Kletterer, k.Bestand[mit].Kletterer }, route, k.Heute, Zielgewicht.Normal, new Zufall("probe"), false, true, null, null, false })!; typeof(Spielkern).GetProperty("Bergtour")!.SetValue(kern, tour);
        var m0 = tour.Gruppen[0].Leute.First(l => l.Nummer == ich); m0.Geher.Ausstattung[Teil.Pickel] = pickel; pickel.Zustand = Geraetezustand.Kaputt; var k2 = kern.Koerper(ich); k2.Verfassung = 40; typeof(Koerper).GetProperty("Obergrenze")!.SetValue(k2, 70.0);
        kern.Einsaetze.Add(new Rettungseinsatz(k.Heute, "Alpen", Rettungsstufe.Schnell, 1, 11000, new[] { ich, mit }, true, 0)); int vor = k.Geld.Konto(ich), vorMit = k.Geld.Konto(mit); kern.KarriereVomBerg(new Bergergebnis(Array.Empty<int>(), null));
        Ist.Wahr(k.Leute.Verfassung(ich) is > 39 and < 45, $"die Verfassung kommt mit, {k.Leute.Verfassung(ich):0.0}"); Ist.Wahr(k.Leute.KoerperFuerTour(ich).Obergrenze is > 69 and < 75, "was die Höhe gekostet hat, auch"); Ist.Gleich(5500, vor - k.Geld.Konto(ich), "die halbe Rechnung der Rettung"); Ist.Wahr(vorMit - k.Geld.Konto(mit) >= 5500, "der andere zahlt die andere Hälfte"); Ist.Gleich(0, kern.Einsaetze.Count, "abgerechnet"); Ist.Wahr(!k.Geld.Hat(ich, Teil.Pickel), "der kaputte Pickel ist weg");
        var frei = G(k); var g = typeof(Geldthema).GetField("_geld", Alles)!.GetValue(frei)!; dynamic? stand = null; _ = stand; var liste = g.GetType().GetMethod("Finde")!.Invoke(g, new object[] { ich })!; var fahrt = ((System.Collections.IEnumerable)liste.GetType().GetField("Frei")!.GetValue(liste)!).Cast<object>().Single(q => (int)(q.GetType().GetField("Fahrt")!.GetValue(q)!) == f.Nr); Ist.Wahr((bool)fahrt.GetType().GetField("Entschuldigt")!.GetValue(fahrt)!, "bei der Arbeit ist er entschuldigt");
    }

    [Pruefung]
    public static void Bergfuehrer_der_Gegend_sind_in_der_Naehe()       // Anfrage 37
    {
        var (k, _, _, _) = AmEiger("Bern"); for (int i = 0; i < 60; i++) Dazu(k, Berufe.Bergfuehrer, "SWISS", "Interlaken"); int da = 0; for (int t = 0; t < 9; t++) { da += k.Zeit.FuehrerInDerNaehe().Count; k.FolgeDemBerg(k.Heute.AddDays(1)); } Console.WriteLine($"  {da} Führungen in der Nähe an neun Tagen"); Ist.Wahr(da > 0, "manchmal führt dort einer");
    }
}
