using System.Text.Json.Nodes;
using Teil = MountainMaster.Kern.Bewegung.Teil;

namespace MountainMaster.Kern.Seiten.Spiel;

// Die Packliste erklärt sich (SPIELTEST-1, Punkt 3): wofür ein Teil auf dieser Route gut ist, was fehlt und was für die Lager bereitliegt
public sealed partial class Spielwerte
{
    private const string Grundanfang = "lager.grund_";
    private string Wofuer(string teil)
    {
        if (teil == Essen) return T("seite.pack_wofuer_essen"); string? grund = _z.GepacktFuer.Length == 0 && !_t.Laeuft ? null : Bedarf().Liste[teil]?.Grund; return grund is null || !grund.StartsWith(Grundanfang, StringComparison.Ordinal) ? T("seite.pack_wofuer_nichts") : T("seite.pack_wofuer_" + grund[Grundanfang.Length..]) + (teil == Kern.Packliste.Zelt && Kw is { } k ? " " + T("seite.pack_zelt_preis", ("betrag", Fmt.Zahl(k.Geld.Zeltpreis))) : "");
    }
    /// <summary>Was die eigene Figur für nötig hält und was jetzt in keinem Rucksack mehr ist. Was für alle Fälle dabei war, zählt nicht.</summary>
    /// <summary>Am Start steht, dass alles gepackt ist, oder was trotz der Warnung beim Packen fehlt (FIX-13, Fund 32).</summary>
    private string Bereitsatz(Entscheiden.Berggruppe g)
    {
        string uhr = Fmt.Uhr(g.Jetzt.Hour); if (Kern.Notfall.Rueckkehr.KannNichtGehen(_kern.Koerper(_t.Ich))) return T("seite.spiel_ich_kann_nicht"); var fehlt = Wasfehlt(g); string kalt = g.Stelle == 0 && !MitLagern && _z.GepacktFuer == Packschluessel && Betritt() && ZuKalt() ? " " + Kaltsatz : ""; return (fehlt.Length == 0 ? T("seite.spiel_bereit", ("uhr", uhr)) : T("seite.spiel_bereit_fehlt", ("was", string.Join(", ", fehlt)), ("uhr", uhr))) + kalt;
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
        if (!MitLagern) { var leute = _z.Teams[0].Leute; double da = packs.SkipLast(1).Sum(s => s.Where(x => x.Teil == Essen).Sum(x => x.Menge)); if (Essensluecke(leute.Select(w => (w, da / Math.Max(1, leute.Count))).ToArray(), p) is { } essen) l.Add(Z(essen, Wofuer(Essen))); }
        return Liste(l);
    }
    /// <summary>Wie viele Tage Essen jedem noch fehlen. Gezählt wird je Kopf, wie auf dem Rucksack daneben (WM-NACHFIX, 5I N3).</summary>
    private string? Essensluecke(IReadOnlyList<(int Wer, double Tage)> hat, Packergebnis p)
    {
        if (hat.Count == 0) return null; double luecke = Esstage(hat.Select(x => K(x.Wer)).ToArray(), p) - hat.Average(x => x.Tage); return luecke <= .01 ? null : Teilname(new Packstueck { Teil = Essen, Menge = Math.Ceiling(luecke - .01) });
    }
    /// <summary>Waren sie schon unterwegs oder ist jemand tot, zählt nicht mehr, was am Anfang in den Rucksäcken war, sondern was die, die noch da sind, jetzt zu essen haben. Was sonst verloren ging, steht in einem eigenen Satz.</summary>
    private string[] Wasfehlt(Entscheiden.Berggruppe g)
    {
        if (_z.Packliste is null || _z.GepacktFuer != Packschluessel || !Betritt()) return Array.Empty<string>(); if (!_t.Zurueck && !_t.Unterwegs && g.Leute.All(x => x.Lebt)) return Fehlendes().Select(f => f!["name"]!.GetValue<string>()).ToArray();
        return !MitLagern && Essensluecke(g.Lebende.Select(x => (x.Nummer, (double)x.Rationen)).ToArray(), Bedarf().Liste) is { } essen ? new[] { essen } : Array.Empty<string>();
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
        if (!MitLagern) return new JsonArray(); if (_lagerFuer != Planschluessel) { _lagerFuer = Planschluessel; var v = Planprobe(); _plan = v?.Plan; _lager = v?.Plan.Bedarf.Select((b, i) => (v.Karte.Feld(i + 1), v.Plan.Hoehen[i], b)).ToArray() ?? Array.Empty<(int, double, Lagerbedarf)>(); }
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
        foreach (int n in _z.Teams[0].Leute) _kern.Ansicht.LerneBilder(n, _z.Berg);        // wie beim Losgehen, der Leiter plant mit dem, was er auf den Bildern gesehen hat (P223)
        var packs = Gepackt(); var linie = _kern.Ansicht.LinieAus(Planlinie); return _kern.NurGerechnet("packprobe|" + Packschluessel, () =>
        {
            if (_kern.Marsch is not { Angekommen: true, Heimwaerts: false }) KommtAn(packs, linie.Start, Anfang); var leute = packs.Select(p => _kern.MitgliedMit(p, p.Wer == Ichnummer)).ToList(); var ht = Heuere(linie.Start, Anfang, _kern.Seitenland(_z.Berg, linie.Start, linie.Ziel)); leute.AddRange(ht); var nummern = ht.Select(h => h.Nummer).ToHashSet();
            int leitet = leute.Any(l => l.Nummer == _z.Leitet) ? _z.Leitet : leute.Any(l => l.Nummer == Ichnummer) ? Ichnummer : leute[0].Nummer; var wem = MeineFahrt is { } f ? Kw!.Expeditionen.GehoertWem(f.Nr) : Leiten.Traegerschaft.Freunde;
            _wollenOhne = WerOhne(leitet, leute, nummern, linie, Anfang, true).Ohne; var (flaschen, ohne) = WerOhne(leitet, leute, nummern, linie, Anfang); _gehenOhne = ohne;
            if (_kern.PlaneExpedition(leitet, leute, nummern, linie, Anfang, flaschen, nurDieExpedition: wem == Leiten.Traegerschaft.Auftraggeber, ohne: ohne, gaeste: _z.Gaeste) is not { } v) return null;
            return v with { Plan = _kern.PlanNachAufbruch(v, leute, nummern, leitet, Anfang, Expeditionstage(v.Plan.Tage, Anfang), wem) };
        }, _z.Teams[0].Leute);
    }
    /// <summary>So viele Tage bleiben sie: der Plan des Leiters und die Hälfte dazu, im World Mode mindestens so lange, wie sie für den Berg geplant haben. Beim Packen und beim Losgehen dieselbe Rechnung (EICHEN-P).</summary>
    private int Expeditionstage(double plan, DateOnly tag)
    {
        var marsch = _kern.Marsch is { Angekommen: true, Heimwaerts: false } m ? m : null; int geplant = MeineFahrt is { } f ? f.BergBis.DayNumber - tag.DayNumber - (marsch is null ? 0 : (int)Math.Ceiling(marsch.Geplant * FernR.RueckmarschMal)) : 0; int lang = Math.Clamp(Math.Max(geplant, (int)Math.Ceiling(plan * 1.5)), 14, 90);
        // Länger, als die Genehmigung gilt, plant kein Leiter (WM-FUNDE 1)
        return MeineFahrt is { } g && Kw!.Expeditionen.GiltBis(g.Nr) is { } gilt ? Math.Clamp(gilt.DayNumber - tag.DayNumber + 1, 1, lang) : lang;
    }
    /// <summary>Woran der Plan hängt: an allem wie die Rucksäcke und dazu an den Flaschen und am Leiter. Wer nur die Flaschen umstellt, soll nicht neu packen müssen.</summary>
    private string Planschluessel => string.Join('|', Packschluessel, _z.Flaschen, _z.Leitet, string.Join(',', _z.Flaschenpflicht));
    private IReadOnlyList<int> _gehenOhne = Array.Empty<int>(), _wollenOhne = Array.Empty<int>();

