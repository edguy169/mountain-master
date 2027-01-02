using MountainMaster.Kern.Gefahren;
using MountainMaster.Kern.Welt;
using G_ = MountainMaster.Kern.Gefahren.Einschlag;

namespace MountainMaster.Kern.Bewegung;

/// <summary>Etwas ist am Berg heruntergekommen und hat Lager oder Fixseile getroffen.</summary>
/// <param name="Lager">Diese Lager sind ganz weg.</param>
/// <param name="Seile">So viele Stück Fixseil sind weg.</param>
public sealed record Bergereignis(DateOnly Tag, double Uhr, int Feld, Einschlag Was, IReadOnlyList<Lager> Lager, int Seile);

/// <summary>Eine Lawine, die jemand selbst ausgelöst hat.</summary>
/// <param name="Wer">Nummern der Seilschaft, die es war.</param>
public sealed record Losgetreten(IReadOnlyList<int> Wer, uint Hang, Lawinenstufe Stufe, int Feld, DateOnly Tag, double Uhr);

// Was Lawinen, Eis, Wechten und Steine am Berg selbst anrichten, ob jemand da ist oder nicht (P69, P118)
public sealed partial class Unterwegs
{
    /// <summary>Die Lager in dieser Gegend. Ohne Angabe gibt es keine. Der Rechenkern setzt es selbst.</summary>
    public Func<Lagerbuch?>? Lager { get; set; }

    /// <summary>
    /// Rechnet, was in dieser Zeit auf Lager und Fixseile herunterkommt, auch ohne Leute. Es zählen dieselben festen Würfe wie für die Leute dort. Gerechnet wird nur für Felder mit Lager oder Fixseil, nicht für die ganze Karte.
    /// In der Tagesschleife nach den Leuten aufrufen, für dieselbe Zeit. Aufgeteilt oder am Stück kommt dasselbe heraus.
    /// </summary>
    public IReadOnlyList<Bergereignis> AmBerg(DateOnly tag, double uhr, double stunden, bool mitLagern = true)
    {
        if (!(stunden >= 0) || double.IsInfinity(stunden)) throw new ArgumentOutOfRangeException(nameof(stunden), stunden, "So lange kann nichts herunterkommen");
        (tag, uhr) = Verhaeltnisse.Zeit(tag, uhr);
        var lager = mitLagern ? Lager?.Invoke() : null; var aus = new List<Bergereignis>(); var puffer = new List<(double Nach, Einschlag Was, int Wen)>(); var alle = new List<(double Nach, Einschlag Was, int Feld)>(); var seil = new[] { Gefahrenlage.Seil };
        foreach (int f in MitLager(lager).Concat(Fixseile.Felder).Distinct().OrderBy(f => f).ToArray())
        {
            puffer.Clear(); Gefahren.Einschlaege(f, tag, uhr, stunden, seil, puffer);
            foreach (var (nach, was, _) in puffer) if (was != G_.Blitz) alle.Add((nach, was, f));
        }
        foreach (var (nach, was, f) in alle.OrderBy(x => x.Nach).ThenBy(x => x.Feld))
        {
            // Was eine frühere Lawine schon mitgenommen hat, kann nicht noch einmal getroffen werden
            bool hierSeil = Fixseile.Felder.Contains(f), hierLager = MitLager(lager).Contains(f);
            if (!hierSeil && (!hierLager || was == G_.Stein)) continue;
            var (d, u) = Verhaeltnisse.Zeit(tag, uhr + nach);
            if (was == G_.Stein) { Fixseile.Steinschlag(f); aus.Add(new Bergereignis(d, u, f, was, Array.Empty<Lager>(), 1)); continue; }      // ein Stein reißt ein Seil ab, ein Lager steht danach noch
            var (weg, seile) = was == G_.Lawine ? LawineAb(Gefahren.Hang(f, d, u), f, d, u, lager) : Zerstoere(new[] { f }, d, u, lager);
            if (weg.Count > 0 || seile > 0) aus.Add(new Bergereignis(d, u, f, was, weg, seile));
        }
        return aus;
    }

    /// <summary>
    /// Was bis zu diesem Morgen auf die liegenden Seile heruntergekommen ist, jeder Tag genau einmal, auch wenn niemand mehr daran hängt (FIX-15 F22). Gibt die Zahl der verlorenen Stücke.
    /// Gerufen wird es beim Tageswechsel, also nach den Leuten. Wer beim Laden eines alten Spielstands nichts weiß, rechnet nur den letzten Tag.
    /// </summary>
    public int SeileBis(DateOnly morgen)
    {
        int heute = Wetter.TagNr(morgen); if (Fixseile.Anzahl == 0) return 0;
        int ab = Fixseile.Bis > 0 ? Math.Max(Fixseile.Bis, heute - 365) : heute - 1; if (ab >= heute) return 0;
        int vorher = Fixseile.Anzahl; for (int d = ab; d < heute && Fixseile.Anzahl > 0; d++) AmBerg(Wetter.Weltbeginn.AddDays(d), 0, 24, mitLagern: false);
        Fixseile.Bis = heute; return vorher - Fixseile.Anzahl;
    }

    /// <summary>Kommt an diesem Tag etwas herunter, das ein Lager mitnimmt? Steine treffen die Leute darin, das Lager steht danach noch.</summary>
    public bool TrifftLager(int feld, DateOnly tag)
    {
        var l = new List<(double Nach, Einschlag Was, int Wen)>(); Gefahren.Einschlaege(feld, tag, 0, 24, new[] { Gefahrenlage.Seil }, l);
        return l.Any(x => x.Was is G_.Lawine or G_.Serac or G_.WechteMittel or G_.WechteGross);
    }

    private Lawinenstufe _letzteStufe;
    private static IEnumerable<int> MitLager(Lagerbuch? buch) => buch is null ? Array.Empty<int>() : buch.Alle.Where(l => !l.Weg && !l.Leer).Select(l => l.Feld);

    /// <summary>Eine Lawine geht ab: Der Hang ist leer, und was in ihrer Bahn steht, ist weg.</summary>
    /// <param name="hang">0, wenn offen ist, woher sie kam. Dann trifft es nur das eine Feld.</param>
    private (IReadOnlyList<Lager> Lager, int Seile) LawineAb(uint hang, int f, DateOnly tag, double uhr, Lagerbuch? buch)
    {
        if (hang == 0) return Zerstoere(new[] { f }, tag, uhr, buch);
        var stufe = _letzteStufe = Gefahren.GehtAb(hang, tag, uhr);
        return Zerstoere(MitLager(buch).Concat(Fixseile.Felder).Distinct().Where(x => x != f && Gefahren.Haenge.Erfasst(hang, x, stufe)).Append(f).ToArray(), tag, uhr, buch);
    }

    private (IReadOnlyList<Lager> Lager, int Seile) Zerstoere(IReadOnlyList<int> felder, DateOnly tag, double uhr, Lagerbuch? buch)
    {
        (tag, _) = Verhaeltnisse.Zeit(tag, uhr); int vorher = Fixseile.Anzahl; Fixseile.Loesche(felder);
        return (buch?.Zerstoere(felder, tag) ?? (IReadOnlyList<Lager>)Array.Empty<Lager>(), vorher - Fixseile.Anzahl);
    }
}
