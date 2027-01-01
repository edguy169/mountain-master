using System.Text.Json;
using System.Text.Json.Nodes;
using MountainMaster.Kern.Bewegung;

namespace MountainMaster.Kern.Leiten;

/// <summary>Die sechs Arten einer Expedition aus der Planung (Konzept, "Expedition und Stil"). Was daraus am Berg wirklich wurde, rechnet der Wert der Tour (P126).</summary>
public enum Expeditionsart : byte { Belagerung, Unterstuetzt, Selbststaendig, Alpinstil, Allein, AlleinOhneSeil }

/// <summary>Als was jemand dabei war (P189). Wer das Gipfelteam führte, steht bei <see cref="Gipfelgang.Chef"/>.</summary>
public enum Tourrolle : byte { Teilnehmer, Leiter, Hochtraeger, Traeger, Gast }

/// <summary>Womit man über ein Stück gekommen ist.</summary>
public enum Fortbewegung : byte
{
    Gehen,
    /// <summary>Mit den Händen geklettert, niemand hat sich an einem Haken hochgezogen. Haken zum Sichern sind erlaubt.</summary>
    Frei,
    /// <summary>An Haken oder Trittleitern hochgezogen, auch wenn es nur eine Stelle war.</summary>
    MitHaken,
    AmFixseil,
    Abseilen,
    /// <summary>Hinübergependelt (P346), auch das ist nicht frei (P47).</summary>
    Pendeln,
}

/// <summary>Wer das Fixseil gelegt hat, an dem man hing.</summary>
public enum Fixseilherkunft : byte { Keins, Eigenes, Fremdes }

/// <summary>Jemand, der auf der Tour dabei war.</summary>
/// <param name="Kletterer">Nummer in der Kartei.</param>
public sealed record Tourteilnehmer(int Kletterer, Tourrolle Rolle);

/// <summary>
/// Ein Stück Weg, das eine Seilschaft wirklich zurückgelegt hat, eine Stelle von rund 100 m. Kam sie nicht durch, ist <see cref="Geschafft"/> falsch, dann zählen Haken und Höhe trotzdem.
/// </summary>
public sealed record Tourstueck
{
    /// <summary>Wer dabei war, der Vorsteiger zuerst.</summary>
    public required int[] Leute { get; init; }
    public required DateOnly Tag { get; init; }
    /// <summary>Uhrzeit am Anfang, 0 bis unter 24.</summary>
    public required double Uhr { get; init; }
    /// <summary>Stunden samt Fehlversuchen, ohne Rast und Biwak.</summary>
    public required double Stunden { get; init; }
    /// <summary>Die Felder in der Reihenfolge, in der sie gegangen wurden.</summary>
    public required int[] Felder { get; init; }
    /// <summary>Kennung der Route oder der eigenen Linie, zu der das Stück gehört, sonst null.</summary>
    public string? Linie { get; init; }
    public bool Abwaerts { get; init; }
    public required Fortbewegung Art { get; init; }
    public Seilart Seil { get; init; }
    /// <summary>Schwerster Feldwert darin, 0 bis 10.</summary>
    public int Wert { get; init; }
    /// <summary>Wer dabei Sauerstoff aus der Flasche nahm.</summary>
    public int[] MitFlasche { get; init; } = Array.Empty<int>();
    public Fixseilherkunft Fixseil { get; init; }
    /// <summary>Neu gelegte Stücke Fixseil zu 50 m.</summary>
    public int FixseilGelegt { get; init; }
    /// <summary>Trugen Hochträger auf diesem Stück oder haben sie hier vorher Lasten hochgebracht?</summary>
    public bool MitHochtraegern { get; init; }
    /// <summary>Haken, die stecken blieben, ohne Bohrhaken.</summary>
    public double Haken { get; init; }
    /// <summary>Neu gesetzte Bohrhaken, die an den Ständen nicht mitgezählt (P193).</summary>
    public double Bohrhaken { get; init; }
    public double BohrhakenAmStand { get; init; }
    public int Fehlversuche { get; init; }
    public bool Geschafft { get; init; } = true;
    /// <summary>Höchster Punkt in Metern, den sie auf diesem Stück erreicht haben.</summary>
    public required double HoechsterPunkt { get; init; }
}

