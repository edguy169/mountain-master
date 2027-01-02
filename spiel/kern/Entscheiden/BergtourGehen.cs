using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Gefahren;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Entscheiden;

// Hier passiert, was beschlossen ist: gehen, klettern, abseilen, schlafen. Alles Gewürfelte steckt in Unterwegs, hier wird es eingetragen und erlebt.
public sealed partial class Bergtour
{
    /// <summary>Die schwerste Stelle, die auf diesem Stück noch geklettert wird, null wenn sie nur gehen.</summary>
    private static Stelle? NaechsteKletterei(Berggruppe g)
    {
        Stelle? s = null; for (int i = g.Stelle; i < g.Weg.Stellen.Count; i++) { var x = g.Weg.Stellen[i]; if (i == g.Stelle && !x.Klettern) return null; if (!x.Klettern) break; if (s is null || x.Wert > s.Wert) s = x; if (x.Ort >= 0) break; }
        return s;
    }

    /// <summary>Wechselt das Gelände, wird neu gemischt (P309): im Fels zu zweit oder zu dritt, sonst gehen alle zusammen, über den Gletscher an Seilen zu drei bis sechs.</summary>
    private List<List<Mitglied>> Teile(Berggruppe g, List<Mitglied> leute, Stelle? klettern)
    {
        if (klettern is null) { int hoechstens = AmSeil(g, out var wo); if (leute.Count <= hoechstens) return new() { leute.ToList() }; return _u.Seilschaften.Einteilen(leute, wo, l => l.Koerper.Koennen(Faehigkeit.Risiko), Naehe, -99)!; }
        if (leute.Count <= 3) return new() { leute.ToList() };
        var (tag, uhr) = Vorausschau.Zeit(g.Jetzt); double S(Mitglied l) => _u.Rechnung.Summe(l.Geher, klettern, tag, uhr, g.Abwaerts).Summe;
        return _u.Seilschaften.Einteilen(leute, Seilgelaende.Fels, S, Naehe) ?? _u.Seilschaften.Einteilen(leute, Seilgelaende.Fels, S, Naehe, -99)!;
        static double Naehe(Mitglied a, Mitglied b) => a.Mag?.Invoke(b.Nummer) ?? 50;
    }

    /// <summary>So viele dürfen hier höchstens an ein Seil, solange nicht geklettert wird: auf dem Gletscher sechs, auf Grat und Firn vier (P170, P309). Auf einem Weg gehen alle zusammen.</summary>
    private int AmSeil(Berggruppe g, out Seilgelaende wo)
    {
        int f = g.Feld; var r = _u.Rechnung; wo = _g.Gletscher[f] != 0 ? Seilgelaende.Gletscher : Seilgelaende.Firn; if (wo == Seilgelaende.Gletscher) return _u.Regeln.SeilGletscher.Bis; return r.Felsgrat(f) || r.Firngrat(f) || r.IstFirn(f) || r.IstEis(f) ? _u.Regeln.SeilFirn.Bis : int.MaxValue;
    }

