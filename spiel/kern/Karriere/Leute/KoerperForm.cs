namespace MountainMaster.Kern;

// Was der Körper aus der Welt mitbringt (WM1.3). Bis der Abzug am Berg es mitzählt (WM_ANFRAGEN), steht es hier nur bereit.
public sealed partial class Koerper
{
    /// <summary>So viele Punkte fehlen ihm durch fehlende Form in Fels, Eis, Ausdauer und Kraft (P62), null bei voller Form.</summary>
    public double[]? FormFehlt { get; internal set; }
}

public sealed partial class Spielkern
{
    /// <summary>
    /// Diese Leute stehen so am Berg, wie es ihnen in der Welt gerade geht: Verletzungen, Dauerschäden, Alter, Form und Verfassung (Anfrage 5). Ohne laufende Karriere passiert nichts. Wer seine
    /// Körper vor einer Tour mit <see cref="VergissKoerper"/> leert, ruft es danach.
    /// </summary>
    public void KoerperAusDerWelt(IEnumerable<int> leute)
    {
        if (Karrierewelt is not { } k) return;
        foreach (int w in leute) if (k.Bestand.Lebt(w) && Kartei.Finde(w) is not null) _koerper[w] = k.Leute.KoerperFuerTour(w);
    }
}
