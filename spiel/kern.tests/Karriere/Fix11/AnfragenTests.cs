using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Notfall;
using MountainMaster.Tests.Karriere.Beziehungen;

namespace MountainMaster.Tests.Karriere.Fix11;

/// <summary>Die Punkte 1 bis 5 und die Anfragen 51, 54, 57 und 67 (FIX-11), dazu RED4-K F13.</summary>
public static class AnfragenTests
{
    [Pruefung]
    public static void Ab_Ruhm_300_weiss_der_Partner_was_man_macht() => Ist.Gleich(300.0, Convert.ToDouble(((System.Runtime.CompilerServices.ITuple)Innen.Feld<object>(Innen.Feld<object>(Beziehungsprobe.Welt().K.Beziehungen, "D"), "Gefahr"))[8]!), "P307");       // Punkt 2

    [Pruefung]
    public static void Urlaub_zu_zweit_hilft_Geselligen_gegen_Trauer()       // Punkt 3, P54, P265
    {
        var (k, _) = Beziehungsprobe.Welt(); var l = k.Fremde(2); k.Mit(l[0], "SOCIABLE"); k.Mit(l[1]); foreach (int w in l) { var a = Innen.Feld<object>(k.Leute, "_krank"); var g = Activator.CreateInstance(a.GetType().GetGenericArguments()[0], true)!; a.GetType().GetProperty("Item")!.SetValue(a, g, new object[] { w }); Innen.Setze(g, "Trauer", 20.0); Innen.Setze(g, "TrauerAm", k.Heute.DayNumber); }
        double vor = 100 - k.Leute.Verfassung(l[0]); foreach (int w in l) k.Leute.UrlaubZuZweit(w); Console.WriteLine($"  Trauer {vor:0.#}, danach gesellig {Trauer(k, l[0]):0.#}, sonst {Trauer(k, l[1]):0.#}"); Ist.Wahr(Trauer(k, l[0]) < 20 && Trauer(k, l[1]) == 20, "nur Geselligen hilft es");
    }
    private static double Trauer(Karrierewelt k, int w) => (double)Innen.Rufe(k.Leute, "Trauer", w)!;

    [Pruefung]
    public static void Wer_schreibt_trainiert_nicht()       // Punkt 5, Anfrage 51, P254
    {
        double Dazu(double tage) { var (k, _) = Beziehungsprobe.Welt(); var l = k.Fremde(6); double vor = l.Sum(w => Stand(k, w)); if (tage > 0) foreach (int w in l) k.Verteiler.Melde(new VermarktungFertig(w, Vermarktung.Buch, tage)); Weltprobe.Laufe(k, k.Heute.AddYears(1).AddDays(5)); return l.Sum(w => Stand(k, w)) - vor; }
        double ohne = Dazu(0), mit = Dazu(5), nur = Dazu(400); Console.WriteLine($"  dazugelernt in einem Jahr ohne Buch {ohne:0.000}, mit 5 Schreibtagen {mit:0.000}, mit 400 {nur:0.000}"); Ist.Wahr(ohne > mit && mit >= nur, "wer schreibt, lernt weniger dazu");
    }
    private static double Genau(Karrierewelt k, int w, Faehigkeit f) { var a = Innen.Feld<object>(k.Leute, "_lern"); return k.Bestand[w].Kletterer[f] + Convert.ToDouble(Innen.Feld<Array>(a.GetType().GetProperty("Item")!.GetValue(a, new object[] { w })!, "Rest").GetValue((int)f)); }
    private static double Stand(Karrierewelt k, int w) => Genau(k, w, Faehigkeit.Kraft) + Genau(k, w, Faehigkeit.Fels);

    [Pruefung]
    public static void Freie_Tage_im_Basislager_zaehlen_als_Training()       // Anfrage 54, P119
    {
        var k = Weltprobe.Neu(80, 3, null, true); int ich = k.Spieler; k.Bestand[ich].Kletterer.Koennen[(int)Faehigkeit.Ausdauer] = 3; double vor = Genau(k, ich, Faehigkeit.Ausdauer); var f = k.Fahrten.Plane(new Fahrtplan("planung", Fahrtart.Tour, Beziehungsprobe.Eiger, "", ich, new[] { ich }, k.Heute.AddDays(20), 3)).Fahrt!; k.Verteiler.Melde(new ImBasislager(f, ich, 0, 20)); double nach = Genau(k, ich, Faehigkeit.Ausdauer); Console.WriteLine($"  Ausdauer {vor:0.000} auf {nach:0.000}"); Ist.Wahr(nach > vor, "zwanzig Tage Training wirken");
    }

