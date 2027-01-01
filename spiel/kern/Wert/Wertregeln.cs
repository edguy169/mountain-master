using System.Globalization;
using System.Text.Json;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Wert;

/// <summary>Was ein Berg zählt (P127). Draußen kennt man andere Berge als in der Szene, deshalb zwei Werte.</summary>
/// <param name="Id">Kennung in der Massivliste, leer bei einem Gipfel, der dort nicht steht.</param>
/// <param name="Ruhm">Bergwert, zählt für den Ruhm.</param>
/// <param name="Szene">Bergwert fürs Ansehen.</param>
/// <param name="Hauptgipfel8000">Einer der 14 Hauptgipfel.</param>
/// <param name="Erschlossen">In den Alpen und anderen 1963 gut erschlossenen Gebirgen. Ein Gipfel, der Ende 1962 noch frei war, gehört nie dazu.</param>
/// <param name="Breite">Geografische Breite, für den Winter.</param>
public sealed record Bergangabe(string Id, string Name, double Hoehe, double Ruhm, double Szene, bool Hauptgipfel8000, bool Nebengipfel, bool Erschlossen, double Breite)
{
    /// <summary>War er Ende 1962 noch unbestiegen (erstbesteigungen.json)? null, wenn er dort nicht steht.</summary>
    public bool? FreiEnde1962 { get; init; }
    /// <summary>Das Jahr der ersten Besteigung, null wenn man es nicht kennt.</summary>
    public int? Erstbestiegen { get; init; }
}

/// <summary>Erster, erste Wiederholung oder danach.</summary>
public enum Rekordstufe : byte { Erster, Wiederholung, Danach }

public sealed record Preisangabe(double Preis, int? InEcht);

/// <summary>Alle Zahlen zum Wert einer Tour, einmal gelesen (P126, P127, P189 bis P191, P316 bis P318).</summary>
public sealed class Wertregeln
{
    private readonly double[] _abFuenf; private readonly double _bisVier, _jedeWeitere;
    private readonly (double Ab, int Stufen, bool NurOhne)[] _hoehe; private readonly (double Ab, int Stufen)[] _gefahr;
    /// <summary>Ab so vielen Höhenmetern zählt eine Route voll (P340).</summary>
    public readonly double LaengeVollM;
    public readonly int Winter, Winter8000, Gescheitert, GescheitertAb, FremdesFixseil;
    public readonly double[] Berg, Route, OhneSauerstoff, WinterMal, WinterRoute, RangBerg, RangRoute, Rang;
    public readonly double Zeit, ZeitHoechstens, Direttissima, Drama, TotGeglaubt, FreiJeBegehung, FreiBergMehr, FrauRuhm, FrauGipfel, FrauWand, LandRuhm;
    private readonly double[] _freiErster, _freiWieder;
    public readonly double RangAbM; public readonly int RangRekordAb, BelagerungAb;
    public readonly double LeiterUndChef, Chef, Oben, LeiterUnten, Unten, OhneChef;
    public readonly double LetztesZehntel, LetztesDrittel, Darunter, WeitereMal, RuhmPreise, NurSchlagzeile;
    public readonly double Viele, VerbindungBis; public readonly int RangNeu, RangWiederholt; public readonly double FreieJeJahr;
    private readonly (int Bis, double Mal)[] _achttausender; private readonly Dictionary<string, int> _oben1962; private readonly Tabelle _everest;
    public readonly double UeberErster, UeberWieder, UeberDanach, UeberEinBergAb, UeberNeuAb;
    private readonly JsonElement _preise, _szene, _bergwert, _winter; private readonly Dictionary<string, double> _bergwerte; private readonly string[] _abgelegen; private readonly double _tropen;
    private readonly Dictionary<string, List<(JsonElement Ziel, string Id)>> _nachName = new(StringComparer.Ordinal);
    private readonly Dictionary<string, JsonElement> _nachId = new(StringComparer.Ordinal);
    private readonly Dictionary<string, (bool Frei, int? Jahr)> _erst = new(StringComparer.Ordinal); private readonly Dictionary<string, (double Ruhm, double Szene)> _werte = new(StringComparer.Ordinal);
    private readonly Dictionary<string, double> _abenteuer = new(StringComparer.Ordinal);
    public readonly IReadOnlyDictionary<string, (string Route, int Jahr)> FrauWaende; public readonly IReadOnlyDictionary<string, int> FrauGipfelJahr;
    public readonly double WandOhneSeilAbM, WeltgrenzeBergwert, WeltgrenzeUnterM; public readonly int WandOhneSeilAbWert, WeltgrenzeAb;
    private readonly double[] _planGefahr;
    /// <summary>Stufen für die Gefahr, wie er sie beim Planen schätzt.</summary>
    public int GeschaetzteGefahrStufen(double schlimmste) => _planGefahr.Count(ab => schlimmste >= ab);
    public readonly (int Koennen, int MonatNord, int MonatSued, double Uhr, double StundenAmTag) Gefahrprobe;

