using System.Text;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Gefahren;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Wert;

/// <summary>
/// Wie gefährlich eine Linie auch für gute Leute ist, für die Stufe der Tour (P127). Gerechnet mit zwei Leuten, die Lawinen, Eis, Steine und Spalten kennen, an einem guten Tag im Sommer.
/// Das hängt nur an der Linie und nicht daran, wie die Tour lief. Je Linie wird einmal gerechnet und nichts gewürfelt.
/// </summary>
public sealed class Tourgefahr
{
    private readonly Unterwegs _u; private readonly Gelaende _g; private readonly Wertregeln _r; private readonly Geher[] _leute; private readonly Treffer _t;
    private readonly Dictionary<string, double> _schon = new(StringComparer.Ordinal);

    /// <param name="koerper">Regeln für den Körper, die beiden Leute sind gesund und ausgeruht.</param>
    public Tourgefahr(Unterwegs u, Wertregeln r, Koerperregeln koerper)
    {
        _u = u; _g = u.Welt.Gelaende; _r = r; _t = u.Treffer;
        var alles = new[] { Teil.Seil, Teil.Steigeisen, Teil.Pickel, Teil.Eisgeraete, Teil.Helm, Teil.Felssicherung, Teil.Steigklemmen, Teil.Trittleitern };
        _leute = new[] { -1, -2 }.Select(nr =>
        {
            var k = new Kletterer { Nummer = nr, Geburtstag = new DateOnly(u.Welt.Jahr.Jahr - 28, 1, 1) };
            for (int i = 0; i < k.Koennen.Length; i++) k.Koennen[i] = (byte)r.Gefahrprobe.Koennen;
            return new Geher(k, new Koerper(k, koerper), Ausstattung.Neueste(u.Welt.Jahr, alles)) { KenntWeg = true };
        }).ToArray();
    }

    /// <summary>Chance zu sterben, für jeden einzelnen und einmal hinauf, 0 bis 1. Stürze zählen nur ohne Seil.</summary>
    public double JeBegehung(IReadOnlyList<int> felder, bool ohneSeil = false)
    {
        var s = new StringBuilder(ohneSeil ? "o" : "m"); foreach (int f in felder) s.Append(',').Append(f);
        string id = s.ToString();
        return _schon.TryGetValue(id, out double p) ? p : _schon[id] = Rechne(felder, ohneSeil);
    }

    private double Rechne(IReadOnlyList<int> felder, bool ohneSeil)
    {
        if (felder.Count < 2) return 0;
        var p = _r.Gefahrprobe; double hoch = felder.Max(f => (double)_g.Z[f]);
        // Der erste gute Tag im Sommer. Kommt in vier Wochen keiner, zählt der letzte
        var tag = new DateOnly(_u.Welt.Jahr.Jahr, _g.Suedhalbkugel ? p.MonatSued : p.MonatNord, 1);
        for (int i = 0; i < 27 && !Wetter.GuterTag(_u.Welt.Wetter.Tag(_u.Welt.Zone, hoch, tag)); i++) tag = tag.AddDays(1);
        double lebt = 1, uhr = p.Uhr, heute = 0;
        for (int von = 0; von < felder.Count;)
        {
            int bis = von;
            while (bis + 1 < felder.Count && _g.SindNachbarn(felder[bis], felder[bis + 1])) bis++;
            if (bis > von)
                foreach (var st in Weg.Ueber(_g, felder.Skip(von).Take(bis - von + 1).ToArray(), _u.Regeln).Stellen)
                {
                    if (heute >= p.StundenAmTag) { uhr = p.Uhr; heute = 0; }                 // am nächsten Morgen weiter, biwakiert wird an sicheren Plätzen
                    var (h, sturz) = Zeit(st, tag, uhr, ohneSeil);
                    lebt *= (1 - sturz) * (1 - Math.Min(1, VonAussen(st, tag, uhr, h)));
                    uhr += h; heute += h;
                }
            von = bis + 1;
        }
        return 1 - lebt;
    }

    private (double Stunden, double Sturz) Zeit(Stelle st, DateOnly tag, double uhr, bool ohneSeil)
    {
        if (ohneSeil && st.Klettern) { var o = _u.Frage(_leute[..1], st, new Vorgehen { Seil = Seilart.OhneSeil }, tag, uhr); if (o.Hindernis == Hindernis.Keins) return (o.Stunden, o.JeKletterer[0].Sturz); }
        var a = _u.Frage(_leute, st, new Vorgehen { Seil = st.Klettern ? Seilart.Gesichert : Seilart.Gleichzeitig }, tag, uhr);
        if (st.Klettern && (a.Hindernis != Hindernis.Keins || a.Klappt <= _u.Regeln.Haken.ErlaubtBis))
        {
            var b = _u.Frage(_leute, st, new Vorgehen { MitHaken = true }, tag, uhr);
            if (b.Hindernis == Hindernis.Keins) a = b;
        }
        return (a.Hindernis == Hindernis.Keins ? a.Stunden : st.Minuten / 60, 0);
    }

    /// <summary>Tot durch das, was von oben kommt oder unter einem nachgibt. Vorn geht jeder die Hälfte der Zeit.</summary>
    private double VonAussen(Stelle st, DateOnly tag, double uhr, double stunden)
    {
        var ge = _u.Gefahren; var r = ge.R; double tot = 0, risiko = _r.Gefahrprobe.Koennen, sieht = ge.SiehtChance(risiko, false);
        var nummern = new[] { -1, -2 }; double stein = _t.Stein().Tot;
        for (int i = 0; i < st.Glieder.Length; i++)
        {
            var x = st.Glieder[i]; int f = x.Feld; double h = st.LaengeM > 0 ? stunden * x.LaengeM / st.LaengeM : 0, m = x.LaengeM / 100;
            var e = ge.Echt(f, tag, uhr, nummern);
            tot += e.Stein * h * stein + e.Serac * h * _t.Serac(_g.Steil[f]).Tot + e.Blitz * h * _u.Regeln.BlitzTot;
            tot += (e.Lawine * h + e.LawineLoesen * m) * _t.LawineTot(_g.LawinenWand[f] != 0, 1, null);
            tot += (_t.WechteVonOben(_g.Steil[f], false).Tot * e.WechteMittel + _t.WechteVonOben(_g.Steil[f], true).Tot * e.WechteGross) * h;
            if (e.Spalte > 0) tot += .5 * ge.SpalteJe100(f, _u.Rechnung.V.Um(f, tag, uhr), tag, uhr, risiko, false) * ge.SpaltenM(st, i) * _t.Spalte(2).Tot;
            if (e.Wechte > 0)
            {
                double mit = _g.Wechte[f] >= 3 ? r.WechteBeide : 0, bricht = e.Wechte * m * (1 - sieht * (1 - r.WechteErkannt));
                tot += .5 * bricht * (mit + (1 - mit) * (1 - r.WechtePartner) + mit);
            }
            uhr += h;
        }
        return tot;
    }
}
