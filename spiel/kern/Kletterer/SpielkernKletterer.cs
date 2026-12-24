using System.Text.Json.Nodes;

namespace MountainMaster.Kern;

/// <summary>Was der Rechenkern über die Kletterer hält.</summary>
public sealed partial class Spielkern
{
    private Anlage? _anlage;
    private Datenbestand? _anlageAus;

    /// <summary>Alle Kletterer dieses Spiels.</summary>
    public Kartei Kartei { get; } = new();

    /// <summary>Was man zum Erzeugen braucht, einmal aus den geladenen Daten gebaut.</summary>
    public Anlage Anlage
    {
        get
        {
            var daten = Daten ?? throw new InvalidOperationException("Der Kern ist noch nicht gestartet");
            if (_anlage is null || !ReferenceEquals(daten, _anlageAus))
            {
                _anlage = new Anlage(daten);
                _anlageAus = daten;
            }
            return _anlage;
        }
    }

    public Eigenschaften Eigenschaften => Anlage.Eigenschaften;

    /// <summary>Ein neuer Entwurf für die Seiten "New climber", schon gewürfelt.</summary>
    public NeuerKletterer NeuerKletterer(int jahr = Startregeln.ErstesJahr) => MountainMaster.Kern.NeuerKletterer.Gewuerfelt(Anlage, Kartei, Wuerfel, jahr);

    private void SpeichereKletterer(JsonObject stand)
    {
        if (Kartei.Anzahl > 0) stand[Kartei.ImStand] = Kartei.Speichern(Eigenschaften);
    }

    private void LadeKletterer(JsonObject stand)
    {
        var gespeichert = stand[Kartei.ImStand] as JsonObject;
        if (gespeichert is null) Kartei.Leeren();
        else Kartei.Laden(gespeichert, Eigenschaften);
    }
}
