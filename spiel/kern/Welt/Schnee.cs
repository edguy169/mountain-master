using System.Text.Json;

namespace MountainMaster.Kern.Welt;

/// <summary>Wie tief man einsinkt.</summary>
public enum Schneestufe : byte { Keiner, Knoecheltief, Knietief, Huefttief, Brusttief }

/// <summary>Lawinenstufe eines Hangs (P101). Das Spiel zeigt sie nie.</summary>
public enum Lawinenstufe : byte { Ruhig, Maessig, Gross, SehrGross }

/// <summary>Steilheit einer Schneeklasse. Unter 30 Grad geht nie eine Lawine los, über 50 rutscht der Schnee ständig ab (P101).</summary>
public enum Hangneigung : byte { Flach, Mittel, Steil }

/// <summary>Die Schneeklasse eines Feldes: Höhenstufe, eine von acht Himmelsrichtungen (0 Nord, 2 Ost, 8 ohne) und Steilheit.</summary>
public readonly record struct Schneeklasse(int Hoehenstufe, int Richtung, Hangneigung Neigung);

/// <summary>Lockerer Schnee in cm: was in flachen und mittleren Feldern liegt, was in steilen, und was für die Lawinenstufe zählt.</summary>
public readonly record struct Schneewerte(double Liegt, double LiegtSteil, double Neuschnee);

/// <summary>
/// Der Schnee einer Gegend (S1.5, P26, P58, P101). Kein Feld speichert Schnee. Gerechnet wird je Höhenstufe, Himmelsrichtung und Steilheit, und erst, wenn jemand danach fragt.
/// Er ergibt sich aus dem Wetter, also aus Welt und Datum, und wird nie gespeichert. Lockerer Schnee setzt sich in anderthalb Tagen zur Hälfte. Deshalb reicht ein Rückblick von
/// sechs Wochen, in jedem Jahr gleich viel. Der Rückblick beginnt immer an festen Tagen, damit dieselbe Frage immer genau dieselbe Zahl gibt, egal was vorher gefragt wurde.
/// </summary>
public sealed class Schnee
{
    public const int OhneRichtung = 8, Richtungen = 9;
    private const int StundenJeSchritt = 8;

    public Gelaende Gelaende { get; }
    /// <summary>Wie viele Schritte von acht Stunden bisher gerechnet wurden. Für die Probe, dass ein spätes Jahr nicht mehr kostet.</summary>
    public long Gerechnet { get; private set; }

    private readonly Wetter _wetter;
    private readonly string _zone;
    private readonly double _stufeM, _mittelAb, _steilAb, _halbwert, _kaelte, _halbwertKalt, _tauen, _regen, _steilBleibt, _wandert;
    private readonly Windstufe _windAb;
    private readonly double[] _tiefeAb, _lawineAb, _weichAb, _windInSpur;
    private readonly double _hartNach;
    private readonly double _halbwertSonne, _sonneAb, _ersterAb; private readonly int _ersterTage;
    /// <summary>So viel öfter geht ein Hang am ersten sonnigen Tag nach Schneefall ab, solange die Sonne ihn weich macht (LAWINEN L3).</summary>
    public double ErsterSonnentagMal { get; }
    private readonly bool _sued;
    private readonly int _bruchVon, _bruchBis, _block, _vorlauf;
    public double SpurAhnen { get; }
    public double SpurWeg { get; }
    public int SpurTage { get; }
    // Je Richtung: wie viel vom Neuschnee bei Wind ankommt, welcher Anteil an einem Windtag geht und wie sich das Verwehte verteilt
    private readonly double[] _windfaktor = new double[Richtungen], _geht = new double[Richtungen], _kommt = new double[Richtungen];

    private readonly Dictionary<int, Hoehe> _stufen = new();
    private readonly Dictionary<uint, (int Stufe, int Richtung)> _haenge;
    private readonly Dictionary<uint, int> _abgegangen = new();     // Hang -> Minute seit Weltbeginn
    private readonly object _schloss = new();

