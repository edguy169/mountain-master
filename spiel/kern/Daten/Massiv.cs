using System.Globalization;
using System.IO.Compression;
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
/// Ein Massiv (FORMAT.md) und die einzige Stelle, an der das Spiel eine Karte einliest. Ändert sich das Format, ändert sich nur diese Datei.
/// Heraus kommt alles fertig und geprüft: Felder (eine Reihe je Angabe), Nachbarpaare, Routen, Orte, Wandnetze und das Höhengitter.
/// Bilder und feines Gelände für die 3D-Ansicht liest die Oberfläche selbst aus den Dateien des Massivs (P325).
/// Nachgeschlagen wird in <see cref="Welt.Gelaende"/>.
/// </summary>
public sealed class Massiv : IDisposable
{
    /// <summary>Stufe der Höhen, mit der gerechnet wird, was man von wo sieht (dieselbe wie in verfahren/spiel/wissen_lernen.py).</summary>
    public const int HoehenStufe = 2;

    private readonly Dictionary<string, Array> _spalten = new(StringComparer.Ordinal);

    public string Ordner { get; private set; } = "";
    public string Name { get; private set; } = "";
    public int Nr { get; private set; }
    /// <summary>Nummer des Stücks in daten/karten.json, zum Beispiel "3.2".</summary>
    public string Stueck { get; private set; } = "";
    public int N { get; private set; }
    public int Version { get; private set; }
    public bool Suedhalbkugel { get; private set; }
    public double HauptwindGrad { get; private set; }
    public double Baumgrenze { get; private set; }
    public double Schneegrenze { get; private set; }
    public double Breite { get; private set; }
    public double Hoehe { get; private set; }
    public IReadOnlyDictionary<string, SpaltenInfo> SpaltenInfos { get; private set; } = new Dictionary<string, SpaltenInfo>();
    /// <summary>Die Abkürzungen aus felder.json, zum Beispiel "baustein" zu ["Weg und Geröll", ...].</summary>
    public IReadOnlyDictionary<string, string[]> Verzeichnis { get; private set; } = new Dictionary<string, string[]>();
    public NachbarPaar[] Nachbarn { get; private set; } = Array.Empty<NachbarPaar>();
    public Route[] Routen { get; private set; } = Array.Empty<Route>();
    public Bergort[] Orte { get; private set; } = Array.Empty<Bergort>();
    public Wandnetz[] Wandnetze { get; private set; } = Array.Empty<Wandnetz>();
    public Hoehengitter? Hoehen { get; private set; }
    public int Routenzahl => Routen.Length;
    public int Ortezahl => Orte.Length;

    public void Dispose() { }

    /// <summary>Gibt die Nachbarpaare frei, sobald sie nachgeschlagen bereitliegen. Der Rest wird weiter gebraucht.</summary>
    internal void PaareFreigeben() => Nachbarn = Array.Empty<NachbarPaar>();

    private static int Groesse(string typ) => typ switch { "u1" or "i1" => 1, "u2" or "i2" => 2, "u4" or "i4" or "f4" => 4, "f8" => 8, _ => 0 };

    public float[] F4(string name) => Hole<float>(name, "f4");
    public byte[] U1(string name) => Hole<byte>(name, "u1");
    public ushort[] U2(string name) => Hole<ushort>(name, "u2");
    public short[] I2(string name) => Hole<short>(name, "i2");
    public uint[] U4(string name) => Hole<uint>(name, "u4");
    public bool HatSpalte(string name) => _spalten.ContainsKey(name);

    private T[] Hole<T>(string name, string typ) where T : unmanaged
    {
        if (!SpaltenInfos.TryGetValue(name, out var info)) throw new KeyNotFoundException($"Spalte '{name}' gibt es in {Ordner} nicht");
        if (info.Typ != typ) throw new InvalidCastException($"Spalte '{name}' ist {info.Typ}, nicht {typ}");
        return (T[])_spalten[name];
    }

