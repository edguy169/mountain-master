using System.Text.Json.Nodes;
using MountainMaster.Kern.Karriere.Fern;
using MountainMaster.Kern.Karriere.Leute;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Seiten.Spiel;

/// <summary>Was eine eigene Tour der Kindheit gebracht hat. Es wird gerechnet, solange die Tour noch da ist, und kommt in die Geschichte, wenn man den Bericht zumacht.</summary>
public sealed class Eigenergebnis
{
    /// <summary>Je Fähigkeit, Punkte, Schwere und höchstens.</summary>
    public List<double[]> Gelernt { get; set; } = new();
    public double Tage { get; set; } public int Stufe { get; set; } public double Wert { get; set; }
    public bool Oben { get; set; } public bool Tot { get; set; } public bool FreundTot { get; set; } public bool Verletzt { get; set; }
}

// Eigene Touren von 15 bis 17 (WM-KIND, P188): dieselbe Planung und dieselben Regeln wie später, nur im Umkreis, kostenlos und mit einem Mentor, der abrät
public sealed partial class Spielwerte
{
    private bool Eigen => Kind is not null && _z.Eigene;
    private const string MitFreund = "freund", GanzAllein = "allein", OhneSeil = "ohne_seil";
    private const double UmkreisKm = 250, NahKm = 125; private const int TageNah = 2, TageWeit = 1, Ferientage = 14, JahrHoechstensTage = 50;

    private Dictionary<string, double>? _umkreis; private string _umkreisFuer = "";
    /// <summary>Alle Berge, zu denen man mit Rad, Bus oder Trampen kommt, mit dem Weg in Kilometern (P85, P188).</summary>
    private Dictionary<string, double> Umkreis
    {
        get
        {
            string ort = K(Kind!.Spieler).Heimat; if (_umkreisFuer == ort && _umkreis is { } da) return da; var r = Leuteregeln.Von(_kern.Karriereregeln, _kern.Anlage); double mal = r.D.GetProperty("fahrweg_mal").GetDouble(); _umkreisFuer = ort;
            return _umkreis = r.Orte.Lage(ort) is not { } hier ? new() : _kern.Karriereregeln.Berge.Alle.Select(b => (b.Id, Km: Orte.Luftlinie(hier.Breite, hier.Laenge, b.Breite, b.Laenge) * mal)).Where(x => x.Km <= UmkreisKm).ToDictionary(x => x.Id, x => x.Km, StringComparer.Ordinal);
        }
    }
    private int EchtesJahr => _z.Jahr - JahreFrueher;
    /// <summary>Vor 1963 kennt man nur, was es in diesem Jahr schon gab.</summary>
    private bool GabEs(Route r) => r.Jahr is not { } j || j <= EchtesJahr;
    private bool Ferien => _z.Monat is 7 or 8;
    private double WegKm => Umkreis.GetValueOrDefault(_z.Berg, UmkreisKm);
    /// <summary>So viele Tage hat man: am Wochenende einen oder zwei, je nachdem wie weit es ist, in den Sommerferien viel länger.</summary>
    private int Zeittage => Ferien ? Ferientage : WegKm <= NahKm ? TageNah : TageWeit;

    // ---- Planen ----------------------------------------------------------------------------------------------------------------------------------

