using MountainMaster.Kern;
using MountainMaster.Kern.AndereTeams;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Notfall;
using MountainMaster.Kern.Karriere.Zeit;
using MountainMaster.Kern.Welt;
using MountainMaster.Tests.Karriere.Fern;
using MountainMaster.Tests.Notfall;

namespace MountainMaster.Tests.Karriere.Fix9;

/// <summary>FIX-9, kleinere Stellen, an denen Welt und Berg zusammenkommen.</summary>
public static class BergWeltTests
{
    [Pruefung]
    public static void In_heissen_Felsgebieten_ist_im_Hochsommer_niemand()
    {
        var (k, _) = Probe9.Neu(20, 1, false); var r = k.Kern.Teamregeln; var hand = k.Regeln.Daten["reisezeit"].GetProperty("von_hand").GetProperty("zonen"); int anders = 0;
        foreach (var z in hand.EnumerateObject()) for (int m = 1; m <= 12; m++) { bool gut = z.Value.EnumerateArray().Any(x => x.GetInt32() == m); Ist.Gleich(gut, r.Saison(z.Name, m, true), z.Name + " im Monat " + m); if (r.Saison(z.Name, m) != gut) anders++; }
        Console.WriteLine($"       in {anders} Monaten der heißen Gebiete gilt in der Karriere jetzt etwas anderes als vorher"); Ist.Wahr(anders > 0 && !r.Saison("WADI_RUM", 7, true), "im Juli ist in Wadi Rum niemand"); Ist.Gleich(r.Saison("OBERLAND", 7), r.Saison("OBERLAND", 7, true), "in den Alpen bleibt es");
        var regal = Kern.Karriere.Fern.Blattregal.Von(k.Kern); var gelaende = regal.Hole(Probe9.Karte).Gelaende; Ist.Wahr(!new WeltAmBerg(k.Kern.Daten!, gelaende, 1970, 1).InDerKarriere, "eine einzelne Tour rechnet wie bisher"); Ist.Wahr(new WeltAmBerg(k.Kern.Daten!, gelaende.Mit(new Weltgeschichte()), 1970, 1).InDerKarriere, "auf der Karte der Karriere gelten sie");
    }

    [Pruefung]
    public static void Wer_ausser_Form_ist_ist_auch_am_Berg_schwaecher()
    {
        if (Ort.Karte(Ort.Eiger) is null) throw new PruefungFaelltAus("die Karte vom Eiger ist hier nicht da"); var (k, _) = Probe9.Neu(240, 2, true, "leute"); k.Bestand[k.Spieler].Kletterer.Koennen[(int)Faehigkeit.Kraft] = 8; k.Verteiler.Schritt(() => k.Verteiler.Melde(new AmBergGelernt(k.Spieler, new[] { new Kern.Karriere.Fern.Lernstoff(Faehigkeit.Kraft, 5, 6), new Kern.Karriere.Fern.Lernstoff(Faehigkeit.Fels, 5, 6) }))); foreach (var t in Enum.GetValues<DayOfWeek>()) k.Kalender.SetzeWochentag(t, new Tagesplan(new Tat("erholung"))); Weltprobe.Laufe(k, new DateOnly(1963, 9, 1)); double fehlt = k.Leute.FehltForm(k.Spieler, Faehigkeit.Kraft), welt = k.Leute.Koennen(k.Spieler, Faehigkeit.Kraft);
        Ist.Wahr(fehlt > 0, "er hat acht Monate nichts getan"); foreach (var m in k.Bestand.Lebende) foreach (var f in new[] { Faehigkeit.Fels, Faehigkeit.Kraft }) { var frisch = k.Leute.KoerperFuerTour(m.Nummer); frisch.GetType().GetProperty("FormFehlt")!.SetValue(frisch, null); Ist.Wahr(Math.Abs(Math.Max(0, frisch.Koennen(f) - k.Leute.FehltForm(m.Nummer, f)) - k.Leute.Koennen(m.Nummer, f)) < 1e-9 || frisch.Koennen(f) == 0, "in der Welt gilt dasselbe wie vorher"); }
        for (int f = 0; f < 10; f++) k.Bestand[k.Spieler].Kletterer.Koennen[f] = 8; var mit = Probe9.Freie(k, 1)[0]; k.Geld.Bekomme(k.Spieler, 50000, Einnahme.Sonstiges); k.Bestand[k.Spieler].Kletterer.Heimat = "München"; Probe9.Schicke(k, Probe9.Eiger, "", new[] { k.Spieler, mit }, 3, 14); while (k.SpielerAmBerg is null) k.Weiter(); Ist.Wahr(k.Kern.KarriereBetrittBerg(), "er steht auf der Karte");
        var ich = k.Kern.Koerper(k.Spieler); fehlt = k.Leute.FehltForm(k.Spieler, Faehigkeit.Kraft); Ist.Wahr(Math.Abs(ich.Koennen(Faehigkeit.Kraft) - (8 - fehlt)) < 1e-9, "am Berg fehlen dieselben Punkte"); var geladen = Koerper.Laden(ich.Speichern(), ich.Wer, k.Kern.Koerperregeln); Ist.Wahr(Math.Abs(geladen.Koennen(Faehigkeit.Kraft) - ich.Koennen(Faehigkeit.Kraft)) < 1e-3, "auch nach dem Laden");
        Console.WriteLine($"       Kraft 8 gelernt, {ich.Koennen(Faehigkeit.Kraft):0.0} am Berg nach {(k.Heute.DayNumber - new DateOnly(1963, 1, 1).DayNumber) / 30} Monaten ohne Tour");
    }

