using System.Text.Json.Nodes;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Leiten;
using Bergereignis = MountainMaster.Kern.Entscheiden.Bergereignis;

namespace MountainMaster.Kern.Szenen;

/// <summary>
/// Was eine Expedition an einem Tag meldet, als eine Szene ohne Auswahl (S4.7, P39). Eingeteilt und entschieden wird auf den Seiten der Expedition. Erzählt wird mit "you", was der Kletterer des Spielers selbst erlebt, höchstens vier Sätze, das Wichtigste zuerst.
/// Was andere tun, kommt höchstens als Nachricht dazu, eine am Tag, und nur, wenn sie ihn erreicht hat (<see cref="Nachricht"/>).
/// Die Etappen, die der Spieler selbst geht, laufen wie jede Tour über <see cref="Szenenfolge"/>.
/// </summary>
public sealed class Lagerszenen
{
    private readonly Spielkern _k; private readonly Expedition _x; private readonly Szenenregeln _r; private readonly Dictionary<string, int> _zuletzt = new(StringComparer.Ordinal);
    private readonly Dictionary<int, int> _morgens = new(); private readonly List<Nachricht> _offen = new();       // wo jeder zuletzt schlief, und was der Spieler noch nicht weiß
    public Erzaehler Erzaehler { get; }
    public Expedition Expedition => _x;
    public List<Szene> Tagebuch { get; } = new();

    public Lagerszenen(Spielkern kern, Expedition x, Szenenregeln regeln, Bergnamen namen, int spieler) { (_k, _x, _r) = (kern, x, regeln); Erzaehler = new Erzaehler(kern, regeln, namen, spieler, x.Leute.Select(l => l.Nummer)) { KannVerlieren = (wer, was) => x.KannVerlieren(wer ?? spieler, was, kern.Unterwegs.Regeln.HammerBis), Lager = Nummer, Mit = (_, uhr) => uhr is >= 4 and < 10 ? new[] { "seil", "zelt", "kocher", "handschuhe", "geschlafen" } : new[] { "seil", "zelt", "kocher", "handschuhe" } }; MerkeLager(); }
    private void MerkeLager() { _morgens.Clear(); foreach (var l in _x.Leute) _morgens[l.Nummer] = l.Wo; }
    private int? Nummer(int feld) { int i = _x.Lager.FindIndex(l => l.Feld == feld); return i < 0 ? null : i; }

