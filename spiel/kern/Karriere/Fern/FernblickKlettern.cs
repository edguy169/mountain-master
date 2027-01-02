using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Gefahren;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Karriere.Fern;

// Sichern, Klettern mit und ohne Haken, was von außen droht und was es kostet. Vorlagen: Unterwegs.Plane, FrageAuf und Drohen, Sicherung.Legt und Faellt.
public sealed partial class Fernblick
{
    private const int Hoechstens = 5;

    // ---- Sichern und Stürzen ---------------------------------------------------------------------------------------------------------------------

    private readonly record struct Folge(double Schlimm, double Tot, double Absturz)
    {
        public static Folge Aus(in Sturzausgang s) => new(s.Schlimm, s.TotGesamt, s.Absturz);
        public Folge Mal(double p) => new(Schlimm * p, Tot * p, Absturz * p);
        public Folge Und(Folge o) => new(Schlimm + o.Schlimm, Tot + o.Tot, Absturz + o.Absturz);
    }
    private readonly Dictionary<(string, bool, int, double, double, double, bool), Folge> _faellt = new();

    private Folge Faellt(in Zwischensicherung z, Geraet seil, double kraft, bool hinauf = true)
    {
        var k = (seil.Modell.Id, seil.Angeschlagen, z.Teile, z.Haelt, z.StandHaelt, kraft, hinauf); if (_faellt.TryGetValue(k, out var f)) return f; if (_faellt.Count > 50000) _faellt.Clear();
        return _faellt[k] = Folge.Aus(_u.Sicherung.Faellt(z, seil, kraft, hinauf));
    }

    private double FaengtSich(Kopf k, in Feldlage x) => !x.Firn || double.IsNaN(k.Greift) ? 0 : Math.Clamp((x.Weich ? _r.Sichern.FaengtWeich : _r.Sichern.FaengtHart) + k.Greift, 0, 1);

    private Folge OhneSeil(Kopf k, Form m, in Feldlage x, double ueberBoden)
    {
        double selbst = FaengtSich(k, x), h = Math.Max(1, Math.Abs(m.St.Hoehenmeter)), leicht = Math.Clamp((_r.NurVerletztBis - ueberBoden) / h, 0, 1), schwer = Math.Clamp((_r.SchwerBis - ueberBoden) / h, 0, 1) - leicht, ab = 1 - leicht - schwer;
        return new((schwer + ab) * (1 - selbst), ab * (1 - selbst), ab * (1 - selbst));
    }

    private (double Haelt, double Minuten, double Stand) TeilHier(int f, in Feldlage x, Geraet? fs, Geraet? eg, double zeit, Geraet? seil)
    {
        var S = _r.Sichern; double an = x.An, hf = 0, mf = 0, he = 0, me = 0;
        if (an < 1)
        {
            int riss = _s.Risse(f);
            if (riss == 4) (hf, mf) = (S.BohrhakenHaelt(_s.Jahr), S.BohrhakenMinuten); else if (fs is not null) (hf, mf) = (fs.Werte.Haelt[riss - 1] * (x.Fest >= 2 ? S.BruechigMal : 1) * (fs.Angeschlagen ? S.AngeschlagenMal : 1), fs.Werte.Minuten * S.RissDauer(riss));
        }
        if (an > 0 && eg is not null) (he, me) = (eg.Werte.EisHaelt * (eg.Angeschlagen ? S.AngeschlagenMal : 1) * (x.EisWeich ? S.WeichesEisMal : 1), S.EisMinuten(eg.Modell.KaufbarAb < 1970 ? 1963 : Math.Max(_s.Jahr, eg.Modell.KaufbarAb)) * (_duenn[_g.Baustein[f]] ? S.DuennesEis : 1));
        return _u.Sicherung.Gemischt(hf, mf, he, me, an, zeit, seil);
    }

    private int JeSeillaenge(double anteil) => anteil <= 0 ? 0 : (int)Math.Floor(anteil * _r.Sichern.SeillaengeM / _s.Stecken!.AbstandM + 1e-9);

    private Zwischensicherung Legt(Kopf vorn, Form m, Feldlage[] l, int i, double summe, Gangart gang, bool mitHaken, Geraet? fs, Geraet? eg, Geraet? seil)
    {
        var S = _r.Sichern; int f = m.Feld[i]; ref var x = ref l[i]; double zeit = (summe >= S.LeichtAb ? S.Leicht : summe > S.SchwerBis ? S.Normal : S.Schwer) / (vorn.G.Sicherungsmut * (gang == Gangart.Schnell ? _r.Waghalsig : gang == Gangart.Vorsichtig ? _r.VorsichtigCharakter : 1));
        var (haelt, minuten, stand) = TeilHier(f, x, fs, eg, zeit, seil); var (anteil, alt) = Steckt(m, fs is not null)[i]; if (x.Fest >= 2 && _s.Risse(f) != 4) alt *= S.BruechigMal;
        int drin = Math.Min(JeSeillaenge(anteil), (int)Math.Floor(zeit / S.StecktMinuten + 1e-9)), n = minuten <= 0 ? 0 : (int)Math.Floor((zeit - drin * S.StecktMinuten) / minuten + 1e-9);
        if (mitHaken) { haelt = anteil * alt + (1 - anteil) * haelt; return new Zwischensicherung((int)(S.SeillaengeM / _r.Haken.MeterJeTeil), haelt, 1 - Math.Pow(1 - Math.Max(haelt, stand), S.StandTeile), 0); }
        if (drin > 0) { haelt = (drin * alt + n * haelt) / (drin + n); n += drin; minuten = S.StecktMinuten; }
        return new Zwischensicherung(n, haelt, minuten <= 0 ? x.Weich ? S.FaengtWeich : S.FaengtHart : 1 - Math.Pow(1 - Math.Max(haelt, stand), S.StandTeile), (zeit - S.Normal) / 60);
    }

