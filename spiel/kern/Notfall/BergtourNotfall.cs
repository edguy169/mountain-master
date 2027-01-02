using System.Text.Json.Nodes;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Gefahren;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Notfall;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Entscheiden;

// Was auf einer Tour im Notfall geschieht (S4.4): versorgen, hinunterbringen, Hilfe holen, warten, abgeholt werden. Überfällig, suchen und Tote stehen in BergtourSuche.cs.
// Jeder Schritt kostet Zeit und läuft mit den normalen Regeln für Körper, Wetter und Gefahren. Entschieden wird nach P170 und P178 ohne Würfel.
public sealed partial class Bergtour
{
    /// <summary>Hängt das hier dran, endet keine Tour mehr damit, dass jemand Hilfe braucht. Im Spiel ist es immer da.</summary>
    public Notfalldienst? Rettung { get; set; }
    /// <summary>Der Spieler ist bei jemandem in Not und muss sagen, was er tut. Weiter geht es mit <see cref="AntworteNotfall"/>.</summary>
    public Notfallfrage? Notfrage { get; private set; }
    /// <summary>Meldungen zum Notfall, für die es kein Ereignis gibt, zum Abholen wie <see cref="Ereignisse"/>.</summary>
    public List<Notfallmeldung> Notmeldungen { get; } = new();

    private void Sage(string schluessel, Berggruppe g, params int[] wer)
    {
        var (tag, uhr) = Vorausschau.Zeit(_sucheUm ?? g.Jetzt); bool draussen = NurDraussen.Contains(schluessel); if (draussen) Verlauf.Draussen.Add(new(schluessel, tag, uhr, g.Feld, wer)); Notmeldungen.Add(new(schluessel, tag, uhr, g.Feld, wer, draussen && !ErfaehrtEs(g)));
    }
    /// <summary>Das geschieht weit weg. Am Berg erfährt es nur, wer Funk oder ein Telefon hat.</summary>
    private static readonly HashSet<string> NurDraussen = new(StringComparer.Ordinal) { "notfall.freiwillige_kommen", "notfall.bergrettung_kommt", "notfall.hubschrauber_kommt", "notfall.hubschrauber_nicht_bis_hier", "notfall.helfer_brechen_auf", "notfall.trupp_steigt_auf", "notfall.trupp_wartet", "notfall.trupp_kommt_nicht_hin", "notfall.trupp_verunglueckt", "notfall.helfer_verunglueckt", "notfall.rettung_sucht", "notfall.rettung_findet_lebend", "notfall.rettung_findet_tot", "notfall.fuer_tot_gehalten", "notfall.verschwunden", "notfall.toter_geholt" };
    /// <summary>Kann ihnen jemand sagen, was draußen geschieht?</summary>
    private bool ErfaehrtEs(Berggruppe g) => g.Lebende.Any(l => l.Koerper.EntscheidetMit) && (Funkt(g) && HoertWer(g) || KannAnrufen(g));

    private void BeginneNot(Berggruppe g, Mitglied wer, Notart art)
    {
        if (g.Not is { Art: not Notart.Toter } n)
        {
            n.Probiert = false; if (art == Notart.InDerSpalte && wer.Nummer != n.Wer) { n.AuchDrin.Add(wer.Nummer); if (n.Art == Notart.Liegt) n.Art = art; n.Entschieden = false; return; }
            if (n.Art == Notart.SitzenFest && art != Notart.SitzenFest) { n.Wer = wer.Nummer; n.Art = art; n.Versorgt = false; n.Entschieden = false; g.Hilflos = wer.Nummer; Melde(g, "berg.braucht_hilfe", new[] { wer.Nummer }).Mit(Not(g, n, wer)); }
            return;
        }
        if (art == Notart.SitzenFest) Melde(g, "berg.sitzt_fest").Mit(("seil", g.Lebende.Any(l => l.Geher.Ausstattung.Hat(Teil.Seil)) ? "gesichert" : "ohne"), ("boden", Boden(g.Feld)), ("grund", g.Stelle < g.Weg.Stellen.Count ? Felsgrund(g, g.Naechste) : null)); Melde(g, "berg.braucht_hilfe", new[] { wer.Nummer }).Mit(Not(g, null, wer, art)); g.Hilflos = wer.Nummer; g.Zusammengebrochen = 0;
        g.Not = new Notlage { Wer = wer.Nummer, Art = art, Seit = g.Jetzt, Wieder = g.Jetzt, Stelle = g.Stelle, Irrtum = _w.Gauss() }; if (art is Notart.SitzenFest or Notart.Haengt && Stehzeit(g) is { } steht) (g.Not.StandAb, g.Not.StehtBis) = (g.Jetzt, g.Jetzt.AddHours(steht));
    }

    // ---- Ablauf -------------------------------------------------------------------------------------------------------------------------------------

    /// <summary>Ein Schritt im Notfall. Falsch, wenn die Gruppe normal weitergehen kann.</summary>
    private bool NotfallSchritt(Berggruppe g, List<Mitglied> leute)
    {
        if (g.Abwaerts) foreach (var x in Gruppen) if (x.Not is { Gemeldet: null, Angerufen: null } not && not.Boten.Contains(g.Nr) && _g.Z[g.Feld] < _g.Z[x.Feld] && leute.Any(l => l.Koerper.EntscheidetMit) && Rettung!.Dienst.Stufe != Rettungsstufe.Niemand && Huettentelefon(g.Feld, g.Jetzt)) not.Angerufen = g.Jetzt;
        if (g.NotfrageOffen) { g.NotfrageOffen = false; if (g.Not is { } da && g.Leute.FirstOrDefault(l => l.Nummer == da.Wer) is { Lebt: true } wem) { if (!da.Versorgt && FrageVersorgen(g, da, wem) || da.Versorgt && Gefragt(g, da) && FrageOpfer(g, da, wem)) return true; if (!EntscheideNot(g, da, wem) || da.Unterwegs || g.Not is null) return true; Ruhe(g, WarteStunden(g, da), true); return true; } }
        if (g.ToteBesprochen < g.Leute.Count(l => !l.Lebt)) { g.ToteBesprochen = g.Leute.Count(l => !l.Lebt); BringenSieDenToten(g, leute); }
        if (!g.Versteckt) Vermissen(g); if (g.Not is null) { Begleite(g, leute); leute.RemoveAll(l => !g.Leute.Contains(l)); } if (g.Not is not { } n) return false;
        if (n.Art == Notart.Toter) { if (g.Stelle >= g.Weg.Stellen.Count) { g.Geborgen.Add(n.Wer); g.Not = null; return false; } BringeWeiter(g, n); return true; }
        if (g.Hilfsgang is { Von: >= 0 } && g.Stelle >= g.Weg.Stellen.Count) { KommtAn(g); return true; }
        var opfer = g.Leute.FirstOrDefault(l => l.Nummer == n.Wer); if (opfer is null || !opfer.Lebt) { NotVorbei(g, n, opfer); return false; }
        if (g.Stelle >= g.Weg.Stellen.Count) { NotVorbei(g, n, opfer); return false; }
        KommenHelfer(g, n); if (Erholt(g, n, opfer)) { Melde(g, "berg.besser", new[] { opfer.Nummer }).Mit(Not(g, n, opfer)); NotVorbei(g, n, opfer); return false; }
        if (n.Probiert && n.Wagt is null && n.StandAb is not null && g.Stelle == n.Stelle) { n.Probiert = false; n.StehtBis ??= g.Jetzt.AddHours(Stehzeit(g) ?? 1); }          // es hat nicht geklappt, sie stehen wieder da
        if (n.Probiert && (Gefragt(g, n) || n.Tat is not null) && n.Wagt is null && g.Stelle == n.Stelle) n.Probiert = false;
        if (n.Probiert) { if (g.Stelle != n.Stelle) { NotVorbei(g, n, opfer); } return false; }
        Benachrichtige(g, n); if (n.Gemeldet is not null && !n.Einsatz) Schicke(g, n);
        if (HubschrauberHolt(g, n, opfer)) return true; TruppKommt(g, n);
        if (n.Art == Notart.InDerSpalte && ZiehenIhnHeraus(g, n, opfer)) return true;
        if (!n.Versorgt && FrageVersorgen(g, n, opfer)) return true; if (!n.Versorgt) { n.Versorgt = true; if (n.Versorgt1 == false) { n.Versorgt1 = null; return NotfallSchritt(g, leute); } if (n.Art is not (Notart.SitzenFest or Notart.InDerSpalte) && Versorge(g, opfer)) return true; }
        if (!n.Unterwegs) HelferTragen(g); if (n.Unterwegs) { BringeWeiter(g, n); return true; }
        if (HaeltSich(g, n)) return true; if (n.Probiert) return false;
        if (OpferSchritt(g, n, opfer)) return true; if (n.Probiert) return false;
        // Kommt bestimmt niemand und kann er noch auf die Beine, schleppt er sich selbst hinunter
        if (n.Gemeldet is null && !Gefragt(g, n) && n.Versorgt && !MitHilfe(g) && KannSichSchleppen(g, n)) { n.Selbst = true; n.Unterwegs = true; n.BisStelle = int.MaxValue; if (!g.Abwaerts) KehreUm(g, "unfall"); Melde(g, "berg.schleppt_sich", new[] { opfer.Nummer }).Mit(Not(g, n, opfer)); return true; }
        if (n.Art == Notart.SitzenFest && g.Jetzt >= n.Wieder)
        {
            // ANNAHME: Wer festsitzt, versucht es jeden Morgen noch einmal
            n.Wieder = Morgen(g); if (n.Entschieden && Entscheidet(g) && (n.Gemeldet is null || KeineRettung(g.Feld) && leute.Min(l => l.Rationen) < 1)) { n.Probiert = true; n.Stelle = g.Stelle; g.OhneFortschritt = 36; g.NeuEntscheiden = true; foreach (var s in g.Seile) s.Fehlversuche = 0; return false; }
            n.Entschieden = true;
        }
        else if (n.Art != Notart.SitzenFest && (!n.Entschieden || g.Jetzt >= n.Wieder)) { if (n.Entschieden && opfer.Koerper.EntscheidetMit && g.Lebende.Count() > 1) Melde(g, "berg.haelt_durch", new[] { opfer.Nummer }).Mit(Not(g, n, opfer)); if (!EntscheideNot(g, n, opfer)) return true; if (n.Unterwegs || g.Not is null) return true; }
        double wartet = WarteStunden(g, n); Ruhe(g, wartet, true); if (g.Not is not null && ReferenceEquals(g.Not, n) && g.Lebende.Any() && AndereKommen(g, wartet)) InSicherheit(g, n, g.Lebende.ToList()); return true;
    }

