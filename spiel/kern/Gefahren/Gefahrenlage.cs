using System.Numerics;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Gefahren;

/// <summary>Was von oben kommen oder einschlagen kann. Die Reihenfolge legt auch die festen Würfe fest.</summary>
public enum Einschlag : byte { Lawine, Serac, Stein, WechteMittel, WechteGross, Blitz, Klein }
/// <summary>Die Gefahren, bei denen gutes Einschätzen auch mitten darin etwas hilft, in dieser Reihenfolge in den Daten und auf der Expedition.</summary>
public enum Gefahrensorte : byte { Sturz, Stein, Eis, Lawine }

/// <summary>Die Gefahren an einem Feld zu einer Stunde. Alles, was von selbst kommt, ist die Chance je Stunde, dass es einen dort trifft.</summary>
/// <param name="LawineLoesen">Chance, selbst eine auszulösen, wenn man 100 m in diesem Hang geht.</param>
/// <param name="Spalte">Chance je 100 m für den, der vorn geht, wenn er nichts erkennt.</param>
/// <param name="Wechte">Chance je 100 m, dass die Wechte unter dem Vordersten bricht, wenn er sie nicht erkennt.</param>
public readonly record struct Gefahrenwerte(double Lawine, double Serac, double Stein, double WechteMittel, double WechteGross, double Blitz, double LawineLoesen, double Spalte, double Wechte)
{
    /// <summary>So viele kleine Lawinen laufen je Stunde über das Feld (LAWINEN L4). Sie sind nur für den schlimm, der im Steilen ungesichert ist.</summary>
    public double Klein { get; init; }
    /// <summary>Die Stufe, von der von oben am meisten droht, und die des Hangs, in dem man steht (LAWINEN L5).</summary>
    public Lawinenstufe StufeOben { get; init; }
    public Lawinenstufe StufeHier { get; init; }
    /// <summary>Chance je Stunde, dass dort irgendetwas trifft.</summary>
    public double JeStunde => Lawine + Serac + Stein + WechteMittel + WechteGross + Blitz;
    public double Von(Einschlag e) => e switch { Einschlag.Lawine => Lawine, Einschlag.Serac => Serac, Einschlag.Stein => Stein, Einschlag.WechteMittel => WechteMittel, Einschlag.WechteGross => WechteGross, _ => Blitz };
}

/// <summary>
/// Was wirklich an einem Feld los ist (P101 bis P104, P111 bis P114) und was jemand davon weiß. Wo etwas herunterkommt, steht in der Karte, wie oft, hängt an Schnee, Wetter und Uhrzeit.
/// </summary>
public sealed class Gefahrenlage
{
    public Gefahrenregeln R { get; }
    public Wechten Wechten { get; }
    /// <summary>Wer gerade wo klettert und Steine lostreten kann.</summary>
    public Kletternde Kletternde { get; }
    /// <summary>Wohin die Lawine eines Hangs läuft.</summary>
    public Lawinenhaenge Haenge { get; }
    public KleineLawinen Kleine { get; }
    private readonly Stellenrechnung _s;
    private readonly Verhaeltnisse _v;
    private readonly Gelaende _g;
    private readonly WeltAmBerg _welt;
    private readonly FesterWurf _wurf, _wann, _woher;
    private readonly bool[] _gipfel;

    public Gefahrenlage(Stellenrechnung s, Gefahrenregeln r)
    {
        _s = s; _v = s.V; _g = s.G; _welt = _v.Welt; R = r; Wechten = new Wechten(_v, r); Kletternde = new Kletternde(_g, r); Haenge = new Lawinenhaenge(_g, r); Kleine = new KleineLawinen(_g, r, _v);
        _wurf = new FesterWurf($"{_welt.Wetter.Saat}|gefahr"); _wann = new FesterWurf($"{_welt.Wetter.Saat}|gefahr wann"); _woher = new FesterWurf($"{_welt.Wetter.Saat}|gefahr woher");
        _gipfel = new bool[_g.N];
        foreach (int o in _g.Gipfel) if (_g.Orte[o].Feld >= 0) _gipfel[_g.Orte[o].Feld] = true;
    }

    // ---- Was wirklich da ist ---------------------------------------------------------------------------------------------------------------

