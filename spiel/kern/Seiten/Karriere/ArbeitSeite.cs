using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Geld;
using MountainMaster.Kern.Karriere.Ruhm;

namespace MountainMaster.Kern.Seiten.Karriere;

/// <summary>Arbeit und Geld (oberflaeche/work_money.png, P79, P138, P145, P148, Anfragen 42, 47 und 102): der Beruf und andere, das Konto, der Kredit als eine Zeile, Bücher und Filme, die Sponsoren.</summary>
public sealed class ArbeitSeite : Lebensseite
{
    internal ArbeitSeite(Spielkern kern, Karriereablauf ablauf) : base(kern, ablauf, Karriereseitennamen.Arbeit, "Work and money, Beruf, Konto und Verträge") { }
    protected override string Titel => T("karriere_arbeit.titel");
    private static readonly string[] Alle = { Berufe.Profi, Berufe.Teilzeit16, Berufe.Teilzeit11, Berufe.Teilzeit5, Berufe.Bergfuehrer, Berufe.Ski, Berufe.Wald, Berufe.Bau, Berufe.Hilfsarbeit, Berufe.Fabrik, Berufe.Buero, Berufe.Handwerk, Berufe.Lehrer, Berufe.Kamera, Berufe.Ingenieur, Berufe.Arzt, Berufe.Anwalt };

    protected override IEnumerable<Block> Bloecke()
    {
        if (!K.SpielerLebt) { yield return Ende; yield break; }
        yield return Beruf(); yield return Konto(); yield return Verein(); yield return Buecher(); yield return Geber();
    }

    /// <summary>Was Wohnen, Leben, Auto und Raten im Monat kosten.</summary>
    private int Monatskosten { get { var h = K.Geld.Haushalt(Ich); return h.Wohnkosten + h.Leben + h.Auto + h.Raten; } }
    private string Wechselfolge(string a)
    {
        int lohn = K.Geld.LohnAls(Ich, a), jahre = K.Geld.Lernjahre(Ich, a); string kosten = M(Monatskosten);
        return jahre > 0 ? T(Geldregeln.BrauchtLehre(a) ? "karriere_arbeit.folge_lehre" : "karriere_arbeit.folge_studium", ("zahl", jahre), ("m", kosten)) : T("karriere_arbeit.folge_lohn", ("neu", M(lohn)), ("alt", M(K.Geld.Lohn(Ich))), ("m", kosten));
    }

