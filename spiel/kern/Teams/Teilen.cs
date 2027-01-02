using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Leiten;

namespace MountainMaster.Kern.AndereTeams;

// Seile und Lager der anderen (P180): Man fragt vorher und bietet etwas an. In Not braucht niemand zu fragen
public sealed partial class Gemeinschaft
{
    /// <summary>Seile, die eine Firma hergerichtet hat, darf jeder benutzen (P166).</summary>
    public const int Firma = -1;
    private readonly Dictionary<int, int> _seile = new(); private readonly Dictionary<(int Von, int Wer), bool> _erlaubt = new();

    /// <summary>Neue Fixseile gehören dem, der sie gerade gelegt hat.</summary>
    internal void MerkeSeile(Team? t) { int nr = t == Spieler && t is not null && _meine is not null ? MeineNr : t?.Nr ?? Firma; foreach (int f in _u.Fixseile.Felder) _seile.TryAdd(f, nr); foreach (int f in _seile.Keys.Where(f => !_u.Fixseile.Felder.Contains(f)).ToArray()) _seile.Remove(f); V.Vergiss(); }
    public int? SeilBesitzer(int feld) => _seile.TryGetValue(feld, out int t) ? t : null;

    private Fixseilherkunft SeilHerkunft(Team t, Stelle st) => _seile.TryGetValue(st.FeldVon, out int von) && (von == t.Nr || von == MeineNr && t == Spieler) ? Fixseilherkunft.Eigenes : Fixseilherkunft.Fremdes;

    private bool DarfAnsSeil(IReadOnlyList<Mitglied> seil, Stelle st)
    {
        if (!_seile.TryGetValue(st.FeldVon, out int von) || von == Firma || !_teamVon.TryGetValue(seil[0].Nummer, out var t) || t.Nr == von) return true;
        // Ist das Team nicht mehr da, gehören die Seile dem Berg
        if (Teams.FirstOrDefault(x => x.Nr == von) is not { AmBerg: true } besitzer) return true;
        return InNot(seil) || Darf(besitzer, t);
    }
    private static bool InNot(IEnumerable<Mitglied> leute) => leute.Any(l => Koerperregeln.Schlimmste(l.Koerper) >= Stufe.Schwer || l.Koerper.Energie <= 10);

    /// <summary>Steht hier ein Zelt eines anderen Teams mit freien Plätzen, und dürfen sie hinein?</summary>
    private bool FremdesZelt(IReadOnlyList<Mitglied> leute, int feld)
    {
        if (leute.Count == 0 || !_teamVon.TryGetValue(leute[0].Nummer, out var t)) return false;
        foreach (var b in Teams)
            if (b.Expedition is { } x && b != t && !Zusammen_(b, t)) for (int i = 0; i < x.Lager.Count; i++) if (x.Lager[i].Feld == feld && x.Lager[i].Steht && x.Schlafplaetze(i) - x.Da.Count(l => l.Wo == i) >= leute.Count && (!b.AmBerg || InNot(leute) || Darf(b, t))) return true;          // ist die Expedition zu Ende, darf sich jeder bedienen (P118)
        return false;
    }

    /// <summary>Sie kommen an ein Lager, dessen Leute längst fort sind. Gemeldet wird jedes nur einmal.</summary>
    private void AltesLager(Team t, Berggruppe g)
    {
        if (g.Stand != Gruppenstand.Unterwegs) return; foreach (var b in Teams) if (b != t && !Zusammen_(b, t) && b.Expedition is { } x && !b.AmBerg) for (int i = 1; i < x.Lager.Count; i++) if (x.Lager[i].Steht && x.Lager[i].Feld == g.Feld && _gesehen.Add((-1000 - b.Nr * 100 - i, int.MaxValue))) t.Tour!.Melde(g, "berg.lager_verlassen");
    }

