using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Leiten;

/// <summary>Warum etwas heute nicht geht (P78, P119).</summary>
public enum Lagergrund : byte { Geht, NichtUnten, ZuHoch, KeineKraft, Krank, NichtsAngeschlagen, NiemandKrank, SchlechteSicht, SchonGeredet, KeinStreit, NiemandDa, Sturm, Unterwegs, NichtsNeues, KeinBuch }

/// <summary>Warum „Weiter, bis etwas passiert“ anhält (P78).</summary>
public enum Haltegrund : byte { GutesWetter, GruppeZurueck, Auftrag, JemandKrank, Notruf, EssenKnapp, Frage, Todesfall, LagerWeg, Ende, ZeitReichtNicht, Gipfel }
/// <summary>Um wen und um welches Lager es dabei geht. Lager minus 1 heißt, es geht um keines.</summary>
public sealed record Haltangabe(int[] Wer, int Lager = -1);

/// <summary>Was unten über ein Lager bekannt ist.</summary>
/// <param name="EssenTage">So lange reicht das Essen dort für alle, die noch da und am Leben sind (FIX-13, Fund 30).</param>
/// <param name="Weg">Wie weit der Weg dorthin vorbereitet ist, 0 bis 1.</param>
public sealed record Lagerblick(int Nr, double Hoehe, bool Steht, double Weg, double Rationen, double EssenTage, int Leute, DateOnly Stand);
/// <param name="Wo">Wo er zuletzt gemeldet war.</param>
/// <param name="Morgen">Was er heute tun soll.</param>
/// <param name="Krank">So krank, wie es bekannt ist, sonst 0.</param>
public sealed record Leuteblick(int Wer, int Wo, DateOnly Stand, Tagesauftrag? Morgen, double Krank, Stufe Verletzt, bool Lebt);
/// <summary>Alles, was man sich morgens im Basislager ansieht (P78): Berg, Wetter und Leute, von oben nur so viel, wie gefunkt oder erzählt wurde.</summary>
public sealed record Lagebild(DateOnly Tag, IReadOnlyList<Lagerblick> Lager, IReadOnlyList<Phase> Vorhersage, IReadOnlyList<Leuteblick> Leute, int TageUebrig, int Medizin);

// Das Basislager: was man sich ansieht, was jeder dort tun kann, Arzt, Dauerliste, Beziehungen und "Weiter, bis etwas passiert" (P78, P119, P120, P130)
public sealed partial class Expedition
{
    // ---- Beziehungen (P94, P130) ----------------------------------------------------------------------------------------------------------------

    /// <summary>Wer wem wie sehr vertraut. Alles, was hier geschieht, wird sofort eingetragen.</summary>
    public Beziehungen? Beziehungen { get => _bez; init { _bez = value; value?.Verbinde(Leute.Select(l => l.M).ToArray()); } }
    private Beziehungen? _bez;
    private readonly Dictionary<(int, int), int> _geredet = new();
    private static (int, int) Paar(int a, int b) => a < b ? (a, b) : (b, a);
    /// <summary>So oft haben sich die zwei auf dieser Tour schon schwer gestritten und noch nicht vertragen.</summary>
    public int Streit(int a, int b) => Zusammenhalt.Streit(a, b);

    private void Folge(int wer, int zu, Folgeart art, double mal = 1) { if (wer == zu) return; var f = new Beziehungsfolge(Heute, wer, zu, art, mal); Folgen.Add(f); _bez?.Trage(f, mal); }
    /// <summary>Alle untereinander, etwa die, die zusammen oben standen.</summary>
    private void FolgeAlle(IReadOnlyList<Expeditionsteilnehmer> t, Folgeart art) { for (int i = 0; i < t.Count; i++) for (int j = i + 1; j < t.Count; j++) if (t[i].M.Lebt && t[j].M.Lebt) Folge(t[i].Nummer, t[j].Nummer, art); }

    /// <summary>Ein schwerer Tag: Jedes Paar, das ihn zum ersten Mal erlebt, wächst zusammen, zerstreitet sich, oder es bleibt, wie es ist (P94).</summary>
    private void SchwererTag(Tourlage lage, IEnumerable<Expeditionsteilnehmer> wer) { var t = wer.ToArray(); if (_bez is not null && t.Length > 1) Zusammenhalt.Schwer(lage, t.Select(x => x.M), _bez.R, _w, Folge, (k, w, mit) => Melde(k, k == "berg.streit" ? 18 : 17, Von(w[0]).Wo, w).Mit(mit)); }
    /// <summary>Auf der Etappe des Spielers war ein schwerer Tag.</summary>
    internal void SchwererTagUnterwegs(Tourlage lage, IEnumerable<int> wer) => SchwererTag(lage, Leute.Where(x => wer.Contains(x.Nummer)));
    /// <summary>Was zwischen den Leuten auf dieser Expedition schon war (P94, P130).</summary>
    public Zusammenhalt Zusammenhalt { get; } = new();

    /// <summary>
    /// Der Leiter hat falsch entschieden, und es ist etwas passiert (P120, P130). Der Betroffene weiß es. Die anderen erkennen es so gut, wie sie Gefahren erkennen, sonst glauben sie ihm, wenn sie ihm vertrauen.
    /// </summary>
    private void SchlechtGefuehrt(Expeditionsteilnehmer wen, Folgeart wie)
    {
        if (_bez is null || wen.Nummer == Leiter) return; if (wen.M.Lebt) Folge(wen.Nummer, Leiter, wie);
        foreach (var x in Da) if (x != wen && x.Nummer != Leiter) { bool erkennt = _w.Random() < Erkennt(x.M.Koerper.Koennen(Faehigkeit.Risiko)); if (erkennt || Jetzt(x).Vertrauen(Jetzt(Chef)) < _bez.R.UnschuldigAb) Folge(x.Nummer, Leiter, wie, _bez.R.DabeiMal); }
    }
    /// <summary>Mit Risikoeinschätzung 3 erkennt man die Hälfte, mit 5 zwei Drittel, mit 8 fast neun Zehntel und mit 10 alles (P130).</summary>
    private static double Erkennt(double risiko) { double[] x = { 0, 3, 5, 8, 10 }, y = { 0, .5, 2 / 3.0, .88, 1 }; for (int i = 1; i < 5; i++) if (risiko <= x[i]) return y[i - 1] + (y[i] - y[i - 1]) * (risiko - x[i - 1]) / (x[i] - x[i - 1]); return 1; }

