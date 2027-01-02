using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Geld;

namespace MountainMaster.Kern.Seiten.Karriere;

/// <summary>Wohnen und umziehen (oberflaeche/flat.png, P73, P137, P138, P205, P264, P266, Anfrage 103). Vor dem Umzug steht da, was er kostet, was näher rückt und wer nicht mitkommt.</summary>
public sealed class WohnungSeite : Lebensseite
{
    private string _ort = "", _suche = ""; private bool _waehlt;
    /// <summary>Was er sich gerade zum Kaufen ansieht und wie viel er leihen will, in Zehnteln dessen, was die Bank gibt.</summary>
    private Wohnung? _kauf; private int _stufe = Stufen; private const int Stufen = 10;
    protected override void VonVorn() { base.VonVorn(); (_ort, _suche, _waehlt, _kauf, _stufe) = ("", "", false, null, Stufen); }
    internal WohnungSeite(Spielkern kern, Karriereablauf ablauf) : base(kern, ablauf, Karriereseitennamen.Wohnung, "Flat and moving, wie und wo man wohnt (P137, P205)") { }
    protected override string Titel => T("karriere_wohnung.titel");
    private const int Treffer = 12, JeSeite = 5;
    protected override void Suche(string text) => _suche = text;
    private string Hier => K.Bestand[Ich].Kletterer.Heimat;

    protected override IEnumerable<Block> Bloecke()
    {
        if (!K.SpielerLebt) { yield return Ende; yield break; }
        if (_kauf is not null && K.Geld.Haushalt(Ich).Eigen) _kauf = null;
        yield return Haus(); yield return Leben(); yield return _kauf is { } kauf ? Kauf(kauf) : _ort.Length == 0 || _waehlt ? Orte() : Umzug();
    }

    private Block Haus()
    {
        var h = K.Geld.Haushalt(Ich); var z = new List<Blattzeile>(); bool teuer = K.Geld.Wohnungen(Ich).All(w => w.Nein != Wohnhindernis.Keins);
        foreach (var w in K.Geld.Wohnungen(Ich))
        {
            bool da = h.Wohnung == w.Wohnung; string name = Kern.Texte.Hole(Geldtexte.Von(w.Wohnung)); var art = w.Wohnung;
            string wirkt = Erholt(K.Geld.ErholtInDerWohnung(art));
            if (da) z.Add(new(name, T(h.Eigen ? "karriere_wohnung.gehoert_dir" : "karriere_wohnung.wohnst_du"), "ok") { Unten = h.Eigen ? wirkt : T("karriere_wohnung.kostet_wirkt", ("kosten", T("karriere_arbeit.im_monat", ("m", M(h.Wohnkosten)))), ("wirkung", wirkt)) });
            else z.Add(new(name, w.Nein is Wohnhindernis.Keins or Wohnhindernis.ZuTeuer ? M(w.ImMonat) : "", "", w.Nein is Wohnhindernis.MitDerStelle or Wohnhindernis.MitKindern ? Array.Empty<Knopf>() : new[] { Sicher("miete_" + art, T("karriere_wohnung.mieten"), () => Bitte(() => K.Geld.MieteWohnung(Ich, art)), w.Nein == Wohnhindernis.ZuTeuer ? T("karriere_wohnung.umzug_teuer", ("m", M(w.Umzug))) : "") }) { Unten = w.Nein is Wohnhindernis.MitDerStelle ? T("karriere_wohnung.nicht_mit_stelle") : w.Nein is Wohnhindernis.MitKindern ? T("karriere_wohnung.nicht_mit_kindern") : wirkt });
        }
        z.Add(Zwischen(T("karriere_wohnung.kaufen")));
        if (h.Eigen) z.Add(new(T("karriere_wohnung.verkaufen_fuer"), M(K.Geld.VerkaufWohnung(Ich)), "", Sicher("verkaufen", T("karriere_wohnung.verkaufen"), () => K.Geld.VerkaufeWohnung(Ich))) { Unten = K.Geld.Hauskredit(Ich) is > 0 and var schuld ? T("karriere_wohnung.davon_kredit", ("kredit", M(schuld)), ("m", M(K.Geld.VerkaufWohnung(Ich) - schuld))) : "" });
        else foreach (var w in K.Geld.Wohnungen(Ich).Where(w => w.Kaufpreis > 0)) { var art = w.Wohnung; z.Add(new(Kern.Texte.Hole(Geldtexte.Von(art)), M(w.Kaufpreis), "", Zeigt("kauf_" + art, T("karriere_wohnung.ansehen"), () => (_kauf, _stufe) = (art, Stufen), _kauf == art))); }
        return new Block("haus", T("karriere_wohnung.haus"), "links", false, z) { Neben = Ort(Hier), Text = Antworten };
    }

