using System.Text.Json;
using System.Text.Json.Nodes;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Entscheiden;

/// <summary>Was an die Verfassung geht (P54).</summary>
public enum Erlebnis : byte
{
    TodDaneben, TodGehoert, RettungGescheitert, Zurueckgelassen, FastGestorben, AndererSchwerVerletzt, SelbstVerletzt, BeinaheAbgestuerzt, GefaehrlicheStelle, ZielNichtGeschafft, AlleinAmBerg, FestImSturm,
    ZielGeschafft, SicherZurueck, Gerettet, RuhetagBasislager, VollesLager,
}

/// <summary>Wie jemand sofort auf ein schlimmes Erlebnis reagiert (P129).</summary>
public enum Reaktion : byte { Nichts, Schreck, Schock }

/// <summary>Was ein Erlebnis mit jemandem gemacht hat.</summary>
/// <param name="Verlust">So viel Verfassung hat es gekostet, unter 0 hat es ihm gutgetan.</param>
public readonly record struct Wirkung(double Verlust, Reaktion Reaktion, Stufe Panik);

/// <summary>Was im Kopf von jemandem gerade los ist, neben der Verfassung im <see cref="Koerper"/>: Trauer, Schreck, Schock und Panik. Nur der Stand von jetzt.</summary>
public sealed class Gemuet
{
    /// <summary>Der Teil des Verlusts, der von einem Tod kommt. Solange er da ist, kommt die Verfassung nicht über 100 minus Trauer.</summary>
    public double Trauer { get; internal set; }
    /// <summary>So lange steht er da und sammelt sich, beim Schock sitzt er die erste Stunde.</summary>
    public DateTime? SteigtNichtBis { get; internal set; }
    public DateTime? SchockBis { get; internal set; }
    public Stufe Panik { get; internal set; }
    public DateTime? PanikBis { get; internal set; }
    /// <summary>Schreck und Schock warten, bis nichts Dringendes mehr zu tun ist. Panik wartet nicht.</summary>
    public Reaktion Wartend { get; internal set; }
    /// <summary>Tage, die er schon im Sturm festsitzt.</summary>
    public int Sturmtage { get; internal set; }

    /// <summary>Nichts davon hält ihn auf, für die festen Touren der Kindheit.</summary>
    internal void Ruhig() { SteigtNichtBis = SchockBis = PanikBis = null; Panik = Stufe.Keine; Wartend = Reaktion.Nichts; }
    public bool ImSchock(DateTime jetzt) => SchockBis > jetzt;
    public Stufe InPanik(DateTime jetzt) => PanikBis > jetzt ? Panik : Stufe.Keine;
    public bool MussStehen(DateTime jetzt) => SteigtNichtBis > jetzt;
    public bool Leer => Trauer == 0 && SteigtNichtBis is null && SchockBis is null && Panik == Stufe.Keine && Wartend == Reaktion.Nichts && Sturmtage == 0;

    public JsonObject Speichern()
    {
        var o = new JsonObject();
        if (Trauer > 0) o["trauer"] = Trauer;
        if (SteigtNichtBis is { } s) o["steht_bis"] = s;
        if (SchockBis is { } k) o["schock_bis"] = k;
        if (Panik != Stufe.Keine) { o["panik"] = (int)Panik; o["panik_bis"] = PanikBis; }
        if (Wartend != Reaktion.Nichts) o["wartet"] = (int)Wartend;
        if (Sturmtage > 0) o["sturmtage"] = Sturmtage;
        return o;
    }
    public static Gemuet Laden(JsonObject o) => new()
    {
        Trauer = o["trauer"]?.GetValue<double>() ?? 0, SteigtNichtBis = o["steht_bis"]?.GetValue<DateTime>(), SchockBis = o["schock_bis"]?.GetValue<DateTime>(), Panik = (Stufe)(o["panik"]?.GetValue<int>() ?? 0), PanikBis = o["panik_bis"]?.GetValue<DateTime>(),
        Wartend = (Reaktion)(o["wartet"]?.GetValue<int>() ?? 0), Sturmtage = o["sturmtage"]?.GetValue<int>() ?? 0,
    };
}

