using System.Text.Json.Nodes;

namespace MountainMaster.Kern;

/// <summary>Was der Rechenkern über Lager und Vorräte hält (S3b).</summary>
public sealed partial class Spielkern
{
    private const string LagerImStand = "lager";
    private Lagerbuch? _lagerbuch;
    private Lagerregeln? _lagerregeln;
    private Datenbestand? _lagerregelnAus;

    public Lagerregeln Lagerregeln
    {
        get
        {
            var daten = Daten ?? throw new InvalidOperationException("Der Kern ist noch nicht gestartet");
            if (_lagerregeln is null || !ReferenceEquals(daten, _lagerregelnAus)) (_lagerregeln, _lagerregelnAus) = (new Lagerregeln(daten["lager"]), daten);
            return _lagerregeln;
        }
    }

    /// <summary>Alle Lager und Depots in der Welt der laufenden Tour. Gehört zu genau dieser Welt.</summary>
    public Lagerbuch Lagerbuch
    {
        get
        {
            var welt = Welt ?? throw new InvalidOperationException("Erst eine Welt bauen");
            if (_lagerbuch is null || !ReferenceEquals(_lagerbuchWelt, welt)) (_lagerbuch, _lagerbuchWelt) = (new Lagerbuch(welt, Lagerregeln, Unterwegs.Regeln.Fixseil.JeWoche[welt.Jahr.Jahr]) { Herunter = Unterwegs.TrifftLager }, welt);
            return _lagerbuch;
        }
    }
    private Welt.WeltAmBerg? _lagerbuchWelt;

    private Lagerplaner? _lagerplaner;
    private Datenbestand? _lagerplanerAus;
    /// <summary>Der Planer für Lager, Vorräte und Packliste (P98, P140, P176).</summary>
    public Lagerplaner Lagerplaner
    {
        get
        {
            var daten = Daten ?? throw new InvalidOperationException("Der Kern ist noch nicht gestartet");
            if (_lagerplaner is null || !ReferenceEquals(daten, _lagerplanerAus)) (_lagerplaner, _lagerplanerAus) = (new Lagerplaner(daten, Lagerregeln), daten);
            return _lagerplaner;
        }
    }

    private void SpeichereLager(JsonObject stand)
    {
        if (Welt is not null && _lagerbuch is not null && ReferenceEquals(_lagerbuchWelt, Welt) && _lagerbuch.GabEsWelche) stand[LagerImStand] = _lagerbuch.Speichern();
    }

    private void LadeLager(JsonObject stand)
    {
        _lagerbuch = null;
        if (Welt is null || stand[LagerImStand] is not JsonObject o) return;       // ältere Spielstände haben noch keine
        try { Lagerbuch.Laden(o); }
        catch (Exception e) when (e is NullReferenceException or InvalidOperationException or FormatException or ArgumentException) { _lagerbuch = null; throw new SpielstandException(e, "spielstand.kaputt", ("grund", e.Message)); }
    }
}