    private bool Sicherbar(Form m, int n, Geraet? fs, Geraet? eg)
    {
        (double Anteil, double)[]? fremd = null;
        for (int i = 0; i < m.N; i++)
        {
            int f = m.Feld[i]; if (Math.Max(_g.Fels[f], _g.Eis[f]) < 3) continue;
            bool fels = _g.Fels[f] > 0 && (fs is not null || n > 1 && JeSeillaenge((fremd ??= Steckt(m, false))[i].Anteil) >= _r.Sichern.StandTeile); if (!fels && !(_g.Eis[f] > 0 && (eg is not null || _firn[f]))) return false;
        }
        return true;
    }

    private Folge Gleichzeitig(Kopf k, Kopf haelt, Form m, Feldlage[] l, int i, Geraet seil, Geraet? fs, Geraet? eg)
    {
        var S = _r.Sichern; int f = m.Feld[i]; ref var x = ref l[i]; double selbst = FaengtSich(k, x), p;
        if (_s.Felsgrat(f)) p = S.Felsgrat; else if (_s.Firngrat(f)) p = S.Firngrat; else if (x.Firn) p = x.Weich ? Math.Clamp((S.FirnVon + S.FirnBis) / 2 + (haelt.Koennen[(int)Faehigkeit.Eis] - 5) * S.FirnJePunkt, S.FirnVon, S.FirnBis) : S.Hart;
        else
        {
            var (_, min, h) = TeilHier(f, x, fs, eg, S.Normal, seil); var (anteil, alt) = Steckt(m, fs is not null)[i]; bool drin = JeSeillaenge(anteil) >= S.SeillaengeM / S.TeilJeM; if (drin) h = Math.Max(_s.Risse(f) == 4 ? 0 : h, alt * (x.Fest >= 2 && _s.Risse(f) != 4 ? S.BruechigMal : 1));
            if (!drin && (min <= 0 || _s.Risse(f) == 4)) p = _eis[f] || _firn[f] ? S.Hart : S.Glatt; else return Faellt(new Zwischensicherung((int)(S.SeillaengeM / S.TeilJeM), h, S.Glatt, 0), seil, 0, false);
        }
        var gehalten = x.Firn || _s.Firngrat(f) ? default : Faellt(new Zwischensicherung(0, 0, 1, 0), seil, 0); return gehalten.Mal((1 - selbst) * p).Und(new Folge(1, 1, 1).Mal((1 - selbst) * (1 - p)));
    }

    // ---- Klettern -----------------------------------------------------------------------------------------------------------------------------------

    /// <summary>Einer in der Reihe: wie oft es klappt, wie oft er fällt und was dann passiert.</summary>
    private struct Steiger { public double Klappt, Sturz, Griff; public Folge Aus; public bool Mit; }

    private double Griff(Form m, Feldlage[] l, Gangart gang, double summe)
    {
        double b = 0; for (int i = 0; i < m.N; i++) if (_g.Fels[m.Feld[i]] >= 3) b += _r.GriffBricht(l[i].Fest, m.Laenge[i]) * _r.HaeltNicht(gang, summe, l[i].Fest); return b;
    }
    /// <summary>So oft rutscht auf dieser Stelle ein Fuß oder eine Hand ab (Merkliste 38), wie in <see cref="Unterwegs.Plane"/>.</summary>
    private double Rutscht(Form m)
    {
        if (_r.RutschtJe100 <= 0) return 0; double w = 0; for (int i = 0; i < m.N; i++) if (Math.Max(_g.Fels[m.Feld[i]], _g.Eis[m.Feld[i]]) >= 3) w += m.Laenge[i]; return _r.Rutscht(w);
    }
    private double Umstellen(Kopf[] k, Seilart art) { foreach (var x in k) if (x.G.Zuletzt is Seilart z && z != art) return _r.UmstellenStunden; return 0; }

