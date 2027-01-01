using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.AndereTeams;

// Zwei Gruppen treffen sich: erzählen, warnen, zusammen weitergehen oder nicht (P167, P170, P285)
public sealed partial class Gemeinschaft
{
    private readonly Dictionary<(int, int, bool), DateOnly> _getroffen = new(); private readonly HashSet<(int, int)> _gesehen = new(), _gefragt = new();
    public int Getroffen { get; private set; }

    /// <summary>Wollen beide dasselbe, was nur einer haben kann (P285)?</summary>
    public bool SindKonkurrenten(Team a, Team b) => a.Ziel == b.Ziel && Konkurrenz.Konkurrenten(a.Will, b.Will, a.Sprecher().Wer.Land == b.Sprecher().Wer.Land);
    public bool SindZusammen(Berggruppe a, Berggruppe b) { foreach (var v in Zusammen) if (v.A == a && v.B == b || v.A == b && v.B == a) return true; return false; }
    private static (int, int) Paar(Berggruppe a, Berggruppe b) { int x = a.Leute.Count > 0 ? a.Leute[0].Nummer : -1, y = b.Leute.Count > 0 ? b.Leute[0].Nummer : -1; return x < y ? (x, y) : (y, x); }

    private void Begegne(Team t, Berggruppe g)
    {
        int hier = g.Feld; double ruf = R.RufweiteM; bool frei = Spieler is not null && !V.Lage(hier, g.Jetzt).SchlechteSicht; var tag = DateOnly.FromDateTime(g.Jetzt);
        foreach (var o in Teams)
        {
            if (o == t || o.Fern || o.Tour is null) continue;
            foreach (var b in o.Tour.Gruppen.ToArray())
            {
                if (b.Stand != Gruppenstand.Unterwegs || b.Beginn > g.Jetzt || SindZusammen(g, b) || g.Stand != Gruppenstand.Unterwegs) continue; int dort = Ort(b, g.Jetzt); double weit = Abstand(hier, dort);
                if (weit > ruf) { if (frei && (t == Spieler || o == Spieler)) Sieht(t, g, o, b, hier, dort, weit, tag); continue; }
                var paar = Paar(g, b); var p = (paar.Item1, paar.Item2, g.Abwaerts != b.Abwaerts); bool neu = !_getroffen.TryGetValue(p, out var zuletzt) || zuletzt != tag; if (neu) { _getroffen[p] = tag; Getroffen++; Treffen(t, g, o, b); }
                if (g.Stand == Gruppenstand.Unterwegs && Leute(g).Any() && Leute(b).Any()) ZusammenWeiter(t, g, o, b);
            }
        }
        if (Firmen.Count > 0 && t == Spieler) foreach (var f in Firmen) if (f.Heute.Count > 0 && _gesehen.Add((-1 - f.Nr, tag.DayNumber))) t.Tour!.Melde(g, "berg.andere_gesehen").Mit(("art", "firma"), ("leute", f.Heute.Count));
    }
    private static IEnumerable<Mitglied> Leute(Berggruppe g) => g.Lebende;
    /// <summary>Was man von einer anderen Gruppe sieht, zum Erzählen: wie viele, wer für sie spricht, wohin sie gehen und ob sie schon oben waren.</summary>
    private static (string, object?)[] Andere(Team t, Berggruppe g) => g.Leute.Count == 0 ? Array.Empty<(string, object?)>() : new (string, object?)[] { ("leute", g.Lebende.Count()), ("anderer", t.Sprecher(g).Nummer), ("richtung_andere", g.Abwaerts ? "ab" : "auf"), ("art", t.Art), ("andere_oben", g.WarOben) };

