using System.Collections;
using System.Reflection;
using MountainMaster.Kern.Karriere;
namespace Redwm;

public static partial class Befehle
{
    // Liste 3: Saisonplanung, Feinheiten
    public static void Grenze25(int saat)
    {
        var p = new Pr(saat, 500, 700); var k = p.K;
        var pl = p.T("Planung"); var ruhm = p.T("Ruhm"); var kopf = (IDictionary)Pr.E(pl, "_kopf")!;
        int Heute() => k.Heute.DayNumber; object Kopf(int w) => kopf[w]!; IList Plaene(int w) => (IList)Pr.E(Kopf(w), "Plaene")!;
        void Konto(int n, int m) { var g = StandVon(k, n); Setze(g, "Seit", k.Heute); Setze(g, "Stand", m); Setze(g, "Summe", 0); }
        var klettern = p.Alle.Where(w => kopf.Contains(w) && (bool)Pr.M(pl, "Klettert", w)! && k.Leute.KannKlettern(w) && k.Bestand.Alter(w) is > 22 and < 45 && k.Fahrten.Laufende(w) is null).ToList();
        var namen = Pr.E(ruhm, "_name")!; object Name(int w) => namen.GetType().GetProperty("Item")!.GetValue(namen, new object[] { w })!;

        p.Versuch("Nur wer aktiv ist, nimmt sich Projekte vor", () =>
        {
            int n = 0;
            foreach (var w in klettern.Where(x => k.Ruhm.Stand(x) == Karrierestand.Aktiv))
            {
                var kk = Kopf(w); var wesen = Pr.M(pl, "Wesen", w); var tr = Pr.E(kk, "Traum"); var name = Name(w); var st = Pr.E(name, "Stand")!;
                Plaene(w).Clear(); Konto(w, 5_000_000); Pr.S(kk, "Traum", null); p.Schritt(() => Pr.M(pl, "PlaneGrosses", w, kk, wesen));
                if (Plaene(w).Count == 0) { Pr.S(kk, "Traum", tr); continue; }
                foreach (var stand in new[] { Karrierestand.Halbrente, Karrierestand.Aktiv })
                { Pr.S(name, "Stand", Enum.ToObject(st.GetType(), (int)stand)); Plaene(w).Clear(); p.Schritt(() => Pr.M(pl, "PlaneGrosses", w, kk, wesen)); p.P("PlanungSaison 122 Projekte nur für Aktive", $"Person {w}, {k.Ruhm.Stand(w)}", stand == Karrierestand.Aktiv, Plaene(w).Count == 1); }
                Pr.S(name, "Stand", st); Pr.S(kk, "Traum", tr); Plaene(w).Clear(); if (++n >= 3) break;
            }
        });

        p.Versuch("Sechs Versuche", () =>
        {
            var nimm = pl.GetType().GetMethod("Nimm", Pr.F)!; int spaet = 0, frueh = 0, falsch = 0; var verteilung = new SortedDictionary<int, int>();
            foreach (var w in klettern.Where(x => k.Ruhm.Stand(x) == Karrierestand.Aktiv))
            foreach (var konto in new[] { 0, 300, 1500, 8000 })
            {
                var kk = Kopf(w); var wesen = Pr.M(pl, "Wesen", w); var tr = Pr.E(kk, "Traum"); Pr.S(kk, "Traum", null); Plaene(w).Clear(); Konto(w, konto);
                var l = ((IEnumerable)Pr.M(pl, "Projekte", w, kk, wesen)!).Cast<object>().ToList();
                double fuehrung = k.Leute.Koennen(w, MountainMaster.Kern.Faehigkeit.Fuehrung);
                var R = Pr.E(pl, "R")!;
                int erster = -1, mal = 0;
                foreach (var x in l)
                {
                    var b = Pr.E(x, "Berg")!; if ((bool)Pr.E(b, "Expedition")! && fuehrung < (double)Convert.ToDouble(Pr.M(R, "NoetigeFuehrung", true, false, wesen))) continue;
                    Plaene(w).Clear(); var a = new object?[] { w, kk, x, Vorhabenart.Projekt, null }; bool ging = false; p.Schritt(() => ging = (bool)nimm.Invoke(pl, a)!);
                    if (ging) { erster = mal; break; } mal++;
                }
                Plaene(w).Clear(); p.Schritt(() => Pr.M(pl, "PlaneGrosses", w, kk, wesen)); bool geplant = Plaene(w).Count == 1;
                Plaene(w).Clear(); Pr.S(kk, "Traum", tr);
                if (erster < 0) continue; verteilung[erster] = verteilung.GetValueOrDefault(erster) + 1;
                if (erster >= 6) spaet++; else frueh++;
                if (geplant != (erster < 6)) falsch++;
                if (spaet >= 4 && frueh >= 20) goto fertig;
            }
        fertig:
            p.Info($"122 erster gelungener Versuch an Stelle (ab 0): {string.Join(", ", verteilung.Select(v => $"{v.Key}:{v.Value}"))}");
            if (spaet > 0) p.P("PlanungSaison 122 nach sechs Fehlversuchen ist Schluss", $"{frueh} Fälle bis zum sechsten, {spaet} erst danach", 0, falsch);
        });

        p.Versuch("Termin heute und Abreise nach der Rückkehr", () =>
        {
            var ziel = k.Fahrten.Alle.Where(x => x.Art == Fahrtart.Tour).Select(x => x.Ziel).First(); var planTyp = typeof(Karrierewelt).Assembly.GetTypes().First(t => t.Name == "Planstand");
            object NeuerPlan(string z, int ab, long nr) { var x = Activator.CreateInstance(planTyp, true)!; Pr.S(x, "Nr", nr); Pr.S(x, "Art", Vorhabenart.Projekt); Pr.S(x, "Ziel", z); Pr.S(x, "Ab", ab); Pr.S(x, "Tage", 3); return x; }
            int heute = 0, gestern = 0;
            foreach (var w in klettern.Take(150))
            {
                var kk = Kopf(w); Konto(w, 5_000_000);
                foreach (var z in Enumerable.Empty<string>().Append(ziel).Concat(k.Regeln.Berge.In(k.Regeln.LandDeutsch(k.Bestand[w].Kletterer.Land)).Take(3).Select(b => b.Id)))
                {
                    if (k.Regeln.Berge.Finde(z) is null) continue;
                    foreach (var d in new[] { 0, -1 })
                    {
                        Plaene(w).Clear(); var x = NeuerPlan(z, Heute() + d, 500100); Plaene(w).Add(x);
                        try { p.Schritt(() => Pr.M(pl, "Losgehen", w, 500100L)); } catch { continue; }
                        bool ging = Plaene(w).Count == 1 && (int)Pr.E(x, "Fahrt")! != 0;
                        if (ging) { if (d == 0) heute++; else gestern++; }
                    }
                    Plaene(w).Clear(); if (heute > 0) break;
                }
                if (heute > 0) break;
            }
            p.P("PlanungSaison 284 heute geht noch, gestern nicht", $"Fahrt entstanden heute {heute}, gestern {gestern}", true, heute > 0 && gestern == 0);
            int w2 = klettern[2]; var k2 = Kopf(w2); var f = k.Fahrten.Plane(new Fahrtplan("planung", Fahrtart.Tour, ziel, "", w2, new[] { w2 }, k.Heute.AddDays(200), 5)).Fahrt!; Konto(w2, 5_000_000);
            Plaene(w2).Clear(); var y = NeuerPlan(ziel, f.Rueckkehr.DayNumber + 1, 500101); Plaene(w2).Add(y); Pr.S(f, "Stand", Fahrtstand.Hinreise); p.Schritt(() => Pr.M(pl, "Losgehen", w2, 500101L)); Pr.S(f, "Stand", Fahrtstand.Geplant);
            p.P("PlanungSaison 283 einen Tag nach der Rückkehr ist frei", $"Rückkehr {f.Rueckkehr}", 0, (int)Pr.E(y, "Verschoben")!);
        });

        p.Versuch("Im Staatskader nur, was erlaubt ist", () =>
        {
            int geprueft = 0, falsch = 0, personen = 0;
            foreach (var w in p.Alle.Where(x => kopf.Contains(x) && (bool)Pr.M(pl, "ImKader", x)!).Take(40))
            {
                var kk = Kopf(w); var wesen = Pr.M(pl, "Wesen", w); personen++;
                foreach (var x in ((IEnumerable)Pr.M(pl, "Projekte", w, kk, wesen)!).Cast<object>()) { geprueft++; if (!(bool)Pr.M(pl, "Darf", w, Pr.E(x, "Berg"), k.Heute)!) falsch++; }
            }
            p.P("PlanungSaison 161 Kader nur an erlaubte Berge", $"{personen} Personen, {geprueft} Vorschläge", 0, falsch);
        });
        p.Ende();
    }
}
