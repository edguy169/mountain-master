using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Notfall;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Abenteuer;

// Ein Tag: entscheiden, gehen oder bleiben, essen, schlafen
public sealed partial class Abenteuer
{
    /// <summary>Ein Tag für alle Gruppen. Muss der Spieler entscheiden, steht danach eine <see cref="Frage"/> da, und der Tag geht mit <see cref="Antworte"/> weiter.</summary>
    /// <param name="wunsch">Was der Spieler heute will, auch ohne Frage: weiter, Pause oder aufgeben. Leitet er nicht, zählt es wie seine Stimme.</param>
    public void Tag(Abenteuertat? wunsch = null)
    {
        if (Frage is not null) throw new InvalidOperationException("Erst die offene Frage beantworten"); if (Fertig) return; if (_dran == 0) Meldungen.Clear(); Weiter(wunsch);
    }
    /// <summary>Der Spieler hat entschieden, Nummer in den Wahlen der Frage.</summary>
    public void Antworte(int wahl) { var f = Frage ?? throw new InvalidOperationException("Es ist keine Frage offen"); if (wahl < 0 || wahl >= f.Wahlen.Count) throw new ArgumentOutOfRangeException(nameof(wahl)); Frage = null; Weiter(f.Wahlen[wahl].Tat, true); }

    private void Weiter(Abenteuertat? wunsch, bool antwort = false)
    {
        while (_dran < Gruppen.Count)
        {
            var g = Gruppen[_dran]; if (!g.Aktiv) { _dran++; continue; }
            // Mitten am Tag stehen sie vor Wasser. Danach geht der Tag weiter
            if (g.AmWasser is not null) { bool er = g.Lebende.Any(l => l.Spieler && l.Koerper.EntscheidetMit); if (!AmWasser(g, er ? wunsch : null, antwort)) return; if (er) wunsch = null; antwort = false; var her = new Dictionary<int, double>(); if (g.Lebende.Any()) Gehe(g, her, true); if (g.AmWasser is null) { Schluss(g, her); g.Morgens = false; _dran++; } continue; } if (!g.Morgens) { Frueh(g); g.Morgens = true; if (!g.Aktiv) { _dran++; continue; } }
            bool spieler = g.Lebende.Any(l => l.Spieler && l.Koerper.EntscheidetMit); var tat = Entscheide(g, spieler ? wunsch : null, antwort); if (tat is null) return; if (spieler) wunsch = null; antwort = false;
            Tu(g, tat.Value); if (g.AmWasser is not null) continue; g.Morgens = false; _dran++;
        }
        _dran = 0; Heute = Heute.AddDays(1); TagVorbei?.Invoke();
    }

    /// <summary>Weiter, bis etwas passiert, der Spieler gefragt wird oder alles vorbei ist. Ruhige Tage zählen nicht.</summary>
    public IReadOnlyList<Abenteuerereignis> BisEtwasPassiert(int hoechstens = 400) { int n = Ereignisse.Count; while (!Fertig && Frage is null && hoechstens-- > 0) { Tag(); if (Ereignisse.Skip(n).Any(e => !IstRuhig(e.Kennung))) break; } return Ereignisse.Skip(n).ToArray(); }
    /// <summary>Ein ruhiger Tag ist ein Satz, eine Szene gibt es dann nicht (P39).</summary>
    public static bool IstRuhig(string kennung) => kennung.StartsWith("abenteuer.tag_", StringComparison.Ordinal) || kennung == "berg.ruhetag";

    // ---- Morgens ------------------------------------------------------------------------------------------------------------------------------------------

    /// <summary>Sind sie am letzten Tag gegangen und hat der Wind sie gebremst (WETTER Punkt 1)?</summary>
    public bool Windtag(Abenteuergruppe g) { if (!g.Aktiv || TagNr < 2 || g.HeuteStunden <= 0 || !Tage.Any(x => x.Gruppe == g.Nr)) return false; var t = Tage.Last(x => x.Gruppe == g.Nr); return t.Stunden > 0 && WetterAn(g, t.Tag) is { NurRegen: false } w && U.Bw.WindGehen(w.Tags.Wind) > 1; }
    private Tageswetter Heutiges(Abenteuergruppe g) => WetterAn(g, Heute);
    private Tageswetter WetterAn(Abenteuergruppe g, DateOnly tag) => Wetter.Am(tag, Karte.Hoehe(g.Km), _boden[Karte.AbschnittBei(g.Km).Nr].Boden == Untergrund.Dschungel);