/// <summary>Jemand stand auf einem Gipfel.</summary>
/// <param name="Ort">Nummer des Gipfels in <see cref="Welt.Gelaende"/>.Orte.</param>
/// <param name="Leute">Wer oben war.</param>
/// <param name="Chef">Wer das Gipfelteam geführt hat, null ohne Chef.</param>
public sealed record Gipfelgang(int Ort, int Feld, DateOnly Tag, double Uhr, int[] Leute, int? Chef);

/// <summary>Eine Lawine, die jemanden dieser Tour erfasst hat (LAWINEN L5 Punkt 8, P239).</summary>
/// <param name="Gewarnt">Wer vorher lieber gewartet hätte oder umgekehrt wäre und den Hang erkannt hatte.</param>
public sealed record Tourlawine(DateOnly Tag, double Uhr, Bewegung.Lawinenhergang Was, int[] Gewarnt);

/// <summary>Was einem Menschen zugestoßen ist.</summary>
public enum Vorfallart : byte { Leicht, Mittel, Schwer, SehrSchwer, Erfroren, Tot, Vermisst, Gerettet }

/// <param name="Ursache">Bei einem Toten, woran er starb.</param>
/// <param name="Grund">Nach einem Sturz, womit er anfing (FIX-12). Bei allem anderen Keiner.</param>
/// <param name="Halt">Nach einem Sturz, was ihn hielt oder warum ihn nichts hielt.</param>
/// <param name="TiefeM">So tief fiel er, in Metern, sonst 0.</param>
public sealed record Tourvorfall(int Kletterer, Vorfallart Art, int Feld, DateOnly Tag, double Uhr, Todesursache Ursache = Todesursache.Keine, Bewegung.Sturzgrund Grund = Bewegung.Sturzgrund.Keiner, Bewegung.Sturzhalt Halt = Bewegung.Sturzhalt.Keiner, double TiefeM = 0);

/// <summary>Wer in einem Lager, in der Hütte oder unten war, von wann bis wann. Wer zwischen zwei Gipfeln am Ausgangspunkt war, hat keine Überschreitung gemacht (P316).</summary>
/// <param name="AmAusgangspunkt">Basislager, Hütte im Tal oder Zeltplatz, an dem die Tour begann.</param>
public sealed record Tourrast(int[] Leute, int Feld, DateOnly Von, double VonUhr, DateOnly Bis, double BisUhr, bool AmAusgangspunkt, bool Biwak);

/// <summary>
/// Was auf einer Tour passiert ist, der Reihe nach (Auftrag S4). S4a schreibt mit, S4.5 rechnet daraus den Wert der Tour, der Bericht am Ende liest es auch.
/// Es gibt ihn nur für die laufende Tour. Danach bleibt bei allen anderen nur das Ergebnis übrig (P145).
/// </summary>
public sealed class Tourverlauf
{
    /// <summary>Ordner der Gegend wie in massive/index.json.</summary>
    public required string Gegend { get; init; }
    public required DateOnly Beginn { get; init; }
    /// <summary>Uhrzeit, zu der sie am Ausgangspunkt losgehen wollten. Wann sie wirklich losgingen, sagt <see cref="Los"/>.</summary>
    public double BeginnUhr { get; init; }
    /// <summary>Feld, an dem sie losgehen (Basislager, Hütte, Zeltplatz).</summary>
    public required int Ausgangspunkt { get; init; }
    /// <summary>Was geplant war. Was wirklich passiert ist, steht in den Stücken.</summary>
    public Expeditionsart Geplant { get; init; } = Expeditionsart.Alpinstil;
    /// <summary>Stand der Schalter "Frei" beim Start auf an (P126)?</summary>
    public bool FreiGeplant { get; init; }
    /// <summary>Hat eine Expedition diese Tour ausgerichtet? Dann hat sie immer einen Leiter, auch zu zweit (P189).</summary>
    public bool Expedition { get; init; }
    /// <summary>Ziel laut Plan: Gipfel als Nummer in Orte und die Kennung von Route oder Linie, je null wenn egal. Die Linie trägt die Tour beim Losgehen ein, danach ändert sie niemand mehr (P340).</summary>
    public int? Zielgipfel { get; init; }
    public string? Ziellinie { get; set; }

