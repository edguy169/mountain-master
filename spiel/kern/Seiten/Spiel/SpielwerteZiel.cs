using System.Text.Json.Nodes;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Linien;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Seiten.Spiel;

// Wo und wann (P323), dazu alles, was die 3D-Ansicht vor der Tour wissen muss
public sealed partial class Spielwerte
{
    private Reisegebiet Gebiet => InKarriere ? Karrieregebiet() : _ziele!.Gebiete.FirstOrDefault(g => g.Karte == _z.Gebiet) ?? throw new FormatException("gebiet");
    private Reiseberg Berg => Gebiet.Berge.FirstOrDefault(b => b.Id == _z.Berg) ?? throw new FormatException("berg");
    private IReadOnlyList<Route> Routen(Reiseberg b) => InKarriere ? Weltrouten(b) : Kinderwahl is { } wahl ? Reiseziele.Bekannte(b, _z.Jahr).Where(r => wahl.Contains(r.Id)).ToArray() : Eigen ? Umkreis.ContainsKey(b.Id) ? Reiseziele.Bekannte(b, _z.Jahr).Where(GabEs).ToArray() : Array.Empty<Route>() : Reiseziele.Bekannte(b, _z.Jahr);
    /// <summary>Die gewählte Route der Karte, null wenn man eine eigene Linie geht.</summary>
    private Route? Zielroute => _z.Linien.Gewaehlt is { Eigene: true } ? null : Berg.Routen.FirstOrDefault(r => r.Id == (_z.Linien.Gewaehlt?.Route ?? _z.Route));
    public Linienvorrat Linien => _z.Linien;

    private string Gebietsname(Reisegebiet g) => _kern.Texte.Gibt(g.Name) ? T(g.Name) : g.Kartenname;
    private string Bergname(Reiseberg b) => _z.Kinderberg.Length > 0 && b.Id == _z.Berg ? _kern.Bergnamen.Ort(_z.Gebiet, _z.Kinderberg, Englisch) : _kern.Bergnamen.Ort(_z.Gebiet, b.Name, Englisch);
    public string? Routenname(string id, string karte = "") => _kern.Gelaende?.Route(id) is { NurHier: true } hier ? hier.Name : _ziele?.Gebiete.OrderBy(g => g.Karte == (karte.Length > 0 ? karte : _z.Gebiet) ? 0 : 1).SelectMany(g => g.Berge.SelectMany(b => b.Routen).Select(r => (g.Karte, r))).FirstOrDefault(x => x.r.Id == id) is { r: { } r } x ? OhneArtikel(_kern.Bergnamen.Route(x.Karte, r, Englisch)) : null;
    /// <summary>Im Satz heißt es „the South Col Route“, als Titel nur „South Col Route“.</summary>
    private static string OhneArtikel(string n) => n.StartsWith("the ", StringComparison.Ordinal) ? char.ToUpperInvariant(n[4]) + n[5..] : n;
    private string Linienname(Planlinie p) => Uebungstour && p.Eigene && p.Umgeht.Length == 0 && p.GleichWie.Length == 0 ? T("szene.uebungsweg", ("ziel", Uebungsziel)) : p.Umgeht.Length > 0 ? _z.Frei && (_t.Laeuft || _t.Bericht is not null) ? T("seite.route_frei_name", ("route", Routenname(p.Umgeht) ?? p.Name)) : Routenname(p.Umgeht) ?? p.Name : p.Eigene ? p.GleichWie.Length > 0 && Routenname(p.GleichWie) is { } gleich ? gleich : p.Name.Length > 0 ? p.Name : T("seite.feld_linie", ("hoehe", Fmt.Meter(p.Hoehenmeter))) : Routenname(p.Route) ?? p.Name;
    private string Zielname => OhneRoute ? T("seite.route_erst_ansehen") : _z.Linien.Gewaehlt is { } l ? Linienname(l) : Zielroute is { } r ? Routenname(r.Id)! : "";
    /// <summary>Welche Wand oder Linie geplant ist, für den Titel über Bild und Bericht.</summary>
    private string Titel => OhneRoute ? Bergname(Berg) : T("seite.spiel_berg_route", ("berg", Bergname(Berg)), ("route", Zielname));

    // ---- Stil (sechs Arten, P29, P126) ----------------------------------------------------------------------------------------

