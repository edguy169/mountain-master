using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Entscheiden;

// Hier entscheidet die Gruppe: Möglichkeiten sammeln, schätzen lassen, einigen, teilen (P170). Gewürfelt wird dabei nichts.
public sealed partial class Bergtour
{
    /// <summary>Was die Gruppe tun könnte. Dauer und Gefahr stehen je Person in der Möglichkeit.</summary>
    /// <param name="Stunden">Beim Warten, Rasten und Biwakieren, wie lange.</param>
    private sealed record Wahl(Was Was, Technik Technik = Technik.Ueblich, double Stunden = 0, (Weg Weg, int Stelle)? Neu = null, bool SchneeSetztSich = false);

    private sealed class Lagebild
    {
        public required Berggruppe G; public required List<Mitglied> Leute; public required Lagenart Lage;
        public readonly List<Wahl> Wahlen = new(); public readonly List<Moeglichkeit[]> Je = new();       // je Wahl, je Person
        public required Person[] Personen; public required double[] Grenzen; public Dictionary<Technik, Stueckblick[]> Blicke = new(); public List<Mitglied[]> Seile = new();
        public int?[]? Vorab; public HashSet<int>? ObenHinaus; public Mitglied? Haengt; public int Klar = -1; public double[]? Braucht; public double BisZiel, ZielGleich; public bool OhneBiwak, OhnePause;
        public IReadOnlyList<IReadOnlyList<Moeglichkeit>> JePerson() { var r = new IReadOnlyList<Moeglichkeit>[Leute.Count]; for (int i = 0; i < r.Length; i++) r[i] = Je.Select(x => x[i]).ToArray(); return r; }
    }

    // ---- Schlafen, Kraft und Rückweg -----------------------------------------------------------------------------------------------------------------

    /// <summary>Die nächste Stelle ab hier, vor der sie eine Nacht verbringen und sich erholen können. Gibt es keine, ist es das Ende des Wegs.</summary>
    private int Schlafplatz(Berggruppe g, IReadOnlyList<Mitglied> leute, Weg weg, int ab, out bool gefunden)
    {
        for (int i = ab; i < weg.Stellen.Count; i++)
        {
            if (!g.Schlafplatz.TryGetValue((weg, i), out bool ja)) g.Schlafplatz[(weg, i)] = ja = V.SichererPlatz(leute, weg.Stellen[i].FeldVon, g.Zelt, g.Gut.AddHours(12));
            if (ja) { gefunden = true; return i; }
        }
        gefunden = false; return weg.Stellen.Count;
    }

    /// <summary>Was es ihn noch kostet, bis er sich von dieser Stelle aus wieder erholen kann: am nächsten Schlafplatz oder, wenn keiner kommt, über das Ziel und zurück bis zum ersten sicheren Platz.</summary>
    /// <param name="anders">Der Plan für einen Weg, den sie erst überlegen, etwa einen Umweg.</param>
    private double BisSicher(Berggruppe g, IReadOnlyList<Mitglied> leute, Mitglied m, Weg weg, int ab, Streckenplan? anders = null)
    {
        bool hinauf = anders is null ? ReferenceEquals(weg, g.Auf) : !g.Abwaerts; var plan = anders ?? (hinauf ? g.PlanAuf! : ReferenceEquals(weg, g.Ab) ? g.PlanAb! : g.PlanZurueck!);
        int s = Schlafplatz(g, leute, weg, ab, out bool da); double e = plan.Energie(m.Nummer, ab, s); if (da || !hinauf) return e;
        int t = Schlafplatz(g, leute, g.Ab, 0, out _); double ab2 = g.PlanAb!.Energie(m.Nummer, 0, t);
        // Kennt er den Rückweg nicht, nimmt er das 1,6-fache der Zeit bis zum Ziel
        if (RueckwegUnbekannt(g, m)) ab2 = E.R.RueckwegUnbekanntMal * g.PlanAuf!.Energie(m.Nummer, 0, g.Auf.Stellen.Count);
        return e + ab2;
    }
    private void Sicherungsmut(Berggruppe g) { foreach (var l in g.Lebende) l.Geher.WagemutLage = E.Sicherungsmut(l.Wesen, l.Ziel, g.Neuland, g.Geschafft > .5 && !g.Abwaerts); }
    private static bool RueckwegUnbekannt(Berggruppe g, Mitglied m) { if (m.Karte is not { } k) return false; int grau = 0, n = 0; foreach (var x in g.Ab.Stellen) foreach (var y in x.Glieder) { n++; if (k.Grau(y.Feld)) grau++; } return grau * 2 > n; }

    /// <summary>So viele Stunden muss die Flasche von dieser Stelle an noch reichen: hinauf bis zum Ziel und zurück zum nächsten sicheren Platz, hinunter bis zum nächsten sicheren Platz (P170). Anders als die Kraft füllt sie sich im Schlaf nicht wieder auf.</summary>
    private double LuftStunden(Berggruppe g, IReadOnlyList<Mitglied> leute, Mitglied m, Weg weg, int ab, Streckenplan plan, bool hinauf)
    {
        if (!hinauf) return plan.StundenAb[ab] - plan.StundenAb[Schlafplatz(g, leute, weg, ab, out _)]; double h = plan.StundenAb[ab]; if (g.NurHin) return h;
        return h + (RueckwegUnbekannt(g, m) ? E.R.RueckwegUnbekanntMal * g.PlanAuf!.Stunden : g.PlanAb!.StundenAb[0] - g.PlanAb.StundenAb[Schlafplatz(g, leute, g.Ab, 0, out _)]);
    }
    /// <summary>Wievielmal seine Flasche dafür reicht, 9 wenn er keine nimmt.</summary>
    /// <param name="rastet">So lange bleiben sie vorher noch, dabei atmet er weniger.</param>
    private static double LuftReicht(Mitglied l, double stunden, double rastet = 0) => l.Koerper.Flasche ? Math.Max(0, l.Koerper.Sauerstoff.Summe - rastet * Sauerstoff.JeStundeSchlaf) / Sauerstoff.JeStundeGehen / Math.Max(.01, stunden) : 9;

    private double NachtBringt(Berggruppe g, IReadOnlyList<Mitglied> leute, int i)
    {
        if (g.NachtFuer != g.Stelle || !ReferenceEquals(g.NachtWeg, g.Weg) || g.NachtBringt.Length != leute.Count)
        {
            var (_, plaetze, _, nass) = V.Nachtlager(leute, g.Feld, g.Zelt, g.Jetzt); var (d, h) = Vorausschau.Zeit(g.Jetzt); var u = _welt.Luft(g.Feld, d, h, nass: nass);
            g.NachtBringt = leute.Select((l, k) => _k.NachtBringt(l.Koerper, 8, plaetze[k], u, l.Koerper.Flasche)).ToArray(); (g.NachtFuer, g.NachtWeg) = (g.Stelle, g.Weg);
        }
        return g.NachtBringt[i];
    }

    // ---- Möglichkeiten --------------------------------------------------------------------------------------------------------------------------------

    private Stueckblick[]? Blick(Lagebild b, Technik t, DateTime wann, Weg weg, int ab, bool abwaerts)
    {
        var r = new Stueckblick[b.Seile.Count];
        for (int i = 0; i < r.Length; i++)
        {
            Stellenlauf? lauf = null; if (ReferenceEquals(weg, b.G.Weg) && ab == b.G.Stelle) foreach (var s in b.G.Seile) if (s.Leute.Contains(b.Seile[i][0])) lauf = s.Lauf;
            if (V.Stueck(b.Seile[i], weg, ab, t, wann, abwaerts, b.G.Zelt, lauf, b.G.Nachziehen, b.G.Neuland) is not { } x) return null;
            r[i] = x;
        }
        return r;
    }

