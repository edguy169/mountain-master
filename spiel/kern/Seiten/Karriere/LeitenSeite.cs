using System.Text.Json.Nodes;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Geld;
using MountainMaster.Kern.Karriere.Planung;

namespace MountainMaster.Kern.Seiten.Karriere;

/// <summary>Eine große Expedition leiten (oberflaeche/lead_expedition.png, P92, P146 bis P149, P232 bis P251, Anfrage 110): der Weg bis zur Abreise, die Leute, das Geld und das Material.</summary>
public sealed class LeitenSeite : Lebensseite
{
    private bool _fragt;
    protected override void VonVorn() { base.VonVorn(); (_fragt, _geht) = (false, true); }
    internal LeitenSeite(Spielkern kern, Karriereablauf ablauf) : base(kern, ablauf, Karriereseitennamen.Leiten, "Lead an expedition (P92, P243)",
        new Angabe("weg", Typ.Liste, "die Fristen bis zum Anmarsch, je tag, name und art (fertig, jetzt oder leer)"), new Angabe("worum", Typ.Text, "Höhe, Art und Zeit")) { }
    protected override string Titel => T("karriere_leiten.titel");
    protected override string Menuepunkt => Karriereseitennamen.Vorhaben;
    protected override string? Zurueck => Die is null ? Karriereseitennamen.Vorhaben : Karriereseitennamen.Fahrt;
    private Fahrt? Die => K.Fahrten.Finde(A.Fahrt) is { Art: Fahrtart.Expedition } f && f.Leute.Contains(Ich) && !K.Expeditionen.Firmenfahrt(f.Nr) ? f : K.Fahrten.Von(Ich).FirstOrDefault(f => f.Art == Fahrtart.Expedition && f.Leiter == Ich && !K.Expeditionen.Firmenfahrt(f.Nr));
    private string NurLeiter(Fahrt f) => f.Stand != Fahrtstand.Geplant ? T("karriere_fahrt.schon_los") : f.Leiter == Ich ? "" : T("karriere_fahrt.nur_leiter", ("name", NameVon(f.Leiter)));
    private const int Hoechstens = 12;

    protected override IEnumerable<Knopf> Oben => K.SpielerLebt && Die is { } f ? new[] { new Knopf("absagen", T(A.Absagen == f.Nr ? "karriere_fahrt.wirklich" : "karriere_fahrt.absagen"), () => { if (A.Absagen != f.Nr) { A.Absagen = f.Nr; return null; } A.Absagen = 0; VorhabenSeite.SageAb(K, f); return Karriereseitennamen.Vorhaben; }, f.Stand == Fahrtstand.Geplant ? "" : T("karriere_fahrt.schon_los")) } : Array.Empty<Knopf>();

    protected override IEnumerable<Block> Bloecke()
    {
        if (!K.SpielerLebt) { yield return Ende; yield break; }
        if (Die is not { } f) { yield return new Block("ende", T("karriere_leiten.keine"), "breit", true, Array.Empty<Blattzeile>(), Zu("planen", T("karriere_vorhaben.neuer_plan"), Karriereseitennamen.Tour, () => A.Plan = new Tourplan())); yield break; }
        if (Angebot(f) is { } angebot) yield return angebot; yield return Leute(f); yield return Geld(f); yield return Material(f);
    }

