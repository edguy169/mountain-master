using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace MountainMaster.Kern.Seiten.Beispiel;

public sealed class GruppeStand
{
    public string Ort { get; set; } = "";
    public List<string> Leute { get; set; } = new();
    public string Aufgabe { get; set; } = "ruhen";
    public bool Ruhig { get; set; }
}

/// <summary>Was auf der Tour schon passiert ist. Steht so im Spielstand.</summary>
public sealed class Tourstand
{
    public bool Laeuft { get; set; }
    /// <summary>wand (The Nose) oder everest, die zwei festen Beispiele</summary>
    public string Tour { get; set; } = "wand";
    /// <summary>Die Szene am Berg, leer solange die eigene Gruppe im Lager ist.</summary>
    public string Szene { get; set; } = "";
    public string Bericht { get; set; } = "";
    public int Tage { get; set; }
    public int Spielweise { get; set; }
    /// <summary>Die Nummern der Dinge unter Was jetzt, die noch offen sind.</summary>
    public List<int> Jetzt { get; set; } = new();
    public List<GruppeStand> Gruppen { get; set; } = new();
    public Dictionary<string, int> Plan { get; set; } = new();
    public List<string> Szenen { get; set; } = new();
    public string ProfilVon { get; set; } = "";
    // Was gerade über der Seite liegt
    public int MorgenGruppe { get; set; }
    public List<string> MorgenLeute { get; set; } = new();
    public string MorgenAufgabe { get; set; } = "";
    public bool MorgenRuhig { get; set; }
    /// <summary>ereignis, absagen oder die Zeile des Plans</summary>
    public string Frage { get; set; } = "";
    /// <summary>tagebuch oder vorraete</summary>
    public string Blatt { get; set; } = "";
    public List<List<Packteil>> Packliste { get; set; } = new();
    /// <summary>Der neue Weg, wenn man am Berg umgeplant hat.</summary>
    public Planlinie? Linie { get; set; }
}

/// <summary>Zwei feste Beispieltouren (beispiel_tour.json): The Nose für Yosemite und den Eiger, der Südsattel für den Everest. Nichts davon ist eine Spielregel.</summary>
public sealed partial class Beispielwerte
{
    private readonly JsonObject _touren = Vorgabedatei.Lies<JsonObject>("beispiel_tour.json");
    private Tourstand _t = new();

    public bool TourLaeuft => _t.Laeuft;

    // ---- Zugriff auf die feste Tour -------------------------------------------------------------------------------------------

    private JsonObject Tour => _touren["touren"]![_t.Tour]!.AsObject();
    private JsonObject? Szene => _t.Szene.Length == 0 ? null : Tour["szenen"]![_t.Szene]!.AsObject();
    private bool Expeditionstour => Tour["aufgaben"] is not null;
    private int Tourjahr => Tour["jahr"]!.GetValue<int>();
    private static string S(JsonNode? n) => n?.GetValue<string>() ?? "";
    private static int I(JsonNode? n) => n?.GetValue<int>() ?? 0;
    private string NS(JsonNode? n) => N(S(n));
    private static DateOnly Datum(JsonNode? n) => DateOnly.ParseExact(S(n), "yyyy-MM-dd", CultureInfo.InvariantCulture);
    private DateOnly Heute => Szene?["datum"] is JsonNode d ? Datum(d) : Datum(Tour["datum"]).AddDays(_t.Tage);
    private Person Mensch(string id) => (_menschen ??= _touren["leute"]!.AsObject().ToDictionary(p => p.Key, p => p.Value.Deserialize<Person>(Vorgabedatei.Optionen)!))[id];
    private Dictionary<string, Person>? _menschen;
    private List<string> Tourleute => Tour["leute"]!.AsArray().Select(S).ToList();
    private JsonObject Kopf(string id) => Gesicht(Mensch(id), Tourjahr);
    private JsonObject Zustand(JsonNode z) => new() { ["text"] = NS(z["text"]), ["art"] = S(z["art"]) };

