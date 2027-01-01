using System.Collections;
using System.Reflection;
using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Planung;
using MountainMaster.Kern.Entscheiden;
namespace Redwm;

public static partial class Befehle
{
    // Liste 3: Fragen an den Spieler und die Auskunft
    public static void Grenze30(int saat)
    {
        var p = new Pr(saat, 300, 600); var k = p.K; FragtSeiten.Fragt = true;
        var pl = p.T("Planung"); var R = Pr.E(pl, "R")!; var geld = p.T("Geld"); var leu = p.T("Leute"); var kopf = (IDictionary)Pr.E(pl, "_kopf")!; int ich = k.Spieler; object Kopf(int w) => kopf[w]!;
        var A = typeof(Karrierewelt).Assembly; Type Typ(string n) => A.GetTypes().First(t => t.Name == n);
        int Heute() => k.Heute.DayNumber;
        MethodInfo Meth(string n) => pl.GetType().GetMethods(Pr.F).Where(x => x.Name == n).OrderByDescending(x => x.GetParameters().Length).First();
        object? Ruf(string n, params object?[] a) => Pr.M(pl, n, a);
        void Konto(int n, int m) { var g = StandVon(k, n); Setze(g, "Seit", k.Heute); Setze(g, "Stand", m); Setze(g, "Summe", 0); }
        var krank = Pr.E(leu, "_krank")!; var gt = krank.GetType().GetGenericArguments()[0];
        void Krank(int w, int tage) { var g = Pr.M(krank, "Finde", w) ?? Activator.CreateInstance(gt, true)!; krank.GetType().GetProperty("Item")!.SetValue(krank, g, new object[] { w }); Pr.S(g, "KrankBis", tage == 0 ? 0 : Heute() + tage); }
        var berge = ((IEnumerable)Pr.E(pl, "MitBlatt")!).Cast<object>().ToList(); string Id(object b) => (string)Pr.E(b, "Id")!; double Hoch(object b) => Convert.ToDouble(Pr.E(b, "Hoehe")); bool Exp(object b) => (bool)Pr.E(b, "Expedition")!; bool Abt(object b) => (bool)Pr.E(b, "Abenteuer")!;
        var planstand = Typ("Planstand");
        List<(string Art, int Tag)> Vorm(int w) => k.Vormerkliste.Fuer(w).Select(v => (v.Art, v.Tag.DayNumber)).ToList();
        int Zaehl(int w, string art, int tag) => Vorm(w).Count(v => v.Art == art && v.Tag == tag);
        string Schreib(Tourvorschlag t) => (string)pl.GetType().GetMethod("Schreibe", Pr.F, new[] { typeof(Tourvorschlag) })!.Invoke(null, new object[] { t })!;
        var klettern = p.Alle.Where(w => kopf.Contains(w) && (bool)Pr.M(pl, "Klettert", w)! && k.Leute.KannKlettern(w) && k.Fahrten.Laufende(w) is null && k.Bestand.Alter(w) is > 22 and < 45).ToList();
        string Fremd(int w) { var land = (string)Ruf("Landname", w)!; return Id(berge.First(b => !Abt(b) && !((IReadOnlyList<string>)Pr.E(Pr.E(b, "Info")!, "Laender")!).Contains(land))); }
        string Daheim(int w) { var land = (string)Ruf("Landname", w)!; return berge.Where(b => !Abt(b) && ((IReadOnlyList<string>)Pr.E(Pr.E(b, "Info")!, "Laender")!).Contains(land)).Select(Id).FirstOrDefault() ?? ""; }

        p.Versuch("Antwort auf den Tourvorschlag", () =>
        {
            var gute = k.Planung.Vorschlaege(ich).ToList(); if (gute.Count == 0) gute.Add(new Tourvorschlag(Vorhabenart.Tour, Id(berge.First(b => !Exp(b) && !Abt(b))), "", k.Heute.AddDays(90), 3, 100, Array.Empty<int>()));
            var alt = gute[0] with { Ab = k.Heute.AddDays(-1) };
            foreach (int n in new[] { 1, 2, 3 })
                foreach (int wahl in new[] { 0, n - 1, n, n + 1 }.Distinct())
                    foreach (bool tot in new[] { false, true })
                    {
                        foreach (var v in k.Vormerkliste.Fuer(ich).Where(v => v.Art is "planung/vorschlag" or "zeit/heim").ToList()) k.Vormerkliste.Streiche(v.Nr);
                        k.Zeit.BleibeBei(ich, Fremd(ich)); Konto(ich, 5_000_000);
                        var liste = Enumerable.Range(0, n).Select(_ => alt).ToList();
                        var q = k.Fragen.Stelle("planung/tour", TextRef.Von("karriere_planung.frage_tour"), Enumerable.Repeat(TextRef.Von("karriere_planung.selbst_planen"), n + 2).ToArray(), 0, n, k.Heute.AddDays(14), 0, 0, string.Join('\n', liste.Select(Schreib)));
                        var merk = tot ? kopf[ich] : null; if (tot) kopf.Remove(ich);
                        p.Schritt(() => k.Fragen.Beantworte(q.Nr, wahl));
                        if (tot) kopf[ich] = merk;
                        bool heim = k.Zeit.WohntBei(ich).Length == 0 || Vorm(ich).Any(v => v.Art == "zeit/heim"); int morgen = Zaehl(ich, "planung/vorschlag", Heute() + 1), spaet = Zaehl(ich, "planung/vorschlag", Heute() + 60);
                        string ist = $"heim={heim} morgen={morgen} in60={spaet}";
                        string soll = wahl > n ? "heim=True morgen=0 in60=0" : wahl < n && !tot ? "heim=False morgen=1 in60=0" : "heim=False morgen=0 in60=1";
                        p.P("PlanungSpieler 14 Antwort auf die Vorschläge", $"{n} Vorschläge, Wahl {wahl}, Kopf fehlt {tot}", soll, ist);
                    }
            // ein Vorschlag, der noch geht
            if (k.Planung.Vorschlaege(ich).FirstOrDefault() is { } gut)
            {
                foreach (var v in k.Vormerkliste.Fuer(ich).Where(v => v.Art is "planung/vorschlag").ToList()) k.Vormerkliste.Streiche(v.Nr);
                var q = k.Fragen.Stelle("planung/tour", TextRef.Von("karriere_planung.frage_tour"), Enumerable.Repeat(TextRef.Von("karriere_planung.selbst_planen"), 3).ToArray(), 0, 1, k.Heute.AddDays(14), 0, 0, Schreib(gut));
                int vorher = k.Fahrten.Von(ich).Count; p.Schritt(() => k.Fragen.Beantworte(q.Nr, 0));
                p.P("PlanungSpieler 14 Antwort auf die Vorschläge", $"Vorschlag, der geht: {gut.Ziel}", $"Fahrten {vorher + 1} morgen=0", $"Fahrten {k.Fahrten.Von(ich).Count} morgen={Zaehl(ich, "planung/vorschlag", Heute() + 1)}");
                foreach (var f in k.Fahrten.Von(ich).ToList()) k.Fahrten.SageAb(f, Platzgrund.KeinGeld);
            }
        });

        p.Versuch("Bleibt dort", () =>
        {
            int n = 0;
            foreach (var diff in new[] { -1, 0, 1, 30 })
                foreach (var (ohne, leiter) in new[] { (false, true), (false, false), (true, true), (true, false) })
                {
                    var w = klettern[n++]; var partner = klettern[n + 200]; var ziel = Fremd(w);
                    var f = k.Fahrten.Plane(new Fahrtplan("planung", Fahrtart.Tour, ziel, "", leiter ? w : partner, leiter ? new[] { w, partner } : new[] { partner, w }, k.Heute.AddDays(200 + n * 20), 3) { OhneHeimreise = ohne }).Fahrt;
                    if (f is null) { p.Info($"18 keine Fahrt für {w}"); continue; }
                    Pr.S(f, "Rueckkehr", k.Heute.AddDays(diff)); foreach (var v in k.Vormerkliste.Fuer(w).Where(v => v.Art is "planung/dort").ToList()) k.Vormerkliste.Streiche(v.Nr);
                    Konto(w, 5_000_000); int vorher = k.Geld.Konto(w);
                    p.Schritt(() => Pr.M(pl, "Melde", new BleibtDort(f, w)));
                    int heimweg = k.Zeit.Heimweg(w).Kosten; bool zurueck = !ohne || !leiter;
                    p.P("PlanungSpieler 18 Heimfahrt zurück, außer der Leiter hatte keine bezahlt", $"Person {w}, ohne Heimreise {ohne}, Leiter {leiter}, Heimweg {heimweg}", zurueck ? heimweg : 0, k.Geld.Konto(w) - vorher);
                    p.P("PlanungSpieler 18 erster Wochenblick am Rückkehrtag, frühestens heute", $"Person {w}, Rückkehr heute{diff:+0;-0;+0}", 1, Zaehl(w, "planung/dort", Heute() + Math.Max(0, diff)));
                    p.P("PlanungSpieler 18 er bleibt beim Ziel", $"Person {w}", ziel, k.Zeit.WohntBei(w));
                    k.Fahrten.SageAb(f, Platzgrund.KeinGeld);
                }
            foreach (var v in k.Vormerkliste.Fuer(ich).Where(v => v.Art is "planung/vorschlag").ToList()) k.Vormerkliste.Streiche(v.Nr);
            var f2 = k.Fahrten.Plane(new Fahrtplan("planung", Fahrtart.Tour, Fremd(ich), "", ich, new[] { ich, klettern[50] }, k.Heute.AddDays(400), 3)).Fahrt;
            if (f2 is not null) { p.Schritt(() => Pr.M(pl, "Melde", new BleibtDort(f2, ich))); p.P("PlanungSpieler 18 dem Spieler wird morgen etwas vorgeschlagen", "Spieler", 1, Zaehl(ich, "planung/vorschlag", Heute() + 1)); k.Fahrten.SageAb(f2, Platzgrund.KeinGeld); }
        });

        p.Versuch("Zweiter Mann, Antwort", () =>
        {
            int nr = 900000, n = 0; var ziel = Id(berge.First(b => !Exp(b) && !Abt(b) && ((IReadOnlyList<string>)Pr.E(Pr.E(b, "Info")!, "Laender")!).Contains((string)Ruf("Landname", ich)!)));
            var zugesagt = new List<int>(); var abgesagt = new List<int>(); k.Verteiler.Hoere<Zugesagt>("pruef30z", m => zugesagt.Add(m.Fragt)); k.Verteiler.Hoere<Abgesagt>("pruef30a", m => abgesagt.Add(m.Fragt));
            foreach (var diff in new[] { -1, 0, 1, 2, 30, 31, 200 })
                foreach (var wahl in new[] { 0, 1 })
                {
                    var w = klettern.Where(x => k.Fahrten.Von(x).Count == 0).Skip(n++).First(); var neu = Activator.CreateInstance(Typ("Denkstand"), true)!; kopf[w] = neu;
                    var plan = Activator.CreateInstance(planstand, true)!; Pr.S(plan, "Nr", (long)++nr); Pr.S(plan, "Art", Vorhabenart.Tour); Pr.S(plan, "Ziel", ziel); Pr.S(plan, "Ab", Heute() + diff); Pr.S(plan, "Tage", 3);
                    var plaene = (IList)Pr.E(neu, "Plaene")!; plaene.Add(plan);
                    foreach (var f in k.Fahrten.Von(ich).ToList()) k.Fahrten.SageAb(f, Platzgrund.KeinGeld); Konto(ich, 5_000_000); Konto(w, 5_000_000); zugesagt.Clear(); abgesagt.Clear();
                    var q = k.Fragen.Stelle("planung/zweiter", TextRef.Von("karriere_planung.frage_mitkommen"), new[] { TextRef.Von("karriere_planung.antwort_ja"), TextRef.Von("karriere_planung.antwort_nein") }, 0, 1, k.Heute.AddDays(3), w, nr);
                    p.Schritt(() => k.Fragen.Beantworte(q.Nr, wahl));
                    bool gefahren = (int)Pr.E(plan, "Fahrt")! != 0; string ist = $"Fahrt={gefahren} Plan={plaene.Count} zu={zugesagt.Count(x => x == w)} ab={abgesagt.Count(x => x == w)}";
                    string soll = wahl == 0 && diff > 0 ? "Fahrt=True Plan=1 zu=1 ab=0" : "Fahrt=False Plan=0 zu=0 ab=1";
                    if (wahl == 0 && diff == 1 && !gefahren) { p.Info($"22 ab morgen ließ sich nicht planen: {ist}"); continue; }
                    p.P("PlanungSpieler 22 Ja vor dem Aufbruch führt zur Fahrt, sonst fällt der Plan", $"Aufbruch heute{diff:+0;-0;+0}, Wahl {wahl}", soll, ist);
                }
        });

        p.Versuch("Vorschläge an den Spieler", () =>
        {
            int maxTour = 0, gesamt = 0, erk = 0; var felder = new[] { "_grauVorsichtig", "_grauNormal", "_grauMutig" }; var altG = felder.Select(f => (double)Pr.E(R, f)!).ToArray();
            foreach (var w in klettern.Take(120).Prepend(ich))
            {
                if (!kopf.Contains(w)) continue;
                foreach (var h in new[] { 0, 1, 2, 3, 10 })
                {
                    var l = k.Planung.Vorschlaege(w, h).ToList();
                    p.P("PlanungSpieler 66 nie mehr als verlangt, kein Ziel doppelt", $"Person {w}, höchstens {h}", true, l.Count <= h && l.Select(x => x.Ziel).Distinct().Count() == l.Count);
                    if (h == 10) { maxTour = Math.Max(maxTour, l.Count(x => x.Art == Vorhabenart.Tour)); gesamt += l.Count; foreach (var x in l) { var b = Pr.M(R, "Berg", x.Ziel)!; int soll = (int)Ruf("Soll", b)!; p.P("PlanungSpieler 66 höchstens so viele Leute wie üblich, ohne Leute nur wer allein mag", $"Person {w}, {x.Ziel}, {x.Mit.Count} mit, üblich {soll}", true, x.Mit.Count <= soll - 1 && (x.Mit.Count > 0 || (bool)Pr.M(R, "Hat", Pr.M(pl, "Wesen", w)!, "mag allein")!)); } }
                }
            }
            p.P("PlanungSpieler 66 höchstens sechs Touren werden überhaupt angesehen", $"größte Zahl Touren {maxTour}, Vorschläge gesamt {gesamt}", true, maxTour <= 6);
            p.Info($"66 größte Zahl Touren {maxTour}");
            foreach (var g in new[] { -1.0, 1000.0 })
            {
                foreach (var f in felder) Pr.S(R, f, g);
                int erkund = 0, alle = 0; foreach (var w in klettern.Take(60)) foreach (var x in k.Planung.Vorschlaege(w, 3)) { alle++; if (x.Art == Vorhabenart.Erkundung) erkund++; }
                p.P("PlanungSpieler 66 zu Unbekanntes wird zur Erkundung einer bekannten Route", $"Grenze {g}, {erkund} von {alle} sind Erkundung", g < 0, erkund > 0);
                p.Info($"66 Grenze {g}: {erkund} von {alle}");
            }
            for (int i = 0; i < 3; i++) Pr.S(R, felder[i], altG[i]);
        });

        p.Versuch("Auskunft", () =>
        {
            var felder = new[] { "_grauVorsichtig", "_grauNormal", "_grauMutig" }; var altG = felder.Select(f => (double)Pr.E(R, f)!).ToArray(); var altF = (double)Pr.E(R, "_fuehrungKlein")!;
            void Grau(double g) { foreach (var f in felder) Pr.S(R, f, g); }
            bool Hat(Fehlt f, Fehlt x) => (f & x) != 0;
            var routen = new List<(object B, string R)>(); foreach (var b in berge.Where((b, i) => i % 7 == 0).Take(80)) { var r = Ruf("LeichtesteRoute", Id(b)); if (r is not null) routen.Add((b, (string)Pr.E(Pr.E(r, "Route")!, "Id")!)); }
            var exp = routen.Where(x => Exp(x.B)).Take(5).ToList(); var tour = routen.Where(x => !Exp(x.B) && !Abt(x.B)).Take(5).ToList();
            var personen = klettern.Where(x => k.Fahrten.Von(x).Count == 0).Skip(30).Take(8).Prepend(ich).ToList();
            var ab0 = new DateOnly(k.Heute.Year + 2, 5, 10);
            foreach (var w in personen)
                foreach (var (b, route) in exp.Concat(tour))
                {
                    var ziel = Id(b); var wesen = (UInt128)Pr.M(pl, "Wesen", w)!; var ro = Pr.M(pl, "Route", ziel, route)!; var fern = Pr.E(ro, "Route")!; 
                    foreach (var leute in new[] { 0, 1, 2, 3, 4 })
                    {
                        var a = k.Planung.Auskunft(w, ziel, route, ab0, leute); if (a is null) continue;
                        p.P("PlanungSpieler 91 zu wenige Leute", $"Person {w}, {ziel}, Expedition {Exp(b)}, {leute}", Exp(b) ? leute < 3 : leute < 1, Hat(a.Fehlt, Fehlt.Leute));
                    }
                    var t = k.Planung.Auskunft(w, ziel, route, ab0)!;
                    p.P("PlanungSpieler 91 Können fehlt genau bei weniger als null Luft", $"Person {w}, {ziel}, Luft {t.Luft:0.##}", t.Luft < 0, Hat(t.Fehlt, Fehlt.Koennen));
                    p.P("PlanungSpieler 91 Geld", $"Person {w}, {ziel}, hat {t.HatDafuer}, braucht {t.Kosten}", !(bool)Pr.E(Meth("Geld").Invoke(pl, new object?[] { w, ziel, Ruf("Art", b), 2, ab0, t.Bergtage, false, 0L, null, null, -1 })!, "Item1")! , Hat(t.Fehlt, Fehlt.Geld));
                }
            // Luft genau auf null
            foreach (var w in personen.Take(4))
                foreach (var (b, route) in tour.Concat(exp).Take(6))
                {
                    var ro = Pr.M(pl, "Route", Id(b), route)!; var fern = Pr.E(ro, "Route")!; int alt = (int)Pr.E(fern, "Fels")!, altE = (int)Pr.E(fern, "Eis")!; int fels = (int)Math.Floor(k.Leute.Koennen(w, Faehigkeit.Fels)); if (fels < 1 || Hoch(b) >= 6000) continue;
                    foreach (var d in new[] { -1, 0, 1 }) { if (fels + d < 1) continue; Pr.S(fern, "Fels", fels + d); Pr.S(fern, "Eis", 0); var t = k.Planung.Auskunft(w, Id(b), route, ab0)!; p.P("PlanungSpieler 91 Können fehlt genau bei weniger als null Luft", $"Person {w}, Fels {k.Leute.Koennen(w, Faehigkeit.Fels):0.##}, Route {fels + d}, Luft {t.Luft:0.##}", k.Leute.Koennen(w, Faehigkeit.Fels) - (fels + d) < 0, Hat(t.Fehlt, Fehlt.Koennen)); }
                    Pr.S(fern, "Fels", alt); Pr.S(fern, "Eis", altE);
                }
            // Zeit: eine andere Fahrt davor, hinein und danach
            foreach (var w in personen)
            {
                var (b, route) = tour[0]; var a = k.Planung.Auskunft(w, Id(b), route, ab0)!; var reise = k.Zeit.Reise(w, Id(b), ab0); var bis = ab0.AddDays(reise.TageHin + a.Bergtage + reise.TageZurueck);
                foreach (var start in new[] { ab0.AddDays(-40), ab0.AddDays(2), bis.AddDays(30) })
                {
                    var f = k.Fahrten.Plane(new Fahrtplan("planung", Fahrtart.Tour, Id(tour[1].B), "", w, new[] { w, klettern[300] }, start, 3)).Fahrt; if (f is null) continue;
                    var t = k.Planung.Auskunft(w, Id(b), route, ab0)!; bool soll = !k.Fahrten.Frei(w, ab0, bis) || !(bool)Ruf("DarfFehlen", w, ab0, bis.AddDays(-1), Ruf("Gewicht", w, Id(b), route))!;
                    bool ueber = f.Abreise < bis && ab0 < f.Rueckkehr;
                    p.P("PlanungSpieler 91 Zeit fehlt, wenn in der Zeit etwas anderes liegt", $"Person {w}, andere Fahrt {f.Abreise} bis {f.Rueckkehr}, gefragt {ab0} bis {bis}", soll || ueber, Hat(t.Fehlt, Fehlt.Zeit));
                    k.Fahrten.SageAb(f, Platzgrund.KeinGeld);
                }
            }
            // Führung
            foreach (var w in personen)
                foreach (var (b, route) in exp.Take(2).Concat(tour.Take(1)))
                {
                    var wesen = (UInt128)Pr.M(pl, "Wesen", w)!; double hat = k.Leute.Koennen(w, Faehigkeit.Fuehrung); Pr.S(R, "_fuehrungKlein", 0.0); double zusatz = (double)Pr.M(R, "NoetigeFuehrung", true, false, wesen)!;
                    foreach (var d in new[] { -0.001, 0, 0.001 })
                    {
                        Pr.S(R, "_fuehrungKlein", hat - zusatz + d); var t = k.Planung.Auskunft(w, Id(b), route, ab0)!;
                        p.P("PlanungSpieler 91 Führung fehlt, wenn er weniger kann als nötig", $"Person {w}, kann {hat:0.###}, nötig {(Exp(b) ? hat + d : 0):0.###}", Exp(b) ? d > 0 : hat < 0, Hat(t.Fehlt, Fehlt.Fuehrung));
                    }
                    Pr.S(R, "_fuehrungKlein", altF);
                }
            // Genehmigung mit Vorlauf: genau rechtzeitig und einen Tag zu spät
            int gen = 0, mitGen = 0;
            foreach (var w in personen)
                foreach (var b in berge.Where(b => !Abt(b)))
                {
                    if (mitGen >= 6) break; var r = Ruf("LeichtesteRoute", Id(b)); if (r is null) continue; var route = (string)Pr.E(Pr.E(r, "Route")!, "Id")!;
                    var g0 = k.Expeditionen.Genehmigung(w, Id(b), k.Heute.AddMonths(12), 2); if (g0.Stand != Genehmigungsstand.Noetig || g0.VorlaufMonate < 1) continue;
                    var grenze = k.Heute.AddMonths(g0.VorlaufMonate); while (grenze.AddMonths(-g0.VorlaufMonate) < k.Heute) grenze = grenze.AddDays(1);
                    foreach (var ab in new[] { grenze.AddDays(-1), grenze, grenze.AddDays(1) })
                    {
                        var g = k.Expeditionen.Genehmigung(w, Id(b), ab, 2); var t = k.Planung.Auskunft(w, Id(b), route, ab)!; bool darf = (bool)Ruf("Darf", w, b, ab)!;
                        bool soll = !darf || g.Stand == Genehmigungsstand.Noetig && ab.AddMonths(-g.VorlaufMonate) < k.Heute;
                        p.P("PlanungSpieler 91 Genehmigung fehlt, wenn der Vorlauf nicht mehr reicht", $"Person {w}, {Id(b)}, heute {k.Heute}, ab {ab}, Vorlauf {g.VorlaufMonate}, darf {darf}", soll, Hat(t.Fehlt, Fehlt.Genehmigung)); if (soll) gen++; 
                    }
                    mitGen++;
                }
            p.Info($"91 Genehmigung geprüft an {mitGen} Bergen");
            // Wissen
            int wi = 0;
            var unbek = new List<(object B, string R)>(); foreach (var b in berge.Where(b => !Abt(b))) { foreach (var r in ((IEnumerable)Ruf("Routen", Id(b))!).Cast<object>()) { var id = (string)Pr.E(Pr.E(r, "Route")!, "Id")!; var t0 = k.Planung.Auskunft(ich, Id(b), id, ab0); if (t0 is { Unbekannt: > 0 }) { unbek.Add((b, id)); break; } } if (unbek.Count >= 6) break; }
            foreach (var w in personen)
                foreach (var (b, route) in unbek)
                {
                    var t = k.Planung.Auskunft(w, Id(b), route, ab0)!; if (t.Unbekannt <= 0) continue;
                    foreach (var d in new[] { -0.001, 0, 0.001 }) { Grau(t.Unbekannt + d); var u = k.Planung.Auskunft(w, Id(b), route, ab0)!; p.P("PlanungSpieler 92 Wissen fehlt, wenn mehr unbekannt ist als er verträgt", $"Person {w}, {Id(b)}, unbekannt {t.Unbekannt:0.###}, verträgt {t.Unbekannt + d:0.###}", d < 0, Hat(u.Fehlt, Fehlt.Wissen)); }
                    for (int i = 0; i < 3; i++) Pr.S(R, felder[i], altG[i]); wi++;
                }
            p.Info($"92 Wissen Fälle {wi}");
            // Gesundheit
            foreach (var w in personen.Take(5))
            {
                var (b, route) = tour[0]; int bisAb = ab0.DayNumber - Heute();
                foreach (var d in new[] { -1, 0, 1 }) { Krank(w, bisAb + d); var t = k.Planung.Auskunft(w, Id(b), route, ab0)!; bool kann = k.Leute.KannKlettern(w); p.P("PlanungSpieler 92 Gesundheit fehlt, wenn er am Abreisetag noch krank ist", $"Person {w}, krank bis Abreise{d:+0;-0;+0}, kann klettern {kann}", !kann && d >= 0, Hat(t.Fehlt, Fehlt.Gesundheit)); }
                Krank(w, 0); var h = k.Planung.Auskunft(w, Id(b), route, ab0)!; p.P("PlanungSpieler 92 Gesundheit fehlt, wenn er am Abreisetag noch krank ist", $"Person {w}, gesund", false, Hat(h.Fehlt, Fehlt.Gesundheit));
            }
            // Sicherheit und Jahreszeit
            var stufen = new Dictionary<Unsicherheit, int>(); int jz = 0, jzNein = 0;
            foreach (var b in berge.Where(b => !Abt(b)))
            {
                var r = Ruf("LeichtesteRoute", Id(b)); if (r is null) continue; var route = (string)Pr.E(Pr.E(r, "Route")!, "Id")!;
                for (int m = 0; m < 480; m += 5)
                {
                    var ab = new DateOnly(k.Heute.Year, 1, 15).AddMonths(m); if (ab <= k.Heute.AddDays(30)) continue; var s = k.Zeit.Sicherheit(Id(b), ab); stufen.TryGetValue(s, out int z); if (z >= 5 && (jz >= 40 && jzNein >= 40)) continue;
                    var t = k.Planung.Auskunft(ich, Id(b), route, ab); if (t is null) continue;
                    if (z < 5) { stufen[s] = z + 1; p.P("PlanungSpieler 92 unsicher ab Stufe unsicher", $"{Id(b)} {ab}, Stufe {s}", s is Unsicherheit.Unsicher or Unsicherheit.Krieg, Hat(t.Fehlt, Fehlt.Sicherheit)); }
                    bool gut = k.Zeit.GuteMonate(Id(b)).Contains(ab.AddDays(t.Bergtage / 2).Month); if (gut ? jz < 40 : jzNein < 40) { if (gut) jz++; else jzNein++; p.P("PlanungSpieler 92 Jahreszeit fehlt, wenn die Mitte der Zeit in keinen guten Monat fällt", $"{Id(b)} {ab}, Mitte {ab.AddDays(t.Bergtage / 2)}", !gut, Hat(t.Fehlt, Fehlt.Jahreszeit)); }
                }
            }
            p.Info("92 Stufen " + string.Join(" ", stufen.Select(x => $"{x.Key}={x.Value}")) + $", gute Monate {jz}, schlechte {jzNein}");
            // Abenteuer hat keine Jahreszeit
            foreach (var b in berge.Where(Abt).Take(6)) foreach (int m in new[] { 1, 4, 7, 10 }) { var t = k.Planung.Auskunft(ich, Id(b), "", new DateOnly(k.Heute.Year + 1, m, 15)); if (t is null) continue; p.P("PlanungSpieler 92 Abenteuer ohne Jahreszeit", $"{Id(b)} Monat {m}", false, Hat(t.Fehlt, Fehlt.Jahreszeit)); }
            // Glaube: ab 8000 m im Winter
            int gl = 0, glNein = 0;
            foreach (var b in berge.Where(b => !Abt(b) && Hoch(b) >= 7700).OrderByDescending(Hoch))
            {
                var r = Ruf("LeichtesteRoute", Id(b)); if (r is null) continue; var route = (string)Pr.E(Pr.E(r, "Route")!, "Id")!;
                foreach (var w in personen.Take(4)) foreach (int m in new[] { 1, 5 })
                {
                    var ab = new DateOnly(k.Heute.Year + 1, m, 5); var t = k.Planung.Auskunft(w, Id(b), route, ab); if (t is null) continue; bool winter = (bool)Ruf("Winter", b, ab.AddDays(5))!; var ansicht = k.Planung.WasDenktEr(w, Kopfblock.AchttausenderImWinter, Hoch(b));
                    bool soll = Hoch(b) >= 8000 && winter && ansicht == Ansicht.GehtNicht; if (soll) gl++; else glNein++;
                    p.P("PlanungSpieler 92 Glaube fehlt nur am Achttausender im Winter", $"Person {w}, {Id(b)} {Hoch(b)} m, Monat {m}, Winter {winter}, denkt {ansicht}", soll, Hat(t.Fehlt, Fehlt.Glaube));
                }
            }
            p.Info($"92 Glaube fehlt {gl}, nicht {glNein}");
        });

        p.Versuch("Woche in der Fremde", () =>
        {
            var w = ich; var ziel = Fremd(w); var land = ((IReadOnlyList<string>)Pr.E(Pr.E(Pr.M(R, "Berg", ziel)!, "Info")!, "Laender")!)[0];
            foreach (var f in k.Fahrten.Von(w).ToList()) k.Fahrten.SageAb(f, Platzgrund.KeinGeld);
            int miete = (int)Math.Round((double)Pr.M(R, "UnterwegsImMonat", land, k.Heute.Year)! * 7 / 30.4);
            foreach (var d in new[] { -miete, -1, 0, 1, 1000 })
            {
                foreach (var v in k.Vormerkliste.Fuer(w).Where(v => v.Art is "zeit/heim" or "planung/dort").ToList()) k.Vormerkliste.Streiche(v.Nr);
                k.Zeit.BleibeBei(w, ziel); Konto(w, miete + d); int vorher = k.Geld.Konto(w);
                p.Schritt(() => Pr.M(pl, "WocheDort", w));
                bool heim = k.Zeit.WohntBei(w).Length == 0 || Vorm(w).Any(v => v.Art == "zeit/heim");
                p.P("PlanungSpieler 121 ist das Geld weg, fährt er heim", $"Konto {vorher}, Wochenmiete {miete}", miete + d - miete <= 0, heim);
                p.P("PlanungSpieler 121 in einer Woche wieder", $"Konto {vorher}", 1, Zaehl(w, "planung/dort", Heute() + 7));
            }
        });

        p.Versuch("Heimfahren", () =>
        {
            var w = ich; var ziel = Fremd(w);
            void Leer() { foreach (var v in k.Vormerkliste.Fuer(w).Where(v => v.Art is "zeit/heim").ToList()) k.Vormerkliste.Streiche(v.Nr); }
            Leer(); ((IDictionary)Pr.E(p.T("Zeit"), "_bleibt")!).Remove(w); Leer(); Konto(w, 100000); int v0 = k.Geld.Konto(w); p.Schritt(() => k.Planung.FahrHeim(w)); p.P("PlanungSpieler 125 zu Hause kostet Heimfahren nichts", "wohnt zu Hause", $"{v0} 0", $"{k.Geld.Konto(w)} {Vorm(w).Count(v => v.Art == "zeit/heim")}");
            Leer(); k.Zeit.BleibeBei(w, ziel); Konto(w, 5_000_000); v0 = k.Geld.Konto(w); int preis = k.Zeit.Heimweg(w).Kosten; p.Schritt(() => k.Planung.FahrHeim(w)); int nach = k.Geld.Konto(w);
            p.P("PlanungSpieler 125 Heimfahren kostet den Heimweg", $"in {ziel}, Preis {preis}", preis, v0 - nach);
            bool wartet = k.Zeit.WohntBei(w).Length > 0;
            p.Schritt(() => k.Planung.FahrHeim(w)); p.P("PlanungSpieler 125 ein zweites Mal kostet nichts", $"schon unterwegs {Vorm(w).Any(v => v.Art == "zeit/heim")}, wohnt noch dort {wartet}", nach, k.Geld.Konto(w));
            var daheim = Daheim(w); if (daheim.Length > 0) { Leer(); k.Zeit.BleibeBei(w, daheim); v0 = k.Geld.Konto(w); int pr2 = k.Zeit.Heimweg(w).Kosten; p.Schritt(() => k.Planung.FahrHeim(w)); p.P("PlanungSpieler 125 Heimfahren kostet den Heimweg", $"in {daheim}, Preis {pr2}", Math.Max(0, pr2), v0 - k.Geld.Konto(w)); }
        });

        p.Versuch("Nur noch ein zweiter fehlt", () =>
        {
            var w = klettern.First(x => k.Fahrten.Von(x).Count == 0); var neu = Activator.CreateInstance(Typ("Denkstand"), true)!; kopf[w] = neu; var ziel = Id(berge.First(b => !Exp(b) && !Abt(b) && ((IReadOnlyList<string>)Pr.E(Pr.E(b, "Info")!, "Laender")!).Contains((string)Ruf("Landname", ich)!)));
            ((IDictionary)Pr.E(p.T("Zeit"), "_bleibt")!).Remove(ich); Konto(ich, 5_000_000); var frage = Meth("FrageObZweiter"); int nr = 950000;
            void Fall(int diff, string was, int krankTage = 0, bool unterwegs = false)
            {
                foreach (var q in k.Fragen.Offen.Where(q => q.Art == "planung/zweiter").ToList()) k.Fragen.NimmZurueck(q.Nr); foreach (var f in k.Fahrten.Von(ich).ToList()) k.Fahrten.SageAb(f, Platzgrund.KeinGeld);
                var plan = Activator.CreateInstance(planstand, true)!; Pr.S(plan, "Nr", (long)++nr); Pr.S(plan, "Art", Vorhabenart.Tour); Pr.S(plan, "Ziel", ziel); Pr.S(plan, "Tage", 3); var plaene = (IList)Pr.E(neu, "Plaene")!; plaene.Clear(); plaene.Add(plan);
                var ab = k.Heute.AddDays(diff); var bis = ab.AddDays(5); Krank(ich, krankTage);
                Fahrt? lauf = null; if (unterwegs) { lauf = k.Fahrten.Plane(new Fahrtplan("planung", Fahrtart.Tour, ziel, "", ich, new[] { ich, klettern[300] }, ab, 3)).Fahrt; if (lauf is not null) Pr.S(lauf, "Stand", Fahrtstand.AmBerg); }
                var m = (Mitkommer)Meth("WasSagtEr").Invoke(pl, new object?[] { ich, w, ziel, "", ab, bis, Fahrtart.Tour, 2, true }.Concat(Enumerable.Repeat<object?>(Type.Missing, Meth("WasSagtEr").GetParameters().Length - 9)).ToArray())!;
                p.Schritt(() => frage.Invoke(pl, new object[] { w, plan, ab, bis }));
                bool gefragt = k.Fragen.Offen.Any(q => q.Art == "planung/zweiter" && q.Zahl == nr); var imweg = Pr.M(pl, "ImWeg", ich, ab, bis);
                bool soll = !(m.Nein is Neingrund.Verletzt or Neingrund.DarfNicht || imweg is null || diff < 2);
                p.P("PlanungSpieler 142 gefragt wird nur, wenn er könnte und noch zwei Tage sind", $"{was}, Aufbruch heute{diff:+0;-0;+0}, Antwort {m.Nein}, im Weg nicht absagbar {imweg is null}", $"{soll} Plan {(soll ? 1 : 0)}", $"{gefragt} Plan {plaene.Count}");
                if (lauf is not null) { Pr.S(lauf, "Stand", Fahrtstand.Geplant); k.Fahrten.SageAb(lauf, Platzgrund.KeinGeld); }
                Krank(ich, 0);
            }
            foreach (var d in new[] { 0, 1, 2, 3, 40 }) Fall(d, "gesund");
            // ein gesperrtes Land: er darf nicht
            {
                var th = p.T("Expeditionen"); var sperren = (IDictionary)Pr.E(th, "_sperre")!; var typ = th.GetType().GetNestedType("Sperre", BindingFlags.NonPublic)!;
                var altZiel = ziel;
                foreach (var b in berge.Where(b => !Exp(b) && !Abt(b) && !((IReadOnlyList<string>)Pr.E(Pr.E(b, "Info")!, "Laender")!).Contains((string)Ruf("Landname", ich)!)))
                {
                    var land = (string)Pr.E(Pr.M(th, "Regel", ich, Id(b), k.Heute.AddDays(40), 2, 0)!, "Land")!; var sp = Activator.CreateInstance(typ, true)!; Pr.S(sp, "Land", land); Pr.S(sp, "Bis", Heute() + 5000);
                    var liste = (IList)Activator.CreateInstance(typeof(List<>).MakeGenericType(typ))!; liste.Add(sp); sperren[ich] = liste;
                    if (!(bool)Ruf("Darf", ich, b, k.Heute.AddDays(40))!) { ziel = Id(b); break; }
                }
                p.Info($"142 gesperrtes Ziel {ziel}, vorher {altZiel}");
                Fall(40, "Land gesperrt"); sperren.Remove(ich); ziel = altZiel;
            }
            Fall(40, "krank", krankTage: 400); Fall(40, "gerade unterwegs", unterwegs: true); Fall(2, "gerade unterwegs", unterwegs: true);
        });
        p.Ende();
    }
}
