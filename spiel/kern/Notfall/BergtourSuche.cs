using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Notfall;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Entscheiden;

// Überfällig und gesucht (P178, P170, P179), Tote mitnehmen oder liegen lassen, verschwunden (P308).
public sealed partial class Bergtour
{
    /// <summary>
    /// Wann sie zurück sein wollten, gerechnet ab dem Tag, an dem sie wirklich losgingen, und mit dem Plan, der jetzt gilt. ANNAHME: Verabredet wird der Abend des Tages, an dem sie nach ihrem Plan mit der üblichen Reserve (P68) unten sind.
    /// </summary>
    public DateTime Verabredet(Berggruppe g)
    {
        double h = g.NurHinunter ? g.PlanAb!.Stunden : g.NurHin ? g.PlanAuf!.Stunden : g.PlanAuf!.Stunden + g.PlanAb!.Stunden + RueckwegStunden(g.Ab); var los = g.LosUm ?? g.Beginn; double tage = h / Rettung!.Regeln.StundenAmTag;
        // Nächte, die sie unterwegs zum Anpassen einplanen, gehören dazu. Sonst werden sie gesucht, während sie nach Plan in der Hütte liegen (EICHEN-N Punkt 10, Kilimandscharo)
        if (!g.NurHinunter && g.Nachtplan.Count > 0) tage = Math.Max(tage, g.Nachtplan.Sum(n => n.Value) + 1 + (g.NurHin ? 0 : g.PlanAb!.Stunden / Rettung.Regeln.StundenAmTag)); tage *= 1 + Leiten.Krise.Reserve(Planer(g).Jetzt(los)); return los.Date.AddDays(Math.Ceiling(tage)).AddHours(-4);
    }

    /// <summary>Wer aus derselben Tour schon unten oder im Lager ist und suchen kann.</summary>
    private List<Mitglied> Wartende(Berggruppe g) => Gruppen.Where(x => !ReferenceEquals(x, g) && x.Stand is Gruppenstand.Unten or Gruppenstand.AmZiel).SelectMany(x => x.Lebende).Where(l => l.Koerper.Gehen.Kann == Kann.Selbst && l.Koerper.EntscheidetMit && Koerperregeln.Schlimmste(l.Koerper) < Stufe.Mittel).ToList();

    /// <summary>Ab wann sie als vermisst gelten. Wer auf sie wartet, sucht nach drei Stunden, sonst gilt ein Tag nach der Verabredung (P170, P178). Haben sie keinem etwas gesagt, hängt es daran, wer zuhause ist (RETTUNG Punkt 1).</summary>
    private DateTime VermisstAb(Berggruppe g) => Verabredet(g).AddHours(Wartende(g).Count > 0 ? E.R.VermisstNachStunden : Eingeweiht(g) ? 24 : ZuhauseIst(g) is { } z ? 24 * Rettung!.Regeln.OhneBescheidTage(z) : 24 * 365);
    /// <summary>Weiß draußen jemand, wohin sie wollten?</summary>
    private bool Eingeweiht(Berggruppe g) => g.Bescheid != false || Wartende(g).Count > 0;
    /// <summary>Wer sie als Erster vermisst, wenn sie keinem etwas gesagt haben. null heißt niemand.</summary>
    private Zuhause? ZuhauseIst(Berggruppe g) { Zuhause? z = null; if (Rettung!.WerWartet is { } wer) foreach (var l in g.Leute) if (wer(l.Nummer) is { } x && (z is null || x < z)) z = x; return z; }
    /// <summary>Wird sie überhaupt einmal jemand vermissen?</summary>
    private bool WirdVermisst(Berggruppe g) => Eingeweiht(g) || ZuhauseIst(g) is not null;
    /// <summary>Stehen sie noch dort, wo sie losgehen wollen, und warten nur?</summary>
    private static bool NochNichtLos(Berggruppe g) => g.Stelle == 0 && g.Not is null && (g.NurHinunter || !g.Abwaerts) && g.Seile.All(s => s.Lauf.Fortschritt <= 0 && s.Fehlversuche == 0);
    /// <summary>
    /// Sie sind gefunden: Kommen sie allein weiter, oder muss sie jemand holen? ANNAHME: Geholt wird nur, wer nicht mehr selbst gehen kann (EICHEN-N Punkt 10). Wem nur die Höhe zusetzt oder wer müde ist, steigt selbst ab, und wer rastet oder sich an die Höhe gewöhnt, braucht niemanden.
    /// </summary>
    private static bool MussGeholtWerden(Berggruppe g) => g.Lebende.Any(l => l.Hilflos || l.Koerper.Gehen.Kann != Kann.Selbst);

