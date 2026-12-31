using System.Text.Json.Nodes;

namespace MountainMaster.Kern.Seiten.Spiel;

// Losziehen ohne festen Berg (SPIELTEST-2, Merkliste 10): Man wählt die Gegend und den Ausgangspunkt, über den Berg entscheidet man dort.
public sealed partial class Spielwerte
{
    private const string Bergwahl = "bergwahl", Routenwahl = "routenwahl";
    private sealed record Losort(int Feld, string Name, List<Reiseberg> Berge);
    private readonly Dictionary<string, List<Losort>> _ausgaenge = new(StringComparer.Ordinal);

    private double Meter(int a, int b) { var g = _kern.Gelaende!; double x = (double)g.X[a] - g.X[b], y = (double)g.Y[a] - g.Y[b]; return Math.Sqrt(x * x + y * y); }
    private IEnumerable<int> Einstiege(Reiseberg b) => Routen(b).Select(r => _kern.Gelaende!.Route(r.Id)).Where(r => r is { Felder.Length: > 1 }).Select(r => r!.Felder[0]);

    /// <summary>Wo die bekannten Routen der Gegend losgehen. Was näher als 2 km beisammen liegt, ist ein Ausgangspunkt, benannt nach der Hütte, dem Ort oder dem Basislager daneben.</summary>
    private List<Losort> Ausgaenge()
    {
        // Wo die Routen losgehen, ändert sich mit dem Jahr nur, wenn neue Berge dazukommen. So muss beim Blättern nichts neu geladen werden.
        var berge = Berge(Gebiet); string s = _z.Gebiet + Englisch + string.Join('|', berge.Select(b => b.Id)); if (_ausgaenge.TryGetValue(s, out var da0)) return da0; var l = new List<Losort>();
        if (!Betritt() || _kern.Gelaende is not { } g) return l;
        foreach (var b in berge.OrderByDescending(b => b.Hoehe)) foreach (int f in Einstiege(b))
        {
            if (l.FirstOrDefault(a => Meter(a.Feld, f) < 4000) is { } da) { if (!da.Berge.Contains(b)) da.Berge.Add(b); continue; }
            var ort = g.Orte.Where(o => o.Feld >= 0 && Meter(o.Feld, f) < 3000 && ZumStarten(o.Art, o.Name)).OrderBy(o => o.Art == "huette" ? 0 : o.Art == "lager" ? 1 : 2).ThenBy(o => Meter(o.Feld, f)).FirstOrDefault();
            string? gefunden = ort is null ? null : _kern.Bergnamen.Ort(_z.Gebiet, ort.Name, Englisch); if (Englisch && gefunden?.Contains("Basislager", StringComparison.Ordinal) == true) gefunden = null; // halb übersetzte Namen lieber nicht zeigen
            string name = gefunden is null ? T("seite.los_fuss", ("berg", Bergname(b))) : gefunden; name = char.ToUpper(name[0]) + name[1..].Split(" (")[0].Split(',')[0];
            if (l.FirstOrDefault(a => a.Name == name) is { } gleich) { if (!gleich.Berge.Contains(b)) gleich.Berge.Add(b); } else l.Add(new(f, name, new() { b }));
        }
        _ausgaenge[s] = l; return l;
    }
    /// <summary>Von wo man losgehen kann: Hütten, Dörfer und Basislager, keine Stellen am Berg und keine Lager mit Jahreszahl.</summary>
    private static bool ZumStarten(string art, string name)
    {
        var w = name.Split(" (")[0].Split(',')[0].Split(' ', StringSplitOptions.RemoveEmptyEntries);
        return art == "huette" || !name.Any(char.IsDigit) && (art == "ort" && w.Length <= 2 && w[0] is not ("Fuß" or "Ende" or "Einstieg" or "Camp") || art == "lager" && w.Length <= 4 && (w.Contains("Basislager") || name.Contains("Base Camp")));
    }
    private int Ausgangsstelle() { var l = Ausgaenge(); int i = l.FindIndex(a => a.Feld == _z.Ausgang); return Math.Max(0, i); }