    /// <param name="hauptwind">Woher der Wind kommt, ohne Angabe wie im Massiv. Nur für Proben, ebenso die Halbkugel.</param>
    public Schnee(Gelaende g, Wetter wetter, string zone, JsonElement daten, double? hauptwind = null, bool? sued = null)
    {
        _sued = sued ?? g.Suedhalbkugel;
        Gelaende = g; _wetter = wetter; _zone = zone;
        static double[] Werte(JsonElement e) => e.EnumerateObject().Select(p => p.Value.GetDouble()).ToArray();
        static double[] Liste(JsonElement e) => e.EnumerateArray().Select(x => x.GetDouble()).ToArray();
        var k = daten.GetProperty("klassen");
        _stufeM = k.GetProperty("hoehenstufe_m").GetDouble(); _mittelAb = k.GetProperty("steil_mittel_ab_grad").GetDouble(); _steilAb = k.GetProperty("steil_ab_grad").GetDouble();
        var s = daten.GetProperty("setzen");
        _halbwert = s.GetProperty("halbwert_tage").GetDouble(); _kaelte = s.GetProperty("kaelte_unter_grad").GetDouble(); _halbwertKalt = s.GetProperty("kaelte_halbwert_tage").GetDouble();
        _halbwertSonne = s.GetProperty("sonne_halbwert_tage").GetDouble(); _sonneAb = s.GetProperty("sonne_ab_grad").GetDouble(); var es = daten.GetProperty("erster_sonnentag"); (_ersterAb, ErsterSonnentagMal, _ersterTage) = (es.GetProperty("ab_cm").GetDouble(), es.GetProperty("mal").GetDouble(), es.GetProperty("rueckblick_tage").GetInt32());
        _tauen = daten.GetProperty("tauen_cm_am_tag").GetProperty("ueber_null").GetDouble(); _regen = daten.GetProperty("tauen_cm_am_tag").GetProperty("regen").GetDouble();
        _steilBleibt = daten.GetProperty("liegen_bleibt_in_steilen_feldern").GetDouble();
        var w = daten.GetProperty("wind");
        _windAb = (Windstufe)w.GetProperty("ab_windstufe").GetInt32(); _wandert = w.GetProperty("wandert_je_windtag").GetDouble();
        double lee = w.GetProperty("zur_abgewandten_seite_mal").GetDouble(), luv = w.GetProperty("zur_windseite_mal").GetDouble();
        _tiefeAb = Werte(daten.GetProperty("tiefe_ab_cm")); _lawineAb = Werte(daten.GetProperty("lawinenstufe_ab_cm"));
        _altFestTage = daten.GetProperty("alt_fest_tage").GetInt32();
        _hartNach = daten.GetProperty("weich").GetProperty("hart_nach_stunden_frost").GetDouble();
        var ab = Liste(daten.GetProperty("weich").GetProperty("ab_uhr"));
        // Auf der Südhalbkugel scheint die Sonne von Norden, also Nord und Süd vertauscht
        _weichAb = Enumerable.Range(0, Richtungen).Select(d => ab[_sued && d < OhneRichtung ? (12 - d) % 8 : d]).ToArray();
        var sp = daten.GetProperty("spur");
        _windInSpur = Liste(sp.GetProperty("wind_cm_am_tag")); SpurAhnen = sp.GetProperty("zu_ahnen_ab_cm").GetDouble(); SpurWeg = sp.GetProperty("weg_ab_cm").GetDouble(); SpurTage = sp.GetProperty("weg_nach_tagen").GetInt32();
        _bruchVon = daten.GetProperty("bruechiger_fels").GetProperty("von_monat").GetInt32(); _bruchBis = daten.GetProperty("bruechiger_fels").GetProperty("bis_vor_monat").GetInt32();
        _block = daten.GetProperty("rueckblick").GetProperty("block_tage").GetInt32(); _vorlauf = daten.GetProperty("rueckblick").GetProperty("vorlauf_tage").GetInt32();

        // Genau in Windrichtung und genau dagegen gelten die Zahlen des Konzepts, quer zum Wind ändert sich nichts, dazwischen gleitet es
        double summe = 0;
        for (int d = 0; d < Richtungen; d++)
        {
            double c = d == OhneRichtung ? 0 : Math.Cos((d * 45 - ((hauptwind ?? g.HauptwindGrad) + 180)) * Math.PI / 180);     // 1 abgewandt, -1 Windseite
            _windfaktor[d] = c > 0 ? 1 + (lee - 1) * c : 1 + (1 - luv) * c;
            _geht[d] = d == OhneRichtung ? 0 : _wandert * (1 - c) / 2;
            summe += _kommt[d] = d == OhneRichtung ? 0 : Math.Max(0, c);
        }
        for (int d = 0; d < Richtungen; d++) _kommt[d] /= summe;
        _haenge = Haenge(g);
    }

    // ---- Klassen ------------------------------------------------------------------------------------------------------------------------