    /// <summary>Jemand sieht oder hört sie. Was er dabei erfährt, ist das Letzte, was die anderen wissen: wo sie sind und wie schlimm es um sie steht (RED5, Fund 61). Was danach geschieht, weiß draußen keiner.</summary>
    private static void Gesehen(Berggruppe g)
    {
        (g.GesehenFeld, g.GesehenUm) = (g.Feld, g.Jetzt); g.GesehenVerletzt = 0; g.GesehenOedem = false; foreach (var l in g.Leute) if (l.Lebt) { g.GesehenVerletzt = Math.Max(g.GesehenVerletzt, Verletzt(l.Koerper)); g.GesehenOedem |= Koerperregeln.HatOedem(l.Koerper); }
    }
    private void Vermissen(Berggruppe g)
    {
        var r = Rettung!; if (g.Suche is null)
        {
            if (NochNichtLos(g)) { g.LosUm = g.GesehenUm = g.Jetzt; Gesehen(g); g.GesehenFeld = -1; return; }
            if (Funkt(g) && HoertWer(g) && g.Lebende.Any(l => l.Koerper.EntscheidetMit)) Gesehen(g);          // sie melden sich, solange noch einer reden kann
            if (g.Not?.Gemeldet is not null || g.Jetzt < (g.LosUm ?? g.Beginn).AddHours(12) || !WirdVermisst(g)) return; var ab = g.VermisstStand.Gruppen == Gruppen.Count && Fern is not null ? g.VermisstStand.Ab : VermisstAb(g); if (g.Jetzt < ab) { g.VermisstStand = (Gruppen.Count, ab); return; } if (Fern is not null) { ab = VermisstAb(g); g.VermisstStand = default; if (g.Jetzt < ab) return; }
            // Mit Funk melden sie sich, solange jemand reden kann. Dann sucht sie keiner
            if ((Funkt(g) && HoertWer(g) || KannAnrufen(g)) && g.Lebende.Any(l => l.Koerper.EntscheidetMit)) return; double kommt = r.Dienst.Stufe switch { Rettungsstufe.Selten => 24, Rettungsstufe.Niemand => 0, _ => 2 };
            g.Suche = new Suche { Vermisst = ab, Naechste = ab.AddHours(kommt) }; MeldeDraussen(g, "berg.vermisst", new[] { g.Lebende.First().Nummer }, ab);
        }
        if (g.Suche.Aufgegeben is { } seit && g.Stelle >= g.Weg.Stellen.Count) { g.GlaubtenSeit = seit; g.Suche = null; return; }
        if (g.Not?.Gemeldet is not null) return; for (int i = 0; i < 40 && g.Suche.Laeuft && g.Suche.Naechste.AddHours(r.Regeln.SuchrundeStunden / 2) <= g.Jetzt; i++) Runde(g, g.Suche, g.Not?.Art == Notart.InDerSpalte);
        // Wer lebend gefunden wird und allein nicht mehr weiterkommt, wird geholt (RETTUNG Punkt 7)
        if (g.Suche.Gefunden && g.Not is null && g.Stelle < g.Weg.Stellen.Count && g.Lebende.Any() && MussGeholtWerden(g)) { var wer = g.Lebende.FirstOrDefault(l => l.Hilflos || l.Koerper.Gehen.Kann != Kann.Selbst); BeginneNot(g, wer ?? g.Lebende.First(), wer is null ? Notart.SitzenFest : Notart.Liegt); if (g.Suche.Finder.Length == 0) g.Not!.TruppDraussen = true; else g.Not!.Kommen.Add((g.Jetzt, g.Suche.Finder, 0)); }
        if (g.Suche.Gefunden && g.Not is { Gemeldet: null } n) { n.Gemeldet = g.Jetzt; n.Entschieden = false; Gesehen(g); }
    }