    /// <summary>
    /// So viele andere Gruppen gehen an einem schönen Tag in der Saison diese Route (P80). Nur für Touren, bei denen keine anderen Teams mitgerechnet werden. null heißt, die anderen sind echte Teams.
    /// </summary>
    public Func<Berggruppe, double>? AndereJeTag { get; set; }
    /// <summary>
    /// Auf einem viel begangenen Berg sitzt niemand wochenlang fest: Die nächste Gruppe findet sie und bringt sie hinunter (EICHEN-C). ANNAHME: nur bis 6.000 m und wo zum Hinunterkommen niemand schwerer als Wert 4 klettern muss, bei schlechtem Wetter kommt ein Fünftel davon.
    /// </summary>
    private bool AndereKommen(Berggruppe g, double stunden)
    {
        if (AndereJeTag is null || g.Neuland || _g.Z[g.Feld] > 6000) return false; double n = AndereJeTag(g); if (n <= 0) return false; var (weg, ab) = Hinab(g); for (int i = ab; i < weg.Stellen.Count; i++) if (weg.Stellen[i].Wert > 4) return false;
        if (Vorausschau.Grob(V.Lage(g.Feld, g.Jetzt)) is not (Bergwetter.Gut or Bergwetter.Wind)) n *= .2; return _w.Random() < 1 - Math.Exp(-n * stunden / 24);
    }

    /// <summary>Sie warten höchstens vier Stunden am Stück, und nie über den Moment hinaus, an dem jemand kommen könnte.</summary>
    private static double WarteStunden(Berggruppe g, Notlage n)
    {
        double h = 4; void Bis(DateTime? t) { if (t is { } x && x > g.Jetzt) h = Math.Min(h, (x - g.Jetzt).TotalHours); } Bis(n.HubschrauberAb); Bis(n.AmFussAb); Bis(n.TruppOben); Bis(n.StehtBis); if (n.StehtBis is { } sb && n.StandAb is { } sa) h = Math.Min(h, Math.Max(1 / 60.0, (sb - sa).TotalHours / 4)); foreach (var k in n.Kommen) Bis(k.Da); if (n.HubschrauberAb <= g.Jetzt) h = Math.Min(h, 2); return Math.Max(n.StehtBis is null ? .25 : 1 / 60.0, h);
    }
    /// <summary>Könnte ihm von außen noch jemand helfen?</summary>
    private bool MitHilfe(Berggruppe g) => Rettung!.Andere.Count > 0 || AndereJeTag is not null || Rettung.Dienst.Stufe != Rettungsstufe.Niemand && (WirdVermisst(g) || Funkt(g) && HoertWer(g) || KannAnrufen(g));
    private DateTime Morgen(Berggruppe g) { var (hell, _) = V.Hell(g.Jetzt); return hell > g.Jetzt ? hell : V.Hell(g.Jetzt.AddDays(1)).Von; }

    /// <summary>Wer nicht selbst weiterkommt.</summary>
    private static List<Mitglied> Opfer(Berggruppe g, Notlage n) => g.Leute.Where(l => l.Nummer == n.Wer || l.Lebt && (l.Hilflos || l.Koerper.Gehen.Kann != Kann.Selbst || n.AuchDrin.Contains(l.Nummer))).ToList();
    /// <summary>Wer noch helfen kann.</summary>
    private static List<Mitglied> Helfer(Berggruppe g, Notlage n) => g.Leute.Where(l => l.Lebt && l.Nummer != n.Wer && !n.AuchDrin.Contains(l.Nummer) && !l.Hilflos && l.Koerper.Gehen.Kann == Kann.Selbst && l.Koerper.EntscheidetMit).ToList();
    private static bool HilftMit(Mitglied m) => m.Koerper.EntscheidetMit && Koerperregeln.Schlimmste(m.Koerper) < Stufe.SehrSchwer && m.Koerper.Energie > 10;

    /// <summary>Kommt er wieder selbst weiter, oder reicht es, ihn zu stützen (P322)?</summary>
    private bool Erholt(Berggruppe g, Notlage n, Mitglied m)
    {
        if (n.Art is Notart.SitzenFest or Notart.InDerSpalte || n.Retter > 0) return false; var k = m.Koerper; if (m.Hilflos || k.Energie <= 10) return false;
        bool geht = k.Gehen.Kann == Kann.Selbst || k.Gehen.Kann == Kann.NurGestuetzt && Helfer(g, n).Count > 0; if (n.Art != Notart.Haengt || !geht) return geht;
        // Hier hing er fest. Vorbei ist es erst, wenn die nächste Stelle hinunter wieder für ihn geht
        var (weg, ab) = Hinab(g); if (ab >= weg.Stellen.Count) return true; if (g.Abwaerts) return Teile(g, g.Lebende.ToList(), NaechsteKletterei(g)).All(s => V.Stueck(s, weg, ab, Technik.Ueblich, g.Jetzt, true, g.Zelt) is not null);
        var seil = g.Lebende.Where(l => l != m).Take(2).Append(m).ToArray(); return V.Stelle(seil, weg.Stellen[ab], Technik.Ueblich, g.Jetzt, true, null, false, g.Neuland) is not null;
    }

    private void NotVorbei(Berggruppe g, Notlage n, Mitglied? opfer)
    { if (n.Tat is not null && g.Lebende.Any(l => l.Spieler)) { g.NachRuf = true; g.NeuEntscheiden = true; }
        g.Not = null; g.Hilflos = null; Bezahle(g, n, opfer is { Lebt: true });
        if (opfer is { Lebt: true }) { if (n.Unterwegs && g.Stelle >= g.Weg.Stellen.Count) { Melde(g, "berg.gerettet", new[] { opfer.Nummer }).Mit(Not(g, n, opfer)).Mit(("womit", n.Retter > 0 ? "bergrettung" : n.Selbst ? "selbst" : "getragen")); Geholt(g, opfer); Dankt(g, n, new[] { opfer }); } }
        else if (opfer is not null)
        {
            if (n.Geholfen || n.Gemeldet is not null) { Melde(g, "berg.rettung_gescheitert", new[] { opfer.Nummer }).Mit(("grund", n.Unterwegs ? "unterwegs_gestorben" : "zu_spaet"), ("ursache", opfer.Koerper.Ursache), ("stunden", Math.Max(1, (int)Math.Round((g.Jetzt - n.Seit).TotalHours)))); foreach (var l in g.Lebende.ToArray()) Erlebe(g, l, Erlebnis.RettungGescheitert, 0, opfer); }
        }
        if (g.Stelle >= g.Weg.Stellen.Count) return; g.Seile.Clear(); if (!g.Abwaerts) KehreUm(g, "unfall"); g.OhneFortschritt = 0; g.NeuEntscheiden = true; g.Anlass = Lagenart.Abstieg;
    }
    /// <summary>Er ist in Sicherheit. Wer ihn hinunterbrachte, bei ihm blieb oder die Hilfe holte, hat ihn gerettet (P130).</summary>
    private void Dankt(Berggruppe g, Notlage n, IReadOnlyList<Mitglied> gerettet)
    {
        if (!n.Geholfen && n.Boten.Count == 0) return; var d = Rettung!.Regeln.HatGerettet; var halfen = g.Lebende.Concat(n.Boten.SelectMany(b => Gruppen[b].Lebende)).Where(l => !gerettet.Contains(l)).Distinct().ToArray(); foreach (var m in gerettet) foreach (var l in halfen) { Rettung.Denkt?.Invoke(m.Nummer, l.Nummer, d.Vertrauen, d.Sympathie); Rettung.Merkt?.Invoke(new(m.Nummer, l.Nummer, Berganlassart.Gerettet)); }
    }
    private void Geholt(Berggruppe g, Mitglied m) { var (tag, uhr) = Vorausschau.Zeit(g.Jetzt); Verlauf.Vorfaelle.Add(new Tourvorfall(m.Nummer, Vorfallart.Gerettet, g.Feld, tag, uhr)); Gemuet.InSicherheit(m.Koerper, m.Gemuet, g.Jetzt); Gemuet.Erlebt(m.Koerper, m.Gemuet, m.Wesen, Erlebnis.Gerettet, g.Jetzt, _w, sicher: true); }

    // ---- Begleiten und versorgen (P72, P326) -----------------------------------------------------------------------------------------------------------

    /// <summary>
    /// Einer muss hinunter, kann aber noch gehen: Einer oder zwei gehen mit ihm, der Rest entscheidet neu (P72). Zuerst meldet sich, wer ihm nahesteht, dann die Teamspieler (P170). Bliebe nur einer übrig, gehen alle zusammen.
    /// </summary>
    private void Begleite(Berggruppe g, List<Mitglied> leute)
    {
        if (g.Ortsfuehrer && leute.Any(l => l.Koerper.WillSofortHinunter || l.Koerper.Gehen.Kann != Kann.Selbst) && SchicktKrankeHinunter(g, leute)) return;
        if (g.Abwaerts || leute.Count < 2 || leute.Any(l => l.Spieler) && Spielweise != Spielweise.Ueberspringen) return;
        var m = leute.FirstOrDefault(l => !l.Hilflos && (l.Koerper.WillSofortHinunter || l.Koerper.Gehen.Kann == Kann.NurGestuetzt)); if (m is null) return;
        var andere = leute.Where(l => l != m && !l.Hilflos && l.Koerper.Gehen.Kann == Kann.Selbst && !l.Koerper.WillSofortHinunter).OrderByDescending(l => l.Naehe(m.Nummer)).ThenByDescending(l => l.Wesen.Hat(Wesen.Teamspieler)).ThenBy(l => ReferenceEquals(l, g.Fuehrer)).ThenByDescending(l => l.Koerper.Koennen(Faehigkeit.Ueberleben)).ToList(); if (andere.Count == 0) return;
        int mit = m.Koerper.Gehen.Kann == Kann.NurGestuetzt || andere.Count >= 5 ? 2 : 1; Melde(g, "berg.wird_begleitet", new[] { andere[0].Nummer, m.Nummer }).Mit(("grund", m.Koerper.WillSofortHinunter ? "krank" : "unfall"), ("kann", m.Koerper.Gehen.Kann), ("leute", mit), ("verletzung", Schlimmstes(m)));
        if (andere.Count - mit < 2 || leute.Count - 1 != andere.Count) { KehreUm(g, "unfall"); return; }
        var x = Spalte(g, andere.Take(mit).Prepend(m).ToArray()); KehreUm(x, "unfall"); g.NeuEntscheiden = true; g.Anlass = Lagenart.Koerper;
    }

    /// <summary>Verbinden, schienen, Höhenmedizin und Flasche. Es macht, wer es am besten kann, zur Not er selbst.</summary>
    private bool Versorge(Berggruppe g, Mitglied opfer)
    {
        var wer = g.Lebende.Where(l => l.Koerper.EntscheidetMit).OrderByDescending(l => l.Koerper.Koennen(Faehigkeit.Ueberleben)).ThenBy(l => l == opfer).FirstOrDefault(); double h = 0; if (wer is null) return false; int jahr = g.Jetzt.Year; string? gemacht = null;
        foreach (var was in new[] { Behandlung.Hoehenmedizin, Behandlung.Verbinden, Behandlung.Schienen }) for (int i = 0; i < 4; i++) { var v = _k.Versorge(was, wer.Koerper, opfer.Koerper, jahr, g.Medizin); if (!v.Geht) break; g.Medizin -= v.Medizin; h += v.Stunden; if (was == Behandlung.Hoehenmedizin) { gemacht ??= "hoehenmedizin"; Melde(g, "berg.medizin", new[] { opfer.Nummer }).Mit(("verletzung", Oedem(opfer)), ("noch", g.Medizin), ("helfer", wer == opfer ? null : wer.Nummer)); break; } gemacht = was == Behandlung.Verbinden ? "verbunden" : "geschient"; }
        if (TeiltLuft(g, opfer) || !opfer.Koerper.Flasche && opfer.HatLuft && (_g.Z[g.Feld] > 7000 || Koerperregeln.HatOedem(opfer.Koerper))) Flasche(g, opfer);
        if (h <= 0) return false; if (wer != opfer) Melde(g, "berg.versorgt", new[] { wer.Nummer, opfer.Nummer }).Mit(("was", gemacht), ("verletzung", Schlimmstes(opfer)), ("kann", opfer.Koerper.Gehen.Kann), ("minuten", Math.Max(5, (int)Math.Round(h * 60)))); Ruhe(g, h, false); return true;
    }