    private Block Beruf()
    {
        string b = K.Geld.Beruf(Ich); int urlaub = K.Geld.Urlaubsrest(Ich, K.Heute.Year); var z = new List<Blattzeile> { K.Geld.Fuehrlohn(Ich) is { } fuehr ? new(T("karriere_arbeit.lohn"), T("karriere_arbeit.bis_im_monat", ("m", M(K.Geld.Lohn(Ich))))) { Unten = fuehr > 0 ? T("karriere_arbeit.je_fuehrtag", ("m", M(fuehr))) : T("karriere_arbeit.keine_fuehrtage") } : new(T("karriere_arbeit.lohn"), K.Geld.Lohn(Ich) > 0 ? T("karriere_arbeit.im_monat", ("m", M(K.Geld.Lohn(Ich)))) : T("karriere_arbeit.kein_lohn")) };
        if (!Berufe.OhneDienst(b)) z.Add(new(T("karriere_zuhause.urlaub"), urlaub > 0 ? Tage(urlaub) : T("karriere_arbeit.aufgebraucht"), urlaub > 0 ? "" : "achtung")); if (K.Geld.Rat(Ich) is { } rat) z.Add(new(T("karriere_geld.rat_" + rat.Grund.ToString().ToLowerInvariant()), "") { Art = "gedanke" });
        z.Add(Zwischen(T("karriere_arbeit.andere"))); var gebunden = K.Geld.GebundenBis(Ich);
        int kopf = z.Count;
        foreach (string a in Alle.Where(a => a != b))
        {
            var nein = K.Geld.DarfBeruf(Ich, a); string grund = nein != Berufshindernis.Keins ? T("karriere_geld.nein_" + nein.ToString().ToLowerInvariant()) : gebunden is { } bis && Berufe.Teilzeittage(a) > 0 ? T("karriere_arbeit.gebunden", ("tag", F.Tag(bis))) : ""; int jahre = K.Geld.Lernjahre(Ich, a); if (nein is Berufshindernis.Staatskader) continue;
            z.Add(new(Kern.Texte.Hole(Geldtexte.Beruf(a)), grund.Length > 0 ? "" : K.Geld.LohnAls(Ich, a) is > 0 and var m ? M(m) : T("karriere_arbeit.kein_lohn"), "", grund.Length > 0 ? Array.Empty<Knopf>() : new[] { Sicher("beruf_" + a, T("karriere_arbeit.wechseln"), () => K.Geld.WechsleBeruf(Ich, a)) }) { Unten = Gefragt("beruf_" + a) ? Wechselfolge(a) : grund.Length > 0 ? grund : jahre > 0 ? T(Geldregeln.BrauchtLehre(a) ? "karriere_arbeit.erst_lehre" : "karriere_arbeit.erst_studium", ("zahl", jahre)) : "", Art = grund.Length > 0 ? "aus" : "" });
        }
        if (z.Count == kopf) z.Add(new(T("karriere_arbeit.staat_sucht_nicht"), "") { Art = "gedanke" });   // sonst stünde die Überschrift leer da (WM-FUNDE 2, O F39)
        var wahl = b != Berufe.Student ? null : new Wahlreihe(T("karriere_arbeit.nebenher"), new[] { 0, 5, 11 }.Select(t => Tut("neben_" + t, t == 0 ? T("karriere_arbeit.neben_nein") : T("karriere_arbeit.neben_tage", ("zahl", t)), () => K.Geld.SetzeNebenjob(Ich, t)) with { An = K.Geld.Nebenjob(Ich) == t }).ToArray());
        if (Gefragt("kuendigen")) z.Insert(1, new(T("karriere_arbeit.kuendigen_folge", ("m", M(Monatskosten))), "") { Art = "gedanke" });
        return new Block("beruf", Kern.Texte.Hole(Geldtexte.Beruf(b)), "links", false, z, b == Berufe.Arbeitslos || b == Berufe.Staat ? Array.Empty<Knopf>() : new[] { Sicher("kuendigen", T("karriere_arbeit.kuendigen"), () => K.Geld.Kuendige(Ich)) }) { Wahl = wahl is null ? Array.Empty<Wahlreihe>() : new[] { wahl } };
    }

    /// <summary>Alles aus den letzten zwei Jahren, das Neueste oben.</summary>
    private Block Konto()
    {
        var z = new List<Blattzeile>(); int jahr = K.Heute.Year; foreach (var b in K.Geld.Buchungen(Ich).Reverse()) { if (b.Tag.Year != jahr) z.Add(Zwischen((jahr = b.Tag.Year).ToString(System.Globalization.CultureInfo.InvariantCulture))); z.Add(new(Kern.Texte.Hole(Geldtexte.Von(b)), (b.Betrag > 0 ? "+" : "") + M(b.Betrag), b.Betrag > 0 ? "plus" : "") { Vorn = F.TagMonat(b.Tag) }); }
        int rest = K.Geld.Ueberschuss(Ich); return new Block("konto", T("karriere_arbeit.konto"), "mitte", true, z.Count > 0 ? z : new List<Blattzeile> { new(T("karriere_arbeit.noch_nichts"), "") }) { Zahlen = new[] { new Blattzeile("", M(K.Geld.Konto(Ich)), K.Geld.Konto(Ich) < 0 ? "achtung" : ""), new Blattzeile(T("karriere_zuhause.uebrig"), M(rest), rest < 0 ? "achtung" : "") } };
    }