    public Schneeklasse Klasse(int feld) => new(Hoehenstufe(Gelaende.Z[feld]), Richtung8(Gelaende.Richtung[feld]), Gelaende.Steil[feld] >= _steilAb ? Hangneigung.Steil : Gelaende.Steil[feld] >= _mittelAb ? Hangneigung.Mittel : Hangneigung.Flach);
    public int Hoehenstufe(double z) => (int)Math.Floor(z / _stufeM);
    /// <summary>Die Höhe, deren Wetter für eine Höhenstufe gilt: ihre Mitte.</summary>
    public double Mitte(int stufe) => (stufe + .5) * _stufeM;
    private readonly int _altFestTage; private readonly System.Collections.Concurrent.ConcurrentDictionary<(int, DateOnly), bool> _altFest = new();
    /// <summary>Alter Schnee ohne Neuschnee ist fest, wenn er in den letzten Tagen mittags getaut und nachts wieder gefroren hat. Darum gehen im Sommer der Alpen kaum Schneebretter ab, im Winter und hoch im Himalaya schon (EICHEN-Q).</summary>
    public bool AltFest(int stufe, DateOnly tag) => _altFestTage > 0 && _altFest.GetOrAdd((stufe, tag), k => { for (int i = 0; i < _altFestTage && _wetter.Hat(k.Item2.AddDays(-i)); i++) if (_wetter.Um(_zone, Mitte(k.Item1), k.Item2.AddDays(-i), 12).Grad > 0) return true; return false; });
    private static int Richtung8(byte schritte) => schritte == 255 ? OhneRichtung : (int)Math.Round(schritte * 2 / 45.0, MidpointRounding.AwayFromZero) % 8;

    // Ein Lawinenhang geht als Ganzes ab, deshalb hat er eine Höhe und eine Richtung: das Mittel seiner Felder nach Fläche
    private Dictionary<uint, (int, int)> Haenge(Gelaende g)
    {
        var sinus = new double[180]; var kosinus = new double[180];
        for (int i = 0; i < 180; i++) (sinus[i], kosinus[i]) = Math.SinCos(i * Math.PI / 90);
        var m = new Dictionary<uint, (double F, double Z, double O, double N)>();
        for (int f = 0; f < g.N; f++)
        {
            uint h = g.LawinenHang[f];
            if (h == 0) continue;
            var (fl, z, o, n) = m.GetValueOrDefault(h);
            double a = g.Flaeche[f]; int r = g.Richtung[f];
            m[h] = r == 255 ? (fl + a, z + a * g.Z[f], o, n) : (fl + a, z + a * g.Z[f], o + a * sinus[r], n + a * kosinus[r]);
        }
        return m.ToDictionary(p => p.Key, p =>
        {
            double grad = Math.Atan2(p.Value.O, p.Value.N) * 180 / Math.PI;
            return (Hoehenstufe(p.Value.Z / p.Value.F), (int)Math.Round((grad + 360) / 45, MidpointRounding.AwayFromZero) % 8);
        });
    }

    // ---- Fragen -------------------------------------------------------------------------------------------------------------------------

    /// <summary>Der Schnee zu einer Stunde. Gerechnet wird darin nur, wonach man fragt, jede Höhenstufe höchstens einmal.</summary>
    /// <param name="jetzt">Minute, zu der gefragt wird. Ein Hang, der seit der angegebenen Stunde bis dahin abging, ist schon leer. Ohne Angabe die Stunde selbst.</param>
    internal Schneelage Lage(DateOnly tag, double stunde, int jetzt) => new(this, tag, Wetter.TagNr(tag), stunde, jetzt);
    public Schneelage Lage(DateOnly tag, double stunde)
    {
        if (stunde is < 0 or > 24) throw new ArgumentOutOfRangeException(nameof(stunde));
        return new Schneelage(this, tag, Wetter.TagNr(tag), stunde, Minute(tag, stunde));
    }

    public Schneestufe Stufe(double cm) => (Schneestufe)Ab(_tiefeAb, cm);
    public Lawinenstufe LawinenstufeBei(double neuschnee)
    {
        // Mäßig ist 10 bis 30, sehr groß erst über 60
        int s = Ab(_lawineAb, neuschnee);
        return (Lawinenstufe)(s == 3 && neuschnee == _lawineAb[2] ? 2 : s);
    }
    private static int Ab(double[] grenzen, double cm) { int s = 0; while (s < grenzen.Length && cm >= grenzen[s]) s++; return s; }

    /// <summary>Ist der Fels dort gerade eine Stufe brüchiger, weil es seit dem Frühling an einem Tag gefroren und getaut hat? Bis zum Herbst bleibt es so.</summary>
    public bool FelsBruechiger(int feld, DateOnly tag)
    {
        int monat = _sued ? (tag.Month + 5) % 12 + 1 : tag.Month;
        if (monat < _bruchVon || monat >= _bruchBis) return false;
        var beginn = new DateOnly(tag.Year, tag.Month, 1).AddMonths(_bruchVon - monat);
        lock (_schloss)
        {
            var st = Hole(Hoehenstufe(Gelaende.Z[feld]));
            int von = Wetter.TagNr(beginn), bis = Wetter.TagNr(tag);
            if (!st.Bruch.TryGetValue(von, out var b)) b = (von, false);
            while (!b.Gefunden && b.Bis <= bis)
            {
                if (An(st, b.Bis * 3).Grad < 0 && An(st, b.Bis * 3 + 1).Grad > 0) b.Gefunden = true; else b.Bis++;
            }
            st.Bruch[von] = b;
            return b.Gefunden && b.Bis <= bis;
        }
    }

