using System.Text.Json.Nodes;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Leiten;

namespace MountainMaster.Kern.AndereTeams;

// Was am Morgen neu ist, was Firmen und Expeditionen an einem Tag machen, und der Spielstand
public sealed partial class Gemeinschaft
{
    /// <summary>Wer fertig ist, geht heim. Teams des Spielers bleiben mit ihrem Verlauf stehen.</summary>
    internal void RaeumeAuf()
    {
        foreach (var t in Teams.Where(t => t.Art == Teamart.Hobby && !t.AmBerg && !Zusammen.Any(v => v.TeamA == t || v.TeamB == t)).ToArray())
        {
            Teams.Remove(t); foreach (var l in t.Leute) _teamVon.Remove(l.Nummer); foreach (var g in t.Tour!.Gruppen) { if (_wo.Remove(g, out var b)) Raeume(b); _laesstVor.Remove(g); } foreach (var k in _erlaubt.Keys.Where(k => k.Von == t.Nr || k.Wer == t.Nr).ToArray()) _erlaubt.Remove(k); Fort?.Invoke(t);
        }
        foreach (var (p, tag) in _getroffen.ToArray()) if (tag.DayNumber < Heute.DayNumber - 1) _getroffen.Remove(p); _gesehen.RemoveWhere(x => x.Item2 < Heute.DayNumber - 1);
    }

    /// <summary>Teams mit Lagern und Firmen machen ihren Tag am Stück. Was sie an Seilen, Spur und Lagern hinterlassen, haben danach alle.</summary>
    internal void Tag(DateOnly heute)
    {
        foreach (var t in Teams)
            if (t.Expedition is { Stand: Expeditionsstand.Laeuft } x && x.Heute <= heute)
            {
                int seile = _u.Fixseile.Anzahl, vor = x.Gipfel.Count; while (x.Heute <= heute && x.Stand == Expeditionsstand.Laeuft) x.Tag(); if (_u.Fixseile.Anzahl != seile) MerkeSeile(t); x.Ereignisse.Clear(); x.Meldungen.Clear();
                // Wo heute jemand ging, liegt eine Spur
                foreach (var l in x.Leute.Where(l => l.M.Lebt && l.Heute is not (Tagwerk.Ruhen or Tagwerk.Frei) && l.Wo > 0).Select(l => l.Wo).Distinct()) if (t.Karte is { } k) Spur(k.Felder(0, Math.Min(l, k.Lager.Length - 1)), heute);
                if (x.Gipfel.Count > vor) foreach (var o in Teams) if (o != t && SindKonkurrenten(t, o) && o.Tour is { } tour) foreach (var b in tour.Gruppen) if (b.Stand == Gruppenstand.Unterwegs && !b.WarOben) { foreach (var m in b.Lebende) m.Ziel = Leiterregeln.ErsteVerloren(m.Ziel, m.Ziel, false, true).Gipfel; tour.Melde(b, "berg.andere_waren_zuerst"); Bergtour.RedetNeu(b, Lagenart.NeueStelle); }
            }
        foreach (var f in Firmen)
        {
            if (f.Stand == Firmenstand.Fertig || Firmenberg?.Invoke(f) is not { } berg) continue; f.Tag(heute, berg, Hoehe, k => Namenloser?.Invoke(k) ?? 0, _w); if (berg is Expeditionskarte karte) Belegt(f, karte, heute);
        }
    }
    private void Spur(IEnumerable<int> felder, DateOnly tag) { foreach (int f in felder) if (_welt.Schnee.Lage(tag, 10).Cm(f) > 0) _welt.Spuren.Tritt(f, tag, 10); }

    /// <summary>Die Firmen richten ihren Weg her: Seile an allen Kletterstellen bis oben und eine Spur (P166).</summary>
    internal void KommenFirmen(string route, Firmenregeln.Groesse g, Expeditionskarte k, double[] hoehen, DateOnly tag, DateOnly bis)
    {
        foreach (var st in k.Hinauf.Stellen) if (st.Klettern && !_u.Fixseile.Liegt(st)) _u.Fixseile.Lege(st, tag); foreach (int f in k.Hinauf.Stellen.SelectMany(s => s.Glieder).Select(x => x.Feld)) if (_u.Fixseile.Felder.Contains(f)) _seile[f] = Firma; V.Vergiss(); Spur(k.Felder(0, k.Lager.Length - 1), tag);
        for (int i = 0; i < g.Teams; i++) Firmen.Add(new Firmenteam { Nr = Firmen.Count + 1, Route = route, Groesse = g, Hoehen = hoehen, Beginn = tag, Bis = bis });
    }