    /// <summary>Alpenverein (P28): ein Abo für die Rettung in den Alpen.</summary>
    private Block Verein()
    {
        var (mitglied, beitrag) = K.Geld.Alpenverein(Ich);
        var zeile = new Blattzeile(T("karriere_arbeit.alpenverein"), T(mitglied ? "karriere_arbeit.verein_mitglied" : "karriere_arbeit.verein_kostet", ("m", M(beitrag))), mitglied ? "ok" : "", Sicher("verein", T(mitglied ? "karriere_arbeit.verein_austreten" : "karriere_arbeit.verein_beitreten"), () => K.Geld.SetzeAlpenverein(Ich, !mitglied))) { Unten = T("karriere_arbeit.verein_was") };
        return new Block("verein", "", "rechts", false, new[] { zeile });
    }

    private Block Geber()
    {
        var h = K.Geld.Haushalt(Ich); var z = new List<Blattzeile> { new(T("karriere_arbeit.kredit"), h.Kreditrest > 0 ? T("karriere_arbeit.kredit_rest", ("m", M(h.Kreditrest)), ("rate", M(h.Raten))) : T("karriere_arbeit.kein_kredit"), "", Zu("kredit", T("karriere_arbeit.bank"), Karriereseitennamen.Kredit)) };
        foreach (var v in K.Geld.Vertraege(Ich))
        {
            z.Add(Zwischen(v.Name, T("karriere_arbeit.geber_" + v.Art.ToString().ToLowerInvariant()))); if (v.Fixum > 0) z.Add(new(T("karriere_arbeit.fuer_dich"), T("karriere_arbeit.im_jahr", ("m", M(v.Fixum))))); if (v.Beitrag > 0) z.Add(new(T("karriere_arbeit.fuer_expeditionen"), T("karriere_arbeit.davon_uebrig", ("m", M(v.BeitragRest)), ("alle", M(v.Beitrag)))));
            if (v.TageImJahr > 0) z.Add(new(T("karriere_arbeit.tage"), T("karriere_arbeit.tage_von", ("zahl", F.Zahl(v.TageGemacht)), ("alle", v.TageImJahr)), v.TageGemacht >= v.TageImJahr ? "ok" : "")); int nr = v.Nr; z.Add(new(T("karriere_arbeit.endet"), v.Bis is { } bis ? F.TagMonatJahr(bis) : T("karriere_arbeit.offen"), "", Sicher("ende_" + nr, T("karriere_arbeit.beenden"), () => K.Geld.KuendigeVertrag(nr))));
        }
        if (K.Geld.Vertraege(Ich).Count == 0) z.Add(new(T("karriere_arbeit.keine_sponsoren"), "")); return new Block("geber", T("karriere_arbeit.geber"), "rechts", false, z);
    }

    /// <summary>Der laufende Vertrag, sonst worüber man etwas machen könnte. Alles andere steht auf dem Blatt (Anfrage 47).</summary>
    private Block Buecher()
    {
        var z = new List<Blattzeile>(); var arbeit = K.Ruhm.Vermarktungsarbeiten(Ich).ToArray(); foreach (var a in arbeit) z.AddRange(BuecherBlatt.Zeilen(this, K, F, Kern.Texte, a, Bergname(a.Ziel), M));
        foreach (var v in K.Geld.Medienvertraege(Ich).Where(v => arbeit.All(a => a.VertragNr != v.Nr))) z.Add(new(BuecherBlatt.Was(Kern.Texte, v.Was, K.Fahrten.Finde(v.FahrtNr) is { } f ? Bergname(f.Ziel) : ""), T("karriere_arbeit.fertig_bis", ("tag", F.TagMonatJahr(v.Frist)))));
        if (z.Count == 0) { var wege = K.Ruhm.Vermarktungswege(Ich).Where(w => w.Erlaubt).Select(w => w.Ziel).Distinct().Take(3).Select(Bergname).ToArray(); z.Add(new(wege.Length > 0 ? T("karriere_arbeit.buch_moeglich", ("berge", string.Join(", ", wege))) : T("karriere_arbeit.buch_nichts"), "")); }
        return new Block("buecher", T("karriere_arbeit.buecher"), "rechts", false, z, Zu("buecher", T("karriere_arbeit.buecher_auf"), Karriereseitennamen.Buecher));
    }
}

