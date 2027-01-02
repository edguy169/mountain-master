using System.Globalization;
using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Fern;
using MountainMaster.Kern.Karriere.Zeit;
using MountainMaster.Tests.Karriere.Fern;

namespace MountainMaster.Tests.Karriere.Zeit;

/// <summary>Unsichere Gegenden, zwei Teams am selben Berg und der Spieler auf der Karte (WM0.2, WM0.4, P76, P115, P116, P131, P312).</summary>
public static class BergTests
{
    private const string Eiger = ReisenTests.Eiger;
    /// <summary>Hört alles mit.</summary>
    private sealed class Ohr : Thema { public override string Kennung => "ohr"; public readonly List<Meldung> Alles = new(); protected override void Verbinde() => Auf<Meldung>(Alles.Add); public IEnumerable<T> Von<T>() => Alles.OfType<T>(); }
    /// <summary>So antwortet das Thema Seiten, wenn der Spieler seine Touren selbst am Berg spielt.</summary>
    private sealed class Selbst : Kern.Karriere.Platzhalter.SeitenPlatzhalter { public override bool SpieltAmBerg => true; }
    private static Themenwahl Themen => Themenwahl.Nur("zeit", "fern").Statt("planung", () => new Fernwelt.Ruhe());
    private static (Karrierewelt K, Ohr O) Neu(int leute, long saat = 1, bool spieler = false) { Ohr? o = null; var t = Themen.Und(() => o = new Ohr()); if (spieler) t = t.Statt("seiten", () => new Selbst()); var k = Weltprobe.Neu(leute, saat, t, spieler); return (k, o!); }
    /// <summary>Lädt den ganzen Kern in einen frischen. Danach sind alle Themen echt, deshalb wird die Welt noch einmal mit denselben Platzhaltern gebaut.</summary>
    private static Karrierewelt Geladen(Karrierewelt k, Themenwahl themen, Spielstand? s = null)
    {
        s ??= k.Kern.Speicherstand(); var kern = KletterHilfe.Neu(99); string pfad = Path.GetTempFileName(); try { SpielstandDatei.Speichern(pfad, s); kern.Uebernehme(SpielstandDatei.Laden(pfad).Spielstand); } finally { File.Delete(pfad); }
        return Karrierewelt.Laden(kern, System.Text.Json.Nodes.JsonNode.Parse(s.Stand["karriere"]!.ToJsonString())!.AsObject(), themen);
    }
    private static int[] Freie(Karrierewelt k, int zahl, int ab = 0) => k.Bestand.Lebende.Where(p => p.Nummer != k.Spieler && k.Leute.KannKlettern(p.Nummer) && k.Fahrten.Von(p.Nummer).Count == 0).Skip(ab).Take(zahl).Select(p => p.Nummer).ToArray();
    private static void Stark(Karrierewelt k, params int[] wer) { foreach (int w in wer) for (int f = 0; f < 10; f++) k.Bestand[w].Kletterer.Koennen[f] = 9; }

    [Pruefung]
    public static void Im_Krieg_passiert_so_oft_etwas_wie_im_Konzept()
    {
        var (k, o) = Neu(1000, 3); string ziel = ReisenTests.Finde("_KOH_E_BANDAKA"); k.BisZu(new DateOnly(1979, 5, 1)); var frei = Freie(k, 900); int fahrten = 0;
        for (int i = 0; i + 1 < frei.Length; i += 2) if (k.Fahrten.Plane(new Fahrtplan("probe", Fahrtart.Tour, ziel, "", frei[i], new[] { frei[i], frei[i + 1] }, k.Heute.AddDays(i % 30), 28)).Fahrt is not null) fahrten++;
        k.BisZu(new DateOnly(1982, 5, 1)); var z = o.Von<Zwischenfall>().ToArray(); double mit = z.Select(x => x.Fahrt.Nr).Distinct().Count() / (double)fahrten; int entfuehrt = z.Count(x => x.Art == Zwischenfallart.Entfuehrt), frei2 = o.Von<Freigekommen>().Count();
        Console.WriteLine(string.Create(CultureInfo.InvariantCulture, $"  {fahrten} Fahrten zu zweit für vier Wochen: bei {mit:P0} passiert etwas, {z.Count(x => x.Art == Zwischenfallart.Raub)} mal Raub, {z.Count(x => x.Art == Zwischenfallart.Festgehalten)} festgehalten, {entfuehrt} entführt, {z.Count(x => x.Art == Zwischenfallart.Ueberfall)} überfallen mit {z.Sum(x => x.Tote.Count)} Toten"));
        Ist.Wahr(mit is > .22 and < .36, "in vier Wochen passiert bei rund 30 % etwas"); Ist.Gleich(entfuehrt, frei2, "jede Entführung geht zu Ende"); Ist.Gleich(0, k.Fahrten.Alle.Count, "alle Fahrten sind vorbei"); foreach (var x in z.Where(x => x.Art == Zwischenfallart.Entfuehrt)) Ist.Wahr(!k.Zeit.Entfuehrt(x.Fahrt.Nr), "niemand bleibt vergessen");
    }

