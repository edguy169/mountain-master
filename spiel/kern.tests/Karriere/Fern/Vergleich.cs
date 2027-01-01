using System.Diagnostics;
using MountainMaster.Kern;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Karriere.Fern;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Tests.Karriere.Fern;

/// <summary>Dieselben Touren einmal auf der Karte und einmal fern (WM-E, P122).</summary>
public static class Vergleich
{
    public sealed record Fall(string Name, string Gegend, string Auf, string Ab, int Jahr, int Monat, double Start, Schwerpunkt Wer, int Stufe, bool Wand, double Rationen, bool Eis);
    public static readonly Fall[] Faelle =
    {
        new("nose", Ort.Yosemite, "ROUTE_EL_CAPITAN_THE_NOSE", "MM_NEU_EL_CAPITAN_EAST_LEDGES", 1975, 6, 6, Schwerpunkt.FelsBigWall, 7, true, 6, false),
        new("eiger", Ort.Eiger, "ROUTE_EIGER_NORTH_FACE_HECKMAIR_ROUTE_1938_ROUTE", "MM_NEU_EIGER_ABSTIEG", 1966, 7, 3, Schwerpunkt.EisMixed, 7, false, 4, true),
        new("westflanke", Ort.Eiger, "MM_NEU_EIGER_ABSTIEG", "MM_NEU_EIGER_ABSTIEG", 1966, 7, 4, Schwerpunkt.EisMixed, 5, false, 2, true),
        new("wadirum", Ort.WadiRum, "ROUTE_JEBEL_RUM_HAMMADS_WAY", "MM_NEU_JEBEL_RUM_ABSTIEG", 1986, 10, 7, Schwerpunkt.FelsBigWall, 5, false, 2, false),
    };

    public static Spielkern Karte(string gegend) { var k = KletterHilfe.Neu(1); var b = k.Betrete(Ort.Karte(gegend) ?? throw new PruefungFaelltAus($"die Karte {gegend} liegt nur in mountain-master-maps und ist hier nicht da")); Ist.Wahr(b.Ok, "Gegend " + gegend); return k; }

    public sealed class Ausgang { public bool Oben; public int Tote, Schwer, Frost; public double Stunden; public Bergtour Tour = null!; public int Ereignisse; public double Ms; }

