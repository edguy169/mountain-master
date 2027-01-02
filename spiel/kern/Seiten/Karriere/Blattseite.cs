using System.Text.Json.Nodes;
using MountainMaster.Kern.Karriere;

namespace MountainMaster.Kern.Seiten.Karriere;

/// <summary>Ein Knopf auf einer Seite der Karriere. Geht er nicht, steht der Grund dabei, und zwar vor dem Drücken.</summary>
public sealed record Knopf(string Id, string Text, Func<string?> Tun, string Grund = "", bool Haupt = false)
{
    /// <summary>Gilt gerade, etwa der gewählte Eintrag einer Reihe.</summary>
    public bool An { get; init; }
    /// <summary>Eine Farbe aus karriere.css, leer für die übliche.</summary>
    public string Ton { get; init; } = "";
    /// <summary>Zeigt nur etwas und ändert nichts. Wer aufgehört hat, kann nur noch solche drücken (WM-FUNDE, O F25).</summary>
    public bool NurAnsehen { get; init; }
}

/// <summary>Knöpfe nebeneinander, von denen einer gilt, mit einem Wort davor oder ohne.</summary>
public sealed record Wahlreihe(string Name, params Knopf[] Knoepfe);

/// <summary>Eine Zeile: Name, Wert und was man daran ändern kann.</summary>
/// <param name="Art">ok, achtung oder leer.</param>
public sealed record Blattzeile(string Name, string Wert, string Art = "", params Knopf[] Knoepfe)
{
    /// <summary>Mit Pfeil links und rechts, null ohne.</summary>
    public Action<int>? Pfeile { get; init; }
    /// <summary>Der Pfeil nach links ginge nirgends hin und ist grau (WM-FUNDE 2, O F42).</summary>
    public bool OhneZurueck { get; init; }
    public string Id { get; init; } = "";
    public int Gesicht { get; init; }
    /// <summary>Alle Werte zum Aufklappen und welcher gilt.</summary>
    public IReadOnlyList<string>? Liste { get; init; } public int Stelle { get; init; }
    /// <summary>Was ganz vorn steht, etwa Tag oder Platz, und was klein darunter steht, nur wenn es etwas Neues sagt.</summary>
    public string Vorn { get; init; } = ""; public string Unten { get; init; } = "";
    /// <summary>Ein Gesicht ohne Nummer, für die Toten von früher.</summary>
    public JsonObject? Bild { get; init; }
    /// <summary>Die ganze Zeile ist ein Knopf.</summary>
    public Knopf? Klick { get; init; }
    /// <summary>Eine Zwischenüberschrift.</summary>
    public bool Kopf { get; init; }
    /// <summary>Ein Balken von 0 bis 10, unter 0 ohne.</summary>
    public int Balken { get; init; } = -1;
}

/// <summary>Ein Kasten oder Blatt Papier mit Überschrift.</summary>
/// <param name="Ort">links, rechts oder breit.</param>
/// <param name="Papier">Papier für das, was die Figur sich denkt oder was zu entscheiden ist, sonst ein Kasten.</param>
public sealed record Block(string Id, string Titel, string Ort, bool Papier, IReadOnlyList<Blattzeile> Zeilen, params Knopf[] Knoepfe)
{
    public IReadOnlyList<string> Text { get; init; } = Array.Empty<string>();
    public JsonObject? Foto { get; init; }
    /// <summary>Ein Feld zum Suchen mit dem, was gerade darin steht, null ohne.</summary>
    public string? Suche { get; init; } public string Suchwort { get; init; } = "";
    /// <summary>Wessen Kopf groß neben der Überschrift steht, 0 ohne. Die Toten von früher haben nur ein Bild und keine Nummer.</summary>
    public int Gesicht { get; init; } public JsonObject? Bild { get; init; }
    /// <summary>Was rechts neben der Überschrift steht.</summary>
    public string Neben { get; init; } = "";
    /// <summary>Kurze Angaben nebeneinander, oben das Wort, darunter der Wert.</summary>
    public IReadOnlyList<Blattzeile> Zahlen { get; init; } = Array.Empty<Blattzeile>();
    public IReadOnlyList<Wahlreihe> Wahl { get; init; } = Array.Empty<Wahlreihe>();
    /// <summary>Kleine Schildchen, etwa Eigenschaften.</summary>
    public IReadOnlyList<string> Schilder { get; init; } = Array.Empty<string>();
    /// <summary>Die Überschrift ist ein Knopf und führt auf die Seite, die mehr dazu zeigt.</summary>
    public Knopf? Hin { get; init; }
    public IEnumerable<Knopf> AlleKnoepfe => (Hin is null ? Knoepfe : Knoepfe.Append(Hin)).Concat(Wahl.SelectMany(w => w.Knoepfe)).Concat(Zeilen.SelectMany(z => z.Klick is null ? z.Knoepfe : z.Knoepfe.Append(z.Klick)));
}

