using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Gefahren;
using MountainMaster.Kern.Notfall;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Entscheiden;

// Was unterwegs auffällt und gemeldet wird, und ein paar Regeln, die bisher niemand auslöste (S4.4b): das Seil abschneiden, das Atemgerät, Füße wärmen, die Schneehöhle und der Weg zurück zum Ausgangspunkt.
public sealed partial class Bergtour
{
    /// <summary>So schwer hat sich der Spieler jede Stelle hinauf vorgestellt, die Mitte seiner Schätzung mal zehn, 0 wo er nichts wusste (P110). Gefragt wird einmal beim Losgehen.</summary>
    public Func<Berggruppe, int[]?>? Gedacht { get; set; }
    /// <summary>Andere Wege hinunter, die sie vom Ziel aus kennen (P5, P170).</summary>
    public Func<Berggruppe, IReadOnlyList<Weg>>? AndereWegeHinunter { get; set; }

    /// <summary>Was nur zum Erzählen da ist und Rechenzeit kostet, gibt es nur in der Gruppe des Spielers.</summary>
    private static bool Erzaehlt(Berggruppe g) { foreach (var l in g.Leute) if (l.Spieler) return true; return false; }

    // ---- Vor einer Stelle --------------------------------------------------------------------------------------------------------------------------------

    /// <summary>Vor Ort zeigt sich, ob die Stelle so schwer ist, wie er dachte. ANNAHME: Auffällig ist es ab einem ganzen Punkt neben seiner Schätzung beim Losgehen.</summary>
    private void VergleicheMitGedacht(Berggruppe g)
    {
        if (g.Gedacht is not { } d || g.Abwaerts || g.GedachtAn >= g.Stelle || g.Stelle >= d.Length || !g.Naechste.Klettern) return; g.GedachtAn = g.Stelle; double dachte = d[g.Stelle] / 10.0; if (dachte <= 0) return;
        if (g.Naechste.Wert >= dachte + 1) Melde(g, "berg.stelle_schwerer_als_gedacht").Mit(("wert", g.Naechste.Wert), ("wert_gedacht", (int)Math.Round(dachte))); else if (g.Naechste.Wert <= dachte - 1) Melde(g, "berg.stelle_leichter_als_gedacht").Mit(("wert", g.Naechste.Wert), ("wert_gedacht", (int)Math.Round(dachte)));
    }

    /// <summary>Hier geht es für niemanden mehr weiter hinauf, weder frei noch mit Haken.</summary>
    private void Sackgasse(Lagebild b, bool geht)
    {
        var g = b.G; if (geht || g.Abwaerts || g.SackgasseAn == g.Stelle || b.Leute.Any(l => l.Koerper.Klettern.Kann != Kann.Selbst || l.Koerper.Gehen.Kann != Kann.Selbst)) return; g.SackgasseAn = g.Stelle; Melde(g, "berg.sackgasse").Mit(("grund", Felsgrund(g, g.Naechste)), ("wert", g.Naechste.Wert), ("steil", Steilwort(g.Naechste)));
    }

    /// <summary>Zurück käme ihnen jetzt allen zu gefährlich vor. Gemessen wird es wie jede andere Möglichkeit an der eigenen Grenze (P170).</summary>
    private void KeinZurueck(Lagebild b, IReadOnlyList<Moeglichkeit>? zurueck)
    {
        var g = b.G; if (g.Abwaerts || g.Stelle == 0) return; bool zu = zurueck is not null && Enumerable.Range(0, b.Leute.Count).All(i => E.Gefahr(b.Personen[i], zurueck[i], b.Personen) > b.Grenzen[i]);
        if (zu && !g.KeinZurueck) Melde(g, "berg.kein_zurueck").Mit(("grund", g.Auf.Stellen.Take(g.Stelle).Any(s => s.Pendel is { Zurueck: false }) ? "pendel" : Ausstattung.Beste(b.Leute.Select(l => l.Geher).ToArray(), Teil.Seil) is null ? "kein_seil" : "zu_gefaehrlich")); g.KeinZurueck = zu;
    }

