using System.Collections;
using System.Reflection;
using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
namespace Redwm;

/// <summary>Gemeinsames Werkzeug der Proben ab Grenze21.</summary>
public sealed class Pr
{
    public const BindingFlags F = BindingFlags.Static | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
    public int Ok, Nein;
    public Welt W; public Karrierewelt K; public int Ich; public List<int> Alle;
    public Pr(int saat, int wochen = 300, int leute = 500) { FragtSeiten.Fragt = false; W = Welt.Neu(saat, leute); W.K.Weiter(wochen); K = W.K; Ich = W.Ich; Alle = K.Bestand.Lebende.Select(p => p.Nummer).Where(x => x != Ich).ToList(); }
    public void P(string stelle, string fall, object? soll, object? ist) { bool g = Equals(soll, ist); if (g) Ok++; else Nein++; Console.WriteLine($"{(g ? "stimmt" : "ABWEICHUNG")}\t{stelle}\t{fall}\tsoll {soll}\tist {ist}"); }
    public void Info(string s) => Console.WriteLine("info\t" + s);
    public void Ende() => Info($"stimmt {Ok}, Abweichung {Nein}");
    public object T(string name) => typeof(Karrierewelt).GetProperty(name, F)!.GetValue(K)!;
    static IEnumerable<Type> Kette(Type t) { for (Type? x = t; x != null; x = x.BaseType) yield return x; }
    static bool Passt(MethodBase m, object?[] a) => m.GetParameters().Length == a.Length && m.GetParameters().Select((p, i) => { var t = p.ParameterType.IsByRef ? p.ParameterType.GetElementType()! : p.ParameterType; return a[i] is null || (Nullable.GetUnderlyingType(t) ?? t).IsInstanceOfType(a[i]); }).All(x => x);
    public static object? M(object o, string n, params object?[] a)
    {
        var typ = o as Type ?? o.GetType();
        var m = Kette(typ).SelectMany(t => t.GetMethods(F | BindingFlags.DeclaredOnly)).FirstOrDefault(m => m.Name == n && Passt(m, a)) ?? throw new Exception($"keine Methode {n}/{a.Length} an {typ.Name}");
        return m.Invoke(o is Type ? null : o, a);
    }
    public static object? E(object o, string n)
    {
        var typ = o as Type ?? o.GetType(); var obj = o is Type ? null : o;
        foreach (var t in Kette(typ)) { if (t.GetProperty(n, F | BindingFlags.DeclaredOnly) is { } p) return p.GetValue(obj); if (t.GetField(n, F | BindingFlags.DeclaredOnly) is { } f) return f.GetValue(obj); }
        throw new Exception($"kein Feld {n} an {typ.Name}");
    }
    public static void S(object o, string n, object? v)
    {
        foreach (var t in Kette(o.GetType())) { if (t.GetField(n, F | BindingFlags.DeclaredOnly) is { } f) { f.SetValue(o, v); return; } if (t.GetField($"<{n}>k__BackingField", F | BindingFlags.DeclaredOnly) is { } b) { b.SetValue(o, v); return; } if (t.GetProperty(n, F | BindingFlags.DeclaredOnly) is { CanWrite: true } p) { p.SetValue(o, v); return; } }
        throw new Exception($"kein Feld {n} an {o.GetType().Name}");
    }
    public void Schritt(Action a) => K.Verteiler.Schritt(a);
    public void Versuch(string name, Action a) { try { a(); } catch (Exception x) { var e = x; while (e.InnerException is not null) e = e.InnerException; Console.WriteLine($"TESTFEHLER\t{name}: {e.Message} {string.Join(" / ", (e.StackTrace ?? "").Split('\n').Take(3).Select(z => z.Trim()))}"); } }
    /// <summary>Setzt den Würfel eines Themas auf eine Saat und gibt die ersten Würfe zurück.</summary>
    public double[] Wurf(object thema, long saat, int n = 4) { var v = new Zufall(saat); var w = Enumerable.Range(0, n).Select(_ => v.Random()).ToArray(); S(thema, "_wuerfel", new Zufall(saat)); return w; }
    public long Saat(Func<double, bool> passt) { for (long s = 1; ; s++) if (passt(new Zufall(s).Random())) return s; }
    public int Tag => K.Heute.DayNumber;
    public void Geb(int n, DateOnly d) => S(K.Bestand[n].Kletterer, "Geburtstag", d);
    public DateOnly GebVon(int n) => (DateOnly)E(K.Bestand[n].Kletterer, "Geburtstag")!;
}