/// <summary>
/// Die Seiten von Teil B sind aus Kästen mit Zeilen und Knöpfen gebaut, die alle aus dem Kern kommen. Jeder Knopf steht genau einmal hier, mit dem, was er tut und warum er gerade nicht geht. Die Oberfläche kennt nur seine Kennung.
/// </summary>
public abstract class Blattseite : Karriereseite
{
    /// <summary>Ein Knopf, der auf eine andere Seite führt.</summary>
    protected static Knopf Zu(string id, string text, string seite, Action? vorher = null) => new(id, text, () => { vorher?.Invoke(); return seite; }) { NurAnsehen = seite != Karriereseitennamen.Tour };
    private protected Blattseite(Spielkern kern, Karriereablauf ablauf, string name, string text, params Angabe[] mehr) : base(kern, ablauf, name, text, mehr.Prepend(new Angabe("bloecke", Typ.Liste, BlockText)).Prepend(new Angabe("titel", Typ.Text, "Überschrift der Seite, kann leer sein")).Prepend(new Angabe("reiter", Typ.Liste, "Knöpfe neben der Überschrift, von denen einer gilt")).Prepend(new Angabe("oben", Typ.Liste, "Knöpfe ganz rechts neben der Überschrift")).Prepend(new Angabe("zurueck", Typ.Text, "Beschriftung des Pfeils, leer ohne")).ToArray())
    {
        Auswahl("knopf", "Ein Knopf in einem Kasten (Antwort werte oder zeige)", d => Finde(Text(d, "id")) is { Grund.Length: 0 } k ? k.Tun() : null, new Angabe("id", Typ.Text, "Kennung des Knopfs"));
        Auswahl("zeile_aendern", "Ein Pfeil an einer Zeile (Antwort werte)", d => { Zeile(Text(d, "zeile"))?.Pfeile?.Invoke(Math.Sign(Zahl(d, "richtung"))); return null; }, SeitenHilfe.ZeileAendern);
        Auswahl("zeile_waehlen", "Ein Eintrag aus der aufgeklappten Liste (Antwort werte)", d => { if (Zahl(d, "nr") is >= 0 and var nr && Zeile(Text(d, "zeile")) is { Liste: { } l } z && nr < l.Count) z.Pfeile?.Invoke(SeitenHilfe.Stelle + nr); return null; }, SeitenHilfe.ZeileWaehlen);
        Auswahl("suchen", "Was im Suchfeld steht (Antwort werte)", d => { Suche(Text(d, "text").Trim()); return null; }, new Angabe("text", Typ.Text, "der Text"));
        Auswahl("zurueck", "Der Pfeil neben der Überschrift (Antwort zeige)", _ => Zurueck);
    }
    private const string BlockText = "die Kästen der Seite, je id, titel, ort (links, rechts, breit), papier (ja oder nein), text (fertige Sätze), zeilen (je id, name, wert, art, gesicht (fehlt ohne), pfeile (ja oder nein), anschlag (-1, wenn es nach links nicht geht, fehlt sonst), liste und stelle, knoepfe, vorn, unten, klick (die ganze Zeile ist ein Knopf), kopf (Zwischenüberschrift) und balken (0 bis 10), die letzten fehlen ohne), knoepfe (je id, text, grund (warum er nicht geht, leer, wenn er geht), haupt, an und ton), hin (die Überschrift als Knopf, fehlt ohne), zahlen (wie zeilen, nebeneinander), wahl (je name und knoepfe), schilder, neben, gesicht, suche (Text im Suchfeld, fehlt ohne), suchwort (was im leeren Suchfeld steht) und foto (ordner, nebenan, ziel, route, felder, umriss (Punkte von 0 bis 1) und titel, fehlt ohne)";

