using System.Text.Json.Nodes;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Linien;
using MountainMaster.Kern.Wert;
using MountainMaster.Kern.Welt;
using Linie = MountainMaster.Kern.Linien.Linie;

namespace MountainMaster.Kern.Seiten;

/// <summary>Routen ansehen, eine eigene Linie ziehen, Umwege, Vorschläge und was die Tour ungefähr wert ist (S6.3, P108, P333, P136, P316). Gerechnet wird alles im Linienplaner.</summary>
public sealed partial class Bergansicht
{
    private readonly Dictionary<string, Linie> _aus = new(StringComparer.Ordinal);
    private int _start = -1, _feld = -1, _stelle = -1, _gewaehlt = -1, _fest;
    private string _route = "", _umplanen = "";
    private bool _keiner;                          // er sollte etwas vorschlagen und wusste nichts
    private (string Schluessel, int Glied) _war = ("", 0);
    private IReadOnlyList<Vorschlag> _vorschlaege = Array.Empty<Vorschlag>();
    private IReadOnlyList<Umweg> _umwege = Array.Empty<Umweg>();

    private Linienvorrat Vorrat => _kern.Werte.Linien;
    private EigeneKarte Karte(Bergfrage q) => Welt.Karte(q.Wer);

    private Gelaende Hier => _kern.Gelaende ?? throw new InvalidOperationException("Keine Gegend betreten");

    private void VergissLinie()
    {
        _fusswege.Clear(); _seiten.Clear(); _steileWand.Clear(); _zonen = ("", Array.Empty<Zone>()); _zone = -1; _seitenwege = Array.Empty<Seitenweg>(); _quer = false; _schritte.Clear(); _aus.Clear(); _start = _feld = _stelle = _gewaehlt = -1; _fest = 0; _route = _umplanen = ""; _war = ("", 0);
        _vorschlaege = Array.Empty<Vorschlag>(); _umwege = Array.Empty<Umweg>();
    }

    /// <summary>Eine neue Tour beginnt. Was vorher am Berg war, gilt nicht mehr, die Karte selbst bleibt geladen.</summary>
    public void Vergiss() { _welt = null; _figur = ""; VergissLinie(); }

    /// <summary>Die eigene geplante Linie heißt nach ihrem Inhalt. Ansehen darf am Spielstand nichts ändern, vorher zählte nach dem Laden jedes Ansehen die Liniennummer hoch.</summary>
    private static string Planname(string k) { ulong h = 14695981039346656037; foreach (char c in k) h = (h ^ c) * 1099511628211; return "linie|p" + h.ToString("x16", System.Globalization.CultureInfo.InvariantCulture); }

    /// <summary>Aus dem, was im Spielstand steht, die Linie für den Planer. Passt sie nicht zur Karte, gibt es sie nicht.</summary>
    private Linie Aus(Planlinie p)
    {
        string k = p.Eigene ? string.Join(',', p.Felder) + "|" + string.Join(',', p.Ergaenzt) : p.Route;
        if (_aus.TryGetValue(k, out var l)) return l;
        if (_aus.Count > 200) _aus.Clear();
        if (!p.Eigene) return _aus[k] = Linie.Aus(Hier.Route(p.Route) ?? throw new InvalidDataException("Route " + p.Route));
        var er = new bool[p.Felder.Length];
        foreach (int i in p.Ergaenzt) if (i >= 0 && i < er.Length) er[i] = true;
        return _aus[k] = Linie.Neu(Hier, Planname(k), Linienart.Gezeichnet, p.Felder, er, auchZurueck: true);
    }

    /// <summary>Die Linie zu dem, was geplant ist, in der betretenen Gegend.</summary>
    internal Linie LinieAus(Planlinie p) => Aus(p);

    // ---- Arbeitsname (SPIELTEST-2, Punkt 16) ----
    private string Arbeitsname(Bergfrage q) => Vorrat.Entwurf is { Eigene: true, Umgeht: "" } e && Gehoert(q, e) ? e.Name : "";
    public void Benenne(Bergfrage q, string name) { if (Vorrat.Entwurf is { Eigene: true, Umgeht: "" } e && Gehoert(q, e)) e.Name = Kern.Seiten.Spiel.Spielwerte.SaubererName(name); }

    private Planlinie Plan(Bergfrage q, Linie l)
    {
        double hoch = 0;
        for (int i = 1; i < l.Anzahl; i++) hoch += Math.Max(0, G.Z[l.Felder[i]] - G.Z[l.Felder[i - 1]]);
        var p = new Planlinie { Route = l.Route?.Id ?? "", Name = l.Route is null ? Arbeitsname(q) : l.Route.Name, Felder = l.Route is null ? l.Felder.ToArray() : Array.Empty<int>(), Ergaenzt = l.Route is null ? Enumerable.Range(0, l.Anzahl).Where(l.Ergaenzt).ToArray() : Array.Empty<int>(), Gegend = q.Gegend, Ziel = q.Ziel, Hoehenmeter = hoch };
        if (l.Route is null) p.GleichWie = Gleiche(q, l)?.Id ?? "";
        return p;
    }

    /// <summary>Die bekannte Route, die dort endet, wo die Linie endet, und bei der in beide Richtungen weniger als 30 % der Kletterfelder anders sind (P136). Passen mehrere, die ähnlichste.</summary>
    private Route? Gleiche(Bergfrage q, Linie l)
    {
        if (l.Anzahl < 2) return null; var z = Neuheit.Zaehlt(G, l.Felder); double ab = Planer.Regeln.NeuAb;
        return Routen(q).Where(r => r.Felder[^1] == l.Felder[^1]).Select(r => (r, a: Neuheit.Neu(z, r.Felder.ToHashSet()), b: Neuheit.Neu(Neuheit.Zaehlt(G, r.Felder), l.Felder.ToHashSet())))
            .Where(x => x.a < ab && x.b < ab).OrderBy(x => x.a + x.b).Select(x => x.r).FirstOrDefault();
    }

