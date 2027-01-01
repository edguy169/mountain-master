using System.Collections;
using System.Reflection;
using MountainMaster.Kern.Karriere;
namespace Redwm;

public static partial class Befehle
{
    // Liste 3: Familie, Partnerschaft, Vereinsplan
    public static void Grenze14(int saat)
    {
        const BindingFlags F = BindingFlags.Static | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        int ok = 0, nein = 0;
        void P(string stelle, string fall, object soll, object ist) { bool g = Equals(soll, ist); if (g) ok++; else nein++; Console.WriteLine($"{(g ? "stimmt" : "ABWEICHUNG")}\t{stelle}\t{fall}\tsoll {soll}\tist {ist}"); }
        FragtSeiten.Fragt = false; var w = Welt.Neu(saat, 500); w.K.Weiter(300); var k = w.K; int ich = w.Ich;
        var bez = Thema(k, "Beziehungen"); var bt = bez.GetType(); var D = Feld(bez, "D");
        object? M(object o, string n, params object?[] a) => o.GetType().GetMethods(F).First(m => m.Name == n && m.GetParameters().Length == a.Length && m.GetParameters().Select((p, i) => a[i] is null || (Nullable.GetUnderlyingType(p.ParameterType) ?? p.ParameterType).IsInstanceOfType(a[i])).All(x => x)).Invoke(o, a);
        object? E(object o, string n) => o.GetType().GetProperty(n, F)?.GetValue(o) ?? o.GetType().GetField(n, F)!.GetValue(o);
        void Schritt(Action a) => k.Verteiler.Schritt(a);
        void Versuch(string name, Action a) { try { a(); } catch (Exception x) { var e = x; while (e.InnerException is not null) e = e.InnerException; Console.WriteLine($"TESTFEHLER\t{name}: {e.Message} {e.StackTrace?.Split('\n')[0]}"); } }
        int Tag() => k.Heute.DayNumber;
        var leben = (object)Feld(bez, "_leben");
        object Leben(int n) => leben.GetType().GetProperty("Item")!.GetValue(leben, new object[] { n })!;
        var alle = k.Bestand.Lebende.Select(p => p.Nummer).Where(x => x != ich).ToList();
        void Geb(int n, DateOnly d) => Setze(k.Bestand[n].Kletterer, "Geburtstag", d);
        DateOnly GebVon(int n) { var o = k.Bestand[n].Kletterer; return (DateOnly)o.GetType().GetProperty("Geburtstag")!.GetValue(o)!; }

        Versuch("Passt als Paar", () =>
        {
            var passt = bt.GetMethod("Passt", F)!; var paar = E(D, "Kletterpaar")!; double symp = Convert.ToDouble(E(paar, "Item3")), abstand = Convert.ToDouble(E(paar, "Item2"));
            var jahrF = bt.GetField("Jahr", F) ; double jahr = jahrF is null ? 365.25 : Convert.ToDouble(jahrF.GetValue(bez));
            Console.WriteLine($"info\tSympathie ab {symp}, Abstand höchstens {abstand} Jahre, Jahr {jahr}");
            bool Geht(int a, int b) => (bool)passt.Invoke(bez, new object[] { a, b })!;
            void Mag(int a, int b, double s) { Schritt(() => M(bez, "Trage", a, b)); var c = M(bez, "Suche", a, b)!; Setze(c, "Sympathie", s); Setze(c, "Am", Tag()); }
            var frei = alle.Where(x => k.Bestand.Alter(x) is > 22 and < 40 && !k.Beziehungen.HatPartner(x)).Take(60).ToList();
            foreach (var a in frei) foreach (var b in frei)
            {
                if (a >= b || k.Bestand[a].Kletterer.Frau == k.Bestand[b].Kletterer.Frau) continue;
                var ga = GebVon(a); var gb = GebVon(b); var heim = ga; Geb(b, ga); Mag(a, b, 100); Mag(b, a, 100);
                if (!Geht(a, b)) { Geb(b, gb); continue; }
                foreach (var (s, soll) in new[] { (symp - .01, false), (symp, true) }) { Mag(a, b, s); Mag(b, a, 100); P("Familie 140 Sympathie für ein Paar", $"er zu ihr {s}", soll, Geht(a, b)); Mag(a, b, 100); Mag(b, a, s); P("Familie 140 Sympathie für ein Paar", $"sie zu ihm {s}", soll, Geht(a, b)); }
                Mag(a, b, 100); Mag(b, a, 100);
                int max = (int)Math.Floor(abstand * jahr);
                foreach (var (d, soll) in new[] { (max, true), (max + 1, false) }) { Geb(b, ga.AddDays(-d)); P("Familie 141 Altersabstand", $"{d} Tage", soll, Geht(a, b)); }
                Geb(a, k.Heute.AddYears(-20)); foreach (var (t, soll) in new[] { (-1, false), (0, true) }) { Geb(b, k.Heute.AddYears(-18).AddDays(-t)); P("Familie 140 Partner erst ab 18", $"18 Jahre{t:+0;-0;+0} Tage", soll, Geht(a, b)); }
                Geb(a, ga); Geb(b, gb); return;
            }
            Console.WriteLine("info\tkein passendes Paar gefunden");
        });

        Versuch("Gemeinsame Kinder erst wenn beide erwachsen", () =>
        {
            var gm = bt.GetMethod("GemeinsamMoeglich", F)!; int a = alle[0], b = alle[1]; var ga = GebVon(a); var gb = GebVon(b);
            Geb(a, new DateOnly(1950, 3, 10)); Geb(b, new DateOnly(1955, 6, 20)); int ab = new DateOnly(1973, 6, 20).DayNumber;
            foreach (var (t, soll) in new[] { (ab - 1, 0), (ab, 1), (ab + 1, 1) }) P("Familie 175 Kind erst ab 18 beider", $"Geburt {t - ab:+0;-0;+0} Tage", soll, ((int[])gm.Invoke(bez, new object[] { new[] { t }, a, b })!).Length);
            Geb(a, ga); Geb(b, gb);
        });

        Versuch("Unterhalt bis 18", () =>
        {
            var klein = bt.GetMethod("Klein", F)!; var geburt = E(D, "Geburt")!; int bis = Convert.ToInt32(E(geburt, "Item5"));
            foreach (var (t, soll) in new[] { (-1, false), (0, false), (1, true) }) P("Familie 251 Kind zählt bis zum Geburtstag", $"{bis}. Geburtstag {t:+0;-0;+0} Tage nach heute", soll, (bool)klein.Invoke(bez, new object[] { k.Heute.AddYears(-bis).AddDays(t).DayNumber })!);
        });

        Versuch("Nur noch schwanger", () =>
        {
            var nn = bt.GetMethod("NurNochSchwanger", F)!; var geburt = E(D, "Geburt")!; int monate = Convert.ToInt32(E(geburt, "Item1"));
            var l = Leben(alle[2]); var wk = (IList)Feld(l, "WirdKind"); var alt = wk.Cast<int>().ToList();
            int seit = Tag(), grenze = DateOnly.FromDayNumber(seit).AddMonths(monate).DayNumber;
            foreach (var (t, soll) in new[] { (grenze - 1, 1), (grenze, 1), (grenze + 1, 0) }) { wk.Clear(); wk.Add(t); nn.Invoke(bez, new object[] { l, seit, 5 }); P("Familie 222 schon unterwegs", $"{t - grenze:+0;-0;+0} Tage zu {monate} Monaten", soll, wk.Count); }
            wk.Clear(); foreach (var x in alt) wk.Add(x);
        });

        Versuch("Gerede nach der Lüge", () =>
        {
            var lz = bt.GetMethod("LiestZeitung", F)!; var z = E(bez, "Z")!; var un = (IList)Feld(z, "Unklar"); var typ = un.GetType().GetGenericArguments()[0];
            var ichL = Leben(ich); var st = ichL.GetType().GetField("Stand", F)!; st.SetValue(ichL, Enum.Parse(st.FieldType, "Allein"));
            var ich2 = k.Bestand[ich].Kletterer; int er = alle.First(x => k.Bestand.Alter(x) is > 22 and < 40 && k.Bestand[x].Kletterer.Frau != ich2.Frau && !k.Beziehungen.HatPartner(x));
            Schritt(() => M(bez, "WirdPaar", er)); Console.WriteLine($"info\tPartner {er}, HabPartner {E(bez, "HabPartner")}");
            z = E(bez, "Z")!; un = (IList)Feld(z, "Unklar");
            foreach (var (alter, soll) in new[] { (119, 1), (120, 1), (121, 0) }) { un.Clear(); un.Add(Activator.CreateInstance(typ, Tag() - alter, 1, 0, "kein_ziel")); Schritt(() => lz.Invoke(bez, null)); P("Privatleben 706 Unklares verjährt nach 120 Tagen", $"{alter} Tage alt", soll, un.Count); }
            un.Clear();
        });

        Versuch("Wegzeiten im letzten Jahr", () =>
        {
            var wz = bt.GetMethod("WiederZuhause", F)!;
            int a = alle.FirstOrDefault(x => k.Fahrten.Alle.Any(f => f.Leute.Contains(x) && f.Geblieben.Count == 0) && k.Beziehungen.HatPartner(x));
            if (a == 0) { Console.WriteLine("info\tniemand mit Partner und Fahrt"); return; }
            var f = k.Fahrten.Alle.First(x => x.Leute.Contains(a) && x.Geblieben.Count == 0); var l = Leben(a); var weg = (IList)Feld(l, "Weg"); var alt = weg.Cast<int>().ToList();
            foreach (var (alter, bleibt) in new[] { (364, true), (365, false), (366, false) })
            {
                weg.Clear(); weg.Add(Tag() - alter); weg.Add(7777); weg.Add(Tag() - 10); weg.Add(3);
                Schritt(() => wz.Invoke(bez, new object[] { f }));
                P("Privatleben 666 Wegzeit zählt 365 Tage", $"{alter} Tage alt", bleibt, weg.Cast<int>().Contains(7777));
            }
            weg.Clear(); foreach (var x in alt) weg.Add(x);
        });
        Console.WriteLine($"info\tstimmt {ok}, Abweichung {nein}");
    }
}
