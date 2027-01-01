using MountainMaster.Kern;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Notfall;
using MountainMaster.Kern.Welt;
using MountainMaster.Tests.Bewegung;
using MountainMaster.Tests.Entscheiden;
using MountainMaster.Tests.Welt;

namespace MountainMaster.Tests.Notfall;

/// <summary>S4.4: ganze Touren, auf denen etwas passiert ist. Keine endet mehr mit "braucht Hilfe".</summary>
public static class NotfalltourTests
{
    internal const string Nordwand = "ROUTE_EIGER_NORTH_FACE_HECKMAIR_ROUTE_1938_ROUTE", Westflanke = "MM_NEU_EIGER_ABSTIEG";
    internal sealed record Lage(Spielkern Kern, Bergtour Tour, Berggruppe Gruppe) : IDisposable { public Gelaende G => Kern.Gelaende!; public void Dispose() => Kern.Dispose(); public int Hat(string k) => Tour.Ereignisse.Count(e => e.Kennung == k) + Tour.Notmeldungen.Count(e => e.Schluessel == k); }

    /// <summary>Eine Gruppe am Eiger, die schon ein Stück oben ist. Danach kann man jemandem etwas zustoßen lassen.</summary>
    /// <param name="stelle">Anteil des Wegs, 0 bis 1.</param>
    internal static Lage Eiger(long saat, int leute, int jahr = 1966, string auf = Westflanke, double stelle = .5, int koennen = 7, Spielweise weise = Spielweise.Ueberspringen, bool schoen = true, Naehe naehe = Naehe.Team, bool funk = false, bool zelt = false)
    {
        var k = KletterHilfe.Neu(saat); Ist.Wahr(k.Betrete(Ort.Eiger).Ok, "Gegend"); k.BaueWelt(jahr, saat); var g = k.Gelaende!; var tag = new DateTime(jahr, 7, 5).AddDays(saat % 30); while (schoen && !Enumerable.Range(0, 3).All(i => Wetter.GuterTag(k.Welt!.Wetter.Tag(k.Welt.Zone, 3900, DateOnly.FromDateTime(tag.AddDays(i)))))) tag = tag.AddDays(1);
        var weg = auf == Westflanke ? Weg.Ueber(g, g.Route(auf)!.Felder[0] is var a && g.Z[a] > g.Z[g.Route(auf)!.Felder[^1]] ? g.Route(auf)!.Felder.Reverse().ToArray() : g.Route(auf)!.Felder, k.Unterwegs.Regeln, k.Welt!.Jahr.Steht, auf) : Weg.Auf(g, g.Route(auf)!, k.Unterwegs.Regeln, false, k.Welt!.Jahr.Steht);
        var t = k.NeueTour(new Tourverlauf { Gegend = Ort.Eiger, Beginn = DateOnly.FromDateTime(tag), BeginnUhr = 5, Ausgangspunkt = weg.Stellen[0].FeldVon }); t.Spielweise = weise;
        var gr = new Berggruppe { Auf = weg, Ab = weg.Zurueck(), Beginn = tag.AddHours(5), Funk = funk, Zelt = zelt };
        for (int i = 0; i < leute; i++)
        {
            var p = k.NeuerKletterer(new Vorlage(Schwerpunkt.EisMixed, (Vorlagenstufe)koennen), jahr).Fertig(k.Kartei, k.Wuerfel); p.Eigenschaften.Clear(); var m = k.Mitglied(p.Nummer, Ausstattung.Neueste(k.Welt.Jahr, Teil.Seil, Teil.Steigeisen, Teil.Pickel, Teil.Eisgeraete, Teil.Helm, Teil.Felssicherung, "biwaksack", "schlafsack"), 7.5);
            gr.Leute.Add(new Mitglied(m.Geher, Wesen.Keines) { Karte = m.Karte, Blick = m.Blick, Ziel = Zielgewicht.Normal, Rationen = 4, Spieler = i == 0 && weise != Spielweise.Ueberspringen, Steht = _ => naehe });
        }
        t.Beginne(gr); int bis = (int)(stelle * gr.Auf.Stellen.Count); while (gr.Stelle < bis && !gr.Abwaerts && (t.Frage is { } f ? Antwort(f) : t.Schritt() || t.Frage is not null)) { } t.Ereignisse.Clear(); return new(k, t, gr);
        bool Antwort(Spielerfrage f) { t.Antworte(f.Rat.Nr); return true; }
    }
    internal static void Bricht(Lage l, int wer, Stufe s = Stufe.Schwer, Zustandsart art = Zustandsart.Beinbruch) => l.Kern.Koerperregeln.Verletze(l.Gruppe.Leute[wer].Koerper, art, s);
    internal static void Laufe(Lage l, int hoechstens = 6000) { int n = 0; while (l.Tour.Schritt()) Ist.Wahr(++n < hoechstens, "hört nicht auf: " + string.Join(", ", l.Tour.Gruppen.Select(g => $"{g.Stand} {g.Jetzt:dd.MM. HH:mm} Stelle {g.Stelle} Not {g.Not?.Art} {g.Not?.Unterwegs}"))); }
    internal static string Kurz(Lage l) => string.Join(" | ", l.Tour.Gruppen.Select(g => $"{g.Stand} {(g.Jetzt - l.Gruppe.Beginn).TotalHours:0} h, {string.Join("", g.Leute.Select(m => m.Lebt ? "o" : "x"))}")) + " :: " + string.Join(" ", l.Tour.Ereignisse.Where(e => e.Art.Gruppe == Ereignisgruppe.Not || e.Kennung is "berg.umkehr" or "berg.besser" or "berg.funk_stumm").Select(e => (T: e.Tag.DayNumber * 24 + e.Uhr, K: e.Kennung[5..])).Concat(l.Tour.Notmeldungen.Select(e => (T: e.Tag.DayNumber * 24 + e.Uhr, K: e.Schluessel[8..]))).OrderBy(e => e.T).Select(e => $"{e.T - (l.Gruppe.Beginn.Date - DateTime.MinValue).TotalHours:0}h:{e.K}"));