/// <summary>Verfassung, Schreck, Schock, Panik und Trauer (P54, P129). Alle Zahlen stehen in daten/verfassung.json.</summary>
public sealed class Gemuetsregeln
{
    private readonly double[] _verlust, _selbst, _zielWeg, _zielDa, _naehe, _panikStunden;
    private readonly double _sicher, _gerettet, _ruhetag, _voll, _treu, _kleinsterEng, _hoechstens, _leiterAb, _leiterJe, _leiterMax, _trauerMax, _trauer, _trauerVerschlossen, _trauerGesellig, _trauerEhrgeiz, _trauerTour, _trauerProjekt, _schreck, _sitzt, _morgen, _beruhigt, _gut, _gutAb;
    private readonly int _festAb;
    private readonly (Dictionary<Wesen, double> Zuege, double Kleinster)[] _charakter;       // allein, festsitzen, Stelle, beinahe, Ziel, andere, volles Lager
    private readonly Tabelle _nerven;
    private readonly (double Ab, double Mal)[] _energie;
    private readonly (double Ab, double Chance, Stufe Wie)[] _panik;
    private readonly int[][] _reaktion;
    public int VollesLagerAb { get; }

    public Gemuetsregeln(JsonElement d)
    {
        static double Z(JsonElement e, string n) => e.GetProperty(n).GetDouble();
        static double[] L(JsonElement e, string n) => e.GetProperty(n).EnumerateArray().Select(x => x.GetDouble()).ToArray();
        var v = d.GetProperty("verlust");
        _verlust = new[] { "tod_daneben", "tod_gehoert", "rettung_gescheitert", "zurueckgelassen", "fast_gestorben", "anderer_schwer_verletzt", "", "beinahe_abgestuerzt", "gefaehrliche_stelle", "", "allein_je_tag", "festsitzen_je_tag" }.Select(n => n.Length == 0 ? 0 : Z(v, n)).ToArray();
        _selbst = L(v, "selbst_verletzt"); _zielWeg = L(v, "ziel_nicht_geschafft"); _festAb = d.GetProperty("festsitzen_ab_tag").GetInt32();
        var g = d.GetProperty("gewinn"); _zielDa = L(g, "ziel_geschafft"); _sicher = Z(g, "sicher_zurueck"); _gerettet = Z(g, "gerettet"); _ruhetag = Z(g, "ruhetag_basislager"); _voll = Z(g, "volles_lager_je_tag"); VollesLagerAb = d.GetProperty("volles_lager_ab_leuten").GetInt32();
        var c = d.GetProperty("charakter");
        _charakter = new[] { "allein", "festsitzen", "gefaehrliche_stelle", "beinahe", "ziel", "andere", "volles_lager" }.Select(n => (c.GetProperty(n).EnumerateObject().Where(p => p.Name != "kleinster").ToDictionary(p => Wesenszuege.NachName(p.Name) is var w && w != 0 ? w : throw new InvalidDataException("verfassung.json: " + p.Name), p => p.Value.GetDouble()), Z(c.GetProperty(n), "kleinster"))).ToArray();
        _treu = Z(d, "treu_beim_festen_partner"); _kleinsterEng = Z(d, "andere_kleinster_eng"); _hoechstens = Z(d, "charakter_hoechstens");
        var na = d.GetProperty("naehe"); _naehe = new[] { "fremder", "bekannter", "team", "freund", "eng" }.Select(n => Z(na, n)).ToArray();
        var ne = d.GetProperty("nerven").EnumerateArray().Select(x => (X: x[0].GetDouble(), Y: x[1].GetDouble())).ToArray(); _nerven = new Tabelle(ne.Select(x => x.X).ToArray(), ne.Select(x => x.Y).ToArray());
        _energie = d.GetProperty("energie").EnumerateArray().Select(x => (x[0].GetDouble(), x[1].GetDouble())).ToArray();
        var l = d.GetProperty("leiter"); _leiterAb = Z(l, "ab_fuehrung"); _leiterJe = Z(l, "je_punkt"); _leiterMax = Z(l, "hoechstens");
        var t = d.GetProperty("trauer"); _trauerMax = Z(t, "hoechstens"); _trauer = Z(t, "im_monat"); _trauerVerschlossen = Z(t, "verschlossen_in_ruhe"); _trauerGesellig = Z(t, "gesellig_mit_freund"); _trauerEhrgeiz = Z(t, "ehrgeizig_oder_abenteuerlustig"); _trauerTour = Z(t, "nach_tour"); _trauerProjekt = Z(t, "nach_grossem_projekt");
        var r = d.GetProperty("reaktion"); _reaktion = new[] { "selbst", "fremder_stirbt", "nahe_fast_oder_schwer", "nahe_stirbt", "gehoert" }.Select(n => L(r, n).Select(x => (int)x).ToArray()).ToArray();
        _schreck = Z(d, "schreck_stunden"); _sitzt = Z(d, "schock_sitzt_stunden"); _morgen = Z(d, "schock_bis_uhr");
        var p2 = d.GetProperty("panik"); _panik = p2.GetProperty("zeilen").EnumerateArray().Select(x => (x[0].GetDouble(), x[1].GetDouble(), (Stufe)x[2].GetInt32())).ToArray(); _panikStunden = L(p2, "stunden"); _beruhigt = Z(p2, "beruhigt_mal"); _gut = Z(p2, "guter_fuehrer_mal"); _gutAb = Z(p2, "guter_fuehrer_ab");
    }

