using System.Text.Json.Nodes;
using MountainMaster.Kern.AndereTeams;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern;

/// <summary>Was der Rechenkern über die anderen Teams am Berg hält (S4.6).</summary>
public sealed partial class Spielkern
{
    private Teamregeln? _teamregeln; private Datenbestand? _teamregelnAus; private Andrang? _andrang; private WeltAmBerg? _andrangWelt;
    public Teamregeln Teamregeln { get { var d = Daten ?? throw new InvalidOperationException("Der Kern ist noch nicht gestartet"); if (_teamregeln is null || !ReferenceEquals(d, _teamregelnAus)) (_teamregeln, _teamregelnAus) = (new Teamregeln(d), d); return _teamregeln; } }
    /// <summary>Wie viel hier los ist, in der Welt der laufenden Tour.</summary>
    public Andrang Andrang { get { var w = Welt ?? throw new InvalidOperationException("Erst eine Welt bauen"); if (_andrang is null || !ReferenceEquals(w, _andrangWelt)) (_andrang, _andrangWelt) = (new Andrang(Teamregeln, w, Wertregeln, Unterwegs.Regeln), w); return _andrang; } }
    /// <summary>Alle Teams am Berg, null solange der Spieler allein gerechnet wird.</summary>
    public Gemeinschaft? Gemeinschaft { get; private set; }
    private bool _hobby = true;

    // ---- Anfangen ---------------------------------------------------------------------------------------------------------------------------------------

    /// <summary>
    /// Ab jetzt sind auch andere am Berg. Läuft schon eine Tour, gehört sie dem Spieler. Danach geht es mit <see cref="Gemeinschaft.Schritt"/> weiter statt mit dem Schritt der eigenen Tour, und jeden Morgen kommt <see cref="NeuerTagAmBerg"/>.
    /// </summary>
    /// <param name="hobby">Sind Freizeitgruppen unterwegs?</param>
    public Gemeinschaft BeginneMitAnderen(DateOnly tag, bool hobby = true)
    {
        Gemeinschaft?.Schluss(); _hobby = hobby; var x = Gemeinschaft = NeueGemeinschaft(Wuerfel); x.Heute = tag;
        SpielerDazu(); if (hobby) Andrang.LegeSpuren(tag); NeuerTagAmBerg(tag); return x;
    }
    private Gemeinschaft NeueGemeinschaft(Zufall wurf) => new(Teamregeln, Vorausschau, Entscheidung, Leiterregeln, Erzaehlregeln, Expeditionsplaner.Hoehe, wurf) { Steingesagt = SteinGesagt, Umweg = Umweg, Namenloser = kunde => Namenlos(kunde).Nummer, FernDurch = FindenInDerFerne, Firmenberg = Firmenberg, Fort = Fort, KenntSich = Beziehungen.Kennt, Winter = tag => Wertregeln.IstWinter(tag, Welt!.Wetter.Zone(Welt.Zone).Breite) };
    /// <summary>Auch wer weit weg vom Spieler klettert, kann auf seiner Route einen Verschollenen finden (P308, FIX-15 B, Fund 12). Gewürfelt wird für sich, damit sich sonst nichts verschiebt.</summary>
    private void FindenInDerFerne(Team t, DateOnly tag)
    {
        var wurf = new Zufall($"fernfund|{t.Route}|{t.Nr}|{tag.DayNumber}"); foreach (var tot in Verschollene.FernVorbei(Notfallregeln.Verschollen, t.Route, tag.Year, wurf)) Notfall.Verschollene.Gefunden(Notfallregeln.Verschollen, tot, tag, wurf);
    }