    /// <summary>Wen alle für tot hielten und wer trotzdem lebt. Dafür gibt es eigenen Ruhm (P318, S4b). Er kommt zurück, wenn er selbst hinunterfindet oder ihn jemand findet, gewürfelt wird das nie.</summary>
    public IEnumerable<int> TotGeglaubt => Gruppen.SelectMany(g => g.Lebende).Select(l => l.Nummer).Where(nr => Verlauf.Vorfaelle.Any(v => v.Kletterer == nr && v.Art == Vorfallart.Vermisst));

    /// <summary>Retter bringen jemanden zurück, den alle für tot hielten. Die anderen erfahren es sofort.</summary>
    private void WiederDa(Berggruppe g, IEnumerable<Mitglied> wer) { if (g.Suche?.Aufgegeben is not null) foreach (var l in wer.ToArray()) MeldeDraussen(g, "berg.todgeglaubter_zurueck", new[] { l.Nummer }, null, ("kann", l.Koerper.Gehen.Kann)); }

    /// <summary>
    /// Sie stehen wieder am Ausgangspunkt, obwohl man sie aufgegeben hatte (P192). Nach einem Todesfall machen die anderen drei Tage Pause, enge Freunde fünf, und packen zwei Tage. Kommen sie später, ist niemand mehr da.
    /// </summary>
    private void KommtWieder(Berggruppe g, DateTime seit)
    {
        g.GlaubtenSeit = null; var andere = Gruppen.Where(x => !ReferenceEquals(x, g) && x.Stand is Gruppenstand.Unten or Gruppenstand.AmZiel).SelectMany(x => x.Lebende).ToArray(); if (andere.Length == 0) return; bool eng = andere.Any(a => g.Leute.Any(l => a.Naehe(l.Nummer) == Entscheiden.Naehe.Eng));
        if (!Heimwegregeln.NochDa((g.Jetzt - seit).TotalDays, Leiten.Krise.Pause(1, eng), Rettung!.Regeln.PackenTage)) { foreach (var l in g.Lebende.ToArray()) Melde(g, "berg.leeres_lager", new[] { l.Nummer }).Mit(("tage", Math.Max(1, (int)(g.Jetzt - seit).TotalDays))); return; }
        foreach (var l in g.Lebende.ToArray()) Melde(g, "berg.noch_jemand_da", new[] { l.Nummer }).Mit(("tage", Math.Max(1, (int)(g.Jetzt - seit).TotalDays))); foreach (var l in g.Lebende.ToArray()) MeldeDraussen(g, "berg.todgeglaubter_zurueck", new[] { l.Nummer }, null, ("kann", l.Koerper.Gehen.Kann));
    }

    /// <summary>Das bekommen nur die mit, die nicht bei dieser Gruppe sind.</summary>
    private void MeldeDraussen(Berggruppe g, string kennung, int[] wer, DateTime? um = null, params (string, object?)[] mit) { var (tag, uhr) = Vorausschau.Zeit(um ?? _sucheUm ?? g.Jetzt); Verlauf.Draussen.Add(new(kennung, tag, uhr, g.Feld, wer)); Ereignisse.Add(Bergereignis.Neu(kennung, tag, uhr, g.Feld, wer, null, null, Gruppen.Where(x => !ReferenceEquals(x, g)).SelectMany(x => x.Leute).Select(l => l.Nummer).ToArray()).Mit(mit).Mit(("tage", g.Suche is { } gs ? Math.Max(1, (int)Math.Ceiling(((um ?? _sucheUm ?? g.Jetzt) - gs.Vermisst).TotalDays)) : null), ("leute", g.Leute.Count))); }

