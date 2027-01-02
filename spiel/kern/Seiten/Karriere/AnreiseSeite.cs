using MountainMaster.Kern.Karriere;

namespace MountainMaster.Kern.Seiten.Karriere;

/// <summary>
/// Womit man fährt (P73, WM-BEHEBEN D): hin, zurück und zum Berg, jede Art mit Preis, Dauer und freiem Gepäck. Was nicht geht, ist grau mit Grund. Für den Plan, eine geplante Fahrt, die laufende und den Heimweg, wenn man dort geblieben ist.
/// </summary>
public sealed class AnreiseSeite : Blattseite
{
    internal AnreiseSeite(Spielkern kern, Karriereablauf ablauf) : base(kern, ablauf, Karriereseitennamen.Anreise, "Womit man zum Berg und wieder heim fährt") { }
    private Fahrt? Die => A.Anreise > 0 && K.Fahrten.Finde(A.Anreise) is { } f && f.Leute.Contains(K.Spieler) ? f : null;
    private bool Plant => A.Anreise == 0 && A.Plan.Ziel.Length > 0;
    private string Ziel => Plant ? A.Plan.Ziel : Die?.Ziel ?? K.Zeit.WohntBei(K.Spieler);
    /// <summary>Ein Abenteuer hat weder Berg noch Basislager.</summary>
    private bool OhneBerg => Karriereregeln.IstAbenteuer(Ziel);
    protected override string Titel => !K.SpielerLebt || Ziel.Length == 0 ? "" : A.Anreise < 0 ? T("karriere_anreise.titel_heim") : T("karriere_anreise.titel", ("berg", Bergname(Ziel)));
    protected override string? Zurueck => A.Anreise < 0 ? Karriereseitennamen.Zuhause : Plant ? Karriereseitennamen.Tour : Die is null or { Laeuft: true } ? Karriereseitennamen.Reise : Karriereseitennamen.Fahrt;

    protected override IEnumerable<Block> Bloecke()
    {
        if (!K.SpielerLebt) return Array.Empty<Block>(); if (A.Anreise < 0) return Heim(); var q = Plant ? K.Zeit.Reisewege(A.Plan.Entwurf(K)) : Die is { } f ? K.Zeit.Reisewege(f) : null;
        return q is null ? new[] { new Block("vorbei", T("karriere_anreise.vorbei"), "breit", true, Array.Empty<Blattzeile>()) } : Wahl(q);
    }

    private void Nimm(Func<Reisewahl, Reisewahl> wie)
    {
        if (Plant) { var neu = wie(A.Plan.Wahl); int vorher = Wegtage(A.Plan.Entwurf(K)); A.Plan.Wahl = neu; A.Plan.Tage = Math.Max(1, A.Plan.Tage + Wegtage(A.Plan.Entwurf(K)) - vorher); } else if (Die is { } f) K.Verteiler.Schritt(() => K.Zeit.WaehleReise(f, wie(K.Zeit.Reisewahl(f))));
    }
    /// <summary>So viele Tage der Zeit am Berg gehören zum Weg dorthin. Fliegt man, sind es weniger.</summary>
    private int Wegtage(Reiseentwurf e) => K.Zeit.Reisewege(e)?.Berg.FirstOrDefault(b => b.An) is { } b ? K.Zeit.Wegtage(b) : 0;

    private IEnumerable<Block> Wahl(Reiseauskunft q)
    {
        if (q.Hin.Count > 0) yield return new Block("hin", T("karriere_anreise.hin"), "links", false, q.Hin.Select(z => q.Gebucht ? Fest(z) : Zeile("hin_", z, () => Nimm(w => w with { Hin = z.Id }))).ToArray());
        if (q.Berg.Count > 0) yield return new Block("berg", T(OhneBerg ? "karriere_anreise.berg_abenteuer" : "karriere_anreise.berg"), "links", false, q.Berg.Where(b => b.An || !q.Gebucht).Select(b => Bergzeile(b, q.Gebucht)).Concat(Material(q)).ToArray());
        if (q.Zurueck.Count > 0) yield return new Block("zurueck", T("karriere_anreise.zurueck"), q.Hin.Count > 0 ? "rechts" : "links", false, q.Zurueck.Select(z => q.Gebucht ? Fest(z) : Zeile("zurueck_", z, () => Nimm(w => w with { Zurueck = z.Id, Bleibt = false }))).Concat(Bleiben(q)).ToArray());
        yield return new Block("ergebnis", T("karriere_anreise.ergebnis"), "rechts", true, Ergebnis(q).ToArray());
    }