    /// <summary>
    /// Kranke und Verletzte bekommen die Flaschen zuerst (P176, P170): Hat er keinen Sauerstoff mehr und braucht ihn, gibt ihm der mit dem größten Vorrat eine Flasche ab. Das zählt wie geholfen (P130).
    /// </summary>
    private bool TeiltLuft(Berggruppe g, Mitglied opfer)
    {
        if (!BrauchtLuft(g, opfer)) return false; Mitglied? gibt = null;
        foreach (var l in g.Leute) if (l != opfer && l.Lebt && l.Koerper.EntscheidetMit && l.Koerper.Sauerstoff.Summe > 0 && EntscheidetSelbst(l) && (gibt is null || l.Koerper.Sauerstoff.Summe > gibt.Koerper.Sauerstoff.Summe)) gibt = l; if (gibt is null) return false; GibtLuft(gibt, opfer); return true;
    }
    private bool BrauchtLuft(Berggruppe g, Mitglied opfer) => !opfer.HatLuft && !opfer.GeraetKaputt && opfer.Lebt && (_g.Z[g.Feld] > 7000 || Koerperregeln.HatOedem(opfer.Koerper));
    private void GibtLuft(Mitglied gibt, Mitglied opfer)
    {
        var s = gibt.Koerper.Sauerstoff; int voll = 0; for (int i = 1; i < s.Teile.Count; i++) if (s.Teile[i] > s.Teile[voll]) voll = i; opfer.Koerper.Sauerstoff.Lade(s.Ablegen(voll)); if (s.Summe <= 1e-9) gibt.Koerper.Flasche = false; HatGeholfen?.Invoke(gibt, opfer);
    }
    /// <summary>Dasselbe für einen, der schwer krank oder verletzt ist und noch selbst geht.</summary>
    private void TeilenLuft(Berggruppe g, List<Mitglied> leute)
    {
        foreach (var l in leute) if (Koerperregeln.Schlimmste(l.Koerper) >= Stufe.Schwer || l.Koerper.Wie(Zustandsart.Hoehenkrankheit) >= Stufe.Schwer || Koerperregeln.HatOedem(l.Koerper)) if (TeiltLuft(g, l) && !l.Koerper.Flasche) Flasche(g, l);
    }

    private bool ZiehenIhnHeraus(Berggruppe g, Notlage n, Mitglied opfer)
    {
        int da = Helfer(g, n).Count + n.Retter; bool seil = n.Retter > 0 || Ausstattung.Beste(g.Lebende.Select(l => l.Geher).ToArray(), Teil.Seil) is not null; if (da < 2 || !seil || _bergung.Aussicht(Spaltenweg.MehrereZiehen, opfer.Geher, null, n.TiefeM, Unfallfolge.Schwer) is not var (_, h)) return false;
        Ruhe(g, h, false); if (!opfer.Lebt) return true; Melde(g, "berg.aus_der_spalte", new[] { opfer.Nummer }).Mit(("womit", Spaltenweg.MehrereZiehen), ("meter", n.TiefeM), ("minuten", Math.Max(1, (int)Math.Round((g.Jetzt - n.Seit).TotalMinutes))), ("leute", da)); n.Art = Notart.Liegt; n.AuchDrin.Clear(); n.Versorgt = false; n.Entschieden = false; return true;
    }

    // ---- Hilfe rufen und wer kommt (P13, P151) ---------------------------------------------------------------------------------------------------------

    /// <summary>Hat eine Expedition Funk, haben auch ihre Gruppen ein Handgerät dabei (P176).</summary>
    private bool Funkt(Berggruppe g) => g.Funk || g.Auftrag && Rettung!.Andere.Any(a => a is Lagerhelfer { HatFunk: true });
    /// <summary>Gibt es jemanden, der einen Funkspruch hören könnte?</summary>
    private bool HoertWer(Berggruppe g) => Rettung!.Andere.Any(a => a.HatFunk) || Gruppen.Any(x => !ReferenceEquals(x, g) && x.Funk && x.Not is null && x.Lebende.Any());

    /// <summary>Wo eine Bergrettung ist, hat ab 1998 jede Gruppe ein Telefon dabei. Vorher ruft man von jeder bewirtschafteten Hütte. ANNAHME: Wer anruft, kommt immer durch.</summary>
    private bool KannAnrufen(Berggruppe g) => Rettung is { } r && (r.Regeln.Telefon(r.Dienst) || r.Dienst.Stufe != Rettungsstufe.Niemand && Huettentelefon(g.Feld, g.Jetzt));
    /// <summary>ANNAHME: Eine Hütte höchstens 300 m neben dem Weg zählt, denn dorthin läuft man die paar Minuten. Eine Biwakschachtel und der Winterraum haben keinen Wirt, also auch kein Telefon.</summary>
    private bool Huettentelefon(int feld, DateTime wann)
    {
        if (feld < 0) return false; int m = wann.Month; if (_g.Suedhalbkugel ? m is >= 6 and <= 8 : m is 12 or <= 2) return false;
        foreach (int o in _g.OrteInDerNaehe(_g.X[feld], _g.Y[feld], Rettung!.Regeln.RufweiteM)) if (_g.Orte[o] is { Art: "huette" } h && Math.Abs(h.Z - _g.Z[feld]) <= Rettung.Regeln.RufweiteM / 2 && _welt.Jahr.Steht(o) && !h.Schachtel) return true; return false;
    }
    /// <summary>Die nächste Hütte mit Telefon auf dem Weg hinunter: an welcher Stelle des Wegs, sonst null.</summary>
    private int? HuetteUnterwegs(Weg weg, int ab, DateTime wann) { for (int i = Math.Max(0, ab); i < weg.Stellen.Count; i++) if (Huettentelefon(weg.Stellen[i].FeldBis, wann)) return i; return null; }

    private void Benachrichtige(Berggruppe g, Notlage n)
    {
        if (n.Gemeldet is not null) return; bool jemand = g.Lebende.Any(l => l.Koerper.EntscheidetMit);
        if (jemand && KannAnrufen(g)) { Angerufen(g, g, n); return; }
        if (Funkt(g) && jemand && HoertWer(g))
        {
            double durch = _welt.Jahr.FunkspruchKommtDurch * (V.Lage(g.Feld, g.Jetzt).Sturm ? .5 : 1);          // im Sturm halb so oft (P312, FIX-15 F30)
            for (int i = 0; i < Leiten.Funkversuche; i++) if (_w.Random() < durch) { n.Gemeldet = g.Jetzt; break; }
            if (n.Gemeldet is null) Melde(g, "berg.funk_stumm").Mit(("grund", "niemand_antwortet"), ("fuer", n.Wer)); else { var wer = Helfer(g, n).FirstOrDefault() ?? g.Lebende.First(l => l.Koerper.EntscheidetMit); Melde(g, "berg.hilfe_gerufen", new[] { wer.Nummer }).Mit(("womit", "funk"), ("wer_kommt", Werkommt(g)), ("fuer", n.Wer)); Gesehen(g); n.Entschieden = false; HoerenDavon(g, null); return; }
        }
        if (n.Boten.Count == 0 && n.Angerufen is { } schon && g.Jetzt >= schon) { n.Gemeldet = g.Jetzt; Gesehen(g); n.Entschieden = false; return; }
        foreach (int nr in n.Boten)
        {
            var b = Gruppen[nr]; if (n.Angerufen is { } um && g.Jetzt >= um) { Angerufen(b, g, n); return; }
            if (b.Stand is not (Gruppenstand.Unten or Gruppenstand.AmZiel or Gruppenstand.Gerettet) || !b.Lebende.Any()) continue; var da = b.Jetzt.AddDays(Leiten.Krise.MeldungTage(false, Rettung!.GehtageBisTelefon)); if (g.Jetzt < da) continue;
            n.Gemeldet = g.Jetzt; Gesehen(g); Melde(b, "berg.hilfe_gerufen", new[] { b.Lebende.First().Nummer }).Mit(("womit", "bote"), ("wer_kommt", Werkommt(g)), ("fuer", n.Wer)); n.Entschieden = false; HoerenDavon(g, b); return;
        }
    }

    /// <summary>Der Anruf gilt, auch wenn dem Boten danach selbst etwas passiert ist oder er inzwischen bei einer anderen Gruppe ist, bevor die Gruppe oben so weit war.</summary>
    private void Angerufen(Berggruppe wer, Berggruppe g, Notlage n) { n.Gemeldet = g.Jetzt; Gesehen(g); var bote = wer.Lebende.FirstOrDefault(l => l.Koerper.EntscheidetMit) ?? wer.Lebende.FirstOrDefault() ?? wer.Leute.FirstOrDefault(); if (bote is not null) Melde(wer, "berg.ruft_an", new[] { bote.Nummer }).Mit(("womit", Rettung!.Regeln.Telefon(Rettung.Dienst) ? "telefon" : "huette"), ("wer_kommt", Werkommt(g)), ("fuer", n.Wer)); n.Entschieden = false; HoerenDavon(g, ReferenceEquals(wer, g) ? null : wer); }

    /// <summary>Wer aus derselben Tour ein Funkgerät hat oder unten ist, erfährt, dass oben etwas passiert ist (P54, P178).</summary>
    private void HoerenDavon(Berggruppe g, Berggruppe? bote) { foreach (var x in Gruppen) if (!ReferenceEquals(x, g) && !ReferenceEquals(x, bote) && x.Lebende.Any() && (x.Funk && x.Stand == Gruppenstand.Unterwegs || x.Stand is Gruppenstand.Unten or Gruppenstand.AmZiel)) Melde(x, "berg.unfall_gehoert").Mit(("um_wen", g.Not?.Wer), ("wohin_ort", OrtAn(g.Feld)), ("lebt", g.Not is { } wem ? g.Leute.FirstOrDefault(l => l.Nummer == wem.Wer)?.Lebt : null), ("womit", x.Funk ? "funk" : "erzaehlt")); }

