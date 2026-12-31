using System.Text.Json.Nodes;
using MountainMaster.Kern.Linien;
using MountainMaster.Kern.Welt;
using Linie = MountainMaster.Kern.Linien.Linie;

namespace MountainMaster.Kern.Seiten;

// Zwei Arten zu planen (SPIELTEST-2, Punkt 15): in der Wand Feld für Feld, am Berg mit wenigen Wegpunkten und mit Gefahr als Zone. Gerechnet wird überall mit denselben Feldern
public sealed partial class Bergansicht
{
    /// <summary>Dieselbe Grenze wie beim Bild der Wand (SpielwerteWand): mindestens 60 % ab 60 Grad steil. Über 250 m zählt sie immer, eine kleinere nur, wenn es an diesem Berg um die Wand geht, wie in einem Klettergarten. Ein Felsriegel am Gipfel des Everest ist keine.</summary>
    private const double WandAnteil = .6, WandAbM = 250; private const int WandAbGrad = 60;
    /// <summary>Ab „now and then“ gehört ein Feld zu einer Gefahrenzone. Kleinere Flecken als das sieht man nicht als Zone, dort weicht die Figur selbst aus.</summary>
    private const int ZoneAbStufe = 2, ZoneAbFeldern = 6;
    /// <summary>So weit um die bekannten Wege herum werden Zonen gezeigt, in Metern.</summary>
    private const double ZonenUmkreisM = 1000;

    private sealed record Zone(int Nr, int Art, int[] Felder, int Mitte, int Stufe);
    private readonly Dictionary<int, bool> _steileWand = new();
    private (string Stand, Zone[] Zonen) _zonen = ("", Array.Empty<Zone>());
    private int _zone = -1; private Seitenweg[] _seitenwege = Array.Empty<Seitenweg>();
    /// <summary>Links oder rechts um eine Zone herum: die ganze neue Linie und was er dazu sagt.</summary>
    private sealed record Seitenweg(bool Links, Linie? Linie, string Text);

    private bool SteileWand(int netz)
    {
        if (_steileWand.TryGetValue(netz, out bool ja)) return ja;
        var f = G.Wandnetze[netz].FeldJePunkt.Where(x => x >= 0 && G.Wand[x] == netz + 1).Distinct().ToArray();
        return _steileWand[netz] = f.Length > 0 && f.Count(x => G.Steil[x] >= WandAbGrad) >= WandAnteil * f.Length;
    }
    private bool InSteilerWand(int f) => G.Wand[f] > 0 && SteileWand(G.Wand[f] - 1);
    private bool HoheWand(int f) => InSteilerWand(f) && (G.Wandnetze[G.Wand[f] - 1] is var w && w.Zeilen * w.SchrittH > WandAbM);

    /// <summary>Plant man hier Feld für Feld? Ja, wenn die Linie gerade in oder unter einer steilen Wand aufhört, ohne Linie, wenn es um eine Wand geht.</summary>
    private bool Genau(Bergfrage q)
    {
        if (_kern.Kindheit is not null) return true;                                     // die Kindheit ist die Schule dafür, dort sieht man die Felder
        var l = GezeigteRoute(q)?.Felder ?? Bergfelder(q); bool wand = l.Count(InSteilerWand) * 2 > l.Count; int ende = Entwurf(q)?.Ziel ?? _start; if (ende < 0) return wand;
        return HoheWand(ende) || wand && InSteilerWand(ende) || G.Nachbarn(ende).ToArray().Any(f => HoheWand(f) || wand && InSteilerWand(f));
    }

