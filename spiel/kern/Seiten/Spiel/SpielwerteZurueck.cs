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
        _kern.RechneTourZuEnde(); if (!DarfBleiben || InKarriere && Gruppe is { WarOben: true } || _t.Erkundet || _kern.Koerper(_t.Ich).Tot || Gruppe is not { Stand: Gruppenstand.Unten } || _kern.Bergtour!.Verlauf.Stuecke.Count == 0 || Drueben) return Beende();
        if (MeineFahrt is not null) Kw!.Zeit.NachVersuch(); StelleRekordbuch(); HefteEin(Szenentagebuch); var ende = AlleUnten().AddDays(1); var (linie, bis, ab) = Geklettert(); _t.Letzter = new Tourbericht { Tag = Tourtag, Linie = linie, Glied = bis, Ab = ab }; NachDerUhr(_t.Letzter); Merke(() => Titel);
        var vorher = _kern.Bergtour!.Verlauf.Unten(ende); _t.Unterwegs = false; (_t.TageGewartet, _t.TageErkundet) = vorher;
        WerFehlt();
        StelleTour(ende, false); BisHeute(ende); _t.Zurueck = true; return Seitennamen.Expedition;
    }
    /// <summary>Der Tag, an dem der Letzte vom Team wieder unten ist.</summary>
    private DateOnly AlleUnten() => _kern.Bergtour!.Gruppen.Where(g => g.Stand == Gruppenstand.Unten && g.Lebende.Any(l => _t.Leute.Contains(l.Nummer))).Select(g => DateOnly.FromDateTime(g.Jetzt)).Append(Tourtag).Max();
    /// <summary>
    /// Nur wer wirklich unten ist und gehen kann, bleibt im Team (FIX-14, Punkte 1 bis 3). Was aus den anderen wurde, steht danach in einem Satz da. Wahr, wenn jemand fehlt.
    /// </summary>
    private bool WerFehlt()
    {
        bool fehlt = false; foreach (int n in _t.Leute.Where(n => n != _t.Ich).ToArray()) if (_kern.WoIst(n) is not Kern.Notfall.Verbleib.Bereit and var was)
        {
            fehlt = true; _t.Fehlen.RemoveAll(f => f.Wer == n); var f = new Fehlender { Wer = n, Was = was, Leiden = was == Kern.Notfall.Verbleib.Verletzt ? Kern.Notfall.Rueckkehr.Leidet(_kern.Koerper(n)) : null }; _t.Fehlen.Add(f); HefteEin(Tourtag, 20, () => Fehltsatz(f));
            Streiche(n, was == Kern.Notfall.Verbleib.Verletzt);
        }
        return fehlt;
    }
    private string Fehltsatz(Fehlender f) => T("seite.fehlt_" + Klein(f.Was.ToString()) + (f is { Was: Kern.Notfall.Verbleib.Verletzt, Leiden: null } ? "_so" : ""), ("name", _kern.Kartei.Finde(f.Wer)?.Name ?? ""), ("was", f.Leiden is { } l ? T(Koerpertexte.Schluessel(l)) : ""));
    /// <summary>Wer nicht mehr da ist, steht nicht mehr im Team. Kam er mit herunter, übernehmen die anderen, was allen gehört.</summary>
    private void Streiche(int n, bool erbt = false)
    {
        _t.Leute.Remove(n); _t.TeamVorher.Remove(n); int i = _z.Teams[0].Leute.IndexOf(n); if (i < 0) return; _z.Teams[0].Leute.Remove(n);
        if (_z.Packliste is { } p && i < p.Count)
        {
            var hatte = p[i]; p.RemoveAt(i); int leute = Math.Min(_z.Teams[0].Leute.Count, p.Count);
            if (erbt && leute > 0) foreach (var x in hatte.Where(x => x.Teil != Essen && (x.Modell.Length == 0 || x.Teil == Bewegung.Teil.Seil || !_kern.Lagerplaner.Packliste.Markt.Teil(x.Teil).FuerJeden))) p.Take(leute).MinBy(r => r.Sum(y => y.Kg))!.Add(x);
        }
        if (i < _z.Gepackte.Count && _z.Gepackte[i] == n) _z.Gepackte.RemoveAt(i); _z.GepacktFuer = Packschluessel;
    }

    /// <summary>Hält fest, was beim Ziel eben herausgekommen ist, so wie es später im Bericht steht.</summary>
    private void Merke(Func<string> titel)
    {
        var bisher = _t.Bericht; _t.Bericht = _t.Letzter; _t.Ziele.Add(Fmt.Fest(() => Zielzeilen().Select(Dreier).Prepend(new[] { T("seite.ziel_nr", ("nr", _t.Ziele.Count + 1)), titel(), "ziel" }))); _t.Bericht = bisher;
    }
    /// <summary>Alle gemerkten Ziele, dann das letzte, wenn seit dem letzten Merken noch etwas geschah.</summary>
    private IEnumerable<JsonObject> MitFrueherenZielen(IEnumerable<JsonObject> jetzt)
    {
        foreach (var z in _t.Ziele.SelectMany(z => z)) yield return Paar(Fmt.Lies(z[0]), Fmt.Lies(z[1]), z[2]); if (_t.NurGemerkt) yield break;
        if (_t.Ziele.Count > 0) yield return Paar(T("seite.ziel_nr", ("nr", _t.Ziele.Count + 1)), Titel, "ziel"); foreach (var z in jetzt) yield return z;
    }

    /// <summary>Nach Hause. Ist seit der Rückkehr nichts mehr geschehen, zeigt der Bericht nur die gemerkten Ziele und die letzte Linie.</summary>
    private string NachHause()
    {
        _t.Zurueck = false; if (_t.Expedition) { Ex!.FahrHeim(); return NachTag(); }
        if (_t.Letzter is null || _kern.Bergtour!.Verlauf.Stuecke.Count > 0) return Beende();
        _t.NurGemerkt = true; MerkeLawinen(); _t.Bericht = _t.Letzter; NachEigenerLinie(_t.Bericht); _t.Ergebnis = null; _t.Laeuft = _t.Unterwegs = false; _t.Frage = ""; if (!InKarriere) _kern.BeendeMitAnderen(); SchreibeFest(); return Seitennamen.Bericht;
    }

    /// <summary>Die Knöpfe dazu: noch ein Ziel, eine andere Route, mit anderen Leuten, nach Hause.</summary>
    private List<(string, Func<string>)> Weitermachen(bool heim)
    {
        var l = new List<(string, Func<string>)>();
        if (!InKarriere && Berge(Gebiet).Count() > 1) l.Add((T("seite.zurueck_anderer_berg"), () => Frage(NaechstesZiel)));
        if (Ex is not null && KannWechseln) l.Add((T("seite.grund_andere_route"), RouteSuchen));          // ohne Lager steht der Knopf schon darunter
        if (!InKarriere && (Ex is null || Ex.Leiter == _t.Ich)) l.Add((T("seite.zurueck_andere_leute"), Umbesetzen));
        if (heim) l.Add((T("seite.spiel_heimfahren"), NachHause));
        return l;
    }
    private IReadOnlyList<Reiseberg> AndereBerge() => Berge(Gebiet).Where(b => b.Id != _z.Berg).ToList();
    private void NeuesZielBeginnen() { if (!_t.NeuesZiel) { WerFehlt(); _t.BergVorher = _z.Berg; _t.RouteVorher = _z.Route; _t.LinieVorher = _z.Linien.Gewaehlt; _t.TeamVorher = _z.Teams[0].Leute.ToList(); _t.NeuesZiel = true; } }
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

    // ---- Allein und noch im Dunkeln (FIX-14, Teil B) --------------------------------------------------------------------------------------------------------------

    private const string NachtLos = "nacht_los";
    /// <summary>Die volle Stunde, in der es hell ist, wenn jemand allein und vor der Dämmerung losgehen will, sonst null. In der Kindheit und auf Zeit wird nicht gefragt.</summary>
    private int? AlleinVorDerDaemmerung(Entscheiden.Berggruppe g)
    {
        if (g.Lebende.Count() != 1 || Lehre is not null || Kind is not null || AufZeit || !_kern.Vorausschau.Lage(g.Feld, g.Jetzt).Dunkel) return null; var hell = _kern.Vorausschau.Hell(g.Jetzt).Von; return hell.Date == g.Jetzt.Date && hell > g.Jetzt ? hell.Hour + (hell.Minute > 0 ? 1 : 0) : null;
    }

    // ---- Kommt überhaupt jemand hinauf? (FIX-14, Punkt 4) ---------------------------------------------------------------------------------------------------------

    private const string NiemandVor = "niemand_vor";
    /// <summary>Der Satz, wenn es auf der Route eine Stelle gibt, über die keiner vom Team vorsteigen kann, sonst null. Wer erst schauen will oder schon eine Route hat, die geht, wird nicht gefragt.</summary>
    private string? Niemandsatz()
    {
        if (_t.OhneRoute) return null; if (Ex is { } x) return x.NiemandKannVor() is { } b ? Grundtext(b) : null; if (Gruppe is not { } g) return null;
        var q = new Entscheiden.Routenpruefung(_kern.Vorausschau, _kern.Entscheidung).Schwerstes(g.Lebende.ToList(), g.Auf, null, g.Jetzt, !_z.Frei); return q.Geht ? null : T(g.Lebende.Count() == 1 ? "seite.niemand_vor_allein" : "seite.niemand_vor");
    }
    private string KannWerVor() => Niemandsatz() is null ? Seitennamen.Expedition : Frage(NiemandVor);

    // ---- Am Gipfel den Weg hinunter ändern (SPIELTEST-2, Punkt 7 und Merkliste 8) ---------------------------------------------------------------------------------

    private const string AbstiegFrage = "abstieg_wahl";
    private static IEnumerable<int> Wegfelder(Bewegung.Weg w) => w.Stellen.SelectMany(s => s.Glieder).Select(x => x.Feld);
    /// <summary>Endet die Route so weit weg vom Basislager, dass es eine andere Seite ist?</summary>
    private bool AndereSeite(Bewegung.Weg ab, int heim) => Umzugstage(ab.Stellen[^1].FeldBis, heim) > 0;
    /// <summary>Kommen sie von dort auch zu Fuß nicht mehr zurück?</summary>
    private bool Abgeschnitten(Bewegung.Weg ab, int heim) => AndereSeite(ab, heim) && Bewegung.Fussweg.Suche(_kern.Gelaende!, ab.Stellen[^1].FeldBis, heim) is null;
    /// <summary>Kommt man auf der anderen Seite im Tal an? Dann ist die Tour dort zu Ende (FIX-13, Fund 54).</summary>
    private bool EndetImTal(Bewegung.Weg ab, int heim) => ab.Stellen[^1].FeldBis is var unten && unten != heim && AndereSeite(ab, heim) && Bewegung.Abstiegssuche.Talorte(_kern.Gelaende!).Contains(unten);
    /// <summary>Die anderen Wege hinunter, solange sie oben stehen. In der Expedition führt der eigene Weg über die Lager, zur Wahl steht dann nur eine andere Seite.</summary>
    private List<(string Name, Bewegung.Weg Ab, bool Drueben)> Abstiege()
    {
        var aus = new List<(string, Bewegung.Weg, bool)>();
        if (!_t.Laeuft || !_t.Unterwegs || _t.Erkundet || Lehre is not null || Kind is not null || Gruppe is not { Abwaerts: true, Stelle: 0, WarOben: true, Stand: Gruppenstand.Unterwegs } g) return aus;
        if (_t.Expedition && (Ex is not { } x || x.Leiter != _t.Ich && g.Fuehrer?.Nummer != _t.Ich) || _t.Expedition && !g.Gipfeltag) return aus;
        int heim = _t.Expedition ? Ex!.Lager[0].Feld : _kern.Bergtour!.Verlauf.Ausgangspunkt; var schon = new List<List<int>> { Wegfelder(g.Ab).ToList() };
        // Zur Wahl stehen nur Wege, die man wirklich hinunter nimmt: der eigene und die üblichen Abstiege, nicht jede Linie durch die Wand
        var eigen = g.Auf.Hinunter(); if (!_t.Expedition && schon.All(s => !s.SequenceEqual(Wegfelder(eigen)))) { schon.Add(Wegfelder(eigen).ToList()); aus.Add((T("seite.abstieg_eigen"), eigen, false)); }
        foreach (var r in Bekannte(Berg).Concat(Hinunter(Berg)).Where(r => _kern.Gelaende!.Route(r.Id) is { LeichtesterWeg: true } or { NurHinunter: true }))
        {
            var w = _kern.GewaehlterAbstieg(g.Auf, g.Ab, r.Id); if (ReferenceEquals(w, g.Ab)) continue; bool drueben = Abgeschnitten(w, heim) || !_t.Expedition && EndetImTal(w, heim); var felder = Wegfelder(w).ToList();
            if (_t.Expedition && !AndereSeite(w, heim) || schon.Any(s => s.SequenceEqual(felder))) continue; schon.Add(felder); aus.Add((Routenname(r.Id)!, w, drueben));
        }
        return aus.OrderBy(a => a.Item3).ThenBy(a => a.Item2.LaengeM).ToList();
    }
    /// <summary>Was man wissen muss, um zu wählen, in einem Satz: wie lange es dauert, was abzuseilen ist, wie schwer es wird und wo man unten ankommt.</summary>
    private string Abstiegssatz(string name, Bewegung.Weg w, bool drueben, bool plan = false)
    {
        var g = Gruppe!; int stunden = Math.Max(1, (int)Math.Round(_kern.Vorausschau.Strecke(g.Lebende.ToList(), w, g.Jetzt, true).Stunden));
        var teile = new List<string> { name, T(stunden == 1 ? "seite.spiel_etwa_stunde" : "seite.spiel_etwa_stunden", ("zahl", stunden)) };
        double seil = w.Stellen.Where(s => s.Abseilen).Sum(s => s.LaengeM); int wert = w.Stellen.Where(s => s.Klettern && !s.Abseilen).Select(s => s.Wert).DefaultIfEmpty(0).Max();
        if (seil >= 1) teile.Add(T("seite.abstieg_seil", ("meter", Fmt.Meter(Math.Max(10, Math.Round(seil / 10) * 10))))); teile.Add(wert > 0 ? T("seite.abstieg_wert", ("wert", wert)) : T(seil >= 1 ? "seite.abstieg_sonst_fuss" : "seite.abstieg_fuss"));
        teile.Add(T(drueben ? "seite.abstieg_drueben" : !_t.Expedition ? "seite.abstieg_zurueck" : plan ? "seite.abstieg_lager" : "seite.abstieg_basis")); return string.Join(", ", teile);
    }
    /// <summary>Wie wahrscheinlich es ihn auf diesem Weg schwer erwischt, und was er davon hält, nach dem, was er jetzt weiß (K808, FIX-15 B, Fund 29).</summary>
    private (double Chance, string Urteil) Abstiegsgefahr(Bewegung.Weg w)
    {
        var g = Gruppe!; var leute = g.Lebende.OrderByDescending(l => l.Nummer == _t.Ich).ToList(); var ich = leute[0]; var e = _kern.Entscheidung; var p = ich.Jetzt(g.Jetzt);
        double chance = _kern.Vorausschau.Ganz(leute, w, 0, g.Jetzt, true, false, false).Schlimm[0];
        var m = new Entscheiden.Moeglichkeit(Entscheiden.Was.Abstieg) { Chance = chance, Rueckweg = 1 };
        double grenze = e.Grenze(p, new Entscheiden.Zielumstand(ich.Ziel, g.Neuland, false, false, false, ich.Familie, ich.NachScheitern));
        string meinung = Entscheiden.Entscheidungstexte.Meinung(e, p, m, e.Gefahr(p, m), grenze); return (chance, T("seite.abstieg_urteil_" + meinung[(meinung.LastIndexOf("meinung_", StringComparison.Ordinal) + 8)..]));
    }
    /// <summary>Die Wege zur Wahl, je als Satz, zuletzt der, auf dem sie sind. Beim sichersten steht es dabei. Ruhm zählt dafür nicht.</summary>
    private List<string> Abstiegsantworten()
    {
        var wege = Abstiege().Append((Name: T("seite.abstieg_bleibt"), Ab: Gruppe!.Ab, Drueben: Abgeschnitten(Gruppe!.Ab, _t.Expedition ? Ex!.Lager[0].Feld : _kern.Bergtour!.Verlauf.Ausgangspunkt))).ToList();
        var gefahr = wege.Select(a => Abstiegsgefahr(a.Ab)).ToList(); double beste = gefahr.Min(x => x.Chance); int sicherste = gefahr.FindIndex(x => x.Chance <= beste);
        return wege.Select((a, i) => Abstiegssatz(a.Name, a.Ab, a.Drueben, i == wege.Count - 1) + ", " + gefahr[i].Urteil + (i == sicherste ? ", " + T("seite.abstieg_sicherster") : "")).ToList();
    }
    public bool KannAbstieg => Abstiege().Count > 0;
    public string AbstiegFragen() => Frage(AbstiegFrage);
    private string AbstiegNehmen(int nr)
    {
        if (Abstiege() is var l && (nr < 0 || nr >= l.Count) || Gruppe is not { } g) return TourSeite; _kern.Bergtour!.WaehleAbstieg(g, l[nr].Ab); _kern.Szenen?.Umgeplant(); return Weiter();
    }
    /// <summary>Sie sind auf der anderen Seite heruntergekommen und kommen zu Fuß nicht zurück. Dort ist die Tour zu Ende.</summary>
    private bool Drueben => Gruppe is { Stand: Gruppenstand.Unten, Daheim: < 0, WarOben: true } g && (_t.Expedition ? g.Gipfeltag && Abgeschnitten(g.Ab, Ex!.Lager[0].Feld) : AndereSeite(g.Ab, _kern.Bergtour!.Verlauf.Ausgangspunkt));

    /// <summary>Vor dem Start stehen dieselben Wege hinunter zur Wahl wie oben: die üblichen, nicht jede Route am Berg.</summary>
    private IReadOnlyList<Route> Abstiegsrouten(Reiseberg b) => Routen(b).Concat(Kinderwahl is null ? Hinunter(b) : Array.Empty<Route>()).Where(r => r.LeichtesterWeg || r.NurHinunter).ToList();

    /// <summary>Wie viele Tage man zum nächsten Ausgangspunkt geht. Im Anmarsch nach Konzept P74 sind es rund 6 km Luftlinie am Tag.</summary>
    private int Umzugstage(int von, int nach) { var g = _kern.Gelaende!; double x = (double)g.X[von] - g.X[nach], y = (double)g.Y[von] - g.Y[nach]; double km = Math.Sqrt(x * x + y * y) / 1000; return km < .5 ? 0 : Math.Max(1, (int)Math.Ceiling(km / 6)); }

    /// <summary>Gepackt ist für das neue Ziel. Die alte Expedition wird abgebaut, wer schon da ist, bleibt, wie es ihm geht.</summary>
    private string BeginneNeuesZiel(Planlinie linie)
    {
        if (Ex is not null) { StelleRekordbuch(); var (l, bis, ab) = Geklettert(); _t.Letzter = new Tourbericht { Tag = Tourtag, Linie = l, Glied = bis, Ab = ab }; NachDerUhr(_t.Letzter); // Gemerkt wird das alte Ziel: Berg und Route stehen dafür kurz wieder wie vorher
            var neu = (_z.Berg, _z.Route, _z.Linien.Gewaehlt); (_z.Berg, _z.Route, _z.Linien.Gewaehlt) = (_t.BergVorher, _t.RouteVorher, _t.LinieVorher); Merke(() => Titel); (_z.Berg, _z.Route, _z.Linien.Gewaehlt) = neu; }
        var tag = Tourtag; int von = _kern.Ansicht.LinieAus(_t.LinieVon ?? Planlinie).Start; var da = _t.Leute.ToHashSet();
        if (Ex is not null) { HefteEin(Lagertagebuch); _kern.BeendeExpedition(); _t.Expedition = false; }
        Gilt(linie); int nach = _kern.Ansicht.LinieAus(Planlinie).Start; tag = tag.AddDays(Umzugstage(von, nach));
        var neue = _z.Teams[0].Leute.Where(n => !da.Contains(n)).ToList(); if (neue.Count > 0) _kern.BeginneTour(neue, nach, tag); _t.Leute = _z.Teams[0].Leute.ToList(); _t.NeuesZiel = _t.Zurueck = false; _t.LinieVon = null;
        if (MitLagern) { _t.Expedition = true; if (!StarteExpedition(tag, null, true)) { _t.Expedition = false; StelleTour(tag, false); return Frage(KeineLagerHier); } } else StelleTour(tag, false);
        BisHeute(tag); return KannWerVor();
    }
}