    /// <summary>Ist er an diesem Tag noch verletzt oder krank? Er darf trotzdem los, aber es steht dabei, bis wann (WM-FUNDE, S F15).</summary>
    protected IEnumerable<Blattzeile> NochVerletzt(DateOnly ab) { if (K.SpielerLebt && K.Leute.KrankBis(K.Spieler) is { } bis && bis > ab) yield return new Blattzeile(T("karriere_zuhause.gesundheit"), T(K.Leute.KannLos(K.Spieler, ab) ? "karriere_zuhause.verletzt_los" : "karriere_zuhause.krank_nicht_los", ("tag", F.TagMonat(bis))), "achtung"); }
    /// <summary>Was auf allen Seiten steht, wenn die eigene Figur tot ist.</summary>
    protected Block EndeBlock => new Block("ende", T("karriere_zuhause.ende"), "breit", true, Array.Empty<Blattzeile>()) { Text = new[] { K.Bestand.Finde(K.Spieler) is { Todestag: { } t } m ? T("karriere_zuhause.gestorben", ("name", m.Name), ("tag", F.Tag(t))) : T("karriere_zuhause.niemand") } };
    protected abstract IEnumerable<Block> Bloecke();
    protected virtual string Titel => "";
    protected virtual string? Zurueck => null;
    /// <summary>Knöpfe neben der Überschrift, von denen einer gilt, und Knöpfe ganz rechts.</summary>
    protected virtual IEnumerable<Knopf> Reiter => Array.Empty<Knopf>();
    protected virtual IEnumerable<Knopf> Oben => Array.Empty<Knopf>();
    protected virtual void Suche(string text) { }
    protected virtual void Mehr(JsonObject o) { }

    /// <summary>Nach dem Aufhören bleibt alles zum Ansehen da, aber ohne die Knöpfe und Pfeile, die etwas ändern.</summary>
    private bool NurLesen => K.SpielerLebt && Vorbei;
    private Knopf[] Erlaubt(IEnumerable<Knopf> l) => NurLesen ? l.Where(k => k.NurAnsehen).ToArray() : l.ToArray();
    private IEnumerable<Block> Kaesten() => !NurLesen ? Bloecke() : Bloecke().Select(b => b with { Knoepfe = Erlaubt(b.Knoepfe), Wahl = b.Wahl.Select(w => w with { Knoepfe = Erlaubt(w.Knoepfe) }).Where(w => w.Knoepfe.Length > 0).ToArray(), Zeilen = b.Zeilen.Select(z => z with { Knoepfe = Erlaubt(z.Knoepfe), Pfeile = null, Liste = null, Klick = z.Klick is { NurAnsehen: true } k ? k : null }).ToArray() });
    private Knopf? Finde(string id) => Kaesten().SelectMany(b => b.AlleKnoepfe).Concat(Erlaubt(Reiter)).Concat(Erlaubt(Oben)).FirstOrDefault(k => k.Id == id);
    private Blattzeile? Zeile(string id) => Kaesten().SelectMany(b => b.Zeilen).FirstOrDefault(z => z.Id == id && z.Pfeile is not null);