    /// <summary>Danach nicht heimfahren, sondern erst einmal dort leben (P226).</summary>
    private IEnumerable<Blattzeile> Bleiben(Reiseauskunft q) { if (q.BleibenImMonat > 0) { string name = T("karriere_anreise.bleiben"); yield return new(name, T("karriere_anreise.im_monat", ("m", M(q.BleibenImMonat))), "") { Unten = K.Zeit.HeimUebersMeer(Ziel) is { } heim ? T("karriere_anreise.bleiben_meer", ("m", M(heim))) : "", Klick = new Knopf("zurueck_bleiben", name, () => { Nimm(w => w with { Bleibt = true }); return null; }) { An = q.Bleibt } }; } }

    private IEnumerable<Blattzeile> Ergebnis(Reiseauskunft q)
    {
        var f = Die; var ab = Plant ? A.Plan.Ab : f!.Abreise; bool los = f is { Laeuft: true }; if (!los) yield return new(T("karriere_tour.abreise"), F.Tag(ab)); if (f is not { Stand: Fahrtstand.Rueckreise or Fahrtstand.AmBerg }) yield return new(T(OhneBerg ? "karriere_anreise.am_berg_abenteuer" : "karriere_anreise.am_berg"), F.Tag(q.AmBerg)); yield return q.Bleibt ? new(T("karriere_anreise.bleibt_ab"), F.Tag(q.Fort)) : new(T("karriere_reise.daheim_am"), F.Tag(q.Daheim));
        if (q.Zahlt != Reisezahler.Selbst) yield return new(T("karriere_anreise.zahlt"), Zahler(q, Die)); if (q.Gebucht && f is { } g) yield return new(T("karriere_anreise.bucht"), NameVon(g.Leiter)); if (q.Gebucht) yield break;
        if (!los) { if (q.Zahlt == Reisezahler.Selbst) yield return new(T("karriere_anreise.kosten"), M(q.Kosten)); if (Plant) { var u = K.Geld.Urlaub(K.Spieler, ab, q.Daheim.AddDays(-1)); if (u.VerlorenerLohn > 0) yield return new(T("karriere_tour.urlaub"), T("karriere_tour.urlaub_lohn", ("m", M(u.VerlorenerLohn)))); } }
        else if (q.Daheim > f!.BergBis.AddDays(1) && K.Geld.Urlaub(K.Spieler, f.Rueckkehr, q.Daheim.AddDays(-1)) is { VerlorenerLohn: > 0 } mehr) yield return new(T("karriere_tour.urlaub"), T("karriere_tour.urlaub_lohn", ("m", M(mehr.VerlorenerLohn))), "achtung");
        yield return new(T("karriere_zuhause.konto"), M(K.Geld.Konto(K.Spieler)));
    }

    private IEnumerable<Block> Heim()
    {
        var l = K.Zeit.Heimwege(); if (l.Count == 0) { yield return new Block("vorbei", T("karriere_anreise.vorbei"), "breit", true, Array.Empty<Blattzeile>()); yield break; }
        yield return new Block("zurueck", T("karriere_anreise.zurueck"), "links", false, l.Select(z => Zeile("zurueck_", z, () => K.Verteiler.Schritt(() => K.Zeit.WaehleHeimweg(z.Id)))).ToArray()); var an = l.First(z => z.An);
        yield return new Block("ergebnis", T("karriere_anreise.ergebnis"), "rechts", true, new[] { new Blattzeile(T("karriere_reise.daheim_am"), F.Tag(an.Da)), new(T("karriere_anreise.kosten"), M(an.Preis)), new(T("karriere_zuhause.konto"), M(K.Geld.Konto(K.Spieler))) }, new Knopf("heim", T("karriere_zuhause.heimfahren"), () => { K.Verteiler.Schritt(() => K.Planung.FahrHeim(K.Spieler)); return Karriereseitennamen.Zuhause; }, "", true));
    }

    // ---- Die Zeilen --------------------------------------------------------------------------------------------------------------------------