    /// <summary>Eine Tour mit diesen Leuten in der gebauten Welt eines Kerns, nah oder fern. Die Leute werden aus der Nummer gewürfelt, also sind es beide Male dieselben.</summary>
    public static Bergtour Beginne(Spielkern k, Spielkern haupt, Fall t, int nr, int leute = 2)
    {
        var w = new Zufall($"vergleich|{t.Name}|{nr}"); var g = k.Gelaende!; var auf = g.Route(t.Auf)!; var wer = new Kletterer[leute]; var kartei = new Kartei();
        for (int i = 0; i < leute; i++) { wer[i] = MountainMaster.Kern.NeuerKletterer.AusVorlage(haupt.Anlage, kartei, w, new Vorlage(t.Wer, (Vorlagenstufe)(t.Stufe - nr % 3)), t.Jahr).Fertig(kartei, w); wer[i].Nummer = 1_000_000 + nr * 10 + i; Setze(k, wer[i]); }
        var tag = new DateTime(t.Jahr, t.Monat, 1).AddDays(w.RandRange(28)); double hoch = auf.Felder.Max(f => g.Z[f]); while (!Wetter.GuterTag(k.Welt!.Wetter.Tag(k.Welt.Zone, hoch, DateOnly.FromDateTime(tag)))) tag = tag.AddDays(1);
        Wuerfel(k, w); var teile = new List<string> { Teil.Seil, Teil.Helm, Teil.Felssicherung, "biwaksack", "schlafsack" }; if (t.Eis) teile.AddRange(new[] { Teil.Steigeisen, Teil.Pickel, Teil.Eisgeraete }); if (t.Wand) teile.AddRange(new[] { Teil.Steigklemmen, Teil.Nachzug, Teil.Trittleitern, "schlafplatz" });
        k.BeginneTour(wer.Select(x => x.Nummer), auf.Felder[0], DateOnly.FromDateTime(tag));
        var tour = k.NeueTour(new Tourverlauf { Gegend = g.Ordner, Beginn = DateOnly.FromDateTime(tag), BeginnUhr = t.Start, Ausgangspunkt = auf.Felder[0], Ziellinie = t.Auf }); tour.Spielweise = Spielweise.Ueberspringen; Func<int, bool> steht = k.Welt.Jahr.Steht;
        var gr = new Berggruppe { Auf = Weg.Auf(g, auf, k.Unterwegs.Regeln, false, steht), Ab = Weg.Auf(g, g.Route(t.Ab)!, k.Unterwegs.Regeln, true, steht), Beginn = tag.AddHours(t.Start), Nachziehen = t.Wand };
        foreach (var x in wer) { var m = k.Mitglied(x.Nummer, Ausstattung.Neueste(k.Welt.Jahr, teile.ToArray()), t.Wand ? 11 : 7.5); m.Ziel = t.Stufe >= 7 ? Zielgewicht.Gross : Zielgewicht.Normal; m.Rationen = t.Rationen; gr.Leute.Add(m); }
        tour.Beginne(gr); return tour;
    }
    private static readonly System.Reflection.MethodInfo Leihe = typeof(Kartei).GetMethod("Leihe", (System.Reflection.BindingFlags)(-1))!, SetzeWuerfel = typeof(Spielkern).GetMethod("SetzeWuerfel", (System.Reflection.BindingFlags)(-1))!, Fuer = typeof(Spielkern).GetMethod("FuerBlatt", (System.Reflection.BindingFlags)(-1))!;
    private static void Setze(Spielkern k, Kletterer x) => Leihe.Invoke(k.Kartei, new object[] { x });
    private static void Wuerfel(Spielkern k, Zufall w) => SetzeWuerfel.Invoke(k, new object[] { w });
    public static Spielkern FuerBlatt(Spielkern haupt, Etappenblatt b, int jahr, long saat) => (Spielkern)Fuer.Invoke(haupt, new object?[] { b, jahr, saat, null })!;

    public static Ausgang Werte(Bergtour t)
    {
        var leute = t.Gruppen.SelectMany(g => g.Leute).Distinct().ToArray(); var v = t.Verlauf;
        return new Ausgang { Tour = t, Oben = t.Gruppen.Any(g => g.WarOben), Tote = leute.Count(l => !l.Lebt), Schwer = v.Vorfaelle.Count(x => x.Art is Vorfallart.Schwer or Vorfallart.SehrSchwer), Frost = leute.Count(l => l.Koerper.Leiden.Any(x => x.Art is Zustandsart.ErfroreneFinger or Zustandsart.ErfroreneZehen && x.Stufe >= Stufe.Schwer)), Stunden = (t.Gruppen.Max(g => g.Jetzt) - t.Gruppen[0].Beginn).TotalHours };
    }