    private bool Gehoert(Bergfrage q, Planlinie p) => p.Gegend == q.Gegend && p.Ziel == q.Ziel && p.Felder.All(f => f >= 0 && f < G.N);
    private Linie? Entwurf(Bergfrage q) => Vorrat.Entwurf is { } p && Gehoert(q, p) ? Aus(p) : null;
    /// <summary>Wie die Linie vor jedem Schritt aussah, für Undo. Wird nicht gespeichert, danach geht es wie bisher Stück für Stück zurück.</summary>
    private readonly Stack<(Planlinie? Linie, int Start)> _schritte = new();
    private void Setze(Bergfrage q, Linie? l)
    {
        _schritte.Push((Vorrat.Entwurf, _start));
        Vorrat.Entwurf = l is null ? null : Plan(q, l);
        if (l is not null) _start = -1;
        _stelle = -1; _umwege = Array.Empty<Umweg>(); _keiner = _quer = false; _zone = -1; _seitenwege = Array.Empty<Seitenweg>();
        _marken = null;
    }

    // ---- Bekannte Routen -----------------------------------------------------------------------------------------------------------------

    private List<Route> Routen(Bergfrage q) => G.RoutenAmZiel(q.Ziel).Where(r => Welt.Jahr.Kennt(r) || G.Routen[r].NurHier && G.Routen[r].Jahr <= Welt.Jahr.Jahr).Select(r => G.Routen[r]).Where(r => !r.OhneLinie && r.GleichWie is null && !r.NurHinunter && r.Felder.Length > 1 && _kern.Werte.DarfWaehlen(q.Gegend, r.Id))
        .OrderBy(r => r.Jahr ?? int.MaxValue).ThenBy(r => r.Nr).ToList();

    private Route? GezeigteRoute(Bergfrage q) => Routen(q).FirstOrDefault(r => r.Id == _route);

    internal string GewaehlteRoute => _route;
    public void WaehleRoute(string id) { _route = _route == id ? "" : id; _gemerkt = null; }
    /// <summary>Öffnet die Seite mit den Routen, gewählt ist die, die gerade geplant ist. Ohne Karte bleibt man, wo man ist.</summary>
    public string? Beginne(string route)
    {
        if (Frage is null) return null;
        Dann(_ => _route = route);
        return Seitennamen.Route;
    }

    private static readonly string[] Traut = { "seite.route_schafft", "seite.route_schwer", "seite.route_zu_schwer" };
    private static readonly string[] TrautArt = { "ok", "achtung", "" };

    /// <summary>Die Werte der Seite mit den bekannten Routen (Vorlage mountain.png).</summary>
    public JsonObject Routenseite(Bergfrage q)
    {
        var routen = Routen(q);
        var meinungen = Planer.Beurteile(routen.Select(Linie.Aus).ToArray(), Karte(q), q.Kopf);
        var liste = new JsonArray(); var angaben = new JsonArray(); string plan = "";
        for (int i = 0; i < routen.Count; i++)
        {
            var (r, m) = (routen[i], meinungen[i]);
            liste.Add(new JsonObject { ["id"] = r.Id, ["name"] = Routenname(r.Id, r.Name), ["jahr"] = r.Jahr?.ToString(System.Globalization.CultureInfo.InvariantCulture) ?? "", ["kann"] = T(Traut[(int)m.Zutrauen]), ["art"] = TrautArt[(int)m.Zutrauen], ["an"] = r.Id == _route });
            if (r.Id != _route) continue;
            var l = Linie.Aus(r);
            if (r.Jahr is int j) angaben.Add(Zeile(T("seite.route_zuerst"), _kern.Werte.Erstbegehung(r, j) is { Length: > 0 } wer ? wer : j.ToString(System.Globalization.CultureInfo.InvariantCulture)));
            angaben.Add(Zeile(T("seite.route_laenge"), Fmt.Meter(r.LaengeM)));
            angaben.Add(Zeile(T("seite.route_schwerste"), Schwerste(q, l)));
            if (_kern.Werte.Naechteplan(r.Id) is { } nachts) angaben.Add(Zeile(T("seite.route_naechte"), nachts == 0 ? T("seite.route_naechte_keine") : nachts >= Entscheiden.Bergtour.NaechteZaehltBis ? T("seite.route_naechte_viele", ("zahl", Fmt.Zahl(nachts))) : Fmt.Zahl(nachts)));
            foreach (var z in Wert(q, l)) angaben.Add(z);
            if (_kern.Werte.Freihinweis(r.Id) is { Length: > 0 }) angaben.Add(Zeile(T("seite.frei_zeile"), T(_kern.Werte.GehtFrei(r.Id) ? "seite.frei_zeile_aussen" : "seite.frei_zeile_nein")));
            plan = _kern.Werte.TourLaeuft && !_kern.Werte.KannWechseln ? "" : T("seite.route_planen", ("route", Routenname(r.Id, r.Name)));
        }
        return new JsonObject
        {
            ["routen"] = liste, ["angaben"] = angaben, ["planen"] = plan,
            ["meldung"] = _gemerkt is { } neu && Gehoert(q, neu) ? T("seite.linie_gemerkt", ("name", Linienname(q, neu))) : "",
            ["gemerkt"] = new JsonArray(Vorrat.Gemerkt.Select((p, i) => (p, i)).Where(x => Gehoert(q, x.p)).Select(x => (JsonNode?)new JsonObject { ["nr"] = x.i, ["name"] = Linienname(q, x.p) }).ToArray()),
        };
    }

    private string Routenname(string id, string name) => G.Route(id) is { NurHier: true } r ? r.Name : _kern.Werte.Routenname(id) ?? Ortsname(name);
    /// <summary>Eigene Linien heißen nach ihrer Höhe, dazu steht, ob etwas unbekannt ist.</summary>
    private string Linienname(Bergfrage q, Planlinie p)
    {
        if (p.GleichWie.Length > 0 && G.Route(p.GleichWie) is { } r) return Routenname(r.Id, r.Name);
        if (p.Eigene && p.Umgeht.Length == 0 && p.Name.Length > 0) return p.Name;
        int n = Aus(p).Unbekannte(Karte(q));
        return T(n > 0 ? "seite.feld_linie_unbekannt" : "seite.feld_linie", ("hoehe", Fmt.Meter(p.Hoehenmeter)));
    }