    /// <summary>Hier ist eine Lawine abgegangen: Der Hang ist leer und ruhig, bis neuer Schnee kommt (P101). Das ist das Einzige am Schnee, was gespeichert wird.</summary>
    public void Abgegangen(uint hang, DateOnly tag, double stunde)
    {
        if (!_haenge.ContainsKey(hang)) throw new ArgumentException("Diesen Hang gibt es nicht", nameof(hang));
        lock (_schloss) { int m = Math.Max(_abgegangen.GetValueOrDefault(hang, int.MinValue), Minute(tag, stunde)); _abgegangen[hang] = m; _neuester = Math.Max(_neuester, m); Aenderung++; }
    }
    private int _neuester = int.MinValue;
    /// <summary>Zählt jede Lawine mit, auch wenn derselbe Hang noch einmal abgeht. Wer sich Schnee merkt, sieht daran, dass er neu rechnen muss.</summary>
    public int Aenderung { get; private set; }
    /// <summary>Die Minute der letzten Lawine nach <paramref name="von"/> und bis <paramref name="bis"/>, sonst <paramref name="von"/>.</summary>
    internal int LetzterAbgang(int von, int bis)
    {
        if (_neuester <= von) return von;
        int r = von; lock (_schloss) foreach (int m in _abgegangen.Values) if (m > r && m <= bis) r = m;
        return r;
    }
    internal IReadOnlyDictionary<uint, int> AbgegangeneHaenge => _abgegangen;
    internal void SetzeAbgegangen(uint hang, int minute) { _abgegangen[hang] = _haenge.ContainsKey(hang) ? minute : throw new InvalidDataException("Lawine an einem Hang, den es nicht gibt"); _neuester = Math.Max(_neuester, minute); Aenderung++; }
    /// <summary>Kein Hang ist abgegangen, wie in einer frischen Welt.</summary>
    internal void VergissAbgegangene() { lock (_schloss) { if (_abgegangen.Count == 0) return; _abgegangen.Clear(); Aenderung++; } }
    /// <summary>Nach dem Rückblick macht es keinen Unterschied mehr, ob ein Hang einmal leer war.</summary>
    internal void VergissAlte(int minute)
    {
        foreach (uint h in _abgegangen.Where(p => minute - p.Value > _vorlauf * 1440).Select(p => p.Key).ToArray()) _abgegangen.Remove(h);
    }
    internal static int Minute(DateOnly tag, double stunde) => Wetter.TagNr(tag) * 1440 + (int)Math.Round(stunde * 60);

    internal bool HangVon(int feld, out uint hang, out int stufe, out int richtung)
    {
        hang = Gelaende.LawinenHang[feld];
        (stufe, richtung) = hang == 0 ? default : _haenge[hang];
        return hang != 0;
    }

    // ---- Rechnen --------------------------------------------------------------------------------------------------------------------------

    /// <summary>Was von einer Höhenstufe im Speicher bleibt: Wetter und Schnee der Blöcke, nach denen zuletzt gefragt wurde.</summary>
    private sealed class Hoehe(int nr)
    {
        public readonly int Nr = nr;
        public readonly Dictionary<int, Wetterschritt?[]> Wetter = new();
        public readonly Dictionary<int, List<double[]>> Tage = new();         // Block -> Schnee um Mitternacht am Beginn jedes Tages
        public readonly Dictionary<int, (int Bis, bool Gefunden)> Bruch = new();
        public readonly Dictionary<int, bool> ErsterSonnentag = new();
    }

    private int _fassung;
    private Hoehe Hole(int nr) { if (_fassung != _wetter.Fassung) { _fassung = _wetter.Fassung; _stufen.Clear(); } return Gemerkt(nr); }
    private Hoehe Gemerkt(int nr) => _stufen.TryGetValue(nr, out var s) ? s : _stufen[nr] = new Hoehe(nr);

    private static int Teile(int a, int b) => a >= 0 ? a / b : -((-a + b - 1) / b);
    private static void Begrenze<T>(Dictionary<int, T> d, int nahe, int hoechstens)
    {
        while (d.Count > hoechstens) d.Remove(d.Keys.MaxBy(k => Math.Abs(k - nahe)));
    }

