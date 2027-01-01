using System.Reflection;
using System.Text.Json;
using MountainMaster.Kern;
using MountainMaster.Kern.Entscheiden;

namespace Red5F;

/// <summary>Eigene Gegenproben zu alten Funden.</summary>
public static class Nachpruefen
{
    private const BindingFlags I = BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance;

    private static object Marke(Type t, object jetzt)
    {
        var u = Nullable.GetUnderlyingType(t) ?? t;
        if (u == typeof(bool)) return true;
        if (u == typeof(int)) return 7;
        if (u == typeof(double)) return 3.5;
        if (u == typeof(DateTime)) return new DateTime(1999, 1, 1, 13, 0, 0);
        if (u == typeof(DateOnly)) return new DateOnly(1999, 1, 1);
        if (u == typeof(TimeOnly)) return new TimeOnly(13, 0);
        if (u.IsEnum) { var v = Enum.GetValues(u); return v.GetValue(v.Length - 1); }
        return null;
    }

    private static Dictionary<string, object> Setze(object g)
    {
        var gesetzt = new Dictionary<string, object>();
        foreach (var f in g.GetType().GetFields(I))
        {
            if (f.IsInitOnly) continue;
            var m = Marke(f.FieldType, f.GetValue(g)); if (m is null) continue;
            f.SetValue(g, m); gesetzt[f.Name] = m;
        }
        return gesetzt;
    }

    private static void Vergleiche(string was, object neu, Dictionary<string, object> gesetzt, SortedDictionary<string, int> fehlt)
    {
        foreach (var (name, m) in gesetzt)
        {
            var f = neu.GetType().GetField(name, I); var v = f.GetValue(neu);
            if (!Equals(v, m)) { string s = $"{was}: {name.Replace("<", "").Replace(">k__BackingField", "")}"; fehlt[s] = fehlt.GetValueOrDefault(s) + 1; }
        }
    }

    /// <summary>Fund 7: jedes Feld der Gruppe auf eine Marke setzen, trennen, schauen was die neue Gruppe nicht hat.</summary>
    public static void Trennen(int spiele)
    {
        var fehlt = new SortedDictionary<string, int>(); int berg = 0, neben = 0, abenteuer = 0;
        for (int nr = 0; nr < spiele; nr++)
        {
            bool fertig = false;
            try
            {
                Laeufe.Knoepfe(nr, nr % 3, (k, wo) =>
                {
                    if (fertig || k.Bergtour is not { } t) return;
                    var g = t.Gruppen.FirstOrDefault(x => x.Lebende.Count() >= 2); if (g is null) return; fertig = true;
                    var gesetzt = Setze(g);
                    var wer = g.Lebende.Take(1).ToList();
                    var n = t.GetType().GetMethod("Spalte", I).Invoke(t, new object[] { g, wer }); berg++; Vergleiche("Bergtour trennen", n, gesetzt, fehlt);
                    var n2 = t.GetType().GetMethod("Neben", I).Invoke(t, new object[] { n }); neben++; Vergleiche("Bergtour zweite Gruppe daneben", n2, gesetzt, fehlt);
                });
            }
            catch (Exception) { }
        }
        for (int nr = 0; nr < spiele; nr++)
        {
            bool fertig = false;
            try
            {
                Laeufe.Abenteuer(nr, null, (k, wo) =>
                {
                    if (fertig || k.Abenteuer is not { } a) return;
                    var g = a.Gruppen.FirstOrDefault(x => x.Lebende.Count() >= 2); if (g is null) return; fertig = true;
                    var gesetzt = Setze(g);
                    var wer = g.Lebende.Take(1).ToList();
                    var n = a.GetType().GetMethod("Trenne", I).Invoke(a, new object[] { g, wer, false }); abenteuer++; Vergleiche("Abenteuer trennen", n, gesetzt, fehlt);
                });
            }
            catch (Exception) { }
        }
        foreach (var (s, z) in fehlt) Console.WriteLine($"{z,4} x {s}");
        Console.WriteLine($"geprüft: {berg} Trennungen am Berg, {neben} zweite Gruppen daneben, {abenteuer} Trennungen im Abenteuer");
    }

    private static Spielkern Kopie(Spielkern k, Spielkern ziel)
    {
        ziel.Uebernehme(JsonSerializer.Deserialize<Spielstand>(JsonSerializer.Serialize(k.Speicherstand()))); return ziel;
    }

