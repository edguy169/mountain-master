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
    internal void MerkeSeile(Team? t) { int nr = t?.Nr ?? Firma; foreach (int f in _u.Fixseile.Felder) _seile.TryAdd(f, nr); foreach (int f in _seile.Keys.Where(f => !_u.Fixseile.Felder.Contains(f)).ToArray()) _seile.Remove(f); V.Vergiss(); }
    public int? SeilBesitzer(int feld) => _seile.TryGetValue(feld, out int t) ? t : null;

    private Fixseilherkunft SeilHerkunft(Team t, Stelle st) => _seile.TryGetValue(st.FeldVon, out int von) && von == t.Nr ? Fixseilherkunft.Eigenes : Fixseilherkunft.Fremdes;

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
            if (b.Expedition is { } x && b != t) for (int i = 0; i < x.Lager.Count; i++) if (x.Lager[i].Feld == feld && x.Lager[i].Steht && x.Schlafplaetze(i) - x.Da.Count(l => l.Wo == i) >= leute.Count && (InNot(leute) || Darf(b, t))) return true;
        return false;
    }

    /// <summary>Dürfen sie? Gefragt wird einmal, zuerst ohne Gegenleistung, dann erzählt man, was man über den Berg weiß.</summary>
    private bool Darf(Team von, Team wer)
    {
        if (_erlaubt.TryGetValue((von.Nr, wer.Nr), out bool ja)) return ja; ja = FragNach(von, wer, Angebot.Nichts) || FragNach(von, wer, Angebot.Wissen); return ja;
    }

    /// <summary>Der Leiter fragt den anderen. Wer etwas anbietet, muss es danach auch tun.</summary>
    public bool FragNach(Team von, Team wer, Angebot bietet)
    {
        var chef = von.Sprecher(); var fragt = wer.Sprecher(); var wann = Uhr(wer); bool ja = L.DarfMitbenutzen(chef.Jetzt(wann), chef.Mag?.Invoke(fragt.Nummer) ?? 50, bietet, SindKonkurrenten(von, wer)); bool neu = !_erlaubt.TryGetValue((von.Nr, wer.Nr), out bool alt) || alt != ja; _erlaubt[(von.Nr, wer.Nr)] = ja;
        if (ja && bietet.HasFlag(Angebot.Wissen) && fragt.Karte is { } k && chef.Karte is { } c) Erzaehle(c, k, Felder(von), Leiten.Erzaehlt.Alles);
        if (neu) { if (wer.Tour is { } t && Naechste(t) is { } g && (ja || bietet != Angebot.Nichts)) t.Melde(g, ja ? "berg.teilen_erlaubt" : "berg.teilen_abgelehnt"); }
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