    private static Array Reihe(byte[] roh, SpaltenInfo c, int n)
    {
        var s = new ReadOnlySpan<byte>(roh, c.Von, n * Groesse(c.Typ));
        return c.Typ switch
        {
            "u1" => s.ToArray(),
            "i1" => MemoryMarshal.Cast<byte, sbyte>(s).ToArray(),
            "u2" => MemoryMarshal.Cast<byte, ushort>(s).ToArray(),
            "i2" => MemoryMarshal.Cast<byte, short>(s).ToArray(),
            "u4" => MemoryMarshal.Cast<byte, uint>(s).ToArray(),
            "i4" => MemoryMarshal.Cast<byte, int>(s).ToArray(),
            "f4" => MemoryMarshal.Cast<byte, float>(s).ToArray(),
            _ => MemoryMarshal.Cast<byte, double>(s).ToArray(),
        };
    }

    /// <summary>Lädt und prüft ein Massiv. Was fehlt oder kaputt ist, kommt mit Dateiname in den Bericht. Bei einem Fehler im Kopf gibt es null.</summary>
    public static Massiv? Lade(string ordner, LadeBericht b)
    {
        string kurz = "massive/" + Path.GetFileName(ordner.TrimEnd('/', '\\'));
        var m = new Massiv { Ordner = ordner };
        if (!Directory.Exists(ordner)) { b.Fehler(kurz, "massiv.ordner_fehlt"); return null; }

        using var kopfDoc = LeseJson(ordner, kurz, "massiv.json", b);
        if (kopfDoc is null) return null;
        var kopf = kopfDoc.RootElement;
        m.Name = Text(kopf, "name") ?? "";
        m.Nr = Zahl(kopf, "nr") ?? 0;
        m.Version = Zahl(kopf, "version") ?? 0;
        m.Suedhalbkugel = Text(kopf, "halbkugel") == "S";
        m.HauptwindGrad = Komma(kopf, "hauptwind_grad") ?? 0;
        m.Baumgrenze = Komma(kopf, "baumgrenze") ?? 0;
        m.Schneegrenze = Komma(kopf, "schneegrenze") ?? 0;
        if (kopf.TryGetProperty("groesse", out var gr) && gr.ValueKind == JsonValueKind.Array && gr.GetArrayLength() == 2) { m.Breite = gr[0].GetDouble(); m.Hoehe = gr[1].GetDouble(); }
        if (kopf.TryGetProperty("stueck", out var st) && st.ValueKind == JsonValueKind.Object) m.Stueck = Text(st, "nr") ?? "";
        if ((Zahl(kopf, "format") ?? 0) != 1) b.Fehler(kurz + "/massiv.json", "massiv.format");
        if (m.Name.Length == 0) b.Fehler(kurz + "/massiv.json", "massiv.ohne_namen");

        // Vier Teile nebeneinander, jeder mit eigenem Bericht. Danach kommen die Berichte in fester Reihenfolge zusammen.
        var berichte = Enumerable.Range(0, 4).Select(_ => new LadeBericht()).ToArray();
        bool felderDa = false, routenDa = false;
        int gemeldet = Zahl(kopf, "felder") ?? -1;
        Parallel.Invoke(
            () => Sicher(berichte[0], kurz + "/felder.json", () => felderDa = m.LadeFelder(ordner, kurz, gemeldet, berichte[0])),
            () => Sicher(berichte[1], kurz + "/routen.json", () => routenDa = m.LadeRoutenUndOrte(ordner, kurz, kopf, berichte[1])),
            () => Sicher(berichte[2], kurz + "/massiv.json", () => m.LadeWandnetze(ordner, kurz, kopf, berichte[2])),
            () => Sicher(berichte[3], kurz + "/massiv.json", () => m.LadeHoehen(ordner, kurz, kopf, berichte[3])));
        foreach (var x in berichte) b.Uebernimm(x);
        if (!felderDa || !routenDa) return null;
        m.PruefeZiele(kurz, b);
        return m;   // auch mit Fehlern bleibt es lesbar, der Bericht sagt, was nicht stimmt
    }

    // ---- Felder und Nachbarn ----------------------------------------------------------------------------------------------

