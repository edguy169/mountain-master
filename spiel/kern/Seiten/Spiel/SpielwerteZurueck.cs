using System.Text.Json.Nodes;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Leiten;

namespace MountainMaster.Kern.Seiten.Spiel;

// Nach Gipfel oder Abbruch geht es zurück an den Ausgangspunkt, und erst „nach Hause“ bringt den Bericht (SPIELTEST-2, Punkt 6 und Merkliste 4, P323)
public sealed partial class Spielwerte
{
    private const string NaechstesZiel = "naechstes_ziel";

    /// <summary>Feste Touren der Kindheit, eigene Touren der Jugend und Abenteuer enden wie bisher.</summary>
    private bool DarfBleiben => _t.Abenteuer is null && Kind is null && Lehre is null && !Eigen && !_t.OhneRoute;

    /// <summary>Eine Tour ohne Lager ist zu Ende. Sind sie heil unten, fragt das Spiel, was noch kommt, sonst ist Schluss.</summary>
    private string ZurueckOderSchluss()
    {
        if (!DarfBleiben || _t.Erkundet || _kern.Koerper(_t.Ich).Tot || Gruppe is not { Stand: Gruppenstand.Unten } || _kern.Bergtour!.Verlauf.Stuecke.Count == 0) return Beende();
        StelleRekordbuch(); _t.Tagebuch.AddRange(Szenentagebuch()); var ende = Tourtag.AddDays(1); var (linie, bis, ab) = Geklettert(); _t.Letzter = new Tourbericht { Tag = Tourtag, Linie = linie, Glied = bis, Ab = ab }; NachDerUhr(_t.Letzter); Merke(Titel);
        var vorher = _kern.Bergtour!.Verlauf.Unten(ende); _t.Unterwegs = false; (_t.TageGewartet, _t.TageErkundet) = vorher;
        foreach (int n in _t.Leute.Where(n => _kern.Koerper(n).Tot).ToArray()) Streiche(n);
        StelleTour(ende, false); BisHeute(ende); _t.Zurueck = true; return Seitennamen.Expedition;
    }
    /// <summary>Wer tot ist, steht nicht mehr im Team.</summary>
    private void Streiche(int n) { int i = _z.Teams[0].Leute.IndexOf(n); if (i < 0) return; _z.Teams[0].Leute.Remove(n); if (i < _z.Packliste!.Count) _z.Packliste.RemoveAt(i); _z.GepacktFuer = Packschluessel; _t.Leute.Remove(n); }

    /// <summary>Hält fest, was beim Ziel eben herausgekommen ist, so wie es später im Bericht steht.</summary>
    private void Merke(string titel)
    {
        var bisher = _t.Bericht; _t.Bericht = _t.Letzter; _t.Ziele.Add(Zielzeilen().Select(z => new[] { z["name"]!.GetValue<string>(), z["wert"]!.GetValue<string>(), z["art"]!.GetValue<string>() }).Prepend(new[] { T("seite.ziel_nr", ("nr", _t.Ziele.Count + 1)), titel, "" }).ToList()); _t.Bericht = bisher;
    }
    /// <summary>Alle gemerkten Ziele, dann das letzte, wenn seit dem letzten Merken noch etwas geschah.</summary>
    private IEnumerable<JsonObject> MitFrueherenZielen(IEnumerable<JsonObject> jetzt)
    {
        foreach (var z in _t.Ziele.SelectMany(z => z)) yield return Paar(z[0], z[1], z[2]); if (_t.NurGemerkt) yield break;
        if (_t.Ziele.Count > 0) yield return Paar(T("seite.ziel_nr", ("nr", _t.Ziele.Count + 1)), Titel); foreach (var z in jetzt) yield return z;
    }

    /// <summary>Nach Hause. Ist seit der Rückkehr nichts mehr geschehen, zeigt der Bericht nur die gemerkten Ziele und die letzte Linie.</summary>
    private string NachHause()
    {
        _t.Zurueck = false; if (_t.Expedition) { Ex!.FahrHeim(); return NachTag(); }
        if (_t.Letzter is null || _kern.Bergtour!.Verlauf.Stuecke.Count > 0) return Beende();
        _t.NurGemerkt = true; _t.Bericht = _t.Letzter; NachEigenerLinie(_t.Bericht); _t.Ergebnis = null; _t.Laeuft = _t.Unterwegs = false; _t.Frage = ""; _kern.BeendeMitAnderen(); return Seitennamen.Bericht;
    }