    protected sealed override void Fuelle(JsonObject o)
    {
        JsonObject K1(Knopf k) => new() { ["id"] = k.Id, ["text"] = k.Text, ["grund"] = k.Grund, ["haupt"] = k.Haupt, ["an"] = k.An, ["ton"] = k.Ton };
        JsonObject Z1(Blattzeile z)
        {
            var q = new JsonObject { ["id"] = z.Id, ["name"] = z.Name, ["wert"] = z.Wert, ["art"] = z.Art, ["frei"] = true, ["pfeile"] = z.Pfeile is not null, ["knoepfe"] = Liste(z.Knoepfe.Select(K1)) }; if (z.Bild is not null) q["gesicht"] = z.Bild; else if (z.Gesicht != 0) q["gesicht"] = Gesicht(z.Gesicht);
            if (z.Liste is { } l) { q["liste"] = Texte(l); q["stelle"] = z.Stelle; } if (z.Vorn.Length > 0) q["vorn"] = z.Vorn; if (z.Unten.Length > 0) q["unten"] = z.Unten; if (z.Klick is not null) q["klick"] = K1(z.Klick); if (z.OhneZurueck) q["anschlag"] = -1; if (z.Kopf) q["kopf"] = true; if (z.Balken >= 0) q["balken"] = z.Balken; return q;
        }
        o["reiter"] = Liste(Erlaubt(Reiter).Select(K1)); o["oben"] = Liste(Erlaubt(Oben).Select(K1));
        o["titel"] = Titel; o["zurueck"] = Zurueck is null ? "" : T("karriere_zuhause.zurueck");
        o["bloecke"] = Liste(Kaesten().Select(b =>
        {
            var j = new JsonObject
            {
                ["id"] = b.Id, ["titel"] = b.Titel, ["ort"] = b.Ort, ["papier"] = b.Papier, ["text"] = Texte(b.Text), ["knoepfe"] = Liste(b.Knoepfe.Select(K1)),
                ["zeilen"] = Liste(b.Zeilen.Select(Z1)),
            };
            if (b.Suche is not null) (j["suche"], j["suchwort"]) = (b.Suche, b.Suchwort); if (b.Hin is not null) j["hin"] = K1(b.Hin); if (b.Foto is not null) j["foto"] = b.Foto; if (b.Bild is not null) j["gesicht"] = b.Bild; else if (b.Gesicht != 0) j["gesicht"] = Gesicht(b.Gesicht); if (b.Neben.Length > 0) j["neben"] = b.Neben;
            if (b.Zahlen.Count > 0) j["zahlen"] = Liste(b.Zahlen.Select(Z1)); if (b.Wahl.Count > 0) j["wahl"] = Liste(b.Wahl.Select(w => new JsonObject { ["name"] = w.Name, ["knoepfe"] = Liste(w.Knoepfe.Select(K1)) })); if (b.Schilder.Count > 0) j["schilder"] = Texte(b.Schilder); return j;
        }));
        Mehr(o);
    }

    // ---- Was mehrere Seiten brauchen ------------------------------------------------------------------------------------------------------

    /// <summary>Ein Schritt in einer Auswahl oder gleich an eine Stelle.</summary>
    protected static int Schritt(int jetzt, int richtung, int zahl) => zahl == 0 ? 0 : richtung >= SeitenHilfe.Stelle ? Math.Min(richtung - SeitenHilfe.Stelle, zahl - 1) : ((jetzt + Math.Sign(richtung)) % zahl + zahl) % zahl;
    /// <summary>Der Weg zu Fuß, wie er für diese Fahrt gewählt ist, auch wenn ein Stück geflogen wird.</summary>
    protected Anmarschauskunft Fussweg(Fahrt f) => K.Zeit.Anmarsch(f.Ziel, f.Abreise.Year, K.Zeit.Reisewege(f)?.Berg.Any(b => b.An && b.Fliegt) == true);
    protected string M(int betrag) => T("karriere_zuhause.geld", ("m", F.Zahl(betrag)));
    protected string Tage(int n) => T(n == 1 ? "karriere_reise.ein_tag" : "karriere_reise.tage", ("zahl", F.Zahl(n)));
    protected string Von(DateOnly a, DateOnly b) => T("karriere_reise.von_bis", ("zeit", F.VonBis(a, b)), ("jahr", b.Year));
    /// <summary>Ziele ohne Gipfel, etwa eine Durchquerung, haben keine Höhe. Dann steht auch keine da.</summary>
    protected string Hoehe(double meter) => meter > 0 ? F.Meter(meter) : "";
    protected static string Mit(params string[] teile) => string.Join(", ", teile.Where(t => t.Length > 0));
    /// <summary>Höchstens so viele Namen, dann „und 6 weitere“.</summary>
    protected string Namen(IEnumerable<int> leute, int hoechstens) => leute.Select(NameVon).Where(n => n.Length > 0).ToArray() is var l && l.Length > hoechstens + 1 ? T("karriere_zuhause.und_weitere", ("namen", string.Join(", ", l.Take(hoechstens))), ("zahl", l.Length - hoechstens)) : string.Join(", ", l);
    protected string Namen(IEnumerable<int> leute) => string.Join(", ", leute.Select(NameVon).Where(n => n.Length > 0));

