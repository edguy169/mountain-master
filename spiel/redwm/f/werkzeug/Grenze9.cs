using System.Collections;
using System.Reflection;
using MountainMaster.Kern.Karriere;
namespace Redwm;

public static partial class Befehle
{
    // Liste 3: Urlaub, Fehltage, Krankheit, Ausrüstung
    public static void Grenze9(int saat)
    {
        const BindingFlags F = BindingFlags.Static | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        int ok = 0, nein = 0;
        void P(string stelle, string fall, object soll, object ist) { bool g = Equals(soll, ist); if (g) ok++; else nein++; Console.WriteLine($"{(g ? "stimmt" : "ABWEICHUNG")}\t{stelle}\t{fall}\tsoll {soll}\tist {ist}"); }
        FragtSeiten.Fragt = false; var w = Welt.Neu(saat, 400); w.K.Weiter(700); var k = w.K; int ich = w.Ich;
        var geld = Thema(k, "Geld"); var R = Feld(geld, "R"); var gt = geld.GetType();
        object? M(object o, string n, params object?[] a) => o.GetType().GetMethods(F).First(m => m.Name == n && m.GetParameters().Length == a.Length && m.GetParameters().Select((p, i) => a[i] is null || (Nullable.GetUnderlyingType(p.ParameterType) ?? p.ParameterType).IsInstanceOfType(a[i])).All(x => x)).Invoke(o, a);
        void Schritt(Action a) => k.Verteiler.Schritt(a);
        void Versuch(string name, Action a) { try { a(); } catch (Exception x) { var e = x; while (e.InnerException is not null) e = e.InnerException; Console.WriteLine($"TESTFEHLER\t{name}: {e.Message} {e.StackTrace?.Split('\n')[0]}"); } }
        object G(int n) => StandVon(k, n);
        void Reich(int n, int m) { var g = G(n); Setze(g, "Seit", k.Heute); Setze(g, "Stand", m); Setze(g, "Summe", 0); }
        var ft = gt.Assembly.GetTypes().First(t => t.Name == "Freizeit" && t.Namespace!.Contains("Karriere"));
        object Frei(DateOnly von, DateOnly bis, int fahrt) { var x = Activator.CreateInstance(ft, true)!; Setze(x, "Von", von); Setze(x, "Plan", bis); Setze(x, "Bis", bis); Setze(x, "Fahrt", fahrt); return x; }
        var D = (System.Text.Json.JsonElement)Feld(R, "D"); var r = D.GetProperty("fehltage");
        int verwarn = r.GetProperty("verwarnung_ab").GetInt32(), kuend = r.GetProperty("kuendigung_ab").GetInt32(), monate = r.GetProperty("in_monaten").GetInt32();
        Console.WriteLine($"info\tVerwarnung ab {verwarn}, Kündigung ab {kuend}, in {monate} Monaten");
        var frei = k.Bestand.Lebende.Select(p => p.Nummer).Where(x => x != ich && k.Bestand.Alter(x) is > 22 and < 55 && !k.Fahrten.Von(x).Any()).ToList();

        Versuch("Fehltage", () =>
        {
            Fehltage? letzte = null; k.Verteiler.Hoere<Fehltage>("probe", m => letzte = m);
            var ver = gt.GetMethod("Verspaetet", F)!;
            var namen = frei.Select(x => (x, b: k.Geld.Beruf(x))).ToList();
            Console.WriteLine("info\tBerufe: " + string.Join(", ", namen.GroupBy(a => a.b).Select(a => $"{a.Key} {a.Count()}")));
            var ang = namen.Where(a => a.b is not ("Arzt" or "Anwalt" or "Bergfuehrer" or "Student" or "Profi" or "Lehrer")).Select(a => a.x).Where(x => (int)Feld(G(x), "Nebenjob") >= 0).ToList();
            // letzter Tag so wählen, dass genau ein Lohntag fehlt
            int n = 0; DateOnly ende = default;
            var mo = k.Heute; while (mo.DayOfWeek != DayOfWeek.Monday) mo = mo.AddDays(-1); mo = mo.AddDays(-7);
            foreach (var x in ang)
            {
                var g = G(x); ((IList)Feld(g, "Fehlt")).Clear(); ((IList)Feld(g, "Frei")).Clear(); Setze(g, "KrankBezahltBis", null!); letzte = null; Reich(x, 100000);
                Schritt(() => ver.Invoke(geld, new object[] { x, g, Frei(mo.AddDays(-7), mo.AddDays(-1), 0), mo, false }));
                if (letzte is { Tage: 1 }) { n = x; break; }
            }
            if (n == 0) { Console.WriteLine("info\tniemand mit einem Lohntag am Montag"); return; }
            var s = G(n); Console.WriteLine($"info\tPerson {n}, {k.Geld.Beruf(n)}");
            void Fall(string text, Fehlfolge? soll, (DateOnly, int)[] vorher, bool entsch = false, DateOnly? krank = null)
            {
                var l = (IList)Feld(G(n), "Fehlt"); l.Clear(); foreach (var v in vorher) l.Add(v); ((IList)Feld(G(n), "Frei")).Clear(); Setze(G(n), "KrankBezahltBis", krank is { } kb ? kb : null!); letzte = null; Reich(n, 100000); int konto = k.Geld.Konto(n);
                var beruf = (string)Feld(G(n), "Beruf");
                Schritt(() => ver.Invoke(geld, new object[] { n, G(n), Frei(mo.AddDays(-7), mo.AddDays(-1), 0), mo, entsch }));
                P("GeldUrlaub 274/281/284 Fehltage", text, soll?.ToString() ?? "nichts", letzte?.Folge.ToString() ?? "nichts");
                Setze(G(n), "Beruf", beruf);
            }
            var h = k.Heute;
            Fall($"mit diesem {verwarn - 1} Tage", Fehlfolge.Spruch, new[] { (h.AddMonths(-1), verwarn - 2) });
            Fall($"mit diesem {verwarn} Tage", verwarn >= kuend ? Fehlfolge.Kuendigung : Fehlfolge.Verwarnung, new[] { (h.AddMonths(-1), verwarn - 1) });
            Fall($"mit diesem {kuend - 1} Tage", Fehlfolge.Verwarnung, new[] { (h.AddMonths(-1), kuend - 2) });
            Fall($"mit diesem {kuend} Tage", Fehlfolge.Kuendigung, new[] { (h.AddMonths(-1), kuend - 1) });
            Fall($"alte Tage genau {monate} Monate her zählen nicht", Fehlfolge.Spruch, new[] { (h.AddMonths(-monate), 100) });
            Fall($"alte Tage einen Tag jünger zählen", Fehlfolge.Kuendigung, new[] { (h.AddMonths(-monate).AddDays(1), 100) });
            Fall("entschuldigt", Fehlfolge.NurDerLohn, new[] { (h.AddMonths(-1), 100) }, true);
            Fall("verletzt bis über den Tag hinaus", null, Array.Empty<(DateOnly, int)>(), false, mo.AddDays(1));
            Fall("verletzt nur bis zu dem Tag", Fehlfolge.Spruch, Array.Empty<(DateOnly, int)>(), false, mo);
        });

        Versuch("Zurück von der Fahrt", () =>
        {
            var zur = gt.GetMethod("KommtZurueck", F)!; Fehltage? letzte = null; k.Verteiler.Hoere<Fehltage>("probe2", m => letzte = m);
            var f = k.Fahrten.Alle.First(); int n = frei.First(x => k.Geld.Beruf(x) == "Angestellter" || k.Geld.Beruf(x).StartsWith("Vollzeit") || k.Geld.Beruf(x).Length > 0);
            var mo = k.Heute; while (mo.DayOfWeek != DayOfWeek.Monday) mo = mo.AddDays(-1);
            foreach (var (bisPlus, fruehRest) in new[] { (-1, false), (0, false), (1, true) })
            {
                var l = (IList)Feld(G(n), "Frei"); l.Clear(); var x = Frei(k.Heute.AddDays(-20), k.Heute.AddDays(-1 + bisPlus), f.Nr); l.Add(x); letzte = null;
                Schritt(() => zur.Invoke(geld, new object[] { n, G(n), f }));
                bool neu = !l.Contains(x);
                P("GeldUrlaub 253 früher zurück", $"Urlaub geplant bis gestern{bisPlus:+0;-0;+0}", fruehRest, neu);
                if (bisPlus == 1) P("GeldUrlaub 253 früher zurück", "Rest bleibt: neuer Urlaub endet gestern", k.Heute.AddDays(-1), (DateOnly)Feld(l[0]!, "Plan"));
            }
            ((IList)Feld(G(n), "Frei")).Clear();
        });

        Versuch("Frei für die Fahrt", () =>
        {
            var ff = gt.GetMethod("FreiFuer", F)!; var f = k.Fahrten.Alle.First(); var (a0, r0) = (f.Abreise, f.Rueckkehr); int n = frei[3];
            foreach (var (dauer, soll) in new[] { (0, 0), (1, 0), (2, 1), (5, 4) })
            {
                ((IList)Feld(G(n), "Frei")).Clear(); Setze(f, "Abreise", k.Heute.AddDays(30)); Setze(f, "Rueckkehr", k.Heute.AddDays(30 + dauer));
                Schritt(() => ff.Invoke(geld, new object[] { n, G(n), f }));
                var x = ((IList)Feld(G(n), "Frei"))[0]!; P("GeldUrlaub 228 frei bis zum Tag vor der Rückkehr", $"Rückkehr {dauer} Tage nach Abreise, frei von Tag 0 bis Tag", soll, ((DateOnly)Feld(x, "Plan")).DayNumber - ((DateOnly)Feld(x, "Von")).DayNumber);
            }
            Setze(f, "Abreise", a0); Setze(f, "Rueckkehr", r0); ((IList)Feld(G(n), "Frei")).Clear();
        });

        Versuch("Aufräumen", () =>
        {
            var md = gt.GetMethod("MeldeAn", F)!; int n = frei[4]; var l = (IList)Feld(G(n), "Frei");
            foreach (var (tage, bleibt) in new[] { (-41, false), (-40, true), (-39, true) })
            {
                l.Clear(); var x = Frei(k.Heute.AddDays(tage - 2), k.Heute.AddDays(tage), 0); l.Add(x);
                Schritt(() => md.Invoke(geld, new object[] { n, G(n), k.Heute.AddDays(100), k.Heute.AddDays(101), 0, false }));
                P("GeldUrlaub 167 alter Urlaub fällt weg", $"endete vor {-tage} Tagen", bleibt, l.Contains(x));
            }
            l.Clear(); var uw = (IDictionary)Feld(G(n), "UrlaubWeg"); uw.Clear(); uw[k.Heute.Year - 1] = 3; uw[k.Heute.Year] = 4; uw[k.Heute.Year + 1] = 5;
            Schritt(() => md.Invoke(geld, new object[] { n, G(n), k.Heute.AddDays(1), k.Heute.AddDays(1), 0, false }));
            P("GeldUrlaub 168 alte Jahre fallen weg", "letztes Jahr / dieses / nächstes noch da", "False True True", $"{uw.Contains(k.Heute.Year - 1)} {uw.Contains(k.Heute.Year)} {uw.Contains(k.Heute.Year + 1)}");
            l.Clear(); uw.Clear();
        });

        Versuch("Liegt krank", () =>
        {
            var lk = gt.GetMethod("LiegtKrank", F)!; int n = frei[5];
            foreach (var (alt, neu, soll) in new[] { (10, 9, 10), (10, 10, 10), (10, 11, 11) })
            { Setze(G(n), "KrankBezahltBis", k.Heute.AddDays(alt)); Schritt(() => lk.Invoke(geld, new object[] { n, G(n), k.Heute.AddDays(neu) })); P("GeldUrlaub 292 verletzt zuhause", $"schon bis Tag {alt}, jetzt bis Tag {neu}", k.Heute.AddDays(soll), (DateOnly)Feld(G(n), "KrankBezahltBis")); }
        });

        Versuch("Ausrüstung", () =>
        {
            var zu = gt.GetMethod("ZuAlt", F)!; var st = gt.Assembly.GetTypes().First(t => t.Name == "Stueck" && t.Namespace!.Contains("Karriere"));
            int n = frei.First(x => k.Geld.Markt(x).Any(a => a.Tage == 0)); Reich(n, 1_000_000); var angebot = k.Geld.Markt(n).Where(a => a.Tage == 0).OrderBy(a => a.Gebraucht).First();
            Reich(n, angebot.Zusammen - 1); P("GeldAusruestung 87 Kaufen", $"1 unter {angebot.Zusammen}", false, k.Geld.Kaufe(n, angebot));
            Reich(n, angebot.Zusammen); P("GeldAusruestung 87 Kaufen", "genau genug", "True 0", $"{k.Geld.Kaufe(n, angebot)} {k.Geld.Konto(n)}");
            var teil = M(geld, "TeilVon", ((IList)Feld(G(n), "Sachen"))[^1]!);
            int haelt = (int)Feld(M(R.GetType().GetProperty("Ausruestung")!.GetValue(R)!, "Teil", teil)!, "HaeltJahre") ;
            var s = ((IList)Feld(G(n), "Sachen"))[^1]!; Setze(s, "Gebraucht", false);
            foreach (var (jahre, soll) in new[] { (haelt - 1, false), (haelt, true), (haelt + 1, true) })
            { Setze(s, "Gekauft", k.Heute.Year - jahre); P("GeldAusruestung 28 zu alt", $"{jahre} Jahre, hält {haelt}", soll, (bool)zu.Invoke(geld, new[] { s })!); }
        });
        Console.WriteLine($"info\tstimmt {ok}, Abweichung {nein}");
    }
}