    private Lagebild Sammle(Berggruppe g, List<Mitglied> leute, Lagenart lage)
    {
        g.VergissPlaetze(); int n = leute.Count; var jetzt = g.Jetzt;
        var b = new Lagebild
        {
            G = g, Leute = leute, Lage = lage, Personen = leute.Select(l => l.Jetzt(jetzt)).ToArray(),
            Grenzen = new double[n],
        };
        bool rivale = RivaleDa(g), zuschauer = Zuschauer || SchautZu is not null && leute.Any(l => l.Wesen.Hat(Wesen.Stolz | Wesen.Bescheiden)) && SchautZu(this, g);
        Sicherungsmut(g);
        for (int i = 0; i < n; i++) b.Grenzen[i] = E.Grenze(b.Personen[i], new Zielumstand(leute[i].Ziel, g.Neuland, g.Geschafft > .5 && !g.Abwaerts, BringtRekord || rivale, zuschauer, leute[i].Familie, leute[i].NachScheitern));
        b.Seile.AddRange(g.Seile.Count > 0 && g.Seile.Any(s => s.Leute.Any(l => l.Lebt)) ? g.Seile.Select(s => s.Leute.Where(l => l.Lebt).ToArray()).Where(s => s.Length > 0) : Teile(g, leute, NaechsteKletterei(g)).Select(s => s.ToArray()));
        var weg = g.Weg; var plan = g.Plan; int ab = g.Stelle; var energie = leute.Select(l => l.Koerper.Energie).ToArray();
        // Wird es gerade hell, ist die Nacht vorbei. Sonst blieben sie morgens noch einen ganzen Tag liegen (EICHEN-C)
        var (tagAb, dunkel) = V.Hell(jetzt); bool nacht = V.Lage(g.Feld, jetzt).Dunkel && !(jetzt >= tagAb && jetzt < dunkel); int fehl = 0; foreach (var s in g.Seile) fehl = Math.Max(fehl, s.Fehlversuche);

        // Der Kränkste zählt, auch wenn er schon ein Ödem hat. Bleiben sie dort, wo es bis morgen besser wird, macht es nichts
        int krankster = 0; bool krankHier = false; if (!Zuhause(g)) for (int i = 0; i < n; i++) { int s = Koerperregeln.HatOedem(leute[i].Koerper) ? 3 : b.Personen[i].Hoehenkrank; if (s == 0) continue; krankster = Math.Max(krankster, s); krankHier |= s == 3 || Oben(i, 24) >= s; }
        const double Bergtag = 10;               // ANNAHME: zehn Stunden unterwegs sind ein Tag
        double? merktKalt = null; Rastplatz[]? plaetze = null; Kaeltefolge[]? naechte = null; void Dazu(Wahl w, Func<int, Moeglichkeit> je, int? feld = null) { bool keine = KeineRettung(feld ?? g.Feld), bleibt = w.Was is Was.Biwak or Was.Pause or Was.Warten; int krank = w.Was != Was.Umkehren && (bleibt ? krankHier : !g.Abwaerts) ? krankster : 0; b.Wahlen.Add(w); b.Je.Add(Enumerable.Range(0, n).Select(i => { var m = je(i); return m with { KeineRettung = keine, KrankOben = krank, SchneeSetztSich = w.SchneeSetztSich, KaltDanach = Kalt(i, w, m, feld) }; }).Select((m, i) => m with { ReichtNicht = m.ZumZiel && (ReichtNicht(g, leute[i], bleibt ? w.Stunden : 0) || !bleibt && WetterKommt(g, leute[i])) }).ToArray()); }
        // Was die Kälte bis dahin anrichtet, für jede Wahl gleich gerechnet (EICHEN-N Punkt 7): Wer bleibt, sitzt oder liegt hier, wer geht, ist so lange auf dem nächsten Stück. Wer weiter zum Ziel geht, schaut auf den ganzen Tag, den er noch geht, nicht nur auf das nächste Stück. ANNAHME: Wer umkehrt, kommt schnell tiefer, für ihn zählt die halbe Zeit
        Kaeltefolge Kalt(int i, Wahl w, Moeglichkeit m, int? feld)
        {
            if (Zuhause(g)) { /* Vor dem Losgehen zählt, ob das Schlafzeug für die Nächte auf der Route reicht (EICHEN-O Punkt 4) */ if (!m.ZumZiel || w.Was is Was.Biwak or Was.Pause or Was.Warten) return default; naechte ??= Nachtkaelte(g); return i < naechte.Length ? naechte[i] : default; } double h = w.Was is Was.Biwak or Was.Pause or Was.Warten ? w.Stunden : w.Was == Was.Umkehren ? m.Schritt / 2 : m.ZumZiel ? Math.Max(m.Schritt, Math.Min(m.Stunden, Bergtag)) : m.Schritt; if (h <= 0) return default; merktKalt ??= V.MerktStunden(leute);
            if (w.Was is not (Was.Biwak or Was.Warten)) return V.KaltNach(leute[i], w.Was is Was.Pause or Was.Umkehren ? g.Feld : feld ?? g.Feld, jetzt, h, w.Was is Was.Pause ? Kaelteort.ImFreien : Kaelteort.Unterwegs, merktKalt.Value);
            plaetze ??= V.Nachtlager(leute, g.Feld, g.Zelt, jetzt).Plaetze; return V.KaltNach(leute[i], g.Feld, jetzt, h, plaetze[i].Kaelte, merktKalt.Value, plaetze[i]);
        }
        (int Seil, int Platz) Wo(int i) { for (int s = 0; s < b.Seile.Count; s++) { int p = Array.IndexOf(b.Seile[s], leute[i]); if (p >= 0) return (s, p); } return (0, 0); }
        // So viele Nächte bis sechs Uhr früh liegen in dieser Zeit, und so krank macht die Höhe hier bis dahin
        int Oben(int i, double stunden) => Zuhause(g) ? 0 : (int)_k.KrankNach(leute[i].Koerper, _g.Z[g.Feld], DateOnly.FromDateTime(jetzt.AddHours(stunden - 6)).DayNumber - DateOnly.FromDateTime(jetzt.AddHours(-6)).DayNumber, leute[i].Koerper.Flasche);
        double Tage(double stunden) => stunden / Bergtag;

        // Ein Stück weiter auf diesem Weg, so wie es nach einer Pause aussieht
        // Ein Umweg wird genauso gerechnet, nur auf seiner eigenen Linie
        void Weiter(Was was, Technik t, Stueckblick[] x, Wahl wahl, double vorher = 0, double[]? kraft = null, double[]? warten = null, Bergwetter? wetter = null, bool? dunkel2 = null, bool stilbruch = false, Streckenplan? anders = null)
        {
            var weg = wahl.Neu?.Weg ?? g.Weg; int ab = wahl.Neu?.Stelle ?? g.Stelle; var plan = anders ?? g.Plan;
            var en = kraft ?? energie; int bis = x[0].Bis; foreach (var s in x) bis = Math.Min(bis, s.Bis); double stunden = x.Max(s => s.Stunden), rest = plan.StundenAb[bis];
            var braucht = new double[n]; for (int i = 0; i < n; i++) { var (s, p) = Wo(i); braucht[i] = x[s].Energie[p] + plan.Energie(leute[i].Nummer, bis, weg.Stellen.Count); }
            b.Braucht ??= braucht; if (b.BisZiel <= 0) b.BisZiel = stunden + rest; var noch = MitGedachtenNaechten(g, () => BisZumZiel(g, leute, en, braucht, stunden + rest, weg, ab, plan, vorher)); double spaeter = noch.Dazu, ziel = vorher + stunden + rest + spaeter;
            // Wer erst wartet und dadurch nicht früher am Ziel ist, etwa weil sie ohnehin vor der Nacht nicht fertig werden, hat nur Zeit verloren
            if (vorher <= 0) b.ZielGleich = b.ZielGleich > 0 ? Math.Min(b.ZielGleich, ziel) : ziel; else if (b.ZielGleich > 0 && ziel > b.ZielGleich - KeinGewinn) ziel = Math.Max(ziel, b.ZielGleich + vorher); bool biwak = was == Was.Biwak; double schritt = weg.Stellen[ab].Pendel is { Zurueck: false } ? Math.Min(stunden, plan.StundenAb[ab] - plan.StundenAb[ab + 1]) : stunden; var weit = bis >= weg.Stellen.Count;
            Dazu(wahl, i =>
            {
                var (s, p) = Wo(i); var l = leute[i]; double kosten = x[s].Energie[p] + (weit && g.Abwaerts ? 0 : weit ? BisSicherOben(g, leute, l) : BisSicher(g, leute, l, weg, bis, anders));
                // Können sie schon vorher irgendwo schlafen, muss es nur bis dorthin reichen (ANNAHME für Touren über mehrere Tage)
                int nachher = Schlafplatz(g, leute, weg, ab + 1, out bool da); if (da && nachher < bis) kosten = Math.Min(kosten, plan.Energie(l.Nummer, ab, nachher) * x[s].Energie[p] / Math.Max(.01, plan.Energie(l.Nummer, ab, bis)));
                double r = en[i] / Math.Max(.01, kosten);
                // Mit Haken können sie jederzeit im Seil oder in der Hängematte bleiben und am nächsten Tag weitermachen
                if (x[s].HaengtSofort && en[i] > 10 && (g.Schlafplatz.TryGetValue((weg, ab), out bool hier) ? hier : Schlafplatz(g, leute, weg, ab, out _) == ab)) r = Math.Max(r, 2);
                r = Math.Min(r, LuftReicht(l, stunden + LuftStunden(g, leute, l, weg, bis, plan, !g.Abwaerts), vorher));
                double c = x[s].Schlimm[p]; if (warten is not null) c = 1 - (1 - c) * (1 - warten[i]);
                bool knapp = l.Rationen - vorher / 24 < 1;
                return new Moeglichkeit(was)
                {
                    Stunden = ziel, Schritt = vorher > 0 ? vorher : schritt, SchrittNormal = Math.Max(0, plan.StundenAb[ab] - plan.StundenAb[bis]), EssenFehlt = !g.Abwaerts && l.Rationen < ziel / 24, Naechte = noch.Naechte + (biwak ? 1 : 0), Nachtstunden = (noch.Naechte > 0 ? noch.Dazu : 0) + (biwak ? vorher : 0), Chance = c, Summe = x[s].Summe[p], Fehlversuche = vorher < 1 && t == g.Technik && anders is null ? fehl : 0, Wetter = wetter ?? x[s].Wetter, Rueckweg = Math.Min(9, r), Nacht = dunkel2 ?? x[s].ImDunkeln,
                    HoeheDanach = was is Was.Warten or Was.Biwak ? Oben(i, vorher) : 0, VorratKnapp = knapp, WegWeit = knapp && Tage(ziel + (g.Abwaerts ? 0 : g.PlanAb!.Stunden)) > 1, Stilbruch = stilbruch,
                };
            }, weg.Stellen[bis - 1].FeldBis);
        }

        // 1 weiter, so wie sie es sonst machen, schneller, mit Haken
        // Haben sie sich verirrt, suchen sie eine Stunde lang den Weg und gehen dann weiter
        bool sucht = g.WeissVerirrt; bool abseilbar = true; var ueblich = Blick(b, Technik.Ueblich, jetzt, weg, ab, g.Abwaerts); if (ueblich is not null && sucht) Weiter(Was.Suchen, Technik.Ueblich, ueblich, new Wahl(Was.Suchen, Technik.Ueblich, 1), 1); else if (ueblich is not null) Weiter(g.Abwaerts ? Was.Abstieg : Was.Weiter, Technik.Ueblich, ueblich, new Wahl(g.Abwaerts ? Was.Abstieg : Was.Weiter)); else abseilbar = false;
        if (ueblich is not null && !sucht && ueblich.Max(x => x.Draussen) >= E.R.KleinsteChance && Blick(b, Technik.Schnell, jetzt, weg, ab, g.Abwaerts) is { } sch) Weiter(Was.Schnell, Technik.Schnell, sch, new Wahl(Was.Schnell, Technik.Schnell));
        Stueckblick[]? haken = null;
        if (g.Frei && !g.Abwaerts && !sucht && !OhneHaken(ueblich) && HakenErlaubt(leute, weg, ab, jetzt) && (haken = Blick(b, Technik.Haken, jetzt, weg, ab, false)) is not null && haken.Any(x => x.Hakenstellen > 0)) Weiter(Was.Haken, Technik.Haken, haken, new Wahl(Was.Haken, Technik.Haken), stilbruch: g.Frei); else haken = null;
        // 3 stehen bleiben: rasten, biwakieren oder auf besseres Wetter warten. Danach geht es so weiter, wie es dann aussieht
        double min = energie.Min(), ankunft = ueblich is null ? 0 : ueblich.Max(x => x.Stunden); var schlimm = V.Erwartet(g.Feld, jetzt, jetzt.AddHours(4), V.MerktStunden(leute)); bool schlecht = schlimm != Bergwetter.Gut && schlimm != Bergwetter.Wind;
        bool dunkelt = nacht || jetzt.AddHours(ankunft) > dunkel; double essen = leute.Min(l => l.Rationen);
        if (IstKlar(b, energie, schlecht, dunkelt || min < 45 || lage == Lagenart.Koerper)) return b;                 // nur auf fernen Touren (WM-E)
        void Bleiben(Was was, double stunden, double[] kraft, bool gutDanach, Wahl wahl)
        {
            // Bei gutem Wetter und Tageslicht sieht die Stelle so aus wie beim Planen, sonst so, wie es dann wirklich ist
            var wann = gutDanach ? g.Gut.Date.AddHours(Math.Max(7, jetzt.AddHours(stunden).TimeOfDay.TotalHours)) : jetzt.AddHours(stunden); var warten = V.Bleiben(leute, g.Feld, jetzt, Math.Min(stunden, 24));
            // Sie rechnen damit, dass sie danach ausgeruht sind
            Stueckblick[]? beste; for (int i = 0; i < n; i++) leute[i].Koerper.Energie = kraft[i];
            try { beste = Blick(b, Technik.Ueblich, wann, weg, ab, g.Abwaerts); }
            finally { for (int i = 0; i < n; i++) leute[i].Koerper.Energie = energie[i]; }
            if (beste is null)
            {
                // Liegt es am Können, hilft Schlafen nicht. Dann kehren sie um, statt sich mittags hinzulegen (FIX-13, Fund 51)
                if (!g.Abwaerts && !nacht && !schlecht) return;
                // So kommen sie hier nicht weiter. Bleiben können sie trotzdem, wenn es gar nicht anders geht
                Dazu(wahl, i => new Moeglichkeit(was) { Stunden = stunden + plan.StundenAb[ab], Schritt = stunden, Naechte = was == Was.Biwak ? 1 : 0, Nachtstunden = was == Was.Biwak ? stunden : 0, Chance = warten[i], Wetter = schlimm, Nacht = false, Rueckweg = 1, HoeheDanach = Oben(i, stunden), VorratKnapp = leute[i].Rationen - stunden / 24 < 1, Summe = -E.R.ZuSchwerAb }); return;
            }
            Weiter(was, Technik.Ueblich, beste, wahl, stunden, kraft, warten, gutDanach ? Bergwetter.Gut : null, false);
        }
        var (hell, _) = V.Hell(jetzt.Hour >= 12 ? jetzt.AddDays(1) : jetzt); if (hell <= jetzt) hell = V.Hell(jetzt.AddDays(1)).Von;
        var vorhersage = _welt.Vorhersage.Fuer(_welt.Zone, DateOnly.FromDateTime(jetzt), 5, Quelle(g), leute.Max(l => l.Koerper.Koennen(Faehigkeit.Risiko)));
        bool Gut(DateTime t) { int d = DateOnly.FromDateTime(t).DayNumber - DateOnly.FromDateTime(jetzt).DayNumber; return d < vorhersage.Length && vorhersage[d] == Phase.Gut; }
        double[] NachNacht(double stunden)
        {
            double fest = FestStunden(g, stunden); var plaetze = fest > 0 ? V.Nachtlager(leute, g.Feld, g.Zelt, g.Jetzt).Plaetze : null;          // wer hier oben festsitzt, wird schwächer statt ausgeruht (P61)
            return leute.Select((l, i) => Math.Max(0, Math.Min(l.Koerper.Obergrenze, energie[i] + NachtBringt(g, leute, i) * Math.Min(1, (stunden - fest) / 8)) - (plaetze is null ? 0 : _k.FestsitzenKostet(l.Koerper, plaetze[i], _g.Z[g.Feld], l.Koerper.Flasche) * fest / 24))).ToArray();
        }
        // Bis zum nächsten Morgen legt sich vormittags niemand hin, außer er kann nicht mehr (FIX-13, Fund 79). ANNAHME: gegen Abend heißt ab 15 Uhr, nicht mehr können heißt unter 25 Energie
        bool abends = jetzt.Hour >= 15; if (!b.OhneBiwak && (dunkelt || min < 25 || ueblich is null || abends && (min < 45 || lage == Lagenart.Koerper || schlecht))) { double h = Math.Max(1, (hell - jetzt).TotalHours); Bleiben(Was.Biwak, h, NachNacht(h), !schlecht && Gut(hell) || schlecht && Gut(hell), new Wahl(Was.Biwak, Technik.Ueblich, h)); }
        if (!b.OhnePause && !nacht && min < 45 && ueblich is not null)
        {
            var (d, h) = Vorausschau.Zeit(jetzt); var u = _welt.Luft(g.Feld, d, h); Bleiben(Was.Pause, 1, leute.Select((l, i) => Math.Min(l.Koerper.Obergrenze, energie[i] + _k.PauseBringt(l.Koerper, 1, u, l.Koerper.Flasche))).ToArray(), false, new Wahl(Was.Pause, Technik.Ueblich, 1));
        }
        if (schlecht)
        {
            // Auf den ersten Morgen, an dem es gut werden soll, höchstens so lange, wie das Essen reicht
            for (int t = 1; t <= 5 && t <= essen; t++) { var wann = Morgen(g, jetzt.Date.AddDays(t)); if (!Gut(wann) || wann <= jetzt) continue; if (b.Wahlen.Any(w => w.Was == Was.Biwak && Math.Abs(w.Stunden - (wann - jetzt).TotalHours) < 1)) break; double h = (wann - jetzt).TotalHours; Bleiben(Was.Warten, h, NachNacht(h), true, new Wahl(Was.Warten, Technik.Ueblich, h)); break; }
            // Ein Gewitter zieht oft in ein paar Stunden vorbei
            if (!nacht) { double h = Math.Min(8, Math.Floor(jetzt.TimeOfDay.TotalHours / 8) * 8 + 8 - jetzt.TimeOfDay.TotalHours + .1); if (jetzt.AddHours(h) < dunkel) { var w = Vorausschau.Grob(V.Lage(g.Feld, jetzt.AddHours(h))); if (h <= V.MerktStunden(leute) && w == Bergwetter.Gut) Bleiben(Was.Warten, h, energie, false, new Wahl(Was.Warten, Technik.Ueblich, h)); } }
        }

        else if (!g.Abwaerts && !sucht && ueblich is not null && LawineVoraus(leute, weg, ab, ueblich.Min(x => x.Bis), jetzt) is var droht && droht >= E.R.KleinsteChance)
        {
            // Zu viel frischer Schnee vor ihnen: auf einen Morgen warten, an dem er sich deutlich gesetzt hat, solange das Wetter hält und das Essen reicht (LAWINEN L3). Ob es das wert ist, entscheidet dieselbe Rechnung wie immer
            for (int t = 1; t <= WartenAufSchnee && t <= essen; t++) { var wann = Morgen(g, jetzt.Date.AddDays(t)); if (wann <= jetzt) continue; if (!Gut(wann)) break; double dann = LawineVoraus(leute, weg, ab, ueblich.Min(x => x.Bis), wann); if (dann > droht / 2) continue; droht = dann; double h = (wann - jetzt).TotalHours; Bleiben(Was.Warten, h, NachNacht(h), false, new Wahl(Was.Warten, Technik.Ueblich, h, SchneeSetztSich: true)); }
        }

        // Nach einem Beben kann man auch erst einmal abwarten, bis zum nächsten Morgen (LAWINEN L6)
        if (lage == Lagenart.Beben && b.Wahlen.All(w => w.Was is not (Was.Warten or Was.Biwak))) { double h = Math.Max(1, (hell - jetzt).TotalHours); Bleiben(Was.Warten, h, NachNacht(h), false, new Wahl(Was.Warten, Technik.Ueblich, h)); }

        Sackgasse(b, ueblich is not null || haken is not null);
        // 4 außen herum und Sauerstoff, beides erst, wenn sich jemand sonst mit nichts wohlfühlt
        if (!g.Abwaerts && !sucht && Umweg is not null && !KeinUmweg(g) && Enumerable.Range(0, n).Any(i => Enumerable.Range(0, b.Wahlen.Count).All(w => !b.Je[w][i].ZumZiel || E.Gefahr(b.Personen[i], b.Je[w][i], b.Personen) > b.Grenzen[i] - E.Abstand(b.Personen[i]))) && SucheUmweg(g) is { } um && Blick(b, Technik.Ueblich, jetzt, um.Weg, um.Stelle, false) is { } ux)
            Weiter(Was.Umweg, Technik.Ueblich, ux, new Wahl(Was.Umweg, Technik.Ueblich, 0, um), anders: PlanHinauf(g, um.Weg, g.Gut));
        // Oben genauso: Kennen sie einen leichteren Weg hinunter als den geplanten, können sie den nehmen (P170, Abstieg)
        if (g.Abwaerts && g.Stelle == 0 && !g.Umgekehrt && !g.NurHinunter && AndereWegeHinunter is not null && Enumerable.Range(0, n).Any(i => Enumerable.Range(0, b.Wahlen.Count).All(w => E.Gefahr(b.Personen[i], b.Je[w][i], b.Personen) > b.Grenzen[i] - E.Abstand(b.Personen[i]))))
        {
            // Höchstens dreimal so lang wie der geplante, samt dem Weg unten herum zurück (P170)
            Stueckblick[]? beste = null; Weg? hinunter = null; double hoechstens = E.R.UmwegHoechstensMal * (g.PlanAb!.Stunden + RueckwegStunden(g.Ab)); foreach (var w in AndereWegeHinunter(g)) if (PlanHinunter(g, w, g.Gut).Stunden + RueckwegStunden(w) <= hoechstens && Blick(b, Technik.Ueblich, jetzt, w, 0, true) is { } x && (beste is null || x.Max(s => s.Schlimm.Max()) < beste.Max(s => s.Schlimm.Max()))) (beste, hinunter) = (x, w);
            if (beste is not null && (ueblich is null || beste.Max(s => s.Schlimm.Max()) < ueblich.Max(s => s.Schlimm.Max()))) Weiter(Was.Umweg, Technik.Ueblich, beste, new Wahl(Was.Umweg, Technik.Ueblich, 0, (hinunter!, 0)), anders: PlanHinunter(g, hinunter!, g.Gut));
        }
        var ohne = leute.Where(l => l.HatLuft && !l.Koerper.Flasche).ToArray();
        if (ohne.Length > 0 && !sucht && ueblich is not null)
        {
            foreach (var l in ohne) l.Koerper.Flasche = true;
            try { if (Blick(b, Technik.Ueblich, jetzt, weg, ab, g.Abwaerts) is { } f) Weiter(Was.Flasche, Technik.Ueblich, f, new Wahl(Was.Flasche), stilbruch: ohne.Any(l => l.Flaschenplan is Flaschenplan.Nie or Flaschenplan.NurImNotfall)); }
            finally { foreach (var l in ohne) l.Koerper.Flasche = false; }
        }

        if (SindEinig(b)) return b;                                                                                // nur auf fernen Touren (WM-E)
        // 5 umkehren, bis zum nächsten Platz dahinter
        if (!g.Abwaerts)
        {
            var z = Rueckzug(g); int an = g.Auf.Stellen.Count - ab;
            if (ab == 0) Dazu(new Wahl(Was.Umkehren), _ => new Moeglichkeit(Was.Umkehren) { ZumZiel = false });
            else if (Blick(b, Technik.Ueblich, jetzt, z, an, true) is { } x)
                Dazu(new Wahl(Was.Umkehren), i => { var (s, p) = Wo(i); return new Moeglichkeit(Was.Umkehren) { ZumZiel = false, Stunden = g.PlanZurueck!.StundenAb[an], Schritt = g.PlanZurueck!.StundenAb[an], Chance = x[s].Schlimm[p], Summe = x[s].Summe[p], Wetter = x[s].Wetter, Nacht = x[s].ImDunkeln, Rueckweg = Math.Min(Math.Min(9, energie[i] / Math.Max(.01, x[s].Energie[p] + BisSicher(g, leute, leute[i], z, x[s].Bis))), LuftReicht(leute[i], x[s].Stunden + LuftStunden(g, leute, leute[i], z, x[s].Bis, g.PlanZurueck!, false))), VorratKnapp = leute[i].Rationen < 1, WegWeit = leute[i].Rationen < 1 && Tage(g.PlanZurueck!.StundenAb[an]) > 1 }; }, z.Stellen[x[0].Bis - 1].FeldBis);
        }
        if (!g.Abwaerts) KeinZurueck(b, b.Wahlen.FindIndex(w => w.Was == Was.Umkehren) is >= 0 and var um2 ? b.Je[um2] : null);
        // Auf diesem Weg geht es nicht weiter, weil einer weder klettern noch abseilen kann
        if (!abseilbar && haken is null && b.Wahlen.All(w => w.Was is Was.Biwak or Was.Warten or Was.Pause)) b.Haengt = leute.FirstOrDefault(l => l.Koerper.Klettern.Kann != Kann.Selbst && !l.Koerper.KannAbseilen) ?? leute.FirstOrDefault(l => l.Koerper.Gehen.Kann != Kann.Selbst);
        if (b.Wahlen.Count == 0 || !abseilbar && b.Wahlen.All(w => w.Was is Was.Umkehren)) { double h = Math.Max(1, (hell - jetzt).TotalHours); Dazu(new Wahl(Was.Biwak, Technik.Ueblich, h), _ => new Moeglichkeit(Was.Biwak) { Stunden = h, Schritt = h, Rueckweg = 1 }); }
        // Am Gipfel darf der Spieler noch eine Weile bleiben, kurz oder bis zu einer Stunde. Die anderen gingen gleich hinunter, denn Bleiben kostet nur Zeit (P170)
        // Am Ende einer Etappe mit Arbeit ist oft noch Tag übrig, dann kann man weitermachen. Nur herumstehen bringt dort nichts (SPIELTEST-2, Punkte 14 und 34)
        if (g.Werktag && lage == Lagenart.Gipfel && g.Abwaerts && g.Stelle == 0 && g.MehrStunden > 0 && !g.Mehrarbeit && schlimm == Bergwetter.Gut && FragtSpieler(leute) && b.Wahlen.FindIndex(w => w.Was == Was.Abstieg) is >= 0 and var fertig)
        {
            double h = g.MehrStunden; var nachher = b.Je[fertig].Select(m => m with { Art = Was.Weiterarbeiten, Stunden = m.Stunden + h, Schritt = h }).ToArray(); b.Wahlen.Add(new Wahl(Was.Weiterarbeiten, Technik.Ueblich, h)); b.Je.Add(nachher);
        }
        if (g.Werktag && g.KannBleiben && lage == Lagenart.Gipfel && g.Abwaerts && g.Stelle == 0 && schlimm == Bergwetter.Gut && FragtSpieler(leute) && b.Wahlen.FindIndex(w => w.Was == Was.Abstieg) is >= 0 and var runter)
        {
            var bleibt = b.Je[runter].Select(m => m with { Art = Was.HierSchlafen, Stunden = 0, Schritt = 0 }).ToArray(); b.Wahlen.Add(new Wahl(Was.HierSchlafen, Technik.Ueblich, 0)); b.Je.Add(bleibt);
        }
        if (!g.Werktag && lage == Lagenart.Gipfel && g.Abwaerts && g.Stelle == 0 && g.ObenUm is { } oben && FragtSpieler(leute) && b.Wahlen.FindIndex(w => w.Was == Was.Abstieg) is >= 0 and var gleich)
        {
            double rest = GipfelStunden - (jetzt - oben).TotalHours; foreach (double h in new[] { KurzStunden, rest }) if (h > .05 && h <= rest + .01 && b.Wahlen.All(w => w.Was != Was.Bleiben || Math.Abs(w.Stunden - h) > .05)) { var nachher = b.Je[gleich].Select(m => m with { Art = Was.Bleiben, Stunden = m.Stunden + h, Schritt = h }).ToArray(); b.Wahlen.Add(new Wahl(Was.Bleiben, Technik.Ueblich, h)); b.Je.Add(nachher); }
        }
        // Ohne Seil kann man in der Wand nicht stundenlang rasten oder schlafen (RETTUNG Punkt 2)
        if (Rettung is not null && b.Wahlen.Any(w => w.Was is Was.Biwak or Was.Warten or Was.Pause) && Stehzeit(g) is { } steht) for (int i = b.Wahlen.Count - 1; i >= 0; i--) if (b.Wahlen[i].Was is Was.Biwak or Was.Warten or Was.Pause && b.Wahlen[i].Stunden > steht) { b.Wahlen.RemoveAt(i); b.Je.RemoveAt(i); }
        if (b.Wahlen.Count == 0) b.Haengt = leute[0];
        // Ist der eigene Kletterer in Panik, gibt es kein Weiter nach oben, nur festhalten oder absteigen (P129)
        if (!g.Abwaerts && leute.FirstOrDefault(l => l.Spieler) is { } ich && FragtSpieler(leute) && ich.Gemuet.InPanik(jetzt) != Stufe.Keine)
        {
            for (int i = b.Wahlen.Count - 1; i >= 0; i--) if (b.Wahlen[i].Was is not (Was.Warten or Was.Biwak or Was.Pause or Was.Umkehren)) { b.Wahlen.RemoveAt(i); b.Je.RemoveAt(i); }
            if (b.Wahlen.All(w => w.Was == Was.Umkehren)) { double h = Math.Max(.25, (ich.Gemuet.PanikBis!.Value - jetzt).TotalHours); var warten = V.Bleiben(leute, g.Feld, jetzt, h); Dazu(new Wahl(Was.Pause, Technik.Ueblich, h), i => new Moeglichkeit(Was.Pause) { Stunden = h + plan.StundenAb[ab], Schritt = h, Chance = warten[i], Wetter = schlimm, VorratKnapp = leute[i].Rationen < 1 }); }
        }
        return b;
    }

