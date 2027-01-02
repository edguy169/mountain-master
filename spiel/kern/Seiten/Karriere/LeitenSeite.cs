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
    private Fahrt? Die => K.Fahrten.Finde(A.Fahrt) is { Art: Fahrtart.Expedition } f && f.Leute.Contains(Ich) ? f : K.Fahrten.Von(Ich).FirstOrDefault(f => f.Art == Fahrtart.Expedition && f.Leiter == Ich);
    private string NurLeiter(Fahrt f) => f.Stand != Fahrtstand.Geplant ? T("karriere_fahrt.schon_los") : f.Leiter == Ich ? "" : T("karriere_fahrt.nur_leiter", ("name", NameVon(f.Leiter)));
    private const int Hoechstens = 12;

    protected override IEnumerable<Knopf> Oben => K.SpielerLebt && Die is { } f ? new[] { new Knopf("absagen", T(A.Absagen == f.Nr ? "karriere_fahrt.wirklich" : "karriere_fahrt.absagen"), () => { if (A.Absagen != f.Nr) { A.Absagen = f.Nr; return null; } A.Absagen = 0; VorhabenSeite.SageAb(K, f); return Karriereseitennamen.Vorhaben; }, f.Stand == Fahrtstand.Geplant ? "" : T("karriere_fahrt.schon_los")) } : Array.Empty<Knopf>();

    protected override IEnumerable<Block> Bloecke()
    {
        if (!K.SpielerLebt) { yield return Ende; yield break; }
        if (Die is not { } f) { yield return new Block("ende", T("karriere_leiten.keine"), "breit", true, Array.Empty<Blattzeile>(), Zu("planen", T("karriere_vorhaben.neuer_plan"), Karriereseitennamen.Tour, () => A.Plan = new Tourplan())); yield break; }
        yield return Leute(f); yield return Geld(f); yield return Material(f);
    }

    private Block Leute(Fahrt f)
    {
        var plan = K.Expeditionen.Von(f.Nr); string nur = NurLeiter(f); var z = new List<Blattzeile>(); string Rolle(int w) { var a = K.Expeditionen.Abgemacht(f.Nr, w); return w == f.Leiter ? T("karriere_leiten.leitet") : a is null || a.Aufgabe == Aufgabe.Klettern ? T(a?.Hoehe == Hoehengrenze.Gipfelteam ? "karriere_leiten.gipfel" : "karriere_leiten.klettert") : T("karriere_leiten.aufgabe_" + a.Aufgabe.ToString().ToLowerInvariant()); }
        foreach (int w in f.Leute) z.Add(new Blattzeile(w == Ich ? T("karriere_fahrt.du") : NameVon(w), K.Planung.AntwortAm(f.Nr, w) is { } am ? T("karriere_fahrt.antwortet_am", ("tag", F.TagMonat(am))) : T("karriere_leiten.dabei"), "ok") { Gesicht = w, Unten = Rolle(w) }); foreach (var (w, posten) in K.Expeditionen.ImBasislager(f.Nr)) z.Add(new Blattzeile(NameVon(w), T("karriere_leiten.dabei"), "ok") { Gesicht = w, Unten = T("karriere_leiten.aufgabe_" + posten.ToString().ToLowerInvariant()) });
        foreach (var q in K.Fragen.Offen.Where(q => q.Zahl == f.Nr && q.Art is "expeditionen/gegenangebot" or "expeditionen/gast" && K.Bestand.Finde(q.Von) is not null)) z.Add(new Blattzeile(NameVon(q.Von), "", "", ZurFrage(q, true)) { Gesicht = q.Von, Unten = T("karriere_leiten.will_etwas") });
        foreach (int w in A.Eingeladen.Where(x => x.Fahrt == f.Nr && !f.Leute.Contains(x.Wer)).Select(x => x.Wer)) z.Add(new Blattzeile(NameVon(w), T("karriere_leiten.gefragt"), "achtung") { Gesicht = w, Unten = "" });
        if (_fragt && nur.Length == 0) { z.Add(Zwischen(T("karriere_leiten.wen"))); foreach (var m in K.Planung.WerKaemeMit(Ich, f.Ziel, f.Route, f.Abreise, f.Rueckkehr).Where(m => !f.Leute.Contains(m.Wer) && K.Bestand.Lebt(m.Wer) && K.Leute.KannKlettern(m.Wer) && !A.Eingeladen.Contains((f.Nr, m.Wer))).Take(Hoechstens)) { int w = m.Wer; z.Add(new Blattzeile(NameVon(w), "", "", m.Ja ? new[] { Tut("lade" + w, T("karriere_fahrt.einladen"), () => { A.Eingeladen.Add((f.Nr, w)); K.Expeditionen.LadeEin(f.Nr, w); }) with { Grund = K.Planung.FragenBis(f.Ziel, f.Abreise, f.Rueckkehr) < K.Heute ? T("karriere_fahrt.zu_spaet_fragen") : "" } } : Array.Empty<Knopf>()) { Gesicht = w, Unten = Kern.Texte.Hole(m.Ja ? Planungstexte.Ja(m.Grund) : Planungstexte.Nein(m.Nein)) }); } }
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
        int offen = g.Summe, rest = 0; foreach (var q in g.Geber) { int davon = Math.Clamp(q.Betrag, 0, offen); offen -= davon; rest += q.Betrag - davon; z.Add(new(q.Name.Length > 0 ? T("karriere_leiten.zahlt", ("name", q.Name)) : T("karriere_leiten.geber"), M(davon), "plus")); } if (rest > 0) z.Add(new(T("karriere_leiten.zusage_rest"), M(rest))); foreach (var t in g.Teile.GroupBy(t => t.Value).Where(t => t.Key > 0).OrderByDescending(t => t.Key)) z.Add(new(T(t.Count() == 1 ? "karriere_leiten.einer" : "karriere_leiten.je", ("zahl", t.Count()), ("m", M(t.Key))), M(t.Key * t.Count()), "plus"));
        z.Add(new(T("karriere_fahrt.summe"), M(g.Summe)) { Art = "summe" }); foreach (var p in g.Posten.Where(p => p.Betrag > 0).OrderByDescending(p => p.Betrag)) z.Add(new(Kern.Texte.Hole(Geldtexte.Von(new Buchung(K.Heute, p.Was.ToString(), 0))), M(p.Betrag)));
        if (NurLeiter(f).Length == 0) { k.Add(Zu("stiftung", T("karriere_leiten.stiftung"), Karriereseitennamen.Verein)); k.Add(Zu("verlag", T("karriere_leiten.verlag"), Karriereseitennamen.Buecher)); } return new Block("geld", T("karriere_leiten.geld"), "rechts", false, z, k.ToArray());
    }

    private Block Material(Fahrt f)
    {
        var m = K.Expeditionen.Material(f.Nr); string ort = Ort(K.Expeditionen.Startort(f.Ziel)); var weg = Fussweg(f); var reise = K.Zeit.Reise(Ich, f.Ziel, f.Abreise); var z = new List<Blattzeile>();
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