    // ---- Der Arzt (P120) ------------------------------------------------------------------------------------------------------------------------

    public double Heilkunst(Expeditionsteilnehmer x) => K.Heilkunst(x.M.Koerper, x.ArztVonBeruf);
    /// <summary>Der Arzt für jemanden, nie er selbst.</summary>
    private Expeditionsteilnehmer? Arzt(Expeditionsteilnehmer ausser)
    {
        Expeditionsteilnehmer? b = null; foreach (var l in Da) if (l != ausser && l.M.Koerper.EntscheidetMit) { if (l.Nummer == ArztNummer) return l; if (b is null || Heilkunst(l) > Heilkunst(b)) b = l; } return b;
    }
    private Person AlsArzt(Expeditionsteilnehmer x) { var p = Jetzt(x); p.Koennen[(int)Faehigkeit.Ueberleben] = Heilkunst(x); return p; }

    /// <summary>Sein Tag: Er sieht bei jedem in seinem Lager nach, verbindet und schient, und sagt, wer hinunter muss.</summary>
    private void Visite()
    {
        foreach (var x in Da.ToArray())
        {
            if (x.M.Koerper.Hoehenkrankheit < P.Hoehe.GesundUnter && Koerperregeln.Schlimmste(x.M.Koerper) == Stufe.Keine) { x.Gepflegt = 0; x.RatUebergangen = false; }
            if (Arzt(x) is not { } a || a.Wo != x.Wo) continue; double kann = Heilkunst(a); var k = x.M.Koerper;
            if (k.FrostUnbemerkt && _w.Random() < .1 * kann) K.Nachsehen(k, Meldungen);
            foreach (var was in new[] { Behandlung.Verbinden, Behandlung.Schienen }) while (K.Versorge(was, a.M.Koerper, k, Jahr, Lager[0].Medizin, a.ArztVonBeruf) is { Geht: true } v) { Lager[0].Medizin -= v.Medizin; Melde("berg.versorgt", 8, x.Wo, new[] { a.Nummer, x.Nummer }).Mit(("was", was == Behandlung.Verbinden ? "verbunden" : "geschient"), ("verletzung", Schlimmstes(x)), ("kann", x.M.Koerper.Gehen.Kann)); Hilft(a, x); }
            if (Koerperregeln.HatOedem(k) && k.OedemAufgehalten < 24 && K.Versorge(Behandlung.Hoehenmedizin, a.M.Koerper, k, Jahr, Lager[0].Medizin, a.ArztVonBeruf) is { Geht: true } o) Lager[0].Medizin -= o.Medizin;
        }
    }
    /// <summary>Wer verletzt ist und trotzdem gehen muss, nimmt morgens eine Schmerztablette (P121, Nachtrag S4.4c). Der Spieler wählt selbst.</summary>
    private void NimmtSchmerztablette(Expeditionsteilnehmer x, int von, double uhr)
    {
        var k = x.M.Koerper; if (x.M.Spieler || Lager[0].Medizin < 1 || k.Schmerztabletten > 0 || !k.EntscheidetMit || !k.BrauchtSchmerztablette(L.E.R.Tabletten.SchmerzAb)) return; NimmTablette(x, Tablette.Schmerz, von, uhr);
    }
    /// <summary>Eine Tablette aus der Medizin der Expedition. Falsch, wenn keine mehr da ist.</summary>
    internal bool NimmTablette(Expeditionsteilnehmer x, Tablette was, int wo, double uhr)
    {
        var k = x.M.Koerper; if (Lager[0].Medizin < 1 || !x.M.Lebt) return false; Lager[0].Medizin--; if (was == Tablette.Schmerz) K.NimmSchmerztablette(k, Meldungen); else K.NimmAufputschmittel(k, Meldungen);
        Melde((was == Tablette.Schmerz ? k.Schmerztabletten : k.Aufputschmittel) > 1 ? "berg.tabletten_zu_viel" : "berg.tabletten", uhr, wo, new[] { x.Nummer }).Mit(("was", was), ("noch", Lager[0].Medizin)); return true;
    }
    /// <summary>Wer gepflegt wird, vergisst das nicht. Zählt je Krankheit einmal.</summary>
    private void Hilft(Expeditionsteilnehmer wer, Expeditionsteilnehmer wem) { if (wem.Gepflegt == wer.Nummer) return; wem.Gepflegt = wer.Nummer; Folge(wer.Nummer, wem.Nummer, Folgeart.Geholfen); if (wem.M.Lebt) Melde("berg.dank", 19, wem.Wo, new[] { wem.Nummer }).Mit(("helfer", wer.Nummer)); }
    /// <summary>Was der Arzt selbst raten würde: Ab Übelkeit und Schwindel oder schwer krank gehört man hinunter (P175).</summary>
    public bool ArztRaetHinunter(Expeditionsteilnehmer x) => x.Wo > 0 && x.Bekannt && x.M.Koerper.Hoehenkrankheit >= 46 && Arzt(x) is not null;
    private void MerkeRat(Dictionary<int, Tagesauftrag> heute)
    {
        foreach (var x in Da) if (ArztRaetHinunter(x)) { var a = heute[x.Nummer]; if (a.Was == Tagwerk.Hinunter || a.Nach < a.Von) continue; if (!x.RatUebergangen) Melde("berg.arzt_rat", 7, x.Wo, new[] { Arzt(x)!.Nummer }).Mit(("um_wen", x.Nummer), ("verletzung", Schlimmstes(x)), ("stufe", x.M.Koerper.Wie(Zustandsart.Hoehenkrankheit) is > Stufe.Keine and var kra ? kra : null)); x.RatUebergangen = true; }
    }
    private void RatWarRichtig(Expeditionsteilnehmer x) { if (!x.RatUebergangen) return; x.RatUebergangen = false; SchlechtGefuehrt(x, !x.M.Lebt ? Folgeart.SchlechtGefuehrtTot : Folgeart.SchlechtGefuehrtFastTot); }

