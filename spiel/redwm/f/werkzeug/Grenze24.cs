using System.Collections;
using System.Reflection;
using MountainMaster.Kern.Karriere;
namespace Redwm;

public static partial class Befehle
{
    // Liste 3: Saisonplanung, Teil 2
    public static void Grenze24(int saat)
    {
        var p = new Pr(saat, 500, 700); var k = p.K; int ich = p.Ich;
        var pl = p.T("Planung"); var R = Pr.E(pl, "R")!; var geld = p.T("Geld"); var leu = p.T("Leute"); var ex = p.T("Expeditionen");
        var kopf = (IDictionary)Pr.E(pl, "_kopf")!;
        int RI(string n) => Convert.ToInt32(Pr.E(R, n)); double RD(string n) => Convert.ToDouble(Pr.E(R, n));
        int Heute() => k.Heute.DayNumber; object Kopf(int w) => kopf[w]!; IList Plaene(int w) => (IList)Pr.E(Kopf(w), "Plaene")!;
        void Konto(int n, int m) { var g = StandVon(k, n); Setze(g, "Seit", k.Heute); Setze(g, "Stand", m); Setze(g, "Summe", 0); }
        var A = typeof(Karrierewelt).Assembly; Type Art(string n) => A.GetTypes().First(t => t.Name == n);
        var planTyp = Art("Planstand");
        object NeuerPlan(Vorhabenart art, string ziel, int ab, int tage, long nr)
        { var x = Activator.CreateInstance(planTyp, true)!; Pr.S(x, "Nr", nr); Pr.S(x, "Art", art); Pr.S(x, "Ziel", ziel); Pr.S(x, "Ab", ab); Pr.S(x, "Tage", tage); return x; }
        var klettern = p.Alle.Where(w => kopf.Contains(w) && (bool)Pr.M(pl, "Klettert", w)! && k.Leute.KannKlettern(w) && k.Bestand.Alter(w) is > 22 and < 45 && k.Fahrten.Laufende(w) is null).ToList();
        var berge = ((IEnumerable)Pr.E(pl, "MitBlatt")!).Cast<object>().ToList();
        string Id(object b) => (string)Pr.E(b, "Id")!; bool Exp(object b) => (bool)Pr.E(b, "Expedition")!;
        p.Info($"{klettern.Count} Planer, {berge.Count} Berge");

        p.Versuch("Vorlauf für die Genehmigung", () =>
        {
            int w = klettern[0]; var gruppen = new Dictionary<string, int>();
            foreach (var b in berge)
            {
                var g = k.Expeditionen.Genehmigung(w, Id(b), k.Heute.AddYears(1), 1);
                int soll = g.Stand is Genehmigungsstand.Noetig or Genehmigungsstand.Vergeben && g.VorlaufMonate > 0 ? (g.VorlaufMonate + 1) * 31 : 0;
                string fall = $"{g.Stand}, Vorlauf {g.VorlaufMonate}"; if (gruppen.TryGetValue(fall, out _)) { gruppen[fall]++; continue; } gruppen[fall] = 1;
                p.P("PlanungSaison 194 Vorlauf ein Monat mehr, nur wenn nötig", fall, soll, Pr.M(pl, "Vorlauf", w, Id(b)));
            }
        });

        p.Versuch("Termin hält alle Grenzen ein", () =>
        {
            var tm = pl.GetType().GetMethod("Termin", Pr.F)!; var fehltTyp = Art("Fehlt"); var gewichtTyp = typeof(MountainMaster.Kern.Entscheiden.Zielgewicht);
            var winterM = pl.GetType().GetMethod("Winter", Pr.F)!;
            int geprueft = 0, falschMonat = 0, falschFrist = 0, ausserhalb = 0, mitFrist = 0, vorlaufFaelle = 0;
            var wahlen = new List<(int w, object x)>();
            foreach (var w in klettern)
            {
                var wesen = Pr.M(pl, "Wesen", w); var it = (IEnumerable)Pr.M(pl, "Projekte", w, Kopf(w), wesen)!;
                foreach (var x in it.Cast<object>().Take(3)) wahlen.Add((w, x));
                if (wahlen.Count > 400) break;
            }
            foreach (var (w, x) in wahlen)
            {
                Konto(w, 5_000_000); var b = Pr.E(x, "Berg")!; int frueh = 30, spaet = RI("VorausJahre") * 365;
                var args = new object?[] { w, Kopf(w), x, MountainMaster.Kern.Entscheiden.Zielgewicht.Gross, 2, 20, frueh, spaet, null, 0L, null, false };
                var t = tm.Invoke(pl, args); if (t is null) continue; geprueft++;
                var ab = (DateOnly)Pr.E(t, "Item1")!; var gipfel = ab.AddDays((int)(20 * (Exp(b) ? .7 : .3)));
                bool winter = (bool)Pr.E(x, "Winter")!;
                if (winter ? !(bool)winterM.Invoke(winterM.IsStatic ? null : pl, new object[] { b, gipfel })! : !k.Zeit.GuteMonate(Id(b)).Contains(gipfel.Month)) falschMonat++;
                var g = k.Expeditionen.Genehmigung(w, Id(b), ab, 2); if (g.Stand == Genehmigungsstand.Noetig) { mitFrist++; if (ab.AddMonths(-g.VorlaufMonate) < k.Heute) falschFrist++; }
                int d = ab.DayNumber - Heute(); if (d < frueh || d > spaet) ausserhalb++;
                // genau dieser Tag als einziger erlaubter: erster und letzter Tag zählen mit
                var a2 = new object?[] { w, Kopf(w), x, MountainMaster.Kern.Entscheiden.Zielgewicht.Gross, 2, 20, d, d, null, 0L, null, false };
                var t2 = tm.Invoke(pl, a2);
                if (geprueft <= 12) p.P("PlanungSaison 98 erster und letzter Tag zählen mit", $"Person {w}, {Id(b)}, nur Tag {d}", (object?)ab, t2 is null ? null : (DateOnly)Pr.E(t2, "Item1")!);
                var a3 = new object?[] { w, Kopf(w), x, MountainMaster.Kern.Entscheiden.Zielgewicht.Gross, 2, 20, d + 1, d, null, 0L, null, false };
                if (geprueft <= 3) p.P("PlanungSaison 98 leerer Zeitraum", $"ab Tag {d + 1} bis {d}", true, tm.Invoke(pl, a3) is null);
            }
            p.P("PlanungSaison 98 Gipfeltag in der guten Zeit", $"{geprueft} gefundene Termine", 0, falschMonat);
            p.P("PlanungSaison 99 Antrag noch rechtzeitig", $"{mitFrist} Termine mit Genehmigung", 0, falschFrist);
            p.P("PlanungSaison 98 Termin im Zeitraum", $"{geprueft} gefundene Termine", 0, ausserhalb);
            // genau an der Vorlaufgrenze
            foreach (var (w, x) in wahlen)
            {
                var b = Pr.E(x, "Berg")!; if (!Exp(b)) continue; var g0 = k.Expeditionen.Genehmigung(w, Id(b), k.Heute.AddYears(1), 2);
                if (g0.Stand != Genehmigungsstand.Noetig || g0.VorlaufMonate <= 0 || (bool)Pr.E(x, "Winter")!) continue;
                var erster = k.Heute.AddMonths(g0.VorlaufMonate); var gipfel = erster.AddDays(14);
                if (!k.Zeit.GuteMonate(Id(b)).Contains(gipfel.Month)) continue; Konto(w, 5_000_000);
                foreach (var (d, soll) in new[] { (-2, false), (0, true), (2, true) })
                {
                    int tag = erster.AddDays(d).DayNumber - Heute(); var ab = erster.AddDays(d);
                    var g = k.Expeditionen.Genehmigung(w, Id(b), ab, 2); if (g.Stand != Genehmigungsstand.Noetig) continue;
                    var a = new object?[] { w, Kopf(w), x, MountainMaster.Kern.Entscheiden.Zielgewicht.Traum, 2, 20, tag, tag, null, 0L, null, false };
                    bool ist = tm.Invoke(pl, a) is not null; string fehlt = a[8]!.ToString()!;
                    p.P("PlanungSaison 99 Vorlauf genau an der Grenze", $"{g.VorlaufMonate} Monate, Abreise {d:+0;-0;+0} Tage, Ergebnis {(ist ? "Termin" : fehlt)}", soll, ist || !fehlt.Contains("Genehmigung"));
                }
                if (++vorlaufFaelle >= 2) break;
            }
        });

        p.Versuch("Wem das Geld fehlt, der wird einmal im Jahr nach dem Beruf gefragt", () =>
        {
            int gefunden = 0;
            foreach (var w in klettern)
            {
                var kk = Kopf(w); var traum = Pr.E(kk, "Traum"); if (traum is null) continue; var z = Pr.M(R, "Ziel", Pr.E(traum, "Nr")); var wesen = Pr.M(pl, "Wesen", w);
                if (k.Ruhm.Stand(w) != Karrierestand.Aktiv) continue;
                Plaene(w).Clear(); Konto(w, -1000); Pr.S(kk, "GefragtAm", Heute() - 400); p.Schritt(() => Pr.M(pl, "PlaneGrosses", w, kk, wesen));
                if ((int)Pr.E(kk, "GefragtAm")! != Heute()) continue;
                foreach (var (d, soll) in new[] { (364, false), (365, false), (366, true) })
                { Plaene(w).Clear(); Pr.S(kk, "GefragtAm", Heute() - d); p.Schritt(() => Pr.M(pl, "PlaneGrosses", w, kk, wesen)); p.P("PlanungSaison 120 höchstens einmal im Jahr gefragt", $"Person {w}, zuletzt vor {d} Tagen", soll, (int)Pr.E(kk, "GefragtAm")! == Heute()); }
                if (++gefunden >= 3) break;
            }
            p.Info($"120 an {gefunden} Personen");
        });

        p.Versuch("Höchstens sechs Versuche und nur Aktive", () =>
        {
            var staende = Enum.GetValues<Karrierestand>(); int w = klettern.First(x => k.Ruhm.Stand(x) == Karrierestand.Aktiv);
            var ruhm = p.T("Ruhm"); var namen = Pr.E(ruhm, "_name")!; int n = 0;
            foreach (var x in klettern)
            {
                var kk = Kopf(x); var wesen = Pr.M(pl, "Wesen", x); if (k.Ruhm.Stand(x) != Karrierestand.Aktiv) continue;
                Plaene(x).Clear(); Konto(x, 5_000_000); var tr = Pr.E(kk, "Traum"); Pr.S(kk, "Traum", null);
                p.Schritt(() => Pr.M(pl, "PlaneGrosses", x, kk, wesen));
                p.P("PlanungSaison 122 höchstens ein großes Projekt", $"Person {x}", true, Plaene(x).Count <= 1);
                if (Plaene(x).Count == 1) n++; Plaene(x).Clear();
                var stand = Pr.M(ruhm, "Stand", x);
                Pr.S(kk, "Traum", tr); if (n >= 4) break;
            }
            p.Info($"122 mit Projekt: {n}");
            var nameObj = namen.GetType().GetProperty("Item")!.GetValue(namen, new object[] { w })!;
            p.Info($"Felder Name: {string.Join(",", nameObj.GetType().GetFields(Pr.F).Select(f => f.Name))}");
        });

        p.Versuch("Vorbereitet oder erst erkunden", () =>
        {
            int geprueft = 0;
            foreach (var w in klettern)
            {
                var kk = Kopf(w); var wesen = Pr.M(pl, "Wesen", w); double grau = (double)Pr.M(R, "Grau", wesen)!;
                var x = ((IEnumerable)Pr.M(pl, "Projekte", w, kk, wesen)!).Cast<object>().FirstOrDefault(); if (x is null) continue;
                var typ = x.GetType(); var props = typ.GetProperties().Where(q => q.CanWrite).ToList();
                foreach (var d in new[] { -.001, 0.0 })
                { Pr.S(x, "Unbekannt", grau + d); Plaene(w).Clear(); bool ist = false; p.Schritt(() => ist = (bool)Pr.M(pl, "Vorbereitet", w, kk, wesen, x, MountainMaster.Kern.Entscheiden.Zielgewicht.Gross)!); p.P("PlanungSaison 148 bis zur Grauzone gleich los", $"Unbekannt {grau + d:0.000} bei {grau:0.000}", true, ist && Plaene(w).Count == 0); }
                if (++geprueft >= 4) break;
            }
        });

        p.Versuch("Kleine Berge ohne Reiz nur einmal", () =>
        {
            int faelle = 0, falsch = 0, geprueft = 0;
            foreach (var w in klettern.Take(40))
            {
                var kk = Kopf(w); var wesen = Pr.M(pl, "Wesen", w);
                foreach (var x in ((IEnumerable)Pr.M(pl, "Projekte", w, kk, wesen)!).Cast<object>())
                {
                    var b = Pr.E(x, "Berg")!; geprueft++;
                    if (Convert.ToDouble(Pr.E(b, "Wert")) < 10 && !Exp(b) && k.Ruhm.SchonGeschafft(Id(b))) falsch++;
                }
                var alle = berge.Where(b => Convert.ToDouble(Pr.E(b, "Wert")) < 10 && !Exp(b) && k.Ruhm.SchonGeschafft(Id(b))).ToList(); faelle = alle.Count;
            }
            p.P("PlanungSaison 161 geschaffte kleine Berge fallen weg", $"{geprueft} Vorschläge, {faelle} kleine geschaffte Berge im Spiel", 0, falsch);
            int unter10 = berge.Count(b => Convert.ToDouble(Pr.E(b, "Wert")) < 10 && !Exp(b)); p.Info($"161 Berge unter Wert 10: {unter10}");
        });

        p.Versuch("So viele Touren, wie er will", () =>
        {
            int n = 0;
            foreach (var w in klettern)
            {
                var kk = Kopf(w); var wesen = Pr.M(pl, "Wesen", w); var kraft = Pr.M(pl, "Kraefte", w);
                var bed = k.Ruhm.Stand(w) == Karrierestand.Halbrente ? MountainMaster.Kern.Karriere.Bedeutung.Hobby : k.Planung.Bedeutung(w);
                int soll = (int)Pr.M(R, "Touren", bed)!;
                Konto(w, 5_000_000); Plaene(w).Clear(); p.Schritt(() => Pr.M(pl, "PlaneTouren", w, kk, wesen, kraft)); int erreicht = Plaene(w).Count;
                p.P("PlanungSaison 210 nicht mehr Touren als gewollt", $"Person {w}, will {soll}, bekommt {erreicht}", true, erreicht <= soll);
                foreach (var schon in new[] { soll - 1, soll, soll + 1 })
                {
                    if (schon < 0) continue; Plaene(w).Clear(); for (int i = 0; i < schon; i++) Plaene(w).Add(NeuerPlan(Vorhabenart.Tour, "", Heute() + 2000 + i * 40, 2, 800000 + i));
                    p.Schritt(() => Pr.M(pl, "PlaneTouren", w, kk, wesen, kraft));
                    p.P("PlanungSaison 210 ist genug geplant, kommt nichts dazu", $"Person {w}, schon {schon} von {soll}", schon >= soll ? 0 : true.GetHashCode() * 0 + Math.Min(erreicht > 0 ? 1 : 0, soll - schon), schon >= soll ? Plaene(w).Count - schon : Math.Min(Plaene(w).Count - schon, 1));
                }
                Plaene(w).Clear(); if (++n >= 5) break;
            }
        });

        p.Versuch("Winterziel nur ohne Wintertour im Plan", () =>
        {
            var zielTyp = Art("Vorsatzstand"); int n = 0;
            var winterArt = Enumerable.Range(1, 400).Where(i => { try { var z = Pr.M(R, "Ziel", i); return z is not null && (bool)Pr.M(pl.GetType(), "Imwinter", Pr.E(z, "Suche"))!; } catch { return false; } }).ToList();
            p.Info($"Winterziele: {string.Join(",", winterArt.Take(10))}");
            if (winterArt.Count == 0) return;
            foreach (var w in klettern)
            {
                var kk = Kopf(w); var wesen = Pr.M(pl, "Wesen", w); var kraft = Pr.M(pl, "Kraefte", w); var sinn = Pr.M(pl, "Sieht", w, kk, wesen, kraft)!;
                var kleine = (IList)Pr.E(kk, "Kleine")!; var alt = kleine.Cast<object>().ToList(); kleine.Clear(); var v = Activator.CreateInstance(zielTyp, true)!; Pr.S(v, "Nr", winterArt[0]); kleine.Add(v);
                Plaene(w).Clear(); var x = Pr.M(pl, "Winterziel", w, kk, wesen, sinn);
                if (x is null) { kleine.Clear(); foreach (var a in alt) kleine.Add(a); continue; }
                var ziel = Id(Pr.E(x, "Berg")!);
                var winterM = pl.GetType().GetMethod("Winter", Pr.F)!;
                foreach (var monat in new[] { 1, 7 })
                {
                    var tag = new DateOnly(k.Heute.Year + 1, monat, 10); bool istW = (bool)winterM.Invoke(winterM.IsStatic ? null : pl, new object[] { Pr.E(x, "Berg")!, tag })!;
                    Plaene(w).Clear(); Plaene(w).Add(NeuerPlan(Vorhabenart.Tour, ziel, tag.DayNumber - 1, 3, 700001));
                    p.P("PlanungSaison 235 schon eine Wintertour im Plan", $"Person {w}, Tour am {tag:dd.MM.}, Winter {istW}", istW, Pr.M(pl, "Winterziel", w, kk, wesen, sinn) is null);
                }
                var g = ((IList)Pr.E(v, "Geschafft")!); Plaene(w).Clear();
                g.Add(("j" + k.Heute.Year, 1)); p.P("PlanungSaison 235 dieses Jahr schon geschafft", $"Person {w}, Monat {k.Heute.Month}", k.Heute.Month < 9, Pr.M(pl, "Winterziel", w, kk, wesen, sinn) is null); g.Clear();
                g.Add(("j" + (k.Heute.Year - 1), 1)); p.P("PlanungSaison 235 letztes Jahr zählt nicht", $"Person {w}", false, Pr.M(pl, "Winterziel", w, kk, wesen, sinn) is null);
                kleine.Clear(); foreach (var a in alt) kleine.Add(a); Plaene(w).Clear(); if (++n >= 3) break;
            }
            p.Info($"235 an {n} Personen");
        });

        p.Versuch("Wochenenden werden donnerstags entschieden", () =>
        {
            int geprueft = 0, falschTag = 0, falschAb = 0, falschZahl = 0, winterFalsch = 0, zuFrueh = 0;
            foreach (var w in klettern.Take(60))
            {
                var kk = Kopf(w); Plaene(w).Clear(); p.Schritt(() => Pr.M(pl, "PlaneWochenenden", w, kk));
                if (Plaene(w).Count != (int)Pr.M(R, "Wochenenden", k.Planung.Bedeutung(w))!) falschZahl++;
                foreach (var x in Plaene(w).Cast<object>())
                {
                    var v = k.Vormerkliste.Finde((long)Pr.E(x, "Vormerkung")!)!; geprueft++;
                    if (v.Tag.DayOfWeek != DayOfWeek.Thursday) falschTag++; if ((int)Pr.E(x, "Ab")! != v.Tag.DayNumber + 2) falschAb++;
                    if (v.Tag.DayNumber - Heute() < 7) zuFrueh++;
                }
                var schon = Plaene(w).Count; p.Schritt(() => Pr.M(pl, "PlaneWochenenden", w, kk)); if (Plaene(w).Count != schon) falschZahl++;
                Plaene(w).Clear();
            }
            p.P("PlanungSaison 245 Entscheidung immer donnerstags", $"{geprueft} Wochenenden", 0, falschTag);
            p.P("PlanungSaison 245 los zwei Tage danach", $"{geprueft} Wochenenden", 0, falschAb);
            p.P("PlanungSaison 245 frühestens in sieben Tagen", $"{geprueft} Wochenenden", 0, zuFrueh);
            p.P("PlanungSaison 245 genau die gewollte Zahl", $"{geprueft} Wochenenden", 0, falschZahl);
        });

        p.Versuch("Wochenendziele", () =>
        {
            int geprueft = 0, falschWeit = 0, falschTage = 0, fehlt = 0;
            var weitM = pl.GetType().GetMethod("Weit", Pr.F)!;
            foreach (var w in klettern.Take(25))
            {
                var ziele = k.Planung.Wochenendziele(w); var auto = k.Geld.Haushalt(w).Fahrzeug;
                foreach (var b in berge)
                {
                    double weit = Convert.ToDouble(weitM.Invoke(pl, new object[] { w, b }));
                    var arten = k.Zeit.Reisearten(w, Id(b), new DateOnly(k.Heute.Year, 6, 1), auto);
                    int soll = 0; if (!Exp(b) && weit <= 700 && arten.Count > 0 && k.Zeit.Anmarsch(Id(b), k.Heute.Year).Gehtage <= .5) { double t = arten.Min(a => a.Tage); soll = t <= .5 ? 2 : t <= 1 ? 1 : 0; }
                    int ist = ziele.FirstOrDefault(z => z.Ziel == Id(b)).Klettertage; geprueft++; if (soll != ist) falschTage++;
                }
            }
            p.P("PlanungSaison 253 und 254 bis 700 km, Anreise bis ein Tag", $"{geprueft} Paare aus Person und Berg", 0, falschTage);
        });

        p.Versuch("Verschobenes Wochenende", () =>
        {
            int w = klettern[1]; var kk = Kopf(w); int wartet = RI("WartetWochenenden");
            var wk = pl.GetType().GetMethod("Wochenende", Pr.F)!;
            var sa = k.Heute.AddDays(2); var f = k.Fahrten.Plane(new Fahrtplan("planung", Fahrtart.Tour, k.Fahrten.Alle.Where(x => x.Art == Fahrtart.Tour).Select(x => x.Ziel).First(), "", w, new[] { w }, sa, 2)).Fahrt;
            p.Info($"269 belegt: {f is not null}");
            foreach (var schon in new[] { wartet - 2, wartet - 1 })
            {
                Plaene(w).Clear(); var x = NeuerPlan(Vorhabenart.Wochenende, "", sa.DayNumber, 2, 600000); Pr.S(x, "Verschoben", schon); Plaene(w).Add(x);
                p.Schritt(() => wk.Invoke(pl, new object[] { w, kk, x }));
                p.P("PlanungSaison 269 nur so oft verschoben", $"schon {schon} mal verschoben, Grenze {wartet}", schon + 1 < wartet, Plaene(w).Count == 1);
            }
            Plaene(w).Clear();
        });

        p.Versuch("Losgehen", () =>
        {
            int w = klettern[2]; var kk = Kopf(w); var ziel = k.Fahrten.Alle.Where(x => x.Art == Fahrtart.Tour).Select(x => x.Ziel).First();
            Konto(w, 1_000_000);
            foreach (var d in new[] { -1 })
            {
                Plaene(w).Clear(); var x = NeuerPlan(Vorhabenart.Tour, ziel, Heute() + d, 3, 500000); Plaene(w).Add(x);
                p.Schritt(() => Pr.M(pl, "Losgehen", w, 500000L));
                p.P("PlanungSaison 284 ein vergangener Termin fällt aus", $"Abreise heute{d:+0;-0;+0}", true, Plaene(w).Count == 0);
            }
            var f = k.Fahrten.Plane(new Fahrtplan("planung", Fahrtart.Tour, ziel, "", w, new[] { w }, k.Heute.AddDays(200), 5)).Fahrt!;
            p.Info($"283 Fahrt von {f.Abreise} bis {f.Rueckkehr}");
            foreach (var d in new[] { -1, 0, 1 })
            {
                Plaene(w).Clear(); var x = NeuerPlan(Vorhabenart.Projekt, ziel, f.Rueckkehr.DayNumber + d, 3, 500001); Plaene(w).Add(x);
                Pr.S(f, "Stand", Fahrtstand.Hinreise); p.Schritt(() => Pr.M(pl, "Losgehen", w, 500001L)); Pr.S(f, "Stand", Fahrtstand.Geplant);
                bool verschoben = (int)Pr.E(x, "Verschoben")! == 1;
                if (d <= 0) p.P("PlanungSaison 283 während der laufenden Fahrt nicht", $"Abreise Rückkehr{d:+0;-0;+0}", true, verschoben); else p.Info($"283 Abreise Rückkehr+1: verschoben {verschoben}, Fahrt {Pr.E(x, "Fahrt")}");
            }
            Plaene(w).Clear();
        });

        p.Versuch("Rechnet es am Stichtag", () =>
        {
            int w = klettern.First(x => !k.Beziehungen.HatPartner(x) && !(bool)Pr.M(pl, "ImKader", x)!); var ziel = k.Fahrten.Alle.Where(x => x.Art == Fahrtart.Tour).Select(x => x.Ziel).First();
            var f = k.Fahrten.Plane(new Fahrtplan("planung", Fahrtart.Tour, ziel, "", w, new[] { w }, k.Heute.AddDays(400), 5)).Fahrt!; int tage = f.BergBis.DayNumber - f.BergAb.DayNumber + 1;
            int braucht = (int)Pr.M(pl, "Braucht", w, ziel, Fahrtart.Tour, 1, f.Abreise, tage, null, k.Expeditionen.Von(f.Nr), -1)! - k.Geld.FehlendeAusruestung(w, ziel, Fahrtart.Tour);
            p.Info($"308 braucht {braucht}");
            foreach (var d in new[] { -1, 0, 1 }) { Konto(w, braucht + d); bool t = k.Planung.Lebenstraum(w)?.Berg == ziel; if (t) break; p.P("PlanungSaison 308 genau genug reicht", $"Konto {braucht + d} bei Bedarf {braucht}", d >= 0, Pr.M(pl, "Rechnet", w, f, tage)); }
        });

        p.Versuch("Nächstes Jahr wieder", () =>
        {
            int w = klettern[3]; var kk = Kopf(w); var ziel = k.Fahrten.Alle.Where(x => x.Art == Fahrtart.Tour).Select(x => x.Ziel).First();
            var nt = Art("Fahrtnotiz"); var nj = pl.GetType().GetMethod("NaechstesJahr", Pr.F)!;
            var n = Activator.CreateInstance(nt, new object[] { 0L, Vorhabenart.Projekt, 0 })!;
            var f = k.Fahrten.Plane(new Fahrtplan("planung", Fahrtart.Tour, ziel, "", w, new[] { w }, k.Heute.AddDays(30), 5)).Fahrt!;
            void Fall(DateOnly ab, int gross, string name, bool soll)
            {
                Plaene(w).Clear(); if (gross >= 0) Plaene(w).Add(NeuerPlan((Vorhabenart)gross, ziel, Heute() + 900, 3, 400000));
                var alt = f.Abreise; Pr.S(f, "Abreise", ab); int vorher = Plaene(w).Count; p.Schritt(() => nj.Invoke(pl, new object[] { f, n })); Pr.S(f, "Abreise", alt);
                p.P("PlanungSaison 322 ein Jahr später, wenn sonst nichts Großes ansteht", name, soll, Plaene(w).Count == vorher + 1);
            }
            var h = k.Heute;
            Fall(h.AddYears(-1).AddDays(-1), -1, "neuer Termin gestern", false); Fall(h.AddYears(-1), -1, "neuer Termin heute", true); Fall(h.AddYears(-1).AddDays(1), -1, "neuer Termin morgen", true);
            Fall(h, (int)Vorhabenart.Tour, "nur eine Tour im Plan", true); Fall(h, (int)Vorhabenart.Projekt, "ein Projekt im Plan", false); Fall(h, (int)Vorhabenart.Traum, "der Traum im Plan", false);
            Plaene(w).Clear();
        });

        p.Versuch("Umziehen", () =>
        {
            var pd = (IDictionary)null!; var person = Pr.E(leu, "_person")!;
            object Person(int w) => person.GetType().GetProperty("Item")!.GetValue(person, new object[] { w })!;
            int n = 0;
            foreach (var w in p.Alle.Where(x => kopf.Contains(x) && (bool)Pr.M(pl, "Klettert", x)! && k.Ruhm.Stand(x) == Karrierestand.Aktiv && k.Bestand.Alter(x) >= 18))
            {
                Konto(w, 10_000_000); Plaene(w).Clear(); var po = Person(w); var seit = Pr.E(po, "WohntSeit")!; Pr.S(po, "WohntSeit", 1);
                var ziel = k.Planung.WillUmziehen(w);
                if (ziel is null) { Pr.S(po, "WohntSeit", seit); continue; }
                int jahre = RI("UmziehenJahre"); var grenz = k.Heute.AddYears(-jahre);
                foreach (var d in new[] { -1, 0, 1 })
                { Pr.S(po, "WohntSeit", grenz.AddDays(d).DayNumber); p.P("PlanungSaison 346 höchstens alle paar Jahre", $"Person {w}, wohnt dort seit {jahre} Jahren{-d:+0;-0;+0} Tagen", d <= 0, k.Planung.WillUmziehen(w) is not null); }
                Pr.S(po, "WohntSeit", 1);
                var geb = p.GebVon(w); foreach (var (d, soll) in new[] { (1, false), (0, true) }) { p.Geb(w, k.Heute.AddYears(-18).AddDays(d)); p.P("PlanungSaison 346 erst ab 18", $"18 Jahre{-d:+0;-0;+0} Tage", soll, k.Planung.WillUmziehen(w) is not null); } p.Geb(w, geb);
                var h = k.Geld.Haushalt(w); double monat = h.Wohnkosten + h.Leben + h.Raten; int gm = RI("UmziehenGeldMonate"); double grenze = gm / 2 * monat;
                foreach (var d in new[] { -1.0, 0, 1 }) { int konto = (int)Math.Floor(grenze) + (int)d; Konto(w, konto); var e = k.Planung.WillUmziehen(w); if (konto < grenze) p.P("PlanungSaison 348 ohne Erspartes kein Umzug", $"Konto {konto}, Grenze {grenze}", null, e); else p.Info($"348 Konto {konto} ab Grenze {grenze}: {e ?? "kein Umzug"}"); }
                Konto(w, 0); p.P("PlanungSaison 348 ohne Erspartes kein Umzug", "Konto 0", null, k.Planung.WillUmziehen(w));
                Pr.S(po, "WohntSeit", seit); if (++n >= 3) break;
            }
            p.Info($"Umzugswillige geprüft: {n}");
        });
        p.Ende();
    }
}
