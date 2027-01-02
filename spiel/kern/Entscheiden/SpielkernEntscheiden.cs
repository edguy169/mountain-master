using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern;

/// <summary>Was der Rechenkern zum Entscheiden am Berg hält (S4.1).</summary>
public sealed partial class Spielkern
{
    private Entscheidung? _entscheidung; private Gemuetsregeln? _gemuetsregeln; private Leiterregeln? _leiterregeln; private Datenbestand? _entscheidungAus;
    private Vorausschau? _vorausschau; private Unterwegs? _vorausschauAus;

    private void LadeEntscheidungsregeln()
    {
        var d = Daten ?? throw new InvalidOperationException("Der Kern ist noch nicht gestartet"); if (_entscheidung is not null && ReferenceEquals(d, _entscheidungAus)) return;
        _entscheidung = new Entscheidung(new Entscheidungsregeln(d["entscheiden_am_berg"])); _gemuetsregeln = new Gemuetsregeln(d["verfassung"]); _leiterregeln = new Leiterregeln(d["leiten"], d["wenn_es_schiefgeht"], _entscheidung); _entscheidungAus = d;
    }
    public Entscheidung Entscheidung { get { LadeEntscheidungsregeln(); return _entscheidung!; } }
    public Gemuetsregeln Gemuetsregeln { get { LadeEntscheidungsregeln(); return _gemuetsregeln!; } }
    public Leiterregeln Leiterregeln { get { LadeEntscheidungsregeln(); return _leiterregeln!; } }

    /// <summary>Vorausrechnen in der Welt der laufenden Tour.</summary>
    public Vorausschau Vorausschau
    {
        get { var u = Unterwegs; if (_vorausschau is null || !ReferenceEquals(u, _vorausschauAus)) (_vorausschau, _vorausschauAus) = (new Vorausschau(u, Koerperregeln, Lagerregeln, Entscheidung.R) { Tempowunsch = m => m.Spieler ? Werte.Spielertempo : null }, u); return _vorausschau; }
    }

    // ---- Die laufende Tour --------------------------------------------------------------------------------------------------------------------------

    private const string BergtourImStand = "bergtour";
    /// <summary>Die Tour, die gerade läuft, null zuhause.</summary>
    public Bergtour? Bergtour { get; private set; }

    /// <summary>
    /// Bereitet eine Tour in der gebauten Welt vor. Danach kommen die Gruppen mit <see cref="Entscheiden.Bergtour.Beginne"/> dazu, und mit <see cref="Entscheiden.Bergtour.Schritt"/> geht es voran.
    /// </summary>
    /// <summary>Eine Tour der Kindheit, die Karriere hat noch nicht begonnen. Dort nimmt niemand Tabletten (WM-NACHFIX, 5I N22).</summary>
    public bool InDerKindheit() => Kindheit is not null && Karrierewelt is null;
    public Bergtour NeueTour(Tourverlauf verlauf) => Bergtour = LoeseTourAb() ?? new Bergtour(Vorausschau, Entscheidung, Gemuetsregeln, Leiterregeln, verlauf, Wuerfel) { OhneTabletten = InDerKindheit, Umkehrwunsch = () => Werte.Spielerumkehr, Umweg = Umweg, InDerWand = InDerWand, Eintragen = TrageLinieEin, Nutzt = NutzeAb, NutztNachts = NutzeNachts, Rettung = Notdienst(), SteinVon = SteinVon, Speichert = () => NachEntscheidung(), SchautErst = SchautErst, HatGeholfen = HatGeholfen, SchwererTag = SchwererTag, TagZusammen = TagZusammen, Rolle = RolleBei, Gedacht = Gedacht, AndereWegeHinunter = AndereWegeHinunter, ImTal = ImTal, RivaleAmBerg = RivaleAmBerg, SchautZu = SchautZu, Rekord = BringtRekord, Seilpartner = Seilpartner.Fest, ZuEnde = TourZuEnde };

