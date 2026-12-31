using System.Text.Json;

namespace MountainMaster.Kern.Leiten;

/// <summary>Was der Planer über den Berg und das Team weiß, wenn er die Tage bis zum Gipfel schätzt (P98).</summary>
/// <param name="Hoehe">Basislager und alle Lager, von unten nach oben.</param>
/// <param name="Stunden">Je Etappe von Lager zu Lager, ohne Last bergauf.</param>
/// <param name="BedarfKg">Was in jedem Lager liegen soll, vom untersten bis zum letzten.</param>
/// <param name="Gross">Stelle des großen Lagers unter den Lagern, ab 0.</param>
/// <param name="Kraft">Mittlere Kraft derer, die tragen.</param>
/// <param name="Pech">Chance, dass an einem Tag etwas schiefgeht, hängt an der Führung.</param>
/// <param name="Gut">Anteil der Tage mit gutem Wetter unten und ganz oben.</param>
public sealed record Aufbaulage(double[] Hoehe, double[] Stunden, double[] BedarfKg, int Gross, int Team, int Jahr, double Kraft = 5, double Pech = .1, double GutUnten = .75, double GutOben = .45);

/// <param name="GrossVoll">Tag, an dem das große Lager steht und alles darin liegt, was hinauf soll. Null, wenn es dazu nicht kommt.</param>
/// <param name="AllesVoll">Tag, an dem alle Lager voll sind.</param>
/// <param name="Gipfel">Tag des Gipfels, 200 wenn es nicht klappt.</param>
public readonly record struct Aufbauergebnis(int? GrossVoll, int? AllesVoll, int Gipfel);

/// <summary>
/// Spielt den Aufbau einer Lagerkette in Tagen durch (P98, P174, Vorlage lagerplan/p98.py): Eine Seilgruppe bereitet den Weg vor, Trupps pendeln, dazu Wetter, Pausen, Anpassung und die gemeinsamen Ruhetage großer Teams. Damit schätzt jeder Leiter, wie lange es dauert, mehr nicht.
/// </summary>
public sealed class Aufbauplaner
{
    private readonly double _wegTage, _wegSeil, _unterVier, _oben, _nichtUeber, _grundKg, _jeKraft, _pechKg, _luecke, _abHoechstens = 4600, _abMindestens = 2500, _anpassungBis = 7000;
    private readonly int _vorne, _pauseNach, _pauseOben, _vorGipfel, _grossAb, _gemeinsamAb, _laeufe; private readonly double[] _bisM, _mal; private readonly (int Ab, int Nach10, int Steil)[] _ruhe;
    /// <summary>Über dieser Höhe wird nur bei gutem Wetter getragen.</summary>
    public double ObenAb => _oben; public double NichtUeber => _nichtUeber; public int Vorne => _vorne; public int PauseNach => _pauseNach; public int PauseOben => _pauseOben;
    /// <summary>So trägt man am Berg oben wirklich: jeden zweiten Tag, und nach so vielen Lasten hintereinander geht es zum Ausruhen hinunter (1972). Der Planer rechnet weiter mit <see cref="PauseOben"/>.</summary>
    public int ObenHintereinander { get; } public int ObenDazwischen { get; }
    public double GutUnten { get; } public double GutOben { get; }

