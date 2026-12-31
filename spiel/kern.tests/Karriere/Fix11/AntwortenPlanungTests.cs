using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Tests.Karriere.Geld;

namespace MountainMaster.Tests.Karriere.Fix11;

/// <summary>Zu jeder Antwort auf eine Frage aus der Planung und zu jeder Geldbuchung dort eine Prüfung, die die Wirkung nachsieht (RED4-C F19).</summary>
public static class AntwortenPlanungTests
{
    private const string Eiger = Geldprobe.Eiger, Everest = Geldprobe.Everest, ElCapitan = "OBJ_NORTH_AMERICA_WESTERN_CORDILLERA_SIERRA_NEVADA_EL_CAPITAN", Elbrus = "OBJ_CAUCASUS_GREATER_CAUCASUS_MOUNT_ELBRUS";
    private static object Kopf(Karrierewelt k, int wer) => Innen.Feld<System.Collections.IDictionary>(k.Planung, "_kopf")[wer]!;
    private static System.Collections.IList Plaene(Karrierewelt k, int wer) => Innen.Feld<System.Collections.IList>(Kopf(k, wer), "Plaene");
    private static int Mensch(Karrierewelt k, int koennen, int geld, string land = "GERMAN", string ort = "München", params string[] zuege) { var x = Geldprobe.Mensch(k.Kern, land, ort, 30, zuege); for (int i = 0; i < 10; i++) x.Koennen[i] = (byte)koennen; k.Bestand.Nimm(x); ((Kern.Karriere.Geld.Geldthema)k.Geld).BeginneMit(x.Nummer, "WEALTHY", geld); return x.Nummer; }
    private static (Karrierewelt K, int Ich, int Freund) Welt() { var k = Weltprobe.Neu(80, 3, WeiterspielenTests.MitFragen, true); int ich = k.Spieler; var x = k.Bestand[ich].Kletterer; (x.Land, x.Heimat) = ("GERMAN", "München"); for (int i = 0; i < 10; i++) x.Koennen[i] = 9; WeiterspielenTests.Laufe(k, 3); ((Kern.Karriere.Geld.Geldthema)k.Geld).BeginneMit(ich, "WEALTHY", 60000); int f = Mensch(k, 9, 60000); foreach (var (a, b) in new[] { (ich, f), (f, ich) }) { k.Beziehungen.LerntKennen(a, b, Kennenlernort.Tour); k.Beziehungen.Aendere(a, b, 40, 45); } foreach (var q in k.Fragen.Offen.ToArray()) k.Fragen.Beantworte(q.Nr, q.OhneAntwort); return (k, ich, f); }
    private static Fahrt Tour(Karrierewelt k, int leiter, int[] leute, int ab = 20, string ziel = Eiger) => k.Fahrten.Plane(new Fahrtplan("planung", Fahrtart.Tour, ziel, "", leiter, leute, k.Heute.AddDays(ab), 4)).Fahrt ?? throw new PruefungFehlt("die Fahrt ging nicht");

    private static object Plan(Karrierewelt k, long nr, string ziel, int ab, int fahrt = 0) { var t = typeof(Karrierewelt).Assembly.GetTypes().First(x => x.Name == "Planstand"); var p = System.Runtime.CompilerServices.RuntimeHelpers.GetUninitializedObject(t); foreach (var (n, x) in new (string, object)[] { ("Nr", nr), ("Ziel", ziel), ("Route", ""), ("Art", Vorhabenart.Tour), ("Ab", k.Heute.AddDays(ab).DayNumber), ("Tage", 4), ("Fahrt", fahrt), ("Kosten", 300) }) Innen.Setze(p, n, x); return p; }

    // ---- Der Traum ----