    /// <summary>So schwer hat er sich jede Stelle hinauf vorgestellt, die Mitte seiner Schätzung mal zehn (P110). 0, wo er etwas nicht kennt.</summary>
    private int[]? Gedacht(Berggruppe g)
    {
        if (g.Leute.FirstOrDefault(l => l.Spieler) is not { Karte: { } k } m) return null; var w = Welt!; int n = w.Gelaende.N; double[] schwer = new double[n], gefahr = new double[n];
        k.Schaetze(m.Blick, w.Regeln, Wetter.TagNr(DateOnly.FromDateTime(g.Jetzt)), schwer, gefahr, w.Feldschaetzung);
        return g.Auf.Stellen.Select(s => { double mitte = 0; foreach (var x in s.Glieder) { if (k.Grau(x.Feld)) return 0; mitte = Math.Max(mitte, schwer[x.Feld]); } return (int)Math.Round(mitte * 10); }).ToArray();
    }

    /// <summary>Bekannte Routen, die vom selben Ziel hinunterführen und nicht der geplante Weg sind.</summary>
    private IReadOnlyList<Weg> AndereWegeHinunter(Berggruppe g)
    {
        var w = Welt!; int oben = g.Auf.Stellen[^1].FeldBis; string? plan = g.Ab.Route?.Id;
        // Endet eine Route knapp neben dem Gipfel, auf dem sie stehen, gehen sie erst das Stück bis zu ihr
        int feld = g.Auf.Dazu.Length > 0 ? g.Auf.Dazu[0] : oben, ort = GipfelVon(g.Auf); var naehe = ort < 0 ? new HashSet<int>() : w.Gelaende.Routen.Where(r => r.Ziel == Tourwertung.Buch.Gipfel(ort).Id).Select(r => r.Nr).ToHashSet();
        return w.Gelaende.Routen.Where(r => r.Felder.Length > 1 && (r.Felder[^1] == oben || r.Felder[^1] == feld || naehe.Contains(r.Nr)) && r.Id != plan && w.Jahr.Routen[r.Nr] == Routenstand.Bekannt)
            .Select(r => { var auf = BisOben(Weg.Auf(w.Gelaende, r, Unterwegs.Regeln, false, w.Jahr.Steht)); return auf.Stellen[^1].FeldBis != oben ? null : EigenHinunter(auf, () => Weg.Auf(w.Gelaende, r, Unterwegs.Regeln, true, w.Jahr.Steht)); }).OfType<Weg>().ToArray();
    }

    /// <summary>
    /// Ein Umweg um die nächste schlimme Stelle (P333), gesucht auf der Karte dessen, der den Weg am besten findet. Nur über Felder, die er kennt.
    /// </summary>
    private (Weg Weg, int Stelle)? Umweg(Berggruppe g)
    {
        Mitglied? wer = null; foreach (var l in g.Lebende) if (l.Karte is not null && (wer is null || l.Koerper.Koennen(Faehigkeit.Orientierung) > wer.Koerper.Koennen(Faehigkeit.Orientierung))) wer = l;
        if (wer is null) return null; var linie = g.Auf.Route is { } r ? Linien.Linie.Aus(r) : Linien.Linie.Neu(Gelaende!, g.Auf.Stellen[0].Linie ?? "linie|umweg", Linien.Linienart.Gezeichnet, g.Auf.Stellen.SelectMany(s => s.Glieder).Select(x => x.Feld).ToArray());
        int hier = 0; for (int i = 0; i < g.Stelle; i++) hier += g.Auf.Stellen[i].Glieder.Length;
        var kopf = Linien.Plankopf.Von(wer, !g.Frei && Ausstattung.Beste(g.Leute.Select(l => l.Geher).ToArray(), Teil.Trittleitern) is not null); int tag = Wetter.TagNr(DateOnly.FromDateTime(g.Jetzt));
        foreach (var m in Linienplaner.Markiere(linie, wer.Karte!, kopf, tag).Where(m => m.Von > hier).OrderBy(m => m.Von))
            foreach (var u in Linienplaner.Umwege(linie, m, wer.Karte!, kopf, tag))
            {
                if (u.Von <= hier) continue; var weg = u.Linie.Weg(Gelaende!, Unterwegs.Regeln, false, Welt!.Jahr.Steht);
                for (int i = 0; i < weg.Stellen.Count; i++) if (weg.Stellen[i].FeldVon == g.Feld) return (weg, i);
            }
        return null;
    }
    private bool InDerWand(int feld) => Blatt is { } b ? b.EndetInDerWand(feld) : Linien.Wandende.Von(Gelaende!, feld, Linienplaner.Regeln) == Linien.Linienende.InDerWand;
    private bool ImTal(int feld) => Bewegung.Abstiegssuche.Talorte(Gelaende!).Contains(feld);
    /// <summary>Eine eigene Linie kommt ins Linienbuch, damit der Wert der Tour sie später findet (P340).</summary>
    private string? TrageLinieEin(Weg weg)
    {
        if (weg.Stellen[0].Linie is { } id && Linienbuch.Finde(id) is not null) return id;
        return Linienbuch.Merke(Linien.Linie.Neu(Gelaende!, weg.Stellen[0].Linie ?? Linienbuch.NeueId(), Linien.Linienart.Gezeichnet, weg.Stellen.SelectMany(s => s.Glieder).Select(x => x.Feld).ToArray())).Id;
    }
    private void HatGeholfen(Mitglied wer, Mitglied wem) { if (Bergtour is { } t && wer.Nummer > 0 && wem.Nummer > 0) Trage(t, wer.Nummer, wem.Nummer, Folgeart.Geholfen, 1); }
    public void BeendeTour() { LoeseTourAb(); Bergtour = null; }

