using System.Text.Json;
using System.Text.Json.Nodes;

namespace MountainMaster.Kern;

/// <summary>
/// Die Einstellungen des Spielers (P330), getrennt vom Spielstand, denn sie gelten für das Spiel und nicht für eine Tour.
/// In S0 gibt es nur die Sprache. Einheiten und Anzeige kommen mit den Seiten, die sie brauchen.
/// </summary>
public sealed class Einstellungen
{
    public const string Dateiname = "einstellungen.json";

    private readonly string? _pfad;

    public string Sprache { get; set; } = Texte.Grundsprache;

    private Einstellungen(string? pfad) => _pfad = pfad;

    /// <summary>Liest die Einstellungen aus dem Ordner. Ohne Ordner (Tests) werden sie nicht gespeichert. Ist die Datei kaputt, gelten die Grundwerte und es kommt ein Hinweis.</summary>
    public static Einstellungen Lade(string? ordner, LadeBericht bericht)
    {
        if (ordner is null) return new Einstellungen(null);
        var e = new Einstellungen(Path.Combine(ordner, Dateiname));
        if (!File.Exists(e._pfad)) return e;
        try
        {
            var o = JsonNode.Parse(File.ReadAllBytes(e._pfad)) as JsonObject;
            if (o is null) { bericht.Hinweis("einstellungen.json", "laden.falsche_form_objekt"); return e; }
            if (o["sprache"] is JsonValue v && v.TryGetValue<string>(out var s) && Texte.Sprachen.Contains(s)) e.Sprache = s;
        }
        catch (JsonException j)
        {
            var (schluessel, werte) = Texte.KaputtArt("laden.kaputt", "laden.kaputt_stelle", j);
            bericht.Hinweis("einstellungen.json", schluessel, werte);
        }
        catch (Exception x) when (x is IOException or UnauthorizedAccessException)
        {
            bericht.Hinweis("einstellungen.json", "laden.nicht_lesbar", ("grund", x.Message));
        }
        return e;
    }

    /// <summary>Schreibt die Einstellungen. Geht das nicht (Ordner gesperrt), gelten sie nur bis zum Ende des Spiels, das Ergebnis sagt es.</summary>
    public bool Speichere()
    {
        if (_pfad is null) return true;
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(_pfad)!);
            string tmp = _pfad + ".neu";
            File.WriteAllText(tmp, new JsonObject { ["version"] = 1, ["sprache"] = Sprache }.ToJsonString());
            File.Move(tmp, _pfad, overwrite: true);
            return true;
        }
        catch (Exception x) when (x is IOException or UnauthorizedAccessException) { return false; }
    }
}
