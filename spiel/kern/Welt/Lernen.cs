namespace MountainMaster.Kern.Welt;

/// <summary>
/// Wann man was über einen Berg lernt (P221, P224): beim Klettern, im Vorbeigehen, mit dem Fernglas, beim Zuschauen, von Bildern.
/// Schwierigkeit und Gefahr lernt man immer getrennt. Alle Würfe hängen nur an Kletterer, Stelle und Tour (oder Ort und Tag), Neuladen ändert also nichts.
/// </summary>
public sealed class Lernen
{
    /// <summary>Bis zu dieser Entfernung sieht man alles, auch Risse und lose Steine (P104).</summary>
    public const double Nah = 300;

    private readonly Gelaende _g;
    private readonly Sicht _sicht;
    private readonly Wissensregeln _r;

    public Lernen(Gelaende g, Sicht sicht, Wissensregeln regeln) { _g = g; _sicht = sicht; _r = regeln; }

    /// <summary>
    /// Würfe, ob jemand eine Gefahrenstelle erkennt: einmal je Stelle, Ort und Tag (P104). Bei Lawinen ist die Stelle der ganze Hang, bei Steinschlag und Seracs das Feld.
    /// </summary>
    private readonly struct Blickwurf
    {
        private readonly FesterWurf _w;
        private readonly Gelaende _g;
        public Blickwurf(Gelaende g, string wer, string ort) { _g = g; _w = new FesterWurf("gefahr|" + wer + "|" + ort); }

        /// <summary>Was er an diesem Feld übersieht, wenn er mit dieser Chance erkennt.</summary>
        public Gefahrenart Uebersieht(int f, double chance)
        {
            var u = Gefahrenart.Keine;
            long n = _g.N;
            if (_g.StufeLawine[f] > 0 && _w[_g.LawinenHang[f] is var h and > 0 ? -(long)h - 1 : f] >= chance) u |= Gefahrenart.Lawine;
            if (_g.StufeStein[f] > 0 && _w[n + f] >= chance) u |= Gefahrenart.Steinschlag;
            if (_g.StufeSerac[f] > 0 && _w[2 * n + f] >= chance) u |= Gefahrenart.Serac;
            return u;
        }
    }

    private Gefahrenart Da(int f) => (_g.StufeLawine[f] > 0 ? Gefahrenart.Lawine : 0) | (_g.StufeStein[f] > 0 ? Gefahrenart.Steinschlag : 0) | (_g.StufeSerac[f] > 0 ? Gefahrenart.Serac : 0);

    /// <summary>
    /// Er ist diese Felder gegangen. Sie und alle direkt daneben sind bekannt. Gefahren erkennt er aus der Nähe mit seiner Risikoeinschätzung, bei schlechter Sicht nur halb so oft.
    /// </summary>
    /// <param name="ort">Was den Wurf festlegt, etwa Tour und Abschnitt.</param>
    public void Geklettert(EigeneKarte k, Blick wer, IEnumerable<int> felder, string ort, bool freieSicht = true)
    {
        var w = new Blickwurf(_g, k.Kennung, ort);
        double chance = _r.GefahrNah * _r.Erkennt(wer.Risiko) * (freieSicht ? 1 : .5);
        var alle = new HashSet<int>();
        foreach (int f in felder) { alle.Add(f); foreach (int b in _g.Nachbarn(f)) alle.Add(b); }
        foreach (int f in alle) k.Lerne(f, Wissen.Packe(3, 2, true, w.Uebersieht(f, chance)));
    }

    /// <summary>
    /// Was er nach einem Abschnitt der Tour nebenbei mitbekommt. Bis 300 m jede Gefahr mal Risikoeinschätzung, weiter weg nur bei freier Sicht: ein Drittel der Gefahren
    /// und, wer nach neuen Linien schaut, einen Teil der Schwierigkeiten (ein Wurf je Feld und Tour). Sucher mit Fernglas sind sich danach ziemlich sicher.
    /// </summary>
    public void Vorbeigehen(EigeneKarte k, Blick wer, int hier, string tour, int tag, bool freieSicht, bool fernglas = false)
    {
        k.Altere(tag);
        var w = new Blickwurf(_g, k.Kennung, $"{hier}|{tag}");
        var schwer = new FesterWurf($"nebenbei|{k.Kennung}|{tour}");
        double erkennt = _r.Erkennt(wer.Risiko), nah = _r.GefahrNah * erkennt * (freieSicht ? 1 : .5), fern = freieSicht ? _r.GefahrOhneFernglas * erkennt : 0;
        double anteil = freieSicht ? _r.Nebenbei(wer.Neugier) : 0;
        int stufe = fernglas && wer.Neugier == Neugier.Sucher ? 2 : 1;
        foreach (var (f, e) in Aussicht(hier, freieSicht))
        {
            if (anteil > 0 && schwer[f] < anteil) k.Lerne(f, Wissen.Packe(stufe, 0, Griffe(f, stufe), Gefahrenart.Keine));
            var da = Da(f);
            if (da == 0) continue;
            var u = w.Uebersieht(f, e <= Nah ? nah : fern);
            if ((da & ~u) != 0) k.Lerne(f, Wissen.Packe(0, e <= Nah ? 2 : stufe, false, u));      // was er nicht bemerkt, darüber denkt er auch nicht nach
        }
    }