    /// <summary>Lasten, die auf dem Anmarsch verloren gingen, fehlen im Basislager, Essen und Material im Verhältnis (P171: eine zufällige Last).</summary>
    internal void Verliere(double kg) { var l = Lager[0]; double ges = l.MaterialKg + l.Rationen * P.Lager.Regeln.RationKg; if (kg <= 0 || ges <= 0) return; double bleibt = Math.Max(0, 1 - kg / ges); l.MaterialKg *= bleibt; l.Rationen *= bleibt; }

    // ---- Ausrüstung (P139) ----------------------------------------------------------------------------------------------------------------------

    /// <summary>Wie Ausrüstung schlechter wird und was Flicken bringt. Ohne bleibt alles, wie es ist.</summary>
    public Abnutzung? Abnutzung { get; init; }
    private void NutzeAb(Expeditionsteilnehmer x, Etappenblick b, IReadOnlyList<Expeditionsteilnehmer> dabei, bool vorsteigen)
    {
        if (Abnutzung is not { } ab) return; void N(string teil, Geraet? g) { if (g is not null) ab.Benutze(teil, g, Heute, _w); } void Eigenes(string teil) => N(teil, x.M.Geher.Ausstattung[teil]);
        Eigenes(Teil.Steigeisen); Eigenes(Teil.Pickel); Eigenes(Teil.Suchgeraet); if (b.Steil > 0) { Eigenes(Teil.Helm); if (!vorsteigen) Eigenes(Teil.Steigklemmen); } if (!vorsteigen) return;
        if (b.Eis && b.Schwerste >= 5) Eigenes(Teil.Eisgeraete); var leute = dabei.Select(o => o.M.Geher).ToArray(); N(Teil.Seil, Ausstattung.Beste(leute, Teil.Seil)); if (b.Schwerste >= 3) N(Teil.Felssicherung, Ausstattung.Beste(leute, Teil.Felssicherung));
    }
    /// <summary>Lässt sich hier noch etwas flicken? Zu Altes bleibt angeschlagen, Kaputtes ist Müll.</summary>
    private (string Teil, Geraet Geraet)? Angeschlagenes(Expeditionsteilnehmer x) { foreach (var (t, g) in x.M.Geher.Ausstattung.Alle) if (g.Angeschlagen && Abnutzung?.ZuAlt(t, g, Jahr) != true) return (t, g); return null; }
    private string? _geflickt;
    private bool Flicke(Expeditionsteilnehmer wer)
    {
        foreach (var x in Da.OrderBy(x => x == wer ? 0 : 1).ThenByDescending(x => x.Rolle is Bergaufgabe.Gipfel or Bergaufgabe.WegVorbereiten)) if (x.Wo == wer.Wo && Angeschlagenes(x) is var (teil, g)) { if (Abnutzung is { } ab) { if (!ab.Flicke(teil, g, Jahr)) continue; } else g.Zustand = Geraetezustand.Gut; _geflickt = teil; return true; }
        return false;
    }
    /// <summary>Wem Steigeisen oder Pickel kaputtgehen, der bekommt sie von einem, der sie nicht mehr braucht (P139). Hat keiner welche übrig, bleibt er unten.</summary>
    private void ErsetzeKaputtes()
    {
        foreach (var x in Da)
        {
            bool fehlt = false; foreach (string teil in new[] { Teil.Steigeisen, Teil.Pickel }) if (x.M.Geher.Ausstattung.Kaputt(teil)) { if (Leute.FirstOrDefault(o => o != x && (o.BleibtUnten || o.Heim || !o.M.Lebt) && o.Wo == 0 && o.M.Geher.Ausstattung.Hat(teil)) is { } gibt) { x.M.Geher.Ausstattung[teil] = gibt.M.Geher.Ausstattung[teil]; gibt.M.Geher.Ausstattung[teil] = null; } else fehlt = true; }
            x.OhneAusruestung = fehlt;
        }
    }

    // ---- Was man im Basislager tun kann (P119) ---------------------------------------------------------------------------------------------------

    /// <summary>Ein anderes Team, das man besuchen kann. Was es über Wetter und Route weiß, trägt ein, wer es liefert. Ohne ist niemand da.</summary>
    public Func<Expedition, Expeditionsteilnehmer, bool>? BesucheAndere { get; set; }
    public Func<DateOnly, bool>? AndereDa { get; set; }

    /// <summary>Was man sich an einem Tag im Basislager selbst aussuchen kann, in der Reihenfolge der Liste im Konzept.</summary>
    public static readonly IReadOnlyList<Tagwerk> Lagerliste = new[] { Tagwerk.Ruhen, Tagwerk.Trainieren, Tagwerk.KleineTour, Tagwerk.Fernglas, Tagwerk.Zuschauen, Tagwerk.Erkunden, Tagwerk.Reden, Tagwerk.MutMachen, Tagwerk.StreitKlaeren, Tagwerk.KrankeVersorgen, Tagwerk.Flicken, Tagwerk.Schreiben, Tagwerk.Besuchen };