    /// <summary>Wo die Firma heute geht, ist an den Kletterstellen Stau. ANNAHME: Sie gehen um sieben los, zum Gipfel um Mitternacht.</summary>
    private void Belegt(Firmenteam f, Expeditionskarte k, DateOnly tag)
    {
        foreach (var (von, hinauf) in f.Heute)
        {
            var uhr = tag.ToDateTime(TimeOnly.MinValue).AddHours(von >= f.Hoehen.Length - 1 ? hinauf ? 0 : 12 : 7); var b = k.Etappe(von, tag, false); double ganz = 0; for (int i = k.Lager[von]; i < k.Lager[von + 1]; i++) ganz += k.Hinauf.Stellen[i].Minuten; double mal = (hinauf ? b.Stunden : b.StundenHinunter) / Math.Max(1, ganz); var felder = new List<int>();
            for (int n = 0, zahl = k.Lager[von + 1] - k.Lager[von]; n < zahl; n++)
            {
                var st = k.Hinauf.Stellen[hinauf ? k.Lager[von] + n : k.Lager[von + 1] - 1 - n]; double h = st.Minuten * mal, dauert = st.Klettern ? Firmenteam.Besetzt(h, _u.Fixseile.Bedarf(st.LaengeM), f.Leute) : h; var fe = st.Glieder.Select(x => x.Feld).ToArray(); felder.AddRange(fe);
                if (st.Klettern) { var z = new Belegung(null, uhr, uhr.AddHours(dauert), fe, true, !hinauf, h / Math.Max(20, st.LaengeM) * 100); Belege(z); _firmen.Add(z); } uhr = uhr.AddHours(h);
            }
            Spur(felder, tag);
        }
        foreach (var z in _firmen.Where(z => z.Bis < tag.ToDateTime(TimeOnly.MinValue)).ToArray()) { Raeume(z); _firmen.Remove(z); }
    }
    private readonly List<Belegung> _firmen = new();

    // ---- Spielstand: nur der Stand von jetzt -----------------------------------------------------------------------------------------------------------------------

