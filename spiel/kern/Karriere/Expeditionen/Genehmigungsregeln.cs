using System.Globalization;
using System.Text.Json;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Karriere.Expeditionen;

/// <summary>Wie viele Teams zur selben Zeit eine Genehmigung bekommen (P185, P288).</summary>
internal enum Platzart : byte { Frei, BergUndSaison, Gebirgsgruppe, BergGleichzeitig, Abstand }
internal enum Reisezeit : byte { Keine, Fruehjahr, Sommer, Herbst, Winter }
/// <summary>Was an diesem Berg von dieser Seite aus gilt.</summary>
/// <param name="Preis">M für diese Gruppe.</param>
/// <param name="Wochen">So lange gilt sie ab dem ersten Tag des Anmarschs, 0 für eine ganze Saison.</param>
/// <param name="Fuehrer">Nur mit einem Bergführer im Team.</param>
internal sealed record Erlaubnisregel(string Land, Genehmigungsstand Stand, int VorlaufMonate, int Preis, Platzart Platz, bool Einladung, int Hoechstens, bool Gebiet, int Wochen = 0, bool Fuehrer = false, bool FesteRoute = false);

/// <summary>Wie versteckt ein Berg ist (P281, P282).</summary>
internal enum Heimlichkeit : byte { Abgelegen, Bekannt, Grenze }

// Wo man wann welche Genehmigung braucht und was sie kostet (P75, P185, P281 bis P284), aus daten/genehmigungen.json und ohne_genehmigung.json
internal sealed partial class Expeditionsregeln
{
    private sealed record Landzeile(string Land, int Von, int Bis, string Art, int Vorlauf, Platzart Platz, string Wer, string[]? Saison, int Hoechstens, bool Einladung, double NurUnter, int Wochen);
    private readonly List<Landzeile> _zeilen = new(); private readonly List<(HashSet<string> Berge, int Von, int Bis, int Monate, int JePerson, int JeTeam, int Hoechstens, int FuehrerAb)> _einzelne = new(); private readonly List<(HashSet<string> Ziele, int Von, int Bis, string NurVon)> _gesperrt = new();
    private readonly List<(HashSet<int>? Gebiete, HashSet<int>? NichtGebiete, HashSet<string>? Berge, HashSet<string>? Ausser, string Land, int Ab, int Bis, string Wer)> _zu = new();
    private readonly Dictionary<string, string> _nurSeite = new(StringComparer.Ordinal); private JsonElement _preise; private HashSet<string> _ostblock = null!; private int _ostblockBis, _saisonTage; public double EinladungAb { get; private set; } public double KriegOhneTraeger { get; private set; }
    public int AntragJahre { get; private set; } public double UmbuchenAnteil { get; private set; } public (int Ab, int Amt, int Funk) Umschreiben { get; private set; }
    private static readonly HashSet<string> Sowjetunion = new(StringComparer.Ordinal) { "Russland", "Georgien", "Kasachstan", "Kirgistan", "Kirgisistan", "Tadschikistan", "Usbekistan", "Aserbaidschan", "Armenien", "Ukraine", "Krim (bis 1991 Sowjetunion)" };

