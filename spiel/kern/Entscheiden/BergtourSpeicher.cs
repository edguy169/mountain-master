using MountainMaster.Kern.Welt;
using System.Text.Json;
using System.Text.Json.Nodes;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Leiten;

namespace MountainMaster.Kern.Entscheiden;

// Die laufende Tour im Spielstand: nur der Stand von jetzt. Körper, Karten, Haken und Würfel speichert der Kern an ihren eigenen Stellen.
// Wartet gerade eine Frage auf den Spieler, steht sie nicht im Stand. Beim nächsten Schritt nach dem Laden kommt sie genauso wieder, denn beim Entscheiden wird nicht gewürfelt.
public sealed partial class Bergtour
{
    private static JsonArray Feld<T>(IEnumerable<T> x) => new(x.Select(y => (JsonNode?)JsonValue.Create(y)).ToArray());
    private static double[] Zahlen(JsonNode? x) => x!.AsArray().Select(y => y!.GetValue<double>()).ToArray();
    private static int[] Nummern(JsonNode? x) => x!.AsArray().Select(y => y!.GetValue<int>()).ToArray();

    public JsonObject Speichern() => new()
    {
        ["ereignisse"] = Ereignisse.Count == 0 ? null : new JsonArray(Ereignisse.Select(e => (JsonNode?)e.Speichern()).ToArray()), ["meldungen"] = Meldungen.Count == 0 ? null : new JsonArray(Meldungen.Select(m => (JsonNode?)m.Speichern()).ToArray()), ["zusammenhalt"] = Zusammenhalt.Speichern(), ["vermisste"] = Vermisste.Count == 0 ? null : Feld(Vermisste), ["gefunden"] = GefundenVonUns.Count == 0 ? null : Feld(GefundenVonUns), ["verlauf"] = Verlauf.Speichern(), ["spielweise"] = (int)Spielweise, ["rivale"] = Rivale, ["zuschauer"] = Zuschauer, ["rekord"] = BringtRekord, ["erst_anders"] = ErstEinenAnderenWeg, ["uneinig"] = _uneins?.Seine ?? _nochmal, ["gruppen"] = new JsonArray(Gruppen.Select(g => (JsonNode?)Speichern(g, ReferenceEquals(Frage?.Gruppe, g) && !ReferenceEquals(_kleinOffen, g) ? _offen?.Lage ?? Frage!.Lage : null, ReferenceEquals(_notOffen?.G, g))).ToArray()),
    };

    /// <summary>Alte Spielstände: Während der Zwischenfrage oder der Rückfrage beim Trennen gespeichert, konnte deren Lage als Anlass darin stehen. Für sie gibt es keine eigene Wahl am Berg, die Zwischenfrage selbst steht in <c>klein</c>.</summary>
    private static void OhneKleinfrage(Berggruppe g)
    {
        if (g.Anlass is Lagenart.Uneinig or Lagenart.Zwischenfall) (g.Anlass, g.FrageOffen) = (default, false);
    }