    // ---- Was in Worten zu einer Linie steht ---------------------------------------------------------------------------------------------------

    private string Schwerste(Bergfrage q, Linie l)
    {
        var k = Karte(q); var bild = Planer.Bild.Lies(k, q.Kopf);
        var da = l.Felder.Where(f => !bild.Grau[f] && G.Art[f] == Gelaende.Klettern).ToArray();
        if (da.Length == 0) return T(l.Felder.All(f => bild.Grau[f]) ? "seite.feld_nie" : "seite.feld_gehen");
        int f = da.MaxBy(x => bild.Schwer[x]);
        var (_, _, von, bis) = k.Anzeige(f, q.Kopf.Blick, Welt.Regeln, bild.Schwer);
        if (!da.Any(x => bild.MitHaken[x])) return Spanne(von, bis);
        return T("seite.feld_mit_haken", ("frei", Spanne(von, bis)), ("haken", Fmt.Zahl(da.Where(x => bild.MitHaken[x]).Max(bild.Wert))));
    }

    private static readonly string[][] Gefahrworte =
    {
        new[] { "seite.feld_wenig_lawine", "seite.feld_etwas_lawine", "seite.feld_viel_lawine" },
        new[] { "seite.feld_wenig_stein", "seite.feld_etwas_stein", "seite.feld_viel_stein" },
        new[] { "seite.feld_wenig_eis", "seite.feld_etwas_eis", "seite.feld_viel_eis" },
    };

    private (string Text, bool Da) Schlimmste(Bergfrage q, Linie l)
    {
        var k = Karte(q); var bild = Planer.Bild.Lies(k, q.Kopf); int hoch = 0, art = 0;
        foreach (int f in l.Felder) for (int a = 0; a < 3; a++) { int g = Gefahr(k, bild, f, a); if (g > hoch) (hoch, art) = (g, a); }
        return hoch == 0 ? (T(Oft[0]), false) : (T(Gefahrworte[art][hoch - 1]), true);
    }

    /// <summary>Was die Tour ungefähr wert ist, wenn alles klappt (P316): Stufe, das erste Neue und das Ansehen. Geschätzt mit dem, was die Figur weiß.</summary>
    private IEnumerable<JsonObject> Wert(Bergfrage q, Linie l)
    {
        if (l.Unbekannte(Karte(q)) == l.Anzahl) yield break;
        var regeln = _kern.Wertregeln;
        var w = _kern.Tourwertung.Schaetze(l, Planer.Bild.Lies(Karte(q), q.Kopf), q.Art, q.Frei, false, q.Tag, Gipfelort(q), _kern.ObenVon(l));
        if (w is null) yield break;
        yield return Zeile(T("wert.stufe"), Fmt.Zahl(w.Stufe));
        if (w.Gipfel.SelectMany(g => g.Rekorde.Select(r => Tourbericht.Neues(r, g.Berg))).FirstOrDefault(t => t is not null) is { } neu) yield return Zeile(T("wert.neues"), T(neu.Schluessel, neu.Werte.Select(p => (p.Key, (object)p.Value)).ToArray()), "ok");
        yield return Zeile(T("wert.ansehen"), w.Wert(regeln) < .5 ? T("seite.feld_wert_keiner") : T("seite.feld_etwa", ("zahl", Fmt.Zahl(w.Wert(regeln)))));
    }

    private int Gipfelort(Bergfrage q)
    {
        if (_kern.Tourwertung.Buch.GipfelZu(q.Ziel) is { Count: > 0 } da) return da[0]; string name = _kern.Wertregeln.AngabeZu(q.Ziel)?.Name ?? q.Berg;
        return G.Gipfel.FirstOrDefault(o => G.Orte[o].Name == name, -1);
    }

    /// <summary>
    /// Wo eine Linie oben ankommt: auf dem Gipfel, dort, wo eine bekannte Route zu Ende ist, oder (Annahme) auf Gehgelände in deren Nähe und Höhe. An einer Wand wie dem El Capitan endet die Tour am oberen Rand.
    /// </summary>
    private HashSet<int> Oben(Bergfrage q)
    {
        var l = G.RoutenAmZiel(q.Ziel).Select(r => G.Routen[r]).Where(r => !r.Versuch && r.Felder.Length > 1 && Welt.Jahr.Kennt(r.Nr)).Select(r => r.Felder[^1]).ToHashSet();
        int g = Gipfelort(q);
        if (g >= 0 && G.Orte[g].Feld >= 0) l.Add(G.Orte[g].Feld);
        return l;
    }

    private bool KommtOben(Bergfrage q, Linie l) => KommtOben(q, l.Ziel);
    private bool KommtOben(Bergfrage q, int f)
    {
        var oben = Oben(q);
        if (oben.Contains(f) || AufDerKante(f)) return true;
        return G.Art[f] <= Gelaende.Gehgelaende && oben.Any(o => Math.Abs(G.Z[o] - G.Z[f]) < 60 && Math.Sqrt(Math.Pow(G.X[o] - G.X[f], 2) + Math.Pow(G.Y[o] - G.Y[f], 2)) < 400);
    }

    // ---- Eine Linie ziehen (P333) -----------------------------------------------------------------------------------------------------------------

    /// <summary>Umplanen am Berg: Was schon gegangen ist, bleibt, geändert wird nur, was noch kommt.</summary>
    public void BeginneUmplanen(Bergfrage q)
    {
        if (_kern.Werte.Tourort is not { } ort || ort.Vorbei) { _fest = 0; return; }
        var l = Aus(ort.Linie); _fest = Math.Clamp(ort.Glied, 0, l.Anzahl - 1) + 1;
        string s = $"{ort.Schluessel}|{l.Id}|{ort.Glied}";
        if (_umplanen != s || Entwurf(q) is not { } e || !e.Felder.Take(_fest).SequenceEqual(l.Felder.Take(_fest))) { _umplanen = s; Setze(q, l); _schritte.Clear(); }
        _vorschlaege = Array.Empty<Vorschlag>();
    }

