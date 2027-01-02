using System.Globalization;
using System.Text.Json.Nodes;
using MountainMaster.Kern.Abenteuer;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Welt;
using MountainMaster.Kern.Wert;

namespace MountainMaster.Kern.Seiten.Spiel;

/// <summary>Was man für ein Abenteuer ohne Klettern gewählt hat (S8.2).</summary>
public sealed class Abenteuerauswahl
{
    /// <summary>Kennung des Abenteuers, wie in daten/abenteuer.json.</summary>
    public string Ziel { get; set; } = "";
    /// <summary>Wohin Nachschub bestellt ist, Nummern der Orte auf der Karte. Null heißt überall, wo es geht.</summary>
    public List<int>? Nachschub { get; set; }
    /// <summary>Null heißt, so viele, wie der Leiter für nötig hält.</summary>
    public int? Kamele { get; set; }
    /// <summary>Für so viele Tage Essen bis zum nächsten Nachschub, null packt der Leiter.</summary>
    public int? Essen { get; set; }
    public bool Funk { get; set; } = true;
    public bool Schlitten { get; set; } = true;
    public Wasserwahl Wasser { get; set; }
}

/// <summary>Was die Seiten über das laufende Abenteuer wissen müssen und nicht schon im Kern steht.</summary>
public sealed class Abenteuerstandseite
{
    /// <summary>Alles, was erzählt ist, das Älteste zuerst.</summary>
    public List<Abenteuersatz> Tagebuch { get; set; } = new();
    /// <summary>Ab hier gehören die Sätze zur gezeigten Szene.</summary>
    public int Szene { get; set; }
    /// <summary>Es ist etwas zu entscheiden.</summary>
    public bool Gefragt { get; set; }
    public Abenteuertat? Wunsch { get; set; }
    /// <summary>So weit waren sie schon, für die Linie auf der Karte.</summary>
    public double Weitester { get; set; }
    public bool Nah { get; set; }
    public Abenteuerbericht? Bericht { get; set; }
}
/// <summary>Was im Bericht steht. Nach dem Ende gibt es das Abenteuer im Kern nicht mehr.</summary>
public sealed class Abenteuerbericht
{
    public string Ausgang { get; set; } = ""; public double Km { get; set; } public double Ganz { get; set; } public int Tage { get; set; }
    public List<Leidender> Verletzt { get; set; } = new(); public List<Leidender> Tot { get; set; } = new(); public List<int> Gerettet { get; set; } = new();
    /// <summary>Schlüssel der Texte zu dem, was daran neu ist.</summary>
    public List<string> Neu { get; set; } = new();
    public double? Ansehen { get; set; } public double? Ruhm { get; set; }
}
/// <param name="Tag">Wann und bei welchem Kilometer jemand starb, sonst leer.</param>
public sealed record Leidender(int Wer, List<string> Was, DateOnly? Tag = null, double Uhr = 0, double Km = 0);

// Abenteuer ohne Klettern (S8.2): wählen, packen, unterwegs, Bericht. Gerechnet wird alles in kern/Abenteuer
public sealed partial class Spielwerte
{
    private const string ArtKlettern = "klettern", ArtAbenteuer = "abenteuer", AbenteuerUmkehren = "abenteuer_umkehren", AbenteuerAllein = "abenteuer_allein", AbenteuerHilfe = "abenteuer_hilfe";
    /// <summary>Vor der Tour ist ein Abenteuer gewählt oder es läuft eins.</summary>
    public bool IstAbenteuer => _z.Art == ArtAbenteuer;
    private Abenteuerauswahl Wahl => _z.Abenteuer ??= new();
    private Abenteuerkarte Karte => _kern.Abenteuerkarte(Wahl.Ziel);
    private Abenteuerangabe Angabe => _kern.Abenteuerregeln.Angabe(Wahl.Ziel);
    private string Kartenname(Abenteuerkarte k, string name) => _kern.Bergnamen.Ort(k.Ordner, name, Englisch);
    private string Abenteuertitel => Kartenname(Karte, Karte.Name);
    private DateOnly Abenteuerbeginn => InKarriere ? Kw!.Heute : _z.Monat == Angabe.LosMonat ? Abenteuerregeln.Los(Angabe, _z.Jahr) : new(_z.Jahr, _z.Monat, 1);
    private static readonly CultureInfo Fest = CultureInfo.InvariantCulture;

    // ---- Wählen ----------------------------------------------------------------------------------------------------------------------------------

    /// <summary>Was die Auswahl von jedem Abenteuer wissen muss, einmal gelesen.</summary>
    private sealed record Abenteuerziel(string Ziel, string Ordner, string Name, double Km, int Ab, Abenteuerart Art);
    private Abenteuerziel[] Abenteuerziele = Array.Empty<Abenteuerziel>();
    /// <summary>Beim Start, wie die Listen der Routen. Danach liest nur noch, wer ein Abenteuer wählt, dessen Karte (P324).</summary>
    private void LiesAbenteuerziele()
    {
        var liste = _kern.Abenteuerliste; var l = new Abenteuerziel?[liste.Count]; Parallel.For(0, l.Length, i => { var (ziel, name, pfad) = liste[i]; try { var a = _kern.Abenteuerregeln.Angabe(ziel); var k = Abenteuerkarte.LiesKopf(pfad); l[i] = new(ziel, k.Ordner, name, a.EndeKm ?? k.LaengeKm, Math.Max(Weltjahr.Erstes, k.AnreiseAb ?? 0), a.Art); } catch (Exception e) when (Abenteuerkarte.Lesefehler(e)) { lock (l) Abenteuerkarte.Warne(_kern.Bericht, Path.GetFileName(pfad), e); } });      // eine kaputte Karte fehlt in der Auswahl
        Abenteuerziele = l.OfType<Abenteuerziel>().OrderBy(x => x.Art).ThenBy(x => x.Name, StringComparer.Ordinal).ToArray();
    }
    private Abenteuerziel Ziel1 => Abenteuerziele.First(x => x.Ziel == Wahl.Ziel);
    private static string Artname(Abenteuerart a) => a switch { Abenteuerart.Pole => "seite.abenteuer_art_pole", Abenteuerart.Gletscher => "seite.abenteuer_art_gletscher", Abenteuerart.Wueste => "seite.abenteuer_art_wueste", Abenteuerart.Dschungel => "seite.abenteuer_art_dschungel", _ => "seite.abenteuer_art_schlucht" };