    /// <summary>Geht das heute, und wenn nicht, warum? Gewürfelt wird dabei nichts.</summary>
    /// <param name="mit">Mit wem, beim Reden, Mut machen und Vertragen. 0 heißt, ob es überhaupt mit jemandem geht.</param>
    /// <summary>Hat er einen Vertrag für ein Buch, das noch nicht fertig ist? Ohne gibt es nichts zu schreiben, bei einer einzelnen Tour also nie (Merkliste 59).</summary>
    public Func<int, bool>? SchreibtAnBuch { get; set; }
    public Lagergrund KannHeute(int wer, Tagwerk was, int mit = 0)
    {
        var x = Von(wer); if (!x.Da || x.Erkundet is not null || x.AmNachbarn) return Lagergrund.Unterwegs; if (was is Tagwerk.Ruhen or Tagwerk.Frei) return Lagergrund.Geht; var k = x.M.Koerper; bool krank = k.Hoehenkrankheit >= P.Hoehe.Kopfweh || Koerperregeln.Schlimmste(k) >= Stufe.Mittel;
        switch (was)
        {
            case Tagwerk.Reden: case Tagwerk.MutMachen: case Tagwerk.StreitKlaeren: return mit > 0 ? Mit(Von(mit)) : Da.Where(o => o != x).Select(Mit).DefaultIfEmpty(Lagergrund.NiemandDa).Min();
            case Tagwerk.Flicken: return Da.Any(o => o.Wo == x.Wo && Angeschlagenes(o) is not null) ? Lagergrund.Geht : Lagergrund.NichtsAngeschlagen;
            case Tagwerk.Fernglas: return Berg.Wetter(Heute) == Phase.Gut ? Lagergrund.Geht : Lagergrund.SchlechteSicht;       // von jedem Lager sieht man mehr (P171)
            case Tagwerk.Zuschauen: return Berg.Zugeschaut(x.M, x.Wo) >= ZuschauenBis ? Lagergrund.NichtsNeues : Berg.Wetter(Heute) == Phase.Gut ? Lagergrund.Geht : Lagergrund.SchlechteSicht;
            case Tagwerk.KrankeVersorgen: return Da.Any(o => o != x && o.Wo == x.Wo && BrauchtPflege(o)) ? Lagergrund.Geht : Lagergrund.NiemandKrank;
        }
        if (x.Wo > 0) return Lagergrund.NichtUnten;
        switch (was)
        {
            case Tagwerk.Schreiben: return SchreibtAnBuch?.Invoke(wer) == true ? Lagergrund.Geht : Lagergrund.KeinBuch;
            case Tagwerk.Besuchen: return AndereDa?.Invoke(Heute) == true && BesucheAndere is not null ? Lagergrund.Geht : Lagergrund.NiemandDa;
            case Tagwerk.Erkunden: return krank ? Lagergrund.Krank : k.Energie < Basislager.KleineTour.EnergieAb ? Lagergrund.KeineKraft : Berg.Wetter(Heute) == Phase.Sturm ? Lagergrund.Sturm : (mit > 0 ? !KannMit(Von(mit)) : !Da.Any(o => o != x && KannMit(o))) ? Lagergrund.NiemandDa : Berg.Aussicht(x.M, Heute).Count == 0 ? Lagergrund.NichtsNeues : Lagergrund.Geht;
            case Tagwerk.Trainieren: return Lager[0].Hoehe > L.TrainierenBis ? Lagergrund.ZuHoch : krank ? Lagergrund.Krank : L.DarfTrainieren(Jetzt(x), Lager[0].Hoehe, k.Hoehenkrankheit) ? Lagergrund.Geht : Lagergrund.KeineKraft;
            case Tagwerk.KleineTour: return krank ? Lagergrund.Krank : k.Energie < Basislager.KleineTour.EnergieAb ? Lagergrund.KeineKraft : Berg.Wetter(Heute) == Phase.Sturm ? Lagergrund.Sturm : Lagergrund.Geht;
            default: return Lagergrund.NichtUnten;
        }
        Lagergrund Mit(Expeditionsteilnehmer o) => !o.Da || o.Wo != x.Wo ? Lagergrund.NiemandDa : was == Tagwerk.StreitKlaeren && Streit(wer, o.Nummer) == 0 && Math.Min(Jetzt(x).Sympathie(Jetzt(o)), Jetzt(o).Sympathie(Jetzt(x))) >= 50 ? Lagergrund.KeinStreit : TagNr - _geredet.GetValueOrDefault(Gespraechspaar(was, wer, o.Nummer), -99) < Basislager.AlleTage ? Lagergrund.SchonGeredet : Lagergrund.Geht;
    }
    private static (int, int) Gespraechspaar(Tagwerk was, int a, int b) => was == Tagwerk.MutMachen ? (-Math.Max(a, 1), b) : Paar(a, b);       // Mut macht einer dem anderen, reden tun beide
    /// <summary>Krank oder verletzt ist auch, wer es nur leicht ist. Um ihn kümmern kann man sich schon dann (RED Prototyp 42).</summary>
    private bool BrauchtPflege(Expeditionsteilnehmer o) => IstKrank(o) || o.M.Koerper.Leiden.Any(l => l.Art is not (Zustandsart.Hoehenkrankheit or Zustandsart.Panik or Zustandsart.Hunger or Zustandsart.Durst));
    /// <summary>So krank oder verletzt, dass niemand ihn von sich aus höher schicken würde (RED Prototyp 18 und 92).</summary>
    public bool ZuKrankFuerOben(int wer) { var x = Von(wer); return Schwer(x) || x.M.Koerper.Hoehenkrankheit >= P.Hoehe.Kopfweh && (x.Bekannt || x.Wo == 0); }   // im Basislager sagt es schon das graue „Trainieren“, dann warnt auch der Weg nach oben (RED Prototyp 92)
    private bool IstKrank(Expeditionsteilnehmer o) => o.Bekannt || Koerperregeln.Schlimmste(o.M.Koerper) >= Stufe.Mittel;

