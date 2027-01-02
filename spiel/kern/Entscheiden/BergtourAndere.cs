using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Leiten;

namespace MountainMaster.Kern.Entscheiden;

// Was eine Tour von den anderen am Berg mitbekommt (P116, S4.6). Gefüllt wird es in kern/Teams. Ist nichts gesetzt, sind sie allein.
public sealed partial class Bergtour
{
    /// <summary>So viele Stunden ist die nächste Kletterstelle noch besetzt, 0 wenn sie losgehen können, unter 0 solange der Spieler noch nicht gesagt hat, was er an der Engstelle tut.</summary>
    public Func<Berggruppe, double>? Besetzt { get; set; }
    /// <summary>Wer das Fixseil an dieser Stelle gelegt hat.</summary>
    public Func<Berggruppe, Stelle, Fixseilherkunft>? SeilVon { get; set; }

    /// <summary>Ein anderer hat einen Stein losgetreten, der bei diesem hier herunterkam: Tour, Gruppe, wen es traf oder fast traf, und wer es war.</summary>
    public Action<Bergtour, Berggruppe, Mitglied, int>? SteinVon { get; set; }

    /// <summary>Wann es in dieser Tour als Nächstes weitergeht, null wenn niemand mehr unterwegs ist.</summary>
    public DateTime? Uhrzeit { get { DateTime? t = null; foreach (var g in Gruppen) if (g.Stand == Gruppenstand.Unterwegs && (t is null || g.Jetzt < t)) t = g.Jetzt; return t; } }

    /// <summary>ANNAHME: Dauert das Warten so lange, reden sie danach neu, ob es noch passt.</summary>
    private const double LangesWarten = 1;

    private bool MussWarten(Berggruppe g)
    {
        if (Besetzt is null || !g.Naechste.Klettern || g.Seile.Any(s => s.Drueber || s.Lauf.Fortschritt > 0)) return false; double h = Besetzt(g); if (h < 0) return true; if (h <= .02) return false;
        if (g.GewartetAn != (g.Weg, g.Stelle)) { g.GewartetAn = (g.Weg, g.Stelle); Melde(g, "berg.engstelle").Mit(("minuten", (int)Math.Max(5, Math.Round(h * 60)))); }
        Ruhe(g, h, false); if (h >= LangesWarten && !g.NeuEntscheiden) { g.NeuEntscheiden = true; g.Anlass = g.Abwaerts ? Lagenart.Abstieg : Lagenart.Wetter; }
        return true;
    }

    /// <summary>Eine Lawine, die andere losgetreten haben, trifft diese Gruppe.</summary>
    /// <param name="von">Welche Lawine es war.</param>
    /// <param name="gehen">Sind sie gerade auf dem Weg? Dann steht jeder an einem anderen Platz.</param>
    internal void VonAnderenVerschuettet(Berggruppe g, int feld, DateTime wann, Losgetreten von, bool gehen)
    {
        var leute = g.Lebende.ToArray(); if (leute.Length == 0) return; var (tag, uhr) = Vorausschau.Zeit(wann); var koerper = leute.Select(l => l.Geher).ToArray(); Stelle? st = null; if (gehen) for (int i = Math.Max(0, g.Stelle - 1); i <= g.Stelle + 1 && i < g.Weg.Stellen.Count && st is null; i++) if (g.Weg.Stellen[i].Glieder.Any(x => x.Feld == feld)) st = g.Weg.Stellen[i];
        var wie = st is null ? null : new Vorgehen { Seil = st.Klettern ? koerper[0].Zuletzt ?? Seilart.Gesichert : Seilart.Gesichert, AmFixseil = st.Klettern && _u.Fixseile.Liegt(st), Abwaerts = g.Abwaerts, Abstand = st.Klettern ? Abstand.Zusammen : leute[0].Wunschgang(st) ?? _u.WieWeit(st, leute.Length, tag, uhr, leute.All(l => l.Karte is not null) ? leute.Select(l => l.Karte!).ToArray() : null) };
        var e = _u.VonLawineErfasst(koerper, feld, tag, uhr, _w, null, von, st, wie, g.Stelle); MerkeLawine(g, e); var danach = new List<Action>();
        for (int i = 0; i < leute.Length; i++) { int vorher = Verletzt(leute[i].Koerper); foreach (var x in e.Stuecke[i].Unfaelle) _k.Verunglueckt(leute[i].Koerper, x, _w, Meldungen, leute[i].Geher.Ausstattung.Hat(Bewegung.Teil.Helm)); Unfaelle(g, leute[i], e.Stuecke[i].Unfaelle, vorher, danach); }
        if (e.Stunden > 0) Vor(g, e.Stunden); foreach (var d in danach) d(); g.NeuEntscheiden = true; g.Anlass = Lagenart.Not;
    }