    partial void LiesGenehmigungen(Datenbestand d)
    {
        var g = d["genehmigungen"]; static int Oder(JsonElement e, string n, int sonst) => e.TryGetProperty(n, out var v) && v.ValueKind == JsonValueKind.Number ? v.GetInt32() : sonst; static HashSet<string> Namen(JsonElement e) => e.EnumerateArray().Select(x => x.GetString()!).ToHashSet(StringComparer.Ordinal); static HashSet<int> Nummern(JsonElement e) => e.EnumerateArray().Select(x => x.GetInt32()).ToHashSet();
        foreach (var r in g.GetProperty("laender").EnumerateArray()) _zeilen.Add(new(r.GetProperty("land").GetString()!, I(r, "von"), I(r, "bis"), r.GetProperty("art").GetString()!, Oder(r, "vorlauf_monate", 0), r.GetProperty("platz").GetString() switch { "team_je_berg_und_saison" => Platzart.BergUndSaison, "team_je_gebirgsgruppe" => Platzart.Gebirgsgruppe, "team_je_berg_gleichzeitig" => Platzart.BergGleichzeitig, "abstand_10_tage" => Platzart.Abstand, _ => Platzart.Frei },
            r.GetProperty("wer").GetString()!, r.GetProperty("saison") is { ValueKind: JsonValueKind.Array } s ? s.EnumerateArray().Select(x => x.GetString()!).ToArray() : null, Oder(r, "hoechstens_leute", int.MaxValue), r.GetProperty("einladung").GetBoolean(), Oder(r, "nur_unter_m", int.MaxValue), Oder(r, "gueltig_wochen", 0)));
        foreach (var e in g.GetProperty("einzelne_berge").EnumerateArray()) _einzelne.Add((Namen(e.GetProperty("berge")), I(e, "von"), I(e, "bis"), I(e, "vorlauf_monate"), I(e, "preis_je_person"), Oder(e, "preis_je_team", 0), Oder(e, "hoechstens_leute", int.MaxValue), Oder(e, "fuehrer_pflicht_ab", int.MaxValue)));
        foreach (var b in g.GetProperty("gesperrte_berge").EnumerateArray()) _gesperrt.Add((Namen(b.GetProperty("ziele")), I(b, "von"), I(b, "bis"), b.GetProperty("seite").GetString() is { } seite && seite.StartsWith("nur von ", StringComparison.Ordinal) ? seite["nur von ".Length..^" aus".Length] : ""));
        _preise = g.GetProperty("preise"); AntragJahre = I(g.GetProperty("zwei_wollen_denselben_platz"), "fruehestens_jahre_vorher"); UmbuchenAnteil = Z(d["absagen"].GetProperty("umbuchen"), "preis_anteil_der_gebuehr"); var u = g.GetProperty("umschreiben"); Umschreiben = (I(u, "ab_jahr"), I(u, "amt_tage"), I(u, "funk_tage"));
        var x = d["expeditionen"]; foreach (var z in x.GetProperty("gebiete_zu").EnumerateArray()) _zu.Add((z.TryGetProperty("gebiete", out var a) ? Nummern(a) : null, z.TryGetProperty("nicht_gebiete", out var n) ? Nummern(n) : null, z.TryGetProperty("berge", out var be) ? Namen(be) : null, z.TryGetProperty("ausser", out var au) ? Namen(au) : null, z.TryGetProperty("land", out var l) ? l.GetString()! : "", Oder(z, "ab", 0), Oder(z, "bis", 9999), z.GetProperty("wer").GetString()!));
        foreach (var s in x.GetProperty("nur_diese_seite").EnumerateObject()) if (s.Name != "annahme") _nurSeite[s.Name] = s.Value.GetString()!;
        var ddr = d["geld"].GetProperty("ddr"); (_ddr, _ddrBis) = (Namen(ddr.GetProperty("orte")), I(ddr, "bis")); var o = x.GetProperty("ostblock"); (_ostblock, _ostblockBis) = (Namen(o.GetProperty("laender")), I(o, "bis")); EinladungAb = Z(x.GetProperty("einladung_ab_ansehen"), "ab"); _saisonTage = I(x.GetProperty("grundlage_saison"), "tage"); KriegOhneTraeger = Z(x.GetProperty("krieg_ohne_traeger"), "anteil"); LiesHeimlich(d["ohne_genehmigung"]); KleinBis = Z(g.GetProperty("kleine_berge"), "hoechstens_m");
    }

