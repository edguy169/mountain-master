namespace MountainMaster.Kern.Entscheiden;

/// <summary>Führt die Gruppe im Auftrag einer Expedition oder weil die Freunde ihn dazu gemacht haben?</summary>
public enum Gruppenart : byte { Freunde, Expedition, Bergfuehrer }

/// <summary>
/// Der Ablauf für alle Lagen am Berg (P170, Vorlage entscheiden.py): Jeder schätzt jede Möglichkeit, jeder hat einen Wunsch, die Gruppe einigt sich, und wer etwas anderes wollte, geht mit, murrt, widerspricht oder weigert sich.
/// Gewürfelt wird hier nichts, und nichts wird verändert.
/// </summary>
public sealed class Entscheidung
{
    public Entscheidungsregeln R { get; }
    public Entscheidung(Entscheidungsregeln regeln) { R = regeln; }

    // ---- Wie gefährlich, wie viel in Kauf --------------------------------------------------------------------------------------------------

    /// <summary>Wie gefährlich ihm das vorkommt, 0 bis 100.</summary>
    /// <param name="gruppe">Wer dabei ist. Geht es einem davon schlecht, macht das Sorgen.</param>
    public double Gefahr(Person p, Moeglichkeit m, IReadOnlyList<Person>? gruppe = null)
    {
        double g = R.Grundgefahr + R.Chance(m.Chance);
        if (m.Summe is double s) g += R.JePunktZuSchwer * Math.Max(0, -s) + R.JeFehlversuch * m.Fehlversuche;
        double hoff = p.Wesen.Hat(Wesen.Optimistisch) ? .85 : p.Wesen.Hat(Wesen.Pessimistisch) ? 1.15 : 1;
        g += hoff * (R.Wetter(m.Wetter) + R.Rueckweg(m.Rueckweg) + (m.Nacht ? R.Nacht : 0));
        int verletzt = Math.Max(p.Verletzt, m.KaltDanach.Erfroren);          // schwere Erfrierungen sind eine schwere Verletzung, auch wenn sie erst noch kommen (EICHEN-N Punkt 7)
        g += R.Verletzung(verletzt) + R.Kaelte(Math.Max(p.Kalt, m.KaltDanach.Kalt)) + R.Hoehe(Math.Max(p.Hoehenkrank, m.HoeheDanach)) + R.HoeheOben(m.KrankOben);
        double andere = 0;
        if (gruppe is not null) for (int i = 0; i < gruppe.Count; i++) if (!ReferenceEquals(gruppe[i], p)) andere = Math.Max(andere, R.Andere(gruppe[i].WieSchlimm));
        g += andere + (m.ReichtNicht ? R.ReichtNicht : 0) + (m.VorratKnapp ? R.VorratKnapp : 0) + (m.WegWeit ? R.WegWeit : 0);
        if (m.KeineRettung && p.Wesen.Hat(Wesen.Vorsichtig | Wesen.Aengstlich | Wesen.Verantwortungsbewusst)) g += R.KeineRettung;
        return Math.Min(100, g * R.Schlimmer(p.Energie, p.Verfassung, verletzt));
    }