    /// <summary>Beginnt oder endet die Tour des Spielers, etwa mit jeder Etappe einer Expedition, gilt ab da die neue.</summary>
    private void SpielerDazu()
    {
        var x = Gemeinschaft!; var t = Bergtour is { Gruppen.Count: > 0 } b ? b : null; if (!ReferenceEquals(x.Spieler?.Tour, t)) x.SetzeSpieler(t is null ? null : Spielerteam(t)); if (Expedition is { } e) { MitNachbarn(e); x.SetzeMeine(new Team { Nr = Gemeinschaft.MeineNr, Art = Teamart.Spieler, Expedition = e, Karte = _expeditionskarte, Linie = _expeditionslinie, Ziel = _expeditionslinie is { } meine ? ZielVon(meine) : "", Route = _expeditionslinie?.Route?.Id ?? "", Will = e.Rekord ? Zielart.AlsErster : Zielart.Hinauf, TageUebrig = Math.Max(1, e.TageUebrig) }); x.MerkeMeineSeile(); } else x.SetzeMeine(null);
    }
    /// <summary>Steht nebenan noch ein Basislager, kann man dort vorbeischauen. Beide erzählen, was sie über den Berg wissen, so viel jeder dem anderen gönnt (P119, P238).</summary>
    private void MitNachbarn(Expedition e)
    {
        e.AndereDa = _ => Gemeinschaft?.Nachbarn(e).Any() == true;
        e.BesucheAndere = (_, gast) =>
        {
            if (Gemeinschaft is not { } x || x.Nachbarn(e).FirstOrDefault() is not { } t) return false; var wirt = t.Sprecher(); var wann = e.Heute.ToDateTime(new TimeOnly(12, 0)); var ich = x.Teams.FirstOrDefault(o => ReferenceEquals(o.Expedition, e)); bool rivalen = ich is not null && x.SindKonkurrenten(ich, t);
            Erzaehle(wirt, gast.M, wann, rivalen, true); Erzaehle(gast.M, wirt, wann, rivalen, true); return true;
        };
    }
    /// <summary>
    /// Ein Schritt am Berg, der eigenen Tour oder eines anderen Teams, je nachdem, wessen Uhr am weitesten zurück ist. Falsch, wenn niemand mehr unterwegs ist, die Zeit um ist oder der Spieler gefragt wird. Um Mitternacht kommt der neue Tag von selbst.
    /// </summary>
    public bool SchrittAmBerg(DateTime? bis = null)
    {
        var x = Gemeinschaft ?? throw new InvalidOperationException("Es ist sonst niemand am Berg"); SpielerDazu(); if (WartetAufSpieler) return false; var morgen = x.Heute.AddDays(1).ToDateTime(TimeOnly.MinValue);
        if (x.Schritt(bis is { } b && b < morgen ? b : morgen)) return true; if (WartetAufSpieler || bis is { } c && c <= morgen || Bergtour is null or { Fertig: true } && bis is null) return false;
        NeuerTagAmBerg(x.Heute.AddDays(1)); return true;
    }
    private bool WartetAufSpieler => Bergtour is { } t && (t.Frage is not null || t.Notfrage is not null) || Gemeinschaft?.Frage is not null;
    private static Team Spielerteam(Bergtour t) => new() { Nr = 0, Art = Teamart.Spieler, Tour = t, Route = t.Gruppen[0].Auf.Route?.Id ?? t.Verlauf.Ziellinie ?? "", Ziel = t.Gruppen[0].Auf.Route?.Ziel ?? "" };
    /// <summary>Die Tour ist vorbei, und mit ihr alle, die es nur dafür gab.</summary>
    public void BeendeMitAnderen() { if (Gemeinschaft is not { } x) return; foreach (var t in x.Teams.ToArray()) if (t.Art == Teamart.Hobby) Fort(t); x.Schluss(); Gemeinschaft = null; }

    /// <summary>Die Freizeitgruppen dieses Tages.</summary>
    internal void HobbysKommen(DateOnly tag) { var x = Gemeinschaft!; foreach (var z in Andrang.Heute(tag, new Zufall($"{Welt!.Wetter.Saat}|andrang|{Wetter.TagNr(tag)}"))) if (Hobbygruppe(z.Route, tag) is { } t) x.Nimm(t); }

    /// <summary>Morgens: Wer fertig ist, geht heim, neue Hobbygruppen kommen, Firmen und Expeditionen machen ihren Tag.</summary>
    public void NeuerTagAmBerg(DateOnly tag)
    {
        var x = Gemeinschaft ?? throw new InvalidOperationException("Es ist sonst niemand am Berg"); x.Heute = tag; x.RaeumeAuf(); Welt!.Spuren.RaeumeAuf(tag, 0);
        if (_hobby) HobbysKommen(tag);
        if (_firmen) RichteHer(x, tag); if (Unterwegs.SeileBis(tag) > 0) Vorausschau.Vergiss(); x.Tag(tag);
    }

    // ---- Eine Gruppe zusammenstellen ------------------------------------------------------------------------------------------------------------------------

    /// <summary>Der Weg hinunter, für alle Teams und jede Linie derselbe (<see cref="Abstiegssuche"/>, FIX-13).</summary>
    private Weg Abstieg(Route r, Weg auf, bool seil = true) => Hinunter(auf, () => EigenHinunter(auf, () => Weg.Auf(Gelaende!, r, Unterwegs.Regeln, true, Welt!.Jahr.Steht)), seil);
    private Weg Hinunter(Weg auf, Func<Weg> eigen, bool seil = true)
    {
        var l = new List<int> { auf.Stellen[0].FeldVon }; foreach (var s in auf.Stellen) foreach (var x in s.Glieder) if (l[^1] != x.Feld) l.Add(x.Feld); return Abstiegssuche.Baue(Gelaende!, l, eigen, r => Welt!.Jahr.Kennt(r.Nr) || r.Id == auf.Route?.Id, Unterwegs.Regeln, Welt!.Jahr.Steht, seil);
    }

