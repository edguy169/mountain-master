using System.Text.Json;
using MountainMaster.Kern;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Notfall;

namespace Red5F;

/// <summary>Notfrage beantworten, dann sofort speichern und laden. Beide Stände gehen einen Schritt weiter: Fragt der geladene noch einmal, ging die Antwort verloren.</summary>
public static class Notlade
{
    public static void Lauf(int sekunden)
    {
        var uhr = System.Diagnostics.Stopwatch.StartNew(); var z = new SortedDictionary<string, (int Faelle, int NochEinmal, int Anders, string Bsp)>();
        for (int nr = 0; uhr.Elapsed.TotalSeconds < sekunden; nr++)
        {
            bool fertig = false;
            try
            {
                Laeufe.Szenen(nr, (k, wo) =>
                {
                    if (fertig || k.Bergtour?.Notfrage is not { } q) return; fertig = true;
                    int wahl = -1; for (int i = 0; i < q.Moeglich.Count; i++) if (q.Moeglich[i].Was == (nr % 2 == 0 ? Nothandlung.OhneVersorgen : Nothandlung.Versorgen)) wahl = i;
                    if (wahl < 0) wahl = q.Moeglich.Count - 1;
                    var was = q.Moeglich[wahl].Was.ToString(); k.Bergtour!.AntworteNotfall(wahl);
                    var stand = k.Speicherstand(); using var k2 = Laeufe.Neu(1); k2.Uebernehme(stand);
                    var e = z.GetValueOrDefault(was); e.Faelle++;
                    if (k2.Bergtour is { } t2 && !t2.Fertig && !k.Bergtour.Fertig)
                    {
                        k.Bergtour.Schritt(); t2.Schritt();
                        string a = k.Bergtour.Notfrage is { } x ? "Frage " + string.Join("/", x.Moeglich.Select(m => m.Was)) : "keine Frage", b = t2.Notfrage is { } y ? "Frage " + string.Join("/", y.Moeglich.Select(m => m.Was)) : "keine Frage";
                        if (a != b) { e.NochEinmal++; e.Bsp ??= $"Spiel {nr}: ohne Laden {a}, mit Laden {b}"; }
                        if (JsonSerializer.Serialize(k.Speicherstand()) != JsonSerializer.Serialize(k2.Speicherstand())) e.Anders++;
                    }
                    z[was] = e; throw new OperationCanceledException();
                });
            }
            catch (Exception ex) { var i = ex; while (i.InnerException is not null) i = i.InnerException; if (i is not OperationCanceledException) Console.WriteLine($"{nr}: {Graph.Kurz(i.Message, 160)}"); }
        }
        foreach (var (s, v) in z) Console.WriteLine($"{s}: {v.Faelle} Fälle, Frage danach anders {v.NochEinmal}, Spielstand nach einem Schritt anders {v.Anders}  {v.Bsp}");
    }
}