    /// <summary>Was ihm daran am meisten Sorgen macht, mit denselben Punkten wie in <see cref="Gefahr"/>. Nur zum Erzählen, "geht_gut" heißt, nichts davon (TEXTWERTE).</summary>
    public string Sorge(Person p, Moeglichkeit m, IReadOnlyList<Person>? gruppe = null)
    {
        double andere = 0; if (gruppe is not null) for (int i = 0; i < gruppe.Count; i++) if (!ReferenceEquals(gruppe[i], p)) andere = Math.Max(andere, R.Andere(gruppe[i].WieSchlimm));
        string was = "geht_gut"; double beste = 0; void Zaehle(string w, double punkte) { if (punkte > beste) (was, beste) = (w, punkte); }
        Zaehle("gefaehrlich", R.Chance(m.Chance)); Zaehle("zu_schwer", m.Summe is double s ? R.JePunktZuSchwer * Math.Max(0, -s) + R.JeFehlversuch * m.Fehlversuche : 0); Zaehle("wetter", R.Wetter(m.Wetter)); Zaehle("kraft", Math.Max(R.Rueckweg(m.Rueckweg), p.Energie < 25 ? R.Rueckweg(1) : 0)); Zaehle("zu_spaet", m.Nacht ? R.Nacht : 0);
        Zaehle("unfall", R.Verletzung(p.Verletzt)); Zaehle("kaelte", R.Kaelte(Math.Max(p.Kalt, m.KaltDanach.Kalt)) + (m.KaltDanach.Erfroren > p.Verletzt ? R.Verletzung(m.KaltDanach.Erfroren) : 0)); Zaehle("krank", Math.Max(R.Hoehe(Math.Max(p.Hoehenkrank, m.HoeheDanach)), R.HoeheOben(m.KrankOben))); Zaehle("andere", andere); Zaehle("vorrat", (m.ReichtNicht ? R.ReichtNicht : 0) + (m.VorratKnapp ? R.VorratKnapp : 0)); Zaehle("weg_weit", m.WegWeit ? R.WegWeit : 0); return was;
    }
    /// <summary>Alle Wörter, die <see cref="Sorge"/> gibt.</summary>
    public static readonly string[] Sorgen = { "geht_gut", "gefaehrlich", "zu_schwer", "wetter", "kraft", "zu_spaet", "unfall", "kaelte", "krank", "andere", "vorrat", "weg_weit" };

    /// <summary>Wie viel Gefahr er für dieses Ziel in Kauf nimmt.</summary>
    public double Grenze(Person p, Zielumstand z)
    {
        double x = R.Ziel(z.Ziel); var w = p.Wesen;
        void Mal(Wesen e, bool gilt = true) { if (gilt && w.Hat(e)) x *= R.Grenze(e); }
        Mal(Wesen.Waghalsig); Mal(Wesen.Vorsichtig);
        bool gross = z.Ziel >= Zielgewicht.Gross; Mal(Wesen.Ehrgeizig, gross); Mal(Wesen.OhneEhrgeiz, gross);
        Mal(Wesen.Abenteuerlustig, z.Neuland); Mal(Wesen.Stur, z.MehrAlsHalb); Mal(Wesen.Wetteifernd, z.Rivale); Mal(Wesen.Stolz, z.Zuschauer);
        if (z.Zuschauer && w.Hat(Wesen.Bescheiden)) x *= R.BescheidenVorAnderen;
        if (z.NachScheitern && w.Hat(Wesen.Unsicher)) x *= R.UnsicherGescheitert;
        return Math.Min(R.Deckel, x * z.Familie);
    }

    /// <summary>Wer in dieser Lage mehr wagt, sichert auch knapper, mit denselben Werten wie bei der Grenze (FIX-15 B, Fund 31). Waghalsige und Vorsichtige sind das immer.</summary>
    public double Sicherungsmut(Wesen w, Zielgewicht ziel, bool neuland, bool mehrAlsHalb)
    {
        double x = 1; void Mal(Wesen e, bool gilt) { if (gilt && w.Hat(e)) x *= R.Grenze(e); }
        Mal(Wesen.Ehrgeizig, ziel >= Zielgewicht.Gross); Mal(Wesen.Abenteuerlustig, neuland); Mal(Wesen.Stur, mehrAlsHalb); return x;
    }

    /// <summary>So viele Punkte unter seiner Grenze muss etwas liegen, damit er sich wohlfühlt.</summary>
    public double Abstand(Person p) => p.Wesen.Hat(Wesen.Entschlossen) ? R.AbstandEntschlossen : p.Wesen.Hat(Wesen.Unentschlossen) ? R.AbstandUnentschlossen : R.AbstandNormal;

