using System.Text.Json.Nodes;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Geld;
using MountainMaster.Kern.Karriere.Planung;

namespace MountainMaster.Kern.Seiten.Karriere;

/// <summary>Eine geplante Fahrt (oberflaeche/trip.png und expedition_plan.png, P92, P304, Anfrage 76): wohin, wann, wer, was noch fehlt und bis wann. Ändern kann man sie nur als Leiter.</summary>
public sealed class FahrtSeite : Blattseite
{
    internal FahrtSeite(Spielkern kern, Karriereablauf ablauf) : base(kern, ablauf, Karriereseitennamen.Fahrt, "Eine geplante Fahrt mit allem, was noch zu tun ist") { }
    private Fahrt? Die => K.Fahrten.Finde(A.Fahrt) is { } f && f.Leute.Contains(K.Spieler) ? f : null;
    protected override string Titel => Die is { } f ? Bergname(f.Ziel) : "";
    protected override string? Zurueck { get { return K.Lage == Lebenslage.Zuhause ? Karriereseitennamen.Vorhaben : Karriereseitennamen.Reise; } }
    private const int Zahl5 = 5;
    /// <summary>Nur für die Frage, was die Tour wert ist: Ein Firmenteam zählt wie eine große Expedition mit vielen Trägern.</summary>
    private const int Firmenteam = 20;
    private static readonly Expeditionsart[] Arten = { Expeditionsart.Alpinstil, Expeditionsart.Selbststaendig, Expeditionsart.Unterstuetzt, Expeditionsart.Belagerung };
    private Planlinie? Linie(Fahrt f) => (K.Seiten as Seitenthema)?.Linien.GetValueOrDefault(f.Nr);