    // Drei Fragen (SPIELTEST-2, Punkt 39): wie (Stil), mit wem (Solo) und mit Seil oder Free solo. Gerechnet wird weiter mit den sechs Arten
    private static readonly Expeditionsart[] Weisen = { Expeditionsart.Alpinstil, Expeditionsart.Selbststaendig, Expeditionsart.Unterstuetzt, Expeditionsart.Belagerung };
    private static Expeditionsart Weise(Expeditionsart a) => a is Expeditionsart.Allein or Expeditionsart.AlleinOhneSeil ? Expeditionsart.Alpinstil : a;
    /// <summary>Am Berg heißt es Alpinstil, in der Wand „in einem Zug“. Die Wand ist dieselbe wie beim Bild der Wand.</summary>
    private string Weisenname(Expeditionsart a) => T(Weise(a) switch
    {
        Expeditionsart.Alpinstil => Wandziel ? "seite.spiel_stil_zug" : "seite.spiel_stil_alpin", Expeditionsart.Selbststaendig => "seite.spiel_stil_selbst", Expeditionsart.Unterstuetzt => "seite.spiel_stil_unterstuetzt", _ => "seite.spiel_stil_belagerung",
    });
    private bool Wandziel => _kern.Gelaende is { } g && g.Ordner == _z.Gebiet && !_z.ErstAnsehen && Wand().Wand;
    /// <summary>Stil, dahinter Free solo oder Solo, wenn nur einer geht.</summary>
    private string Stilzeile => Weisenname(_z.Stil) + (_z.Stil == Expeditionsart.AlleinOhneSeil ? ", " + T("seite.ziel_freisolo") : _t.Leute.Count == 1 ? ", " + T("seite.ziel_wer_solo") : "");
    private string Weisensatz => T(Weise(_z.Stil) switch
    {
        Expeditionsart.Alpinstil => Wandziel ? "seite.stil_satz_zug" : "seite.stil_satz_alpin", Expeditionsart.Selbststaendig => "seite.stil_satz_selbst", Expeditionsart.Unterstuetzt => "seite.stil_satz_unterstuetzt", _ => "seite.stil_satz_belagerung",
    });
    /// <summary>Mit Hochträgern geht es nur, wo es welche gibt (P165).</summary>
    private bool GibtHochtraeger(string berg) => Weltjahr.Hochtraegerregion(berg, _kern.Hochtraegerregeln.LandAm(berg)) is not null;
    private Expeditionsart[] MoeglicheStile => Weisen.Where(a => a is not (Expeditionsart.Unterstuetzt or Expeditionsart.Belagerung) || GibtHochtraeger(_z.Berg)).ToArray();
    private bool Allein => _z.Stil is Expeditionsart.Allein or Expeditionsart.AlleinOhneSeil;
    private bool MitLagern => _z.Stil is Expeditionsart.Selbststaendig or Expeditionsart.Unterstuetzt or Expeditionsart.Belagerung;
    private bool MitTraegern => _z.Stil is Expeditionsart.Unterstuetzt or Expeditionsart.Belagerung || _z.Stil == Expeditionsart.Alpinstil && GibtHochtraeger(_z.Berg);
    private static readonly string[] Worumnamen = { "seite.worum_gipfel", "seite.worum_route", "seite.worum_beides", "seite.worum_egal" };
    /// <summary>Gipfel und Route haben je ein eigenes Gewicht (P183). Am Berg zählt das höhere (P170), ob man die Route wechselt, hängt am Abstand der beiden.</summary>
    private (Kern.Entscheiden.Zielgewicht Gipfel, Kern.Entscheiden.Zielgewicht Route) Gewichte => _z.Worum switch
    {
        0 => (Kern.Entscheiden.Zielgewicht.Gross, Kern.Entscheiden.Zielgewicht.Training),
        1 => (Kern.Entscheiden.Zielgewicht.Normal, Kern.Entscheiden.Zielgewicht.Gross),
        2 => (Kern.Entscheiden.Zielgewicht.Gross, Kern.Entscheiden.Zielgewicht.Gross),
        _ => (Kern.Entscheiden.Zielgewicht.Normal, Kern.Entscheiden.Zielgewicht.Training)
    };
    private Kern.Entscheiden.Zielgewicht Wichtigkeit => (Kern.Entscheiden.Zielgewicht)Math.Max((int)Gewichte.Gipfel, (int)Gewichte.Route);
    private bool MitFlaschen => Berg.Hoehe > _kern.Basislagerregeln.FlascheAb;
    private static (int Von, int Bis) Traeger(Expeditionsart a) => a == Expeditionsart.Unterstuetzt ? (1, 12) : a == Expeditionsart.Belagerung ? (13, 40) : a == Expeditionsart.Alpinstil ? (0, 2) : (0, 0);

