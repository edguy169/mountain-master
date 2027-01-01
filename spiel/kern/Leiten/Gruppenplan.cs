using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Linien;
using MountainMaster.Kern.Welt;
using Linie = MountainMaster.Kern.Linien.Linie;

namespace MountainMaster.Kern.Leiten;

/// <summary>Was jemandem an einem Plan nicht passt (P182).</summary>
public enum Planeinwand : byte { ZuSchwer, ZuGefaehrlich, ZuUnbekannt, Unmoeglich }

/// <summary>Ein Weg, über den die Gruppe redet.</summary>
/// <param name="Von">Stelle in der Gruppe, wer ihn eingebracht hat.</param>
/// <param name="WieDieIdee">So viel davon ist dasselbe wie die Idee, 0 bis 1.</param>
public sealed record Gruppenvorschlag(Linie Linie, int Von, double WieDieIdee);

/// <summary>Was beim gemeinsamen Planen herauskommt.</summary>
/// <param name="Planer">Stelle in der Gruppe.</param>
/// <param name="Sicht">Je Person, je Vorschlag: wie er ihn sieht.</param>
/// <param name="Gewaehlt">Nummer des Vorschlags.</param>
/// <param name="Kommt">Wer mitkommt, Nummern der Kletterer.</param>
/// <param name="Einwaende">Wem an der Idee was nicht passt.</param>
/// <param name="Aufgaben">Wer sich um Route, Wetter und Packen kümmert, Stellen in der Gruppe. Zu zweit null.</param>
/// <param name="Anfuehrer">Stelle in der Gruppe, -1 ohne.</param>
public sealed record Gruppenergebnis(int Planer, IReadOnlyList<Gruppenvorschlag> Vorschlaege, IReadOnlyList<IReadOnlyList<Moeglichkeit>> Sicht, IReadOnlyList<double> Grenzen, int Gewaehlt, IReadOnlyList<int> Kommt, IReadOnlyList<int> SagtAb, IReadOnlyList<(int Wer, Planeinwand Was)> Einwaende,
    (int Route, int Wetter, int Packen)? Aufgaben, int Anfuehrer);

/// <summary>
/// Eine Gruppe ohne Chef plant zusammen (P179, P182, Vorlage gruppe_probe.py und leiten.py). Jeder bringt ein, was er auf seiner eigenen Karte findet, und erklärt es den anderen. Danach schätzt jeder jeden Weg selbst, und sie einigen sich auf das, was am nächsten an der Idee bleibt.
/// Mit dem echten Berg rechnet dabei niemand.
/// </summary>
public sealed class Gruppenplan
{
    private readonly Leiterregeln _l; private readonly Linienplaner _p; private readonly Vorausschau _v; private readonly Eigenschaften _alle;
    public Gruppenplan(Leiterregeln l, Linienplaner planer, Vorausschau v, Eigenschaften alle) { _l = l; _p = planer; _v = v; _alle = alle; }

    /// <summary>Gilt dieser Weg heute noch als unmöglich, wenn sie ihn mit oder ohne Haken gehen (P195, P242)?</summary>
    public Func<Linie, DateOnly, bool, bool>? GiltAlsUnmoeglich { get; init; }
    public Glaube? Glaube { get; init; }

