using System.Text.Json.Nodes;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Planung;

namespace MountainMaster.Kern.Seiten.Karriere;

/// <summary>Was man sich beim Planen gerade vorstellt. Nichts davon steht im Spielstand, erst mit dem Knopf wird eine Fahrt daraus.</summary>
public sealed class Tourplan
{
    public string Ziel = "", Route = "", Suche = "", Meldung = ""; public Planlinie? Linie; public DateOnly Ab; public int Tage; public readonly List<int> Mit = new(); public Kletterstil Stil; public Reisewahl Wahl = new();
    /// <summary>Auf einem Abenteuer Nachschub einfliegen lassen. Null wie vorgeschlagen.</summary>
    public bool? Nachschub;
    public bool MitNachschub(Karrierewelt k) => Nachschub ?? k.Kern.NachschubLohnt(Ziel, Ab.Year, Mit.Count + 1);
    /// <summary>Wen man aus seinem Profil eingeladen hat. Er bleibt im Team, egal welchen Berg man danach aussucht.</summary>
    public int Gast;
    private string _fuer = ""; private IReadOnlyList<Mitkommer> _wer = Array.Empty<Mitkommer>(); private Tourauskunft? _auskunft;

    /// <summary>Wann es dort passt: gleich morgen, wenn der Monat gut ist, sonst am Ersten des nächsten guten. Braucht man eine Genehmigung, erst nach ihrer Frist.</summary>
    public DateOnly Passt(Karrierewelt k, string ziel)
    {
        // Ein Abenteuer hat einen üblichen ersten Tag, und bis dahin muss man angereist sein
        if (Karriereregeln.IstAbenteuer(ziel)) { var (m, d) = (k.Kern.Abenteuerregeln.Angabe(ziel).LosMonat, k.Kern.Abenteuerregeln.Angabe(ziel).LosTag); int vorher = k.Expeditionen.Genehmigung(k.Spieler, ziel, k.Heute.AddYears(1), 1).VorlaufMonate; for (int j = k.Heute.Year; ; j++) { var los = new DateOnly(j, m, d).AddDays(-k.Zeit.Reise(k.Spieler, ziel, new DateOnly(j, m, d)).TageHin); if (los > k.Heute.AddMonths(vorher)) return los; } }
        var g = k.Expeditionen.Genehmigung(k.Spieler, ziel, k.Heute.AddYears(1), 1); var ab = g.Stand == Genehmigungsstand.Noetig ? k.Heute.AddMonths(g.VorlaufMonate).AddDays(1) : k.Heute.AddDays(1); if (k.Fahrten.Laufende(k.Spieler) is { } weg && ab <= weg.Rueckkehr) ab = (weg.Rueckkehr < k.Heute ? k.Heute : weg.Rueckkehr).AddDays(1); if (k.Regeln.Fahrtart(ziel) == Fahrtart.Expedition) while (k.Planung.FragenBis(ziel, ab, ab.AddMonths(1)) < k.Heute) ab = ab.AddDays(1);      // auf eine Expedition geht man nicht allein, und die anderen wollen rechtzeitig gefragt sein (P84)
        var gut = k.Zeit.GuteMonate(ziel); // Die Vorlaufzeit hängt vom Jahr ab, deshalb wird mit dem Termin noch einmal nachgesehen
        for (int i = 0; ; i++) { if (gut.Count > 0 && !gut.Contains(ab.Month)) { var t = new DateOnly(ab.Year, ab.Month, 1); do t = t.AddMonths(1); while (!gut.Contains(t.Month)); ab = t; } if (i >= 3 || k.Expeditionen.Genehmigung(k.Spieler, ziel, ab, 1) is not { Stand: Genehmigungsstand.Noetig } h || k.Heute.AddMonths(h.VorlaufMonate) < ab) return ab; ab = k.Heute.AddMonths(h.VorlaufMonate).AddDays(1); }
    }
    public void Nimm(Karrierewelt k, string ziel, string route)
    {
        (Ziel, Linie, Meldung, Suche, Wahl, Nachschub) = (ziel, null, "", "", new(), null); Mit.Clear(); if (Gast != 0) Mit.Add(Gast); Route = route.Length > 0 ? route : k.Planung.Routen(k.Spieler, ziel).FirstOrDefault() ?? k.Fern.Routen(ziel).FirstOrDefault(r => r.Bekannt)?.Id ?? ""; Ab = Passt(k, ziel); Tage = k.Planung.Bergtage(ziel, Route);
    }
    /// <summary>Auf fremder Genehmigung gelten ihre Route und ihre Dauer (P185, P235).</summary>
    public void PasstZurZusage(Karrierewelt k, string route)
    {
        if (k.Expeditionen.Zusage(k.Spieler, Ziel, Route, Ab, 1, Tage)?.Grund == "route") { Route = route; Tage = k.Planung.Bergtage(Ziel, Route); } int wochen = k.Expeditionen.Genehmigung(k.Spieler, Ziel, Ab, 1).Wochen; if (wochen > 0) Tage = Math.Min(Tage, wochen * 7);
    }
    public void Nimm(Tourvorschlag v) { (Ziel, Route, Ab, Tage, Linie, Meldung, Suche, Nachschub) = (v.Ziel, v.Route, v.Ab, v.Tage, null, "", "", null); Wahl = new(); Mit.Clear(); Mit.AddRange(v.Mit); if (Gast != 0 && !Mit.Contains(Gast)) Mit.Add(Gast); }

