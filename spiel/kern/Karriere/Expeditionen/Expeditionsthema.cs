using System.Text.Json.Nodes;
using MountainMaster.Kern.Karriere.Planung;

namespace MountainMaster.Kern.Karriere.Expeditionen;

/// <summary>Was das Thema je Expedition weiß.</summary>
internal sealed class Expedition
{
    public required int Nr; public required Aufstellung Plan { get; set; } public string Geber = ""; public int Organisator; public readonly SortedDictionary<int, Absprache> Abgemacht = new();
    /// <summary>Wer im Basislager sitzt und nicht auf der Liste der Fahrt steht.</summary>
    public readonly List<(int Wer, Aufgabe Posten)> Unten = new();
    /// <summary>Wer sich am Berg verletzt hat, und wie schwer.</summary>
    public readonly SortedDictionary<int, int> Verletzt = new();
    /// <summary>Wen der Leiter schon gefragt hat, und was sonst noch einmalig war.</summary>
    public readonly SortedSet<int> Gefragt = new(); public readonly SortedDictionary<string, int> Marken = new(StringComparer.Ordinal);
    public JsonNode Schreibe() => new JsonArray(Nr, (int)Plan.Art, Plan.Kletterer, Plan.Gebraucht, Plan.Posten, new JsonArray(Plan.Hochtraeger.Select(h => (JsonNode?)h).ToArray()), Plan.Flaschen, Geber,
        new JsonArray(Abgemacht.Select(a => (JsonNode?)new JsonArray(a.Key, (int)a.Value.Geld, a.Value.Betrag, (int)a.Value.Aufgabe, (int)a.Value.Hoehe, a.Value.EigenesTeam ? 1 : 0)).ToArray()), new JsonArray(Unten.Select(u => (JsonNode?)new JsonArray(u.Wer, (int)u.Posten)).ToArray()), new JsonArray(Verletzt.Select(v => (JsonNode?)new JsonArray(v.Key, v.Value)).ToArray()), new JsonArray(Gefragt.Select(g => (JsonNode?)g).ToArray()), new JsonArray(Marken.Select(m => (JsonNode?)new JsonArray(m.Key, m.Value)).ToArray()), Organisator, Plan.Tiere ?? -1, Plan.Ruhetage ?? -1, Plan.Wetter is { } w ? (int)w : -1);
    public static Expedition Lies(JsonNode n)
    {
        int I(JsonNode? x) => x!.GetValue<int>(); var e = new Expedition { Nr = I(n[0]), Plan = new((Expeditionsart)I(n[1]), I(n[2]), I(n[3]), I(n[4]), n[5]!.AsArray().Select(I).ToArray(), I(n[6])), Geber = n[7]!.GetValue<string>() };
        foreach (var a in n[8]!.AsArray()) e.Abgemacht[I(a![0])] = new((Beitragsart)I(a[1]), I(a[2]), (Aufgabe)I(a[3]), (Hoehengrenze)I(a[4]), I(a[5]) != 0); foreach (var u in n[9]!.AsArray()) e.Unten.Add((I(u![0]), (Aufgabe)I(u[1]))); foreach (var v in n[10]!.AsArray()) e.Verletzt[I(v![0])] = I(v[1]); foreach (var g in n[11]!.AsArray()) e.Gefragt.Add(I(g)); foreach (var m in n[12]!.AsArray()) e.Marken[m![0]!.GetValue<string>()] = I(m[1]); e.Organisator = I(n[13]); if (n.AsArray().Count > 16) { int? Oder(int i) => I(n[i]) is >= 0 and var v ? v : null; e.Plan = e.Plan with { Tiere = Oder(14), Ruhetage = Oder(15), Wetter = (Welt.Wetterquelle?)Oder(16) }; } return e;
    }
}

/// <summary>
/// Thema 5, Expeditionen (WM4.1 bis WM4.4): wie eine Expedition aufgestellt ist, wer unter welchen Bedingungen mitkommt, Genehmigungen, Vereine, Staaten, Firmen und Hochträger.
/// </summary>
public sealed partial class Expeditionsthema : Thema, IExpeditionen
{
    public override string Kennung => "expeditionen";
    public override int Version => 1;