    /// <param name="ideeVon">Stelle in der Gruppe, wer die Tour vorgeschlagen hat.</param>
    /// <param name="idee">Die Linie, um die es geht. Ohne Angabe sucht der, der plant, selbst eine.</param>
    /// <param name="nurIdee">Es geht nur um diese eine Linie, wie auf dem Plan des Spielers. Sonst sagt einer für eine Linie ab, die gar niemand gehen will.</param>
    /// <param name="spieler">Der Spieler hat schon gewählt: seine Nummer und der Vorschlag.</param>
    public Gruppenergebnis Plane(IReadOnlyList<Mitglied> gruppe, int ideeVon, Linie? idee, IReadOnlyList<int> starts, IReadOnlyList<int> ziele, DateTime wann, bool hatLust = true, bool haken = true, (int Wer, int Nr)? spieler = null, bool nurIdee = false)
    {
        int tag = Wetter.TagNr(DateOnly.FromDateTime(wann)); var wer = gruppe.Select(m => m.Wer).ToArray(); var pers = gruppe.Select(m => m.Jetzt(wann)).ToArray(); int planer = Lagerplaner.WerPlant(wer, ideeVon, hatLust, pers[ideeVon].Wesen.Hat(Wesen.Verantwortungslos));
        var v = nurIdee && idee is not null ? new List<Gruppenvorschlag> { new(idee, ideeVon, 1) } : Vorschlaege(gruppe, planer, ideeVon, idee, starts, ziele, tag, haken); Erklaere(gruppe, v);
        var sicht = gruppe.Select((_, i) => (IReadOnlyList<Moeglichkeit>)v.Select(x => Sieht(gruppe, i, x.Linie, wann, haken)).ToArray()).ToArray(); var grenzen = pers.Select((p, i) => _l.E.Grenze(p, new Zielumstand(gruppe[i].Ziel, Familie: gruppe[i].Familie, NachScheitern: gruppe[i].NachScheitern))).ToArray();
        var gibt = spieler is { } s ? (pers.First(p => p.Nummer == s.Wer), s.Nr) : ((Person, int)?)null; var (plan, kommt, ab, _) = _l.PlanEinigen(pers, sicht, pers[planer], grenzen, gibt);
        var ein = new List<(int, Planeinwand)>(); for (int i = 0; i < gruppe.Count; i++) { var m = sicht[i][0]; if (_l.E.Gefahr(pers[i], m) > grenzen[i]) ein.Add((wer[i].Nummer, m.Summe is < -2 ? Planeinwand.ZuSchwer : m.WegWeit ? Planeinwand.ZuUnbekannt : Planeinwand.ZuGefaehrlich)); }
        // Wer absagt, sagt auch, warum
        foreach (var p in ab) if (ein.All(e => e.Item1 != p.Nummer)) ein.Add((p.Nummer, Planeinwand.ZuGefaehrlich));
        // Was als unmöglich gilt, macht nur mit, wer selbst visionär ist oder dem genug vertraut, der die Idee hat und daran glaubt (P195)
        if (plan >= 0 && Glaube is { } gl && GiltAlsUnmoeglich?.Invoke(v[plan].Linie, DateOnly.FromDateTime(wann), haken) == true)
        {
            bool Selbst(int i) => gruppe[i].Spieler || gruppe[i].Wesen.Hat(Wesen.Visionaer); var nicht = Enumerable.Range(0, gruppe.Count).Where(i => !gl.MachtMit(Selbst(i), i != ideeVon && Selbst(ideeVon), pers[i].Vertrauen(pers[ideeVon]))).ToHashSet();
            foreach (int i in nicht) { ein.RemoveAll(e => e.Item1 == wer[i].Nummer); ein.Add((wer[i].Nummer, Planeinwand.Unmoeglich)); } var weg = nicht.Select(i => wer[i].Nummer).ToHashSet(); (kommt, ab) = (kommt.Where(p => !weg.Contains(p.Nummer)).ToArray(), ab.Concat(kommt.Where(p => weg.Contains(p.Nummer))).ToArray());
        }
        return new(planer, v, sicht, grenzen, plan, kommt.Select(p => p.Nummer).ToArray(), ab.Select(p => p.Nummer).ToArray(), ein, Lagerplaner.Aufgaben(wer), Lagerplaner.Anfuehrer(wer, (a, b) => pers[a].Vertrauen(pers[b])));
    }

