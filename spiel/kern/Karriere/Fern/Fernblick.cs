using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Gefahren;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Karriere.Fern;

/// <summary>
/// Dieselbe Rechnung wie <see cref="Vorausschau.Stelle"/>, nur viel schneller: Wie gehen sie dieses Stück an, wie lange dauert es, was droht ihnen, was kostet es an Kraft.
/// Alle Formeln und Zahlen sind die des Kerns, hier wird nur nichts doppelt nachgeschlagen: Wetter, Schnee und Fels eines Stücks werden je Stunde einmal gelesen, das Können jedes Kletterers nur, wenn sich sein Zustand ändert.
/// Eine Prüfung vergleicht beide Rechnungen Zahl für Zahl (FernblickTests). Ändert sich eine Regel im Kern, fällt sie dort auf.
/// </summary>
public sealed partial class Fernblick
{
    private readonly Vorausschau _vor; private readonly Unterwegs _u; private readonly Stellenrechnung _s; private readonly Bewegungsregeln _r; private readonly Gelaende _g; private readonly Verhaeltnisse _v; private readonly Gefahrenlage _gef; private readonly Gefahrenregeln _gr; private readonly Koerperregeln _k; private readonly WeltAmBerg _welt;
    private readonly double _steilEisen; private readonly Entscheidungsregeln _er;
    private readonly bool[] _kraft, _duenn;
    private readonly byte[] _droht;                          // Bits je Feld, welche Gefahren es dort überhaupt gibt
    private const byte VonOben = 1, Loest = 2, Spalten = 4, Wechte = 8, Blitz = 16;

    // Was ein Treffer anrichtet, hängt nur an der Steilheit
    private readonly (double Tot, double Schwer, double Leicht)[] _serac = new (double, double, double)[256], _wechteMittel = new (double, double, double)[256], _wechteGross = new (double, double, double)[256];
    private readonly (double Tot, double Schwer, double Leicht) _stein; private readonly double _lawTot, _lawTotWand, _lawSchwer;
    private readonly (double Tot, double Schwer)[] _spalte = new (double, double)[8], _spaltePartner = new (double, double)[8];

    public Fernblick(Vorausschau v, Entscheidungsregeln er)
    {
        _vor = v; _u = v.U; _s = _u.Rechnung; _r = _s.R; _g = _s.G; _v = _s.V; _gef = _u.Gefahren; _gr = _gef.R; _k = v.K; _welt = _u.Welt; _er = er; _steilEisen = _r.Punkte.SteigeisenAb;
        LiesFelder(out _stufe, out _richtung, out _steil, out _firn, out _eis, out _grund, out _hang, out _fuerSchnee);
        _kraft = _g.Bausteine.Select(_r.BrauchtKraft).ToArray(); _duenn = _g.Bausteine.Select(_r.DuennesEis).ToArray();
        _droht = new byte[_g.N]; var gipfel = _g.Gipfel.Select(o => _g.Orte[o].Feld).ToHashSet();
        for (int f = 0; f < _g.N; f++)
            _droht[f] = (byte)((_g.LawinenRichtung[f] != 0 || _g.Serac[f] > 0 || _g.Stein[f] > 0 || _g.WechteMittel[f] > 0 || _g.WechteGross[f] > 0 || _g.Steil[f] >= _gr.Klein.ReisstAbGrad && _gef.Kleine.Kommt(f) ? VonOben : 0) | (_g.LawinenHang[f] != 0 ? Loest : 0) | (_gef.Spalten(f) > 0 ? Spalten : 0) | (_g.Wechte[f] > 0 ? Wechte : 0) | (_g.Grat[f] != 0 || gipfel.Contains(f) ? Blitz : 0));
        var t = _u.Treffer; for (int i = 0; i < 256; i++) (_serac[i], _wechteMittel[i], _wechteGross[i]) = (t.Serac(i), t.WechteVonOben(i, false), t.WechteVonOben(i, true));
        _stein = t.Stein(); _lawTot = t.LawineTot(false, 0, null); _lawTotWand = t.LawineTot(true, 0, null); _lawSchwer = _gr.Mitgerissen.Schwer / (1 - _gr.Mitgerissen.Tot);
        for (int i = 1; i < 8; i++) (_spalte[i], _spaltePartner[i]) = (t.Spalte(i), t.SpaltePartner(i));
    }

    // ---- Ein Stück und wie es dort zu einer Stunde ist ------------------------------------------------------------------------------------------

    /// <summary>Alles an einem Feld zu einer Stunde, was nicht davon abhängt, wer dort klettert.</summary>
    private struct Feldlage
    {
        public byte Fels, Eis, Fest;
        public bool Vereist, Firn, Weich, Griffig, Gefroren, Sturm, Unsichtig, AufSchnee, EisWeich;
        public Schneestufe Tief; public Untergrund Boden;
        public double FelsDazu, EisDazu, An, Grad, Wind, GehWind; public bool Orkan;
    }

    private sealed class Stundenlage { public int Stunde, Abgaenge; public Feldlage[] Feld = null!; }
    private sealed class Drohlage { public int Stunde, Abgaenge; public Gefahrenwerte[] Werte = null!; public bool[] Da = null!; }

    /// <summary>Ein Stück Weg, einmal nachgeschlagen.</summary>
    private sealed class Form
    {
        public Fernblick Von = null!; public Stelle St = null!; public double Gehen; public int N; public readonly (long Kennung, int Epoche, Stellenblick? Blick)[] Merk = new (long, int, Stellenblick?)[8]; public int MerkStelle; public int[] Feld = null!; public double[] Laenge = null!, Hoch = null!; public byte Droht; public double HVon, HBis; public (double, double, double, bool) Verbrauch;
        public readonly Stundenlage?[] Lagen = new Stundenlage?[8]; public int LageStelle; public readonly Drohlage?[] Drohungen = new Drohlage?[12]; public int DrohStelle;
        public (double Anteil, double Haelt)[]? SteckEigen, SteckFremd; public double[]? Schlaegt; public int SteckStand = -1;
    }
    private int _hakenstand;
    /// <summary>Irgendwo kam ein Haken dazu, was wo steckt, wird neu nachgesehen.</summary>
    public void NeueHaken() => _hakenstand++;
    /// <summary>Nur zum Prüfen: Jede Stelle wird auch mit der Rechnung des Kerns gerechnet, und die gilt dann.</summary>
    public Action<Stellenblick?, Stellenblick?, string>? Vergleicht { get; set; }