    private Person ProfilPerson(out int jahr)
    {
        if (_t.Laeuft && _t.ProfilVon.Length > 0) { jahr = Tourjahr; return Mensch(_t.ProfilVon); }
        jahr = _z.Jahr;
        return Gezeigt.Leute.ElementAtOrDefault(_z.ProfilNummer) ?? _z.Teams[0].Leute[0];
    }

    // ---- Anfang und Ende ------------------------------------------------------------------------------------------------------

    public string TourStarten()
    {
        _t = new Tourstand { Laeuft = true, Tour = _z.Gebiet == 2 ? "everest" : "wand" };
        _t.Gruppen = Tour["gruppen"].Deserialize<List<GruppeStand>>(Vorgabedatei.Optionen)!;
        if (Expeditionstour) _t.Jetzt = Enumerable.Range(0, Tour["jetzt"]!.AsArray().Count).ToList();
        TourNeuPacken();
        return GeheZu(S(Tour["startSzene"]));
    }

    private string GeheZu(string szene)
    {
        _t.Szene = szene;
        if (szene.Length == 0) return Seitennamen.Expedition;
        _t.Szenen.Add(szene);
        return Seitennamen.AmBerg;
    }

    private string Beende(string bericht) { _t.Bericht = bericht; _t.Laeuft = false; return Seitennamen.Bericht; }

    /// <summary>Dorthin führt der Knopf Zurück auf der Packliste und der oberste Punkt im Menü links.</summary>
    public string TourSeite => _t.Szene.Length > 0 ? Seitennamen.AmBerg : Seitennamen.Expedition;

    // ---- Leiste oben und Menü links -------------------------------------------------------------------------------------------

    private void Rahmen(JsonObject o, string seite)
    {
        string wo, wetter, zeichen;
        if (Szene is { } s)
        {
            wo = T("seite.bsp_ort_hoehe", ("ort", NS(s["ort"])), ("hoehe", Fmt.Meter(I(s["hoehe"]))));
            wetter = T("seite.bsp_grad_wetter", ("grad", Fmt.Temperatur(I(s["grad"]))), ("wetter", NS(s["wetter"])));
            zeichen = S(s["zeichen"]);
        }
        else
        {
            var lager = Lager(EigeneGruppe.Ort);
            var w = Wetter(0);
            wo = T("seite.bsp_ort_hoehe", ("ort", NS(lager["name"])), ("hoehe", Fmt.Meter(I(lager["hoehe"]))));
            wetter = T("seite.bsp_grad_wetter", ("grad", Fmt.Temperatur(I(w[1]))), ("wetter", T(Wetterworte[S(w[2])])));
            zeichen = S(w[0]);
        }
        string ich = Tourleute[0];
        var zustand = Szene is null ? Zustand(Tour["zustaende"]![ich]!) : null;
        var seiten = new List<(string Id, string Name)>();
        if (_t.Szene.Length > 0) seiten.Add((Seitennamen.AmBerg, "seite.alle_nav_berg"));
        seiten.Add((Seitennamen.Expedition, "seite.alle_nav_expedition"));
        seiten.Add((Seitennamen.Planung, "seite.alle_nav_planung"));
        o["leiste"] = new JsonObject
        {
            ["datum"] = Fmt.Tag(Heute),
            ["uhr"] = Szene is { } sz ? T("seite.bsp_etwa_uhr", ("uhr", Fmt.Uhr(I(sz["uhr"])))) : "",
            ["ort"] = wo,
            ["wetter"] = wetter,
            ["zeichen"] = zeichen,
            ["zustand"] = zustand is null ? new JsonObject() : zustand,
            ["seiten"] = Liste(seiten.Select(x => new JsonObject { ["id"] = x.Id, ["name"] = T(x.Name), ["an"] = x.Id == seite })),
            ["name"] = Name(Mensch(ich)),
            ["gesicht"] = Kopf(ich),
        };
    }

    public void EigenesProfil() => _t.ProfilVon = Tourleute[0];

    // ---- Expedition -------------------------------------------------------------------------------------------------------------