    /// <summary>Was in jedem Fall stimmen muss.</summary>
    private static void Stimmt(Lage l, string was)
    {
        foreach (var g in l.Tour.Gruppen) { Ist.Wahr(g.Stand is Gruppenstand.Unten or Gruppenstand.AlleTot or Gruppenstand.Gerettet, $"{was}: endet mit {g.Stand}"); Ist.Wahr(g.Stand != Gruppenstand.AlleTot || g.Leute.All(m => !m.Lebt), was + ": alle tot"); Ist.Wahr(g.Stand == Gruppenstand.AlleTot || g.Leute.Count == 0 || g.Lebende.Any(), was + ": einer lebt"); }
        Ist.Gleich(l.Tour.Gruppen.Sum(g => g.Leute.Count), l.Tour.Verlauf.Teilnehmer.Count, was + ": niemand geht verloren"); Ist.Wahr(l.Tour.Verlauf.Fertig, was + ": das Ende steht im Verlauf"); foreach (var m in l.Tour.Gruppen.SelectMany(g => g.Leute)) if (!m.Lebt) Ist.Wahr(l.Kern.Verschollene.Alle.Any(t => t.Nummer == m.Nummer), was + ": jeder Tote ist erfasst");
        foreach (var e in l.Kern.Einsaetze) Ist.Wahr(e.KostenM >= 10000 && e.Fluege >= 0, was + ": ein Einsatz kostet");
    }