    // ---- An einer Stelle -------------------------------------------------------------------------------------------------------------------------------

    /// <summary>Was beim Klettern auffällt: wer vorsteigt, wer ans Seil will, wer gezogen wird, Bohrhaken und ausgebrochene Griffe.</summary>
    private void Erzaehle(Berggruppe g, Stelle st, Seilschaft seil, Mitglied[] l, Stellenblick b, Ergebnis e, bool vorherOhneSeil)
    {
        foreach (int nr in e.Griffe) if (l.Any(x => x.Nummer == nr && x.Lebt)) Melde(g, "berg.griff_bricht", new[] { nr }).Mit(("seil", Seilwort(b.Wie, b.Abseilen)), ("boden", Boden(st.FeldVon))); foreach (int nr in e.Ausgerutscht) if (l.Any(x => x.Nummer == nr && x.Lebt)) Melde(g, "berg.fuss_rutscht", new[] { nr }).Mit(("seil", Seilwort(b.Wie, b.Abseilen)), ("boden", Boden(st.FeldVon)));
        // Ohne Seil kostet der Schreck Verfassung wie beinahe abgestürzt (P71), am Seil ist nichts dabei
        if (!b.Abseilen && b.Wie.Seil == Seilart.OhneSeil && !b.Wie.AmFixseil && !b.Wie.MitHaken && st.Klettern) foreach (int nr in e.Griffe.Concat(e.Ausgerutscht)) if (l.FirstOrDefault(x => x.Nummer == nr) is { Lebt: true } er) Erlebe(g, er, Erlebnis.BeinaheAbgestuerzt);
        if (e.Bohrhaken >= .5) Melde(g, "berg.bohrhaken").Mit(("zahl_haken", Math.Max(1, (int)Math.Round(e.Bohrhaken))), ("grund", b.Wie.MitHaken ? "weiterkommen" : "sichern"));
        if (st.Pendel is { } pendel) { ErzaehlePendel(g, pendel, l, b, e); return; }
        if (l.Length < 2) return;
        if (vorherOhneSeil && !b.Abseilen && b.Wie.Seil != Seilart.OhneSeil && !b.Wie.AmFixseil) { int w = 0; for (int i = 1; i < l.Length; i++) if ((b.Summe[i] ?? 9) < (b.Summe[w] ?? 9)) w = i; if (!l[w].Spieler) Melde(g, "berg.will_seil", new[] { l[w].Nummer }); }   // der Spieler sagt nichts, er entscheidet
        if (e.Vorn is not { } vorn) return; StiegVor?.Invoke((st.FeldVon, st.FeldBis), vorn);
        if (seil.Vorn is { } alt && alt != vorn && l.Any(x => x.Nummer == alt)) Melde(g, "berg.andere_steigt_vor", new[] { vorn }).Mit(("zuletzt", alt), ("grund", seil.Fehlversuche > 0 ? "gescheitert" : l.First(x => x.Nummer == alt) is var war && Verletzt(war.Koerper) > 0 ? "verletzt" : war.Koerper.Energie < 45 ? "muede" : "abwechselnd")); seil.Vorn = vorn;
        if (b.Wie.Ziehen && e.Ausgang == Ausgang.Geschafft) {
            // Ziehen zählt wie geholfen (P130). ANNAHME: einmal je Paar und Tour, sonst wären zwei nach einer langen Wand enge Freunde
            var zweiter = l.First(x => x.Nummer != vorn); Melde(g, "berg.ziehen", new[] { vorn, zweiter.Nummer }).Mit(("grund", Verletzt(zweiter.Koerper) > 0 ? "verletzt" : zweiter.Koerper.Energie < 45 ? "muede" : "zu_schwer")); var zieht = l.First(x => x.Nummer == vorn); if (zieht.Lebt && zweiter.Lebt && zieht.Zog.Add(zweiter.Nummer)) HatGeholfen?.Invoke(zieht, zweiter);
        }
    }