    /// <summary>Die Nachricht ist da. Je nach Gegend und Jahr macht sich jemand auf den Weg, dazu wer sonst am Berg ist und es sich traut.</summary>
    private void Schicke(Berggruppe g, Notlage n)
    {
        var r = Rettung!; var d = r.Dienst; n.Einsatz = true; var ab = n.Gemeldet!.Value; double U((double Von, double Bis) x) => _w.Uniform(x.Von, x.Bis);
        switch (d.Stufe)
        {
            case Rettungsstufe.ZuFuss: n.AmFussAb = n.TruppDraussen ? ab : ab.AddHours(Anfahrt()); break;
            case Rettungsstufe.Selten: n.HubschrauberAb = ab.AddDays(U(r.Regeln.SeltenTage)); break;
            case Rettungsstufe.Schnell: n.HubschrauberAb = ab.AddHours(r.Regeln.BisZumFlug(d, _karte)); break;
            case Rettungsstufe.Bergrettung: n.AmFussAb = n.TruppDraussen ? ab : ab.AddHours(Anfahrt()); n.HubschrauberAb = ab.AddHours(r.Regeln.BisZumFlug(d, _karte)); break;
        }
        if (n.HubschrauberAb is { } hu) n.HubschrauberAb = _u.HubschrauberFrei(hu, ab, _w);
        if (d.AmFuss) { n.Trupp = new int[r.Regeln.TruppLeute]; for (int i = 0; i < n.Trupp.Length; i++) n.Trupp[i] = _w.Choice(i == 0 ? r.Regeln.LeiterPunkte : r.Regeln.TruppPunkte); }
        if (d.Stufe == Rettungsstufe.Niemand) Melde(g, "berg.keine_hilfe").Mit(("grund", "gibt_keine")); else Sage(d.Stufe switch { Rettungsstufe.ZuFuss => "notfall.freiwillige_kommen", Rettungsstufe.Bergrettung => "notfall.bergrettung_kommt", _ => KannHolen(g.Feld) ? "notfall.hubschrauber_kommt" : "notfall.hubschrauber_nicht_bis_hier" }, g, n.Wer);
        var opfer = g.Leute.First(l => l.Nummer == n.Wer); FrageAndere(g, n, opfer);
    }

    private int? _karteNr; private int _karte => _karteNr ??= Notfallregeln.Kartennummer(_g.Ordner); private double? _anfahrt;
    /// <summary>Stunden vom Anruf, bis die Leute dort sind, wo diese Tour losging. Steht nicht in den Daten, von wo sie kommen, gehen sie vom nächsten Ort auf der Karte zu Fuß (RETTUNG Punkt 3).</summary>
    private double Anfahrt()
    {
        if (_anfahrt is { } schon) return schon; var r = Rettung!; int start = Verlauf.Ausgangspunkt; double fuss = 0, hoch = 0;
        if (!r.Regeln.KenntStuetzpunkt(_karte) && Fern is null && start >= 0) { double best = double.MaxValue; foreach (var o in _g.Orte) if (o.Art == "ort" && Meter(o.Feld, start) is var m && m < best) (best, fuss, hoch) = (m, m * r.Regeln.UmwegMal, _g.Z[start] - _g.Z[o.Feld]); }
        return (_anfahrt = r.Regeln.BisZumAusgangspunkt(r.Dienst, _karte, fuss, hoch)).Value;
    }

    /// <summary>Wer am Berg ist und es sich für diesen Menschen traut, kommt. Allein geht keiner.</summary>
    private void FrageAndere(Berggruppe g, Notlage n, Mitglied opfer)
    {
        if (Rettung!.Andere.Count == 0) return; var weg = Hinauf(g, null); if (weg is null) return; double haelt = Haelt(g, n, opfer, g.Lebende);
        foreach (var a in Rettung.Andere) foreach (var h in a.Helfer(this, g, g.Jetzt))
        {
            var schon = Gruppen.Where(x => x.Not is not null).SelectMany(x => x.Not!.Kommen).SelectMany(k => k.Wer).ToHashSet();          // wer schon zu einem anderen unterwegs ist, kann nicht auch hierher
            var aussicht = Entscheidung.Aussicht(haelt * 24, (h.Da - g.Jetzt).TotalHours * 1.5); var gehen = new List<Mitglied>();
            foreach (var m in h.Leute) { if (schon.Contains(m.Nummer)) continue; var p = m.Jetzt(g.Jetzt); if (E.Gefahr(p, Moeglich(weg, g, p)) <= E.GrenzeRettung(p, m.Naehe(n.Wer), Zielgewicht.Normal, aussicht) && aussicht != HilfeAussicht.Keine) gehen.Add(m); }
            if (gehen.Count < 2) continue; n.Kommen.Add((h.Da, gehen.Select(m => m.Nummer).ToArray(), HinGefahr(weg, (h.Da - g.Jetzt).TotalHours))); Sage("notfall.helfer_brechen_auf", g, gehen[0].Nummer, n.Wer);
        }
    }
    // Nach dem Laden hat jede Gruppe ihren eigenen Weg, darum zählen die Felder und nicht, ob es derselbe Eintrag im Speicher ist
    private static bool SelberAufstieg(Weg a, Weg b) => ReferenceEquals(a, b) || a.Stellen.SelectMany(q => q.Glieder, (_, y) => y.Feld).SequenceEqual(b.Stellen.SelectMany(q => q.Glieder, (_, y) => y.Feld));
    private void KommenHelfer(Berggruppe g, Notlage n)
    {
        for (int i = n.Kommen.Count - 1; i >= 0; i--)
        {
            if (n.Kommen[i].Da > g.Jetzt) continue; AusDerTour(g, n.Kommen[i].Wer); var da = n.Kommen[i].Wer.Select(nr => Rettung!.Andere.Select(a => a.Finde(nr)).FirstOrDefault(m => m is not null)).Where(m => m is { Lebt: true } && !Gruppen.Any(x => x.Leute.Any(l => l.Nummer == m.Nummer))).Select(m => m!).ToArray(); double gefahr = n.Kommen[i].Gefahr; n.Kommen.RemoveAt(i); if (da.Length == 0) continue;
            if (gefahr > 0 && _w.Random() < gefahr) { var pech = da[_w.RandInt(0, da.Length - 1)]; _k.Verletze(pech.Koerper, Zustandsart.Beinbruch, Stufe.Schwer); Sage("notfall.helfer_verunglueckt", g, n.Wer); n.Entschieden = false; continue; }
            if (n.Art is Notart.SitzenFest or Notart.Haengt) n.Wieder = g.Jetzt;          // mit den anderen und ihrem Seil versuchen sie es gleich
            g.Leute.AddRange(da); foreach (var m in da) if (Verlauf.Teilnehmer.All(t => t.Kletterer != m.Nummer)) Verlauf.Teilnehmer.Add(new Tourteilnehmer(m.Nummer, m.Wer.Hochtraeger is null ? Tourrolle.Teilnehmer : Tourrolle.Hochtraeger));
            g.Seile.Clear(); g.LetzterKoerper = Koerperstand(g); n.Entschieden = false; Sage("notfall.helfer_da", g, da[0].Nummer, n.Wer);
        }
        // Wer von derselben Tour in Rufweite ist, kommt dazu (P72: Hilfe vom Partner, dann von anderen Gruppen)
        if (n.Art == Notart.Toter || n.Retter > 0) return; int f = g.Feld;
        foreach (var x in Gruppen.ToArray())
        {
            if (ReferenceEquals(x, g) || x.Stand != Gruppenstand.Unterwegs || x.Not is not null || x.Hilfsgang is not null || n.Boten.Contains(x.Nr)) continue;
            // Der Spieler entscheidet selbst, ob er hingeht
            if (FragtHier(x)) { if (n.SpielerWeiss || Math.Abs((x.Jetzt - g.Jetzt).TotalHours) > 2 || !BekommtMit(x, g)) continue; n.SpielerWeiss = true; Melde(x, "berg.hoert_not", new[] { n.Wer }); BieteHilfeAn(x, g, false); continue; }
            if ( !SelberAufstieg(x.Auf, g.Auf) || Math.Abs((x.Jetzt - g.Jetzt).TotalHours) > 2 || Meter(x.Feld, f) > (GibtZeichen(g) ? Rettung!.Regeln.RufweiteM : Rettung!.Regeln.NahM)) continue;
            var mit = x.Lebende.Where(l => l.Koerper.Gehen.Kann == Kann.Selbst && l.Naehe(n.Wer) >= Entscheiden.Naehe.Team && !(l.Spieler && Spielweise != Spielweise.Ueberspringen)).ToArray(); if (mit.Length == 0 || mit.Length != x.Lebende.Count()) continue;
            foreach (var l in mit) { x.Leute.Remove(l); if (ReferenceEquals(x.Fuehrer, l)) x.Fuehrer = null; } g.Leute.AddRange(mit); x.Seile.Clear(); g.Seile.Clear(); g.LetzterKoerper = Koerperstand(g); n.Entschieden = false; Sage("notfall.helfer_da", g, mit[0].Nummer, n.Wer); x.Stand = Gruppenstand.Unten;
        }
    }
    /// <summary>Wer von derselben Tour schon unten war und sie gefunden hat, ist jetzt bei ihnen.</summary>
    private void AusDerTour(Berggruppe g, int[] wer)
    {
        foreach (int nr in wer) if (Gruppen.FirstOrDefault(x => !ReferenceEquals(x, g) && x.Stand is Gruppenstand.Unten or Gruppenstand.AmZiel && x.Lebende.Any(l => l.Nummer == nr)) is { } x)
        {
            var l = x.Leute.First(y => y.Nummer == nr); x.Leute.Remove(l); x.Seile.Clear(); if (ReferenceEquals(x.Fuehrer, l)) x.Fuehrer = null; g.Leute.Add(l); if (x.Leute.Count == 0) { g.Medizin += x.Medizin; g.Funk |= x.Funk; g.ZeltDabei |= x.ZeltDabei; x.Medizin = 0; } g.Seile.Clear(); g.LetzterKoerper = Koerperstand(g); g.Not!.Entschieden = false; if (l.Spieler) g.Not.Versorgt = false; if (g.Not.Art is Notart.SitzenFest or Notart.Haengt) g.Not.Wieder = g.Jetzt; if (nr == wer[0]) Sage("notfall.helfer_da", g, nr, g.Not.Wer);
        }
    }
    /// <summary>ANNAHME: Beim Hinunterbringen wird der Spieler alle vier Stunden neu gefragt.</summary>
    private const double NeuFragenStunden = 4;
    /// <summary>Bekommt eine andere Gruppe derselben Tour mit, dass hier jemand Hilfe braucht (RETTUNG Punkt 1)?</summary>
    private bool BekommtMit(Berggruppe x, Berggruppe g)
    {
        var r = Rettung!.Regeln; double weit = Meter(x.Feld, g.Feld); if (weit <= r.NahM) return true; bool zeichen = GibtZeichen(g); if (zeichen && weit <= r.RufweiteM || Funkt(x) && Funkt(g) && zeichen) return true; bool fernglas = x.Lebende.Any(l => l.Koerper.EntscheidetMit && l.Geher.Ausstattung.Hat("fernglas"));
        return (fernglas && weit <= _welt.Regeln.SichtHoechstensM || zeichen && weit <= r.ZeichenM) && V.Lage(x.Feld, x.Jetzt) is { SchlechteSicht: false, Dunkel: false } && _welt.Sicht.Entfernung(_welt.Sicht.AugenAuf(x.Feld), g.Feld) >= 0;
    }
    /// <summary>Der Spieler ist bei ihm und entscheidet, ob sie ihn zuerst versorgen. Gefragt wird nur, wenn es etwas zu versorgen gibt.</summary>
    private bool FrageVersorgen(Berggruppe g, Notlage n, Mitglied opfer)
    {
        if (n.Versorgt1 is not null || n.Art is Notart.SitzenFest or Notart.InDerSpalte or Notart.Toter || !FragtHier(g) || Helfer(g, n).FirstOrDefault(l => l.Spieler) is not { } ich) return false; var k = opfer.Koerper; bool wunde = Verletzt(k) >= 1, krank = Koerperregeln.HatOedem(k) || k.Hoehenkrankheit >= 46; if (!wunde && !(krank && g.Medizin > 0)) return false;
        V.Vergiss(); var p = ich.Jetzt(g.Jetzt); double gefahr = E.Gefahr(p, Dabei(g, V.Bleiben(new[] { ich }, g.Feld, g.Jetzt, 1)[0])), grenze = E.GrenzeRettung(p, ich.Naehe(opfer.Nummer), ich.Ziel); var m = new List<Notwahl> { new(Nothandlung.Versorgen, gefahr, grenze, wunde ? .75 : .1, 0), new(Nothandlung.OhneVersorgen, 0, grenze, 0, 0) };
        _notOffen = (g, m); Notfrage = new Notfallfrage(g, ich, opfer, Entscheidung.Aussicht(Haelt(g, n, opfer, g.Lebende) * 24, 24), m, 0) { Schritt = Einsatzschritt.Versorgen }; return true;
    }
    private double Meter(int a, int b) { double x = (double)_g.X[a] - _g.X[b], y = (double)_g.Y[a] - _g.Y[b], z = (double)_g.Z[a] - _g.Z[b]; return Math.Sqrt(x * x + y * y + z * z); }