    /// <summary>Weiter weg sieht man sie nur, wenn nichts dazwischen ist (P104).</summary>
    private void Sieht(Team t, Berggruppe g, Team o, Berggruppe b, int hier, int dort, double weit, DateOnly tag)
    {
        var (ich, meine, sie, seine, von, nach) = t == Spieler ? (t, g, o, b, hier, dort) : (o, b, t, g, dort, hier); if (weit > _welt.Regeln.SichtHoechstensM || V.Lage(von, g.Jetzt).Dunkel) return; var k = (sie.Nr, tag.DayNumber); if (_gesehen.Contains(k)) return;
        if (_welt.Sicht.Entfernung(_welt.Sicht.AugenAuf(von), nach) < 0) return; _gesehen.Add(k); ich.Tour!.Melde(meine, "berg.andere_gesehen").Mit(Andere(sie, seine)).Mit(("meter", weit));
    }

    /// <summary>Sie sind in Rufweite. Wer schon oben war, erzählt, und jeder warnt vor dem, was eben passiert ist.</summary>
    private void Treffen(Team t, Berggruppe g, Team o, Berggruppe b)
    {
        t.Tour!.Melde(g, "berg.andere_gruppe").Mit(Andere(o, b)); o.Tour!.Melde(b, "berg.andere_gruppe").Mit(Andere(t, g)); Redet(t, g, o, b); Redet(o, b, t, g);
    }
    private void Redet(Team wer, Berggruppe g, Team zu, Berggruppe b)
    {
        var erzaehlt = wer.Sprecher(g); var hoert = zu.Sprecher(b); if (!erzaehlt.Lebt || !hoert.Lebt) return; var vor = b.Weg.Stellen.Skip(b.Stelle).SelectMany(s => s.Glieder).Select(x => x.Feld).ToHashSet();
        if (g.Abwaerts && !b.Abwaerts && g.Auf.Stellen.SelectMany(s => s.Glieder).Any(x => vor.Contains(x.Feld)))
        {
            // Was er sagt, hängt daran, ob er ihn mag und ob er dort selbst noch etwas vorhat (P238)
            var wieviel = Reden.WasErSagt(erzaehlt.Jetzt(g.Jetzt), erzaehlt.Mag?.Invoke(hoert.Nummer) ?? 50, SindKonkurrenten(wer, zu)); if (wieviel != Leiten.Erzaehlt.Nichts) zu.Tour!.Melde(b, "berg.andere_kommen_herunter", new[] { erzaehlt.Nummer }).Mit(Andere(wer, g)).Mit(("erzaehlt", wieviel));
            if (erzaehlt.Karte is { } von) foreach (var l in b.Lebende) if (l.Karte is { } an) if (Erzaehle(von, an, vor, wieviel)) KarteNeu(b);
        }
        foreach (var x in wer.Gefahren)
        {
            if ((b.Jetzt - x.Wann).TotalHours is < 0 or > 24 || !x.Felder.Any(vor.Contains)) continue; zu.Tour!.Melde(b, "berg.warnung_rufen", new[] { erzaehlt.Nummer }).Mit(("wovor", x.Was), ("stunden", Math.Max(1, (int)Math.Round((b.Jetzt - x.Wann).TotalHours))));
            foreach (var l in b.Lebende) if (l.Karte is { } k) { k.Passiert(x.Felder, Wetter.TagNr(DateOnly.FromDateTime(x.Wann)), x.Was, _welt.Regeln); KarteNeu(b); } break;
        }
    }
    private void KarteNeu(Berggruppe g) { g.KartenNeu = true; _umwege.Remove(g); }
    /// <summary>Weitererzählt wird alles eine Stufe ungenauer (P168), und nur über den Weg, um den es geht.</summary>
    /// <returns>Falsch, wenn er das alles schon wusste.</returns>
    private bool Erzaehle(EigeneKarte von, EigeneKarte an, IEnumerable<int> felder, Erzaehlt wieviel)
    {
        bool neu = false; if (wieviel == Leiten.Erzaehlt.Nichts) return neu;
        foreach (int f in felder)
        {
            int s = Math.Max((int)von.Schwierigkeit(f) - 1, 0), d = Math.Max((int)von.Gefahr(f) - 1, 0); if (wieviel != Leiten.Erzaehlt.Alles) { s = 0; if (_g.StufeLawine[f] < 3 && _g.StufeStein[f] < 3 && _g.StufeSerac[f] < 3) d = 0; }
            neu |= s > (int)an.Schwierigkeit(f) || d > (int)an.Gefahr(f); if (s + d > 0) an.Lerne(f, Wissen.Packe(s, d, s > 0 && von.KenntGriffe(f), d > 0 ? von.Uebersehen(f) : Gefahrenart.Keine));
        }
        return neu;
    }