    /// <summary>Womit er fährt, gehört zum Plan. Solange der Kern damit rechnet, zählt es wie bei einer echten Fahrt.</summary>
    public Reiseentwurf Entwurf(Karrierewelt k) => new(Ziel, Ab, Tage, Mit.Prepend(k.Spieler).ToArray(), k.Regeln.Fahrtart(Ziel), Wahl) { Nachschub = Karriereregeln.IstAbenteuer(Ziel) ? MitNachschub(k) : null };
    private void Rechne(Karrierewelt k)
    {
        string s = string.Join('|', Ziel, Route, Ab, Tage, string.Join(',', Mit), Wahl, Nachschub, k.Heute, k.Geld.Konto(k.Spieler)); if (s == _fuer) return; _fuer = s; using var _ = k.Zeit.Entwirf(Entwurf(k)); var r = k.Zeit.Reise(k.Spieler, Ziel, Ab);
        _auskunft = k.Planung.Auskunft(k.Spieler, Ziel, Route, Ab, Mit.Count + 1, Tage); var bis = Ab.AddDays(r.TageHin + Tage + r.TageZurueck); _wer = k.Planung.WerKaemeMit(k.Spieler, Ziel, Route, Ab, bis); _wer = _wer.Concat(Mit.Where(w => _wer.All(m => m.Wer != w)).ToArray().Select(w => k.Planung.WasSagtEr(w, k.Spieler, Ziel, Route, Ab, bis))).ToArray();      // wen er selbst fragt, der steht auch da, wenn er sonst nicht auf der Liste wäre (WM-NACHFIX, 5E N12)
    }
    public Tourauskunft? Auskunft(Karrierewelt k) { Rechne(k); return _auskunft; }
    public IReadOnlyList<Mitkommer> WerKaemeMit(Karrierewelt k) { Rechne(k); return _wer; }
}

/// <summary>
/// Tour planen (oberflaeche/trip.png, P304, Anfrage 64): Die Figur hat alles ausgefüllt, man ändert nur, was einem nicht passt. Was fehlt, ist orange und hat einen Knopf. Ohne Ziel steht hier, wohin man könnte.
/// </summary>
public sealed class PlanenSeite : Blattseite
{
    internal PlanenSeite(Spielkern kern, Karriereablauf ablauf) : base(kern, ablauf, Karriereseitennamen.Tour, "Eine Tour planen, mit allem, was die eigene Figur dazu sagt") { }
    private Tourplan P => A.Plan;
    private const int Hoechstens = 8, Leute = 6, Abenteuertage = 120;

    protected override string Titel => P.Ziel.Length == 0 ? P.Gast != 0 ? T("karriere_tour.wohin_mit", ("name", NameVon(P.Gast))) : T("karriere_tour.wohin") : Bergname(P.Ziel);
    protected override string? Zurueck { get { return Karriereseitennamen.Vorhaben; } }
    protected override void Suche(string text) { P.Suche = text; }

    protected override IEnumerable<Block> Bloecke() => !K.SpielerLebt ? Array.Empty<Block>() : P.Ziel.Length == 0 ? Wohin() : Plan();

    // ---- Wohin -----------------------------------------------------------------------------------------------------------------------------

