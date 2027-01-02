using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Gefahren;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Notfall;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Abenteuer;

// Wenn einer nicht mehr kann: versorgen, mitnehmen, bei ihm bleiben, Hilfe rufen oder ihn zurücklassen (P151, P170, P178). Es hilft nur, wer dabei ist, und die Rettung, wo es sie gibt.
public sealed partial class Abenteuer
{
    private static bool KannGehen(Mitglied l) => l.Koerper.Gehen.Kann == Kann.Selbst && !l.Koerper.KaumAnsprechbar;

    /// <summary>Kommt der Hubschrauber hierher? Dafür braucht es Funk (P151).</summary>
    public bool KannRufen(Abenteuergruppe g, bool spalte) => g.Funk && U.Not.KannHolen(Dienst, Karte.Hoehe(g.Km), 0) && (!spalte || Dienst.AmSeil);
    /// <summary>Warum von außen niemand kommt.</summary>
    private string KeineHilfe(Abenteuergruppe g, bool spalte) => !g.Funk ? "kein_funk" : Dienst.Stufe == Rettungsstufe.Niemand ? "gibt_keine" : spalte && !Dienst.AmSeil ? "spalte" : "zu_hoch";
    private bool RufeHilfe(Abenteuergruppe g, int wer, bool spalte)
    {
        if (!KannRufen(g, spalte)) { if (!g.KeineHilfeGemeldet) { g.KeineHilfeGemeldet = true; Melde(g, "berg.keine_hilfe").Mit(("grund", KeineHilfe(g, spalte))); } return false; }
        double tage = Dienst.Stufe == Rettungsstufe.Selten ? _w.Uniform(U.Not.SeltenTage.Von, U.Not.SeltenTage.Bis) : 1; g.HilfeAb = Heute.AddDays(Math.Max(1, (int)Math.Ceiling(tage))); Melde(g, "berg.hilfe_gerufen", new[] { wer }).Mit(("womit", "funk"), ("wer_kommt", "hubschrauber"), ("tage", Math.Max(1, (int)Math.Ceiling(tage)))); return true;
    }

    /// <summary>In bewohnten Gegenden geht einer los und ist nach der doppelten Zeit mit Leuten zurück (Frage 26). ANNAHME: In den Büchern bleibt er bei ihnen und isst mit.</summary>
    private Abenteuertat HoleHilfe(Abenteuergruppe g, IReadOnlyList<Mitglied> helfer, double tage)
    {
        g.AusDemDorf = true; g.HilfeAb = Heute.AddDays(Math.Max(1, (int)Math.Ceiling(2 * tage))); Melde(g, "abenteuer.holt_hilfe", new[] { helfer.MaxBy(l => l.Koerper.Koennen(Faehigkeit.Ausdauer))!.Nummer }); return Abenteuertat.Warten;
    }