    /// <summary>Der Hubschrauber fliegt nur bei Tag und passendem Wetter, nur bis zu seiner Höhe, und wo er nicht am Seil holen kann, muss er landen können.</summary>
    private bool HubschrauberHolt(Berggruppe g, Notlage n, Mitglied opfer)
    {
        if (n.HubschrauberAb is not { } ab || g.Jetzt < ab || !KannHolen(g.Feld) || n.Art == Notart.InDerSpalte && !Rettung!.Dienst.AmSeil) return false;
        if (!Notfallregeln.Fliegt(V.Lage(g.Feld, g.Jetzt))) { if (!n.FlugWartet) { bool nacht = V.Lage(g.Feld, g.Jetzt).Dunkel; Melde(g, "berg.hubschrauber_wartet").Mit(("grund", nacht ? "nacht" : "wetter"), ("bis_uhr", nacht ? Morgen(g).TimeOfDay.TotalHours : null)); } n.FlugWartet = true; return false; }
        // Wer nicht mehr weiterkommt, fliegt mit. Sitzen alle fest, werden alle geholt. ANNAHME: zwei Leute je Flug, ein Flug dauert eine halbe Stunde
        var wer = n.Art == Notart.SitzenFest ? g.Lebende.ToList() : Opfer(g, n).Where(l => l.Lebt).ToList(); int fluege = (wer.Count + 1) / 2; n.Fluege += fluege; Ruhe(g, .5 * fluege, false); wer.RemoveAll(l => !l.Lebt); if (wer.Count == 0) return true;
        Melde(g, "berg.hubschrauber_da").Mit(("leute", wer.Count), ("stunden", Math.Max(1, (int)Math.Round((g.Jetzt - n.Seit).TotalHours)))); Sage("notfall.abgeholt", g, opfer.Nummer); InSicherheit(g, n, wer); return true;
    }
    private bool KannHolen(int feld) => Rettung!.Regeln.KannHolen(Rettung.Dienst, _g.Z[feld], _g.Steil[feld], _karte);

    /// <summary>Diese Leute sind gerettet und verlassen den Berg. Wer noch selbst gehen kann, geht hinunter.</summary>
    private void InSicherheit(Berggruppe g, Notlage n, List<Mitglied> wer)
    {
        Bezahle(g, n, true); Dankt(g, n, wer); WiederDa(g, wer); g.Not = null; g.Hilflos = null; var v = g; if (g.Lebende.Any(l => !wer.Contains(l))) { v = Spalte(g, wer); g.Suche = null; if (!g.Abwaerts) KehreUm(g, "unfall"); g.NeuEntscheiden = true; g.Anlass = Lagenart.Abstieg; g.OhneFortschritt = 0; }
        v.Not = null; v.Suche = null; v.Stand = Gruppenstand.Gerettet; foreach (var l in wer) { Melde(v, "berg.gerettet", new[] { l.Nummer }).Mit(Not(g, n, l)).Mit(("womit", n.Fluege > 0 ? "hubschrauber" : "andere_gruppe")); Geholt(v, l); Gemuet.NachTour(l.Gemuet, l.Wesen, l.Ziel >= Zielgewicht.Gross); }
    }
    private void Bezahle(Berggruppe g, Notlage n, bool gerettet)
    {
        if (!n.Einsatz || Rettung!.Dienst.Stufe == Rettungsstufe.Niemand) return; n.Einsatz = false;
        // Auch ein vergeblicher Einsatz kostet, aber nicht jeder neue Ruf: Erholt er sich immer wieder, bevor jemand da ist, ist das derselbe Einsatz (WM-FUNDE V F3)
        if (n.Retter == 0 && n.Fluege == 0) { if (g.UmsonstGerufen.Contains(n.Wer) || g.UmsonstGerufen.Contains(SucheBezahlt)) return; g.UmsonstGerufen.Add(n.Wer); }
        // Hat dieselbe Rettung sie vorher gesucht, ist der Einsatz schon bezahlt, es kommen nur noch die Flüge dazu (5E N10)
        double kosten = Rettung.Dienst.Kosten(n.Fluege); if (g.UmsonstGerufen.Remove(SucheBezahlt)) kosten = Math.Max(0, kosten - Rettung.Dienst.Kosten(0));
        Rettung.Bezahlt?.Invoke(new(DateOnly.FromDateTime(g.Jetzt), Rettung.Dienst.Region, Rettung.Dienst.Stufe, n.Fluege, kosten, new[] { n.Wer }, gerettet, n.RetterVerletzt)); }

    // ---- Der Trupp steigt auf (P151) ---------------------------------------------------------------------------------------------------------------------

    /// <summary>Der Weg vom Fuß bis zu ihnen, so wie ihn zwei Leute vorfinden.</summary>
    private sealed record Aufstieg(double Stunden, double Schlimm, double Schlimmstes, double Summe, bool Nacht);

    /// <summary>Ein gewöhnliches Team der Rettung, alle Fähigkeiten gleich. ANNAHME: P151 nennt nur die Summe der Punkte.</summary>
    private Mitglied[] Retter(Notlage n)
    {
        var teile = new[] { Teil.Seil, Teil.Steigeisen, Teil.Pickel, Teil.Eisgeraete, Teil.Helm, Teil.Felssicherung, Teil.Steigklemmen, "biwaksack" };
        return Enumerable.Range(0, Math.Min(2, n.Trupp.Length)).Select(i => { int p = n.Trupp[i]; var kl = new Kletterer { Nummer = -200 - i, Geburtstag = new DateOnly(_welt.Jahr.Jahr - 32, 1, 1), Koennen = Enumerable.Range(0, 10).Select(f => (byte)(p / 10 + (f < p % 10 ? 1 : 0))).ToArray() }; return new Mitglied(new Geher(kl, new Koerper(kl, _k), Ausstattung.Neueste(_welt.Jahr, teile)) { KenntWeg = true }, Wesen.Keines); }).ToArray();
    }

    /// <param name="wer">null für zwei gewöhnliche Leute, die den Weg kennen.</param>
    private Aufstieg? Hinauf(Berggruppe g, Mitglied[]? wer)
    {
        wer ??= Retter(new Notlage { Wer = 0, Seit = g.Jetzt, Trupp = new[] { 50, 50 } }); var weg = g.Abwaerts ? g.Weg.Zurueck() : g.Auf; return Hinauf(g, wer, weg, g.Abwaerts ? weg.Stellen.Count - g.Stelle : g.Stelle);
    }
    /// <summary>
    /// Von oben: auf dem leichten Weg zum Gipfel und dann am Seil zu ihnen hinunter. ANNAHME, das Konzept sagt nur, dass der Trupp hochsteigt: So holten Bergretter Leute aus großen Wänden. Abgelassen wird mit 150 m je Stunde.
    /// </summary>
    private Aufstieg? VonOben(Berggruppe g, Mitglied[] wer)
    {
        if (g.NurHin || g.NurHinunter || g.Abwaerts && !g.Umgekehrt) return null; var weg = g.Ab.Zurueck(); int gipfel = g.Auf.Stellen[^1].FeldBis; if (Hinauf(g, wer, weg, weg.Stellen.Count) is not { } a) return null;
        return a with { Stunden = a.Stunden + Meter(weg.Stellen[^1].FeldBis, gipfel) / 2000 + Math.Max(0, _g.Z[gipfel] - _g.Z[g.Feld]) / Rettung!.Regeln.SteilMJeStunde };          // endet der leichte Weg nicht genau über ihnen, gehen sie oben mit 2 km je Stunde hinüber
    }
    /// <summary>Kann ein Hubschrauber sie oben absetzen, sparen sie sich den Weg hinauf und müssen nur noch hinunter zu ihnen (RETTUNG Punkt 3, so 1972 an der Nose).</summary>
    private Aufstieg? VomHubschrauber(Berggruppe g, Notlage n)
    {
        if (g.NurHin || g.NurHinunter || g.Abwaerts && !g.Umgekehrt || n.HubschrauberAb is not { } ab || g.Jetzt < ab) return null; int gipfel = g.Auf.Stellen[^1].FeldBis; var r = Rettung!; if (!r.Dienst.Hubschrauber || _g.Z[gipfel] > r.Dienst.HubschrauberBisM || !Notfallregeln.Fliegt(V.Lage(gipfel, g.Jetzt)) || _g.Z[gipfel] <= _g.Z[g.Feld]) return null;
        int f = gipfel; if (_g.Steil[f] > r.Regeln.LandenBisGrad) { f = -1; foreach (int x in _g.Nachbarn(gipfel)) if (_g.Steil[x] <= r.Regeln.LandenBisGrad) f = x; if (f < 0 && !r.Dienst.AmSeil) return null; } return new(r.Regeln.AbsetzenStunden + (_g.Z[gipfel] - _g.Z[g.Feld]) / r.Regeln.SteilMJeStunde, 0, 0, 9, false);
    }
    private Aufstieg? Hinauf(Berggruppe g, Mitglied[] wer, Weg weg, int bis)
    {
        double h = 0, heil = 1, stueck = 1, schlimm = 0, summe = 9; bool nacht = false; var (_, dunkel) = V.Hell(g.Jetzt);
        for (int i = 0; i < bis; i++)
        {
            var st = weg.Stellen[i]; var b = V.Stelle(wer, st, Technik.Ueblich, g.Jetzt) ?? V.Stelle(wer, st, Technik.Haken, g.Jetzt); if (b is null) return null; h += b.Stunden; double c = b.Schlimm.Max(); heil *= 1 - c; stueck *= 1 - c; schlimm = Math.Max(schlimm, 1 - stueck); if (st.Ort >= 0) stueck = 1; foreach (var s in b.Summe) if (s is { } x) summe = Math.Min(summe, x); nacht |= g.Jetzt.AddHours(h) > dunkel;
        }
        return new(h, 1 - heil, schlimm, summe, nacht && h < 14);
    }
    /// <summary>
    /// Auch wer aus einem anderen Lager oder Team kommt, kann auf dem Weg verunglücken, mit derselben Chance, mit der er vorher gerechnet hat (RETTUNG Punkt 4). ANNAHME: Es zählt der Teil des Wegs, den er gehen muss, und wie beim Trupp bricht sich einer das Bein, und die anderen bringen zuerst ihn zurück.
    /// </summary>
    private static double HinGefahr(Aufstieg weg, double stunden) => weg.Stunden <= 0 ? 0 : weg.Schlimm * Math.Clamp(stunden / weg.Stunden, 0, 1);
    private Moeglichkeit Moeglich(Aufstieg a, Berggruppe g, Person p) => new(Was.Weiter) { ZumZiel = false, Stunden = a.Stunden, Chance = a.Schlimmstes, Summe = a.Summe >= 9 ? null : a.Summe, Wetter = Vorausschau.Grob(V.Lage(g.Feld, g.Jetzt)), Nacht = a.Nacht, Rueckweg = 2 };