    private void Frei(Klettern e, Seilart art, Kopf[] k, Form m, Feldlage[] l, DateOnly tag, double uhr, ReadOnlySpan<double> summe, ReadOnlySpan<int> feld, ReadOnlySpan<double> last, bool abwaerts, Gangart gang, Stellenlauf? lauf, double v, bool schon, bool spur, bool nach, bool ziehen, Geraet? sg, Geraet? fs, Geraet? eg)
    {
        int n = k.Length; if (art != Seilart.OhneSeil && sg is null || art == Seilart.Gesichert && !Sicherbar(m, n, fs, eg)) return;
        e.Geht = true; e.Art = art; double Griff_(double s_) => Griff(m, l, gang, s_); double rutscht = Rutscht(m); double um = Umstellen(k, art); Eine(e, schon ? -1 : 0, k, summe, feld, last);
        if (v > 0) { var b = Leer(); b.Geht = true; Eine(b, -1, k, summe, feld, last); e.Mische(b, v, n); }

        void Eine(Klettern z, double dazu, Kopf[] k, ReadOnlySpan<double> summe, ReadOnlySpan<int> feld, ReadOnlySpan<double> last)
        {
            Span<Steiger> p = stackalloc Steiger[n]; double t = 0; int vorn = 0; z.Vorn = 0;
            if (art == Seilart.OhneSeil)
                for (int i = 0; i < n; i++)
                {
                    int f = m.Feld[feld[i]]; double s = summe[i] + dazu; s -= _r.NervenAbzug(k[i].Nerven, s); double kl = _r.Klappt(s, gang), st = _r.Sturz(s, gang);
                    p[i] = new Steiger { Klappt = kl, Sturz = st + (1 - kl - st) * _r.AbsturzOhneSeil(Math.Max(_g.Fels[f], _g.Eis[f])), Griff = Griff_(s) + rutscht * _r.RutschtWeg(gang, s), Aus = OhneSeil(k[i], m, l[feld[i]], lauf?.UeberBoden ?? 1000) }; t = Math.Max(t, Kletterzeit(k[i], m, l, feld[i], s, art, abwaerts, gang, spur, last[i]));
                }
            else if (art == Seilart.Gleichzeitig)
            {
                int schwach = 0; for (int i = 0; i < n; i++) { if (summe[i] < summe[schwach]) schwach = i; t = Math.Max(t, Kletterzeit(k[i], m, l, feld[i], summe[i] + dazu, art, abwaerts, gang, spur, last[i])); }
                for (int i = 0; i < n; i++) p[i] = i != schwach ? new Steiger { Klappt = 1, Mit = true } : new Steiger { Klappt = _r.Klappt(summe[i] + dazu, gang), Sturz = _r.Sturz(summe[i] + dazu, gang), Griff = Griff_(summe[i] + dazu) + rutscht * _r.RutschtWeg(gang, summe[i] + dazu), Mit = true, Aus = Gleichzeitig(k[i], k[i == 0 ? 1 : 0], m, l, feld[i], sg!, fs, eg) };
            }
            else
            {
                for (int i = 1; i < n; i++) if (summe[i] > summe[vorn]) vorn = i; z.Vorn = vorn; double sv = summe[vorn] + dazu; var zw = Legt(k[vorn], m, l, feld[vorn], sv, gang, false, fs, eg, sg); bool quer = _s.Quergang(m.Feld[feld[vorn]]);
                double partner = 0; for (int i = 0; i < n; i++) if (i != vorn) partner = Math.Max(partner, k[i].Koennen[(int)Faehigkeit.Kraft]); var fall = Faellt(zw, sg!, partner);
                for (int i = 0; i < n; i++)
                {
                    double s = summe[i] + dazu; if (i == vorn) { p[i] = new Steiger { Klappt = _r.Klappt(s, gang), Sturz = _r.Sturz(s, gang), Griff = Griff_(s), Mit = true, Aus = fall }; t = Math.Max(t, Kletterzeit(k[i], m, l, feld[i], s, art, abwaerts, gang, spur, last[i])); continue; }
                    bool klemmen = k[i].Steigklemmen && !quer && !abwaerts; if (!quer) s += ziehen ? 2 : 1;
                    p[i] = klemmen ? new Steiger { Klappt = 1, Griff = Rutscht(k[i], m), Aus = Faellt(new Zwischensicherung(0, 0, 1, 0), sg!, 0) } : new Steiger { Klappt = _r.Klappt(s, gang), Sturz = _r.Sturz(s, gang), Griff = quer ? Griff_(s) : 0, Aus = quer ? fall : default, Mit = quer };
                    if (!klemmen) t = Math.Max(t, Kletterzeit(k[i], m, l, feld[i], s, art, abwaerts, gang, spur, last[i]));
                }
                t = zw.Dauert(t, Kletterzeit(k[vorn], m, l, feld[vorn], sv, Seilart.Gleichzeitig, abwaerts, gang, spur, last[vorn]), m.St.LaengeM / _r.Sichern.SeillaengeM, _r.Sichern.Normal / 60);
                if (n > 2) t *= _r.ZuDrittMal; if (nach) t *= Nachzug(k); if (ziehen && !quer) t += _r.ZiehenStunden * (n - 1);
                if (rutscht > 0) { int kl = 0; for (int i = 0; i < n; i++) if (i == vorn || !(k[i].Steigklemmen && !quer && !abwaerts)) kl++; t += rutscht * kl * _r.RutschtFehlversuch * _r.FehlversuchStunden; }
            }
            Zusammen(z, p, Augen(k, Gefahrensorte.Sturz), vorn, abwaerts, art == Seilart.OhneSeil, t + um, 1, art == Seilart.Gesichert);
        }
    }
    private double Rutscht(Kopf k, Form m) => k.KlemmenAlt ? 1 - Math.Pow(1 - _r.SteigklemmenRutschen, m.St.LaengeM / _r.Sichern.SeillaengeM) : 0;
    private double Nachzug(Kopf[] k) { var n = Beste(k, Teil.Nachzug)!; return n.Angeschlagen ? _r.NachzugAltZeit : n.Werte.Zeit; }

