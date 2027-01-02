using System.Text.Json.Nodes;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern;

/// <summary>Was der Rechenkern rund um eine Expedition hält (S4.7, S4.8): Beziehungen, Hochträger, Anmarsch und Rückmarsch, und dass nach jedem Tag gespeichert wird.</summary>
public sealed partial class Spielkern
{
    // ---- Beziehungen (P130) -----------------------------------------------------------------------------------------------------------------------

    private const string BeziehungenImStand = "beziehungen", MarschImStand = "marsch";
    private Beziehungen? _beziehungen; private Beziehungsregeln? _beziehungsregeln; private Marschregeln? _marschregeln; private Datenbestand? _marschregelnAus;
    private void LadeMarschregeln() { var d = Daten ?? throw new InvalidOperationException("Der Kern ist noch nicht gestartet"); if (_beziehungsregeln is not null && ReferenceEquals(d, _marschregelnAus)) return; (_beziehungsregeln, _marschregeln, _marschregelnAus) = (new Beziehungsregeln(d["beziehungen"], d["eigenschaften_wirkung"]), new Marschregeln(d["expedition"], d["anmarsch"]), d); }
    public Beziehungsregeln Beziehungsregeln { get { LadeMarschregeln(); return _beziehungsregeln!; } }
    public Marschregeln Marschregeln { get { LadeMarschregeln(); return _marschregeln!; } }
    /// <summary>Wer wem vertraut und wen mag. Gilt über alle Touren hinweg.</summary>
    public Beziehungen Beziehungen => _beziehungen ??= Kennt(new Beziehungen(Beziehungsregeln));
    private Beziehungen Kennt(Beziehungen b) { b.WesenVon = nr => Kartei.Alle.FirstOrDefault(k => k.Nummer == nr) is { } k ? Wesenszuege.Von(k, Eigenschaften) : Wesen.Keines; return b; }

    private void SpeichereBeziehungen(JsonObject stand) { if (_beziehungen?.Speichern() is { Count: > 0 } l) stand[BeziehungenImStand] = new JsonObject { ["liste"] = l }; }
    /// <summary>Vor der Tour laden. Ältere Spielstände haben keine, dann steht alles bei 50.</summary>
    private void LadeBeziehungen(JsonObject stand)
    {
        try { _beziehungen = stand[BeziehungenImStand] is JsonObject o ? Kennt(Leiten.Beziehungen.Laden(o["liste"]!.AsArray(), Beziehungsregeln)) : null; }
        catch (Exception e) when (e is NullReferenceException or InvalidOperationException or FormatException or ArgumentException) { throw new SpielstandException(e, "spielstand.kaputt", ("grund", e.Message)); }
    }

    // ---- Hochträger als Leute (P140, P163 bis P165) -----------------------------------------------------------------------------------------------

    /// <summary>
    /// Wen der Leiter anheuert, einfache zuerst: je 20 rund sechs sehr gute und zwei Spitzenleute, weil man sie für steiles Eis und das letzte Lager braucht (P164). ANNAHME: Der Rest ist halb solide, halb einfach.
    /// </summary>
    public static int[] Hochtraegerwunsch(int zahl) { int spitze = (int)Math.Round(zahl * .1), gut = (int)Math.Round(zahl * .3), rest = Math.Max(0, zahl - spitze - gut), solide = (rest + 1) / 2; return new[] { rest - solide, solide, gut, spitze }; }

