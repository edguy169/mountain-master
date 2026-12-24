using System.Buffers.Binary;
using System.IO.Compression;
using System.Text.Json;

namespace MountainMaster.Kern;

/// <summary>
/// Gepackte Kartendateien seit Schritt 4c (FORMAT.md am Ende), gleich wie verfahren/packung.py.
/// felder.mmf und nachbarn.mmn sind gzip, darin stehen die Werte in Byteebenen (erst alle niedrigsten Bytes, dann die nächsten).
/// Entpackt kommen genau die Bytes des alten felder.bin und nachbarn.bin heraus, der Rest des Kerns bleibt gleich.
/// </summary>
public static class Packung
{
    public static byte[] Entpacke(byte[] gz)
    {
        using var ein = new GZipStream(new MemoryStream(gz), CompressionMode.Decompress);
        using var aus = new MemoryStream();
        ein.CopyTo(aus);
        return aus.ToArray();
    }

    private static int Groesse(string? typ) => typ switch { "u1" => 1, "u2" => 2, "i2" => 2, "u4" => 4, "f4" => 4, _ => 0 };

    private static bool Kennung(byte[] d, string k) => d.Length >= 8 && d[0] == k[0] && d[1] == k[1] && d[2] == k[2] && d[3] == k[3];

    /// <summary>felder.mmf zu den Bytes des alten felder.bin. kopf ist felder.json. null, wenn die Datei nicht passt.</summary>
    public static byte[]? FelderAus(byte[] gz, JsonElement kopf)
    {
        byte[] d = Entpacke(gz);
        if (!Kennung(d, "MMF1")) return null;
        int n = BinaryPrimitives.ReadInt32LittleEndian(d.AsSpan(4));
        if (!kopf.TryGetProperty("spalten", out var sp) || sp.ValueKind != JsonValueKind.Array) return null;
        long gesamt = 0;
        foreach (var c in sp.EnumerateArray())
        {
            int k = Groesse(c.GetProperty("typ").GetString());
            gesamt = Math.Max(gesamt, c.GetProperty("von").GetInt64() + (long)n * k);
        }
        var aus = new byte[gesamt];
        long o = 8;
        foreach (var c in sp.EnumerateArray())
        {
            int k = Groesse(c.GetProperty("typ").GetString());
            long von = c.GetProperty("von").GetInt64();
            if (k == 0 || o + (long)n * k > d.Length) return null;
            for (int e = 0; e < k; e++)
            {
                long q = o + (long)e * n;
                for (int i = 0; i < n; i++) aus[von + (long)i * k + e] = d[q + i];
            }
            o += (long)n * k;
        }
        return aus;
    }

    internal static uint Ebene32(byte[] d, int o, int n, int i) =>
        (uint)(d[o + i] | d[o + n + i] << 8 | d[o + 2 * n + i] << 16 | d[o + 3 * n + i] << 24);

    private static ushort Ebene16(byte[] d, int o, int n, int i) => (ushort)(d[o + i] | d[o + n + i] << 8);

    /// <summary>nachbarn.mmn zu den Bytes des alten nachbarn.bin (je Paar 12 Byte). null, wenn die Datei nicht passt.</summary>
    public static byte[]? NachbarnAus(byte[] gz)
    {
        byte[] d = Entpacke(gz);
        if (!Kennung(d, "MMN1")) return null;
        int m = BinaryPrimitives.ReadInt32LittleEndian(d.AsSpan(4));
        if (8L + 12L * m > d.Length) return null;
        var aus = new byte[12L * m];
        var s = aus.AsSpan();
        int oa = 8, ob = 8 + 4 * m, ol = 8 + 8 * m, oz = 8 + 10 * m;
        uint a = 0;
        for (int i = 0; i < m; i++)
        {
            a += Ebene32(d, oa, m, i);                       // Feld a als Abstand zum vorigen Paar
            uint b = a + Ebene32(d, ob, m, i);               // Feld b als Abstand zu a
            ushort l = Ebene16(d, ol, m, i);
            uint z = Ebene16(d, oz, m, i);
            short dz = (short)((int)(z >> 1) ^ -(int)(z & 1)); // ohne Vorzeichen gespeichert: 0, -1, 1, -2 ... als 0, 1, 2, 3 ...
            BinaryPrimitives.WriteUInt32LittleEndian(s.Slice(12 * i), a);
            BinaryPrimitives.WriteUInt32LittleEndian(s.Slice(12 * i + 4), b);
            BinaryPrimitives.WriteUInt16LittleEndian(s.Slice(12 * i + 8), l);
            BinaryPrimitives.WriteInt16LittleEndian(s.Slice(12 * i + 10), dz);
        }
        return aus;
    }

    /// <summary>
    /// Ganzzahlige Höhen einer Kachel (MMK1 oder MMK2), dazu Grundhöhe und Schritt. Die Feldkarte dahinter wird nicht ausgepackt.
    /// Eine Kachel der Art 1 braucht die Höhen der Kachel darüber (X/2, Y/2): deren Ausschnitt wird verdoppelt, gespeichert ist nur, was dazukommt.
    /// </summary>
    public static (int[] Hoehen, double Grund, double Schritt) KachelHoehen(byte[] gepackt, int soll, int[]? eltern, int x, int y)
    {
        using var strom = new GZipStream(new MemoryStream(gepackt, false), CompressionMode.Decompress);
        var kopf = new byte[16];
        strom.ReadExactly(kopf);
        int n = BitConverter.ToUInt16(kopf, 4), art = BitConverter.ToUInt16(kopf, 6);
        bool eins = kopf.AsSpan(0, 4).SequenceEqual("MMK1"u8), zwei = kopf.AsSpan(0, 4).SequenceEqual("MMK2"u8);
        if (!(eins || zwei) || n != soll) throw new InvalidDataException("MMK2");
        double grund = BitConverter.ToSingle(kopf, 8), schritt = BitConverter.ToSingle(kopf, 12);
        int m = n * n;
        var roh = new byte[m * 2];
        strom.ReadExactly(roh);
        var q = new int[m];
        int Wert(int i) => eins ? roh[2 * i] | roh[2 * i + 1] << 8 : roh[i] | roh[m + i] << 8;
        if (eins || art == 0)
        {
            ushort spalte = 0;
            for (int j = 0; j < n; j++)
            {
                spalte = unchecked((ushort)(spalte + Wert(j * n)));     // erste Säule läuft von oben nach unten auf
                ushort w = spalte;
                q[j * n] = w;
                for (int i = 1; i < n; i++) { w = unchecked((ushort)(w + Wert(j * n + i))); q[j * n + i] = w; }
            }
            return (q, grund, schritt);
        }
        if (eltern is null || eltern.Length != m) throw new InvalidDataException("Elternkachel");
        int h = (n - 1) / 2, x0 = (x & 1) * h, y0 = (y & 1) * h;
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++)
            {
                int a = (y0 + j / 2) * n + x0 + i / 2, ri = i & 1, ru = (j & 1) * n;
                int grob = ri == 0 && ru == 0 ? eltern[a] : ri == 0 ? (eltern[a] + eltern[a + ru] + 1) >> 1 : ru == 0 ? (eltern[a] + eltern[a + 1] + 1) >> 1
                    : (eltern[a] + eltern[a + 1] + eltern[a + ru] + eltern[a + ru + 1] + 2) >> 2;
                int u = Wert(j * n + i);
                q[j * n + i] = grob + ((u >> 1) ^ -(u & 1));
            }
        return (q, grund, schritt);
    }
}
