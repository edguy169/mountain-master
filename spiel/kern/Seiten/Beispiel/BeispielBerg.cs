using System.Text.Json.Nodes;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Linien;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Seiten.Beispiel;

/// <summary>Woher die 3D-Ansicht Ort, Zeit und Figur hat, solange S5.1 sie nicht liefert (S6.3). Berg, Wissen und Linien rechnet schon der echte Kern.</summary>
public sealed partial class Beispielwerte
{
    private const int IchImBeispiel = -1;          // die eigene Figur steht noch nicht in der Kartei
    private const string Hakenteil = "seite.bsp_teil_haken";

    private bool AmBeispiel => _t.Laeuft || _t.Bericht.Length > 0;
    private JsonObject? Tourkarte => Tour["karte"]?.AsObject();
    public Linienvorrat Linien => _z.Linien;

    private static readonly Dictionary<string, Expeditionsart> Stile = new()
    {
        ["seite.bsp_stil_alpin"] = Expeditionsart.Alpinstil, ["seite.bsp_stil_bigwall"] = Expeditionsart.Alpinstil, ["seite.bsp_stil_selbst"] = Expeditionsart.Selbststaendig, ["seite.bsp_stil_allein"] = Expeditionsart.Allein,
    };

    private static readonly (string Code, Zug Zug)[] Zuege = { ("CAUTIOUS", Zug.Vorsichtig), ("RECKLESS", Zug.Waghalsig), ("ADVENTUROUS", Zug.Abenteuerlustig), ("PESSIMISTIC", Zug.Pessimistisch), ("OPTIMISTIC", Zug.Optimistisch) };

    private Plankopf Plankopf(Person p, List<List<Packteil>> packliste)
    {
        double F(string id) => p.F[_v.Faehigkeiten.FindIndex(f => f.Id == id)];
        var z = Zuege.Where(x => p.Eigenschaften.Contains(x.Code)).Aggregate(Zug.Keiner, (a, x) => a | x.Zug);
        bool haken = packliste.SkipLast(1).Any(s => s.Any(t => t.Name == Hakenteil));      // was am Ausgangspunkt bleibt, zählt nicht
        return new Plankopf(new Blick(F("fels"), F("eis"), F("orientierung"), F("risiko"), z), F("ausdauer"), haken);
    }

    /// <summary>Die Welt soll beim Ansehen nichts auswürfeln (§ 70). Ihre Startzahl wird deshalb vom Stand des Würfels abgelesen und bleibt dann.</summary>
    private long Saat() { long s = 17; foreach (uint x in W.Zustand.Z.Take(8)) s = (s * 31 + x) % int.MaxValue; return Math.Max(1, s); }
    private long Weltsaat => _z.Weltsaat > 0 ? _z.Weltsaat : 1;

    public Bergfrage? Berg3D
    {
        get
        {
            if (AmBeispiel)
            {
                if (Tourkarte is not { } k) return null;
                var ich = Mensch(Tourleute[0]);
                return new Bergfrage(S(k["gegend"]), S(k["ziel"]), S(k["berg"]), Tourjahr, Szene is null && Tour["datum"] is null ? Datum(Tour["szenen"]![S(Tour["startSzene"])]!["datum"]) : Heute, IchImBeispiel, Plankopf(ich, _t.Packliste), ich.Vorname, Weltsaat, Expeditionsart.Alpinstil, false);
            }
            var b = Gebiet.Berge[_z.Berg];
            if (Gebiet.Karte is null || b.Ziel is null) return null;
            var p = _z.Teams[0].Leute[0];
            return new Bergfrage(Gebiet.Karte, b.Ziel, N(b.Name), _z.Jahr, new DateOnly(_z.Jahr, _z.Monat, 15), IchImBeispiel, Plankopf(p, _z.Packliste), p.Vorname, Weltsaat, Stile.GetValueOrDefault(Gebiet.Stil[_z.Stil], Expeditionsart.Alpinstil), _z.Frei);
        }
    }

    public JsonObject EigenerKopf() => AmBeispiel ? Kopf(Tourleute[0]) : Gesicht(_z.Teams[0].Leute[0]);

    public JsonObject Leiste(string seite)
    {
        var o = new JsonObject();
        Rahmen(o, seite);
        return o["leiste"]!.DeepClone().AsObject();
    }

    // ---- Route ------------------------------------------------------------------------------------------------------------------------------

    public string? Routenname(string id) => _v.Gebiete.SelectMany(g => g.Berge).SelectMany(b => b.Routen).FirstOrDefault(r => r.Id == id) is { } r ? N(r.Name) : null;

    /// <summary>Der Name der geplanten Route auf der Seite Wo und wann, auch wenn sie aus der 3D-Ansicht kommt.</summary>
    private string Zielroute => _z.Linien.Gewaehlt is { } l ? l.Eigene ? T("seite.feld_linie", ("hoehe", Fmt.Meter(l.Hoehenmeter))) : l.Name : N(RouteVon(_z.Berg, _z.Route).Name);

