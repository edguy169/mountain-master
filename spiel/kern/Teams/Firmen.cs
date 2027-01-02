using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.AndereTeams;

/// <summary>Ab 1995 bringen Firmen Kunden auf den Everest, später auf andere hohe Berge (P166). Auf diesen Normalwegen hängen in der Saison Seile bis oben.</summary>
public sealed class Firmenregeln
{
    /// <param name="Jahr">Ab diesem Jahr.</param>
    public sealed record Normalweg(string Name, int Jahr, string Saison, string? Ziel, string? Route, string? Seite)
    {
        /// <summary>Alle Routen, unter denen dieser Weg auf einer Karte stehen kann (FIX-16).</summary>
        public IReadOnlyList<string> Routen { get; init; } = Array.Empty<string>();
    }
    public sealed record Groesse(int Teams, int Kunden, int FuehrerAusland, int FuehrerNepal) { public int Leute => Kunden + FuehrerAusland + FuehrerNepal; }

    public IReadOnlyList<Normalweg> Wege { get; }
    private readonly int[] _jahre; private readonly Dictionary<string, double[]> _everest; private readonly Dictionary<string, int[]> _norden, _sueden;

    public Firmenregeln(JsonElement d, JsonElement wo, JsonElement jahreszeiten)
    {
        var bekannt = wo.GetProperty("normalwege"); static string? T(JsonElement e, string n) => e.TryGetProperty(n, out var v) ? v.GetString() : null;
        Wege = d.GetProperty("hergerichtet").EnumerateArray().SelectMany(h => h.GetProperty("normalwege").EnumerateArray().SelectMany(n =>
        {
            string name = n.GetString()!, saison = h.GetProperty("saison").GetString()!; int ab = h.GetProperty("ab").GetInt32(); if (!bekannt.TryGetProperty(name, out var b)) return new[] { new Normalweg(name, ab, saison, null, null, null) };
            return (b.ValueKind == JsonValueKind.Array ? b.EnumerateArray().ToArray() : new[] { b }).Select(x => { var routen = x.TryGetProperty("routen", out var r) ? r.EnumerateArray().Select(y => y.GetString()!).ToArray() : T(x, "route") is { } eine ? new[] { eine } : Array.Empty<string>(); return new Normalweg(name, ab, T(x, "saison") ?? saison, T(x, "ziel"), routen.FirstOrDefault(), T(x, "seite")) { Routen = routen }; }).ToArray();
        })).ToArray();
        var e = d.GetProperty("everest").EnumerateObject().ToArray(); _jahre = e.Select(p => int.Parse(p.Name, CultureInfo.InvariantCulture)).ToArray();
        _everest = new[] { "teams_sued", "teams_nord", "kunden_je_team", "fuehrer_ausland", "fuehrer_nepal" }.ToDictionary(n => n, n => e.Select(p => p.Value.GetProperty(n).GetDouble()).ToArray(), StringComparer.Ordinal);
        _andere = d.GetProperty("teams_2020_andere").EnumerateObject().Where(p => p.Value.ValueKind == JsonValueKind.Number).ToDictionary(p => p.Name, p => p.Value.GetInt32(), StringComparer.Ordinal);
        _uebrige = d.GetProperty("teams_2020_andere").GetProperty("übrige 8.000er").EnumerateArray().Select(x => x.GetInt32()).ToArray();
        Dictionary<string, int[]> J(string n) => jahreszeiten.GetProperty("jahreszeiten").GetProperty(n).EnumerateObject().ToDictionary(p => p.Name, p => p.Value.EnumerateArray().Select(x => x.GetInt32()).ToArray(), StringComparer.Ordinal); _norden = J("norden"); _sueden = J("sueden");
    }