    /// <summary>Die Knöpfe dazu: noch ein Ziel, eine andere Route, mit anderen Leuten, nach Hause.</summary>
    private List<(string, Func<string>)> Weitermachen(bool heim)
    {
        var l = new List<(string, Func<string>)>();
        if (Berge(Gebiet).Count() > 1) l.Add((T("seite.zurueck_anderer_berg"), () => Frage(NaechstesZiel)));
        if (Ex is not null && KannWechseln) l.Add((T("seite.grund_andere_route"), RouteSuchen));          // ohne Lager steht der Knopf schon darunter
        if (Ex is null || Ex.Leiter == _t.Ich) l.Add((T("seite.zurueck_andere_leute"), Umbesetzen));
        if (heim) l.Add((T("seite.spiel_heimfahren"), NachHause));
        return l;
    }
    private IReadOnlyList<Reiseberg> AndereBerge() => Berge(Gebiet).Where(b => b.Id != _z.Berg).ToList();
    private void NeuesZielBeginnen() { if (!_t.NeuesZiel) { _t.BergVorher = _z.Berg; _t.RouteVorher = _z.Route; _t.LinieVorher = _z.Linien.Gewaehlt; _t.TeamVorher = _z.Teams[0].Leute.ToList(); _t.NeuesZiel = true; } }
    private string AndererBerg(Reiseberg b)
    {
        NeuesZielBeginnen(); _z.Berg = b.Id; _z.Linien.Gewaehlt = null; _z.Route = (Routen(b).FirstOrDefault(r => r.Wichtig == "A") ?? Routen(b)[0]).Id; PackeFuer(Planlinie); return Seitennamen.Packliste;
    }
    private string Umbesetzen() { NeuesZielBeginnen(); _t.Umbesetzen = true; _z.GezeigtesTeam = 0; return Seitennamen.Team; }
    public bool Umbesetzt => _t.Laeuft && _t.Umbesetzen;
    public string UmbesetztWeiter() { _t.Umbesetzen = false; PackeFuer(Planlinie); return Seitennamen.Packliste; }
    public string UmbesetzenAbbrechen() { _t.Umbesetzen = false; Verwerfen(); return Seitennamen.Expedition; }
    private void Verwerfen()
    {
        if (!_t.NeuesZiel) return; _t.NeuesZiel = false; _z.Berg = _t.BergVorher; _z.Route = _t.RouteVorher; _z.Linien.Gewaehlt = _t.LinieVorher;
        if (!_z.Teams[0].Leute.SequenceEqual(_t.TeamVorher)) { _z.Teams[0].Leute.Clear(); _z.Teams[0].Leute.AddRange(_t.TeamVorher); Packe(); }
    }

    /// <summary>Wie viele Tage man zum nächsten Ausgangspunkt geht. Im Anmarsch nach Konzept P74 sind es rund 6 km Luftlinie am Tag.</summary>
    private int Umzugstage(int von, int nach) { var g = _kern.Gelaende!; double x = (double)g.X[von] - g.X[nach], y = (double)g.Y[von] - g.Y[nach]; double km = Math.Sqrt(x * x + y * y) / 1000; return km < .5 ? 0 : Math.Max(1, (int)Math.Ceiling(km / 6)); }

    /// <summary>Gepackt ist für das neue Ziel. Die alte Expedition wird abgebaut, wer schon da ist, bleibt, wie es ihm geht.</summary>
    private string BeginneNeuesZiel(Planlinie linie)
    {
        if (Ex is not null) { StelleRekordbuch(); var (l, bis, ab) = Geklettert(); _t.Letzter = new Tourbericht { Tag = Tourtag, Linie = l, Glied = bis, Ab = ab }; NachDerUhr(_t.Letzter); // Gemerkt wird das alte Ziel: Berg und Route stehen dafür kurz wieder wie vorher
            var neu = (_z.Berg, _z.Route, _z.Linien.Gewaehlt); (_z.Berg, _z.Route, _z.Linien.Gewaehlt) = (_t.BergVorher, _t.RouteVorher, _t.LinieVorher); Merke(Titel); (_z.Berg, _z.Route, _z.Linien.Gewaehlt) = neu; }
        var tag = Tourtag; int von = _kern.Ansicht.LinieAus(_t.LinieVon ?? Planlinie).Start; var da = _t.Leute.ToHashSet();
        if (Ex is not null) { _t.Tagebuch.AddRange(Lagertagebuch()); _kern.BeendeExpedition(); _t.Expedition = false; }
        Gilt(linie); int nach = _kern.Ansicht.LinieAus(Planlinie).Start; tag = tag.AddDays(Umzugstage(von, nach));
        var neue = _z.Teams[0].Leute.Where(n => !da.Contains(n)).ToList(); if (neue.Count > 0) _kern.BeginneTour(neue, nach, tag); _t.Leute = _z.Teams[0].Leute.ToList(); _t.NeuesZiel = _t.Zurueck = false; _t.LinieVon = null;
        if (MitLagern) { _t.Expedition = true; if (!StarteExpedition(tag, null, true)) { _t.Expedition = false; StelleTour(tag, false); return Frage(KeineLagerHier); } } else StelleTour(tag, false);
        BisHeute(tag); return Seitennamen.Expedition;
    }
}
