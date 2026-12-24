using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace MountainMaster.Kern.Seiten.Beispiel;

/// <summary>
/// Feste Beispielwerte hinter allen Seiten (S6). Man kann alles durchklicken, aber hier steht keine Spielregel: Leute, Punkte, Routen und Gewichte
/// kommen aus beispiel.json. Diese Klasse wird Stück für Stück durch die Stränge S1 bis S5 ersetzt, die Seiten bleiben, wie sie sind.
/// </summary>
public sealed partial class Beispielwerte : ISeitenwerte
{
    private static readonly string[] Farben = { "blau", "rost", "moos", "ocker" };

    private readonly Spielkern _kern;
    private readonly Vorgaben _v = Vorgabedatei.Lies<Vorgaben>("beispiel.json");
    private readonly Kopfangaben _kopf;
    private Zustand _z = new();

    public Beispielwerte(Spielkern kern)
    {
        _kern = kern;
        _kopf = new Kopfangaben(_v);
        NeueTour();
    }

    public void Bereite()
    {
        _kopf.Bereite();
        PasseFrisurenAn();
    }

    // ---- Kleine Helfer ----------------------------------------------------------------------------------------------------

    private Zufall W => _kern.Wuerfel;
    private Formate Fmt => _kern.Formate;
    private string T(string schluessel, params (string, object)[] werte) => _kern.Texte.Hole(schluessel, werte);
    /// <summary>Ein Schlüssel wird zum Text, ein Eigenname bleibt, wie er ist.</summary>
    private string N(string name) => _kern.Texte.Gibt(name) ? T(name) : name;
    /// <summary>Mitten im Satz schreibt man auf Englisch klein, auf Deutsch bleibt es, wie es ist.</summary>
    private string ImSatz(string text) => _kern.Texte.Sprache == Texte.Grundsprache ? text.ToLowerInvariant() : text;
    private static int Kreis(int wert, int richtung, int zahl) => zahl == 0 ? 0 : ((wert + Math.Sign(richtung)) % zahl + zahl) % zahl;
    private int Wurf(int zahl) => (int)W.RandInt(0, zahl - 1);
    private static JsonArray Liste(IEnumerable<JsonNode?> x) => new(x.ToArray());

    private JsonObject Zeile(string id, string name, string wert, int moeglich = 2) =>
        new() { ["id"] = id, ["name"] = T(name), ["wert"] = wert, ["frei"] = moeglich > 1 };

    private static T Kopie<T>(T x) => JsonSerializer.Deserialize<T>(JsonSerializer.Serialize(x))!;

    // ---- Spielstand -------------------------------------------------------------------------------------------------------

    public JsonObject Stand() => new() { ["vorher"] = JsonSerializer.SerializeToNode(_z), ["tour"] = JsonSerializer.SerializeToNode(_t) };

    public void Uebernehme(JsonObject stand)
    {
        var (z, t) = (_z, _t);
        try
        {
            _z = stand["vorher"].Deserialize<Zustand>() ?? throw new FormatException("vorher");
            _t = stand["tour"].Deserialize<Tourstand>() ?? new Tourstand();
            if (_z.Teams.Count == 0 || _z.Teams[0].Leute.Count == 0) throw new FormatException("teams");
            ZeigeAlles();
        }
        catch { (_z, _t) = (z, t); throw; }
    }

    /// <summary>Rechnet alle Seiten einmal durch. Passt eine Nummer im Spielstand nicht, fällt es hier beim Laden auf und nicht erst beim Klicken.</summary>
    private void ZeigeAlles()
    {
        Ziel(); Team(); Packliste(); Profil();
        if (_z.Neu is not null) { Heimat(); Aussehen(); Talent(); Charakter(); }
        if (_t.Bericht.Length > 0) Bericht();
        if (!_t.Laeuft) return;
        Expedition(); Planung();
        if (_t.Szene.Length > 0) AmBerg();
    }

    public bool EndgueltigerTod => _z.EndgueltigerTod;

    public void NeueTour()
    {
        var s = _v.Start;
        _z = new Zustand { Gebiet = s.Gebiet, Berg = s.Berg, Ausgangspunkt = s.Ausgangspunkt, Jahr = s.Jahr, Monat = s.Monat, Route = s.Route, Stil = s.Stil, EndgueltigerTod = true, Weltsaat = Saat(), Teams = { new TeamStand { Leute = Kopie(s.Team) } } };
        _t = new Tourstand();
        NeuPacken();
    }

    // ---- Wo und wann ------------------------------------------------------------------------------------------------------

    private GebietVorgabe Gebiet => _v.Gebiete[_z.Gebiet];

    /// <summary>Die Routen, die es bis zum gewählten Jahr gab (P323).</summary>
    private List<RouteVorgabe> Routen(int berg) => Gebiet.Berge[berg].Routen.Where(r => r.Jahr <= _z.Jahr).ToList();

    private RouteVorgabe RouteVon(int berg, int route) { var r = Routen(berg); return r[Math.Min(route, r.Count - 1)]; }