    /// <summary>Alle, einer nach dem anderen: Bei jedem Versuch schafft er es, versucht es noch einmal, oder es ist aus.</summary>
    /// <summary>Wie beim Würfeln: Was der Beste im Trupp erkennt, dem weichen sie aus.</summary>
    private double Augen(Kopf[] k, Gefahrensorte was) { double r = 0; foreach (var x in k) r = Math.Max(r, x.Koennen[(int)Faehigkeit.Risiko]); return _gef.Augen(was, r); }
    private void Zusammen(Klettern z, ReadOnlySpan<Steiger> p, double augen, int vorn, bool abwaerts, bool einzeln, double stunden, double rest, bool gesichert)
    {
        int n = p.Length; double klappt = 1, ende = 1, fehl = 0, ganz = stunden * rest; Array.Clear(z.Sturz); Array.Clear(z.Tot); Span<double> ps = stackalloc double[n], cs = stackalloc double[n]; z.Plan = ganz;
        for (int r = 0; r < n; r++)
        {
            // Hinauf geht der Vorsteiger zuerst, hinunter zuletzt
            int i = !gesichert ? r : !abwaerts ? r == 0 ? vorn : r <= vorn ? r - 1 : r : r == n - 1 ? vorn : r < vorn ? r : r + 1; ref readonly var x = ref p[i];
            double griff = x.Klappt * x.Griff, faellt = x.Sturz * augen + griff, k = x.Klappt - griff, c = Math.Clamp(1 - k - faellt * x.Aus.Schlimm, 0, 1), mal = c >= 1 ? Hoechstens : c == 0 ? 1 : (1 - c * c * c * c * c) / (1 - c), dran = einzeln ? 1 : ende;
            klappt *= k; ende *= k * mal; fehl += dran * Math.Max(0, mal - k * mal); ps[r] = k; cs[r] = c; double w = dran * faellt * mal; z.Sturz[i] += x.Aus.Schlimm * w; z.Tot[i] += x.Aus.Tot * w;
            if (x.Mit && x.Aus.Absturz > 0) for (int j = 0; j < n; j++) if (j != i) { z.Sturz[j] += w * x.Aus.Absturz; z.Tot[j] += w * x.Aus.Absturz; }
        }
        z.Klappt = z.Glatt = klappt; z.AmEnde = ende; z.Fehl = fehl; for (int i = 0; i < n; i++) (z.Sturz[i], z.Tot[i]) = (Math.Min(1, z.Sturz[i]), Math.Min(1, z.Tot[i]));
        if (!einzeln) { z.Stunden = ende * ganz + fehl * _r.FehlversuchStunden; return; }
        double t = 0, f = _r.FehlversuchStunden;
        for (int runde = 0; runde < Hoechstens; runde++)
        {
            double alle = 1, fertig = 1, keiner = 1, jeder = 1;
            for (int i = 0; i < n; i++) { double c = cs[i], q = 1; for (int j = 0; j < runde; j++) q *= c; double oben = c >= 1 ? 0 : ps[i] * (1 - q) / (1 - c); alle *= q + oben; fertig *= oben; keiner *= q * (1 - ps[i]) + oben; jeder *= q * ps[i] + oben; }
            t += (jeder - fertig) * ganz + (keiner - fertig) * f + (alle - jeder - keiner + fertig) * Math.Max(ganz, f); if (alle < 1e-15) break;
        }
        z.Stunden = t;
    }

    private void MitHaken(Klettern e, Kopf[] k, Form m, Feldlage[] l, DateOnly tag, double uhr, bool dunkel, ReadOnlySpan<double> last, Stellenlauf? lauf, double v, bool schon, bool nach, bool neuland, Geraet? sg, Geraet? fs, Geraet? eg)
    {
        int n = k.Length; if (sg is null || !Sicherbar(m, n, fs, eg)) return; e.Geht = true; e.Art = Seilart.Gesichert; Span<double> s0 = stackalloc double[n]; Span<int> feld = stackalloc int[n]; double schwerste = 0; for (int i = 0; i < n; i++) { (s0[i], feld[i]) = SummeHaken(k[i], m, l, fs is not null, dunkel); schwerste = Math.Max(schwerste, last[i]); }
        double um = Umstellen(k, Seilart.Gesichert), rest = lauf is null ? 1 : 1 - lauf.Fortschritt; var leiter = Beste(k, Teil.Trittleitern)!; int vorn = 0; for (int i = 1; i < n; i++) if (s0[i] > s0[vorn]) vorn = i;
        var steckt = Steckt(m, fs is not null); double frei = Summe(k[vorn], m, l, false, false, 0, m.St.Linie, dunkel).Item1; double je = 0; for (int i = 0; i < m.N; i++) je += m.Laenge[i] / m.St.LaengeM * Math.Min(_s.FreiStatt(m.Feld[i], m.St, frei), steckt[i].Anteil * _r.Haken.Stunden(0, 1) + (1 - steckt[i].Anteil) * _r.Haken.Stunden(_s.Risse(m.Feld[i]), fs?.Werte.HakenDauer ?? 1));
        Eine(e, schon ? -1 : 0, s0, feld); if (v > 0) { var b = Leer(); b.Geht = true; Eine(b, -1, s0, feld); e.Mische(b, v, n); }

        void Eine(Klettern z, double dazu, ReadOnlySpan<double> s0, ReadOnlySpan<int> feld)
        {
            z.Vorn = vorn; double sv = s0[vorn] + dazu, partner = 0; bool quer = _s.Quergang(m.Feld[feld[vorn]]); var zw = Legt(k[vorn], m, l, feld[vorn], sv, Gangart.Normal, true, fs, eg, sg); for (int i = 0; i < n; i++) if (i != vorn) partner = Math.Max(partner, k[i].Koennen[(int)Faehigkeit.Kraft]); var fall = Faellt(zw, sg!, partner);
            Span<Steiger> p = stackalloc Steiger[n];
            for (int i = 0; i < n; i++)
            {
                double s = s0[i] + dazu; if (i == vorn) { p[i] = new Steiger { Klappt = _r.Klappt(s), Sturz = _r.Sturz(s), Mit = true, Aus = fall }; continue; }
                bool klemmen = k[i].Steigklemmen && !quer; if (!quer) s += 1; p[i] = klemmen ? new Steiger { Klappt = 1, Griff = Rutscht(k[i], m), Aus = Faellt(new Zwischensicherung(0, 0, 1, 0), sg!, 0) } : new Steiger { Klappt = _r.Klappt(s), Sturz = _r.Sturz(s), Aus = quer ? fall : default, Mit = quer };
            }
            double t = Math.Max(je, _s.HakenMindestens(m.St, frei)) * m.St.LaengeM / 100 * _r.SummeZeit(sv) * (leiter.Angeschlagen ? _r.LeiternAltZeit : 1) * (neuland ? _r.Haken.NeueLinie : 1) * _r.HoeheMal(_g.Z[m.Feld[feld[vorn]]], k[vorn].Flasche, true) * k[vorn].KletterZeit * (nach ? 1 : _r.LastZeit(schwerste));
            if (n > 2) t *= _r.ZuDrittMal; if (nach) t *= Nachzug(k); Zusammen(z, p, Augen(k, Gefahrensorte.Sturz), vorn, false, false, t + um, rest, true);
        }
    }