    /// <summary>Sich am Haken hochzuziehen ist nur dort eine Wahl, wo es frei wirklich schwer ist (P47): Auf dem nächsten Stück klappt es auch beim Besten höchstens so oft, wie es die Regel erlaubt (FIX-13, Fund 68).</summary>
    private bool HakenErlaubt(IReadOnlyList<Mitglied> leute, Weg weg, int ab, DateTime wann)
    {
        var (tag, uhr) = Vorausschau.Zeit(wann); for (int i = ab; i < weg.Stellen.Count && i < ab + 3; i++) { var st = weg.Stellen[i]; if (!st.Klettern || st.Pendel is not null) continue; var best = leute.Select(l => _u.Rechnung.Summe(l.Geher, st, tag, uhr)).MaxBy(p => p.Summe); if (_u.Rechnung.HakenErlaubt(best)) return true; if (st.Ort >= 0) break; }
        return false;
    }

    /// <summary>ANNAHME: Länger als drei Tage wartet niemand darauf, dass sich der Schnee setzt. In der Sonne ist er dann auf ein Achtel zusammengesunken.</summary>
    private const int WartenAufSchnee = 3;
    /// <summary>Wie sehr ihnen auf den nächsten Stellen Lawinen drohen, so weit sie die Hänge erkennen: selbst losgetreten und von oben.</summary>
    private double LawineVoraus(IReadOnlyList<Mitglied> leute, Weg weg, int ab, int bis, DateTime wann)
    {
        double p = 0; var (d, h) = Vorausschau.Zeit(wann); IReadOnlyList<Geher>? geher = null; int[]? nummern = null;
        for (int i = ab; i < bis; i++) foreach (var x in weg.Stellen[i].Glieder)
        {
            if (_g.LawinenHang[x.Feld] == 0 && _g.LawinenRichtung[x.Feld] == 0) continue; geher ??= leute.Select(l => l.Geher).ToArray(); nummern ??= leute.Select(l => l.Nummer).ToArray();
            var e = leute.All(l => l.Karte is not null) ? V.U.Gefahren.Gesehen(x.Feld, d, h, geher, k => leute[k].Karte!, nummern) : V.U.Gefahren.Echt(x.Feld, d, h, nummern); p += e.LawineLoesen * x.LaengeM / 100 + e.Lawine * weg.Stellen[i].Minuten / 60 * x.LaengeM / Math.Max(1, weg.Stellen[i].LaengeM);
        }
        return p;
    }