    private void WechsleArt()
    {
        if (IstAbenteuer) { _z.Art = ArtKlettern; if (_z.Jahr < Gebiet.Ab) NimmGebiet(Gebiet, Gebiet.Ab, _z.Berg); PasseLeuteAn(); return; }
        if (Abenteuerziele.Length == 0) return; _z.Art = ArtAbenteuer; foreach (var t in _z.Teams.Skip(1).ToArray()) { foreach (int n in t.Leute.ToArray()) Weg(t, n); _z.Teams.Remove(t); } _z.GezeigtesTeam = 0;
        if (Wahl.Ziel.Length == 0) NimmAbenteuer(Abenteuerziele.FirstOrDefault(x => x.Ab <= _z.Jahr) ?? Abenteuerziele[0]); else if (Ziel1.Ab > _z.Jahr) StelleJahr(Ziel1.Ab); PasseLeuteAn();
    }
    /// <summary>Fürs Klettern gewürfelte Leute passen nicht auf ein Abenteuer und umgekehrt. Wer selbst erstellt ist, aus einer Vorlage kommt oder schon eine Tour hinter sich hat, bleibt.</summary>
    private void PasseLeuteAn()
    {
        if (_z.Bewaehrt) return; var t = _z.Teams[0]; for (int i = 0; i < t.Leute.Count; i++) if (_z.Woher.GetValueOrDefault(t.Leute[i]) < 0) { int alt = t.Leute[i]; var k = Gewuerfelt(t, 1, null)[0]; Weg(t, alt); t.Leute.Insert(i, k.Nummer); _z.Woher[k.Nummer] = -VorlageVon(k); }
    }
    /// <summary>Jedes Abenteuer hat seine übliche Zeit, die ist zuerst gewählt.</summary>
    private void NimmAbenteuer(Abenteuerziel a) { _z.Abenteuer = new() { Ziel = a.Ziel, Funk = Wahl.Funk, Schlitten = Wahl.Schlitten, Wasser = Wahl.Wasser }; _z.Monat = Angabe.LosMonat; if (a.Ab > _z.Jahr) StelleJahr(a.Ab); }
    private void StelleJahr(int jahr) { VerschiebeAlter(jahr); Wahl.Nachschub = null; Wahl.Essen = Wahl.Kamele = null; }

    private string Wasserwort(Wasserwahl w) => T(w switch { Wasserwahl.Umweg => "seite.abenteuer_wasser_umweg", Wasserwahl.Hindurch => "seite.abenteuer_wasser_hindurch", _ => "seite.abenteuer_wasser_fragen" });
    private static bool HatWasser(Abenteuerkarte k, Gefahrregeln r) => k.Abschnitte.Any(a => a.Gefahren.Any(g => r.Wasser(g.Art) is not null));

    private JsonObject Abenteuerauswahlseite()
    {
        var a = Ziel1; return new JsonObject
        {
            ["zeilen"] = Liste(new[]
            {
                Zeile("art", "seite.ziel_art", T("seite.ziel_art_abenteuer")), Zeile("gebiet", "seite.ziel_abenteuer", Abenteuertitel, Abenteuerziele.Length), Jahreszeile(Ziel1.Ab), Monatszeile(),
                Zeile("tod", "seite.ziel_tod", T(_z.EndgueltigerTod ? "seite.spiel_tod_endgueltig" : "seite.spiel_tod_frei")),
            }),
            ["titel"] = Abenteuertitel, ["zeit"] = T("seite.abenteuer_laenge_zeit", ("laenge", Fmt.Strecke(a.Km)), ("zeit", Fmt.MonatJahr(_z.Monat, _z.Jahr))), ["bild"] = "", ["profil"] = new JsonArray(), ["karte"] = false, ["abenteuer"] = true, ["relief"] = Relief(Karte, 596, 600, _z.Jahr, null, 0, null, false),
        };
    }
    private void AbenteuerAendern(string zeile, int richtung)
    {
        switch (zeile)
        {
            case "gebiet": NimmAbenteuer(Naechstes(Abenteuerziele.Where(x => x.Ab <= _z.Jahr || x.Ziel == Wahl.Ziel).ToArray(), Ziel1, richtung)); break;
            case "jahr": StelleJahr(Ziel1.Ab + Kreis(_z.Jahr - Ziel1.Ab, richtung, Weltjahr.Letztes - Ziel1.Ab + 1)); break;
            case "monat": _z.Monat = 1 + Kreis(_z.Monat - 1, richtung, 12); break;
            case "tod": _z.EndgueltigerTod = !_z.EndgueltigerTod; break;
        }
    }
    private void AbenteuerWuerfeln() { int jahr = (int)W.RandInt(Weltjahr.Erstes, Weltjahr.Letztes); var a = W.Choice(Abenteuerziele.Where(x => x.Ab <= jahr).ToList()); StelleJahr(jahr); NimmAbenteuer(a); }
    private JsonObject Abenteuerblatt() => new()
    {
        ["titel"] = T("seite.gegend_abenteuer"), ["suche"] = T("seite.gegend_abenteuer_suche"), ["gewaehlt"] = Wahl.Ziel, ["region"] = Ziel1.Art.ToString(), ["regionen"] = Liste(Abenteuerziele.Select(x => x.Art).Distinct().Select(x => (JsonNode?)new JsonObject { ["id"] = x.ToString(), ["name"] = T(Artname(x)) })),
        ["gegenden"] = Liste(Abenteuerziele.Select(x => (JsonNode?)new JsonObject { ["id"] = x.Ziel, ["name"] = _kern.Bergnamen.Ort(x.Ordner, x.Name, Englisch), ["region"] = x.Art.ToString(), ["ab"] = x.Ab <= _z.Jahr ? Fmt.Strecke(x.Km) : T("seite.abenteuer_laenge_ab", ("laenge", Fmt.Strecke(x.Km)), ("jahr", x.Ab.ToString(Fest))), ["berge"] = new JsonArray() })),
    };

    /// <summary>Leute, die draußen zurechtkommen. Die Stufe folgt der Regel für Routen: höchstens einen Punkt unter der Schwierigkeit, höchstens „im Land vorn“, und wo das nicht reicht, ist einer Elite (P334).</summary>
    private List<Kletterer> AbenteuerGewuerfelt(int zahl, Vorlagenstufe? stufe) => Enumerable.Range(0, zahl).Select(i =>
    {
        var s = stufe ?? (Angabe.Stufe - 1 > (int)Vorlagenstufe.ImLandVorn && i == 0 ? Vorlagenstufe.Elite : (Vorlagenstufe)Math.Clamp(Angabe.Stufe - 1, (int)Vorlagenstufe.Amateur, (int)Vorlagenstufe.ImLandVorn)); return Teams.AusVorlage(_kern.Anlage, _kern.Kartei, W, new Vorlage(Schwerpunkt.UeberlebenEntdecken, s), _z.Jahr);
    }).ToList();

    // ---- Packen -------------------------------------------------------------------------------------------------------------------------------------

