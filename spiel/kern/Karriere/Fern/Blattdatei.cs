using System.IO.Compression;
using System.Runtime.InteropServices;
using System.Text;

namespace MountainMaster.Kern.Karriere.Fern;

/// <summary>
/// Ein Etappenblatt als Datei: vier Zeichen MMEB, das Format, ein kurzer Kopf im Klartext und dahinter alles andere gepackt. Je Angabe stehen alle Felder hintereinander, das packt am besten. Kein Wert wird gerundet.
/// </summary>
public static class Blattdatei
{
    public const string Endung = ".mmeb";
    private static readonly byte[] Marke = "MMEB"u8.ToArray();

    /// <summary>Was vorn in der Datei steht, damit man beim Start weiß, zu welcher Karte sie gehört.</summary>
    public sealed record Kopf(string Ordner, string Name, int Kartenversion, int KartenN, string[] Ziele, string Kartenstand);

    // ---- Schreiben -------------------------------------------------------------------------------------------------------------------------------

    public static byte[] Schreibe(Etappenblatt b)
    {
        using var aus = new MemoryStream(); aus.Write(Marke); using (var k = new BinaryWriter(aus, Encoding.UTF8, true))
        {
            k.Write(Etappenblatt.Format); k.Write(b.Ordner); k.Write(b.Name); k.Write(b.Kartenversion); k.Write(b.KartenN); Texte(k, b.Routen.Select(r => r.Ziel).Concat(b.Linien.Select(l => l.Ziel)).Distinct().OrderBy(z => z, StringComparer.Ordinal).ToArray()); k.Write(b.Kartenstand);
        }
        // Zwei Teile: das Blatt selbst und die Einblicke, die nur jemand auspackt, der neue Linien plant
        byte[] blatt = Gepackt(w => Rest(w, b)), blicke = Gepackt(w => Blicke(w, b.Einblicke)); using (var k = new BinaryWriter(aus, Encoding.UTF8, true)) k.Write(blatt.Length); aus.Write(blatt); aus.Write(blicke); return aus.ToArray();
    }
    private static byte[] Gepackt(Action<BinaryWriter> tun) { using var m = new MemoryStream(); using (var z = new BrotliStream(m, CompressionLevel.SmallestSize, true)) using (var w = new BinaryWriter(z, Encoding.UTF8)) tun(w); return m.ToArray(); }
    private static BinaryReader Offen(byte[] datei, int ab, int lang) => new(new BufferedStream(new BrotliStream(new MemoryStream(datei, ab, lang), CompressionMode.Decompress), 1 << 16), Encoding.UTF8);

    private static void Blicke(BinaryWriter w, Einblick[] l)
    {
        w.Write(l.Length); int von = 0, linie = 0; foreach (var e in l) { w.Write7BitEncodedInt(e.Route - von); von = e.Route; } foreach (var e in l) { int d = e.Linie - linie; w.Write7BitEncodedInt(d << 1 ^ d >> 31); linie = e.Linie; }
        foreach (var e in l) w.Write((byte)Math.Round(e.Direkt * 240)); foreach (var e in l) w.Write((byte)Math.Round(e.Sichtbar * 240));          // auf ein Viertelprozent genau
    }
    private static Einblick[] Blicke(BinaryReader r)
    {
        int m = r.ReadInt32(); var vonR = new int[m]; var zuL = new int[m]; for (int i = 0, x = 0; i < m; i++) vonR[i] = x += r.Read7BitEncodedInt(); for (int i = 0, x = 0; i < m; i++) { int d = r.Read7BitEncodedInt(); zuL[i] = x += (int)((uint)d >> 1) ^ -(d & 1); }
        var direkt = Genau(r, m); var sieht = Genau(r, m); var blicke = new Einblick[m]; for (int i = 0; i < m; i++) blicke[i] = new Einblick(vonR[i], zuL[i], direkt[i] / 240f, sieht[i] / 240f); return blicke;
    }

