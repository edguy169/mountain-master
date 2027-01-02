using System.IO.Compression;
using System.Text;
using System.Text.Json.Nodes;

namespace MountainMaster.Kern.Welt;

/// <summary>Wie sicher man etwas weiß (P168).</summary>
public enum Wissensstufe : byte { Grau, Unsicher, ZiemlichSicher, Bekannt }

/// <summary>Die drei Gefahren, die man an einem Feld übersehen kann.</summary>
[Flags]
public enum Gefahrenart : byte { Keine = 0, Lawine = 1, Steinschlag = 2, Serac = 4, Alle = 7 }

/// <summary>Letzter Stand von etwas, das sich ändert (Lager, Seil, Leute). Neues zählt, Älteres überschreibt nie Neueres.</summary>
public sealed record Stand(string Zustand, int Tag, string Von, int Feld = -1);

/// <summary>
/// Was die ganze Szene über eine Gegend weiß (P168). Es liegt einmal da und gilt für alle: Die Wege der Landkarte und die bekannten Routen des Jahres sind ziemlich sicher, alles andere ist grau.
/// </summary>
public sealed class Szenewissen
{
    internal readonly byte[] Felder;

    public Berg Berg { get; }

    /// <summary>Die Szene weiß nichts.</summary>
    public Szenewissen(Berg berg) { Berg = berg; Felder = new byte[berg.N]; }

    /// <summary>Alles, was es in diesem Jahr gab. Wege, Pfade und Straßen kennt jeder (P335). Von einem Versuch weiß man nur grob, wie weit er kam, das zählt als unsicher (Annahme).</summary>
    public Szenewissen(Gelaende g, Weltjahr jahr) : this(g.Berg)
    {
        byte weg = Wissen.Packe(2, 2, true, Gefahrenart.Keine);
        for (int f = 0; f < g.N; f++) if (g.Art[f] == Gelaende.Wanderweg) Felder[f] = weg;
        foreach (var r in g.Routen)
            if (jahr.Routen[r.Nr] is Routenstand.Bekannt or Routenstand.Versuch)
            {
                byte w = Wissen.Packe(jahr.Routen[r.Nr] == Routenstand.Bekannt ? 2 : 1, jahr.Routen[r.Nr] == Routenstand.Bekannt ? 2 : 1, true, Gefahrenart.Keine);
                foreach (int f in r.Felder) Felder[f] = Wissen.Besser(Felder[f], w);
            }
    }
}

/// <summary>
/// Wissen über ein Feld in einem Byte: zwei Bit Schwierigkeit, zwei Bit Gefahr, ein Bit "weiß von jemandem, der dort war, ob es Griffe gibt" (P224)
/// und drei Bit für Gefahren, die er übersehen hat. Eine übersehene Gefahr sagt er nicht an, er weiß nichts davon (P221).
/// </summary>
internal static class Wissen
{
    public static byte Packe(int schwer, int gefahr, bool griffe, Gefahrenart uebersehen) => (byte)(schwer | gefahr << 2 | (griffe ? 16 : 0) | (int)uebersehen << 5);
    public static int Schwer(byte w) => w & 3;
    public static int Gefahr(byte w) => w >> 2 & 3;
    public static bool Griffe(byte w) => (w & 16) != 0;
    public static Gefahrenart Uebersehen(byte w) => (Gefahrenart)(w >> 5);

    /// <summary>Es zählt das Beste. Übersehen bleibt nur, was beide übersehen haben.</summary>
    public static byte Besser(byte a, byte b)
    {
        int s = Math.Max(a & 3, b & 3), g = Math.Max(a & 12, b & 12);
        int u = (a & 12) == 0 ? b & 0xE0 : (b & 12) == 0 ? a & 0xE0 : a & b & 0xE0;
        return (byte)(s | g | (a | b) & 16 | u);
    }
}

/// <summary>
/// Die eigene Karte eines Kletterers (S1.4, P168, P179): was die Szene weiß, dazu was er selbst gesehen, geklettert oder erzählt bekommen hat,
/// und der letzte Stand von allem, was sich ändert. Mit dem echten Berg rechnet niemand. Gegenstück ist die Klasse Wissen in verfahren/spiel/karte.py.
/// Gespeichert wird nur, was über das Wissen der Szene hinausgeht.
/// </summary>
public sealed class EigeneKarte
{
    public Berg Berg { get; }
    public Szenewissen Szene { get; private set; }
    /// <summary>Kennung des Kletterers. Daraus kommt sein Irrtum je Feld, sie darf sich deshalb nie ändern.</summary>
    public string Kennung { get; }

