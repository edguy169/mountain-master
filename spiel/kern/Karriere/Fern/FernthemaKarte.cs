using System.Text.Json.Nodes;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Linien;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Karriere.Fern;

// Der Wechsel zwischen Blatt und Karte, wenn der Spieler in eine Gegend kommt oder sie verlässt (P116, P345)
public sealed partial class Fernthema
{
    private string? Hier => K.Kern.Gelaende?.Ordner;

    public override IReadOnlyList<(Fahrt Fahrt, Bergtour Tour)> AufDieKarte()
    {
        var k = K.Kern; if (Hier is not { } karte || _regal.Kopf(karte) is not { } kopf || kopf.KartenN != k.Gelaende!.N || !WetterDa(karte)) return Array.Empty<(Fahrt, Bergtour)>(); if (k.Welt is null) throw new InvalidOperationException("Erst die Welt am Berg bauen");
        var g = Gegend(karte); g.Sichere(); var z = g.Zustand; var b = g.Blatt(_regal); var u = k.Unterwegs;
        if (z.Haken is { } haken)
        {
            // Eine mögliche Linie ist auf der Karte keine Route, dort braucht sie ihre Felder dazu
            var h = haken.DeepClone().AsObject(); var neu = h["neu"] as JsonObject ?? new JsonObject(); h["neu"] = neu;
            foreach (var (id, _) in h["linien"]!.AsObject().ToArray()) if (k.Gelaende!.Route(id) is null && neu[id] is null) { if (b.Route(id) is not { } r) { h["linien"]!.AsObject().Remove(id); continue; } neu[id] = new JsonArray(Weg.Glieder(k.Gelaende, Array.ConvertAll(r.Felder, f => b.AufKarte[f]), 1).Select(x => (JsonNode?)new JsonArray(x.Feld, x.LaengeM)).ToArray()); }
            u.Rechnung.Stecken!.Laden(h);
        }
        if (z.Seile is { } seile) u.Fixseile.Laden(seile); if (z.Spur.Length > 0) k.Welt.Spuren.Setze(z.Spur); k.Vorausschau.Staende.UnionWith(z.Staende); if (z.Lager is { } lager) k.Lagerbuch.Laden(new JsonObject { ["naechste"] = lager.Count + 1, ["liste"] = lager.DeepClone() });
        var aus = new List<(Fahrt, Bergtour)>(); Spielkern? eigener = null;
        foreach (var x in _fahrten.Values.ToArray())
        {
            if (x.Karte != karte || x.Aus is null || x.Expedition || x.AufKarte || x.Ab > K.Heute || x.Aus.Ende < K.Heute || K.Fahrten.Finde(x.Nr) is not { Stand: Fahrtstand.AmBerg } f) continue;
            // Gewürfelt wird noch einmal mit demselben Würfel bis heute früh, was danach kam, gilt nicht mehr. Kommt dabei bis heute etwas anderes heraus, als die Welt schon weiß, bleibt das Team fern
            if (eigener is null || eigener.Welt is { } ew && ew.Zone != Welt.WeltAmBerg.ZoneFuer(ew.Wetter, ew.Gelaende, x.Ziel)) eigener = g.Eigener(K, _regal, x.Ziel); var lauf = Lauf(x, true).Auf(eigener); if (lauf.Tour(K.Heute.ToDateTime(TimeOnly.MinValue)) is not null || lauf.Offen is not { } t || t.Fertig) continue;
            var tot = t.Gruppen.SelectMany(y => y.Leute).Where(l => !l.Lebt).Select(l => l.Nummer).ToHashSet(); if (!tot.SetEquals(x.Leute.Where(w => !K.Bestand.Lebt(w))) || eigener.AufKarte(t, k) is not { } neu) { eigener.Frisch(); continue; }
            x.AufKarte = true; aus.Add((f, k.NimmFern(neu, x.Leute, eigener, lauf.Wurf))); eigener.Frisch();
        }
        return aus;
    }

    public override IReadOnlyList<Neuroute> Eroeffnet(Gelaende karte)
    {
        if (!_gegenden.TryGetValue(karte.Ordner, out var g) || g.Zustand.Begangen.Count == 0) return Array.Empty<Neuroute>(); bool passt = _regal.Kopf(karte.Ordner)?.KartenN == karte.N;
        return g.Zustand.Begangen.Values.Select(b => new Neuroute(b.Route, b.Ziel, b.Name, b.Tag.Year, b.Wer, karte.Grund.Route(b.Route) is { Felder.Length: > 1 } || !passt || Blatt(karte.Ordner).Route(b.Route) is not { } r ? Array.Empty<int>() : Array.ConvertAll(r.Felder, f => Blatt(karte.Ordner).AufKarte[f]))).ToArray();
    }

