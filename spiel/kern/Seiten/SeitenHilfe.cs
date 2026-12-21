using System.Text.Json.Nodes;

namespace MountainMaster.Kern.Seiten;

/// <summary>Was jede Seite gleich macht: ihre Texte schicken und sagen, welche Seite die Oberfläche zeigt.</summary>
internal static class SeitenHilfe
{
    public static NachrichtenArt TexteArt { get; } = new("texte",
        "Alle Texte dieser Seite in der gewählten Sprache. Lücken wie {nr} füllt die Oberfläche aus den Daten der Nachricht, Text steht nie in der Oberfläche",
        new Angabe("sprache", Typ.Text, "Kürzel der Sprache, en oder de"),
        new Angabe("texte", Typ.Objekt, "Schlüssel und Text, die der Seite und die allgemeinen"));

    public static NachrichtenArt ZeigeArt { get; } = new("zeige",
        "Die Oberfläche soll diese Seite zeigen (der Kern entscheidet, die Oberfläche folgt)",
        new Angabe("seite", Typ.Text, "Name der Seite"));

    public static void SendeTexte(Spielkern kern, Bruecke bruecke, string seite) =>
        bruecke.Senden(seite, "texte", new JsonObject
        {
            ["sprache"] = kern.Texte.Sprache,
            ["texte"] = kern.Texte.FuerSeite(seite),
        });

    public static void Zeige(Bruecke bruecke, string vonSeite, string seite) =>
        bruecke.Senden(vonSeite, "zeige", new JsonObject { ["seite"] = seite });
}