    private void SetzeStil(Expeditionsart a)
    {
        // Blättern ändert nichts, was man vorher gewählt hat: Jeder Stil merkt sich seine Hochträger, „frei“ kommt wieder, und wer bei Solo nicht mitkäme, wartet (FIX-13, Fund 43)
        var (bisher, war) = (_z.Stil, MitTraegern); if (war && _z.Hochtraeger > 0) _z.HochtraegerJe[bisher] = _z.Hochtraeger; _z.Stil = a; var (von, bis) = Traeger(a);
        _z.Hochtraeger = bis == 0 ? 0 : Math.Clamp(_z.HochtraegerJe.GetValueOrDefault(a, a == Expeditionsart.Unterstuetzt ? 4 : a == Expeditionsart.Alpinstil ? 0 : 20), von, bis);
        if (a == Expeditionsart.AlleinOhneSeil) { if (bisher != a) _z.FreiVorher = _z.Frei; _z.Frei = true; } else if (bisher == Expeditionsart.AlleinOhneSeil) _z.Frei = _z.FreiVorher;                      // ohne Seil heißt immer frei (P126)
        if (_z.Teams.Count == 0) return; var ich = _z.Teams[0]; if (Allein) { ich.Geparkt.AddRange(ich.Leute.Skip(1)); ich.Leute.RemoveRange(Math.Min(1, ich.Leute.Count), Math.Max(0, ich.Leute.Count - 1)); } else { ich.Leute.AddRange(ich.Geparkt); ich.Geparkt.Clear(); }          // allein heißt nur man selbst
    }
    /// <summary>Jetzt steht fest, dass er allein geht. Wer wartete, ist nicht mehr dabei.</summary>
    private void SchickeGeparkteHeim() { foreach (var t in _z.Teams) { foreach (int n in t.Geparkt) { _z.Woher.Remove(n); if (_kern.Kartei.Finde(n) is { } k) _kern.Kartei.Entferne(k); } t.Geparkt.Clear(); } }

    // ---- Wählen -------------------------------------------------------------------------------------------------------------------

    private void NimmBerg(Reiseberg b)
    {
        MerkeBerg(); var routen = Routen(b); var war = _z.JeBerg.GetValueOrDefault(b.Id); if (war is not null && routen.All(r => r.Id != war.Route)) war = null;
        _z.Berg = b.Id; _z.BergOffen = false; _z.Anweg = 0; _z.ErstAnsehen = war?.ErstAnsehen ?? false; _z.Linien.Gewaehlt = war?.Linie; _z.Abstieg = war?.Abstieg ?? ""; _z.Route = war?.Route ?? (routen.FirstOrDefault(r => r.Wichtig == "A") ?? routen[0]).Id;
        var stil = _z.Stilwunsch ?? _z.Stil; if (MoeglicheStile.Contains(Weise(stil))) { _z.Stilwunsch = null; if (stil != _z.Stil) SetzeStil(stil); } else { _z.Stilwunsch = stil; SetzeStil(Expeditionsart.Alpinstil); }
    }
    /// <summary>Was an diesem Berg eingestellt ist. Eine Route, die nur wegen des Jahres einspringt, zählt nicht.</summary>
    private void MerkeBerg() { if (_z.Berg.Length > 0 && !_z.BergOffen && _z.Bergwunsch.Length == 0) _z.JeBerg[_z.Berg] = new() { Route = _z.Route, Linie = _z.Linien.Gewaehlt, ErstAnsehen = _z.ErstAnsehen, Abstieg = _z.Abstieg }; }
    /// <summary>Gegenden, in denen man in diesem Jahr eine Route kennt.</summary>
    private IReadOnlyList<Reisegebiet> Gebiete => _ziele!.Gebiete.Where(g => g.Ab <= _z.Jahr && (Kinderwahl is null && !Eigen || Berge(g).Count > 0)).ToArray();
    private void NimmGebiet(Reisegebiet g, int? jahr = null, string? berg = null)
    {
        MerkeBerg(); _z.Bergwunsch = _z.Routenwunsch = ""; if (jahr is { } j) { _z.Gebiet = g.Karte; _z.Berg = ""; _z.Linien.Gewaehlt = null; SetzeJahr(j); } _z.Gebiet = g.Karte; var berge = Berge(g); NimmBerg(berge.FirstOrDefault(b => b.Id == berg) ?? berge[0]);
        foreach (var t in _z.Teams.Skip(1)) (t.Berg, t.Route) = (_z.Berg, _z.Route);
    }
    /// <summary>Berge, auf die man in diesem Jahr eine Route kennt.</summary>
    private IReadOnlyList<Reiseberg> Berge(Reisegebiet g) => g.Berge.Where(b => Routen(b).Count > 0).ToArray();

