using MountainMaster.Kern.Bewegung;

namespace MountainMaster.Kern.Entscheiden;

/// <summary>
/// Führt eine feste Tour der Kindheit durch ihre Geschichte (WM-KIND, P188): Der Mentor entscheidet, wo es weitergeht, und niemand stirbt. Die Tour rechnet sonst genau wie jede andere.
/// Ohne Kindheit gibt es keine Regie, dann ändert sich am Berg nichts.
/// </summary>
public interface IRegie
{
    /// <summary>Nummer der Möglichkeit, die sie nehmen, null wenn sie sich wie immer selbst einigen, -1 wenn nichts davon weiterführt und der Mentor hinüberhilft.</summary>
    int? Entscheidet(Berggruppe g, Lagenart lage, IReadOnlyList<Was> moeglich);
    /// <summary>So geht der Versuch an dieser Stelle aus.</summary>
    Ergebnis Ausgang(Berggruppe g, Stelle st, Ergebnis e, int fehlversuche);
    /// <summary>Kommen sie an dieser Stelle nach den normalen Regeln gar nicht weiter, hilft der Mentor hinüber.</summary>
    bool HilftHinueber(Berggruppe g);
    /// <summary>Nach jedem Schritt: Keinem geht es schlechter, als es die Geschichte erlaubt.</summary>
    void Danach(Berggruppe g);
}

// Was die Regie auf der Tour auslösen kann. Gerufen wird es nur von dort
public sealed partial class Bergtour
{
    public IRegie? Regie { get; set; }

    private Ergebnis MitRegie(Berggruppe g, Stelle st, Ergebnis e, int fehlversuche) => Regie is { } r ? r.Ausgang(g, st, e, fehlversuche) : e;
    /// <summary>Sie bleiben, wo sie sind, zum Rasten oder zum Schlafen.</summary>
    internal void RegieRuhe(Berggruppe g, double stunden, bool lager) { Ruhe(g, stunden, lager); g.NeuEntscheiden = true; g.Anlass = g.Abwaerts ? Lagenart.Abstieg : Lagenart.NeueStelle; Regie?.Danach(g); }
    /// <summary>Zeit, in der sie üben oder etwas tun.</summary>
    internal void RegieZeit(Berggruppe g, double stunden) => Vor(g, stunden);
    internal void RegieUmkehren(Berggruppe g) { if (!g.Abwaerts) KehreUm(g); }
    internal void RegieTempo(Berggruppe g, Technik t) { g.Technik = t; g.NeuEntscheiden = true; }
    /// <summary>Über die Stelle hinweg, vor der sie stehen, in der Zeit, die sie sonst dauert.</summary>
    internal void RegieHinueber(Berggruppe g)
    {
        if (g.Stelle >= g.Weg.Stellen.Count) return; Vor(g, g.Weg.Stellen[g.Stelle].Minuten / 60); g.Stelle++; g.OhneFortschritt = 0; g.Verirrt = g.VerirrtGemerkt = false; g.Seile.Clear(); g.NeuEntscheiden = true; g.Anlass = g.Abwaerts ? Lagenart.Abstieg : Lagenart.NeueStelle;
    }
}