    /// <summary>
    /// Heuert Hochträger an und stellt sie fertig ausgerüstet ins Basislager: Steigeisen, Pickel, Helm, Steigklemmen und Biwaksack, jeder mit eigenem Namen, Können und Charakter. Wo es keine gibt, kommt niemand.
    /// </summary>
    /// <param name="ziel">Kennung des Bergs.</param>
    /// <param name="basisHoehe">Dort beginnen sie, angepasst wie nach einem normalen Anmarsch.</param>
    public List<Mitglied> StelleHochtraeger(string ziel, IReadOnlyList<int> wunsch, double basisHoehe, DateOnly tag, string? landDerSeite = null)
    {
        var l = new List<Mitglied>(); foreach (var k in HeureHochtraeger(ziel, wunsch, landDerSeite)) { Koerperregeln.BeginneTour(Koerper(k.Nummer), Wuerfel, tag, basisHoehe); l.Add(Mitglied(k.Nummer, Ausstattung.Neueste(Welt!.Jahr, MountainMaster.Kern.Hochtraegerregeln.Ausruestung.ToArray()))); } return l;
    }
    /// <summary>Mit einem eigenen Würfel, danach gilt wieder der alte. So kommt beim Packen und beim Losgehen dasselbe heraus (RED Prototyp 66).</summary>
    internal T MitWurf<T>(string saat, Func<T> was) { var wurf = Wuerfel; Wuerfel = new Zufall(saat); try { return was(); } finally { Wuerfel = wurf; } }
    /// <summary>Nur gerechnet: Danach haben alle wieder den Körper von vorher, und die Hochträger, die dafür kamen, sind weg. Die auf der Expedition bleiben.</summary>
    internal T NurGerechnet<T>(string saat, Func<T> was, IReadOnlyCollection<int>? wer = null)
    {
        var koerper = _koerper.ToArray(); var schon = Kartei.Alle.Where(k => k.Hochtraeger is not null).Select(k => k.Nummer).ToHashSet(); try { _koerper.Clear(); /* Gerechnet wird mit ihnen, wie sie gerade sind, auch müde oder mit alten Schäden, aber an einer Kopie (EICHEN-P) */ foreach (var (n, k) in koerper) if (wer?.Contains(n) == true) _koerper[n] = MountainMaster.Kern.Koerper.Laden(k.Speichern(), k.Wer, Koerperregeln); return MitWurf(saat, was); } finally { EntlasseHochtraeger(Kartei.Alle.Where(k => k.Hochtraeger is not null && !schon.Contains(k.Nummer)).Select(k => k.Nummer).ToHashSet()); _koerper.Clear(); foreach (var (n, k) in koerper) _koerper[n] = k; Vorausschau.Vergiss(); }
    }
    /// <summary>Was die Familien der gestorbenen Hochträger bekommen, je Hochträger seine Stufe entsprechend. Das zu zahlen ist Pflicht (§ 61.5.5d).</summary>
    public double FuerDieFamilien(Expedition x) => x.Leute.Where(l => !l.M.Lebt && l.M.Wer.Hochtraeger is not null).Sum(l => Hochtraegerregeln.FuerDieFamilie(l.M.Wer.Hochtraeger!.Value));

    private void Entlasse(Expedition x)
    {
        foreach (var k in x.Leute.Select(l => l.M.Wer).Where(k => k.Hochtraeger is not null)) { _beziehungen?.Vergiss(k.Nummer); if (Kartei.Finde(k.Nummer) is not null) Kartei.Entferne(k); _koerper.Remove(k.Nummer); }
    }

    // ---- Anmarsch und Rückmarsch (P74, P171, P184) ------------------------------------------------------------------------------------------------

    /// <summary>Der Weg, den sie gerade gehen, null, wenn sie im Basislager oder zuhause sind.</summary>
    public Marsch? Marsch { get; private set; }
    /// <summary>Das Wetter der Gegend, auch für den Weg dorthin. ANNAHME: Für das Tal weiter draußen gibt es kein eigenes.</summary>
    private sealed class Marschwetter : IMarschwetter
    {
        private readonly WeltAmBerg _w; private readonly Marschregeln _r; public Marschwetter(WeltAmBerg w, Marschregeln r) { _w = w; _r = r; }
        public Phase Wetter(DateOnly tag) => _w.Vorhersage.Tagesphase(_w.Zone, tag);
        public Umgebung Luft(double hoehe, DateOnly tag, double stunde) => Umgebung.Aus(_w.Wetter, _w.Zone, hoehe, tag, stunde);
        public bool Regenzeit(DateOnly tag) => _r.Regenzeit(_w.Wetter.Zone(_w.Zone), tag.Month);
    }