    /// <summary>Was sie mitnehmen, kommt aus der Packliste der Route (P140). Gemeinsame Sachen trägt der Reihe nach jeder eine, das Gewicht wird nach Kraft verteilt.</summary>
    private Berggruppe Gruppe(IReadOnlyList<int> leute, Weg auf, Weg ab, DateOnly tag, Zielgewicht ziel, bool frei, bool kenntWeg, DateTime? beginn = null, bool ohneSeil = false)
    {
        int n = leute.Count; var kl = leute.Select(i => Kartei[i]).ToArray(); var rechnung = Unterwegs.Rechnung; var liste = Lagerplaner.Packliste;
        Packergebnis Liste(bool leitern) => liste.Baue(Kern.Packliste.Felder(auf, rechnung, tag), Kern.Packliste.Felder(ab, rechnung, tag), kl.Select(k => (MitAlter(k, Faehigkeit.Fels, tag), MitAlter(k, Faehigkeit.Eis, tag))).ToArray(), tag.Year, n == 1 ? Stil.Allein : Stil.Alpinstil, frei, leitern: leitern);
        Ausstattung Traegt(Packergebnis p, int i) { var a = new Ausstattung(); foreach (var z in p.Zeilen) if (z.Modell is not null && i < z.Menge) a[z.Teil] = new Geraet(z.Modell) { Gekauft = tag.Year }; return a; }
        var p = Liste(false); BeginneTour(leute, auf.Stellen[0].FeldVon, tag);
        if (!frei && LeiternNoetig(p, auf)) p = Liste(true);
        double hoch = auf.Stellen.Max(s => Gelaende!.Z[s.FeldBis]), essen = Lagerregeln.RationKg; int tageEssen = Essen(kl, p, auf, ab, tag); var kann = kl.Select(k => Unterwegs.Regeln.KannTragen(Koerperregeln.MitAlter(k, Faehigkeit.Kraft, tag), hoch, Bewegungsregeln.Lastgelaende.Steil)).ToArray(); var last = liste.Verteile(p, tageEssen * n * essen, essen, kann, out _);
        // Hängen schon Seile am Weg, nehmen sie Steigklemmen mit, sonst nützen ihnen die Seile nichts
        var klemmen = !frei && auf.Stellen.Any(st => st.Klettern && Unterwegs.Fixseile.Liegt(st)) ? Welt!.Jahr.Neuestes(Teil.Steigklemmen) : null;
        var m = new Mitglied[n];
        for (int i = 0; i < n; i++)
        {
            var a = Traegt(p, i);
            if (klemmen is not null && !a.Hat(Teil.Steigklemmen)) a[Teil.Steigklemmen] = new Geraet(klemmen) { Gekauft = tag.Year };
            m[i] = Mitglied(leute[i], a, last[i]); m[i].Ziel = ziel; m[i].Rationen = tageEssen; if (kenntWeg) m[i].Geher.KenntWeg = true;
        }
        var g = new Berggruppe { Auf = auf, Ab = ab, Beginn = beginn ?? tag.ToDateTime(TimeOnly.MinValue).AddHours(Aufbruch(m, auf, tag, ohneSeil)), Frei = frei, Nachziehen = p[Teil.Nachzug] is not null, Ortsfuehrer = Fuehrerpflicht(tag) }; g.Leute.AddRange(m); g.PacktNochZelt = liste.Schlafzelt(n, tag.Year).Kg / n; return g;
    }
    /// <summary>Ohne den Schalter Frei gehören Trittleitern dazu, sobald am Weg Kletterfels liegt.</summary>
    internal bool LeiternNoetig(Packergebnis p, Weg auf) => p[Teil.Trittleitern] is null && Unterwegs.Rechnung.BrauchtHaken(auf);