    private Expeditionsregeln? _regeln; internal Expeditionsregeln R => _regeln ??= Expeditionsregeln.Von(K.Regeln);
    private Planungsregeln? _planung; private Planungsregeln P => _planung ??= Planungsregeln.Von(K.Regeln, K.Kern.Eigenschaften);
    private Fern.Fernregeln? _fern; private Fern.Fernregeln FernR => _fern ??= new Fern.Fernregeln(K.Regeln.Daten["fern"]);
    private readonly SortedDictionary<int, Expedition> _exp = new();

    private Kletterer Wer(int wer) => K.Bestand[wer].Kletterer; private string Name(int wer) => K.Bestand[wer].Name; private string Berg(string ziel) => K.Regeln.Berge[ziel].Name;
    private UInt128 Wesen(int wer) => Planungsregeln.Wesen(Wer(wer)); private bool Ist(int wer, string zug) => P.Hat(Wesen(wer), zug);
    private bool SelbstDran(int wer) => wer == K.Spieler && wer != 0 && K.SpielerLebt && K.Seiten.FragtSpieler; /// <summary>Ein Text in einem Text. Er geht als Schlüssel mit und wird erst beim Zeigen zu Worten (REDWM 77).</summary>
    private static string T(TextRef t) => Ruhm.Ruhmtexte.Verpackt(t);
    private static TextRef Text(string kennung, params (string, object)[] werte) => TextRef.Von("karriere_expeditionen." + kennung, werte);
    private static string Monat(DateOnly tag) => T(Planungstexte.Monat(tag.Month)); private int Bergtage(Fahrt f) => f.BergBis.DayNumber - f.BergAb.DayNumber + 1;
    private Fahrt? Geplant(int nr) => K.Fahrten.Finde(nr) is { Stand: Fahrtstand.Geplant } f ? f : null;

    protected override void Verbinde()
    {
        VerbindeAufstellung(); VerbindeEinladen(); VerbindeMitlaufen(); VerbindeFristen(); VerbindeEinlagern(); VerbindeMarsch(); VerbindeGenehmigungen(); VerbindeHeimlich(); VerbindeVereine(); VerbindeStaat(); VerbindeLeiter(); VerbindeFirmen(); VerbindeHochtraeger(); VerbindeBeben();
    }

    protected override void Schreibe(JsonObject teil)
    {
        teil["expeditionen"] = new JsonArray(_exp.Values.Select(e => (JsonNode?)e.Schreibe()).ToArray()); SchreibeLager(teil); SchreibeMarsch(teil); SchreibeEinladen(teil); SchreibeGenehmigungen(teil); SchreibeVereine(teil); SchreibeHochtraeger(teil); SchreibeBeben(teil);
    }
    protected override void Lies(JsonObject teil)
    {
        _exp.Clear(); foreach (var n in teil["expeditionen"]!.AsArray()) { var e = Expedition.Lies(n!); _exp[e.Nr] = e; } LiesLager(teil); LiesMarsch(teil); LiesEinladen(teil); LiesGenehmigungen(teil); LiesVereine(teil); LiesHochtraegerTeil(teil); LiesBeben(teil); _da = true;
    }
    /// <summary>Ein Spielstand aus der Zeit vor diesem Thema: Was schon geplant oder unterwegs ist, bekommt die übliche Aufstellung.</summary>
    protected override void Nachtragen() { foreach (var f in K.Fahrten.Alle.Where(f => f.Art == Fahrtart.Expedition).ToArray()) Uebliche(f); _da = true; foreach (var p in K.Bestand.Lebende) Kommt(p); Merke(K.Heute.AddDays(1), "expeditionen/anfang"); Merke(K.Heute.AddDays(1), "expeditionen/bebenjahr"); }
    protected override void NeueWelt() { _da = true; Merke(K.Heute.AddDays(1), "expeditionen/anfang"); Merke(K.Heute.AddDays(1), "expeditionen/bebenjahr"); }
}
