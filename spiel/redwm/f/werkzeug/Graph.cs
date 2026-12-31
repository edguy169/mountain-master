using System.Collections;
using System.Globalization;
using System.Reflection;
using System.Text;
using System.Text.Json.Nodes;
using MountainMaster.Kern;

namespace Redwm;

/// <summary>Geht den Objektgraphen eines Kerns durch: Felder, Listen, Nachschlagewerke, Mengen.</summary>
public static class Graph
{
    public static readonly Assembly Kern = typeof(Spielkern).Assembly;
    /// <summary>Fest aus den Dateien geladen oder reine Technik. Ob dort im Spiel doch geschrieben wird, prüft die Schreibstellenliste.</summary>
    public static readonly HashSet<string> Fest = new() { "Datenbestand", "Massiv", "Gelaende", "Bruecke", "Texte", "LadeBericht", "Spielkern+Bereich", "Kopfspeicher", "Dateiserver" };
    private static readonly Dictionary<Type, FieldInfo[]> _felder = new();

    public static FieldInfo[] Felder(Type t)
    {
        if (_felder.TryGetValue(t, out var f)) return f;
        var l = new List<FieldInfo>();
        for (var x = t; x != null && x != typeof(object) && x != typeof(ValueType); x = x.BaseType)
            l.AddRange(x.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly));
        return _felder[t] = l.ToArray();
    }

    public static bool Blatt(Type t) => t.IsPrimitive || t.IsEnum || t == typeof(string) || t == typeof(decimal) || t == typeof(DateTime) || t == typeof(DateOnly) || t == typeof(TimeOnly) || t == typeof(TimeSpan) || t == typeof(Guid);
    public static bool Ueberspringen(object o)
    {
        if (o is Delegate || o is Type || o is MemberInfo || o is Stream || o is System.Threading.Tasks.Task || o is System.Threading.Thread) return true;
        var t = o.GetType();
        if (t.Namespace != null && (t.Namespace.StartsWith("System.IO") || t.Namespace.StartsWith("System.Threading") || t.Namespace.StartsWith("System.Reflection") || t.Namespace.StartsWith("System.Text.RegularExpressions"))) return true;
        return t.Assembly == Kern && Fest.Contains(Name(t));
    }
    public static string Name(Type t)
    {
        string n = t.Name; int i = n.IndexOf('`'); if (i > 0) n = n[..i] + "<" + string.Join(",", t.GetGenericArguments().Select(Name)) + ">";
        return t.IsNested && !t.IsGenericParameter ? Name(t.DeclaringType) + "+" + n : n;
    }
    public static string Feldname(FieldInfo f) { var n = f.Name; if (n.StartsWith("<")) n = n[1..n.IndexOf('>')]; return Name(f.DeclaringType) + "." + n; }

    public static bool IstMenge(Type t) => t.IsGenericType && (t.GetGenericTypeDefinition() == typeof(HashSet<>) || t.GetGenericTypeDefinition() == typeof(SortedSet<>));

    /// <summary>Ein fester Text für einen Wert, unabhängig von der Reihenfolge in Mengen und Nachschlagewerken.</summary>
    public static string Zeichen(object o, int tiefe = 6, HashSet<object> schon = null)
    {
        var sb = new StringBuilder(); Schreibe(sb, o, tiefe, schon ?? new HashSet<object>(ReferenceEqualityComparer.Instance)); return sb.ToString();
    }
    public static int Grenze = 20000;
    private static void Schreibe(StringBuilder sb, object o, int tiefe, HashSet<object> schon)
    {
        if (sb.Length > Grenze) return;
        if (o is null) { sb.Append("null"); return; }
        var t = o.GetType();
        if (o is double d) { sb.Append(d.ToString("G12", CultureInfo.InvariantCulture)); return; }
        if (o is float fl) { sb.Append(fl.ToString("G7", CultureInfo.InvariantCulture)); return; }
        if (o is DateTime dt) { sb.Append(dt.ToString("O")); return; }
        if (Blatt(t)) { sb.Append(Convert.ToString(o, CultureInfo.InvariantCulture)); return; }
        if (o is JsonNode j) { sb.Append(j.ToJsonString()); return; }
        if (Ueberspringen(o)) { sb.Append('~'); return; }
        if (tiefe <= 0) { sb.Append('…'); return; }
        bool verweis = !t.IsValueType; if (verweis && !schon.Add(o)) { sb.Append('^'); return; }
        if (o is IDictionary dic)
        {
            var teile = new List<string>(); int anzahl = dic.Count, nr = 0; foreach (DictionaryEntry e in dic) { int q = nr++; if (anzahl > 120 && q >= 60 && q < anzahl - 60) continue; teile.Add(Zeichen(e.Key, tiefe - 1, schon) + ":" + Zeichen(e.Value, tiefe - 1, schon)); }
            teile.Sort(StringComparer.Ordinal); if (anzahl > 120) sb.Append('#').Append(anzahl); sb.Append('{').Append(string.Join(",", teile)).Append('}');
        }
        else if (o is IEnumerable en)
        {
            var teile = new List<string>(); var alle = en as ICollection; int anzahl = alle?.Count ?? -1, nr = 0; foreach (var e in en) { int q = nr++; if (anzahl > 120 && q >= 60 && q < anzahl - 60) continue; if (anzahl < 0 && q > 2000) break; teile.Add(Zeichen(e, tiefe - 1, schon)); } if (anzahl > 120) sb.Append('#').Append(anzahl);
            if (IstMenge(t)) teile.Sort(StringComparer.Ordinal); sb.Append('[').Append(string.Join(",", teile)).Append(']');
        }
        else
        {
            sb.Append('('); foreach (var f in Felder(t)) { Schreibe(sb, f.GetValue(o), tiefe - 1, schon); sb.Append(';'); } sb.Append(')');
        }
        if (verweis) schon.Remove(o);
    }

    // ---- Vergleich zweier Kerne --------------------------------------------------------------------------------

    public sealed class Unterschied { public string Feld; public string Pfad; public string Vorher; public string Nachher; }

    private sealed class Weg { public Weg Eltern; public object Stueck; public override string ToString() { var l = new List<string>(); for (var x = this; x != null; x = x.Eltern) l.Add(x.Stueck is FieldInfo f ? "." + Feldname(f).Split('.').Last() : x.Stueck is int i ? "[" + i + "]" : (string)x.Stueck); l.Reverse(); return Kurz(string.Concat(l), 300); } }
    private static readonly Dictionary<FieldInfo, string> _namen = new();
    private static string Name(FieldInfo f) { if (!_namen.TryGetValue(f, out var n)) _namen[f] = n = Feldname(f); return n; }
    private static readonly Dictionary<Type, bool> _nurWerte = new();
    /// <summary>Strukturen ohne Verweise: die darf man direkt vergleichen.</summary>
    public static bool NurWerte(Type t) { if (Blatt(t)) return true; if (!t.IsValueType) return false; if (_nurWerte.TryGetValue(t, out var r)) return r; _nurWerte[t] = false; return _nurWerte[t] = Felder(t).All(f => NurWerte(f.FieldType)); }

    public static List<Unterschied> Vergleiche(object a, object b)
    {
        var aus = new List<Unterschied>(); var ab = new Dictionary<object, object>(ReferenceEqualityComparer.Instance); var ba = new Dictionary<object, object>(ReferenceEqualityComparer.Instance);
        var jeFeld = new Dictionary<string, int>(); var stapel = new Stack<(object a, object b, Weg pfad, string feld)>(); stapel.Push((a, b, new Weg { Stueck = "kern" }, "Spielkern"));
        int n = 0;
        while (stapel.Count > 0 && ++n < 20_000_000)
        {
            var (x, y, pfad, feld) = stapel.Pop();
            void Melde(Func<string> v, Func<string> w, string f2 = null) { var f3 = f2 ?? feld; int z = jeFeld.GetValueOrDefault(f3) + 1; jeFeld[f3] = z; if (z <= 2) aus.Add(new Unterschied { Feld = f3, Pfad = pfad.ToString(), Vorher = Kurz(v()), Nachher = Kurz(w()) }); }
            if (x is null && y is null) continue;
            if (x is null || y is null) { Melde(() => Zeichen(x, 3), () => Zeichen(y, 3)); continue; }
            var t = x.GetType();
            if (t != y.GetType() && !(x is IList && y is IList)) { Melde(() => t.Name, () => y.GetType().Name); continue; }
            if (NurWerte(t)) { if (!x.Equals(y)) Melde(() => Zeichen(x), () => Zeichen(y)); continue; }
            if (x is JsonNode) { var v = Zeichen(x); var w = Zeichen(y); if (v != w) Melde(() => v, () => w); continue; }
            if (Ueberspringen(x)) continue;
            if (!t.IsValueType)
            {
                if (ab.TryGetValue(x, out var y0)) { if (!ReferenceEquals(y0, y) && Veraenderlich(t)) Melde(() => "derselbe wie an anderer Stelle", () => "nach dem Laden eine zweite Kopie", feld + " [Verweis getrennt]"); continue; }
                if (ba.TryGetValue(y, out var x0)) { if (!ReferenceEquals(x0, x) && Veraenderlich(t)) Melde(() => "zwei verschiedene", () => "nach dem Laden dasselbe", feld + " [Verweise zusammengelegt]"); continue; }
                ab[x] = y; ba[y] = x;
            }
            if (x is IDictionary dx)
            {
                var dy = (IDictionary)y; var ky = new Dictionary<string, object>(); foreach (var k in dy.Keys) ky[Zeichen(k, 2)] = k;
                var kx = new HashSet<string>();
                foreach (var k in dx.Keys) { var s = Zeichen(k, 2); kx.Add(s); if (!ky.TryGetValue(s, out var k2)) Melde(() => "Eintrag " + s + " = " + Zeichen(dx[k], 2), () => "fehlt"); else stapel.Push((dx[k], dy[k2], new Weg { Eltern = pfad, Stueck = "[" + Kurz(s, 40) + "]" }, feld)); }
                foreach (var s in ky.Keys) if (!kx.Contains(s)) Melde(() => "fehlt", () => "Eintrag " + s + " = " + Zeichen(dy[ky[s]], 2));
            }
            else if (x is IEnumerable ex)
            {
                var et = t.IsArray ? t.GetElementType() : t.IsGenericType ? t.GetGenericArguments()[0] : null;
                if (IstMenge(t)) { var sx = ((IEnumerable)x).Cast<object>().Select(e => Zeichen(e)).OrderBy(s => s, StringComparer.Ordinal).ToList(); var sy = ((IEnumerable)y).Cast<object>().Select(e => Zeichen(e)).OrderBy(s => s, StringComparer.Ordinal).ToList(); if (!sx.SequenceEqual(sy)) Melde(() => $"{sx.Count}: {string.Join(",", sx.Except(sy).Take(5))}", () => $"{sy.Count}: {string.Join(",", sy.Except(sx).Take(5))}"); continue; }
                var lx = x as IList ?? ex.Cast<object>().ToList(); var ly = y as IList ?? ((IEnumerable)y).Cast<object>().ToList();
                if (x is Array { Rank: > 1 }) { lx = ((IEnumerable)x).Cast<object>().ToList(); ly = ((IEnumerable)y).Cast<object>().ToList(); }
                if (lx.Count != ly.Count) { Melde(() => $"{lx.Count} Einträge {Zeichen(x, 2)}", () => $"{ly.Count} Einträge {Zeichen(y, 2)}"); continue; }
                if (et != null && NurWerte(et)) { for (int i = 0; i < lx.Count; i++) if (!Equals(lx[i], ly[i])) { int j = i; Melde(() => $"[{j}]={Zeichen(lx[j])}", () => $"[{j}]={Zeichen(ly[j])}"); break; } continue; }
                for (int i = lx.Count - 1; i >= 0; i--) stapel.Push((lx[i], ly[i], new Weg { Eltern = pfad, Stueck = i }, feld));
            }
            else { var fs = Felder(t); for (int i = fs.Length - 1; i >= 0; i--) stapel.Push((fs[i].GetValue(x), fs[i].GetValue(y), new Weg { Eltern = pfad, Stueck = fs[i] }, Name(fs[i]))); }
        }
        if (stapel.Count > 0) aus.Add(new Unterschied { Feld = "WERKZEUG.abgebrochen", Pfad = "", Vorher = "", Nachher = "" });
        return aus;
    }
    public static bool Veraenderlich(Type t) => t.IsArray || typeof(IEnumerable).IsAssignableFrom(t) || Felder(t).Any(f => !f.IsInitOnly);
    public static string Kurz(string s, int n = 220) => s is null ? "null" : s.Length <= n ? s : s[..n] + "…";
}
