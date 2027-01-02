using System.Text.Json;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Seiten.Spiel;

/// <summary>Ein Berg, den man wählen kann, mit allen Routen seiner Karte.</summary>
/// <param name="Id">Kennung wie bei den Routen der Karte.</param>
/// <param name="Name">Eigenname aus der Massivliste.</param>
public sealed record Reiseberg(string Id, string Name, double Hoehe, IReadOnlyList<Route> Routen, bool SchonBis1962)
{
    /// <summary>Geografische Breite, für die Frage, ob ein Gipfeltag als Winter zählt.</summary>
    public double Breite { get; init; }
}

/// <summary>Eine Gegend, eine Karte (P323).</summary>
/// <param name="Name">Schlüssel des Namens in texte/gegenden.en.json und de.json.</param>
/// <param name="Kartenname">Wie die Karte in der Liste des Kartenprojekts heißt. Gilt, solange es für eine neue Karte noch keinen Text gibt.</param>
/// <param name="Ab">Das erste Spieljahr, in dem man dort eine Route kennt.</param>
/// <param name="Region">Der Teil der Welt, leer bei einer Karte, die noch keinem zugeordnet ist.</param>
public sealed record Reisegebiet(string Karte, string Name, string Kartenname, string Region, int Ab, IReadOnlyList<Reiseberg> Berge);

/// <summary>
/// Wohin man kann: alle Gebirge und Kletterwände, deren Karte da ist, aus massive/ und aus dem Kartenprojekt, jeder Berg darin und die Routen, die es im gewählten Jahr gab (P323).
/// Einmal beim Start aus den Listen der Routen gelesen, das Gelände selbst kommt erst beim Betreten. Welche Karten es gibt, sagt der Ordner, eine neue muss man nirgends eintragen.
/// Die Karten der Abenteuer ohne Klettern gehören nicht dazu (S8).
/// </summary>
public sealed class Reiseziele
{
    /// <summary>Mit diesen drei fängt die Liste an, die erste ist beim ersten Start gewählt.</summary>
    private static readonly string[] Zuerst = { "massiv_09_yosemite", "massiv_06_eiger_moench_jungfrau", "massiv_01_everest" };
    private const string Massivordner = "massiv_";

    public IReadOnlyList<Reisegebiet> Gebiete { get; }
    /// <summary>Die Teile der Welt in der Reihenfolge der Auswahl.</summary>
    public IReadOnlyList<string> Regionen { get; }

