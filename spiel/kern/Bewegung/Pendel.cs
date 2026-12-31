using System.Runtime.CompilerServices;
using System.Text.Json;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Bewegung;

/// <summary>Zahlen fürs Hinüberpendeln (P346) aus daten/bewegung.json.</summary>
public sealed class Pendelregeln
{
    public readonly double WandAb, HoechstensM, TieferHoechstensM, Ablassen, Versuch, Hinueberlassen, SuchStunden;
    public readonly int RisseBis;
    private readonly (double BisM, int Wert)[] _wert;
    private readonly HashSet<string> _absatz;

    internal Pendelregeln(JsonElement d)
    {
        double Z(string n) => Bewegungsregeln.Z(d, n);
        WandAb = Z("wand_ab_grad"); HoechstensM = Z("seitlich_hoechstens_m"); TieferHoechstensM = Z("tiefer_hoechstens_m"); Ablassen = Z("ablassen_minuten") / 60; Versuch = Z("versuch_minuten") / 60; Hinueberlassen = Z("hinueberlassen_minuten") / 60;
        SuchStunden = Z("suche_stunden"); RisseBis = (int)Z("ziel_risse_bis"); _wert = d.GetProperty("wert_bis_m").EnumerateArray().Select(x => (x[0].GetDouble(), x[1].GetInt32())).ToArray(); _absatz = d.GetProperty("ziel_formen").EnumerateArray().Select(x => x.GetString()!).ToHashSet(StringComparer.Ordinal);
    }

    /// <summary>So schwer ist es, wenn das Ziel so weit seitlich liegt.</summary>
    public int Wert(double seitlichM) { foreach (var (bis, w) in _wert) if (seitlichM <= bis + 1e-9) return w; return _wert[^1].Wert; }

    /// <summary>
    /// Kann man von a nach b hinüberpendeln, obwohl es in keiner Route steht? Die Wand muss steil genug sein, und b liegt tiefer, höchstens so weit seitlich und bietet einen Riss, ein Band oder einen Absatz. Sonst null.
    /// </summary>
    /// <remarks>ANNAHME: Seitlich zählt von der Mitte des einen Felds bis zum Rand des anderen, denn man greift, was zuerst kommt.</remarks>
    public Pendel? Von(Gelaende g, int a, int b)
    {
        if (a == b || g.Steil[a] < WandAb || g.Steil[b] < WandAb && g.Lager[b] < 1 || g.Fels[a] == 0 || g.Fels[b] == 0 || g.Eis[b] > 0) return null;
        double tiefer = (double)g.Z[a] - g.Z[b]; if (tiefer <= 0 || tiefer > TieferHoechstensM) return null;
        double x = (double)g.X[a] - g.X[b], y = (double)g.Y[a] - g.Y[b], weit = Math.Sqrt(x * x + y * y), seitlich = weit - Math.Min(weit / 2, Breit(g, b) / 2); if (seitlich <= 0 || seitlich > HoechstensM) return null;
        return Haelt(g, b) ? new Pendel(a, b, seitlich, tiefer) : null;
    }

    /// <summary>Gibt es dort etwas, woran man sich halten oder worauf man stehen kann?</summary>
    public bool Haelt(Gelaende g, int f) => g.Haken[f] > 0 && g.Haken[f] <= RisseBis || g.Lager[f] >= 1 || _absatz.Contains(g.Bausteine[g.Baustein[f]]);

    /// <summary>Breite eines Felds in der Wand. Gespeichert ist nur seine Fläche und wie hoch es reicht.</summary>
    private static double Breit(Gelaende g, int f) => g.Flaeche[f] / Math.Max(5, g.ZMax[f] - g.ZMin[f]);
}

/// <summary>Ein Pendel (P346): Man lässt sich vom Stand ab, schwingt hinüber und hält sich an einem Riss oder Absatz tiefer drüben fest.</summary>
/// <param name="Von">Das Feld mit dem Stand.</param>
/// <param name="Nach">Das Feld, in dem man sich festhält.</param>
/// <param name="Name">Hat es einen eigenen Namen, wie der King Swing, sonst null.</param>
public sealed record Pendel(int Von, int Nach, double SeitlichM, double TieferM, string? Name = null)
{
    /// <summary>So steht der King Swing in der Karte. Er hat eigene Sätze.</summary>
    public const string KingSwing = "King Swing";
    /// <summary>Geht es hier vom Ziel zum Stand zurück? Das geht nur an einem Seil, das noch hängt.</summary>
    public bool Zurueck { get; init; }
    /// <summary>So viele Meter ist man unterwegs.</summary>
    public double LaengeM => Math.Sqrt(SeitlichM * SeitlichM + TieferM * TieferM);
}

