using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Entscheiden;

/// <summary>Wie lange sie bis zum Ziel wirklich noch brauchen, mit Rasten und Nächten (EICHEN-D, Punkt 8). Es wird nichts gewürfelt und nichts verändert.</summary>
/// <param name="Dazu">Stunden, die zum Klettern dazukommen.</param>
internal readonly record struct Rastbedarf(double Dazu, int Naechte);

public sealed partial class Bergtour
{
    // ANNAHMEN: So viel Kraft wollen sie am Ende einer Stelle noch haben. So lange rasten sie am Stück, danach schlafen sie gleich. Mehr Nächte rechnet keiner aus
    private const double KraftBleibt = 10; private const double KeinGewinn = .1; private const int RastBis = 3; internal const int NaechteZaehltBis = 30;

    /// <summary>
    /// Geht den Rest des Wegs in Gedanken durch, Stelle für Stelle. Reicht die Kraft für die nächste nicht, rasten sie erst. Wird es dunkel, schlafen sie dort, wo sie dann sind, nach denselben Regeln wie in <see cref="SchlaeftImFels"/>.
    /// Wie viel eine Nacht bringt, hängt an dem Platz, den sie bis dahin erreicht haben, und nicht daran, wo sie gerade im Seil hängen.
    /// </summary>
    /// <param name="stunden">Klettern vom Platz <paramref name="ab"/> bis zum Ziel.</param>
    /// <param name="braucht">Was jeden das an Kraft kostet.</param>
    /// <param name="nach">So lange bleiben sie vorher noch hier.</param>
    // ANNAHME (EICHEN-H): An Wänden, die mehr als einen Tag reines Klettern sind, rechnen sie mit der Hälfte mehr Zeit für Pausen, Stürme und Müdigkeit. Sonst schätzen sie die Nächte zu knapp (Cassin, Eiger)
    private const double LangeWandAb = 24, LangeWandMehr = 2;
    private Rastbedarf BisZumZiel(Berggruppe g, IReadOnlyList<Mitglied> leute, double[] energie, double[] braucht, double stunden, Weg weg, int ab, Streckenplan plan, double nach = 0)
    {
        int n = leute.Count, ende = weg.Stellen.Count; if (ab >= ende || stunden <= 0) return default; var e = (double[])energie.Clone(); var mal = new double[n]; for (int i = 0; i < n; i++) mal[i] = braucht[i] / Math.Max(.01, plan.Energie(leute[i].Nummer, ab, ende)); double hMal = stunden / Math.Max(.01, plan.StundenAb[ab]);
        var rast = nach >= 3 || Verlauf.Rasten.Count == 0 ? null : Verlauf.Rasten.LastOrDefault(r => leute.Any(l => r.Leute.Contains(l.Nummer))); var los = g.Jetzt.AddHours(nach); var t = los; var wach = nach >= 3 ? t : rast is null ? g.LosAb : rast.Bis.ToDateTime(TimeOnly.MinValue).AddHours(rast.BisUhr);
        var w = E.R.ImFels; bool imFels = !g.Abwaerts && !g.NurHin && !Verlauf.Expedition && !(plan.Stunden < w.WachBis) && !(plan.Stunden <= w.EinZugBis && leute.All(l => l.Koerper.Koennen(Faehigkeit.Ausdauer) >= w.OhneSchlafAb)); double klettern = 0; int naechte = 0;
        void Nacht(int s, int zahl = 1)
        {
            var bringt = NachtAn(g, leute, weg, s); for (; zahl > 0; zahl--)
            {
                var hell = Wachtag(t.Hour >= 12 ? t.AddDays(1) : t).Von; if (hell <= t) hell = Wachtag(t.AddDays(1)).Von; double h = Math.Max(1, (hell - t).TotalHours); for (int i = 0; i < n; i++) e[i] = Math.Min(leute[i].Koerper.Obergrenze, e[i] + bringt[i] * Math.Min(1, h / 8)); (t, wach) = (hell, hell); naechte++;
            }
        }
        for (int s = ab; s < ende; s++)
        {
            double h = (plan.StundenAb[s] - plan.StundenAb[s + 1]) * hMal * (plan.Stunden > LangeWandAb ? LangeWandMehr : 1); if (naechte >= NaechteZaehltBis) { klettern += h; t = t.AddHours(h); continue; }
            if (s > ab && !g.Abwaerts && ReferenceEquals(weg, g.Auf) && g.Nachtplan.TryGetValue(s, out int geplant) && geplant > 0) Nacht(s, geplant);
            else if (imFels && weg.Stellen[s].Klettern && (t - wach).TotalHours >= w.WachBis && plan.StundenAb[s] >= w.FertigIn && Dunkel(t) && NachtAn(g, leute, weg, s).Min() >= Vorausschau.ErholungMindestens) Nacht(s);
            // Reicht die Kraft nicht, rasten sie. Hilft das nicht genug oder wird es dunkel, bleiben sie über Nacht
            for (int gerastet = 0, runde = 0; runde < 12; runde++)
            {
                bool fehlt = false; for (int i = 0; i < n; i++) if (Kostet(i, s) is var k && e[i] - k < KraftBleibt && e[i] < leute[i].Koerper.Obergrenze - 5) fehlt = true; if (!fehlt) break;
                if ((gerastet >= RastBis || Dunkel(t)) && NachtAn(g, leute, weg, s).Min() > 0) { Nacht(s); gerastet = 0; continue; }
// Nur wer hier schon rastet, hat die beste erste Stunde hinter sich. An jeder späteren Stelle beginnt eine neue Rast
                var u = Um(weg.Stellen[s].FeldVon, g.Gut); for (int i = 0; i < n; i++) { var l = leute[i].Koerper; e[i] = Math.Min(l.Obergrenze, e[i] + _k.PauseBringt(l, 1, u, l.Flasche, (s == ab && nach < 3 ? l.RastStunden + nach : 0) + gerastet)); } t = t.AddHours(1); gerastet++;
            }
            for (int i = 0; i < n; i++) e[i] = Math.Max(0, e[i] - Kostet(i, s)); klettern += h; t = t.AddHours(h);
        }
        return new(Math.Max(0, (t - los).TotalHours - klettern), naechte);
        double Kostet(int i, int s) => plan.Energie(leute[i].Nummer, s, s + 1) * mal[i]; bool Dunkel(DateTime z) { var (von, bis) = Wachtag(z); return z < von || z >= bis; }
    }