    /// <summary>Wie eine Route heißt. Eine Linie, die noch keiner geklettert ist, hat keinen Namen, dann steht da, in welcher Seite des Bergs sie liegt.</summary>
    protected string Routenname(string ziel, string route)
    {
        if (route.Length == 0) return T("karriere_tour.route_offen");
        // Sie heißt so wie später am Berg: wie in dieser Welt, sonst wie im Tourenbuch
        if (K.Ruhm.Routenname(ziel, route) is { Length: > 0 } eigen) return eigen; if (Kern.Werte.Routenname(route, K.Zeit.KarteVon(ziel)) is { Length: > 0 } buch) return buch;
        var r = K.Fern.Routen(ziel).FirstOrDefault(r => r.Id == route); if (r is { Name.Length: > 0 }) return r.Jahr < Startregeln.ErstesJahr ? Kern.Bergnamen.Buchname(r.Name, Kern.Texte.Sprache == MountainMaster.Kern.Texte.Grundsprache) : r.Name; string seite = K.Fern.SeiteVon(ziel, route); return seite.Length > 0 ? T("karriere_tour.linie_" + seite) : T("karriere_tour.linie_neu");
    }

    /// <summary>Was das aufgeklebte Foto zeigen soll (Merkliste 55): die Karte, den Berg und die Linie. Ohne Karte bleibt der Umriss der Route, und gibt es auch den nicht, steht nichts da.</summary>
    protected JsonObject? Foto(string ziel, string route, Planlinie? linie = null)
    {
        string karte = K.Zeit.KarteVon(ziel); if (karte.Length == 0) return null; bool da = K.Zeit.HatKarte(ziel);
        var h = linie is null && route.Length > 0 ? K.Fern.Hoehen(ziel, route) : Array.Empty<double>(); double tief = h.DefaultIfEmpty(0).Min(), hoch = Math.Max(tief + 1, h.DefaultIfEmpty(0).Max()); int schritt = Math.Max(1, h.Count / 40);
        return new JsonObject
        {
            ["umriss"] = new JsonArray(Enumerable.Range(0, h.Count).Where(i => i % schritt == 0 || i == h.Count - 1).Select(i => (JsonNode?)new JsonArray(Math.Round(i / (double)Math.Max(1, h.Count - 1), 3), Math.Round((h[i] - tief) / (hoch - tief), 3))).ToArray()),
            ["ordner"] = da ? karte : "", ["nebenan"] = da && Karten.IstNebenan(Kern.Wurzel, karte), ["ziel"] = ziel, ["route"] = linie is null ? route : "", ["felder"] = new JsonArray((linie?.Felder ?? (route.Length > 0 ? K.Fern.Felder(ziel, route) : Array.Empty<int>())).Select(f => (JsonNode?)f).ToArray()),
            ["titel"] = route.Length > 0 || linie is not null ? T("karriere_tour.berg_route", ("berg", Bergname(ziel)), ("route", linie is null ? Routenname(ziel, route) : Linienname(linie))) : Bergname(ziel),
        };
    }
    /// <summary>Häfen, Flugplätze, Straßenorte und Basislager stehen auf Deutsch in den Daten, hier heißen sie wie in der gewählten Sprache. Was in Klammern oder nach einem Komma steht, ist nur eine Anmerkung.</summary>
    protected new string Ort(string name) => Kern.Texte.Sprache == MountainMaster.Kern.Texte.Grundsprache && K.Regeln.Daten["reisen"].GetProperty("namen_en").TryGetProperty(name, out var en) ? en.GetString()! : base.Ort(name.Split(" (")[0].Split(", ")[0]);
    /// <summary>Womit er fährt, in einer Zeile: hin, zurück, wenn es anders ist, und was es ihn kostet.</summary>
    protected string Zahler(Reiseauskunft q, Fahrt? f) => q.Zahlt == Reisezahler.Expedition && f is not { Art: Fahrtart.Expedition } ? T("karriere_anreise.zahlt_andere") : T("karriere_anreise.zahlt_" + q.Zahlt.ToString().ToLowerInvariant());
    protected string Reisewort(Reiseauskunft q, Fahrt? f = null)
    {
        string Wort(Reisezeile z) => z.Fahrer > 0 ? T("karriere_anreise.mitfahren", ("name", NameVon(z.Fahrer))) : T("karriere_anreise.art_" + z.Art.ToString().ToLowerInvariant()); var hin = q.Hin.FirstOrDefault(z => z.An); var zurueck = q.Zurueck.FirstOrDefault(z => z.An); string weg = hin is null ? "" : Wort(hin), heim = q.Bleibt ? T("karriere_anreise.dort") : zurueck is null ? "" : Wort(zurueck);
        string was = weg.Length == 0 || weg == heim || heim.Length == 0 ? (weg.Length > 0 ? weg : heim) : T(q.Bleibt ? "karriere_anreise.hin_und_bleiben" : "karriere_anreise.hin_und_zurueck", ("hin", weg), ("zurueck", heim)); if (q.Zahlt != Reisezahler.Selbst) return T("karriere_anreise.bezahlt", ("womit", was), ("wer", Zahler(q, f))); return hin is null ? was : T("karriere_anreise.kurz", ("womit", was), ("m", q.Kosten == 0 ? T("karriere_anreise.umsonst") : M(q.Kosten)));
    }
    /// <summary>Was die Tour ungefähr wert ist, wenn sie gelingt, und womit sie die Ersten wären (P316).</summary>
    protected Blattzeile? Wertzeile(Tourwert? w, bool abenteuer = false)
    {
        if (w is null) return null; string Rund(double x) => F.Zahl(x < 10 ? Math.Round(x) : Math.Round(x / Math.Pow(10, Math.Floor(Math.Log10(x)) - 1)) * Math.Pow(10, Math.Floor(Math.Log10(x)) - 1)); string erste = string.Join(", ", w.Erste.Take(2).Select(a => T("karriere_ruhm.chronikart_" + a.ToString().ToLowerInvariant() + (abenteuer && a == Chronikart.Erstbesteigung ? "_abenteuer" : ""))));
        return new(T("karriere_tour.wert"), w.SchonGemacht && w.Erste.Count == 0 ? T("karriere_tour.wert_schon") : T(w.Ruhm < 1 ? "karriere_tour.wert_szene" : "karriere_tour.wert_etwa", ("ansehen", Rund(w.Ansehen)), ("ruhm", Rund(w.Ruhm)))) { Unten = erste };
    }
    /// <summary>Was mit einer großen Expedition oder einem eigenen Team auf derselben Genehmigung ausgemacht ist (P235).</summary>
    protected Block? Mitlauf(Fahrt f)
    {
        var x = K.Expeditionen; bool sie = false; int team = f.Nr; if (x.Mitlauf(f.Nr) is not { } m) { team = x.TeamBei(f.Nr); if (team == 0 || x.Mitlauf(team) is not { } n) return null; (m, sie) = (n, true); } if (K.Fahrten.Finde(sie ? team : m.Dach) is not { } andere || K.Fahrten.Finde(team) is not { } t) return null;
        return new Block("mitlauf", T(sie ? "karriere_fahrt.mitlauf_sie" : "karriere_fahrt.mitlauf", ("name", NameVon(andere.Leiter))), "rechts", false, Array.Empty<Blattzeile>()) { Text = x.Mitlaufzeilen(m.Dach, t.Leute.Count, m.Was, sie).ToArray() };
    }
    /// <summary>Wofür das Geld der Expedition ist. Die eigene Reise zahlt jeder selbst, in der Kasse stehen nur Fracht und Gepäck und die Reise der Leute im Basislager (WM-NACHFIX N19).</summary>
    protected string Postenname(Fahrt f, Zahlgrund was) => was == Zahlgrund.Reise && f.Art == Fahrtart.Expedition ? T(K.Expeditionen.Von(f.Nr)?.Posten > 0 ? "karriere_leiten.fracht_helfer" : "karriere_leiten.fracht") : Kern.Texte.Hole(MountainMaster.Kern.Karriere.Geld.Geldtexte.Von(new Buchung(K.Heute, was.ToString(), 0)));
    /// <summary>Kann keiner von ihnen die schwerste Stelle vorsteigen, steht es da (WM-NACHFIX, 5B F14).</summary>
    protected string KeinerVor(Fahrt f, IEnumerable<int> leute) => (K.Seiten as Seitenthema)?.Linien.ContainsKey(f.Nr) == true || leute.ToArray() is var l && K.Planung.KannVor(l, f.Ziel, f.Route) ? "" : T(l.Length == 1 ? "karriere_planung.keiner_vor_allein" : "karriere_planung.keiner_vor");
    /// <summary>Die Fahrt, zu der ihn jemand einlädt, null bei allen anderen Fragen.</summary>
    protected Fahrt? Eingeladen(Karrierefrage q) => q.Art is "expeditionen/einladung" or "planung/mitkommen" or "beziehungen/platz_angebot" ? K.Fahrten.Finde((int)q.Zahl) : q.Art == "planung/weiter_mit" && int.TryParse(q.Angabe, System.Globalization.CultureInfo.InvariantCulture, out int nr) ? K.Fahrten.Finde(nr) : null;
    /// <summary>Was ihm für diese Tour noch fehlt, mit dem Knopf zum Kaufen (P139, P140).</summary>
    /// <summary>Warum man diesen Betrag nicht zahlen kann, leer, wenn man kann. „Kein Geld“ nur, wenn wirklich keines da ist (WM-FUNDE S F22).</summary>
    protected string Geldgrund(int ich, int m) => K.Geld.Konto(ich) >= m ? "" : T(K.Geld.Konto(ich) <= 0 ? "karriere_tour.kein_geld" : "karriere_tour.zu_wenig");
    protected Blattzeile Ausruestungszeile(int ich, string ziel, string route, Fahrtart art)
    {
        var fehlt = K.Geld.Braucht(ich, ziel, route, art).Where(t => !K.Geld.Hat(ich, t, ziel)).ToArray(); if (fehlt.Length == 0) return new(T("karriere_tour.ausruestung"), T("karriere_tour.ausruestung_da"), "ok"); var markt = Kern.Lagerplaner.Packliste.Markt;
        string Namen(IEnumerable<string> teile) => string.Join(", ", teile.Select(t => T(markt.Teil(t).TextSchluessel)));
        if (K.Geld.ImKader(ich)) return new(T("karriere_tour.ausruestung"), T("karriere_tour.kader_stellt"), "ok");
        if (fehlt.All(t => K.Geld.Bestellt(ich, t))) return new(T("karriere_tour.ausruestung"), T("karriere_tour.ist_bestellt"), "ok");
        // Der Knopf nennt genau, was er abbucht: Preis und Kauf kommen aus derselben Liste (WM-FUNDE S F3, O F8)
        var zettel = K.Geld.Einkaufszettel(ich, fehlt, ziel); string zuWenig = Namen(zettel.Offen.Where(t => K.Geld.Preis(ich, new[] { t }) > 0)), nirgends = Namen(zettel.Offen.Where(t => K.Geld.Preis(ich, new[] { t }) == 0));
        string unten = string.Join(" ", new[] { zettel.Kauft.Count > 0 && zuWenig.Length > 0 ? T("karriere_tour.reicht_nicht", ("was", zuWenig)) : "", nirgends.Length > 0 ? T("karriere_tour.gibt_nicht", ("was", nirgends)) : "" }.Where(x => x.Length > 0));
        var knopf = zettel.Kauft.Count > 0 ? new Knopf("kaufen", T(zettel.Offen.Count > 0 ? "karriere_tour.kaufen_teil" : "karriere_tour.kaufen", ("m", M(zettel.Summe))), () => { K.Verteiler.Schritt(() => K.Geld.KaufeFehlendes(ich, fehlt, ziel)); return null; })
            : zuWenig.Length > 0 ? new Knopf("kaufen", T("karriere_tour.kaufen", ("m", M(K.Geld.Preis(ich, fehlt.Where(t => !K.Geld.Bestellt(ich, t)).ToArray())))), () => null, T("karriere_tour.zu_wenig")) : null;
        return new(T("karriere_tour.ausruestung"), T("karriere_tour.fehlt", ("was", Namen(fehlt))), "achtung", knopf is null ? Array.Empty<Knopf>() : new[] { knopf }) { Unten = unten };
    }
    /// <summary>Warum man sich diesen Berg gerade nicht in 3D ansehen kann, leer, wenn es geht. Am Berg ist schon eine andere Karte aufgeschlagen.</summary>
    protected string Ohne3D(string ziel) => K.SpielerAmBerg is not null ? T("karriere_fahrt.schon_los") : Karriereregeln.IstAbenteuer(ziel) ? T("karriere_tour.kein_3d") : K.Zeit.HatKarte(ziel) ? "" : T("karriere_tour.keine_karte");
    protected string Linienname(Planlinie l) => l.Name.Length > 0 ? l.Name : T("karriere_tour.linie_eigen", ("hoehe", F.Meter(l.Hoehenmeter)));
}