    protected override IEnumerable<Block> Bloecke()
    {
        int ich = K.Spieler; if (Die is not { } f) { yield return new Block("dahin", T("karriere_fahrt.vorbei"), "breit", true, Array.Empty<Blattzeile>()); yield break; }
        bool leite = f.Leiter == ich, offen = f.Stand == Fahrtstand.Geplant; bool firma = K.Expeditionen.Firmenfahrt(f.Nr); string nurLeiter = !offen ? T("karriere_fahrt.schon_los") : firma ? T("karriere_fahrt.firma_fest") : leite ? "" : T("karriere_fahrt.nur_leiter", ("name", NameVon(f.Leiter))); var linie = Linie(f);
        var z = new List<Blattzeile>
        {
            new(T("karriere_tour.route"), linie is null ? Routenname(f.Ziel, f.Route) : Linienname(linie), "", new Knopf("in_3d", T("karriere_tour.in_3d"), () => (Kern.Werte as Spiel.Spielwerte)?.KarriereAnsehen(f.Ziel, f.Route, linie, Name, x => { if (x is var (_, route, neu) && nurLeiter.Length == 0) NimmRoute(f, route, neu); }), Ohne3D(f.Ziel))),
            new(T("karriere_fahrt.wann"), Von(f.Abreise, f.Rueckkehr)) { Id = "ab", Pfeile = nurLeiter.Length > 0 ? null : r => Verschiebe(f, f.Abreise.AddDays(7 * Math.Sign(r))) },
            new(T(f.Art == Fahrtart.Abenteuer ? "karriere_tour.unterwegs" : "karriere_fahrt.am_berg"), Von(f.BergAb, f.BergBis)), new(T("karriere_fahrt.leiter", Frau(f.Leiter)), leite ? T("karriere_fahrt.du") : NameVon(f.Leiter)),
        };
        if (Karriereregeln.IstAbenteuer(f.Ziel)) z[0] = new(T("karriere_tour.strecke"), F.Strecke(Kern.Abenteuerweg(f.Ziel).LaengeKm));
        if (offen && K.Leute.KrankBis(ich) is { } krank && krank >= f.Abreise) z.Add(new(T("karriere_fahrt.verletzt"), T("karriere_fahrt.verletzt_bis", ("tag", F.TagMonatJahr(krank))), "achtung")); if (offen && linie is null && !K.Planung.KannVor(f.Leute, f.Ziel, f.Route)) z[0] = z[0] with { Art = "achtung", Unten = T(f.Leute.Count == 1 ? "karriere_planung.keiner_vor_allein" : "karriere_planung.keiner_vor") };
        var aufstellung = K.Expeditionen.Von(f.Nr); if (offen && Wertzeile(K.Ruhm.WasWaereEsWert(ich, new Tourfrage(f.Ziel, linie is null ? f.Route : linie.GleichWie, f.BergAb.AddDays((f.BergBis.DayNumber - f.BergAb.DayNumber) / 2), firma ? Firmenteam : f.Leute.Count, f.Art == Fahrtart.Expedition, firma ? Firmenteam : aufstellung?.HochtraegerZahl ?? 0, firma || aufstellung?.Flaschen > 0, f.Stil, linie is { GleichWie.Length: 0 }, linie?.Weitere, linie?.Gerade ?? false, linie?.Fels ?? 0, linie?.Eis ?? 0, linie?.Hoehenmeter ?? 0)), f.Art == Fahrtart.Abenteuer) is { } wz) z.Insert(1, wz);
        if (offen) z.AddRange(NochVerletzt(f.Abreise)); if (firma) z.Add(new(T("karriere_fahrt.firma"), T("karriere_fahrt.firma_satz"))); if (K.Zeit.Reisewege(f) is { } weg) z.Add(new(T(offen ? "karriere_tour.anreise" : "karriere_anreise.zurueck"), Reisewort(weg, f), "", Zu("anreise", T(weg.Gebucht ? "karriere_zuhause.ansehen" : "karriere_anreise.waehlen"), Karriereseitennamen.Anreise, () => A.Anreise = f.Nr))); z.Add(Erlaubnis(f, offen, leite)); z.Add(Ausruestungszeile(ich, f.Ziel, f.Route, f.Art));
        if (offen && K.Beziehungen.Partner is { } zuhause && !f.Leute.Contains(zuhause.Nummer) && K.Beziehungen.WasSagtDieFamilie(ich, f.Ziel, f.Abreise, f.Rueckkehr) is not Familienantwort.KeinPartner and var sagt) z.Add(new(K.Bestand[zuhause.Nummer].Kletterer.Vorname, T("karriere_familie.sagt_" + sagt.ToString().ToLowerInvariant()), sagt == Familienantwort.Einverstanden ? "ok" : "achtung"));
        string art = A.Absagen == f.Nr ? "karriere_fahrt.wirklich" : "karriere_fahrt.absagen"; var knoepfe = new List<Knopf> { new("absagen", T(art), () => { if (A.Absagen != f.Nr) { A.Absagen = f.Nr; if (firma && K.Expeditionen.FirmaAbsagenKostet(ich)) A.Meldung = T("karriere_fahrt.firma_absagen"); return null; } A.Absagen = 0; VorhabenSeite.SageAb(K, f); return Karriereseitennamen.Vorhaben; }, offen ? "" : T("karriere_fahrt.schon_los")) }; if (leite && offen && !firma && f.Art == Fahrtart.Expedition) knoepfe.Add(new("jahr", T("karriere_fahrt.jahr_spaeter"), () => { Verschiebe(f, f.Abreise.AddYears(1), true); return null; }, K.Planung.GehtEinJahrSpaeter(f.Nr) ? "" : T("karriere_fahrt.jahr_geht_nicht"))); if (A.Absagen == f.Nr) knoepfe.Add(new("bleibt", T("karriere_fahrt.doch_nicht"), () => { A.Absagen = 0; if (firma) A.Meldung = ""; return null; }));
        yield return new Block("fahrt", T("karriere_tour.plan"), "links", false, z, knoepfe.ToArray()) { Text = A.Meldung.Length > 0 ? new[] { A.Meldung } : Array.Empty<string>() };
        if (Aufstellung(f, nurLeiter) is { } plan) yield return plan;
        var fristen = K.Expeditionen.Fristen(f.Nr); if (fristen.Count > 0) yield return new Block("fristen", T("karriere_fahrt.fristen"), "rechts", true, fristen.Select(x => new Blattzeile(T("karriere_fahrt.frist_" + x.Art.ToString().ToLowerInvariant()), Laeuft(f, x) ? T("karriere_fahrt.gen_laeuft") : x.Erledigt ? T("karriere_fahrt.erledigt") : F.Tag(x.Bis), Laeuft(f, x) ? "" : x.Erledigt ? "ok" : x.Bis <= K.Heute.AddDays(14) ? "achtung" : "")).ToArray());
        else if (Foto(f.Ziel, f.Route, linie) is { } bild) yield return new Block("bild", "", "rechts", true, Array.Empty<Blattzeile>()) { Foto = bild };
        if (Mitlauf(f) is { } ml) yield return ml; yield return Wer(f, nurLeiter); yield return Kosten(f, ich);
    }