    /// <summary>Kann man bei dieser Frage der Geschichte auch selbst losgehen?</summary>
    private bool KannEigene(Kindheit k) => k.Jetzt is { } s && s.Kennung.StartsWith("wie_oft", StringComparison.Ordinal) && k.SelbstUnterwegs < JahrHoechstensTage;
    public string EigeneTour()
    {
        if (Kind is not { } k || !KannEigene(k)) return Seitennamen.Kindheit; _kern.RaeumeTourAb(); _t = new Tourstand(); var leute = new List<int> { k.Spieler }; if (k.Freund != 0) leute.Add(k.Freund);
        _z = new Zustand { Weltsaat = Saat(), Jahr = Weltjahr.Erstes, Monat = 7, Kindertour = true, Eigene = true, Mit = k.Freund != 0 ? MitFreund : GanzAllein, EndgueltigerTod = false, Bewaehrt = true, Teams = { new TeamStand { Leute = leute } } };
        if (Gebiete.Count == 0) { EigeneZu(); return Seitennamen.Kindheit; } var nah = Gebiete.OrderBy(g => Berge(g).Min(b => Umkreis[b.Id])).First(); NimmGebiet(nah); SetzeMit(_z.Mit); return Seitennamen.Ziel;
    }
    private void EigeneZu() { _kern.RaeumeTourAb(); _t = new Tourstand(); _z = new Zustand { Weltsaat = Saat(), Jahr = Weltjahr.Erstes, EndgueltigerTod = false, Teams = { new TeamStand { Leute = new List<int> { Kind!.Spieler } } } }; }
    private void SetzeMit(string mit)
    {
        if (Kind!.Freund == 0 && mit == MitFreund) mit = GanzAllein; _z.Mit = mit; _z.Stil = mit switch { GanzAllein => Expeditionsart.Allein, OhneSeil => Expeditionsart.AlleinOhneSeil, _ => Expeditionsart.Alpinstil }; _z.Frei = mit == OhneSeil || _z.Frei;
        _z.Teams[0].Leute = mit == MitFreund ? new List<int> { Kind.Spieler, Kind.Freund } : new List<int> { Kind.Spieler };
    }
    private JsonObject Eigenziel()
    {
        var b = Berg; string[] mit = Kind!.Freund != 0 ? new[] { MitFreund, GanzAllein, OhneSeil } : new[] { GanzAllein, OhneSeil }; var zeilen = new List<JsonNode?>
        {
            Zeile("gebiet", "seite.ziel_gebiet", Gebietsname(Gebiet), Gebiete.Count), Bergzeile(b, Berge(Gebiet)), Routenzeile(false), Monatszeile(),
            Zeile("mit", "karriere_kindheit.eigene_mit", _z.Mit == MitFreund ? K(Kind.Freund).Vorname : T("karriere_kindheit.eigene_" + _z.Mit), mit.Length),
        };
        if (_z.Mit != OhneSeil) zeilen.Add(Zeile("frei", "seite.ziel_frei", JaNein(_z.Frei))); zeilen.Add(Zeile("", "karriere_kindheit.eigene_weg", T(Ferien ? "karriere_kindheit.eigene_ferien" : Zeittage == 1 ? "karriere_kindheit.eigene_ein_tag" : "karriere_kindheit.eigene_zwei_tage", ("km", Fmt.Zahl(Math.Round(WegKm / 10) * 10))), 0));
        return new JsonObject { ["zeilen"] = Liste(zeilen), ["titel"] = Titel, ["zeit"] = Fmt.MonatJahr(_z.Monat, EchtesJahr), ["bild"] = Bilder.GetValueOrDefault(b.Id, ""), ["profil"] = Profil(Zielroute ?? Routen(b)[0]), ["karte"] = true, ["abenteuer"] = false, ["relief"] = new JsonObject() };
    }
    /// <summary>Ja, wenn die Zeile hier anders geht als sonst.</summary>
    private bool EigenAendern(string zeile, int richtung)
    {
        if (!Eigen) return false; if (zeile == "mit") { var l = Kind!.Freund != 0 ? new[] { MitFreund, GanzAllein, OhneSeil } : new[] { GanzAllein, OhneSeil }; if (_z.Mit == OhneSeil) _z.Frei = false; SetzeMit(Naechstes(l, _z.Mit, richtung)); return true; } return zeile is not ("gebiet" or "berg" or "route" or "monat" or "frei");
    }
    private string? EigeneSeite(string von, bool weiter)
    {
        if (!Eigen || _t.Laeuft) return null; if (von == Seitennamen.Ziel && weiter) return Seitennamen.Packliste; if (von == Seitennamen.Packliste) return Seitennamen.Ziel; EigeneZu(); return Seitennamen.Kindheit;
    }

    // ---- Was der Mentor davon hält (P170, P188) --------------------------------------------------------------------------------------------------------

