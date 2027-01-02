using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Entscheiden;

/// <summary>
/// Wer höher als rund 4.000 m will und das nicht an einem Tag schafft, schläft unterwegs auf Hütten und Zeltplätzen, immer etwas höher, und geht bei Kopfweh nicht weiter (EICHEN-C). Die Plätze legen sie beim Losgehen fest.
/// Wird der Spieler gefragt, entscheidet er das selbst.
/// </summary>
public sealed partial class Bergtour
{
    // ANNAHMEN: So hoch, dass man sich anpassen muss. So lange Tage bis zum Gipfel und zurück gehen ohne Nacht davor, so lange geht man an einem Tag zum nächsten Platz, so viele Ruhetage und Nächte gönnt man sich höchstens
    internal const double AnpassenAb = 4000; private const double HochAb = AnpassenAb, OhneNachtBis = 12, GipfeltagBis = 15, TagBis = 9; private const double NachtKg = 6; private const int RuhetageBis = 2, NaechteBis = 9, HinunterBis = 2;

    /// <summary>Legt fest, vor welchen Stellen sie schlafen. Leer heißt, sie gehen wie bisher.</summary>
    private void PlaneNaechte(Berggruppe g)
    {
        foreach (int i in g.Nachtplan.Keys.Where(i => i >= g.Stelle).ToArray()) g.Nachtplan.Remove(i); if (g.Abwaerts || g.NurHin || g.NurHinunter || Verlauf.Expedition || g.SeiltAb) return; var st = g.Auf.Stellen; double ziel = _g.Z[st[^1].FeldBis]; if (ziel < HochAb) return;
        var auf = g.PlanAuf!.StundenAb; var ab = g.PlanAb!; bool AnHuette(int feld) { foreach (int o in _g.OrteAmFeld(feld)) if (_g.Orte[o].Art == "huette") return true; return false; }
        // Wer an einer Hütte losgeht, hat dort schon geschlafen
        if (Vorsichtig(auf[0] + ab.Stunden) <= (AnHuette(st[0].FeldVon) ? GipfeltagBis : OhneNachtBis)) return; var leute = g.Lebende.ToArray(); var gut = V.GuteZeit(g.LosAb, ziel).Date.AddHours(17);
        // Plätze, an denen sie gut schlafen, und wie weit es vom Gipfel zurück dorthin ist
        var plaetze = new List<int>(); for (int i = 1; i < st.Count; i++) if (V.SichererPlatz(leute, st[i].FeldVon, g.Zelt, gut)) plaetze.Add(i); if (plaetze.Count == 0) return;
        double Zurueck(int i) => VomGipfelBis(g, i);
        // Reicht der nächste Tag von einer Hütte aus für Gipfel und Rückweg, schlafen sie dort und nicht im Zelt weiter oben
        bool Reicht(int i) => Vorsichtig(auf[i] + Zurueck(i)) <= GipfeltagBis; bool Huette(int i) => AnHuette(st[i].FeldVon);
        var stand = leute.Select(l => (A: l.Koerper.Anpassung, K: l.Koerper.Hoehenkrankheit)).ToArray(); (double A, double K)[] Nacht(double z) => leute.Select((l, i) => _k.NachNacht(l.Koerper, stand[i].A, stand[i].K, z)).ToArray();
        // Unter Steinschlag zeltet niemand, wenn es kurz darunter sicher ist. Vorher zählte nur, wie hoch sie kommen (EICHEN-Q, Rainier)
        var drohtNachts = new Dictionary<int, double>(); double Droht(int i) => drohtNachts.TryGetValue(i, out double d) ? d : drohtNachts[i] = V.Bleiben(leute, st[i].FeldVon, gut, 9).Max();
        int start = g.Stelle, hier = start, ruhe = 0, nacht = 0; bool erste = true;
        while (nacht < NaechteBis && (hier == 0 && start == 0 || Vorsichtig(auf[hier] + Zurueck(hier)) > GipfeltagBis))
        {
            int wahl = -1, notfalls = -1; foreach (int i in plaetze) if (i > hier && _g.Z[st[i].FeldVon] > (hier == 0 ? 0 : _g.Z[st[hier].FeldVon] + 100) && auf[hier] - auf[i] <= TagBis) { if (notfalls < 0) notfalls = i; if (Nacht(_g.Z[st[i].FeldVon]).Max(x => x.K) < _k.KopfwehAb && (wahl < 0 || Droht(i) <= Math.Max(Droht(wahl), E.R.UntenHingenommen)) && !(wahl >= 0 && Huette(wahl) && !Huette(i) && Reicht(wahl))) wahl = i; if (wahl == i && Huette(i) && Reicht(i)) break; }
            if (wahl < 0 && !erste && ruhe < RuhetageBis && Nacht(_g.Z[st[hier].FeldVon]).Max(x => x.K) <= stand.Max(x => x.K)) { ruhe++; nacht++; stand = Nacht(_g.Z[st[hier].FeldVon]); g.Nachtplan[hier]++; continue; }
            if (wahl < 0) wahl = notfalls; if (wahl < 0) break; stand = Nacht(_g.Z[st[wahl].FeldVon]); hier = wahl; erste = false; g.Nachtplan[wahl] = 1; nacht++;
        }
        // Auf mehreren Tagen Hütte und Zelt hat jeder genug zu essen dabei oder kauft es dort
        if (start == 0 && g.Nachtplan.Count > 0) foreach (var l in leute) { l.Rationen = Math.Max(l.Rationen, nacht + 2 + HinunterBis); /* Wer an einer Hütte losgeht, hätte für einen Tag leichtes Gepäck. Plant er eine Nacht am Berg ein, schleppt er Schlafsack, Biwakzeug und Kocher zusätzlich. Ohne Hütte am Anfang gehören die ohnehin dazu (EICHEN-I Punkt 5, ANNAHME) */ if (AnHuette(st[0].FeldVon)) l.Geher.LastKg += NachtKg; }
    }

