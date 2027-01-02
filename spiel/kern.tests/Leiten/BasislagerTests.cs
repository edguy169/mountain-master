using System.Diagnostics;
using System.Text.Json;
using MountainMaster.Kern;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Welt;
using Linie = MountainMaster.Kern.Linien.Linie;

namespace MountainMaster.Tests.Leiten;

/// <summary>Das Leben im Basislager (P78, P119, P120), Beziehungen (P94, P130), Hochträger als Leute (P163 bis P165), Abnutzung (P139) und Speichern nach jedem Tag und jeder Entscheidung (P325).</summary>
public static class BasislagerTests
{
    private static Expeditionsteilnehmer Ich(Expedition e) => e.Leute.First(x => x.M.Spieler);
    /// <summary>Ein Tag, an dem einer etwas Bestimmtes tut und alle anderen, was vorgeschlagen ist.</summary>
    private static void Tut(Expedition e, int wer, Tagwerk was, int mit = 0) => e.Tag(e.Vorschlag().Select(a => a.Wer == wer ? new Tagesauftrag(wer, was, a.Von, a.Von, Mit: mit, Frei: true) : a.Von == a.Nach && a.Von == 0 && a.Was != Tagwerk.Erkunden ? a with { Was = Tagwerk.Ruhen } : a).ToArray());
    private static Expedition Tief(int nr) => ExpeditionTests.Neu(nr, 8, 0, spieler: 3, basis: 2400, gipfel: 4300, flasche: false);

    /// <summary>Alles aus der Liste geht oder sagt, warum nicht, und bewirkt, was es soll.</summary>
    [Pruefung]
    public static void Was_man_an_einem_Tag_tun_kann()
    {
        var e = ExpeditionTests.Neu(1, 10, 6, spieler: 3); var ich = Ich(e); var o = e.Da.First(x => x != ich && !x.Hochtraeger); Ist.Gleich(Lagergrund.ZuHoch, e.KannHeute(ich.Nummer, Tagwerk.Trainieren), "auf 5.300 m trainiert keiner"); Ist.Gleich(Lagergrund.NiemandKrank, e.KannHeute(ich.Nummer, Tagwerk.KrankeVersorgen), "alle gesund");
        double s = e.Beziehungen!.Sympathie(o.Nummer, ich.Nummer); Tut(e, ich.Nummer, Tagwerk.Reden, o.Nummer); Ist.Wahr(e.Beziehungen.Sympathie(o.Nummer, ich.Nummer) > s, "reden verbindet"); Ist.Gleich(Lagergrund.SchonGeredet, e.KannHeute(ich.Nummer, Tagwerk.Reden, o.Nummer), "mit demselben erst nächste Woche wieder");
        o.M.Koerper.Verfassung = 40; double v = o.M.Koerper.Verfassung; Tut(e, ich.Nummer, Tagwerk.MutMachen, o.Nummer); Ist.Wahr(o.M.Koerper.Verfassung > v, "Mut machen hilft"); double sch = ich.Schreibtage; Tut(e, ich.Nummer, Tagwerk.Schreiben); Ist.Gleich(sch + e.Basislager.SchreibtagAnteil, ich.Schreibtage, "am Buch geschrieben");
        foreach (var x in e.Da) foreach (var (_, g) in x.M.Geher.Ausstattung.Alle) g.Zustand = Geraetezustand.Gut; Ist.Gleich(Lagergrund.NichtsAngeschlagen, e.KannHeute(ich.Nummer, Tagwerk.Flicken), "alles heil"); var geraet = ich.M.Geher.Ausstattung.Alle.First(a => a.Teil == Teil.Steigeisen).Geraet; geraet.Zustand = Geraetezustand.Angeschlagen; Ist.Gleich(Lagergrund.Geht, e.KannHeute(ich.Nummer, Tagwerk.Flicken), "jetzt gibt es etwas zu tun"); Tut(e, ich.Nummer, Tagwerk.Flicken); Ist.Gleich(Geraetezustand.Gut, geraet.Zustand, "geflickt");
        var t = Tief(2); var du = Ich(t); while (t.KannHeute(du.Nummer, Tagwerk.Trainieren) != Lagergrund.Geht && t.TagNr < 5) t.Tag(); double tr = du.Trainingstage; Tut(t, du.Nummer, Tagwerk.Trainieren); Ist.Wahr(du.Trainingstage > tr, "tief unten kann man trainieren");
        while (t.KannHeute(du.Nummer, Tagwerk.KleineTour) != Lagergrund.Geht) t.Tag(); double an = du.M.Koerper.Anpassung; Tut(t, du.Nummer, Tagwerk.KleineTour); Ist.Wahr(du.M.Koerper.Anpassung >= an, "die kleine Tour schadet dem Anpassen nicht");
        Ist.Gleich(Lagergrund.NiemandDa, e.KannHeute(ich.Nummer, Tagwerk.Besuchen), "kein anderes Team da"); int besucht = 0; e.AndereDa = _ => true; e.BesucheAndere = (_, _) => { besucht++; return true; }; Tut(e, ich.Nummer, Tagwerk.Besuchen); Ist.Gleich(1, besucht, "besucht");
        Ist.Gleich(13, Expedition.Lagerliste.Count, "so viele Tätigkeiten stehen in der Liste");
    }