    /// <summary>
    /// Wer nicht mehr gehen kann. Das Wirksamste, was sich genug von ihnen trauen, wird gemacht.
    /// </summary>
    /// <returns>null, wenn der Spieler gefragt ist. Sonst ob es heute eine Notlage gibt und was sie dann tun.</returns>
    private (bool Not, Abenteuertat Tat)? Not(Abenteuergruppe g, Abenteuertat? wunsch, bool antwort)
    {
        foreach (int nr in g.Mitgenommen.ToArray()) if (!g.Von(nr).Lebt) g.Mitgenommen.Remove(nr); else if (KannGehen(g.Von(nr))) { g.Mitgenommen.Remove(nr); Melde(g, "berg.besser", new[] { nr }); }
        var liegen = g.Lebende.Where(l => !KannGehen(l)).ToList(); if (liegen.Count == 0) return (false, default); var helfer = g.Lebende.Where(KannGehen).ToList();
        if (helfer.Count == 0) return RufeHilfe(g, liegen[0].Nummer, false) ? (true, Abenteuertat.Warten) : (true, Abenteuertat.Pause);
        bool eis = _boden[Karte.AbschnittBei(g.Km).Nr].Eis; int braucht = 0, kamele = g.Kamele; foreach (var l in liegen) braucht += kamele-- > 0 ? 0 : l.Koerper.Gehen.Kann == Kann.NurGestuetzt && !l.Koerper.KaumAnsprechbar ? 1 : eis ? Gr.SchlittenHelfer : U.Not.Bringe(Bergegelaende.Flach, Karte.Hoehe(g.Km), 0, 1, false)?.Helfer ?? 99;
        bool neu = liegen.Any(l => !g.Mitgenommen.Contains(l.Nummer)), tragbar = braucht <= helfer.Count; if (!neu && tragbar) return (false, default); var opfer = liegen.FirstOrDefault(l => !g.Mitgenommen.Contains(l.Nummer)) ?? liegen[0];
        if (neu && g.Notfall != opfer.Nummer) { g.Notfall = opfer.Nummer; Melde(g, "berg.braucht_hilfe", new[] { opfer.Nummer }).Mit(("verletzung", Bergtour.Schlimmstes(opfer))); }
        double hoehe = Karte.Hoehe(g.Km), haelt = U.K.HaeltNochTage(opfer.Koerper, hoehe, Kaelteort.Zelt, EssenTage(g)); var aus = Ausgang(g); bool rufen = KannRufen(g, false); var w = Heutiges(g); double doppelt = g.Mitgenommen.Count > AufKamelen(g) || liegen.Count <= g.Kamele ? 1 : 2;
        bool dorf = !rufen && Angabe.Doerfer != Doerfer.Keine && helfer.Any(l => l.Koerper.EntscheidetMit); var tragen = tragbar ? Entscheidung.Aussicht(haelt, aus.Tage * doppelt) : HilfeAussicht.Keine; var aussicht = rufen ? HilfeAussicht.Gut : tragen;
        var mTragen = new Moeglichkeit(Was.Umkehren) { ZumZiel = false, Chance = Risiko(g, 20, helfer.Count), Wetter = w.Sturm ? Bergwetter.Gut : w.Grob, Rueckweg = aus.Rueckweg / doppelt, VorratKnapp = aus.Knapp }; var mBleiben = new Moeglichkeit(Was.Warten) { ZumZiel = false, Rueckweg = Math.Min(9, aus.Rueckweg * Math.Max(.01, 1 - 1 / Math.Max(1, Math.Min(EssenTage(g) + Fehlen(g), WasserTage(g))))), VorratKnapp = EssenTage(g) < 1 }; var mGehen = mTragen with { Rueckweg = aus.Rueckweg };
        var x = helfer.Where(l => l.Koerper.EntscheidetMit).DefaultIfEmpty(helfer[0]).Select(l => { var p = l.Jetzt(Morgen); var nah = l.Naehe(opfer.Nummer); double gr = U.E.GrenzeRettung(p, nah, l.Ziel, aussicht == HilfeAussicht.Gering ? aussicht : HilfeAussicht.Gut), t = U.E.Gefahr(p, mTragen), b = U.E.Gefahr(p, mBleiben); return (L: l, P: p, Grenze: gr, Tragen: t, Bleiben: b, Gehen: U.E.Gefahr(p, mGehen), Traegt: t <= gr, Bleibt: aussicht == HilfeAussicht.Keine ? U.E.BleibtBeiIhm(p, nah, l.Ziel, mBleiben) : b <= gr); }).ToList();
        int sp = x.FindIndex(y => y.L.Spieler); if (sp >= 0 && antwort && wunsch is Abenteuertat.Mitnehmen or Abenteuertat.HilfeRufen or Abenteuertat.HilfeHolen or Abenteuertat.Pause or Abenteuertat.Zuruecklassen) { if (dorf && wunsch == Abenteuertat.HilfeHolen) return (true, HoleHilfe(g, helfer, aus.Tage)); if (g.Leiter == x[sp].L.Nummer || x.Count == 1) for (int i = 0; i < x.Count; i++) { bool er = i == sp; x[i] = x[i] with { Traegt = wunsch == Abenteuertat.Mitnehmen && (er || x[i].Traegt), Bleibt = wunsch == Abenteuertat.Pause && (er || x[i].Bleibt) }; } else x[sp] = x[sp] with { Traegt = wunsch == Abenteuertat.Mitnehmen, Bleibt = wunsch is Abenteuertat.Pause or Abenteuertat.Mitnehmen }; if (wunsch != Abenteuertat.HilfeRufen) rufen = false; }
        else if (sp >= 0)
        {
            var y = x[sp]; var mo3 = new[] { mTragen, mBleiben, mGehen }; var sagt = Meinungen(y.P, mo3, new[] { y.Tragen, y.Bleiben, y.Gehen }, y.Grenze); Abenteuerwahl M(Abenteuertat tat, double ge, double tage, Moeglichkeit mo) => new(tat, ge, tage) { Meinung = sagt[Array.FindIndex(mo3, z => ReferenceEquals(z, mo))] }; var m = new List<Abenteuerwahl>(); if (rufen) m.Add(M(Abenteuertat.HilfeRufen, y.Bleiben, 1, mBleiben)); if (tragbar) m.Add(M(Abenteuertat.Mitnehmen, y.Tragen, aus.Tage * doppelt, mTragen)); if (dorf) m.Add(M(Abenteuertat.HilfeHolen, y.Bleiben, 2 * aus.Tage, mBleiben)); m.Add(M(Abenteuertat.Pause, y.Bleiben, haelt, mBleiben)); m.Add(M(Abenteuertat.Zuruecklassen, y.Gehen, aus.Tage, mGehen)); int rat = rufen ? 0 : tragbar && y.Traegt && tragen != HilfeAussicht.Keine ? 0 : dorf ? m.Count - 3 : y.Bleibt ? m.Count - 2 : m.Count - 1; Frage = new Abenteuerfrage(g.Nr, Lagenart.Not, opfer.Nummer, m, rat); return null;
        }
        if (rufen && RufeHilfe(g, helfer[0].Nummer, false)) return (true, Abenteuertat.Warten); if (!KannRufen(g, false) && !g.KeineHilfeGemeldet) { g.KeineHilfeGemeldet = true; Melde(g, "berg.keine_hilfe").Mit(("grund", KeineHilfe(g, false)), ("um_wen", opfer.Nummer)); }
        int traeger = x.Count(y => y.Traegt) + helfer.Count(l => !l.Koerper.EntscheidetMit); if (tragbar && traeger >= braucht && (tragen != HilfeAussicht.Keine || sp >= 0 && wunsch == Abenteuertat.Mitnehmen))
        {
            foreach (var l in liegen) if (g.Mitgenommen.Add(l.Nummer)) { if (g.Mitgenommen.Count <= g.Kamele) Melde(g, "abenteuer.auf_kamel", new[] { l.Nummer }); else if (l.Koerper.Gehen.Kann == Kann.NurGestuetzt) Melde(g, "berg.wird_begleitet", new[] { x[0].L.Nummer, l.Nummer }).Mit(("grund", Bergtour.Schlimmstes(l) is null ? "schwach" : "verletzt"), ("verletzung", Bergtour.Schlimmstes(l))); else Melde(g, "abenteuer.zieht_ihn", null, new object[] { braucht }); foreach (var y in x) if (y.Traegt) Trage(y.L.Nummer, l.Nummer, Folgeart.Geholfen, 1); }
            if (!g.GibtAuf) KehreUm(g); return (false, default);
        }
        if (dorf && sp < 0) return (true, HoleHilfe(g, helfer, aus.Tage));
        // Bei ihm bleiben, solange es für sie selbst noch reicht. Vielleicht erholt er sich
        var geht = x.Where(y => !y.Bleibt && y.Gehen <= Math.Max(y.Bleiben, y.Grenze)).Select(y => y.L).ToList(); if (geht.Count == 0) { if (aussicht == HilfeAussicht.Keine && neu && g.BeiIhm != opfer.Nummer) { g.BeiIhm = opfer.Nummer; Melde(g, "berg.bleibt_bei_ihm", new[] { x[0].L.Nummer, opfer.Nummer }); } return (true, Heutiges(g).Sturm ? Abenteuertat.Aussitzen : Abenteuertat.Pause); }
        foreach (var l in helfer) if (x.All(y => y.L != l)) geht.Add(l);              // wer benommen ist, geht mit denen, die gehen
        bool spieler = g.Lebende.Any(l => l.Spieler); foreach (var l in geht) { Zurueckgelassen.Add((l.Nummer, opfer.Nummer)); Melde(g, "berg.zurueckgelassen", new[] { l.Nummer, opfer.Nummer }).Mit(("hoffnung", aussicht != HilfeAussicht.Keine), ("lebt", true), ("verletzung", Bergtour.Schlimmstes(opfer))); var z = U.Not.HatZurueckgelassen; _bez?.Aendere(opfer.Nummer, l.Nummer, z.Vertrauen, z.Sympathie); U.G.Erlebt(l.Koerper, l.Gemuet, l.Wesen, Erlebnis.Zurueckgelassen, Morgen, _w, naehe: l.Naehe(opfer.Nummer)); }
        var weg = Trenne(g, geht, false); if (g.GibtAuf) weg.AufgebenBis = g.AufgebenBis; else { foreach (int o in g.Nachschub) weg.Nachschub.Add(o); g.Nachschub.Clear(); (weg.NeuEntscheiden, weg.Anlass) = (true, Lagenart.Not); } g.Mitgenommen.Clear(); return (true, Heutiges(g).Sturm ? Abenteuertat.Aussitzen : Abenteuertat.Pause);
    }

