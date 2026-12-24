using System.Text.Json.Nodes;

namespace MountainMaster.Kern;

/// <summary>Was der Rechenkern über die Kletterer hält.</summary>
public sealed partial class Spielkern
{
    private Eigenschaften? _eigenschaften;
    private Datenbestand? _eigenschaftenAus;

    /// <summary>Alle Kletterer dieses Spiels.</summary>
    public Kartei Kartei { get; } = new();

    /// <summary>Eigenschaften mit Gegensätzen und Gewichten, einmal aus den geladenen Daten gebaut.</summary>
    public Eigenschaften Eigenschaften
    {
        get
        {
            var daten = Daten ?? throw new InvalidOperationException("Der Kern ist noch nicht gestartet");
            if (_eigenschaften is null || !ReferenceEquals(daten, _eigenschaftenAus))
            {
                _eigenschaften = new Eigenschaften(daten["eigenschaften_verteilung"], daten["kuerzel"]);
                _eigenschaftenAus = daten;
            }
            return _eigenschaften;
        }
    }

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