    private void SetzeJahr(int jahr)
    {
        if (jahr == _z.Jahr) return; if (_z.Bergwunsch.Length == 0 && _z.Berg.Length > 0 && !_z.BergOffen) { MerkeBerg(); (_z.Bergwunsch, _z.Routenwunsch) = (_z.Berg, _z.Route); } VerschiebeAlter(jahr); if (_z.Bergwunsch.Length > 0 && Berge(Gebiet).FirstOrDefault(b => b.Id == _z.Bergwunsch) is { } w && Routen(w).Any(x => x.Id == _z.Routenwunsch)) { NimmBerg(w); _z.Bergwunsch = _z.Routenwunsch = ""; }
        if (!Berge(Gebiet).Any(b => b.Id == _z.Berg)) { NimmBerg(Berge(Gebiet)[0]); }
        var r = Routen(Berg); if (_z.Linien.Gewaehlt is { Eigene: false }) _z.Linien.Gewaehlt = null; if (r.All(x => x.Id != _z.Route)) _z.Route = (r.FirstOrDefault(x => x.Wichtig == "A") ?? r[0]).Id;      // die Route bleibt, wenn es sie in diesem Jahr schon gibt
        foreach (var t in _z.Teams.Skip(1)) PasseZielAn(t);
    }
    /// <summary>Alle bleiben so alt, wie sie gewählt sind. Frisuren gibt es je Jahrzehnt andere (P325).</summary>
    private void VerschiebeAlter(int jahr)
    {
        int um = jahr - _z.Jahr; if (um == 0) return; _z.Jahr = jahr;
        foreach (var k in _z.Teams.SelectMany(t => t.Leute.Concat(t.Geparkt)).Select(K)) { k.Geburtstag = k.Geburtstag.AddYears(um); k.Entstanden = jahr; if (k.Wahl is { } w && _kern.Anlage.Frisuren(k.Frau, jahr) is var f && !f.Contains(w.Frisur)) k.Wahl = w with { Frisur = f[0] }; }
    }
    private void PasseZielAn(TeamStand t) { var b = Berge(Gebiet).FirstOrDefault(x => x.Id == t.Berg) ?? Berg; if (t.Berg != b.Id) (t.Berg, t.Route) = (b.Id, ""); if (Routen(b) is var r && r.All(x => x.Id != t.Route)) t.Route = r[0].Id; }

    /// <summary>Wie schwer die gewählte Route an ihrer schwersten Stelle ist (FIX-13, Fund 77). Ohne Kletterstelle steht da, dass man geht.</summary>
    private string Schwerste(Reiseberg b)
    {
        int s = Gewaehlte is { Eigene: false } && Zielroute is { } r ? Anspruch.Aus(r, b.Hoehe, _z.Frei).Schwerste : Gewaehlte is { Eigene: true, Felder.Length: > 0 } l && _kern.Gelaende is { } g && g.Ordner == _z.Gebiet ? l.Felder.Where(f => g.Art[f] == Gelaende.Klettern).Select(f => (int)Math.Max(g.Fels[f], g.Eis[f])).DefaultIfEmpty(0).Max() : -1;
        return s < 0 ? "" : s == 0 ? T("seite.feld_gehen") : Fmt.Zahl(s);
    }
    /// <summary>Ob der Gipfeltag als Winter zählt (FIX-13, Fund 127). Im Sommer steht nichts da, außer bei Expeditionen, die lange dauern.</summary>
    private string Winterwort(Reiseberg b)
    {
        if (_kern.Wertregeln.Winterzeit(Anfang, b.Breite) is not { } w || !MitLagern && w.Von > new DateOnly(Anfang.Year, Anfang.Month, 1).AddMonths(1).AddDays(-1)) return "";
        return w.Von <= Anfang ? T("seite.ziel_winter_bis", ("tag", Fmt.TagMonat(w.Bis))) : T("seite.ziel_winter_ab", ("tag", Fmt.TagMonat(w.Von)));
    }