/// <summary>Das Blatt für einen neuen Kredit (P138): wie viel, wie lange und was es im Monat kostet.</summary>
public sealed class KreditBlatt : Lebensblatt
{
    private int _stufe = 5, _jahre = 3; private string _antwort = "";
    protected override void VonVorn() { base.VonVorn(); (_stufe, _jahre, _antwort) = (5, 3, ""); }
    internal KreditBlatt(Spielkern kern, Karriereablauf ablauf) : base(kern, ablauf, Karriereseitennamen.Kredit, "Die Bank fragen, ein Blatt über der Seite (P138, Anfrage 78)") { }
    private const int Stufen = 10;

    protected override IEnumerable<Block> Bloecke()
    {
        if (!K.SpielerLebt) { yield return Ende; yield break; }
        var l = K.Geld.Kreditrahmen(Ich); if (l.Count > 0 && l.All(a => a.Jahre != _jahre)) _jahre = l[0].Jahre; var a = l.FirstOrDefault(a => a.Jahre == _jahre); var h = K.Geld.Haushalt(Ich); var z = new List<Blattzeile>(); if (h.Kreditrest > 0) z.Add(new(T("karriere_arbeit.kredit"), T("karriere_arbeit.kredit_rest", ("m", M(h.Kreditrest)), ("rate", M(h.Raten)))));
        if (a is null || l.All(x => x.Hoechstens < Stufen)) { z.Add(new(T("karriere_kredit.nichts"), "") { Unten = T("karriere_kredit.nein_" + K.Geld.Kreditnein(Ich)) }); yield return new Block("kredit", T("karriere_kredit.titel"), "breit", true, z); yield break; }
        int Betrag(int s) => a.Hoechstens * s / Stufen; int m = Betrag(_stufe); z.Add(new(T("karriere_kredit.betrag"), M(m)) { Id = "betrag", Pfeile = r => { _stufe = r >= SeitenHilfe.Stelle ? r - SeitenHilfe.Stelle + 1 : Math.Clamp(_stufe + Math.Sign(r), 1, Stufen); _antwort = ""; }, Liste = Enumerable.Range(1, Stufen).Select(s => M(Betrag(s))).ToArray(), Stelle = _stufe - 1 });
        z.Add(new(T("karriere_kredit.rate"), m > 0 ? T("karriere_kredit.rate_wert", ("m", M(K.Geld.Kreditrate(m, _jahre))), ("jahre", _jahre)) : "") { Unten = m > 0 && K.Geld.Kreditmonate(m, _jahre) is var monate && monate < 12 * _jahre ? T("karriere_kredit.schon_nach", ("monate", monate)) : "" }); z.Add(new(T("karriere_kredit.zins"), T("karriere_kredit.prozent", ("zahl", F.Zahl(a.Zins * 100, a.Zins * 100 % 1 > .01 ? 1 : 0))))); z.Add(new(T("karriere_kredit.hoechstens"), M(a.Hoechstens)));
        var haus = K.Geld.KreditAufsHaus(Ich, m, _jahre); if (haus.Haftet) z.Add(new(T("karriere_kredit.haus_haftet"), "", "achtung"));
        yield return new Block("kredit", T("karriere_kredit.titel"), "breit", true, z, new Knopf("fragen", T("karriere_kredit.fragen"), () => Frag(m), m <= 0 ? T("karriere_kredit.nichts_jahre") : haus.PartnerSagtNein ? T("karriere_kredit.partner_nein", Frau(K.Beziehungen.PartnerNummer(Ich))) : "", true)) { Text = _antwort.Length > 0 ? new[] { _antwort } : Array.Empty<string>(), Wahl = new[] { new Wahlreihe(T("karriere_kredit.jahre"), l.Select(x => Zeigt("jahre" + x.Jahre, T(x.Jahre == 1 ? "karriere_kredit.ein_jahr" : "karriere_kredit.viele_jahre", ("zahl", x.Jahre)), () => _jahre = x.Jahre, x.Jahre == _jahre) with { Grund = x.Hoechstens < Stufen ? T("karriere_kredit.nichts_jahre") : "" }).ToArray()) } };
    }
    /// <summary>Sagt die Bank Ja, liegt der Vertrag als Frage da. Sagt sie Nein, steht der Grund im Tagebuch und gleich hier.</summary>
    private string? Frag(int m)
    {
        bool ja = false; K.Verteiler.Schritt(() => ja = K.Geld.FragtBank(m, _jahre)); if (ja && K.Fragen.Offen.LastOrDefault(q => q.Art == "geld/bank") is { } q) { A.Frage = q.Nr; _antwort = ""; return Karriereseitennamen.Frage; }
        _antwort = K.Beziehungen.Tagebuch.LastOrDefault() is { } t ? Satz(t.Text) : ""; return null;
    }
}