    internal static JsonObject Speichern(Mitglied l)
    {
        var o = new JsonObject { ["nr"] = l.Nummer, ["ziel"] = (int)l.Ziel, ["essen"] = l.Rationen, ["last"] = l.Geher.LastKg, ["ausruestung"] = new JsonArray(l.Geher.Ausstattung.Alle.Select(x => (JsonNode?)new JsonArray(x.Teil, x.Geraet.Modell.Id, (int)x.Geraet.Zustand, x.Geraet.Gekauft, x.Geraet.BenutztAm, x.Geraet.Halb ? 1 : 0)).ToArray()) };
        if (l.Geher.Ausstattung.Verloren.Count > 0) o["verloren"] = Feld(l.Geher.Ausstattung.Verloren.OrderBy(x => x, StringComparer.Ordinal));
        if (l.Geher.Geuebt.Count > 0) o["geuebt"] = new JsonObject(l.Geher.Geuebt.OrderBy(x => x.Key, StringComparer.Ordinal).Select(x => KeyValuePair.Create(x.Key, (JsonNode?)new JsonArray(x.Value.Tage, x.Value.Geklettert, x.Value.VonAnderen))));
        if (l.Gemuet.Speichern() is { Count: > 0 } g) o["gemuet"] = g;
        if (l.Spieler) o["spieler"] = true; if (l.Flaschenplan != 0) { o["flasche"] = (int)l.Flaschenplan; o["flasche_ab"] = l.FlascheAbM; } if (l.Familie != 1) o["familie"] = l.Familie; if (l.NachScheitern && !l.Koerper.NachScheitern) o["gescheitert"] = true; if (l.Karte is null) o["weiss_alles"] = true; if (l.Geher.KenntWeg) o["kennt_weg"] = true; if (l.Geher.Eingeuebt != 0) o["eingeuebt"] = l.Geher.Eingeuebt; if (l.Geher.Zuletzt is { } z) o["seil"] = (int)z; if (l.GeraetKaputt) o["geraet_kaputt"] = true; if (l.SchmerzTag != 0) o["schmerz_am"] = l.SchmerzTag; if (l.GeblendetAm != 0) o["geblendet_am"] = l.GeblendetAm; if (l.Abgegeben is { } ag) o["abgegeben"] = new JsonArray(ag.Wer, ag.Kg); if (l.FastTot) o["fast_tot"] = true; if (l.Gang is { } gang) o["gang"] = Feld(gang.Wo.OrderBy(x => x).SelectMany(x => new[] { x.Von, x.Bis }).Prepend((int)gang.Wie)); if (l.Voraus is { Count: > 0 } vor) o["voraus"] = Feld(vor.OrderBy(x => x).SelectMany(x => new[] { x.Von, x.Bis })); if (l.Zog.Count > 0) o["zog"] = Feld(l.Zog.Order());
        if (l.Seilwunsch is { Count: > 0 } sw) o["seilwunsch"] = Feld(sw.OrderBy(x => x.Key).SelectMany(x => new[] { x.Key.Von, x.Key.Bis, (int)x.Value }));
        return o;
    }

    private Mitglied LadeMitglied(JsonObject o, Func<int, Ausstattung, Geher> geher, Eigenschaften alle) => LadeMitglied(o, geher, alle, _welt);
    internal static Mitglied LadeMitglied(JsonObject o, Func<int, Ausstattung, Geher> geher, Eigenschaften alle, Welt.WeltAmBerg? _welt, Welt.Ausruestung? markt = null)
    {
        var teile = markt ?? _welt!.Ausruestung;
        int nr = o["nr"]!.GetValue<int>(); var a = new Ausstattung(); foreach (var x in o["ausruestung"]!.AsArray()) a[x![0]!.GetValue<string>()] = new Geraet(teile.Modell(x[1]!.GetValue<string>()), (Geraetezustand)x[2]!.GetValue<int>()) { Gekauft = x[3]?.GetValue<int>(), BenutztAm = x[4]!.GetValue<int>(), Halb = x.AsArray().Count > 5 && x[5]!.GetValue<int>() != 0 }; if (o["verloren"] is JsonArray ve) foreach (var x in ve) a.MerkeVerloren(x!.GetValue<string>());
        var g = geher(nr, a); g.LastKg = o["last"]!.GetValue<double>(); g.KenntWeg = o["kennt_weg"] is not null; g.Eingeuebt = o["eingeuebt"]?.GetValue<double>() ?? 0; g.Geuebt.Clear(); if (o["geuebt"] is JsonObject ue) foreach (var (route, x) in ue) g.Geuebt[route] = new Einuebung(x![0]!.GetValue<double>(), x[1]!.GetValue<bool>(), x[2]!.GetValue<bool>()); g.Zuletzt = o["seil"] is { } s ? (Seilart)s.GetValue<int>() : null;
        var m = new Mitglied(g, Wesenszuege.Von(g.Wer, alle))
        {
            Blick = Welt.Blick.Von(g.Wer, alle), Karte = o["weiss_alles"] is null ? _welt?.Karte(nr) : null, Gemuet = o["gemuet"] is JsonObject ge ? Entscheiden.Gemuet.Laden(ge) : new Gemuet(), Ziel = (Zielgewicht)o["ziel"]!.GetValue<int>(), Rationen = o["essen"]!.GetValue<double>(),
            Spieler = o["spieler"] is not null, Flaschenplan = (Flaschenplan)(o["flasche"]?.GetValue<int>() ?? 0), FlascheAbM = o["flasche_ab"]?.GetValue<double>() ?? 7000, Familie = o["familie"]?.GetValue<double>() ?? 1, NachScheitern = o["gescheitert"] is not null, GeraetKaputt = o["geraet_kaputt"] is not null, SchmerzTag = o["schmerz_am"]?.GetValue<int>() ?? 0, GeblendetAm = o["geblendet_am"]?.GetValue<int>() ?? 0, Abgegeben = o["abgegeben"] is JsonArray ag ? (ag[0]!.GetValue<int>(), ag[1]!.GetValue<double>()) : null, FastTot = o["fast_tot"] is not null,
        };
        if (o["gang"] is JsonArray ga) { var z = Nummern(ga); m.Gang = (Enumerable.Range(0, z.Length / 2).Select(i => (z[2 * i + 1], z[2 * i + 2])).ToHashSet(), (Abstand)z[0]); }
        if (o["seilwunsch"] is JsonArray sw) { var z = Nummern(sw); m.Seilwunsch = Enumerable.Range(0, z.Length / 3).ToDictionary(i => (z[3 * i], z[3 * i + 1]), i => (Seilart)z[3 * i + 2]); }
        if (o["voraus"] is JsonArray vo) { var z = Nummern(vo); m.Voraus = Enumerable.Range(0, z.Length / 2).Select(i => (z[2 * i], z[2 * i + 1])).ToHashSet(); }
        if (o["zog"] is JsonArray zog) m.Zog.UnionWith(Nummern(zog)); return m;
    }

