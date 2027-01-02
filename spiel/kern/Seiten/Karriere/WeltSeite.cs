using System.Globalization;
using System.Text.Json.Nodes;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Planung;
using MountainMaster.Kern.Karriere.Ruhm;

namespace MountainMaster.Kern.Seiten.Karriere;

/// <summary>World: die Karte mit allen Gegenden, die gewählte Gegend, wer wo ist und die Zeitung (oberflaeche/world.png, P304, Anfrage 44).</summary>
public sealed class WeltSeite : Lebensseite
{
    private int _gebiet; private string _suche = "", _nur = "alle";
    protected override void VonVorn() { base.VonVorn(); (_gebiet, _suche, _nur) = (0, "", "alle"); }
    internal WeltSeite(Spielkern kern, Karriereablauf ablauf) : base(kern, ablauf, Karriereseitennamen.Welt, "World, die Karte mit allen Gegenden (P304)",
        new Angabe("gegenden", Typ.Liste, "die Nadeln der Karte, je nr (der ersten Gegend darin), x und y von 0 bis 1, name, zahl (so viele Berge), gute_zeit (ja, wenn der Monat gerade passt), leute (ja, wenn dort jemand ist, den man kennt) und an. Was auf der Karte zu dicht beieinander liegt, teilt sich eine Nadel"),
        new Angabe("gegend", Typ.Objekt, "die gewählte, nr, name und berge (je id, name, hoehe, routen und geschafft)"), new Angabe("gefunden", Typ.Liste, "Berge zur Suche, je id, name und gegend, höchstens 20"), new Angabe("zeitung", Typ.Objekt, "die neueste Ausgabe, name, monat und saetze (die drei wichtigsten), leer ohne"), new Angabe("legende", Typ.Liste, "drei Wörter: gerade gut, nicht die Zeit, jemand dort"))
        => Auswahl("gegend", "Eine Nadel auf der Karte oder eine Gegend (Antwort werte)", d => { (_gebiet, _suche) = (Zahl(d, "nr"), ""); return null; }, new Angabe("nr", Typ.Zahl, "Nummer der Gegend"));
    protected override string Menuepunkt => Name;
    protected override string? Zurueck => null;
    protected override void Suche(string text) => _suche = text;

    private sealed record Gebiet(int Nr, string Name, double Breite, double Laenge, Berginfo[] Berge);
    private Gebiet[]? _alle; private List<Gebiet[]>? _nadeln;
    private Gebiet[] Alle => _alle ??= K.Regeln.Berge.Alle.GroupBy(b => b.Gebiet).Select(g => new Gebiet(g.Key, Gebietsname(g.First()), g.Average(b => b.Breite), g.Average(b => b.Laenge), g.OrderByDescending(b => b.Routen).ThenBy(b => b.Name, StringComparer.Ordinal).ToArray())).ToArray();
    /// <summary>So nah dürfen zwei Nadeln nebeneinander stecken, als Teil der Kartenbreite. Sonst liegen sie übereinander.</summary>
    private const double Abstand = .024;
    private List<Gebiet[]> Nadeln
    {
        get
        {
            if (_nadeln is not null) return _nadeln; var l = new List<(double X, double Y, List<Gebiet> G)>();
            foreach (var g in Alle.OrderByDescending(g => g.Berge.Length)) { var p = Kartenpunkt(g.Breite, g.Laenge, ""); double x = p["x"]!.GetValue<double>(), y = Math.Min(p["y"]!.GetValue<double>(), .95); int i = l.FindIndex(n => Math.Abs(n.X - x) < Abstand && Math.Abs(n.Y - y) * 484 / 1332 < Abstand); if (i < 0) l.Add((x, y, new() { g })); else l[i].G.Add(g); }
            return _nadeln = l.Select(n => n.G.ToArray()).ToList();
        }
    }
    private HashSet<int> MeineZiele => K.Planung.Ziele(Ich).Select(v => v.Berg).Append(K.Planung.Lebenstraum(Ich)?.Berg ?? "").Concat(K.Fahrten.Von(Ich).Select(f => f.Ziel)).Concat(K.Planung.Merkliste(Ich).Select(m => m.Ziel)).Select(z => K.Regeln.Berge.Finde(z)?.Gebiet ?? 0).Where(g => g != 0).ToHashSet();
    private bool Gut(Gebiet g) => K.Zeit.GuteMonate(g.Berge[0].Id).Contains(K.Heute.Month);
    private Fahrt[] Unterwegs() => !K.SpielerLebt ? Array.Empty<Fahrt>() : K.Beziehungen.Bekannte(Ich).SelectMany(K.Fahrten.Von).Where(f => f.Laeuft).DistinctBy(f => f.Nr).OrderBy(f => f.Nr).ToArray();
    private Gebiet Jetzt => Alle.FirstOrDefault(g => g.Nr == _gebiet) ?? (K.SpielerLebt && K.Zeit.Hausberge(Ich).FirstOrDefault() is { } nah ? Alle.First(g => g.Nr == K.Regeln.Berge[nah].Gebiet) : Alle[0]);
    private static string J(double z) => z.ToString(CultureInfo.InvariantCulture);