    private Block Leben()
    {
        var h = K.Geld.Haushalt(Ich); var z = new List<Blattzeile>(); if (h.Fahrzeug != Fahrzeug.Keins) z.Add(new(Kern.Texte.Hole(Geldtexte.Von(h.Fahrzeug)), T("karriere_arbeit.im_monat", ("m", M(h.Auto))), "", Sicher("auto_weg", T("karriere_ausruestung.verkaufen", ("m", M(K.Geld.FahrzeugKostet(h.Fahrzeug).Verkauf))), () => K.Geld.VerkaufeFahrzeug(Ich))));
        else foreach (var f in new[] { Fahrzeug.Motorrad, Fahrzeug.KleinesAuto, Fahrzeug.GrossesAuto }) { var (preis, monat, _) = K.Geld.FahrzeugKostet(f); z.Add(new(Kern.Texte.Hole(Geldtexte.Von(f)), M(preis), "", Sicher("auto_" + f, T("karriere_wohnung.kauf"), () => K.Geld.KaufeFahrzeug(Ich, f), Geldgrund(Ich, preis))) { Unten = T("karriere_arbeit.im_monat", ("m", M(monat))) }); }
        return new Block("leben", T("karriere_wohnung.leben"), "links", false, z) { Text = h.Schulden ? new[] { T("karriere_wohnung.schulden") } : K.Geld.LebensartBald(Ich) is { } bald ? new[] { T("karriere_wohnung.ab_monat", ("tag", F.TagMonat(new DateOnly(K.Heute.Year, K.Heute.Month, 1).AddMonths(1))), ("art", Kern.Texte.Hole(Geldtexte.Von(bald)))) } : Array.Empty<string>(), Wahl = new[] { new Wahlreihe("", Enum.GetValues<Lebensart>().Select(a => Tut("leben_" + a, T("karriere_wohnung.art", ("art", Kern.Texte.Hole(Geldtexte.Von(a))), ("m", M(K.Geld.LebenKostet(Ich, a))), ("wirkung", Erholt(K.Geld.ErholtMitDemEssen(a)))), () => K.Geld.SetzeLebensart(Ich, a), h.Schulden ? " " : "") with { An = h.Lebensart == a }).ToArray()) } };
    }

    private string Erholt(int prozent) => prozent == 0 ? T("karriere_wohnung.erholung_normal") : T(prozent > 0 ? "karriere_wohnung.erholung_besser" : "karriere_wohnung.erholung_schlechter", ("p", Math.Abs(prozent)));

