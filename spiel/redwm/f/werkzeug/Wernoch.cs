using System.Collections;
using System.Reflection;
using MountainMaster.Kern.Karriere;
namespace Redwm;

public static partial class Befehle
{
    public static void Wernoch(int saat, int schritte)
    {
        const BindingFlags F = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;
        FragtSeiten.Fragt = false; var w = Welt.Neu(saat, 400); w.K.Weiter(schritte); var k = w.K; int ich = w.Ich;
        Console.WriteLine($"info\tHeute {k.Heute:yyyy-MM-dd}, lebt {k.SpielerLebt}, Lebende {k.Bestand.Lebende.Count}, alle {k.Bestand.Alle.Count()}");
        var bez = Thema(k, "Beziehungen"); var ruhm = Thema(k, "Ruhm");
        // von Hand: nahe Leute sterben lassen und in Rente schicken
        var nah = new HashSet<int>();
        void Nimm(IEnumerable<int> l, int n) { foreach (var x in l.Where(x => x != ich && k.Bestand.Lebt(x)).Take(n)) nah.Add(x); }
        Nimm(k.Beziehungen.Freunde(ich), 2); Nimm(k.Beziehungen.Mentoren(ich), 1); Nimm(k.Beziehungen.Rivalen(ich), 1); Nimm(k.Leute.Eltern(ich), 1); Nimm(k.Beziehungen.Bekannte(ich), 3);
        var andere = k.Bestand.Lebende.Select(p => p.Nummer).Where(x => x != ich && !nah.Contains(x)).ToList();
        Nimm(andere.Where((x, i) => i % 9 == 0), 40);
        var tot = nah.ToHashSet();
        foreach (var x in tot) k.Verteiler.Schritt(() => k.Leute.Stirbt(x, Todesart.Unfall));
        var rente = andere.Where((x, i) => i % 7 == 3 && !tot.Contains(x) && k.Bestand.Lebt(x)).Take(60).ToHashSet();
        var namen = Feld(ruhm, "_name")!; var finde = namen.GetType().GetMethods().First(m => m.Name == "Finde");
        int gesetzt = 0; foreach (var x in rente.ToArray()) { if (finde.Invoke(namen, new object[] { x }) is { } n) { Setze(n, "Stand", Karrierestand.Rente); gesetzt++; } else rente.Remove(x); }
        var alleTot = k.Bestand.Alle.Where(p => !k.Bestand.Lebt(p.Nummer)).Select(p => p.Nummer).ToHashSet();
        Console.WriteLine($"info\tvon Hand gestorben {tot.Count}, tot insgesamt {alleTot.Count}, in Rente gesetzt {gesetzt}");
        var wen = new[] { ich }.Concat(k.Bestand.Lebende.Select(p => p.Nummer).Where(x => x != ich)).Take(500).ToList();
        var lander = k.Bestand.Lebende.Select(p => p.Kletterer.Land).Distinct().ToList();
        var ziele = k.Fahrten.Alle.Select(f => f.Ziel).Distinct().Take(40).ToList();
        var typen = new[] { typeof(IReadOnlyList<int>), typeof(int[]), typeof(IEnumerable<int>), typeof(List<int>), typeof(HashSet<int>) };
        foreach (var name in new[] { "Beziehungen", "Leute", "Planung", "Expeditionen", "Ruhm", "Zeit", "Geld" })
        {
            var t = Thema(k, name);
            foreach (var m in t.GetType().GetMethods(F).Where(m => typen.Contains(m.ReturnType)).OrderBy(m => m.Name))
            {
                var p = m.GetParameters(); IEnumerable<object?[]> aufrufe;
                if (p.Length >= 1 && p[0].ParameterType == typeof(int) && p.Skip(1).All(q => q.HasDefaultValue)) aufrufe = wen.Select(x => new object?[] { x }.Concat(p.Skip(1).Select(q => q.DefaultValue)).ToArray());
                else if (p.Length == 1 && p[0].ParameterType == typeof(string) && p[0].Name == "land") aufrufe = lander.Select(x => new object?[] { x });
                else if (p.Length == 1 && p[0].ParameterType == typeof(string)) aufrufe = ziele.Select(x => new object?[] { x });
                else if (p.Length == 0) aufrufe = new[] { Array.Empty<object?>() };
                else { Console.WriteLine($"nicht\t{name}.{m.Name}({string.Join(",", p.Select(q => q.ParameterType.Name + " " + q.Name))})"); continue; }
                int n = 0, eintraege = 0, mitTot = 0, mitRente = 0, selbst = 0, doppelt = 0, fehler = 0; var bsp = ""; 
                foreach (var a in aufrufe)
                {
                    List<int> l; try { l = ((IEnumerable<int>)m.Invoke(t, a)!).ToList(); } catch (Exception x) { fehler++; if (bsp == "") bsp = x.InnerException?.Message ?? x.Message; continue; }
                    n++; eintraege += l.Count; if (l.Count != l.Distinct().Count()) doppelt++;
                    // nur Listen zu Lebenden zählen
                    int arg = a.Length > 0 && a[0] is int i ? i : 0;
                    foreach (var x in l) { if (alleTot.Contains(x)) { mitTot++; if (bsp == "") bsp = $"{arg}->{x}"; } if (rente.Contains(x)) mitRente++; if (x == arg && arg != 0) selbst++; }
                }
                Console.WriteLine($"liste\t{name}.{m.Name}\tAufrufe {n}\tEinträge {eintraege}\ttot {mitTot}\tRente {mitRente}\tselbst {selbst}\tdoppelt {doppelt}\tFehler {fehler}\t{bsp}");
            }
        }
    }
}