    /// <summary>Sie gehen los. Danach <see cref="MarschTag"/>, bis sie da sind.</summary>
    /// <param name="traeger">Aus <see cref="Leiten.Marschregeln.Traeger"/>, was sie nicht selbst tragen.</param>
    /// <param name="ruhetage">Vom Spieler gewählt, null nach dem Charakter des Leiters.</param>
    /// <param name="tiere">Gemietete Tragtiere aus <see cref="Leiten.Marschregeln.Kolonne"/>, ihre Führer stecken schon in den Trägern (P349).</param>
    public Marsch BeginneAnmarsch(Marschweg weg, IReadOnlyList<Mitglied> leute, int leiter, DateOnly beginn, int traeger, double rationen, int? ruhetage = null, int tiere = 0)
    {
        foreach (var l in leute) { Koerperregeln.BeginneTour(l.Koerper, Wuerfel, beginn, weg.StartHoehe); Altere(l.Geher, beginn); }
        return Marsch = Neu(weg, leute, leiter, beginn, Marschregeln.Gehtage(weg, leute.Count, leute.Min(l => l.Koerper.Koennen(Faehigkeit.Ausdauer)), traeger), traeger, rationen, false, 0, ruhetage, tiere);
    }
    /// <summary>Die Expedition ist zu Ende, es geht heim: zwei Tage packen oder auf die Träger warten, dann ein Fünftel schneller als auf dem Hinweg, mit Verletzten langsamer (P184). Hochträger bleiben hier. Wer noch nachkommt, den treffen sie unterwegs, und er geht mit.</summary>
    public Marsch BeginneRueckmarsch(Marschweg weg, double tageBisBestellt = 0)
    {
        var x = Expedition ?? throw new InvalidOperationException("Es läuft keine Expedition"); if (x.Stand == Expeditionsstand.Laeuft || x.Da.Any(l => l.Wo > 0)) throw new InvalidOperationException("Es sind noch nicht alle unten"); var (_, _, traeger, warten, gehen, tiere, reiten) = x.Heimweg(tageBisBestellt, x.Funk, Marschregeln, weg.Tier); var leute = x.Leute.Where(l => (l.Da || l.M.Lebt && !l.Heim && l.Vermisst is null && l.KommtAm is not null) && !l.Hochtraeger).Select(l => l.M).ToArray(); if (leute.Length == 0) throw new InvalidOperationException("Niemand geht heim");
        int leiter = leute.Any(l => l.Nummer == x.Leiter) ? x.Leiter : leute.MaxBy(l => l.Koerper.Koennen(Faehigkeit.Fuehrung))!.Nummer; double essen = x.Lager[0].Rationen; var heute = x.Heute; /* ANNAHME: Liegen bleibt, was sie auf dem Heimweg selbst nicht essen */ BeendeExpedition(Math.Max(0, essen - leute.Length * (gehen + warten + 1))); return Marsch = Neu(weg, leute, leiter, heute, gehen, traeger, essen, true, warten, 0, tiere, reiten);
    }
    private Marsch Neu(Marschweg weg, IReadOnlyList<Mitglied> leute, int leiter, DateOnly beginn, double gehtage, int traeger, double rationen, bool heim, int warten, int? ruhetage, int tiere = 0, int reiten = 0)
    {
        var chef = leute.First(l => l.Nummer == leiter); return new Marsch(Marschregeln, Leiterregeln, Koerperregeln, Gemuetsregeln, Unterwegs.Regeln, new Marschwetter(Welt!, Marschregeln), weg, leute, leiter, beginn, gehtage, traeger, rationen, Wuerfel, heim, warten, ruhetage, Basislagerregeln.MutMachen(chef.Koerper.Koennen(Faehigkeit.Fuehrung)), Beziehungen, tiere, reiten);
    }
    /// <summary>Ein Tag unterwegs, danach wird gespeichert. Steht eine Frage offen, kommt erst <see cref="BeantworteMarschfrage"/>.</summary>
    public void MarschTag(Marschtag? wahl = null) { (Marsch ?? throw new InvalidOperationException("Niemand ist unterwegs")).Tag(wahl); NachEntscheidung(); }
    public void BeantworteMarschfrage(Marschwahl wahl) { (Marsch ?? throw new InvalidOperationException("Niemand ist unterwegs")).Antworte(wahl); NachEntscheidung(); }
    /// <summary>Weiter, bis unterwegs etwas passiert oder sie da sind.</summary>
    public IReadOnlyList<Marschmeldung> MarschBisEtwasPassiert() { var m = Marsch ?? throw new InvalidOperationException("Niemand ist unterwegs"); m.TagVorbei = () => NachEntscheidung(); try { return m.BisEtwasPassiert(); } finally { m.TagVorbei = null; } }
    public void BeendeMarsch() => Marsch = null;

