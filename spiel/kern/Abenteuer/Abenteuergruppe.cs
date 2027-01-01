using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;

namespace MountainMaster.Kern.Abenteuer;

public enum Abenteuerstand : byte { Unterwegs, AmZiel, Aufgegeben, Gerettet, Tot }

/// <summary>Was die Gruppe an einem Tag tut (P344).</summary>
public enum Abenteuertat : byte { Weiter, Pause, Aussitzen, Umkehren, HilfeRufen, Allein, Mitnehmen, Warten, Zuruecklassen, ZumWasser, Hindurch, Umweg, HilfeHolen }

/// <summary>Was der Spieler tut, wenn Wasser im Weg liegt: gefragt werden oder immer dasselbe (S8.1b, Frage 20).</summary>
public enum Wasserwahl : byte { Fragen, Umweg, Hindurch }

/// <summary>Wie sie die Vorräte einteilen. Von selbst gibt es halbe Rationen, sobald sie sonst nicht reichen (P170).</summary>
public enum Einteilung : byte { VonSelbst, Voll, Halb }

/// <summary>Einer liegt in einer Spalte und ist noch nicht heraus (P113).</summary>
internal sealed class Spaltenlage { public double Tiefe; public int Wand, Versuche; public Unfallfolge Verletzt; public bool Gehalten, Gemeldet; }

/// <summary>Leute, die zusammen gehen, mit allem, was sie dabeihaben.</summary>
public sealed class Abenteuergruppe
{
    public int Nr { get; internal set; }
    public List<Mitglied> Leute { get; } = new();
    public int Leiter { get; internal set; }
    public Abenteuerstand Stand { get; internal set; }
    /// <summary>Kilometer auf der Route.</summary>
    public double Km { get; internal set; }
    /// <summary>1 zum Ziel, -1 zurück.</summary>
    public int Richtung { get; internal set; } = 1;
    /// <summary>Sie haben aufgegeben und gehen nur noch bis hierher.</summary>
    public double? AufgebenBis { get; internal set; }
    public bool GibtAuf => AufgebenBis is not null;

    public double Rationen { get; internal set; }
    /// <summary>Wasser in kg, nur in der Wüste.</summary>
    public double Wasser { get; internal set; }
    public int Kamele { get; internal set; }
    /// <summary>Tage, seit die Kamele zuletzt getrunken haben.</summary>
    public int KameleOhne { get; internal set; }
    public int Medizin { get; internal set; }
    public bool Funk { get; internal set; }
    public Einteilung Einteilung { get; set; }
    public bool HalbeRationen { get; internal set; }
    public List<Geraetezustand> Zelte { get; } = new();
    /// <summary>Wo bestellter Nachschub liegt, Nummern aus <see cref="Abenteuerkarte.Orte"/>.</summary>
    public SortedSet<int> Nachschub { get; } = new();

    /// <summary>Tage seit der letzten Pause, dem letzten Dorf und dem letzten Brunnen.</summary>
    public int SeitPause { get; internal set; }
    public int SeitDorf { get; internal set; }
    public double LetzterBrunnenKm { get; internal set; }
    /// <summary>Sie gehen zurück zum letzten Brunnen, weil das Wasser nicht bis zum nächsten reicht. Danach geht es wieder weiter.</summary>
    public double? WasserBis { get; internal set; }
    /// <summary>Kilometer des letzten Orts, an dem es Essen gibt, so lange man will.</summary>
    public double AmOrt { get; internal set; } = -1;
    /// <summary>Tage hintereinander im Sturm.</summary>
    public int Sturmtage { get; internal set; }
    public bool Verirrt { get; internal set; }
    public int Verirrtage { get; internal set; }
    /// <summary>Hilfe ist gerufen und kommt frühestens an diesem Tag.</summary>
    public DateOnly? HilfeAb { get; internal set; }
    /// <summary>Die Hilfe kommt zu Fuß aus dem nächsten Dorf und nicht geflogen (S8.1b, Frage 26).</summary>
    public bool AusDemDorf { get; internal set; }
    /// <summary>Wen sie mitnehmen, weil er nicht mehr allein gehen kann.</summary>
    public HashSet<int> Mitgenommen { get; } = new();
    public Abenteuertat Heute { get; internal set; }
    public double HeuteKm { get; internal set; }
    public double HeuteStunden { get; internal set; }

    internal readonly Dictionary<int, Spaltenlage> InSpalte = new(); internal readonly Dictionary<int, int> Geredet = new(); internal readonly HashSet<int> Tote = new(); internal readonly Dictionary<string, int> Zuletzt = new(StringComparer.Ordinal); internal int Notfall, BeiIhm, WasserStufe; internal string? AmWasser; internal double RestUhr, RestStunden, UmwegStunden, VonKm;
    internal Bergwetter LetztesWetter; internal Lagenart Anlass = Lagenart.Planen; internal bool Morgens, NeuEntscheiden, WasserGemeldet, KnappGemeldet, HeissGemeldet, DoppeltGemeldet, KeineHilfeGemeldet; internal int Knapp, GefragtAm;

    /// <summary>An diesem Tag haben sie zuletzt Räuber getroffen, die ihnen nichts taten.</summary>
    internal int? Raeuber => Zuletzt.TryGetValue(Abenteuer.Raeuber, out int t) ? t : null;
    public IEnumerable<Mitglied> Lebende { get { foreach (var l in Leute) if (l.Lebt) yield return l; } }
    public bool Aktiv => Stand == Abenteuerstand.Unterwegs;
    public Mitglied Von(int nummer) => Leute.First(l => l.Nummer == nummer);
}

/// <summary>Was der Spieler tun kann.</summary>
/// <param name="Gefahr">Wie gefährlich es seinem Kletterer vorkommt, 0 bis 100 (P170).</param>
/// <param name="Tage">So viele Tage schätzt er noch.</param>
public sealed record Abenteuerwahl(Abenteuertat Tat, double Gefahr, double Tage)
{
    /// <summary>Was sein Kletterer davon hält, als Schlüssel in den Texten.</summary>
    public string? Meinung { get; init; }
}
/// <summary>Der Spieler muss entscheiden, denn etwas hat sich geändert.</summary>
/// <param name="Wer">Um wen es geht, 0 um alle.</param>
/// <param name="Rat">Nummer in den Wahlen, was sein Kletterer von sich aus täte.</param>
public sealed record Abenteuerfrage(int Gruppe, Lagenart Anlass, int Wer, IReadOnlyList<Abenteuerwahl> Wahlen, int Rat)
{
    /// <summary>Kennung des Ereignisses, um das es geht, etwa abenteuer.fluss, sonst null.</summary>
    public string? Worum { get; init; }
}
/// <summary>Ein Tag einer Gruppe, für Karte und Tagebuch.</summary>
public sealed record Abenteuertag(DateOnly Tag, int Gruppe, Abenteuertat Tat, double VonKm, double BisKm, double Stunden);
