using System.Text.Json.Nodes;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Leiten;
using Bergereignis = MountainMaster.Kern.Entscheiden.Bergereignis;

namespace MountainMaster.Kern.Szenen;

/// <summary>
/// Was eine Expedition an einem Tag meldet, als eine Szene ohne Auswahl (S4.7, P39). Eingeteilt und entschieden wird auf den Seiten der Expedition. Erzählt wird, was der Kletterer des Spielers mitbekommt, höchstens vier Sätze, das Wichtigste zuerst.
/// Die Etappen, die der Spieler selbst geht, laufen wie jede Tour über <see cref="Szenenfolge"/>.
/// </summary>
public sealed class Lagerszenen
{
    private readonly Spielkern _k; private readonly Expedition _x; private readonly Szenenregeln _r; private readonly Dictionary<string, int> _zuletzt = new(StringComparer.Ordinal);
    public Erzaehler Erzaehler { get; }
    public Expedition Expedition => _x;
    public List<Szene> Tagebuch { get; } = new();

    public Lagerszenen(Spielkern kern, Expedition x, Szenenregeln regeln, Bergnamen namen, int spieler) { (_k, _x, _r) = (kern, x, regeln); Erzaehler = new Erzaehler(kern, regeln, namen, spieler, x.Leute.Select(l => l.Nummer)) { Lager = Nummer }; }
    private int? Nummer(int feld) { int i = _x.Lager.FindIndex(l => l.Feld == feld); return i < 0 ? null : i; }

    /// <summary>Holt ab, was seit dem letzten Mal gemeldet wurde. null heißt, es war nichts, was man erzählen müsste.</summary>
    public Szene? Tag()
    {
        var da = _x.Ereignisse.Where(e => e.Bemerkt is null || e.Bemerkt.Contains(Erzaehler.Spieler)).ToArray(); _x.Ereignisse.Clear(); if (da.Length == 0) return null; var nimmt = new List<Satz>(); int heute = da[^1].Tag.DayNumber;
        foreach (var e in da.Select((e, i) => (e, i)).OrderBy(x => _r.Rang(x.e.Kennung)).ThenBy(x => x.i).Select(x => x.e))
        {
            if (nimmt.Count >= _r.Saetze) break; if (nimmt.Any(s => s.Kennung == e.Kennung)) continue; string k = e.Beteiligte.Count > 0 ? e.Kennung + "|" + e.Beteiligte[0] : e.Kennung;
            // Was jeden Tag gleich ist, muss nicht jeden Tag dastehen
            if (!_r.IstSzene(e.Kennung) && _zuletzt.TryGetValue(k, out int vor) && heute - vor < 3) continue; foreach (int p in e.Beteiligte) Erzaehler.Kommt(p);
            var s = Erzaehler.Finde(e, _x.Leute.Count(l => l.Da) == 1, null, nimmt) ?? (_r.IstSzene(e.Kennung) ? Erzaehler.Finde(e, false, null, nimmt, true) : null); if (s is null) continue; nimmt.Add(s); _zuletzt[k] = heute;
        }
        if (nimmt.Count == 0) return null; foreach (var s in nimmt) Erzaehler.Gelesen(s); var o = _k.Gelaende!.OrteAmFeld(nimmt[0].Feld);
        var neu = new Szene { Nr = Tagebuch.Count, Tag = DateOnly.FromDayNumber(heute), Uhr = nimmt.Max(s => s.Zeit).TimeOfDay.TotalHours, Feld = nimmt[0].Feld, Ort = o.Count > 0 ? o[0] : -1 - nimmt[0].Feld, Jetzt = nimmt.Where(s => !s.Gesprochen).ToArray(), Gesagt = nimmt.Where(s => s.Gesprochen).ToArray(), Notfall = nimmt.Any(s => _r.IstNotfall(s.Kennung)) }; Tagebuch.Add(neu); return neu;
    }

    internal JsonObject Speichern() => new() { ["spieler"] = Erzaehler.Spieler, ["texte"] = Erzaehler.Speichern(), ["tagebuch"] = new JsonArray(Tagebuch.Select(s => (JsonNode?)s.Speichern()).ToArray()), ["zuletzt"] = new JsonObject(_zuletzt.OrderBy(x => x.Key, StringComparer.Ordinal).Select(x => KeyValuePair.Create(x.Key, (JsonNode?)x.Value))) };
    internal static Lagerszenen Laden(JsonObject o, Spielkern kern, Expedition x, Szenenregeln regeln, Bergnamen namen)
    {
        var l = new Lagerszenen(kern, x, regeln, namen, o["spieler"]!.GetValue<int>()); l.Erzaehler.Laden(o["texte"]!.AsObject()); l.Tagebuch.AddRange(o["tagebuch"]!.AsArray().Select(s => Szene.Laden(s!))); foreach (var (k, v) in o["zuletzt"]!.AsObject()) l._zuletzt[k] = v!.GetValue<int>(); return l;
    }
}