    public JsonObject Ziel()
    {
        var g = Gebiet;
        var b = g.Berge[_z.Berg];
        var r = RouteVon(_z.Berg, _z.Route);
        return new JsonObject
        {
            ["zeilen"] = Liste(new[]
            {
                Zeile("gebiet", "seite.ziel_gebiet", N(g.Name), _v.Gebiete.Count),
                Zeile("berg", "seite.ziel_berg", N(b.Name), g.Berge.Count),
                Zeile("start", "seite.ziel_start", N(g.Start[_z.Ausgangspunkt]), g.Start.Count),
                Zeile("jahr", "seite.ziel_jahr", _z.Jahr.ToString()),
                Zeile("monat", "seite.ziel_monat", Fmt.Monat(_z.Monat)),
                Zeile("route", "seite.ziel_route", Zielroute, Routen(_z.Berg).Count),
                Zeile("stil", "seite.ziel_stil", N(g.Stil[_z.Stil]), g.Stil.Count),
                Zeile("seil", "seite.ziel_seil", T(_z.OhneSeil ? "seite.bsp_ohne_seil" : "seite.bsp_mit_seil"), Allein ? 2 : 1),
                Zeile("tempo", "seite.ziel_tempo", T(Tempi[_z.Tempo]), Tempi.Length),
                Zeile("frei", "seite.ziel_frei", T(_z.Frei ? "seite.bsp_ja" : "seite.bsp_nein")),
                Zeile("tod", "seite.ziel_tod", T(_z.EndgueltigerTod ? "seite.bsp_tod_endgueltig" : "seite.bsp_tod_frei")),
            }),
            ["titel"] = T("seite.bsp_berg_route", ("berg", N(b.Name)), ("route", Zielroute)),
            ["zeit"] = Fmt.MonatJahr(_z.Monat, _z.Jahr),
            ["bild"] = r.Bild ?? b.Bild,
            ["karte"] = Berg3D is not null,
        };
    }

    public void ZielAendern(string zeile, int richtung)
    {
        if (zeile is "gebiet" or "berg" or "route" || zeile == "jahr" && _z.Linien.Gewaehlt is { Eigene: false }) _z.Linien.Gewaehlt = null;
        switch (zeile)
        {
            case "gebiet": SetzeGebiet(Kreis(_z.Gebiet, richtung, _v.Gebiete.Count)); break;
            case "berg": _z.Berg = Kreis(_z.Berg, richtung, Gebiet.Berge.Count); _z.Route = 0; break;
            case "start": _z.Ausgangspunkt = Kreis(_z.Ausgangspunkt, richtung, Gebiet.Start.Count); break;
            case "jahr":
                string vorher = RouteVon(_z.Berg, _z.Route).Name;
                _z.Jahr = _v.Jahre[0] + Kreis(_z.Jahr - _v.Jahre[0], richtung, _v.Jahre[1] - _v.Jahre[0] + 1);
                _z.Route = Math.Max(0, Routen(_z.Berg).FindIndex(r => r.Name == vorher));   // die Route bleibt, wenn es sie in diesem Jahr schon gibt
                PasseFrisurenAn();
                break;
            case "monat": _z.Monat = 1 + Kreis(_z.Monat - 1, richtung, 12); break;
            case "route": _z.Route = Kreis(_z.Route, richtung, Routen(_z.Berg).Count); break;
            case "stil": _z.Stil = Kreis(_z.Stil, richtung, Gebiet.Stil.Count); PasseSeilAn(); break;
            case "seil": if (Allein) { _z.OhneSeil = !_z.OhneSeil; PasseSeilAn(); } break;
            case "tempo": _z.Tempo = Kreis(_z.Tempo, richtung, Tempi.Length); break;
            case "frei": _z.Frei = !_z.Frei; if (!_z.Frei) _z.OhneSeil = false; break;      // ohne Seil heißt immer frei, nimmt man das heraus, wird normales Allein daraus (P126)
            case "tod": _z.EndgueltigerTod = !_z.EndgueltigerTod; break;
        }
    }

    private static readonly string[] Tempi = { "seite.bsp_tempo_vorsichtig", "seite.bsp_tempo_normal", "seite.bsp_tempo_schnell" };
    private bool Allein => Gebiet.Stil[_z.Stil] == "seite.bsp_stil_allein";

    /// <summary>Nur allein geht man ohne Seil, und ohne Seil ist es immer frei (P126).</summary>
    private void PasseSeilAn()
    {
        if (!Allein) _z.OhneSeil = false;
        if (_z.OhneSeil) _z.Frei = true;
    }

    private void SetzeGebiet(int g)
    {
        _z.Gebiet = g;
        _z.Berg = _z.Ausgangspunkt = _z.Route = _z.Stil = 0;
        PasseSeilAn();
        foreach (var t in _z.Teams) t.Berg = t.Route = 0;
    }

