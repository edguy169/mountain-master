using System.Buffers.Binary;
using System.IO.Compression;

namespace MountainMaster.Kern.Abenteuer;

/// <summary>Ein Ausschnitt der Karte, in Metern von der Ecke links oben, und wie groß er gezeichnet wird.</summary>
public readonly record struct Kartenausschnitt(double X, double Y, double Breite, double Hoehe, int Px, int Py)
{
    public double MeterJePunkt => Breite / Px;
    /// <summary>Wo ein Punkt der Karte im Bild liegt.</summary>
    public (double X, double Y) Im(double x, double y) => ((x - X) / Breite * Px, (y - Y) / Hoehe * Py);
    /// <summary>Der kleinste Ausschnitt mit dem Seitenverhältnis des Bilds, in den alles hineinpasst, mit etwas Rand.</summary>
    public static Kartenausschnitt Um(double x0, double y0, double x1, double y1, int px, int py, double rand)
    {
        double b = Math.Max(1, x1 - x0) * (1 + 2 * rand), h = Math.Max(1, y1 - y0) * (1 + 2 * rand); if (b / h < (double)px / py) b = h * px / py; else h = b * py / px; return new((x0 + x1) / 2 - b / 2, (y0 + y1) / 2 - h / 2, b, h, px, py);
    }
}

/// <summary>
/// Zeichnet das Gelände eines Abenteuers als Reliefkarte (S8.2): Farbe nach dem Untergrund, Licht von links oben. Wo es keine Kachel gibt, bleibt das Papier stehen.
/// Das Bild hat eine feste Palette, damit es klein bleibt.
/// </summary>
public static class Reliefbild
{
    private const int Stufen = 17, Papier = 255;
    // Eine Farbe je Untergrund, passend zum Papier der Seiten. Die Namen stehen im Kopf jeder Karte
    private static readonly Dictionary<string, int> Farbe = new(StringComparer.Ordinal)
    {
        ["Schnee"] = 0xE9ECEA, ["Blankeis"] = 0xC9DBE2, ["Fels"] = 0x8F8779, ["Geröll"] = 0xB3A78F, ["Sand"] = 0xDCC08A, ["Wald"] = 0x6E8159, ["Gebüsch"] = 0x9BA173, ["Wiese"] = 0xADB37F, ["Acker"] = 0xC6BB83, ["Siedlung"] = 0xA98F84, ["Sumpf"] = 0x7F9478, ["Wasser"] = 0x7E9FB2, ["Schelfeis"] = 0xD6E2E6, ["Packeis"] = 0xCFDDE3,
    };

    public static byte[] Png(Abenteuerkarte k, Kartenausschnitt a)
    {
        int w = a.Px, h = a.Py, n = k.Kachelpunkte + 1; var roh = new byte[(w + 1) * h]; double schritt = a.MeterJePunkt / k.Aufloesung;
        // Ist ein Bildpunkt größer als das Raster, zählt der Höhenunterschied über den ganzen Bildpunkt
        int d = Math.Max(1, (int)Math.Round(schritt)); double licht = 1 / (d * k.Aufloesung) * Math.Clamp(Math.Sqrt(k.Aufloesung * Math.Max(1, schritt) / 100), 1.2, 7); int kx = int.MinValue, ky = 0; Gelaendekachel? t = null;
        for (int y = 0; y < h; y++)
        {
            int zeile = y * (w + 1) + 1; for (int x = 0; x < w; x++)
            {
                int i = (int)Math.Floor(a.X / k.Aufloesung + (x + .5) * schritt), j = (int)Math.Floor(a.Y / k.Aufloesung + (y + .5) * schritt); if (i < 0 || j < 0) { roh[zeile + x] = Papier; continue; }
                int sx = i / k.Kachelpunkte, sy = j / k.Kachelpunkte; if (sx != kx || sy != ky) { (kx, ky) = (sx, sy); t = k.Kachel(sx, sy); } if (t is null) { roh[zeile + x] = Papier; continue; }
                int u = i - sx * k.Kachelpunkte, v = j - sy * k.Kachelpunkte, l = v * n + u, u2 = Math.Min(n - 1, u + d), v2 = Math.Min(n - 1, v + d); int u1 = u2 - d < 0 ? 0 : u2 - d, v1 = v2 - d < 0 ? 0 : v2 - d;
                double hell = ((t.Hoehen[v * n + u2] - t.Hoehen[v * n + u1]) + (t.Hoehen[v2 * n + u] - t.Hoehen[v1 * n + u])) * licht * .7; int s = Math.Clamp((int)Math.Round((Stufen - 1) * (.62 + hell / (1 + Math.Abs(hell)) * .6)), 0, Stufen - 1); roh[zeile + x] = (byte)(Math.Min((int)t.Boden[l], 13) * Stufen + s);
            }
        }
        return Schreibe(w, h, roh, Palette(k.Bodenarten));
    }