    /// <summary>„Weiter, bis etwas passiert“ überspringt nur ruhige Tage, tut dabei, was auf der Dauerliste steht, und sagt, warum es anhält.</summary>
    [Pruefung]
    public static void Weiter_bis_etwas_passiert()
    {
        var gruende = new Dictionary<Haltegrund, int>(); int tage = 0, halte = 0; double geschrieben = 0;
        for (int nr = 1; nr <= 12; nr++)
        {
            var e = ExpeditionTests.Neu(nr, 10, 10, spieler: 3, gefahr: 2); var ich = Ich(e); e.SchreibtAnBuch = _ => true; ich.Dauerliste.Add(Tagwerk.Schreiben); while (e.Stand == Expeditionsstand.Laeuft && ich.Da) { int vor = e.TagNr; var (g, t) = e.Weiter(true); Ist.Wahr(g.Count > 0, "es gibt einen Grund"); Ist.Gleich(vor + t, e.TagNr, "gezählte Tage"); tage += t; halte++; foreach (var x in g) gruende[x] = gruende.GetValueOrDefault(x) + 1; if (t == 0) break; }
            geschrieben += ich.Schreibtage;
        }
        Console.WriteLine($"       {tage} Tage in {halte} Sprüngen, {geschrieben:0} Tage geschrieben; " + string.Join(", ", gruende.OrderByDescending(x => x.Value).Select(x => $"{x.Key} {x.Value}"))); Ist.Wahr(tage > halte * 1.2, "es überspringt etwas"); Ist.Wahr(geschrieben > 10, "die Dauerliste gilt"); Ist.Wahr(gruende.Count >= 6, "viele verschiedene Gründe");
    }

    /// <summary>Ohne Funk weiß man unten nur, was jemand erzählt, der herunterkommt. Mit Funk ist die Lage frischer.</summary>
    [Pruefung]
    public static void Die_Lage_im_Basislager()
    {
        double Alter(bool funk) { double a = 0; int n = 0; for (int nr = 1; nr <= 4; nr++) { var e = ExpeditionTests.Neu(nr, 10, 10); e.Funk = funk; while (e.Stand == Expeditionsstand.Laeuft && e.TagNr < 45) { e.Tag(); var l = e.Lage(e.Leiter); foreach (var x in l.Lager.Where(x => x.Nr > 0 && x.Steht)) { a += l.Tag.DayNumber - x.Stand.DayNumber; n++; } } } return a / n; }
        double mit = Alter(true), ohne = Alter(false); Console.WriteLine($"       so alt ist der Stand der oberen Lager im Schnitt: mit Funk {mit:0.0} Tage, ohne {ohne:0.0}"); Ist.Wahr(mit < ohne, "Funk hilft");
    }

