using System.Reflection;
using System.Text.Json;

namespace MountainMaster.Kern;

/// <summary>Alle JSON-Dateien aus daten/, vom Kern beim Start gelesen. Die Oberfläche bekommt nur, was der Kern ihr gibt.</summary>
public sealed class Datenbestand : IDisposable
{
    private readonly Dictionary<string, JsonDocument> _dateien = new(StringComparer.Ordinal);

    /// <summary>Namen ohne Endung, zum Beispiel "wetter".</summary>
    public IReadOnlyCollection<string> Namen => _dateien.Keys;
    public int Anzahl => _dateien.Count;
    public bool Hat(string name) => _dateien.ContainsKey(name);

    public JsonElement this[string name] =>
        _dateien.TryGetValue(name, out var d) ? d.RootElement : throw new KeyNotFoundException($"daten/{name}.json ist nicht geladen");

    private readonly System.Collections.Concurrent.ConcurrentDictionary<Type, object> _einmal = new();
    /// <summary>Regeln, die nur aus diesen Dateien gebaut werden und sich danach nie ändern, gibt es je Datenbestand einmal. Jeder kleine Rechenkern für eine ferne Tour benutzt dieselben (FIX-9).</summary>
    internal T Einmal<T>(Func<T> baue) where T : class => (T)_einmal.GetOrAdd(typeof(T), _ => baue());

    internal void Fuege(string name, JsonDocument d) => _dateien[name] = d;

    public void Dispose()
    {
        foreach (var d in _dateien.Values) d.Dispose();
        _dateien.Clear(); _einmal.Clear();
    }

    /// <summary>Die Liste der Pflichtdateien (eingebaut, Daten/daten_pflicht.json).</summary>
    public static IReadOnlyList<(string Name, bool IstListe)> Pflicht()
    {
        var asm = typeof(Datenbestand).Assembly;
        string res = asm.GetManifestResourceNames().Single(n => n.EndsWith("daten_pflicht.json", StringComparison.Ordinal));
        using var s = asm.GetManifestResourceStream(res)!;
        using var doc = JsonDocument.Parse(s);
        return doc.RootElement.GetProperty("dateien").EnumerateArray()
            .Select(e => (Path.GetFileNameWithoutExtension(e.GetProperty("datei").GetString()!), e.GetProperty("art").GetString() == "liste"))
            .ToList();
    }
}
