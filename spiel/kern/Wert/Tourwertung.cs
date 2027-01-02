using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Linien;
using MountainMaster.Kern.Welt;
using Linie = MountainMaster.Kern.Linien.Linie;

namespace MountainMaster.Kern.Wert;

/// <summary>Was die ganze Tour wert ist, je Mensch und die beste Leistung von allen.</summary>
public sealed record Tourergebnis(IReadOnlyList<Personenwert> Leute, Leistung? Beste)
{
    public Personenwert? Von(int kletterer) => Leute.FirstOrDefault(p => p.Kletterer == kletterer);
}

/// <summary>
/// Macht aus dem Tourverlauf den Wert der Tour (S4.5, P126, P127, P189 bis P193, P316 bis P318). Es zählt nur, was wirklich passiert ist, nie der Plan.
/// Hier wird nichts gewürfelt und nichts gemerkt. Wer die Tour in die Geschichte eintragen will, ruft danach <see cref="Merke"/> auf.
/// </summary>
public sealed class Tourwertung
{
    private readonly WeltAmBerg _welt; private readonly Gelaende _g; private readonly Wertregeln _r; private readonly Tourgefahr _gefahr; private readonly Linienregeln _l; private readonly Unterwegs _u;
    private readonly Func<int, bool> _istFrau; private readonly Func<string, Linie?> _linie;
    private readonly Dictionary<int, bool> _wandHoertAuf = new();

    public Rekordbuch Buch { get; }
    public Wertregeln Regeln => _r;

    /// <param name="linie">Findet eine geplante neue Linie nach ihrer Kennung.</param>
    public Tourwertung(Unterwegs u, Wertregeln regeln, Rekordbuch buch, Tourgefahr gefahr, Linienregeln linien, Func<int, bool> istFrau, Func<string, Linie?>? linie = null)
    {
        _u = u; _welt = u.Welt; _g = _welt.Gelaende; _r = regeln; Buch = buch; _gefahr = gefahr; _l = linien; _istFrau = istFrau; _linie = linie ?? (_ => null);
    }

    // ---- Was jemand geschafft hat -----------------------------------------------------------------------------------------------------------------

    /// <summary>Ein Ziel, das er in einem Zug erreicht hat.</summary>
    /// <param name="Ort">-1, wenn die Wand unter dem Gipfel aufhört.</param>
    private sealed record Ankunft(double Um, DateOnly Tag, int Ort, Bergangabe Berg, IReadOnlyList<int> Leute, int? Chef);
    private sealed record Geleistet(Leistung Leistung, bool Winter, bool OhneFlasche, IReadOnlyList<Ankunft> Wo, IReadOnlyList<Tourstueck> Stuecke, (int Wand, int Gipfel)? Gerade);

    /// <summary>Knapp eine halbe Sekunde, in Stunden. Das erste Abseilen beginnt in dem Augenblick, in dem er oben ankommt. Gerundet lag es manchmal davor und zählte zum Aufstieg, dann war er nicht mehr ohne Seil.</summary>
    private const double Gleichzeitig = 1e-4;
    private double Zeit(Tourverlauf v, Tourstueck s) => v.Seit(s.Tag, s.Uhr);

    private List<Geleistet> Leistungen(Tourverlauf v, int k)
    {
        var aus = new List<Geleistet>();
        var meine = v.Von(k).Where(s => s.Geschafft).OrderBy(s => Zeit(v, s)).ToArray();
        if (meine.Length == 0) return aus;
        // Ein Zug geht vom Ausgangspunkt bis zurück zum Ausgangspunkt
        var unten = v.Rasten.Where(r => r.AmAusgangspunkt && r.Leute.Contains(k)).Select(r => (Von: v.Seit(r.Von, r.VonUhr), Bis: v.Seit(r.Bis, r.BisUhr))).OrderBy(r => r.Von).ToArray();
        int Zug(double t) { int n = 0; foreach (var u in unten) if (u.Von <= t + 1e-9 && u.Von > 0) n++; return n; }
        foreach (var zug in meine.GroupBy(s => Zug(Zeit(v, s))).OrderBy(z => z.Key))
        {
            var stuecke = zug.ToArray(); double ab = Zeit(v, stuecke[0]);
            var ziele = new List<Ankunft>();
            foreach (var g in v.Gipfel.Where(g => g.Leute.Contains(k)).OrderBy(g => v.Seit(g.Tag, g.Uhr)))
            {
                double t = v.Seit(g.Tag, g.Uhr);
                if (Zug(t) == zug.Key && t >= ab && ziele.All(z => z.Ort != g.Ort)) ziele.Add(new(t, g.Tag, g.Ort, Buch.Gipfel(g.Ort), g.Leute, g.Chef));
            }
            if (ziele.Count == 0 && OhneGipfel(v, stuecke) is { } w) ziele.Add(w);
            if (ziele.Count > 0) aus.Add(Bewerte(v, k, stuecke, ziele, ab));
        }
        return aus;
    }

    /// <summary>
    /// Was ohne Gipfel zählt: die eigene Linie, wenn sie dort zu Ende ist, wo es vor dem Losgehen geplant war (P340), sonst die Route, die man bis zu ihrem Ende geklettert ist. Am El Capitan hören die Routen am oberen Rand der Wand auf, dort zählt auch eine neue Linie, die den Rand erreicht (Annahme).
    /// Wer umkehrt, hat nur einen Versuch gemacht. Steckt eine Route in einer längeren, zählt nur die lange.
    /// </summary>
    private Ankunft? OhneGipfel(Tourverlauf v, Tourstueck[] stuecke)
    {
        var auf = stuecke.Where(s => !s.Abwaerts).ToArray();
        var felder = auf.SelectMany(s => s.Felder).ToHashSet();
        Ankunft? An(int feld, string ziel)
        {
            var s = auf.Last(x => x.Felder.Contains(feld)); var (tag, uhr) = Verhaeltnisse.Zeit(s.Tag, s.Uhr + s.Stunden);
            return Buch.Ziel(ziel, _g.Z[feld]) is { } berg ? new Ankunft(v.Seit(tag, uhr), tag, -1, berg, s.Leute, null) : null;
        }
        if (Geplant(v, auf, felder) is { } geplant) return geplant;
        Route? beste = null; int gemacht = 0;
        foreach (int nr in felder.SelectMany(f => _g.RoutenAmFeld(f)).Distinct().OrderBy(n => n))
        {
            var r = _g.Routen[nr];
            if (r.Versuch || r.Felder.Length < 2 || !felder.Contains(r.Felder[^1]) || !Neuheit.Klettert(_g, r.Felder, _u.Regeln.KletternAb)) continue;
            var z = Neuheit.Zaehlt(_g, r.Felder); int n = z.Count(felder.Contains);
            if (1 - (double)n / z.Count >= _l.NeuAb || n <= gemacht) continue;
            // Mitten in der Wand hat noch niemand aufgehört: Dann war es nur eine Route, wenn es genau so geplant war
            if (Buch.AnRoute(r.Id).Begangen == 0 && v.Ziellinie != r.Id && Ende(r.Felder[^1]) == Linienende.InDerWand) continue;
            (beste, gemacht) = (r, n);
        }
        if (beste is not null && Ende(beste.Felder[^1]) != Linienende.InDerWand) return An(beste.Felder[^1], beste.Ziel);
        foreach (int f in felder.Where(f => _g.Wand[f] > 0).GroupBy(f => _g.Wand[f] - 1).OrderByDescending(x => x.Count()).Select(x => x.Key).Take(1))
        {
            if (!HoertAuf(f)) continue;
            if (felder.Count(x => _g.Wand[x] == f + 1) <= felder.Count / 2) continue;     // wie bei RoutenDerWand: wer oben nur ein paar Felder der Wand streift (Westflanke am Eiger), hat sie nicht geklettert
            var oben = Linienplaner.Rand(_g, f, _l.WandAnteil).Oben.Where(felder.Contains).ToArray();
            if (oben.Length > 0) return An(oben.MaxBy(x => _g.Z[x]), ZielDerWand(f)!);
        }
        return beste is null ? null : An(beste.Felder[^1], beste.Ziel);
    }

