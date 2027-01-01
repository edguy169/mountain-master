using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern;

/// <summary>Was gerade auf den Körper wirkt.</summary>
/// <param name="Gefuehlt">Temperatur mit Wind, sie zählt für die Kälte (P63).</param>
/// <param name="Nass">Hier wird er sofort völlig durchnässt, in der Hängematte und im Portaledge ohne Sturmzelt bei Regen und Sturm.</param>
/// <param name="Himmel">Was von oben kommt, danach wird er nass oder trocken (P338).</param>
public readonly record struct Umgebung(DateOnly Tag, double Hoehe, double Grad, double Gefuehlt, bool Nass = false, Himmel Himmel = Himmel.Trueb)
{
    public static Umgebung Aus(Wetter w, string zone, double hoehe, DateOnly tag, double stunde, bool nass = false)
        => Von(w, w.Um(zone, hoehe, tag, stunde), zone, hoehe, tag, stunde, nass);
    /// <summary>Dasselbe, wenn das Wetter dieser acht Stunden schon nachgeschlagen ist.</summary>
    public static Umgebung Von(Wetter w, in Wetterschritt s, string zone, double hoehe, DateOnly tag, double stunde, bool nass = false)
    {
        // Bei Frost ist es gleich, ob die Sonne scheint, dann wird nach dem Tageslicht gar nicht erst gefragt
        var jetzt = s.Zur(stunde); var himmel = jetzt.RegenMm > 0 ? Himmel.Regen : jetzt.SchneeCm > 0 ? Himmel.Schnee : s.Phase == Phase.Gut && s.Grad >= 0 && w.Hell(zone, tag) is var (von, bis) && stunde >= von && stunde < bis ? Himmel.Sonne : Himmel.Trueb;
        return new Umgebung(tag, hoehe, s.Grad, s.Gefuehlt, nass, himmel);
    }
}

/// <summary>Was von oben kommt. Trüb heißt Wolken oder Nacht, aber trocken.</summary>
public enum Himmel : byte { Trueb, Sonne, Regen, Schnee }

/// <summary>Plätze zum Rasten und Schlafen mit ihrer Erholung (Kapitel "Was jede Fähigkeit am Berg macht" und P123).</summary>
public enum Platzart : byte { ImSeil, OhneSchutz, Windmauer, Haengematte, Schneehoehle, Zelt, Portaledge, PortaledgeSturm, Huette, Basislager }

public enum Schlafsack : byte { Gut, Angeschlagen, Keiner }

/// <summary>Wo und womit jemand rastet oder schläft.</summary>
/// <param name="Weniger">So viel Energie bringt die Nacht weniger, weil der Schlafplatz in der Wand angeschlagen ist.</param>
/// <param name="Kunstfaser">Der Schlafsack ist aus Kunstfaser, darin macht Nässe nichts aus. Trocken wird man davon nicht.</param>
public readonly record struct Rastplatz(Platzart Art, bool Biwaksack = false, Schlafsack Schlafsack = Schlafsack.Gut, double Weniger = 0, bool Kunstfaser = false)
{
    /// <summary>Liegt er im Freien? Dann zählt der Himmel, wenn es ums Nasswerden und Trocknen geht.</summary>
    public bool ImFreien => Kaelte is not (Kaelteort.Warm or Kaelteort.Zelt);

    /// <summary>Kommt der Regen durch? Ein Biwaksack hält ihn ab, in der Wand nicht (P123).</summary>
    public bool RegnetHinein => ImFreien && (!Biwaksack || Art is Platzart.Haengematte or Platzart.Portaledge);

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

/// <summary>Wie schlimm die Kälte ihm nach einer Strecke oder einer Wartezeit zusetzt, vorausgerechnet (EICHEN-N Punkt 7).</summary>
/// <param name="Kalt">0 bis 3, wie beim Entscheiden.</param>
/// <param name="Erfroren">Wie schwer die Erfrierungen dann sind, 0 bis 3, wie bei Verletzungen.</param>
public readonly record struct Kaeltefolge(int Kalt, int Erfroren);
/// <summary>Ein Stück Zeit an einem Ort, für die Frage, wie kalt einem bis dahin wird.</summary>
public readonly record struct Kaltstueck(double Stunden, Kaelteort Ort, Func<double, Umgebung> Luft, double Merkt, Rastplatz? Platz);