    /// <summary>Was auf der bisherigen Tour gelang, kommt ins Rekordbuch (F24). Gibt immer null.</summary>
    private Bergtour? LoeseTourAb() { if (Bergtour is { } alt) TrageTourEin(alt.Verlauf); return null; }

    /// <summary>Jemand aus der Kartei, der mitgeht, mit seinem Körper, seinem Charakter und seiner eigenen Karte.</summary>
    public Mitglied Mitglied(int nummer, Ausstattung ausstattung, double lastKg = 0) { var m = Entscheiden.Mitglied.Von(Geher(nummer, ausstattung, lastKg), Eigenschaften, Welt); m.Vertraut = zu => Beziehungen.Vertrauen(nummer, zu); m.Mag = zu => Beziehungen.Sympathie(nummer, zu); return m; }

    // ---- Wovon abhängt, wie viel jemand in Kauf nimmt (P170) ------------------------------------------------------------------------------------------

    /// <summary>Wer mit wem schon am selben Seil war (P130).</summary>
    public Seilpartner Seilpartner { get; private set; } = new();
    private void TourZuEnde(Bergtour t) => Seilpartner.Merke(t.Verlauf);
    /// <summary>Dasselbe für die Touren der anderen Teams.</summary>
    private Bergtour MitUmstaenden(Bergtour t) { (t.RivaleAmBerg, t.SchautZu, t.Rekord, t.Seilpartner, t.ZuEnde) = (RivaleAmBerg, SchautZu, BringtRekord, Seilpartner.Fest, TourZuEnde); return t; }

    private AndereTeams.Team? TeamVon(Bergtour t) { if (Gemeinschaft is { } x) foreach (var o in x.Teams) if (ReferenceEquals(o.Tour, t)) return o; return null; }

    /// <summary>Ist ein Rivale am selben Berg? ANNAHME: Rivalen sind Teams, die dasselbe wollen (P285). Die Beziehung Rivale (P130) gibt es noch nicht.</summary>
    private bool RivaleAmBerg(Bergtour t, Berggruppe g) { if (t.Verlauf.Expedition) return Expedition is { } e && RivalenVon(e).Any(); if (Gemeinschaft is not { } x || TeamVon(t) is not { } ich) return false; foreach (var o in x.Teams) if (o != ich && o.AmBerg && x.SindKonkurrenten(ich, o)) return true; return false; }