    private static readonly Dictionary<string, string> Wetterworte = new() { ["ruhig"] = "seite.bsp_w_ruhig", ["windig"] = "seite.bsp_w_windig", ["sturm"] = "seite.bsp_w_sturm" };

    private JsonArray Wetter(int tage) { var w = Tour["wetter"]!.AsArray(); return w[(Heute.DayNumber - Datum(Tour["datum"]).DayNumber + tage) % w.Count]!.AsArray(); }
    private JsonObject Lager(string id) => Tour["berg"]!["lager"]!.AsArray().Select(l => l!.AsObject()).First(l => S(l["id"]) == id);
    private GruppeStand EigeneGruppe => _t.Gruppen.First(g => g.Leute.Contains(Tourleute[0]));
    private JsonObject Aufgabe(string id) => Tour["aufgaben"]!.AsArray().Select(a => a!.AsObject()).First(a => S(a["id"]) == id);

    public JsonObject Expedition()
    {
        var berg = Tour["berg"]!.AsObject();
        var weg = berg["weg"]!.AsArray();
        // Ist die eigene Gruppe am Berg, steht sie auf dem Weg und nicht im Lager
        var ich = Szene is null ? null : EigeneGruppe;
        int bis = Math.Max(I(berg["begangenBis"]), I(Szene?["weg"]));
        var hier = weg[I(Szene?["weg"])]!;
        var o = new JsonObject
        {
            ["kann_vorspulen"] = ich is null,
            ["jetzt"] = ich is not null ? Liste(new[] { new JsonObject { ["nr"] = AmBergNr, ["titel"] = NS(Szene!["titel"]), ["knoepfe"] = new JsonArray(T("seite.alle_nav_berg")) } }) : Liste(_t.Jetzt.Select(nr =>
            {
                var j = Tour["jetzt"]![nr]!;
                return new JsonObject { ["nr"] = nr, ["titel"] = NS(j["titel"]), ["knoepfe"] = Liste(j["knoepfe"]!.AsArray().Select(k => (JsonNode?)JsonValue.Create(NS(k!["name"])))) };
            })),
            ["berg"] = new JsonObject
            {
                ["titel"] = NS(Tour["titel"]),
                ["bild"] = S(berg["bild"]),
                ["begangen"] = Liste(weg.Take(bis + 1).Select(p => p!.DeepClone())),
                ["offen"] = Liste(weg.Skip(bis).Select(p => p!.DeepClone())),
                ["lager"] = Liste(berg["lager"]!.AsArray().Select(l =>
                {
                    bool steht = l!["steht"]?.GetValue<bool>() ?? false;
                    var da = _t.Gruppen.Where(g => g != ich && g.Ort == S(l["id"])).SelectMany(g => g.Leute);
                    return new JsonObject
                    {
                        ["name"] = NS(l["name"]), ["hoehe"] = Fmt.Meter(I(l["hoehe"])), ["x"] = I(l["x"]), ["y"] = I(l["y"]), ["dx"] = I(l["dx"]), ["dy"] = I(l["dy"]), ["steht"] = steht,
                        ["vorrat"] = steht && l["tage"] is not null ? EssenFuer(Math.Max(0, I(l["tage"]) - _t.Tage)) : "",
                        ["leute"] = Liste(da.Select(Kopf)),
                    };
                })),
                ["hier"] = ich is null ? new JsonObject() : new JsonObject { ["name"] = NS(Szene!["ort"]), ["hoehe"] = Fmt.Meter(I(Szene["hoehe"])), ["x"] = I(hier[0]), ["y"] = I(hier[1]), ["leute"] = Liste(ich.Leute.Select(Kopf)) },
                ["gipfel"] = new JsonObject { ["name"] = NS(berg["gipfel"]!["name"]), ["hoehe"] = Fmt.Meter(I(berg["gipfel"]!["hoehe"])), ["x"] = I(berg["gipfel"]!["x"]), ["y"] = I(berg["gipfel"]!["y"]), ["dx"] = I(berg["gipfel"]!["dx"]), ["dy"] = I(berg["gipfel"]!["dy"]) },
                ["karte"] = Berg3D is not null,
            },
            ["gruppen"] = Liste(_t.Gruppen.Select((g, i) => new JsonObject
            {
                ["nr"] = i,
                ["ort"] = g == ich ? NS(Szene!["ort"]) : NS(Lager(g.Ort)["name"]),
                ["leute"] = Liste(g.Leute.Select((p, nr) => MitZustand(p, nr, g == ich))),
                ["morgen"] = g == ich ? "" : NS(Aufgabe(g.Aufgabe)["name"]),
            })),
            ["wetterquelle"] = T("seite.bsp_vom_funk"),
            ["wetter"] = Liste(Enumerable.Range(1, 5).Select(n =>
            {
                var w = Wetter(n);
                return new JsonObject { ["tag"] = Fmt.Wochentag(Heute.AddDays(n)), ["zeichen"] = S(w[0]), ["grad"] = Fmt.Grad(I(w[1])), ["wort"] = T(Wetterworte[S(w[2])]), ["achtung"] = S(w[2]) == "sturm" };
            })),
            ["vorraete"] = Liste(Tour["vorraete"]!.AsArray().Select(v => new JsonObject { ["name"] = NS(v![0]), ["wert"] = Angabe(v[1]!), ["art"] = S(v[2]) })),
            ["plan"] = Termine(),
        };
        Rahmen(o, Seitennamen.Expedition);
        return o;
    }

