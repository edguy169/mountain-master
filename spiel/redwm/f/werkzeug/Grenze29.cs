using System.Collections;
using System.Reflection;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Planung;
using MountainMaster.Kern.Entscheiden;
namespace Redwm;

public static partial class Befehle
{
    // Liste 3: Routenwahl, Bleiben, Weiterziehen, besseres Angebot
    public static void Grenze29(int saat)
    {
        var p = new Pr(saat, 600, 600); var k = p.K;
        var pl = p.T("Planung"); var R = Pr.E(pl, "R")!; var geld = p.T("Geld"); var leu = p.T("Leute");
        var kopf = (IDictionary)Pr.E(pl, "_kopf")!; object Kopf(int w) => kopf[w]!;
        int Heute() => k.Heute.DayNumber; int RI(string n) => Convert.ToInt32(Pr.E(R, n)); double RD(string n) => Convert.ToDouble(Pr.E(R, n));
        var A = typeof(Karrierewelt).Assembly; Type Art(string n) => A.GetTypes().First(t => t.Name == n);
        MethodInfo Meth(string n) => pl.GetType().GetMethods(Pr.F).Where(x => x.Name == n).OrderByDescending(x => x.GetParameters().Length).First();
        object? Ruf(string n, params object?[] a) => Pr.M(pl, n, a);
        void Konto(int n, int m) { var g = StandVon(k, n); Setze(g, "Seit", k.Heute); Setze(g, "Stand", m); Setze(g, "Summe", 0); }
        var krank = Pr.E(leu, "_krank")!; var gt = krank.GetType().GetGenericArguments()[0];
        void Krank(int w, int tage) { var g = Pr.M(krank, "Finde", w) ?? Activator.CreateInstance(gt, true)!; krank.GetType().GetProperty("Item")!.SetValue(krank, g, new object[] { w }); Pr.S(g, "KrankBis", tage == 0 ? 0 : Heute() + tage); }
        var klettern = p.Alle.Where(w => kopf.Contains(w) && (bool)Pr.M(pl, "Klettert", w)! && k.Leute.KannKlettern(w) && k.Fahrten.Laufende(w) is null && k.Bestand.Alter(w) is > 22 and < 45).ToList();
        var berge = ((IEnumerable)Pr.E(pl, "MitBlatt")!).Cast<object>().ToList(); string Id(object b) => (string)Pr.E(b, "Id")!; double Hoch(object b) => Convert.ToDouble(Pr.E(b, "Hoehe"));
        var denk = Art("Denkstand");

        p.Versuch("Höchstens zehn Linien", () =>
        {
            int max = RI("MerklisteHoechstens"); var w = klettern[0]; var alt = kopf[w]!;
            var linien = berge.SelectMany(b => ((IEnumerable)Ruf("Routen", Id(b))!).Cast<object>().Select(r => (Id(b), (string)Pr.E(Pr.E(r, "Route")!, "Id")!))).Take(max + 5).ToList();
            foreach (var n in new[] { max - 1, max, max + 1, max + 5 })
            {
                var neu = Activator.CreateInstance(denk, true)!; kopf[w] = neu;
                for (int i = 0; i < n; i++) p.Schritt(() => k.Planung.MerkeLinie(w, linien[i].Item1, linien[i].Item2));
                var l = k.Planung.Merkliste(w);
                p.P("PlanungRoute 134 höchstens zehn gemerkte Linien", $"{n} gemerkt, Grenze {max}", $"{Math.Min(n, max)} ab {linien[Math.Max(0, n - max)].Item2}", $"{l.Count} ab {l[0].Route}");
            }
            kopf[w] = alt;
        });

        p.Versuch("Bilder bestellen und Unbekanntes", () =>
        {
            int preis = RI("BildPreis"); var suche = Meth("SucheLinien"); int faelle = 0, grau = 0, durch = 0;
            var felder = new[] { "_grauVorsichtig", "_grauNormal", "_grauMutig" }; var altGrau = felder.Select(f => (double)Pr.E(R, f)!).ToArray();
            void Grau(double g) { foreach (var f in felder) Pr.S(R, f, g); }
            foreach (var w in klettern)
            {
                var wesen = (UInt128)Pr.M(pl, "Wesen", w)!; var kraft = Pr.M(pl, "Kraefte", w)!;
                var traum = k.Planung.Lebenstraum(w); var alt = kopf[w]!;
                int Lauf(int konto, out List<Merklinie> linien)
                {
                    var neu = Activator.CreateInstance(denk, true)!; kopf[w] = neu; var oben = (ICollection<string>)Pr.E(neu, "Oben")!; foreach (var o in (IEnumerable<string>)Pr.E(alt, "Oben")!) oben.Add(o);
                    Konto(w, konto); Mein().Clear(); int vorher = k.Geld.Konto(w); p.Schritt(() => suche.Invoke(pl, new object[] { w, neu, wesen, kraft })); linien = k.Planung.Merkliste(w).ToList(); return vorher - k.Geld.Konto(w);
                }
                SortedSet<string> Mein() => (SortedSet<string>)Pr.E(StandVon(k, w), "Bilder")!;
                // Bildbestand vor jedem Versuch gleich halten
                var vorherBilder = Mein().ToList();
                Grau(1000); int arm = Lauf(20 * preis, out var l1);
                int knapp = Lauf(20 * preis + 1, out var l2);
                if (knapp > 0 && faelle < 8)
                {
                    p.P("PlanungRoute 122 Bilder erst, wenn mehr als das Zwanzigfache da ist", $"Person {w}, genau {20 * preis}", 0, arm);
                    p.P("PlanungRoute 122 Bilder erst, wenn mehr als das Zwanzigfache da ist", $"Person {w}, {20 * preis + 1}, {knapp} M ausgegeben", true, knapp > 0);
                    faelle++;
                }
                if (l2.Count > 0 && grau < 8)
                {
                    var erste = l2[0]; var b = Pr.M(R, "Berg", erste.Ziel)!; var route = Pr.M(pl, "Route", erste.Ziel, erste.Route)!; var fern = Pr.E(route, "Route")!;
                    double u = (double)Ruf("Unbekannt", w, wesen, b, fern)!;
                    foreach (var diff in new[] { -0.001, 0, 0.001 })
                    {
                        Grau(u + diff); Lauf(20 * preis, out var l3); Grau(1000);
                        p.P("PlanungRoute 122 zu Unbekanntes kommt nicht auf die Liste", $"Person {w}, unbekannt {u:0.###}, erlaubt {u + diff:0.###}", diff >= 0, l3.Any(x => x.Route == erste.Route));
                    }
                    grau++;
                }
                kopf[w] = alt; if (faelle >= 8 && grau >= 8) break; if (++durch > 600) break;
            }
            for (int i = 0; i < 3; i++) Pr.S(R, felder[i], altGrau[i]);
            p.Info($"122 Fälle Bilder {faelle}, Unbekanntes {grau}");
        });

        p.Versuch("Tage am Berg", () =>
        {
            var fernR = Pr.E(pl, "FernR")!; var Z = Pr.E(pl, "Z")!; double ab = Convert.ToDouble(Pr.E(fernR, "ExpeditionAb")), rueck = Convert.ToDouble(Pr.E(fernR, "RueckmarschMal"));
            var feld = fernR.GetType().GetProperty("ExpeditionAb")!;
            int Soll(string z, object route, bool gross) { var weg = Pr.E(Pr.M(Z, "Anmarsch", z, k.Heute.Year, false, k.Kern.Marschregeln)!, "Item1")!; double gt2 = Convert.ToDouble(Pr.E(weg, "Gehtage")); int ruhe = Convert.ToInt32(Pr.E(weg, "Ruhetage")); double hm = Convert.ToDouble(Pr.E(Pr.E(route, "Route")!, "Hoehenmeter")); return (int)Math.Ceiling(gt2) + (int)Math.Ceiling(gt2 * rueck) + ruhe + (int)Pr.M(Z, "TageAmBerg", z, gross, gross ? 0.0 : hm)!; }
            var exp = berge.Where(b => (bool)Pr.E(b, "Expedition")!).OrderBy(Hoch).ToList(); var tour = berge.Where(b => !(bool)Pr.E(b, "Expedition")! && !(bool)Pr.E(b, "Abenteuer")!).Take(3);
            exp = exp.Where(b => Pr.M(pl, "LeichtesteRoute", Id(b)) is not null).ToList();
            foreach (var b in exp.Where(b => Hoch(b) >= ab).Take(3).Concat(exp.Where(b => Hoch(b) < ab).TakeLast(3)).Concat(tour))
            {
                var route = Pr.M(pl, "LeichtesteRoute", Id(b)); if (route is null) continue; var rid = (string)Pr.E(Pr.E(route, "Route")!, "Id")!; bool e = (bool)Pr.E(b, "Expedition")!;
                p.P("PlanungRoute 143 wann ein Berg als großer Berg zählt", $"{Id(b)} {Hoch(b)} m, ab {ab}", Soll(Id(b), route, e && Hoch(b) >= ab), k.Planung.Bergtage(Id(b), rid));
            }
            var x = exp.First(b => Hoch(b) >= ab); var rx = Pr.M(pl, "LeichtesteRoute", Id(x))!; var ridx = (string)Pr.E(Pr.E(rx, "Route")!, "Id")!;
            foreach (var d in new[] { -0.5, 0, 0.5 })
            { Pr.S(fernR, "ExpeditionAb", Hoch(x) + d); p.P("PlanungRoute 143 wann ein Berg als großer Berg zählt", $"{Id(x)} {Hoch(x)} m, Grenze {Hoch(x) + d}", Soll(Id(x), rx, d <= 0), k.Planung.Bergtage(Id(x), ridx)); }
            Pr.S(fernR, "ExpeditionAb", ab);
            p.P("PlanungRoute 143 ohne Route gelten die üblichen Tage", Id(x), k.Zeit.Bergtage(Id(x), k.Regeln.Fahrtart(Id(x))), k.Planung.Bergtage(Id(x), ""));
            foreach (var b in berge.Where(b => (bool)Pr.E(b, "Abenteuer")!).Take(3)) p.P("PlanungRoute 143 beim Abenteuer zählen die Abenteuertage", Id(b), k.Zeit.Bergtage(Id(b), Fahrtart.Abenteuer), k.Planung.Bergtage(Id(b), ""));
        });

        string Land(int w) => (string)Ruf("Landname", w)!;
        p.Versuch("Gern dort bleiben", () =>
        {
            var bleibt = Meth("BleibtGern"); var zur = (Func<int, double>)(w => Convert.ToDouble(Ruf("Zurueckgelegt", w)));
            int faelle = 0; var grund = new Dictionary<string, int>();
            foreach (var w in p.Alle.Where(x => kopf.Contains(x) && k.Bestand.Lebt(x) && k.Leute.KannKlettern(x) && !k.Beziehungen.HatPartner(x) && k.Beziehungen.Kinder(x) == 0))
            {
                foreach (var b in berge.Where(b => !(bool)Pr.E(b, "Abenteuer")!).Take(120))
                {
                    var z = Id(b); var info = Pr.E(b, "Info")!; var laender = (IEnumerable<string>)Pr.E(info, "Laender")!; if (laender.Contains(Land(w))) continue;
                    Konto(w, 5_000_000); bool B() => (bool)bleibt.Invoke(pl, new object[] { w, Kopf(w), z })!; if (!B()) continue;
                    double leben = (double)Pr.M(R, "UnterwegsImMonat", laender.First(), k.Heute.Year)!; double grenze = leben + k.Zeit.Reise(w, z, k.Heute).Kosten / 2.0 + zur(w); int g = (int)Math.Ceiling(grenze);
                    // Welche Reise er nimmt, hängt vom Geld ab, darum die Grenze je Kontostand rechnen
                    var werte = new HashSet<int> { 0, g - 1, g, g + 1 }; Konto(w, g); int g2 = (int)Math.Ceiling(leben + k.Zeit.Reise(w, z, k.Heute).Kosten / 2.0 + zur(w)); werte.Add(g2 - 1); werte.Add(g2); werte.Add(g2 + 1);
                    foreach (var m in werte.Order()) { Konto(w, m); double gr = leben + k.Zeit.Reise(w, z, k.Heute).Kosten / 2.0 + zur(w); p.P("PlanungRoute 194 zum Bleiben muss es für einen Monat und die Heimreise reichen", $"Person {w}, {z}, Konto {m}, Grenze bei diesem Stand {gr:0.#}", m >= gr, B()); }
                    Konto(w, 5_000_000); var knapp = (double)Pr.E(Pr.M(krank, "Finde", w) is null ? new { KrankBis = 0.0 } : new { KrankBis = 0.0 }, "KrankBis")!;
                    Krank(w, 200); p.P("PlanungRoute 191 wer krank ist, bleibt nicht", $"Person {w}, {z}", false, B()); Krank(w, 0); p.P("PlanungRoute 191 wer gesund ist und alles passt, bleibt", $"Person {w}, {z}", true, B());
                    var ruhm = p.T("Ruhm"); var namen = Pr.E(ruhm, "_name")!; if (Pr.M(namen, "Finde", w) is { } name) { var st = Pr.E(name, "Stand")!; foreach (var s in new[] { Karrierestand.Halbrente, Karrierestand.Rente }) { Pr.S(name, "Stand", Enum.ToObject(st.GetType(), (int)s)); p.P("PlanungRoute 191 nur wer voll dabei ist, bleibt", $"Person {w}, {s}", false, B()); } Pr.S(name, "Stand", st); }
                    // im eigenen Land bleibt keiner
                    var eigen = berge.FirstOrDefault(q => ((IEnumerable<string>)Pr.E(Pr.E(q, "Info")!, "Laender")!).Contains(Land(w))); if (eigen is not null) p.P("PlanungRoute 191 im eigenen Land ist er schon zuhause", $"Person {w}, {Id(eigen)}", false, (bool)bleibt.Invoke(pl, new object[] { w, Kopf(w), Id(eigen) })!);
                    faelle++; break;
                }
                if (faelle >= 4) break;
            }
            p.Info($"191/194 Fälle {faelle}");
            // Partner, Kinder, Beruf mit Dienst: nie
            int n = 0;
            foreach (var w in p.Alle.Where(x => kopf.Contains(x) && k.Bestand.Lebt(x) && (k.Beziehungen.HatPartner(x) || k.Beziehungen.Kinder(x) > 0 || !(bool)Pr.M(null == null ? Art("Berufe") : Art("Berufe"), "OhneDienst", k.Geld.Beruf(x))!)).Take(12))
            { Konto(w, 5_000_000); var b = berge[n % berge.Count]; n++; p.P("PlanungRoute 191 mit Partner, Kind oder Dienst bleibt keiner", $"Person {w}, Partner {k.Beziehungen.HatPartner(w)}, Kinder {k.Beziehungen.Kinder(w)}, Beruf {k.Geld.Beruf(w)}", false, (bool)bleibt.Invoke(pl, new object[] { w, Kopf(w), Id(b) })!); }
        });

        p.Versuch("Von dort weiter", () =>
        {
            var naechstes = Meth("NaechstesDort"); int mitErgebnis = 0, geld4 = 0, versuche = 0;
            var gebiete = berge.Where(b => !(bool)Pr.E(b, "Abenteuer")!).GroupBy(b => Pr.E(Pr.E(b, "Info")!, "Gebiet")!.ToString()!).Where(g => g.Count() > 5).Select(g => g.ToList()).ToList();
            var frei = klettern.Where(x => k.Fahrten.Von(x).Count == 0).ToList(); int nr = 0;
            (object? Best, int Gefallen1) Replik(int w, object kk, Fahrt f, object hier, DateOnly ab)
            {
                double v = k.Leute.Verfassung(w); var wesen = (UInt128)Pr.M(pl, "Wesen", w)!; var kraft = Pr.M(pl, "Kraefte", w)!; var sinn = Ruf("Sieht", w, kk, wesen, kraft)!; object? best = null; double bg = 0;
                var traumBerg = Pr.E(kk, "Traum") is { } t ? (string?)Pr.E(t, "Berg") : null; var kleine = ((IEnumerable)Pr.E(kk, "Kleine")!).Cast<object>().Select(z => (string)Pr.E(z, "Berg")!).ToList(); var merk = k.Planung.Merkliste(w).Select(m => m.Ziel).ToList();
                foreach (var b in berge)
                {
                    var id = Id(b); var info = Pr.E(b, "Info")!;
                    if (Pr.E(info, "Gebiet")!.ToString() != Pr.E(Pr.E(hier, "Info")!, "Gebiet")!.ToString()) continue;
                    if ((bool)Pr.E(b, "Expedition")! && f.Leute.Count < 2) continue;
                    if (!((bool)Ruf("Darf", w, b, ab)! || k.Expeditionen.WuerdeHeimlich(w, id, ab))) continue;
                    if (!k.Zeit.GuteMonate(id).Contains(ab.Month)) continue;
                    if (k.Zeit.Sicherheit(id, ab) == Unsicherheit.Krieg && !(bool)Pr.M(pl, "Mutig", wesen)!) continue;
                    bool eigen = traumBerg == id || kleine.Contains(id) || merk.Contains(id);
                    if (!eigen && v < 60 || id == f.Ziel) continue;
                    foreach (var r in ((IEnumerable)Ruf("Machbar", kk, id)!).Cast<object>())
                    {
                        var x = Ruf("Bewerte", sinn, b, r, eigen ? Zielgewicht.Gross : v >= 60 ? Zielgewicht.Normal : Zielgewicht.Gross, false, false, RD("ProjektLuftAb"), 0.0, false); if (x is null) continue;
                        double g = (double)Pr.E(x, "Gefallen")! * (eigen ? 4 : 1); if (best is null || g > bg) { best = x; bg = g; }
                    }
                }
                return (best, best is not null && bg >= 1 ? 1 : 0);
            }
            foreach (var g in gebiete)
            {
                foreach (var start in g.Take(3))
                {
                    if (versuche >= 220 || frei.Count < 2 * (versuche + 1)) break;
                    var w = frei[(versuche * 2) % frei.Count]; var partner = frei[(versuche * 2 + 1) % frei.Count]; versuche++;
                    var month = k.Zeit.GuteMonate(Id(start)).FirstOrDefault(); if (month == 0) month = 7;
                    var ab0 = new DateOnly(k.Heute.Year + 2 + nr++ % 20, month, 2);
                    var leute = versuche % 3 == 0 ? new[] { w } : new[] { w, partner };
                    var f = k.Fahrten.Plane(new Fahrtplan("planung", Fahrtart.Tour, Id(start), "", w, leute, ab0, 4)).Fahrt; if (f is null) continue;
                    Konto(w, 20_000_000); var erg = naechstes.Invoke(pl, new object[] { w, Kopf(w), f, false });
                    var ab = f.Rueckkehr; var (best, gut) = Replik(w, Kopf(w), f, start, ab);
                    bool kinder = k.Beziehungen.Kinder(w) > 0 && Pr.M(pl, "Bedeutung", w)!.ToString() != "Lebensinhalt"; bool heim = (bool)Pr.M(R, "HeimMitVerfassung", k.Leute.Verfassung(w))!;
                    bool soll = !heim && !kinder && gut == 1; string warum = kinder ? "Kinder" : heim ? "zu angeschlagen" : gut == 0 ? "nichts Reizvolles" : "";
                    if (soll)
                    {
                        var id = Id(Pr.E(best!, "Berg")!); var route = (string)Pr.E(best!, "Route")!; int tage = k.Planung.Bergtage(id, route); var reise = k.Zeit.Reise(w, id, ab); var bis = ab.AddDays(tage + reise.TageZurueck + reise.TageHin);
                        if (k.Expeditionen.VonHierAus(f.Nr, w, id, ab) == Weiterweg.Nein) { soll = false; warum = "keine Genehmigung"; }
                        else if (!(bool)Ruf("Kalenderfrei", w, Kopf(w), ab, bis, 0L)!) { soll = false; warum = "Kalender"; }
                        else if (!(bool)Ruf("DarfFehlen", w, ab, bis, Convert.ToInt32(Pr.E(best!, "Groesse")) >= Convert.ToInt32(Enum.Parse(Pr.E(best!, "Groesse")!.GetType(), "Gross")) ? Zielgewicht.Gross : Zielgewicht.Normal)!) { soll = false; warum = "darf nicht fehlen"; }
                    }
                    p.P("PlanungRoute 207 welches Ziel in der Gegend in Frage kommt", $"Person {w}, von {Id(start)}, ab {ab}, {leute.Length} Leute, {(soll ? "geht" : "geht nicht: " + warum)}", soll, erg is not null);
                    if (erg is null || !soll) { k.Fahrten.SageAb(f, Platzgrund.KeinGeld); continue; }
                    var wahl = Pr.E(erg, "Item1")!; p.P("PlanungRoute 210 genommen wird, was am meisten reizt", $"Person {w}, von {Id(start)}", Pr.E(best!, "Route"), Pr.E(wahl, "Route"));
                    mitErgebnis++;
                    { var idw = Id(Pr.E(wahl, "Berg")!); int tg = (int)Pr.E(erg, "Item3")!; var s2 = k.Fahrten.Plane(new Fahrtplan("planung", Fahrtart.Tour, Id(start), "", w, new[] { w }, f.Rueckkehr.AddDays(1), 3)).Fahrt; if (s2 is not null) { Konto(w, 20_000_000); p.P("PlanungRoute 210 wenn er da schon etwas vorhat, geht es nicht", $"Person {w}, neue Fahrt ab {s2.Abreise}", false, naechstes.Invoke(pl, new object[] { w, Kopf(w), f, false }) is not null); k.Fahrten.SageAb(s2, Platzgrund.KeinGeld); p.P("PlanungRoute 210 wenn er da schon etwas vorhat, geht es nicht", $"Person {w}, wieder frei", true, naechstes.Invoke(pl, new object[] { w, Kopf(w), f, false }) is not null); } }
                    if (geld4 < 6)
                    {
                        int kosten = (int)Pr.E(erg, "Item4")!; var reise = k.Zeit.Reise(w, Id(Pr.E(wahl, "Berg")!), ab); double zur = Convert.ToDouble(Ruf("Zurueckgelegt", w)), grenze = kosten * 1.3 + reise.Kosten / 2.0 + zur; int gz = (int)Math.Ceiling(grenze);
                        Konto(w, gz); int gz2 = (int)Math.Ceiling(kosten * 1.3 + k.Zeit.Reise(w, Id(Pr.E(wahl, "Berg")!), ab).Kosten / 2.0 + zur);
                        foreach (var m in new HashSet<int> { gz - 1, gz, gz + 1, gz2 - 1, gz2, gz2 + 1 }.Order()) { Konto(w, m); var e2 = naechstes.Invoke(pl, new object[] { w, Kopf(w), f, false }); var kw = e2 is null ? kosten : (int)Pr.E(e2, "Item4")!; double gr = kw * 1.3 + k.Zeit.Reise(w, Id(Pr.E(wahl, "Berg")!), ab).Kosten / 2.0 + zur; p.P("PlanungRoute 211 ohne Geld mit Reserve geht es nicht weiter", $"Person {w}, Konto {m}, Grenze bei diesem Stand {gr:0.#}", m >= gr, e2 is not null); }
                        Konto(w, 20_000_000);
                        Krank(w, 200); var e3 = naechstes.Invoke(pl, new object[] { w, Kopf(w), f, false }); p.P("PlanungRoute 202 wer nicht klettern kann, fährt heim", $"Person {w} krank", false, e3 is not null); Krank(w, 0);
                        p.P("PlanungRoute 202 wer nicht klettern kann, fährt heim", $"Person {w} wieder gesund", true, naechstes.Invoke(pl, new object[] { w, Kopf(w), f, false }) is not null);
                        geld4++;
                    }
                    k.Fahrten.SageAb(f, Platzgrund.KeinGeld);
                }
            }
            // Genehmigung: große Berge der Gegend auf die eigene Merkliste setzen, damit sie gewählt werden
            int ohneErlaubnis = 0, mitErlaubnis = 0; var stark = klettern.Where(x => k.Fahrten.Von(x).Count == 0 && k.Beziehungen.Kinder(x) == 0).OrderByDescending(x => k.Leute.Koennen(x, MountainMaster.Kern.Faehigkeit.Ausdauer)).Take(60).ToList(); int si = 0;
            foreach (var g in gebiete.Where(q => q.Any(b => (bool)Pr.E(b, "Expedition")!) && q.Any(b => !(bool)Pr.E(b, "Expedition")!)))
                foreach (var month in new[] { 4, 7, 9 })
                {
                    if (si + 2 > stark.Count || ohneErlaubnis >= 6 && mitErlaubnis >= 4) break;
                    var w = stark[si]; var partner = stark[si + 1]; var start = g.First(b => !(bool)Pr.E(b, "Expedition")!);
                    var f = k.Fahrten.Plane(new Fahrtplan("planung", Fahrtart.Tour, Id(start), "", w, new[] { w, partner }, new DateOnly(k.Heute.Year + 3 + si % 15, month, 2), 4)).Fahrt; if (f is null) { si += 2; continue; }
                    foreach (var b in g.Where(b => (bool)Pr.E(b, "Expedition")!).Take(12)) { var r = Pr.M(pl, "LeichtesteRoute", Id(b)); if (r is not null) p.Schritt(() => k.Planung.MerkeLinie(w, Id(b), (string)Pr.E(Pr.E(r, "Route")!, "Id")!)); }
                    Konto(w, 20_000_000); var erg = naechstes.Invoke(pl, new object[] { w, Kopf(w), f, false }); var ab = f.Rueckkehr; var (best, gut) = Replik(w, Kopf(w), f, start, ab);
                    if (gut == 1 && !(bool)Pr.M(R, "HeimMitVerfassung", k.Leute.Verfassung(w))!)
                    {
                        var id = Id(Pr.E(best!, "Berg")!); bool nein = k.Expeditionen.VonHierAus(f.Nr, w, id, ab) == Weiterweg.Nein;
                        if (nein) { ohneErlaubnis++; p.P("PlanungRoute 210 ohne Genehmigung geht es nicht", $"Person {w}, {id} ab {ab}", false, erg is not null); }
                        else { int tage = k.Planung.Bergtage(id, (string)Pr.E(best!, "Route")!); var reise = k.Zeit.Reise(w, id, ab); var bis = ab.AddDays(tage + reise.TageZurueck + reise.TageHin); if ((bool)Ruf("Kalenderfrei", w, Kopf(w), ab, bis, 0L)! && (bool)Ruf("DarfFehlen", w, ab, bis, Convert.ToInt32(Pr.E(best!, "Groesse")) >= Convert.ToInt32(Enum.Parse(Pr.E(best!, "Groesse")!.GetType(), "Gross")) ? Zielgewicht.Gross : Zielgewicht.Normal)!) { mitErlaubnis++; p.P("PlanungRoute 210 mit Genehmigung geht es", $"Person {w}, {id} ab {ab}", true, erg is not null); } }
                    }
                    k.Fahrten.SageAb(f, Platzgrund.KeinGeld); si += 2;
                }
            // dazu mit eigener Sperre: dasselbe einmal ohne und einmal mit Sperre im Land
            int gesperrt = 0;
            {
                var th = p.T("Expeditionen"); var sperren = (System.Collections.IDictionary)Pr.E(th, "_sperre")!;
                var typ = th.GetType().GetNestedType("Sperre", System.Reflection.BindingFlags.NonPublic)!;
                int n2 = 0;
                foreach (var w in stark.Skip(20).Take(40))
                {
                    if (gesperrt >= 6) break; var alleTouren = berge.Where(b => !(bool)Pr.E(b, "Expedition")! && !(bool)Pr.E(b, "Abenteuer")!).ToList(); var start = alleTouren[(n2++ * 7) % alleTouren.Count];
                    var f = k.Fahrten.Plane(new Fahrtplan("planung", Fahrtart.Tour, Id(start), "", w, new[] { w, stark[0] }, new DateOnly(k.Heute.Year + 20 + n2 % 10, new[] { 4, 7, 9 }[n2 % 3], 2), 4)).Fahrt; if (f is null) continue;
                    Konto(w, 20_000_000); var erg = naechstes.Invoke(pl, new object[] { w, Kopf(w), f, false });
                    if (erg is not null)
                    {
                        var wahl2 = Pr.E(erg, "Item1")!; var id = Id(Pr.E(wahl2, "Berg")!); var land = ((System.Collections.Generic.IReadOnlyList<string>)Pr.E(Pr.E(Pr.E(wahl2, "Berg")!, "Info")!, "Laender")!)[0];
                        var regel = Pr.M(th, "Regel", w, id, f.Rueckkehr, 2, 0)!; var l2 = (string)Pr.E(regel, "Land")!;
                        var s3 = Activator.CreateInstance(typ, true)!; Pr.S(s3, "Land", l2); Pr.S(s3, "Bis", f.Rueckkehr.DayNumber + 500);
                        var liste = (System.Collections.IList)Activator.CreateInstance(typeof(System.Collections.Generic.List<>).MakeGenericType(typ))!; liste.Add(s3); sperren[w] = liste;
                        var erg2 = naechstes.Invoke(pl, new object[] { w, Kopf(w), f, false });
                        bool nein = k.Expeditionen.VonHierAus(f.Nr, w, id, f.Rueckkehr).ToString() == "Nein";
                        bool gleich = erg2 is not null && Id(Pr.E(Pr.E(erg2, "Item1")!, "Berg")!) == id;
                        gesperrt++; p.P("PlanungRoute 210 ohne Genehmigung geht es nicht", $"Person {w}, {id} in {l2} gesperrt", false, gleich && nein);
                        sperren.Remove(w);
                    }
                    k.Fahrten.SageAb(f, Platzgrund.KeinGeld);
                }
            }
            p.Info($"210 mit Sperre geprüft {gesperrt}");
            p.Info($"210 ohne Genehmigung {ohneErlaubnis}, mit {mitErlaubnis}");
            p.Info($"207 Versuche {versuche}, mit Ziel {mitErgebnis}, Geldgrenze {geld4}");
            int mitKindern = 0;
            foreach (var w in p.Alle.Where(x => kopf.Contains(x) && k.Leute.KannKlettern(x) && k.Beziehungen.Kinder(x) > 0 && Pr.M(pl, "Bedeutung", x)!.ToString() != "Lebensinhalt" && k.Fahrten.Von(x).Count == 0).Take(6))
            { var f = k.Fahrten.Plane(new Fahrtplan("planung", Fahrtart.Tour, Id(gebiete[0][0]), "", w, new[] { w }, k.Heute.AddDays(2000 + 40 * mitKindern++), 4)).Fahrt; if (f is null) continue; Konto(w, 20_000_000); p.P("PlanungRoute 202 mit Kindern fährt er heim, außer das Klettern ist sein Leben", $"Person {w}, Kinder {k.Beziehungen.Kinder(w)}", false, naechstes.Invoke(pl, new object[] { w, Kopf(w), f, false }) is not null); k.Fahrten.SageAb(f, Platzgrund.KeinGeld); }
        });

        var wahlT = Art("Routenwahl");
        p.Versuch("Gleich weiterbuchen", () =>
        {
            var weiter = Meth("Weiter"); var spart = Meth("SpartDieHeimreise"); var frei = klettern.Where(x => k.Fahrten.Von(x).Count == 0).Reverse().ToList(); int gi = 0, nr = 0;
            var tour = berge.Where(b => !(bool)Pr.E(b, "Expedition")! && !(bool)Pr.E(b, "Abenteuer")!).Take(40).ToList();
            var grT = wahlT.GetProperty("Groesse")!.PropertyType;
            foreach (var (allein, groesse) in new[] { (false, "Klein"), (true, "Klein"), (true, "Normal"), (true, "Gross"), (true, "Traum") })
            {
                if (!Enum.IsDefined(grT, groesse)) continue;
                var w = frei[gi++]; var von = tour[0]; var nach = tour[1];
                var f = k.Fahrten.Plane(new Fahrtplan("planung", Fahrtart.Tour, Id(von), "", w, new[] { w }, k.Heute.AddDays(2500 + 50 * nr++), 4)).Fahrt!;
                var blick = Pr.M(pl, "LeichtesteRoute", Id(nach))!;
                var x = Activator.CreateInstance(wahlT, new object?[] { nach, blick, 1.0, 0.0, 5.0, 0.0, 1, Enum.Parse(grT, groesse), false, allein })!;
                Konto(w, 20_000_000); object? neu = null; p.Schritt(() => neu = weiter.Invoke(pl, new object[] { f, x, f.Rueckkehr, 3, 0 }));
                p.P("PlanungRoute 219 allein nur, wenn die Wahl es erlaubt", $"ein Mann, allein erlaubt {allein}, {groesse}", allein, neu is not null);
                if (neu is Fahrt n) { var notiz = ((IDictionary)Pr.E(pl, "_fahrten")!)[n.Nr]!; p.P("PlanungRoute 219 ab groß zählt es als Vorhaben", $"Größe {groesse}", Convert.ToInt32(Enum.Parse(grT, groesse)) >= Convert.ToInt32(Enum.Parse(grT, "Gross")) ? "Projekt" : "Tour", Pr.E(notiz, "Art")!.ToString()); k.Fahrten.SageAb(n, Platzgrund.KeinGeld); }
                if (f.Stand == Fahrtstand.Geplant) k.Fahrten.SageAb(f, Platzgrund.KeinGeld);
            }
            int gut = 0, null0 = 0; var person = frei[gi];
            var weit = berge.Where(b => !(bool)Pr.E(b, "Abenteuer")!).GroupBy(b => Pr.E(Pr.E(b, "Info")!, "Gebiet")!.ToString()).Select(q => q.First()).ToList();
            foreach (var von in tour.Take(12).Concat(weit)) foreach (var nach in tour.Skip(12).Take(12).Concat(weit))
            {
                var f = k.Fahrten.Plane(new Fahrtplan("planung", Fahrtart.Tour, Id(von), "", person, new[] { person }, k.Heute.AddDays(3000), 4)).Fahrt; if (f is null) continue;
                var ab = f.Rueckkehr; var wr = k.Zeit.Weiterreise(Id(von), Id(nach), k.Heute); int preis = wr.Count > 0 ? wr.Min(a => a.Preis) : 0, gespart = (k.Zeit.Reise(person, Id(von), f.Abreise).Kosten + k.Zeit.Reise(person, Id(nach), ab).Kosten) / 2 - preis;
                int leben = (int)((double)Pr.M(R, "UnterwegsImMonat", ((IEnumerable<string>)Pr.E(Pr.E(nach, "Info")!, "Laender")!).First(), ab.Year)! * (ab.DayNumber - Heute()) / 30.4);
                if (gespart <= 0 && null0 >= 12 || gespart > 0 && gut >= 12) { k.Fahrten.SageAb(f, Platzgrund.KeinGeld); continue; }
                Konto(person, 50_000_000); int vorher = k.Geld.Konto(person); p.Schritt(() => spart.Invoke(pl, new object[] { person, f, Id(nach), ab }));
                p.P("PlanungRoute 225 zurück gibt es nur, wenn wirklich gespart wird", $"{Id(von)} nach {Id(nach)}, gespart {gespart}, Wohnen {leben}", Math.Max(0, gespart) - leben, k.Geld.Konto(person) - vorher);
                if (gespart > 0) gut++; else null0++; k.Fahrten.SageAb(f, Platzgrund.KeinGeld);
            }
            p.Info($"225 mit Ersparnis {gut}, ohne {null0}");
        });

        p.Versuch("Besseres Angebot", () =>
        {
            var frei = klettern.Where(x => k.Fahrten.Von(x).Count == 0).Skip(20).ToList(); int gi = 0, nr = 0;
            var tour = berge.Where(b => !(bool)Pr.E(b, "Expedition")! && !(bool)Pr.E(b, "Abenteuer")!).Take(30).Select(Id).ToList(); var exp = berge.Where(b => (bool)Pr.E(b, "Expedition")!).Take(30).Select(Id).ToList();
            var antworten = new Dictionary<string, int>();
            foreach (var art in new[] { Fahrtart.Tour, Fahrtart.Expedition })
            {
                int frist = RI(art == Fahrtart.Expedition ? "FristExpedition" : "FristTour");
                for (int i = 0; i < 12 && gi + 2 <= frei.Count; i++)
                {
                    var leiter = frei[gi++]; var w = frei[gi++]; var z = (art == Fahrtart.Tour ? tour : exp)[i];
                    var f = k.Fahrten.Plane(new Fahrtplan("planung", art, z, "", leiter, new[] { leiter, w }, k.Heute.AddDays(3500 + 60 * nr++), art == Fahrtart.Tour ? 4 : 40)).Fahrt; if (f is null) continue;
                    var echt = f.Abreise; var neuZiel = exp[(i + 13) % exp.Count];
                    foreach (var d in new[] { -1, 0, 1 })
                    {
                        Pr.S(f, "Abreise", k.Heute.AddDays(frist + d));
                        foreach (var konto in new[] { -500, 3000, 400000 })
                        {
                            Konto(w, konto);
                            var a = (Zielgewicht)Ruf("Gewicht", w, f.Ziel, f.Route)!; var n = (Zielgewicht)Ruf("Gewicht", w, neuZiel, "")!;
                            bool bezahlt = d <= 0; double verlust = bezahlt ? k.Geld.Kosten(w, f.Ziel, f.Art, f.Leute.Count, f.Abreise, f.BergBis.DayNumber - f.BergAb.DayNumber + 1).Posten.Where(q => q.Was is Zahlgrund.Traeger or Zahlgrund.Reise or Zahlgrund.Genehmigung).Sum(q => q.Betrag) / (double)f.Leute.Count : 0;
                            double da = Math.Max(0, k.Geld.Konto(w)); int kosten = 5000; var wesen = (UInt128)Pr.M(pl, "Wesen", w)!;
                            var soll = (Angebotsantwort)Pr.M(R, "Angebot", a, n, false, verlust, da, (double)kosten, da - verlust + (n >= Zielgewicht.Gross ? k.Geld.TrautSichKredit(w, n == Zielgewicht.Traum) : 0), true, wesen, k.Beziehungen.Sympathie(w, f.Leiter) >= RD("FreundAb"))!;
                            var ist = k.Planung.BesseresAngebot(w, f, neuZiel, "", kosten);
                            antworten[soll.ToString()] = antworten.GetValueOrDefault(soll.ToString()) + 1;
                            p.P("PlanungRoute 232 besseres Angebot: was schon bezahlt ist, zählt als Verlust", $"{art}, Person {w}, Abreise in {frist + d} Tagen (Frist {frist}), Konto {konto}, Verlust {verlust:0}", soll, ist);
                            p.P("PlanungRoute 233 besseres Angebot: Antwort", $"{art}, Person {w}, Konto {konto}, Frist{d:+0;-0;+0}", soll, ist);
                        }
                    }
                    Pr.S(f, "Abreise", echt); k.Fahrten.SageAb(f, Platzgrund.KeinGeld);
                }
            }
            p.Info("232 Antworten " + string.Join(", ", antworten.Select(q => q.Key + " " + q.Value)));
        });
        p.Ende();
    }
}