    /// <summary>
    /// Die Linie aus dem Plan, die ohne Gipfel aufhört (P340). Es muss dort zu Ende sein, wo es vor dem Losgehen geplant war, und in der Wand muss man dort abseilen können. Wer nur ein Stück einer bekannten Route klettert, hat nichts Neues gemacht.
    /// </summary>
    private Ankunft? Geplant(Tourverlauf v, Tourstueck[] auf, HashSet<int> felder)
    {
        if (v.Ziellinie is not { } id || (_g.Route(id) is { Felder.Length: > 1 } karte ? Linie.Aus(karte) : _linie(id)) is not { } l || !felder.Contains(l.Ziel)) return null;
        if (l.Route is not null && Ende(l.Ziel) != Linienende.InDerWand) return null;             // was bis oben geht, zählt wie immer
        if (l.Route is null && Ende(l.Ziel) == Linienende.InDerWand && !KannAbseilen(l.Ziel, auf.Any(s => s.Bohrhaken + s.BohrhakenAmStand > 0 && s.Felder.Contains(l.Ziel)))) return null;
        var s = auf.Last(x => x.Felder.Contains(l.Ziel)); var (tag, uhr) = Verhaeltnisse.Zeit(s.Tag, s.Uhr + s.Stunden); double um = v.Seit(tag, uhr);
        if ((v.Zielgipfel is int zg ? Buch.Gipfel(zg) : (l.Route?.Ziel ?? ZielDerWand(_g.Wand[l.Ziel] - 1)) is { } ziel ? Buch.Ziel(ziel, _g.Z[l.Ziel]) : null) is not { } berg) return null;
        // Wie er dorthin kam, ist egal, auch mit einem Umweg. Neu muss sein, was er wirklich geklettert ist
        var z = new Ankunft(um, tag, -1, berg, s.Leute, null); var kette = Kette(auf.Where(x => Zeit(v, x) < um)); var w = Weg(kette, LinieVon(auf, z, kette), -1);
        return !w.Neu && (Buch.AnRoute(w.Id).Begangen == 0 || _g.Route(w.Id) is not null) ? null : z;
    }

    private readonly Dictionary<int, Linienende> _ende = new();
    private Linienende Ende(int feld) { if (!_ende.TryGetValue(feld, out var x)) _ende[feld] = x = Wandende.Von(_g, feld, _l); return x; }
    private bool KannAbseilen(int feld, bool bohrhaken) => Wandende.KannAbseilen(_g, feld, _u.Rechnung.Risse(feld), bohrhaken, Wandende.StehtStand(_g, feld, r => Buch.AnRoute(r.Id).Begangen > 0) || Buch.Eigenes(feld), _l);
    private string? ZielDerWand(int netz) => netz < 0 ? null : RoutenDerWand(netz).GroupBy(r => r.Ziel).OrderByDescending(x => x.Count()).FirstOrDefault()?.Key;
    private static List<int> Kette(IEnumerable<Tourstueck> stuecke) { var f = new List<int>(); foreach (var s in stuecke) foreach (int x in s.Felder) if (f.Count == 0 || f[^1] != x) f.Add(x); return f; }
    private IEnumerable<Route> RoutenDerWand(int netz) => _g.Routen.Where(r => !r.Versuch && r.Felder.Length > 1 && r.Felder.Count(f => _g.Wand[f] == netz + 1) > r.Felder.Length / 2);
    private bool HoertAuf(int netz)
    {
        if (_wandHoertAuf.TryGetValue(netz, out bool x)) return x;
        var r = RoutenDerWand(netz).ToArray(); var gipfel = _g.Gipfel.Select(o => _g.Orte[o].Feld).ToHashSet();
        return _wandHoertAuf[netz] = r.Length > 0 && r.Count(q => !q.Felder.Any(gipfel.Contains)) > r.Length / 2;
    }

    private Geleistet Bewerte(Tourverlauf v, int k, Tourstueck[] stuecke, List<Ankunft> ziele, double start)
    {
        var letzte = stuecke.Where(s => Zeit(v, s) < ziele[^1].Um - Gleichzeitig).ToArray();
        int rang = Rang(v, k, letzte, start); bool ohneSeil = rang == 6;
        bool flasche = v.Von(k).Any(s => s.MitFlasche.Contains(k));
        var gipfel = new List<Gipfelleistung>(); var wieOft = new List<int>(); double vorher = double.NegativeInfinity; (int, int)? gerade = null; bool winter = false;
        for (int i = 0; i < ziele.Count; i++)
        {
            var z = ziele[i];
            // Zum ersten Gipfel zählt nur der Weg hinauf, danach alles, was ihn mit dem vorigen verbindet
            var teil = stuecke.Where(s => Zeit(v, s) >= vorher - Gleichzeitig && Zeit(v, s) < z.Um - Gleichzeitig && (i > 0 || !s.Abwaerts)).ToArray();
            vorher = z.Um;
            var felder = Kette(teil);
            if (z.Ort >= 0 && _g.Orte[z.Ort].Feld is int gf and >= 0 && (felder.Count == 0 || felder[^1] != gf) && felder.Count > 0 && _g.SindNachbarn(felder[^1], gf)) felder.Add(gf);
            var berg = z.Berg; var b = Buch.AmBerg(berg); bool istWinter = _r.IstWinter(z.Tag, berg.Breite); winter |= istWinter;
            var geklettert = teil.Select(s => Geklettert(v, s)).ToArray();
            int stelle = geklettert.Select(x => x.Wert).DefaultIfEmpty(0).Max(); bool frei = geklettert.All(x => x.Frei), fremd = teil.Any(s => s.Art == Fortbewegung.AmFixseil && s.Fixseil == Fixseilherkunft.Fremdes && !s.Abwaerts);
            int verbindung = -1;
            if (i > 0) wieOft.Add(verbindung = Buch.Verbindung(ziele[i - 1].Ort, z.Ort, stelle));
            var (weg, neu, ab, kurz) = Weg(felder, LinieVon(teil, z, felder), i > 0 ? verbindung : -1);
            bool inDerWand = z.Ort < 0 && felder.Count > 0 && Ende(felder[^1]) == Linienende.InDerWand;
            // Eine Verlängerung, die wieder in der Wand aufhört, zählt nur für sich, als wäre sie eine eigene kurze Route (P340)
            var zaehlt = felder; if (ab > 0) { zaehlt = felder.GetRange(ab, felder.Count - ab); stelle = NeueStelle(v, teil, zaehlt.Skip(1).ToHashSet()); }
            var an = verbindung >= 0 ? new Bisher { Begangen = Math.Max(verbindung, Buch.AnRoute(weg).Begangen), Frei = 2, HoechsterRang = 5, Winter = verbindung } : Buch.AnRoute(weg);
            double tot = _gefahr.JeBegehung(zaehlt, ohneSeil);
            bool erster = neu || (z.Ort >= 0 && b.Begangen == 0);
            var rechnung = new Stufenrechnung(stelle, _r.HoeheStufen(berg.Hoehe, flasche), _r.GefahrStufen(tot), tot, istWinter ? _r.WinterStufen(berg.Hoehe) : 0,
                erster && Buch.Gescheitert(berg.Id, felder.ToHashSet()) >= _r.GescheitertAb ? _r.Gescheitert : 0, fremd ? _r.FremdesFixseil : 0);
            var rekorde = Rekorde(z, berg, b, an, neu, frei, istWinter, flasche, rang, i == 0 ? z.Um - start : 0, k, weg, inDerWand);
            if (neu && z.Ort >= 0 && _g.Orte[z.Ort].Feld >= 0)
            {
                var d = Direttissima.Miss(_g, felder, _g.Orte[z.Ort].Feld, _l); var drin = felder.ToHashSet();
                double bohr = v.Stuecke.Where(s => s.Felder.Any(drin.Contains)).Sum(s => s.Bohrhaken);
                if (d.Gerade && bohr / d.WandhoeheM * 100 <= _l.DirektBohrhaken && !Buch.GeradeGemacht(d.Wand, _g.Orte[z.Ort].Feld)) { rekorde.Add(new(Rekordart.Direttissima, Rekordstufe.Erster, _r.Direttissima)); gerade = (d.Wand, _g.Orte[z.Ort].Feld); }
            }
            double hoch = Hoehenmeter(felder, weg, z.Ort >= 0, ab);
            // Wer verlängert, bekommt mindestens so viel, wie wenn er am Ende der kurzen Route aufgehört hätte
            Gipfelleistung? wieder = null;
            if (ab > 0)
            {
                var alt = felder.GetRange(0, ab + 1); var drin = alt.ToHashSet(); double t = _gefahr.JeBegehung(alt, ohneSeil);
                wieder = Wiederholt(z, berg, b, kurz!, alt, NeueStelle(v, teil, drin), _r.GefahrStufen(t), t, teil.Where(s => s.Felder.Any(drin.Contains)).All(s => Geklettert(v, s).Frei), istWinter, flasche, rang, k);
            }
            gipfel.Add(new Gipfelleistung(berg, z.Ort, weg, neu, frei, rechnung, rekorde) { Wiederholung = wieder, Felder = felder, InDerWand = inDerWand, WandM = WandHoehe(felder), Hoehenmeter = hoch, Laenge = Laenge(hoch, i > 0, z.Ort >= 0 && b.Begangen == 0) });
        }
        double ueber = 1; Rekordstufe? stufe = null;
        if (ziele.Count > 1) (stufe, ueber) = Buch.Ueberschreitung(wieOft);
        else if (ziele[0].Ort >= 0 && gipfel[0].Berg.Hoehe >= _r.UeberEinBergAb && AndereSeite(v, stuecke, ziele[0].Um)) (stufe, ueber) = Buch.Ueberschreitung(new[] { Buch.Ueberschritten(ziele[0].Ort) });
        var l = new Leistung(gipfel, rang, _r.RangMal(rang, gipfel.Max(x => x.Berg.Hoehe)), ueber, stufe, Array.Empty<Preis>(), ziele[^1].Um - start);
        return new Geleistet(l with { Preise = Preise(l, winter, flasche, ziele) }, winter, !flasche, ziele, stuecke, gerade);
    }

