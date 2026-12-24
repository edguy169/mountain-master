using MountainMaster.Kern;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Leiten;
using MountainMaster.Tests.Entscheiden;
using MountainMaster.Kern.Welt;
using MountainMaster.Tests.Welt;

namespace MountainMaster.Tests.Leiten;

/// <summary>S4.2: Expedition planen, Runden zum Anpassen, Leute einteilen. Zahlen aus den Tabellen im Konzept.</summary>
public static class ExpeditionTests
{
    private static Akklimatisierungsplaner Akk => new(JahrTests.Daten["expedition"], KoerperHilfe.Regeln);
    public static readonly Lazy<Expeditionsplaner> Planer = new(() => new Expeditionsplaner(KletterHilfe.Kern.Lagerplaner, LagerplanProbe.A.Value, Akk, new Gipfelwahl(JahrTests.Daten["expedition"]), Umkehrtouren.L.Value));

    /// <summary>Everest-Südseite wie in verfahren/spiel/lagerplan/planer.py: alle 50 m ein guter Platz, außer im Eisbruch und in der Lhotse-Flanke.</summary>
    public static Bergprofil Everest(double tempo = 5, bool flasche = true, double basis = 5300, double gipfel = 8850, double gelaende = 1.3, Gipfelgelaende oben = Gipfelgelaende.SteilOderUnbekannt, double[]? nur = null, params (double Von, double Bis)[] kein)
    {
        if (nur is null && kein.Length == 0 && basis == 5300) kein = new[] { (5500.0, 5950.0), (6700, 7200) };
        var h = new List<double> { basis }; if (nur is not null) h.AddRange(nur); else for (double x = basis + 50; x < gipfel - 50; x += 50) h.Add(x); var pl = h.Select((x, i) => new Platzangebot(i, x, kein.Any(k => x > k.Von && x < k.Bis) ? 0 : 3, true, true, x > 6450 && basis == 5300)).ToList();
        double Zeit(double v, double a, double b, double last, bool o2) => EverestTests.Stunden(v, a, b, 0, o2) * gelaende * last * 1.15;
        return new Bergprofil(pl, (a, b) => Zeit(tempo, h[a], h[b], 1.17, false), (a, b) => LagerplanProbe.Stunden(tempo, h[a], h[b], gelaende), a => Zeit(tempo, h[a], gipfel, 1, flasche) + Zeit(tempo, gipfel, h[a], 1, flasche), oben);
    }
    public static List<Expeditionsmitglied> Team(int kletterer, int traeger, Zufall w, int koennen = 5, Zielgewicht ziel = Zielgewicht.Gross, params Wesen[] leiter)
    {
        var l = new List<Expeditionsmitglied>();
        for (int i = 0; i < kletterer + traeger; i++)
        {
            var k = KoerperHilfe.Mensch(koennen); k.Nummer = i + 1; for (int f = 0; f < 10; f++) k[(Faehigkeit)f] = (int)Math.Clamp(koennen + w.RandInt(-1, 1), 1, 10); if (i == 0) k[Faehigkeit.Fuehrung] = 6;
            var p = new Person(k.Koennen.Select(x => (double)x).ToArray()) { Nummer = k.Nummer, Wesen = i == 0 && leiter.Length > 0 ? leiter[0] : Wesen.Keines }; l.Add(new Expeditionsmitglied(p, k, i >= kletterer, 4 - k[Faehigkeit.Eis], ziel, Leiter: i == 0));
        }
        return l;
    }