    private Form Von(Stelle st)
    {
        if (st.Fern is Form f && ReferenceEquals(f.Von, this)) return f;
        int n = st.Glieder.Length; f = n < _vorraetig.Length && _vorraetig[n] is { Count: > 0 } da ? da.Pop() : new Form { Von = this, N = n, Feld = new int[n], Laenge = new double[n], Hoch = new double[n] }; f.St = st; f.HVon = _g.Z[st.FeldVon]; f.HBis = _g.Z[st.FeldBis]; f.Droht = 0; f.SteckStand = -1; _benutzt.Add(f);
        for (int i = 0; i < n; i++) { var x = st.Glieder[i]; f.Feld[i] = x.Feld; f.Laenge[i] = x.LaengeM; f.Hoch[i] = x.Hoehenmeter; f.Droht |= _droht[x.Feld]; }
        f.Verbrauch = _k.VerbrauchAuf((f.HVon + f.HBis) / 2); f.Gehen = _s.GehAnteil(st); st.Fern = f; return f;
    }

    // Was zu einem Stück gemerkt ist, gilt nur für ein paar Stunden. Ist eine Tour vorbei, geht es zurück in den Vorrat, sonst wüchse der Speicher mit jeder Woche
    private readonly List<Form> _benutzt = new(); private readonly Stack<Form>?[] _vorraetig = new Stack<Form>?[40];
    internal void Raeume(int abWieVielen = 250)
    {
        if (_benutzt.Count < abWieVielen) return;
        foreach (var f in _benutzt)
        {
            f.St.Fern = null; f.St = null!; Array.Clear(f.Merk); foreach (var l in f.Lagen) if (l is not null) l.Stunde = int.MinValue; foreach (var d in f.Drohungen) if (d is not null) d.Stunde = int.MinValue; f.SteckEigen = f.SteckFremd = null; f.Schlaegt = null;
            if (f.N < _vorraetig.Length && (_vorraetig[f.N] ??= new()) is var v && v.Count < 200) v.Push(f);
        }
        _benutzt.Clear(); if (_hoehen.Count > 400) _hoehen.Clear(); if (_plaetze.Count > 200) _plaetze.Clear();
    }

    private Drohlage Drohung(Form m, int tagNr, DateOnly tag, int stunde)
    {
        int h = tagNr * 24 + stunde, ab = _welt.Schnee.Aenderung; foreach (var l in m.Drohungen) if (l is not null && l.Stunde == h && l.Abgaenge == ab) return l;
        var x = m.Drohungen[m.DrohStelle] ??= new Drohlage { Werte = new Gefahrenwerte[m.N], Da = new bool[m.N] }; x.Stunde = h; x.Abgaenge = ab; Array.Clear(x.Da); m.DrohStelle = (m.DrohStelle + 1) % m.Drohungen.Length; return x;
    }
    private static readonly int[] Keiner = Array.Empty<int>();
    /// <summary>Was an diesem Glied in dieser Stunde wirklich droht. Steine, die andere über ihnen lostreten, gibt es fern nicht.</summary>
    private ref Gefahrenwerte Echt(Form m, Drohlage d, int i, DateOnly tag, int tagNr, int stunde)
    {
        if (!d.Da[i]) { d.Da[i] = true; d.Werte[i] = Echt(m.Feld[i], tag, tagNr, stunde); }
        return ref d.Werte[i];
    }

    // ---- Wer klettert -----------------------------------------------------------------------------------------------------------------------------

    /// <summary>Was jemand gerade kann und dabeihat, einmal ausgerechnet, bis sich an ihm etwas ändert.</summary>
    private sealed class Kopf
    {
        public Mitglied M = null!; public Geher G = null!; public Koerper K = null!;
        public readonly double[] Fels = new double[11], Kraft = new double[11], Eis = new double[11], Koennen = new double[10], EisGeraet = new double[11];
        public double Abzug, Eisen, Pickel, VereistDazu, HandDazu, GehZeit, KletterZeit, MischWeg, MischSchnee, Nerven, Greift;
        public (double, double) Verbrauch; public bool Heil, HatEisen, KannAbseilen, Flasche, KenntWeg, Steigklemmen, KlemmenAlt; public int Stempel;
        // Woran man sieht, dass alles noch gilt
        private double _e, _v, _u, _h, _hu, _d, _a, _l; private int _n, _t, _s, _x; private long _leiden; private bool _f, _hand, _tot;
        public bool Gilt(Mitglied m)
        {
            var k = m.Koerper; long z = 0; var l = k._leiden; for (int i = 0; i < l.Count; i++) z = z * 31 + ((int)l[i].Art * 5 + (int)l[i].Stufe) * 1000L + (long)(l[i].Rest * 999) + (l[i].Geschient ? 7 : 0);
            bool ja = ReferenceEquals(M, m) && _e == k.Energie && _v == k.Verfassung && _u == k.Unterkuehlung && _h == k.Hoehenkrankheit && _hu == k.Hunger && _d == k.Durst && _a == k.Anpassung && _l == m.Geher.LastKg && _leiden == z && _n == k.Schmerztabletten && _t == k.HitzeTage && _s == k.Aufputschmittel && _x == k._dauer.Count && _f == k.Flasche && _hand == k.HandschuhWeg && _tot == k.Tot;
            if (!ja) (_e, _v, _u, _h, _hu, _d, _a, _l, _leiden, _n, _t, _s, _x, _f, _hand, _tot) = (k.Energie, k.Verfassung, k.Unterkuehlung, k.Hoehenkrankheit, k.Hunger, k.Durst, k.Anpassung, m.Geher.LastKg, z, k.Schmerztabletten, k.HitzeTage, k.Aufputschmittel, k._dauer.Count, k.Flasche, k.HandschuhWeg, k.Tot);
            return ja;
        }
    }
    private readonly Dictionary<Mitglied, Kopf> _koepfe = new(ReferenceEqualityComparer.Instance);

