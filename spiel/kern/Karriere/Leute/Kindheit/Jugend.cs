using System.Text.Json;

namespace MountainMaster.Kern.Karriere.Leute;

/// <summary>Was man bis 18 lernt, Jahr für Jahr, mit den normalen Lernregeln (P55, P56, P188). Gegenstück zu verfahren/spiel/jugend_probe.py.</summary>
public sealed class Jugend
{
    private readonly JsonElement _k, _j; private readonly Leuteregeln _r;
    private readonly double[] _satz = new double[Begriffe.AnzahlFaehigkeiten], _teile = new double[Begriffe.AnzahlFaehigkeiten];
    public Jugend(JsonElement kindheit, Leuteregeln r)
    {
        (_k, _j, _r) = (kindheit, r.D.GetProperty("jugend"), r);
        foreach (var p in r.D.GetProperty("alltag").GetProperty("punkte_je_stunde").EnumerateObject()) _satz[(int)Enum.Parse<Faehigkeit>(p.Name)] = p.Value.GetDouble();
        foreach (var p in r.D.GetProperty("alltag").GetProperty("teile").EnumerateObject()) _teile[(int)Enum.Parse<Faehigkeit>(p.Name)] = p.Value.GetDouble();
    }

    private static double Z(JsonElement e, string n) => e.GetProperty(n).GetDouble();

    /// <summary>Was in einem Jahr an Stunden zusammenkommt: für jede Fähigkeit die Stunden und wie schwer es war.</summary>
    public readonly record struct Stoff(double Stunden, double Schwere);

    /// <summary>So viele Tage draußen mit solchen Stellen.</summary>
    public Stoff[] Touren(double tage, int alter, double schwere)
    {
        double h = 0; foreach (var x in _j.GetProperty("stunden_je_tag").EnumerateArray()) if (alter >= x[0].GetDouble()) h = x[1].GetDouble();
        int g = alter >= _j.GetProperty("selbst_ab").GetInt32() ? 1 : 0; var s = new Stoff[Begriffe.AnzahlFaehigkeiten]; var a = _j.GetProperty("ausdauer"); var k = _j.GetProperty("kraft");
        s[(int)Faehigkeit.Fels] = new(tage * h * Z(_j, "fels_anteil"), schwere);
        s[(int)Faehigkeit.Eis] = new(alter >= Z(_j, "eis_ab") ? tage * h * Z(_j, "eis_anteil") : 0, Math.Min(schwere, Z(_j, "eis_schwer_hoechstens")));
        s[(int)Faehigkeit.Ausdauer] = new(tage * Z(a, "stunden"), Math.Min(Z(a, "schwer_hoechstens"), Z(a, "schwer_ab") + (alter - 6) / 3.0));
        s[(int)Faehigkeit.Kraft] = new(tage * Z(k, "stunden"), Math.Min(Z(k, "schwer_hoechstens"), Z(k, "schwer_ab") + (alter - 6) / 3.0));
        s[(int)Faehigkeit.Orientierung] = new(tage * _j.GetProperty("orientierung_stunden")[g].GetDouble(), schwere - 1);
        s[(int)Faehigkeit.Risiko] = new(tage * h * _j.GetProperty("risiko_mal")[g].GetDouble(), schwere);
        s[(int)Faehigkeit.Nerven] = new(tage * h * _j.GetProperty("nerven_mal")[g].GetDouble(), schwere);
        s[(int)Faehigkeit.Ueberleben] = new(tage * Z(_j, "naechte_je_tag") * Z(_j, "nacht_punkte"), Z(_j, "nacht_schwer"));
        return s;
    }

    /// <summary>Tage, die von selbst zusammenkommen: mit dem Freund draußen und mit dem Mentor.</summary>
    public double VonSelbst(int alter)
    {
        var v = _k.GetProperty("von_selbst"); var m = _k.GetProperty("mentor_touren_im_jahr");
        return alter < 13 ? (alter < 11 ? Z(v, "tage_7_bis_10") : Z(v, "tage_11_bis_12")) + (alter >= 9 ? Z(m, "9_bis_12") : 0) : alter < 15 ? Z(m, "13_bis_14") : 0;
    }
    public static double SchwereVonSelbst(int alter) => alter < 9 ? 2 : alter < 13 ? 3 : 4;