    /// <summary>Wie viele Plätze eine Hütte im Winter hat, weiß nur, wer weiß, wann Winter ist.</summary>
    internal Func<DateOnly, bool>? Winter;
    /// <summary>Weggeschickt wird niemand, aber wer später kommt und keinen Platz mehr bekommt, schläft auf dem Boden (P169). ANNAHME: Reicht es nicht für die ganze Gruppe, liegen alle auf dem Boden.</summary>
    private bool HuetteVoll(IReadOnlyList<Mitglied> leute, int feld, DateTime wann)
    {
        if (leute.Count == 0) return false; Berggruppe? ich = null; DateTime Da(Berggruppe g) => _wo.TryGetValue(g, out var b) ? b.Bis : g.Beginn; int schon = 0; var dort = new List<(DateTime Da, int Nr, int Leute)>();
        foreach (var t in Teams) if (t.Tour is { } tour) foreach (var g in tour.Gruppen) { if (g.Stand != Gruppenstand.Unterwegs || g.Leute.Count == 0) continue; if (g.Leute.Contains(leute[0])) ich = g; else if (Ort(g, wann) == feld && g.Beginn <= wann) dort.Add((Da(g), t.Nr, g.Lebende.Count())); }
        if (dort.Count == 0) return false; var meine = ich is null ? wann : Da(ich); int nr = _teamVon.TryGetValue(leute[0].Nummer, out var m) ? m.Nr : 0; foreach (var d in dort) if ((d.Da, d.Nr).CompareTo((meine, nr)) < 0) schon += d.Leute;
        bool schachtel = false; foreach (int o in _g.OrteAmFeld(feld)) if (_g.Orte[o].Art == "huette") schachtel = _g.Orte[o].Schachtel;
        return schon + leute.Count > V.L.Huettenplaetze(null, schachtel, Winter?.Invoke(DateOnly.FromDateTime(wann)) == true);
    }

    // ---- Besuch im Basislager (P119) --------------------------------------------------------------------------------------------------------------------

    /// <summary>Expeditionen, deren Basislager gleich nebenan steht.</summary>
    internal IEnumerable<Team> Nachbarn(Expedition x) { foreach (var t in Teams) if (t.Expedition is { } o && !ReferenceEquals(o, x) && t.AmBerg && Abstand(o.Lager[0].Feld, x.Lager[0].Feld) <= R.BesuchM) yield return t; }

    /// <summary>Dürfen sie? Gefragt wird einmal, zuerst ohne Gegenleistung, dann erzählt man, was man über den Berg weiß.</summary>
    private bool Darf(Team von, Team wer)
    {
        if (Zusammen_(von, wer)) return true;
        if (_erlaubt.TryGetValue((von.Nr, wer.Nr), out bool ja)) return ja;
        if (Eigenes(wer) && !Eigenes(von)) { _bitte ??= (von.Nr, wer.Nr); return false; }     // der Spieler bittet selbst oder gar nicht (FIX-15 D)
        ja = FragNach(von, wer, Angebot.Nichts) || FragNach(von, wer, Angebot.Wissen); if (Eigenes(von)) _leihfrage ??= (von.Nr, wer.Nr); return ja;
    }

    // ---- Der Spieler führt das Team, dem die Seile und Lager gehören: Er wird gefragt (FIX-15, F24) ----
    private (int Von, int Wer)? _leihfrage;
    private static bool Eigenes(Team t) => t.Expedition is { } x ? x.Chef.M.Spieler : t.Art == Teamart.Spieler && t.Sprecher().Spieler;
    /// <summary>Wer an die eigenen Seile oder in die Zelte will, solange der Spieler nichts dazu gesagt hat. Bis dahin gilt, was seine Figur gesagt hat.</summary>
    public (Team Von, Team Wer, bool Darf)? Leihfrage => _leihfrage is { } f && Teams.FirstOrDefault(t => t.Nr == f.Von) is { AmBerg: true } a && Teams.FirstOrDefault(t => t.Nr == f.Wer) is { AmBerg: true } b && _erlaubt.TryGetValue((f.Von, f.Wer), out bool ja) ? (a, b, ja) : null;
    /// <summary>null lässt es, wie es ist. Nur wenn sie erzählen, was sie wissen, heißt <paramref name="gegenWissen"/>.</summary>
    public void AntworteLeihen(bool? darf, bool gegenWissen = false)
    {
        var f = Leihfrage; _leihfrage = null; if (f is { } q && darf is { } ja) Sag(q.Von, q.Wer, ja, gegenWissen ? Angebot.Wissen : Angebot.Nichts);
    }

