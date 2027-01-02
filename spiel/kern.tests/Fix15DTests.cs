using System;
using MountainMaster.Tests.Entscheiden;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Tests.Welt;
using MountainMaster.Kern.Welt;
using MountainMaster.Tests.Bewegung;
using MountainMaster.Kern;
using System.Linq;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Leiten;
using System.Text.Json.Nodes;
using MountainMaster.Tests.Wert;

namespace MountainMaster.Tests;

/// <summary>FIX-15 Teil D: die Reste vom Prototyp.</summary>
public static class Fix15DTests
{
    private static Expedition Ex(GanzeTour t) => t.Kern.Expedition!;

    /// <summary>F22: Auch Seile, an denen niemand hängt und um die sich keiner kümmert, reißen Lawinen, Eis und Steine weg.</summary>
    [Pruefung]
    public static void F22_Seile_ohne_Leute_reissen_auch()
    {
        using var t = Fix13BKnoepfeTests.Everest(3); var k = t.Kern; var g = k.Gelaende!; var fix = k.Unterwegs.Fixseile; var heute = Ex(t).Heute;
        // Seile an allen Routen außer der eigenen, dort kommt in diesen Wochen niemand vorbei
        var eigene = Ex(t).Plan; int stellen = 0;
        foreach (var r in g.Routen)
            foreach (var st in Weg.Auf(g, r, k.Unterwegs.Regeln).Stellen.Where(s => s.Klettern)) { fix.Lege(st, heute); stellen++; }
        var felder = fix.Stuecke.Select(s => s.Nr).ToHashSet(); int vorher = felder.Count;
        Fix13BKnoepfeTests.Tage(t, 30);
        int noch = fix.Stuecke.Count(s => felder.Contains(s.Nr));
        Console.WriteLine($"       {stellen} Stellen, {vorher} Stücke, nach {Ex(t).Heute.DayNumber - heute.DayNumber} Tagen noch {noch}");
        Ist.Wahr(noch < vorher * .97, "in 30 Tagen nimmt der Berg einen Teil mit");
    }

    /// <summary>F23: Kein Leiter schickt jemanden allein ohne Seil über Spalten, zu zweit geht es.</summary>
    [Pruefung]
    public static void F23_Niemand_allein_ueber_Spalten()
    {
        int nichtAllein = 0, zuZweit = 0;
        foreach (int saat in new[] { 3, 4, 5 })
        {
            foreach (int wieviele in new[] { 1, 2 })
            {
                using var t = Fix13BKnoepfeTests.Everest(saat); var x = Ex(t); var wer = x.Da.Where(l => !l.M.Spieler && !l.Hochtraeger && l.Wo == 0 && l.Nummer != x.Leiter).Take(wieviele).Select(l => l.Nummer).ToArray();
                x.Tag(wer.Select(n => new Tagesauftrag(n, Tagwerk.Runde, 0, 1, 7)).ToArray());
                int oben = wer.Count(n => x.Von(n).Wo > 0 || x.Von(n).Runden > 0);
                Console.WriteLine($"       Saat {saat}, {wieviele} geschickt: {oben} gegangen, Spalten {x.Berg.SpaltenOhneSeil(1, x.Heute)}");
                if (wieviele == 1) nichtAllein += oben; else zuZweit += oben;
            }
        }
        Ist.Gleich(0, nichtAllein, "allein geht keiner über die Spalten");
        Ist.Wahr(zuZweit > 0, "zu zweit schon");
    }

    /// <summary>F23: Auf der Seite steht der Grund, und der Knopf OK schickt ihn nicht los.</summary>
    [Pruefung]
    public static void F23_Die_Seite_nennt_den_Grund()
    {
        using var t = Fix13BKnoepfeTests.Everest(3); var x = Ex(t); t.Klick("aendern", ("gruppe", 1));
        var auf = t.Werte["am_berg"]!.AsArray()[0]!; string grund = (string)auf["warnung"]!;
        Console.WriteLine($"       {auf["name"]}: {grund}");
        Ist.Wahr(grund.StartsWith("Not alone, ", StringComparison.Ordinal), "der Grund steht an der Aufgabe");
        t.Klick("aufgabe", ("id", (string)auf["id"]!)); t.Klick("fertig");
        Ist.Gleich(MountainMaster.Kern.Seiten.Seitennamen.Morgen, t.Drueber ?? t.Seite, "OK schickt ihn nicht los");
    }

    /// <summary>F30: Funk hängt am Jahr und ist im Sturm halb so gut.</summary>
    [Pruefung]
    public static void F30_Funk_je_Jahr_und_Sturm()
    {
        using var t = Fix13BKnoepfeTests.Everest(3); var x = Ex(t); var jahr = t.Kern.Welt!.Jahr;
        Console.WriteLine($"       Jahr {jahr.Jahr}: je Versuch {x.FunkKommtDurch:0.00}, Meldung {x.FunkChance(false):0.000}, im Sturm {x.FunkChance(true):0.000}");
        Ist.Wahr(x.FunkKommtDurch == jahr.FunkspruchKommtDurch, "der Wert des Jahres");
        Ist.Wahr(x.FunkChance(true) < x.FunkChance(false) - .02, "im Sturm kommt weniger durch");
    }