    /// <param name="wer">Wer dort ist. Steine von oben kommen nur von anderen.</param>
    /// <param name="beginn">Seit wann sie dort sind (<see cref="Kletternde.Zeit"/>). Dann zählen nur Seilschaften, die schon vorher oben waren.</param>
    public Gefahrenwerte Echt(int f, DateOnly tag, double uhr, IReadOnlyList<int>? wer = null, double? beginn = null) => Echt(f, tag, uhr, wer, beginn, true);
    private Gefahrenwerte Echt(int f, DateOnly tag, double uhr, IReadOnlyList<int>? wer, double? beginn, bool vonOben)
    {
        var w = _v.Um(f, tag, uhr); (tag, uhr) = Verhaeltnisse.Zeit(tag, uhr);
        var (mittel, gross) = _g.WechteMittel[f] > 0 || _g.WechteGross[f] > 0 ? Wechten.BrichtJeTag(f, tag, uhr) : default;
        int haengt = _g.Wechte[f] > 0 ? Wechten.Haengt(f, tag) : 0;
        double lawine = LawinenJeTag(f, tag, uhr, out var oben), loesen = LoestAus(f, tag, uhr, 100, false, out var hier);
        return new Gefahrenwerte(
            lawine / 24 * SchneeSchmelze(f, w, tag, uhr), _g.Serac[f] * R.SeracKarte / 24 * EisSchmelze(f, w, tag, uhr), Math.Min(1, Stein(f, w, tag, uhr) * (vonOben && _g.Stein[f] > 0 && Kletternde.Ueber(f, tag, uhr, wer, beginn) ? R.ObenMal : 1)), mittel * _g.WechteMittel[f] / 24, gross * _g.WechteGross[f] / 24,
            w.Gewitter && (_g.Grat[f] != 0 || _gipfel[f]) ? _s.R.BlitzJeStunde : 0,
            loesen, SpalteJe100(f, w, tag, uhr, 0, false), haengt == 0 ? 0 : R.Wechte(haengt, Wechten.Zustand(f, tag, uhr), false)) { Klein = _g.Steil[f] >= R.Klein.ReisstAbGrad ? Kleine.JeStunde(f, tag, uhr) : 0, StufeOben = oben, StufeHier = hier };
    }

    /// <summary>Liegt an dieser Stelle Schnee, der abgehen kann?</summary>
    internal bool Schnee(int f, double neuschnee, DateOnly tag) => neuschnee >= R.SchneeAb || _g.Z[f] >= _v.Schneegrenze(tag.Month) && !_welt.Schnee.AltFest(_welt.Schnee.Hoehenstufe(_g.Z[f]), tag);

    /// <summary>
    /// Wie viele Lawinen je Tag von selbst über dieses Feld gehen. Die Karte sagt je Stufe, wie viele Hänge es treffen, und wie viel davon aus welcher Richtung kommt (WETTER Punkt 3).
    /// ANNAHME: Sie haben den Schnee der Höhenstufe des Felds. Nur für Hänge, die schon abgegangen sind, zählt ihr eigener Schnee.
    /// </summary>
    public double LawinenJeTag(int f, DateOnly tag, double uhr) => LawinenJeTag(f, tag, uhr, out _);
    /// <summary>Was dort droht, wenn noch so viele Zentimeter Schnee dazukommen: dieselben Hänge mit der Stufe, die der Schnee dann hat. So schätzt ein Team vor einem Sturm, ob ein Lager noch sicher ist (EICHEN-Q).</summary>
    public double LawinenNachSchnee(int f, DateOnly tag, double uhr, double cm)
    {
        byte maske = _g.LawinenRichtung[f]; if (maske == 0) return 0; var schnee = _v.Schnee(tag, uhr); int stufe = _welt.Schnee.Hoehenstufe(_g.Z[f]); double p = 0;
        for (int d = 0; d < 8; d += 2) if (Gelaende.LawinenAnteil(maske, d) is > 0 and var teil) { var l = _welt.Schnee.LawinenstufeBei(schnee.Neuschnee(stufe, d) + cm); p += (double)_g.Lawinen[(int)l][f] * teil * R.VonSelbst(l); }
        return p;
    }
    /// <param name="am">Die Stufe, von der dort am meisten droht.</param>
    private double LawinenJeTag(int f, DateOnly tag, double uhr, out Lawinenstufe am)
    {
        byte maske = _g.LawinenRichtung[f]; am = 0; double meist = 0;
        if (maske == 0) return 0;
        var schnee = _v.Schnee(tag, uhr); int stufe = _welt.Schnee.Hoehenstufe(_g.Z[f]); double p = 0;
        for (int d = 0; d < 8; d += 2)
            if (Gelaende.LawinenAnteil(maske, d) is > 0 and var teil) { double neu = schnee.Neuschnee(stufe, d); if (Schnee(f, neu, tag)) { var l = _welt.Schnee.LawinenstufeBei(neu); double c = (double)_g.Lawinen[(int)l][f] * teil * R.VonSelbst(l) * schnee.SonneMal(stufe, d); p += c; if (c > meist) (meist, am) = (c, l); } }
        foreach (uint h in LeereUeber(f))
        {
            // Dieser Hang ist abgegangen und ruhig, bis neuer Schnee kommt. Sein Anteil geht ab, und dazu kommt, was er mit dem Schnee von jetzt noch hergibt
            if (!schnee.Abgegangen(h) || Gelaende.LawinenAnteil(maske, Haenge.Richtung(h)) <= 0) continue;
            double voll = schnee.Neuschnee(stufe, Haenge.Richtung(h)), jetzt = schnee.Neuschnee(Haenge.Feld(h));
            p -= (Anteil(voll) - Anteil(Math.Min(voll, jetzt))) * schnee.SonneMal(stufe, Haenge.Richtung(h));
            double Anteil(double neu) { var l = _welt.Schnee.LawinenstufeBei(neu); return Schnee(f, neu, tag) ? Haenge.Anteil(h, f, l, _g.Lawinen[(int)l][f] * Gelaende.LawinenAnteil(maske, Haenge.Richtung(h))) * R.VonSelbst(l) : 0; }
        }
        return Math.Max(0, p);
    }