    /// <summary>Kaufen: Er sieht vorher, was er leiht, was es im Monat kostet und was übrig bleibt (P138). Vorgeschlagen ist, was die Bank höchstens gibt.</summary>
    private Block Kauf(Wohnung art)
    {
        int hoechstens = K.Geld.Kaufkredit(Ich, art); int Betrag(int s) => hoechstens * s / Stufen; var v = K.Geld.KaufVorschau(Ich, art, Betrag(_stufe)); string Leihen(int m) => m > 0 ? M(m) : T("karriere_wohnung.ohne_kredit");
        var kredit = new Blattzeile(T("karriere_wohnung.kredit"), hoechstens > 0 ? Leihen(v.Kredit) : T("karriere_wohnung.kein_kredit"));
        if (hoechstens > 0) kredit = kredit with { Id = "kredit", Pfeile = r => _stufe = r >= SeitenHilfe.Stelle ? Math.Min(Stufen, r - SeitenHilfe.Stelle) : Math.Clamp(_stufe + Math.Sign(r), 0, Stufen), Liste = Enumerable.Range(0, Stufen + 1).Select(s => Leihen(Betrag(s))).ToArray(), Stelle = _stufe };
        var z = new List<Blattzeile> { new(T("karriere_wohnung.preis"), M(v.Preis)) { Unten = Erholt(K.Geld.ErholtInDerWohnung(art)) }, new(T("karriere_wohnung.moebel"), M(v.Umzug)), kredit };
        if (v.Rate > 0) z.Add(new(T("karriere_wohnung.rate"), T("karriere_kredit.rate_wert", ("m", M(v.Rate)), ("jahre", v.Jahre))));
        z.Add(new(T("karriere_wohnung.bleibt_monat"), M(v.ImMonatUebrig), v.ImMonatUebrig < 0 ? "achtung" : "")); z.Add(new(T("karriere_wohnung.ruecklage"), M(v.Bleibt), v.Bleibt < 0 ? "achtung" : ""));
        string name = Kern.Texte.Hole(Geldtexte.Von(art));
        return new Block("kauf", T("karriere_wohnung.kauf_titel", ("was", name)), "rechts", true, z, Sicher("kaufen", T("karriere_wohnung.kauf"), () => { if (K.Geld.KaufeWohnung(Ich, art, v.Kredit)) _kauf = null; }, v.Bleibt < 0 ? T("karriere_wohnung.fehlt", ("m", M(-v.Bleibt))) : "") with { Haupt = true }, Zeigt("nicht_kaufen", T("karriere_wohnung.nicht_kaufen"), () => _kauf = null));
    }

    /// <summary>Wohin? Ohne Suche stehen die Orte, an die seine Figur selbst denkt, und die größten Bergorte im eigenen Land.</summary>
    private Block Orte()
    {
        string wohnland = K.Leute.Wohnland(Ich); IEnumerable<string> l = K.Leute.Wohnorte.Where(o => o != Hier); if (_suche.Length > 0) l = l.Where(o => Ort(o).Contains(_suche, StringComparison.OrdinalIgnoreCase));
        else { string? will = K.Planung.WillUmziehen(Ich); l = l.OrderBy(o => o == will ? 0 : 1).ThenBy(o => Weit(o)); }
        var z = l.Take(Treffer).Select((o, i) => { var u = K.Leute.Umzug(Ich, o); return new Blattzeile(Ort(o), u.Geht ? M(u.Zusammen) : "", "", u.Geht ? new[] { Zeigt("ort" + i, T("karriere_wohnung.ansehen"), () => { _ort = o; _waehlt = false; _suche = ""; }) } : Array.Empty<Knopf>()) { Unten = u.Geht ? "" : T(u.Grund) }; }).ToArray();
        return new Block("umzug", T("karriere_wohnung.wohin"), "rechts", true, z.Length > 0 ? z : new[] { new Blattzeile(T("karriere_wohnung.kein_ort"), "") }) { Suche = _suche, Suchwort = T("karriere_wohnung.suche") };
    }
    private double Weit(string o) => K.Zeit.Ortslage(Hier) is { } a && K.Zeit.Ortslage(o) is { } b ? Math.Pow(a.Breite - b.Breite, 2) + Math.Pow((a.Laenge - b.Laenge) * Math.Cos(a.Breite * Math.PI / 180), 2) : double.MaxValue;