    /// <summary>Holt ab, was seit dem letzten Mal gemeldet wurde. null heißt, es war nichts, was man erzählen müsste.</summary>
    public Szene? Tag()
    {
        var alle = _x.Ereignisse.OrderBy(e => e.Tag).ThenBy(e => e.Uhr).ToArray(); _x.Ereignisse.Clear(); foreach (var e in alle) Lagewerte.Fuelle(e, _k, _x); var mit = new Miterlebt(_x, alle, _morgens); var da = alle.Where(e => mit.War(Erzaehler.Spieler, e)).ToArray();
        // Mit dem eigenen Tod endet das Tagebuch (FIX-14, Fund 40)
        Bergereignis? eigener = null; if (_x.Leute.FirstOrDefault(l => l.Nummer == Erzaehler.Spieler) is { M.Lebt: false }) { int tot = Array.FindIndex(da, e => e.Kennung == "berg.tot" && e.Beteiligte[0] == Erzaehler.Spieler); if (tot < 0) { MerkeLager(); return null; } da = da[..(tot + 1)]; eigener = da[^1]; } foreach (var e in da) Erzaehler.Gedaechtnis.Merke(e); var nachricht = Neuigkeit(alle, mit); MerkeLager();
        if (da.Length == 0 && nachricht is null) return null; var nimmt = new List<Satz>(); int heute = eigener is not null ? eigener.Tag.DayNumber : alle.Length > 0 ? alle.Max(e => e.Tag.DayNumber) : nachricht!.Tag.DayNumber, platz = _r.Saetze - (nachricht is null ? 0 : 1);
        foreach (var e in da.Select((e, i) => (e, i)).OrderBy(x => _r.Rang(x.e.Kennung)).ThenBy(x => x.i).Select(x => x.e))
        {
            if (nimmt.Count >= platz) break; if (nimmt.Any(s => s.Kennung == e.Kennung)) continue; /* Streit und Versöhnung an einem Tag heben sich auf */ if (e.Kennung is "berg.streit" or "berg.vertragen" && da.Any(x => x.Kennung != e.Kennung && x.Kennung is "berg.streit" or "berg.vertragen" && x.Beteiligte.Count == e.Beteiligte.Count && x.Beteiligte.All(e.Beteiligte.Contains))) continue; string k = e.Beteiligte.Count > 0 ? e.Kennung + "|" + e.Beteiligte[0] : e.Kennung;
            // Was jeden Tag gleich ist, muss nicht jeden Tag dastehen
            if (!_r.IstSzene(e.Kennung) && _zuletzt.TryGetValue(k, out int vor) && heute - vor < 3) continue; foreach (int p in e.Beteiligte) Erzaehler.Kommt(p);
            if (e.Kennung == "berg.pause_nach_tod" && nachricht?.Kennung == "berg.tot") e.Ohne("um_wen"); var s = Erzaehler.Finde(e, Zahl() == 1, null, nimmt, zahl: Zahl()) ?? (_r.IstSzene(e.Kennung) ? Erzaehler.Finde(e, Zahl() == 1, null, nimmt, true, zahl: Zahl()) : null); int Zahl() => e.Dazu is { Count: > 0 } d ? d.Union(e.Beteiligte).Count() : Math.Max(1, _x.Leute.Count(l => mit.War(l.Nummer, e))); if (s is null) continue; nimmt.Add(s); _zuletzt[k] = heute;
        }
        // Der eigene Tod ist der letzte Satz, mit dem Tag und der Stunde, in der er geschah (WM-FUNDE, S F42)
        if (eigener is not null) nachricht = null;
        bool not = nimmt.Any(s => _r.IstNotfall(s.Kennung)); if (nachricht is not null) nimmt.Add(nachricht); if (nimmt.Count == 0) return null; /* Am Tag geht es der Reihe nach, zuerst die Nachricht von gestern (TEXTE 2) */ nimmt = nimmt.OrderBy(s => s.Kennung == eigener?.Kennung ? 1 : 0).ThenBy(s => s.Zeit).ToList(); foreach (var s in nimmt) { Erzaehler.Gelesen(s); if (s.Kennung.Length > 0 && _k.Texte.Berg.Fassung(s.Schluessel)?.Verlust is { } weg) _x.Verliert(s.Wer ?? Erzaehler.Spieler, weg, _k.Unterwegs.Regeln.HammerBis); } var o = _k.Gelaende!.OrteAmFeld(nimmt[0].Feld);
        var neu = new Szene { Nr = Tagebuch.Count, Tag = DateOnly.FromDayNumber(heute), Uhr = eigener?.Uhr ?? nimmt.Max(s => s.Zeit).TimeOfDay.TotalHours, Feld = nimmt[0].Feld, Ort = o.Count > 0 ? o[0] : -1 - nimmt[0].Feld, Jetzt = nimmt.Where(s => !s.Gesprochen).ToArray(), Gesagt = nimmt.Where(s => s.Gesprochen).ToArray(), Notfall = not }; Tagebuch.Add(neu); return neu;
    }

