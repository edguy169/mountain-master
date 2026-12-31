using System.Text.Json;
using MountainMaster.Kern;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Notfall;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Tests.Leiten;

/// <summary>Nachtrag S4e: Notfälle laufen in jedem Tag mit, auch Gruppen ohne den Spieler werden vermisst und gesucht, wer für tot galt, kommt allein heim, und was in den Lagern und am Funk geschieht, wird gemeldet.</summary>
public static class ExpeditionNotTests
{
    private const string Guggi = "ROUTE_JUNGFRAU_GUGGI_ROUTE";
    private static Spielkern Neu(long saat, int zahl, out Expedition x, int spieler = -1, int jahr = 1966)
    {
        var k = KletterHilfe.Neu(saat); Ist.Wahr(k.Betrete(Ort.Eiger).Ok, "Gegend"); k.BaueWelt(jahr, saat); var tag = new DateOnly(jahr, 7, 1); var l = new List<Mitglied>(); int i = -1;
        foreach (var kl in k.Zufallsteam(Guggi, zahl, jahr, Vorlagenstufe.SehrGut)) { i++; k.Koerperregeln.BeginneTour(k.Koerper(kl.Nummer), k.Wuerfel, tag, 2300); var a = Ausstattung.Neueste(k.Welt!.Jahr, Teil.Seil, Teil.Steigeisen, Teil.Pickel, Teil.Eisgeraete, Teil.Helm, Teil.Felssicherung, "biwaksack", "schlafsack"); var m = Mitglied.Von(k.Geher(kl.Nummer, a, 6), k.Eigenschaften, k.Welt); l.Add(new Mitglied(m.Geher, m.Wesen) { Blick = m.Blick, Karte = m.Karte, Ziel = Zielgewicht.Gross, Spieler = i == spieler }); l[^1].Karte!.Lerne(Enumerable.Range(0, k.Gelaende!.N), 3); }
        var ht = new HashSet<int>(); var v = k.PlaneExpedition(l[0].Nummer, l, ht, Kern.Linien.Linie.Aus(k.Gelaende!.Route(Guggi)!), tag) ?? throw new PruefungFehlt("kein Plan"); x = k.BeginneExpedition(v, l, ht, l[0].Nummer, tag, 40, 2); return k;
    }
    private static int Wie(Expedition e, string was) => e.Ereignisse.Count(x => x.Kennung == "berg." + was);

    /// <summary>Kann von einer Gruppe keiner mehr gehen, weiß es unten niemand. Sie werden überfällig, gesucht und gefunden oder aufgegeben, und nach dem Laden geht es genauso weiter (P176, P178, P191).</summary>
    [Pruefung]
    public static void Auch_grob_gerechnete_Gruppen_werden_gesucht()
    {
        int vermisst = 0, gesucht = 0, lebend = 0, tot = 0, aufgegeben = 0, zurueck = 0, laeufe = 0;
        for (int nr = 1; nr <= 40; nr++)
        {
            var e = ExpeditionTests.Neu(nr, 12, 20, gefahr: 15); laeufe++; while (e.Stand == Expeditionsstand.Laeuft)
            {
                e.Tag(); foreach (var x in e.Leute.Where(x => x.Vermisst is not null)) { Ist.Wahr(!(e.Da.Contains(x)), "wer vermisst ist, bekommt keine Arbeit"); Ist.Wahr(!e.Vorschlag().Any(a => a.Wer == x.Nummer), "auch keinen Auftrag"); }
            }
            vermisst += Wie(e, "vermisst"); gesucht += Wie(e, "suche"); lebend += Wie(e, "gefunden_lebend"); tot += Wie(e, "gefunden_tot"); aufgegeben += e.Leute.Count(x => x.Vermisst is { Aufgegeben: true }); zurueck += e.ZurueckVomTod.Count;
        }
        Console.WriteLine($"       {laeufe} Expeditionen, 15 mal so gefährlich wie sonst: {vermisst} Gruppen überfällig, {gesucht} Suchen, {lebend} lebend und {tot} tot gefunden, {aufgegeben} aufgegeben, {zurueck} für tot gehalten und zurück"); Ist.Wahr(vermisst > 0 && gesucht > 0 && lebend + tot > 0, "vermisst, gesucht, gefunden");
    }

