using System.Text.Json;

namespace MountainMaster.Kern.Leiten;

/// <summary>Eine Runde zum Anpassen: bis in dieses Lager, so viele Nächte dort, dann so viele Tage unten.</summary>
/// <param name="Lager">Stelle unter den Lagern, ab 0.</param>
public readonly record struct Runde(int Lager, int Naechte, int UntenTage);

/// <param name="Tage">Alle Runden zusammen, samt der Nächte unterwegs und der Tage unten.</param>
/// <param name="KrankBeimGipfel">So krank wird er nach dieser Rechnung beim Gipfelgang höchstens, 0 bis 100.</param>
public sealed record Rundenplan(IReadOnlyList<Runde> Runden, double Tage, double KrankBeimGipfel, double Angepasst)
{
    public static readonly Rundenplan Keiner = new(Array.Empty<Runde>(), 0, 0, 0);
}

/// <summary>
/// Wer wie oft wie hoch steigt, um sich anzupassen (P173, Vorlage akklimatisieren_probe.py). Es zählt die Höhe und nicht die Nummer des Lagers. Gerechnet wird für jeden einzeln mit denselben Regeln wie später am Berg, immer ohne Flasche.
/// </summary>
public sealed class Akklimatisierungsplaner
{
    private readonly Koerperregeln _k; private readonly double _je, _erste, _hoechstens, _eineAb, _etappe, _kopfweh, _ernst, _gesund, _auslassen; private readonly int[] _naechte, _unten; private readonly int _zusatz;
    public double JeRunde => _je;
    public double Kopfweh => _kopfweh; public double Hoechstens => _hoechstens; public double GesundUnter => _gesund;

    public Akklimatisierungsplaner(JsonElement expedition, Koerperregeln koerper)
    {
        _k = koerper; var a = expedition.GetProperty("akklimatisieren"); double Z(string n) => a.GetProperty(n).GetDouble(); int[] L(string n) => a.GetProperty(n).EnumerateArray().Select(x => x.GetInt32()).ToArray();
        _je = Z("je_runde_m"); _erste = Z("erste_ueber_basislager_m"); _hoechstens = Z("hoechstens_m"); _eineAb = Z("eine_nacht_ab_m"); _etappe = Z("tagesziel_m"); _kopfweh = Z("kopfweh_ab"); _ernst = Z("ernst_ab"); _gesund = Z("gesund_unter"); _auslassen = Z("auslassen_unter"); _naechte = L("naechte"); _unten = L("unten_tage"); _zusatz = (int)Z("zusatzrunden_hoechstens");
    }

    /// <summary>Wo er unterwegs schläft: nur, wo der Tag endet. Stehen viele Lager, lässt er die dazwischen aus.</summary>
    public List<int> Unterwegs(double basis, IReadOnlyList<double> lager, int bis)
    {
        var o = new List<int>(); double c = basis; int hier = -1;
        while (lager[bis] - c > _etappe)
        {
            int k = -1; for (int i = hier + 1; i < bis; i++) if (lager[i] <= c + _etappe) k = i; if (k < 0) k = hier + 1; if (k >= bis) break;
            hier = k; c = lager[k]; o.Add(k);
        }
        return o;
    }

    /// <summary>Bis zu welchen Lagern die Runden gehen, bevor eine wiederholt wird: immer das höchste, das höchstens 900 m über der letzten Runde liegt, nie über 7.300 m und nie das letzte.</summary>
    public List<int> Ziele(double basis, IReadOnlyList<double> lager)
    {
        var z = new List<int>(); double letzt = basis; int frei = 0; while (frei < lager.Count - 1 && lager[frei] <= _hoechstens) frei++;
        for (int hier = -1; hier + 1 < frei;)
        {
            int k = hier + 1; for (int i = k; i < frei; i++) if (lager[i] <= letzt + (z.Count == 0 ? _erste : _je)) k = i;
            z.Add(k); letzt = lager[k]; hier = k;
        }
        return z;
    }
    public Runde Als(int lager, double hoehe, int nr) => new(lager, hoehe >= _eineAb ? 1 : _naechte[Math.Min(nr, _naechte.Length - 1)], _unten[Math.Min(nr, _unten.Length - 1)]);

    /// <summary>Der Plan für einen. Nach jeder Runde fragt sich der Planer, ob er beim Gipfelgang gesund bliebe. Reichen alle Runden nicht, wird die letzte wiederholt.</summary>
    /// <param name="vorsicht">Wie schlecht er die Höhe vielleicht verträgt: 1 heißt wie die meisten, 1,35 ist das größte Pech. Vorsichtige Leiter rechnen mit mehr.</param>
    /// <param name="angepasst">Wo er heute steht, null nach einem normalen Anmarsch.</param>
    public Rundenplan Plane(Kletterer wer, double basis, IReadOnlyList<double> lager, double vorsicht = 1.15, double? angepasst = null)
    {
        if (lager.Count == 0) return Rundenplan.Keiner;
        // Je höher seine Fähigkeit, desto weniger Glück und Pech gibt es (P64)
        double glueck = 1 + (vorsicht - 1) * Math.Clamp((10 - wer[Faehigkeit.Hoehe]) / 5.0, 0, 1);
        var k = new Koerper(wer, _k) { HoehenGlueck = glueck }; k.Anpassung = angepasst ?? _k.NachAnmarsch(k, basis);
        var ziele = Ziele(basis, lager); var runden = new List<Runde>(); double tage = 0; int extra = 0;
        while (true)
        {
            double krank = BeimGipfel(k, basis, lager); if (krank < _ernst || ziele.Count == 0 || extra > _zusatz) return new(runden, tage, krank, k.Anpassung);
            int nr = runden.Count, lg = ziele[Math.Min(nr, ziele.Count - 1)]; if (nr >= ziele.Count && ++extra > _zusatz) return new(runden, tage, krank, k.Anpassung);
            var r = Als(lg, lager[lg], nr); runden.Add(r);
            foreach (int u in Unterwegs(basis, lager, lg)) { Tag(k, lager[u]); tage++; }
            for (int i = 0; i < r.Naechte && k.Hoehenkrankheit < _kopfweh; i++) { Tag(k, lager[lg]); tage++; }
            for (int i = 0; i < r.UntenTage || k.Hoehenkrankheit >= _gesund && i < 14; i++) { Tag(k, basis); tage++; }
        }
    }
    private void Tag(Koerper k, double schlaf) => _k.TagNurHoehe(k, schlaf, schlaf, false);

    /// <summary>So krank würde er heute beim Gipfelgang: hinauf mit einer Nacht, wo der Tag endet, und zwei Nächten im letzten Lager.</summary>
    public double BeimGipfel(Koerper k, double basis, IReadOnlyList<double> lager)
    {
        var p = new Koerper(k.Wer, _k) { HoehenGlueck = k.HoehenGlueck, Anpassung = k.Anpassung, Hoehenkrankheit = k.Hoehenkrankheit, Obergrenze = k.Obergrenze }; double max = p.Hoehenkrankheit;
        foreach (int u in Unterwegs(basis, lager, lager.Count - 1)) { Tag(p, lager[u]); max = Math.Max(max, p.Hoehenkrankheit); }
        for (int i = 0; i < 2; i++) { Tag(p, lager[^1]); max = Math.Max(max, p.Hoehenkrankheit); }
        return max;
    }
}
