using MountainMaster.Kern.Leiten;

namespace MountainMaster.Kern.Seiten.Spiel;

public sealed partial class Spielwerte
{
    private const string Mitreden = "mitreden";
    private bool _gehoert;

    /// <summary>
    /// Ohne Chef plant die Gruppe gemeinsam (P179, P182): Jeder schaut mit seinem eigenen Wissen auf die Idee des Spielers. Passt einem etwas nicht, sagt er es, bevor es losgeht.
    /// Mit Lagern entscheidet stattdessen der Leiter.
    /// </summary>
    private bool Einwand_vor_dem_Start()
    {
        if (_gehoert) { _gehoert = false; return false; }
        if (MitLagern || Lehre is not null || Kind is not null || _z.ErstAnsehen || _kern.Gelaende is null || _z.Teams[0].Leute.Count < 2) return false;
        int ich = _z.Teams[0].Leute[0]; var linie = _kern.Ansicht.LinieAus(Planlinie);
        var gruppe = Gepackt().Where(r => _z.Teams[0].Leute.Contains(r.Wer)).Select(r => _kern.MitgliedMit(r, r.Wer == ich)).ToList(); int wer = gruppe.FindIndex(m => m.Wer.Nummer == ich); if (wer < 0 || gruppe.Count < 2) return false;
        gruppe[wer].Ziel = Wichtigkeit;
        var e = _kern.Gruppenplan.Plane(gruppe, wer, linie, new[] { linie.Start }, new[] { linie.Ziel }, Anfang.ToDateTime(new TimeOnly(9, 0)), haken: !_z.Frei, spieler: (ich, 0), nurIdee: true);
        var sagen = e.Einwaende.Where(x => x.Wer != ich).GroupBy(x => x.Wer).Select(g => g.Last()).ToList(); if (sagen.Count == 0) return false;
        var ohne = e.SagtAb.Where(n => n != ich).ToList(); var gegen = Gegenvorschlag(gruppe, wer, linie);
        _t = new Tourstand { Frage = Mitreden, Ohne = ohne, Gruppenfrage = Fmt.Fest(() => T(ohne.Count == 0 ? "seite.gruppe_titel" : ohne.Count == 1 ? "seite.gruppe_titel_einer" : "seite.gruppe_titel_mehrere", ("zahl", ohne.Count))),
            // Je Grund eine Zeile mit allen, die ihn nennen. Zuerst, wer gar nicht mitkommt (FIX-14, Punkt 99)
            Gruppengruende = Fmt.Fest(() => sagen.GroupBy(x => (Nicht: ohne.Contains(x.Wer), x.Was)).OrderByDescending(g => g.Key.Nicht).ThenByDescending(g => g.Count()).Select(g => new[] { T(g.Key.Nicht ? g.Count() == 1 ? "seite.gruppe_nicht" : "seite.gruppe_nicht_mehrere" : g.Count() == 1 ? "seite.gruppe_sagt" : "seite.gruppe_sagt_mehrere", ("name", string.Join(", ", g.Select(x => Rufname(x.Wer)))), ("was", T(Einwandschluessel(g.Key.Was)))) })).Select(z => z[0]).ToList() };
        if (gegen is var (von, weg, weise)) { _t.Gegenweg = weg; int n = gruppe[von].Wer.Nummer; _t.Gegenknopf = Fmt.Fest(() => weise is { } id ? T("seite.gruppe_gegen", ("name", Rufname(n)), ("route", Routenname(id) ?? _kern.Gelaende!.Route(id)!.Name)) : T("seite.gruppe_gegen_eigen", ("name", Rufname(n)))); }
        return true;
    }

