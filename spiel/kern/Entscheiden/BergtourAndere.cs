using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Leiten;

namespace MountainMaster.Kern.Entscheiden;

// Was eine Tour von den anderen am Berg mitbekommt (P116, S4.6). Gefüllt wird es in kern/Teams. Ist nichts gesetzt, sind sie allein.
public sealed partial class Bergtour
{
    /// <summary>So viele Stunden ist die nächste Kletterstelle noch besetzt, 0 wenn sie losgehen können.</summary>
    public Func<Berggruppe, double>? Besetzt { get; set; }
    /// <summary>Wer das Fixseil an dieser Stelle gelegt hat.</summary>
    public Func<Berggruppe, Stelle, Fixseilherkunft>? SeilVon { get; set; }

    /// <summary>Wann es in dieser Tour als Nächstes weitergeht, null wenn niemand mehr unterwegs ist.</summary>
    public DateTime? Uhrzeit { get { DateTime? t = null; foreach (var g in Gruppen) if (g.Stand == Gruppenstand.Unterwegs && (t is null || g.Jetzt < t)) t = g.Jetzt; return t; } }

    /// <summary>ANNAHME: Dauert das Warten so lange, reden sie danach neu, ob es noch passt.</summary>
    private const double LangesWarten = 1;

    private bool MussWarten(Berggruppe g)
    {
        if (Besetzt is null || !g.Naechste.Klettern || g.Seile.Any(s => s.Drueber || s.Lauf.Fortschritt > 0) || Besetzt(g) is not (> .02 and var h)) return false;
        if (g.GewartetAn != (g.Weg, g.Stelle)) { g.GewartetAn = (g.Weg, g.Stelle); Melde(g, "berg.engstelle"); }
        Ruhe(g, h, false); if (h >= LangesWarten && !g.NeuEntscheiden) { g.NeuEntscheiden = true; g.Anlass = g.Abwaerts ? Lagenart.Abstieg : Lagenart.Wetter; }
        return true;
    }

    /// <summary>Eine Lawine, die andere losgetreten haben, trifft diese Gruppe.</summary>
    internal void VonAnderenVerschuettet(Berggruppe g, int feld, DateTime wann)
    {
        var leute = g.Lebende.ToArray(); if (leute.Length == 0) return; var (tag, uhr) = Vorausschau.Zeit(wann); var e = _u.VonLawineErfasst(leute.Select(l => l.Geher).ToArray(), feld, tag, uhr, _w); var danach = new List<Action>();
        for (int i = 0; i < leute.Length; i++) { int vorher = Verletzt(leute[i].Koerper); foreach (var x in e.Stuecke[i].Unfaelle) _k.Verunglueckt(leute[i].Koerper, x, _w, Meldungen, leute[i].Geher.Ausstattung.Hat(Bewegung.Teil.Helm)); Unfaelle(g, leute[i], e.Stuecke[i].Unfaelle, vorher, danach); }
        if (e.Stunden > 0) Vor(g, e.Stunden); foreach (var d in danach) d(); g.NeuEntscheiden = true; g.Anlass = Lagenart.Not;
    }