    /// <summary>Beim Umplanen: die bekannten Routen, die an der Stelle vorbeikommen, an der man steht, mit dem Platz dieser Stelle in ihnen.</summary>
    private List<(Route Route, int Platz)> Vorbei(Bergfrage q)
    {
        var aus = new List<(Route, int)>();
        if (_fest <= 0 || Entwurf(q) is not { } e || e.Anzahl < _fest) return aus;
        int hier = e.Felder[_fest - 1];
        foreach (var r in Routen(q)) { int i = Array.IndexOf(r.Felder, hier); if (i >= 0 && i < r.Felder.Length - 1) aus.Add((r, i)); }
        return aus;
    }
    /// <summary>Ab hier auf einer bekannten Route weiter. Was schon gegangen ist, bleibt.</summary>
    public void NimmBekannte(Bergfrage q, string id)
    {
        var x = Vorbei(q).FirstOrDefault(v => v.Route.Id == id); if (x.Route is null || Entwurf(q) is not { } e) return;
        int n = _fest; var felder = e.Felder.Take(n).Concat(x.Route.Felder.Skip(x.Platz + 1)).ToArray();
        Setze(q, Linie.Neu(G, _kern.Linienbuch.NeueId(), Linienart.Gezeichnet, felder, Enumerable.Range(0, felder.Length).Select(i => i < n && e.Ergaenzt(i)).ToArray(), e.Von));
        _vorschlaege = Array.Empty<Vorschlag>(); _gewaehlt = -1;
    }

    /// <summary>Eine neue Linie, ohne Umplanen.</summary>
    public void BeginneNeu(Bergfrage q, bool behalten = false)
    {
        _fest = 0; _vorschlaege = Array.Empty<Vorschlag>(); _gewaehlt = -1; _gemerkt = null;
        if (!behalten) { Setze(q, null); _start = -1; }
        _schritte.Clear();
    }

    public void MacheWeiter(Bergfrage q, int nr)
    {
        BeginneNeu(q, true);
        if (nr >= 0 && nr < Vorrat.Gemerkt.Count && Gehoert(q, Vorrat.Gemerkt[nr])) { var p = Vorrat.Gemerkt[nr]; Setze(q, Aus(p)); if (p.Eigene) Benenne(q, p.Name); }
    }

    /// <summary>Ein Strich mit gedrückter Maustaste oder ein einzelnes Feld. Beginnt er an der angefangenen Linie, geht es von dort weiter.</summary>
    public void Strich(Bergfrage q, IReadOnlyList<int> felder)
    {
        var f = felder.Where(x => x >= 0 && x < G.N).ToList();
        if (f.Count == 0) return;
        _feld = f[^1]; _vorschlaege = Array.Empty<Vorschlag>(); _gewaehlt = -1;
        var l = Entwurf(q); var davor = l;
        if (l is null)
        {
            if (_start >= 0 && _start != f[0]) f.Insert(0, _start);
            if (f.Distinct().Count() < 2) { _start = f[0]; return; }
        }
        else if (f.Count == 1 && l.Platz(f[0]) is var da && da >= Math.Max(1, _fest - 1) && da < l.Anzahl - 1) { Setze(q, Bis(l, da + 1)); return; }      // ein Klick auf die Linie kürzt sie bis dorthin
        else if (ZuFussDavor(l, f[0]) is { } zuFuss) davor = zuFuss;
        else if (l.Platz(f[0]) < 0)
        {
            int i = l.Anzahl - 1;
            while (i >= Math.Max(1, _fest - 1) && !G.SindNachbarn(l.Felder[i], f[0])) i--;
            if (i >= Math.Max(1, _fest - 1) && i < l.Anzahl - 1) davor = Bis(l, i + 1);
        }
        var neu = Planer.AusStrich(f, Karte(q), q.Kopf, q.Wer, 0, davor);
        if (neu is null || _fest > 0 && !neu.Felder.Take(_fest).SequenceEqual(l!.Felder.Take(_fest))) return;      // was gegangen ist, bleibt
        Setze(q, neu);
    }

    private Linie Bis(Linie l, int n) => Linie.Neu(G, _kern.Linienbuch.NeueId(), Linienart.Gezeichnet, l.Felder.Take(n).ToArray(), Enumerable.Range(0, n).Select(l.Ergaenzt).ToArray(), l.Von);

    // ---- Das Band ist weg (WM-KIND, P188) ------------------------------------------------------------------------------------------------------------------