    [Pruefung("test")]
    public static void Keine_Tour_endet_mehr_mit_braucht_Hilfe()
    {
        int gerettet = 0, tot = 0, n = 0, getragen = 0, geholt = 0; var uhr = System.Diagnostics.Stopwatch.StartNew(); double laengste = 0;
        foreach (var (region, jahr) in new[] { ("Alpen", 1966), ("Alpen", 1985), ("Tibet", 1966), ("Pakistan", 1985) }) foreach (int leute in new[] { 1, 2, 4, 7 }) foreach (var (auf, st, art) in new[] { (Westflanke, .5, Stufe.Schwer), (Westflanke, .3, Stufe.SehrSchwer), (Nordwand, .4, Stufe.SehrSchwer) })
        {
            using var l = Eiger(leute * 7 + 1, leute, jahr, auf, st, auf == Nordwand ? 8 : 7); l.Tour.Rettung = new Notfalldienst(l.Kern.Notfallregeln, l.Kern.Notfallregeln.Dienst(region, jahr)) { Bezahlt = l.Kern.Einsaetze.Add, Bleibt = l.Kern.Verschollene.Dazu }; if (l.Gruppe.Abwaerts || l.Tour.Fertig) continue;
            Bricht(l, leute - 1, art); long g = Dateizugriff.Gelesen + Dateizugriff.Geschrieben; double ab = uhr.Elapsed.TotalSeconds; Laufe(l); laengste = Math.Max(laengste, uhr.Elapsed.TotalSeconds - ab); Ist.Gleich(g, Dateizugriff.Gelesen + Dateizugriff.Geschrieben, "keine Datei"); Stimmt(l, $"{region} {jahr} zu {leute}"); n++; if (l.Gruppe.Leute.Concat(l.Tour.Gruppen.SelectMany(x => x.Leute)).All(m => m.Lebt)) gerettet++; else tot++; getragen += l.Hat("berg.wird_getragen") > 0 ? 1 : 0; geholt += l.Hat("notfall.abgeholt") > 0 ? 1 : 0;
            if (region == "Tibet") Ist.Wahr(l.Kern.Einsaetze.Count == 0 && l.Hat("berg.rettung_da") == 0, "in Tibet kommt niemand");
        }
        Console.WriteLine($"       {n} Notfälle, {gerettet} ohne Tote, {tot} mit Toten, {getragen} selbst getragen, {geholt} mit dem Hubschrauber geholt, der längste rechnete {laengste:0.0} s"); Ist.Wahr(n > 30 && gerettet > n / 3 && tot > 3 && getragen > 3 && geholt > 3, "alles kommt vor");
    }

    [Pruefung("test")]
    public static void Wer_Hilfe_holt_und_wer_dann_kommt()
    {
        // 1966 steigt die Bergrettung hinauf, 1985 holt ihn der Hubschrauber am Seil (P151)
        using (var l = Eiger(1973, 2, 1966)) { Bricht(l, 1, Stufe.SehrSchwer); Laufe(l); Ist.Wahr(l.Hat("notfall.holt_hilfe") == 1 && l.Hat("berg.hilfe_gerufen") == 1 && l.Hat("berg.rettung_da") == 1 && l.Hat("berg.gerettet") == 1, "1966: " + Kurz(l)); Ist.Gleich(0, l.Hat("notfall.abgeholt"), "1963 bis 1969 fliegt keiner am Seil"); Ist.Wahr(l.Tour.Gruppen.SelectMany(g => g.Leute).All(m => m.Lebt), "beide leben"); Ist.Wahr(l.Kern.Einsaetze is [{ Fluege: 0, KostenM: 10000, Gerettet: true }], "10.000 M ohne Flug"); Ist.Wahr(l.Tour.Verlauf.Vorfaelle.Any(v => v.Art == Vorfallart.Gerettet), "steht im Verlauf"); int a = l.Tour.Gruppen.SelectMany(g => g.Leute).First(m => Koerperregeln.Schlimmste(m.Koerper) >= Stufe.Schwer).Nummer, b = l.Tour.Verlauf.Teilnehmer.First(t => t.Kletterer != a).Kletterer; Ist.Wahr(l.Kern.Beziehungen.Vertrauen(a, b) > 70, "er hat mich gerettet"); }
        using (var l = Eiger(1990, 2, 1985)) { Bricht(l, 1, Stufe.SehrSchwer); Laufe(l); Ist.Wahr(l.Hat("notfall.abgeholt") == 1 && l.Tour.Gruppen.Any(g => g.Stand == Gruppenstand.Gerettet), "1985: " + Kurz(l)); Ist.Wahr(l.Kern.Einsaetze is [{ Fluege: 1, KostenM: 10850 }], "ein Flug zu 850 M"); }
        // Funk geht sofort, wenn ihn jemand hört. Sonst bleibt er stumm
        using (var l = Eiger(1990, 3, 1985, funk: true)) { l.Tour.Rettung!.Andere.Add(new Station()); Bricht(l, 1, Stufe.SehrSchwer); Laufe(l); Ist.Wahr(l.Hat("notfall.holt_hilfe") == 0 && l.Hat("berg.hilfe_gerufen") == 1 && l.Tour.Gruppen.Any(g => g.Stand == Gruppenstand.Gerettet), "mit Funk: " + Kurz(l)); }
        // Genug Leute bringen ihn selbst hinunter
        using (var l = Eiger(30, 8, 1966, Westflanke, .4)) { Ist.Gleich(8, l.Gruppe.Lebende.Count(), "alle leben noch"); Bricht(l, 1, Stufe.SehrSchwer); Laufe(l); Ist.Wahr(l.Hat("berg.wird_getragen") >= 1 && l.Hat("berg.gerettet") == 1 && l.Kern.Einsaetze.Count == 0, "zu acht: " + Kurz(l)); }
    }
    private sealed class Station : INotfallhelfer { public bool HatFunk => true; public IEnumerable<Nothelfer> Helfer(Bergtour tour, Berggruppe g, DateTime jetzt) => Array.Empty<Nothelfer>(); public Mitglied? Finde(int nummer) => null; }

