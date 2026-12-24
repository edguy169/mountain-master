using System.Diagnostics;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace MountainMaster.Kern;

/// <summary>Was beim Laden passiert ist.</summary>
public sealed record LadeErgebnis(Spielstand Spielstand, int GeladeneVersion, string? Sicherung, IReadOnlyList<int> Schritte, double Sekunden);

/// <summary>Der Spielstand ist nicht zu lesen. Der Text für den Spieler kommt aus den Sprachdateien (Schlüssel spielstand.*), die Datei bleibt unangetastet.</summary>
public sealed class SpielstandException : Exception
{
    public TextRef Text { get; }
    public string Schluessel => Text.Schluessel;

    public SpielstandException(string schluessel, params (string Name, object Wert)[] werte) : this(null, schluessel, werte) { }

    public SpielstandException(Exception? ursache, string schluessel, params (string Name, object Wert)[] werte)
        : base(TextRef.Von(schluessel, werte).ToString(), ursache) => Text = TextRef.Von(schluessel, werte);
}

/// <summary>Speichern und Laden. Vor dem Laden eines älteren Stands kommt eine Sicherung, dann geht es Schritt für Schritt auf die neue Version (P313).</summary>
public static class SpielstandDatei
{
    /// <summary>
    /// Schritte von Version v auf v+1, jeder bekommt den ganzen Spielstand als JSON und gibt ihn in der neuen Form zurück.
    /// Für Version 1 gibt es nichts zu tun. Kommt Version 2, kommt hier der Schritt 1 nach 2 dazu.
    /// </summary>
    public static readonly Dictionary<int, Func<JsonObject, JsonObject>> Schritte = new();

    private static readonly JsonSerializerOptions Optionen = new() { WriteIndented = false };

    public static void Speichern(string pfad, Spielstand s)
    {
        s.Version = Spielstand.AktuelleVersion;
        Schreibe(pfad, s);
    }

    private static void Schreibe(string pfad, Spielstand s)
    {
        string json = JsonSerializer.Serialize(s, Optionen);
        string? ordner = Path.GetDirectoryName(Path.GetFullPath(pfad));
        if (!string.IsNullOrEmpty(ordner)) Directory.CreateDirectory(ordner);
        string tmp = pfad + ".neu";
        Dateizugriff.ZaehleSchreiben();
        using (var f = new FileStream(tmp, FileMode.Create, FileAccess.Write, FileShare.None))
        {
            f.Write(System.Text.Encoding.UTF8.GetBytes(json));
            f.Flush(true);
        }
        File.Move(tmp, pfad, overwrite: true);   // erst wenn alles geschrieben ist, ersetzt es den alten Stand
    }

    public static LadeErgebnis Laden(string pfad, IReadOnlyDictionary<int, Func<JsonObject, JsonObject>>? schritte = null, int? aktuelleVersion = null, bool nurLesen = false)
    {
        var uhr = Stopwatch.StartNew();
        schritte ??= Schritte;
        int ziel = aktuelleVersion ?? Spielstand.AktuelleVersion;
        if (!File.Exists(pfad)) throw new SpielstandException("spielstand.fehlt", ("datei", Path.GetFileName(pfad)));
        byte[] roh;
        try { roh = Dateizugriff.LiesAlles(pfad); }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { throw new SpielstandException(e, "spielstand.nicht_lesbar", ("grund", e.Message)); }

        JsonObject wurzel;
        try
        {
            wurzel = JsonNode.Parse(roh) as JsonObject ?? throw new SpielstandException("spielstand.kaputt_form");
            _ = wurzel.Count;       // erst hier merkt .NET, dass ein Eintrag doppelt dasteht
        }
        catch (ArgumentException e) { throw new SpielstandException(e, "spielstand.kaputt", ("grund", e.Message)); }
        catch (JsonException e) { var (k, w) = Texte.KaputtArt("spielstand.kaputt", "spielstand.kaputt_stelle", e); throw new SpielstandException(e, k, w); }

        int version = wurzel["version"] is JsonValue v && v.TryGetValue<int>(out int vi) ? vi : -1;
        if (version < 0) throw new SpielstandException("spielstand.ohne_version");
        if (version > ziel) throw new SpielstandException("spielstand.zu_neu", ("version", version), ("ziel", ziel));

        string? sicherung = null;
        var getan = new List<int>();
        if (version < ziel)
        {
            if (nurLesen) throw new SpielstandException("spielstand.zu_neu", ("version", version), ("ziel", ziel));   // zum bloßen Nachsehen wird nichts umgebaut
            sicherung = SicherungAnlegen(pfad, version);
            for (int ab = version; ab < ziel; ab++)
            {
                if (!schritte.TryGetValue(ab, out var schritt))
                    throw new SpielstandException("spielstand.schritt_fehlt", ("version", version), ("ziel", ziel), ("ab", ab), ("bis", ab + 1), ("sicherung", Path.GetFileName(sicherung)));
                try { wurzel = schritt(wurzel); }
                catch (Exception e) when (e is not OutOfMemoryException) { throw new SpielstandException(e, "spielstand.schritt_fehlgeschlagen", ("ab", ab), ("bis", ab + 1), ("grund", e.Message), ("sicherung", Path.GetFileName(sicherung))); }
                wurzel["version"] = ab + 1;
                getan.Add(ab + 1);
            }
        }

        Spielstand s;
        try { s = wurzel.Deserialize<Spielstand>(Optionen) ?? throw new SpielstandException("spielstand.leer"); }
        catch (Exception e) when (e is JsonException or ArgumentException or InvalidOperationException or NotSupportedException) { throw new SpielstandException(e, "spielstand.format", ("grund", e.Message)); }
        s.Version = ziel;
        if (s.Stand is null) throw new SpielstandException("spielstand.leer");
        if (s.Wuerfel is null || s.Wuerfel.Z is null || s.Wuerfel.Z.Length != 624) throw new SpielstandException("spielstand.ohne_wuerfel");
        if (sicherung is not null) Schreibe(pfad, s);   // der alte Stand ist gesichert, jetzt liegt der neue an seiner Stelle
        uhr.Stop();
        return new LadeErgebnis(s, version, sicherung, getan, uhr.Elapsed.TotalSeconds);
    }

    private static string SicherungAnlegen(string pfad, int version)
    {
        string basis = $"{pfad}.sicherung-v{version}-{DateTime.Now:yyyyMMdd-HHmmss}";
        string ziel = basis;
        for (int i = 2; File.Exists(ziel); i++) ziel = $"{basis}-{i}";
        File.Copy(pfad, ziel);
        return ziel;
    }
}