    // ---- Von außen, und was es kostet ---------------------------------------------------------------------------------------------------------------------

    /// <summary>Was bisher gut ging, als Chance, je Gefahr. Der Vorderste tritt in die Spalten und auf die Wechten.</summary>
    private struct Heil
    {
        public double Stein, Lawine, Serac, Spalte, Wechte, Blitz, Tot;
        public static Heil Ganz => new() { Stein = 1, Lawine = 1, Serac = 1, Spalte = 1, Wechte = 1, Blitz = 1, Tot = 1 };
        public Bedrohung Mit(double sturz, double tot) => new(sturz, 1 - Stein, 1 - Lawine, 1 - Serac, 1 - Spalte, 1 - Wechte, 0, 1 - Blitz, 1 - (1 - tot) * Tot);
        public double Alles => Stein * Lawine * Serac * Spalte * Wechte * Blitz;
    }

    private void Drohen(Kopf[] k, Form m, Feldlage[] l, DateOnly tag, double uhr, double stunden, bool aus, int amSeil, Vorgehen wie, int vorn, double hinueber, ReadOnlySpan<Spurstand> spur, out Heil v, out Heil a, bool grob = false)
    {
        v = Heil.Ganz; a = Heil.Ganz; if (m.Droht == 0) return; int n = k.Length, tagNr = Wetter.TagNr(tag); double ab = uhr, wirft = aus ? _stein.Schwer + _stein.Leicht * _gr.SteinLeichtFaellt : 0, L = m.St.LaengeM; var gang = wie.Gangart; bool wissen = true; for (int i = 0; i < n; i++) wissen &= k[i].M.Karte is not null; Drohlage? d = null;
        // Eine Lawine erfasst nur, wer in ihrer Bahn steht (LAWINEN L5), gerechnet wie in Unterwegs.Drohen
        var form = Unterwegs.Reihe(m.St, wie, wie.MitHaken ? Seilart.Gesichert : n < 2 && wie.Seil == Seilart.Gleichzeitig ? Seilart.OhneSeil : wie.Seil, amSeil, _gr); bool einzeln = wie.Abstand == Abstand.Einzeln && n > 1; string? geraet = Suchgeraet(k);
        Span<double> haelt = stackalloc double[n], graben = stackalloc double[3], er = stackalloc double[n], to = stackalloc double[n]; if (form.Seil) for (int i = 0; i < n; i++) haelt[i] = _u.HaeltInDerLawine(k[i].Koennen[(int)Faehigkeit.Eis]);
        double augenL = Augen(k, Gefahrensorte.Lawine), augenE = Augen(k, Gefahrensorte.Eis), augenS = Augen(k, Gefahrensorte.Stein);
        for (int g = 0; g < m.N; g++)
        {
            int f = m.Feld[g]; double h = L > 0 ? stunden * m.Laenge[g] / L : 0, bis = ab + h; if (_droht[f] == 0) { ab = bis; continue; }
            double weg = m.Laenge[g] / 100 * hinueber; byte dr = _droht[f]; bool law = true, stein = true, serac = true, grauAlle = false, wechteDa = false;
            if (wissen)
            {
                var u = Gefahrenart.Alle; bool eine = false; for (int i = 0; i < n; i++) { var ka = k[i].M.Karte!; if (ka.Gefahr(f) == Wissensstufe.Grau) continue; eine = true; u &= ka.Uebersehen(f); } grauAlle = !eine; law = (u & Gefahrenart.Lawine) == 0; stein = (u & Gefahrenart.Steinschlag) == 0; serac = (u & Gefahrenart.Serac) == 0;
            }
            bool schlecht = false, wechteFeld = (dr & Wechte) != 0 || _g.WechteMittel[f] > 0 || _g.WechteGross[f] > 0;
            bool spurGut = spur.Length > 0 && spur[g] == Spurstand.Gut;
            for (double t = ab; ;)
            {
                double voll = Math.Floor((grob ? (t + bis) / 2 : t) + 1e-9), ende = grob ? bis : Math.Min(bis, voll + 1), dt = ende - t; int dz = (int)Math.Floor(voll / 24), hier = (int)voll - dz * 24; var heute = dz == 0 ? tag : tag.AddDays(dz); if (d is null || d.Stunde != (tagNr + dz) * 24 + hier) d = Drohung(m, tagNr + dz, heute, hier);
                ref var e = ref Echt(m, d, g, heute, tagNr + dz, hier); if (wechteFeld) { schlecht = _v.Um(f, tag, t).SchlechteSicht; wechteDa = false; if (wissen && (e.Wechte > 0 || e.WechteMittel > 0 || e.WechteGross > 0)) for (int i = 0; i < n && !wechteDa; i++) wechteDa = _gef.SiehtWechte(k[i].G, f, tag, schlecht); }
                double lvS = 0, lvT = 0, laS = 0, laT = 0, sp = 0, spT = 0, spA = 0, spAT = 0, we = 0, weA = 0;
                if (t == ab)
                {
                    if (e.Spalte > 0 && weg > 0 && !(wissen && grauAlle)) { var w = _v.Um(f, tag, ab); double s = _gef.SpalteJe100(f, w, heute, hier, k[vorn].Koennen[(int)Faehigkeit.Risiko], spurGut) * _gef.SpaltenM(m.St, g) * hinueber; var (vt, vs) = _spalte[amSeil]; var (pt, ps) = _spaltePartner[amSeil]; (sp, spT, spA, spAT) = (s * (vt + vs), s * vt, s * (pt + ps), s * pt); }
                    if (e.Wechte > 0 && weg > 0)
                    {
                        double p; if (wissen) p = wechteDa ? e.Wechte * _gr.WechteErkannt * weg : 0; else { double keiner = 1; if (spurGut) keiner = 0; else foreach (var x in k) keiner *= 1 - _gef.SiehtChance(x.Koennen[(int)Faehigkeit.Risiko], schlecht); p = e.Wechte * weg * (1 - (1 - keiner) * (1 - _gr.WechteErkannt)); }
                        double mit = _g.Wechte[f] >= 3 && amSeil > 1 ? _gr.WechteBeide : 0; we = p * (amSeil < 2 ? 1 : mit + (1 - mit) * (1 - _gr.WechtePartner)); weA = p * mit;
                    }
                }
                if (law && (e.Lawine > 0 || t == ab && weg > 0 && e.LawineLoesen > 0))
                {
                    bool wand = _g.LawinenWand[f] != 0; for (int j = 0; j < 3; j++) graben[j] = j == 0 || n < 2 ? wand ? _lawTotWand : _lawTot : _u.Treffer.LawineTot(wand, Math.Min(j, n - 1), geraet);
                    if (e.Lawine > 0) Mit(e.Lawine * augenL * dt, false, e.StufeOben, haelt, graben, er, to);
                    if (t == ab && weg > 0 && e.LawineLoesen > 0) Mit(e.LawineLoesen * augenL * weg * (gang == Gangart.Schnell ? _gr.SchnellMal : 1), true, e.StufeHier, haelt, graben, er, to);
                    void Mit(double p, bool vonIhnen, Lawinenstufe stufe, ReadOnlySpan<double> haelt, ReadOnlySpan<double> graben, Span<double> er, Span<double> to)
                    {
                        double evT, evE, ea = 0, ta = 0; if (einzeln) { double c = vonIhnen ? 1 : 1.0 / n; (evE, evT) = (ea, ta) = (c, c * graben[Math.Min(2, n - 1)]); }
                        else { _u.InDerLawine(m.St, g, n, vorn, form, stufe, vonIhnen, haelt, graben, er, to); (evE, evT) = (er[vorn], to[vorn]); if (n > 1) { for (int i = 0; i < n; i++) if (i != vorn) { ea += er[i]; ta += to[i]; } ea /= n - 1; ta /= n - 1; } }
                        lvT += p * evT; lvS += p * Math.Min(1, evT + (evE - evT) * _lawSchwer); laT += p * ta; laS += p * Math.Min(1, ta + (ea - ta) * _lawSchwer);
                    }
                }
                int st = _g.Steil[f]; double wmi = !wissen || wechteDa ? e.WechteMittel * dt : 0, wgr = !wissen || wechteDa ? e.WechteGross * dt : 0, um = _wechteMittel[st].Tot * wmi + _wechteGross[st].Tot * wgr, umS = (_wechteMittel[st].Tot + _wechteMittel[st].Schwer) * wmi + (_wechteGross[st].Tot + _wechteGross[st].Schwer) * wgr;
                double kl = law && st >= _gr.Klein.ReisstAbGrad && (aus || !m.St.Klettern && amSeil < 2) ? e.Klein * dt * _gr.Klein.ReisstMit : 0, ss = stein ? e.Stein * augenS * dt : 0, se = serac ? e.Serac * augenE * dt : 0, bl = e.Blitz * dt, S = 1 - ss * Math.Max(_stein.Tot + _stein.Schwer, _stein.Tot + wirft), La = 1 - Math.Min(1, lvS + kl), LaA = 1 - Math.Min(1, laS + kl), Se = 1 - se * (_serac[st].Tot + _serac[st].Schwer), Bl = 1 - bl * (_r.BlitzTot + (1 - _r.BlitzTot) / 2), tot = ss * (_stein.Tot + wirft) + kl + se * _serac[st].Tot + um + bl * _r.BlitzTot;
                v.Stein *= S; v.Lawine *= La; v.Serac *= Se; v.Blitz *= Bl; v.Spalte *= 1 - sp; v.Wechte *= 1 - Math.Min(1, we + umS); v.Tot *= 1 - Math.Min(1, tot + lvT + spT + we);
                a.Stein *= S; a.Lawine *= LaA; a.Serac *= Se; a.Blitz *= Bl; a.Spalte *= 1 - spA; a.Wechte *= 1 - Math.Min(1, weA + umS); a.Tot *= 1 - Math.Min(1, tot + laT + spAT + weA);
                t = ende; if (t >= bis - 1e-9) break;
            }
            ab = bis;
        }
    }