    [Pruefung("test")]
    public static void Andere_Teams_kommen_ueber_die_Schnittstelle()
    {
        // So wie es S4d macht: Ein Team im Tal hört davon und geht los. Aufopfernde gehen auch für Fremde, Egoisten nur, wenn es für sie kaum gefährlich ist
        // In der Nordwand, denn die Westflanke ist seit der neuen Karte so leicht, dass auch Egoisten gehen
        int gute = 0, egoisten = 0, n = 0; for (int s = 0; s < 14; s++) foreach (bool gut in new[] { true, false })
        {
            var wesen = gut ? Wesen.Aufopfernd | Wesen.Mitfuehlend : Wesen.Egoistisch | Wesen.Gefuehlskalt; using var l = Eiger(1973 + s, 2, 1966, Nordwand, .3); var team = new Team(l, wesen, 8); l.Tour.Rettung = new Notfalldienst(l.Kern.Notfallregeln, l.Kern.Notfallregeln.Dienst("Tibet", 1966)) { Bleibt = l.Kern.Verschollene.Dazu }; l.Tour.Rettung.Andere.Add(team); if (l.Gruppe.Abwaerts || l.Tour.Fertig || l.Gruppe.Lebende.Count() < 2) continue; Bricht(l, 1, Stufe.SehrSchwer); Laufe(l); Stimmt(l, "anderes Team"); bool da = l.Hat("notfall.helfer_da") > 0; if (gut) n++;
            if (da && gut) gute++; else if (da) egoisten++; if (da && gut && s == 0) Ist.Wahr(l.Hat("berg.gerettet") == 1, "sie bringen ihn hinunter: " + Kurz(l));
        }
        Console.WriteLine($"       bei {n} Unfällen kamen {gute} Mal die Aufopfernden und {egoisten} Mal die Egoisten"); Ist.Wahr(gute > egoisten && gute * 2 >= n, "Aufopfernde kommen, Egoisten seltener");
    }
    private sealed class Team : INotfallhelfer
    {
        private readonly Mitglied[] _wer; public Team(Lage l, Wesen w, int zahl) { _wer = Enumerable.Range(0, zahl).Select(_ => { var p = l.Kern.NeuerKletterer(new Vorlage(Schwerpunkt.EisMixed, (Vorlagenstufe)8), 1966).Fertig(l.Kern.Kartei, l.Kern.Wuerfel); p.Eigenschaften.Clear(); var m = l.Kern.Mitglied(p.Nummer, Ausstattung.Neueste(l.Kern.Welt!.Jahr, Teil.Seil, Teil.Steigeisen, Teil.Pickel, Teil.Eisgeraete, Teil.Helm, Teil.Felssicherung, "biwaksack", "schlafsack"), 7.5); return new Mitglied(m.Geher, w) { Karte = m.Karte, Blick = m.Blick, Rationen = 5, Steht = _ => Naehe.Fremder }; }).ToArray(); }
        public bool HatFunk => false; public IEnumerable<Nothelfer> Helfer(Bergtour tour, Berggruppe g, DateTime jetzt) { yield return new(_wer, jetzt.AddHours(5)); } public Mitglied? Finde(int nummer) => _wer.FirstOrDefault(m => m.Nummer == nummer);
    }