    [Pruefung]
    public static void Ferne_Touren_beginnen_mit_dem_Koerper_aus_der_Welt()
    {
        var oben = new Dictionary<string, int>();
        foreach (string wie in new[] { "gesund", "erschoepft" })
        {
            var (k, o) = Probe9.Neu(400, 14, false, "leute"); k.BisZu(new DateOnly(1963, 6, 25)); var l = Probe9.Freie(k, 120); foreach (int w in l) for (int f = 0; f < 10; f++) k.Bestand[w].Kletterer.Koennen[f] = 8;
            if (wie == "erschoepft") k.Verteiler.Schritt(() => { foreach (int w in l) { var x = k.Leute.KoerperFuerTour(w); typeof(Koerper).GetProperty("Obergrenze")!.SetValue(x, 45.0); x.Verfassung = 25; k.Leute.VomBerg(w, x); } });
            for (int i = 0; i + 1 < l.Length; i += 2) k.Fahrten.Plane(new Fahrtplan("probe", Fahrtart.Tour, Probe9.Eiger, Heckmair, l[i], new[] { l[i], l[i + 1] }, k.Heute.AddDays(1), 8)); for (int t = 0; t < 12 && Fahrten(k).Count() < 40; t++) k.Weiter(); int mit = Fahrten(k).Count(f => f!["koerper"] is not null);
            var h = Geladen(k); k.Weiter(60); h.Weiter(60); Ist.Gleich(Weltprobe.Stand(k), Weltprobe.Stand(h), "nach dem Laden gleich"); oben[wie] = o.Von<Gipfel>().Count(); Console.WriteLine($"       {wie}: {mit} Fahrten bringen etwas mit, {oben[wie]} von {l.Length / 2} oben, {o.Von<Gestorben>().Count(g => l.Contains(g.Wer))} Tote"); if (wie == "erschoepft") Ist.Wahr(mit > 0, "ihr Körper steht bei der Fahrt");
        }
        Ist.Wahr(oben["erschoepft"] < oben["gesund"], "wer erschöpft losgeht, kommt seltener hinauf");
    }
    private static IEnumerable<System.Text.Json.Nodes.JsonNode?> Fahrten(Karrierewelt k) => k.Speichern()["themen"]!["fern"]!["fahrten"]!.AsArray();
    private static Karrierewelt Geladen(Karrierewelt k)
    {
        var s = k.Kern.Speicherstand(); var kern = KletterHilfe.Neu(99); string pfad = Path.GetTempFileName(); try { SpielstandDatei.Speichern(pfad, s); kern.Uebernehme(SpielstandDatei.Laden(pfad).Spielstand); } finally { File.Delete(pfad); }
        return Karrierewelt.Laden(kern, System.Text.Json.Nodes.JsonNode.Parse(s.Stand["karriere"]!.ToJsonString())!.AsObject(), Probe9.Themen("leute").Und(() => new Probe9.Ohr()));
    }