    /// <summary>So wie ein Stück geklettert wurde (P47): frei zählt die Stelle ganz, mit Haken der Hakenwert. Am eigenen Fixseil zählt, wie es beim Legen geklettert wurde.</summary>
    private (int Wert, bool Frei) Geklettert(Tourverlauf v, Tourstueck s)
    {
        switch (s.Art)
        {
            case Fortbewegung.Abseilen: return (0, true);
            case Fortbewegung.MitHaken: return (MitHaken(s), false);
            case Fortbewegung.Pendeln: return (s.Wert, false);
            case Fortbewegung.AmFixseil when s.Fixseil == Fixseilherkunft.Eigenes:
                var gelegt = v.Stuecke.Where(x => x.Art is Fortbewegung.Frei or Fortbewegung.MitHaken or Fortbewegung.Pendeln && !x.Abwaerts && Zeit(v, x) < Zeit(v, s) && x.Felder.Any(f => Array.IndexOf(s.Felder, f) >= 0)).Select(x => Geklettert(v, x)).ToArray();
                return gelegt.Length > 0 ? (gelegt.Max(x => x.Wert), gelegt.All(x => x.Frei)) : (s.Wert, true);
            default: return (s.Wert, true);
        }
    }
    private int MitHaken(Tourstueck s)
    {
        int w = 0;
        foreach (int f in s.Felder) w = Math.Max(w, Math.Max((int)_g.Eis[f], _g.Fels[f] >= _u.Regeln.KletternAb ? Math.Min(_g.Fels[f], _u.Regeln.Haken.Wert(_u.Rechnung.Risse(f))) : _g.Fels[f]));
        return s.Wert > 0 ? Math.Min(s.Wert, w) : w;
    }

    // ---- Länge und Verlängern (P340) --------------------------------------------------------------------------------------------------------------

    /// <summary>Ab 500 Höhenmetern zählt eine Route voll. Wer als Erster auf einem Gipfel steht, bekommt immer alles, und in einem Zug zählt die Länge nur bis zum ersten Gipfel.</summary>
    private double Laenge(double hoehenmeter, bool weitererGipfel, bool ersterAufDemGipfel) => weitererGipfel || ersterAufDemGipfel ? 1 : _r.Laenge(hoehenmeter);
    /// <param name="ab">Ab diesem Glied ist es eine Verlängerung, davor war schon jemand.</param>
    private double Hoehenmeter(IReadOnlyList<int> felder, string weg, bool gipfel, int ab)
    {
        if (ab > 0) return Math.Max(0, (double)_g.Z[felder[^1]] - _g.Z[felder[ab]]);
        return _g.Route(weg) is { Felder.Length: > 1 } r && Neuheit.Neu(Neuheit.Zaehlt(_g, r.Felder), felder.ToHashSet()) < _l.NeuAb ? Wandende.Hoehenmeter(_g, r) : Wandende.Hoehenmeter(_g, felder, gipfel);
    }

    /// <summary>Die schwerste Stelle nur auf den neuen Metern.</summary>
    private int NeueStelle(Tourverlauf v, Tourstueck[] teil, HashSet<int> neu)
    {
        int hoch = 0;
        foreach (var s in teil)
        {
            var f = s.Felder.Where(neu.Contains).ToArray();
            if (f.Length > 0) hoch = Math.Max(hoch, Geklettert(v, s with { Felder = f, Wert = Math.Min(s.Wert, f.Max(x => Math.Max((int)_g.Fels[x], _g.Eis[x]))) }).Wert);
        }
        return hoch;
    }

    /// <summary>Hört diese Route mitten in der Wand auf und geht die Linie darüber hinaus weiter? Dann das Glied der Linie, an dem die Route zu Ende ist, sonst -1.</summary>
    private int GehtWeiter(IReadOnlyList<int> route, List<int> linie, HashSet<int> drin)
    {
        if (route.Count < 2 || !drin.Contains(route[^1]) || Ende(route[^1]) != Linienende.InDerWand) return -1;
        int i = linie.LastIndexOf(route[^1]);
        return i < linie.Count - 1 && _g.Z[linie[^1]] > _g.Z[route[^1]] && Neuheit.Neu(Neuheit.Zaehlt(_g, route), drin) < _l.NeuAb ? i : -1;
    }