    /// <summary>So viele Tage heißt, es klappt nie.</summary>
    public const int Nie = 200;
    public Aufbauplaner(JsonElement expedition)
    {
        var a = expedition.GetProperty("aufbauen"); double Z(string n) => a.GetProperty(n).GetDouble(); static double[] L(JsonElement x) => x.EnumerateArray().Select(y => y.GetDouble()).ToArray();
        _wegTage = Z("weg_tage_je_stunde"); _wegSeil = Z("weg_tage_je_stunde_mit_seil"); FixseilSturz = Z("fixseil_sturz_mal"); Rutscht = Z("ausrutschen_mal"); RutschtVorsprung = Z("ausrutschen_vorsprung_hoechstens"); { var g = a.GetProperty("gipfeltag"); var d = L(g.GetProperty("dauert_mal")); Gipfeltag = (d[0], d[1], g.GetProperty("dazwischen_chance").GetDouble(), g.GetProperty("dazwischen_mal").GetDouble(), g.GetProperty("rast_hoechstens_stunden").GetDouble(), g.GetProperty("naechte_hoechstens").GetInt32(), g.GetProperty("tagesform").GetDouble()); } _unterVier = Z("unter_vier_mal"); _vorne = (int)Z("vorne_leute"); _oben = Z("oben_ab_m"); _pauseNach = (int)Z("pause_unten_nach_lasten"); _pauseOben = (int)Z("pause_oben_tage"); ObenHintereinander = (int)Z("oben_hintereinander"); ObenDazwischen = (int)Z("oben_dazwischen_tage"); _nichtUeber = Z("nicht_ueber_anpassung_m"); _vorGipfel = (int)Z("ruhetage_vor_gipfel"); _grossAb = (int)Z("gross_ab_leuten"); _gemeinsamAb = (int)Z("gemeinsam_ab_leuten");
        _laeufe = (int)Z("laeufe"); _luecke = Z("angepasst_je_woche"); GutUnten = Z("gut_unten"); GutOben = Z("gut_oben"); _ruhe = a.GetProperty("gemeinsam").EnumerateArray().Select(x => (x.GetProperty("ab").GetInt32(), x.GetProperty("nach_10_tagen").GetInt32(), x.GetProperty("vor_dem_steilen").GetInt32())).ToArray();
        a = a.GetProperty("traegt_kg"); _grundKg = Z("grund"); _jeKraft = Z("je_kraft"); _pechKg = Z("pech"); _bisM = L(a.GetProperty("bis_m")); _mal = L(a.GetProperty("mal"));
    }

    /// <summary>So viele Tage ruhen große Teams gemeinsam, nach zehn Arbeitstagen und bevor es in den steilen Teil geht. Ab 1980 ruht nur, wer müde ist.</summary>
    public (int Nach10, int VorDemSteilen) Gemeinsam(int jahr, int team) { if (team < _gemeinsamAb) return (0, 0); var r = _ruhe[0]; foreach (var x in _ruhe) if (jahr >= x.Ab) r = x; return (r.Nach10, r.Steil); }
    /// <summary>So viele Tage Arbeit ist der Weg zu einem Lager, wenn vier Leute vorne gehen.</summary>
    /// <summary>So viel von der Gefahr, selbst zu stürzen, bleibt an einem Fixseil.</summary>
    public double FixseilSturz { get; }
    /// <summary>Welcher Teil der Stürze beim Gehen am steilen Firnhang sich nicht mehr bremsen lässt.</summary>
    public double Rutscht { get; }
    public double RutschtVorsprung { get; }
    /// <summary>Wie lange der Gipfeltag wirklich dauert, und wie lange einer am Hang rastet, bevor er sitzen bleibt.</summary>
    public (double Von, double Bis, double Dazwischen, double DazwischenMal, double Rast, int Naechte, double Tagesform) Gipfeltag { get; }
    public double Wegtage(double stunden) => Math.Max(1, stunden * _wegTage);
    /// <summary>Wo geklettert wird, kommen Seile hinein, und das dauert. Über Gletscher und leichten Firn wird nur gespurt und markiert (EICHEN-C, ANNAHME: Seit EICHEN-B galt überall der kleine Wert, davor überall der große).</summary>
    public double Wegtage(Etappenblick b) => NurSpuren(b) ? 1 : Math.Max(1, b.Stunden * (b.Schwerste >= 3 ? _wegSeil : _wegTage));
    /// <summary>Über Gletscher und leichten Firn ohne Kletterstellen ist der Weg am selben Tag gespurt und markiert (EICHEN-C, ANNAHME).</summary>
    public static bool NurSpuren(Etappenblick b) => b.Hin is not null && b.Schwerste < 3;
    /// <summary>So viel kommt mit einem Gang oben an.</summary>
    public double Traegt(double kraft, double hoehe) { double m = _mal[^1]; for (int i = 0; i < _bisM.Length; i++) if (hoehe < _bisM[i]) { m = _mal[i]; break; } return (_grundKg + _jeKraft * kraft) * m * _pechKg; }

