using System.Text.Json.Nodes;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Leiten;

namespace MountainMaster.Kern.Seiten.Karriere;

/// <summary>
/// Unterwegs (P78, P304, Anfragen 19, 76): die Hinreise, das Ende der Straße, der Anmarsch der Expedition Tag für Tag, der Fuß des Bergs und der ganze Weg zurück. Am Berg selbst gelten die Seiten der einzelnen Tour.
/// </summary>
public sealed class ReiseSeite : Blattseite
{
    internal ReiseSeite(Spielkern kern, Karriereablauf ablauf) : base(kern, ablauf, Karriereseitennamen.Reise, "Unterwegs zum Berg, auf dem Marsch oder auf dem Heimweg",
        new Angabe("weg", Typ.Objekt, "der Marsch als Linie: von, bis, anteil (0 bis 1, wie weit sie sind) und hoehe (fertiger Text), leer ohne Marsch")) { }
    private Spiel.Spielwerte? S => Kern.Werte as Spiel.Spielwerte;
    private Fahrt? Die => K.Spieler == 0 ? null : K.Fahrten.Laufende(K.Spieler);
    protected override string Titel => Die is { } f ? Bergname(f.Ziel) : "";

    protected override IEnumerable<Block> Bloecke()
    {
        if (Die is not { } f) { yield return new Block("da", T("karriere_reise.daheim"), "breit", true, Array.Empty<Blattzeile>(), new Knopf("nachhause", T("karriere_reise.nach_hause"), () => Karriereseitennamen.Zuhause, "", true)); yield break; }
        var linie = (K.Seiten as Seitenthema)?.Linien.GetValueOrDefault(f.Nr); var foto = Foto(f.Ziel, f.Route, linie); var leute = f.Leute.Where(w => w != K.Spieler && K.Bestand.Lebt(w)).ToArray();
        var fahrt = new List<Blattzeile> { new(T("karriere_fahrt.wer"), leute.Length == 0 ? T("karriere_fahrt.allein") : Namen(leute)) }; bool abenteuer = Karriereregeln.IstAbenteuer(f.Ziel); fahrt.Add(abenteuer ? new(T("karriere_tour.ziel"), Bergname(f.Ziel)) : new(T("karriere_tour.route"), linie is null ? Routenname(f.Ziel, f.Route) : Linienname(linie)));
        if (K.Zeit.Reisewege(f) is { Zurueck.Count: > 0 } weg) fahrt.Add(new(T("karriere_anreise.zurueck"), Reisewort(weg, f), "", Zu("anreise", T(weg.Gebucht ? "karriere_zuhause.ansehen" : "karriere_anreise.waehlen"), Karriereseitennamen.Anreise, () => A.Anreise = f.Nr)));
        if (KeinerVor(f, f.Leute.Where(K.Bestand.Lebt)) is { Length: > 0 } keiner && f.Stand != Fahrtstand.Rueckreise && !abenteuer) fahrt[1] = fahrt[1] with { Art = "achtung", Unten = keiner };
        if (S?.Karrieremarsch is { } m) { foreach (var b in Marschbloecke(f, m)) yield return b; yield break; }
        if (f.Stand != Fahrtstand.AmBerg)
        {
            bool hin = f.Stand == Fahrtstand.Hinreise; fahrt.Insert(0, new(T(hin ? "karriere_reise.ankunft" : "karriere_reise.daheim_am"), F.Tag(hin ? f.BergAb : f.Rueckkehr)));
            yield return new Block("unterwegs", T(hin ? "karriere_reise.hin" : "karriere_reise.zurueck"), "links", false, fahrt, new Knopf("ankommen", T(hin ? "karriere_reise.bis_da" : "karriere_reise.bis_daheim"), () => Zeitlauf.Weiter(this, A, K, Math.Max(1, (hin ? f.BergAb : f.Rueckkehr).DayNumber - K.Heute.DayNumber)), "", true)) { Text = K.Zeit.Reiseszene(f).Select(x => Kern.Texte.Hole(x)).ToArray() }; if (hin && Mitlauf(f) is { } mit) yield return mit; if (foto is not null) yield return new Block("bild", "", "rechts", true, Array.Empty<Blattzeile>()) { Foto = foto }; yield break;
        }
        bool firma = K.Expeditionen.Firmenfahrt(f.Nr) && f.Leiter == K.Spieler; if (firma) fahrt[0] = (new(T("karriere_fahrt.firma"), T("karriere_fahrt.firma_satz"))); string nicht = S?.KarriereHindernis(f) ?? "karte"; bool da = S?.Karrierefahrt == f.Nr; double zuFuss = K.Zeit.Reise(f.Leiter, f.Ziel, f.Abreise).Gehtage; if (Math.Ceiling(zuFuss) >= 1 && !da) fahrt.Add(new(T("karriere_reise.fussweg"), Tage((int)Math.Ceiling(zuFuss))));
        var knoepfe = nicht.Length > 0 ? new[] { new Knopf("laufen_lassen", T("karriere_reise.laufen_lassen"), () => S?.KarriereZumBerg(), "", true) }
            : abenteuer ? new[] { new Knopf(da ? "packen" : "zum_berg", T("karriere_reise.packen"), () => da ? Seitennamen.Proviant : S?.KarriereZumBerg(), "", true) }
            : !da ? new[] { new Knopf("zum_berg", T(f.Art == Fahrtart.Expedition && !firma && Math.Ceiling(zuFuss) >= 1 ? "karriere_reise.losmarschieren" : "karriere_reise.zum_berg"), () => S?.KarriereZumBerg(), "", true) }.Concat(firma ? new[] { new Knopf("ohne_mich", T("karriere_reise.ohne_mich"), () => S?.KarriereLaufenLassen()) } : Array.Empty<Knopf>()).ToArray()
            : new[] { new Knopf("packen", T("karriere_reise.packen"), () => Seitennamen.Packliste, "", true), new Knopf("route", T("karriere_reise.route"), () => Kern.Ansicht.Beginne(Kern.Werte.GeplanteRoute), f.Leiter == K.Spieler ? "" : T("karriere_fahrt.nur_leiter", ("name", NameVon(f.Leiter)))) };
        fahrt.AddRange(NochVerletzt(K.Heute)); yield return new Block("da", T(da && !abenteuer ? "karriere_reise.am_fuss" : f.Leute.Count(K.Bestand.Lebt) > 1 ? "karriere_reise.angekommen" : "karriere_reise.angekommen_allein"), "links", false, fahrt, knoepfe) { Text = nicht.Length > 0 ? new[] { T("karriere_reise.nicht_" + nicht) } : Array.Empty<string>() };
        if (Mitlauf(f) is { } ml) yield return ml; if (foto is not null) yield return new Block("bild", "", "rechts", true, Array.Empty<Blattzeile>()) { Foto = foto };
    }