    [Pruefung]
    public static void Was_am_Berg_geschah_bleibt_zuhause_nicht_ohne_Folgen()       // Anfrage 57, P130
    {
        var (k, plan) = Beziehungsprobe.Welt(); var l = k.Fremde(6); foreach (int w in l) { k.Mit(w); plan.Plan[w] = Beziehungsprobe.Eiger; } var b = k.Beziehungen; void Berg(int a, int c, Berganlassart art) => k.Tour(new[] { l[4], a, c }, f => k.Verteiler.Melde(new AnlaesseAmBerg(f, new[] { new Berganlass(a, c, art) })));
        for (int i = 0; i < 2; i++) { k.Setze(l[0], l[1], 50, 50); Berg(l[0], l[1], Berganlassart.PlatzUnfair); } Ist.Wahr(b.Rivalen(l[0]).Contains(l[1]), "zweimal um den Platz im Gipfelteam gebracht, das macht Rivalen");
        for (int i = 0; i < 4 && b.Ruf(l[3]) != Partnerruf.LaesstLeuteZurueck; i++) Berg(l[2], l[3], Berganlassart.Zurueckgelassen); Ist.Gleich(Partnerruf.LaesstLeuteZurueck, b.Ruf(l[3]), "wer andere zurücklässt, ist dafür bekannt");
    }

    [Pruefung]
    public static void Mit_Verschlossenen_dauert_es_doppelt_so_lange()       // K-F13, P297
    {
        double Nach(bool zu) { var (k, _) = Beziehungsprobe.Welt(); var l = k.Fremde(2); if (zu) k.Mit(l[0], "RESERVED"); else k.Mit(l[0]); k.Mit(l[1]); k.Setze(l[0], l[1], 50, 50); Innen.Tue(k, k.Beziehungen, "Abends", l[0], l[1], 12.0, Kennenlernort.Huette); return k.Beziehungen.Sympathie(l[0], l[1]); }
        double offen = Nach(false), zu = Nach(true); Console.WriteLine($"  nach zwölf Abenden {offen:0.0}, verschlossen {zu:0.0}"); Ist.Wahr(offen > zu && zu > 50, "langsamer, aber auch");
    }

    // Feste Route, an der Haken wirklich helfen. "Die erste Route mit Fels 6" ist seit den neuen Routen eine, die man ohnehin frei klettert
    [Pruefung]
    public static void Ohne_Seil_wird_auch_fern_ohne_Seil_geklettert()       // Anfrage 67 Punkt 1
    {
        var erwartet = new Dictionary<Kletterstil, Tourstil>(); foreach (var stil in Enum.GetValues<Kletterstil>())
        {
            var t = Themenwahl.Nur("fern", "zeit", "leute"); var k = Weltprobe.Neu(60, 2, t); var wer = k.Bestand.Lebende.First(m => k.Leute.KannKlettern(m.Nummer) && k.Fahrten.Von(m.Nummer).Count == 0).Nummer; for (int i = 0; i < 10; i++) k.Bestand[wer].Kletterer.Koennen[i] = 8; Tourstil? wie = null; k.Verteiler.Hoere<FerneTourVorbei>("pruefung", m => { if (m.Fahrt.Leiter == wer) wie = m.Stil; });
            var (berg, route) = MountainMaster.Tests.Karriere.Fern.Fernwelt.Ziele(k).Where(z => z.StartsWith("OBJ_ALPS", StringComparison.Ordinal)).SelectMany(z => k.Fern.Routen(z).Where(r => r.Id == "ROUTE_CAMPANILE_BASSO_VIA_GRAFFER_MIOTTO").Select(r => (z, r.Id))).First(); for (int mal = 0; mal < 6 && wie is null && k.Bestand.Lebt(wer); mal++) { var f = k.Fahrten.Plane(new Fahrtplan("planung", Fahrtart.Tour, berg, route, wer, new[] { wer }, new DateOnly(1963 + mal, 7, 20), 8) { Stil = stil }).Fahrt!; for (int i = 0; i < 400 && k.Fahrten.Finde(f.Nr) is not null; i++) k.Weiter(1); }
            Ist.Wahr(wie is not null, stil + ": die Tour ging zu Ende"); erwartet[stil] = wie!; Console.WriteLine($"  {stil}: ohne Seil {wie!.OhneSeil}, frei {wie.Frei}, {route}");
        }
        Ist.Wahr(erwartet[Kletterstil.OhneSeil].OhneSeil && erwartet[Kletterstil.Frei].Frei && !erwartet[Kletterstil.Ueblich].OhneSeil && !erwartet[Kletterstil.Ueblich].Frei, "wer es will, geht ohne Seil oder ohne Haken, sonst nimmt man, was hilft");
    }