    /// <summary>Dieselbe Tour, als hätte er am Ende der kurzen Route aufgehört.</summary>
    private Gipfelleistung Wiederholt(Ankunft z, Bergangabe berg, Bisher b, string kurz, IReadOnlyList<int> felder, int stelle, int gefahrstufen, double gefahr, bool frei, bool winter, bool flasche, int rang, int k)
    {
        double hoch = Hoehenmeter(felder, kurz, false, 0);
        return new(berg, -1, kurz, false, frei, new(stelle, _r.HoeheStufen(berg.Hoehe, flasche), gefahrstufen, gefahr, winter ? _r.WinterStufen(berg.Hoehe) : 0, 0, 0), Rekorde(z, berg, b, Buch.AnRoute(kurz), false, frei, winter, flasche, rang, 0, k, kurz, true)) { Felder = felder, InDerWand = true, Hoehenmeter = hoch, Laenge = _r.Laenge(hoch) };
    }

    /// <summary>Die längste schon gemachte kurze Route, die ganz in dieser Linie steckt, mit dem Glied, an dem sie aufhört. 0 heißt keine.</summary>
    private (int Ab, string? Kurz) Verlaengert(List<int> felder, HashSet<int> drin)
    {
        int ab = 0; string? kurz = null; void Pruefe(string id, IReadOnlyList<int> f) { if (GehtWeiter(f, felder, drin) is var i && i > ab) (ab, kurz) = (i, id); }
        foreach (int nr in drin.SelectMany(f => _g.RoutenAmFeld(f)).Distinct()) if (_g.Routen[nr] is { Versuch: false } r && Buch.AnRoute(r.Id).Begangen > 0) Pruefe(r.Id, r.Felder);
        foreach (var (id, f) in Buch.Eigene) Pruefe(id, f);
        return (ab, kurz);
    }

    /// <summary>Die Kennung der geplanten Linie, auf der sie unterwegs waren, sonst ein eigener Name für diesen Weg.</summary>
    private string LinieVon(Tourstueck[] teil, Ankunft z, List<int> felder) => teil.Select(s => s.Linie).Where(s => s is not null && _g.Route(s) is null).GroupBy(s => s).OrderByDescending(x => x.Count()).FirstOrDefault()?.Key ?? $"neu|{z.Berg.Name}|{(felder.Count > 0 ? felder[felder.Count / 2] : -1)}";

    /// <summary>Über welche Route er hinaufkam und ob sie neu ist (P136, P340).</summary>
    /// <param name="linie">Kennung, wenn es keine Route der Karte ist.</param>
    /// <param name="verbindung">Bei einer Überschreitung, wie oft es diese Verbindung schon gab. Sonst -1.</param>
    /// <returns>Ab ist das Glied, ab dem die Meter zählen: 0, außer bei einer Verlängerung, die wieder in der Wand aufhört. Kurz ist dann die Route, die verlängert wurde.</returns>
    private (string Id, bool Neu, int Ab, string? Kurz) Weg(List<int> felder, string linie, int verbindung)
    {
        var drin = felder.ToHashSet(); bool wandende = felder.Count > 0 && Ende(felder[^1]) == Linienende.InDerWand;
        bool klettert = Neuheit.Klettert(_g, felder, _u.Regeln.KletternAb);
        // Eine kurze Route, über die es hinausgeht, ist nicht dieselbe. Wer in der Wand aufhört, hat auch keine gemacht, die bis oben geht (P340)
        var (gleiche, anders) = Neuheit.Aehnlichste(_g, felder, r => !r.Versuch && GehtWeiter(r.Felder, felder, drin) < 0 && !(wandende && (Ende(r.Felder[^1]) != Linienende.InDerWand || Neuheit.Neu(Neuheit.Zaehlt(_g, r.Felder), drin) >= _l.NeuAb))); bool dieselbe = gleiche is not null && anders < _l.NeuAb;
        if (verbindung >= 0) return (dieselbe ? gleiche!.Id : linie, verbindung == 0 && klettert, 0, null);
        double Neues(IEnumerable<int> f) => Neuheit.NeueFelder(_g, f, r => Buch.AnRoute(r.Id).Begangen > 0, Buch.Eigenes);
        // Hat in diesem Spiel schon jemand dieselbe neue Linie geklettert, ist es eine Wiederholung, auch wenn sie bei ihm anders heißt
        if (!dieselbe && Buch.AnRoute(linie).Begangen == 0 && Buch.Eigene.FirstOrDefault(e => GehtWeiter(e.Felder, felder, drin) < 0 && Neuheit.Neu(Neuheit.Zaehlt(_g, felder), e.Felder) < _l.NeuAb && Neuheit.Neu(Neuheit.Zaehlt(_g, e.Felder), drin) < _l.NeuAb) is { Id: { } schon }) return (schon, false, 0, null);
        bool gemacht = dieselbe ? Buch.AnRoute(gleiche!.Id).Begangen > 0 : Buch.AnRoute(linie).Begangen > 0;
        var (ab, kurz) = klettert && !gemacht ? Verlaengert(felder, drin) : (0, null);
        if (ab > 0 && Neues(felder.Skip(ab + 1)) >= _l.NeuAb) return (dieselbe ? gleiche!.Id : linie, true, wandende ? ab : 0, kurz);
        bool neu = klettert && !gemacht && Neues(felder) >= _l.NeuAb && Buch.AnRoute(linie).Begangen == 0;
        if (dieselbe) return (gleiche!.Id, neu, 0, null);
        return neu || Buch.AnRoute(linie).Begangen > 0 ? (linie, neu, 0, null) : (Neuheit.Aehnlichste(_g, felder, r => Buch.AnRoute(r.Id).Begangen > 0).Route?.Id ?? linie, false, 0, null);
    }

    private static Rekordstufe Stufe(int wieOft) => wieOft == 0 ? Rekordstufe.Erster : wieOft == 1 ? Rekordstufe.Wiederholung : Rekordstufe.Danach;

