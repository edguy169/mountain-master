using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Wert;

namespace MountainMaster.Kern;

/// <summary>Was der Rechenkern über den Wert einer Tour weiß (S4.5).</summary>
public sealed partial class Spielkern
{
    private Wertregeln? _wertregeln; private Datenbestand? _wertregelnAus;
    private Tourwertung? _tourwertung; private Welt.WeltAmBerg? _tourwertungWelt;

    public Wertregeln Wertregeln
    {
        get
        {
            var daten = Daten ?? throw new InvalidOperationException("Der Kern ist noch nicht gestartet");
            if (_wertregeln is null || !ReferenceEquals(daten, _wertregelnAus)) (_wertregeln, _wertregelnAus) = (new Wertregeln(daten), daten);
            return _wertregeln;
        }
    }

    /// <summary>
    /// Rechnet aus dem Tourverlauf Stufe, Art, Rekorde, Ansehen und Ruhm. Wird beim ersten Zugriff gebaut und gehört zu genau dieser Welt. Was vor der Tour schon gemacht war,
    /// ergibt sich aus Karte und Jahr, im Spielstand steht davon nichts.
    /// </summary>
    public Tourwertung Tourwertung
    {
        get
        {
            var welt = Welt ?? throw new InvalidOperationException("Erst eine Welt bauen");
            if (_tourwertung is null || !ReferenceEquals(_tourwertungWelt, welt))
            {
                var linien = Linienplaner.Regeln;
                var buch = new Rekordbuch(welt, Wertregeln, new Steckregeln(Daten!["haken"], Daten["wie_viel_los"]), linien);
                (_tourwertung, _tourwertungWelt) = (new Tourwertung(Unterwegs, Wertregeln, buch, new Tourgefahr(Unterwegs, Wertregeln, Koerperregeln), linien, nr => Kartei[nr].Frau, id => Linienbuch.Finde(id)), welt);
            }
            return _tourwertung;
        }
    }

    /// <summary>Dieselbe Rechnung mit demselben Rekordbuch, aber für Leute, die nicht in der Kartei stehen (die Beispieltouren).</summary>
    public Tourwertung TourwertungFuer(Func<int, bool> istFrau) => new(Unterwegs, Wertregeln, Tourwertung.Buch, new Tourgefahr(Unterwegs, Wertregeln, Koerperregeln), Linienplaner.Regeln, istFrau, id => Linienbuch.Finde(id));
}
