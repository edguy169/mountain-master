using System.Text.Json;

namespace MountainMaster.Kern.Seiten;

/// <summary>Die gemerkten Köpfe im Speicher und ihre Datei. Höchstens <see cref="Hoechstens"/>, die ältesten fallen weg.</summary>
public sealed class Kopfspeicher
{
    public const string Dateiname = "koepfe.json";
    public const int Hoechstens = 200;
    private const string Anfang = "data:image/jpeg;base64,";

    private readonly string? _pfad;
    private readonly Dictionary<string, string> _bilder = new(StringComparer.Ordinal);
    private readonly LinkedList<string> _reihe = new();
    private bool _neu;

    public int Anzahl => _bilder.Count;

    private Kopfspeicher(string? pfad) => _pfad = pfad;

    /// <summary>Liest die Datei. Fehlt sie oder ist sie kaputt, fängt der Speicher leer an, die Köpfe werden dann neu gezeichnet.</summary>
    public static Kopfspeicher Lade(string? ordner)
    {
        var k = new Kopfspeicher(ordner is null ? null : Path.Combine(ordner, Dateiname));
        if (k._pfad is null || !File.Exists(k._pfad)) return k;
        try
        {
            foreach (var (s, b) in JsonSerializer.Deserialize<Dictionary<string, string>>(Dateizugriff.LiesAlles(k._pfad)) ?? new()) k.Merke(s, b);
        }
        catch (Exception e) when (e is JsonException or IOException or UnauthorizedAccessException) { }
        k._neu = false;
        return k;
    }

    public string? Hole(string schluessel) => _bilder.GetValueOrDefault(schluessel);

    public void Merke(string schluessel, string bild)
    {
        if (schluessel.Length is 0 or > 64 || !bild.StartsWith(Anfang, StringComparison.Ordinal) || !_bilder.TryAdd(schluessel, bild)) return;
        _reihe.AddLast(schluessel);
        _neu = true;
        if (_reihe.Count <= Hoechstens) return;
        _bilder.Remove(_reihe.First!.Value);
        _reihe.RemoveFirst();
    }

    /// <summary>Schreibt die Datei, aber nur wenn ein Kopf dazugekommen ist. Geht es nicht, werden die Köpfe beim nächsten Mal eben neu gezeichnet.</summary>
    public void Speichere()
    {
        if (_pfad is null || !_neu) return;
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(_pfad)!);
            string tmp = _pfad + ".neu";
            Dateizugriff.ZaehleSchreiben();
            File.WriteAllBytes(tmp, JsonSerializer.SerializeToUtf8Bytes(_reihe.ToDictionary(s => s, s => _bilder[s])));
            File.Move(tmp, _pfad, overwrite: true);
            _neu = false;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { }
    }
}
