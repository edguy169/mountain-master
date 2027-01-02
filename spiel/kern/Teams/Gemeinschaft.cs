using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Gefahren;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Welt;
using Bergereignis = MountainMaster.Kern.Entscheiden.Bergereignis;

namespace MountainMaster.Kern.AndereTeams;

/// <summary>
/// Alle Teams an einem Berg auf einer gemeinsamen Uhr (P116). Immer ist die Gruppe dran, deren Uhr am weitesten zurück ist, deshalb ist keine der anderen je einen Tag voraus. Spur, Seile, Lager und Schnee haben alle gemeinsam.
/// </summary>
public sealed partial class Gemeinschaft
{
    public Teamregeln R { get; } public Vorausschau V { get; } public Entscheidung E { get; } public Leiterregeln L { get; } public Erzaehlregeln Reden { get; } public Akklimatisierungsplaner Hoehe { get; }
    private readonly Unterwegs _u; private readonly Gelaende _g; private readonly WeltAmBerg _welt; private readonly Zufall _w;
    public List<Team> Teams { get; } = new();
    public Team? Spieler { get; private set; }
    public List<Verbund> Zusammen { get; } = new();
    public List<Firmenteam> Firmen { get; } = new();
    /// <summary>Eine Frage der anderen an den Spieler. Bis zur <see cref="Antworte"/> steht die Uhr. Wer die Tour überspringt, wird nicht gefragt, dann entscheidet sein Kletterer selbst wie alle.</summary>
    public Teamfrage? Frage => _fragen.Count > 0 ? _fragen[0] : null;
    private readonly List<Teamfrage> _fragen = new();
    private bool FragtIhn(Berggruppe g) => Spieler?.Tour is { } t && t.Spielweise != Spielweise.Ueberspringen && t.Gruppen.Contains(g) && g.Lebende.Any(l => l.Spieler && l.Koerper.EntscheidetMit);
    public void Antworte(bool ja)
    {
        if (Frage is not { } f) throw new InvalidOperationException("Es hat niemand gefragt"); _fragen.RemoveAt(0); if (f.Art == Teamfragenart.Steine) { Steingesagt?.Invoke(f, ja); return; }
        if (f.Gruppe.Stand != Gruppenstand.Unterwegs || f.Ihre.Stand != Gruppenstand.Unterwegs) return; var t = Spieler!;
        if (f.Art is Teamfragenart.Vorbei or Teamfragenart.Vorlassen) { var (hinten, vorn) = f.Art == Teamfragenart.Vorbei ? (f.Gruppe, f.Ihre) : (f.Ihre, f.Gruppe); _eng[Engpaar(hinten, vorn, f.Da)] = ja; return; }
        if (f.Art == Teamfragenart.Zusammen) { if (ja) Verbinde(t, f.Gruppe, f.Andere, f.Ihre, f.Seil); else if (!SindZusammen(f.Gruppe, f.Ihre)) { t.Tour!.Melde(f.Gruppe, "berg.getrennt_weiter").Mit(Andere(f.Andere, f.Ihre)).Mit(("grund", "wir_wollen_nicht")); f.Andere.Tour!.Melde(f.Ihre, "berg.getrennt_weiter").Mit(Andere(t, f.Gruppe)).Mit(("grund", "andere_wollen_nicht")); } return; }
        if (f.Ihre.Not is null) return; if (!ja) { f.Andere.Tour!.Melde(f.Ihre, "berg.hilfe_verweigert", new[] { t.Sprecher(f.Gruppe).Nummer }); return; }
        // Ab jetzt hängt alles an der Tour des Spielers: Trupp, Ausrüstung, der Weg dorthin und was er dort tut (RETTUNG Punkt 4)
        var h = t.Tour!.Verlauf; var gaeste = f.Ihre.Leute.ToList(); var v = new Verbund { TeamA = t, A = t.Tour.Uebernimm(f.Ihre), TeamB = f.Andere, B = f.Ihre, Fest = true, Hilft = true, Gaeste = gaeste }; (v.Stuecke, v.Gipfel, v.Vorfaelle, v.Rasten) = (h.Stuecke.Count, h.Gipfel.Count, h.Vorfaelle.Count, h.Rasten.Count);
        f.Andere.Vertreter = f.Andere.Sprecher(v.A); if (_wo.Remove(f.Ihre, out var platz)) Raeume(platz); Bergtour.GehtMit(f.Ihre); Zusammen.Add(v); Geholfen++; t.Tour.BieteHilfeAn(f.Gruppe, v.A, true); V.Vergiss();
    }
    /// <summary>Der Spieler überspringt, und eine Frage steht noch offen: Sein Kletterer wägt ab wie jeder andere Leiter.</summary>
    public void AntworteSelbst()
    {
        if (Frage is not { } f) throw new InvalidOperationException("Es hat niemand gefragt"); var t = Spieler!; if (f.Art is Teamfragenart.Vorbei or Teamfragenart.Vorlassen or Teamfragenart.Steine) { Antworte(f.Seil); return; } if (f.Art == Teamfragenart.Zusammen) { Antworte(f.Gruppe.Stand == Gruppenstand.Unterwegs && f.Ihre.Stand == Gruppenstand.Unterwegs && WollenZusammen(t, f.Gruppe, f.Andere, f.Ihre) is { Ja: true }); return; }
        if (f.Gruppe.Stand != Gruppenstand.Unterwegs || f.Ihre.Stand != Gruppenstand.Unterwegs || f.Ihre.Not is null || f.Andere.Tour!.RuftAndere(f.Ihre, Kraeftig(t, f.Gruppe).ToArray(), f.Da) is null) { Antworte(false); return; }
        _fragen.RemoveAt(0); Aufbruch(f.Andere, f.Ihre, _ => f.Kraft);
    }
    /// <summary>Was geschieht, wenn er es zugibt oder sich herausredet.</summary>
    internal Action<Teamfrage, bool>? Steingesagt;
    /// <summary>Der Spieler hat Steine losgetreten. Er sagt selbst, ob er es zugibt. Falsch, wenn er nicht gefragt wird.</summary>
    internal bool FragtNachSteinen(Berggruppe seine, Bergtour tour, Berggruppe getroffene, int wen, bool gaebeZu) { if (Steingesagt is null || !FragtIhn(seine) || Teams.Find(t => ReferenceEquals(t.Tour, tour)) is not { } team) return false; _fragen.Add(new(Teamfragenart.Steine, seine, team, getroffene, gaebeZu, wen, getroffene.Jetzt)); return true; }
    /// <summary>Etwas ist gerechnet, für die Anzeige und die Prüfungen.</summary>
    public Action<Team, Berggruppe>? NachSchritt { get; set; }
    internal Func<Berggruppe, (Weg Weg, int Stelle)?>? Umweg; internal Func<bool, int>? Namenloser; internal Func<Firmenteam, IExpeditionsberg?>? Firmenberg; internal Action<Team>? Fort;
    private int _naechstes = 1; private readonly Dictionary<int, Team> _teamVon = new();
    public DateOnly Heute { get; internal set; }

