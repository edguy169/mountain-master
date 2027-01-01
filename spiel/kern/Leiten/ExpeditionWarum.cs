using MountainMaster.Kern.Entscheiden;

namespace MountainMaster.Kern.Leiten;

/// <summary>Warum einer gerade nicht mit zum Gipfel kommt.</summary>
public enum Keinergrund : byte { WarOben, Krank, WillNichtMehr, Auftrag, Trauert, OhneFlasche, ZuSchwach, ZuSchwer, NichtFit, Vertrauen, ZuGefaehrlich, NichtAngepasst, Muede }

// Was sonst nur der Leiter weiß, damit es der Spieler lesen kann (RED Prototyp 15, 17 und 18)
public sealed partial class Expedition
{
    /// <summary>So viele Tage sieht sich der Leiter einen zu gefährlichen Weg an, dann ist Schluss (P171).</summary>
    public const int GefahrTage = 14;
    /// <summary>So viele Tage wartet er noch, bevor er wegen der Gefahr aufgibt. Null, solange der Weg geht.</summary>
    public int? NochBisSchluss => _ungefaehrlich > 0 && !Endet ? Math.Max(1, GefahrTage - _ungefaehrlich) : null;
    /// <summary>Warum sie abziehen, solange noch nicht alle unten sind.</summary>
    public Expeditionsstand? Endgrund => _ende;

    /// <summary>Warum dieser hier nicht mitgeht, null wenn er heute könnte. Genannt wird, was am schwersten wiegt, mit denselben Fragen wie beim Gipfelteam.</summary>
    public Keinergrund? WarumNicht(int wer)
    {
        var x = Von(wer); if (x.WarOben) return Keinergrund.WarOben; if (ZuKrankFuerOben(wer)) return Keinergrund.Krank; if (x.HatGenug || x.BleibtUnten) return Keinergrund.WillNichtMehr;
        if (!DarfHinauf(x)) return Keinergrund.Auftrag; if (!HaeltFuerMoeglich(x)) return Keinergrund.OhneFlasche; var a = Als(x, Berg.Etappe(Letztes, Heute, MitFlasche(x))); if (a.ZuSchwer > P.Gipfel.HoechstensZuSchwer) return Keinergrund.ZuSchwer;
        if (!KannSoHoch(x)) return Keinergrund.ZuSchwach; if (!P.Gipfel.KommtInFrage(a) || x.M.Koerper.Hoehenkrankheit >= P.Hoehe.Kopfweh) return Keinergrund.NichtFit; if (x != Chef && L.MachtNochMit(Jetzt(x), Jetzt(Chef)) != Mitmachen.MachtMit) return Keinergrund.Vertrauen;
        if (x.TrauertBis > TagNr) return Keinergrund.Trauert; if (!x.M.Spieler && !TrautSich(x, 0, Letztes + 1)) return Keinergrund.ZuGefaehrlich; return BrauchtRunde(x) ? Keinergrund.NichtAngepasst : RuhtNachVersuch(x) || x.M.Koerper.Energie < 60 ? Keinergrund.Muede : null;
    }
    /// <summary>Alle, die zum Gipfel wollten und gerade nicht gehen, nach dem Grund, die meisten zuerst. Die Hochträger zählen nicht.</summary>
    public IReadOnlyList<(Keinergrund Warum, int[] Wer)> WarumKeiner(IEnumerable<int>? wer = null) => (wer ?? Da.Where(x => !x.Hochtraeger && x.Nummer != Leiter).Select(x => x.Nummer)).Select(n => (n, g: WarumNicht(n))).Where(p => p.g is not null).GroupBy(p => p.g!.Value, p => p.n).OrderByDescending(g => g.Count()).ThenBy(g => g.Key).Select(g => (g.Key, g.ToArray())).ToArray();
}