    /// <summary>
    /// Die Begleiter bringen ein, was sie auf ihrer eigenen Karte finden (P179, P182). Vorgeschlagen wird der Weg eines Begleiters, mit dem mehr von ihnen einverstanden sind als mit der Idee, sonst keiner.
    /// </summary>
    private (int Von, Planlinie Weg, string? Route)? Gegenvorschlag(List<Entscheiden.Mitglied> gruppe, int ich, MountainMaster.Kern.Linien.Linie idee)
    {
        var wann = Anfang.ToDateTime(new TimeOnly(9, 0)); // Anfangen darf ein Gegenvorschlag an jedem bekannten Einstieg zu diesem Gipfel
        var starts = Routen(Berg).Select(r => _kern.Gelaende!.Route(r.Id)).Where(r => r is { Felder.Length: > 1 } && r.Felder[^1] == idee.Ziel).Select(r => r!.Felder[0]).Append(idee.Start).Distinct().ToArray();
        var alle = _kern.Gruppenplan.Plane(gruppe, ich, idee, starts, new[] { idee.Ziel }, wann, haken: !_z.Frei);
        var pers = gruppe.Select(m => m.Jetzt(wann)).ToArray(); var g = _kern.Gelaende!;
        int Dafuer(Gruppenergebnis e, int j) => Enumerable.Range(0, gruppe.Count).Count(i => i != ich && _kern.Leiterregeln.E.Gefahr(pers[i], e.Sicht[i][j]) <= e.Grenzen[i]);
        int DieIdee() { for (int j = 0; j < alle.Vorschlaege.Count; j++) if (ReferenceEquals(alle.Vorschlaege[j].Linie, idee)) return j; return 0; }
        int alt = DieIdee(), dafuer = Dafuer(alle, alt); (int Von, MountainMaster.Kern.Linien.Linie Linie)? best = null;
        for (int j = 0; j < alle.Vorschlaege.Count; j++) { var v = alle.Vorschlaege[j]; if (j != alt && v.Von != ich && Dafuer(alle, j) is var d && d > dafuer) (best, dafuer) = ((v.Von, v.Linie), d); }
        // Auf der Karte stehen auch die bekannten Routen zu diesem Gipfel. Wem die Idee nicht passt, der bringt die ein
        int sagt = Enumerable.Range(0, gruppe.Count).FirstOrDefault(i => i != ich && _kern.Leiterregeln.E.Gefahr(pers[i], alle.Sicht[i][alt]) > alle.Grenzen[i], -1);
        if (sagt >= 0) foreach (var id in Routen(Berg).Select(r => r.Id))
        {
            if (g.Route(id) is not { Felder.Length: > 1 } r || r.Felder[^1] != idee.Ziel || r.Nr == idee.Route?.Nr || _z.Frei && FreieLinie(id) is not null) continue;
            var l = MountainMaster.Kern.Linien.Linie.Aus(r); var einzeln = _kern.Gruppenplan.Plane(gruppe, ich, l, starts, new[] { idee.Ziel }, wann, haken: !_z.Frei, nurIdee: true);
            if (Dafuer(einzeln, 0) is var d && d > dafuer) (best, dafuer) = ((sagt, l), d);
        }
        if (best is not var (von, linie)) return null; double hoch = 0; for (int i = 1; i < linie.Anzahl; i++) hoch += Math.Max(0, g.Z[linie.Felder[i]] - g.Z[linie.Felder[i - 1]]);
        var weg = new Planlinie { Route = linie.Route?.Id ?? "", Name = linie.Route?.Name ?? "", Felder = linie.Route is null ? linie.Felder.ToArray() : Array.Empty<int>(), Ergaenzt = linie.Route is null ? Enumerable.Range(0, linie.Anzahl).Where(linie.Ergaenzt).ToArray() : Array.Empty<int>(), Hoehenmeter = hoch, Gegend = _z.Gebiet, Ziel = _z.Berg };
        return (von, weg, linie.Route?.Id);
    }
    private static string Einwandschluessel(Planeinwand e) => e switch { Planeinwand.ZuSchwer => "leiten.einwand_zu_schwer", Planeinwand.ZuUnbekannt => "leiten.einwand_zu_unbekannt", Planeinwand.Unmoeglich => "leiten.einwand_unmoeglich", _ => "leiten.einwand_zu_gefaehrlich" };

    /// <summary>So losgehen, ohne die, die absagen, oder noch einmal planen. Sagen alle anderen ab, bleibt nur das Planen.</summary>
    private IEnumerable<string> Mitredeantworten()
    {
        if (_t.Ohne.Count < _z.Teams[0].Leute.Count - 1) yield return _t.Ohne.Count == 0 ? T("seite.gruppe_los") : T("seite.gruppe_ohne", ("namen", string.Join(", ", _t.Ohne.Select(n => _kern.Kartei.Finde(n)?.Name.Split(' ')[0] ?? ""))));
        if (_t.Gegenweg is not null) yield return Fmt.Lies(_t.Gegenknopf);
        yield return T("seite.gruppe_planen");
    }
    private string Mitgeredet(int nr)
    {
        var ohne = _t.Ohne; bool gehtOhne = ohne.Count < _z.Teams[0].Leute.Count - 1;
        if (nr < 0) { _t = new Tourstand(); return Seitennamen.Packliste; }
        // Den Weg des Begleiters nehmen: Er ist jetzt der Plan, gepackt wird dafür neu angesehen
        if (_t.Gegenweg is { } gegen && nr == (gehtOhne ? 1 : 0)) { _z.Linien.Gewaehlt = gegen; if (!gegen.Eigene) _z.Route = gegen.Route; _t = new Tourstand(); return Seitennamen.Packliste; }
        if (!gehtOhne || nr != 0) { _t = new Tourstand(); return InKarriere ? Seitennamen.Packliste : Seitennamen.Ziel; }
        foreach (int n in ohne) _z.Teams[0].Leute.Remove(n); _t = new Tourstand(); _gehoert = true; return TourStarten();
    }
}
