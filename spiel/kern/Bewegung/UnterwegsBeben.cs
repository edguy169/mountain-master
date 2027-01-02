using MountainMaster.Kern.Gefahren;
using MountainMaster.Kern.Welt;
using G_ = MountainMaster.Kern.Gefahren.Einschlag;

namespace MountainMaster.Kern.Bewegung;

// Ein Beben am Berg (LAWINEN L6). In dieser Minute bekommt jeder Hang, jeder Eisabbruch und jede brüchige Wand einmal eine eigene Chance. Alles sind feste Würfe, deshalb ist es für alle Teams dasselbe Beben
public sealed partial class Unterwegs
{
    private DateTime _bebenAb = DateTime.MaxValue, _bebenBis; private IReadOnlyList<Beben> _beben = Array.Empty<Beben>();

    /// <summary>Bebt es hier in dieser Zeit? Eine Vorwarnung gibt es nicht, gefragt wird erst, wenn die Zeit vergangen ist.</summary>
    public IEnumerable<Beben> BebenZwischen(DateTime von, DateTime bis)
    {
        if (von < _bebenAb || bis > _bebenBis) { _bebenAb = von.Date; _bebenBis = von.Date.AddDays(Math.Max(200, (bis - von).TotalDays + 1)); _beben = _welt.Erdbeben.Zwischen(_welt.Wetter.Zone(_welt.Zone).Lage, DateOnly.FromDateTime(_bebenAb), DateOnly.FromDateTime(_bebenBis)); }
        if (_beben.Count == 0) return Array.Empty<Beben>(); return _beben.Where(b => Bebenstand.Wann(b) is var t && t > von && t <= bis);
    }

    /// <summary>Ab wann wirklich ein Hubschrauber frei ist. In den Tagen nach einem starken Beben wird er meistens in den Tälern gebraucht, dann kommt er erst danach.</summary>
    /// <param name="ab">Ab dann käme er sonst.</param>
    public DateTime HubschrauberFrei(DateTime ab, DateTime jetzt, Zufall w)
    {
        var r = _welt.Beben; DateTime? stark = null; foreach (var b in BebenZwischen(jetzt.AddDays(-r.HubschrauberTage), jetzt)) if (b.Staerke == Bebenstaerke.Stark) stark = Bebenstand.Wann(b);
        return stark is { } s && w.Random() >= r.HubschrauberMal && s.AddDays(r.HubschrauberTage) is var frei && frei > ab ? frei : ab;
    }

    private static string Kennung(Beben b) => $"{b.Tag.DayNumber}|{(int)(b.Uhr * 60)}";
    private FesterWurf Wurf(Beben b, string was) => new($"{_welt.Wetter.Saat}|beben {was}|{Kennung(b)}");

    /// <summary>
    /// Was dieses Beben ausgelöst hat. Beim ersten Mal wird es gewürfelt: Die Lager und Seile, über die etwas kommt, sind weg, und die Hänge darüber sind leer. Hänge, die niemanden erreichen, werden nur gezählt.
    /// </summary>
    public Bebenstand Bebt(Beben b)
    {
        foreach (var x in _welt.Bebenstaende) if (x.Was == b) return x;
        var s = new Bebenstand { Was = b }; var w = _welt.Beben.Von(b.Staerke); var schnee = _v.Schnee(b.Tag, b.Uhr); var wurf = Wurf(b, "hang");
        foreach (uint h in Gefahren.Haenge.Alle) { int f = Gefahren.Haenge.Feld(h); double neu = schnee.Neuschnee(f); var stufe = _welt.Schnee.LawinenstufeBei(neu); if (wurf[h] < w.Hang[(int)stufe] && Gefahren.Schnee(f, neu, b.Tag)) s.Haenge[h] = stufe; }
        foreach (long z in Eisabbrueche) if (Bricht(b, z)) s.Eisabbrueche++;
        _welt.Bebenstaende.RemoveAll(x => x.Um < s.Um.AddDays(-BebenBleibtTage)); _welt.Bebenstaende.Add(s);
        // Was dort steht und hängt, trifft es, auch wenn gerade niemand dort ist
        var weg = new List<int>(); foreach (int f in MitLager(Lager?.Invoke()).Concat(Fixseile.Felder).Distinct().ToArray()) if (Trifft(s, f) is { } t && (t.Hang != 0 || t.Eis)) { weg.Add(f); Leere(s, t.Hang); }
        if (weg.Count > 0) Zerstoere(weg, b.Tag, b.Uhr, Lager?.Invoke());
        var stein = Wurf(b, "seil"); foreach (int f in Fixseile.Felder.ToArray()) if (_g.Stein[f] > 0 && stein[f] < Steine(b, f)) Fixseile.Steinschlag(f);
        return s;
    }
    /// <summary>So lange steht im Spielstand, was ein Beben ausgelöst hat. Weiter als ein paar Tage liegen die Uhren der Teams nie auseinander.</summary>
    private const int BebenBleibtTage = 5;