    private IEnumerable<Block> Wohin()
    {
        int ich = K.Spieler; var vor = K.Planung.Vorschlaege(ich, 3).Select((v, i) => new Blattzeile(Karriereregeln.IstAbenteuer(v.Ziel) ? Bergname(v.Ziel) : T("karriere_tour.berg_route", ("berg", Bergname(v.Ziel)), ("route", Routenname(v.Ziel, v.Route))), T("karriere_tour.vorschlag", ("wann", F.MonatJahr(v.Ab.Month, v.Ab.Year)), ("tage", Tage(v.Tage)), ("m", M(v.Kosten))), "", new Knopf("vorschlag" + i, T("karriere_tour.ansehen"), () => { P.Nimm(v); return null; }, "", i == 0)) { Unten = Kern.Texte.Hole(K.Planung.WarumVorschlag(ich, v)) + (v.Mit.Count == 0 ? "" : " " + T("karriere_tour.mit", ("namen", Namen(v.Mit)))) + (K.Planung.KannVor(v.Mit.Prepend(ich), v.Ziel, v.Route) ? "" : " " + T(v.Mit.Count == 0 ? "karriere_planung.keiner_vor_allein" : "karriere_planung.keiner_vor")) }).ToArray();
        yield return new Block("vorschlaege", T("karriere_tour.vorschlaege", ("name", K.Bestand[ich].Kletterer.Vorname)), "links", true, vor.Length > 0 ? vor : new[] { new Blattzeile(T("karriere_tour.keine_vorschlaege"), "") });
        var nah = K.Planung.Wochenendziele(ich).OrderByDescending(w => K.Zeit.IstHausberg(ich, w.Ziel)).ThenByDescending(w => w.Klettertage).Take(Hoechstens).Select((w, i) => Berg("woche" + i, w.Ziel, T(w.Klettertage == 1 ? "karriere_tour.klettertag" : "karriere_tour.klettertage", ("zahl", w.Klettertage)), w.Klettertage)).ToArray(); if (nah.Length > 0) yield return new Block("nah", T("karriere_tour.wochenende"), "rechts", false, nah);
        // Die Abenteuer ohne Klettern, die man in diesem Jahr schon machen kann (F31)
        yield return new Block("abenteuer", T("karriere_tour.abenteuer"), "rechts", false, Kern.Abenteuerregeln.Alle.Where(x => K.Regeln.Berge.Finde(x.Ziel) is not null && (Kern.Abenteuerweg(x.Ziel).AnreiseAb ?? 0) <= K.Heute.Year).OrderByDescending(x => x.Stufe * 1000 + x.Berg).ThenBy(x => x.Kurz, StringComparer.Ordinal).Select((x, i) => Berg("abenteuer" + i, x.Ziel, F.Strecke(Kern.Abenteuerweg(x.Ziel).LaengeKm))).ToArray());
        string s = P.Suche; var gefunden = s.Length < 2 ? Array.Empty<Blattzeile>() : K.Regeln.Berge.Alle.Where(b => b.Name.Contains(s, StringComparison.OrdinalIgnoreCase) || Bergname(b.Id).Contains(s, StringComparison.OrdinalIgnoreCase)).OrderByDescending(b => b.Routen).Take(Hoechstens).Select((b, i) => Berg("berg" + i, b.Id, Mit(Hoehe(b.Hoehe), b.Gebietsname))).ToArray();
        yield return new Block("suche", T("karriere_tour.suche"), "links", false, gefunden.Length > 0 || s.Length < 2 ? gefunden : new[] { new Blattzeile(T("karriere_tour.nichts_gefunden"), "") }) { Suche = s };
    }
    /// <param name="tage">So viele Klettertage bleiben an einem Wochenende (P85), 0 für die übliche Dauer. Die Abreise ist dann am nächsten Wochenende.</param>
    private Blattzeile Berg(string id, string ziel, string wert, int tage = 0) => new(Bergname(ziel), wert, "", new Knopf(id, T("karriere_tour.ansehen"), () => { P.Nimm(K, ziel, tage > 0 ? K.Planung.Wochenendroute(K.Spieler, ziel, tage) : ""); if (tage > 0) { P.Tage = tage; var los = tage == 1 ? DayOfWeek.Friday : DayOfWeek.Saturday; while (P.Ab.DayOfWeek != los) P.Ab = P.Ab.AddDays(1); } return null; }));

    // ---- Der Plan ---------------------------------------------------------------------------------------------------------------------------