    /// <summary>
    /// Traut sich einer diesen Weg mit dem zu, der ihn vorschlägt? Dieselbe Rechnung wie beim Planen: Er hält es für möglich (P195), und es ist ihm nicht zu gefährlich (P170, P182). Danach sucht sich der Spieler gewürfelte Partner aus (P334, FIX-13).
    /// </summary>
    public bool Traut(Mitglied ideeVon, Mitglied er, Linie linie, DateTime wann, bool haken) => Traut(ideeVon, er, linie, wann, haken, new());
    /// <summary>Dasselbe für viele nacheinander. Die Stelle, an der der Letzte nicht mehr wollte, kommt beim Nächsten zuerst, und wem ein Stück zu gefährlich ist, für den ist der Rest egal.</summary>
    public Func<Mitglied, bool> Zutrauen(Mitglied ideeVon, Linie linie, DateTime wann, bool haken) { var gemerkt = new Zuerst(); return er => Traut(ideeVon, er, linie, wann, haken, gemerkt); }
    private sealed class Zuerst { public bool? Unmoeglich; public DateTime? Zeit; public Weg? Weg; public int Stelle = -1; public double Hoechstens = double.PositiveInfinity; }
    private bool Traut(Mitglied ideeVon, Mitglied er, Linie linie, DateTime wann, bool haken, Zuerst z)
    {
        bool Selbst(Mitglied m) => m.Spieler || m.Wesen.Hat(Wesen.Visionaer); var p = er.Jetzt(wann); var q = ideeVon.Jetzt(wann);
        if (Glaube is { } gl && (z.Unmoeglich ??= GiltAlsUnmoeglich?.Invoke(linie, DateOnly.FromDateTime(wann), haken) == true) && !gl.MachtMit(Selbst(er), Selbst(ideeVon), p.Vertrauen(q))) return false;
        z.Hoechstens = _l.E.Grenze(p, new Zielumstand(er.Ziel, Familie: er.Familie, NachScheitern: er.NachScheitern)) - _l.E.Abstand(p); return Sieht(new[] { ideeVon, er }, 1, linie, wann, haken, z) is { } m && _l.E.Gefahr(p, m) <= z.Hoechstens;          // wohlfühlen heißt mit Abstand zur Grenze, wie beim Passen der Stufe
    }

    /// <summary>Die Idee zuerst, dahinter, was die anderen auf ihrer Karte finden, das Ähnlichste vorn. Was zu mehr als 70 % gleich ist, zählt nur einmal.</summary>
    private List<Gruppenvorschlag> Vorschlaege(IReadOnlyList<Mitglied> gruppe, int planer, int ideeVon, Linie? idee, IReadOnlyList<int> starts, IReadOnlyList<int> ziele, int tag, bool haken)
    {
        var gefunden = new List<(Linie L, int Von)>(); if (idee is not null) gefunden.Add((idee, ideeVon));
        foreach (int i in Enumerable.Range(0, gruppe.Count).OrderBy(i => i == planer ? 0 : 1))
            if (gruppe[i].Karte is { } karte) foreach (var x in _p.Vorschlaege(karte, Kopf(gruppe[i], haken), starts, ziele, wieviele: 1, tag: tag)) if (gefunden.All(g => Gleich(x.Linie, g.L) <= 1 - _p.Regeln.NeuAb)) gefunden.Add((x.Linie, i));
        if (gefunden.Count == 0) throw new InvalidOperationException("Keiner in der Gruppe weiß einen Weg"); var erste = gefunden[0].L;
        return gefunden.Select((g, i) => new Gruppenvorschlag(g.L, g.Von, i == 0 ? 1 : Gleich(g.L, erste))).OrderByDescending(x => x.WieDieIdee).ToList();
    }
    private static double Gleich(Linie a, Linie b) { int n = 0; foreach (int f in a.Felder) if (b.Platz(f) >= 0) n++; return (double)n / a.Anzahl; }
    private Plankopf Kopf(Mitglied m, bool haken) => Plankopf.Von(m, haken && m.Geher.Ausstattung.Hat(Teil.Trittleitern));

    /// <summary>Wer einen Weg einbringt, erklärt ihn den anderen. Für sie ist er danach eine Stufe unsicherer als für ihn (P168).</summary>
    private static void Erklaere(IReadOnlyList<Mitglied> gruppe, IReadOnlyList<Gruppenvorschlag> v)
    {
        foreach (var x in v) if (gruppe[x.Von].Karte is { } seine)
            for (int i = 0; i < gruppe.Count; i++) if (i != x.Von && gruppe[i].Karte is { } k) foreach (int f in x.Linie.Felder)
            { byte w = seine.Roh(f); int s = Math.Max(Wissen.Schwer(w) - 1, 0), g = Math.Max(Wissen.Gefahr(w) - 1, 0); if (s + g > 0) k.Lerne(f, Wissen.Packe(s, g, s > 0 && Wissen.Griffe(w), g > 0 ? Wissen.Uebersehen(w) : Gefahrenart.Keine)); }
    }