    private void Leere(Bebenstand s, uint hang) { if (hang != 0 && !(_welt.Schnee.AbgegangeneHaenge.ContainsKey(hang) && _v.Schnee(s.Was.Tag, s.Was.Uhr + .02).Abgegangen(hang))) _welt.Schnee.Abgegangen(hang, s.Was.Tag, s.Was.Uhr); }

    // Die Karte sagt nur, wie sehr ein Feld vom Eis bedroht ist, nicht von welchem Abbruch. ANNAHME: Alles Bedrohte im selben Quadrat liegt unter demselben
    private long Zelle(int f) => ((long)Math.Floor(_g.X[f] / _welt.Beben.EisabbruchM) << 32) ^ (uint)(int)Math.Floor(_g.Y[f] / _welt.Beben.EisabbruchM);
    private long[]? _eisabbrueche; private long[] Eisabbrueche => _eisabbrueche ??= Enumerable.Range(0, _g.N).Where(f => _g.Serac[f] > 0).Select(Zelle).Distinct().ToArray();
    private bool Bricht(Beben b, long zelle) => Wurf(b, "eis")[zelle] < _welt.Beben.Von(b.Staerke).Eis;
    /// <summary>Chance, dass hier einer von einem Stein getroffen wird: so oft wie sonst in so vielen Tagen.</summary>
    private double Steine(Beben b, int f) => 1 - Math.Exp(-_g.Stein[f] * Gefahren.R.SteinKarte * 24 * _welt.Beben.Von(b.Staerke).SteinTage);

    /// <summary>Bricht das Team mit diesem Leiter nach dem Beben ab? Nach einem starken bleibt höchstens jedes dritte, je nach Vorsicht. Ein fester Wurf, für alle Gruppen eines Teams derselbe.</summary>
    public bool BrichtNachBebenAb(Beben b, Entscheiden.Wesen leiter, int nummer) => Wurf(b, "bleibt")[nummer] < _welt.Beben.BrichtAb(b.Staerke, (leiter & Entscheiden.Wesen.Vorsichtig) != 0, (leiter & Entscheiden.Wesen.Waghalsig) != 0);

    /// <summary>Kommt in diesem Beben etwas über dieses Feld? Die größte Lawine zählt, 0 heißt keine.</summary>
    public (uint Hang, Lawinenstufe Stufe, bool Eis)? Trifft(Bebenstand s, int f)
    {
        uint hang = 0; var stufe = Lawinenstufe.Ruhig; int weiter = _welt.Beben.Von(s.Was.Staerke).Weiter;
        foreach (var (h, x) in s.Haenge) if ((hang == 0 || x > stufe) && Gefahren.Haenge.ErreichtImBeben(h, f, x, weiter, _welt.Beben.Auslauf)) (hang, stufe) = (h, x);
        bool eis = _g.Serac[f] > 0 && Bricht(s.Was, Zelle(f)); return hang == 0 && !eis ? null : (hang, stufe, eis);
    }