    /// <summary>
    /// Vier Stunden suchen, danach wird neu entschieden (P170). Gesucht wird bei Tag und nicht im Sturm, auf dem Weg, den sie gehen wollten. Sind alle Aussichten vorbei, suchen nur noch die Engsten.
    /// </summary>
    private void Runde(Berggruppe g, Suche s, bool unauffindbar) { _sucheUm = s.Naechste; try { Suchrunde(g, s, unauffindbar); } finally { _sucheUm = null; } }
    /// <summary>Steht bei denen, für die schon bezahlt ist: Suche und Rettung aus demselben Notfall sind ein Einsatz (5E N10).</summary>
    private const int SucheBezahlt = -1;
    private DateTime? _sucheUm;                  // was draußen geschieht, hat seine eigene Uhr
    private void Suchrunde(Berggruppe g, Suche s, bool unauffindbar)
    {
        var r = Rettung!; var wann = s.Naechste; var (hell, dunkel) = V.Hell(wann); var lage = V.Lage(g.Feld, wann); double lang = r.Regeln.SuchrundeStunden; DateTime Frueh() => V.Hell(wann.Date.AddDays(1).AddHours(1)).Von;
        if (wann < hell) { s.Naechste = hell; return; } if (wann.AddHours(lang / 2) > dunkel) { s.Naechste = Frueh(); return; }
        // Wie lange sie noch durchhalten, schätzt man nach der Tabelle und danach, was sie dabeihaben
        // Wie lange sie durchhalten, hängt an dem, was die Lebenden haben. Tote zählen nicht mit (FIX-14 E). Lebt keiner mehr, rechnen die Suchenden mit allen, sie wissen es ja nicht
        var zaehlt = g.Lebende.Any() ? g.Lebende.ToArray() : g.Leute.ToArray();
        var schutz = g.Zelt ? Schutz.Zelt : zaehlt.All(l => l.Geher.Ausstattung.Hat("biwaksack")) ? Schutz.Biwak : Schutz.Nichts; double hoehe = _g.Z[g.Feld], tageVermisst = (wann - Verabredet(g)).TotalDays, hin = g.PlanAuf!.Stunden / r.Regeln.StundenAmTag, essen = zaehlt.Max(l => l.Rationen);
        var aussicht = Leiten.Krise.Aussicht(hoehe, schutz, tageVermisst, hin, essen, 0, g.GesehenVerletzt, g.GesehenOedem); var suchen = new List<(double Orientierung, double Ueberleben, int Nummer)>(); var wetter = Vorausschau.Grob(lage); if (wetter is Bergwetter.Sturm or Bergwetter.Gewitter) { if (aussicht == HilfeAussicht.Keine) Aus(); else s.Naechste = wann.AddHours(lang); return; }
        if (r.Dienst.Stufe != Rettungsstufe.Niemand && aussicht != HilfeAussicht.Keine) suchen.Add((r.Regeln.LeiterPunkte[0] / 10.0, r.Regeln.LeiterPunkte[0] / 10.0, 0));
        // Wer von der eigenen Tour oder aus den Lagern geht (P178): nie einer allein, ohne Aussicht nur die Engsten
        var da = Wartende(g).Where(l => !(l.Spieler && Spielweise != Spielweise.Ueberspringen)).Concat(r.Andere.SelectMany(a => a.Helfer(this, g, wann)).SelectMany(h => h.Leute)).Distinct().ToList();
        if (da.Count >= 2 && Hinauf(g, null) is { } weg)
        {
            var leute = da.Select(l => l.Jetzt(wann)).ToArray(); Entscheiden.Naehe Nah(Person p) { var l = da.First(x => x.Nummer == p.Nummer); return g.Leute.Max(x => l.Naehe(x.Nummer)); }
            var trupp = Leiten.Krise.Suchtrupp(leute, Nah, Zielgewicht.Normal, leute.Select(p => E.Gefahr(p, Moeglich(weg, g, p))).Average(), aussicht); foreach (var p in trupp) { var l = da.First(x => x.Nummer == p.Nummer); suchen.Add((l.Koerper.Koennen(Faehigkeit.Orientierung), l.Koerper.Koennen(Faehigkeit.Ueberleben), l.Nummer)); }
        }
        s.Finder = Array.Empty<int>(); if (suchen.Count == 0) { if (aussicht == HilfeAussicht.Keine || tageVermisst > 14) Aus(); else s.Naechste = Frueh(); return; }
        var bester = suchen.MaxBy(x => 4.5 * x.Orientierung + 2.5 * x.Ueberleben); int wen = g.Leute[0].Nummer; if (s.Runden++ == 0) { if (bester.Nummer > 0) MeldeDraussen(g, "berg.suche", new[] { bester.Nummer, wen }, null, ("sucher", suchen.Count)); else Sage("notfall.rettung_sucht", g, wen); }
        // Jede Runde beginnt mit dem Fernglas (P178): Steht kein Grat im Weg, sieht man sie vom Ausgangspunkt aus bis 5 km weit (P303)
        bool gesehen = !unauffindbar && !lage.SchlechteSicht && _welt.Sicht.Entfernung(_welt.Sicht.AugenAuf(Verlauf.Ausgangspunkt), g.Feld) is >= 0 and var weit && weit <= _welt.Regeln.SichtHoechstensM;
        var (bekannt, felder) = WoSuchen(g, wann); if (s.Runden == 1) Verlauf.Draussen.Add(new("wo:" + bekannt, DateOnly.FromDateTime(wann), wann.TimeOfDay.TotalHours + .01, g.GesehenFeld, new[] { wen })); double chance = unauffindbar ? 0 : r.Regeln.Findet(_welt.Regeln, bester.Orientierung, bester.Ueberleben, _welt.Regeln.VermisstOrt(bekannt), lang, wetter, felder);
        if (gesehen || _w.Random() < chance)
        {
            _sucheUm = wann.AddHours(lang / 2); s.Gefunden = true; if (bester.Nummer > 0) s.Finder = suchen.Where(x => x.Nummer > 0).Select(x => x.Nummer).ToArray(); bool lebt = g.Lebende.Any(); int wer = (g.Lebende.FirstOrDefault() ?? g.Leute[0]).Nummer; if (bester.Nummer > 0) MeldeDraussen(g, lebt ? "berg.gefunden_lebend" : "berg.gefunden_tot", new[] { bester.Nummer, wer }, null, ("womit", gesehen ? "fernglas" : "gesucht"), ("kann", lebt ? g.Leute.First(l => l.Nummer == wer).Koerper.Gehen.Kann : null), ("ursache", lebt ? null : g.Leute.First(l => l.Nummer == wer).Koerper.Ursache)); else Sage(lebt ? "notfall.rettung_findet_lebend" : "notfall.rettung_findet_tot", g, wer);
            // Haben sie nur gesucht und muss niemand geholt werden, kostet das trotzdem einen Einsatz (P151)
            if (r.Dienst.Stufe != Rettungsstufe.Niemand && bester.Nummer == 0 && (g.Not is null || !lebt)) { var (tag, _) = Vorausschau.Zeit(wann); if (!g.UmsonstGerufen.Contains(SucheBezahlt)) { g.UmsonstGerufen.Add(SucheBezahlt); r.Bezahlt?.Invoke(new(tag, r.Dienst.Region, r.Dienst.Stufe, 0, r.Dienst.Kosten(0), g.Leute.Select(l => l.Nummer).ToArray(), lebt, 0)); } }
            return;
        }
        if (s.Runden % r.Regeln.RundenAmTag == 0) MeldeDraussen(g, "berg.suche_nichts", new[] { wen }, null, ("sucher", suchen.Count), ("wieder", true)); s.Naechste = s.Runden % r.Regeln.RundenAmTag == 0 ? Frueh() : wann.AddHours(lang);

        void Aus()
        {
            s.Aufgegeben = wann; if (s.Runden > 0) MeldeDraussen(g, "berg.suche_aufgegeben", new[] { g.Leute[0].Nummer }); else Sage("notfall.fuer_tot_gehalten", g, g.Leute[0].Nummer); var (tag, uhr) = Vorausschau.Zeit(wann); foreach (var l in g.Leute) if (Verlauf.Vorfaelle.All(v => v.Kletterer != l.Nummer || v.Art != Vorfallart.Vermisst)) Verlauf.Vorfaelle.Add(new Tourvorfall(l.Nummer, Vorfallart.Vermisst, g.GesehenFeld < 0 ? Verlauf.Ausgangspunkt : g.GesehenFeld, tag, uhr));
            // Sobald ihn alle aufgeben, trauern sie wie um einen Toten (P308)
            foreach (var x in Gruppen) if (!ReferenceEquals(x, g)) foreach (var l in x.Lebende) foreach (var t in g.Leute) Gemuet.Erlebt(l.Koerper, l.Gemuet, l.Wesen, Erlebnis.TodGehoert, wann, _w, naehe: l.Naehe(t.Nummer), sicher: true);
            if (r.Dienst.Stufe != Rettungsstufe.Niemand && s.Runden > 0 && g.UmsonstGerufen.Count == 0) r.Bezahlt?.Invoke(new(tag, r.Dienst.Region, r.Dienst.Stufe, 0, r.Dienst.Kosten(0), g.Leute.Select(l => l.Nummer).ToArray(), false, 0));
        }
    }