    private void NimmRoute(Fahrt f, string route, Planlinie? linie)
    {
        if (!K.Expeditionen.RouteErlaubt(f.Nr, linie?.GleichWie ?? route) || linie is { GleichWie.Length: 0 } && !K.Expeditionen.RouteErlaubt(f.Nr, "-")) { A.Meldung = T("karriere_expeditionen.mitlauf_geht_nicht_route"); return; }
        K.Verteiler.Schritt(() => { string neu = linie is null ? route : linie.GleichWie; if (neu != f.Route) K.Fahrten.SetzeZiel(f, f.Ziel, neu); }); if (K.Seiten is Seitenthema th) { if (linie is { GleichWie.Length: 0 }) th.Linien[f.Nr] = linie; else th.Linien.Remove(f.Nr); } A.Meldung = "";
    }
    private void Verschiebe(Fahrt f, DateOnly tag, bool umEinJahr = false)
    {
        if (tag <= K.Heute) return;
        // Was das die Genehmigung kostet, steht vorher da. Erst beim zweiten Mal wird verschoben
        if (K.Expeditionen.WennVerschoben(f.Nr, tag) is { } u && A.Verschieben != (f.Nr, tag)) { A.Verschieben = (f.Nr, tag); A.Meldung = T(u.Geht ? "karriere_fahrt.umbuchen" : "karriere_fahrt.verfaellt", ("m", F.Zahl(u.Kosten))); return; }
        A.Verschieben = default; IReadOnlyList<int> nein = Array.Empty<int>(); bool bestaetigt = K.Expeditionen.WennVerschoben(f.Nr, tag) is { Geht: true }; K.Verteiler.Schritt(() => { if (umEinJahr) K.Planung.VerschiebeUmEinJahr(f.Nr); else nein = K.Fahrten.Verschiebe(f, tag); }); if (bestaetigt && K.Fragen.Offen.FirstOrDefault(q => q.Art == "expeditionen/umbuchen" && q.Zahl == f.Nr) is { } um) K.Fragen.Beantworte(um.Nr, 0);      // was es kostet, stand schon da, er hat es gerade bestätigt
        A.Meldung = nein.Count == 0 ? "" : T("karriere_fahrt.koennen_nicht", ("namen", Namen(nein)));
    }

    /// <summary>Was mit einer großen Expedition oder einem eigenen Team auf derselben Genehmigung ausgemacht ist (P235).</summary>
    private Block? Mitlauf(Fahrt f)
    {
        var x = K.Expeditionen; bool sie = false; int team = f.Nr; if (x.Mitlauf(f.Nr) is not { } m) { team = x.TeamBei(f.Nr); if (team == 0 || x.Mitlauf(team) is not { } n) return null; (m, sie) = (n, true); } if (K.Fahrten.Finde(sie ? team : m.Dach) is not { } andere || K.Fahrten.Finde(team) is not { } t) return null;
        return new Block("mitlauf", T(sie ? "karriere_fahrt.mitlauf_sie" : "karriere_fahrt.mitlauf", ("name", NameVon(andere.Leiter))), "rechts", false, Array.Empty<Blattzeile>()) { Text = x.Mitlaufzeilen(m.Dach, t.Leute.Count, m.Was, sie).ToArray() };
    }