    /// <summary>Ein Suchgerät hilft nur, wenn alle eins haben. Es zählt das älteste.</summary>
    private static string? Suchgeraet(Kopf[] k) { Geraet? alt = null; foreach (var x in k) { if (x.G.Ausstattung[Teil.Suchgeraet] is not { } g) return null; if (alt is null || g.Modell.KaufbarAb < alt.Modell.KaufbarAb) alt = g; } return k.Length < 2 ? null : alt?.Modell.Id; }
    /// <summary>Wie <see cref="Unterwegs.WieWeit"/>.</summary>
    private Abstand WieWeit(Kopf[] k, Form m, DateOnly tag, double uhr)
    {
        if (k.Length < 2 || m.St.LaengeM < 1) return Abstand.Zusammen; var r = Abstand.Zusammen; Drohlage? d = null; int tagNr = Wetter.TagNr(tag), stunde = (int)Math.Floor(uhr + 1e-9); if (stunde >= 24) { tag = tag.AddDays(stunde / 24); tagNr += stunde / 24; stunde %= 24; }
        for (int g = 0; g < m.N; g++)
        {
            int f = m.Feld[g]; if (_g.LawinenHang[f] == 0) continue; var u = Gefahrenart.Alle; bool karten = true; foreach (var x in k) if (x.M.Karte is { } ka) { if (ka.Gefahr(f) != Wissensstufe.Grau) u &= ka.Uebersehen(f); } else karten = false; if (karten && (u & Gefahrenart.Lawine) != 0) continue;
            ref var e = ref Echt(m, d ??= Drohung(m, tagNr, tag, stunde), g, tag, tagNr, stunde); if (e.LawineLoesen > 0) r = (Abstand)Math.Max((int)r, (int)Unterwegs.Gang(e.StufeHier));
        }
        return r;
    }

