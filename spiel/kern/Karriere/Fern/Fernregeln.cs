using System.Text.Json;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Karriere.Fern;

/// <summary>So viele Lernpunkte bei dieser Schwere, noch ohne Passung, Talent und Bremse (P56, P95). Die rechnet das Thema Leute, für alle Kletterer gleich.</summary>
/// <param name="Hoechstens">Darüber hinaus lernt man dabei nichts mehr, das gibt es nur bei der Höhe (P57).</param>
public sealed record Lernstoff(Faehigkeit Faehigkeit, double Punkte, double Schwere, int Hoechstens = 10);

/// <summary>Die Zahlen aus daten/fern.json.</summary>
public sealed class Fernregeln
{
    private readonly JsonElement _l; private readonly double _fels, _eis, _ausdauer, _kraft, _orientierung, _risiko, _nerven; private readonly (double Ab, double Schwere)[] _tag, _last; private readonly (double Ab, double Punkte, double Schwere, int Bis)[] _hoehe; private readonly (double Ab, double Punkte, double Schwere)[] _nacht;
    private readonly (double Punkte, double Schwere, int Bis) _ohneFlasche; private readonly (double P, double S) _biwak, _notlage, _gerettet, _klein, _gross, _durchNot; private readonly int _grossAb; private readonly double _flascheAb, _flascheMal, _flascheWeniger, _gescheitert;
    private Linien.Linienregeln? _linien; internal Linien.Linienregeln Linien(Datenbestand d) => _linien ??= new Linien.Linienregeln(d["linien"]);
    public int Versuche { get; } public int Ruhetage { get; } public double StundenJeTag { get; } public double RueckmarschMal { get; } public int TourenImKopf { get; } public int SeileTage { get; }
    private readonly (double Ab, double Hoehe)[] _flascheErst;
    /// <summary>Nehmen sie Flaschen mit? Seit 1978 geht es an den meisten Achttausendern auch ohne, aber nur für Leute, die die Höhe dafür haben (EICHEN-C).</summary>
    public bool MitFlaschen(double gipfel, int jahr, IEnumerable<Kletterer> kletterer)
    {
        if (jahr < 1978) return gipfel >= Flaschen; if (gipfel >= FlaschenSeit78) return true; double braucht = 0; foreach (var (ab, h) in _flascheErst) if (gipfel >= ab) braucht = h;
        return braucht > 0 && kletterer.Select(l => (double)l[Faehigkeit.Hoehe]).OrderDescending().Take(4).DefaultIfEmpty(5).Average() < braucht;
    }
    public double ExpeditionAb { get; } public int ExpeditionLeute { get; } public double OhnePlanBis { get; } public double HochtraegerJe { get; } public double Flaschen { get; } public double FlaschenSeit78 { get; } public double Reserve { get; }

    public Fernregeln(JsonElement d)
    {
        double Z(JsonElement e, string n) => e.GetProperty(n).GetDouble(); double[][] T(string n) => _l.GetProperty(n).EnumerateArray().Select(z => z.EnumerateArray().Select(x => x.GetDouble()).ToArray()).ToArray(); (double, double) Zwei(string n) { var e = _l.GetProperty(n); return (e[0].GetDouble(), e[1].GetDouble()); }
        _l = d.GetProperty("lernpunkte"); _fels = Z(_l, "fels_je_stunde"); _eis = Z(_l, "eis_je_stunde"); _ausdauer = Z(_l, "ausdauer_je_stunde"); _kraft = Z(_l, "kraft_je_stunde"); _orientierung = Z(_l, "orientierung_je_stunde"); _risiko = Z(_l, "risiko_je_stunde"); _nerven = Z(_l, "nerven_je_stunde");
        _tag = T("ausdauer_schwere").Select(z => (z[0], z[1])).ToArray(); _last = T("kraft_schwere").Select(z => (z[0], z[1])).ToArray(); _hoehe = T("hoehe_je_tag").Select(z => (z[0], z[1], z[2], (int)z[3])).ToArray(); _nacht = T("nacht").Select(z => (z[0], z[1], z[2])).ToArray(); var o = _l.GetProperty("hoehe_ohne_flasche"); _ohneFlasche = (o[0].GetDouble(), o[1].GetDouble(), o[2].GetInt32()); var mit = _l.GetProperty("hoehe_mit_flasche"); (_flascheAb, _flascheMal, _flascheWeniger, _gescheitert) = (Z(mit, "ab"), Z(mit, "mal"), Z(mit, "schwere_weniger"), Z(_l, "gescheitert_mal"));
        _biwak = Zwei("ungeplantes_biwak"); _notlage = Zwei("schwere_notlage"); _gerettet = Zwei("andere_gerettet"); _klein = Zwei("fuehrung_klein"); _gross = Zwei("fuehrung_gross"); _durchNot = Zwei("fuehrung_notlage"); _grossAb = _l.GetProperty("gross_ab_leuten").GetInt32();
        var w = d.GetProperty("warten"); Versuche = (int)Z(w, "versuche"); Ruhetage = (int)Z(w, "ruhetage"); StundenJeTag = Z(w, "stunden_je_tag"); RueckmarschMal = Z(d, "rueckmarsch_mal"); TourenImKopf = (int)Z(d.GetProperty("wissen"), "touren_je_kletterer"); SeileTage = (int)Z(d, "seile_tage");
        var x = d.GetProperty("expedition"); ExpeditionAb = Z(x, "ab_hoehe"); ExpeditionLeute = (int)Z(x, "ab_leuten"); OhnePlanBis = Z(x, "ohne_plan_bis"); HochtraegerJe = Z(x, "hochtraeger_je_kletterer"); Flaschen = Z(x, "flaschen_ab_hoehe"); FlaschenSeit78 = Z(x, "flaschen_ab_hoehe_seit_1978"); _flascheErst = x.GetProperty("ohne_flasche_koennen").EnumerateArray().Select(p => (p[0].GetDouble(), p[1].GetDouble())).ToArray(); Reserve = Z(d.GetProperty("routenwahl"), "reserve");
    }