    private bool Laeuft(Fahrt f, Frist x) => x.Art == Fristart.Genehmigung && K.Expeditionen.AntragLaeuft(f.Nr);
    private Blattzeile Erlaubnis(Fahrt f, bool offen, bool leite)
    {
        var g = K.Expeditionen.Genehmigung(f.Leiter, f.Ziel, f.Abreise, f.Leute.Count); string name = T("karriere_tour.genehmigung"); if (g.Stand == Genehmigungsstand.Unnoetig) return new(name, T("karriere_tour.gen_keine")); if (K.Expeditionen.DarfLos(f.Nr)) return new(name, T("karriere_fahrt.gen_da"), "ok"); if (K.Expeditionen.AntragLaeuft(f.Nr)) return new(name, T("karriere_fahrt.gen_laeuft"));
        return new(name, T("karriere_fahrt.gen_fehlt"), "achtung", offen && leite ? new[] { new Knopf("antrag", T("karriere_fahrt.beantragen"), () => { K.Verteiler.Schritt(() => K.Expeditionen.Beantrage(f.Nr)); A.Meldung = K.Expeditionen.AntragLaeuft(f.Nr) ? T("karriere_fahrt.beantragt") : ""; return null; }, g.Stand == Genehmigungsstand.Gesperrt ? T("karriere_tour.gen_zu") : "") } : Array.Empty<Knopf>());
    }

    private Block? Aufstellung(Fahrt f, string nurLeiter)
    {
        if (f.Art != Fahrtart.Expedition || K.Expeditionen.Firmenfahrt(f.Nr) || K.Expeditionen.Von(f.Nr) is not { } p) return null; var gehen = Arten.Where(a => a == p.Art || K.Expeditionen.Stelle(a, f.Leiter, f.Ziel, f.Abreise, f.Leute.Count) is not null).ToArray(); void Setze(Aufstellung neu) => K.Verteiler.Schritt(() => K.Expeditionen.Stelle(f.Nr, neu));
        var weg = Fussweg(f); var z = new List<Blattzeile>
        {
            new(T("karriere_tour.wie"), T("karriere_fahrt.art_" + p.Art.ToString().ToLowerInvariant())) { Id = "art", Pfeile = nurLeiter.Length > 0 || gehen.Length < 2 ? null : r => { if (K.Expeditionen.Stelle(gehen[Schritt(Math.Max(0, Array.IndexOf(gehen, p.Art)), r, gehen.Length)], f.Leiter, f.Ziel, f.Abreise, f.Leute.Count) is { } neu) Setze(neu); } },
            new(T("karriere_fahrt.kletterer"), T("karriere_fahrt.von_noetig", ("zahl", f.Leute.Count), ("braucht", p.Gebraucht)), f.Leute.Count < p.Gebraucht ? "achtung" : ""),
        };
        if (p.HochtraegerZahl > 0) z.Add(new(T("karriere_fahrt.hochtraeger"), F.Zahl(p.HochtraegerZahl))); if (p.Flaschen > 0) z.Add(new(T("karriere_fahrt.flaschen"), F.Zahl(p.Flaschen))); if (weg.Gehtage >= 1) z.Add(new(T("karriere_fahrt.anmarsch"), T("karriere_fahrt.anmarsch_wert", ("ort", Ort(weg.Basislager)), ("tage", Tage((int)Math.Ceiling(weg.Gehtage) + (K.Expeditionen.Anmarsch(f.Nr)?.Ruhetage ?? weg.Ruhetage))))));
        if (K.Expeditionen.Anmarsch(f.Nr) is { } am)
        {
            void Neu(int? ruhe, int? tiere) { bool geht = false; K.Verteiler.Schritt(() => geht = K.Expeditionen.SetzeAnmarsch(f.Nr, ruhe, tiere)); A.Meldung = geht ? "" : T("karriere_fahrt.nicht_laenger"); }
            z.Add(new(T("karriere_reise.ruhetage"), Tage(am.Ruhetage)) { Id = "ruhetage", Pfeile = nurLeiter.Length > 0 ? null : r => { if (am.Ruhetage + Math.Sign(r) >= 0) Neu(am.Ruhetage + Math.Sign(r), null); } });
            if (am.Hoechstens > 0) z.Add(new(T("karriere_reise.tiere"), T("karriere_fahrt.tiere_wert", ("tiere", T("seite.tier_" + Leiten.Marschregeln.Kennung(am.Tier) + (am.Tiere == 1 ? "_eins" : ""), ("zahl", F.Zahl(am.Tiere)))), ("traeger", F.Zahl(am.Traeger)), ("m", M((int)Math.Round(am.AmTag))))) { Id = "tiere", Pfeile = nurLeiter.Length > 0 || K.Geld.IstBezahlt(f.Nr) ? null : r => Neu(null, Math.Max(0, am.Tiere + Math.Sign(r))) });
        }
        var quelle = K.Expeditionen.Wetterquelle(f.Nr); double wetter = K.Expeditionen.Wetterkosten(quelle, f.Abreise.Year); z.Add(new(T("seite.plan_bericht"), T("seite.plan_wetter_" + quelle.ToString().ToLowerInvariant()) + (wetter > 0 ? ", " + T("karriere_fahrt.am_tag", ("m", F.Zahl(wetter, 2))) : "")) { Id = "wetter", Pfeile = nurLeiter.Length > 0 || K.Geld.IstBezahlt(f.Nr) ? null : r => K.Verteiler.Schritt(() => K.Expeditionen.SetzeWetterquelle(f.Nr, (Welt.Wetterquelle)Schritt((int)quelle, r, 3))) });
        foreach (var g in K.Expeditionen.Eingelagertes(K.Spieler)) z.Add(new(T("karriere_fahrt.eingelagert"), T("karriere_fahrt.eingelagert_wert", ("kg", F.Zahl(g.Kg)), ("berg", Bergname(g.Bei)))));
        return new Block("aufstellung", T("karriere_fahrt.aufstellung"), "links", false, z, f.Leiter == K.Spieler ? new[] { Zu("leiten", T("karriere_leiten.titel"), Karriereseitennamen.Leiten) } : Array.Empty<Knopf>());
    }