    public Wertregeln(Datenbestand daten)
    {
        var d = daten["tourwert"];
        static double Z(JsonElement e, string n) => e.GetProperty(n).GetDouble();
        static double[] L(JsonElement e, string n) => e.GetProperty(n).EnumerateArray().Select(x => x.GetDouble()).ToArray();
        var s = d.GetProperty("stufe_mal"); _bisVier = Z(s, "bis_4"); _abFuenf = L(s, "ab_5"); _jedeWeitere = Z(s, "jede_weitere");
        LaengeVollM = Z(d.GetProperty("laenge"), "voll_ab_m");
        var u = d.GetProperty("umstaende");
        _hoehe = u.GetProperty("hoehe").EnumerateArray().Select(e => (Z(e, "ab_m"), e.GetProperty("stufen").GetInt32(), e.TryGetProperty("nur_ohne_flasche", out var o) && o.GetBoolean())).ToArray();
        _gefahr = u.GetProperty("gefahr").EnumerateArray().Select(e => (Z(e, "ab"), e.GetProperty("stufen").GetInt32())).ToArray();
        Winter = (int)Z(u, "winter"); Winter8000 = (int)Z(u, "winter_ab_8000"); Gescheitert = (int)Z(u, "gescheitert"); GescheitertAb = (int)Z(u, "gescheitert_ab_versuchen"); FremdesFixseil = (int)Z(u, "fremdes_fixseil");
        var r = d.GetProperty("rekorde");
        Berg = L(r, "berg"); Route = L(r, "route"); OhneSauerstoff = L(r, "ohne_sauerstoff"); WinterMal = L(r, "winter"); WinterRoute = L(r, "winter_route"); RangBerg = L(r, "rang_berg"); RangRoute = L(r, "rang_route");
        Zeit = Z(r, "zeit"); ZeitHoechstens = Z(r, "zeit_hoechstens"); Direttissima = Z(r, "direttissima"); Drama = Z(r, "drama"); TotGeglaubt = Z(r, "tot_geglaubt"); FreiJeBegehung = Z(r, "frei_je_begehung"); FreiBergMehr = Z(r, "frei_berg_mehr"); LandRuhm = Z(r, "erster_aus_dem_land_ruhm");
        _freiErster = L(r.GetProperty("frei_route"), "erster"); _freiWieder = L(r.GetProperty("frei_route"), "wiederholung");
        var f = r.GetProperty("erste_frau"); FrauRuhm = Z(f, "ruhm"); FrauGipfel = Z(f, "szene_gipfel"); FrauWand = Z(f, "szene_wand");
        var g = d.GetProperty("rang"); Rang = L(g, "zuschlag"); RangAbM = Z(g, "zuschlag_bis_rang_4_erst_ab_m"); RangRekordAb = (int)Z(g, "rekord_ab"); BelagerungAb = (int)Z(g, "belagerung_ab_hochtraegern");
        var a = d.GetProperty("anteil"); LeiterUndChef = Z(a, "leiter_und_chef"); Chef = Z(a, "chef"); Oben = Z(a, "oben"); LeiterUnten = Z(a, "leiter_unten"); Unten = Z(a, "unten"); OhneChef = Z(a, "ohne_chef_oben");
        var h = d.GetProperty("hoechster_punkt"); LetztesZehntel = Z(h, "letztes_zehntel"); LetztesDrittel = Z(h, "letztes_drittel"); Darunter = Z(h, "darunter");
        WeitereMal = Z(d, "weitere_mal"); RuhmPreise = Z(d.GetProperty("ruhm"), "preise_anteil"); NurSchlagzeile = Z(d.GetProperty("ruhm"), "nur_schlagzeile");
        var k = d.GetProperty("geschichte"); Viele = Z(k, "viele"); RangNeu = (int)Z(k, "rang_neu"); RangWiederholt = (int)Z(k, "rang_wiederholt"); FreieJeJahr = Z(k, "freie_begehungen_je_jahr"); _everest = Bewegung.Bewegungsregeln.Tab(k.GetProperty("menschen_auf_dem_everest"));
        var y = d.GetProperty("gebirge"); _abgelegen = y.GetProperty("abgelegen").EnumerateArray().Select(e => e.GetString()!).ToArray(); VerbindungBis = Z(y, "verbindung_gemacht_bis");
        _preise = d.GetProperty("preise"); WandOhneSeilAbM = Z(_preise, "wand_ohne_seil_ab_m"); WandOhneSeilAbWert = (int)Z(_preise, "wand_ohne_seil_ab_wert");
        var w = _preise.GetProperty("weltgrenze"); WeltgrenzeBergwert = Z(w, "bergwert_ab"); WeltgrenzeAb = (int)Z(w, "ab"); WeltgrenzeUnterM = Z(w, "unter_m");
        var p = d.GetProperty("gefahr_probe"); Gefahrprobe = ((int)Z(p, "koennen"), (int)Z(p, "monat_nord"), (int)Z(p, "monat_sued"), Z(p, "start_uhr"), Z(p, "stunden_am_tag"));
        _planGefahr = L(d.GetProperty("planen"), "gefahr_ab");
        var q = d.GetProperty("erste_frau");
        FrauWaende = q.GetProperty("waende").EnumerateObject().ToDictionary(x => x.Name, x => (x.Value.GetProperty("route").GetString()!, x.Value.GetProperty("in_echt").GetInt32()), StringComparer.Ordinal);
        FrauGipfelJahr = q.GetProperty("gipfel").EnumerateObject().ToDictionary(x => x.Name, x => x.Value.GetInt32(), StringComparer.Ordinal);

        var z = daten["achttausender_zuschlag"];
        _achttausender = z.GetProperty("stufen").EnumerateArray().Select(e => (e.GetProperty("bisher_oben_unter").GetInt32(), Z(e, "mal"))).OrderBy(e => e.Item1).ToArray();
        _oben1962 = z.GetProperty("oben_bis_ende_1962").EnumerateObject().ToDictionary(e => e.Name, e => e.Value.GetInt32(), StringComparer.Ordinal);
        var ue = daten["ueberschreitungen_1963"]; var zu = ue.GetProperty("zuschlag"); UeberErster = Z(zu, "erster"); UeberWieder = Z(zu, "erste_wiederholung"); UeberDanach = Z(zu, "danach"); UeberEinBergAb = Z(ue, "ein_berg_ab_m"); UeberNeuAb = Z(ue, "neu_ab_anteil");
        var j = daten["jahreszeiten"]; _winter = j.GetProperty("winterbegehung"); _tropen = Z(j, "tropen_bis_breite");
        var sa = daten["startansehen_1963"]; _szene = sa.GetProperty("ansehen_statt_bergwert"); _bergwerte = sa.GetProperty("bergwerte").EnumerateObject().ToDictionary(e => e.Name, e => e.Value.GetDouble(), StringComparer.Ordinal);
        _bergwert = d.GetProperty("bergwert");
        // Abenteuer haben feste Werte, gestrichene gibt es nicht (P344)
        var ab = daten["abenteuer"]; var gestrichen = ab.GetProperty("gestrichen").EnumerateArray().Select(x => x.GetString()).ToHashSet(StringComparer.Ordinal); foreach (var x in ab.GetProperty("abenteuer").GetProperty("liste").EnumerateArray()) _abenteuer[x.GetProperty("ziel").GetString()!] = Z(x, "berg");
        foreach (var x in daten["erstbesteigungen"].GetProperty("ziele").EnumerateArray()) _erst[x.GetProperty("ziel").GetString()!] = (x.GetProperty("frei_ende_1962").GetBoolean(), x.GetProperty("jahr") is { ValueKind: JsonValueKind.Number } jz ? jz.GetInt32() : null);
        foreach (var x in daten["bergwerte"].GetProperty("ziele").EnumerateArray()) _werte[x.GetProperty("ziel").GetString()!] = (Z(x, "bergwert"), Z(x, "ansehen"));
        foreach (var m in daten["massivliste"].EnumerateArray())
            if (m.TryGetProperty("ziele", out var zl))
                foreach (var e in zl.EnumerateArray())
                {
                    string id = e.GetProperty("id").GetString()!, name = e.GetProperty("name").GetString()!; if (gestrichen.Contains(id)) continue;
                    if (!_nachName.TryGetValue(name, out var l)) _nachName[name] = l = new(); l.Add((e, id));
                    _nachId.TryAdd(id, e);
                }
    }