    private static T Ab<T>(T[] l, Func<T, double> ab, double x) { var r = l[0]; foreach (var z in l) if (x >= ab(z)) r = z; return r; }
    private double SchwereDerLast(double kg) { for (int i = 1; i < _last.Length; i++) if (kg <= _last[i].Ab) { var (a, b) = (_last[i - 1], _last[i]); return a.Schwere + (b.Schwere - a.Schwere) * (kg - a.Ab) / (b.Ab - a.Ab); } return _last[^1].Schwere; }

    /// <summary>Zählt für einen Menschen zusammen, je Fähigkeit und Schwere auf einen halben Punkt genau. So bleibt es bei einer kurzen Liste.</summary>
    internal sealed class Zettel
    {
        private readonly SortedDictionary<(Faehigkeit F, int Halbe, int Bis), double> _p = new();
        public void Dazu(Faehigkeit f, double punkte, double schwere, int bis = 10) { if (punkte > 0) { var k = (f, (int)Math.Round(schwere * 2), bis); _p[k] = _p.GetValueOrDefault(k) + punkte; } }
        internal System.Text.Json.Nodes.JsonArray Speichern() => new(_p.Select(x => (System.Text.Json.Nodes.JsonNode?)new System.Text.Json.Nodes.JsonArray((int)x.Key.F, x.Key.Halbe, x.Key.Bis, x.Value)).ToArray());
        internal static Zettel Laden(System.Text.Json.Nodes.JsonArray l) { var z = new Zettel(); foreach (var x in l) { var a = x!.AsArray(); z._p[((Faehigkeit)a[0]!.GetValue<int>(), a[1]!.GetValue<int>(), a[2]!.GetValue<int>())] = a[3]!.GetValue<double>(); } return z; }
        public Lernstoff[] Fertig() => _p.Select(x => new Lernstoff(x.Key.F, Math.Round(x.Value, 2), x.Key.Halbe / 2.0, x.Key.Bis)).ToArray();
    }

    /// <summary>Ein Tag in der Höhe zählt mit seinem höchsten Punkt (P57). Mit Flasche gibt es ab 7.000 m die halben Punkte, über 8.000 m steht das schon so in der Tabelle.</summary>
    internal void Hoehentag(Zettel z, double hoch, bool flasche) { if (hoch < _hoehe[0].Ab) return; var h = Ab(_hoehe, x => x.Ab, hoch); if (hoch >= 8000 && !flasche) z.Dazu(Faehigkeit.Hoehe, _ohneFlasche.Punkte, _ohneFlasche.Schwere, _ohneFlasche.Bis); else if (hoch >= _flascheAb && hoch < 8000 && flasche) z.Dazu(Faehigkeit.Hoehe, h.Punkte * _flascheMal, h.Schwere - _flascheWeniger, h.Bis); else z.Dazu(Faehigkeit.Hoehe, h.Punkte, h.Schwere, h.Bis); }
    internal void Nacht(Zettel z, double hoch) { var n = Ab(_nacht, x => x.Ab, hoch); z.Dazu(Faehigkeit.Ueberleben, n.Punkte, n.Schwere); }
    internal void Leitertag(Zettel z, int leute) { var f = leute >= _grossAb ? _gross : _klein; z.Dazu(Faehigkeit.Fuehrung, f.P, f.S); }
    /// <param name="zaehlt">So viele Stunden zählen fürs Lernen, wenn sie einen Teil des Tages an einer Stelle gescheitert sind. Wie schwer der Tag war, sagt immer der ganze.</param>
    internal void Unterwegs(Zettel z, double stunden, double kg, double? zaehlt = null) { double mal = zaehlt ?? stunden; z.Dazu(Faehigkeit.Ausdauer, mal * _ausdauer, Ab(_tag, x => x.Ab, stunden - 1e-9).Schwere); if (kg > 0) z.Dazu(Faehigkeit.Kraft, mal * _kraft, SchwereDerLast(kg)); }
    /// <summary>Ungeplantes Biwak und schwere Notlage auf einer Expedition, beides nur einmal. Wer sie geführt hat, lernt dabei führen.</summary>
    internal void Biwak(Zettel z) => z.Dazu(Faehigkeit.Ueberleben, _biwak.P, _biwak.S);
    internal void Notlage(Zettel z, bool leiter) { z.Dazu(Faehigkeit.Ueberleben, _notlage.P, _notlage.S); if (leiter) DurchNot(z); }
    internal void DurchNot(Zettel z) => z.Dazu(Faehigkeit.Fuehrung, _durchNot.P, _durchNot.S);
    internal void Klettern(Zettel z, double stunden, int wert, bool eis) { z.Dazu(eis ? Faehigkeit.Eis : Faehigkeit.Fels, stunden * (eis ? _eis : _fels), wert); }
    internal void Gefahr(Zettel z, double stunden, int wert, bool amSeil) { if (wert >= 3) z.Dazu(Faehigkeit.Risiko, stunden * _risiko, wert); if (amSeil || wert >= 4) z.Dazu(Faehigkeit.Nerven, stunden * _nerven, wert); }