    /// <summary>Wie einer diesen Weg sieht: das gefährlichste Stück bei gutem Wetter und ausgeruht (P170), mit seiner eigenen Karte und dem Besten der anderen am Seil.</summary>
    private Moeglichkeit Sieht(IReadOnlyList<Mitglied> gruppe, int i, Linie linie, DateTime wann, bool haken) => Sieht(gruppe, i, linie, wann, haken, null)!;
    /// <summary>Mit <paramref name="z"/> ist das Ergebnis null, sobald ihm ein Stück zu gefährlich ist.</summary>
    private Moeglichkeit? Sieht(IReadOnlyList<Mitglied> gruppe, int i, Linie linie, DateTime wann, bool haken, Zuerst? z)
    {
        var m = gruppe[i]; var weg = z?.Weg ?? linie.Weg(_v.U.Rechnung.G, _v.U.Regeln, false, _v.U.Welt.Jahr.Steht); if (z is not null) z.Weg = weg; var seil = new List<Mitglied> { m };
        if (gruppe.Where((_, j) => j != i).MaxBy(x => x.Koerper.MitAlter(Faehigkeit.Fels) + x.Koerper.MitAlter(Faehigkeit.Eis)) is { } p) seil.Add(new Mitglied(p.Geher, p.Wesen) { Karte = m.Karte, Blick = m.Blick });
        double hoch = weg.Stellen.Max(s => _v.U.Rechnung.G.Z[s.FeldBis]), stunden = 0, chance = 0; double? summe = null; double schlimmste = -1; var t = z?.Zeit ?? _v.GuteZeit(wann, hoch).Date.AddHours(6); if (z is not null) z.Zeit = t; var ich = m.Jetzt(t);
        double Gef(Stueckblick? q) => q is null ? double.PositiveInfinity : _l.E.Gefahr(ich, new Moeglichkeit(Was.Weiter) { Chance = q.Schlimm[0], Summe = q.Summe[0] });
        (Stueckblick?, double) Besser(int k) { Stueckblick? a = _v.Stueck(seil, weg, k, Technik.Ueblich, t, false, false), h = haken ? _v.Stueck(seil, weg, k, Technik.Haken, t, false, false) : null; double ga = Gef(a), gh = Gef(h); return gh < ga ? (h, gh) : (a, ga); }
        // Wie schwer es ist, weiß er nur von seiner Karte, und da irrt sich jeder anders
        double? VonDerKarte(EigeneKarte eigene) { var bild = _p.Bild.Lies(eigene, Kopf(m, haken), Wetter.TagNr(DateOnly.FromDateTime(wann)), linie.Felder); double drueber = double.NegativeInfinity; foreach (int f in linie.Felder) if (!bild.Grau[f] && _v.U.Rechnung.G.Art[f] == Gelaende.Klettern) drueber = Math.Max(drueber, bild.Drueber(f)); return double.IsInfinity(drueber) ? null : -drueber; }
        double? karte1 = z is not null && m.Karte is { } k1 ? VonDerKarte(k1) : null; if (z is not null && m.Karte is not null && _l.E.Gefahr(ich, new Moeglichkeit(Was.Weiter) { Summe = karte1 }) > z.Hoechstens) return null;
        if (z is { Stelle: >= 0 } && Besser(z.Stelle).Item2 > z.Hoechstens) return null;
        for (int k = 0; k < weg.Stellen.Count;)
        {
            var (b, g) = Besser(k); if (z is not null && g > z.Hoechstens) { z.Stelle = k; return null; } if (b is null) { stunden += weg.Stellen[k].Minuten / 60; schlimmste = double.PositiveInfinity; chance = .5; summe = -9; k++; continue; }          // darüber kommen sie nach seiner Meinung nicht
            if (g > schlimmste) { schlimmste = g; chance = b.Schlimm[0]; summe = b.Summe[0]; } stunden += b.Stunden; k = Math.Max(k + 1, b.Bis);
        }
        if (m.Karte is { } eigene) summe = z is null ? VonDerKarte(eigene) : karte1;
        return new Moeglichkeit(Was.Weiter) { Stunden = stunden, Chance = chance, Summe = summe, WegWeit = m.Karte is { } ka && linie.AnteilUnbekannt(ka) > _v.U.Welt.Regeln.GrauHoechstens(m.Blick) };
    }
}
