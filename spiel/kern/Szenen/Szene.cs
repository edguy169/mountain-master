using System.Text.Json.Nodes;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Notfall;

namespace MountainMaster.Kern.Szenen;

/// <summary>Ein Knopf in einer Szene.</summary>
/// <param name="Nr">Nummer in der Frage der Tour, -1 wenn es heute nicht geht. Dann ist der Knopf grau, und <paramref name="Grund"/> sagt warum.</param>
/// <param name="Was">Was man tut, Schlüssel entscheiden.was_.</param>
/// <param name="Dauer">So lange dauert dieser Schritt selbst, in Worten. Wie lange es bis oben dauert, steht einmal in <see cref="Szene.BisZiel"/>.</param>
/// <param name="Eigentlich">Was die anderen oder er selbst dabei wirklich tun, wenn es um „mit den anderen“ oder „ohne sie“ geht (FIX-14, Punkt 25).</param>
/// <param name="EssenFehlt">Das Essen reicht nicht bis oben, davor warnt die eigene Figur.</param>
/// <param name="Meinung">Was der eigene Kletterer davon hält.</param>
/// <param name="Rat">Das täte er von sich aus.</param>
/// <param name="Ja">Antwort an ein anderes Team, das etwas will (S4.6).</param>
/// <param name="Hilfe">Geht es um jemanden in Not, was man für ihn tut. <paramref name="Art"/> zählt dann nicht.</param>
public sealed record Szenenwahl(int Nr, Was Art, string Was, TextRef? Dauer, string? Meinung, bool Rat = false, string? Grund = null, Nothandlung? Hilfe = null, bool? Ja = null, bool EssenFehlt = false, string? Eigentlich = null)
{
    public bool Geht => Nr >= 0;
    internal static JsonNode? Lueck(TextRef? t) => t is null || t.Werte.Count == 0 ? null : t.Werte.Count == 1 && t.Werte.TryGetValue("zahl", out string? z) ? z : new JsonObject(t.Werte.Select(x => KeyValuePair.Create(x.Key, (JsonNode?)x.Value)));
    internal static TextRef? LiesText(JsonNode? schluessel, JsonNode? werte) => schluessel?.GetValue<string>() is { } d ? werte is JsonObject o ? new TextRef(d, o.ToDictionary(x => x.Key, x => x.Value!.GetValue<string>(), StringComparer.Ordinal)) : werte?.GetValue<string>() is { } z ? TextRef.Von(d, ("zahl", z)) : TextRef.Von(d) : null;
    internal JsonArray Speichern() => new(Nr, (int)Art, Was, Dauer?.Schluessel, Lueck(Dauer), Meinung, Rat, Grund, (int?)Hilfe, Ja, EssenFehlt, Eigentlich);
    internal static Szenenwahl Laden(JsonNode n) { var a = n.AsArray(); return new(a[0]!.GetValue<int>(), (Was)a[1]!.GetValue<int>(), a[2]!.GetValue<string>(), LiesText(a[3], a[4]), a[5]?.GetValue<string>(), a[6]!.GetValue<bool>(), a[7]?.GetValue<string>(), a.Count > 8 && a[8] is { } h ? (Nothandlung)h.GetValue<int>() : null, a.Count > 9 ? a[9]?.GetValue<bool>() : null, a.Count > 10 && a[10]!.GetValue<bool>(), a.Count > 11 ? a[11]?.GetValue<string>() : null); }
}

