using MountainMaster.Kern;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Notfall;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Tests.Rettung;

/// <summary>RETTUNG Punkt 6: „What happened after“ zeigt nur, was die anderen wissen.</summary>
public static class DanachTests
{
    internal static void Stirbt(Koerper k, Todesursache u = Todesursache.Kaelte) => typeof(Koerperregeln).GetMethod("Stirbt", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic)!.Invoke(null, new object?[] { k, u, null });

    [Pruefung("test")]
    public static void Nur_was_die_anderen_wissen()
    {
        var alle = new HashSet<string>(); foreach (var (was, leute, bescheid, tote, wo) in new[] { ("allein, keinem etwas gesagt", 1, false, 1, .5), ("allein, Bescheid gesagt", 1, true, 1, .5), ("beide tot, Bescheid", 2, true, 2, .3), ("Partner lebt", 2, true, 1, .2) }) for (int saat = 1; saat <= 6; saat++)
        {
            using var l = Wand.Stelle(Ort.Eiger, "MM_NEU_EIGER_ABSTIEG", 1966, saat, leute, true, (_, w) => (int)(w.Stellen.Count * wo), bescheid: bescheid, monat: 7); foreach (var m in l.Gruppe.Leute.Take(tote)) Stirbt(m.Koerper); int ich = l.Gruppe.Leute[0].Nummer; var z = l.Kern.Danach(ich); var k = z.Select(x => x.Schluessel[7..]).ToArray(); foreach (string s in k) alle.Add(s);
            Console.WriteLine($"       {was}: " + string.Join(" ", z.Select(x => (x.Tag is { } t ? t.ToString("dd.MM.") : "") + x.Schluessel[7..] + (x.Zahl > 0 ? "=" + x.Zahl : "")))); Ist.Wahr(k[^1] is "geborgen" or "liegt" or "vermisst_bleibt" or "wie_weit", "am Ende steht, was aus ihm wurde");
            if (!bescheid && leute == 1) { Ist.Gleich("niemand", k[0], "keiner weiß davon"); Ist.Wahr(k.Contains("vermisst_bleibt"), "vermisst"); }
            if (bescheid && tote == leute) { Ist.Gleich("vermisst_angesagt", k[0], "zuerst wird er vermisst"); Ist.Wahr(k.Contains("suche_retter") || k.Contains("suche_leute") || k.Contains("fuer_tot"), "dann wird gesucht"); Ist.Gleich(k.Contains("retter_tot") || k.Contains("gefunden_tot"), !k.Contains("vermisst_bleibt"), "gefunden oder vermisst, nie beides"); }
            if (tote < leute) Ist.Wahr(k[0] == "zeuge" && !k.Contains("vermisst_bleibt"), "der Partner hat es gesehen"); Ist.Wahr(z.Where(x => x.Tag is not null).Zip(z.Where(x => x.Tag is not null).Skip(1)).All(p => p.First.Tag <= p.Second.Tag), "der Reihe nach");
        }
        Ist.Wahr(alle.Contains("niemand") && alle.Contains("zeuge") && alle.Contains("vermisst_angesagt"), "alle drei Fälle");
        using var lebt = Wand.Stelle(Ort.Eiger, "MM_NEU_EIGER_ABSTIEG", 1966, 1, 2, true, (_, w) => 3); Ist.Gleich(0, lebt.Kern.Danach(lebt.Gruppe.Leute[0].Nummer).Count, "wer lebt, bekommt nichts");
    }
}
