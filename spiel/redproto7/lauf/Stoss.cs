using System.Collections;
using System.Reflection;
using System.Text.RegularExpressions;
using MountainMaster.Kern;

namespace Red5F;

/// <summary>Stößt den Zustand während des Spielens auf die Grenzen aus den Vergleichen: eins darunter, genau darauf, eins darüber, null, eins, nur noch einer.</summary>
public static class Stoss
{
    public static void Lauf(string nurArt, int ab, int sekunden, string vergleiche)
    {
        var grenzen = new Dictionary<string, HashSet<double>>(); var stunden = new HashSet<int> { 0, 6, 12, 18, 23 };
        var rx = new Regex(@"\b(\w+)\s*(<=|>=|==|!=|<|>)\s*(\d*\.?\d+)(?![\w.])");
        foreach (var z in File.ReadLines(vergleiche))
            foreach (Match m in rx.Matches(z.Split('\t')[3]))
            {
                double c = double.Parse(m.Groups[3].Value, System.Globalization.CultureInfo.InvariantCulture); var n = m.Groups[1].Value;
                if (n == "Hour") stunden.Add((int)c % 24); else { if (!grenzen.TryGetValue(n, out var s)) grenzen[n] = s = new(); s.Add(c); }
            }
        var uhr = System.Diagnostics.Stopwatch.StartNew(); var ziele = new List<string>(); using (var k0 = Laeufe.Neu(1)) ziele = k0.Abenteuerliste.Select(x => x.Ziel).ToList();
        int stoesse = 0, spiele = 0, abbrueche = 0; var wo0 = new Dictionary<string, int>();
        for (int i = ab; uhr.Elapsed.TotalSeconds < sekunden; i++)
        {
            var r = new Random(i * 31 + 5); spiele++;
            void Halt(Spielkern k, string wo)
            {
                if (uhr.Elapsed.TotalSeconds > sekunden) throw new OperationCanceledException();
                if (r.Next(5) != 0) return;
                var felder = new List<(object o, FieldInfo f)>(); var schon = new HashSet<object>(ReferenceEqualityComparer.Instance); var schlange = new Queue<object>(); schlange.Enqueue(k);
                while (schlange.Count > 0 && schon.Count < 60000)
                {
                    var o = schlange.Dequeue(); if (o is null || Graph.Blatt(o.GetType()) || o is System.Text.Json.Nodes.JsonNode || Graph.Ueberspringen(o)) continue;
                    if (!o.GetType().IsValueType && !schon.Add(o)) continue;
                    if (o is IDictionary d) { foreach (var v in d.Values) schlange.Enqueue(v); continue; }
                    if (o is IEnumerable en) { if (o is ICollection c && c.Count > 300) continue; foreach (var v in en) schlange.Enqueue(v); continue; }
                    foreach (var f in Graph.Felder(o.GetType()))
                    {
                        var v = f.GetValue(o);
                        if (f.DeclaringType.Assembly == Graph.Kern && !o.GetType().IsValueType)
                        {
                            var n = Graph.Feldname(f).Split('.').Last().TrimStart('_');
                            if (v is DateTime || grenzen.ContainsKey(n) || grenzen.ContainsKey(char.ToUpper(n[0]) + n[1..])) felder.Add((o, f));
                            else if (v is double or int && r.Next(8) == 0) felder.Add((o, f));
                            else if (v is IList { IsFixedSize: false, Count: > 1 } && r.Next(20) == 0) felder.Add((o, f));
                        }
                        schlange.Enqueue(v);
                    }
                }
                for (int q = 0; q < 2 && felder.Count > 0; q++)
                {
                    var (o, f) = felder[r.Next(felder.Count)]; var v = f.GetValue(o); var n = Graph.Feldname(f).Split('.').Last().TrimStart('_');
                    if (!grenzen.TryGetValue(n, out var g)) grenzen.TryGetValue(char.ToUpper(n[0]) + n[1..], out g);
                    double c = g is null || r.Next(4) == 0 ? r.Next(2) : g.ElementAt(r.Next(g.Count)); int neben = r.Next(3) - 1;
                    try
                    {
                        if (v is double) f.SetValue(o, Math.Max(0, c + neben * .001));
                        else if (v is int) f.SetValue(o, Math.Max(0, (int)c + neben));
                        else if (v is DateTime t && t.Year > 1900) f.SetValue(o, t.Date.AddHours(stunden.ElementAt(r.Next(stunden.Count))).AddMinutes(neben));
                        else if (v is IList { IsFixedSize: false } l) { while (l.Count > 1) l.RemoveAt(l.Count - 1); }
                        else continue;
                        stoesse++;
                    }
                    catch (Exception) { }
                }
            }
            try
            {
                switch (nurArt)
                {
                    case "knopf": Laeufe.Knoepfe(i, i % 4 == 3 ? null : i % 3, Halt); break;
                    case "abenteuer": Laeufe.Abenteuer(i, ziele[i % ziele.Count], Halt); break;
                    case "expedition": Laeufe.Expedition(i, Halt); break;
                    case "szenen": Laeufe.Szenen(i, Halt); break;
                    case "kindheit": Kindheit.Lauf(i, Halt); break;
                }
            }
            catch (OperationCanceledException) { }
            catch (Exception ex)
            {
                abbrueche++; var ort = (ex.StackTrace ?? "").Split('\n').FirstOrDefault(z => z.Contains("MountainMaster.Kern"))?.Trim() ?? "Werkzeug"; var s = ex.GetType().Name + " " + ort;
                if (wo0.TryAdd(s, i)) Console.WriteLine($"Spiel {i}: {s} :: {Graph.Kurz(ex.Message, 150)}");
            }
            if (i % 10 == 0) Console.WriteLine($"Spiel {i}, {stoesse} Stöße, {abbrueche} Abbrüche, {uhr.Elapsed.TotalSeconds:0} s");
        }
        Console.WriteLine($"Ende: {spiele} Spiele, {stoesse} Stöße, {abbrueche} Abbrüche");
    }
}
