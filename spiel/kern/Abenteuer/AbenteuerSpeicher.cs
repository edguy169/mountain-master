using System.Text.Json.Nodes;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Notfall;

namespace MountainMaster.Kern.Abenteuer;

// Das laufende Abenteuer im Spielstand. Körper, Beziehungen und Würfel speichert der Kern an ihren eigenen Stellen.
// Auch eine offene Frage steht darin, mit allem, was zur Wahl steht. Sie noch einmal zu rechnen, hat sie manchmal beantwortet (FIX-13, Fund 18).
public sealed partial class Abenteuer
{
    private static JsonArray Feld<T>(IEnumerable<T> x) => new(x.Select(y => (JsonNode?)JsonValue.Create(y)).ToArray());
    private static double[] Zahlen(JsonNode? x) => x!.AsArray().Select(y => y!.GetValue<double>()).ToArray(); private static int[] Ganze(JsonNode? x) => x!.AsArray().Select(y => y!.GetValue<int>()).ToArray(); private static bool[] Ja(JsonNode? x) => x!.AsArray().Select(y => y!.GetValue<bool>()).ToArray();

    public JsonObject Speichern()
    {
        var o = new JsonObject
        {
            ["ziel"] = Karte.Ziel, ["beginn"] = Beginn.DayNumber, ["heute"] = Heute.DayNumber, ["neuland"] = Neuland, ["los"] = Losgegangen, ["dran"] = _dran, ["am_ziel"] = new JsonArray(AmZiel.Select(x => (JsonNode?)new JsonArray(x.Key, x.Value.DayNumber)).ToArray()),
            ["gruppen"] = new JsonArray(Gruppen.Select(g => (JsonNode?)Speichern(g)).ToArray()), ["ereignisse"] = new JsonArray(Ereignisse.Select(e => (JsonNode?)e.Speichern()).ToArray()), ["tage"] = new JsonArray(Tage.Select(t => (JsonNode?)new JsonArray(t.Tag.DayNumber, t.Gruppe, (int)t.Tat, t.VonKm, t.BisKm, t.Stunden)).ToArray()),
        };
        if (Tode.Count > 0) o["tode"] = new JsonArray(Tode.Select(x => (JsonNode?)new JsonArray(x.Key, x.Value.Tag.DayNumber, x.Value.Uhr, x.Value.Km)).ToArray());
        if (Frage is { } f) o["frage"] = new JsonObject { ["gruppe"] = f.Gruppe, ["anlass"] = (int)f.Anlass, ["wer"] = f.Wer, ["rat"] = f.Rat, ["worum"] = f.Worum, ["wahlen"] = new JsonArray(f.Wahlen.Select(w => (JsonNode?)new JsonArray((int)w.Tat, w.Gefahr, Math.Min(w.Tage, 1e9), w.Meinung)).ToArray()) };
        if (Zurueckgelassen.Count > 0) o["zurueckgelassen"] = Feld(Zurueckgelassen.SelectMany(x => new[] { x.Wer, x.Wen }));
        if (Wasserwahl != Wasserwahl.Fragen) o["wasserwahl"] = (int)Wasserwahl; if (!Schlitten) o["getragen"] = true; if (EssenMehr is { } em) o["essen_mehr"] = em;
        if (_zusammen.Speichern() is { } z) o["zusammenhalt"] = z; return o;
    }