    /// <summary>Hat eine Firma diesen Normalweg in diesem Jahr und Monat hergerichtet?</summary>
    public Normalweg? Hergerichtet(string route, DateOnly tag, bool sueden = false)
    {
        foreach (var w in Wege) if (w.Routen.Contains(route) && tag.Year >= w.Jahr && (sueden ? _sueden : _norden).GetValueOrDefault(w.Saison.Replace("ü", "ue").ToLowerInvariant())?.Contains(tag.Month) == true) return w;
        return null;
    }
    /// <summary>Der letzte Tag der Saison, in der man gerade ist. Dann ziehen die Firmen ab.</summary>
    public DateOnly Saisonende(Normalweg w, DateOnly tag, bool sueden = false)
    {
        var monate = (sueden ? _sueden : _norden).GetValueOrDefault(w.Saison.Replace("ü", "ue").ToLowerInvariant()) ?? Array.Empty<int>(); var m = new DateOnly(tag.Year, tag.Month, 1); while (monate.Contains(m.AddMonths(1).Month) && m.AddMonths(1) < new DateOnly(tag.Year, tag.Month, 1).AddMonths(12)) m = m.AddMonths(1); return m.AddMonths(1).AddDays(-1);
    }
    /// <summary>Wie viele Teams an diesem Weg sind und wie groß. ANNAHME: Für die anderen Berge nennt das Konzept nur die Zahl der Teams von 2020, sie gilt ab dem ersten Jahr. An den übrigen sind es 1 bis 2, das wechselt von Jahr zu Jahr. So groß wie am Everest von Süden.</summary>
    public Groesse Gruppe(Normalweg w, int jahr) => jahr < w.Jahr ? new(0, 0, 0, 0) : w.Seite is { } s ? Everest(jahr, s) : Everest(jahr, "sued") with { Teams = _andere.TryGetValue(w.Name, out int z) ? z : _uebrige[(jahr + (w.Ziel?.Length ?? 0)) % _uebrige.Length] };
    private readonly Dictionary<string, int> _andere; private readonly int[] _uebrige;
    /// <summary>ANNAHME: Zwischen den Jahren der Tabelle wird gerundet, was dazwischenliegt.</summary>
    public Groesse Everest(int jahr, string seite)
    {
        if (jahr < _jahre[0]) return new(0, 0, 0, 0); int Z(string n) => (int)Math.Round(Jahreswerte.Gleitend(_jahre, _everest[n], jahr), MidpointRounding.AwayFromZero);
        return new(Z(seite == "nord" ? "teams_nord" : "teams_sued"), Z("kunden_je_team"), Z("fuehrer_ausland"), Z("fuehrer_nepal"));
    }
}

public enum Firmenstand : byte { PasstSichAn, Wartet, ZumGipfel, Hinunter, Fertig }

/// <summary>Jemand aus einem Firmenteam ist verunglückt. Erst jetzt gibt es ihn einzeln.</summary>
/// <param name="Lager">Die Etappe, die an diesem Lager beginnt.</param>
public sealed record Firmenunfall(DateOnly Tag, int Lager, bool Tot, Unfallursache Ursache, bool Kunde, int Kletterer);

/// <summary>
/// Ein Firmenteam ist eine Gruppe mit einem Wurf je Etappe, Kunden und Führer bleiben namenlos (P166). Wie lange sie sich anpassen und wann sie gehen, folgt denselben Regeln wie bei jeder Expedition.
/// </summary>
public sealed class Firmenteam
{
    public int Nr { get; init; } public string Route { get; init; } = ""; public Firmenregeln.Groesse Groesse { get; init; } = new(1, 8, 3, 7);
    /// <summary>Höhen vom Basislager bis zum letzten Lager.</summary>
    public required double[] Hoehen { get; init; }
    public DateOnly Beginn { get; init; }
    public DateOnly Bis { get; init; }
    /// <summary>In diesem Lager schlafen sie heute, 0 ist das Basislager.</summary>
    public int Lager { get; private set; }
    public Firmenstand Stand { get; private set; }
    public DateOnly? Gipfel { get; private set; }
    public List<Firmenunfall> Unfaelle { get; } = new();
    public int Leute => Groesse.Leute - Unfaelle.Count;
    /// <summary>Die Etappen, die sie heute gegangen sind: von welchem Lager, hinauf oder hinunter.</summary>
    public List<(int Von, bool Hinauf)> Heute { get; } = new();
    private int _runde, _naechte, _pause; private bool _oben;

