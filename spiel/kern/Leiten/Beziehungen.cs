using System.Text.Json;
using System.Text.Json.Nodes;
using MountainMaster.Kern.Entscheiden;

namespace MountainMaster.Kern.Leiten;

/// <summary>Woran man auf einer Tour zusammenwächst oder sich zerstreitet (P94). Jeder Anlass zählt je Tour einmal.</summary>
public enum Tourlage : byte { Sturmtage, WeiterOderUmkehren, Gipfelteam, ArbeitUndLasten, EssenKnapp, VerletztOderTot }

/// <summary>Um wie viel sich Vertrauen und Sympathie ändern und wer danach anders denkt (P94, P130). Die Zahlen stehen in daten/beziehungen.json.</summary>
public sealed class Beziehungsregeln
{
    /// <summary>Wer seine Meinung ändert.</summary>
    public enum Denkt : byte { Wer, Zu, Beide }
    private sealed record Anlass(double Vertrauen, double Sympathie, Denkt Wer);
    private readonly Dictionary<Folgeart, Anlass> _folgen = new();
    private readonly (Wesen A, Wesen B)[][] _passt; private readonly (Wesen A, Wesen B, double Streit)[][] _gegensatz;
    private readonly double[] _passtChance, _sonstChance; private readonly double _nochEinmal, _streitlustig, _halb, _gelassen, _stolz, _ueber;
    public double Grundwert { get; } public double DabeiMal { get; } public double GehoertMal { get; } public double UnschuldigAb { get; } public double NachTodBleibt { get; }

    private readonly double _vertraut, _misstraut, _treu;
    /// <summary>Ab dieser Sympathie entschuldigt sich auch ein Stolzer (P297).</summary>
    public const double EngerFreundAb = 68;

    /// <param name="wesen">Was einzelne Eigenschaften zusätzlich bewirken (P297, daten/eigenschaften_wirkung.json).</param>
    public Beziehungsregeln(JsonElement d, JsonElement wesen)
    {
        _vertraut = wesen.GetProperty("vertrauensvoll").GetProperty("vertrauen_fremder_start").GetDouble(); _misstraut = wesen.GetProperty("misstrauisch").GetProperty("vertrauen_fremder_start").GetDouble(); _treu = wesen.GetProperty("treu").GetProperty("wort_gebrochen_gegen_ihn_mal").GetDouble();
        static double Z(JsonElement o, string n) => o.GetProperty(n).GetDouble(); static double[] L(JsonElement o) => o.EnumerateArray().Select(x => x.GetDouble()).ToArray();
        static (Wesen, Wesen) Paar(string s) { var t = s.Split('+'); var a = Wesenszuege.NachName(t[0]); var b = Wesenszuege.NachName(t[1]); if (a == Wesen.Keines || b == Wesen.Keines) throw new InvalidDataException("Eigenschaft in " + s); return (a, b); }
        Grundwert = Z(d, "grundwert"); _ueber = Z(d, "vertrauen_hoechstens_ueber_sympathie"); DabeiMal = Z(d, "dabei_mal"); GehoertMal = Z(d, "gehoert_mal"); UnschuldigAb = Z(d, "glaubt_unschuldig_ab_vertrauen");
        foreach (var p in d.GetProperty("anlaesse").EnumerateObject()) { var w = L(p.Value.GetProperty("werte")); _folgen[Enum.Parse<Folgeart>(p.Name)] = new(w[0], w[1], Enum.Parse<Denkt>(p.Value.GetProperty("denkt").GetString()!, true)); }
        foreach (var f in Enum.GetValues<Folgeart>()) if (!_folgen.ContainsKey(f)) throw new InvalidDataException("Anlass " + f);
        var e = d.GetProperty("sympathie_erholt_sich"); _halb = Z(e, "halbiert_in_tagen"); _gelassen = Z(e, "gelassen_mal"); _stolz = Z(e, "stolz_streitlustig_mal"); NachTodBleibt = Z(e, "nach_tod_bleibt");
        var s = d.GetProperty("schwere_tage"); _passtChance = L(s.GetProperty("passt")); _sonstChance = L(s.GetProperty("weder_noch")); _nochEinmal = Z(s, "noch_einmal_mal"); _streitlustig = Z(s, "streitlustig_mal"); var g = s.GetProperty("gegensatz"); var an = s.GetProperty("anlass");
        var lagen = Enum.GetNames<Tourlage>(); _passt = lagen.Select(n => an.GetProperty(n).GetProperty("passt").EnumerateArray().Select(x => Paar(x.GetString()!)).ToArray()).ToArray();
        _gegensatz = lagen.Select(n => an.GetProperty(n).GetProperty("gegensatz").EnumerateArray().Select(x => { var (a, b) = Paar(x.GetString()!); return (a, b, g.GetProperty(x.GetString()!).GetDouble()); }).ToArray()).ToArray();
    }