    private void TruppKommt(Berggruppe g, Notlage n)
    {
        var r = Rettung!; if (n.Retter > 0 || n.AmFussAb is not { } fuss || g.Jetzt < fuss) return;
        if (n.TruppOben is { } oben) { if (g.Jetzt < oben) return; n.TruppOben = null; Dazu(); return; }
        // Sind sie schon unter der Route, geht der Trupp nur noch zu ihnen hin
        if (AmFussDerRoute(g)) { if (Hinauf(g, null) is { Stunden: > .25 } h && !n.TruppDraussen) n.TruppOben = fuss.AddHours(h.Stunden) > g.Jetzt ? fuss.AddHours(h.Stunden) : g.Jetzt.AddHours(.25); else Dazu(); return; } if (!r.Dienst.SteigtHoch || g.Jetzt < n.TruppWieder) return;
        // Kann ihn ein Hubschrauber hier holen, warten sie darauf bis zum nächsten Tag. Sonst geht der Trupp los, sobald es für ihn sicher genug ist
        var lage = V.Lage(g.Feld, g.Jetzt); if (KannHolen(g.Feld) && (g.Jetzt - fuss).TotalHours < 24) return; if (lage.Dunkel) { n.TruppWieder = Morgen(g); return; }
        n.TruppWieder = Morgen(g); var trupp = Retter(n); var unten = Hinauf(g, trupp); var oberhalb = VonOben(g, trupp); if (VomHubschrauber(g, n) is { } luft && (oberhalb is null || luft.Stunden < oberhalb.Stunden)) oberhalb = luft; var chef = trupp[0].Jetzt(g.Jetzt); if (Besser(unten, oberhalb) is not { } a) { Sage("notfall.trupp_kommt_nicht_hin", g, n.Wer); n.TruppWieder = g.Jetzt.AddDays(3); return; }
        var opfer = g.Leute.First(l => l.Nummer == n.Wer); var leiter = chef; var aussicht = Entscheidung.Aussicht(Haelt(g, n, opfer, g.Lebende) * 24, a.Stunden * 1.5);
        if (aussicht == HilfeAussicht.Keine || E.Gefahr(leiter, Moeglich(a, g, leiter)) > E.GrenzeRettung(leiter, Entscheiden.Naehe.Fremder, Zielgewicht.Normal, aussicht)) { if (!n.TruppWartet) Sage("notfall.trupp_wartet", g, n.Wer); n.TruppWartet = true; return; }
        if (_w.Random() < a.Schlimm) { n.RetterVerletzt++; n.TruppWieder = g.Jetzt.AddDays(2); Sage("notfall.trupp_verunglueckt", g, n.Wer); return; }           // sie bringen zuerst ihren eigenen Mann hinunter
        n.TruppWartet = false; n.TruppOben = g.Jetzt.AddHours(a.Stunden + 14 * Math.Floor(a.Stunden / r.Regeln.StundenAmTag)); Sage("notfall.trupp_steigt_auf", g, n.Wer);
        // Trauen sie sich beide Wege, nehmen sie den schnelleren, sonst den weniger gefährlichen
        Aufstieg? Besser(Aufstieg? x, Aufstieg? y) { if (x is null || y is null) return x ?? y; double G(Aufstieg w) => E.Gefahr(chef, Moeglich(w, g, chef)); bool T(Aufstieg w) => G(w) <= E.GrenzeRettung(chef, Entscheiden.Naehe.Fremder, Zielgewicht.Normal, HilfeAussicht.Gering); return T(x) && T(y) ? x.Stunden <= y.Stunden ? x : y : G(y) < G(x) ? y : x; }
        void Dazu() { n.Retter = Math.Max(1, r.Regeln.TruppLeute - n.RetterVerletzt); n.Unterwegs = n.Art != Notart.InDerSpalte; n.BisStelle = int.MaxValue; n.Entschieden = true; Melde(g, "berg.rettung_da").Mit(("womit", "zu_fuss"), ("leute", n.Retter), ("stunden", Math.Max(1, (int)Math.Round((g.Jetzt - n.Seit).TotalHours)))); }
    }
    /// <summary>Kommt auf dem Weg hinunter keine Kletterei mehr?</summary>
    private bool AmFussDerRoute(Berggruppe g) { var (weg, ab) = Hinab(g); for (int i = ab; i < weg.Stellen.Count; i++) if (weg.Stellen[i].Klettern) return false; return true; }
    private (Weg Weg, int Ab) Hinab(Berggruppe g) => g.Abwaerts ? (g.Weg, g.Stelle) : (Rueckzug(g), g.Auf.Stellen.Count - g.Stelle);

    // ---- Hinunterbringen (P72) ---------------------------------------------------------------------------------------------------------------------------

    private DateTime _schneeTag;
    /// <summary>Kann er noch gehen oder abseilen, reicht einer, der ihn führt und sichert, halb so schnell wie sonst (P72, P322). Sonst wird er getragen, gezogen oder abgelassen.</summary>
    private Transport? Bringe(Stelle st, bool hilftMit, IReadOnlyList<Mitglied> opfer) => opfer.Count > 0 && opfer.All(m => m.Lebt && !m.Hilflos && m.Koerper.Gehen.Kann != Kann.GehtNicht && (!st.Klettern || m.Koerper.KannAbseilen)) ? new(1, Rettung!.Regeln.GehtMit(st.Minuten / 60)) : Bringe(st, hilftMit);
    private Transport? Bringe(Stelle st, bool hilftMit) => Rettung!.Regeln.Bringe(Rettung.Regeln.Gelaendeart(_u, st, DateOnly.FromDateTime(_schneeTag)), _g.Z[st.FeldVon], st.Hoehenmeter, st.Minuten / 60, hilftMit);

    /// <summary>Was es braucht, ihn von hier hinunterzubringen.</summary>
    /// <param name="Bis">Stelle auf dem Weg hinunter, an der sie aufhören können.</param>
    private readonly record struct Hinunterblick(bool Geht, double Stunden, int Helfer, int Bis);
    /// <param name="abholen">Nur bis dorthin, wo ihn ein Hubschrauber holen kann.</param>
    private Hinunterblick Hinunter(Berggruppe g, IReadOnlyList<Mitglied> wer, bool hilftMit, bool abholen)
    {
        int opfer = Math.Max(1, wer.Count);
        _schneeTag = g.Jetzt; var (weg, ab) = Hinab(g); int letzte = -1; for (int i = ab; i < weg.Stellen.Count; i++) if (weg.Stellen[i].Klettern) letzte = i; double h = 0; int helfer = 0; bool da = Rettung!.Dienst.AmFuss && g.Not?.AmFussAb is { } f && f <= g.Jetzt;
        for (int i = ab; i < weg.Stellen.Count; i++)
        {
            if (abholen && i > ab && KannHolen(weg.Stellen[i].FeldVon)) return new(true, h, helfer, i); if (Bringe(weg.Stellen[i], hilftMit, wer) is not { } t) return new(false, 0, 99, i);
            h += t.Stunden; helfer = Math.Max(helfer, t.Helfer * opfer - (da && i > letzte ? Rettung.Regeln.TruppLeute : 0));
        }
        return new(!abholen, h, helfer, weg.Stellen.Count);
    }