    private Kopf Lies(Mitglied m)
    {
        if (!_koepfe.TryGetValue(m, out var x)) _koepfe[m] = x = new Kopf();
        // Die Ausrüstung ändert sich nur, wenn etwas kaputtgeht oder herunterfällt, dann ruft jemand Vergiss
        if (x.Gilt(m) && x.M is not null) return x;
        var k = m.Koerper; var g = m.Geher; var p = _r.Punkte; var a = g.Ausstattung; x.M = m; x.G = g; x.K = k; x.Stempel = Vorausschau.Stempel(m); x.Flasche = k.Flasche; x.KenntWeg = g.KenntWeg;
        for (int i = 0; i < 10; i++) x.Koennen[i] = k.Koennen((Faehigkeit)i);
        for (int w = 0; w <= 10; w++) { x.Fels[w] = k.Koennen(Faehigkeit.Fels, w); x.Kraft[w] = k.Koennen(Faehigkeit.Kraft, w); x.Eis[w] = k.Koennen(Faehigkeit.Eis, w); }
        var geh = k.Gehen; var kl = k.Klettern; x.Heil = !k.Tot && geh.Kann == Kann.Selbst && kl.Kann == Kann.Selbst; x.GehZeit = geh.Zeit; x.KletterZeit = kl.Zeit; x.KannAbseilen = k.KannAbseilen;
        double ueb = x.Koennen[(int)Faehigkeit.Ueberleben]; bool Behelf(string t) => _s.Behelf(g, t); double Fehlt(string t, double ohne) => Behelf(t) ? p.Notbehelf : ohne;
        x.HatEisen = a.Hat(Teil.Steigeisen); x.Eisen = a[Teil.Steigeisen] is { } st ? st.Angeschlagen ? p.Angeschlagen : 0 : Fehlt(Teil.Steigeisen, p.OhneSteigeisen);
        x.Pickel = a[Teil.Pickel] is { } pi ? pi.Angeschlagen ? p.Angeschlagen : 0 : a.Hat(Teil.Eisgeraete) ? 0 : Fehlt(Teil.Pickel, p.OhnePickel); var eg = a[Teil.Eisgeraete];
        for (int w = 0; w <= 10; w++) x.EisGeraet[w] = w < _r.EisgeraeteAb ? x.Pickel : eg is not null ? eg.Werte.EisAbzug(w) + (eg.Angeschlagen ? p.Angeschlagen : 0) : p.EisOhneGeraete(w) + Fehlt(Teil.Eisgeraete, p.TeilFehlt);
        bool eisen = x.HatEisen, pickel = a.Hat(Teil.Pickel) || eg is not null; x.VereistDazu = (eisen || Behelf(Teil.Steigeisen)) && (pickel || Behelf(Teil.Pickel)) ? Math.Max(p.VereistOhneEisen, p.Vereist + (eisen ? 0 : p.Notbehelf) + (pickel ? 0 : p.Notbehelf)) : p.VereistOhneEisen;
        x.HandDazu = k.HandschuhWeg ? ueb >= p.NotbehelfAb ? p.Notbehelf : p.TeilFehlt : 0; x.Greift = pickel ? Math.Max(0, x.Koennen[(int)Faehigkeit.Eis] - 5) * _r.Sichern.FaengtJePunkt : double.NaN;
        x.Abzug = k.Stellenabzug(0); double au = x.Koennen[(int)Faehigkeit.Ausdauer], ei = x.Koennen[(int)Faehigkeit.Eis], ori = x.Koennen[(int)Faehigkeit.Orientierung]; x.MischWeg = _r.GehMischung(au, ei, ori, false); x.MischSchnee = _r.GehMischung(au, ei, ori, true);
        x.Steigklemmen = a.Hat(Teil.Steigklemmen); x.KlemmenAlt = a[Teil.Steigklemmen]?.Angeschlagen == true; x.Nerven = x.Koennen[(int)Faehigkeit.Nerven]; x.Verbrauch = _k.VerbrauchVon(k); return x;
    }
    private double Abzug(Kopf k, int feld) { double z = _g.Z[feld]; return z <= 6000 ? k.Abzug : k.K.Stellenabzug(z); }

    /// <summary>Etwas an der Ausrüstung oder am Wissen hat sich geändert, alles wird neu geschätzt.</summary>
    public void Vergiss() { _epoche++; _koepfe.Clear(); NeueHaken(); _hakenZahl = -1; }

    // ---- Die Aussicht an einer Stelle -----------------------------------------------------------------------------------------------------------------

    private int _epoche = 1; private readonly Kopf[][] _seile = { new Kopf[1], new Kopf[1], new Kopf[2], new Kopf[3], new Kopf[4], new Kopf[5], new Kopf[6], new Kopf[7], new Kopf[8] };
    private static long Mal(long h, long x) => unchecked((h ^ x) * 0x100000001B3L + (h >> 29));

    /// <summary>Wer am Seil ist, einmal gelesen, und daraus der Anfang der Kennung, unter der sich ein Stück eine Aussicht merkt.</summary>
    private (Kopf[] Koepfe, long Kennung) Seil(IReadOnlyList<Mitglied> seil, Technik technik, bool abwaerts, bool nachziehen, bool neuland)
    {
        int n = seil.Count; var k = n < _seile.Length ? _seile[n] : new Kopf[n]; long h = 1469598103934665603L; h = Mal(h, (int)technik * 8 + (abwaerts ? 1 : 0) + (nachziehen ? 2 : 0) + (neuland ? 4 : 0)); foreach (var x in seil) if (x.Geher.NurFrei) { h = Mal(h, 991); break; } if (seil[0].Geher.NurOhneSeil) h = Mal(h, 997); if (seil[0].Geher.NieFreiAllein) h = Mal(h, 1009); for (int i = 0; i < n; i++) { k[i] = Lies(seil[i]); h = Mal(h, k[i].Stempel); }
        return (k, Mal(Mal(h, _hakenstand), _welt.Schnee.Aenderung));
    }

    /// <summary>Wie <see cref="Vorausschau.Stelle"/>.</summary>
    public Stellenblick? Stelle(IReadOnlyList<Mitglied> seil, Stelle st, Technik technik, DateTime wann, bool abwaerts, Stellenlauf? lauf, bool nachziehen, bool neuland)
    {
        var (k, h) = Seil(seil, technik, abwaerts, nachziehen, neuland); return Eine(seil, k, h, st, technik, wann, abwaerts, lauf, nachziehen, neuland);
    }