    // ---- Kleine Formeln --------------------------------------------------------------------------------------------------------------------

    /// <summary>Wie viel die Stufe der Tour zählt.</summary>
    public double StufeMal(int stufe) => stufe <= 4 ? _bisVier : stufe - 5 < _abFuenf.Length ? _abFuenf[stufe - 5] : _abFuenf[^1] * Math.Pow(_jedeWeitere, stufe - 4 - _abFuenf.Length);
    /// <summary>Wie viel die Länge zählt, höchstens 1 (P340).</summary>
    public double Laenge(double hoehenmeter) => Math.Clamp(hoehenmeter / LaengeVollM, 0, 1);
    public int HoeheStufen(double m, bool flasche) { int s = 0; foreach (var (ab, st, nurOhne) in _hoehe) if (m >= ab && !(nurOhne && flasche)) s = Math.Max(s, st); return s; }
    /// <param name="tot">So oft sterben dort auch gute Leute, 0 bis 1 je Begehung.</param>
    public int GefahrStufen(double tot) { int s = 0; foreach (var (ab, st) in _gefahr) if (tot >= ab) s = Math.Max(s, st); return s; }
    public int WinterStufen(double m) => m >= 8000 ? Winter8000 : Winter;

    /// <summary>Zuschlag für die erste freie Begehung (P127). Er wächst mit jeder ersten freien Begehung auf der Welt.</summary>
    public double Frei(Rekordstufe s, bool amBerg, double weltweit)
    {
        if (s == Rekordstufe.Danach) return 1;
        double erster = Math.Min(_freiErster[1], _freiErster[0] + FreiJeBegehung * weltweit);
        double mal = s == Rekordstufe.Erster ? erster : _freiWieder[0] + (erster - _freiErster[0]) / (_freiErster[1] - _freiErster[0]) * (_freiWieder[1] - _freiWieder[0]);
        return mal + (amBerg ? FreiBergMehr : 0);
    }
    /// <summary>Zuschlag, solange erst wenige auf einem der 14 Hauptgipfel waren (P318).</summary>
    public double WenigeOben(int menschen) { foreach (var (bis, mal) in _achttausender) if (menschen < bis) return mal; return 1; }
    /// <summary>So viele verschiedene Menschen waren bis Ende dieses Jahres auf einem Achttausender.</summary>
    public int MenschenOben(string name, int bisJahr) => !_oben1962.TryGetValue(name, out int n) ? int.MaxValue : bisJahr <= 1962 ? n : (int)Math.Round(n * _everest[bisJahr] / _everest[1962]);
    /// <summary>Zuschlag für die Art der Expedition, für Rang 2 bis 4 erst an hohen Bergen.</summary>
    public double RangMal(int rang, double hoehe) => rang <= 4 && hoehe < RangAbM ? 1 : Rang[rang - 1];

