using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Entscheiden;

/// <summary>Wie lange sie bis zum Ziel wirklich noch brauchen, mit Rasten und Nächten (EICHEN-D, Punkt 8). Es wird nichts gewürfelt und nichts verändert.</summary>
/// <param name="Dazu">Stunden, die zum Klettern dazukommen.</param>
/// <param name="ImSchlaf">Davon in den Nächten.</param>
internal readonly record struct Rastbedarf(double Dazu, double ImSchlaf, int Naechte);

public sealed partial class Bergtour
{
    // ANNAHMEN: So viel Kraft wollen sie am Ende einer Stelle noch haben. So lange rasten sie am Stück, danach schlafen sie gleich. Mehr Nächte rechnet keiner aus
    private const double KraftBleibt = 10; private const int RastBis = 3, NaechteZaehltBis = 30;

    /// <summary>
    /// Geht den Rest des Wegs in Gedanken durch, Stelle für Stelle. Reicht die Kraft für die nächste nicht, rasten sie erst. Wird es dunkel, schlafen sie dort, wo sie dann sind, nach denselben Regeln wie in <see cref="SchlaeftImFels"/>.
    /// Wie viel eine Nacht bringt, hängt an dem Platz, den sie bis dahin erreicht haben, und nicht daran, wo sie gerade im Seil hängen.
    /// </summary>
    /// <param name="stunden">Klettern vom Platz <paramref name="ab"/> bis zum Ziel.</param>
    /// <param name="braucht">Was jeden das an Kraft kostet.</param>
    /// <param name="nach">So lange bleiben sie vorher noch hier.</param>
    private Rastbedarf BisZumZiel(Berggruppe g, IReadOnlyList<Mitglied> leute, double[] energie, double[] braucht, double stunden, Weg weg, int ab, Streckenplan plan, double nach = 0)
    {
        int n = leute.Count, ende = weg.Stellen.Count; if (ab >= ende || stunden <= 0) return default; var e = (double[])energie.Clone(); var mal = new double[n]; for (int i = 0; i < n; i++) mal[i] = braucht[i] / Math.Max(.01, plan.Energie(leute[i].Nummer, ab, ende)); double hMal = stunden / Math.Max(.01, plan.StundenAb[ab]);
        var rast = nach >= 3 || Verlauf.Rasten.Count == 0 ? null : Verlauf.Rasten.LastOrDefault(r => leute.Any(l => r.Leute.Contains(l.Nummer))); var los = g.Jetzt.AddHours(nach); var t = los; var wach = nach >= 3 ? t : rast is null ? g.Beginn : rast.Bis.ToDateTime(TimeOnly.MinValue).AddHours(rast.BisUhr);
        var w = E.R.ImFels; bool imFels = !g.Abwaerts && !g.NurHin && !Verlauf.Expedition && !(plan.Stunden < w.WachBis) && !(plan.Stunden <= w.EinZugBis && leute.All(l => l.Koerper.Koennen(Faehigkeit.Ausdauer) >= w.OhneSchlafAb)); double klettern = 0, schlaf = 0; int naechte = 0;
        void Nacht(int s, int zahl = 1)
        {
            var bringt = NachtAn(g, leute, weg, s); for (; zahl > 0; zahl--)
            {
                var hell = V.Hell(t.Hour >= 12 ? t.AddDays(1) : t).Von; if (hell <= t) hell = V.Hell(t.AddDays(1)).Von; double h = Math.Max(1, (hell - t).TotalHours); for (int i = 0; i < n; i++) e[i] = Math.Min(leute[i].Koerper.Obergrenze, e[i] + bringt[i] * Math.Min(1, h / 8)); (t, wach) = (hell, hell); schlaf += h; naechte++;
            }
        }
        for (int s = ab; s < ende; s++)
        {
            double h = (plan.StundenAb[s] - plan.StundenAb[s + 1]) * hMal; if (naechte >= NaechteZaehltBis) { klettern += h; t = t.AddHours(h); continue; }
            if (s > ab && !g.Abwaerts && ReferenceEquals(weg, g.Auf) && g.Nachtplan.TryGetValue(s, out int geplant) && geplant > 0) Nacht(s, geplant);
            else if (imFels && weg.Stellen[s].Klettern && (t - wach).TotalHours >= w.WachBis && plan.StundenAb[s] >= w.FertigIn && Dunkel(t) && NachtAn(g, leute, weg, s).Min() >= Vorausschau.ErholungMindestens) Nacht(s);
            // Reicht die Kraft nicht, rasten sie. Hilft das nicht genug oder wird es dunkel, bleiben sie über Nacht
            for (int gerastet = 0, runde = 0; runde < 12; runde++)
            {
                bool fehlt = false; for (int i = 0; i < n; i++) if (Kostet(i, s) is var k && e[i] - k < KraftBleibt && e[i] < leute[i].Koerper.Obergrenze - 5) fehlt = true; if (!fehlt) break;
                if ((gerastet >= RastBis || Dunkel(t)) && NachtAn(g, leute, weg, s).Min() > 0) { Nacht(s); gerastet = 0; continue; }
                var u = Um(weg.Stellen[s].FeldVon, g.Gut); for (int i = 0; i < n; i++) e[i] = Math.Min(leute[i].Koerper.Obergrenze, e[i] + _k.PauseBringt(leute[i].Koerper, gerastet + 1, u, leute[i].Koerper.Flasche) - (gerastet == 0 ? 0 : _k.PauseBringt(leute[i].Koerper, gerastet, u, leute[i].Koerper.Flasche))); t = t.AddHours(1); gerastet++;
            }
            for (int i = 0; i < n; i++) e[i] = Math.Max(0, e[i] - Kostet(i, s)); klettern += h; t = t.AddHours(h);
        }
        return new(Math.Max(0, (t - los).TotalHours - klettern), schlaf, naechte);
        double Kostet(int i, int s) => plan.Energie(leute[i].Nummer, s, s + 1) * mal[i]; bool Dunkel(DateTime z) { var (von, bis) = V.Hell(z); return z < von || z >= bis; }
    }

    /// <summary>Was eine Nacht vor dieser Stelle jedem bringt. Gemerkt nur für diese eine Beratung.</summary>
    private double[] NachtAn(Berggruppe g, IReadOnlyList<Mitglied> leute, Weg weg, int stelle)
    {
        if (ReferenceEquals(weg, g.Weg) && stelle == g.Stelle) { for (int i = 0; i < leute.Count; i++) NachtBringt(g, leute, i); return g.NachtBringt; }
        if (g.NachtAn.TryGetValue((weg, stelle), out var da) && da.Length == leute.Count) return da; int f = weg.Stellen[stelle].FeldVon; var abends = g.Gut.Date.AddHours(21); var (_, plaetze, _, nass) = V.Nachtlager(leute, f, g.Zelt, abends); var (d, h) = Vorausschau.Zeit(abends); var u = _welt.Luft(f, d, h, nass: nass);
        return g.NachtAn[(weg, stelle)] = leute.Select((l, k) => _k.NachtBringt(l.Koerper, 8, plaetze[k], u, l.Koerper.Flasche)).ToArray();
    }
}