    private Stellenblick? Eine(IReadOnlyList<Mitglied> seil, Kopf[] k, long h, Stelle st, Technik technik, DateTime wann, bool abwaerts, Stellenlauf? lauf, bool nachziehen, bool neuland)
    {
        bool neu = lauf is { Versuche: > 0 } or { Verfehlt: not null } or { Fortschritt: > 0 };
        if (Vergleicht is { } sieh)
        {
            var w = neu ? wann : DateTime.UnixEpoch.AddHours((int)((wann - DateTime.UnixEpoch).TotalHours / 2) * 2 + 1); var genau = _vor.RechneGenau(seil, st, technik, w, abwaerts, neu ? lauf : null, nachziehen, neuland); NeueHaken(); var ich = Rechne(seil, k, st, technik, w, abwaerts, neu ? lauf : null, nachziehen, neuland);
            sieh(genau, ich, $"{technik} {(abwaerts ? "ab" : "auf")} Wert {st.Wert} {w:dd.MM. HH:mm} n {seil.Count} lauf {(neu ? lauf!.Verfehlt : null)}{(_nurZeit ? " nur Zeit" : "")}"); return genau;
        }
        if (neu) return Rechne(seil, k, st, technik, wann, abwaerts, lauf, nachziehen, neuland);
        var m = Von(st); long fach = (wann.Ticks - DateTime.UnixEpoch.Ticks) / (2 * TimeSpan.TicksPerHour); h = Mal(h, fach); var mitte = DateTime.UnixEpoch.AddTicks((fach * 2 + 1) * TimeSpan.TicksPerHour);
        for (int i = 0; i < m.Merk.Length; i++) if (m.Merk[i].Kennung == h && m.Merk[i].Epoche == _epoche) return m.Merk[i].Blick;
        var b = Rechne(seil, k, st, technik, mitte, abwaerts, null, nachziehen, neuland); m.Merk[m.MerkStelle] = (h, _epoche, b); m.MerkStelle = (m.MerkStelle + 1) % m.Merk.Length; return b;
    }

    /// <summary>Wie <see cref="Vorausschau.Strecke"/>. Beim Planen zählen nur Zeit und Kraft, was von außen droht, wird gar nicht erst gerechnet.</summary>
    internal Streckenplan Strecke(IReadOnlyList<Mitglied> seil, Weg weg, DateTime wann, bool abwaerts, bool nachziehen, bool neuland)
    {
        int m = weg.Stellen.Count, n = seil.Count; var h = new double[m + 1]; var e = new double[m + 1][]; e[m] = new double[n]; var t = Technik.Ueblich; var (k, kenn) = Seil(seil, t, abwaerts, nachziehen, neuland); kenn = Mal(kenn, 77); _nurZeit = true;
        try
        {
            for (int i = m - 1; i >= 0; i--)
            {
                var s = Eine(seil, k, kenn, weg.Stellen[i], t, wann, abwaerts, null, nachziehen, neuland); e[i] = new double[n]; h[i] = h[i + 1] + (s?.Stunden ?? weg.Stellen[i].Minuten / 60); for (int j = 0; j < n; j++) e[i][j] = e[i + 1][j] + (s?.Energie[j] ?? weg.Stellen[i].Minuten / 60 * 5);
            }
        }
        finally { _nurZeit = false; }
        return new Streckenplan { Weg = weg, Wer = seil.Select(l => l.Nummer).ToArray(), StundenAb = h, EnergieAb = e };
    }

    /// <summary>Wie <see cref="Vorausschau.Stueck"/>. Wer am Seil ist, wird dabei nur einmal gelesen.</summary>
    internal Stueckblick? Stueck(IReadOnlyList<Mitglied> seil, Weg weg, int von, Technik technik, DateTime jetzt, bool abwaerts, bool zelt, Stellenlauf? lauf, bool nachziehen, bool neuland, int hoechstens)
    {
        int n = seil.Count, haken = 0; bool gleich = false; var heil = new double[n]; Array.Fill(heil, 1); var energie = new double[n]; var summe = new double?[n]; double stunden = 0, sturz = 1, draussen = 1; int i = von; var (_, dunkel) = _vor.Hell(jetzt); bool warHell = jetzt < dunkel; var (k0, h) = Seil(seil, technik, abwaerts, nachziehen, neuland); var stellen = weg.Stellen;
        for (; i < stellen.Count && i - von < hoechstens; i++)
        {
            var st = stellen[i]; var wann = jetzt.AddHours(stunden); var s = Eine(seil, k0, h, st, technik, wann, abwaerts, i == von ? lauf : null, nachziehen, neuland); if (s is null) return null;
            if (i > von && warHell && wann.AddHours(s.Stunden) > dunkel) { bool sicher = _vor.SichererPlatz(seil, st.FeldVon, zelt, wann); if (sicher) { if (s.Wie.MitHaken) haken++; break; } k0 = Seil(seil, technik, abwaerts, nachziehen, neuland).Koepfe; }
            stunden += s.Stunden; sturz *= 1 - s.Sturz; draussen *= 1 - s.Draussen; if (s.Wie.MitHaken) { haken++; gleich |= i == von; }
            for (int k = 0; k < n; k++) { heil[k] *= 1 - s.Schlimm[k]; energie[k] += s.Energie[k]; if (s.Summe[k] is double x && !(summe[k] <= x)) summe[k] = x; }
            if (st.Ort >= 0) { i++; break; }
        }
        var an = jetzt.AddHours(stunden); for (int k = 0; k < n; k++) heil[k] = 1 - heil[k]; int feld = stellen[Math.Min(i, stellen.Count) - 1].FeldBis;
        return new Stueckblick(technik, von, i, stunden, an, heil, 1 - sturz, 1 - draussen, energie, summe, _vor.Erwartet(feld, jetzt, an, _vor.MerktStunden(seil)), _vor.Lage(feld, an).Dunkel && (warHell || an.Date == jetzt.Date && _vor.Lage(feld, jetzt).Dunkel), haken, gleich);
    }

    private double _hakenZahl = -1;
    /// <summary>Jemand weiß mehr über den Berg: Alles wird neu geschätzt, wie beim Spieler. Was wo steckt, nur wenn Haken dazukamen.</summary>
    internal void NeuesWissen(double haken) { _epoche++; if (haken != _hakenZahl) { _hakenZahl = haken; NeueHaken(); } }