    private List<Rekord> Rekorde(Ankunft z, Bergangabe berg, Bisher b, Bisher an, bool neu, bool frei, bool winter, bool flasche, int rang, double stunden, int k, string weg, bool inDerWand = false)
    {
        var aus = new List<Rekord>(); bool gipfel = z.Ort >= 0;
        void Dazu(Rekordart a, Rekordstufe s, double mal) { if (mal != 1) aus.Add(new(a, s, mal)); }
        void Hoeher((Rekordart A, Rekordstufe S, double Mal) x, (Rekordart A, Rekordstufe S, double Mal) y) { var h = y.Mal > x.Mal || (y.Mal == x.Mal && y.S < x.S) ? y : x; Dazu(h.A, h.S, h.Mal); }

        // Berg, Route und der Zuschlag für wenig bestiegene Achttausender: Es zählt nur der höchste (P318)
        var route = (Rekordart.Route, neu ? Rekordstufe.Erster : an.Begangen == 0 ? Rekordstufe.Danach : Stufe(an.Begangen), 0.0); route.Item3 = _r.Route[(int)route.Item2];
        var aufDemBerg = gipfel ? (Rekordart.Berg, Stufe(b.Begangen), _r.Berg[(int)Stufe(b.Begangen)]) : (Rekordart.Berg, Rekordstufe.Danach, 1.0);
        var wenige = (Rekordart.WenigeOben, Rekordstufe.Wiederholung, gipfel && berg.Hauptgipfel8000 ? _r.WenigeOben(Buch.Menschen(berg)) : 1.0);
        var hoechster = new[] { aufDemBerg, route, wenige }.MaxBy(x => x.Item3);
        // Erste Frau (P191): am Gipfel wie eine erste Wiederholung, in der Nordwand mal 1,5. Mit dem Zuschlag für wenige Leute zählt nur der höhere
        double frau = 1;
        if (k >= 0 && _istFrau(k) && b.Begangen > 0)
        {
            if (gipfel && berg.Ruhm >= 100 && !berg.Erschlossen && !Buch.SchonGemacht("frau|" + berg.Id, _r.FrauGipfelJahr.TryGetValue(berg.Name, out int j) ? j : null)) frau = _r.FrauGipfel;
            else if (_r.FrauWaende.TryGetValue(berg.Id, out var w) && w.Route == weg && !Buch.SchonGemacht("frau|" + berg.Id + "|" + weg, w.Jahr)) frau = _r.FrauWand;
        }
        if (!(frau > 1 && hoechster.Item1 == Rekordart.WenigeOben && frau >= hoechster.Item3)) { Dazu(hoechster.Item1, hoechster.Item2, hoechster.Item3); if (hoechster.Item1 == Rekordart.WenigeOben) frau = 1; }
        Dazu(Rekordart.ErsteFrau, Rekordstufe.Erster, frau);

        if (gipfel && berg.Hoehe >= 8000 && !flasche) Dazu(Rekordart.OhneSauerstoff, Stufe(b.OhneFlasche), _r.OhneSauerstoff[(int)Stufe(b.OhneFlasche)]);
        if (winter)
        {
            var amBerg = (Rekordart.Winter, Stufe(b.Winter), _r.WinterMal[(int)Stufe(b.Winter)]);
            var aufDerRoute = (Rekordart.WinterRoute, neu ? Rekordstufe.Erster : Stufe(an.Winter), _r.WinterRoute[neu ? 0 : (int)Stufe(an.Winter)]);
            if (gipfel || (b.Winter > 0 && !inDerWand)) Hoeher(amBerg, aufDerRoute); else Dazu(aufDerRoute.Item1, aufDerRoute.Item2, aufDerRoute.Item3);
        }
        if (frei && !neu && an.ErstMitHaken && an.Frei <= 1)
        {
            var s = Stufe(an.Frei); var amBerg = b.Begangen > 0 && b.Frei <= 1 && !inDerWand && (gipfel || b.Frei == 0) ? Stufe(b.Frei) : Rekordstufe.Danach;
            Hoeher((Rekordart.FreiRoute, s, _r.Frei(s, false, Buch.FreieWeltweit)), (Rekordart.FreiBerg, amBerg, _r.Frei(amBerg, true, Buch.FreieWeltweit) is var m && amBerg == Rekordstufe.Danach ? 1 : m));
        }
        // Wer in der Wand aufhört, hat auf der Route etwas geschafft, aber nicht auf dem Berg (P340).
        // Rang: nicht auf unbestiegenen Bergen, bei einer neuen Route nur, wenn es ihn auf dem ganzen Berg noch nicht gab (P126)
        if (rang >= _r.RangRekordAb && b.Begangen > 0)
        {
            Rekordstufe Art(Bisher x) => rang > x.HoechsterRang ? Rekordstufe.Erster : rang == x.HoechsterRang && x.MitDiesemRang == 1 ? Rekordstufe.Wiederholung : Rekordstufe.Danach;
            var sb = inDerWand ? Rekordstufe.Danach : Art(b); var sr = neu || an.Begangen == 0 ? Rekordstufe.Danach : Art(an);
            Hoeher((Rekordart.RangBerg, sb, _r.RangBerg[(int)sb]), (Rekordart.RangRoute, sr, _r.RangRoute[(int)sr]));
        }
        if (stunden > 0 && an.BesteZeit is double alt && stunden <= alt * _r.ZeitHoechstens) Dazu(Rekordart.Zeit, Rekordstufe.Erster, _r.Zeit);
        return aus;
    }

    /// <summary>Welcher Rang es wirklich war (P126), 1 Belagerung bis 6 allein ohne Seil.</summary>
    private int Rang(Tourverlauf v, int k, Tourstueck[] zug, double ab)
    {
        if (zug.Any(s => s.Art == Fortbewegung.AmFixseil && s.Fixseil == Fixseilherkunft.Fremdes && !s.Abwaerts)) return 1;
        var hoch = v.Teilnehmer.Where(t => t.Rolle == Tourrolle.Hochtraeger).Select(t => t.Kletterer).ToHashSet();
        int traeger = v.Stuecke.SelectMany(s => s.Leute).Where(hoch.Contains).Distinct().Count();
        if (traeger == 0 && v.Stuecke.Any(s => s.MitHochtraegern)) traeger = Math.Max(1, hoch.Count);
        if (traeger >= _r.BelagerungAb) return 1;
        if (traeger > 0) return 2;
        var felder = zug.SelectMany(s => s.Felder).ToHashSet();
        if (zug.All(s => s.Leute.Length == 1) && !v.Stuecke.Any(s => !s.Leute.Contains(k) && s.Felder.Any(felder.Contains)))
            return zug.All(s => s.Art is Fortbewegung.Gehen or Fortbewegung.Frei && (s.Art == Fortbewegung.Gehen || s.Seil == Seilart.OhneSeil)) && zug.Any(s => s.Art == Fortbewegung.Frei) ? 6 : 5;
        // Vorbereitet sind Fixseile und Lager, die schon standen, bevor er zu diesem Zug losging
        if (v.Stuecke.Any(s => (s.FixseilGelegt > 0 || (s.Art == Fortbewegung.AmFixseil && !s.Abwaerts)) && s.Felder.Any(felder.Contains))) return 3;
        return v.Rasten.Any(r => !r.Biwak && !r.AmAusgangspunkt && v.Seit(r.Von, r.VonUhr) < ab && felder.Contains(r.Feld)) ? 3 : 4;
    }

    /// <summary>Stieg er auf einer anderen Seite ab? Dann teilt der Abstieg höchstens 30 % der Felder mit dem Aufstieg (P316).</summary>
    private bool AndereSeite(Tourverlauf v, Tourstueck[] zug, double oben)
    {
        var auf = zug.Where(s => Zeit(v, s) < oben && !s.Abwaerts).SelectMany(s => s.Felder).ToHashSet(); var ab = zug.Where(s => Zeit(v, s) >= oben).SelectMany(s => s.Felder).ToHashSet();
        return ab.Count > 0 && ab.Count(auf.Contains) <= _l.NeuAb * ab.Count;
    }

    // ---- Große Preise ----------------------------------------------------------------------------------------------------------------------------