    private const string Heckmair = "ROUTE_EIGER_NORTH_FACE_HECKMAIR_ROUTE_1938_ROUTE";
    private sealed class Vorsaetze : Kern.Karriere.Platzhalter.PlanungPlatzhalter
    {
        public readonly Dictionary<int, Vorsatz> Ziel = new(), Traum = new(); protected override void Verbinde() { } protected override void Kommt(Mensch p) { } protected override void NeueWelt() { }
        public override Vorsatz? Lebenstraum(int wer) => Traum.GetValueOrDefault(wer); public override IReadOnlyList<Vorsatz> Ziele(int wer) => Ziel.TryGetValue(wer, out var v) ? new[] { v } : Array.Empty<Vorsatz>();
    }

    [Pruefung]
    public static void Was_man_sich_vorgenommen_hat_ist_am_Berg_ein_grosses_Projekt()
    {
        var los = new Dictionary<string, (int Oben, int Hoch)>();
        foreach (string wie in new[] { "normal", "ziel", "andere Route", "traum" })
        {
            Vorsaetze? v = null; Probe9.Ohr? o = null; var k = Weltprobe.Neu(1500, 15, Themenwahl.Nur("zeit", "fern", "leute").Statt("planung", () => v = new Vorsaetze()).Und(() => o = new Probe9.Ohr()), false); k.BisZu(new DateOnly(1966, 6, 28)); var l = Probe9.Freie(k, 640); foreach (int w in l) for (int f = 0; f < 10; f++) k.Bestand[w].Kletterer.Koennen[f] = 7;
            for (int i = 0; i + 1 < l.Length; i += 2) { if (wie == "ziel") v!.Ziel[l[i + 1]] = new Vorsatz(14, Probe9.Eiger, Heckmair); if (wie == "andere Route") v!.Ziel[l[i]] = new Vorsatz(14, Probe9.Eiger, "MM_NEU_EIGER_ABSTIEG"); if (wie == "traum") v!.Traum[l[i]] = new Vorsatz(14, Probe9.Eiger, Heckmair); }
            for (int i = 0; i + 1 < l.Length; i += 2) k.Fahrten.Plane(new Fahrtplan("probe", Fahrtart.Tour, Probe9.Eiger, Heckmair, l[i], new[] { l[i], l[i + 1] }, k.Heute.AddDays(1), 21)); k.Weiter(60); los[wie] = (o!.Von<Gipfel>().Count(), o.Von<FerneTourVorbei>().Count(x => x.Hoechster > 3000)); Console.WriteLine($"       {wie}: {los[wie].Hoch} von {l.Length / 2} Teams kommen über 3.000 m, {los[wie].Oben} hinauf");
        }
        // Mit 80 Teams war es Zufall, deshalb 320 (STABIL). Die zwei Prüfungen dahinter standen bisher hinter einem Kommentar und liefen nie
        Ist.Wahr(los["ziel"].Oben > los["normal"].Oben * 1.2 && los["ziel"].Hoch > los["normal"].Hoch, "als Ziel kommen sie weiter"); Ist.Gleich(los["normal"], los["andere Route"], "ein Ziel an einer anderen Route zählt nicht"); Ist.Wahr(los["traum"].Hoch >= los["normal"].Hoch, "als Traum erst recht");
        Vorsaetze? p = null; var n = Weltprobe.Neu(20, 1, Themenwahl.Nur("zeit", "fern").Statt("planung", () => p = new Vorsaetze()), false); var zwei = n.Bestand.Lebende.Take(2).Select(m => m.Nummer).ToArray(); p!.Traum[zwei[0]] = new Vorsatz(1, Probe9.Eiger); Ist.Folge(new[] { Zielgewicht.Traum, Zielgewicht.Gross }, Zielwert.Fuer(n, zwei, Probe9.Eiger, Heckmair), "ohne Route zählt jede am Berg, und der andere geht mit auf ein großes Projekt");
    }