    private IReadOnlyList<Routenort> Bestellbar => Kern.Abenteuer.Abenteuer.Bestellbar(Karte, _z.Jahr).ToArray();
    private IReadOnlyList<int> Bestellt => Wahl.Nachschub is { } n ? Bestellbar.Select(o => o.Nr).Where(n.Contains).ToArray() : Bestellbar.Select(o => o.Nr).ToArray();
    private (Kern.Abenteuer.Abenteuer T, Abenteuergruppe G) Vorschlag(bool wieGewaehlt = true)
    {
        var (t, g) = _kern.AbenteuerVorschlag(Wahl.Ziel, Abenteuerbeginn, _z.Teams[0].Leute, Bestellt, wieGewaehlt ? Wahl.Kamele : null, Wahl.Funk, Wahl.Schlitten); if (wieGewaehlt && Wahl.Essen is { } tage) t.TeileEssenEin(g, tage); return (t, g);
    }

    public JsonObject Proviant()
    {
        Sicher(); if (!IstAbenteuer || Wahl.Ziel.Length == 0) return new JsonObject { ["zeilen"] = new JsonArray(), ["nachschub"] = new JsonArray(), ["angaben"] = new JsonArray(), ["titel"] = "", ["zeit"] = "", ["relief"] = new JsonObject() };
        var k = Karte; var (t, g) = Vorschlag(); double last = t.Beladen(g), kg = t.LastKg(g) / g.Leute.Count; var l = new List<JsonNode?> { Zeile("essen", "seite.proviant_essen", Tage((int)Math.Round(t.EssenTage(g)))) }; if (g.Kamele > 0 || Angabe.Art == Abenteuerart.Wueste) l.Add(Zeile("kamele", "seite.proviant_kamele", g.Kamele.ToString(Fest)));
        if (_kern.Karrierewelt is not null && g.Kamele > 0) l.Add(Paar(T("seite.proviant_kamele_preis"), T("seite.tier_kosten", ("betrag", Fmt.Zahl(g.Kamele * _kern.Abenteuerregeln.KamelKauf)))));
        if (k.Abschnitte.Any(a => t.Boden(a).Eis)) l.Add(Zeile("schlitten", "seite.proviant_last", T(Wahl.Schlitten ? "seite.proviant_ziehen" : "seite.proviant_tragen"))); l.Add(Zeile("funk", "seite.proviant_funk", JaNein(Wahl.Funk))); if (HatWasser(k, _kern.Abenteuerregeln.Gefahr)) l.Add(Zeile("wasser", "seite.abenteuer_wasser", Wasserwort(Wahl.Wasser)));
        double bis = t.EssenBeiKm(g); var ort = k.Orte.LastOrDefault(o => Math.Abs(o.Km - bis) < 1e-6);
        var a = new List<JsonNode?>(); string weg = Angabe.Doerfer == Doerfer.JedeWoche ? T("seite.proviant_dorf") : ort is null ? Fmt.Strecke(bis) : T("seite.proviant_bis", ("ort", Kartenname(k, ort.Name)), ("tage", Tage((int)Math.Ceiling(t.BisZumEssen(g))))); a.Add(Paar(T("seite.proviant_naechstes"), weg)); if (t.ReichtNicht(g) is > 0 and var knapp) a.Add(Paar(T("seite.proviant_reicht"), T(knapp == 1 ? "seite.proviant_reicht_halb" : "seite.proviant_reicht_nicht"), "achtung"));
        if (Angabe.Art == Abenteuerart.Wueste) a.Add(Paar(T("seite.proviant_wasser"), Fmt.Gewicht(g.Wasser))); a.Add(Paar(T("seite.spiel_vor_medizin"), g.Medizin.ToString(Fest))); if (kg >= .5) a.Add(Paar(T("seite.proviant_jeder"), last > 1 ? T("seite.proviant_zu_schwer", ("gewicht", Fmt.Gewicht(kg))) : Fmt.Gewicht(kg), last > 1 ? "achtung" : ""));
        if (InKarriere && _kern.KauftUnterwegs(Wahl.Ziel, _z.Jahr)) a.Add(Paar(T("seite.proviant_kaufen"), T("seite.proviant_kaufen_preis", ("betrag", Fmt.Zahl(Kw!.Geld.EssenAmTag)))));
        if (Nochzuzahlen(g.Kamele) is var noch && Math.Abs(noch) >= 1) { bool da = ReichtDasGeld(noch); a.Add(Paar(T(noch > 0 ? "seite.proviant_dazu" : "seite.proviant_zurueck"), T(da ? "seite.proviant_geld" : "seite.proviant_geld_fehlt", ("betrag", Fmt.Zahl(Math.Abs(noch)))), da ? "" : "achtung")); }
        return new JsonObject
        {
            ["zeilen"] = Liste(l), ["nachschub"] = Liste(Bestellbar.Select(o => (JsonNode?)new JsonObject { ["nr"] = o.Nr, ["name"] = FliegtHier ? T("seite.proviant_ort_preis", ("ort", Kartenname(k, o.Name)), ("betrag", Fmt.Zahl(Kw!.Geld.Flugpreis))) : Kartenname(k, o.Name), ["an"] = Bestellt.Contains(o.Nr) })), ["angaben"] = Liste(a), ["titel"] = Abenteuertitel, ["zeit"] = T("seite.abenteuer_laenge_zeit", ("laenge", Fmt.Strecke(k.LaengeKm)), ("zeit", Fmt.TagMonatJahr(Abenteuerbeginn))),
            ["relief"] = Relief(k, 596, 600, _z.Jahr, null, 0, null, false),
        };
    }
    public void ProviantAendern(string zeile, int richtung)
    {
        Sicher(); if (_t.Laeuft || !IstAbenteuer) return; int r = Math.Sign(richtung);
        switch (zeile)
        {
            case "essen": { var (t, g) = Vorschlag(); Wahl.Essen = Math.Clamp((int)Math.Round(t.EssenTage(g)) + r, 1, 200); break; }
            case "kamele" when Angabe.Art == Abenteuerart.Wueste: { var (_, g) = Vorschlag(); Wahl.Kamele = Math.Clamp(g.Kamele + r, 0, 200); break; }
            case "schlitten": Wahl.Schlitten = !Wahl.Schlitten; break;
            case "funk": Wahl.Funk = !Wahl.Funk; break;
            case "wasser": Wahl.Wasser = (Wasserwahl)Kreis((int)Wahl.Wasser, r, 3); break;
        }
    }
    /// <summary>Danach muss das Essen anders weit reichen, der Leiter packt neu.</summary>
    public void NachschubUmschalten(int ort) { Sicher(); if (_t.Laeuft || !IstAbenteuer || Bestellbar.All(o => o.Nr != ort)) return; var l = Bestellt.ToList(); if (!l.Remove(ort)) l.Add(ort); Wahl.Nachschub = l; Wahl.Essen = null; }
    public void ProviantNeu() { if (_t.Laeuft || !IstAbenteuer) return; Wahl.Nachschub = InKarriere && MeineFahrt is { } f ? WiePlan(f) : null; Wahl.Essen = Wahl.Kamele = null; Wahl.Schlitten = true; }

