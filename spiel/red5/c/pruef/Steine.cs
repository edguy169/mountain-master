using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Leiten;

namespace Red5;

/// <summary>Prüfsteine über ganze geklickte Touren: Uhr läuft nie zurück, keine Sprünge, wo endet jeder.</summary>
public static class Steine
{
    public static void Lauf(int ab, int zahl)
    {
        int spiele = 0, schritte = 0, uhrZurueck = 0, kalenderZurueck = 0, spruenge = 0, wege = 0, wegLuecken = 0, rot = 0;
        var ende = new SortedDictionary<string, int>(); string b1 = null, b2 = null, b3 = null, b4 = null; var uhr = System.Diagnostics.Stopwatch.StartNew();
        for (int nr = ab; nr < ab + zahl && uhr.Elapsed.TotalSeconds < 520; nr++)
        {
            var zeit = new Dictionary<object, DateTime>(ReferenceEqualityComparer.Instance); var ort = new Dictionary<object, (int Feld, int Stelle, Weg Weg)>(ReferenceEqualityComparer.Instance);
            var gesehen = new HashSet<object>(ReferenceEqualityComparer.Instance); var fertig = new HashSet<object>(ReferenceEqualityComparer.Instance);
            using var t = new Zwilling(nr, false); spiele++;
            t.Nach = z =>
            {
                var k = z.Kern; if (k.Expedition is { } x) { var h = x.Heute.ToDateTime(TimeOnly.MinValue); if (zeit.TryGetValue(x, out var v) && h < v) { kalenderZurueck++; b4 ??= $"Spiel {nr}: {v:dd.MM.yyyy} -> {h:dd.MM.yyyy}"; } zeit[x] = h; }
                var tour = k.Bergtour; if (tour is null) return; var gl = k.Gelaende!;
                foreach (var g in tour.Gruppen)
                {
                    schritte++;
                    if (zeit.TryGetValue(g, out var vor) && g.Jetzt < vor) { uhrZurueck++; b1 ??= $"Spiel {nr}: {vor:dd.MM. HH:mm} -> {g.Jetzt:dd.MM. HH:mm}"; }
                    zeit[g] = g.Jetzt; var w = g.Weg; if (w is null) continue;
                    if (gesehen.Add(w)) { wege++; var f = w.Stellen.SelectMany(s => s.Glieder).Select(q => q.Feld).ToList(); for (int i = 1; i < f.Count; i++) if (f[i] != f[i - 1] && !gl.Nachbarn(f[i - 1]).Contains(f[i])) { wegLuecken++; if (Environment.GetEnvironmentVariable("STEINE") is not null) Console.WriteLine($"  Lücke: Abstand {Math.Sqrt(Math.Pow(gl.X[f[i]] - gl.X[f[i - 1]], 2) + Math.Pow(gl.Y[f[i]] - gl.Y[f[i - 1]], 2)):0.0} m, Pendel im Weg={w.HatPendel}, Feld {f[i - 1]} -> {f[i]}, Glied {i}/{f.Count}"); b3 ??= $"Spiel {nr} {gl.Ordner}: im Weg folgt Feld {f[i]} ({gl.Z[f[i]]:0} m) auf {f[i - 1]} ({gl.Z[f[i - 1]]:0} m), keine Nachbarn"; break; } }
                    int st = Math.Clamp(g.Stelle, 0, w.Stellen.Count - 1); int feld = w.Stellen[st].Glieder[^1].Feld;
                    if (ort.TryGetValue(g, out var a) && a.Feld != feld)
                    {
                        double d = Math.Sqrt(Math.Pow(gl.X[a.Feld] - gl.X[feld], 2) + Math.Pow(gl.Y[a.Feld] - gl.Y[feld], 2));
                        // Ein Schritt ist rund 100 m Weg; nach einem Klick dürfen viele Schritte liegen, nicht aber ein Wechsel des Weges an eine ferne Stelle
                        var neu = w.Stellen.SelectMany(q => q.Glieder).Select(q => q.Feld).ToHashSet(); var alt = a.Weg.Stellen.SelectMany(q => q.Glieder).Select(q => q.Feld).ToHashSet();
                        bool haengt = neu.Contains(a.Feld) || alt.Contains(feld) || gl.Nachbarn(a.Feld).ToArray().Any(neu.Contains);
                        if (!ReferenceEquals(a.Weg, w) && d > 400 && !haengt) { spruenge++; if (Environment.GetEnvironmentVariable("STEINE") is not null) { string P(int q) => $"Feld {q} {gl.Z[q]:0} m ({gl.X[q]:0}/{gl.Y[q]:0})"; int F(Weg q, bool ende) => (ende ? q.Stellen[^1].Glieder[^1] : q.Stellen[0].Glieder[0]).Feld; Console.WriteLine($"  alt {P(a.Feld)} Stelle {a.Stelle}/{a.Weg.Stellen.Count}, Weg {P(F(a.Weg, false))} -> {P(F(a.Weg, true))}\n  neu {P(feld)} Stelle {st}/{w.Stellen.Count}, Weg {P(F(w, false))} -> {P(F(w, true))}\n  Art {g.Art} Stand {g.Stand} NurHin {g.NurHin} NurHinunter {g.NurHinunter} Seite {z.Seite} Klick {z.Spur.LastOrDefault().Klick}; Auf {P(F(g.Auf, false))} -> {P(F(g.Auf, true))}; Ab {P(F(g.Ab, false))} -> {P(F(g.Ab, true))}"); }
                                b2 ??= $"Spiel {nr} {gl.Ordner}: beim Wechsel des Weges springt die Gruppe {d:0} m weit ({gl.Z[a.Feld]:0} m -> {gl.Z[feld]:0} m), abwärts={g.Abwaerts}"; }
                    }
                    ort[g] = (feld, st, w);
                    if (tour.Fertig && fertig.Add(g) && g.Lebende.Any())
                    {
                        string wo = g.Stelle >= w.Stellen.Count - 1 ? "am Wegende" : g.Stelle <= 0 ? "am Wegbeginn" : "mitten im Weg"; string key = $"{g.Stand}, {(k.Expedition is null ? "Tour" : "Etappe")}, {(g.Abwaerts ? "abwärts" : "aufwärts")}, {wo}";
                        ende[key] = ende.GetValueOrDefault(key) + 1;
                    }
                }
            };
            try { t.Spiele(); } catch (Exception ex) { rot++; Console.WriteLine($"ROT {nr}: {ex.GetType().Name} {ex.Message.Split('\n')[0]}"); }
        }
        Console.WriteLine($"{spiele} geklickte Spiele, {schritte} Blicke auf Gruppen, {wege} Wege; Uhr zurück {uhrZurueck}, Kalender zurück {kalenderZurueck}, Wege mit Lücke {wegLuecken}, Sprünge beim Wegwechsel {spruenge}, {rot} Fehler, {uhr.Elapsed.TotalSeconds:0} s");
        foreach (var p in ende) Console.WriteLine($"  Ende: {p.Key}: {p.Value}");
        Console.WriteLine(b1); Console.WriteLine(b2); Console.WriteLine(b3); Console.WriteLine(b4);
    }
}