    // ---- Der Marsch -------------------------------------------------------------------------------------------------------------------------

    private IEnumerable<Block> Marschbloecke(Fahrt f, Marsch m)
    {
        string Ereignis(Marschereignis e, int wer) => T(Leitentexte.Schluessel(e), ("wer", NameVon(wer)));
        if (m.Frage is { } q) yield return new Block("marschfrage", Ereignis(q.Was, q.Wer), "breit", true, Array.Empty<Blattzeile>(), q.Wahlen.Select((w, i) => new Knopf("wahl" + i, T(Leitentexte.Schluessel(w)), () => S!.KarriereMarschantwort(i), "", i == 0)).ToArray());
        string warten = m.Frage is null ? "" : T("karriere_reise.erst_antworten"); var z = new List<Blattzeile> { new(T("karriere_reise.ankunft"), F.Tag(m.Ankunft)), new(T("karriere_reise.hoehe"), F.Meter(Math.Round(m.Hoehe(m.Fort) / 10) * 10)) };
        if (!m.Angekommen && m.Frage is null) z.Add(new(T("karriere_reise.naechster_tag"), T(Leitentexte.Schluessel(m.Vorschlag()))));          // was der Leiter für den nächsten Tag vorhat (FIX-14, Fund 108)
        if (!m.Heimwaerts) z.Add(new(T("karriere_reise.ruhetage"), F.Zahl(m.Ruhetage.Count(r => r >= m.Fort))) { Id = "ruhetage", Pfeile = m.Leiter == K.Spieler && !m.Angekommen ? r => m.SetzeRuhetage(Math.Clamp(m.Ruhetage.Count(x => x >= m.Fort) + Math.Sign(r), 0, (int)Math.Ceiling(m.Geplant - m.Fort))) : null });
        z.Add(new(T("karriere_reise.traeger"), F.Zahl(m.Traeger))); if (m.Tiere > 0) z.Add(new(T("karriere_reise.tiere"), T("seite.tier_" + Marschregeln.Kennung(m.Tier) + (m.Tiere == 1 ? "_eins" : ""), ("zahl", F.Zahl(m.Tiere))))); z.Add(new(T("karriere_reise.essen"), T(m.EssenReicht ? "karriere_reise.essen_reicht" : "karriere_reise.essen_knapp"), m.EssenReicht ? "" : "achtung"));
        yield return new Block("marsch", T(m.Heimwaerts ? "karriere_reise.rueckmarsch" : "karriere_reise.anmarsch"), "links", false, z, m.Angekommen ? new[] { new Knopf("da", T(m.Heimwaerts ? "karriere_reise.an_der_strasse" : "karriere_reise.ins_lager"), () => S!.KarriereMarschiere(0), "", true) } : Tageswahl(m, warten).Concat(new[] { new Knopf("bis_da", T("karriere_zuhause.bis_etwas"), () => S!.KarriereMarschiere(200), warten, true) }).ToArray());
        yield return new Block("marschleute", T("karriere_fahrt.wer"), "rechts", false, m.Leute.Select(l => new Blattzeile(NameVon(l.Nummer), T("karriere_reise.geht_" + (!l.M.Lebt ? "tot" : l.Aufgegeben ? "aufgegeben" : l.Zurueck ? "zurueck" : l.Begleitet ? "begleitet" : l.GehtNach ? "nach" : l.M.Koerper.Hoehenkrankheit >= m.L.NichtHoeherAb ? "kopfweh" : l.M.Koerper.Energie < 30 ? "muede" : "gut")), !l.M.Lebt || l.Aufgegeben || l.Zurueck || l.M.Koerper.Hoehenkrankheit >= m.L.NichtHoeherAb ? "achtung" : "ok") { Gesicht = l.Nummer }).ToArray());
        var ml = m.Heimwaerts ? null : Mitlauf(f); if (ml is not null) yield return ml;
        if (m.Meldungen.Count > 0) yield return new Block("meldungen", T("karriere_reise.unterwegs"), "rechts", true, m.Meldungen.TakeLast(5).Reverse().Select(x => new Blattzeile(F.TagMonat(x.Tag), Ereignis(x.Was, x.Wer))).ToArray()); else if (ml is null && Foto(f.Ziel, f.Route, (K.Seiten as Seitenthema)?.Linien.GetValueOrDefault(f.Nr)) is { } bild) yield return new Block("bild", "", "rechts", true, Array.Empty<Blattzeile>()) { Foto = bild };
    }