    private byte[]? _eigen;                                         // null, solange er nur weiß, was alle wissen
    private readonly Dictionary<string, Stand> _stand = new(StringComparer.Ordinal);
    private readonly Dictionary<int, (double Zuschlag, int Bis)[]> _warnung = new();       // je Feld nur Warnungen, die keine andere ganz überdeckt
    private readonly HashSet<int> _abgesucht = new();
    private readonly Dictionary<int, int> _zugeschaut = new();      // Platz -> Tage
    private readonly HashSet<string> _bilder = new(StringComparer.Ordinal);
    /// <summary>Welche Bilder vom Berg er schon angesehen hat. Ja, wenn dieses neu für ihn ist. Das steht im Spielstand, sonst lernte er nach jedem Laden wieder, was er inzwischen vergessen hat.</summary>
    internal bool NeuesBild(string name) => _bilder.Add(name);

    // Schätzung nur für bekannte Felder, wird erst gebaut, wenn jemand fragt
    private int[] _bekannt = Array.Empty<int>();
    private double[] _irrSchwer = Array.Empty<double>(), _irrGefahr = Array.Empty<double>();
    private bool _veraltet = true;

    public EigeneKarte(Berg berg, string kennung, Szenewissen? szene = null)
    {
        Berg = berg; Kennung = kennung; Szene = szene ?? new Szenewissen(berg);
        if (!ReferenceEquals(Szene.Berg, berg)) throw new ArgumentException("Das Wissen der Szene gehört zu einem anderen Berg", nameof(szene));
    }

    /// <summary>Die Szene hat dazugelernt (neue Route, neues Jahr).</summary>
    public void SzeneLernt(Szenewissen neu)
    {
        if (!ReferenceEquals(neu.Berg, Berg)) throw new ArgumentException("Das Wissen der Szene gehört zu einem anderen Berg", nameof(neu));
        Szene = neu; _veraltet = true; Fassung++;
    }

    /// <summary>Zählt weiter, sobald er etwas Neues über Schwierigkeit oder Gefahr weiß. Wer seine Karte schon eingelesen hat, sieht daran, ob das noch gilt.</summary>
    internal int Fassung { get; private set; }
    internal byte Roh(int feld) => _eigen is null ? Szene.Felder[feld] : Wissen.Besser(Szene.Felder[feld], _eigen[feld]);
    public Wissensstufe Schwierigkeit(int feld) => (Wissensstufe)Wissen.Schwer(Roh(feld));
    public Wissensstufe Gefahr(int feld) => (Wissensstufe)Wissen.Gefahr(Roh(feld));
    public Gefahrenart Uebersehen(int feld) => Wissen.Gefahr(Roh(feld)) == 0 ? Gefahrenart.Keine : Wissen.Uebersehen(Roh(feld));
    public bool KenntGriffe(int feld) => Wissen.Griffe(Roh(feld));
    public bool Grau(int feld) => Wissen.Schwer(Roh(feld)) == 0;

    public IReadOnlyDictionary<string, Stand> Staende => _stand;
    public IEnumerable<KeyValuePair<int, (double Zuschlag, int Bis)>> Warnungen => _warnung.SelectMany(p => p.Value.Select(w => KeyValuePair.Create(p.Key, w)));

    /// <summary>Eine neue Warnung löscht keine, die stärker ist oder länger gilt. Es zählt immer die stärkste, die noch gilt.</summary>
    private void Warne(int feld, double zuschlag, int bis)
    {
        var alt = _warnung.GetValueOrDefault(feld) ?? Array.Empty<(double Zuschlag, int Bis)>();
        if (alt.Any(w => w.Zuschlag >= zuschlag && w.Bis >= bis)) return;
        Fassung++; _warnung[feld] = alt.Where(w => w.Zuschlag > zuschlag || w.Bis > bis).Append((zuschlag, bis)).OrderByDescending(w => w.Item1).ToArray();
    }
    public ISet<int> Abgesucht => _abgesucht;

