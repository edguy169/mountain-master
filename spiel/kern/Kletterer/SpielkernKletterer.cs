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

    /// <summary>Ein Kletterer aus einer Vorlage, als Entwurf zum Ändern (P323).</summary>
    public NeuerKletterer NeuerKletterer(Vorlage vorlage, int jahr = Startregeln.ErstesJahr) =>
        MountainMaster.Kern.NeuerKletterer.AusVorlage(Anlage, Kartei, Wuerfel, vorlage, jahr);

    /// <summary>Alle Angaben für den Zeichner. <paramref name="heute"/> ist bei Toten der Todestag.</summary>
    public System.Text.Json.Nodes.JsonObject Bild(Kletterer k, DateOnly heute, Befinden? befinden = null) =>
        Anlage.Gesichter.Bild(k, heute.Year, k.Eigenschaften.Select(nr => Eigenschaften[nr].Code).ToList(), befinden,
            k.Wahl is { } w ? Anlage.Gesicht(w.Typ, k.Frau, w.Gesicht).Mager : null);

    /// <summary>
    /// Ein Klick gibt ein Team, das zur gewählten Route passt (P334). <paramref name="stufe"/> nur, wenn der Spieler sie
    /// selbst umgestellt hat. Die Gegend der Route muss betreten sein.
    /// </summary>
    public List<Kletterer> Zufallsteam(string route, int anzahl, int jahr = Startregeln.ErstesJahr, Vorlagenstufe? stufe = null, bool frei = false) =>
        Teams.Gewuerfelt(Anlage, Kartei, Wuerfel, Anspruch(route, frei), anzahl, jahr, stufe, Gelaende!.Route(route) is { Felder.Length: > 1 } ? v => Passt(route, v, jahr, frei) : null);

    /// <summary>Was die Route von einem Team verlangt.</summary>
    public Anspruch Anspruch(string route, bool frei = false)
    {
        var g = Gelaende ?? throw new InvalidOperationException("Keine Gegend betreten");
        var r = g.Route(route) ?? throw new ArgumentException("Diese Route gibt es hier nicht: " + route);
        // Manche Routen haben keine Linie, deshalb zählt der höchste Punkt aller Routen an diesem Berg.
        double gipfel = g.RoutenAmZiel(r.Ziel).SelectMany(nr => g.Routen[nr].Linie).Select(p => p.Z).DefaultIfEmpty(0).Max();
        return MountainMaster.Kern.Anspruch.Aus(r, gipfel, frei);
    }

    private void SpeichereKletterer(JsonObject stand)
    {
        if (Kartei.GabEsWelche) stand[Kartei.ImStand] = Kartei.Speichern(Eigenschaften);
    }

    private void LadeKletterer(JsonObject stand)
    {
        var gespeichert = stand[Kartei.ImStand] as JsonObject;
        if (gespeichert is null) Kartei.LeereGanz();
        else Kartei.Laden(gespeichert, Eigenschaften);
    }
}