    /// <summary>Was in der Nacht anders geworden ist: das Wetter, und ob die Hilfe kommt.</summary>
    private void Frueh(Abenteuergruppe g)
    {
        var w = Heutiges(g); var grob = w.Grob; if (w.Sturm) { if (g.Sturmtage == 0) Melde(g, Wueste ? "abenteuer.sandsturm" : "berg.sturm"); g.Sturmtage++; } else { if (g.Sturmtage > 0) Melde(g, "berg.sturm_vorbei").Mit(("tage", g.Sturmtage), ("stunden", g.Sturmtage * 24)); g.Sturmtage = 0; }
        if (grob != g.LetztesWetter && !w.Sturm) { if (grob == Bergwetter.Nebel) { if (Neu(g, "berg.nebel")) Melde(g, "berg.nebel"); } else if (grob is Bergwetter.Schnee or Bergwetter.WindSchnee && g.LetztesWetter is not (Bergwetter.Schnee or Bergwetter.WindSchnee) && (w.Schritte[1].RegenMm > 0 ? "berg.regen" : "berg.schneefall") is var was && Neu(g, was)) Melde(g, was); }
        g.LetztesWetter = grob;
        // Solange sie an einem Brunnen oder in einem Ort sind, geht dort nichts aus
        if (g.AmOrt == g.Km) Iss(g); else if (Wueste && g.LetzterBrunnenKm == g.Km && g.Km > 0) FuelleWasser(g);
        if (g.Zuletzt.TryGetValue(Hirten, out int hirten) && TagNr >= hirten && !w.Sturm) { Melde(g, "abenteuer.hirten", null, null, 10); Beende(g, false); return; }
        if (g.HilfeAb is { } ab && Heute >= ab)
        {
            // Die Leute aus dem Dorf tragen ihn hinaus, damit ist es vorbei
            if (g.AusDemDorf) { if (w.Sturm) return; Melde(g, "abenteuer.hilfe_aus_dorf", null, null, 10); Beende(g, false); return; }
            // Er fliegt nur bei Tag und nie bei Sturm, Schneefall oder Nebel (P151)
            if (w.Sturm || w.SchlechteSicht) { Melde(g, "berg.hubschrauber_wartet").Mit(("grund", "wetter")); return; }
            Melde(g, "berg.rettung_da", null, null, 10).Mit(("womit", "hubschrauber")); var leute = g.Lebende.ToArray(); foreach (var l in leute) { Melde(g, "berg.gerettet", new[] { l.Nummer }, null, 11); U.G.InSicherheit(l.Koerper, l.Gemuet, Morgen); U.G.Erlebt(l.Koerper, l.Gemuet, l.Wesen, Erlebnis.Gerettet, Morgen, _w, sicher: true); U.G.Erlebt(l.Koerper, l.Gemuet, l.Wesen, Erlebnis.ZielNichtGeschafft, Morgen, _w, (int)l.Ziel, sicher: true); }
            g.InSpalte.Clear(); g.Stand = Abenteuerstand.Gerettet; Bezahlt?.Invoke(new(Heute, Dienst.Region, Dienst.Stufe, 1, Dienst.Kosten(1), leute.Select(l => l.Nummer).ToArray(), true, 0));
        }
    }

    // ---- Tun ----------------------------------------------------------------------------------------------------------------------------------------------

    private void Tu(Abenteuergruppe g, Abenteuertat tat)
    {
        g.Heute = tat; g.HeuteKm = g.HeuteStunden = 0; g.VonKm = g.Km; var liegen = new Dictionary<int, double>();        // Stunden, die jeder schon hinter sich hat
        if (g.InSpalte.Count > 0) Berge(g, 8, liegen);
        else if (tat is Abenteuertat.Weiter or Abenteuertat.Umkehren or Abenteuertat.Mitnehmen) Gehe(g, liegen);
        else if (tat == Abenteuertat.Pause) Melde(g, "berg.ruhetag"); else if (tat == Abenteuertat.Aussitzen && g.Sturmtage is 3 or 7) Melde(g, "berg.sitzen_fest", null, new object[] { g.Sturmtage });
        if (g.AmWasser is null) Schluss(g, liegen);
    }
    private void Schluss(Abenteuergruppe g, Dictionary<int, double> liegen)
    {
        Tage.Add(new(Heute, g.Nr, g.Heute, g.VonKm, g.Km, g.HeuteStunden)); TagGelebt?.Invoke(g); if (Tage.Count > 14 * Gruppen.Count) Tage.RemoveAt(0); if (g.Stand is Abenteuerstand.AmZiel or Abenteuerstand.Aufgegeben) return; Abend(g, liegen);
        if (!g.Lebende.Any()) g.Stand = Abenteuerstand.Tot;
    }