    /// <summary>Wie <see cref="Abnutzung.ImEinsatz"/>.</summary>
    internal void ImEinsatz(Geher g, IReadOnlyList<Mitglied> leute, Stueck s, List<(string, Geraet)> liste)
    {
        if (s.Art == Stueckart.Warten) return; bool schnee = false, eis = false, spalten = false; int eiswert = 0;
        void Sieh(int f) { if (f < 0 || f >= _g.N) return; schnee |= _s.AufSchnee(f, s.Tag, s.Schnee); eis |= _s.IstEis(f); spalten |= _g.Spalten[f] > 0; eiswert = Math.Max(eiswert, _g.Eis[f]); }
        Sieh(s.FeldVon); if (s.FeldBis != s.FeldVon) Sieh(s.FeldBis); bool klettert = s.Art is Stueckart.Klettern or Stueckart.Sichern;
        void Eigen(string t) { if (g.Ausstattung[t] is { } x) liste.Add((t, x)); }
        void Alle(string t) { Geraet? b = null; for (int i = 0; i < leute.Count; i++) if (leute[i].Geher.Ausstattung[t] is { } x && (b is null || x.Modell.KaufbarAb > b.Modell.KaufbarAb || x.Modell.KaufbarAb == b.Modell.KaufbarAb && x.Zustand < b.Zustand)) b = x; if (b is not null) liste.Add((t, b)); }
        if (klettert || s.Art == Stueckart.Abseilen || s.AmFixseil) Eigen(Teil.Helm);
        if (schnee || eis) { Eigen(Teil.Steigeisen); Eigen(Teil.Pickel); Eigen(Teil.Suchgeraet); }
        if (klettert && eiswert >= 5) Eigen(Teil.Eisgeraete); if (s.AmFixseil || s.MitHaken) Eigen(Teil.Steigklemmen);
        if (s.Gesichert || s.MitHaken || s.Art is Stueckart.Abseilen or Stueckart.Sichern || spalten && leute.Count > 1) Alle(Teil.Seil);
        if ((s.Gesichert || s.MitHaken) && klettert) Alle(Teil.Felssicherung); if (s.MitHaken) Alle(Teil.Trittleitern); if (klettert && s.LastAnteil <= 0 && g.LastKg > 0) Alle(Teil.Nachzug);
    }

