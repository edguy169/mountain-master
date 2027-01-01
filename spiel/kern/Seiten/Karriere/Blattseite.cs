using System.Text.Json.Nodes;
using MountainMaster.Kern.Karriere;

namespace MountainMaster.Kern.Seiten.Karriere;

/// <summary>Ein Knopf auf einer Seite der Karriere. Geht er nicht, steht der Grund dabei, und zwar vor dem Drücken.</summary>
public sealed record Knopf(string Id, string Text, Func<string?> Tun, string Grund = "", bool Haupt = false);

/// <summary>Eine Zeile: Name, Wert und was man daran ändern kann.</summary>
/// <param name="Art">ok, achtung oder leer.</param>
public sealed record Blattzeile(string Name, string Wert, string Art = "", params Knopf[] Knoepfe)
{
    /// <summary>Mit Pfeil links und rechts, null ohne.</summary>
    public Action<int>? Pfeile { get; init; }
    public string Id { get; init; } = "";
    public int Gesicht { get; init; }
    /// <summary>Alle Werte zum Aufklappen und welcher gilt.</summary>
    public IReadOnlyList<string>? Liste { get; init; } public int Stelle { get; init; }
}

/// <summary>Ein Kasten oder Blatt Papier mit Überschrift.</summary>
/// <param name="Ort">links, rechts oder breit.</param>
/// <param name="Papier">Papier für das, was die Figur sich denkt oder was zu entscheiden ist, sonst ein Kasten.</param>
public sealed record Block(string Id, string Titel, string Ort, bool Papier, IReadOnlyList<Blattzeile> Zeilen, params Knopf[] Knoepfe)
{
    public IReadOnlyList<string> Text { get; init; } = Array.Empty<string>();
    public JsonObject? Foto { get; init; }
    /// <summary>Ein Feld zum Suchen mit dem, was gerade darin steht, null ohne.</summary>
    public string? Suche { get; init; }
}

/// <summary>
/// Die Seiten von Teil B sind aus Kästen mit Zeilen und Knöpfen gebaut, die alle aus dem Kern kommen. Jeder Knopf steht genau einmal hier, mit dem, was er tut und warum er gerade nicht geht. Die Oberfläche kennt nur seine Kennung.
/// </summary>
public abstract class Blattseite : Karriereseite
{
    private protected Blattseite(Spielkern kern, Karriereablauf ablauf, string name, string text, params Angabe[] mehr) : base(kern, ablauf, name, text, mehr.Prepend(new Angabe("bloecke", Typ.Liste, BlockText)).Prepend(new Angabe("titel", Typ.Text, "Überschrift der Seite, kann leer sein")).Prepend(new Angabe("zurueck", Typ.Text, "Beschriftung des Pfeils, leer ohne")).ToArray())
    {
        Auswahl("knopf", "Ein Knopf in einem Kasten (Antwort werte oder zeige)", d => Finde(Text(d, "id")) is { Grund.Length: 0 } k ? k.Tun() : null, new Angabe("id", Typ.Text, "Kennung des Knopfs"));
        Auswahl("zeile_aendern", "Ein Pfeil an einer Zeile (Antwort werte)", d => { Zeile(Text(d, "zeile"))?.Pfeile?.Invoke(Math.Sign(Zahl(d, "richtung"))); return null; }, SeitenHilfe.ZeileAendern);
        Auswahl("zeile_waehlen", "Ein Eintrag aus der aufgeklappten Liste (Antwort werte)", d => { if (Zahl(d, "nr") is >= 0 and var nr && Zeile(Text(d, "zeile")) is { Liste: { } l } z && nr < l.Count) z.Pfeile?.Invoke(SeitenHilfe.Stelle + nr); return null; }, SeitenHilfe.ZeileWaehlen);
        Auswahl("suchen", "Was im Suchfeld steht (Antwort werte)", d => { Suche(Text(d, "text").Trim()); return null; }, new Angabe("text", Typ.Text, "der Text"));
        Auswahl("zurueck", "Der Pfeil neben der Überschrift (Antwort zeige)", _ => Zurueck);
    }
    private const string BlockText = "die Kästen der Seite, je id, titel, ort (links, rechts, breit), papier (ja oder nein), text (fertige Sätze), zeilen (je id, name, wert, art, gesicht (fehlt ohne), pfeile (ja oder nein), liste und stelle, knoepfe), knoepfe (je id, text, grund (warum er nicht geht, leer, wenn er geht) und haupt), suche (Text im Suchfeld, fehlt ohne) und foto (ordner, nebenan, ziel, route, felder, umriss (Punkte von 0 bis 1) und titel, fehlt ohne)";