    /// <summary>Alle Seile versuchen die nächste Stelle. Sie klettern nebeneinander, es dauert so lange wie das langsamste.</summary>
    private void Gehe(Berggruppe g, List<Mitglied> leute)
    {
        if (MussWarten(g)) return; OhnePendelseil(g);
        var st = g.Weg.Stellen[g.Stelle]; bool vorherKlettern = g.Seile.Count > 0 && g.Kletterten;
        if (g.Seile.Count == 0 || vorherKlettern != st.Klettern || g.Seile.Sum(s => s.Leute.Count(l => l.Lebt)) != leute.Count || !st.Klettern && g.Seile.Any(s => !s.Drueber && s.Leute.Count(l => l.Lebt) > AmSeil(g, out _)))
        {
            var alt = g.Seile.ToArray(); g.Seile.Clear(); foreach (var t in Teile(g, leute, NaechsteKletterei(g))) { var s = new Seilschaft(); s.Leute.AddRange(t); foreach (var a in alt) if (a.Leute.Contains(t[0]) && vorherKlettern == st.Klettern) { s.Vorn = a.Vorn; s.Lauf = a.Lauf; s.Drueber = a.Drueber && t.All(a.Leute.Contains); s.Fehlversuche = a.Fehlversuche; } g.Seile.Add(s); }
            if (vorherKlettern != st.Klettern) Melde(g, st.Klettern ? "berg.wird_steiler" : "berg.wird_leichter");
        }
        SpurWeg(g, st); g.Kletterten = st.Klettern; var beginn = g.Jetzt; var (tag, uhr) = Vorausschau.Zeit(beginn); double dauer = 0; bool halt = false; int feld = g.Feld; var danach = new List<Action>();
        Sicherungsmut(g); _gehen.Clear(); foreach (var seil in g.Seile)
        {
            if (seil.Drueber) continue;
            var l = seil.Leute.Where(x => x.Lebt).ToArray(); if (l.Length == 0) { seil.Drueber = true; continue; }
            var technik = seil.Lauf.Fortschritt > 0 ? Technik.Haken : g.Technik; var b = V.Stelle(l, st, technik, beginn, g.Abwaerts, seil.Lauf, g.Nachziehen, g.Neuland);
            if (b is null) { halt = true; g.NeuEntscheiden = true; g.Anlass = g.Abwaerts ? Lagenart.Abstieg : Lagenart.NeueStelle; dauer = Math.Max(dauer, .1); continue; }
            var wie = b.Wie; if (wie.MitHaken && HaengtBis(g, l, b) is double h) wie = wie with { HoechstensStunden = h };
            var koerper = l.Select(x => x.Geher).ToArray(); bool ohneSeil = koerper.Any(x => x.Zuletzt == Seilart.OhneSeil);
            if (st.Pendel is { Zurueck: false } && !wie.AmFixseil && seil.Lauf.Versuche == 0 && ReferenceEquals(seil, g.Seile[0])) Melde(g, "berg.pendel");
            var e = b.Abseilen ? _u.SeileAb(koerper, st, tag, uhr, _w) : _u.Versuche(koerper, st, wie, tag, uhr, _w, seil.Lauf, g.Stelle); if (Regie is not null) e = MitRegie(g, st, e, seil.Fehlversuche);
            if (e.Ausgang == Ausgang.NichtMoeglich) { halt = true; g.NeuEntscheiden = true; g.Anlass = g.Abwaerts ? Lagenart.Abstieg : Lagenart.NeueStelle; dauer = Math.Max(dauer, .1); continue; }
            double stunden = e.Stunden; dauer = Math.Max(dauer, stunden); MerkeLawine(g, e); _gehen.Add((l, st, wie, stunden));
            Schreibe(g, st, l, wie, b.Abseilen, e, stunden); Trage(g, l, e.Stuecke, danach);
            if (e.Haken > 0) g.Haken += e.Haken; if (st.Klettern) Erzaehle(g, st, seil, l, b, e, ohneSeil);
            switch (e.Ausgang)
            {
                case Ausgang.Geschafft:
                    seil.Drueber = true; g.Zusammengebrochen = 0; if (e.SeilKlemmt) dauer += SeilKlemmt(g, st, l);
                    foreach (var x in l) if (x.Karte is { } ka) { g.KartenNeu = true; ka.Geklettert(st.Glieder.Select(y => y.Feld)); if (Fern is null) _welt.Lernen.Geklettert(ka, x.Blick, st.Glieder.Select(y => y.Feld), $"{feld}|{Wetter.TagNr(tag)}", _welt.Wetter.FreieSicht(_welt.Zone, _g.Z[feld], tag, uhr)); } if (b.Draussen >= GefaehrlichAb || b.Sturz >= GefaehrlichAb) foreach (var x in l) danach.Add(() => Erlebe(g, x, Erlebnis.GefaehrlicheStelle)); break;
                case Ausgang.Teilweise: break;
                case Ausgang.Fehlversuch or Ausgang.Sturz: seil.Fehlversuche++; g.NeuEntscheiden = true; g.Anlass = g.Abwaerts ? Lagenart.Abstieg : Lagenart.Gescheitert; if (e.Wer is { } wer && st.Pendel is null) Melde(g, "berg.gescheitert", new[] { wer.Wer.Nummer }).Mit(("versuch", seil.Fehlversuche), ("grund", Scheitergrund(g, st, l, b, e, wer.Wer.Nummer)), ("wert", st.Wert), ("seil", Seilwort(wie, b.Abseilen)), ("boden", Boden(st.FeldVon))); break;
                default: halt = true; g.NeuEntscheiden = true; g.Anlass = Lagenart.Not; break;
            }
        }
        Vor(g, dauer); _gehen.Clear(); if (!halt) NahDaneben(g, st, beginn, dauer);
        foreach (var d in danach) d();
        foreach (var s in g.Seile) if (!s.Drueber && s.Leute.All(l => !l.Lebt)) s.Drueber = true;
        if (halt || g.Seile.Any(s => !s.Drueber)) return;
        // Beim Gehen verfehlt man den Weg nur bei Nacht, Nebel oder Sturm (beim Klettern steckt das schon in der Stelle). Bis sie es merken, laufen sie umsonst. ANNAHME: Danach stehen sie wieder vor derselben Stelle
        if (!st.Klettern && (g.Verirrt || V.Lage(st.FeldVon, beginn).SchlechteSicht && _w.Random() < _u.VerfehltChance(leute.Select(l => l.Geher).ToArray(), V.Lage(st.FeldVon, beginn), g.Technik == Technik.Schnell || leute.Any(l => V.Tempowunsch?.Invoke(l) == Gangart.Schnell) ? Gangart.Schnell : Gangart.Normal) * (AufDemWeg(g, st, beginn) ? _u.AufDemWegMal : 1)))
        { g.VerirrtSeit ??= beginn; g.Verirrt = true; foreach (var s in g.Seile) { s.Drueber = false; s.Lauf = new Stellenlauf(); } return; }
        if (Rettung?.Vorbei is not null) Findet(g, st);
        if (st.Pendel is { Zurueck: false }) Hinuebergependelt(g);
        g.Stelle++; g.OhneFortschritt = 0; g.Warten = 0; foreach (var s in g.Seile) { s.Drueber = false; s.Lauf = new Stellenlauf { UeberBoden = st.Klettern && s.Lauf.UeberBoden < 1000 ? s.Lauf.UeberBoden + Math.Abs(st.Hoehenmeter) : 1000 }; s.Fehlversuche = 0; }
        if (st.Ort >= 0 && g.Stelle < g.Weg.Stellen.Count) { if (g.Abwaerts || _g.Orte[st.Ort].Feld != Verlauf.Ausgangspunkt) Melde(g, "berg.platz_erreicht", null, new object[] { st.Ort, Uhr(g) }); /* der Platz, an dem sie gerade losgingen, zählt nicht als erreicht (FIX-13, Fund 113), überlegen können sie dort trotzdem */ UeberGipfel(g, st.Ort); ImVorbeigehen(g); g.NeuEntscheiden = true; g.Anlass = g.Abwaerts ? Lagenart.Abstieg : Lagenart.NeueStelle; }
    }

    /// <summary>Nach jedem Abschnitt der Tour, also an jedem Platz, bekommen sie nebenbei mit, was man von dort sieht (P221). Auf fernen Touren gibt es keine Aussicht, das Blatt kennt nur die Route.</summary>
    private void ImVorbeigehen(Berggruppe g)
    {
        if (Fern is not null || g.Stelle >= g.Weg.Stellen.Count) return; var (tag, uhr) = Vorausschau.Zeit(g.Jetzt); int feld = g.Feld; bool frei = _welt.Wetter.FreieSicht(_welt.Zone, _g.Z[feld], tag, uhr);
        foreach (var l in g.Lebende) if (l.Karte is { } k) { _welt.Lernen.Vorbeigehen(k, l.Blick, feld, _tourName ??= $"{Verlauf.Beginn:yyyy-MM-dd}", Wetter.TagNr(tag), frei, l.Geher.Ausstattung.Hat("fernglas")); g.KartenNeu = true; }
    }
    private string? _tourName;