    public Reiseziele(string wurzel, Datenbestand daten, LadeBericht? bericht = null)
    {
        var namen = new Dictionary<string, (string Name, double Hoehe, double Breite)>(StringComparer.Ordinal);
        if (daten.Hat("massivliste")) foreach (var m in daten["massivliste"].EnumerateArray()) if (m.TryGetProperty("ziele", out var zl)) foreach (var z in zl.EnumerateArray()) namen.TryAdd(z.GetProperty("id").GetString()!, (z.GetProperty("name").GetString()!, z.GetProperty("hoehe").GetDouble(), z.TryGetProperty("lat", out var lat) && lat.ValueKind == JsonValueKind.Number ? lat.GetDouble() : m.TryGetProperty("mitte", out var mi) && mi.ValueKind == JsonValueKind.Array ? mi[0].GetDouble() : 0));
        var frueh = !daten.Hat("erfolge_bis_1962") ? new HashSet<string>() : daten["erfolge_bis_1962"].GetProperty("leistungen").EnumerateArray().Select(e => e.TryGetProperty("ziel_id", out var z) && z.ValueKind == JsonValueKind.String ? z.GetString()! : "").ToHashSet(StringComparer.Ordinal);
        using var g = Gegenden(); Regionen = g.RootElement.GetProperty("regionen").EnumerateArray().Select(x => x.GetString()!).ToArray(); var wo = g.RootElement.GetProperty("karten").EnumerateObject().ToDictionary(x => x.Name, x => x.Value.GetString()!, StringComparer.Ordinal);
        var l = new List<Reisegebiet>();
        var karten = Lies(wurzel); foreach (var k in karten) bericht?.Warne(k.Meldungen); foreach (var k in karten)
        {
            var berge = k.Routen.GroupBy(r => r.Ziel, StringComparer.Ordinal).Where(x => namen.ContainsKey(x.Key)).Select(x => new Reiseberg(x.Key, namen[x.Key].Name, namen[x.Key].Hoehe, x.ToArray(), frueh.Contains(x.Key)) { Breite = namen[x.Key].Breite }).Where(b => Bekannte(b, Weltjahr.Letztes).Count > 0).OrderByDescending(b => Heisst(k.Name, b.Name)).ThenByDescending(b => Wichtig(b)).ThenByDescending(b => b.Hoehe).ToArray();
            if (berge.Length > 0) l.Add(new(k.Ordner, "gegenden.massiv_" + k.Ordner[Massivordner.Length..], k.Name, wo.GetValueOrDefault(k.Ordner, ""), Enumerable.Range(Weltjahr.Erstes, Weltjahr.Letztes - Weltjahr.Erstes + 1).First(j => berge.Any(b => Bekannte(b, j).Count > 0)), berge));
        }
        Gebiete = l.OrderBy(x => Array.IndexOf(Zuerst, x.Karte) is var i and >= 0 ? i : Zuerst.Length).ThenBy(x => Regionen.ToList().IndexOf(x.Region) is var r and >= 0 ? r : int.MaxValue).ThenBy(x => x.Kartenname, StringComparer.Ordinal).ToArray();
    }
    private static JsonDocument Gegenden() { var asm = typeof(Reiseziele).Assembly; using var s = asm.GetManifestResourceStream(asm.GetManifestResourceNames().Single(n => n.EndsWith(".gegenden.json", StringComparison.Ordinal)))!; return JsonDocument.Parse(s); }

    private sealed record Kartenrouten(string Ordner, string Name, Route[] Routen, LadeMeldung[] Meldungen);
    private static readonly Dictionary<string, Kartenrouten[]> Gelesen = new(StringComparer.Ordinal);
    /// <summary>Die Routen aller Karten. Sie ändern sich nicht, solange das Spiel läuft, also wird jede Liste nur einmal gelesen, alle zugleich. Eine kaputte Karte fehlt dann in der Auswahl.</summary>
    private static Kartenrouten[] Lies(string wurzel)
    {
        var pfade = Karten.Ordner(wurzel).SelectMany(o => Directory.GetDirectories(o, Massivordner + "*")).GroupBy(p => Path.GetFileName(p), StringComparer.Ordinal).Select(x => x.First()).Where(p => File.Exists(Path.Combine(p, "massiv.json")) || File.Exists(Path.Combine(p, "routen.json"))).Order(StringComparer.Ordinal).ToArray();
        string schluessel = string.Join("|", pfade.Select(p => p + File.GetLastWriteTimeUtc(Path.Combine(p, "routen.json")).Ticks)); lock (Gelesen) if (Gelesen.TryGetValue(schluessel, out var da)) return da;
        var namen = new Dictionary<string, string>(StringComparer.Ordinal); foreach (string o in Karten.Ordner(wurzel).Select(o => Path.Combine(o, "index.json")).Where(File.Exists)) try { using var d = JsonDocument.Parse(File.ReadAllBytes(o)); if (d.RootElement.ValueKind == JsonValueKind.Array) foreach (var x in d.RootElement.EnumerateArray()) namen.TryAdd(x.GetProperty("ordner").GetString()!, x.GetProperty("name").GetString()!); } catch (Exception e) when (e is JsonException or IOException or KeyNotFoundException) { }
        var l = new Kartenrouten[pfade.Length]; Parallel.For(0, pfade.Length, i => { string ordner = Path.GetFileName(pfade[i]); l[i] = Karte(pfade[i], ordner, namen.GetValueOrDefault(ordner, ordner)); }); lock (Gelesen) Gelesen[schluessel] = l; return l;
    }
    /// <summary>Ist die Liste der Routen kaputt, fehlt der Berg in der Auswahl, und die Startseite sagt, warum (FIX-13, Fund 74).</summary>
    private static Kartenrouten Karte(string pfad, string ordner, string name)
    {
        var b = new LadeBericht(); try { foreach (string d in new[] { "massiv.json", "routen.json" }) if (!File.Exists(Path.Combine(pfad, d))) { b.Fehler(ordner + "/" + d, "laden.fehlt"); return new(ordner, name, Array.Empty<Route>(), b.Meldungen.ToArray()); } var r = Massiv.LiesNurRouten(pfad, b); return new(ordner, name, r, b.Meldungen.Where(m => m.Schwere == Schwere.Fehler).ToArray()); }
        catch (Exception e) when (Abenteuer.Abenteuerkarte.Lesefehler(e)) { Abenteuer.Abenteuerkarte.Warne(b, ordner + "/routen.json", e); return new(ordner, name, Array.Empty<Route>(), b.Meldungen.ToArray()); }
    }
    /// <summary>Der Berg, nach dem die Karte heißt, steht zuerst da: am Denali der Denali und nicht sein Nachbar mit den vielen Wänden.</summary>
    private static bool Heisst(string karte, string berg) => berg.Split(' ', '-').Any(w => w.Length > 1 && w is not ("Mount" or "Peak" or "Monte" or "Mont" or "Cerro" or "Punta" or "Pico" or "Nevado" or "Piz" or "Great" or "Wand" or "von" or "des" or "del" or "der" or "the") && karte.Split(' ', ',', '/', '-').Contains(w, StringComparer.OrdinalIgnoreCase));
    private static int Wichtig(Reiseberg b) => b.Routen.Count(r => r.Wichtig == "A");

