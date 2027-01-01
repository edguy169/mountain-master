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
        if (!MitLagern) return new JsonArray(); if (_lagerFuer != Packschluessel) { _lagerFuer = Packschluessel; var v = Planprobe(); _lager = v?.Plan.Bedarf.Select((b, i) => (v.Karte.Feld(i + 1), v.Plan.Hoehen[i], b)).ToArray() ?? Array.Empty<(int, double, Lagerbedarf)>(); }
        int leute = _z.Teams[0].Leute.Count; return Liste(_lager.Select((q, i) =>
        {
            var b = q.Bedarf; var was = new List<string>(); if (b.MaterialKg >= .5) was.Add(T("seite.pack_material", ("kg", Fmt.Zahl(Math.Round(b.MaterialKg))))); if (b.Rationen >= 1) was.Add(T("seite.pack_essen", ("tage", Tage((int)Math.Ceiling(b.Rationen / leute))))); if (b.Flaschen >= 1) was.Add(T("seite.pack_flaschen", ("zahl", Fmt.Zahl(Math.Round(b.Flaschen)))));
            return (JsonNode?)new JsonObject { ["name"] = T("seite.spiel_lager", ("nr", i + 1)) + ", " + Lagerwo(q.Feld, q.Hoehe), ["was"] = was.Count == 0 ? T("seite.pack_zelt_mit") : string.Join(", ", was) };
        }));
    }
    /// <summary>Nur die Plätze, keine fertigen Namen, sonst blieben sie nach dem Umstellen in den alten Einheiten stehen (FIX-14, Fund 61).</summary>
    private IReadOnlyList<(int Feld, double Hoehe, Lagerbedarf Bedarf)> _lager = Array.Empty<(int, double, Lagerbedarf)>(); private string? _lagerFuer;
    /// <summary>Der Plan, mit dem sie losgehen würden, ohne dass schon etwas beginnt. Für die Hochträger, die erst mit dem Losgehen angeheuert werden, stehen so lange andere da, sonst käme ein anderer Plan heraus als auf der Karte (FIX-13, Fund 93).</summary>
    private Spielkern.Expeditionsvorhaben? Planprobe()
    {
        var leute = Gepackt().Select(p => _kern.MitgliedMit(p, false)).ToList(); var linie = _kern.Ansicht.LinieAus(Planlinie); if (_z.Hochtraeger <= 0 || !MitTraegern) return _kern.PlaneExpedition(leute[0].Nummer, leute, new HashSet<int>(), linie, Anfang, _z.Flaschen);
        var wurf = _kern.Wuerfel.Zustand; try { var ht = _kern.StelleHochtraeger(_z.Berg, Spielkern.Hochtraegerwunsch(_z.Hochtraeger), _kern.Gelaende!.Z[linie.Start], Anfang, _kern.Seitenland(_z.Berg, linie.Start, linie.Ziel) ?? _kern.Hochtraegerregeln.LandAm(_z.Berg)); leute.AddRange(ht); return _kern.PlaneExpedition(leute[0].Nummer, leute, ht.Select(h => h.Nummer).ToHashSet(), linie, Anfang, _z.Flaschen); } finally { _kern.EntlasseHochtraeger(); _kern.Wuerfel.SetzeZustand(wurf); }
    }
}
