using System.Text.Json.Nodes;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Karriere.Zeit;

// Die Geschichte dieser Welt, so wie sie auf der Karte des Spielers gilt (FIX-9, Anfragen 3, 12 und 18)
public sealed partial class Zeitthema
{
    /// <summary>Preise und erste Male seit 1963, mit den Namen aus daten/tourwert.json, bei einem Berg dahinter mit „|“ und dem Berg.</summary>
    private readonly SortedSet<string> _vergeben = new(StringComparer.Ordinal);
    /// <summary>Wer seit 1963 auf welchem Achttausender stand (P318).</summary>
    private readonly SortedDictionary<string, SortedSet<int>> _aufAchttausendern = new(StringComparer.Ordinal);
    /// <summary>Die beste bekannte Zeit hinauf je Route, in Stunden. Eine Expedition hat keine.</summary>
    private readonly SortedDictionary<string, double> _bestzeit = new(StringComparer.Ordinal);

    private void VerbindeGeschichte()
    {
        Auf<Gipfel>(m => { MerkeErfolg(m); if (_hier.Length > 0 && Regal.KarteVon(m.Fahrt.Ziel) == _hier) Frische(m.Fahrt.Ziel, m.Ergebnis.Route); });
        Auf<FerneTourVorbei>(m => { if (m.Stunden > 0 && !m.Expedition && m.Fahrt.Route.Length > 0) Zeit(m.Fahrt.Route, m.Stunden); });
        Auf<RouteEroeffnet>(m => { if (_hier.Length > 0 && Regal.KarteVon(m.Ziel) == _hier) Frische(m.Ziel, m.Route); });
    }
    private void Zeit(string route, double stunden) { if (!_bestzeit.TryGetValue(route, out double h) || stunden < h) _bestzeit[route] = Math.Round(stunden, 2); }

    /// <summary>Was an diesem Gipfel das erste Mal war. Für die Tour des Spielers sagt es die genaue Wertung, für alle anderen Fahrt und Ergebnis.</summary>
    private void MerkeErfolg(Gipfel m)
    {
        var e = m.Ergebnis; var r = K.Kern.Wertregeln; if (r.AngabeZu(m.Fahrt.Ziel) is not { } b) return;
        if (e.Wertung is { } w) foreach (var l in w.Leute.SelectMany(p => p.Leistungen)) { foreach (var p in l.Preise) Vergib(p.Name, b.Name); if (l.Gipfel.Count == 1 && l.Stunden > 0) Zeit(l.Gipfel[0].Weg, l.Stunden); }
        if (m.Oben.Any(x => K.Bestand.Finde(x)?.Kletterer.Frau == true)) { _vergeben.Add("frau|" + b.Id); if (e.Route.Length > 0) _vergeben.Add("frau|" + b.Id + "|" + e.Route); }
        if (!b.Hauptgipfel8000) return; if (!_aufAchttausendern.TryGetValue(b.Id, out var l8)) _aufAchttausendern[b.Id] = l8 = new(); l8.UnionWith(m.Oben);
        if (r.IstWinter(e.Gipfeltag ?? K.Heute, b.Breite)) Vergib("achttausender_winter|" + b.Name, b.Name);
        if (!e.Flaschen) { if (b.Name is "Mount Everest" or "K2") Vergib("erster_achttausender_ohne_flasche_everest_k2", b.Name); else Vergib("achttausender_ohne_flasche|" + b.Name, b.Name); }
        if (m.Fahrt.Leute.Count == 1) { Vergib("achttausender_allein", b.Name); if (b.Name == "Mount Everest") Vergib("everest_allein", b.Name); }
    }
    /// <summary>Der erste ohne Flasche auf einem der beiden höchsten Berge nimmt den Preis für diesen Berg mit, und die erste große Wand ohne Seil gibt es weltweit einmal, wie im Rekordbuch.</summary>
    private void Vergib(string preis, string berg)
    {
        _vergeben.Add(preis); if (preis == "erster_achttausender_ohne_flasche_everest_k2") _vergeben.Add(berg == "K2" ? "k2_ohne_flasche" : "everest_ohne_flasche"); if (preis.StartsWith("wand_ohne_seil|", StringComparison.Ordinal)) _vergeben.Add("wand_ohne_seil_erste");
    }