    private static readonly Beitragsart[] Geldarten = { Beitragsart.Geteilt, Beitragsart.Selbstkosten, Beitragsart.Eingeladen, Beitragsart.Pro, Beitragsart.Gast };
    private static readonly Aufgabe[] Aufgaben = { Aufgabe.Klettern, Aufgabe.Stellvertreter, Aufgabe.Arzt, Aufgabe.Funk, Aufgabe.Beobachter, Aufgabe.Kamera };
    private static readonly Hoehengrenze[] Hoehen = { Hoehengrenze.Offen, Hoehengrenze.Gipfelteam, Hoehengrenze.NurBasislager };
    /// <summary>Das Angebot, bevor es rausgeht (P234): Geld, Aufgabe und wie hoch er darf, ausgefüllt mit dem, was üblich ist.</summary>
    private Block? Angebot(Fahrt f)
    {
        int w = A.AngebotFuer.Wer; if (A.Angebot is not { } a || A.AngebotFuer.Fahrt != f.Nr || f.Leute.Contains(w) || A.Eingeladen.Contains((f.Nr, w)) || NurLeiter(f).Length > 0 || K.Bestand.Finde(w) is not { Lebt: true }) return null; var z = new List<Blattzeile>(); int schritt = Math.Max(1, K.Expeditionen.Proschritt);
        Blattzeile Wahl<W>(string id, W[] alle, W jetzt, Func<W, string> wort, Func<W, Absprache> neu) => new(T("karriere_leiten.angebot_" + id), wort(jetzt)) { Id = "angebot_" + id, Pfeile = r => A.Angebot = neu(alle[Schritt(Math.Max(0, Array.IndexOf(alle, jetzt)), r, alle.Length)]), Liste = alle.Select(wort).ToArray(), Stelle = Array.IndexOf(alle, jetzt) };
        z.Add(Wahl("geld", Geldarten, a.Geld, g => T("karriere_leiten.zahlt_" + g.ToString().ToLowerInvariant()), g => a with { Geld = g, Betrag = g switch { Beitragsart.Pro => schritt, Beitragsart.Gast => K.Expeditionen.Gastbetrag, _ => 0 }, Aufgabe = g == Beitragsart.Gast ? Aufgabe.Gast : a.Aufgabe == Aufgabe.Gast ? Aufgabe.Klettern : a.Aufgabe }));
        if (a.Geld == Beitragsart.Pro) z.Add(new(T("karriere_leiten.angebot_lohn"), M(a.Betrag)) { Id = "angebot_lohn", Pfeile = r => A.Angebot = a with { Betrag = Math.Clamp(a.Betrag + schritt * Math.Sign(r), schritt, Math.Max(schritt, K.Expeditionen.Prohoechstens)) } }); else if (a.Geld != Beitragsart.Eingeladen) z.Add(new(T("karriere_leiten.angebot_anteil"), M(K.Expeditionen.Anteil(f.Nr, a))));
        if (a.Aufgabe != Aufgabe.Gast) z.Add(Wahl("aufgabe", Aufgaben, a.Aufgabe, x => T("karriere_leiten.aufgabe_" + x.ToString().ToLowerInvariant(), Frau(w)), x => a with { Aufgabe = x })); z.Add(Wahl("hoehe", Hoehen, a.Hoehe, h => T("karriere_leiten.hoehe_" + h.ToString().ToLowerInvariant()), h => a with { Hoehe = h }));
        var nein = K.Expeditionen.HindernisAngebot(f.Nr, a); var k = new[] { Tut("angebot_schicken", T("karriere_leiten.angebot_schicken"), () => { A.Eingeladen.Add((f.Nr, w)); A.Angebot = null; K.Expeditionen.LadeEin(f.Nr, w, a); }, K.Planung.FragenBis(f.Ziel, f.Abreise, f.Rueckkehr) < K.Heute ? T("karriere_fahrt.zu_spaet_fragen") : nein is null ? "" : Kern.Texte.Hole(nein), true), Zeigt("angebot_weg", T("karriere_leiten.angebot_weg"), () => A.Angebot = null) };
        return new Block("angebot", T("karriere_leiten.angebot", ("wer", NameVon(w))), "links", true, z, k) { Gesicht = w };
    }
    /// <summary>Wem die Geschichte der Tour gehört, legt der Leiter fest, bevor die Einladungen rausgehen (P294).</summary>
    private Blattzeile Rechte(Fahrt f)
    {
        var jetzt = K.Geld.Rechte(f.Nr); string Wort(Rechtestufe r) => T("karriere_leiten.rechte_" + (int)r); var fest = K.Expeditionen.RechteFest(f.Nr); bool geht = fest is null && f.Leiter == Ich;
        return new(T("karriere_leiten.rechte"), Wort(jetzt)) { Id = "rechte", Pfeile = geht ? r => { int neu = Schritt((int)jetzt, r, 3); K.Verteiler.Schritt(() => K.Geld.SetzeRechte(f.Nr, (Rechtestufe)neu)); } : null, Liste = geht ? Enum.GetValues<Rechtestufe>().Select(Wort).ToArray() : null, Stelle = (int)jetzt, Unten = geht || fest is null ? "" : Kern.Texte.Hole(fest) };
    }