    private const string Abseilen = "abseilen";       // statt eines Wegs hinunter: auf der eigenen Linie abgeseilt (P340)
    // Eine Route aus der Karte steht nur mit ihrer Kennung da, eine eigene Linie mit ihren Feldern
    internal static JsonNode Speichern(Weg w)
    {
        if (w.Route is { } r) return w.Dazu.Length == 0 ? JsonValue.Create(r.Id) : new JsonObject { ["route"] = r.Id, ["dazu"] = Feld(w.Dazu), ["davor"] = w.DazuDavor }; var o = new JsonObject { ["linie"] = w.Stellen[0].Linie, ["felder"] = Feld(w.Stellen.SelectMany(s => s.Glieder).Select(x => x.Feld)) };
        if (w.Stellen.Any(s => s.Seilarbeit > 0)) o["seilarbeit"] = Feld(w.Stellen.Select(s => s.Seilarbeit)); return o;
    }
    internal Weg LadeWeg(JsonNode n, bool ab)
    {
        if (n is not JsonObject o) return Weg.Auf(_g, _g.Route(n.GetValue<string>()) ?? throw new InvalidDataException("Route " + n), _u.Regeln, ab, _welt.Jahr.Steht);
        if (o["route"] is { } id) return LadeWeg(id, ab).Und(Nummern(o["dazu"]), o["davor"]!.GetValue<bool>());
        var w = Weg.Ueber(_g, Nummern(o["felder"]), _u.Regeln, _welt.Jahr.Steht, o["linie"]?.GetValue<string>()); if (o["seilarbeit"] is { } sa) { var z = Zahlen(sa); for (int i = 0; i < Math.Min(z.Length, w.Stellen.Count); i++) w.Stellen[i].Seilarbeit = z[i]; } return w;
    }

    private static JsonObject Speichern(Streckenplan p) => new() { ["wer"] = Feld(p.Wer), ["h"] = Feld(p.StundenAb), ["e"] = new JsonArray(p.EnergieAb.Select(e => (JsonNode?)Feld(e)).ToArray()) };
    private static Streckenplan LadePlan(JsonNode? n, Weg w) => new() { Weg = w, Wer = Nummern(n!["wer"]), StundenAb = Zahlen(n["h"]), EnergieAb = n["e"]!.AsArray().Select(Zahlen).ToArray() };