    private IReadOnlyList<Preis> Preise(Leistung l, bool winter, bool flasche, IReadOnlyList<Ankunft> ziele)
    {
        var aus = new List<Preis>();
        bool Nimm(string name, Preisangabe p, string? merken = null) { if (!Buch.NochDa(merken ?? name, p.InEcht) || aus.Any(x => x.Name == (merken ?? name))) return false; aus.Add(new(merken ?? name, p.Preis)); return true; }
        for (int i = 0; i < l.Gipfel.Count; i++)
        {
            var g = l.Gipfel[i]; var b = g.Berg; var vorher = Buch.AmBerg(ziele[i].Berg);
            if (b.Hauptgipfel8000 && g.Ort >= 0)
            {
                if (vorher.Begangen == 0) Nimm("erstbesteigung_achttausender", _r.Preis("erstbesteigung_achttausender"), "erstbesteigung_achttausender|" + b.Name);
                if (!flasche)
                {
                    if (b.Name is "Mount Everest" or "K2") { if (!Nimm("erster_achttausender_ohne_flasche_everest_k2", _r.Preis("erster_achttausender_ohne_flasche_everest_k2"))) { string n = b.Name == "K2" ? "k2_ohne_flasche" : "everest_ohne_flasche"; Nimm(n, _r.Preis(n)); } }
                    else if (_r.PreisGibtEs("achttausender_ohne_flasche", b.Name)) Nimm("achttausender_ohne_flasche", _r.Preis("achttausender_ohne_flasche", b.Name), "achttausender_ohne_flasche|" + b.Name);
                }
                if (l.Rang >= 5) { if (b.Name == "Mount Everest") Nimm("everest_allein", _r.Preis("everest_allein")); Nimm("achttausender_allein", _r.Preis("achttausender_allein")); }
                if (l.Rang == 4) Nimm("achttausender_alpinstil", _r.Preis("achttausender_alpinstil"));
                if (winter && vorher.Winter == 0)
                {
                    bool letzter = _r.PreisBerge("achttausender_winter").All(n => n == b.Name || !Buch.NochDa("achttausender_winter|" + n, _r.Preis("achttausender_winter", n).InEcht));
                    Nimm("achttausender_winter", letzter ? _r.Preis("letzter_achttausender_winter") : _r.Preis("achttausender_winter", b.Name), "achttausender_winter|" + b.Name);
                }
                if (l.UeberschreitungStufe is not null) Nimm("ueberschreitung_achttausender", _r.Preis("ueberschreitung_achttausender"));
            }
            bool wand = false;
            if (l.Rang == 6 && !g.InDerWand && g.Rechnung.Stelle >= _r.WandOhneSeilAbWert && g.WandM >= _r.WandOhneSeilAbM && b.Ruhm >= 25)
            {
                int? echt = _r.WandOhneSeilInEcht(b.Name); string merken = "wand_ohne_seil|" + b.Name;
                if (Buch.NochDa(merken, echt))
                {
                    var p = b.Ruhm >= 100 ? Buch.NochDa("wand_ohne_seil_erste", _r.Preis("wand_ohne_seil_erste").InEcht) ? _r.Preis("wand_ohne_seil_erste") : _r.Preis("wand_ohne_seil_weltberuehmt") : _r.Preis("wand_ohne_seil");
                    wand = Nimm("wand_ohne_seil", p with { InEcht = echt }, merken);
                }
            }
            // Weltgrenze: Niemand hat in diesem Stil je eine gleich hohe Stufe geschafft. Nur für Routen bis oben (P340). Je Tour nur einmal, und nicht neben dem Preis für die Wand ohne Seil
            if (!wand && !g.InDerWand && b.Ruhm >= _r.WeltgrenzeBergwert && b.Hoehe < _r.WeltgrenzeUnterM && !aus.Any(p => p.Name.StartsWith("weltgrenze", StringComparison.Ordinal)))
                foreach (var (stil, gilt, stufe) in new[] { ("allein_winter", l.Rang >= 5 && winter, g.Stufe), ("allein", l.Rang >= 5, g.Stufe), ("frei", g.Frei, g.Rechnung.Stelle) })
                    if (gilt && stufe >= _r.WeltgrenzeAb && stufe > Buch.Weltgrenze(stil) && Nimm("weltgrenze", _r.Preis("weltgrenze"), $"weltgrenze|{stil}|{stufe}")) break;
        }
        return aus;
    }
    /// <summary>
    /// Wie hoch das Stück ist, das wirklich in einer Wand liegt und in dem eine sehr schwere Stelle steckt (P126, Merkliste 30). Der Weg zum Einstieg, Bänder außen herum und Kletterei neben der Wand zählen nicht.
    /// Wer erst in der Wand umkehrt und dann außen herum hinaufgeht, bekommt sie dafür auch nicht: Es gilt, was nach dem letzten Mal ganz unten kam.
    /// </summary>
    private double WandHoehe(IReadOnlyList<int> felder)
    {
        if (felder.Count == 0) return 0; double tief = felder.Min(f => _g.Z[f]), beste = 0, unten = 0, oben = 0; int ab = felder.Count - 1, schwer = 0; while (_g.Z[felder[ab]] > tief + 1) ab--;
        for (int i = ab; i <= felder.Count; i++)
        {
            bool wand = i < felder.Count && _g.Wand[felder[i]] > 0; if (!wand) { if (schwer >= _r.WandOhneSeilAbWert) beste = Math.Max(beste, oben - unten); (schwer, unten, oben) = (0, 0, 0); continue; }
            int f = felder[i], w = Math.Max((int)_g.Fels[f], _g.Eis[f]); if (w < _u.Regeln.KletternAb) continue; if (schwer == 0) (unten, oben) = (_g.Z[f], _g.Z[f]); schwer = Math.Max(schwer, w); (unten, oben) = (Math.Min(unten, _g.Z[f]), Math.Max(oben, _g.Z[f]));
        }
        return beste;
    }

    // ---- Verteilen (P189) -------------------------------------------------------------------------------------------------------------------------

    /// <summary>Rechnet die ganze Tour für alle, die dabei waren.</summary>
    public Tourergebnis Rechne(Tourverlauf v)
    {
        var team = v.Teilnehmer.Where(t => t.Rolle is Tourrolle.Teilnehmer or Tourrolle.Leiter or Tourrolle.Gast).ToArray();
        var geschafft = team.ToDictionary(t => t.Kletterer, t => Leistungen(v, t.Kletterer));
        bool drama = v.Vorfaelle.Any(x => x.Art is Vorfallart.Tot or Vorfallart.SehrSchwer or Vorfallart.Gerettet);
        // Wen alle für tot hielten und wer trotzdem zurückkommt, der bekommt dafür feste 300 statt Berg mal 2, und die gehören ihm allein (P191)
        var zurueck = v.Vorfaelle.Where(x => x.Art == Vorfallart.Vermisst).Select(x => x.Kletterer).Where(k => v.Vorfaelle.All(x => x.Kletterer != k || x.Art != Vorfallart.Tot)).ToHashSet(); double Dazu(int k) => zurueck.Contains(k) ? _r.TotGeglaubt * _r.NurSchlagzeile : 0; bool Drama(int k) => drama && !zurueck.Contains(k);
        // Was die anderen aus dem Team abbekommen, ist die beste Leistung derer, die oben waren
        var beste = geschafft.Values.SelectMany(x => x).Select(x => x.Leistung).OrderByDescending(x => x.Wert(_r)).FirstOrDefault();
        var hoch = beste is null ? HoechsterPunkt(v) : null;
        var aus = new List<Personenwert>();
        foreach (var t in v.Teilnehmer)
        {
            if (!geschafft.TryGetValue(t.Kletterer, out var l)) { aus.Add(new(t.Kletterer, Rolle.NichtImTeam, 0, Array.Empty<Leistung>(), 0, 0)); continue; }
            if (l.Count > 0)
            {
                var mit = l.Select(x => (x.Leistung, Rolle: x.Wo.Select(z => RolleOben(v, t, z)).MinBy(r => -Anteil(r)))).Select(x => (x.Leistung, x.Rolle, Punkte: x.Leistung.Wert(_r) * Anteil(x.Rolle))).OrderByDescending(x => x.Punkte).ToArray();
                double ansehen = 0, ruhm = 0;
                for (int i = 0; i < mit.Length; i++) { ansehen += mit[i].Punkte * Math.Pow(_r.WeitereMal, i); ruhm += mit[i].Leistung.RuhmPunkte(_r, Drama(t.Kletterer)) * Anteil(mit[i].Rolle) * _r.NurSchlagzeile; }
                aus.Add(new(t.Kletterer, mit[0].Rolle, Anteil(mit[0].Rolle), mit.Select(x => x.Leistung).ToArray(), ansehen, ruhm + Dazu(t.Kletterer)));
                continue;
            }
            var rolle = v.Expedition && t.Rolle == Tourrolle.Leiter ? Rolle.LeiterUnten : Rolle.Unten;
            if (beste is not null) aus.Add(new(t.Kletterer, rolle, Anteil(rolle), new[] { beste }, beste.Wert(_r) * Anteil(rolle), beste.RuhmPunkte(_r, Drama(t.Kletterer)) * Anteil(rolle) * _r.NurSchlagzeile + Dazu(t.Kletterer)));
            else
            {
                double ruhm = Dazu(t.Kletterer) + (Drama(t.Kletterer) && v.Zielgipfel is int zg ? Buch.Gipfel(zg).Ruhm * _r.Drama * _r.NurSchlagzeile : 0);
                if (hoch is null) { aus.Add(new(t.Kletterer, rolle, 0, Array.Empty<Leistung>(), 0, ruhm)); continue; }
                // Die Gruppe, die am höchsten war, zählt als Gipfelteam
                if (v.HoechsterPunkt(t.Kletterer) is double h && h >= hoch.Value.Hoehe - 1) rolle = v.Expedition ? t.Rolle == Tourrolle.Leiter ? Rolle.LeiterUndChef : Rolle.Oben : Rolle.OhneChefOben;
                aus.Add(new(t.Kletterer, rolle, Anteil(rolle), Array.Empty<Leistung>(), hoch.Value.Wert * Anteil(rolle), ruhm, true));
            }
        }
        return new Tourergebnis(aus, beste);
    }