    // Je Feld die Hänge darüber, die in dieser Tour schon abgegangen sind. Wächst nur, wenn wieder einer abgeht
    private readonly Dictionary<int, List<uint>> _leere = new(); private readonly HashSet<uint> _leerDrin = new(); private int _leerStand = -1;
    private IReadOnlyList<uint> LeereUeber(int f)
    {
        lock (_leere)
        {
            if (_leerStand != _welt.Schnee.Aenderung)
            {
                _leerStand = _welt.Schnee.Aenderung;
                foreach (uint h in _welt.Schnee.AbgegangeneHaenge.Keys) if (_leerDrin.Add(h)) foreach (int x in Haenge.Erreicht(h)) { if (!_leere.TryGetValue(x, out var l)) _leere[x] = l = new(); l.Add(h); }
            }
            return _leere.TryGetValue(f, out var r) ? r : Array.Empty<uint>();
        }
    }

    /// <summary>Welcher Hang abgegangen ist, wenn von selbst eine Lawine über dieses Feld läuft, 0 wenn sich keiner findet. Je öfter ein Hang gerade abgeht, desto eher war er es. Fester Wurf je Feld und Stunde.</summary>
    public uint Hang(int f, DateOnly tag, double uhr)
    {
        var schnee = _v.Schnee(tag, uhr); var (d, h) = Verhaeltnisse.Zeit(tag, uhr);
        var l = Haenge.Ueber(f).Select(x => (Hang: x, Stufe: _welt.Schnee.LawinenstufeBei(schnee.Neuschnee(Haenge.Feld(x))))).Where(x => Haenge.Trifft(x.Hang, f, x.Stufe)).Select(x => (x.Hang, P: R.VonSelbst(x.Stufe) * schnee.SonneMal(Haenge.Feld(x.Hang)))).ToArray();
        double u = _woher[((long)_g.WurfNr(f) << 24) + Wetter.TagNr(d) * 24L + (int)h] * l.Sum(x => x.P);
        foreach (var (x, p) in l) if ((u -= p) < 0) return x;
        return l.Length > 0 ? l[^1].Hang : _g.LawinenHang[f];         // wo sich keiner findet, bleibt es offen
    }

    /// <summary>Der Hang geht ab und ist danach leer. Gibt die Stufe, mit der sie kam.</summary>
    public Lawinenstufe GehtAb(uint hang, DateOnly tag, double uhr)
    {
        (tag, uhr) = Verhaeltnisse.Zeit(tag, uhr); var stufe = _welt.Schnee.LawinenstufeBei(_v.Schnee(tag, uhr).Neuschnee(Haenge.Feld(hang)));
        _welt.Schnee.Abgegangen(hang, tag, uhr); return stufe;
    }