    /// <summary>
    /// Was man über die Vermissten weiß und auf wie vielen Feldern sie dann sein können (P179), wie in <see cref="Wegsuche.WoSuchen"/>. Hat sie jemand heute noch gesehen, sucht man genau dort. Sonst kennt man ihren Plan und die letzte Meldung.
    /// Sind sie vom angesagten Weg abgewichen oder haben sie sich verirrt, bleibt nur die Richtung, und mit jedem Tag wird der Umkreis größer. ANNAHME: Ein kleiner Umweg zählt nicht, solange man sie vom angesagten Weg aus rufen hört. Heute heißt in den letzten 24 Stunden. Haben sie keinem etwas gesagt, kennt man höchstens die Richtung.
    /// </summary>
    private (string Bekannt, double Felder) WoSuchen(Berggruppe g, DateTime wann)
    {
        if (g.GesehenFeld >= 0 && (wann - g.GesehenUm).TotalHours <= 24) return ("gesehen_heute", 1);
        var linie = (g.Angesagt ?? g.Linie).ToList(); if (!g.Verirrt && Eingeweiht(g) && (g.Angesagt is null || linie.Any(f => Meter(f, g.Feld) <= Rettung!.Regeln.RufweiteM)))
        {
            return ("plan_bekannt", linie.Count - Math.Max(0, linie.IndexOf(g.GesehenFeld)));
        }
        int von = g.GesehenFeld >= 0 ? g.GesehenFeld : Verlauf.Ausgangspunkt, n = 0; double r = _welt.Regeln.SucheUmkreisMJeTag * Math.Max(1, wann.Date.Subtract(g.GesehenUm.Date).TotalDays); for (int f = 0; f < _g.N; f++) if (Meter(von, f) <= r) n++; return ("nur_richtung", n);
    }

