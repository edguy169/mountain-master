using System.Text.Json;

namespace MountainMaster.Kern.Welt;

/// <summary>Ein Modell aus daten/ausruestung.json. Zu haben ist es von <see cref="KaufbarAb"/> bis <see cref="KaufbarBis"/> (null heißt bis heute).</summary>
public sealed record Modell(string Id, string TextSchluessel, int KaufbarAb, int? KaufbarBis, double Kg, double Preis, int? AuslaufAb, double? AuslaufPreis, JsonElement Werte)
{
    public bool GibtEs(int jahr) => jahr >= KaufbarAb && (KaufbarBis is null || jahr <= KaufbarBis);
}

/// <summary>Ein Teil der Ausrüstung mit seinen Modellen, das älteste zuerst.</summary>
public sealed record Ausruestungsteil(string Id, string TextSchluessel, bool FuerJeden, string Klasse, int HaeltJahre, IReadOnlyList<Modell> Modelle);

/// <summary>Alle Ausrüstung (P139, P140), einmal aus den Daten gebaut. Was es in einem Jahr gibt, sagt <see cref="Weltjahr"/>.</summary>
public sealed class Ausruestung
{
    // Kennung und Text je Teil und Modell. Im Code steht kein Text, nur der Schlüssel.
    private static readonly Dictionary<string, (string Id, string Text)> Teilnamen = new(StringComparer.Ordinal)
    {
        ["Seil"] = ("seil", "welt.teil_seil"),
        ["Steigeisen"] = ("steigeisen", "welt.teil_steigeisen"),
        ["Eispickel"] = ("pickel", "welt.teil_pickel"),
        ["Eisgeräte, ein Paar"] = ("eisgeraete", "welt.teil_eisgeraete"),
        ["Helm"] = ("helm", "welt.teil_helm"),
        ["Felssicherung"] = ("felssicherung", "welt.teil_felssicherung"),
        ["Steigklemmen"] = ("steigklemmen", "welt.teil_steigklemmen"),
        ["Nachzugsystem"] = ("nachzug", "welt.teil_nachzug"),
        ["Trittleitern und großer Hakenvorrat"] = ("trittleitern", "welt.teil_trittleitern"),
        ["Biwaksack"] = ("biwaksack", "welt.teil_biwaksack"),
        ["Schlafsack für Biwaks"] = ("schlafsack", "welt.teil_schlafsack"),
        ["Schlafplatz in der Wand"] = ("schlafplatz", "welt.teil_schlafplatz"),
        ["Suchgerät für Lawinen"] = ("suchgeraet", "welt.teil_suchgeraet"),
    };

    private static readonly Dictionary<string, string> Modellnamen = new(StringComparer.Ordinal)
    {
        ["seil_1963"] = "welt.geraet_seil_1963",
        ["seil_1980"] = "welt.geraet_seil_1980",
        ["seil_2000"] = "welt.geraet_seil_2000",
        ["steigeisen"] = "welt.geraet_steigeisen",
        ["pickel"] = "welt.geraet_pickel",
        ["eis_1963"] = "welt.geraet_eis_1963",
        ["eis_1970"] = "welt.geraet_eis_1970",
        ["helm"] = "welt.geraet_helm",
        ["fels_1963"] = "welt.geraet_fels_1963",
        ["fels_1970"] = "welt.geraet_fels_1970",
        ["fels_1980"] = "welt.geraet_fels_1980",
        ["fels_2000"] = "welt.geraet_fels_2000",
        ["steigklemmen"] = "welt.geraet_steigklemmen",
        ["nachzug"] = "welt.geraet_nachzug",
        ["trittleitern"] = "welt.geraet_trittleitern",
        ["biwaksack"] = "welt.geraet_biwaksack",
        ["daune"] = "welt.geraet_daune",
        ["kunstfaser"] = "welt.geraet_kunstfaser",
        ["haengematte"] = "welt.geraet_haengematte",
        ["portaledge"] = "welt.geraet_portaledge",
        ["portaledge_sturm"] = "welt.geraet_portaledge_sturm",
        ["such_1980"] = "welt.geraet_such_1980",
        ["such_2000"] = "welt.geraet_such_2000",
    };

    public IReadOnlyList<Ausruestungsteil> Teile { get; }
    private readonly Dictionary<string, Ausruestungsteil> _nachId;
    private readonly Dictionary<string, Modell> _modelle;

    public Ausruestung(JsonElement daten)
    {
        var teile = new List<Ausruestungsteil>();
        foreach (var t in daten.GetProperty("teile").EnumerateArray())
        {
            var (id, text) = Teilnamen[t.GetProperty("teil").GetString()!];
            var modelle = t.GetProperty("modelle").EnumerateArray().Select(m => new Modell(m.GetProperty("id").GetString()!, Modellnamen[m.GetProperty("id").GetString()!],
                m.GetProperty("kaufbar_ab").GetInt32(), Zahl(m, "kaufbar_bis"), m.GetProperty("kg").GetDouble(), m.GetProperty("preis").GetDouble(), Zahl(m, "auslauf_ab"),
                m.GetProperty("auslauf_preis") is { ValueKind: JsonValueKind.Number } p ? p.GetDouble() : null, m.GetProperty("werte").Clone())).OrderBy(m => m.KaufbarAb).ToArray();
            teile.Add(new Ausruestungsteil(id, text, t.GetProperty("wem").GetString() != "team", t.GetProperty("klasse").GetString()!, t.GetProperty("haelt_jahre").GetInt32(), modelle));
        }
        Teile = teile;
        _nachId = teile.ToDictionary(t => t.Id, StringComparer.Ordinal);
        _modelle = teile.SelectMany(t => t.Modelle).ToDictionary(m => m.Id, StringComparer.Ordinal);
    }

    private static int? Zahl(JsonElement e, string name) => e.GetProperty(name) is { ValueKind: JsonValueKind.Number } v ? v.GetInt32() : null;

    public Ausruestungsteil Teil(string id) => _nachId[id];
    public Modell Modell(string id) => _modelle[id];
}
