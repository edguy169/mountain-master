using System.Text.Json.Nodes;
using Teil = MountainMaster.Kern.Bewegung.Teil;

namespace MountainMaster.Kern.Seiten.Spiel;

// Die Packliste erklärt sich (SPIELTEST-1, Punkt 3): wofür ein Teil auf dieser Route gut ist, was fehlt und was für die Lager bereitliegt
public sealed partial class Spielwerte
{
    private const string Grundanfang = "lager.grund_";
    private string Wofuer(string teil)
    {
        if (teil == Essen) return T("seite.pack_wofuer_essen"); string? grund = _z.GepacktFuer.Length == 0 && !_t.Laeuft ? null : Bedarf().Liste[teil]?.Grund; return grund is null || !grund.StartsWith(Grundanfang, StringComparison.Ordinal) ? T("seite.pack_wofuer_nichts") : T("seite.pack_wofuer_" + grund[Grundanfang.Length..]);
    }
    /// <summary>Was die eigene Figur für nötig hält und was jetzt in keinem Rucksack mehr ist. Was für alle Fälle dabei war, zählt nicht.</summary>
    /// <summary>Am Start steht, dass alles gepackt ist, oder was trotz der Warnung beim Packen fehlt (FIX-13, Fund 32).</summary>
    private string Bereitsatz(Entscheiden.Berggruppe g)
    {
        string uhr = Fmt.Uhr(g.Jetzt.Hour); if (Kern.Notfall.Rueckkehr.KannNichtGehen(_kern.Koerper(_t.Ich))) return T("seite.spiel_ich_kann_nicht"); var fehlt = _z.Packliste is null || _z.GepacktFuer != Packschluessel || !Betritt() ? Array.Empty<string>() : Fehlendes().Select(f => f!["name"]!.GetValue<string>()).ToArray(); return fehlt.Length == 0 ? T("seite.spiel_bereit", ("uhr", uhr)) : T("seite.spiel_bereit_fehlt", ("was", string.Join(", ", fehlt)), ("uhr", uhr));
    }
    private JsonArray Fehlendes()
    {
        var (p, _) = Bedarf(); var packs = _z.Packliste!; var l = new List<JsonNode?>(); JsonObject Z(string name, string grund) => new() { ["name"] = name, ["grund"] = grund };
        foreach (var z in p.Zeilen.Where(z => !z.FuerHochtraeger && !z.Reserve && (z.Modell is not null || !MitLagern || z.Teil == Kern.Packliste.Abseilhaken)))
        {
            double da = packs.SkipLast(1).Sum(s => s.Where(x => x.Teil == z.Teil).Sum(x => x.Modell.Length > 0 ? 1 : x.Menge)); if (da >= z.Menge) continue;
            string name = Teilname(new Packstueck { Teil = z.Teil, Modell = z.Modell?.Id ?? "", Menge = z.Menge - da }); bool heim = z.Teil == Kern.Packliste.Abseilhaken || z.Teil == Teil.Seil && (z.Grund == "lager.grund_seil_abseilen" || p.Zeilen.Any(y => y.Teil == Kern.Packliste.Abseilhaken));
            // Braucht jeder eins, steht dabei, wem es fehlt (FIX-14, Fund 103)
            var leute = _z.Teams[0].Leute; var wem = leute.Count > 1 && Math.Abs(z.Menge - leute.Count) < .01 ? leute.Where((_, i) => i < packs.Count - 1 && !packs[i].Any(x => x.Teil == z.Teil)).Select(Rufname).ToArray() : Array.Empty<string>();
            string teil = z.Modell is not null && z.Menge - da > 1 ? T("seite.pack_mal", ("zahl", Fmt.Zahl(z.Menge - da)), ("name", name)) : name; l.Add(Z(wem.Length is > 0 and var ohne && ohne < leute.Count ? T("seite.pack_fehlt_wem", ("was", teil), ("wer", string.Join(", ", wem))) : teil, heim ? T("seite.warnung_rueckweg") : Wofuer(z.Teil)));
        }
        if (!MitLagern) { double soll = Esstage(_z.Teams[0].Leute.Select(K).ToArray(), p) * _z.Teams[0].Leute.Count, da = packs.SkipLast(1).Sum(s => s.Where(x => x.Teil == Essen).Sum(x => x.Menge)); if (da < soll - .01) l.Add(Z(Teilname(new Packstueck { Teil = Essen, Menge = soll - da }), Wofuer(Essen))); }
        return Liste(l);
    }

    /// <summary>Muss man auf dem Rückweg abseilen und fehlt dafür das Seil oder die Haken in den Rucksäcken (SPIELTEST-2, Punkt 32)? Dann warnt die Figur, bevor es losgeht.</summary>
    private bool RueckwegFehlt()
    {
        if (_t.OhneRoute || _z.Packliste is not { } packs || !Betritt()) return false; var (p, _) = Bedarf(); if (!p.Zeilen.Any(z => z.Teil == Kern.Packliste.Abseilhaken || z.Grund == "lager.grund_seil_abseilen")) return false;
        if (AufTour) return Seilschaft.Any() && !Seilschaft.Any(m => Rucksaecke().SelectMany(x => x).Any(x => x.Teil == Teil.Seil));
        double Da(string teil) => packs.SkipLast(1).Sum(s => s.Where(x => x.Teil == teil).Sum(x => x.Modell.Length > 0 ? 1 : x.Menge));
        return Da(Teil.Seil) < 1 || p.Zeilen.Where(z => z.Teil == Kern.Packliste.Abseilhaken).Any(z => Da(z.Teil) < z.Menge);
    }