    // ---- Rand ------------------------------------------------------------------------------------------------------------------------------------------------

    /// <summary>
    /// Wie deckend das Gelände an jeder Stelle ist. Am Rand der Kacheln läuft es weich ins Papier aus, ohne ihre Ecken und Stufen (Nachtrag zu S8.2). Gröber als das Bild, die Seite legt es als Maske darüber.
    /// </summary>
    /// <returns>Leer, wenn der ganze Ausschnitt Gelände hat.</returns>
    public static byte[] Rand(Abenteuerkarte k, Kartenausschnitt a) { var (roh, w, h) = Deckend(k, a); return roh.Length == 0 ? roh : Schreibe(w, h, roh, new byte[768], Enumerable.Range(0, 256).Select(i => (byte)i).ToArray()); }

    /// <summary>Die Werte dazu, 0 bis 255, je Zeile ein Byte davor.</summary>
    public static (byte[] Roh, int W, int H) Deckend(Abenteuerkarte k, Kartenausschnitt a)
    {
        double kachel = k.Kachelpunkte * k.Aufloesung; int grob = Math.Clamp((int)Math.Round(kachel / a.MeterJePunkt / 16), 2, 8), w = (a.Px + grob - 1) / grob, h = (a.Py + grob - 1) / grob; double meter = a.MeterJePunkt * grob, gross = kachel / meter; int r = Math.Clamp((int)Math.Round(gross * .85), 1, 40), m = 3 * r + 2, W = w + 2 * m, H = h + 2 * m;
        var weg = new double[W * H]; var da = new double[W * H]; bool ganz = true; for (int y = 0; y < H; y++) for (int x = 0; x < W; x++) { bool ist = k.HatKachel((int)Math.Floor((a.X + (x - m + .5) * meter) / kachel), (int)Math.Floor((a.Y + (y - m + .5) * meter) / kachel)); (weg[y * W + x], da[y * W + x]) = ist ? (1e12, 1) : (0, 0); ganz &= ist; }
        if (ganz) return (Array.Empty<byte>(), w, h);
        // Wie viel Gelände rundherum liegt. Über mehr als eine Kachel verwischt, werden aus Stufen gerade Linien
        for (int i = 0; i < 3; i++) Verwische(da, W, H, r); Abstand(weg, W, H);
        // Schmale Streifen wie am Amazonas sollen in der Mitte trotzdem deckend sein, also zählt, was an der Route üblich ist
        var route = new List<double>(); for (int i = 0; i <= 200; i++) { var (x, y) = k.Lage(k.LaengeKm * i / 200); int u = (int)((x - a.X) / meter) + m, v = (int)((y - a.Y) / meter) + m; if (u >= 0 && v >= 0 && u < W && v < H) route.Add(da[v * W + u]); } route.Sort(); double oben = Math.Min(.93, route.Count == 0 ? 1 : route[route.Count / 4]), unten = oben * .7;
        double Weich(double x) { x = Math.Clamp(x, 0, 1); return x * x * (3 - 2 * x); }
        var roh = new byte[(w + 1) * h]; for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) { int i = (y + m) * W + x + m; roh[y * (w + 1) + 1 + x] = (byte)Math.Round(255 * Weich((da[i] - unten) / (oben - unten)) * Weich((Math.Sqrt(weg[i]) - .7) / (gross * .4))); }
        return (roh, w, h);
    }

    /// <summary>Quadrat des Abstands zur nächsten 0, erst je Spalte, dann je Zeile.</summary>
    private static void Abstand(double[] f, int w, int h)
    {
        void Eine(int start, int schritt, int n)
        {
            var g = new double[n]; for (int i = 0; i < n; i++) g[i] = f[start + i * schritt]; var v = new int[n]; var z = new double[n + 1]; int k = 0; (z[0], z[1]) = (double.NegativeInfinity, double.PositiveInfinity);
            for (int q = 1; q < n; q++) { double s; while (true) { int p = v[k]; s = (g[q] + (double)q * q - g[p] - (double)p * p) / (2.0 * (q - p)); if (s > z[k] || k == 0) break; k--; } if (s <= z[k]) { v[k] = q; z[k + 1] = double.PositiveInfinity; continue; } k++; (v[k], z[k], z[k + 1]) = (q, s, double.PositiveInfinity); }
            k = 0; for (int q = 0; q < n; q++) { while (z[k + 1] < q) k++; f[start + q * schritt] = g[v[k]] + (double)(q - v[k]) * (q - v[k]); }
        }
        for (int x = 0; x < w; x++) Eine(x, w, h); for (int y = 0; y < h; y++) Eine(y * w, 1, w);
    }

    private static void Verwische(double[] f, int w, int h, int r)
    {
        void Eine(int start, int schritt, int n) { var g = new double[n]; for (int i = 0; i < n; i++) g[i] = f[start + i * schritt]; double s = 0; for (int i = -r; i <= r; i++) s += g[Math.Clamp(i, 0, n - 1)]; for (int i = 0; i < n; i++) { f[start + i * schritt] = s / (2 * r + 1); s += g[Math.Min(n - 1, i + r + 1)] - g[Math.Max(0, i - r)]; } }
        for (int x = 0; x < w; x++) Eine(x, w, h); for (int y = 0; y < h; y++) Eine(y * w, 1, w);
    }

    private static byte[] Palette(IReadOnlyList<string> arten)
    {
        var p = new byte[768]; for (int b = 0; b < Math.Min(14, arten.Count); b++)
        {
            int f = Farbe.GetValueOrDefault(arten[b], 0xB3A78F); for (int s = 0; s < Stufen; s++) for (int c = 0; c < 3; c++) { double v = f >> (16 - 8 * c) & 255, hell = s / (Stufen - 1.0) / .62; p[(b * Stufen + s) * 3 + c] = (byte)Math.Clamp(hell <= 1 ? v * (.42 + .58 * hell) + (1 - hell) * (c == 2 ? 14 : 4) : v + (255 - v) * (hell - 1) * .9, 0, 255); }
        }
        (p[765], p[766], p[767]) = (0xE0, 0xD7, 0xC3); return p;
    }

    private static byte[] Schreibe(int w, int h, byte[] zeilen, byte[] palette, byte[]? deckend = null)
    {
        var aus = new MemoryStream(); aus.Write(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 }); var kopf = new byte[13]; BinaryPrimitives.WriteInt32BigEndian(kopf, w); BinaryPrimitives.WriteInt32BigEndian(kopf.AsSpan(4), h); (kopf[8], kopf[9]) = (8, 3);
        var z = new MemoryStream(); using (var s = new ZLibStream(z, CompressionLevel.Fastest, true)) s.Write(zeilen); Block(aus, "IHDR"u8, kopf); Block(aus, "PLTE"u8, palette); if (deckend is not null) Block(aus, "tRNS"u8, deckend); Block(aus, "IDAT"u8, z.ToArray()); Block(aus, "IEND"u8, Array.Empty<byte>()); return aus.ToArray();
    }
    private static void Block(Stream s, ReadOnlySpan<byte> art, byte[] inhalt)
    {
        var l = new byte[4]; BinaryPrimitives.WriteInt32BigEndian(l, inhalt.Length); s.Write(l); s.Write(art); s.Write(inhalt); uint c = Summe(Summe(uint.MaxValue, art), inhalt) ^ uint.MaxValue; BinaryPrimitives.WriteUInt32BigEndian(l, c); s.Write(l);
    }
    private static readonly uint[] Tafel = Enumerable.Range(0, 256).Select(i => { uint c = (uint)i; for (int k = 0; k < 8; k++) c = (c & 1) != 0 ? 0xEDB88320 ^ c >> 1 : c >> 1; return c; }).ToArray();
    private static uint Summe(uint c, ReadOnlySpan<byte> d) { foreach (byte b in d) c = Tafel[(c ^ b) & 255] ^ c >> 8; return c; }
}
