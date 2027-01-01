using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Entscheiden;

/// <summary>Das gefährlichste Stück einer Route, so wie es sich jemand zuhause beim Planen vorstellt.</summary>
/// <param name="Gefahr">0 bis 100, nach P170.</param>
/// <param name="Sturz">Chance, dort durch einen eigenen Fehler schwer verletzt zu werden oder zu sterben.</param>
/// <param name="Draussen">Dasselbe für alles, was von außen kommt.</param>
/// <param name="Stunden">Dauer der ganzen Route samt Abstieg.</param>
/// <param name="Geht">Falsch, wenn sie über eine Stelle gar nicht hinüberkommen.</param>
public readonly record struct Planblick(double Gefahr, double Sturz, double Draussen, double? Summe, double Stunden, bool Geht);

/// <summary>
/// Zuhause beim Planen zählt das gefährlichste Stück der ganzen Route, gerechnet bei gutem Wetter und ausgeruht (P170). Damit sucht sich auch das gewürfelte Team seine Stufe (P334).
/// </summary>
public sealed class Routenpruefung
{
    private readonly Vorausschau _v; private readonly Entscheidung _e;
    public Routenpruefung(Vorausschau v, Entscheidung e) { _v = v; _e = e; }

    /// <summary>Das gefährlichste Stück hinauf und, wenn ein Abstieg angegeben ist, hinunter.</summary>
    /// <param name="haken">Dürfen sie sich an Haken hochziehen?</param>
    /// <param name="nurSelbst">Nur eigene Fehler zählen, nicht was von außen kommt.</param>
    /// <param name="hoechstens">Ist ein Stück gefährlicher, ist die Antwort klar, und der Rest wird nicht mehr gerechnet.</param>
    public Planblick Schwerstes(IReadOnlyList<Mitglied> leute, Weg auf, Weg? ab, DateTime wann, bool haken, bool nurSelbst = false, bool zelt = false, double hoechstens = double.PositiveInfinity)
    {
        double hoch = 0; foreach (var s in auf.Stellen) hoch = Math.Max(hoch, auf.Gelaende.Z[s.FeldBis]);
        var t = _v.GuteZeit(wann, hoch).Date.AddHours(6); var b = new Planblick(0, 0, 0, null, 0, true); double stunden = 0; bool geht = true; var ps = leute.Select(l => l.Jetzt(t)).ToArray();
        Planblick? Werte(Stueckblick? q)
        {
            if (q is null) return null;
            double g = 0; double? su = null;
            for (int k = 0; k < leute.Count; k++)
            {
                g = Math.Max(g, _e.Gefahr(ps[k], new Moeglichkeit(Was.Weiter) { Chance = nurSelbst ? q.Sturz : q.Schlimm[k], Summe = q.Summe[k] }));
                if (q.Summe[k] is double y && !(su <= y)) su = y;
            }
            return new Planblick(g, q.Sturz, q.Draussen, su, q.Stunden, true);
        }
        void Pruefe(Weg w, bool runter)
        {
            for (int i = 0; i < w.Stellen.Count;)
            {
                var x = _v.Stueck(leute, w, i, Technik.Ueblich, t, runter, zelt); var h = haken && !runter ? _v.Stueck(leute, w, i, Technik.Haken, t, false, zelt) : null;
                var a = Werte(x); int bis = x?.Bis ?? i + 1;
                if (Werte(h) is { } c && (a is null || c.Gefahr < a.Value.Gefahr)) (a, bis) = (c, h!.Bis);
                if (a is { } y) { stunden += y.Stunden; if (y.Gefahr > b.Gefahr) b = y; } else { geht = false; stunden += w.Stellen[i].Minuten / 60; }
                if (b.Gefahr > hoechstens || !geht && hoechstens < 100) return;
                i = Math.Max(i + 1, bis);
            }
        }
        Pruefe(auf, false); if (ab is not null) Pruefe(ab, true);
        return b with { Stunden = stunden, Geht = geht, Gefahr = geht ? b.Gefahr : 100 };
    }
}