/// <summary>Das Blatt für Bücher, Filme, Vorträge und Interviews (P142, P191, P253, P254, Anfrage 47).</summary>
public sealed class BuecherBlatt : Lebensblatt
{
    internal BuecherBlatt(Spielkern kern, Karriereablauf ablauf) : base(kern, ablauf, Karriereseitennamen.Buecher, "Bücher und Filme, ein Blatt über der Seite (Anfrage 47)") { }

    internal static string Was(Texte t, Medium was, string berg) => t.Hole("karriere_buecher.ueber_" + was.ToString().ToLowerInvariant(), ("berg", berg));
    internal static IEnumerable<Blattzeile> Zeilen(Karriereseite s, Karrierewelt k, Formate f, Texte t, Vermarktungsarbeit a, string berg, Func<int, string> m)
    {
        yield return new(t.Hole("karriere_buecher.ueber_" + a.Was.ToString().ToLowerInvariant(), ("berg", berg)), t.Hole("karriere_buecher.prozent", ("zahl", f.Zahl(a.Fertig * 100)))) { Art = "ueber" }; yield return new("", "") { Balken = (int)Math.Round(a.Fertig * 10) };
        if (a.Was == Vermarktung.Buch) yield return new(t.Hole("karriere_buecher.rest"), t.Hole("karriere_buecher.rest_tage", ("zahl", f.Zahl(a.Resttage)))); else if (a.Bis is { } b) yield return new(t.Hole("karriere_buecher.fertig_am"), f.TagMonatJahr(b));
        if (k.Geld.Medienvertraege(k.Spieler).FirstOrDefault(v => v.Nr == a.VertragNr) is { } v) { yield return new(t.Hole("karriere_buecher.frist"), f.TagMonatJahr(v.Frist), a.Was == Vermarktung.Buch && v.Frist <= k.Heute.AddMonths(3) ? "achtung" : ""); yield return new(t.Hole("karriere_buecher.bringt"), m(Math.Max(0, v.Erwartet - v.Vorschuss))); }
    }

    protected override IEnumerable<Block> Bloecke()
    {
        if (!K.SpielerLebt) { yield return Ende; yield break; }
        var laeuft = new List<Blattzeile>(); var arbeit = K.Ruhm.Vermarktungsarbeiten(Ich); foreach (var a in arbeit) laeuft.AddRange(Zeilen(this, K, F, Kern.Texte, a, Bergname(a.Ziel), M));
        foreach (var v in K.Geld.Medienvertraege(Ich)) { if (arbeit.All(a => a.VertragNr != v.Nr)) { laeuft.Add(new(Was(Kern.Texte, v.Was, K.Fahrten.Finde(v.FahrtNr) is { } f ? Bergname(f.Ziel) : ""), T("karriere_arbeit.fertig_bis", ("tag", F.TagMonatJahr(v.Frist))))); laeuft.Add(new(T("karriere_geld.medienvertrag_" + v.Art.ToString().ToLowerInvariant()), "")); } int nr = v.Nr; if (!v.Aufschub && v.Was == Medium.Buch) laeuft.Add(new(T("karriere_buecher.mehr_zeit"), "", "", Tut("aufschub" + nr, T("karriere_buecher.aufschub"), () => K.Geld.BitteUmAufschub(nr)))); }
        foreach (var l in K.Ruhm.Lesungen(Ich)) laeuft.Add(new(T(l.Film ? "karriere_buecher.vorfuehrungen" : "karriere_buecher.lesungen", ("berg", Bergname(l.Ziel))), T("karriere_buecher.von_bis", ("zahl", l.Gemacht), ("alle", l.Soll), ("tag", F.TagMonatJahr(l.Bis)))));
        yield return new Block("laeuft", T("karriere_buecher.laeuft"), "links", true, laeuft.Count > 0 ? laeuft : new List<Blattzeile> { new(T("karriere_buecher.nichts_laeuft"), "") }) { Text = arbeit.Any(a => a.Was == Vermarktung.Buch) ? new[] { T("karriere_buecher.woche") } : Array.Empty<string>() };
        yield return new Block("moeglich", T("karriere_buecher.moeglich"), "rechts", true, Moeglich(arbeit)) { Neben = T("karriere_buecher.abende", ("zahl", K.Ruhm.AbendeFrei(Ich))) };
        var fertig = K.Ruhm.Buecher(Ich).Reverse().Select(b => new Blattzeile(Satz(b.Titel), M(b.Einnahmen)) { Vorn = b.Tag.Year.ToString(System.Globalization.CultureInfo.InvariantCulture), Unten = T(b.Film ? "karriere_ruhm.vermarktung_film" : "karriere_ruhm.vermarktung_buch") }).ToArray(); if (fertig.Length > 0) yield return new Block("fertig", T("karriere_buecher.fertig"), "links", true, fertig);
    }