    /// <summary>
    /// Was jeder auf einer Tour gelernt hat, genau aus dem, was wirklich geschehen ist. Zählt für die ferne Tour und für die des Spielers gleich, denn beide führen denselben Verlauf (P95).
    /// </summary>
    /// <param name="geplanteNaechte">So viele Nächte draußen waren geplant. Erst danach ist ein Biwak ungeplant.</param>
    /// <param name="kenntWeg">Wer den Weg schon kannte, muss ihn nicht finden.</param>
    public IReadOnlyDictionary<int, Lernstoff[]> Gelernt(Tourverlauf v, Gelaende g, IReadOnlyList<Mitglied> leute, int leiter, Func<int, bool>? kenntWeg = null, int geplanteNaechte = 0)
    {
        var aus = new Dictionary<int, Lernstoff[]>(); var lebt = leute.Where(l => l.Lebt).ToArray(); bool notlage = v.Vorfaelle.Any(x => x.Art is Vorfallart.SehrSchwer or Vorfallart.Gerettet or Vorfallart.Vermisst);
        foreach (var l in lebt)
        {
            var z = new Zettel(); int nr = l.Nummer; var jeTag = new SortedDictionary<DateOnly, (double Stunden, double Zaehlt, double Hoch, bool Flasche)>(); double kg = l.Geher.LastKg;
            foreach (var s in v.Stuecke)
            {
                if (Array.IndexOf(s.Leute, nr) < 0) continue; double st = s.Geschafft ? s.Stunden : s.Stunden * _gescheitert;     // wer an einer Stelle scheitert, bekommt für die Zeit dort rund ein Viertel
                var t = jeTag.GetValueOrDefault(s.Tag); jeTag[s.Tag] = (t.Stunden + s.Stunden, t.Zaehlt + st, s.Geschafft ? Math.Max(t.Hoch, s.HoechsterPunkt) : t.Hoch, t.Flasche || Array.IndexOf(s.MitFlasche, nr) >= 0);
                bool seil = s.Art != Fortbewegung.Gehen; int eis = 0, fels = 0; foreach (int f in s.Felder) { eis = Math.Max(eis, g.Eis[f]); fels = Math.Max(fels, g.Fels[f]); }
                if (s.Art is Fortbewegung.Frei or Fortbewegung.MitHaken || seil && s.Art == Fortbewegung.AmFixseil) Klettern(z, st, s.Wert, eis > fels); else if (eis > 0 && !seil) Klettern(z, st, Math.Max(eis, 1), true);
                Gefahr(z, st, s.Wert, seil); if (!seil && kenntWeg?.Invoke(nr) != true) z.Dazu(Faehigkeit.Orientierung, st * _orientierung, s.Wert);
            }
            foreach (var (_, t) in jeTag) { Unterwegs(z, t.Stunden, kg, t.Zaehlt); Hoehentag(z, t.Hoch, t.Flasche); }
            int nacht = 0; foreach (var r in v.Rasten) if (Array.IndexOf(r.Leute, nr) >= 0 && r.Bis > r.Von) { Nacht(z, g.Z[r.Feld]); if (r.Biwak && ++nacht > geplanteNaechte) z.Dazu(Faehigkeit.Ueberleben, _biwak.P, _biwak.S); }
            if (notlage) z.Dazu(Faehigkeit.Ueberleben, _notlage.P, _notlage.S);
            if (nr == leiter && leute.Count > 1) { for (int i = 0; i < jeTag.Count; i++) Leitertag(z, leute.Count); if (notlage) z.Dazu(Faehigkeit.Fuehrung, _durchNot.P, _durchNot.S); }
            if (v.Geholfen.Contains(nr)) z.Dazu(Faehigkeit.Ueberleben, _gerettet.P, _gerettet.S);      // einem anderen Team aus der Not geholfen (P116)
            aus[nr] = z.Fertig();
        }
        return aus;
    }
}