    /// <summary>Bis 14 bringt jede Stunde die Hälfte, und was für dieses Talent bis 18 zu gut ist, lernt man nur noch zu einem Zehntel.</summary>
    private double Bremse(int alter, Talentstufe t, double koennen)
    {
        var f = _k.GetProperty("frueh_gut"); string name = t switch { Talentstufe.Niedrig => "niedrig", Talentstufe.Normal => "normal", Talentstufe.Gut => "gut", Talentstufe.Elite => "elite", _ => "aussergewoehnlich" };
        return (alter >= 15 ? 1 : Z(_k, "lernen_bis_14_mal")) * (alter <= f.GetProperty("bis_alter").GetInt32() && koennen >= Z(f.GetProperty("voll_bis_wert"), name) ? Z(f, "darueber_mal") : 1);
    }

    /// <param name="training">Ganze Trainingstage im Jahr in Fels, Eis, Ausdauer und Kraft.</param>
    /// <param name="tempo">Talent, Schwerpunkt und Bremse bei diesem Können.</param>
    public void Jahr(double[] koennen, int alter, Stoff[] stoff, IReadOnlyList<double> training, Talentstufe t, Func<Faehigkeit, double, double> tempo, Func<Faehigkeit, double>? grenze = null)
    {
        for (int schritt = 0; schritt < 20; schritt++)
            for (int i = 0; i < koennen.Length; i++)
            {
                var f = (Faehigkeit)i; double v = koennen[i];
                if (_satz[i] == 0) continue;
                double p = stoff[i].Stunden / 20 * _satz[i] * _r.Passung(Math.Min(stoff[i].Schwere, v + 1) - v);
                if (i < 4 && training[i] > 0 && v < _r.DaheimImWinter(f)) p += training[i] / 20 * _r.PunkteJeTrainingstag;
                koennen[i] = Math.Min(grenze?.Invoke(f) ?? 10, v + p * tempo(f, v) * Bremse(alter, t, v) / _r.Noetig(v));
            }
    }

    public Func<Faehigkeit, double, double> Tempo(Talentstufe t, Schwerpunkt s) => (f, v) => _r.Tempo(t, s, f, v);

    /// <summary>Verteilt Trainingstage so, wie es jemand ohne eigenen Plan tut.</summary>
    public double[] Aufgeteilt(double tage) => Enumerable.Range(0, 4).Select(i => tage * _teile[i]).ToArray();

    /// <summary>Eine der drei Spalten aus der Tabelle: wenig, normal oder alles fürs Klettern.</summary>
    public (double Training, double Touren, double Schwere) Spalte(string art) { var e = _k.GetProperty("beispiele").GetProperty(art); return (Z(e, "training_tage_im_monat"), Z(e, "touren_tage_im_jahr"), Z(e, "schwere")); }

    /// <summary>Eine ganze Jugend nach einer Spalte der Tabelle.</summary>
    public double[] Ganz(string art, Talentstufe t, Func<Faehigkeit, double, double> tempo, int bis = 18)
    {
        var s = Spalte(art); var k = Anfang();
        for (int a = 7; a < bis; a++) Jahr(k, a, a < 15 ? Touren(VonSelbst(a), a, SchwereVonSelbst(a)) : Touren(s.Touren, a, s.Schwere), Aufgeteilt(a < 13 ? 0 : s.Training * 12), t, tempo);
        return k;
    }
    public double[] Anfang() { var k = Enumerable.Repeat(1.0, Begriffe.AnzahlFaehigkeiten).ToArray(); k[(int)Faehigkeit.Hoehe] = Z(_j, "hoehe"); k[(int)Faehigkeit.Fuehrung] = Z(_j, "fuehrung"); return k; }
    public byte[] Beispiel(string art, Talentstufe t, Schwerpunkt s) => Ganz(art, t, Tempo(t, s)).Select((v, i) => (byte)Math.Clamp((int)(v + 1e-9), 1, Hoechstwerte.Fuer(t, s, (Faehigkeit)i))).ToArray();
}
