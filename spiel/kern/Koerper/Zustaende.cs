namespace MountainMaster.Kern;

/// <summary>Was einem Kletterer fehlen kann (Kapitel "Die Zustände und was sie kosten", dazu die Krankheiten aus P65). Die Namen stehen auch in daten/koerper.json.</summary>
public enum Zustandsart : byte
{
    Knoechel, Beinbruch, Knie, Handgelenk, Hand, Schulter, Rippen, Ruecken, Gehirnerschuetterung, Gesicht, InnereVerletzung, Quetschung, OffeneWunde, Prellung,
    Blitz, ErfroreneFinger, ErfroreneZehen, Unterkuehlung, Durst, Hitze, Schneeblindheit, Lungenoedem, Hirnoedem, Panik, Vergiftung,
    Hoehenkrankheit, Hunger,
    Durchfall, Hoehenhusten, Lungenentzuendung, EntzuendeteWunde, Schlaganfall, Herzinfarkt,
}

/// <summary>Wie schlimm. Keine heißt, der Zustand ist nicht da.</summary>
public enum Stufe : byte { Keine, Leicht, Mittel, Schwer, SehrSchwer }

/// <summary>Ob einer noch gehen oder klettern kann (P322).</summary>
public enum Kann : byte { Selbst, NurGestuetzt, GehtNicht }

/// <summary>Antwort auf die Frage, ob er noch gehen oder klettern kann, und wievielmal so lang er dafür braucht (1 heißt normal).</summary>
public readonly record struct Fortkommen(Kann Kann, double Zeit);