    public Gemeinschaft(Teamregeln r, Vorausschau v, Entscheidung e, Leiterregeln l, Erzaehlregeln erzaehlt, Akklimatisierungsplaner hoehe, Zufall w)
    {
        R = r; V = v; E = e; L = l; Reden = erzaehlt; Hoehe = hoehe; _w = w; _u = v.U; _welt = _u.Welt; _g = _welt.Gelaende;
        _u.Losgetreten = Losgetreten; v.DarfAnsSeil = DarfAnsSeil; v.FremdesZelt = FremdesZelt; v.HuetteVoll = HuetteVoll;
    }
    /// <summary>Niemand sonst ist mehr da.</summary>
    internal void Schluss() { if (_u.Losgetreten == Losgetreten) _u.Losgetreten = null; V.DarfAnsSeil = null; V.FremdesZelt = null; V.HuetteVoll = null; foreach (var t in Teams) Loest(t); }
    private static void Loest(Team t) { foreach (var l in t.Leute) l.Steht = null; if (t.Tour is { } x) { x.Besetzt = null; x.SeilVon = null; x.Rettung?.Andere.RemoveAll(a => a is Teamhelfer); } }

    /// <summary>Ein Team ist jetzt am Berg.</summary>
    internal Team Nimm(Team t)
    {
        Teams.Add(t); _naechstes = Math.Max(_naechstes, t.Nr + 1); if (t.Art == Teamart.Spieler) Spieler = t; foreach (var l in t.Leute) { _teamVon[l.Nummer] = t; l.Steht = nr => Naehe(l.Nummer, nr); }
        if (t.Tour is { } x) { if (x.Rettung is { } r && !r.Andere.OfType<Teamhelfer>().Any()) { r.Andere.Add(new Teamhelfer(this, t)); r.Nachbarn = g => Teams.Where(o => o.Tour is not null && o != t).SelectMany(o => o.Tour!.Gruppen).Where(o => o.Stand == Gruppenstand.Unterwegs && o.Leute.All(l => !l.Spieler)); } x.Besetzt = g => Besetzt(t, g); x.SeilVon = (g, st) => SeilHerkunft(t, st); if (t != Spieler) x.Umweg = SuchtUmweg; }
        return t;
    }
    /// <summary>
    /// Die Expedition des Spielers ist in der Welt ein Team wie jedes andere: Ihre Seile und Zelte gehören ihr, und die anderen müssen fragen (WM-FUNDE 1, FIX-15 C F24). Ihren Tag rechnet sie selbst, und gespeichert ist sie schon an ihrer Stelle.
    /// </summary>
    internal const int MeineNr = -2;
    private Team? _meine;
    private bool Zusammen_(Team a, Team b) => _meine is not null && (a == _meine && b == Spieler || b == _meine && a == Spieler);
    internal void SetzeMeine(Team? neu)
    {
        if (ReferenceEquals(_meine?.Expedition, neu?.Expedition)) return; if (_meine is { } alt) { Teams.Remove(alt); foreach (var k in _erlaubt.Keys.Where(k => neu is null && (k.Von == MeineNr || k.Wer == MeineNr)).ToArray()) _erlaubt.Remove(k); } _meine = neu; if (neu is null) return;
        if (!_seile.ContainsValue(MeineNr)) MerkeSeile(null);        // was schon hing, gehört niemandem
        Teams.Add(neu); V.Vergiss();
    }
    /// <summary>Was die Expedition des Spielers heute an Seilen gelegt hat, gehört ihr.</summary>
    internal void MerkeMeineSeile() { if (_meine is not null) MerkeSeile(_meine); }
    /// <summary>Ohne die Expedition des Spielers, sie steht im Spielstand an ihrer eigenen Stelle.</summary>
    internal System.Text.Json.Nodes.JsonObject SpeichereOhneMeine() { int wo = _meine is null ? -1 : Teams.IndexOf(_meine); if (wo >= 0) Teams.RemoveAt(wo); try { return Speichern(); } finally { if (wo >= 0) Teams.Insert(wo, _meine!); } }
    /// <summary>Wer im selben Team ist, zählt als Team, wen man schon kennt, als Bekannter, alle anderen sind Fremde (P170).</summary>
    private Naehe Naehe(int wer, int zu) => _teamVon.TryGetValue(wer, out var a) && _teamVon.TryGetValue(zu, out var b) && a != b ? KenntSich?.Invoke(wer, zu) == true ? Entscheiden.Naehe.Bekannter : Entscheiden.Naehe.Fremder : Entscheiden.Naehe.Team;
    /// <summary>Dieses Team holt jemand weg, seine Uhr bleibt stehen (FIX-9).</summary>
    internal void Entlasse(Bergtour tour)
    {
        if (Teams.Find(t => ReferenceEquals(t.Tour, tour)) is not { } alt || alt == Spieler) return; foreach (var v in Zusammen.Where(v => v.TeamA == alt || v.TeamB == alt).ToArray()) Trenne(v); _fragen.RemoveAll(f => f.Andere == alt); Loest(alt); Teams.Remove(alt); foreach (var l in alt.Leute) _teamVon.Remove(l.Nummer); foreach (var g in tour.Gruppen) { if (_wo.Remove(g, out var b)) Raeume(b); _laesstVor.Remove(g); } V.Vergiss();
    }
    internal Func<int, int, bool>? KenntSich;
    internal int NaechsteNr => _naechstes;
    /// <summary>Die Tour des Spielers beginnt oder ist zu Ende.</summary>
    internal void SetzeSpieler(Team? neu)
    {
        if (Spieler is { } alt)
        {
            foreach (var v in Zusammen.Where(v => v.TeamA == alt || v.TeamB == alt).ToArray()) Trenne(v); _fragen.Clear(); Teams.Remove(alt); foreach (var l in alt.Leute) _teamVon.Remove(l.Nummer); foreach (var g in alt.Tour!.Gruppen) { if (_wo.Remove(g, out var b)) Raeume(b); _laesstVor.Remove(g); } Loest(alt); Spieler = null;
        }
        if (neu is not null) Nimm(neu); V.Vergiss();
    }

