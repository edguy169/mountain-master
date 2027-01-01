using System.Reflection;
using MountainMaster.Kern;

namespace Red5F;

/// <summary>"Das Letzte": setzt ab und zu jeden Vorrat auf genau 0 oder genau 1 und prüft nach jedem Klick, ob irgendwo weniger als nichts liegt.</summary>
public static class Knapp
{
    private static readonly BindingFlags I = BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance;
    public static readonly SortedDictionary<string, int> Gesetzt = new(), Geprueft = new(), Negativ = new();
    public static readonly SortedDictionary<string, string> Beispiel = new();
    private static void Setze(object o, string name, double w)
    {
        var p = o.GetType().GetProperty(name, I); if (p is null || p.GetSetMethod(true) is null) return;
        p.SetValue(o, Convert.ChangeType(w, p.PropertyType));
        string s = o.GetType().Name + "." + name + "=" + w; Gesetzt[s] = Gesetzt.GetValueOrDefault(s) + 1;
    }
    private static void Pruefe(object o, string name, string wo)
    {
        var p = o.GetType().GetProperty(name, I); if (p is null) return; double w = Convert.ToDouble(p.GetValue(o));
        string s = o.GetType().Name + "." + name; Geprueft[s] = Geprueft.GetValueOrDefault(s) + 1;
        if (w < -1e-6 || double.IsNaN(w) || double.IsInfinity(w)) { Negativ[s] = Negativ.GetValueOrDefault(s) + 1; Beispiel.TryAdd(s, $"{w} {wo}"); }
    }
    private static IEnumerable<(object O, string[] Felder)> Alles(Spielkern k)
    {
        if (k.Expedition is { } x) { foreach (var l in x.Lager) yield return (l, new[] { "Rationen", "Flaschen", "MaterialKg", "Medizin" }); foreach (var t in x.Leute) yield return (t.M, new[] { "Rationen" }); }
        if (k.Bergtour is { } b) foreach (var g in b.Gruppen) { yield return (g, new[] { "Medizin", "Haken" }); foreach (var m in g.Leute) yield return (m, new[] { "Rationen" }); }
        if (k.Abenteuer is { } a) foreach (var g in a.Gruppen) yield return (g, new[] { "Rationen", "Medizin", "Wasser", "Kamele" });
        var buch = k.GetType().GetField("_lagerbuch", I)!.GetValue(k);
        if (buch?.GetType().GetProperty("Alle", I)?.GetValue(buch) is System.Collections.IEnumerable alle) foreach (Lager l in alle.Cast<Lager>()) yield return (l.Vorrat, new[] { "Rationen", "Medizin", "Material", "Fixseile" });
    }
    public static void Schritt(Spielkern k, Random r, string wo)
    {
        var da = Alles(k).ToArray();
        foreach (var (o, felder) in da) foreach (var f in felder) Pruefe(o, f, wo);
        if (r.Next(9) != 0) return;
        double wert = r.Next(2); int sorte = r.Next(5);
        foreach (var (o, felder) in da) foreach (var f in felder) if (sorte == 4 || Array.IndexOf(felder, f) == sorte % felder.Length) Setze(o, f, f == "MaterialKg" ? wert * 4 : wert);
    }
    public static void Lauf(int sekunden)
    {
        var uhr = System.Diagnostics.Stopwatch.StartNew(); int spiele = 0, abbruch = 0; var gesehen = new HashSet<string>();
        for (int nr = 0; uhr.Elapsed.TotalSeconds < sekunden; nr++)
        {
            var r = new Random(nr * 53 + 1); string art = new[] { "expedition", "abenteuer", "knopf", "szenen" }[nr % 4], zuletzt = ""; int schritt = 0;
            Action<Spielkern, string> halt = (k, w) => { zuletzt = w; Schritt(k, r, $"{art} {nr} Schritt {++schritt} {w}"); };
            try
            {
                if (art == "expedition") Laeufe.Expedition(nr / 4, halt); else if (art == "abenteuer") Laeufe.Abenteuer(nr / 4, null, halt); else if (art == "knopf") Laeufe.Knoepfe(nr / 4, (nr / 4) % 4 == 3 ? null : (nr / 4) % 4, halt); else Laeufe.Szenen(nr / 4, halt);
                spiele++;
            }
            catch (Exception e)
            {
                abbruch++; var i = e; while (i.InnerException is not null) i = i.InnerException;
                var wo = string.Join(" < ", new System.Diagnostics.StackTrace(i, true).GetFrames().Where(f => f.GetFileName()?.Contains("/kern/") == true).Take(3).Select(f => $"{Path.GetFileName(f.GetFileName())}:{f.GetFileLineNumber()}"));
                if (gesehen.Add(i.GetType().Name + wo)) Console.WriteLine($"ABBRUCH {art} {nr} nach '{zuletzt}': {i.GetType().Name} {Graph.Kurz(i.Message, 140)} [{wo}]");
            }
        }
        Console.WriteLine($"FERTIG knapp: {spiele} Spiele ohne Abbruch, {abbruch} mit");
        foreach (var (s, n) in Gesetzt) Console.WriteLine($"gesetzt\t{s}\t{n}");
        foreach (var (s, n) in Geprueft) Console.WriteLine($"geprueft\t{s}\t{n}\tnegativ {Negativ.GetValueOrDefault(s)}\t{Beispiel.GetValueOrDefault(s)}");
    }
}
