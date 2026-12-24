using System.Security.Cryptography;
using MountainMaster.Kern.Seiten;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern;

/// <summary>
/// Der Rechenkern (P313): hält den Würfel, die geladenen Daten und die Brücke zur Oberfläche. Alle Regeln kommen später hierher, die Oberfläche rechnet nichts.
/// </summary>
public sealed partial class Spielkern : IDisposable
{
    /// <summary>Name und Stand, den der Kern der Oberfläche meldet.</summary>
    public const string Name = "MountainMaster.Kern.S0";

    public string Wurzel { get; }
    public Bruecke Bruecke { get; } = new();
    public Zufall Wuerfel { get; private set; }
    public Datenbestand? Daten { get; private set; }
    public Massiv? Massiv { get; private set; }
    /// <summary>Die Gegenden, die man auswählen kann (massive/index.json).</summary>
    public IReadOnlyList<Gegend> Gegenden { get; private set; } = Array.Empty<Gegend>();
    /// <summary>Das Gelände der betretenen Gegend, null solange keine ausgewählt ist (S1.1).</summary>
    public Gelaende? Gelaende { get; private set; }
    public LadeBericht Bericht { get; private set; } = new();
    public LeereSeite Leer { get; }
    public EinstellungenSeite EinstellungenSeite { get; }
    public Texte Texte { get; private set; } = new();
    public Einstellungen Einstellungen { get; private set; } = Einstellungen.Lade(null, new LadeBericht());

    /// <param name="wurzel">Ordner mit daten/ und massive/ (das Repo, später der Ordner des Spiels).</param>
    /// <param name="texteOrdner">Ordner mit en.json und de.json, ohne Angabe spiel/texte unter der Wurzel.</param>
    /// <param name="einstellungenOrdner">Ordner, in dem die Einstellungen des Spielers liegen, ohne Angabe werden sie nicht gespeichert.</param>
    /// <param name="startzahl">Startzahl des Würfels. Ohne Angabe wird sie ausgewürfelt (neues Spiel).</param>
    public Spielkern(string wurzel, long? startzahl = null, string? texteOrdner = null, string? einstellungenOrdner = null)
    {
        Wurzel = wurzel;
        _texteOrdner = texteOrdner ?? Path.Combine(wurzel, "spiel", "texte");
        _einstellungenOrdner = einstellungenOrdner;
        Wuerfel = new Zufall(startzahl ?? NeueStartzahl());
        Leer = new LeereSeite(this);
        Bruecke.Registriere(Leer);
        EinstellungenSeite = new EinstellungenSeite(this);
        Bruecke.Registriere(EinstellungenSeite);
    }

    private readonly string _texteOrdner;
    private readonly string? _einstellungenOrdner;

    private static long NeueStartzahl() => RandomNumberGenerator.GetInt32(int.MaxValue) * 2147483648L + RandomNumberGenerator.GetInt32(int.MaxValue);

    /// <summary>
    /// Liest daten/ und die Liste der Gegenden, dazu die Gegend, wenn eine ausgewählt ist (Ordner aus <see cref="Gegenden"/>).
    /// Fehler stehen im <see cref="Bericht"/>, der Kern läuft trotzdem und meldet sie der Oberfläche.
    /// </summary>
    public LadeBericht Starte(string? gegend = null)
    {
        Daten?.Dispose();
        Verlasse();
        (Daten, _, Bericht) = DatenLader.LadeGegend(Wurzel);
        Gegenden = DatenLader.LadeGegenden(Wurzel, Bericht);
        if (gegend is not null) Bericht.Sekunden += Betrete(gegend, Bericht);
        Texte = Texte.Lade(_texteOrdner, Bericht);
        Einstellungen = Einstellungen.Lade(_einstellungenOrdner, Bericht);
        Texte.WaehleSprache(Einstellungen.Sprache);
        return Bericht;
    }

    /// <summary>Betritt die ausgewählte Gegend: Hier, und nur hier, werden ihre Dateien gelesen. Gibt den Bericht über das Laden.</summary>
    public LadeBericht Betrete(string gegend)
    {
        var b = new LadeBericht();
        b.Sekunden = Betrete(gegend, b);
        return b;
    }

    private double Betrete(string gegend, LadeBericht bericht)
    {
        var uhr = System.Diagnostics.Stopwatch.StartNew();
        Verlasse();
        Massiv = DatenLader.LadeMassiv(Wurzel, gegend, bericht);
        if (Massiv is not null && bericht.Ok) Gelaende = new Gelaende(Massiv);
        return uhr.Elapsed.TotalSeconds;
    }

    private void Verlasse()
    {
        Massiv?.Dispose();
        Massiv = null;
        Gelaende = null;
        Welt = null;
    }

    /// <summary>Spielstand aus dem Kern: Würfel und, was die späteren Pakete dazulegen.</summary>
    public Spielstand Speicherstand()
    {
        var stand = new System.Text.Json.Nodes.JsonObject();
        SpeichereKletterer(stand);
        SpeichereWelt(stand);
        return Spielstand.Von(Wuerfel, stand);
    }

    public void Uebernehme(Spielstand s)
    {
        var wuerfel = s.WuerfelWiederherstellen();
        LadeWelt(s.Stand);
        LadeKletterer(s.Stand);
        Wuerfel = wuerfel;
    }

    public void Dispose()
    {
        Daten?.Dispose();
        Massiv?.Dispose();
    }
}