    // ---- Der Spieler braucht, was anderen gehört (P180, FIX-15 D) ----
    private (int Von, int Wer)? _bitte;
    /// <summary>Wessen Seile, Spur oder Zelte der Spieler gerade brauchen könnte, ohne dass er sie schon gefragt hat.</summary>
    public (Team Von, Team Wer)? Bittfrage => _bitte is { } f && !_erlaubt.ContainsKey(f) && Teams.FirstOrDefault(t => t.Nr == f.Von) is { AmBerg: true } a && Teams.FirstOrDefault(t => t.Nr == f.Wer) is { AmBerg: true } b ? (a, b) : null;
    /// <summary>0 fragen, 1 fragen und erzählen, was man weiß, 2 nicht fragen. Wahr heißt, sie dürfen.</summary>
    public bool AntworteBitte(int was)
    {
        var f = Bittfrage; _bitte = null; if (f is not { } q) return false; if (was >= 2) { Erlaube(q.Von, q.Wer, false); return false; } return FragNach(q.Von, q.Wer, was == 1 ? Angebot.Wissen : Angebot.Nichts);
    }

    /// <summary>Was vorher ausgemacht ist, wird am Berg nicht noch einmal gefragt (P235).</summary>
    internal void Erlaube(Team von, Team wer, bool ja) => _erlaubt[(von.Nr, wer.Nr)] = ja;

    /// <summary>Der Leiter fragt den anderen. Wer etwas anbietet, muss es danach auch tun.</summary>
    public bool FragNach(Team von, Team wer, Angebot bietet)
    {
        var chef = von.Sprecher(); var fragt = wer.Sprecher(); return Sag(von, wer, L.DarfMitbenutzen(chef.Jetzt(Uhr(wer)), chef.Mag?.Invoke(fragt.Nummer) ?? 50, bietet, SindKonkurrenten(von, wer)), bietet);
    }
    private bool Sag(Team von, Team wer, bool ja, Angebot bietet)
    {
        var chef = von.Sprecher(); var fragt = wer.Sprecher(); bool neu = !_erlaubt.TryGetValue((von.Nr, wer.Nr), out bool alt) || alt != ja; _erlaubt[(von.Nr, wer.Nr)] = ja;
        if (ja && bietet.HasFlag(Angebot.Wissen) && fragt.Karte is { } k && chef.Karte is { } c) Erzaehle(c, k, Felder(von), Leiten.Erzaehlt.Alles);
        if (neu) { if (wer.Tour is { } t && Naechste(t) is { } g && (ja || bietet != Angebot.Nichts)) t.Melde(g, ja ? "berg.teilen_erlaubt" : "berg.teilen_abgelehnt").Mit(("anderer", chef.Nummer), ("gegen", bietet == Angebot.Nichts ? "nichts" : "wissen"), ("konkurrenten", SindKonkurrenten(von, wer))); }
        return ja;
    }
    private DateTime Uhr(Team t) => t.Tour?.Uhrzeit ?? t.Expedition?.Heute.ToDateTime(new TimeOnly(7, 0)) ?? Heute.ToDateTime(new TimeOnly(7, 0));
    private static IEnumerable<int> Felder(Team t) => (t.Karte?.Hinauf.Stellen ?? t.Tour!.Gruppen[0].Auf.Stellen).SelectMany(s => s.Glieder).Select(x => x.Feld);

    /// <summary>In welcher Reihenfolge Teams losgehen, die am selben Tag auf dieselbe Route wollen: Wer am wenigsten Zeit hat, zuerst, die anderen je einen Tag später. Konkurrenten sprechen sich nicht ab (P180).</summary>
    public IReadOnlyList<(Team Team, int TageSpaeter)> WerZuerst(IReadOnlyList<Team> teams)
    {
        var frei = teams.Where(a => teams.Any(b => b != a && SindKonkurrenten(a, b))).ToArray(); var r = Leiterregeln.WerZuerst(teams.Except(frei).Select(t => (t.Nr, t.TageUebrig, 0.0)).ToArray());
        return frei.Select(t => (t, 0)).Concat(r.Select((nr, i) => (teams.First(t => t.Nr == nr), i))).ToArray();
    }
}
