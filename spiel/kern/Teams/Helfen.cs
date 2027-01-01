using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Notfall;

namespace MountainMaster.Kern.AndereTeams;

/// <summary>Die anderen Teams als Helfer für den Notfall eines Teams (S4.4). Ob sie es sich trauen, rechnet der Notfall.</summary>
public sealed class Teamhelfer : INotfallhelfer
{
    private readonly Gemeinschaft _x; private readonly Team _fuer;
    internal Teamhelfer(Gemeinschaft x, Team fuer) { _x = x; _fuer = fuer; }
    public bool HatFunk => _x.Teams.Any(t => t != _fuer && Gemeinschaft.Funkt(t));
    public IEnumerable<Nothelfer> Helfer(Bergtour tour, Berggruppe ausserDieser, DateTime jetzt) => _x.WerKoennteHelfen(_fuer, ausserDieser, true).Select(h => new Nothelfer(h.Leute, h.Da));
    public Mitglied? Finde(int nummer) => _x.Finde(nummer);
}

// Geht etwas schief, hält die Uhr an: Wer kann rechtzeitig da sein, wer bekommt es mit, wer will helfen (P116, P170)?
public sealed partial class Gemeinschaft
{
    /// <summary>Wie eine Gruppe davon erfährt.</summary>
    public enum Woher : byte { Nichts, Dabei, Rufweite, Sicht, Funk }
    public sealed record Helfer(Team Team, Berggruppe Gruppe, IReadOnlyList<Mitglied> Leute, DateTime Da, Woher Woher, double Kraft);
    public int Geholfen { get; private set; }
    private readonly HashSet<(int Wer, int Opfer)> _gerufen = new();

    internal static bool Funkt(Team t) => t.Expedition is not null ? t.AmBerg : t.Tour!.Gruppen.Any(g => g.Funk && g.Stand == Gruppenstand.Unterwegs);
    internal Mitglied? Finde(int nr) => _teamVon.TryGetValue(nr, out var t) && t.Leute.FirstOrDefault(l => l.Nummer == nr) is { } m ? m : Zusammen.SelectMany(v => v.Gaeste).FirstOrDefault(l => l.Nummer == nr);

    /// <summary>Wer es mitbekommt und hinkommt. Jede Gruppe wird für denselben Menschen nur einmal gefragt.</summary>
    /// <param name="gerufen">Hilfe ist gerufen, dann zählt auch der Funk.</param>
    internal IEnumerable<Helfer> WerKoennteHelfen(Team fuer, Berggruppe not, bool gerufen)
    {
        if (not.Not is not { } n) return Array.Empty<Helfer>(); var r = new List<Helfer>();
        foreach (var t in Teams)
        {
            if (t == fuer || t.Tour is null) continue;
            foreach (var g in t.Tour.Gruppen)
            {
                if (g.Stand != Gruppenstand.Unterwegs || g.Not is not null || g.Leute.Count == 0 || Zusammen.Any(v => v.Hilft && (v.A == g || v.B == g)) || _gerufen.Contains((g.Leute[0].Nummer, n.Wer))) continue; int hier = Ort(g, not.Jetzt); var woher = Hoert(t, g, fuer, not, hier, gerufen); if (woher == Woher.Nichts) continue;
                var leute = Kraeftig(t, g).ToArray(); if (leute.Length == 0) continue; _gerufen.Add((g.Leute[0].Nummer, n.Wer)); var (stunden, kraft) = Hin(g, leute, hier, not.Feld); if (stunden is not { } h) continue;
                var ab = g.Jetzt > not.Jetzt ? g.Jetzt : not.Jetzt; var h1 = new Helfer(t, g, leute, ab.AddHours(h), woher, kraft);
                if (t == Spieler)
                {
                    t.Tour.Melde(g, woher is Woher.Dabei or Woher.Rufweite ? "berg.fremder_in_not" : "berg.notruf_gehoert").Mit(("womit", woher), ("um_wen", n.Wer), ("minuten", Math.Max(1, (int)Math.Round(h * 60))));
                    if (FragtIhn(g)) { _fragen.Add(new(Teamfragenart.Helfen, g, fuer, not, false, n.Wer, h1.Da, kraft)); continue; }
                }
                r.Add(h1);
            }
        }
        return r.OrderBy(h => h.Da);
    }

    /// <summary>Wer von ihnen gehen könnte.</summary>
    private static IEnumerable<Mitglied> Kraeftig(Team t, Berggruppe g) => g.Lebende.Where(l => l.Koerper.Gehen.Kann == Kann.Selbst && l.Koerper.EntscheidetMit && l.Koerper.Energie >= (t.Tour!.Rettung?.Regeln.HelferEnergieAb ?? 25));

    /// <summary>
    /// Bekommt man es mit (P116, RETTUNG Punkt 1)? Von selbst erkennt es nur, wer nah ist. Weiter weg muss jemand rufen oder Zeichen geben, oder einer schaut mit dem Fernglas zu. Leute sehen heißt noch nicht, dass man ihre Not erkennt.
    /// </summary>
    private Woher Hoert(Team t, Berggruppe g, Team fuer, Berggruppe not, int hier, bool gerufen)
    {
        int dort = not.Feld; var wann = not.Jetzt; double weit = Abstand(hier, dort); var n = (fuer.Tour!.Rettung ?? t.Tour!.Rettung)!.Regeln; if (hier == dort || weit <= n.NahM) return Woher.Dabei; bool zeichen = Bergtour.GibtZeichen(not); if (zeichen && weit <= R.RufweiteM) return Woher.Rufweite; if (gerufen && Funkt(t) && Funkt(fuer)) return Woher.Funk;
        bool fernglas = g.Lebende.Any(l => l.Koerper.EntscheidetMit && l.Geher.Ausstattung.Hat("fernglas")); if (!fernglas && !(zeichen && weit <= n.ZeichenM)) return Woher.Nichts;
        return weit <= _welt.Regeln.SichtHoechstensM && V.Lage(hier, wann) is { SchlechteSicht: false, Dunkel: false } && _welt.Sicht.Entfernung(_welt.Sicht.AugenAuf(hier), dort) >= 0 ? Woher.Sicht : Woher.Nichts;
    }