    // ---- Die gemeinsame Uhr ----------------------------------------------------------------------------------------------------------------------------

    /// <summary>Die Gruppen, die gerade unterwegs sind.</summary>
    public IEnumerable<(Team Team, Berggruppe Gruppe)> Unterwegs => Teams.Where(t => t.Tour is not null).SelectMany(t => t.Tour!.Gruppen.Where(g => g.Stand == Gruppenstand.Unterwegs).Select(g => (t, g)));
    private static Berggruppe? Naechste(Bergtour t) { Berggruppe? g = null; foreach (var x in t.Gruppen) if (x.Stand == Gruppenstand.Unterwegs && (g is null || x.Jetzt < g.Jetzt)) g = x; return g; }

    private bool SpielerGefragt => Spieler?.Tour is { } t && (t.Frage is not null || t.Notfrage is not null) || Frage is not null;
    /// <summary>Ein Schritt der Gruppe, deren Uhr am weitesten zurück ist. Falsch, wenn niemand mehr unterwegs ist oder der Spieler gefragt wird.</summary>
    /// <param name="bis">Weiter wird nicht gerechnet.</param>
    public bool Schritt(DateTime? bis = null)
    {
        if (SpielerGefragt) return false;
        Team? t = null; Berggruppe? g = null; foreach (var x in Teams) if (x.Tour is { } tour && Naechste(tour) is { } y && (g is null || y.Jetzt < g.Jetzt)) (t, g) = (x, y);
        if (t is null || g is null || bis is { } b && g.Jetzt >= b) return false;
        Entfernung(t, g); if (t.Fern) RechneEtappe(t, g); else Rechne(t, g, true);
        return !SpielerGefragt;
    }
    /// <summary>Rechnet alle bis zu dieser Zeit. Falsch, wenn vorher der Spieler gefragt wird.</summary>
    public bool LaufeBis(DateTime bis) { while (Schritt(bis)) { } return !SpielerGefragt; }