    /// <summary>ANNAHME: Kurz am Gipfel bleiben ist eine Viertelstunde, länger als eine Stunde bleibt niemand.</summary>
    private const double KurzStunden = .25, GipfelStunden = 1;
    private bool _wieder;            // die Frage stand vor dem Speichern schon da
    private bool FragtSpieler(IReadOnlyList<Mitglied> leute) => (_wieder || Spielweise != Spielweise.Ueberspringen) && leute.Any(l => l.Spieler);
    /// <summary>
    /// Kann hierher keine Rettung kommen (P151)? Kommt sie nur zu Fuß bis zum Fuß der Route oder gar nicht, dann nirgends am Berg. Mit dem Hubschrauber hängt es an Höhe, Gelände und Jahr. Eine Bergrettung steigt überall hinauf.
    /// </summary>
    private bool KeineRettung(int feld) => Rettung is { } r && !r.Dienst.SteigtHoch && !KannHolen(feld);

    private double BisSicherOben(Berggruppe g, IReadOnlyList<Mitglied> leute, Mitglied m) { int t = Schlafplatz(g, leute, g.Ab, 0, out _); return g.PlanAb!.Energie(m.Nummer, 0, t); }

    // ---- Entscheiden ---------------------------------------------------------------------------------------------------------------------------------------

    private void Entscheide(Berggruppe g, List<Mitglied> leute, Lagenart lage)
    {
        if (Regie is { } re && re.HilftHinueber(g)) { RegieHinueber(g); return; }
        if (++g.OhneFortschritt > 40) { if (Rettung is null) g.Stand = Gruppenstand.SitztFest; else BeginneNot(g, leute[0], Kern.Notfall.Notart.SitzenFest); return; }
        if (g.Beben is { } beben) { if (FragtSpieler(leute)) { if (lage != Lagenart.Not) lage = Lagenart.Beben; } else { g.Beben = null; if (!g.Abwaerts && BrichtNachBebenAb(g, beben)) { Verlauf.NachBebenHeim = true; KehreUm(g, "beben"); return; } } }
        if (FragtSpieler(leute)) V.Vergiss();          // was der Spieler zu sehen bekommt, hängt nicht daran, wer vorher schon gefragt hat, sonst stünde nach dem Laden etwas anderes da
        var b = Sammle(g, leute, lage); if (b.Klar >= 0) { Fuehre(g, b, b.Klar); return; }
        if (Regie?.Entscheidet(g, lage, b.Wahlen.Select(w => w.Was).ToArray()) is int wie) { if (wie < 0) RegieHinueber(g); else Fuehre(g, b, wie); return; }
        // Sie sitzen fest und wagen es jetzt trotzdem (RETTUNG Punkt 2)
        if (g.Not is { Wagt: { } wagt } wn)
        {
            wn.Wagt = null; int nimm = -1; for (int i = 0; i < b.Wahlen.Count; i++) if ((b.Wahlen[i].Was is Was.Weiter or Was.Schnell or Was.Haken && !g.Abwaerts ? wagt != 0 : b.Wahlen[i].Was is Was.Umkehren or Was.Abstieg or Was.Schnell && wagt != 1) && (nimm < 0 || b.Je[i].Max(m => m.Chance) < b.Je[nimm].Max(m => m.Chance))) nimm = i;
            if (nimm < 0) { wn.Probiert = false; Ruhe(g, wn.StehtBis is { } sb ? Math.Max(1 / 60.0, (sb - g.Jetzt).TotalHours / 4) : 1, false); return; }
            if (b.Wahlen[nimm].Was == Was.Umkehren) { int vorher = g.Stelle; Fuehre(g, b, nimm); wn.Stelle = g.Stelle; Gehe(g, g.Lebende.ToList()); } else Fuehre(g, b, nimm); return;
        }
        if (b.Haengt is { } fest) { Hilfe(g, fest, Kern.Notfall.Notart.Haengt); return; }
        // Führt nichts mehr weiter, ohne dass sie fast sicher abstürzen, bleiben sie sitzen und rufen Hilfe (EICHEN-B). Der Spieler entscheidet das selbst
        bool sitzt = Rettung is not null && b.Je.Count > 0 && b.Je.All(w => w.Any(m => m.Chance >= E.R.SitztFestAb));
        if (sitzt && FragtSpieler(leute)) { var hier = V.Bleiben(leute, g.Feld, g.Jetzt, 1); b.Wahlen.Add(new Wahl(Was.Rufen, Technik.Ueblich, 0)); b.Je.Add(leute.Select((_, i) => new Moeglichkeit(Was.Rufen) { ZumZiel = false, Chance = hier[i], Wetter = Vorausschau.Grob(V.Lage(g.Feld, g.Jetzt)), Rueckweg = 9 }).ToArray()); }
        if (Rettung is not null && !FragtSpieler(leute) && b.Je.Count > 0 && b.Je.All(w => w.Any(m => m.Chance >= E.R.SitztFestAb)))
        {
            // Kommt aber niemand zu ihnen (keiner weiß es, oder keine Rettung kann hinauf) und geht der Vorrat aus, dann steigen sie trotzdem ab, so gefährlich es auch ist.
            // Sonst säßen sie, bis sie verdursten (EICHEN-D). ANNAHME: ab weniger als einem Tagesvorrat. Vorher warten sie, auf viel begangenen Bergen findet sie meist die nächste Gruppe
            int best = -1;
            if (g.Abwaerts && leute.Min(l => l.Rationen) < 1 && (KeineRettung(g.Feld) || g.Not is { Probiert: true, Gemeldet: null }))
                for (int i = 0; i < b.Wahlen.Count; i++) if (b.Wahlen[i].Was is Was.Abstieg or Was.Schnell or Was.Umkehren && (best < 0 || b.Je[i].Max(m => m.Chance) < b.Je[best].Max(m => m.Chance))) best = i;
            if (best >= 0) Fuehre(g, b, best); else BeginneNot(g, leute[0], Kern.Notfall.Notart.SitzenFest);
            return;
        }
        if (lage == Lagenart.Umkehrzeit) Abgesprochen(b);
        else if (lage == Lagenart.Koerper && g.AusGefragt && Aus(g, leute) && b.Wahlen.FindIndex(w => w.Was == Was.Umkehren) is >= 0 and var heim) b.Vorab = leute.Select(_ => (int?)heim).ToArray();          // alle anderen kehrten jetzt um, das ist auch sein Rat (FIX-13, Fund 38)
        ObenHinaus(b);
        // Der Spieler wählt selbst, wenn er dabei ist und gefragt werden will. Im Sturm und bei Panik gilt für ihn dasselbe wie für alle
        int sp = leute.FindIndex(l => l.Spieler);
        if (sp >= 0 && (_wieder || Spielweise != Spielweise.Ueberspringen) && b.Wahlen.Count > 1)
        {
            var ms = b.JePerson(); var w = new Wunsch[leute.Count]; for (int i = 0; i < w.Length; i++) w[i] = b.Vorab?[i] is int schon ? new(schon, b.ObenHinaus?.Contains(i) == true ? Wunschart.MitBedenken : Wunschart.Gern, E.Gefahr(b.Personen[i], ms[i][schon], b.Personen)) : E.Will(b.Personen[i], ms[i], b.Grenzen[i], b.Personen, g.Abwaerts);
            if (_wieder || g.NachRuf || Spielweise == Spielweise.Selbst || w[sp].Art != Wunschart.Gern || FragtTrotzdem(b, ms[sp][w[sp].Nr]))
            {
                if (g.NachRuf) (lage, g.NachRuf) = (Lagenart.Not, false); _offen = b; Frage = new Spielerfrage(g, lage, leute[sp], ms[sp], ms[sp].Select(m => E.Gefahr(b.Personen[sp], m, b.Personen)).ToArray(), b.Grenzen[sp], w[sp], leute.Select((l, i) => (l, w[i])).Where(x => !x.l.Spieler).ToArray());
                // Geladen wurde mitten in der Rückfrage, ob er mit den anderen geht oder sich trennt
                if (_nochmal is int schonGewaehlt) { _nochmal = null; if (schonGewaehlt < ms[sp].Count) { (Frage, _offen) = (null, null); Beschliesse(b, schonGewaehlt); } } return;
            }
        }
        Beschliesse(b, null);
    }
    /// <summary>„Frag mich, wenn es gefährlich wird" fragt auch, wenn jemand verletzt ist, Hilfe braucht oder der Plan nicht mehr zu schaffen ist (Kapitel 4, Überspringen).</summary>
    private static bool FragtTrotzdem(Lagebild b, Moeglichkeit will) => b.Lage is Lagenart.Not or Lagenart.Umkehrzeit or Lagenart.Beben || b.Lage == Lagenart.Koerper && b.Personen.Any(p => p.Verletzt > 0) || !b.G.Abwaerts && !will.ZumZiel;
    private Lagebild? _offen;

