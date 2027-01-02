using System.Numerics;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Gefahren;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Karriere.Fern;

// Wetter, Schnee und Gefahren hängen an Höhenstufe, Himmelsrichtung und Stunde. Je Höhenstufe und Stunde wird alles einmal gelesen und gilt dann für jedes Feld und jede Gruppe.
// Vorlagen: Verhaeltnisse, Schneelage, Stellenrechnung (Boden, Eis, Fels) und Gefahrenlage.Echt.
public sealed partial class Fernblick
{
    private sealed class Hoehenlage
    {
        public Wetterlage W; public double Eislage; public bool Bruechig; public double[] Schnee = null!; public readonly bool[] Weich = new bool[9], Bald = new bool[9]; public readonly Lawinenstufe[] Stufe = new Lawinenstufe[9]; public readonly double[] Sonne = new double[9];
        public double Grenze, Blitz; public bool AltFest;
    }
    private readonly Dictionary<(int Stufe, int Stunde, int Wind), Hoehenlage> _hoehen = new();
    private readonly short[] _stufe; private readonly byte[] _richtung; private readonly bool[] _steil, _firn, _eis; private readonly byte[] _grund; private readonly (short Stufe, byte Richtung)[] _hang; private readonly bool[] _fuerSchnee;

    private void LiesFelder(out short[] stufe, out byte[] richtung, out bool[] steil, out bool[] firn, out bool[] eis, out byte[] grund, out (short, byte)[] hang, out bool[] schnee)
    {
        int n = _g.N; (stufe, richtung, steil, firn, eis, grund, hang, schnee) = (new short[n], new byte[n], new bool[n], new bool[n], new bool[n], new byte[n], new (short, byte)[n], new bool[n]);
        byte Nr(string b) { for (int i = 0; i < _g.Boeden.Count; i++) if (_g.Boeden[i] == b) return (byte)i; return 255; }
        byte geroell = Nr("Geröll"), moraene = Nr("Moräne"), sand = Nr("Sand");
        for (int f = 0; f < n; f++)
        {
            var k = _welt.Schnee.Klasse(f); stufe[f] = (short)k.Hoehenstufe; richtung[f] = (byte)k.Richtung; steil[f] = k.Neigung == Hangneigung.Steil; firn[f] = _s.IstFirn(f); eis[f] = _s.IstEis(f); byte b = _g.Boden[f]; grund[f] = (byte)(b == geroell || b == moraene ? Untergrund.Schutt : b == sand ? Untergrund.Sand : Untergrund.Fest);
            hang[f] = _welt.Schnee.HangVon(f, out _, out int hs, out int hr) ? ((short)hs, (byte)hr) : (stufe[f], richtung[f]); schnee[f] = Math.Max(_g.Fels[f], _g.Eis[f]) < 3 && _g.Steil[f] <= _r.FesterSchneeBisGrad && _g.Art[f] != Gelaende.Wasser;
        }
    }

    /// <summary>Wie viel vom Wind an dem Feld ankommt, als Fach: im Tal, auf der geschützten Seite.</summary>
    private int WindArt(int f) => (_welt.Talwind.ImTal(_g, f) ? 1 : 0) + (_welt.Talwind.Seite(_g, f) < 0 ? 2 : 0);
    private Hoehenlage Hoehe(int stufe, DateOnly tag, int tagNr, int stunde, int feld)
    {
        var k = (stufe, tagNr * 24 + stunde, WindArt(feld)); if (_hoehen.TryGetValue(k, out var h)) return h; if (_hoehen.Count > 4000) _hoehen.Clear();
        // Das Licht zählt hier nicht, es hängt an der Minute
        h = new Hoehenlage { W = _v.Um(feld, tag, stunde) with { Dunkel = false }, Schnee = _welt.Schnee.Werte(stufe, tagNr, stunde), Grenze = _v.Schneegrenze(tag.Month), AltFest = _welt.Schnee.AltFest(stufe, tag), Bruechig = _welt.Schnee.FelsBruechiger(feld, tag) };
        var e = _r.Eisanteil; double summe = 0; bool trocken = true; for (int s = tagNr * 3 - 1; s >= (tagNr - e.Tage) * 3; s--) { var w = _v.Schritt(stufe, s); summe += w.Grad; if (s >= (tagNr - e.TrockenTage) * 3 && (w.RegenMm > 0 || w.SchneeCm > 0)) trocken = false; } h.Eislage = e.Lage(summe / (e.Tage * 3), trocken);
        var (td, th) = Verhaeltnisse.Zeit(tag, stunde + _r.Punkte.BruchharschStunden); int tn = Wetter.TagNr(td);
        for (int d = 0; d < 9; d++) { h.Weich[d] = _welt.Schnee.Weich(stufe, d, tagNr, stunde); h.Bald[d] = !h.Weich[d] && _welt.Schnee.Weich(stufe, d, tn, th); h.Sonne[d] = _welt.Schnee.SonneMal(stufe, d, tagNr, stunde); h.Stufe[d] = _welt.Schnee.LawinenstufeBei(h.Schnee[3 * d + 2]); }
        h.Blitz = h.W.Gewitter ? _r.BlitzJeStunde : 0; return _hoehen[k] = h;
    }