    /// <summary>Für die Packliste: So viele Tage Essen hätte eine Gruppe dabei, die selbst entscheidet, wenn sie sich hoch oben anpassen muss. 0, wenn sie das auf dieser Route nicht muss.</summary>
    internal double Esstage(Berggruppe g)
    {
        double hoch = 0; foreach (var s in g.Auf.Stellen) hoch = Math.Max(hoch, _g.Z[s.FeldBis]); if (hoch < HochAb) return 0; Plane(g, V.GuteZeit(g.Beginn, hoch)); foreach (var l in g.Leute) l.Rationen = 0; PlaneNaechte(g); return g.Leute.Max(l => l.Rationen);
    }

    /// <summary>Für die Seiten vor der Tour: So viele Nächte bis zum Ziel rechnet die Gruppe, genauso gerechnet wie später am Berg (FIX-13, Fund 75).</summary>
    internal int Naechteplan(Berggruppe g)
    {
        g.Jetzt = g.LosAb; double hoch = 0; foreach (var s in g.Auf.Stellen) hoch = Math.Max(hoch, _g.Z[s.FeldBis]); Plane(g, V.GuteZeit(g.Beginn, hoch)); PlaneNaechte(g); if (g.PlanAuf is not { } p || g.Lebende.ToList() is not { Count: > 0 } leute) return 0;
        return BisZumZiel(g, leute, leute.Select(l => l.Koerper.Energie).ToArray(), leute.Select(l => p.Energie(l.Nummer, 0, g.Auf.Stellen.Count)).ToArray(), p.Stunden, g.Auf, 0, p).Naechte;
    }

    /// <summary>So viele Stunden sind es vom Gipfel zurück auf die Höhe dieser Stelle.</summary>
    private double VomGipfelBis(Berggruppe g, int stelle) { var ab = g.PlanAb!; double z = _g.Z[g.Auf.Stellen[stelle].FeldVon]; for (int k = 0; k < g.Ab.Stellen.Count; k++) if (_g.Z[g.Ab.Stellen[k].FeldVon] <= z + 30) return ab.Stunden - ab.StundenAb[k]; return ab.Stunden; }