    /// <summary>Das macht kein anderer Kletterer freiwillig, egal wie er ist. Der Spieler darf es trotzdem.</summary>
    public bool Verboten(Person p, Moeglichkeit m)
    {
        if (m.Allein && p.Wesen.Hat(Wesen.NieAllein)) return true;
        if (!m.ZumZiel || m.Art is Was.Warten or Was.Biwak or Was.Pause) return false;
        return m.Wetter is Bergwetter.Sturm or Bergwetter.Gewitter || p.Verfassung < R.VerfassungNurRunter || p.Verletzt >= 3 || p.Schock || p.Panik || m.Rueckweg < R.RueckwegSicherNicht || m.Summe is double s && s <= -R.ZuSchwerAb;
    }

    private static bool Wartet(Was a) => a is Was.Warten or Was.Biwak or Was.Pause;

    /// <summary>Was er am liebsten täte.</summary>
    public Wunsch Will(Person p, IReadOnlyList<Moeglichkeit> alle, double grenze, IReadOnlyList<Person>? gruppe = null, bool abstieg = false, int ohne = -1)
    {
        double ab = Abstand(p); int n = alle.Count; Span<double> g = n <= 32 ? stackalloc double[n] : new double[n];
        for (int i = 0; i < n; i++) g[i] = i == ohne ? double.PositiveInfinity : Gefahr(p, alle[i], gruppe);
        // Kleiner heißt besser: erst die eine Zahl, bei Gleichstand die andere, dann die Reihenfolge
        if (abstieg)
        {
            // Hinunter gibt es kein Umkehren
            int b = -1; for (int i = 0; i < n; i++) if (i != ohne && g[i] <= grenze - ab && (b < 0 || Vor(alle[i].Stunden, g[i], alle[b].Stunden, g[b]))) b = i;
            if (b >= 0) return new(b, Wunschart.Gern, g[b]);
            for (int i = 0; i < n; i++) if (i != ohne && (b < 0 || g[i] < g[b])) b = i;
            return new(b, Wunschart.NichtsAnderes, g[b]);
        }
        Span<bool> hin = n <= 32 ? stackalloc bool[n] : new bool[n];
        for (int i = 0; i < n; i++) hin[i] = i != ohne && alle[i] is { ZumZiel: true, Allein: false, Stilbruch: false } && !Verboten(p, alle[i]);
        // 1 das Schnellste, bei dem er sich wohlfühlt. Ungeduldige warten nicht, Starre nehmen nur den geplanten Weg
        int best = -1;
        for (int i = 0; i < n; i++)
            if (hin[i] && g[i] <= grenze - ab && !(Wartet(alle[i].Art) && p.Wesen.Hat(Wesen.Ungeduldig)) && !(alle[i].Art is Was.Umweg or Was.Haken && p.Wesen.Hat(Wesen.Starr)) && (best < 0 || Vor(alle[i].Stunden, g[i], alle[best].Stunden, g[best]))) best = i;
        if (best >= 0) return new(best, Wunschart.Gern, g[best]);
        // 2 sonst das Ungefährlichste, das noch zum Ziel führt, wenn es gerade noch geht
        for (int i = 0; i < n; i++) if (hin[i] && !Wartet(alle[i].Art) && (best < 0 || Vor(g[i], alle[i].Stunden, g[best], alle[best].Stunden))) best = i;
        if (best >= 0 && g[best] <= grenze) return new(best, Wunschart.MitBedenken, g[best]);
        // 3 sonst warten, wenn es hilft
        best = -1;
        for (int i = 0; i < n; i++) if (hin[i] && Wartet(alle[i].Art) && g[i] <= grenze && (best < 0 || Vor(alle[i].Stunden, g[i], alle[best].Stunden, g[best]))) best = i;
        if (best >= 0) return new(best, Wunschart.Wartet, g[best]);
        // 4 sonst das Ungefährlichste von allem, auch Haken oder Flasche, die er eigentlich nicht wollte
        for (int i = 0; i < n; i++) if (i != ohne && !alle[i].Allein && !Verboten(p, alle[i]) && (best < 0 || Vor(g[i], alle[i].ZumZiel ? 1 : 0, g[best], alle[best].ZumZiel ? 1 : 0))) best = i;
        // Ist gar nichts erlaubt, bleibt das Ungefährlichste
        if (best < 0) for (int i = 0; i < n; i++) if (i != ohne && (best < 0 || g[i] < g[best])) best = i;
        return new(best, alle[best].ZumZiel ? Wunschart.Notloesung : Wunschart.KehrtUm, g[best]);

        static bool Vor(double a, double a2, double b, double b2) => a < b || a == b && a2 < b2;
    }

