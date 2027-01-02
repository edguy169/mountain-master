using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Karriere.Fern;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern;

/// <summary>Ein kleiner Rechenkern, der statt einer Karte ein Etappenblatt hat (WM-E). Alle Regeln sind dieselben, nur Seiten, Texte und Dateien braucht er nicht.</summary>
public sealed partial class Spielkern
{
    /// <summary>Das Blatt, auf dem dieser Kern rechnet, null beim Kern des Spiels.</summary>
    internal Etappenblatt? Blatt { get; private init; }

    private Spielkern(Spielkern haupt, Etappenblatt blatt, int jahr, long saat, string? ziel = null)
    {
        Wurzel = haupt.Wurzel; _texteOrdner = haupt._texteOrdner; Wuerfel = haupt.Wuerfel; Formate = haupt.Formate; Texte = haupt.Texte; Einstellungen = haupt.Einstellungen; Blatt = blatt;
        Daten = haupt.Daten ?? throw new InvalidOperationException("Der Kern ist noch nicht gestartet"); Gelaende = blatt.Gelaende;
        // Die Regeln sind einmal gebaut und gehören allen
        (_wertregeln, _wertregelnAus) = (haupt.Wertregeln, Daten);      // sonst je Gegend noch einmal, rund 100 MB bei 50 Gegenden (STABIL)
        (_koerperregeln, _koerperregelnAus) = (haupt.Koerperregeln, Daten); (_lagerregeln, _lagerregelnAus) = (haupt.Lagerregeln, Daten); (_lagerplaner, _lagerplanerAus) = (haupt.Lagerplaner, Daten);
        (_entscheidung, _gemuetsregeln, _leiterregeln, _entscheidungAus) = (haupt.Entscheidung, haupt.Gemuetsregeln, haupt.Leiterregeln, Daten); (_notfallregeln, _notfallAus) = (haupt.Notfallregeln, Daten);
        haupt.LadeLeitregeln(); (_umplanen, _erzaehlregeln, _basislager, _expeditionsplaner, _glaube, _flaschenwahl, _leitenAus) = (haupt._umplanen, haupt._erzaehlregeln, haupt._basislager, haupt._expeditionsplaner, haupt._glaube, haupt._flaschenwahl, Daten); (_teamregeln, _teamregelnAus) = (haupt.Teamregeln, Daten);
        (_anlage, _anlageAus) = (haupt.Anlage, Daten);
        BaueWelt(jahr, saat, ziel); Fernblick = new Fernblick(Vorausschau, Entscheidung.R); Vorausschau.Schnell = Fernblick;
    }
    /// <summary>Die schnelle Vorausschau, nur in einem Kern für ein Blatt.</summary>
    public Fernblick? Fernblick { get; }

    /// <summary>Der Rechenkern für ein Blatt in diesem Jahr. Die Saat ist die der Welt, also hat er dasselbe Wetter wie der Spieler, wenn er dorthin fährt.</summary>
    internal Spielkern FuerBlatt(Etappenblatt blatt, int jahr, long saat, string? ziel = null) => new(this, blatt, jahr, saat, ziel);
    internal bool EndetInDerWand(int feld) => InDerWand(feld);
    internal void SetzeWuerfel(Zufall w) => Wuerfel = w;

    private readonly Dictionary<string, (Weg Auf, Weg Ab)> _wege = new(StringComparer.Ordinal); private WeltAmBerg? _wegeWelt;
    /// <summary>Hinauf und hinunter zu einer Route, einmal eingeteilt.</summary>
    internal (Weg Auf, Weg Ab) Wege(Route r)
    {
        if (!ReferenceEquals(_wegeWelt, Welt)) { _wege.Clear(); _wegeWelt = Welt; }
        if (_wege.Count > 40) _wege.Clear(); return _wege.TryGetValue(r.Id, out var w) ? w : _wege[r.Id] = Einteilen(r);
    }
    /// <summary>Endet sie in der Wand, seilen sie auf ihr ab (P340), sonst geht es auf dem leichtesten Weg hinunter.</summary>
    private (Weg Auf, Weg Ab) Einteilen(Route r) { var auf = BisOben(Weg.Auf(Gelaende!, r, Unterwegs.Regeln, false, Welt!.Jahr.Steht)); return (auf, r.Abschnitte.Length == 0 && r.Stufe.Length == 0 && InDerWand(r.Felder[^1]) ? auf.Abgeseilt() : Abstieg(r, auf)); }