    // ---- Zusammen weiter (P170, P285) ------------------------------------------------------------------------------------------------------------------------

    /// <summary>Haben sie denselben Weg vor sich? Dann zählt, was die Führer davon halten.</summary>
    private void ZusammenWeiter(Team t, Berggruppe g, Team o, Berggruppe b)
    {
        if (g.Stelle >= g.Weg.Stellen.Count || b.Stelle >= b.Weg.Stellen.Count || g.Abwaerts != b.Abwaerts || g.Weg.Route?.Id is not { } route && g.Weg.Stellen[0].Linie is null || g.Umgekehrt != b.Umgekehrt || g.Weg.Stellen.Count != b.Weg.Stellen.Count || g.Naechste.FeldVon != b.Naechste.FeldVon || g.Weg.Stellen[^1].FeldBis != b.Weg.Stellen[^1].FeldBis) return;
        if (!_gefragt.Add(Paar(g, b)) || WollenZusammen(t, g, o, b) is not var (ja, jb, streng, seil)) return; bool namenlos = t.Art == Teamart.Hobby || o.Art == Teamart.Hobby; if (streng) { t.Tour!.Melde(g, "berg.konkurrenten").Mit(Andere(o, b)); o.Tour!.Melde(b, "berg.konkurrenten").Mit(Andere(t, g)); }
        // Der Spieler wird gefragt, wenn der andere will
        foreach (var (er, meine, seine, will) in new[] { (o, g, b, jb), (t, b, g, ja) }) if (FragtIhn(meine)) { if (!will) { if (ReferenceEquals(meine, g)) ja = false; else jb = false; break; } Spieler!.Tour!.Melde(meine, "berg.zusammen_frage", new[] { er.Sprecher(seine).Nummer }).Mit(Andere(er, seine)); _fragen.Add(new(Teamfragenart.Zusammen, meine, er, seine, !namenlos && seil)); return; }
        if (!ja || !jb) { if (ja || jb) { t.Tour!.Melde(g, "berg.getrennt_weiter").Mit(Andere(o, b)).Mit(("grund", ja ? "andere_wollen_nicht" : "wir_wollen_nicht")); o.Tour!.Melde(b, "berg.getrennt_weiter").Mit(Andere(t, g)).Mit(("grund", jb ? "andere_wollen_nicht" : "wir_wollen_nicht")); } return; }
        Verbinde(t, g, o, b, !namenlos && seil);
    }
    /// <summary>Was jeder der beiden Führer davon hält, zusammen weiterzugehen (P170, P285). Gehen sie schon lose zusammen, geht es nur noch ums Seil, dann zählt keine Konkurrenz mehr.</summary>
    /// <returns>null, wenn sich vor ihnen nichts vergleichen lässt. Streng heißt, sie wollen beide als Erste hinauf.</returns>
    private (bool Ja, bool Jb, bool Streng, bool Seil)? WollenZusammen(Team t, Berggruppe g, Team o, Berggruppe b)
    {
        var a1 = t.Sprecher(g); var b1 = o.Sprecher(b); if (Lohnt(t, g, a1, o, b, b1) is not { } s1 || Lohnt(o, b, b1, t, g, a1) is not { } s2) return null;
        bool land = a1.Wer.Land == b1.Wer.Land, not = s1.A.GefahrAllein > s1.A.Grenze || s2.A.GefahrAllein > s2.A.Grenze; var p1 = a1.Jetzt(g.Jetzt); var p2 = b1.Jetzt(b.Jetzt); bool ja, jb, streng = false;
        var wie = R.Konkurrenz.TunSichZusammen(t.Will, o.Will, R.Konkurrenz.Punkte(p1.Wesen, a1.Ziel, p1.Sympathie(p2), Lage(s1, s2)), R.Konkurrenz.Punkte(p2.Wesen, b1.Ziel, p2.Sympathie(p1), Lage(s2, s1)), land);
        if (wie == Konkurrenz.Zusammen.WieSonst || not || SindZusammen(g, b)) (ja, jb) = E.Zusammen(p1, p2, s1.A, s2.A);
        else { streng = SindKonkurrenten(t, o); ja = jb = wie == Konkurrenz.Zusammen.Geteilt && s1.A.TempoDerAnderen >= .8 && s2.A.TempoDerAnderen >= .8 && s1.A.IhrSchwaechster > -2 && s2.A.IhrSchwaechster > -2; }
        return (ja, jb, streng, s1.Seil || s2.Seil);
    }