    /// <summary>Sind alle bei einem Einsatz, ist die Gruppe leer und kann nicht neu planen. Dann gilt der alte Plan, auf die Stellen der neuen Linie verteilt.</summary>
    private static Streckenplan Passend(Streckenplan p)
    {
        int n = p.Weg.Stellen.Count; double[] Neu(double[] a) => a.Length is 0 || a.Length == n || a.Length == n + 1 ? a : Enumerable.Range(0, n).Select(i => a[Math.Min(a.Length - 1, i * a.Length / n)]).ToArray();
        return new() { Weg = p.Weg, Wer = p.Wer, StundenAb = Neu(p.StundenAb), EnergieAb = p.EnergieAb.Length is 0 || p.EnergieAb.Length == n || p.EnergieAb.Length == n + 1 ? p.EnergieAb : Enumerable.Range(0, n).Select(i => p.EnergieAb[Math.Min(p.EnergieAb.Length - 1, i * p.EnergieAb.Length / n)]).ToArray() };
    }

    /// <param name="offen">Worüber diese Gruppe gerade redet, während der Spieler überlegt.</param>
    private static JsonObject Speichern(Berggruppe g, Lagenart? offen, bool notOffen)
    {
        var wege = new[] { g.Auf, g.Ab, g.PlanZurueck!.Weg };
        var o = new JsonObject
        {
            ["leute"] = new JsonArray(g.Leute.Select(l => (JsonNode?)Speichern(l)).ToArray()), ["art"] = (int)g.Art, ["auf"] = Speichern(g.Auf), ["ab"] = g.SeiltAb ? JsonValue.Create(Abseilen) : Speichern(g.Ab), ["weg"] = Array.FindIndex(wege, w => ReferenceEquals(w, g.Weg)), ["stelle"] = g.Stelle, ["jetzt"] = g.Jetzt, ["beginn"] = g.Beginn, ["technik"] = (int)g.Technik, ["stand"] = (int)g.Stand,
            ["merker"] = Feld(new[] { g.Abwaerts, g.Umgekehrt, g.Zelt, g.Frei, g.Neuland, g.Nachziehen, g.Auftrag, g.NeuEntscheiden || offen is not null, g.UmkehrGefragt, g.Kletterten, g.KartenNeu, g.Verirrt, g.VerirrtGemerkt, g.HalbeRationen, g.Gipfeltag, g.NurHin, g.NurHinunter, g.Funk, g.SchautOben, g.KeinZurueck, g.SpurWeg, g.ZuLangsam, g.WetterGewarnt }), ["radio"] = g.Radio, ["anfuehrer"] = g.Anfuehrer?.Nummer, ["klein"] = g.Klein is { } kf ? new JsonArray(kf.Seil ? 1 : 0, kf.Helfer, kf.Rat, kf.Stunden) : null, ["spiegel"] = g.Ab.Stellen.Concat(g.Auf.Stellen).Any(s => s.Seilarbeit > 0) ? null : ReferenceEquals(g.Ab, g.Auf.Zurueck()) ? 1 : ReferenceEquals(g.Auf, g.Ab.Zurueck()) ? 2 : null, ["auf_zeit"] = g.AufZeit ? true : null, ["naechte_geplant"] = g.NaechteGeplant, ["aus_gefragt"] = g.AusGefragt ? true : null, ["kollaps_gefragt"] = g.KollapsGefragt ? true : null, ["mehr"] = new JsonArray(g.MehrStunden, g.Mehrarbeit ? 1 : 0, g.KannBleiben ? 1 : 0, g.BleibtOben ? 1 : 0), ["plan_mal"] = g.PlanMal, ["zahlen"] = Feld(new[] { (int)(offen ?? (g.NeuEntscheiden || g.FrageOffen || g.NotfrageOffen ? g.Anlass : default)), (int)g.LetztesWetter, g.LetzterKoerper, g.GefragtAn, g.TagFertig.DayNumber, g.Warten, g.Zusammengebrochen, g.OhneFortschritt - (offen is null ? 0 : 1), ReferenceEquals(g.NachtWeg, g.Weg) ? g.NachtFuer : -1, g.GedachtAn, g.SackgasseAn, g.Daheim, g.Hoehle, g.HoehleMisslang, g.KleineTag, g.KleineZahl }), ["haken"] = g.Haken, ["umsonst"] = g.UmsonstGerufen.Count > 0 ? new JsonArray(g.UmsonstGerufen.Select(w => (JsonNode?)w).ToArray()) : null,
            ["nachtplan"] = g.Nachtplan.Count == 0 ? null : Feld(g.Nachtplan.SelectMany(p => new[] { p.Key, p.Value }).ToArray()), ["gewarnt"] = g.Gewarnt.Length == 0 ? null : Feld(g.Gewarnt), ["beben"] = g.Beben is { } be ? new JsonArray(be.Grosswetterlage, be.Tag.DayNumber, be.Uhr, (int)be.Staerke, be.Nachbeben) : null, ["tiefer"] = g.Hinuntergegangen == 0 ? null : g.Hinuntergegangen, ["dunkel_gefragt"] = g.DunkelGefragt, ["gut"] = g.Gut, ["nacht"] = Feld(g.NachtBringt), ["plan"] = new JsonArray(Speichern(g.PlanAuf!), Speichern(g.PlanAb!), Speichern(g.PlanZurueck!)),
            ["schlafplatz"] = new JsonArray(wege.Select(w => (JsonNode?)string.Concat(Enumerable.Range(0, w.Stellen.Count).Select(i => g.Schlafplatz.TryGetValue((w, i), out bool ja) ? ja ? '1' : '0' : '-'))).ToArray()),
            ["seile"] = new JsonArray(g.Seile.Select(s => (JsonNode?)new JsonObject { ["wer"] = Feld(s.Leute.Select(l => l.Nummer)), ["drueber"] = s.Drueber, ["fehl"] = s.Fehlversuche, ["oben"] = Feld(s.Leute.Where(l => s.Lauf.IstOben(l.Geher)).Select(l => l.Nummer)), ["verfehlt"] = s.Lauf.Verfehlt, ["versuche"] = s.Lauf.Versuche, ["fortschritt"] = s.Lauf.Fortschritt, ["ueber_boden"] = s.Lauf.UeberBoden, ["vorn"] = s.Vorn }).ToArray()),
        };
        if (offen is not null || g.FrageOffen) o["frage"] = 1; else if (notOffen || g.NotfrageOffen) o["frage"] = 2;
        if (g.Fuehrer is { } f) o["fuehrer"] = f.Nummer; if (g.Ortsfuehrer) o["ortsfuehrer"] = true; if (g.Umkehrzeit is { } u) o["umkehrzeit"] = u; if (g.ObenUm is { } ob) o["oben_um"] = ob; if (g.Hilflos is { } h) o["hilflos"] = h;
        if (wege[2].AbPendel >= 0) o["ab_pendel"] = wege[2].AbPendel; if (g.Gedacht is { } gd) o["gedacht"] = Feld(gd); if (g.Angesagt is { } an) o["angesagt"] = Feld(an); if (g.GlaubtenSeit is { } gs) o["glaubten_seit"] = gs; if (g.VerirrtSeit is { } vs) o["verirrt_seit"] = vs; SpeichereNot(o, g); return o;
    }