    // ---- Was die Gruppe macht ---------------------------------------------------------------------------------------------------------------

    /// <summary>Wie viel zählt, was er sagt.</summary>
    /// <param name="rolle">Passt seine Rolle zu dieser Lage?</param>
    /// <param name="wissen">Wie viel von der Strecke er kennt, 0 bis 1 (P168).</param>
    public double Stimme(Person p, IReadOnlyList<Person> gruppe, Lagenart lage, Person? fuehrer = null, Gruppenart art = Gruppenart.Freunde, bool rolle = false, double wissen = 1, bool eis = false)
    {
        double v = 0; int an = 0; for (int i = 0; i < gruppe.Count; i++) if (!ReferenceEquals(gruppe[i], p)) { v += gruppe[i].Vertrauen(p); an++; }
        double s = R.StimmeKoennen * R.Koennen(lage, f => p[f], eis) / 10 + R.StimmeFuehrung * p[Faehigkeit.Fuehrung] / 10 + R.StimmeWissen * wissen;
        s += R.StimmeVertrauen * (an > 0 ? v / an / 100 : .5);
        if (ReferenceEquals(fuehrer, p)) s += art == Gruppenart.Freunde ? R.StimmeFuehrerFreunde : R.StimmeFuehrerExpedition;
        if (rolle) s += R.StimmeRolle;
        return s * R.StimmeNach(p.Energie) * R.StimmeNach(p.Verfassung);
    }

    /// <summary>Wie weit er den anderen folgt, obwohl er es selbst anders sieht.</summary>
    /// <param name="fuer">Die Leute, die dafür sind.</param>
    public double Zuschlag(Person p, IEnumerable<Person> fuer, Person? fuehrer = null, bool auftrag = false)
    {
        double v = 0; int n = 0; Person? wort = null;
        foreach (var o in fuer)
        {
            if (ReferenceEquals(o, p)) continue;
            v += p.Vertrauen(o); n++;
            if (ReferenceEquals(o, fuehrer)) wort = o; else if (!ReferenceEquals(wort, fuehrer) || wort is null) if (wort is null || o[Faehigkeit.Fuehrung] > wort[Faehigkeit.Fuehrung]) wort = o;
        }
        if (n == 0) return 0;
        double z = (v / n - 50) / R.VertrauenJe + (wort![Faehigkeit.Fuehrung] - 5) * R.FuehrungJe;
        if (wort.Wesen.Hat(Wesen.GeborenerAnfuehrer)) z += R.Mitgehen(Wesen.GeborenerAnfuehrer);
        if (auftrag) z += R.Auftrag * (p.Wesen.Hat(Wesen.Verantwortungsbewusst) ? 2 : p.Wesen.Hat(Wesen.Verantwortungslos) ? 0 : 1);
        foreach (var e in new[] { Wesen.Unabhaengig, Wesen.Unsicher, Wesen.Selbstsicher }) if (p.Wesen.Hat(e)) z += R.Mitgehen(e);
        return z;
    }

    /// <summary>Geht er bei einem Plan mit, den er nicht wollte?</summary>
    public Haltung Mitgehen(Person p, Moeglichkeit plan, double grenze, IReadOnlyList<Person> gruppe, IEnumerable<Person> fuer, Person? fuehrer = null, bool auftrag = false)
    {
        if (Verboten(p, plan)) return Haltung.WeigertSich;
        double a = grenze - Gefahr(p, plan, gruppe) + Zuschlag(p, fuer, fuehrer, auftrag);
        return a >= R.Murrt ? Haltung.GehtMit : a >= R.Widerspricht ? Haltung.Murrt : a >= R.Weigert ? p.Wesen.Hat(Wesen.Konfliktscheu) ? Haltung.Murrt : Haltung.Widerspricht : Haltung.WeigertSich;
    }

