using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace MountainMaster.Kern.Welt;

/// <summary>Was ein Beben am Berg anrichtet, je Stärke (LAWINEN L6, daten/erdbeben.json).</summary>
public sealed class Bebenregeln
{
    /// <param name="Hang">Chance je Lawinenstufe, dass ein Hang abgeht.</param>
    /// <param name="Eis">Chance, dass ein Eisabbruch bricht.</param>
    /// <param name="SteinTage">Es fallen so viele Steine wie sonst in so vielen Tagen.</param>
    /// <param name="Sturz">Chance, dass jemand ohne Seil aus dem steilen Fels fällt.</param>
    /// <param name="Weiter">Um so viele Stufen weiter laufen die Lawinen aus.</param>
    /// <param name="PauseTage">So lange bleibt eine Expedition danach unten.</param>
    public sealed record Werte(double[] Hang, double Eis, double SteinTage, double Sturz, int Weiter, int PauseTage);
    private readonly Werte _mittel, _stark;
    public double SturzAbGrad { get; }
    /// <summary>So steil muss die Linie vom Anfang noch fallen, wenn eine sehr große noch eine Stufe weiter läuft, als Höhe durch Strecke.</summary>
    public double Auslauf { get; }
    public double EisabbruchM { get; }
    /// <summary>So viele Tage nach einem starken Beben werden die Hubschrauber in den Tälern gebraucht, und so oft ist trotzdem einer frei (AUFTRAG_LAWINEN Teil 2, Punkt 3).</summary>
    public int HubschrauberTage { get; }
    public double HubschrauberMal { get; }
    private readonly double _abbruch, _vorsichtig, _waghalsig;

    public Bebenregeln(Datenbestand daten)
    {
        var d = daten["erdbeben"].GetProperty("am_berg"); Werte W(string n) { var w = d.GetProperty(n); return new(w.GetProperty("hang").EnumerateArray().Select(x => x.GetDouble()).ToArray(), w.GetProperty("eis").GetDouble(), w.GetProperty("stein_tage").GetDouble(), w.GetProperty("sturz").GetDouble(), w.GetProperty("stufen_weiter").GetInt32(), w.GetProperty("pause_tage").GetInt32()); }
        _mittel = W("mittel"); _stark = W("stark"); SturzAbGrad = d.GetProperty("sturz_ab_grad").GetDouble(); Auslauf = Math.Tan(d.GetProperty("auslauf_ueber_sehr_gross_grad").GetDouble() * Math.PI / 180); EisabbruchM = d.GetProperty("eisabbruch_m").GetDouble();
        var na = daten["expeditionen"].GetProperty("beben"); HubschrauberTage = na.GetProperty("hubschrauber_tage").GetInt32(); HubschrauberMal = na.GetProperty("hubschrauber_mal").GetDouble(); var a = na.GetProperty("abbruch"); _abbruch = a.GetProperty("sonst").GetDouble(); _vorsichtig = a.GetProperty("vorsichtig").GetDouble(); _waghalsig = a.GetProperty("waghalsig").GetDouble();
    }
    public Werte Von(Bebenstaerke s) => s == Bebenstaerke.Stark ? _stark : _mittel;
    /// <summary>So oft bricht ein Team nach einem starken Beben ab, je nach Vorsicht dessen, der führt. Nach einem mittleren geht es weiter.</summary>
    public double BrichtAb(Bebenstaerke s, bool vorsichtig, bool waghalsig) => s != Bebenstaerke.Stark ? 0 : vorsichtig ? _vorsichtig : waghalsig ? _waghalsig : _abbruch;
}

/// <summary>
/// Was ein Beben an diesem Berg ausgelöst hat. Alle Teams erleben dasselbe Beben, aber ihre Uhren kommen nacheinander dort an, deshalb steht es hier und im Spielstand (LAWINEN L6).
/// </summary>
public sealed class Bebenstand
{
    public required Beben Was { get; init; }
    /// <summary>Die Hänge, die abgegangen sind, mit ihrer Stufe in dieser Minute. So viele hört und sieht man.</summary>
    public SortedDictionary<uint, Lawinenstufe> Haenge { get; } = new();
    /// <summary>So viele Eisabbrüche sind gebrochen.</summary>
    public int Eisabbrueche { get; set; }
    public DateTime Um => Wann(Was);
    public static DateTime Wann(Beben b) => b.Tag.ToDateTime(TimeOnly.MinValue).AddHours(b.Uhr);

    internal JsonObject Speichern() => new() { ["lage"] = Was.Grosswetterlage, ["tag"] = Was.Tag.DayNumber, ["uhr"] = Was.Uhr, ["stark"] = Was.Staerke == Bebenstaerke.Stark, ["nach"] = Was.Nachbeben, ["eis"] = Eisabbrueche, ["haenge"] = new JsonObject(Haenge.Select(p => KeyValuePair.Create(p.Key.ToString(CultureInfo.InvariantCulture), (JsonNode?)(int)p.Value))) };
    internal static Bebenstand Laden(JsonObject o)
    {
        var s = new Bebenstand { Was = new Beben(o["lage"]!.GetValue<string>(), DateOnly.FromDayNumber(o["tag"]!.GetValue<int>()), o["uhr"]!.GetValue<double>(), o["stark"]!.GetValue<bool>() ? Bebenstaerke.Stark : Bebenstaerke.Mittel, o["nach"]!.GetValue<bool>()), Eisabbrueche = o["eis"]!.GetValue<int>() };
        foreach (var (h, x) in o["haenge"]!.AsObject()) s.Haenge[uint.Parse(h, CultureInfo.InvariantCulture)] = (Lawinenstufe)x!.GetValue<int>(); return s;
    }
}