    /// <summary>So viele Tage haben sie vom Ausgangspunkt aus geschaut, statt loszugehen. In <see cref="Vorher"/> steht, was vor diesem Beginn schon vergangen ist, etwa bei einer Erkundung.</summary>
    public int Geschaut { get; set; }
    public (int Gewartet, int Erkundet) Vorher { get; init; }

    public List<Tourteilnehmer> Teilnehmer { get; } = new();
    public List<Tourstueck> Stuecke { get; } = new();
    public List<Gipfelgang> Gipfel { get; } = new();
    public List<Tourvorfall> Vorfaelle { get; } = new();
    public List<Tourrast> Rasten { get; } = new();
    /// <summary>Wer von hier aus einem anderen Team in Not geholfen hat (P116).</summary>
    public SortedSet<int> Geholfen { get; } = new();
    /// <summary>Jede Lawine, die sie erfasst hat, mit allem, was man danach darüber erzählen kann.</summary>
    public List<Tourlawine> Lawinen { get; } = new();
    /// <summary>Was die anderen draußen erfuhren, taten und glaubten: wer vermisst wurde, wo man suchte, was man fand. Am Berg weiß davon nur, wer Funk oder ein Telefon hat (RETTUNG Punkt 6).</summary>
    public List<Draussen> Draussen { get; } = new();
    /// <summary>Sind sie wegen eines Bebens umgekehrt?</summary>
    public bool NachBebenHeim { get; set; }

    /// <summary>Wann alle wieder unten oder tot waren, null solange die Tour läuft.</summary>
    public (DateOnly Tag, double Uhr)? Ende { get; set; }
    public bool Fertig => Ende is not null;

    // ---- Nachsehen --------------------------------------------------------------------------------------------------------------------------

    /// <summary>Wann sie wirklich losgingen. Wer unten wartet, ist noch nicht unterwegs. null, solange sie noch dort sind.</summary>
    public (DateOnly Tag, double Uhr)? Los => Aufbruch ?? (Stuecke.Count == 0 ? null : (Stuecke[0].Tag, Stuecke[0].Uhr));
    /// <summary>Wann der Spieler losgehen wollte. Ab da zählt die Tour, auch wenn sie danach noch tagelang am Ausgangspunkt bleiben (FIX-13, Fund 33).</summary>
    public (DateOnly Tag, double Uhr)? Aufbruch { get; set; }
    /// <summary>So viele Tage waren sie unten, bevor es losging: gewartet und erkundet, getrennt.</summary>
    public (int Gewartet, int Erkundet) Unten(DateOnly heute) => (Vorher.Gewartet + Math.Max(0, (Los?.Tag ?? heute).DayNumber - Beginn.DayNumber - Geschaut), Vorher.Erkundet + Geschaut);
    /// <summary>Stunden seit dem Beginn, an dem sie unten bereit waren.</summary>
    public double Seit(DateOnly tag, double uhr) => (tag.DayNumber - Beginn.DayNumber) * 24 + uhr - BeginnUhr;
    /// <summary>Der höchste Punkt, den jemand erreicht hat, null wenn er nicht losging.</summary>
    public double? HoechsterPunkt(int kletterer) { double? h = null; foreach (var s in Stuecke) if (Array.IndexOf(s.Leute, kletterer) >= 0) h = Math.Max(h ?? double.MinValue, s.HoechsterPunkt); return h; }
    public double? HoechsterPunkt() => Stuecke.Count == 0 ? null : Stuecke.Max(s => s.HoechsterPunkt);
    /// <summary>Wer auf diesem Gipfel stand.</summary>
    public IReadOnlyCollection<int> Oben(int ort) => Gipfel.Where(g => g.Ort == ort).SelectMany(g => g.Leute).ToHashSet();
    public IEnumerable<int> Tote => Vorfaelle.Where(v => v.Art == Vorfallart.Tot).Select(v => v.Kletterer).Distinct();
    public IEnumerable<int> Verletzte => Vorfaelle.Where(v => v.Art <= Vorfallart.Erfroren).Select(v => v.Kletterer).Distinct();
    public int Hochtraeger => Teilnehmer.Count(t => t.Rolle == Tourrolle.Hochtraeger);
    public int? Leiter => Teilnehmer.FirstOrDefault(t => t.Rolle == Tourrolle.Leiter)?.Kletterer;
    /// <summary>Die Stücke, die jemand selbst gegangen ist, in der Reihenfolge der Zeit.</summary>
    public IEnumerable<Tourstueck> Von(int kletterer) => Stuecke.Where(s => Array.IndexOf(s.Leute, kletterer) >= 0);

