namespace MountainMaster.Kern.Entscheiden;

/// <summary>
/// Die kleinen Fragen mitten im Tun (FIX-15, F14 und F15). Gefragt wird nur der Spieler, der dabei ist und selbst entscheiden kann.
/// Wer nicht antworten will oder überspringt, bekommt, was sie ohnehin getan hätten.
/// </summary>
public sealed partial class Bergtour
{
    private Berggruppe? _kleinOffen;

    private bool DarfKlein(IEnumerable<Mitglied> leute) => Regie is null && Fern is null && Spielweise != Spielweise.Ueberspringen && leute.Any(l => l.Spieler && l.Lebt && l.Koerper.EntscheidetMit);

    private void StelleKleinfrage(Berggruppe g)
    {
        var k = g.Klein!; var ich = g.Lebende.FirstOrDefault(l => l.Spieler);
        if (ich is null || !ich.Koerper.EntscheidetMit) { Erledige(g, k.Rat); return; }
        var was = k.Seil ? new[] { Was.NochHinauf, Was.Kappen } : new[] { Was.Graben, Was.NichtGraben };
        var m = was.Select(a => new Moeglichkeit(a) { ZumZiel = false, Schritt = a == Was.NochHinauf ? k.Stunden : 0 }).ToArray();
        _kleinOffen = g; Frage = new Spielerfrage(g, Lagenart.Zwischenfall, ich, m, new double[2], 1, new Wunsch(k.Rat, Wunschart.Gern, 0), Array.Empty<(Mitglied, Wunsch)>());
    }

    private void Erledige(Berggruppe g, int nr)
    {
        var k = g.Klein!; g.Klein = null;
        if (k.Seil) { if (nr == 0) Vor(g, SeilGeholt(g, k.Helfer)); else SeilGekappt(g); return; }
        if (nr == 1) g.HoehleMisslang = g.Feld;
        Biwakiere(g, Was.Biwak, k.Stunden);
    }
}
