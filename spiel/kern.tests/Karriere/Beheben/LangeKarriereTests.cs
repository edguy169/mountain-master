using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Ruhm;
using MountainMaster.Kern.Seiten.Karriere;
using MountainMaster.Tests.Karriere.Ereignisse;

namespace MountainMaster.Tests.Karriere.Beheben;

/// <summary>Jahre am Stück, mit Speichern und Laden zwischendurch. Stirbt die Figur, geht es mit jemand Neuem in derselben Welt weiter. Von selbst geht es bis 1970, das dauert anderthalb Minuten. Mit MM_BIS=2000 sind es sieben.</summary>
public static class LangeKarriereTests
{
    [Pruefung]
    public static void Jahrelang_mit_Speichern_und_Laden()
    {
        int bis = int.TryParse(Environment.GetEnvironmentVariable("MM_BIS"), out int b) ? b : 1970, saat = int.TryParse(Environment.GetEnvironmentVariable("MM_SAAT"), out int s) ? s : 1; var k = Ereignisprobe.Anfang(saat, 80); var z = new Random(saat); int figuren = 1, geladen = 0, fragen = 0, jahr = k.Heute.Year; var uhr = System.Diagnostics.Stopwatch.StartNew();
        while (k.Heute < new DateOnly(bis, 1, 1))
        {
            Tag(k, z, ref fragen);
            if (!k.SpielerLebt || k.Ruhm.Stand(k.Spieler) == Karrierestand.Rente) { k = Weiterspielen.MitNeuem(k.Kern, NeuerKletterer.Gewuerfelt(k.Kern.Anlage, k.Kern.Kartei, k.Kern.Wuerfel, Math.Min(k.Heute.Year, 2000)).Fertig(k.Kern.Kartei, k.Kern.Wuerfel)); figuren++; }
            // Halbjährlich gespeichert und geladen, mitten in allem, was gerade läuft. Danach geht es mit dem geladenen Spiel weiter
            if (k.Heute.Day != 17 || k.Heute.Month is not (3 or 9)) continue; var neu = Geladen(k); Ist.Gleich("", Anders(System.Text.Json.Nodes.JsonNode.Parse(Weltprobe.Stand(k)), System.Text.Json.Nodes.JsonNode.Parse(Weltprobe.Stand(neu)), ""), $"{k.Heute} geladen ist gleich gespeichert"); k = neu; geladen++;
            if (k.Heute.Year != jahr) { jahr = k.Heute.Year; if (jahr % 5 == 0) Console.WriteLine($"  {jahr}: {uhr.Elapsed.TotalSeconds:0} s, Figur {figuren}, {k.Bestand.Alter(k.Spieler)} Jahre, Konto {k.Geld.Konto(k.Spieler)}, {k.Ruhm.TourenVon(k.Spieler).Count()} Touren, {k.Beziehungen.Freunde(k.Spieler).Count} Freunde"); }
        }
        Console.WriteLine($"  {geladen} mal geladen, {figuren} Figuren, {fragen} Fragen"); Ist.Wahr(geladen >= 2 * (bis - 1963) - 1, "oft genug geladen");
    }
    /// <summary>Ganz in eine Datei und in ein frisches Spiel, wie beim Neustart. Gefragt wird danach weiter wie vorher, und das Spiel führt genau diese Welt.</summary>
    private static Karrierewelt Geladen(Karrierewelt k) { var w = Weltprobe.NeuGeladen(Weltprobe.NachDemLaden(k), Fix11.WeiterspielenTests.MitFragen); typeof(Spielkern).GetProperty(nameof(Spielkern.Karrierewelt))!.SetValue(w.Kern, w); return w; }
    /// <summary>Die erste Stelle, an der sich zwei Spielstände unterscheiden, leer, wenn sie gleich sind.</summary>
    private static string Anders(System.Text.Json.Nodes.JsonNode? a, System.Text.Json.Nodes.JsonNode? b, string wo)
    {
        if (a is System.Text.Json.Nodes.JsonObject x && b is System.Text.Json.Nodes.JsonObject y) { foreach (string n in x.Select(e => e.Key).Union(y.Select(e => e.Key))) if (Anders(x[n], y[n], wo + "/" + n) is { Length: > 0 } s) return s; return ""; }
        if (a is System.Text.Json.Nodes.JsonArray l && b is System.Text.Json.Nodes.JsonArray m && l.Count == m.Count) { for (int i = 0; i < l.Count; i++) if (Anders(l[i], m[i], wo + "/" + i) is { Length: > 0 } s) return s; return ""; }
        string c = a?.ToJsonString() ?? "nichts", d = b?.ToJsonString() ?? "nichts"; return c == d ? "" : $"{wo}: {c[..Math.Min(200, c.Length)]} und {d[..Math.Min(200, d.Length)]}";
    }
    private static void Tag(Karrierewelt k, Random z, ref int fragen)
    {
        k.Weiter(1); foreach (var f in k.Fragen.Offen.ToArray()) if (k.SpielerLebt && k.Fragen.Finde(f.Nr) is not null) { fragen++; k.Fragen.Beantworte(f.Nr, z.Next(4) == 0 ? z.Next(f.Antworten.Count) : f.Vorschlag); }
        if (k.SpielerLebt && k.Lage == Lebenslage.Zuhause && z.Next(12) == 0) Ereignisprobe.Druecke(k, z); if (k.Rueckblick.Zeilen.Count > 0) k.Rueckblick.Gelesen();
    }
}