    // ---- Spielstand -------------------------------------------------------------------------------------------------------------------------

    private sealed record Abbild(string Gegend, DateOnly Beginn, double BeginnUhr, int Ausgangspunkt, Expeditionsart Geplant, bool FreiGeplant, bool Expedition, int? Zielgipfel, string? Ziellinie,
        List<Tourteilnehmer> Teilnehmer, List<Tourstueck> Stuecke, List<Gipfelgang> Gipfel, List<Tourvorfall> Vorfaelle, List<Tourrast> Rasten, DateOnly? EndeTag, double EndeUhr, int Geschaut = 0, int VorherGewartet = 0, int VorherErkundet = 0);

    public JsonObject Speichern()
    {
        var o = Abgebildet();
        if (Lawinen.Count > 0) o["Lawinen"] = JsonSerializer.SerializeToNode(Lawinen);
        if (Draussen.Count > 0) o["Draussen"] = JsonSerializer.SerializeToNode(Draussen);
        if (Aufbruch is { } ab) o["Aufbruch"] = new JsonArray(ab.Tag.DayNumber, ab.Uhr);
        if (NachBebenHeim) o["NachBebenHeim"] = true;
        if (Geholfen.Count > 0) o["Geholfen"] = new JsonArray(Geholfen.Select(x => (JsonNode?)x).ToArray());
        return o;
    }
    private JsonObject Abgebildet() => JsonSerializer.SerializeToNode(new Abbild(Gegend, Beginn, BeginnUhr, Ausgangspunkt, Geplant, FreiGeplant, Expedition, Zielgipfel, Ziellinie, Teilnehmer, Stuecke, Gipfel, Vorfaelle, Rasten, Ende?.Tag, Ende?.Uhr ?? 0, Geschaut, Vorher.Gewartet, Vorher.Erkundet))!.AsObject();

    public static Tourverlauf Laden(JsonObject o)
    {
        var a = o.Deserialize<Abbild>() ?? throw new InvalidDataException("Tourverlauf leer");
        var t = new Tourverlauf { Gegend = a.Gegend, Beginn = a.Beginn, BeginnUhr = a.BeginnUhr, Ausgangspunkt = a.Ausgangspunkt, Geplant = a.Geplant, FreiGeplant = a.FreiGeplant, Expedition = a.Expedition, Zielgipfel = a.Zielgipfel, Ziellinie = a.Ziellinie, Geschaut = a.Geschaut, Vorher = (a.VorherGewartet, a.VorherErkundet) };
        t.Teilnehmer.AddRange(a.Teilnehmer); t.Stuecke.AddRange(a.Stuecke); t.Gipfel.AddRange(a.Gipfel); t.Vorfaelle.AddRange(a.Vorfaelle); t.Rasten.AddRange(a.Rasten);
        if (o["Lawinen"] is { } la) t.Lawinen.AddRange(la.Deserialize<List<Tourlawine>>()!);
        if (o["Draussen"] is { } dr) t.Draussen.AddRange(dr.Deserialize<List<Draussen>>()!);
        if (o["Aufbruch"] is JsonArray ab) t.Aufbruch = (DateOnly.FromDayNumber(ab[0]!.GetValue<int>()), ab[1]!.GetValue<double>());
        t.NachBebenHeim = o["NachBebenHeim"]?.GetValue<bool>() ?? false;
        foreach (var x in o["Geholfen"]?.AsArray() ?? new JsonArray()) t.Geholfen.Add(x!.GetValue<int>());
        if (a.EndeTag is { } e) t.Ende = (e, a.EndeUhr);
        return t;
    }
}

/// <summary>Etwas, das die anderen draußen wissen, mit Kennung des Ereignisses oder Schlüssel der Meldung.</summary>
/// <param name="Wer">Nummern in der Kartei, in der Reihenfolge der Lücken im Text.</param>
public sealed record Draussen(string Kennung, DateOnly Tag, double Uhr, int Feld, int[] Wer);