    /// <summary>Wer weit weg vom Spieler ist und nicht am selben Berg, wird gröber gerechnet. Kommt er dazu, gilt, was bis dahin war, und ab da wird genau gerechnet (P93).</summary>
    private void Entfernung(Team t, Berggruppe g)
    {
        if (t == Spieler) return; bool fern;
        if (WeitWeg is { } w) fern = w(t); else { if (Spieler is not { Tour: { } s } sp) return; fern = t.Ziel != sp.Ziel; if (fern) foreach (var x in s.Gruppen) if (Abstand(x.Feld, g.Feld) < R.FernAbM) { fern = false; break; } }
        if (fern != t.Fern) SetzeFern(t, fern);
    }
    /// <summary>Eine Gruppe weit weg vom Spieler ist ihre Route bis oben gegangen.</summary>
    public Action<Team, DateOnly>? FernDurch { get; init; }
    /// <summary>Wer als weit weg zählt. Ohne Angabe entscheidet die Entfernung zum Spieler.</summary>
    public Func<Team, bool>? WeitWeg { get; set; }
    private static void SetzeFern(Team t, bool fern) => t.Fern = fern;
    /// <summary>So oft wurde nach einem Umweg gesucht, das ist das Teuerste an einem Tag am Berg.</summary>
    public int Umwegsuchen { get; private set; }
    private readonly Dictionary<Berggruppe, (Weg Weg, int Stelle, int Tag, (Weg Weg, int Stelle)? Was)> _umwege = new();