    /// <summary>Für so viele Tage nehmen sie zu essen mit: hinauf und hinunter im Tempo des Langsamsten, geteilt durch einen Bergtag (EICHEN-B). Vorher galt der Weg hinauf eines Könners, und schwache Leute hatten am zweiten Tag nichts mehr zu essen und zu trinken.</summary>
    /// <summary>So viele Tage Essen packt jeder ein. Dieselbe Rechnung für den Spieler und für alle anderen (FIX-13, Fund 112).</summary>
    internal int Essen(Kletterer[] leute, Packergebnis p, Weg auf, Weg ab, DateOnly tag) => Math.Max(p.Naechte + 1, Essenstage(leute, auf, ab, tag));
    /// <summary>
    /// So viele Tage Essen braucht der Spieler: dasselbe wie jede andere Gruppe auf dieser Route, auch mit den Nächten, in denen sie sich anpassen. Gerechnet wird an einer Gruppe, die nie losgeht, mit eigenem Würfel.
    /// </summary>
    internal int EssenFuerSpieler(Kletterer[] leute, Packergebnis p, Weg auf, Weg ab, DateOnly tag, bool frei, int naechte)
    {
        // Die Nächte, die vor der Tour dastehen, und das Essen sind eine Rechnung (RED Prototyp 64). Wo die Kraft gar nicht reicht, zählt sie nur bis 30 und sagt nichts mehr über das Essen
        int gepackt = Math.Max(Essen(leute, p, auf, ab, tag), naechte < Bergtour.NaechteZaehltBis ? naechte + 1 : 0); if (auf.Stellen.Max(s => Gelaende!.Z[s.FeldBis]) < Bergtour.AnpassenAb) return gepackt;
        return Math.Max(gepackt, (int)Math.Ceiling(Probe(leute, auf, ab, tag, frei, (t, g) => t.Esstage(g))));
    }
    /// <summary>So viele Nächte rechnet diese Gruppe auf diesem Weg, genauso gerechnet wie später am Berg (FIX-13, Fund 75).</summary>
    internal int NaechteFuerSpieler(Kletterer[] leute, Weg auf, Weg ab, DateOnly tag, bool frei) => Probe(leute, auf, ab, tag, frei, (t, g) => t.Naechteplan(g));
    /// <summary>Dasselbe für die Gruppe, wie sie mit dem Gepackten losgeht. Gerechnet an einer Kopie, nichts beginnt (F75).</summary>
    internal int NaechteDerAufstellung(string saat, Func<Berggruppe> stelle, IReadOnlyCollection<int> wer) => NurGerechnet(saat, () => { var g = stelle(); return new Bergtour(Vorausschau, Entscheidung, Gemuetsregeln, Leiterregeln, new Tourverlauf { Gegend = Gelaende!.Ordner, Beginn = DateOnly.FromDateTime(g.Beginn), Ausgangspunkt = g.Auf.Stellen[0].FeldVon }, Wuerfel).Naechteplan(g); }, wer);
    /// <summary>Gehört für die Nächte auf dieser Route ein Zelt dazu? Dieselbe Frage wie bei allen anderen Gruppen (EICHEN-O Punkt 4).</summary>
    internal bool ZeltNoetig(Kletterer[] leute, Weg auf, Weg ab, DateOnly tag, bool frei) => Probe(leute, auf, ab, tag, frei, (t, g) => t.Zeltplan(g));
    /// <summary>Wird jemandem mit dem, was sie gepackt haben, in den Nächten auf der Route zu kalt?</summary>
    internal bool SchlafzeugFehlt(IReadOnlyList<Rucksack> packs, Weg auf, Weg ab, DateOnly tag, bool frei, bool zelt) => Probe(packs.Select(p => Kartei[p.Wer]).ToArray(), auf, ab, tag, frei, (t, g) =>
    {
        for (int i = 0; i < packs.Count; i++) { foreach (string teil in new[] { Kern.Packliste.Schlafsack, Kern.Packliste.Biwaksack, Kern.Packliste.Schlafplatz, Teil.Seil }) g.Leute[i].Geher.Ausstattung[teil] = packs[i].Ausstattung[teil]; g.Leute[i].Geher.LastKg = packs[i].Kg; }
        t.Zeltplan(g); g.ZeltDabei = zelt; return t.Nachtkaelte(g).Any(k => k.Kalt + k.Erfroren > 0);
    });
    /// <summary>Eine Gruppe nur zum Rechnen. Danach ist alles wieder wie vorher.</summary>
    private T Probe<T>(Kletterer[] leute, Weg auf, Weg ab, DateOnly tag, bool frei, Func<Bergtour, Berggruppe, T> was)
    {
        var (wurf, koerper) = (Wuerfel, _koerper.ToArray());
        try { Wuerfel = new Zufall(1); _koerper.Clear(); var g = Gruppe(leute.Select(k => k.Nummer).ToArray(), auf, ab, tag, Zielgewicht.Gross, frei, true); return was(new Bergtour(Vorausschau, Entscheidung, Gemuetsregeln, Leiterregeln, new Tourverlauf { Gegend = Gelaende!.Ordner, Beginn = tag, Ausgangspunkt = auf.Stellen[0].FeldVon }, Wuerfel), g); }
        finally { Wuerfel = wurf; _koerper.Clear(); foreach (var (n, k) in koerper) _koerper[n] = k; Vorausschau.Vergiss(); }
    }
    private int Essenstage(Kletterer[] leute, Weg auf, Weg ab, DateOnly tag) { double h = (auf.Stellen.Sum(s => s.Minuten) + ab.Stellen.Sum(s => s.Minuten)) / 60, langsam = leute.Max(k => 400 / (150 + 50 * Math.Max(1.0, MitAlter(k, Faehigkeit.Ausdauer, tag)))); double dauert = h * langsam, tage = dauert / Lagerplaner.Packliste.Bergtag; // Auf langen Touren legen sie die Reserve aus P68 drauf: knapp, normal oder mit Spielraum, je nachdem wie vorsichtig sie sind (EICHEN-L)
        if (dauert > Welt!.Vorhersage.LangeTour) tage *= 1 + (leute.Any(k => Wesenszuege.Von(k, Eigenschaften).Hat(Wesen.Vorsichtig)) ? .5 : leute.Any(k => Wesenszuege.Von(k, Eigenschaften).Hat(Wesen.Waghalsig)) ? .1 : .3); return (int)Math.Ceiling(tage - .1); }
    /// <summary>Wann sie losgehen, rechnet der, der am besten plant, wie bei jeder Gruppe (P177). Geht es sich an einem Tag nicht aus, gehen sie um sieben.</summary>
    /// <remarks>Gerechnet wird mit dem eigenen Tempo der Langsamsten, so wie sie die Strecke danach auch planen. Vorher galten die Minuten eines Musterkletterers aus der Karte, und am Mittellegigrat gingen alle um Mitternacht los und kletterten im Dunkeln (EICHEN-B).</remarks>
    private double Aufbruch(IReadOnlyList<Mitglied> leute, Weg auf, DateOnly tag, bool ohneSeil = false)
    {
        // Allein ohne Seil geht niemand im Dunkeln los, sondern wenn es dämmert (FIX-13, Fund 25)
        if (leute.Count == 1 && (ohneSeil || !leute[0].Geher.Ausstattung.Hat(Teil.Seil)) && auf.Stellen.Any(s => s.Klettern)) return Vorausschau.Hell(tag.ToDateTime(TimeOnly.MinValue)).Von.TimeOfDay.TotalHours;
        var p = leute.MaxBy(l => l.Wer[Faehigkeit.Fuehrung])!; var seil = leute.Count <= 3 ? leute : leute.OrderBy(l => l.Koerper.MitAlter(Faehigkeit.Ausdauer)).Take(2).ToArray(); double hoch = auf.Stellen.Max(s => Gelaende!.Z[s.FeldBis]);
        double stunden = Vorausschau.Strecke(seil, auf, Vorausschau.GuteZeit(tag.ToDateTime(TimeOnly.MinValue), hoch), false).StundenAb[0]; return Math.Max(0, Leiterregeln.Aufbruch(p.Jetzt(DateTime.MinValue), stunden) ?? 7);
    }