    private const double HellAb = 6;
    /// <summary>Gehen bis zum Abend. Unterwegs liegen Orte, Brunnen und Spalten.</summary>
    /// <param name="weiter">Der Rest des Tages, nachdem sie vor Wasser standen.</param>
    private void Gehe(Abenteuergruppe g, Dictionary<int, double> her, bool weiter = false)
    {
        var w = Heutiges(g); double uhr = weiter ? g.RestUhr : U.R.LosUm, uebrig = weiter ? g.RestStunden : U.R.GehenStunden; if (weiter) { } else if (w.GradMax >= U.R.HeissAb && !w.Dunkel) { bool wald = _boden[Karte.AbschnittBei(g.Km).Nr].Boden == Untergrund.Dschungel; /* ANNAHME (NACHSCHUB): Im Dschungel sieht man nachts nichts, dort brechen sie auf, sobald es hell ist */ uhr = wald ? Math.Max(U.R.HeissLosUm, HellAb) : U.R.HeissLosUm; if (!g.HeissGemeldet) { g.HeissGemeldet = true; if (Neu(g, "berg.hitze")) { Melde(g, "berg.hitze"); if (!wald && TagNr - g.Zuletzt.GetValueOrDefault("abenteuer.nachts_gehen", -99) >= 30) { g.Zuletzt["abenteuer.nachts_gehen"] = TagNr; Melde(g, "abenteuer.nachts_gehen"); } } } } else g.HeissGemeldet = false;
        if (!weiter && Suche(g, w, ref uhr, ref uebrig)) { her[0] = U.R.GehenStunden; g.HeuteStunden = U.R.GehenStunden; Koste(g, Karte.AbschnittBei(g.Km), g.Km, g.Km, U.R.GehenStunden, uhr - U.R.GehenStunden, w); return; }
        // Ein Umweg vom Wasser, vielleicht noch von gestern
        if (g.UmwegStunden > 0) { double h = Math.Min(uebrig, g.UmwegStunden); Koste(g, Karte.AbschnittBei(g.Km), g.Km, g.Km, h, uhr, w); g.UmwegStunden -= h; uebrig -= h; uhr += h; g.HeuteStunden += h; }
        if (!weiter) Erleichtere(g);
        double ziel = g.WasserBis ?? g.AufgebenBis ?? (g.Richtung > 0 ? Karte.LaengeKm : 0); int abschnitt = Karte.AbschnittBei(g.Km).Nr; bool muede = false; int schwach = 0;
        if (!weiter && !g.GibtAuf && g.WasserBis is null && TagNr > 2 && TageBis(g, Karte.LaengeKm) <= 1 && Erstmals(g, "letzter_tag")) Melde(g, "abenteuer.letzter_tag", null, null, uhr);
        while (uebrig > .01 && (ziel - g.Km) * g.Richtung > 1e-6)
        {
            var a = Karte.AbschnittBei(g.Richtung > 0 ? g.Km + 1e-7 : Math.Max(0, g.Km - 1e-6)); if (a.Nr != abschnitt) { abschnitt = a.Nr; if (Neu(g, "abschnitt", a.Nr)) Melde(g, "abenteuer.abschnitt", null, new object[] { Math.Max(1, Math.Round(a.Bis - a.Von)) }, uhr); g.DoppeltGemeldet = false; }
            double hoehe = Karte.Hoehe(g.Km), an = Anteil(g, a, hoehe), jeKm = StundenJeKm(g, a, hoehe, g.Richtung, an, null, w.NurRegen ? 1 : U.Bw.WindGehen(w.Tags.Wind)); if (Gaenge(an).Male > 1 && !g.DoppeltGemeldet) { g.DoppeltGemeldet = true; Melde(g, "abenteuer.zweimal_gehen", null, null, uhr); }
            // Bis zum Ende des Abschnitts, zum nächsten Ort, höchstens zwei Stunden und nur so lange, wie die Kraft reicht
            double stunden = Math.Min(uebrig, 2), bauen = Zeltbau(g, a, hoehe, false); int i = 0; foreach (var m in Geher(g)) { double je = U.K.Kosten(m.Koerper, Stunde(g, m, Platz(g, i++), a, hoehe, hoehe, 1, an, uhr), false), h = Math.Max(0, m.Koerper.Energie - U.R.EnergieMindestens - bauen * Aufbau(m, hoehe)) / Math.Max(.1, je); if (h < stunden) { stunden = h; schwach = m.Nummer; muede = true; } }
            if (stunden < .1) break; if (!(muede && stunden < Math.Min(uebrig, 2))) muede = false;
            double bis = g.Km + g.Richtung * stunden / jeKm; bis = g.Richtung > 0 ? Math.Min(bis, Math.Min(ziel, a.Bis)) : Math.Max(bis, Math.Max(ziel, a.Von)); int halt = -1; foreach (var o in Karte.Orte) if ((o.Km - g.Km) * g.Richtung > 1e-6 && (bis - o.Km) * g.Richtung >= -1e-9) { bis = o.Km; halt = o.Nr; if (g.Richtung > 0) break; }
            double br = Wueste ? NaechsterBrunnen(g) : bis; bool brunnen = Wueste && g.WasserBis is null && (bis - br) * g.Richtung >= -1e-9; if (brunnen) { if (Math.Abs(bis - br) > 1e-6) halt = -1; bis = br; }
            if (Math.Abs(bis - g.Km) < 1e-6) bis = g.Km + g.Richtung * 1e-3; var (km, opfer) = Spalten(g, a, bis, w); bis = km; stunden = Math.Abs(bis - g.Km) * jeKm;
            Koste(g, a, g.Km, bis, stunden, uhr, w); g.HeuteKm += Math.Abs(bis - g.Km); double alt = g.Km; g.Km = bis; uhr += stunden; uebrig -= stunden; g.HeuteStunden += stunden; if (g.Richtung > 0 && alt < Karte.LaengeKm / 2 && bis >= Karte.LaengeKm / 2 && Erstmals(g, "halb")) Melde(g, "abenteuer.halb", null, null, uhr % 24);
            if (!g.Lebende.Any()) break; if (opfer is not null) { InDieSpalte(g, opfer, uhr); if (g.InSpalte.Count > 0) { double h = Berge(g, Math.Max(4, uebrig), null); uebrig -= h; uhr += h; g.HeuteStunden += h; } if (g.InSpalte.Count > 0 || !g.Lebende.Any() || g.Lebende.Any(l => l.Koerper.Gehen.Kann != Kann.Selbst)) break; }
            if (brunnen) Trinke(g, uhr); if (halt >= 0 && Math.Abs(ziel - bis) > 1e-6) foreach (var o in Karte.Orte) if (Math.Abs(o.Km - bis) < 1e-6) Erreicht(g, o, uhr); if (!g.Aktiv) return; if (!Geher(g).Any()) break;
            if ((ziel - g.Km) * g.Richtung > 1e-6 && !WasPassiert(g, a, Math.Abs(bis - alt), w, ref uhr, ref uebrig)) break;
        }
        if (g.AmWasser is not null && g.Lebende.Any()) { (g.RestUhr, g.RestStunden) = (uhr, Math.Max(0, uebrig)); ErzaehleKoerper(g, uhr % 24); return; } g.AmWasser = null;
        if (g.WasserBis is not null) { if ((ziel - g.Km) * g.Richtung <= 1e-6) { g.WasserBis = null; g.Richtung = (g.AufgebenBis ?? Karte.LaengeKm) >= g.Km ? 1 : -1; Zurueckgekommen(g); g.LetzterBrunnenKm = g.Km; FuelleWasser(g); g.WasserGemeldet = g.KnappGemeldet = false; g.Knapp = 0; Melde(g, "abenteuer.brunnen", null, null, uhr % 24); } }
        else if ((ziel - g.Km) * g.Richtung <= 1e-6) { Angekommen(g, uhr); return; }
        foreach (var l in g.Lebende) her[l.Nummer] = g.HeuteStunden; if (muede && uebrig > 1 && g.Lebende.Any(l => l.Nummer == schwach) && Neu(g, "abenteuer.kurzer_tag", schwach)) Melde(g, "abenteuer.kurzer_tag", new[] { schwach }, new object[] { Math.Round(g.HeuteKm) }, uhr % 24);
        else if (Ereignisse.Count == 0 || Ereignisse[^1].Tag != Heute || Ereignisse[^1].Gruppe != g.Nr) Melde(g, Tagsatz(Karte.AbschnittBei(g.Km)), null, new object[] { Math.Round(g.HeuteKm) }, 18);
    }
    private string Tagsatz(Abschnitt a) { var b = _boden[a.Nr]; return b.Boden == Untergrund.Packeis ? "abenteuer.tag_packeis" : b.Boden == Untergrund.Dschungel ? "abenteuer.tag_dschungel" : b.Eis ? "abenteuer.tag_eis" : Wueste ? "abenteuer.tag_wueste" : "abenteuer.tag_land"; }
    /// <summary>Wer heute vorn spurt, jeden Tag ein anderer.</summary>
    private int Platz(Abenteuergruppe g, int i) => (i + TagNr) % Math.Max(1, g.Leute.Count);