    protected override IEnumerable<Block> Bloecke()
    {
        yield return new Block("karte", "", "oben", true, Array.Empty<Blattzeile>()) { Suche = _suche, Suchwort = T("karriere_welt.suche"), Wahl = new[] { new Wahlreihe("", new[] { "alle", "ziele", "zeit", "freunde" }.Select(n => Zeigt("nur_" + n, T("karriere_welt.nur_" + n), () => _nur = n, _nur == n)).ToArray()) } };
        if (_suche.Length >= 2) { var l = Gefunden(); yield return new Block("gegend", T("karriere_welt.gefunden"), "links", false, l.Length > 0 ? l.Select(b => new Blattzeile(Bergname(b.Id), Hoehe(b.Hoehe)) { Unten = Gebietsname(b), Klick = ZumBerg("berg_" + b.Id, b.Id) }).ToArray() : new[] { new Blattzeile(T("karriere_welt.nichts"), "") }); } else yield return Gegend();
        var unterwegs = Unterwegs(); yield return new Block("leute", T("karriere_welt.wer_ist_wo"), "mitte", false, unterwegs.Length > 0 ? unterwegs.Take(12).Select(f => { int nr = f.Leute.FirstOrDefault(w => K.Beziehungen.Kennt(Ich, w), f.Leiter); return new Blattzeile(NameVon(nr), f.Rueckkehr < K.Heute ? T("karriere_welt.noch_unterwegs") : T("karriere_welt.bis", ("tag", F.TagMonat(f.Rueckkehr)))) { Gesicht = nr, Unten = T(f.Leute.Count > 1 ? "karriere_welt.mit" : "karriere_welt.allein", ("berg", Bergname(f.Ziel)), ("zahl", f.Leute.Count - 1)), Klick = ZumBerg("fahrt" + f.Nr, f.Ziel) }; }).ToArray() : new[] { new Blattzeile(T("karriere_welt.niemand"), "") });
        yield return new Block("zeitung", "", "rechts", true, Array.Empty<Blattzeile>(), Zu("zur_zeitung", T("karriere_welt.ganze_seite"), Karriereseitennamen.Zeitung));
    }

    private Block Gegend()
    {
        var g = Jetzt; var nadel = Nadeln.First(n => n.Contains(g)); var gut = K.Zeit.GuteMonate(g.Berge[0].Id); var ziele = K.SpielerLebt ? K.Planung.Ziele(Ich).Select(v => v.Berg).Append(K.Planung.Lebenstraum(Ich)?.Berg ?? "").ToHashSet() : new(); var z = new List<Blattzeile>();
        if (nadel.Length > 1) z.Add(new(T("karriere_welt.hier"), g.Name) { Id = "gebiet", Pfeile = r => _gebiet = nadel[Schritt(Array.IndexOf(nadel, g), r, nadel.Length)].Nr, Liste = nadel.Select(n => n.Name).ToArray(), Stelle = Array.IndexOf(nadel, g) });
        foreach (var b in g.Berge) z.Add(new Blattzeile(Bergname(b.Id), b.Routen == 0 ? "" : T(b.Routen == 1 ? "karriere_welt.eine_route" : "karriere_welt.routen", ("zahl", b.Routen)), "leer") { Unten = ziele.Contains(b.Id) ? b.Hoehe > 0 ? T("karriere_welt.dein_ziel", ("hoehe", F.Meter(b.Hoehe))) : T("karriere_welt.nur_ziel") : Hoehe(b.Hoehe), Klick = ZumBerg("berg_" + b.Id, b.Id) });
        return new Block("gegend", g.Name, "links", false, z) { Neben = gut.Count is 0 or 12 ? "" : T("karriere_welt.gut_in", ("monate", Monate(gut))) };
    }
    /// <summary>Mai bis September, über den Jahreswechsel hinweg, sonst einzeln.</summary>
    private string Monate(IReadOnlyList<int> m)
    {
        var ab = m.Where(x => !m.Contains(x == 1 ? 12 : x - 1)).ToArray(); return string.Join(", ", ab.Select(von => { int bis = von; while (m.Contains(bis % 12 + 1)) bis = bis % 12 + 1; return bis == von ? F.Monat(von) : T("karriere_welt.von_bis", ("von", F.Monat(von)), ("bis", F.Monat(bis))); }));
    }
    private Berginfo[] Gefunden() => _suche.Length < 2 ? Array.Empty<Berginfo>() : K.Regeln.Berge.Alle.Where(b => b.Name.Contains(_suche, StringComparison.OrdinalIgnoreCase) || Bergname(b.Id).Contains(_suche, StringComparison.OrdinalIgnoreCase)).OrderByDescending(b => b.Routen).Take(20).ToArray();

