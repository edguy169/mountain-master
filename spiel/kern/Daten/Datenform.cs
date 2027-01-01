using System.Text.Json;

namespace MountainMaster.Kern;

/// <summary>
/// Fehlt in einer Datei aus daten/ ein Eintrag, soll das beim Start dastehen, mit Datei und Eintrag, und nicht erst mitten im Spiel als Fehler ohne Namen (FIX-13, Fund 131).
/// Verglichen wird mit den Dateien, mit denen das Spiel gebaut wurde. Ist nichts verändert, sind die Bytes gleich, dann kostet es nichts.
/// </summary>
internal static class Datenform
{
    private const int Hoechstens = 4;          // so viele Einträge nennt eine Datei, sonst stünde die Startseite voll

    public static void Pruefe(string name, byte[] roh, JsonElement da, LadeBericht b)
    {
        using var s = typeof(Datenform).Assembly.GetManifestResourceStream("form/" + name); if (s is null) return; var soll = new byte[s.Length]; s.ReadExactly(soll); if (roh.AsSpan().SequenceEqual(soll)) return;
        using var doc = JsonDocument.Parse(soll); var fehlt = new List<string>(); Vergleiche(doc.RootElement, da, "", fehlt); foreach (string f in fehlt.Take(Hoechstens)) b.Fehler($"daten/{name}.json", "laden.eintrag_fehlt", ("eintrag", f)); if (fehlt.Count > Hoechstens) b.Fehler($"daten/{name}.json", "laden.eintraege_fehlen", ("zahl", fehlt.Count - Hoechstens));
    }

    private static void Vergleiche(JsonElement soll, JsonElement ist, string pfad, List<string> fehlt)
    {
        string Weiter(string n) => pfad.Length == 0 ? n : pfad + "." + n;
        if (soll.ValueKind == JsonValueKind.Object)
        {
            if (ist.ValueKind != JsonValueKind.Object) { if (pfad.Length > 0) fehlt.Add(pfad); return; }
            foreach (var p in soll.EnumerateObject()) if (!ist.TryGetProperty(p.Name, out var w)) fehlt.Add(Weiter(p.Name)); else if (p.Value.ValueKind != JsonValueKind.Null && w.ValueKind == JsonValueKind.Null) fehlt.Add(Weiter(p.Name)); else Vergleiche(p.Value, w, Weiter(p.Name), fehlt);
        }
        else if (soll.ValueKind == JsonValueKind.Array)
        {
            if (ist.ValueKind != JsonValueKind.Array) { fehlt.Add(pfad); return; }
            // Sind es gleich viele, passt jeder zu seinem. Sonst ist die Liste verändert worden, und jeder Eintrag darin muss für sich stimmen, das merkt sein Leser
            if (soll.GetArrayLength() == ist.GetArrayLength()) { int i = 0; using var da = ist.EnumerateArray(); foreach (var x in soll.EnumerateArray()) { da.MoveNext(); Vergleiche(x, da.Current, $"{pfad}[{++i}]", fehlt); } } else if (ist.GetArrayLength() == 0) fehlt.Add(pfad);
        }
    }
}