    /// <summary>Wie das Pendeln ausging (P346). Wer anschlägt, von dem erzählt schon der Unfall.</summary>
    private void ErzaehlePendel(Berggruppe g, Pendel p, Mitglied[] l, Stellenblick b, Ergebnis e)
    {
        if (e.Ausgang == Ausgang.Fehlversuch && e.Wer is { } wer) Melde(g, "berg.pendel_daneben", new[] { wer.Wer.Nummer }).Mit(("versuch", Lauf(g, wer.Wer.Nummer))); if (e.Ausgang != Ausgang.Geschafft) return;
        if (e.Vorn is { } vorn) Melde(g, p.Name == Pendel.KingSwing ? "berg.king_swing" : "berg.pendel_klappt", new[] { vorn }).Mit(("versuch", Lauf(g, vorn))); if (l.Length > 1 || b.Wie.AmFixseil) Melde(g, "berg.pendel_hinueber").Mit(("leute", l.Length));
    }

    /// <summary>
    /// Nach einem Pendel ist die Route für sie nicht mehr frei (P47, P126). ANNAHME: Deshalb kehrt niemand vor dem Pendel um. Wo es das gibt, führt die Route nicht anders weiter, also pendeln sie, und danach dürfen sie sich auch an Haken hochziehen.
    /// </summary>
    private void Hinuebergependelt(Berggruppe g)
    {
        if (!g.Frei) return; g.Hochgezogen = true; g.PlanAuf = null; Plane(g, g.Gut);
    }

    /// <summary>
    /// Das Seil lässt sich nicht abziehen (P125): Der Beste klettert noch einmal hinauf, wenn ihm das nicht zu gefährlich vorkommt. Sonst schneiden sie es ab und haben nur noch das halbe. ANNAHME: Gemessen wird an der Grenze für ein normales Ziel (P170).
    /// </summary>
    /// <returns>Stunden, die es kostet.</returns>
    private double SeilKlemmt(Berggruppe g, Stelle st, Mitglied[] l)
    {
        var (tag, uhr) = Vorausschau.Zeit(g.Jetzt); var wer = l.Where(x => x.Lebt && x.Koerper.Klettern.Kann == Kann.Selbst && x.Koerper.Energie > 10).MaxBy(x => _u.Rechnung.Summe(x.Geher, st, tag, uhr).Summe); int i = Array.IndexOf(l, wer);
        bool hinauf = false; if (wer is not null && V.Stelle(l, st, Technik.Gesichert, g.Jetzt) is { } b) { var p = wer.Jetzt(g.Jetzt); hinauf = E.Gefahr(p, new Moeglichkeit(Was.Weiter) { ZumZiel = false, Stunden = b.Stunden, Chance = b.Schlimm[i], Summe = b.Summe[i], Wetter = Vorausschau.Grob(V.Lage(g.Feld, g.Jetzt)), Rueckweg = 2, Nacht = V.Lage(g.Feld, g.Jetzt).Dunkel }) <= E.Grenze(p, new Zielumstand(Zielgewicht.Normal)); }
        bool ganz = Ausstattung.Beste(l.Select(x => x.Geher).ToArray(), Teil.Seil) is { Halb: false };
        // Gibt es beides, fragt er (FIX-15, F14)
        if (wer is not null && ganz && DarfKlein(l)) { g.Klein = new(true, wer.Nummer, hinauf ? 0 : 1, SeilHolen); return 0; }
        if (hinauf) return SeilGeholt(g, wer!.Nummer);
        if (!ganz) return SeilGeholt(g, null);
        SeilGekappt(g); return 0;
    }
    private Bergereignis Klemmt(Berggruppe g) => Melde(g, "berg.seil_klemmt").Mit(("meter", Math.Round((double)_g.Z[g.Feld] - _g.Z[g.Weg.Stellen[^1].FeldBis])));
    private double SeilGeholt(Berggruppe g, int? helfer) { var e = Klemmt(g).Mit(("folge", "geholt")); if (helfer is { } h) e.Mit(("helfer", h)); return SeilHolen; }
    private void SeilGekappt(Berggruppe g)
    {
        if (Ausstattung.Beste(g.Lebende.Select(x => x.Geher).ToArray(), Teil.Seil) is not { Halb: false } s) { SeilGeholt(g, null); return; }
        s.Halb = true; V.Vergiss(); Klemmt(g).Mit(("folge", "abgeschnitten")); Melde(g, "berg.seil_kuerzer").Mit(("grund", "geklemmt"), ("meter", _u.Regeln.Sichern.SeillaengeM / 2));
    }

