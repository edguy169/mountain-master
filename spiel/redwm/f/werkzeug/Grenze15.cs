using System.Collections;
using System.Reflection;
using MountainMaster.Kern.Karriere;
namespace Redwm;

public static partial class Befehle
{
    // Liste 3: Verein rechnet das Geld nach
    public static void Grenze15(int saat)
    {
        const BindingFlags F = BindingFlags.Static | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        int ok = 0, nein = 0;
        void P(string stelle, string fall, object soll, object ist) { bool g = Equals(soll, ist); if (g) ok++; else nein++; Console.WriteLine($"{(g ? "stimmt" : "ABWEICHUNG")}\t{stelle}\t{fall}\tsoll {soll}\tist {ist}"); }
        FragtSeiten.Fragt = false; var w = Welt.Neu(saat, 500); w.K.Weiter(900); var k = w.K;
        var ex = Thema(k, "Expeditionen"); var et = ex.GetType();
        var vereine = (IDictionary)Feld(ex, "_vereine"); var plan = et.GetMethod("Vereinsplan", F)!;
        var geber = et.GetMethod("Geber", F)!;
        int alpen = 0, exp = 0;
        foreach (var v in vereine.Values)
        {
            var id = (string)Feld(v!, "Id"); var ziel = (string)Feld(v!, "Ziel"); int chef = (int)Feld(v!, "Chef"); var route = (string)Feld(v!, "Weg");
            route = (string)Feld(v!, "Route");
            if (chef == 0 || ziel.Length == 0) continue; var g = geber.Invoke(ex, new object[] { id }); if (g is null) continue;
            var pm = Thema(k, "Planung"); object? b = null; var pP = Feld(ex, "P"); b = pP.GetType().GetMethods().First(m => m.Name == "Berg" && m.GetParameters().Length == 1).Invoke(pP, new object[] { ziel })!;
            bool istExp = (bool)b.GetType().GetProperty("Expedition")!.GetValue(b)!;
            if (istExp ? exp >= 2 : alpen >= 2) continue;
            var ab = k.Heute.AddYears(1);
            (object? p, int leute, int kosten)? Ruf(int geld) { var r = plan.Invoke(ex, new object[] { v!, g, b, route, ab, geld }); if (r is null) return null; var t = r.GetType(); return (t.GetField("Item1")!.GetValue(r), (int)t.GetField("Item2")!.GetValue(r)!, (int)t.GetField("Item3")!.GetValue(r)!); }
            var voll = Ruf(int.MaxValue / 4); if (voll is null) continue;
            var t0 = voll.Value; if (istExp) exp++; else alpen++;
            Console.WriteLine($"info\tVerein {id}, Ziel {ziel}, Expedition {istExp}, Leute {t0.leute}, Kosten {t0.kosten}");
            var genau = Ruf(t0.kosten); P("Vereinsziele 61 Geld reicht genau", $"{id}: {t0.kosten}", t0.leute, genau?.leute ?? 0);
            var ueber = Ruf(t0.kosten + 1); P("Vereinsziele 61 Geld reicht genau", $"{id}: {t0.kosten + 1}", t0.leute, ueber?.leute ?? 0);
            var knapp = Ruf(t0.kosten - 1); P("Vereinsziele 61 ein Mark zu wenig", $"{id}: {t0.kosten - 1}", true, knapp is null || knapp.Value.kosten <= t0.kosten - 1 && (knapp.Value.leute < t0.leute || knapp.Value.kosten < t0.kosten));
            P("Vereinsziele 61 ohne Geld kein Plan", $"{id}: 0", true, Ruf(0) is null);
            if (!istExp) { int g2 = t0.kosten; var x = Ruf(g2); while (x is not null && x.Value.leute > 2) { g2 = x.Value.kosten - 1; x = Ruf(g2); } if (x is not null) { P("Vereinsziele 61 mindestens zwei", $"{id}: {x.Value.kosten}", 2, x.Value.leute); P("Vereinsziele 61 mindestens zwei", $"{id}: {x.Value.kosten - 1}", true, Ruf(x.Value.kosten - 1) is null); } }
        }
        Console.WriteLine($"info\tVereine {vereine.Count}, geprüft alpin {alpen}, Expedition {exp}");

        var vm = et.GetMethod("Vormerken", F)!; var vl = et.GetMethod("Vorlauf", F)!;
        var vs = vereine.Values.Cast<object>().FirstOrDefault(v => (int)Feld(v, "Chef") != 0 && ((string)Feld(v, "Ziel")).Length > 0);
        if (vs is not null)
        {
            var ziel = (string)Feld(vs, "Ziel"); int chef = (int)Feld(vs, "Chef"); var id = (string)Feld(vs, "Id");
            foreach (var versatz in new[] { -1, 0, 1, 40 })
            {
                DateOnly ab = k.Heute.AddMonths(8); int monate = 0;
                for (int i = 0; i < 5; i++) { monate = (int)vl.Invoke(ex, new object[] { chef, ziel, ab })!; ab = k.Heute.AddDays(versatz).AddMonths(monate); }
                var los = ab.AddMonths(-(int)vl.Invoke(ex, new object[] { chef, ziel, ab })!);
                var nachNr = (IDictionary)Feld(k.Vormerkliste, "_nachNr"); var vorher = nachNr.Keys.Cast<object>().ToHashSet();
                k.Verteiler.Schritt(() => vm.Invoke(ex, new object?[] { vs, ab, null }));
                var neu = nachNr.Keys.Cast<object>().Where(x => !vorher.Contains(x)).Select(x => nachNr[x]!).Select(x => (DateOnly)x.GetType().GetProperty("Tag")!.GetValue(x)!).ToList();
                var soll = los > k.Heute ? los : k.Heute.AddDays(1);
                P("Vereinsziele 72 Vormerkung nie in der Vergangenheit", $"Vorlaufbeginn {los.DayNumber - k.Heute.DayNumber:+0;-0;+0} Tage", soll, neu.Count > 0 ? neu[^1] : default);
            }
        }
        Console.WriteLine($"info\tstimmt {ok}, Abweichung {nein}");
    }
}