    private readonly record struct Sicht(Entscheidung.Anschluss A, bool Seil, double Stunden, bool ZuSchwer);
    private static Konkurrenz.Lage Lage(Sicht ich, Sicht er)
    {
        var l = Konkurrenz.Lage.Keine; if (ich.ZuSchwer || ich.Seil) l |= Konkurrenz.Lage.AlleinZuSchwer; if (er.Stunden <= .8 * ich.Stunden) l |= Konkurrenz.Lage.AndererSchneller; if (ich.Stunden <= .8 * er.Stunden) l |= Konkurrenz.Lage.SelbstSchneller; return l;
    }

    /// <summary>Wie gefährlich die schwerste Stelle vor ihnen dem Führer allein vorkommt und wie gefährlich zusammen (P170). Zusammen steigt am Seil der Beste von allen vor, und jeder weiß, was der andere weiß.</summary>
    private Sicht? Lohnt(Team t, Berggruppe g, Mitglied chef, Team o, Berggruppe b, Mitglied anderer)
    {
        var leute = g.Lebende.ToArray(); var alle = leute.Select(l => l.Jetzt(g.Jetzt)).ToArray(); var ich = alle[Array.IndexOf(leute, chef)]; double grenze = E.Grenze(ich, new Zielumstand(chef.Ziel, g.Neuland, g.Geschafft > .5 && !g.Abwaerts));
        int schwer = g.Stelle; for (int i = g.Stelle + 1; i < g.Weg.Stellen.Count; i++) if (g.Weg.Stellen[i].Wert > g.Weg.Stellen[schwer].Wert) schwer = i;
        Mitglied[] Seil(IEnumerable<Mitglied> wer) => wer.Distinct().Take(3).ToArray(); double Ende(Berggruppe x) => x.Plan.StundenAb[x.Stelle]; double rest = Math.Max(.01, g.Plan.Energie(chef.Nummer, g.Stelle, g.Weg.Stellen.Count));
        double Gefahr(Mitglied[] seil, out Stueckblick? x) { x = V.Stueck(seil, g.Weg, schwer, Technik.Ueblich, g.Jetzt, g.Abwaerts, g.Zelt); if (x is null) return 100; int i = Array.IndexOf(seil, chef); return E.Gefahr(ich, new Moeglichkeit(Was.Weiter) { Stunden = x.Stunden, Chance = x.Schlimm[i], Summe = x.Summe[i], Wetter = x.Wetter, Nacht = x.ImDunkeln, Rueckweg = Math.Min(9, chef.Koerper.Energie / rest) }, alle); }
        double allein = Gefahr(Seil(leute.Prepend(chef)), out _); var bester = b.Lebende.MaxBy(l => g.Weg.Stellen[schwer].Klettern ? Math.Max(l.Koerper.Koennen(Faehigkeit.Fels), l.Koerper.Koennen(Faehigkeit.Eis)) : l.Koerper.Koennen(Faehigkeit.Ausdauer)); if (bester is null) return null;
        double zusammen = Gefahr(Seil(new[] { chef, bester }.Concat(leute)), out _), schwach = 0; var sie = V.Stueck(b.Lebende.Take(3).ToArray(), g.Weg, schwer, Technik.Ueblich, g.Jetzt, b.Abwaerts, b.Zelt); if (sie is not null) foreach (var s in sie.Summe) if (s is { } y) schwach = Math.Min(schwach, y);
        double ihr = Math.Max(.01, Ende(b)), mein = Math.Max(.01, Ende(g)); return new(new(allein, Math.Min(allein, zusammen), g.Abwaerts ? grenze : 101, mein / ihr, schwach, chef.Naehe(anderer.Nummer) is var n && chef.Steht is null ? Entscheiden.Naehe.Fremder : n, chef.Ziel), zusammen < allein - 1, mein, allein > grenze);          // hinauf können sie immer noch umkehren, Hilfe brauchen sie erst, wenn sie allein nicht mehr hinunterkommen
    }

