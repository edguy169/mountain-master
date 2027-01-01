using System.Collections;
using System.Reflection;
using MountainMaster.Kern.Karriere;
namespace Redwm;

public static partial class Befehle
{
    // Liste 3: Beben, Mentor, Versprechen, Kinder, Auspacken
    public static void Grenze18(int saat)
    {
        const BindingFlags F = BindingFlags.Static | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        int ok = 0, nein = 0;
        void P(string stelle, string fall, object soll, object ist) { bool g = Equals(soll, ist); if (g) ok++; else nein++; Console.WriteLine($"{(g ? "stimmt" : "ABWEICHUNG")}\t{stelle}\t{fall}\tsoll {soll}\tist {ist}"); }
        FragtSeiten.Fragt = false; var w = Welt.Neu(saat, 400); w.K.Weiter(1500); var k = w.K; int ich = w.Ich;
        var ex = Thema(k, "Expeditionen"); var et = ex.GetType(); var bez = Thema(k, "Beziehungen"); var bt = bez.GetType(); var D = Feld(bez, "D");
        void Schritt(Action a) => k.Verteiler.Schritt(a);
        void Versuch(string name, Action a) { try { a(); } catch (Exception x) { var e = x; while (e.InnerException is not null) e = e.InnerException; Console.WriteLine($"TESTFEHLER\t{name}: {e.Message} {e.StackTrace?.Split('\n')[0]}"); } }
        object E(object o, string n) => o.GetType().GetProperty(n, F)?.GetValue(o) ?? o.GetType().GetField(n, F)!.GetValue(o)!;
        var alle = k.Bestand.Lebende.Select(p => p.Nummer).Where(x => x != ich).ToList();
        void Geb(int n, DateOnly d) => Setze(k.Bestand[n].Kletterer, "Geburtstag", d);
        DateOnly GebVon(int n) { var o = k.Bestand[n].Kletterer; return (DateOnly)o.GetType().GetProperty("Geburtstag")!.GetValue(o)!; }
        var nachNr = (IDictionary)Feld(k.Vormerkliste, "_nachNr");
        List<object> Neue(Action a) { var vorher = nachNr.Keys.Cast<object>().ToHashSet(); Schritt(a); return nachNr.Keys.Cast<object>().Where(x => !vorher.Contains(x)).Select(x => nachNr[x]!).ToList(); }

        Versuch("Nach dem Beben", () =>
        {
            var ls = et.GetMethod("LetztesStarkes", F)!;
            var daten = (System.Text.Json.JsonElement)Feld(ex, "BebenD"); int neue = daten.GetProperty("niemand_neues_tage").GetInt32(), doppelt = daten.GetProperty("anmarsch_doppelt_tage").GetInt32(), hub = daten.GetProperty("hubschrauber_tage").GetInt32();
            foreach (var ziel in k.Fahrten.Alle.Select(f => f.Ziel).Distinct())
                foreach (var (name, n) in new[] { ("niemand Neues", neue), ("Anmarsch doppelt", doppelt), ("Hubschrauber", hub) })
                {
                    if (ls.Invoke(ex, new object[] { ziel, k.Heute, 20000 }) is not DateOnly b) goto weiter;
                    foreach (var (t, soll) in new[] { (-1, false), (0, true), (1, true), (n - 1, true), (n, true), (n + 1, false) })
                    {
                        var tag = b.AddDays(t);
                        bool ist = name == "niemand Neues" ? k.Expeditionen.BebenSperre(ziel, tag) : name == "Anmarsch doppelt" ? k.Expeditionen.AnmarschMal(ziel, tag) > 1 : k.Expeditionen.HubschrauberMal(ziel, tag) != 1;
                        if (t == -1 && ls.Invoke(ex, new object[] { ziel, tag, n }) is DateOnly) continue;
                        P("Beben 28 Folgen eines Bebens", $"{name}: Tag {t} nach dem Beben ({n})", soll, ist);
                    }
                    if (name == "Hubschrauber") return;
                    weiter:;
                }
        });

        Versuch("Mentor suchen ab 16 bis 29", () =>
        {
            var su = bt.GetMethod("Sucht", F)!; bool S(int x) => (bool)su.Invoke(bez, new object[] { x })!;
            foreach (var x in alle.Where(x => k.Bestand.Alter(x) is > 18 and < 28))
            {
                if (!S(x)) continue; var alt = GebVon(x);
                foreach (var (j, tage, soll) in new[] { (16, -1, false), (16, 0, true), (30, -1, true), (30, 0, false) }) { Geb(x, k.Heute.AddYears(-j).AddDays(-tage)); P("Mentor 105 sucht von 16 bis unter 30", $"{j} Jahre{tage:+0;-0;+0} Tage", soll, S(x)); }
                Geb(x, alt); return;
            }
            Console.WriteLine("info\tniemand sucht");
        });

        Versuch("Versprochene Reise", () =>
        {
            var vr = bt.GetMethod("VersprichtReise", F)!; var z = E(bez, "Z"); var alt = (int)Feld(z, "ReiseBis");
            foreach (var (t, soll) in new[] { (29, 1), (30, 1), (31, 2) }) { var neu = Neue(() => vr.Invoke(bez, new object[] { k.Heute.AddDays(t) })); P("Zuhause 285 Erinnerung 30 Tage vorher", $"Reise bis in {t} Tagen", soll, neu.Count); }
            Setze(z, "ReiseBis", alt);
        });

        Versuch("Kind wird 18", () =>
        {
            var le = Thema(k, "Leute"); var mk = le.GetType().GetMethod("MerkeKind", F)!; int eltern = alle.First(x => k.Bestand.Alter(x) is > 45 and < 60);
            int nr = 40;
            foreach (var (t, soll) in new[] { (-1, 0), (0, 1), (1, 1) })
            {
                var geboren = k.Heute.AddYears(-18).AddDays(t); var a = mk.GetParameters().Select(p => p.ParameterType == typeof(DateOnly) ? (object)geboren : 0).ToArray(); a[0] = eltern; a[1] = nr++;
                var neu = Neue(() => mk.Invoke(le, a));
                P("LeuteKinder 31 Kind nur wenn 18 nicht vorbei", $"18. Geburtstag heute{t:+0;-0;+0}", soll, neu.Count);
            }
        });

        Versuch("Auspacken im Alter", () =>
        {
            var rd = bt.GetMethods(F).First(m => m.Name == "Redet" && m.GetParameters().Length == 2 && m.ReturnType == typeof(bool)); var au = E(D, "Auspacken"); var alter = Convert.ToInt32(au.GetType().GetField("Alter", F)?.GetValue(au) ?? au.GetType().GetProperty("Alter", F)?.GetValue(au) ?? au.GetType().GetField("Item3")!.GetValue(au));
            bool Rd(int m, int t) => (bool)rd.Invoke(bez, new object[] { m, t })!;
            foreach (var m in alle.Take(400))
            {
                int t = alle[^1]; var alt = GebVon(m); Geb(m, k.Heute.AddYears(-30));
                if (Rd(m, t)) { Geb(m, alt); continue; }
                Console.WriteLine($"info\tAuspacken ab {alter} Jahren");
                foreach (var (j, soll) in new[] { (alter - 1, false), (alter, true), (alter + 1, true) }) { Geb(m, k.Heute.AddYears(-j).AddDays(-1)); P("Tricks 293 Alte packen aus", $"{j} Jahre", soll, Rd(m, t)); }
                Geb(m, alt); return;
            }
        });
        Console.WriteLine($"info\tstimmt {ok}, Abweichung {nein}");
    }
}