    public override DateOnly SeileBis(string karte) => _gegenden.TryGetValue(karte, out var g) && g.Zustand.SeileBis > 0 ? DateOnly.FromDayNumber(g.Zustand.SeileBis) : DateOnly.MinValue;
    public override void VonDerKarte()
    {
        var k = K.Kern; if (Hier is not { } karte || k.Welt is null || !HatKarte(karte, k)) return; var g = Gegend(karte); var b = g.Blatt(_regal); var h = k.Unterwegs.Rechnung.Stecken!.Speichern(); var linien = h["linien"]!.AsObject();
        // Haken auf eigenen Linien bleiben nur, wenn aus der Linie eine Route wurde. Dann kennt sie das Blatt
        foreach (var (id, _) in linien.ToArray()) if (b.Route(id) is null) linien.Remove(id); h["neu"] = new JsonObject(); g.Neu(); g.Zustand.SeileBis = k.Unterwegs.Fixseile.Anzahl > 0 ? K.Heute.DayNumber : 0; g.Zustand.Haken = linien.Count == 0 ? null : h; g.Zustand.Seile = k.Unterwegs.Fixseile.Anzahl == 0 ? null : Bergzustand.SeilePlus(null, k.Unterwegs.Fixseile.Speichern(), Welt.Wetter.TagNr(K.Heute) - R.SeileTage); g.Zustand.Spur = k.Welt.Spuren.Abzug(); g.Zustand.Staende = k.Vorausschau.Staende.Order().ToArray(); g.Zustand.Lager = Bergzustand.LagerUm(k.Lagerbuch.Speichern()["liste"], f => f, null, Welt.Wetter.TagNr(K.Heute) - R.SeileTage);
    }
    private bool HatKarte(string karte, Spielkern k) => _regal.Kopf(karte) is { } kopf && kopf.KartenN == k.Gelaende!.N && WetterDa(karte);

    public override void RechneZuEnde(Fahrt f, Bergtour tour)
    {
        if (!_fahrten.TryGetValue(f.Nr, out var x) || !x.AufKarte) throw new InvalidOperationException("Dieses Team kam nicht von einer fernen Tour"); Fernlauf.LaufeBis(tour, x.Schluss); var leute = x.Leute.Select(n => K.Bestand[n].Kletterer).ToArray(); var r = Blatt(x.Karte).Route(x.Route)!; var auf = Blatt(x.Karte).AufKarte;
        x.Aus = new Fernlauf(x, leute, R, K.Saat, Array.Empty<(int, int, double, double)>(), _ => false).Auf(K.Kern).VonDerKarte(tour, auf[r.Felder[0]], auf[r.Felder[^1]]); x.Bekannt = 0; x.AufKarte = false; MerkeNaechstes(x);
    }

    public override void NeueRoute(string id, string ziel, string name, IReadOnlyList<int> felder, IReadOnlyList<int> leute, DateOnly tag)
    {
        var k = K.Kern; if (Hier is not { } karte) throw new InvalidOperationException("Dafür muss die Karte geladen sein"); var g = Gegend(karte); if (g.Zustand.Begangen.ContainsKey(id)) return; var wer = leute.Order().ToArray(); if (name.Length == 0) name = NameFuer(g, ziel, id, null, wer, K.Fahrten.Laufende(wer[0])?.Leiter ?? wer[0], Array.Empty<int>());
        if (HatKarte(karte, k) && g.Blatt(_regal).Route(id) is null)
        {
            var daten = K.Regeln.Daten; Blattbauer.Grob = k.Unterwegs.Regeln.Etappen; var s = Blattbauer.FuerRoute(k.Massiv!, k.Gelaende!, k.Lagerregeln, new Linienregeln(daten["linien"]), g.Grundblatt(_regal), id, ziel, name, tag.Year, string.Join(", ", wer.Take(4).Select(w => K.Bestand.Finde(w)?.Name ?? "")), felder); g.Sichere(); g.Zustand.Stuecke.Add(Blattdatei.Schreibe(s)); g.Neu();
        }
        TrageEin(g, id, ziel, name, tag, wer);
    }
}