/// <summary>Die Zeit vergeht, und danach ist man vielleicht woanders (P77).</summary>
internal static class Zeitlauf
{
    /// <summary>Spult vor, bis das Spiel anhält. Wer seine Führungen selbst spielt, steht am Morgen einer neuen Führung wieder zuhause (P90).</summary>
    public static string? Weiter(Karriereseite seite, Karriereablauf a, Karrierewelt k, int tage)
    {
        var von = k.Heute; var halte = new List<Halt>();
        // Hält es am selben Tag an und gibt es nichts zu sehen, geht es einfach weiter (WM-FUNDE 3, O F27)
        for (int noch = 0; noch < Nochmal; noch++) { halte.Clear(); Lauf(a, k, tage, halte); if (k.Heute > von || !k.SpielerLebt || k.Fragen.Offen.Any(f => (k.Seiten as Seitenthema)?.Gezeigt.Contains(f.Nr) != true) || halte.Count == 0 || halte.Any(h => h.Grund is not (Anhaltegrund.Frage or Anhaltegrund.Einladung))) break; }
        (k.Seiten as Seitenthema)?.Hebt(k.Heute, halte); a.Zuletzt = new Vorlauf(von, k.Heute, halte); return Hin(k, seite.Name);
    }
    private const int Nochmal = 5;
    private static void Lauf(Karriereablauf a, Karrierewelt k, int tage, List<Halt> halte)
    {
        if (k.Seiten is Seitenthema { FuehrtSelbst: true } && k.SpielerLebt) { for (int i = 0; i < tage && halte.Count == 0; i++) { halte.AddRange(k.Weiter(1).Halte); if (Fuehrungstag.Heute(k) is { } f && f.Von != a.Uebersprungen) break; } }
        else halte.AddRange(k.Weiter(tage).Halte);
    }
    /// <summary>Gehört die Seite, auf der man ist, noch dorthin, wo man jetzt steckt? Sonst die richtige.</summary>
    public static string? Hin(Karrierewelt k, string jetzt) => k.Lage != Lebenslage.Zuhause || k.SpielerAmBerg is not null ? jetzt == Karriereseitennamen.Reise ? null : Karriereseitennamen.Reise : jetzt == Karriereseitennamen.Reise ? Karriereseitennamen.Zuhause : null;
}

/// <summary>Was der Spieler heute führt, wenn im Wochenplan Arbeit steht.</summary>
internal static class Fuehrungstag
{
    public static Fuehrung? Heute(Karrierewelt k) => k.SpielerLebt && k.Lage == Lebenslage.Zuhause && k.Leute.KannKlettern(k.Spieler) && k.Kalender.Am(k.Heute) is var p && (p.Erste.Was == "arbeit" || p.Zweite?.Was == "arbeit") && k.Geld.Fuehrt(k.Spieler, k.Heute) is { } f && (k.Seiten as Seitenthema)?.GefuehrtAm != f.Von ? f : null;
}