    /// <summary>Ist jemand von außerhalb der Gruppe in Sicht oder Rufweite?</summary>
    private bool SchautZu(Bergtour t, Berggruppe g)
    {
        var w = Welt!; var ge = w.Gelaende; double ruf = Teamregeln.RufweiteM; var lage = Vorausschau.Lage(g.Feld, g.Jetzt); bool sieht = !lage.SchlechteSicht && !lage.Dunkel; var augen = w.Sicht.AugenAuf(g.Feld);
        bool Da(int feld) { double x = (double)ge.X[feld] - ge.X[g.Feld], y = (double)ge.Y[feld] - ge.Y[g.Feld], z = (double)ge.Z[feld] - ge.Z[g.Feld], q = x * x + y * y + z * z; return q <= ruf * ruf || sieht && q <= w.Regeln.SichtHoechstensM * w.Regeln.SichtHoechstensM && w.Sicht.Entfernung(augen, feld) >= 0; }
        bool Gruppe(Bergtour von) { foreach (var o in von.Gruppen) if (!ReferenceEquals(o, g) && o.Stand == Gruppenstand.Unterwegs && o.Lebende.Any() && Da(o.Feld)) return true; return false; }
        if (Gruppe(t)) return true; if (Gemeinschaft is { } a) foreach (var o in a.Teams) if (!ReferenceEquals(o.Tour, t) && o is { Fern: false, Tour: { Fertig: false } tour } && Gruppe(tour)) return true; return false;
    }

    /// <summary>Bringt die Tour einen Rekord? ANNAHME: Gezählt wird, was man vorher weiß: Die Route oder der Gipfel ist noch nie begangen, noch nie im Winter, ein Achttausender noch nie ohne Flasche oder, wenn sie frei klettern wollen, die Route noch nie frei.</summary>
    private bool BringtRekord(Bergtour t, Berggruppe g)
    {
        var v = t.Verlauf; if (v.Expedition) return Expedition?.Rekord == true; if (g.NurHin || g.NurHinunter) return false; var buch = Tourwertung.Buch; int oben = GipfelVon(g.Auf); var gipfel = oben >= 0 ? buch.AmBerg(oben) : null; var route = v.Ziellinie is { } id ? buch.AnRoute(id) : null;
        if (gipfel is { Begangen: 0 } || route is { Begangen: 0 } || g.Frei && route is { Frei: 0 }) return true; if (oben >= 0 && buch.Gipfel(oben).Hoehe >= 8000 && gipfel!.OhneFlasche == 0 && g.Leute.All(l => !l.HatLuft)) return true; return oben >= 0 && Wertregeln.IstWinter(v.Beginn, buch.Gipfel(oben).Breite) && (gipfel!.Winter == 0 || route is { Winter: 0 });
    }

    private const string SeilpartnerImStand = "seilpartner";
    private void SpeichereTour(System.Text.Json.Nodes.JsonObject stand) { if (!Seilpartner.Leer) stand[SeilpartnerImStand] = Seilpartner.Speichern(); if (Bergtour is not null) stand[BergtourImStand] = Bergtour.Speichern(); }

    /// <summary>Zuletzt laden, denn die Tour braucht Berg, Leute und Körper. Ältere Spielstände haben keine.</summary>
    private void LadeTour(System.Text.Json.Nodes.JsonObject stand, Zufall wuerfel)
    {
        Seilpartner = Seilpartner.Laden(stand[SeilpartnerImStand] as System.Text.Json.Nodes.JsonArray); Bergtour = null; if (stand[BergtourImStand] is not System.Text.Json.Nodes.JsonObject o) return;
        try { Bergtour = Entscheiden.Bergtour.Laden(o, Vorausschau, Entscheidung, Gemuetsregeln, Leiterregeln, wuerfel, (nr, a) => Geher(nr, a), Eigenschaften); (Bergtour.Umweg, Bergtour.InDerWand, Bergtour.Eintragen, Bergtour.Nutzt, Bergtour.NutztNachts, Bergtour.Speichert, Bergtour.SchautErst, Bergtour.HatGeholfen, Bergtour.SchwererTag, Bergtour.TagZusammen, Bergtour.Rolle, Bergtour.Gedacht, Bergtour.AndereWegeHinunter, Bergtour.ImTal, Bergtour.SteinVon) = (Umweg, InDerWand, TrageLinieEin, NutzeAb, NutzeNachts, () => NachEntscheidung(), SchautErst, HatGeholfen, SchwererTag, TagZusammen, RolleBei, Gedacht, AndereWegeHinunter, ImTal, SteinVon); Bergtour.OhneTabletten = InDerKindheit; MitUmstaenden(Bergtour); Beziehungen.Verbinde(Bergtour.Gruppen.SelectMany(g => g.Leute).ToArray()); }
        catch (Exception e) when (e is NullReferenceException or InvalidOperationException or FormatException or InvalidDataException or ArgumentException or KeyNotFoundException or IndexOutOfRangeException or System.Text.Json.JsonException)
        { throw new SpielstandException(e, "spielstand.kaputt", ("grund", e.Message)); }
    }