    /// <summary>Geht es hier auf einem markierten Weg oder in einer Spur? Dort verläuft man sich viel seltener (X5, EICHEN-C).</summary>
    private bool AufDemWeg(Berggruppe g, Stelle st, DateTime wann)
    {
        var (tag, uhr) = Vorausschau.Zeit(wann); if (!g.Neuland && st.Wert <= 1 && st.Glieder.All(x => _g.Gletscher[x.Feld] == 0)) return true;
        return st.Glieder.All(x => _welt.Spuren.Stand(x.Feld, tag, uhr) != Spurstand.Keine);
    }

    /// <summary>ANNAHME: Klemmt das Seil beim Abseilen, kostet es eine halbe Stunde, es freizubekommen (P125 nennt nur, dass man noch einmal hinaufklettert oder es abschneidet).</summary>
    private const double SeilHolen = .5;
    /// <summary>ANNAHME: So viel muss mindestens drohen, damit eine Stelle danach als gefährlich zählt (P54). Das ist die zweite Stufe aus P170.</summary>
    private const double GefaehrlichAb = .003;

    /// <summary>Mit Haken können sie mittendrin aufhören: wenn es dunkel wird oder die Kraft auf 10 gefallen wäre. null heißt, die Zeit reicht für die ganze Stelle.</summary>
    private double? HaengtBis(Berggruppe g, IReadOnlyList<Mitglied> l, Stellenblick b)
    {
        var (_, dunkel) = V.Hell(g.Jetzt); double h = g.Jetzt < dunkel ? (dunkel - g.Jetzt).TotalHours : 24; for (int i = 0; i < l.Count; i++) if (b.Energie[i] > 0) h = Math.Min(h, Math.Max(.5, (l[i].Koerper.Energie - 10) / (b.Energie[i] / Math.Max(.01, b.Stunden))));
        return h < b.Stunden ? Math.Max(.5, h) : null;
    }

    /// <summary>Was die Lawine angerichtet hat, steht im Verlauf (LAWINEN L5 Punkt 8).</summary>
    private void MerkeLawine(Berggruppe g, Ergebnis e)
    {
        if (e.Lawine is not { } l) return; var (tag, uhr) = Vorausschau.Zeit(g.Jetzt.AddHours(e.Stunden)); var x = new Tourlawine(tag, uhr, l, l.Vorn < 0 ? Array.Empty<int>() : g.Gewarnt.Where(w => g.Leute.Any(y => y.Nummer == w)).ToArray()); Verlauf.Lawinen.Add(x); Rettung?.Lawine?.Invoke(x);
    }

    private void Schreibe(Berggruppe g, Stelle st, IReadOnlyList<Mitglied> l, Vorgehen wie, bool abseilen, Ergebnis e, double stunden)
    {
        var (tag, uhr) = Vorausschau.Zeit(g.Jetzt); bool da = e.Ausgang == Ausgang.Geschafft; double hoch = 0; foreach (var s in e.Stuecke) hoch = Math.Max(hoch, Math.Max(s.HoeheVon, s.HoeheBis));
        Verlauf.Stuecke.Add(new Tourstueck
        {
            Leute = l.Select(x => x.Nummer).ToArray(), Tag = tag, Uhr = uhr, Stunden = stunden, Felder = st.Glieder.Select(x => x.Feld).ToArray(), Linie = st.Linie, Abwaerts = g.Abwaerts, Seil = wie.Seil, Wert = st.Wert, HoechsterPunkt = hoch, Geschafft = da,
            Art = abseilen ? Fortbewegung.Abseilen : !st.Klettern ? Fortbewegung.Gehen : wie.AmFixseil ? Fortbewegung.AmFixseil : st.Pendel is not null ? Fortbewegung.Pendeln : wie.MitHaken ? Fortbewegung.MitHaken : Fortbewegung.Frei, MitFlasche = l.Where(x => x.Koerper.Flasche).Select(x => x.Nummer).ToArray(),
            Haken = Math.Max(0, e.Haken - e.Bohrhaken), Bohrhaken = e.Bohrhaken, FixseilGelegt = e.FixseilStuecke, Fixseil = wie.AmFixseil && !abseilen ? SeilVon?.Invoke(g, st) ?? Fixseilherkunft.Keins : Fixseilherkunft.Keins, Fehlversuche = e.Ausgang is Ausgang.Fehlversuch or Ausgang.Sturz ? 1 : 0,
        });
    }

    /// <summary>Für das Bett in glatter Wand zwei Bohrhaken. Sie gehören zu dem Stück, auf dem sie hergekommen sind, zählen aber extra (P193).</summary>
    private void BohreStand(List<Mitglied> leute, int feld, int zahl)
    {
        int i = Verlauf.Stuecke.FindLastIndex(s => Array.IndexOf(s.Leute, leute[0].Nummer) >= 0 && Array.IndexOf(s.Felder, feld) >= 0); if (i < 0) { V.Staende.Add(feld); return; }
        Verlauf.Stuecke[i] = Verlauf.Stuecke[i] with { BohrhakenAmStand = Verlauf.Stuecke[i].BohrhakenAmStand + zahl }; MerkeStaende(Verlauf.Stuecke[i]);
    }
    private void MerkeStaende(Tourstueck s) { if (s.BohrhakenAmStand > 0) V.Staende.UnionWith(s.Felder); }

    // ---- Eintragen und erleben -----------------------------------------------------------------------------------------------------------------------------

