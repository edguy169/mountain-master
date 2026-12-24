using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Leiten;

namespace MountainMaster.Kern.AndereTeams;

// Geht etwas schief, hält die Uhr an: Wer kann rechtzeitig da sein, wer bekommt es mit, wer will helfen (P116, P170)?
public sealed partial class Gemeinschaft : IAndereHelfer
{
    private readonly List<Notfall> _offen = new();
    public IReadOnlyList<Notfall> Offen => _offen;
    public void Erledigt(Notfall n) => _offen.Remove(n);
    public void GehtHeim(Team team, Berggruppe gruppe) => team.Tour!.GehtHeim(gruppe);
    /// <summary>Wer sich um Notfälle kümmert (S4c). Ohne Angabe bleiben sie in <see cref="Offen"/> stehen.</summary>
    public Action<Notfall>? BeiNot { get; set; }

    private void Not(Team t, Berggruppe g, Bergtour tour, int ab)
    {
        if (_offen.Any(n => n.Gruppe == g)) return; int wer = g.Hilflos ?? (g.Lebende.FirstOrDefault()?.Nummer ?? -1); if (wer < 0) return; var m = g.Leute.First(l => l.Nummer == wer);
        bool spalte = false; for (int i = ab; i < tour.Ereignisse.Count; i++) spalte |= tour.Ereignisse[i].Kennung == "berg.in_der_spalte" && tour.Ereignisse[i].Beteiligte.Contains(wer);
        var n = new Notfall(t, g, wer, spalte || Koerperregeln.Schlimmste(m.Koerper) >= Stufe.Schwer ? Notart.Verletzt : Notart.Festgesessen, g.Feld, g.Jetzt); _offen.Add(n);
        // Wer es hört, sagt etwas dazu. Ob jemand kommt, entscheidet die Rettung
        foreach (var h in WerHilft(n))
        {
            if (h.Team == Spieler) h.Team.Tour!.Melde(h.Gruppe, h.Woher is Hoert.Dabei or Hoert.Rufweite ? "berg.fremder_in_not" : "berg.notruf_gehoert");
            else if (h.Wer.Count > 0) tour.Melde(g, "berg.hilfe_angeboten", new[] { h.Wer[0].Nummer }); else tour.Melde(g, "berg.hilfe_verweigert", new[] { h.Team.Sprecher(h.Gruppe).Nummer });
        }
        BeiNot?.Invoke(n);
    }

    /// <summary>
    /// Wer es mitbekommt, mit allen, die gehen würden. Die Liste nennt auch, wer es hört und nicht will, dann ist <see cref="Helfer.Wer"/> leer. Wer zu spät käme, steht nicht darin.
    /// </summary>
    public IReadOnlyList<Helfer> WerHilft(Notfall n)
    {
        var r = new List<Helfer>(); var opfer = n.Gruppe.Leute.First(l => l.Nummer == n.Wer);
        foreach (var t in Teams)
            if (t.Tour is { } tour) foreach (var g in tour.Gruppen)
            {
                if (g == n.Gruppe || g.Stand is not (Gruppenstand.Unterwegs or Gruppenstand.AmZiel) || !g.Lebende.Any()) continue; int hier = Ort(g, n.Wann); var woher = Hoert_(t, g, hier, n); if (woher == Hoert.Nichts || n.Art == Notart.Verschuettet && woher != Hoert.Dabei) continue;
                var (weg, stunden) = Hin(g, hier, n.Feld); if (weg is null) continue; double haelt = n.Art == Notart.Verschuettet ? 0 : 24 * L.Krise.HaeltDurch(_g.Z[n.Feld], n.Gruppe.Zelt ? Schutz.Zelt : opfer.Geher.Ausstattung.Hat("biwaksack") ? Schutz.Biwak : Schutz.Nichts, opfer.Rationen, Math.Min(4, (int)Koerperregeln.Schlimmste(opfer.Koerper)));
                var aussicht = n.Art == Notart.Verschuettet ? HilfeAussicht.Gering : Entscheidung.Aussicht(haelt - (g.Jetzt > n.Wann ? (g.Jetzt - n.Wann).TotalHours : 0), stunden); if (aussicht == HilfeAussicht.Keine) continue;
                r.Add(new(t, g, stunden, woher, Wollen(g, opfer, weg, stunden, aussicht), aussicht, weg));
            }
        return r.OrderBy(h => h.Wer.Count == 0).ThenBy(h => h.Stunden).ToArray();
    }

    /// <summary>Hört, sieht oder funkt man es (P116)? Funk haben nur Expeditionen, und jeder Spruch kommt nur mit einer Chance durch, die am Jahr hängt.</summary>
    private Hoert Hoert_(Team t, Berggruppe g, int hier, Notfall n)
    {
        double weit = Abstand(hier, n.Feld); if (weit < 1 || hier == n.Feld) return Hoert.Dabei; if (weit <= R.RufweiteM) return Hoert.Rufweite;
        if (weit <= _welt.Regeln.SichtHoechstensM && V.Lage(hier, n.Wann) is { SchlechteSicht: false, Dunkel: false } && _welt.Sicht.Entfernung(_welt.Sicht.AugenAuf(hier), n.Feld) >= 0) return Hoert.Sicht;
        if (Funkt(t) && Funkt(n.Team)) { var w = new Welt.FesterWurf($"{_welt.Wetter.Saat}|notruf|{n.Wer}|{Welt.Wetter.TagNr(DateOnly.FromDateTime(n.Wann))}"); for (int i = 0; i < L.Funkversuche; i++) if (w[t.Nr * 16L + i] < _welt.Jahr.FunkspruchKommtDurch) return Hoert.Funk; }
        return Hoert.Nichts;
    }
    private static bool Funkt(Team t) => t.Expedition is not null || t.Tour?.Verlauf.Expedition == true;

