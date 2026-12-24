using System.Text.Json.Nodes;

namespace MountainMaster.Kern.Seiten;

/// <summary>
/// Gezeichnete Köpfe (P325). Der Zeichner in der Oberfläche fragt erst hier nach. Kennt der Kern den Kopf schon, wird er nicht noch einmal gezeichnet.
/// Die Köpfe liegen in einer Datei neben dem Spielstand, die man löschen darf. Gelesen wird sie beim Start, geschrieben nur beim Speichern.
/// </summary>
public sealed class GesichtSeite : Seite
{
    private readonly Spielkern _kern;
    public GesichtSeite(Spielkern kern) => _kern = kern;

    public override string Name => Seitennamen.Gesicht;

    public override IReadOnlyList<NachrichtenArt> Liefert { get; } = new[]
    {
        new NachrichtenArt("bild", "Antwort auf holen",
            new Angabe("schluessel", Typ.Text, "Kennung des Kopfs"),
            new Angabe("bild", Typ.Text, "das fertige Bild (data:image/jpeg), leer wenn es noch nicht gezeichnet ist")),
    };

    public override IReadOnlyList<NachrichtenArt> Auswahlen { get; } = new[]
    {
        new NachrichtenArt("holen", "Gibt es diesen Kopf schon? (Antwort bild)", new Angabe("schluessel", Typ.Text, "Kennung des Kopfs")),
        new NachrichtenArt("gezeichnet", "Der Zeichner hat einen Kopf fertig, der Kern merkt ihn sich (keine Antwort)",
            new Angabe("schluessel", Typ.Text, "Kennung des Kopfs"), new Angabe("bild", Typ.Text, "das fertige Bild (data:image/jpeg)"),
            new Angabe("ms", Typ.Zahl, "wie lange das Zeichnen gedauert hat, fürs Protokoll")),
    };

    public override void BeiAuswahl(string art, JsonObject daten, Bruecke bruecke)
    {
        string s = daten["schluessel"]!.GetValue<string>();
        if (art == "holen") bruecke.Senden(Name, "bild", new JsonObject { ["schluessel"] = s, ["bild"] = _kern.Koepfe.Hole(s) ?? "" });
        else _kern.Koepfe.Merke(s, daten["bild"]!.GetValue<string>());
    }
}
