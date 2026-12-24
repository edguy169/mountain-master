using System.Text.Json.Nodes;
using MountainMaster.Kern;

namespace MountainMaster.Tests;

/// <summary>Eine kleine Seite nur für die Prüfungen der Brücke: ein Knopf, ein Wurf als Antwort. Im Spiel gibt es sie nicht.</summary>
public sealed class WurfSeite : Seite
{
    private readonly Spielkern _kern;
    private int _zaehler;
    public WurfSeite(Spielkern kern) => _kern = kern;

    public override string Name => "leer";
    public override IReadOnlyList<NachrichtenArt> Liefert { get; } = new[]
    {
        new NachrichtenArt("wurf", "Antwort auf wuerfeln", new Angabe("nr", Typ.Zahl, "laufende Nummer"), new Angabe("wert", Typ.Zahl, "Kommazahl von 0 bis unter 1"), new Angabe("augen", Typ.Zahl, "ganze Zahl von 1 bis 6")),
    };
    public override IReadOnlyList<NachrichtenArt> Auswahlen { get; } = new[] { new NachrichtenArt("wuerfeln", "Ein Wurf (Antwort wurf)") };
    public override void BeiAuswahl(string art, JsonObject daten, Bruecke bruecke) =>
        bruecke.Senden(Name, "wurf", new JsonObject { ["nr"] = ++_zaehler, ["wert"] = _kern.Wuerfel.Random(), ["augen"] = (int)_kern.Wuerfel.RandInt(1, 6) });
}
