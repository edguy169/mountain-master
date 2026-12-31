using System.Runtime.CompilerServices;
using System.Text.Json;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Karriere.Leute;

/// <summary>Alle Zahlen für das Thema Leute, einmal aus daten/ gelesen (leute.json und was dazugehört). Danach wird nur noch nachgeschlagen.</summary>
public sealed partial class Leuteregeln
{
    private static readonly ConditionalWeakTable<Datenbestand, Leuteregeln> Fertige = new();
    /// <summary>Dieselben Daten geben immer dieselben Regeln, auch für mehrere Welten.</summary>
    public static Leuteregeln Von(Karriereregeln r, Anlage a) { lock (Fertige) { if (!Fertige.TryGetValue(r.Daten, out var x)) Fertige.Add(r.Daten, x = new Leuteregeln(r, a)); return x; } }

    public JsonElement D { get; }
    public Orte Orte { get; }
    public IReadOnlyList<string> Laender { get; }

    // Wer am Anfang da ist
    public double LeuteImKonzept { get; }
    private readonly double[] _start;
    private readonly double[][] _punkte;
    private readonly int[] _punktzahlen;
    private readonly (int Von, int Bis)[] _gruppen;
    private readonly double[] _alterStart, _alterNeu;
    private readonly double _altDazu;
    private readonly Tabelle _frauen;
    public string OhneAlteVerteilung { get; }

    // Nachwuchs
    public int NeueVon { get; }
    public int NeueBis { get; }
    public IReadOnlyList<(string[] Laender, int Zahl)> Fest { get; }
    public IReadOnlyList<string[]> ImWechsel { get; }

    // Wen man kennt
    public double Umkreis { get; } public int KoennenAbstand { get; } public int AlterAbstand { get; } public double Je100Km { get; } public double Mindestens { get; }
    public double PartnerNormal { get; } public double PartnerEinzelgaenger { get; } public int BekannteHoechstens { get; } public double[] Herkunft { get; }
    public (double V, double S) Partner { get; } public (double V, double S) Truppe { get; } public (double V, double S) Bekannte { get; }
    private readonly (byte A, byte B)[] _passt, _gegen;
    private readonly HashSet<string> _ost, _ostOrte; private readonly int _ostBis, _chinaBis;
    public byte Gesellig { get; } public byte Verschlossen { get; } public byte Unabhaengig { get; }

    private readonly Anlage _a;