    /// <summary>Ein Wert aus der Datei: ein Text, eine Länge in Metern oder ein Datum.</summary>
    private string Angabe(JsonNode v) => v is not JsonObject o ? NS(v) : o["meter"] is JsonNode m ? Fmt.Meter(I(m)) : T("seite.bsp_bis_tag", ("tag", Fmt.TagMonat(Datum(o["bis"]))));

    private JsonArray Termine() => Liste(Tour["termine"]!.AsArray().Select(t => new JsonObject
    {
        ["name"] = NS(t![0]),
        ["wert"] = t.AsArray().Count > 2 ? Fmt.VonBis(Datum(t[1]), Datum(t[2])) : Fmt.TagMonat(Datum(t[1])),
    }));

    private string EssenFuer(int tage) => T(tage == 1 ? "seite.bsp_essen_fuer_einen" : "seite.bsp_essen_fuer", ("zahl", tage));

    private const int AmBergNr = -1;   // unter Was jetzt steht dann die Szene am Berg

    private JsonObject MitZustand(string person, int nr, bool amBerg)
    {
        var z = Zustand(amBerg && Szene!["zustand"] is JsonArray l && nr < l.Count ? l[nr]! : Tour["zustaende"]![person]!);
        z["name"] = Mensch(person).Vorname;
        z["gesicht"] = Kopf(person);
        return z;
    }

    public string JetztErledigen(int nr, int knopf)
    {
        if (_t.Szene.Length > 0) return Seitennamen.AmBerg;
        if (!_t.Jetzt.Contains(nr) || Tour["jetzt"]![nr]!["knoepfe"]!.AsArray().ElementAtOrDefault(knopf) is not { } k) return Seitennamen.Expedition;
        _t.Jetzt.Remove(nr);
        foreach (var g in _t.Gruppen.Where(g => g.Ort == S(k["gruppe"]))) g.Aufgabe = S(k["aufgabe"]);
        return Seitennamen.Expedition;
    }

    public string Vorspulen(string wie)
    {
        if (_t.Szene.Length > 0) return Seitennamen.AmBerg;   // am Berg vergeht Zeit nur mit den Szenen
        int tage = wie switch { "tag" => 1, "woche" => 7, _ => 3 };
        // Geht die eigene Gruppe am nächsten Tag los, wechselt das Spiel an den Berg
        if (S(Aufgabe(EigeneGruppe.Aufgabe)["szene"]) is { Length: > 0 } szene) { _t.Tage++; return GeheZu(szene); }
        _t.Tage += tage;
        if (Datum(Tour["datum"]).AddDays(_t.Tage) >= Datum(Tour["ende"])) return Beende("ende");
        foreach (var g in _t.Gruppen.Where(g => !g.Ruhig)) if (Aufgabe(g.Aufgabe)["berg"] is not null) g.Aufgabe = "ruhen";
        if (wie != "ereignis") return Seitennamen.Expedition;
        _t.Frage = "ereignis";
        return Seitennamen.Frage;
    }