    private Feldlage[] Lage(Form m, DateOnly tag, double uhr)
    {
        int stunde = (int)Math.Floor(uhr), nr = Wetter.TagNr(tag), h = nr * 24 + stunde, ab = _welt.Schnee.Aenderung; foreach (var l in m.Lagen) if (l is not null && l.Stunde == h && l.Abgaenge == ab) return l.Feld;
        var ring = m.Lagen[m.LageStelle] ??= new Stundenlage { Feld = new Feldlage[m.N] }; var r = ring.Feld; ring.Stunde = int.MinValue; var p = _r.Punkte; Hoehenlage? o = null; int zuletzt = int.MinValue; int tal = -1; Schneelage? genau = _welt.Schnee.AbgegangeneHaenge.Count > 0 ? _v.Schnee(tag, stunde) : null;
        for (int i = 0; i < r.Length; i++)
        {
            int f = m.Feld[i], ri = _richtung[f]; if (_stufe[f] != zuletzt || tal != WindArt(f)) { tal = WindArt(f); o = Hoehe(_stufe[f], tag, nr, stunde, f); zuletzt = _stufe[f]; } ref var x = ref r[i]; x = default; ref readonly var w = ref o!.W; double z = _g.Z[f];
            x.Tief = _welt.Schnee.Stufe(genau is not null && _g.LawinenHang[f] != 0 ? genau.Cm(f) : o.Schnee[3 * ri + (_steil[f] ? 1 : 0)]); bool firn = _firn[f], eis = _eis[f], aper = z < o.Grenze && x.Tief == Schneestufe.Keiner, fest = z >= o.Grenze && _fuerSchnee[f];
            x.Fels = _g.Fels[f]; x.An = _g.Eis[f] == 0 ? 0 : x.Fels == 0 ? 1 : _r.Eisanteil.Anteil(_g.AnteilEis[f] / 100.0, o.Eislage); x.Eis = x.Fels > 0 && x.An <= 0 ? (byte)0 : _g.Eis[f]; x.Fest = (byte)Math.Min(3, _g.Fest[f] + (x.Fels > 0 && o.Bruechig ? 1 : 0)); x.Vereist = w.Vereist && x.Fels > 0;
            x.Grad = w.Grad; x.Gefroren = w.Gefroren; x.Wind = _r.WindPunkte(w); x.GehWind = _r.WindGehen(w.AmMann); x.Orkan = w.AmMann == Windstufe.Orkan; x.Sturm = w.Sturm; x.Unsichtig = w.Nebel || w.Niederschlag || w.Sturm; x.Firn = firn && !aper; x.Weich = o.Weich[ri]; x.EisWeich = x.Firn ? x.Weich : w.Grad > 0;
            x.Boden = firn && aper ? Untergrund.Blankeis : fest || firn ? o.Bald[ri] ? Untergrund.Bruchharsch : Untergrund.Fest : eis ? Untergrund.Blankeis : (Untergrund)_grund[f]; x.AufSchnee = firn || eis || _g.Gletscher[f] != 0 || x.Tief > Schneestufe.Keiner || fest;
            x.FelsDazu = (x.Vereist ? 0 : p.Nass * w.Nass) + (x.Fest >= 2 ? p.Bruechig : 0) + (w.Grad < p.GrosseKaelte ? p.KlammeFinger : 0); if (x.Eis == 0 && !x.Vereist) continue;
            double e = (x.Firn ? 0 : p.EisKalt(w.Grad)) + (_duenn[_g.Baustein[f]] ? p.EisDuenn : 0);
            if (x.Firn) { if (x.Weich) e += p.SchneeWeich; else if (x.Tief == Schneestufe.Keiner) { if (o.Bald[ri]) e += p.Bruchharsch; else x.Griffig = w.Gefroren; } } else e += (firn ? p.BlankeisStattFirn : 0) + (w.Grad > 0 ? p.EisWeich : 0);
            x.EisDazu = e;
        }
        ring.Stunde = h; ring.Abgaenge = ab; m.LageStelle = (m.LageStelle + 1) % m.Lagen.Length; return r;
    }