    private static void Rest(BinaryWriter w, Etappenblatt b)
    {
        w.Write(b.Stueck); w.Write(b.Nr); w.Write(b.Suedhalbkugel); w.Write(b.HauptwindGrad); w.Write(b.Baumgrenze); w.Write(b.Schneegrenze); w.Write(b.N); w.Write(b.Hangfelder);
        Steigend(w, b.AufKarte.Take(b.N - b.Hangfelder).ToArray()); foreach (var (name, typ) in Massiv.Pflichtspalten) Spalte(w, b.Spalten[name], typ); w.Write(b.Schutz); Steigend(w, b.WandEnden);
        w.Write(b.Verzeichnis.Count); foreach (var (n, l) in b.Verzeichnis.OrderBy(p => p.Key, StringComparer.Ordinal)) { w.Write(n); Texte(w, l); }
        w.Write(b.Nachbarn.Length); uint a = 0; foreach (var p in b.Nachbarn) { w.Write7BitEncodedInt((int)(p.A - a)); a = p.A; } foreach (var p in b.Nachbarn) w.Write7BitEncodedInt((int)(p.B - p.A)); foreach (var p in b.Nachbarn) w.Write(p.L); foreach (var p in b.Nachbarn) w.Write(p.Dz);
        w.Write(b.Routen.Length);
        foreach (var r in b.Routen)
        {
            w.Write(r.Id); w.Write(r.Ziel); w.Write(r.Name); Vielleicht(w, r.Jahr); w.Write((sbyte)(r.Vor1963 is bool v ? v ? 1 : 0 : -1)); Text(w, r.Erstbegeher); w.Write(r.Versuch); w.Write(r.LeichtesterWeg); Text(w, r.Grad); w.Write((byte)r.WertFels); w.Write((byte)r.WertEis); w.Write(r.Stufe); Text(w, r.Wand);
            w.Write(r.LaengeM); w.Write(r.Hoehenmeter); w.Write(r.OhneLinie); Text(w, r.GleichWie); w.Write(r.Wichtig); Text(w, r.Folgt); Vielleicht(w, r.RangBis1962); w.Write((sbyte)(r.FreiBis1962 is bool f ? f ? 1 : 0 : -1)); Kette(w, r.Felder);
            w.Write((ushort)r.Abschnitte.Length); foreach (var x in r.Abschnitte) { w.Write(x.Name); w.Write(x.Von); w.Write(x.Bis); w.Write(x.Baustein); w.Write((byte)x.Fels); w.Write((byte)x.Eis); w.Write((byte)x.Haken); w.Write((byte)((x.Markant ? 1 : 0) | (x.Fixseile ? 2 : 0))); w.Write(x.FelderVon); w.Write(x.FelderBis); w.Write(x.Abseilen); w.Write(x.HoeheM); }
        }
        w.Write(b.Orte.Length); foreach (var o in b.Orte) { w.Write(o.Art); w.Write(o.Name); w.Write(o.X); w.Write(o.Y); w.Write(o.Z); w.Write(o.Feld); Vielleicht(w, o.Baujahr); Vielleicht(w, o.Lager); Text(w, o.Dienst); Text(w, o.Unterkunft); Text(w, o.NebengipfelVon); Vielleicht(w, o.Abriss); }
        w.Write(b.Linien.Length); foreach (var l in b.Linien) { w.Write(l.Id); w.Write(l.Ziel); Kette(w, l.Felder); w.Write((byte)l.Fels); w.Write((byte)l.Eis); w.Write((byte)l.Gefahr); w.Write(l.LaengeM); w.Write(l.Hoehenmeter); w.Write(l.Stunden); w.Write(l.InDerWand); w.Write(l.Von); w.Write(l.Nach); }
        // Die Pendel stehen ganz hinten und nur, wenn es welche gibt. So bleiben ältere Blätter lesbar
        var pendel = b.Routen.SelectMany((r, i) => r.Pendel.Select(p => (Route: i, P: p))).ToArray(); if (pendel.Length == 0 && b.Obenauf.Count == 0) return; w.Write(pendel.Length); foreach (var (r, p) in pendel) { w.Write(r); w.Write(p.Glied); Text(w, p.Name); w.Write(p.SeitlichM); w.Write(p.TieferM); }
        // Dahinter, wie es vom Ende der Route auf den Gipfel geht (FIX-13)
        if (b.Obenauf.Count == 0) return; w.Write(b.Obenauf.Count); foreach (var (id, s) in b.Obenauf.OrderBy(p => p.Key, StringComparer.Ordinal)) { w.Write(id); w.Write(s?.Ort ?? -1); Kette(w, s?.Felder ?? Array.Empty<int>()); }
    }