    /// <summary>Die offene Frage zurücknehmen. Auch was nur zu ihr gehört, fällt weg, sonst gälte die nächste Antwort noch der alten Frage.</summary>
    private void VergissFrage() { Frage = null; _offen = null; _uneins = null; _kleinOffen = null; }
    /// <summary>War für diese Gruppe eine Frage offen, wird sie beim nächsten Schritt neu gestellt. Die Rückfrage beim Trennen hat keine eigene Lage, es zählt die der Wahl davor,
    /// und die kleine Zwischenfrage steht ohnehin noch an der Gruppe (STABIL, Absturz in Stimme).</summary>
    private void FrageZurueck(Berggruppe g)
    {
        if (Frage is not { } f || f.Gruppe != g) return;
        if (!ReferenceEquals(_kleinOffen, g)) (g.NeuEntscheiden, g.Anlass, g.GefragtAn) = (true, _offen?.Lage ?? f.Lage, -1);
        VergissFrage();
    }
    private int? _nochmal;

    /// <summary>Der Spieler hat gewählt, eine Nummer aus <see cref="Spielerfrage.Moeglich"/>. Danach einigt sich die Gruppe. Führt er sie nicht, kann es anders kommen, als er will.</summary>
    public void Antworte(int nr)
    {
        var b = _offen; if (Frage is null || b is null && _kleinOffen is null) throw new InvalidOperationException("Es ist nichts zu entscheiden");
        if (nr < 0 || nr >= Frage.Moeglich.Count) throw new ArgumentOutOfRangeException(nameof(nr));
        if (_kleinOffen is { } kg) { _kleinOffen = null; Frage = null; Erledige(kg, nr); if (Fertig) Abschluss(); Speichert?.Invoke(); return; }
        Frage = null; _offen = null; if (_uneins is { } u) { _uneins = null; Trenne(u, nr == 1); } else if (b!.Lage == Lagenart.Beben) NachBeben(b, nr); else Beschliesse(b, nr); if (Fertig) Abschluss(); Speichert?.Invoke();
    }

    /// <summary>
    /// Wer heim will, nimmt den Weg, der ihn sicherer heimbringt (FIX-13, Fund 49). Weiter und umkehren werden sonst nur bis zum nächsten Platz verglichen. Hoch in einer Wand ist der Weg zurück aber viel länger unter Steinen als oben drüber und den üblichen Abstieg hinunter.
    /// Deshalb rechnet, wer umkehren will, beides ganz durch, und geht oben hinaus, wenn das weniger gefährlich ist. Wer als Spieler umkehren wählt, kehrt trotzdem um.
    /// </summary>
    private void ObenHinaus(Lagebild b)
    {
        var g = b.G; int um = b.Wahlen.FindIndex(w => w.Was == Was.Umkehren); if (g.Abwaerts || g.Auftrag || um < 0 || g.Stelle == 0 || !b.Wahlen.Any(w => w.Was is Was.Weiter or Was.Schnell or Was.Haken)) return; var ms = b.JePerson(); double[]? zurueck = null, drueber = null;
        for (int i = 0; i < b.Leute.Count; i++)
        {
            if (b.Vorab?[i] is not null || b.Personen[i].Panik || E.Will(b.Personen[i], ms[i], b.Grenzen[i], b.Personen, false).Nr != um) continue;
            if (zurueck is null || drueber is null)
            {
                zurueck = V.Ganz(b.Leute, Rueckzug(g), g.Auf.Stellen.Count - g.Stelle, g.Jetzt, true, g.Nachziehen, g.Neuland).Schlimm; var (rauf, an) = V.Ganz(b.Leute, g.Auf, g.Stelle, g.Jetzt, false, g.Nachziehen, g.Neuland); var (runter, _) = V.Ganz(b.Leute, g.Ab, 0, an, true, g.Nachziehen, g.Neuland); drueber = rauf.Zip(runter, (x, y) => 1 - (1 - x) * (1 - y)).ToArray();
            }
            int hin = -1; double beste = E.Gefahr(b.Personen[i], ms[i][um] with { Chance = zurueck[i] }, b.Personen);
            for (int k = 0; k < b.Wahlen.Count; k++) if (b.Wahlen[k].Was is Was.Weiter or Was.Schnell or Was.Haken && E.Gefahr(b.Personen[i], ms[i][k] with { Chance = Math.Max(drueber[i], ms[i][k].Chance) }, b.Personen) is var x && x < beste) (hin, beste) = (k, x);
            if (hin >= 0) { (b.Vorab ??= new int?[b.Leute.Count])[i] = hin; (b.ObenHinaus ??= new()).Add(i); }
        }
    }

    /// <summary>Die Umkehrzeit ist da (P177): Zuerst rechnet der Gruppenführer, ohne Führer jeder für sich. Wer sich daran hält, will jetzt umkehren.</summary>
    private void Abgesprochen(Lagebild b)
    {
        int um = b.Wahlen.FindIndex(w => w.Was == Was.Umkehren); if (um < 0) return;
        var g = b.G; double bis = g.PlanAuf!.StundenAb[g.Stelle]; b.Vorab = new int?[b.Leute.Count];
        for (int i = 0; i < b.Leute.Count; i++)
        {
            var l = b.Leute[i]; bool selbst = l.Spieler && FragtSpieler(b.Leute); if (g.Fuehrer is { Lebt: true } f && !ReferenceEquals(f, l)) continue;
            if (Leiten.HaeltAbsprache(b.Personen[i], g.Leiter, l.Ziel, bis, RivaleDa(g), g.Leiter is { } le && b.Personen[i].Sympathie(le) >= 58)) b.Vorab[i] = um;          // der Spieler bekommt es als Rat (FIX-13, Fund 48)
            else if (!selbst) Melde(g, "berg.umkehrzeit_gebrochen", new[] { l.Nummer }, new object[] { (g.Umkehrzeit ?? g.Jetzt).TimeOfDay.TotalHours }).Mit(("minuten", g.Umkehrzeit is { } uz && g.Jetzt > uz ? (int)(g.Jetzt - uz).TotalMinutes : null), ("stunden", Math.Max(1, (int)Math.Round(bis))));
        }
    }