    /// <summary>In dieser Jahreszeit stehen sie voraussichtlich oben.</summary>
    public Reisezeit Saison(DateOnly abreise) => abreise.AddDays(_saisonTage).Month switch { 3 or 4 or 5 => Reisezeit.Fruehjahr, 6 or 7 => Reisezeit.Sommer, 8 or 9 or 10 or 11 => Reisezeit.Herbst, _ => Reisezeit.Winter };
    private static string Kennung(Reisezeit r) => r switch { Reisezeit.Fruehjahr => "fruehjahr", Reisezeit.Sommer => "sommer", Reisezeit.Herbst => "herbst", _ => "winter" };
    /// <summary>So hieß das Land damals.</summary>
    public static string Damals(string land, int jahr) => jahr < 1990 && Sowjetunion.Contains(land) ? "Sowjetunion" : land == "Kirgisistan" ? "Kirgistan" : land.EndsWith(" disputed", StringComparison.Ordinal) ? land[..^" disputed".Length] : land;
    private HashSet<string> _ddr = null!; private int _ddrBis;
    /// <summary>Aus welchem Land er kommt, so wie es damals hieß: Bis Ende 1989 gibt es die Sowjetunion, die Tschechoslowakei und die DDR.</summary>
    public string Herkunft(Kletterer k, string deutsch, int jahr) => jahr <= _ddrBis && _ddr.Contains(k.Heimat) && deutsch == "Deutschland" ? "DDR" : jahr <= _ostblockBis && deutsch is "Tschechien" or "Slowakei" ? "Tschechoslowakei" : jahr <= _ostblockBis && deutsch == "Slowenien" ? "Jugoslawien" : Damals(deutsch, jahr);
    public bool Ostblock(string herkunft, int jahr) => jahr <= _ostblockBis && _ostblock.Contains(herkunft);

    /// <summary>Die leichteste Seite: Steht der Berg auf einer Grenze, geht man von dort, wo es am ehesten geht.</summary>
    /// <param name="herkunft">Das Land des Leiters auf Deutsch, leer für irgendjemanden aus dem Westen.</param>
    /// <param name="hochtraeger">Vier zählen bei der Gebühr wie ein Kletterer (P162).</param>
    public Erlaubnisregel Erlaubnis(Berginfo b, DateOnly tag, string herkunft, int leute, int hochtraeger = 0)
    {
        Erlaubnisregel? best = null; foreach (string l in _nurSeite.TryGetValue(b.Name, out var nur) ? new[] { nur } : b.Laender) if (VonHier(b, Damals(l, tag.Year), tag, herkunft, leute, hochtraeger) is var x && (best is null || Rang(x) < Rang(best))) best = x; return best ?? new("", Genehmigungsstand.Unnoetig, 0, 0, Platzart.Frei, false, int.MaxValue, false);
    }
    private static int Rang(Erlaubnisregel r) => r.Stand switch { Genehmigungsstand.Unnoetig => 0, Genehmigungsstand.Noetig => 1, _ => 2 };

    private Erlaubnisregel VonHier(Berginfo b, string land, DateOnly tag, string herkunft, int leute, int hochtraeger)
    {
        int jahr = tag.Year; bool eigen = herkunft == land; Erlaubnisregel So(Genehmigungsstand s, int monate = 0, int preis = 0, Platzart p = Platzart.Frei, bool einladung = false, int hoechstens = int.MaxValue, bool gebiet = false, int wochen = 0, bool fuehrer = false, bool route = false) => new(land, s, monate, preis, p, einladung, hoechstens, gebiet, wochen, fuehrer, route);
        foreach (var g in _gesperrt) if (jahr >= g.Von && jahr <= g.Bis && g.Ziele.Contains(b.Id) && (g.NurVon.Length == 0 || g.NurVon == land)) return So(Genehmigungsstand.Gesperrt);
        foreach (var z in _zu) if (jahr >= z.Ab && jahr <= z.Bis && (z.Land.Length == 0 || z.Land == land) && (z.Gebiete?.Contains(b.Gebiet) ?? true) && z.NichtGebiete?.Contains(b.Gebiet) != true && (z.Berge?.Contains(b.Name) ?? true) && z.Ausser?.Contains(b.Name) != true && Betrifft(z.Wer, eigen, herkunft, jahr)) return So(Genehmigungsstand.Gesperrt);
        // Einzelne Berge gehen vor der Regel des Landes. Wer sich am selben Tag anmelden kann, braucht dafür keinen Antrag, nur den Eintritt
        foreach (var e in _einzelne) if (jahr >= e.Von && jahr <= e.Bis && e.Berge.Contains(b.Name)) return So(e.Monate > 0 ? Genehmigungsstand.Noetig : Genehmigungsstand.Unnoetig, e.Monate, e.JeTeam + e.JePerson * leute, hoechstens: e.Hoechstens, fuehrer: jahr >= e.FuehrerAb);
        if (_zeilen.FirstOrDefault(z => z.Land == land && z.Von <= jahr && jahr <= z.Bis) is not { } r || r.Art == "keine" || !Betrifft(r.Wer, eigen, herkunft, jahr)) return So(Genehmigungsstand.Unnoetig); if (r.Art == "zu" && !(land == "China" && eigen) || b.Hoehe >= r.NurUnter) return So(Genehmigungsstand.Gesperrt); if (r.Art == "zu") return So(Genehmigungsstand.Unnoetig);
        // Die Sowjetunion schickt ihre eigenen Leute, für sie ist die Genehmigung Sache des Staates
        if (eigen && land == "Sowjetunion") return So(Genehmigungsstand.Unnoetig); if (r.Saison is { } s && !s.Contains(Kennung(Saison(tag)))) return So(Genehmigungsstand.Gesperrt);
        return So(Genehmigungsstand.Noetig, r.Vorlauf, Preis(land, b, jahr, leute + hochtraeger / 4.0), r.Platz, r.Einladung, r.Hoechstens, r.Art == "gebiet", r.Wochen, route: r.Art == "ein_berg_feste_route");
    }
    private bool Betrifft(string wer, bool eigen, string herkunft, int jahr) => wer switch { "auslaender" => !eigen, "westen" => !Ostblock(herkunft, jahr), _ => true };