    /// <summary>Alles, was die Karte des Spielers von dieser Welt wissen muss. Neue Routen kommen von den fernen Touren, erste Besteigungen und Rekorde aus der Chronik, der Rest von hier.</summary>
    private Weltgeschichte Geschichte(Gelaende g)
    {
        var w = new Weltgeschichte(); foreach (var r in K.Fern.Eroeffnet(g)) w.Dazu(r); foreach (string p in _vergeben) w.Vergeben(p); foreach (var r in g.Routen) if (_bestzeit.TryGetValue(r.Id, out double h)) w.Zeit(r.Id, h); foreach (var r in w.Routen) if (_bestzeit.TryGetValue(r.Id, out double h)) w.Zeit(r.Id, h);
        foreach (string z in g.Ziele) Trage(w, z); return w;
    }
    private void Trage(Weltgeschichte w, string ziel)
    {
        string name = K.Kern.Wertregeln.AngabeZu(ziel)?.Name ?? ""; if (_aufAchttausendern.TryGetValue(ziel, out var l)) w.Oben(ziel, l.Count);
        foreach (var e in K.Ruhm.ChronikAm(ziel)) if (e.Tag.Year >= Weltjahr.Erstes) switch (e.Art)
            {
                case Chronikart.Erstbesteigung: w.Bestieg(ziel, e.Tag.Year); break; case Chronikart.ErsteFrau: w.Vergeben("frau|" + ziel); break; case Chronikart.ErsteImWinter: w.Vergeben("achttausender_winter|" + name); break;
                case Chronikart.ErsteOhneFlasche: w.Vergeben(name == "Mount Everest" ? "everest_ohne_flasche" : name == "K2" ? "k2_ohne_flasche" : "achttausender_ohne_flasche|" + name); break;
            }
    }
    /// <summary>Der Spieler ist noch am Berg und jemand anderes war dort der Erste. Neue Felder bekommt seine Karte erst beim nächsten Mal, aber Rekorde zählen ab sofort richtig.</summary>
    private void Frische(string ziel, string route)
    {
        if (K.Kern.Gelaende is not { Geschichte: { } w } g || K.Kern.Welt is null) return; foreach (var r in K.Fern.Eroeffnet(g)) w.Dazu(r); foreach (string p in _vergeben) w.Vergeben(p); if (_bestzeit.TryGetValue(route, out double h)) w.Zeit(route, h); Trage(w, ziel); K.Kern.Tourwertung.Buch.Neues(ziel, route);
    }

    private void SchreibeGeschichte(JsonObject teil)
    {
        if (_vergeben.Count > 0) teil["vergeben"] = new JsonArray(_vergeben.Select(p => (JsonNode?)p).ToArray()); if (_aufAchttausendern.Count > 0) teil["achttausender"] = new JsonObject(_aufAchttausendern.Select(p => KeyValuePair.Create(p.Key, (JsonNode?)Fern.Bergzustand.Zahlen(p.Value))));
        if (_bestzeit.Count > 0) teil["bestzeit"] = new JsonObject(_bestzeit.Select(p => KeyValuePair.Create(p.Key, (JsonNode?)JsonValue.Create(p.Value))));
    }
    private void LiesGeschichte(JsonObject teil)
    {
        _vergeben.Clear(); foreach (var p in teil["vergeben"]?.AsArray() ?? new()) _vergeben.Add(p!.GetValue<string>()); _aufAchttausendern.Clear(); foreach (var (z, l) in teil["achttausender"]?.AsObject() ?? new()) _aufAchttausendern[z] = new(l!.AsArray().Select(x => x!.GetValue<int>()));
        _bestzeit.Clear(); foreach (var (r, h) in teil["bestzeit"]?.AsObject() ?? new()) _bestzeit[r] = h!.GetValue<double>();
    }
}