    /// <summary>Stellt eine Tour wieder her. Körper, Karten und der Berg müssen schon geladen sein.</summary>
    /// <param name="geher">Baut jemanden aus der Kartei mit dieser Ausrüstung.</param>
    public static Bergtour Laden(JsonObject o, Vorausschau v, Entscheidung e, Gemuetsregeln gemuet, Leiterregeln leiten, Zufall wurf, Func<int, Ausstattung, Geher> geher, Eigenschaften alle)
    {
        var t = new Bergtour(v, e, gemuet, leiten, Tourverlauf.Laden(o["verlauf"]!.AsObject()), wurf) { Spielweise = (Spielweise)o["spielweise"]!.GetValue<int>(), Rivale = o["rivale"]!.GetValue<bool>(), Zuschauer = o["zuschauer"]!.GetValue<bool>(), BringtRekord = o["rekord"]?.GetValue<bool>() ?? false, ErstEinenAnderenWeg = o["erst_anders"]!.GetValue<bool>() }; t._nochmal = o["uneinig"]?.GetValue<int>();
        foreach (var s in t.Verlauf.Stuecke) t.MerkeStaende(s);
        if (o["vermisste"] is { } vm) t.Vermisste.AddRange(Nummern(vm)); if (o["gefunden"] is { } gf) t.GefundenVonUns.AddRange(Nummern(gf));
        foreach (var x in o["gruppen"]!.AsArray()) t.Gruppen.Add(t.LadeGruppe(x!.AsObject(), geher, alle));
        if (o["ereignisse"] is JsonArray er) t.Ereignisse.AddRange(er.Select(x => Bergereignis.Laden(x!))); if (o["meldungen"] is JsonArray me) t.Meldungen.AddRange(me.Select(x => Koerpermeldung.Laden(x!)));
        t.Zusammenhalt.Laden(o["zusammenhalt"] as JsonObject); return t;
    }