    private static readonly int[] Abbruchlaenge = { 3, 2, 1 }; private const int AbbruchAb = 1, AbbruchBis = 8; private const double ZurNot = 6;
    /// <summary>Wo der Weg aufhört, den sie heute gehen wollten. Dorthin soll auch die neue Linie.</summary>
    private int Endziel => _kern.Werte.Tourort is { } o ? Aus(o.Linie).Ziel : -1;
    private int[]? Aussenherum(Bergfrage q, int von, IReadOnlySet<int> weg) { var b = Planer.Bild.Lies(Karte(q), q.Kopf); b.OhneAufschlag(); b.Gesperrt = weg; return b.Suche(new[] { von }, new[] { Endziel }, new Bergbild.Suchart { ZuSchwerMal = ZurNot }); }
    /// <summary>Was beim neuen Zeichnen nicht geht: das abgebrochene Stück und der Weg, den sie schon gegangen sind, denn darauf lässt sich keine Linie weiterzeichnen. Kommt man sonst nirgends hin, zählt nur das abgebrochene Stück.</summary>
    private int[]? Umgehung(Bergfrage q, IReadOnlyList<int> gegangen, int von, IReadOnlySet<int> weg) { var zu = weg.Concat(gegangen).ToHashSet(); zu.Remove(von); return Aussenherum(q, von, zu) ?? Aussenherum(q, von, weg); }
    private int Schwer(IEnumerable<int> felder) => felder.Select(f => (int)Math.Max(G.Fels[f], G.Eis[f])).DefaultIfEmpty(0).Max();
    /// <summary>Ein kurzes Stück des eigenen Wegs, gleich vor ihnen, um das man außen herumkommt, ohne dass es viel schwerer wird. Leer, wenn es das nicht gibt.</summary>
    internal IReadOnlyList<int> SucheAbbruch()
    {
        if (Frage is not { } q || !Offen(q) || _kern.Werte.Tourort is not { } ort) return Array.Empty<int>(); var l = Aus(ort.Linie).Felder; int hier = Math.Clamp(ort.Glied, 0, l.Count - 1), vorher = Schwer(l.Skip(hier)); int[]? bester = null; int wie = int.MaxValue;
        for (int i = hier + AbbruchAb; i <= hier + AbbruchBis; i++) foreach (int n in Abbruchlaenge)
        {
            if (i + n > l.Count - 1) continue; var weg = l.Skip(i).Take(n).ToHashSet(); if (weg.Overlaps(l.Take(i)) || Umgehung(q, l.Take(hier).ToArray(), l[hier], weg) is not { } um) continue; int s = Math.Max(0, Schwer(um) - vorher); if (s < wie) (bester, wie) = (weg.ToArray(), s); if (s == 0) return bester!;
        }
        return bester ?? (IReadOnlyList<int>)Array.Empty<int>();
    }
    /// <summary>Geht die Linie noch über das Stück, das fehlt?</summary>
    public bool UeberAbbruch(Bergfrage q) => Abbruch is { } w && Entwurf(q) is { } l && l.Felder.Skip(Math.Max(0, _fest - 1)).Any(w.Contains);
    /// <summary>Hat man selbst weitergezeichnet?</summary>
    public bool Weitergezeichnet(Bergfrage q) => Entwurf(q) is { } l && l.Anzahl > _fest;
    public bool IstFertig(Bergfrage q) => Entwurf(q) is { } l && l.Ziel == Endziel && !UeberAbbruch(q);
    /// <summary>Ist das selbst Gezeichnete viel schwerer als der beste Weg außen herum?</summary>
    /// <remarks>Auch was von dort bis oben noch käme, zählt schon mit. Sonst lobt der Mentor den Anfang, macht ihn selbst fertig und lehnt sein eigenes Ende wieder ab, und das hört nie auf (FIX-14 E).</remarks>
    public bool UnnoetigSchwer(Bergfrage q) => Abbruch is { } w && Entwurf(q) is { } l && l.Anzahl > _fest && _fest > 0 && Umgehung(q, l.Felder.Take(_fest - 1).ToArray(), l.Felder[_fest - 1], w) is { } um && Schwer(l.Felder.Skip(_fest).Concat(l.Ziel == Endziel || UeberAbbruch(q) ? Array.Empty<int>() : Umgehung(q, l.Felder.Take(_fest).ToArray(), l.Ziel, w) ?? Array.Empty<int>())) > Schwer(um.Skip(1)) + 1;
    /// <summary>Wohin man beim Zeichnen schaut: wo sie stehen, das Stück, das fehlt, und wie es dahinter weitergeht.</summary>
    private int[]? Abbruchblick(Bergfrage q) { if (Abbruch is not { } w || _kern.Werte.Tourort is not { } o) return null; var l = Aus(o.Linie).Felder; int hier = Math.Clamp(o.Glied, 0, l.Count - 1), bis = l.ToList().FindLastIndex(w.Contains); return bis < 0 ? null : l.Skip(Math.Max(0, hier - 1)).Take(bis - hier + 5).ToArray(); }
    private void HilftFertig(Bergfrage q, Linie l, IReadOnlySet<int> weg)
    {
        if (UeberAbbruch(q) || Umgehung(q, l.Felder.Take(_fest).ToArray(), l.Ziel, weg) is not { } um) return; var felder = l.Felder.ToList(); var er = Enumerable.Range(0, l.Anzahl).Select(l.Ergaenzt).ToList(); foreach (int f in um.Skip(1)) { int da = felder.IndexOf(f); if (da >= Math.Max(0, _fest - 1)) { felder.RemoveRange(da + 1, felder.Count - da - 1); er.RemoveRange(da + 1, er.Count - da - 1); continue; } felder.Add(f); er.Add(true); } Setze(q, Linie.Neu(G, _kern.Linienbuch.NeueId(), Linienart.Gezeichnet, felder, er, q.Wer));
    }

    /// <summary>Beim Umplanen gibt es nichts zurückzunehmen, solange man selbst nichts gezeichnet hat (FIX-14, Punkt 102).</summary>
    private bool KannZurueck(Linie? l) => _start >= 0 || l is not null && l.Anzahl > Math.Max(1, _fest) && (_fest == 0 || _schritte.Count > 0);
    public void Zurueck(Bergfrage q)
    {
        if (!KannZurueck(Entwurf(q))) return;
        if (Entwurf(q) is not { } l) { _start = -1; _schritte.Clear(); return; }
        if (l.Anzahl <= _fest) return;
        if (_schritte.TryPop(out var vorher) && (vorher.Linie is null ? _fest == 0 && vorher.Start >= 0 : Gehoert(q, vorher.Linie) && Aus(vorher.Linie).Anzahl >= Math.Max(2, _fest)))
        {
            Setze(q, vorher.Linie is null ? null : Aus(vorher.Linie)); _schritte.Pop(); if (vorher.Linie is null) _start = vorher.Start; return;
        }
        _schritte.Clear();
        var neu = Planer.Zuruecknehmen(l);
        if (neu is null || neu.Anzahl < _fest) { if (_fest > 1) Setze(q, Bis(l, _fest)); else { int s = l.Start; Setze(q, null); _start = s; } }
        else Setze(q, neu);
    }

    public void Loesche(Bergfrage q)
    {
        _vorschlaege = Array.Empty<Vorschlag>(); _gewaehlt = -1; _start = _feld = -1;
        Setze(q, _fest > 1 && Entwurf(q) is { } l ? Bis(l, _fest) : null); _schritte.Clear();
    }