    /// <summary>
    /// Die Gruppe einigt sich. Ohne Führer zählen alle Stimmen zusammen. Ein Führer hat das letzte Wort, lässt sich aber umstimmen, wenn jemand dagegen ist, der mehr Gewicht hat.
    /// </summary>
    /// <param name="moeglich">Je Person dieselben Möglichkeiten in derselben Reihenfolge, aus ihrer Sicht.</param>
    /// <param name="spieler">Was der Spieler gewählt hat. Führt er, gilt seine Wahl als Plan.</param>
    /// <param name="letztesWort">Falsch, wenn der Führer nur die Punkte bekommt und abgestimmt wird (P182).</param>
    /// <param name="vorab">Je Person, was sie sowieso will, etwa weil sie sich an die ausgemachte Umkehrzeit hält (P177).</param>
    /// <param name="rolle">Wessen Rolle zu dieser Lage passt.</param>
    /// <param name="wissen">Je Person, wie viel der Strecke sie kennt.</param>
    public Beschluss Einigen(IReadOnlyList<Person> gruppe, IReadOnlyList<IReadOnlyList<Moeglichkeit>> moeglich, IReadOnlyList<double> grenzen, Lagenart lage, Person? fuehrer = null, Gruppenart art = Gruppenart.Freunde, Person? rolle = null,
        IReadOnlyList<double>? wissen = null, bool auftrag = false, bool eis = false, bool abstieg = false, (Person Wer, int Nr)? spieler = null, bool letztesWort = true, IReadOnlyList<int?>? vorab = null)
    {
        int n = gruppe.Count, plan = -1; var w = new Wunsch[n]; var st = new double[n]; var punkte = new Dictionary<int, double>(); bool umgestimmt = false;
        for (int i = 0; i < n; i++)
        {
            var p = gruppe[i];
            if (spieler is { } s && ReferenceEquals(s.Wer, p)) w[i] = new(s.Nr, Wunschart.Spieler, 0);
            else if (vorab?[i] is int schon) w[i] = new(schon, Wunschart.Gern, Gefahr(p, moeglich[i][schon], gruppe));
            else
            {
                w[i] = Will(p, moeglich[i], grenzen[i], gruppe, abstieg);
                // Ein guter Führer rechnet mit dem, der am schlechtesten dran ist
                if (ReferenceEquals(p, fuehrer) && !p.Wesen.Hat(Wesen.Egoistisch | Wesen.Verantwortungslos) && moeglich[i][w[i].Nr].ZumZiel)
                {
                    bool nein = false; for (int j = 0; j < n && !nein; j++) nein = Verboten(gruppe[j], moeglich[j][w[i].Nr]);
                    if (nein && moeglich[i].Count > 1) w[i] = Will(p, moeglich[i], grenzen[i], gruppe, abstieg, w[i].Nr);
                }
            }
            st[i] = Stimme(p, gruppe, lage, fuehrer, art, ReferenceEquals(p, rolle), wissen?[i] ?? 1, eis);
            punkte[w[i].Nr] = punkte.GetValueOrDefault(w[i].Nr) + st[i];
        }
        foreach (var (nr, x) in punkte) if (plan < 0 || x > punkte[plan] || x == punkte[plan] && nr < plan) plan = nr;
        int f = -1; for (int i = 0; i < n; i++) if (ReferenceEquals(gruppe[i], fuehrer)) f = i;
        if (f >= 0 && spieler is { } sp && ReferenceEquals(sp.Wer, fuehrer)) plan = sp.Nr;
        else if (f >= 0 && art == Gruppenart.Bergfuehrer) plan = w[f].Nr;                   // ein Bergführer mit Gästen entscheidet allein
        else if (f >= 0 && letztesWort)
        {
            double bestes = st[f] + R.Umstimmen(fuehrer!.Wesen); plan = w[f].Nr;
            foreach (int nr in punkte.Keys)
            {
                if (nr == w[f].Nr) continue;
                double max = 0; int dafuer = 0; for (int i = 0; i < n; i++) if (w[i].Nr == nr) { max = Math.Max(max, st[i]); dafuer++; }
                double z = max + Math.Min(R.UmstimmenHoechstens, R.UmstimmenJeWeitere * (dafuer - 1));
                if (z > bestes) { bestes = z; plan = nr; }
            }
            umgestimmt = plan != w[f].Nr;
        }
        var fuer = new List<Person>(n); for (int i = 0; i < n; i++) if (w[i].Nr == plan) fuer.Add(gruppe[i]);
        var haltung = new Haltung[n];
        for (int i = 0; i < n; i++)
        {
            var p = gruppe[i];
            if (w[i].Nr == plan || spieler is { } s && ReferenceEquals(s.Wer, p)) continue;
            var m = moeglich[i][plan];
            if (!m.ZumZiel && moeglich[i][w[i].Nr].ZumZiel)
            {
                // Er wollte weiter, die anderen wollen zurück. Allein geht er nur, wenn er sich auch allein wohlfühlt und die anderen ihn nicht halten
                Moeglichkeit? al = null; foreach (var x in moeglich[i]) if (x.Allein) { al = x; break; }
                bool los = al is not null && !Verboten(p, al) && !p.Wesen.Hat(Wesen.Teamspieler | Wesen.Treu) && grenzen[i] - Gefahr(p, al) - R.AbstandNormal - Math.Max(0, Zuschlag(p, fuer, fuehrer, auftrag)) > 0;
                haltung[i] = los ? Haltung.GehtAlleinWeiter : Haltung.KehrtMitUm;
            }
            else haltung[i] = Mitgehen(p, m, grenzen[i], gruppe, fuer, fuehrer, auftrag);
        }
        return new Beschluss(plan, w, haltung, punkte, umgestimmt);
    }

