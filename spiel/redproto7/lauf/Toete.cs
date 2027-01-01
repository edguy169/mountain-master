using System.Reflection;
using MountainMaster.Kern;
using MountainMaster.Kern.Entscheiden;

namespace Red5F;

/// <summary>Liste 4: mitten im laufenden Spiel stirbt jemand (wie beim Erfrieren, nur die Todesursache wird gesetzt), dann wird weitergespielt.</summary>
public static class Toete
{
    public static int Lauf(string art, int ab, int zahl)
    {
        var innen = BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance;
        var setze = typeof(Koerper).GetProperty("Ursache")!.GetSetMethod(true)!;
        var uhr = System.Diagnostics.Stopwatch.StartNew(); int tote = 0, fehler = 0;
        for (int nr = ab; nr < ab + zahl && uhr.Elapsed.TotalSeconds < 900; nr++)
        {
            var r = new Random(nr * 31 + 5); int halte = 0, naechster = 1 + r.Next(art.StartsWith("abenteuer") ? 20 : art.EndsWith("2") ? 30 : 60);
            Action<Spielkern, string> halt = (k, wo) =>
            {
                if (++halte < naechster || art.EndsWith("0")) return;
                var k_ = new List<(Koerper K, bool Ich)>();
                if (k.Bergtour is { Fertig: false } t) foreach (var g in t.Gruppen) { var l = g.Leute.Where(m => m.Lebt).ToList(); if (l.Count >= 2 || (l.Count == 1 && r.Next(5) == 0)) k_.AddRange(l.Select(m => (m.Koerper, m.Spieler))); }
                if (k_.Count == 0 && k.Expedition is { } x) k_.AddRange(x.Da.Select(m => (m.M.Koerper, m.M.Spieler)));
                if (k_.Count == 0 && k.Abenteuer is { } a) foreach (var g in a.Gruppen) foreach (var m in g.Leute) { var p = m.GetType().GetProperty("Koerper", innen); if (p?.GetValue(m) is Koerper kk && !kk.Tot) k_.Add((kk, false)); }
                var nicht = k_.Where(p => !p.Ich).ToList(); if (nicht.Count == 0) return;
                var opfer = nicht[r.Next(nicht.Count)].K; setze.Invoke(opfer, new object[] { (Todesursache)(1 + r.Next(13)) }); tote++; naechster = halte + 1 + r.Next(art.EndsWith("2") ? 15 : 80);
            };
            try
            {
                if (art.StartsWith("knopf")) Laeufe.Knoepfe(nr, null, halt);
                else if (art.StartsWith("expedition")) Laeufe.Expedition(nr, halt);
                else if (art.StartsWith("abenteuer")) Laeufe.Abenteuer(nr, null, halt);
                else Laeufe.Szenen(nr, halt);
            }
            catch (Exception e) { var i = e; while (i.InnerException is not null) i = i.InnerException; fehler++; Console.WriteLine($"{art} {nr} halt {halte}: {i.GetType().Name} {i.Message.Split('\n')[0]} | {string.Join(" < ", new System.Diagnostics.StackTrace(i, true).GetFrames().Take(4).Select(f => f.GetMethod()?.DeclaringType?.Name + "." + f.GetMethod()?.Name + ":" + f.GetFileLineNumber()))}"); }
            Console.Out.Flush();
        }
        Console.WriteLine($"fertig {art}: {tote} Tode eingesetzt, {fehler} Fehler"); return 0;
    }
}