    // ---- Tote -------------------------------------------------------------------------------------------------------------------------------------------------

    /// <summary>
    /// Bringen sie ihren Toten hinunter? ANNAHME, das Konzept regelt es nicht: nur wenn genug da sind, alle mitmachen und es für niemanden gefährlicher ist als eine normale Tour, und nicht über 7.000 m. Sonst bleibt er liegen.
    /// </summary>
    private void BringenSieDenToten(Berggruppe g, List<Mitglied> leute)
    {
        if (g.Not is not null || leute.Count < 3) return; var tot = g.Leute.LastOrDefault(l => !l.Lebt && !g.Geborgen.Contains(l.Nummer)); if (tot is null || Verschollenregeln.Begraben(tot.Koerper.Ursache) || _g.Z[g.Feld] > Rettung!.Regeln.ToterHoechstensM) return;
        var b = Hinunter(g, new[] { tot }, false, false); if (!b.Geht || leute.Count(l => l.Koerper.Gehen.Kann == Kann.Selbst) < b.Helfer || leute.Any(l => l.Koerper.Gehen.Kann != Kann.Selbst || l.Koerper.WillSofortHinunter)) return; var (weg, an) = Hinab(g);
        foreach (var l in leute) { var p = l.Jetzt(g.Jetzt); if (V.Stueck(new[] { l }, weg, an, Technik.Gesichert, g.Jetzt, true, g.Zelt) is not { } x || E.Gefahr(p, new Moeglichkeit(Was.Umkehren) { ZumZiel = false, Chance = 1 - (1 - x.Schlimm[0]) * (1 - x.Draussen), Summe = x.Summe[0], Wetter = x.Wetter, Rueckweg = Math.Min(9, l.Koerper.Energie / Math.Max(.01, 2 * x.Energie[0])) }) > E.Grenze(p, new Zielumstand(Zielgewicht.Normal))) return; }
        g.Not = new Notlage { Wer = tot.Nummer, Art = Notart.Toter, Seit = g.Jetzt, Wieder = g.Jetzt, Unterwegs = true, Entschieden = true }; Sage("notfall.toter_mitgenommen", g, tot.Nummer);
    }

