using System.Collections;
using MountainMaster.Kern.Karriere;
namespace Redwm;

public static partial class Befehle
{
    // Liste 3: Teambildung, zweiter Teil (Winter, Krieg, Mindestzahl, besseres Angebot, Einladung an den Spieler, Nachrücker)
    public static void Grenze27(int saat)
    {
        var p = new Pr(saat, 500, 700); var k = p.K;
        var pl = p.T("Planung"); var R = Pr.E(pl, "R")!; var bez = p.T("Beziehungen"); var leu = p.T("Leute"); var zeit = p.T("Zeit");
        var kopf = (IDictionary)Pr.E(pl, "_kopf")!; object Kopf(int w) => kopf[w]!; IList Plaene(int w) => (IList)Pr.E(Kopf(w), "Plaene")!;
        int Heute() => k.Heute.DayNumber; int RI(string n) => Convert.ToInt32(Pr.E(R, n)); double RD(string n) => Convert.ToDouble(Pr.E(R, n));
        void Konto(int n, int m) { var g = StandVon(k, n); Setze(g, "Seit", k.Heute); Setze(g, "Stand", m); Setze(g, "Summe", 0); }
        var A = typeof(Karrierewelt).Assembly; Type Art(string n) => A.GetTypes().First(t => t.Name == n);
        var krank = Pr.E(leu, "_krank")!; var gt = krank.GetType().GetGenericArguments()[0];
        void Krank(int w, int tage) { var g = Pr.M(krank, "Finde", w) ?? Activator.CreateInstance(gt, true)!; krank.GetType().GetProperty("Item")!.SetValue(krank, g, new object[] { w }); Pr.S(g, "KrankBis", tage == 0 ? 0 : Heute() + tage); }
        void Vertraut(int wer, int zu, double v, double s = 70) { p.Schritt(() => Pr.M(bez, "Trage", wer, zu)); var c = Pr.M(bez, "Suche", wer, zu)!; Pr.S(c, "Vertrauen", v); Pr.S(c, "Sympathie", s); Pr.S(c, "Am", Heute()); }
        var was = pl.GetType().GetMethods(Pr.F).Where(x => x.Name == "WasSagtEr").OrderByDescending(x => x.GetParameters().Length).First();
        object Sagt(int wer, int fragt, string z, DateOnly von, DateOnly bis, int zahlt = -1) => was.Invoke(pl, new object?[] { wer, fragt, z, "", von, bis, k.Regeln.Fahrtart(z), 2, true, null, zahlt, false })!;
        string Nein(object m) => Pr.E(m, "Nein")!.ToString()!; bool Ja(object m) => (bool)Pr.E(m, "Ja")!;
        var klettern = p.Alle.Where(w => kopf.Contains(w) && (bool)Pr.M(pl, "Klettert", w)! && k.Leute.KannKlettern(w) && k.Bestand.Alter(w) is > 22 and < 45 && k.Fahrten.Laufende(w) is null).ToList();
        var wesen = (Func<int, ulong>?)null;
        bool Hat(int w, string e) => (bool)Pr.M(R, "Hat", Pr.M(pl, "Wesen", w), e)!;
        var tourZiel = k.Fahrten.Alle.Where(x => x.Art == Fahrtart.Tour).Select(x => x.Ziel).First();
        var bergListe = ((IEnumerable)Pr.E(pl, "MitBlatt")!).Cast<object>().ToList();
        var planTyp = Art("Planstand");
        object NeuerPlan(string z, DateOnly ab, long nr, Vorhabenart art = Vorhabenart.Projekt) { var x = Activator.CreateInstance(planTyp, true)!; Pr.S(x, "Nr", nr); Pr.S(x, "Art", art); Pr.S(x, "Ziel", z); Pr.S(x, "Ab", ab.DayNumber); Pr.S(x, "Tage", 4); return x; }
        var trommle = pl.GetType().GetMethod("Trommle", Pr.F)!;
        bool Trommle(int w, object x2) { bool r = false; Plaene(w).Clear(); Plaene(w).Add(x2); p.Schritt(() => r = (bool)trommle.Invoke(pl, new object[] { w, Kopf(w), x2 })!); Plaene(w).Clear(); return r; }

        p.Versuch("Krieg", () =>
        {
            var w = klettern.First(x => !(bool)Pr.M(pl, "Mutig", Pr.M(pl, "Wesen", x))!); int faelle = 0;
            foreach (var z in bergListe.Select(b => (string)Pr.E(b, "Id")!))
            {
                for (int m = 0; m < 300 && faelle < 3; m++)
                {
                    var von = new DateOnly(k.Heute.Year, 1, 10).AddMonths(m); if (von < k.Heute.AddDays(30)) continue; if (k.Zeit.Sicherheit(z, von) != Unsicherheit.Krieg) continue;
                    var fragt = klettern.First(x => x != w); Vertraut(w, fragt, 95, 95); var antwort = Nein(Sagt(w, fragt, z, von, von.AddDays(20)));
                    if (antwort is "DarfNicht" or "Verletzt" or "MachtErNie" or "AnderePlaene") continue;
                    p.P("PlanungMitkommen 27 Kriegsgebiet nur für Mutige", $"{z} ab {von}, nicht mutig", "Kriegsgebiet", antwort);
                    var mutig = klettern.FirstOrDefault(x => x != fragt && (bool)Pr.M(pl, "Mutig", Pr.M(pl, "Wesen", x))!);
                    if (mutig != 0) { Vertraut(mutig, fragt, 95, 95); p.P("PlanungMitkommen 27 Kriegsgebiet nur für Mutige", $"{z} ab {von}, mutig", false, Nein(Sagt(mutig, fragt, z, von, von.AddDays(20))) == "Kriegsgebiet"); }
                    faelle++; break;
                }
                if (faelle >= 3) break;
            }
            p.Info($"Kriegsfälle {faelle}");
        });

        p.Versuch("Winter ab dem sechsten Tag", () =>
        {
            int faelle = 0;
            foreach (var w in klettern.Where(x => Hat(x, "nie winter")).Take(3))
            {
                var fragt = klettern.First(x => x != w); Vertraut(w, fragt, 95, 95); var b = Pr.M(R, "Berg", tourZiel)!;
                // erster Tag im Winter
                var d = new DateOnly(k.Heute.Year + 2, 8, 1); while (!(bool)Pr.M(pl, "Winter", b, d)!) d = d.AddDays(1);
                foreach (var off in new[] { -1, 0, 1 })
                {
                    var von = d.AddDays(-5 + off); var antwort = Nein(Sagt(w, fragt, tourZiel, von, von.AddDays(7)));
                    if (off >= 0 && antwort != "MachtErNie") { p.Info($"27 Person {w}: Antwort stattdessen {antwort}"); continue; } p.P("PlanungMitkommen 27 Winter zählt am sechsten Tag", $"Person {w}, sechster Tag ist Winteranfang{off:+0;-0;+0}", off >= 0, antwort == "MachtErNie");
                }
                faelle++;
            }
            p.Info($"Winterfälle {faelle}");
        });

        // Gemeinsames für die Teamfälle: nur die genannten Leute sind gesund
        void Nur(int leiter, IReadOnlyCollection<int> gesund) { foreach (var x in ((IEnumerable<int>)Pr.M(pl, "Fragbare", leiter, "")!).Concat(p.Alle).Distinct().Where(x => x != leiter).ToList()) Krank(x, gesund.Contains(x) ? 0 : 20000); foreach (var x in gesund) Krank(x, 0); }
        void Alle() { foreach (var x in p.Alle) if (Pr.M(krank, "Finde", x) is { } g && Convert.ToInt32(Pr.E(g, "KrankBis")) > Heute() + 5000) Pr.S(g, "KrankBis", 0); }

        p.Versuch("Mindestzahl", () =>
        {
            var leiter = klettern.First(x => !Hat(x, "mag allein")); var andere = klettern.Where(x => x != leiter && x != k.Spieler).Take(40).ToList(); int nr = 0, faelle = 0;
            var ziele = new[] { (tourZiel, false) }.Concat(bergListe.Where(b => (bool)Pr.E(b, "Expedition")!).Select(b => ((string)Pr.E(b, "Id")!, true))).ToList();
            int niedrig = 0, hoch = 0; var post = new List<string>(); k.Verteiler.Hoere<Abgesagt>("pruefM1", m => post.Add($"{m.Wer} nein {m.Grund}")); k.Verteiler.Hoere<Zugesagt>("pruefM2", m => post.Add($"{m.Wer} ja"));
            foreach (var (z, exp) in ziele)
            {
                var b = Pr.M(R, "Berg", z)!; int hoehe = Convert.ToInt32(Pr.E(b, "Hoehe")); int mind = exp ? hoehe >= 7000 ? 4 : 3 : 2;
                if (exp && (mind == 3 ? niedrig : hoch) >= 2) continue;
                var gut = pl.GetType().GetMethod("GutGenug", Pr.F)!; var route = Pr.M(pl, "Route", z, ""); var ab = new DateOnly(k.Heute.Year + 3, 7, 1).AddDays(45 * nr++);
                Konto(leiter, 20_000_000); var willig = new List<int>();
                foreach (var x in andere) { if (willig.Count >= mind + 2) break; if (!(bool)gut.Invoke(pl, new object?[] { leiter, x, b, route })!) continue; Konto(x, 20_000_000); Vertraut(x, leiter, 95, 95); Vertraut(leiter, x, 60, 99 - willig.Count); if (Ja(Sagt(x, leiter, z, ab, ab.AddDays(60)))) willig.Add(x); }
                if (willig.Count < mind - 1) continue;
                var gesehen = new HashSet<int>();
                for (int anzahl = 0; anzahl <= willig.Count; anzahl++)
                {
                    var gesund = willig.Take(anzahl).ToList(); Nur(leiter, gesund); var x2 = NeuerPlan(z, ab, 800000 + nr * 100 + anzahl); post.Clear(); bool ging = Trommle(leiter, x2); int team = 1 + post.Count(q => q.EndsWith(" ja"));
                    int fn = (int)Pr.E(x2, "Fahrt")!; var f = fn == 0 ? null : k.Fahrten.Finde(fn);
                    if (gesehen.Add(team - mind) && team - mind is >= -2 and <= 1) p.P("PlanungMitkommen 111 unter der Mindestzahl keine Fahrt", $"{z} ({hoehe} m, {(exp ? "Expedition" : "Tour")}), Team {team} von mindestens {mind}", team >= mind, ging);
                    if (f is { Stand: Fahrtstand.Geplant }) k.Fahrten.SageAb(f, Platzgrund.KeinGeld); ab = ab.AddDays(45);
                }
                p.Info($"111 {z}: Teamgrößen gesehen {string.Join(",", gesehen.Select(g => g + mind).Order())}");
                Alle(); if (exp) { if (mind == 3) niedrig++; else hoch++; } faelle++; if (niedrig >= 2 && hoch >= 2) break;
            }
            p.Info($"111 Ziele geprüft {faelle}, Expeditionen unter 7000 {niedrig}, darüber {hoch}");
        });

        p.Versuch("Einer muss es können", () =>
        {
            var leiter = klettern.First(x => !Hat(x, "mag allein")); var gut = pl.GetType().GetMethod("GutGenug", Pr.F)!; var b = Pr.M(R, "Berg", tourZiel)!; var route = Pr.M(pl, "LeichtesteRoute", tourZiel)!;
            var x = klettern.First(c => { if (c == leiter) return false; if (!(bool)gut.Invoke(pl, new object?[] { leiter, c, b, route })!) return false; Konto(c, 20_000_000); Vertraut(c, leiter, 95, 95); return Ja(Sagt(c, leiter, tourZiel, new DateOnly(k.Heute.Year + 5, 7, 1), new DateOnly(k.Heute.Year + 5, 7, 8))); });
            Konto(leiter, 20_000_000); Vertraut(leiter, x, 60, 99);
            double Luft(int m) { var g = Pr.M(pl, "Geschaetzt", leiter, m); return (double)Pr.M(pl, "Luft", g, Pr.E(route, "Route")!)!; }
            double max = Math.Max(Luft(leiter), Luft(x)), alt = RD("ProjektLuftAb"); int nr = 0;
            foreach (var d in new[] { -.001, 0, .001 })
            {
                Nur(leiter, new[] { x }); Pr.S(R, "ProjektLuftAb", max + d); var ab = new DateOnly(k.Heute.Year + 5, 7, 1).AddDays(45 * nr++);
                var x2 = NeuerPlan(tourZiel, ab, 810000 + nr); Pr.S(x2, "Route", Pr.E(Pr.E(route, "Route")!, "Id")); bool ging = Trommle(leiter, x2); int fn = (int)Pr.E(x2, "Fahrt")!;
                p.P("PlanungMitkommen 112 einer im Team muss es schaffen", $"bester Spielraum {max:0.###}, Schwelle {max + d:0.###}", d <= 0, ging);
                if (fn != 0 && k.Fahrten.Finde(fn) is { Stand: Fahrtstand.Geplant } f) k.Fahrten.SageAb(f, Platzgrund.KeinGeld); Alle();
            }
            Pr.S(R, "ProjektLuftAb", alt);
        });

        p.Versuch("Umsonst erst ab der zweiten Hälfte", () =>
        {
            var expZiele = bergListe.Where(b => (bool)Pr.E(b, "Expedition")!).Select(b => (string)Pr.E(b, "Id")!).ToList(); int max = RI("GefragtHoechstens"); var gut = pl.GetType().GetMethod("GutGenug", Pr.F)!;
            var reihenfolge = new List<string>(); var gefragte = new List<int>();
            k.Verteiler.Hoere<Abgesagt>("pruefAb", m => { gefragte.Add(m.Wer); reihenfolge.Add("nein " + m.Grund); }); k.Verteiler.Hoere<Zugesagt>("pruefZu", m => { gefragte.Add(m.Wer); reihenfolge.Add("ja"); });
            var ab = new DateOnly(k.Heute.Year + 6, 7, 1); int besteZahl = 0, besterStand = 100; var gruende = new Dictionary<string, int>();
            foreach (var z in expZiele.SelectMany(z => klettern.Where(x => !Hat(x, "mag allein")).Take(12), (z, l) => (z, l)).Take(3000).Select(q => q))
            {
                var (zz, leiter) = z; var b = Pr.M(R, "Berg", zz)!; var route = Pr.M(pl, "Route", zz, ""); Konto(leiter, 50_000_000);
                var arm = new List<int>(); var reise = k.Zeit.Reise(leiter, zz, ab); var bis = ab.AddDays(reise.TageHin + 4 + reise.TageZurueck);
                foreach (var x in ((IEnumerable<int>)Pr.M(pl, "Fragbare", leiter, zz)!).ToList())
                {
                    if (arm.Count >= max) break; if (x == k.Spieler || !(bool)gut.Invoke(pl, new object?[] { leiter, x, b, route })!) continue;
                    Konto(x, besterStand); Vertraut(x, leiter, 95, 40); Vertraut(leiter, x, 40, 40);
                    if (k.Beziehungen.Mentor(x) == leiter) continue; var ohne = Nein(Sagt(x, leiter, zz, ab, bis)); var frei = Ja(Sagt(x, leiter, zz, ab, bis, 0));
                    var key = ohne + "/" + frei; gruende[key] = gruende.GetValueOrDefault(key) + 1; if (ohne == "KeinGeld" && frei && k.Fahrten.Frei(x, ab, bis)) arm.Add(x);
                }
                if (arm.Count > besteZahl) besteZahl = arm.Count; if (arm.Count < 8) { Alle(); continue; }
                int grenze = Math.Min(max, arm.Count) - 1; Pr.S(R, "GefragtHoechstens", grenze);
                Nur(leiter, arm); gefragte.Clear(); reihenfolge.Clear(); var x2 = NeuerPlan(zz, ab, 820000); bool ging = Trommle(leiter, x2);
                p.Info($"107 {zz}: {arm.Count} Leute ohne Geld, Antworten der Reihe nach {string.Join("; ", reihenfolge.Take(max))}; Grenze für den Test {grenze}");
                Pr.S(R, "GefragtHoechstens", max); for (int i = 0; i < Math.Min(reihenfolge.Count, grenze); i++) if (i >= grenze / 2 - 1 && i <= grenze / 2 + 1 || i == 0) p.P("PlanungMitkommen 107 umsonst erst, wenn schon viele abgesagt haben", $"{i + 1}. Gefragter bei Grenze {grenze}", i + 1 > grenze / 2, reihenfolge[i] == "ja");
                var fn = (int)Pr.E(x2, "Fahrt")!; if (fn != 0 && k.Fahrten.Finde(fn) is { Stand: Fahrtstand.Geplant } f) k.Fahrten.SageAb(f, Platzgrund.KeinGeld); Alle(); break;
            }
            p.Info($"107 größte Zahl passender Leute {besteZahl}; Antworten {string.Join(", ", gruende.OrderByDescending(g => g.Value).Take(6).Select(g => g.Key + " " + g.Value))}");
        });

        p.Versuch("Den Spieler dazufragen", () =>
        {
            FragtSeiten.Fragt = true; var ich = k.Spieler; Krank(ich, 0); var leiter = klettern.First(x => x != ich && !Hat(x, "mag allein"));
            var ziele = bergListe.Where(q => !(bool)Pr.E(q, "Expedition")!).Select(q => (string)Pr.E(q, "Id")!).ToList();
            var darf = pl.GetType().GetMethod("Darf", Pr.F)!; ziele = ziele.Where(z => (bool)darf.Invoke(pl, new object?[] { ich, Pr.M(R, "Berg", z), k.Heute.AddDays(40) })!).ToList(); p.Info($"115 Spieler aus {Pr.E(Pr.M(bez, "Wer", ich)!, "Land")}, darf zu {ziele.Count} Zielen"); var antworten = ziele.Take(300).Select(z => Nein(Sagt(ich, leiter, z, k.Heute.AddDays(40), k.Heute.AddDays(46)))).ToList(); p.Info($"115 Antworten des Spielers {string.Join(", ", antworten.GroupBy(q => q).Select(g => g.Key + " " + g.Count()))}");
            var tourZiel = ziele.Take(300).Where((z, i) => antworten[i] is not ("DarfNicht" or "Verletzt")).FirstOrDefault(z => (bool)pl.GetType().GetMethod("GutGenug", Pr.F)!.Invoke(pl, new object?[] { leiter, ich, Pr.M(R, "Berg", z), Pr.M(pl, "LeichtesteRoute", z) })!) ?? ziele[0];
            p.Info($"115 Ziel {tourZiel}");
            var gut = pl.GetType().GetMethod("GutGenug", Pr.F)!; var b = Pr.M(R, "Berg", tourZiel)!; var route = Pr.M(pl, "Route", tourZiel, "");
            Krank(ich, 0); p.Info($"Spieler {ich} gut genug {(bool)gut.Invoke(pl, new object?[] { leiter, ich, b, route })!}");
            var ab0 = k.Heute.AddDays(1);
            var x = klettern.First(c => { if (c == leiter || c == ich || !(bool)gut.Invoke(pl, new object?[] { leiter, c, b, route })!) return false; Konto(c, 20_000_000); Vertraut(c, leiter, 95, 95); return Ja(Sagt(c, leiter, tourZiel, k.Heute.AddDays(30), k.Heute.AddDays(36))); });
            Konto(leiter, 20_000_000); Vertraut(leiter, ich, 60, 99); Vertraut(leiter, x, 60, 98);
            int Fragen(string art) => k.Fragen.Offen.Count(q => q.Art == art);
            void Zuerst() => Pr.S(Kopf(leiter), "Zuerst", ich);
            foreach (var tage in new[] { 40, 2, 1 })
            {
                Nur(leiter, new[] { x, ich }); Zuerst(); var ab = k.Heute.AddDays(tage); var x2 = NeuerPlan(tourZiel, ab, 830000 + tage); int vorher = Fragen("planung/mitkommen"); bool ging = Trommle(leiter, x2); int fn = (int)Pr.E(x2, "Fahrt")!;
                var f = fn == 0 ? null : k.Fahrten.Finde(fn);
                p.Info($"115 in {tage} Tagen: Fahrt {(f is null ? "keine" : f.Stand.ToString())}");
                if (f is { Stand: Fahrtstand.Geplant }) p.P("PlanungMitkommen 115 der Spieler wird nur gefragt, wenn noch Zeit ist", $"Abreise in {tage} Tagen", tage > 1, Fragen("planung/mitkommen") > vorher);
                if (f is { Stand: Fahrtstand.Geplant }) k.Fahrten.SageAb(f, Platzgrund.KeinGeld); Alle();
            }
            // 111: nur der Spieler wäre da, dann wird er als Zweiter gefragt
            Nur(leiter, new[] { ich }); Zuerst(); var y = NeuerPlan(tourZiel, k.Heute.AddDays(50), 840000); int v2 = Fragen("planung/zweiter"); var m2 = Sagt(ich, leiter, tourZiel, k.Heute.AddDays(50), k.Heute.AddDays(56)); p.Info($"111 Spieler würde sagen {Ja(m2)} {Nein(m2)}"); bool g2 = Trommle(leiter, y);
            p.P("PlanungMitkommen 111 nur der Spieler: er wird gefragt", "Team sonst nur der Leiter", true, g2);
            p.Info($"111 Fragen an den Zweiten: {v2} vorher, {Fragen("planung/zweiter")} nachher"); Alle(); FragtSeiten.Fragt = false;
        });

        p.Versuch("Nachrücker nur unter den Ersten", () =>
        {
            var ersetze = pl.GetType().GetMethod("Ersetze", Pr.F)!; int altMax = RI("GefragtHoechstens"); var gut = pl.GetType().GetMethod("GutGenug", Pr.F)!; var b = Pr.M(R, "Berg", tourZiel)!; var route = Pr.M(pl, "Route", tourZiel, "");
            var rechnet = pl.GetType().GetMethod("Rechnet", Pr.F)!;
            var leiter = klettern.First(x => k.Fahrten.Von(x).Count == 0); var zweiter = klettern.First(x => x != leiter && k.Fahrten.Von(x).Count == 0); int nr = 0;
            foreach (var d in new[] { -1, 0, 1 })
            {
                if (k.Fahrten.Von(leiter).Count > 5) break;
                var ab = new DateOnly(k.Heute.Year + 8, 7, 1).AddDays(60 * nr++);
                var f = k.Fahrten.Plane(new Fahrtplan("planung", Fahrtart.Tour, tourZiel, "", leiter, new[] { leiter, zweiter }, ab, 4)).Fahrt!;
                var reihe = ((IEnumerable<int>)Pr.M(pl, "Fragbare", leiter, tourZiel)!).ToList(); int pos = -1, ersatz = 0;
                for (int i = 2; i < reihe.Count && pos < 0; i++) { var c = reihe[i]; if (c == k.Spieler || f.Leute.Contains(c) || !(bool)gut.Invoke(pl, new object?[] { leiter, c, b, route })! || !k.Fahrten.Frei(c, f.Abreise, f.Rueckkehr)) continue; Konto(c, 20_000_000); Vertraut(c, leiter, 95, 95); var s = (object)was.Invoke(pl, new object?[] { c, leiter, tourZiel, "", f.Abreise, f.Rueckkehr, f.Art, 2, false, null, -1, false })!; if (Ja(s) && (bool)rechnet.Invoke(pl, new object[] { c, f, 4 })!) { pos = i + 1; ersatz = c; } }
                if (ersatz == 0) { p.Info("142 kein passender Ersatz gefunden"); break; }
                // die Reihenfolge ändert sich durch das Vertrauen, darum neu bestimmen
                foreach (var c in p.Alle) if (c != ersatz && c != leiter && c != zweiter && reihe.Contains(c)) Krank(c, 20000);
                reihe = ((IEnumerable<int>)Pr.M(pl, "Fragbare", leiter, tourZiel)!).ToList(); pos = reihe.IndexOf(ersatz) + 1;
                Pr.S(R, "GefragtHoechstens", pos + d); p.Schritt(() => ersetze.Invoke(pl, new object[] { f, zweiter }));
                if (d >= 0 && !f.Leute.Contains(ersatz)) { var s2 = was.Invoke(pl, new object?[] { ersatz, leiter, tourZiel, f.Route, f.Abreise, f.Rueckkehr, f.Art, f.Leute.Count, false, null, -1, false })!; p.Info($"142 Leute {string.Join(",", f.Leute)}, Stand {f.Stand}, Abreise {f.Abreise}, Route '{f.Route}', Antwort {Ja(s2)} {Nein(s2)}, frei {k.Fahrten.Frei(ersatz, f.Abreise, f.Rueckkehr)}, rechnet {rechnet.Invoke(pl, new object[] { ersatz, f, f.BergBis.DayNumber - f.BergAb.DayNumber + 1 })}"); }
                p.P("PlanungMitkommen 142 nachgerückt wird nur, wer früh genug dran ist", $"Ersatz an Stelle {pos}, Grenze {pos + d}", d >= 0, f.Leute.Contains(ersatz));
                Pr.S(R, "GefragtHoechstens", altMax); Alle(); if (f.Stand == Fahrtstand.Geplant) k.Fahrten.SageAb(f, Platzgrund.KeinGeld);
            }
        });
        p.Ende();
    }
}