    protected abstract IEnumerable<Block> Bloecke();
    protected virtual string Titel => "";
    protected virtual string? Zurueck => null;
    protected virtual void Suche(string text) { }
    protected virtual void Mehr(JsonObject o) { }

    private Knopf? Finde(string id) => Bloecke().SelectMany(b => b.Knoepfe.Concat(b.Zeilen.SelectMany(z => z.Knoepfe))).FirstOrDefault(k => k.Id == id);
    private Blattzeile? Zeile(string id) => Bloecke().SelectMany(b => b.Zeilen).FirstOrDefault(z => z.Id == id && z.Pfeile is not null);

    protected sealed override void Fuelle(JsonObject o)
    {
        JsonObject K1(Knopf k) => new() { ["id"] = k.Id, ["text"] = k.Text, ["grund"] = k.Grund, ["haupt"] = k.Haupt };
        o["titel"] = Titel; o["zurueck"] = Zurueck is null ? "" : T("karriere_zuhause.zurueck");
        o["bloecke"] = Liste(Bloecke().Select(b =>
        {
            var j = new JsonObject
            {
                ["id"] = b.Id, ["titel"] = b.Titel, ["ort"] = b.Ort, ["papier"] = b.Papier, ["text"] = Texte(b.Text), ["knoepfe"] = Liste(b.Knoepfe.Select(K1)),
                ["zeilen"] = Liste(b.Zeilen.Select(z =>
                {
                    var q = new JsonObject { ["id"] = z.Id, ["name"] = z.Name, ["wert"] = z.Wert, ["art"] = z.Art, ["frei"] = true, ["pfeile"] = z.Pfeile is not null, ["knoepfe"] = Liste(z.Knoepfe.Select(K1)) }; if (z.Gesicht != 0) q["gesicht"] = Gesicht(z.Gesicht);
                    if (z.Liste is { } l) { q["liste"] = Texte(l); q["stelle"] = z.Stelle; } return q;
                })),
            };
            if (b.Suche is not null) j["suche"] = b.Suche; if (b.Foto is not null) j["foto"] = b.Foto; return j;
        }));
        Mehr(o);
    }

    // ---- Was mehrere Seiten brauchen ------------------------------------------------------------------------------------------------------

    /// <summary>Ein Schritt in einer Auswahl oder gleich an eine Stelle.</summary>
    protected static int Schritt(int jetzt, int richtung, int zahl) => zahl == 0 ? 0 : richtung >= SeitenHilfe.Stelle ? Math.Min(richtung - SeitenHilfe.Stelle, zahl - 1) : ((jetzt + Math.Sign(richtung)) % zahl + zahl) % zahl;
    protected string M(int betrag) => T("karriere_zuhause.geld", ("m", F.Zahl(betrag)));
    protected string Tage(int n) => T(n == 1 ? "karriere_reise.ein_tag" : "karriere_reise.tage", ("zahl", F.Zahl(n)));
    protected string Von(DateOnly a, DateOnly b) => T("karriere_reise.von_bis", ("zeit", F.VonBis(a, b)), ("jahr", b.Year));
    protected string Namen(IEnumerable<int> leute) => string.Join(", ", leute.Select(NameVon).Where(n => n.Length > 0));