    /// <summary>Was passiert ist, geht in die Körper. Was es mit den Köpfen macht, kommt danach, wenn die Zeit vergangen ist.</summary>
    private void Trage(Berggruppe g, IReadOnlyList<Mitglied> leute, IReadOnlyList<Stueck> stuecke, List<Action> danach)
    {
        foreach (var s in stuecke)
        {
            Mitglied? m = null; foreach (var l in leute) if (l.Nummer == s.Kletterer) m = l; if (m is null || !m.Lebt) continue;
            var (tag, uhr) = Verhaeltnisse.Zeit(s.Tag, s.Uhr + s.Stunden / 2); var helm = m.Geher.Ausstattung[Bewegung.Teil.Helm]; int vorher = Verletzt(m.Koerper);
            if (Fern is not null) { TrageFern(g, m, leute, s, tag, uhr, helm); Unfaelle(g, m, s.Unfaelle, vorher, danach); continue; }
            _k.Bewege(m.Koerper, s, _welt.Luft(s.FeldVon, tag, uhr, (s.HoeheVon + s.HoeheBis) / 2), _w, Meldungen, helm is not null, helm?.Angeschlagen ?? false); Blendet(g, m, s);
            if (Nutzt is not null)
            {
                var ganz = m.Geher.Ausstattung.Alle.Where(x => x.Geraet.Zustand != Geraetezustand.Kaputt).ToArray(); Nutzt(m.Geher, leute.Select(l => l.Geher).ToArray(), s); foreach (var (teil, geraet) in ganz) if (geraet.Zustand == Geraetezustand.Kaputt) GehtKaputt(g, m, teil);
            }
            if (s.Verloren is { } weg) { Melde(g, "berg.teil_verloren", new[] { m.Nummer }, new object[] { weg }); g.NeuEntscheiden = true; g.Anlass = Lagenart.Ausruestung; }
            Unfaelle(g, m, s.Unfaelle, vorher, danach);
        }
    }

    private static int Verletzt(Koerper k) { int s = 0; foreach (var l in k.Leiden) if (Koerperregeln.IstVerletzung(l.Art)) s = Math.Max(s, (int)l.Stufe); return s; }

    private void Unfaelle(Berggruppe g, Mitglied m, IReadOnlyList<Unfall> unfaelle, int vorher, List<Action> danach)
    {
        foreach (var u in unfaelle)
        {
            string? was = u.Ursache switch
            {
                Unfallursache.Sturz => u.Folge == Unfallfolge.Tot && !u.Gehalten ? "berg.absturz" : u.Hergang == Hergang.WechteBricht ? "berg.wechte_bricht" : u.Hergang == Hergang.FixseilReisst ? "berg.fixseil_reisst" : u.Hergang == Hergang.HakenReisst ? "berg.haken_reisst" : u.Hergang == Hergang.PendelAngeschlagen ? "berg.pendel_angeschlagen" : u.Folge == Unfallfolge.Heil ? "berg.beinahe" : "berg.sturz", Unfallursache.Steinschlag => u.Folge == Unfallfolge.Heil ? "berg.steinschlag" : "berg.stein_trifft",
                Unfallursache.Eisschlag => u.Folge == Unfallfolge.Heil ? "berg.eisschlag" : "berg.eis_trifft", Unfallursache.Lawine => u.Klein ? "berg.kleine_lawine_trifft" : "berg.lawine_trifft", Unfallursache.Spalte => "berg.in_der_spalte", _ => "berg.blitz",
            };
            var mit = Unfallwerte(g, m, u, vorher); Melde(g, was, was is "berg.steinschlag" or "berg.eisschlag" ? null : new[] { m.Nummer }).Mit(mit);
            Verunglueckt?.Invoke(g, m, u); if (u.Von is { } von) danach.Add(() => SteinVon?.Invoke(this, g, m, von));
            // Wie er nach einer Lawine liegt und wer ihn herausholt (P72)
            if (u.Lage is Verschuettung.Obenauf or Verschuettung.Teilweise && m.Lebt) Melde(g, "berg.lawine_obenauf", new[] { m.Nummer }).Mit(mit);
            else if (u.Lage is Verschuettung.Flach or Verschuettung.Tief) { Melde(g, "berg.verschuettet", new[] { m.Nummer }).Mit(mit); if (u.Offen && m.Lebt) (g.Unglueck ??= new Unglueck { Art = Unglueckart.Lawine }).Opfer.Add((m.Nummer, u.Lage.Value, u.Folge, u.Schlaeft)); if (u.Retter is { } retter) { Melde(g, "berg.graben"); if (m.Lebt) Melde(g, "berg.ausgegraben", new[] { retter, m.Nummer }).Mit(mit); } }
            if (!u.Klein && u.Ursache is Unfallursache.Lawine or Unfallursache.Steinschlag or Unfallursache.Eisschlag or Unfallursache.Spalte) foreach (var l in g.Leute) if (l.Karte is { } ka) { g.KartenNeu = true; ka.Passiert(g.Naechste.Glieder.Select(x => x.Feld).ToArray(), Wetter.TagNr(DateOnly.FromDateTime(g.Jetzt)), u.Ursache switch { Unfallursache.Lawine => Abgang.Lawine, Unfallursache.Steinschlag => Abgang.Steinschlag, Unfallursache.Spalte => Abgang.Spalte, _ => Abgang.Serac }, _welt.Regeln); }
            // Beinahe-Unfall: jeder gehaltene Sturz und alles, was auf dem eigenen Feld herunterkommt und einen nicht verletzt (P170)
            if (u.Folge == Unfallfolge.Heil && m.Lebt) danach.Add(() => Erlebe(g, m, u.Klein ? Erlebnis.GefaehrlicheStelle : Erlebnis.BeinaheAbgestuerzt));
            if (u.InDerSpalte && m.Lebt) danach.Add(() => { if (g.Unglueck is null && m.Lebt && FragtNachUnglueck(g, m)) { var un = new Unglueck { Art = Unglueckart.Spalte, TiefeM = u.HoeheM, Gehalten = u.Gehalten }; un.Opfer.Add((m.Nummer, Verschuettung.Obenauf, u.Folge, false)); g.Unglueck = un; } else AusDerSpalte(g, m, u, null); });
            // Er ist aus ihrem Blick gestürzt. Was mit ihm ist, wissen sie erst, wenn einer bei ihm ist
            if (u.Ursache == Unfallursache.Sturz && !u.Gehalten && u.Folge >= Unfallfolge.Schwer && u.HoeheM >= 5 && g.Unglueck is null && FragtNachUnglueck(g, m)) { var un = new Unglueck { Art = Unglueckart.Absturz, TiefeM = u.HoeheM, TotErst = m.Lebt ? null : m.Nummer }; un.Opfer.Add((m.Nummer, Verschuettung.Obenauf, u.Folge, false)); g.Unglueck = un; }
        }
        // Der Sturz, der am schlimmsten ausging, steht mit seiner Ursache im Verlauf (Merkliste 36)
        Unfall? sturz = null; foreach (var u in unfaelle) if (u.Ursache == Unfallursache.Sturz && (sturz is null || u.Folge > sturz.Folge)) sturz = u; Pruefe(g, m, vorher, danach, sturz);
    }