    [Pruefung]
    public static void Entfuehrte_kommen_spaeter_heim_auch_wenn_man_dazwischen_speichert()
    {
        var (k, _) = Neu(1000, 3); string ziel = ReisenTests.Finde("_KOH_E_BANDAKA"); k.BisZu(new DateOnly(1979, 5, 1)); var frei = Freie(k, 400); for (int i = 0; i + 1 < frei.Length; i += 2) k.Fahrten.Plane(new Fahrtplan("probe", Fahrtart.Tour, ziel, "", frei[i], new[] { frei[i], frei[i + 1] }, k.Heute.AddDays(5), 28));
        int gefangen = 0; for (int t = 0; t < 120; t++) { k.Weiter(); if ((gefangen = k.Fahrten.Alle.FirstOrDefault(f => k.Zeit.Entfuehrt(f.Nr))?.Nr ?? 0) > 0 && t > 45) break; } Ist.Wahr(gefangen > 0, "jemand ist entführt"); var h = Geladen(k, Themen.Und(() => new Ohr())); Ist.Gleich(Weltprobe.Stand(k), Weltprobe.Stand(h), "gleich nach dem Laden"); Ist.Wahr(h.Zeit.Entfuehrt(gefangen), "auch dort gefangen");
        k.Weiter(200); h.Weiter(200); Ist.Gleich(Weltprobe.Stand(k), Weltprobe.Stand(h), "und 200 Tage später auch");
    }

    [Pruefung]
    public static void Wollen_zwei_Teams_denselben_freien_Gipfel_entscheiden_sie_ob_sie_teilen()
    {
        var (k, o) = Neu(400, 5); k.BisZu(new DateOnly(1963, 5, 20)); string ziel = k.Regeln.Berge.Alle.First(b => k.Fern.HatBlatt(b.Id) && !k.Ruhm.SchonGeschafft(b.Id) && b.Hoehe is > 5500 and < 6400 && k.Zeit.Sicherheit(b.Id, k.Heute) == Unsicherheit.Sicher).Id; var l = Freie(k, 40);
        for (int i = 0; i + 1 < l.Length; i += 2) k.Fahrten.Plane(new Fahrtplan("probe", Fahrtart.Tour, ziel, "", l[i], new[] { l[i], l[i + 1] }, k.Heute.AddDays(1), 20)); k.Weiter(150); var m = o.Von<KonkurrenzAmBerg>().ToArray(); Console.WriteLine($"  {k.Regeln.Berge[ziel].Name}: {m.Length} mal treffen sich zwei, {m.Count(x => x.Zusammen)} mal teilen sie"); Ist.Wahr(m.Length > 0, "sie treffen sich"); Ist.Gleich(0, k.Zeit.WerIstAm(ziel).Count, "danach ist niemand mehr da");
    }

    // ---- Mit der Karte -------------------------------------------------------------------------------------------------------------------------