    /// <summary>
    /// Geht in dieser Zeit gleich nebenan eine Lawine ab, oder schlägt dort der Blitz ein? Es gelten dieselben festen Würfe wie für jeden, der dort stünde. ANNAHME: Nah heißt auf einem Nachbarfeld.
    /// </summary>
    private void NahDaneben(Berggruppe g, Stelle st, DateTime beginn, double stunden)
    {
        if (!Erzaehlt(g) || stunden <= 0) return; var (tag, uhr) = Vorausschau.Zeit(beginn); var liste = new List<(double, Einschlag Was, int)>(); bool lawine = false, blitz = false, aufWeg = false;
        foreach (int n in _g.Nachbarn(st.FeldVon)) { if (st.Glieder.Any(x => x.Feld == n)) continue; liste.Clear(); _u.Gefahren.Einschlaege(n, tag, uhr, Math.Min(stunden, 24), Array.Empty<int>(), liste); foreach (var (_, was, _) in liste) { lawine |= was == Einschlag.Lawine; if (was == Einschlag.Lawine) for (int i = g.Stelle; i <= g.Stelle + 1 && i < g.Weg.Stellen.Count; i++) aufWeg |= !ReferenceEquals(g.Weg.Stellen[i], st) && g.Weg.Stellen[i].Glieder.Any(x => x.Feld == n); blitz |= was == Einschlag.Blitz; } }
        if (lawine) Melde(g, "berg.lawine").Mit(("auf_dem_weg", aufWeg)); if (blitz) Melde(g, "berg.blitz_nah");
    }

    /// <summary>
    /// Kleine Lawinen in der Nähe (LAWINEN L4): Man sieht sie von dort, wo man steht, oder hört sie bis 1.500 m weit. Gemeldet werden höchstens zwei am Tag, bemerkt aber alle, und mit jeder erkennt er eher, dass die Hänge vor ihnen gefährlich sind (P101, frische Lawinen nebenan).
    /// </summary>
    private void BemerktKleine(Berggruppe g, DateTime von, double stunden)
    {
        if (Fern is not null || stunden <= 0 || _untenHerum || _u.Gefahren.Kleine is not { } kleine) return; int f = g.Feld; double bis = _u.Gefahren.R.Klein.HoertBisM; (double, double, double)? augen = null; int[]? voraus = null;
        for (var t = von.Date; t < g.Jetzt; t = t.AddDays(1))
        {
            var tag = Vorausschau.Zeit(t).Item1; int nr = Wetter.TagNr(tag), i = 0;
            foreach (var k in kleine.Tag(tag))
            {
                i++; var wann = t.AddHours(k.Uhr); if (wann <= von || wann > g.Jetzt) continue; bool trifft = k.Felder.Contains(f);          // was sie selbst trifft, steht schon da
                bool nah = trifft || k.Felder.Any(x => { double dx = (double)_g.X[x] - _g.X[f], dy = (double)_g.Y[x] - _g.Y[f], dz = (double)_g.Z[x] - _g.Z[f]; return dx * dx + dy * dy + dz * dz <= bis * bis; });
                augen ??= _welt.Sicht.AugenAuf(f); bool sieht = _welt.Wetter.FreieSicht(_welt.Zone, _g.Z[f], tag, k.Uhr) && k.Felder.Any(x => _welt.Sicht.Entfernung(augen.Value, x) is >= 0 and var weit && weit <= _welt.Regeln.SichtHoechstensM); if (!nah && !sieht) continue;
                if (g.KleineTag != nr) (g.KleineTag, g.KleineZahl) = (nr, 0); if (!trifft && g.KleineZahl++ < _u.Gefahren.R.Klein.Meldungen) Melde(g, sieht ? "berg.kleine_lawine_gesehen" : "berg.kleine_lawine_gehoert");
                voraus ??= g.Weg.Stellen.Skip(g.Stelle).SelectMany(s => s.Glieder).Select(x => x.Feld).Where(x => _g.LawinenHang[x] != 0 || _g.LawinenRichtung[x] != 0).Distinct().ToArray(); if (voraus.Length == 0) continue;
                foreach (var l in g.Lebende) if (l.Karte is { } ka && new FesterWurf($"{_welt.Wetter.Saat}|kleine bemerkt|{l.Nummer}")[nr * 256L + i] < _welt.Regeln.Erkennt(l.Koerper.Koennen(Faehigkeit.Risiko))) 
                    {
                        // Nur die Lawinen fallen ihm auf, alles andere bleibt, wie er es wusste
                        foreach (int x in voraus) if (ka.Gefahr(x) == Wissensstufe.Grau) ka.Lerne(x, Kern.Welt.Wissen.Packe(0, 1, false, Gefahrenart.Alle & ~Gefahrenart.Lawine)); else if ((ka.Uebersehen(x) & Gefahrenart.Lawine) != 0) ka.Lerne(x, Kern.Welt.Wissen.Packe(0, 1, false, ka.Uebersehen(x) & ~Gefahrenart.Lawine));
                        g.KartenNeu = true;
                    }
            }
        }
    }