    /// <summary>Der Kletterer macht die Linie bis oben fertig. Was er dazutut, ist als ergänzt markiert.</summary>
    public void MacheFertig(Bergfrage q)
    {
        if (Entwurf(q) is not { } l) return; if (Abbruch is { } sperre) { HilftFertig(q, l, sperre); return; } if (KommtOben(q, l)) return;
        // In einer Wand geht es nach oben zu ihrem Rand, sonst zöge er quer zum Ausstieg einer bekannten Route hinüber (SPIELTEST-2, Punkt 13)
        int netz = WandAmEnde(l); IReadOnlyList<int>? weg = netz < 0 ? null : Hinauf(q, l, netz); bool quer = _quer;
        if (weg is not null) weg = BisOben(q, weg.ToArray(), netz);
        if (weg is null) { var v = Planer.Vorschlaege(Karte(q), q.Kopf, new[] { l.Ziel }, Oben(q).ToArray(), q.Wer, 1); if (v.Count == 0) return; weg = v[0].Linie.Felder; }
        var felder = l.Felder.ToList(); var er = Enumerable.Range(0, l.Anzahl).Select(l.Ergaenzt).ToList();
        foreach (int f in weg.Skip(1)) { felder.Add(f); er.Add(true); }
        Setze(q, Linie.Neu(G, _kern.Linienbuch.NeueId(), Linienart.Gezeichnet, felder, er, q.Wer)); _quer = quer;
    }

    /// <summary>Zwei oder drei Linien, wie die Figur sie auf ihrer Karte findet (P136). Los geht es am Fuß der Wand oder am Einstieg einer bekannten Route.</summary>
    public void SchlageVor(Bergfrage q)
    {
        BeginneNeu(q); _alleQuer = false;
        var gewaehlt = GezeigteRoute(q)?.Felder ?? Bergfelder(q);
        string wand = Wandkennung(gewaehlt);
        if (wand.Length > 0 && G.WandNachKurz(wand) is { } netz)
        {
            // Es geht um die Wand, die er vor sich hat (P225). Unten einsteigen, oben hinaus, sonst kommt er auf dem Wanderweg von hinten
            var (unten, oben) = Planer.Rand(netz.Nr);
            // Am liebsten dort, wo man bis an den Fels gehen kann
            var zuFuss = unten.Where(f => { foreach (int n in G.Nachbarn(f)) if (G.Z[n] < G.Z[f] && G.Art[n] <= Gelaende.Gehgelaende) return true; return false; }).ToArray();
            if (zuFuss.Length > 0) unten = zuFuss;
            double kante = oben.Length == 0 ? 0 : oben.Min(f => G.Z[f]);
            _vorschlaege = Planer.Vorschlaege(Karte(q), q.Kopf, unten, Oben(q).ToArray(), q.Wer, darf: f => G.Wand[f] == netz.Nr + 1 || G.Z[f] >= kante, kurz: Kurz.WennZuSchwer, wand: netz.Nr); _vorschlaege = OhneQuergaenge(q, _vorschlaege, netz.Nr);
        }
        // Ohne Wand geht es von unten nach oben, wo er einen Weg sieht
        if (_vorschlaege.Count == 0)
        {
            _vorschlaege = Planer.Vorschlaege(Karte(q), q.Kopf, Fuesse(q, gewaehlt), Oben(q).ToArray(), q.Wer); int durch = _vorschlaege.Count == 0 ? -1 : WandDurch(_vorschlaege[0].Linie);
            if (durch >= 0) _vorschlaege = OhneQuergaenge(q, _vorschlaege, durch); _alleQuer |= wand.Length > 0;
        }
        _keiner = _vorschlaege.Count == 0;
        if (!_keiner) NimmVorschlag(q, 0);
    }

    /// <summary>Mit dem Fernglas vom Fuß dieser Route aus die Wand ansehen und Linien suchen (WM-KIND, P188). Ja, wenn die Figur eine findet.</summary>
    /// <param name="sicher">Nur, was sie nach eigener Meinung schaffen.</param>
    internal bool SucheNeueLinie(Bergfrage q, string route, bool sicher)
    {
        if (G.Route(route) is not { Felder.Length: > 1 } r) return false; _route = route; var ich = _kern.Kartei[q.Wer]; Welt.Lernen.Fernglas(Karte(q), Kern.Welt.Blick.Von(ich, _kern.Eigenschaften).MitAlter(ich, _kern.Koerperregeln, q.Tag), r.Felder[0], Kern.Welt.Wetter.TagNr(q.Tag), true); SchlageVor(q);
        // Angeboten wird nur, was wirklich noch keiner gegangen ist. Am liebsten etwas, das sie schaffen können
        bool Neu(Vorschlag v) => v.Linie.Felder.Count(f => G.RoutenAmFeld(f).Any(Welt.Jahr.Kennt)) < v.Linie.Anzahl * SchonBegangen; _vorschlaege = _vorschlaege.Where(Neu).OrderBy(v => (int)v.Meinung.Zutrauen).ToArray(); if (_vorschlaege.Count == 0 || sicher && (int)_vorschlaege[0].Meinung.Zutrauen > 0) return false; NimmVorschlag(q, 0); return true;
    }
    private const double SchonBegangen = .4;
    /// <summary>Lässt sich die Linie so, wie sie da ist, planen?</summary>
    public bool KannPlanen(Bergfrage q) => Entwurf(q) is { Anzahl: > 1 } l && Planer.Ende(l, Karte(q), q.Kopf).Geht;

    /// <summary>Wo die bekannten Routen losgehen, die unterhalb der gewählten Stelle anfangen, sonst nähme er den Einstieg, der schon oben liegt.</summary>
    private int[] Fuesse(Bergfrage q, IReadOnlyList<int> gewaehlt)
    {
        var alle = Routen(q).Select(r => r.Felder[0]).Distinct().ToArray();
        if (alle.Length == 0 || gewaehlt.Count == 0) return alle;
        double mitte = (gewaehlt.Min(f => G.Z[f]) + gewaehlt.Max(f => G.Z[f])) / 2;
        return alle.Where(f => G.Z[f] < mitte).ToArray();
    }