    public JsonObject Ziel()
    {
        Sicher(); VergissFreieLinie(); if (Kinderplanung) return Kinderziel(); if (Eigen) return Eigenziel(); if (IstAbenteuer) return Abenteuerauswahlseite(); var g = Gebiet; var b = Berg; var berge = Berge(g); var l = new List<JsonNode?>
        {
            Zeile("art", "seite.ziel_art", T("seite.ziel_art_klettern"), Abenteuerziele.Length + 1), Zeile("gebiet", "seite.ziel_gebiet", Gebietsname(g), Gebiete.Count), Bergauswahl(b, berge), Jahreszeile(g.Ab), Monatszeile(),
            _z.BergOffen ? Ausgangszeile() : Routenzeile(true), Zeile("stil", "seite.ziel_stil", Weisenname(_z.Stil)),
        };
        if (!_z.BergOffen && !OhneRoute && Zielroute is { } erste && Erstbegehung(erste, _z.Jahr) is { Length: > 0 } wann) l.Insert(6, Zeile("", "seite.ziel_erstbegehung", wann, 0));
        if (!_z.BergOffen && !OhneRoute && Schwerste(b) is { Length: > 0 } schwer) l.Insert(6, Zeile("", "seite.route_schwerste", schwer, 0)); if (Winterwort(b) is { Length: > 0 } winter) l.Insert(5, Zeile("", "seite.ziel_winter", winter, 0));
        l.Add(Zeile("", "seite.ziel_stil_was", Weisensatz, 0));
        if (Weise(_z.Stil) == Expeditionsart.Alpinstil) l.Add(Zeile("solo", "seite.ziel_wer", T(Allein ? "seite.ziel_wer_solo" : "seite.ziel_wer_team")));
        if (Allein) l.Add(Zeile("freisolo", "seite.ziel_freisolo", JaNein(_z.Stil == Expeditionsart.AlleinOhneSeil)));
        if (KannAufZeit && !OhneRoute && !_z.BergOffen) { l.Add(Zeile("zeit", "seite.zeit_zeile", JaNein(_z.AufZeit))); if (_z.AufZeit) l.Add(Zeile("", "seite.zeit_bestzeile", Bestwort, 0)); }
        if (MitTraegern) { l.Add(Zeile("traeger", "seite.ziel_traeger", _z.Hochtraeger.ToString())); }
        if (MitFlaschen) { l.Add(Zeile("flaschen", "seite.ziel_flaschen", JaNein(_z.Flaschen))); if (_z.Flaschen) l.Add(Zeile("", "seite.ziel_stil_was", T("seite.ziel_flaschen_satz"), 0)); }
        if (!MitLagern) l.Add(Zeile("los", "seite.ziel_los", Loswort(_z.Losgehzeit), Loszeiten.Select(Loswort), Array.IndexOf(Loszeiten, _z.Losgehzeit)));
        if (!MitLagern) l.Add(Zeile("umkehr", "seite.ziel_umkehr", Umkehrwort(_z.Umkehrstunde), Loszeiten.Select(Umkehrwort), Array.IndexOf(Loszeiten, _z.Umkehrstunde)));
        if (!MitLagern) { l.Add(Zeile("funk", "seite.plan_funk", JaNein(_z.Funk))); l.Add(Zeile("radio", "seite.plan_bericht", JaNein(_z.Radio))); l.Add(Zeile("bescheid", "seite.ziel_bescheid", JaNein(_z.Bescheid))); }
        if (!_z.BergOffen && Abstiegsrouten(b) is { Count: > 0 } wege) l.Add(Zeile("abstieg", "seite.ziel_abstieg", wege.FirstOrDefault(r => r.Id == _z.Abstieg)?.Name ?? T("seite.abstieg_selbst"), wege.Select(r => r.Name).Prepend(T("seite.abstieg_selbst")), wege.ToList().FindIndex(r => r.Id == _z.Abstieg) + 1));
        l.Add(Zeile("worum", "seite.ziel_worum", T(Worumnamen[_z.Worum])));
        // ANNAHME: ab der Höhe, bis zu der man sich oben erholt, sagt die Figur, was ohne Lager fehlt
        if (!MitLagern && b.Hoehe > _kern.Basislagerregeln.ErholungBis) l.Add(Zeile("", "seite.ziel_figur", T("seite.ziel_figur_hoehe"), 0));
        if (_z.Stil != Expeditionsart.AlleinOhneSeil) l.Add(Zeile("frei", "seite.ziel_frei", JaNein(_z.Frei)));
        l.Add(Zeile("tod", "seite.ziel_tod", T(_z.EndgueltigerTod ? "seite.spiel_tod_endgueltig" : "seite.spiel_tod_frei")));
        return new JsonObject { ["zeilen"] = Liste(l), ["titel"] = _z.BergOffen ? Gebietsname(g) : Titel, ["zeit"] = Fmt.MonatJahr(_z.Monat, _z.Jahr), ["bild"] = _z.BergOffen ? Berge(Gebiet).OrderByDescending(x => x.Hoehe).Select(x => Bilder.GetValueOrDefault(x.Id, "")).FirstOrDefault(x => x.Length > 0) ?? "" : Bilder.GetValueOrDefault(b.Id, ""), ["profil"] = _z.BergOffen ? new JsonArray() : Profil(Zielroute ?? Routen(b)[0]), ["karte"] = true, ["abenteuer"] = false, ["relief"] = new JsonObject(), ["hinweis"] = _z.BergOffen || OhneRoute || _z.Linien.Gewaehlt is not null || Zielroute is not { } zr ? "" : Freihinweis(zr.Id) };
    }
    /// <summary>Alle Gegenden und Berge auf einem Blatt, nach Teilen der Welt. Wo man in diesem Jahr noch keine Route kennt, steht das Jahr dabei, ab dem es eine gibt.</summary>
    public JsonObject Gegend()
    {
        Sicher(); if (IstAbenteuer) return Abenteuerblatt(); string Region(string r) => r.Length > 0 ? r : _ziele!.Regionen[^1];      // eine neue Karte, die noch in keinem Teil der Welt steht, ist trotzdem zu finden
        return new JsonObject
        {
            ["titel"] = T("seite.gegend_titel"), ["suche"] = T("seite.gegend_suche"), ["gewaehlt"] = _z.Gebiet, ["region"] = Region(Gebiet.Region), ["regionen"] = Liste(_ziele!.Regionen.Where(r => _ziele.Gebiete.Any(g => Region(g.Region) == r)).Select(r => (JsonNode?)new JsonObject { ["id"] = r, ["name"] = T("gegenden.region_" + r) })),
            ["gegenden"] = Liste(_ziele.Gebiete.Select(g => (g, Name: Gebietsname(g))).Select(x => (JsonNode?)new JsonObject
            {
                ["id"] = x.g.Karte, ["name"] = x.Name, ["region"] = Region(x.g.Region), ["ab"] = x.g.Ab <= _z.Jahr ? "" : T("seite.gegend_ab", ("jahr", x.g.Ab.ToString())),
                ["berge"] = Liste(x.g.Berge.Where(b => Reiseziele.Bekannte(b, Math.Max(_z.Jahr, x.g.Ab)).Count > 0).Select(b => (JsonNode?)new JsonObject { ["id"] = b.Id, ["name"] = _kern.Bergnamen.Ort(x.g.Karte, b.Name, Englisch) })),
            })),
        };
    }
    /// <summary>Eine Gegend vom Blatt. Kennt man dort in diesem Jahr noch nichts, springt das Jahr dahin, wo es losgeht.</summary>
    public void GegendNehmen(string karte, string berg)
    {
        Sicher(); if (IstAbenteuer) { if (!_t.Laeuft && Abenteuerziele.FirstOrDefault(x => x.Ziel == karte) is { } ab) NimmAbenteuer(ab); return; } if (_t.Laeuft || _ziele!.Gebiete.FirstOrDefault(g => g.Karte == karte) is not { } g) return; NimmGebiet(g, g.Ab > _z.Jahr ? g.Ab : null, berg);
    }
    private string JaNein(bool ja) => T(ja ? "seite.spiel_ja" : "seite.spiel_nein");