    private void Beschliesse(Lagebild b, int? spieler)
    {
        var g = b.G; int n = b.Leute.Count;
        // Wer benommen ist, redet nicht mit, die anderen entscheiden für ihn
        var mit = Enumerable.Range(0, n).Where(i => b.Leute[i].Koerper.EntscheidetMit).ToArray(); if (mit.Length == 0) mit = Enumerable.Range(0, n).ToArray();
        var ps = mit.Select(i => b.Personen[i]).ToArray(); var alle = b.JePerson(); var ms = mit.Select(i => alle[i]).ToArray(); var gr = mit.Select(i => b.Grenzen[i]).ToArray(); var wissen = mit.Select(i => Wissen(g, b.Leute[i])).ToArray();
        Person? fuehrer = null; for (int k = 0; k < mit.Length; k++) if (ReferenceEquals(b.Leute[mit[k]], g.Fuehrer)) fuehrer = ps[k];
        (Person, int)? sp = null; if (spieler is int nr) for (int k = 0; k < mit.Length; k++) if (b.Leute[mit[k]].Spieler) sp = (ps[k], nr);
        bool eis = _g.Eis[g.Feld] > _g.Fels[g.Feld]; var vorab = b.Vorab is null ? null : mit.Select(i => b.Vorab[i]).ToArray();
        Person? passt = Rolle?.Invoke(g, b.Lage) is int ro ? ps.FirstOrDefault(p => p.Nummer == ro) : null;
        // Ohne Führer zählt das Wort eines Anführers mehr, entschieden wird trotzdem gemeinsam (P182, FIX-15 F18)
        Person? vorne = null; if (g.Fuehrer is null) for (int k = 0; k < mit.Length; k++) if (ReferenceEquals(b.Leute[mit[k]], g.Anfuehrer)) vorne = ps[k];
        Beschluss Einige() => E.Einigen(ps, ms, gr, b.Lage, fuehrer ?? vorne, g.Art, passt, wissen, g.Auftrag, eis, g.Abwaerts, sp, letztesWort: vorne is null, vorab: vorab);
        var e = Einige();
        // Will einer weiter, während die anderen umkehren, schaut er sich an, wie es allein aussähe
        if (n > 1 && !g.Abwaerts && !ms[0][e.Plan].ZumZiel && Enumerable.Range(0, mit.Length).Any(k => ms[k][e.Wuensche[k].Nr].ZumZiel && !ps[k].Panik && !ps[k].Wesen.Hat(Wesen.Teamspieler | Wesen.Treu | Wesen.NieAllein)))
        {
            for (int k = 0; k < mit.Length; k++) ms[k] = ms[k].Append(Allein(g, b.Leute[mit[k]])).ToArray();
            e = Einige();
        }
        // Kehren sie nur um, weil einer krank ist, geht in einer geführten Gruppe nur er hinunter (FIX-16)
        if (!g.Abwaerts && e.Plan < b.Wahlen.Count && b.Wahlen[e.Plan].Was == Was.Umkehren && SchicktKrankeHinunter(g, b.Leute)) return;
        if (sp is { } selbst && FragtNach(g, b, e, mit, ps, ms, gr, selbst, fuehrer, wissen)) return;
        for (int k = 0; k < mit.Length; k++)
        {
            int wer = ps[k].Nummer; var warum = (("grund", (object?)Sorge(ps[k], e.Plan < ms[k].Count ? ms[k][e.Plan] : ms[k][0], ps)), ("was", (object?)ms[k][Math.Min(e.Plan, ms[k].Count - 1)].Art)); if (e.Wuensche[k].Art == Wunschart.MitBedenken) Melde(g, "berg.wird_zu_heiss", new[] { wer }).Mit(warum.Item1, warum.Item2);
            if (e.Haltungen[k] == Haltung.Murrt) Melde(g, "berg.murrt", new[] { wer }).Mit(warum.Item1, warum.Item2); else if (e.Haltungen[k] == Haltung.Widerspricht) Melde(g, "berg.widerspricht", new[] { wer }).Mit(warum.Item1, warum.Item2); else if (e.Haltungen[k] == Haltung.WeigertSich) Melde(g, "berg.weigert_sich", new[] { wer }).Mit(warum.Item1, warum.Item2);
        }
        if (e.Umgestimmt && fuehrer is not null) for (int k = 0; k < mit.Length; k++) if (e.Wuensche[k].Nr == e.Plan) { Melde(g, "berg.fuehrer_umgestimmt", new[] { fuehrer.Nummer, ps[k].Nummer }).Mit(("was", ms[k][e.Plan].Art)); break; }
        // P94: Weitergehen oder umkehren. ANNAHME: Nur wenn sie sich darüber nicht einig sind
        if (!g.Abwaerts && SchwererTag is not null && Enumerable.Range(0, mit.Length).Select(k => ms[k][e.Wuensche[k].Nr].ZumZiel).Distinct().Count() > 1) SchwererTag(g, Tourlage.WeiterOderUmkehren);
        // Wer wegen eines Hangs vor ihnen nicht weiterwollte, hat gewarnt, falls doch gegangen wird (LAWINEN L5 Punkt 8)
        g.Gewarnt = Array.Empty<int>(); if (n > 1 && b.Wahlen.Count > e.Plan && b.Wahlen[e.Plan].Was is Was.Weiter or Was.Schnell or Was.Haken or Was.Umweg or Was.Flasche or Was.Abstieg)
            g.Gewarnt = Enumerable.Range(0, mit.Length).Where(k => e.Wuensche[k].Nr is var w && w != e.Plan && w < b.Wahlen.Count && b.Wahlen[w].Was is Was.Umkehren or Was.Warten or Was.Biwak or Was.Pause && LawineVoraus(new[] { b.Leute[mit[k]] }, g.Weg, g.Stelle, Math.Min(g.Weg.Stellen.Count, g.Stelle + 20), g.Jetzt) >= E.R.KleinsteChance).Select(k => ps[k].Nummer).ToArray();
        LetzterBeschluss = e; Nachgesehen?.Invoke(new Beratung(g, b.Lage, ps, ms, gr, e));

        Entscheidung.Gruppenteil Teil(IReadOnlyList<int> wer, bool weiter)
        {
            var l = wer.Select(k => b.Leute[mit[k]]).ToArray(); double beste = 9, allein = 0, grenze = gr[wer[0]]; int w = weiter ? e.Plan : b.Wahlen.FindIndex(x => x.Was == Was.Umkehren);
            if (w >= 0 && w < b.Wahlen.Count) { beste = double.NegativeInfinity; foreach (int k in wer) beste = Math.Max(beste, ms[k][w].Summe ?? 9); }
            if (l.Length == 1) { var m = weiter ? Allein(g, l[0]) : AlleinZurueck(g, l[0]); allein = m is null ? 100 : E.Gefahr(ps[wer[0]], m); }
            return new(wer.Select(k => ps[k]).ToArray(), beste, allein, grenze);
        }
        bool seile = b.Leute.Count(l => l.Geher.Ausstattung.Hat(Bewegung.Teil.Seil)) >= 2 || !g.Auf.Stellen.Any(s => s.Klettern);
        var (art, plan, weiter, zurueck, _) = E.Aufloesen(ps, e, ms, Teil, seile, g.Abwaerts);
        if (ErstEinenAnderenWeg && art == Entscheidung.Trennung.AlleKehrenUm && !g.Abwaerts && FuerAlle(ps, ms, gr, e, fuehrer, g.Auftrag) is int gemeinsam) (art, plan) = (Entscheidung.Trennung.AlleZusammen, gemeinsam);
        switch (art)
        {
            case Entscheidung.Trennung.AlleKehrenUm: WeilSichWerWeigert = !g.Abwaerts && b.Wahlen[plan >= 0 && plan < b.Wahlen.Count ? plan : 0].Was == Was.Umkehren; Fuehre(g, b, b.Wahlen.FindIndex(x => x.Was == Was.Umkehren) is var u and >= 0 ? u : plan, "weigerung"); break;
            case Entscheidung.Trennung.Teilen:
                Melde(g, "berg.treffpunkt"); Melde(g, "berg.teilt_sich", new[] { ps[weiter[0]].Nummer, ps[zurueck[0]].Nummer }); if (weiter.Count == 1) Melde(g, "berg.allein_weiter", new[] { ps[weiter[0]].Nummer });
                var runter = Spalte(g, zurueck.Select(k => b.Leute[mit[k]]).Concat(b.Leute.Where((_, i) => !mit.Contains(i))).ToArray());
                if (g.Abwaerts) { runter.NeuEntscheiden = true; runter.Anlass = Lagenart.Abstieg; } else KehreUm(runter, Umkehrwort(b, ps[zurueck[0]], ms[zurueck[0]], ps)); if (plan < b.Wahlen.Count && b.Wahlen[plan].Was != Was.Umkehren) Fuehre(g, b, plan); else if (b.Wahlen.FindIndex(x => x.Was is Was.Weiter or Was.Haken) is var hin and >= 0) Fuehre(g, b, hin); else RedetNeu(g, Lagenart.NeueStelle); break;          // gab es zusammen kein Weiter, sieht er allein neu nach
            default: Fuehre(g, b, spieler is null ? Eilig(b, plan, ps, ms, gr) : plan); break;
        }
    }
    // ---- Uneinig (FIX-13, Fund 1) ----------------------------------------------------------------------------------------------------------------------

    /// <summary>Der Spieler will etwas anderes als die anderen, oder jemand weigert sich. Bis er antwortet, ist nichts beschlossen.</summary>
    /// <param name="Mit">Wer bei ihm bliebe, er selbst eingeschlossen.</param>
    /// <param name="Ihrer">Was die anderen tun, gemeinsam mit ihm oder ohne ihn.</param>
    /// <param name="Sicher">Kommen beide Teile heil weg? Sonst hat er jemanden zurückgelassen (P170).</param>
    private sealed record Uneinigkeit(Berggruppe G, Lagebild B, int Seine, int Ihrer, Mitglied Ich, IReadOnlyList<Mitglied> Mit, IReadOnlyList<Mitglied> Andere, bool Sicher);
    private Uneinigkeit? _uneins;

    /// <summary>
    /// Was der Spieler wählt, gilt für seine Figur immer. Wollen die anderen etwas anderes, oder weigert sich jemand, wird er gefragt, bevor sie sich trennen oder zusammen weitergehen. „Nur der Spieler darf trotzdem allein weiter“ (P170).
    /// </summary>
    private bool FragtNach(Berggruppe g, Lagebild b, Beschluss e, int[] mit, Person[] ps, IReadOnlyList<Moeglichkeit>[] ms, double[] gr, (Person Wer, int Nr) selbst, Person? fuehrer, double[] wissen)
    {
        int ich = Array.IndexOf(ps, selbst.Wer), seine = selbst.Nr; if (ps.Length < 2 || b.Wahlen[seine].Was == Was.Rufen) return false; var dagegen = new List<int>(); Moeglichkeit M(int k, int nr) => ms[k][nr];
        for (int k = 0; k < ps.Length; k++)
        {
            if (k == ich) continue; int will = e.Wuensche[k].Nr; if (will == seine) continue;
            // Ist seine Wahl der Plan, zählt nur, wer sich weigert. Setzen sich die anderen durch, bleibt bei ihm, wer trotzdem mitginge und nicht für ihren Plan war. Will er umkehren, kommt mit, wer sich nicht weigert, außer der Führer hat einen Auftrag
            if (e.Plan == seine ? e.Haltungen[k] == Haltung.WeigertSich : will == e.Plan && (b.Wahlen[seine].Was != Was.Umkehren || g.Auftrag && ReferenceEquals(ps[k], fuehrer)) || E.Mitgehen(ps[k], M(k, seine), gr[k], ps, new[] { selbst.Wer }, fuehrer, g.Auftrag) == Haltung.WeigertSich) dagegen.Add(k);
        }
        if (dagegen.Count == 0) { if (e.Plan == seine) return false; Fuehre(g, b, seine); return true; } int um = b.Wahlen.FindIndex(w => w.Was == Was.Umkehren);
        int ihrer = e.Plan != seine && e.Plan < b.Wahlen.Count ? e.Plan : FuerAlle(ps, ms, gr, e, fuehrer, g.Auftrag) is int alle && alle != seine ? alle : um >= 0 && um != seine ? um : e.Wuensche[dagegen[0]].Nr is var w0 && w0 < b.Wahlen.Count && w0 != seine ? w0 : -1; if (ihrer < 0) return false;
        // Wer benommen ist oder nicht mitredet, bleibt bei den anderen
        var weg = b.Leute.Where((_, i) => !mit.Contains(i)).Concat(dagegen.Select(k => b.Leute[mit[k]])).ToArray(); var dabei = b.Leute.Except(weg).ToArray(); double Beste(IEnumerable<int> wer, int nr) => wer.Select(k => M(k, nr).Summe ?? 9).DefaultIfEmpty(9).Max();
        var bei = Enumerable.Range(0, ps.Length).Except(dagegen).ToArray(); double Ihre() => dagegen.Count == 1 && weg.Length == 1 ? AlleinZurueck(g, weg[0]) is { } z ? E.Gefahr(ps[dagegen[0]], z) : 100 : 0;
        var (ja, _) = E.DarfTeilen(new[] { new Entscheidung.Gruppenteil(weg.Select(l => l.Jetzt(g.Jetzt)).ToArray(), Beste(dagegen, ihrer), Ihre(), gr[dagegen[0]]) }); double Allein_() => (b.Wahlen[seine].Was == Was.Umkehren || g.Abwaerts ? AlleinZurueck(g, b.Leute[mit[ich]]) : Geht(b.Wahlen[seine].Was) ? Allein(g, b.Leute[mit[ich]]) : null) is { } a ? E.Gefahr(ps[ich], a) : E.Gefahr(ps[ich], M(ich, seine));
        static bool Geht(Was w) => w is not (Was.Biwak or Was.Pause or Was.Warten or Was.Bleiben); double allein = dabei.Length == 1 ? Allein_() : E.Gefahr(ps[ich], M(ich, seine)), zusammen = E.Gefahr(ps[ich], M(ich, ihrer), ps);
        _uneins = new(g, b, seine, ihrer, b.Leute[mit[ich]], dabei, weg, ja); _offen = b; bool trenntSich = ja && allein <= gr[ich] - (dabei.Length == 1 ? E.R.AbstandNormal : 0);
        Moeglichkeit Als(int nr, Was art) => M(ich, nr) with { Art = art, Eigentlich = b.Wahlen[nr].Was, Allein = false };
        Frage = new Spielerfrage(g, Lagenart.Uneinig, b.Leute[mit[ich]], new[] { Als(ihrer, Was.MitDenAnderen), Als(seine, Was.Trennen) }, new[] { zusammen, allein }, gr[ich], new Wunsch(trenntSich ? 1 : 0, Wunschart.Gern, trenntSich ? allein : zusammen), Enumerable.Range(0, ps.Length).Where(k => k != ich).Select(k => (b.Leute[mit[k]], new Wunsch(dagegen.Contains(k) ? 0 : 1, Wunschart.Gern, 0))).ToArray());
        return true;
    }