    /// <summary>Zusammenhängende Gebiete, in denen nach Meinung der Figur öfter etwas kommt, in der Nähe der bekannten Routen. Gerechnet wird es einmal, nicht bei jedem Klick. Jede Art für sich, die größten zuerst.</summary>
    private Zone[] Zonen(Bergfrage q)
    {
        string stand = Wissensstand(q) + "|" + _route; if (_zonen.Stand == stand) return _zonen.Zonen;
        var weg = Bergfelder(q).Concat(GezeigteRoute(q)?.Felder ?? Array.Empty<int>()).Distinct().ToArray();
        var k = Karte(q); var bild = Planer.Bild.Lies(k, q.Kopf); var aus = new List<Zone>();
        // Kästchen, in denen der Weg liegt, damit nicht jedes Feld gegen jedes des Wegs gerechnet wird
        if (weg.Length == 0) { _zonen = (stand, Array.Empty<Zone>()); return _zonen.Zonen; }
        int breit = (int)(Enumerable.Range(0, weg.Length).Max(i => (double)G.X[weg[i]]) / ZonenUmkreisM) + 3; var kasten = new HashSet<int>(); foreach (int f in weg) for (int i = -1; i <= 1; i++) for (int j = -1; j <= 1; j++) kasten.Add(((int)(G.Y[f] / ZonenUmkreisM) + j + 1) * breit + (int)(G.X[f] / ZonenUmkreisM) + i + 1);
        var je = new HashSet<int>[] { new(), new(), new() };
        for (int f = 0; f < G.N; f++)
        {
            // Zuerst das Billige: Wo die Karte selbst nichts hat, glaubt die Figur auch nichts
            if (G.StufeLawine[f] == 0 && G.StufeStein[f] == 0 && G.StufeSerac[f] == 0) continue; int kx = (int)(G.X[f] / ZonenUmkreisM) + 1; if (kx >= breit || !kasten.Contains(((int)(G.Y[f] / ZonenUmkreisM) + 1) * breit + kx)) continue;
            for (int a = 0; a < 3; a++) if (Gefahr(k, bild, f, a) >= ZoneAbStufe) je[a].Add(f);
        }
        for (int art = 0; art < 3; art++)
        {
            int a = art; var da = je[a];
            while (da.Count > 0)
            {
                int erster = da.First(); var stueck = new List<int>(); var offen = new Stack<int>(); offen.Push(erster); da.Remove(erster);
                while (offen.TryPop(out int f)) { stueck.Add(f); foreach (int n in G.Nachbarn(f)) if (da.Remove(n)) offen.Push(n); }
                if (stueck.Count < ZoneAbFeldern) continue;
                double mx = stueck.Average(f => (double)G.X[f]), my = stueck.Average(f => (double)G.Y[f]); aus.Add(new Zone(0, a, stueck.ToArray(), stueck.MinBy(f => Math.Pow(G.X[f] - mx, 2) + Math.Pow(G.Y[f] - my, 2)), stueck.Max(f => Gefahr(k, bild, f, a))));
            }
        }
        var l = aus.OrderByDescending(z => z.Felder.Sum(f => (double)G.Flaeche[f])).ThenBy(z => z.Mitte).Select((z, i) => z with { Nr = i }).ToArray(); _zonen = (stand, l); return l;
    }
    private static readonly string[] Zonennamen = { "seite.linie_zone_lawine", "seite.linie_zone_stein", "seite.linie_zone_eis" };
    private static readonly string[] Zonensaetze = { "seite.linie_zone_lawine_satz", "seite.linie_zone_stein_satz", "seite.linie_zone_eis_satz" };

    /// <summary>Die Zonen fürs Bild: je Zone Nummer, Art und Felder, dazu der Name an ihrer Mitte.</summary>
    private JsonArray ZonenImBild(Bergfrage q) => new(Zonen(q).Select(z => (JsonNode?)new JsonObject { ["nr"] = z.Nr, ["art"] = z.Art, ["name"] = T(Zonennamen[z.Art]), ["feld"] = z.Mitte, ["felder"] = Zahlen(z.Felder), ["an"] = z.Nr == _zone }).ToArray());