    // ---- Lernen ----------------------------------------------------------------------------------------------------------------------

    internal void Lerne(int feld, byte neu)
    {
        // Was er selbst sieht, zählt neben dem, was ihm einer gesagt hat
        if (Gehoertes(feld) is { } h && (Wissen.Schwer(neu) > h.Eigen || Wissen.Gefahr(neu) > h.EigenGefahr))
        { Merke(feld, h with { Eigen = Math.Max(h.Eigen, Wissen.Schwer(neu)), EigenGefahr = Math.Max(h.EigenGefahr, Wissen.Gefahr(neu)) }); _veraltet = true; Fassung++; }
        _eigen ??= new byte[Berg.N];
        byte alt = _eigen[feld], jetzt = Wissen.Besser(alt, neu);
        if (alt == jetzt) return;
        _eigen[feld] = jetzt;
        _veraltet = true; Fassung++;
    }

    /// <summary>Er kennt diese Felder jetzt mindestens so gut. Ohne eigene Angabe gilt die Stufe auch für die Gefahr. Verlernt wird nichts.</summary>
    /// <param name="griffe">Weiß er auch, ob es Griffe gibt? Vom Bild und durchs Fernglas nur, wo man sie sieht (P224).</param>
    public void Lerne(IEnumerable<int> felder, int stufe, int? gefahr = null, bool griffe = true)
    {
        byte w = Wissen.Packe(stufe, gefahr ?? stufe, griffe && stufe > 0, Gefahrenart.Keine);
        foreach (int f in felder) Lerne(f, w);
    }

    /// <summary>Selbst gegangen: bekannt. Wie oft dort etwas kommt, weiß man davon noch nicht genau.</summary>
    public void Geklettert(IEnumerable<int> felder) => Lerne(felder, 3, 2);

    /// <summary>Er hört oder sieht, wie es um ein Ding steht (Lager, Seil, Gruppe). Gibt falsch, wenn er schon Neueres weiß.</summary>
    public bool Erfaehrt(string ding, string zustand, int tag, string von = "", int feld = -1)
    {
        if (_stand.TryGetValue(ding, out var s) && s.Tag >= tag) return false;
        _stand[ding] = new Stand(zustand, tag, von, feld);
        return true;
    }

    /// <summary>Hier ist etwas abgegangen, und er weiß es. Danach hält er die Stelle eine Zeit lang für gefährlicher.</summary>
    public void Passiert(IReadOnlyCollection<int> felder, int tag, Abgang art, Wissensregeln regeln)
    {
        var (z, d) = regeln.NachAbgang(art);
        foreach (int f in felder) Warne(f, z, d > int.MaxValue - tag ? int.MaxValue : tag + d);
        Lerne(felder, 0, 2);
    }

