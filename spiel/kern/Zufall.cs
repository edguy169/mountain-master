using System.Numerics;
using System.Security.Cryptography;
using System.Text;

namespace MountainMaster.Kern;

/// <summary>
/// Der eigene Würfel des Spiels (P325). Gegenstück zu verfahren/spiel/zufall.py. Bei gleicher Startzahl liefern beide
/// Zeile für Zeile dieselben Zahlen, Rechenweg und Reihenfolge der Aufrufe sind gleich. Wer eine Zeile hier ändert,
/// ändert sie dort im selben Zug, sonst wird die Probe rot (verfahren/spiel/zufall_probe.py, kern.tests).
///
/// Grundlage ist der Mersenne Twister MT19937. Die Startzahl wird so eingelegt wie bei Python (ganze Zahl über die
/// 32-Bit-Stücke ihres Betrags, Text über die Bytes des Texts plus deren SHA-512), damit die Ergebnisse der alten Proben
/// mit random.Random gleich bleiben. gauss rechnet nur mit +, -, *, / und Wurzel, dazu ein eigener Logarithmus (<see cref="Ln"/>).
/// </summary>
public sealed class Zufall
{
    private const int N = 624;
    private const int M = 397;
    private const uint MatrixA = 0x9908b0dfU;
    private const uint Oben = 0x80000000U;
    private const uint Unten = 0x7fffffffU;

    private const double Ln2 = 0.6931471805599453;
    private const double WurzelHalbe = 0.7071067811865476;
    private const int AtanhGlieder = 18;
    private static readonly double[] Kehrwert = MacheKehrwert();

    private readonly uint[] _mt = new uint[N];
    private int _pos = N;
    private double? _gauss;

    public Zufall(BigInteger start) => Seed(start);
    public Zufall(long start = 0) => Seed(start);
    public Zufall(string start) => Seed(start);
    public Zufall(byte[] start) => Seed(Startzahl(start));

    // ---- Start -------------------------------------------------------------------------------------------------------

    public void Seed(long start) => Seed(new BigInteger(start));

    public void Seed(string start) => Seed(Startzahl(start));

    public void Seed(byte[] start) => Seed(Startzahl(start));

    public void Seed(BigInteger start)
    {
        var key = Stuecke(BigInteger.Abs(start));
        InitDurchFeld(key);
        _gauss = null;
    }

    /// <summary>Text in die ganze Zahl, die als Start dient (UTF-8-Bytes plus SHA-512, als große Zahl gelesen, Byte für Byte von vorn).</summary>
    public static BigInteger Startzahl(string text) => Startzahl(Encoding.UTF8.GetBytes(text));

    /// <summary>Bytes in die ganze Zahl, die als Start dient (die Bytes plus deren SHA-512, als große Zahl gelesen, Byte für Byte von vorn).</summary>
    public static BigInteger Startzahl(byte[] a)
    {
        byte[] h = SHA512.HashData(a);
        byte[] alle = new byte[a.Length + h.Length];
        a.CopyTo(alle, 0);
        h.CopyTo(alle, a.Length);
        return new BigInteger(alle, isUnsigned: true, isBigEndian: true);
    }

    private static uint[] Stuecke(BigInteger betrag)
    {
        byte[] b = betrag.ToByteArray(isUnsigned: true, isBigEndian: false);
        int n = Math.Max(1, (b.Length + 3) / 4);
        var key = new uint[n];
        for (int i = 0; i < b.Length; i++)
            key[i / 4] |= (uint)b[i] << (8 * (i % 4));
        return key;
    }

    private void InitGenrand(uint s)
    {
        _mt[0] = s;
        for (int i = 1; i < N; i++)
            _mt[i] = unchecked(1812433253U * (_mt[i - 1] ^ (_mt[i - 1] >> 30)) + (uint)i);
        _pos = N;
    }

    private void InitDurchFeld(uint[] key)
    {
        InitGenrand(19650218U);
        int i = 1, j = 0;
        int len = key.Length;
        for (int k = Math.Max(N, len); k > 0; k--)
        {
            _mt[i] = unchecked((_mt[i] ^ ((_mt[i - 1] ^ (_mt[i - 1] >> 30)) * 1664525U)) + key[j] + (uint)j);
            i++; j++;
            if (i >= N) { _mt[0] = _mt[N - 1]; i = 1; }
            if (j >= len) j = 0;
        }
        for (int k = N - 1; k > 0; k--)
        {
            _mt[i] = unchecked((_mt[i] ^ ((_mt[i - 1] ^ (_mt[i - 1] >> 30)) * 1566083941U)) - (uint)i);
            i++;
            if (i >= N) { _mt[0] = _mt[N - 1]; i = 1; }
        }
        _mt[0] = 0x80000000U;
        _pos = N;
    }