    /// <summary>Leitet der Spieler, sagt er jeden Morgen selbst, ob sie gehen, rasten oder zwei Etappen machen (P171). Sonst geht es nach dem Leiter.</summary>
    private IEnumerable<Knopf> Tageswahl(Marsch m, string warten)
    {
        if (m.Leiter != K.Spieler) { yield return new Knopf("ein_tag", T("karriere_zuhause.ein_tag"), () => S!.KarriereMarschiere(1), warten); yield break; } var vor = m.Frage is null ? m.Vorschlag() : Marschtag.Gehen;
        foreach (var w in m.Heimwaerts ? new[] { Marschtag.Gehen, Marschtag.Ruhen } : new[] { Marschtag.Gehen, Marschtag.Ruhen, Marschtag.ZweiEtappen }) { string nein = warten.Length > 0 ? warten : w == Marschtag.ZweiEtappen && m.ZweiEtappen is not Zweietappen.Geht and var z ? T("karriere_reise.zwei_" + z.ToString().ToLowerInvariant()) : w == Marschtag.Gehen && m.Wartetage > 0 ? T("karriere_reise.erst_packen") : ""; yield return new Knopf("tag_" + w.ToString().ToLowerInvariant(), T("karriere_reise.tag_" + w.ToString().ToLowerInvariant()), () => S!.KarriereMarschiere(1, w), nein) { An = w == vor }; }
    }

    protected override void Mehr(JsonObject o)
    {
        o["weg"] = Die is { } f && S?.Karrieremarsch is { } m ? new JsonObject { ["von"] = m.Heimwaerts ? T("karriere_reise.basislager") : Ort(m.Weg.Start), ["bis"] = m.Heimwaerts ? Ort(m.Weg.Start) : T("karriere_reise.basislager"), ["anteil"] = m.Gehtage <= 0 ? 1 : Math.Clamp(m.Fort / m.Gehtage, 0, 1), ["hoehe"] = F.Meter(Math.Round(m.Hoehe(m.Fort) / 10) * 10) } : new JsonObject();
    }
}