    /// <summary>Alle packen mit an. Wer dabei stirbt oder sich verletzt, dem ist es passiert wie jedem anderen auch.</summary>
    private void Arbeiten(Berggruppe g, IReadOnlyList<Mitglied> leute, double stunden, Umgebung u) { foreach (var l in leute) { int vorher = Verletzt(l.Koerper); _k.Arbeite(l.Koerper, stunden, u, _w, Meldungen); Pruefe(g, l, vorher, null); } }
    /// <summary>Ist er tot oder schwerer verletzt als vorher, steht es im Verlauf, und die anderen erleben es mit.</summary>
    private void Pruefe(Berggruppe g, Mitglied m, int vorher, List<Action>? danach, Unfall? sturz = null)
    {
        var (tag, uhr) = Vorausschau.Zeit(g.Jetzt); int jetzt = Verletzt(m.Koerper);
        void Dann(Action a) { if (danach is null) a(); else danach.Add(a); }
        if (!m.Lebt)
        {
            if (Verlauf.Vorfaelle.Any(v => v.Kletterer == m.Nummer && v.Art == Vorfallart.Tot)) return;
            Verlauf.Vorfaelle.Add(new Tourvorfall(m.Nummer, Vorfallart.Tot, g.Feld, tag, uhr, m.Koerper.Ursache, sturz?.Grund ?? Sturzgrund.Keiner, sturz?.Halt ?? Sturzhalt.Keiner, sturz?.HoeheM ?? 0)); if (g.Unglueck?.TotErst != m.Nummer) Melde(g, "berg.tot", new[] { m.Nummer }, new object[] { m.Koerper.Ursache }).Mit(Sterben(g, m, sturz)); g.NeuEntscheiden = true; g.Anlass = Lagenart.Not; if (ReferenceEquals(g.Fuehrer, m)) g.Fuehrer = null; if (g.PlanAuf is not null && g.Lebende.Any()) { g.PlanAuf = g.PlanAb = g.PlanZurueck = null; Plane(g, g.Gut); }
            Dann(() => { foreach (var l in g.Lebende.ToArray()) Erlebe(g, l, Erlebnis.TodDaneben, 0, m); SchwererTag?.Invoke(g, Tourlage.VerletztOderTot); });
        }
        else if (jetzt > vorher)
        {
            Verlauf.Vorfaelle.Add(new Tourvorfall(m.Nummer, (Vorfallart)(jetzt - 1), g.Feld, tag, uhr, Todesursache.Keine, sturz?.Grund ?? Sturzgrund.Keiner, sturz?.Halt ?? Sturzhalt.Keiner, sturz?.HoeheM ?? 0)); g.NeuEntscheiden = true; g.Anlass = Lagenart.Koerper; var art = m.Koerper.Leiden.Where(l => Koerperregeln.IstVerletzung(l.Art)).MaxBy(l => l.Stufe)!.Art;
            Melde(g, jetzt == 1 ? "berg.verletzt_leicht" : "berg.verletzt_schwer", new[] { m.Nummer }, new object[] { art }).Mit(Verletzen(g, m, jetzt, sturz));
            Dann(() => { if (m.Lebt) Erlebe(g, m, Erlebnis.SelbstVerletzt, jetzt); var was = jetzt >= 4 && !m.FastTot ? Erlebnis.FastGestorben : Erlebnis.AndererSchwerVerletzt; if (jetzt >= 4) m.FastTot = true; if (jetzt >= 3) foreach (var l in g.Lebende.ToArray()) if (!ReferenceEquals(l, m)) Erlebe(g, l, was, 0, m); if (jetzt >= 3) SchwererTag?.Invoke(g, Tourlage.VerletztOderTot); });
        }
    }

    /// <summary>Erst helfen, dann zittern (P129): Braucht jemand Hilfe oder sind sie selbst noch in Gefahr, warten Schreck und Schock.</summary>
    private bool Dringend(Berggruppe g, Erlebnis was) => g.Not is not null || was is Erlebnis.AndererSchwerVerletzt or Erlebnis.FastGestorben || NochInGefahr(g);
    /// <summary>Hier kann etwas herunterkommen, oder sie klettern ohne Seil mitten in einer steilen Stelle. An einem Platz zum Stehen ist beides vorbei.</summary>
    private bool NochInGefahr(Berggruppe g)
    {
        if (g.Stelle >= g.Weg.Stellen.Count || g.Stelle > 0 && g.Weg.Stellen[g.Stelle - 1].Ort >= 0) return false; int f = g.Feld; return _g.StufeStein[f] > 0 || _g.StufeSerac[f] > 0 || _g.StufeLawine[f] > 0 || _g.Steil[f] >= 60 && g.Lebende.Any(l => l.Geher.Zuletzt == Seilart.OhneSeil);
    }
    /// <summary>Jetzt ist nichts Dringendes mehr zu tun, und was gewartet hat, kommt.</summary>
    private void HoleNach(Berggruppe g)
    {
        foreach (var l in g.Lebende.ToArray()) if (l.Gemuet.Wartend != Reaktion.Nichts) Melde(g, Gemuet.Nachholen(l.Koerper, l.Gemuet, g.Jetzt) == Reaktion.Schock ? "berg.schock" : "berg.schreck", new[] { l.Nummer });
    }