    /// <summary>Die Routen, die man in diesem Jahr kennt, die älteste zuerst. Dieselbe Regel wie in der 3D-Ansicht (P168, P335).</summary>
    public static IReadOnlyList<Route> Bekannte(Reiseberg b, int jahr, bool hinunter = false)
    {
        bool bestiegen = b.SchonBis1962 || b.Routen.Any(r => Weltjahr.StandVon(r, jahr) == Routenstand.Bekannt);
        return b.Routen.Where(r => Weltjahr.StandVon(r, jahr, bestiegen) == Routenstand.Bekannt && Waehlbar(r, hinunter)).OrderBy(r => r.Jahr ?? int.MaxValue).ThenBy(r => r.Nr).ToArray();
    }
    /// <summary>Hat sie eine eigene Linie, und geht sie hinauf? Ein üblicher Abstieg wie die East Ledges steht nicht zur Wahl.</summary>
    public static bool Waehlbar(Route r, bool hinunter = false) => r.NurHinunter == hinunter && !r.OhneLinie && r.GleichWie is null && r.Felder.Length > 1 && (r.Linie.Length < 2 || r.Linie[^1].Z > r.Linie[0].Z);

    /// <summary>Von unten nach oben als Zeichnung: zurückgelegter Weg nach rechts, Höhe nach oben, beides von 0 bis 1.</summary>
    public static IReadOnlyList<(double X, double Y)> Profil(Route r, int punkte = 60)
    {
        if (r.Linie.Length < 2) return Array.Empty<(double, double)>(); var s = new double[r.Linie.Length]; for (int i = 1; i < s.Length; i++) s[i] = s[i - 1] + Math.Sqrt(Math.Pow(r.Linie[i].X - r.Linie[i - 1].X, 2) + Math.Pow(r.Linie[i].Y - r.Linie[i - 1].Y, 2)) + 1e-3;
        double tief = r.Linie.Min(p => p.Z), hoch = Math.Max(tief + 1, r.Linie.Max(p => p.Z)); int schritt = Math.Max(1, s.Length / punkte);
        return Enumerable.Range(0, s.Length).Where(i => i % schritt == 0 || i == s.Length - 1).Select(i => (s[i] / s[^1], (r.Linie[i].Z - tief) / (hoch - tief))).ToArray();
    }
}