    /// <summary>Sie sind da und fangen an. Wer zurückgeblieben ist, kommt nach, verlorene Lasten fehlen.</summary>
    public Expedition BeginneNachAnmarsch(Expeditionsvorhaben vorhaben, IReadOnlyList<Mitglied> hochtraeger, int tage, double gehtage, bool nurDieExpedition = false, Traegerschaft gehoert = Traegerschaft.Freunde, IReadOnlySet<int>? gaeste = null, IReadOnlySet<int>? versprochen = null)
    {
        var m = Marsch is { Angekommen: true } a ? a : throw new InvalidOperationException("Sie sind noch nicht da"); var da = m.Leute.Where(l => l.M.Lebt && !l.Aufgegeben).ToArray(); int leiter = da.Any(l => l.Nummer == m.Leiter) ? m.Leiter : da.MaxBy(l => l.M.Koerper.Koennen(Faehigkeit.Fuehrung))!.Nummer;
        var x = BeginneExpedition(vorhaben, da.Select(l => l.M).Concat(hochtraeger).ToArray(), hochtraeger.Select(h => h.Nummer).ToHashSet(), leiter, m.Heute, tage, gehtage, nurDieExpedition, gehoert, gaeste, versprochen); foreach (var l in da) if (m.FehltNoch(l) is > 0 and var n) x.Von(l.Nummer).KommtAm = m.Heute.AddDays(n);
        x.Verliere(m.Verloren); Marsch = null; return x.MitRollen();
    }

    // ---- Tage im Basislager, mit Speichern (P78, P325) ----------------------------------------------------------------------------------------------

    /// <summary>Weiter, bis etwas passiert. Nach jedem Tag wird gespeichert, wenn der Tod endgültig ist.</summary>
    /// <param name="auftragAnnehmen">Der Auftrag von heute wird grob gerechnet. Wer ihn selbst gehen will, nimmt <see cref="BeginneEtappe"/>.</param>
    public (IReadOnlyList<Haltegrund> Gruende, int Tage) WeiterBisEtwasPassiert(bool auftragAnnehmen = false)
    {
        var x = Expedition ?? throw new InvalidOperationException("Es läuft keine Expedition"); if (_etappe is not null) throw new InvalidOperationException("Der Spieler ist unterwegs"); x.TagRechnen = () => RechneTag(); try { return x.Weiter(auftragAnnehmen); } finally { x.TagRechnen = null; }
    }
    /// <summary>Alles, was der Spieler in der Expedition entscheidet, geht hier durch, damit danach gespeichert wird: zum Gipfel schicken, zurückrufen, einen Ausweg wählen, abbrechen, heimgehen, ablehnen.</summary>
    public T Entscheide<T>(Func<Expedition, T> was) { var r = was(Expedition ?? throw new InvalidOperationException("Es läuft keine Expedition")); NachEntscheidung(); return r; }
    public void Entscheide(Action<Expedition> was) { was(Expedition ?? throw new InvalidOperationException("Es läuft keine Expedition")); NachEntscheidung(); }

    // ---- Schwere Tage auf jeder Tour (P94) ----------------------------------------------------------------------------------------------------------

    /// <summary>Auf einer Etappe zählt es für die ganze Expedition, sonst für diese Tour.</summary>
    private void SchwererTag(Berggruppe g, Tourlage lage)
    {
        if (Bergtour is not { } t) return; if (t.Verlauf.Expedition) { Expedition?.SchwererTagUnterwegs(lage, Dabei(g).Select(l => l.Nummer)); return; }
        // Wer abgebrüht ist und nach einem Todesfall einfach weitermacht, verliert bei den Mitfühlenden (P297)
        if (lage == Tourlage.VerletztOderTot) foreach (var tot in g.Leute.Where(l => !l.Lebt)) if (t.Zusammenhalt.NeuerToter(tot.Nummer)) foreach (var a in Dabei(g).Where(l => l.Wesen.Hat(Wesen.Abgebrueht))) foreach (var m in Dabei(g).Where(l => l != a && l.Wesen.Hat(Wesen.Mitfuehlend))) Trage(t, m.Nummer, a.Nummer, Folgeart.MachtEinfachWeiter, 1);
        t.Zusammenhalt.Schwer(lage, Dabei(g), Beziehungsregeln, Wuerfel, (a, b, art, mal) => Trage(t, a, b, art, mal), (k, wer, mit) => t.Melde(g, k, wer).Mit(mit));
    }
    /// <summary>Auf einer Expedition zählt das schon die Einteilung in Trupps.</summary>
    private void TagZusammen(Berggruppe g) { if (Bergtour is { Verlauf.Expedition: false } t) t.Zusammenhalt.ImTrupp(g.TagFertig, Dabei(g).Select(l => l.Nummer).ToArray(), (a, b, art, mal) => Trage(t, a, b, art, mal)); }
    /// <summary>Wer sich einer fremden Gruppe nur angeschlossen hat und keinen Namen hat, zählt nicht mit.</summary>
    private Mitglied[] Dabei(Berggruppe g) => g.Lebende.Where(l => l.Nummer > 0).ToArray();
    private void Trage(Bergtour t, int a, int b, Folgeart art, double mal) => Beziehungen.Trage(new Beziehungsfolge(t.Verlauf.Beginn, a, b, art, mal), mal);