    /// <summary>Fund 18: im Abenteuer bei offener Frage speichern und laden. Fund 56: Anführer der Gruppen. Fund 42: offene Meldungen.</summary>
    public static void Laden(int spiele, int sekunden)
    {
        var uhr = System.Diagnostics.Stopwatch.StartNew(); var ziel = Laeufe.Neu(2);
        int fragen = 0, frageWeg = 0, tagAnders = 0, wuerfelAnders = 0; string b18 = null;
        for (int nr = 0; nr < spiele && uhr.Elapsed.TotalSeconds < sekunden / 2; nr++)
        {
            try
            {
                Laeufe.Abenteuer(nr, null, (k, wo) =>
                {
                    if (k.Abenteuer is not { Frage: not null } x) return;
                    var y = Kopie(k, ziel).Abenteuer; fragen++;
                    if (y?.Frage is null) { frageWeg++; b18 ??= $"Spiel {nr}: Frage weg"; return; }
                    if (y.Heute != x.Heute) { tagAnders++; b18 ??= $"Spiel {nr}: Tag {x.Heute} -> {y.Heute}"; }
                    if (k.Wuerfel.Zustand.Pos != ziel.Wuerfel.Zustand.Pos) { wuerfelAnders++; b18 ??= $"Spiel {nr}: Würfel"; }
                });
            }
            catch (Exception e) { Console.WriteLine($"Abenteuer {nr}: {e.GetType().Name} {e.Message}"); }
        }
        Console.WriteLine($"Fund 18: {fragen} offene Fragen gespeichert und geladen, Frage weg {frageWeg}, Tag anders {tagAnders}, Würfel anders {wuerfelAnders}. {b18}");
        int halte = 0, gruppen = 0, ohne = 0, anderer = 0, meld = 0, meldAnders = 0; string b56 = null, b42 = null;
        for (int nr = 0; nr < spiele && uhr.Elapsed.TotalSeconds < sekunden; nr++)
        {
            try
            {
                int n = 0;
                Laeufe.Expedition(nr, (k, wo) =>
                {
                    if (!wo.StartsWith("etappe") || k.Bergtour is not { } t || n++ % 2 != 0) return;
                    var vor = t.Gruppen.Select(g => (g.Nr, L: g.Leiter is null ? -1 : Nummer(g.Leiter))).ToList();
                    var mv = Texte(t);
                    var y = Kopie(k, ziel).Bergtour; halte++;
                    var nach = y?.Gruppen.ToDictionary(g => g.Nr, g => g.Leiter is null ? -1 : Nummer(g.Leiter)) ?? new();
                    foreach (var (gnr, l) in vor) { if (l < 0) continue; gruppen++; if (!nach.TryGetValue(gnr, out var l2) || l2 < 0) { ohne++; b56 ??= $"Expedition {nr}: Gruppe {gnr} Anführer {l} weg"; } else if (l2 != l) { anderer++; b56 ??= $"Expedition {nr}: Gruppe {gnr} Anführer {l} -> {l2}"; } }
                    var mn = y is null ? "" : Texte(y);
                    if (mv.Length > 0) { meld++; if (mv != mn) { meldAnders++; b42 ??= $"Expedition {nr}: {mv[..Math.Min(200, mv.Length)]} -> {mn[..Math.Min(200, mn.Length)]}"; } }
                });
            }
            catch (Exception e) { Console.WriteLine($"Expedition {nr}: {e.GetType().Name} {e.Message}"); }
        }
        Console.WriteLine($"Fund 56: {halte} Haltepunkte geladen, {gruppen} Gruppen mit Anführer, ohne {ohne}, anderer {anderer}. {b56}");
        Console.WriteLine($"Fund 42: {meld} Haltepunkte mit offenen Meldungen, nach dem Laden anders {meldAnders}. {b42}");
    }
    private static int Nummer(object leiter) => (int)(leiter.GetType().GetProperty("Nummer", I)?.GetValue(leiter) ?? leiter.GetType().GetProperty("Nr", I)?.GetValue(leiter) ?? -2);
    private static string Texte(Bergtour t)
    {
        var p = t.GetType().GetProperty("Ereignisse", I); var e = p?.GetValue(t) ?? t.GetType().GetField("Ereignisse", I)?.GetValue(t);
        return e is System.Collections.ICollection { Count: > 0 } c ? JsonSerializer.Serialize(c.Cast<object>().Select(x => x.ToString())) : "";
    }
}
