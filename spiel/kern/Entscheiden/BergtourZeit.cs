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

    /// <summary>Die geplanten Nächte auf einen anderen Weg zum selben Ziel übertragen, jede auf die Stelle mit der ähnlichsten Höhe.</summary>
    private Dictionary<int, int> Uebertragen(Berggruppe g, Weg weg, int ab)
    {
        var d = new Dictionary<int, int>(); foreach (var (s, zahl) in g.Nachtplan) if (s > g.Stelle && zahl > 0) { double z = _g.Z[g.Auf.Stellen[s].FeldVon]; int best = -1; for (int i = ab + 1; i < weg.Stellen.Count; i++) if (best < 0 || Math.Abs(_g.Z[weg.Stellen[i].FeldVon] - z) < Math.Abs(_g.Z[weg.Stellen[best].FeldVon] - z)) best = i; if (best > 0) d[best] = d.GetValueOrDefault(best) + zahl; }
        return d;
    }
    /// <summary>
    /// Geht den Rest des Wegs in Gedanken durch, Stelle für Stelle. Reicht die Kraft für die nächste nicht, rasten sie erst. Wird es dunkel, schlafen sie dort, wo sie dann sind, nach denselben Regeln wie in <see cref="SchlaeftImFels"/>.
    /// Wie viel eine Nacht bringt, hängt an dem Platz, den sie bis dahin erreicht haben, und nicht daran, wo sie gerade im Seil hängen.
    /// </summary>
    /// <param name="stunden">Klettern vom Platz <paramref name="ab"/> bis zum Ziel.</param>
    /// <param name="braucht">Was jeden das an Kraft kostet.</param>
    /// <param name="nach">So lange bleiben sie vorher noch hier.</param>
    private Rastbedarf BisZumZiel(Berggruppe g, IReadOnlyList<Mitglied> leute, double[] energie, double[] braucht, double stunden, Weg weg, int ab, Streckenplan plan, double nach = 0, List<(int Feld, DateTime Ab, double Stunden)>? buch = null, double[]? amEnde = null)
    {
        int n = leute.Count, ende = weg.Stellen.Count; if (ab >= ende || stunden <= 0) return default; var e = (double[])energie.Clone(); var mal = new double[n]; for (int i = 0; i < n; i++) mal[i] = braucht[i] / Math.Max(.01, plan.Energie(leute[i].Nummer, ab, ende)); double hMal = stunden / Math.Max(.01, plan.StundenAb[ab]);
        var rast = nach >= 3 || Verlauf.Rasten.Count == 0 ? null : Verlauf.Rasten.LastOrDefault(r => leute.Any(l => r.Leute.Contains(l.Nummer))); var los = g.Jetzt.AddHours(nach); var t = los; var wach = nach >= 3 ? t : rast is null ? g.LosAb : rast.Bis.ToDateTime(TimeOnly.MinValue).AddHours(rast.BisUhr);
        var w = E.R.ImFels; bool imFels = !g.Abwaerts && !g.NurHin && !Verlauf.Expedition && !(plan.Stunden < w.WachBis) && !(plan.Stunden <= w.EinZugBis && leute.All(l => l.Koerper.Koennen(Faehigkeit.Ausdauer) >= w.OhneSchlafAb)); double klettern = 0; int naechte = 0;
        // Auf einem Umweg zum selben Ziel schlafen sie ungefähr dort, wo sie es auf dem alten Weg wollten (EICHEN-Q). Sonst sähe er um die Nächte kürzer aus
        IReadOnlyDictionary<int, int>? naechtePlan = ReferenceEquals(weg, g.Auf) ? g.Nachtplan : !g.Abwaerts && g.Nachtplan.Count > 0 && weg.Stellen[^1].FeldBis == g.Auf.Stellen[^1].FeldBis ? Uebertragen(g, weg, ab) : null;
        void Nacht(int s, int zahl = 1)
        {
            var bringt = NachtAn(g, leute, weg, s); for (; zahl > 0; zahl--)
            {
                var hell = Wachtag(t.Hour >= 12 ? t.AddDays(1) : t).Von; if (hell <= t) hell = Wachtag(t.AddDays(1)).Von; double h = Math.Max(1, (hell - t).TotalHours); buch?.Add((weg.Stellen[s].FeldVon, t, h)); for (int i = 0; i < n; i++) e[i] = Math.Min(leute[i].Koerper.Obergrenze, e[i] + bringt[i] * Math.Min(1, h / 8)); (t, wach) = (hell, hell); naechte++;
            }
        }
        for (int s = ab; s < ende; s++)
        {
            double h = (plan.StundenAb[s] - plan.StundenAb[s + 1]) * hMal * (plan.Stunden > E.R.LangeWand.Ab ? E.R.LangeWand.Mal : 1); if (naechte >= NaechteZaehltBis) { klettern += h; t = t.AddHours(h); continue; }
            if (s > ab && !g.Abwaerts && naechtePlan is not null && naechtePlan.TryGetValue(s, out int geplant) && geplant > 0) Nacht(s, geplant);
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
        if (amEnde is not null) e.CopyTo(amEnde, 0); return new(Math.Max(0, (t - los).TotalHours - klettern), naechte);
        double Kostet(int i, int s) => plan.Energie(leute[i].Nummer, s, s + 1) * mal[i]; bool Dunkel(DateTime z) { var (von, bis) = Wachtag(z); return z < von || z >= bis; }
    }

    /// <summary>
    /// Am Ausgangspunkt hat der Spieler noch nicht entschieden, wo er schläft. Gerechnet wird wie auf der Routenseite: als planten sie die Nächte wie alle anderen (F75). Danach ist alles wie vorher.
    /// </summary>
    private T MitGedachtenNaechten<T>(Berggruppe g, Func<T> rechne)
    {
        if (g.NaechteGeplant || g.Nachtplan.Count > 0 || g.Stelle != 0 || g.Abwaerts || g.PlanAuf is null || g.PlanAb is null) return rechne();
        var stand = g.Leute.Select(l => (l.Rationen, l.Geher.LastKg)).ToArray();
        try { PlaneNaechte(g); return rechne(); }
        finally { g.Nachtplan.Clear(); for (int i = 0; i < stand.Length; i++) (g.Leute[i].Rationen, g.Leute[i].Geher.LastKg) = stand[i]; }
    }

    /// <summary>
    /// Reicht ihr Schlafzeug für die Nächte auf dieser Route (EICHEN-O Punkt 4)? Geht den ganzen Weg hinauf und hinunter durch wie <see cref="BisZumZiel"/> und rechnet für jeden, wie kalt ihm in diesen Nächten und auf dem Weg dazwischen wird, bei gutem Wetter dieser Jahreszeit. Leer, wenn sie unterwegs nicht schlafen.
    /// </summary>
    internal Kaeltefolge[] Nachtkaelte(Berggruppe g)
    {
        // Beim Spieler steht noch nicht fest, wo sie schlafen. Gerechnet wird, als planten sie es wie alle anderen, danach ist alles wie vorher
        if (!g.NaechteGeplant && g.Nachtplan.Count == 0 && g.Stelle == 0 && g.PlanAuf is not null)
        {
            var stand = g.Leute.Select(l => (l.Rationen, l.Geher.LastKg)).ToArray(); PlaneNaechte(g); if (g.Nachtplan.Count > 0) { try { return Nachtkaelte(g); } finally { g.Nachtplan.Clear(); for (int i = 0; i < stand.Length; i++) (g.Leute[i].Rationen, g.Leute[i].Geher.LastKg) = stand[i]; } }
        }
        var leute = g.Lebende.ToList(); if (g.PlanAuf is not { } p || leute.Count == 0 || g.Abwaerts || g.NurHin || g.NurHinunter || Verlauf.Expedition) return Array.Empty<Kaeltefolge>(); var buch = new List<(int Feld, DateTime Ab, double Stunden)>(); g.NachtAn.Clear(); var kraft = new double[leute.Count];
        var auf = BisZumZiel(g, leute, leute.Select(l => l.Koerper.Energie).ToArray(), leute.Select(l => p.Energie(l.Nummer, 0, g.Auf.Stellen.Count)).ToArray(), p.Stunden, g.Auf, 0, p, buch: buch, amEnde: kraft);
        if (auf.Naechte < NaechteZaehltBis && g.PlanAb is { } ab1) BisZumZiel(g, leute, kraft, leute.Select(l => ab1.Energie(l.Nummer, 0, g.Ab.Stellen.Count)).ToArray(), ab1.Stunden, g.Ab, 0, ab1, p.Stunden + auf.Dazu, buch); g.NachtAn.Clear(); if (buch.Count == 0) return Array.Empty<Kaeltefolge>();
        var abends = g.Gut.Date.AddHours(21); Func<double, Umgebung> Luft(int feld, DateTime ab, DateTime? am = null) => h => { var t = ab.AddHours(h); var (d, u) = Vorausschau.Zeit((am ?? g.Gut).Date.AddHours(t.TimeOfDay.TotalHours)); return _welt.Luft(feld, d, u); };
        // Dauert es länger, als man das Wetter voraus kennt, rechnen sie mit einer Sturmnacht, und zwar an dem Platz, an dem es am kältesten ist (ANNAHME). So wie beim Essen zählt auf langen Touren nicht nur das gute Wetter
        int sturm = -1; DateTime schlecht = default; if (p.Stunden + (g.PlanAb?.Stunden ?? 0) > _welt.Vorhersage.LangeTour) { sturm = Enumerable.Range(0, buch.Count).MinBy(n => Luft(buch[n].Feld, buch[n].Ab)(buch[n].Stunden / 2).Gefuehlt); if (V.SturmZeit(abends, buch[sturm].Feld) is { } wann) schlecht = wann; else sturm = -1; }
        var betten = buch.Select(n => V.Nachtlager(leute, n.Feld, g.Zelt, abends).Plaetze).ToArray(); var imSturm = sturm < 0 ? null : V.Nachtlager(leute, buch[sturm].Feld, g.Zelt, schlecht).Plaetze;
        return leute.Select((l, i) =>
        {
            var teile = new List<Kaltstueck>(); for (int n = 0; n < buch.Count; n++) { var (f, ab, h) = buch[n]; if (n > 0 && ab - buch[n - 1].Ab.AddHours(buch[n - 1].Stunden) is { TotalHours: > 0 } tag) teile.Add(new(tag.TotalHours, Kaelteort.Unterwegs, Luft(f, ab - tag), 99, null)); bool sturmnacht = n == sturm; var bett = sturmnacht ? imSturm![i] : betten[n][i]; teile.Add(new(h, bett.Kaelte, Luft(f, ab, sturmnacht ? schlecht : g.Gut), 99, bett)); }
            return _k.KaltNach(l.Koerper, teile, l.Koerper.Flasche);
        }).ToArray();
    }

    /// <summary>Beim Packen: Wird jemandem mit Schlafsack und Biwaksack auf dieser Route zu kalt, und ist es mit Zelt besser? ANNAHME: Zu kalt heißt, dass er danach mindestens leicht unterkühlt ist oder Erfrierungen hat.</summary>
    internal bool BrauchtZelt(Berggruppe g)
    {
        if (g.Zelt) return false; var ohne = Nachtkaelte(g); if (ohne.All(k => k.Kalt + k.Erfroren == 0)) return false; g.ZeltDabei = true; var mit = Nachtkaelte(g); g.ZeltDabei = false; return mit.Sum(k => k.Kalt + k.Erfroren) < ohne.Sum(k => k.Kalt + k.Erfroren);
    }
    /// <summary>Dann kommt es mit, und mit dem Gewicht planen sie noch einmal.</summary>
    private void MitZelt(Berggruppe g, double kg, DateTime gut) { g.ZeltDabei = true; foreach (var l in g.Leute) l.Geher.LastKg += kg; g.NachtAn.Clear(); g.PlanAuf = g.PlanAb = g.PlanZurueck = null; V.Vergiss(); Plane(g, gut); if (g.NaechteGeplant) PlaneNaechte(g); }
    /// <summary>Für die Seiten vor der Tour: Gehört auf dieser Route ein Zelt in die Rucksäcke? Gerechnet wie bei allen anderen.</summary>
    internal bool Zeltplan(Berggruppe g) { double hoch = 0; foreach (var s in g.Auf.Stellen) hoch = Math.Max(hoch, _g.Z[s.FeldBis]); g.Weg = g.Auf; g.Jetzt = g.LosAb; Plane(g, V.GuteZeit(g.Beginn, hoch)); PlaneNaechte(g); return BrauchtZelt(g); }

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