    /// <summary>Was man von diesen Plätzen sieht, für die letzten gemerkt: Die ganze Seilschaft schaut vom selben Platz, und auf dem Rückweg kommt sie dort noch einmal vorbei.</summary>
    private List<(int Feld, double Entfernung)> Aussicht(int hier, bool freieSicht)
    {
        lock (_aussicht)
        {
            int i = _aussicht.FindIndex(x => x.Hier == hier && x.Frei == freieSicht); if (i < 0) { _aussicht.Add((hier, freieSicht, _sicht.Sichtbar(_sicht.AugenAuf(hier), freieSicht ? double.PositiveInfinity : Nah))); i = _aussicht.Count - 1; if (_aussicht.Count > 12) { _aussicht.RemoveAt(0); i--; } }
            return _aussicht[i].Was;
        }
    }
    private readonly List<(int Hier, bool Frei, List<(int Feld, double Entfernung)> Was)> _aussicht = new();

    /// <summary>
    /// Er nimmt sich Zeit und schaut mit dem Fernglas (ein Tag im Basislager). Alles Sichtbare ist danach ziemlich sicher, zwei Drittel der Gefahren mal Risikoeinschätzung erkennt er.
    /// Was er übersieht, hält er für sicher. Bei Nacht und schlechter Sicht bringt es nichts. Gibt die Zahl der gesehenen Felder.
    /// </summary>
    public int Fernglas(EigeneKarte k, Blick wer, int hier, int tag, bool freieSicht)
    {
        k.Altere(tag);
        if (!freieSicht) return 0;
        var w = new Blickwurf(_g, k.Kennung, $"{hier}|{tag}");
        double erkennt = _r.Erkennt(wer.Risiko);
        var l = _sicht.Sichtbar(_sicht.AugenAuf(hier));
        foreach (var (f, e) in l) k.Lerne(f, Wissen.Packe(2, 2, Griffe(f, 2), w.Uebersieht(f, (e <= Nah ? _r.GefahrNah : _r.GefahrMitFernglas) * erkennt)));
        return l.Count;
    }

    /// <summary>
    /// Er schaut vom Lager aus zu, was abgeht. Wie oft etwas kommt, weiß er am Anfang auf 2 Stufen genau, nach 2 Tagen auf 1, nach 14 Tagen genau. Dann hat er auch gesehen, was er vorher übersehen hatte (Annahme).
    /// </summary>
    public void Zuschauen(EigeneKarte k, int hier, int tage, bool freieSicht)
    {
        if (!freieSicht || tage <= 0) return;
        int stufe = 3 - _r.Zuschauen(k.SchautZu(hier, tage));
        foreach (var (f, _) in _sicht.Sichtbar(_sicht.AugenAuf(hier)))
            if (Da(f) is var da && da != 0)
            {
                byte jetzt = k.Roh(f);
                bool kennt = Wissen.Gefahr(jetzt) > 0;
                if (stufe == 3) k.Lerne(f, Wissen.Packe(0, 3, false, Gefahrenart.Keine));
                else if (kennt) k.Lerne(f, Wissen.Packe(0, stufe, false, Wissen.Uebersehen(jetzt)));
            }
    }

    /// <summary>Er schaut sich ein Bild an, gekauft oder von einem Freund. Alles darauf ist unsicher, zwei Drittel der Gefahren mal Risikoeinschätzung erkennt er.</summary>
    /// <param name="felder">Aus <see cref="Routensicht.BildFelder"/> oder <see cref="Routensicht.VonRoute"/>.</param>
    /// <param name="bild">Kennung des Bilds. Dasselbe Bild zweimal anzuschauen bringt nichts Neues.</param>
    public void Bild(EigeneKarte k, Blick wer, IEnumerable<int> felder, string bild)
    {
        var w = new Blickwurf(_g, k.Kennung, "bild|" + bild);
        double chance = _r.GefahrVomBild * _r.Erkennt(wer.Risiko);
        foreach (int f in felder) k.Lerne(f, Wissen.Packe(1, 1, Griffe(f, 1), w.Uebersieht(f, chance)));
    }

    /// <summary>Sieht man aus der Ferne, ob es Griffe gibt? Nur Risse und Kamine, und nur bei schwerem Fels kommt es darauf an.</summary>
    private bool Griffe(int f, int stufe) =>
        _g.Art[f] != Gelaende.Klettern || _g.Fels[f] < 6 || _r.SiehtGriffe(_g.Bausteine[_g.Baustein[f]], _g.Haken[f], stufe == 1 ? Sehweise.Bild : Sehweise.Fernglas);
}