    /// <summary>Sie bleiben, wo sie sind, etwa um andere vorbeizulassen oder um zu helfen.</summary>
    internal void Bleibt(Berggruppe g, double stunden) => Ruhe(g, stunden, false);
    /// <summary>Etwas Neues ist passiert, sie reden darüber.</summary>
    internal static void RedetNeu(Berggruppe g, Lagenart worueber) { g.NeuEntscheiden = true; g.Anlass = worueber; }
    /// <summary>Sie geben ihren Plan auf und gehen zurück, etwa weil sie helfen.</summary>
    internal void GibtAuf(Berggruppe g) { if (!g.Abwaerts) KehreUm(g); }
    /// <summary>Eine Gruppe, die für eine Weile mit einer anderen am selben Seil ging, geht ab hier wieder für sich weiter.</summary>
    internal void Weiter(Berggruppe g, Berggruppe mit)
    {
        g.Weg = ReferenceEquals(mit.Weg, mit.Auf) ? g.Auf : mit.Umgekehrt ? g.Auf.Zurueck() : g.Ab; g.Stelle = Math.Min(mit.Stelle, g.Weg.Stellen.Count); g.Abwaerts = mit.Abwaerts; g.Umgekehrt = mit.Umgekehrt; g.ObenUm = mit.ObenUm; g.Jetzt = mit.Jetzt; g.TagFertig = mit.TagFertig; g.LetztesWetter = mit.LetztesWetter; g.LetzterKoerper = Koerperstand(g); g.Seile.Clear(); g.Technik = Technik.Ueblich; g.NeuEntscheiden = true; g.Anlass = g.Abwaerts ? Lagenart.Abstieg : Lagenart.NeueStelle; g.GefragtAn = -1;
        if (!Gruppen.Contains(g)) Gruppen.Add(g);
    }

    // ---- Fest zusammen und helfen ---------------------------------------------------------------------------------------------------------------------

    /// <summary>Andere gehen an ihrem Seil mit. Danach wird die Strecke für alle neu gerechnet.</summary>
    internal void NimmMit(Berggruppe g, IReadOnlyList<Mitglied> gaeste, Mitglied fuehrer)
    {
        g.Leute.AddRange(gaeste); g.Fuehrer = fuehrer; g.Seile.Clear(); g.PlanAuf = g.PlanAb = g.PlanZurueck = null; Plane(g, g.Gut); g.NachtFuer = -1; g.LetzterKoerper = Koerperstand(g); g.NeuEntscheiden = true; g.Anlass = g.Abwaerts ? Lagenart.Abstieg : Lagenart.NeueStelle;
        foreach (var l in gaeste) if (Verlauf.Teilnehmer.All(t => t.Kletterer != l.Nummer)) Verlauf.Teilnehmer.Add(new Tourteilnehmer(l.Nummer, Tourrolle.Teilnehmer));
    }
    /// <summary>Die Gäste gehen wieder. Ist niemand mehr da, gibt es die Gruppe nicht mehr.</summary>
    internal void Entlasse(Berggruppe g, IReadOnlyList<Mitglied> gaeste)
    {
        foreach (var l in gaeste) { g.Leute.Remove(l); if (ReferenceEquals(g.Fuehrer, l)) g.Fuehrer = null; } g.Seile.Clear(); if (g.Leute.Count == 0) { Gruppen.Remove(g); return; }
        g.PlanAuf = g.PlanAb = g.PlanZurueck = null; Plane(g, g.Gut); g.NachtFuer = -1; g.LetzterKoerper = Koerperstand(g); g.NeuEntscheiden = true; g.Anlass = g.Abwaerts ? Lagenart.Abstieg : Lagenart.NeueStelle;
    }
    /// <summary>Noch eine Gruppe mit demselben Plan, für Leute, die sich in der Fremde geteilt haben.</summary>
    internal Berggruppe Neben(Berggruppe g) => new() { Nr = Gruppen.Count, Auf = g.Auf, Ab = g.Ab, Art = g.Art, Auftrag = g.Auftrag, Leiter = g.Leiter, Beginn = g.Beginn, Frei = g.Frei, Neuland = g.Neuland, Nachziehen = g.Nachziehen, PlanAuf = g.PlanAuf, PlanAb = g.PlanAb, PlanZurueck = g.PlanZurueck, Gut = g.Gut };
    /// <summary>Ein Teil geht für sich, der Rest bleibt in der alten Gruppe.</summary>
    internal Berggruppe Teile(Berggruppe g, IReadOnlyList<Mitglied> leute) => Spalte(g, leute);

