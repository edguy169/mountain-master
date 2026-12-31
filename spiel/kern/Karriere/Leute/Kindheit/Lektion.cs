namespace MountainMaster.Kern.Karriere.Leute;

/// <summary>Wo auf der Tour eine Lektion dran ist. Kommen sie vorher schon weiter, ist sie dann eben gleich dran.</summary>
public enum Lektionsort : byte
{
    /// <summary>Am Ausgangspunkt, bevor es losgeht.</summary>
    Unten,
    /// <summary>So weit auf dem Weg hinauf.</summary>
    Hinauf,
    /// <summary>Vor der ersten Kletterstelle nach diesem Anteil.</summary>
    Fels,
    /// <summary>Vor dem ersten Stück über Eis oder Gletscher nach diesem Anteil.</summary>
    Eis,
    /// <summary>Vor der schwersten Stelle der ganzen Route.</summary>
    Schwerste,
    Oben,
    /// <summary>So weit auf dem Weg hinunter.</summary>
    Hinunter,
    /// <summary>Wieder unten.</summary>
    Zuhause,
}

/// <summary>Ein Knopf in einer Lektion.</summary>
/// <param name="Id">Damit heißen die Texte: Name des Knopfs und, wenn es ihn gibt, was daraus wird.</param>
/// <param name="Tut">Was auf der Tour passiert, siehe Lehrtour.Tu.</param>
/// <param name="Bleibt">Das war es noch nicht: Der Mentor sagt etwas dazu, und man wählt noch einmal. Der Knopf ist dann weg.</param>
/// <param name="Wenn">Diese Marke muss gesetzt sein, mit ! davor darf sie es nicht.</param>
public sealed record Lehrknopf(string Id, string Tut = "", bool Bleibt = false, string Wenn = "");

/// <summary>Eine Sache, die man auf einer festen Tour selbst macht (WM-KIND). Der Text steht unter karriere_kindheit mit der Tour und der Id.</summary>
/// <param name="Wer">Wer etwas dazu sagt: opa, mentor, freund, zweiter oder niemand.</param>
/// <param name="Zeigt">Was auf der Seite aufleuchtet, sonst der erste Knopf.</param>
/// <param name="Seite">Auf welcher Seite man es tut, leer am Berg.</param>
/// <param name="Lernt">Was man danach einmal gemacht hat.</param>
/// <param name="Wenn">Wie bei <see cref="Lehrknopf"/>.</param>
/// <param name="Tabelle">Dazu steht ein Vergleich nebeneinander, die Texte heißen tab_ mit Zeile und Spalte.</param>
/// <param name="Spaetestens">Kommt bis zu diesem Anteil kein Fels, ist sie trotzdem dran.</param>
/// <param name="Vorher">Was passiert, bevor die Lektion zu sehen ist.</param>
public sealed record Lektion(string Id, Lektionsort Wo, double Anteil, string Wer, Lehrknopf[] Knoepfe, string Zeigt = "", string Seite = "", string[]? Lernt = null, string Wenn = "", string Vorher = "", bool Notfall = false, bool Tabelle = false, double Spaetestens = 1);

/// <summary>Eine feste Tour: wer mitgeht, wann es ist und was man der Reihe nach macht.</summary>
/// <param name="Id">Zugleich der Schlüssel in daten/kindheit.json.</param>
/// <param name="Mit">Wer außer einem selbst am Seil ist.</param>
/// <param name="Abseilen">Hinunter geht es am Seil und nicht zu Fuß.</param>
/// <param name="Selbst">Ab hier entscheidet man alles selbst, dazwischen kommen die normalen Szenen.</param>
/// <param name="Uhr">Wann es losgeht.</param>
/// <param name="VonDerSeite">Los geht es am Ausgangspunkt auf der Seite der Tour, sonst gleich am Berg.</param>
/// <param name="Planen">Man sucht Berg und Route selbst aus und packt selbst, bevor es losgeht.</param>
/// <param name="Frei">Keine Regie mehr: Das Wetter ist echt, man entscheidet alles selbst, und es kann schiefgehen.</param>
/// <param name="Texte">So fangen ihre Texte an.</param>
public sealed record Lehrplantour(string Id, string Texte, int Alter, int Monat, int Tag, string[] Mit, Lektion[] Lektionen, bool Abseilen = false, bool Selbst = false, bool VonDerSeite = false, bool Bericht = true, double Uhr = 8, bool Planen = false, bool Frei = false);