    /// <summary>Chance, dass man in diesem Feld selbst eine Lawine auslöst, für so viele Meter Weg.</summary>
    public double LoestAus(int f, DateOnly tag, double uhr, double meter, bool schnell) => LoestAus(f, tag, uhr, meter, schnell, out _);
    internal double LoestAus(int f, DateOnly tag, double uhr, double meter, bool schnell, out Lawinenstufe stufe)
    {
        stufe = 0; if (_g.LawinenHang[f] == 0) return 0;
        var schnee = _v.Schnee(tag, uhr); double neu = schnee.Neuschnee(f);
        stufe = _welt.Schnee.LawinenstufeBei(neu); return Schnee(f, neu, tag) ? R.LoestAus(stufe, _g.Steil[f], meter, schnell) * schnee.SonneMal(f) : 0;
    }

    private double Stein(int f, Wetterlage w, DateOnly tag, double uhr) => _g.Stein[f] <= 0 ? 0 : _g.Stein[f] * R.SteinKarte * SteinSchmelze(f, w, tag, uhr);

    // ---- Schmelze (EICHEN-K Punkt 6) -------------------------------------------------------------------------------------------------------
    // Schwerkraft wirkt immer, darum bleibt stets eine Grundgefahr. Je mehr schmilzt, desto eher bricht oder rutscht etwas

    /// <summary>
    /// Wie warm die Oberfläche ist: die Luft, dazu die Sonne je nach Himmelsrichtung und Neigung des Felds. Bei Nebel oder Niederschlag kommt wenig Sonne durch. ANNAHME.
    /// </summary>
    internal double Oberflaeche(int f, Wetterlage w, DateOnly tag, double uhr)
    {
        // Je voller Stunde gleich, damit es egal ist, wie man den Tag aufteilt
        var s = Sonnenstand(tag, Math.Floor(uhr) + .5 - R.SonneNachlauf); if (s.Hoch <= 0) return w.Grad;
        double el = s.Hoch * Math.PI / 180, ein = Math.Sin(el);
        if (_g.Richtung[f] != 255) { double n = _g.Steil[f] * Math.PI / 180; ein = ein * Math.Cos(n) + Math.Cos(el) * Math.Sin(n) * Math.Cos((s.Von - _g.Richtung[f] * 2.0) * Math.PI / 180); }
        return w.Grad + R.SonneGrad * Math.Max(0, ein) * (w.Nebel || w.Niederschlag || w.Bewoelkt ? R.BewoelktMal : 1);
    }
    /// <summary>Von 0 (nichts taut) bis 1 (es läuft).</summary>
    private double Schmelzanteil(int f, Wetterlage w, DateOnly tag, double uhr) => Math.Clamp(Oberflaeche(f, w, tag, uhr) / R.SchmelzeVoll, 0, 1);
    /// <remarks>Die Regel vom Nachmittag bleibt und bringt die Hälfte, die Sonne auf der Wand den Rest.</remarks>
    internal double SteinSchmelze(int f, Wetterlage w, DateOnly tag, double uhr)
    {
        double o = Oberflaeche(f, w, tag, uhr); if (o <= 0) return R.SteinGefroren;
        return 1 + (R.SteinNachmittag - 1) * Math.Min(1, (uhr >= R.NachmittagVon && uhr < R.NachmittagBis ? R.NachmittagAnteil : 0) + (o - w.Grad) / R.SonneGrad);
    }
    /// <summary>Große Abbrüche kommen zu jeder Zeit, nur die kleinen Brocken hängen an der Wärme.</summary>
    internal double EisSchmelze(int f, Wetterlage w, DateOnly tag, double uhr) => _g.Serac[f] <= 0 ? 1 : R.EisFest + R.EisDazu * Schmelzanteil(f, w, tag, uhr);
    internal double SchneeSchmelze(int f, Wetterlage w, DateOnly tag, double uhr) => _g.LawinenRichtung[f] == 0 ? 1 : R.SchneeFest + R.SchneeDazu * Schmelzanteil(f, w, tag, uhr);

    private sealed record Sonne(int Tag, double Uhr, double Hoch, double Von);
    private Sonne? _sonne;
    private Sonne Sonnenstand(DateOnly tag, double uhr)
    {
        var s = _sonne; if (s is not null && s.Tag == tag.DayNumber && s.Uhr == uhr) return s;
        double breite = _welt.Wetter.Breite(_welt.Zone);
        return _sonne = new(tag.DayNumber, uhr, Tageslicht.Sonne(breite, tag, uhr), Tageslicht.Richtung(breite, tag, uhr));
    }

