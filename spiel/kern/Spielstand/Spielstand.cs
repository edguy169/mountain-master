using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace MountainMaster.Kern;

/// <summary>
/// Ein Spielstand (S0.5, P313, P325). Er kennt seine Version und den Stand des Würfels. Gespeichert wird nur, was später jemand
/// ausliest: <see cref="Stand"/> nehmen die späteren Pakete auf (Kletterer, Tour, Tagebuch), jedes mit eigenen Namen darin.
/// </summary>
public sealed class Spielstand
{
    /// <summary>Die Version, die dieser Kern schreibt. Wer das Format ändert, zählt hoch und trägt in <see cref="SpielstandDatei.Schritte"/> den Schritt von der alten Version ein.</summary>
    public const int AktuelleVersion = 1;

    [JsonPropertyName("version")] public int Version { get; set; } = AktuelleVersion;
    [JsonPropertyName("wuerfel")] public Zufall.ZustandsDaten? Wuerfel { get; set; }
    [JsonPropertyName("stand")] public JsonObject Stand { get; set; } = new();

    /// <summary>Neuer Spielstand mit dem Stand dieses Würfels.</summary>
    public static Spielstand Von(Zufall wuerfel, JsonObject? stand = null) =>
        new() { Version = AktuelleVersion, Wuerfel = wuerfel.Zustand, Stand = stand ?? new JsonObject() };

    /// <summary>Würfel mit dem gespeicherten Stand, macht genau da weiter, wo gespeichert wurde.</summary>
    public Zufall WuerfelWiederherstellen()
    {
        if (Wuerfel is null) throw new SpielstandException("spielstand.ohne_wuerfel");
        var z = new Zufall(0);
        z.SetzeZustand(Wuerfel);
        return z;
    }
}