    [Pruefung("test")]
    public static void Vermisst_gesucht_gefunden_oder_verschwunden()
    {
        // Allein mit gebrochenem Bein: Einen Tag nach der Verabredung wird er vermisst, dann sucht ihn die Rettung (P178)
        using (var l = Eiger(3, 1, 1985)) { Bricht(l, 0); Laufe(l); var ab = l.Tour.Ereignisse.First(e => e.Kennung == "berg.vermisst"); double tage = (ab.Tag.ToDateTime(TimeOnly.MinValue) - l.Tour.Verabredet(l.Gruppe).Date).TotalDays; Ist.Wahr(tage is >= .9 and <= 1.1, $"einen Tag nach der Verabredung, {tage:0.0}"); Ist.Wahr(l.Hat("notfall.rettung_sucht") == 1 && l.Hat("notfall.rettung_findet_lebend") == 1 && l.Gruppe.Stand is Gruppenstand.Gerettet or Gruppenstand.Unten, Kurz(l)); }
        // Wo niemand sucht, stirbt er allein, und keiner weiß, was war
        using (var l = Eiger(3, 1, 1985))
        {
            l.Tour.Rettung = new Notfalldienst(l.Kern.Notfallregeln, l.Kern.Notfallregeln.Dienst("Tibet", 1985)) { Bleibt = l.Kern.Verschollene.Dazu }; Bricht(l, 0, Stufe.SehrSchwer); Laufe(l); Ist.Gleich(Gruppenstand.AlleTot, l.Gruppe.Stand, "allein"); var t = l.Kern.Verschollene.Alle.Single(); Ist.Wahr(!t.Bekannt && t.Todesart == "notfall.tod_verschwunden" && !t.Geborgen, "verschwunden"); Ist.Wahr(t.HoechsterPunkt < t.HoechsterWirklichM && t.ZuletztFeld == l.Tour.Verlauf.Ausgangspunkt, "zuletzt gesehen beim Aufbruch"); Ist.Wahr(l.Tour.Verlauf.Vorfaelle.Any(v => v.Art == Vorfallart.Vermisst), "steht im Verlauf"); Ist.Gleich(1, l.Hat("notfall.verschwunden"), "gemeldet");
            Ist.Gleich(1, l.Hat("notfall.fuer_tot_gehalten"), "gesucht hat keiner"); Ist.Gleich(0, l.Tour.TotGeglaubt.Count(), "er lebt nicht mehr");
            // Jahre später geht jemand dort vorbei. Bei guter Sicht findet man ihn in der Hälfte der Fälle
            string text = System.Text.Json.JsonSerializer.Serialize(l.Kern.Speicherstand()); Ist.Wahr(text.Contains("\"notfall\""), "steht im Spielstand"); var g = l.G; var regeln = l.Kern.Notfallregeln.Verschollen; int da = 0; for (int i = 0; i < 2000; i++) da += l.Kern.Verschollene.Vorbei(regeln, g, new[] { t.Feld }, 1000 + i, new DateOnly(1987, 7, 1), false, _ => false).Count; double soll = regeln.SiehtIhn(Math.Sqrt(g.Flaeche[t.Feld]) / 4, false); BewegungHilfe.Nahe(soll, da / 2000.0, .04, "auf demselben Feld");
            Ist.Gleich(0, l.Kern.Verschollene.Vorbei(regeln, g, new[] { t.Feld }, 1, new DateOnly(1987, 7, 1), false, _ => true).Count, "unter Neuschnee findet ihn keiner"); Ist.Gleich(0, l.Kern.Verschollene.Vorbei(regeln, g, new[] { g.Route(Westflanke)!.Felder[^1] == t.Feld ? 0 : g.Route(Westflanke)!.Felder[^1] }, 1, new DateOnly(1987, 7, 1), false, _ => false).Count, "weit weg auch nicht");
            using var b = KletterHilfe.Neu(1); b.Uebernehme(System.Text.Json.JsonSerializer.Deserialize<Spielstand>(text)!); Ist.Wahr(b.Verschollene.Alle.Single() is { Bekannt: false } z && z.Nummer == t.Nummer && z.Feld == t.Feld, "nach dem Laden noch da");
        }
    }

