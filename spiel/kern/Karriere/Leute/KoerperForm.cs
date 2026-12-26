namespace MountainMaster.Kern;

// Was der Körper aus der Welt mitbringt (WM1.3). Der Abzug am Berg zählt es mit (FIX-9)
public sealed partial class Koerper
{
    /// <summary>So viele Punkte fehlen ihm durch fehlende Form in Fels, Eis, Ausdauer und Kraft (P62), null bei voller Form.</summary>
    public double[]? FormFehlt { get; internal set; }
}

public sealed partial class Spielkern
{
    /// <summary>Er beginnt mit diesem Körper, null heißt gesund und ausgeruht.</summary>
    internal void SetzeKoerper(int nr, System.Text.Json.Nodes.JsonObject? stand) { _koerper.Remove(nr); if (stand is not null) _koerper[nr] = MountainMaster.Kern.Koerper.Laden(stand, Kartei[nr], Koerperregeln); }

    /// <summary>
    /// Diese Leute stehen so am Berg, wie es ihnen in der Welt gerade geht: Verletzungen, Dauerschäden, Alter, Form und Verfassung (Anfrage 5). Ohne laufende Karriere passiert nichts. Wer seine
    /// Körper vor einer Tour mit <see cref="VergissKoerper"/> leert, ruft es danach.
    /// </summary>
    public void KoerperAusDerWelt(IEnumerable<int> leute)
    {
        if (Karrierewelt is not { } k) return;
        foreach (int w in leute) if (k.Bestand.Lebt(w) && Kartei.Finde(w) is not null) { _koerper.Remove(w); if (k.Leute.KoerperAmBerg(w) is { } x) _koerper[w] = x; }
    }
}
