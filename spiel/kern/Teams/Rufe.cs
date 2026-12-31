using MountainMaster.Kern.Leiten;

namespace MountainMaster.Kern.AndereTeams;

public sealed partial class Gemeinschaft
{
    private readonly HashSet<int> _rufende = new();

    /// <summary>
    /// Ruft heute eine andere Gruppe um Hilfe, und bekommt die Expedition es mit (SPIELTEST-2, Punkt 8)? Mit Funk immer, sonst nur, wenn einer von ihnen in Hörweite der Stelle ist.
    /// Gerufen wird nach einem Unfall in einem Firmenteam, den jemand überlebt, und wenn in einer anderen Expedition einer oben nicht mehr weiterkann.
    /// </summary>
    internal (bool Ruf, bool Funk) Hilferuf(Expedition wir, DateOnly heute)
    {
        bool Nah(double hoehe) => wir.Da.Any(x => Math.Abs(wir.Lager[x.Wo].Hoehe - hoehe) <= R.RufweiteM);
        foreach (var f in Firmen) foreach (var u in f.Unfaelle) if (u.Tag >= heute.AddDays(-1) && !u.Tot && u.Lager < f.Hoehen.Length && (wir.Funk || Nah(f.Hoehen[u.Lager])) && _rufende.Add(-(f.Nr * 1000 + u.Kletterer % 1000))) return (true, wir.Funk);
        foreach (var t in Teams) if (t.Expedition is { } e && !ReferenceEquals(e, wir) && t.AmBerg) foreach (int nr in e.InNot()) { double h = e.Lager[e.Von(nr).Wo].Hoehe; bool funk = wir.Funk && e.Funk; if ((funk || Nah(h)) && _rufende.Add(nr)) return (true, funk); }
        return (false, false);
    }
}