    /// <summary>Spalten im Feld, 0 keine bis 3 sehr viele. Die Randkluft zählt wie wenige.</summary>
    public int Spalten(int f) => Math.Max((int)_g.Spalten[f], _g.Randkluft[f] != 0 ? 1 : 0);
    /// <summary>Hundert Meter, die für Spalten zählen. Über die Randkluft geht man nur einmal, das zählt wie eine ganze Stelle.</summary>
    public double SpaltenM(Stelle st, int glied)
    {
        int f = st.Glieder[glied].Feld; double m = st.Glieder[glied].LaengeM / 100;
        if (_g.Randkluft[f] == 0) return m;
        return glied > 0 && _g.Randkluft[st.Glieder[glied - 1].Feld] != 0 ? _g.Spalten[f] > 0 ? m : 0 : Math.Max(1, m);
    }

    /// <summary>Chance je 100 m, dass der Vorderste in eine Spalte fällt. Risikoeinschätzung 0 heißt ohne jedes Können.</summary>
    public double SpalteJe100(int f, Wetterlage w, DateOnly tag, double uhr, double risiko, bool spur)
    {
        int stufe = Spalten(f);
        if (stufe == 0) return 0;
        double erkennt = risiko <= 0 ? 0 : _welt.Regeln.Erkennt(risiko) * (w.Dunkel || w.Nebel ? R.SchlechteSicht : 1);
        return R.Spalte(stufe, erkennt) * (_v.Schnee(tag, uhr).Weich(f) ? R.SpalteWeich : w.Gefroren ? R.SpalteGefroren : 1) * (spur ? R.SpalteSpur : 1);
    }

    /// <summary>Unter dieser Nummer hat ein Fixseil seinen eigenen Wurf für Steine, wie jeder Kletterer.</summary>
    public const int Seil = -2;

    // ---- Feste Würfe -------------------------------------------------------------------------------------------------------------------------

    /// <summary>
    /// Was in dieser Zeit hier herunterkommt, der Reihe nach. Jedes Feld hat für jede Stunde seinen festen Wurf. Wer zur selben Zeit dort ist, erlebt also dasselbe, und Neuladen ändert nichts (P115).
    /// Ein Stein trifft einen und nicht alle, deshalb hat dort jeder seinen eigenen Wurf, bei allem anderen steht -1 bei Wen.
    /// Die Minute steht in einem zweiten festen Wurf und ändert sich nie, auch wenn die Gefahr in der Stunde steigt oder sinkt. Der Augenblick, in dem es losgeht, gehört noch zur Zeit davor.
    /// Wer nach einem Treffer genau dann weitermacht, wird deshalb nicht vom selben Stein noch einmal getroffen.
    /// </summary>
    /// <param name="kletterer">Nummern aller, die dort sind.</param>
    public void Einschlaege(int f, DateOnly tag, double uhr, double stunden, IReadOnlyList<int> kletterer, List<(double Nach, Einschlag Was, int Wen)> ziel, double blick = -1)
    {
        double bis = uhr + stunden, beginn = Kletternde.Zeit(tag, uhr); Span<double> grenze = stackalloc double[6]; if (!Hoechstens(f, grenze)) { ziel.Sort(Reihenfolge); return; }
        Span<double> mal = stackalloc double[3] { 1, 1, 1 }; if (blick >= 0) { mal[(int)Einschlag.Lawine] = Augen(Gefahrensorte.Lawine, blick); mal[(int)Einschlag.Serac] = Augen(Gefahrensorte.Eis, blick); mal[(int)Einschlag.Stein] = Augen(Gefahrensorte.Stein, blick); }
        for (int i = 0; i <= (int)Einschlag.Stein; i++) grenze[i] *= mal[i];
        long wurfNr = (long)_g.WurfNr(f) * 8; int ersterTag = Wetter.TagNr(tag);
        for (double voll = Math.Floor(uhr); voll < bis; voll++)
        {
            // Fast jede Stunde ist der Wurf so hoch, dass selbst beim schlimmsten Schnee und Wetter nichts käme. Dann braucht es keinen Blick auf Schnee und Wetter
            if (!KoennteTreffen(grenze, wurfNr, ersterTag * 24L + (long)voll, kletterer)) continue;
            var e = Echt(f, tag, Math.Max(uhr, voll), Array.Empty<int>(), beginn, false);
            if (e.JeStunde <= 0) continue;
            var (d, h) = Verhaeltnisse.Zeit(tag, voll);
            for (var was = Einschlag.Lawine; was <= Einschlag.Blitz; was++)
            {
                double p = e.Von(was) * (was <= Einschlag.Stein ? mal[(int)was] : 1);
                if (p <= 0) continue;
                long stelle = (((long)_g.WurfNr(f) * 8 + (int)was) << 20) + Wetter.TagNr(d) * 24L + (int)h;
                if (was != Einschlag.Stein) { if (_wurf[stelle] < p) Dann(_wann[stelle], false, -1); continue; }
                // Nur wenn der Wurf dazwischen liegt, kommt es darauf an, ob gerade jemand darüber klettert
                foreach (int k in kletterer) { double u = new FesterWurfZu(_wurf, k)[stelle]; if (u < Math.Min(1, p * R.ObenMal)) Dann(new FesterWurfZu(_wann, k)[stelle], u >= p, k); }
                void Dann(double w, bool nurVonOben, int wen)
                {
                    double t = voll + Rand + (1 - 2 * Rand) * w;
                    if (t > uhr + Knapp && t <= bis + Knapp && (!nurVonOben || Kletternde.Ueber(f, tag, t, kletterer, beginn))) ziel.Add((t - uhr, was, wen));
                }
            }
        }
        ziel.Sort(Reihenfolge);
    }
    private static readonly Comparison<(double Nach, Einschlag Was, int Wen)> Reihenfolge = (a, b) => a.Nach != b.Nach ? a.Nach.CompareTo(b.Nach) : a.Was.CompareTo(b.Was);

