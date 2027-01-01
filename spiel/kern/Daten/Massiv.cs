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
public sealed partial class Massiv : IDisposable
{
    /// <summary>So fein müssen die Höhen mindestens sein, mit denen gerechnet wird, was man von wo sieht, in Metern je Punkt. Siehe <see cref="HoehenStufe"/>.</summary>
    public const double HoehenRes = 20;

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
    /// <summary>So weit neben dem Weg der größten Lawine zählt die Karte noch Treffer, in Metern (KARTEN-S). 0 bei Karten von vor dem 31.12.2026.</summary>
    public double LawineBreitM { get; private set; }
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
    /// <summary>
    /// Kann man auf dem Feld in der Wand stehen und entlanglaufen (KARTEN-S)? 0 nein, 1 über das Feld läuft ein schmales Band, sonst ist es Kletterei, 2 das ganze Feld ist ein Band.
    /// Etwas anderes als Griffe. Karten von vor dem 31.12.2026 haben die Angabe nicht, dort ist überall 0.
    /// </summary>
    public byte[] Band() => HatSpalte("band") ? U1("band") : new byte[N];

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
        m.LawineBreitM = Komma(kopf, "lawine_breit_m") ?? 0;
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
        // seit Schritt 4c gepackt: felder.json und nachbarn.json nennen unter "datei" die gepackte Datei (FORMAT.md am Ende)
        string felderDatei = (fkDoc is null ? null : Text(fkDoc.RootElement, "datei")) ?? "felder.bin";
        string nachbarnDatei = (nachbarnKopf is null ? null : Text(nachbarnKopf.RootElement, "datei")) ?? "nachbarn.bin";
        byte[]? felderBin = LeseBytes(ordner, kurz, felderDatei, b);
        byte[]? nachbarnBin = LeseBytes(ordner, kurz, nachbarnDatei, b);
        if (fkDoc is null || nachbarnKopf is null || felderBin is null || nachbarnBin is null) return false;
        byte[]? Aus(string datei, Func<byte[]?> tun)
        {
            byte[]? roh = null;
            try { roh = tun(); }
            catch (Exception e) when (e is InvalidDataException or IOException or KeyNotFoundException or InvalidOperationException or ArgumentException) { }
            if (roh is null) b.Fehler(kurz + "/" + datei, "laden.gepackt_kaputt");
            return roh;
        }
        byte[] fGepackt = felderBin, nGepackt = nachbarnBin;
        var kopfFelder = fkDoc.RootElement;
        if (felderDatei != "felder.bin") felderBin = Aus(felderDatei, () => Packung.FelderAus(fGepackt, kopfFelder));
        if (nachbarnDatei != "nachbarn.bin") nachbarnBin = Aus(nachbarnDatei, () => Packung.NachbarnAus(nGepackt));
        if (felderBin is null || nachbarnBin is null) return false;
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
            Routen = LiesRouten(r, kurz, b);
        }
        var o = orte.RootElement;
        if (o.ValueKind != JsonValueKind.Array) b.Fehler(kurz + "/orte.json", "massiv.keine_liste");
        else
            Orte = o.EnumerateArray().Select((e, i) => new Bergort(i, Text(e, "art") ?? "ort", Text(e, "name") ?? "", Komma(e, "x") ?? 0, Komma(e, "y") ?? 0, Komma(e, "z") ?? 0,
                Zahl(e, "feld") ?? -1, Zahl(e, "baujahr"), Zahl(e, "lager"), Text(e, "dienst"), Text(e, "unterkunft"), Text(e, "nebengipfel_von"), Zahl(e, "abriss"),
                Text(e, "stelle"), Text(e, "folge"), Komma(e, "breite_m"), JaNein(e, "engpass") ?? false, (Text(e, "geschichte") ?? Text(e, "name")) is { } alt && alt.Split(" | ").All(n => Jahreszahl.IsMatch(Klammern.Replace(n, ""))), Text(e, "lage"), Text(e, "lage_en"))).ToArray();
        return true;
    }

    private static readonly System.Text.RegularExpressions.Regex Jahreszahl = new(@"\b1[89]\d\d\b|\b20\d\d\b", System.Text.RegularExpressions.RegexOptions.CultureInvariant), Klammern = new(@" \([^)]*\)", System.Text.RegularExpressions.RegexOptions.CultureInvariant);
    private static Route[] LiesRouten(JsonElement r, string kurz, LadeBericht b)
    {
        var liste = new List<Route>();
        foreach (var e in r.EnumerateArray())
        {
            string id = Text(e, "id") ?? $"Nr. {liste.Count}";
            var felder = Feldkette(e);
            if (felder is null) { b.Fehler(kurz + "/routen.json", "massiv.route_ohne_felder", ("id", id)); felder = Array.Empty<int>(); }
            liste.Add(LiesRoute(e, liste.Count, id, felder));
        }
        // Leichtester Weg und üblicher Abstieg, die einer Route folgen, stehen nur als Verweis in der Karte (folgt, P336). Hier bekommen sie deren Felder, Linie und Werte.
        var nachId = new Dictionary<string, Route>(StringComparer.Ordinal);
        foreach (var x in liste) if (x.Folgt is null) nachId.TryAdd(x.Id, x);
        for (int i = 0; i < liste.Count; i++)
            if (liste[i].Folgt is string ziel)
            {
                if (nachId.TryGetValue(ziel, out var q)) liste[i] = liste[i].WieRoute(q);
                else b.Fehler(kurz + "/routen.json", "massiv.route_folgt", ("id", liste[i].Id), ("folgt", ziel));
            }
        return liste.ToArray();
    }

    /// <summary>Nur die Routen einer Karte, ohne Gelände, für die Auswahl vor der Tour (S6.4). Leer, wenn die Karte fehlt.</summary>
    public static Route[] LiesNurRouten(string ordner, LadeBericht b)
    {
        string kurz = "massive/" + Path.GetFileName(ordner.TrimEnd('/', '\\')); using var routen = LeseJson(ordner, kurz, "routen.json", b); if (routen is not null && routen.RootElement.ValueKind != JsonValueKind.Array) b.Fehler(kurz + "/routen.json", "laden.falsche_form_liste"); return routen is null || routen.RootElement.ValueKind != JsonValueKind.Array ? Array.Empty<Route>() : LiesRouten(routen.RootElement, kurz, b);
    }

    /// <summary>Die Felder einer Route, null wenn es keine Liste gibt. Was keine ganze Zahl ist, wird zu -1 und später gemeldet.</summary>
    private static int[]? Feldkette(JsonElement e) =>
        e.TryGetProperty("felder", out var ff) && ff.ValueKind == JsonValueKind.Array
            ? ff.EnumerateArray().Select(f => f.ValueKind == JsonValueKind.Number && f.TryGetInt32(out int x) ? x : -1).ToArray() : null;

    private static Route LiesRoute(JsonElement e, int nr, string id, int[] felder) => new()
    {
        Nr = nr, Id = id, Felder = felder, Ziel = Text(e, "ziel") ?? "", Name = Text(e, "name_spiel") ?? Text(e, "name") ?? "",
        Jahr = Zahl(e, "jahr"), Vor1963 = JaNein(e, "vor_1963"), Erstbegeher = Text(e, "erstbegeher"), Versuch = Text(e, "art") == "ATTEMPT",
        LeichtesterWeg = Route.IstLeichtesterWeg(Text(e, "art"), Text(e, "name"), Text(e, "offen")),
        Grad = Text(e, "grad_uiaa"), WertFels = Zahl(e, "wert_fels") ?? 0, WertEis = Zahl(e, "wert_eis") ?? 0, Stufe = Text(e, "stufe") ?? "C", Wand = Text(e, "wand"),
        LaengeM = Komma(e, "laenge_m") ?? 0, Hoehenmeter = Komma(e, "hoehenmeter") ?? 0, OhneLinie = JaNein(e, "ohne_linie") ?? felder.Length == 0, GleichWie = Text(e, "gleich_wie") ?? Text(e, "folgt"), Folgt = Text(e, "folgt"),
        Wichtig = Text(e, "wichtig") ?? "C", RangBis1962 = Zahl(e, "rang_bis_1962"), FreiBis1962 = JaNein(e, "frei_bis_1962"), VerlaufUnbekannt = Text(e, "verlauf") == "unbekannt",
        Abschnitte = Liste(e, "abschnitte").Select(a => new Abschnitt(Text(a, "name") ?? "", Komma(a, "von") ?? 0, Komma(a, "bis") ?? 0, Text(a, "baustein") ?? "",
            Zahl(a, "fels") ?? 0, Zahl(a, "eis") ?? 0, Zahl(a, "haken") ?? 0, JaNein(a, "markant") ?? false, Zahl(a, "felder_von") ?? 0, Zahl(a, "felder_bis") ?? -1,
            JaNein(a, "abseilen") ?? false, Komma(a, "hoehe_m") ?? 0, JaNein(a, "fixseile") ?? false)).ToArray(),
        Pendel = Liste(e, "pendel").Select(p => new Routenpendel(Zahl(p, "glied") ?? -1, Text(p, "name"), Komma(p, "seitlich_m") ?? 0, Komma(p, "tiefer_m") ?? 0)).Where(p => p.Glied >= 0 && p.Glied + 1 < felder.Length).ToArray(),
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
        bool stufig = anfang.AsSpan(0, 4).SequenceEqual("MMW3"u8);
        if (!stufig && !anfang.AsSpan(0, 4).SequenceEqual("MMW2"u8)) throw new InvalidDataException("MMW2");
        var kopfRoh = new byte[checked((int)BitConverter.ToUInt32(anfang, 4))];
        strom.ReadExactly(kopfRoh);
        using var doc = JsonDocument.Parse(kopfRoh);
        if (stufig) { LiesNetze3(strom, doc.RootElement, ziel); return; }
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
            ziel.Add(Netz(e, nu, nv, f));
        }
    }

    private static Wandnetz Netz(JsonElement e, int nu, int nv, int[] f) => new()
    {
        Nr = -1, Kurz = Text(e, "kurz") ?? "", Name = Text(e, "name") ?? "", Saeulen = nu, Zeilen = nv, SchrittS = e.GetProperty("ds").GetDouble(), SchrittH = e.GetProperty("dh").GetDouble(),
        H0 = e.GetProperty("h0").GetDouble(), S0 = e.GetProperty("s0").GetDouble(), FelderVon = e.GetProperty("felder_von").GetInt32(), Felder = e.GetProperty("felder").GetInt32(),
        Selbst = JaNein(e, "selbst") ?? false, FeldJePunkt = f,
    };

    /// <summary>MMW3 (Schritt 4c): alle Netze hintereinander, erst X, dann Y (je 4 Byteebenen), vorhanden (u1), Feldnummer (4 Byteebenen, Abstand zum linken Nachbarn), Steilheit.</summary>
    private static void LiesNetze3(Stream strom, JsonElement kopf, List<Wandnetz> ziel)
    {
        int n = 0;
        foreach (var e in kopf.EnumerateArray()) n = checked(n + e.GetProperty("nu").GetInt32() * e.GetProperty("nv").GetInt32());
        var weg = new byte[65536];
        for (long rest = 8L * n; rest > 0;) { int k = (int)Math.Min(rest, weg.Length); strom.ReadExactly(weg, 0, k); rest -= k; }     // Lage braucht nur die Ansicht
        var da = new byte[n];
        strom.ReadExactly(da);
        var fe = new byte[checked(4 * n)];
        strom.ReadExactly(fe);
        int p = 0;
        foreach (var e in kopf.EnumerateArray())
        {
            int nu = e.GetProperty("nu").GetInt32(), nv = e.GetProperty("nv").GetInt32();
            var f = new int[nu * nv];
            for (int j = 0; j < nv; j++)
            {
                uint wert = 0;
                for (int i = 0; i < nu; i++, p++)
                {
                    uint u = Packung.Ebene32(fe, 0, n, p);
                    wert = unchecked(wert + ((u >> 1) ^ (uint)-(int)(u & 1)));
                    f[j * nu + i] = da[p] != 0 && wert <= int.MaxValue ? (int)wert : -1;
                }
            }
            ziel.Add(Netz(e, nu, nv, f));
        }
    }

    // ---- Höhen ------------------------------------------------------------------------------------------------------------------

    private void LadeHoehen(string ordner, string kurz, JsonElement kopf, LadeBericht b)
    {
        const int kachel = 512;
        string gel = Path.Combine(ordner, "gelaende");
        if (!kopf.TryGetProperty("pyramide", out var py) || !py.TryGetProperty("stufen", out var stufen) || stufen.ValueKind != JsonValueKind.Array || stufen.GetArrayLength() == 0) return;
        var res = stufen.EnumerateArray().Select(x => x.GetProperty("res").GetDouble()).ToArray(); bool garten = Text(kopf, "art") == "Klettergarten"; int grob = HoehenStufe(res, false), stufe = HoehenStufe(res, garten);
        List<(string Datei, int X, int Y)> Kacheln(int st)
        {
            var l = new List<(string, int, int)>(); string s = st.ToString(CultureInfo.InvariantCulture);
            if (py.TryGetProperty("vorhanden", out var da) && da.TryGetProperty(s, out var liste)) foreach (var k in liste.EnumerateArray()) { int x = k[0].GetInt32(), y = k[1].GetInt32(); l.Add(($"gelaende/{s}_{x}_{y}.mmk", x, y)); }
            return l;
        }
        if (Kacheln(stufe).Count == 0) return;
        // Seit Schritt 4c (MMK2) steht in einer Kachel nur, was zur Kachel der Stufe darüber dazukommt. Deshalb Stufe für Stufe von oben.
        var fertig = new Dictionary<(int X, int Y), int[]>(); Hoehengitter? gitter = null; bool mmk2 = Text(py, "format") == "MMK2";
        for (int st = 0; st <= stufe; st++)
        {
            bool lesen = st == stufe || garten && st >= grob; if (!lesen && !mmk2) continue;
            var hier = Kacheln(st); int spalten = hier.Count == 0 ? 0 : hier.Max(k => k.X + 1), zeilen = hier.Count == 0 ? 0 : hier.Max(k => k.Y + 1), nx = spalten * kachel + 1;
            // Ein ganzes Massiv ist ein einziges Gitter. Im Klettergarten wäre das bei 2 m je Punkt viel zu groß, dort bleibt es bei den Kacheln, die es gibt
            var z = lesen && !garten ? new float[checked(nx * (zeilen * kachel + 1))] : null; var einzeln = lesen && garten ? new float[]?[spalten * zeilen] : null;
            var berichte = hier.Select(_ => new LadeBericht()).ToArray(); var q = new int[hier.Count][]; var eltern = fertig;
            Parallel.For(0, hier.Count, i =>
            {
                var (datei, X, Y) = hier[i]; byte[]? gepackt = LeseBytes(ordner, kurz, datei, berichte[i]);
                if (gepackt is null) return;
                try
                {
                    var (hoehen, grund, schritt) = Packung.KachelHoehen(gepackt, kachel + 1, eltern.GetValueOrDefault((X / 2, Y / 2)), X, Y);
                    q[i] = hoehen;
                    if (z is not null) for (int j = 0; j <= kachel; j++) for (int k = 0, von = (Y * kachel + j) * nx + X * kachel; k <= kachel; k++) z[von + k] = (float)(grund + hoehen[j * (kachel + 1) + k] * schritt);
                    if (einzeln is not null) { var f = new float[hoehen.Length]; for (int k = 0; k < f.Length; k++) f[k] = (float)(grund + hoehen[k] * schritt); einzeln[Y * spalten + X] = f; }
                }
                catch (Exception e) when (e is InvalidDataException or EndOfStreamException) { berichte[i].Fehler(kurz + "/" + datei, "welt.hoehen_kaputt", ("grund", e.Message)); }
            });
            foreach (var x in berichte) b.Uebernimm(x);
            if (z is not null) gitter = new Hoehengitter(res[st], nx, zeilen * kachel + 1, z); else if (einzeln is { Length: > 0 }) gitter = new Hoehengitter(res[st], kachel, spalten, einzeln, gitter);
            fertig = new Dictionary<(int X, int Y), int[]>();
            for (int i = 0; i < hier.Count; i++) if (q[i] is not null) fertig[(hier[i].X, hier[i].Y)] = q[i];
        }
        Hoehen = gitter;
    }

    /// <summary>Welche Stufe das Spiel nimmt: die gröbste mit höchstens 20 m je Punkt, im Klettergarten die feinste. Gibt es keine so feine, die feinste.</summary>
    /// <param name="res">Meter je Punkt, die gröbste Stufe zuerst.</param>
    public static int HoehenStufe(IReadOnlyList<double> res, bool klettergarten)
    {
        if (!klettergarten) for (int i = 0; i < res.Count; i++) if (res[i] <= HoehenRes) return i;
        return res.Count - 1;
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