    /// <summary>Trägt ein Stück Weg in die Körper ein, mit dem Wetter dieser Stunden.</summary>
    private void Koste(Abenteuergruppe g, Abschnitt a, double von, double bis, double stunden, double uhr, Tageswetter w)
    {
        if (stunden <= 0) return; double an = Anteil(g, a, Karte.Hoehe(von)), hv = Karte.Hoehe(von), hb = Karte.Hoehe(bis); int i = 0; var geher = Geher(g).Select(m => m.Nummer).ToHashSet();
        foreach (var m in g.Lebende.ToArray())
        {
            if (geher.Contains(m.Nummer)) { int p = Platz(g, i++); for (double u = uhr, rest = stunden; rest > 1e-9;) { int s = (int)(u % 24 / 8); double t = Math.Min(rest, 8 - u % 8); U.K.Bewege(m.Koerper, Stunde(g, m, p, a, hv, hb, t, an, u), w.Luft[s], _w, Meldungen); u += t; rest -= t; } }
            else U.K.Raste(m.Koerper, stunden, new Rastplatz(Platzart.OhneSchutz, true), w.Luft[1], _w, Meldungen); if (m.Lebt) Kleinkram.Blendet(U.K, m.Koerper, w.Phase == Phase.Gut && !w.Dunkel, _boden[a.Nr].Eis, stunden, _w, Meldungen); if (!m.Lebt) Gestorben(g, m, uhr);
        }
    }

    // ---- Unterwegs ----------------------------------------------------------------------------------------------------------------------------------------

    /// <summary>Verlieren sie bei schlechter Sicht die Richtung, suchen sie stundenweise (P170). Gibt, ob der ganze Tag damit vergeht.</summary>
    private bool Suche(Abenteuergruppe g, Tageswetter w, ref double uhr, ref double uebrig)
    {
        var bester = g.Lebende.Where(l => l.Koerper.EntscheidetMit).MaxBy(l => l.Koerper.Koennen(Faehigkeit.Orientierung)); if (bester is null) return false; double o = bester.Koerper.Koennen(Faehigkeit.Orientierung);
        if (!g.Verirrt) { if (!w.SchlechteSicht || _w.Random() >= U.R.Verfehlt(o, w.Dunkel)) return false; g.Verirrt = true; g.Verirrtage = 0; Melde(g, "berg.verirrt", new[] { bester.Nummer }, null, uhr); }
        g.Verirrtage++; int h = 0; while (uebrig >= 1) { uhr++; uebrig--; h++; if (_w.Random() < U.E.R.FindetWeg(o, 0, 1, w.Grob, w.Dunkel)) { g.Verirrt = false; Melde(g, "berg.weg_gefunden", new[] { bester.Nummer }, null, uhr).Mit(("stunden", h)); g.HeuteStunden = h; Koste(g, Karte.AbschnittBei(g.Km), g.Km, g.Km, h, uhr - h, w); return false; } }
        Melde(g, "berg.weg_nicht_gefunden", null, null, uhr).Mit(("stunden", h), ("tage", g.Verirrtage)); (g.NeuEntscheiden, g.Anlass) = (true, Lagenart.Verirrt); return true;
    }

