using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern;

/// <summary>Was gerade auf den Körper wirkt.</summary>
/// <param name="Gefuehlt">Temperatur mit Wind, sie zählt für die Kälte (P63).</param>
/// <param name="Nass">Völlig durchnässt, etwa in der Hängematte im Sturm oder in der Daune bei Regen.</param>
public readonly record struct Umgebung(DateOnly Tag, double Hoehe, double Grad, double Gefuehlt, bool Nass = false)
{
    public static Umgebung Aus(Wetter w, string zone, double hoehe, DateOnly tag, double stunde, bool nass = false)
    {
        var s = w.Um(zone, hoehe, tag, stunde);
        return new Umgebung(tag, hoehe, s.Grad, s.Gefuehlt, nass);
    }
}

/// <summary>Plätze zum Rasten und Schlafen mit ihrer Erholung (Kapitel "Was jede Fähigkeit am Berg macht" und P123).</summary>
public enum Platzart : byte { ImSeil, OhneSchutz, Windmauer, Haengematte, Schneehoehle, Zelt, Portaledge, PortaledgeSturm, Huette, Basislager }

public enum Schlafsack : byte { Gut, Angeschlagen, Keiner }

/// <summary>Wo und womit jemand rastet oder schläft.</summary>
/// <param name="Weniger">So viel Energie bringt die Nacht weniger, weil der Schlafplatz in der Wand angeschlagen ist.</param>
public readonly record struct Rastplatz(Platzart Art, bool Biwaksack = false, Schlafsack Schlafsack = Schlafsack.Gut, double Weniger = 0)
{
    /// <summary>Welche Spalte der Kältetabellen gilt.</summary>
    public Kaelteort Kaelte => Art switch
    {
        Platzart.Huette or Platzart.Basislager => Kaelteort.Warm,
        Platzart.Zelt or Platzart.Schneehoehle or Platzart.PortaledgeSturm => Kaelteort.Zelt,
        Platzart.Haengematte or Platzart.Portaledge or Platzart.Windmauer => Kaelteort.Biwaksack,
        _ => Biwaksack ? Kaelteort.Biwaksack : Kaelteort.ImFreien,
    };
}

/// <summary>Die Spalten der Kältetabellen (P63). Warm ist die Hütte, das warme Lager und das Tal.</summary>
public enum Kaelteort : byte { Unterwegs, Biwaksack, ImFreien, Zelt, Warm }

/// <summary>Wo jemand den Tag verbracht hat, für die Krankheiten (P65).</summary>
public enum Aufenthalt : byte { Anmarsch, Basislager, Berg }

/// <summary>Was über einen Tag für den Körper zählt.</summary>
/// <param name="Schlafhoehe">Wo er in dieser Nacht schläft, danach passt er sich an (P64).</param>
/// <param name="HoechsterPunkt">Wie hoch er am Tag war. Ohne Angabe das Höchste aus den Bewegungen dieses Tages.</param>
/// <param name="Rationen">Gegessene Tagesrationen, 1 ist satt.</param>
/// <param name="GradMax">Höchste Temperatur am Tag, für den Durst.</param>
/// <param name="Bergtag">War er am Berg unterwegs? Dann droht mit einer alten Verletzung ein Rückfall (P121).</param>
/// <param name="Pflege">Überleben dessen, der ihn pflegt, 0 wenn niemand (P120).</param>
public readonly record struct Tageslage(DateOnly Tag, double Schlafhoehe, Aufenthalt Wo = Aufenthalt.Berg, double? HoechsterPunkt = null, double Rationen = 1, bool Wasser = true, double GradMax = 0, bool Bergtag = false, double Pflege = 0);