    /// <summary>Das Wetter eines Schritts (drei je Tag seit Weltbeginn). Vor dem ersten Tag der Welt gilt das Wetter vom selben Datum ein Jahr später.</summary>
    private Wetterschritt An(Hoehe st, int schritt)
    {
        int b = Teile(schritt, _block * 3), i = schritt - b * _block * 3;
        if (!st.Wetter.TryGetValue(b, out var l)) { st.Wetter[b] = l = new Wetterschritt?[_block * 3]; Begrenze(st.Wetter, b, 6); }
        if (l[i] is Wetterschritt w) return w;
        int tag = Teile(schritt, 3), s = schritt - tag * 3;
        while (tag < 0) tag += 365;
        Gerechnet++;
        w = _wetter.Schritt(_zone, Mitte(st.Nr), Wetter.Weltbeginn.AddDays(tag), s);
        l[i] = w;
        return w;
    }

    /// <summary>Schnee am Beginn eines Tages, drei Werte je Richtung.</summary>
    private double[] Tagesbeginn(Hoehe st, int tag)
    {
        int b = Teile(tag, _block), i = tag - b * _block;
        if (!st.Tage.TryGetValue(b, out var l))
        {
            var x = new double[3 * Richtungen];
            for (int d = b * _block - _vorlauf; d < b * _block; d++) Weiter(st, x, d, 24);
            st.Tage[b] = l = new List<double[]> { x };
            Begrenze(st.Tage, b, 3);
        }
        while (l.Count <= i)
        {
            var x = (double[])l[^1].Clone();
            Weiter(st, x, b * _block + l.Count - 1, 24);
            l.Add(x);
        }
        return l[i];
    }

    // ---- Sonne (LAWINEN L3) ----------------------------------------------------------------------------------------------------------------

    /// <summary>Liegt ein Hang mit dieser Richtung am Tag in der Sonne? Es sind die, die vor 16 Uhr weich werden.</summary>
    private bool Sonnenhang(int richtung) => _weichAb[richtung] < 16;
    /// <summary>Scheint an diesem Tag die Sonne und ist es warm genug, dass sie auf den Schnee wirkt? Es zählt das Wetter von 8 bis 16 Uhr. In der Polarnacht nie.</summary>
    private bool Sonnig(Hoehe st, int tag)
    {
        var w = An(st, tag * 3 + 1); if (w.Grad <= _sonneAb || w.Nebel || w.Bewoelkt || w.SchneeCm > 0 || w.RegenMm > 0) return false;
        while (tag < 0) tag += 365; return _wetter.Hell(_zone, Wetter.Weltbeginn.AddDays(tag)) is not null;
    }
    /// <summary>Der erste sonnige Tag, nachdem genug gefallen ist. Am Tag danach hat sich der Schnee schon gesetzt.</summary>
    private bool ErsterSonnentag(Hoehe st, int tag)
    {
        if (st.ErsterSonnentag.TryGetValue(tag, out bool ja)) return ja; if (st.ErsterSonnentag.Count > 400) st.ErsterSonnentag.Clear();
        if (Sonnig(st, tag)) { double neu = An(st, tag * 3).SchneeCm; for (int d = tag - 1; d >= tag - _ersterTage && neu < _ersterAb; d--) { neu += An(st, d * 3 + 2).SchneeCm; if (Sonnig(st, d)) break; neu += An(st, d * 3).SchneeCm + An(st, d * 3 + 1).SchneeCm; } ja = neu >= _ersterAb; }
        return st.ErsterSonnentag[tag] = ja;
    }
    /// <summary>Wievielmal so oft Hänge dieser Höhe und Richtung jetzt abgehen, weil die Sonne zum ersten Mal auf den neuen Schnee scheint, sonst 1.</summary>
    public double SonneMal(int hoehenstufe, int richtung, int tag, double stunde)
    {
        if (!Sonnenhang(richtung) || stunde < _weichAb[richtung]) return 1;
        lock (_schloss) if (!ErsterSonnentag(Hole(hoehenstufe), tag)) return 1;
        int t = tag; while (t < 0) t += 365; return _wetter.Hell(_zone, Wetter.Weltbeginn.AddDays(t)) is var (_, dunkel) && stunde < dunkel ? ErsterSonnentagMal : 1;
    }

