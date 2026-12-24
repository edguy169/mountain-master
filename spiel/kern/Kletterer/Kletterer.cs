namespace MountainMaster.Kern;

/// <summary>
/// Ein Kletterer. Im fertigen Spiel gibt es Tausende, darum nur das Nötige: zehn Zahlen als Bytes und die Eigenschaften
/// als Nummern in <see cref="Eigenschaften"/>.
/// </summary>
public sealed partial class Kletterer
{
    public int Nummer { get; set; }
    public string Vorname { get; set; } = "";
    public string Nachname { get; set; } = "";
    public bool Frau { get; set; }
    public DateOnly Geburtstag { get; set; }
    /// <summary>Land der Herkunft wie in daten/herkunft.json, etwa GERMAN.</summary>
    public string Land { get; set; } = "";
    /// <summary>Wohnort: Bergregion (Kennung) oder Stadt, wie in daten/namen.json.</summary>
    public string Heimat { get; set; } = "";
    /// <summary>Namensliste, Kinder und Geschwister erben sie (P310).</summary>
    public string Namensliste { get; set; } = "";
    public Talentstufe Talent { get; set; }
    public Schwerpunkt Schwerpunkt { get; set; }
    /// <summary>Die zehn Fähigkeiten in der Reihenfolge von <see cref="Faehigkeit"/>, je 1 bis 10.</summary>
    public byte[] Koennen { get; set; } = { 1, 1, 1, 1, 1, 1, 1, 1, 1, 1 };
    /// <summary>Eigenschaften und Vorlieben als Nummern, in der Reihenfolge, in der sie dazukamen.</summary>
    public List<byte> Eigenschaften { get; set; } = new();

    public string Name => Nachname.Length == 0 ? Vorname : Vorname + " " + Nachname;

    public int this[Faehigkeit f]
    {
        get => Koennen[(int)f];
        set => Koennen[(int)f] = value is >= 1 and <= 10 ? (byte)value : throw new ArgumentOutOfRangeException(nameof(value), "Fähigkeiten gehen von 1 bis 10");
    }

    /// <summary>Derselbe Mensch noch einmal, damit eine Rechnung nebenher nicht merkt, wenn sich das Original ändert.</summary>
    internal Kletterer Kopie() { var k = (Kletterer)MemberwiseClone(); k.Koennen = (byte[])Koennen.Clone(); k.Eigenschaften = new(Eigenschaften); return k; }

    public bool Hat(Eigenschaft e) => Eigenschaften.Contains(e.Nr);

    public int Alter(DateOnly am) => am.Year - Geburtstag.Year - (am.Month < Geburtstag.Month || (am.Month == Geburtstag.Month && am.Day < Geburtstag.Day) ? 1 : 0);
}