    /// <summary>Rechnet jede Stelle mit beiden Rechnungen und zählt, wo sie sich unterscheiden.</summary>
    public static void Blicke(string nur, int zahl, TextWriter aus, double grenze = 1e-6, double aussen = 1e-6)
    {
        foreach (var t in Faelle.Where(f => f.Name.Contains(nur)))
        {
            using var haupt = Karte(t.Gegend); var blatt = Blattregal.Von(haupt).Hole(t.Gegend); int alle = 0; var schlecht = new Dictionary<string, (int N, double Max, string Wo)>();
            for (int i = 0; i < zahl; i++)
            {
                var k = FuerBlatt(haupt, blatt, t.Jahr, 5000 + i); k.Fernblick!.Vergleicht = (a, b, wo) =>
                {
                    alle++; void Falsch(string was, double um, string mehr = "") { if (!(um > (was is "Draussen" or "Schlimm" ? aussen : grenze))) return; var x = schlecht.GetValueOrDefault(was); schlecht[was] = (x.N + 1, Math.Max(x.Max, um), x.N == 0 || um > x.Max ? wo + " " + mehr : x.Wo); }
                    if (a is null || b is null) { Falsch("gibt es", (a is null) != (b is null) ? 1 : 0, $"{a} gegen {b}"); return; }
                    // Beim Planen einer ganzen Strecke zählen nur Zeit und Kraft. Und wo es nur zu gehen gibt, ist es gleich, ob das Seil im Rucksack bleibt, wenn beides gleich lang dauert und niemand stürzen kann
                    bool nurZeit = wo.Contains("nur Zeit"), egal = a.Sturz == 0 && b.Sturz == 0 && Math.Abs(a.Stunden - b.Stunden) < 1e-9; if (!egal && !nurZeit)
                    Falsch("Art", a.Wie.Seil != b.Wie.Seil || a.Wie.MitHaken != b.Wie.MitHaken || a.Wie.Ziehen != b.Wie.Ziehen || a.Abseilen != b.Abseilen ? 1 : 0, $"{a.Wie.Seil} {a.Wie.MitHaken} {a.Wie.Ziehen} {a.Abseilen} {a.Sturz:0.00000} {a.Stunden:0.000} gegen {b.Wie.Seil} {b.Wie.MitHaken} {b.Wie.Ziehen} {b.Abseilen} {b.Sturz:0.00000} {b.Stunden:0.000}"); if (!egal && (a.Wie.Seil != b.Wie.Seil || a.Abseilen != b.Abseilen || a.Wie.MitHaken != b.Wie.MitHaken)) return;
                    double R(double x, double y) => Math.Abs(x - y) / Math.Max(1e-3, Math.Abs(x)); Falsch("Stunden", R(a.Stunden, b.Stunden), $"{a.Stunden} {b.Stunden}"); Falsch("Fehlversuche", R(a.Fehlversuche, b.Fehlversuche)); if (!nurZeit) Falsch("Sturz", R(a.Sturz, b.Sturz), $"{a.Sturz} {b.Sturz}"); if (!nurZeit) Falsch("Draussen", R(a.Draussen, b.Draussen), $"{a.Droht} {b.Droht}");
                    for (int j = 0; j < a.Energie.Length; j++) { Falsch("Energie", R(a.Energie[j], b.Energie[j]), $"{a.Energie[j]} {b.Energie[j]}"); if (!nurZeit) Falsch("Schlimm", R(a.Schlimm[j], b.Schlimm[j]), $"{a.Schlimm[j]} {b.Schlimm[j]}"); if (!nurZeit) Falsch("Summe", a.Summe[j] is double x ? b.Summe[j] is double y ? Math.Abs(x - y) : 9 : b.Summe[j] is null ? 0 : 9, $"{a.Summe[j]} {b.Summe[j]}"); }
                };
                Beginne(k, haupt, t, i).Laufe();
            }
            aus.WriteLine($"== {t.Name}: {alle} Stellen verglichen"); foreach (var (was, x) in schlecht) aus.WriteLine($"   {was}: {x.N} verschieden, höchstens {x.Max:0.00000}, bei {x.Wo}");
        }
    }

    /// <summary>Wie lange eine Stelle dauert, wenn alles schon einmal gelesen ist.</summary>
    public static void Takt(string nur, TextWriter aus)
    {
        foreach (var t in Faelle.Where(f => f.Name.Contains(nur)))
        {
            using var haupt = Karte(t.Gegend); var blatt = Etappenblaetter.Baue(haupt); var k = FuerBlatt(haupt, blatt, t.Jahr, 5000); var tour = Beginne(k, haupt, t, 1); var gr = tour.Gruppen[0]; var f = k.Fernblick!;
            foreach (var (name, tech, weg, ab) in new[] { ("auf", Technik.Ueblich, gr.Auf, false), ("haken", Technik.Haken, gr.Auf, false), ("ab", Technik.Ueblich, gr.Ab, true) })
                for (int r = 0; r < 3; r++) { var u = Stopwatch.StartNew(); int n = 0; for (int i = 0; i < 400; i++) { f.Vergiss(); foreach (var st in weg.Stellen) { f.Stelle(gr.Leute, st, tech, gr.Beginn.AddHours(4), ab, null, false, false); n++; } } aus.WriteLine($"{t.Name} {name}: {u.Elapsed.TotalMilliseconds * 1000 / n:0.00} us je Stelle, {weg.Stellen.Average(s => s.Glieder.Length):0.0} Felder, {weg.Stellen.Count(s => s.Klettern)} von {weg.Stellen.Count} klettern"); }
        }
    }

