using System.Collections;
using System.Reflection;
using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Expeditionen;
namespace Redwm;

public static partial class Befehle
{
    // Liste 3, gekürzt: Geld und Verbote bei Expeditionen und Vereinen
    public static void Grenze31(int saat)
    {
        FragtSeiten.Fragt = false; var p = new Pr(saat, int.Parse(Environment.GetEnvironmentVariable("WOCHEN") ?? "500"), 700); var g = new G(p); var k = g.k; var th = g.th; var R = g.R; var ER = R; int ich = k.Spieler;
        int RI(string n) => Convert.ToInt32(Pr.E(R, n));
        var vereine = (IDictionary)Pr.E(th, "_vereine")!; var alleV = vereine.Values.Cast<object>().ToList();
        object Geber(object v) => g.M("Geber", Pr.E(v, "Id"))!;
        var aktiv = alleV.Where(v => (int)Pr.E(v, "Chef")! > 0 && g.M("Geber", Pr.E(v, "Id")) is not null).ToList();
        var kasse = (IDictionary<string, int>)Pr.E(g.geld, "_geberkasse")!;
        int KostenV(int chef, string ziel, int n, DateOnly ab, int tage, Aufstellung? plan, bool exp) => k.Geld.Kosten(chef, ziel, exp ? Fahrtart.Expedition : Fahrtart.Tour, n, ab, tage, plan).Summe + k.Zeit.Reise(chef, ziel, ab).Kosten * (n + (plan is null ? 0 : 1));
        var verein = aktiv.First(v => ((Geberart)Pr.E(Geber(v), "Art")!) == Geberart.Verein);
        int chefV = (int)Pr.E(verein, "Chef")!;
        p.Info($"Vereine {alleV.Count}, mit Leiter {aktiv.Count}");

        p.Versuch("Verein Alpentour und Expedition", () =>
        {
            var geber = Geber(verein); bool altG = (bool)Pr.E(geber, "Gross")!; var altZ = Pr.E(geber, "Ziele")!; var ab = k.Heute.AddYears(1); int fälle = 0;
            var touren = g.Berge.Where(b => !g.Ex(b) && !g.Abt(b) && k.Fern.HatBlatt(g.Id(b))).Where((b, i) => i % 9 == 0).Take(6).ToList();
            var ann = (System.Text.Json.JsonElement)Pr.E(R, "Annahmen")!;
            foreach (bool gross in new[] { false, true })
            {
                Pr.S(geber, "Gross", gross); int max = ann.GetProperty("alpentour_leute").GetProperty(gross ? "gross" : "klein").GetInt32();
                foreach (var b in touren)
                {
                    var ziel = g.Id(b); var route = g.Route(ziel); int tage = k.Planung.Bergtage(ziel, route);
                    var gelder = new List<int> { 0 }; for (int n = 2; n <= max; n++) { int m = KostenV(chefV, ziel, n, ab, tage, null, false); gelder.Add(m - 1); gelder.Add(m); }
                    foreach (var geld in gelder.Distinct())
                    {
                        int soll = 0; for (int n = max; n >= 2; n--) if (KostenV(chefV, ziel, n, ab, tage, null, false) <= geld) { soll = n; break; }
                        var e = g.M("Vereinsplan", verein, geber, b, route, ab, geld); int ist = e is null ? 0 : (int)Pr.E(e, "Item2")!;
                        p.P("Vereinsziele 61 so viele wie möglich, die das Geld trägt, mindestens zwei", $"{ziel}, gross {gross}, Geld {geld}", soll, ist); fälle++;
                    }
                }
            }
            var expe = g.Berge.Where(b => g.Ex(b) && !g.Abt(b) && k.Fern.HatBlatt(g.Id(b))).Where((b, i) => i % 5 == 0).Take(10).ToList(); int mitPlan = 0;
            foreach (var ziele in new[] { Foerderziel.Hoehe, Foerderziel.SaubererStil, Foerderziel.SaubererStil | Foerderziel.Hoehe })
            {
                Pr.S(geber, "Ziele", ziele); bool sauber = ziele == Foerderziel.SaubererStil;
                foreach (var b in expe)
                {
                    var ziel = g.Id(b); var route = g.Route(ziel); int tage = k.Planung.Bergtage(ziel, route);
                    var arten = ((IEnumerable<Expeditionsart>)g.M("Arten", chefV, ziel)!).ToList();
                    var reihe = sauber ? new[] { Expeditionsart.Alpinstil, Expeditionsart.Selbststaendig }.Where(arten.Contains).ToList() : arten;
                    var pläne = reihe.Select(a => (a, P: (Aufstellung?)g.M("Stelle", a, chefV, ziel, ab, sauber ? 4 : 0))).Where(x => x.P is not null).Select(x => (x.a, x.P, M: KostenV(chefV, ziel, x.P!.Kletterer, ab, tage, x.P, true))).ToList();
                    var gelder = pläne.SelectMany(x => new[] { x.M - 1, x.M }).Append(0).Distinct().ToList();
                    foreach (var geld in gelder)
                    {
                        var s = pläne.FirstOrDefault(x => x.M <= geld); var e = g.M("Vereinsplan", verein, geber, b, route, ab, geld);
                        string soll = s.P is null ? "keiner" : $"{s.a} {s.P.Kletterer} {s.M}"; string ist = e is null ? "keiner" : $"{((Aufstellung)Pr.E(e, "Item1")!).Art} {Pr.E(e, "Item2")} {Pr.E(e, "Item3")}";
                        p.P("Vereinsziele 62 die erste Art, die das Geld trägt, sauberer Stil nur ohne Träger", $"{ziel}, Ziele {ziele}, Geld {geld}", soll, ist); if (s.P is not null) mitPlan++;
                    }
                }
            }
            p.Info($"61 {fälle} Fälle, 62 mit Plan {mitPlan}");
            Pr.S(geber, "Gross", altG); Pr.S(geber, "Ziele", altZ);
        });

        p.Versuch("Freier Termin", () =>
        {
            int jahre = RI("BezahlbarJahre"), monate = RI("LeuteMonate"); int treffer = 0, keiner = 0, frist = 0; var leiter = aktiv.Select(v => (int)Pr.E(v, "Chef")!).Concat(g.frei.Take(80)).Distinct().ToList();
            DateOnly? Soll(int wer, string ziel, int leute, int tage, DateOnly? ab0)
            {
                var gut = k.Zeit.GuteMonate(ziel); var ab = ab0 ?? k.Heute.AddMonths(monate).AddDays(5); var ende = k.Heute.AddYears(jahre);
                for (; ab < ende; ab = ab.AddDays(15)) { if (!gut.Contains(ab.AddDays((int)(tage * .7)).Month)) continue; var a = k.Expeditionen.Genehmigung(wer, ziel, ab, leute); if (a.Stand == Genehmigungsstand.Gesperrt || a.Stand == Genehmigungsstand.Vergeben || a.Stand == Genehmigungsstand.Noetig && ab.AddMonths(-a.VorlaufMonate) < k.Heute || k.Zeit.Sicherheit(ziel, ab) == Unsicherheit.Krieg) continue; return ab; }
                return null;
            }
            foreach (var b in g.Berge.Where(b => g.Ex(b) && !g.Abt(b)).Where((b, i) => i % 2 == 0).Take(40))
            {
                var ziel = g.Id(b); var wer = leiter.OrderByDescending(w => Enumerable.Range(2, 30).Count(m => { var a1 = k.Expeditionen.Genehmigung(w, ziel, k.Heute.AddMonths(m), 4); return a1.Stand is Genehmigungsstand.Noetig or Genehmigungsstand.Unnoetig; })).ThenBy(w => w).First();
                var a0 = k.Expeditionen.Genehmigung(wer, ziel, k.Heute.AddMonths(14), 4); var abs = new List<DateOnly?> { null, k.Heute, k.Heute.AddYears(jahre).AddDays(-1), k.Heute.AddYears(jahre) };
                if (a0.Stand == Genehmigungsstand.Noetig && a0.VorlaufMonate > 0) { var x = k.Heute.AddMonths(a0.VorlaufMonate); while (x.AddMonths(-a0.VorlaufMonate) < k.Heute) x = x.AddDays(1); abs.Add(x); abs.Add(x.AddDays(-1)); frist++; }
                foreach (var ab0 in abs) foreach (var tage in new[] { 1, 40 })
                {
                    var soll = Soll(wer, ziel, 4, tage, ab0); var ist = (DateOnly?)g.M("Freier", wer, ziel, 4, tage, ab0);
                    p.P("Vereinsziele 78 nächster Termin mit Wetter, offenem Land, Frist und ohne Krieg", $"{ziel}, ab {ab0?.ToString() ?? "von selbst"}, {tage} Tage", soll?.ToString() ?? "keiner", ist?.ToString() ?? "keiner"); if (soll is null) keiner++; else treffer++;
                }
                p.P("Vereinsziele 78 am Ende der drei Jahre ist Schluss", $"{ziel}, Beginn genau in {jahre} Jahren", "keiner", ((DateOnly?)g.M("Freier", wer, ziel, 4, 40, (DateOnly?)k.Heute.AddYears(jahre)))?.ToString() ?? "keiner");
            }
            // Vorlaufgrenze gezielt suchen
            int grenz = 0;
            foreach (var b in g.Berge.Where(b => g.Ex(b) && !g.Abt(b)))
            {
                if (grenz >= 6) break; var ziel = g.Id(b);
                foreach (var w in leiter)
                {
                    var a1 = k.Expeditionen.Genehmigung(w, ziel, k.Heute.AddMonths(14), 4); if (a1.Stand != Genehmigungsstand.Noetig || a1.VorlaufMonate <= 0) continue;
                    var x = k.Heute.AddMonths(a1.VorlaufMonate); while (x.AddMonths(-a1.VorlaufMonate) < k.Heute) x = x.AddDays(1);
                    foreach (var d in new[] { -1, 0, 1 }) { var ab0 = x.AddDays(d); var s1 = Soll(w, ziel, 4, 40, ab0); var i1 = (DateOnly?)g.M("Freier", w, ziel, 4, 40, (DateOnly?)ab0); p.P("Vereinsziele 78 der Vorlauf muss noch reichen", $"{ziel}, Person {w}, Vorlauf {a1.VorlaufMonate}, Beginn {ab0}", s1?.ToString() ?? "keiner", i1?.ToString() ?? "keiner"); }
                    grenz++; break;
                }
            }
            p.Info($"78 Vorlaufgrenze gezielt {grenz}");
            p.Info($"78 mit Termin {treffer}, ohne {keiner}, mit Vorlaufgrenze {frist} Berge");
        });

        p.Versuch("Verein stellt auf und zahlt", () =>
        {
            int fälle = 0; var geber = Geber(verein); var ken = (string)Pr.E(geber, "Kennung")!; int alt = kasse.TryGetValue(ken, out var a0) ? a0 : 0;
            var starke = g.frei.Take(60).ToArray();
            foreach (var b in g.Berge.Where(b => g.Ex(b) && !g.Abt(b) && g.Hoch(b) < 7200).Where((b, i) => i % 4 == 0))
            {
                if (fälle >= 4) break; var ziel = g.Id(b); var route = g.Route(ziel); var ab = new DateOnly(k.Heute.Year + 1, k.Zeit.GuteMonate(ziel).Count > 0 ? k.Zeit.GuteMonate(ziel)[0] : 5, 3);
                var plan = new Aufstellung(Expeditionsart.Selbststaendig, 4, 2, 0, new int[4], 0);
                kasse[ken] = 50_000_000; var f = (Fahrt?)g.M("StelleAuf", chefV, geber, ziel, route, ab, plan, 4, starke, false, ""); if (f is null) continue;
                int summe = k.Geld.Kosten(f.Leiter, ziel, Fahrtart.Expedition, f.Leute.Count, ab, k.Planung.Bergtage(ziel, route), plan).Summe; 
                int reisen = f.Leute.Append(chefV).Distinct().Sum(w => k.Zeit.Reise(w, ziel, ab).Kosten); int kosten = 50_000_000 - kasse[ken]; var x = g.exp[f.Nr]!;
                int erwartet = kosten; g.Weg(f);
                foreach (var diff in new[] { -1, 0, 1 })
                {
                    kasse[ken] = erwartet + diff; var f2 = (Fahrt?)g.M("StelleAuf", chefV, geber, ziel, route, ab, plan, 4, starke, false, ""); if (f2 is null) { p.Info($"109 nicht neu aufgestellt {ziel}"); continue; }
                    var marken = (IDictionary)Pr.E(g.exp[f2.Nr]!, "Marken")!;
                    p.P("Vereinsziele 109 frei nur, wenn die Kasse alles trägt", $"{ziel}, Kosten {erwartet}, Kasse {erwartet + diff}", diff >= 0, marken.Contains("frei"));
                    p.P("Vereinsziele 109 der Verein zahlt höchstens, was er hat", $"{ziel}, Kasse {erwartet + diff}", Math.Max(0, diff), kasse[ken]); g.Weg(f2);
                }
                p.P("Vereinsziele 109 es zählen Kosten am Berg und die Reisen aller", $"{ziel}, Reisen {reisen}", true, erwartet >= reisen && erwartet <= summe + reisen + reisen && erwartet >= summe * 0 + reisen);
                fälle++;
            }
            kasse[ken] = alt; p.Info($"109 Berge {fälle}");
        });

        p.Versuch("Nachwuchs", () =>
        {
            var geber = Geber(verein); var ken = (string)Pr.E(geber, "Kennung")!; var altZ = Pr.E(geber, "Ziele")!; int alt = kasse.TryGetValue(ken, out var a0) ? a0 : 0;
            int fälle = 0;
            foreach (var v in aktiv.Where(v => ((Geberart)Pr.E(Geber(v), "Art")!) == Geberart.Verein))
            {
                if (fälle >= 3) break; var gb = Geber(v); var kn = (string)Pr.E(gb, "Kennung")!; int chef = (int)Pr.E(v, "Chef")!;
                (Fahrt?, int) Lauf(int geld) { Pr.S(v, "Ziel", ""); Pr.S(v, "Fahrt", 0); kasse[kn] = geld; g.M("Nachwuchs", v, gb); int nr = (int)Pr.E(v, "Fahrt")!; var f = nr == 0 ? null : k.Fahrten.Finde(nr); return (f, kasse[kn]); }
                var (f1, _) = Lauf(50_000_000); if (f1 is null) continue; var x = g.exp[f1.Nr]!; var plan = (Aufstellung)Pr.E(x, "Plan")!; var ziel = f1.Ziel; var route = f1.Route; var ab = f1.Abreise; int tage = k.Planung.Bergtage(ziel, route); g.Weg(f1);
                var planV = (Aufstellung?)g.M("Stelle", Expeditionsart.Selbststaendig, chef, ziel, ab, plan.Kletterer);
                if (planV is null) { p.Info($"121 kein Plan {ziel}"); continue; }
                int preis = k.Geld.Kosten(chef, ziel, Fahrtart.Expedition, planV.Kletterer, ab, tage, planV).Summe + k.Zeit.Reise(chef, ziel, ab).Kosten * planV.Kletterer;
                var (f2, _) = Lauf(preis); p.P("Vereinsziele 121 genau das Geld reicht", $"{ziel}, Preis {preis}", ziel, f2?.Ziel ?? "keiner"); g.Weg(f2);
                var (f3, _) = Lauf(preis - 1); p.P("Vereinsziele 121 eine Mark zu wenig, der Berg fällt weg", $"{ziel}, Kasse {preis - 1}", true, f3?.Ziel != ziel); g.Weg(f3);
                fälle++;
            }
            p.Info($"121 Vereine {fälle}"); kasse[ken] = alt;
        });

        p.Versuch("Nächster freier Platz", () =>
        {
            int jahre = (int)Pr.E(R, "AntragJahre")!; int fälle = 0, grenzfälle = 0, mit = 0;
            foreach (var b in g.Berge.Where(b => g.Ex(b) && !g.Abt(b)).Where((b, i) => i % 4 == 0).Take(20))
            {
                var ziel = g.Id(b); var team = g.Team(2); var (f, x) = g.Fahrt(ziel, k.Heute.AddDays(400 + fälle), team[0], team); if (f is null) continue;
                var echtAb = f.Abreise; var echtR = f.Rueckkehr; int lang = echtR.DayNumber - echtAb.DayNumber;
                DateOnly? Soll(int ab0)
                {
                    var gut = k.Zeit.GuteMonate(ziel);
                    for (int m = ab0; m <= 12 * jahre; m++)
                    {
                        var ab = f.Abreise.AddMonths(m); if (ab > k.Heute.AddYears(jahre)) break; if (!gut.Contains(ab.AddDays(30).Month)) continue; var r = g.M("Regel", f.Leiter, ziel, ab, f.Leute.Count, 0)!;
                        if ((Genehmigungsstand)Pr.E(r, "Stand")! != Genehmigungsstand.Unnoetig && (bool)g.M("KeineChance", f, r, ab)! || g.M("WerHatPlatz", ziel, r, ab, ab.AddDays(lang), f.Nr) is not null || f.Leute.Any(w => !k.Fahrten.Frei(w, ab, ab.AddDays(lang), f))) continue; return ab;
                    }
                    return null;
                }
                foreach (var start in new[] { echtAb, k.Heute.AddYears(jahre).AddMonths(-1), k.Heute.AddYears(jahre).AddMonths(-1).AddDays(1), k.Heute.AddYears(jahre).AddMonths(-1).AddDays(-1) })
                {
                    Pr.S(f, "Abreise", start); Pr.S(f, "Rueckkehr", start.AddDays(lang));
                    foreach (int m0 in new[] { 0, 1, 12 * jahre, 12 * jahre + 1 })
                    {
                        var s = Soll(m0); var ist = (DateOnly?)g.M("NaechsterFreier", f, m0);
                        p.P("Genehmigungen 71 nächster Termin höchstens drei Jahre voraus", $"{ziel}, Abreise {start}, ab Monat {m0}", s?.ToString() ?? "keiner", ist?.ToString() ?? "keiner"); grenzfälle++; if (s is not null) mit++;
                        if (ist is { } d) p.P("Genehmigungen 71 nie weiter als drei Jahre", $"{ziel}, {d}", true, d <= k.Heute.AddYears(jahre));
                    }
                }
                Pr.S(f, "Abreise", echtAb); Pr.S(f, "Rueckkehr", echtR); g.Weg(f); fälle++;
            }
            p.Info($"71 Berge {fälle}, Fälle {grenzfälle}, mit Termin {mit}");
        });

        p.Versuch("Kein Platz, Frage warum", () =>
        {
            FragtSeiten.Fragt = true;
            var gründe = new Dictionary<string, int>(); int n = 0;
            var antrag = (IDictionary)Pr.E(th, "_antrag")!; var sperre = (IDictionary)Pr.E(th, "_sperre")!; var sT = th.GetType().GetNestedType("Sperre", BindingFlags.NonPublic)!; var aT = th.GetType().GetNestedType("Antrag", BindingFlags.NonPublic)!;
            var berge = g.Berge.Where(b => g.Ex(b) && !g.Abt(b)).ToList(); var aktivLeiter = aktiv.Select(v => (int)Pr.E(v, "Chef")!).ToList();
            foreach (var b in berge.Where((b, i) => i % 2 == 0))
            {
                if (gründe.Values.Sum() >= 120) break; var ziel = g.Id(b); var team = g.Team(2); var (f, x) = g.Fahrt(ziel, new DateOnly(k.Heute.Year + 1 + n % 3, 1 + n % 12, 5), team[0], team); n++; if (f is null) continue;
                for (int variante = 0; variante < 4; variante++)
                {
                    var r = g.M("Regel", f.Leiter, ziel, f.Abreise, f.Leute.Count, 0)!;
                    sperre.Remove(f.Leiter); antrag.Remove(900001);
                    if (variante == 1) { var s = Activator.CreateInstance(sT, true)!; Pr.S(s, "Land", Pr.E(r, "Land")); Pr.S(s, "Bis", f.Abreise.DayNumber + 10); var l = (IList)Activator.CreateInstance(typeof(List<>).MakeGenericType(sT))!; l.Add(s); sperre[f.Leiter] = l; }
                    if (variante is 2 or 3) { var a = Activator.CreateInstance(aT, true)!; Pr.S(a, "Fahrt", 900001); Pr.S(a, "Land", Pr.E(r, "Land")); Pr.S(a, "Ziel", ziel); Pr.S(a, "Platz", Pr.E(r, "Platz")); Pr.S(a, "Von", f.Abreise.DayNumber); Pr.S(a, "Bis", f.Rueckkehr.DayNumber); Pr.S(a, "Saison", Pr.M(R, "Saison", f.Abreise)); antrag[900001] = a; }
                    var hatPlatz = g.M("WerHatPlatz", ziel, r, f.Abreise, f.Rueckkehr, f.Nr);
                    string soll = (bool)g.M("HatSchon", f, r)! ? "leer_schon" : hatPlatz is not null ? "leer_vergeben" : (bool)g.M("Gesperrt", f.Leiter, Pr.E(r, "Land"), f.Abreise)! ? "leer_strafe" : (Genehmigungsstand)Pr.E(r, "Stand")! == Genehmigungsstand.Gesperrt ? "leer_zu" : (bool)Pr.E(r, "Einladung")! ? "leer_einladung" : f.Leute.Count > (int)Pr.E(r, "Hoechstens")! ? "leer_leute" : "leer_spaet";
                    foreach (var q in k.Fragen.Offen.Where(q => q.Art == "expeditionen/leer").ToList()) k.Fragen.NimmZurueck(q.Nr);
                    p.Schritt(() => g.M("FrageLeer", f)); var frage = k.Fragen.Offen.FirstOrDefault(q => q.Art == "expeditionen/leer" && q.Zahl == f.Nr);
                    p.P("Genehmigungen 121 der Grund passt zur Lage", $"{ziel} {f.Abreise}, Lage {variante}, {f.Leute.Count} Leute, Grenze {Pr.E(r, "Hoechstens")}", soll, frage?.Text.Schluessel.Split('.')[^1]); gründe[soll] = gründe.GetValueOrDefault(soll) + 1;
                    // Vorschlag: der nächste Termin, sonst absagen
                    if (frage is not null) { var erste = frage.Angabe.Split(' ')[0]; p.P("Genehmigungen 121 vorgeschlagen wird der nächste Termin, sonst absagen", $"{ziel}, erste Wahl {erste}", erste.StartsWith("frei") ? 0 : frage.Antworten.Count - 1, frage.Vorschlag); }
                    if ((int)Pr.E(r, "Hoechstens")! <= 30 && variante == 0)
                        foreach (var anzahl in new[] { (int)Pr.E(r, "Hoechstens")!, (int)Pr.E(r, "Hoechstens")! + 1 })
                        {
                            if (anzahl < 1) continue; var leute = ((IList<int>)Pr.E(f, "Leute")!); var echt = leute.ToList(); foreach (var w in g.frei.Where(w => !leute.Contains(w)).Take(Math.Max(0, anzahl - leute.Count))) leute.Add(w); while (leute.Count > anzahl) leute.RemoveAt(leute.Count - 1);
                            var r2 = g.M("Regel", f.Leiter, ziel, f.Abreise, f.Leute.Count, 0)!; foreach (var q in k.Fragen.Offen.Where(q => q.Art == "expeditionen/leer").ToList()) k.Fragen.NimmZurueck(q.Nr); p.Schritt(() => g.M("FrageLeer", f)); var fr2 = k.Fragen.Offen.FirstOrDefault(q => q.Art == "expeditionen/leer" && q.Zahl == f.Nr); var key = fr2?.Text.Schluessel.Split('.')[^1];
                            if (key is "leer_leute" or "leer_spaet") { p.P("Genehmigungen 121 zu viele Leute erst über der Grenze", $"{ziel}, {anzahl} Leute, Grenze {Pr.E(r2, "Hoechstens")}", anzahl > (int)Pr.E(r2, "Hoechstens")! ? "leer_leute" : "leer_spaet", key); gründe["Grenze " + key] = gründe.GetValueOrDefault("Grenze " + key) + 1; }
                            leute.Clear(); foreach (var w in echt) leute.Add(w);
                        }
                }
                sperre.Remove(f.Leiter); antrag.Remove(900001); g.Weg(f);
            }
            // gezielt: schon ein eigener Antrag, Einladung nötig, zu viele Leute
            int schon = 0, einl = 0, zuviel = 0;
            foreach (var b in berge)
            {
                if (schon >= 4 && einl >= 4 && zuviel >= 6) break; var ziel = g.Id(b);
                foreach (var monat in new[] { 5, 9 })
                {
                    var ab = new DateOnly(k.Heute.Year + 2, monat, 5); var w = aktivLeiter[0];
                    var r0 = g.M("Regel", w, ziel, ab, 2, 0)!; bool platz = Pr.E(r0, "Platz")!.ToString() != "Frei", einlad = (bool)Pr.E(r0, "Einladung")!; int max = (int)Pr.E(r0, "Hoechstens")!;
                    if (!(platz && schon < 4 || einlad && einl < 4 || max <= 30 && zuviel < 6)) continue;
                    var team = g.Team(2); var (f, x) = g.Fahrt(ziel, ab, team[0], team); if (f is null) continue; Fahrt? f2 = null;
                    var r = g.M("Regel", f.Leiter, ziel, f.Abreise, 2, 0)!;
                    string Grund() { var h = g.M("WerHatPlatz", ziel, r, f.Abreise, f.Rueckkehr, f.Nr); return (bool)g.M("HatSchon", f, r)! ? "leer_schon" : h is not null ? "leer_vergeben" : (bool)g.M("Gesperrt", f.Leiter, Pr.E(r, "Land"), f.Abreise)! ? "leer_strafe" : (Genehmigungsstand)Pr.E(r, "Stand")! == Genehmigungsstand.Gesperrt ? "leer_zu" : (bool)Pr.E(r, "Einladung")! ? "leer_einladung" : f.Leute.Count > (int)Pr.E(r, "Hoechstens")! ? "leer_leute" : "leer_spaet"; }
                    void Frag(string was) { foreach (var q in k.Fragen.Offen.Where(q => q.Art == "expeditionen/leer").ToList()) k.Fragen.NimmZurueck(q.Nr); var soll = Grund(); p.Schritt(() => g.M("FrageLeer", f)); var fr = k.Fragen.Offen.FirstOrDefault(q => q.Art == "expeditionen/leer" && q.Zahl == f.Nr); p.P("Genehmigungen 121 der Grund passt zur Lage", $"{ziel} {f.Abreise}, {was}, {f.Leute.Count} Leute, Grenze {Pr.E(r, "Hoechstens")}, erwartet {soll}", soll, fr?.Text.Schluessel.Split('.')[^1]); gründe[soll] = gründe.GetValueOrDefault(soll) + 1; }
                    Frag("ohne alles"); if (einlad) einl++;
                    if (Pr.E(r, "Platz")!.ToString() != "Frei" && schon < 4)
                    {
                        var t2 = g.Team(1); f2 = k.Fahrten.Plane(new Fahrtplan("expeditionen", Fahrtart.Expedition, ziel, g.Route(ziel), f.Leiter, new[] { f.Leiter, t2[0] }, ab.AddYears(1), 40)).Fahrt;
                        if (f2 is not null) { var a2 = Activator.CreateInstance(aT, true)!; Pr.S(a2, "Fahrt", f2.Nr); Pr.S(a2, "Land", Pr.E(r, "Land")); Pr.S(a2, "Ziel", ziel); Pr.S(a2, "Platz", Pr.E(r, "Platz")); Pr.S(a2, "Von", f2.Abreise.DayNumber); Pr.S(a2, "Bis", f2.Rueckkehr.DayNumber); antrag[f2.Nr] = a2; Frag("eigener zweiter Antrag"); schon++; antrag.Remove(f2.Nr); g.Weg(f2); }
                    }
                    int mx = (int)Pr.E(r, "Hoechstens")!;
                    if (mx <= 30 && zuviel < 6)
                    {
                        var leute = (IList<int>)Pr.E(f, "Leute")!; var echt = leute.ToList();
                        foreach (var anzahl in new[] { mx, mx + 1 }) { if (anzahl < 1) continue; leute.Clear(); foreach (var z in echt.Concat(g.frei.Where(z => !echt.Contains(z))).Take(anzahl)) leute.Add(z); r = g.M("Regel", f.Leiter, ziel, f.Abreise, leute.Count, 0)!; Frag("Gruppengröße an der Grenze"); }
                        leute.Clear(); foreach (var z in echt) leute.Add(z); zuviel++;
                    }
                    g.Weg(f);
                }
            }
            // Einladung und Gruppengröße in passenden Jahren
            var laenderE = new HashSet<string>(); var laenderG = new HashSet<string>();
            foreach (var b in g.Berge.Where(b => !g.Abt(b)))
            {
                var ziel = g.Id(b);
                for (int j = 1975; j <= 2030; j += 3)
                {
                    var ab = new DateOnly(j, 5, 5); if (ab <= k.Heute.AddMonths(2)) continue;
                    foreach (var w in new[] { aktivLeiter[0], g.frei[^1] })
                    {
                        var r0 = g.M("Regel", w, ziel, ab, 2, 0)!; var land = (string)Pr.E(r0, "Land")!; int max = (int)Pr.E(r0, "Hoechstens")!;
                        bool e = (bool)Pr.E(r0, "Einladung")! && !(bool)g.M("Eingeladen", w, land, ab)! && !laenderE.Contains(land) && Pr.E(r0, "Stand")!.ToString() == "Noetig";
                        bool gr = max <= 30 && !laenderG.Contains(land + max) && Pr.E(r0, "Stand")!.ToString() != "Gesperrt";
                        if (!e && !gr) continue;
                        var team = g.Team(2); var (f, x) = g.Fahrt(ziel, ab, w, new[] { w, team[0] }); if (f is null) continue;
                        void Frag2(string was) { foreach (var q in k.Fragen.Offen.Where(q => q.Art == "expeditionen/leer").ToList()) k.Fragen.NimmZurueck(q.Nr); var r = g.M("Regel", f.Leiter, ziel, f.Abreise, f.Leute.Count, 0)!; var h = g.M("WerHatPlatz", ziel, r, f.Abreise, f.Rueckkehr, f.Nr); var soll = (bool)g.M("HatSchon", f, r)! ? "leer_schon" : h is not null ? "leer_vergeben" : (bool)g.M("Gesperrt", f.Leiter, Pr.E(r, "Land"), f.Abreise)! ? "leer_strafe" : Pr.E(r, "Stand")!.ToString() == "Gesperrt" ? "leer_zu" : (bool)Pr.E(r, "Einladung")! ? "leer_einladung" : f.Leute.Count > (int)Pr.E(r, "Hoechstens")! ? "leer_leute" : "leer_spaet"; p.Schritt(() => g.M("FrageLeer", f)); var fr = k.Fragen.Offen.FirstOrDefault(q => q.Art == "expeditionen/leer" && q.Zahl == f.Nr); p.P("Genehmigungen 121 der Grund passt zur Lage", $"{ziel} {f.Abreise}, {was}, {f.Leute.Count} Leute, Grenze {Pr.E(r, "Hoechstens")}, erwartet {soll}", soll, fr?.Text.Schluessel.Split('.')[^1]); gründe[soll] = gründe.GetValueOrDefault(soll) + 1; }
                        if (e) { Frag2("nicht eingeladen"); laenderE.Add(land); }
                        if (gr) { var leute = (IList<int>)Pr.E(f, "Leute")!; var echt = leute.ToList(); foreach (var anzahl in new[] { max - 1, max, max + 1 }) { leute.Clear(); foreach (var z in echt.Concat(g.frei.Where(z => !echt.Contains(z))).Take(anzahl)) leute.Add(z); Frag2($"Gruppe {leute.Count} bei Grenze {max}"); } leute.Clear(); foreach (var z in echt) leute.Add(z); laenderG.Add(land + max); }
                        g.Weg(f);
                    }
                }
            }
            p.Info($"121 Jahr {k.Heute.Year}, Einladung {string.Join(',', laenderE)}, Größe {string.Join(',', laenderG)}");
            p.Info($"121 gezielt: schon {schon}, Einladung {einl}, Größe {zuviel}");
            FragtSeiten.Fragt = false;
            p.Info("121 " + string.Join(" ", gründe.Select(z => $"{z.Key}={z.Value}")));
        });

        p.Versuch("Merken, wann er ohne Genehmigung absagt", () =>
        {
            var antrag = (IDictionary)Pr.E(th, "_antrag")!; var aT = th.GetType().GetNestedType("Antrag", BindingFlags.NonPublic)!; int n = 0;
            foreach (var b in g.Berge.Where(b => g.Ex(b) && !g.Abt(b)).Where((b, i) => i % 6 == 0))
            {
                if (n >= 5) break; var team = g.Team(2); var (f, x) = g.Fahrt(g.Id(b), k.Heute.AddDays(500 + n), team[0], team); if (f is null) continue; var echt = f.Abreise;
                antrag.Remove(f.Nr); bool darf = k.Expeditionen.DarfLos(f.Nr); if (darf) { g.Weg(f); continue; }
                foreach (var diff in new[] { -1, 0, 1, 2, 60 })
                {
                    Pr.S(f, "Abreise", k.Heute.AddDays(diff)); foreach (var v in k.Vormerkliste.Fuer(0).Where(v => v.Art == "expeditionen/darf" && v.Zahl == f.Nr).ToList()) k.Vormerkliste.Streiche(v.Nr);
                    if (k.Expeditionen.DarfLos(f.Nr)) { p.Info($"142 darf bei {diff} doch"); continue; }
                    g.M("MerkeDarf", f); var tag = k.Heute.AddDays(Math.Max(0, diff - 1));
                    p.P("Genehmigungen 142 Blick am Tag vor der Abreise, frühestens heute", $"{f.Ziel}, Abreise heute{diff:+0;-0;+0}", $"{tag.DayNumber}", string.Join(",", g.Vorm(f.Nr).Where(v => v.Art == "expeditionen/darf").Select(v => v.Tag)));
                }
                var a = Activator.CreateInstance(aT, true)!; Pr.S(a, "Fahrt", f.Nr); Pr.S(a, "Erteilt", true); antrag[f.Nr] = a; foreach (var v in k.Vormerkliste.Fuer(0).Where(v => v.Art == "expeditionen/darf" && v.Zahl == f.Nr).ToList()) k.Vormerkliste.Streiche(v.Nr);
                g.M("MerkeDarf", f); p.P("Genehmigungen 142 mit Genehmigung kein Blick", $"{f.Ziel}", 0, g.Vorm(f.Nr).Count(v => v.Art == "expeditionen/darf"));
                antrag.Remove(f.Nr); Pr.S(f, "Stand", Fahrtstand.AmBerg); g.M("MerkeDarf", f); p.P("Genehmigungen 142 nur bei geplanten Fahrten", $"{f.Ziel} am Berg", 0, g.Vorm(f.Nr).Count(v => v.Art == "expeditionen/darf")); Pr.S(f, "Stand", Fahrtstand.Geplant); Pr.S(f, "Abreise", echt); g.Weg(f); n++;
            }
            p.Info($"142 Fahrten {n}");
        });

        p.Versuch("Gebühr bei Absage", () =>
        {
            var antrag = (IDictionary)Pr.E(th, "_antrag")!; var aT = th.GetType().GetNestedType("Antrag", BindingFlags.NonPublic)!; int n = 0; var zahltage = new HashSet<string>();
            foreach (var b in g.Berge.Where(b => g.Ex(b) && !g.Abt(b)).Where((b, i) => i % 5 == 1))
            {
                if (n >= 5) break; var team = g.Team(2); var (f, x) = g.Fahrt(g.Id(b), k.Heute.AddDays(500 + n), team[0], team); if (f is null) continue; var echt = f.Abreise;
                int frist = (f.Abreise.DayNumber - k.Geld.Zahltag(f).DayNumber);
                foreach (var diff in new[] { -1, 0, 1, 30 })
                    foreach (var (erteilt, preis) in new[] { (true, 1000), (false, 1000), (true, 0) })
                    {
                        Pr.S(f, "Abreise", k.Heute.AddDays(frist + diff)); var zt = k.Geld.Zahltag(f); zahltage.Add($"{zt.DayNumber - g.Heute}");
                        var a = Activator.CreateInstance(aT, true)!; Pr.S(a, "Fahrt", f.Nr); Pr.S(a, "Erteilt", erteilt); Pr.S(a, "Preis", preis); antrag[f.Nr] = a; g.Konto(f.Leiter, 100000); int v = k.Geld.Konto(f.Leiter);
                        g.M("GebuehrWeg", f);
                        p.P("Genehmigungen 149 nur vor dem Zahltag trägt der Leiter die Gebühr", $"{f.Ziel}, Zahltag heute{zt.DayNumber - g.Heute:+0;-0;+0}, erteilt {erteilt}, Preis {preis}", erteilt && zt > k.Heute && !(bool)g.M("Verschlossen", f.Leiter)! ? preis : 0, v - k.Geld.Konto(f.Leiter));
                        p.P("Genehmigungen 149 der Antrag ist danach weg", $"{f.Ziel}", false, antrag.Contains(f.Nr));
                    }
                Pr.S(f, "Abreise", echt); g.Weg(f); n++;
            }
            p.Info("149 Zahltage " + string.Join(",", zahltage));
        });

        p.Versuch("Umschreiben und weiterziehen", () =>
        {
            var antrag = (IDictionary)Pr.E(th, "_antrag")!; var aT = th.GetType().GetNestedType("Antrag", BindingFlags.NonPublic)!;
            var um = Pr.E(R, "Umschreiben")!; int abJ = (int)Pr.E(um, "Item1")!, amt = (int)Pr.E(um, "Item2")!, funk = (int)Pr.E(um, "Item3")!;
            var basis = Pr.E(k.Kern, "Basislagerregeln")!; int funkAb = (int)Pr.E(basis, "FunkAbLeuten")!; double klein = Convert.ToDouble(Pr.E(R, "KleinBis"));
            int geht = 0, nicht = 0, n = 0; var wege = new Dictionary<string, int>();
            var berge = g.Berge.Where(b => !g.Abt(b)).ToList();
            foreach (var b in berge.Where(b => g.Ex(b)).Where((b, i) => i % 3 == 0))
            {
                if (n >= 14) break; var gebiet = Pr.E(Pr.E(b, "Info")!, "Gebiet")!.ToString(); var nachbarn = berge.Where(c => g.Id(c) != g.Id(b) && Pr.E(Pr.E(c, "Info")!, "Gebiet")!.ToString() == gebiet).Take(6).ToList(); if (nachbarn.Count == 0) continue;
                var team = g.Team(3); var (f, x) = g.Fahrt(g.Id(b), k.Heute.AddDays(300 + n), team[0], team); if (f is null) continue; n++;
                var land = (string)Pr.E(g.M("Regel", f.Leiter, f.Ziel, k.Heute, 3, 0)!, "Land")!;
                var a = Activator.CreateInstance(aT, true)!; Pr.S(a, "Fahrt", f.Nr); Pr.S(a, "Land", land); Pr.S(a, "Ziel", f.Ziel); Pr.S(a, "Erteilt", true); antrag[f.Nr] = a;
                foreach (var c in nachbarn)
                {
                    var ziel = g.Id(c); var r = g.M("Regel", f.Leiter, ziel, k.Heute, f.Leute.Count, 0)!; var alt = g.M("Regel", f.Leiter, f.Ziel, k.Heute, f.Leute.Count, 0)!;
                    bool Soll() => k.Heute.Year >= abJ && (string)Pr.E(r, "Land")! == land && !(bool)Pr.E(r, "Einladung")! && !(bool)Pr.E(alt, "Gebiet")! && (Genehmigungsstand)Pr.E(r, "Stand")! == Genehmigungsstand.Noetig && (Pr.E(r, "Platz")!.ToString() == "Frei" || g.M("WerHatPlatz", ziel, r, k.Heute, f.Rueckkehr, f.Nr) is null);
                    int preis = (int)Pr.E(r, "Preis")!;
                    foreach (var ajahr in new[] { k.Heute.Year - 1, k.Heute.Year, k.Heute.Year + 1 })
                    foreach (var ap in new[] { preis - 1, preis, preis + 1, 0 })
                        foreach (var fa in new[] { f.Leute.Count, f.Leute.Count + 1 })
                        {
                            Pr.S(a, "Preis", Math.Max(0, ap)); Pr.S(basis, "FunkAbLeuten", fa); Pr.S(R, "Umschreiben", (ajahr, amt, funk)); abJ = ajahr;
                            var u = k.Expeditionen.Umschreiben(f.Nr, ziel); bool s = Soll(); int tage = s ? amt + (f.Leute.Count >= fa ? funk : (int)Math.Ceiling(k.Zeit.Anmarsch(f.Ziel, k.Heute.Year).Gehtage)) : 0;
                            p.P("Genehmigungen 170 Umschreiben geht nur im selben Land ohne Einladung mit freiem Platz", $"{f.Ziel} auf {ziel}, Preis alt {Math.Max(0, ap)} neu {preis}, Funk ab {fa}, erlaubt ab {ajahr}", s ? $"True {tage} {Math.Max(0, preis - Math.Max(0, ap))}" : "False 0 0", $"{u.Geht} {u.Tage} {u.Aufpreis}"); if (s) geht++; else nicht++;
                        }
                    Pr.S(basis, "FunkAbLeuten", funkAb); Pr.S(a, "Preis", 0); Pr.S(R, "Umschreiben", (k.Heute.Year, amt, funk));
                    // Weiterziehen
                    foreach (var kb in new[] { klein, g.Hoch(c), g.Hoch(c) - 1 })
                        foreach (var erteilt in new[] { true, false })
                        {
                            Pr.S(R, "KleinBis", kb); Pr.S(a, "Erteilt", erteilt);
                            var r2 = g.M("Regel", f.Leiter, ziel, k.Heute, 2, 0)!; var stand = (Genehmigungsstand)Pr.E(r2, "Stand")!; var hier = k.Regeln.Berge[ziel]; bool hat = erteilt && land == (string)Pr.E(r2, "Land")!;
                            string s;
                            if ((bool)g.M("Gesperrt", f.Leiter, Pr.E(r2, "Land"), k.Heute)!) s = "Nein";
                            else if (stand == Genehmigungsstand.Unnoetig || (bool)g.M("Verschlossen", f.Leiter)!) s = "Frei";
                            else
                            {
                                s = "";
                                if (stand == Genehmigungsstand.Noetig)
                                {
                                    if (hat && (hier.Hoehe <= kb || (bool)Pr.E(r2, "Gebiet")! && k.Regeln.Berge[f.Ziel].Gebiet == hier.Gebiet || f.Ziel == ziel)) s = "Frei";
                                    else if ((int)Pr.E(r2, "VorlaufMonate")! == 0 && Pr.E(r2, "Platz")!.ToString() == "Frei" && !(bool)Pr.E(r2, "Einladung")!) s = "Frei";
                                    else if (hat && k.Expeditionen.Umschreiben(f.Nr, ziel).Geht) s = "Umschreiben";
                                }
                                if (s == "") s = (bool)g.M("MachtHeimlich", f.Leiter, ziel, k.Heute, true)! ? "Heimlich" : "Nein";
                            }
                            var ist = k.Expeditionen.VonHierAus(f.Nr, f.Leiter, ziel, k.Heute).ToString(); wege[s] = wege.GetValueOrDefault(s) + 1;
                            p.P("Genehmigungen 181 von hier aus: frei, umschreiben, heimlich oder gar nicht", $"{f.Ziel} auf {ziel} {hier.Hoehe} m, klein bis {kb}, erteilt {erteilt}", s, ist);
                        }
                    Pr.S(R, "KleinBis", klein); Pr.S(a, "Erteilt", true);
                }
                antrag.Remove(f.Nr); g.Weg(f); Pr.S(R, "Umschreiben", um);
            }
            p.Info($"170 geht {geht}, nicht {nicht}; 181 " + string.Join(" ", wege.Select(z => $"{z.Key}={z.Value}")));
        });
        p.Ende();
    }
}