    /// <summary>Schon gebucht: Es steht nur da, womit, wie lange und wie viel Gepäck.</summary>
    private Blattzeile Fest(Reisezeile z) => new(Womit(z), Dauer(z.Dauer) + ", " + T("karriere_anreise.frei", ("kg", F.Gewicht(Math.Floor(z.FreiKg))))) { Unten = Haefen(z) };
    private string Haefen(Reisezeile z) => z.Hafen.Length == 0 ? "" : T("karriere_anreise.haefen", ("von", Ort(z.Hafen)), ("nach", Ort(z.Zielhafen)));
    private string Womit(Reisezeile z) => z.Id == Reisewahl.Mitnehmen ? T("karriere_anreise.mitnehmen", ("namen", Namen(z.Mit!))) : z.Fahrer == 0 ? T("karriere_anreise.art_" + z.Art.ToString().ToLowerInvariant()) : z.Mit!.Any(w => w != z.Fahrer) ? T("karriere_anreise.mitfahren_mit", ("name", NameVon(z.Fahrer)), ("namen", Namen(z.Mit!.Where(w => w != z.Fahrer)))) : T("karriere_anreise.mitfahren", ("name", NameVon(z.Fahrer)));
    private Blattzeile Zeile(string vor, Reisezeile z, Action nimm)
    {
        string name = Womit(z), grund = Grund(z); bool gibtEs = z.Da != default; string wert = gibtEs ? T("karriere_anreise.wert", ("m", z.Preis == 0 ? T("karriere_anreise.umsonst") : M(z.Preis)), ("tage", Dauer(z.Dauer)), ("kg", F.Gewicht(Math.Floor(z.FreiKg)))) : ""; if (z.GepaeckM > 0) wert += ", " + T("karriere_anreise.uebrig", ("m", M(z.GepaeckM)));
        return new(name, wert, "") { Unten = grund.Length > 0 ? "" : string.Join(", ", new[] { z.Vorschlag ? T("karriere_anreise.vorschlag") : "", Haefen(z) }.Where(s => s.Length > 0)), Klick = new Knopf(vor + z.Id, name, () => { nimm(); return null; }, grund) { An = z.An } };
    }
    /// <summary>Die Leute gehen zu Fuß und gewöhnen sich an die Höhe, das Gepäck fliegt (P158).</summary>
    private IEnumerable<Blattzeile> Material(Reiseauskunft q)
    {
        if (q.Gebucht || Die is not { Stand: Fahrtstand.Geplant } f || f.Leiter != K.Spieler || K.Expeditionen.Materialflug(f.Nr) is not { } m) yield break; string fliegen = T("karriere_anreise.gepaeck_fliegt"), tragen = T("karriere_anreise.gepaeck_getragen");
        yield return new(T("karriere_anreise.gepaeck"), "") { Kopf = true }; yield return new(tragen, M(m.Spart)) { Unten = m.Vorschlag ? "" : T("karriere_anreise.vorschlag"), Klick = new Knopf("gepaeck_tragen", tragen, () => { Nimm(w => w with { Material = false }); return null; }) { An = !m.An } }; yield return new(fliegen, M(m.Preis)) { Unten = m.Vorschlag ? T("karriere_anreise.vorschlag") : "", Klick = new Knopf("gepaeck_fliegen", fliegen, () => { Nimm(w => w with { Material = true }); return null; }) { An = m.An } };
    }
    private string Dauer(double tage) => tage <= 0 ? T("karriere_anreise.gleich") : tage == .5 ? T("karriere_anreise.halber") : tage == 1 ? Tage(1) : T("karriere_anreise.tage", ("zahl", F.Zahl(tage, tage == Math.Floor(tage) ? 0 : 1)));
    private string Grund(Reisezeile z) => z.Grund switch
    {
        Reisegrund.Geht => "", Reisegrund.ZuSpaet => T("karriere_anreise.grund_zuspaet", ("tag", F.TagMonat(z.Da)), ("tage", Tage(z.Tage))), Reisegrund.TeamKannNicht => T("karriere_anreise.grund_teamkannnicht", ("name", NameVon(z.Wer)), ("tag", F.TagMonat(z.Da))), _ => T("karriere_anreise.grund_" + z.Grund.ToString().ToLowerInvariant()),
    };
    private Blattzeile Bergzeile(Bergwegzeile b, bool fest)
    {
        string name = T(!b.Fliegt ? "karriere_anreise.zu_fuss" : b.Hubschrauber ? (OhneBerg ? "karriere_anreise.flug_lager_abenteuer" : "karriere_anreise.flug_lager") : b.Nach.StartsWith("Landung", StringComparison.Ordinal) ? "karriere_anreise.flug" : "karriere_anreise.flug_nach", ("ort", Ort(b.Nach))), wert = b.Gehtage > 0 ? T("karriere_anreise.gehtage", ("tage", Tage((int)Math.Ceiling(b.Gehtage)))) : T("karriere_anreise.ohne_gehen"); if (b.Fliegt) wert = (fest ? "" : T("karriere_anreise.hin_zurueck", ("m", M(b.Preis))) + ", ") + wert + ", " + T("karriere_anreise.frei", ("kg", F.Gewicht(Math.Floor(b.FreiKg)))); if (fest) return new(name, wert);
        string grund = b.Grund == Reisegrund.Geht ? "" : b.Grund == Reisegrund.NurLeiter && Die is { } f ? T("karriere_fahrt.nur_leiter", ("name", NameVon(f.Leiter))) : T("karriere_anreise.grund_" + b.Grund.ToString().ToLowerInvariant());
        return new(name, wert, "") { Unten = b.Fliegt ? T(b.Hubschrauber ? "karriere_anreise.hoehe" : "karriere_anreise.hoehe_weniger") : b.Vorschlag && grund.Length == 0 ? T("karriere_anreise.vorschlag") : "", Klick = new Knopf(b.Fliegt ? "berg_flug" : "berg_fuss", name, () => { Nimm(w => w with { Bergflug = b.Fliegt }); return null; }, grund) { An = b.An } };
    }
}