    /// <summary>Alle hielten ihn für tot, und dann kommt er doch noch herunter (P192, P318).</summary>
    [Pruefung("test")]
    public static void Fuer_tot_gehalten_und_zurueck()
    {
        // Er liegt mit gebrochenem Bein und viel Essen im Zelt. Nach zwei Wochen gibt ihn jeder auf, dann hört doch noch jemand seinen Funkspruch
        // Nach so langer Zeit überlebt es nicht jeder, darum mehrere Versuche
        bool geholt = false; string wie = ""; foreach (int saat in new[] { 1, 2, 3, 4, 5, 6 })
        {
            using var l = Eiger(saat, 1, 1985, stelle: .1, zelt: true); void Dienst(string region) => l.Tour.Rettung = new Notfalldienst(l.Kern.Notfallregeln, l.Kern.Notfallregeln.Dienst(region, 1985)) { Bleibt = l.Kern.Verschollene.Dazu }; Dienst("Tibet"); l.Tour.Rettung!.Andere.Add(new Station()); Bricht(l, 0); l.Gruppe.Leute[0].Rationen = 40; int n = 0; while (l.Gruppe.Suche?.Aufgegeben is null && l.Tour.Schritt() && ++n < 3000) { }
            wie += Kurz(l) + "\n"; if (l.Gruppe.Suche?.Aufgegeben is null || !l.Gruppe.Leute[0].Lebt) continue; Ist.Wahr(l.Tour.TotGeglaubt.Any(), "alle halten ihn für tot"); Dienst("Alpen"); l.Tour.Rettung!.Andere.Add(new Station()); l.Gruppe.Funk = true; Laufe(l); if (!l.Gruppe.Leute[0].Lebt) continue; geholt = true; Ist.Wahr(l.Gruppe.Stand == Gruppenstand.Gerettet && l.Hat("berg.todgeglaubter_zurueck") == 1 && l.Tour.TotGeglaubt.Single() == l.Gruppe.Leute[0].Nummer, "wieder da: " + Kurz(l)); break;
        }
        Ist.Wahr(geholt, "einer kommt zurück: " + wie);
        // Und vom leeren Lager geht es allein ins erste Dorf (P192)
        using var h = Eiger(4, 1, 1985); int? tage = h.Kern.GehtAlleinHeim(h.Gruppe.Leute[0].Nummer, "Mount Everest", 1, new DateOnly(1985, 7, 10), 2300, 1000); Ist.Wahr(tage is 3, $"drei Gehtage, gesund ein Drittel schneller: {tage}");
    }

    [Pruefung("test")]
    public static void Der_Spieler_entscheidet_selbst_wie_er_hilft()
    {
        var ende = new Dictionary<Nothandlung, string>(); foreach (var will in new[] { Nothandlung.HilfeHolen, Nothandlung.Dableiben })
        {
            using var l = Eiger(1990, 2, 1985, weise: Spielweise.Selbst); if (l.Tour.Frage is { } vorher) l.Tour.Antworte(vorher.Rat.Nr); Bricht(l, 1, Stufe.SehrSchwer); int fragen = 0, n = 0;
            while (!l.Tour.Fertig && n++ < 4000) { l.Tour.Schritt(); if (l.Tour.Frage is { } f) l.Tour.Antworte(f.Rat.Nr); if (l.Tour.Notfrage is { } q) { fragen++; Ist.Wahr(q.Wer.Spieler && !ReferenceEquals(q.Opfer, q.Wer) && q.Rat >= 0 && q.Rat < q.Moeglich.Count, "die Frage stimmt"); Ist.Wahr(!l.Tour.Schritt(), "bis zur Antwort steht alles"); foreach (var m in q.Moeglich) Ist.Wahr(Notfalltexte.Schluessel(m.Was).StartsWith("notfall."), "Text"); int i = q.Moeglich.ToList().FindIndex(m => m.Was == will); l.Tour.AntworteNotfall(i < 0 ? q.Rat : i); } }
            Ist.Wahr(l.Tour.Fertig, "geht zu Ende"); Ist.Wahr(fragen >= 1, "er wird gefragt"); Stimmt(l, will.ToString()); Ist.Gleich(will == Nothandlung.HilfeHolen, l.Hat("notfall.holt_hilfe") > 0, will + ": " + Kurz(l)); ende[will] = Kurz(l);
        }
        Ist.Wahr(ende[Nothandlung.HilfeHolen] != ende[Nothandlung.Dableiben], "seine Wahl ändert etwas");
    }