    /// <summary>Er bekommt alles erzählt, was der andere weiß, jeweils eine Stufe schlechter. anteil und dinge bestimmt der Erzähler.</summary>
    public void ErzaehltVon(EigeneKarte anderer, double anteil = 1, IReadOnlyCollection<string>? dinge = null, Zufall? wurf = null, double? vertrauen = null)
    {
        if (!ReferenceEquals(anderer.Berg, Berg)) throw new ArgumentException("Er erzählt von einem anderen Berg", nameof(anderer));
        var m = anteil >= 1 ? null : (wurf ?? throw new ArgumentNullException(nameof(wurf))).Zahlen(Berg.N);
        bool Sagt(int f) => m is null || m[f] < anteil;
        anderer.Auffrischen();
        for (int f = 0; f < Berg.N; f++)
        {
            byte w = anderer.Roh(f);
            if ((w & 15) == 0 || !Sagt(f)) continue;
            int s = Math.Max(Wissen.Schwer(w) - 1, 0), g = Math.Max(Wissen.Gefahr(w) - 1, 0);
            if (s + g == 0) continue;
            var vorher = Gehoertes(f); int eigen = Wissen.Schwer(Roh(f)), eigenG = Wissen.Gefahr(Roh(f));
            Lerne(f, Wissen.Packe(s, g, s > 0 && Wissen.Griffe(w), g > 0 ? Wissen.Uebersehen(w) : Gefahrenart.Keine));
            // P238: Was er sagt, bleibt neben der eigenen Schätzung stehen, mit seinem Irrtum. Die genaueste Auskunft gilt
            int i = Array.BinarySearch(anderer._bekannt, f);
            if (vorher is { } v) Merke(f, v);          // was er erzählt bekommt, ist nichts Eigenes
            // Nur wo er selbst schon etwas weiß, gibt es etwas zusammenzuführen. Sonst ist die erzählte Stufe sein ganzes Wissen
            if (i < 0 || vorher is null && eigen + eigenG == 0) continue;
            var neu = vorher ?? new Gehoert(0, 0, 0, 0, eigen, eigenG, true);
            if (!(s > neu.Stufe && neu.Eigen < 3 || g > neu.StufeGefahr && neu.EigenGefahr < 3)) continue;
            bool glaubt = (vertrauen ?? _glaubtAb) >= _glaubtAb;
            if (s > neu.Stufe) neu = neu with { Stufe = s, Irr = anderer._irrSchwer[i], Glaubt = glaubt };
            if (g > neu.StufeGefahr) neu = neu with { StufeGefahr = g, IrrGefahr = anderer._irrGefahr[i], Glaubt = glaubt };
            Merke(f, neu); _veraltet = true; Fassung++;
        }
        foreach (var (f, v) in anderer._warnung)
            if (Sagt(f)) foreach (var w in v) Warne(f, w.Zuschlag, w.Bis);
        foreach (var (d, s) in anderer._stand)
            if (dinge is null || dinge.Contains(d)) Erfaehrt(d, s.Zustand, s.Tag, anderer.Kennung, s.Feld);
    }

    /// <summary>Was ihm jemand über ein Feld gesagt hat (die Stufen, mit dessen Irrtum), und was er selbst davon weiß (Eigen, 0 heißt gar nichts).</summary>
    private readonly record struct Gehoert(int Stufe, int StufeGefahr, double Irr, double IrrGefahr, int Eigen, int EigenGefahr, bool Glaubt);
    private byte[]? _gehoert;                       // je Feld vier Byte: die Stufen, zweimal der Irrtum, ob er es ihm glaubt
    private static double Irrtum(byte b) => b / 127.5 - 1;
    private static byte Irrtum(double d) => (byte)Math.Clamp(Math.Round((d + 1) * 127.5), 0, 255);
    private Gehoert? Gehoertes(int f)
    {
        if (_gehoert is not { } a || (a[4 * f] & 15) == 0) return null;
        int b = a[4 * f];
        return new Gehoert(b & 3, b >> 2 & 3, Irrtum(a[4 * f + 1]), Irrtum(a[4 * f + 2]), b >> 4 & 3, b >> 6 & 3, a[4 * f + 3] != 0);
    }
    private void Merke(int f, Gehoert h)
    {
        var a = _gehoert ??= new byte[4 * Berg.N];
        a[4 * f] = (byte)(h.Stufe | h.StufeGefahr << 2 | h.Eigen << 4 | h.EigenGefahr << 6); a[4 * f + 1] = Irrtum(h.Irr); a[4 * f + 2] = Irrtum(h.IrrGefahr); a[4 * f + 3] = (byte)(h.Glaubt ? 1 : 0);
    }
    private Dictionary<int, double>? _breite;       // beim letzten Schätzen: so breit ist die Spanne, wo zwei Auskünfte zusammenkamen
    private const double _glaubtAb = 50;

    /// <summary>Hat es zwischen den beiden Tagen am Berg geschneit oder gestürmt? Setzt die Welt.</summary>
    internal Func<int, int, bool>? Wetterwechsel { get; set; }
    private int _wetterTag;
    /// <summary>
    /// P104: Wie oft eine Lawine kommt, weiß man nur bis zum nächsten Schnee oder Sturm. Seracs, Rinnen und Fels bleiben gemerkt.
    /// </summary>
    internal void Altere(int tag)
    {
        if (tag <= _wetterTag) return;
        int von = _wetterTag; _wetterTag = tag;
        if (von == 0 || _eigen is null || Wetterwechsel?.Invoke(von, tag) != true) return;
        var g = Schneefelder; if (g is null) return;
        for (int f = 0; f < _eigen.Length; f++)
        {
            byte w = _eigen[f];
            if (w == 0 || Wissen.Gefahr(w) == 0 || !g(f)) continue;
            _eigen[f] = Wissen.Packe(Wissen.Schwer(w), 0, Wissen.Griffe(w), Wissen.Uebersehen(w)); _veraltet = true; Fassung++;
        }
    }
    /// <summary>Felder, deren Gefahr nur vom Schnee kommt. Setzt die Welt.</summary>
    internal Func<int, bool>? Schneefelder { get; set; }

