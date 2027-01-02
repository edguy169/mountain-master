using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Bewegung;

/// <summary>
/// Wie es zu einer Stunde an einem Ort ist, so weit es die Bewegung und die Gefahren angeht. Wetter und Schnee kommen aus S1, hier wird nur nachgeschlagen.
/// </summary>
/// <param name="Nass">0 trocken bis 1 ganz nass.</param>
/// <param name="Vereist">Nasser Fels, der gefroren ist.</param>
public readonly record struct Wetterlage(double Grad, Windstufe Wind, bool Gewitter, bool Nebel, bool Niederschlag, bool Dunkel, double Nass, bool Vereist)
{
    /// <summary>Grau in grau, ohne dass etwas fällt (LAWINEN L2). Die Sonne kommt kaum durch.</summary>
    public bool Bewoelkt { get; init; }
    /// <summary>Der Wind, der beim Kletterer ankommt: weniger auf der geschützten Seite (WETTER Punkt 1). Danach richtet sich, wie schwer es ist und wie schnell er geht.</summary>
    public Windstufe AmMann { get; init; } = Wind;
    public bool Sturm => Wind >= Windstufe.Sturm;
    /// <summary>Sturm oder Gewitter, beides kostet beim Klettern gleich viel.</summary>
    public bool Schlimm => Sturm || Gewitter;
    /// <summary>Nacht, Nebel, Niederschlag oder Sturm nehmen die Sicht (P104).</summary>
    public bool SchlechteSicht => Dunkel || Nebel || Niederschlag || Sturm;
    public bool Gefroren => Grad < 0;
    public static readonly Wetterlage Schoen = new(5, Windstufe.Windstill, false, false, false, false, 0, false);
}

/// <summary>
/// Schlägt Wetter, Nässe, Schnee und Licht nach und merkt sich, was in dieser Höhenstufe schon gerechnet ist. Es gelten dieselben Höhenstufen wie beim Schnee.
/// Nässe und Vereisung ergeben sich aus dem Wetter der letzten Tage, gespeichert wird nichts.
/// </summary>
public sealed class Verhaeltnisse
{
    private const int Hoechstens = 20000;

    public WeltAmBerg Welt { get; }
    private readonly Nassregeln _nass;
    private readonly Eisanteilregeln _eisanteil;
    private readonly Dictionary<(int Stufe, int Tag), double> _eislage = new();
    private readonly double _festBis, _harsch;
    private readonly Dictionary<(int Stufe, int Schritt), Naesse> _wetter = new();
    /// <summary>Wie nass der Fels nach einem Schritt ist. Rest: Stunden, bis er trocken ist, Ganz: so lange dauert es von ganz nass. Nach einem Schauer gilt Rest ab dem Ende des Schauers, davor steht der Fels noch wie am Ende des Schritts davor.</summary>
    private readonly record struct Naesse(Wetterschritt W, double Rest, double Ganz, bool Vereist, double DavorNass, bool DavorVereist);
    private readonly Dictionary<(int Stufe, int Schritt), Wetterschritt> _roh = new();
    private readonly double[] _grenze;
    private Schneelage? _lage;
    private int _lageTag = -1, _lageAbgaenge, _lageJetzt; private double _lageStunde = -1;
    private readonly object _schloss = new(); private int _fassung;
    /// <summary>Hat die Geschichte ein anderes Wetter bestellt, gilt nichts mehr, was gemerkt ist (FIX-14 E, Fund 6).</summary>
    private void Frisch() { if (_fassung == Welt.Wetter.Fassung) return; _fassung = Welt.Wetter.Fassung; _roh.Clear(); _wetter.Clear(); _eislage.Clear(); _lage = null; }

    public Verhaeltnisse(WeltAmBerg welt, Bewegungsregeln regeln)
    {
        Welt = welt; _nass = regeln.Nass; _eisanteil = regeln.Eisanteil; _festBis = regeln.FesterSchneeBisGrad; _harsch = regeln.Punkte.BruchharschStunden;
        _grenze = Schneegrenzen(welt.Gelaende.Schneegrenze, (hoehe, monat) => welt.Wetter.Monatsmittel(welt.Zone, hoehe, monat));
    }

    // ---- Fester Schnee --------------------------------------------------------------------------------------------------------------------

    /// <summary>
    /// ANNAHME (Auftrag S3): Schneegrenze je Monat. Im wärmsten Monat die der Karte, sonst dort, wo es in dem Monat genauso warm ist, also tiefer. Es gilt dieselbe Temperatur wie im Wetter, auch die am Boden gemessene (P302, FIX-W). Kennt die Karte keine, liegt sie im wärmsten Monat auf der Nullgradgrenze.
    /// </summary>
    /// <param name="grad">Mittlere Temperatur auf dieser Höhe in der Mitte dieses Monats.</param>
    public static double[] Schneegrenzen(double karte, Func<double, int, double> grad)
    {
        const double ganzOben = 9000, tiefste = -5000, schritt = 50; double Hoehe(int m, double g)
        {
            // Von oben her suchen: Über Eis kann es am Boden wieder kälter werden, fester Schnee beginnt dort, wo es zum ersten Mal so warm ist
            double h = ganzOben; if (grad(h, m) >= g) return h; while (h > tiefste && grad(h - schritt, m) < g) h -= schritt; double unten = h - schritt; for (int i = 0; i < 30; i++) { double mitte = (unten + h) / 2; if (grad(mitte, m) >= g) unten = mitte; else h = mitte; } return h;
        }
        bool kennt = karte is > 0 and < ganzOben; double grenze = kennt ? Enumerable.Range(1, 12).Max(m => grad(karte, m)) : 0; var r = Enumerable.Range(1, 12).Select(m => Hoehe(m, grenze)).ToArray(); return kennt ? r.Select(h => Math.Min(h, karte)).ToArray() : r;
    }
    public double Schneegrenze(int monat) => _grenze[monat - 1];

