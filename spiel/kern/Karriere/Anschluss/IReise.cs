namespace MountainMaster.Kern.Karriere;

/// <summary>Womit der Spieler fährt (P73, WM-BEHEBEN D). Leer heißt: wie vorgeschlagen.</summary>
/// <param name="Hin">Die Kennung einer <see cref="Reisezeile"/>, ebenso <paramref name="Zurueck"/>.</param>
/// <param name="Bergflug">Zum Berg fliegen oder zu Fuß gehen, null wie vorgeschlagen.</param>
/// <param name="Material">Das Gepäck der Expedition zum Berg fliegen lassen (P158), null wie vorgeschlagen.</param>
/// <param name="Bleibt">Er fährt danach nicht heim, sondern bleibt erst einmal dort (P226). Nur wer leitet.</param>
public sealed record Reisewahl(string Hin = "", string Zurueck = "", bool? Bergflug = null, bool Bleibt = false, bool? Material = null)
{
    /// <summary>Im eigenen Auto andere mitnehmen, und vor der Nummer dessen, bei dem man mitfährt.</summary>
    public const string Mitnehmen = "mitnehmen", Mitfahren = "mit_";
}

/// <summary>Warum eine Art zu reisen gerade nicht geht.</summary>
public enum Reisegrund : byte { Geht, Meer, KeineStrecke, NichtMehr, KeinAuto, KeinGeld, ZuSpaet, TeamKannNicht, SchonWasVor, AutoDort, AutoDaheim, NurLeiter }

/// <summary>Eine Art, hin oder zurück zu kommen, fertig gerechnet für den Spieler.</summary>
/// <param name="Id">Was in <see cref="Reisewahl"/> steht.</param>
/// <param name="Preis">M für ihn, einfache Strecke.</param>
/// <param name="FreiKg">So viel Gepäck ist frei (P132).</param>
/// <param name="GepaeckM">Was das übrige Gepäck kostet, nur auf einer Expedition und nur hin.</param>
/// <param name="Da">Der Tag am Berg oder der Morgen zuhause.</param>
/// <param name="Mit">Wer im selben Auto sitzt, ohne ihn selbst.</param>
/// <param name="Fahrer">Wessen Auto es ist, 0 beim eigenen und überall sonst.</param>
/// <param name="Tage">Wie viele Tage später als das Team, nur bei <see cref="Reisegrund.ZuSpaet"/>.</param>
/// <param name="Wer">Wer so lange nicht kann, nur bei <see cref="Reisegrund.TeamKannNicht"/>.</param>
public sealed record Reisezeile(string Id, Reiseart Art, int Preis, double Dauer, double FreiKg, int GepaeckM, DateOnly Da, bool An, bool Vorschlag, Reisegrund Grund = Reisegrund.Geht, IReadOnlyList<int>? Mit = null, int Fahrer = 0, string Hafen = "", string Zielhafen = "", int Tage = 0, int Wer = 0);

/// <summary>Zu Fuß oder mit dem Flugzeug bis zum Berg (P73, P74).</summary>
/// <param name="Preis">M für ihn, hin und zurück, 0 zu Fuß.</param>
public sealed record Bergwegzeile(bool Fliegt, string Nach, bool Hubschrauber, int Preis, double Gehtage, int Ruhetage, double FreiKg, bool An, bool Vorschlag, Reisegrund Grund = Reisegrund.Geht);

/// <summary>Das Gepäck der Expedition zum Berg fliegen lassen statt es tragen zu lassen (P158).</summary>
/// <param name="Preis">Was alle Flüge zusammen kosten. <paramref name="Spart"/> ist, was die Träger dafür weniger kosten.</param>
/// <param name="Rest">Dieser Teil des Wegs bleibt für die Träger.</param>
public sealed record Materialflug(int Fluege, int Preis, int Spart, double Rest, bool An, bool Vorschlag);

/// <summary>Alles, was es bei einer Reise zu wählen gibt, und was dabei herauskommt.</summary>
/// <param name="Hin">Leer, wenn er schon unterwegs ist.</param>
/// <param name="Berg">Leer, wenn es dort keinen Flug gibt oder nichts mehr zu wählen ist.</param>
/// <param name="AmBerg">Der Tag, an dem das ganze Team da ist.</param>
/// <param name="Daheim">Der Morgen, an dem er wieder zuhause ist.</param>
/// <param name="Kosten">Alles zusammen für ihn, mit dem übrigen Gepäck.</param>
public sealed record Reiseauskunft(string Von, string Nach, IReadOnlyList<Reisezeile> Hin, IReadOnlyList<Reisezeile> Zurueck, IReadOnlyList<Bergwegzeile> Berg, DateOnly AmBerg, DateOnly Daheim, int Kosten)
{
    /// <summary>Wer seine Reise zahlt. Ist er es nicht selbst, kostet sie ihn nichts.</summary>
    public Reisezahler Zahlt { get; init; }
    /// <summary>Der Leiter hat gebucht, es gibt nichts zu wählen. Hin und zurück stehen nur die gebuchten Wege.</summary>
    public bool Gebucht { get; init; }
    /// <summary>Kann er danach dort bleiben, was er dort im Monat braucht, sonst 0.</summary>
    public int BleibenImMonat { get; init; }
    public bool Bleibt { get; init; }
    /// <summary>Der Tag, an dem die Tour vorbei ist und er dort bleibt oder heimfährt.</summary>
    public DateOnly Fort { get; init; }
}

/// <summary>Eine Fahrt, die man sich erst vorstellt, bevor sie im Fahrtenbuch steht.</summary>
public sealed record Reiseentwurf(string Ziel, DateOnly Abreise, int Bergtage, IReadOnlyList<int> Leute, Fahrtart Art, Reisewahl Wahl)
{
    /// <summary>Auf einem Abenteuer Nachschub einfliegen lassen, null wie vorgeschlagen.</summary>
    public bool? Nachschub { get; init; }
}