    [Pruefung]
    public static void Ab_1998_ruft_man_selbst_an_vorher_von_der_Huette()
    {
        using (var l = NotfalltourTests.Eiger(1990, 2, 2005)) { NotfalltourTests.Bricht(l, 1, Stufe.SehrSchwer); NotfalltourTests.Laufe(l); Ist.Wahr(l.Hat("berg.ruft_an") == 1 && l.Hat("notfall.holt_hilfe") == 0 && l.Tour.Gruppen.Any(g => g.Stand == Gruppenstand.Gerettet), "2005 rufen sie an: " + NotfalltourTests.Kurz(l)); Console.WriteLine("       2005: " + NotfalltourTests.Kurz(l)); }
        // Der Bote rief an, danach ist auch ihm etwas passiert. Der Anruf gilt trotzdem
        using (var l = NotfalltourTests.Eiger(1990, 2, 2005)) { var g = l.Tour.Gruppen[0]; foreach (var m in g.Leute) typeof(Koerper).GetProperty("Energie")!.SetValue(m.Koerper, 0.0); foreach (var m in g.Leute) l.Kern.Koerperregeln.Verletze(m.Koerper, Zustandsart.Hirnoedem, Stufe.SehrSchwer); Ist.Wahr(g.Lebende.All(m => !m.Koerper.EntscheidetMit), "keiner ist mehr ansprechbar"); typeof(Bergtour).GetMethod("Angerufen", (System.Reflection.BindingFlags)(-1))!.Invoke(l.Tour, new object[] { g, g, new Notlage { Wer = g.Leute[0].Nummer, Seit = g.Jetzt } }); Ist.Gleich(1, l.Hat("berg.ruft_an"), "der Anruf gilt"); }
        using (var l = NotfalltourTests.Eiger(1990, 2, 1997)) { NotfalltourTests.Bricht(l, 1, Stufe.SehrSchwer); NotfalltourTests.Laufe(l); Ist.Gleich(0, l.Hat("berg.ruft_an"), "1997 noch nicht: " + NotfalltourTests.Kurz(l)); }
        using (var l = NotfalltourTests.Eiger(1990, 2, 2005)) { l.Tour.Rettung = new Notfalldienst(l.Kern.Notfallregeln, l.Kern.Notfallregeln.Dienst("Pakistan", 2005)) { Bezahlt = l.Kern.Einsaetze.Add, Bleibt = l.Kern.Verschollene.Dazu }; NotfalltourTests.Bricht(l, 1, Stufe.SehrSchwer); NotfalltourTests.Laufe(l); Ist.Gleich(0, l.Hat("berg.ruft_an"), "ohne Bergrettung gibt es niemanden zum Anrufen"); }
        int huette = 0;
        for (int s = 1; s < 12 && huette == 0; s++)
        {
            using var l = NotfalltourTests.Eiger(s, 3, 1985, "ROUTE_EIGER_MITTELLEGI_RIDGE_EIGER_TRAVERSE", .6, 8); var dort = l.G.Orte.First(o => o.Name == "Mittellegihütte"); if (l.Gruppe.Abwaerts || l.Tour.Fertig || l.G.Z[l.Gruppe.Feld] < dort.Z + 100) continue;
            NotfalltourTests.Bricht(l, 1, Stufe.SehrSchwer); NotfalltourTests.Laufe(l); if (l.Hat("berg.ruft_an") == 0) { Console.WriteLine("       " + NotfalltourTests.Kurz(l)); continue; } huette++; int feld = l.Tour.Ereignisse.First(e => e.Kennung == "berg.ruft_an").Feld; Ist.Wahr(Math.Sqrt(Math.Pow(l.G.X[feld] - dort.X, 2) + Math.Pow(l.G.Y[feld] - dort.Y, 2)) <= 300, "der Anruf kommt aus der Hütte"); Console.WriteLine("       1985 am Grat: " + NotfalltourTests.Kurz(l));
        }
        // Was auf der Karte bis 300 m neben einer Route steht, muss auch das Etappenblatt kennen, sonst ginge es fern anders aus als nah
        using (var k = KletterHilfe.Neu(1)) { k.Betrete(Ort.Eiger); var g = k.Gelaende!; var b = Kern.Karriere.Fern.Blattregal.Von(k).Hole(Ort.Eiger).Gelaende; HashSet<string> Nah(Gelaende x) => x.Routen.Where(r => r.Felder.Length > 1 && g.Route(r.Id) is not null).SelectMany(r => r.Felder.SelectMany(f => x.OrteInDerNaehe(x.X[f], x.Y[f], 300)).Where(o => x.Orte[o].Art == "huette").Select(o => r.Id + " " + x.Orte[o].Name)).ToHashSet(); var karte = Nah(g); var blatt = Nah(b); Console.WriteLine($"       Hütten an Routen: {karte.Count} auf der Karte, {blatt.Count} auf dem Blatt, es fehlen {string.Join(", ", karte.Except(blatt).Take(3))}"); }
        Ist.Wahr(huette > 0, "einmal ruft einer von der Mittellegihütte");
    }