    /// <summary>Fotos gibt es nicht von jedem Berg. Sonst steht der Umriss der Route da.</summary>
    private static readonly Dictionary<string, string> Bilder = new(StringComparer.Ordinal)
    {
        ["OBJ_NORTH_AMERICA_WESTERN_CORDILLERA_SIERRA_NEVADA_EL_CAPITAN"] = "elcap.jpg", ["OBJ_NORTH_AMERICA_WESTERN_CORDILLERA_SIERRA_NEVADA_HALF_DOME"] = "half_dome.jpg", ["OBJ_ALPS_BERNESE_ALPS_EIGER"] = "eiger.jpg",
        ["OBJ_ALPS_BERNESE_ALPS_MONCH"] = "moench.jpg", ["OBJ_ALPS_BERNESE_ALPS_JUNGFRAU"] = "jungfrau.jpg", ["OBJ_HIMALAYA_KHUMBU_MAHALANGUR_HIMAL_MOUNT_EVEREST"] = "everest.jpg",
    };
    private static JsonArray Profil(Route r) => Liste(Reiseziele.Profil(r).Select(p => (JsonNode?)new JsonArray(Math.Round(p.X, 4), Math.Round(p.Y, 4))));

    public void ZielAendern(string zeile, int richtung)
    {
        Sicher(); if (_t.Laeuft || EigenAendern(zeile, richtung)) return; if (zeile == "art") { WechsleArt(); return; } if (IstAbenteuer) { AbenteuerAendern(zeile, richtung); return; }
        if (zeile is "gebiet" or "berg" or "ausgang" or "route") _z.Bergwunsch = _z.Routenwunsch = ""; else if (zeile is "stil" or "solo" or "freisolo") _z.Stilwunsch = null;
        switch (zeile)
        {
            case "gebiet": NimmGebiet(Naechstes(Gebiete, Gebiet, richtung)); break;
            case "berg": AendereBerg(richtung); break;
            case "ausgang": AendereAusgang(richtung); break;
            case "jahr": SetzeJahr(Gebiet.Ab + Kreis(_z.Jahr - Gebiet.Ab, richtung, Weltjahr.Letztes - Gebiet.Ab + 1)); break;
            case "monat": _z.Monat = 1 + Kreis(_z.Monat - 1, richtung, 12); break;
            case "route": if (!_z.BergOffen) NaechsteRoute(richtung); break;
            case "stil":
                // Wer allein gehen wollte und sich nur die anderen Stile ansieht, geht danach wieder allein (FIX-14, Punkt 94)
                var (stil, vorher) = (Naechstes(MoeglicheStile, Weise(_z.Stil), richtung), _z.Stil); if (Weise(vorher) == Expeditionsart.Alpinstil && stil != Expeditionsart.Alpinstil) _z.AlpinWar = vorher;
                SetzeStil(stil == Expeditionsart.Alpinstil && Weise(vorher) != Expeditionsart.Alpinstil ? _z.AlpinWar : stil == Expeditionsart.Alpinstil ? vorher : stil); break;
            case "solo": if (Weise(_z.Stil) == Expeditionsart.Alpinstil) SetzeStil(Allein ? Expeditionsart.Alpinstil : Expeditionsart.Allein); break;
            case "freisolo": if (Allein) SetzeStil(_z.Stil == Expeditionsart.Allein ? Expeditionsart.AlleinOhneSeil : Expeditionsart.Allein); break;
            case "traeger": if (MitTraegern) { var (von, bis) = Traeger(_z.Stil); _z.Hochtraeger = von + Kreis(_z.Hochtraeger - von, richtung, bis - von + 1); _z.HochtraegerJe[_z.Stil] = _z.Hochtraeger; } break;
            case "flaschen": if (MitFlaschen) _z.Flaschen = !_z.Flaschen; break;
            case "zeit": if (KannAufZeit) _z.AufZeit = !_z.AufZeit; break;
            case "los": if (!MitLagern) _z.Losgehzeit = Naechstes(Loszeiten, _z.Losgehzeit, richtung); break;
            case "umkehr": if (!MitLagern) _z.Umkehrstunde = Naechstes(Loszeiten, _z.Umkehrstunde, richtung); break;
            case "funk": _z.Funk = !_z.Funk; break;
            case "radio": _z.Radio = !_z.Radio; break;
            case "bescheid": _z.Bescheid = !_z.Bescheid; break;
            case "abstieg": var ids = Abstiegsrouten(Berg).Select(r => r.Id).Prepend("").ToList(); _z.Abstieg = ids[Kreis(Math.Max(0, ids.IndexOf(_z.Abstieg)), richtung, ids.Count)]; break;
            case "worum": _z.Worum = Kreis(_z.Worum, richtung, Worumnamen.Length); break;
            case "frei": if (_z.Stil != Expeditionsart.AlleinOhneSeil) _z.Frei = !_z.Frei; break;
            case "tod": _z.EndgueltigerTod = !_z.EndgueltigerTod; break;
        }
    }