    [Pruefung]
    public static void F24_Eine_Erstbegehung_steht_danach_im_Buch()
    {
        using var k = KletterHilfe.Neu(3); Ist.Wahr(k.Betrete(Ort.Everest).Ok, "Gegend"); k.BaueWelt(1966, 3);
        var buch = k.Tourwertung.Buch; var g = k.Gelaende!;
        var ziel = (from o in g.Gipfel where buch.AmBerg(o).Begangen == 0 && buch.Gipfel(o).Id.Length > 0
                    from r in g.Routen where r.Ziel == buch.Gipfel(o).Id && r.Felder.Length > 20 && !r.Versuch
                    select (Ort: o, Route: r.Id)).First();
        var b = new TourwertungTests.Buehne(Ort.Everest, 1966); var leute = new[] { 1, 2 };
        Kern.Leiten.Tourverlauf Tour(int monat) => new TourwertungTests.Schreiber(b, new DateOnly(1966, monat, 3), false, g.Orte[ziel.Ort].Name, ziel.Route, (1, Kern.Leiten.Tourrolle.Teilnehmer), (2, Kern.Leiten.Tourrolle.Teilnehmer))
            .Route(ziel.Route, leute).Oben(g.Orte[ziel.Ort].Name, leute).V;

        var erste = Tour(5); k.NeueTour(erste);
        var w = k.Tourwertung.Rechne(erste).Leute[0].Leistungen.SelectMany(l => l.Gipfel).First();
        Ist.Wahr(w.Rekorde.Any(x => x.Stufe == Kern.Wert.Rekordstufe.Erster), "im eigenen Bericht ist es die Erstbegehung");
        Ist.Gleich(0, k.Tourwertung.Buch.AmBerg(ziel.Ort).Begangen, "eingetragen wird erst, wenn die Tour abgelöst ist");

        var zweite = Tour(10); k.NeueTour(zweite);
        Ist.Gleich(1, k.Tourwertung.Buch.AmBerg(ziel.Ort).Begangen, "jetzt war jemand oben");
        Ist.Wahr(!k.Tourwertung.Rechne(zweite).Leute[0].Leistungen.SelectMany(l => l.Gipfel).First().Rekorde.Any(x => x.Art == w.Rekorde[0].Art && x.Stufe == Kern.Wert.Rekordstufe.Erster), "die zweite Begehung ist keine erste");

        string stand = System.Text.Json.JsonSerializer.Serialize(k.Speicherstand());
        using var neu = KletterHilfe.Neu(1); neu.Betrete(Ort.Everest); neu.Uebernehme(System.Text.Json.JsonSerializer.Deserialize<Kern.Spielstand>(stand)!);
        Ist.Wahr(neu.Tourwertung.Buch.AmBerg(ziel.Ort).Begangen >= 1, "nach dem Laden steht es noch im Buch");
    }

    [Pruefung]
    public static void F25_Wer_nie_frei_allein_klettert_tut_es_nicht()
    {
        var summen = new int[2]; int gelaufen = 0;
        foreach (var tour in Szenen.Szenentouren.Alle)
            foreach (long saat in new long[] { 1, 2 })
                for (int mit = 0; mit < 2; mit++)
                {
                    using var k = Szenen.Szenentouren.Kern(tour, saat, Kern.Entscheiden.Spielweise.Selbst, 1, stufe: 8, szenen: true); var t = k.Bergtour!;
                    // Ohne Seil und Haken bleibt nur, ohne Seil zu klettern, oder gar nicht
                    foreach (var l in t.Gruppen[0].Leute) { l.Geher.NieFreiAllein = mit == 1; l.Geher.Ausstattung[Teil.Seil] = null; l.Geher.Ausstattung[Teil.Felssicherung] = null; }
                    Szenen.Szenentouren.Lauf(k);
                    var ohne = t.Verlauf.Stuecke.Where(s => s.Seil == Seilart.OhneSeil && s.Art != Fortbewegung.Gehen && !s.Abwaerts).ToArray(); Console.WriteLine("       " + string.Join(", ", t.Verlauf.Stuecke.GroupBy(s => $"{s.Art}/{s.Seil}/{(s.Abwaerts ? "ab" : "auf")}").Select(g => g.Key + " " + g.Count())));
                    summen[mit] += ohne.Length; gelaufen += t.Verlauf.Stuecke.Count;
                    Console.WriteLine($"       {tour.Name} Saat {saat}, Zug {mit == 1}: {ohne.Length} Stücke hinauf frei allein, {t.Verlauf.Stuecke.Count} insgesamt");
                }
        Ist.Wahr(gelaufen > 0 && summen[0] > 0, "ohne den Zug geht er manches ohne Seil"); Ist.Gleich(0, summen[1], "mit dem Zug nie hinauf");
    }