    private IEnumerable<Block> Plan()
    {
        using var _ = K.Zeit.Entwirf(P.Entwurf(K)); int ich = K.Spieler; var a = P.Auskunft(K); var fehlt = a?.Fehlt ?? Fehlt.Nichts; var reise = K.Zeit.Reise(ich, P.Ziel, P.Ab); var bis = P.Ab.AddDays(reise.TageHin + P.Tage + reise.TageZurueck); string Art(Fehlt f) => (fehlt & f) != 0 ? "achtung" : "";
        var routen = K.Fern.Routen(P.Ziel).Where(r => r.Bekannt).Select(r => r.Id).Concat(K.Planung.Routen(ich, P.Ziel)).Append(P.Route).Where(r => r.Length > 0).Distinct().ToArray(); int jetzt = Array.IndexOf(routen, P.Route);
        var z = new List<Blattzeile>
        {
            new(T("karriere_tour.route"), P.Linie is { } l ? Linienname(l) : Routenname(P.Ziel, P.Route), Art(Fehlt.Koennen) + "", Ohne3D(P.Ziel) is { Length: > 0 } ? Array.Empty<Knopf>() : new[] { In3D() }) { Unten = Ohne3D(P.Ziel) is { Length: > 0 } warum ? T("karriere_tour.ohne_3d", ("grund", warum)) : "", Id = "route", Pfeile = routen.Length < 2 && P.Linie is null ? null : r => { P.Linie = null; P.Route = routen[Schritt(Math.Max(0, jetzt), r, routen.Length)]; P.Tage = K.Planung.Bergtage(P.Ziel, P.Route); }, Liste = routen.Length > 2 ? routen.Select(r => Routenname(P.Ziel, r)).ToArray() : null, Stelle = jetzt },
            new(T("karriere_tour.monat"), F.MonatJahr(P.Ab.Month, P.Ab.Year)) { Id = "monat", OhneZurueck = P.Ab.AddMonths(-1) <= K.Heute, Pfeile = r => { var t = P.Ab.AddMonths(Math.Sign(r)); if (t > K.Heute) P.Ab = t; } },
            new(T("karriere_tour.abreise"), F.Tag(P.Ab), Art(Fehlt.Jahreszeit)) { Id = "ab", OhneZurueck = P.Ab.AddDays(-7) <= K.Heute, Pfeile = r => { var t = P.Ab.AddDays(7 * Math.Sign(r)); if (t > K.Heute) P.Ab = t; } },
            new(T("karriere_tour.gute_zeit"), Monate()),
            new(T(Abenteuer ? "karriere_tour.unterwegs" : "karriere_tour.bergtage"), Tage(P.Tage)) { Id = "tage", Pfeile = r => P.Tage = Math.Clamp(P.Tage + Math.Sign(r), 1, Math.Max(Abenteuertage, Abenteuer ? 1000 : 0)) },
            P.Wahl.Bleibt && !K.Zeit.IstHausberg(ich, P.Ziel) ? new(T("karriere_anreise.bleibt_ab"), F.Tag(P.Ab.AddDays(reise.TageHin + P.Tage))) : new(T("karriere_tour.zurueck_am"), F.Tag(bis)),
            new(T("karriere_tour.wie"), T("karriere_tour.stil_" + P.Stil.ToString().ToLowerInvariant())) { Id = "stil", Pfeile = r => { var s = P.Mit.Count == 0 ? new[] { Kletterstil.Ueblich, Kletterstil.Frei, Kletterstil.OhneSeil } : new[] { Kletterstil.Ueblich, Kletterstil.Frei }; P.Stil = s[Schritt(Math.Max(0, Array.IndexOf(s, P.Stil)), r, s.Length)]; } },
            Genehmigung(ich, fehlt), Anreise(ich, reise), Ausruestung(ich), new(T("karriere_tour.kosten"), K.Geld.ImKader(ich) ? T("karriere_tour.zahlt_staat") : M(a?.Kosten ?? 0), Art(Fehlt.Geld)), new(T("karriere_tour.hast_du"), M(a?.HatDafuer ?? 0), Art(Fehlt.Geld)), Urlaub(ich, bis),
        }; if (NochVerletzt(P.Ab).FirstOrDefault() is { } krank) z.Insert(3, krank); if (K.Geld.ImKader(ich)) z.RemoveAll(x => x.Name == T("karriere_tour.hast_du"));
        if (Abenteuer) { z.RemoveAll(x => x.Id == "stil"); z[0] = new(T("karriere_tour.strecke"), F.Strecke(Kern.Abenteuerweg(P.Ziel).LaengeKm), Art(Fehlt.Koennen)); if (Nachschub(a) is { } nachschub) z.Insert(z.FindIndex(x => x.Id == "tage") + 1, nachschub); }
        var wert = Wert(ich, reise); if (Wertzeile(wert, Abenteuer) is { } wz) z.Insert(1, wz);
        // Wer zuhause wartet, warnt schon beim Planen (Anfrage 56), außer er kommt selbst mit
        if (K.Beziehungen.Partner is { } zuhause && !P.Mit.Contains(zuhause.Nummer) && K.Beziehungen.WasSagtDieFamilie(ich, P.Ziel, P.Ab, bis) is not Familienantwort.KeinPartner and var sagt) z.Add(new(K.Bestand[zuhause.Nummer].Kletterer.Vorname, T("karriere_familie.sagt_" + sagt.ToString().ToLowerInvariant()), sagt == Familienantwort.Einverstanden ? "ok" : "achtung"));
        string grund = K.Expeditionen.DarfSelbstPlanen(ich, P.Ziel) is { } verbot ? Kern.Texte.Hole(verbot) : Abenteuer && Kern.Abenteuerweg(P.Ziel).AnreiseAb is { } erstAb && P.Ab.Year < erstAb ? T("karriere_tour.abenteuer_ab", ("jahr", erstAb.ToString(System.Globalization.CultureInfo.InvariantCulture))) : !K.Fahrten.Frei(ich, P.Ab, bis) ? T("karriere_tour.schon_weg") : P.Ab.AddDays(-1) <= K.Heute && K.Leute.KrankBis(ich) is { } krankBis && !K.Leute.KannLos(ich, P.Ab) ? T("karriere_zuhause.krank_nicht_los", ("tag", F.TagMonat(krankBis))) : "";
        yield return new Block("plan", T("karriere_tour.plan"), "links", false, z, new[] { new Knopf("planen", T("karriere_tour.planen"), Plane, grund, true), new Knopf("merken", T("karriere_tour.merken"), () => { K.Verteiler.Schritt(() => K.Planung.MerkeLinie(ich, P.Ziel, P.Route)); P.Meldung = T("karriere_tour.gemerkt"); return null; }, P.Route.Length == 0 || P.Linie is not null ? T("karriere_tour.merken_nicht") : K.Planung.Merkliste(ich).Any(m => m.Route == P.Route) ? T("karriere_tour.schon_gemerkt") : ""), new Knopf("anders", T(Abenteuer ? "karriere_tour.anderes_ziel" : "karriere_tour.anderer_berg"), () => { A.Plan = new Tourplan { Gast = P.Gast }; return null; }) }.Where(x => !Abenteuer || x.Id != "merken").ToArray()) { Text = P.Meldung.Length > 0 ? new[] { P.Meldung } : Array.Empty<string>() };
        if (!Abenteuer && Bilderblock(ich) is { } bilder) yield return bilder;
        yield return Meinung(ich, a, wert); yield return Wer(ich, bis);
    }
    /// <summary>Was Nachschub auf einem Abenteuer kostet: auf dem Eis je Ort ein Flug, sonst kauft man das Essen unterwegs (NACHSCHUB).</summary>
    private Blattzeile? Nachschub(Tourauskunft? a)
    {
        int n = Kern.Nachschubfluege(P.Ziel, P.Ab.Year), m = n * K.Zeit.Kleinflugzeug(P.Ab.Year); string name = T("karriere_tour.nachschub"); if (n == 0) return !Kern.KauftUnterwegs(P.Ziel, P.Ab.Year) ? null : new(name, T("karriere_tour.nachschub_kaufen", ("m", M(K.Geld.EssenAmTag))));
        bool an = P.MitNachschub(K), hilft = an && a is { } x && (x.Fehlt & Fehlt.Geld) != 0 && OhneReichtEs();
        return new(name, !an ? T("karriere_tour.nachschub_keiner") : n == 1 ? T("karriere_tour.nachschub_flug", ("m", M(m))) : T("karriere_tour.nachschub_fluege", ("zahl", n), ("m", M(m))), hilft ? "achtung" : "") { Id = "nachschub", Unten = hilft ? T("karriere_tour.nachschub_ohne_reicht") : "", Pfeile = _ => { int leute = P.Mit.Count + 1, j = P.Ab.Year; P.Tage = Math.Max(1, P.Tage + Kern.Abenteuerplan(P.Ziel, j, leute, an).Tage - Kern.Abenteuerplan(P.Ziel, j, leute, !an).Tage); P.Nachschub = !an; } };
    }
    private bool OhneReichtEs()
    {
        int leute = P.Mit.Count + 1, tage = P.Tage + Kern.Abenteuerplan(P.Ziel, P.Ab.Year, leute, true).Tage - Kern.Abenteuerplan(P.Ziel, P.Ab.Year, leute).Tage; using var _ = K.Zeit.Entwirf(P.Entwurf(K) with { Nachschub = false, Bergtage = tage }); return K.Planung.Auskunft(K.Spieler, P.Ziel, P.Route, P.Ab, leute, tage) is { } x && (x.Fehlt & Fehlt.Geld) == 0;
    }
    private Tourwert? Wert(int ich, Reiseweg r)
    {
        var art = Fahrtartvon(P.Ziel); string route = P.Linie is null ? P.Route : P.Linie.GleichWie; return K.Ruhm.WasWaereEsWert(ich, new Tourfrage(P.Ziel, route, P.Ab.AddDays(r.TageHin + P.Tage / 2), P.Mit.Count + 1, art == Fahrtart.Expedition, 0, K.Regeln.Berge[P.Ziel].Hoehe >= 8000, P.Stil, P.Linie is { GleichWie.Length: 0 }, P.Linie?.Weitere, P.Linie?.Gerade ?? false, P.Linie?.Fels ?? 0, P.Linie?.Eis ?? 0, P.Linie?.Hoehenmeter ?? 0));
    }
    private Knopf In3D() => new("in_3d", T("karriere_tour.in_3d"), () => (Kern.Werte as Spiel.Spielwerte)?.KarriereAnsehen(P.Ziel, P.Route, P.Linie, Name, x => { if (x is not var (_, route, linie)) return; (P.Route, P.Linie) = (linie is null ? route : linie.GleichWie, linie); }), Ohne3D(P.Ziel));
    private string Monate() { var l = K.Zeit.GuteMonate(P.Ziel); return l.Count is 0 or 12 ? T("karriere_tour.immer") : string.Join(", ", l.Select(F.Monat)); }

