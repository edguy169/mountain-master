using System.Text.Json.Nodes;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Leiten;

namespace MountainMaster.Kern.AndereTeams;

// Was am Morgen neu ist, was Firmen und Expeditionen an einem Tag machen, und der Spielstand
public sealed partial class Gemeinschaft
{
    /// <summary>Wer fertig ist, geht heim. Teams des Spielers bleiben mit ihrem Verlauf stehen.</summary>
    /// <param name="alleHobbys">Auch Freizeitgruppen, die noch am Berg sind. Das ist für Tage, an denen der Spieler unten wartet und keinem begegnet.</param>
    internal void RaeumeAuf(bool alleHobbys = false)
    {
        if (alleHobbys) foreach (var v in Zusammen.Where(v => v.TeamA.Art == Teamart.Hobby || v.TeamB.Art == Teamart.Hobby).ToArray()) Trenne(v);
        foreach (var t in Teams.Where(t => t.Art == Teamart.Hobby && (alleHobbys || !t.AmBerg) && !Zusammen.Any(v => v.TeamA == t || v.TeamB == t)).ToArray())
        {
            Teams.Remove(t); foreach (var l in t.Leute) _teamVon.Remove(l.Nummer); foreach (var g in t.Tour!.Gruppen) { if (_wo.Remove(g, out var b)) Raeume(b); _laesstVor.Remove(g); } foreach (var k in _erlaubt.Keys.Where(k => k.Von == t.Nr || k.Wer == t.Nr).ToArray()) _erlaubt.Remove(k); Fort?.Invoke(t);
        }
        foreach (var (p, tag) in _getroffen.ToArray()) if (tag.DayNumber < Heute.DayNumber - 1) _getroffen.Remove(p); foreach (var g in _umwege.Keys.Where(g => g.Stand != Gruppenstand.Unterwegs).ToArray()) _umwege.Remove(g); _gesehen.RemoveWhere(x => x.Item2 < Heute.DayNumber - 1);
    }

    /// <summary>Teams mit Lagern und Firmen machen ihren Tag am Stück. Was sie an Seilen, Spur und Lagern hinterlassen, haben danach alle.</summary>
    internal void Tag(DateOnly heute)
    {
        foreach (var t in Teams)
            if (t != _meine && t.Expedition is { Stand: Expeditionsstand.Laeuft } x && x.Heute <= heute)
            {
                int seile = _u.Fixseile.Anzahl, vor = x.Gipfel.Count; while (x.Heute <= heute && x.Stand == Expeditionsstand.Laeuft) x.Tag(); if (_u.Fixseile.Anzahl != seile) MerkeSeile(t); x.Ereignisse.Clear(); x.Meldungen.Clear();
                // Wo heute jemand ging, liegt eine Spur
                foreach (var l in x.Leute.Where(l => l.M.Lebt && l.Heute is not (Tagwerk.Ruhen or Tagwerk.Frei) && l.Wo > 0).Select(l => l.Wo).Distinct()) if (t.Karte is { } k) Spur(k.Felder(0, Math.Min(l, k.Lager.Length - 1)), heute);
                if (x.Gipfel.Count > vor) foreach (var o in Teams) if (o != t && SindKonkurrenten(t, o) && o.Tour is { } tour) foreach (var b in tour.Gruppen) if (b.Stand == Gruppenstand.Unterwegs && !b.WarOben) { foreach (var m in b.Lebende) m.Ziel = Leiterregeln.ErsteVerloren(m.Ziel, m.Ziel, false, true).Gipfel; tour.Melde(b, "berg.andere_waren_zuerst").Mit(("anderer", x.Leiter), ("leute", x.Gipfel[^1].Leute.Length), ("art", t.Art), ("was", "gipfel")); Bergtour.RedetNeu(b, Lagenart.NeueStelle); }
            }
        foreach (var f in Firmen)
        {
            if (f.Stand == Firmenstand.Fertig || Firmenberg?.Invoke(f) is not { } berg) continue; f.Tag(heute, berg, Hoehe, k => Namenloser?.Invoke(k) ?? 0, _w); if (berg is Expeditionskarte karte) Belegt(f, karte, heute);
        }
    }
    private void Spur(IEnumerable<int> felder, DateOnly tag) { foreach (int f in felder) if (_welt.Schnee.Lage(tag, 10).Cm(f) > 0) _welt.Spuren.Tritt(f, tag, 10); }