    /// <summary>Von wann bis wann ein Gipfeltag als Winter zählt, im nächsten Winter ab diesem Tag. Nichts in den Tropen.</summary>
    public (DateOnly Von, DateOnly Bis)? Winterzeit(DateOnly ab, double breite)
    {
        if (Math.Abs(breite) <= _tropen) return null; var bis = ab; while (!IstWinter(bis, breite)) bis = bis.AddDays(1); var von = bis; while (IstWinter(von.AddDays(-1), breite)) von = von.AddDays(-1); while (IstWinter(bis.AddDays(1), breite)) bis = bis.AddDays(1); return (von, bis);
    }

    /// <summary>Zählt dieser Gipfeltag als Winterbegehung (P246)? In den Tropen nie.</summary>
    public bool IstWinter(DateOnly tag, double breite)
    {
        if (Math.Abs(breite) <= _tropen) return false;
        var e = _winter.GetProperty(breite > 0 ? "norden" : "sueden"); string t = tag.ToString("MM-dd", CultureInfo.InvariantCulture), von = e[0].GetString()!, bis = e[1].GetString()!;
        return string.CompareOrdinal(von, bis) <= 0 ? string.CompareOrdinal(t, von) >= 0 && string.CompareOrdinal(t, bis) <= 0 : string.CompareOrdinal(t, von) >= 0 || string.CompareOrdinal(t, bis) <= 0;
    }