    /// <summary>
    /// Ein Umweg kostet viel Rechenzeit. Deshalb gilt das Ergebnis am selben Tag weiter, bis sie an der Stelle vorbei sind, an der er abzweigt. Hat die Suche nichts gefunden, gäbe es weiter oben nur noch weniger. Neu gesucht wird, wenn ihnen jemand etwas über den Berg erzählt hat. Für den Spieler wird immer gesucht.
    /// </summary>
    private (Weg, int)? SuchtUmweg(Berggruppe g)
    {
        int tag = DateOnly.FromDateTime(g.Jetzt).DayNumber;
        if (_umwege.TryGetValue(g, out var u) && ReferenceEquals(u.Weg, g.Weg) && u.Tag == tag)
        {
            if (u.Stelle == g.Stelle) return u.Was; if (u.Stelle < g.Stelle) { if (u.Was is not { } alt) return null; if (NochDavor(g, alt.Weg) is { } hier) return (alt.Weg, hier); }
        }
        Umwegsuchen++; var w = Umweg?.Invoke(g); _umwege[g] = (g.Weg, g.Stelle, tag, w); return w;
    }
    /// <summary>Die Stelle auf dem Umweg, an der sie gerade stehen, null wenn er schon hinter ihnen abzweigt.</summary>
    private static int? NochDavor(Berggruppe g, Weg um)
    {
        int n = 0; foreach (var s in g.Weg.Stellen) { if (n >= um.Stellen.Count || um.Stellen[n].FeldVon != s.FeldVon) break; if (n == g.Stelle) return n; n++; }
        return null;
    }

    private double Abstand(int a, int b) { double x = _g.X[a] - _g.X[b], y = _g.Y[a] - _g.Y[b], z = _g.Z[a] - _g.Z[b]; return Math.Sqrt(x * x + y * y + z * z); }

    private void Rechne(Team t, Berggruppe g, bool nah)
    {
        var tour = t.Tour!; int stuecke = tour.Verlauf.Stuecke.Count, meldungen = tour.Ereignisse.Count, stelle = g.Stelle, haken = _u.Fixseile.Anzahl; var weg = g.Weg; var beginn = g.Jetzt; double plan = stelle < weg.Stellen.Count ? (g.Plan.StundenAb[stelle] - g.Plan.StundenAb[stelle + 1]) / Math.Max(20, weg.Stellen[stelle].LaengeM) * 100 : 0; _reserviert = null;
        if (t == Spieler) UeberIhnen(t, g); tour.Schritt(); if (t == Spieler) AltesLager(t, g);
        Merke(t, g, tour, stuecke, beginn, plan); if (_u.Fixseile.Anzahl != haken) MerkeSeile(t);
        for (int i = meldungen; i < tour.Ereignisse.Count; i++) Gefahr(t, g, weg, stelle, tour.Ereignisse[i]);
        foreach (var x in tour.Gruppen) if (!_teamVon.ContainsKey(x.Leute.Count > 0 ? x.Leute[0].Nummer : 0)) foreach (var l in x.Leute) _teamVon[l.Nummer] = t;
        PruefeNot(t, g);
        PruefeVerbund(t, g, weg, stelle); if (nah && g.Stand == Gruppenstand.Unterwegs) Begegne(t, g); if (g.ObenUm is not null && g.Abwaerts && !g.Umgekehrt && ReferenceEquals(weg, g.Auf)) WarZuerstOben(t, g);
        if (t.Art != Teamart.Spieler) { tour.Ereignisse.Clear(); tour.Meldungen.Clear(); }          // gelesen wird nur, was der Spieler mitbekommt
        NachSchritt?.Invoke(t, g);
    }