    /// <summary>Sie kommen an jemandem vorbei, der hier liegt und den bisher keiner gefunden hat (P308).</summary>
    private void Findet(Berggruppe g, Stelle st)
    {
        var f = new int[st.Glieder.Length]; for (int i = 0; i < f.Length; i++) f[i] = st.Glieder[i].Feld;
        foreach (var t in Rettung!.Vorbei!(g, f)) if (g.Lebende.FirstOrDefault() is { } wer) { if (DateOnly.FromDateTime(g.Jetzt).DayNumber - t.Tag.DayNumber >= 365) Melde(g, "berg.toter_gefunden", feld: t.Feld).Mit(("jahre", (DateOnly.FromDateTime(g.Jetzt).DayNumber - t.Tag.DayNumber) / 365), ("um_wen", t.Nummer)); else Melde(g, "berg.gefunden_tot", new[] { wer.Nummer, t.Nummer }, feld: t.Feld).Mit(("womit", "zufall"), ("tage", DateOnly.FromDateTime(g.Jetzt).DayNumber - t.Tag.DayNumber)); }
    }

    private bool _toteGeklaert;
    /// <summary>
    /// Die Tour ist zu Ende. Von wem weiß man, was ihm passiert ist? Wen niemand sterben sah, nach dem wird gesucht, und findet ihn keiner, gilt er als verschwunden (P308).
    /// </summary>
    private void KlaereTote()
    {
        if (_toteGeklaert) return; _toteGeklaert = true; var r = Rettung!;
        foreach (var g in Gruppen)
        {
            if (g.Versteckt || Vermisste.Count > 0 && g.Leute.All(l => Vermisste.Contains(l.Nummer))) continue; var tote = g.Leute.Where(l => !l.Lebt).ToArray(); if (tote.Length == 0) continue; bool Unten(Mitglied m) => Verschollenregeln.Begraben(m.Koerper.Ursache) || g.Not is { Art: Notart.InDerSpalte } s && (s.Wer == m.Nummer || s.AuchDrin.Contains(m.Nummer)); bool gesehen = g.Lebende.Any() || g.Not?.Gemeldet is not null || g.Not is { } n && n.Boten.Any(b => Gruppen[b].Lebende.Any());
            foreach (var m in tote)
            {
                var v = Verlauf.Vorfaelle.FirstOrDefault(x => x.Kletterer == m.Nummer && x.Art == Vorfallart.Tot); int feld = v?.Feld ?? g.Feld; var tag = v?.Tag ?? DateOnly.FromDateTime(g.Jetzt); bool weg = Unten(m), bekannt = gesehen || g.Suche is { Gefunden: true } && !weg;
                if (!bekannt && g.Suche?.Aufgegeben is null && WirdVermisst(g))
                {
                    // Die anderen warten, dann suchen sie. Zeit am Berg vergeht dabei keine mehr, denn es ist niemand mehr unterwegs
                    if (g.Suche is null) { var ab = VermisstAb(g); if (ab < g.Jetzt) ab = g.Jetzt; g.Suche = new Suche { Vermisst = ab, Naechste = ab.AddHours(2) }; MeldeDraussen(g, "berg.vermisst", new[] { m.Nummer }, ab); }
                    for (int i = 0; i < 400 && g.Suche.Laeuft; i++) Runde(g, g.Suche, tote.All(Unten)); bekannt = g.Suche.Gefunden && !weg;
                }
                bool geborgen = g.Geborgen.Contains(m.Nummer) || bekannt && !weg && Holen(feld); double hoch = _g.Z[Verlauf.Ausgangspunkt], ganz = hoch; int zuletzt = g.GesehenFeld < 0 ? Verlauf.Ausgangspunkt : g.GesehenFeld; var um = g.GesehenUm; hoch = Math.Max(hoch, _g.Z[zuletzt]);
                foreach (var s in Verlauf.Stuecke) if (s.Leute.Contains(m.Nummer)) { ganz = Math.Max(ganz, s.HoechsterPunkt); if (s.Tag.ToDateTime(TimeOnly.MinValue).AddHours(s.Uhr) <= um) hoch = Math.Max(hoch, s.HoechsterPunkt); } if (gesehen) (hoch, zuletzt, um) = (ganz, feld, tag.ToDateTime(TimeOnly.MinValue));
                if (!bekannt) Sage("notfall.verschwunden", g, m.Nummer); else if (geborgen && !g.Geborgen.Contains(m.Nummer)) Sage("notfall.toter_geholt", g, m.Nummer);
                r.Bleibt?.Invoke(new ToterAmBerg { Nummer = m.Nummer, Gegend = _g.Ordner, Linie = g.Weg.Stellen[Math.Min(g.Stelle, g.Weg.Stellen.Count - 1)].Linie, Feld = feld, Tag = tag, Ursache = m.Koerper.Ursache, BegrabenBis = weg ? r.Regeln.Verschollen.FreiAb(tag.Year, _w) : null, AufRoute = _w.Random() < r.Regeln.Verschollen.LiegtAufRoute(m.Koerper.Ursache), Bekannt = bekannt || weg && gesehen, Geborgen = geborgen, ZuletztFeld = zuletzt, ZuletztTag = DateOnly.FromDateTime(um), HoechsterGesehenM = hoch, HoechsterWirklichM = ganz, WarOben = g.WarOben, GefundenAm = bekannt && !gesehen ? DateOnly.FromDateTime(g.Suche!.Naechste) : null, WieWeitGeklaert = gesehen || g.Suche is { Gefunden: true } && _w.Random() < r.Regeln.Verschollen.WieWeit });
            }
        }
        // ANNAHME: Wo eine Bergrettung oder ein schneller Hubschrauber da ist, holt sie auch die Toten, die man erreicht
        bool Holen(int feld) => r.Dienst.Stufe is Rettungsstufe.Schnell or Rettungsstufe.Bergrettung && KannHolen(feld) || r.Dienst.Stufe == Rettungsstufe.Bergrettung && _g.Steil[feld] < 35;
    }
}