    // ---- Wer macht morgen was ---------------------------------------------------------------------------------------------------

    /// <summary>Nein, wenn die Seilschaft gerade am Berg ist. Dann entscheidet die Szene.</summary>
    public bool MorgenOeffnen(int gruppe)
    {
        _t.MorgenGruppe = Math.Clamp(gruppe, 0, _t.Gruppen.Count - 1);
        var g = _t.Gruppen[_t.MorgenGruppe];
        if (!Expeditionstour || _t.Szene.Length > 0 && g == EigeneGruppe) return false;
        _t.MorgenLeute = g.Leute.ToList();
        _t.MorgenAufgabe = g.Aufgabe;
        _t.MorgenRuhig = g.Ruhig;
        return true;
    }

    public JsonObject Morgen()
    {
        var g = _t.Gruppen[Math.Min(_t.MorgenGruppe, _t.Gruppen.Count - 1)];
        JsonArray Spalte(bool berg) => Liste(Tour["aufgaben"]!.AsArray().Where(a => (a!["berg"] is not null) == berg && (a["wo"] is null || S(a["wo"]) == g.Ort)).Select(a => new JsonObject
        {
            ["id"] = S(a!["id"]), ["name"] = NS(a["name"]), ["an"] = S(a["id"]) == _t.MorgenAufgabe,
            ["warnung"] = _t.MorgenLeute.Count == 1 ? NS(a["allein"]) : "", ["zeit"] = Zeit(a),
        }));
        return new JsonObject
        {
            ["leute"] = Liste(g.Leute.Select(p =>
            {
                var z = Tour["zustaende"]![p]!;
                return new JsonObject { ["id"] = p, ["name"] = Mensch(p).Vorname, ["zustand"] = S(z["art"]) == "ok" ? "" : NS(z["text"]), ["an"] = _t.MorgenLeute.Contains(p), ["gesicht"] = Kopf(p) };
            })),
            ["am_berg"] = Spalte(true),
            ["im_lager"] = Spalte(false),
            ["lager"] = T("seite.bsp_im_lager", ("lager", ImSatz(NS(Lager(g.Ort)["name"]), g.Ort == "basis"))),
            ["ruhig"] = _t.MorgenRuhig,
        };
    }

    private string ImSatz(string text, bool klein) => klein ? ImSatz(text) : text;

    private string Zeit(JsonNode a) => a["stunden"] is JsonNode h ? T(I(h) == 1 ? "seite.bsp_etwa_stunde" : "seite.bsp_etwa_stunden", ("zahl", I(h))) : NS(a["zeit"]);

    public void MorgenPerson(string id)
    {
        var g = _t.Gruppen[Math.Min(_t.MorgenGruppe, _t.Gruppen.Count - 1)];
        if (!g.Leute.Contains(id)) return;
        if (!_t.MorgenLeute.Remove(id)) _t.MorgenLeute.Add(id);
        if (_t.MorgenLeute.Count == 0) _t.MorgenLeute.Add(id);   // einer muss gewählt sein
    }

    public void MorgenAufgabe(string id) { if (Tour["aufgaben"]!.AsArray().Any(a => S(a!["id"]) == id)) _t.MorgenAufgabe = id; }
    public void MorgenRuhig() => _t.MorgenRuhig = !_t.MorgenRuhig;

