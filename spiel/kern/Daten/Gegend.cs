namespace MountainMaster.Kern;

/// <summary>
/// Ein Eintrag aus massive/index.json, also eine Gegend, die man auswählen kann. Geladen wird immer nur die ausgewählte,
/// die Reihenfolge der Liste sagt nichts. <see cref="Da"/> ist falsch, wenn der Ordner auf diesem Rechner fehlt (ohne Kartenpaket).
/// </summary>
public sealed record Gegend(int Nr, string Ordner, string Name, string Art, int Felder, int Routen, int Version, bool Da);