    private static T Ruf<T>(object o, string name, params object?[] a) => (T)typeof(Spielkern).GetMethod(name, (System.Reflection.BindingFlags)(-1))!.Invoke(o, a)!;
    public static Bergtour BeginneFern(Spielkern k, IReadOnlyList<Kletterer> leute, Route r, DateOnly tag, Zielgewicht ziel, Zufall w) => Ruf<Bergtour>(k, "BeginneFern", leute, r, tag, ziel, w, false, true, null, null, false);
    public static void BeendeFern(Spielkern k, IReadOnlyList<Kletterer> leute) => typeof(Spielkern).GetMethod("BeendeFern", (System.Reflection.BindingFlags)(-1))!.Invoke(k, new object[] { leute });

    /// <summary>Leute, die zu dieser Route passen, aus der Nummer gewürfelt.</summary>
    public static Kletterer[] Leute(Spielkern haupt, Route r, double gipfel, int nr, Zufall w, int jahr)
    {
        int schwer = Math.Max(r.WertFels, r.WertEis); var wer = gipfel >= 6500 ? Schwerpunkt.Hoehe : r.WertEis > 2 ? Schwerpunkt.EisMixed : Schwerpunkt.FelsBigWall; int stufe = Math.Clamp(schwer + (int)w.RandRange(3), 4, 8), n = 2 + (int)w.RandRange(2); var kartei = new Kartei(); var l = new Kletterer[n];
        for (int i = 0; i < n; i++) { l[i] = MountainMaster.Kern.NeuerKletterer.AusVorlage(haupt.Anlage, kartei, w, new Vorlage(wer, (Vorlagenstufe)stufe), jahr).Fertig(kartei, w); l[i].Nummer = 1_000_000 + nr * 10 + i; } return l;
    }