    public void MorgenFertig()
    {
        var g = _t.Gruppen[Math.Min(_t.MorgenGruppe, _t.Gruppen.Count - 1)];
        var gehen = g.Leute.Where(_t.MorgenLeute.Contains).ToList();
        if (gehen.Count == g.Leute.Count) { g.Aufgabe = _t.MorgenAufgabe; g.Ruhig = _t.MorgenRuhig; }
        else
        {
            foreach (string p in gehen) g.Leute.Remove(p);
            _t.Gruppen.Insert(_t.Gruppen.IndexOf(g), new GruppeStand { Ort = g.Ort, Leute = gehen, Aufgabe = _t.MorgenAufgabe, Ruhig = _t.MorgenRuhig });
        }
        LegeGruppenZusammen();
    }

    /// <summary>Wer am selben Ort dasselbe macht, geht zusammen.</summary>
    private void LegeGruppenZusammen()
    {
        for (int i = 0; i < _t.Gruppen.Count; i++)
            for (int j = _t.Gruppen.Count - 1; j > i; j--)
                if (_t.Gruppen[i].Ort == _t.Gruppen[j].Ort && _t.Gruppen[i].Aufgabe == _t.Gruppen[j].Aufgabe)
                {
                    _t.Gruppen[i].Leute.AddRange(_t.Gruppen[j].Leute);
                    _t.Gruppen.RemoveAt(j);
                }
    }

    // ---- Planung ----------------------------------------------------------------------------------------------------------------

    private JsonArray? PlanWerte(string id) => Tour["plan"]!.AsArray().FirstOrDefault(z => S(z!["id"]) == id)?["werte"]?.AsArray();
    private int PlanWahl(string id) => _t.Plan.GetValueOrDefault(id);

    public JsonObject Planung()
    {
        var o = new JsonObject
        {
            ["titel"] = S(Tour["gegend"]),
            ["zurueck"] = T(_t.Szene.Length > 0 ? "seite.alle_nav_berg" : "seite.alle_nav_expedition"),
            ["zeilen"] = Liste(Tour["plan"]!.AsArray().Select(z =>
            {
                string id = S(z!["id"]);
                var w = PlanWerte(id);
                return new JsonObject
                {
                    ["id"] = id,
                    ["name"] = NS(z["name"]),
                    ["wert"] = w is null ? string.Join(", ", Tourleute.Select(p => Mensch(p).Vorname)) : NS(w[PlanWahl(id)]),
                    ["gesichter"] = w is null ? Liste(Tourleute.Select(Kopf)) : new JsonArray(),
                    ["aendern"] = id == "ausruestung" || w?.Count > 1,
                };
            })),
            ["termine"] = Termine(),
        };
        Rahmen(o, Seitennamen.Planung);
        return o;
    }

    public string PlanAendern(string id)
    {
        if (id == "ausruestung") return Seitennamen.Packliste;
        if (PlanWerte(id) is not { Count: > 1 }) return Seitennamen.Planung;
        _t.Frage = id;
        return Seitennamen.Frage;
    }

    public void AbsagenFragen() => _t.Frage = "absagen";

    // ---- Eine Frage mit höchstens drei Antworten --------------------------------------------------------------------------------

    public JsonObject Frage()
    {
        JsonObject Bau(string titel, IEnumerable<string> antworten, string gedanke = "", string wer = "") => new()
        {
            ["titel"] = titel, ["gedanke"] = gedanke, ["name"] = wer.Length > 0 ? Mensch(wer).Vorname : "", ["gesicht"] = wer.Length > 0 ? Kopf(wer) : new JsonObject(),
            ["antworten"] = Liste(antworten.Select(a => (JsonNode?)JsonValue.Create(a))),
        };
        if (_t.Frage == "absagen") return Bau(T("seite.bsp_absagen_frage"), new[] { T("seite.bsp_absagen_ja"), T("seite.bsp_absagen_nein") });
        if (PlanWerte(_t.Frage) is { } w) return Bau(NS(Tour["plan"]!.AsArray().First(z => S(z!["id"]) == _t.Frage)!["name"]), w.Select(NS));
        var f = Tour["frage"] ?? _touren["touren"]!["everest"]!["frage"]!;
        return Bau(NS(f["titel"]), f["antworten"]!.AsArray().Select(NS), NS(f["gedanke"]), S(f["wer"]));
    }

