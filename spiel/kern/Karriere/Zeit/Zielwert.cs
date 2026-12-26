using MountainMaster.Kern.Entscheiden;

namespace MountainMaster.Kern.Karriere.Zeit;

/// <summary>
/// Wie wichtig jemandem diese Tour ist, nah und fern gleich (FIX-9, Frage 1 aus BERICHT_EICHEN). Was er sich vorgenommen hat, ist am Berg ein großes Projekt, sein Lebenstraum ist sein Lebenstraum. Danach richtet sich, was er wagt und wann er umkehrt.
/// </summary>
public static class Zielwert
{
    /// <summary>Ein Vorsatz ohne Route meint den Berg, dann zählt dort jede Route. Steht eine dabei, zählt nur sie.</summary>
    private static bool Passt(Vorsatz v, string ziel, string route) => v.Berg.Length > 0 && v.Berg == ziel && (v.Route.Length == 0 || v.Route == route);

    public static Zielgewicht Von(Karrierewelt k, int wer, string ziel, string route) => k.Planung.Lebenstraum(wer) is { } t && Passt(t, ziel, route) ? Zielgewicht.Traum : k.Planung.Ziele(wer).Any(z => Passt(z, ziel, route)) ? Zielgewicht.Gross : Zielgewicht.Normal;

    /// <summary>Für alle, die zusammen gehen. ANNAHME: Hat es sich einer von ihnen vorgenommen, ist es für die ganze Gruppe ein großes Projekt, ein Lebenstraum bleibt es nur für den, der ihn hat.</summary>
    public static Zielgewicht[] Fuer(Karrierewelt k, IReadOnlyList<int> leute, string ziel, string route)
    {
        var w = leute.Select(x => Von(k, x, ziel, route)).ToArray(); if (w.Max() >= Zielgewicht.Gross) for (int i = 0; i < w.Length; i++) if (w[i] < Zielgewicht.Gross) w[i] = Zielgewicht.Gross; return w;
    }
}