    // ---- Unterwegs --------------------------------------------------------------------------------------------------------------------------------------

    private Kern.Abenteuer.Abenteuer? Ab => _t.Laeuft && _t.Abenteuer is not null ? _kern.Abenteuer : null;
    private Abenteuerstandseite As => _t.Abenteuer!;
    private Abenteuergruppe Meine(Kern.Abenteuer.Abenteuer t) => t.Gruppen.Last(g => g.Leute.Any(l => l.Nummer == _t.Ich));
    /// <summary>Für die eigene Figur gibt es nichts mehr zu tun: angekommen, draußen oder tot.</summary>
    private bool Vorbei(Kern.Abenteuer.Abenteuer t) => t.Fertig || Meine(t) is var g && (!g.Aktiv || !g.Von(_t.Ich).Lebt);
    private Abenteuererzaehler? _erzaehler; private Kern.Abenteuer.Abenteuer? _erzaehltVon;
    private Abenteuererzaehler Erzaehler(Kern.Abenteuer.Abenteuer t) { if (_erzaehler is null || !ReferenceEquals(_erzaehltVon, t)) { _erzaehler = new Abenteuererzaehler(_kern, t, _t.Ich); _erzaehler.Erinnere(As.Tagebuch); _erzaehltVon = t; } return _erzaehler; }

    private string StarteAbenteuer()
    {
        if (!ReichtDasGeld(Nochzuzahlen(Vorschlag().G.Kamele))) return Seitennamen.Proviant; int ich = _z.Teams[0].Leute[0]; double? essen = null; if (Wahl.Essen is not null) essen = Vorschlag().G.Rationen; if (!InKarriere) _kern.VergissKoerper(); _t = new Tourstand { Laeuft = true, Unterwegs = true, Ich = ich, Leute = _z.Teams[0].Leute.ToList(), Beginn = Abenteuerbeginn, Abenteuer = new() };
        _kern.BeginneAbenteuer(Wahl.Ziel, Abenteuerbeginn, _t.Leute.Select(n => InKarriere ? _kern.AbenteuerMitglied(n, n == ich, Kern.Karriere.Zeit.Zielwert.Von(Kw!, n, Wahl.Ziel, "")) : _kern.AbenteuerMitglied(n, n == ich)).ToArray(), _t.Leute.Contains(_z.Leitet) ? _z.Leitet : null, Bestellt, Wahl.Kamele, essen, Wahl.Funk, InKarriere ? Kw!.Saat : null, Wahl.Schlitten, Wahl.Wasser); Erzaehle(0); return Seitennamen.Abenteuer;
    }

    /// <summary>Macht aus dem, was passiert ist, Sätze. Von Gruppen, die woanders sind, weiß man nichts.</summary>
    /// <param name="ab">Ab diesem Eintrag im Tagebuch beginnt die Szene. Sind es mehrere Tage, zählt nur der letzte, an dem etwas war.</param>
    private void Erzaehle(int ab)
    {
        var t = _kern.Abenteuer!; var e = Erzaehler(t); int meine = Meine(t).Nr; /* Trifft am selben Tag mehrere dasselbe, steht es einmal da, und zwar über den Spieler, wenn er dabei ist. Notfälle stehen immer alle da (TEXTE 2) */ var einmal = t.Ereignisse.Where(x => x.Gruppe == meine && !_kern.Szenenregeln.IstNotfall(x.Kennung)).GroupBy(x => (x.Kennung, x.Tag)).SelectMany(g => g.OrderBy(x => x.Beteiligte.Contains(_t.Ich) ? 0 : 1).ThenBy(x => x.Uhr).Skip(1)).ToHashSet(); foreach (var x in t.Ereignisse.Where(x => !einmal.Contains(x)).OrderBy(x => x.Tag).ThenBy(x => x.Uhr).ToArray()) if (x.Gruppe == meine && e.Waehle(x) is { } s) { As.Tagebuch.Add(s); if (e.Verlust(s) is { } weg && x.Beteiligte.Count > 0) t.Verliert(x.Gruppe, x.Beteiligte[0], weg); } t.Ereignisse.Clear(); As.Weitester = Math.Max(As.Weitester, Meine(t).Km);
        As.Szene = ab; if (As.Tagebuch.Count <= ab) return; var letzter = (As.Tagebuch.Skip(ab).LastOrDefault(s => !Kern.Abenteuer.Abenteuer.IstRuhig(s.Kennung)) ?? As.Tagebuch[^1]).Tag; As.Szene = As.Tagebuch.FindIndex(ab, s => s.Tag == letzter);
    }

    /// <summary>Der Kern hat gerechnet. Gibt die Seite, die danach zu sehen ist.</summary>
    private string Nach(Abenteuertat? wunsch, int ab) { var t = _kern.Abenteuer!; As.Gefragt = t.Frage is not null; As.Wunsch = As.Gefragt ? wunsch : null; Erzaehle(ab); return Seitennamen.Abenteuer; }

    /// <param name="wie">tag oder ereignis.</param>
    public string AbenteuerWeiter(string wie)
    {
        if (Ab is not { } t) return TourSeite; if (Vorbei(t)) return BeendeAbenteuer(); if (As.Gefragt) return Seitennamen.Abenteuer; int ab = As.Tagebuch.Count; if (wie == "ereignis") _kern.AbenteuerBisEtwasPassiert(); else _kern.AbenteuerTag(); return Nach(null, ab);
    }
    /// <summary>Etwas, das man auch tun kann, ohne gefragt zu sein. Was sich nicht zurücknehmen lässt, fragt vorher.</summary>
    public string AbenteuerTun(string was)
    {
        if (Ab is not { } t || Vorbei(t) || As.Gefragt) return Seitennamen.Abenteuer; if (Kannsonst(t).All(x => x.Id != was)) return Seitennamen.Abenteuer; if (was == "pause") return Tu(Abenteuertat.Pause); _t.Frage = was switch { "umkehren" => AbenteuerUmkehren, "allein" => AbenteuerAllein, _ => AbenteuerHilfe }; return Seitennamen.Frage;
    }
    private string Tu(Abenteuertat tat) { int ab = As.Tagebuch.Count; _kern.AbenteuerTag(tat); return Nach(tat, ab); }
    public string AbenteuerWahl(int nr)
    {
        if (Ab is not { Frage: { } f } || nr < 0 || nr >= f.Wahlen.Count) return TourSeite; int ab = As.Tagebuch.Count; _kern.BeantworteAbenteuer(nr); return Nach(null, ab);
    }
    private IEnumerable<(string Id, string Name)> Kannsonst(Kern.Abenteuer.Abenteuer t)
    {
        var g = Meine(t); if (g.HilfeAb is not null) yield break; yield return ("pause", "entscheiden.was_pause"); if (!g.GibtAuf) { yield return ("umkehren", "entscheiden.was_umkehren"); if (g.Lebende.Count() > 1) yield return ("allein", "entscheiden.was_allein"); } if (t.KannRufen(g, false) && (t.EssenTage(g) < 3 || g.Lebende.Any(l => Koerperregeln.Schlimmste(l.Koerper) >= Stufe.Mittel))) yield return ("hilfe", "seite.abenteuer_tat_hilfe");
    }
    public void AbenteuerZeile(string id, int richtung)
    {
        if (Ab is not { } t) return; var g = Meine(t); if (id == "wasser") Wahl.Wasser = t.Wasserwahl = (Wasserwahl)Kreis((int)t.Wasserwahl, richtung, 3); else if (id == "rationen") g.Einteilung = (Einteilung)Kreis((int)g.Einteilung, richtung, 3);
    }
    public void AbenteuerKarte(bool nah) { if (_t.Abenteuer is not null) As.Nah = nah; }