    protected override void Mehr(JsonObject o)
    {
        var dort = Unterwegs().Select(f => K.Regeln.Berge[f.Ziel].Gebiet).ToHashSet(); var ziele = _nur == "ziele" && K.SpielerLebt ? MeineZiele : null; var jetzt = Jetzt;
        o["gegenden"] = Liste(Nadeln.Where(n => _nur switch { "ziele" => n.Any(g => ziele?.Contains(g.Nr) == true), "zeit" => n.Any(Gut), "freunde" => n.Any(g => dort.Contains(g.Nr)), _ => true }).Select(n =>
        {
            var p = Kartenpunkt(n[0].Breite, n[0].Laenge, n[0].Name); p["nr"] = n[0].Nr; p["zahl"] = n.Sum(g => g.Berge.Length); p["gute_zeit"] = n.Any(Gut); p["leute"] = n.Any(g => dort.Contains(g.Nr)); p["an"] = n.Contains(jetzt); return p;
        }));
        o["gegend"] = new JsonObject { ["nr"] = jetzt.Nr, ["name"] = jetzt.Name, ["berge"] = Liste(jetzt.Berge.Select(b => new JsonObject { ["id"] = b.Id, ["name"] = b.Name, ["hoehe"] = Hoehe(b.Hoehe), ["routen"] = b.Routen, ["geschafft"] = K.Ruhm.SchonGeschafft(b.Id) })) };
        o["gefunden"] = Liste(Gefunden().Select(b => new JsonObject { ["id"] = b.Id, ["name"] = b.Name, ["gegend"] = b.Gebiet })); o["legende"] = Texte(new[] { T("karriere_welt.zeit_gut"), T("karriere_welt.zeit_schlecht"), T("karriere_welt.jemand") });
        o["zeitung"] = K.Ruhm.Zeitung.LastOrDefault() is not { } a ? new JsonObject { ["name"] = T("karriere_zeitung.name"), ["monat"] = "", ["saetze"] = Texte(new[] { T("karriere_zeitung.noch_keine") }) } : new JsonObject { ["name"] = T("karriere_zeitung.name"), ["monat"] = F.MonatJahr(a.Monat, a.Jahr), ["saetze"] = Texte(a.Meldungen.Take(3).Select(m => Satz(m.Text))) };
    }
}

/// <summary>Ein Berg mit seiner Geschichte (oberflaeche/mountain_history.png, P32, P211, Anfrage 44). Statt der Zeichnung klebt dort das Foto aus der 3D-Ansicht mit der Linie.</summary>
public sealed class BergSeite : Lebensseite
{
    private string _route = "", _von = "", _blatt = "geschichte";
    protected override void VonVorn() { base.VonVorn(); (_route, _von, _blatt) = ("", "", "geschichte"); }
    internal BergSeite(Spielkern kern, Karriereablauf ablauf) : base(kern, ablauf, Karriereseitennamen.Berg, "Ein Berg, seine Routen und seine Geschichte (P211)") { }
    private string Ziel => A.Berg;
    protected override string Titel => Ziel.Length > 0 ? Bergname(Ziel) : "";
    protected override string Menuepunkt => Karriereseitennamen.Welt;
    protected override string? Zurueck => A.BergVon is { Length: > 0 } von && von != Name ? von : Karriereseitennamen.Welt;
    protected override IEnumerable<Knopf> Reiter => Ziel.Length == 0 ? Array.Empty<Knopf>() : new[] { "geschichte", "touren", "zeitung" }.Select(b => Zeigt("blatt_" + b, T("karriere_berg.blatt_" + b), () => _blatt = b, _blatt == b));
    private const int Hoechstens = 200;
    private static string J(int jahr) => jahr.ToString(CultureInfo.InvariantCulture);