    private static JsonObject Speichern(Abenteuergruppe g)
    {
        var o = new JsonObject
        {
            ["leute"] = new JsonArray(g.Leute.Select(l => (JsonNode?)Bergtour.Speichern(l)).ToArray()), ["leiter"] = g.Leiter, ["stand"] = (int)g.Stand, ["zahlen"] = Feld(new[] { g.Km, g.Rationen, g.Wasser, g.LetzterBrunnenKm, g.HeuteKm, g.HeuteStunden, g.AmOrt, g.RestUhr, g.RestStunden, g.UmwegStunden, g.VonKm }),
            ["ganze"] = Feld(new[] { g.Richtung, g.Kamele, g.Medizin, (int)g.Einteilung, g.SeitPause, g.SeitDorf, g.Sturmtage, g.Verirrtage, (int)g.Heute, (int)g.LetztesWetter, (int)g.Anlass, g.Knapp, g.GefragtAm, g.Notfall, g.BeiIhm, g.KameleOhne, g.WasserStufe }),
            ["ja"] = Feld(new[] { g.Funk, g.HalbeRationen, g.Verirrt, g.Morgens, g.NeuEntscheiden, g.WasserGemeldet, g.KnappGemeldet, g.HeissGemeldet, g.DoppeltGemeldet, g.KeineHilfeGemeldet }), ["zelte"] = Feld(g.Zelte.Select(z => (int)z)), ["nachschub"] = Feld(g.Nachschub),
        };
        if (g.Zuletzt.Count > 0) o["zuletzt"] = new JsonObject(g.Zuletzt.OrderBy(z => z.Key, StringComparer.Ordinal).Select(z => KeyValuePair.Create(z.Key, (JsonNode?)z.Value)));
        if (g.AufgebenBis is { } a) o["aufgeben_bis"] = a; if (g.AmWasser is { } aw) o["am_wasser"] = aw; if (g.WasserBis is { } wb) o["wasser_bis"] = wb; if (g.HilfeAb is { } h) o["hilfe_ab"] = h.DayNumber; if (g.AusDemDorf) o["aus_dem_dorf"] = true; if (g.Mitgenommen.Count > 0) o["mitgenommen"] = Feld(g.Mitgenommen.Order()); if (g.Tote.Count > 0) o["tote"] = Feld(g.Tote.Order()); if (g.Geredet.Count > 0) o["geredet"] = new JsonArray(g.Geredet.OrderBy(x => x.Key).Select(x => (JsonNode?)new JsonArray(x.Key, x.Value)).ToArray());
        if (g.InSpalte.Count > 0) o["in_spalte"] = new JsonArray(g.InSpalte.Select(x => (JsonNode?)new JsonArray(x.Key, x.Value.Tiefe, x.Value.Wand, x.Value.Versuche, (int)x.Value.Verletzt, x.Value.Gehalten, x.Value.Gemeldet)).ToArray()); return o;
    }