    public Preisangabe Preis(string name) => Lies(_preise.GetProperty(name), null);
    /// <summary>Ein Preis, den es je Berg einmal gibt.</summary>
    public Preisangabe Preis(string name, string berg) => Lies(_preise.GetProperty(name), berg);
    private static Preisangabe Lies(JsonElement e, string? berg)
    {
        int? jahr = null;
        if (e.TryGetProperty("in_echt", out var j)) { if (j.ValueKind == JsonValueKind.Number) jahr = j.GetInt32(); else if (berg is not null && j.TryGetProperty(berg, out var b)) jahr = b.GetInt32(); }
        return new(e.GetProperty("preis").GetDouble(), jahr);
    }
    public bool PreisGibtEs(string name, string berg) => _preise.GetProperty(name).TryGetProperty("in_echt", out var j) && j.ValueKind == JsonValueKind.Object && j.TryGetProperty(berg, out _);
    public IEnumerable<string> PreisBerge(string name) => _preise.GetProperty(name).GetProperty("in_echt").EnumerateObject().Select(p => p.Name);
    public int? WandOhneSeilInEcht(string berg) => _preise.GetProperty("wand_ohne_seil_in_echt").TryGetProperty(berg, out var j) ? j.GetInt32() : null;
    /// <summary>Die höchste Stufe, die es in diesem Stil (allein, allein_winter, frei) vor diesem Jahr auf der Welt schon gab.</summary>
    public int Weltgrenze(string stil, int vorJahr) { int s = 0; foreach (var e in _preise.GetProperty("weltgrenze").GetProperty("stand").GetProperty(stil).EnumerateArray()) if (e[0].GetInt32() < vorJahr) s = Math.Max(s, e[1].GetInt32()); return s; }

    /// <summary>Was ein Bergwert ohne Höhe und ohne Hauptgipfel fürs Ansehen zählt, für die Abenteuer (P344).</summary>
    public double Szene(double bergwert) => _szene.GetProperty(((int)bergwert).ToString(CultureInfo.InvariantCulture)).GetDouble();

    // ---- Berge ------------------------------------------------------------------------------------------------------------------------------