    /// <summary>Von wann bis wann die Sonne an diesem Tag einen Hang dieser Höhe und Richtung weich macht, null wenn sie nicht scheint oder er im Schatten liegt.</summary>
    internal (double Von, double Bis)? SonneAuf(int hoehenstufe, int richtung, int tag)
    {
        if (!Sonnenhang(richtung)) return null; lock (_schloss) if (!Sonnig(Hole(hoehenstufe), tag)) return null;
        int t = tag; while (t < 0) t += 365; return _wetter.Hell(_zone, Wetter.Weltbeginn.AddDays(t)) is var (_, dunkel) && dunkel > _weichAb[richtung] ? (_weichAb[richtung], dunkel) : null;
    }
    /// <summary>Neuschnee in den 24 Stunden bis zum Ende dieses Schritts von acht Stunden.</summary>
    internal double Neu24(int hoehenstufe, int tag, int schritt) { lock (_schloss) { var st = Hole(hoehenstufe); int n = tag * 3 + schritt; return An(st, n).SchneeCm + An(st, n - 1).SchneeCm + An(st, n - 2).SchneeCm; } }

    /// <summary>Rechnet den Schnee einer Höhenstufe vom Beginn des Tages bis zu dieser Stunde weiter.</summary>
    /// <param name="leer">Ein abgegangener Hang mit eigener Rechnung: Richtung, Stunde des Abgangs an diesem Tag (vorher 0) und seine drei Werte.</param>
    private void Weiter(Hoehe st, double[] x, int tag, double bis, (int Richtung, double Ab, double[] Werte)? leer = null)
    {
        double weg = 0; bool verweht = false, sonnig = Sonnig(st, tag);
        for (int s = 0; s < 3 && bis > s * StundenJeSchritt; s++)
        {
            var w = An(st, tag * 3 + s);
            double q = Math.Min(1, bis / StundenJeSchritt - s);
            bool wind = w.Wind >= _windAb;
            // Was an diesem Tag noch abtaut: drei Zentimeter, wenn es mittags über null ist, bei Regen sechs
            double soll = w.RegenMm > 0 ? _regen : s == 1 && w.Grad > 0 ? _tauen : 0, taut = Math.Max(0, soll - weg);
            double setzt = Math.Pow(.5, q * StundenJeSchritt / 24 / _halbwert), setztKalt = w.Grad < _kaelte ? Math.Pow(.5, q * StundenJeSchritt / 24 / _halbwertKalt) : -1, setztSonne = sonnig ? Math.Pow(.5, q * StundenJeSchritt / 24 / _halbwertSonne) : setzt;
            for (int d = 0; d < Richtungen; d++) Setzt(x, 3 * d, d);
            double kommtLiegt = 0, kommtNeu = 0;
            bool treibt = wind && !verweht;
            if (treibt)
            {
                for (int d = 0; d < Richtungen; d++) { kommtLiegt += x[3 * d] * _geht[d] * q; kommtNeu += x[3 * d + 2] * _geht[d] * q; }
                for (int d = 0; d < Richtungen; d++) Treibt(x, 3 * d, d);
            }
            for (int d = 0; d < Richtungen; d++) TautUndSchneit(x, 3 * d, d, q, q);
            if (leer is var (r, ab, y) && (s + q) * StundenJeSchritt > ab)
            {
                if (ab > s * StundenJeSchritt) TautUndSchneit(y, 0, r, 0, s + q - ab / StundenJeSchritt);     // in diesem Schritt ist er abgegangen, nur der Schnee danach zählt
                else
                {
                    Setzt(y, 0, r);
                    if (treibt) Treibt(y, 0, r);
                    TautUndSchneit(y, 0, r, q, q);
                }
            }
            weg += taut; verweht |= wind;

            void Setzt(double[] v, int i, int d) { double mal = sonnig && Sonnenhang(d) ? setztSonne : setzt; v[i] *= mal; v[i + 1] *= mal; v[i + 2] *= setztKalt >= 0 ? setztKalt : mal; }
            void Treibt(double[] v, int i, int d)
            {
                double bleibt = 1 - _geht[d] * q;
                v[i] = v[i] * bleibt + kommtLiegt * _kommt[d];
                v[i + 1] = v[i + 1] * bleibt + kommtLiegt * _kommt[d] * _steilBleibt;
                v[i + 2] = v[i + 2] * bleibt + kommtNeu * _kommt[d];
            }
            void TautUndSchneit(double[] v, int i, int d, double anteilTaut, double anteilSchnee)
            {
                double ab = taut * anteilTaut, neu = w.SchneeCm * anteilSchnee * (wind ? _windfaktor[d] : 1);
                v[i] = Math.Max(0, v[i] - ab) + neu;
                v[i + 1] = Math.Max(0, v[i + 1] - ab) + neu * _steilBleibt;
                v[i + 2] = Math.Max(0, v[i + 2] - ab) + neu;
            }
        }
    }