    /// <summary>Was er tut, wenn er keinen Auftrag hat (P119): der Spieler nach seiner Dauerliste, alle anderen flicken, solange etwas angeschlagen ist, Gesellige reden oder besuchen jemanden, sonst ruhen sie.</summary>
    private Tagesauftrag Freizeit(Expeditionsteilnehmer t, ref int zuFlicken)
    {
        Tagesauftrag A(Tagwerk was, int mit = 0) => new(t.Nummer, was, t.Wo, t.Wo, Mit: mit, Frei: true);
        if (t.M.Spieler)
        {
            foreach (var was in t.Dauerliste) { if (was is Tagwerk.Reden or Tagwerk.MutMachen or Tagwerk.StreitKlaeren) { if (MitWem(t, was) is > 0 and var m) return A(was, m); } else if (KannHeute(t.Nummer, was) == Lagergrund.Geht) return A(was); } return A(Tagwerk.Ruhen);
        }
        bool muede = t.M.Koerper.Energie < Basislager.AusruhenUnter || t.Pause > 0 || t.M.Koerper.Hoehenkrankheit >= P.Hoehe.Kopfweh; if (muede) return A(Tagwerk.Ruhen);
        if (zuFlicken > 0 && t.Wo == 0) { zuFlicken--; return A(Tagwerk.Flicken); }
        if (L.DarfTrainieren(Jetzt(t), HoeheVon(t.Wo), t.M.Koerper.Hoehenkrankheit) && t.M.Wesen.Hat(Wesen.Ehrgeizig | Wesen.Diszipliniert)) return A(Tagwerk.Trainieren);
        if (t.M.Wesen.Hat(Wesen.Bescheiden) && MitWem(t, Tagwerk.StreitKlaeren) is > 0 and var st) return A(Tagwerk.StreitKlaeren, st);          // Bescheidene gehen von selbst hin
        if (t.M.Wesen.Hat(Wesen.Gesellig)) { if (MitWem(t, Tagwerk.Reden) is > 0 and var m) return A(Tagwerk.Reden, m); if (KannHeute(t.Nummer, Tagwerk.Besuchen) == Lagergrund.Geht) return A(Tagwerk.Besuchen); }
        return A(Tagwerk.Ruhen);
    }
    /// <summary>Beim Reden der, den er am liebsten mag, beim Mut machen, wem es am schlechtesten geht, beim Vertragen der ärgste Streit.</summary>
    private int MitWem(Expeditionsteilnehmer t, Tagwerk was)
    {
        int b = 0; double wert = 0; var ich = Jetzt(t); foreach (var o in Da) { if (o == t || o.Wo != t.Wo || KannHeute(t.Nummer, was, o.Nummer) != Lagergrund.Geht) continue; double w = was == Tagwerk.Reden ? ich.Sympathie(Jetzt(o)) : 101 - (was == Tagwerk.MutMachen ? o.M.Koerper.Verfassung : ich.Sympathie(Jetzt(o))); if (w > wert) (b, wert) = (o.Nummer, w); } return b;
    }

    /// <summary>Drückt er sich vor der Lagerarbeit? Das tun Undisziplinierte und Unabhängige, die dem Leiter wenig vertrauen (P119). ANNAHME: Danach fragt ihn der Leiter eine Woche lang nicht mehr.</summary>
    private bool DruecktSich(Expeditionsteilnehmer t) => !t.M.Spieler && t.Nummer != Leiter && t.M.Wesen.Hat(Wesen.Undiszipliniert | Wesen.Unabhaengig) && Jetzt(t).Vertrauen(Jetzt(Chef)) < Basislager.DrueckenVertrauenUnter;
    private bool Fragbar(Expeditionsteilnehmer t) => TagNr - t.ZuletztGedrueckt >= Basislager.AlleTage;

    /// <summary>Was einer heute im Lager tut. Gibt falsch, wenn es kein Lagertag ist.</summary>
    private bool ImLager(Expeditionsteilnehmer t, Tagesauftrag a)
    {
        if (a.Was is Tagwerk.KrankeVersorgen or Tagwerk.Flicken or Tagwerk.Fernglas or Tagwerk.Zuschauen && !a.Frei && DruecktSich(t)) { t.ZuletztGedrueckt = TagNr; t.Heute = Tagwerk.Ruhen; Melde("berg.auftrag_abgelehnt", 8, t.Wo, new[] { t.Nummer, Leiter }).Mit(("grund", "keine_lust"), ("arbeit", a.Was)); Folge(t.Nummer, Leiter, Folgeart.EgoistischGehandelt); return true; }
        switch (a.Was)
        {
            case Tagwerk.Flicken: if (Flicke(t)) Melde("berg.ausruestung_geflickt", 12, t.Wo, dazu: new[] { t.Nummer }).Mit(("ding", _geflickt)); return true;
            case Tagwerk.Fernglas: bool sieht = Berg.Fernglas(t.M, t.Wo, Heute) > 0; if (sieht) _geschaut.Add(Lager[t.Wo].Feld); Erzaehle(t); Melde("berg.fernglas", 11, t.Wo, dazu: new[] { t.Nummer }).Mit(("sieht", sieht)); if (sieht) Warnt(t); return true;
            case Tagwerk.Zuschauen: Berg.Zuschauen(t.M, t.Wo, Heute); Erzaehle(t); return true;
            case Tagwerk.Erkunden: Erkunde(t); return true;
            case Tagwerk.KrankeVersorgen: if (Da.Where(x => x.Wo == t.Wo && x != t && BrauchtPflege(x)).OrderByDescending(x => Koerperregeln.Schlimmste(x.M.Koerper)).MaxBy(x => x.M.Koerper.Hoehenkrankheit) is { } kr) { Melde("berg.versorgt", 12, t.Wo, new[] { t.Nummer, kr.Nummer }).Mit(("was", "gepflegt"), ("verletzung", Schlimmstes(kr)), ("kann", kr.M.Koerper.Gehen.Kann)); Hilft(t, kr); } return true;
            case Tagwerk.Trainieren: t.Trainingstage += Basislager.TrainierenAnteil; return true;
            case Tagwerk.Schreiben: t.Schreibtage += Basislager.SchreibtagAnteil; return true;
            case Tagwerk.Besuchen: BesucheAndere?.Invoke(this, t); return true;
            case Tagwerk.KleineTour: { var (h, hoch, last, _) = Basislager.KleineTour; double u = Lager[0].Hoehe; var s = new Stueck { Kletterer = t.Nummer, Tag = Heute, Uhr = 9, Stunden = h / 2, FeldVon = Lager[0].Feld, FeldBis = Lager[0].Feld, HoeheVon = u, HoeheBis = u + hoch, Art = Stueckart.Gehen, LastAnteil = last }; K.Bewege(t.M.Koerper, s, Berg.Luft(u + hoch / 2, Heute, 11), _w, Meldungen); if (t.M.Lebt) K.Bewege(t.M.Koerper, s with { HoeheVon = u + hoch, HoeheBis = u, Uhr = 9 + h / 2 }, Berg.Luft(u + hoch / 2, Heute, 13), _w, Meldungen); return true; }
            case Tagwerk.Reden: case Tagwerk.MutMachen: case Tagwerk.StreitKlaeren:
                if (a.Mit <= 0 || KannHeute(t.Nummer, a.Was, a.Mit) != Lagergrund.Geht) return true; var o = Von(a.Mit); _geredet[Gespraechspaar(a.Was, t.Nummer, o.Nummer)] = TagNr;
                if (a.Was == Tagwerk.Reden) { Folge(t.Nummer, o.Nummer, Folgeart.Geredet); if (t.M.Spieler && WeissMehr(o, t) || o.M.Spieler && WeissMehr(t, o)) Melde("berg.erzaehlt_vom_berg", 18, t.Wo, new[] { (t.M.Spieler ? o : t).Nummer }); Erzaehlt_(t, o); Erzaehlt_(o, t); } else if (a.Was == Tagwerk.MutMachen) { o.M.Koerper.Verfassung += Basislager.MutMachen(t.M.Koerper.Koennen(Faehigkeit.Fuehrung)); Melde("berg.mut_gemacht", 18, t.Wo, new[] { t.Nummer, o.Nummer }).Mit(("grund", Traurig(o))); } else Vertrage(t, o); return true;
        }
        return false;
    }
    /// <summary>Die Entschuldigung nimmt der andere ab Vertrauen 40 an. Sonst kann man es nach einer Woche wieder versuchen. Stolze entschuldigen sich nur bei engen Freunden, Bescheidene immer (P297). Tut es der eine nicht, tut es vielleicht der andere. Der Spieler hat es sich schon selbst überlegt.</summary>
    private void Vertrage(Expeditionsteilnehmer a, Expeditionsteilnehmer b)
    {
        bool Will(Expeditionsteilnehmer x, Expeditionsteilnehmer y) => Beziehungsregeln.EntschuldigtSich(x.M.Wesen, Jetzt(x).Sympathie(Jetzt(y))); if (!a.M.Spieler && (!Will(a, b) || b.M.Wesen.Hat(Wesen.Bescheiden) && !a.M.Wesen.Hat(Wesen.Bescheiden))) { if (b.M.Spieler || !Will(b, a)) { if (!Will(a, b)) return; } else (a, b) = (b, a); }
        string worum = Zusammenhalt.Worum(a.Nummer, b.Nummer) is { } w ? Bergangaben.Wort(w) : "alter_streit"; if (Jetzt(b).Vertrauen(Jetzt(a)) < Basislager.StreitVertrauenAb) { Melde("berg.entschuldigung_abgelehnt", 19, a.Wo, new[] { a.Nummer, b.Nummer }).Mit(("grund", worum)); return; } Zusammenhalt.Vertragen(a.Nummer, b.Nummer); Folge(a.Nummer, b.Nummer, Folgeart.StreitGeklaert); Melde("berg.vertragen", 19, a.Wo, new[] { a.Nummer, b.Nummer }).Mit(("grund", worum));
    }