    /// <summary>Ein Tag. Gibt wahr, solange sie am Berg sind.</summary>
    /// <param name="erzeuge">Macht aus einem Namenlosen einen Menschen, wenn ihm etwas passiert. Wahr heißt Kunde.</param>
    public bool Tag(DateOnly heute, IExpeditionsberg berg, Akklimatisierungsplaner hoehe, Func<bool, int> erzeuge, Zufall w)
    {
        Heute.Clear(); if (Stand == Firmenstand.Fertig) return false; var wetter = berg.Wetter(heute); int letztes = Hoehen.Length - 1; var lager = Hoehen[1..];
        if (heute >= Bis && Stand != Firmenstand.Hinunter) Stand = Firmenstand.Hinunter;
        switch (Stand)
        {
            case Firmenstand.PasstSichAn:
                var ziele = hoehe.Ziele(Hoehen[0], lager); if (_runde >= ziele.Count) { Stand = Firmenstand.Wartet; goto case Firmenstand.Wartet; }
                int ziel = ziele[_runde] + 1; var als = hoehe.Als(ziel - 1, Hoehen[ziel], _runde);
                if (_oben) { if (wetter == Phase.Sturm) break; while (Lager > 0) Geht(heute, berg, false, erzeuge, w); _oben = false; _runde++; _pause = als.UntenTage; break; }
                if (_pause > 0) { _pause--; break; }
                if (Lager < ziel) { if (wetter != Phase.Sturm) Geht(heute, berg, true, erzeuge, w); _naechte = 0; if (Lager == ziel) _naechte = 1; }
                else _naechte++;
                if (Lager == ziel && _naechte >= als.Naechte) _oben = true; break;
            case Firmenstand.Wartet:
                if (_pause > 0) { _pause--; break; }
                // Los geht es, wenn die Vorhersage für den Gipfeltag gut ist. Die Führer schätzen sie wie jeder mit Können 7
                var v = berg.Vorhersage(heute, letztes + 1, 7); if (wetter == Phase.Sturm || v[^1] != Phase.Gut || v.Any(p => p == Phase.Sturm)) break; Stand = Firmenstand.ZumGipfel; goto case Firmenstand.ZumGipfel;
            case Firmenstand.ZumGipfel:
                if (wetter == Phase.Sturm) { if (++_naechte > 1) Stand = Firmenstand.Hinunter; break; }
                if (Lager < letztes) { Geht(heute, berg, true, erzeuge, w); _naechte = 0; break; }
                if (wetter != Phase.Gut) { if (++_naechte > 1) Stand = Firmenstand.Hinunter; break; }
                Etappe(heute, berg, letztes, true, erzeuge, w); Gipfel = heute; Etappe(heute, berg, letztes, false, erzeuge, w); Stand = Firmenstand.Hinunter; break;
            case Firmenstand.Hinunter:
                if (wetter == Phase.Sturm && Lager > 0) break; for (int i = 0; i < 2 && Lager > 0; i++) Geht(heute, berg, false, erzeuge, w);
                if (Lager == 0) { if (Gipfel is null && heute < Bis) { Stand = Firmenstand.Wartet; _pause = 3; _naechte = 0; } else Stand = Firmenstand.Fertig; } break;
        }
        return Stand != Firmenstand.Fertig;
    }

    private void Geht(DateOnly heute, IExpeditionsberg berg, bool hinauf, Func<bool, int> erzeuge, Zufall w) { int von = hinauf ? Lager : Lager - 1; Etappe(heute, berg, von, hinauf, erzeuge, w); Lager += hinauf ? 1 : -1; }