    // ---- Wie viel es kostet ---------------------------------------------------------------------------------------------------------------------

    private double Zuege(int art, Wesen w) { double s = 0; foreach (var (e, x) in _charakter[art].Zuege) if (w.Hat(e)) s += x; return s; }
    private double Charakter(int art, Wesen w, bool eng = false, bool festerPartner = false)
    {
        var (zuege, kleinster) = _charakter[art]; double s = 1;
        foreach (var (e, x) in zuege) if (w.Hat(e) && !(art == 4 && e == Wesen.Stur && w.Hat(Wesen.Widerstandsfaehig))) s += x;
        if (art == 5) { if (festerPartner && w.Hat(Wesen.Treu)) s += _treu; if (eng) kleinster = _kleinsterEng; }
        return Math.Clamp(s, kleinster, _hoechstens);
    }

    /// <summary>
    /// Verlust an Verfassung: Grundwert mal Nähe mal Charakter mal Nerven mal Erschöpfung mal Leiter. Unter 0 heißt, es tut ihm gut, dann zählen Nerven und Erschöpfung nicht.
    /// </summary>
    /// <param name="stufe">Bei einer eigenen Verletzung ihre Stufe, beim Ziel das <see cref="Zielgewicht"/>.</param>
    /// <param name="naehe">Wie nah ihm der andere steht, nur wenn es einen anderen getroffen hat.</param>
    /// <param name="fuehrungDesLeiters">Führung eines anderen, der dabei ist und leitet. Ein guter nimmt einem einen Teil ab.</param>
    public double Verlust(Erlebnis was, Wesen w, double nerven, double energie, int stufe = 0, Naehe naehe = Naehe.Fremder, double fuehrungDesLeiters = 0, bool festerPartner = false)
    {
        switch (was)
        {
            case Erlebnis.ZielGeschafft: return -_zielDa[stufe];
            case Erlebnis.SicherZurueck: return -_sicher;
            case Erlebnis.Gerettet: return -_gerettet;
            case Erlebnis.RuhetagBasislager: return -_ruhetag;
            case Erlebnis.VollesLager: return -(_voll + Zuege(6, w));          // hier zählt der Charakter in Punkten: gesellig 1 mehr am Tag, verschlossen und unabhängig je 1 weniger
        }
        bool andere = was is Erlebnis.TodDaneben or Erlebnis.TodGehoert or Erlebnis.RettungGescheitert or Erlebnis.Zurueckgelassen or Erlebnis.FastGestorben or Erlebnis.AndererSchwerVerletzt;
        double grund = was switch { Erlebnis.SelbstVerletzt => stufe <= 0 ? 0 : _selbst[Math.Min(stufe, 4) - 1], Erlebnis.ZielNichtGeschafft => _zielWeg[stufe], _ => _verlust[(int)was] };
        double c = andere ? Charakter(5, w, naehe == Naehe.Eng, festerPartner) : was switch { Erlebnis.AlleinAmBerg => Charakter(0, w), Erlebnis.FestImSturm => Charakter(1, w), Erlebnis.GefaehrlicheStelle => Charakter(2, w), Erlebnis.BeinaheAbgestuerzt => Charakter(3, w), Erlebnis.ZielNichtGeschafft => Charakter(4, w), _ => 1 };
        if (c < 0) return grund * c;
        double e = _energie[^1].Mal; foreach (var (ab, mal) in _energie) if (energie >= ab) { e = mal; break; }
        bool schlimm = was is not (Erlebnis.AlleinAmBerg or Erlebnis.ZielNichtGeschafft);
        return grund * (andere ? _naehe[(int)naehe] : 1) * c * _nerven[nerven] * e * (schlimm ? 1 - Math.Clamp((fuehrungDesLeiters - _leiterAb) * _leiterJe, 0, _leiterMax) : 1);
    }