    private void Verbinde(Team t, Berggruppe g, Team o, Berggruppe b, bool fest)
    {
        Zusammen.RemoveAll(w => !w.Fest && (w.A == g && w.B == b || w.A == b && w.B == g));
        // Fest zusammen gehen sie in der Tour des Spielers weiter, sonst bei dem, dessen Wort mehr zählt
        if (o == Spieler || t != Spieler && fest && Gewicht(o, b) > Gewicht(t, g)) (t, g, o, b) = (o, b, t, g);
        t.Tour!.Melde(g, "berg.zusammengeschlossen").Mit(Andere(o, b)); o.Tour!.Melde(b, "berg.zusammengeschlossen").Mit(Andere(t, g)); _erlaubt[(t.Nr, o.Nr)] = _erlaubt[(o.Nr, t.Nr)] = true; V.Vergiss();
        foreach (var x in g.Lebende) foreach (var y in b.Lebende) if (x.Karte is { } k && y.Karte is { } c && !ReferenceEquals(k, c)) { var f = g.Weg.Stellen.SelectMany(s => s.Glieder).Select(z => z.Feld).ToArray(); if (Erzaehle(k, c, f, Leiten.Erzaehlt.Alles)) KarteNeu(b); if (Erzaehle(c, k, f, Leiten.Erzaehlt.Alles)) KarteNeu(g); }
        var v = new Verbund { TeamA = t, A = g, TeamB = o, B = b, Fest = fest }; var h = t.Tour.Verlauf; (v.Stuecke, v.Gipfel, v.Vorfaelle, v.Rasten) = (h.Stuecke.Count, h.Gipfel.Count, h.Vorfaelle.Count, h.Rasten.Count);
        if (fest)
        {
            bool er = Gewicht(o, b) > Gewicht(t, g); var chef = er ? o.Sprecher(b) : t.Sprecher(g); if (b.Jetzt > g.Jetzt) t.Tour.Bleibt(g, (b.Jetzt - g.Jetzt).TotalHours);
            v.Gaeste.AddRange(b.Leute); o.Vertreter = o.Sprecher(b); Bergtour.GehtMit(b); if (_wo.Remove(b, out var alt)) Raeume(alt); t.Tour.NimmMit(g, v.Gaeste, chef);
        }
        Zusammen.Add(v);
    }
    /// <summary>Wie viel das Wort ihres Führers in der eigenen Gruppe zählt (P170).</summary>
    private double Gewicht(Team t, Berggruppe g) { var l = g.Lebende.ToArray(); var alle = l.Select(m => m.Jetzt(g.Jetzt)).ToArray(); var chef = t.Sprecher(g); int i = Array.IndexOf(l, chef); return i < 0 ? 0 : E.Stimme(alle[i], alle, Lagenart.NeueStelle, alle[i]); }