    [Pruefung("test")]
    public static void Mitten_im_Notfall_gespeichert_geht_es_genauso_weiter()
    {
        foreach (var (leute, schritte) in new[] { (1, 20), (2, 6), (4, 5), (8, 6) })
        {
            using var l = Eiger(leute + 40, leute, 1985); Bricht(l, leute - 1, Stufe.SehrSchwer); for (int i = 0; i < schritte; i++) l.Tour.Schritt(); Ist.Wahr(l.Tour.Gruppen.Any(g => g.Not is not null), "mitten im Notfall"); string text = System.Text.Json.JsonSerializer.Serialize(l.Kern.Speicherstand()); Spielkern Neu() { var b = KletterHilfe.Neu(1); b.Uebernehme(System.Text.Json.JsonSerializer.Deserialize<Spielstand>(text)!); return b; }
            using var a = Neu(); Ist.Gleich(text, System.Text.Json.JsonSerializer.Serialize(a.Speicherstand()), "geladen und wieder gespeichert ist dasselbe"); using var b = Neu(); string Weiter(Spielkern k) { int n = 0; while (k.Bergtour!.Schritt()) Ist.Wahr(++n < 6000, "hört auf"); return System.Text.Json.JsonSerializer.Serialize(k.Speicherstand()); } Ist.Gleich(Weiter(a), Weiter(b), "beide gehen gleich weiter"); Ist.Wahr(a.Bergtour!.Fertig, "fertig");
        }
    }

    [Pruefung("test")]
    public static void Begleiten_und_Tote_mitnehmen()
    {
        // Schwer verletzt am Handgelenk: Er kann gehen, muss aber hinunter. Einer oder zwei gehen mit, der Rest entscheidet neu (P72)
        using (var l = Eiger(33, 5, 1985, Westflanke, .3)) { Bricht(l, 4, Stufe.Schwer, Zustandsart.Handgelenk); int vorher = l.Tour.Gruppen.Count; l.Tour.Schritt(); Ist.Wahr(l.Hat("berg.wird_begleitet") == 1, "wird begleitet: " + Kurz(l)); Ist.Gleich(vorher + 1, l.Tour.Gruppen.Count, "die Gruppe teilt sich"); var mit = l.Tour.Gruppen.First(g => g.Leute.Any(m => Koerperregeln.Schlimmste(m.Koerper) >= Stufe.Schwer)); Ist.Wahr(mit.Leute.Count is 2 or 3 && mit.Abwaerts, "einer oder zwei gehen mit hinunter"); Laufe(l); Stimmt(l, "begleitet"); }
        using (var l = Eiger(33, 2, 1985, Westflanke, .3)) { Bricht(l, 1, Stufe.Schwer, Zustandsart.Handgelenk); l.Tour.Schritt(); Ist.Wahr(l.Tour.Gruppen.Count == 1 && l.Gruppe.Abwaerts, "zu zweit gehen beide hinunter"); }
        // Ein Toter in einer großen Gruppe: Sie nehmen ihn mit, wenn es nicht gefährlicher ist als eine normale Tour. Zu dritt bleibt er liegen
        int mitgenommen = 0, liegt = 0; foreach (int leute in new[] { 3, 9 }) for (int i = 0; i < 3; i++) { using var l = Eiger(60 + i, leute, 1966, Westflanke, .3); l.Tour.Rettung = new Notfalldienst(l.Kern.Notfallregeln, l.Kern.Notfallregeln.Dienst("Tibet", 1966)) { Bleibt = l.Kern.Verschollene.Dazu }; l.Kern.Koerperregeln.Verunglueckt(l.Gruppe.Leute[1].Koerper, new Unfall(Unfallursache.Steinschlag, Unfallfolge.Tot, 0, false), l.Kern.Wuerfel); int nr = l.Gruppe.Leute[1].Nummer; Laufe(l); Stimmt(l, "Toter"); var t = l.Kern.Verschollene.Alle.First(x => x.Nummer == nr); Ist.Wahr(t.Bekannt || l.Tour.Gruppen.All(g => !g.Lebende.Any()), "sie waren dabei: " + Kurz(l)); if (!t.Bekannt) Console.WriteLine("       " + Kurz(l)); if (t.Geborgen) mitgenommen++; else liegt++; if (leute == 3) Ist.Wahr(!t.Geborgen, "zu zweit trägt ihn keiner"); }
        Console.WriteLine($"       mitgenommen {mitgenommen}, liegen geblieben {liegt}"); Ist.Wahr(mitgenommen >= 1, "neun Leute bringen ihn hinunter");
    }
}