    /// <summary>Ein Wurf für die ganze Gruppe: Trifft es jemanden? Die Gefahr der Etappe gilt für hin und zurück, jeder Weg ist die Hälfte.</summary>
    private void Etappe(DateOnly heute, IExpeditionsberg berg, int von, bool hinauf, Func<bool, int> erzeuge, Zufall w)
    {
        Heute.Add((von, hinauf)); var b = berg.Etappe(von, heute, Hoehen[von] > 7000); double einer = 1 - Math.Sqrt(1 - Math.Clamp(b.Chance, 0, 1)); if (w.Random() >= 1 - Math.Pow(1 - einer, Leute)) return;
        bool kunde = w.Random() * Groesse.Leute < Groesse.Kunden; Unfaelle.Add(new(heute, von, w.Random() < b.Tot, b.Ursache, kunde, erzeuge(kunde)));
    }

    /// <summary>
    /// So lange ist eine Kletterstelle mit Fixseil besetzt, wenn so viele hintereinander hinaufwollen: An jedem Stück zwischen zwei Ankern hängt nur einer (P69). ANNAHME, das Konzept nennt nur, dass es an Engstellen Stau gibt.
    /// </summary>
    public static double Besetzt(double stundenFuerEinen, int stuecke, int leute) => stundenFuerEinen * (1 + (leute - 1) / (double)Math.Max(1, stuecke));

    public JsonObject Speichern() => new()
    {
        ["nr"] = Nr, ["route"] = Route, ["groesse"] = new JsonArray(Groesse.Teams, Groesse.Kunden, Groesse.FuehrerAusland, Groesse.FuehrerNepal), ["hoehen"] = new JsonArray(Hoehen.Select(h => (JsonNode?)h).ToArray()), ["von"] = Beginn.DayNumber, ["bis"] = Bis.DayNumber, ["zahlen"] = new JsonArray(Lager, (int)Stand, _runde, _naechte, _pause, _oben ? 1 : 0, Gipfel?.DayNumber ?? -1),
        ["unfaelle"] = new JsonArray(Unfaelle.Select(u => (JsonNode?)new JsonArray(u.Tag.DayNumber, u.Lager, u.Tot ? 1 : 0, (int)u.Ursache, u.Kunde ? 1 : 0, u.Kletterer)).ToArray()),
        // Wo sie heute gehen, steht mit drin: Daran hängen ihr Platz am Berg und der Stau, auch nach dem Laden
        ["etappen"] = new JsonArray(Heute.Select(e => (JsonNode?)new JsonArray(e.Von, e.Hinauf ? 1 : 0)).ToArray()),
    };
    public static Firmenteam Laden(JsonObject o)
    {
        int[] Z(string n) => o[n]!.AsArray().Select(x => x!.GetValue<int>()).ToArray(); var g = Z("groesse"); var z = Z("zahlen");
        var t = new Firmenteam { Nr = o["nr"]!.GetValue<int>(), Route = o["route"]!.GetValue<string>(), Groesse = new(g[0], g[1], g[2], g[3]), Hoehen = o["hoehen"]!.AsArray().Select(x => x!.GetValue<double>()).ToArray(), Beginn = DateOnly.FromDayNumber(o["von"]!.GetValue<int>()), Bis = DateOnly.FromDayNumber(o["bis"]!.GetValue<int>()), Lager = z[0], Stand = (Firmenstand)z[1], _runde = z[2], _naechte = z[3], _pause = z[4], _oben = z[5] != 0, Gipfel = z[6] < 0 ? null : DateOnly.FromDayNumber(z[6]) };
        foreach (var x in o["unfaelle"]!.AsArray()) { var u = x!.AsArray().Select(y => y!.GetValue<int>()).ToArray(); t.Unfaelle.Add(new(DateOnly.FromDayNumber(u[0]), u[1], u[2] != 0, (Unfallursache)u[3], u[4] != 0, u[5])); }
        foreach (var x in o["etappen"]?.AsArray() ?? new JsonArray()) t.Heute.Add((x![0]!.GetValue<int>(), x[1]!.GetValue<int>() != 0));
        return t;
    }
}
