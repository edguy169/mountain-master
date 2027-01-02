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

    /// <summary>
    /// Gilt es in diesem Jahr als unmöglich, auf dieser Linie so hinaufzugehen (P195, P242)? Was hier am Berg schon jemand geschafft hat, zählt mit, auch wenn es früher war als in echt.
    /// ANNAHME: Was anderswo auf der Welt früher als in echt geschafft wird, erfährt die Szene erst mit der Karriere, bis dahin gelten dort die echten Jahre.
    /// </summary>
    private bool GiltAlsUnmoeglich(Linie linie, DateOnly tag, bool ohneFlasche, bool alpinstil, bool frei)
    {
        double hoch = Gelaende!.Z[linie.Ziel]; int jahr = tag.Year; var x = Glaube; bool Ueber(Unmoegliches was, Func<Wert.Bisher, bool> schon) => x.GiltAlsUnmoeglich(was, jahr, hoch) && x.GiltAlsUnmoeglich(was, jahr, hoch, Hoechstes(schon));
        if (ohneFlasche && Ueber(Unmoegliches.OhneFlasche, b => b.OhneFlasche > 0) || alpinstil && Ueber(Unmoegliches.Alpinstil, b => b.HoechsterRang > (int)Expeditionsart.Alpinstil)) return true;
        if (hoch >= Glaube.Achttausender && Wertregeln.IstWinter(tag, Welt!.Wetter.Zone(Welt.Zone).Breite) && Ueber(Unmoegliches.AchttausenderImWinter, b => b.Winter > 0)) return true; if (!frei) return false;
        double schwer = linie.Weg(Gelaende, Unterwegs.Regeln, false, Welt!.Jahr.Steht).Stellen.Where(s => s.Klettern && Gelaende.Fels[s.FeldVon] >= Gelaende.Eis[s.FeldVon]).Select(s => (double)s.Wert).DefaultIfEmpty(0).Max(); if (!x.GiltAlsUnmoeglich(Unmoegliches.Frei, jahr, schwer)) return false;
        var buch = Tourwertung.Buch; return x.GiltAlsUnmoeglich(Unmoegliches.Frei, jahr, schwer, Gelaende.Routen.Where(r => r.WertFels >= schwer - 1 && buch.AnRoute(r.Id).Frei > 0).Select(r => (double)r.WertFels).DefaultIfEmpty(0).Max());
    }
    /// <summary>Der höchste Gipfel dieser Gegend, auf dem das schon jemand geschafft hat.</summary>
    private double Hoechstes(Func<Wert.Bisher, bool> schon) { var g = Gelaende!; var buch = Tourwertung.Buch; double h = 0; for (int o = 0; o < g.Orte.Count; o++) if (g.Orte[o].Art == "gipfel" && buch.Gipfel(o) is { Hoehe: >= 7000 } b && b.Hoehe > h && schon(buch.AmBerg(o))) h = b.Hoehe; return h; }

    /// <summary>Der Gipfel, an dem die Linie endet, -1, wenn sie in der Wand aufhört.</summary>
    private int GipfelAuf(Linie linie) => ObenVon(linie);

    /// <summary>Rivalen, Zuschauer und der Block im Kopf, für die Expedition des Spielers und für jedes andere Team mit Lagern.</summary>
    private Expedition MitUmstaenden(Expedition x)
    {
        x.GiltAlsUnmoeglich = (e, ohne) => LinieVon(e) is { } l && GiltAlsUnmoeglich(l, e.Heute, ohne, e.Plan.Lager.Count == 0 && e.Leute.All(t => !t.Hochtraeger), false); x.KannOhne = (t, oben) => Flaschenwahl.KannOhne(t.M.Wer[Faehigkeit.Hoehe], t.M.Wer[Faehigkeit.Ausdauer], oben); x.GlaubeVertrauenAb = Glaube.VertrauenAb; x.RivaleDa = e => RivalenVon(e).Any(); x.RivaleVorne = RivaleIstVorne; x.ZuschauerBei = SiehtJemandZu; x.Umplanen = Umplanen; if (!_nurProbe) x.DoppelterLohn = DoppelterLohn; return x;
    }
    /// <summary>Einen Tag lang das Doppelte. Er zahlt es selbst, wenn es ihm das Ziel wert ist, sonst bleiben sie unten (K C12).</summary>
    private bool DoppelterLohn(Expedition x, IReadOnlyList<Kletterer> traeger, bool zahlen)
    {
        if (Karrierewelt is not { } k || !k.Bestand.Lebt(x.Leiter)) return true; double mehr = traeger.Sum(t => Hochtraegerregeln.AmTag(t.Hochtraeger ?? Hochtraegerstufe.Solide)); if (!zahlen) return Krisenregeln.GeldKnapp(mehr, k.Geld.Konto(x.Leiter), x.Chef.M.Ziel, 0, 0, 0).Was == Geldweg.ZahltSelbst;
        int m = (int)Math.Ceiling(mehr); k.Geld.Muss(x.Leiter, m, Karriere.Zahlgrund.Traeger); if (x.Leiter == k.Spieler) k.Beziehungen.Notiere(0, TextRef.Von("karriere_expeditionen.hochtraeger_mehr", ("m", m))); return true;
    }
    private Linie? LinieVon(Expedition x) => TeamVon(x) is { Linie: { } l } && !ReferenceEquals(x, Expedition) ? l : _expeditionslinie;
    private Expeditionskarte? KarteVon(Expedition x) => TeamVon(x) is { Karte: { } k } && !ReferenceEquals(x, Expedition) ? k : _expeditionskarte;
    private Team? TeamVon(Expedition x) => Gemeinschaft?.Teams.FirstOrDefault(t => ReferenceEquals(t.Expedition, x));
    /// <summary>Alle anderen am Berg. Die Etappe des Spielers gehört zu seiner Expedition.</summary>
    private IEnumerable<Team> AndereAmBerg(Expedition x) => Gemeinschaft is not { } alle ? Array.Empty<Team>() : alle.Teams.Where(t => t.AmBerg && !ReferenceEquals(t.Expedition, x) && !(t.Art == Teamart.Spieler && ReferenceEquals(x, Expedition)));
    /// <summary>ANNAHME: Steht nirgends, was das eigene Team will, will es bei einem Rekord als Erstes hinauf und sonst nur hinauf.</summary>
    private IEnumerable<Team> RivalenVon(Expedition x)
    {
        if (LinieVon(x) is not { } linie) return Array.Empty<Team>(); var ich = ReferenceEquals(x, Expedition) ? null : TeamVon(x); string ziel = ich?.Ziel ?? ZielVon(linie); var will = ich?.Will ?? (x.Rekord ? Zielart.AlsErster : Zielart.Hinauf);
        return AndereAmBerg(x).Where(t => t.Ziel == ziel && Konkurrenz.Konkurrenten(will, t.Will, x.Chef.M.Wer.Land == t.Sprecher().Wer.Land));
    }
    private string ZielVon(Linie linie) => linie.Route?.Ziel ?? (GipfelAuf(linie) is >= 0 and var ort && Tourwertung.Buch.Gipfel(ort) is var berg ? berg.Id.Length > 0 ? berg.Id : berg.Name : "");
    private static IEnumerable<int> Felder(Team t) => t.Expedition is { } e ? e.Da.Select(l => e.Lager[Math.Min(l.Wo, e.Letztes)].Feld).Distinct() : t.Tour!.Gruppen.Where(g => g.Stand is Gruppenstand.Unterwegs or Gruppenstand.BeiAnderen && g.Lebende.Any()).Select(g => g.Feld);
    private bool RivaleIstVorne(Expedition x) { double hoch = x.Lager[^1].Hoehe; return RivalenVon(x).Any(t => Felder(t).Any(f => Gelaende!.Z[f] > hoch + 1)); }
    /// <summary>ANNAHME: Gerechnet wird in ganzen Etappen, also zählt, wen man vom Lager unten oder oben sieht. In Rufweite zählt er auch bei Nebel.</summary>
    private bool SiehtJemandZu(Expedition x, int von)
    {
        if (Gemeinschaft is not { } alle || KarteVon(x) is not { } karte) return false; var g = Gelaende!; var w = Welt!; var hier = new[] { karte.Feld(Math.Min(von, karte.Lager.Length - 1)), karte.Feld(Math.Min(von + 1, karte.Lager.Length - 1)) };
        foreach (int f in AndereAmBerg(x).SelectMany(Felder)) foreach (int a in hier)
        {
            double dx = g.X[a] - g.X[f], dy = g.Y[a] - g.Y[f], dz = g.Z[a] - g.Z[f], weit = Math.Sqrt(dx * dx + dy * dy + dz * dz); if (weit <= alle.R.RufweiteM) return true;
            if (weit <= w.Regeln.SichtHoechstensM && w.Wetter.FreieSicht(w.Zone, g.Z[a], x.Heute, 12) && w.Sicht.Entfernung(w.Sicht.AugenAuf(a), f) >= 0) return true;
        }
        return false;
    }
}