    /// <summary>Was ein Gipfel zählt. Gleiche Namen unterscheiden Höhe und Hauptgipfel.</summary>
    public Bergangabe Angabe(string name, double hoehe, string? nebengipfelVon = null)
    {
        JsonElement? z = null; string id = "";
        // „Punkt 5.700 (5700 m)“ gibt es in mehreren Gebirgen: Ein Nebengipfel gehört zu dem Hauptgipfel, der auf der Karte steht (FIX-13 E, Fund 106)
        bool Fremd(JsonElement e, string i) => nebengipfelVon is not null && i.StartsWith("NEBEN_", StringComparison.Ordinal) && e.TryGetProperty("nebengipfel_von", out var von) && von.ValueKind == JsonValueKind.String && von.GetString() != nebengipfelVon;
        if (_nachName.TryGetValue(name, out var l)) { double b = 40; foreach (var (e, i) in l) if (Math.Abs(e.GetProperty("hoehe").GetDouble() - hoehe) is var x && x < b && !Fremd(e, i)) (z, id, b) = (e, i, x); }
        return Angabe(name, hoehe, id, z, nebengipfelVon);
    }
    /// <summary>Was ein Ziel aus der Massivliste zählt.</summary>
    public Bergangabe? AngabeZu(string id) => _nachId.TryGetValue(id, out var z) ? Angabe(z.GetProperty("name").GetString()!, z.GetProperty("hoehe").GetDouble(), id, z, null) : null;

    private Bergangabe Angabe(string name, double hoehe, string id, JsonElement? z, string? nebengipfelVon)
    {
        if (_abenteuer.TryGetValue(id, out double fest)) return new Bergangabe(id, name, hoehe, fest, Szene(fest), false, false, false, z is { } ez && ez.TryGetProperty("lat", out var br) && br.ValueKind == JsonValueKind.Number ? br.GetDouble() : 45);
        bool haupt8 = z is { } e1 && e1.TryGetProperty("hauptgipfel_8000", out var hg) && hg.GetBoolean();
        bool neben = nebengipfelVon is not null || (z is { } e2 && e2.TryGetProperty("nebengipfel_von", out var nv) && nv.ValueKind == JsonValueKind.String);
        if (!_bergwerte.TryGetValue(name, out double wert) || (z is null && neben))
            wert = !neben && z is { } e3 && e3.TryGetProperty("wichtig", out var wi) && wi.GetString() is { Length: > 0 } wk && _bergwert.GetProperty("nach_wichtig").TryGetProperty(wk, out var nw) ? nw.GetDouble() : _bergwert.GetProperty("sonst").GetDouble();
        if (hoehe >= 7000) wert = Math.Max(wert, _bergwert.GetProperty("ab_7000").GetDouble());
        if (haupt8) wert = Math.Max(wert, _bergwert.GetProperty("hauptgipfel_8000").GetDouble());
        double szene = haupt8 ? _szene.GetProperty("hauptgipfel_8000").GetDouble() : _szene.GetProperty(((int)wert).ToString(CultureInfo.InvariantCulture)).GetDouble();
        if (hoehe >= 7000) szene = Math.Max(szene, _szene.GetProperty("7000er").GetDouble());
        if (hoehe >= 8000 && !haupt8) szene = Math.Max(szene, _bergwert.GetProperty("ansehen_nebengipfel_8000").GetDouble());
        // Die Liste der Bergwerte geht vor. Was darüber steht, gilt nur für Gipfel, die dort fehlen
        if (_werte.TryGetValue(id, out var fertig)) (wert, szene) = fertig;
        // Ein Nebengipfel liegt da, wo sein Hauptgipfel liegt. Seine eigene Kennung sagt darüber nichts
        string wo = nebengipfelVon ?? (z is { } e5 && e5.TryGetProperty("nebengipfel_von", out var mutter) && mutter.ValueKind == JsonValueKind.String ? mutter.GetString()! : id);
        bool abgelegen = _abgelegen.Any(a => wo.StartsWith(a, StringComparison.Ordinal) || id.StartsWith(a, StringComparison.Ordinal)), kennt = _erst.TryGetValue(id, out var erst);
        // Ein Nebengipfel in einem abgelegenen Gebirge, der noch in keiner Liste steht, gilt wie alle anderen dort als unbestiegen (P215)
        bool? frei = kennt ? erst.Frei : abgelegen && neben ? true : null;
        return new Bergangabe(id, name, hoehe, wert, szene, haupt8, neben, !abgelegen && frei != true, z is { } e4 && e4.TryGetProperty("lat", out var la) && la.ValueKind == JsonValueKind.Number ? la.GetDouble() : 45) { FreiEnde1962 = frei, Erstbestiegen = kennt ? erst.Jahr : null };
    }
}