    private Block Wer(Fahrt f, string nurLeiter)
    {
        var z = f.Leute.Select(w => new Blattzeile(w == K.Spieler ? T("karriere_fahrt.du") : NameVon(w), w == f.Leiter ? T("karriere_fahrt.leitet") : K.Planung.AntwortAm(f.Nr, w) is { } am ? T("karriere_fahrt.antwortet_am", ("tag", F.TagMonat(am))) : "") { Gesicht = w }).ToList();
        string spaet = K.Planung.FragenBis(f.Ziel, f.Abreise, f.Rueckkehr) < K.Heute ? T("karriere_fahrt.zu_spaet_fragen") : ""; if (nurLeiter.Length == 0) foreach (var m in K.Planung.WerKaemeMit(K.Spieler, f.Ziel, f.Route, f.Abreise, f.Rueckkehr).Where(m => m.Ja && !f.Leute.Contains(m.Wer) && K.Bestand.Lebt(m.Wer)).Take(Zahl5)) { int wer = m.Wer; bool gefragt = A.Eingeladen.Contains((f.Nr, wer)); z.Add(new Blattzeile(NameVon(wer), Kern.Texte.Hole(Planungstexte.Sagt(K, m)), "", new Knopf("lade" + wer, T("karriere_fahrt.einladen"), () => { if (f.Art == Fahrtart.Expedition) { (A.Fahrt, A.AngebotFuer, A.Angebot) = (f.Nr, (f.Nr, wer), K.Expeditionen.Uebliches(f.Nr, wer)); return Karriereseitennamen.Leiten; } A.Eingeladen.Add((f.Nr, wer)); K.Verteiler.Schritt(() => K.Expeditionen.LadeEin(f.Nr, wer)); return null; }, gefragt ? K.Planung.AntwortAm(f.Nr, wer) is { } am ? T("karriere_fahrt.antwortet_am", ("tag", F.TagMonat(am))) : T("karriere_fahrt.gefragt") : spaet)) { Gesicht = wer }); }
        return new Block("wer", T("karriere_fahrt.wer"), "rechts", false, z);
    }