    private Team? Hobbygruppe(Route r, DateOnly tag)
    {
        if (Hobbyleute.Gruppe(Teamregeln, Wuerfel, r.WertFels, r.WertEis) is not { } koennen) return null;
        var x = Gemeinschaft!; var auf = BisOben(Weg.Auf(Gelaende!, r, Unterwegs.Regeln, false, Welt!.Jahr.Steht)); var leute = koennen.Select(k => Hobbyleute.Person(Anlage, Kartei, Wuerfel, k, tag.Year).Nummer).ToArray();
        return Losgehen(x, Teamart.Hobby, Gruppe(leute, auf, Abstieg(r, auf), tag, Zielgewicht.Normal, false, true), r, r.Ziel, Zielart.Hinauf, 1);
    }
    /// <summary>Rettung gibt es für alle, die Rechnung bekommt der Spieler nur für seine eigenen Leute.</summary>
    private Notfall.Notfalldienst Teamdienst() => new(Notfallregeln, Rettungsdienst) { Bleibt = t => Verschollene.Dazu(t), Vorbei = KommtVorbei };
    private Team Losgehen(Gemeinschaft x, Teamart art, Berggruppe g, Route? r, string ziel, Zielart will, double tage)
    {
        var tag = DateOnly.FromDateTime(g.Beginn); var gipfel = GipfelVon(g.Auf);
        var t = new Bergtour(Vorausschau, Entscheidung, Gemuetsregeln, Leiterregeln, new Tourverlauf { Gegend = Gelaende!.Ordner, Beginn = tag, BeginnUhr = g.Beginn.TimeOfDay.TotalHours, Ausgangspunkt = g.Auf.Stellen[0].FeldVon, FreiGeplant = g.Frei, Zielgipfel = gipfel < 0 ? null : gipfel, Ziellinie = r?.Id }, Wuerfel) { InDerWand = InDerWand, Eintragen = TrageLinieEin, Nutzt = NutzeAb, NutztNachts = NutzeNachts, Rettung = Teamdienst(), SteinVon = SteinVon, ImTal = ImTal, SchautErst = art == Teamart.Eigen ? SchautErst : null };
        MitUmstaenden(t).Beginne(g); t.Ereignisse.Clear(); return new Team { Nr = x.NaechsteNr, Art = art, Tour = t, Ziel = ziel, Route = t.Verlauf.Ziellinie ?? "", Will = will, TageUebrig = tage };
    }

    /// <summary>Jemand, den es bis eben nicht gab: ein Kunde wie ein Hobbykletterer, ein Führer mit Können 7 wie ein guter Bergführer (ANNAHME).</summary>
    private Kletterer Namenlos(bool kunde) => kunde ? Hobbyleute.Person(Anlage, Kartei, Wuerfel, Hobbyleute.Koennen(Teamregeln, Wuerfel), Welt!.Jahr.Jahr) : Teams.AusVorlage(Anlage, Kartei, Wuerfel, new Vorlage(Schwerpunkt.Hoehe, Vorlagenstufe.ImLandVorn), Welt!.Jahr.Jahr);

    /// <summary>Hobbyleute werden nicht gespeichert, wenn sie wieder unten sind (P91). Wer am Berg geblieben ist, behält seinen Namen.</summary>
    /// <summary>Wer in der Geschichte des Spielers vorkam, bleibt bis zum Ende der Tour in der Kartei, sonst fehlen im Tagebuch und im Bericht Name und Gesicht.</summary>
    private bool Erwaehnt(int nr) => Szenen?.Erzaehler.Leute.Contains(nr) == true;
    private void Fort(Team t) { foreach (var l in t.Leute.ToArray()) if (l.Lebt && t.Art == Teamart.Hobby && !Erwaehnt(l.Nummer)) { Kartei.Entferne(l.Wer); _koerper.Remove(l.Nummer); Welt?.Vergiss(l.Nummer); } }