    // ---- Welches Team zur Route passt (P334) ------------------------------------------------------------------------------------------------------

    private readonly Dictionary<(string, Schwerpunkt, Vorlagenstufe, int, bool), (Planblick B, bool Zuviel, double Bis)> _planblicke = new();
    private (Gelaende G, int Jahr, Vorausschau V)? _planwelt;

    /// <summary>
    /// Fühlen sich zwei Leute nach dieser Vorlage auf der ganzen Route noch wohl (P334)? Gerechnet wird das gefährlichste Stück bei gutem Wetter und ausgeruht (P170), ohne besonderen Charakter.
    /// ANNAHMEN, offene Frage im Bericht S4a: Die Route ist ihnen ein großes Projekt, und es zählen nur eigene Fehler. Steine fallen auf Gute genauso wie auf Schwache, dagegen hilft keine höhere Stufe.
    /// </summary>
    public bool Passt(string route, Vorlage vorlage, int jahr = Startregeln.ErstesJahr, bool frei = false)
    {
        // Ist ein Stück zu gefährlich, muss der Rest der Route nicht mehr gerechnet werden. An langen Routen dauerte der erste Klick auf „würfeln“ sonst Sekunden
        var e = Entscheidung; var neutral = new Person(); double grenze = e.Grenze(neutral, new Zielumstand(Zielgewicht.Gross)) - e.Abstand(neutral); var b = Planblick(route, vorlage, jahr, frei, grenze);
        return b.Geht && b.Gefahr <= grenze;
    }

    /// <summary>Das gefährlichste Stück der Route für zwei Leute nach dieser Vorlage.</summary>
    public Planblick Planblick(string route, Vorlage vorlage, int jahr = Startregeln.ErstesJahr, bool frei = false, double hoechstens = double.PositiveInfinity)
    {
        var g = Gelaende ?? throw new InvalidOperationException("Keine Gegend betreten"); var r = g.Route(route) ?? throw new ArgumentException("Diese Route gibt es hier nicht: " + route);
        if (_planwelt is not { } w || !ReferenceEquals(w.G, g) || w.Jahr != jahr)
        {
            // Zum Planen reicht eine eigene kleine Welt mit gutem Wetter, die der laufenden Tour bleibt unberührt
            var u = Bewegung.Unterwegs.Baue(Daten!, new WeltAmBerg(Daten!, g, jahr, 1)); w = (g, jahr, new Vorausschau(u, Koerperregeln, Lagerregeln, Entscheidung.R)); _planwelt = w; _planblicke.Clear();
        }
        var schluessel = (route, vorlage.Schwerpunkt, vorlage.Stufe, jahr, frei); if (_planblicke.TryGetValue(schluessel, out var schon) && (!schon.Zuviel || hoechstens <= schon.Bis)) return schon.B;
        var teile = new[] { Teil.Seil, Teil.Steigeisen, Teil.Pickel, Teil.Eisgeraete, Teil.Helm, Teil.Felssicherung, Teil.Steigklemmen, Teil.Nachzug, Teil.Trittleitern, "biwaksack", "schlafsack", "schlafplatz" };
        var leute = Enumerable.Range(1, 2).Select(i => { var k = new Kletterer { Nummer = -i, Geburtstag = new DateOnly(jahr - 28, 1, 1), Koennen = vorlage.Werte() }; return new Mitglied(new Geher(k, new Koerper(k, Koerperregeln), Ausstattung.Neueste(w.V.U.Welt.Jahr, teile)) { KenntWeg = true, LastKg = 7.5 }, Wesen.Keines) { Ziel = Zielgewicht.Gross }; }).ToArray();
        var blick = new Routenpruefung(w.V, Entscheidung).Schwerstes(leute, Weg.Auf(g, r, w.V.U.Regeln), null, new DateTime(jahr, 7, 15), !frei, true, hoechstens: hoechstens); _planblicke[schluessel] = (blick, blick.Gefahr > hoechstens, hoechstens); return blick;
    }
}