    /// <summary>Fällt auf diesem Stück jemand in eine Spalte (P112)? Gibt, wie weit sie kommen, und wen es trifft.</summary>
    private (double Km, Mitglied? Wer) Spalten(Abenteuergruppe g, Abschnitt a, double bis, Tageswetter w)
    {
        if (!_seil || !_boden[a.Nr].Eis) return (bis, null); double km = g.Km; int r = g.Richtung; Mitglied? vorn = null; int i = 0; foreach (var m in Geher(g)) if (Platz(g, i++) == 0 || vorn is null) vorn = m; if (vorn is null) return (bis, null);
        double risiko = vorn.Koerper.Koennen(Faehigkeit.Risiko), erkennt = risiko <= 0 ? 0 : U.Wissen.Erkennt(risiko) * (w.SchlechteSicht ? U.Gefahr.SchlechteSicht : 1), mal = (w.GradMax < 0 ? U.Gefahr.SpalteGefroren : 1) * U.R.SkiSpalten;
        while ((bis - km) * r > 1e-9)
        {
            int p = r > 0 ? Karte.PunktBei(km + 1e-7) : Math.Max(0, Karte.PunktBei(km - 1e-7)); double ende = r > 0 ? p + 1 < Karte.Punkte ? Math.Min(bis, Karte.KmVon(p + 1)) : bis : Math.Max(bis, Karte.KmVon(p)); if (Math.Abs(ende - km) < 1e-9) ende = bis; int st = Karte.Spalten(p);
            if (st > 0) { double je = U.Gefahr.Spalte(st, erkennt) * mal, chance = 1 - Math.Pow(1 - je, Math.Abs(ende - km) * 10); if (_w.Random() < chance) return ((km + ende) / 2, vorn); } km = ende;
        }
        return (bis, null);
    }
    /// <summary>Chance, dass es den Vordersten auf den nächsten Kilometern in einer Spalte schwer erwischt, so wie es sich ein anderer vorstellt.</summary>
    private double SpaltenChance(Abenteuergruppe g, double km, int leute)
    {
        if (!_seil) return 0; double ohne = 1; var bester = Geher(g).MaxBy(m => m.Koerper.Koennen(Faehigkeit.Risiko)); if (bester is null) return 0; double erkennt = U.Wissen.Erkennt(Math.Max(1, bester.Koerper.Koennen(Faehigkeit.Risiko))); var (tot, schwer) = U.Treffer.Spalte(Math.Min(4, leute));
        int p = Karte.PunktBei(g.Km); for (double weg = 0; weg < km && p >= 0 && p < Karte.Punkte - 1; p += g.Richtung) { double l = Karte.KmVon(p + 1) - Karte.KmVon(p); weg += l; int st = Karte.Spalten(p); if (st > 0) ohne *= Math.Pow(1 - U.Gefahr.Spalte(st, erkennt) * U.Gefahr.SpalteGefroren * U.R.SkiSpalten, l * 10); } return (1 - ohne) * (tot + schwer) / Math.Max(1, leute);
    }

    private void Trinke(Abenteuergruppe g, double uhr) { if (Math.Abs(g.LetzterBrunnenKm - g.Km) < 1e-6 && g.Km > 0) return; g.Zuletzt.Remove(Vergeblich); g.LetzterBrunnenKm = g.Km; FuelleWasser(g); g.WasserGemeldet = false; Melde(g, "abenteuer.brunnen", null, null, uhr % 24); }

    private void Erreicht(Abenteuergruppe g, Routenort o, double uhr)
    {
        uhr %= 24; bool essen = Versorgt(g, o); if (essen) { bool bestellt = g.Nachschub.Remove(o.Nr); Iss(g); if (IstOrt(o)) g.AmOrt = g.Km; if (bestellt) Melde(g, "abenteuer.nachschub", null, new object[] { o.Nr, Math.Round(EssenTage(g)) }, uhr); else { Melde(g, "abenteuer.ort", null, new object[] { o.Nr }, uhr); Melde(g, "abenteuer.dorf", null, new object[] { Math.Round(EssenTage(g)) }, uhr); } } else if (o.Art is not ("start" or "ziel") && Erstmals(g, "ort", o.Nr)) Melde(g, "abenteuer.ort", null, new object[] { o.Nr }, uhr);
    }
    /// <summary>Neue Vorräte. Was sie noch haben, zählt mit, mehr als gebraucht nimmt niemand mit.</summary>
    private void Iss(Abenteuergruppe g) { double da = g.Rationen; g.SeitDorf = g.KameleOhne = 0; Packe(g); EssenMehr += Math.Max(0, g.Rationen - da); g.HalbeRationen = g.KnappGemeldet = g.WasserGemeldet = false; g.Knapp = 0; }

