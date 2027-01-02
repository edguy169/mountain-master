using System.Text.Json;
using System.Text.Json.Nodes;

namespace MountainMaster.Kern;

/// <summary>
/// Die Einstellungen des Spielers (P330), getrennt vom Spielstand, denn sie gelten für das Spiel und nicht für eine Tour.
/// Drei gibt es: Sprache, Einheiten und Anzeige.
/// </summary>
public sealed class Einstellungen
{
    public const string Dateiname = "einstellungen.json";

    public const string EinheitenMeter = "meter", EinheitenFuss = "fuss", AnzeigeVollbild = "vollbild", AnzeigeFenster = "fenster";
    public static readonly IReadOnlyList<string> AlleEinheiten = new[] { EinheitenMeter, EinheitenFuss };
    public static readonly IReadOnlyList<string> AlleAnzeigen = new[] { AnzeigeVollbild, AnzeigeFenster };

    private readonly string? _pfad;

    /// <summary>
    /// Deutsch steht erst in der Sprachwahl, wenn die Texte fertig sind (Auftraggeber, FIX-14). Bis dahin gibt es dort nur Englisch. Der Schalter dafür ist MM_DEUTSCH=1 in der Umgebung, gelöscht ist nichts.
    /// Ist Deutsch fertig, steht hier nur noch true.
    /// </summary>
    public static bool DeutschWaehlbar => Environment.GetEnvironmentVariable("MM_DEUTSCH") == "1";
    /// <summary>Was man in den Einstellungen wählen kann.</summary>
    public static IReadOnlyList<string> Waehlbar => DeutschWaehlbar ? Texte.Sprachen : new[] { Texte.Grundsprache };
    public string Sprache { get; set; } = Texte.Grundsprache;
    /// <summary>Meter und Celsius sind voreingestellt (P324).</summary>
    public string Einheiten { get; set; } = EinheitenMeter;
    public string Anzeige { get; set; } = AnzeigeVollbild;

    /// <summary>Echte Routennamen statt der Namen aus dem Spiel (P211). Menschen heißen immer wie im Spiel.</summary>
    public bool EchteRoutennamen { get; set; }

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
            if (o is null) { bericht.Warnung("einstellungen.json", "einstellungen.kaputt"); return e; }
            string Wert(string name, IReadOnlyList<string> erlaubt, string sonst) => o[name] is JsonValue v && v.TryGetValue<string>(out var s) && erlaubt.Contains(s) ? s : sonst;
            e.Sprache = Wert("sprache", Waehlbar, e.Sprache);
            e.Einheiten = Wert("einheiten", AlleEinheiten, e.Einheiten);
            e.Anzeige = Wert("anzeige", AlleAnzeigen, e.Anzeige);
            e.EchteRoutennamen = Wert("routennamen", new[] { "spiel", "echt" }, "spiel") == "echt";
        }
        catch (JsonException j)
        {
            bericht.Warnung("einstellungen.json", "einstellungen.kaputt", ("grund", j.Message));
        }
        catch (Exception x) when (x is IOException or UnauthorizedAccessException)
        {
            bericht.Warnung("einstellungen.json", "einstellungen.kaputt", ("grund", x.Message));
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
            File.WriteAllText(tmp, new JsonObject { ["version"] = 1, ["sprache"] = Sprache, ["einheiten"] = Einheiten, ["anzeige"] = Anzeige, ["routennamen"] = EchteRoutennamen ? "echt" : "spiel" }.ToJsonString());
            File.Move(tmp, _pfad, overwrite: true);
            return true;
        }
        catch (Exception x) when (x is IOException or UnauthorizedAccessException) { return false; }
    }
}