    /// <summary>Diese Leute erleben das Beben hier. Was über sie kommt, wirkt wie sonst auch, und wer ohne Seil im steilen Fels ist, kann stürzen.</summary>
    /// <param name="st">Die Stelle, auf der sie gerade sind, null, wenn sie irgendwo zusammensitzen.</param>
    /// <param name="anteil">Wie weit der Vorderste auf dieser Stelle ist, 0 bis 1.</param>
    public Ergebnis ImBeben(IReadOnlyList<Geher> leute, Bebenstand s, int feld, Zufall wurf, Stelle? st = null, Vorgehen? wie = null, double anteil = 0, int vorn = 0, Func<Geher, double>? schlaeft = null)
    {
        var (tag, uhr) = (s.Was.Tag, s.Was.Uhr); var a = new Lauf(leute, tag, uhr, wurf) { Schlaeft = schlaeft }; wie ??= new Vorgehen(); var platz = new Stelle { Nr = -1, Glieder = new[] { new Glied(feld, 0, 0) }, LaengeM = 0, Hoehenmeter = 0, Wert = 0, Gefahr = 0, Ort = -1, Minuten = 0 };
        if (st is not null) { double m = anteil * st.LaengeM; int k = 0; while (k < st.Glieder.Length - 1 && m > st.Glieder[k].LaengeM) m -= st.Glieder[k++].LaengeM; feld = st.Glieder[k].Feld; a.Glied = k; a.Anteil = st.Glieder[k].LaengeM > 0 ? Math.Clamp(m / st.Glieder[k].LaengeM, 0, 1) : .5; a.Vorn = vorn % leute.Count; }
        bool frei = st is { Klettern: true } && !wie.AmFixseil && Art(leute, wie) == Seilart.OhneSeil; var w = _welt.Beben.Von(s.Was.Staerke);
        if (Trifft(s, feld) is { } t)
        {
            if (t.Eis) Einschlag(a, feld, G_.Serac, -1, 0, wie, frei, st);
            if (t.Hang != 0 && a.Tot.Any(x => !x))
            {
                Leere(s, t.Hang); var da = Enumerable.Range(0, leute.Count).Where(i => !a.Tot[i]).ToArray(); int mitte = da[(int)(wurf.Random() * da.Length)]; if (st is not null) Fixseile.Loesche(st.Glieder.Select(x => x.Feld));
                var wen = st is null ? da : wie.Abstand == Abstand.Einzeln ? new[] { mitte } : WirfErfasste(a, st, a.Glied, a.Anteil, wie, a.Vorn, mitte, t.Stufe, false, t.Hang); Merke(a, st, wie, t.Stufe, t.Hang, feld, -1, wen); Verschuettet(a, feld, wen, 0);
            }
        }
        for (int i = 0; i < leute.Count; i++) if (!a.Tot[i] && _g.Stein[feld] > 0 && wurf.Random() < Steine(s.Was, feld)) Einschlag(a, feld, G_.Stein, a.Nummern[i], 0, wie, frei, st);
        if (frei && _g.Fels[feld] > 0 && _g.Steil[feld] >= _welt.Beben.SturzAbGrad) for (int i = 0; i < leute.Count; i++) if (!a.Tot[i] && !a.Liegt[i] && wurf.Random() < w.Sturz) { Faellt(a, i, Sicherung.FaelltOhneSeil(leute[i], st!, feld, 1000, tag, uhr), 100, 0); a.Unfaelle[i][^1] = a.Unfaelle[i][^1] with { Grund = Sturzgrund.Beben }; }
        return Fertig(a, platz, new Vorgehen(), 0, a.Unfaelle.Any(x => x.Count > 0) ? Ausgang.Unfall : Ausgang.Geschafft, null, null, null, 0, Stueckart.Warten);
    }
}