    private Blattzeile Genehmigung(int ich, Fehlt fehlt)
    {
        var g = K.Expeditionen.Genehmigung(ich, P.Ziel, P.Ab, P.Mit.Count + 1); string art = (fehlt & Fehlt.Genehmigung) != 0 ? "achtung" : ""; if (K.Expeditionen.Zusage(ich, P.Ziel, P.Linie is null ? P.Route : P.Linie.GleichWie, P.Ab, P.Mit.Count + 1, P.Tage) is { } zu) return zu.Grund.Length > 0 ? new(T("karriere_tour.genehmigung"), T("karriere_expeditionen.mitlauf_geht_nicht_" + zu.Grund, ("wer", NameVon(zu.Leiter)), ("ziel", Bergname(P.Ziel))), "achtung") : new(T("karriere_tour.genehmigung"), T("karriere_fahrt.mitlauf", ("name", NameVon(zu.Leiter))) + (zu.Anteil > 0 ? ", " + M(zu.Anteil) : ""), "ok"); return new(T("karriere_tour.genehmigung"), K.Expeditionen.DarfSelbstPlanen(ich, P.Ziel) is not null ? T("karriere_tour.gen_staat") : g.Stand switch { Genehmigungsstand.Unnoetig => T("karriere_tour.gen_keine"), Genehmigungsstand.Gesperrt => T("karriere_tour.gen_zu"), Genehmigungsstand.Vergeben => T("karriere_tour.gen_vergeben"), _ => T("karriere_tour.gen_noetig", ("monate", g.VorlaufMonate), ("m", M(g.Preis))) }, g.Stand is Genehmigungsstand.Gesperrt or Genehmigungsstand.Vergeben ? "achtung" : art);
    }
    private Blattzeile Anreise(int ich, Reiseweg r)
    {
        var q = K.Zeit.Reisewege(P.Entwurf(K)); string wert = q is null ? T("karriere_tour.anreise_wert", ("tage", Tage(r.TageHin)), ("m", M(r.Kosten))) : Reisewort(q); if (Math.Ceiling(r.Gehtage) >= 1) { int ruhe = q?.Berg.FirstOrDefault(b => b.An)?.Ruhetage ?? K.Zeit.Anmarsch(P.Ziel, P.Ab.Year).Ruhetage; string gehen = Tage((int)Math.Ceiling(r.Gehtage)); wert += ", " + (ruhe > 0 ? T("karriere_tour.zu_fuss_ruhe", ("tage", gehen), ("ruhe", Tage(ruhe))) : T("karriere_tour.zu_fuss", ("tage", gehen))); } var s = K.Zeit.Sicherheit(P.Ziel, P.Ab); if (K.Zeit.SchutzgeldDort(P.Ziel, P.Ab) is > 0 and var schutz) wert += ". " + T("karriere_tour.schutzgeld", ("m", M(schutz))); return new(T("karriere_tour.anreise"), s >= Unsicherheit.Unsicher ? wert + ". " + T("karriere_tour.unsicher_" + s.ToString().ToLowerInvariant()) : wert, s >= Unsicherheit.Unsicher ? "achtung" : "", q is null ? Array.Empty<Knopf>() : new[] { Zu("anreise", T("karriere_anreise.waehlen"), Karriereseitennamen.Anreise, () => A.Anreise = 0) });
    }
    /// <summary>Bilder der Bergseiten und den Führer kauft man selbst (P223). Sie kommen mit der Post.</summary>
    private Block? Bilderblock(int ich)
    {
        string ziel = P.Ziel; var preis = K.Geld.Bildpreise; var hier = P.Route.Length > 0 ? K.Fern.SeiteVon(ziel, P.Route) : ""; var z = new List<Blattzeile>();
        void Ding(string id, string seite, string name, int m, bool hat, bool gibt, Action bestellen)
        {
            if (hat) z.Add(new(name, T("karriere_tour.bild_hast"), "gut") { Id = id });
            else if (K.Geld.BildUnterwegs(ich, ziel, seite)) z.Add(new(name, T("karriere_tour.bild_post")) { Id = id });
            else if (gibt) z.Add(new(name, "", "", new Knopf(id, T("karriere_tour.bild_kaufen", ("m", M(m))), () => { K.Verteiler.Schritt(bestellen); return null; }, Geldgrund(ich, m))) { Id = id });
        }
        foreach (var seite in new[] { "nord", "ost", "sued", "west" })
            Ding("bild_" + seite, seite, T("karriere_tour.bild_" + seite) + (seite == hier ? " " + T("karriere_tour.bild_deine") : ""), preis.Bild, K.Geld.HatBild(ich, ziel, seite), K.Geld.GibtBild(ziel, seite), () => K.Geld.BestelleBild(ich, ziel, seite));
        Ding("fuehrer", "", T("karriere_tour.fuehrerbuch"), preis.Buch, K.Geld.HatBuch(ich, ziel), K.Ruhm.SchonGeschafft(ziel), () => K.Geld.BestelleBuch(ich, ziel));
        return z.Count == 0 ? null : new Block("bilder", T("karriere_tour.bilder", ("tage", preis.Tage)), "links", false, z);
    }

