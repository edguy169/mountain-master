using System.Text.Json.Nodes;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Platzhalter;

namespace MountainMaster.Kern.Seiten.Karriere;

/// <summary>
/// Thema 8, Seiten (WM7.1, WM7.2). Es sagt den anderen Themen, ob jemand vor dem Bildschirm sitzt, der gefragt werden will und seine Touren selbst klettert. In Prüfungen und Messungen ist das meistens nicht so,
/// deshalb schaltet es die Oberfläche ein, bevor die Karriere beginnt (<see cref="Spielkern.SelbstSpielen"/>). Danach steht es im Spielstand.
/// </summary>
public sealed partial class Seitenthema : SeitenPlatzhalter
{
    private bool? _spielt;
    /// <summary>Führungen spielt man selbst oder überspringt sie, einmal für alle eingestellt (P90).</summary>
    public bool FuehrtSelbst { get; set; }
    /// <summary>Der erste Tag der letzten Führung, die er selbst gespielt hat.</summary>
    internal DateOnly GefuehrtAm { get; set; }
    /// <summary>Welche eigene Linie für welche geplante Fahrt gemalt ist. Die Welt kennt Linien erst, wenn sie jemand geklettert ist.</summary>
    internal SortedDictionary<int, Planlinie> Linien { get; } = new();

    /// <summary>Was unterwegs geschah und noch keiner gesehen hat (Anfragen 19 und 77).</summary>
    internal sealed record Ereignis(Zwischenfallart Art, int Fahrt, int Tote, bool Erwischt);
    internal Ereignis? Vorfall { get; set; }
    /// <summary>Diese Fahrt will der Spieler abbrechen, die Seiten bringen ihn hinunter. 0 sonst.</summary>
    internal int Heim { get; set; }
    /// <summary>Fragen, die schon einmal von selbst aufgegangen sind. Danach stehen sie nur noch auf Home.</summary>
    internal HashSet<long> Gezeigt { get; } = new();
    /// <summary>Was jemand auf eine Bitte geantwortet hat (WM-SEITEN D, Anfrage 107). Die Expeditionen sagen es nur beim Anhalten, hier bleibt es für die Post liegen.</summary>
    internal List<Tagebuchzeile> Antworten { get; } = new();
    /// <summary>So viele Antworten hebt der Spielstand auf, die ältesten fallen heraus.</summary>
    private const int AntwortenHoechstens = 60;
    internal void Hebt(DateOnly tag, IEnumerable<Halt> halte) { foreach (var h in halte) if (h.Text is { } t && Briefe.IstAntwort(t)) Antworten.Add(new Tagebuchzeile(tag, h.Wer, t)); if (Antworten.Count > AntwortenHoechstens) Antworten.RemoveRange(0, Antworten.Count - AntwortenHoechstens); }
    private bool AufDerKarte(Fahrt f) => Spielt && K.Spieler != 0 && f.Leute.Contains(K.Spieler) && (K.Kern.Werte as Spiel.Spielwerte)?.Karrierefahrt == f.Nr;
    public override bool BringtHeim(Fahrt f) { if (!AufDerKarte(f)) return false; Heim = f.Nr; return true; }

    private bool Spielt => _spielt ?? K.Kern.SelbstSpielen;
    public override bool FragtSpieler => Spielt;
    public override bool SpieltAmBerg => Spielt;
    public override int Version => 1;

    protected override void Verbinde()
    {
        VerbindeLeben();
        Auf<FahrtVorbei>(m => Linien.Remove(m.Fahrt.Nr));
        Auf<Zwischenfall>(m => { if (Spielt && K.Spieler != 0 && m.Fahrt.Leute.Contains(K.Spieler) && K.SpielerLebt) Vorfall = new Ereignis(m.Art, m.Fahrt.Nr, m.Tote.Count, m.Art == Zwischenfallart.Festgehalten && K.Expeditionen.FliegtAuf(m.Fahrt) is not null); });
    }
    protected override void NeueWelt() => _spielt = K.Kern.SelbstSpielen;
    protected override void Nachtragen() => _spielt = K.Kern.SelbstSpielen;
    protected override void Schreibe(JsonObject teil)
    {
        SchreibeLeben(teil);
        teil["spielt"] = Spielt; if (FuehrtSelbst) teil["fuehrt"] = true; if (GefuehrtAm != default) teil["gefuehrt"] = GefuehrtAm.DayNumber;
        if (Heim != 0) teil["heim"] = Heim; if (Vorfall is { } v) teil["vorfall"] = new JsonArray((int)v.Art, v.Fahrt, v.Tote, v.Erwischt); if (Gezeigt.Count > 0) teil["gezeigt"] = new JsonArray(Gezeigt.Where(n => K.Fragen.Finde(n) is not null).Order().Select(n => (JsonNode?)n).ToArray());
        if (Antworten.Count > 0) teil["antworten"] = new JsonArray(Antworten.Select(z => (JsonNode?)new JsonArray(z.Tag.DayNumber, z.Wer, Textstand.Schreibe(z.Text))).ToArray());
        if (Linien.Count > 0) teil["linien"] = new JsonObject(Linien.Select(x => KeyValuePair.Create(x.Key.ToString(System.Globalization.CultureInfo.InvariantCulture), System.Text.Json.JsonSerializer.SerializeToNode(x.Value))));
    }
    protected override void Lies(JsonObject teil)
    {
        LiesLeben(teil);
        _spielt = teil["spielt"]?.GetValue<bool>() ?? false; FuehrtSelbst = teil["fuehrt"]?.GetValue<bool>() ?? false; GefuehrtAm = DateOnly.FromDayNumber(teil["gefuehrt"]?.GetValue<int>() ?? 0); Linien.Clear(); Heim = teil["heim"]?.GetValue<int>() ?? 0; Vorfall = teil["vorfall"] is JsonArray a ? new Ereignis((Zwischenfallart)a[0]!.GetValue<int>(), a[1]!.GetValue<int>(), a[2]!.GetValue<int>(), a[3]!.GetValue<bool>()) : null;
        Gezeigt.Clear(); foreach (var n in teil["gezeigt"]?.AsArray() ?? new JsonArray()) Gezeigt.Add(n!.GetValue<long>());
        Antworten.Clear(); foreach (var n in teil["antworten"]?.AsArray() ?? new JsonArray()) Antworten.Add(new Tagebuchzeile(DateOnly.FromDayNumber(n![0]!.GetValue<int>()), n[1]!.GetValue<int>(), Textstand.Lies(n[2]!.AsArray())));
        foreach (var (nr, l) in teil["linien"]?.AsObject() ?? new JsonObject()) if (System.Text.Json.JsonSerializer.Deserialize<Planlinie>(l) is { } p) Linien[int.Parse(nr, System.Globalization.CultureInfo.InvariantCulture)] = p;
    }
}