    // ---- Teams, die der Spieler dazu anlegt (P328) ----------------------------------------------------------------------------------------------------------

    /// <summary>
    /// Ein weiteres Team mit eigenem Berg und eigener Route. Die Leute sind selbst erstellt, gewürfelt oder aus Vorlagen und stehen schon in der Kartei. Am Berg entscheiden sie selbst nach denselben Regeln wie alle.
    /// </summary>
    /// <param name="will">Wollen sie als Erste hinauf, allein oder schneller sein? Danach richtet sich, ob sie Konkurrenten sind (P285).</param>
    public Team LegeTeamAn(IReadOnlyList<int> leute, string route, DateOnly tag, Zielgewicht ziel = Zielgewicht.Gross, Zielart will = Zielart.Hinauf, bool frei = false, double tageUebrig = 1, DateTime? beginn = null)
    {
        var x = Gemeinschaft ?? throw new InvalidOperationException("Erst BeginneMitAnderen"); if (leute.Count == 0) throw new ArgumentException("Ein Team braucht Leute", nameof(leute)); var r = Gelaende!.Route(route) ?? throw new ArgumentException("Diese Route gibt es hier nicht: " + route); var auf = BisOben(Weg.Auf(Gelaende, r, Unterwegs.Regeln, false, Welt!.Jahr.Steht));
        return x.Nimm(Losgehen(x, Teamart.Eigen, Gruppe(leute, auf, Abstieg(r, auf), tag, ziel, frei, Welt.Jahr.Kennt(r.Nr), beginn), r, r.Ziel, will, tageUebrig));
    }

    /// <summary>Ein weiteres Team auf einer Linie statt einer bekannten Route, etwa einem Vorschlag. Endet sie in der Wand, seilen sie danach ab, sonst gehen sie hinunter wie alle anderen.</summary>
    public Team LegeTeamAn(IReadOnlyList<int> leute, Linien.Linie linie, string ziel, DateOnly tag, Zielgewicht gewicht = Zielgewicht.Gross, Zielart will = Zielart.Hinauf, bool frei = false, double tageUebrig = 1, DateTime? beginn = null)
    {
        if (linie.Route is { } r) return LegeTeamAn(leute, r.Id, tag, gewicht, will, frei, tageUebrig, beginn); var x = Gemeinschaft ?? throw new InvalidOperationException("Erst BeginneMitAnderen"); if (leute.Count == 0) throw new ArgumentException("Ein Team braucht Leute", nameof(leute));
        var (auf, ab) = Wege(linie); return x.Nimm(Losgehen(x, Teamart.Eigen, Gruppe(leute, auf, ab, tag, gewicht, frei, false, beginn), null, ziel, will, tageUebrig));
    }

    /// <summary>
    /// Ein weiteres Team, das nur weiß, an welche Wand es will. Ist ihm die ganze Wand zu schwer oder hat es nur einen Tag, sucht es sich eine kurze Route, die in der Wand endet, und seilt danach ab (P340). Gesucht wird mit dem Können und der Karte dessen, der am besten klettert, und was er sich sicher zutraut, kommt vor dem Schweren.
    /// </summary>
    /// <returns>null, wenn es dort für dieses Team keine kurze Route gibt. Dann braucht es eine ganze.</returns>
    public Team? LegeTeamAnDerWandAn(IReadOnlyList<int> leute, string ziel, DateOnly tag, bool nurEinTag = false, Zielgewicht gewicht = Zielgewicht.Gross, Zielart will = Zielart.Hinauf, bool frei = false, double tageUebrig = 1, DateTime? beginn = null)
    {
        if (Gemeinschaft is null) throw new InvalidOperationException("Erst BeginneMitAnderen"); if (leute.Count == 0) throw new ArgumentException("Ein Team braucht Leute", nameof(leute)); if (Linienplaner.WandVon(ziel) is not (>= 0 and var wand)) return null;
        var chef = Mitglied(leute.MaxBy(nr => Math.Max(MitAlter(Kartei[nr], Faehigkeit.Fels, tag), MitAlter(Kartei[nr], Faehigkeit.Eis, tag))), frei ? new Ausstattung() : Ausstattung.Neueste(Welt!.Jahr, Teil.Trittleitern)); var v = KurzeRoutenFuer(chef, wand, nurEinTag, haken: !frei, tag: Wetter.TagNr(tag));
        return v.Count == 0 ? null : LegeTeamAn(leute, v.OrderBy(y => y.Meinung.Zutrauen).First().Linie, ziel, tag, gewicht, will, frei, tageUebrig, beginn);
    }