    // ---- Teilen (P170, Aufteilen) --------------------------------------------------------------------------------------------------------------

    /// <summary>Ein Teil einer Gruppe, die sich trennen will.</summary>
    /// <param name="SummeBester">Summe des Besten an der schwersten Stelle seines Wegs.</param>
    /// <param name="AlleinGefahr">Wie gefährlich es dem Einzelnen allein vorkommt, wenn er allein geht.</param>
    /// <param name="Sicher">Bleibt er in einer Hütte oder einem Lager?</param>
    public readonly record struct Gruppenteil(IReadOnlyList<Person> Leute, double SummeBester = 9, double AlleinGefahr = 0, double Grenze = 0, bool Sicher = false);

    public enum Teilengrund : byte { Keiner, KrankerOhneHilfe, AlleinZuGefaehrlich, KeinerKannVorsteigen, AusruestungReichtNicht }

    /// <summary>Geteilt wird nur, wenn beide Teile heil wegkommen.</summary>
    public (bool Ja, Teilengrund Grund) DarfTeilen(IEnumerable<Gruppenteil> teile, bool sachenReichen = true)
    {
        foreach (var t in teile)
        {
            int krank = t.Leute.Count(p => Math.Max(p.Verletzt, Math.Max(p.Hoehenkrank, p.Kalt)) >= 2);
            if (krank > 0 && krank == t.Leute.Count && !t.Sicher) return (false, Teilengrund.KrankerOhneHilfe);
            if (t.Leute.Count == 1 && !t.Sicher && t.AlleinGefahr > t.Grenze - R.AbstandNormal) return (false, Teilengrund.AlleinZuGefaehrlich);
            if (t.SummeBester < 0 && !t.Sicher) return (false, Teilengrund.KeinerKannVorsteigen);
        }
        return sachenReichen ? (true, Teilengrund.Keiner) : (false, Teilengrund.AusruestungReichtNicht);
    }

    public enum Trennung : byte { AlleZusammen, Teilen, AlleKehrenUm, ZusammenDasUngefaehrlichste }

