using System.Collections;
using System.Reflection;
using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;

namespace Redwm;
public static partial class Befehle
{
    /// <summary>Gibt es ruhende Zustände, in denen eine ferne Fahrt noch nicht gerechnet ist?</summary>
    public static void Fernsonde(int ab, int sekunden)
    {
        var uhr = System.Diagnostics.Stopwatch.StartNew(); int halte = 0, wartend = 0, stil = 0, gezeigt = 0;
        for (int s = ab; uhr.Elapsed.TotalSeconds < sekunden; s++)
        {
            var w = Welt.Neu(s, 300);
            while (w.K.Heute.Year < 1990 && uhr.Elapsed.TotalSeconds < sekunden)
            {
                if (!w.K.SpielerLebt && !w.Weiterspielen()) break;
                w.K.Weiter(1); halte++;
                var thema = typeof(Karrierewelt).GetProperty("Fern", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic).GetValue(w.K);
                var fahrten = (IDictionary)thema.GetType().GetField("_fahrten", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(thema);
                foreach (var x in fahrten.Values)
                {
                    var t = x.GetType(); var aus = t.GetField("Aus").GetValue(x); var r = t.GetProperty("Rechnet").GetValue(x); var st = (Kletterstil)t.GetProperty("Stil").GetValue(x);
                    if (aus is null && r is null) { wartend++; if (st != Kletterstil.Ueblich) { stil++; if (gezeigt++ < 4) Console.WriteLine($"Saat {s} {w.K.Heute} Fahrt {t.GetProperty("Nr").GetValue(x)} {t.GetProperty("Route").GetValue(x)} Stil {st} noch nicht gerechnet"); } }
                }
            }
            Console.WriteLine($"Saat {s} bis {w.K.Heute}: Tage {halte}, wartende Fahrten gesehen {wartend}, davon mit besonderem Stil {stil} ({uhr.Elapsed.TotalSeconds:0} s)");
        }
    }
}