    private bool LadeFelder(string ordner, string kurz, int gemeldet, LadeBericht b)
    {
        using var fkDoc = LeseJson(ordner, kurz, "felder.json", b);
        using var nachbarnKopf = LeseJson(ordner, kurz, "nachbarn.json", b);
        byte[]? felderBin = LeseBytes(ordner, kurz, "felder.bin", b);
        byte[]? nachbarnBin = LeseBytes(ordner, kurz, "nachbarn.bin", b);
        if (fkDoc is null || nachbarnKopf is null || felderBin is null || nachbarnBin is null) return false;
        var fk = fkDoc.RootElement;
        int n = Zahl(fk, "n") ?? -1;
        if (n <= 0) { b.Fehler(kurz + "/felder.json", "massiv.n_fehlt"); return false; }
        N = n;
        if (gemeldet >= 0 && gemeldet != n) b.Fehler(kurz + "/massiv.json", "massiv.felderzahl", ("massiv", gemeldet), ("felder", n));
        var infos = new Dictionary<string, SpaltenInfo>(StringComparer.Ordinal);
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
                _spalten[name] = Reihe(felderBin, infos[name], n);
            }
        foreach (var (name, typ) in Pflichtspalten)
            if (!infos.TryGetValue(name, out var i) ? !b.Meldungen.Any(x => x.Schluessel is "massiv.bin_zu_kurz" or "massiv.ohne_spalten") : i.Typ != typ)
                b.Fehler(kurz + "/felder.json", "welt.spalte_fehlt", ("spalte", name), ("typ", typ));
        SpaltenInfos = infos;
        if (fk.TryGetProperty("verzeichnis", out var vz) && vz.ValueKind == JsonValueKind.Object)
            Verzeichnis = vz.EnumerateObject().Where(p => p.Value.ValueKind == JsonValueKind.Array)
                .ToDictionary(p => p.Name, p => p.Value.EnumerateArray().Select(e => e.GetString() ?? "").ToArray(), StringComparer.Ordinal);

