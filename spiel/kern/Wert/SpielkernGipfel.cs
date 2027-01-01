using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern;

public sealed partial class Spielkern
{
    private readonly Dictionary<(string, int), Gipfelstueck?> _obenauf = new(); private WeltAmBerg? _obenaufWelt;

    /// <summary>Wie es vom Ende dieses Wegs auf den Gipfel geht, null, wenn er weit darunter oder in der Wand endet. Auf einem Etappenblatt steht es bei der Route.</summary>
    public Gipfelstueck? ZumGipfel(Weg auf)
    {
        int ende = auf.Stellen[^1].FeldBis; string id = auf.Route?.Id ?? ""; if (id.Length > 0 && Blatt?.Obenauf.TryGetValue(id, out var fertig) == true) return fertig;
        if (!ReferenceEquals(_obenaufWelt, Welt)) { _obenauf.Clear(); _obenaufWelt = Welt; } if (_obenauf.TryGetValue((id, ende), out var x)) return x;
        return _obenauf[(id, ende)] = InDerWand(ende) ? null : auf.Route is { } r ? Tourwertung.Buch.GipfelZu(r.Ziel) is { Count: > 0 } ziele ? Gipfelstueck.Von(Gelaende!, ende, ziele, Math.Max(r.WertFels, r.WertEis)) : Gipfelstueck.Hier(Gelaende!, ende) is >= 0 and var o ? new(o, Array.Empty<int>()) : null
            : Gipfelstueck.Von(Gelaende!, ende, Array.Empty<int>(), auf.Stellen.Max(s => s.Wert));
    }
    /// <summary>Dasselbe für eine mögliche neue Linie, die zu einem bestimmten Berg gehört.</summary>
    internal Gipfelstueck? ZumGipfelNach(string ziel, int[] felder)
    {
        int ende = felder[^1]; if (InDerWand(ende)) return null; var g = Gelaende!; return Gipfelstueck.Von(g, ende, Tourwertung.Buch.GipfelZu(ziel), felder.Max(f => Math.Max(g.Fels[f], g.Eis[f])));
    }

    /// <summary>Der ganze Weg hinauf: Endet die Route oder die Linie knapp neben dem Gipfel, gehört das letzte Stück dazu, für den Spieler und alle anderen (FIX-13).</summary>
    public Weg BisOben(Weg auf) => auf.Dazu.Length > 0 || ZumGipfel(auf) is not { Felder.Length: > 1 } s ? auf : auf.Und(s.Felder);
    /// <summary>Der Gipfel, auf dem dieser Weg hinauf endet, sonst -1.</summary>
    public int GipfelVon(Weg auf) => auf.Dazu.Length > 0 ? Gipfelstueck.Hier(Gelaende!, auf.Stellen[^1].FeldBis) : ZumGipfel(auf)?.Ort ?? -1;
    /// <summary>Der Gipfel, auf den man über diese Linie kommt, mit dem letzten Stück, sonst -1.</summary>
    internal int ObenVon(Linien.Linie linie) => ZumGipfel(linie.Weg(Gelaende!, Unterwegs.Regeln, false, Welt!.Jahr.Steht))?.Ort ?? -1;
    /// <summary>Derselbe Weg wieder hinunter. Das Stück vom Gipfel bis zum Ende der Route kommt davor.</summary>
    private Weg EigenHinunter(Weg auf, Func<Weg> route) => auf.Dazu.Length > 0 ? route().Und(auf.Dazu.Reverse().ToArray(), true) : route();
}