    [Pruefung]
    public static void Fern_ueber_zwei_Gipfel_ist_eine_Ueberschreitung()       // K-F9
    {
        var k = Weltprobe.Neu(60, 2, Themenwahl.Nur("fern", "zeit", "leute")); var regal = Innen.Feld<object>(k.Fern, "_regal"); var l = new List<(string Berg, string Route, string Anderer)>();
        foreach (string z in MountainMaster.Tests.Karriere.Fern.Fernwelt.Ziele(k).Where(z => z.StartsWith("OBJ_ALPS", StringComparison.Ordinal))) foreach (var r in k.Fern.Routen(z).Where(r => r.Id.StartsWith("VERBINDUNG", StringComparison.Ordinal) && Math.Max(r.Fels, r.Eis) <= 5)) { var blatt = Innen.Rufe(k.Fern, "Blatt", Innen.Rufe(regal, "KarteVon", z))!; var felder = Innen.Feld<int[]>(Innen.Rufe(blatt, "Route", r.Id)!, "Felder"); foreach (var o in Innen.Feld<Array>(blatt, "Orte").Cast<MountainMaster.Kern.Bergort>()) if (o.Art == "gipfel" && felder.Contains(o.Feld) && k.Kern.Wertregeln.Angabe(o.Name, o.Z, o.NebengipfelVon).Id is { Length: > 0 } id && id != z) l.Add((z, r.Id, id)); }
        Console.WriteLine($"  {l.Count} Verbindungen in den Alpen"); Ist.Wahr(l.Count > 0, "es gibt solche Wege"); Tourstil? wie = null; int los = 0, nr = 0; k.Verteiler.Hoere<FerneTourVorbei>("pruefung", m => { if (m.Fahrt.Nr == nr) wie = m.Stil; });
        for (int i = 0; i < 24 && wie is not { Weitere.Count: > 0 }; i++) { var (berg, route, _) = l[i * l.Count / 24]; var team = k.Bestand.Lebende.Where(m => k.Leute.KannKlettern(m.Nummer) && k.Fahrten.Von(m.Nummer).Count == 0).Take(2).Select(m => m.Nummer).ToArray(); foreach (int w in team) for (int j = 0; j < 10; j++) k.Bestand[w].Kletterer.Koennen[j] = 9; var ab = k.Heute.AddDays(3); if (ab.Month is < 6 or > 8) ab = new DateOnly(ab.Month > 8 ? ab.Year + 1 : ab.Year, 7, 5); if (k.Fahrten.Plane(new Fahrtplan("planung", Fahrtart.Tour, berg, route, team[0], team, ab, 12)).Fahrt is not { } f) continue; los++; nr = f.Nr; for (int t = 0; t < 420 && k.Fahrten.Finde(f.Nr) is not null; t++) k.Weiter(1); if (wie is not null) Console.WriteLine($"  {route}: {string.Join(", ", wie.Weitere)}"); }
        Ist.Wahr(wie is { Weitere.Count: > 0 }, $"{los} Touren, bei keiner zählte der zweite Gipfel");
    }

