namespace MountainMaster.Kern.Bewegung;

/// <summary>Wofür sich eine Gruppe auf Seile aufteilt.</summary>
public enum Seilgelaende : byte { Fels, Gletscher, Firn }

/// <summary>Warum jemand nicht allein losdarf.</summary>
public enum Alleingrund : byte { Keiner, WegSuchen, Krank, SchlechteSicht, Spalten, WegUnbekannt }

/// <summary>Wer am Berg zusammen oder allein losgeht und wie sich eine Gruppe auf Seile aufteilt (P309, Vorlage nicht_allein.py).</summary>
public sealed class Seilschaften
{
    private readonly Bewegungsregeln _r;
    public Seilschaften(Bewegungsregeln regeln) { _r = regeln; }

    /// <summary>
    /// Darf er los, und wenn nicht, warum? Allein geht nur, wer gesund ist, bei Tag und guter Sicht, auf einem bekannten Weg ohne Spalten oder mit Fixseilen bis zum Ende.
    /// Der Spieler darf sich selbst trotzdem losschicken, dann warnt ihn seine Figur mit dem Grund. Für Touren, die allein geplant sind, gilt das alles nicht.
    /// </summary>
    public static (bool Darf, Alleingrund Grund) DarfLos(int leute, bool spalten = false, bool wegSuchen = false, bool bekannt = true, bool fixseile = false, bool tag = true, bool guteSicht = true, bool gesund = true, bool spielerSelbst = false, bool alleinGeplant = false)
    {
        if (leute >= 2 || alleinGeplant) return (true, Alleingrund.Keiner);
        var g = wegSuchen ? Alleingrund.WegSuchen : !gesund ? Alleingrund.Krank : !(tag && guteSicht) ? Alleingrund.SchlechteSicht : !fixseile && spalten ? Alleingrund.Spalten : !fixseile && !bekannt ? Alleingrund.WegUnbekannt : Alleingrund.Keiner;
        return (g == Alleingrund.Keiner || spielerSelbst, g);
    }

    /// <summary>
    /// So viele hängen je Seil. Gletscher 3 bis 6, Fels und steiles Eis zu zweit und bei ungerader Zahl einmal zu dritt. Auf Grat und Firn bleibt es, wie es ist, solange 2 bis 4 am Seil sind.
    /// </summary>
    public int[] Groessen(int leute, Seilgelaende wo, IReadOnlyList<int>? jetzt = null)
    {
        if (leute < 2) return leute > 0 ? new[] { leute } : Array.Empty<int>();
        if (wo == Seilgelaende.Firn && jetzt is { Count: > 0 } && jetzt.Sum() == leute && jetzt.All(x => x >= _r.SeilFirn.Von && x <= _r.SeilFirn.Bis)) return jetzt.ToArray();
        int k = Math.Max(1, leute / (wo == Seilgelaende.Gletscher ? _r.SeilGletscher.Von : 2));
        return Enumerable.Range(0, k).Select(i => leute / k + (i < leute % k ? 1 : 0)).ToArray();
    }

    /// <summary>
    /// Teilt die Leute ein. Jede Seilschaft bekommt einen, der die schwerste bekannte Stelle vorsteigen kann, danach gehen die zusammen, die sich mögen.
    /// Gibt null, wenn es für so viele Seilschaften nicht genug Vorsteiger gibt, dann muss man sich anders helfen.
    /// </summary>
    /// <param name="summe">Summe jedes Einzelnen an der schwersten bekannten Stelle. Vorsteigen kann, wer dort mindestens gleich gut ist.</param>
    /// <param name="naehe">Wie gern zwei miteinander gehen, 0 bis 100, ohne Angabe ist es allen gleich.</param>
    public List<List<T>>? Einteilen<T>(IReadOnlyList<T> leute, Seilgelaende wo, Func<T, double> summe, Func<T, T, double>? naehe = null, double vorsteigenAb = 0, IReadOnlyList<int>? jetzt = null)
    {
        var groessen = Groessen(leute.Count, wo, jetzt);
        var nachKoennen = leute.Select((p, i) => (P: p, I: i, S: summe(p))).OrderByDescending(x => x.S).ThenBy(x => x.I).ToList();
        if (groessen.Length == 0) return new();
        if (nachKoennen[groessen.Length - 1].S < vorsteigenAb) return null;
        var seile = groessen.Select((_, i) => new List<T> { nachKoennen[i].P }).ToList();
        var frei = nachKoennen.Skip(groessen.Length).OrderBy(x => x.I).Select(x => x.P).ToList();
        while (frei.Count > 0)
        {
            // Der größte Wunsch zuerst, bei Gleichstand das Seil, das noch am wenigsten hat
            var b = (Wert: double.NegativeInfinity, Seil: 0, Wer: 0);
            for (int s = 0; s < seile.Count; s++)
                if (seile[s].Count < groessen[s])
                    for (int i = 0; i < frei.Count; i++) { double w = (naehe is null ? 0 : seile[s].Average(o => (naehe(o, frei[i]) + naehe(frei[i], o)) / 2)) - seile[s].Count * 1e-6; if (w > b.Wert) b = (w, s, i); }
            seile[b.Seil].Add(frei[b.Wer]); frei.RemoveAt(b.Wer);
        }
        return seile;
    }

    /// <summary>
    /// Fixseile legen: Zwei gehen vorn, alle anderen tragen am fertigen Seil nach. Wievielmal so lang die beiden vorn durch die Last brauchen, null heißt, es passt nicht auf einmal.
    /// </summary>
    public double? LastBeimSeillegen(int leute, double meter, double kraft, double hoehe, double kgJeStueck)
    {
        double kann = _r.KannTragen(kraft, hoehe, Bewegungsregeln.Lastgelaende.Steil), vorn = Math.Max(0, meter / _r.Fixseil.StueckM * kgJeStueck - (leute - 2) * kann) / 2 / kann;
        return vorn > _r.LastHoechstens ? null : _r.LastZeit(vorn);
    }
}