    /// <summary>Was an diesem Feld bei jedem Schnee und Wetter höchstens je Stunde droht, je Art. Nein, wenn dort nie etwas herunterkommt. Steine mit denen, die jemand von oben lostritt.</summary>
    private bool Hoechstens(int f, Span<double> g)
    {
        double lawine = 0; if (_g.LawinenRichtung[f] != 0) for (int l = 0; l < _g.Lawinen.Length; l++) lawine += (double)_g.Lawinen[l][f] * R.VonSelbst((Lawinenstufe)l);      // die Summe aller Stufen, mehr als jede einzelne
        (g[0], g[1], g[2], g[3], g[4], g[5]) = (lawine / 24 * (R.SchneeFest + R.SchneeDazu) * Math.Max(1, _welt.Schnee.ErsterSonnentagMal), _g.Serac[f] * R.SeracKarte / 24 * (R.EisFest + R.EisDazu), Math.Min(1, _g.Stein[f] * R.SteinKarte * Math.Max(1, Math.Max(R.SteinGefroren, R.SteinNachmittag)) * R.ObenMal), (double)_g.WechteMittel[f] / 24, (double)_g.WechteGross[f] / 24, _g.Grat[f] != 0 || _gipfel[f] ? _s.R.BlitzJeStunde : 0);
        double alles = 0; for (int i = 0; i < 6; i++) alles += g[i] *= 1 + 1e-9; return alles > 0;
    }
    /// <summary>
    /// Wievielmal so oft Lawine, Eis, Stein und Sturz jemanden treffen, der so gut einschätzt: Was er erkennt, dem weicht er aus (P104). Gemessen an dem, für den die Karten gelten.
    /// Wer im Trupp am besten sieht, sagt es den anderen
    /// </summary>
    /// <summary>Spalten erkennt man wie auf Gletschern unterwegs (P104), gemessen an Risikoeinschätzung 5.</summary>
    public double SpalteBlick(double risiko) => R.Spalte(2, _welt.Regeln.Erkennt(risiko)) / R.Spalte(2, _welt.Regeln.Erkennt(5));
    public double Augen(Gefahrensorte was, double risiko)
    {
        double m = 1 - R.ErkanntMal[(int)was], a = (1 - m * _welt.Regeln.Erkennt(risiko)) / (1 - m * _welt.Regeln.Erkennt(R.VergleichRisiko));
        return was == Gefahrensorte.Stein ? a * Math.Pow(R.ObenJePunktMal, Math.Max(0, risiko - R.ObenAb)) : a;          // ein 10er merkt den Steinschlag im Normalfall (EICHEN-E)
    }
    /// <summary>Was ohne eigene Karte vor Ort an diesem Feld auffällt: was dort herunterkommen kann, so weit er es erkennt (EICHEN-I Punkt 10). ANNAHME</summary>
    public double Platzgefahr(int f, int wer, double risiko)
    {
        Span<double> g = stackalloc double[6]; if (!Hoechstens(f, g)) return 0;
        double erkennt = _welt.Regeln.Erkennt(risiko), summe = 0; for (int i = 0; i <= (int)Einschlag.Stein; i++) if (g[i] > 0 && new FesterWurf($"{_welt.Wetter.Saat}|platz|{wer}")[(long)f * 8 + i] < erkennt) summe += g[i]; return summe;
    }
    /// <summary>Wie viel von der Gefahr er beim Entscheiden vor sich sieht, 1 bei dem, für den die Karten gelten. Wer schlecht einschätzt, hält es für harmloser (EICHEN-I Punkt 10). ANNAHME</summary>
    public double Sieht(double risiko) => Math.Clamp(_welt.Regeln.Erkennt(risiko) / _welt.Regeln.Erkennt(R.VergleichRisiko), .3, 1.3);
    /// <summary>Mehr als das droht hier je Stunde bei keinem Schnee und keinem Wetter.</summary>
    public double Hoechstens(int f, Einschlag was) { Span<double> g = stackalloc double[6]; Hoechstens(f, g); return g[(int)was]; }
    private bool KoennteTreffen(ReadOnlySpan<double> grenze, long wurfNr, long stunde, IReadOnlyList<int> kletterer)
    {
        for (int was = 0; was < 6; was++)
        {
            if (grenze[was] <= 0) continue; long stelle = ((wurfNr + was) << 20) + stunde; if (was != (int)Einschlag.Stein) { if (_wurf[stelle] < grenze[was]) return true; continue; }
            for (int i = 0; i < kletterer.Count; i++) if (new FesterWurfZu(_wurf, kletterer[i])[stelle] < grenze[was]) return true;
        }
        return false;
    }