    private void Erlebe(Berggruppe g, Mitglied m, Erlebnis was, int stufe = 0, Mitglied? wer = null)
    {
        if (!m.Lebt) return;
        double fuehrung = 0; if (g.Fuehrer is { Lebt: true } f && !ReferenceEquals(f, m)) fuehrung = f.Koerper.Koennen(Faehigkeit.Fuehrung);
        var w = Gemuet.Erlebt(m.Koerper, m.Gemuet, m.Wesen, was, g.Jetzt, _w, stufe, wer is null ? Entscheiden.Naehe.Fremder : m.Naehe(wer.Nummer), fuehrung, wer is not null && Seilpartner?.Invoke(m.Nummer, wer.Nummer) == true, dringend: Dringend(g, was));
        if (w.Reaktion != Reaktion.Nichts && m.Gemuet.Wartend == Reaktion.Nichts) Melde(g, w.Reaktion == Reaktion.Schock ? "berg.schock" : "berg.schreck", new[] { m.Nummer }).Mit(("grund", was), ("um_wen", wer?.Nummer));
        if (w.Panik == Stufe.Keine) return;
        (g.PanikWarum, g.PanikUm) = (was, wer?.Nummer); if (RenntLos(g, m, w.Panik)) (g.Rennt, g.RenntSchon, g.NeuEntscheiden) = (m.Nummer, false, true); else InPanik(g, m, "berg.panik");
        // Wer selbst ruhig ist, kümmert sich um ihn (P129)
        Mitglied? hilft = null; foreach (var l in g.Lebende) if (!ReferenceEquals(l, m) && l.Gemuet.InPanik(g.Jetzt) == Stufe.Keine && (hilft is null || l.Koerper.Koennen(Faehigkeit.Fuehrung) > hilft.Koerper.Koennen(Faehigkeit.Fuehrung))) hilft = l;
        if (hilft is not null) { Gemuet.Beruhigt(m.Koerper, m.Gemuet, hilft.Koerper.Koennen(Faehigkeit.Fuehrung), g.Jetzt); Melde(g, "berg.beruhigt", new[] { hilft.Nummer, m.Nummer }).Mit(("grund", was)); }
    }

    /// <summary>Aus der Spalte kommen (P113): Sind genug da, ziehen sie ihn, zu zweit zieht der Partner, sonst sucht er selbst einen Ausgang und klettert.</summary>
    /// <param name="wer">Wer zieht. null heißt alle, die können.</param>
    private void AusDerSpalte(Berggruppe g, Mitglied m, Unfall u, Mitglied[]? wer)
    {
        var helfer = wer ?? g.Lebende.Where(l => !ReferenceEquals(l, m) && l.Koerper.Gehen.Kann == Kann.Selbst).ToArray(); var folge = u.Folge; bool seil = helfer.Length > 0 && Ausstattung.Beste(g.Lebende.Select(l => l.Geher).ToArray(), Bewegung.Teil.Seil) is not null; int wand = _bergung.WirfWand(_w); Spaltenweg? heraus = null; double seit = 0;
        bool Versuch(Spaltenweg weg, int nr = 0)
        {
            if (!m.Lebt || _bergung.Aussicht(weg, m.Geher, helfer.Length > 0 ? helfer.MaxBy(l => l.Koerper.Koennen(Faehigkeit.Kraft))!.Geher : null, u.HoeheM, folge, wand, nr) is not var (c, h)) return false;
            Ruhe(g, h, false); bool geht = m.Lebt && _w.Random() < c; if (!geht && m.Lebt) Melde(g, "berg.spalte_fest", new[] { m.Nummer }).Mit(("womit", weg), ("leute", helfer.Length), ("meter", u.HoeheM), ("grund", helfer.Length == 0 ? "allein" : !seil ? "kein_seil" : helfer.Length < 2 ? "zu_wenig_leute" : "klappt_nicht")); if (geht) heraus = weg; seit += h; return geht;
        }
        bool raus = seil && (helfer.Length >= 2 ? Versuch(Spaltenweg.MehrereZiehen) : Versuch(Spaltenweg.PartnerZieht) || Versuch(Spaltenweg.PartnerZieht) || Versuch(Spaltenweg.PartnerZieht));
        if (!raus && u.Gehalten) raus = Versuch(Spaltenweg.SelbstAmSeil);
        if (!raus) raus = Versuch(Spaltenweg.Ausgang);
        for (int i = 0; i < 4 && !raus && m.Lebt && folge < Unfallfolge.Schwer; i++)
        {
            if (raus = Versuch(Spaltenweg.Hinausklettern, i)) break;
            var zurueck = _bergung.WirfZurueck(u.HoeheM, _w); int vorher = Verletzt(m.Koerper); if (zurueck > Unfallfolge.Heil) _k.Verunglueckt(m.Koerper, new Unfall(Unfallursache.Spalte, zurueck, u.HoeheM, false), _w, Meldungen, m.Geher.Ausstattung.Hat(Bewegung.Teil.Helm)); if (zurueck > folge) folge = zurueck; Pruefe(g, m, vorher, null);
        }
        if (raus) Melde(g, "berg.aus_der_spalte", new[] { m.Nummer }).Mit(("womit", heraus), ("minuten", (int)Math.Round(seit * 60)), ("meter", u.HoeheM), ("folge", folge), ("helfer", heraus is Spaltenweg.MehrereZiehen or Spaltenweg.PartnerZieht ? helfer.MaxBy(l => l.Koerper.Koennen(Faehigkeit.Kraft))?.Nummer : null)); else if (m.Lebt) { Hilfe(g, m, Kern.Notfall.Notart.InDerSpalte); if (g.Not is { } n) n.TiefeM = u.HoeheM; }
    }

    // ---- Rasten, schlafen, Tage -------------------------------------------------------------------------------------------------------------------------------