    /// <summary>Der Arzt versorgt Verletzte mit dem, was da ist, und wer übergeht, was er rät, hat danach weniger Vertrauen (P120).</summary>
    [Pruefung]
    public static void Der_Arzt()
    {
        int gerettet = 0, medizin = 0; for (int nr = 1; nr <= 6; nr++)
        {
            var e = ExpeditionTests.Neu(nr, 8, 0); var arzt = e.Da.Last(x => x.Nummer != e.Leiter); e.ArztNummer = arzt.Nummer; var x = e.Da.First(q => q != arzt && q.Nummer != e.Leiter); int vor = e.Lager[0].Medizin; double mag = e.Beziehungen!.Sympathie(x.Nummer, arzt.Nummer); KoerperHilfe.Regeln.Verletze(x.M.Koerper, Zustandsart.OffeneWunde, Stufe.Mittel); for (int i = 0; i < 3; i++) e.Tag();
            medizin += vor - e.Lager[0].Medizin; if (e.Beziehungen.Sympathie(x.Nummer, arzt.Nummer) > mag) gerettet++;
        }
        Console.WriteLine($"       {gerettet} von 6 danken es ihm, {medizin} Einheiten Medizin verbraucht"); Ist.Wahr(gerettet >= 4, "wer gepflegt wird, vergisst das nicht");
        // Der Spieler leitet und lässt einen Höhenkranken oben. Geht es schief, trägt man es ihm nach
        int uebergangen = 0, folgen = 0; for (int nr = 1; nr <= 12; nr++)
        {
            var e = ExpeditionTests.Neu(nr, 10, 0, spieler: 1); while (e.TagNr < 40 && !e.Da.Any(x => x.Wo >= 2 && x.Nummer != e.Leiter)) e.Tag(); if (e.Da.FirstOrDefault(x => x.Wo >= 2 && x.Nummer != e.Leiter) is not { } x) continue; typeof(Koerper).GetProperty(nameof(Koerper.Hoehenkrankheit))!.SetValue(x.M.Koerper, 76.0); typeof(Koerper).GetProperty(nameof(Koerper.Anpassung))!.SetValue(x.M.Koerper, 3000.0); typeof(Expeditionsteilnehmer).GetProperty(nameof(x.Bekannt))!.SetValue(x, true);
            Ist.Wahr(e.ArztRaetHinunter(x), "der Arzt rät hinunter"); uebergangen++; for (int i = 0; i < 6 && x.Da && e.Stand == Expeditionsstand.Laeuft; i++) { e.Tag(e.Vorschlag().Select(a => a.Wer == x.Nummer ? a with { Was = Tagwerk.Ruhen, Nach = a.Von } : a).ToArray()); if (e.Folgen.Any(q => q.Art is Folgeart.SchlechtGefuehrtFastTot or Folgeart.SchlechtGefuehrtTot && (q.Wer == e.Leiter || q.Zu == e.Leiter))) { folgen++; break; } }
        }
        Console.WriteLine($"       Rat übergangen {uebergangen} Mal, {folgen} Mal ging es schief und wird nachgetragen"); Ist.Wahr(uebergangen >= 6 && folgen > 0, "es bleibt nicht ohne Folgen");
    }

    /// <summary>Was sie zusammen erleben, steht danach in den Beziehungen. Wer zusammen oben war, vertraut sich mehr, und Ärger verblasst mit den Jahren (P130).</summary>
    [Pruefung]
    public static void Beziehungen_wachsen()
    {
        double oben = 0, sonst = 0; int no = 0, ns = 0, streit = 0; for (int nr = 1; nr <= 8; nr++)
        {
            var e = ExpeditionTests.Neu(nr, 12, 20, koennen: 8); while (e.Stand == Expeditionsstand.Laeuft) e.Tag(); streit += e.Ereignisse.Count(x => x.Kennung == "berg.streit"); var paare = e.Gipfel.SelectMany(g => g.Leute.SelectMany(a => g.Leute.Where(b => a != b).Select(b => (a, b)))).ToHashSet(); var da = e.Leute.Where(x => x.M.Lebt && !x.Hochtraeger).Select(x => x.Nummer).ToArray();
            foreach (int a in da) foreach (int b in da) if (a != b) { double v = e.Beziehungen!.Vertrauen(a, b); if (paare.Contains((a, b))) { oben += v; no++; } else { sonst += v; ns++; } }
        }
        Console.WriteLine($"       Vertrauen nach der Expedition: zusammen oben {oben / no:0}, alle anderen {sonst / ns:0}, Streit je Expedition {streit / 8.0:0.0}"); Ist.Wahr(oben / no > sonst / ns + 3, "der Gipfel verbindet"); Ist.Wahr(sonst / ns is > 45 and < 75, "sonst nur wenig");
        var bz = new Beziehungen(ExpeditionTests.Bezregeln.Value); bz.Setze(1, 2, 20, 20); bz.Setze(3, 4, 80, 80); bz.Vergeht(365 * 3, _ => Wesen.Keines); Ist.Wahr(bz.Sympathie(1, 2) > 30, $"Ärger vergeht, nach drei Jahren {bz.Sympathie(1, 2):0}"); Ist.Gleich(20.0, bz.Vertrauen(1, 2), "Vertrauen muss man sich verdienen"); Ist.Gleich(80.0, bz.Vertrauen(3, 4), "Freundschaft bleibt");
    }

