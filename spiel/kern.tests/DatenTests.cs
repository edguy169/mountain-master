using System.Text.Json;
using System.Text;
using MountainMaster.Kern;

namespace MountainMaster.Tests;

public static class DatenTests
{
    [Pruefung("gegend")]
    public static void Daten_und_Yosemite_laden_in_hoechstens_fuenf_Sekunden()
    {
        var (daten, massiv, bericht) = DatenLader.LadeGegend(Ort.Wurzel(), Ort.Yosemite);
        using (daten) using (massiv)
        {
            Ist.Wahr(bericht.Ok, "Laden meldet Fehler: " + bericht);
            Ist.Gleich(Datenbestand.Pflicht().Count, daten.Anzahl, "Zahl der Dateien in daten");
            Ist.Wahr(massiv is not null, "Massiv geladen");
            Ist.Gleich(70895, massiv!.N, "Felder");                     // Neubau für Bänder und berühmte Stellen (KARTEN-S, 31.12.2026)
            Ist.Gleich(125, massiv.Routenzahl, "Routen");
            Ist.Gleich(114, massiv.Ortezahl, "Orte");
            Ist.Gleich(206395, massiv.Nachbarn.Length, "Nachbarpaare");
            Ist.Wahr(massiv.Name.Contains("Yosemite"), "Name");
            Ist.Wahr(bericht.Sekunden <= Grenzen.GegendSekunden, $"Laden dauerte {bericht.Sekunden:0.00} s");
        }
    }

    [Pruefung("gegend")]
    public static void Eiger_laedt_in_hoechstens_fuenf_Sekunden()      // das größte Stück bisher, gepackt seit Schritt 4c
    {
        if (!Directory.Exists(Path.Combine(Ort.Wurzel(), "massive", "massiv_06_eiger_moench_jungfrau"))) return;
        var (daten, massiv, bericht) = DatenLader.LadeGegend(Ort.Wurzel(), "massiv_06_eiger_moench_jungfrau");
        using (daten) using (massiv)
        {
            Ist.Wahr(bericht.Ok, "Laden meldet Fehler: " + bericht);
            Ist.Wahr(massiv is not null && massiv.N > 500000, "Eiger geladen");
            Ist.Wahr(bericht.Sekunden <= Grenzen.GegendSekunden, $"Laden dauerte {bericht.Sekunden:0.00} s");
        }
    }

    [Pruefung]
    public static void Baender_und_beruehmte_Stellen_stehen_auf_der_Karte()      // KARTEN-S
    {
        var (daten, massiv, _) = DatenLader.LadeGegend(Ort.Wurzel(), Ort.Yosemite);
        using (daten) using (massiv!)
        {
            var o = massiv!.Orte.Single(x => x.Name == "Thank God Ledge");
            Ist.Gleich("Band", o.Stelle, "Thank God Ledge ist ein Band");
            Ist.Gleich((byte)2, massiv.Band()[o.Feld], "das ganze Feld ist ein Band");
            Ist.Wahr(massiv.U1("art")[o.Feld] == 1 && massiv.U1("fels")[o.Feld] == 0, "man geht darauf");
            Ist.Wahr(massiv.Routen.Single(r => r.Id == "ROUTE_HALF_DOME_REGULAR_NORTHWEST_FACE").Felder.Contains(o.Feld), "die Route führt darüber");
            Ist.Wahr(o.BreiteM is > 0 and < 1, "schmal");
            Ist.Wahr(massiv.Band().Count(b => b == 1) > 100, "schmale Bänder in den Wänden");
        }
    }