    private double Anteil(Rolle r) => r switch { Rolle.LeiterUndChef => _r.LeiterUndChef, Rolle.Chef => _r.Chef, Rolle.Oben => _r.Oben, Rolle.OhneChefOben => _r.OhneChef, Rolle.LeiterUnten => _r.LeiterUnten, Rolle.Unten => _r.Unten, _ => 0 };

    /// <summary>
    /// Ohne Chef bekommt unter Freunden jeder den ganzen Wert. Eine Expedition hat immer einen Leiter. Wer allein oben ankommt, ist sein eigener Gipfelchef.
    /// </summary>
    private static Rolle RolleOben(Tourverlauf v, Tourteilnehmer t, Ankunft z)
    {
        if (!v.Expedition && z.Chef is null) return Rolle.OhneChefOben;
        bool leitet = t.Rolle == Tourrolle.Leiter || (!v.Expedition && z.Chef == t.Kletterer && v.Leiter is null), chef = z.Chef == t.Kletterer || z.Leute.Count == 1 || (z.Chef is null && t.Rolle == Tourrolle.Leiter);
        return chef ? leitet ? Rolle.LeiterUndChef : Rolle.Chef : Rolle.Oben;
    }

    // ---- Höher als alle davor (P190) ------------------------------------------------------------------------------------------------------------------

    /// <summary>Wer scheitert, bekommt einen Teil, wenn an diesem Berg oder auf dieser Route noch niemand oben war und keiner höher kam. Dasselbe gilt an Achttausendern für den Winter und ohne Flasche.</summary>
    private (double Wert, double Hoehe)? HoechsterPunkt(Tourverlauf v)
    {
        if (v.HoechsterPunkt() is not double hoehe || v.Zielgipfel is not int ort) return null;
        var berg = Buch.Gipfel(ort); var b = Buch.AmBerg(ort);
        var linie = v.Ziellinie is null ? null : _g.Route(v.Ziellinie) is { Felder.Length: > 1 } r ? Linie.Aus(r) : _linie(v.Ziellinie);
        if (linie is null) return null;
        var an = Buch.AnRoute(linie.Id); bool neu = an.Begangen == 0 && Neuheit.Klettert(_g, linie.Felder, _u.Regeln.KletternAb);
        double oben = b.Begangen == 0 ? berg.Hoehe : linie.Felder.Max(f => (double)_g.Z[f]), basis = berg.Hoehe >= _r.RangAbM ? _g.Z[v.Ausgangspunkt] : _g.Z[linie.Felder.FirstOrDefault(f => _g.Art[f] == Gelaende.Klettern, linie.Start)];
        if (oben <= basis) return null;
        // Die Stufe, die eine Begehung hätte: Wo mit Haken geklettert werden darf, zählt an schweren Stellen der Hakenwert
        int Stelle() => linie.Felder.Max(f => Math.Max((int)_g.Eis[f], !v.FreiGeplant && _g.Fels[f] >= 7 ? Math.Min(_g.Fels[f], _u.Regeln.Haken.Wert(_u.Rechnung.Risse(f))) : _g.Fels[f]));
        bool flasche = v.Stuecke.Any(s => s.MitFlasche.Length > 0), winter = _r.IstWinter(v.Stuecke[^1].Tag, berg.Breite); double tot = _gefahr.JeBegehung(linie.Felder), beste = 0;
        var versuche = _g.RoutenAmZiel(berg.Id).Select(nr => _g.Routen[nr]).Where(x => x.Versuch && x.Jahr < Buch.Jahr && x.Felder.Length > 0).ToArray(); var drin = linie.Felder.ToHashSet();
        // Wer eine kurze Route verlängern wollte, war erst darüber höher als alle davor (P340)
        int ab = neu ? Verlaengert(linie.Felder.ToList(), drin).Ab : 0; double lang = Laenge(Hoehenmeter(linie.Felder, linie.Id, _g.OrteAmFeld(linie.Ziel).Contains(ort), Ende(linie.Ziel) == Linienende.InDerWand ? ab : 0), false, b.Begangen == 0), schon = ab > 0 ? _g.Z[linie.Felder[ab]] : 0;
        double? AufDerLinie() => versuche.Where(x => Neuheit.Neu(Neuheit.Zaehlt(_g, x.Felder), drin) < _l.NeuAb).Select(x => (double?)x.Felder.Max(f => _g.Z[f])).Append(ab > 0 ? schon : null).Max();
        void Pruefe(double mal, double? bisher)
        {
            int stufe = Stelle() + _r.HoeheStufen(berg.Hoehe, flasche) + _r.GefahrStufen(tot) + (winter ? _r.WinterStufen(berg.Hoehe) : 0);
            beste = Math.Max(beste, Anteilig(berg.Szene * _r.StufeMal(stufe) * lang * mal, (hoehe - basis) / (oben - basis), bisher is double x ? (x - basis) / (oben - basis) : null));
        }
        if (b.Begangen == 0) Pruefe(_r.Berg[0], b.HoechsterPunkt); else if (neu) Pruefe(_r.Route[0], AufDerLinie());
        if (berg.Hauptgipfel8000 && b.Begangen > 0)
        {
            if (winter && b.Winter == 0) Pruefe(_r.WinterMal[0], null);
            if (!flasche && b.OhneFlasche == 0) Pruefe(_r.OhneSauerstoff[0], null);
        }
        return beste > 0 ? (beste, hoehe) : null;
    }

    /// <summary>Der Teil vom Wert der Erstbegehung (P190), Tabelle „Höher als alle davor“.</summary>
    /// <param name="anteil">Wie weit er kam, 0 bis 1 vom Basislager oder Einstieg bis oben.</param>
    /// <param name="bisher">Wie weit jemand anderes schon war, null wenn noch niemand dran war.</param>
    public double Anteilig(double voll, double anteil, double? bisher)
    {
        if (anteil >= 1 || anteil <= bisher) return 0;
        return anteil >= .9 ? voll * _r.LetztesZehntel : anteil >= 2 / 3.0 ? voll * _r.LetztesDrittel : bisher is not null ? voll * _r.Darunter : 0;
    }

    // ---- Eintragen und Planen ------------------------------------------------------------------------------------------------------------------------