    private static (Karrierewelt K, Ohr O, Fahrt F) SpielerAmEiger(long saat, DateOnly tag)
    {
        if (Ort.Karte(Ort.Eiger) is null) throw new PruefungFaelltAus("die Karte vom Eiger liegt nur in mountain-master-maps und ist hier nicht da");
        var (k, o) = Neu(300, saat, true); k.Bestand[k.Spieler].Kletterer.Heimat = "München"; k.Geld.Bekomme(k.Spieler, 5000, Einnahme.Sonstiges); k.BisZu(tag); var mit = Freie(k, 1)[0]; Stark(k, k.Spieler, mit);
        return (k, o, k.Fahrten.Plane(new Fahrtplan("probe", Fahrtart.Tour, Eiger, "", k.Spieler, new[] { k.Spieler, mit }, k.Heute.AddDays(3), 14)).Fahrt!);
    }
    private static void Schicke(Karrierewelt k, int teams, int inTagen, string ziel = Eiger) { for (int i = 0; i < teams; i++) { var l = Freie(k, 2, 20 + i * 3); Stark(k, l); k.Fahrten.Plane(new Fahrtplan("probe", Fahrtart.Tour, ziel, "", l[0], l, k.Heute.AddDays(inTagen), 24)); } }

    [Pruefung]
    public static void Der_Spieler_betritt_den_Berg_die_anderen_klettern_neben_ihm_und_danach_steht_alles_in_der_Welt()
    {
        var (k, o, f) = SpielerAmEiger(4, new DateOnly(1963, 7, 5)); Schicke(k, 6, 1); k.Weiter(2); while (k.SpielerAmBerg is null) k.Weiter(); int vorher = o.Von<VomBergZurueck>().Count();
        Ist.Wahr(k.Kern.KarriereBetrittBerg(), "die Karte ist da"); Ist.Gleich("massiv_06_eiger_moench_jungfrau", o.Von<KarteGewechselt>().Single().Ordner, "die Welt weiß, wo er ist"); Ist.Wahr(k.Kern.Gemeinschaft is not null && k.Kern.Welt!.Wetter.Saat == k.Saat, "dieselbe Welt, dasselbe Wetter"); Schicke(k, 6, 1);
        int nebenan = 0; for (int t = 0; t < 20; t++) { k.FolgeDemBerg(k.Heute.AddDays(1)); nebenan = Math.Max(nebenan, k.Zeit.InDerNaehe().Count(x => x.AufDerKarte)); }
        Ist.Wahr(nebenan > 0, "andere klettern auf seiner Karte"); int nummer = f.Leute[1]; k.Kern.BeginneTour(f.Leute, 0, k.Heute); typeof(Koerper).GetProperty("Ursache")!.SetValue(k.Kern.Koerper(nummer), Todesursache.Lawine); double war = k.Beziehungen.Sympathie(k.Spieler, nummer); k.Kern.KarriereVomBerg(new Bergergebnis(new[] { k.Spieler }, k.Heute.AddDays(-1))); k.Weiter(150);
        Ist.Wahr(!k.Bestand.Lebt(nummer), "wer am Berg gestorben ist, ist auch in der Welt tot"); Ist.Wahr(o.Von<Gipfel>().Any(g => g.Fahrt == f), "der Gipfel zählt"); Ist.Wahr(k.Fahrten.Alle.Count == 0, "alle sind zuhause, noch weg: " + string.Join("; ", k.Fahrten.Alle.Select(x => $"{x.Nr} {x.Stand} ab {x.BergAb} bis {x.BergBis}, zurück {x.Rueckkehr}, heute {k.Heute}"))); Ist.Gleich(13, o.Von<VomBergZurueck>().Count(), "alle zwölf Teams und der Spieler kamen zurück"); Ist.Gleich(null, k.Kern.Gelaende, "zuhause ist keine Karte mehr geladen");
        Console.WriteLine($"  Bis zu {nebenan} Teams neben dem Spieler, {o.Von<Gipfel>().Count()} mal ein Gipfel, {o.Von<Gestorben>().Count()} Tote, {o.Von<AmBergGelernt>().Count()} haben etwas gelernt, {vorher} waren vorher schon weg");
    }