    private Block Leute(Fahrt f)
    {
        var plan = K.Expeditionen.Von(f.Nr); string nur = NurLeiter(f); var z = new List<Blattzeile>(); string Rolle(int w) { var a = K.Expeditionen.Abgemacht(f.Nr, w); return w == f.Leiter ? T("karriere_leiten.leitet", Frau(w)) : a is null || a.Aufgabe == Aufgabe.Klettern ? T(a?.Hoehe == Hoehengrenze.Gipfelteam ? "karriere_leiten.gipfel" : "karriere_leiten.klettert", Frau(w)) : T("karriere_leiten.aufgabe_" + a.Aufgabe.ToString().ToLowerInvariant(), Frau(w)); }
        foreach (int w in f.Leute) z.Add(new Blattzeile(w == Ich ? T("karriere_fahrt.du") : NameVon(w), K.Planung.AntwortAm(f.Nr, w) is { } am ? T("karriere_fahrt.antwortet_am", ("tag", F.TagMonat(am))) : T("karriere_leiten.dabei"), "ok") { Gesicht = w, Unten = Rolle(w) }); foreach (var (w, posten) in K.Expeditionen.ImBasislager(f.Nr)) z.Add(new Blattzeile(NameVon(w), T("karriere_leiten.dabei"), "ok") { Gesicht = w, Unten = T("karriere_leiten.aufgabe_" + posten.ToString().ToLowerInvariant(), Frau(w)) });
        foreach (var q in K.Fragen.Offen.Where(q => q.Zahl == f.Nr && q.Art is "expeditionen/gegenangebot" or "expeditionen/gast" && K.Bestand.Finde(q.Von) is not null)) z.Add(new Blattzeile(NameVon(q.Von), "", "", ZurFrage(q, true)) { Gesicht = q.Von, Unten = T("karriere_leiten.will_etwas") });
        foreach (int w in A.Eingeladen.Where(x => x.Fahrt == f.Nr && !f.Leute.Contains(x.Wer)).Select(x => x.Wer)) z.Add(new Blattzeile(NameVon(w), T("karriere_leiten.gefragt"), "achtung") { Gesicht = w, Unten = "" });
        if (_fragt && nur.Length == 0) { z.Add(Zwischen(T("karriere_leiten.wen"))); foreach (var m in K.Planung.WerKaemeMit(Ich, f.Ziel, f.Route, f.Abreise, f.Rueckkehr).Where(m => !f.Leute.Contains(m.Wer) && K.Bestand.Lebt(m.Wer) && K.Leute.KannKlettern(m.Wer) && !A.Eingeladen.Contains((f.Nr, m.Wer))).Take(Hoechstens)) { int w = m.Wer; z.Add(new Blattzeile(NameVon(w), "", "", m.Ja || m.Nein is Neingrund.KeineLust or Neingrund.ZuLeicht or Neingrund.ZuGefaehrlich or Neingrund.KeinGeld ? new[] { Zeigt("lade" + w, T("karriere_fahrt.einladen"), () => (A.AngebotFuer, A.Angebot) = ((f.Nr, w), K.Expeditionen.Uebliches(f.Nr, w))) with { Grund = K.Planung.FragenBis(f.Ziel, f.Abreise, f.Rueckkehr) < K.Heute ? T("karriere_fahrt.zu_spaet_fragen") : "" } } : Array.Empty<Knopf>()) { Gesicht = w, Unten = Kern.Texte.Hole(Planungstexte.Sagt(K, m)) }); } }
        bool fehlen = plan is not null && f.Leute.Count < plan.Kletterer; var k = new List<Knopf> { Zeigt("fragen", T(_fragt ? "karriere_leiten.genug" : "karriere_leiten.fragen"), () => _fragt = !_fragt) with { Haupt = fehlen, Grund = nur }, Sicher("kleiner", T("karriere_leiten.kleiner"), () => _geht = K.Expeditionen.MachKleiner(f.Nr), nur.Length > 0 ? nur : _geht ? "" : T("karriere_leiten.nicht_kleiner")) };
        return new Block("leute", T("karriere_leiten.leute"), "links", false, z, k.ToArray()) { Neben = plan is null ? "" : T(f.Leute.Count < plan.Kletterer ? "karriere_leiten.von" : "karriere_leiten.zu", ("zahl", f.Leute.Count), ("alle", plan.Kletterer)) + (plan.HochtraegerZahl > 0 ? ", " + T("karriere_leiten.hochtraeger", ("zahl", plan.HochtraegerZahl)) : "") };
    }
    private bool _geht = true;

