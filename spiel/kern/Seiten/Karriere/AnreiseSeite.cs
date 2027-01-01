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
        if (q.Hin.Count > 0) yield return new Block("hin", T("karriere_anreise.hin"), "links", false, q.Hin.Select(z => Zeile("hin_", z, () => Nimm(w => w with { Hin = z.Id }))).ToArray());
        if (q.Berg.Count > 0) yield return new Block("berg", T("karriere_anreise.berg"), "links", false, q.Berg.Select(Bergzeile).ToArray());
        if (q.Zurueck.Count > 0) yield return new Block("zurueck", T("karriere_anreise.zurueck"), q.Hin.Count > 0 ? "rechts" : "links", false, q.Zurueck.Select(z => Zeile("zurueck_", z, () => Nimm(w => w with { Zurueck = z.Id }))).ToArray());
        yield return new Block("ergebnis", T("karriere_anreise.ergebnis"), "rechts", true, Ergebnis(q).ToArray());
    }

    private IEnumerable<Blattzeile> Ergebnis(Reiseauskunft q)
    {
        var f = Die; var ab = Plant ? A.Plan.Ab : f!.Abreise; bool los = f is { Laeuft: true }; if (!los) yield return new(T("karriere_tour.abreise"), F.Tag(ab)); if (f is not { Stand: Fahrtstand.Rueckreise or Fahrtstand.AmBerg }) yield return new(T("karriere_anreise.am_berg"), F.Tag(q.AmBerg)); yield return new(T("karriere_reise.daheim_am"), F.Tag(q.Daheim));
        if (!los) { yield return new(T("karriere_anreise.kosten"), M(q.Kosten)); if (Plant) { var u = K.Geld.Urlaub(K.Spieler, ab, q.Daheim.AddDays(-1)); if (u.VerlorenerLohn > 0) yield return new(T("karriere_tour.urlaub"), T("karriere_tour.urlaub_lohn", ("m", M(u.VerlorenerLohn)))); } }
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

    private Blattzeile Zeile(string vor, Reisezeile z, Action nimm)
    {
        string name = z.Id == Reisewahl.Mitnehmen ? T("karriere_anreise.mitnehmen", ("namen", Namen(z.Mit!))) : z.Fahrer == 0 ? T("karriere_anreise.art_" + z.Art.ToString().ToLowerInvariant()) : z.Mit!.Any(w => w != z.Fahrer) ? T("karriere_anreise.mitfahren_mit", ("name", NameVon(z.Fahrer)), ("namen", Namen(z.Mit!.Where(w => w != z.Fahrer)))) : T("karriere_anreise.mitfahren", ("name", NameVon(z.Fahrer)));
        string grund = Grund(z); bool gibtEs = z.Da != default; string wert = gibtEs ? T("karriere_anreise.wert", ("m", z.Preis == 0 ? T("karriere_anreise.umsonst") : M(z.Preis)), ("tage", Dauer(z.Dauer)), ("kg", F.Gewicht(Math.Floor(z.FreiKg)))) : ""; if (z.GepaeckM > 0) wert += ", " + T("karriere_anreise.uebrig", ("m", M(z.GepaeckM)));
        return new(name, wert, "") { Unten = z.Vorschlag && grund.Length == 0 ? T("karriere_anreise.vorschlag") : "", Klick = new Knopf(vor + z.Id, name, () => { nimm(); return null; }, grund) { An = z.An } };
    }
    private string Dauer(double tage) => tage <= 0 ? T("karriere_anreise.gleich") : tage == .5 ? T("karriere_anreise.halber") : tage == 1 ? Tage(1) : T("karriere_anreise.tage", ("zahl", F.Zahl(tage, tage == Math.Floor(tage) ? 0 : 1)));
    private string Grund(Reisezeile z) => z.Grund switch
    {
        Reisegrund.Geht => "", Reisegrund.ZuSpaet => T("karriere_anreise.grund_zuspaet", ("tag", F.TagMonat(z.Da)), ("tage", Tage(z.Tage))), Reisegrund.TeamKannNicht => T("karriere_anreise.grund_teamkannnicht", ("name", NameVon(z.Wer)), ("tag", F.TagMonat(z.Da))), _ => T("karriere_anreise.grund_" + z.Grund.ToString().ToLowerInvariant()),
    };
    private Blattzeile Bergzeile(Bergwegzeile b)
    {
        string name = T(!b.Fliegt ? "karriere_anreise.zu_fuss" : b.Hubschrauber ? "karriere_anreise.flug_lager" : "karriere_anreise.flug"), wert = b.Gehtage > 0 ? T("karriere_anreise.gehtage", ("tage", Tage((int)Math.Ceiling(b.Gehtage)))) : T("karriere_anreise.ohne_gehen"); if (b.Fliegt) wert = T("karriere_anreise.hin_zurueck", ("m", M(b.Preis))) + ", " + wert + ", " + T("karriere_anreise.frei", ("kg", F.Gewicht(Math.Floor(b.FreiKg))));
        string grund = b.Grund == Reisegrund.Geht ? "" : b.Grund == Reisegrund.NurLeiter && Die is { } f ? T("karriere_fahrt.nur_leiter", ("name", NameVon(f.Leiter))) : T("karriere_anreise.grund_" + b.Grund.ToString().ToLowerInvariant());
        return new(name, wert, "") { Unten = b.Fliegt && b.Hubschrauber ? T("karriere_anreise.hoehe") : b.Vorschlag && grund.Length == 0 ? T("karriere_anreise.vorschlag") : "", Klick = new Knopf(b.Fliegt ? "berg_flug" : "berg_fuss", name, () => { Nimm(w => w with { Bergflug = b.Fliegt }); return null; }, grund) { An = b.An } };
    }
}