    /// <summary>
    /// Ein selbst angelegtes anderes Team entscheidet selbst: Kann keiner von ihnen die schwerste Stelle seiner Route vorsteigen und liegt sie in einer Wand, nehmen sie dort ein kurzes Stück und seilen ab (P340, FIX-15 B, Fund 28).
    /// </summary>
    public Team LegeAnderesTeamAn(IReadOnlyList<int> leute, string route, DateOnly tag)
    {
        if (Gelaende!.Route(route) is { } r && Linienplaner.WandVon(r.Ziel) is >= 0 and var wand && r.Felder.Count(f => Gelaende.Wand[f] == wand + 1) * 2 > r.Felder.Length)
        {
            var da = leute.Select(nr => Mitglied(nr, Ausstattung.Neueste(Welt!.Jahr, Teil.Trittleitern))).ToList();
            if (!new Entscheiden.Routenpruefung(Vorausschau, Entscheidung).Schwerstes(da, Wege(r).Auf, null, tag.ToDateTime(TimeOnly.MinValue), true).Geht)
            {
                // Sie stehen am Wandfuß und schauen hinauf, sonst kennen sie dort keine Linie
                if (Linienplaner.Rand(wand).Unten is { Length: > 0 } unten) foreach (var m in da) if (m.Karte is { } karte) Welt!.Lernen.Fernglas(karte, m.Blick, unten[0], Kern.Welt.Wetter.TagNr(tag), true);
                if (LegeTeamAnDerWandAn(leute, r.Ziel, tag) is { } kurz) return kurz;
            }
        }
        return LegeTeamAn(leute, route, tag);
    }

    /// <summary>
    /// Ein weiteres Team mit Lagern, etwa eine große Expedition von früher, wenn der Spieler sie selbst anlegt. Sie läuft wie jede Expedition von Lager zu Lager. null, wenn es auf dieser Route keine Schlafplätze gibt.
    /// </summary>
    public Team? LegeExpeditionAn(int leiter, IReadOnlyList<Mitglied> leute, IReadOnlySet<int> hochtraeger, string route, DateOnly tag, int tage, bool flaschen = false, Zielart will = Zielart.Hinauf, Traegerschaft gehoert = Traegerschaft.Freunde, IReadOnlySet<int>? versprochen = null, IReadOnlyCollection<int>? ohne = null)
    {
        var x = Gemeinschaft ?? throw new InvalidOperationException("Erst BeginneMitAnderen"); var r = Gelaende!.Route(route) ?? throw new ArgumentException("Diese Route gibt es hier nicht: " + route); var linie = Linien.Linie.Aus(r); if (PlaneExpedition(leiter, leute, hochtraeger, linie, tag, flaschen, nurDieExpedition: gehoert == Traegerschaft.Auftraggeber, ohne: ohne is { Count: > 0 } ? ohne : null) is not { } v) return null; var karte = v.Karte;
        BeginneTour(leute.Select(l => l.Nummer), karte.Feld(0), tag); var e = new Expedition(Expeditionsplaner, Koerperregeln, Gemuetsregeln, Basislagerregeln, karte, v.Plan, leute.Select(l => new Expeditionsteilnehmer(l) { Hochtraeger = hochtraeger.Contains(l.Nummer), Versprochen = versprochen?.Contains(l.Nummer) == true }), leiter, tag, tage, karte.Feld(0), l => FeldVon(karte, l), Wuerfel) { Gehoert = gehoert, Gelaende = karte.GipfelgelaendeFuer(v.Plan), Gipfelhoehe = Gelaende.Z[linie.Ziel] };
        (e.Neuland, e.Rekord) = WasNeuWaere(linie, AlleMitFlasche(v.Plan), tag.AddDays((int)v.Plan.Tage)); MitNachbarn(MitUmstaenden(e)); e.MitRollen(); return x.Nimm(new Team { Nr = x.NaechsteNr, Art = Teamart.Eigen, Expedition = e, Karte = karte, Linie = linie, Ziel = r.Ziel, Route = route, Will = will, TageUebrig = tage });
    }

    // ---- Firmen (P166) ----------------------------------------------------------------------------------------------------------------------------------------

    private bool _firmen = true; private readonly Dictionary<string, Expeditionskarte> _firmenkarten = new(StringComparer.Ordinal);
    private IExpeditionsberg? Firmenberg(Firmenteam f) => Firmenkarte(f.Route);
    private Expeditionskarte? Firmenkarte(string route)
    {
        if (_firmenkarten.TryGetValue(route, out var k) && ReferenceEquals(k.Hinauf.Gelaende, Gelaende)) return k; if (Gelaende!.Route(route) is not { Felder.Length: > 1 } r) return null; var weg = Weg.Auf(Gelaende, r, Unterwegs.Regeln, false, Welt!.Jahr.Steht); k = Karte(weg, linie: Linien.Linie.Aus(r));
        // Die Lager stehen dort, wo sie jeder kennt: an den Lagerplätzen der Karte
        k.Setze(Enumerable.Range(1, weg.Stellen.Count - 1).Where(i => weg.Stellen[i - 1].Ort is >= 0 and var o && Gelaende.Orte[o].Art is "lager" or "huette").ToArray()); return _firmenkarten[route] = k;
    }

