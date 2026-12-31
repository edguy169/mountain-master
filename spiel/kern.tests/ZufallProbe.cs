using System.Buffers.Binary;
using System.Numerics;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Nodes;
using MountainMaster.Kern;

namespace MountainMaster.Tests;

/// <summary>
/// Die Würfelprobe in C#. Gegenstück zu verfahren/spiel/zufall_probe.py: gleiche Aufrufe, gleiche Startzahlen, gleiche Form des Ergebnisses.
/// Je Aufruf 100.000 Würfe, das Ergebnis ist der SHA-256 über alle Werte (je 8 Byte, little endian) und die ersten Werte im Klartext.
/// </summary>
public sealed class ZufallProbe : IProbe
{
    public const int Wuerfe = 100000;
    public string Name => "zufall";
    public string Grenze => "test";
    public string PythonSkript => "verfahren/spiel/zufall_probe.py";
    public string Referenz => "zufall_referenz.json";

    private static readonly long[] Teile = Enumerable.Range(100, 17).Select(x => (long)x).ToArray();
    private static readonly double[] Gewichte = { 5, 1, 0.5, 9, 2.25, 0 };
    private sealed record Spec(string Name, char Art, Action<Zufall, List<object>> F);

    private static List<long> Gemischt(Zufall z, int n)
    {
        var x = Enumerable.Range(0, n).Select(i => (long)i).ToList();
        z.Shuffle(x);
        return x;
    }

    private static readonly Spec[] Aufrufe =
    {
        new("random", 'd', (z, o) => o.Add(z.Random())),
        new("uniform", 'd', (z, o) => o.Add(z.Uniform(-3.5, 12.25))),
        new("triangular_mit_mitte", 'd', (z, o) => o.Add(z.Triangular(-2.0, 9.0, 1.5))),
        new("triangular_ohne_mitte", 'd', (z, o) => o.Add(z.Triangular(0.25, 4.0))),
        new("randint_klein", 'q', (z, o) => o.Add(z.RandInt(-10, 1000))),
        new("randint_gross", 'q', (z, o) => o.Add(z.RandInt(1, 1_000_000_000_000L))),
        new("randrange_zweierpotenz", 'q', (z, o) => o.Add(z.RandRange(1L << 40))),
        new("randrange_schritt", 'q', (z, o) => o.Add(z.RandRange(3, 1000, 7))),
        new("randrange_rueckwaerts", 'q', (z, o) => o.Add(z.RandRange(100, 0, -3))),
        new("getrandbits_17", 'q', (z, o) => o.Add((long)z.GetRandBits(17))),
        new("getrandbits_33", 'q', (z, o) => o.Add((long)z.GetRandBits(33))),
        new("getrandbits_64", 'Q', (z, o) => o.Add(z.GetRandBits(64))),
        new("gauss_standard", 'd', (z, o) => o.Add(z.Gauss())),
        new("gauss_10_2_5", 'd', (z, o) => o.Add(z.Gauss(10, 2.5))),
        new("choice", 'q', (z, o) => o.Add(z.Choice(Teile))),
        new("choices_gewichte", 'q', (z, o) => { foreach (long x in z.Choices(new long[] { 0, 1, 2, 3, 4, 5 }, Gewichte, 3)) o.Add(x); }),
        new("choices_gleich", 'q', (z, o) => { foreach (long x in z.Choices(new long[] { 0, 1, 2, 3, 4, 5, 6 }, 2)) o.Add(x); }),
        new("sample_klein", 'q', (z, o) => { foreach (long x in z.Sample(Enumerable.Range(0, 50).Select(i => (long)i).ToArray(), 7)) o.Add(x); }),
        new("sample_gross", 'q', (z, o) => { foreach (long x in z.Sample(Enumerable.Range(0, 1000).Select(i => (long)i).ToArray(), 6)) o.Add(x); }),
        new("shuffle", 'q', (z, o) => { foreach (long x in Gemischt(z, 20)) o.Add(x); }),
    };

    private static readonly object[] Starts = { 0, 1, 42, -7, 2147483648L, 4294967296L, BigInteger.Pow(2, 70) + 5, "Müller|Ströme 1963", "x", "Everest|Südsattel|1963-05-01|3", new byte[] { (byte)'B', (byte)'y', (byte)'t', (byte)'e', (byte)'s' } };
    private static readonly double[] LnWerte = { double.Epsilon, 1e-300, 1e-10, 0.1, 0.5, 0.7071067811865476, 0.9999999999999999, 1.0, 1.0000000000000002, 1.5, 2.0, 10.0, 12345.678, 1e300, double.MaxValue };

    public static string BitsD(double x)
    {
        Span<byte> b = stackalloc byte[8];
        BinaryPrimitives.WriteInt64LittleEndian(b, BitConverter.DoubleToInt64Bits(x));
        return Convert.ToHexStringLower(b);
    }