    /// <summary>Expeditionen vom Frühjahr haben Seile und Lager dagelassen. Bis zum Herbst haben Lawinen, Steine und Stürme ihren Teil davon geholt (P115, P118).</summary>
    [Pruefung]
    public static void Wer_spaeter_kommt_findet_den_Berg_so_vor_wie_die_Monate_davor_ihn_gelassen_haben()
    {
        if (Ort.Karte(Ort.Everest) is null) throw new PruefungFaelltAus("die Karte vom Everest liegt nur in mountain-master-maps und ist hier nicht da"); var (k, o) = Neu(300, 9, true); k.Geld.Bekomme(k.Spieler, 20000, Einnahme.Sonstiges);
        for (int i = 0; i < 4; i++) { var l = Freie(k, 6, i * 7); Stark(k, l); foreach (int w in l) k.Geld.Bekomme(w, 20000, Einnahme.Sonstiges); k.Fahrten.Plane(new Fahrtplan("probe", Fahrtart.Expedition, ReisenTests.Everest, "ROUTE_MOUNT_EVEREST_SOUTHEAST_RIDGE_SOUTH_COL", l[0], l, new DateOnly(1963, 2, 1), 100)); }
        k.Fahrten.Plane(new Fahrtplan("probe", Fahrtart.Expedition, ReisenTests.Everest, "", k.Spieler, new[] { k.Spieler }, new DateOnly(1963, 8, 15), 90)); while (k.SpielerAmBerg is null) k.Weiter(20); int fahrten = o.Von<FerneTourVorbei>().Count(x => x.Expedition);
        var uhr = System.Diagnostics.Stopwatch.StartNew(); Ist.Wahr(k.Kern.KarriereBetrittBerg(), "die Karte ist da"); double s = uhr.Elapsed.TotalSeconds; int seile = k.Kern.Unterwegs.Fixseile.Anzahl, lager = k.Kern.Lagerbuch.Alle.Count(x => !x.Weg), weg = k.Kern.Lagerbuch.Alle.Count(x => x.Weg), kaputt = k.Kern.Lagerbuch.Alle.Where(x => !x.Weg).Sum(x => x.Zelte.Count(z => z == MountainMaster.Kern.Bewegung.Geraetezustand.Kaputt)), zelte = k.Kern.Lagerbuch.Alle.Where(x => !x.Weg).Sum(x => x.Zelte.Count);
        Console.WriteLine(string.Create(CultureInfo.InvariantCulture, $"  {fahrten} Expeditionen im Frühjahr. Im Herbst hängen noch {seile} Stück Seil, {lager} Lager stehen, {weg} sind verschüttet, von {zelte} Zelten sind {kaputt} kaputt. Betreten in {s:0.0} s"));
        Ist.Wahr(fahrten == 4 && lager + weg > 0, "sie haben etwas dagelassen"); Ist.Wahr(k.Kern.Lagerbuch.Alle.All(x => x.Weg || x.Stand == Kern.Welt.Wetter.TagNr(k.Heute)), "alle Lager sind bis heute gerechnet");
        k.Verteiler.Schritt(k.Zeit.VerlaesstBerg); Ist.Wahr(k.Kern.KarriereBetrittBerg(), "noch einmal"); Ist.Gleich(seile, k.Kern.Unterwegs.Fixseile.Anzahl, "am selben Tag noch einmal betreten ändert nichts an den Seilen");
    }