    /// <summary>ANNAHME: Ab der vierten Nacht rät der Mentor ab, verbieten tut er es nicht.</summary>
    private const int VieleNaechte = 3;
    private bool ZuLang => _z.GepacktFuer == Packschluessel && _z.Naechte + 1 > Zeittage;
    /// <summary>Er verbietet nur, wobei kein vernünftiger Mensch geht: Sturm, Gewitter, Dauerregen, starker Schneefall, und Lawinenhänge in den zwei Tagen nach einem Sturm.</summary>
    private string Verbot()
    {
        if (_kern.Welt is not { } w || _kern.Gelaende is not { } g || Gruppe is not { } gr) return ""; int hoch = gr.Auf.Stellen.SelectMany(s => s.Glieder).Select(x => x.Feld).DefaultIfEmpty(gr.Feld).MaxBy(f => g.Z[f]); var tag = Tourtag; const int Starkschnee = 15;
        Wetterschritt[] Am(DateOnly t) => t.Year < Weltjahr.Erstes ? Array.Empty<Wetterschritt>() : new[] { 7.0, 12.0, 19.0 }.Select(h => w.WetterAn(hoch, t, h)).ToArray(); var heute = Am(tag); bool sturm = heute.Any(x => x.Wind >= Windstufe.Sturm), gewitter = heute.Any(x => x.Gewitter), regen = heute.Count(x => x.RegenMm > 0 && !x.Kurz) >= 2, schnee = heute.Sum(x => x.SchneeCm) >= Starkschnee;
        int seit = Enumerable.Range(1, 2).FirstOrDefault(i => Am(tag.AddDays(-i)).Any(x => x.Wind >= Windstufe.Sturm && x.SchneeCm > 0), 99); bool hang = gr.Auf.Stellen.SelectMany(s => s.Glieder).Any(x => g.LawinenHang[x.Feld] != 0); if (!Kindheit.MentorVerbietet(Kind!.Alter, sturm, gewitter, regen, schnee, hang, seit)) return "";
        return sturm ? "sturm" : gewitter ? "gewitter" : schnee ? "schnee" : regen ? "regen" : "lawine";
    }
    /// <summary>Der wichtigste Grund, warum er abrät, leer wenn er nichts sagt. Dass man ohne Seil geht, erfährt er nicht.</summary>
    private string Rat()
    {
        var b = Berg; if (Zielroute is not { } r) return ""; var ich = K(Kind!.Spieler); var a = Anspruch.Aus(r, b.Hoehe, _z.Frei); int kann = Math.Max(ich[a.Faehigkeit], Kind.Freund != 0 && _z.Mit == MitFreund ? K(Kind.Freund)[a.Faehigkeit] : 0);
        if (a.Schwerste > kann + 1) return "zu_schwer"; if (b.Hoehe >= 3500 && ich[Faehigkeit.Hoehe] < 2) return "hoch"; if (_z.Monat is 12 or 1 or 2 or 3) return "winter"; return a.Schwerste > kann && _z.Mit != MitFreund ? "allein" : "";
    }
    /// <summary>Ab dieser Stufe der Karte (1 wenige, 2 viele, 3 sehr viele) warnt er. ANNAHME, steht in ZAHLEN_OFFEN.</summary>
    private const int WarntAbStufe = 2;
    /// <summary>Lawinen, Eisschlag oder Steinschlag auf der gewählten Route, leer wenn nichts davon (FIX-15, F21). Er sieht dafür in die Karte, sobald man packt.</summary>
    private string Gefahrenrat()
    {
        if (Zielroute is not { } r || !Betritt() || _kern.Gelaende is not { } g || g.Route(r.Id) is not { } route) return "";
        bool Viel(byte[] stufe) => route.Felder.Any(f => stufe[f] >= WarntAbStufe);
        return Viel(g.StufeLawine) ? "lawine" : Viel(g.StufeSerac) ? "eis" : Viel(g.StufeStein) ? "stein" : "";
    }
    private JsonObject? Eigenblatt(string seite)
    {
        if (!Eigen || seite != Seitennamen.Ziel && seite != Seitennamen.Route && seite != Seitennamen.Packliste && seite != Seitennamen.Linie) return null; string was = seite == Seitennamen.Ziel ? Rat() : seite == Seitennamen.Packliste && !_t.Laeuft && ZuLang ? Ferien ? "lang" : "schule" : seite == Seitennamen.Packliste && !_t.Laeuft && Gefahrenrat() is { Length: > 0 } g ? g : seite == Seitennamen.Packliste && !_t.Laeuft && _z.GepacktFuer == Packschluessel && _z.Naechte > VieleNaechte ? "weit" : "";
        return new JsonObject
        {
            ["aktiv"] = true, ["zeigt"] = "", ["wartet"] = false, ["text"] = was.Length > 0 ? T("karriere_kindheit.rat_" + was) : "", ["name"] = K(Kind!.Mentor).Vorname, ["gesicht"] = Gesicht(Kind.Mentor), ["fehlt"] = Texteliste(new[] { "wuerfeln", "gegend", "neue_linie" }), ["ueberspringen"] = "", ["tabelle"] = new JsonArray(),
        };
    }
    /// <summary>Was hier nicht geht: andere Gegenden als die im Umkreis, und neue Linien, die gibt es erst ab 1963.</summary>
    private static bool EigenErlaubt(string seite, string art) => !(seite == Seitennamen.Ziel && art is "wuerfeln" or "gegend" || seite == Seitennamen.Route && art is "zeichnen" or "vorschlagen" or "weiter");