    private string Tatname(Abenteuertat t) => T(t switch
    {
        Abenteuertat.Weiter => "entscheiden.was_weiter", Abenteuertat.Pause => "entscheiden.was_pause", Abenteuertat.Aussitzen => "entscheiden.was_warten", Abenteuertat.Umkehren => "entscheiden.was_umkehren", Abenteuertat.Allein => "entscheiden.was_allein", Abenteuertat.Umweg => "entscheiden.was_umweg",
        Abenteuertat.HilfeRufen => "seite.abenteuer_tat_hilfe", Abenteuertat.HilfeHolen => "seite.abenteuer_tat_dorf", Abenteuertat.Mitnehmen => "seite.abenteuer_tat_mitnehmen", Abenteuertat.Zuruecklassen => "seite.abenteuer_tat_zuruecklassen", Abenteuertat.ZumWasser => "seite.abenteuer_tat_wasser", Abenteuertat.Hindurch => "seite.abenteuer_tat_hindurch", _ => "entscheiden.was_bleiben",
    });
    /// <summary>In einer Not geht es bei der Pause ums Dableiben, und die Zeit sagt, wie lange er noch durchhält.</summary>
    private JsonObject Moeglich(Abenteuerfrage f, Abenteuerwahl w, int i)
    {
        bool not = f.Anlass == Lagenart.Not && f.Wer != 0 && f.Wahlen.Any(x => x.Tat == Abenteuertat.Zuruecklassen); int tage = (int)Math.Max(1, Math.Round(w.Tage)); string zeit = w.Tage > 900 || w.Tat == Abenteuertat.HilfeRufen ? "" : not && w.Tat == Abenteuertat.Pause ? "" : T(w.Tat is Abenteuertat.Umkehren or Abenteuertat.Mitnehmen or Abenteuertat.Zuruecklassen ? "seite.abenteuer_zeit_heraus" : w.Tat == Abenteuertat.HilfeHolen ? "seite.abenteuer_zeit_dorf" : "seite.abenteuer_zeit_ziel", ("tage", Tage(tage)));
        return new JsonObject { ["nr"] = i, ["name"] = not && w.Tat == Abenteuertat.Pause ? T("seite.abenteuer_tat_bleiben") : Tatname(w.Tat), ["zeit"] = zeit, ["meinung"] = w.Meinung is { } m ? T(m) : "", ["art"] = w.Meinung is null or "entscheiden.meinung_wohl" ? "" : "achtung" };
    }

    private Phase[] Abenteueraussichten(Kern.Abenteuer.Abenteuer t, int tage) => _kern.AbenteuerVorhersage.Fuer(t.Wetter.Zone, t.Heute, tage, Wetterquelle.NurHimmel, _kern.Koerper(_t.Ich).Koennen(Faehigkeit.Risiko)).ToArray();

    /// <summary>Höchstens so viele Sätze wie am Berg, das Wichtigste zuerst ausgesucht und nichts doppelt (FIX-13, Fund 126). Alles steht weiter im Tagebuch.</summary>
    private Abenteuersatz[] Tagessaetze(Abenteuerkarte k)
    {
        var r = _kern.Szenenregeln; var alle = As.Tagebuch.Skip(As.Szene).ToList(); var da = new HashSet<string>(StringComparer.Ordinal);
        int Wichtig(Abenteuersatz s) => r.IstNotfall(s.Kennung) ? 0 : r.IstSzene(s.Kennung) ? 1 : Kern.Abenteuer.Abenteuer.IstRuhig(s.Kennung) ? 3 : 2;
        var nimmt = alle.Select((s, i) => (s, i)).OrderBy(x => Wichtig(x.s)).ThenByDescending(x => x.i).Where(x => da.Add(Abenteuererzaehler.Lies(_kern, k, x.s))).Take(r.Saetze).OrderBy(x => x.i).Select(x => x.s).ToArray(); return nimmt;
    }