    /// <summary>Klettert jemand in der Falllinie über ihnen im brüchigen Fels, sehen sie das, bevor sie weitergehen. Gewürfelt werden die Steine bei allen gleich (P116).</summary>
    private void UeberIhnen(Team t, Berggruppe g)
    {
        if (g.Stelle >= g.Weg.Stellen.Count || _ueber == (g, g.Weg, g.Stelle)) return; var (tag, uhr) = Vorausschau.Zeit(g.Jetzt); var wer = g.Leute.Select(l => l.Nummer).ToArray();
        foreach (var x in g.Naechste.Glieder) if (_g.Stein[x.Feld] > 0 && _u.Gefahren.Kletternde.WerUeber(x.Feld, tag, uhr, wer) is { } oben) { _ueber = (g, g.Weg, g.Stelle); t.Tour!.Melde(g, "berg.andere_ueber_ihnen").Mit(("anderer", oben.Count > 0 ? oben[0] : null), ("zahl", oben.Count)); return; }
    }
    private (Berggruppe, Weg, int)? _ueber;

    /// <summary>
    /// Weit weg geht es bis zum nächsten Platz oder rund vier Stunden am Stück weiter (P167), und es bleibt nur das Ergebnis. Gewürfelt wird genauso wie in der Nähe. Weg fällt, was teuer ist und an fernen Orten niemand sieht: Begegnungen, der Stau und die meisten Suchen nach einem Umweg.
    /// </summary>
    private void RechneEtappe(Team t, Berggruppe g)
    {
        var tour = t.Tour!; var beginn = g.Jetzt; bool ab = g.Abwaerts; int tote = g.Leute.Count(l => !l.Lebt), schwer = tour.Verlauf.Vorfaelle.Count, rasten = tour.Verlauf.Rasten.Count; var leute = g.Leute.Select(l => l.Nummer).ToArray();
        do { int vorher = g.Stelle; var weg = g.Weg; Rechne(t, g, false); if (g.Stand != Gruppenstand.Unterwegs || !ReferenceEquals(weg, g.Weg) || g.Stelle > vorher && weg.Stellen[g.Stelle - 1].Ort >= 0) break; } while ((g.Jetzt - beginn).TotalHours < 4 && tour.Uhrzeit == g.Jetzt);
        var was = g.Not is not null || g.Stand == Gruppenstand.BrauchtHilfe ? Etappenausgang.InNot : g.Stand == Gruppenstand.AlleTot || g.Leute.Count(l => !l.Lebt) > tote ? Etappenausgang.Tot : tour.Verlauf.Vorfaelle.Count > schwer ? Etappenausgang.Verletzt : g.Stand is Gruppenstand.Unten or Gruppenstand.AmZiel or Gruppenstand.Gerettet ? Etappenausgang.Zurueck
            : !ab && g.Abwaerts ? g.Umgekehrt ? Etappenausgang.Umgekehrt : Etappenausgang.Gipfel : tour.Verlauf.Rasten.Skip(rasten).Any(r => r.Biwak) ? Etappenausgang.Biwak : Etappenausgang.Geschafft;
        t.Ergebnisse.Add(new(g.Jetzt, g.Feld, was, leute)); if (was == Etappenausgang.Gipfel) FernDurch?.Invoke(t, DateOnly.FromDateTime(g.Jetzt));
    }

    // ---- Wo gerade jemand ist (P116) ------------------------------------------------------------------------------------------------------------------------

    /// <summary>Eine Gruppe ist in dieser Zeit an diesen Feldern. Wartet sie davor, gehört ihr der nächste Platz in der Schlange.</summary>
    private sealed record Belegung(Berggruppe? Gruppe, DateTime Von, DateTime Bis, int[] Felder, bool Klettert, bool Abwaerts, double StundenJe100)
    {
        /// <summary>Seit wann sie hier warten, null, wenn sie selbst schon klettern.</summary>
        public DateTime? Seit { get; init; }
    }
    private readonly Dictionary<Berggruppe, Belegung> _wo = new(); private readonly Dictionary<int, List<Belegung>> _amFeld = new(); private readonly Dictionary<Berggruppe, double> _laesstVor = new(); private Belegung? _reserviert;

