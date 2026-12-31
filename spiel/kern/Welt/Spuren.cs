using System.IO.Compression;

namespace MountainMaster.Kern.Welt;

/// <summary>Was von einer Spur noch zu sehen ist.</summary>
public enum Spurstand : byte
{
    Keine,
    /// <summary>Gut zu sehen, man geht wie auf festem Boden.</summary>
    Gut,
    /// <summary>Noch zu ahnen. Man spurt knöcheltief, und die Orientierung entscheidet, ob man sie trifft.</summary>
    ZuAhnen,
}

/// <summary>
/// Die Spuren im Schnee (S1.5, P58). Im Feld steht nur, wann zuletzt jemand durchging. Was seitdem hineingefallen oder geweht ist, ergibt sich aus dem Wetter,
/// das ist dieselbe Differenz wie mit einem Zähler je Schneeklasse. Ab 30 cm oder nach sechs Wochen ist die Spur gelöscht.
/// </summary>
public sealed class Spuren
{
    private readonly Schnee _schnee;
    private readonly Dictionary<int, int> _spur = new();        // Feld -> Minute seit Weltbeginn
    private int _zuletzt = int.MinValue;

    public Spuren(Schnee schnee) { _schnee = schnee; }

    public int Anzahl => _spur.Count;
    /// <summary>Wo jemand durchging. Ob man davon noch etwas sieht, sagt <see cref="Stand"/>.</summary>
    public IReadOnlyCollection<int> Felder => _spur.Keys;

    /// <summary>Jemand geht durch dieses Feld. Eine alte Spur ist damit wieder frisch.</summary>
    public void Tritt(int feld, DateOnly tag, double stunde)
    {
        if (feld < 0 || feld >= _schnee.Gelaende.N) throw new ArgumentOutOfRangeException(nameof(feld));
        int m = Schnee.Minute(tag, stunde);
        _spur[feld] = Math.Max(m, _spur.GetValueOrDefault(feld, int.MinValue));
        _zuletzt = Math.Max(_zuletzt, m);
    }
    public void Tritt(IEnumerable<int> felder, DateOnly tag, double stunde) { foreach (int f in felder) Tritt(f, tag, stunde); }

    /// <summary>Eine Lawine nimmt die Spur mit.</summary>
    public void Loesche(IEnumerable<int> felder) { foreach (int f in felder) _spur.Remove(f); }

    /// <summary>Neuer Schnee in der Spur in cm, null wenn hier dann keine (mehr) ist. Man darf auch nach später fragen, etwa beim Planen, gelöscht wird dabei nichts.</summary>
    public double? NeuerSchnee(int feld, DateOnly tag, double stunde)
    {
        if (!_spur.TryGetValue(feld, out int seit)) return null;
        int m = Schnee.Minute(tag, stunde);
        if (m < seit || m - seit >= _schnee.SpurTage * 1440) return null;
        double neu = _schnee.InDieSpur(_schnee.Klasse(feld), seit, m);
        return neu < _schnee.SpurWeg ? neu : null;
    }

    public Spurstand Stand(int feld, DateOnly tag, double stunde) => NeuerSchnee(feld, tag, stunde) is not double n ? Spurstand.Keine : n < _schnee.SpurAhnen ? Spurstand.Gut : Spurstand.ZuAhnen;

    /// <summary>Löscht alles, was zugeschneit, verweht oder zu alt ist. Einmal am Tag reicht, vor dem Speichern geschieht es von selbst.</summary>
    public void RaeumeAuf(DateOnly tag, double stunde)
    {
        _zuletzt = Math.Max(_zuletzt, Schnee.Minute(tag, stunde));
        foreach (int f in _spur.Keys.ToArray()) if (_spur[f] <= Schnee.Minute(tag, stunde) && NeuerSchnee(f, tag, stunde) is null) _spur.Remove(f);
        _schnee.VergissAlte(Schnee.Minute(tag, stunde));
    }

    /// <summary>Alle Spuren als Feld und Minute, für ferne Touren (WM-E).</summary>
    internal (int Feld, int Minute)[] Abzug() { var l = new (int, int)[_spur.Count]; int i = 0; foreach (var p in _spur) l[i++] = (p.Key, p.Value); return l; }
    internal void Setze(IEnumerable<(int Feld, int Minute)> spur) { _spur.Clear(); _zuletzt = int.MinValue; foreach (var (f, m) in spur) { _spur[f] = m; _zuletzt = Math.Max(_zuletzt, m); } }

    /// <summary>Spuren als kurzer Text: Feld und Minute, der Reihe nach, jeweils der Abstand zum vorigen, gepackt.</summary>
    public string Speichern()
    {
        if (_zuletzt != int.MinValue) RaeumeAuf(Wetter.Weltbeginn.AddDays(_zuletzt / 1440), _zuletzt % 1440 / 60.0);
        using var roh = new MemoryStream();
        using (var w = new BinaryWriter(new DeflateStream(roh, CompressionLevel.Optimal, true)))
        {
            w.Write7BitEncodedInt(_spur.Count);
            int f = 0, m = 0;
            foreach (var p in _spur.OrderBy(p => p.Key)) { w.Write7BitEncodedInt(p.Key - f); w.Write7BitEncodedInt((p.Value - m) << 1 ^ (p.Value - m) >> 31); (f, m) = (p.Key, p.Value); }
        }
        return Convert.ToBase64String(roh.GetBuffer(), 0, (int)roh.Length);
    }

    public void Laden(string text)
    {
        _spur.Clear();
        using var r = new BinaryReader(new DeflateStream(new MemoryStream(Convert.FromBase64String(text)), CompressionMode.Decompress));
        int n = r.Read7BitEncodedInt(), f = 0, m = 0;
        for (int i = 0; i < n; i++)
        {
            f += r.Read7BitEncodedInt(); int d = r.Read7BitEncodedInt(); m += (int)((uint)d >> 1) ^ -(d & 1);
            if (f < 0 || f >= _schnee.Gelaende.N) throw new InvalidDataException("Spur auf einem Feld, das es nicht gibt");
            _spur[f] = m; _zuletzt = Math.Max(_zuletzt, m);
        }
    }
}
