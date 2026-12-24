namespace MountainMaster.Kern;

/// <summary>Die zehn Fähigkeiten in der Reihenfolge von Kapitel 2. Kennungen wie in daten/kuerzel.json.</summary>
public enum Faehigkeit { Fels, Eis, Ausdauer, Kraft, Hoehe, Ueberleben, Orientierung, Risiko, Nerven, Fuehrung }

public enum Talentstufe { Niedrig, Normal, Gut, Elite, Aussergewoehnlich }

/// <summary>Wo das Talent liegt.</summary>
public enum Schwerpunkt { Allrounder, FelsBigWall, EisMixed, Hoehe, AusdauerTempo, UeberlebenEntdecken, Expeditionsleitung }

/// <summary>Die Arten in der Reihenfolge, in der sie gewürfelt werden (P206).</summary>
public enum EigenschaftArt { Koerper, Charakter, MachtNie, Mag, Gegend }

/// <summary>Kennungen für Daten und Spielstand und die deutschen Namen, unter denen die Listen in daten/ die Dinge führen.</summary>
public static class Begriffe
{
    public const int AnzahlFaehigkeiten = 10;

    public static readonly IReadOnlyList<string> FaehigkeitCodes = new[] { "rock_climbing", "ice_climbing", "endurance", "strength", "altitude", "survival", "navigation", "risk_assessment", "mental", "leadership" };
    public static readonly IReadOnlyList<string> TalentCodes = new[] { "LOW", "NORMAL", "GOOD", "ELITE", "EXCEPTIONAL" };
    public static readonly IReadOnlyList<string> SchwerpunktCodes = new[] { "ALPINE_ALL_ROUNDER", "ROCK_BIG_WALL", "ICE_MIXED", "HIGH_ALTITUDE", "ENDURANCE_SPEED", "SURVIVAL_EXPLORER", "EXPEDITION_LEADER" };
    /// <summary>So heißen die Schwerpunkte in daten/eigenschaften_verteilung.json.</summary>
    public static readonly IReadOnlyList<string> SchwerpunktInDaten = new[] { "Allrounder", "Fels und Big Wall", "Eis und Mixed", "Höhe", "Ausdauer und Tempo", "Überleben und Entdecken", "Expeditionsleitung" };

    public static string Code(this Faehigkeit f) => FaehigkeitCodes[(int)f];
    public static string Code(this Talentstufe t) => TalentCodes[(int)t];
    public static string Code(this Schwerpunkt s) => SchwerpunktCodes[(int)s];

    public static Talentstufe? Talent(string code) => Stelle(TalentCodes, code) is int i ? (Talentstufe)i : null;
    public static Schwerpunkt? SchwerpunktVon(string code) => Stelle(SchwerpunktCodes, code) is int i ? (Schwerpunkt)i : null;

    private static int? Stelle(IReadOnlyList<string> liste, string code)
    {
        for (int i = 0; i < liste.Count; i++) if (liste[i] == code) return i;
        return null;
    }
}
