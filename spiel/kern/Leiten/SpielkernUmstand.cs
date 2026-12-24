using MountainMaster.Kern.AndereTeams;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Linien;
using MountainMaster.Kern.Welt;
using Linie = MountainMaster.Kern.Linien.Linie;

namespace MountainMaster.Kern;

/// <summary>Was die Expedition über den Berg und die anderen dort wissen muss, damit sich jeder richtig entscheidet (P170, P285, P127).</summary>
public sealed partial class Spielkern
{
    /// <summary>Gibt es diese Linie schon, und was wäre am Gipfel das erste Mal?</summary>
    private (bool Neuland, bool Rekord) WasNeuWaere(Linie linie, bool flaschen, DateOnly gipfeltag)
    {
        var buch = Tourwertung.Buch; var g = Gelaende!; int ort = GipfelAuf(linie);
        bool route = linie.Route is { } r ? buch.AnRoute(r.Id).Begangen == 0 : Neuheit.NeueFelder(g, linie.Felder, x => Welt!.Jahr.Kennt(x.Nr)) >= Linienplaner.Regeln.NeuAb;
        if (ort < 0) return (route, route); var berg = buch.Gipfel(ort); var schon = buch.AmBerg(ort); bool erste = schon.Begangen == 0; return (route || erste, route || erste || !flaschen && berg.Hoehe >= 8000 && schon.OhneFlasche == 0 || schon.Winter == 0 && Wertregeln.IstWinter(gipfeltag, berg.Breite));
    }

    /// <summary>Der Gipfel, an dem die Linie endet, -1, wenn sie in der Wand aufhört.</summary>
    private int GipfelAuf(Linie linie) => Gelaende!.OrteAmFeld(linie.Ziel).FirstOrDefault(o => Gelaende.Orte[o].Art == "gipfel", -1);

    private Team? TeamVon(Expedition x) => Gemeinschaft?.Teams.FirstOrDefault(t => ReferenceEquals(t.Expedition, x));
    /// <summary>Alle anderen am Berg. Die Etappe des Spielers gehört zu seiner Expedition.</summary>
    private IEnumerable<Team> AndereAmBerg(Expedition x) => Gemeinschaft is not { } alle ? Array.Empty<Team>() : alle.Teams.Where(t => t.AmBerg && !ReferenceEquals(t.Expedition, x) && !(t.Art == Teamart.Spieler && ReferenceEquals(x, Expedition)));
    /// <summary>ANNAHME: Steht nirgends, was das eigene Team will, will es bei einem Rekord als Erstes hinauf und sonst nur hinauf.</summary>
    private IEnumerable<Team> RivalenVon(Expedition x)
    {
        if (_expeditionslinie is not { } linie) return Array.Empty<Team>(); var ich = TeamVon(x); string ziel = ich?.Ziel ?? linie.Route?.Ziel ?? (GipfelAuf(linie) is >= 0 and var ort && Tourwertung.Buch.Gipfel(ort) is var berg ? berg.Id.Length > 0 ? berg.Id : berg.Name : ""); var will = ich?.Will ?? (x.Rekord ? Zielart.AlsErster : Zielart.Hinauf);
        return AndereAmBerg(x).Where(t => t.Ziel == ziel && Konkurrenz.Konkurrenten(will, t.Will, x.Chef.M.Wer.Land == t.Sprecher().Wer.Land));
    }
    private static IEnumerable<int> Felder(Team t) => t.Expedition is { } e ? e.Da.Select(l => e.Lager[Math.Min(l.Wo, e.Letztes)].Feld).Distinct() : t.Tour!.Gruppen.Where(g => g.Stand is Gruppenstand.Unterwegs or Gruppenstand.BeiAnderen && g.Lebende.Any()).Select(g => g.Feld);
    private bool RivaleIstVorne(Expedition x) { double hoch = x.Lager[^1].Hoehe; return RivalenVon(x).Any(t => Felder(t).Any(f => Gelaende!.Z[f] >= hoch)); }
    /// <summary>ANNAHME: Gerechnet wird in ganzen Etappen, also zählt, wen man vom Lager unten oder oben sieht. In Rufweite zählt er auch bei Nebel.</summary>
    private bool SiehtJemandZu(Expedition x, int von)
    {
        if (Gemeinschaft is not { } alle || _expeditionskarte is not { } karte) return false; var g = Gelaende!; var w = Welt!; var hier = new[] { karte.Feld(Math.Min(von, karte.Lager.Length - 1)), karte.Feld(Math.Min(von + 1, karte.Lager.Length - 1)) };
        foreach (int f in AndereAmBerg(x).SelectMany(Felder)) foreach (int a in hier)
        {
            double dx = g.X[a] - g.X[f], dy = g.Y[a] - g.Y[f], dz = g.Z[a] - g.Z[f], weit = Math.Sqrt(dx * dx + dy * dy + dz * dz); if (weit <= alle.R.RufweiteM) return true;
            if (weit <= w.Regeln.SichtHoechstensM && w.Wetter.FreieSicht(w.Zone, g.Z[a], x.Heute, 12) && w.Sicht.Entfernung(w.Sicht.AugenAuf(a), f) >= 0) return true;
        }
        return false;
    }
}