    /// <summary>Wer nur Mitglied ist, darf heimgehen, wenn der Weg nicht zu weit ist (P78, P181). Ohne guten Grund zählt es wie egoistisch gehandelt.</summary>
    public (bool Ja, Heimgrund Grund) GehHeim(int wer, bool begleitung = false)
    {
        var x = Von(wer); if (x.Wo > 0) return (false, Heimgrund.KrankNichtAllein); var r = L.KannHeim(Jetzt(x), Gehtage, begleitung, Lager[0].Rationen, 1, 0, x.M.Koerper.Hoehenkrankheit); if (!r.Ja) return r;
        bool grund = GuterGrund(x) || L.MachtNochMit(Jetzt(x), Jetzt(Chef)) >= Mitmachen.BleibtUnten; if (!grund) foreach (var o in Da.Where(o => o != x)) Folge(wer, o.Nummer, Folgeart.EgoistischGehandelt, o.Nummer == Leiter ? 1 : _bez?.R.DabeiMal ?? 1);
        x.Heim = true; Lager[0].Rationen = Math.Max(0, Lager[0].Rationen - Gehtage); Melde("berg.heimgehen", 9, 0, new[] { wer }).Mit(("grund", Heimwort(x))); return r;
    }
    private bool GuterGrund(Expeditionsteilnehmer x) => x.M.Koerper.Energie < Basislager.AusruhenUnter || x.M.Koerper.Hoehenkrankheit >= P.Hoehe.Kopfweh || Koerperregeln.Schlimmste(x.M.Koerper) >= Stufe.Mittel;

    // ---- Lage ansehen (P78, P176) -----------------------------------------------------------------------------------------------------------------

    /// <summary>Haben sie Funk? Ohne weiß man unten nur, was einer erzählt, der herunterkommt.</summary>
    public bool Funk { get; set; }
    /// <summary>Haben sie den Wetterbericht im Radio? Sonst sehen sie nur den Himmel.</summary>
    public bool Wetterbericht { get => _quelle != Welt.Wetterquelle.NurHimmel; set => Quelle = value ? Welt.Wetterquelle.Radio : Welt.Wetterquelle.NurHimmel; }
    /// <summary>Woher sie wissen, wie das Wetter wird: vom Himmel, aus dem Radio oder von einem eigenen Wetterdienst (P80).</summary>
    public Welt.Wetterquelle Quelle { get => _quelle; set { _quelle = value; if (Berg is Expeditionskarte k) k.Quelle = value; } }
    private Welt.Wetterquelle _quelle;
    /// <summary>
    /// Womit sie losziehen (P176, EICHEN-L), solange niemand etwas anderes gewählt hat. ANNAHME: Funk nehmen Expeditionen ab der Zahl in expedition.json oder mit einem vorsichtigen Leiter, den Wetterbericht alle außer leichten Zweierteams ohne Vorsicht.
    /// </summary>
    internal Expedition Geruestet()
    {
        bool vorsichtig = Chef.M.Wesen.Hat(Wesen.Vorsichtig); int n = Leute.Count(x => !x.Hochtraeger && x.M.Lebt && !x.Heim && x.Vermisst is null); Funk = n >= Basislager.FunkAbLeuten || vorsichtig; Wetterbericht = Welt.Vorhersage.Ausruestung(n, vorsichtig) == Welt.Wetterquelle.Radio; return this;
    }
    /// <summary>So oft kommt ein Funkspruch durch, je nach Jahr.</summary>
    public double FunkKommtDurch { get; init; } = .62;
    /// <summary>Kommt die Meldung eines Abends durch? Jede hat mehrere Versuche, und im Sturm ist jeder halb so gut (FIX-15 F30).</summary>
    public double FunkChance(bool sturm) => 1 - Math.Pow(1 - FunkKommtDurch * (sturm ? .5 : 1), L.Funkversuche);