    // ---- Unterwegs --------------------------------------------------------------------------------------------------------------------------------------

    /// <summary>Am Ausgangspunkt: losgehen, warten oder wieder heim. Bei ganz schlechtem Wetter lässt der Mentor einen nicht.</summary>
    private List<Ding>? Eigendinge()
    {
        if (!Eigen || Gruppe is not { } g) return null; bool schule = !Ferien && Tourtag.DayNumber - _t.Beginn.DayNumber + _z.Naechte + 1 > Zeittage; string nein = schule ? "zeit" : Verbot(); (string, Func<string>) warten = (T(Untentexte[Warten]), () => TuUnten(Warten)), heim = (T("karriere_kindheit.eigene_heim"), () => { EigeneZu(); return Seitennamen.Kindheit; });
        if (nein.Length > 0) return new() { new(T("karriere_kindheit.verbot_" + nein, ("mentor", K(Kind!.Mentor).Vorname)), schule ? new[] { heim } : new[] { warten, heim }) }; return new() { new(Bereitsatz(g), (T(Untentexte[Los]), GehLos), warten, heim) };
    }
    private Eigenergebnis? Rechne()
    {
        if (!Eigen && Lehre is not { Plan.Id: "18" } || _kern.Bergtour is not { } t) return null; var leute = t.Gruppen.SelectMany(g => g.Leute).DistinctBy(l => l.Nummer).ToArray(); var k = Kind!; var ich = leute.First(l => l.Nummer == k.Spieler); var freund = leute.FirstOrDefault(l => l.Nummer == k.Freund); var v = t.Verlauf; var e = new Eigenergebnis { Tot = !ich.Lebt, FreundTot = freund is { Lebt: false }, Verletzt = ich.Lebt && Koerperregeln.Schlimmste(ich.Koerper) >= Stufe.Mittel, Oben = Gruppe is { } g && (g.ObenUm is not null || g.WarOben) };
        if (v.Stuecke.Count == 0) return e; e.Tage = Math.Max(1, Tourtag.DayNumber - _t.Beginn.DayNumber + 1); var regeln = new Fernregeln(_kern.Karriereregeln.Daten["fern"]); if (regeln.Gelernt(v, _kern.Gelaende!, leute, k.Spieler).TryGetValue(k.Spieler, out var was)) e.Gelernt = was.Select(l => new[] { (double)(int)l.Faehigkeit, l.Punkte, l.Schwere, l.Hoechstens }).ToList();
        if (e.Oben && _kern.TourwertungFuer(n => K(n).Frau).Rechne(v).Von(k.Spieler) is { } w) (e.Stufe, e.Wert) = (w.Leistungen.Count > 0 ? w.Leistungen[0].Stufe : 0, w.Ansehen); return e;
    }
    private string EigeneFertig()
    {
        var k = Kind!; if (_t.Ergebnis is { } e) k.NachEigenerTour(e.Gelernt.Select(x => new Lernstoff((Faehigkeit)(int)x[0], x[1], x[2], (int)x[3])).ToArray(), e.Tage, e.Stufe, e.Wert, e.Oben, e.Verletzt, e.Tot, e.FreundTot); EigeneZu(); return Seitennamen.Kindheit;
    }
}