    private static void Texte(BinaryWriter w, string[] l) { w.Write(l.Length); foreach (string s in l) w.Write(s); }
    private static void Text(BinaryWriter w, string? s) { w.Write(s is not null); if (s is not null) w.Write(s); }
    private static void Vielleicht(BinaryWriter w, int? x) { w.Write(x is not null); if (x is int i) w.Write(i); }
    private static void Steigend(BinaryWriter w, int[] l) { w.Write(l.Length); int v = 0; foreach (int x in l) { w.Write7BitEncodedInt(x - v); v = x; } }
    /// <summary>Eine Kette springt meist nur wenig, deshalb der Abstand mit Vorzeichen.</summary>
    private static void Kette(BinaryWriter w, int[] l) { w.Write(l.Length); int v = 0; foreach (int x in l) { int d = x - v; w.Write7BitEncodedInt(d << 1 ^ d >> 31); v = x; } }

    // Mehrere Byte je Wert stehen als Ebenen, erst alle unteren Bytes, dann die nächsten
    private static void Spalte(BinaryWriter w, Array a, string typ)
    {
        var roh = typ switch { "f4" => MemoryMarshal.AsBytes((float[])a), "u4" => MemoryMarshal.AsBytes((uint[])a), "u2" => MemoryMarshal.AsBytes((ushort[])a), _ => (byte[])a }; int g = typ[1] - '0', n = a.Length; if (g == 1) { w.Write(roh); return; }
        var e = new byte[roh.Length]; for (int k = 0; k < g; k++) for (int i = 0; i < n; i++) e[k * n + i] = roh[i * g + k]; w.Write(e);
    }

    // ---- Lesen ---------------------------------------------------------------------------------------------------------------------------------------

    private static BinaryReader Vorn(byte[] datei, out Kopf kopf)
    {
        if (datei.Length < 8 || !datei.AsSpan(0, 4).SequenceEqual(Marke)) throw new InvalidDataException("MMEB"); var r = new BinaryReader(new MemoryStream(datei, 4, datei.Length - 4), Encoding.UTF8); int f = r.ReadInt32(); if (f != Etappenblatt.Format) throw new InvalidDataException("Format " + f);
        kopf = new Kopf(r.ReadString(), r.ReadString(), r.ReadInt32(), r.ReadInt32(), Texte(r), r.ReadString()); return r;
    }
    /// <summary>Auch eine Datei, die mittendrin aufhört, fällt hier schon auf und nicht erst, wenn jemand dort unterwegs ist (REDWM 82).</summary>
    public static Kopf LiesKopf(byte[] datei) { using var r = Vorn(datei, out var k); if (r.ReadInt32() + 4L + r.BaseStream.Position > datei.Length) throw new InvalidDataException("Die Datei ist zu kurz"); return k; }