    private List<Blattzeile> Moeglich(IReadOnlyList<Vermarktungsarbeit> arbeit)
    {
        var z = new List<Blattzeile>();
        // Vor einer eigenen Fahrt kann man die Geschichte schon verkaufen, danach gehört sie dem Leiter allein
        foreach (var f in K.Fahrten.Von(Ich).Where(f => f.Stand == Fahrtstand.Geplant && f.Leiter == Ich)) foreach (var was in new[] { Medium.Buch, Medium.Film, Medium.Exklusivrechte }) if (K.Geld.Bietet(Ich, f.Nr, was) is { } a) z.Add(new(Was(Kern.Texte, was, Bergname(f.Ziel)), M(a.Vorschuss), "", Sicher($"vorab{f.Nr}_{(int)was}", T("karriere_buecher.verkaufen"), () => K.Geld.VerkaufeVorab(Ich, f.Nr, was))) { Unten = T("karriere_buecher.vorab", ("art", T("karriere_geld.medienvertrag_" + a.Art.ToString().ToLowerInvariant()))) });
        foreach (var g in K.Ruhm.Vermarktungswege(Ich).GroupBy(w => w.FahrtNr).Take(8))
        {
            var w0 = g.First(); z.Add(Zwischen(Bergname(w0.Ziel), F.MonatJahr(w0.Tag.Month, w0.Tag.Year)));
            foreach (var w in g) { string dauert = w.Tage > 0 ? T(w.Was == Vermarktung.Vortraege ? "karriere_buecher.dauert_abende" : "karriere_buecher.dauert", ("zahl", F.Zahl(w.Tage))) : T("karriere_buecher.dauert_nicht"); string id = $"weg{w.FahrtNr}_{(int)w.Was}"; var los = () => { K.Ruhm.BeginneVermarktung(w.FahrtNr, w.Was, !w.Erlaubt); }; z.Add(new(T("karriere_ruhm.vermarktung_" + w.Was.ToString().ToLowerInvariant()), w.Geld > 0 ? M(w.Geld) : T("karriere_buecher.nur_ruhm"), "", w.Erlaubt ? Tut(id, T("karriere_buecher.anfangen"), los) : Sicher(id, T("karriere_buecher.trotzdem"), los)) { Unten = w.Erlaubt ? w.Vorschuss > 0 ? T("karriere_buecher.vorschuss", ("dauert", dauert), ("m", M(w.Vorschuss))) : dauert : T(w.Rechte == Rechtestufe.ErstDerLeiter ? "karriere_buecher.noch_nicht" : "karriere_buecher.gehoert_leiter") }); }
        }
        if (z.Count == 0) z.Add(new(T("karriere_arbeit.buch_nichts"), "")); return z;
    }
}