    /// <summary>Mit einer ganzen Gruppe, die unterwegs liegen bleibt: mit Funk nach einem Tag überfällig, ohne nach zwei. Wer länger draußen liegt, dem geht es schlechter.</summary>
    [Pruefung]
    public static void Ueberfaellig_mit_und_ohne_Funk()
    {
        var spaet = new double[2]; for (int funk = 0; funk < 2; funk++)
        {
            int n = 0; for (int nr = 1; nr <= 8; nr++)
            {
                var e = ExpeditionTests.Neu(nr, 12, 20); e.Funk = funk == 1; while (e.TagNr < 20) e.Tag(); var wer = e.Da.Where(x => x.Nummer != e.Leiter && !x.Hochtraeger).Take(2).ToArray(); foreach (var x in wer) { KoerperHilfe.Regeln.Verletze(x.M.Koerper, Zustandsart.Beinbruch, Stufe.Schwer); typeof(Expeditionsteilnehmer).GetProperty(nameof(Expeditionsteilnehmer.Vermisst))!.SetValue(x, new Vermisst(1, e.TagNr)); }
                int los = e.TagNr, t = 0; while (Wie(e, "vermisst") == 0 && t++ < 6 && e.Stand == Expeditionsstand.Laeuft) e.Tag(); spaet[funk] += e.TagNr - los; n++; for (int i = 0; i < 25 && e.Stand == Expeditionsstand.Laeuft && wer.Any(x => x.Vermisst is not null && x.M.Lebt); i++) e.Tag(); Ist.Wahr(wer.All(x => x.Vermisst is null || x.Vermisst.Aufgegeben || !x.M.Lebt) || e.Stand != Expeditionsstand.Laeuft, "es geht irgendwie aus");
            }
            spaet[funk] /= n;
        }
        Console.WriteLine($"       überfällig ohne Funk nach {spaet[0]:0.0}, mit Funk nach {spaet[1]:0.0} Tagen"); Ist.Wahr(spaet[1] < spaet[0], "mit Funk merken sie es früher");
    }

    /// <summary>Jeder Tag rechnet die Notfälle mit, auch beim Überspringen. Zelte leiden im Sturm, und der Spielstand ist nach dem Laden derselbe.</summary>
    [Pruefung("test")]
    public static void Jeder_Tag_mit_Notfall_und_Zelten()
    {
        int getragen = 0; var zelte = new Dictionary<string, int>(); for (int s = 1; s <= 4; s++)
        {
            using var k = Neu(s, 12, out var x, 3); Expeditionsteilnehmer? wer = null; for (int i = 0; i < 25 && x.Stand == Expeditionsstand.Laeuft && wer is null; i++) { k.RechneTag(); wer = x.Da.Where(l => l.Wo > 0 && l.Nummer != x.Leiter && !l.M.Spieler).OrderByDescending(l => l.Wo).FirstOrDefault(); } if (wer is null) continue;
            Ist.Wahr(x.Berg.Zelte(x.Lager[1].Feld, x.Heute) is { Brauchbar: > 0 } || !x.Lager[1].Steht || x.Da.All(l => l.Wo != 1), "wo sie schlafen, stehen Zelte"); k.Koerperregeln.Verletze(wer.M.Koerper, Zustandsart.Beinbruch, Stufe.SehrSchwer); for (int i = 0; i < 12 && x.Stand == Expeditionsstand.Laeuft && wer.Da && wer.Wo > 0; i++) k.WeiterBisEtwasPassiert(true); if (Wie(x, "wird_getragen") + Wie(x, "rettung_da") > 0) getragen++;
            string text = JsonSerializer.Serialize(k.Speicherstand()); using var b = KletterHilfe.Neu(1); b.Uebernehme(JsonSerializer.Deserialize<Spielstand>(text)!); Ist.Gleich(text, JsonSerializer.Serialize(b.Speicherstand()), "geladen und wieder gespeichert ist dasselbe");
            for (int i = 0; i < 5 && x.Stand == Expeditionsstand.Laeuft; i++) { k.RechneTag(); b.RechneTag(); } Ist.Gleich(JsonSerializer.Serialize(k.Speicherstand()), JsonSerializer.Serialize(b.Speicherstand()), "nach dem Laden geht es genauso weiter");
            while (x.Stand == Expeditionsstand.Laeuft) k.RechneTag(); foreach (var e in x.Ereignisse) if (e.Kennung[5..] is "zelt_beschaedigt" or "zelt_kaputt" or "zelt_gesichert" or "lager_verschneit" or "zelte_flachgelegt" or "lager_weg" or "depot_gefunden" or "depot_weg" or "altes_fixseil" or "fixseile_weg") zelte[e.Kennung[5..]] = zelte.GetValueOrDefault(e.Kennung[5..]) + 1;
        }
        Console.WriteLine($"       {getragen} mal beim Überspringen hinuntergebracht; " + string.Join(", ", zelte.OrderByDescending(z => z.Value).Select(z => $"{z.Key} {z.Value}"))); Ist.Wahr(getragen > 0, "der Notfall läuft beim Überspringen mit"); Ist.Wahr(zelte.Count > 0, "an den Zelten geschieht etwas");
    }