    protected override IEnumerable<Block> Bloecke()
    {
        if (K.Regeln.Berge.Finde(Ziel) is not { } b) { yield return Ende; yield break; }
        if (_von != Ziel) (_von, _route) = (Ziel, ""); var routen = K.Fern.Routen(Ziel).Where(r => r.Bekannt).OrderBy(r => r.Jahr == 0 ? 9999 : r.Jahr).ToArray(); var chronik = K.Ruhm.ChronikAm(Ziel); string route = _route.Length > 0 ? _route : chronik.FirstOrDefault(c => c.Art == Chronikart.Erstbesteigung)?.Route is { } erste && routen.Any(r => r.Id == erste) ? erste : routen.FirstOrDefault()?.Id ?? "";
        yield return Erste(b, chronik, route); yield return Geschichte(chronik); yield return Routen(b, routen, route); if (K.Ruhm.NochOffen(Ziel, route) is { Count: > 0 } offen) yield return Offen(route, offen);
    }

    private string Leute(Chronikeintrag e) => e.Name.Length > 0 ? e.Name : Namen(e.Wer); private string Wann(Chronikeintrag e) => e.Ungefaehr ? T("karriere_berg.um", ("jahr", J(e.Tag.Year))) : e.NurJahr ? J(e.Tag.Year) : F.MonatJahr(e.Tag.Month, e.Tag.Year);
    private string RouteIn(string route) => route.Length == 0 ? "" : Routenname(Ziel, route);

    /// <summary>Oben auf Papier, wer zuerst oben war, und daneben das Foto mit der gewählten Linie.</summary>
    private Block Erste(Berginfo b, IReadOnlyList<Chronikeintrag> chronik, string route)
    {
        var e = chronik.FirstOrDefault(c => c.Art == Chronikart.Erstbesteigung) ?? (K.Ruhm.SchonGeschafft(Ziel) ? chronik.FirstOrDefault() : null); int tote = K.Ruhm.ToteAm(Ziel); var text = new List<string>(); if (e is not null) { text.Add(T("karriere_berg.zuerst", ("wann", Wann(e)))); text.Add(Leute(e)); } else text.Add(T(!Karriereregeln.IstAbenteuer(Ziel) ? "karriere_berg.noch_niemand" : K.Ruhm.SchonGeschafft(Ziel) ? "karriere_berg.schon_lange" : "karriere_berg.noch_niemand_durch")); if (tote > 0) text.Add(T(tote == 1 ? "karriere_berg.ein_toter" : "karriere_berg.tote", ("zahl", tote)));
        return new Block("erste", e is { Route.Length: > 0 } ? RouteIn(e.Route) : Bergname(Ziel), "links", true, Array.Empty<Blattzeile>()) { Text = text, Foto = Foto(Ziel, route), Neben = T("karriere_genehmigung.wo", ("hoehe", F.Meter(b.Hoehe)), ("land", string.Join(", ", b.Laender.Select(Landname)))) };
    }