    private Leuteregeln(Karriereregeln r, Anlage a)
    {
        _a = a;
        var d = D = r.Daten["leute"];
        static double Z(JsonElement e, string n) => e.GetProperty(n).GetDouble();
        static double[] Zahlen(JsonElement e) => e.EnumerateArray().Select(x => x.GetDouble()).ToArray();
        static string[] Worte(JsonElement e) => e.EnumerateArray().Select(x => x.GetString()!).ToArray();
        byte Nr(string code) => a.Eigenschaften.Finde(code)!.Nr;
        (byte, byte)[] Paare(JsonElement e) => e.EnumerateArray().Select(x => (Nr(x[0].GetString()!), Nr(x[1].GetString()!))).ToArray();

        Orte = new Orte(r, a, Z(d, "fahrweg_mal"));
        Laender = a.Laender;
        var s = d.GetProperty("start");
        LeuteImKonzept = Z(s, "leute_im_konzept");
        OhneAlteVerteilung = s.GetProperty("nicht_in_der_alten_verteilung")[0].GetString()!;
        _start = Laender.Select(l => l == OhneAlteVerteilung ? 0 : a.LandAnteil(l, Startregeln.ErstesJahr)).ToArray();
        double summe = _start.Sum(), alt = Z(s, "alte_verteilung");
        var grund = _start.ToArray();
        for (int i = 0; i < _start.Length; i++) _start[i] *= alt / summe;
        foreach (var g in s.GetProperty("dazu").EnumerateArray())
        {
            var l = Worte(g[0]).Select(x => Stelle(x)).ToArray();
            double w = l.Sum(i => grund[i]);
            foreach (int i in l) _start[i] += g[1].GetDouble() * (l.Length == 1 ? 1 : grund[i] / w);
        }

        var al = d.GetProperty("alter");
        _gruppen = al.GetProperty("gruppen").EnumerateArray().Select(x => (x[0].GetInt32(), x[1].GetInt32())).ToArray();
        (_alterStart, _alterNeu, _altDazu) = (Zahlen(al.GetProperty("start")), Zahlen(al.GetProperty("nachwuchs")), Z(al, "ueber_27_im_schnitt_dazu"));
        var p = d.GetProperty("punkte").EnumerateObject().Where(x => x.Name != "_").ToArray();
        _punktzahlen = p.Select(x => int.Parse(x.Name, System.Globalization.CultureInfo.InvariantCulture)).ToArray();
        _punkte = p.Select(x => Zahlen(x.Value)).ToArray();
        _frauen = new Tabelle(d.GetProperty("frauen_anteil"));

        var n = d.GetProperty("nachwuchs");
        (NeueVon, NeueBis) = (n.GetProperty("von").GetInt32(), n.GetProperty("bis").GetInt32());
        Fest = n.GetProperty("fest").EnumerateArray().Select(x => (Worte(x[0]), x[1].GetInt32())).ToArray();
        ImWechsel = n.GetProperty("im_wechsel").EnumerateArray().Select(Worte).ToArray();

        var b = r.Daten["bekannte_zum_start"];
        var pa = b.GetProperty("passung");
        (Umkreis, KoennenAbstand, AlterAbstand, Je100Km, Mindestens) = (Z(b, "umkreis_km"), (int)Z(b, "koennen_abstand_hoechstens"), (int)Z(b, "alter_abstand_hoechstens"), Z(pa, "je_100_km"), Z(pa, "mindestens"));
        (PartnerNormal, PartnerEinzelgaenger) = (Z(b.GetProperty("partner_anteil"), "normal"), Z(b.GetProperty("partner_anteil"), "Unabhängig oder Verschlossen"));
        BekannteHoechstens = (int)Z(b, "bekannte_hoechstens");
        Herkunft = b.GetProperty("bekannte_herkunft").EnumerateObject().Select(x => x.Value.GetDouble()).ToArray();
        (double, double) W(string x) { var e = b.GetProperty("werte").GetProperty(x); return (e[0].GetDouble(), e[1].GetDouble()); }
        (Partner, Truppe, Bekannte) = (W("Partner"), W("Truppe"), W("Bekannte"));
        var paare = d.GetProperty("passende_paare");
        (_passt, _gegen) = (Paare(paare.GetProperty("passt")), Paare(paare.GetProperty("gegensatz")));
        (Gesellig, Verschlossen, Unabhaengig) = (Nr("SOCIABLE"), Nr("RESERVED"), Nr("INDEPENDENT"));
        var o = d.GetProperty("bloecke");
        (_ost, _ostOrte) = (Worte(o.GetProperty("ost")).ToHashSet(StringComparer.Ordinal), Worte(o.GetProperty("ost_orte")).ToHashSet(StringComparer.Ordinal));
        (_ostBis, _chinaBis) = (o.GetProperty("ost_bis").GetInt32(), o.GetProperty("china_bis").GetInt32());

        LiesLernen(r);
    }

    private int Stelle(string land) { for (int i = 0; i < Laender.Count; i++) if (Laender[i] == land) return i; throw new InvalidDataException("Land " + land); }

    // ---- Woher und wie alt -------------------------------------------------------------------------------------------------------

    /// <summary>Das Land eines Gewürfelten am 1. Januar 1963: 450 nach den alten Anteilen, dazu 170 aus Ländern, die zu klein waren (P152).</summary>
    public string LandAmAnfang(Zufall r) => r.Choices(Laender, _start)[0];