    private int Preis(string land, Berginfo b, int jahr, double koepfe)
    {
        static double Jahre(JsonElement e, int jahr) { double m = 0; int best = -1; foreach (var p in e.EnumerateObject()) if (int.TryParse(p.Name, NumberStyles.Integer, CultureInfo.InvariantCulture, out int j) && j <= jahr && j > best) (best, m) = (j, p.Value.GetDouble()); return m; }
        JsonElement? L(string n) => _preise.TryGetProperty(n, out var e) ? e : null; string stufe = b.Hoehe >= 8000 ? "8000" : b.Hoehe >= 7000 ? "7000" : b.Hoehe >= 6000 ? "6000" : "darunter"; double Nach(JsonElement t, string selbst) => t.TryGetProperty(selbst, out var x) ? Jahre(x, jahr) : t.TryGetProperty(stufe, out var y) ? Jahre(y, jahr) : t.TryGetProperty("alle", out var a) ? a.ValueKind == JsonValueKind.Number ? a.GetDouble() : Jahre(a, jahr) : 0;
        double m = land switch
        {
            "Nepal" => Nach(L("Nepal")!.Value, b.Name == "Mount Everest" ? "Everest" : "-"), "Pakistan" => Nach(L("Pakistan")!.Value, b.Name == "K2" ? "K2" : "-"), "Indien" => Nach(L("Indien")!.Value, "-"), "China" => Nach(L("China ab 1980")!.Value, b.Name is "Mount Everest" or "K2" ? "Everest und K2" : "-"),
            "Bhutan" => Nach(L("Bhutan")!.Value, "-"), "Grönland" => Nach(L("Grönland")!.Value, "-"), "Afghanistan" => Nach(L("Afghanistan")!.Value, "-"), "Indonesien" => Nach(L("Indonesien")!.Value, "-"), "Russland" or "Georgien" when jahr >= 1990 => L("Russland und Georgien ab 1990")!.Value.GetProperty("alle").GetDouble(),
            "Kirgistan" or "Kasachstan" or "Tadschikistan" when jahr >= 1990 => L("Kirgistan, Kasachstan, ab 2000 Tadschikistan")!.Value.GetProperty(b.Hoehe >= 7000 ? "7000" : "sonst").GetDouble(), _ => 0,
        };
        // Bis 1999 gilt der Preis fürs ganze Team, danach in drei Ländern je angefangene Gruppe
        int je = jahr < 2000 ? 0 : land == "Nepal" ? jahr >= 2020 ? 1 : 4 : land == "Pakistan" ? 4 : land == "Indien" ? 2 : 0; return (int)Math.Round(m * (je == 0 ? 1 : Math.Ceiling(Math.Max(1, koepfe) / je - 1e-9)));
    }

    /// <summary>Was sie kosten würde, wenn das Land offen wäre. Danach richtet sich die Strafe (P284).</summary>
    public int GebuehrWennZu(Berginfo b, int jahr, int leute) => b.Laender.Max(l => Preis(Damals(l, jahr), b, Damals(l, jahr) == "China" ? Math.Max(1980, jahr) : jahr, leute));