    private Block Umzug()
    {
        string name = Ort(_ort); var h = K.Geld.Haushalt(Ich); bool partner = K.Beziehungen.HatPartner(Ich); int koepfe = 1 + (partner ? 1 : 0) + K.Beziehungen.Kinder(Ich); var u = K.Leute.Umzug(Ich, _ort, h.Wohnung.ToString().ToLowerInvariant(), koepfe); var anders = Zeigt("anderswo", T("karriere_wohnung.anderswo"), () => _waehlt = true);
        if (!u.Geht) return new Block("umzug", T("karriere_wohnung.nach", ("ort", name)), "rechts", true, new[] { new Blattzeile(T(u.Grund), "", "achtung") }, anders);
        var eigene = K.Planung.Ziele(Ich).Select(v => v.Berg).Append(K.Planung.Lebenstraum(Ich)?.Berg ?? "").Concat(K.Planung.Merkliste(Ich).Select(m => m.Ziel)).Where(b => b.Length > 0).Distinct().Take(JeSeite).ToArray(); var wege = K.Zeit.WegeNachUmzug(Ich, _ort, eigene, JeSeite); var z = new List<Blattzeile>();
        string Weg(Wegangabe w) => T("karriere_wohnung.weg", ("tage", w.Tage <= .5 ? T("karriere_wohnung.halber_tag") : Tage((int)Math.Ceiling(w.Tage - .25))), ("m", M(w.Preis)));
        foreach (bool naeher in new[] { true, false }) { var l = wege.Where(w => w.Naeher == naeher).Take(JeSeite).ToArray(); if (l.Length == 0) continue; z.Add(Zwischen(T(naeher ? "karriere_wohnung.naeher" : "karriere_wohnung.ferner"))); foreach (var w in l) z.Add(new(Bergname(w.Ziel), Weg(w.Nachher), naeher ? "ok" : "achtung") { Unten = T("karriere_wohnung.bisher", ("weg", Weg(w.Vorher))) }); }
        z.Add(Zwischen(T("karriere_wohnung.sonst"))); string beruf = K.Geld.Beruf(Ich); if (u.StelleBleibt) z.Add(new(T("karriere_wohnung.stelle_bleibt"), "", "ok")); else { if (!Berufe.OhneDienst(beruf)) z.Add(new(T("karriere_wohnung.stelle_weg"), "", "achtung")); if (u.MonateOhneLohn > 0 && !Berufe.OhneDienst(beruf)) z.Add(new(T(u.MonateOhneLohn == 1 ? "karriere_wohnung.ein_monat" : "karriere_wohnung.monate", ("zahl", u.MonateOhneLohn)), "", "achtung")); }
        if (u.MonateHilfsarbeit > 0) z.Add(new(T("karriere_wohnung.anerkennung", ("zahl", u.MonateHilfsarbeit)), "", "achtung")); if (K.Beziehungen.PartnerNummer(Ich) is > 0 and var er) z.Add(new(T(!partner ? "karriere_wohnung.wohnt_nicht_mit" : K.Beziehungen.ZiehtMit(Ich, _ort) ? "karriere_wohnung.kommt_mit" : "karriere_wohnung.kommt_nicht_mit", ("name", K.Bestand[er].Kletterer.Vorname)), "", K.Beziehungen.ZiehtMit(Ich, _ort) && partner ? "ok" : "achtung") { Gesicht = er });
        var geplant = K.Vormerkliste.Fuer(Ich).FirstOrDefault(v => v.Art == "leute/umzug"); string grund = K.Geld.Konto(Ich) < u.Zusammen ? T("karriere_wohnung.fehlt", ("m", M(u.Zusammen - K.Geld.Konto(Ich)))) : "";
        var knoepfe = geplant is { } g ? new[] { Tut("bleiben", T("karriere_wohnung.bleiben"), () => K.Leute.SageUmzugAb(Ich)), anders } : new[] { Sicher("ziehen", T("karriere_wohnung.ziehen", ("tag", F.TagMonat(u.FruehestensAm)), ("m", M(u.Zusammen))), () => Bitte(() => K.Leute.PlaneUmzug(Ich, _ort)), grund) with { Haupt = true }, anders };
        return new Block("umzug", T("karriere_wohnung.nach", ("ort", name)), "rechts", true, z, knoepfe) { Text = geplant is { } x ? new[] { T("karriere_wohnung.beschlossen", ("ort", Ort(x.Angabe)), ("tag", F.Tag(x.Tag))) } : Array.Empty<string>(), Zahlen = new[] { new Blattzeile(T("karriere_wohnung.moebel"), M(u.Umzug)), new Blattzeile(T("karriere_wohnung.fahrt"), M(u.Fahrt)), new Blattzeile(T("karriere_wohnung.packen"), Tage(u.Packtage)), new Blattzeile(T("karriere_wohnung.fruehestens"), F.TagMonatJahr(u.FruehestensAm)) } };
    }
}