    /// <summary>Sie bleiben, wo sie sind, etwa um andere vorbeizulassen oder um zu helfen.</summary>
    internal void Bleibt(Berggruppe g, double stunden) => Ruhe(g, stunden, false);
    /// <summary>Etwas Neues ist passiert, sie reden darüber.</summary>
    internal static void RedetNeu(Berggruppe g, Lagenart worueber) { g.NeuEntscheiden = true; g.Anlass = worueber; }
    /// <summary>Eine Gruppe, die für eine Weile mit einer anderen am selben Seil ging, geht ab hier wieder für sich weiter.</summary>
    internal void Weiter(Berggruppe g, Berggruppe mit)
    {
        g.Weg = ReferenceEquals(mit.Weg, mit.Auf) ? g.Auf : mit.Umgekehrt ? g.Auf.ZurueckWie(mit.Weg) : g.Ab; g.Stelle = Math.Min(mit.Stelle, g.Weg.Stellen.Count); g.Abwaerts = mit.Abwaerts; g.Umgekehrt = mit.Umgekehrt; g.ObenUm = mit.ObenUm; g.Jetzt = mit.Jetzt; g.TagFertig = mit.TagFertig; g.LetztesWetter = mit.LetztesWetter; g.LetzterKoerper = Koerperstand(g); g.Seile.Clear(); g.Technik = Technik.Ueblich; g.NeuEntscheiden = true; g.Anlass = g.Abwaerts ? Lagenart.Abstieg : Lagenart.NeueStelle; g.GefragtAn = -1;
        if (g.Umgekehrt && g.Auf.HatPendel && !ReferenceEquals(g.PlanZurueck?.Weg, g.Weg)) g.PlanZurueck = PlanHinunter(g, g.Weg, g.Gut);
        g.Stand = mit.Stand; if (!Gruppen.Contains(g)) Gruppen.Add(g);
    }

    // ---- Fest zusammen und helfen ---------------------------------------------------------------------------------------------------------------------