    /// <summary>Tage, die er von diesem Platz aus schon zugeschaut hat, was abgeht.</summary>
    public int Zugeschaut(int platz) => _zugeschaut.GetValueOrDefault(platz);
    internal int SchautZu(int platz, int tage) => _zugeschaut[platz] = Zugeschaut(platz) + tage;

    // ---- Schätzen ------------------------------------------------------------------------------------------------------------------------

    private void Auffrischen()
    {
        if (!_veraltet) return;
        var neu = new List<int>();
        for (int f = 0; f < Berg.N; f++) if ((Roh(f) & 15) != 0) neu.Add(f);
        if (!neu.SequenceEqual(_bekannt))
        {
            // Der Irrtum je Feld kommt aus einer festen Reihe, Zahl f für die Schwierigkeit und Zahl N + f für die Gefahr
            _bekannt = neu.ToArray();
            _irrSchwer = new double[_bekannt.Length]; _irrGefahr = new double[_bekannt.Length];
            var r = new Zufall((long)Pruefzahl(Encoding.UTF8.GetBytes(Kennung)));
            foreach (var ziel in new[] { _irrSchwer, _irrGefahr })
            {
                int ab = 0; for (int i = 0; i < _bekannt.Length; i++) { r.Ueberspringe(_bekannt[i] - ab); ab = _bekannt[i] + 1; ziel[i] = -1.0 + 2.0 * r.Random(); }
                r.Ueberspringe(Berg.N - ab);
            }
        }
        _veraltet = false;
    }