    [Pruefung]
    public static void Traum_waehlen_behalten_und_aufgeben()       // P216
    {
        for (int wahl = 0; wahl < 3; wahl++) { var (k, ich, _) = Welt(); k.Verteiler.Schritt(() => k.Planung.SetzeTraum(ich, null)); k.Sag("planung/traum", wahl, 0, 0, "4:" + Everest + "\n14:" + Eiger); var t = k.Planung.Lebenstraum(ich); Ist.Gleich(wahl == 0 ? 4 : wahl == 1 ? 14 : 0, t?.Nr ?? 0, $"Antwort {wahl}"); }
        foreach (int wahl in new[] { 0, 1 }) { var (k, ich, _) = Welt(); k.Verteiler.Schritt(() => k.Planung.SetzeTraum(ich, new Vorsatz(14, Eiger))); double v = k.Leute.Verfassung(ich); var vorher = k.Planung.Lebenstraum(ich)!; k.Sag("planung/noch", wahl); Ist.Gleich(wahl == 0, k.Planung.Lebenstraum(ich) is not null, $"willst du das noch, Antwort {wahl}"); Ist.Gleich(wahl == 1, k.Leute.Verfassung(ich) < v, "aufgeben tut weh"); Ist.Gleich(wahl == 1, k.Offen("planung/traum") is not null, "danach sucht er sich einen neuen"); }
        for (int wahl = 0; wahl < 3; wahl++) { var (k, ich, _) = Welt(); k.Verteiler.Schritt(() => k.Planung.SetzeTraum(ich, new Vorsatz(14, Eiger))); k.Sag("planung/schneller", wahl); Ist.Gleich(wahl < 2, k.Planung.Lebenstraum(ich) is not null, $"ein anderer war schneller, Antwort {wahl}"); Ist.Gleich(wahl == 2, k.Offen("planung/traum") is not null, "wer es lässt, sucht sich etwas Neues"); if (wahl < 2) { int art = Convert.ToInt32(Innen.Feld<object>(Innen.Feld<object>(Kopf(k, ich), "Traum"), "EigeneArt")); Ist.Wahr(wahl == 0 ? art == 3 : art is 1 or 2, $"trotzdem oder auf eigene Art: {art}"); } }
    }

    // ---- Touren ----

    [Pruefung]
    public static void Vorschlag_annehmen_oder_spaeter()       // P217, P226
    {
        for (int wahl = 0; wahl < 3; wahl++)
        {
            var (k, ich, freund) = Welt(); k.Vormerkliste.Fuer(ich).Where(v => v.Art == "planung/vorschlag").ToList().ForEach(v => k.Vormerkliste.Streiche(v.Nr)); if (wahl == 2) { k.Verteiler.Schritt(() => k.Zeit.BleibeBei(ich, ElCapitan)); Ist.Gleich(ElCapitan, k.Zeit.WohntBei(ich), "er wohnt dort"); }
            string tour = string.Join('\t', (int)Vorhabenart.Tour, Eiger, "", k.Heute.AddDays(30).DayNumber, 4, 100, freund); k.Sag("planung/tour", wahl, 0, 0, tour); var f = k.Fahrten.Von(ich).SingleOrDefault(x => x.Ziel == Eiger); Ist.Gleich(wahl == 0, f is not null, $"geplant, Antwort {wahl}"); if (f is not null) Ist.Wahr(f.Leiter == ich && f.Leute.Contains(freund), "mit seinem Freund");
            if (wahl == 1) Ist.Gleich(k.Heute.AddDays(60), k.Vormerkliste.Fuer(ich).Single(v => v.Art == "planung/vorschlag").Tag, "in zwei Monaten fragt er wieder"); if (wahl == 2) { for (int i = 0; i < 40 && k.Zeit.WohntBei(ich).Length > 0; i++) WeiterspielenTests.Laufe(k, 1); Ist.Gleich("", k.Zeit.WohntBei(ich), "er fährt heim"); }
        }
    }

    [Pruefung]
    public static void Mitkommen_und_als_Zweiter_einspringen()       // P298, P84
    {
        foreach (int wahl in new[] { 0, 1 })
        {
            var (k, ich, freund) = Welt(); int dritter = Mensch(k, 9, 60000); var f = Tour(k, freund, new[] { freund, dritter }, 40); var nein = new List<Abgesagt>(); k.Verteiler.Hoere<Abgesagt>("pruefung", nein.Add); k.Sag("planung/mitkommen", wahl, freund, f.Nr, Eiger + "|planung/dazu"); WeiterspielenTests.Laufe(k, 20); Ist.Gleich(wahl == 0, f.Leute.Contains(ich), $"kommst du mit, Antwort {wahl}"); Ist.Gleich(wahl == 1, nein.Any(n => n.Wer == ich), "ein Nein erfährt der andere");
        }
        foreach (int wahl in new[] { 0, 1 })
        {
            var (k, ich, freund) = Welt(); var p = Plan(k, 991, Eiger, 30); Plaene(k, freund).Add(p);
            k.Sag("planung/zweiter", wahl, freund, 991); var f = k.Fahrten.Von(freund).FirstOrDefault(x => x.Leute.Contains(ich)); Ist.Gleich(wahl == 0, f is not null, $"zu zweit, Antwort {wahl}"); Ist.Gleich(wahl == 0, Plaene(k, freund).Contains(p), "ohne den Zweiten lässt er es");
        }
    }

