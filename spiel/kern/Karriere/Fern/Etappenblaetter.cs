using MountainMaster.Kern.Linien;

namespace MountainMaster.Kern.Karriere.Fern;

/// <summary>Schreibt das Blatt zu der Karte, die ein Rechenkern gerade geladen hat.</summary>
public static class Etappenblaetter
{
    public static Etappenblatt Baue(Spielkern k, bool mitLinien = true)
    {
        var m = k.Massiv ?? throw new InvalidOperationException("Keine Karte geladen"); var g = k.Gelaende!; var regeln = new Linienregeln(k.Daten!["linien"]); Blattbauer.Grob = new Bewegung.Bewegungsregeln(k.Daten["bewegung"], k.Daten["entscheiden_am_berg"]).Etappen;
        return Blattbauer.Baue(m, g, k.Lagerregeln, regeln, Array.Empty<Blattbauer.Rohlinie>(), Array.Empty<Einblick>());
    }
}