    /// <summary>Liegt hier ein Boden aus Firn oder Eis, auch wo die Karte Fels, Geröll oder Wiese hat? Gilt nur, wo man geht, und nicht im Steilen.</summary>
    public bool FesterSchnee(int feld, DateOnly tag)
    {
        var g = Welt.Gelaende;
        return g.Z[feld] >= _grenze[tag.Month - 1] && Math.Max(g.Fels[feld], g.Eis[feld]) < 3 && g.Steil[feld] <= _festBis && g.Art[feld] != Gelaende.Wasser;
    }

    /// <summary>
    /// Harter Firn wird in der Sonne erst Bruchharsch, dann weich (Tagesgang). Wann er weich ist, sagt der Schnee aus S1, davor liegt eine Stunde Bruchharsch.
    /// </summary>
    public bool Bruchharsch(int feld, DateOnly tag, double uhr)
    {
        (tag, uhr) = Zeit(tag, uhr);
        if (Schnee(tag, uhr).Weich(feld)) return false;
        var k = Welt.Schnee.Klasse(feld); var (d, h) = Zeit(tag, uhr + _harsch);
        return Welt.Schnee.Weich(k.Hoehenstufe, k.Richtung, Wetter.TagNr(d), h);
    }

    /// <summary>Ist der Firn hier bis aufs blanke Eis weggeschmolzen? Unter der Schneegrenze des Monats bleibt vom Winterschnee nichts, und darunter kommt altes Eis hervor.</summary>
    public bool Ausgeapert(int feld, DateOnly tag, double uhr) => Welt.Gelaende.Z[feld] < _grenze[Zeit(tag, uhr).Tag.Month - 1] && Schnee(tag, uhr).Stufe(feld) == Schneestufe.Keiner;

    /// <summary>Welcher Teil eines Felds mit Fels und Eis gerade Eis ist, 0 bis 1 (P97). In der Karte steht der Sommer, das Wetter der letzten Tage verschiebt es.</summary>
    public double Eisanteil(int feld, DateOnly tag, double uhr)
    {
        int nr = Wetter.TagNr(Zeit(tag, uhr).Tag), stufe = Welt.Schnee.Hoehenstufe(Welt.Gelaende.Z[feld]); double lage;
        lock (_schloss)
        {
            Frisch();
            if (!_eislage.TryGetValue((stufe, nr), out lage))
            {
                double summe = 0; bool trocken = true;
                for (int s = nr * 3 - 1; s >= (nr - _eisanteil.Tage) * 3; s--) { var w = Roh(stufe, s); summe += w.Grad; if (s >= (nr - _eisanteil.TrockenTage) * 3 && (w.RegenMm > 0 || w.SchneeCm > 0)) trocken = false; }
                if (_eislage.Count >= Hoechstens) _eislage.Clear();
                _eislage[(stufe, nr)] = lage = _eisanteil.Lage(summe / (_eisanteil.Tage * 3), trocken);
            }
        }
        return _eisanteil.Anteil(Welt.Gelaende.AnteilEis[feld] / 100.0, lage);
    }

    // ---- Wetter ---------------------------------------------------------------------------------------------------------------------------

    /// <summary>Aus einem Zeitpunkt, der über Mitternacht hinausgehen darf, Tag und Uhrzeit.</summary>
    public static (DateOnly Tag, double Uhr) Zeit(DateOnly tag, double uhr)
    {
        int d = (int)Math.Floor(uhr / 24);
        return (tag.AddDays(d), uhr - d * 24);
    }

    /// <summary>Das Wetter einer Höhenstufe in einem Schritt von acht Stunden, drei je Tag seit Weltbeginn.</summary>
    public Wetterschritt Schritt(int stufe, int schritt) { lock (_schloss) { Frisch(); return Roh(stufe, schritt); } }

    private Wetterschritt Roh(int stufe, int schritt)
    {
        if (_roh.TryGetValue((stufe, schritt), out var w)) return w;
        if (_roh.Count >= Hoechstens) _roh.Clear();
        // Vor dem Beginn der Welt gilt wie beim Schnee dasselbe Datum ein Jahr später
        int s = schritt;
        while (s < 0) s += 365 * 3;
        return _roh[(stufe, schritt)] = Welt.Wetter.Schritt(Welt.Zone, Welt.Schnee.Mitte(stufe), Wetter.Weltbeginn.AddDays(s / 3), s % 3);
    }