    public void NimmVorschlag(Bergfrage q, int nr)
    {
        if (nr < 0 || nr >= _vorschlaege.Count) return;
        var v = _vorschlaege; _gewaehlt = nr;
        Setze(q, v[nr].Linie); _quer = _alleQuer;
    }

    // ---- Markierte Stellen und Umwege ----------------------------------------------------------------------------------------------------------------

    private IReadOnlyList<Markierung>? _marken;
    private IReadOnlyList<Markierung> Marken(Bergfrage q) => _marken ??= Entwurf(q) is { } l ? Planer.Markiere(l, Karte(q), q.Kopf).Where(m => m.Von >= _fest).ToArray() : Array.Empty<Markierung>();

    public void Marke(Bergfrage q, int nr)
    {
        var m = Marken(q);
        if (nr < 0 || nr >= m.Count || nr == _stelle || Entwurf(q) is not { } l) { _stelle = -1; _umwege = Array.Empty<Umweg>(); return; }
        _stelle = nr; _feld = m[nr].Feld;
        _umwege = Planer.Umwege(l, m[nr], Karte(q), q.Kopf).Where(u => u.Von >= _fest).ToArray();
    }

    public void NimmUmweg(Bergfrage q, int nr) { if (nr >= 0 && nr < _umwege.Count) Setze(q, _umwege[nr].Linie); }

    /// <summary>Was gerade gemerkt wurde. Die Seite sagt es, bis man auf ihr etwas anderes tut.</summary>
    private Planlinie? _gemerkt;
    public void Merke(Bergfrage q)
    {
        if (Vorrat.Entwurf is not { } e || !Gehoert(q, e)) return;
        string s = string.Join(',', e.Felder); _gemerkt = e;
        if (Vorrat.Gemerkt.FirstOrDefault(p => p.Gegend == e.Gegend && p.Route == e.Route && string.Join(',', p.Felder) == s) is not { } schon) Vorrat.Gemerkt.Add(e); else if (e.Eigene && e.Name.Length > 0) schon.Name = e.Name;
    }

    /// <summary>Diese Linie wird geplant, vor der Tour als Route und am Berg als neuer Weg. Sie darf in der Wand enden, wenn man von dort abseilen kann (P340).</summary>
    public bool Plane(Bergfrage q)
    {
        if (UeberAbbruch(q)) return false; if (Entwurf(q) is not { } l || l.Anzahl < 2 || _umplanen.Length > 0 && _fest > 0 && !_kern.Werte.KannUmplanen || !Planer.Ende(l, Karte(q), q.Kopf).Geht) return false;
        _kern.Werte.RouteNehmen(MitFussweg(q, l));
        return true;
    }

    /// <summary>Die auf der Seite gewählte bekannte Route wird geplant.</summary>
    public bool PlaneRoute(Bergfrage q)
    {
        if (GezeigteRoute(q) is not { } r) return false;
        _kern.Werte.RouteNehmen(Plan(q, Linie.Aus(r)));
        return true;
    }

    /// <summary>Zeichnet die Linie, die nächsten Felder, die markierten Stellen und die Umwege ein.</summary>
    private void LinieImBild(Bergfrage q, JsonArray linien, JsonArray ringe, JsonArray marken)
    {
        var l = Entwurf(q); if (Abbruch is { } sperre) foreach (int f in sperre) marken.Add(new JsonObject { ["nr"] = -1, ["feld"] = f, ["art"] = "schwer", ["an"] = true });
        for (int i = 0; i < _vorschlaege.Count; i++) if (i != _gewaehlt) linien.Add(Strich("umweg", _vorschlaege[i].Linie.Felder));
        if (l is not null)
        {
            if (Fussweg(q, l) is { Length: > 0 } fuss) linien.Add(Strich("fussweg", fuss.Append(l.Start)));
            // Der helle Strich zuerst ganz, darüber die Stücke, die der Kletterer ergänzt hat
            if (_fest > 1) linien.Add(Strich("spur", l.Felder.Take(_fest)));
            linien.Add(Strich("weg", l.Felder.Skip(Math.Max(0, _fest - 1))));
            // Was zwischen zwei Klicks liegt, verbindet er immer. Gestrichelt ist nur, was er am Ende allein dazugetan hat
            foreach (var s in l.Stuecke().Where(s => (s.Merkmal & Stueckmerkmal.Ergaenzt) != 0 && s.Bis == l.Anzahl - 1)) linien.Add(Strich("luecke", l.Felder.Skip(Math.Max(0, s.Von - 1)).Take(s.Bis - s.Von + 3)));
            foreach (var u in _umwege) linien.Add(Strich("umweg", u.Linie.Felder.Skip(Math.Max(0, u.Von - 1)).Take(u.Felder.Count + 2)));
            var m = Marken(q);
            // Am Berg steht Gefahr als Zone da, dort sind nur die schweren Stellen markiert
            bool genau = Genau(q); for (int i = 0; i < m.Count; i++) if (genau || m[i].Art == Markierungsart.Schwer) marken.Add(new JsonObject { ["nr"] = i, ["feld"] = m[i].Feld, ["art"] = m[i].Art == Markierungsart.Gefahr ? "gefahr" : "schwer", ["an"] = i == _stelle });
        }
        int ende = l?.Ziel ?? _start;
        if (ende >= 0)
        {
            if (l is null) ringe.Add(ende);
            if (Genau(q)) foreach (int n in G.Nachbarn(ende)) if (l is null || l.Platz(n) < 0) ringe.Add(n);
        }
    }