    private void Belege(Belegung b) { foreach (int f in b.Felder) { if (!_amFeld.TryGetValue(f, out var l)) _amFeld[f] = l = new(2); l.Add(b); } }
    private void Raeume(Belegung b) { foreach (int f in b.Felder) if (_amFeld.TryGetValue(f, out var l) && l.Remove(b) && l.Count == 0) _amFeld.Remove(f); }

    private void Merke(Team t, Berggruppe g, Bergtour tour, int ab, DateTime beginn, double plan)
    {
        if (_wo.Remove(g, out var alt)) Raeume(alt); if (g.Stand != Gruppenstand.Unterwegs && _reserviert is null && tour.Verlauf.Stuecke.Count == ab) return;
        Belegung? b = null;
        for (int i = ab; i < tour.Verlauf.Stuecke.Count; i++)
        {
            var s = tour.Verlauf.Stuecke[i]; var bis = beginn.AddHours(s.Stunden);
            b = b is null ? new(g, beginn, bis, s.Felder, s.Wert >= 3, s.Abwaerts, plan) : b with { Bis = b.Bis > bis ? b.Bis : bis };
        }
        b ??= _reserviert; if (b is null) return; _wo[g] = b; if (b.Klettert) Belege(b);
    }

    /// <summary>Wo eine Gruppe zu dieser Zeit ist.</summary>
    private int Ort(Berggruppe g, DateTime wann)
    {
        if (_wo.TryGetValue(g, out var b) && b.Felder.Length > 0 && wann >= b.Von && wann < b.Bis.AddSeconds(-1)) return b.Felder[Math.Min(b.Felder.Length - 1, (int)(b.Felder.Length * (wann - b.Von).TotalHours / Math.Max(1e-6, (b.Bis - b.Von).TotalHours)))];
        return g.Feld;
    }

    /// <summary>
    /// Engstelle (P116, P170, P285): Zuerst geht, wer zuerst da ist. Ist die vordere Gruppe viel langsamer, lässt sie vorbei, außer sie sind Konkurrenten. ANNAHME: Eng ist jede Kletterstelle, an der beide dieselben Felder brauchen.
    /// </summary>
    private double Besetzt(Team t, Berggruppe g)
    {
        if (_laesstVor.Remove(g, out double vor)) return vor; if (t.Fern || _amFeld.Count == 0) return 0;
        var st = g.Naechste; var bis = g.Jetzt; double meine = g.Plan.StundenAb[g.Stelle] - g.Plan.StundenAb[g.Stelle + 1], je = meine / Math.Max(20, st.LaengeM) * 100; HashSet<Belegung>? gesehen = null; var felder = st.Glieder.Select(x => x.Feld).ToArray();
        // Wer schon wartet, behält seinen Platz in der Schlange (FIX-13, Fund 9). Vorher zählte jeder Wartende, und ab zweien warteten sie aufeinander
        var da = _wo.TryGetValue(g, out var mein) && mein.Seit is { } schon && mein.Felder.SequenceEqual(felder) ? schon : g.Jetzt; bool Vor(Belegung b) => b.Seit is not { } s || s < da || s == da && Platz(b.Gruppe!).CompareTo((t.Nr, g.Leute[0].Nummer)) < 0;
        (int, int) Platz(Berggruppe o) => (_teamVon.GetValueOrDefault(o.Leute[0].Nummer)?.Nr ?? int.MaxValue, o.Leute[0].Nummer);
        foreach (var x in st.Glieder)
        {
            if (!_amFeld.TryGetValue(x.Feld, out var l)) continue;
            foreach (var b in l)
            {
                if (ReferenceEquals(b.Gruppe, g) || b.Bis <= g.Jetzt || !(gesehen ??= new(ReferenceEqualityComparer.Instance)).Add(b) || !Vor(b) || b.Gruppe is { } an && SindZusammen(an, g)) continue;
                if (b.Gruppe is { } vorn && b.Abwaerts == g.Abwaerts && !g.Abwaerts && _teamVon.GetValueOrDefault(vorn.Leute[0].Nummer) is { } tv)
                {
                    bool vorbei = je < R.VorlassenUnter * b.StundenJe100 && !SindKonkurrenten(t, tv);
                    // Ist der Spieler in einer der beiden Gruppen und gibt es etwas zu wählen, sagt er es (FIX-15 B, Fund 27). Die Antwort gilt für die zwei an diesem Tag
                    bool hinten = vorbei && tv != t && FragtIhn(g), davor = tv != t && je < b.StundenJe100 && FragtIhn(vorn);
                    if (hinten || davor)
                    {
                        if (_eng.TryGetValue(Engpaar(g, vorn, g.Jetzt), out bool gesagt)) vorbei = gesagt;
                        else { _fragen.Add(hinten ? new(Teamfragenart.Vorbei, g, tv, vorn, true, Da: g.Jetzt) : new(Teamfragenart.Vorlassen, vorn, t, g, vorbei, Da: g.Jetzt)); return -1; }
                    }
                    if (vorbei) { _laesstVor[vorn] = meine; t.Tour!.Melde(g, "berg.ueberholt").Mit(Andere(tv, vorn)); tv.Tour!.Melde(vorn, "berg.vorbeigelassen").Mit(Andere(t, g)); Vorgelassen++; continue; }
                }
                if (b.Bis > bis) bis = b.Bis;
            }
        }
        double h = (bis - g.Jetzt).TotalHours; if (h <= .02) return 0; Gewartet++;
        _reserviert = new(g, g.Jetzt, bis.AddHours(meine), felder, true, g.Abwaerts, je) { Seit = da }; return h;
    }
    /// <summary>Was der Spieler an Engstellen gesagt hat: wer hinten war, wer vorn, an welchem Tag.</summary>
    private readonly Dictionary<(int Hinten, int Vorn, int Tag), bool> _eng = new();
    private static (int, int, int) Engpaar(Berggruppe hinten, Berggruppe vorn, DateTime wann) => (hinten.Leute[0].Nummer, vorn.Leute[0].Nummer, DateOnly.FromDateTime(wann).DayNumber);
    /// <summary>Wie oft jemand an einer Engstelle wartete und wie oft jemand vorgelassen wurde.</summary>
    public int Gewartet { get; private set; } public int Vorgelassen { get; private set; }