    private Naesse An(int stufe, int schritt)
    {
        if (_wetter.TryGetValue((stufe, schritt), out var x)) return x;
        double nass = 0, dauer = 1, eis = 0, davor = 0; bool davorEis = false; int regen = 0;       // Stunden, bis der Fels trocken und das Eis weg ist
        for (int s = schritt - _nass.RueckblickTage * 3; s <= schritt; s++)
        {
            var w = Roh(stufe, s); if (s == schritt) (davor, davorEis) = (nass / dauer, eis > 0);
            if (w.RegenMm > 0 && w.Kurz)
            {
                // Ein kurzer Schauer zählt nicht als Dauerregen, und danach trocknet es schon wieder
                regen = 0; if (nass < _nass.Schauer) dauer = nass = _nass.Schauer; eis = 0; if (s < schritt) nass = Math.Max(0, nass - (8 - w.NassBis) / (w.Phase == Phase.Gut ? 1 : _nass.WolkenMal));
            }
            else if (w.RegenMm > 0)
            {
                regen++;
                dauer = nass = regen >= _nass.DauerregenAb ? _nass.Dauerregen : _nass.Schauer;
                eis = 0;
            }
            else
            {
                regen = 0;
                double weg = 8 / (w.Phase == Phase.Gut ? 1 : _nass.WolkenMal);
                if (nass > 0 && w.Grad < 0) { eis = _nass.Vereist; nass = 0; }
                else if (eis > 0) eis = Math.Max(0, eis - weg);
                nass = Math.Max(0, nass - weg);
            }
        }
        if (_wetter.Count >= Hoechstens) _wetter.Clear();
        return _wetter[(stufe, schritt)] = new(Roh(stufe, schritt), nass, dauer, eis > 0, davor, davorEis);
    }

    /// <summary>Wetter und Licht an diesem Feld. Die Uhrzeit darf über 24 hinausgehen.</summary>
    public Wetterlage Um(int feld, DateOnly tag, double uhr) { lock (_schloss) { Frisch(); return AufHoehe(Welt.Schnee.Hoehenstufe(Welt.Gelaende.Z[feld]), tag, uhr, Welt.Talwind.Mal(Welt.Gelaende, feld), Welt.Talwind.AmKletterer(Welt.Gelaende, feld)); } }

    private Wetterlage AufHoehe(int stufe, DateOnly tag, double uhr, double wind, double amMann)
    {
        (tag, uhr) = Zeit(tag, uhr);
        var a = An(stufe, Wetter.TagNr(tag) * 3 + (uhr < 8 ? 0 : uhr < 16 ? 1 : 2)); var w = a.W; double nass = a.Rest / a.Ganz; bool vereist = a.Vereist;
        if (w.Kurz && w.RegenMm > 0) { int h = (int)uhr % 8; /* auf ganze Stunden, so rechnet auch der Fernblick */ if (h < w.NassVon) (nass, vereist) = (a.DavorNass, a.DavorVereist); else nass = h < w.NassBis ? 1 : Math.Max(0, a.Rest - (h + 1 - w.NassBis) / (w.Phase == Phase.Gut ? 1 : _nass.WolkenMal)) / a.Ganz; }
        w = w.Zur(uhr); if (Welt.Wetter.Regie is not null) { w = Welt.Wetter.Erzaehlt(tag, uhr, Welt.Schnee.Mitte(stufe), w); if (w.RegenMm > 0) nass = 1; }
        return new Wetterlage(w.Grad, Welt.Wetter.Weniger(w, wind).Wind, w.Gewitter, w.Nebel, w.RegenMm > 0 || w.SchneeCm > 0, Welt.Wetter.Hell(Welt.Zone, tag) is not var (von, bis) || uhr < von || uhr >= bis, nass, vereist) { Bewoelkt = w.Bewoelkt, AmMann = Welt.Wetter.Weniger(w, amMann).Wind };
    }

    /// <summary>Der Schnee zu dieser Stunde, auf ganze Stunden genau. Dieselbe Stunde wird nur einmal gerechnet. Nur Lawinen zählen auf die Minute: Ein Hang ist leer, sobald er abgegangen ist.</summary>
    public Schneelage Schnee(DateOnly tag, double uhr)
    {
        (tag, uhr) = Zeit(tag, uhr);
        double stunde = Math.Floor(uhr); int nr = Wetter.TagNr(tag), jetzt = Welt.Schnee.LetzterAbgang(MountainMaster.Kern.Welt.Schnee.Minute(tag, stunde), MountainMaster.Kern.Welt.Schnee.Minute(tag, uhr));
        lock (_schloss)
        {
            Frisch();
            if (_lage is null || _lageTag != nr || _lageStunde != stunde || _lageAbgaenge != Welt.Schnee.Aenderung || _lageJetzt != jetzt) (_lage, _lageTag, _lageStunde, _lageAbgaenge, _lageJetzt) = (Welt.Schnee.Lage(tag, stunde, jetzt), nr, stunde, Welt.Schnee.Aenderung, jetzt);
            return _lage;
        }
    }
}