    // ---- Spalten (P112, P113) ----------------------------------------------------------------------------------------------------------------------------------------

    private void InDieSpalte(Abenteuergruppe g, Mitglied opfer, double uhr)
    {
        int n = Geher(g).Count(); var (m, gehalten, mit) = U.Treffer.WirfSpalte(Math.Min(4, n), _w); var rein = new List<Mitglied> { opfer }; if (mit && Geher(g).FirstOrDefault(l => l != opfer) is { } zweiter) rein.Add(zweiter); int wand = U.Bergung.WirfWand(_w);
        foreach (var l in rein)
        {
            var s = U.Gefahr.Spaltensturz(m); var folge = Treffer.Wirf(s.Tot, s.Schwer, s.Leicht, _w); var art = gehalten && folge == Unfallfolge.Heil ? "berg.spalte_gehalten" : "berg.in_der_spalte"; Melde(g, art, new[] { l.Nummer }, null, uhr % 24); U.K.Verunglueckt(l.Koerper, new Unfall(Unfallursache.Spalte, folge, m, gehalten, uhr % 24, null, true), _w, Meldungen);
            if (!l.Lebt) { Gestorben(g, l, uhr); continue; } g.InSpalte[l.Nummer] = new() { Tiefe = m, Wand = wand, Verletzt = folge, Gehalten = gehalten }; Verletzt(g, l, folge >= Unfallfolge.Schwer ? 3 : folge == Unfallfolge.Leicht ? 1 : 0, uhr);
        }
    }
    private void Verletzt(Abenteuergruppe g, Mitglied m, int stufe, double uhr)
    {
        var jetzt = Heute.ToDateTime(new TimeOnly(12, 0)); if (stufe > 0) U.G.Erlebt(m.Koerper, m.Gemuet, m.Wesen, Erlebnis.SelbstVerletzt, jetzt, _w, stufe); if (stufe < 3) return; (g.NeuEntscheiden, g.Anlass) = (true, Lagenart.Koerper); foreach (var l in g.Lebende) if (l != m) U.G.Erlebt(l.Koerper, l.Gemuet, l.Wesen, Erlebnis.AndererSchwerVerletzt, jetzt, _w, naehe: l.Naehe(m.Nummer), dringend: true); Schwer(g, Tourlage.VerletztOderTot);
    }

