using System.Text.Json.Nodes;
using MountainMaster.Kern.Karriere.Platzhalter;

namespace MountainMaster.Kern.Karriere.Zeit;

/// <summary>
/// Thema 1, Zeit (WM0.2 bis WM0.4): wie man wohin kommt und was es kostet, wann es dort gut ist, wer am Berg nah beim Spieler ist und wer fern gerechnet wird, und welche Karten geladen sind.
/// Die Teile: Reisen, unsichere Gegenden, was am Berg geschieht, und die Karten.
/// </summary>
public sealed partial class Zeitthema : ZeitPlatzhalter, IZeit
{
    public override int Version => 1;
    private Zielregeln? _ziele;
    /// <summary>Was über jedes Ziel feststeht. Erst beim ersten Fragen geholt.</summary>
    private Zielregeln Z => _ziele ??= Zielregeln.Von(K.Regeln);

    protected override void Verbinde()
    {
        base.Verbinde();
        VerbindeReisen(); VerbindeWahl(); VerbindeGefahr(); VerbindeBerg(); VerbindeGeschichte();
    }

    protected override void SpielerWechselt(int alt, bool kannteWelt) => _weg = null;
    protected override void Schreibe(JsonObject teil) { SchreibeGefahr(teil); SchreibeBerg(teil); SchreibeGeschichte(teil); SchreibeWahl(teil); if (_bleibt.Count > 0) teil["bleibt"] = new JsonArray(_bleibt.SelectMany(b => new JsonNode?[] { b.Key, b.Value }).ToArray()); if (_weg is { } w) teil["weg"] = new JsonArray(w.Ab.DayNumber, w.Ziel, w.Oben); }
    protected override void Lies(JsonObject teil) { LiesGefahr(teil); LiesBerg(teil); LiesGeschichte(teil); LiesWahl(teil); _bleibt.Clear(); foreach (var b in (teil["bleibt"]?.AsArray() ?? new JsonArray()).Chunk(2)) _bleibt[b[0]!.GetValue<int>()] = b[1]!.GetValue<string>(); _weg = teil["weg"] is JsonArray w ? (DateOnly.FromDayNumber(w[0]!.GetValue<int>()), w[1]!.GetValue<string>(), w[2]!.GetValue<bool>()) : null; }
    /// <summary>In einem alten Stand gab es dieses Thema noch nicht. Es hat keine Angaben je Person, laufende Fahrten rechnet weiter, wer sie schon hat.</summary>
    protected override void Nachtragen() { }
}