    /// <summary>Trägt ein, was auf dieser Tour gelang. Je Leistung einmal, auch wenn mehrere dabei waren.</summary>
    public void Merke(Tourverlauf v, ISet<string>? schon = null)
    {
        var alle = v.Teilnehmer.Where(t => t.Rolle != Tourrolle.Traeger).SelectMany(t => Leistungen(v, t.Kletterer)).ToArray();
        foreach (var x in alle.GroupBy(x => string.Join("|", x.Leistung.Gipfel.Select(g => g.Ort + ":" + g.Weg))).Select(g => (Beste: g.MaxBy(y => y.Leistung.Wert(_r))!, Menschen: g.SelectMany(y => y.Wo).SelectMany(w => w.Leute).Distinct().Count())))
        {
            string schluessel = $"{v.Beginn.DayNumber}|{v.BeginnUhr:F2}|{(v.Teilnehmer.Count > 0 ? v.Teilnehmer[0].Kletterer : -1)}|{string.Join("|", x.Beste.Leistung.Gipfel.Select(g => g.Ort + ":" + g.Weg))}";
            if (schon is not null && !schon.Add(schluessel)) continue;
            Buch.Merke(x.Beste.Leistung, x.Beste.Winter, x.Beste.OhneFlasche, x.Menschen, x.Beste.Gerade, schluessel);
        }
    }

    /// <summary>
    /// Was eine Linie ungefähr wert ist, wenn alles klappt, für den, der plant (P316). Geschätzt mit dem, was er weiß, deshalb kann es danach anders kommen. Alle Gipfel auf der Linie zählen.
    /// </summary>
    /// <param name="bild">Wie er den Berg sieht, vorher eingelesen.</param>
    /// <param name="ziel">Der Berg, zu dem die Linie gehört, wenn sie unter dem Gipfel endet.</param>
    /// <param name="oben">Der Gipfel, auf den sie vom Ende der Linie noch gehen, sonst -1.</param>
    public Leistung? Schaetze(Linie linie, Bergbild bild, Expeditionsart art, bool frei, bool flasche, DateOnly gipfeltag, int ziel = -1, int oben = -1)
    {
        var orte = linie.Felder.Select((f, i) => (Glied: i, Ort: _g.OrteAmFeld(f).FirstOrDefault(o => _g.Orte[o].Art == "gipfel", -1))).Where(x => x.Ort >= 0).DistinctBy(x => x.Ort).ToList();
        var berg0 = ziel >= 0 ? Buch.Gipfel(ziel) : linie.Route is { } lr ? Buch.Ziel(lr.Ziel, _g.Z[linie.Ziel]) : null; if (oben >= 0 && orte.All(o => o.Ort != oben)) orte.Add((linie.Anzahl - 1, oben));
        if (orte.Count == 0) { if (berg0 is null) return null; orte.Add((linie.Anzahl - 1, -1)); }
        int rang = (int)art + 1, von = 0; var gipfel = new List<Gipfelleistung>(); var wieOft = new List<int>(); int vorher = -1;
        foreach (var (glied, ort) in orte)
        {
            var felder = linie.Felder.Skip(von).Take(glied - von + 1).ToList(); von = glied;
            var bekannt = felder.Where(f => !bild.Grau[f]).ToArray();
            int stelle = bekannt.Select(f => Bergbild.Ganz(frei ? bild.Schwer[f] : bild.Wert(f))).DefaultIfEmpty(0).Max(); double schlimm = bekannt.Select(f => bild.Gefahr[f]).DefaultIfEmpty(0).Max();
            bool mitHaken = !frei && bekannt.Any(f => bild.MitHaken[f]);
            var z = new Ankunft(0, gipfeltag, ort, ort >= 0 ? Buch.Gipfel(ort) : berg0!, Array.Empty<int>(), null); var berg = z.Berg; var b = Buch.AmBerg(berg); bool winter = _r.IstWinter(gipfeltag, berg.Breite);
            int verbindung = vorher >= 0 ? Buch.Verbindung(vorher, ort, stelle) : -1; if (vorher >= 0) wieOft.Add(verbindung); vorher = ort;
            var (weg, neu, ab, kurz) = Weg(felder, linie.Id, verbindung); Gipfelleistung? wieder = null; bool inDerWand = ort < 0 && Ende(felder[^1]) == Linienende.InDerWand;
            // In der Wand aufhören zählt nur auf einer ganzen Route, und wo er nach seiner Meinung abseilen kann (P340)
            if (inDerWand && linie.Route is null && ((!neu && _g.Route(weg)?.Felder[^1] != linie.Ziel && Buch.AnRoute(linie.Id).Begangen == 0) || !Wandende.KannAbseilen(_g, linie.Ziel, bild.Riss(linie.Ziel), bild.Wer.Bohrzeug, Wandende.StehtStand(_g, linie.Ziel, r => Buch.AnRoute(r.Id).Begangen > 0) || Buch.Eigenes(linie.Ziel), _l))) return null;
            if (ab > 0) { var alt = felder.GetRange(0, ab + 1); var da = alt.Where(f => !bild.Grau[f]).ToArray(); wieder = Wiederholt(z, berg, b, kurz!, alt, da.Select(f => Bergbild.Ganz(frei ? bild.Schwer[f] : bild.Wert(f))).DefaultIfEmpty(0).Max(), _r.GeschaetzteGefahrStufen(da.Select(f => bild.Gefahr[f]).DefaultIfEmpty(0).Max()), 0, frei || !da.Any(f => bild.MitHaken[f]), winter, flasche, rang, -1); var nur = felder.Skip(ab + 1).Where(f => !bild.Grau[f]).ToArray(); stelle = nur.Select(f => Bergbild.Ganz(frei ? bild.Schwer[f] : bild.Wert(f))).DefaultIfEmpty(0).Max(); schlimm = nur.Select(f => bild.Gefahr[f]).DefaultIfEmpty(0).Max(); }
            var an = verbindung >= 0 ? new Bisher { Begangen = verbindung, Frei = 2, HoechsterRang = 5, Winter = verbindung } : Buch.AnRoute(weg);
            var rechnung = new Stufenrechnung(stelle, _r.HoeheStufen(berg.Hoehe, flasche), _r.GeschaetzteGefahrStufen(schlimm), 0, winter ? _r.WinterStufen(berg.Hoehe) : 0, 0, 0);
            var rekorde = Rekorde(z, berg, b, an, neu, !mitHaken, winter, flasche, rang, 0, -1, weg, inDerWand);
            if (neu && ort >= 0 && Direttissima.Miss(_g, felder, _g.Orte[ort].Feld, _l) is { Gerade: true } d && !Buch.GeradeGemacht(d.Wand, _g.Orte[ort].Feld)) rekorde.Add(new(Rekordart.Direttissima, Rekordstufe.Erster, _r.Direttissima));
            double hoch = Hoehenmeter(felder, weg, ort >= 0, ab);
            gipfel.Add(new Gipfelleistung(berg, ort, weg, neu, !mitHaken, rechnung, rekorde) { Wiederholung = wieder, Felder = felder, InDerWand = inDerWand, WandM = WandHoehe(felder), Hoehenmeter = hoch, Laenge = Laenge(hoch, gipfel.Count > 0, ort >= 0 && b.Begangen == 0) });
        }
        double ueber = 1; Rekordstufe? stufe = null; if (wieOft.Count > 0) (stufe, ueber) = Buch.Ueberschreitung(wieOft);
        return new Leistung(gipfel, rang, _r.RangMal(rang, gipfel.Max(x => x.Berg.Hoehe)), ueber, stufe, Array.Empty<Preis>());
    }
}