    public string Antworte(int nr)
    {
        string f = _t.Frage;
        _t.Frage = "";
        if (f == "absagen") return nr == 0 ? Beende(Expeditionstour ? "ende" : "umkehr") : Seitennamen.Planung;
        if (PlanWerte(f) is { } w) { if (nr >= 0 && nr < w.Count) _t.Plan[f] = nr; return Seitennamen.Planung; }
        return TourSeite;
    }

    // ---- Am Berg ----------------------------------------------------------------------------------------------------------------

    public JsonObject AmBerg()
    {
        var s = Szene ?? Tour["szenen"]!.AsObject().First().Value!.AsObject();
        var linie = Tour["linie"]!.AsArray();
        int bis = Math.Min(I(s["bis"]), linie.Count - 1);
        var leute = EigeneGruppe.Leute;
        var o = new JsonObject
        {
            ["karte"] = Berg3D is not null,
            ["bild"] = S(Tour["bild"]),
            ["begangen"] = Liste(linie.Take(bis + 1).Select(p => p!.DeepClone())),
            ["offen"] = Liste(linie.Skip(bis).Select(p => p!.DeepClone())),
            ["schilder"] = Liste(s["schilder"]!.AsArray().Select(x => new JsonObject { ["name"] = NS(x![0]), ["x"] = I(x[1]), ["y"] = I(x[2]) })),
            ["nacht"] = s["nacht"]?.GetValue<bool>() ?? false,
            ["felder"] = !Expeditionstour,
            ["spielweise"] = _t.Spielweise,
            ["notfall"] = s["notfall"]?.GetValue<bool>() ?? false,
            ["titel"] = NS(s["titel"]),
            ["text"] = NS(s["text"]),
            ["zitat"] = s["zitat"] is null ? new JsonObject() : new JsonObject { ["text"] = NS(s["zitat"]), ["gesicht"] = Kopf(S(s["zitatVon"])) },
            ["wahl"] = Liste(s["wahl"]!.AsArray().Select((w, i) => new JsonObject { ["nr"] = i, ["name"] = NS(w!["name"]), ["zeit"] = w["grund"] is null ? Zeit(w) : NS(w["grund"]), ["warnung"] = NS(w["warnung"]), ["geht"] = w["nach"] is not null })),
            ["leute"] = Liste(leute.Select((p, i) => MitZustand(p, i, true))),
            ["essen"] = T(I(s["essen"]) == 1 ? "seite.bsp_ein_tag" : "seite.bsp_tage", ("zahl", I(s["essen"]))),
            ["heute"] = Liste(s["heute"]!.AsArray().Select(h => new JsonObject { ["uhr"] = Fmt.Uhr(I(h![0])), ["text"] = NS(h[1]) })),
        };
        Rahmen(o, Seitennamen.AmBerg);
        return o;
    }

    public string Waehle(int nr)
    {
        if (Szene?["wahl"]!.AsArray().ElementAtOrDefault(nr) is not { } w || w["nach"] is null) return Seitennamen.AmBerg;
        var nach = S(w["nach"]).Split('/');
        switch (nach[0])
        {
            case "szene": return GeheZu(nach[1]);
            case "bericht": return Beende(nach[1]);
            default:
                var g = EigeneGruppe;
                g.Ort = nach[1];
                g.Aufgabe = "ruhen";
                LegeGruppenZusammen();
                return GeheZu("");
        }
    }

    /// <summary>0 alles spielen, 1 nur bei Gefahr fragen, 2 bis zum Ende überspringen (P36).</summary>
    public string SpielweiseWaehlen(int nr)
    {
        if (nr == 2) return Beende(Expeditionstour ? "ende" : "gipfel");
        _t.Spielweise = Math.Clamp(nr, 0, 1);
        return Seitennamen.AmBerg;
    }

    // ---- Zum Nachlesen: die ganze Tour, alle Vorräte ------------------------------------------------------------------------------