    // ANNAHME: Wer zweimal vom selben Brunnen losgeht und wieder umkehren muss, kommt von dort nicht mehr weg. Sie warten, bis Hirten mit ihren Kamelen zum Tränken kommen, und die nehmen sie mit
    private const string Vergeblich = "vergeblich", Hirten = "hirten";
    private void Zurueckgekommen(Abenteuergruppe g)
    {
        if (Math.Abs(g.LetzterBrunnenKm - g.Km) > 1e-6) { g.Zuletzt.Remove(Vergeblich); return; } int n = g.Zuletzt[Vergeblich] = g.Zuletzt.GetValueOrDefault(Vergeblich) + 1; if (n < 2 || g.Km <= 0) return;
        g.Zuletzt[Hirten] = TagNr + (int)Math.Ceiling(_w.Uniform(Gr.HirtenTage.Von, Gr.HirtenTage.Bis)); Melde(g, "abenteuer.wartet_am_brunnen");
    }
    private static bool WartetAufHirten(Abenteuergruppe g) => g.Zuletzt.ContainsKey(Hirten);
    private void Angekommen(Abenteuergruppe g, double uhr)
    {
        uhr %= 24; int tage = TagNr; bool ziel = g.Km >= Karte.LaengeKm - 1e-6, geschafft = ziel && !g.GibtAuf || ziel && g.AufgebenBis >= Karte.LaengeKm - 1e-6; int ort = Karte.Orte.LastOrDefault(o => Math.Abs(o.Km - g.Km) < 1e-3)?.Nr ?? -1; g.Stand = geschafft ? Abenteuerstand.AmZiel : Abenteuerstand.Aufgegeben;
        if (geschafft) { Melde(g, "abenteuer.ziel", null, new object[] { ort, tage }, uhr); if (Neuland && AmZiel.Count == 0) Melde(g, "abenteuer.erste", null, new object[] { ort }, uhr); foreach (var l in g.Lebende) AmZiel[l.Nummer] = Heute; } else Melde(g, "abenteuer.aufgegeben", null, new object[] { ort, tage }, uhr);
        Beende(g, geschafft);
    }
    private void Beende(Abenteuergruppe g, bool geschafft)
    {
        g.Stand = geschafft ? Abenteuerstand.AmZiel : Abenteuerstand.Aufgegeben;
        foreach (var l in g.Lebende) { U.G.InSicherheit(l.Koerper, l.Gemuet, Abends); U.G.Erlebt(l.Koerper, l.Gemuet, l.Wesen, geschafft ? Erlebnis.ZielGeschafft : Erlebnis.ZielNichtGeschafft, Abends, _w, (int)l.Ziel, sicher: true); U.G.Erlebt(l.Koerper, l.Gemuet, l.Wesen, Erlebnis.SicherZurueck, Abends, _w, sicher: true); }
    }

    // ---- Abends --------------------------------------------------------------------------------------------------------------------------------------------

    private void Abend(Abenteuergruppe g, Dictionary<int, double> her)
    {
        var w = Heutiges(g); var nacht = WetterAn(g, Heute.AddDays(1)); var a = Karte.AbschnittBei(g.Km); var b = _boden[a.Nr]; double hoehe = Karte.Hoehe(g.Km); bool gegangen = g.HeuteStunden > 0, regen = w.Schritte[2].RegenMm > 0; double ueber = Ueberleben(g);
        ZeltPruefen(g, w, ueber); int leute = g.Lebende.Count(), plaetze = 2 * g.Zelte.Count(z => z != Geraetezustand.Kaputt); double bauen = gegangen && leute > 0 ? Zeltbau(g, a, hoehe, w.Sturm) : 0; int i = 0;
        // Erst helfen, dann zittern (P129): Was den Tag über warten musste, kommt abends
        foreach (var l in g.Lebende.ToArray()) if (l.Gemuet.Wartend != Reaktion.Nichts && g.InSpalte.Count == 0) Melde(g, U.G.Nachholen(l.Koerper, l.Gemuet, Abends) == Reaktion.Schock ? "berg.schock" : "berg.schreck", new[] { l.Nummer }, null, 19);
        // ANNAHME: Im Sturm oder mit tauben Händen fällt an so einem Tag so oft etwas hinunter wie bei einem Fehlversuch am Berg (FIX-13, Fund 47)
        if (b.Eis) foreach (var l in g.Lebende.ToArray()) if ((w.Sturm || l.Koerper.TaubeHaende) && Kleinkram.Verliert(l.Geher, U.Bw, () => true, false, false, _w) is { } weg) Melde(g, weg == Teil.Brille ? "abenteuer.brille_weg" : "abenteuer.handschuh_weg", new[] { l.Nummer }, null, 17);
        // Fehlt ein Zelt, graben sie im Schnee eine Höhle, sonst liegen sie im Biwaksack (P123)
        bool hoehle = false; if (plaetze < leute && b.Eis) { var (h, steht) = U.Lager.Baue(new Bauplatz(Unterkunft.Schneehoehle, 3), leute, hoehe, w.Sturm, ueber, _w); hoehle = steht; bauen += h; }
        if (plaetze < leute && !hoehle) foreach (var (h, m) in Kleinkram.WaermenFuesse(U.K, g.Lebende.ToArray(), 8)) Melde(g, "berg.fuesse_waermen", new[] { h.Nummer, m.Nummer }, null, 22).Mit(("stelle_am_koerper", m.Koerper.FrostFuesse >= m.Koerper.FrostHaende ? "zehen" : "finger"), ("hilft", !m.Koerper.TaubeFuesse));
        double brauch = leute, satt = Teile(g, leute); double wasser = 1; if (Wueste) { double w0 = leute * U.R.WasserKg; wasser = w0 <= 0 ? 1 : Math.Min(1, g.Wasser / w0); g.Wasser = Math.Max(0, g.Wasser - w0); }
        foreach (var m in g.Lebende.ToArray())
        {
            var k = m.Koerper; double unterwegs = her.GetValueOrDefault(m.Nummer); if (g.InSpalte.ContainsKey(m.Nummer)) { U.K.Raste(k, 16 - unterwegs, new Rastplatz(Platzart.OhneSchutz), w.Luft[1], _w, Meldungen); U.K.Schlafe(k, 8, new Rastplatz(Platzart.OhneSchutz, false, Schlafsack.Keiner), nacht.Luft[0], _w, Meldungen); }
            else
            {
                var platz = i++ < plaetze ? new Rastplatz(Platzart.Zelt) : hoehle ? new Rastplatz(Platzart.Schneehoehle) : new Rastplatz(Platzart.OhneSchutz, true); if (bauen > 0 && k.Gehen.Kann == Kann.Selbst) U.K.Arbeite(k, Math.Min(bauen, 6), w.Luft[2], _w, Meldungen);
                U.K.Raste(k, Math.Max(0, 16 - unterwegs - bauen), platz, w.Luft[unterwegs > 0 ? 2 : 1], _w, Meldungen); U.K.Schlafe(k, 8, platz, nacht.Luft[0], _w, Meldungen);
            }
            double isst = satt; if (isst < 1 && !b.Eis && !Wueste) isst = Math.Min(1, isst + U.K.FindetEssen(k, hoehe, Winter(Heute))); bool trinkt = Wueste ? wasser >= 1 : !b.Eis || g.Rationen > 0 || satt > 0;
            U.K.Tagesende(k, new Tageslage(Heute, hoehe, b.Eis ? Aufenthalt.Berg : Aufenthalt.Anmarsch, Rationen: isst, Wasser: trinkt, GradMax: w.GradMax, Bergtag: gegangen, Pflege: leute > 1 ? ueber : 0), _w, Meldungen); U.G.Wirkt(k, m.Gemuet, Abends); U.G.Tag(k, m.Gemuet, m.Wesen, leute == 1, g.Heute == Abenteuertat.Aussitzen, 0, g.Heute == Abenteuertat.Pause);
            if (!m.Lebt) Gestorben(g, m, 23);
        }
        if (g.Lebende.Any()) { Treibt(g); KameleDursten(g); } ErzaehleKoerper(g); Versorge(g); Rede(g); var alle = g.Lebende.Select(l => l.Nummer).ToArray(); if (gegangen) _zusammen.ImTrupp(Heute, alle, Trage); if (g.Sturmtage == 3) Schwer(g, Tourlage.Sturmtage); else if (g.Sturmtage > 3 && _bez is not null) _zusammen.NochEinTag(g.Lebende, Trage); if (g.HalbeRationen) Schwer(g, Tourlage.EssenKnapp);
        g.SeitPause = g.Heute is Abenteuertat.Pause or Abenteuertat.Aussitzen or Abenteuertat.Warten ? 0 : g.SeitPause + 1; g.SeitDorf++;
        if (g.Aktiv && Angabe.Doerfer == Doerfer.JedeWoche && gegangen && g.SeitDorf >= U.R.DorfAlle && g.Lebende.Any()) { if (g.GibtAuf) { g.AufgebenBis = g.Km; Angekommen(g, 18); return; } Iss(g); foreach (var l in g.Lebende) l.Koerper.HandschuhWeg = l.Koerper.BrilleWeg = false; g.AmOrt = g.Km; Melde(g, "abenteuer.dorf", null, new object[] { Math.Round(EssenTage(g)) }, 18); }
    }
    private bool Winter(DateOnly t) => Karte.Breite < 0 ? t.Month is >= 6 and <= 8 : t.Month is 12 or <= 2;