    /// <summary>Die Firmen richten ihren Weg her: Seile an allen Kletterstellen bis oben und eine Spur (P166).</summary>
    internal void GehoertDerFirma(Expeditionskarte k) { foreach (int f in k.Hinauf.Stellen.SelectMany(s => s.Glieder).Select(x => x.Feld)) if (_u.Fixseile.Felder.Contains(f)) _seile[f] = Firma; }
    internal void KommenFirmen(string route, Firmenregeln.Groesse g, Expeditionskarte k, double[] hoehen, DateOnly tag, DateOnly bis)
    {
        foreach (var st in k.Hinauf.Stellen) if (st.Klettern && !_u.Fixseile.Liegt(st)) _u.Fixseile.Lege(st, tag); foreach (int f in k.Hinauf.Stellen.SelectMany(s => s.Glieder).Select(x => x.Feld)) if (_u.Fixseile.Felder.Contains(f)) _seile[f] = Firma; V.Vergiss(); Spur(k.Felder(0, k.Lager.Length - 1), tag);
        for (int i = 0; i < g.Teams; i++) Firmen.Add(new Firmenteam { Nr = Firmen.Count + 1, Route = route, Groesse = g, Hoehen = hoehen, Beginn = tag, Bis = bis });
    }

    /// <summary>Wo die Firma heute geht, ist an den Kletterstellen Stau. Wann sie wo ist, steht in <see cref="Gang"/>.</summary>
    private void Belegt(Firmenteam f, Expeditionskarte k, DateOnly tag)
    {
        var felder = new List<int>(); foreach (var x in Gang(f, k, tag))
        {
            var fe = x.Stelle.Glieder.Select(g => g.Feld).ToArray(); felder.AddRange(fe); if (x.Stelle.Klettern) { var z = new Belegung(null, x.Von, x.Bis, fe, true, !x.Hinauf, x.Stunden / Math.Max(20, x.Stelle.LaengeM) * 100); Belege(z); _firmen.Add(z); }
        }
        Spur(felder, tag);
        foreach (var z in _firmen.Where(z => z.Bis < tag.ToDateTime(TimeOnly.MinValue)).ToArray()) { Raeume(z); _firmen.Remove(z); }
    }
    private readonly List<Belegung> _firmen = new();

    // ---- Spielstand: nur der Stand von jetzt -----------------------------------------------------------------------------------------------------------------------