    /// <summary>Das Land eines Neuen in diesem Jahr (P82), ohne die zwölf fest verteilten.</summary>
    public string LandDanach(Zufall r, int jahr)
    {
        var g = new double[Laender.Count];
        for (int i = 0; i < g.Length; i++) g[i] = Laender[i] == OhneAlteVerteilung || !Startregeln.Aufnahme(Laender[i], jahr) ? 0 : _a.LandAnteil(Laender[i], jahr);
        return r.Choices(Laender, g)[0];
    }

    /// <summary>Eines aus dieser Gruppe von Ländern, nach ihren Anteilen in diesem Jahr.</summary>
    public string EinesVon(Zufall r, string[] laender, int jahr) => laender.Length == 1 ? laender[0] : r.Choices(laender, laender.Select(l => _a.LandAnteil(l, jahr)).ToArray())[0];

    public double Frauenanteil(int jahr) => _frauen[jahr];

    /// <summary>Altersgruppe und Alter. Am Anfang ist über die Hälfte 27 oder älter, Neue sind höchstens 26.</summary>
    public (int Gruppe, int Alter) Alter(Zufall r, bool nachwuchs, bool staatskader)
    {
        int g = r.Choices(new[] { 0, 1, 2, 3 }, nachwuchs ? _alterNeu : _alterStart)[0];
        if (staatskader && g == 0) g = 1;       // der Kader nimmt erst mit 20
        var (von, bis) = _gruppen[g];
        return (g, g < 3 ? (int)r.RandInt(von, bis) : (int)Math.Min(bis, von - Zufall.Ln(1 - r.Random()) * _altDazu));
    }

    /// <summary>So viele Punkte hat jemand ab 24. Jünger gilt dieselbe Tabelle wie beim neuen Kletterer.</summary>
    public int Punkte(Zufall r, int gruppe) => r.Choices(_punktzahlen, _punkte.Select(z => z[gruppe]).ToArray())[0];

    // ---- Wer zu wem passt (P94, P204) ----------------------------------------------------------------------------------------------

    /// <summary>1 je passendem Paar von Eigenschaften und für denselben Schwerpunkt, -2 je Gegensatz, dazu ein Abzug für die Entfernung.</summary>
    public double Passung(Kletterer a, Kletterer b, double km) => Paarpunkte(a, b, 1, -2) + (a.Schwerpunkt == b.Schwerpunkt ? 1 : 0) + Je100Km * km / 100;

    public double Paarpunkte(Kletterer a, Kletterer b, double passt, double gegensatz)
    {
        double s = 0;
        foreach (var (x, y) in _passt) if (a.Eigenschaften.Contains(x) && b.Eigenschaften.Contains(y)) s += passt;
        foreach (var (x, y) in _gegen) if (a.Eigenschaften.Contains(x) && b.Eigenschaften.Contains(y) || a.Eigenschaften.Contains(y) && b.Eigenschaften.Contains(x)) s += gegensatz;
        return s;
    }
    public bool HatGegensatz(Kletterer a, Kletterer b) => Paarpunkte(a, b, 0, 1) > 0;
    public bool HatPassendes(Kletterer a, Kletterer b) => Paarpunkte(a, b, 1, 0) > 0;
    /// <summary>Mit diesen Eigenschaften kann ein passendes Paar entstehen, die andere Seite jeweils dazu.</summary>
    public IEnumerable<byte> PasstZu(byte x) => _passt.Where(p => p.A == x).Select(p => p.B).Concat(_passt.Where(p => p.B == x && p.A != p.B).Select(p => p.A));

    /// <summary>Der Ostblock bleibt bis 1989 unter sich, China kennt nur eigene Leute (P83).</summary>
    public int Block(string land, string ort, int jahr) => jahr <= _chinaBis && land == "CHINESE" ? 2 : jahr <= _ostBis && (_ost.Contains(land) || _ostOrte.Contains(ort)) ? 1 : 0;
    public bool IstOst(string land) => _ost.Contains(land);
    public bool OrtImOsten(string ort) => _ostOrte.Contains(ort);
}