    /// <summary>
    /// Vor jeder fernen Tour: Nichts aus der vorigen darf nachwirken, sonst käme nach dem Laden etwas anderes heraus. Was am Berg wirklich bleibt, sind Haken, Fixseile und Spur (P345), die stehen im Zustand der Karte.
    /// </summary>
    internal void Frisch()
    {
        foreach (var k in Kartei.Alle) Welt!.Vergiss(k.Nummer); Kartei.LeereGaeste(1_000_000); VergissAlles(); Welt!.Schnee.VergissAbgegangene();
    }
    /// <summary>Alles, was an Nummern von Leuten oder an der Karte von eben hängt.</summary>
    private void VergissAlles()
    {
        _koerper.Clear(); _beziehungen = null; _linienbuch = null; _lagerbuch = null; Verschollene = new(); Einsaetze.Clear(); Berganlaesse.Clear(); Berglawinen.Clear(); LandDerSeite = null; _lagernot.Clear(); _getragen.Clear(); VergissExpedition();
        if (Welt is null) return; var leer = new System.Text.Json.Nodes.JsonArray(); Unterwegs.Gefahren.Wechten.Laden(leer); Unterwegs.Gefahren.Kletternde.Laden(leer); Unterwegs.Rechnung.Stecken?.VergissEigene();
    }

    /// <summary>
    /// Eine Tour, wie sie jedes andere Team macht (S4.6): gepackt nach der Packliste, hinunter auf dem leichtesten Weg. Auf der Karte und auf dem Blatt beginnt sie genau gleich, deshalb lässt sich beides vergleichen.
    /// </summary>
    internal Bergtour BeginneFern(IReadOnlyList<Kletterer> leute, Route r, DateOnly tag, Zielgewicht ziel, Zufall wurf, bool frei = false, bool kennt = true, IReadOnlyDictionary<int, System.Text.Json.Nodes.JsonObject>? koerper = null, IReadOnlyList<Zielgewicht>? gewicht = null, bool ohneSeil = false)
    {
        Wuerfel = wurf; foreach (var k in leute) Kartei.Leihe(k); var nr = leute.Select(k => k.Nummer).ToArray(); foreach (int i in nr) { SetzeKoerper(i, koerper?.GetValueOrDefault(i)); Welt!.Vergiss(i); } var (auf, ab) = Wege(r); var g = Gruppe(nr, auf, ab, tag, ziel, frei, kennt, ohneSeil: ohneSeil); if (gewicht is not null) for (int i = 0; i < nr.Length; i++) g.Leute[i].Ziel = gewicht[i]; if (ohneSeil) foreach (var l in g.Leute) l.Geher.Ausstattung[Teil.Seil] = null;
        int gipfel = GipfelVon(auf);
        var t = new Bergtour(Vorausschau, Entscheidung, Gemuetsregeln, Leiterregeln, new Tourverlauf { Gegend = Gelaende!.Ordner, Beginn = tag, BeginnUhr = g.Beginn.TimeOfDay.TotalHours, Ausgangspunkt = auf.Stellen[0].FeldVon, FreiGeplant = frei, Zielgipfel = gipfel < 0 ? null : gipfel, Ziellinie = r.Id }, Wuerfel)
        { InDerWand = InDerWand, Eintragen = TrageLinieEin, Nutzt = NutzeAb, NutztFern = Blatt is null ? null : Abnutzung, NutztNachts = NutzeNachts, Rettung = Ferndienst(), SteinVon = SteinVon, Umweg = Umweg, AndereWegeHinunter = AndereWegeHinunter, ImTal = ImTal };
        double andere = AndereAmTag(r, tag); if (andere > 0) t.AndereJeTag = _ => andere; t.Beginne(g); return t;
    }
    /// <summary>Gruppen, die an einem schönen Tag außer ihnen auf dieser Route sind. ANNAHME: Außerhalb der Saison ein Zehntel, und je schwerer die Route, desto weniger, wie bei den Hobbygruppen.</summary>
    private double AndereAmTag(Route r, DateOnly tag)
    {
        double schwer = Teamregeln.Schwere(Math.Max(r.WertFels, r.WertEis)); return schwer <= 0 ? 0 : Teamregeln.Los(r.Ziel, tag.Year).Gruppen * schwer * (Teamregeln.Saison(Welt!.Zone, tag.Month, Welt.InDerKarriere) ? 1 : .1);
    }
    /// <summary>Wie bei fremden Teams, nur dass ferne Leute zur Welt gehören: Sie zahlen ihre Rettung selbst (P151), und wer gerettet oder zurückgelassen wurde, vergisst es nicht (P130, Anfrage 57).</summary>
    private Notfall.Notfalldienst Ferndienst() => new(Notfallregeln, Rettungsdienst) { Bezahlt = Einsaetze.Add, Merkt = Berganlaesse.Add, Denkt = (wer, zu, vertrauen, sympathie) => Beziehungen.Aendere(wer, zu, vertrauen, sympathie), Bleibt = t => Verschollene.Dazu(t), Vorbei = KommtVorbei };
    /// <summary>Die Tour ist vorbei, ihre Leute sind hier nicht mehr zu Gast.</summary>
    internal void BeendeFern(IReadOnlyList<Kletterer> leute) { foreach (var k in leute) { Kartei.Zurueck(k.Nummer); _koerper.Remove(k.Nummer); Welt?.Vergiss(k.Nummer); } Fernblick?.Vergiss(); Fernblick?.Raeume(); }
}