    [Pruefung]
    public static void Ein_Anruf_ohne_Boten_stuerzt_nicht_ab()       // Anfrage 72 noch einmal
    {
        var (t, g) = Tour(); var leer = (Kern.Entscheiden.Berggruppe)System.Runtime.CompilerServices.RuntimeHelpers.GetUninitializedObject(g.GetType()); foreach (var x in g.GetType().GetFields(System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public)) x.SetValue(leer, x.GetValue(g));
        foreach (var x in g.GetType().GetFields(System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic).Where(x => x.Name.Contains("<Leute>") || x.Name == "_leute")) x.SetValue(leer, new List<Kern.Entscheiden.Mitglied>()); Ist.Gleich(0, leer.Leute.Count, "der Bote ist inzwischen bei einer anderen Gruppe"); var n = new Notlage { Wer = g.Leute[0].Nummer, Seit = g.Jetzt }; Innen.Rufe(t, "Angerufen", leer, g, n); Ist.Wahr(n.Gemeldet == g.Jetzt, "die Nachricht ist trotzdem da");
    }

    [Pruefung]
    public static void Verschwunden_ist_nur_wen_niemand_sterben_sah()       // Vermutung aus RED4-K, P308
    {
        var (t, g) = Tour(); var art = typeof(Karrierewelt).Assembly.GetTypes().First(x => x.Name == "Fernlauf"); bool Weg(int wer) => (bool)art.GetMethod("NiemandWeiss", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic)!.Invoke(null, new object[] { t, wer })!; int a = g.Leute[0].Nummer, b = g.Leute[1].Nummer; var tag = DateOnly.FromDateTime(g.Jetzt); void Tot(int i, DateOnly wann, int feld) { Innen.Feld<object>(g.Leute[i].Koerper, "Ursache"); g.Leute[i].Koerper.GetType().GetProperty("Ursache")!.SetValue(g.Leute[i].Koerper, Todesursache.Sturz); t.Verlauf.Vorfaelle.Add(new(g.Leute[i].Nummer, Kern.Leiten.Vorfallart.Tot, feld, wann, 12, Todesursache.Sturz)); }
        t.AndereJeTag = null; Tot(0, tag, 5); Ist.Wahr(!Weg(a), "der andere lebt und weiß es"); Tot(1, tag, 5); Ist.Wahr(Weg(a) && Weg(b), "alle am selben Tag, davon erfährt niemand"); t.AndereJeTag = _ => 2; Ist.Wahr(!Weg(a), "auf einem viel begangenen Weg sieht es jemand"); t.AndereJeTag = null;
        t.Verlauf.Vorfaelle.Clear(); t.Verlauf.Vorfaelle.Add(new(a, Kern.Leiten.Vorfallart.Tot, 5, tag, 12, Todesursache.Sturz)); t.Verlauf.Vorfaelle.Add(new(b, Kern.Leiten.Vorfallart.Tot, 90, tag.AddDays(2), 12, Todesursache.Sturz)); Ist.Wahr(!Weg(a), "der zweite lebte noch zwei Tage und ging weiter");
    }
    /// <summary>Zwei Leute auf einem Weg weit weg vom Spieler, noch nicht losgegangen.</summary>
    private static (Kern.Entscheiden.Bergtour T, Kern.Entscheiden.Berggruppe G) Tour()
    {
        var k = Weltprobe.Neu(20, 1, Themenwahl.Nur("fern")); var regal = Innen.Feld<object>(k.Fern, "_regal"); var gegend = Innen.Rufe(k.Fern, "Gegend", Innen.Rufe(regal, "KarteVon", Beziehungsprobe.Eiger))!; var kern = (Spielkern)Innen.Rufe(gegend, "Eigener", k, regal, null)!; var leute = k.Bestand.Lebende.Where(m => k.Leute.KannKlettern(m.Nummer)).Take(2).Select(m => m.Kletterer).ToArray(); var r = kern.Gelaende!.Routen.First(x => x.Ziel == Beziehungsprobe.Eiger && kern.Welt!.Jahr.Routen[x.Nr] == Kern.Welt.Routenstand.Bekannt && x.Felder.Length > 1);
        var t = (Kern.Entscheiden.Bergtour)Innen.Rufe(kern, "BeginneFern", leute, r, new DateOnly(1970, 7, 10), Kern.Entscheiden.Zielgewicht.Normal, new Zufall("probe"))!; return (t, t.Gruppen[0]);
    }
}