    /// <summary>Schwierigkeit und Gefahr jedes Felds, wie er sie sich vorstellt. Graues bekommt die Annahme.</summary>
    /// <param name="gelaende">Mit Gelände schätzt er Schweres ohne sichtbaren Riss nach Steilheit und Form (P224) und lässt übersehene Gefahren weg (P221).</param>
    public void Schaetze(Blick wer, Wissensregeln regeln, int tag, double[] schwer, double[] gefahr, Feldschaetzung? gelaende = null, bool[]? nur = null)
    {
        Altere(tag);
        Auffrischen();
        Array.Fill(schwer, regeln.AnnahmeSchwer, 0, Berg.N);
        Array.Fill(gefahr, regeln.AnnahmeGefahr, 0, Berg.N);
        double v = wer.Hat(Zug.Pessimistisch) ? .5 : wer.Hat(Zug.Optimistisch) ? -.5 : 0;
        var fs = Enumerable.Range(0, 4).Select(i => regeln.Spanne(i, wer.Orientierung)).ToArray();
        var fg = Enumerable.Range(0, 4).Select(i => regeln.SpanneHaeufigkeit(i, wer.Risiko)).ToArray();
        for (int i = 0; i < _bekannt.Length; i++)
        {
            int f = _bekannt[i]; if (nur is not null && !nur[f]) continue;
            byte w = Roh(f);
            int s = Wissen.Schwer(w), g = Wissen.Gefahr(w);
            _breite?.Remove(f);
            var h = Gehoertes(f);
            if (s > 0)
            {
                double mitte = gelaende is null || Wissen.Griffe(w) || s == 3 ? Berg.Schwer[f] : gelaende.Mitte(f, s == 1 ? Sehweise.Bild : Sehweise.Fernglas);
                bool geht = Wissen.Griffe(w) && Berg.Schwer[f] < 3;             // ob man irgendwo geht oder klettert, darin irrt sich keiner, der es von jemandem weiß, der dort war (FIX-13 E, Funde 22 und 76)
                schwer[f] = geht ? Berg.Schwer[f] : Math.Clamp(mitte + fs[s] * (_irrSchwer[i] + v), 1, 10);
                if (!geht && h is { Stufe: > 0 } sagt && sagt.Eigen < 3)
                {
                    double seine = (gelaende is null || Wissen.Griffe(w) ? Berg.Schwer[f] : gelaende.Mitte(f, sagt.Stufe == 1 ? Sehweise.Bild : Sehweise.Fernglas)) + fs[sagt.Stufe] * (sagt.Irr + v);
                    double meine = sagt.Eigen == 0 ? 0 : (gelaende is null || Wissen.Griffe(w) || sagt.Eigen == 3 ? Berg.Schwer[f] : gelaende.Mitte(f, sagt.Eigen == 1 ? Sehweise.Bild : Sehweise.Fernglas)) + fs[sagt.Eigen] * (_irrSchwer[i] + v);
                    var (von, bis) = sagt.Eigen == 0 ? (seine - fs[sagt.Stufe], seine + fs[sagt.Stufe])
                        : Leiten.Erzaehlregeln.Passt((meine - fs[sagt.Eigen], meine + fs[sagt.Eigen]), (seine - fs[sagt.Stufe], seine + fs[sagt.Stufe]), sagt.Glaubt, regeln.EngsteVomHoerensagen);
                    schwer[f] = Math.Clamp((von + bis) / 2, 1, 10); (_breite ??= new())[f] = bis - von;
                }
            }
            if (g > 0)
            {
                double wahr = gelaende is null || Wissen.Uebersehen(w) == Gefahrenart.Keine ? Berg.Gefahr[f] : gelaende.GefahrOhne(f, Wissen.Uebersehen(w));
                gefahr[f] = Math.Clamp(wahr + fg[g] * (_irrGefahr[i] + v), 0, 10);
                if (h is { StufeGefahr: > 0 } sagt && sagt.EigenGefahr < 3)
                {
                    int e = sagt.EigenGefahr;
                    double seine = wahr + fg[sagt.StufeGefahr] * (sagt.IrrGefahr + v), meine = wahr + fg[e] * (_irrGefahr[i] + v);
                    var (von, bis) = e == 0 ? (seine, seine) : Leiten.Erzaehlregeln.Passt((meine - fg[e], meine + fg[e]), (seine - fg[sagt.StufeGefahr], seine + fg[sagt.StufeGefahr]), sagt.Glaubt, 0);
                    gefahr[f] = Math.Clamp((von + bis) / 2, 0, 10);
                }
            }
        }
        foreach (var (f, l) in _warnung) foreach (var w in l) if (tag <= w.Bis) { gefahr[f] = Math.Min(10, gefahr[f] + w.Zuschlag); break; }        // die stärkste steht vorn
    }

    /// <summary>
    /// Was die Karte für ein Feld anzeigt (P110): Stufe, geschätzte Mitte und die Spanne in ganzen Punkten, vom Bild etwa "4 bis 7". Grau hat keine Zahl.
    /// </summary>
    public (Wissensstufe Stufe, double Mitte, int Von, int Bis) Anzeige(int feld, Blick wer, Wissensregeln regeln, double[] geschaetzt)
    {
        var st = Schwierigkeit(feld);
        if (st == Wissensstufe.Grau) return (st, 0, 0, 0);
        double m = geschaetzt[feld];
        if (st == Wissensstufe.Bekannt) return (st, m, (int)Math.Round(m), (int)Math.Round(m));
        int breit = (int)Math.Round(_breite is not null && _breite.TryGetValue(feld, out double eng) ? eng : 2 * regeln.Spanne((int)st, wer.Orientierung), MidpointRounding.AwayFromZero);
        int von = Math.Clamp((int)Math.Round(m - breit / 2.0, MidpointRounding.AwayFromZero), 1, 10 - breit);
        return (st, m, von, von + breit);
    }

    /// <summary>CRC-32 wie zlib.crc32 in Python.</summary>
    private static uint Pruefzahl(byte[] b)
    {
        uint c = 0xFFFFFFFF;
        foreach (byte x in b)
        {
            c ^= x;
            for (int k = 0; k < 8; k++) c = (c & 1) != 0 ? c >> 1 ^ 0xEDB88320 : c >> 1;
        }
        return ~c;
    }

    // ---- Spielstand -------------------------------------------------------------------------------------------------------------------------

