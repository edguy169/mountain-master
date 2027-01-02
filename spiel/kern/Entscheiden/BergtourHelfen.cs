using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Entscheiden;

public enum Tablette : byte { Schmerz, Aufputsch }

// Kleinigkeiten unterwegs (S4.4c): Tabletten, einem Erschöpften die Last abnehmen und ohne Brille in der Sonne auf Schnee.
public sealed partial class Bergtour
{
    /// <summary>Einer hat dem anderen geholfen, wer und wem. Das zählt in ihrer Beziehung (P130).</summary>
    public Action<Mitglied, Mitglied>? HatGeholfen { get; set; }

    /// <summary>Über den Spieler bestimmt sein Charakter nur, wenn er die Tour überspringt.</summary>
    private bool EntscheidetSelbst(Mitglied l) => !l.Spieler || Spielweise == Spielweise.Ueberspringen;

    private void Kleinigkeiten(Berggruppe g, List<Mitglied> leute) { GibtLastZurueck(leute, false); NehmenTabletten(g, leute); NimmtLastAb(g, leute); Erleichtern(g, leute); if (_g.Z[g.Feld] > 5000) TeilenLuft(g, leute); }

    // ---- Tabletten (P121) ----------------------------------------------------------------------------------------------------------------------------------

    /// <summary>Schmerztabletten nimmt, wer ab mittel verletzt ist und noch selbst gehen muss, eine am Tag. Aufputschmittel nimmt nur ein Waghalsiger mit wenig Energie, wenn das Ziel nah ist.</summary>
    private void NehmenTabletten(Berggruppe g, List<Mitglied> leute)
    {
        if (g.Medizin <= 0) return; var r = E.R.Tabletten; int heute = DateOnly.FromDateTime(g.Jetzt).DayNumber;
        foreach (var l in leute)
        {
            var k = l.Koerper; if (!EntscheidetSelbst(l) || !k.EntscheidetMit) continue;
            if (k.Schmerztabletten == 0 && l.SchmerzTag != heute && k.BrauchtSchmerztablette(r.SchmerzAb)) Nimmt(g, l, Tablette.Schmerz);
            if (k.Aufputschmittel == 0 && k.Energie < r.AufputschUnter && l.Wesen.Hat(Wesen.Waghalsig) && !g.Abwaerts && _g.Z[g.Auf.Stellen[^1].FeldBis] - _g.Z[g.Feld] <= r.ZielNahM) Nimmt(g, l, Tablette.Aufputsch);
        }
    }

    private bool Nimmt(Berggruppe g, Mitglied l, Tablette was)
    {
        if (OhneTabletten?.Invoke() == true) return false;      // in der Kindheit nimmt niemand welche (WM-NACHFIX, 5I N22)
        if (g.Medizin <= 0) return false; g.Medizin--; var k = l.Koerper; if (was == Tablette.Schmerz) { l.SchmerzTag = DateOnly.FromDateTime(g.Jetzt).DayNumber; _k.NimmSchmerztablette(k, Meldungen); } else _k.NimmAufputschmittel(k, Meldungen);
        Melde(g, (was == Tablette.Schmerz ? k.Schmerztabletten : k.Aufputschmittel) > 1 ? "berg.tabletten_zu_viel" : "berg.tabletten", new[] { l.Nummer }).Mit(("was", was), ("noch", g.Medizin), ("stufe", k.Wie(Zustandsart.Vergiftung) is > Stufe.Keine and var gift ? gift : null)); return true;
    }

    private (Berggruppe G, Mitglied Ich)? Spieler() { foreach (var g in Gruppen) if (g.Stand == Gruppenstand.Unterwegs) foreach (var l in g.Leute) if (l.Spieler && l.Lebt) return (g, l); return null; }

    /// <summary>Kann der Spieler jetzt eine Tablette nehmen? Jede kostet eine Einheit Medizin.</summary>
    /// <summary>Eine Tour der Kindheit. Dort nimmt niemand Tabletten.</summary>
    public Func<bool>? OhneTabletten { get; set; }
    public bool KannTablette => OhneTabletten?.Invoke() != true && Spieler() is { } s && s.G.Medizin > 0 && s.Ich.Koerper.EntscheidetMit;
    /// <summary>Der Spieler nimmt eine Tablette, wann er will und auch zu viele. Eine offene Frage bleibt offen.</summary>
    /// <summary>Wie viele Einheiten Medizin die eigene Seilschaft noch hat.</summary>
    public int Tablettenvorrat => Spieler() is { } s ? s.G.Medizin : 0;
    public bool NimmTablette(Tablette was) { if (!KannTablette) return false; var (g, ich) = Spieler()!.Value; bool ok = Nimmt(g, ich, was); Speichert?.Invoke(); return ok; }

    // ---- Last abnehmen (P130) -----------------------------------------------------------------------------------------------------------------------------

    /// <summary>Wer erschöpft ist und die anderen aufhält, dem nimmt der Stärkste die halbe Last ab, wenn er ihn mag oder die Gruppe führt.</summary>
    private void NimmtLastAb(Berggruppe g, List<Mitglied> leute)
    {
        if (leute.Count < 2) return; foreach (var m in leute) if (LastZuViel(g, leute, m) is { } h && EntscheidetSelbst(h) && (ReferenceEquals(g.Fuehrer, h) || (h.Mag?.Invoke(m.Nummer) ?? 50) > E.R.Last.MagUeber)) Uebernimmt(g, h, m);
    }

