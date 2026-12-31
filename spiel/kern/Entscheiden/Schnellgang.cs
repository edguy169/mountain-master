using MountainMaster.Kern.Bewegung;

namespace MountainMaster.Kern.Entscheiden;

/// <summary>
/// Schnell gehen am Stück (EICHEN-D, Punkt 21): ein langer Zug, etwa von einem hohen Lager zum Gipfel und zurück. Leichtes Gepäck, schnelle Gangart, keine Rast,
/// ohne Seil oder gleichzeitig am Seil, wo sie es sich zutrauen (P96, P97). Gerechnet Stelle für Stelle mit den echten Leuten und denselben Regeln wie Feld für Feld.
/// Alles läuft über die <see cref="Vorausschau"/>, darum gilt es so für Expeditionen, einzelne Touren und ferne Touren.
/// </summary>
public static class Schnellgang
{
    /// <summary>ANNAHME: So viel nimmt mit, wer schnell geht: etwas zu trinken und eine dicke Jacke.</summary>
    public const double LeichtKg = 4;
    /// <summary>ANNAHME: Zu zweit am Seil, zu dritt nur der Rest.</summary>
    private const int AmSeil = 2;

    public readonly record struct Abschnitt(Stelle Stelle, bool Abwaerts, double Stunden, Bedrohung Droht, Seilart Seil);
    /// <param name="Hinauf">Stunden hinauf, so lange wie die langsamste Seilschaft.</param>
    /// <param name="Kraft">Je Kletterer, was der ganze Weg hinauf und hinunter an Energie kostet.</param>
    public sealed record Zug(double Hinauf, double Hinunter, IReadOnlyList<Abschnitt> Hin, IReadOnlyList<Abschnitt> Her, double[] Kraft);

    /// <summary>Wie der Zug mit diesen Leuten aussähe, ohne etwas zu verändern. Unterwegs werden sie dabei müder, und danach richtet sich, was sie sich weiter oben noch zutrauen.</summary>
    /// <returns>null, wenn sie irgendwo gar nicht weiterkommen.</returns>
    public static Zug? Schaetze(Vorausschau v, IReadOnlyList<Mitglied> leute, IReadOnlyList<Stelle> hinauf, IReadOnlyList<Stelle> hinunter, DateTime los)
    {
        int n = leute.Count; if (n == 0) return null; var energie = leute.Select(l => l.Koerper.Energie).ToArray(); var last = leute.Select(l => l.Geher.LastKg).ToArray(); var kraft = new double[n];
        var seile = new List<(Mitglied[] Leute, int Ab)>(); for (int i = 0; i < n;) { int k = n - i <= AmSeil + 1 ? n - i : AmSeil; seile.Add((leute.Skip(i).Take(k).ToArray(), i)); i += k; }
        var uhr = seile.Select(_ => los).ToArray();
        try
        {
            foreach (var l in leute) l.Geher.LastKg = LeichtKg;
            List<Abschnitt>? Gehe(IReadOnlyList<Stelle> weg, bool ab)
            {
                var r = new List<Abschnitt>(weg.Count);
                foreach (var st in weg)
                {
                    double laengste = 0; Bedrohung schlimm = default; var seil = Seilart.OhneSeil;
                    for (int s = 0; s < seile.Count; s++)
                    {
                        var (wer, erster) = seile[s]; if ((v.Stelle(wer, st, Technik.Schnell, uhr[s], ab) ?? v.Stelle(wer, st, Technik.Haken, uhr[s], ab)) is not { } b) return null;
                        uhr[s] = uhr[s].AddHours(b.Stunden); for (int i = 0; i < wer.Length; i++) { kraft[erster + i] += b.Energie[i]; wer[i].Koerper.Energie = Math.Max(1, wer[i].Koerper.Energie - b.Energie[i]); }
                        if (s == 0 || b.Droht.Schlimm > schlimm.Schlimm) (schlimm, seil) = (b.Droht, b.Wie.Seil); laengste = Math.Max(laengste, b.Stunden);
                    }
                    r.Add(new(st, ab, laengste, schlimm, seil));
                }
                return r;
            }
            if (Gehe(hinauf, false) is not { } hin) return null; double auf = hin.Sum(a => a.Stunden);
            if (Gehe(hinunter, true) is not { } her) return null;
            return new(auf, her.Sum(a => a.Stunden), hin, her, kraft);
        }
        finally { for (int i = 0; i < n; i++) { leute[i].Koerper.Energie = energie[i]; leute[i].Geher.LastKg = last[i]; } }
    }
}