    /// <summary>Der Weg zu ihm: auf der eigenen Linie vor oder zurück, sonst quer über den Berg, so weit sie ihn kennen. Gibt Stunden und Kraft, null wenn es keinen gibt.</summary>
    private (double? Stunden, double Kraft) Hin(Berggruppe g, IReadOnlyList<Mitglied> leute, int hier, int dort)
    {
        if (hier == dort) return (0, 0); var felder = g.Weg.Stellen.SelectMany(s => s.Glieder).Select(x => x.Feld).ToList(); int a = felder.IndexOf(hier), b = felder.IndexOf(dort); int[]? weg = null;
        if (a >= 0 && b >= 0) { var l = new List<int>(); foreach (int f in felder.Skip(Math.Min(a, b)).Take(Math.Abs(a - b) + 1)) if (l.Count == 0 || l[^1] != f) l.Add(f); if (a > b) l.Reverse(); weg = l.ToArray(); }
        else if (leute.Where(l => l.Karte is not null).MaxBy(l => l.Koerper.Koennen(Faehigkeit.Orientierung)) is { } l) weg = _welt.Wegsuche.Wege(l.Karte!, l.Blick, hier, dort, wieviele: 1, tag: Welt.Wetter.TagNr(DateOnly.FromDateTime(g.Jetzt))).FirstOrDefault(x => x.Geht)?.Felder;
        if (weg is null || weg.Length < 2) return (null, 0); for (int i = 1; i < weg.Length; i++) if (!_g.SindNachbarn(weg[i - 1], weg[i])) return (null, 0);
        var p = V.Strecke(leute.Take(2).ToArray(), Weg.Ueber(_g, weg, _u.Regeln, _welt.Jahr.Steht, "hilfe"), g.Jetzt, _g.Z[dort] < _g.Z[hier]); return (p.Stunden, p.EnergieAb[0].Max());
    }

    /// <summary>
    /// In dieser Gruppe ist jemand in Not. Wer in der Nähe ist, bekommt es auch ohne Funk mit. Wer kommt, lässt seinen eigenen Plan sein und geht danach mit ihr hinunter (P116).
    /// </summary>
    private void PruefeNot(Team t, Berggruppe g)
    {
        if (g.Not is not { } n) return; var tour = t.Tour!; var alle = n.Art == Notart.Toter ? Array.Empty<Helfer>() : WerKoennteHelfen(t, g, false).ToArray();
        foreach (var h in alle) if (tour.RuftAndere(g, h.Leute, h.Da) is null) tour.Melde(g, "berg.hilfe_verweigert", new[] { h.Team.Sprecher(h.Gruppe).Nummer });
        Aufbruch(t, g, b => alle.FirstOrDefault(h => h.Gruppe == b)?.Kraft ?? 0);
    }
    private void Aufbruch(Team t, Berggruppe g, Func<Berggruppe, double> wieviel)
    {
        // Alle, die gerade losgehen, auch die über Funk gerufenen, sind ab jetzt für nichts anderes mehr da
        var n = g.Not!; var tour = t.Tour!; foreach (var (da, wer, _) in n.Kommen.ToArray())
        {
            if (!_teamVon.TryGetValue(wer[0], out var o) || o == t || o.Tour is null || Zusammen.Any(v => v.Hilft && v.Gaeste.Any(l => wer.Contains(l.Nummer))) || o.Tour.Gruppen.FirstOrDefault(x => x.Leute.Any(l => l.Nummer == wer[0])) is not { } b) continue;
            for (int i = Zusammen.Count - 1; i >= 0; i--) if (Zusammen[i].A == b || Zusammen[i].B == b) Trenne(Zusammen[i]);
            var gehen = b.Leute.Where(l => wer.Contains(l.Nummer)).ToList(); if (gehen.Count == 0) continue; var trupp = b; if (b.Lebende.Any(l => !gehen.Contains(l))) { trupp = o.Tour.Teile(b, gehen); Bergtour.RedetNeu(b, b.Abwaerts ? Lagenart.Abstieg : Lagenart.NeueStelle); }
            tour.Melde(g, "berg.hilfe_angeboten", new[] { gehen[0].Nummer }).Mit(("leute", gehen.Count())); double kraft = wieviel(b); foreach (var l in gehen) l.Koerper.Energie = Math.Max(1, l.Koerper.Energie - kraft); if (_wo.Remove(trupp, out var alt)) Raeume(alt); trupp.Stand = Gruppenstand.BeiAnderen; trupp.Seile.Clear(); Geholfen++; foreach (var l in gehen) o.Tour.Verlauf.Geholfen.Add(l.Nummer);
            var ver = tour.Verlauf; Zusammen.Add(new Verbund { TeamA = t, A = g, TeamB = o, B = trupp, Fest = true, Hilft = true, KommtUm = da, Gaeste = gehen, Stuecke = ver.Stuecke.Count, Gipfel = ver.Gipfel.Count, Vorfaelle = ver.Vorfaelle.Count, Rasten = ver.Rasten.Count });
        }
    }
}