    // ---- Ohne Genehmigung (P281 bis P284) ----------------------------------------------------------------------------------------------------------------

    private readonly Dictionary<string, int> _vorsicht = new(StringComparer.Ordinal), _versuchung = new(StringComparer.Ordinal); public int HaftTage => 60; public double KleinBis { get; private set; } private int _immer, _gross, _traum, _nichtIn3, _rivale; private int[] _schwere = null!; private double[] _erwischt = null!, _amt = null!; private double _jeExpedition, _mitTraegern, _erwischtHoechstens; public string[] ErzaehltSofort { get; private set; } = null!; public string[] SchweigtLieber { get; private set; } = null!; public int SperreJahre { get; private set; } public int SperreNochEinmal { get; private set; } public int BilanzHeimlich { get; private set; }
    private void LiesHeimlich(JsonElement o)
    {
        var w = o.GetProperty("wer_macht_es"); foreach (var p in w.GetProperty("vorsicht").EnumerateObject()) if (p.Name == "immer") _immer = p.Value.GetInt32(); else _vorsicht[p.Name] = p.Value.GetInt32();
        foreach (var p in w.GetProperty("versuchung").EnumerateObject()) { int z = p.Value.GetInt32(); switch (p.Name) { case "gross": _gross = z; break; case "traum": _traum = z; break; case "erlaubt_geht_es_in_3_jahren_nicht": _nichtIn3 = z; break; case "ein_anderer_will_dasselbe": _rivale = z; break; default: _versuchung[p.Name] = z; break; } }
        string[] arten = { "klein und abgelegen", "bekannter berg", "gesperrte grenze" }; _schwere = arten.Select(a => I(w.GetProperty("schwere"), a)).ToArray(); var e = o.GetProperty("erwischt_am_berg"); _erwischt = arten.Select(a => Z(e, a)).ToArray(); (_jeExpedition, _mitTraegern, _erwischtHoechstens) = (Z(e, "je_weitere_expedition_am_berg"), Z(e, "traeger_oder_hochtraeger_dabei"), Z(e, "hoechstens"));
        var da = o.GetProperty("danach"); _amt = arten.Select(a => Z(da.GetProperty("erzaehlt").GetProperty("amt_greift_durch"), a)).ToArray(); var er = da.GetProperty("wer_erzaehlt"); static string[] Woerter(JsonElement x) => x.EnumerateArray().Select(y => y.GetString()!.ToLowerInvariant()).ToArray(); (ErzaehltSofort, SchweigtLieber) = (Woerter(er.GetProperty("sofort")), Woerter(er.GetProperty("schweigt"))); var s = o.GetProperty("strafe"); (SperreJahre, SperreNochEinmal, BilanzHeimlich) = (I(s, "sperre_jahre"), I(s, "noch_einmal"), I(s, "bilanz_des_leiters"));
    }
    /// <summary>Er macht es, wenn die Versuchung größer ist als seine Vorsicht und die Schwere zusammen. Gewürfelt wird nicht.</summary>
    public bool Heimlich(Func<string, bool> hat, bool gross, bool traum, Heimlichkeit wo, bool nichtErlaubt, bool rivale)
    {
        int v = _immer + _schwere[(int)wo], t = traum ? _traum : gross ? _gross : 0; foreach (var (n, z) in _vorsicht) if (hat(n)) v += z; foreach (var (n, z) in _versuchung) if (hat(n)) t += z; if (nichtErlaubt && (gross || traum)) t += _nichtIn3; if (rivale) t += _rivale; return t > v;
    }
    public double Erwischt(Heimlichkeit wo, int andere, bool traeger) => Math.Min(_erwischtHoechstens, _erwischt[(int)wo] + andere * _jeExpedition + (traeger ? _mitTraegern : 0));
    public double AmtGreiftDurch(Heimlichkeit wo) => _amt[(int)wo];
    /// <summary>Bis 1977 so viel wie die Gebühr, danach das Doppelte.</summary>
    public static int Geldstrafe(int gebuehr, int jahr) => gebuehr * (jahr >= 1978 ? 2 : 1);
}