    /// <summary>Die Gruppe des Spielers hat Funk und Medizin aus dem Lager dabei, und was übrig ist, kommt zurück (P326).</summary>
    [Pruefung("test")]
    public static void Funk_und_Medizin_gehen_mit()
    {
        int etappen = 0; for (int s = 1; s <= 3; s++)
        {
            using var k = Neu(s + 20, 14, out var x, 1); x.Funk = s % 2 == 0; for (int i = 0; i < 15 && x.Stand == Expeditionsstand.Laeuft; i++)
            {
                var a = x.Vorschlag(); int vor = x.Lager[0].Medizin; var t = k.BeginneEtappe(a); if (t is null) { k.RechneTag(a); continue; } etappen++; var g = t.Gruppen[0]; Ist.Gleich(x.Funk, g.Funk, "Funk wie die Expedition"); Ist.Gleich(Math.Min(vor, g.Leute.Count), g.Medizin, "eine Einheit je Kopf"); Ist.Gleich(vor, g.Medizin + x.Lager[0].Medizin, "nichts verschwindet"); t.Spielweise = Spielweise.Ueberspringen; int n = 0; while (!t.Fertig) { t.Laufe(200); Ist.Wahr(++n < 100, "hört auf"); }
                int rest = t.Gruppen.Sum(q => q.Medizin) + x.Lager[0].Medizin; k.RechneTag(a); Ist.Wahr(x.Lager[0].Medizin <= rest, "es kommt nur zurück, was übrig ist"); if (Wie(x, "verletzt_schwer") == 0) Ist.Wahr(x.Lager[0].Medizin > 0, "der Rest ist wieder da");
            }
        }
        Console.WriteLine($"       {etappen} Etappen"); Ist.Wahr(etappen > 3, "es gab Etappen");
    }