    // ---- Rollen (P171) ------------------------------------------------------------------------------------------------------------------------------------

    /// <summary>
    /// Auf einer Etappe gelten die Rollen der Expedition. Auf anderen Touren gibt es sie ab vier Leuten auch, dort bekommt sie der Beste, der Führer selbst keine.
    /// </summary>
    private int? RolleBei(Berggruppe g, Lagenart lage)
    {
        var weg = g.Weg.Stellen; bool alt = lage is Lagenart.NeueStelle or Lagenart.Gescheitert && g.Stelle < weg.Count && Unterwegs.Fixseile.Liegt(weg[g.Stelle]) && Unterwegs.Fixseile.An(weg[g.Stelle], DateOnly.FromDateTime(g.Jetzt)).Any(s => s.Zustand != Geraetezustand.Gut);
        if (Leiten.Rollen.Passt(lage, alt) is not { } r) return null; if (Bergtour is { Verlauf.Expedition: true }) return Expedition?.Rolle(r); if (g.Leute.Count < Leiten.Rollen.AbLeuten) return null;
        bool eis = g.Auf.Stellen.MaxBy(s => s.Wert) is { } st && Gelaende!.Eis[st.FeldVon] >= Gelaende.Fels[st.FeldVon]; var chef = g.Fuehrer ?? g.Leute.MaxBy(l => l.Wer[Faehigkeit.Fuehrung])!;
        return Leiten.Rollen.Bester(r, g.Lebende.Where(l => l != chef && l.Nummer > 0).Select(l => new Rollenanwaerter(l.Nummer, l.Wer, chef.Vertraut?.Invoke(l.Nummer) ?? 50, Koerper: l.Koerper)), eis);
    }

    // ---- Abnutzung (P139) ---------------------------------------------------------------------------------------------------------------------------

    /// <summary>Was nach seiner Lebensdauer zu alt ist, ist von Anfang an angeschlagen.</summary>
    private void Altere(Geher g, DateOnly tag) { foreach (var (teil, geraet) in g.Ausstattung.Alle) Abnutzung.Altere(teil, geraet, tag.Year); }

    // ---- Spielstand ---------------------------------------------------------------------------------------------------------------------------------

    private void SpeichereMarsch(JsonObject stand) { if (Marsch is not null) stand[MarschImStand] = Marsch.Speichern(Entscheiden.Bergtour.Speichern); }
    private void LadeMarsch(JsonObject stand, Zufall wuerfel)
    {
        Marsch = null; if (stand[MarschImStand] is not JsonObject o) return;
        try { Marsch = Leiten.Marsch.Laden(o, Marschregeln, Leiterregeln, Koerperregeln, Gemuetsregeln, Unterwegs.Regeln, new Marschwetter(Welt!, Marschregeln), wuerfel, m => Entscheiden.Bergtour.LadeMitglied(m, (nr, a) => Geher(nr, a), Eigenschaften, Welt!), Basislagerregeln.MutMachen(Koerper(o["leiter"]!.GetValue<int>()).Koennen(Faehigkeit.Fuehrung)), Beziehungen); }
        catch (Exception e) when (e is NullReferenceException or InvalidOperationException or FormatException or InvalidDataException or ArgumentException or KeyNotFoundException or IndexOutOfRangeException or System.Text.Json.JsonException) { throw new SpielstandException(e, "spielstand.kaputt", ("grund", e.Message)); }
    }
}