    public void ZielWuerfeln()
    {
        _z.Linien.Gewaehlt = null;
        SetzeGebiet(Wurf(_v.Gebiete.Count));
        _z.Jahr = (int)W.RandInt(_v.Jahre[0], _v.Jahre[1]);
        _z.Monat = (int)W.RandInt(1, 12);
        _z.Berg = Wurf(Gebiet.Berge.Count);
        _z.Route = Wurf(Routen(_z.Berg).Count);
        _z.Ausgangspunkt = Wurf(Gebiet.Start.Count);
        _z.Stil = Wurf(Gebiet.Stil.Count);
        PasseSeilAn();
        PasseFrisurenAn();
    }

    // ---- Leute ------------------------------------------------------------------------------------------------------------

    private string Ort(Person p) => N(_v.Laender[p.Land].Orte[p.Ort]);
    private static string Name(Person p) => (p.Vorname + " " + p.Nachname).Trim();

    private JsonElement? Frisurform(Person p) =>
        AlleFrisuren().Where(f => f.Name == p.Aussehen.Haar && f.Frau == p.Frau).Select(f => (JsonElement?)f.Form).FirstOrDefault();

    /// <summary>Frisuren stehen mit ihren Jahrzehnten in daten/gesichter.json (P325). Fehlt die Datei, gibt es keine Auswahl.</summary>
    private IEnumerable<(string Name, bool Frau, string[] Jahrzehnte, JsonElement Form)> AlleFrisuren()
    {
        if (_kern.Daten is not { } d || !d.Hat("gesichter")) yield break;
        foreach (var f in d["gesichter"].GetProperty("frisuren").EnumerateArray())
            yield return (f.GetProperty("name").GetString()!, f.GetProperty("wer").GetString() == "frau", f.GetProperty("jahrzehnte").EnumerateArray().Select(x => x.GetString()!).ToArray(), f.GetProperty("form"));
    }

    private List<string> Frisuren(bool frau)
    {
        string jz = Kopfangaben.Jahrzehnt(_z.Jahr).ToString();
        return AlleFrisuren().Where(f => f.Frau == frau && f.Jahrzehnte.Contains(jz)).Select(f => f.Name).ToList();
    }

    /// <summary>Gibt es eine Frisur im gewählten Jahrzehnt nicht, bekommt die Person die erste, die es gibt.</summary>
    private void PasseFrisurenAn()
    {
        foreach (var p in _z.Teams.SelectMany(t => t.Leute))
            if (Frisuren(p.Frau) is { Count: > 0 } l && !l.Contains(p.Aussehen.Haar)) p.Aussehen.Haar = l[0];
    }

    private JsonObject Gesicht(Person p, int? jahr = null) => _kopf.Kopf(p, jahr ?? _z.Jahr, Frisurform(p));

    private JsonArray Faehigkeitsliste(Person p) =>
        Liste(_v.Faehigkeiten.Select((f, i) => new JsonObject { ["name"] = T(f.Name), ["wert"] = p.F[i].ToString() }));

    // ---- Team -------------------------------------------------------------------------------------------------------------

    private TeamStand Gezeigt => _z.Teams[_z.GezeigtesTeam];

    public JsonObject Team()
    {
        var t = Gezeigt;
        bool eigenes = _z.GezeigtesTeam == 0;
        int leeres = _z.Teams.FindIndex(x => x.Leute.Count == 0);
        return new JsonObject
        {
            ["teams"] = Liste(_z.Teams.Count < 2 ? Array.Empty<JsonNode?>() : _z.Teams.Select((_, i) => (JsonNode?)JsonValue.Create(i == 0 ? T("seite.bsp_eigenes_team") : T("seite.bsp_team_nr", ("nr", i + 1))))),
            ["gezeigt"] = _z.GezeigtesTeam,
            ["ziel"] = eigenes ? new JsonArray() : Liste(new[]
            {
                Zeile("berg", "seite.ziel_berg", N(Gebiet.Berge[t.Berg].Name), Gebiet.Berge.Count),
                Zeile("route", "seite.ziel_route", N(RouteVon(t.Berg, t.Route).Name), Routen(t.Berg).Count),
            }),
            ["leute"] = Liste(t.Leute.Select((p, i) => new JsonObject
            {
                ["nr"] = i,
                ["name"] = Name(p),
                ["wer"] = eigenes && i == 0 ? T("seite.bsp_du", ("alter", p.Alter), ("ort", Ort(p))) : T("seite.bsp_alter_ort", ("alter", p.Alter), ("ort", Ort(p))),
                ["woher"] = p.Woher switch
                {
                    "vorlage" => T("seite.bsp_aus_vorlage", ("vorlage", ImSatz(T(_v.Vorlagen[p.Vorlage].Name)))),
                    "gewuerfelt" => T("seite.bsp_gewuerfelt"),
                    _ => T("seite.bsp_selbst_erstellt"),
                },
                ["ich"] = eigenes && i == 0,
                ["werte"] = Faehigkeitsliste(p),
                ["gesicht"] = Gesicht(p),
            })),
            ["vorlage"] = T(_v.Vorlagen[_z.Vorlage].Name),
            ["kann_weiter"] = leeres < 0,
            ["grund"] = leeres < 0 ? "" : T("seite.bsp_team_leer", ("nr", leeres + 1)),
        };
    }