    /// <summary>
    /// Nach <see cref="Einigen"/>: Weigert sich jemand oder will allein weiter, wird geteilt, wenn beide Teile heil wegkommen. Sonst kehren alle um.
    /// Im Abstieg, oder wenn er gerade das Umkehren nicht will, nehmen alle zusammen das Ungefährlichste, so wie er es schätzt.
    /// </summary>
    public (Trennung Art, int Plan, IReadOnlyList<int> Weiter, IReadOnlyList<int> Zurueck, Teilengrund Grund) Aufloesen(IReadOnlyList<Person> gruppe, Beschluss b, IReadOnlyList<IReadOnlyList<Moeglichkeit>> moeglich, Func<IReadOnlyList<int>, bool, Gruppenteil> teil, bool sachenReichen = true, bool abstieg = false)
    {
        var alle = Enumerable.Range(0, gruppe.Count).ToArray(); var weg = alle.Where(i => b.Haltungen[i] == Haltung.WeigertSich).ToArray(); var allein = alle.Where(i => b.Haltungen[i] == Haltung.GehtAlleinWeiter).ToArray();
        if (weg.Length == 0 && allein.Length == 0) return (Trennung.AlleZusammen, b.Plan, alle, Array.Empty<int>(), Teilengrund.Keiner);
        var weiter = weg.Length > 0 ? alle.Except(weg).ToArray() : allein; var zurueck = weg.Length > 0 ? weg : alle.Except(allein).ToArray();
        var grund = Teilengrund.Keiner;
        if (weiter.Length > 0 && zurueck.Length > 0) { (bool ja, grund) = DarfTeilen(new[] { teil(weiter, true), teil(zurueck, false) }, sachenReichen); if (ja) return (Trennung.Teilen, b.Plan, weiter, zurueck, grund); }
        // Gibt es hier gerade kein Zurück, bleiben sie zusammen und nehmen das Ungefährlichste, auch wenn sich einer weigert (FIX-7, vorher Absturz)
        int um = -1; for (int i = 0; i < moeglich[0].Count; i++) if (moeglich[0][i].Art == Was.Umkehren) { um = i; break; }
        if (weg.Length > 0 && (abstieg || um < 0 || !moeglich[weg[0]][b.Plan].ZumZiel))
        {
            var p = gruppe[weg[0]]; var ms = moeglich[weg[0]]; int best = -1; double g = 0;
            for (int i = 0; i < ms.Count; i++) if (!ms[i].Allein && Gefahr(p, ms[i], gruppe) is var x && (best < 0 || x < g)) (best, g) = (i, x);
            return (Trennung.ZusammenDasUngefaehrlichste, best, alle, Array.Empty<int>(), grund);
        }
        return um < 0 ? (Trennung.AlleZusammen, b.Plan, alle, Array.Empty<int>(), grund) : (Trennung.AlleKehrenUm, um, Array.Empty<int>(), alle, grund);
    }

    // ---- Helfen (P170) ---------------------------------------------------------------------------------------------------------------------------

    /// <summary>Wie viel er in Kauf nimmt, um jemandem zu helfen.</summary>
    public double GrenzeRettung(Person p, Naehe naehe, Zielgewicht ziel, HilfeAussicht aussicht = HilfeAussicht.Gut)
    {
        bool nah = naehe >= Naehe.Team; double m = R.Helfen(p.Wesen, nah);
        if (nah) { if (p.Wesen.Hat(Wesen.Aufopfernd | Wesen.Treu)) return 100; }
        else { if (p.Wesen.Hat(Wesen.Waghalsig)) m *= R.Grenze(Wesen.Waghalsig); if (p.Wesen.Hat(Wesen.Vorsichtig)) m *= R.Grenze(Wesen.Vorsichtig); }
        return Math.Min(100, R.Rettung(naehe) * m - R.RettungAbzug(naehe, ziel) - (aussicht == HilfeAussicht.Gering ? R.RettungGering(naehe) : 0));
    }