    /// <summary>Der Weg zu ihm: auf der eigenen Linie vor oder zurück, sonst quer über den Berg, so weit sie ihn kennen.</summary>
    private (Weg? Weg, double Stunden) Hin(Berggruppe g, int hier, int dort)
    {
        var felder = g.Weg.Stellen.SelectMany(s => s.Glieder).Select(x => x.Feld).ToList(); int a = felder.IndexOf(hier), b = felder.IndexOf(dort); int[]? weg = null; if (hier == dort) return (g.Weg, 0);
        if (a >= 0 && b >= 0) { weg = felder.Skip(Math.Min(a, b)).Take(Math.Abs(a - b) + 1).ToArray(); if (a > b) Array.Reverse(weg); weg = Ohne(weg); }
        else if (g.Lebende.Where(l => l.Karte is not null).MaxBy(l => l.Koerper.Koennen(Faehigkeit.Orientierung)) is { } l) weg = _welt.Wegsuche.Wege(l.Karte!, l.Blick, hier, dort, wieviele: 1, tag: Welt.Wetter.TagNr(DateOnly.FromDateTime(g.Jetzt))).FirstOrDefault(x => x.Geht)?.Felder;
        if (weg is null || weg.Length < 2) return (null, 0); for (int i = 1; i < weg.Length; i++) if (!_g.SindNachbarn(weg[i - 1], weg[i])) return (null, 0);
        var w = Weg.Ueber(_g, weg, _u.Regeln, _welt.Jahr.Steht, "hilfe"); return (w, V.Strecke(g.Lebende.Take(2).ToArray(), w, g.Jetzt, _g.Z[dort] < _g.Z[hier], false).Stunden);
    }
    private static int[] Ohne(int[] f) { var r = new List<int>(f.Length); foreach (int x in f) if (r.Count == 0 || r[^1] != x) r.Add(x); return r.ToArray(); }

    /// <summary>Wer hingehen will. Es zählt seine Grenze für diesen Menschen, sein Ziel, das Wetter, seine Kraft und wie gefährlich der Weg ist (P170). Gewürfelt wird nichts.</summary>
    private IReadOnlyList<Mitglied> Wollen(Berggruppe g, Mitglied opfer, Weg weg, double stunden, HilfeAussicht aussicht)
    {
        var leute = g.Lebende.Where(l => l.Koerper.Gehen.Kann == Kann.Selbst && l.Koerper.EntscheidetMit).ToArray(); if (leute.Length == 0) return leute; var alle = leute.Select(l => l.Jetzt(g.Jetzt)).ToArray(); var ja = new List<Mitglied>(); bool ab = weg.Stellen[^1].FeldBis is var z && _g.Z[z] < _g.Z[weg.Stellen[0].FeldVon];
        for (int i = 0; i < leute.Length; i++)
        {
            var seil = new[] { leute[i] }.Concat(leute.Where((_, k) => k != i)).Take(2).ToArray(); double chance = 0, energie = 1; double? summe = null; var wetter = V.Erwartet(g.Feld, g.Jetzt, g.Jetzt.AddHours(stunden), V.MerktStunden(leute)); bool geht = true;
            if (stunden > 0) { double heil = 1; energie = 0; foreach (var st in weg.Stellen) { if (V.Stelle(seil, st, Technik.Ueblich, g.Jetzt, ab) is not { } x) { geht = false; break; } heil *= 1 - x.Schlimm[0]; energie += x.Energie[0]; if (x.Summe[0] is { } s && !(summe <= s)) summe = s; } chance = 1 - heil; }
            if (!geht) continue; var m = new Moeglichkeit(Was.Weiter) { Stunden = stunden, Chance = chance, Summe = summe, Wetter = wetter, Nacht = g.Jetzt.AddHours(stunden) > V.Hell(g.Jetzt).Bis, Rueckweg = Math.Min(9, leute[i].Koerper.Energie / Math.Max(1, 2 * energie)) };
            if (E.Hilft(alle[i], leute[i].Steht?.Invoke(opfer.Nummer) ?? Naehe.Fremder, leute[i].Ziel, new[] { m }, aussicht, alle) == 0) ja.Add(leute[i]);
        }
        return ja;
    }

    /// <summary>Wer hilft, bricht seinen Plan ab (P116). Will nur ein Teil gehen, bleiben die anderen zurück und steigen ab. ANNAHME: Unter zwei Leuten geht nur, wer schon da ist, sonst kommt einer aus der Gruppe mit.</summary>
    public Berggruppe Schicke(Helfer h)
    {
        if (h.Wer.Count == 0) throw new InvalidOperationException("Sie wollen nicht helfen"); var tour = h.Team.Tour!; var g = h.Gruppe; for (int i = Zusammen.Count - 1; i >= 0; i--) if (Zusammen[i].A == g || Zusammen[i].B == g) Trenne(Zusammen[i]);
        var geht = h.Wer.ToList(); if (geht.Count == 1 && h.Stunden > 0) geht.AddRange(g.Lebende.Where(l => l != geht[0] && l.Koerper.Gehen.Kann == Kann.Selbst).Take(1));
        var trupp = g.Lebende.All(geht.Contains) ? g : tour.Teile(g, geht); if (trupp != g) tour.GibtAuf(g); if (_wo.Remove(trupp, out var alt)) Raeume(alt);
        if (h.Stunden > 0) tour.GehtHelfen(trupp, h.Weg); if (trupp.Stand == Gruppenstand.AmZiel) h.Team.Tour!.Melde(trupp, "berg.hilfe_angeboten", new[] { geht[0].Nummer }); return trupp;
    }
}