    /// <summary>Stellt ein Abenteuer wieder her. Körper und Kartei müssen schon geladen sein.</summary>
    /// <param name="mitglied">Baut jemanden aus dem, was <see cref="Bergtour"/> über ihn gespeichert hat.</param>
    public static Abenteuer Laden(JsonObject o, Abenteuerkarte karte, Abenteuerumfeld umfeld, Abenteuerwetter wetter, Rettungsdienst dienst, Zufall wurf, Func<JsonObject, Mitglied> mitglied, Beziehungen? beziehungen)
    {
        var t = new Abenteuer(karte, umfeld, wetter, dienst, DateOnly.FromDayNumber(o["beginn"]!.GetValue<int>()), o["neuland"]!.GetValue<bool>(), wurf, beziehungen) { Heute = DateOnly.FromDayNumber(o["heute"]!.GetValue<int>()), Losgegangen = o["los"]!.GetValue<int>(), _dran = o["dran"]!.GetValue<int>(), Wasserwahl = (Wasserwahl)(o["wasserwahl"]?.GetValue<int>() ?? 0), Schlitten = o["getragen"] is null, EssenMehr = o["essen_mehr"]?.GetValue<double>() };
        foreach (var x in o["am_ziel"]!.AsArray()) t.AmZiel[x![0]!.GetValue<int>()] = DateOnly.FromDayNumber(x[1]!.GetValue<int>()); foreach (var x in o["ereignisse"]!.AsArray()) t.Ereignisse.Add(Abenteuerereignis.Laden(x!)); foreach (var x in o["tage"]!.AsArray()) t.Tage.Add(new(DateOnly.FromDayNumber(x![0]!.GetValue<int>()), x[1]!.GetValue<int>(), (Abenteuertat)x[2]!.GetValue<int>(), x[3]!.GetValue<double>(), x[4]!.GetValue<double>(), x[5]!.GetValue<double>()));
        foreach (var x in o["gruppen"]!.AsArray())
        {
            var z = Zahlen(x!["zahlen"]); var i = Ganze(x["ganze"]); var j = Ja(x["ja"]); var g = new Abenteuergruppe { Nr = t.Gruppen.Count, Leiter = x["leiter"]!.GetValue<int>(), Stand = (Abenteuerstand)x["stand"]!.GetValue<int>(), AufgebenBis = x["aufgeben_bis"]?.GetValue<double>(), WasserBis = x["wasser_bis"]?.GetValue<double>(), AusDemDorf = x["aus_dem_dorf"] is not null, HilfeAb = x["hilfe_ab"] is { } h ? DateOnly.FromDayNumber(h.GetValue<int>()) : null };
            (g.Km, g.Rationen, g.Wasser, g.LetzterBrunnenKm, g.HeuteKm, g.HeuteStunden, g.AmOrt) = (z[0], z[1], z[2], z[3], z[4], z[5], z[6]); if (z.Length > 10) (g.RestUhr, g.RestStunden, g.UmwegStunden, g.VonKm) = (z[7], z[8], z[9], z[10]); if (i.Length > 16) (g.KameleOhne, g.WasserStufe) = (i[15], i[16]); g.AmWasser = x["am_wasser"]?.GetValue<string>(); (g.Richtung, g.Kamele, g.Medizin, g.Einteilung, g.SeitPause, g.SeitDorf, g.Sturmtage, g.Verirrtage, g.Heute) = (i[0], i[1], i[2], (Einteilung)i[3], i[4], i[5], i[6], i[7], (Abenteuertat)i[8]); (g.LetztesWetter, g.Anlass, g.Knapp, g.GefragtAm, g.Notfall, g.BeiIhm) = ((Bergwetter)i[9], (Lagenart)i[10], i[11], i[12], i[13], i[14]);
            (g.Funk, g.HalbeRationen, g.Verirrt, g.Morgens, g.NeuEntscheiden) = (j[0], j[1], j[2], j[3], j[4]); (g.WasserGemeldet, g.KnappGemeldet, g.HeissGemeldet, g.DoppeltGemeldet, g.KeineHilfeGemeldet) = (j[5], j[6], j[7], j[8], j[9]); g.Leute.AddRange(x["leute"]!.AsArray().Select(l => mitglied(l!.AsObject()))); g.Zelte.AddRange(Ganze(x["zelte"]).Select(y => (Geraetezustand)y)); foreach (int n in Ganze(x["nachschub"])) g.Nachschub.Add(n);
            if (x["zuletzt"] is JsonObject zu) foreach (var (k, v) in zu) g.Zuletzt[k] = v!.GetValue<int>(); if (x["mitgenommen"] is { } m) g.Mitgenommen.UnionWith(Ganze(m)); if (x["tote"] is { } to) g.Tote.UnionWith(Ganze(to)); if (x["geredet"] is JsonArray ge) foreach (var y in ge) g.Geredet[y![0]!.GetValue<int>()] = y[1]!.GetValue<int>();
            if (x["in_spalte"] is JsonArray sp) foreach (var y in sp) g.InSpalte[y![0]!.GetValue<int>()] = new() { Tiefe = y[1]!.GetValue<double>(), Wand = y[2]!.GetValue<int>(), Versuche = y[3]!.GetValue<int>(), Verletzt = (Unfallfolge)y[4]!.GetValue<int>(), Gehalten = y[5]!.GetValue<bool>(), Gemeldet = y[6]!.GetValue<bool>() }; t.Gruppen.Add(g);
        }
        if (o["tode"] is JsonArray td) foreach (var x in td) t.Tode[x![0]!.GetValue<int>()] = (DateOnly.FromDayNumber(x[1]!.GetValue<int>()), x[2]!.GetValue<double>(), x[3]!.GetValue<double>());
        if (o["zurueckgelassen"] is { } zg) foreach (var x in Ganze(zg).Chunk(2)) t.Zurueckgelassen.Add((x[0], x[1]));
        if (o["frage"] is JsonObject f) t.Frage = new(f["gruppe"]!.GetValue<int>(), (Lagenart)f["anlass"]!.GetValue<int>(), f["wer"]!.GetValue<int>(), f["wahlen"]!.AsArray().Select(w => new Abenteuerwahl((Abenteuertat)w![0]!.GetValue<int>(), w[1]!.GetValue<double>(), w[2]!.GetValue<double>()) { Meinung = w[3]?.GetValue<string>() }).ToArray(), f["rat"]!.GetValue<int>()) { Worum = f["worum"]?.GetValue<string>() };
        t._zusammen.Laden(o["zusammenhalt"] as JsonObject); return t;
    }
}