    /// <summary>Gepackt wird für die Gegend und das Jahr. ANNAHME: so, wie es der höchste Berg am Ausgangspunkt verlangt.</summary>
    private void NimmAusgang(int i)
    {
        var l = Ausgaenge(); if (l.Count == 0) return; var a = l[Kreis(i, 0, l.Count)]; NimmBerg(a.Berge[0]); _z.BergOffen = true; _z.Ausgang = a.Feld;
        foreach (var t in _z.Teams.Skip(1)) PasseZielAn(t);
    }
    private void AendereBerg(int richtung)
    {
        var berge = Berge(Gebiet); int n = berge.Count + 1, i = _z.BergOffen ? berge.Count : Stelle(berge, Berg);
        int neu = richtung >= SeitenHilfe.Stelle ? richtung - SeitenHilfe.Stelle : (i + Math.Sign(richtung) + n) % n;
        if (neu == berge.Count) NimmAusgang(0); else if (neu >= 0 && neu < berge.Count) NimmBerg(berge[neu]);
    }
    private void AendereAusgang(int richtung)
    {
        int n = Ausgaenge().Count; if (!_z.BergOffen || n == 0) return; NimmAusgang(richtung >= SeitenHilfe.Stelle ? Math.Min(n - 1, richtung - SeitenHilfe.Stelle) : (Ausgangsstelle() + Math.Sign(richtung) + n) % n);
    }
    private JsonObject Bergauswahl(Reiseberg b, IReadOnlyList<Reiseberg> alle) => Zeile("berg", "seite.ziel_berg", _z.BergOffen ? T("seite.los_dort") : Bergname(b), alle.Select(Bergname).Append(T("seite.los_dort")), _z.BergOffen ? alle.Count : Stelle(alle, b));
    private JsonObject Ausgangszeile() { var l = Ausgaenge(); return Zeile("ausgang", "seite.los_ausgang", l.Count == 0 ? "" : l[Ausgangsstelle()].Name, l.Select(a => a.Name), Ausgangsstelle()); }

    /// <summary>Die Berge der Gegend, vom Ausgangspunkt aus der nächste zuerst, mit den Tagen zu Fuß dorthin.</summary>
    private List<(Reiseberg Berg, int Tage)> Erreichbar()
    {
        if (!Betritt()) return new(); int von = _z.Ausgang;
        return Berge(Gebiet).Select(b => (b, m: Einstiege(b).Select(f => (f, d: Meter(von, f))).OrderBy(x => x.d).FirstOrDefault())).Where(x => x.m.d > 0 || x.m.f > 0).OrderBy(x => x.m.d).Select(x => (x.b, x.m.d < 4000 ? 0 : Umzugstage(von, x.m.f))).ToList();
    }
    private IEnumerable<string> Bergantworten() => Erreichbar().Select(x => T(x.Tage == 0 ? "seite.los_hier" : x.Tage == 1 ? "seite.los_tag" : "seite.los_tage", ("berg", Bergname(x.Berg)), ("hoehe", Fmt.Meter(x.Berg.Hoehe)), ("tage", x.Tage)));

    /// <summary>Der Berg steht fest. In den Rucksäcken bleibt, was für die Gegend gepackt war, die Packliste sagt, was jetzt fehlt.</summary>
    private string BergNehmen(int nr)
    {
        var l = Erreichbar(); if (nr < 0 || nr >= l.Count) return Seitennamen.Packliste; NimmBerg(l[nr].Berg); foreach (var t in _z.Teams.Skip(1)) PasseZielAn(t);
        _z.Anweg = l[nr].Tage; _z.GepacktFuer = Packschluessel;
        if (Routen(Berg).Count < 2) return Seitennamen.Packliste; _t = new Tourstand { Frage = Routenwahl }; return Seitennamen.Frage;
    }
    /// <summary>Am Berg selbst: welche Route. Je Antwort ein Satz mit den Höhenmetern ab dem Einstieg.</summary>
    private IEnumerable<string> Routenantworten() => Routen(Berg).Select(r =>
    {
        var w = _kern.Gelaende!.Route(r.Id); double hm = w is { Felder.Length: > 1 } ? Math.Max(0, Berg.Hoehe - _kern.Gelaende.Z[w.Felder[0]]) : 0;
        int tage = Tage(r); string satz = T(r.LeichtesterWeg ? "seite.los_route_leicht" : "seite.los_route", ("route", Routenname(r.Id)!), ("meter", Fmt.Meter(Math.Round(hm / 50) * 50)));
        return tage == _z.Anweg ? satz : satz + ", " + T(tage == 0 ? "seite.los_weg_hier" : tage == 1 ? "seite.los_weg_tag" : "seite.los_weg_tage", ("tage", tage));
    }).Append(T("seite.route_erst_ansehen"));
    /// <summary>So viele Tage geht man vom Ausgangspunkt zum Einstieg. Die andere Seite des Bergs ist weiter weg.</summary>
    private int Tage(Route r) => _kern.Gelaende!.Route(r.Id) is { Felder.Length: > 1 } w && Meter(_z.Ausgang, w.Felder[0]) >= 4000 ? Umzugstage(_z.Ausgang, w.Felder[0]) : 0;
    private string RouteNehmen(int nr)
    {
        if (nr >= 0) NaechsteRoute(SeitenHilfe.Stelle + nr); if (!_z.ErstAnsehen && Zielroute is { } ziel) _z.Anweg = Tage(ziel); foreach (var t in _z.Teams.Skip(1)) PasseZielAn(t); _z.GepacktFuer = Packschluessel; return Seitennamen.Packliste;
    }
}