    private static string Packen(byte[] roh)
    {
        using var m = new MemoryStream();
        using (var d = new DeflateStream(m, CompressionLevel.Optimal, true)) d.Write(roh);
        return Convert.ToBase64String(m.GetBuffer(), 0, (int)m.Length);
    }

    private static byte[] Auspacken(string text, int n)
    {
        using var d = new DeflateStream(new MemoryStream(Convert.FromBase64String(text)), CompressionMode.Decompress);
        var roh = new byte[n];
        d.ReadExactly(roh);
        return roh;
    }

    /// <summary>Nur was über die Szene hinausgeht. Je Feld steht da ein Byte, bei allem anderen null, und das Ganze gepackt. Leere Strecken kosten so fast nichts.</summary>
    public JsonObject Speichern()
    {
        var o = new JsonObject { ["kennung"] = Kennung };
        if (_eigen is not null)
        {
            var neu = new byte[Berg.N];
            bool etwas = false;
            for (int f = 0; f < neu.Length; f++)
                if (_eigen[f] != 0 && Wissen.Besser(Szene.Felder[f], _eigen[f]) is var w && w != Szene.Felder[f]) { neu[f] = w; etwas = true; }      // zusammen mit dem, was alle wissen: So steht dasselbe da, egal ob dazwischen geladen wurde
            if (etwas) o["felder"] = Packen(neu);
        }
        if (_stand.Count > 0) o["stand"] = new JsonObject(_stand.OrderBy(p => p.Key, StringComparer.Ordinal).Select(p => KeyValuePair.Create(p.Key, (JsonNode?)new JsonArray(p.Value.Zustand, p.Value.Tag, p.Value.Von, p.Value.Feld))));
        if (_warnung.Count > 0) o["warnung"] = new JsonArray(Warnungen.OrderBy(p => p.Key).Select(p => (JsonNode?)new JsonArray(p.Key, p.Value.Zuschlag, p.Value.Bis)).ToArray());
        if (_abgesucht.Count > 0) o["abgesucht"] = new JsonArray(_abgesucht.OrderBy(f => f).Select(f => (JsonNode?)f).ToArray());
        if (_gehoert is not null) o["gehoert"] = Packen(_gehoert);
        if (_wetterTag != 0) o["wetter_tag"] = _wetterTag;
        if (_bilder.Count > 0) o["bilder"] = new JsonArray(_bilder.Order(StringComparer.Ordinal).Select(b => (JsonNode?)b).ToArray());
        if (_zugeschaut.Count > 0) o["zugeschaut"] = new JsonArray(_zugeschaut.OrderBy(p => p.Key).Select(p => (JsonNode?)new JsonArray(p.Key, p.Value)).ToArray());
        return o;
    }

    public static EigeneKarte Laden(JsonObject o, Berg berg, Szenewissen szene)
    {
        var k = new EigeneKarte(berg, o["kennung"]!.GetValue<string>(), szene);
        if (o["felder"] is JsonValue felder) k._eigen = Auspacken(felder.GetValue<string>(), berg.N);
        if (o["stand"] is JsonObject st) foreach (var (d, a) in st) k._stand[d] = new Stand(a![0]!.GetValue<string>(), a[1]!.GetValue<int>(), a[2]!.GetValue<string>(), a[3]!.GetValue<int>());
        if (o["warnung"] is JsonArray wa) foreach (var a in wa) k.Warne(a![0]!.GetValue<int>(), a[1]!.GetValue<double>(), a[2]!.GetValue<int>());
        if (o["abgesucht"] is JsonArray ab) foreach (var a in ab) k._abgesucht.Add(a!.GetValue<int>());
        if (o["wetter_tag"] is JsonValue wt) k._wetterTag = wt.GetValue<int>();
        if (o["gehoert"] is JsonValue ge) k._gehoert = Auspacken(ge.GetValue<string>(), 4 * berg.N);
        if (o["bilder"] is JsonArray bi) foreach (var a in bi) k._bilder.Add(a!.GetValue<string>());
        if (o["zugeschaut"] is JsonArray zu) foreach (var a in zu) k._zugeschaut[a![0]!.GetValue<int>()] = a[1]!.GetValue<int>();
        return k;
    }
}
