using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Karriere.Fern;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern;

/// <summary>Ein kleiner Rechenkern, der statt einer Karte ein Etappenblatt hat (WM-E). Alle Regeln sind dieselben, nur Seiten, Texte und Dateien braucht er nicht.</summary>
public sealed partial class Spielkern
{
    /// <summary>Das Blatt, auf dem dieser Kern rechnet, null beim Kern des Spiels.</summary>
    internal Etappenblatt? Blatt { get; private init; }

    private Spielkern(Spielkern haupt, Etappenblatt blatt, int jahr, long saat)
    {
        Wurzel = haupt.Wurzel; _texteOrdner = haupt._texteOrdner; Wuerfel = haupt.Wuerfel; Formate = haupt.Formate; Texte = haupt.Texte; Einstellungen = haupt.Einstellungen; Blatt = blatt;
        Daten = haupt.Daten ?? throw new InvalidOperationException("Der Kern ist noch nicht gestartet"); Gelaende = blatt.Gelaende;
        // Die Regeln sind einmal gebaut und gehören allen
        (_koerperregeln, _koerperregelnAus) = (haupt.Koerperregeln, Daten); (_lagerregeln, _lagerregelnAus) = (haupt.Lagerregeln, Daten); (_lagerplaner, _lagerplanerAus) = (haupt.Lagerplaner, Daten);
        (_entscheidung, _gemuetsregeln, _leiterregeln, _entscheidungAus) = (haupt.Entscheidung, haupt.Gemuetsregeln, haupt.Leiterregeln, Daten); (_notfallregeln, _notfallAus) = (haupt.Notfallregeln, Daten);
        haupt.LadeLeitregeln(); (_umplanen, _erzaehlregeln, _basislager, _expeditionsplaner, _glaube, _leitenAus) = (haupt._umplanen, haupt._erzaehlregeln, haupt._basislager, haupt._expeditionsplaner, haupt._glaube, Daten); (_teamregeln, _teamregelnAus) = (haupt.Teamregeln, Daten);
        (_anlage, _anlageAus) = (haupt.Anlage, Daten);
        BaueWelt(jahr, saat); Fernblick = new Fernblick(Vorausschau, Entscheidung.R.KleinsteChance); Vorausschau.Schnell = Fernblick;
    }
    /// <summary>Die schnelle Vorausschau, nur in einem Kern für ein Blatt.</summary>
    public Fernblick? Fernblick { get; }

    /// <summary>Der Rechenkern für ein Blatt in diesem Jahr. Die Saat ist die der Welt, also hat er dasselbe Wetter wie der Spieler, wenn er dorthin fährt.</summary>
    internal Spielkern FuerBlatt(Etappenblatt blatt, int jahr, long saat) => new(this, blatt, jahr, saat);
    internal void SetzeWuerfel(Zufall w) => Wuerfel = w;

    private readonly Dictionary<string, (Weg Auf, Weg Ab)> _wege = new(StringComparer.Ordinal); private WeltAmBerg? _wegeWelt;
    /// <summary>Hinauf und hinunter zu einer Route, einmal eingeteilt.</summary>
    internal (Weg Auf, Weg Ab) Wege(Route r)
    {
        if (!ReferenceEquals(_wegeWelt, Welt)) { _wege.Clear(); _wegeWelt = Welt; }
        if (_wege.Count > 40) _wege.Clear(); return _wege.TryGetValue(r.Id, out var w) ? w : _wege[r.Id] = (Weg.Auf(Gelaende!, r, Unterwegs.Regeln, false, Welt!.Jahr.Steht), Abstieg(r));
    }

    /// <summary>
    /// Eine Tour, wie sie jedes andere Team macht (S4.6): gepackt nach der Packliste, hinunter auf dem leichtesten Weg. Auf der Karte und auf dem Blatt beginnt sie genau gleich, deshalb lässt sich beides vergleichen.
    /// </summary>
    internal Bergtour BeginneFern(IReadOnlyList<Kletterer> leute, Route r, DateOnly tag, Zielgewicht ziel, Zufall wurf, bool frei = false, bool kennt = true)
    {
        Wuerfel = wurf; foreach (var k in leute) Kartei.Leihe(k); var nr = leute.Select(k => k.Nummer).ToArray(); foreach (int i in nr) { _koerper.Remove(i); Welt!.Vergiss(i); } var (auf, ab) = Wege(r); var g = Gruppe(nr, auf, ab, tag, ziel, frei, kennt);
        int gipfel = Gelaende!.OrteAmFeld(auf.Stellen[^1].FeldBis).FirstOrDefault(o => Gelaende.Orte[o].Art == "gipfel", -1);
        var t = new Bergtour(Vorausschau, Entscheidung, Gemuetsregeln, Leiterregeln, new Tourverlauf { Gegend = Gelaende.Ordner, Beginn = tag, BeginnUhr = g.Beginn.TimeOfDay.TotalHours, Ausgangspunkt = auf.Stellen[0].FeldVon, FreiGeplant = frei, Zielgipfel = gipfel < 0 ? null : gipfel, Ziellinie = r.Id }, Wuerfel)
        { InDerWand = InDerWand, Eintragen = TrageLinieEin, Nutzt = NutzeAb, NutztFern = Blatt is null ? null : Abnutzung, NutztNachts = NutzeNachts, Rettung = Teamdienst(), SteinVon = SteinVon, Umweg = Umweg, AndereWegeHinunter = AndereWegeHinunter };
        t.Beginne(g); return t;
    }
    /// <summary>Die Tour ist vorbei, ihre Leute sind hier nicht mehr zu Gast.</summary>
    internal void BeendeFern(IReadOnlyList<Kletterer> leute) { foreach (var k in leute) { Kartei.Zurueck(k.Nummer); _koerper.Remove(k.Nummer); Welt?.Vergiss(k.Nummer); } Fernblick?.Vergiss(); Fernblick?.Raeume(); }
}