    /// <summary>Was beim Klettern selbst herauskommt, je Person.</summary>
    private sealed class Klettern
    {
        public bool Geht; public double Stunden, Klappt, AmEnde, Fehl, Plan; public int Vorn; public readonly double[] Sturz = new double[8], Tot = new double[8];
        /// <summary>Chance, dass jeder gleich beim ersten Versuch glatt hinüberkommt.</summary>
        public double Glatt; public Seilart Art;
        /// <summary>Die eine Aussicht oder, mit Chance v, die andere.</summary>
        public void Mische(Klettern b, double v, int n)
        {
            double M(double x, double y) => (1 - v) * x + v * y; Stunden = M(Stunden, b.Stunden); Klappt = M(Klappt, b.Klappt); AmEnde = M(AmEnde, b.AmEnde); Fehl = M(Fehl, b.Fehl); Plan = M(Plan, b.Plan); Glatt = M(Glatt, b.Glatt);
            for (int i = 0; i < n; i++) (Sturz[i], Tot[i]) = (M(Sturz[i], b.Sturz[i]), M(Tot[i], b.Tot[i]));
        }
    }
    private readonly Klettern[] _vorrat = Enumerable.Range(0, 24).Select(_ => new Klettern()).ToArray(); private int _vorratStelle;
    private Klettern Leer() { var x = _vorrat[_vorratStelle++]; x.Geht = false; return x; }