    // ---- Zustand (für den Spielstand) -----------------------------------------------------------------------------------

    /// <summary>Stand des Würfels. Gegenstück zu zufall.py getstate. Gleiche Form, gleiche Namen.</summary>
    public sealed record ZustandsDaten(
        [property: System.Text.Json.Serialization.JsonPropertyName("art")] string Art,
        [property: System.Text.Json.Serialization.JsonPropertyName("pos")] int Pos,
        [property: System.Text.Json.Serialization.JsonPropertyName("z")] uint[] Z,
        [property: System.Text.Json.Serialization.JsonPropertyName("gauss")] double? Gauss);

    public ZustandsDaten Zustand => new("mt19937", _pos, (uint[])_mt.Clone(), _gauss);

    public void SetzeZustand(ZustandsDaten z)
    {
        if (z.Art != "mt19937" || z.Z is null || z.Z.Length != N || z.Pos < 0 || z.Pos > N)
            throw new InvalidDataException("Würfelstand passt nicht");
        Array.Copy(z.Z, _mt, N);
        _pos = z.Pos;
        _gauss = z.Gauss;
    }

    public Zufall Kopie()
    {
        var k = new Zufall(0);
        k.SetzeZustand(Zustand);
        return k;
    }

    // ---- Grundbausteine -----------------------------------------------------------------------------------------------

    private uint Naechste32()
    {
        if (_pos >= N) Drehe();
        uint r = _mt[_pos++];
        r ^= r >> 11;
        r ^= (r << 7) & 0x9d2c5680U;
        r ^= (r << 15) & 0xefc60000U;
        r ^= r >> 18;
        return r;
    }

    /// <summary>Die nächsten 624 Zahlen. Ohne Verzweigung, das ist bei Zufallsbits viel schneller.</summary>
    private void Drehe()
    {
        var z = _mt; uint y; int kk;
        for (kk = 0; kk < N - M; kk++) { y = (z[kk] & Oben) | (z[kk + 1] & Unten); z[kk] = z[kk + M] ^ (y >> 1) ^ (unchecked(0U - (y & 1U)) & MatrixA); }
        for (; kk < N - 1; kk++) { y = (z[kk] & Oben) | (z[kk + 1] & Unten); z[kk] = z[kk + (M - N)] ^ (y >> 1) ^ (unchecked(0U - (y & 1U)) & MatrixA); }
        y = (z[N - 1] & Oben) | (z[0] & Unten); z[N - 1] = z[M - 1] ^ (y >> 1) ^ (unchecked(0U - (y & 1U)) & MatrixA); _pos = 0;
    }