    // Saat 3 statt 6: Bei 6 gibt das Wetter wochenlang kein Fenster, dann warten alle Teams unten und es gibt nichts zu prüfen
    [Pruefung]
    public static void Speichern_mitten_am_Berg_geht_genau_gleich_weiter()
    {
        var (k, _, f) = SpielerAmEiger(3, new DateOnly(1963, 7, 5)); Schicke(k, 6, 2); while (k.SpielerAmBerg is null) k.Weiter(); Ist.Wahr(k.Kern.KarriereBetrittBerg(), "die Karte ist da"); Schicke(k, 5, 1); int bester = 0; string? stand = null; Spielstand? s = null;
        for (int t = 0; t < 8 && s is null; t++) { k.FolgeDemBerg(k.Heute.AddDays(1)); bester = k.Zeit.InDerNaehe().Count(x => x.AufDerKarte); if (bester > 0) s = k.Kern.Speicherstand(); } Ist.Wahr(s is not null, "gespeichert, während andere auf der Karte klettern");
        var h = Geladen(k, Themen.Und(() => new Ohr()).Statt("seiten", () => new Selbst()), s); stand = Weltprobe.Stand(k); Ist.Gleich(stand, Weltprobe.Stand(h), "gleich nach dem Laden");
        for (int t = 0; t < 6; t++) { k.FolgeDemBerg(k.Heute.AddDays(1)); h.FolgeDemBerg(h.Heute.AddDays(1)); Ist.Gleich(Weltprobe.Stand(k), Weltprobe.Stand(h), $"und {t + 1} Tage später"); }
        k.Verteiler.Schritt(() => k.Zeit.BeendeBerg(f, Bergergebnis.Umgekehrt)); h.Verteiler.Schritt(() => h.Zeit.BeendeBerg(h.Fahrten.Finde(f.Nr)!, Bergergebnis.Umgekehrt)); k.Weiter(30); h.Weiter(30); Ist.Gleich(Weltprobe.Stand(k), Weltprobe.Stand(h), "auch zuhause"); Console.WriteLine($"  {bester} Teams waren beim Speichern auf der Karte");
    }

    [Pruefung]
    public static void Fehlt_die_Karte_laeuft_die_Fahrt_des_Spielers_fern()
    {
        var (k, o) = Neu(200, 2, true); string? ohne = Regal(k).Karten.Where(x => !new Kartenlager(k.Kern.Wurzel).GibtEs(x.Ordner)).SelectMany(x => x.Ziele).FirstOrDefault(z => k.Regeln.Berge.Finde(z) is not null); var ziel = ohne ?? ReisenTests.Finde("_KOH_E_BANDAKA"); k.Geld.Bekomme(k.Spieler, 20000, Einnahme.Sonstiges); k.BisZu(new DateOnly(1963, 6, 1));
        var f = k.Fahrten.Plane(new Fahrtplan("probe", Fahrtart.Tour, ziel, "", k.Spieler, new[] { k.Spieler }, k.Heute.AddDays(1), 10)).Fahrt!; while (k.SpielerAmBerg is null) k.Weiter(); if (ohne is not null) Ist.Wahr(!k.Kern.KarriereBetrittBerg(), "die Karte gibt es hier nicht"); k.Kern.KarriereBergFern(); Ist.Gleich(null, k.SpielerAmBerg, "er ist wieder unten"); Ist.Wahr(o.Von<VomBergZurueck>().Any(x => x.Fahrt == f), "die Welt weiß es"); Console.WriteLine(ohne is null ? "  Alle Karten liegen hier, gerechnet wurde trotzdem fern" : $"  {k.Regeln.Berge[ziel].Name} ohne Karte");
    }
    private static Blattregal Regal(Karrierewelt k) => Blattregal.Von(k.Kern);

    [Pruefung]
    public static void Hoechstens_drei_Karten_sind_zugleich_im_Speicher()
    {
        var l = new Kartenlager(Ort.Wurzel()); var da = new[] { Ort.Yosemite, Ort.WadiRum, Ort.Fraenkische, "massiv_134_meteora", "massiv_136_mount_piddington" }.Where(l.GibtEs).ToArray(); if (da.Length < 4) throw new PruefungFaelltAus("dafür müssen die Karten daneben liegen");
        l.Hole(da[0]); l.Bereite(da.Skip(1), da[0]); Ist.Gleich(3, l.Geladen.Count, "die eigene und zwei Nachbarn"); Ist.Gleich(da[0], l.Geladen[^1], "die eigene bleibt am längsten"); var uhr = System.Diagnostics.Stopwatch.StartNew(); Ist.Wahr(ReferenceEquals(l.Hole(da[0]).Gelaende, l.Hole(da[0]).Gelaende) && uhr.ElapsedMilliseconds < 50, "was da ist, wird nicht neu gelesen");
        l.Hole(da[3]); Ist.Wahr(l.Geladen.Count == 3 && !l.Geladen.Contains(da[1]), "die älteste ist weg"); l.VergissAlle(); Ist.Gleich(0, l.Geladen.Count, "zuhause keine");
    }
}