    public sealed record Paar(string Route, DateOnly Tag, Ausgang Nah, Ausgang Fern);
    /// <summary>Dieselben Leute, dieselbe Route, dieselbe Welt und derselbe Würfel, einmal auf der Karte und einmal auf dem Blatt.</summary>
    public static List<Paar> Paare(string gegend, int zahl, int jahr, double hoechstens, Action<string>? sage = null, int jeWelt = 25)
    {
        using var haupt = Karte(gegend); var regal = Blattregal.Von(haupt); var blatt = regal.Kopf(gegend) is { } kopf && kopf.KartenN == haupt.Gelaende!.N ? regal.Hole(gegend) : Blattdatei.Lies(Blattdatei.Schreibe(Etappenblaetter.Baue(haupt, false))); var l = new List<Paar>(); Spielkern? fern = null; double tNah = 0, tFern = 0; int ab = int.Parse(Environment.GetEnvironmentVariable("MM_AB") ?? "0"); var w = new Zufall("paare" + gegend + (ab == 0 ? "" : ab));
        var rs = blatt.Routen.Where(r => r.Felder.Length > 3 && !r.Versuch && r.Felder.Max(f => blatt.Gelaende.Z[f]) <= hoechstens).OrderBy(r => r.Id, StringComparer.Ordinal).ToArray();
        for (int i = ab; i < ab + zahl; i++)
        {
            if (i == ab || i % jeWelt == 0) { long saat = 7000 + i / jeWelt; haupt.BaueWelt(jahr, saat); fern = FuerBlatt(haupt, blatt, jahr, saat); if (Environment.GetEnvironmentVariable("MM_FERN") == "genau") typeof(Vorausschau).GetProperty("Schnell", (System.Reflection.BindingFlags)(-1))!.SetValue(fern.Vorausschau, null); }
            var r = rs[(int)w.RandRange(rs.Length)]; var tag = new DateOnly(jahr, 6, 1).AddDays((int)w.RandRange(90)); var leute = Leute(haupt, r, r.Felder.Max(f => blatt.Gelaende.Z[f]), i, w, jahr);
            Ausgang Eine(Spielkern k) { var t = BeginneFern(k, leute, k.Gelaende!.Route(r.Id)!, tag, Zielgewicht.Gross, new Zufall(100000 + i)); t.Laufe(); var a = Werte(t); a.Ereignisse = t.Ereignisse.Count; BeendeFern(k, leute); return a; }
            var u = Stopwatch.StartNew(); var nah = Eine(haupt); tNah += u.Elapsed.TotalMilliseconds; u.Restart(); var f2 = Eine(fern!); tFern += u.Elapsed.TotalMilliseconds; l.Add(new Paar(r.Id, tag, nah, f2));
            if (sage is not null && (nah.Oben != f2.Oben || nah.Tote != f2.Tote || Math.Abs(nah.Stunden - f2.Stunden) > 1)) sage($"   {i,4} {r.Id} {tag:dd.MM.} oben {nah.Oben}/{f2.Oben} tot {nah.Tote}/{f2.Tote} {nah.Stunden:0.0}/{f2.Stunden:0.0} h, erstes anderes Ereignis: {Erstes(nah.Tour, f2.Tour)}");
            nah.Tour = f2.Tour = null!;         // sonst hält jede Tour ihre ganze Welt im Speicher
        }
        sage?.Invoke($"{gegend}: {zahl} Touren, nah {tNah / zahl:0.0} ms, fern {tFern / zahl:0.0} ms je Tour"); return l;
    }
    private static string Erstes(Bergtour a, Bergtour b)
    {
        List<string> L(Bergtour t) => t.Ereignisse.Where(e => e.Art.Kennung is not ("berg.kein_zurueck" or "berg.wird_zu_heiss" or "berg.murrt" or "berg.widerspricht")).Select(e => $"{e.Art.Kennung} {e.Tag:dd.MM.} {e.Uhr:0.00}").ToList(); var la = L(a); var lb = L(b);
        for (int i = 0; i < Math.Max(la.Count, lb.Count); i++) { string S(Bergtour t) { var x = ReferenceEquals(t, a) ? la : lb; return i < x.Count ? x[i] : "keins"; } if (S(a) != S(b)) return $"Nr. {i} {S(a)} gegen {S(b)}"; } return "keins";
    }
    public static void ZeigePaare(string gegend, int zahl, double hoechstens, TextWriter aus)
    {
        var l = Paare(gegend, zahl, 1975, hoechstens, aus.WriteLine); void Z(string was, Func<Ausgang, double> f) { double a = l.Sum(x => f(x.Nah)), b = l.Sum(x => f(x.Fern)), q = l.Sum(x => Math.Pow(f(x.Fern) - f(x.Nah), 2)); aus.WriteLine($"   {was,-22} nah {a,10:0}  fern {b,10:0}  Unterschied {(a == 0 ? 0 : (b / a - 1) * 100),6:0.0} %, Zufall allein +/- {(a == 0 ? 0 : Math.Sqrt(q) / a * 100):0.0} %"); }
        Z("Gipfel", x => x.Oben ? 1 : 0); Z("Stunden", x => x.Stunden); Z("Tote", x => x.Tote); Z("schwer verletzt", x => x.Schwer); Z("schwer erfroren", x => x.Frost); aus.WriteLine($"   gleich in allem: {l.Count(x => x.Nah.Oben == x.Fern.Oben && x.Nah.Tote == x.Fern.Tote && x.Nah.Schwer == x.Fern.Schwer && Math.Abs(x.Nah.Stunden - x.Fern.Stunden) < .01)} von {l.Count}");
    }

    /// <summary>Dieselbe Expedition am Everest auf der Karte und auf dem Blatt.</summary>
    public static void Expeditionen(int zahl, int kletterer, int traeger, TextWriter aus)
    {
        using var haupt = Karte(Ort.Everest); var blatt = Blattdatei.Lies(Blattdatei.Schreibe(Etappenblaetter.Baue(haupt, false))); var fern = FuerBlatt(haupt, blatt, 1963, 1);
        for (int i = 0; i < zahl; i++)
            foreach (var (name, k) in new[] { ("nah ", haupt), ("fern", fern) })
            {
                if (name == "nah " && Environment.GetEnvironmentVariable("MM_NURFERN") is not null) continue; var uhr = Stopwatch.StartNew(); Kern.Leiten.Expedition e; double plan; if (name == "fern") Wuerfel(k, new Zufall(i)); else Wuerfel(k, new Zufall(i));
                (e, _, plan) = Leiten.EverestKarte.Beginne(k, i, kletterer, traeger, 7, 1963, 75, traeger > 0); double b = uhr.Elapsed.TotalMilliseconds; int tage = 0; while (e.Stand == Kern.Leiten.Expeditionsstand.Laeuft) { k.RechneTag(); tage++; } double ms = uhr.Elapsed.TotalMilliseconds;
                aus.WriteLine($"{i} {name}: {e.Stand} Tag {e.TagNr}, oben {e.Oben.Count}, Tote {e.Leute.Count(x => !x.M.Lebt)}, Lager bis {e.NaechstesLager - 1}; Beginn {b:0} ms, davon Plan {plan * 1000:0}, je Tag {(ms - b) / Math.Max(1, tage):0.0} ms, zusammen {ms:0} ms"); k.BeendeExpedition();
            }
    }