    /// <summary>Was es kostet und woher es kommt. Jede Zeile kommt aus der Kasse der Fahrt.</summary>
    private Block Geld(Fahrt f)
    {
        var g = K.Geld.GeldFuer(f.Nr); var z = new List<Blattzeile>(); var k = new List<Knopf>(); if (g is null) return new Block("geld", T("karriere_leiten.geld"), "rechts", false, z);
        // Was noch fehlt, steht oben, die einzelnen Posten darunter
        z.Add(K.Geld.IstBezahlt(f.Nr) ? new(T("karriere_fahrt.zahltag"), T("karriere_fahrt.bezahlt"), "ok") : new(g.Fehlt > 0 ? T("karriere_leiten.fehlt") : T("karriere_leiten.reicht"), g.Fehlt > 0 ? M(g.Fehlt) : T("karriere_leiten.bis", ("tag", F.TagMonatJahr(K.Geld.Zahltag(f)))), g.Fehlt > 0 ? "achtung" : "ok")); if (g.Antrag.Length > 0) z.Add(new(T("karriere_leiten.antrag", ("name", g.Antrag)), ""));
        int offen = g.Summe, rest = 0; foreach (var q in g.Geber) { int davon = Math.Clamp(q.Betrag, 0, offen); offen -= davon; rest += q.Betrag - davon; z.Add(new(q.Name.Length > 0 ? T("karriere_leiten.zahlt", ("name", q.Name)) : T("karriere_leiten.geber"), M(davon), "plus")); } if (rest > 0) z.Add(new(T("karriere_leiten.zusage_rest"), M(rest))); foreach (var t in g.Teile.GroupBy(t => t.Value).Where(t => t.Key > 0).OrderByDescending(t => t.Key))
        {
            // Jeder Anteil ist aufgerundet. Daneben steht, was zusammen wirklich gebraucht wird, damit es zur Summe darunter passt (WM-NACHFIX, 5I N42)
            int voll = t.Key * t.Count(), zusammen = voll - offen > 0 && voll - offen < t.Count() ? offen : voll; offen = Math.Max(0, offen - zusammen); z.Add(new(T(t.Count() == 1 ? "karriere_leiten.einer" : zusammen == voll ? "karriere_leiten.je" : "karriere_leiten.je_rund", ("zahl", t.Count()), ("m", M(t.Key))), M(zusammen), "plus"));
        }
        z.Add(new(T("karriere_fahrt.summe"), M(g.Summe)) { Art = "summe" }); foreach (var p in g.Posten.Where(p => p.Betrag > 0).OrderByDescending(p => p.Betrag)) z.Add(new(Kern.Texte.Hole(Geldtexte.Von(new Buchung(K.Heute, p.Was.ToString(), 0))), M(p.Betrag)));
        if (f.Leute.Count > 1 || f.Leiter == Ich) z.Add(Rechte(f)); if (NurLeiter(f).Length == 0) { k.Add(Zu("stiftung", T("karriere_leiten.stiftung"), Karriereseitennamen.Verein)); k.Add(Zu("verlag", T("karriere_leiten.verlag"), Karriereseitennamen.Buecher)); } return new Block("geld", T("karriere_leiten.geld"), "rechts", false, z, k.ToArray());
    }