    public static Etappenblatt Lies(byte[] datei)
    {
        using var v = Vorn(datei, out var kopf); int lang = v.ReadInt32(), ab = 4 + (int)v.BaseStream.Position; if (ab + lang > datei.Length) throw new InvalidDataException("Die Datei ist zu kurz"); using var r = Offen(datei, ab, lang);
        string stueck = r.ReadString(); int nr = r.ReadInt32(); bool sued = r.ReadBoolean(); double wind = r.ReadDouble(), baum = r.ReadDouble(), schnee = r.ReadDouble(); int n = r.ReadInt32(), hang = r.ReadInt32();
        var karte = Steigend(r).Concat(Enumerable.Repeat(-1, hang)).ToArray(); var spalten = new Dictionary<string, Array>(StringComparer.Ordinal); foreach (var (name, typ) in Massiv.Pflichtspalten) spalten[name] = Spalte(r, n, typ); var schutz = Genau(r, n); var enden = Steigend(r);
        var verz = new Dictionary<string, string[]>(StringComparer.Ordinal); for (int i = r.ReadInt32(); i > 0; i--) { string s = r.ReadString(); verz[s] = Texte(r); }
        var paare = new NachbarPaar[r.ReadInt32()]; uint a = 0; for (int i = 0; i < paare.Length; i++) paare[i].A = a += (uint)r.Read7BitEncodedInt(); for (int i = 0; i < paare.Length; i++) paare[i].B = paare[i].A + (uint)r.Read7BitEncodedInt(); for (int i = 0; i < paare.Length; i++) paare[i].L = r.ReadUInt16(); for (int i = 0; i < paare.Length; i++) paare[i].Dz = r.ReadInt16();
        var routen = new Route[r.ReadInt32()];
        for (int i = 0; i < routen.Length; i++)
        {
            var x = new Route
            {
                Nr = i, Id = r.ReadString(), Ziel = r.ReadString(), Name = r.ReadString(), Jahr = Vielleicht(r), Vor1963 = JaNein(r), Erstbegeher = Text(r), Versuch = r.ReadBoolean(), LeichtesterWeg = r.ReadBoolean(), Grad = Text(r), WertFels = r.ReadByte(), WertEis = r.ReadByte(), Stufe = r.ReadString(), Wand = Text(r),
                LaengeM = r.ReadDouble(), Hoehenmeter = r.ReadDouble(), OhneLinie = r.ReadBoolean(), GleichWie = Text(r), Wichtig = r.ReadString(), Folgt = Text(r), RangBis1962 = Vielleicht(r), FreiBis1962 = JaNein(r), Felder = Kette(r), Abschnitte = Abschnitte(r), Linie = Array.Empty<(double, double, double)>(),
            };
            routen[i] = x;
        }
        var orte = new Bergort[r.ReadInt32()]; for (int i = 0; i < orte.Length; i++) { string art = r.ReadString(), name = r.ReadString(); double x = r.ReadDouble(), y = r.ReadDouble(), z = r.ReadDouble(); int feld = r.ReadInt32(); int? bau = Vielleicht(r), lager = Vielleicht(r); string? dienst = Text(r), unter = Text(r), neben = Text(r); orte[i] = new Bergort(i, art, name, x, y, z, feld, bau, lager, dienst, unter, neben, Vielleicht(r)); }
        var linien = new Blattlinie[r.ReadInt32()]; for (int i = 0; i < linien.Length; i++) linien[i] = new Blattlinie(r.ReadString(), r.ReadString(), Kette(r), r.ReadByte(), r.ReadByte(), r.ReadByte(), r.ReadDouble(), r.ReadDouble(), r.ReadDouble(), r.ReadBoolean(), r.ReadInt32(), r.ReadInt32());
        if (r.BaseStream.ReadByte() is >= 0 and var b0) { int zahl = b0 | r.ReadByte() << 8 | r.ReadByte() << 16 | r.ReadByte() << 24; for (; zahl > 0; zahl--) { var x = routen[r.ReadInt32()]; x.Pendel = x.Pendel.Append(new Routenpendel(r.ReadInt32(), Text(r), r.ReadDouble(), r.ReadDouble())).ToArray(); } }
        var oben = new Dictionary<string, Bewegung.Gipfelstueck?>(StringComparer.Ordinal); if (r.BaseStream.ReadByte() is >= 0 and var c0) { int zahl = c0 | r.ReadByte() << 8 | r.ReadByte() << 16 | r.ReadByte() << 24; for (; zahl > 0; zahl--) { string id = r.ReadString(); int ort = r.ReadInt32(); var f = Kette(r); oben[id] = ort < 0 ? null : new(ort, f); } }
        return new Etappenblatt { Obenauf = oben, Ordner = kopf.Ordner, Name = kopf.Name, Kartenversion = kopf.Kartenversion, KartenN = kopf.KartenN, Kartenstand = kopf.Kartenstand, Stueck = stueck, Nr = nr, Suedhalbkugel = sued, HauptwindGrad = wind, Baumgrenze = baum, Schneegrenze = schnee, N = n, Hangfelder = hang, AufKarte = karte, Spalten = spalten, Schutz = schutz, WandEnden = enden, Verzeichnis = verz, Nachbarn = paare, Routen = routen, Orte = orte, Linien = linien, Blickquelle = () => { using var q = Offen(datei, ab + lang, datei.Length - ab - lang); return Blicke(q); } };
    }

