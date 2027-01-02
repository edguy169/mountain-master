using System.Text.Json;

namespace MountainMaster.Kern.Karriere;

/// <summary>Freie Tage, Wert eines Abends und Lohn eines Berufs (P77, P79).</summary>
/// <param name="FreieTage">Freie Tage je Woche.</param>
/// <param name="Abend">So viel eines freien Tages ist ein Abend nach der Arbeit wert.</param>
/// <param name="Lohn">M im Monat, bevor das Land zählt. Bergführer werden nach Tagen bezahlt und haben hier 0.</param>
public sealed record Berufsangabe(string Kennung, int FreieTage, double Abend, int Lohn);

/// <summary>Was fertig geladen und für alle Themen gleich ist: Länder, Berufe, Berge, Jahreszeiten und die vorgefertigten Figuren. Einmal gelesen, danach nur nachgeschlagen.</summary>
public sealed class Karriereregeln
{
    private readonly Dictionary<string, string> _laender = new(StringComparer.Ordinal);
    private readonly Dictionary<string, Berufsangabe> _berufe = new(StringComparer.Ordinal);

    public Datenbestand Daten { get; }
    public Jahreszeiten Jahreszeiten { get; }
    public Bergverzeichnis Berge { get; }
    /// <summary>Wer einen freien Tag auf zwei Sachen aufteilt, bekommt von jeder so viel.</summary>
    public double GeteilterTag { get; }
    /// <summary>Der Wochenplan am Anfang, von Montag bis Sonntag.</summary>
    public IReadOnlyList<Tagesplan> Wochenplan { get; }
    /// <summary>Die vorgefertigten Figuren nach ihrem Namen, wie sie in figuren_alt.json und figuren_neu.json stehen (P209).</summary>
    public IReadOnlyDictionary<string, JsonElement> Figuren { get; }
    public IReadOnlyCollection<string> Berufe => _berufe.Keys;

    public Karriereregeln(Datenbestand daten)
    {
        Daten = daten;
        var d = daten["karriere"];
        foreach (var p in d.GetProperty("laender").EnumerateObject()) _laender[p.Name] = p.Value.GetString()!;
        foreach (var p in d.GetProperty("berufe").EnumerateObject())
            _berufe[p.Name] = new Berufsangabe(p.Name, p.Value.GetProperty("freie_tage").GetInt32(), p.Value.GetProperty("abend").GetDouble(), p.Value.GetProperty("lohn_im_monat").GetInt32());
        GeteilterTag = d.GetProperty("geteilter_tag").GetDouble();
        var w = d.GetProperty("wochenplan_am_anfang");
        Tagesplan Lies(string name) => new(new Tat(w.GetProperty(name).GetProperty("was").GetString()!, w.GetProperty(name).GetProperty("angabe").GetString()!));
        Wochenplan = Enumerable.Repeat(Lies("abend"), 5).Append(Lies("samstag")).Append(Lies("sonntag")).ToArray();
        Jahreszeiten = new Jahreszeiten(daten["jahreszeiten"]);
        Berge = new Bergverzeichnis(daten["massivliste"], daten["abenteuer"]);
        var figuren = new Dictionary<string, JsonElement>(StringComparer.Ordinal);
        foreach (string datei in new[] { "figuren_alt", "figuren_neu" })
            foreach (var f in daten[datei].GetProperty("figuren").EnumerateArray()) figuren[f.GetProperty("name").GetString()!] = f;
        Figuren = figuren;
        _expedition = new(() => Expeditionsberge(daten["fern"].GetProperty("expedition"), daten["lager_und_huetten"]));
    }

    private readonly Lazy<HashSet<string>> _expedition;
    /// <summary>
    /// Auf diesen Berg geht man mit Lagern: ab 4.850 m, wenn keine Hütte in der Nähe steht, und alles ab 6.500 m. Danach richten sich Planung, Geld und die fernen Touren gemeinsam.
    /// </summary>
    public bool IstExpedition(string ziel) => _expedition.Value.Contains(ziel);
    /// <summary>Eins der 20 Abenteuer ohne Klettern (P46).</summary>
    public static bool IstAbenteuer(string ziel) => ziel.StartsWith("ADV_", StringComparison.Ordinal);
    /// <summary>Was als Fahrt zu diesem Berg üblich ist.</summary>
    public Fahrtart Fahrtart(string ziel) => IstAbenteuer(ziel) ? Karriere.Fahrtart.Abenteuer : IstExpedition(ziel) ? Karriere.Fahrtart.Expedition : Karriere.Fahrtart.Tour;

    private HashSet<string> Expeditionsberge(JsonElement d, JsonElement lager)
    {
        const double Immer = 6500;
        double ab = d.GetProperty("ab_hoehe").GetDouble(), km = d.GetProperty("huette_im_umkreis_km").GetDouble();
        var mit = d.GetProperty("mit_huette_auch").EnumerateArray().Select(x => x.GetString()!).ToHashSet(StringComparer.Ordinal);
        foreach (var l in lager.EnumerateArray())
            if (l.GetProperty("camp_type").GetString() is "HUT" or "BIVOUAC_HUT" or "PERMANENT_SHELTER") mit.UnionWith((l.GetProperty("objective_ids").GetString() ?? "").Split(';', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries));
        var huetten = mit.Select(Berge.Finde).OfType<Berginfo>().Where(b => b.Hoehe >= ab - 1000).ToArray();
        return Berge.Alle.Where(b => !IstAbenteuer(b.Id) && (b.Hoehe >= Immer || b.Hoehe >= ab && !huetten.Any(h => Math.Abs(h.Breite - b.Breite) < 1 && Zeit.Reiseregeln.Luftlinie(b.Breite, b.Laenge, h.Breite, h.Laenge) <= km))).Select(b => b.Id).ToHashSet(StringComparer.Ordinal);
    }

    /// <summary>Der deutsche Name eines Landes, so steht er in den meisten Dateien in daten/. Die Kletterer tragen das Kürzel, etwa GERMAN.</summary>
    public string LandDeutsch(string land) => _laender[land];
    public Berufsangabe Beruf(string kennung) => _berufe.TryGetValue(kennung, out var b) ? b : throw new KeyNotFoundException("Diesen Beruf gibt es nicht: " + kennung);
}
