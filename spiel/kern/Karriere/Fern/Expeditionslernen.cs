using System.Text.Json.Nodes;
using MountainMaster.Kern.Leiten;

namespace MountainMaster.Kern.Karriere.Fern;

/// <summary>
/// Zählt auf einer Expedition Tag für Tag mit, was jeder lernt (P95). Für die Expedition des Spielers und für jede ferne ist es dieselbe Rechnung (FIX-9, Anfrage 17). Gezählt wird, wer heute von welchem Lager in welches ging, gewürfelt wird nichts.
/// </summary>
public sealed class Expeditionslernen
{
    private readonly Fernregeln _r; private readonly bool _eis; private readonly double _gipfel; private readonly bool _flaschen; private bool _gefuehrt; private readonly SortedSet<int> _ohne = new();
    private readonly SortedDictionary<int, Fernregeln.Zettel> _zettel = new(); private readonly SortedSet<int> _not = new(), _durch = new(); private readonly Dictionary<int, (int Wo, bool Oben, bool Lebt)> _vorher = new(); private DateOnly _tag;

    /// <summary>Wer ohne Flasche geht, lernt in der Höhe schneller (EICHEN-P).</summary>
    internal Expeditionslernen(Fernregeln r, IEnumerable<int> leute, bool eis, double gipfel, Expeditionsplan plan) : this(r, leute, eis, gipfel, plan.Flaschen) => _ohne.UnionWith(plan.Ohne);
    private Expeditionslernen(Fernregeln r, IEnumerable<int> leute, bool eis, double gipfel, bool flaschen) { (_r, _eis, _gipfel, _flaschen) = (r, eis, gipfel, flaschen); foreach (int w in leute) _zettel[w] = new(); }

    /// <summary>Vor dem Tag: wo jeder ist.</summary>
    internal void Morgens(Expedition e) { _vorher.Clear(); _tag = e.Heute; foreach (var t in e.Leute) _vorher[t.Nummer] = (t.Wo, t.WarOben, t.M.Lebt); }

    /// <summary>Nach dem Tag: was er jedem gebracht hat.</summary>
    internal void Abends(Expedition e)
    {
        double Hoch(int wo) => wo < e.Lager.Count ? e.Lager[wo].Hoehe : _gipfel; bool Schwer(Expeditionsteilnehmer q) => q.M.Koerper.Leiden.Any(l => l.Stufe >= Stufe.SehrSchwer);
        foreach (var t in e.Leute)
        {
            if (!_vorher.TryGetValue(t.Nummer, out var v) || !v.Lebt || !t.M.Lebt || t.Hochtraeger || t.Heim || !_zettel.TryGetValue(t.Nummer, out var z)) continue; bool heuteOben = t.WarOben && !v.Oben; double hoch = heuteOben ? _gipfel : Math.Max(Hoch(v.Wo), Hoch(t.Wo));
            void Geht(int von, bool hinunter) { var b = e.Berg.Etappe(Math.Min(von, e.Lager.Count - 1), _tag, false); double h = hinunter ? b.StundenHinunter : b.Stunden; _r.Unterwegs(z, h, t.M.Geher.LastKg); if (b.Steil > 0) _r.Klettern(z, h * b.Steil, (int)Math.Round((double)b.Schwerste), _eis); _r.Gefahr(z, h, (int)Math.Round((double)b.Schwerste), b.Steil > 0); }
            if (heuteOben) { Geht(e.Lager.Count - 1, false); Geht(e.Lager.Count - 1, true); } else if (v.Wo != t.Wo) for (int s = Math.Min(v.Wo, t.Wo); s < Math.Max(v.Wo, t.Wo); s++) Geht(s, t.Wo < v.Wo);
            _r.Hoehentag(z, hoch, _flaschen && !_ohne.Contains(t.Nummer) && hoch > e.Basislager.FlascheAb); _r.Nacht(z, Hoch(t.Wo)); if (t.Nummer == e.Leiter) _r.Leitertag(z, e.Leute.Count);
        }
        // Eine schwere Notlage: Jemand ist verschwunden oder sehr schwer verletzt oder krank. ANNAHME: Es trifft ihn selbst und alle, die höchstens ein Lager weit weg sind, jeden einmal auf der Fahrt
        foreach (var t in e.Leute)
        {
            if (t.Vermisst is null && !Schwer(t) || !_not.Add(t.Nummer)) continue;
            foreach (var o in e.Leute) if (o.M.Lebt && !o.Hochtraeger && !o.Heim && (o == t || Math.Abs(o.Wo - t.Wo) <= 1) && _zettel.TryGetValue(o.Nummer, out var z) && _durch.Add(o.Nummer)) _r.Notlage(z, false);
            if (!_gefuehrt && e.Leute.Any(o => o.Nummer == e.Leiter && o.M.Lebt) && _zettel.TryGetValue(e.Leiter, out var chef)) { _gefuehrt = true; _r.DurchNot(chef); }
            if (t.Vermisst is not null && _zettel.TryGetValue(t.Nummer, out var er)) _r.Biwak(er);       // eine Nacht draußen, die niemand geplant hat
        }
    }

    public IEnumerable<(int Wer, Lernstoff[] Was)> Fertig() => _zettel.Select(z => (z.Key, z.Value.Fertig()));

    internal JsonObject Speichern() => new()
    {
        ["werte"] = new JsonArray(_eis ? 1 : 0, _gipfel, _flaschen ? 1 : 0, _gefuehrt ? 1 : 0), ["ohne"] = Bergzustand.Zahlen(_ohne), ["not"] = Bergzustand.Zahlen(_not), ["durch"] = Bergzustand.Zahlen(_durch),
        ["zettel"] = new JsonObject(_zettel.Select(z => KeyValuePair.Create(z.Key.ToString(System.Globalization.CultureInfo.InvariantCulture), (JsonNode?)z.Value.Speichern())))
    };
    internal static Expeditionslernen Laden(JsonObject o, Fernregeln r)
    {
        var w = o["werte"]!.AsArray().Select(x => x!.GetValue<double>()).ToArray(); var l = new Expeditionslernen(r, Array.Empty<int>(), w[0] > 0, w[1], w[2] > 0) { _gefuehrt = w[3] > 0 }; if (o["ohne"] is JsonArray oh) l._ohne.UnionWith(oh.Select(x => x!.GetValue<int>())); l._not.UnionWith(o["not"]!.AsArray().Select(x => x!.GetValue<int>())); l._durch.UnionWith(o["durch"]!.AsArray().Select(x => x!.GetValue<int>()));
        foreach (var (wer, z) in o["zettel"]!.AsObject()) l._zettel[int.Parse(wer, System.Globalization.CultureInfo.InvariantCulture)] = Fernregeln.Zettel.Laden(z!.AsArray()); return l;
    }
}
