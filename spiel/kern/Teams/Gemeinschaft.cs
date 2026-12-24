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
    /// <summary>Wird gefragt, bevor eine andere Gruppe beim Spieler mitgeht oder ihn mitnimmt. Ohne Angabe entscheidet sein Kletterer selbst.</summary>
    public Func<Team, Berggruppe, bool>? FragtSpieler { get; set; }
    /// <summary>Etwas ist gerechnet, für die Anzeige und die Prüfungen.</summary>
    public Action<Team, Berggruppe>? NachSchritt { get; set; }
    internal Func<Berggruppe, (Weg Weg, int Stelle)?>? Umweg; internal Func<bool, int>? Namenloser; internal Func<Firmenteam, IExpeditionsberg?>? Firmenberg; internal Action<Team>? Fort;
    private int _naechstes = 1; private readonly Dictionary<int, Team> _teamVon = new();
    public DateOnly Heute { get; internal set; }

    public Gemeinschaft(Teamregeln r, Vorausschau v, Entscheidung e, Leiterregeln l, Erzaehlregeln erzaehlt, Akklimatisierungsplaner hoehe, Zufall w)
    {
        R = r; V = v; E = e; L = l; Reden = erzaehlt; Hoehe = hoehe; _w = w; _u = v.U; _welt = _u.Welt; _g = _welt.Gelaende;
        _u.Losgetreten = Losgetreten; v.DarfAnsSeil = DarfAnsSeil; v.FremdesZelt = FremdesZelt;
    }
    /// <summary>Niemand sonst ist mehr da.</summary>
    internal void Schluss() { if (_u.Losgetreten == Losgetreten) _u.Losgetreten = null; V.DarfAnsSeil = null; V.FremdesZelt = null; foreach (var t in Teams) Loest(t); }
    private static void Loest(Team t) { foreach (var l in t.Leute) l.Steht = null; if (t.Tour is { } x) { x.Besetzt = null; x.SeilVon = null; x.Rettung?.Andere.RemoveAll(a => a is Teamhelfer); } }

    /// <summary>Ein Team ist jetzt am Berg.</summary>
    internal Team Nimm(Team t)
    {
        Teams.Add(t); _naechstes = Math.Max(_naechstes, t.Nr + 1); if (t.Art == Teamart.Spieler) Spieler = t; foreach (var l in t.Leute) { _teamVon[l.Nummer] = t; l.Steht = nr => Naehe(l.Nummer, nr); }
        if (t.Tour is { } x) { if (x.Rettung is { } r && !r.Andere.OfType<Teamhelfer>().Any()) r.Andere.Add(new Teamhelfer(this, t)); x.Besetzt = g => Besetzt(t, g); x.SeilVon = (g, st) => SeilHerkunft(t, st); if (t.Art == Teamart.Hobby) x.Umweg = null; }
        return t;
    }
    /// <summary>Wer im selben Team ist, zählt als Team, wen man schon kennt, als Bekannter, alle anderen sind Fremde (P170).</summary>
    private Naehe Naehe(int wer, int zu) => _teamVon.TryGetValue(wer, out var a) && _teamVon.TryGetValue(zu, out var b) && a != b ? KenntSich?.Invoke(wer, zu) == true ? Entscheiden.Naehe.Bekannter : Entscheiden.Naehe.Fremder : Entscheiden.Naehe.Team;
    internal Func<int, int, bool>? KenntSich;
    internal int NaechsteNr => _naechstes;
    /// <summary>Die Tour des Spielers beginnt oder ist zu Ende.</summary>
    internal void SetzeSpieler(Team? neu)
    {
        if (Spieler is { } alt)
        {
            foreach (var v in Zusammen.Where(v => v.TeamA == alt || v.TeamB == alt).ToArray()) Trenne(v); Teams.Remove(alt); foreach (var l in alt.Leute) _teamVon.Remove(l.Nummer); foreach (var g in alt.Tour!.Gruppen) { if (_wo.Remove(g, out var b)) Raeume(b); _laesstVor.Remove(g); } Loest(alt); Spieler = null;
        }
        if (neu is not null) Nimm(neu); V.Vergiss();
    }

    // ---- Die gemeinsame Uhr ----------------------------------------------------------------------------------------------------------------------------

    /// <summary>Die Gruppen, die gerade unterwegs sind.</summary>
    public IEnumerable<(Team Team, Berggruppe Gruppe)> Unterwegs => Teams.Where(t => t.Tour is not null).SelectMany(t => t.Tour!.Gruppen.Where(g => g.Stand == Gruppenstand.Unterwegs).Select(g => (t, g)));
    private static Berggruppe? Naechste(Bergtour t) { Berggruppe? g = null; foreach (var x in t.Gruppen) if (x.Stand == Gruppenstand.Unterwegs && (g is null || x.Jetzt < g.Jetzt)) g = x; return g; }

    /// <summary>Ein Schritt der Gruppe, deren Uhr am weitesten zurück ist. Falsch, wenn niemand mehr unterwegs ist oder der Spieler gefragt wird.</summary>
    /// <param name="bis">Weiter wird nicht gerechnet.</param>
    public bool Schritt(DateTime? bis = null)
    {
        if (Spieler?.Tour?.Frage is not null) return false;
        Team? t = null; Berggruppe? g = null; foreach (var x in Teams) if (x.Tour is { Frage: null } tour && Naechste(tour) is { } y && (g is null || y.Jetzt < g.Jetzt)) (t, g) = (x, y);
        if (t is null || g is null || bis is { } b && g.Jetzt >= b) return false;
        Entfernung(t, g); if (t.Fern) RechneEtappe(t, g); else Rechne(t, g, true);
        return Spieler?.Tour?.Frage is null;
    }
    /// <summary>Rechnet alle bis zu dieser Zeit. Falsch, wenn vorher der Spieler gefragt wird.</summary>
    public bool LaufeBis(DateTime bis) { while (Schritt(bis)) { } return Spieler?.Tour?.Frage is null; }

    /// <summary>Wer weit weg vom Spieler ist und nicht am selben Berg, wird gröber gerechnet. Kommt er dazu, gilt, was bis dahin war, und ab da wird genau gerechnet (P93).</summary>
    private void Entfernung(Team t, Berggruppe g)
    {
        if (t == Spieler) return; bool fern;
        if (WeitWeg is { } w) fern = w(t); else { if (Spieler is not { Tour: { } s } sp) return; fern = t.Ziel != sp.Ziel; if (fern) foreach (var x in s.Gruppen) if (Abstand(x.Feld, g.Feld) < R.FernAbM) { fern = false; break; } }
        if (fern != t.Fern) SetzeFern(t, fern);
    }
    /// <summary>Wer als weit weg zählt. Ohne Angabe entscheidet die Entfernung zum Spieler.</summary>
    public Func<Team, bool>? WeitWeg { get; set; }
    private void SetzeFern(Team t, bool fern) { t.Fern = fern; if (t.Tour is { } x) x.Umweg = fern || t.Art == Teamart.Hobby ? null : Umweg; }
    private double Abstand(int a, int b) { double x = _g.X[a] - _g.X[b], y = _g.Y[a] - _g.Y[b], z = _g.Z[a] - _g.Z[b]; return Math.Sqrt(x * x + y * y + z * z); }

    private void Rechne(Team t, Berggruppe g, bool nah)
    {
        var tour = t.Tour!; int stuecke = tour.Verlauf.Stuecke.Count, meldungen = tour.Ereignisse.Count, stelle = g.Stelle, haken = _u.Fixseile.Anzahl; var weg = g.Weg; var beginn = g.Jetzt; double plan = stelle < weg.Stellen.Count ? g.Plan.StundenAb[stelle] - g.Plan.StundenAb[stelle + 1] : 0; _reserviert = null;
        tour.Schritt();
        Merke(t, g, tour, stuecke, beginn, plan); if (_u.Fixseile.Anzahl != haken) MerkeSeile(t);
        for (int i = meldungen; i < tour.Ereignisse.Count; i++) Gefahr(t, g, weg, stelle, tour.Ereignisse[i]);
        foreach (var x in tour.Gruppen) if (!_teamVon.ContainsKey(x.Leute.Count > 0 ? x.Leute[0].Nummer : 0)) foreach (var l in x.Leute) _teamVon[l.Nummer] = t;
        PruefeNot(t, g);
        PruefeVerbund(t, g, weg, stelle); if (nah && g.Stand == Gruppenstand.Unterwegs) Begegne(t, g); if (g.ObenUm is not null && g.Abwaerts && !g.Umgekehrt && ReferenceEquals(weg, g.Auf)) WarZuerstOben(t, g);
        if (t.Art != Teamart.Spieler) { tour.Ereignisse.Clear(); tour.Meldungen.Clear(); }          // gelesen wird nur, was der Spieler mitbekommt
        NachSchritt?.Invoke(t, g);
    }

    /// <summary>
    /// Weit weg geht es bis zum nächsten Platz oder rund vier Stunden am Stück weiter (P167), und es bleibt nur das Ergebnis. Gewürfelt wird genauso wie in der Nähe. Weg fällt, was teuer ist und an fernen Orten niemand sieht: Begegnungen und die Suche nach einem Umweg auf der eigenen Karte.
    /// </summary>
    private void RechneEtappe(Team t, Berggruppe g)
    {
        var tour = t.Tour!; var beginn = g.Jetzt; bool ab = g.Abwaerts; int tote = g.Leute.Count(l => !l.Lebt), schwer = tour.Verlauf.Vorfaelle.Count, rasten = tour.Verlauf.Rasten.Count; var leute = g.Leute.Select(l => l.Nummer).ToArray();
        do { int vorher = g.Stelle; var weg = g.Weg; Rechne(t, g, false); if (g.Stand != Gruppenstand.Unterwegs || !ReferenceEquals(weg, g.Weg) || g.Stelle > vorher && weg.Stellen[g.Stelle - 1].Ort >= 0) break; } while ((g.Jetzt - beginn).TotalHours < 4 && tour.Uhrzeit == g.Jetzt);
        var was = g.Not is not null || g.Stand == Gruppenstand.BrauchtHilfe ? Etappenausgang.InNot : g.Stand == Gruppenstand.AlleTot || g.Leute.Count(l => !l.Lebt) > tote ? Etappenausgang.Tot : tour.Verlauf.Vorfaelle.Count > schwer ? Etappenausgang.Verletzt : g.Stand is Gruppenstand.Unten or Gruppenstand.AmZiel or Gruppenstand.Gerettet ? Etappenausgang.Zurueck
            : !ab && g.Abwaerts ? g.Umgekehrt ? Etappenausgang.Umgekehrt : Etappenausgang.Gipfel : tour.Verlauf.Rasten.Skip(rasten).Any(r => r.Biwak) ? Etappenausgang.Biwak : Etappenausgang.Geschafft;
        t.Ergebnisse.Add(new(g.Jetzt, g.Feld, was, leute));
    }

    // ---- Wo gerade jemand ist (P116) ------------------------------------------------------------------------------------------------------------------------

    /// <summary>Eine Gruppe ist in dieser Zeit an diesen Feldern. Wartet sie davor, gehört ihr der nächste Platz in der Schlange.</summary>
    private sealed record Belegung(Berggruppe? Gruppe, DateTime Von, DateTime Bis, int[] Felder, bool Klettert, bool Abwaerts, double StundenJe100);
    private readonly Dictionary<Berggruppe, Belegung> _wo = new(); private readonly Dictionary<int, List<Belegung>> _amFeld = new(); private readonly Dictionary<Berggruppe, double> _laesstVor = new(); private Belegung? _reserviert;

    private void Belege(Belegung b) { foreach (int f in b.Felder) { if (!_amFeld.TryGetValue(f, out var l)) _amFeld[f] = l = new(2); l.Add(b); } }
    private void Raeume(Belegung b) { foreach (int f in b.Felder) if (_amFeld.TryGetValue(f, out var l) && l.Remove(b) && l.Count == 0) _amFeld.Remove(f); }

    private void Merke(Team t, Berggruppe g, Bergtour tour, int ab, DateTime beginn, double plan)
    {
        if (_wo.Remove(g, out var alt)) Raeume(alt); if (g.Stand != Gruppenstand.Unterwegs && _reserviert is null && tour.Verlauf.Stuecke.Count == ab) return;
        Belegung? b = null;
        for (int i = ab; i < tour.Verlauf.Stuecke.Count; i++)
        {
            var s = tour.Verlauf.Stuecke[i]; var bis = beginn.AddHours(s.Stunden); double weit = Math.Max(20, g.Weg.Gelaende == _g ? Laenge(s.Felder) : 100);
            b = b is null ? new(g, beginn, bis, s.Felder, s.Wert >= 3, s.Abwaerts, plan / weit * 100) : b with { Bis = b.Bis > bis ? b.Bis : bis };
        }
        b ??= _reserviert; if (b is null) return; _wo[g] = b; if (b.Klettert) Belege(b);
    }
    private double Laenge(int[] f) { double l = 0; for (int i = 1; i < f.Length; i++) l += Abstand(f[i - 1], f[i]); return l; }

    /// <summary>Wo eine Gruppe zu dieser Zeit ist.</summary>
    private int Ort(Berggruppe g, DateTime wann)
    {
        if (_wo.TryGetValue(g, out var b) && b.Felder.Length > 0 && wann >= b.Von && wann < b.Bis) return b.Felder[Math.Min(b.Felder.Length - 1, (int)(b.Felder.Length * (wann - b.Von).TotalHours / Math.Max(1e-6, (b.Bis - b.Von).TotalHours)))];
        return g.Feld;
    }

    /// <summary>
    /// Engstelle (P116, P170, P285): Zuerst geht, wer zuerst da ist. Ist die vordere Gruppe viel langsamer, lässt sie vorbei, außer sie sind Konkurrenten. ANNAHME: Eng ist jede Kletterstelle, an der beide dieselben Felder brauchen.
    /// </summary>
    private double Besetzt(Team t, Berggruppe g)
    {
        if (_laesstVor.Remove(g, out double vor)) return vor; if (t.Fern || _amFeld.Count == 0) return 0;
        var st = g.Naechste; var bis = g.Jetzt; double meine = g.Plan.StundenAb[g.Stelle] - g.Plan.StundenAb[g.Stelle + 1], je = meine / Math.Max(20, st.LaengeM) * 100; HashSet<Belegung>? gesehen = null;
        foreach (var x in st.Glieder)
        {
            if (!_amFeld.TryGetValue(x.Feld, out var l)) continue;
            foreach (var b in l)
            {
                if (ReferenceEquals(b.Gruppe, g) || b.Bis <= g.Jetzt || !(gesehen ??= new(ReferenceEqualityComparer.Instance)).Add(b) || b.Gruppe is { } an && SindZusammen(an, g)) continue;
                if (b.Gruppe is { } vorn && b.Abwaerts == g.Abwaerts && !g.Abwaerts && je < R.VorlassenUnter * b.StundenJe100 && _teamVon.GetValueOrDefault(vorn.Leute[0].Nummer) is { } tv && !SindKonkurrenten(t, tv))
                {
                    _laesstVor[vorn] = meine; t.Tour!.Melde(g, "berg.ueberholt"); tv.Tour!.Melde(vorn, "berg.vorbeigelassen"); Vorgelassen++; continue;
                }
                if (b.Bis > bis) bis = b.Bis;
            }
        }
        double h = (bis - g.Jetzt).TotalHours; if (h <= .02) return 0; Gewartet++;
        _reserviert = new(g, g.Jetzt, bis.AddHours(meine), st.Glieder.Select(x => x.Feld).ToArray(), true, g.Abwaerts, je); return h;
    }
    /// <summary>Wie oft jemand an einer Engstelle wartete und wie oft jemand vorgelassen wurde.</summary>
    public int Gewartet { get; private set; } public int Vorgelassen { get; private set; }

    // ---- Was jemand auslöst, trifft auch die darunter -------------------------------------------------------------------------------------------------------------

    private void Losgetreten(Losgetreten l)
    {
        var wann = l.Tag.ToDateTime(TimeOnly.MinValue).AddHours(l.Uhr); var wer = l.Wer.Count > 0 ? l.Wer[0] : -1;
        foreach (var t in Teams.ToArray()) if (t.Tour is { } tour) foreach (var g in tour.Gruppen.ToArray())
        {
            if (g.Stand != Gruppenstand.Unterwegs || g.Leute.Any(m => m.Nummer == wer)) continue;
            int f = Ort(g, wann); if (_u.Erfasst(l, f)) { VonAnderenGetroffen++; tour.VonAnderenVerschuettet(g, f, wann);  }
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