    public void TeamZeigen(int team) { if (team >= 0 && team < _z.Teams.Count) _z.GezeigtesTeam = team; }

    public void TeamDazu()
    {
        _z.Teams.Add(new TeamStand { Berg = _z.Berg });
        _z.GezeigtesTeam = _z.Teams.Count - 1;
    }

    public void TeamWeg()
    {
        if (_z.GezeigtesTeam == 0) return;
        _z.Teams.RemoveAt(_z.GezeigtesTeam);
        _z.GezeigtesTeam = 0;
    }

    public void TeamWuerfeln()
    {
        var t = Gezeigt;
        bool eigenes = _z.GezeigtesTeam == 0;
        var ich = eigenes ? t.Leute[0] : null;
        t.Leute.Clear();
        if (ich is not null) t.Leute.Add(ich);
        for (int i = (int)W.RandInt(1, 3); i > 0; i--) GewuerfeltDazu();
        if (!eigenes) { t.Berg = Wurf(Gebiet.Berge.Count); t.Route = Wurf(Routen(t.Berg).Count); }
        if (eigenes) NeuPacken();
    }

    public void TeamZielAendern(string zeile, int richtung)
    {
        var t = Gezeigt;
        if (zeile == "berg") { t.Berg = Kreis(t.Berg, richtung, Gebiet.Berge.Count); t.Route = 0; }
        else if (zeile == "route") t.Route = Kreis(t.Route, richtung, Routen(t.Berg).Count);
    }

    public void VorlageAendern(int richtung) => _z.Vorlage = Kreis(_z.Vorlage, richtung, _v.Vorlagen.Count);

    public void AusVorlage() => Dazu(Gewuerfelte("vorlage", _z.Vorlage));
    public void GewuerfeltDazu() => Dazu(Gewuerfelte("gewuerfelt", Wurf(_v.Vorlagen.Count)));

    private void Dazu(Person p)
    {
        Gezeigt.Leute.Add(p);
        if (_z.GezeigtesTeam == 0) NeuPacken();
    }

    public void PersonWeg(int nr)
    {
        if (nr < 0 || nr >= Gezeigt.Leute.Count || (nr == 0 && _z.GezeigtesTeam == 0)) return;   // sich selbst kann man nicht wegschicken
        Gezeigt.Leute.RemoveAt(nr);
        if (_z.GezeigtesTeam == 0) NeuPacken();
    }

    private Person Gewuerfelte(string woher, int vorlage)
    {
        var p = new Person { Woher = woher, Vorlage = vorlage, Frau = W.Random() < .25, Alter = (int)W.RandInt(vorlage == _v.Vorlagen.Count - 1 ? 25 : 20, 40), Farbe = Farben[_z.Teams.Sum(t => t.Leute.Count) % Farben.Length] };
        WuerfleHeimat(p);
        WuerfleName(p);
        WuerfleAussehen(p);
        p.Schwerpunkt = Wurf(_v.Schwerpunkte.Count);
        p.Talent = Math.Min(vorlage + 1, _v.Talente.Count - 1);
        int stufe = _v.Vorlagen[vorlage].Stufe;
        var oben = _v.Schwerpunkte[p.Schwerpunkt].Oben;
        p.F = _v.Faehigkeiten.Select(f => oben.Contains(f.Id) ? stufe : Math.Max(1, stufe - 2)).ToArray();   // P323
        WuerfleCharakter(p);
        return p;
    }

    // ---- Neuer Kletterer --------------------------------------------------------------------------------------------------

    private Person Neu => _z.Neu ??= NeuePerson();

    private Person NeuePerson()
    {
        var p = new Person { Farbe = Farben[_z.Teams.Sum(t => t.Leute.Count) % Farben.Length], Schwerpunkt = 0, Talent = 2 };
        WuerfleName(p);
        p.Aussehen = new Aussehen { Gesicht = Wurf(30), Haar = Frisuren(false).FirstOrDefault() ?? "" };
        VerteilePunkte(p);
        return p;
    }

    public void NeuBeginnen() { _z.Neu = NeuePerson(); _z.NeuNummer = -1; }

    public void NeuBearbeiten()
    {
        if (_z.ProfilNummer >= Gezeigt.Leute.Count) _z.GezeigtesTeam = _z.ProfilNummer = 0;   // die Person ist inzwischen weg, dann gilt man selbst
        _z.Neu = Kopie(Gezeigt.Leute[_z.ProfilNummer]);
        _z.NeuNummer = _z.ProfilNummer;
        _z.Neu.Alter = Math.Clamp(_z.Neu.Alter, _v.Alter[0], _v.Alter[1]);
        if (!Punktestufen(_z.Neu).Contains(_z.Neu.Punkte)) _z.Neu.Punkte = Punktestufen(_z.Neu)[^1];
        KuerzePunkte(_z.Neu);
    }