    private Blattzeile Ausruestung(int ich) => Ausruestungszeile(ich, P.Ziel, P.Route, Fahrtartvon(P.Ziel));
    private bool Abenteuer => Karriereregeln.IstAbenteuer(P.Ziel);
    private Fahrtart Fahrtartvon(string ziel) => Karriereregeln.IstAbenteuer(ziel) ? Fahrtart.Abenteuer : K.Zeit.Anmarsch(ziel, P.Ab.Year).Gehtage > 0 && K.Expeditionen.Stelle(Expeditionsart.Alpinstil, K.Spieler, ziel, P.Ab) is not null && K.Regeln.Berge[ziel].Hoehe >= 6000 ? Fahrtart.Expedition : Fahrtart.Tour;
    private Blattzeile Urlaub(int ich, DateOnly bis)
    {
        var u = K.Geld.Urlaub(ich, P.Ab, bis.AddDays(-1)); return new(T("karriere_tour.urlaub"), u.Kuendigung ? T("karriere_tour.urlaub_kuendigung") : !u.Geht ? T("karriere_tour.urlaub_nein") : u.VerlorenerLohn > 0 ? T("karriere_tour.urlaub_lohn", ("m", M(u.VerlorenerLohn))) : T("karriere_tour.urlaub_ja"), u.Kuendigung || !u.Geht ? "achtung" : "") { Unten = u.SchuleWieder is { } s ? T("karriere_tour.schule_wieder", ("tag", F.TagMonatJahr(s))) : u.StudiumWeiter is { } w ? T("karriere_tour.studium_weiter", ("tag", F.TagMonatJahr(w))) : u.LehrjahrWeg ? T("karriere_tour.lehrjahr_weg") : "" };
    }