    public (double Vertrauen, double Sympathie, Denkt Wer) Werte(Folgeart art) { var a = _folgen[art]; return (a.Vertrauen, a.Sympathie, a.Wer); }
    /// <summary>So viel vertraut er einem, den er noch nicht kennt.</summary>
    public double Fremden(Wesen wer) => wer.Hat(Wesen.Vertrauensvoll) ? _vertraut : wer.Hat(Wesen.Misstrauisch) ? _misstraut : Grundwert;
    /// <summary>Einem Treuen sein Wort zu brechen zählt doppelt.</summary>
    public double Mal(Folgeart art, Wesen wer) => art is Folgeart.AbspracheGebrochen or Folgeart.AbspracheGebrochenGutGegangen && wer.Hat(Wesen.Treu) ? _treu : 1;
    /// <summary>Entschuldigt er sich bei jemandem, den er so sehr mag? Stolze tun das nur bei engen Freunden, Bescheidene immer.</summary>
    public static bool EntschuldigtSich(Wesen wer, double sympathie) => wer.Hat(Wesen.Bescheiden) || !wer.Hat(Wesen.Stolz) || sympathie >= EngerFreundAb;
    /// <summary>Wen man nicht mag, dem vertraut man auch nicht weit.</summary>
    public double Gedeckelt(double vertrauen, double sympathie) => Math.Clamp(Math.Min(vertrauen, sympathie + _ueber), 0, 100);
    /// <summary>Wie oft diese beiden bei diesem Anlass zusammenwachsen oder sich zerstreiten.</summary>
    public (double Zusammen, double Streit) Chance(Tourlage lage, Wesen a, Wesen b)
    {
        double streit = 0; foreach (var (x, y, s) in _gegensatz[(int)lage]) if (a.Hat(x) && b.Hat(y) || a.Hat(y) && b.Hat(x)) streit = Math.Max(streit, s); if (streit > 0) return (0, streit);
        foreach (var (x, y) in _passt[(int)lage]) if (a.Hat(x) && b.Hat(y) || a.Hat(y) && b.Hat(x)) return (_passtChance[0], _passtChance[1]); return (_sonstChance[0], _sonstChance[1]);
    }
    /// <summary>Streitlustige streiten schlimmer, und beim zweiten Mal auf derselben Tour zählt es doppelt.</summary>
    public double StreitMal(Wesen a, Wesen b, int schon) => (a.Hat(Wesen.Streitlustig) || b.Hat(Wesen.Streitlustig) ? _streitlustig : 1) * (schon > 0 ? _nochEinmal : 1);
    /// <summary>Ärger vergeht: Welcher Teil des Abstands zu 50 nach so vielen Tagen noch da ist.</summary>
    public double Bleibt(Wesen wer, double tage) => Math.Pow(.5, tage * (wer.Hat(Wesen.Gelassen) ? _gelassen : wer.Hat(Wesen.Stolz | Wesen.Streitlustig) ? _stolz : 1) / _halb);
}

/// <summary>
/// Wer wem wie sehr vertraut und wen mag, jede Richtung für sich, 0 bis 100 (P130). Gespeichert wird nur, was sich seit dem Kennenlernen geändert hat. Vorher steht alles bei 50, nur Vertrauensvolle beginnen bei 60 und Misstrauische bei 40 Vertrauen (P297).
/// </summary>
public sealed class Beziehungen
{
    private readonly record struct Stand(double Vertrauen, double Sympathie, double FuerImmer);
    private readonly Dictionary<(int Wer, int Zu), Stand> _s = new();
    public Beziehungsregeln R { get; }
    public Beziehungen(Beziehungsregeln regeln) { R = regeln; }

    /// <summary>Wie jemand ist, den hier noch keiner vorgestellt hat.</summary>
    public Func<int, Wesen>? WesenVon { get; set; }
    private readonly Dictionary<int, Wesen> _wesen = new();
    private Wesen W(int nr) { if (_wesen.TryGetValue(nr, out var w)) return w; return WesenVon is null ? Wesen.Keines : _wesen[nr] = WesenVon(nr); }