    public JsonObject Abenteuerseite()
    {
        if (Ab is not { } t) return new JsonObject { ["leiste"] = new JsonObject(), ["relief"] = new JsonObject(), ["titel"] = "", ["notfall"] = false, ["text"] = new JsonArray(), ["zitate"] = new JsonArray(), ["frage"] = "", ["wahl"] = new JsonArray(), ["sonst"] = new JsonArray(), ["kann_weiter"] = false, ["ende"] = false, ["leute"] = new JsonArray(), ["vorraete"] = new JsonArray(), ["wetter"] = new JsonArray(), ["zeilen"] = new JsonArray() };
        var g = Meine(t); var k = t.Karte; bool ende = Vorbei(t); var f = t.Frage; var still = As.Tagebuch.Count > As.Szene || f is not null ? Array.Empty<string>() : new[] { T(_kern.Texte.Fuer(g.Heute switch { Abenteuertat.Aussitzen => "seite.abenteuer_still_sturm", Abenteuertat.Warten => "seite.abenteuer_still_warten", _ => "seite.abenteuer_still" }, g.Lebende.Count() == 1)) }; var saetze = Tagessaetze(k); var ort = k.Orte.LastOrDefault(o => Math.Abs(o.Km - g.Km) < .5); double hoehe = k.Hoehe(g.Km); bool wueste = t.Angabe.Art == Abenteuerart.Wueste;
        var vor = new List<JsonNode?> { Paar(T("seite.berg_essen"), Tage((int)Math.Floor(t.EssenTage(g))), t.EssenTage(g) < 2 ? "achtung" : "") }; if (wueste) vor.Add(Paar(T("seite.proviant_wasser"), Tage((int)Math.Floor(t.WasserTage(g))), t.WasserTage(g) < 1 ? "achtung" : "")); if (g.Kamele > 0) vor.Add(Paar(T("seite.proviant_kamele"), g.Kamele.ToString(Fest))); vor.Add(Paar(T("seite.spiel_vor_medizin"), g.Medizin.ToString(Fest)));
        if (!ende) { double bis = t.EssenBeiKm(g); if (t.Angabe.Doerfer != Doerfer.JedeWoche && Math.Abs(bis - g.Km) > .5) vor.Add(Paar(T("seite.proviant_naechstes"), T("seite.abenteuer_noch", ("strecke", Fmt.Strecke(Math.Abs(bis - g.Km)))))); double an = t.Anteil(g, k.AbschnittBei(g.Km), hoehe), kg = t.LastKg(g) / Math.Max(1, g.Lebende.Count()); if (kg >= .5) vor.Add(Paar(T("seite.proviant_jeder"), Fmt.Gewicht(kg), an > 1 ? "achtung" : "")); }
        var zeilen = new List<JsonNode?> { Zeile("rationen", "seite.abenteuer_rationen", T(g.Einteilung switch { Einteilung.Voll => "seite.abenteuer_rationen_voll", Einteilung.Halb => "seite.abenteuer_rationen_halb", _ => "seite.abenteuer_rationen_selbst" })) }; if (HatWasser(k, _kern.Abenteuerregeln.Gefahr)) zeilen.Add(Zeile("wasser", "seite.abenteuer_wasser", Wasserwort(t.Wasserwahl)));
        return new JsonObject
        {
            ["leiste"] = Abenteuerleiste(t, g), ["relief"] = Relief(k, 833, 816, t.Heute.Year, g.Km, As.Weitester, ende ? null : t.Tagesziel(g), As.Nah), ["titel"] = Kartenname(k, ort?.Name ?? k.AbschnittBei(g.Km).Name), ["notfall"] = !ende && g.Lebende.Any(l => l.Koerper.Gehen.Kann != Kern.Kann.Selbst || l.Koerper.KaumAnsprechbar),
            ["text"] = Texteliste(saetze.Where(s => !s.Gesprochen).Select(s => Abenteuererzaehler.Lies(_kern, k, s)).Concat(still).Concat(t.Windtag(g) ? new[] { T(_kern.Texte.Fuer("seite.abenteuer_wind", g.Lebende.Count() == 1)) } : Array.Empty<string>())), ["zitate"] = Liste(saetze.Where(s => s.Gesprochen).Select(s => new JsonObject { ["text"] = T("seite.spiel_zitat", ("text", Abenteuererzaehler.Lies(_kern, k, s))), ["gesicht"] = Gesicht(int.Parse(s.Werte.GetValueOrDefault("wer") ?? _t.Ich.ToString(Fest), Fest)) })), ["frage"] = f is null ? "" : f is { Anlass: Lagenart.Uneinig, Worum: { } warum } ? T(warum, ("name", K(f.Wer).Vorname)) : f.Worum is not null ? T(_kern.Texte.Fuer("entscheiden.lage_gefahr_voraus", g.Lebende.Count() == 1)) : T(_kern.Texte.Fuer(Lagewort(f.Anlass), g.Lebende.Count() == 1)), ["wahl"] = f is null ? new JsonArray() : Liste(f.Wahlen.Select((w, i) => Moeglich(f, w, i))),
            ["sonst"] = ende || f is not null ? new JsonArray() : Liste(Kannsonst(t).Select(x => new JsonObject { ["id"] = x.Id, ["name"] = T(x.Name) })), ["kann_weiter"] = !ende && f is null, ["ende"] = ende, ["leute"] = Liste(g.Leute.Select(l => Mensch(l.Wer, l.Koerper))), ["vorraete"] = Liste(vor),
            ["wetter"] = ende ? new JsonArray() : Liste(Abenteueraussichten(t, 6).Skip(1).Select((p, i) => Tagesblick(t.Heute.AddDays(i + 1), p))), ["zeilen"] = ende ? new JsonArray() : Liste(zeilen),
        };
    }
    private static string Lagewort(Lagenart a) => a switch { Lagenart.Wetter => "entscheiden.lage_wetter", Lagenart.Koerper => "entscheiden.lage_koerper", Lagenart.Ausruestung => "seite.abenteuer_lage_vorrat", Lagenart.Verirrt => "entscheiden.lage_verirrt", Lagenart.Not => "entscheiden.lage_not", Lagenart.GefahrVoraus => "entscheiden.lage_gefahr_voraus", _ => "entscheiden.lage_planen" };
    private JsonObject Abenteuerleiste(Kern.Abenteuer.Abenteuer t, Abenteuergruppe g)
    {
        int vorbei = !g.Aktiv && t.TagNr > 1 ? 1 : 0; var heute = t.Heute.AddDays(-vorbei);      // nach dem letzten Tag kommt keiner mehr
        var (zeichen, wetter) = Himmelwort(t.Wetter.W.Um(t.Wetter.Zone, t.Karte.Hoehe(g.Km), heute, 12)); return new JsonObject
        {
            ["datum"] = Fmt.Tag(heute), ["uhr"] = "", ["ort"] = T("seite.abenteuer_ort", ("tag", (t.TagNr - vorbei).ToString(Fest)), ("km", Fmt.Zahl(Fmt.Km(g.Km))), ("ganz", Fmt.Strecke(t.Karte.LaengeKm))), ["wetter"] = wetter, ["zeichen"] = zeichen, ["zustand"] = new JsonObject(),
            ["seiten"] = Liste(new[] { new JsonObject { ["id"] = Seitennamen.Abenteuer, ["name"] = T("seite.alle_nav_abenteuer"), ["an"] = true } }), ["name"] = K(_t.Ich).Name, ["gesicht"] = Gesicht(_t.Ich),
        };
    }

    // ---- Karte ----------------------------------------------------------------------------------------------------------------------------------------------

    private readonly Dictionary<string, (Abenteuerkarte Karte, Kartenausschnitt Aus)> _reliefs = new(StringComparer.Ordinal);
    /// <summary>Das fertige Bild zu einer Kennung aus <see cref="Relief"/>, leer wenn es sie nicht gibt.</summary>
    public (string Bild, string Rand) Reliefdaten(string schluessel) { if (!_reliefs.TryGetValue(schluessel, out var r)) return ("", ""); string Als(byte[] b) => b.Length == 0 ? "" : "data:image/png;base64," + Convert.ToBase64String(b); return (Als(Reliefbild.Png(r.Karte, r.Aus)), Als(Reliefbild.Rand(r.Karte, r.Aus))); }
    private const double NahAb = 150;