/// <summary>Wohin man in einer Gegend von jedem Feld aus pendeln könnte. Wird beim ersten Suchen einmal ausgerechnet.</summary>
public static class Pendelnetz
{
    private static readonly ConditionalWeakTable<Gelaende, Dictionary<int, Pendel[]>> Bekannt = new();

    public static Dictionary<int, Pendel[]> Von(Gelaende gelaende, Pendelregeln r) => Bekannt.GetValue(gelaende.Feldgrund, g =>
    {
        g.Pendeln ??= r; var aus = new List<Pendel>[g.N]; var hier = Enumerable.Range(0, g.N).Where(f => g.Steil[f] >= r.WandAb && g.Fels[f] > 0).ToArray();
        // Seitlich zählt bis zum Rand des Ziels, ein Feld ist selten breiter als 60 m
        Parallel.ForEach(hier, a => { foreach (int b in g.FelderInDerNaehe(g.X[a], g.Y[a], r.HoechstensM + 30)) if (g.Z[b] < g.Z[a] && g.Z[a] - g.Z[b] <= r.TieferHoechstensM && !g.SindNachbarn(a, b) && r.Von(g, a, b) is { } p) (aus[a] ??= new()).Add(p); });
        foreach (var p in g.PendelInRouten) { var l = aus[p.Von] ??= new(); l.RemoveAll(x => x.Nach == p.Nach); if (!g.SindNachbarn(p.Von, p.Nach)) l.Add(p); }
        return Enumerable.Range(0, g.N).Where(f => aus[f] is { Count: > 0 }).ToDictionary(f => f, f => aus[f].OrderBy(p => p.Nach).ToArray());
    });
}

public sealed partial class Unterwegs
{
    /// <summary>
    /// Hinüberpendeln (P346). Einer wird abgelassen und versucht es, die anderen lassen sich danach am Seil hinüber. Gerechnet wird wie beim Klettern (P44), nur dass der Wert von der Weite kommt und ein Sturz ein Anschlagen ist.
    /// </summary>
    private Versuchsplan Pendle(IReadOnlyList<Geher> leute, Stelle st, Pendel p, Vorgehen wie, DateOnly tag, double uhr, double[] last, Stellenlauf? lauf)
    {
        var r = _r.Pendeln; int n = leute.Count;
        Kletterplan Am(int i) => new(leute[i], false, false, new Punktstand(10, p.Nach, double.NaN, double.NaN), 1, 0, 0, Sturzausgang.Nichts, false, last[i]);
        // Hängt noch ein Seil, geht es in beide Richtungen daran. Ohne kommt man nicht zurück
        if (wie.AmFixseil) return Fixseile.Liegt(st) ? new Versuchsplan(Hindernis.Keins, n * r.Hinueberlassen, Enumerable.Range(0, n).Select(Am).ToArray(), 0) : Versuchsplan.Nein(Hindernis.KeinFixseil);
        if (p.Zurueck) return Versuchsplan.Nein(Hindernis.KeinFixseil);
        if (Ausstattung.Beste(leute, Teil.Seil) is not { } seil || Art(leute, wie) != Seilart.Gesichert) return Versuchsplan.Nein(Hindernis.KeinSeil);
        if (!Sicherung.StandMoeglich(leute, p.Von)) return Versuchsplan.Nein(Hindernis.KeineSicherung);
        double dazu = lauf?.Verfehlt == true ? -1 : 0; var stand = Enumerable.Range(0, n).Select(i => Rechnung.Pendeln(leute[i], st, tag, uhr, last[i]).Plus(dazu)).ToArray();
        int vorn = wie.Vorn ?? Enumerable.Range(0, n).OrderByDescending(i => stand[i].Summe).ThenBy(i => i).First(); var s = stand[vorn];
        if (wie.Gangart == Gangart.Vorsichtig && s.Summe < _r.VorsichtigAb) return Versuchsplan.Nein(Hindernis.NichtVorsichtig);
        var plaene = Enumerable.Range(0, n).Select(Am).ToArray();
        // Der Stand hält, er fällt nicht, sondern schlägt an. Verletzt wird er wie bei einem Sturz ins Seil
        plaene[vorn] = new Kletterplan(leute[vorn], true, true, s, _r.Klappt(s.Summe, wie.Gangart), _r.Sturz(s.Summe, wie.Gangart), 0, Sicherung.Faellt(new Zwischensicherung(0, 0, 1, 0), seil, 0), false, last[vorn]);
        double ab = lauf?.Versuche > 0 ? 0 : r.Ablassen;
        return new Versuchsplan(Hindernis.Keins, ab + r.Versuch + (n - 1) * r.Hinueberlassen, plaene, 0) { FehlStunden = r.Versuch, Ablassen = ab };
    }
}