    [Pruefung]
    public static void Der_grobe_Plan()
    {
        foreach (var (kl, tr) in new[] { (4, 0), (8, 4), (12, 20), (19, 37) }) foreach (var wesen in new[] { Wesen.Keines, Wesen.Waghalsig, Wesen.Vorsichtig })
        {
            var t = Team(kl, tr, new Zufall(1), 5, Zielgewicht.Gross, wesen); var uhr = System.Diagnostics.Stopwatch.StartNew(); var p = Planer.Value.Plane(t[0].Person, t, Everest(), 1963, true)!;
            Console.WriteLine($"       Everest {kl}+{tr} {wesen}: {p.Zahl}, Lager {string.Join(" ", p.Hoehen)}, groß {p.Gross + 1}, {p.Kg:0} kg, Gipfel {p.Gipfelgruppen} mal {p.Gipfelgruppe}, Aufbau {p.Aufbau.Mitte} ({p.Aufbau.Von} bis {p.Aufbau.Bis}), Runden {p.RundenTage}, alles {p.Tage:0} Tage, zu schwach für die Höhe {p.ZuWenigHoehe.Count}, {uhr.ElapsedMilliseconds} ms; " + string.Join(", ", p.Leute.GroupBy(l => (l.Rolle, l.Gruppe)).OrderBy(g => g.Key).Select(g => $"{g.Key.Rolle} {g.Key.Gruppe + 1}: {g.Count()}")));
        }
        foreach (var (n, b, g, kl) in new[] { ("7.000er", 4600.0, 7200.0, 4), ("6.500er", 4500, 6500, 2) }) { var t = Team(kl, 0, new Zufall(1)); var p = Planer.Value.Plane(t[0].Person, t, Everest(5, false, b, g, 1.3, Gipfelgelaende.GratUndFirn), 1963, false)!; Console.WriteLine($"       {n} zu {kl}: Lager {string.Join(" ", p.Hoehen)}, Aufbau {p.Aufbau.Mitte} ({p.Aufbau.Von} bis {p.Aufbau.Bis}), Runden {p.RundenTage}, alles {p.Tage:0} Tage"); }
    }

    [Pruefung]
    public static void Runden_nach_der_Hoehe()
    {
        (string Name, double Basis, double[] L)[] berge = { ("Everest 1953, acht Lager", 5460, new double[] { 5900, 6200, 6460, 6700, 7000, 7300, 7900, 8500 }), ("Everest, vier Lager", 5364, new double[] { 6065, 6400, 7200, 7900 }), ("Everest, drei Lager", 5364, new double[] { 6400, 7200, 7900 }), ("Everest, zwei Lager", 5364, new double[] { 6400, 7900 }), ("7.000er, fünf Lager", 4600, new double[] { 5000, 5400, 5800, 6200, 6600 }), ("7.000er, zwei Lager", 4600, new double[] { 5500, 6400 }), ("6.000er", 4300, new double[] { 5100 }) };
        foreach (var (n, b, l) in berge) foreach (int h in new[] { 3, 4, 5, 6, 8 })
            Console.WriteLine($"       {n}, Höhe {h}: " + string.Join(" | ", new[] { 1.0, 1.15, 1.3 }.Select(v => { var p = Akk.Plane(KoerperHilfe.Mensch(h), b, l, v); return $"{p.Runden.Count} ({string.Join(",", p.Runden.Select(r => l[r.Lager]))}) {p.Tage} Tage krank {p.KrankBeimGipfel:0}"; })));
    }

    // ---- Eine ganze Expedition ------------------------------------------------------------------------------------------------------------------------