    // ---- Mit dem ganzen Kern ----------------------------------------------------------------------------------------------------------------------------

    private const string Guggi = "ROUTE_JUNGFRAU_GUGGI_ROUTE"; private static readonly DateOnly Tag = new(1966, 7, 10);
    private static Expedition Beginne(Spielkern k, int zahl, int spieler, int tage = 25)
    {
        var l = MarschTests.Leute(k, zahl, spieler); foreach (var m in l) { k.Koerperregeln.BeginneTour(m.Koerper, k.Wuerfel, Tag, 2300); m.Karte!.Lerne(Enumerable.Range(0, k.Gelaende!.N), 3); } var linie = Linie.Aus(k.Gelaende!.Route(Guggi)!); var v = k.PlaneExpedition(l[0].Nummer, l, new HashSet<int>(), linie, Tag)!; return k.BeginneExpedition(v, l, new HashSet<int>(), l[0].Nummer, Tag, tage);
    }

    /// <summary>Hochträger haben Namen, Stufe, Können und eigene Ausrüstung, und nach der Expedition gibt es sie nicht mehr (P163, P164). Stirbt einer, bekommt die Familie ihr Geld.</summary>
    [Pruefung("test")]
    public static void Hochtraeger_sind_Leute()
    {
        using var k = EverestKarte.Kern() ?? throw new PruefungFaelltAus($"die Karte {Ort.Everest} liegt nur in mountain-master-maps und ist hier nicht da"); var (e, _, _) = EverestKarte.Beginne(k, 0, 12, 20, 8); var ht = e.Leute.Where(x => x.Hochtraeger).ToArray(); Ist.Gleich(20, ht.Length, "zwanzig"); Ist.Gleich(4, ht.Select(x => x.M.Wer.Hochtraeger).Distinct().Count(), "alle vier Stufen");
        Ist.Wahr(ht.All(x => k.Kartei.Finde(x.Nummer) is { } y && y.Name.Length > 0), "jeder hat einen Namen"); foreach (string t in Hochtraegerregeln.Ausruestung) Ist.Wahr(ht.All(x => x.M.Geher.Ausstattung.Hat(t)), "jeder hat " + t); double Kann(Hochtraegerstufe s) => ht.Where(x => x.M.Wer.Hochtraeger == s).Average(x => (double)x.M.Wer[Faehigkeit.Hoehe]); Ist.Wahr(Kann(Hochtraegerstufe.Einfach) < Kann(Hochtraegerstufe.Spitze), "Spitzenleute können mehr");
        typeof(Koerper).GetProperty(nameof(Koerper.Ursache))!.SetValue(ht[0].M.Koerper, Todesursache.Sturz); double geld = k.FuerDieFamilien(e); Console.WriteLine($"       {string.Join(", ", ht.GroupBy(x => x.M.Wer.Hochtraeger).OrderBy(g => g.Key).Select(g => $"{g.Key} {g.Count()}"))}; für die Familie eines Toten {geld:0} M"); Ist.Wahr(geld > 0, "die Familie bekommt Geld");
        int vorher = k.Kartei.Alle.Count(); k.BeendeExpedition(); Ist.Gleich(vorher - 20, k.Kartei.Alle.Count(), "danach sind sie wieder zuhause"); Ist.Wahr(ht.All(x => k.Kartei.Finde(x.Nummer) is null), "keiner ist übrig");
    }