    /// <summary>
    /// Er tut das Wirksamste, was er sich traut. Gibt die Nummer aus <paramref name="formen"/> (das Wirksamste zuerst), -1 heißt, er ruft Hilfe, das geht immer.
    /// </summary>
    public int Hilft(Person p, Naehe naehe, Zielgewicht ziel, IReadOnlyList<Moeglichkeit> formen, HilfeAussicht aussicht = HilfeAussicht.Gut, IReadOnlyList<Person>? gruppe = null)
    {
        double gr = GrenzeRettung(p, naehe, ziel, aussicht);
        for (int i = 0; i < formen.Count; i++) if (Gefahr(p, formen[i], gruppe) <= gr) return i;
        return -1;
    }

    /// <summary>Es gibt keine Aussicht mehr. Bleibt er bei ihm, bis er tot ist?</summary>
    public bool BleibtBeiIhm(Person p, Naehe naehe, Zielgewicht ziel, Moeglichkeit bleiben, IReadOnlyList<Person>? gruppe = null) =>
        naehe >= Naehe.Team && Gefahr(p, bleiben, gruppe) <= R.DableibenAnteil * GrenzeRettung(p, naehe, ziel);

    /// <summary>Schafft man es, solange er noch durchhält? Reicht es nur für die Hälfte des Wegs, ist die Aussicht gering, darunter gibt es keine.</summary>
    public static HilfeAussicht Aussicht(double haeltStunden, double brauchtStunden) => haeltStunden >= brauchtStunden ? HilfeAussicht.Gut : haeltStunden >= brauchtStunden / 2 ? HilfeAussicht.Gering : HilfeAussicht.Keine;

    // ---- Zusammenschließen (P170, P285) ------------------------------------------------------------------------------------------------------------

    /// <summary>Was ein Führer davon hat, mit der anderen Gruppe zu gehen.</summary>
    /// <param name="TempoDerAnderen">Tempo der anderen gegenüber dem eigenen.</param>
    /// <param name="IhrSchwaechster">Summe ihres Schwächsten an der schwersten Stelle.</param>
    public readonly record struct Anschluss(double GefahrAllein, double GefahrZusammen, double Grenze, double TempoDerAnderen = 1, double IhrSchwaechster = 0, Naehe Naehe = Naehe.Fremder, Zielgewicht Ziel = Zielgewicht.Normal);

    /// <summary>Wollen beide Führer zusammen gehen? Kommt eine Gruppe allein nicht mehr heil weg, ist es Hilfe, und es zählt nur, wie viel die andere dafür in Kauf nimmt.</summary>
    /// <param name="konkurrenten">Wollen beide als Erste dasselbe (P285)? Dann rechnet <see cref="Punkte"/> der Regel für ein unbestiegenes Ziel, hier heißt es nein.</param>
    public (bool A, bool B) Zusammen(Person a, Person b, Anschluss vonA, Anschluss vonB, bool konkurrenten = false)
    {
        bool Will(Person p, Person o, Anschluss s, Anschluss andere)
        {
            if (andere.GefahrAllein > andere.Grenze) return s.GefahrZusammen <= GrenzeRettung(p, s.Naehe, s.Ziel);
            if (konkurrenten || p.Vertrauen(o) < (p.Wesen.Hat(Wesen.Misstrauisch) ? 40 : 30)) return false;
            // Teamspieler und Treue bleiben beim Schwächeren, ein langsameres Tempo ist für sie kein Grund zum Nein (EICHEN-F, Auftraggeber)
            if (s.TempoDerAnderen < .8 && !p.Wesen.Hat(Wesen.Teamspieler | Wesen.Treu) || s.IhrSchwaechster <= -2) return false;
            return s.GefahrAllein - s.GefahrZusammen + (p.Vertrauen(o) - 50) / 5 - (p.Wesen.Hat(Wesen.Unabhaengig) ? 5 : 0) + (p.Wesen.Hat(Wesen.Gesellig | Wesen.Teamspieler) ? 5 : 0) >= 5;
        }
        return (Will(a, b, vonA, vonB) || vonA.GefahrAllein > vonA.Grenze, Will(b, a, vonB, vonA) || vonB.GefahrAllein > vonB.Grenze);
    }
}