    private Stellenblick? Rechne(IReadOnlyList<Mitglied> seil, Kopf[] k, Stelle st, Technik technik, DateTime wann, bool abwaerts, Stellenlauf? lauf, bool nachziehen, bool neuland)
    {
        if (st.Pendel is not null || k.Length == 1 && Vorausschau.BleibtAmSeil(k[0].G, st)) return _vor.RechneGenau(seil, st, technik, wann, abwaerts, lauf, nachziehen, neuland);
        foreach (var x in k) if (!x.Heil) return _vor.RechneGenau(seil, st, technik, wann, abwaerts, lauf, nachziehen, neuland);
        if (k.Length > 4 || _u.Fixseile.Liegt(st) || lauf is not null && k.Any(x => lauf.IstOben(x.G))) return _vor.RechneGenau(seil, st, technik, wann, abwaerts, lauf, nachziehen, neuland);
        _vorratStelle = 0; int n = k.Length; var (tag, uhr) = Vorausschau.Zeit(wann); var m = Von(st); var l = Lage(m, tag, uhr);
        // Orkan am Grat ist selten, das rechnet die genaue Rechnung
        for (int i = 0; i < m.N; i++) if (l[i].Orkan && _s.OrkanWirftUm(m.Feld[i], tag, uhr)) return _vor.RechneGenau(seil, st, technik, wann, abwaerts, lauf, nachziehen, neuland);
        var hell = _welt.Wetter.Hell(_welt.Zone, tag); bool dunkel = hell is not var (hv, hb) || uhr < hv || uhr >= hb; var gang = technik == Technik.Schnell ? Gangart.Schnell : Gangart.Normal;
        Span<double> last = stackalloc double[n], summe = stackalloc double[n]; Span<int> feld = stackalloc int[n]; bool spurDa = _welt.Spuren.Anzahl > 0;
        if (!st.Klettern)
        {
            Span<Spurstand> spur = m.N <= 64 ? stackalloc Spurstand[m.N] : new Spurstand[m.N]; spur.Clear(); if (spurDa) for (int i = 0; i < m.N; i++) if (l[i].Tief != Schneestufe.Keiner || (_droht[m.Feld[i]] & Spalten) != 0) spur[i] = _welt.Spuren.Stand(m.Feld[i], tag, uhr);
            double t = 0; for (int i = 0; i < n; i++) { last[i] = LastAnteil(k[i], m, l); if (last[i] > _r.LastHoechstens + 1e-9) return null; t = Math.Max(t, Gehzeit(k[i], m, l, gang, spur, last[i])); }
            var wie = Wie(Seilart.Gesichert, abwaerts, gang, false); if (WieWeit(k, m, tag, uhr) is > Abstand.Zusammen and var ab) { wie = wie with { Abstand = ab }; t += _u.AbstandKostet(st, ab, n, t); } return Fertig(seil, k, m, l, wie, false, tag, uhr, t, 0, 1, null, 0, last, default, spur);
        }
        // ---- Klettern
        Geraet? sg = Beste(k, Teil.Seil), fs = Beste(k, Teil.Felssicherung), eg = Beste(k, Teil.Eisgeraete); bool nach = nachziehen && Beste(k, Teil.Nachzug) is not null;
        Span<double> lastEcht = stackalloc double[n]; bool zuSchwer = false; for (int i = 0; i < n; i++) { lastEcht[i] = LastAnteil(k[i], m, l); last[i] = nach ? 0 : lastEcht[i]; zuSchwer |= last[i] > _r.LastHoechstens + 1e-9; }
        bool spurGut = spurDa && Spur(m, tag, uhr); Span<double> ohne = stackalloc double[n]; string? linie = st.Linie;
        for (int i = 0; i < n; i++) { (summe[i], feld[i]) = Summe(k[i], m, l, abwaerts, spurGut, last[i], linie, dunkel); ohne[i] = !spurGut && last[i] <= _r.LastSchwerAb ? summe[i] : Summe(k[i], m, l, abwaerts, false, 0, linie, dunkel).Item1; }
        double v = lauf?.Verfehlt is null ? Verfehlt(k, l[0], dunkel, gang) : 0; bool schon = lauf?.Verfehlt == true;
        Vorgehen? wahl = null; Klettern? beste = null; double sturz = 0, zeit = double.PositiveInfinity, spuertAb = Vorausschau.SpuertAb(_er, _g.Z[st.FeldVon]), jeStunde = -1;
        // Wie in der Vorausschau: Ist keine Art sicher, zählt auch, was in der Zeit von oben kommt (FIX-16)
        double Alles(double r, double h) { if (jeStunde < 0) { double probe = Math.Max(.1, h); Drohen(k, m, l, tag, uhr, probe, false, sg is null ? 1 : n, Wie(Seilart.Gesichert, abwaerts, gang, false), 0, 0, default, out var heil, out _); jeStunde = -Math.Log(Math.Max(1e-12, heil.Alles)) / probe; } return 1 - (1 - r) * Math.Exp(-jeStunde * h); }

        // Haken als eigene Wahl heißt: an jedem Haken hochziehen. Sonst wählen sie selbst den schnelleren Weg, außer der Schalter Frei ist an
        bool geht = !abwaerts && fs is not null | HakenOhneEigene(m) && sg is not null && Beste(k, Teil.Trittleitern) is not null && HatFels(m), mitHaken = geht && technik == Technik.Haken, auchHaken = geht && technik != Technik.Haken && NiemandNurFrei(k);
        if (st.Abseilen && abwaerts && k.All(x => x.KannAbseilen) && sg is not null) { }
        else if (mitHaken)
        {
            var e = Leer(); var wieH = new Vorgehen { MitHaken = true, Nachziehen = nachziehen, NeueLinie = neuland, Gangart = Gangart.Normal };
            if (!zuSchwer) MitHaken(e, k, m, l, tag, uhr, dunkel, last, lauf, v, schon, nach, neuland, sg, fs, eg);
            if (e.Geht) (wahl, beste, zeit, sturz) = (wieH, e, e.Stunden, Schlimmster(e, n));
        }
        else if (!zuSchwer)
        {
            void Pruefe(Klettern e, Seilart art, ref Vorgehen? wa, ref Klettern? be, ref double zt, ref double stz)
            {
                if (!e.Geht) return; double r = Schlimmster(e, n); bool gut = r < spuertAb, bisher = wa is not null && stz < spuertAb;
                if (wa is null || gut && (!bisher || e.Stunden < zt) || !gut && !bisher && Alles(r, e.Stunden) < Alles(stz, zt)) (wa, be, zt, stz) = (Wie(art, abwaerts, gang, nachziehen), e, e.Stunden, r);
            }
            bool scheut = n == 1 && k[0].G.NieFreiAllein && !k[0].G.NurOhneSeil;
            if ((technik != Technik.Gesichert || n < 2) && !scheut) { var e = Leer(); Frei(e, Seilart.OhneSeil, k, m, l, tag, uhr, summe, feld, last, abwaerts, gang, lauf, v, schon, spurGut, nach, false, sg, fs, eg); Pruefe(e, Seilart.OhneSeil, ref wahl, ref beste, ref zeit, ref sturz); }
            if (n > 1 && technik != Technik.Gesichert && !(wahl is not null && sturz < spuertAb)) { var e = Leer(); Frei(e, Seilart.Gleichzeitig, k, m, l, tag, uhr, summe, feld, last, abwaerts, gang, lauf, v, schon, spurGut, nach, false, sg, fs, eg); Pruefe(e, Seilart.Gleichzeitig, ref wahl, ref beste, ref zeit, ref sturz); }
            if ((n > 1 || !k[0].G.NurOhneSeil) && !(wahl is not null && sturz < spuertAb)) { var e = Leer(); Frei(e, Seilart.Gesichert, k, m, l, tag, uhr, summe, feld, last, abwaerts, gang, lauf, v, schon, spurGut, nach, false, sg, fs, eg); Pruefe(e, Seilart.Gesichert, ref wahl, ref beste, ref zeit, ref sturz); }
            if (wahl is { Seil: Seilart.Gesichert } && !abwaerts && n > 1 && beste!.AmEnde < 1 - 1e-9)
            {
                var e = Leer(); Frei(e, Seilart.Gesichert, k, m, l, tag, uhr, summe, feld, last, abwaerts, gang, lauf, v, schon, spurGut, nach, true, sg, fs, eg);
                if (e.Geht && e.Stunden * beste.AmEnde < beste.Stunden * e.AmEnde) (wahl, beste) = (wahl with { Ziehen = true }, e);
            }
            if (scheut && abwaerts && wahl is null && !(sg is not null && k.All(x => x.KannAbseilen))) { var e = Leer(); Frei(e, Seilart.OhneSeil, k, m, l, tag, uhr, summe, feld, last, abwaerts, gang, lauf, v, schon, spurGut, nach, false, sg, fs, eg); Pruefe(e, Seilart.OhneSeil, ref wahl, ref beste, ref zeit, ref sturz); }
            if (auchHaken && (wahl is null || beste!.Klappt <= Vorausschau.HakenAbChance))
            {
                var e = Leer(); MitHaken(e, k, m, l, tag, uhr, dunkel, last, lauf, v, schon, nach, neuland, sg!, fs, eg);
                if (e.Geht)
                {
                    double r = Schlimmster(e, n); bool gut = r < spuertAb, bisher = wahl is not null && sturz < spuertAb;
                    if (wahl is null || gut && !bisher && e.Stunden <= 4 * beste!.Stunden && Alles(r, e.Stunden) < Alles(sturz, beste.Stunden) || (gut || !bisher) && e.Stunden / Math.Max(.01, e.AmEnde) < beste!.Stunden / Math.Max(.01, beste.AmEnde))
                        (wahl, beste, sturz) = (new Vorgehen { MitHaken = true, Nachziehen = nachziehen, NeueLinie = neuland, Gangart = Gangart.Normal }, e, r);
                }
            }
        }
        bool gescheitert = lauf is { Versuche: > 0 };
        if (abwaerts && (st.ZumAbseilen || wahl is null || gescheitert) && !(wahl is not null && sturz < spuertAb && !gescheitert) && sg is not null && k.All(x => x.KannAbseilen))
        {
            var (t, fehler) = Abseilen(k, m, l, dunkel, sg); double f = 0; foreach (double x in fehler) f = Math.Max(f, x);
            if (wahl is null || gescheitert || f < spuertAb || f < sturz) { wahl = Wie(Seilart.Gesichert, true, Gangart.Normal, false); return Fertig(seil, k, m, l, wahl, true, tag, uhr, t, 0, 0, null, 0, lastEcht, fehler, default); }
        }
        if (wahl is null) return null;
        // Die anderen gehen am Seil von oben und haben einen Punkt mehr, mit Steigklemmen müssen sie gar nicht klettern
        var su = new double?[n]; { int vorn = 0; Span<double> p = stackalloc double[n]; for (int i = 0; i < n; i++) { p[i] = (wahl.MitHaken ? SummeHaken(k[i], m, l, fs is not null, dunkel).Item1 : ohne[i]) - (schon ? 1 : 0); if (p[i] > p[vorn]) vorn = i; } for (int i = 0; i < n; i++) su[i] = i == vorn || wahl.Seil != Seilart.Gesichert && !wahl.MitHaken ? p[i] : k[i].Steigklemmen && !abwaerts ? null : p[i] + (wahl.Ziehen ? 2 : 1); }
        for (int i = 0; i < n; i++) last[i] = nachziehen ? 0 : lastEcht[i];
        return Fertig(seil, k, m, l, wahl, false, tag, uhr, beste!.Stunden, beste.Fehl, beste.AmEnde, beste, beste.Vorn, last, default, default, su);
    }