    /// <summary>Wann sie am ersten Tag losgehen: wann die Figur es für richtig hält, oder zu einer vollen Stunde (Auftrag FIX-13, Entscheidung zum Alleingang).</summary>
    private static readonly int?[] Loszeiten = Enumerable.Range(0, 24).Select(h => (int?)h).Prepend(null).ToArray();
    private string Umkehrwort(int? h) => h is { } x ? Fmt.Uhr(x) : T("seite.ziel_umkehr_selbst");
    private string Loswort(int? h) => h is { } x ? Fmt.Uhr(x) : T("seite.ziel_los_selbst");
    // ---- Wer die Route zuerst gemacht hat (FIX-15, F11) ----
    /// <summary>Jahr und Namen, leer wenn man es nicht weiß, wenn es nur ein Versuch war oder noch nicht passiert ist. Zusätze in Klammern fallen weg.</summary>
    public string Erstbegehung(Route r, int jahr)
    {
        if (r.Versuch || r.Jahr is not int j || j > jahr || r.Erstbegeher is not { Length: > 0 } wer) return "";
        wer = System.Text.RegularExpressions.Regex.Replace(wer, @"\s*\([^()]*\)", "").Trim(); if (Englisch) wer = wer.Replace(" mit den Führern ", " with guides ").Replace(" mit dem Führer ", " with guide ").Replace(" mit ", " with ").Replace(" und ", " and ");
        return j.ToString(System.Globalization.CultureInfo.InvariantCulture) + ", " + wer;
    }
    private JsonObject Routenzeile(bool mitErst)
    {
        var r = Routen(Berg); var alle = r.Select(x => Routenname(x.Id)!).ToList(); if (mitErst) alle.Add(T("seite.route_erst_ansehen")); bool eigen = _z.Linien.Gewaehlt is not null; if (eigen) alle.Add(Zielname);
        return Zeile("route", "seite.ziel_route", Zielname, alle, eigen ? alle.Count - 1 : OhneRoute ? r.Count : r.ToList().FindIndex(x => x.Id == Zielroute?.Id));
    }
    /// <summary>Hinter der letzten Route kommt „erst ansehen“, danach wieder die erste.</summary>
    private void NaechsteRoute(int richtung)
    {
        var r = Routen(Berg); if (richtung >= SeitenHilfe.Stelle)
        {
            int nr = richtung - SeitenHilfe.Stelle; if (nr > r.Count) return; _z.ErstAnsehen = nr == r.Count; _z.Linien.Gewaehlt = null; if (nr < r.Count) _z.Route = r[nr].Id; return;      // hinter „erst ansehen“ steht die eigene Linie, die gilt schon
        }
        if (_z.ErstAnsehen) { _z.ErstAnsehen = false; _z.Linien.Gewaehlt = null; _z.Route = r[richtung > 0 ? 0 : r.Count - 1].Id; return; } if (_z.Linien.Gewaehlt is not null) { _z.Linien.Gewaehlt = null; return; }
        int i = r.ToList().FindIndex(x => x.Id == Zielroute!.Id); if (richtung > 0 ? i == r.Count - 1 : i == 0) _z.ErstAnsehen = true; else _z.Route = r[i + Math.Sign(richtung)].Id;
    }