    [Pruefung]
    public static void Weiterziehen_spart_die_Heimreise()       // P226
    {
        foreach (string frage in new[] { "planung/weiter", "planung/weiter_mit" }) foreach (int wahl in new[] { 0, 1, 2 })
        {
            var (k, ich, freund) = Welt(); var alt = Tour(k, frage == "planung/weiter" ? ich : freund, new[] { ich, freund }, 2, ElCapitan); for (int i = 0; i < 200 && alt.Stand != Fahrtstand.Rueckreise; i++) { k.Weiter(1); if (alt.Stand != Fahrtstand.Rueckreise) foreach (var q in k.Fragen.Offen.ToArray()) k.Fragen.Beantworte(q.Nr, q.OhneAntwort); } Ist.Gleich(Fahrtstand.Rueckreise, alt.Stand, "der Berg ist vorbei"); foreach (var q in k.Fragen.Offen.ToArray()) k.Fragen.Beantworte(q.Nr, q.OhneAntwort); if (!k.Bestand.Lebt(freund) || alt.Stand != Fahrtstand.Rueckreise) continue;
            string ziel = k.Regeln.Berge.In(k.Regeln.Berge[ElCapitan].Laender[0]).Select(b => b.Id).Where(z => z != ElCapitan && k.Regeln.Fahrtart(z) == Fahrtart.Tour && Innen.Rufe(k.Planung, "BesteWahl", ich, z, Weg(k, z)) is not null).FirstOrDefault(z => k.Planung.KaemeMit(freund, ich, z, k.Heute.AddDays(6), k.Heute.AddDays(12)) is var m && (m.Ja || m.Grund == Neingrund.AnderePlaene)) ?? throw new PruefungFehlt("kein Ziel, das ihm gefällt"); int zurueck = Zurueck(k, ich); if (frage == "planung/weiter") k.Sag(frage, wahl, 0, alt.Nr, string.Join('\t', (int)Vorhabenart.Tour, ziel, Weg(k, ziel), k.Heute.AddDays(6).DayNumber, 3, 100, freund));
            else { Fahrt? neu = null; k.Verteiler.Schritt(() => neu = k.Fahrten.Plane(new Fahrtplan("planung", Fahrtart.Tour, ziel, "", freund, new[] { freund }, k.Heute.AddDays(6), 3), schonDort: true).Fahrt); if (neu is null) throw new PruefungFehlt("der andere kann nicht weiterziehen"); k.Sag(frage, wahl, freund, alt.Nr, neu.Nr.ToString()); }
            bool weiter = k.Fahrten.Von(ich).Any(f => f.Ziel == ziel); Ist.Gleich(wahl == 0, weiter, $"{frage}, Antwort {wahl}"); Ist.Gleich(wahl == 1 ? ElCapitan : "", k.Zeit.WohntBei(ich), "nur wer bleibt, wohnt dort"); Ist.Gleich(wahl < 2, Zurueck(k, ich) > zurueck, $"{frage}, Antwort {wahl}: was er für die Heimfahrt bezahlt hat, kommt zurück");
        }
    }
    private static string Weg(Karrierewelt k, string ziel) => k.Fern.Routen(ziel).Where(r => r.Bekannt).OrderBy(r => Math.Max(r.Fels, r.Eis)).FirstOrDefault()?.Id ?? "";
    private static int Zurueck(Karrierewelt k, int ich) => k.Geld.Buchungen(ich).Where(b => b.Was == nameof(Einnahme.Zurueck)).Sum(b => b.Betrag);

    // ---- Was ohne Frage geschieht ----