    /// <summary>Hier sind sie schon gegangen, aber von der eigenen Spur ist nichts mehr zu sehen (P58).</summary>
    private void SpurWeg(Berggruppe g, Stelle st)
    {
        if (!Erzaehlt(g) || !g.Abwaerts || st.Klettern) return; var (tag, uhr) = Vorausschau.Zeit(g.Jetzt); int f = st.Glieder[st.Glieder.Length / 2].Feld; var r = _u.Rechnung; bool Schnee(DateOnly d, double h) { var (d2, h2) = Verhaeltnisse.Zeit(d, h); return r.AufSchnee(f, d2, r.V.Schnee(d2, h2).Stufe(f)); }
        bool weg = Schnee(tag, uhr) && _welt.Spuren.Stand(f, tag, uhr) == Spurstand.Keine && Verlauf.Stuecke.LastOrDefault(s => s is { Geschafft: true, Abwaerts: false } && Array.IndexOf(s.Felder, f) >= 0 && s.Leute.Any(n => g.Leute.Any(l => l.Nummer == n))) is { } s && Schnee(s.Tag, s.Uhr);
        if (weg && !g.SpurWeg) Melde(g, "berg.spur_weg").Mit(("grund", r.V.Schnee(tag, uhr).Neuschnee(f) >= 2 ? "zugeschneit" : "verweht"), ("wessen", "eigene")); g.SpurWeg = weg;
    }

    /// <summary>Unterwegs über einen anderen Gipfel (P5, P215): Liegt das Ziel höher, war es nur ein Vorgipfel, sonst gehen sie von einem Gipfel weiter zum nächsten.</summary>
    private void UeberGipfel(Berggruppe g, int ort)
    {
        if (_g.Orte[ort].Art != "gipfel" || g.Abwaerts || g.Stelle >= g.Weg.Stellen.Count) return; int ziel = g.Auf.Stellen[^1].FeldBis; int naechster = NaechsterGipfel(g.Weg, g.Stelle, ort);
        if (_g.Z[ziel] > _g.Z[_g.Orte[ort].Feld]) Melde(g, "berg.vorgipfel", null, new object[] { ort }).Mit(("meter_weiter", (double)_g.Z[ziel] - _g.Z[_g.Orte[ort].Feld]), ("wohin_ort", OrtAn(ziel))); else if (naechster >= 0) Melde(g, "berg.ueberschreitung", null, new object[] { naechster }).Mit(("von_ort", ort));
    }
    private int NaechsterGipfel(Weg weg, int ab, int ausser) { for (int i = ab; i < weg.Stellen.Count; i++) if (weg.Stellen[i].Ort is >= 0 and var o && o != ausser && _g.Orte[o].Art == "gipfel") return o; return -1; }