    /// <summary>Everest-Südseite zum Rechnen in Etappen. Wetter und Gefahren sind grobe Werte wie in verfahren/spiel/expedition_probe.py.</summary>
    public sealed class Testberg : IExpeditionsberg
    {
        private readonly Phase[] _wetter; private readonly DateOnly _von; private readonly double[] _h; private readonly double _gipfel, _gefahr; public int Weg = -1;
        public Testberg(double[] hoehen, double gipfel, DateOnly von, Zufall w, double gefahr = 1) { _h = hoehen; _gipfel = gipfel; _von = von; _gefahr = gefahr; bool gut = true; _wetter = Enumerable.Range(0, 200).Select(_ => { gut = w.Random() < (gut ? .75 : .25); return gut ? Phase.Gut : w.Random() < .3 ? Phase.Sturm : Phase.Schlecht; }).ToArray(); }
        public Phase Wetter(DateOnly tag) => _wetter[Math.Clamp(tag.DayNumber - _von.DayNumber, 0, 199)];
        public IReadOnlyList<Phase> Vorhersage(DateOnly heute, int tage, double risiko) => Enumerable.Range(0, tage).Select(i => { var w = Wetter(heute.AddDays(i)); return new Zufall($"vh{heute.DayNumber}|{i}").Random() < (i <= 1 ? .9 : i <= 3 ? .71 : .6) ? w : w == Phase.Gut ? Phase.Schlecht : Phase.Gut; }).ToArray();
        public Etappenblick Etappe(int von, DateOnly tag, bool flasche)
        {
            double a = _h[Math.Min(von, _h.Length - 1)], b = von + 1 < _h.Length ? _h[von + 1] : _gipfel, h = LagerplanProbe.Stunden(5, a, b, 1.3) / (flasche && b > 8000 ? 1.4 : 1); bool gipfel = von + 1 >= _h.Length;
            return new(h, h * .5, _gefahr * (gipfel ? .012 : a < 5600 ? .0007 : b > 6800 ? .0006 : .0002) * (Wetter(tag) == Phase.Gut ? 1 : 3), .5, a > 6350 ? 4 : 2, true, a < 5600 ? MountainMaster.Kern.Bewegung.Unfallursache.Eisschlag : MountainMaster.Kern.Bewegung.Unfallursache.Sturz, a > 6350 ? .4 : 0);
        }
        public Umgebung Luft(double hoehe, DateOnly tag, double stunde) { double g = 22 - hoehe * .0062 - (stunde is < 7 or > 18 ? 6 : 0), w = Wetter(tag) == Phase.Gut ? 4 : 12; return new(tag, hoehe, g, g - w * (hoehe > 6500 ? 1 : .5), false, Wetter(tag) == Phase.Gut ? Himmel.Sonne : Himmel.Trueb); }
        public IEnumerable<int> Zerstoert(DateOnly tag, IReadOnlyList<Expeditionslager> lager, Zufall w) { for (int i = 1; i < lager.Count; i++) if (tag.DayNumber - _von.DayNumber == Weg && i == Math.Min(3, lager.Count - 1) || Wetter(tag) == Phase.Sturm && lager[i].Hoehe > 6800 && w.Random() < .01) yield return i; }
    }

    /// <summary>Plätze, an denen am Everest wirklich Lager standen (daten der Vorlage lagerzahl.py).</summary>
    public static readonly double[] Plaetze = { 6060, 6400, 6950, 7250, 7450, 8000 };
    public static Expedition Neu(int nr, int kletterer, int traeger, Wesen leiter = Wesen.Keines, int tage = 75, int koennen = 6, double gefahr = 1, bool flasche = true, Zielgewicht ziel = Zielgewicht.Gross, int spieler = -1)
    {
        var w = new Zufall($"expedition|{nr}"); var kern = KletterHilfe.Kern; var alle = kern.Eigenschaften; var beginn = new DateOnly(1963, 3, 21); var t = Team(kletterer, traeger, w, koennen, ziel, leiter);
        var teil = t.Select(m => { var ko = new Koerper(m.Wer, KoerperHilfe.Regeln); KoerperHilfe.Regeln.BeginneTour(ko, w, beginn, 5300); double[] v = Enumerable.Range(0, 200).Select(_ => Math.Clamp(w.Gauss(60, 11), 0, 100)).ToArray(); return new Expeditionsteilnehmer(new Mitglied(new MountainMaster.Kern.Bewegung.Geher(m.Wer, ko), m.Person.Wesen) { Ziel = ziel, Vertraut = i => v[i], Mag = i => v[199 - i], Spieler = m.Nummer == spieler }) { Hochtraeger = m.Hochtraeger }; }).ToList();
        var plan = Planer.Value.Plane(t[0].Person, t, Everest(5, flasche, nur: Plaetze), 1963, flasche)!; var berg = new Testberg(plan.Hoehen.Prepend(5300).ToArray(), 8850, beginn, w, gefahr);
        return new Expedition(Planer.Value, KoerperHilfe.Regeln, Umkehrtouren.G.Value, new Basislagerregeln(JahrTests.Daten["expedition"]), berg, plan, teil, 1, beginn, tage, 0, g => g.Platz, w) { Gipfelhoehe = 8850, Gehtage = 18 };
    }

