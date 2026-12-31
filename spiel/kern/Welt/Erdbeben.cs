using System.Collections.Concurrent;
using System.Text.Json;

namespace MountainMaster.Kern.Welt;

public enum Bebenstaerke : byte { Mittel, Stark }

/// <summary>Ein Erdbeben in einer Großwetterlage. Uhr ist die Stunde des Tages, 0 bis 24. Nachbeben kommen in den Tagen nach einem starken.</summary>
public readonly record struct Beben(string Grosswetterlage, DateOnly Tag, double Uhr, Bebenstaerke Staerke, bool Nachbeben);

/// <summary>
/// Der Kalender der Erdbeben (LAWINEN, L1). Er hängt wie das Wetter nur an der Welt (Saat) und am Datum, wird nie gespeichert und kommt nach dem Laden wieder genauso heraus.
/// Gewürfelt wird je Großwetterlage und Jahr, in beliebiger Reihenfolge. Keine echten Daten und keine echten Orte. Zahlen in daten/erdbeben.json.
/// </summary>
public sealed class Erdbeben
{
    private sealed record Gruppe(string Name, double Stark, double Mittel);

    public long Saat { get; }
    private readonly Dictionary<string, Gruppe> _gruppe = new(StringComparer.Ordinal);
    private readonly int _nachbeben; private readonly double _nachbebenTage;
    private readonly ConcurrentDictionary<(string Lage, int Jahr), Beben[]> _jahre = new();

    public Erdbeben(JsonElement daten, long saat)
    {
        Saat = saat; var n = daten.GetProperty("nachbeben"); _nachbeben = n.GetProperty("zahl").GetInt32(); _nachbebenTage = n.GetProperty("tage").GetDouble();
        foreach (var g in daten.GetProperty("gruppen").EnumerateObject())
        {
            double Je(string was) => g.Value.GetProperty(was).ValueKind == JsonValueKind.Null ? 0 : 1 / g.Value.GetProperty(was).GetDouble(); var gruppe = new Gruppe(g.Name, Je("stark_alle_jahre"), Je("mittel_alle_jahre"));
            foreach (var l in g.Value.GetProperty("grosswetterlagen").EnumerateArray()) _gruppe.Add(l.GetString()!, gruppe);           // doppelt eingetragen ist ein Fehler
        }
    }
    public static Erdbeben Aus(Datenbestand daten, long saat) => new(daten["erdbeben"], saat);

    /// <summary>Wie oft es dort bebt: „hoch“, „mittel“ oder „keine“.</summary>
    public string GruppeVon(string grosswetterlage) => Von(grosswetterlage).Name;
    public IReadOnlyCollection<string> Lagen => _gruppe.Keys;

    /// <summary>Alle Beben vom ersten bis zum letzten Tag, beide mitgezählt, nach der Zeit geordnet.</summary>
    public IReadOnlyList<Beben> Zwischen(string grosswetterlage, DateOnly von, DateOnly bis)
    {
        var g = Von(grosswetterlage); if (bis < von || g.Stark <= 0 && g.Mittel <= 0) return Array.Empty<Beben>();
        List<Beben>? aus = null; for (int j = Math.Max(1, von.Year - 1); j <= bis.Year; j++) foreach (var b in ImJahr(grosswetterlage, g, j)) if (b.Tag >= von && b.Tag <= bis) (aus ??= new()).Add(b);          // Nachbeben vom Dezember reichen in den Januar
        if (aus is null) return Array.Empty<Beben>(); aus.Sort((a, b) => a.Tag != b.Tag ? a.Tag.CompareTo(b.Tag) : a.Uhr.CompareTo(b.Uhr)); return aus;
    }
    private Gruppe Von(string lage) => _gruppe.TryGetValue(lage, out var g) ? g : throw new KeyNotFoundException("Großwetterlage ohne Eintrag in erdbeben.json: " + lage);

    private Beben[] ImJahr(string lage, Gruppe g, int jahr) => _jahre.GetOrAdd((lage, jahr), _ =>
    {
        var r = new Zufall($"beben|{Saat}|{lage}|{jahr}"); var l = new List<Beben>(); var erster = new DateOnly(jahr, 1, 1); int tage = DateTime.IsLeapYear(jahr) ? 366 : 365;
        void Dazu(double zeit, Bebenstaerke s, bool nach) { int tag = (int)Math.Floor(zeit); if (erster.DayNumber + tag > DateOnly.MaxValue.DayNumber) return; l.Add(new Beben(lage, erster.AddDays(tag), (zeit - tag) * 24, s, nach)); }
        // Immer gleich viele Würfe, damit ein starkes Beben die anderen im selben Jahr nicht verschiebt
        bool stark = r.Random() < g.Stark, mittel = r.Random() < g.Mittel; double wann = r.Random() * tage, wannMittel = r.Random() * tage;
        if (stark) { Dazu(wann, Bebenstaerke.Stark, false); for (int i = 0; i < _nachbeben; i++) Dazu(wann + (1 - r.Random()) * _nachbebenTage, Bebenstaerke.Mittel, true); }
        if (mittel) Dazu(wannMittel, Bebenstaerke.Mittel, false); return l.ToArray();
    });
}