    /// <summary>Schreck, Schock oder nichts (P129). Was nicht in der Tabelle steht, löst nichts aus.</summary>
    public Reaktion Reagiert(Erlebnis was, Wesen w, int stufe = 0, Naehe naehe = Naehe.Fremder)
    {
        int zeile = was switch
        {
            Erlebnis.BeinaheAbgestuerzt => w.Hat(Wesen.Furchtlos) ? -1 : 0,
            Erlebnis.SelbstVerletzt => stufe >= 3 ? 0 : -1,
            Erlebnis.TodDaneben => naehe == Naehe.Fremder ? 1 : 3,
            Erlebnis.AndererSchwerVerletzt or Erlebnis.FastGestorben => naehe == Naehe.Fremder ? -1 : 2,
            Erlebnis.TodGehoert => naehe == Naehe.Fremder ? -1 : 4,
            _ => -1,
        };
        if (zeile < 0) return Reaktion.Nichts;
        bool kalt = w.Hat(Wesen.Abgebrueht | Wesen.Gefuehlskalt), weich = w.Hat(Wesen.Mitfuehlend);
        return (Reaktion)_reaktion[zeile][kalt == weich ? 0 : weich ? 1 : 2];
    }

    /// <summary>Wie wahrscheinlich aus Schreck oder Schock Panik wird und wie stark sie dann ist.</summary>
    public (double Chance, Stufe Wie) PanikChance(Reaktion r, Wesen w, double verfassungDanach)
    {
        if (r == Reaktion.Nichts || w.Hat(Wesen.RuhigUnterDruck)) return (0, Stufe.Keine);
        int z = verfassungDanach >= _panik[0].Ab ? r == Reaktion.Schreck ? 0 : 1 : 2; while (z < _panik.Length - 1 && verfassungDanach < _panik[z].Ab) z++;
        if (w.Hat(Wesen.NeigtZuPanik)) z = Math.Min(_panik.Length - 1, z + 1);
        return (_panik[z].Chance, _panik[z].Wie);
    }