    /// <summary>Ein Durchlauf mit gewürfeltem Wetter.</summary>
    public Aufbauergebnis Lauf(Aufbaulage x, Zufall r)
    {
        int team = x.Team, k = x.Stunden.Length, a = x.Gross + 1, tag = 0; var (rw, rs) = Gemeinsam(x.Jahr, team); double[] h = x.Hoehe; var need = new double[k + 1]; for (int i = 0; i < k; i++) need[i + 1] = x.BedarfKg[i];
        var lag = new double[k + 1]; lag[0] = 1e9; var off = new double[k]; var br = x.Stunden.Select(Wegtage).ToArray(); var arb = new int[team]; var mued = new int[team]; for (int i = 0; i < team; i++) mued[i] = (int)r.RandRange(0, 2);
        double an = Math.Max(_abMindestens, Math.Min(h[0], _abHoechstens)), jeTag = 1 - Math.Pow(1 - _luecke, 1.0 / 7); int? voll = null; bool ruhte = false;
        var frei = new List<int>(); var offen = new List<int>(); var rest = new double[k]; var c = new double[k];
        static double Summe(double[] l, int ab) { double s = 0; for (int i = ab; i < l.Length; i++) s += l[i]; return s; }
        while (tag < Nie)
        {
            int s0 = k; for (int i = 0; i < k; i++) if (off[i] < br[i]) { s0 = i; break; }
            tag++; double u = r.Random(); bool tief = u < x.GutUnten, hoch = u < x.GutOben;
            if (rw > 0 && tag % (10 + rw) >= 10) { Array.Clear(mued); continue; }
            if (voll is not null && !ruhte && s0 >= a) { ruhte = true; tag += rs; Array.Clear(mued); }
            double sch = s0 == k ? h[k] : h[s0]; if (sch > an) an += (Math.Min(_anpassungBis, sch) - an) * jeTag;
            bool Ok(int i) => (h[i + 1] > _oben ? hoch : tief) && h[i + 1] - an < Math.Max(_nichtUeber, h[i + 1] - h[i] + 1);       // die nächste Etappe geht immer, wenn man an ihren Anfang angepasst ist
            frei.Clear(); for (int i = 0; i < team; i++) if (mued[i] <= 0) frei.Add(i); for (int i = 0; i < team; i++) mued[i] = Math.Max(0, mued[i] - 1);
            if (s0 < k && Ok(s0) && frei.Count >= 2) { int m = Math.Min(_vorne, frei.Count); off[s0] += m < _vorne ? _unterVier : 1; for (int i = 0; i < m; i++) mued[frei[i]] = 1; frei.RemoveRange(0, m); }
            offen.Clear(); double ges = 0; for (int i = 0; i < k; i++) if (off[i] >= br[i] && Ok(i)) { offen.Add(i); rest[i] = Math.Max(0, Summe(need, i + 1) - Summe(lag, i + 1)); c[i] = Traegt(x.Kraft, (h[i] + h[i + 1]) / 2); ges += rest[i] / c[i]; }
            if (ges > 0)
            {
                int f = frei.Count;
                for (int n = offen.Count - 1; n >= 0; n--)
                {
                    int i = offen[n], anz = Math.Min(frei.Count, Math.Min((int)Math.Ceiling(f * rest[i] / c[i] / ges), (int)Math.Ceiling(Math.Min(rest[i], lag[i]) / c[i])));
                    for (int q = 0; q < anz; q++)
                    {
                        int j = frei[^1]; frei.RemoveAt(frei.Count - 1);
                        if (r.Random() < x.Pech * .3) { mued[j] = 2; continue; }
                        arb[j]++; if (h[i + 1] >= _oben) mued[j] = _pauseOben; else if (arb[j] % _pauseNach == 0) mued[j] = 1;
                        double kg = Math.Min(c[i], Math.Min(rest[i], lag[i])); rest[i] -= kg; lag[i + 1] += kg; if (i > 0) lag[i] -= kg;
                    }
                }
            }
            if (voll is null && off[a - 1] >= br[a - 1] && Summe(lag, a) >= Summe(need, a) * .98) voll = tag;
            if (s0 == k)
            {
                bool alles = true; for (int i = 1; i <= k && alles; i++) alles = Summe(lag, i) >= Summe(need, i) * .98;
                if (alles) { int fertig = tag; tag += team >= _grossAb ? 0 : _vorGipfel; tag += k - a + 1; while (r.Random() > x.GutOben * .7) tag++; return new(voll, fertig, tag); }
            }
        }
        return new(voll, null, Nie);
    }

    /// <summary>So lange dauert es in der Mitte vieler Durchläufe, dazu die 10 und 90 von 100. Immer dieselben Würfel, damit zwei Pläne fair verglichen werden.</summary>
    public (double Mitte, double Von, double Bis) Tage(Aufbaulage x, int? laeufe = null)
    {
        int n = laeufe ?? _laeufe; var d = new int[n]; for (int i = 0; i < n; i++) d[i] = Lauf(x, new Zufall(i)).Gipfel; Array.Sort(d); return (d[n / 2], d[n / 10], d[9 * n / 10]);
    }
}