    private static Abschnitt[] Abschnitte(BinaryReader r) { var l = new Abschnitt[r.ReadUInt16()]; for (int i = 0; i < l.Length; i++) { string name = r.ReadString(); double von = r.ReadDouble(), bis = r.ReadDouble(); string baustein = r.ReadString(); int fels = r.ReadByte(), eis = r.ReadByte(), haken = r.ReadByte(), merk = r.ReadByte(); l[i] = new Abschnitt(name, von, bis, baustein, fels, eis, haken, (merk & 1) != 0, r.ReadInt32(), r.ReadInt32(), r.ReadBoolean(), r.ReadDouble(), (merk & 2) != 0); } return l; }
    private static string[] Texte(BinaryReader r) { var l = new string[r.ReadInt32()]; for (int i = 0; i < l.Length; i++) l[i] = r.ReadString(); return l; }
    private static string? Text(BinaryReader r) => r.ReadBoolean() ? r.ReadString() : null;
    private static int? Vielleicht(BinaryReader r) => r.ReadBoolean() ? r.ReadInt32() : null;
    private static bool? JaNein(BinaryReader r) => r.ReadSByte() switch { 1 => true, 0 => false, _ => null };
    private static int[] Steigend(BinaryReader r) { var l = new int[r.ReadInt32()]; int v = 0; for (int i = 0; i < l.Length; i++) l[i] = v += r.Read7BitEncodedInt(); return l; }
    private static int[] Kette(BinaryReader r) { var l = new int[r.ReadInt32()]; int v = 0; for (int i = 0; i < l.Length; i++) { uint u = (uint)r.Read7BitEncodedInt(); l[i] = v += (int)(u >> 1) ^ -(int)(u & 1); } return l; }
    private static byte[] Genau(BinaryReader r, int n) { var b = r.ReadBytes(n); return b.Length == n ? b : throw new EndOfStreamException(); }
    private static Array Spalte(BinaryReader r, int n, string typ)
    {
        int g = typ[1] - '0'; var e = Genau(r, n * g); if (g == 1) return e; var roh = new byte[e.Length]; for (int k = 0; k < g; k++) for (int i = 0; i < n; i++) roh[i * g + k] = e[k * n + i];
        return typ switch { "f4" => MemoryMarshal.Cast<byte, float>(roh).ToArray(), "u4" => MemoryMarshal.Cast<byte, uint>(roh).ToArray(), _ => MemoryMarshal.Cast<byte, ushort>(roh).ToArray() };
    }
}
