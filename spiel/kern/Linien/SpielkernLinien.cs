using System.Text.Json.Nodes;
using MountainMaster.Kern.Linien;

namespace MountainMaster.Kern;

/// <summary>Was der Rechenkern über Linien hält (S4.3).</summary>
public sealed partial class Spielkern
{
    private const string LinienImStand = "linien";
    private Linienbuch? _linienbuch;
    private Welt.WeltAmBerg? _linienbuchWelt;

    /// <summary>Alle Linien der laufenden Tour. Gehört zu genau dieser Welt.</summary>
    public Linienbuch Linienbuch
    {
        get
        {
            var welt = Welt ?? throw new InvalidOperationException("Erst eine Welt bauen");
            if (_linienbuch is null || !ReferenceEquals(_linienbuchWelt, welt)) (_linienbuch, _linienbuchWelt) = (new Linienbuch(welt.Gelaende), welt);
            return _linienbuch;
        }
    }

    private Linienplaner? _linienplaner;
    private Welt.WeltAmBerg? _linienplanerWelt;

    /// <summary>Linien zeichnen, vorschlagen lassen, Stellen und Umwege zeigen, erkunden (S4.3). Wird beim ersten Zugriff gebaut und gehört zu genau dieser Welt.</summary>
    public Linienplaner Linienplaner
    {
        get
        {
            var welt = Welt ?? throw new InvalidOperationException("Erst eine Welt bauen");
            if (_linienplaner is null || !ReferenceEquals(_linienplanerWelt, welt))
                (_linienplaner, _linienplanerWelt) = (new Linienplaner(welt, Unterwegs.Regeln, new Linienregeln(Daten!["linien"]), Linienbuch, f => Unterwegs.Rechnung.Steckt(f, true).Anteil), welt);
            return _linienplaner;
        }
    }

    private void SpeichereLinien(JsonObject stand)
    {
        if (Welt is not null && _linienbuch is { Leer: false } && ReferenceEquals(_linienbuchWelt, Welt)) stand[LinienImStand] = _linienbuch.Speichern();
    }

    private void LadeLinien(JsonObject stand)
    {
        _linienbuch = null; _linienplaner = null;
        if (Welt is null || stand[LinienImStand] is not JsonObject o) return;       // ältere Spielstände haben noch keine
        try { Linienbuch.Laden(o); }
        catch (Exception e) when (e is NullReferenceException or InvalidOperationException or FormatException or ArgumentException or InvalidDataException or IndexOutOfRangeException)
        { _linienbuch = null; throw new SpielstandException(e, "spielstand.kaputt", ("grund", e.Message)); }
    }
}