    private readonly Dictionary<int, Form> _plaetze = new();
    /// <summary>Wie <see cref="Vorausschau.Bleiben"/>: was ihnen droht, wenn sie so lange hierbleiben, alle drei Stunden neu nachgesehen und dazwischen gleich angenommen.</summary>
    internal double[] Bleiben(IReadOnlyList<Mitglied> leute, int feld, DateTime wann, double stunden)
    {
        int n = leute.Count; var heil = new double[n]; if (_droht[feld] == 0) return heil; Array.Fill(heil, 1);
        if (!_plaetze.TryGetValue(feld, out var m)) { var st = new Stelle { Nr = -1, Glieder = new[] { new Glied(feld, .01, 0) }, LaengeM = .01, Hoehenmeter = 0, Wert = 0, Gefahr = 0, Ort = -1, Minuten = 0 }; _plaetze[feld] = m = new Form { Von = this, St = st, N = 1, Feld = new[] { feld }, Laenge = new[] { .01 }, Hoch = new double[1], HVon = _g.Z[feld], HBis = _g.Z[feld], Droht = _droht[feld] }; }
        var k = new Kopf[n]; for (int i = 0; i < n; i++) k[i] = Lies(leute[i]);
        for (double t = 0; t < stunden - 1e-9; t += 3) { var (tag, uhr) = Vorausschau.Zeit(wann.AddHours(t + Math.Min(1.5, (stunden - t) / 2))); Drohen(k, m, Array.Empty<Feldlage>(), tag, uhr, Math.Min(3, stunden - t), false, 1, Wie(Seilart.Gesichert, false, Gangart.Normal, false), 0, 1, default, out var v, out var a, true); for (int i = 0; i < n; i++) heil[i] *= i == 0 ? v.Alles : a.Alles; }
        for (int i = 0; i < n; i++) heil[i] = 1 - heil[i]; return heil;
    }

    private Stellenblick Fertig(IReadOnlyList<Mitglied> seil, Kopf[] k, Form m, Feldlage[] l, Vorgehen wie, bool abseilen, DateOnly tag, double uhr, double stunden, double fehl, double hinueber, Klettern? klettern, int vorn, ReadOnlySpan<double> last, double[]? fehler, ReadOnlySpan<Spurstand> spur, double?[]? summe = null)
    {
        int n = k.Length; bool kl = m.St.Klettern; int amSeil = wie.Seil == Seilart.OhneSeil && !wie.MitHaken || Beste(k, Teil.Seil) is null ? 1 : n; Heil v = Heil.Ganz, a = v; if (!_nurZeit) Drohen(k, m, l, tag, uhr, stunden, kl && !abseilen && !wie.MitHaken && wie.Seil == Seilart.OhneSeil, amSeil, wie, vorn, hinueber, spur, out v, out a);
        var schlimm = new double[n]; double draussen = 0, sturz = 0, max = double.NegativeInfinity; Bedrohung droht = default;
        for (int i = 0; i < n; i++)
        {
            double s = klettern?.Sturz[i] ?? fehler?[i] ?? 0, t = klettern?.Tot[i] ?? fehler?[i] ?? 0; ref var h = ref v; if (i != vorn) h = ref a; double aussen = 1 - h.Alles; schlimm[i] = 1 - (1 - s) * (1 - aussen); draussen = Math.Max(draussen, aussen); sturz = Math.Max(sturz, s);
            if (schlimm[i] > max) (max, droht) = (schlimm[i], h.Mit(s, t));
        }
        var energie = new double[n]; var (haupt, boden) = Boden(m, l); var art = abseilen ? Stueckart.Abseilen : kl ? Stueckart.Klettern : haupt > Schneestufe.Keiner ? Stueckart.Spuren : Stueckart.Gehen; bool gesichert = art == Stueckart.Klettern && (wie.MitHaken || wie.Seil == Seilart.Gesichert);
        for (int i = 0; i < n; i++)
        {
            int platz = art == Stueckart.Spuren ? Math.Min(4, i + 1) : 0;
            energie[i] = (wie.Gangart == Gangart.Normal ? _k.KostenSchnell(m.Verbrauch, k[i].Verbrauch, k[i].Flasche, art, stunden, gesichert, wie.MitHaken, haupt, boden, platz, last[i], art == Stueckart.Klettern ? m.Gehen : 0)
                : _k.Kosten(k[i].K, new Stueck { Kletterer = k[i].G.Wer.Nummer, Tag = tag, Uhr = uhr, Stunden = stunden, FeldVon = m.St.FeldVon, FeldBis = m.St.FeldBis, HoeheVon = m.HVon, HoeheBis = m.HBis, Art = art, LaengeM = m.St.LaengeM, Wert = m.St.Wert, Boden = boden, Schnee = haupt, Gangart = wie.Gangart, PlatzInReihe = platz, LastAnteil = last[i], GehAnteil = art == Stueckart.Klettern ? m.Gehen : 0, Gesichert = gesichert, MitHaken = wie.MitHaken })) + fehl / n * 3;
        }
        return new Stellenblick(wie, abseilen, stunden, fehl, schlimm, sturz, draussen, energie, summe ?? (n < OhneSumme.Length ? OhneSumme[n] : new double?[n])) { Droht = droht };
    }
    private static readonly double?[][] OhneSumme = Enumerable.Range(0, 9).Select(n => new double?[n]).ToArray();        // wird nur gelesen
    private bool _nurZeit;

    /// <summary>Boden und Schnee, wie sie auf dem längsten Teil des Wegs sind.</summary>
    private (Schneestufe, Untergrund) Boden(Form m, Feldlage[] l)
    {
        Span<double> tiefe = stackalloc double[5], boden = stackalloc double[16]; tiefe.Clear(); boden.Clear();
        for (int i = 0; i < m.N; i++) { double x = Math.Max(1, m.Laenge[i]); var tief = l[i].Tief; if (m.St.Klettern && !(_firn[m.Feld[i]] || _eis[m.Feld[i]])) tief = Schneestufe.Keiner; tiefe[(int)tief] += x; boden[(int)l[i].Boden] += x; }
        int t = 0, b = 0; for (int i = 1; i < 5; i++) if (tiefe[i] > tiefe[t]) t = i; for (int i = 1; i < 16; i++) if (boden[i] > boden[b]) b = i; return ((Schneestufe)t, (Untergrund)b);
    }
}