    /// <summary>Ein Klick auf eine Zone. Gibt es schon eine Linie, sucht die Figur einen Weg links und einen rechts herum.</summary>
    public void WaehleZone(Bergfrage q, int nr, int feld)
    {
        var zonen = Zonen(q); if (nr < 0 || nr >= zonen.Length || nr == _zone) { _zone = -1; _seitenwege = Array.Empty<Seitenweg>(); return; }
        _zone = nr; _stelle = -1; _umwege = Array.Empty<Umweg>(); _zonenfeld = feld; _seitenwege = SucheSeitenwege(q, zonen[nr], feld);
    }
    private int _zonenfeld = -1;
    public void NimmSeitenweg(Bergfrage q, int nr) { if (nr >= 0 && nr < _seitenwege.Length && _seitenwege[nr].Linie is { } l) { _zone = -1; _seitenwege = Array.Empty<Seitenweg>(); Setze(q, l); } }
    /// <summary>Doch mitten hinein: Der Klick zählt als nächster Wegpunkt.</summary>
    public void MittenDurch(Bergfrage q) { int f = _zonenfeld; _zone = -1; _seitenwege = Array.Empty<Seitenweg>(); if (f >= 0) Strich(q, new[] { f }); }

    private Seitenweg[] SucheSeitenwege(Bergfrage q, Zone z, int feld)
    {
        if ((Entwurf(q)?.Felder ?? (_start >= 0 ? new[] { _start } : null)) is not { } l) return Array.Empty<Seitenweg>();
        var drin = z.Felder.ToHashSet(); int erstes = -1, letztes = -1; for (int i = Math.Max(1, _fest); i < l.Count; i++) if (drin.Contains(l[i])) { if (erstes < 0) erstes = i; letztes = i; }
        // Geht die Linie hindurch, bleibt sie davor und danach, wie sie ist. Sonst geht es vom Ende der Linie an der Zone vorbei auf die andere Seite
        int a, b, vor; if (erstes > 0 && letztes < l.Count - 1) (vor, a, b) = (erstes - 1, l[erstes - 1], l[letztes + 1]);
        else
        {
            vor = erstes > 0 ? erstes - 1 : l.Count - 1; a = l[vor]; if (drin.Contains(a)) return Array.Empty<Seitenweg>(); double dx = G.X[feld] - G.X[a], dy = G.Y[feld] - G.Y[a];
            b = z.Felder.SelectMany(f => G.Nachbarn(f).ToArray()).Where(f => !drin.Contains(f)).Distinct().MaxBy(f => (G.X[f] - G.X[a]) * dx + (G.Y[f] - G.Y[a]) * dy);
        }
        // Eine Sperre von der Zone nach außen macht aus dem Umweg einen linken oder einen rechten
        double rx = G.X[b] - G.X[a], ry = G.Y[b] - G.Y[a], n = Math.Sqrt(rx * rx + ry * ry); if (n < 1) return Array.Empty<Seitenweg>(); rx /= n; ry /= n; int mitte = erstes > 0 ? l[(erstes + letztes) / 2] : z.Mitte; double ox = G.X[mitte], oy = G.Y[mitte]; var schon = l.Take(vor).ToHashSet(); var aus = new List<Seitenweg>();
        var bild = Planer.Bild.Lies(Karte(q), q.Kopf); double bisher = Weit(l.Skip(vor).Take(Math.Max(1, letztes + 2 - vor)).ToArray());
        foreach (bool links in new[] { true, false })
        {
            // Y wächst nach Süden: Links vom Weg liegt (ry, -rx)
            double sx = links ? -ry : ry, sy = links ? rx : -rx; bool Gesperrt(int f) { double x = G.X[f] - ox, y = G.Y[f] - oy, hin = x * sx + y * sy, quer = Math.Abs(x * rx + y * ry); return hin > 0 && quer < 1.2 * Math.Max(15, Math.Sqrt(G.Flaeche[f])); }
            bild.OhneAufschlag(); if (bild.Suche(new[] { a }, new[] { b }, new Bergbild.Suchart { ZuSchwerMal = Planer.Regeln.ZuSchwerMal, Darf = f => f == a || f == b || !drin.Contains(f) && !schon.Contains(f) && !Gesperrt(f) }) is not { Length: > 1 } w) { aus.Add(new(links, null, T(links ? "seite.linie_zone_nicht_links" : "seite.linie_zone_nicht_rechts"))); continue; }
            // Trifft der Umweg die alte Linie erst weiter oben wieder, geht es dort weiter
            bool hindurch = erstes > 0 && letztes < l.Count - 1; int weiter = letztes + 1; if (hindurch) { for (int i = l.Count - 1; i > weiter; i--) if (Array.IndexOf(w, l[i]) >= 0) { weiter = i; break; } w = w[..(Array.IndexOf(w, l[weiter]) + 1)]; }
            // Dieselbe Grenze wie bei den Umwegen um eine Stelle (daten/linien.json, umweg): höchstens dreimal so lang wie das alte Stück samt dem Fenster davor und dahinter
            double alt = hindurch ? Weit(l.Skip(vor).Take(weiter + 1 - vor).ToArray()) : Weit(new[] { a, b }), fenster = 2 * Planer.Regeln.FensterM.Max(); if (Weit(w) + fenster > Planer.Regeln.UmwegMal * (alt + fenster)) { aus.Add(new(links, null, T(links ? "seite.linie_zone_nicht_links" : "seite.linie_zone_nicht_rechts"))); continue; }
            var felder = l.Take(vor).Concat(w).ToList(); var er = Enumerable.Range(0, vor).Select(i => Entwurf(q)?.Ergaenzt(i) ?? false).Concat(w.Select((_, i) => i > 0)).ToList(); if (hindurch) for (int i = weiter + 1; i < l.Count; i++) { felder.Add(l[i]); er.Add(Entwurf(q)!.Ergaenzt(i)); }
            er[vor] = vor < l.Count && (Entwurf(q)?.Ergaenzt(vor) ?? false); er[^1] = false; var neu = Linie.Neu(G, _kern.Linienbuch.NeueId(), Linienart.Gezeichnet, felder, er, q.Wer, auchZurueck: true); double mehr = Weit(w) - (hindurch ? bisher : 0);
            aus.Add(new(links, neu, T(links ? "seite.linie_zone_links" : "seite.linie_zone_rechts", ("weit", Fmt.Meter(Math.Round(Math.Max(0, mehr) / 10) * 10)), ("schwer", Schwerste(q, Linie.Neu(G, "", Linienart.Gesucht, w, null, q.Wer))))));
        }
        return aus.All(w => w.Linie is null) ? Array.Empty<Seitenweg>() : aus.ToArray();
    }