    /// <summary>Was die Figur denkt, in Sätzen (P216, P170, P241).</summary>
    private Block Meinung(int ich, Tourauskunft? a, Tourwert? wert)
    {
        var s = new List<string>(); if (a is not null)
        {
            s.Add(Kern.Texte.Hole(Planungstexte.Von(a.Groesse)) + "."); s.AddRange(Planungstexte.Von(a.Fehlt & ~Fehlt.Zeit & ~(K.Expeditionen.DarfSelbstPlanen(ich, P.Ziel) is null ? Fehlt.Nichts : Fehlt.Genehmigung)).Select(t => Kern.Texte.Hole(t))); if ((a.Fehlt & Fehlt.Zeit) != 0) s.Add(T(WarumNicht(ich))); if (P.Linie is null && !K.Planung.KannVor(P.Mit.Prepend(ich), P.Ziel, P.Route)) s.Add(T(P.Mit.Count == 0 ? "karriere_planung.keiner_vor_allein" : "karriere_planung.keiner_vor")); else if (a.Fehlt == Fehlt.Nichts) s.Add(T("karriere_tour.alles_da")); s.Add(T(a.Gefahr > a.Grenze ? "karriere_tour.zu_gefaehrlich" : a.Gefahr > a.Grenze / 2 ? "karriere_tour.gefaehrlich" : "karriere_tour.sicher"));
            if (a.Weg != Zielweg.Selbst) s.Add(Kern.Texte.Hole(Planungstexte.Von(a.Weg)) + "."); if (wert is { WandOffen: true } && P.Linie is not { Gerade: true }) s.Add(T("karriere_tour.wand_offen"));
        }
        return new Block("meinung", T("karriere_tour.meinung", ("name", K.Bestand[ich].Kletterer.Vorname)), "rechts", true, Array.Empty<Blattzeile>()) { Text = s, Foto = Foto(P.Ziel, P.Route, P.Linie) };
    }

