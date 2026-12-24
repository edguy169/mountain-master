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
}