    /// <summary>Warten sie gerade am Ausgangspunkt? Dort essen sie, was unten liegt, nicht aus dem Rucksack.</summary>
    private bool _amAusgangspunkt;
    /// <summary>Sie bleiben, wo sie sind. In der Nacht wird geschlafen, höchstens acht Stunden, davor und am Tag gerastet.</summary>
    private void Ruhe(Berggruppe g, double stunden, bool lager, bool basis = false)
    {
        if (lager) HoleNach(g); _amAusgangspunkt = basis; bool imWinter = false; int kalt = Auskuehlung(g); var gewaermt = new HashSet<int>(); if (lager && g.Medizin > 0) Hoehenmedizin(g); bool krank = g.Lebende.Any(l => l.Koerper.Hoehenkrankheit >= _k.KopfwehAb);
        while (stunden > .01)
        {
            var leute = g.Lebende.ToList(); if (leute.Count == 0) break; int feld = g.Feld;
            var (was, plaetze, bauen, nass) = V.Nachtlager(leute, feld, g.Zelt, g.Jetzt); if (was == Unterkunft.Huette && lager && !imWinter) { imWinter = true; Winterraum(g, feld); }
            if (lager && !basis && GrabenHoehle(g, leute, feld, was, stunden) is > 0 and var dauert) { stunden -= dauert; continue; }
            if (g.Hoehle == feld && was is not (Unterkunft.Huette or Unterkunft.Zelt)) { was = Unterkunft.Schneehoehle; bauen = 0; nass = false; for (int i = 0; i < plaetze.Length; i++) plaetze[i] = V.L.Nacht(was, leute[i].Geher.Ausstattung.Hat("biwaksack"), plaetze[i].Schlafsack, false, false, kunstfaser: plaetze[i].Kunstfaser).Platz; }
            if (!lager) for (int i = 0; i < plaetze.Length; i++) plaetze[i] = plaetze[i] with { Schlafsack = Schlafsack.Keiner }; if (basis) (plaetze, bauen, nass) = (leute.Select(_ => new Rastplatz(Platzart.Basislager)).ToArray(), 0, false);          // am Ausgangspunkt schläft man wie im Basislager
            var (hellVon, dunkel) = V.Hell(g.Jetzt); bool nachts = g.Jetzt >= dunkel || g.Jetzt < hellVon; double bis = nachts ? ((g.Jetzt >= dunkel ? V.Hell(g.Jetzt.AddDays(1)).Von : hellVon) - g.Jetzt).TotalHours : (dunkel - g.Jetzt).TotalHours;
            double h = Math.Min(stunden, Math.Max(.05, bis)); bool schlaf = lager && h >= 3 && (nachts || stunden <= 12); if (!schlaf) h = Math.Min(h, 4); else if (h > 8.5) h -= 8;       // erst wach, dann acht Stunden Schlaf bis zum Morgen
            if (schlaf && Math.Min(stunden, Math.Max(.05, bis)) > 8.5) schlaf = false;
            if (lager && bauen > 0 && !g.Gebaut) { g.Gebaut = true; if (V.Bettbohrhaken(feld, was) is > 0 and var bohr) BohreStand(leute, feld, bohr); h = Math.Min(stunden, bauen); Arbeiten(g, leute, h, Um(feld, g.Jetzt)); Vor(g, h); stunden -= h; continue; }
            var (tag, uhr) = Vorausschau.Zeit(g.Jetzt); var e = _u.Warte(leute.Select(l => l.Geher).ToArray(), feld, tag, uhr, h, _w, schlaf && nachts ? l => l.Koerper.WachtRechtzeitigAuf : null); if (Regie is not null) e = MitRegie(g, g.Naechste, e, 0); if (!_untenHerum) MerkeLawine(g, e); var u = Um(feld, g.Jetzt, nass); var danach = new List<Action>(); bool fest = lager && !basis && FestStunden(g, stunden) > stunden - .5;
            for (int i = 0; i < leute.Count; i++)
            {
                var l = leute[i]; int vorher = Verletzt(l.Koerper); if (!_untenHerum) foreach (var x in e.Stuecke[i].Unfaelle) _k.Verunglueckt(l.Koerper, x, _w, Meldungen, l.Geher.Ausstattung.Hat(Bewegung.Teil.Helm));
                if (l.Lebt) { if (fest) _k.SitzeFest(l.Koerper, plaetze[i], u, _w, Meldungen, h); else if (schlaf) _k.Schlafe(l.Koerper, h, plaetze[i], u, _w, Meldungen); else _k.Raste(l.Koerper, h, plaetze[i], u, _w, Meldungen); }
                if (schlaf) NutztNachts?.Invoke(l.Geher, was, tag); if (schlaf && i == 0 && was == Unterkunft.Huette && V.HuetteVoll?.Invoke(leute, feld, g.Jetzt) == true) Melde(g, "berg.huette_voll").Mit(("sommer", g.Jetzt.Month is >= 6 and <= 9), ("wochenende", g.Jetzt.DayOfWeek is DayOfWeek.Friday or DayOfWeek.Saturday));
                if (was is Unterkunft.Huette or Unterkunft.Zelt) Gemuet.InSicherheit(l.Koerper, l.Gemuet, g.Jetzt);
                if (!_untenHerum) Unfaelle(g, l, e.Stuecke[i].Unfaelle, vorher, danach);
            }
            if (lager && was is not (Unterkunft.Huette or Unterkunft.Zelt)) WaermenFuesse(g, leute, h, gewaermt);
            if (lager && h >= 2) { var ende = g.Jetzt.AddHours(h); Verlauf.Rasten.Add(new Tourrast(leute.Select(l => l.Nummer).ToArray(), feld, tag, uhr, DateOnly.FromDateTime(ende), ende.TimeOfDay.TotalHours, feld == Verlauf.Ausgangspunkt, was is not (Unterkunft.Huette or Unterkunft.Zelt))); }
            Vor(g, h); foreach (var d in danach) d(); stunden -= h;
            // Wer beim Warten Kopfweh bekommt, sagt es am Morgen, dann reden sie neu (EICHEN-C)
            if (lager && !basis && stunden > 6 && !krank && !g.Nachtplan.ContainsKey(g.Stelle) && g.Lebende.Any(l => l.Koerper.Hoehenkrankheit >= _k.KopfwehAb)) { g.NeuEntscheiden = true; g.Anlass = Lagenart.Koerper; break; }
            // Ebenso, wer beim Warten auskühlt (EICHEN-L)
            if (lager && !basis && stunden > 6 && Auskuehlung(g) > kalt) { g.NeuEntscheiden = true; g.Anlass = Lagenart.Koerper; break; }
            if (g.Unglueck is not null || danach.Count > 0 && g.NeuEntscheiden) break;                      // es ist etwas passiert, sie reden neu
        }
        g.Gebaut = false; g.NachtFuer = -1; _amAusgangspunkt = false;          // sonst äßen sie beim Gehen weiter, was unten liegt (FIX-13 C)
    }
    /// <summary>
    /// Wie viele der nächsten Stunden hier oben als Festsitzen zählen (P61): jeder volle Tag samt Nacht vom ersten Morgen an, ab 7.000 m. Die Nacht, in der sie ankamen, ist noch eine gewöhnliche, und wer am Vormittag weitergeht, saß nicht fest.
    /// </summary>
    private double FestStunden(Berggruppe g, double stunden)
    {
        if (_g.Z[g.Feld] < _k.FestsitzenAb) return 0; var seit = g.Jetzt; var wer = g.Leute[0].Nummer; foreach (var l in g.Leute) if (l.Lebt) { wer = l.Nummer; break; }
        for (int i = Verlauf.Rasten.Count - 1; i >= 0; i--)
        {
            var r = Verlauf.Rasten[i]; if (Array.IndexOf(r.Leute, wer) < 0) continue; if (r.Feld != g.Feld || (seit - Vorausschau.Wann(r.Bis, r.BisUhr)).TotalHours > 2) break; seit = Vorausschau.Wann(r.Von, r.VonUhr);
        }
        var morgen = seit.Hour < 6 ? seit.Date.AddHours(6) : seit.Date.AddHours(30); var ende = g.Jetzt.AddHours(stunden); if ((ende - morgen).TotalHours < VollerTag) return 0;          // was vor zwei Stunden begann, gehört noch dazu
        return Math.Clamp((ende - (g.Jetzt > morgen.AddHours(-2) ? g.Jetzt : morgen)).TotalHours, 0, stunden);
    }
    private const double VollerTag = 20;          // ANNAHME: Von Morgen zu Morgen, und am letzten Tag gehen sie oft schon vor sechs Uhr los
    private static int Auskuehlung(Berggruppe g) => g.Lebende.Sum(l => (int)l.Koerper.Wie(Zustandsart.Unterkuehlung));
    private Umgebung Um(int feld, DateTime wann, bool nass = false) { var (d, h) = Vorausschau.Zeit(wann); return _welt.Luft(feld, d, h, nass: nass); }