    /// <summary>Die Werte der Seite zum Ziehen einer Linie (Vorlage new_route.png).</summary>
    public JsonObject Linienseite(Bergfrage q)
    {
        var l = Entwurf(q); int felder = l?.Anzahl ?? 0; var zeilen = new JsonArray(); string meinung = "", grund = ""; bool oben = false, bis = false; var wert = new JsonArray();
        if (l is not null)
        {
            var fuss = Fussweg(q, l); if (fuss.Length > 0) zeilen.Add(Zeile(T("seite.linie_fussweg"), Fmt.Meter(Math.Round(Weit(fuss.Append(l.Start).ToArray()) / 10) * 10), fuss.Any(Klettert) ? "achtung" : ""));
            var r = NurRoute(l); felder = r.Anzahl;
            var m = Planer.Beurteile(r, Karte(q), q.Kopf);
            var (gefahr, da) = Schlimmste(q, r); int schlaf = r.Felder.Count(f => G.Lager[f] >= 2 && !Karte(q).Grau(f)), nie = r.Unbekannte(Karte(q));
            zeilen.Add(Zeile(T("seite.linie_hoehe"), Fmt.Meter(m.AufstiegM)));
            zeilen.Add(Zeile(T("seite.route_schwerste"), Schwerste(q, r), TrautArt[(int)m.Zutrauen] == "ok" ? "" : "achtung"));
            zeilen.Add(Zeile(T("seite.linie_gefahr"), gefahr, da ? "achtung" : ""));
            zeilen.Add(Zeile(T("seite.linie_schlafplaetze"), schlaf == 0 ? T("seite.linie_noch_keine") : Fmt.Zahl(schlaf), schlaf == 0 && m.Tage > 1 ? "achtung" : ""));
            if (nie > 0) zeilen.Add(Zeile(T(nie == 1 ? "seite.linie_nie_eins" : "seite.linie_nie", ("zahl", nie)), "", "achtung"));
            foreach (var z in Wert(q, r)) wert.Add(z);
            meinung = (_quer ? T("seite.linie_quer") + " " : "") + string.Join(' ', m.Saetze.Where(x => x.Schluessel is not ("linie.kein_gipfel" or "linie.kein_stand")).Select(_kern.Texte.Hole));
            // Ein Ende in der Wand ist erlaubt, wenn man dort abseilen kann. Dann steht da, was das heißt, statt dass der Knopf gesperrt ist (P340)
            var (wo, geht) = Planer.Ende(l, Karte(q), q.Kopf); bis = Abbruch is not null ? IstFertig(q) : KommtOben(q, l); oben = geht && l.Anzahl > 1;
            bool weg = UeberAbbruch(q); if (Abbruch is not null) oben &= bis && !weg; grund = weg ? T("karriere_kindheit.band_weg") : Abbruch is not null && !bis ? T("karriere_kindheit.band_unten") : !geht ? T("linie.kein_stand") : bis ? "" : T(wo == Linienende.InDerWand ? "seite.linie_ende_wand" : "seite.linie_ende_unten");
        }
        else if (_keiner) meinung = T("seite.linie_kein_vorschlag");
        var stelle = new JsonObject();
        if (_stelle >= 0 && _stelle < Marken(q).Count)
            stelle = new JsonObject
            {
                ["titel"] = T(Marken(q)[_stelle].Art == Markierungsart.Gefahr ? "seite.linie_stelle_gefahr" : "seite.linie_stelle_schwer"),
                ["umwege"] = new JsonArray(_umwege.Select((u, i) => (JsonNode?)new JsonObject { ["nr"] = i, ["text"] = string.Join(' ', u.Saetze.Select(_kern.Texte.Hole)) }).ToArray()),
            };
        return new JsonObject
        {
            ["linienname"] = Arbeitsname(q), ["felder"] = l is null ? "" : T(felder == 1 ? "seite.linie_ein_feld" : "seite.linie_felder", ("zahl", felder)),
            ["zeilen"] = zeilen, ["wert"] = wert, ["meinung"] = meinung, ["feld"] = _feld >= 0 && Genau(q) ? Feld(q, _feld) : new JsonObject(), ["stelle"] = stelle,
            ["vorschlaege"] = new JsonArray(_vorschlaege.Select((v, i) => (JsonNode?)new JsonObject { ["nr"] = i, ["an"] = i == _gewaehlt, ["text"] = Schwerste(q, v.Linie), ["art"] = TrautArt[(int)v.Meinung.Zutrauen] == "ok" ? "" : "achtung" }).ToArray()),
            ["kann_zurueck"] = KannZurueck(l), ["kann_loeschen"] = l is not null && l.Anzahl > Math.Max(1, _fest) || _start >= 0, ["kann_fertig"] = l is not null && !bis && (Abbruch is null || Weitergezeichnet(q) && !UeberAbbruch(q)), ["oben"] = oben, ["grund"] = grund,
            ["fertig"] = T("seite.linie_fertig", ("name", Abbruch is not null && _kern.Kartei.Finde(_kern.Kindheit!.Mentor) is { } m1 ? m1.Vorname : q.Name)), ["umplanen"] = _fest > 0,
            ["genau"] = Genau(q), ["zone"] = Zonenkasten(q),
            ["bekannte"] = new JsonArray(Vorbei(q).Select(x => (JsonNode?)new JsonObject { ["id"] = x.Route.Id, ["name"] = Routenname(x.Route.Id, x.Route.Name) }).ToArray()),
        };
    }

    // ---- Bericht -----------------------------------------------------------------------------------------------------------------------------------------

    /// <summary>Was die fertige Tour wert war (Tourbericht.Zeilen, P316). Der Verlauf kommt von dem, der die Tour führt.</summary>
    public IEnumerable<JsonObject> Berichtszeilen(Tourverlauf v, int wer, Func<int, bool> istFrau)
    {
        var w = _kern.TourwertungFuer(istFrau).Rechne(v).Von(wer);
        if (w is null) yield break;
        foreach (var z in Tourbericht.Zeilen(w, _kern.Wertregeln))
        {
            string wert = z.Art is "ansehen" or "ruhm" && double.TryParse(z.Wert.Werte.GetValueOrDefault("zahl"), System.Globalization.CultureInfo.InvariantCulture, out double x) ? Fmt.Zahl(x) : _kern.Texte.Hole(z.Wert);
            yield return Zeile(_kern.Texte.Hole(z.Name), wert, z.Art == "neu" ? "ok" : "");
        }
    }
}