    [Pruefung]
    public static void Grenzen_gelten_auch_beim_Mitkommen()       // P75, P229
    {
        var k = Weltprobe.Neu(80, 3); int west = Mensch(k, 7, 60000), west2 = Mensch(k, 7, 60000), ost = Mensch(k, 7, 60000, "RUSSIAN", "Moskau"), ost2 = Mensch(k, 7, 60000, "RUSSIAN", "Moskau"); bool Erreicht(int a, int b) => (bool)Innen.Rufe(k.Planung, "ErreichbarTrotzMauer", a, b)!; Ist.Wahr(Erreicht(west, west2) && Erreicht(ost, ost2) && !Erreicht(west, ost) && !Erreicht(ost, west), "über die Grenze fragt niemand");
        k.Beziehungen.LerntKennen(ost, west, Kennenlernort.Tour); k.Beziehungen.Aendere(ost, west, 30, 40); var z = k.Planung.KaemeMit(ost, west, Eiger, k.Heute.AddDays(100), k.Heute.AddDays(110)); Ist.Wahr(!z.Ja && z.Grund == Neingrund.DarfNicht, $"aus dem Staatskader darf er nicht an den Eiger: {z.Grund}"); Ist.Wahr(k.Planung.KaemeMit(ost, ost2, Elbrus, k.Heute.AddDays(100), k.Heute.AddDays(110)).Grund != Neingrund.DarfNicht, "im eigenen Land schon");
        // Nepal ist von 1965 bis 1968 zu
        var blick = Innen.Rufe(Innen.Feld<object>(k.Planung, "R"), "Berg", Everest); bool Darf(int jahr) => (bool)Innen.Rufe(k.Planung, "Darf", west, blick, new DateOnly(jahr, 4, 1))!; Ist.Wahr(Darf(1963) && !Darf(1966) && Darf(1970), "ein gesperrtes Land ist zu");
        // Im Kader zahlt der Staat
        int Kostet(int wer, string ziel) => (int)Innen.Rufe(k.Planung, "Braucht", wer, ziel, Fahrtart.Tour, 2, k.Heute.AddDays(100), 5)!; Ist.Gleich(0, Kostet(ost, Elbrus), "im Staatskader kostet es ihn nichts"); Ist.Wahr(Kostet(west, Eiger) > 0, "alle anderen zahlen selbst");
    }

    [Pruefung]
    public static void Abgesagt_ist_aus_dem_Kopf()
    {
        var k = Weltprobe.Neu(80, 3); int a = Mensch(k, 7, 60000), b = Mensch(k, 7, 60000); k.Beziehungen.LerntKennen(a, b, Kennenlernort.Tour); var f = Tour(k, a, new[] { a, b }, 60); Plaene(k, a).Clear(); int frei = k.Planung.Zurueckgelegt(a); Plaene(k, a).Add(Plan(k, 992, Eiger, 60, f.Nr)); Innen.Tue(k, k.Planung, "Notiere", f, 992L, Vorhabenart.Tour, 0); bool Weiss(int w) => Plaene(k, w).Cast<object>().Any(p => Convert.ToInt32(Innen.Feld<object>(p, "Fahrt")) == f.Nr);
        Ist.Wahr(Weiss(a) && k.Planung.Zurueckgelegt(a) == frei + 300, "er hat es vor und legt Geld zurück"); k.Fahrten.SageAb(f, Platzgrund.Abgesagt); Ist.Wahr(!Weiss(a), "danach nicht mehr"); Ist.Gleich(frei, k.Planung.Zurueckgelegt(a), "das Geld ist wieder frei"); Ist.Wahr(!Innen.Feld<System.Collections.IDictionary>(k.Planung, "_fahrten").Contains(f.Nr), "nirgends mehr");
    }

    [Pruefung]
    public static void Ein_Unglueck_geht_an_den_anderen_nicht_vorbei()       // P248
    {
        var k = Weltprobe.Neu(80, 3); var r = Innen.Feld<object>(k.Planung, "R"); string will = new[] { "Stur", "Ehrgeizig", "Stolz", "Wetteifernd", "Abenteuerlustig" }.First(z => { int x = Mensch(k, 5, 100, zuege: z); return (bool)Innen.Rufe(r, "WillZurueck", Innen.Rufe(k.Planung, "Wesen", x))!; }); int a = Mensch(k, 7, 60000, zuege: will), tot = Mensch(k, 7, 60000); var f = Tour(k, a, new[] { a, tot }, 1); for (int i = 0; i < 20 && f.Stand is Fahrtstand.Geplant; i++) k.Weiter(1);
        k.Leute.Stirbt(tot, Todesart.AmBerg, Eiger, Todesursache.Lawine); Ist.Wahr(k.Planung.Ziele(a).Any(z => z.Nr == 145 && z.Berg == Eiger), $"wer {will} ist, will dorthin zurück");
    }

    [Pruefung]
    public static void Geklettert_ist_von_der_Merkliste()       // P219
    {
        var k = Weltprobe.Neu(80, 3); int a = Mensch(k, 8, 60000), b = Mensch(k, 8, 60000); string neu = k.Fern.Routen(Eiger).First(x => !x.Bekannt).Id; foreach (int w in new[] { a, b }) k.Verteiler.Schritt(() => k.Planung.MerkeLinie(w, Eiger, neu)); Ist.Wahr(k.Planung.Merkliste(a).Any(m => m.Route == neu), "gemerkt"); k.Verteiler.Melde(new RouteEroeffnet(Eiger, neu, "Probe", new[] { b }, k.Heute)); Ist.Wahr(k.Planung.Merkliste(a).Concat(k.Planung.Merkliste(b)).All(m => m.Route != neu), "jetzt ist sie geklettert");
    }
}