    [Pruefung]
    public static void Eine_Expedition_Tag_fuer_Tag()
    {
        var e = Neu(1, 12, 20); int gemeldet = 0;
        while (e.Stand == Expeditionsstand.Laeuft)
        {
            var tag = e.TagNr; var a = e.Vorschlag(); if (e.Lager[^2].Steht) Console.WriteLine($"          DIAG Tag {tag + 1} {e.Berg.Wetter(e.Heute)} Pause {e.PauseBis - tag} Weg {e.Lager[^1].Weg:0.0} Fl {e.Lager[^2].Flaschen:0.0} Essen {e.Lager[^2].Rationen:0} " + string.Join(" | ", e.Da.Where(x => x.Wo == e.Letztes - 1).Select(x => $"{x.Nummer}@{x.Wo} E{x.M.Koerper.Energie:0}/{x.M.Koerper.Obergrenze:0} P{x.Pause} A{x.M.Koerper.Anpassung:0} t{e.Wegteil(x, x.Wo + 1):0.0} {a.First(q => q.Wer == x.Nummer).Was}{a.First(q => q.Wer == x.Nummer).Nach}"))); Ist.Wahr(a.SequenceEqual(e.Vorschlag()), "der Vorschlag ist beim zweiten Ansehen derselbe"); Ist.Gleich(e.Da.Count(), a.Select(x => x.Wer).Distinct().Count(), "jeder hat genau einen Auftrag"); e.Tag();
            Console.WriteLine($"       Tag {tag + 1,2} {e.Berg.Wetter(e.Heute.AddDays(-1)),-8} " + string.Join(" ", e.Lager.Skip(1).Select(l => $"{(l.Steht ? "" : "-")}{l.MaterialKg + l.Rationen + l.Flaschen * 6:0}")) + " | " + string.Join(", ", a.GroupBy(x => (x.Was, x.Von, x.Nach)).OrderBy(g => g.Key).Select(g => $"{g.Count()} {g.Key.Was} {g.Key.Von}>{g.Key.Nach}")) + " | " + string.Join(" ", e.Ereignisse.Skip(gemeldet).Select(x => x.Kennung[5..]).GroupBy(x => x).Select(g => g.Count() > 1 ? g.Key + "x" + g.Count() : g.Key))); gemeldet = e.Ereignisse.Count;
        }
        foreach (var x in e.Leute.Where(l => l.Heim || l.BleibtUnten)) Console.WriteLine($"       heim {x.Nummer} unten {x.BleibtUnten} " + string.Join(", ", x.M.Koerper.Leiden.Select(l => $"{l.Art} {l.Stufe}"))); foreach (var x in e.Leute.Where(l => !l.M.Lebt)) Console.WriteLine($"       tot {x.Nummer} {x.M.Koerper.Ursache}"); for (int q = 0; q < e.Lager.Count; q++) Console.WriteLine($"       Lager {q} {e.Lager[q].Hoehe} m, Etappe {e.Berg.Etappe(q, e.Heute, false).Stunden:0.0} h: " + string.Join(" ", e.Da.Where(l => l.Wo == q).Select(l => $"{l.M.Koerper.Energie:0}/{l.M.Koerper.Obergrenze:0} A{l.M.Koerper.Anpassung:0} Kr{l.M.Koerper.Hoehenkrankheit:0}")));
        foreach (var h in new[] { (5300.0, 6150.0, 4.0), (6150, 6700, 3), (6700, 7300, 4.6), (7300, 7750, 4.3) }) { var ko = new Koerper(KoerperHilfe.Mensch(6), KoerperHilfe.Regeln); var st = new MountainMaster.Kern.Bewegung.Stueck { Kletterer = 1, Tag = e.Heute, Uhr = 8, Stunden = h.Item3, FeldVon = 0, FeldBis = 0, HoeheVon = h.Item1, HoeheBis = h.Item2, Art = MountainMaster.Kern.Bewegung.Stueckart.Gehen, Schnee = Schneestufe.Knoecheltief, FertigeSpur = true, LastAnteil = .8 }; Console.WriteLine($"       {h}: Last {KoerperHilfe.Regeln.Kosten(ko, st, false):0}, ohne Last {KoerperHilfe.Regeln.Kosten(ko, st with { LastAnteil = 0 }, false):0}, am Fixseil {KoerperHilfe.Regeln.Kosten(ko, st with { AmFixseil = true }, false):0}, mit Flasche {KoerperHilfe.Regeln.Kosten(ko, st, true):0}, Nacht im Zelt {KoerperHilfe.Regeln.NachtBringt(ko, 9, new Rastplatz(Platzart.Zelt), e.Berg.Luft(h.Item2, e.Heute, 2), false):0}"); }
        Console.WriteLine("       fehlt " + string.Join(" | ", Enumerable.Range(1, e.Letztes).Select(q => { var f = e.Fehlt(q); return $"{q}: {f.MaterialKg:0} kg {f.Rationen:0} Essen {f.Flaschen:0} Fl, da {e.Lager[q].MaterialKg:0} {e.Lager[q].Rationen:0} {e.Lager[q].Flaschen:0}"; })));
        Console.WriteLine($"       {e.Stand}, Versuche {e.Versuche}, oben {e.Oben.Count}, Tote {e.Leute.Count(l => !l.M.Lebt)}");
    }