    /// <summary>
    /// Sind sie vormittags schon an dem Platz, an dem sie schlafen wollten, gehen sie weiter, wenn sie es bei Tag bis zum nächsten Platz schaffen und dort niemand Kopfweh bekommt, oder bis zum Gipfel und zurück bis hierher (FIX-13, Fund 52).
    /// </summary>
    private bool FruehGenug(Berggruppe g, List<Mitglied> leute)
    {
        if (g.Jetzt.Hour is < 5 or >= 12 || leute.Any(l => l.Lebt && l.Koerper.Hoehenkrankheit >= _k.KopfwehAb)) return false; var (_, dunkel) = V.Hell(g.Jetzt); var auf = g.PlanAuf!.StundenAb;
        int naechster = g.Nachtplan.Where(n => n.Key > g.Stelle && n.Value > 0).Select(n => n.Key).DefaultIfEmpty(-1).First(); double weit = naechster < 0 ? auf[g.Stelle] + VomGipfelBis(g, g.Stelle) : auf[g.Stelle] - auf[naechster]; if (g.Jetzt.AddHours(Vorsichtig(weit)) > dunkel) return false;
        // Zum Gipfel bricht man früh auf, weil der Hang danach weich wird und Steine kommen. Jetzt gehen sie nur, wenn es um diese Uhrzeit nicht gefährlicher ist als früh am Morgen
        if (naechster < 0) { var da = leute.Where(l => l.Lebt).ToArray(); double Um(DateTime wann) => V.Ganz(da, g.Auf, g.Stelle, wann, false, g.Nachziehen, g.Neuland).Schlimm.Max(); return Um(g.Jetzt) <= Um(g.Jetzt.Date.AddHours(FruehLos(auf[g.Stelle]))); }
        return leute.Where(l => l.Lebt).All(l => _k.NachNacht(l.Koerper, l.Koerper.Anpassung, l.Koerper.Hoehenkrankheit, _g.Z[g.Auf.Stellen[naechster].FeldVon]).Krank < _k.KopfwehAb);
    }

    /// <summary>Um diese Uhr brechen sie zum Gipfel auf, damit sie gegen Mittag oben sind.</summary>
    private static double FruehLos(double hinauf) => Math.Clamp(12 - 1.2 * hinauf, 0, 6);

    /// <summary>Mit Kopfweh gehen sie zum letzten Schlafplatz hinunter, schlafen dort und versuchen es danach noch einmal. ANNAHME: höchstens zweimal, der Weg ist derselbe, den sie gerade kamen.</summary>
    private bool SteigtAbZumSchlafen(Berggruppe g, List<Mitglied> leute)
    {
        var st = g.Auf.Stellen; double z = _g.Z[g.Feld]; int unten = -1; for (int i = g.Stelle - 1; i > 0; i--) if (_g.Z[st[i].FeldVon] <= z - 300 && V.SichererPlatz(leute, st[i].FeldVon, g.Zelt, g.Jetzt.Date.AddHours(17))) { unten = i; break; } if (unten < 0) return false;
        double z2 = _g.Z[st[unten].FeldVon], h = Math.Max(.5, (g.PlanAuf!.StundenAb[unten] - g.PlanAuf.StundenAb[g.Stelle]) * .6); var (tag, uhr) = Vorausschau.Zeit(g.Jetzt); var luft = Um(st[unten].FeldVon, g.Jetzt);
        foreach (var l in leute.Where(l => l.Lebt)) _k.Bewege(l.Koerper, new Bewegung.Stueck { Kletterer = l.Nummer, Tag = tag, Uhr = uhr, Stunden = h, FeldVon = g.Feld, FeldBis = st[unten].FeldVon, HoeheVon = z, HoeheBis = z2, Art = Bewegung.Stueckart.Gehen, FertigeSpur = true, LastAnteil = .3 }, luft, _w, Meldungen);
        g.Stelle = unten; g.Seile.Clear(); g.GefragtAn = -1; Vor(g, h); Melde(g, "berg.lager_erreicht", null, new object[] { OrtAn(g.Feld), Uhr(g) }); PlaneNaechte(g); g.Nachtplan[unten] = 1; return true;
    }

