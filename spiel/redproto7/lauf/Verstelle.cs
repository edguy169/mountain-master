using System.Collections;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Nodes;
using MountainMaster.Kern;

namespace Red5F;

/// <summary>Liste 1, Teil b: jedes erreichbare veränderliche Feld auf einen ungewöhnlichen Wert setzen, speichern, laden, vergleichen.</summary>
public static class Verstelle
{
    private sealed class Knoten { public object Ding; public Knoten Eltern; public Func<object, object> Schritt; public string Pfad; }
    private sealed class Ergebnis
    {
        public int Versuche, Erhalten, Fehlt, Anders, AltWert, LadenScheitert, SpeichernScheitert, WegWeg, NichtVerstellbar; public string Beispiel = "", Wo = "", Fehlertext = "";
        public HashSet<string> Arten = new();
    }

    public static bool laut = Environment.GetEnvironmentVariable("LAUT") != null;
    private static bool Struktur(Type t) => t.IsValueType && !t.IsPrimitive && !t.IsEnum && t != typeof(decimal) && t != typeof(DateTime) && t != typeof(DateOnly) && t != typeof(TimeOnly) && t != typeof(TimeSpan) && t != typeof(Guid) && Nullable.GetUnderlyingType(t) is null;

    /// <summary>Liefert mögliche ungewöhnliche Werte, der erste zuerst.</summary>
    private static IEnumerable<object> Andere(Type t, object v, int tiefe = 0)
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
        if (t == typeof(DateOnly)) { var a = (DateOnly)v; yield return a == default || a.Year > 9000 ? new DateOnly(1975, 5, 5) : a.AddDays(3); yield break; }
        if (t == typeof(DateTime)) { var a = (DateTime)v; yield return a == default || a.Year > 9000 ? new DateTime(1975, 5, 5, 13, 17, 0) : a.AddHours(3.5); yield break; }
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
    private static object Neuwert(Type t) => t == typeof(int) ? 7 : t == typeof(double) ? 7.5 : t == typeof(string) ? "x" : t == typeof(bool) ? true : t.IsEnum ? Enum.GetValues(t).GetValue(Enum.GetValues(t).Length - 1) : null;
    private static object Kopie(object v) => typeof(object).GetMethod("MemberwiseClone", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(v, null);

    /// <summary>Verstellt den Inhalt eines Behälters an Ort und Stelle und gibt den Rückweg.</summary>
    private static IEnumerable<Func<Action>> Inhalt(object c)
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

    public static void Lauf(string datei, int sekunden, string nurArt, int ab, int jeder, int je)
    {
        var erg = new SortedDictionary<string, Ergebnis>(StringComparer.Ordinal); var gesehen = new SortedDictionary<string, string>(StringComparer.Ordinal);
        var uhr = System.Diagnostics.Stopwatch.StartNew(); var ziel = Laeufe.Neu(2); int punkte = 0, spiele = 0;
        var ziele = new List<string>(); using (var k0 = Laeufe.Neu(1)) ziele = k0.Abenteuerliste.Select(x => x.Ziel).ToList();
        Graph.Grenze = 4000;
        string Stand(Spielkern k) => JsonSerializer.Serialize(k.Speicherstand());
        var arten = nurArt.Split(',');  int letzteHalte = 0;
        var nur = File.Exists("/tmp/felder.tsv") ? File.ReadLines("/tmp/felder.tsv").Select(z => z.Split('\t')[0]).Where(z => z != "Wertregeln._nachId").ToHashSet() : null;
        for (int i = ab; uhr.Elapsed.TotalSeconds < sekunden && i < ab + 1000; i++, Console.WriteLine($"Spiel {i - 1}: {punkte} Punkte gesamt, letzte Halte {letzteHalte}, {uhr.Elapsed.TotalSeconds:0} s"))
        {
            string art = arten[(i - ab) % arten.Length]; int n = 0; spiele++; letzteHalte = 0;
            void Halt(Spielkern k, string wo)
            {
                if (uhr.Elapsed.TotalSeconds > sekunden) throw new OperationCanceledException();
                letzteHalte++; if (n++ % jeder != 0 && !wo.EndsWith(":ende") && !wo.EndsWith(":danach") && !wo.EndsWith("frage") && !wo.EndsWith(":not")) return;
                punkte++; var t0 = uhr.Elapsed;
                // alle erreichbaren Objekte mit Weg dorthin
                var schon = new HashSet<object>(ReferenceEqualityComparer.Instance); var schlange = new Queue<Knoten>(); schlange.Enqueue(new Knoten { Ding = k, Pfad = "kern" }); var zuTun = new List<(Knoten k, FieldInfo f, string name)>(); var jeTyp = new Dictionary<string, int>();
                while (schlange.Count > 0 && schon.Count < 400000)
                {
                    var x = schlange.Dequeue(); var o = x.Ding; if (o is null || Graph.Blatt(o.GetType()) || o is JsonNode || Graph.Ueberspringen(o)) continue;
                    if (!o.GetType().IsValueType && !schon.Add(o)) continue;
                    if (o is IDictionary d) { int z = 0; foreach (var key in d.Keys) { if (++z > 40) break; var s = Graph.Zeichen(key, 2); var kk = key; schlange.Enqueue(new Knoten { Ding = d[key], Eltern = x, Pfad = x.Pfad + "[]", Schritt = p => { var pd = (IDictionary)p; foreach (var q in pd.Keys) if (Graph.Zeichen(q, 2) == s) return pd[q]; return null; } }); if (!Graph.Blatt(key.GetType())) schlange.Enqueue(new Knoten { Ding = key, Pfad = x.Pfad + "[key]" }); } continue; }
                    if (o is IEnumerable en) { if (o is IList l && !(o is Array { Rank: > 1 })) { int m = Math.Min(l.Count, 60); for (int q = 0; q < m; q++) { int idx = q < 30 ? q : l.Count - (m - q); schlange.Enqueue(new Knoten { Ding = l[idx], Eltern = x, Pfad = x.Pfad + "[" + idx + "]", Schritt = p => p is IList pl && idx < pl.Count ? pl[idx] : null }); } } else foreach (var e in en.Cast<object>().Take(20)) schlange.Enqueue(new Knoten { Ding = e, Pfad = x.Pfad + "{}" }); continue; }
                    bool wert = o.GetType().IsValueType;
                    foreach (var f in Graph.Felder(o.GetType()))
                    {
                        var v = f.GetValue(o); var name = Graph.Feldname(f);
                        if (f.DeclaringType.Assembly == Graph.Kern && !wert && (nur is null || nur.Contains(name)))
                        {
                            if (!gesehen.ContainsKey(name)) gesehen[name] = x.Pfad + " (" + art + " " + i + ")";
                            erg.TryGetValue(name, out var e0);
                            if ((e0?.Versuche ?? 0) < je && jeTyp.GetValueOrDefault(name) < 1 && (e0 is null || !e0.Arten.Contains(art + wo) ) && x.Schritt_ok()) { jeTyp[name] = 1; zuTun.Add((x, f, name)); }
                        }
                        var ft = f.FieldType; var kind = f;
                        schlange.Enqueue(new Knoten { Ding = v, Eltern = x, Pfad = x.Pfad + "." + name.Split('.').Last(), Schritt = p => p is null ? null : kind.DeclaringType.IsInstanceOfType(p) ? kind.GetValue(p) : null });
                    }
                }
                if (laut) Console.WriteLine($"  Punkt {punkte} {wo}: {schon.Count} Objekte, {zuTun.Count} Felder, Gang {(uhr.Elapsed - t0).TotalSeconds:0.0} s, bei {uhr.Elapsed.TotalSeconds:0} s");
                if (zuTun.Count == 0) return;
                string j0 = Stand(k); string j00 = Stand(k); bool fest = j0 == j00;
                foreach (var (kn, f, name) in zuTun)
                {
                    if (uhr.Elapsed.TotalSeconds > sekunden) break;
                    if (!erg.TryGetValue(name, out var e)) erg[name] = e = new Ergebnis();
                    if (e.Versuche >= je) continue; e.Arten.Add(art + wo);
                    var o = kn.Ding; var alt = f.GetValue(o); var tm = uhr.Elapsed.TotalSeconds; if (laut) File.WriteAllText(datei + ".jetzt", name + " " + kn.Pfad);
                    var wege = new List<Func<Action>>();
                    bool behaelter = alt != null && !(alt is Array) && (alt is IDictionary || alt is IList || Graph.IstMenge(alt.GetType()));
                    if (behaelter) wege.AddRange(Inhalt(alt));
                    else
                    {
                        foreach (var neu in Andere(f.FieldType, alt).Take(4)) { var nn = neu; wege.Add(() => { f.SetValue(o, nn); return () => f.SetValue(o, alt); }); }
                        if (wege.Count == 0 && alt != null && !f.FieldType.IsValueType) wege.Add(() => { f.SetValue(o, null); return () => f.SetValue(o, alt); });
                    }
                    if (wege.Count == 0) { e.NichtVerstellbar++; continue; }
                    bool gezaehlt = false; string letzter = "";
                    foreach (var weg in wege.Take(3))
                    {
                        Action zurueck = null;
                        try
                        {
                            string s0 = Graph.Zeichen(f.GetValue(o), 5); zurueck = weg(); string s1 = Graph.Zeichen(f.GetValue(o), 5); if (s0 == s1) continue;
                            string j1; try { j1 = Stand(k); } catch (Exception ex) { letzter = "Speichern: " + ex.GetType().Name + " " + Graph.Kurz(ex.Message, 200); continue; }
                            if (fest && j1 == j0) { e.Versuche++; e.Fehlt++; gezaehlt = true; if (e.Beispiel == "") { e.Beispiel = $"{kn.Pfad}: auf {Graph.Kurz(s1, 100)} gesetzt, im Speicherstand steht dasselbe wie vorher"; e.Wo = $"{art} {i} {wo}"; } break; }
                            try { ziel.Uebernehme(JsonSerializer.Deserialize<Spielstand>(j1)); }
                            catch (Exception ex) { letzter = "Laden: " + Graph.Kurz((ex.InnerException ?? ex).Message, 200); continue; }
                            // gleichen Weg im geladenen Kern gehen
                            var kette = new List<Knoten>(); for (var q = kn; q.Eltern != null; q = q.Eltern) kette.Add(q); kette.Reverse(); object p = ziel; foreach (var q in kette) { if (p is null) break; try { p = q.Schritt(p); } catch { p = null; } }
                            e.Versuche++; gezaehlt = true;
                            if (p is null || !f.DeclaringType.IsInstanceOfType(p)) { e.WegWeg++; if (e.Beispiel == "") { e.Beispiel = $"{kn.Pfad}: Objekt nach dem Laden nicht wiedergefunden"; e.Wo = $"{art} {i} {wo}"; } break; }
                            string s2 = Graph.Zeichen(f.GetValue(p), 5);
                            if (s2 == s1) e.Erhalten++; else { if (s2 == s0) e.AltWert++; else e.Anders++; if (e.Beispiel == "") { e.Beispiel = $"{kn.Pfad}: gesetzt {Graph.Kurz(s1, 100)}, nach Laden {Graph.Kurz(s2, 100)}, vorher {Graph.Kurz(s0, 60)}"; e.Wo = $"{art} {i} {wo}"; } }
                            break;
                        }
                        catch (Exception ex) { letzter = "Werkzeug: " + ex.GetType().Name + " " + Graph.Kurz(ex.Message, 200); }
                        finally { try { zurueck?.Invoke(); } catch { } }
                    }
                    if (laut && uhr.Elapsed.TotalSeconds - tm > 1.5) Console.WriteLine($"    langsam {uhr.Elapsed.TotalSeconds - tm:0.0} s {name} {letzter}");
                    if (!gezaehlt && letzter != "") { if (letzter.StartsWith("Laden")) e.LadenScheitert++; else e.SpeichernScheitert++; e.Fehlertext = letzter; e.Versuche++; }
                }
            }
            try
            {
                switch (art)
                {
                    case "knopf": Laeufe.Knoepfe(i, i % 4 == 3 ? null : i % 3, Halt); break;
                    case "abenteuer": Laeufe.Abenteuer(i, ziele[i % ziele.Count], Halt); break;
                    case "expedition": Laeufe.Expedition(i, Halt); break;
                    case "szenen": Laeufe.Szenen(i, Halt); break;
                    case "kindheit": Kindheit.Lauf(i, Halt); break;
                    case "marsch": Laeufe.Anmarsch(i, Halt); break;
                }
            }
            catch (OperationCanceledException) { }
            catch (Exception ex) { Console.WriteLine($"Spiel {art} {i} abgebrochen: {ex.GetType().Name}: {Graph.Kurz(ex.Message, 300)} {string.Join(" < ", new System.Diagnostics.StackTrace(ex, true).GetFrames().Take(10).Select(f => f.GetMethod()?.DeclaringType?.Name + "." + f.GetMethod()?.Name + ":" + f.GetFileLineNumber()))}"); }
            Schreibe();
        }
        void Schreibe()
        {
            using var w = new StreamWriter(datei);
            w.WriteLine($"# {nurArt} ab {ab}: {spiele} Spiele, {punkte} Haltepunkte, {uhr.Elapsed.TotalSeconds:0} s");
            foreach (var (name, pfad) in gesehen)
            {
                erg.TryGetValue(name, out var e); e ??= new Ergebnis();
                w.WriteLine(string.Join("\t", name, e.Versuche, e.Erhalten, e.Fehlt, e.AltWert, e.Anders, e.WegWeg, e.LadenScheitert, e.SpeichernScheitert, e.NichtVerstellbar, e.Wo, e.Beispiel.Replace('\n', ' ').Replace('\t', ' '), e.Fehlertext.Replace('\n', ' ').Replace('\t', ' '), pfad));
            }
        }
        Schreibe();
    }
}

internal static class KnotenHilfe { public static bool Schritt_ok(this object _) => true; }
