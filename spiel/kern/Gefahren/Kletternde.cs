using System.Text.Json.Nodes;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Gefahren;

/// <summary>
/// Wo gerade jemand in brüchigem Fels klettert (S3.7). Wer darunter ist, bekommt doppelt so viele Steine ab. Gemerkt wird je Seilschaft nur die Stelle, an der sie zuletzt war.
/// ANNAHME: Es zählen nur andere Seilschaften und nicht der eigene Partner.
/// </summary>
public sealed class Kletternde
{
    private sealed record Eintrag(int[] Leute, int[] Felder, double Von, double Bis);

    private readonly Gelaende _g;
    private readonly Gefahrenregeln _r;
    private readonly Dictionary<int, Eintrag> _je = new();                         // nach dem ersten der Seilschaft
    private readonly Dictionary<(int, int), List<(int Feld, Eintrag E)>> _zellen = new();
    private readonly object _schloss = new();

    public Kletternde(Gelaende g, Gefahrenregeln r) { _g = g; _r = r; }
    /// <summary>Fortlaufende Stunden, über Mitternacht hinweg.</summary>
    public static double Zeit(DateOnly tag, double uhr) => Wetter.TagNr(tag) * 24.0 + uhr;
    private (int, int) Zelle(int f) => ((int)Math.Floor(_g.X[f] / _r.ObenM), (int)Math.Floor(_g.Y[f] / _r.ObenM));

    /// <summary>Diese Seilschaft klettert jetzt so lange an diesen Feldern, wo es brüchig ist.</summary>
    public void Klettert(IReadOnlyList<Geher> leute, IReadOnlyList<int> bruechig, DateOnly tag, double uhr, double stunden)
    {
        lock (_schloss)
        {
            Weg(leute[0].Wer.Nummer);
            if (bruechig.Count > 0) Dazu(leute[0].Wer.Nummer, new Eintrag(leute.Select(l => l.Wer.Nummer).ToArray(), bruechig.ToArray(), Zeit(tag, uhr), Zeit(tag, uhr) + stunden));
        }
    }
    private void Dazu(int wer, Eintrag e) { _je[wer] = e; foreach (int f in e.Felder) { if (!_zellen.TryGetValue(Zelle(f), out var l)) _zellen[Zelle(f)] = l = new(); l.Add((f, e)); } }
    private static bool Eigen(Eintrag e, IReadOnlyList<int> leute) { foreach (int l in e.Leute) if (leute.Contains(l)) return true; return false; }
    private void Weg(int wer)
    {
        if (!_je.Remove(wer, out var e)) return;
        foreach (var z in e.Felder.Select(Zelle).Distinct()) if (_zellen.TryGetValue(z, out var l)) { l.RemoveAll(x => ReferenceEquals(x.E, e)); if (l.Count == 0) _zellen.Remove(z); }
    }

    /// <summary>Klettert gerade jemand über diesem Feld? Darüber heißt höher und in der Falllinie.</summary>
    /// <param name="ausser">Die eigenen Leute zählen nicht.</param>
    /// <param name="beginn">Seit wann man selbst an dieser Stelle ist. Dann zählt nur, wer schon vorher oben war. Sonst käme es darauf an, welche von zwei gleichzeitigen Seilschaften zuerst gerechnet wird.</param>
    public bool Ueber(int feld, DateOnly tag, double uhr, IReadOnlyList<int>? ausser, double? beginn = null) => WerUeber(feld, tag, uhr, ausser, beginn) is not null;
    /// <summary>Wer dort klettert, null wenn niemand.</summary>
    public IReadOnlyList<int>? WerUeber(int feld, DateOnly tag, double uhr, IReadOnlyList<int>? ausser, double? beginn = null)
    {
        lock (_schloss)
        {
            if (_je.Count == 0) return null;
            double t = Zeit(tag, uhr); var (zx, zy) = Zelle(feld); int r = _g.Richtung[feld];
            double w = r * 2 * Math.PI / 180, bergabX = Math.Sin(w), bergabY = -Math.Cos(w);       // y läuft in der Karte nach Süden
            for (int i = -1; i <= 1; i++)
                for (int j = -1; j <= 1; j++)
                    if (_zellen.TryGetValue((zx + i, zy + j), out var l))
                        foreach (var (f, e) in l)
                        {
                            if (t < e.Von || t >= e.Bis || beginn is double b && e.Von >= b - 1e-9 || ausser is not null && Eigen(e, ausser)) continue;
                            double hoch = _g.Z[f] - _g.Z[feld];
                            if (hoch <= 0 || hoch > _r.ObenM) continue;
                            double dx = _g.X[f] - _g.X[feld], dy = _g.Y[f] - _g.Y[feld], seit = r == 255 ? Math.Sqrt(dx * dx + dy * dy) : Math.Abs(dx * bergabY - dy * bergabX);
                            if (seit <= _r.ObenSeitlichM + _r.ObenSeitlichJeM * hoch) return e.Leute;
                        }
            return null;
        }
    }

    public JsonArray Speichern() { lock (_schloss) return new JsonArray(_je.OrderBy(p => p.Key).Select(p => (JsonNode?)new JsonArray(Zahlen(p.Value.Leute), Zahlen(p.Value.Felder), p.Value.Von, p.Value.Bis)).ToArray()); }
    private static JsonArray Zahlen(int[] a) => new(a.Select(x => (JsonNode?)x).ToArray());
    public void Laden(JsonArray a)
    {
        _je.Clear(); _zellen.Clear();
        foreach (var x in a)
        {
            int[] Z(int i) => x![i]!.AsArray().Select(y => y!.GetValue<int>()).ToArray();
            var e = new Eintrag(Z(0), Z(1), x![2]!.GetValue<double>(), x[3]!.GetValue<double>());
            if (e.Felder.Any(f => f < 0 || f >= _g.N)) throw new InvalidDataException("Seilschaft auf einem Feld, das es nicht gibt");
            Dazu(e.Leute[0], e);
        }
    }
}
