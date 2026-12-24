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

    /// <summary>
    /// Kurze Routen für jemanden, den nicht der Spieler führt: Sie enden in dieser Wand, und er seilt ab (P136, P340). Dieselbe Suche wie beim Spieler, mit seiner Karte und seinem Können. Bekannte kurze Routen, die er sich zutraut, sind immer dabei,
    /// neue sucht er sich nur, wenn ihm die ganze Wand zu schwer ist oder er nur einen Tag hat. Mit <see cref="Linien.Linie.Weg"/> geht es los, das Abseilen am Ende macht die Tour von selbst. Leer heißt, für ihn gibt es dort keine.
    /// </summary>
    /// <param name="wand">Die Wand, etwa aus <see cref="Linienplaner.WandVon"/>.</param>
    /// <param name="start">Wo sie losgehen, ohne Angabe am Fuß der Wand.</param>
    /// <param name="haken">Wollen sie Haken zum Hochziehen nehmen, wenn sie Trittleitern dabeihaben?</param>
    public IReadOnlyList<Vorschlag> KurzeRoutenFuer(Entscheiden.Mitglied wer, int wand, bool nurEinTag = false, int start = -1, bool haken = true, int wieviele = 3, int tag = 0)
    {
        if (wer.Karte is not { } karte) throw new ArgumentException("Er braucht eine eigene Karte", nameof(wer));
        var kopf = Plankopf.Von(wer.Wer, Eigenschaften, haken && wer.Geher.Ausstattung.Hat(Bewegung.Teil.Trittleitern));
        return Linienplaner.KurzeFuerAndere(karte, kopf, wand, start >= 0 ? new[] { start } : Linienplaner.Rand(wand).Unten, wer.Nummer, wieviele, tag, nurEinTag);
    }

    private void SpeichereLinien(JsonObject stand)
    {
        if (Welt is not null && _linienbuch is { Leer: false } && ReferenceEquals(_linienbuchWelt, Welt)) stand[LinienImStand] = _linienbuch.Speichern();
    }

    private void LadeLinien(JsonObject stand)
    {
        _linienbuch = null; _linienplaner = null;
        if (Welt is null || stand[LinienImStand] is not JsonObject o) return;       // ältere Spielstände haben noch keine
        Gelaende!.Pendeln = Unterwegs.Regeln.Pendeln; try { Linienbuch.Laden(o); }
        catch (Exception e) when (e is NullReferenceException or InvalidOperationException or FormatException or ArgumentException or InvalidDataException or IndexOutOfRangeException)
        { _linienbuch = null; throw new SpielstandException(e, "spielstand.kaputt", ("grund", e.Message)); }
    }
}
