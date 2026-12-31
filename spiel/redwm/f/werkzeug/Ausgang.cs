using System.Collections;
using System.Reflection;
using System.Text.Json.Nodes;
namespace Redwm;

public static partial class Befehle
{
    static int _fz = 0;
    static object? Fuell(Type t, int tiefe)
    {
        _fz++;
        var u = Nullable.GetUnderlyingType(t); if (u != null) return Fuell(u, tiefe);
        if (t == typeof(int)) return 3 + _fz % 50;
        if (t == typeof(double)) return 1.25 + _fz % 7;
        if (t == typeof(bool)) return true;
        if (t == typeof(string)) return "s" + _fz;
        if (t == typeof(DateOnly)) return new DateOnly(1967, 3, 1).AddDays(_fz % 40);
        if (t.IsEnum) { var v = Enum.GetValues(t); return v.GetValue(v.Length > 1 ? 1 : 0); }
        if (t.IsArray) { var e = t.GetElementType()!; var a = Array.CreateInstance(e, 2); a.SetValue(Fuell(e, tiefe + 1), 0); a.SetValue(Fuell(e, tiefe + 1), 1); return a; }
        if (t.IsInterface && t.IsGenericType) return Fuell(t.GetGenericArguments()[0].MakeArrayType(), tiefe);
        if (t == typeof(JsonObject)) return new JsonObject { ["x"] = _fz };
        if (t == typeof(JsonArray)) return new JsonArray(_fz);
        if (typeof(IList).IsAssignableFrom(t)) { var l = (IList)Activator.CreateInstance(t)!; l.Add(Fuell(t.GetGenericArguments()[0], tiefe + 1)); return l; }
        if (t.FullName!.StartsWith("System.ValueTuple")) return Activator.CreateInstance(t, t.GetGenericArguments().Select(a => Fuell(a, tiefe + 1)).ToArray());
        var c = t.GetConstructors(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic).OrderByDescending(c => c.GetParameters().Length).FirstOrDefault();
        var o = c is null ? Activator.CreateInstance(t)! : c.Invoke(c.GetParameters().Select(p => Fuell(p.ParameterType, tiefe + 1)).ToArray());
        if (tiefe == 0 || c is null || c.GetParameters().Length == 0)
        {
            foreach (var f in t.GetFields(BindingFlags.Instance | BindingFlags.Public)) f.SetValue(o, Fuell(f.FieldType, tiefe + 1));
            foreach (var p in t.GetProperties(BindingFlags.Instance | BindingFlags.Public))
                if (p.CanWrite) p.SetValue(o, Fuell(p.PropertyType, tiefe + 1));
                else if (p.GetValue(o) is IList l && l.Count == 0) l.Add(Fuell(p.PropertyType.GetGenericArguments()[0], tiefe + 1));
        }
        return o;
    }

    public static void Ausgang()
    {
        var t = Art("Fernausgang"); var a = Fuell(t, 0)!;
        var sp = t.GetMethod("Speichern")!; var la = t.GetMethod("Laden")!;
        var j1 = (JsonObject)sp.Invoke(a, null)!; var b = la.Invoke(null, new object[] { JsonNode.Parse(j1.ToJsonString())! })!;
        var j2 = (JsonObject)sp.Invoke(b, null)!;
        Console.WriteLine("JSON gleich: " + (j1.ToJsonString() == j2.ToJsonString()));
        foreach (var f in t.GetFields(BindingFlags.Instance | BindingFlags.Public).Select(f => (f.Name, A: f.GetValue(a), B: f.GetValue(b)))
                 .Concat(t.GetProperties(BindingFlags.Instance | BindingFlags.Public).Select(p => (p.Name, A: p.GetValue(a), B: p.GetValue(b)))))
        {
            string x = System.Text.Json.JsonSerializer.Serialize(f.A, new System.Text.Json.JsonSerializerOptions { IncludeFields = true }), y = System.Text.Json.JsonSerializer.Serialize(f.B, new System.Text.Json.JsonSerializerOptions { IncludeFields = true });
            Console.WriteLine($"Fernausgang.{f.Name}\t{(x == y ? "gleich" : "VERSCHIEDEN")}\t{Kurzer(x)}\t{Kurzer(y)}");
        }
    }
    static string Kurzer(string s) => s.Length > 90 ? s[..90] : s;
}