    /// <summary>Lässt so viele Kommazahlen aus. Danach geht es genauso weiter, als wären sie mit <see cref="Random"/> gezogen worden, nur viel schneller.</summary>
    public void Ueberspringe(int zahlen)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(zahlen);
        for (long n = 2L * zahlen; n > 0;) { if (_pos >= N) Drehe(); int s = (int)Math.Min(N - _pos, n); _pos += s; n -= s; }
    }

    /// <summary>Kommazahl von 0 (eingeschlossen) bis 1 (ausgeschlossen), 53 Bit.</summary>
    public double Random()
    {
        uint a = Naechste32() >> 5;
        uint b = Naechste32() >> 6;
        return (a * 67108864.0 + b) * (1.0 / 9007199254740992.0);
    }

    /// <summary>k Zufallsbits, 0 bis 64. Das erste 32-Bit-Stück ist das niedrigste.</summary>
    public ulong GetRandBits(int k)
    {
        if (k < 0 || k > 64) throw new ArgumentOutOfRangeException(nameof(k));
        if (k == 0) return 0;
        if (k <= 32) return Naechste32() >> (32 - k);
        ulong lo = Naechste32();
        ulong hi = Naechste32() >> (64 - k);
        return lo | (hi << 32);
    }

    // ---- ganze Zahlen ---------------------------------------------------------------------------------------------------

    /// <summary>Gleichverteilt 0 bis n-1 (n ab 1).</summary>
    private ulong Unter(ulong n)
    {
        if (n < 1) throw new ArgumentOutOfRangeException(nameof(n), "Bereich ist leer");
        int k = 64 - BitOperations.LeadingZeroCount(n);
        ulong r = GetRandBits(k);
        while (r >= n) r = GetRandBits(k);
        return r;
    }

    public long RandRange(long stop) => RandRange(0, stop, 1);

    public long RandRange(long start, long stop, long schritt = 1)
    {
        checked
        {
            if (schritt == 1)
            {
                if (stop <= start) throw new ArgumentOutOfRangeException(nameof(stop), "Bereich ist leer");
                return start + (long)Unter((ulong)(stop - start));
            }
            long n;
            if (schritt > 0) n = FloorDiv(stop - start + schritt - 1, schritt);
            else if (schritt < 0) n = FloorDiv(stop - start + schritt + 1, schritt);
            else throw new ArgumentOutOfRangeException(nameof(schritt), "schritt darf nicht 0 sein");
            if (n <= 0) throw new ArgumentOutOfRangeException(nameof(stop), "Bereich ist leer");
            return start + schritt * (long)Unter((ulong)n);
        }
    }

    private static long FloorDiv(long a, long b)
    {
        long q = a / b;
        if ((a % b != 0) && ((a < 0) != (b < 0))) q--;
        return q;
    }

    /// <summary>Ganze Zahl von a bis b, beide eingeschlossen.</summary>
    public long RandInt(long a, long b) => RandRange(a, checked(b + 1));

    // ---- Kommazahlen ----------------------------------------------------------------------------------------------------

    public double Uniform(double a, double b) => a + (b - a) * Random();

    /// <summary>Dreiecksverteilung wie bei Python, mit Mitte (mode) oder ohne (dann genau zwischen low und high).</summary>
    public double Triangular(double low = 0.0, double high = 1.0, double? mode = null)
    {
        double u = Random();
        if (high == low) return low;
        double c = mode is null ? 0.5 : (mode.Value - low) / (high - low);
        if (u > c)
        {
            u = 1.0 - u;
            c = 1.0 - c;
            (low, high) = (high, low);
        }
        return low + (high - low) * Math.Sqrt(u * c);
    }

    /// <summary>Normalverteilung nach Marsaglia (Polarform), je zwei Zahlen aus einem Durchgang, die zweite wird aufgehoben.</summary>
    public double Gauss(double mu = 0.0, double sigma = 1.0)
    {
        double? z = _gauss;
        _gauss = null;
        if (z is null)
        {
            double u, v, s;
            while (true)
            {
                u = 2.0 * Random() - 1.0;
                v = 2.0 * Random() - 1.0;
                s = u * u + v * v;
                if (0.0 < s && s < 1.0) break;
            }
            double f = Math.Sqrt(-2.0 * Ln(s) / s);
            _gauss = v * f;
            z = u * f;
        }
        return mu + z.Value * sigma;
    }

    private static double[] MacheKehrwert()
    {
        var k = new double[AtanhGlieder + 1];
        for (int i = 0; i <= AtanhGlieder; i++) k[i] = 1.0 / (2 * i + 1);
        return k;
    }

    /// <summary>Natürlicher Logarithmus nur mit +, -, *, / und Bitzugriff, in Python identisch (zufall.ln). Nur für x größer 0.</summary>
    public static double Ln(double x)
    {
        if (!(x > 0.0) || double.IsInfinity(x)) throw new ArgumentOutOfRangeException(nameof(x), "ln nur für endliche Zahlen über 0");
        long bits = BitConverter.DoubleToInt64Bits(x);
        int ex = (int)((bits >> 52) & 0x7FF);
        int korrektur = 0;
        if (ex == 0) // sehr kleine Zahl
        {
            x *= 18014398509481984.0; // 2 hoch 54
            bits = BitConverter.DoubleToInt64Bits(x);
            ex = (int)((bits >> 52) & 0x7FF);
            korrektur = -54;
        }
        int e = ex - 1022 + korrektur;
        double m = BitConverter.Int64BitsToDouble((bits & ~(0x7FFL << 52)) | (1022L << 52)); // 0.5 <= m < 1
        if (m < WurzelHalbe)
        {
            m *= 2.0;
            e -= 1;
        }
        double s = (m - 1.0) / (m + 1.0);
        double s2 = s * s;
        double p = Kehrwert[AtanhGlieder];
        for (int k = AtanhGlieder - 1; k >= 0; k--)
            p = p * s2 + Kehrwert[k];
        return e * Ln2 + 2.0 * s * p;
    }

    // ---- Auswahl ----------------------------------------------------------------------------------------------------------

    public T Choice<T>(IReadOnlyList<T> seq)
    {
        if (seq.Count == 0) throw new ArgumentException("Cannot choose from an empty sequence", nameof(seq));
        return seq[(int)Unter((ulong)seq.Count)];
    }

    /// <summary>k mal ziehen mit Zurücklegen, ohne Gewichte gleich wahrscheinlich.</summary>
    public List<T> Choices<T>(IReadOnlyList<T> population, int k = 1)
    {
        double n = population.Count;
        var res = new List<T>(k);
        for (int i = 0; i < k; i++) res.Add(population[(int)(Random() * n)]);
        return res;
    }

    /// <summary>k mal ziehen mit Zurücklegen nach Gewichten (wie random.choices(..., weights=...)).</summary>
    public List<T> Choices<T>(IReadOnlyList<T> population, IReadOnlyList<double> weights, int k = 1)
    {
        if (weights.Count != population.Count) throw new ArgumentException("Die Zahl der Gewichte passt nicht zur Auswahl");
        var cum = new double[weights.Count];
        double summe = 0;
        for (int i = 0; i < cum.Length; i++) { summe += weights[i]; cum[i] = summe; }
        return ChoicesKumuliert(population, cum, k);
    }

    public List<T> ChoicesKumuliert<T>(IReadOnlyList<T> population, IReadOnlyList<double> cumWeights, int k = 1)
    {
        int n = population.Count;
        if (cumWeights.Count != n) throw new ArgumentException("Die Zahl der Gewichte passt nicht zur Auswahl");
        double total = cumWeights[n - 1] + 0.0;
        if (!(total > 0.0) || double.IsInfinity(total)) throw new ArgumentException("Summe der Gewichte muss über 0 und endlich sein");
        int hi = n - 1;
        var res = new List<T>(k);
        for (int i = 0; i < k; i++)
        {
            double x = Random() * total;
            int lo = 0, h = hi;           // bisect_right(cum, x, 0, hi)
            while (lo < h)
            {
                int mid = (lo + h) / 2;
                if (x < cumWeights[mid]) h = mid; else lo = mid + 1;
            }
            res.Add(population[lo]);
        }
        return res;
    }

    public void Shuffle<T>(IList<T> x)
    {
        for (int i = x.Count - 1; i > 0; i--)
        {
            int j = (int)Unter((ulong)(i + 1));
            (x[i], x[j]) = (x[j], x[i]);
        }
    }

    /// <summary>Wie random.sample ohne counts: kleine Mengen über eine Liste, große über die Menge schon gezogener Plätze.</summary>
    public List<T> Sample<T>(IReadOnlyList<T> population, int k)
    {
        int n = population.Count;
        if (k < 0 || k > n) throw new ArgumentException("Mehr gezogen als da ist oder k kleiner 0");
        var result = new List<T>(k);
        long setsize = 21;
        if (k > 5)
        {
            int m = 0;
            long vier = 1;
            while (vier < 3L * k) { vier *= 4; m++; }
            setsize += vier;
        }
        if (n <= setsize)
        {
            var pool = new List<T>(population);
            for (int i = 0; i < k; i++)
            {
                int j = (int)Unter((ulong)(n - i));
                result.Add(pool[j]);
                pool[j] = pool[n - i - 1];
            }
        }
        else
        {
            var gezogen = new HashSet<int>();
            for (int i = 0; i < k; i++)
            {
                int j = (int)Unter((ulong)n);
                while (gezogen.Contains(j)) j = (int)Unter((ulong)n);
                gezogen.Add(j);
                result.Add(population[j]);
            }
        }
        return result;
    }

    // ---- Reihen -------------------------------------------------------------------------------------------------------------

    public double[] Zahlen(int n)
    {
        var a = new double[n];
        for (int i = 0; i < n; i++) a[i] = Random();
        return a;
    }

    public double[] GaussReihe(int n, double mu = 0.0, double sigma = 1.0)
    {
        var a = new double[n];
        for (int i = 0; i < n; i++) a[i] = Gauss(mu, sigma);
        return a;
    }

    public long[] Ganze(long lo, long hi, int n)
    {
        var a = new long[n];
        for (int i = 0; i < n; i++) a[i] = RandInt(lo, hi);
        return a;
    }
}
