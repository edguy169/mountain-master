using System.Text.Json.Nodes;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Leute;

namespace MountainMaster.Kern;

/// <summary>Die Kindheit läuft vor der Welt, deshalb hält sie der Rechenkern selbst (WM1.5).</summary>
public sealed partial class Spielkern
{
    private const string KindheitImStand = "kindheit";

    /// <summary>Die laufende oder gerade fertige Kindheit, sonst nichts.</summary>
    public Kindheit? Kindheit { get; internal set; }

    /// <summary>Fängt mit vier Jahren an, in einem eigenen Spielstand wie jede Karriere.</summary>
    public Kindheit BeginneKindheit(Kindheitsangaben angaben)
    {
        if (Karrierewelt is not null) throw new InvalidOperationException("Es läuft schon eine Karriere. In derselben Welt gibt es keine neue Kindheit");
        return Kindheit = MountainMaster.Kern.Karriere.Leute.Kindheit.Beginne(this, angaben);
    }

    /// <summary>Man ist 18: Die Welt entsteht, mit dem Freund, den Mentoren und allem, was man kann.</summary>
    public Karrierewelt KarriereNachKindheit(Karriereangaben? angaben = null)
    {
        if (Kindheit is not { Stand: Kindheitsstand.Fertig } k) throw new InvalidOperationException("Die Kindheit ist noch nicht zu Ende");
        var welt = BeginneKarriere((angaben ?? new()) with { Spieler = k.Spieler });
        welt.Beziehungen.Notiere(welt.Spieler, TextRef.Von("karriere_woche.er_neue_woche"));   // sonst wäre der Plan der Kindheit still weg (WM-FUNDE 2, S F8)
        return welt;
    }

    /// <summary>Zum Speichern und Laden mitten in der Kindheit.</summary>
    internal void SpeichereKindheit(JsonObject stand) { if (Kindheit is { } k) stand[KindheitImStand] = k.Speichern(); }
    internal void LadeKindheit(JsonObject stand) { Kindheit = stand[KindheitImStand] is JsonObject o ? MountainMaster.Kern.Karriere.Leute.Kindheit.Laden(this, o) : null; Kindheit?.Lehrtour?.HaengeWetter(); }
}