    /// <summary>
    /// Wer diesen Stein losgetreten hat, null wenn er von selbst kam. Klettert jemand darüber, kommen doppelt so viele Steine, und genau die zusätzlichen sind von ihm. ANNAHME: Sind es mehrere am Seil, war es jeder gleich oft.
    /// </summary>
    /// <param name="uhr">Anfang der Zeit, die in <see cref="Einschlaege"/> gerechnet wurde, und <paramref name="nach"/> von dort.</param>
    public int? SteinVon(int f, DateOnly tag, double uhr, double nach, int wen, IReadOnlyList<int> kletterer)
    {
        if (wen < 0) return null; double beginn = Kletternde.Zeit(tag, uhr), t = uhr + nach, voll = Math.Floor(t); var (d, h) = Verhaeltnisse.Zeit(tag, voll); long stelle = (((long)f * 8 + (int)Einschlag.Stein) << 20) + Wetter.TagNr(d) * 24L + (int)h;
        if (new FesterWurfZu(_wurf, wen)[stelle] < Echt(f, tag, Math.Max(uhr, voll), Array.Empty<int>(), beginn, false).Von(Einschlag.Stein) || Kletternde.WerUeber(f, tag, t, kletterer, beginn) is not { Count: > 0 } wer) return null;
        return wer[Math.Min(wer.Count - 1, (int)(new FesterWurfZu(_wann, wer[0])[stelle] * wer.Count))];
    }

    /// <summary>So viele Stunden dürfen beim Rechnen mit Uhrzeiten verrutschen.</summary>
    private const double Knapp = 1e-9, Rand = 1e-6;

    /// <summary>Ein zweiter Wurf für dieselbe Stelle, je Kletterer ein anderer.</summary>
    private readonly struct FesterWurfZu(FesterWurf w, int wer)
    {
        public double this[long stelle] => w[unchecked(stelle ^ ((long)(uint)(wer + 1) * 0x5851F42D4C957F2D))];
    }

    // ---- Was jemand davon weiß ----------------------------------------------------------------------------------------------------------------