    [Pruefung]
    public static void Viele_Expeditionen()
    {
        foreach (var (kl, tr, wesen) in new[] { (12, 20, Wesen.Keines), (12, 20, Wesen.Waghalsig), (12, 20, Wesen.Vorsichtig), (8, 4, Wesen.Keines), (4, 0, Wesen.Keines) })
        {
            const int N = 40; var steht = new SortedDictionary<int, Dictionary<int, int>>(); var uhr = System.Diagnostics.Stopwatch.StartNew(); var l = new (Expeditionsstand Stand, int Oben, int Tote, int Tage, int Erster, int Voll, string Woran)[N]; Parallel.For(0, N, new ParallelOptions { MaxDegreeOfParallelism = Environment.ProcessorCount }, i => { var e = Neu(i, kl, tr, wesen, 80); int voll = 0; while (e.Stand == Expeditionsstand.Laeuft) { e.Tag(); lock (steht) for (int q = 1; q <= e.Letztes; q++) if (e.Lager[q].Steht) { if (!steht.TryGetValue(q, out var li)) steht[q] = li = new(); li.TryAdd(i, e.TagNr); } if (voll == 0 && e.Voll) voll = e.TagNr; } l[i] = (e.Stand, e.Oben.Count, e.Leute.Count(x => !x.M.Lebt), e.TagNr, e.Gipfel.Count > 0 ? e.Gipfel[0].Tag.DayNumber - e.Beginn.DayNumber + 1 : 0, voll, string.Join(",", e.Leute.Where(x => !x.M.Lebt).Select(x => x.M.Koerper.Ursache)) + (e.Ereignisse.Count(x => x.Kennung == "berg.erschoepft") is var er ? new string('!', er) : "")); });
            int M(IEnumerable<int> x) { var y = x.Where(z => z > 0).Order().ToArray(); return y.Length == 0 ? 0 : y[y.Length / 2]; }
            Console.WriteLine($"       {kl}+{tr} {wesen}: Gipfel {100 * l.Count(x => x.Oben > 0) / N} %, im Schnitt {l.Average(x => x.Oben):0.0} oben, mit Toten {100 * l.Count(x => x.Tote > 0) / N} %, Tote {l.Average(x => x.Tote):0.0}, Lager voll Tag {M(l.Select(x => x.Voll))}, erster Gipfel Tag {M(l.Select(x => x.Erster))}, Ende Tag {M(l.Select(x => x.Tage))}; " + string.Join(", ", l.GroupBy(x => x.Stand).OrderByDescending(g => g.Count()).Select(g => $"{g.Key} {g.Count()}")) + $"; {string.Join(" ", l.SelectMany(x => x.Woran.TrimEnd('!').Split(',')).Where(x => x != "").GroupBy(x => x).Select(g => $"{g.Key} {g.Count()}"))}, erschöpft {l.Average(x => x.Woran.Count(c => c == '!')):0.0}; Lager steht {string.Join(", ", steht.Select(q => $"{q.Key}: {M(q.Value.Values)} ({q.Value.Count})"))}; {uhr.Elapsed.TotalMilliseconds / l.Sum(x => x.Tage):0.0} ms je Tag");
        }
    }
}