    /// <summary>Warum er dann nicht kann: Er ist schon weg, der Chef lässt ihn nicht, der Lohn fehlt ihm oder zuhause will ihn jemand nicht so lange missen. Jeder Grund hat seinen eigenen Satz.</summary>
    private string WarumNicht(int ich)
    {
        var r = K.Zeit.Reise(ich, P.Ziel, P.Ab); var bis = P.Ab.AddDays(r.TageHin + P.Tage + r.TageZurueck); if (!K.Fahrten.Frei(ich, P.Ab, bis)) return "karriere_tour.schon_weg"; var u = K.Geld.Urlaub(ich, P.Ab, bis.AddDays(-1));
        return !u.Geht ? "karriere_planung.fehlt_zeit" : u.VerlorenerLohn > 0 ? "karriere_tour.zeit_lohn" : "karriere_tour.zeit_familie";
    }

    private Block Wer(int ich, DateOnly bis)
    {
        var l = P.WerKaemeMit(K); var z = new List<Blattzeile>(); bool spaet = K.Planung.FragenBis(P.Ziel, P.Ab, bis) < K.Heute; var ab = P.Ab; while (spaet && K.Planung.FragenBis(P.Ziel, ab, ab.AddDays(bis.DayNumber - P.Ab.DayNumber)) < K.Heute) ab = ab.AddDays(1); string zuSpaet = spaet ? T("karriere_tour.zu_spaet_fragen", ("tag", F.TagMonatJahr(ab))) : ""; foreach (var m in l.Where(m => P.Mit.Contains(m.Wer)).Concat(l.Where(m => !P.Mit.Contains(m.Wer))).Take(Math.Max(Leute, P.Mit.Count)))
        {
            int wer = m.Wer; bool mit = P.Mit.Contains(wer); z.Add(new Blattzeile(NameVon(wer), Kern.Texte.Hole(Planungstexte.Sagt(K, m)), !m.Ja ? "achtung" : mit ? "ok" : "", new Knopf("mit" + wer, T(mit ? "karriere_tour.doch_nicht" : "karriere_tour.fragen"), () => { if (!P.Mit.Remove(wer)) P.Mit.Add(wer); else if (P.Gast == wer) P.Gast = 0; if (P.Mit.Count > 0 && P.Stil == Kletterstil.OhneSeil) P.Stil = Kletterstil.Ueblich; return null; }, mit ? "" : m.Ja ? zuSpaet : T("karriere_tour.sagt_nein"))) { Gesicht = wer });
        }
        return new Block("wer", T(P.Mit.Count == 0 ? "karriere_tour.allein" : P.Mit.Count == 1 ? "karriere_tour.zu_zweit" : "karriere_tour.zu_mehreren", ("zahl", P.Mit.Count + 1)), "rechts", false, z.Count > 0 ? z : new List<Blattzeile> { new(T("karriere_tour.niemand"), "") });
    }

    /// <summary>Aus dem Plan wird eine Fahrt. Die anderen antworten gleich.</summary>
    private string? Plane()
    {
        int ich = K.Spieler; Fahrt? f = null; var gefragt = P.Mit.ToArray(); if (gefragt.Length > 0) { var r = K.Zeit.Reise(ich, P.Ziel, P.Ab); if (K.Planung.FragenBis(P.Ziel, P.Ab, P.Ab.AddDays(r.TageHin + P.Tage + r.TageZurueck)) < K.Heute) { P.Meldung = T("karriere_tour.zu_spaet"); return null; } } using var _ = K.Zeit.Entwirf(P.Entwurf(K)); K.Verteiler.Schritt(() => { f = K.Planung.Plane(ich, new Tourvorschlag(Vorhabenart.Tour, P.Ziel, P.Linie is null ? P.Route : P.Linie.GleichWie, P.Ab, P.Tage, P.Auskunft(K)?.Kosten ?? 0, gefragt), P.Wahl.Bleibt && !K.Zeit.IstHausberg(ich, P.Ziel)); if (f is not null && P.Stil != Kletterstil.Ueblich && (P.Stil != Kletterstil.OhneSeil || f.Leute.Count == 1)) f.Stil = P.Stil; });
        if (f is null) { P.Meldung = T("karriere_tour.geht_nicht"); return null; } if (P.Linie is { GleichWie.Length: 0 } eigen && K.Seiten is Seitenthema th) th.Linien[f.Nr] = eigen;
        var nein = gefragt.Where(w => !f.Leute.Contains(w)).ToArray(); A.Fahrt = f.Nr; A.Meldung = nein.Length == 0 ? "" : T(nein.Length == 1 ? "karriere_fahrt.sagt_ab" : "karriere_fahrt.sagen_ab", ("namen", Namen(nein))); A.Plan = new Tourplan(); return Karriereseitennamen.Fahrt;
    }
}