    // ---- Ausrüstung ---------------------------------------------------------------------------------------------------------------------------------------

    /// <summary>Ein Teil ist gerade kaputtgegangen. Wer Überleben gut genug kann, baut einen Notbehelf (P139, "Kaputt oder verloren").</summary>
    private void GehtKaputt(Berggruppe g, Mitglied m, string teil)
    {
        g.NeuEntscheiden = true; g.Anlass = Lagenart.Ausruestung; if (teil is not (Teil.Steigeisen or Teil.Pickel or Teil.Eisgeraete)) return; Melde(g, _u.Rechnung.Behelf(m.Geher, teil) ? "berg.teil_geflickt" : "berg.flicken_misslingt", new[] { m.Nummer }, _u.Rechnung.Behelf(m.Geher, teil) ? new object[] { teil } : null).Mit(("ding", teil), ("womit", _u.Rechnung.Behelf(m.Geher, teil) ? "notbehelf" : null));
    }

    /// <summary>Das Atemgerät geht je Tag im Einsatz mit 2 % kaputt, ab 1980 mit 1 %. Flicken klappt mit 10 % je Punkt Überleben, es versucht der Beste (P170).</summary>
    private void Atemgeraet(Berggruppe g, Mitglied l)
    {
        if (_w.Random() >= E.R.GeraetKaputt(_welt.Jahr.Jahr)) return; var wer = g.Lebende.Where(x => x.Koerper.EntscheidetMit).MaxBy(x => x.Koerper.Koennen(Faehigkeit.Ueberleben)) ?? l; var hin = Melde(g, "berg.flasche_kaputt", new[] { l.Nummer }).Mit(("flaschen", l.Koerper.Sauerstoff.Teile.Count(t => t > 0)));
        if (_w.Random() < E.R.GeraetFlicken * wer.Koerper.Koennen(Faehigkeit.Ueberleben)) { hin.Mit(("geflickt", true)); Melde(g, "berg.teil_geflickt", new[] { wer.Nummer }, new object[] { "atemgeraet" }).Mit(("ding", "atemgeraet"), ("womit", "geflickt"), ("wem", l.Nummer)); return; }
        hin.Mit(("geflickt", false)); Melde(g, "berg.flicken_misslingt", new[] { wer.Nummer }).Mit(("ding", "atemgeraet"), ("wem", l.Nummer)); l.GeraetKaputt = true; l.Koerper.Flasche = false; g.NeuEntscheiden = true; g.Anlass = Lagenart.Ausruestung;
    }

    // ---- In der Nacht --------------------------------------------------------------------------------------------------------------------------------------

    /// <summary>Wer mit einem Ödem übernachten muss, bekommt Medizin, solange welche da ist, wie im Lager (P326). Zwei Einheiten halten es einen Tag lang auf.</summary>
    private void Hoehenmedizin(Berggruppe g)
    {
        foreach (var l in g.Lebende)
        {
            if (!Koerperregeln.HatOedem(l.Koerper) || g.Lebende.FirstOrDefault(x => x.Koerper.EntscheidetMit) is not { } wer) continue; bool gab = false;
            while (l.Koerper.OedemAufgehalten < 24 && _k.Versorge(Behandlung.Hoehenmedizin, wer.Koerper, l.Koerper, g.Jetzt.Year, g.Medizin) is { Geht: true } v) { g.Medizin -= v.Medizin; gab = true; }
            if (gab) Melde(g, "berg.medizin", new[] { l.Nummer }).Mit(("verletzung", Oedem(l)), ("noch", g.Medizin), ("helfer", wer == l ? null : wer.Nummer));
        }
    }