    /// <summary>Welche Route der Karte gerade geplant ist, leer bei einer eigenen Linie.</summary>
    public string GeplanteRoute => AmBeispiel ? _t.Linie?.Route ?? S(Tourkarte?["route"]) : _z.Linien.Gewaehlt is { } l ? l.Route : RouteVon(_z.Berg, _z.Route).Id ?? "";

    public void RouteNehmen(Planlinie linie)
    {
        if (_t.Laeuft) { _t.Linie = linie; return; }
        int i = linie.Eigene ? -1 : Routen(_z.Berg).FindIndex(r => r.Id == linie.Route);
        if (i >= 0) _z.Route = i;
        _z.Linien.Gewaehlt = i >= 0 ? null : linie;
    }

    // ---- Wo man am Berg ist ---------------------------------------------------------------------------------------------------------------------

    public Tourort? Tourort
    {
        get
        {
            if (!AmBeispiel || Tourkarte is not { } k || _kern.Gelaende is not { } g) return null;
            var linie = _t.Linie ?? new Planlinie { Route = S(k["route"]), Gegend = S(k["gegend"]), Ziel = S(k["ziel"]) };
            var felder = linie.Eigene ? linie.Felder : g.Route(linie.Route)!.Felder;
            int Glied(string platz, int davor)
            {
                int feld = g.Orte.First(o => o.Name == platz).Feld, i = Array.IndexOf(felder, feld);
                // Führt der neue Weg nicht über den Platz, zählt das nächste Feld der Linie
                if (i < 0) i = Enumerable.Range(0, felder.Length).MinBy(n => Math.Pow(g.X[felder[n]] - g.X[feld], 2) + Math.Pow(g.Y[felder[n]] - g.Y[feld], 2) + Math.Pow(g.Z[felder[n]] - g.Z[feld], 2));
                return Math.Max(0, i - davor);
            }
            if (Szene is not { } s || !_t.Laeuft) return new Tourort("beispiel", linie, felder.Length - 1, felder.Length - 1, 12, false, false, Array.Empty<AndererAmBerg>(), null, true);
            return new Tourort("beispiel", linie, Glied(S(s["platz"]), I(s["davor"])), Glied(S(s["naechster"]), 0), I(s["uhr"]), s["schlechte_sicht"]?.GetValue<bool>() ?? false, false, Array.Empty<AndererAmBerg>());
        }
    }

    // ---- Was die Tour wert war --------------------------------------------------------------------------------------------------------------------

    /// <summary>Die Zeilen aus dem Kern (P316), wenn man oben war. Den Verlauf schreibt später der Tag am Berg mit, hier entsteht er aus der Linie des Beispiels.</summary>
    private IEnumerable<JsonObject> WertDerTour()
    {
        if (_t.Bericht != "gipfel" || Berg3D is not { } q || !_kern.Ansicht.Offen(q) || Tourort is not { } ort || _kern.Welt is not { } w) return Array.Empty<JsonObject>();
        var g = w.Gelaende; int[] leute = { 0, 1 }; var tag = Datum(Tour["szenen"]![S(Tour["startSzene"])]!["datum"]).AddDays(-1); double uhr = 6;
        int gipfel = g.Gipfel.FirstOrDefault(o => g.Orte[o].Name == q.Berg, -1);
        var felder = ort.Linie.Eigene ? ort.Linie.Felder : g.Route(ort.Linie.Route)!.Felder; string kennung = ort.Linie.Eigene ? "beispiel" : ort.Linie.Route;
        var v = new Tourverlauf { Gegend = q.Gegend, Beginn = tag, BeginnUhr = uhr, Ausgangspunkt = felder[0], Zielgipfel = gipfel < 0 ? null : gipfel, Ziellinie = kennung };
        foreach (int p in leute) v.Teilnehmer.Add(new(p, Tourrolle.Teilnehmer));
        foreach (var st in Weg.Ueber(g, felder, _kern.Unterwegs.Regeln).Stellen)
        {
            v.Stuecke.Add(new Tourstueck { Leute = leute, Tag = tag, Uhr = uhr, Stunden = 2, Felder = st.Glieder.Select(x => x.Feld).ToArray(), Linie = kennung, Art = st.Klettern ? Fortbewegung.MitHaken : Fortbewegung.Gehen, Seil = Seilart.Gesichert, Wert = st.Wert, HoechsterPunkt = st.Glieder.Max(x => (double)g.Z[x.Feld]) });
            uhr += 2; if (uhr >= 18) { uhr = 6; tag = tag.AddDays(1); }
        }
        return _kern.Ansicht.Berichtszeilen(v, 0, nr => Mensch(Tourleute[nr]).Frau);
    }
}