    private Stand S(int wer, int zu) => _s.TryGetValue((wer, zu), out var s) ? s : new(R.Fremden(W(wer)), R.Grundwert, 0);
    public bool Kennt(int wer, int zu) => _s.ContainsKey((wer, zu));
    public double Vertrauen(int wer, int zu) => S(wer, zu).Vertrauen;
    public double Sympathie(int wer, int zu) => S(wer, zu).Sympathie;
    public void Setze(int wer, int zu, double vertrauen, double sympathie) { if (wer != zu) _s[(wer, zu)] = S(wer, zu) with { Vertrauen = R.Gedeckelt(vertrauen, sympathie), Sympathie = Math.Clamp(sympathie, 0, 100) }; }
    /// <summary>Ändert, was wer von zu hält.</summary>
    /// <param name="bleibt">So viel des Verlusts an Sympathie vergeht nie mehr, weil jemand gestorben ist.</param>
    public void Aendere(int wer, int zu, double vertrauen, double sympathie, double bleibt = 0)
    {
        if (wer == zu) return; var s = S(wer, zu); double neu = Math.Clamp(s.Sympathie + sympathie, 0, 100); _s[(wer, zu)] = new(R.Gedeckelt(s.Vertrauen + vertrauen, neu), neu, s.FuerImmer + Math.Max(0, s.Sympathie - neu) * bleibt);
    }
    /// <summary>Nur diese Leute gibt es noch.</summary>
    internal void Behalte(IReadOnlyCollection<int> wer) { foreach (var k in _s.Keys.Where(k => !wer.Contains(k.Wer) || !wer.Contains(k.Zu)).ToArray()) _s.Remove(k); foreach (int n in _wesen.Keys.Where(n => !wer.Contains(n)).ToArray()) _wesen.Remove(n); }
    /// <summary>Trägt einen Anlass ein, so wie es in der Tabelle steht.</summary>
    /// <param name="mal">Wer nur dabei war, reagiert schwächer, wer es nur hört, noch schwächer.</param>
    public void Trage(in Beziehungsfolge f, double mal = 1)
    {
        var (v, s, wer) = R.Werte(f.Art); double bleibt = f.Art == Folgeart.SchlechtGefuehrtTot ? R.NachTodBleibt : 0;
        var art = f.Art; void Denkt(int a, int b) { double m = mal * R.Mal(art, W(a)); Aendere(a, b, v * m, s * m, bleibt); }
        if (wer != Beziehungsregeln.Denkt.Zu) Denkt(f.Wer, f.Zu); if (wer != Beziehungsregeln.Denkt.Wer) Denkt(f.Zu, f.Wer);
    }
    /// <summary>Tage vergehen. Sympathie unter 50 steigt langsam wieder, Vertrauen muss man sich verdienen.</summary>
    public void Vergeht(double tage, Func<int, Wesen> wesen)
    {
        foreach (var (k, s) in _s.ToArray()) { double ziel = R.Grundwert - s.FuerImmer; if (s.Sympathie < ziel) _s[k] = s with { Sympathie = ziel - (ziel - s.Sympathie) * R.Bleibt(wesen(k.Wer), tage) }; }
    }

    /// <summary>
    /// Ab jetzt lesen diese Leute ihr Vertrauen hier. Was sie bisher über einander dachten, kommt mit, wenn hier noch nichts steht.
    /// </summary>
    public void Verbinde(IReadOnlyList<Mitglied> leute)
    {
        foreach (var a in leute) _wesen[a.Nummer] = a.Wesen;
        foreach (var a in leute)
        {
            if (a.Vertraut is not null || a.Mag is not null) foreach (var b in leute) if (a != b && !Kennt(a.Nummer, b.Nummer) && (a.Vertraut?.Invoke(b.Nummer) ?? Vertrauen(a.Nummer, b.Nummer), a.Mag?.Invoke(b.Nummer) ?? 50) is var (v, m) && (v != R.Grundwert || m != R.Grundwert) && (v != Vertrauen(a.Nummer, b.Nummer) || m != Sympathie(a.Nummer, b.Nummer))) Setze(a.Nummer, b.Nummer, v, m);
            int n = a.Nummer; a.Vertraut = zu => Vertrauen(n, zu); a.Mag = zu => Sympathie(n, zu);
        }
    }
    /// <summary>Er ist weg und niemand braucht ihn mehr, etwa ein Hochträger nach der Expedition.</summary>
    public void Vergiss(int nummer) { foreach (var k in _s.Keys.Where(k => k.Wer == nummer || k.Zu == nummer).ToArray()) _s.Remove(k); }

    public JsonArray Speichern() => new(_s.OrderBy(x => x.Key.Wer).ThenBy(x => x.Key.Zu).Select(x => (JsonNode?)new JsonArray(x.Key.Wer, x.Key.Zu, x.Value.Vertrauen, x.Value.Sympathie, x.Value.FuerImmer)).ToArray());
    public static Beziehungen Laden(JsonArray? l, Beziehungsregeln regeln)
    {
        var b = new Beziehungen(regeln); if (l is not null) foreach (var x in l) b._s[(x![0]!.GetValue<int>(), x[1]!.GetValue<int>())] = new(x[2]!.GetValue<double>(), x[3]!.GetValue<double>(), x[4]!.GetValue<double>()); return b;
    }
}