    /// <summary>Ein Stück weiter hinunter mit ihm. Wer hilft, bewegt sich selbst mit den normalen Regeln und Gefahren, der Rest der Zeit ist Arbeit am Seil oder an der Trage.</summary>
    private void BringeWeiter(Berggruppe g, Notlage n)
    {
        if (!g.Abwaerts) KehreUm(g, "unfall"); void Halt() { n.Unterwegs = false; n.Selbst = false; n.BisStelle = int.MaxValue; n.Entschieden = false; n.Wieder = g.Jetzt; if (n.Art == Notart.Toter) { Sage("notfall.toter_bleibt", g, n.Wer); g.Not = null; g.NeuEntscheiden = true; g.Anlass = Lagenart.Abstieg; } }
        if (g.Stelle >= n.BisStelle) { Halt(); return; } var lage = V.Lage(g.Feld, g.Jetzt); if (lage.Schlimm || lage.Dunkel && n.Retter == 0) { Ruhe(g, Math.Clamp((Morgen(g) - g.Jetzt).TotalHours, .5, lage.Dunkel ? 9 : 4), true); return; }
        var helfer = Helfer(g, n); var opfer = Opfer(g, n); if (n.Selbst && (opfer.Any(l => l.Koerper.Gehen.Kann == Kann.GehtNicht || l.Hilflos) || opfer.Count == 0)) { n.Unterwegs = n.Selbst = false; n.Entschieden = false; return; }
        if (n.Selbst && opfer.Any(l => l.Koerper.Energie < Rettung!.Regeln.HelferEnergieAb)) { double vorher = opfer.Min(l => l.Koerper.Energie); Ruhe(g, 8, true); if (opfer.Where(l => l.Lebt).Select(l => l.Koerper.Energie).DefaultIfEmpty(0).Min() <= vorher + .5) Halt(); return; }
        if (n.Retter == 0 && helfer.Any(l => l.Koerper.Energie < Rettung!.Regeln.HelferEnergieAb)) { double vorher = helfer.Min(l => l.Koerper.Energie); Ruhe(g, 8, true); if (helfer.Where(l => l.Lebt).Select(l => l.Koerper.Energie).DefaultIfEmpty(0).Min() <= vorher + .5) Halt(); return; }
        var st = g.Naechste; _schneeTag = g.Jetzt; var held = g.Leute.First(l => l.Nummer == n.Wer); if (Bringe(st, held.Lebt && HilftMit(held), opfer) is not { } t || n.Retter == 0 && !n.Selbst && helfer.Count < Math.Min(t.Helfer * opfer.Count, 99)) { if (n.Retter == 0 && FreiwilligeDa(g, n)) { n.Retter = Rettung!.Regeln.TruppLeute; Melde(g, "berg.rettung_da").Mit(("womit", "freiwillige"), ("leute", n.Retter), ("stunden", Math.Max(1, (int)Math.Round((g.Jetzt - n.Seit).TotalHours)))); } else { Ruhe(g, .5, false); Halt(); } return; }
        n.Geholfen = true; var (tag, uhr) = Vorausschau.Zeit(g.Jetzt); double dauer = t.Stunden; var danach = new List<Action>(); var gebraucht = new double[helfer.Count];
        for (int i = 0; i < helfer.Count;)
        {
            int k = helfer.Count - i == 3 ? 3 : Math.Min(2, helfer.Count - i); var seil = helfer.GetRange(i, k); var b = V.Stelle(seil, st, Technik.Ueblich, g.Jetzt, true, null, false, g.Neuland);
            if (b is not null) { var koerper = seil.Select(x => x.Geher).ToArray(); var e = b.Abseilen ? _u.SeileAb(koerper, st, tag, uhr, _w) : _u.Versuche(koerper, st, b.Wie, tag, uhr, _w); if (e.Ausgang != Ausgang.NichtMoeglich) { Schreibe(g, st, seil, b.Wie, b.Abseilen, e with { Ausgang = Ausgang.Geschafft }, e.Stunden); Trage(g, seil, e.Stuecke, danach); for (int j = 0; j < k; j++) gebraucht[i + j] = e.Stunden; dauer = Math.Max(dauer, e.Stunden); } }
            i += k;
        }
        for (int i = 0; i < helfer.Count; i++) if (helfer[i].Lebt && dauer - gebraucht[i] > .02) Arbeitet(helfer[i], dauer - gebraucht[i]);
        foreach (var m in opfer) if (m.Lebt) { var e = _u.Warte(new[] { m.Geher }, g.Feld, tag, uhr, dauer, _w); int vorher = Verletzt(m.Koerper); foreach (var x in e.Stuecke[0].Unfaelle) _k.Verunglueckt(m.Koerper, x, _w, Meldungen, m.Geher.Ausstattung.Hat(Teil.Helm)); if (m.Lebt) _k.Raste(m.Koerper, dauer, new Rastplatz(Platzart.OhneSchutz, m.Geher.Ausstattung.Hat("biwaksack")), Um(g.Feld, g.Jetzt), _w, Meldungen); Unfaelle(g, m, e.Stuecke[0].Unfaelle, vorher, danach); }
        Vor(g, dauer); foreach (var d in danach) d(); foreach (var l in g.Lebende.ToArray()) if (l.Karte is { } ka) ka.Geklettert(st.Glieder.Select(y => y.Feld)); g.Seile.Clear(); g.Stelle++; g.OhneFortschritt = 0;
        // An jedem Platz und alle vier Stunden kann der Spieler neu entscheiden, ob es so weitergeht
        if (n.TraegtSeit == default) n.TraegtSeit = g.Jetzt; if (n.Unterwegs && !n.Selbst && n.Art != Notart.Toter && g.Stelle < g.Weg.Stellen.Count && FragtHier(g) && Helfer(g, n).Any(l => l.Spieler) && (g.Jetzt - n.TraegtSeit).TotalHours >= NeuFragenStunden) { n.TraegtSeit = default; n.Unterwegs = false; n.Entschieden = false; n.Wieder = g.Jetzt; }

        void Arbeitet(Mitglied l, double h)
        {
            double z = _g.Z[g.Feld]; _k.Bewege(l.Koerper, new Stueck { Kletterer = l.Nummer, Tag = tag, Uhr = uhr, Stunden = h, FeldVon = g.Feld, FeldBis = g.Feld, HoeheVon = z, HoeheBis = z, Art = Stueckart.Gehen, LastAnteil = 1, FertigeSpur = true }, Um(g.Feld, g.Jetzt), _w, Meldungen, l.Geher.Ausstattung.Hat(Teil.Helm));
            var e = _u.Warte(new[] { l.Geher }, g.Feld, tag, uhr, h, _w); int vorher = Verletzt(l.Koerper); foreach (var x in e.Stuecke[0].Unfaelle) _k.Verunglueckt(l.Koerper, x, _w, Meldungen, l.Geher.Ausstattung.Hat(Teil.Helm)); Unfaelle(g, l, e.Stuecke[0].Unfaelle, vorher, danach);
        }
    }
    private bool FreiwilligeDa(Berggruppe g, Notlage n) => Rettung!.Dienst.AmFuss && n.AmFussAb is { } f && f <= g.Jetzt && AmFussDerRoute(g);

    // ---- Wer was tut (P170, Helfen) --------------------------------------------------------------------------------------------------------------------------

    /// <summary>Wie viele Tage er noch durchhält, so wie es der einschätzt, der sich damit am besten auskennt.</summary>
    private double Haelt(Berggruppe g, Notlage n, Mitglied opfer, IEnumerable<Mitglied> wer)
    {
        var alle = g.Lebende.ToList(); int i = alle.IndexOf(opfer); if (i < 0) return 0; var (_, plaetze, _, _) = V.Nachtlager(alle, g.Feld, g.Zelt, g.Jetzt);
        return Rettung!.Regeln.Schaetzt(_k.HaeltNochTage(opfer.Koerper, _g.Z[g.Feld], plaetze[i].Kaelte, opfer.Rationen), wer.Select(l => l.Koerper.Koennen(Faehigkeit.Ueberleben)).DefaultIfEmpty(5).Max(), n.Irrtum);
    }