    public JsonObject Lauf(bool voll)
    {
        var aufrufe = new JsonArray();
        foreach (var spec in Aufrufe) aufrufe.Add(LaufAufruf(spec, voll));
        var (zustand, _) = LaufZustand();
        return new JsonObject { ["aufrufe"] = aufrufe, ["start"] = LaufStart(), ["zustand"] = zustand, ["ln"] = new JsonArray(LnWerte.Select(x => (JsonNode?)JsonValue.Create(BitsD(Zufall.Ln(x)))).ToArray()) };
    }

    private static JsonNode LaufAufruf(Spec spec, bool voll)
    {
        var z = new Zufall($"probe|{spec.Name}");
        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        int k = voll ? 200 : 8;
        var erste = new JsonArray();
        var puffer = new List<object>(32);
        Span<byte> acht = stackalloc byte[8];
        long werte = 0;
        for (int i = 0; i < Wuerfe; i++)
        {
            puffer.Clear();
            spec.F(z, puffer);
            foreach (object w in puffer)
            {
                switch (spec.Art)
                {
                    case 'd': BinaryPrimitives.WriteInt64LittleEndian(acht, BitConverter.DoubleToInt64Bits((double)w)); break;
                    case 'q': BinaryPrimitives.WriteInt64LittleEndian(acht, (long)w); break;
                    default: BinaryPrimitives.WriteUInt64LittleEndian(acht, (ulong)w); break;
                }
                hash.AppendData(acht);
                if (werte < k) erste.Add(spec.Art == 'd' ? BitsD((double)w) : Convert.ToString(w, System.Globalization.CultureInfo.InvariantCulture));
                werte++;
            }
        }
        return new JsonObject
        {
            ["name"] = spec.Name, ["art"] = spec.Art.ToString(), ["wuerfe"] = Wuerfe, ["werte"] = werte,
            ["sha256"] = Convert.ToHexStringLower(hash.GetHashAndReset()), ["erste"] = erste,
        };
    }

    private static JsonArray LaufStart()
    {
        var r = new JsonArray();
        foreach (object s in Starts)
        {
            Zufall z;
            string anzeige;
            BigInteger zahl;
            switch (s)
            {
                case int i: z = new Zufall(i); anzeige = "int:" + i; zahl = BigInteger.Abs(i); break;
                case long l: z = new Zufall(l); anzeige = "int:" + l; zahl = BigInteger.Abs(l); break;
                case BigInteger b: z = new Zufall(b); anzeige = "int:" + b; zahl = BigInteger.Abs(b); break;
                case string t: z = new Zufall(t); anzeige = "text:" + t; zahl = Zufall.Startzahl(t); break;
                case byte[] by: z = new Zufall(by); anzeige = "bytes:" + Encoding.UTF8.GetString(by); zahl = Zufall.Startzahl(by); break;
                default: throw new InvalidOperationException();
            }
            var rnd = new JsonArray(Enumerable.Range(0, 5).Select(_ => (JsonNode?)JsonValue.Create(BitsD(z.Random()))).ToArray());
            var b32 = new JsonArray(Enumerable.Range(0, 3).Select(_ => (JsonNode?)JsonValue.Create((long)z.GetRandBits(32))).ToArray());
            var g = new JsonArray(Enumerable.Range(0, 3).Select(_ => (JsonNode?)JsonValue.Create(BitsD(z.Gauss()))).ToArray());
            r.Add(new JsonObject { ["start"] = anzeige, ["startzahl"] = zahl.ToString(), ["random"] = rnd, ["bits32"] = b32, ["gauss"] = g });
        }
        return r;
    }

    public static string ZustandText(Zufall.ZustandsDaten s)
    {
        string g = s.Gauss is null ? "keiner" : BitsD(s.Gauss.Value);
        return $"{s.Art}|{s.Pos}|{string.Join(",", s.Z)}|{g}";
    }

    private static (JsonObject Ergebnis, Zufall.ZustandsDaten Stand) LaufZustand()
    {
        var z = new Zufall(7);
        for (int i = 0; i < 1001; i++) z.Gauss();
        var s = z.Zustand;
        var z2 = new Zufall(0);
        z2.SetzeZustand(s);
        var teile = new List<string>();
        for (int i = 0; i < 50; i++) teile.Add("\"" + BitsD(z.Gauss()) + "\"");
        for (int i = 0; i < 50; i++) teile.Add(z.RandInt(1, 6).ToString());
        var teile2 = new List<string>();
        for (int i = 0; i < 50; i++) teile2.Add("\"" + BitsD(z2.Gauss()) + "\"");
        for (int i = 0; i < 50; i++) teile2.Add(z2.RandInt(1, 6).ToString());
        if (!teile.SequenceEqual(teile2)) throw new PruefungFehlt("Zustand laden ergibt nicht dieselben Zahlen");
        string danach = "[" + string.Join(", ", teile) + "]";
        var erg = new JsonObject
        {
            ["sha256"] = Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(ZustandText(s)))),
            ["gauss_aufgehoben"] = s.Gauss is not null,
            ["danach_sha256"] = Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(danach))),
            ["erste"] = new JsonArray(teile.Take(3).Select(t => (JsonNode?)JsonValue.Create(t.Trim('"'))).ToArray()),
        };
        return (erg, s);
    }
}
