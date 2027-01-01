using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace MountainMaster.Kern;

/// <summary>Was in einem Spielstand steckt. Einzelne Touren und Karriere haben nichts miteinander zu tun, ein Spielstand ist immer genau eins davon.</summary>
public enum Spielart : byte { Tour, Karriere }

/// <summary>Was die Liste der Spielstände zeigt, ohne die Datei ganz zu lesen. Steht deshalb vorn in der Datei.</summary>
public sealed class Standangaben
{
    /// <summary>Kennungen von Karte und Berg der Tour, leer in der Karriere.</summary>
    [JsonPropertyName("gebiet")] public string Gebiet { get; set; } = "";
    [JsonPropertyName("berg")] public string Berg { get; set; } = "";
    /// <summary>Der Tag im Spiel, bei einer Tour nur das Jahr mit Monat, solange sie nicht läuft.</summary>
    [JsonPropertyName("tag")] public string Tag { get; set; } = "";
    /// <summary>Name der eigenen Figur, wenn es sie schon gibt.</summary>
    [JsonPropertyName("name")] public string Name { get; set; } = "";
    /// <summary>Läuft die Tour, oder ist sie noch in der Planung oder schon vorbei? In der Karriere immer ja.</summary>
    [JsonPropertyName("laeuft")] public bool Laeuft { get; set; }
    /// <summary>Die Tour ist vorbei und abgeräumt, es gibt darin nichts mehr zu spielen. So einer steht nicht in der Liste, und die nächste Tour nimmt seinen Platz.</summary>
    [JsonPropertyName("leer")] public bool Leer { get; set; }
    /// <summary>Mit endgültigem Tod. So einen Stand kann man nicht kopieren, sonst gäbe es das freie Laden doch wieder (P22).</summary>
    [JsonPropertyName("endgueltig")] public bool Endgueltig { get; set; }
}

/// <summary>
/// Ein Spielstand (S0.5, P313, P325). Er kennt seine Version und den Stand des Würfels. Gespeichert wird nur, was später jemand
/// ausliest: <see cref="Stand"/> nehmen die späteren Pakete auf (Kletterer, Tour, Tagebuch), jedes mit eigenen Namen darin.
/// </summary>
public sealed class Spielstand
{
    /// <summary>Die Version, die dieser Kern schreibt. Wer das Format ändert, zählt hoch und trägt in <see cref="SpielstandDatei.Schritte"/> den Schritt von der alten Version ein.</summary>
    public const int AktuelleVersion = 1;

    [JsonPropertyName("version")] public int Version { get; set; } = AktuelleVersion;
    /// <summary>"tour" oder "karriere". Fehlt sie, ist es ein älterer Stand, und der ist eine Tour.</summary>
    [JsonPropertyName("art"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? ArtImStand { get; set; }
    [JsonPropertyName("angaben"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public Standangaben? Angaben { get; set; }
    [JsonPropertyName("wuerfel")] public Zufall.ZustandsDaten? Wuerfel { get; set; }
    /// <summary>Prüfsumme über <see cref="Stand"/>. Fehlt darin später etwas, gilt die Datei als beschädigt, statt dass es still neu angelegt wird (FIX-13, Fund 129). Ältere Stände haben keine.</summary>
    [JsonPropertyName("summe"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? Summe { get; set; }
    /// <summary>Passt der Inhalt zur Prüfsumme?</summary>
    [JsonIgnore] public bool Heil { get; set; } = true;
    [JsonPropertyName("stand")] public JsonObject Stand { get; set; } = new();

    [JsonIgnore] public Spielart Art { get => ArtAus(ArtImStand); set => ArtImStand = value == Spielart.Karriere ? "karriere" : "tour"; }
    internal static Spielart ArtAus(string? wort) => wort switch { null or "tour" => Spielart.Tour, "karriere" => Spielart.Karriere, _ => throw new SpielstandException("spielstand.format", ("grund", wort)) };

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