    private static JsonArray J<T>(IEnumerable<T> x) => new(x.Select(y => (JsonNode?)JsonValue.Create(y)).ToArray());
    internal JsonObject Speichern()
    {
        JsonArray Wo(Berggruppe g) { for (int i = 0; i < Teams.Count; i++) if (Teams[i].Tour is { } t && t.Gruppen.IndexOf(g) is >= 0 and var n) return new JsonArray(i, n); return new JsonArray(-1, -1); }
        JsonNode B(Belegung b) => new JsonObject { ["g"] = b.Gruppe is null ? null : Wo(b.Gruppe), ["von"] = b.Von, ["bis"] = b.Bis, ["f"] = J(b.Felder), ["k"] = b.Klettert, ["ab"] = b.Abwaerts, ["je"] = b.StundenJe100 };
        return new()
        {
            ["heute"] = Heute.DayNumber, ["zahl"] = new JsonArray(_naechstes, Getroffen, Gewartet, Vorgelassen, VonAnderenGetroffen),
            ["teams"] = new JsonArray(Teams.Select(t =>
            {
                var o = new JsonObject { ["nr"] = t.Nr, ["art"] = (int)t.Art, ["ziel"] = t.Ziel, ["route"] = t.Route, ["will"] = (int)t.Will, ["fern"] = t.Fern, ["tage"] = t.TageUebrig, ["ergebnisse"] = new JsonArray(t.Ergebnisse.Select(e => (JsonNode?)new JsonObject { ["w"] = e.Wann, ["f"] = e.Feld, ["was"] = (int)e.Was, ["l"] = J(e.Leute) }).ToArray()), ["gefahren"] = new JsonArray(t.Gefahren.Select(e => (JsonNode?)new JsonObject { ["w"] = e.Wann, ["f"] = J(e.Felder), ["was"] = (int)e.Was }).ToArray()) };
                if (t.Art != Teamart.Spieler && t.Tour is { } tour) { o["tour"] = tour.Speichern(); o["ruhend"] = new JsonArray(Zusammen.Where(v => v.Fest && v.TeamB == t).Select(v => (JsonNode?)Bergtour.Ruhend(v.B, v.KommtUm is not null)).ToArray()); }
                if (t.Expedition is { } x) { var e = x.Speichern(Bergtour.Speichern); e["stellen"] = J(t.Karte!.Lager[1..^1]); o["expedition"] = e; } return (JsonNode?)o;
            }).ToArray()),
            ["zusammen"] = new JsonArray(Zusammen.Select(v => (JsonNode?)new JsonObject { ["a"] = Wo(v.A), ["b"] = v.Fest ? new JsonArray(Teams.IndexOf(v.TeamB), -1) : Wo(v.B), ["fest"] = v.Fest, ["hilft"] = v.Hilft, ["kommt"] = v.KommtUm is { } um ? JsonValue.Create(um) : null, ["gaeste"] = J(v.Gaeste.Select(l => l.Nummer)), ["ab"] = new JsonArray(v.Stuecke, v.Gipfel, v.Vorfaelle, v.Rasten) }).ToArray()),
            ["firmen"] = new JsonArray(Firmen.Select(f => (JsonNode?)f.Speichern()).ToArray()), ["belegt"] = new JsonArray(_wo.Values.Concat(_firmen).Select(B).ToArray()), ["vor"] = new JsonArray(_laesstVor.Select(p => (JsonNode?)new JsonArray(Wo(p.Key), p.Value)).ToArray()),
            ["seile"] = new JsonArray(_seile.OrderBy(p => p.Key).Select(p => (JsonNode?)new JsonArray(p.Key, p.Value)).ToArray()), ["erlaubt"] = new JsonArray(_erlaubt.Select(p => (JsonNode?)new JsonArray(p.Key.Von, p.Key.Wer, p.Value ? 1 : 0)).ToArray()),
            ["getroffen"] = new JsonArray(_getroffen.Select(p => (JsonNode?)new JsonArray(p.Key.Item1, p.Key.Item2, p.Value.DayNumber)).ToArray()), ["gesehen"] = new JsonArray(_gesehen.Select(p => (JsonNode?)new JsonArray(p.Item1, p.Item2)).ToArray()), ["gefragt"] = new JsonArray(_gefragt.Select(p => (JsonNode?)new JsonArray(p.Item1, p.Item2)).ToArray()),
            ["gerufen"] = new JsonArray(_gerufen.Select(p => (JsonNode?)new JsonArray(p.Wer, p.Opfer)).ToArray()),
        };
    }