    /// <summary>Hier wollten sie schlafen. Dann bleiben sie bis zum Aufbruch am nächsten Morgen, vor dem Gipfel auch nur bis in die Nacht.</summary>
    /// <returns>Wahr, wenn sie geblieben oder umgekehrt sind.</returns>
    private bool SchlaeftHoch(Berggruppe g, List<Mitglied> leute)
    {
        if (g.Nachtplan.Count == 0 || g.Abwaerts || g.Verirrt || Regie is not null || FragtSpieler(leute) || !g.Nachtplan.TryGetValue(g.Stelle, out int naechte)) return false; double Krank() => leute.Where(l => l.Lebt).Max(l => l.Koerper.Hoehenkrankheit);
        if (naechte > 0 && FruehGenug(g, leute)) { g.Nachtplan.Remove(g.Stelle); SetzeUmkehrzeit(g); return false; }
        if (naechte <= 0)
        {
            // Ausgeschlafen. Wem der Kopf noch weh tut, der geht nicht höher: wird es hier in einer Nacht besser, warten sie die ab, sonst geht es gleich hinunter
            if (Krank() < _k.KopfwehAb) { g.Nachtplan.Remove(g.Stelle); return false; }
            double hierBesser = leute.Where(l => l.Lebt).Max(l => _k.NachNacht(l.Koerper, l.Koerper.Anpassung, l.Koerper.Hoehenkrankheit, _g.Z[g.Feld]).Krank); double essen = leute.Min(l => l.Rationen);
            if (naechte < 0 || hierBesser >= _k.KopfwehAb) { if (SchicktKrankeHinunter(g, leute)) return true; if (essen < 3 || Krank() >= _k.UebelAb || ++g.Hinuntergegangen > HinunterBis || !SteigtAbZumSchlafen(g, leute)) { g.Nachtplan.Clear(); KehreUm(g, essen < 3 ? "vorrat" : "krank"); } return true; }
            g.Nachtplan[g.Stelle] = -1;
        }
        else g.Nachtplan[g.Stelle] = naechte - 1;
        bool letzte = g.Nachtplan.Keys.All(i => i <= g.Stelle) && g.Nachtplan[g.Stelle] <= 0; double hinauf = g.PlanAuf!.StundenAb[g.Stelle]; double los = letzte ? FruehLos(hinauf) : 6;
        var bis = g.Jetzt.Date.AddHours(los); while ((bis - g.Jetzt).TotalHours < 5) bis = bis.AddDays(1);
        Melde(g, "berg.biwak", null, new object[] { OrtAn(g.Feld) }); Ruhe(g, (bis - g.Jetzt).TotalHours, true); g.NeuEntscheiden = false; g.GefragtAn = -1; if (g.Lebende.Any()) SetzeUmkehrzeit(g); return true;
    }

    /// <summary>
    /// Drei Dinge, bei denen keiner mehr zum Gipfel weitergeht, solange der Rückweg kürzer ist als der Weg darüber (EICHEN-C): Einer von ihnen ist tot, einer hat Lungenentzündung, oder Essen und Brennstoff reichen nicht mehr für Gipfel und Rückweg.
    /// ANNAHME: unter einem Tag Vorrat, oder sie essen schon halbe Rationen und auch die reichen nicht, und es sind noch mehr als zehn Stunden. Wird der Spieler gefragt, entscheidet er das selbst, mit dem Rat umzukehren.
    /// </summary>
    private bool Aus(Berggruppe g, List<Mitglied> leute)
    {
        if (g.Abwaerts || g.NurHin || g.Verirrt || Verlauf.Expedition || g.Stelle == 0 || g.PlanAb is not { } ab || g.PlanAuf is not { } auf || g.PlanZurueck is not { } zurueck) return false;
        double rest = auf.StundenAb[g.Stelle] + ab.Stunden; if (zurueck.StundenAb[g.Auf.Stellen.Count - g.Stelle] >= rest) return false;
        return g.Leute.Any(l => !l.Lebt || l.Koerper.Leiden.Any(x => x.Art == Zustandsart.Lungenentzuendung)) || rest > 10 && leute.Min(l => l.Rationen) is var essen && (essen < 1 || g.HalbeRationen && essen * 2 < rest / 10);
    }