    /// <summary>Im Biwak wärmt einer dem anderen die tauben Füße am Bauch (P63). ANNAHME: Jeder kann einem helfen, und es macht, wer Überleben am besten kann und selbst nichts Taubes hat.</summary>
    private void WaermenFuesse(Berggruppe g, List<Mitglied> leute, double stunden, HashSet<int> gemeldet)
    {
        foreach (var (h, m) in Kleinkram.WaermenFuesse(_k, leute, stunden)) if (gemeldet.Add(m.Nummer)) Melde(g, "berg.fuesse_waermen", new[] { h.Nummer, m.Nummer }).Mit(("stelle_am_koerper", m.Koerper.FrostFuesse >= m.Koerper.FrostHaende ? "zehen" : "finger"), ("hilft", !m.Koerper.TaubeFuesse));
    }

    /// <summary>
    /// Könnten sie sich hier so nicht erholen und liegt genug Schnee, graben sie eine Höhle (P123). Mit Überleben 2 klappt es zu 60 %, ab 8 immer, die Zeit ist auf jeden Fall weg.
    /// ANNAHME: Sie graben nur, wenn danach noch mindestens drei Stunden Nacht bleiben.
    /// </summary>
    /// <returns>Stunden, die es gekostet hat, 0, wenn sie nicht graben.</returns>
    private bool LohntGraben(Berggruppe g, List<Mitglied> leute, int feld, Unterkunft was) => g.Hoehle != feld && g.HoehleMisslang != feld && was is Unterkunft.Biwaksack or Unterkunft.OhneSchutz && !leute.Any(l => l.Koerper.Energie <= 10) && !V.KannSchlafen(leute, feld, g.Zelt, g.Jetzt);
    /// <summary>Ginge hier in dieser Zeit eine Höhle? Dieselben Gründe wie beim Graben selbst, ohne zu graben.</summary>
    private bool KannGraben(Berggruppe g, List<Mitglied> leute, int feld, double stunden)
    {
        if (!LohntGraben(g, leute, feld, V.Nachtlager(leute, feld, g.Zelt, g.Jetzt).Was)) return false; var (d, h) = Vorausschau.Zeit(g.Jetzt);
        var platz = V.L.Moeglich(_u.Rechnung, feld, _u.Rechnung.V.Schnee(d, h).Cm(feld)).FirstOrDefault(x => x.Was == Unterkunft.Schneehoehle); double u = leute.Max(l => l.Koerper.Koennen(Faehigkeit.Ueberleben)); bool sturm = V.Lage(feld, g.Jetzt).Sturm; return g.Not is not null || V.L.Baustunden(platz, leute.Count, _g.Z[feld], sturm, u) + 3 <= stunden;
    }
    private double GrabenHoehle(Berggruppe g, List<Mitglied> leute, int feld, Unterkunft was, double stunden)
    {
        if (!LohntGraben(g, leute, feld, was)) return 0; var (d, h) = Vorausschau.Zeit(g.Jetzt); var platz = V.L.Moeglich(_u.Rechnung, feld, _u.Rechnung.V.Schnee(d, h).Cm(feld)).FirstOrDefault(x => x.Was == Unterkunft.Schneehoehle); if (platz.Was != Unterkunft.Schneehoehle) return 0;
        var kann = leute.MaxBy(l => l.Koerper.Koennen(Faehigkeit.Ueberleben))!; double u = kann.Koerper.Koennen(Faehigkeit.Ueberleben); bool sturm = V.Lage(feld, g.Jetzt).Sturm; if (g.Not is null && V.L.Baustunden(platz, leute.Count, _g.Z[feld], sturm, u) + 3 > stunden) return 0;
        var (dauer, steht) = V.L.Baue(platz, leute.Count, _g.Z[feld], sturm, u, _w); Arbeiten(g, leute, dauer, Um(feld, g.Jetzt)); if (steht) g.Hoehle = feld; else g.HoehleMisslang = feld; Vor(g, dauer); if (g.Lebende.Any()) Melde(g, steht ? "berg.schneehoehle" : "berg.schneehoehle_misslingt", new[] { kann.Nummer }).Mit(("stunden", Math.Max(1, (int)Math.Round(dauer))), ("leute", leute.Count)); return dauer;
    }