    private readonly Vorgehen?[] _wie = new Vorgehen?[64];
    private Vorgehen Wie(Seilart art, bool ab, Gangart gang, bool nach) => _wie[(int)art * 16 + (ab ? 8 : 0) + (nach ? 4 : 0) + (int)gang] ??= new Vorgehen { Seil = art, Abwaerts = ab, Gangart = gang, Nachziehen = nach };
    private static double Schlimmster(Klettern e, int n) { double r = 0; for (int i = 0; i < n; i++) r = Math.Max(r, 1 - (1 - e.Sturz[i])); return r; }
    private static Geraet? Beste(Kopf[] k, string teil) { Geraet? b = null; foreach (var x in k) if (x.G.Ausstattung[teil] is { } g && (b is null || g.Modell.KaufbarAb > b.Modell.KaufbarAb || g.Modell.KaufbarAb == b.Modell.KaufbarAb && g.Zustand < b.Zustand)) b = g; return b; }
    private static bool NiemandNurFrei(Kopf[] k) { foreach (var x in k) if (x.G.NurFrei) return false; return true; }
    private bool HatFels(Form m) { foreach (int f in m.Feld) if (_g.Fels[f] >= 3) return true; return false; }
    /// <summary>Ohne eigene Haken geht es nur, wo überall schon einer steckt.</summary>
    private bool HakenOhneEigene(Form m) { var s = Steckt(m, false); for (int i = 0; i < m.N; i++) if (_g.Fels[m.Feld[i]] >= 3 && s[i].Anteil < 1 - 1e-9) return false; return true; }

    private (double Anteil, double Haelt)[] Steckt(Form m, bool eigene)
    {
        if (m.SteckStand != _hakenstand) (m.SteckEigen, m.SteckFremd, m.Schlaegt, m.SteckStand) = (null, null, null, _hakenstand);
        if ((eigene ? m.SteckEigen : m.SteckFremd) is { } da) return da; var r = new (double, double)[m.N]; for (int i = 0; i < r.Length; i++) r[i] = _s.Steckt(m.Feld[i], eigene);
        if (eigene) m.SteckEigen = r; else m.SteckFremd = r; return r;
    }

    /// <summary>Die schlechteste Spur auf den Feldern der Stelle, auf denen Schnee liegt. Wahr, wenn sie überall gut ist.</summary>
    private bool Spur(Form m, DateOnly tag, double uhr) { bool eine = false; foreach (int f in m.Feld) if (_firn[f] || _eis[f]) { eine = true; if (_welt.Spuren.Stand(f, tag, uhr) != Spurstand.Gut) return false; } return eine; }

    // ---- Summen, Last und Zeit ---------------------------------------------------------------------------------------------------------------------------

    private (double, int) Summe(Kopf k, Form m, Feldlage[] l, bool abwaerts, bool spur, double last, string? linie, bool dunkel)
    {
        double b = double.PositiveInfinity; int feld = 0; var p = _r.Punkte; double geuebt = k.G.Eingeuebt; if (linie is not null && k.G.Geuebt.Count > 0 && k.G.Geuebt.TryGetValue(linie, out var ge)) geuebt = Math.Max(geuebt, p.Geuebt(ge));
        for (int i = 0; i < m.N; i++)
        {
            int f = m.Feld[i]; ref var x = ref l[i]; if (m.St.Klettern && Math.Max(_g.Fels[f], _g.Eis[f]) < 3) continue;
            int fels = x.Fels, eis = x.Eis, wert = Math.Max(fels, eis); if (x.Vereist) eis = Math.Max(eis, fels); double sf = double.NaN, se = double.NaN, s;
            if (fels > 0) { var mk = _kraft[_g.Baustein[f]] ? _r.KoennenFelsKraft : _r.KoennenFels; sf = mk.Fels * k.Fels[fels] + mk.Kraft * k.Kraft[fels] - _r.Schwere(fels) + (x.Vereist ? k.VereistDazu : 0) + x.FelsDazu; }
            if (eis > 0)
            {
                se = _r.KoennenEis.Eis * k.Eis[eis] + _r.KoennenEis.Kraft * k.Kraft[eis] - _r.Schwere(eis);
                if (!x.Vereist) { se += (_g.Steil[f] >= _steilEisen ? k.Eisen : 0) + k.EisGeraet[eis] + x.EisDazu; if (!spur) se += x.Firn ? x.Griffig && k.HatEisen ? p.FirnGriffig : 0 : x.Tief > Schneestufe.Keiner ? p.NeuschneeAufEis : 0; else se += p.GuteStufen; }
            }
            s = fels > 0 ? eis > 0 ? _r.SchwaechereSeite * Math.Min(sf, se) + (1 - _r.SchwaechereSeite) * Math.Max(sf, se) : sf : eis > 0 ? se : 10;
            s -= Abzug(k, f); if (x.Gefroren) s += k.HandDazu; s += x.Wind; if (dunkel) s += k.KenntWeg || _firn[f] ? p.DunkelBekannt : p.Dunkel; if (last > _r.LastSchwerAb) s += p.LastSchwer;
            if (geuebt > 0) s += Math.Min(geuebt, wert <= 6 ? p.EinuebenBis6 : p.EinuebenMax); if (abwaerts) s += _r.AbkletternPunkte;
            if (s < b) (b, feld) = (s, i);
        }
        return (b, feld);
    }