    public void NeuFertig()
    {
        if (_z.Neu is not { } p) return;
        p.Woher = "selbst";
        if (_z.NeuNummer >= 0 && _z.NeuNummer < Gezeigt.Leute.Count) Gezeigt.Leute[_z.NeuNummer] = p;
        else { Gezeigt.Leute.Add(p); if (_z.GezeigtesTeam == 0) NeuPacken(); }
        _z.Neu = null;
        _z.NeuNummer = -1;
    }

    private JsonObject NeuWerte(JsonArray? zeilen = null)
    {
        var o = new JsonObject { ["name"] = Name(Neu), ["wer"] = T("seite.bsp_alter_aus", ("alter", Neu.Alter), ("ort", Ort(Neu))), ["gesicht"] = Gesicht(Neu) };
        if (zeilen is not null) o["zeilen"] = zeilen;
        return o;
    }

    public JsonObject Heimat() => NeuWerte(Liste(new[]
    {
        Zeile("land", "seite.heimat_land", N(_v.Laender[Neu.Land].Name), _v.Laender.Count),
        Zeile("ort", "seite.heimat_ort", Ort(Neu), _v.Laender[Neu.Land].Orte.Count),
        Zeile("alter", "seite.heimat_alter", Neu.Alter.ToString()),
    }));

    public void HeimatAendern(string zeile, int richtung)
    {
        var p = Neu;
        switch (zeile)
        {
            case "land": SetzeLand(p, Kreis(p.Land, richtung, _v.Laender.Count)); break;
            case "ort": p.Ort = Kreis(p.Ort, richtung, _v.Laender[p.Land].Orte.Count); break;
            case "alter":
                p.Alter = _v.Alter[0] + Kreis(p.Alter - _v.Alter[0], richtung, _v.Alter[1] - _v.Alter[0] + 1);
                if (!Punktestufen(p).Contains(p.Punkte)) { p.Punkte = Punktestufen(p)[^1]; KuerzePunkte(p); }
                break;
        }
    }

    /// <summary>Die Heimat schlägt das Aussehen und den Namen vor (P311).</summary>
    private void SetzeLand(Person p, int land)
    {
        bool anderer = _v.Laender[land].Typ != _v.Laender[p.Land].Typ;
        p.Land = land;
        p.Ort = 0;
        if (anderer) p.Aussehen.Typ = _v.Typen.FindIndex(t => t.Id == _v.Laender[land].Typ);
        WuerfleName(p);
    }

    private void WuerfleHeimat(Person p)
    {
        p.Land = Wurf(_v.Laender.Count);
        p.Ort = Wurf(_v.Laender[p.Land].Orte.Count);
        p.Aussehen.Typ = _v.Typen.FindIndex(t => t.Id == _v.Laender[p.Land].Typ);
    }

    public void HeimatWuerfeln()
    {
        WuerfleHeimat(Neu);
        WuerfleName(Neu);
        Neu.Alter = (int)W.RandInt(_v.Alter[0], _v.Alter[1]);
        if (!Punktestufen(Neu).Contains(Neu.Punkte)) { Neu.Punkte = Punktestufen(Neu)[^1]; KuerzePunkte(Neu); }
    }

    public JsonObject Aussehen()
    {
        var a = Neu.Aussehen;
        var frisuren = Frisuren(Neu.Frau);
        var z = new List<JsonNode?>
        {
            Zeile("typ", "seite.aussehen_typ", T(_v.Typen[a.Typ].Name), _v.Typen.Count),
            Zeile("gesicht", "seite.aussehen_gesicht", T("seite.bsp_nr_von", ("nr", a.Gesicht + 1), ("zahl", 30))),
            Zeile("haar", "seite.aussehen_haar", _v.Frisuren.TryGetValue(a.Haar, out var h) ? T(h) : "", frisuren.Count),
            Zeile("haarfarbe", "seite.aussehen_haarfarbe", T(_v.Haarfarben[a.Haarfarbe].Name), _v.Haarfarben.Count),
        };
        if (!Neu.Frau) z.Add(Zeile("bart", "seite.aussehen_bart", T(_v.Baerte[a.Bart].Name), _v.Baerte.Count));
        z.Add(Zeile("brille", "seite.aussehen_brille", T(_v.Brillen[a.Brille].Name), _v.Brillen.Count));
        z.Add(Zeile("kopf", "seite.aussehen_kopf", T(_v.Kopf[a.Kopf].Name), _v.Kopf.Count));
        var o = NeuWerte(Liste(z));
        o["frau"] = Neu.Frau;
        o["vorname"] = Neu.Vorname;
        o["nachname"] = Neu.Nachname;
        return o;
    }