    /// <summary>Im Winter sind Hütten meistens zu, offen bleibt ein kleiner Raum (P169). ANNAHME: Zu sind sie alle, von Dezember bis Februar, im Süden von Juni bis August.</summary>
    private void Winterraum(Berggruppe g, int feld)
    {
        int m = g.Jetzt.Month; if (!(_g.Suedhalbkugel ? m is >= 6 and <= 8 : m is 12 or <= 2) || Verlauf.Rasten.Any(r => r.Feld == feld && r.Leute.Contains(g.Leute[0].Nummer))) return; foreach (int o in _g.OrteAmFeld(feld)) if (_g.Orte[o].Art == "huette" && _g.Orte[o].Unterkunft is not "unterkunft") { Melde(g, "berg.winterraum"); return; }
    }

    // ---- Zurück zum Ausgangspunkt (P323) ---------------------------------------------------------------------------------------------------------------------

    /// <summary>Kommt man hier unten an, an Straße, Bahn oder Ort (<see cref="Abstiegssuche.Talorte"/>)? Dann ist die Tour zu Ende, auch wenn sie woanders begann (FIX-13, Fund 54).</summary>
    public Func<int, bool>? ImTal { get; set; }
    /// <summary>Stunden vom Fuß des Abstiegs dorthin, wo die Tour zu Ende ist, so wie sie es planen.</summary>
    private double RueckwegStunden(Weg ab) => Rueckweg(ab.Stellen[^1].FeldBis) is { } w ? w.Stellen.Sum(s => s.Minuten) / 60 : 0;
    private Weg? Rueckweg(int von)
    {
        int start = Verlauf.Ausgangspunkt; if (start < 0 || start >= _g.N || von == start || ImTal?.Invoke(von) == true) return null; if (_rueckwege.TryGetValue(von, out var w)) return w;
        return _rueckwege[von] = Abstiegssuche.Suche(_g, new[] { start, von }, _ => false, _u.Regeln) is { Length: > 1 } f ? Weg.Ueber(_g, f, _u.Regeln, _welt.Jahr.Steht) : null;
    }
    private readonly Dictionary<int, Weg?> _rueckwege = new();

    /// <summary>
    /// Endet der Abstieg weder im Tal noch dort, wo sie losgingen, gehen sie noch bis dahin, was näher ist. Der Weg unten herum kostet Zeit und Kraft und ist ein einziges Ereignis.
    /// ANNAHMEN: Unten droht nichts mehr. Wer nicht mehr selbst gehen kann, wird abgeholt. Wer keine Kraft mehr hat, schläft erst.
    /// </summary>
    private bool _untenHerum;
    private void GehenZurueck(Berggruppe g, List<Mitglied> leute)
    {
        if (g.Daheim >= 0 || Rueckweg(g.Weg.Stellen[^1].FeldBis) is not { } weg) return; var gehen = leute.Where(l => l.Lebt && l.Koerper.Gehen.Kann == Kann.Selbst).ToList(); if (gehen.Count == 0) return;
        Melde(g, "berg.rueckweg", null, new object[] { OrtAn(weg.Stellen[^1].FeldBis) }); int nacht = 0;
        foreach (var st in weg.Stellen)
        {
            if (nacht < 10 && gehen.Any(l => l.Lebt && l.Koerper.Energie <= 10)) { nacht++; _untenHerum = true; Ruhe(g, 9, true, basis: true); _untenHerum = _amAusgangspunkt = false; }
            gehen.RemoveAll(l => !l.Lebt); if (gehen.Count == 0) return; var b = st.Klettern ? null : V.Stelle(gehen, st, Technik.Ueblich, g.Jetzt); double h = b?.Stunden ?? st.Minuten / 60; var (tag, uhr) = Vorausschau.Zeit(g.Jetzt);
            var stuecke = _u.Vorschau(gehen.Select(l => l.Geher).ToArray(), st, b?.Wie ?? new Vorgehen(), tag, uhr, h); for (int i = 0; i < gehen.Count; i++) _k.Bewege(gehen[i].Koerper, stuecke[i], _welt.Luft(st.FeldVon, tag, uhr), _w, Meldungen, false); Vor(g, h);
        }
    }
}