    private bool Schnee(int f, double neuschnee, Hoehenlage o) => neuschnee >= _gr.SchneeAb || _g.Z[f] >= o.Grenze && !o.AltFest;

    /// <summary>Wie <see cref="Gefahrenlage.Echt"/>, wenn niemand sonst über ihnen klettert.</summary>
    private Gefahrenwerte Echt(int f, DateOnly tag, int tagNr, int stunde)
    {
        if (_welt.Schnee.AbgegangeneHaenge.Count > 0 && (_droht[f] & (VonOben | Loest)) != 0) return _gef.Echt(f, tag, stunde, Keiner, double.NegativeInfinity);
        var o = Hoehe(_stufe[f], tag, tagNr, stunde, f); var oben = Lawinenstufe.Ruhig; var hierStufe = Lawinenstufe.Ruhig; double meist = 0, law = 0, loest = 0, mittel = 0, gross = 0, wechte = 0; byte maske = _g.LawinenRichtung[f];
        if (maske != 0) { for (int d = 0; d < 8; d += 2) if (Gelaende.LawinenAnteil(maske, d) is > 0 and var teil && Schnee(f, o.Schnee[3 * d + 2], o)) { double c = (double)_g.Lawinen[(int)o.Stufe[d]][f] * teil * _gr.VonSelbst(o.Stufe[d]) * o.Sonne[d]; law += c; if (c > meist) (meist, oben) = (c, o.Stufe[d]); } }
        if (_g.LawinenHang[f] != 0) { var (hs, hr) = _hang[f]; var q = hs == _stufe[f] ? o : Hoehe(hs, tag, tagNr, stunde, AufStufe(hs, f)); hierStufe = q.Stufe[hr]; if (Schnee(f, q.Schnee[3 * hr + 2], o)) loest = _gr.LoestAus(q.Stufe[hr], _g.Steil[f], 100, false) * q.Sonne[hr]; }
        if (_g.WechteMittel[f] > 0 || _g.WechteGross[f] > 0) { var (a, b) = _gef.Wechten.BrichtJeTag(f, tag, stunde); mittel = a * _g.WechteMittel[f] / 24; gross = b * _g.WechteGross[f] / 24; }
        if (_g.Wechte[f] > 0 && _gef.Wechten.Haengt(f, tag) is > 0 and var haengt) wechte = _gr.Wechte(haengt, _gef.Wechten.Zustand(f, tag, stunde), false);
        double spalte = (_droht[f] & Spalten) == 0 ? 0 : _gr.Spalte(_gef.Spalten(f), 0) * (o.Weich[_richtung[f]] ? _gr.SpalteWeich : o.W.Gefroren ? _gr.SpalteGefroren : 1);
        return new Gefahrenwerte(law / 24 * _gef.SchneeSchmelze(f, o.W, tag, stunde), _g.Serac[f] * _gr.SeracKarte / 24 * _gef.EisSchmelze(f, o.W, tag, stunde), _g.Stein[f] <= 0 ? 0 : Math.Min(1, _g.Stein[f] * _gr.SteinKarte * _gef.SteinSchmelze(f, o.W, tag, stunde)), mittel, gross, (_droht[f] & Blitz) != 0 ? o.Blitz : 0, loest, spalte, wechte) { Klein = _g.Steil[f] >= _gr.Klein.ReisstAbGrad ? _gef.Kleine.JeStunde(f, tagNr, stunde) : 0, StufeOben = oben, StufeHier = hierStufe };
    }

    /// <summary>Irgendein Feld auf dieser Höhenstufe, damit das Wetter des Hangs gelesen werden kann. Liegt keines im Blatt, zählt das Feld selbst.</summary>
    private int AufStufe(int stufe, int f) { if (_feldAuf.TryGetValue(stufe, out int r)) return r; r = f; for (int i = 0; i < _g.N; i++) if (_stufe[i] == stufe) { r = i; break; } return _feldAuf[stufe] = r; }
    private readonly Dictionary<int, int> _feldAuf = new();
}
