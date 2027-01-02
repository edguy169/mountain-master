using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Bewegung;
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
        private readonly Phase[] _wetter; private readonly DateOnly _von; private readonly double[] _h; private readonly double _gipfel, _gefahr; public int Weg = -1; /// <summary>Worauf sie treten, null heißt fester Boden.</summary>
        public Schneeteil[]? Schnee; public double Gefaehrlich = 1;
        public Testberg(double[] hoehen, double gipfel, DateOnly von, Zufall w, double gefahr = 1) { _h = hoehen; _gipfel = gipfel; _von = von; _gefahr = gefahr; bool gut = true; _wetter = Enumerable.Range(0, 200).Select(_ => { gut = w.Random() < (gut ? .75 : .25); return gut ? Phase.Gut : w.Random() < .3 ? Phase.Sturm : Phase.Schlecht; }).ToArray(); }
        public Phase Wetter(DateOnly tag) => _wetter[Math.Clamp(tag.DayNumber - _von.DayNumber, 0, 199)];
        public IReadOnlyList<Phase> Vorhersage(DateOnly heute, int tage, double risiko) => Enumerable.Range(0, tage).Select(i => { var w = Wetter(heute.AddDays(i)); return new Zufall($"vh{heute.DayNumber}|{i}").Random() < (i <= 1 ? .9 : i <= 3 ? .71 : .6) ? w : w == Phase.Gut ? Phase.Schlecht : Phase.Gut; }).ToArray();
        public Etappenblick Etappe(int von, DateOnly tag, bool flasche)
        {
            double a = _h[Math.Min(von, _h.Length - 1)], b = von + 1 < _h.Length ? _h[von + 1] : _gipfel, h = EverestTests.Stunden(5, a, b, 1.5, flasche); bool gipfel = von + 1 >= _h.Length;
            return new(h, h * .5, _gefahr * Gefaehrlich * (gipfel ? .012 : a < 5600 ? .0007 : b > 6800 ? .0006 : .0002) * (Wetter(tag) == Phase.Gut ? 1 : 3), .5, a > 6350 ? 4 : 2, true, a < 5600 ? MountainMaster.Kern.Bewegung.Unfallursache.Eisschlag : MountainMaster.Kern.Bewegung.Unfallursache.Sturz, a is > 6350 and < 7600 ? .4 : a >= 7600 ? .1 : 0) { SchneeHin = Schnee, SchneeHer = Schnee };          // steil ist die Lhotse-Flanke, darüber geht es über Firn und Grat
        }
        /// <summary>Wird gerufen, während jemand unterwegs ist oder schläft. So sieht eine Prüfung, wer dabei Flaschen nimmt.</summary>
        public Action? Nachsehen;
        /// <summary>Wie gefährlich ein Lager ist, heute und wenn noch so viel Schnee fällt (EICHEN-Q).</summary>
        public Func<DateOnly, double, double>? Lagergefahr; public double SchlechtBringtCm;
        public double NeuschneeCm(int feld, DateOnly tag) => Wetter(tag) == Phase.Gut ? 0 : SchlechtBringtCm;
        public double LagerDroht(int feld, DateOnly tag, double nochSchneeCm = 0) => Lagergefahr?.Invoke(tag, nochSchneeCm) ?? 0;
        /// <summary>FIX-15: was Wind, Alter, Seilarbeit und Unglücke auf diesem Berg tun. Ohne Angabe nichts.</summary>
        public double Weht, Haelt = double.MaxValue, SeilStunden; public int Merkt = 3;
        public double Verweht(int feld, DateOnly tag) => Weht;
        public double EssenHaelt(double hoehe) => Haelt;
        public (int Schaeden, bool Fort, double Stunden, bool Offen) PruefeSeile(IReadOnlyList<Mitglied> leute, int lager, DateOnly tag, double hoechstens = double.MaxValue) => SeilStunden > 0 ? (1, false, Math.Min(SeilStunden, Math.Max(SeilStunden, hoechstens)), false) : (0, false, 0, false);
        public IReadOnlyList<int>? Bahn(int von, DateOnly tag, MountainMaster.Kern.Bewegung.Unfallursache art, Func<double> wurf) => new[] { 2 };
        public int Merktage(MountainMaster.Kern.Bewegung.Unfallursache art) => Merkt;
        public Umgebung Luft(double hoehe, DateOnly tag, double stunde) { Nachsehen?.Invoke(); double g = 22 - hoehe * .0062 - (stunde is < 7 or > 18 ? 6 : 0), w = Wetter(tag) == Phase.Gut ? 4 : 12; return new(tag, hoehe, g, g - w * (hoehe > 6500 ? 1 : .5), false, Wetter(tag) == Phase.Gut ? Himmel.Sonne : Himmel.Trueb); }
        public IEnumerable<int> Zerstoert(DateOnly tag, IReadOnlyList<Expeditionslager> lager, Zufall w) { for (int i = 1; i < lager.Count; i++) if (tag.DayNumber - _von.DayNumber == Weg && i == Math.Min(3, lager.Count - 1) || Wetter(tag) == Phase.Sturm && lager[i].Hoehe > 6800 && w.Random() < .01) yield return i; }
    }

    public static readonly Lazy<Beziehungsregeln> Bezregeln = new(() => new Beziehungsregeln(JahrTests.Daten["beziehungen"], JahrTests.Daten["eigenschaften_wirkung"]));
    private static readonly Lazy<Kern.Welt.Ausruestung> Markt = new(() => new Kern.Welt.Ausruestung(JahrTests.Daten["ausruestung"]));
    /// <summary>Alles neu gekauft, wie es das 1963 gab.</summary>
    public static Ausstattung Sachen(IEnumerable<string> teile) { var a = new Ausstattung(); foreach (string t in teile) if (Markt.Value.Teil(t).Modelle.Where(m => m.KaufbarAb <= 1963).MaxBy(m => m.KaufbarAb) is { } m) a[t] = new Geraet(m) { Gekauft = 1963 }; return a; }
    /// <summary>Plätze, an denen am Everest wirklich Lager standen (daten der Vorlage lagerzahl.py).</summary>
    public static readonly double[] Plaetze = { 6060, 6400, 6950, 7250, 7450, 8000 };
    public static Expedition Neu(int nr, int kletterer, int traeger, Wesen leiter = Wesen.Keines, int tage = 75, int koennen = 6, double gefahr = 1, bool flasche = true, Zielgewicht ziel = Zielgewicht.Gross, int spieler = -1, double basis = 5300, double gipfel = 8850, bool echt = true) => Baue(nr, kletterer, traeger, leiter, tage, koennen, gefahr, flasche, ziel, spieler, basis, gipfel, echt).E;
    public static (Expedition E, Testberg Berg, Zufall Wurf) Baue(int nr, int kletterer, int traeger, Wesen leiter = Wesen.Keines, int tage = 75, int koennen = 6, double gefahr = 1, bool flasche = true, Zielgewicht ziel = Zielgewicht.Gross, int spieler = -1, double basis = 5300, double gipfel = 8850, bool echt = true, Traegerschaft gehoert = Traegerschaft.Freunde, Func<int, Wesen>? wesen = null, int versprochen = -1, Func<int, bool>? gast = null, IReadOnlyCollection<int>? ohne = null)
    {
        var w = new Zufall($"expedition|{nr}"); var kern = KletterHilfe.Kern; var alle = kern.Eigenschaften; var beginn = new DateOnly(1963, 3, 21); var t = Team(kletterer, echt ? 0 : traeger, w, koennen, ziel, leiter);
        // Hochträger sind Leute wie alle anderen, aus den vier Stufen gewürfelt (P163)
        if (echt && traeger > 0) { var kartei = new Kartei(); var wunsch = Spielkern.Hochtraegerwunsch(traeger); for (int s = 0; s < 4; s++) for (int i = 0; i < wunsch[s]; i++) { var k = kern.Hochtraegerregeln.Wuerfle(kern.Anlage, kartei, w, (Hochtraegerstufe)s, "Himalaya", "Nepal", 1963); k.Nummer = t.Count + 1; t.Add(new Expeditionsmitglied(new Person(k.Koennen.Select(x => (double)x).ToArray()) { Nummer = k.Nummer, Wesen = Wesenszuege.Von(k, alle) }, k, true, 4 - k[Faehigkeit.Eis])); } }
        var teil = t.Select(m => { var ko = new Koerper(m.Wer, KoerperHilfe.Regeln); var sachen = Sachen(m.Hochtraeger ? Hochtraegerregeln.Ausruestung : new[] { Teil.Seil, Teil.Steigeisen, Teil.Pickel, Teil.Eisgeraete, Teil.Helm, Teil.Felssicherung, Teil.Steigklemmen, "biwaksack", "schlafsack" }); KoerperHilfe.Regeln.BeginneTour(ko, w, beginn, basis); double[] v = Enumerable.Range(0, 200).Select(_ => Math.Clamp(w.Gauss(60, 11), 0, 100)).ToArray(); return new Expeditionsteilnehmer(new Mitglied(new MountainMaster.Kern.Bewegung.Geher(m.Wer, ko, sachen), m.Hochtraeger ? m.Person.Wesen : wesen?.Invoke(m.Nummer) ?? m.Person.Wesen) { Ziel = m.Hochtraeger ? Zielgewicht.Normal : ziel, Vertraut = i => v[i], Mag = i => v[199 - i], Spieler = m.Nummer == spieler }) { Hochtraeger = m.Hochtraeger, Versprochen = m.Nummer == versprochen, Gast = gast?.Invoke(m.Nummer) == true }; }).ToList();
        var plan = Planer.Value.Plane(t[0].Person, t, basis == 5300 ? Everest(5, flasche, nur: Plaetze) : Everest(5, flasche, basis, gipfel, 1.3, Gipfelgelaende.GratUndFirn), 1963, flasche, ohne: ohne)!; var berg = new Testberg(plan.Hoehen.Prepend(basis).ToArray(), gipfel, beginn, w, gefahr);
        return (new Expedition(Planer.Value, KoerperHilfe.Regeln, Umkehrtouren.G.Value, new Basislagerregeln(JahrTests.Daten["expedition"]), berg, plan, teil, 1, beginn, tage, 0, g => g.Platz, w) { Gipfelhoehe = gipfel, Gehoert = gehoert, Umplanen = kern.Umplanen, Gehtage = 18, Beziehungen = new Beziehungen(Bezregeln.Value), Abnutzung = kern.Abnutzung }, berg, w);
    }

    /// <summary>Everest 1963 mit 12 Kletterern und 20 Hochträgern: Der Vorschlag würfelt nicht, jeder hat genau einen Auftrag, niemand sitzt ohne Essen oder ausgekühlt oben herum, und niemand steht in einem Lager ohne Zelte.</summary>
    [Pruefung]
    public static void Eine_Expedition_Tag_fuer_Tag()
    {
        for (int nr = 1; nr <= 6; nr++)
        {
            var e = Neu(nr, 12, 20); long gelesen = Dateizugriff.Gelesen + Dateizugriff.Geschrieben; var kalt = new Dictionary<int, int>(); var alle = new List<Beziehungsfolge>();
            while (e.Stand == Expeditionsstand.Laeuft)
            {
                var a = e.Vorschlag(); Ist.Wahr(a.SequenceEqual(e.Vorschlag()), "der Vorschlag ist beim zweiten Ansehen derselbe"); Ist.Gleich(e.Da.Count(), a.Select(x => x.Wer).Distinct().Count(), "jeder hat genau einen Auftrag"); Ist.Gleich(a.Count, a.Select(x => x.Wer).Distinct().Count(), "keiner hat zwei"); var vorE = e.Leute.ToDictionary(x => x.Nummer, x => (x.M.Koerper.Energie, x.Wo)); int me = e.Meldungen.Count; e.Tag(); alle.AddRange(e.Folgen); if (Environment.GetEnvironmentVariable("MM_LANG") is not null) foreach (var q in e.Meldungen.Skip(me).Where(q => q.Zustand == Zustandsart.Lungenentzuendung || q.Was is Koerperereignis.Zusammengebrochen)) { var x = e.Von(q.Kletterer); Console.WriteLine($"         Tag {e.TagNr} {q.Was} {q.Zustand} Nr {q.Kletterer} HT {x.M.Wer.Hochtraeger} Ausdauer {x.M.Wer[Faehigkeit.Ausdauer]} {x.Heute} {vorE[q.Kletterer].Wo}->{x.Wo} Energie {vorE[q.Kletterer].Energie:0}->{x.M.Koerper.Energie:0} Obergrenze {x.M.Koerper.Obergrenze:0} Auftrag {a.First(y => y.Wer == q.Kletterer)}"); }
                foreach (var x in e.Da.Where(x => x.Wo > 0)) { Ist.Wahr(x.OhneEssen <= 3, $"Nr. {x.Nummer} hungert nicht tagelang"); kalt[x.Nummer] = x.M.Koerper.Wie(Zustandsart.Unterkuehlung) >= Stufe.Mittel ? kalt.GetValueOrDefault(x.Nummer) + 1 : 0; Ist.Wahr(kalt[x.Nummer] <= 5, $"Nr. {x.Nummer} bleibt nicht ausgekühlt oben"); }
            }
            Ist.Gleich(gelesen, Dateizugriff.Gelesen + Dateizugriff.Geschrieben, "keine Dateizugriffe beim Rechnen");
            if (Environment.GetEnvironmentVariable("MM_LANG") is not null) { foreach (var x in e.Leute.Where(l => l.Heim)) Console.WriteLine($"         heim {x.Nummer} HT {x.Hochtraeger}: Vertrauen {e.Beziehungen!.Vertrauen(x.Nummer, e.Leiter):0}, " + string.Join(" ", x.M.Koerper.Leiden.Select(q => q.Art + "/" + q.Stufe))); foreach (var g in alle.GroupBy(f => f.Art).OrderByDescending(g => g.Count())) Console.Write($" {g.Key} {g.Count()}"); Console.WriteLine(); }
            Console.WriteLine($"       Lauf {nr}: {e.Stand} an Tag {e.TagNr}, Versuche {e.Versuche}, oben {e.Oben.Count} ({string.Join(" ", e.Gipfel.Select(g => $"Tag {g.Tag.DayNumber - e.Beginn.DayNumber + 1}: {g.Leute.Length}"))}), Tote {e.Leute.Count(l => !l.M.Lebt)}, heim {e.Leute.Count(l => l.Heim)}, Ereignisse {e.Ereignisse.Count}");
        }
    }

    /// <summary>Mitten in der Expedition speichern und laden, danach geht es genau gleich weiter.</summary>
    [Pruefung]
    public static void Speichern_und_laden()
    {
        foreach (int tage in new[] { 8, 30, 47, 60 })
        {
            var (e, berg, w) = Baue(1, 12, 20); for (int i = 0; i < tage && e.Stand == Expeditionsstand.Laeuft; i++) e.Tag(); var leute = e.Leute.ToDictionary(l => l.Nummer); var modelle = e.Leute.SelectMany(l => l.M.Geher.Ausstattung.Alle).GroupBy(x => x.Teil).ToDictionary(g => g.Key, g => g.First().Geraet.Modell); string bez = e.Beziehungen!.Speichern().ToJsonString();
            JsonObject Rein(Mitglied m) => new() { ["nr"] = m.Nummer, ["k"] = m.Koerper.Speichern(), ["g"] = m.Gemuet.Speichern(), ["a"] = new JsonArray(m.Geher.Ausstattung.Alle.Select(x => (JsonNode?)new JsonArray(JsonValue.Create(x.Teil), (int)x.Geraet.Zustand)).ToArray()) };
            Mitglied Raus(JsonObject o) { var alt = leute[o["nr"]!.GetValue<int>()].M; var sa = new Ausstattung(); foreach (var y in o["a"]!.AsArray()) { string teil = y![0]!.GetValue<string>(); sa[teil] = new Geraet(modelle[teil], (Geraetezustand)y[1]!.GetValue<int>()) { Gekauft = 1963 }; } return new Mitglied(new MountainMaster.Kern.Bewegung.Geher(alt.Wer, Koerper.Laden(o["k"]!.AsObject(), alt.Wer, KoerperHilfe.Regeln), sa), alt.Wesen) { Gemuet = Gemuet.Laden(o["g"]!.AsObject()), Ziel = alt.Ziel }; }
            string text = e.Speichern(Rein).ToJsonString(); var wurf = new Zufall(0); wurf.SetzeZustand(w.Zustand);
            var f = Expedition.Laden(JsonNode.Parse(text)!.AsObject(), Planer.Value, KoerperHilfe.Regeln, Umkehrtouren.G.Value, e.Basislager, berg, wurf, Raus, Beziehungen.Laden(JsonNode.Parse(bez)!.AsArray(), Bezregeln.Value), e.Abnutzung); f.Umplanen = e.Umplanen; Ist.Gleich(bez, f.Beziehungen!.Speichern().ToJsonString(), "die Beziehungen auch"); Ist.Gleich(text, f.Speichern(Rein).ToJsonString(), $"Tag {tage}: geladen und wieder gespeichert ist dasselbe");
            while (e.Stand == Expeditionsstand.Laeuft) e.Tag(); while (f.Stand == Expeditionsstand.Laeuft) f.Tag(); Ist.Gleich(e.Speichern(Rein).ToJsonString(), f.Speichern(Rein).ToJsonString(), $"Tag {tage}: geht genau gleich weiter"); Ist.Gleich(e.Beziehungen!.Speichern().ToJsonString(), f.Beziehungen!.Speichern().ToJsonString(), "auch die Beziehungen");
            Console.WriteLine($"       nach Tag {tage} gespeichert, {text.Length / 1024} KB, danach gleich bis Tag {e.TagNr}, {e.Stand}");
        }
    }

    /// <summary>Ein Lager verschwindet: Der Leiter wählt einen Ausweg und es geht weiter. Leitet der Spieler, wird er gefragt.</summary>
    [Pruefung]
    public static void Ein_Lager_ist_weg()
    {
        int weiter = 0, schluss = 0; for (int i = 0; i < 20; i++) { var (e, berg, _) = Baue(i, 12, 20); berg.Weg = 25; while (e.Stand == Expeditionsstand.Laeuft && e.TagNr < 26) e.Tag(); if (e.Ereignisse.Any(x => x.Kennung == "berg.lager_weg")) if (e.Stand == Expeditionsstand.Laeuft) weiter++; else schluss++; }
        Console.WriteLine($"       Lager weg an Tag 25: {weiter} machen weiter, {schluss} hören auf"); Ist.Wahr(weiter > 10, "die meisten machen weiter");
        var (s, b, _) = Baue(3, 12, 20, spieler: 1); /* FIX-17: erst wenn Lager 3 steht, wann das ist, hängt am Plan und am Wetter */ while (s.Stand == Expeditionsstand.Laeuft && s.TagNr < 60 && !(s.Lager.Count > 3 && s.Lager[3].Steht)) s.Tag(); b.Weg = s.TagNr + 1; while (s.Stand == Expeditionsstand.Laeuft && s.LagerFrage is null && s.TagNr < b.Weg + 3) s.Tag(); Ist.Wahr(s.LagerFrage is not null, "der Spieler wird gefragt"); int lager = s.Letztes; var kurz = s.LagerFrage!.Value.Wege.Any(x => x.Art == MountainMaster.Kern.Leiten.Auswegart.WenigerLager); s.Waehle(s.LagerFrage.Value.Lager, kurz ? s.LagerFrage.Value.Wege.First(x => x.Art == MountainMaster.Kern.Leiten.Auswegart.WenigerLager) : s.LagerFrage.Value.Wege[0]); Ist.Gleich(kurz ? lager - 1 : lager, s.Letztes, "sein Ausweg gilt"); for (int i = 0; i < 5; i++) s.Tag();
        Ist.Wahr(s.LagerFrage is null, "die Frage ist beantwortet");
    }

    /// <summary>Der Spieler geht mit, leitet aber nicht (P68): Er bekommt Aufträge, meldet sich für den Gipfel oder lehnt ab.</summary>
    [Pruefung]
    public static void Der_Spieler_als_Mitglied()
    {
        var (e, _, _) = Baue(1, 12, 20, spieler: 5); for (int i = 0; i < 12; i++) e.Tag(); Ist.Wahr(e.Vorschlag().Any(a => a.Wer == 5), "er hat einen Auftrag");
        var erste = e.MeldetSich(5, 10); Ist.Gleich(erste, e.MeldetSich(5, 10), "zweimal am selben Tag fragen ändert nichts"); int folgen = e.Folgen.Count; bool grund = e.LehntAb(5); Ist.Wahr(grund || e.Folgen.Count == folgen + 1 && e.Folgen[^1].Art == Folgeart.EgoistischGehandelt, "ohne guten Grund merkt sich der Leiter das"); Console.WriteLine($"       meldet sich: {erste.Ja} {erste.Grund}, lehnt ab mit gutem Grund: {grund}");
        // Leitet er selbst und teilt selbst ein, passiert nur, was er sagt
        var (s, _, _) = Baue(1, 12, 20, spieler: 1); s.SelbstEinteilen = true; for (int i = 0; i < 15; i++) s.Tag(Array.Empty<Tagesauftrag>()); Ist.Gleich(1, s.NaechstesLager, "ohne Aufträge baut keiner ein Lager"); Ist.Wahr(s.Da.All(x => x.Wo == 0), "alle bleiben unten"); Ist.Wahr(s.Angriff is null, "zum Gipfel geht es nur, wenn er es sagt"); Ist.Wahr(!s.SchickeZumGipfel(new[] { 1, 2 }), "ohne letztes Lager geht keiner los");
        // Mit fertigen Lagern schickt er, wen er will. Lässt er Bessere unten, merken sie sich das
        var (g, _, _) = Baue(1, 12, 20, spieler: 1); while (g.Stand == Expeditionsstand.Laeuft && g.NaechstesLager <= g.Letztes) g.Tag(); var schwach = g.Da.Where(x => !x.Hochtraeger && x.Nummer != 1).OrderBy(x => x.M.Koerper.Koennen(Faehigkeit.Hoehe) + x.M.Koerper.Koennen(Faehigkeit.Ausdauer) + x.M.Koerper.Koennen(Faehigkeit.Eis)).Take(2).Select(x => x.Nummer).ToArray();
        int vorher = g.Folgen.Count(f => f.Art == Folgeart.UnfaireAuswahl); Ist.Wahr(g.SchickeZumGipfel(schwach), "er schickt zwei los"); Ist.Folge(schwach, g.Angriff!.Leute, "genau die beiden"); Ist.Wahr(g.Folgen.Count(f => f.Art == Folgeart.UnfaireAuswahl) > vorher, "Bessere finden das unfair"); g.RufeZurueck(); Ist.Wahr(g.Angriff.Zurueck, "er ruft sie zurück"); g.BrichAb(); Ist.Wahr(g.ZiehtAb || g.Stand != Expeditionsstand.Laeuft, "er bricht ab"); while (g.ZiehtAb) g.Tag(); Ist.Wahr(g.Stand != Expeditionsstand.Laeuft, "und wenn alle unten sind, ist es vorbei");
    }

    /// <summary>Was viele Expeditionen im Schnitt ergeben.</summary>
    public readonly record struct Bilanz(double GipfelProzent, double Oben, double MitTotenProzent, double ToteJeHundert, double Umgekehrt, int Voll, int Erster, int Ende, double MsJeTag);
    public static Bilanz Viele(string name, int n, Func<int, Expedition> neu)
    {
        var uhr = System.Diagnostics.Stopwatch.StartNew(); var l = new (Expeditionsstand Stand, int Leute, int Oben, int Tote, int Tage, int Erster, int Voll, string Woran, int Versuche, int Erschoepft)[n];
        Parallel.For(0, n, new ParallelOptions { MaxDegreeOfParallelism = Environment.ProcessorCount }, i => { var e = neu(i); int voll = 0; while (e.Stand == Expeditionsstand.Laeuft) { e.Tag(); if (voll == 0 && e.Voll) voll = e.TagNr; } l[i] = (e.Stand, e.Leute.Count, e.Oben.Count, e.Leute.Count(x => !x.M.Lebt), e.TagNr, e.Gipfel.Count > 0 ? e.Gipfel[0].Tag.DayNumber - e.Beginn.DayNumber + 1 : 0, voll, string.Join(",", e.Leute.Where(x => !x.M.Lebt).Select(x => x.M.Koerper.Ursache)), e.Versuche, e.Ereignisse.Count(x => x.Kennung == "berg.erschoepft")); });
        int M(IEnumerable<int> x) { var y = x.Where(z => z > 0).Order().ToArray(); return y.Length == 0 ? 0 : y[y.Length / 2]; }
        var b = new Bilanz(100.0 * l.Count(x => x.Oben > 0) / n, l.Average(x => x.Oben), 100.0 * l.Count(x => x.Tote > 0) / n, 100.0 * l.Sum(x => x.Tote) / l.Sum(x => x.Leute), l.Average(x => x.Versuche), M(l.Select(x => x.Voll)), M(l.Select(x => x.Erster)), M(l.Select(x => x.Tage)), uhr.Elapsed.TotalMilliseconds / l.Sum(x => x.Tage));
        Console.WriteLine($"       {name}: Gipfel {b.GipfelProzent:0} %, im Schnitt {b.Oben:0.0} oben, mit Toten {b.MitTotenProzent:0} %, Tote je 100 Leute {b.ToteJeHundert:0.0}, Lager voll Tag {b.Voll}, erster Gipfel Tag {b.Erster}, Ende Tag {b.Ende}, Versuche {b.Umgekehrt:0.0}; " + string.Join(", ", l.GroupBy(x => x.Stand).OrderByDescending(g => g.Count()).Select(g => $"{g.Key} {g.Count()}")) + $"; {string.Join(" ", l.SelectMany(x => x.Woran.Split(',')).Where(x => x != "").GroupBy(x => x).Select(g => $"{g.Key} {g.Count()}"))}, erschöpft {l.Average(x => x.Erschoepft):0.0}; {b.MsJeTag:0.0} ms je Tag"); return b;
    }

    /// <summary>Je Team und Berg viele Expeditionen, damit man sieht, ob es zusammenpasst. Die Grenzen sind weit, geeicht wird später.</summary>
    [Pruefung]
    public static void Viele_Expeditionen()
    {
        var b = new Dictionary<string, Bilanz>(); foreach (var (kl, tr, wesen, k) in new[] { (12, 20, Wesen.Keines, 6), (12, 20, Wesen.Keines, 8), (12, 20, Wesen.Keines, 4), (12, 20, Wesen.Waghalsig, 6), (12, 20, Wesen.Vorsichtig, 6), (8, 4, Wesen.Keines, 6), (8, 4, Wesen.Keines, 8), (4, 0, Wesen.Keines, 8) }) b[$"E{kl}+{tr} {wesen} {k}"] = Viele($"Everest {kl}+{tr} {wesen} Können {k}", 60, i => Neu(i, kl, tr, wesen, 80, k));
        foreach (var (kl, k, g, u) in new[] { (4, 6, 7200.0, 4600.0), (4, 4, 7200, 4600), (2, 6, 6500, 4500), (2, 4, 6500, 4500), (4, 3, 6500, 4500) }) b[$"{g} {kl} {k}"] = Viele($"{g} m zu {kl} Können {k}", 60, i => Neu(i, kl, 0, Wesen.Keines, 45, k, 1, false, Zielgewicht.Gross, -1, u, g));
        Ist.Wahr(b["E12+20 Keines 8"].GipfelProzent > b["E12+20 Keines 6"].GipfelProzent && b["E12+20 Keines 6"].GipfelProzent > b["E12+20 Keines 4"].GipfelProzent, "wer mehr kann, kommt öfter hinauf"); Ist.Wahr(b["E12+20 Keines 6"].GipfelProzent >= 20, "ein gutes großes Team kommt am Everest manchmal hinauf"); Ist.Wahr(b["7200 4 6"].GipfelProzent >= 70 && b["6500 2 6"].GipfelProzent >= 70, "an kleineren Bergen meistens");
        foreach (var (n, x) in b) { Ist.Wahr(x.ToteJeHundert < 6, $"{n}: nicht mehr als sechs von hundert sterben"); Ist.Wahr(x.MsJeTag < 20, $"{n}: ein Tag ist schnell gerechnet"); }
    }
}