    private void Trenne(Uneinigkeit u, bool trennen)
    {
        var (g, b) = (u.G, u.B); LetzterBeschluss = null;
        if (!trennen) { WeilSichWerWeigert = !g.Abwaerts && b.Wahlen[u.Ihrer].Was == Was.Umkehren; Fuehre(g, b, u.Ihrer, "weigerung"); return; }
        Melde(g, "berg.treffpunkt"); Melde(g, "berg.teilt_sich", new[] { u.Ich.Nummer, u.Andere[0].Nummer }); if (u.Mit.Count == 1 && !b.Wahlen[u.Seine].Was.Equals(Was.Umkehren) && !g.Abwaerts) Melde(g, "berg.allein_weiter", new[] { u.Ich.Nummer });
        var sie = Spalte(g, u.Andere.ToArray());
        if (!u.Sicher) foreach (var l in u.Andere.Where(l => l.Lebt)) { Melde(g, "berg.zurueckgelassen", new[] { u.Ich.Nummer, l.Nummer }).Mit(("hoffnung", true), ("lebt", true)); if (Rettung is { } r) { var z = r.Regeln.HatZurueckgelassen; r.Denkt?.Invoke(l.Nummer, u.Ich.Nummer, z.Vertrauen, z.Sympathie); r.Merkt?.Invoke(new(l.Nummer, u.Ich.Nummer, Kern.Notfall.Berganlassart.Zurueckgelassen)); } Erlebe(g, u.Ich, Erlebnis.Zurueckgelassen, 0, l); }
        Fuehre(sie, b, u.Ihrer); Fuehre(g, b, u.Seine);
    }

    /// <summary>Gegen die Uhr: Wollten sie von sich aus normal weiter oder rasten, gehen sie stattdessen schnell weiter, solange es keinem zu gefährlich ist. Was der Spieler selbst wählt, gilt.</summary>
    private int Eilig(Lagebild b, int plan, Person[] ps, IReadOnlyList<Moeglichkeit>[] ms, double[] grenzen)
    {
        if (!b.G.AufZeit || b.G.Abwaerts || plan < 0 || plan >= b.Wahlen.Count || b.Wahlen[plan].Was is not (Was.Weiter or Was.Pause)) return plan;
        foreach (var was in new[] { Was.Schnell, Was.Weiter }) { int i = b.Wahlen.FindIndex(w => w.Was == was); if (i >= 0 && i < ms[0].Count && Enumerable.Range(0, ps.Length).All(k => E.Gefahr(ps[k], ms[k][i], ps) <= grenzen[k])) return i; } return plan;
    }
    /// <summary>Jeder einzelne Unfall mit dem, was in den Ereignissen nicht steht, etwa ob das Seil gehalten hat (für die Szenen, S5.1).</summary>
    public Action<Berggruppe, Mitglied, Unfall>? Verunglueckt { get; set; }
    /// <summary>Wer mitlesen will, wie sie sich entscheiden, bekommt hier jede Beratung.</summary>
    public Action<Beratung>? Nachgesehen { get; set; }
    /// <summary>Sind sie zuletzt umgekehrt, weil sich einer weigerte und sie sich nicht teilen durften?</summary>
    public bool WeilSichWerWeigert { get; private set; }
    /// <summary>Worauf sich zuletzt eine Gruppe geeinigt hat, zum Nachsehen.</summary>
    public Beschluss? LetzterBeschluss { get; private set; }

    /// <summary>
    /// P341: Weigert sich einer und sie dürfen sich nicht teilen, nehmen sie zuerst etwas, wobei sich keiner weigert (Pause, Biwak, mit Haken statt frei). Aus heißt, alle kehren sofort um.
    /// </summary>
    public bool ErstEinenAnderenWeg { get; set; } = true;

    private int? FuerAlle(Person[] ps, IReadOnlyList<Moeglichkeit>[] ms, double[] gr, Beschluss e, Person? fuehrer, bool auftrag)
    {
        int? best = null; double wert = 0;
        for (int m = 0; m < ms[0].Count; m++)
        {
            if (m == e.Plan || !ms[0][m].ZumZiel || ms[0][m].Allein) continue;
            double schlimmste = 0; bool geht = true; for (int i = 0; i < ps.Length && geht; i++) { geht = e.Wuensche[i].Nr == m || E.Mitgehen(ps[i], ms[i][m], gr[i], ps, ps.Where((_, j) => e.Wuensche[j].Nr == m), fuehrer, auftrag) != Haltung.WeigertSich; schlimmste = Math.Max(schlimmste, E.Gefahr(ps[i], ms[i][m], ps) - gr[i]); }
            if (geht && (best is null || schlimmste < wert)) (best, wert) = (m, schlimmste);
        }
        return best;
    }

    /// <summary>Wie viel vom Rest der Strecke er kennt, 0 bis 1 (P168).</summary>
    private static double Wissen(Berggruppe g, Mitglied l)
    {
        if (l.Karte is not { } k) return 1; int n = 0, da = 0;
        for (int i = g.Stelle; i < g.Weg.Stellen.Count; i++) foreach (var x in g.Weg.Stellen[i].Glieder) { n++; if (!k.Grau(x.Feld)) da++; }
        return n == 0 ? 1 : (double)da / n;
    }

    private Moeglichkeit Allein(Berggruppe g, Mitglied l)
    {
        var x = V.Stueck(new[] { l }, g.Weg, g.Stelle, Technik.Ueblich, g.Jetzt, g.Abwaerts, g.Zelt); if (x is null) return new Moeglichkeit(Was.Allein) { Allein = true, Chance = 1, Summe = -9 };
        return new Moeglichkeit(Was.Allein) { Allein = true, Stunden = x.Stunden + g.Plan.StundenAb[x.Bis], Schritt = x.Stunden, Chance = x.Schlimm[0], Summe = x.Summe[0], Wetter = x.Wetter, Nacht = x.ImDunkeln, KeineRettung = KeineRettung(g.Weg.Stellen[x.Bis - 1].FeldBis), Rueckweg = Math.Min(LuftReicht(l, x.Stunden + LuftStunden(g, new[] { l }, l, g.Weg, x.Bis, g.Plan, !g.Abwaerts)), Math.Min(9, l.Koerper.Energie / Math.Max(.01, x.Energie[0] + (g.Abwaerts && x.Bis >= g.Weg.Stellen.Count ? 0 : x.Bis >= g.Weg.Stellen.Count ? BisSicherOben(g, new[] { l }, l) : BisSicher(g, new[] { l }, l, g.Weg, x.Bis))))) };
    }
    private Moeglichkeit? AlleinZurueck(Berggruppe g, Mitglied l)
    {
        var z = g.Abwaerts ? g.Weg : Rueckzug(g); int an = g.Abwaerts ? g.Stelle : g.Auf.Stellen.Count - g.Stelle; if (an >= z.Stellen.Count) return new Moeglichkeit(Was.Umkehren) { ZumZiel = false };
        return V.Stueck(new[] { l }, z, an, Technik.Ueblich, g.Jetzt, true, g.Zelt) is { } x ? new Moeglichkeit(Was.Umkehren) { ZumZiel = false, Chance = x.Schlimm[0], Summe = x.Summe[0], Wetter = x.Wetter, Nacht = x.ImDunkeln, KeineRettung = KeineRettung(z.Stellen[x.Bis - 1].FeldBis), Rueckweg = Math.Min(LuftReicht(l, x.Stunden + LuftStunden(g, new[] { l }, l, z, x.Bis, g.Abwaerts ? g.Plan : g.PlanZurueck!, false)), Math.Min(9, l.Koerper.Energie / Math.Max(.01, x.Energie[0]))) } : null;
    }