    public void BlattWaehlen(string was) => _t.Blatt = was;

    public JsonObject Blatt()
    {
        JsonObject Teil(string titel, IEnumerable<JsonObject> zeilen) => new() { ["titel"] = titel, ["zeilen"] = Liste(zeilen) };
        JsonObject Z(string links, string rechts) => new() { ["links"] = links, ["rechts"] = rechts };
        if (_t.Blatt == "vorraete" && Tour["lagerVorraete"] is JsonArray l)
            return new JsonObject { ["titel"] = T("seite.blatt_vorraete"), ["art"] = "vorraete", ["teile"] = Liste(l.Select(x => Teil(NS(x![0]), x[1]!.AsArray().Select(v => Z(NS(v![0]), Angabe(v[1]!)))))) };
        // Fest ist, was vor der ersten Szene war, dazu kommen die gespielten Szenen
        var tage = Tour["tagebuch"]!.AsArray().Select(t => (Tag: Datum(t![0]), Zeilen: t[1]!.AsArray().Select(h => (Uhr: I(h![0]), Text: NS(h[1]))).ToList())).ToList();
        foreach (string s in _t.Szenen)
        {
            var sz = Tour["szenen"]![s]!;
            var tag = sz["datum"] is JsonNode d ? Datum(d) : Datum(Tour["datum"]).AddDays(_t.Tage);
            if (!tage.Any(t => t.Tag == tag)) tage.Add((tag, new()));
            var liste = tage.First(t => t.Tag == tag).Zeilen;
            foreach (var h in sz["heute"]!.AsArray()) if (!liste.Contains((I(h![0]), NS(h[1])))) liste.Add((I(h[0]), NS(h[1])));
        }
        return new JsonObject
        {
            ["titel"] = NS(Tour["titel"]),
            ["art"] = "tagebuch",
            ["teile"] = Liste(tage.OrderBy(t => t.Tag).Select(t => Teil(Fmt.Tag(t.Tag), t.Zeilen.OrderBy(z => z.Uhr).Select(z => Z(Fmt.Uhr(z.Uhr), z.Text))))),
        };
    }

    // ---- Packliste unterwegs ------------------------------------------------------------------------------------------------------

    private void TourNeuPacken()
    {
        static List<Packteil> Teile(JsonNode l) => l.AsArray().Select(e => new Packteil { Name = S(e![0]), Kg = e[1]!.GetValue<double>() }).ToList();
        _t.Packliste = Tour["packen"]!.AsArray().Select(p => Teile(p!)).Append(Teile(Tour["liegen"]!)).ToList();
    }

    // ---- Bericht ------------------------------------------------------------------------------------------------------------------

    private static readonly Dictionary<string, string> Berichtzeilen = new()
    {
        ["ausgang"] = "seite.bericht_ausgang", ["dauer"] = "seite.bericht_dauer", ["gipfel"] = "seite.bericht_gipfel",
        ["verletzungen"] = "seite.bericht_verletzungen", ["erfrierungen"] = "seite.bericht_erfrierungen", ["neu"] = "seite.bericht_neu",
    };

    public JsonObject Bericht()
    {
        var b = Tour["berichte"]![_t.Bericht] ?? Tour["berichte"]!.AsObject().First().Value!;
        string[] zeit = S(b["zeit"]).Split('-');
        return new JsonObject
        {
            ["titel"] = NS(Tour["titel"]),
            ["zeit"] = Fmt.MonatJahr(int.Parse(zeit[1], CultureInfo.InvariantCulture), int.Parse(zeit[0], CultureInfo.InvariantCulture)),
            ["karte"] = Berg3D is not null,
            ["bild"] = S(b["bild"]),
            ["zeilen"] = Liste(b["zeilen"]!.AsArray().Select(z => new JsonObject { ["name"] = T(Berichtzeilen[S(z![0])]), ["wert"] = NS(z[1]), ["art"] = S(z[2]) }).Concat(WertDerTour())),
        };
    }
}
