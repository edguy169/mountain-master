using System.Text.Json.Nodes;
using MountainMaster.Kern.Karriere.Leute;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Seiten.Spiel;

// Das Ende der Kindheit (WM-KIND, P188): mit 18 die erste neue Route mit dem Mentor, danach der Rückblick
public sealed partial class Spielwerte
{
    /// <summary>Man sieht sich gerade die Wand an und sucht die neue Linie.</summary>
    private bool NeueLinie => Lehre is { Plan.Id: "18" } && !_t.Laeuft && _t.Bericht is null;
    private const int SucheTage = 45, SchoeneTage = 2;

    /// <summary>Der Mentor zeigt einem die Wand, die ihm im Kopf herumgeht. Mit dem Fernglas sucht man Linien, die noch keiner gegangen ist.</summary>
    private string StarteNeueRoute()
    {
        var k = Kind!; var l = k.BeginneLehrtour("18"); var leute = new List<int> { k.Spieler, l.Wer("fuehrer") }; if (k.FreundKommtMit("18")) leute.Add(k.Freund);
        // Zuerst eine, die sie sicher schaffen, sonst eine, die ihnen schwerfällt
        foreach (bool sicher in new[] { true, false }) foreach (var (karte, route) in k.NeueWaende)
        {
            _kern.RaeumeTourAb(); _t = new Tourstand(); if (_ziele!.Gebiete.FirstOrDefault(g => g.Karte == karte)?.Berge.FirstOrDefault(b => b.Routen.Any(r => r.Id == route)) is not { } berg) continue;
            _z = new Zustand { Weltsaat = Saat(), Jahr = Weltjahr.Erstes, Monat = l.Plan.Monat, Kindertour = true, EndgueltigerTod = false, Bewaehrt = true, Gebiet = karte, Berg = berg.Id, Route = route, Teams = { new TeamStand { Leute = leute } } };
            if (!Betritt() || _kern.Ansicht.Frage is not { } q) continue; foreach (int n in leute) _kern.Ansicht.LerneBilder(n, _z.Berg); if (_kern.Ansicht.SucheNeueLinie(q, route, sicher)) { l.Weiter(); return Seitennamen.Linie; }
        }
        return Uebersprungen();
    }
    /// <summary>Die Linie steht. Gegangen wird sie im Sommer, an den ersten schönen Tagen.</summary>
    private string NeueRouteLos()
    {
        var l = Lehre!; l.Getan("linie"); Packe(); if (_z.Packliste is null) return BrichAb(); var w = _kern.Welt!; int hoch = _kern.Ansicht.LinieAus(Planlinie).Ziel; var tag = new DateOnly(_z.Jahr, l.Plan.Monat, 1);
        for (int i = 0; i < SucheTage; i++) { if (Enumerable.Range(0, SchoeneTage).All(j => w.WetterAn(hoch, tag.AddDays(i + j), 12) is { Phase: Phase.Gut, Gewitter: false } x && x.Wind < Windstufe.Sturm)) { tag = tag.AddDays(i); break; } }
        _t = new Tourstand { Laeuft = true, Ich = Kind!.Spieler, Leute = _z.Teams[0].Leute.ToList(), Beginn = tag }; StelleTour(tag, true); return Seitennamen.Expedition;
    }

    /// <summary>Was der Mentor beim Aussuchen der Linie sagt.</summary>
    private JsonObject Neulinienblatt(Lehrtour l)
    {
        var a = _kern.Ansicht; bool steht = a.Frage is { } q && a.Offen(q) && a.KannPlanen(q); int wer = l.Wer("fuehrer");
        return new JsonObject
        {
            ["aktiv"] = true, ["zeigt"] = steht ? "planen" : "ansicht", ["wartet"] = false, ["text"] = Kindertext(l.Text(steht ? "linie_sagt" : "linie_weiter")), ["name"] = K(wer).Vorname, ["gesicht"] = Gesicht(wer), ["fehlt"] = Texteliste(new[] { "merken" }), ["ueberspringen"] = T("karriere_kindheit.ueberspringen"), ["tabelle"] = new JsonArray(),
        };
    }

    // ---- Die letzte Seite ------------------------------------------------------------------------------------------------------------------------------

    private JsonObject Schlussseite(Kindheit k)
    {
        bool tot = k.Stand == Kindheitsstand.Gestorben, frage = !tot && k.NeueRoute == 0; string wer = k.PruefungGeschafft ? k.ZweiterMentor : K(k.Mentor).Vorname; var text = new List<string>();
        if (tot) text.Add(T("karriere_kindheit.tot")); else if (frage) text.Add(T(k.PruefungGeschafft ? "karriere_kindheit.t18_vor_schwer" : "karriere_kindheit.t18_vor_leicht", ("fuehrer", wer)));
        else { if (k.NeueRouteAusgang.Length > 0) text.Add(T("karriere_kindheit.t18_danach_" + k.NeueRouteAusgang, ("fuehrer", wer))); text.Add(T("karriere_kindheit.rueckblick")); }
        return new JsonObject
        {
            ["art"] = tot ? "tot" : frage ? "szene" : "rueckblick", ["titel"] = T("karriere_kindheit.alter", ("alter", k.Alter)), ["zeit"] = frage ? Fmt.MonatJahr(4, Weltjahr.Erstes) : "", ["bild"] = frage ? "treffen" : "ende", ["text"] = Texteliste(text),
            ["antworten"] = Texteliste(frage ? new[] { T("karriere_kindheit.t18_ansehen"), T("karriere_kindheit.t18_nein") } : new[] { T(tot || k.OhneWelt && !WeltOffen ? "karriere_kindheit.zum_start" : "karriere_kindheit.in_die_welt") }), ["tour"] = frage, ["zeilen"] = frage ? new JsonArray() : Rueckblick(k), ["plan"] = new JsonArray(), ["zum_plan"] = "", ["eigene"] = "", ["geht"] = true, ["grund"] = "",
        };
    }
    /// <summary>Was aus dem Jungen geworden ist.</summary>
    private JsonArray Rueckblick(Kindheit k)
    {
        var ich = K(k.Spieler); var gut = Enum.GetValues<Faehigkeit>().OrderByDescending(f => ich[f]).ThenBy(f => f).Take(3).Select(f => T("karriere_kindheit.rueck_wert", ("name", T(Bezeichnungen.Schluessel(f))), ("wert", (int)ich[f]))); var l = new List<JsonNode?> { Paar(T("karriere_kindheit.rueck_kann"), string.Join(", ", gut)) };
        l.Add(Paar(T("karriere_kindheit.rueck_touren"), Fmt.Zahl(k.Touren.Count))); if (k.Touren.Count > 0) l.Add(Paar(T("karriere_kindheit.rueck_schwerste"), Fmt.Zahl(k.Touren.Max(t => t.Stufe)))); if (k.Alter >= 15) l.Add(Paar(T("karriere_kindheit.rueck_beruf"), T("karriere_kindheit.rueck_" + (k.Abitur ? "abitur" : k.Beruf == Kern.Karriere.Geld.Berufe.Buero ? "buero" : "handwerk"))));
        l.Add(Paar(T("karriere_kindheit.rueck_mentor"), k.PruefungGeschafft ? K(k.Mentor).Vorname + ", " + k.ZweiterMentor : K(k.Mentor).Vorname, k.PruefungGeschafft ? "ok" : "")); l.Add(Paar(T("karriere_kindheit.rueck_freund"), k.Freund != 0 ? K(k.Freund).Name : T("karriere_kindheit.rueck_freund_tot"), k.Freund != 0 ? "" : "achtung")); return Liste(l);
    }
}