    /// <summary>F26: Was ein anderer sagt, macht die eigene Schätzung enger (P238, die Tabelle im Konzept).</summary>
    [Pruefung("gegend")]
    public static void F26_Eine_zweite_Meinung_macht_die_Schaetzung_enger()
    {
        var w = new Kern.Welt.WeltAmBerg(Welt.JahrTests.Daten, Welt.Probenhilfe.Gelaende(Ort.Yosemite), 1970, 5);
        var nose = w.Gelaende.Route("ROUTE_EL_CAPITAN_THE_NOSE")!;
        Kern.Welt.EigeneKarte Bild(string name) { var k = new Kern.Welt.EigeneKarte(w.Gelaende.Berg, name); k.Lerne(Enumerable.Range(0, w.Gelaende.N), 1, griffe: false); return k; }
        var blick = new Kern.Welt.Blick(); var s = new double[w.Gelaende.N]; var h = new double[w.Gelaende.N];
        (int Von, int Bis) Spanne(Kern.Welt.EigeneKarte k, int f) { k.Schaetze(blick, w.Regeln, 0, s, h); var a = k.Anzeige(f, blick, w.Regeln, s); return (a.Von, a.Bis); }

        var war = new Kern.Welt.EigeneKarte(w.Gelaende.Berg, "war dort"); war.Lerne(nose.Felder, 3);
        var ich = Bild("ich"); var grau = new Kern.Welt.EigeneKarte(w.Gelaende.Berg, "grau");
        var felder = nose.Felder.Where(f => !ich.KenntGriffe(f) && w.Gelaende.Berg.Schwer[f] >= 3).Take(60).ToArray();
        Ist.Wahr(felder.Length > 10, "schwere Stellen");
        var vorher = felder.Select(f => Spanne(ich, f)).ToArray();
        ich.ErzaehltVon(war); grau.ErzaehltVon(war);
        var nachher = felder.Select(f => Spanne(ich, f)).ToArray();
        int breitVor = vorher.Sum(x => x.Bis - x.Von), breitNach = nachher.Sum(x => x.Bis - x.Von);
        Console.WriteLine($"       Breite vorher {breitVor}, nachher {breitNach}; Feld 0: {vorher[0]} -> {nachher[0]}, grau {Spanne(grau, felder[0])}, wahr {w.Gelaende.Berg.Schwer[felder[0]]:0.0}");
        Ist.Wahr(breitNach < breitVor, "mit der Auskunft enger");
        Ist.Wahr(felder.Select((f, i) => nachher[i].Bis - nachher[i].Von <= vorher[i].Bis - vorher[i].Von).All(x => x), "nirgends breiter");
        var nur = felder.Select(f => Spanne(grau, f)).ToArray();
        Ist.Wahr(nur.All(x => x.Bis - x.Von <= 2), "wer nichts weiß, bekommt seine Spanne");

        // Auch gleich gut heißt nicht nutzlos: beide Spannen zusammen sind enger (der Fall aus dem Bericht)
        var du = Bild("du"); var er = new Kern.Welt.EigeneKarte(w.Gelaende.Berg, "er"); er.Lerne(nose.Felder, 2, griffe: false);
        var erst = felder.Select(f => Spanne(du, f)).ToArray(); du.ErzaehltVon(er);
        int dann = felder.Sum(f => { var x = Spanne(du, f); return x.Bis - x.Von; });
        Console.WriteLine($"       gleich gut: Breite vorher {erst.Sum(x => x.Bis - x.Von)}, nachher {dann}");
        Ist.Wahr(dann < erst.Sum(x => x.Bis - x.Von), "auch eine gleich gute Auskunft hilft");

        var neu = Kern.Welt.EigeneKarte.Laden(ich.Speichern(), w.Gelaende.Berg, new Kern.Welt.Szenewissen(w.Gelaende.Berg));
        Ist.Wahr(felder.Select((f, i) => Spanne(neu, f) == nachher[i]).All(x => x), "nach dem Laden gleich");
    }

