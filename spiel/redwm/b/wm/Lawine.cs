// Lawinen: zählt Lawinen in fernen Touren (Fernausgang) und die Meldungen LawineAmBerg, die bei den Themen ankommen.
using System.Collections;
using System.Reflection;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern;
using MountainMaster.Tests.Karriere;
public static class Lawine
{
    const BindingFlags F = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;
    public static void Lauf(int leute, long saat, int bisJahr)
    {
        var k = Weltprobe.Neu(leute, saat, mitSpieler: true);
        int gemeldet = 0, lawinentote = 0;
        k.Verteiler.Hoere<LawineAmBerg>("probe", _ => gemeldet++);
        k.Verteiler.Hoere<Gestorben>("probe", m => { if (m.Ursache == Todesursache.Lawine) lawinentote++; });
        var fern = typeof(Karrierewelt).GetProperty("Fern", F)!.GetValue(k)!;
        var feld = fern.GetType().GetField("_fahrten", F)!;
        var touren = new HashSet<int>(); var mit = new Dictionary<int, int>();
        var bis = new DateOnly(bisJahr, 1, 1);
        while (k.Heute < bis)
        {
            k.BisZu(k.Heute.AddDays(1));
            foreach (DictionaryEntry e in (IDictionary)feld.GetValue(fern)!)
            {
                touren.Add((int)e.Key);
                var aus = e.Value!.GetType().GetField("Aus", F)?.GetValue(e.Value) ?? e.Value.GetType().GetProperty("Aus", F)?.GetValue(e.Value);
                if (aus is null) continue;
                var l = (ICollection)(aus.GetType().GetProperty("Lawinen", F)!.GetValue(aus)!);
                if (l.Count > 0) mit[(int)e.Key] = l.Count;
            }
        }
        Console.WriteLine($"Saat {saat}, 1963 bis {bisJahr}: ferne Touren {touren.Count}, davon mit Lawine, die jemanden erfasst hat, {mit.Count} ({mit.Values.Sum()} Lawinen), Lawinentote {lawinentote}, Meldungen LawineAmBerg {gemeldet}");
    }
}