    /// <summary>
    /// Dieselben Zahlen, aber nur für das, was derjenige bemerkt hat (P104). Lawinenhänge, Steinrinnen und Seracs stehen auf seiner eigenen Karte. Spalten kennt er vom Hinschauen,
    /// eine Wechte, wenn er sie heute gesehen hat. Eine nicht erkannte Gefahr zählt für ihn gar nicht.
    /// </summary>
    public Gefahrenwerte Gesehen(int f, DateOnly tag, double uhr, Geher wer, EigeneKarte karte, double? beginn = null)
    {
        var e = Echt(f, tag, uhr, new[] { wer.Wer.Nummer }, beginn);
        var u = karte.Gefahr(f) == Wissensstufe.Grau ? Gefahrenart.Alle : karte.Uebersehen(f);
        var w = _v.Um(f, tag, uhr);
        bool lawine = (u & Gefahrenart.Lawine) == 0, wechte = (e.Wechte > 0 || e.WechteMittel > 0 || e.WechteGross > 0) && SiehtWechte(wer, f, tag, w.SchlechteSicht);
        return e with
        {
            Lawine = lawine ? e.Lawine : 0, LawineLoesen = lawine ? e.LawineLoesen : 0, Klein = lawine ? e.Klein : 0, Stein = (u & Gefahrenart.Steinschlag) == 0 ? e.Stein : 0, Serac = (u & Gefahrenart.Serac) == 0 ? e.Serac : 0,
            Spalte = karte.Gefahr(f) == Wissensstufe.Grau || Spalten(f) == 0 ? 0 : SpalteJe100(f, w, tag, uhr, wer.Koennen(Faehigkeit.Risiko), false), Wechte = wechte ? e.Wechte * R.WechteErkannt : 0,
            WechteMittel = wechte ? e.WechteMittel : 0, WechteGross = wechte ? e.WechteGross : 0,
        };
    }

    /// <summary>Dasselbe für Leute, die miteinander reden: Erkennt es einer, wissen es alle (P170).</summary>
    public Gefahrenwerte Gesehen(int f, DateOnly tag, double uhr, IReadOnlyList<Geher> leute, Func<int, EigeneKarte> karte, IReadOnlyList<int> nummern, double? beginn = null)
    {
        var e = Echt(f, tag, uhr, nummern, beginn); var u = Gefahrenart.Alle; bool wechte = false, spalten = false, gibtWechte = e.Wechte > 0 || e.WechteMittel > 0 || e.WechteGross > 0; double risiko = 0; var w = _v.Um(f, tag, uhr);
        for (int i = 0; i < leute.Count; i++)
        {
            var k = karte(i); bool grau = k.Gefahr(f) == Wissensstufe.Grau; if (!grau) { u &= k.Uebersehen(f); spalten = true; }
            wechte = wechte || gibtWechte && SiehtWechte(leute[i], f, tag, w.SchlechteSicht); risiko = Math.Max(risiko, leute[i].Koennen(Faehigkeit.Risiko));
        }
        bool lawine = (u & Gefahrenart.Lawine) == 0;
        return e with
        {
            Lawine = lawine ? e.Lawine : 0, LawineLoesen = lawine ? e.LawineLoesen : 0, Klein = lawine ? e.Klein : 0, Stein = (u & Gefahrenart.Steinschlag) == 0 ? e.Stein : 0, Serac = (u & Gefahrenart.Serac) == 0 ? e.Serac : 0,
            Spalte = !spalten || Spalten(f) == 0 ? 0 : SpalteJe100(f, w, tag, uhr, risiko, false), Wechte = wechte ? e.Wechte * R.WechteErkannt : 0, WechteMittel = wechte ? e.WechteMittel : 0, WechteGross = wechte ? e.WechteGross : 0,
        };
    }

    /// <summary>Hat er die Wechte heute an diesem Feld erkannt? Aus der Nähe zählt die Risikoeinschätzung, bei schlechter Sicht nur halb so oft. Einmal je Kletterer, Stelle und Tag.</summary>
    public bool SiehtWechte(Geher wer, int feld, DateOnly tag, bool schlechteSicht) =>
        WechteSehen(wer.Wer.Nummer, Wetter.TagNr(tag))[feld] < SiehtChance(wer.Koennen(Faehigkeit.Risiko), schlechteSicht);
    // Der Anfang des Wurfs gilt für einen Kletterer den ganzen Tag, ihn jedes Mal neu zu bauen ist teuer
    private FesterWurf WechteSehen(int wer, int tag)
    {
        if (_wechteSehen.TryGetValue((wer, tag), out var w)) return w;
        if (_wechteSehen.Count > 2000) _wechteSehen.Clear();
        return _wechteSehen[(wer, tag)] = new FesterWurf($"{_welt.Wetter.Saat}|wechte sehen|{wer}|{tag}");
    }
    private readonly Dictionary<(int, int), FesterWurf> _wechteSehen = new();
    public double SiehtChance(double risiko, bool schlechteSicht) => _welt.Regeln.Erkennt(risiko) * (schlechteSicht ? R.SchlechteSicht : 1);
}