    /// <summary>Schnee in allen Richtungen einer Höhenstufe, je Richtung drei Werte wie in <see cref="Schneewerte"/>. Der Tag zählt ab Weltbeginn.</summary>
    public double[] Werte(int hoehenstufe, int tag, double stunde)
    {
        lock (_schloss)
        {
            var st = Hole(hoehenstufe);
            var x = (double[])Tagesbeginn(st, tag).Clone();
            Weiter(st, x, tag, stunde);
            return x;
        }
    }

    /// <summary>Schnee an einem Hang, der abgegangen ist, null wenn das hier keine Rolle (mehr) spielt.</summary>
    /// <param name="jetzt">Geht der Hang erst nach der Stunde ab, aber bis zu dieser Minute, ist er leer.</param>
    internal Schneewerte? NachAbgang(uint hang, int tag, double stunde, int jetzt)
    {
        lock (_schloss)
        {
            if (!_abgegangen.TryGetValue(hang, out int m)) return null;
            if (m > tag * 1440 + stunde * 60 && m <= jetzt) return new Schneewerte(0, 0, 0);
            if (m > tag * 1440 + stunde * 60 || tag * 1440 + stunde * 60 - m > _vorlauf * 1440) return null;
            var (nr, r) = _haenge[hang];
            var st = Hole(nr);
            var y = new double[3];
            int d0 = Teile(m, 1440);
            for (int d = d0; d <= tag; d++) Weiter(st, (double[])Tagesbeginn(st, d).Clone(), d, d == tag ? stunde : 24, (r, d == d0 ? (m - d0 * 1440) / 60.0 : 0, y));
            return new Schneewerte(y[0], y[1], y[2]);
        }
    }

    /// <summary>
    /// Ist der Schnee weich? Osthänge ab 9 Uhr, Südhänge ab 12, Westhänge ab 15, aber nur, wenn es dann über null Grad hat. Hart wird er nach zwei Stunden Frost.
    /// Friert es in der Nacht nicht, ist er also schon am Morgen weich.
    /// Nach einer bewölkten Nacht friert es schlecht, dann ist er das auch (FIX-15 B, Fund 8).
    /// </summary>
    public bool Weich(int hoehenstufe, int richtung, int tag, double stunde)
    {
        lock (_schloss)
        {
            var st = Hole(hoehenstufe);
            int jetzt = tag * 3 + (stunde < 8 ? 0 : stunde < 16 ? 1 : 2);
            for (int n = jetzt; n > jetzt - 9; n--)
            {
                double seit = n == jetzt ? stunde - (n - tag * 3) * StundenJeSchritt : StundenJeSchritt, grad = An(st, n).Grad;
                if (grad < 0) { if (seit >= _hartNach && !FriertSchlecht(st, n, jetzt)) return false; }
                else if (n - Teile(n, 3) * 3 == 1 && grad > 0 && seit >= _weichAb[richtung] - StundenJeSchritt) return true;
            }
            return false;
        }
    }

    /// <summary>Gehört der Schritt zu einer bewölkten Nacht? Dazu zählen die Nacht selbst und, wenn sie schon begonnen hat, der Abend davor.</summary>
    private bool FriertSchlecht(Hoehe st, int n, int jetzt)
    {
        int lage = n - Teile(n, 3) * 3; if (lage == 1 || lage == 2 && n + 1 > jetzt) return false;
        var w = An(st, lage == 0 ? n : n + 1); return w.Bewoelkt || w.Nebel || w.SchneeCm > 0 || w.RegenMm > 0;
    }

    /// <summary>Wie viel Schnee seit einem Zeitpunkt in eine Spur gefallen oder geweht ist. Ist sie ohnehin weg, hört es auf zu zählen.</summary>
    /// <param name="hoechstens">Ab so viel hört es auf zu zählen. Ohne Angabe, sobald eine Spur weg ist.</param>
    public double InDieSpur(Schneeklasse k, int vonMinute, int bisMinute, double? hoechstens = null)
    {
        const int lang = StundenJeSchritt * 60;
        double neu = 0;
        lock (_schloss)
        {
            var st = Hole(k.Hoehenstufe);
            for (int n = Teile(vonMinute, lang); n * lang < bisMinute && neu <= (hoechstens ?? SpurWeg); n++)
            {
                var w = An(st, n);
                double q = (Math.Min(bisMinute, (n + 1) * lang) - Math.Max(vonMinute, n * lang)) / (double)lang;
                double schnee = w.SchneeCm * (w.Wind >= _windAb ? _windfaktor[k.Richtung] : 1) * (k.Neigung == Hangneigung.Steil ? _steilBleibt : 1);
                neu += q * Math.Max(schnee, _windInSpur[(int)w.Wind] * StundenJeSchritt / 24);
            }
        }
        return neu;
    }
}