    private Berggruppe LadeGruppe(JsonObject x, Func<int, Ausstattung, Geher> geher, Eigenschaften alle)
    {
        var m = x!["merker"]!.AsArray().Select(y => y!.GetValue<bool>()).ToArray(); var z = Nummern(x["zahlen"]);
        // Ist der eine Weg nur der andere rückwärts, wird er wieder so gebaut. Aus den Feldern allein kommen manchmal andere Stellen heraus (RETTUNG)
        int spiegel = x["spiegel"]?.GetValue<int>() ?? 0; var hinunter = spiegel == 2 ? LadeWeg(x["ab"]!, true) : null; var auf = hinunter?.Zurueck() ?? LadeWeg(x["auf"]!, false); var g = new Berggruppe { Auf = auf, Ab = hinunter is not null ? hinunter : spiegel == 1 ? auf.Zurueck() : x["ab"] is JsonValue ab && ab.TryGetValue(out string? wie) && wie == Abseilen ? auf.Abgeseilt() : LadeWeg(x["ab"]!, true), Art = (Gruppenart)x["art"]!.GetValue<int>(), Beginn = x["beginn"]!.GetValue<DateTime>(), Zelt = m[2], Frei = m[3], Neuland = m[4], Radio = x["radio"]?.GetValue<bool>() ?? false, Nachziehen = m[5], Auftrag = m[6], Gipfeltag = m[14], NurHin = m.Length > 15 && m[15], NurHinunter = m.Length > 16 && m[16], Funk = m.Length > 17 && m[17], SchautOben = m.Length > 18 && m[18] };
        g.Nr = Gruppen.Count; g.Leute.AddRange(x["leute"]!.AsArray().Select(y => LadeMitglied(y!.AsObject(), geher, alle))); foreach (var l in g.Leute) StelleSeilwahl(l, g.Frei, Verlauf.Geplant); Mitglied Wer(int nr) => g.Leute.First(l => l.Nummer == nr);
        var schlaf = x["schlafplatz"]!.AsArray().Select(y => y!.GetValue<string>()).ToArray();
        var wege = new[] { g.Auf, g.Ab, g.Auf.Hinunter(x["ab_pendel"]?.GetValue<int>() ?? -1) };
        // Der eigene Weg zurück ist umgedreht manchmal anders eingeteilt, als wenn man ihn aus seinen Feldern neu baut. Dann gilt die Einteilung von vorher (FIX-13)
        if (x["ab"] is JsonObject af && af["felder"] is { } fe && schlaf[1].Length != g.Ab.Stellen.Count) { var felder = Nummern(fe); foreach (var w in new[] { g.Auf.Zurueck(), g.Auf.Hinunter() }) if (w.Stellen.Count == schlaf[1].Length && w.Stellen.SelectMany(s => s.Glieder).Select(y => y.Feld).SequenceEqual(felder)) { g.Ab = wege[1] = w; break; } }
        // Die Karte hat sich seit dem Speichern geändert, und die Route läuft ein Stück anders. Dann stehen sie dort, wo sie waren, oder an der nächsten Stelle der neuen Linie, und planen neu (FIX-13 E)
        bool verlegt = schlaf.Where((y, i) => y.Length != wege[i].Stellen.Count).Any(); if (verlegt) wege[2] = g.Auf.Hinunter(-1);
        g.Weg = wege[x["weg"]!.GetValue<int>()]; g.Stelle = x["stelle"]!.GetValue<int>(); g.Jetzt = x["jetzt"]!.GetValue<DateTime>(); g.Technik = (Technik)x["technik"]!.GetValue<int>(); g.Stand = (Gruppenstand)x["stand"]!.GetValue<int>();
        (g.Abwaerts, g.Umgekehrt, g.NeuEntscheiden, g.UmkehrGefragt, g.Kletterten, g.KartenNeu) = (m[0], m[1], m[7], m[8], m[9], m[10]); (g.Verirrt, g.VerirrtGemerkt, g.HalbeRationen) = (m[11], m[12], m[13]); if (x["umsonst"] is JsonArray umsonst) g.UmsonstGerufen.AddRange(umsonst.Select(w => w!.GetValue<int>())); g.Anlass = (Lagenart)z[0]; g.LetztesWetter = (Bergwetter)z[1]; (g.LetzterKoerper, g.GefragtAn, g.TagFertig, g.Warten, g.Zusammengebrochen, g.OhneFortschritt, g.NachtFuer) = (z[2], z[3], DateOnly.FromDayNumber(z[4]), z[5], z[6], z[7], z[8]); if (z.Length > 13) (g.GedachtAn, g.SackgasseAn, g.Daheim, g.Hoehle, g.HoehleMisslang) = (z[9], z[10], z[11], z[12], z[13]); if (z.Length > 15) (g.KleineTag, g.KleineZahl) = (z[14], z[15]); if (m.Length > 20) (g.KeinZurueck, g.SpurWeg) = (m[19], m[20]); if (m.Length > 21) g.ZuLangsam = m[21]; g.PlanMal = x["plan_mal"]?.GetValue<double>() ?? 0; if (x["mehr"] is JsonArray mehr) { (g.MehrStunden, g.Mehrarbeit) = (mehr[0]!.GetValue<double>(), mehr[1]!.GetValue<int>() == 1); if (mehr.Count > 3) (g.KannBleiben, g.BleibtOben) = (mehr[2]!.GetValue<int>() == 1, mehr[3]!.GetValue<int>() == 1); }
        if (x["klein"] is JsonArray kf) g.Klein = new(kf[0]!.GetValue<int>() == 1, kf[1]!.GetValue<int>(), kf[2]!.GetValue<int>(), kf[3]!.GetValue<double>());
        g.AufZeit = x["auf_zeit"]?.GetValue<bool>() ?? false; g.NaechteGeplant = x["naechte_geplant"]?.GetValue<bool>() ?? g.Leute.All(l => !l.Spieler); g.AusGefragt = x["aus_gefragt"]?.GetValue<bool>() ?? false; g.KollapsGefragt = x["kollaps_gefragt"]?.GetValue<bool>() ?? false; if (x["beben"] is JsonArray be) g.Beben = new Beben(be[0]!.GetValue<string>(), DateOnly.FromDayNumber(be[1]!.GetValue<int>()), be[2]!.GetValue<double>(), (Bebenstaerke)be[3]!.GetValue<int>(), be[4]!.GetValue<bool>()); if (x["gewarnt"] is { } gw) g.Gewarnt = Nummern(gw); g.Hinuntergegangen = x["tiefer"]?.GetValue<int>() ?? 0; if (x["nachtplan"] is JsonArray np) { var nn = Nummern(np); for (int i = 0; i + 1 < nn.Length; i += 2) g.Nachtplan[nn[i]] = nn[i + 1]; }
        g.Gedacht = x["gedacht"] is { } gd ? Nummern(gd) : null; g.Angesagt = x["angesagt"] is { } an ? Nummern(an) : null; g.GlaubtenSeit = x["glaubten_seit"]?.GetValue<DateTime>(); g.VerirrtSeit = x["verirrt_seit"]?.GetValue<DateTime>();
        g.Haken = x["haken"]!.GetValue<double>(); g.DunkelGefragt = x["dunkel_gefragt"]!.GetValue<DateTime>(); g.Gut = x["gut"]!.GetValue<DateTime>(); g.NachtBringt = Zahlen(x["nacht"]); g.NachtWeg = g.Weg; if (verlegt)
        {
            int feld = Verlauf.Stuecke.LastOrDefault(y => y.Felder.Length > 0 && g.Leute.Any(l => Array.IndexOf(y.Leute, l.Nummer) >= 0))?.Felder[^1] ?? -1; g.Stelle = feld < 0 ? 0 : g.Weg.StelleBei(_g, feld); g.Nachtplan.Clear(); g.NachtFuer = g.GedachtAn = g.SackgasseAn = -1; g.NachtBringt = Array.Empty<double>();
            if (g.Leute.Count > 0) { g.PlanZurueck = PlanHinunter(g, wege[2], g.Gut); Plane(g, g.Gut); } else { var q = x["plan"]!; g.PlanAuf = Passend(LadePlan(q[0], g.Auf)); g.PlanAb = Passend(LadePlan(q[1], g.Ab)); g.PlanZurueck = Passend(LadePlan(q[2], wege[2])); } if (x["fuehrer"] is { } fu) g.Fuehrer = Wer(fu.GetValue<int>()); g.Umkehrzeit = x["umkehrzeit"]?.GetValue<DateTime>(); g.ObenUm = x["oben_um"]?.GetValue<DateTime>(); g.Hilflos = x["hilflos"]?.GetValue<int>(); if (x["frage"]?.GetValue<int>() is { } fo) (g.FrageOffen, g.NotfrageOffen) = (fo == 1, fo == 2); OhneKleinfrage(g); LadeNot(x, g); return g;
        }
        var p = x["plan"]!; g.PlanAuf = LadePlan(p[0], g.Auf); g.PlanAb = LadePlan(p[1], g.Ab); g.PlanZurueck = LadePlan(p[2], wege[2]);
        for (int w = 0; w < 3; w++) { string s = schlaf[w]; for (int i = 0; i < s.Length; i++) if (s[i] != '-') g.Schlafplatz[(wege[w], i)] = s[i] == '1'; }
        foreach (var y in x["seile"]!.AsArray())
        {
            var s = new Seilschaft { Drueber = y!["drueber"]!.GetValue<bool>(), Fehlversuche = y["fehl"]!.GetValue<int>(), Vorn = y["vorn"]?.GetValue<int>(), Lauf = new Stellenlauf { UeberBoden = y["ueber_boden"]!.GetValue<double>(), Verfehlt = y["verfehlt"]?.GetValue<bool>(), Versuche = y["versuche"]!.GetValue<int>(), Fortschritt = y["fortschritt"]!.GetValue<double>() } };
            s.Leute.AddRange(Nummern(y["wer"]).Select(Wer)); foreach (int nr in Nummern(y["oben"])) s.Lauf.Oben.Add(Wer(nr).Geher); g.Seile.Add(s);
        }
        if (x["fuehrer"] is { } f) g.Fuehrer = Wer(f.GetValue<int>()); g.Ortsfuehrer = x["ortsfuehrer"]?.GetValue<bool>() ?? false; if (x["anfuehrer"] is { } vorn) g.Anfuehrer = Wer(vorn.GetValue<int>()); g.Umkehrzeit = x["umkehrzeit"]?.GetValue<DateTime>(); g.ObenUm = x["oben_um"]?.GetValue<DateTime>(); g.Hilflos = x["hilflos"]?.GetValue<int>(); if (x["frage"]?.GetValue<int>() is { } fr) (g.FrageOffen, g.NotfrageOffen) = (fr == 1, fr == 2); OhneKleinfrage(g); LadeNot(x, g); return g;
    }
}
