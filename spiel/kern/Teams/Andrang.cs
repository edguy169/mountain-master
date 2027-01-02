using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Welt;
using MountainMaster.Kern.Wert;

namespace MountainMaster.Kern.AndereTeams;

/// <summary>
/// Wie viele Hobbygruppen heute wo unterwegs sind (P80, P93). Die Zahl kommt aus dem Wert der Berge, dem Jahr, der Jahreszeit und dem Wetter. Auf die Routen verteilt sie das Spiel nach Bergwert, Schwere und Zustieg.
/// </summary>
public sealed class Andrang
{
    /// <param name="ZustiegStunden">Vom nächsten Ort mit Straße, Bahn oder Hütte bis zum Einstieg.</param>
    public sealed record Ziel(Route Route, double Gewicht, double ZustiegStunden);

    private readonly Teamregeln _r; private readonly WeltAmBerg _welt; private readonly Gelaende _g; private readonly double[] _gewicht;
    /// <summary>Die Routen, auf denen man hier Hobbygruppen trifft.</summary>
    public IReadOnlyList<Ziel> Ziele { get; }
    /// <summary>Gruppen an einem schönen Tag in der Saison, für die ganze Karte.</summary>
    public double Schoen { get; }

    public Andrang(Teamregeln r, WeltAmBerg welt, Wertregeln wert, Bewegungsregeln bewegung)
    {
        _r = r; _welt = welt; _g = welt.Gelaende; int jahr = welt.Jahr.Jahr; var l = new List<Ziel>(); var orte = _g.Orte.Where(o => o.Art is "huette" or "ort" && welt.Jahr.Steht(o.Nr)).ToArray(); var e = bewegung.Etappen;
        foreach (string z in _g.Ziele) Schoen += r.Los(z, jahr).Gruppen;
        foreach (var x in _g.Routen)
        {
            // Der leichteste Weg und der Abstieg, die einer anderen Route folgen, zählen dort mit
            if (x.Folgt is not null || x.GleichWie is not null || x.NurHinunter || x.Felder.Length < 2 || !welt.Jahr.Kennt(x.Nr) || r.Los(x.Ziel, jahr).Gruppen <= 0 || x.Felder.Max(f => _g.Z[f]) > r.HoechstensM) continue;
            double schwer = r.Schwere(Math.Max(x.WertFels, x.WertEis)); if (schwer <= 0) continue; int an = x.Felder[0]; double h = double.PositiveInfinity;
            // ANNAHME: Der Zustieg geht in gerader Linie, mit denselben Zeiten je Kilometer und Höhenmeter wie bei den Etappen
            foreach (var o in orte) { double dx = _g.X[an] - o.X, dy = _g.Y[an] - o.Y, dz = _g.Z[an] - o.Z, a = Math.Abs(dz) / (dz > 0 ? e.BergaufM : e.BergabM), b = Math.Sqrt(dx * dx + dy * dy) / e.EbenM; h = Math.Min(h, Math.Max(a, b) + Math.Min(a, b) / 2); }
            double g = (wert.AngabeZu(x.Ziel)?.Ruhm ?? 5) * schwer * r.Zustieg(h); if (g > 0) l.Add(new(x, g, h));
        }
        Ziele = l; _gewicht = l.Select(x => x.Gewicht).ToArray();
    }

    /// <summary>So viele Gruppen sind an diesem Tag im Schnitt unterwegs.</summary>
    public double Erwartet(DateOnly tag, double startUhr = 6)
    {
        if (Ziele.Count == 0 || !_r.Saison(_welt.Zone, tag.Month, _welt.InDerKarriere)) return 0; double hoch = Ziele.Average(z => (double)_g.Z[z.Route.Felder[^1]]);
        return Schoen * _r.Wetter(_welt.Wetter.Tag(_welt.Zone, hoch, tag), startUhr);
    }

    /// <summary>Die Routen, auf denen heute je eine Gruppe losgeht. An keinem Berg sind es mehr als die Grenze seiner Stufe.</summary>
    public List<Ziel> Heute(DateOnly tag, Zufall w)
    {
        double n = Erwartet(tag); int zahl = (int)n; if (w.Random() < n - zahl) zahl++; var aus = new List<Ziel>(zahl); if (zahl == 0) return aus; var am = new Dictionary<string, int>(StringComparer.Ordinal);
        for (int i = 0; i < zahl; i++)
            for (int versuch = 0; versuch < 20; versuch++)
            {
                var z = w.Choices(Ziele, _gewicht)[0]; int schon = am.GetValueOrDefault(z.Route.Ziel); if (schon >= _r.Los(z.Route.Ziel, _welt.Jahr.Jahr).Hoechstens) continue;
                am[z.Route.Ziel] = schon + 1; aus.Add(z); break;
            }
        return aus;
    }

    /// <summary>
    /// Vor der Tour war auch schon jemand da (P115): Ob auf einer Route eine Spur liegt, entscheidet der Andrang der letzten Wochen. Jeder Tag hat dafür seinen festen Wurf, die Gruppen selbst werden nicht nachgerechnet.
    /// </summary>
    /// <returns>So viele Routen haben jetzt eine Spur.</returns>
    public int LegeSpuren(DateOnly bis, int tage = 42)
    {
        var mit = new HashSet<int>();
        for (int d = tage; d >= 1; d--)
        {
            var tag = bis.AddDays(-d); if (tag < Wetter.Weltbeginn || Erwartet(tag) <= 0) continue; var w = new Zufall($"{_welt.Wetter.Saat}|andrang|{Wetter.TagNr(tag)}");
            foreach (var z in Heute(tag, w)) { mit.Add(z.Route.Nr); foreach (int f in z.Route.Felder) if (_welt.Schnee.Lage(tag, 10).Cm(f) > 0) _welt.Spuren.Tritt(f, tag, 10); }
        }
        return mit.Count;
    }
}