/// <summary>Alle Wohnorte mit Lage und Land, und wie weit es von einem zum anderen ist (P73, P81, P82).</summary>
public sealed class Orte
{
    private readonly Dictionary<string, int> _nr = new(StringComparer.Ordinal);
    private readonly List<(string Ort, double B, double L)> _orte = new();
    private readonly Dictionary<string, HashSet<string>> _laender = new(StringComparer.Ordinal);
    private readonly float[,] _km;
    private readonly string[][] _nah;
    public IReadOnlyList<string> Alle { get; }

    internal Orte(Karriereregeln r, Anlage a, double wegMal)
    {
        var d = r.Daten["orte"];
        void Dazu(string name, JsonElement lage) { if (_nr.TryAdd(name, _orte.Count)) _orte.Add((name, lage[0].GetDouble(), lage[1].GetDouble())); }
        foreach (var o in d.GetProperty("bergregionen").EnumerateArray()) Dazu(o.GetProperty("gegend").GetString()!, o.GetProperty("lage"));
        var code = a.Laender.ToDictionary(l => r.LandDeutsch(l), l => l, StringComparer.Ordinal);
        code["Kirgisistan"] = "KYRGYZ";
        foreach (var o in d.GetProperty("wohnorte").EnumerateArray())
        {
            string name = o.GetProperty("name").GetString()!;
            Dazu(name, o.GetProperty("lage"));
            if (code.TryGetValue(o.GetProperty("land").GetString()!, out var l)) Land(name).Add(l);
        }
        foreach (string l in a.Laender) foreach (string o in a.Namen.Orte(l)) Land(o).Add(l);
        HashSet<string> Land(string o) { if (!_laender.TryGetValue(o, out var x)) _laender[o] = x = new(StringComparer.Ordinal); return x; }
        int n = _orte.Count;
        _km = new float[n, n];
        for (int i = 0; i < n; i++) for (int j = 0; j < i; j++) _km[i, j] = _km[j, i] = (float)(Luftlinie(_orte[i].B, _orte[i].L, _orte[j].B, _orte[j].L) * wegMal);
        Alle = _orte.Select(o => o.Ort).ToArray();
        double umkreis = r.Daten["bekannte_zum_start"].GetProperty("umkreis_km").GetDouble();
        _nah = Enumerable.Range(0, n).Select(i => Enumerable.Range(0, n).Where(j => _km[i, j] <= umkreis).Select(j => _orte[j].Ort).ToArray()).ToArray();
    }

    public static double Luftlinie(double b1, double l1, double b2, double l2)
    {
        const double g = Math.PI / 180;
        double h = Math.Pow(Math.Sin((b2 - b1) * g / 2), 2) + Math.Cos(b1 * g) * Math.Cos(b2 * g) * Math.Pow(Math.Sin((l2 - l1) * g / 2), 2);
        return 12742 * Math.Asin(Math.Min(1, Math.Sqrt(h)));
    }

    public bool Gibt(string ort) => _nr.ContainsKey(ort);
    /// <summary>Fahrweg in km, grob ein Viertel länger als die Luftlinie.</summary>
    public double Km(string a, string b) => _nr.TryGetValue(a, out int i) && _nr.TryGetValue(b, out int j) ? _km[i, j] : 20000;
    /// <summary>Alle Orte bis 250 km, der Ort selbst zählt mit.</summary>
    public IReadOnlyList<string> Nahe(string ort) => _nr.TryGetValue(ort, out int i) ? _nah[i] : Array.Empty<string>();
    public (double Breite, double Laenge)? Lage(string ort) => _nr.TryGetValue(ort, out int i) ? (_orte[i].B, _orte[i].L) : null;
    /// <summary>Liegt der Ort in diesem Land? Manche Bergregion gehört zu mehreren.</summary>
    public bool In(string ort, string land) => _laender.TryGetValue(ort, out var l) && l.Contains(land);
    public IReadOnlyCollection<string> LaenderVon(string ort) => _laender.TryGetValue(ort, out var l) ? l : Array.Empty<string>();
}
