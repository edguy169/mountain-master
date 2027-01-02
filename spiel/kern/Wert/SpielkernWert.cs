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
                foreach (var b in _buchungen) if (b.Gegend == welt.Gelaende.Ordner) buch.Trage(b);
                buch.Gebucht = _buchungen.Add;
                (_tourwertung, _tourwertungWelt) = (new Tourwertung(Unterwegs, Wertregeln, buch, new Tourgefahr(Unterwegs, Wertregeln, Koerperregeln), linien, nr => Kartei.Finde(nr)?.Frau == true, id => Linienbuch.Finde(id)), welt);
            }
            return _tourwertung;
        }
    }

    // ---- Was in dieser Welt schon gelang (F24) ------------------------------------------------------------------------------------------------

    private readonly List<Buchung> _buchungen = new();
    private const string RekordeImStand = "rekorde";

    /// <summary>
    /// Nur einzelne Touren führen das Buch selbst. In der Karriere steht alles in der Weltgeschichte, Übungstouren zählen nicht.
    /// </summary>
    private bool FuehrtBuch(Leiten.Tourverlauf v) => Welt is { } w && w.Gelaende.Geschichte is null && !Werte.Uebungstour && v.Gegend == w.Gelaende.Ordner;

    /// <summary>
    /// Trägt ein, was auf dieser Tour gelang. Das geschieht erst, wenn sie abgelöst wird, sonst stünde im eigenen Bericht schon Wiederholung.
    /// </summary>
    internal void TrageTourEin(Leiten.Tourverlauf v)
    {
        if (v.Gipfel.Count == 0 || !FuehrtBuch(v)) return;
        TourwertungFuer(n => Kartei.Finde(n)?.Frau == true).Merke(v, _buchungen.Select(b => b.Schluessel).ToHashSet());
    }

    /// <summary>
    /// Bevor eine Tour bewertet wird, kommt ins Buch, was andere in dieser Welt früher geschafft haben. Dieselbe Regel wie für den Spieler.
    /// </summary>
    internal void TrageAndereEin(Leiten.Tourverlauf v)
    {
        if (!FuehrtBuch(v)) return;
        static double Um(Leiten.Gipfelgang g) => g.Tag.DayNumber * 24.0 + g.Uhr;
        double bis = v.Gipfel.Count > 0 ? v.Gipfel.Min(Um) : double.PositiveInfinity;
        var tag = v.Gipfel.Count > 0 ? v.Gipfel.Min(g => g.Tag) : DateOnly.MaxValue;
        var ich = v.Teilnehmer.Select(t => t.Kletterer).ToHashSet();
        foreach (var t in (IEnumerable<AndereTeams.Team>?)Gemeinschaft?.Teams ?? Array.Empty<AndereTeams.Team>())
        {
            if (t.Nr == 0) continue;
            if (t.Tour?.Verlauf is { Gipfel.Count: > 0 } w)
            {
                // Gemeinsam oben ist dieselbe Begehung, und wer später kam, ändert nichts
                if (!w.Gipfel.Any(x => v.Gipfel.Any(y => x.Ort == y.Ort && x.Tag == y.Tag && x.Uhr == y.Uhr)) && w.Gipfel.Min(Um) < bis) TrageTourEin(w);
            }
            else if (t.Expedition is { } x) TrageExpeditionEin(x, t.Route, tag, ich);
        }
        if (Expedition is { } meine && v.Ziellinie is { } ziel) TrageExpeditionEin(meine, ziel, tag, ich);
    }

    private void TrageExpeditionEin(Leiten.Expedition x, string route, DateOnly vor, IReadOnlySet<int> ohne)
    {
        if (x.Gipfel.Count == 0 || Gelaende!.Route(route) is not { } r) return;
        var erste = x.Gipfel.Where(g => g.Tag < vor && !g.Leute.Any(ohne.Contains)).Take(1).ToArray(); if (erste.Length == 0) return;
        var buch = Tourwertung.Buch; if (buch.GipfelZu(r.Ziel) is not { Count: > 0 } orte) return;
        var g = erste[0]; string schluessel = $"x|{route}|{g.Tag.DayNumber}"; if (_buchungen.Any(b => b.Schluessel == schluessel)) return;
        // ANNAHME: Eine fremde Expedition zählt mit dem niedrigsten Rang und nicht als frei
        buch.Trage(new Buchung(new[] { new Buchgipfel(orte[0], route, false, false, 0, Array.Empty<int>()) }, 1, 0, false, Array.Empty<string>(),
            Wertregeln.IstWinter(g.Tag, buch.Gipfel(orte[0]).Breite), false, g.Leute.Length, null, Gelaende.Ordner, schluessel));
    }

    private void SpeichereRekorde(System.Text.Json.Nodes.JsonObject stand)
    {
        if (_buchungen.Count == 0) return;
        stand[RekordeImStand] = new System.Text.Json.Nodes.JsonObject { ["liste"] = System.Text.Json.JsonSerializer.SerializeToNode(_buchungen) };
    }

    private void LadeRekorde(System.Text.Json.Nodes.JsonObject stand)
    {
        _buchungen.Clear(); _tourwertung = null;
        if (stand[RekordeImStand]?["liste"] is System.Text.Json.Nodes.JsonArray a) _buchungen.AddRange(a.Select(x => System.Text.Json.JsonSerializer.Deserialize<Buchung>(x)!));
    }

    /// <summary>Eine neue Welt fängt mit leerem Buch an.</summary>
    internal void VergissRekorde() { _buchungen.Clear(); _tourwertung = null; }

    /// <summary>Dieselbe Rechnung mit demselben Rekordbuch, aber für Leute, die nicht in der Kartei stehen (die Beispieltouren).</summary>
    public Tourwertung TourwertungFuer(Func<int, bool> istFrau) => new(Unterwegs, Wertregeln, Tourwertung.Buch, new Tourgefahr(Unterwegs, Wertregeln, Koerperregeln), Linienplaner.Regeln, istFrau, id => Linienbuch.Finde(id));
}