    /// <summary>
    /// Sie lassen alles stehen und gehen den Weg zu jemandem, der Hilfe braucht. Unterwegs kann ihnen alles passieren wie sonst auch. Kommen sie an, steht die Gruppe auf <see cref="Gruppenstand.AmZiel"/>, und mit <see cref="GehtHeim"/> geht es später zurück ins Tal.
    /// ANNAHME: Ist der Spieler dabei, wird er auf dem Hinweg nicht gefragt, gefragt wurde er vorher.
    /// </summary>
    internal void GehtHelfen(Berggruppe g, Weg weg)
    {
        bool hinunter = _g.Z[weg.Stellen[^1].FeldBis] < _g.Z[weg.Stellen[0].FeldVon]; var spielweise = Spielweise;
        // Der Heimweg führt zurück an die Stelle, an der sie waren, und von dort hinunter
        var hinab = g.Abwaerts ? g.Weg.Stellen.Skip(g.Stelle) : g.Auf.Zurueck().Stellen.Skip(g.Auf.Stellen.Count - g.Stelle); var tal = new List<int>(); foreach (int f in weg.Zurueck().Stellen.Concat(hinab).SelectMany(s => s.Glieder).Select(x => x.Feld)) if (tal.Count == 0 || tal[^1] != f) tal.Add(f); tal.Reverse();
        var h = new Berggruppe { Nr = g.Nr, Auf = weg, Ab = weg, Art = g.Art, Auftrag = g.Auftrag, Leiter = g.Leiter, Beginn = g.Jetzt, Zelt = g.Zelt, NurHin = !hinunter, NurHinunter = hinunter, Fuehrer = g.Fuehrer };
        h.Leute.AddRange(g.Leute); h.Weg = weg; h.Abwaerts = hinunter; h.Jetzt = g.Jetzt; h.TagFertig = g.TagFertig; h.LetztesWetter = g.LetztesWetter; Plane(h, g.Gut); h.LetzterKoerper = Koerperstand(h); int nr = Gruppen.IndexOf(g); Gruppen[nr] = h; int geht = 0; Spielweise = Spielweise.Ueberspringen;
        try { while (h.Stand == Gruppenstand.Unterwegs && geht++ < 2000) Mach(h); } finally { Spielweise = spielweise; Gruppen[nr] = g; }
        g.Leute.Clear(); g.Leute.AddRange(h.Leute); g.Fuehrer = h.Fuehrer; g.Jetzt = h.Jetzt; g.TagFertig = h.TagFertig; g.LetztesWetter = h.LetztesWetter; g.LetzterKoerper = h.LetzterKoerper; g.Seile.Clear(); g.Stand = h.Stand; g.Hilflos = h.Hilflos; g.ObenUm = null; g.Umkehrzeit = null; g.GefragtAn = -1; g.Schlafplatz.Clear();
        bool da = h.Stand == Gruppenstand.AmZiel, nachbarn = true; for (int i = 1; i < tal.Count && nachbarn; i++) nachbarn = _g.SindNachbarn(tal[i - 1], tal[i]);
        g.Auf = da && nachbarn && tal.Count > 1 ? Weg.Ueber(_g, tal, _u.Regeln, _welt.Jahr.Steht, "hilfe") : da && h.Umgekehrt ? weg.Zurueck() : weg; g.Weg = g.Auf; g.Abwaerts = g.Umgekehrt = false; g.Stelle = da ? g.Auf.Stellen.Count : Math.Min(h.Stelle, g.Auf.Stellen.Count - 1); g.PlanAuf = g.PlanZurueck = null; Plane(g, g.Gut);
    }

    /// <summary>Die Hilfe ist vorbei, sie steigen ab.</summary>
    internal void GehtHeim(Berggruppe g) { if (g.Stand != Gruppenstand.AmZiel) return; g.Stand = Gruppenstand.Unterwegs; KehreUm(g); g.NeuEntscheiden = true; g.Anlass = Lagenart.Abstieg; }
}