    /// <summary>Eine Woche im Juli, so viele Touren an allen Bergen, für die es ein Blatt gibt.</summary>
    public static void Woche(string ordner, int zahl, TextWriter aus, int runden = 3)
    {
        using var haupt = KletterHilfe.Neu(1); var uhr = Stopwatch.StartNew(); var roh = Directory.GetFiles(ordner, "*" + Blattdatei.Endung).OrderBy(f => f, StringComparer.Ordinal).Select(File.ReadAllBytes).ToArray(); double lesen = uhr.Elapsed.TotalMilliseconds; uhr.Restart(); var blaetter = roh.Select(Blattdatei.Lies).ToArray(); double aufmachen = uhr.Elapsed.TotalMilliseconds; uhr.Restart(); foreach (var b in blaetter) _ = b.Gelaende; aus.WriteLine($"{blaetter.Length} Blätter: lesen {lesen:0} ms, auspacken {aufmachen:0} ms, Gelände {uhr.Elapsed.TotalMilliseconds:0} ms");
        uhr.Restart(); var kerne = blaetter.Select(b => { try { return FuerBlatt(haupt, b, 1975, 77); } catch (System.Reflection.TargetInvocationException e) { aus.WriteLine("  " + e.InnerException!.Message); return null!; } }).ToArray(); blaetter = blaetter.Where((_, i) => kerne[i] is not null).ToArray(); kerne = kerne.Where(k => k is not null).ToArray(); aus.WriteLine($"Welten bauen {uhr.Elapsed.TotalMilliseconds:0} ms");
        var letzte = new List<Ausgang>();
        for (int runde = 0; runde < runden; runde++)
        {
            var w = new Zufall("woche" + (Environment.GetEnvironmentVariable("MM_ZWEIMAL") is null ? runde : runde / 2)); var plan = Enumerable.Range(0, zahl).Select(i => { while (true) { int b = (int)w.RandRange(blaetter.Length); var rs = blaetter[b].Routen.Where(r => r.Felder.Length > 3 && !r.Versuch && r.Hoehenmeter < 2500).ToArray(); if (rs.Length == 0) continue; var r = rs[(int)w.RandRange(rs.Length)]; double hoch = r.Felder.Max(f => kerne[b].Gelaende!.Z[f]); if (hoch > 6500) continue; return (B: b, R: kerne[b].Gelaende!.Route(r.Id)!, Leute: Leute(haupt, r, hoch, i + runde * zahl, w, 1975), Tag: new DateOnly(1975, 7, 1).AddDays(7 * runde + (int)w.RandRange(7))); } }).OrderBy(x => x.Tag).ToArray();
            var alle = new Ausgang[zahl]; double Lauf(int faeden)
            {
                var u = Stopwatch.StartNew(); System.Threading.Tasks.Parallel.ForEach(System.Collections.Concurrent.Partitioner.Create(Enumerable.Range(0, zahl).GroupBy(i => plan[i].B).OrderByDescending(g => g.Count()).ToArray(), true), new System.Threading.Tasks.ParallelOptions { MaxDegreeOfParallelism = faeden }, g =>
                { foreach (int i in g) { long t0 = Stopwatch.GetTimestamp(); var x = plan[i]; var k = kerne[x.B]; var t = BeginneFern(k, x.Leute, x.R, x.Tag, Zielgewicht.Gross, new Zufall(x.Leute[0].Nummer)); t.Laufe(); alle[i] = Werte(t); alle[i].Tour = null!; BeendeFern(k, x.Leute); alle[i].Ms = Stopwatch.GetElapsedTime(t0).TotalMilliseconds; } });
                return u.Elapsed.TotalMilliseconds;
            }
            int faeden = int.Parse(Environment.GetEnvironmentVariable("MM_FAEDEN") ?? Environment.ProcessorCount.ToString()); var p0 = GC.GetTotalPauseDuration(); int g0 = GC.CollectionCount(0), g1 = GC.CollectionCount(1), g2 = GC.CollectionCount(2); long a0 = GC.GetTotalAllocatedBytes(); double ms = Lauf(faeden); string gc = $"Speicher {(GC.GetTotalAllocatedBytes() - a0) / 1024 / zahl} KB je Tour, aufgeräumt {GC.CollectionCount(0) - g0}/{GC.CollectionCount(1) - g1}/{GC.CollectionCount(2) - g2} mal {(GC.GetTotalPauseDuration() - p0).TotalMilliseconds:0} ms, mitgenommen {GC.GetGCMemoryInfo(GCKind.Any).PromotedBytes / 1e6:0} MB, belegt {GC.GetTotalMemory(true) / 1e6:0} MB"; var l = alle.ToList(); letzte = l; uhr.Reset();
            aus.WriteLine($"Woche {runde + 1}: {zahl} Touren in {ms:0} ms mit {faeden} Fäden ({gc}); oben {l.Count(x => x.Oben)}, Tote {l.Sum(x => x.Tote)}, schwer {l.Sum(x => x.Schwer)}, im Schnitt {l.Average(x => x.Stunden):0.0} h");
        }
        aus.WriteLine(string.Join("\n", letzte.OrderByDescending(x => x.Ms).Select((x, i) => (x, i)).Where(x => x.i < 12 || x.i % 25 == 0).Select(x => $"   {x.i,3}: {x.x.Ms:0.00} ms, {x.x.Stunden:0} h, oben {x.x.Oben}"))); if (Environment.GetEnvironmentVariable("MM_WARTE") is { } warte) { GC.Collect(); Thread.Sleep(int.Parse(warte) * 1000); GC.KeepAlive(kerne); }
    }