    /// <summary>Andere gehen an ihrem Seil mit. Danach wird die Strecke für alle neu gerechnet.</summary>
    internal void NimmMit(Berggruppe g, IReadOnlyList<Mitglied> gaeste, Mitglied fuehrer)
    {
        g.Leute.AddRange(gaeste); g.Fuehrer = fuehrer; g.Seile.Clear(); g.PlanAuf = g.PlanAb = g.PlanZurueck = null; Plane(g, g.Gut); g.NachtFuer = -1; g.LetzterKoerper = Koerperstand(g); g.NeuEntscheiden = true; g.Anlass = g.Abwaerts ? Lagenart.Abstieg : Lagenart.NeueStelle;
        foreach (var l in gaeste) if (Verlauf.Teilnehmer.All(t => t.Kletterer != l.Nummer)) Verlauf.Teilnehmer.Add(new Tourteilnehmer(l.Nummer, Tourrolle.Teilnehmer));
    }
    /// <summary>Die Gäste gehen wieder. Ist niemand mehr da, ist die Gruppe zu Ende.</summary>
    internal void Entlasse(Berggruppe g, IReadOnlyList<Mitglied> gaeste)
    {
        foreach (var l in gaeste) { g.Leute.Remove(l); if (ReferenceEquals(g.Fuehrer, l)) g.Fuehrer = null; } g.Seile.Clear(); if (g.Leute.Count == 0) { g.Stand = Gruppenstand.Unten; return; } if (g.Stand != Gruppenstand.Unterwegs) return;
        g.PlanAuf = g.PlanAb = g.PlanZurueck = null; Plane(g, g.Gut); g.NachtFuer = -1; g.LetzterKoerper = Koerperstand(g); g.NeuEntscheiden = true; g.Anlass = g.Abwaerts ? Lagenart.Abstieg : Lagenart.NeueStelle;
    }
    /// <summary>Noch eine Gruppe mit demselben Plan, für Leute, die sich in der Fremde geteilt haben.</summary>
    internal Berggruppe Neben(Berggruppe g) => new() { Nr = Gruppen.Count, Auf = g.Auf, Ab = g.Ab, Art = g.Art, Auftrag = g.Auftrag, Leiter = g.Leiter, Beginn = g.Beginn, Frei = g.Frei, Neuland = g.Neuland, Nachziehen = g.Nachziehen, PlanAuf = g.PlanAuf, PlanAb = g.PlanAb, PlanZurueck = g.PlanZurueck, Gut = g.Gut };
    /// <summary>Diese Gruppe geht jetzt mit anderen mit. Ihr Platz in der Tour bleibt frei, bis sie wieder für sich geht.</summary>
    internal static void GehtMit(Berggruppe g) { g.Leute.Clear(); g.Fuehrer = null; g.Seile.Clear(); g.Stand = Gruppenstand.BeiAnderen; }
    /// <summary>Ein Teil geht für sich, der Rest bleibt in der alten Gruppe.</summary>
    internal Berggruppe Teile(Berggruppe g, IReadOnlyList<Mitglied> leute) => Spalte(g, leute);

    /// <summary>
    /// Wer in Sicht- oder Rufweite ist, bekommt den Notfall auch ohne Funk mit (P116). Es gilt dieselbe Rechnung wie bei allen, die gerufen werden: Gefahr des Wegs gegen das, was jeder für diesen Menschen in Kauf nimmt.
    /// </summary>
    /// <param name="spielerWill">Der Spieler hat gesagt, dass er hilft. Dann geht er, die anderen entscheiden weiter selbst.</param>
    /// <returns>Wer kommt und wann.</returns>
    internal (DateTime Da, Mitglied[] Wer)? RuftAndere(Berggruppe g, IReadOnlyList<Mitglied> leute, DateTime da, bool spielerWill = false)
    {
        if (g.Not is not { } n || Rettung is null || g.Leute.FirstOrDefault(l => l.Nummer == n.Wer) is not { Lebt: true } opfer || Hinauf(g, null) is not { } weg) return null; var aussicht = Entscheidung.Aussicht(Haelt(g, n, opfer, g.Lebende) * 24, Math.Max(0, (da - g.Jetzt).TotalHours) * 1.5); if (aussicht == HilfeAussicht.Keine && !spielerWill) return null;
        var gehen = leute.Where(m => { if (spielerWill && m.Spieler) return true; var p = m.Jetzt(g.Jetzt); return E.Gefahr(p, Moeglich(weg, g, p)) <= E.GrenzeRettung(p, m.Naehe(n.Wer), m.Ziel, aussicht); }).ToArray(); if (gehen.Length < 2 && !spielerWill && (gehen.Length == 0 || (da - g.Jetzt).TotalHours > .5)) return null;           // allein geht keiner weit
        n.Kommen.Add((da, gehen.Select(m => m.Nummer).ToArray(), HinGefahr(weg, (da - g.Jetzt).TotalHours))); return (da, gehen);
    }
}
