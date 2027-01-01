using System.Diagnostics;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace MountainMaster.Kern;

/// <summary>Was beim Laden passiert ist.</summary>
public sealed record LadeErgebnis(Spielstand Spielstand, int GeladeneVersion, string? Sicherung, IReadOnlyList<int> Schritte, double Sekunden);

/// <summary>Eine Zeile in der Liste der Spielstände.</summary>
/// <param name="Kennung">Der Name der Datei ohne Endung, damit lädt man ihn.</param>
/// <param name="Angaben">Nichts bei älteren Ständen.</param>
/// <param name="Lesbar">Nein, wenn die Datei kaputt oder von einer neueren Version ist. Sie steht trotzdem da, damit niemand sie für verloren hält.</param>
public sealed record Standkopf(string Kennung, Spielart Art, Standangaben? Angaben, DateTime Gespeichert, bool Lesbar);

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

    /// <summary>So steht er in der Datei. Der Inhalt steht zuletzt und wird nur einmal geschrieben, die Prüfsumme davor gilt für genau diesen Text.</summary>
    public static string AlsText(Spielstand s)
    {
        string inhalt = s.Stand.ToJsonString(Optionen), kopf = JsonSerializer.Serialize(new Spielstand { Version = s.Version, ArtImStand = s.ArtImStand, Angaben = s.Angaben, Wuerfel = s.Wuerfel, Summe = Summe(inhalt) }, Optionen); return kopf[..^LeererInhalt.Length] + inhalt + "}";
    }

    private static void Schreibe(string pfad, Spielstand s)
    {
        string json = AlsText(s);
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

    private const string LeererInhalt = "{}}";
    private static string Summe(string inhalt) => Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(inhalt)))[..16];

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

        bool heil = wurzel["summe"] is not JsonValue sv || !sv.TryGetValue(out string? summe) || wurzel["stand"] is not JsonObject inhalt || Summe(inhalt.ToJsonString(Optionen)) == summe;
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
        s.Version = ziel; s.Heil = heil;
        if (s.Stand is null) throw new SpielstandException("spielstand.leer");
        if (s.Wuerfel is null || s.Wuerfel.Z is null || s.Wuerfel.Z.Length != 624) throw new SpielstandException("spielstand.ohne_wuerfel");
        if (sicherung is not null) Schreibe(pfad, s);   // der alte Stand ist gesichert, jetzt liegt der neue an seiner Stelle
        uhr.Stop();
        return new LadeErgebnis(s, version, sicherung, getan, uhr.Elapsed.TotalSeconds);
    }

    // ---- Mehrere nebeneinander -------------------------------------------------------------------------------------------

    /// <summary>Die Datei des Prototyps, als es nur einen Spielstand gab. Sie bleibt, wo sie ist, und zählt als einer von vielen.</summary>
    public const string Erste = "spielstand";
    private const string Endung = ".json", Unterordner = "spielstaende";

    // Auf der Platte heißt ein Spielstand „Otto Huber, Eiger, 1975-06-12 (1).json“ (SPIELTEST-2, Punkt 37). An der Nummer am Ende erkennt ihn das Spiel, der Rest ist für den Menschen und ändert sich mit.
    // Alte Dateien (spielstand.json) gelten weiter und bekommen beim nächsten Speichern einen lesbaren Namen. Was jemand selbst umbenennt oder kopiert, behält seinen Namen.
    private static readonly System.Text.RegularExpressions.Regex MitNummer = new(@"^(.*) \((\d{1,6})\)$", System.Text.RegularExpressions.RegexOptions.CultureInvariant);
    private const int TitelHoechstens = 90;
    private static string? Nummer(string kennung) => kennung == Erste ? "1" : kennung.Length is > 0 and <= 6 && kennung.All(char.IsAsciiDigit) && kennung != "1" ? kennung : null;
    private static string Wo(string ordner, string kennung) => kennung == Erste ? ordner : Path.Combine(ordner, Unterordner);
    private static string KennungVon(string pfad) => Path.GetFileNameWithoutExtension(pfad) is var n && MitNummer.Match(n) is { Success: true } m ? m.Groups[2].Value == "1" ? Erste : m.Groups[2].Value : n;

    /// <summary>Wo der Spielstand mit dieser Kennung liegt. Gibt es ihn noch nicht, wo er ohne lesbaren Namen läge.</summary>
    public static string Pfad(string ordner, string kennung)
    {
        string wo = Wo(ordner, kennung), alt = Path.Combine(wo, kennung + Endung); if (Nummer(kennung) is not { } nr || !Directory.Exists(wo)) return alt;
        // Brach das Umbenennen einmal ab, liegen zwei da, dann gilt der neuere
        return Directory.GetFiles(wo, $"* ({nr}){Endung}").Where(f => f.EndsWith(Endung, StringComparison.Ordinal)).Append(alt).Where(File.Exists).OrderByDescending(File.GetLastWriteTimeUtc).ThenBy(f => f, StringComparer.Ordinal).FirstOrDefault() ?? alt;
    }

    /// <summary>Speichert unter dieser Kennung mit einem Namen, den man im Ordner lesen kann. Der alte Name verschwindet erst, wenn der neue Stand ganz geschrieben ist.</summary>
    public static void Speichern(string ordner, string kennung, string titel, Spielstand s)
    {
        string alt = Pfad(ordner, kennung), neu = Nummer(kennung) is { } nr && Sauber(titel) is { Length: > 0 } t ? Path.Combine(Wo(ordner, kennung), $"{t} ({nr}){Endung}") : alt; Speichern(neu, s);
        if (neu != alt && File.Exists(alt)) try { File.Delete(alt); } catch (Exception e) when (e is IOException or UnauthorizedAccessException) { }
    }
    /// <summary>Nur Zeichen, die in jedem Dateinamen gehen.</summary>
    private static string Sauber(string titel)
    {
        string t = new string(titel.Where(c => !char.IsControl(c) && !"<>:\"/\\|?*".Contains(c)).ToArray()).Trim(' ', '.', ','); return t.Length > TitelHoechstens ? t[..TitelHoechstens].Trim(' ', '.', ',') : t;
    }
    /// <summary>Die nächste freie Nummer. Die 1 gehört dem Spielstand, den es immer gab.</summary>
    public static string NeueKennung(string? ordner) { var da = ordner is null ? new HashSet<string>() : Liste(ordner).Select(k => k.Kennung).ToHashSet(StringComparer.Ordinal); for (int i = 2; ; i++) if (!da.Contains(i.ToString(System.Globalization.CultureInfo.InvariantCulture))) return i.ToString(System.Globalization.CultureInfo.InvariantCulture); }

    /// <summary>Alle Spielstände in diesem Ordner, der zuletzt gespeicherte zuerst. Gelesen wird je Datei nur der Anfang, Sicherungen stehen nicht dabei.</summary>
    public static IReadOnlyList<Standkopf> Liste(string ordner)
    {
        var alle = new List<Standkopf>(); if (File.Exists(Pfad(ordner, Erste))) alle.Add(Kopf(Pfad(ordner, Erste))); string neben = Path.Combine(ordner, Unterordner);
        if (Directory.Exists(neben)) alle.AddRange(Directory.GetFiles(neben).Where(f => f.EndsWith(Endung, StringComparison.Ordinal)).Select(Kopf));
        return alle.OrderByDescending(k => k.Gespeichert).ThenBy(k => k.Kennung, StringComparer.Ordinal).DistinctBy(k => k.Kennung).ToArray();
    }

    private static Standkopf Kopf(string pfad)
    {
        string kennung = KennungVon(pfad); var wann = File.GetLastWriteTime(pfad);
        try
        {
            var anfang = new byte[4096]; int n; using (var f = new FileStream(pfad, FileMode.Open, FileAccess.Read, FileShare.ReadWrite)) n = f.ReadAtLeast(anfang, anfang.Length, throwOnEndOfStream: false);
            var r = new Utf8JsonReader(anfang.AsSpan(0, n), isFinalBlock: false, default); int version = -1; string? art = null; Standangaben? angaben = null; bool ganz = false;
            // Version, Art und Angaben stehen vor allem anderen, danach kommt der Würfel
            if (r.Read() && r.TokenType == JsonTokenType.StartObject)
                while (r.Read() && r.TokenType == JsonTokenType.PropertyName)
                {
                    string was = r.GetString()!; if (was is not ("version" or "art" or "angaben")) { ganz = true; break; } if (!r.Read()) break;
                    if (was == "version") version = r.GetInt32(); else if (was == "art") art = r.GetString(); else angaben = JsonSerializer.Deserialize<Standangaben>(ref r, Optionen);
                }
            return new(kennung, Spielstand.ArtAus(art), angaben, wann, ganz && version is >= 0 and <= Spielstand.AktuelleVersion);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or JsonException or InvalidOperationException or FormatException or SpielstandException) { return new(kennung, Spielart.Tour, null, wann, false); }
    }

    /// <summary>Eine Kopie unter einer anderen Kennung. Eine vorhandene wird nie überschrieben.</summary>
    public static void Kopiere(string ordner, string von, string nach) { string ziel = Pfad(ordner, nach); Directory.CreateDirectory(Path.GetDirectoryName(ziel)!); File.Copy(Pfad(ordner, von), ziel, overwrite: false); }

    private static string SicherungAnlegen(string pfad, int version)
    {
        string basis = $"{pfad}.sicherung-v{version}-{DateTime.Now:yyyyMMdd-HHmmss}";
        string ziel = basis;
        for (int i = 2; File.Exists(ziel); i++) ziel = $"{basis}-{i}";
        File.Copy(pfad, ziel);
        return ziel;
    }
}