    /// <summary>Teilt das Essen aus und sagt, wie satt alle werden. Reicht es nicht bis einen Tag nach dem nächsten Nachschub, gibt es halbe Rationen (P170).</summary>
    private double Teile(Abenteuergruppe g, int leute)
    {
        if (leute == 0) return 1; double u = Ueberleben(g), reicht = U.Lager.ReichtMal(u), je = g.Rationen <= 0 ? 0 : g.Einteilung switch { Einteilung.Voll => 1, Einteilung.Halb => .5, _ => U.Lager.RationJeTag(g.Rationen, leute, TageBisEssen(g), u) };
        if (je is > 0 and < 1 && !g.HalbeRationen) { g.HalbeRationen = true; if (Neu(g, "berg.halbe_rationen")) Melde(g, "berg.halbe_rationen", null, null, 18).Mit(("tage", (int)Math.Floor(EssenTage(g)))); } else if (je >= 1) g.HalbeRationen = false; double weg = leute * je / reicht, satt = weg <= 0 ? 0 : je * Math.Min(1, g.Rationen / weg); if (g.Rationen > 0 && weg >= g.Rationen - 1e-9) { Melde(g, "berg.vorrat_leer", null, null, 18).Mit(("was", "essen_und_gas"), ("tage_weg", TageBisEssen(g) is > 0 and < 400 and var bis ? (int)Math.Ceiling(bis) : null)); (g.NeuEntscheiden, g.Anlass) = (true, Lagenart.Ausruestung); } g.Rationen = Math.Max(0, g.Rationen - weg); return satt;
    }

    /// <summary>Im Sturm leiden die Zelte (P118). ANNAHME: Auf offenem Eis und in der Wüste steht das Zelt an einem normalen Platz, nicht geschützt und nicht am Grat.</summary>
    private void ZeltPruefen(Abenteuergruppe g, Tageswetter w, double ueber)
    {
        for (int i = 0; i < g.Zelte.Count; i++)
        {
            if (g.Zelte[i] == Geraetezustand.Kaputt) continue; if (_w.Random() < U.Lager.ZeltSchlechter(Windschutz.Normal, w.WindAmZelt, Heute.Year, false, true, ueber)) { g.Zelte[i]++; if (g.Zelte[i] == Geraetezustand.Kaputt) Melde(g, "berg.zelt_kaputt", null, new object[] { -1 }, 20).Mit(("grund", "wind"), ("ersatz", g.Zelte.Any(z => z != Geraetezustand.Kaputt))); else Melde(g, "berg.zelt_beschaedigt", null, null, 20); }
            if (g.Zelte[i] == Geraetezustand.Angeschlagen && U.Lager.KannFlicken(ueber)) g.Zelte[i] = Geraetezustand.Gut;
        }
    }