    /// <summary>Alle hielten ihn für tot, er kommt doch herunter. Sind sie noch da, ist die Trauer vorbei, sonst geht er allein aus dem leeren Lager ins erste Dorf (P191, P192).</summary>
    [Pruefung("test")]
    public static void Allein_heim_aus_dem_leeren_Lager()
    {
        int da = 0, heim = 0, nicht = 0; for (int s = 1; s <= 6; s++)
        {
            using var k = Neu(s + 40, 8, out var x); for (int i = 0; i < 6; i++) k.RechneTag(); var wer = x.Da.First(l => l.Nummer != x.Leiter); typeof(Expedition).GetMethod("HaeltFuerTot", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.Invoke(x, new object[] { wer.Nummer }); Ist.Wahr(!(wer.Da), "sie rechnen nicht mehr mit ihm"); Ist.Wahr(x.Da.Any(l => l.M.Gemuet.Trauer > 0), "sie trauern"); int tag = x.TagNr;
            if (s % 2 == 0) { bool noch = (bool)typeof(Expedition).GetMethod("TrifftSieNoch", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.Invoke(x, new object[] { wer.Nummer, x.Heute })!; Ist.Wahr(noch && wer.Da && wer.Wo == 0, "er trifft sie noch"); Ist.Wahr(x.Leute.Any(l => !l.M.Lebt) || x.Da.All(l => l.M.Gemuet.Trauer == 0), "die Trauer ist vorbei"); da++; continue; }
            if (s == 5) k.Koerperregeln.Verletze(wer.M.Koerper, Zustandsart.Beinbruch, Stufe.SehrSchwer); int nr = wer.Nummer; k.BeendeExpedition(); if (k.AlleinHeim.FirstOrDefault(h => h.Nummer == nr) is not { } h) { Ist.Wahr(!(wer.M.Lebt && s != 5), "gesund geht er los"); nicht++; continue; }
            Ist.Wahr(h.Tage is null != wer.M.Lebt, "er kommt an oder stirbt"); if (h.Tage is { } t) { heim++; Ist.Wahr(t is >= 1 and <= 15, "bis ins Dorf " + t); } string text = JsonSerializer.Serialize(k.Speicherstand()); using var b = KletterHilfe.Neu(1); b.Uebernehme(JsonSerializer.Deserialize<Spielstand>(text)!); Ist.Wahr(b.AlleinHeim.SequenceEqual(k.AlleinHeim), "gespeichert");
        }
        Console.WriteLine($"       {da} trafen sie noch, {heim} kamen allein ins Dorf, {nicht} nicht mehr ins Lager"); Ist.Wahr(da == 3 && heim >= 2, "beides kommt vor");
    }

    /// <summary>Was in der Expedition geschieht und einen Satz hat, wird auch gemeldet. Zählt, wie oft je Expedition.</summary>
    [Pruefung]
    public static void Alles_aus_der_Liste_kommt_vor()
    {
        var n = new SortedDictionary<string, int>(StringComparer.Ordinal); int laeufe = 0; void Zaehle(Expedition e) { laeufe++; foreach (var x in e.Ereignisse) n[x.Kennung[5..]] = n.GetValueOrDefault(x.Kennung[5..]) + 1; }
        for (int nr = 1; nr <= 30; nr++)
        {
            var e = ExpeditionTests.Neu(nr, 12, nr % 3 == 0 ? 0 : 20, nr % 2 == 0 ? Wesen.Keines : Wesen.Waghalsig, gefahr: nr % 4 == 0 ? 8 : 1, spieler: nr % 2 == 0 ? 3 : -1); if (nr % 5 == 0) e.Funk = false; if (e.Leute.FirstOrDefault(x => x.M.Spieler) is { } ich) { foreach (var w in new[] { Tagwerk.Fernglas, Tagwerk.Reden, Tagwerk.StreitKlaeren, Tagwerk.KrankeVersorgen }) if (!ich.Dauerliste.Contains(w)) ich.Dauerliste.Add(w); }
            while (e.Stand == Expeditionsstand.Laeuft) { e.Tag(); if (e.TagNr == 30 && e.Leute.FirstOrDefault(x => x.M.Spieler) is { Da: true } i && e.Da.FirstOrDefault(x => x != i && !x.Hochtraeger) is { } o) { int v = Wie(e, "melden_ja") + Wie(e, "melden_nein"); e.MeldetSich(i.Nummer, o.Nummer); Ist.Gleich(v + 1, Wie(e, "melden_ja") + Wie(e, "melden_nein"), "eine Antwort"); e.MeldetSich(i.Nummer, o.Nummer); Ist.Gleich(v + 1, Wie(e, "melden_ja") + Wie(e, "melden_nein"), "dieselbe Frage bekommt keine neue"); } } Zaehle(e);
        }
        Console.WriteLine($"       je Expedition ({laeufe}): " + string.Join(", ", n.OrderByDescending(x => x.Value).Select(x => $"{x.Key} {(double)x.Value / laeufe:0.0#}")));
        foreach (string w in new[] { "plan_steht", "auftrag", "auftrag_erledigt", "funk_meldung", "zelt_eng", "zelt_freunde", "dank" }) Ist.Wahr(n.ContainsKey(w), "kommt vor: " + w);
    }

    /// <summary>Wer an drei Tagen einer Woche im selben Trupp war, denkt danach besser voneinander, einmal je Woche. Schwere Tage zählen je Anlass und Paar einmal, und beides steht im Spielstand (P94, P130).</summary>
    [Pruefung]
    public static void Zusammen_im_Trupp_und_schwere_Tage()
    {
        var z = new Zusammenhalt(); var tag = new DateOnly(1966, 7, 1); int n = 0; void F(int a, int b, Folgeart art, double mal) { Ist.Gleich(Folgeart.GutZusammengearbeitet, art, "Anlass"); n++; }
        for (int i = 0; i < 2; i++) z.ImTrupp(tag.AddDays(i), new[] { 1, 2, 3 }, F); Ist.Gleich(0, n, "zwei Tage reichen nicht"); var laden = new Zusammenhalt(); laden.Laden(JsonSerializer.Deserialize<System.Text.Json.Nodes.JsonObject>(JsonSerializer.Serialize(z.Speichern()))); z = laden;
        z.ImTrupp(tag.AddDays(3), new[] { 1, 2 }, F); Ist.Gleich(1, n, "am dritten Tag"); z.ImTrupp(tag.AddDays(4), new[] { 1, 2 }, F); z.ImTrupp(tag.AddDays(5), new[] { 2, 1 }, F); Ist.Gleich(1, n, "nur einmal je Woche"); for (int i = 7; i < 14; i++) z.ImTrupp(tag.AddDays(i), new[] { 1, 2 }, F); Ist.Gleich(2, n, "nächste Woche wieder");
        var (v, s, _) = ExpeditionTests.Bezregeln.Value.Werte(Folgeart.GutZusammengearbeitet); Ist.Gleich(4.0, v, "Vertrauen"); Ist.Gleich(5.0, s, "Sympathie"); var e = ExpeditionTests.Neu(2, 12, 20); int gut = 0, tage = 0; while (e.Stand == Expeditionsstand.Laeuft) { e.Tag(); tage++; gut += e.Folgen.Count(f => f.Art == Folgeart.GutZusammengearbeitet); }
        double vertrauen = e.Leute.Average(a => e.Leute.Where(b => b != a).Average(b => e.Beziehungen!.Vertrauen(a.Nummer, b.Nummer))); Console.WriteLine($"       in {tage} Tagen zählte es {gut} mal, bei {e.Leute.Count * (e.Leute.Count - 1) / 2} Paaren, Vertrauen danach im Schnitt {vertrauen:0}"); Ist.Wahr(gut > 0, "auf der Expedition kommt es vor");
    }

    /// <summary>Auch auf einer normalen Tour kann man zusammenwachsen oder sich zerstreiten, auf einer kurzen passiert meistens nichts (P94).</summary>
    [Pruefung("test")]
    public static void Schwere_Tage_auf_jeder_Tour()
    {
        int touren = 0, mit = 0, streit = 0, zusammen = 0, tage = 0; for (int s = 1; s <= 12; s++)
        {
            using var k = KletterHilfe.Neu(s); Ist.Wahr(k.Betrete(Ort.Eiger).Ok, "Gegend"); k.BaueWelt(1966, s); var r = k.Gelaende!.Route(Guggi)!; var tag = new DateOnly(1966, 7, 1); var leute = k.Zufallsteam(Guggi, 4, 1966, Vorlagenstufe.GuterAmateur).Select(kl => { k.Koerperregeln.BeginneTour(k.Koerper(kl.Nummer), k.Wuerfel, tag, 2300); return k.Mitglied(kl.Nummer, Ausstattung.Neueste(k.Welt!.Jahr, Teil.Seil, Teil.Steigeisen, Teil.Pickel, Teil.Eisgeraete, Teil.Helm, Teil.Felssicherung, "biwaksack", "schlafsack"), 6); }).ToArray(); foreach (var l in leute) l.Rationen = 3;
            var auf = Weg.Auf(k.Gelaende, r, k.Unterwegs.Regeln, false, k.Welt!.Jahr.Steht); var t = k.NeueTour(new Tourverlauf { Gegend = k.Welt.Gelaende.Ordner, Beginn = tag, BeginnUhr = 4, Ausgangspunkt = auf.Stellen[0].FeldVon }); var g = new Berggruppe { Auf = auf, Ab = Weg.Auf(k.Gelaende, r, k.Unterwegs.Regeln, true, k.Welt.Jahr.Steht), Beginn = tag.ToDateTime(new TimeOnly(4, 0)) }; g.Leute.AddRange(leute); t.Beginne(g); t.Spielweise = Spielweise.Ueberspringen; if (s % 2 == 0) k.Koerperregeln.Verletze(leute[1].Koerper, Zustandsart.Beinbruch, Stufe.Schwer); int n = 0; while (!t.Fertig) { t.Laufe(200); Ist.Wahr(++n < 100, "hört auf"); }
            touren++; int a = t.Ereignisse.Count(e => e.Kennung == "berg.streit"); streit += a; bool anders = leute.Any(x => leute.Any(y => x != y && k.Beziehungen.Vertrauen(x.Nummer, y.Nummer) != 50)); if (anders) mit++; if (anders && a == 0) zusammen++; tage += DateOnly.FromDateTime(t.Gruppen.Max(q => q.Jetzt)).DayNumber - tag.DayNumber + 1;
            string text = JsonSerializer.Serialize(k.Speicherstand()); using var b = KletterHilfe.Neu(1); b.Uebernehme(JsonSerializer.Deserialize<Spielstand>(text)!); Ist.Gleich(text, JsonSerializer.Serialize(b.Speicherstand()), "geladen und wieder gespeichert ist dasselbe");
        }
        Console.WriteLine($"       {touren} Touren, zusammen {tage} Tage: auf {mit} änderte sich etwas zwischen den Leuten, {streit} mal Streit, auf {zusammen} nur zum Guten"); Ist.Wahr(mit > 0, "es kommt vor");
    }

    /// <summary>Was selten vorkommt, einzeln herbeigeführt: Der Arzt fällt aus, der Beobachter warnt über Funk, ein Versprechen zählt nicht mehr, und das Lager liegt unter Schnee (P118, P234, P243).</summary>
    [Pruefung("test")]
    public static void Seltenes_wird_auch_gemeldet()
    {
        var e = ExpeditionTests.Neu(3, 12, 20, gefahr: 4); while (e.TagNr < 6) e.Tag(); var arzt = e.Da.First(x => x.Nummer != e.Leiter); e.ArztNummer = arzt.Nummer; typeof(Expeditionsteilnehmer).GetProperty(nameof(Expeditionsteilnehmer.Heim))!.SetValue(arzt, true); e.Tag(); Ist.Gleich(1, Wie(e, "posten_frei"), "der Posten ist frei"); Ist.Wahr(e.ArztNummer is int nach && nach != arzt.Nummer && e.Von(nach).Da, "und der Nächstbeste rückt nach");
        var v = ExpeditionTests.Neu(5, 12, 20, spieler: 1); while (v.NaechstesLager <= v.Letztes && v.Stand == Expeditionsstand.Laeuft) v.Tag(); var opfer = v.Da.Where(x => x.Nummer != v.Leiter && !x.Hochtraeger && !x.WarOben && Koerperregeln.Schlimmste(x.M.Koerper) == Stufe.Keine).MaxBy(x => x.M.Koerper.Obergrenze)!; typeof(Koerper).GetProperty("Obergrenze")!.SetValue(opfer.M.Koerper, 100.0); typeof(Expeditionsteilnehmer).GetProperty(nameof(Expeditionsteilnehmer.Versprochen))!.SetValue(opfer, true); double vor = v.Beziehungen!.Vertrauen(opfer.Nummer, v.Leiter); var team = v.Da.Where(x => !x.Hochtraeger && x != opfer).Take(2).Select(x => x.Nummer).ToArray();
        Ist.Wahr(v.SchickeZumGipfel(team), "das Team geht"); Ist.Gleich(1, Wie(v, "versprechen_gebrochen"), "ein Versprechen ist gebrochen"); Ist.Wahr(v.Beziehungen.Vertrauen(opfer.Nummer, v.Leiter) < vor, "das trägt er dem Leiter nach"); v.SchickeZumGipfel(team); Ist.Gleich(1, Wie(v, "versprechen_gebrochen"), "aber nur einmal");
        using var k = Neu(2, 12, out var x, 3); x.Funk = true; int gewarnt = 0, verschneit = 0, tage = 0; for (int i = 0; i < 30 && x.Stand == Expeditionsstand.Laeuft; i++)
        {
            foreach (var l in k.Lagerbuch.Alle) if (l.Besitzer == Expeditionskarte.Besitzer && x.Da.All(m => x.Lager[m.Wo].Feld != l.Feld)) typeof(Kern.Lager).GetProperty("SchneeCm")!.SetValue(l, 90.0);
            k.RechneTag(x.Vorschlag().Select(a => x.Von(a.Wer).M.Spieler && a.Von == 0 ? new Tagesauftrag(a.Wer, Tagwerk.Fernglas, 0, 0, Frei: true) : a).ToArray()); tage++;
        }
        gewarnt = Wie(x, "warnung_funk"); verschneit = Wie(x, "lager_verschneit"); Console.WriteLine($"       in {tage} Tagen {gewarnt} mal über Funk gewarnt, {verschneit} mal ein Lager unter Schnee, Depot gefunden {Wie(x, "depot_gefunden")}, zu erzählen gab es {Wie(x, "erzaehlt_vom_berg")} mal etwas"); Ist.Wahr(verschneit > 0, "Lager unter Schnee");
    }
}