    private static JsonArray J<T>(IEnumerable<T> x) => new(x.Select(y => (JsonNode?)JsonValue.Create(y)).ToArray());
    internal JsonObject Speichern()
    {
        // Immer in derselben Reihenfolge, damit derselbe Stand auch dieselbe Datei ergibt
        int Rang(Berggruppe? g) { if (g is null) return int.MaxValue; for (int i = 0; i < Teams.Count; i++) if (Teams[i].Tour is { } t && t.Gruppen.IndexOf(g) is >= 0 and var n) return i * 1000 + n; return int.MaxValue - 1; }
        JsonArray Wo(Berggruppe g) { for (int i = 0; i < Teams.Count; i++) if (Teams[i].Tour is { } t && t.Gruppen.IndexOf(g) is >= 0 and var n) return new JsonArray(i, n); return new JsonArray(-1, -1); }
        JsonNode B(Belegung b) => new JsonObject { ["g"] = b.Gruppe is null ? null : Wo(b.Gruppe), ["von"] = b.Von, ["bis"] = b.Bis, ["f"] = J(b.Felder), ["k"] = b.Klettert, ["ab"] = b.Abwaerts, ["je"] = b.StundenJe100, ["seit"] = b.Seit };
        return new()
        {
            ["heute"] = Heute.DayNumber, ["zahl"] = new JsonArray(_naechstes, Getroffen, Gewartet, Vorgelassen, VonAnderenGetroffen),
            ["teams"] = new JsonArray(Teams.Select(t =>
            {
                var o = new JsonObject { ["nr"] = t.Nr, ["art"] = (int)t.Art, ["ziel"] = t.Ziel, ["route"] = t.Route, ["will"] = (int)t.Will, ["fern"] = t.Fern, ["tage"] = t.TageUebrig, ["spricht"] = t.Vertreter?.Nummer ?? 0, ["ergebnisse"] = new JsonArray(t.Ergebnisse.Select(e => (JsonNode?)new JsonObject { ["w"] = e.Wann, ["f"] = e.Feld, ["was"] = (int)e.Was, ["l"] = J(e.Leute) }).ToArray()), ["gefahren"] = new JsonArray(t.Gefahren.Select(e => (JsonNode?)new JsonObject { ["w"] = e.Wann, ["f"] = J(e.Felder), ["was"] = (int)e.Was }).ToArray()) };
                if (t.Art != Teamart.Spieler && t.Tour is { } tour) { o["tour"] = tour.Speichern(); }
                if (t.Expedition is { } x) { var e = x.Speichern(Bergtour.Speichern); e["stellen"] = J(t.Karte!.Lager[1..^1]); e["koennen"] = J(new[] { t.Karte.Koennen.Fels, t.Karte.Koennen.Eis, t.Karte.Koennen.Hoehe }); if (t.Karte.Zeltfelder is { Length: > 0 } zl) e["zelte"] = J(zl); if (t.Karte.SchonGegangen is { Length: > 0 } sg) e["schon_gegangen"] = J(sg); if (t.Karte.Umgangen is { } um) e["versetzt"] = J(um); o["expedition"] = e; } return (JsonNode?)o;
            }).ToArray()),
            ["zusammen"] = new JsonArray(Zusammen.Select(v => (JsonNode?)new JsonObject { ["a"] = Wo(v.A), ["b"] = Wo(v.B), ["fest"] = v.Fest, ["seil"] = new JsonArray(v.GeprueftAn, v.Geklaert ? 1 : 0), ["hilft"] = v.Hilft, ["kommt"] = v.KommtUm is { } um ? JsonValue.Create(um) : null, ["gaeste"] = J(v.Gaeste.Select(l => l.Nummer)), ["ab"] = new JsonArray(v.Stuecke, v.Gipfel, v.Vorfaelle, v.Rasten) }).ToArray()),
            ["firmen"] = new JsonArray(Firmen.Select(f => (JsonNode?)f.Speichern()).ToArray()), ["belegt"] = new JsonArray(_wo.Values.OrderBy(b => Rang(b.Gruppe)).Concat(_firmen).Select(B).ToArray()), ["vor"] = new JsonArray(_laesstVor.OrderBy(p => Rang(p.Key)).Select(p => (JsonNode?)new JsonArray(Wo(p.Key), p.Value)).ToArray()),
            ["leihfrage"] = _leihfrage is { } lf ? new JsonArray(lf.Von, lf.Wer) : null, ["seile"] = new JsonArray(_seile.OrderBy(p => p.Key).Select(p => (JsonNode?)new JsonArray(p.Key, p.Value)).ToArray()), ["erlaubt"] = new JsonArray(_erlaubt.OrderBy(p => p.Key).Select(p => (JsonNode?)new JsonArray(p.Key.Von, p.Key.Wer, p.Value ? 1 : 0)).ToArray()),
            ["getroffen"] = new JsonArray(_getroffen.OrderBy(p => p.Key).Select(p => (JsonNode?)new JsonArray(p.Key.Item1, p.Key.Item2, p.Key.Item3 ? 1 : 0, p.Value.DayNumber)).ToArray()), ["gesehen"] = new JsonArray(_gesehen.Order().Select(p => (JsonNode?)new JsonArray(p.Item1, p.Item2)).ToArray()), ["gefragt"] = new JsonArray(_gefragt.Order().Select(p => (JsonNode?)new JsonArray(p.Item1, p.Item2)).ToArray()),
            ["umwege"] = new JsonArray(_umwege.Where(p => Rang(p.Key) < int.MaxValue - 1 && ReferenceEquals(p.Key.Weg, p.Value.Weg) && p.Value.Tag == DateOnly.FromDateTime(p.Key.Jetzt).DayNumber).OrderBy(p => Rang(p.Key)).Select(p => (JsonNode?)new JsonObject { ["g"] = Wo(p.Key), ["an"] = p.Value.Stelle, ["tag"] = p.Value.Tag, ["weg"] = p.Value.Was is { } w ? Bergtour.Speichern(w.Weg) : null, ["stelle"] = p.Value.Was?.Stelle ?? 0 }).ToArray()),
            ["fragen"] = new JsonArray(_fragen.Select(f => (JsonNode?)new JsonObject { ["art"] = (int)f.Art, ["g"] = Wo(f.Gruppe), ["b"] = Wo(f.Ihre), ["seil"] = f.Seil, ["wer"] = f.Opfer, ["da"] = f.Da, ["kraft"] = f.Kraft }).ToArray()),
            ["eng"] = new JsonArray(_eng.OrderBy(p => p.Key).Select(p => (JsonNode?)new JsonArray(p.Key.Hinten, p.Key.Vorn, p.Key.Tag, p.Value ? 1 : 0)).ToArray()),
            ["gerufen"] = new JsonArray(_gerufen.Order().Select(p => (JsonNode?)new JsonArray(p.Wer, p.Opfer)).ToArray()),
        };
    }

