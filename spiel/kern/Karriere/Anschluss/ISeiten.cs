namespace MountainMaster.Kern.Karriere;

/// <summary>
/// Anschluss von Thema 8, Seiten (WM7.1, WM7.2). Es zeigt nur, was die anderen wissen, und schickt die Entscheidungen des Spielers zurück. Dem Gerüst sagt es, was es schon zeigen kann.
/// </summary>
public interface ISeiten
{
    /// <summary>Gibt es Seiten, die den Spieler fragen? Solange nicht, entscheidet seine Figur selbst.</summary>
    bool FragtSpieler { get; }
    /// <summary>Spielt der Spieler seine Touren selbst am Berg? Solange nicht, rechnet Thema 1 sie wie bei allen anderen.</summary>
    bool SpieltAmBerg { get; }
    /// <summary>Der Spieler klettert diese Fahrt gerade auf der Karte und will heim (Anfrage 79). Ja heißt, die Seiten bringen ihn hinunter, sonst endet die Fahrt sofort.</summary>
    bool BringtHeim(Fahrt f) => false;
    /// <summary>Die letzte Führung, die der Spieler selbst gespielt hat, nach ihrem ersten Tag.</summary>
    DateOnly GefuehrtAm => default;
}