    [Pruefung]
    public static void Bergseite_und_Ausruestung_kommen_aus_der_Karte()
    {
        var (k, _) = Probe9.Neu(120, 7, false, "geld", "leute"); string nose = k.Regeln.Berge.Alle.First(b => b.Id.EndsWith("EL_CAPITAN", StringComparison.Ordinal)).Id; int w = Probe9.Freie(k, 1)[0]; for (int f = 0; f < 10; f++) k.Bestand[w].Kletterer.Koennen[f] = 6;
        Ist.Gleich("nord", k.Fern.SeiteVon(Probe9.Eiger, Heckmair), "die Heckmair-Route liegt in der Nordwand"); Ist.Gleich("west", k.Fern.SeiteVon(Probe9.Eiger, "MM_NEU_EIGER_ABSTIEG"), "die Westflanke im Westen"); Ist.Gleich(true, k.Fern.SiehtSeite(Probe9.Eiger, Heckmair, "nord"), "von dort sieht man die Nordseite"); Ist.Wahr(k.Fern.SiehtSeite(Probe9.Eiger, Heckmair, "sued") == false, "aber nicht die Südseite");
        var sicht = k.Fern.SeitenNachSicht(Probe9.Eiger); var gibt = Bergseiten().Where(s => k.Geld.GibtBild(Probe9.Eiger, s)).ToArray(); int falsch = 0, berge = 0; foreach (var b in k.Regeln.Berge.Alle.Where(b => k.Fern.HatBlatt(b.Id)).Take(150)) { berge++; var l = k.Fern.SeitenNachSicht(b.Id); var ja = l.Select(s => k.Geld.GibtBild(b.Id, s)).ToArray(); for (int i = 1; i < 4; i++) if (ja[i] && !ja[i - 1]) falsch++; }
        var wand = k.Geld.Braucht(w, Probe9.Eiger, Heckmair, Fahrtart.Tour); var flanke = k.Geld.Braucht(w, Probe9.Eiger, "MM_NEU_EIGER_ABSTIEG", Fahrtart.Tour); string big = k.Fern.Routen(nose).First(r => r.Bekannt && r.Name.Contains("Nose")).Id; k.BisZu(new DateOnly(k.Heute.Year, 7, 1)); var yos = k.Geld.Braucht(w, nose, big, Fahrtart.Tour);          // im Winter liegt auf dem Weg hinunter Schnee, seit FIX-13 geht man oben zu Fuß weg, statt die Wand abzuseilen
        Console.WriteLine($"       Eiger, am besten sieht man: {string.Join(", ", sicht)}, Bilder gibt es von: {string.Join(", ", gibt)}\n       Nordwand: {string.Join(", ", wand)}\n       Westflanke: {string.Join(", ", flanke)}\n       The Nose: {string.Join(", ", yos)}");
        Ist.Gleich(0, falsch, $"an {berge} Bergen gibt es zuerst Bilder von der Seite, die man am besten sieht"); Ist.Wahr(wand.Contains("biwaksack") && wand.Contains(Kern.Bewegung.Teil.Steigeisen), "in der Nordwand übernachtet man"); Ist.Wahr(flanke.Count < wand.Count, "die Westflanke braucht weniger"); Ist.Wahr(yos.Contains(Kern.Bewegung.Teil.Nachzug) && !yos.Contains(Kern.Bewegung.Teil.Steigeisen), "an der Nose zieht man nach und braucht keine Steigeisen");
    }
    private static string[] Bergseiten() => new[] { "nord", "ost", "sued", "west" };
}