    public void AussehenAendern(string zeile, int richtung)
    {
        var a = Neu.Aussehen;
        switch (zeile)
        {
            case "typ": a.Typ = Kreis(a.Typ, richtung, _v.Typen.Count); break;
            case "gesicht": a.Gesicht = Kreis(a.Gesicht, richtung, 30); break;
            case "haar": var f = Frisuren(Neu.Frau); if (f.Count > 0) a.Haar = f[Kreis(Math.Max(0, f.IndexOf(a.Haar)), richtung, f.Count)]; break;
            case "haarfarbe": a.Haarfarbe = Kreis(a.Haarfarbe, richtung, _v.Haarfarben.Count); break;
            case "bart": a.Bart = Kreis(a.Bart, richtung, _v.Baerte.Count); break;
            case "brille": a.Brille = Kreis(a.Brille, richtung, _v.Brillen.Count); break;
            case "kopf": a.Kopf = Kreis(a.Kopf, richtung, _v.Kopf.Count); break;
        }
    }

    private void WuerfleAussehen(Person p)
    {
        var a = p.Aussehen;
        a.Gesicht = Wurf(30);
        if (Frisuren(p.Frau) is { Count: > 0 } f) a.Haar = W.Choice(f);
        a.Haarfarbe = _v.Typen[a.Typ].Id == "europa" ? Wurf(_v.Haarfarben.Count) : 0;
        a.Bart = p.Frau || W.Random() < .67 ? 0 : Wurf(_v.Baerte.Count);
        a.Brille = W.Random() < .14 ? 1 : 0;
        a.Kopf = W.Random() < .67 ? 0 : Wurf(_v.Kopf.Count);
    }

    public void AussehenWuerfeln() => WuerfleAussehen(Neu);

    public void GeschlechtWaehlen(bool frau)
    {
        if (Neu.Frau == frau) return;
        Neu.Frau = frau;
        Neu.Aussehen.Bart = 0;
        Neu.Aussehen.Haar = Frisuren(frau).FirstOrDefault() ?? "";
        WuerfleName(Neu);
    }

    public void NameSchreiben(string vorname, string nachname)
    {
        static string Sauber(string s) => new string(s.Where(c => !char.IsControl(c)).ToArray()).Trim() is var t && t.Length > 24 ? t[..24] : t;
        if (Sauber(vorname).Length > 0) Neu.Vorname = Sauber(vorname);
        if (Sauber(nachname).Length > 0) Neu.Nachname = Sauber(nachname);
    }

    public void NameWuerfeln() => WuerfleName(Neu);

    /// <summary>Ein Name aus daten/namen.json, der im Team noch nicht vorkommt. Hat ein Nachname zwei Formen, ist die zweite für Frauen.</summary>
    private void WuerfleName(Person p)
    {
        if (_kern.Daten is not { } d || !d.Hat("namen")) return;
        var l = d["namen"].GetProperty("listen").GetProperty(_v.Laender[p.Land].Liste);
        for (int i = 0; i < 20; i++)
        {
            var vor = l.GetProperty(p.Frau ? "w" : "m");
            var nach = l.GetProperty("n");
            var n = nach[Wurf(nach.GetArrayLength())];
            p.Vorname = vor[Wurf(vor.GetArrayLength())].GetString()!;
            p.Nachname = n.ValueKind == JsonValueKind.Array ? n[p.Frau ? 1 : 0].GetString()! : n.GetString()!;
            if (!Gesperrt(Name(p)) && !_z.Teams.SelectMany(t => t.Leute).Any(q => q != p && Name(q) == Name(p))) return;
        }
    }