    // ---- Was jemand auslöst, trifft auch die darunter -------------------------------------------------------------------------------------------------------------

    private void Losgetreten(Losgetreten l)
    {
        var wann = l.Tag.ToDateTime(TimeOnly.MinValue).AddHours(l.Uhr); var wer = l.Wer.Count > 0 ? l.Wer[0] : -1;
        foreach (var t in Teams.ToArray()) if (t.Tour is { } tour) foreach (var g in tour.Gruppen.ToArray())
        {
            if (g.Stand != Gruppenstand.Unterwegs || g.Leute.Any(m => m.Nummer == wer)) continue;
            int f = Ort(g, wann); if (_u.Erfasst(l, f)) { VonAnderenGetroffen++; tour.VonAnderenVerschuettet(g, f, wann, l, _wo.TryGetValue(g, out var b) && b.Felder.Length > 0 && wann >= b.Von && wann < b.Bis.AddSeconds(-1)); }
        }
    }
    public int VonAnderenGetroffen { get; private set; }

    private static readonly Dictionary<string, Abgang> Warnbar = new(StringComparer.Ordinal) { ["berg.steinschlag"] = Abgang.Steinschlag, ["berg.stein_trifft"] = Abgang.Steinschlag, ["berg.eisschlag"] = Abgang.Serac, ["berg.eis_trifft"] = Abgang.Serac, ["berg.lawine_trifft"] = Abgang.Lawine, ["berg.in_der_spalte"] = Abgang.Spalte };
    private static void Gefahr(Team t, Berggruppe g, Weg weg, int stelle, Bergereignis e)
    {
        if (!Warnbar.TryGetValue(e.Kennung, out var was) || stelle >= weg.Stellen.Count) return; if (t.Gefahren.Count > 20) t.Gefahren.RemoveAt(0);
        t.Gefahren.Add(new(e.Tag.ToDateTime(TimeOnly.MinValue).AddHours(e.Uhr), weg.Stellen[stelle].Glieder.Select(x => x.Feld).ToArray(), was));
    }
}