    /// <summary>Zusammen geht man bis zum nächsten Lager, zur nächsten Hütte oder bis ins Tal, oder bis sich einer weigert. Wer hilft, bleibt dabei, bis sie unten sind.</summary>
    private void PruefeVerbund(Team t, Berggruppe g, Weg weg, int stelle)
    {
        foreach (var v in Zusammen.ToArray())
        {
            if (v.A != g && v.B != g && !(v.Fest && v.TeamA == t)) continue;
            if (v.KommtUm is not null) { if (v.TeamA.Tour!.Gruppen.Any(x => x.Leute.Any(v.Gaeste.Contains))) { v.KommtUm = null; v.TeamB.Vertreter = v.TeamB.Sprecher(v.B); Bergtour.GehtMit(v.B); } else { if (v.A.Not is not { } not || v.A.Stand != Gruppenstand.Unterwegs || !not.Kommen.Any(k => v.Gaeste.Any(l => k.Wer.Contains(l.Nummer)))) Trenne(v); continue; } }
            bool platz = !v.Hilft && ReferenceEquals(weg, g.Weg) && g.Stelle > stelle && g.Stelle <= weg.Stellen.Count && weg.Stellen[g.Stelle - 1].Ort is >= 0 and var o && _g.Orte[o].Art is "huette" or "lager", vorbei = v.A.Stand != Gruppenstand.Unterwegs || !v.Fest && v.B.Stand != Gruppenstand.Unterwegs;
            if (!v.Fest) { if (!platz && !vorbei) Beiihnen(v, g); if (platz || vorbei || v.A.Abwaerts != v.B.Abwaerts || v.A.Umgekehrt != v.B.Umgekehrt || Abstand(v.A.Feld, v.B.Feld) > 2 * R.RufweiteM) Trenne(v); else AnsSeil(v); continue; }
            var bei = v.TeamA.Tour!.Gruppen.Where(x => x.Leute.Any(v.Gaeste.Contains)).ToArray(); if (platz && v.A == g || bei.Length != 1 || bei[0] != v.A || vorbei) Trenne(v);
        }
    }

    /// <summary>So oft wartete eine Seilschaft voraus auf die andere, weil ihr Führer ein Teamspieler oder treu ist.</summary>
    public int Beigeblieben { get; private set; }

    /// <summary>
    /// Teamspieler und Treue bleiben beim Schwächeren (EICHEN-F, Auftraggeber): Gehen zwei Seilschaften lose zusammen und ist ihre voraus, warten sie, bis die andere nachkommt. Alle anderen dürfen davonziehen.
    /// </summary>
    private void Beiihnen(Verbund v, Berggruppe g)
    {
        if (v.A != g && v.B != g) return; var (team, er) = v.A == g ? (v.TeamA, v.B) : (v.TeamB, v.A);
        if (g.Stand != Gruppenstand.Unterwegs || g.Stelle <= er.Stelle || er.Jetzt <= g.Jetzt || g.Abwaerts != er.Abwaerts || g.Umgekehrt != er.Umgekehrt || !g.Lebende.Any()) return;
        var chef = team.Sprecher(g); if (!chef.Lebt || !chef.Jetzt(g.Jetzt).Wesen.Hat(Wesen.Teamspieler | Wesen.Treu)) return;
        Beigeblieben++; team.Tour!.Bleibt(g, (er.Jetzt - g.Jetzt).TotalHours);
    }

    /// <summary>Fest wird es erst, wenn man zusammen am Seil geht (P170). Kommen lose verbundene Gruppen an eine Kletterstelle, an der das für einen besser ist, überlegen beide Führer noch einmal.</summary>
    private void AnsSeil(Verbund v)
    {
        var (a, b) = (v.A, v.B); if (v.Geklaert || v.TeamA.Art == Teamart.Hobby || v.TeamB.Art == Teamart.Hobby || a.Stelle != b.Stelle || a.Stelle == v.GeprueftAn || a.Stelle >= a.Weg.Stellen.Count || b.Stelle >= b.Weg.Stellen.Count || !a.Lebende.Any() || !b.Lebende.Any() || !a.Naechste.Klettern || a.Naechste.FeldVon != b.Naechste.FeldVon) return;
        v.GeprueftAn = a.Stelle; var a1 = v.TeamA.Sprecher(a); var b1 = v.TeamB.Sprecher(b); if (Lohnt(v.TeamA, a, a1, v.TeamB, b, b1) is not { } s1 || Lohnt(v.TeamB, b, b1, v.TeamA, a, a1) is not { } s2 || !s1.Seil && !s2.Seil) return;
        var (ja, jb) = E.Zusammen(a1.Jetzt(a.Jetzt), b1.Jetzt(b.Jetzt), s1.A, s2.A); if (FragtIhn(a) ? !jb : !ja || !jb) return; v.Geklaert = true;
        if (FragtIhn(a)) { v.TeamA.Tour!.Melde(a, "berg.zusammen_frage", new[] { b1.Nummer }).Mit(Andere(v.TeamB, b)); _fragen.Add(new(Teamfragenart.Zusammen, a, v.TeamB, b, true)); } else Verbinde(v.TeamA, a, v.TeamB, b, true);
    }