    // ---- Erleben --------------------------------------------------------------------------------------------------------------------------------

    /// <summary>
    /// Jemand erlebt etwas: Verfassung und Trauer ändern sich, und er erschrickt vielleicht. Ob daraus Panik wird, zeigt sich sofort.
    /// </summary>
    /// <param name="dringend">Braucht gerade jemand Hilfe, oder ist er selbst noch in Gefahr? Dann warten Schreck und Schock, bis <see cref="Nachholen"/> kommt. Panik wartet nicht.</param>
    /// <param name="sicher">Am sicheren Platz ist Panik sofort vorbei.</param>
    public Wirkung Erlebt(Koerper k, Gemuet g, Wesen w, Erlebnis was, DateTime jetzt, Zufall wurf, int stufe = 0, Naehe naehe = Naehe.Fremder, double fuehrungDesLeiters = 0, bool festerPartner = false, bool dringend = false, bool sicher = false)
    {
        if (k.Tot) return default;
        double v = Verlust(was, w, k.Koennen(Faehigkeit.Nerven), k.Energie, stufe, naehe, fuehrungDesLeiters, festerPartner);
        if (was is Erlebnis.TodDaneben or Erlebnis.TodGehoert) g.Trauer = Math.Min(_trauerMax, g.Trauer + Math.Max(0, v));
        k.Verfassung = Math.Min(k.Verfassung - v, 100 - g.Trauer);
        var r = Reagiert(was, w, stufe, naehe); var panik = Stufe.Keine;
        if (r != Reaktion.Nichts)
        {
            var (chance, wie) = PanikChance(r, w, k.Verfassung);
            if (chance > 0 && wurf.Random() < chance && !sicher) { panik = wie; if (wie >= g.InPanik(jetzt)) { g.Panik = wie; g.PanikBis = jetzt.AddHours(_panikStunden[(int)wie - 1]); } }
            if (dringend) g.Wartend = (Reaktion)Math.Max((int)g.Wartend, (int)r); else Beginne(g, r, jetzt);
            Wirkt(k, g, jetzt);
        }
        return new Wirkung(v, r, panik);
    }

    private void Beginne(Gemuet g, Reaktion r, DateTime jetzt)
    {
        if (r == Reaktion.Nichts) return;
        var bis = jetzt.AddHours(r == Reaktion.Schock ? _sitzt : _schreck); if (!(g.SteigtNichtBis > bis)) g.SteigtNichtBis = bis;
        if (r != Reaktion.Schock) return;
        var morgen = jetzt.Date.AddHours(_morgen); g.SchockBis = morgen > jetzt ? morgen : morgen.AddDays(1);
    }

    /// <summary>Nichts Dringendes mehr zu tun: Jetzt kommen Schreck oder Schock, die gewartet haben.</summary>
    public Reaktion Nachholen(Koerper k, Gemuet g, DateTime jetzt) { var r = g.Wartend; g.Wartend = Reaktion.Nichts; Beginne(g, r, jetzt); Wirkt(k, g, jetzt); return r; }

    /// <summary>Jemand kümmert sich um ihn. Dann dauert die Panik halb so lang, bei einem guten Führer nur ein Viertel.</summary>
    public void Beruhigt(Koerper k, Gemuet g, double fuehrung, DateTime jetzt) { if (g.PanikBis > jetzt) g.PanikBis = jetzt.AddHours((g.PanikBis.Value - jetzt).TotalHours * (fuehrung >= _gutAb ? _gut : _beruhigt)); Wirkt(k, g, jetzt); }

    /// <summary>Er ist im Zelt oder in der Hütte.</summary>
    public void InSicherheit(Koerper k, Gemuet g, DateTime jetzt) { g.Panik = Stufe.Keine; g.PanikBis = null; Wirkt(k, g, jetzt); }