    /// <summary>Abends wird gefunkt, jede Meldung bis zu viermal versucht. Wer unten ist, erzählt selbst, auch von den Lagern, aus denen er kommt.</summary>
    private void Melden(IReadOnlyDictionary<int, int> morgens)
    {
        void Lagerstand(int i) { var l = Lager[i]; l.Gemeldet = (TagNr, l.Rationen, Da.Count(x => x.Wo == i), l.Steht); } Lagerstand(0); double p = FunkChance(Berg.Wetter(Heute) == Phase.Sturm);
        if (Funk && Da.Any() && Da.All(x => x.Wo > 0) && morgens.Values.Any(w => w == 0)) Melde("berg.posten_frei", 19, 0).Mit(("posten", "funker"), ("grund", "alle_oben"));          // am Funk im Basislager sitzt keiner mehr (P243)
        bool gemeldet = false; for (int i = 1; i <= Letztes; i++) { bool jemand = Da.Any(x => x.Wo == i), sagt = Funk && jemand && _w.Random() < p; if (!sagt && Da.Any(x => x.Wo < i && morgens.GetValueOrDefault(x.Nummer) >= i && x.Wo == 0)) sagt = true; if (Funk && jemand && !sagt && TagNr - Lager[i].Gemeldet.Tag == 2) Melde("berg.funk_nichts_von_ihnen", 20, 0).Mit(("von_lager", i), ("tage", 2)); if (sagt && Funk && jemand && !gemeldet) { /* ohne Gerät meldet sich keiner (RED Prototyp 43) */ gemeldet = true; Melde("berg.funk_meldung", 19, i).Mit(("was", Da.Any(x => x.Wo == i && IstKrank(x)) ? "krank" : morgens.Values.All(w => w != i) ? "ankunft" : Berg.Wetter(Heute) != Phase.Gut ? "wetter" : "alles_gut"), ("leute", Da.Count(x => x.Wo == i))); } if (sagt) Lagerstand(i); if (sagt && jemand) foreach (var x in Da) if (x.Wo == i) (x.GemeldetWo, x.GemeldetAm) = (i, TagNr); }
        foreach (var x in Leute) if (x.Wo == 0) (x.GemeldetWo, x.GemeldetAm) = (0, TagNr);
        Sehen();
    }
    /// <summary>Was man heute im Basislager weiß.</summary>
    /// <param name="fuer">Wer es sich ansieht. Seine Risikoeinschätzung hilft bei der Vorhersage.</param>
    public Lagebild Lage(int fuer)
    {
        var x = Von(fuer); var auf = Vorschlag().ToDictionary(a => a.Wer); DateOnly T(int n) => Beginn.AddDays(n);
        return new(Heute, Lager.Select((l, i) => { var g = i == x.Wo ? (Tag: TagNr, l.Rationen, Leute: Da.Count(o => o.Wo == i), Stand: l.Steht) : l.Gemeldet; return new Lagerblick(i, l.Hoehe, g.Stand, i == 0 || l.Steht ? 1 : Math.Clamp(l.Weg / Math.Max(1e-9, P.Aufbau.Wegtage(Berg.Etappe(i - 1, Heute, false))), 0, 1), g.Rationen, /* im Basislager essen alle, weiter oben nur, wer dort ist. Ist dort niemand, zählt, wie viele dort Platz haben (RED Prototyp 68) */ g.Rationen / Math.Max(1, i == 0 ? Da.Count() : g.Leute > 0 ? g.Leute : Math.Min(Da.Count(), Schlafplaetze(i))), g.Leute, T(g.Tag)); }).ToArray(),
            Berg.Vorhersage(Heute, 5, x.M.Koerper.Koennen(Faehigkeit.Risiko)), Leute.Where(o => !o.Heim).Select(o => { bool da = o.Wo == x.Wo; return new Leuteblick(o.Nummer, da ? o.Wo : o.GemeldetWo, da ? Heute : T(o.GemeldetAm), auf.TryGetValue(o.Nummer, out var a) ? a : null, o.Bekannt || o == x ? o.M.Koerper.Hoehenkrankheit : 0, Koerperregeln.Schlimmste(o.M.Koerper), o.M.Lebt); }).ToArray(), TageUebrig, Lager[0].Medizin);
    }

    // ---- Weiter, bis etwas passiert (P78) ------------------------------------------------------------------------------------------------------------

    /// <summary>Ruft jemand von außen um Hilfe, etwa ein anderes Team am selben Berg?</summary>
    public Func<DateOnly, bool>? Notruf { get; set; }
    private sealed record Merkzettel(bool GutesWetter, Dictionary<int, int> Wo, HashSet<int> Krank, HashSet<int> Not, bool EssenKnapp, HashSet<int> Tote, bool[] LagerDa);
    /// <summary>Wer oben nicht mehr weiterkann, so wie es auch bei den eigenen Leuten das Vorspulen anhält.</summary>
    internal IEnumerable<int> InNot() => Da.Where(x => x.Wo > 0 && Schwer(x)).Select(x => x.Nummer);
    private Merkzettel Merke() => new(WetterWirdGut(), Leute.ToDictionary(x => x.Nummer, x => x.Wo), Da.Where(x => IstKrank(x) && Weiss(x)).Select(x => x.Nummer).ToHashSet(), Da.Where(x => x.Wo > 0 && Schwer(x) && Weiss(x)).Select(x => x.Nummer).ToHashSet(), Lager.Sum(l => l.Rationen) < Da.Count() * TageUebrig, Leute.Where(x => !x.M.Lebt).Select(x => x.Nummer).ToHashSet(), Lager.Select(l => l.Steht).ToArray());
    private bool WetterWirdGut() => Berg.Vorhersage(Heute, Basislager.WetterTageGut + 1, Hier.M.Koerper.Koennen(Faehigkeit.Risiko)).Skip(1).All(p => p == Phase.Gut);
    private Expeditionsteilnehmer Hier => Da.FirstOrDefault(x => x.M.Spieler) ?? Chef;
    private bool Weiss(Expeditionsteilnehmer x) => x.Wo == Hier.Wo || x.GemeldetAm >= TagNr - 1;