    /// <summary>In der Saison kommen die Firmen, legen Seile bis oben und treten eine Spur. Beides darf jeder benutzen.</summary>
    private void RichteHer(Gemeinschaft x, DateOnly tag)
    {
        foreach (var w in Teamregeln.Firmen.Wege)
        {
            if (w.Routen.FirstOrDefault(r => Gelaende!.Route(r) is not null) is not { } route || Teamregeln.Firmen.Hergerichtet(route, tag) is null || Firmenkarte(route) is not { } k) continue;
            // Was seit gestern gerissen oder begraben ist, legen sie neu (FIX-16)
            if (x.Firmen.Any(f => f.Route == route && f.Beginn.Year == tag.Year)) { if (x.Firmen.Any(f => f.Route == route && f.Stand != Firmenstand.Fertig)) { k.RichtetHer(tag); x.GehoertDerFirma(k); } continue; }
            // ANNAHME: Außer am Everest nennt das Konzept nur die Zahl der Teams, sie sind so groß wie die am Everest
            var g = Teamregeln.Firmen.Gruppe(w, tag.Year); x.KommenFirmen(route, g, k, k.Lager[..^1].Select((_, i) => (double)Gelaende!.Z[k.Feld(i)]).ToArray(), tag, Teamregeln.Firmen.Saisonende(w, tag));
        }
    }

    // ---- Spielstand --------------------------------------------------------------------------------------------------------------------------------------------

    private const string TeamsImStand = "teams";
    private void SpeichereTeams(JsonObject stand) { if (Gemeinschaft is not { } x) return; SpielerDazu(); var o = x.SpeichereOhneMeine(); o["hobby"] = _hobby; stand[TeamsImStand] = o; }
    /// <summary>Ganz zuletzt laden, denn die eigene Tour des Spielers steht schon an ihrer Stelle.</summary>
    private void LadeTeams(JsonObject stand, Zufall wuerfel)
    {
        // Die alte Gemeinschaft hängt an der alten Welt. Geht das Laden schief, läuft beides unverändert weiter
        Gemeinschaft = null; if (stand[TeamsImStand] is not JsonObject o) return;
        try
        {
            _hobby = o["hobby"]!.GetValue<bool>(); var x = NeueGemeinschaft(wuerfel);
            x.Laden(o, t => t is null ? Bergtour! : Mit(Entscheiden.Bergtour.Laden(t, Vorausschau, Entscheidung, Gemuetsregeln, Leiterregeln, wuerfel, (nr, a) => Geher(nr, a), Eigenschaften)), (e, route) =>
            {
                var linie = Linien.Linie.Aus(Gelaende!.Route(route)!); if (e["versetzt"] is System.Text.Json.Nodes.JsonArray um) linie = linie.Versetzt(um.Select(n => n!.GetValue<int>()).ToArray()); var karte = Karte(linie.Weg(Gelaende, Unterwegs.Regeln, false, Welt!.Jahr.Steht), e["stellen"]!.AsArray().Select(n => n!.GetValue<int>()).ToArray(), koennen: e["koennen"] is System.Text.Json.Nodes.JsonArray kn ? (kn[0]!.GetValue<int>(), kn[1]!.GetValue<int>(), kn[2]!.GetValue<int>()) : default); if (e["zelte"] is System.Text.Json.Nodes.JsonArray zl) karte.Zeltfelder = zl.Select(n => n!.GetValue<int>()).ToArray(); if (e["schon_gegangen"] is System.Text.Json.Nodes.JsonArray sg) karte.SchonGegangen = sg.Select(n => n!.GetValue<int>()).ToArray(); if (linie.Verschoben) karte.Umgangen = linie.Felder.ToArray();
                return (Leiten.Expedition.Laden(e, Expeditionsplaner, Koerperregeln, Gemuetsregeln, Basislagerregeln, karte, wuerfel, m => Entscheiden.Bergtour.LadeMitglied(m, (nr, a) => Geher(nr, a), Eigenschaften, Welt)), karte, linie);
            }); foreach (var t in x.Teams) { Beziehungen.Verbinde(t.Leute.ToArray()); if (t.Expedition is { } e) MitNachbarn(MitUmstaenden(e)); } Gemeinschaft = x; if (Expedition is not null) SpielerDazu();
        }
        catch (Exception e) when (e is NullReferenceException or InvalidOperationException or FormatException or InvalidDataException or ArgumentException or KeyNotFoundException or IndexOutOfRangeException or System.Text.Json.JsonException)
        { throw new SpielstandException(e, "spielstand.kaputt", ("grund", e.Message)); }
        Bergtour Mit(Bergtour t) { (t.InDerWand, t.Eintragen, t.Nutzt, t.NutztNachts, t.Rettung, t.SteinVon, t.ImTal) = (InDerWand, TrageLinieEin, NutzeAb, NutzeNachts, Teamdienst(), SteinVon, ImTal); return MitUmstaenden(t); }
    }
}