    /// <summary>
    /// Trägt in den Körper ein, was Panik und Schock gerade kosten. Bei Schock gelten bis zum Morgen die Abzüge der mittleren Panik, bei Panik die der jeweiligen Stärke. Solange er sich um jemanden kümmert, gelten sie nicht.
    /// </summary>
    public void Wirkt(Koerper k, Gemuet g, DateTime jetzt)
    {
        if (!(g.PanikBis > jetzt)) { g.Panik = Stufe.Keine; g.PanikBis = null; }
        if (!(g.SchockBis > jetzt)) g.SchockBis = null;
        if (!(g.SteigtNichtBis > jetzt)) g.SteigtNichtBis = null;
        var s = (Stufe)Math.Max((int)g.Panik, g.SchockBis is null ? 0 : (int)Stufe.Mittel);
        var da = k._leiden.Find(l => l.Art == Zustandsart.Panik);
        if (da?.Stufe == s || da is null && s == Stufe.Keine) return;
        if (da is not null) k._leiden.Remove(da);
        if (s != Stufe.Keine) k._leiden.Add(new Leiden { Art = Zustandsart.Panik, Stufe = s, Heiltage = 1 });
    }

    // ---- Tage ----------------------------------------------------------------------------------------------------------------------------------

    /// <summary>Ein Tag vergeht: allein am Berg, im Sturm fest, in einem vollen Lager oder ein Ruhetag im Basislager. Dazu lässt die Trauer nach.</summary>
    /// <param name="mitFreund">Ist er mit einem Freund auf Tour? Das hilft Geselligen.</param>
    public void Tag(Koerper k, Gemuet g, Wesen w, bool allein, bool festImSturm, int leuteImLager = 0, bool ruhetagBasislager = false, bool mitFreund = false)
    {
        if (k.Tot) return;
        double n = k.Koennen(Faehigkeit.Nerven), v = 0;
        g.Sturmtage = festImSturm ? g.Sturmtage + 1 : 0;
        if (allein) v += Verlust(Erlebnis.AlleinAmBerg, w, n, k.Energie);
        if (g.Sturmtage >= _festAb) v += Verlust(Erlebnis.FestImSturm, w, n, k.Energie);
        if (leuteImLager >= VollesLagerAb) v += Verlust(Erlebnis.VollesLager, w, n, k.Energie);
        if (ruhetagBasislager) v += Verlust(Erlebnis.RuhetagBasislager, w, n, k.Energie);
        TrauerSinkt(g, w, 1, allein, mitFreund);
        k.Verfassung = Math.Min(k.Verfassung - v, 100 - g.Trauer);
    }

    /// <summary>Wie die Trauer nachlässt, je Monat zu 30 Tagen. Passen mehrere, gilt, was am schnellsten hilft. Wer ehrgeizig oder abenteuerlustig ist, dem hilft nur die nächste Tour.</summary>
    public void TrauerSinkt(Gemuet g, Wesen w, double tage, bool inRuhe = false, bool mitFreund = false)
    {
        double je = w.Hat(Wesen.Ehrgeizig | Wesen.Abenteuerlustig) ? _trauerEhrgeiz : _trauer;
        if (w.Hat(Wesen.Verschlossen) && inRuhe) je = Math.Max(je, _trauerVerschlossen);
        if (w.Hat(Wesen.Gesellig)) je = Math.Max(je, mitFreund ? _trauerGesellig : _trauer);
        g.Trauer = Math.Max(0, g.Trauer - je * tage / 30);
    }

    /// <summary>Nach einer Tour hilft es Ehrgeizigen und Abenteuerlustigen, nach einem großen Projekt noch mehr.</summary>
    public void NachTour(Gemuet g, Wesen w, bool grossesProjekt) { if (w.Hat(Wesen.Ehrgeizig | Wesen.Abenteuerlustig)) g.Trauer = Math.Max(0, g.Trauer - (grossesProjekt ? _trauerProjekt : _trauerTour)); }
}
