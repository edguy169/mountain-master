using System.Collections;
using System.Reflection;
using MountainMaster.Kern.Karriere;
namespace Redwm;

public static partial class Befehle
{
    // Liste 3: Mentor, Streit, Genehmigung, Geber
    public static void Grenze12(int saat)
    {
        const BindingFlags F = BindingFlags.Static | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        int ok = 0, nein = 0;
        void P(string stelle, string fall, object soll, object ist) { bool g = Equals(soll, ist); if (g) ok++; else nein++; Console.WriteLine($"{(g ? "stimmt" : "ABWEICHUNG")}\t{stelle}\t{fall}\tsoll {soll}\tist {ist}"); }
        FragtSeiten.Fragt = false; var w = Welt.Neu(saat, 500); w.K.Weiter(400); var k = w.K; int ich = w.Ich;
        object? M(object o, string n, params object?[] a) => o.GetType().GetMethods(F).First(m => m.Name == n && m.GetParameters().Length == a.Length && m.GetParameters().Select((p, i) => a[i] is null || (Nullable.GetUnderlyingType(p.ParameterType) ?? p.ParameterType).IsInstanceOfType(a[i])).All(x => x)).Invoke(o, a);
        object? E(object o, string n) => o.GetType().GetProperty(n, F)?.GetValue(o) ?? o.GetType().GetField(n, F)!.GetValue(o);
        void Schritt(Action a) => k.Verteiler.Schritt(a);
        void Versuch(string name, Action a) { try { a(); } catch (Exception x) { var e = x; while (e.InnerException is not null) e = e.InnerException; Console.WriteLine($"TESTFEHLER\t{name}: {e.Message} {e.StackTrace?.Split('\n')[0]}"); } }
        object G(int n) => StandVon(k, n);
        void Reich(int n, int m) { var g = G(n); Setze(g, "Seit", k.Heute); Setze(g, "Stand", m); Setze(g, "Summe", 0); }
        var bez = Thema(k, "Beziehungen"); var bt = bez.GetType(); var D = Feld(bez, "D");
        var erw = k.Bestand.Lebende.Select(p => p.Nummer).Where(x => x != ich && k.Bestand.Alter(x) is > 25 and < 45 && !k.Fahrten.Von(x).Any()).ToList();

        Versuch("Mentor zahlt", () =>
        {
            double anteil = Convert.ToDouble(bt.Assembly.GetType(D.GetType().FullName!)!.GetProperty("MentorAnteil", F)?.GetValue(D) ?? D.GetType().GetField("MentorAnteil", F)!.GetValue(D));
            int m = erw.First(x => k.Planung.Lebenstraum(x) is null || !k.Fahrten.Von(x).Any());
            Reich(m, 10000); int grenze = (int)Math.Floor(anteil * 10000);
            var kz = bt.GetMethod("KoennteZahlen", F)!; bool basis = (bool)kz.Invoke(bez, new object[] { m, 0 })!;
            if (!basis) { Console.WriteLine("info\tdieser Mentor zahlt auch 0 nicht (anderer Grund)"); return; }
            foreach (var (b, soll) in new[] { (grenze, true), (grenze + 1, false) }) P("Mentor 251 Mentor zahlt bis zum Anteil", $"{b} bei Konto 10000, Anteil {anteil}", soll, (bool)kz.Invoke(bez, new object[] { m, b })!);
            Reich(m, -500); P("Mentor 251 Mentor zahlt bis zum Anteil", "1 bei Schulden", false, (bool)kz.Invoke(bez, new object[] { m, 1 })!);
        });

        Versuch("Streit und Rivalen", () =>
        {
            var riv = E(D, "Rivale")!; int ab = 0, jahre = 0; double abP = Convert.ToDouble(E(riv, "Item" + 1));
            var namen = riv.GetType().GetFields().Select(f => f.Name + "=" + f.GetValue(riv)); var props = riv.GetType().GetProperties().Select(q => q.Name + "=" + q.GetValue(riv));
            Console.WriteLine("info\tRivale " + string.Join(", ", namen.Concat(props)));
            abP = Convert.ToDouble(riv.GetType().GetProperty("Ab")?.GetValue(riv) ?? riv.GetType().GetField("Item1")!.GetValue(riv));
            jahre = Convert.ToInt32(riv.GetType().GetField("Item6")!.GetValue(riv));
            var gilt = bt.GetMethod("Gilt", F)!; var tt = gilt.GetParameters()[0].ParameterType; int g = erw[0]; int alt = k.Heute.AddYears(-jahre).DayNumber;
            foreach (var (pkt, tag, soll) in new[] { (abP - .01, k.Heute.DayNumber, false), (abP, k.Heute.DayNumber, true), (abP, alt - 1, false), (abP, alt, true), (abP, alt + 1, true) })
                P("Streit 138 Rivale gilt", $"Punkte {pkt} (ab {abP}), Tag {tag - alt:+0;-0;+0} zur Grenze", soll, (bool)gilt.Invoke(bez, new[] { Activator.CreateInstance(tt, g, pkt, tag) })!);
            var en = E(D, "Entschuldigung")!; double streit = Convert.ToDouble(en.GetType().GetField("Item3")!.GetValue(en));
            var merk = (IDictionary)Feld(k.Vormerkliste, "_nachNr"); var bs = bt.GetMethod("BereutStreit", F)!; int a = erw[1], b = erw[2];
            int Zahl() => merk.Values.Cast<Vormerkung>().Count(v => v.Art == "beziehungen/entschuldigung" && v.Wer == b);
            foreach (var (s, soll) in new[] { (streit - .01, 1), (streit, 1), (streit + .01, 0) }) { int v = Zahl(); Schritt(() => bs.Invoke(bez, new object[] { a, b, s })); P("Streit 33 bereut den Streit", $"Sympathie {s} (bis {streit})", soll, Zahl() - v); }
        });

        var ex = Thema(k, "Expeditionen"); var et = ex.GetType();
        Versuch("Sperre und Genehmigung", () =>
        {
            var sp = (IDictionary)Feld(ex, "_sperre"); var ges = et.GetMethod("Gesperrt", F)!;
            var lt = sp.GetType().GetGenericArguments()[1]; var st = lt.GetGenericArguments()[0]; int n = erw[3]; var tag = k.Heute.AddDays(100);
            foreach (var (bis, offen, soll) in new[] { (-1, 0, false), (0, 0, false), (1, 0, true), (-1, 5, true) })
            {
                var l = (IList)Activator.CreateInstance(lt)!; object s;
                var c = st.GetConstructors(F).OrderByDescending(x => x.GetParameters().Length).First();
                if (c.GetParameters().Length >= 3) s = c.Invoke(c.GetParameters().Select(q => q.Name!.ToLower() == "land" ? (object)"Nepal" : q.Name!.ToLower() == "bis" ? tag.DayNumber + bis : q.Name!.ToLower() == "offen" ? offen : Activator.CreateInstance(q.ParameterType)!).ToArray());
                else { s = Activator.CreateInstance(st, true)!; Setze(s, "Land", "Nepal"); Setze(s, "Bis", tag.DayNumber + bis); Setze(s, "Offen", offen); }
                l.Add(s); sp[n] = l;
                P("Genehmigungen 43 Land gesperrt", $"Sperre bis Reisetag{bis:+0;-0;+0}, offene Strafe {offen}", soll, (bool)ges.Invoke(ex, new object[] { n, "Nepal", tag })!);
            }
            sp.Remove(n);
            var dl = et.GetMethod("DarfErLos", F)!;
            var f = k.Fahrten.Alle.FirstOrDefault(x => x.Stand == Fahrtstand.Geplant && !(bool)et.GetMethod("DarfLos", F)!.Invoke(ex, new object[] { x.Nr })!);
            if (f is null) { Console.WriteLine("info\tkeine geplante Fahrt ohne Genehmigung"); return; }
            var a0 = f.Abreise;
            foreach (var (tage, soll) in new[] { (2, "Geplant"), (1, "Geplatzt") })
            { Setze(f, "Abreise", k.Heute.AddDays(tage)); Schritt(() => dl.Invoke(ex, new object[] { f.Nr })); P("Genehmigungen 144 ohne Genehmigung keine Abreise", $"Abreise in {tage} Tagen", soll, f.Stand.ToString()); }
        });

        var geld = Thema(k, "Geld");
        Versuch("Frei vom Vertrag", () =>
        {
            var alle = (IDictionary)Feld(geld, "_vertraege"); var v = alle.Values.Cast<object>().First(); var frei = geld.GetType().GetMethod("Frei", F, new[] { v.GetType(), typeof(int) })!;
            Setze(v, "Rest", 111); Setze(v, "Beitrag", 1000); Setze(v, "Vorgriff", 300); int j = k.Heute.Year;
            foreach (var (jahr, bisJahr, soll) in new (int, int?, int)[] { (j, null, 111), (j - 1, null, 111), (j + 1, null, 700), (j + 1, j, 0), (j + 1, j + 1, 700) })
            { Setze(v, "Bis", bisJahr is { } bj ? new DateOnly(bj, 12, 31) : null!); P("GeldGeber 119 Rest je Jahr", $"Jahr {jahr - j:+0;-0;+0}, Vertrag bis {(bisJahr is null ? "offen" : (bisJahr - j).ToString())}", soll, (int)frei.Invoke(geld, new object[] { v, jahr })!); }
        });
        Console.WriteLine($"info\tstimmt {ok}, Abweichung {nein}");
    }
}