    public static void Zeige(string nur, int zahl, TextWriter aus)
    {
        foreach (var t in Faelle.Where(f => f.Name.Contains(nur)))
        {
            using var haupt = Karte(t.Gegend); var uhr = Stopwatch.StartNew(); var blatt = Etappenblaetter.Baue(haupt); aus.WriteLine($"== {t.Name}: Karte {haupt.Gelaende!.N} Felder, Blatt {blatt.N} Felder ({blatt.Hangfelder} Hänge), {blatt.Routen.Count(r => r.Felder.Length > 1)} Routen, {blatt.Nachbarn.Length} Paare, {uhr.ElapsedMilliseconds} ms");
            foreach (bool fern in Environment.GetEnvironmentVariable("MM_NURFERN") is null ? new[] { false, true } : new[] { true })
            {
                uhr.Restart(); var l = new List<Ausgang>(); var k = haupt; double welt = 0;
                for (int i = 0; i < zahl; i++)
                {
                    if (i % 10 == 0) { var u = Stopwatch.StartNew(); long saat = 5000 + i / 10; if (fern) k = FuerBlatt(haupt, blatt, t.Jahr, saat); else k.BaueWelt(t.Jahr, saat); _ = k.Vorausschau; welt += u.Elapsed.TotalMilliseconds; }
                    k.VergissKoerper(); var tour = Beginne(k, haupt, t, i); tour.Laufe(); l.Add(Werte(tour));
                }
                aus.WriteLine($"  {(fern ? "Blatt" : "Karte")}: {uhr.Elapsed.TotalMilliseconds / zahl:0.0} ms je Tour, davon Welt {welt / zahl:0.0}; oben {l.Count(x => x.Oben)}, Stunden {l.Average(x => x.Stunden):0.0}, Tote {l.Sum(x => x.Tote)}, schwer {l.Sum(x => x.Schwer)}, Frost {l.Sum(x => x.Frost)}, Beratungen je Tour {l.Average(x => x.Tour.Verlauf.Stuecke.Count):0} Stücke");
            }
        }
    }
}