public sealed partial class Spielkern
{
    /// <summary>
    /// Schreibt eine Tour dieses Blattkerns so auf, dass sie auf der Karte weitergehen kann: dieselben Stellen, dieselbe Uhr, nur die Nummern der Karte. null, wenn gerade jemand in Not ist oder gesucht wird, dann rechnet lieber das Blatt zu Ende.
    /// </summary>
    internal System.Text.Json.Nodes.JsonObject? AufKarte(Bergtour t, Spielkern karte)
    {
        var o = t.Speichern(); var b = Blatt!; int Um(int f) => f < 0 ? f : b.AufKarte[f]; var g = karte.Gelaende!; void Eins(System.Text.Json.Nodes.JsonNode? n, string name) { if (n?[name] is { } x) n[name] = Um(x.GetValue<int>()); } void Reihe(System.Text.Json.Nodes.JsonNode? n, string name) { if (n?[name] is System.Text.Json.Nodes.JsonArray a) for (int i = 0; i < a.Count; i++) a[i] = Um(a[i]!.GetValue<int>()); }
        int Ort(int nr) { var x = Gelaende!.Orte[nr]; int f = b.AufKarte[x.Feld]; for (int i = 0; i < g.Orte.Count; i++) if (g.Orte[i].Feld == f && g.Orte[i].Name == x.Name && g.Orte[i].Art == x.Art) return i; return -1; }
        var v = o["verlauf"]!; Eins(v, "Ausgangspunkt"); if (v["Zielgipfel"] is { } zg) v["Zielgipfel"] = Ort(zg.GetValue<int>()) is >= 0 and var i ? i : null; foreach (var s in v["Stuecke"]!.AsArray()) Reihe(s, "Felder"); foreach (string l in new[] { "Gipfel", "Vorfaelle", "Rasten" }) foreach (var x in v[l]!.AsArray()) { Eins(x, "Feld"); if (l == "Gipfel") x!["Ort"] = Ort(x["Ort"]!.GetValue<int>()); }
        foreach (var x in o["gruppen"]!.AsArray())
        {
            if (x!["not"] is not null || x["suche"] is not null) return null; if (x["gesehen"] is System.Text.Json.Nodes.JsonArray z) z[0] = Um(z[0]!.GetValue<int>());
            foreach (string w in new[] { "auf", "ab" })
            {
                if (x[w] is System.Text.Json.Nodes.JsonObject l)
                {
                    Reihe(l, "felder"); Reihe(l, "dazu"); if (l["route"] is not { } rid || g.Route(rid.GetValue<string>()) is not null || Gelaende!.Route(rid.GetValue<string>()) is not { } rl) continue;
                    var unten = Array.ConvertAll(rl.Felder, Um); var mehr = l["dazu"]!.AsArray().Select(f => f!.GetValue<int>()).ToArray(); var alle = w == "ab" ? mehr.Concat(unten.Reverse().Skip(1)) : unten.Concat(mehr.Skip(1));
                    x[w] = new System.Text.Json.Nodes.JsonObject { ["linie"] = rl.Id, ["felder"] = new System.Text.Json.Nodes.JsonArray(alle.Select(f => (System.Text.Json.Nodes.JsonNode?)f).ToArray()) }; continue;
                } if (x[w] is not { } id || id.GetValue<string>() is var route && g.Route(route) is not null || Gelaende!.Route(id.GetValue<string>()) is not { } r) continue;
                var felder = Array.ConvertAll(r.Felder, Um); if (w == "ab") Array.Reverse(felder); x[w] = new System.Text.Json.Nodes.JsonObject { ["linie"] = r.Id, ["felder"] = new System.Text.Json.Nodes.JsonArray(felder.Select(f => (System.Text.Json.Nodes.JsonNode?)f).ToArray()) };
            }
        }
        return o;
    }
    /// <summary>Nimmt so eine Tour auf diese Karte, mit den Körpern, die ihre Leute gerade haben.</summary>
    internal Bergtour NimmFern(System.Text.Json.Nodes.JsonObject tour, IReadOnlyList<int> leute, Spielkern blatt, Zufall wurf)
    {
        foreach (int nr in leute) _koerper[nr] = MountainMaster.Kern.Koerper.Laden(blatt.Koerper(nr).Speichern(), Kartei[nr], Koerperregeln);
        var t = Entscheiden.Bergtour.Laden(tour, Vorausschau, Entscheidung, Gemuetsregeln, Leiterregeln, wurf, (nr, a) => Geher(nr, a), Eigenschaften); (t.InDerWand, t.Eintragen, t.Nutzt, t.NutztNachts, t.Rettung, t.SteinVon) = (InDerWand, TrageLinieEin, NutzeAb, NutzeNachts, Ferndienst(), SteinVon); return t;
    }
}
