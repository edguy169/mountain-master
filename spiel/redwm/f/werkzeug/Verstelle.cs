using System.Collections;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Nodes;
using MountainMaster.Kern;

namespace Redwm;

/// <summary>Liste 1, Teil b: jedes erreichbare veränderliche Feld auf einen ungewöhnlichen Wert setzen, speichern, laden, vergleichen.</summary>
public static class Verstelle
{
    internal sealed class Knoten { public object Ding; public Knoten Eltern; public Func<object, object> Schritt; public string Pfad; }
    internal sealed class Ergebnis
    {
        public int Versuche, Erhalten, Fehlt, Anders, AltWert, LadenScheitert, SpeichernScheitert, WegWeg, NichtVerstellbar; public string Beispiel = "", Wo = "", Fehlertext = "";
        public HashSet<string> Arten = new();
    }

    public static bool laut = Environment.GetEnvironmentVariable("LAUT") != null;
    private static bool Struktur(Type t) => t.IsValueType && !t.IsPrimitive && !t.IsEnum && t != typeof(decimal) && t != typeof(DateTime) && t != typeof(DateOnly) && t != typeof(TimeOnly) && t != typeof(TimeSpan) && t != typeof(Guid) && Nullable.GetUnderlyingType(t) is null;

    /// <summary>Liefert mögliche ungewöhnliche Werte, der erste zuerst.</summary>
    internal static IEnumerable<object> Andere(Type t, object v, int tiefe = 0)
    {
        var u = Nullable.GetUnderlyingType(t);
        if (u != null) { if (v is null) { foreach (var x in Andere(u, Activator.CreateInstance(u), tiefe)) yield return x; } else { foreach (var x in Andere(u, v, tiefe)) yield return x; yield return null; } yield break; }
        if (t == typeof(bool)) { yield return !(bool)(v ?? false); yield break; }
        if (t == typeof(int)) { int a = (int)v; yield return a + 7; yield return a + 1; yield return a > 0 ? a - 1 : 3; yield break; }
        if (t == typeof(long)) { long a = (long)v; yield return a + 7; yield return a + 1; yield break; }
        if (t == typeof(uint)) { uint a = (uint)v; yield return a + 7; yield break; }
        if (t == typeof(short)) { short a = (short)v; yield return (short)(a + 1); yield break; }
        if (t == typeof(byte)) { byte a = (byte)v; yield return (byte)(a == 0 ? 1 : a - 1); yield return (byte)(a + 1); yield break; }
        if (t == typeof(sbyte)) { sbyte a = (sbyte)v; yield return (sbyte)(a + 1); yield break; }
        if (t == typeof(double)) { double a = (double)v; yield return double.IsFinite(a) ? a * 1.37 + 0.123 : 1.5; yield return double.IsFinite(a) ? a + 1 : 0.0; yield break; }
        if (t == typeof(float)) { float a = (float)v; yield return float.IsFinite(a) ? a * 1.37f + 0.125f : 1.5f; yield break; }
        if (t == typeof(string)) { if (v is string s && s.Length > 0) { yield return s + "_x"; yield return ""; } else yield return "x"; yield break; }
        if (t.IsEnum) { var alle = Enum.GetValues(t); foreach (var x in alle) if (!Equals(x, v)) yield return x; yield break; }
        if (t == typeof(DateOnly)) { var a = (DateOnly)v; yield return a == default ? new DateOnly(1975, 5, 5) : a.AddDays(3); yield break; }
        if (t == typeof(DateTime)) { var a = (DateTime)v; yield return a == default ? new DateTime(1975, 5, 5, 13, 17, 0) : a.AddHours(3.5); yield break; }
        if (t == typeof(TimeSpan)) { yield return ((TimeSpan)v).Add(TimeSpan.FromHours(1.5)); yield break; }
        if (Struktur(t) && v != null && tiefe < 3)
        {
            foreach (var f in Graph.Felder(t)) foreach (var x in Andere(f.FieldType, f.GetValue(v), tiefe + 1).Take(1)) { var kopie = Kopie(v); f.SetValue(kopie, x); yield return kopie; }
            yield break;
        }
        if (v is Array ar && ar.Rank == 1)
        {
            var et = t.IsArray ? t.GetElementType() : v.GetType().GetElementType();
            if (ar.Length > 0) { var k = (Array)ar.Clone(); var alt = k.GetValue(ar.Length - 1); var neu = Andere(et, alt, tiefe + 1).FirstOrDefault(); if (neu != null) { k.SetValue(neu, ar.Length - 1); yield return k; } }
            var laenger = Array.CreateInstance(v.GetType().GetElementType(), ar.Length + 1); Array.Copy(ar, laenger, ar.Length); var wert = ar.Length > 0 ? ar.GetValue(0) : Neuwert(v.GetType().GetElementType()); if (wert != null) { laenger.SetValue(wert, ar.Length); yield return laenger; }
        }
    }
    internal static object Neuwert(Type t) => Erzeuge(t, 0);
    /// <summary>Ein Wert von Hand für jede Art, damit auch leere Behälter geprüft werden.</summary>
    internal static object Erzeuge(Type t, int tiefe)
    {
        if (t == typeof(int)) return 7; if (t == typeof(long)) return 7L; if (t == typeof(double)) return 7.5; if (t == typeof(float)) return 7.5f; if (t == typeof(byte)) return (byte)1; if (t == typeof(short)) return (short)3; if (t == typeof(uint)) return 7u;
        if (t == typeof(string)) return "x"; if (t == typeof(bool)) return true; if (t == typeof(DateOnly)) return new DateOnly(1975, 5, 5); if (t == typeof(DateTime)) return new DateTime(1975, 5, 5);
        if (t.IsEnum) return Enum.GetValues(t).GetValue(Enum.GetValues(t).Length - 1);
        var u = Nullable.GetUnderlyingType(t); if (u != null) return Erzeuge(u, tiefe);
        if (tiefe > 3) return null;
        if (t.IsArray) { var et = t.GetElementType(); var a = Array.CreateInstance(et, 1); var w = Erzeuge(et, tiefe + 1); if (w != null) a.SetValue(w, 0); return a; }
        if (t.IsInterface && t.IsGenericType) { var l = typeof(List<>).MakeGenericType(t.GetGenericArguments()[0]); if (t.IsAssignableFrom(l)) return Erzeuge(l, tiefe); return null; }
        if (t.IsAbstract || t.IsInterface) return null;
        if (typeof(IEnumerable).IsAssignableFrom(t)) { try { var c = Activator.CreateInstance(t); if (c is IList li && t.IsGenericType) { var w = Erzeuge(t.GetGenericArguments()[0], tiefe + 1); if (w != null) li.Add(w); } return c; } catch { return null; } }
        try
        {
            var o = System.Runtime.CompilerServices.RuntimeHelpers.GetUninitializedObject(t);
            foreach (var f in Graph.Felder(t)) { var w = Erzeuge(f.FieldType, tiefe + 1); if (w != null) f.SetValue(o, w); }
            return o;
        }
        catch { return null; }
    }
    private static object Kopie(object v) => typeof(object).GetMethod("MemberwiseClone", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(v, null);

    /// <summary>Verstellt den Inhalt eines Behälters an Ort und Stelle und gibt den Rückweg.</summary>
    internal static IEnumerable<Func<Action>> Inhalt(object c)
    {
        if (c is null) yield break;
        var t = c.GetType();
        if (c is IDictionary d && !d.IsReadOnly)
        {
            if (d.Count > 0)
            {
                var k = d.Keys.Cast<object>().Last(); var alt = d[k]; var vt = t.IsGenericType ? t.GetGenericArguments().Last() : alt?.GetType();
                if (vt != null && (Graph.Blatt(vt) || Struktur(vt) || Nullable.GetUnderlyingType(vt) != null)) { var neu = Andere(vt, alt).FirstOrDefault(); yield return () => { d[k] = neu; return () => d[k] = alt; }; }
                yield return () => { d.Remove(k); return () => d[k] = alt; };
            }
            else if (t.IsGenericType)
            {
                var a = t.GetGenericArguments(); var k = Neuwert(a[0]); var w = a.Length > 1 ? Neuwert(a[1]) : null; if (k != null && w != null) yield return () => { d[k] = w; return () => d.Remove(k); };
            }
            yield break;
        }
        if (c is IList l && !l.IsReadOnly && !l.IsFixedSize)
        {
            var et = t.IsGenericType ? t.GetGenericArguments()[0] : null;
            if (l.Count > 0)
            {
                var alt = l[l.Count - 1];
                if (et != null && (Graph.Blatt(et) || Struktur(et))) { var neu = Andere(et, alt).FirstOrDefault(); if (neu != null) yield return () => { l[l.Count - 1] = neu; return () => l[l.Count - 1] = alt; }; }
                yield return () => { l.RemoveAt(l.Count - 1); return () => l.Add(alt); };
            }
            else if (et != null && Neuwert(et) is { } w) yield return () => { l.Add(w); return () => l.RemoveAt(l.Count - 1); };
            yield break;
        }
        if (Graph.IstMenge(t))
        {
            var et = t.GetGenericArguments()[0]; var add = t.GetMethod("Add"); var rem = t.GetMethod("Remove", new[] { et });
            var alle = ((IEnumerable)c).Cast<object>().ToList();
            var neu = et == typeof(int) ? 9999991 : Neuwert(et);
            if (neu != null && !alle.Contains(neu)) yield return () => { add.Invoke(c, new[] { neu }); return () => rem.Invoke(c, new[] { neu }); };
            if (alle.Count > 0) yield return () => { rem.Invoke(c, new[] { alle[0] }); return () => add.Invoke(c, new[] { alle[0] }); };
        }
    }

}