    /// <summary>KARTEN-S 6: Auf keiner Karte steht ein Ort mit zwei Höhen, und kein Lagerplatz heißt nach Nummer, Jahr oder Nation. Die genaue Prüfung ist verfahren/ortsnamen_pruefen.py.</summary>
    [Pruefung]
    public static void Orte_stehen_nur_einmal_und_Lager_heissen_nach_dem_Ort()
    {
        var falsch = new List<string>(); int lager = 0, karten = 0; var nummer = new System.Text.RegularExpressions.Regex(@"^(Lager|Biwak|Hochlager) ?(\d|[IVX]+\b)|\b(1[89]\d\d|20[0-4]\d)\b(?! m)|\((?!\d)|\b(der|den) (Briten|Amerikaner|Franzosen|Japaner|Italiener|Sowjets|Russen|Polen|Deutschen)\b");
        foreach (string verzeichnis in Karten())
        {
            using var d = System.Text.Json.JsonDocument.Parse(File.ReadAllText(Path.Combine(verzeichnis, "orte.json"))); karten++; string karte = Path.GetFileName(verzeichnis); var hoehen = new Dictionary<string, double>(StringComparer.Ordinal);
            foreach (var o in d.RootElement.EnumerateArray())
            {
                string art = o.GetProperty("art").GetString()!, name = o.GetProperty("name").GetString()!; double z = o.GetProperty("z").GetDouble(); if (art == "verweis" || name.StartsWith("Punkt ", StringComparison.Ordinal)) continue;
                if (hoehen.TryGetValue(name, out double da) && Math.Abs(da - z) > 30) falsch.Add($"{karte}: {name} auf {da} und {z} m"); else hoehen[name] = z;
                if (art != "lager") continue; lager++; if (nummer.IsMatch(name)) falsch.Add($"{karte}: {name}"); foreach (string feld in new[] { "name_en", "lage", "lage_en" }) if (!o.TryGetProperty(feld, out var t) || string.IsNullOrEmpty(t.GetString())) falsch.Add($"{karte}: {name} ohne {feld}");
            }
        }
        Console.WriteLine($"       {karten} Karten, {lager} Lagerplätze"); Ist.Wahr(falsch.Count == 0, $"{falsch.Count} Fehler: " + string.Join(" / ", falsch.Take(10)));
    }
    /// <summary>KARTEN-S 7: Eine Stelle, die erst ab 1963 nach jemandem heißt, hat einen Namen nach der Lage in beiden Sprachen und ein Muster für einen neuen Namen, und wer eine Stelle im Namen trägt, zeigt auf sie. Die genaue Prüfung mit der Liste ist verfahren/menschenstellen.py pruefe.</summary>
    [Pruefung]
    public static void Stellen_mit_Menschennamen_haben_ihr_Jahr_und_einen_Namen_davor()
    {
        var falsch = new List<string>(); int stellen = 0, davor = 0, verweise = 0, muster = 0;
        foreach (string verzeichnis in Karten())
        {
            string karte = Path.GetFileName(verzeichnis); using var d = System.Text.Json.JsonDocument.Parse(File.ReadAllText(Path.Combine(verzeichnis, "orte.json"))); var orte = d.RootElement.EnumerateArray().ToArray();
            string? T(System.Text.Json.JsonElement e, string f) => e.TryGetProperty(f, out var t) ? t.GetString() : null;
            void Eigen(System.Text.Json.JsonElement e, string name, bool mitMuster)
            {
                if (!e.TryGetProperty("name_ab", out var ab)) return; stellen++; if (ab.GetInt32() is < 1780 or > 2030) falsch.Add($"{karte}: {name} seit {ab}"); if (ab.GetInt32() < 1963) return; davor++;
                if (string.IsNullOrEmpty(T(e, "name_lage")) || string.IsNullOrEmpty(T(e, "name_lage_en"))) falsch.Add($"{karte}: {name} ohne Namen nach der Lage"); if (mitMuster && !e.TryGetProperty("name_art", out _)) falsch.Add($"{karte}: {name} ohne Muster");
            }
            void Muster(System.Text.Json.JsonElement e, string name) { if (!e.TryGetProperty("name_art", out var a)) return; muster++; foreach (string s in new[] { "de", "en" }) if (T(a, s)?.Contains("{Name}") != true) falsch.Add($"{karte}: {name}, Muster {s} ohne Platz für den Namen"); }
            void Verweis(System.Text.Json.JsonElement e, string name)
            {
                if (!e.TryGetProperty("an_stelle", out var s)) return; verweise++; if (T(s, "text")?.Contains("{Stelle}") != true) falsch.Add($"{karte}: {name} ohne Wendung"); else if (!name.Contains(T(s, "text")!.Split('{')[0])) falsch.Add($"{karte}: {name} passt nicht zur Wendung");
                if (s.GetProperty("ort") is { ValueKind: System.Text.Json.JsonValueKind.Number } n) { if (n.GetInt32() >= orte.Length || !orte[n.GetInt32()].TryGetProperty("name_ab", out _)) falsch.Add($"{karte}: {name} zeigt auf keine Stelle"); } else { Eigen(s, name, true); Muster(s, name); if (!s.TryGetProperty("name_ab", out _)) falsch.Add($"{karte}: {name} ohne Jahr"); }
            }
            foreach (var o in orte) { string name = T(o, "name")!; Eigen(o, name, false); Muster(o, name); Verweis(o, name); }
            using var r = System.Text.Json.JsonDocument.Parse(File.ReadAllText(Path.Combine(verzeichnis, "routen.json"))); foreach (var route in r.RootElement.EnumerateArray()) foreach (string liste in new[] { "abschnitte", "wegpunkte" }) if (route.TryGetProperty(liste, out var l) && l.ValueKind == System.Text.Json.JsonValueKind.Array) foreach (var a in l.EnumerateArray()) if (T(a, "name") is { } name) { Muster(a, name); Verweis(a, name); }
        }
        Console.WriteLine($"       {stellen} Angaben mit Jahr, davon {davor} ab 1963, {verweise} Verweise, {muster} Muster"); Ist.Wahr(stellen == 0 || davor > 0, "auch Stellen ab 1963"); Ist.Wahr(falsch.Count == 0, $"{falsch.Count} Fehler: " + string.Join(" / ", falsch.Take(10)));
    }
    /// <summary>Keine Route ist älter als die Erstbesteigung ihres Gipfels (FIX-13 E, Fund 111), und jede Kennung gibt es einmal (Fund 106). Nennt die Recherche doch ein früheres Jahr, steht der Grund im Eintrag.</summary>
    [Pruefung]
    public static void Erstbesteigung_ist_nie_juenger_als_eine_Route_und_jede_Kennung_gibt_es_einmal()
    {
        string daten = Path.Combine(Ort.Wurzel(), "daten"); using var liste = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(daten, "massivliste.json"))); using var erst = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(daten, "erstbesteigungen.json")));
        var doppelt = liste.RootElement.EnumerateArray().SelectMany(m => m.GetProperty("ziele").EnumerateArray()).Select(z => z.GetProperty("id").GetString()!).GroupBy(x => x).Where(g => g.Count() > 1).Select(g => g.Key).ToArray(); Ist.Wahr(doppelt.Length == 0, "doppelte Kennungen: " + string.Join(", ", doppelt.Take(5)));
        var jahr = new Dictionary<string, int>(); foreach (var z in erst.RootElement.GetProperty("ziele").EnumerateArray()) if (z.GetProperty("jahr").ValueKind == JsonValueKind.Number && !(z.TryGetProperty("hinweis", out var h) && h.GetString()!.StartsWith("Recherche nennt"))) jahr[z.GetProperty("ziel").GetString()!] = z.GetProperty("jahr").GetInt32();
        var falsch = new List<string>(); int gipfel = 0;
        foreach (string d in Karten())
        {
            using var routen = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(d, "routen.json")));
            foreach (var r in routen.RootElement.EnumerateArray())
            {
                if (r.TryGetProperty("art", out var art) && art.GetString() == "ATTEMPT" || r.TryGetProperty("endet_unter_gipfel", out var u) && u.ValueKind == JsonValueKind.True || !r.TryGetProperty("jahr", out var j) || j.ValueKind != JsonValueKind.Number) continue;
                if (jahr.TryGetValue(r.GetProperty("ziel").GetString()!, out int e) && j.GetInt32() < e) falsch.Add($"{r.GetProperty("name").GetString()} {j.GetInt32()}, Gipfel erst {e}");
            }
            using var orte = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(d, "orte.json"))); var g = orte.RootElement.EnumerateArray().Where(o => o.GetProperty("art").GetString() == "gipfel").Select(o => (Name: o.GetProperty("name").GetString()!, Z: o.GetProperty("z").GetDouble())).ToArray(); gipfel += g.Length;
            foreach (var p in g.GroupBy(x => x.Name)) { var z = p.Select(x => x.Z).Order().ToArray(); for (int i = 1; i < z.Length; i++) if (z[i] - z[i - 1] < 40) falsch.Add($"{Path.GetFileName(d)}: zwei Gipfel {p.Key}"); }
        }
        Console.WriteLine($"       {gipfel} Gipfel"); Ist.Wahr(falsch.Count == 0, $"{falsch.Count} Fehler: " + string.Join(" / ", falsch.Take(10)));
    }

    private static IEnumerable<string> Karten() => new[] { Path.Combine(Ort.Wurzel(), "massive"), Path.Combine(Ort.Wurzel(), "..", "mountain-master-maps") }.Where(Directory.Exists).SelectMany(d => Directory.GetDirectories(d, "massiv_*")).Where(d => File.Exists(Path.Combine(d, "orte.json")));

    [Pruefung]
    public static void Alte_Karten_ohne_Baender_laden_weiter()      // KARTEN-S
    {
        if (Ort.Karte(Ort.Eiger) is not string ordner) return;
        var b = new LadeBericht(); using var m = Massiv.Lade(ordner, b);
        Ist.Wahr(m is not null && b.Ok, "Laden meldet Fehler: " + b);
        if (!m!.HatSpalte("band")) Ist.Wahr(m.Band().Length == m.N && m.Band().All(x => x == 0), "ohne Angabe gibt es keine Bänder");
    }

    [Pruefung]
    public static void Felder_lassen_sich_spaltenweise_lesen()
    {
        var (daten, massiv, bericht) = DatenLader.LadeGegend(Ort.Wurzel(), Ort.Yosemite);
        using (daten) using (massiv!)
        {
            var z = massiv!.F4("z");
            var steil = massiv.U1("steil");
            Ist.Gleich(massiv.N, z.Length, "eine Höhe je Feld");
            Ist.Gleich(massiv.N, steil.Length, "eine Steilheit je Feld");
            Ist.Wahr(z.Min() > 1000 && z.Max() < 3500, $"Höhen von {z.Min():0} bis {z.Max():0} m passen zu Yosemite");
            Ist.Wahr(steil.Max() <= 100, "Steilheit in Grad");
            Ist.Wirft<KeyNotFoundException>(() => massiv.F4("gibtsnicht"), "unbekannte Spalte");
            Ist.Wirft<InvalidCastException>(() => massiv.U1("z"), "falsche Art der Spalte");
            Ist.Gleich(0, daten.Anzahl == 0 ? 1 : 0, "daten nicht leer");
            Ist.Wahr(daten["routen"].ValueKind != System.Text.Json.JsonValueKind.Undefined, "daten['routen'] ist lesbar");
        }
    }

    [Pruefung]
    public static void Pflichtliste_passt_zu_den_Dateien_in_daten()
    {
        string ordner = Path.Combine(Ort.Wurzel(), "daten");
        var echt = Directory.GetFiles(ordner, "*.json").Select(f => Path.GetFileNameWithoutExtension(f)!).OrderBy(x => x, StringComparer.Ordinal).ToList();
        var pflicht = Datenbestand.Pflicht().Select(p => p.Name).OrderBy(x => x, StringComparer.Ordinal).ToList();
        var neu = echt.Except(pflicht).ToList();
        var weg = pflicht.Except(echt).ToList();
        Ist.Wahr(neu.Count == 0, "Neue Dateien in daten, bitte in spiel/kern/Daten/daten_pflicht.json eintragen: " + string.Join(", ", neu));
        Ist.Wahr(weg.Count == 0, "In der Pflichtliste, aber nicht in daten: " + string.Join(", ", weg));
    }

    private static LadeBericht Laden(string wurzel)
    {
        var (d, m, b) = DatenLader.LadeGegend(wurzel, Ort.Yosemite);
        DatenLader.LadeGegenden(wurzel, b);
        d.Dispose(); m?.Dispose();
        return b;
    }

    [Pruefung]
    public static void Fehlende_Datei_wird_beim_Start_klar_gemeldet()
    {
        string t = Ort.Kopie(Ort.Wurzel());
        try
        {
            File.Delete(Path.Combine(t, "daten", "wetter.json"));
            File.Delete(Path.Combine(t, "massive", "massiv_09_yosemite", "orte.json"));
            var b = Laden(t);
            Ist.Wahr(!b.Ok, "Laden hätte Fehler melden müssen");
            Ist.Wahr(b.Meldungen.Any(m => m.Datei == "daten/wetter.json" && m.Schluessel == "laden.fehlt"), "daten/wetter.json fehlt wird genannt: " + b);
            Ist.Wahr(b.Meldungen.Any(m => m.Datei == "massive/massiv_09_yosemite/orte.json" && m.Schluessel == "laden.fehlt"), "orte.json fehlt wird genannt: " + b);
        }
        finally { Ort.Aufraeumen(t); }
    }

    [Pruefung]
    public static void Kaputte_Datei_wird_mit_Stelle_gemeldet()
    {
        string t = Ort.Kopie(Ort.Wurzel());
        try
        {
            string p = Path.Combine(t, "daten", "wetter.json");
            byte[] roh = File.ReadAllBytes(p);
            File.WriteAllBytes(p, roh[..(roh.Length / 2)]);                    // mitten abgeschnitten
            File.WriteAllText(Path.Combine(t, "daten", "kuerzel.json"), "");   // leer
            var b = Laden(t);
            var wetter = b.Meldungen.FirstOrDefault(m => m.Datei == "daten/wetter.json");
            Ist.Wahr(wetter is not null && wetter.Schwere == Schwere.Fehler && wetter.Schluessel == "laden.kaputt_stelle", "wetter.json kaputt mit Zeile: " + b);
            Ist.Wahr(b.Meldungen.Any(m => m.Datei == "daten/kuerzel.json" && m.Schluessel == "laden.leer"), "kuerzel.json leer: " + b);
            Ist.Wahr(!b.Ok, "Fehler müssen den Bericht rot machen");
        }
        finally { Ort.Aufraeumen(t); }
    }

    [Pruefung]
    public static void Falsche_Form_einer_Datei_wird_gemeldet()
    {
        string t = Ort.Kopie(Ort.Wurzel());
        try
        {
            // eine Pflichtdatei, die ein Objekt sein soll, wird zur Liste
            var pflicht = Datenbestand.Pflicht().First(p => !p.IstListe);
            File.WriteAllText(Path.Combine(t, "daten", pflicht.Name + ".json"), "[1,2]");
            var b = Laden(t);
            Ist.Wahr(b.Meldungen.Any(m => m.Datei == $"daten/{pflicht.Name}.json" && m.Schluessel.StartsWith("laden.falsche_form")), "falsche Form gemeldet: " + b);
        }
        finally { Ort.Aufraeumen(t); }
    }

    [Pruefung]
    public static void Neue_Datei_in_daten_wird_gelesen_und_als_Hinweis_gemeldet()
    {
        string t = Ort.Kopie(Ort.Wurzel());
        try
        {
            File.WriteAllText(Path.Combine(t, "daten", "ganz_neu.json"), "{\"a\":1}");
            var (d, m, b) = DatenLader.LadeGegend(t, Ort.Yosemite);
            using (d) using (m)
            {
                Ist.Wahr(b.Ok, "neue Datei ist kein Fehler: " + b);
                Ist.Wahr(d.Hat("ganz_neu"), "wird gelesen");
                Ist.Wahr(b.Meldungen.Any(x => x.Schwere == Schwere.Hinweis && x.Datei == "daten/ganz_neu.json"), "Hinweis darauf");
            }
        }
        finally { Ort.Aufraeumen(t); }
    }

    [Pruefung]
    public static void Fehlende_Ordner_geben_eine_klare_Meldung()
    {
        string t = Path.Combine(Path.GetTempPath(), "mm_leer_" + Guid.NewGuid().ToString("N")[..8]);
        Directory.CreateDirectory(t);
        try
        {
            var b = Laden(t);
            Ist.Wahr(b.Meldungen.Any(m => m.Datei == "daten" && m.Schluessel == "laden.ordner_fehlt"), "daten fehlt: " + b);
            Ist.Wahr(b.Meldungen.Any(m => m.Datei == "massive/index.json" && m.Schluessel == "laden.index_fehlt"), "index fehlt: " + b);
        }
        finally { Ort.Aufraeumen(t); }
    }

    [Pruefung]
    public static void Kaputtes_Massiv_wird_gemeldet()
    {
        string t = Ort.Kopie(Ort.Wurzel());
        try
        {
            string m = Path.Combine(t, "massive", "massiv_09_yosemite");
            Ungepackt(m);                                                                                  // die Prüfung gilt dem ungepackten Weg
            byte[] fb = File.ReadAllBytes(Path.Combine(m, "felder.bin"));
            File.WriteAllBytes(Path.Combine(m, "felder.bin"), fb[..(fb.Length / 3)]);                     // zu kurz
            byte[] nb = File.ReadAllBytes(Path.Combine(m, "nachbarn.bin"));
            File.WriteAllBytes(Path.Combine(m, "nachbarn.bin"), nb[..(nb.Length - 12)]);                  // ein Paar fehlt
            string kopf = File.ReadAllText(Path.Combine(m, "massiv.json"));
            File.WriteAllText(Path.Combine(m, "massiv.json"), kopf.Replace("\"routen\": 125", "\"routen\": 124"));
            var b = Laden(t);
            Ist.Wahr(b.Meldungen.Any(x => x.Datei == "massive/massiv_09_yosemite/felder.bin" && x.Schluessel == "massiv.bin_zu_kurz"), "felder.bin zu kurz: " + b);
            Ist.Wahr(b.Meldungen.Any(x => x.Datei == "massive/massiv_09_yosemite/nachbarn.bin" && x.Schluessel == "massiv.nachbarn_laenge"), "nachbarn.bin falsche Länge: " + b);
            Ist.Wahr(b.Meldungen.Any(x => x.Datei == "massive/massiv_09_yosemite/routen.json" && x.Schluessel == "massiv.routenzahl" && x.Text.Werte["hat"] == "125"), "Routenzahl passt nicht: " + b);
        }
        finally { Ort.Aufraeumen(t); }
    }

    /// <summary>Macht aus felder.mmf und nachbarn.mmn wieder felder.bin und nachbarn.bin, wie vor Schritt 4c.</summary>
    private static void Ungepackt(string m)
    {
        string fj = Path.Combine(m, "felder.json"), nj = Path.Combine(m, "nachbarn.json");
        if (File.Exists(Path.Combine(m, "felder.mmf")))
        {
            using var k = System.Text.Json.JsonDocument.Parse(File.ReadAllText(fj));
            File.WriteAllBytes(Path.Combine(m, "felder.bin"), Packung.FelderAus(File.ReadAllBytes(Path.Combine(m, "felder.mmf")), k.RootElement)!);
            File.WriteAllText(fj, File.ReadAllText(fj).Replace("\"datei\": \"felder.mmf\", ", ""));
        }
        if (File.Exists(Path.Combine(m, "nachbarn.mmn")))
        {
            File.WriteAllBytes(Path.Combine(m, "nachbarn.bin"), Packung.NachbarnAus(File.ReadAllBytes(Path.Combine(m, "nachbarn.mmn")))!);
            File.WriteAllText(nj, File.ReadAllText(nj).Replace(", \"datei\": \"nachbarn.mmn\"", ""));
        }
    }

    [Pruefung]
    public static void Gepackte_Datei_kaputt_wird_gemeldet()
    {
        string t = Ort.Kopie(Ort.Wurzel());
        try
        {
            string m = Path.Combine(t, "massive", "massiv_09_yosemite");
            byte[] fb = File.ReadAllBytes(Path.Combine(m, "felder.mmf"));
            File.WriteAllBytes(Path.Combine(m, "felder.mmf"), fb[..(fb.Length / 3)]);                     // abgeschnitten, gzip geht nicht mehr auf
            var b = Laden(t);
            Ist.Wahr(b.Meldungen.Any(x => x.Datei == "massive/massiv_09_yosemite/felder.mmf" && x.Schluessel == "laden.gepackt_kaputt"), "felder.mmf kaputt: " + b);
        }
        finally { Ort.Aufraeumen(t); }
    }

    [Pruefung]
    public static void Gepackt_und_ungepackt_gleich()
    {
        string t = Ort.Kopie(Ort.Wurzel());
        try
        {
            string m = Path.Combine(t, "massive", "massiv_09_yosemite");
            var b1 = new LadeBericht();
            using var m1 = Massiv.Lade(m, b1);
            Ungepackt(m);
            File.Delete(Path.Combine(m, "felder.mmf")); File.Delete(Path.Combine(m, "nachbarn.mmn"));
            var b2 = new LadeBericht();
            using var m2 = Massiv.Lade(m, b2);
            Ist.Wahr(m1 is not null && m2 is not null && m1.N == m2.N && m1.Nachbarn.Length == m2.Nachbarn.Length, "beide geladen");
            for (int i = 0; i < m1!.Nachbarn.Length; i++) Ist.Wahr(m1.Nachbarn[i].Equals(m2!.Nachbarn[i]), "Paar " + i);
        }
        finally { Ort.Aufraeumen(t); }
    }

    [Pruefung]
    public static void Feld_das_es_nicht_gibt_wird_gemeldet()
    {
        string t = Ort.Kopie(Ort.Wurzel());
        try
        {
            string m = Path.Combine(t, "massive", "massiv_09_yosemite");
            string o = File.ReadAllText(Path.Combine(m, "orte.json"));
            // der erste Ort bekommt ein Feld weit hinter dem Ende
            int i = o.IndexOf("\"feld\": ", StringComparison.Ordinal);
            Ist.Wahr(i > 0, "orte.json hat ein Feld (Annahme des Tests)");
            int ende = o.IndexOfAny(new[] { ',', '}' }, i);
            File.WriteAllText(Path.Combine(m, "orte.json"), o[..(i + 8)] + "99999999" + o[ende..]);
            var b = Laden(t);
            Ist.Wahr(b.Meldungen.Any(x => x.Datei.EndsWith("orte.json") && x.Schluessel == "massiv.ort_ziel"), "Ort mit falschem Feld: " + b);
        }
        finally { Ort.Aufraeumen(t); }
    }
}