    /// <summary>Diese Leute gehen ab jetzt für sich.</summary>
    private Berggruppe Spalte(Berggruppe g, IReadOnlyList<Mitglied> leute)
    {
        // Ein Zelt ist für zwei (P69), dabei haben sie so viele, wie alle zusammen brauchen. Reicht das nach dem Trennen nicht für beide, bleibt es bei dem, der Hilfe braucht, sonst beim größeren Teil
        int lebend = g.Lebende.Count(), gehen = leute.Count(l => l.Lebt), bleiben = lebend - gehen; static int Zelte(int wieViele) => (wieViele + 1) / 2;
        bool fuerBeide = Zelte(gehen) + Zelte(bleiben) <= Zelte(lebend), nimmtZelt = g.Zelt && (fuerBeide || g.Not is null && gehen > bleiben); if (g.Zelt && nimmtZelt && !fuerBeide) g.ZeltDabei = false;
        var n = new Berggruppe { Auf = g.Auf, Ab = g.Ab, Art = g.Art, Auftrag = g.Auftrag, Leiter = g.Leiter, Beginn = g.Beginn, LosUm = g.LosUm, Bescheid = g.Bescheid, Funk = false, Zelt = nimmtZelt, Frei = g.Frei, Neuland = g.Neuland, Nachziehen = g.Nachziehen, NurHin = g.NurHin, NurHinunter = g.NurHinunter, Gipfeltag = g.Gipfeltag, SchautOben = g.SchautOben, KannBleiben = g.KannBleiben, Ortsfuehrer = g.Ortsfuehrer };
        // Was ausgemacht war und was sie zusammen erlebt haben, gilt für beide weiter (FIX-13, Fund 7). Der Funk und das Radio bleiben, wo sie sind
        (n.Umkehrzeit, n.UmkehrGefragt, n.HalbeRationen, n.AufZeit, n.MehrStunden, n.Mehrarbeit, n.PlanMal, n.ZuLangsam, n.WetterGewarnt, n.NaechteGeplant, n.AusGefragt) = (g.Umkehrzeit, g.UmkehrGefragt, g.HalbeRationen, g.AufZeit, g.MehrStunden, g.Mehrarbeit, g.PlanMal, g.ZuLangsam, g.WetterGewarnt, g.NaechteGeplant, g.AusGefragt);
        (n.DunkelGefragt, n.Zusammengebrochen, n.Warten, n.Hoehle, n.HoehleMisslang, n.Kletterten, n.Gebaut, n.KleineTag, n.KleineZahl, n.GewartetAn, n.KeinZurueck, n.SpurWeg, n.ToteBesprochen) = (g.DunkelGefragt, g.Zusammengebrochen, g.Warten, g.Hoehle, g.HoehleMisslang, g.Kletterten, g.Gebaut, g.KleineTag, g.KleineZahl, g.GewartetAn, g.KeinZurueck, g.SpurWeg, g.ToteBesprochen); if (g.Hochgezogen) n.Hochgezogen = true; n.UmsonstGerufen.AddRange(g.UmsonstGerufen);
        if (g.Medizin > 0) { n.Medizin = (int)Math.Round(g.Medizin * (double)leute.Count / Math.Max(1, g.Leute.Count), MidpointRounding.AwayFromZero); g.Medizin -= n.Medizin; }          // jeder behält, was er im Rucksack hat
        n.Nr = Gruppen.Count; n.Leute.AddRange(leute); foreach (var l in leute) g.Leute.Remove(l); g.Seile.Clear(); if (g.Fuehrer is { } f && leute.Contains(f)) { n.Fuehrer = f; g.Fuehrer = null; }
        foreach (var p in g.Nachtplan) n.Nachtplan[p.Key] = p.Value; n.Hinuntergegangen = g.Hinuntergegangen;
        n.Weg = g.Weg; n.Stelle = g.Stelle; n.Abwaerts = g.Abwaerts; n.Umgekehrt = g.Umgekehrt; n.ObenUm = g.ObenUm; n.Jetzt = g.Jetzt; n.TagFertig = g.TagFertig; n.LetztesWetter = g.LetztesWetter; n.PlanAuf = g.PlanAuf; n.PlanAb = g.PlanAb; n.PlanZurueck = g.PlanZurueck; n.Gut = g.Gut; n.Verirrt = g.Verirrt; n.VerirrtGemerkt = g.VerirrtGemerkt; g.Angesagt = null;          // wer sich trennt, sagt einander, wohin er geht
        Gesehen(n); Gesehen(g); n.LetzterKoerper = Koerperstand(n); g.LetzterKoerper = Koerperstand(g); Gruppen.Add(n); return n;
    }

    /// <summary>
    /// Der Weg zurück auf der eigenen Linie, von da aus, wo sie gerade stehen. Haben sie ein Pendel hinter sich, an dem kein Seil mehr hängt, geht es drüben gerade hinunter (P346). Der Plan dafür wird gleich mit gemacht.
    /// </summary>
    private Weg Rueckzug(Berggruppe g)
    {
        if (g.Umgekehrt) return g.Weg; if (!g.Auf.HatPendel) return g.Auf.Zurueck();
        var w = g.Auf.Zurueck(g.Stelle, _u.Fixseile.Liegt); if (!ReferenceEquals(g.PlanZurueck?.Weg, w)) { g.PlanZurueck = null; g.PlanZurueck = PlanHinunter(g, w, g.Gut); } return w;
    }
    /// <summary>Auf dem Rückweg ist das Seil am Pendel nicht mehr da. Dann seilen sie von hier gerade hinunter ab.</summary>
    private void OhnePendelseil(Berggruppe g)
    {
        if (!g.Abwaerts || !g.Umgekehrt || g.Naechste.Pendel is not { Zurueck: true } || _u.Fixseile.Liegt(g.Naechste)) return;
        g.Weg = g.Auf.Hinunter(g.Auf.Stellen.Count - 1 - g.Stelle); g.PlanZurueck = null; g.PlanZurueck = PlanHinunter(g, g.Weg, g.Gut); g.Seile.Clear();
    }

    private void KehreUm(Berggruppe g, string? grund = null)
    {
        Melde(g, "berg.umkehr", null, new object[] { OrtAn(g.Feld) }).Mit(("grund", grund), ("meter_weiter", (double)_g.Z[g.Auf.Stellen[^1].FeldBis] - _g.Z[g.Feld])); int an = g.Auf.Stellen.Count - g.Stelle;
        g.Weg = Rueckzug(g); g.Stelle = an; g.Abwaerts = true; g.Umgekehrt = true; g.Seile.Clear(); g.Technik = Technik.Ueblich; g.GefragtAn = -1; g.OhneFortschritt = 0; g.Verirrt = g.VerirrtGemerkt = false;      // zurück geht es auf der eigenen Spur
    }

    private void Biwakiere(Berggruppe g, Was was, double stunden) { Ruhe(g, stunden, was != Was.Pause); g.NeuEntscheiden = true; g.Anlass = g.WeissVerirrt ? Lagenart.Verirrt : g.Abwaerts ? Lagenart.Abstieg : was == Was.Pause ? Lagenart.Koerper : Lagenart.Wetter; if (was != Was.Pause) SetzeUmkehrzeit(g); }
    /// <summary>Sie tun, was beschlossen ist.</summary>
    private void Fuehre(Berggruppe g, Lagebild b, int nr, string? grund = null)
    {
        var w = b.Wahlen[nr]; g.GefragtAn = g.Stelle; if (g.Beben is not null && w.Was == Was.Umkehren) Verlauf.NachBebenHeim = true; g.Beben = null; var leute = g.Lebende.ToList(); if (leute.Count == 0) return;
        if (w.Was is Was.Weiter or Was.Schnell or Was.Haken or Was.Abstieg && g.Technik != w.Technik) foreach (var s in g.Seile) s.Fehlversuche = 0;
        switch (w.Was)
        {
            case Was.Umkehren: KehreUm(g, grund ?? Umkehrwort(b)); break;
            case Was.Umweg when g.Abwaerts:
                g.Angesagt ??= g.Linie.ToArray(); g.Ab = g.Weg = w.Neu!.Value.Weg; g.Stelle = 0; g.PlanAb = null; Plane(g, g.Gut); g.Seile.Clear(); g.Technik = Technik.Ueblich; g.GefragtAn = 0; Melde(g, "berg.anderer_abstieg").Mit(("weg", Linienkennung(g.Ab)), ("grund", Umkehrwort(b))); break;
            case Was.Umweg:
                Melde(g, "berg.umweg", new[] { leute[0].Nummer }).Mit(("grund", Umkehrwort(b)), ("weg", Linienkennung(w.Neu!.Value.Weg))); g.Angesagt ??= g.Linie.ToArray(); bool seilt = g.SeiltAb; bool schliefen = g.Nachtplan.Any(x => x.Key > g.Stelle && x.Value > 0); (g.Auf, g.Stelle) = w.Neu!.Value; g.Nachtplan.Clear(); g.Weg = g.Auf; if (seilt) { g.Ab = g.Auf.Abgeseilt(); g.PlanAb = null; } g.PlanAuf = g.PlanZurueck = null; g.Gedacht = null; Plane(g, g.Gut); /* auch auf dem neuen Weg schlafen sie, wo sie sich anpassen. Vorher gingen sie nach einem Umweg in einem Zug bis ganz oben (EICHEN-Q, Kilimandscharo) */ if (schliefen && Regie is null && !FragtSpieler(leute)) { PlaneNaechte(g); SetzeUmkehrzeit(g); } g.Seile.Clear(); g.Technik = Technik.Ueblich; g.GefragtAn = g.Stelle; break;
            case Was.Suchen:
                Arbeiten(g, leute, 1, Um(g.Feld, g.Jetzt)); leute = leute.Where(l => l.Lebt).ToList(); if (leute.Count == 0) { Vor(g, 1); break; }
                var wetter = Vorausschau.Grob(V.Lage(g.Feld, g.Jetzt)); bool nachts = V.Lage(g.Feld, g.Jetzt).Dunkel; double findet = leute.Max(l => E.R.FindetWeg(l.Koerper.Koennen(Faehigkeit.Orientierung), 8 * Wissen(g, l), 1, wetter, nachts)); Vor(g, 1);
                if (_w.Random() < findet) { g.Verirrt = g.VerirrtGemerkt = false; Melde(g, "berg.weg_gefunden", new[] { leute.MaxBy(l => l.Koerper.Koennen(Faehigkeit.Orientierung))!.Nummer }).Mit(("stunden", Irrzeit(g))); } else { g.NeuEntscheiden = true; g.Anlass = Lagenart.Verirrt; } break;
            case Was.Flasche: foreach (var l in leute) if (!l.Koerper.Flasche && l.HatLuft) Flasche(g, l); g.Technik = Technik.Ueblich; Gehe(g, leute); break;
            case Was.Weiterarbeiten:
                Arbeiten(g, leute, w.Stunden, Um(g.Feld, g.Jetzt)); Vor(g, w.Stunden); g.Mehrarbeit = true; g.NeuEntscheiden = true; g.Anlass = Lagenart.Abstieg; g.GefragtAn = -1; break;
            case Was.HierSchlafen:
                g.BleibtOben = true; g.Stand = Gruppenstand.AmZiel; Melde(g, "berg.lager_erreicht", null, new object[] { OrtAn(g.Feld), Uhr(g) }); foreach (var l in leute) Gemuet.InSicherheit(l.Koerper, l.Gemuet, g.Jetzt); break;
            case Was.Rufen:
                BeginneNot(g, leute.FirstOrDefault(l => l.Spieler) ?? leute[0], Kern.Notfall.Notart.SitzenFest); g.Not!.Tat = Kern.Notfall.Nothandlung.Signale; g.Not.Wieder = g.Jetzt.AddHours(Opferschritt(g, g.Not)); break;
            case Was.Bleiben:
                Ruhe(g, w.Stunden, false); g.NeuEntscheiden = true; g.Anlass = g.ObenUm is { } da && (g.Jetzt - da).TotalHours < GipfelStunden - .05 ? Lagenart.Gipfel : Lagenart.Abstieg; g.GefragtAn = -1; break;
            case Was.Warten or Was.Biwak or Was.Pause:
                g.Technik = Technik.Ueblich; if (w.Was == Was.Biwak) Melde(g, _g.Steil[g.Feld] >= 60 && _g.Lager[g.Feld] < 1 ? "berg.biwak_im_seil" : "berg.biwak", null, _g.Steil[g.Feld] >= 60 && _g.Lager[g.Feld] < 1 ? null : new object[] { OrtAn(g.Feld) });
                // Führt seine Figur und lohnt sich eine Höhle, fragt er vorher (FIX-15, F15)
                if (w.Was is Was.Biwak or Was.Warten && DarfKlein(leute) && (g.Fuehrer is null || g.Fuehrer.Spieler) && KannGraben(g, leute, g.Feld, w.Stunden)) { g.Klein = new(false, 0, 0, w.Stunden); g.NeuEntscheiden = false; break; }
                Biwakiere(g, w.Was, w.Stunden); break;
            default:
                if (w.Was == Was.Haken && g.Frei) { Melde(g, "berg.umgestellt_auf_haken", new[] { leute[0].Nummer }).Mit(("grund", Felsgrund(g, g.Naechste)), ("versuch", g.Seile.Count == 0 ? null : g.Seile.Max(s => s.Fehlversuche) is > 0 and var fv ? fv : null), ("wert", g.Naechste.Wert)); g.Hochgezogen = true; g.PlanAuf = null; Plane(g, g.Gut); }          // ab jetzt planen sie mit Haken
                g.Technik = w.Technik; Gehe(g, leute); break;
        }
    }
}
