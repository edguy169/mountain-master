using System.Text.Json;
using MountainMaster.Kern;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Karriere.Leute;

namespace MountainMaster.Tests.Karriere.Leute;

/// <summary>Zum Ansehen: die festen Touren der Kindheit auf unseren Karten (WM-KIND).</summary>
public static class Kinderprobe
{
    /// <summary>Ein und dasselbe Gesicht in jedem Alter, die Angaben für den Zeichner (P313).</summary>
    public static System.Text.Json.Nodes.JsonArray Koepfe(int zahl, params int[] alter)
    {
        var kern = new Spielkern(Ort.Wurzel(), 1); kern.Starte(); var typ = typeof(Spielkern).Assembly.GetType("MountainMaster.Kern.Seiten.Spiel.Kopfangaben")!; object zeichner = Activator.CreateInstance(typ, true)!; var kopf = typ.GetMethod("Kopf")!; var alle = new System.Text.Json.Nodes.JsonArray();
        for (int i = 0; i < zahl; i++)
        {
            bool frau = i % 3 == 2; var k = new Kletterer { Vorname = "K", Nachname = "K", Frau = frau, Geburtstag = new DateOnly(1945, 1, 1), Namensliste = "DEUTSCH", Zahl = kern.Anlage.Gesicht("europa", frau, i).Zahl, Wahl = new AussehenWahl { Gesicht = i, Frisur = kern.Anlage.Frisuren(frau, 1963)[i % 3], Bart = i == 1 ? "vollbart" : "", Haarfarbe = kern.Anlage.WuerfleAussehen(new Zufall(i), "DEUTSCH", frau, 1963).Haarfarbe } };
            foreach (int a in alter) alle.Add(((System.Text.Json.Nodes.JsonObject)kopf.Invoke(zeichner, new object[] { kern.Bild(k, new DateOnly(1945 + a, 7, 1)), Zustandsfarbe.Gruen })!).DeepClone());
        }
        return alle;
    }
    public static void Zeige(string datei, TextWriter aus)
    {
        var kern = new Spielkern(Ort.Wurzel(), 1); kern.Starte();
        foreach (string z in File.ReadLines(datei))
        {
            using var d = JsonDocument.Parse(z); var t = Kindertouren.Lies(d.RootElement); if (kern.Gelaende?.Ordner != t.Karte) kern.Betrete(t.Karte); if (kern.Gelaende is not { } g) { aus.WriteLine("keine Karte " + t.Karte); continue; }
            var uhr = System.Diagnostics.Stopwatch.StartNew(); var f = Kindertouren.Felder(g, t); if (f is null || f.Length < 2) { aus.WriteLine($"KEIN WEG {t}"); continue; }
            kern.BaueWelt(1963, 1); var w = Weg.Ueber(g, f, kern.Unterwegs.Regeln, null, "x"); string Ort(int x) => string.Join("/", g.OrteAmFeld(x).Select(o => g.Orte[o].Art + ":" + g.Orte[o].Name)); var st = w.Stellen;
            aus.WriteLine($"{t.Karte[7..Math.Min(27, t.Karte.Length)]} {t.Ziel}{t.Route} | {g.Z[f[0]]:0} {Ort(f[0])} -> {g.Z[f[^1]]:0} {Ort(f[^1])} | {f.Length} Felder, {st.Count} Stellen, {w.LaengeM:0} m, +{w.Aufstieg:0} -{w.Abstieg:0} | Werte {string.Join("", st.Select(s => s.Wert))} | Gletscher {f.Count(x => g.Gletscher[x] != 0)} von {g.Gletscher.Count(x => x != 0)}, Eis {f.Count(x => g.Eis[x] > 0)}, Lawine {f.Count(x => g.StufeLawine[x] > 0)}, Stein {f.Count(x => g.StufeStein[x] > 0)} | min {st.Sum(s => s.Minuten):0} | {uhr.ElapsedMilliseconds} ms");
        }
    }
}