        int satz = Zahl(nachbarnKopf.RootElement, "satz") ?? 0;
        int paare = Zahl(nachbarnKopf.RootElement, "n") ?? -1;
        if (satz != Marshal.SizeOf<NachbarPaar>()) b.Fehler(kurz + "/nachbarn.json", "massiv.satz", ("satz", satz), ("soll", Marshal.SizeOf<NachbarPaar>()));
        else if ((long)paare * satz != nachbarnBin.Length) b.Fehler(kurz + "/nachbarn.bin", "massiv.nachbarn_laenge", ("hat", nachbarnBin.Length), ("soll", (long)paare * satz));
        else
        {
            var np = MemoryMarshal.Cast<byte, NachbarPaar>(nachbarnBin).ToArray();
            int schlecht = 0;
            foreach (var p in np) if (p.A >= (uint)n || p.B >= (uint)n) schlecht++;
            if (schlecht > 0) b.Fehler(kurz + "/nachbarn.bin", "massiv.nachbarn_ziele", ("anzahl", schlecht));
            else Nachbarn = np;
        }
        return true;
    }

    /// <summary>Angaben je Feld, ohne die das Spiel nicht rechnen kann (FORMAT.md).</summary>
    public static readonly IReadOnlyList<(string Name, string Typ)> Pflichtspalten = new[]
    {
        ("x", "f4"), ("y", "f4"), ("z", "f4"), ("zmin", "f4"), ("zmax", "f4"), ("flaeche", "f4"), ("serac", "f4"), ("stein", "f4"),
        ("law_hang", "u4"), ("law_1", "u2"), ("law_2", "u2"), ("law_3", "u2"), ("law_4", "u2"), ("wand", "u2"),
        ("steil", "u1"), ("steil_leicht", "u1"), ("steil_schwer", "u1"), ("richtung", "u1"), ("art", "u1"), ("baustein", "u1"), ("boden", "u1"),
        ("gletscher", "u1"), ("gestein", "u1"), ("griffe", "u1"), ("haken", "u1"), ("fest", "u1"), ("fels", "u1"), ("eis", "u1"), ("anteil_eis", "u1"),
        ("lager", "u1"), ("law_richtung", "u1"), ("law_wand", "u1"), ("spalten", "u1"), ("spalten_richtung", "u1"), ("randkluft", "u1"),
        ("grat", "u1"), ("wechte", "u1"), ("wechte_richtung", "u1"), ("wechte_mittel", "u1"), ("wechte_gross", "u1"),
        ("gefahr_law", "u1"), ("gefahr_stein", "u1"), ("gefahr_serac", "u1"),
    };

    // ---- Routen und Orte ----------------------------------------------------------------------------------------------------

    private bool LadeRoutenUndOrte(string ordner, string kurz, JsonElement kopf, LadeBericht b)
    {
        using var routen = LeseJson(ordner, kurz, "routen.json", b);
        using var orte = LeseJson(ordner, kurz, "orte.json", b);
        if (routen is null || orte is null) return false;
        var r = routen.RootElement;
        if (r.ValueKind != JsonValueKind.Array) b.Fehler(kurz + "/routen.json", "massiv.keine_liste");
        else
        {
            int soll = Zahl(kopf, "routen") ?? r.GetArrayLength();
            if (soll != r.GetArrayLength()) b.Fehler(kurz + "/routen.json", "massiv.routenzahl", ("hat", r.GetArrayLength()), ("soll", soll));
            var liste = new List<Route>();
            foreach (var e in r.EnumerateArray())
            {
                string id = Text(e, "id") ?? $"Nr. {liste.Count}";
                var felder = Feldkette(e);
                if (felder is null) { b.Fehler(kurz + "/routen.json", "massiv.route_ohne_felder", ("id", id)); felder = Array.Empty<int>(); }
                liste.Add(LiesRoute(e, liste.Count, id, felder));
            }
            Routen = liste.ToArray();
        }
        var o = orte.RootElement;
        if (o.ValueKind != JsonValueKind.Array) b.Fehler(kurz + "/orte.json", "massiv.keine_liste");
        else
            Orte = o.EnumerateArray().Select((e, i) => new Bergort(i, Text(e, "art") ?? "ort", Text(e, "name") ?? "", Komma(e, "x") ?? 0, Komma(e, "y") ?? 0, Komma(e, "z") ?? 0,
                Zahl(e, "feld") ?? -1, Zahl(e, "baujahr"), Zahl(e, "lager"), Text(e, "dienst"), Text(e, "unterkunft"), Text(e, "nebengipfel_von"))).ToArray();
        return true;
    }

    /// <summary>Die Felder einer Route, null wenn es keine Liste gibt. Was keine ganze Zahl ist, wird zu -1 und später gemeldet.</summary>
    private static int[]? Feldkette(JsonElement e) =>
        e.TryGetProperty("felder", out var ff) && ff.ValueKind == JsonValueKind.Array
            ? ff.EnumerateArray().Select(f => f.ValueKind == JsonValueKind.Number && f.TryGetInt32(out int x) ? x : -1).ToArray() : null;

    /// <summary>
    /// Woran man den leichtesten Weg und den üblichen Abstieg erkennt (P335): am Namen, oder, wo er einen eigenen Namen hat ("East Ledges"), an dem Satz,
    /// mit dem die Recherche ihn so nennt. "Leichteste Route der Südwand" ist nicht gemeint.
    /// </summary>
    private static readonly System.Text.RegularExpressions.Regex LeichtImNamen = new(@"Normalweg|[Ll]eichteste[rn]? (Weg|Route)|[Üü]bliche[rn]? Abstieg", System.Text.RegularExpressions.RegexOptions.CultureInvariant);
    private static readonly System.Text.RegularExpressions.Regex LeichtInDerBemerkung = new(@"(^|\. )(Leichteste Route|Leichtester Weg|Üblicher Abstieg)(?! (der|des|in|durch) )", System.Text.RegularExpressions.RegexOptions.CultureInvariant);

    private static Route LiesRoute(JsonElement e, int nr, string id, int[] felder) => new()
    {
        Nr = nr, Id = id, Felder = felder, Ziel = Text(e, "ziel") ?? "", Name = Text(e, "name_spiel") ?? Text(e, "name") ?? "",
        Jahr = Zahl(e, "jahr"), Vor1963 = JaNein(e, "vor_1963"), Erstbegeher = Text(e, "erstbegeher"), Versuch = Text(e, "art") == "ATTEMPT",
        LeichtesterWeg = Text(e, "art") == "ROUTE" && (LeichtImNamen.IsMatch(Text(e, "name") ?? "") || LeichtInDerBemerkung.IsMatch(Text(e, "offen") ?? "")),
        Grad = Text(e, "grad_uiaa"), WertFels = Zahl(e, "wert_fels") ?? 0, WertEis = Zahl(e, "wert_eis") ?? 0, Stufe = Text(e, "stufe") ?? "C", Wand = Text(e, "wand"),
        LaengeM = Komma(e, "laenge_m") ?? 0, Hoehenmeter = Komma(e, "hoehenmeter") ?? 0, OhneLinie = JaNein(e, "ohne_linie") ?? felder.Length == 0, GleichWie = Text(e, "gleich_wie"),
        RangBis1962 = Zahl(e, "rang_bis_1962"), FreiBis1962 = JaNein(e, "frei_bis_1962"),
        Abschnitte = Liste(e, "abschnitte").Select(a => new Abschnitt(Text(a, "name") ?? "", Komma(a, "von") ?? 0, Komma(a, "bis") ?? 0, Text(a, "baustein") ?? "",
            Zahl(a, "fels") ?? 0, Zahl(a, "eis") ?? 0, Zahl(a, "haken") ?? 0, JaNein(a, "markant") ?? false, Zahl(a, "felder_von") ?? 0, Zahl(a, "felder_bis") ?? -1,
            JaNein(a, "abseilen") ?? false, Komma(a, "hoehe_m") ?? 0)).ToArray(),
        Linie = Liste(e, "linie").Where(p => p.ValueKind == JsonValueKind.Array && p.GetArrayLength() >= 3).Select(p => (p[0].GetDouble(), p[1].GetDouble(), p[2].GetDouble())).ToArray(),
    };

    private void PruefeZiele(string kurz, LadeBericht b)
    {
        foreach (var r in Routen)
            if (r.Felder.Any(f => f < 0 || f >= N)) b.Fehler(kurz + "/routen.json", "massiv.route_ziel", ("id", r.Id));
        foreach (var o in Orte)
            if (o.Feld < -1 || o.Feld >= N) { b.Fehler(kurz + "/orte.json", "massiv.ort_ziel", ("name", o.Name)); break; }
    }

    // ---- Wandnetze ------------------------------------------------------------------------------------------------------------

    private void LadeWandnetze(string ordner, string kurz, JsonElement kopf, LadeBericht b)
    {
        var dateien = new List<string>();
        if (Text(kopf, "wandnetze_datei") is string eine) dateien.Add(eine);
        dateien.AddRange(Liste(kopf, "wandnetze_dateien").Select(e => e.GetString() ?? "").Where(s => s.Length > 0));
        var teile = new List<Wandnetz>[dateien.Count];
        var berichte = dateien.Select(_ => new LadeBericht()).ToArray();
        Parallel.For(0, dateien.Count, i =>
        {
            teile[i] = new List<Wandnetz>();
            string anzeige = kurz + "/" + dateien[i];
            byte[]? gepackt = LeseBytes(ordner, kurz, dateien[i], berichte[i]);
            if (gepackt is null) return;
            try { LiesNetze(gepackt, teile[i]); }
            catch (Exception e) when (e is InvalidDataException or EndOfStreamException or JsonException or KeyNotFoundException or InvalidOperationException or OverflowException or ArgumentException)
            { teile[i].Clear(); berichte[i].Fehler(anzeige, "welt.netze_kaputt", ("grund", e.Message)); }
        });
        foreach (var x in berichte) b.Uebernimm(x);
        var alle = new List<Wandnetz>();
        foreach (var t in teile) foreach (var w in t) alle.Add(MitNummer(w, alle.Count));
        Wandnetze = alle.ToArray();
    }

    private static Wandnetz MitNummer(Wandnetz w, int nr) => new()
    {
        Nr = nr, Kurz = w.Kurz, Name = w.Name, Saeulen = w.Saeulen, Zeilen = w.Zeilen, SchrittS = w.SchrittS, SchrittH = w.SchrittH, H0 = w.H0, S0 = w.S0,
        FelderVon = w.FelderVon, Felder = w.Felder, Selbst = w.Selbst, FeldJePunkt = w.FeldJePunkt,
    };

    /// <summary>MMW2: Kopf als JSON, dann je Netz ein Block mit X, Y (f4), vorhanden (u1), Feldnummer (u4) und Steilheit (u1) je Punkt.</summary>
    private static void LiesNetze(byte[] gepackt, List<Wandnetz> ziel)
    {
        using var strom = new GZipStream(new MemoryStream(gepackt, false), CompressionMode.Decompress);
        var anfang = new byte[8];
        strom.ReadExactly(anfang);
        if (!anfang.AsSpan(0, 4).SequenceEqual("MMW2"u8)) throw new InvalidDataException("MMW2");
        var kopfRoh = new byte[checked((int)BitConverter.ToUInt32(anfang, 4))];
        strom.ReadExactly(kopfRoh);
        using var doc = JsonDocument.Parse(kopfRoh);
        long stelle = 0;
        var puffer = Array.Empty<byte>();
        foreach (var e in doc.RootElement.EnumerateArray().OrderBy(e => e.GetProperty("von").GetInt64()))
        {
            int nu = e.GetProperty("nu").GetInt32(), nv = e.GetProperty("nv").GetInt32();
            int p = checked(nu * nv), lang = checked(p * 14);
            long von = e.GetProperty("von").GetInt64();
            if (von < stelle) throw new InvalidDataException("von");
            for (; stelle < von; stelle++) if (strom.ReadByte() < 0) throw new EndOfStreamException();
            if (puffer.Length < lang) puffer = new byte[lang];
            strom.ReadExactly(puffer, 0, lang);
            stelle += lang;
            var da = puffer.AsSpan(p * 8, p);
            var felder = MemoryMarshal.Cast<byte, uint>(puffer.AsSpan(p * 9, p * 4));
            var f = new int[p];
            for (int i = 0; i < p; i++) f[i] = da[i] != 0 && felder[i] <= int.MaxValue ? (int)felder[i] : -1;
            ziel.Add(new Wandnetz
            {
                Nr = -1, Kurz = Text(e, "kurz") ?? "", Name = Text(e, "name") ?? "", Saeulen = nu, Zeilen = nv, SchrittS = e.GetProperty("ds").GetDouble(), SchrittH = e.GetProperty("dh").GetDouble(),
                H0 = e.GetProperty("h0").GetDouble(), S0 = e.GetProperty("s0").GetDouble(), FelderVon = e.GetProperty("felder_von").GetInt32(), Felder = e.GetProperty("felder").GetInt32(),
                Selbst = JaNein(e, "selbst") ?? false, FeldJePunkt = f,
            });
        }
    }

    // ---- Höhen ------------------------------------------------------------------------------------------------------------------

    private void LadeHoehen(string ordner, string kurz, JsonElement kopf, LadeBericht b)
    {
        const int kachel = 512;
        string gel = Path.Combine(ordner, "gelaende");
        if (!kopf.TryGetProperty("pyramide", out var py) || !py.TryGetProperty("stufen", out var stufen) || stufen.ValueKind != JsonValueKind.Array || stufen.GetArrayLength() == 0) return;
        int stufe = Math.Min(HoehenStufe, stufen.GetArrayLength() - 1);
        double res = stufen[stufe].GetProperty("res").GetDouble();
        string anfang = stufe.ToString(CultureInfo.InvariantCulture) + "_";
        var kacheln = new List<(string Datei, int X, int Y)>();
        if (py.TryGetProperty("vorhanden", out var da) && da.TryGetProperty(stufe.ToString(CultureInfo.InvariantCulture), out var liste))
            foreach (var k in liste.EnumerateArray()) kacheln.Add(($"gelaende/{anfang}{k[0].GetInt32()}_{k[1].GetInt32()}.mmk", k[0].GetInt32(), k[1].GetInt32()));
        if (kacheln.Count == 0) return;
        int nx = kacheln.Max(k => k.X + 1) * kachel + 1, ny = kacheln.Max(k => k.Y + 1) * kachel + 1;
        var z = new float[checked(nx * ny)];
        var berichte = kacheln.Select(_ => new LadeBericht()).ToArray();
        Parallel.For(0, kacheln.Count, i =>
        {
            byte[]? gepackt = LeseBytes(ordner, kurz, kacheln[i].Datei, berichte[i]);
            if (gepackt is null) return;
            try { LiesKachel(gepackt, z, nx, kacheln[i].X * kachel, kacheln[i].Y * kachel, kachel + 1); }
            catch (Exception e) when (e is InvalidDataException or EndOfStreamException) { berichte[i].Fehler(kurz + "/" + kacheln[i].Datei, "welt.hoehen_kaputt", ("grund", e.Message)); }
        });
        foreach (var x in berichte) b.Uebernimm(x);
        Hoehen = new Hoehengitter(res, nx, ny, z);
    }

    /// <summary>MMK1: nur die Höhen am Anfang der Kachel, die Feldkarte dahinter wird nicht ausgepackt.</summary>
    private static void LiesKachel(byte[] gepackt, float[] z, int nx, int x0, int y0, int soll)
    {
        using var strom = new GZipStream(new MemoryStream(gepackt, false), CompressionMode.Decompress);
        var kopf = new byte[16];
        strom.ReadExactly(kopf);
        int n = BitConverter.ToUInt16(kopf, 4);
        if (!kopf.AsSpan(0, 4).SequenceEqual("MMK1"u8) || n != soll) throw new InvalidDataException("MMK1");
        double grund = BitConverter.ToSingle(kopf, 8), schritt = BitConverter.ToSingle(kopf, 12);
        var roh = new byte[n * n * 2];
        strom.ReadExactly(roh);
        var d = MemoryMarshal.Cast<byte, ushort>(roh);
        ushort spalte = 0;
        for (int j = 0; j < n; j++)
        {
            spalte = unchecked((ushort)(spalte + d[j * n]));     // erste Säule läuft von oben nach unten auf
            ushort w = spalte;
            int ziel = (y0 + j) * nx + x0;
            z[ziel] = (float)(grund + w * schritt);
            for (int i = 1; i < n; i++)
            {
                w = unchecked((ushort)(w + d[j * n + i]));
                z[ziel + i] = (float)(grund + w * schritt);
            }
        }
    }

    /// <summary>Hat eine Angabe eine ganz andere Form als in FORMAT.md, wird das gemeldet und das Spiel bricht nicht ab.</summary>
    private static void Sicher(LadeBericht b, string datei, Action tun)
    {
        try { tun(); }
        catch (Exception e) when (e is InvalidOperationException or KeyNotFoundException or FormatException or OverflowException or IndexOutOfRangeException)
        { b.Fehler(datei, "laden.kaputt", ("grund", e.Message)); }
    }

    // ---- Hilfen -----------------------------------------------------------------------------------------------------------------

    private static JsonDocument? LeseJson(string ordner, string kurz, string datei, LadeBericht b)
    {
        byte[]? roh = LeseBytes(ordner, kurz, datei, b);
        if (roh is null) return null;
        try { return JsonDocument.Parse(roh); }
        catch (JsonException e) { DatenLader.Kaputt(b, kurz + "/" + datei, e); return null; }
    }

    private static byte[]? LeseBytes(string ordner, string kurz, string datei, LadeBericht b)
    {
        string pfad = Path.Combine(ordner, datei);
        string anzeige = kurz + "/" + datei;
        if (!File.Exists(pfad)) { b.Fehler(anzeige, "laden.fehlt"); return null; }
        try
        {
            byte[] roh = Dateizugriff.LiesAlles(pfad);
            b.BytesGelesen += roh.Length;
            if (roh.Length == 0) { b.Fehler(anzeige, "laden.leer"); return null; }
            b.DateienGelesen++;
            return roh;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { b.Fehler(anzeige, "laden.nicht_lesbar", ("grund", e.Message)); return null; }
    }

    private static IEnumerable<JsonElement> Liste(JsonElement e, string name) =>
        e.ValueKind == JsonValueKind.Object && e.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.Array ? v.EnumerateArray() : Enumerable.Empty<JsonElement>();

    private static string? Text(JsonElement e, string name) =>
        e.ValueKind == JsonValueKind.Object && e.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() : null;

    private static int? Zahl(JsonElement e, string name) =>
        e.ValueKind == JsonValueKind.Object && e.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.Number && v.TryGetInt32(out int i) ? i : null;

    private static double? Komma(JsonElement e, string name) =>
        e.ValueKind == JsonValueKind.Object && e.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.Number ? v.GetDouble() : null;

    private static bool? JaNein(JsonElement e, string name) =>
        e.ValueKind == JsonValueKind.Object && e.TryGetProperty(name, out var v) ? v.ValueKind switch { JsonValueKind.True => true, JsonValueKind.False => false, _ => null } : null;
}