    /// <summary>Hält er die anderen auf, weil er erschöpft ist? Dann kommt der Stärkste zurück, der ihm helfen könnte. ANNAHME: Er hält sie auf, wenn er als Einziger erschöpft ist, denn dann rasten sie seinetwegen. Der Stärkste muss es tragen können.</summary>
    private Mitglied? LastZuViel(Berggruppe g, List<Mitglied> leute, Mitglied m)
    {
        var r = E.R.Last; if (m.Koerper.Energie >= r.ErschoepftUnter || m.Geher.LastKg <= 0 || m.Abgegeben is not null || m.Koerper.Gehen.Kann != Kann.Selbst || g.Stelle >= g.Weg.Stellen.Count) return null; var st = g.Weg.Stellen[g.Stelle]; if (st.Klettern) return null;
        Mitglied? h = null; foreach (var l in leute) if (l != m && l.Koerper.Gehen.Kann == Kann.Selbst && l.Koerper.EntscheidetMit && (h is null || l.Koerper.Koennen(Faehigkeit.Kraft) > h.Koerper.Koennen(Faehigkeit.Kraft))) h = l; if (h is null) return null;
        foreach (var l in leute) if (l != m && l.Koerper.Energie < r.ErschoepftUnter) return null;
        var (tag, uhr) = Vorausschau.Zeit(g.Jetzt); double kg = m.Geher.LastKg * r.Teil; h.Geher.LastKg += kg; bool geht = _u.Rechnung.LastAnteil(h.Geher, st, tag, uhr) <= 1; h.Geher.LastKg -= kg; return geht ? h : null;
    }

    private void Uebernimmt(Berggruppe g, Mitglied h, Mitglied m)
    {
        double kg = m.Geher.LastKg * E.R.Last.Teil; m.Geher.LastKg -= kg; h.Geher.LastKg += kg; m.Abgegeben = (h.Nummer, kg); Melde(g, "berg.last_abgenommen", new[] { h.Nummer, m.Nummer }).Mit(("kilo", kg)); HatGeholfen?.Invoke(h, m);
    }

    /// <summary>Hat er sich erholt, trägt er wieder selbst, spätestens am Ende der Tour. Ist der andere tot oder in einer anderen Gruppe, bleibt es dort.</summary>
    private void GibtLastZurueck(IReadOnlyList<Mitglied> leute, bool ende)
    {
        foreach (var m in leute) if (m.Abgegeben is { } a && (ende || m.Koerper.Energie >= E.R.Last.ZurueckAb)) foreach (var h in leute) if (h.Nummer == a.Wer && h.Lebt) { h.Geher.LastKg = Math.Max(0, h.Geher.LastKg - a.Kg); m.Geher.LastKg += a.Kg; m.Abgegeben = null; break; }
    }

    /// <summary>Wem der Spieler jetzt Last abnehmen könnte, null wenn keinem.</summary>
    public Mitglied? BrauchtHilfeMitLast { get { if (Spieler() is not { } s) return null; var leute = s.G.Lebende.ToList(); foreach (var m in leute) if (ReferenceEquals(LastZuViel(s.G, leute, m), s.Ich)) return m; return null; } }
    /// <summary>Der Spieler nimmt ihm die halbe Last ab. War gerade eine Frage offen, wird sie neu gestellt, denn Zeit und Kraft haben sich geändert.</summary>
    public bool NimmLastAb()
    {
        if (BrauchtHilfeMitLast is not { } m) return false; var (g, ich) = Spieler()!.Value; Uebernimmt(g, ich, m); FrageZurueck(g); Speichert?.Invoke(); return true;
    }

    // ---- Ohne Brille in der Sonne (P65) -------------------------------------------------------------------------------------------------------------------

    /// <summary>Er hat keine Brille mehr und geht bei gutem Wetter am Tag über Schnee oder Eis. Der Satz spricht den Spieler an, deshalb kommt er nur bei ihm, einmal am Tag.</summary>
    private void Blendet(Berggruppe g, Mitglied m, Stueck s)
    {
        if (!m.Koerper.BrilleWeg || !m.Lebt) return; var (tag, uhr) = Verhaeltnisse.Zeit(s.Tag, s.Uhr + s.Stunden / 2); if (!_u.Rechnung.AufSchnee(s.FeldVon, tag, s.Schnee) && !_u.Rechnung.AufSchnee(s.FeldBis, tag, s.Schnee)) return;
        if (_welt.Wetter.Um(_welt.Zone, (s.HoeheVon + s.HoeheBis) / 2, tag, uhr).Phase != Phase.Gut || _welt.Wetter.Hell(_welt.Zone, tag) is var (von, bis) && (uhr < von || uhr >= bis)) return;
        if (m.Spieler && m.GeblendetAm != tag.DayNumber) { m.GeblendetAm = tag.DayNumber; Melde(g, "berg.sonne_auf_schnee").Mit(("grund", "brille_verloren")); } Kleinkram.Blendet(_k, m.Koerper, true, true, s.Stunden, _w, Meldungen);
    }
}