    // ---- Wer mit Flasche geht (EICHEN-P) ------------------------------------------------------------------------------------------------------------

    /// <summary>
    /// Hat das Team Flaschen, und wer geht trotzdem ohne? Jeder entscheidet für sich. Gibt es keine Hochträger, trägt sie jeder selbst, dann nimmt das Team nur welche mit, wenn der Spieler es so will. Im World Mode gibt es nur, was vor der Reise gekauft wurde.
    /// </summary>
    private (bool Flaschen, IReadOnlyList<int> Ohne) WerOhne(int leitet, IReadOnlyList<Entscheiden.Mitglied> leute, IReadOnlySet<int> traeger, Linien.Linie linie, DateOnly tag, bool vonSelbst = false)
    {
        var kl = leute.Where(l => !traeger.Contains(l.Nummer)).ToArray(); var alle = kl.Select(l => l.Nummer).ToArray(); var fahrt = MeineFahrt; bool gibtEs = fahrt is null || Firma ? _z.Flaschen || traeger.Count > 0 : Kw!.Expeditionen.Von(fahrt.Nr)?.Flaschen > 0; if (!gibtEs || _kern.Gelaende!.Z[linie.Ziel] <= _kern.Basislagerregeln.FlascheAb) return (false, alle);
        var pflicht = vonSelbst ? Array.Empty<int>() : _z.Flaschenpflicht.Where(n => leitet == Ichnummer).ToArray(); var rat = Leiten.Flaschenwort.Laesst; var ohne = fahrt is not null && !Firma ? Kw!.Expeditionen.WerOhneGeht(leitet, alle, fahrt.Ziel, !_z.Flaschen, pflicht) : Firma ? _z.Flaschen ? Array.Empty<int>() : new[] { Ichnummer } : _kern.WerOhneGeht(leitet, kl, linie, tag, !_z.Flaschen, out rat, pflicht);
        if (fahrt is not null && !Firma && leitet != Ichnummer) rat = Kw!.Expeditionen.ZuFlasche(leitet, Ichnummer, fahrt.Ziel); _redetAus = rat == Leiten.Flaschenwort.RedetEsAus; return (ohne.Count < alle.Length, ohne);
    }
    private const string Flaschenzeile = "flasche_";
    /// <summary>Auf der Packliste steht bei jedem, ob er mit oder ohne geht. Die eigene Wahl kann man ändern. Wer leitet, kann den anderen sagen, dass sie eine nehmen sollen, aber niemanden ohne losschicken, der eine will.</summary>
    private IEnumerable<JsonObject> Flaschenzeilen()
    {
        var alle = _z.Teams[0].Leute; int leitet = alle.Contains(_z.Leitet) ? _z.Leitet : Ichnummer; bool ich = leitet == Ichnummer, da = MeineFahrt is not { } f || Firma || Kw!.Expeditionen.Von(f.Nr)?.Flaschen > 0; if (!da) yield break;
        if (!MitLagern) { var linie = _kern.Ansicht.LinieAus(Planlinie); var leute = Gepackt().Select(p => _kern.MitgliedMit(p, p.Wer == Ichnummer)).ToArray(); _wollenOhne = WerOhne(leitet, leute, new HashSet<int>(), linie, Anfang, true).Ohne; _gehenOhne = WerOhne(leitet, leute, new HashSet<int>(), linie, Anfang).Ohne; }
        foreach (int n in alle.Where(n => n == Ichnummer || _kern.Flaschenwahl.Fraglich(Berg.Hoehe) && (MitLagern || _z.Flaschen))) { var z = Zeile(Flaschenzeile + n, "seite.pack_flasche_wer", T(_gehenOhne.Contains(n) ? "seite.pack_flasche_ohne" : "seite.pack_flasche_mit"), n == Ichnummer || ich && (_wollenOhne.Contains(n) || _z.Flaschenpflicht.Contains(n)) ? 2 : 1); z["name"] = T("seite.pack_flasche_wer", ("name", Rufname(n))); yield return z; }
        if (!_z.Flaschen && !ich) { if (!_gehenOhne.Contains(Ichnummer)) yield return Satzzeile("seite.pack_flasche_verbot", leitet); else if (_redetAus) yield return Satzzeile("seite.pack_flasche_rat", leitet); }
    }
    private JsonObject Satzzeile(string satz, int wer) => Zeile("", "seite.ziel_stil_was", T(satz, ("name", Rufname(wer))), 1);
    private bool _redetAus;
    private void FlascheAendern(int wer)
    {
        if (wer == Ichnummer) { _z.Flaschen = !_z.Flaschen; return; } if (!_z.Teams[0].Leute.Contains(wer) || _z.Teams[0].Leute.Contains(_z.Leitet) && _z.Leitet != Ichnummer) return; if (!_z.Flaschenpflicht.Remove(wer) && _gehenOhne.Contains(wer)) _z.Flaschenpflicht.Add(wer);
    }
    private int Ichnummer => _t.Laeuft && _t.Ich > 0 ? _t.Ich : _z.Teams[0].Leute[0];
    /// <summary>Alle sind am Fuß des Bergs. Wie gut sie sich bis dahin angepasst haben, ist beim Packen und beim Losgehen dasselbe, sonst stünde danach ein Lager mehr oder weniger da (EICHEN-P).</summary>
    private void KommtAn(IReadOnlyList<Spielkern.Rucksack> packs, int start, DateOnly tag) => _kern.MitWurf($"ankunft|{_kern.Welt!.Wetter.Saat}|{_z.Berg}|{tag.DayNumber}|{string.Join(',', _z.Teams[0].Leute)}", () => { _kern.BeginneTour(packs.Select(p => p.Wer), start, tag); return true; });
    /// <summary>Die Hochträger, die mitkommen. Es sind beim Packen und beim Losgehen dieselben, sonst stünden die Lager danach woanders.</summary>
    private List<Entscheiden.Mitglied> Heuere(int start, DateOnly tag, string? seite)
    {
        // Im World Mode steht schon vor der Reise fest, wie viele und welche mitkommen und von welcher Seite. Eine Firma stellt ihre eigenen Führer
        var f = MeineFahrt; var wunsch = Firma ? new[] { 0, 0, _z.Hochtraeger, 0 } : f is not null ? Kw!.Expeditionen.Von(f.Nr)?.Hochtraeger ?? new int[4] : _z.Hochtraeger > 0 && MitTraegern ? Spielkern.Hochtraegerwunsch(_z.Hochtraeger) : new int[4];
        if (wunsch.Sum() == 0) return new(); if (f is not null && Kw!.Expeditionen.SeiteVon(f) is { Length: > 0 } dort) seite = dort; string land = Firma ? "Nepal" : seite ?? _kern.Hochtraegerregeln.LandAm(_z.Berg);
        List<Entscheiden.Mitglied> Wer() => _kern.MitWurf($"hochtraeger|{_kern.Welt!.Wetter.Saat}|{_z.Berg}|{tag.DayNumber}|{_z.Hochtraeger}|{string.Join(',', _z.Teams[0].Leute)}", () => _kern.StelleHochtraeger(_z.Berg, wunsch, _kern.Gelaende!.Z[start], tag, land)); if (f is null) return Wer(); try { return Wer(); } catch (ArgumentException) { return new(); }
    }
}