    /// <summary>Ausrüstung nutzt sich ab, wird geflickt, und kaputte Steigeisen bekommt man von einem, der sie nicht mehr braucht (P139).</summary>
    [Pruefung]
    public static void Ausruestung_nutzt_sich_ab()
    {
        int angeschlagen = 0, geflickt = 0, kaputt = 0, leute = 0; for (int nr = 1; nr <= 6; nr++) { var e = ExpeditionTests.Neu(nr, 12, 20); while (e.Stand == Expeditionsstand.Laeuft) e.Tag(); foreach (var x in e.Leute) foreach (var (_, g) in x.M.Geher.Ausstattung.Alle) if (g.Angeschlagen) angeschlagen++; kaputt += e.Leute.Sum(x => new[] { Teil.Steigeisen, Teil.Pickel, Teil.Seil, Teil.Helm }.Count(t => x.M.Geher.Ausstattung.Kaputt(t))); geflickt += e.Ereignisse.Count(x => x.Kennung == "berg.ausruestung_geflickt"); leute += e.Leute.Count; }
        Console.WriteLine($"       je Expedition geflickt {geflickt / 6.0:0.0}, am Ende noch angeschlagen {angeschlagen / 6.0:0.0} und kaputt {kaputt / 6.0:0.0} Teile bei {leute / 6} Leuten"); Ist.Wahr(geflickt > 6, "es gibt etwas zu flicken");
        var f = ExpeditionTests.Neu(3, 8, 0); var a = f.Da.First(x => x.Nummer != f.Leiter); a.M.Geher.Ausstattung.Alle.First(x => x.Teil == Teil.Steigeisen).Geraet.Zustand = Geraetezustand.Kaputt; f.Tag(); Ist.Wahr(a.OhneAusruestung, "ohne Steigeisen bleibt er unten"); Ist.Wahr(f.Vorschlag().First(x => x.Wer == a.Nummer) is { Nach: 0 }, "und bekommt keinen Weg");
    }

    /// <summary>Mit endgültigem Tod steht nach jedem Tag, jeder Entscheidung und jedem Marschtag genau ein neuer Spielstand da, im freien Modus nie einer. Nach dem Laden geht die Expedition genau dort weiter.</summary>
    [Pruefung("test")]
    public static void Speichern_nach_jedem_Tag()
    {
        foreach (bool endgueltig in new[] { true, false })
        {
            string ordner = Path.Combine(Path.GetTempPath(), "mm_s4e_" + Guid.NewGuid().ToString("N")[..8]); Directory.CreateDirectory(ordner);
            try
            {
                using var s = new SeitenTests.Spieler(ordner, 7); var k = s.Kern; SpielstandSeitenTests.GeheLos(s, 2, endgueltig);
                int tageLang = endgueltig ? 6 : 2; var e = k.Expedition!; var zeiten = new List<double>(); long vor = Dateizugriff.Geschrieben; for (int i = 0; i < tageLang && e.Stand == Expeditionsstand.Laeuft; i++) { var u = Stopwatch.StartNew(); k.RechneTag(); zeiten.Add(u.Elapsed.TotalSeconds); } Ist.Gleich(endgueltig ? (long)tageLang : 0L, Dateizugriff.Geschrieben - vor, "nach jedem Tag einmal");
                vor = Dateizugriff.Geschrieben; var (_, tage) = k.WeiterBisEtwasPassiert(true); Ist.Gleich(endgueltig ? (long)tage : 0L, Dateizugriff.Geschrieben - vor, $"beim Überspringen von {tage} Tagen nach jedem"); vor = Dateizugriff.Geschrieben; k.Entscheide(x => x.LehntAb(x.Leute.First(l => l.M.Spieler).Nummer)); Ist.Gleich(endgueltig ? 1L : 0L, Dateizugriff.Geschrieben - vor, "nach jeder Entscheidung");
                if (!endgueltig) { Ist.Wahr(k.Speichere(), "von Hand"); } var datei = new FileInfo(k.SpielstandPfad!); zeiten.Sort(); Console.WriteLine($"       {(endgueltig ? "endgültiger Tod" : "frei")}: {datei.Length / 1024} KB, ein Tag samt Speichern höchstens {zeiten[^1] * 1000:0} ms"); Ist.Wahr(zeiten[zeiten.Count / 2] < Grenzen.KlickSekunden, "so schnell wie ein Klick");
                if (!endgueltig) continue;          // geladen wird in beiden Fällen gleich
                // Absturz: Ein neues Spiel lädt die Datei und macht genau dort weiter
                string stand = JsonSerializer.Serialize(k.Speicherstand().Stand[ "expedition"]); using var n = new SeitenTests.Spieler(ordner, 99); Ist.Wahr(n.Kern.Lade(), "geladen"); Ist.Gleich(stand, JsonSerializer.Serialize(n.Kern.Speicherstand().Stand["expedition"]), "dieselbe Expedition"); int t = n.Kern.Expedition!.TagNr; n.Kern.RechneTag(); Ist.Gleich(t + 1, n.Kern.Expedition.TagNr, "es geht weiter");
            }
            finally { Directory.Delete(ordner, true); }
        }
    }