    private Block Material(Fahrt f)
    {
        var m = K.Expeditionen.Material(f.Nr); string start = K.Expeditionen.Startort(f.Ziel), ort = start == K.Regeln.Berge[f.Ziel].Gebietsname ? Gebietsname(K.Regeln.Berge[f.Ziel]) : Ort(start); var weg = Fussweg(f); var reise = K.Zeit.Reise(Ich, f.Ziel, f.Abreise); var z = new List<Blattzeile>();
        if (m.Dort > 0) z.Add(new(T("karriere_leiten.dort", ("ort", ort)), F.Gewicht(m.Dort), "ok")); if (m.Daheim > 0) z.Add(new(T("karriere_leiten.daheim"), F.Gewicht(m.Daheim), "ok")); if (m.Fehlt >= 1) z.Add(new(T("karriere_leiten.noch"), F.Gewicht(m.Fehlt)));
        if (K.Expeditionen.Fristen(f.Nr).FirstOrDefault(x => x.Art == Fristart.Material) is { Erledigt: false } frist) z.Add(new(T("karriere_leiten.schicken"), T("karriere_leiten.bis", ("tag", F.TagMonat(frist.Bis))), frist.Bis <= K.Heute.AddDays(30) ? "achtung" : ""));
        z.Add(new(T("karriere_leiten.reise", ("ort", ort)), T("karriere_leiten.reise_wert", ("tage", Tage(reise.TageHin)), ("m", M(reise.Kosten))), "", K.Zeit.Reisewege(f) is null ? Array.Empty<Knopf>() : new[] { Zu("anreise", T("karriere_anreise.waehlen"), Karriereseitennamen.Anreise, () => A.Anreise = f.Nr) })); if (weg.Gehtage >= 1) z.Add(new(T("karriere_fahrt.anmarsch"), weg.Ruhetage > 0 ? T("karriere_leiten.marsch", ("tage", Tage((int)Math.Ceiling(weg.Gehtage))), ("ruhe", weg.Ruhetage)) : Tage((int)Math.Ceiling(weg.Gehtage))));
        return new Block("material", T("karriere_leiten.material"), "rechts", false, z, Zu("ausruestung", T("karriere_leiten.ausruestung"), Karriereseitennamen.Ausruestung), Zu("genehmigung", T("karriere_genehmigung.titel"), Karriereseitennamen.Genehmigung));
    }

    protected override void Mehr(JsonObject o)
    {
        var f = K.SpielerLebt ? Die : null; var fristen = f is null ? Array.Empty<Frist>() : K.Expeditionen.Fristen(f.Nr).OrderBy(x => x.Bis).ThenBy(x => x.Art).ToArray(); int jetzt = Array.FindIndex(fristen, x => !x.Erledigt);
        o["weg"] = Liste(fristen.Select((x, i) => new JsonObject { ["tag"] = x.Bis.Year == K.Heute.Year ? F.TagMonat(x.Bis) : F.TagMonatJahr(x.Bis), ["name"] = x.Art == Fristart.Genehmigung && K.Expeditionen.AntragLaeuft(f!.Nr) ? T("karriere_leiten.antrag_laeuft") : T("karriere_fahrt.frist_" + x.Art.ToString().ToLowerInvariant()), ["art"] = x.Art == Fristart.Genehmigung && K.Expeditionen.AntragLaeuft(f!.Nr) ? "" : x.Erledigt ? "fertig" : i == jetzt ? "jetzt" : "" }));
        o["worum"] = f is null ? "" : T("karriere_leiten.worum", ("berg", Bergname(f.Ziel)), ("hoehe", F.Meter(K.Regeln.Berge[f.Ziel].Hoehe)), ("art", K.Expeditionen.Von(f.Nr) is { } p ? T("karriere_fahrt.art_" + p.Art.ToString().ToLowerInvariant()) : ""), ("zeit", F.VonBis(f.Abreise, f.Rueckkehr) + " " + f.Rueckkehr.Year));
    }
}