    private void Trage(int a, int b, Folgeart art, double mal) => _bez?.Trage(new Beziehungsfolge(Heute, a, b, art, mal), mal);
    private void Schwer(Abenteuergruppe g, Tourlage lage) { if (_bez is not null) _zusammen.Schwer(lage, g.Lebende, _bez.R, _w, Trage, (k, wer, mit) => Melde(g, k, wer, null, 20).Mit(mit)); }
    /// <summary>Abends redet der Leiter mit denen, die es brauchen, wie beim Anmarsch (P175).</summary>
    private void Rede(Abenteuergruppe g)
    {
        var c = g.Lebende.FirstOrDefault(l => l.Nummer == g.Leiter); if (c is null || !c.Koerper.EntscheidetMit || _bez is null) return; var andere = g.Lebende.Where(l => l != c).ToArray(); if (andere.Length == 0) return;
        foreach (var q in U.L.MitWemReden(c.Jetzt(Abends), andere.Select(l => l.Jetzt(Abends)).ToArray(), Array.Empty<(Person, Person, double)>(), n => g.Geredet.TryGetValue(n, out int t) ? t : null, TagNr, _w)) { g.Geredet[q.Wer] = TagNr; if (q.Art == Gespraechsart.MutMachen) { g.Von(q.Wer).Koerper.Verfassung += U.MutMachen(c.Koerper.Koennen(Faehigkeit.Fuehrung)); Melde(g, "berg.mut_gemacht", new[] { c.Nummer, q.Wer }, null, 19).Mit(("grund", g.Von(q.Wer).Gemuet.Trauer > 0 ? "trauer" : g.Von(q.Wer).Koerper.Energie < 45 ? "muede" : "stimmung")); } else _bez.Trage(new Beziehungsfolge(Heute, q.Wer, c.Nummer, Folgeart.Geredet)); }
    }

    /// <summary>Eine Szene gibt es, wenn sich etwas ändert (P39). ANNAHME: Dasselbe zählt erst nach einer Woche ohne es wieder als Änderung.</summary>
    private bool Neu(Abenteuergruppe g, string kennung, int wer = 0) { string k = kennung + "/" + wer; bool neu = !g.Zuletzt.TryGetValue(k, out int t) || TagNr - t >= 7; g.Zuletzt[k] = TagNr; return neu; }

    private static bool Erstmals(Abenteuergruppe g, string kennung, int nr = 0) => g.Zuletzt.TryAdd(kennung + "/" + nr, 0);

    /// <summary>Was die Körper melden, wird zu Ereignissen wie am Berg.</summary>
    private void ErzaehleKoerper(Abenteuergruppe g, double uhr = 21)
    {
        foreach (var m in Meldungen)
        {
            if (g.Leute.All(l => l.Nummer != m.Kletterer) || !g.Von(m.Kletterer).Lebt) continue; string? k = m.Was switch
            {
                Koerperereignis.Taub => "berg.kalt", Koerperereignis.Erfroren => "berg.erfroren", Koerperereignis.Unterkuehlt => "berg.unterkuehlt", Koerperereignis.Oedem => "berg.oedem", Koerperereignis.Erschoepft => "berg.erschoepft", Koerperereignis.Zusammengebrochen => "berg.leer", Koerperereignis.Durchnaesst => "berg.durchnaesst", Koerperereignis.Schlimmer => "berg.wird_schlimmer", Koerperereignis.Geheilt => "berg.besser",
                Koerperereignis.Hoehenkrank => m.Stufe >= Stufe.Mittel ? "berg.hoehenkrank" : "berg.kopfweh", Koerperereignis.Krank => m.Zustand switch { Zustandsart.Hunger => "berg.hunger", Zustandsart.Durst => "berg.durst", Zustandsart.Hitze => "berg.hitze_krank", Zustandsart.Schneeblindheit => "berg.schneeblind", _ => "berg.krank" }, _ => null,
            };
            if (k is null) continue; if (m.Was is Koerperereignis.Oedem or Koerperereignis.Zusammengebrochen or Koerperereignis.Erfroren || m.Was != Koerperereignis.Geheilt && m.Stufe >= Stufe.Mittel) (g.NeuEntscheiden, g.Anlass) = (true, Lagenart.Koerper); if (Neu(g, k, m.Kletterer) && Ereignisse.All(e => e.Tag != Heute || e.Kennung != k || e.Beteiligte[0] != m.Kletterer)) Ereignisse.Add(Mitlage((Abenteuerereignis.Neu(k, Heute, uhr, g.Km, g.Nr, new[] { m.Kletterer }) with { Zustand = m.Zustand }).Mit(("stufe", m.Stufe == Stufe.Keine ? null : m.Stufe), ("verletzung", m.Zustand is { } z ? Bergangaben.Zustand(z) : null), ("stelle_am_koerper", m.Was is not (Koerperereignis.Taub or Koerperereignis.Erfroren) ? null : m.Zustand == Zustandsart.ErfroreneFinger ? "finger" : m.Zustand == Zustandsart.ErfroreneZehen ? "zehen" : g.Von(m.Kletterer).Koerper.FrostFuesse >= g.Von(m.Kletterer).Koerper.FrostHaende ? "zehen" : "finger")), g));
        }
        Meldungen.RemoveAll(m => g.Leute.Any(l => l.Nummer == m.Kletterer));
    }
}