/// <summary>
/// Eine Szene (P167): was gerade ist, höchstens vier Sätze, und was man tun kann. Ohne Auswahl geht es mit "Weiter" weiter.
/// </summary>
public sealed class Szene
{
    public required int Nr { get; init; }
    public required DateOnly Tag { get; init; }
    /// <summary>Uhrzeit, 0 bis unter 24. Gezeigt wird die volle Stunde (P38).</summary>
    public required double Uhr { get; init; }
    public required int Feld { get; init; }
    /// <summary>Nummer eines Orts, sonst -1 minus Feld.</summary>
    public required int Ort { get; init; }
    /// <summary>Not am Berg, sie bekommt den roten Streifen.</summary>
    public bool Notfall { get; init; }
    /// <summary>Was seit der letzten Szene war und was aus der Wahl geworden ist, der Reihe nach.</summary>
    public IReadOnlyList<Satz> Ergebnis { get; init; } = Array.Empty<Satz>();
    /// <summary>Was jetzt ist, das Wichtigste zuerst.</summary>
    public IReadOnlyList<Satz> Jetzt { get; init; } = Array.Empty<Satz>();
    /// <summary>Was die anderen dazu sagen, je mit Bild über der Auswahl.</summary>
    public IReadOnlyList<Satz> Gesagt { get; init; } = Array.Empty<Satz>();
    public IReadOnlyList<Szenenwahl> Wahlen { get; internal set; } = Array.Empty<Szenenwahl>();
    /// <summary>Wie lange es bis zum Ziel noch dauert, mit den Nächten. Steht einmal über den Möglichkeiten.</summary>
    public TextRef? BisZiel { get; internal set; }
    /// <summary>Hat der Kletterer sie allein erledigt, weil der Spieler überspringt?</summary>
    public bool Uebersprungen { get; init; }
    /// <summary>Nummer in <see cref="Wahlen"/>, was der Spieler genommen hat.</summary>
    public int? Gewaehlt { get; internal set; }

    /// <summary>Alles, was in ihr erzählt wird. Das sind höchstens vier Sätze (P39).</summary>
    public IEnumerable<Satz> Saetze => Ergebnis.Concat(Jetzt).Concat(Gesagt);
    public DateTime Zeit => Tag.ToDateTime(TimeOnly.MinValue).AddHours(Uhr);

    private static JsonArray L(IEnumerable<Satz> s) => new(s.Select(x => (JsonNode?)x.Speichern()).ToArray());
    private static Satz[] L(JsonNode? n) => n!.AsArray().Select(x => Satz.Laden(x!)).ToArray();
    internal JsonObject Speichern()
    {
        var o = new JsonObject { ["nr"] = Nr, ["tag"] = Tag.DayNumber, ["uhr"] = Uhr, ["feld"] = Feld, ["ort"] = Ort, ["vorher"] = L(Ergebnis), ["jetzt"] = L(Jetzt), ["gesagt"] = L(Gesagt) };
        if (Notfall) o["not"] = true; if (BisZiel is { } bz) o["bis_ziel"] = new JsonArray(bz.Schluessel, Szenenwahl.Lueck(bz)); if (Uebersprungen) o["ueber"] = true; if (Gewaehlt is { } g) o["wahl"] = g; if (Wahlen.Count > 0) o["wahlen"] = new JsonArray(Wahlen.Select(w => (JsonNode?)w.Speichern()).ToArray()); return o;
    }
    internal static Szene Laden(JsonNode o) => new()
    {
        Nr = o["nr"]!.GetValue<int>(), Tag = DateOnly.FromDayNumber(o["tag"]!.GetValue<int>()), Uhr = o["uhr"]!.GetValue<double>(), Feld = o["feld"]!.GetValue<int>(), Ort = o["ort"]!.GetValue<int>(), Ergebnis = L(o["vorher"]), Jetzt = L(o["jetzt"]), Gesagt = L(o["gesagt"]),
        Notfall = o["not"] is not null, BisZiel = o["bis_ziel"] is JsonArray bz ? Szenenwahl.LiesText(bz[0], bz[1]) : null, Uebersprungen = o["ueber"] is not null, Gewaehlt = o["wahl"]?.GetValue<int>(), Wahlen = o["wahlen"] is JsonArray w ? w.Select(x => Szenenwahl.Laden(x!)).ToArray() : Array.Empty<Szenenwahl>(),
    };
}

/// <summary>Eine Entscheidung, die der Kletterer allein getroffen hat, und warum (P36). Der Grund ist ein Schlüssel szene.grund_.</summary>
public sealed record Alleingang(DateOnly Tag, double Uhr, int Feld, Was Was, string Grund);