    /// <summary>F27: Schneegefahr kennt man nur bis zum nächsten Schnee oder Sturm, Seracs und Rinnen dauerhaft (P104, P168).</summary>
    [Pruefung("gegend")]
    public static void F27_Schneegefahr_kennt_man_nur_bis_zum_naechsten_Wetter()
    {
        var w = new Kern.Welt.WeltAmBerg(Welt.JahrTests.Daten, Welt.Probenhilfe.Gelaende(Ort.Everest), 1970, 5);
        var g = w.Gelaende; var k = w.Karte(1);
        var schnee = Enumerable.Range(0, g.N).Where(f => g.StufeLawine[f] > 0 && g.StufeStein[f] == 0 && g.StufeSerac[f] == 0 && k.Grau(f)).Take(200).ToArray();
        var serac = Enumerable.Range(0, g.N).Where(f => g.StufeSerac[f] > 0 && k.Grau(f)).Take(200).ToArray();
        Ist.Wahr(schnee.Length > 50 && serac.Length > 50, "beides gibt es");
        int januar = Kern.Welt.Wetter.TagNr(new DateOnly(1970, 1, 10)), maerz = Kern.Welt.Wetter.TagNr(new DateOnly(1970, 3, 10));
        var s = new double[g.N]; var h = new double[g.N];
        k.Schaetze(new Kern.Welt.Blick(), w.Regeln, januar, s, h);
        k.Lerne(schnee.Concat(serac), 2);
        k.Schaetze(new Kern.Welt.Blick(), w.Regeln, januar, s, h);
        Ist.Wahr(schnee.Any(f => Math.Abs(h[f] - w.Regeln.AnnahmeGefahr) > .01), "gesehen, also eigene Zahl");
        var neu = Kern.Welt.EigeneKarte.Laden(k.Speichern(), g.Berg, k.Szene);
        k.Schaetze(new Kern.Welt.Blick(), w.Regeln, maerz, s, h);
        Ist.Wahr(w.GeschneitOderGestuermt(januar, maerz), "in zwei Monaten gab es Wetter");
        Ist.Wahr(schnee.All(f => k.Gefahr(f) == Kern.Welt.Wissensstufe.Grau && Math.Abs(h[f] - w.Regeln.AnnahmeGefahr) < .01), "Schnee: wieder unbekannt");
        Ist.Wahr(serac.All(f => k.Gefahr(f) != Kern.Welt.Wissensstufe.Grau), "Seracs: gemerkt");
        Ist.Wahr(schnee.All(f => k.Schwierigkeit(f) != Kern.Welt.Wissensstufe.Grau), "wie schwer es ist, weiß er noch");
        Ist.Gleich(januar, neu.Speichern()["wetter_tag"]!.GetValue<int>(), "der Tag steht im Spielstand");
    }

    /// <summary>F28: Die Anlässe für Vertrauen, die im Konzept stehen, zählen auch auf der Expedition (P130).</summary>
    [Pruefung]
    public static void F28_Anlaesse_fuer_Vertrauen_auf_der_Expedition()
    {
        using var t = Fix13BKnoepfeTests.Everest(3); var x = Ex(t); var da = x.Da.Where(l => l.Nummer != x.Leiter).Take(4).ToList();
        var verborgen = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;
        void Nach(Expeditionsteilnehmer? ueberzogen) => typeof(Expedition).GetMethod("RechtBehalten", verborgen)!.Invoke(x, new object?[] { da.Take(2).ToList(), da.Skip(2).ToList(), ueberzogen });
        int Zahl(Folgeart art) => x.Folgen.Count(f => f.Art == art);

        Nach(null);
        Ist.Gleich(4, Zahl(Folgeart.RechtBehalten), "gut gegangen: die zwei, die weitergingen, hatten recht");
        Ist.Wahr(x.Folgen.Where(f => f.Art == Folgeart.RechtBehalten).All(f => f.Wer == da[0].Nummer || f.Wer == da[1].Nummer), "und niemand sonst");
        Nach(da[0]);
        Ist.Gleich(1, Zahl(Folgeart.AbspracheGebrochenGutGegangen), "über die Zeit, gut gegangen");
        var leiden = (System.Collections.Generic.List<MountainMaster.Kern.Leiden>)da[1].M.Koerper.Leiden; var l0 = (MountainMaster.Kern.Leiden)System.Runtime.CompilerServices.RuntimeHelpers.GetUninitializedObject(typeof(MountainMaster.Kern.Leiden)); typeof(MountainMaster.Kern.Leiden).GetProperty("Stufe")!.SetValue(l0, MountainMaster.Kern.Stufe.Schwer); leiden.Add(l0);
        int vorher = x.Folgen.Count; Nach(da[0]);
        var neu = x.Folgen.Skip(vorher).ToList();
        Ist.Gleich(1, neu.Count(f => f.Art == Folgeart.AlleInGefahr && f.Wer == da[0].Nummer), "schief gegangen: er hat alle in Gefahr gebracht");
        Ist.Wahr(neu.Where(f => f.Art == Folgeart.RechtBehalten).All(f => f.Wer == da[2].Nummer || f.Wer == da[3].Nummer), "jetzt hatten die Umgekehrten recht");

        typeof(Expedition).GetField("_amWetter", verborgen)!.SetValue(x, true);
        typeof(Expedition).GetMethod("MerkeWort", verborgen)!.Invoke(x, null);
        Ist.Wahr(Zahl(Folgeart.AmWetterGescheitert) > 0, "am Wetter gescheitert");
    }