    /// <summary>Geht sich die Jungfrau nicht mehr aus, findet der Leiter einen kleineren Gipfel in der Nähe, den er in den Tagen schafft, die noch da sind. Mit müden Leuten oder ohne Zeit gibt es keinen (P171, P181, P342).</summary>
    [Pruefung("test")]
    public static void Ein_kleineres_Ziel()
    {
        using var k = KletterHilfe.Neu(1); Ist.Wahr(k.Betrete(Ort.Eiger).Ok, "Gegend"); /* Seit KARTEN-S 8 sind es vom Lager Guggi auf einem ungefährlichen Weg 13 Stunden zum Mönch. Kleine Berge dürfen ohne eigene Genehmigung höchstens 12 entfernt sein, deshalb gibt es sie hier dazu (EICHEN-Q) */ k.DarfAuch = _ => true; k.BaueWelt(1966, 5); var e = Beginne(k, 6, -1); var z = e.KleineresZiel!(e); Ist.Wahr(z is not null, "es gibt einen"); var g = k.Gelaende!; var gross = g.Route(Guggi)!.Felder[^1]; Console.WriteLine($"       statt auf {g.Z[gross]:0} m geht es auf {z!.Kennung}, {g.Z[z.Feld]:0} m, {z.Tage:0} Tage, {z.Leute.Count} Leute");
        Ist.Wahr(g.Z[z.Feld] < g.Z[gross] && z.Tage <= e.TageUebrig && z.Leute.Count >= 2 && z.Felder[^1] == z.Feld, "kleiner, und es reicht"); foreach (var x in e.Da.Skip(1)) typeof(Koerper).GetProperty(nameof(Koerper.Obergrenze))!.SetValue(x.M.Koerper, 50.0); Ist.Wahr(e.KleineresZiel(e) is null, "allein geht keiner mehr"); e.GibAuf(z); Ist.Gleich(Expeditionsstand.KleineresZiel, e.Stand, "die Expedition ist zu Ende, das neue Ziel steht");
        string text = JsonSerializer.Serialize(k.Speicherstand()); using var b = KletterHilfe.Neu(1); b.Uebernehme(JsonSerializer.Deserialize<Spielstand>(text)!); Ist.Gleich(z.Feld, b.Expedition!.Neuesziel!.Feld, "auch nach dem Laden");
    }

    /// <summary>Everest 1963 auf der echten Karte, mit so vielen Leuten wie das amerikanische Team: Der Gipfel klappt meistens, und es sterben nicht dauernd Leute.</summary>
    [Pruefung("test")]
    public static void Everest_auf_der_echten_Karte()
    {
        using var k = EverestKarte.Kern() ?? throw new PruefungFaelltAus($"die Karte {Ort.Everest} liegt nur in mountain-master-maps und ist hier nicht da"); int oben = 0, tote = 0, leute = 0, zeit = 0; var erster = new List<int>(); const int n = 24; double je = 0;
        for (int i = 0; i < n; i++) { var (e, _, _) = EverestKarte.Beginne(k, i, 19, 37, 8); var u = Stopwatch.StartNew(); while (e.Stand == Expeditionsstand.Laeuft) k.RechneTag(); je += u.Elapsed.TotalSeconds / Math.Max(1, e.TagNr); if (e.Oben.Count > 0) { oben++; erster.Add(e.Gipfel[0].Tag.DayNumber - e.Beginn.DayNumber + 1); } tote += e.Leute.Count(x => !x.M.Lebt); leute += e.Leute.Count; if (i == 0) zeit = JsonSerializer.Serialize(k.Speicherstand()).Length / 1024; }
        erster.Sort(); Console.WriteLine($"       19 und 37 Leute: {oben} von {n} am Gipfel, der erste meist an Tag {(erster.Count > 0 ? erster[erster.Count / 2] : 0)}, {tote} von {leute} gestorben, {je / n * 1000:0} ms je Tag, Spielstand {zeit} KB"); Ist.Wahr(oben >= n / 2, "die Hälfte kommt hinauf"); Ist.Wahr(tote <= leute * .05, "nicht mehr als jeder Zwanzigste stirbt");
        var (w, _, _) = EverestKarte.Beginne(k, 1, 8, 4, 6); while (w.Stand == Expeditionsstand.Laeuft) k.RechneTag(); Console.WriteLine($"       8 und 4 Leute mit Können 6: {w.Stand} an Tag {w.TagNr}{(w.Neuesziel is { } z ? $", jetzt geht es zum {z.Kennung}, {z.Tage:0} Tage" : "")}");
    }
}