    /// <summary>Was jetzt schon ansteht, bevor der nächste Tag beginnt: eine Frage, ein Auftrag für den Spieler oder das Ende.</summary>
    public IReadOnlyList<Haltegrund> StehtAn()
    {
        var r = new List<Haltegrund>(); if (Stand != Expeditionsstand.Laeuft) { r.Add(Haltegrund.Ende); return r; } if (LagerFrage is not null || AlleinFrage || MitmachFrage is not null || Bebenfrage is not null || EssenFrage() || Sturmfrage is not null && _sturmGefragt != TagNr || Gipfelfrage is not null || Seilfrage is not null) r.Add(Haltegrund.Frage);
        if (Da.FirstOrDefault(x => x.M.Spieler) is { } ich && Vorschlag().FirstOrDefault(a => a.Wer == ich.Nummer) is { Wer: > 0, Frei: false } a && (a.Nach != a.Von || a.Was is Tagwerk.Runde || ich.Nummer != Leiter && a.Was is not (Tagwerk.Ruhen or Tagwerk.Frei))) r.Add(Haltegrund.Auftrag); return r;
    }
    /// <summary>
    /// Überspringt ruhige Tage. Der Spieler tut dabei, was auf seiner Dauerliste steht. Hält an, wenn etwas ansteht, und sagt, warum.
    /// </summary>
    /// <param name="auftragAnnehmen">Den Auftrag von heute hat er schon gesehen und macht ihn mit, gerechnet wird er dann grob wie bei allen anderen.</param>
    public (IReadOnlyList<Haltegrund> Gruende, int Tage) Weiter(bool auftragAnnehmen = false, int hoechstens = 200)
    {
        for (int tage = 0; ; tage++)
        {
            var an = StehtAn(); if (an.Count > 0 && !(tage == 0 && auftragAnnehmen && an.All(g => g == Haltegrund.Auftrag)) || tage >= hoechstens) { if (an.Contains(Haltegrund.Frage)) _sturmGefragt = TagNr; return (an, tage); }
            var v = Merke(); if (TagRechnen is { } rechnen) rechnen(); else Tag(); var r = Gruende(v);
            if (r.Count > 0) { r.AddRange(StehtAn().Where(g => !r.Contains(g))); if (r.Contains(Haltegrund.Frage)) _sturmGefragt = TagNr; return (r, tage + 1); }
        }
    }
    /// <summary>Wen und was die Gründe von zuletzt betreffen (FIX-13, Fund 27, vorher hieß es nur „jemand“ und „ein Lager“).</summary>
    public IReadOnlyDictionary<Haltegrund, Haltangabe> Haltangaben => _angaben; private readonly Dictionary<Haltegrund, Haltangabe> _angaben = new();
    /// <summary>Von diesen weiß man unten schon, dass sie oben waren.</summary>
    private readonly HashSet<int> _gipfelGesagt = new();
    /// <summary>Was seit gestern passiert ist und ein Anhalten wert ist.</summary>
    private List<Haltegrund> Gruende(Merkzettel v)
    {
        _angaben.Clear(); var n = Merke(); var r = new List<Haltegrund>(); void Halt(Haltegrund g, IEnumerable<int>? wer = null, int lager = -1) { r.Add(g); _angaben[g] = new((wer ?? Array.Empty<int>()).ToArray(), lager); }
        if (!n.Tote.SetEquals(v.Tote)) Halt(Haltegrund.Todesfall, n.Tote.Except(v.Tote)); if (Enumerable.Range(1, Math.Max(0, Math.Min(v.LagerDa.Length, n.LagerDa.Length) - 1)).Where(i => v.LagerDa[i] && !n.LagerDa[i]).ToArray() is { Length: > 0 } weg) Halt(Haltegrund.LagerWeg, null, weg[0]);
        if (n.Not.Except(v.Not).ToArray() is { Length: > 0 } not) Halt(Haltegrund.Notruf, not); if (Notruf?.Invoke(Heute) == true && !r.Contains(Haltegrund.Notruf)) Halt(Haltegrund.Notruf); if (n.Krank.Except(v.Krank).ToArray() is { Length: > 0 } krank) Halt(Haltegrund.JemandKrank, krank);
        // Oben war jemand, und hier weiß man es: über Funk, oder weil er es selbst erzählt (Fund 26, vorher sprang das Vorspulen darüber)
        var oben = Leute.Where(x => x.WarOben && !_gipfelGesagt.Contains(x.Nummer) && (Funk || x.M.Spieler || !x.Da || Weiss(x))).ToArray(); foreach (var x in oben) _gipfelGesagt.Add(x.Nummer); if (oben.Any(x => !x.M.Spieler)) Halt(Haltegrund.Gipfel, oben.Select(x => x.Nummer));
        if (n.GutesWetter && !v.GutesWetter) Halt(Haltegrund.GutesWetter); if (Hier.Wo == 0 && Da.Where(x => x.Wo == 0 && v.Wo[x.Nummer] > 0 && x != Hier).Select(x => x.Nummer).ToArray() is { Length: > 0 } zurueck) Halt(Haltegrund.GruppeZurueck, zurueck); if (n.EssenKnapp && !v.EssenKnapp) Halt(Haltegrund.EssenKnapp);
        if (Nachgerechnet is { Reicht: false } nr && nr.Tag == TagNr && Hier.Nummer == Leiter && Stand == Expeditionsstand.Laeuft) Halt(Haltegrund.ZeitReichtNicht); return r;
    }
    /// <summary>So wird ein Tag gerechnet, wenn der Spielkern noch etwas dazu tut, etwa Notfälle und das Speichern (P72, P325).</summary>
    public Action? TagRechnen { get; set; }
}