    private void Trenne(Verbund v)
    {
        Zusammen.Remove(v); var a = v.TeamA.Tour!; var b = v.TeamB.Tour!;
        if (v.KommtUm is not null) { if (v.A.Jetzt > v.B.Jetzt) v.B.Jetzt = v.A.Jetzt; Bergtour.RedetNeu(v.B, v.B.Abwaerts ? Lagenart.Abstieg : Lagenart.NeueStelle); v.B.Stand = Gruppenstand.Unterwegs; return; }          // sie wurden nicht mehr gebraucht und kehren zu ihrem Plan zurück
        if (v.Fest)
        {
            var nr = v.Gaeste.Select(l => l.Nummer).ToHashSet(); var h = a.Verlauf; var n = b.Verlauf; bool Meins(IEnumerable<int> l) => l.Any(nr.Contains);
            n.Stuecke.AddRange(h.Stuecke.Skip(v.Stuecke).Where(s => Meins(s.Leute))); n.Gipfel.AddRange(h.Gipfel.Skip(v.Gipfel).Where(s => Meins(s.Leute))); n.Vorfaelle.AddRange(h.Vorfaelle.Skip(v.Vorfaelle).Where(s => nr.Contains(s.Kletterer))); n.Rasten.AddRange(h.Rasten.Skip(v.Rasten).Where(s => Meins(s.Leute)));
            // Haben sie sich unterwegs geteilt oder kamen sie von einer anderen Route, geht jeder dort weiter, wo er ist, und zählt trotzdem zu seinem Team
            bool erste = true; foreach (var bei in a.Gruppen.Where(x => x.Leute.Any(v.Gaeste.Contains)).ToArray())
            {
                var meine = bei.Leute.Where(v.Gaeste.Contains).ToList(); bool selbe = erste && !v.Hilft; erste = false; var dort = selbe ? v.B : b.Neben(bei); dort.Leute.AddRange(meine); a.Entlasse(bei, meine); b.Weiter(dort, bei);
            }
            if (v.B.Stand == Gruppenstand.BeiAnderen) v.B.Stand = Gruppenstand.Unten;
        }
        if (v.A.Stand == Gruppenstand.Unterwegs && v.B.Stand == Gruppenstand.Unterwegs && !v.Hilft) { a.Melde(v.A, "berg.getrennt_weiter").Mit(Andere(v.TeamB, v.B)).Mit(("grund", "waren_zusammen")); b.Melde(v.B, "berg.getrennt_weiter").Mit(Andere(v.TeamA, v.A)).Mit(("grund", "waren_zusammen")); }
    }

    // ---- Ein anderer war zuerst oben (P180, P280) --------------------------------------------------------------------------------------------------------------------

    private void WarZuerstOben(Team t, Berggruppe g)
    {
        foreach (var o in Teams)
        {
            if (o == t || o.Ziel != t.Ziel || o.Tour is null || o.Fern || !SindKonkurrenten(t, o)) continue; bool route = o.Route == t.Route && t.Will == Zielart.AlsErster;
            foreach (var b in o.Tour.Gruppen) if (b.Stand == Gruppenstand.Unterwegs && !b.WarOben) { foreach (var l in b.Lebende) l.Ziel = Leiterregeln.ErsteVerloren(l.Ziel, l.Ziel, route, true) is var (gi, ro) ? route ? ro : gi : l.Ziel; o.Tour.Melde(b, "berg.andere_waren_zuerst").Mit(Andere(t, g)).Mit(("was", route ? "route" : "gipfel")); Bergtour.RedetNeu(b, Lagenart.NeueStelle); }
        }
    }
}