    /// <summary>Wie eine Route heißt. Eine Linie, die noch keiner geklettert ist, hat keinen Namen, dann steht da, in welcher Seite des Bergs sie liegt.</summary>
    protected string Routenname(string ziel, string route)
    {
        if (route.Length == 0) return T("karriere_tour.route_offen");
        // Zuerst heißt sie so wie später am Berg, das Tourenbuch kennt dieselbe Route manchmal unter einem anderen Namen
        if (Kern.Werte.Routenname(route, K.Zeit.KarteVon(ziel)) is { Length: > 0 } buch) return buch; if (K.Ruhm.Routenname(ziel, route) is { Length: > 0 } eigen) return eigen;
        var r = K.Fern.Routen(ziel).FirstOrDefault(r => r.Id == route); if (r is { Name.Length: > 0 }) return r.Name; string seite = K.Fern.SeiteVon(ziel, route); return seite.Length > 0 ? T("karriere_tour.linie_" + seite) : T("karriere_tour.linie_neu");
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
    /// <summary>Was ihm für diese Tour noch fehlt, mit dem Knopf zum Kaufen (P139, P140).</summary>
    protected Blattzeile Ausruestungszeile(int ich, string ziel, string route, Fahrtart art)
    {
        var fehlt = K.Geld.Braucht(ich, ziel, route, art).Where(t => !K.Geld.Hat(ich, t)).ToArray(); if (fehlt.Length == 0) return new(T("karriere_tour.ausruestung"), T("karriere_tour.ausruestung_da"), "ok"); var markt = Kern.Lagerplaner.Packliste.Markt;
        return new(T("karriere_tour.ausruestung"), T("karriere_tour.fehlt", ("was", string.Join(", ", fehlt.Select(t => T(markt.Teil(t).TextSchluessel))))), "achtung", new Knopf("kaufen", T("karriere_tour.kaufen", ("m", M(K.Geld.FehlendeAusruestung(ich, ziel, art)))), () => { K.Verteiler.Schritt(() => K.Geld.KaufeFehlendes(ich, fehlt)); return null; }, K.Geld.Konto(ich) <= 0 ? T("karriere_tour.kein_geld") : ""));
    }
    /// <summary>Warum man sich diesen Berg gerade nicht in 3D ansehen kann, leer, wenn es geht. Am Berg ist schon eine andere Karte aufgeschlagen.</summary>
    protected string Ohne3D(string ziel) => K.SpielerAmBerg is not null ? T("karriere_fahrt.schon_los") : K.Zeit.HatKarte(ziel) ? "" : T("karriere_tour.keine_karte");
    protected string Linienname(Planlinie l) => l.Name.Length > 0 ? l.Name : T("karriere_tour.linie_eigen", ("hoehe", F.Meter(l.Hoehenmeter)));
}

/// <summary>Die Zeit vergeht, und danach ist man vielleicht woanders (P77).</summary>
internal static class Zeitlauf
{
    /// <summary>Spult vor, bis das Spiel anhält. Wer seine Führungen selbst spielt, steht am Morgen einer neuen Führung wieder zuhause (P90).</summary>
    public static string? Weiter(Karriereseite seite, Karriereablauf a, Karrierewelt k, int tage)
    {
        var von = k.Heute; var halte = new List<Halt>();
        if (k.Seiten is Seitenthema { FuehrtSelbst: true } && k.SpielerLebt) { for (int i = 0; i < tage && halte.Count == 0; i++) { halte.AddRange(k.Weiter(1).Halte); if (Fuehrungstag.Heute(k) is { } f && f.Von != a.Uebersprungen) break; } }
        else halte.AddRange(k.Weiter(tage).Halte);
        a.Zuletzt = new Vorlauf(von, k.Heute, halte); return Hin(k, seite.Name);
    }
    /// <summary>Gehört die Seite, auf der man ist, noch dorthin, wo man jetzt steckt? Sonst die richtige.</summary>
    public static string? Hin(Karrierewelt k, string jetzt) => k.Lage != Lebenslage.Zuhause || k.SpielerAmBerg is not null ? jetzt == Karriereseitennamen.Reise ? null : Karriereseitennamen.Reise : jetzt == Karriereseitennamen.Reise ? Karriereseitennamen.Zuhause : null;
}

/// <summary>Was der Spieler heute führt, wenn im Wochenplan Arbeit steht.</summary>
internal static class Fuehrungstag
{
    public static Fuehrung? Heute(Karrierewelt k) => k.SpielerLebt && k.Lage == Lebenslage.Zuhause && k.Leute.KannKlettern(k.Spieler) && k.Kalender.Am(k.Heute) is var p && (p.Erste.Was == "arbeit" || p.Zweite?.Was == "arbeit") && k.Geld.Fuehrt(k.Spieler, k.Heute) is { } f && (k.Seiten as Seitenthema)?.GefuehrtAm != f.Von ? f : null;
}
