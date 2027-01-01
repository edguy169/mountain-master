using System.Reflection;
using MountainMaster.Tests;
namespace Red5F;
/// <summary>Alter Fund 117: auf jeder Berichtsseite speichern, laden und die Seite vergleichen, auch bei freier Begehung.</summary>
public static class Berichtladen
{
    const BindingFlags I = BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance;
    public static int Lauf(int ab, int zahl)
    {
        var probe = new MountainMaster.Kern.Seiten.Spiel.Zustand { Frei = true }; probe.Linien.Gewaehlt = new MountainMaster.Kern.Seiten.Planlinie { Umgeht = "abc" }; var zurueck = System.Text.Json.JsonSerializer.Deserialize<MountainMaster.Kern.Seiten.Spiel.Zustand>(System.Text.Json.JsonSerializer.Serialize(probe)); System.Console.WriteLine($"# von Hand: Frei={zurueck.Frei}, Umgeht={zurueck.Linien.Gewaehlt?.Umgeht}");
        var lade = typeof(GanzeTour).GetMethod("Lade", I); int berichte = 0, frei = 0, verschieden = 0, fehler = 0; var uhr = System.Diagnostics.Stopwatch.StartNew(); var seiten = new System.Collections.Generic.HashSet<string>();
        for (int nr = ab; nr < ab + zahl && uhr.Elapsed.TotalSeconds < 900; nr++)
        {
            var gesehen = new System.Collections.Generic.HashSet<string>();
            Laeufe.Haken = t =>
            {
                var w = t.Kern.Werte; var z = w.GetType().GetField("_z", I).GetValue(w); var st = w.GetType().GetField("_t", I).GetValue(w);
                bool laeuft = (bool)st.GetType().GetProperty("Laeuft", I).GetValue(st);
                if (!laeuft) { var p = z.GetType().GetProperty("Frei", I); if (p != null) p.SetValue(z, true); else z.GetType().GetField("Frei", I).SetValue(z, true); }
                var bericht = st.GetType().GetProperty("Bericht", I)?.GetValue(st);
                if (bericht == null || !(t.Drueber ?? t.Seite).Contains("bericht")) return;
                string vorher = t.Werte.ToJsonString(); if (!gesehen.Add(vorher)) return; berichte++; var g = z.GetType(); System.Console.WriteLine($"B {nr} {t.Werte["titel"]}");
                if (vorher.Contains("frei", System.StringComparison.OrdinalIgnoreCase)) frei++;
                try { lade.Invoke(t, null); } catch (System.Exception e) { fehler++; System.Console.WriteLine($"{nr} Laden: {e.InnerException?.Message}"); return; }
                string nachher = t.Werte.ToJsonString();
                if (vorher != nachher) { verschieden++; int k = 0; while (k < vorher.Length && k < nachher.Length && vorher[k] == nachher[k]) k++; System.Console.WriteLine($"{nr} verschieden: vorher …{vorher.Substring(System.Math.Max(0, k - 60), System.Math.Min(160, vorher.Length - System.Math.Max(0, k - 60)))} | nachher …{nachher.Substring(System.Math.Max(0, k - 60), System.Math.Min(160, nachher.Length - System.Math.Max(0, k - 60)))}"); }
            };
            try { Laeufe.Knoepfe(nr, nr % 4 == 3 ? null : nr % 4, (_, _) => { }); } catch (System.Exception) { }
        }
        Laeufe.Haken = null;
        System.Console.WriteLine($"# Berichte {berichte}, davon mit 'frei' {frei}, nach dem Laden verschieden {verschieden}, Ladefehler {fehler}"); return 0;
    }
}