    /// <summary>
    /// Durch die Nacht klettert man nicht, wenn man hier schlafen kann, auf einem Absatz oder im Portaledge. Weiter geht es, wenn es hell wird (EICHEN-C). Nach dem ersten Tag sehen sie auch, ob der Plan aufgeht: Haben sie nicht einmal die Hälfte von dem geschafft, was sie wollten, kehren viele um.
    /// </summary>
    private bool SchlaeftImFels(Berggruppe g, List<Mitglied> leute)
    {
        if (g.Abwaerts || g.NurHin || g.Verirrt || Verlauf.Expedition || g.Stelle >= g.Weg.Stellen.Count || Regie is not null || FragtSpieler(leute)) return false; var st = g.Weg.Stellen[g.Stelle]; if (!st.Klettern || !V.Lage(g.Feld, g.Jetzt).Dunkel) return false;
        var rast = Verlauf.Rasten.LastOrDefault(r => leute.Any(l => r.Leute.Contains(l.Nummer))); var wach = rast is null ? g.LosAb : rast.Bis.ToDateTime(TimeOnly.MinValue).AddHours(rast.BisUhr); if ((g.Jetzt - wach).TotalHours < E.R.ImFels.WachBis || g.PlanAuf!.StundenAb[g.Stelle] < E.R.ImFels.FertigIn || g.PlanAuf.Stunden < E.R.ImFels.WachBis) return false;      // Touren, die an einem Tag gehen, kehren zur Umkehrzeit um
       
        if (g.PlanAuf.Stunden <= E.R.ImFels.EinZugBis && leute.All(l => l.Koerper.Koennen(Faehigkeit.Ausdauer) >= E.R.ImFels.OhneSchlafAb)) return false; if (!V.KannSchlafen(leute, g.Feld, g.Zelt, g.Jetzt)) return false;
        if (rast is null && !g.Neuland)
        {
            // Was sie wollten, haben sie zu Hause geschätzt, mit dem Irrtum aus P68. Wer große Wände nicht kennt, hat die Zeit für die Säcke nicht mitgerechnet
            var w = E.R.ImFels; var fuehrt = Planer(g); bool kennt = !g.Nachziehen || leute.Max(l => l.Koerper.Koennen(Faehigkeit.Fels)) >= w.KenntAb;
            double geschafft = g.PlanAuf.StundenAb[0] - g.PlanAuf.StundenAb[g.Stelle], wollten = Math.Min(g.PlanAuf.Stunden, (g.Jetzt - g.LosAb).TotalHours) * (kennt ? 1 : w.NachziehenMal); if (Rettung is not null) wollten = Rettung.Regeln.Schaetzt(wollten, leute.Max(l => l.Koerper.Koennen(Faehigkeit.Ueberleben)), _w.Uniform(-1, 1));
            double chance = Math.Clamp((w.Genug - geschafft / Math.Max(.1, wollten)) / (w.Genug - w.WenigerAls), 0, 1);
            if (_w.Random() < chance && fuehrt.Ziel < Zielgewicht.Traum && !fuehrt.Wesen.Hat(Wesen.Stur)) { KehreUm(g, "zu_langsam"); return true; }
        }
        var (hell, _) = V.Hell(g.Jetzt.Hour >= 12 ? g.Jetzt.AddDays(1) : g.Jetzt); if (hell <= g.Jetzt) return false;
        Melde(g, _g.Steil[g.Feld] >= 60 && _g.Lager[g.Feld] < 1 ? "berg.biwak_im_seil" : "berg.biwak", null, _g.Steil[g.Feld] >= 60 && _g.Lager[g.Feld] < 1 ? null : new object[] { OrtAn(g.Feld) }); Ruhe(g, Math.Max(1, (hell - g.Jetzt).TotalHours), true); g.GefragtAn = -1; if (g.Lebende.Any()) SetzeUmkehrzeit(g); return true;
    }

    /// <summary>
    /// In einer Wand, in der man schläft, gilt keine Umkehrzeit, solange alle Schlafzeug und Essen für die Nacht dabeihaben und das Wetter hält (EICHEN-D). Fehlt eines davon, gilt sie wie sonst.
    /// ANNAHME: Schlafzeug ist Schlafsack oder Biwaksack, Essen mindestens ein Tagesvorrat. Das Wetter hält, wenn es jetzt nicht schneit, stürmt oder gewittert und die Vorhersage für morgen gut ist.
    /// </summary>
    private bool DarfDraussenBleiben(Berggruppe g, List<Mitglied> leute)
    {
        var w = E.R.ImFels; if (Verlauf.Expedition || g.NurHin || g.Stelle >= g.Weg.Stellen.Count || !g.Weg.Stellen[g.Stelle].Klettern || g.PlanAuf is not { } auf || auf.Stunden < w.WachBis) return false;
        if (leute.Any(l => l.Rationen < 1 || !l.Geher.Ausstattung.Hat("schlafsack") && !l.Geher.Ausstattung.Hat("biwaksack"))) return false;
        if (Vorausschau.Grob(V.Lage(g.Feld, g.Jetzt)) is Bergwetter.Schnee or Bergwetter.WindSchnee or Bergwetter.Sturm or Bergwetter.Gewitter) return false;
        var morgen = _welt.Vorhersage.Fuer(_welt.Zone, DateOnly.FromDateTime(g.Jetzt), 2, Wetterquelle.NurHimmel, leute.Max(l => l.Koerper.Koennen(Faehigkeit.Risiko)));
        return morgen.Length > 1 && morgen[1] == Phase.Gut;
    }
}