/// <summary>Der Schnee zu einer Stunde. Je Feld nur nachgeschlagen, eine Höhenstufe wird beim ersten Feld darin gerechnet.</summary>
public sealed class Schneelage
{
    private readonly Schnee _s;
    private readonly Dictionary<int, double[]> _werte = new();
    private readonly Dictionary<(int, int), bool> _weich = new();
    private readonly Dictionary<(int, int), double> _sonne = new();
    private readonly Dictionary<uint, Schneewerte?> _leer = new();
    private int _letzte = int.MinValue;
    private double[] _letzteWerte = Array.Empty<double>();

    public DateOnly Tag { get; }
    public double Stunde { get; }
    private readonly int _tag, _jetzt;

    internal Schneelage(Schnee s, DateOnly tag, int nr, double stunde, int jetzt) { _s = s; Tag = tag; _tag = nr; Stunde = stunde; _jetzt = jetzt; }

    private double[] Werte(int stufe)
    {
        if (stufe == _letzte) return _letzteWerte;
        if (!_werte.TryGetValue(stufe, out var w)) _werte[stufe] = w = _s.Werte(stufe, _tag, Stunde);
        _letzte = stufe;
        return _letzteWerte = w;
    }

    private Schneewerte? Leer(uint hang)
    {
        if (hang == 0 || _s.AbgegangeneHaenge.Count == 0) return null;
        if (!_leer.TryGetValue(hang, out var l)) _leer[hang] = l = _s.NachAbgang(hang, _tag, Stunde, _jetzt);
        return l;
    }

    /// <summary>Ist dieser Lawinenhang abgegangen, so dass dort nur liegt, was seither fiel?</summary>
    public bool Abgegangen(uint hang) => Leer(hang) is not null;

    /// <summary>Lockerer Schnee dieser Klasse in cm.</summary>
    public double Cm(Schneeklasse k) => Werte(k.Hoehenstufe)[3 * k.Richtung + (k.Neigung == Hangneigung.Steil ? 1 : 0)];

    /// <summary>Lockerer Schnee auf dem Feld in cm, also wie tief man ohne Spur einsinkt.</summary>
    public double Cm(int feld)
    {
        var k = _s.Klasse(feld);
        return Leer(_s.Gelaende.LawinenHang[feld]) is Schneewerte l ? k.Neigung == Hangneigung.Steil ? l.LiegtSteil : l.Liegt : Cm(k);
    }
    public Schneestufe Stufe(int feld) => _s.Stufe(Cm(feld));

    /// <summary>Neuschnee der letzten Tage in cm, so wie er für Lawinen zählt (P101). Ein Hang hat überall denselben Wert.</summary>
    public double Neuschnee(int feld)
    {
        if (!_s.HangVon(feld, out uint hang, out int stufe, out int richtung)) { var k = _s.Klasse(feld); return Neuschnee(k.Hoehenstufe, k.Richtung); }
        return Leer(hang) is Schneewerte l ? l.Neuschnee : Neuschnee(stufe, richtung);
    }
    public double Neuschnee(int hoehenstufe, int richtung) => Werte(hoehenstufe)[3 * richtung + 2];

    /// <summary>Stufe des Hangs, zu dem das Feld gehört. Wo kein Lawinenhang ist, geht nichts ab.</summary>
    public Lawinenstufe Lawinenstufe(int feld) => _s.Gelaende.LawinenHang[feld] == 0 ? Welt.Lawinenstufe.Ruhig : _s.LawinenstufeBei(Neuschnee(feld));

    /// <summary>Wievielmal so oft Hänge dieser Richtung abgehen, weil zum ersten Mal die Sonne auf den neuen Schnee scheint.</summary>
    public double SonneMal(int hoehenstufe, int richtung) { if (!_sonne.TryGetValue((hoehenstufe, richtung), out double m)) _sonne[(hoehenstufe, richtung)] = m = _s.SonneMal(hoehenstufe, richtung, _tag, Stunde); return m; }
    /// <summary>Dasselbe für den Hang, zu dem das Feld gehört.</summary>
    public double SonneMal(int feld) => _s.HangVon(feld, out _, out int stufe, out int richtung) ? SonneMal(stufe, richtung) : 1;

    public bool Weich(int feld) { var k = _s.Klasse(feld); return Weich(k.Hoehenstufe, k.Richtung); }
    public bool Weich(int hoehenstufe, int richtung)
    {
        if (!_weich.TryGetValue((hoehenstufe, richtung), out bool w)) _weich[(hoehenstufe, richtung)] = w = _s.Weich(hoehenstufe, richtung, _tag, Stunde);
        return w;
    }
}