    private Block Geschichte(IReadOnlyList<Chronikeintrag> chronik)
    {
        var z = new List<Blattzeile>(); Knopf? Hin(int i, IReadOnlyList<int> wer) { int nr = wer.FirstOrDefault(w => K.Bestand.Finde(w) is not null); return nr == 0 ? null : Zu("wer" + i, "", Karriereseitennamen.Leute, () => A.Zeige(Nr(nr))); }
        if (_blatt == "geschichte") foreach (var (e, i) in chronik.Select((e, i) => (e, i)).Take(Hoechstens)) z.Add(new Blattzeile(Leute(e), e.Art == Chronikart.Erstbesteigung && Karriereregeln.IstAbenteuer(Ziel) ? T("karriere_ruhm.chronikart_erstbesteigung_abenteuer") : Kern.Texte.Hole(Ruhmtexte.Name(e.Art)), "leer") { Vorn = Wann(e), Unten = RouteIn(e.Route), Klick = Hin(i, e.Wer) });
        else if (_blatt == "touren") foreach (var (t, i) in K.Ruhm.TourenAm(Ziel).Reverse().Take(Hoechstens).Select((t, i) => (t, i))) z.Add(new Blattzeile(Namen(t.Oben.Concat(t.Dabei).Distinct()), T(t.Tote.Count > 0 ? t.Tote.Count == 1 ? "karriere_berg.einer_starb" : "karriere_berg.starben" : "karriere_berg.ausgang", ("ausgang", Kern.Texte.Hole(Ruhmtexte.Name(t.Ausgang))), ("zahl", t.Tote.Count)), t.Ausgang == Tourausgang.Oben && t.Tote.Count == 0 ? "ok" : "achtung") { Vorn = F.MonatJahr(t.Tag.Month, t.Tag.Year), Unten = RouteIn(t.Route), Klick = Hin(i, t.Oben.Concat(t.Dabei).ToArray()) });
        else foreach (var m in K.Ruhm.NewsUeber(Ziel).Reverse().Take(Hoechstens)) z.Add(new Blattzeile(Satz(m.Text), "") { Vorn = F.TagMonatJahr(m.Tag) });
        return new Block("geschichte", T("karriere_berg.blatt_" + _blatt), "links", false, z.Count > 0 ? z : new List<Blattzeile> { new(T("karriere_berg.nichts_" + _blatt), "") });
    }

    private Block Routen(Berginfo b, Fernroute[] routen, string route)
    {
        var z = routen.Select(r => { var g = K.SpielerLebt ? K.Planung.WieGross(Ich, Ziel, r.Id).Groesse : Zielgroesse.Normal; string id = r.Id; return new Blattzeile(Routenname(Ziel, id), K.SpielerLebt ? T("karriere_berg.groesse_" + g.ToString().ToLowerInvariant()) : "", g is Zielgroesse.Locker or Zielgroesse.Normal ? "gruen" : "leer") { Unten = r.Jahr > 0 ? J(r.Jahr) : "", Klick = Zeigt("route_" + id, "", () => _route = id, id == route) }; }).ToArray(); var k = new List<Knopf>();
        if (K.SpielerLebt) { string nein = Daheim ? "" : T("karriere_berg.erst_daheim"); k.Add(new Knopf("planen", T("karriere_berg.planen"), () => { A.Plan = new Tourplan(); A.Plan.Nimm(K, Ziel, route); return Karriereseitennamen.Tour; }, nein, true)); k.Add(new Knopf("in_3d", T("karriere_tour.in_3d"), () => (Kern.Werte as Spiel.Spielwerte)?.KarriereAnsehen(Ziel, route, null, Name, x => { if (x is var (_, r, _) && r.Length > 0) _route = r; }), Ohne3D(Ziel))); bool gemerkt = K.Planung.Merkliste(Ich).Any(m => m.Ziel == Ziel && m.Route == route); if (route.Length > 0) k.Add(Tut("merken", T(gemerkt ? "karriere_berg.vergessen" : "karriere_berg.merken"), () => K.Planung.MerkeLinie(Ich, Ziel, route, gemerkt))); if (K.Expeditionen.Genehmigung(Ich, Ziel, K.Heute.AddYears(1), 2).Stand != Genehmigungsstand.Unnoetig) k.Add(Zu("genehmigung", T("karriere_genehmigung.titel"), Karriereseitennamen.Genehmigung)); }
        return new Block("routen", T("karriere_berg.routen"), "rechts", false, z.Length > 0 ? z : new[] { new Blattzeile(T("karriere_berg.keine_route"), "") }, k.ToArray()) { Neben = T("karriere_berg.bisher", ("zahl", routen.Length)) };
    }
    private Block Offen(string route, IReadOnlyList<Chronikart> offen) => new("offen", T("karriere_berg.offen"), "rechts", false, offen.Take(8).Select(a => new Blattzeile(Kern.Texte.Hole(Ruhmtexte.Name(a)), "")).ToArray()) { Neben = route.Length > 0 ? RouteIn(route) : "" };
}