    /// <summary>
    /// Aus der Spalte kommen, wie am Berg (P113): Sind genug da, ziehen sie ihn, zu zweit zieht der Partner, sonst sucht er einen Ausgang oder klettert. ANNAHME: Gelingt es heute nicht, versuchen sie es morgen wieder, nur hinausklettern geht nicht öfter als am Berg.
    /// </summary>
    /// <returns>Die Stunden, die es gedauert hat.</returns>
    private double Berge(Abenteuergruppe g, double stunden, Dictionary<int, double>? her)
    {
        double fort = 0; var luft = Heutiges(g).Luft[1];
        foreach (var (nr, s) in g.InSpalte.ToArray())
        {
            var m = g.Von(nr); if (!m.Lebt) { g.InSpalte.Remove(nr); continue; } var helfer = Geher(g).ToArray(); var partner = helfer.MaxBy(l => l.Koerper.Koennen(Faehigkeit.Kraft))?.Geher; bool raus = false;
            bool Versuch(Spaltenweg weg, int versuch = 0)
            {
                if (!m.Lebt || fort >= stunden || U.Bergung.Aussicht(weg, m.Geher, partner, s.Tiefe, s.Verletzt, s.Wand, versuch) is not var (c, h)) return false; fort += h;
                foreach (var l in g.Lebende.ToArray()) { U.K.Raste(l.Koerper, h, new Rastplatz(Platzart.OhneSchutz, true), luft, _w, Meldungen); if (!l.Lebt) Gestorben(g, l, 12); } bool geht = m.Lebt && _w.Random() < c; if (!geht && m.Lebt) Melde(g, "berg.spalte_fest", new[] { nr }, null, 12).Mit(("womit", weg), ("meter", s.Tiefe)); return geht;
            }
            raus = helfer.Length >= 2 ? Versuch(Spaltenweg.MehrereZiehen) : helfer.Length == 1 && (Versuch(Spaltenweg.PartnerZieht) || Versuch(Spaltenweg.PartnerZieht) || Versuch(Spaltenweg.PartnerZieht)); if (!raus && s.Gehalten) raus = Versuch(Spaltenweg.SelbstAmSeil); if (!raus) raus = Versuch(Spaltenweg.Ausgang);
            while (!raus && m.Lebt && s.Verletzt < Unfallfolge.Schwer && s.Versuche < 4 && fort < stunden) { if (raus = Versuch(Spaltenweg.Hinausklettern, s.Versuche++)) break; var z = U.Bergung.WirfZurueck(s.Tiefe, _w); if (z > Unfallfolge.Heil) U.K.Verunglueckt(m.Koerper, new Unfall(Unfallursache.Spalte, z, s.Tiefe, false), _w, Meldungen); if (z > s.Verletzt) s.Verletzt = z; if (!m.Lebt) Gestorben(g, m, 13); }
            if (raus) { g.InSpalte.Remove(nr); Melde(g, "berg.aus_der_spalte", new[] { nr }, null, 14).Mit(("stunden", Math.Max(1, (int)Math.Round(fort))), ("meter", s.Tiefe)); } else if (m.Lebt && !s.Gemeldet) { s.Gemeldet = true; Melde(g, "berg.braucht_hilfe", new[] { nr }, null, 15).Mit(("lage", "spalte"), ("meter", s.Tiefe), ("verletzung", Bergtour.Schlimmstes(m))); }
        }
        if (her is not null) foreach (var l in g.Lebende) her[l.Nummer] = Math.Min(16, fort); return fort;
    }