    /// <summary>Die Uhr geht weiter. Um sechs Uhr früh ist der Tag davor zu Ende: Hunger, Heilung, Anpassung, Verfassung.</summary>
    private void Vor(Berggruppe g, double stunden)
    {
        var von = g.Jetzt; g.Jetzt = g.Jetzt.AddHours(stunden); BemerktKleine(g, von, stunden); BebenIn(g, von, g.Jetzt);
        while (g.Jetzt >= g.TagFertig.AddDays(2).ToDateTime(new TimeOnly(6, 0)))
        {
            g.TagFertig = g.TagFertig.AddDays(1); double hoehe = _g.Z[g.Feld]; bool sturm = V.Lage(g.Feld, g.Jetzt).Sturm, allein = g.Lebende.Count() == 1;
            double teilt = g.Lebende.Select(l => l.Koerper.Koennen(Faehigkeit.Ueberleben)).DefaultIfEmpty(0).Max();        // wer es am besten kann, teilt ein
            foreach (var l in g.Lebende.ToArray())
            {
                // Reicht es nicht bis einen Tag nach dem geplanten Ende, gibt es halbe Rationen (P170)
                double isst = _amAusgangspunkt ? 1 : V.L.RationJeTag(l.Rationen, 1, (g.Plan.StundenAb[Math.Min(g.Stelle, g.Plan.StundenAb.Length - 1)] + (g.Abwaerts ? 0 : g.PlanAb!.Stunden)) / 10, teilt); double reicht = isst > 0 && !_amAusgangspunkt ? Math.Min(1, l.Rationen / V.L.Verbrauch(1, 1, isst, teilt)) : 1; if (isst is > 0 and < 1 && reicht >= 1 && !g.HalbeRationen) { g.HalbeRationen = true; Melde(g, "berg.halbe_rationen").Mit(("tage", Math.Max(1, (int)Math.Floor(g.Lebende.Min(x => x.Rationen) * 2)))); }
                double ab = _amAusgangspunkt ? 0 : Math.Min(l.Rationen, V.L.Verbrauch(1, 1, isst, teilt)); if (_amAusgangspunkt) g.HalbeRationen = false; else if (l.Rationen <= 0) isst = 0; else isst *= reicht; l.Rationen -= ab; int vorher = Verletzt(l.Koerper);
                // ANNAHME: Solange er Gas und Essen hat, hat er auch Wasser
                if (l.Koerper.Flasche) Atemgeraet(g, l); int schon = Meldungen.Count;
                _k.Tagesende(l.Koerper, new Tageslage(g.TagFertig, hoehe, Rationen: isst, Wasser: isst > 0 || _g.Z[g.Feld] < Math.Max(2500, _g.Schneegrenze)          /* unter der Schneegrenze gibt es Bäche und Tümpel, darüber muss man schmelzen (EICHEN-C) */, Bergtag: true), _w, Meldungen);
                // Eine alte Verletzung bricht wieder auf (P121). Bei offenen Wunden ist es die Entzündung, die steht schon in der Meldung
                // Alt ist sie nur, wenn sie von vor dieser Tour ist. Ein Bruch von heute wird schlimmer, das steht schon in der Meldung (FIX-14, Fund 38)
                if (!Verlauf.Vorfaelle.Any(v => v.Kletterer == l.Nummer && v.Art <= Vorfallart.SehrSchwer)) for (int i = schon; i < Meldungen.Count; i++) if (Meldungen[i] is { Was: Koerperereignis.Schlimmer, Zustand: { } z } && z != Zustandsart.OffeneWunde && Koerperregeln.IstVerletzung(z)) { Melde(g, "berg.alte_verletzung", new[] { l.Nummer }).Mit(("verletzung", Bergangaben.Zustand(z)), ("stufe", Meldungen[i].Stufe)); break; }
                Gemuet.Tag(l.Koerper, l.Gemuet, l.Wesen, allein, sturm && g.OhneFortschritt > 0); Pruefe(g, l, vorher, null);
            }
            // P94: drei Sturmtage am Stück oder zu wenig Essen, und wer den Tag zusammen unterwegs war
            if (g.Lebende.Any(l => l.Gemuet.Sturmtage >= 3)) SchwererTag?.Invoke(g, Tourlage.Sturmtage); if (g.HalbeRationen) SchwererTag?.Invoke(g, Tourlage.EssenKnapp); TagZusammen?.Invoke(g);
        }
    }
}