    /// <summary>Bis zum Zahltag kann der Leiter die Flüge mit Nachschub noch bestellen oder weglassen.</summary>
    private Knopf? Nachschubknopf(Fahrt f, int ich) => f.Leiter != ich || f.Art != Fahrtart.Abenteuer || f.Stand != Fahrtstand.Geplant || K.Geld.IstBezahlt(f.Nr) || Kern.Nachschubfluege(f.Ziel, f.Abreise.Year) == 0 ? null : new Knopf("nachschub", T(f.OhneNachschub ? "karriere_tour.nachschub_mit" : "karriere_tour.nachschub_ohne"), () => { K.Verteiler.Schritt(() => K.Fahrten.StelleNachschub(f, !f.OhneNachschub)); return null; });
    private Block Kosten(Fahrt f, int ich)
    {
        if (K.Expeditionen.Firmenfahrt(f.Nr)) return new Block("kosten", T("karriere_tour.kosten"), "rechts", false, new List<Blattzeile> { new(T("karriere_fahrt.firma_zahlt"), T("karriere_fahrt.firma_alles"), "ok"), new(T("karriere_fahrt.firma_lohn"), M(K.Expeditionen.Abgemacht(f.Nr, ich)?.Betrag ?? 0)), new(T("karriere_zuhause.konto"), M(K.Geld.Konto(ich))) });
        var k = K.Geld.Kosten(f.Leiter, f.Ziel, f.Art, f.Leute.Count, f.Abreise, f.BergBis.DayNumber - f.BergAb.DayNumber + 1, K.Expeditionen.Von(f.Nr)); var z = k.Posten.Where(p => p.Betrag > 0).Select(p => new Blattzeile(Kern.Texte.Hole(Geldtexte.Von(new Buchung(K.Heute, p.Was.ToString(), 0))), M(p.Betrag), "", p.Was == Zahlgrund.Nachschub && Nachschubknopf(f, ich) is { } weg ? new[] { weg } : Array.Empty<Knopf>())).ToList(); if (f.OhneNachschub && Nachschubknopf(f, ich) is { } her) z.Add(new(T("karriere_tour.nachschub"), T("karriere_tour.nachschub_keiner"), "", her)); var mein = K.Planung.WasKostetEs(ich, f); if (f.Leute.Count > 1 && k.Summe > 0) { z.Add(new(T("karriere_fahrt.summe"), M(k.Summe)) { Art = "summe" }); z.Add(new(T("karriere_fahrt.dein_teil"), M(mein.Kasse))); }
        // Was nur ihn angeht, dazu sein Teil, das ist dieselbe Zahl wie beim Planen
        if (mein.Reise > 0) z.Add(new(T("karriere_fahrt.deine_reise"), M(mein.Reise))); if (mein.Ausruestung > 0) z.Add(new(T("karriere_fahrt.fehlt_dir"), M(mein.Ausruestung))); if (mein.Lohn > 0) z.Add(new(T("karriere_fahrt.lohn_weg"), M(mein.Lohn))); z.Add(new(T("karriere_fahrt.fuer_dich"), M(mein.Summe)) { Art = "summe" });
        // Das kommt am Berg dazu und steht nicht in der Summe
        if (K.Zeit.SchutzgeldDort(f.Ziel, f.BergAb) is > 0 and var schutz) z.Add(new(T("karriere_fahrt.schutzgeld"), T("karriere_fahrt.je_person", ("m", M(schutz))), "achtung"));
        z.Add(K.Geld.IstBezahlt(f.Nr) ? new(T("karriere_fahrt.zahltag"), T("karriere_fahrt.bezahlt"), "ok") : new(T("karriere_fahrt.zahltag"), F.Tag(K.Geld.Zahltag(f)))); z.Add(new(T("karriere_zuhause.konto"), M(K.Geld.Konto(ich)))); return new Block("kosten", T("karriere_tour.kosten"), "rechts", false, z);
    }
}
