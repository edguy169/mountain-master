using System.Runtime.InteropServices;
using System.Text.Json;

namespace MountainMaster.Kern;

/// <summary>Ein Paar benachbarter Felder in nachbarn.bin (12 Byte): Feld a, Feld b, Länge des Wegs in m, Höhenunterschied in m.</summary>
[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct NachbarPaar
{
    public uint A;
    public uint B;
    public ushort L;
    public short Dz;
}

/// <summary>Beschreibung einer Spalte in felder.bin.</summary>
public sealed record SpaltenInfo(string Name, string Typ, int Von);

/// <summary>
/// Ein Massiv (FORMAT.md): Kopf, Felder (spaltenweise), Nachbarn, Routen und Orte, so wie sie auf der Platte liegen und geprüft.
/// Gelände und Bild für die 3D-Ansicht liest die Oberfläche aus den Dateien des Massivs (P325), nicht der Kern.
/// Was die Felder bedeuten, rechnet S1.1.
/// </summary>
public sealed class Massiv : IDisposable
{
    private readonly Dictionary<string, Array> _spalten = new();
    private byte[] _felderRoh = Array.Empty<byte>();

    public string Ordner { get; private set; } = "";
    public string Name { get; private set; } = "";
    public int Nr { get; private set; }
    public int N { get; private set; }
    public int Version { get; private set; }
    public IReadOnlyDictionary<string, SpaltenInfo> SpaltenInfos { get; private set; } = new Dictionary<string, SpaltenInfo>();
    public NachbarPaar[] Nachbarn { get; private set; } = Array.Empty<NachbarPaar>();
    public JsonDocument? Kopf { get; private set; }
    public JsonDocument? FelderKopf { get; private set; }
    public JsonDocument? Routen { get; private set; }
    public JsonDocument? Orte { get; private set; }
    public int Routenzahl => Routen?.RootElement.GetArrayLength() ?? 0;
    public int Ortezahl => Orte?.RootElement.GetArrayLength() ?? 0;

    public void Dispose()
    {
        Kopf?.Dispose(); FelderKopf?.Dispose(); Routen?.Dispose(); Orte?.Dispose();
    }

    private static int Groesse(string typ) => typ switch { "u1" or "i1" => 1, "u2" or "i2" => 2, "u4" or "i4" or "f4" => 4, "f8" => 8, _ => 0 };

    public float[] F4(string name) => Hole<float>(name, "f4");
    public byte[] U1(string name) => Hole<byte>(name, "u1");
    public ushort[] U2(string name) => Hole<ushort>(name, "u2");
    public short[] I2(string name) => Hole<short>(name, "i2");
    public uint[] U4(string name) => Hole<uint>(name, "u4");

    private T[] Hole<T>(string name, string typ) where T : unmanaged
    {
        if (_spalten.TryGetValue(name, out var schon)) return (T[])schon;
        if (!SpaltenInfos.TryGetValue(name, out var info)) throw new KeyNotFoundException($"Spalte '{name}' gibt es in {Ordner} nicht");
        if (info.Typ != typ) throw new InvalidCastException($"Spalte '{name}' ist {info.Typ}, nicht {typ}");
        var span = new ReadOnlySpan<byte>(_felderRoh, info.Von, N * Groesse(typ));
        var arr = MemoryMarshal.Cast<byte, T>(span).ToArray();
        _spalten[name] = arr;
        return arr;
    }

    /// <summary>Lädt und prüft ein Massiv. Was fehlt oder kaputt ist, kommt mit Dateiname in den Bericht. Bei einem Fehler im Kopf gibt es null.</summary>
    public static Massiv? Lade(string ordner, LadeBericht b)
    {
        string kurz = "massive/" + Path.GetFileName(ordner.TrimEnd('/', '\\'));
        var m = new Massiv { Ordner = ordner };
        if (!Directory.Exists(ordner)) { b.Fehler(kurz, "massiv.ordner_fehlt"); return null; }

        m.Kopf = LeseJson(ordner, kurz, "massiv.json", b);
        m.FelderKopf = LeseJson(ordner, kurz, "felder.json", b);
        var nachbarnKopf = LeseJson(ordner, kurz, "nachbarn.json", b);
        m.Routen = LeseJson(ordner, kurz, "routen.json", b);
        m.Orte = LeseJson(ordner, kurz, "orte.json", b);
        byte[]? felderBin = LeseBytes(ordner, kurz, "felder.bin", b);
        byte[]? nachbarnBin = LeseBytes(ordner, kurz, "nachbarn.bin", b);
        if (m.Kopf is null || m.FelderKopf is null || nachbarnKopf is null || m.Routen is null || m.Orte is null || felderBin is null || nachbarnBin is null)
        {
            nachbarnKopf?.Dispose();
            m.Dispose();
            return null;
        }

        var kopf = m.Kopf.RootElement;
        m.Name = Text(kopf, "name") ?? "";
        m.Nr = Zahl(kopf, "nr") ?? 0;
        m.Version = Zahl(kopf, "version") ?? 0;
        if ((Zahl(kopf, "format") ?? 0) != 1) b.Fehler(kurz + "/massiv.json", "massiv.format");
        if (m.Name.Length == 0) b.Fehler(kurz + "/massiv.json", "massiv.ohne_namen");

        // felder.json und felder.bin
        var fk = m.FelderKopf.RootElement;
        int n = Zahl(fk, "n") ?? -1;
        if (n <= 0) { b.Fehler(kurz + "/felder.json", "massiv.n_fehlt"); nachbarnKopf.Dispose(); m.Dispose(); return null; }
        m.N = n;
        int erwartet = Zahl(kopf, "felder") ?? n;
        if (erwartet != n) b.Fehler(kurz + "/massiv.json", "massiv.felderzahl", ("massiv", erwartet), ("felder", n));
        var infos = new Dictionary<string, SpaltenInfo>();
        if (!fk.TryGetProperty("spalten", out var sp) || sp.ValueKind != JsonValueKind.Array) b.Fehler(kurz + "/felder.json", "massiv.ohne_spalten");
        else
            foreach (var c in sp.EnumerateArray())
            {
                string? name = Text(c, "name"), typ = Text(c, "typ");
                int? von = Zahl(c, "von");
                if (name is null || typ is null || von is null || Groesse(typ) == 0) { b.Fehler(kurz + "/felder.json", "massiv.spalte_unvollstaendig"); continue; }
                long ende = (long)von.Value + (long)n * Groesse(typ);
                if (von < 0 || ende > felderBin.Length) { b.Fehler(kurz + "/felder.bin", "massiv.bin_zu_kurz", ("spalte", name), ("noetig", ende), ("hat", felderBin.Length)); continue; }
                infos[name] = new SpaltenInfo(name, typ, von.Value);
            }
        m.SpaltenInfos = infos;
        m._felderRoh = felderBin;
        b.DateienGelesen += 3;

        // nachbarn
        int satz = Zahl(nachbarnKopf.RootElement, "satz") ?? 0;
        int paare = Zahl(nachbarnKopf.RootElement, "n") ?? -1;
        nachbarnKopf.Dispose();
        if (satz != Marshal.SizeOf<NachbarPaar>()) b.Fehler(kurz + "/nachbarn.json", "massiv.satz", ("satz", satz), ("soll", Marshal.SizeOf<NachbarPaar>()));
        else if ((long)paare * satz != nachbarnBin.Length) b.Fehler(kurz + "/nachbarn.bin", "massiv.nachbarn_laenge", ("hat", nachbarnBin.Length), ("soll", (long)paare * satz));
        else
        {
            var np = MemoryMarshal.Cast<byte, NachbarPaar>(nachbarnBin).ToArray();
            int schlecht = 0;
            foreach (var p in np) if (p.A >= (uint)n || p.B >= (uint)n) schlecht++;
            if (schlecht > 0) b.Fehler(kurz + "/nachbarn.bin", "massiv.nachbarn_ziele", ("anzahl", schlecht));
            m.Nachbarn = np;
        }
        b.DateienGelesen += 2;

        // Routen und Orte
        var routen = m.Routen.RootElement;
        if (routen.ValueKind != JsonValueKind.Array) b.Fehler(kurz + "/routen.json", "massiv.keine_liste");
        else
        {
            int sollRouten = Zahl(kopf, "routen") ?? routen.GetArrayLength();
            if (sollRouten != routen.GetArrayLength()) b.Fehler(kurz + "/routen.json", "massiv.routenzahl", ("hat", routen.GetArrayLength()), ("soll", sollRouten));
            int i = 0;
            foreach (var r in routen.EnumerateArray())
            {
                string id = Text(r, "id") ?? $"Nr. {i}";
                i++;
                if (!r.TryGetProperty("felder", out var ff) || ff.ValueKind != JsonValueKind.Array) { b.Fehler(kurz + "/routen.json", "massiv.route_ohne_felder", ("id", id)); continue; }
                foreach (var f in ff.EnumerateArray())
                    if (f.ValueKind != JsonValueKind.Number || !f.TryGetInt32(out int fn) || fn < 0 || fn >= n) { b.Fehler(kurz + "/routen.json", "massiv.route_ziel", ("id", id)); break; }
            }
        }
        var orte = m.Orte.RootElement;
        if (orte.ValueKind != JsonValueKind.Array) b.Fehler(kurz + "/orte.json", "massiv.keine_liste");
        else
            foreach (var o in orte.EnumerateArray())
                if (o.TryGetProperty("feld", out var f) && f.ValueKind == JsonValueKind.Number && (!f.TryGetInt32(out int fn) || fn < 0 || fn >= n))
                { b.Fehler(kurz + "/orte.json", "massiv.ort_ziel", ("name", Text(o, "name") ?? "")); break; }
        b.DateienGelesen += 2;

        return m;   // auch mit Fehlern bleibt es lesbar, der Bericht sagt, was nicht stimmt
    }

    private static JsonDocument? LeseJson(string ordner, string kurz, string datei, LadeBericht b)
    {
        string pfad = Path.Combine(ordner, datei);
        string anzeige = kurz + "/" + datei;
        if (!File.Exists(pfad)) { b.Fehler(anzeige, "laden.fehlt"); return null; }
        try
        {
            byte[] roh = File.ReadAllBytes(pfad);
            b.BytesGelesen += roh.Length;
            if (roh.Length == 0) { b.Fehler(anzeige, "laden.leer"); return null; }
            return JsonDocument.Parse(roh);
        }
        catch (JsonException e) { DatenLader.Kaputt(b, anzeige, e); return null; }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { b.Fehler(anzeige, "laden.nicht_lesbar", ("grund", e.Message)); return null; }
    }

    private static byte[]? LeseBytes(string ordner, string kurz, string datei, LadeBericht b)
    {
        string pfad = Path.Combine(ordner, datei);
        string anzeige = kurz + "/" + datei;
        if (!File.Exists(pfad)) { b.Fehler(anzeige, "laden.fehlt"); return null; }
        try
        {
            byte[] roh = File.ReadAllBytes(pfad);
            b.BytesGelesen += roh.Length;
            if (roh.Length == 0) { b.Fehler(anzeige, "laden.leer"); return null; }
            return roh;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { b.Fehler(anzeige, "laden.nicht_lesbar", ("grund", e.Message)); return null; }
    }

    private static string? Text(JsonElement e, string name) =>
        e.ValueKind == JsonValueKind.Object && e.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() : null;

    private static int? Zahl(JsonElement e, string name) =>
        e.ValueKind == JsonValueKind.Object && e.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.Number && v.TryGetInt32(out int i) ? i : null;
}