    /// <summary>Wo der Spieler selbst geklickt hat. Dazwischen hat die Figur den Weg gesucht.</summary>
    private JsonArray Wegpunkte(Bergfrage q) => Entwurf(q) is not { } l ? (_start >= 0 ? Zahlen(new[] { _start }) : new JsonArray()) : l.Route is not null ? new JsonArray() : Zahlen(Enumerable.Range(Math.Max(0, _fest - 1), Math.Max(0, l.Anzahl - Math.Max(0, _fest - 1))).Where(i => !l.Ergaenzt(i)).Select(i => l.Felder[i]));

    /// <summary>Was rechts neben der Karte zur angeklickten Zone steht.</summary>
    private JsonObject Zonenkasten(Bergfrage q)
    {
        if (_zone < 0 || Zonen(q) is var zonen && _zone >= zonen.Length) return new JsonObject(); var z = zonen[_zone];
        return new JsonObject { ["titel"] = T(Zonennamen[z.Art]), ["satz"] = T(Zonensaetze[z.Art]), ["wege"] = new JsonArray(_seitenwege.Select((w, i) => (JsonNode?)new JsonObject { ["nr"] = w.Linie is null ? -1 : i, ["text"] = w.Text }).ToArray()), ["durch"] = T(Entwurf(q) is null && _start < 0 ? "seite.linie_zone_anfang" : "seite.linie_zone_durch") };
    }
}