    private (double, int) SummeHaken(Kopf k, Form m, Feldlage[] l, bool eigene, bool dunkel)
    {
        double b = double.PositiveInfinity; int feld = 0; var h = _r.Haken; var p = _r.Punkte; var st = Steckt(m, eigene);
        for (int i = 0; i < m.N; i++)
        {
            int f = m.Feld[i]; if (_g.Fels[f] < 3) continue; ref var x = ref l[i]; int wert = h.Wert(st[i].Anteil >= 1 - 1e-9 ? 0 : _s.Risse(f));
            double s = h.Fels * k.K.Koennen(Faehigkeit.Fels, wert) + h.Risiko * k.K.Koennen(Faehigkeit.Risiko, wert) + h.Ausdauer * k.K.Koennen(Faehigkeit.Ausdauer, wert) - wert - Abzug(k, f);
            if (x.Fest >= 2) s += p.Bruechig; if (x.Grad < p.GrosseKaelte) s += p.KlammeFinger; s += x.Wind; if (dunkel) s += k.KenntWeg ? p.DunkelBekannt : p.Dunkel; if (s < b) (b, feld) = (s, i);
        }
        return (b, feld);
    }

    private double LastAnteil(Kopf k, Form m, Feldlage[] l)
    {
        if (k.G.LastKg <= 0) return 0; double kraft = k.Koennen[(int)Faehigkeit.Kraft], kann = double.PositiveInfinity;
        for (int i = 0; i < m.N; i++)
        {
            int f = m.Feld[i]; var wo = Math.Max(_g.Fels[f], _g.Eis[f]) >= 3 ? _g.Fels[f] >= 3 && _g.Wand[f] > 0 && _g.Steil[f] >= _r.BigwallAb ? Bewegungsregeln.Lastgelaende.Bigwall : Bewegungsregeln.Lastgelaende.Steil : l[i].AufSchnee ? Bewegungsregeln.Lastgelaende.Schnee : Bewegungsregeln.Lastgelaende.Weg;
            kann = Math.Min(kann, _r.KannTragen(kraft, _g.Z[f], wo));
        }
        return kann <= 0 ? double.PositiveInfinity : k.G.LastKg / kann;
    }

    private double Gehzeit(Kopf k, Form m, Feldlage[] l, Gangart gang, ReadOnlySpan<Spurstand> spur, double last)
    {
        double t = 0;
        for (int i = 0; i < m.N; i++)
        {
            int f = m.Feld[i]; ref var x = ref l[i]; var (tief, fertig) = Stellenrechnung.Tiefe(x.Tief, spur[i]); double mi = x.AufSchnee ? k.MischSchnee : k.MischWeg;
            t += _r.GehStunden(mi, m.Laenge[i], m.Hoch[i]) * _r.BodenMal(Math.Max(_g.Fels[f], _g.Eis[f]), x.Boden, tief, fertig) * _r.GangartZeit(gang, mi, _g.Z[f]) * _r.HoeheMal(_g.Z[f], k.Flasche, m.Hoch[i] < 0) * x.GehWind;
        }
        return t * _r.LastZeit(last) * k.GehZeit;
    }

    private double Kletterzeit(Kopf k, Form m, Feldlage[] l, int i, double summe, Seilart art, bool abwaerts, Gangart gang, bool spur, double last)
    {
        int f = m.Feld[i], fels = _g.Fels[f], eis = _g.Eis[f]; ref var x = ref l[i]; double an = x.An, min = 0;
        if (an < 1) min += (1 - an) * _r.KletterMinuten(art, fels) * _r.JahrMal(_s.Jahr) * (gang == Gangart.Normal ? 1 : _r.GangartZeit(gang, _r.MischFels.Fels * k.Koennen[(int)Faehigkeit.Fels] + _r.MischFels.Ausdauer * k.Koennen[(int)Faehigkeit.Ausdauer], _g.Z[f]));
        if (an > 0)
        {
            double geraet = eis >= _r.EisgeraeteAb ? k.G.Ausstattung[Teil.Eisgeraete]?.Werte.EisZeit ?? _r.OhneEisgeraeteZeit : _r.JahrMal(_s.Jahr), z = _r.KletterMinuten(art, eis) * geraet * (gang == Gangart.Normal ? 1 : _r.GangartZeit(gang, _r.MischEis.Eis * k.Koennen[(int)Faehigkeit.Eis] + _r.MischEis.Ausdauer * k.Koennen[(int)Faehigkeit.Ausdauer], _g.Z[f]));
            if (_firn[f] || _eis[f]) z *= _r.SchneeMal(x.Tief, spur); if (x.Firn) z *= _r.FirnMal(eis, abwaerts); if (_firn[f] || _eis[f]) z *= _r.FlachMal(eis, abwaerts, m.St.LaengeM, m.St.Hoehenmeter); min += an * z;
        }
        return min / 60 * m.St.LaengeM / 100 * _r.SummeZeit(summe) * _r.HoeheMal(_g.Z[f], k.Flasche, true) * _r.LastZeit(last) * (abwaerts ? _r.AbkletternZeit : 1) * k.KletterZeit;
    }

    private double Verfehlt(Kopf[] k, in Feldlage x, bool dunkel, Gangart gang)
    {
        bool schlecht = x.Unsichtig || dunkel; double o = double.NegativeInfinity; bool kennt = false; foreach (var y in k) { kennt |= y.KenntWeg; o = Math.Max(o, y.Koennen[(int)Faehigkeit.Orientierung]); }
        return kennt && !schlecht ? 0 : _u.VerfehltBei(o, dunkel, gang);
    }

    private (double, double[]) Abseilen(Kopf[] k, Form m, Feldlage[] l, bool dunkel, Geraet seil)
    {
        var a = _r.Abseilen; double n = m.St.LaengeM / _r.Sichern.SeillaengeM * (seil.Halb ? 2 : 1); var r = new double[k.Length]; bool sturm = l[0].Sturm;
        for (int i = 0; i < r.Length; i++) r[i] = 1 - Math.Pow(1 - a.Fehler * (k[i].K.Energie < a.WenigEnergie ? a.WenigEnergieMal : 1) * (dunkel ? a.DunkelMal : 1) * (sturm ? a.SturmMal : 1), n);
        return (n * (a.StundenZuZweit + a.StundenJeWeiterer * Math.Max(0, k.Length - 2)), r);
    }
}