    /// <summary>Wann sie beim Schätzen wach sind. Wo es nachts nicht dunkel wird, etwa in Alaska im Juni, rechnen sie trotzdem mit einer Nacht (EICHEN-G). ANNAHME: wach von 5 bis 22 Uhr.</summary>
    private (DateTime Von, DateTime Bis) Wachtag(DateTime tag) { var (von, bis) = V.Hell(tag); return (bis - von).TotalHours >= 23.5 ? (tag.Date.AddHours(5), tag.Date.AddHours(22)) : (von, bis); }

    /// <summary>Was eine Nacht vor dieser Stelle jedem bringt. Gemerkt nur für diese eine Beratung.</summary>
    private double[] NachtAn(Berggruppe g, IReadOnlyList<Mitglied> leute, Weg weg, int stelle)
    {
        if (ReferenceEquals(weg, g.Weg) && stelle == g.Stelle) { for (int i = 0; i < leute.Count; i++) NachtBringt(g, leute, i); return g.NachtBringt; }
        if (g.NachtAn.TryGetValue((weg, stelle), out var da) && da.Length == leute.Count) return da; int f = weg.Stellen[stelle].FeldVon; var abends = g.Gut.Date.AddHours(21); var (_, plaetze, _, nass) = V.Nachtlager(leute, f, g.Zelt, abends); var (d, h) = Vorausschau.Zeit(abends); var u = _welt.Luft(f, d, h, nass: nass);
        return g.NachtAn[(weg, stelle)] = leute.Select((l, k) => _k.NachtBringt(l.Koerper, 8, plaetze[k], u, l.Koerper.Flasche)).ToArray();
    }
}