    /// <param name="tour">Baut eine Tour, null ist die des Spielers.</param>
    internal void Laden(JsonObject o, Func<JsonObject?, Bergtour> tour, Func<JsonObject, string, (Expedition, Expeditionskarte, Linien.Linie)> expedition, Func<int, Ausstattung, Geher> geher, Eigenschaften alle)
    {
        static int[] Z(JsonNode? x) => x!.AsArray().Select(y => y!.GetValue<int>()).ToArray(); Heute = DateOnly.FromDayNumber(o["heute"]!.GetValue<int>()); var ruhend = new Dictionary<int, Queue<JsonObject>>();
        foreach (var x in o["teams"]!.AsArray())
        {
            var art = (Teamart)x!["art"]!.GetValue<int>(); Bergtour? to = art == Teamart.Spieler ? tour(null) : x["tour"] is JsonObject y ? tour(y) : null; (Expedition E, Expeditionskarte K, Linien.Linie L)? e = x["expedition"] is JsonObject z ? expedition(z, x["route"]!.GetValue<string>()) : null;
            var t = new Team { Nr = x["nr"]!.GetValue<int>(), Art = art, Tour = to, Expedition = e?.E, Karte = e?.K, Linie = e?.L, Ziel = x["ziel"]!.GetValue<string>(), Route = x["route"]!.GetValue<string>(), Will = (Zielart)x["will"]!.GetValue<int>(), TageUebrig = x["tage"]!.GetValue<double>() }; ruhend[Teams.Count] = new(x["ruhend"]?.AsArray().Select(r => r!.AsObject()) ?? Array.Empty<JsonObject>());
            foreach (var r in x["ergebnisse"]!.AsArray()) t.Ergebnisse.Add(new(r!["w"]!.GetValue<DateTime>(), r["f"]!.GetValue<int>(), (Etappenausgang)r["was"]!.GetValue<int>(), Z(r["l"]))); foreach (var r in x["gefahren"]!.AsArray()) t.Gefahren.Add(new(r!["w"]!.GetValue<DateTime>(), Z(r["f"]), (Welt.Abgang)r["was"]!.GetValue<int>())); Nimm(t); if (art != Teamart.Spieler) SetzeFern(t, x["fern"]!.GetValue<bool>());
        }
        Berggruppe? G(JsonNode? n) { if (n is null) return null; var z = Z(n); return z[0] < 0 || z[1] < 0 ? null : Teams[z[0]].Tour!.Gruppen[z[1]]; } Team T(JsonNode? n) => Teams[Z(n)[0]];
        foreach (var x in o["zusammen"]!.AsArray())
        {
            bool fest = x!["fest"]!.GetValue<bool>(), kommt = x["kommt"] is not null; var a = G(x["a"])!; var ab = Z(x["ab"]); var tb = T(x["b"]); var nummern = Z(x["gaeste"]);
            // Wer noch unterwegs zu ihnen ist, steht mit allem, was er hat, in seiner ruhenden Gruppe, die anderen sind schon dort
            var gaeste = kommt ? null : nummern.Select(nr => T(x["a"]).Leute.First(l => l.Nummer == nr)).ToList(); var b = fest ? tb.Tour!.AusRuhend(ruhend[Teams.IndexOf(tb)].Dequeue(), gaeste, geher, alle) : G(x["b"])!; if (kommt) foreach (var l in b.Leute) l.Steht = nr => Naehe(l.Nummer, nr); foreach (int nr in nummern) _teamVon[nr] = tb;
            Zusammen.Add(new Verbund { TeamA = T(x["a"]), A = a, TeamB = tb, B = b, Fest = fest, Hilft = x["hilft"]!.GetValue<bool>(), KommtUm = x["kommt"]?.GetValue<DateTime>(), Gaeste = gaeste ?? b.Leute.Where(l => nummern.Contains(l.Nummer)).ToList(), Stuecke = ab[0], Gipfel = ab[1], Vorfaelle = ab[2], Rasten = ab[3] });
        }
        foreach (var x in o["firmen"]!.AsArray()) Firmen.Add(Firmenteam.Laden(x!.AsObject()));
        foreach (var x in o["belegt"]!.AsArray()) { var g = G(x!["g"]); if (g is null && x["g"] is not null) continue; var b = new Belegung(g, x["von"]!.GetValue<DateTime>(), x["bis"]!.GetValue<DateTime>(), Z(x["f"]), x["k"]!.GetValue<bool>(), x["ab"]!.GetValue<bool>(), x["je"]!.GetValue<double>()); if (g is null) _firmen.Add(b); else _wo[g] = b; if (b.Klettert) Belege(b); }
        foreach (var x in o["vor"]!.AsArray()) if (G(x![0]) is { } g) _laesstVor[g] = x[1]!.GetValue<double>(); foreach (var x in o["seile"]!.AsArray()) { var z = Z(x); _seile[z[0]] = z[1]; } foreach (var x in o["erlaubt"]!.AsArray()) { var z = Z(x); _erlaubt[(z[0], z[1])] = z[2] != 0; }
        foreach (var x in o["getroffen"]!.AsArray()) { var z = Z(x); _getroffen[(z[0], z[1])] = DateOnly.FromDayNumber(z[2]); } foreach (var x in o["gesehen"]!.AsArray()) { var z = Z(x); _gesehen.Add((z[0], z[1])); } foreach (var x in o["gefragt"]!.AsArray()) { var z = Z(x); _gefragt.Add((z[0], z[1])); }
        foreach (var x in o["gerufen"]!.AsArray()) { var z = Z(x); _gerufen.Add((z[0], z[1])); }
        var za = Z(o["zahl"]); (_naechstes, Getroffen, Gewartet, Vorgelassen, VonAnderenGetroffen) = (za[0], za[1], za[2], za[3], za[4]);
    }
}