    /// <summary>Die Reliefkarte mit Linie, Orten, eigener Position und Tagesziel. Alles in Punkten der Fläche, auf der sie steht.</summary>
    /// <param name="hier">Kilometer, null vor der Tour.</param>
    private JsonObject Relief(Abenteuerkarte k, int breite, int hoehe, int jahr, double? hier, double weitester, double? tagesziel, bool nah)
    {
        const int Stuecke = 500; var p = Enumerable.Range(0, Stuecke + 1).Select(i => k.Lage(k.LaengeKm * i / Stuecke)).ToArray(); int px = (int)(breite * 1.2), py = (int)(hoehe * 1.2); bool kannNah = hier is not null && k.LaengeKm >= NahAb; nah &= kannNah; Kartenausschnitt aus, bild; string schluessel = k.Ordner + "/" + breite + "x" + hoehe;
        if (nah)
        {
            // Das Bild rückt in Schritten nach, damit nicht jeder Tag ein neues braucht
            double weit = Math.Clamp(k.LaengeKm / 6, 60, 300) * 1000, schritt = weit / 4; var (x, y) = k.Lage(hier!.Value); double mx = Math.Round(x / schritt) * schritt, my = Math.Round(y / schritt) * schritt, h = weit * hoehe / breite; aus = new(mx - weit / 2, my - h / 2, weit, h, breite, hoehe); schluessel += string.Create(Fest, $"/{mx:0}/{my:0}");
        }
        else aus = Kartenausschnitt.Um(p.Min(q => q.X), p.Min(q => q.Y), p.Max(q => q.X), p.Max(q => q.Y), breite, hoehe, .1);
        bild = aus with { Px = px, Py = py }; if (_reliefs.Count > 60) _reliefs.Clear(); _reliefs[schluessel] = (k, bild); JsonArray P((double X, double Y) q) => new(Math.Round(q.X, 1), Math.Round(q.Y, 1)); (double X, double Y) Im(double km) { var (x, y) = k.Lage(km); return aus.Im(x, y); } bool Drin((double X, double Y) q, double rand = 0) => q.X >= rand && q.Y >= rand && q.X <= breite - rand && q.Y <= hoehe - rand;
        JsonArray Weg(double von, double bis) { var l = new List<(double X, double Y)>(); int n = nah ? 1200 : Stuecke; for (int i = 0; i <= n; i++) { double km = von + (bis - von) * i / n; var q = Im(km); if (l.Count == 0 || i == n || Math.Abs(q.X - l[^1].X) + Math.Abs(q.Y - l[^1].Y) >= 1.5) if (!nah || Drin(q, -120)) l.Add(q); } return Liste(l.Select(q => (JsonNode?)P(q))); }
        // Namen, die übereinander lägen, fallen weg. Start und Ziel kommen zuerst, dann der Nachschub
        var belegt = new List<(double X0, double Y0, double X1, double Y1)>(); if (hier is { } da && Im(da) is var ich) belegt.Add((ich.X - 14, ich.Y - 14, ich.X + 14, ich.Y + 14)); belegt.Add((0, hoehe - 46, 210, hoehe)); if (kannNah) belegt.Add((breite - 330, 0, breite, 64)); var orte = new List<JsonNode?>(); var schon = new List<(double X, double Y)>();
        foreach (var o in k.Orte.Where(o => o.GibtEs(jahr)).OrderBy(o => o.Art switch { "ziel" => 0, "start" => 1, "depot" => 2, "punkt" => 3, _ => 4 }).ThenBy(o => o.Km))
        {
            var q = Im(o.Km); if (!Drin(q, 6) || schon.Any(z => Math.Abs(z.X - q.X) + Math.Abs(z.Y - q.Y) < 9)) continue; schon.Add(q); string name = Kartenname(k, o.Name); double w = name.Length * 7.7 + 12; string seite = "";
            foreach (var (s, x0, y0) in new[] { ("rechts", q.X + 10, q.Y - 11), ("links", q.X - 10 - w, q.Y - 11), ("oben", q.X - w / 2, q.Y - 32), ("unten", q.X - w / 2, q.Y + 10) }) { if (x0 < 4 || y0 < 4 || x0 + w > breite - 4 || y0 + 22 > hoehe - 4 || belegt.Any(b => x0 < b.X1 && x0 + w > b.X0 && y0 < b.Y1 && y0 + 22 > b.Y0)) continue; seite = s; belegt.Add((x0, y0, x0 + w, y0 + 22)); break; }
            belegt.Add((q.X - 7, q.Y - 7, q.X + 7, q.Y + 7)); orte.Add(new JsonObject { ["x"] = Math.Round(q.X, 1), ["y"] = Math.Round(q.Y, 1), ["name"] = seite.Length == 0 ? "" : name, ["seite"] = seite, ["art"] = o.Art is "station" ? "punkt" : o.Art });
        }
        double platz = aus.MeterJePunkt * 150 / 1000 * Fmt.Km(1), mal = Math.Pow(10, Math.Floor(Math.Log10(platz))); double rund = platz / mal >= 5 ? 5 * mal : platz / mal >= 2 ? 2 * mal : mal;
        var r = new JsonObject
        {
            ["bild"] = schluessel, ["breite"] = breite, ["hoehe"] = hoehe, ["linie"] = Weg(0, k.LaengeKm), ["gegangen"] = weitester <= 0 ? new JsonArray() : Weg(0, Math.Min(weitester, k.LaengeKm)), ["orte"] = Liste(orte), ["hier"] = hier is { } hk && Drin(Im(hk)) ? P(Im(hk)) : new JsonArray(), ["tagesziel"] = tagesziel is { } tz && hier is { } hh && Math.Abs(tz - hh) > .01 && Drin(Im(tz), 8) ? P(Im(tz)) : new JsonArray(),
            ["massstab"] = new JsonObject { ["breite"] = Math.Round(rund / Fmt.Km(1) * 1000 / aus.MeterJePunkt, 1), ["text"] = Fmt.Strecke(rund / Fmt.Km(1)) }, ["nah"] = nah, ["kann_nah"] = kannNah,
        };
        return r;
    }

    // ---- Ende -----------------------------------------------------------------------------------------------------------------------------------------------------