    // ---- Versorgen und sterben -----------------------------------------------------------------------------------------------------------------------------------------

    /// <summary>Abends versorgt der Beste die anderen, mit dem, was an Medizin da ist (P120, P322).</summary>
    private void Versorge(Abenteuergruppe g)
    {
        foreach (var p in g.Lebende.ToArray())
        {
            if (g.InSpalte.ContainsKey(p.Nummer)) continue; var wer = g.Lebende.Where(l => l != p && l.Koerper.EntscheidetMit && !g.InSpalte.ContainsKey(l.Nummer)).MaxBy(l => l.Koerper.Koennen(Faehigkeit.Ueberleben)); if (wer is null) continue; bool half = false;
            foreach (var was in new[] { Behandlung.Verbinden, Behandlung.Schienen }) for (int i = 0; i < 4 && U.K.Versorge(was, wer.Koerper, p.Koerper, Heute.Year, g.Medizin) is { Geht: true } v; i++) { g.Medizin -= v.Medizin; half = true; }
            if (p.Koerper.OedemAufgehalten < 24 && U.K.Versorge(Behandlung.Hoehenmedizin, wer.Koerper, p.Koerper, Heute.Year, g.Medizin) is { Geht: true } h) { g.Medizin -= h.Medizin; Melde(g, "berg.medizin", new[] { p.Nummer }, null, 20).Mit(("noch", g.Medizin >= 1), ("helfer", wer.Nummer), ("verletzung", Bergtour.Oedem(p))); } if (half) { Melde(g, "berg.versorgt", new[] { wer.Nummer, p.Nummer }, null, 20).Mit(("verletzung", Bergtour.Schlimmstes(p))); Trage(wer.Nummer, p.Nummer, Folgeart.Geholfen, 1); }
        }
    }

    private void Gestorben(Abenteuergruppe g, Mitglied m, double uhr)
    {
        if (!g.Tote.Add(m.Nummer)) return; Tode[m.Nummer] = (Heute, uhr % 24, g.Km); g.Mitgenommen.Remove(m.Nummer); g.InSpalte.Remove(m.Nummer); Melde(g, "berg.tot", new[] { m.Nummer }, new object[] { (int)m.Koerper.Ursache }, uhr % 24).Mit(("ursache", m.Koerper.Ursache)); (g.NeuEntscheiden, g.Anlass) = (true, Lagenart.Not); if (g.Leiter == m.Nummer) NeuerLeiter(g);
        foreach (var l in g.Lebende.ToArray()) U.G.Erlebt(l.Koerper, l.Gemuet, l.Wesen, Erlebnis.TodDaneben, Abends, _w, naehe: l.Naehe(m.Nummer), dringend: g.InSpalte.Count > 0 || g.Lebende.Any(x => x.Koerper.Gehen.Kann != Kann.Selbst)); Schwer(g, Tourlage.VerletztOderTot);
    }
}