    /// <summary>F29: An der neuen schweren Stelle wählt der Spieler, wie gesichert wird (P170).</summary>
    [Pruefung]
    public static void F29_Der_Spieler_waehlt_die_Sicherung()
    {
        int gefragt = 0, gewechselt = 0; string? erstes = null;
        foreach (var tour in Szenen.Szenentouren.Alle)
        {
            foreach (int leute in new[] { 2, 1 })
            {
                using var k = Szenen.Szenentouren.Kern(tour, 1, Kern.Entscheiden.Spielweise.Selbst, leute, szenen: true); var t = k.Bergtour!;
                Szenen.Szenentouren.Lauf(k, null, s =>
                {
                    if (t.Sicherungen is not { Count: > 0 } l) return;
                    gefragt++; erstes ??= $"{tour.Name}: " + string.Join(", ", l.Select(w => $"{w.Art} an {w.An} geht {w.Geht}"));
                    var anders = l.Where(w => w.Geht && !w.An).ToArray();
                    if (anders.Length == 0 || gewechselt >= 6) return;
                    var art = anders[^1].Art; Ist.Wahr(t.Sichere(art), "die Wahl wird angenommen"); typeof(Kern.Szenen.Szenenfolge).GetMethod("NeueWahlen", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.Invoke(k.Szenen, null); gewechselt++;
                    Ist.Wahr(t.Sicherungen.Any(w => w.Art == art && w.An), $"danach gilt {art}");
                });
                if (gewechselt >= 2) break;
            }
            if (gewechselt >= 2) break;
        }
        Console.WriteLine($"       gefragt {gefragt}, gewechselt {gewechselt}: {erstes}");
        Ist.Wahr(gewechselt > 0, "irgendwo kann er wechseln");
    }

    [Pruefung("gegend")]
    public static void V4_Wer_auf_dieselbe_Route_will_geht_je_einen_Tag_spaeter()
    {
        var t = new GanzeTour(3);
        t.Klick("neue_tour"); t.Klick("wuerfeln"); t.Klick("weiter"); t.Klick("team_wuerfeln"); t.Klick("team_dazu"); t.Klick("team_wuerfeln"); t.Klick("team_dazu"); t.Klick("team_wuerfeln");
        t.Klick("weiter"); t.Klick("los"); if (t.Hier == MountainMaster.Kern.Seiten.Seitennamen.Frage) t.Klick("antwort", ("nr", 0));
        var x = t.Kern.Gemeinschaft!; var meine = t.Kern.Bergtour!.Verlauf.Ziellinie; var erste = t.Kern.Bergtour!.Verlauf.Beginn.DayNumber; var andere = x.Teams.Where(a => a != x.Spieler && a.Art == MountainMaster.Kern.AndereTeams.Teamart.Eigen).ToArray();
        Ist.Gleich(2, andere.Length, "zwei weitere Gruppen");
        foreach (var gruppe in andere.GroupBy(a => a.Route))
        {
            var tage = gruppe.Select(a => a.Tour!.Verlauf.Beginn.DayNumber - erste).ToArray(); int ab = gruppe.Key == meine ? 1 : 0; Console.WriteLine($"    {gruppe.Key}: später um {string.Join(",", tage)} Tage");
            Ist.Gleich(string.Join(",", Enumerable.Range(ab, tage.Length)), string.Join(",", tage), "auf derselben Route je einen Tag später");
        }
    }

    [Pruefung("gegend")]
    public static void V5_Ein_anpassungsfaehiger_Leiter_wechselt_sofort_die_Route()
    {
        using var t = Fix13BKnoepfeTests.Everest(3, leute: 3); var x = Fix13BKnoepfeTests.Ex(t);
        foreach (bool anpassen in new[] { false, true })
        {
            if (x.Chef.M.Spieler) x.GetType().GetProperty("Leiter")!.SetValue(x, x.Da.First(p => !p.M.Spieler).Nummer);
            foreach (var p in x.Da) { p.M.Wer.Koennen[(int)MountainMaster.Kern.Faehigkeit.Fels] = 0; p.M.Wer.Koennen[(int)MountainMaster.Kern.Faehigkeit.Eis] = 0; }
            var chef = x.Chef.M; var zug = MountainMaster.Kern.Entscheiden.Wesen.Anpassungsfaehig;
            chef.GetType().GetField("<Wesen>k__BackingField", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.SetValue(chef, anpassen ? chef.Wesen | zug : chef.Wesen & ~zug);
            int gefragt = 0; x.AndereRoute = _ => { gefragt++; return null; };
            var methode = x.GetType().GetMethod("ZuGefaehrlich", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!; var heute = x.GetType().GetProperty("Heute")!;
            var tag = x.Heute; while (x.Berg.Wetter(tag) != MountainMaster.Kern.Welt.Phase.Gut || x.Berg.Wetter(tag) == MountainMaster.Kern.Welt.Phase.Sturm) tag = tag.AddDays(1); heute.SetValue(x, tag);
            methode.Invoke(x, null);
            Console.WriteLine($"    anpassungsfähig {anpassen}: sucht eine andere Route {gefragt} mal");
            Ist.Gleich(anpassen ? 1 : 0, gefragt, "anpassungsfähige schauen sofort nach einer anderen Route");
        }
    }

    [Pruefung("gegend")]
    public static void V7_Verschwiegene_Beschwerden_stehen_nicht_auf_der_Seite()
    {
        using var t = Fix13BKnoepfeTests.Everest(3, leute: 3); var x = Fix13BKnoepfeTests.Ex(t); var l = x.Da.First(p => !p.M.Spieler);
        void Setze(object o, string name, object wert) { var f = o.GetType().GetProperty(name); if (f?.SetMethod is not null) f.SetValue(o, wert); else o.GetType().GetField($"<{name}>k__BackingField", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.SetValue(o, wert); }
        Setze(l.M.Koerper, "Hoehenkrankheit", 30.0); var weh = (MountainMaster.Kern.Leiden)System.Runtime.CompilerServices.RuntimeHelpers.GetUninitializedObject(typeof(MountainMaster.Kern.Leiden)); Setze(weh, "Art", MountainMaster.Kern.Zustandsart.Hoehenkrankheit); Setze(weh, "Stufe", MountainMaster.Kern.Stufe.Leicht); ((System.Collections.IList)l.M.Koerper.Leiden).Add(weh);
        string Zeile() { t.Zeig(MountainMaster.Kern.Seiten.Seitennamen.Expedition); return string.Join(" | ", t.Werte["gruppen"]!.AsArray().SelectMany(g => g!["leute"]!.AsArray()).Where(m => m!["name"]!.GetValue<string>().StartsWith(l.M.Wer.Name.Split(' ')[0])).Select(m => m!["text"]!.GetValue<string>())); }
        var offen = Zeile(); l.GetType().GetField("Schwieg", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.SetValue(l, true); var still = Zeile();
        Console.WriteLine($"    offen: {offen}; verschwiegen: {still}");
        Ist.Wahr(offen.Length > 0 && offen != still, "was er verschweigt, steht nicht auf der Seite: " + still);
    }

    [Pruefung("gegend")]
    public static void V8_Wer_vorne_geht_entscheidet_ueber_den_Nachsteiger()
    {
        using var t = Fix13BKnoepfeTests.Everest(3, leute: 4); var x = Fix13BKnoepfeTests.Ex(t);
        const System.Reflection.BindingFlags F = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance;
        void Setze(object o, string name, object wert) { var p = o.GetType().GetProperty(name, F); if (p?.SetMethod is not null) p.SetValue(o, wert); else (o.GetType().GetField($"<{name}>k__BackingField", F) ?? o.GetType().GetField(name, F))!.SetValue(o, wert); }
        var tag = x.Heute; while (x.Berg.Wetter(tag) != MountainMaster.Kern.Welt.Phase.Gut) tag = tag.AddDays(1); Setze(x, "Heute", tag);
        var ich = x.Da.First(p => p.M.Spieler); var er = x.Da.First(p => !p.M.Spieler && !p.Hochtraeger);
        var zuege = MountainMaster.Kern.Entscheiden.Wesen.Ehrgeizig | MountainMaster.Kern.Entscheiden.Wesen.Visionaer; Setze(er.M, "Wesen", zuege); er.M.Steht = _ => MountainMaster.Kern.Entscheiden.Naehe.Eng;
        for (int i = 0; i < er.M.Wer.Koennen.Length; i++) er.M.Wer.Koennen[i] = 10;
        Setze(er, "Wo", x.Letztes); Setze(ich, "Wo", x.Letztes);
        var an = (MountainMaster.Kern.Leiten.Gipfelangriff)System.Runtime.CompilerServices.RuntimeHelpers.GetUninitializedObject(typeof(MountainMaster.Kern.Leiten.Gipfelangriff)); Setze(an, "Leute", new[] { ich.Nummer }); Setze(an, "Helfer", Array.Empty<int>()); Setze(an, "Weg", new[] { x.Letztes }); Setze(x, "Angriff", an);
        var heute = x.Da.ToDictionary(p => p.Nummer, p => new MountainMaster.Kern.Leiten.Tagesauftrag(p.Nummer, p == ich ? MountainMaster.Kern.Leiten.Tagwerk.Gipfelgang : MountainMaster.Kern.Leiten.Tagwerk.Ruhen, p.Wo, 0));
        var wer = (System.Collections.IEnumerable)x.GetType().GetMethod("Faustgaenger", F)!.Invoke(x, new object[] { heute })!;
        Ist.Wahr(wer.Cast<object>().Any(), "jemand will nachsteigen");
        foreach (int antwort in new[] { 1, 2 })
        {
            Setze(x, "_nachsteiger", (x.TagNr, er.Nummer, antwort)); Setze(er, "Heute", MountainMaster.Kern.Leiten.Tagwerk.Ruhen); Setze(er, "Wo", x.Letztes); Setze(er, "WarOben", false);
            x.GetType().GetMethod("AufEigeneFaust", F)!.Invoke(x, new object[] { heute });
            Console.WriteLine($"    Antwort {antwort}: {er.Heute}");
            Ist.Gleich(antwort == 1 ? MountainMaster.Kern.Leiten.Tagwerk.Ruhen : MountainMaster.Kern.Leiten.Tagwerk.AufEigeneFaust, er.Heute, "zurückschicken hält ihn unten");
        }
    }

    [Pruefung("gegend")]
    public static void V9_Der_Spieler_bittet_andere_selbst()
    {
        using var t = new GanzeTour(3);
        t.Klick("neue_tour"); t.Klick("wuerfeln"); t.Klick("weiter"); t.Klick("team_wuerfeln"); t.Klick("team_dazu"); t.Klick("team_wuerfeln"); t.Klick("weiter"); t.Klick("los"); if (t.Hier == MountainMaster.Kern.Seiten.Seitennamen.Frage) t.Klick("antwort", ("nr", 0));
        var x = t.Kern.Gemeinschaft!; var ich = x.Spieler!; var andere = x.Teams.First(a => a != ich && a.Art == MountainMaster.Kern.AndereTeams.Teamart.Eigen);
        x.GetType().GetField("_bitte", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.SetValue(x, ((int, int)?)(andere.Nr, ich.Nr));
        Ist.Wahr(x.Bittfrage is not null, "die Bitte steht an");
        Console.WriteLine("    " + t.Hier + " " + t.Werte["jetzt"]?.ToJsonString());
        for (int i = 0; i < 8 && t.Hier != MountainMaster.Kern.Seiten.Seitennamen.Frage; i++) { if (t.Hier == MountainMaster.Kern.Seiten.Seitennamen.AmBerg) t.Klick("wahl", ("nr", 0)); else t.Klick("jetzt", ("nr", t.Werte["jetzt"]!.AsArray()[0]!["nr"]!.GetValue<int>()), ("knopf", 0)); Console.WriteLine("    -> " + t.Hier); }
        Ist.Gleich(MountainMaster.Kern.Seiten.Seitennamen.Frage, t.Hier, "der Spieler wird gefragt");
        Console.WriteLine("    " + t.Werte.ToJsonString()[..Math.Min(300, t.Werte.ToJsonString().Length)]);
        t.Klick("antwort", ("nr", 0)); Console.WriteLine("    " + t.Werte.ToJsonString()[..Math.Min(200, t.Werte.ToJsonString().Length)]);
        t.Klick("antwort", ("nr", 0)); Ist.Gleich(MountainMaster.Kern.Seiten.Seitennamen.AmBerg, t.Hier, "danach geht die Tour weiter"); Ist.Wahr(x.Bittfrage is null, "nur einmal gefragt");
    }

    /// <summary>V10: Bei einem Sturz leiden auch Helm und Sicherungsmaterial, nicht nur das Seil (§28).</summary>
    [Pruefung("gegend")]
    public static void V10_Ein_Sturz_trifft_nicht_nur_das_Seil()
    {
        var welt = BewegungHilfe.Welt(Ort.Yosemite, 2010, 7001); var u = Unterwegs.Baue(JahrTests.Daten, welt); var g = welt.Gelaende;
        var st = Weg.Auf(g, g.Routen.First(x => x.Name == "Freerider"), BewegungHilfe.Regeln, false, welt.Jahr.Steht).Stellen.First(x => x.Klettern && x.Wert >= 8); var w = new Zufall("v10");
        int stuerze = 0, helm = 0, haken = 0;
        for (int i = 0; i < 600; i++)
        {
            var leute = new Geher[2];
            for (int j = 0; j < 2; j++) { var m = BewegungHilfe.Mensch(5, welt.Jahr); m.Ausstattung[Teil.Helm] = Ausstattung.Neueste(welt.Jahr, new[] { Teil.Helm })[Teil.Helm]; leute[j] = m; }
            var e = u.Versuche(leute, st, new Vorgehen { Seil = Seilart.Gesichert }, new DateOnly(2010, 9, 5), 10, w, new Stellenlauf());
            if (e.Ausgang != Ausgang.Sturz) continue;
            stuerze++; if (leute.Any(l => l.Ausstattung[Teil.Helm]!.Zustand != Geraetezustand.Gut)) helm++; if (leute.Any(l => l.Ausstattung[Teil.Felssicherung]!.Zustand != Geraetezustand.Gut)) haken++;
        }
        Ist.Wahr(stuerze > 20, $"es wird gestürzt, {stuerze}");
        Ist.Wahr(helm > 0, $"der Helm leidet bei {helm} von {stuerze} Stürzen"); Ist.Wahr(haken > 0, $"die Sicherung leidet bei {haken} von {stuerze} Stürzen");
    }

    /// <summary>V11: Wer selbst zum Gipfel geht, sieht seine Einschätzung zum Rückweg und darf trotzdem weiter (K359).</summary>
    [Pruefung("gegend")]
    public static void V11_Auch_der_Spieler_schaetzt_den_Rueckweg()
    {
        const System.Reflection.BindingFlags Alles = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic;
        using var t = Fix13BKnoepfeTests.Everest(3); var x = Ex(t);
        var team = x.Da.Where(l => !l.Hochtraeger && l.M.Lebt).Take(3).ToList(); var ich = team.First(l => l.M.Spieler);
        foreach (var l in x.Lager) Setze(l, "Steht", true); foreach (var l in team) { Setze(l, "Wo", x.Letztes); Setze(l.M.Koerper, "Energie", 6.0); }
        Setze(x, "Angriff", new MountainMaster.Kern.Leiten.Gipfelangriff { Leute = team.Select(l => l.Nummer).ToArray(), Helfer = System.Array.Empty<int>(), Weg = System.Array.Empty<int>() });
        var plane = typeof(MountainMaster.Kern.Leiten.Expedition).GetMethod("PlaneGipfel", Alles)!; var gut = typeof(MountainMaster.Kern.Leiten.Expedition).GetProperty("Gipfelwetter", Alles)!;
        for (int tag = 0; tag < 60 && !(bool)gut.GetValue(x)!; tag++) Setze(x, "Heute", x.Heute.AddDays(1));
        plane.Invoke(x, null);
        var f = x.Gipfelfrage!; Ist.Wahr(f is not null && f.Reicht == false, "mit 6 von 100 an Kraft sieht er, dass es nicht reicht");
        x.AntworteGipfel(4); Ist.Wahr(x.Gipfelfrage!.Trotzdem, "er darf es übergehen");
        double um = x.Gipfelfrage!.Umkehr; x.AntworteGipfel(6); x.AntworteGipfel(6); Ist.Gleich(um + 1, x.Gipfelfrage!.Umkehr, "die Umkehrzeit geht um höchstens eine Stunde später");
        Setze(x, "Leiter", team.First(l => !l.M.Spieler).Nummer); plane.Invoke(x, null); var m = x.Gipfelfrage; Ist.Wahr(m is { Leitet: false, Reicht: false }, "auch wer nur mitgeht, sieht die Einschätzung");
        void Setze(object o, string name, object? wert) { var typ = o.GetType(); if (typ.GetProperty(name, Alles) is { } p) p.SetValue(o, wert); else typ.GetField(name, Alles)!.SetValue(o, wert); }
    }

    /// <summary>Rest aus Teil B: Ein gescheiterter Gipfelversuch auf der Expedition kostet Verfassung wie auf der Bergtour (P54, P225).</summary>
    [Pruefung("gegend")]
    public static void Rest_Gescheiterter_Gipfelversuch_kostet_Verfassung()
    {
        const System.Reflection.BindingFlags Alles = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic;
        using var t = Fix13BKnoepfeTests.Everest(3); var x = Ex(t);
        var team = x.Da.Where(l => !l.Hochtraeger && l.M.Lebt).Take(3).ToList();
        foreach (var l in x.Lager) Setze(l, "Steht", true); foreach (var l in team) { Setze(l, "Wo", x.Letztes); Setze(l.M.Koerper, "Energie", 2.0); }
        var vorher = team.Select(l => (double)l.M.Koerper.Verfassung).ToArray();
        Setze(x, "Angriff", new MountainMaster.Kern.Leiten.Gipfelangriff { Leute = team.Select(l => l.Nummer).ToArray(), Helfer = System.Array.Empty<int>(), Weg = System.Array.Empty<int>() });
        typeof(MountainMaster.Kern.Leiten.Expedition).GetMethod("Gipfelgang", Alles)!.Invoke(x, new object[] { team });
        var an = x.Angriff!;
        Ist.Wahr(an.Zurueck && !an.Geschafft, "mit 2 von 100 an Kraft brechen sie ab"); Ist.Wahr(team.Where((l, i) => l.M.Lebt && (double)l.M.Koerper.Verfassung < vorher[i]).Any(), "wer abbrechen muss, verliert Verfassung");
        void Setze(object o, string name, object? wert) { var typ = o.GetType(); if (typ.GetProperty(name, Alles) is { } p) p.SetValue(o, wert); else typ.GetField(name, Alles)!.SetValue(o, wert); }
    }

    /// <summary>Rest aus Teil A: Der Kletterer aus der Kindheit darf in Einzeltouren mit.</summary>
    [Pruefung("gegend")]
    public static void Rest_Der_Kindheitskletterer_darf_in_Einzeltouren_mit()
    {
        const System.Reflection.BindingFlags Alles = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic;
        using var t = Fix13BKnoepfeTests.Everest(3); var k = t.Kern; var w = (MountainMaster.Kern.Seiten.Spiel.Spielwerte)k.Werte;
        var zustand = w.GetType().GetField("_z", Alles)!; object Z() => zustand.GetValue(w)!; var team = (System.Collections.IList)Z().GetType().GetProperty("Teams")!.GetValue(Z())!;
        System.Collections.Generic.List<int> Leute() { var teams = (System.Collections.IList)Z().GetType().GetProperty("Teams")!.GetValue(Z())!; return (System.Collections.Generic.List<int>)teams[0]!.GetType().GetProperty("Leute")!.GetValue(teams[0])!; }
        int kind = Leute()[0]; var stand = w.GetType().GetField("_t", Alles)!; stand.SetValue(w, System.Activator.CreateInstance(stand.FieldType, true));
        Z().GetType().GetProperty("Kindkletterer")!.SetValue(Z(), kind);
        w.NeueTour(); Ist.Wahr(Leute().Contains(kind) && k.Kartei.Finde(kind) is not null, "er ist wieder dabei");
        w.NeueTour(); Ist.Wahr(Leute().Contains(kind) && Leute().Count >= 2, "auch bei der nächsten Tour, mit einem Partner");
    }
}