    /// <summary>Die wichtigste Nachricht, die ihn heute erreicht. Mehr als eine am Tag gibt es nicht. Was wichtig ist, wartet, bis es ihn erreicht, der Rest ist morgen keine Nachricht mehr.</summary>
    private Satz? Neuigkeit(IReadOnlyList<Bergereignis> alle, Miterlebt mit)
    {
        int ich = Erzaehler.Spieler; if (_x.Leute.FirstOrDefault(l => l.Nummer == ich) is not { Da: true, Erkundet: null } p) return null;
        foreach (var e in alle)
        {
            // Was er selbst sieht, braucht ihm niemand mehr zu erzählen. Ist einer gefunden, ist er nicht mehr vermisst
            if (e.Kennung is "berg.gefunden_lebend" or "berg.gefunden_tot" or "berg.tot") _offen.RemoveAll(n => n.Kennung is "berg.vermisst" or "berg.verletzt_schwer" && n.Wer.Contains(e.Beteiligte[^1]));
            if (mit.War(ich, e) || mit.Lager(e) is not { } lager || Nachricht.Aus(e, lager, _x.Leute.Where(l => l.Nummer != ich && mit.War(l.Nummer, e)).Select(l => l.Nummer)) is not { } neu) continue; _offen.Add(neu);
        }
        bool glas = alle.Any(e => e.Kennung == "berg.fernglas" && e.Dazu?.Contains(ich) == true), funk = mit.HoertFunk(p); Satz? satz = null;
        foreach (var n in _offen.OrderBy(n => _r.Rang(n.Kennung)).ThenBy(n => n.Tag).ToArray())
        {
            string k = "nachricht|" + n.Kennung; int heute = mit.Gestern.DayNumber; if (n.Kennung == "berg.lager_weg" && p.Wo >= n.Lager) { _offen.Remove(n); continue; } if (!n.Bleibt && _zuletzt.TryGetValue(k, out int vor) && heute - vor < 3) continue;
            int? erzaehlt = n.Zeugen.Where(z => _x.Leute.FirstOrDefault(l => l.Nummer == z) is { Da: true } l && l.Wo == p.Wo).Select(z => (int?)z).FirstOrDefault(); bool gemeldet = funk && _x.Lager[Math.Min(n.Lager, _x.Lager.Count - 1)].Gemeldet.Tag >= mit.Tagnummer(n.Tag);
            string kurz = n.Kennung["berg.".Length..], weg; int? wer, wen = null;
            if (erzaehlt is { } z) (weg, wer, wen) = (kurz + "_erzaehlt", z, n.Wer.Length > 0 ? n.Wer[0] : null); else if (gemeldet) (weg, wer) = (kurz + "_funk", n.Wer.Length > 0 ? n.Wer[0] : null); else if (glas && n.Kennung == "berg.gipfel" && n.Tag == mit.Gestern) (weg, wer) = (kurz + "_sicht", null); else continue;
            if (weg == "gipfel_funk") { weg += n.Wer.Length == 1 ? "_einer" : n.Wer.Length == 2 ? "_zwei" : "_mehr"; if (n.Wer.Length == 2) wen = n.Wer[1]; }
            string anfang = "szene.nachricht_" + weg + "_"; int nr = 1; while (_k.Texte.Gibt(anfang + (nr + 1))) nr++; string text = Enumerable.Range(1, nr).Select(i => anfang + i).OrderBy(Erzaehler.ZuletztDran).First();
            foreach (int q in new[] { wer, wen }.OfType<int>()) Erzaehler.Kommt(q); satz = new Satz(n.Kennung, text, mit.Gestern, 19, _x.Lager[Math.Min(p.Wo, _x.Lager.Count - 1)].Feld, wer, wen, n.Ort, n.Uhr); _zuletzt[k] = heute; _offen.Remove(n); break;
        }
        _offen.RemoveAll(n => !n.Bleibt); return satz;
    }

    internal JsonObject Speichern() => new() { ["spieler"] = Erzaehler.Spieler, ["texte"] = Erzaehler.Speichern(), ["tagebuch"] = new JsonArray(Tagebuch.Select(s => (JsonNode?)s.Speichern()).ToArray()), ["morgens"] = new JsonArray(_morgens.OrderBy(x => x.Key).Select(x => (JsonNode?)new JsonArray(x.Key, x.Value)).ToArray()), ["offen"] = new JsonArray(_offen.Select(n => (JsonNode?)n.Speichern()).ToArray()), ["zuletzt"] = new JsonObject(_zuletzt.OrderBy(x => x.Key, StringComparer.Ordinal).Select(x => KeyValuePair.Create(x.Key, (JsonNode?)x.Value))) };
    internal static Lagerszenen Laden(JsonObject o, Spielkern kern, Expedition x, Szenenregeln regeln, Bergnamen namen)
    {
        var l = new Lagerszenen(kern, x, regeln, namen, o["spieler"]!.GetValue<int>()); l.Erzaehler.Laden(o["texte"]!.AsObject()); l.Tagebuch.AddRange(o["tagebuch"]!.AsArray().Select(s => Szene.Laden(s!))); foreach (var (k, v) in o["zuletzt"]!.AsObject()) l._zuletzt[k] = v!.GetValue<int>();
        if (o["morgens"] is JsonArray m) { l._morgens.Clear(); foreach (var q in m) l._morgens[q![0]!.GetValue<int>()] = q[1]!.GetValue<int>(); } if (o["offen"] is JsonArray w) l._offen.AddRange(w.Select(q => Nachricht.Laden(q!))); return l;
    }
}