    /// <param name="tour">Baut eine Tour, null ist die des Spielers.</param>
    internal void Laden(JsonObject o, Func<JsonObject?, Bergtour> tour, Func<JsonObject, string, (Expedition, Expeditionskarte, Linien.Linie)> expedition)
    {
        static int[] Z(JsonNode? x) => x!.AsArray().Select(y => y!.GetValue<int>()).ToArray(); Heute = DateOnly.FromDayNumber(o["heute"]!.GetValue<int>());
        foreach (var x in o["teams"]!.AsArray())
        {
            var art = (Teamart)x!["art"]!.GetValue<int>(); Bergtour? to = art == Teamart.Spieler ? tour(null) : x["tour"] is JsonObject y ? tour(y) : null; (Expedition E, Expeditionskarte K, Linien.Linie L)? e = x["expedition"] is JsonObject z ? expedition(z, x["route"]!.GetValue<string>()) : null;
            var t = new Team { Nr = x["nr"]!.GetValue<int>(), Art = art, Tour = to, Expedition = e?.E, Karte = e?.K, Linie = e?.L, Ziel = x["ziel"]!.GetValue<string>(), Route = x["route"]!.GetValue<string>(), Will = (Zielart)x["will"]!.GetValue<int>(), TageUebrig = x["tage"]!.GetValue<double>() };
            foreach (var r in x["ergebnisse"]!.AsArray()) t.Ergebnisse.Add(new(r!["w"]!.GetValue<DateTime>(), r["f"]!.GetValue<int>(), (Etappenausgang)r["was"]!.GetValue<int>(), Z(r["l"]))); foreach (var r in x["gefahren"]!.AsArray()) t.Gefahren.Add(new(r!["w"]!.GetValue<DateTime>(), Z(r["f"]), (Welt.Abgang)r["was"]!.GetValue<int>())); Nimm(t); if (art != Teamart.Spieler) SetzeFern(t, x["fern"]!.GetValue<bool>());
        }
        Berggruppe? G(JsonNode? n) { if (n is null) return null; var z = Z(n); return z[0] < 0 || z[1] < 0 ? null : Teams[z[0]].Tour!.Gruppen[z[1]]; } Team T(JsonNode? n) => Teams[Z(n)[0]];
        foreach (var x in o["zusammen"]!.AsArray())
        {
            var a = G(x!["a"])!; var b = G(x["b"])!; var ab = Z(x["ab"]); var tb = T(x["b"]); var nummern = Z(x["gaeste"]);
            // Wer noch auf dem Weg zu ihnen ist, steht in seiner eigenen Gruppe, die anderen sind schon dort
            foreach (int nr in nummern) _teamVon[nr] = tb;
            Zusammen.Add(new Verbund { TeamA = T(x["a"]), A = a, TeamB = tb, B = b, Fest = x["fest"]!.GetValue<bool>(), GeprueftAn = Z(x["seil"])[0], Geklaert = Z(x["seil"])[1] != 0, Hilft = x["hilft"]!.GetValue<bool>(), KommtUm = x["kommt"]?.GetValue<DateTime>(), Gaeste = nummern.Select(nr => (x["kommt"] is null ? T(x["a"]).Leute : b.Leute).First(l => l.Nummer == nr)).ToList(), Stuecke = ab[0], Gipfel = ab[1], Vorfaelle = ab[2], Rasten = ab[3] });
        }
        for (int i = 0; i < Teams.Count; i++) if (o["teams"]![i]!["spricht"]!.GetValue<int>() is not 0 and var spricht) Teams[i].Vertreter = Finde(spricht);
        foreach (var x in o["firmen"]!.AsArray()) Firmen.Add(Firmenteam.Laden(x!.AsObject()));
        foreach (var x in o["belegt"]!.AsArray()) { var g = G(x!["g"]); if (g is null && x["g"] is not null) continue; var b = new Belegung(g, x["von"]!.GetValue<DateTime>(), x["bis"]!.GetValue<DateTime>(), Z(x["f"]), x["k"]!.GetValue<bool>(), x["ab"]!.GetValue<bool>(), x["je"]!.GetValue<double>()) { Seit = x["seit"]?.GetValue<DateTime>() }; if (g is null) _firmen.Add(b); else _wo[g] = b; if (b.Klettert) Belege(b); }
        foreach (var x in o["vor"]!.AsArray()) if (G(x![0]) is { } g) _laesstVor[g] = x[1]!.GetValue<double>(); if (o["leihfrage"] is JsonArray lf) _leihfrage = (lf[0]!.GetValue<int>(), lf[1]!.GetValue<int>()); foreach (var x in o["seile"]!.AsArray()) { var z = Z(x); _seile[z[0]] = z[1]; } foreach (var x in o["erlaubt"]!.AsArray()) { var z = Z(x); _erlaubt[(z[0], z[1])] = z[2] != 0; }
        foreach (var x in o["getroffen"]!.AsArray()) { var z = Z(x); _getroffen[(z[0], z[1], z[2] != 0)] = DateOnly.FromDayNumber(z[3]); } foreach (var x in o["gesehen"]!.AsArray()) { var z = Z(x); _gesehen.Add((z[0], z[1])); } foreach (var x in o["gefragt"]!.AsArray()) { var z = Z(x); _gefragt.Add((z[0], z[1])); }
        foreach (var x in o["umwege"]!.AsArray()) if (G(x!["g"]) is { } g) _umwege[g] = (g.Weg, x["an"]!.GetValue<int>(), x["tag"]!.GetValue<int>(), x["weg"] is { } w ? (T(x["g"]).Tour!.LadeWeg(w, false), x["stelle"]!.GetValue<int>()) : null);
        foreach (var x in o["fragen"]!.AsArray()) _fragen.Add(new((Teamfragenart)x!["art"]!.GetValue<int>(), G(x["g"])!, T(x["b"]), G(x["b"])!, x["seil"]!.GetValue<bool>(), x["wer"]!.GetValue<int>(), x["da"]!.GetValue<DateTime>(), x["kraft"]!.GetValue<double>()));
        foreach (var x in o["eng"]?.AsArray() ?? new JsonArray()) { var z = Z(x); _eng[(z[0], z[1], z[2])] = z[3] != 0; }
        foreach (var x in o["gerufen"]!.AsArray()) { var z = Z(x); _gerufen.Add((z[0], z[1])); }
        var za = Z(o["zahl"]); (_naechstes, Getroffen, Gewartet, Vorgelassen, VonAnderenGetroffen) = (za[0], za[1], za[2], za[3], za[4]);
    }
}