    /// <summary>Wer noch unterwegs ist, geht ohne den Spieler zu Ende, dann steht der Bericht fest.</summary>
    private string BeendeAbenteuer()
    {
        var t = _kern.Abenteuer!; var g = Meine(t); int tage = Math.Max(1, t.TagNr - (g.Aktiv ? 0 : 1)); var tag = t.Heute; for (int i = 0; i < 4000 && !t.Fertig; i++) t.Tag(); var ich = _kern.Koerper(_t.Ich); bool tot = ich.Tot; var alle = _t.Leute.Where(n => _kern.Kartei.Finde(n) is not null).ToArray();
        var b = new Abenteuerbericht
        {
            Km = As.Weitester, Ganz = t.Karte.LaengeKm, Tage = t.AmZiel.TryGetValue(_t.Ich, out var an) ? an.DayNumber - t.Beginn.DayNumber + 1 : tage, Gerettet = t.Gruppen.Where(x => x.Stand == Abenteuerstand.Gerettet).SelectMany(x => x.Leute).Where(l => l.Lebt).Select(l => l.Nummer).ToList(),
            Ausgang = tot ? "szene.ausgang_tot" : g.Stand switch { Abenteuerstand.AmZiel => alle.Any(n => _kern.Koerper(n).Tot) ? "seite.bericht_am_ziel_ohne" : "seite.bericht_am_ziel", Abenteuerstand.Gerettet => "seite.bericht_geholt", _ => alle.Any(n => _kern.Koerper(n).Tot) ? "seite.bericht_aufgegeben_ohne" : "seite.bericht_aufgegeben" },
            Tot = alle.Where(n => _kern.Koerper(n).Tot).Select(n => new Leidender(n, new() { Koerpertexte.Schluessel(_kern.Koerper(n).Ursache) }, t.Tode.TryGetValue(n, out var td) ? td.Tag : null, td.Uhr, td.Km)).ToList(),
            Verletzt = alle.Select(n => new Leidender(n, _kern.Koerper(n).Leiden.Where(l => Szenen.Szenenfolge.StehtImBericht(l.Art)).Select(l => Koerpertexte.Schluessel(l.Art)).Distinct().ToList())).Where(x => x.Was.Count > 0).ToList(),
        };
        if (_kern.BeendeAbenteuer().FirstOrDefault(w => w.Kletterer == _t.Ich) is { } w)
        {
            foreach (var r in w.Leistungen.SelectMany(l => l.Gipfel).SelectMany(x => x.Rekorde).Where(r => r.Zaehlt)) b.Neu.Add((r.Art, r.Stufe) switch { (Rekordart.Berg, Rekordstufe.Erster) => "seite.bericht_erster", (Rekordart.Berg, _) => "seite.bericht_zweiter", (Rekordart.Winter, _) => "seite.bericht_winter", (Rekordart.Zeit, _) => "seite.bericht_schnellster", _ => "seite.bericht_allein" });
            (b.Ansehen, b.Ruhm) = (w.Ansehen, w.Ruhm);
        }
        if (InKarriere) _z.Ergebnis = new Zwischenergebnis { Oben = t.AmZiel.Keys.Order().ToList(), Gipfeltag = t.AmZiel.Count > 0 ? t.AmZiel.Values.Min() : null };
        As.Bericht = b; As.Gefragt = false; _t.Bericht = new Tourbericht { Tag = tag }; _t.Laeuft = _t.Unterwegs = false; _t.Frage = ""; return Seitennamen.Bericht;
    }

    private JsonObject Abenteuerberichtseite()
    {
        var k = Karte; return new JsonObject { ["titel"] = Abenteuertitel, ["zeit"] = Fmt.MonatJahr(_t.Beginn.Month, _t.Beginn.Year), ["karte"] = false, ["geschichte"] = InKarriere, ["taufe"] = new JsonObject(), ["nochmal"] = new JsonArray(), ["danach"] = new JsonObject(), ["abenteuer"] = true, ["relief"] = Relief(k, 716, 640, _z.Jahr, null, As.Bericht!.Km, null, false), ["zeilen"] = Liste(Abenteuerzeilen(k)) };
    }
    private List<JsonNode?> Abenteuerzeilen(Abenteuerkarte k)
    {
        var b = As.Bericht!; string Wer(int n) => n == _t.Ich ? T("szene.du") : (Rufname(n) is { Length: > 0 } wie ? wie : "?"); string Leid(Leidender l) => T("szene.wer_was", ("wer", Wer(l.Wer)), ("was", string.Join(", ", l.Was.Select(x => T(x)))));
        var z = new List<JsonNode?> { Paar(T("szene.bericht_ausgang"), T(b.Ausgang), b.Ausgang == "szene.ausgang_tot" ? "achtung" : b.Ausgang.StartsWith("seite.bericht_am_ziel", StringComparison.Ordinal) ? "ok" : ""), Paar(T("seite.bericht_strecke"), T("seite.bericht_strecke_von", ("km", Fmt.Zahl(Fmt.Km(b.Km))), ("ganz", Fmt.Strecke(b.Ganz)))), Paar(T("szene.bericht_dauer"), Tage(b.Tage)) };
        if (b.Gerettet.Count > 0) z.Add(Paar(T("seite.bericht_gerettet"), string.Join(", ", b.Gerettet.Select(Wer)))); z.Add(Paar(T("szene.bericht_verletzt"), b.Verletzt.Count == 0 ? T("szene.niemand") : string.Join("; ", b.Verletzt.Select(Leid)))); foreach (var x in b.Tot) z.Add(Paar(T("szene.bericht_tot"), x.Tag is { } am ? T("szene.wer_was", ("wer", Wer(x.Wer)), ("was", T("seite.bericht_tod_abenteuer", ("was", string.Join(", ", x.Was.Select(w => T(w)))), ("tag", Fmt.TagMonat(Formate.Gerundet(am, x.Uhr).Tag)), ("uhr", Fmt.Uhr(Formate.Gerundet(am, x.Uhr).Stunde)), ("strecke", Fmt.Strecke(x.Km))))) : Leid(x), "achtung")); foreach (string n in b.Neu) z.Add(Paar(T("wert.neues"), T(n), "ok"));
        if (b.Ansehen is { } a) z.Add(Paar(T("wert.ansehen"), Fmt.Zahl(a))); if (b.Ruhm is { } r) z.Add(Paar(T("wert.ruhm"), Fmt.Zahl(r)));
        return z;
    }
    private JsonObject Abenteuertagebuch() { var k = Karte; return new JsonObject { ["titel"] = Abenteuertitel, ["art"] = "tagebuch", ["teile"] = Liste(As.Tagebuch.GroupBy(s => s.Tag).Select(g => new JsonObject { ["titel"] = Fmt.Tag(g.Key), ["zeilen"] = Liste(g.Select(s => new JsonObject { ["links"] = Fmt.Uhr((int)s.Uhr % 24), ["rechts"] = Abenteuererzaehler.Lies(_kern, k, s) })) })) }; }

    /// <summary>Die offene Frage steht im Spielstand. Nur in Ständen von früher fehlt sie, dann stellt der Kern sie noch einmal.</summary>
    private void StelleFrageWieder() { if (Ab is { Frage: null } t && As.Gefragt) { var wie = t.Wasserwahl; t.Wasserwahl = Wasserwahl.Fragen; t.Tag(As.Wunsch); t.Wasserwahl = wie;      // die Frage stand schon da, auch wenn er danach umgestellt hat
            t.Ereignisse.Clear(); As.Gefragt = t.Frage is not null; } }
}