    /// <summary>Namen echter Bergsteiger kommen nicht vor, sie stehen in namen.json nur als Prüfzahl.</summary>
    private bool Gesperrt(string name)
    {
        string zahl = Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(name.ToLowerInvariant())))[..12];
        return (_gesperrt ??= _kern.Daten!["namen"].GetProperty("gesperrt").EnumerateArray().Select(x => x.GetString()!).ToHashSet()).Contains(zahl);
    }
    private HashSet<string>? _gesperrt;

    private int[] Punktestufen(Person p) => p.Alter < 20 ? _v.PunkteJung : _v.PunkteAb20;
    private int Uebrig(Person p) => p.Punkte - p.F.Sum(w => _v.Kosten[w]);
    private int Preis(Person p, int i) => p.F[i] >= 10 ? int.MaxValue : _v.Kosten[p.F[i] + 1] - _v.Kosten[p.F[i]];

    /// <summary>Nimmt am höchsten Wert weg, bis die Punkte reichen.</summary>
    private void KuerzePunkte(Person p)
    {
        while (Uebrig(p) < 0 && p.F.Max() > 1) p.F[Array.IndexOf(p.F, p.F.Max())]--;
    }

    private void VerteilePunkte(Person p)
    {
        p.F = Enumerable.Repeat(1, _v.Faehigkeiten.Count).ToArray();
        var oben = _v.Schwerpunkte[p.Schwerpunkt].Oben;
        var gewicht = _v.Faehigkeiten.Select(f => oben.Contains(f.Id) ? 3.0 : 1.0).ToList();
        var alle = Enumerable.Range(0, p.F.Length).ToList();
        for (int i = 0; i < 200 && Uebrig(p) > 0; i++)
        {
            int k = W.Choices(alle, gewicht)[0];
            if (Preis(p, k) <= Uebrig(p)) p.F[k]++;
        }
    }

    public JsonObject Talent()
    {
        var p = Neu;
        var o = NeuWerte(Liste(new[]
        {
            Zeile("talent", "seite.talent_talent", T(_v.Talente[p.Talent]), _v.Talente.Count),
            Zeile("schwerpunkt", "seite.talent_schwerpunkt", T(_v.Schwerpunkte[p.Schwerpunkt].Name), _v.Schwerpunkte.Count),
            Zeile("punkte", "seite.talent_punkte", p.Punkte.ToString(), Punktestufen(p).Length),
        }));
        o["faehigkeiten"] = Liste(_v.Faehigkeiten.Select((f, i) => new JsonObject { ["id"] = f.Id, ["name"] = T(f.Name), ["wert"] = p.F[i], ["mehr"] = Preis(p, i) <= Uebrig(p), ["weniger"] = p.F[i] > 1 }));
        o["uebrig"] = T(Uebrig(p) == 1 ? "seite.bsp_ein_punkt_uebrig" : "seite.bsp_punkte_uebrig", ("zahl", Uebrig(p)));
        return o;
    }

    public void TalentAendern(string zeile, int richtung)
    {
        var p = Neu;
        switch (zeile)
        {
            case "talent": p.Talent = Kreis(p.Talent, richtung, _v.Talente.Count); break;
            case "schwerpunkt": p.Schwerpunkt = Kreis(p.Schwerpunkt, richtung, _v.Schwerpunkte.Count); break;
            case "punkte":
                var s = Punktestufen(p);
                p.Punkte = s[Kreis(Math.Max(0, Array.IndexOf(s, p.Punkte)), richtung, s.Length)];
                KuerzePunkte(p);
                break;
        }
    }

    public void TalentWuerfeln()
    {
        Neu.Talent = Wurf(_v.Talente.Count);
        Neu.Schwerpunkt = Wurf(_v.Schwerpunkte.Count);
        Neu.Punkte = W.Choice(Punktestufen(Neu));
        VerteilePunkte(Neu);
    }

    public void FaehigkeitAendern(string id, int richtung)
    {
        int i = _v.Faehigkeiten.FindIndex(f => f.Id == id);
        if (i < 0) return;
        if (richtung > 0 && Preis(Neu, i) <= Uebrig(Neu)) Neu.F[i]++;
        else if (richtung < 0 && Neu.F[i] > 1) Neu.F[i]--;
    }

    // ---- Charakter ----------------------------------------------------------------------------------------------------------

    /// <summary>Die Kürzel aus daten/kuerzel.json. Die ersten 16 sind vom Körper, die übrigen vom Charakter.</summary>
    private List<string> Eigenschaften(bool koerper)
    {
        if (_kern.Daten is not { } d || !d.Hat("kuerzel")) return new();
        var alle = d["kuerzel"].GetProperty("eigenschaften").EnumerateObject().Select(e => e.Value.GetProperty("kuerzel").GetString()!).ToList();
        return koerper ? alle.Take(16).ToList() : alle.Skip(16).ToList();
    }

    private string EigenschaftName(string kuerzel) => _v.Eigenschaften.TryGetValue(kuerzel, out var n) ? T(n) : kuerzel;

    private bool Verboten(Person p, string e) => _v.Gegensaetze.Any(g => (g[0] == e && p.Eigenschaften.Contains(g[1])) || (g[1] == e && p.Eigenschaften.Contains(g[0])));

    public JsonObject Charakter()
    {
        var p = Neu;
        int von = _v.CharakterVonBis[0], bis = _v.CharakterVonBis[1];
        JsonObject Gruppe(bool koerper, string name, Func<int, string> stand, int hoechstens)
        {
            var alle = Eigenschaften(koerper);
            int n = p.Eigenschaften.Count(alle.Contains);
            return new JsonObject
            {
                ["name"] = T(name),
                ["stand"] = stand(n),
                ["eigenschaften"] = Liste(alle.Select(e =>
                {
                    bool an = p.Eigenschaften.Contains(e);
                    return new JsonObject { ["id"] = e, ["name"] = EigenschaftName(e), ["an"] = an, ["frei"] = an || (n < hoechstens && !Verboten(p, e)) };
                })),
            };
        }
        int gewaehlt = p.Eigenschaften.Count(Eigenschaften(false).Contains);
        var o = NeuWerte();
        o["gruppen"] = Liste(new[]
        {
            Gruppe(false, "seite.charakter_charakter", n => T("seite.bsp_von_bis", ("zahl", n), ("von", von), ("bis", bis)), bis),
            Gruppe(true, "seite.charakter_koerper", n => T("seite.bsp_hoechstens", ("zahl", n), ("bis", _v.KoerperHoechstens)), _v.KoerperHoechstens),
        });
        o["kann_weiter"] = gewaehlt >= von;
        o["grund"] = gewaehlt >= von ? "" : T("seite.bsp_noch_waehlen", ("zahl", von - gewaehlt));
        return o;
    }

    public void EigenschaftUmschalten(string id)
    {
        var p = Neu;
        if (p.Eigenschaften.Remove(id)) return;
        foreach (bool koerper in new[] { false, true })
        {
            var alle = Eigenschaften(koerper);
            if (alle.Contains(id) && !Verboten(p, id) && p.Eigenschaften.Count(alle.Contains) < (koerper ? _v.KoerperHoechstens : _v.CharakterVonBis[1])) p.Eigenschaften.Add(id);
        }
    }

    private void WuerfleCharakter(Person p)
    {
        p.Eigenschaften.Clear();
        foreach (var (koerper, zahl) in new[] { (false, (int)W.RandInt(_v.CharakterVonBis[0], _v.CharakterVonBis[1])), (true, (int)W.RandInt(0, _v.KoerperHoechstens)) })
        {
            var alle = Eigenschaften(koerper);
            for (int n = 0; n < zahl && alle.Count > 0;)
            {
                string e = W.Choice(alle);
                alle.Remove(e);
                if (!Verboten(p, e)) { p.Eigenschaften.Add(e); n++; }
            }
        }
    }

    public void CharakterWuerfeln() => WuerfleCharakter(Neu);

    // ---- Profil -------------------------------------------------------------------------------------------------------------

    public void ProfilWaehlen(int nr) { _t.ProfilVon = ""; if (nr >= 0 && nr < Gezeigt.Leute.Count) _z.ProfilNummer = nr; }

    public JsonObject Profil()
    {
        var p = ProfilPerson(out int jahr);
        JsonObject Gruppe(bool koerper, string name) => new()
        {
            ["name"] = T(name),
            ["eigenschaften"] = Liste(p.Eigenschaften.Where(Eigenschaften(koerper).Contains).Select(e => (JsonNode?)JsonValue.Create(EigenschaftName(e)))),
        };
        return new JsonObject
        {
            ["name"] = Name(p),
            ["wer"] = T("seite.bsp_alter_aus", ("alter", p.Alter), ("ort", Ort(p))),
            ["angaben"] = Liste(new[]
            {
                new JsonObject { ["name"] = T("seite.profil_talent"), ["wert"] = T(_v.Talente[p.Talent]) },
                new JsonObject { ["name"] = T("seite.profil_schwerpunkt"), ["wert"] = T(_v.Schwerpunkte[p.Schwerpunkt].Name) },
            }),
            ["gesicht"] = Gesicht(p, jahr),
            ["werte"] = Faehigkeitsliste(p),
            ["gruppen"] = Liste(new[] { Gruppe(false, "seite.charakter_charakter"), Gruppe(true, "seite.charakter_koerper") }),
            ["kann_aendern"] = !TourLaeuft,
        };
    }

    // ---- Packliste ----------------------------------------------------------------------------------------------------------

    public void NeuPacken()
    {
        if (_t.Laeuft) { TourNeuPacken(); return; }
        static List<Packteil> Teile(List<JsonElement> l) => l.Select(e => new Packteil { Name = e[0].GetString()!, Kg = e[1].GetDouble() }).ToList();
        int leute = _z.Teams[0].Leute.Count;
        _z.Packliste = Enumerable.Range(0, leute).Select(i => Teile(i == 0 ? _v.Packen.Erster : i == 1 ? _v.Packen.Zweiter : _v.Packen.Jeder)).Append(Teile(_v.Packen.Bleibt)).ToList();
    }

    private List<List<Packteil>> Gepackt => _t.Laeuft ? _t.Packliste : _z.Packliste;

    public JsonObject Packliste()
    {
        var leute = _t.Laeuft ? Tourleute.Select(Mensch).ToList() : _z.Teams[0].Leute;
        string ort = _t.Laeuft ? NS(Tour["liegenOrt"]) : N(Gebiet.Start[_z.Ausgangspunkt]);
        return new JsonObject
        {
            ["auf_tour"] = _t.Laeuft,
            ["spalten"] = Liste(Gepackt.Select((teile, i) =>
            {
                double kg = teile.Sum(t => t.Kg);
                bool person = i < leute.Count;
                var o = new JsonObject
                {
                    ["name"] = person ? Name(leute[i]) : T("seite.bsp_bleibt", ("ort", ort)),
                    ["gewicht"] = Fmt.Gewicht(kg),
                    ["zu_viel"] = person && kg > _v.Packen.ZuVielAbKg,
                    ["teile"] = Liste(teile.Select(t => new JsonObject { ["name"] = N(t.Name), ["gewicht"] = Fmt.Gewicht(t.Kg) })),
                };
                if (person) o["gesicht"] = Gesicht(leute[i], _t.Laeuft ? Tourjahr : null);
                return o;
            })),
        };
    }

    public void Verschieben(int von, int teil, int nach)
    {
        var p = Gepackt;
        if (von < 0 || von >= p.Count || nach < 0 || nach >= p.Count || von == nach || teil < 0 || teil >= p[von].Count) return;
        p[nach].Add(p[von][teil]);
        p[von].RemoveAt(teil);
    }
}
