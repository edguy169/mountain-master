using System.Numerics;
using System.Text.Json;
using System.Text.Json.Nodes;
using MountainMaster.Kern;

namespace MountainMaster.Tests;

public static class ZufallTests
{
    private static JsonNode Referenz() => JsonNode.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "referenz", "zufall_referenz.json")))!;

    [Pruefung]
    public static void Gleich_wie_die_Python_Referenz_in_jedem_Wurf()
    {
        var py = Referenz()["ergebnis"];
        var cs = new ZufallProbe().Lauf(voll: true);
        var unterschiede = new List<string>();
        Probenvergleich.Vergleiche(py, cs, "", unterschiede);
        Ist.Wahr(unterschiede.Count == 0, "Würfel weicht von Python ab: " + string.Join("; ", unterschiede.Take(5)));
    }

    [Pruefung]
    public static void Bekannte_Werte_von_Pythons_random_Random()
    {
        // Diese Zahlen liefert Pythons random.Random seit Jahren. Der eigene Würfel hält sich bei ganzen Zahlen als Start daran.
        Ist.Gleich(0.6394267984578837, new Zufall(42).Random(), "Start 42");
        Ist.Gleich(0.13436424411240122, new Zufall(1).Random(), "Start 1");
        Ist.Gleich(0.8444218515250481, new Zufall(0).Random(), "Start 0");
        var z = new Zufall(1);
        z.Random();
        Ist.Gleich(0.8474337369372327, z.Random(), "zweite Zahl bei Start 1");
    }

    [Pruefung]
    public static void Python_Zustand_laesst_sich_laden_und_geht_gleich_weiter()
    {
        var doc = Referenz()["zustand_datei"]!;
        var st = doc["stand"]!;
        var z = new Zufall(0);
        z.SetzeZustand(new Zufall.ZustandsDaten(st["art"]!.GetValue<string>(), st["pos"]!.GetValue<int>(),
            st["z"]!.AsArray().Select(x => (uint)x!.GetValue<long>()).ToArray(), st["gauss"]?.GetValue<double>()));
        var danach = doc["danach"]!.AsArray();
        for (int i = 0; i < 50; i++) Ist.Gleich(danach[i]!.GetValue<string>(), ZufallProbe.BitsD(z.Gauss()), $"Gaußzahl {i} nach dem Laden");
        for (int i = 0; i < 50; i++) Ist.Gleich(danach[50 + i]!.GetValue<long>(), z.RandInt(1, 6), $"Wurf {i} nach dem Laden");
    }

    [Pruefung]
    public static void Zustand_speichern_laden_mit_aufgehobener_Gausszahl()
    {
        var a = new Zufall(99);
        for (int i = 0; i < 777; i++) a.Gauss();        // ungerade, die zweite Zahl ist noch aufgehoben
        string json = JsonSerializer.Serialize(a.Zustand);
        var b = new Zufall(0);
        b.SetzeZustand(JsonSerializer.Deserialize<Zufall.ZustandsDaten>(json)!);
        for (int i = 0; i < 1000; i++) Ist.Gleich(a.Gauss(), b.Gauss(), $"Gauß {i}");
        for (int i = 0; i < 1000; i++) Ist.Gleich(a.RandInt(1, 1000), b.RandInt(1, 1000), $"Wurf {i}");
        Ist.Wirft<InvalidDataException>(() => b.SetzeZustand(new Zufall.ZustandsDaten("etwas anderes", 0, new uint[624], null)), "falsche Art wird abgewiesen");
        Ist.Wirft<InvalidDataException>(() => b.SetzeZustand(new Zufall.ZustandsDaten("mt19937", 0, new uint[10], null)), "falsche Länge wird abgewiesen");
    }

    [Pruefung]
    public static void Seed_setzt_zurueck_und_Kopie_laeuft_unabhaengig()
    {
        var a = new Zufall(5);
        double e1 = a.Random();
        a.Gauss();
        a.Seed(5);
        Ist.Gleich(e1, a.Random(), "nach Seed wieder die erste Zahl");
        var k = a.Kopie();
        double x = a.Random(), y = k.Random();
        Ist.Gleich(x, y, "Kopie liefert dieselbe Zahl");
        a.Random();
        Ist.Gleich(a.Random() == k.Random() ? 1 : 0, 0, "Kopie läuft für sich weiter");
    }

    [Pruefung]
    public static void Ln_ist_genau_und_nimmt_auch_winzige_Zahlen()
    {
        double schlimmster = 0;
        var z = new Zufall(3);
        for (int i = 0; i < 100000; i++)
        {
            double x = Math.Exp(z.Uniform(-40, 40));
            double soll = Math.Log(x);
            if (Math.Abs(soll) < 1e-9) continue;
            schlimmster = Math.Max(schlimmster, Math.Abs(Zufall.Ln(x) - soll) / Math.Abs(soll));
        }
        Ist.Wahr(schlimmster < 1e-14, $"ln weicht um {schlimmster:E2} von Math.Log ab");
        Ist.Gleich(0.0, Zufall.Ln(1.0), "ln(1)");
        Ist.Wahr(Math.Abs(Zufall.Ln(double.Epsilon) - Math.Log(double.Epsilon)) < 1e-10, "ln der kleinsten Zahl");
        Ist.Wahr(Math.Abs(Zufall.Ln(double.MaxValue) - Math.Log(double.MaxValue)) < 1e-10, "ln der größten Zahl");
        Ist.Wirft<ArgumentOutOfRangeException>(() => Zufall.Ln(0), "ln(0)");
        Ist.Wirft<ArgumentOutOfRangeException>(() => Zufall.Ln(-1), "ln(-1)");
        Ist.Wirft<ArgumentOutOfRangeException>(() => Zufall.Ln(double.NaN), "ln(NaN)");
    }

    [Pruefung]
    public static void Gauss_hat_Mittel_und_Streuung()
    {
        var z = new Zufall(11);
        int n = 400000;
        double s = 0, q = 0;
        for (int i = 0; i < n; i++) { double g = z.Gauss(10, 2.5); s += g; q += g * g; }
        double m = s / n, sd = Math.Sqrt(q / n - m * m);
        Ist.Wahr(Math.Abs(m - 10) < 0.02, $"Mittel {m:0.000} statt 10");
        Ist.Wahr(Math.Abs(sd - 2.5) < 0.02, $"Streuung {sd:0.000} statt 2,5");
    }

    [Pruefung]
    public static void Auswahl_Mischen_und_Ziehen_sind_in_Ordnung()
    {
        var z = new Zufall("auswahl");
        // choices nach Gewichten: ein Gewicht 0 wird nie gezogen, die anderen im Verhältnis
        var zahl = new int[4];
        foreach (int x in z.Choices(new[] { 0, 1, 2, 3 }, new[] { 1.0, 3.0, 0.0, 6.0 }, 100000)) zahl[x]++;
        Ist.Gleich(0, zahl[2], "Gewicht 0 wird nie gezogen");
        Ist.Wahr(Math.Abs(zahl[1] / 100000.0 - 0.3) < 0.01 && Math.Abs(zahl[3] / 100000.0 - 0.6) < 0.01, "Gewichte werden eingehalten");
        // shuffle ergibt eine Umordnung, sample lauter verschiedene Elemente
        var liste = Enumerable.Range(0, 30).ToList();
        z.Shuffle(liste);
        Ist.Gleich(30, liste.Distinct().Count(), "mischen verliert nichts");
        Ist.Wahr(!liste.SequenceEqual(Enumerable.Range(0, 30)), "mischen ändert die Reihenfolge");
        foreach (int groesse in new[] { 10, 60, 5000 })
            foreach (int k in new[] { 0, 1, 5, 7, 9 })
            {
                var s = z.Sample(Enumerable.Range(0, groesse).ToArray(), k);
                Ist.Gleich(k, s.Distinct().Count(), $"sample {k} aus {groesse}: lauter verschiedene");
            }
        Ist.Wirft<ArgumentException>(() => z.Sample(new[] { 1, 2 }, 3), "sample größer als die Menge");
        Ist.Wirft<ArgumentException>(() => z.Choice(Array.Empty<int>()), "choice aus leerer Liste");
        Ist.Wirft<ArgumentException>(() => z.Choices(new[] { 1, 2 }, new[] { 0.0, 0.0 }, 1), "Gewichte mit Summe 0");
        Ist.Wirft<ArgumentException>(() => z.Choices(new[] { 1, 2 }, new[] { 1.0 }, 1), "falsche Zahl Gewichte");
    }

    [Pruefung]
    public static void Ganze_Zahlen_bleiben_im_Bereich()
    {
        var z = new Zufall(8);
        long lo = long.MaxValue, hi = long.MinValue;
        for (int i = 0; i < 50000; i++) { long x = z.RandInt(-3, 3); lo = Math.Min(lo, x); hi = Math.Max(hi, x); }
        Ist.Gleich(-3L, lo, "kleinster Wert"); Ist.Gleich(3L, hi, "größter Wert");
        Ist.Gleich(5L, z.RandInt(5, 5), "ein einziger Wert");
        for (int i = 0; i < 1000; i++) Ist.Wahr(z.RandRange(100, 0, -3) % 3 == 1, "Schritt rückwärts trifft nur 100, 97, ...");
        Ist.Wirft<ArgumentOutOfRangeException>(() => z.RandInt(5, 4), "leerer Bereich");
        Ist.Wirft<ArgumentOutOfRangeException>(() => z.RandRange(0, 10, 0), "Schritt 0");
        Ist.Gleich(0UL, z.GetRandBits(0), "0 Bit");
        for (int k = 1; k <= 64; k++)
            Ist.Wahr(k == 64 || z.GetRandBits(k) < (1UL << k), $"{k} Bit passen in {k} Bit");
        Ist.Wirft<ArgumentOutOfRangeException>(() => z.GetRandBits(65), "65 Bit");
    }

    [Pruefung]
    public static void Startzahlen_Text_Bytes_und_grosse_Zahlen()
    {
        // Text und Bytes ergeben dieselbe Startzahl wie bei Python, negative Zahlen zählen als ihr Betrag
        Ist.Gleich(new Zufall(-7).Random(), new Zufall(7).Random(), "-7 und 7");
        Ist.Gleich(new Zufall("abc").Random(), new Zufall(System.Text.Encoding.UTF8.GetBytes("abc")).Random(), "Text und seine Bytes");
        Ist.Gleich(new Zufall(BigInteger.Pow(2, 70) + 5).Random(), new Zufall(BigInteger.Pow(2, 70) + 5).Random(), "große Zahl");
        Ist.Wahr(new Zufall("a").Random() != new Zufall("b").Random(), "verschiedene Texte, verschiedene Zahlen");
    }
}