    /// <summary>Was für jedes Lager im Basislager bereitliegt, nach dem Plan des Leiters. Leer ohne Lager.</summary>
    private JsonArray Lagerbedarf()
    {
        if (!MitLagern) return new JsonArray(); if (_lagerFuer != Packschluessel) { _lagerFuer = Packschluessel; var v = Planprobe(); _plan = v?.Plan; _lager = v?.Plan.Bedarf.Select((b, i) => (v.Karte.Feld(i + 1), v.Plan.Hoehen[i], b)).ToArray() ?? Array.Empty<(int, double, Lagerbedarf)>(); }
        return Liste(_lager.Select((q, i) =>
        {
            var b = q.Bedarf; var was = new List<string>(); if (b.MaterialKg >= .5) was.Add(T("seite.pack_material", ("kg", Fmt.Zahl(Math.Round(b.MaterialKg))))); if (b.Rationen >= 1) was.Add(T("seite.abend_essen", ("zahl", Fmt.Zahl(Math.Ceiling(b.Rationen))))); if (b.Flaschen >= 1) was.Add(T(_plan is { Flaschen: false } ? "seite.pack_notflaschen" : "seite.pack_flaschen", ("zahl", Fmt.Zahl(Math.Round(b.Flaschen)))));
            return (JsonNode?)new JsonObject { ["name"] = T("seite.spiel_lager", ("nr", i + 1)) + ", " + Lagerwo(q.Feld, q.Hoehe), ["was"] = was.Count == 0 ? T("seite.pack_zelt_mit") : string.Join(", ", was) };
        }));
    }
    /// <summary>Nur die Plätze, keine fertigen Namen, sonst blieben sie nach dem Umstellen in den alten Einheiten stehen (FIX-14, Fund 61).</summary>
    private IReadOnlyList<(int Feld, double Hoehe, Lagerbedarf Bedarf)> _lager = Array.Empty<(int, double, Lagerbedarf)>(); private string? _lagerFuer; private Leiten.Expeditionsplan? _plan;
    /// <summary>
    /// Der Plan, mit dem sie losgehen würden, ohne dass schon etwas beginnt. Gerechnet wird wie beim Losgehen, mit denselben Hochträgern, demselben Leiter und dem, was der Spieler zu den Flaschen gewählt hat (RED Prototyp 66 und 85).
    /// </summary>
    private Spielkern.Expeditionsvorhaben? Planprobe()
    {
        var packs = Gepackt(); var linie = _kern.Ansicht.LinieAus(Planlinie); return _kern.NurGerechnet("packprobe|" + Packschluessel, () =>
        {
            _kern.BeginneTour(packs.Select(p => p.Wer), linie.Start, Anfang); var leute = packs.Select(p => _kern.MitgliedMit(p, p.Wer == Ichnummer)).ToList(); var ht = Heuere(linie.Start, Anfang, _kern.Seitenland(_z.Berg, linie.Start, linie.Ziel)); leute.AddRange(ht); var nummern = ht.Select(h => h.Nummer).ToHashSet();
            int leitet = leute.Any(l => l.Nummer == _z.Leitet) ? _z.Leitet : leute.Any(l => l.Nummer == Ichnummer) ? Ichnummer : leute[0].Nummer; var wem = MeineFahrt is { } f ? Kw!.Expeditionen.GehoertWem(f.Nr) : Leiten.Traegerschaft.Freunde;
            if (_kern.PlaneExpedition(leitet, leute, nummern, linie, Anfang, _z.Flaschen, nurDieExpedition: wem == Leiten.Traegerschaft.Auftraggeber) is not { } v) return null;
            return v with { Plan = _kern.PlanNachAufbruch(v, leute, nummern, leitet, Anfang, Math.Clamp((int)Math.Ceiling(v.Plan.Tage * 1.5), 14, 90), wem) };
        });
    }
    private int Ichnummer => _t.Laeuft && _t.Ich > 0 ? _t.Ich : _z.Teams[0].Leute[0];
    /// <summary>Die Hochträger, die mitkommen. Es sind beim Packen und beim Losgehen dieselben, sonst stünden die Lager danach woanders.</summary>
    private List<Entscheiden.Mitglied> Heuere(int start, DateOnly tag, string? seite) => _z.Hochtraeger <= 0 || !MitTraegern ? new() : _kern.MitWurf($"hochtraeger|{_kern.Welt!.Wetter.Saat}|{_z.Berg}|{tag.DayNumber}|{_z.Hochtraeger}|{string.Join(',', _z.Teams[0].Leute)}", () => _kern.StelleHochtraeger(_z.Berg, Spielkern.Hochtraegerwunsch(_z.Hochtraeger), _kern.Gelaende!.Z[start], tag, seite ?? _kern.Hochtraegerregeln.LandAm(_z.Berg)));
}