    public void ZielWuerfeln()
    {
        Sicher(); if (_t.Laeuft) return; if (IstAbenteuer) { AbenteuerWuerfeln(); return; } int jahr = (int)W.RandInt(Weltjahr.Erstes, Weltjahr.Letztes); NimmGebiet(W.Choice(_ziele!.Gebiete.Where(g => g.Ab <= jahr).ToList()), jahr); _z.Monat = (int)W.RandInt(1, 12); NimmBerg(W.Choice(Berge(Gebiet).ToList())); _z.Route = W.Choice(Routen(Berg).ToList()).Id; _z.Linien.Gewaehlt = null; _z.ErstAnsehen = false;
    }

    // ---- Für die 3D-Ansicht -------------------------------------------------------------------------------------------------------

    /// <summary>Geht es an Haken? Vor dem Packen gilt, was gewählt ist, danach, was wirklich im Rucksack steckt. Was am Ausgangspunkt bleibt, zählt nicht mit.</summary>
    private bool MitHaken => !_z.Frei && (_z.Packliste is not { } p || _z.GepacktFuer != Packschluessel || p.SkipLast(1).Any(s => s.Any(t => t.Teil == Bewegung.Teil.Trittleitern)));
    private Plankopf Plankopf(Kletterer k) => MountainMaster.Kern.Linien.Plankopf.Von(k, _kern.Eigenschaften, _kern.Koerperregeln, Anfang, MitHaken);

    public Bergfrage? Berg3D
    {
        get
        {
            if (!Bereit || IstAbenteuer || _z.Teams.Count == 0 || _z.Teams[0].Leute.Count == 0) return null; int ich = _t.Laeuft || _t.Bericht is not null ? _t.Ich : _z.Teams[0].Leute[0];
            if (_kern.Kartei.Finde(ich) is not { } k) return null; return new Bergfrage(_z.Gebiet, _z.Berg, Bergname(Berg), _z.Jahr, Heute, ich, Plankopf(k), k.Vorname, _z.Weltsaat, _z.Stil, _z.Frei);
        }
    }
    /// <summary>Betritt die Gegend und baut die Welt, wenn das noch nicht geschehen ist. Nur hier und beim Laden werden dafür Dateien gelesen.</summary>
    private bool Betritt() => Berg3D is { } q && _kern.Ansicht.Oeffne(q);
    /// <summary>Die Gegend und was das Würfeln eines Teams über die Route wissen will, damit der Klick danach sofort antwortet.</summary>
    public void Vorbereiten()
    {
        Sicher(); if (!Betritt() || _t.Laeuft) return; Packe(); if (Zielroute is not { } r || _kern.Gelaende!.Route(r.Id) is not { Felder.Length: > 1 }) return; Teamwahl.Stufen(_kern.Anspruch(r.Id, _z.Frei), 2, null, v => _kern.Passt(r.Id, v, _z.Jahr, _z.Frei));
    }

    /// <summary>Welche Route der Karte gerade geplant ist, leer bei einer eigenen Linie.</summary>
    public string GeplanteRoute => OhneRoute ? "" : _t.Laeuft || _t.Bericht is not null ? Tourlinie?.Route ?? "" : Zielroute?.Id ?? "";

    public void RouteNehmen(Planlinie linie)
    {
        if (_t.Laeuft) { if (KannWechseln) PackeFuer(linie); else PlaneUm(linie); return; } _z.Bergwunsch = _z.Routenwunsch = ""; _z.ErstAnsehen = false; _z.BergOffen = false; _z.Anweg = 0; NimmLinie(linie);      // wer am 3D-Berg eine Linie plant, hat den Berg gewählt
    }
    private void NimmLinie(Planlinie linie)
    {
        bool bekannt = !linie.Eigene && Routen(Berg).Any(r => r.Id == linie.Route); if (bekannt) _z.Route = linie.Route; _z.Linien.Gewaehlt = bekannt ? null : linie;
    }
}