    /// <summary>
    /// Sie überlegen, was sie tun: ihn hinunterbringen, bei ihm bleiben, Hilfe holen oder gehen. Jeder macht, was am meisten hilft und unter seiner Grenze für diesen Menschen liegt. Falsch heißt, der Spieler ist gefragt.
    /// </summary>
    private bool EntscheideNot(Berggruppe g, Notlage n, Mitglied opfer)
    {
        n.Entschieden = true; n.Wieder = Morgen(g) is var mo && mo > g.Jetzt.AddHours(12) ? g.Jetzt.AddHours(12) : mo; var helfer = Helfer(g, n); if (helfer.Count == 0) return true; if (FragtSpieler(helfer)) V.Vergiss();
        var r = Rettung!; var d = r.Dienst; var liegen = Opfer(g, n); bool mithilft = HilftMit(opfer), spalte = n.Art == Notart.InDerSpalte; var ganz = spalte ? new Hinunterblick(false, 0, 99, 0) : Hinunter(g, liegen, mithilft, false); var ab = spalte ? ganz : Hinunter(g, liegen, mithilft, true);
        double haelt = Haelt(g, n, opfer, helfer), tag = r.Regeln.StundenAmTag; var (weg, an) = Hinab(g);
        // Hilfe von außen: wie lange, bis sie Bescheid wissen, und wie lange, bis jemand hier oder am Treffpunkt sein kann
        bool kannRufen = d.Stufe != Rettungsstufe.Niemand || r.Andere.Count > 0, funk = Funkt(g) && HoertWer(g) || KannAnrufen(g), holtHier = d.Hubschrauber && KannHolen(g.Feld) && (!spalte || d.AmSeil); double plan = (g.Abwaerts ? g.Plan.StundenAb[Math.Min(g.Stelle, g.Plan.StundenAb.Length - 1)] : g.PlanZurueck!.StundenAb[Math.Min(an, g.PlanZurueck.StundenAb.Length - 1)]);
        double[] Rest() => g.Abwaerts ? g.Plan.StundenAb : g.PlanZurueck!.StundenAb; double BisHuette(int i) { var s = Rest(); return Math.Max(0, plan - (i + 1 < s.Length ? s[i + 1] : 0)); }
        double melden = n.Gemeldet is not null || funk ? 0 : HuetteUnterwegs(weg, an, g.Jetzt) is { } hu ? BisHuette(hu) / tag : plan / tag + Leiten.Krise.MeldungTage(false, r.GehtageBisTelefon), kommt = d.Stufe switch { Rettungsstufe.Selten => 2, Rettungsstufe.Schnell => r.Regeln.BisZumFlug(d, _karte) / 24, Rettungsstufe.Bergrettung => Math.Min(holtHier ? r.Regeln.BisZumFlug(d, _karte) : 99, Anfahrt()) / 24, _ => Anfahrt() / 24 }, aussen = !kannRufen ? double.PositiveInfinity : holtHier || d.AmFuss && AmFussDerRoute(g) ? melden + kommt : ab.Geht && d.Hubschrauber && helfer.Count >= ab.Helfer ? Math.Max(ab.Stunden / tag, melden + kommt) : d.SteigtHoch || r.Andere.Count > 0 ? melden + kommt + plan * 2 / tag : double.PositiveInfinity;
        if (n.TruppOben is { } to) aussen = Math.Max(0, (to - g.Jetzt).TotalDays); if (n.HubschrauberAb is { } ha && holtHier) aussen = Math.Max(.3, (ha - g.Jetzt).TotalDays);
        bool genug = ganz.Geht && helfer.Count >= ganz.Helfer; var selbst = genug ? Entscheidung.Aussicht(haelt, ganz.Stunden / tag) : HilfeAussicht.Keine; var fremd = double.IsInfinity(aussen) ? HilfeAussicht.Keine : Entscheidung.Aussicht(haelt, aussen); var aussicht = selbst < fremd ? selbst : fremd;

        // Was sich jeder traut
        var x = helfer.Select(l =>
        {
            var p = l.Jetzt(g.Jetzt); var nah = l.Naehe(opfer.Nummer); double grenze = E.GrenzeRettung(p, nah, l.Ziel, aussicht == HilfeAussicht.Keine ? HilfeAussicht.Gut : aussicht); var zurueck = AlleinZurueck(g, l); double gehen = zurueck is null ? 100 : E.Gefahr(p, zurueck); var wetter = Vorausschau.Grob(V.Lage(g.Feld, g.Jetzt));
            var b = V.Bleiben(new[] { l }, g.Feld, g.Jetzt, 24); var bleib = new Moeglichkeit(Was.Biwak) { ZumZiel = false, Chance = b[0], Wetter = wetter, Rueckweg = (zurueck?.Rueckweg ?? 1) * Math.Clamp((l.Koerper.Energie + 3 * Math.Min(0, NachtBringt(g, g.Lebende.ToList(), g.Lebende.ToList().IndexOf(l)))) / Math.Max(1, l.Koerper.Energie), .01, 1), VorratKnapp = l.Rationen < 1 }; double bleiben = E.Gefahr(p, bleib), tragen = 100;     // ob er morgen selbst noch hinunterkommt, wenn er hier bleibt
            if (ganz.Geht || ab.Geht) { var stueck = V.Stueck(new[] { l }, weg, an, Technik.Gesichert, g.Jetzt, true, g.Zelt) ?? V.Stueck(new[] { l }, weg, an, Technik.Ueblich, g.Jetzt, true, g.Zelt); if (stueck is not null) tragen = E.Gefahr(p, new Moeglichkeit(Was.Umkehren) { ZumZiel = false, Chance = 1 - (1 - stueck.Schlimm[0]) * (1 - stueck.Draussen), Summe = stueck.Summe[0], Wetter = stueck.Wetter, Rueckweg = Math.Min(9, l.Koerper.Energie / Math.Max(.01, 2 * stueck.Energie[0])) }); }
            return (L: l, Naehe: nah, Grenze: grenze, Tragen: tragen, Bleiben: bleiben, Gehen: gehen, Bleibt: aussicht == HilfeAussicht.Keine ? E.BleibtBeiIhm(p, nah, l.Ziel, bleib) : bleiben <= grenze, Traegt: tragen <= grenze);
        }).ToList();

        // Der Spieler entscheidet für sich selbst
        int sp = x.FindIndex(y => y.L.Spieler); if (sp >= 0 && Spielweise != Spielweise.Ueberspringen && n.Wahl is null)
        {
            var y = x[sp]; var m = new List<Notwahl>(); if (genug) m.Add(new(Nothandlung.Hinunterbringen, y.Tragen, y.Grenze, ganz.Stunden, ganz.Helfer)); else if (ab.Geht && helfer.Count >= ab.Helfer) m.Add(new(Nothandlung.Hinunterbringen, y.Tragen, y.Grenze, ab.Stunden, ab.Helfer));
            m.Add(new(Nothandlung.Dableiben, y.Bleiben, y.Grenze, haelt * 24, 0)); m.Add(new(kannRufen && n.Gemeldet is null && !funk && n.Boten.Count == 0 ? Nothandlung.HilfeHolen : Nothandlung.Weggehen, y.Gehen, y.Grenze, plan, 0)); int rat = m[0].Was == Nothandlung.Hinunterbringen && y.Traegt ? 0 : m.FindIndex(z => z.Was == (kannRufen && helfer.Count == 1 && m[^1].Was == Nothandlung.HilfeHolen && y.Gehen <= y.Grenze || !y.Bleibt ? m[^1].Was : Nothandlung.Dableiben));
            // Neben dem, was er tut, kann er ihm eine seiner Flaschen geben. Danach wird er wieder gefragt
            if (BrauchtLuft(g, opfer) && y.L.Koerper.Sauerstoff.Summe > 0) m.Add(new(Nothandlung.SauerstoffGeben, y.Bleiben, y.Grenze, 0, 0));
            _notOffen = (g, m); Notfrage = new Notfallfrage(g, y.L, opfer, aussicht, m, rat); n.Entschieden = false; return false;
        }
        var wahl = n.Wahl; n.Wahl = null; if (sp >= 0 && wahl is { } wa) { var y = x[sp]; x[sp] = y with { Traegt = wa == Nothandlung.Hinunterbringen, Bleibt = wa is Nothandlung.Hinunterbringen or Nothandlung.Dableiben }; }

        // 1. Selbst hinunterbringen, wenn genug mitmachen und es sich ausgeht. Ohne Hilfe von außen auch bei geringer Aussicht
        int tragen_ = x.Count(y => y.Traegt); bool reicht = ganz.Geht && tragen_ >= ganz.Helfer && Leiten.Krise.HilfeVonAussen(false, Bergegelaende.Steil, _g.Z[g.Feld], 99, ganz.Stunden / tag, haelt, mithilft).Grund == VonAussen.SchaffenEsSelbst;
        if (reicht || ganz.Geht && tragen_ >= ganz.Helfer && selbst != HilfeAussicht.Keine && fremd >= selbst) { Los(int.MaxValue, ganz.Helfer); return true; }
        // 2. Bis dorthin, wo ihn jemand holen kann. Wer dafür nicht gebraucht wird, holt Hilfe
        if (kannRufen && !holtHier && d.Hubschrauber && ab.Geht && tragen_ >= ab.Helfer && fremd != HilfeAussicht.Keine) { Boten(Math.Max(ab.Helfer, 1)); Los(ab.Bis, ab.Helfer); return true; }
        // 3. Hilfe holen. Es gehen die Schnellsten, einer bleibt bei ihm, wenn er sich das traut
        if (kannRufen && fremd != HilfeAussicht.Keine) Boten(1);
        // 4. Wer es sich hier nicht mehr traut, geht. Gibt es keine Aussicht mehr, bleiben nur Team, Freunde und Familie, solange es für sie selbst reicht
        var weg_ = x.Where(y => g.Leute.Contains(y.L) && !y.Bleibt && y.Gehen <= Math.Max(y.Bleiben, y.Grenze)).ToList(); if (weg_.Count > 0) Geh(weg_.Select(y => y.L).ToList(), Nothandlung.Weggehen);
        if (aussicht == HilfeAussicht.Keine) foreach (var y in x.Where(y => g.Leute.Contains(y.L))) { Melde(g, "berg.bleibt_bei_ihm", new[] { y.L.Nummer, opfer.Nummer }).Mit(("nah", y.L.Naehe(opfer.Nummer)), ("verletzung", Schlimmstes(opfer))); break; }
        return true;

        void Los(int bis, int _) { n.Unterwegs = true; n.BisStelle = bis; if (!g.Abwaerts) KehreUm(g, "unfall"); Melde(g, "berg.wird_getragen", new[] { opfer.Nummer }).Mit(("leute", tragen_ + n.Retter), ("meter_hinunter", (double)_g.Z[g.Feld] - _g.Z[g.Weg.Stellen[^1].FeldBis]), ("verletzung", Schlimmstes(opfer))); }
        void Boten(int bleiben)
        {
            if (n.Gemeldet is not null || funk || n.Boten.Any(b => Gruppen[b].Stand == Gruppenstand.Unterwegs)) return; int frei = Math.Max(0, x.Count - bleiben); if (x.Count == 1 && bleiben == 1 && !n.Unterwegs) frei = 1; if (frei == 0) return;
            // Allein geht nur, wer dabei mindestens 10 Punkte unter seiner Grenze liegt (P170)
            var gut = x.Where(y => g.Leute.Contains(y.L) && (y.L.Spieler && wahl is { } w ? w == Nothandlung.HilfeHolen : y.Gehen <= y.Grenze)).OrderByDescending(y => y.L.Spieler && wahl == Nothandlung.HilfeHolen).ThenByDescending(y => y.L.Koerper.Koennen(Faehigkeit.Ausdauer)).ToList(); int zahl = Math.Min(Math.Min(gut.Count, frei), 2); if (zahl == 0) return;
            if (zahl == 1 && !(gut[0].L.Spieler && wahl is not null) && gut[0].Gehen > gut[0].Grenze - 10) return; Geh(gut.Take(zahl).Select(y => y.L).ToList(), Nothandlung.HilfeHolen);
        }
        void Geh(List<Mitglied> wer, Nothandlung was)
        {
            var t = Spalte(g, wer); t.Suche = null; n.Boten.Add(t.Nr); if (!t.Abwaerts) KehreUm(t, "unfall"); else { t.NeuEntscheiden = true; t.Anlass = Lagenart.Abstieg; } g.Seile.Clear();
            if (was == Nothandlung.HilfeHolen) { n.Geholfen = true; Sage("notfall.holt_hilfe", g, wer[0].Nummer, opfer.Nummer); return; }
            // Wer Aussicht sieht und trotzdem nichts tut, hat ihn zurückgelassen (P170). Mit Funk ist Hilfe schon gerufen, das zählt als geholfen
            bool zurueckgelassen = aussicht != HilfeAussicht.Keine && n.Gemeldet is null && !funk && n.Boten.Count <= 1 && !kannRufen; foreach (var l in wer) if (zurueckgelassen) { Melde(t, "berg.zurueckgelassen", new[] { l.Nummer, opfer.Nummer }).Mit(("lebt", opfer.Lebt), ("hoffnung", true)); var z = r.Regeln.HatZurueckgelassen; r.Denkt?.Invoke(opfer.Nummer, l.Nummer, z.Vertrauen, z.Sympathie); r.Merkt?.Invoke(new(opfer.Nummer, l.Nummer, Berganlassart.Zurueckgelassen)); Erlebe(t, l, Erlebnis.Zurueckgelassen, 0, opfer); } if (!zurueckgelassen) Sage("notfall.geht_weg", g, wer[0].Nummer, opfer.Nummer);
        }
    }
    private (Berggruppe G, List<Notwahl> M)? _notOffen;

    /// <summary>Der Spieler hat gewählt, eine Nummer aus <see cref="Notfallfrage.Moeglich"/>.</summary>
    public void AntworteNotfall(int nr)
    {
        if (Notfrage is null || _notOffen is not var (g, m)) throw new InvalidOperationException("Es ist nichts zu entscheiden"); if (nr < 0 || nr >= m.Count) throw new ArgumentOutOfRangeException(nameof(nr)); var wahl = m[nr].Was; var frage = Notfrage; Notfrage = null; _notOffen = null; if (g.Unglueck is { } ug) { ug.Wahl = wahl; return; } if (g.Hilfsgang is { Schritt: <= Einsatzschritt.Ausruestung } hg) { hg.Wahl = wahl; return; } if (wahl is Nothandlung.Versorgen or Nothandlung.OhneVersorgen) { g.Not!.Versorgt1 = wahl == Nothandlung.Versorgen; return; }
        if (wahl == Nothandlung.SauerstoffGeben) { GibtLuft(frage.Wer, frage.Opfer); if (!frage.Opfer.Koerper.Flasche) Flasche(g, frage.Opfer); g.Not!.Entschieden = false; } else g.Not!.Wahl = wahl;
    }

    // ---- Spielstand -------------------------------------------------------------------------------------------------------------------------------------------

    private static void SpeichereNot(JsonObject o, Berggruppe g)
    {
        if (g.Not is { } n) o["not"] = n.Speichern(); if (g.Hilfsgang is { } hg) o["hilfsgang"] = hg.Speichern(); if (g.Versteckt) o["versteckt"] = true; if (g.Dort) o["dort"] = true; if (g.NachRuf) o["nachruf"] = true; if (g.Rennt != 0) o["rennt"] = new JsonArray(g.Rennt, g.RenntSchon, (int)g.PanikWarum, g.PanikUm); if (g.Unglueck is { } ug) o["unglueck"] = ug.Speichern(); if (g.LosUm is { } lo) o["los"] = lo; if (g.Bescheid is { } be) o["bescheid"] = be; if (g.Suche is { } s) o["suche"] = s.Speichern(); if (g.Medizin != 0) o["medizin"] = g.Medizin; o["gesehen"] = new JsonArray(g.GesehenFeld, g.GesehenUm, g.ToteBesprochen, g.GesehenVerletzt, g.GesehenOedem); if (g.Geborgen.Count > 0) o["geborgen"] = Feld(g.Geborgen);
    }
    private static void LadeNot(JsonObject o, Berggruppe g)
    {
        if (o["not"] is JsonObject n) g.Not = Notlage.Laden(n); if (o["hilfsgang"] is JsonArray hg) g.Hilfsgang = Hilfsgang.Laden(hg); g.Dort = o["dort"]?.GetValue<bool>() ?? false; g.NachRuf = o["nachruf"]?.GetValue<bool>() ?? false; if (o["rennt"] is JsonArray re) (g.Rennt, g.RenntSchon, g.PanikWarum, g.PanikUm) = (re[0]!.GetValue<int>(), re[1]!.GetValue<bool>(), (Erlebnis)re[2]!.GetValue<int>(), re[3]?.GetValue<int>()); g.Versteckt = o["versteckt"]?.GetValue<bool>() ?? false; if (o["unglueck"] is JsonObject ug) g.Unglueck = Unglueck.Laden(ug); g.LosUm = o["los"]?.GetValue<DateTime>(); g.Bescheid = o["bescheid"]?.GetValue<bool>(); if (o["suche"] is JsonObject s) g.Suche = Kern.Notfall.Suche.Laden(s); g.Medizin = o["medizin"]?.GetValue<int>() ?? 0; if (o["geborgen"] is JsonArray ge) g.Geborgen.AddRange(Nummern(ge));
        if (o["gesehen"] is JsonArray { Count: > 4 } zu) (g.GesehenVerletzt, g.GesehenOedem) = (zu[3]!.GetValue<int>(), zu[4]!.GetValue<bool>()); if (o["gesehen"] is JsonArray z) (g.GesehenFeld, g.GesehenUm, g.ToteBesprochen) = (z[0]!.GetValue<int>(), z[1]!.GetValue<DateTime>(), z[2]!.GetValue<int>()); else g.GesehenUm = g.Beginn;
    }
}
