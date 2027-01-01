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
        var ohne = e.SagtAb.Where(n => n != ich).ToList();
        string Vorname(int n) => _kern.Kartei.Finde(n)?.Name.Split(' ')[0] ?? "";
        _t = new Tourstand { Frage = Mitreden, Ohne = ohne, Gruppenfrage = Fmt.Fest(() => T(ohne.Count == 0 ? "seite.gruppe_titel" : ohne.Count == 1 ? "seite.gruppe_titel_einer" : "seite.gruppe_titel_mehrere", ("zahl", ohne.Count))),
            // Je Grund eine Zeile mit allen, die ihn nennen. Zuerst, wer gar nicht mitkommt (FIX-14, Punkt 99)
            Gruppengruende = Fmt.Fest(() => sagen.GroupBy(x => (Nicht: ohne.Contains(x.Wer), x.Was)).OrderByDescending(g => g.Key.Nicht).ThenByDescending(g => g.Count()).Select(g => new[] { T(g.Key.Nicht ? g.Count() == 1 ? "seite.gruppe_nicht" : "seite.gruppe_nicht_mehrere" : g.Count() == 1 ? "seite.gruppe_sagt" : "seite.gruppe_sagt_mehrere", ("name", string.Join(", ", g.Select(x => Vorname(x.Wer)))), ("was", T(Einwandschluessel(g.Key.Was)))) })).Select(z => z[0]).ToList() };
        return true;
    }
    private static string Einwandschluessel(Planeinwand e) => e switch { Planeinwand.ZuSchwer => "leiten.einwand_zu_schwer", Planeinwand.ZuUnbekannt => "leiten.einwand_zu_unbekannt", Planeinwand.Unmoeglich => "leiten.einwand_unmoeglich", _ => "leiten.einwand_zu_gefaehrlich" };

    /// <summary>So losgehen, ohne die, die absagen, oder noch einmal planen. Sagen alle anderen ab, bleibt nur das Planen.</summary>
    private IEnumerable<string> Mitredeantworten()
    {
        if (_t.Ohne.Count < _z.Teams[0].Leute.Count - 1) yield return _t.Ohne.Count == 0 ? T("seite.gruppe_los") : T("seite.gruppe_ohne", ("namen", string.Join(", ", _t.Ohne.Select(n => _kern.Kartei.Finde(n)?.Name.Split(' ')[0] ?? ""))));
        yield return T("seite.gruppe_planen");
    }
    private string Mitgeredet(int nr)
    {
        var ohne = _t.Ohne; bool gehtOhne = ohne.Count < _z.Teams[0].Leute.Count - 1;
        if (nr < 0) { _t = new Tourstand(); return Seitennamen.Packliste; }
        if (!gehtOhne || nr != 0) { _t = new Tourstand(); return InKarriere ? Seitennamen.Packliste : Seitennamen.Ziel; }
        foreach (int n in ohne) _z.Teams[0].Leute.Remove(n); _t = new Tourstand(); _gehoert = true; return TourStarten();
    }
}
