using System.Text.Json;

namespace MountainMaster.Kern.Welt;

/// <summary>Was auf dem Berg abgegangen ist (P179, "Wo gerade etwas abging").</summary>
public enum Abgang { Lawine, Serac, Steinschlag, Spalte }

/// <summary>Woher jemand Griffe und Risse sieht (P224).</summary>
public enum Sehweise { Bild, Fernglas, Daneben }

/// <summary>Alle Zahlen zum Wissen aus daten/wissen_und_wege.json und daten/wissen_lernen.json, einmal gelesen.</summary>
public sealed class Wissensregeln
{
    public double[] SpanneSchwierigkeit { get; }
    public double[] SpanneGefahr { get; }
    public double AnnahmeSchwer { get; }
    public double AnnahmeGefahr { get; }
    public double ZuSchwerAb { get; }
    public double AndereLinieAufschlag { get; }
    public double SpurStundenMal { get; }
    public double ErkundenTage { get; }
    public double WegbauTageJeStunde { get; }
    public double LastenTageJeLager { get; }
    public double GipfelgangTageExtra { get; }
    public double SucheFelderJeStunde { get; }
    public double SucheUmkreisMJeTag { get; }
    public double SichtHoechstensM { get; }
    public double GefahrVomBild { get; }
    public double GefahrNah { get; }
    public double GefahrOhneFernglas { get; }
    public double GefahrMitFernglas { get; }

    private readonly double _grauVorsichtig, _grauNormal, _grauAbenteuer, _gefWaghalsig, _gefNormal, _gefVorsichtig;
    private readonly (double Zuschlag, int Tage)[] _abgang;
    private readonly Dictionary<string, double> _sucheSicht, _vermisst;
    private readonly double[] _nebenbei;
    private readonly Tabelle _risiko, _orientierungMal, _risikoMal, _nachSteilheit;
    private readonly (int Ab, int Daneben)[] _zuschauen;
    private readonly int _griffeAb;
    private readonly HashSet<string> _formen;
    private readonly int[] _sichtbarBisHaken;
    private readonly Dictionary<string, double> _ohneRiss;

    /// <summary>Vom Hörensagen wird eine Schätzung nie enger als das, und wem man nichts Passendes glaubt, dem ab so viel Vertrauen doch (P238).</summary>
    public double EngsteVomHoerensagen { get; } = 1;
    public double GlaubtAbVertrauen { get; } = 50;

    public Wissensregeln(JsonElement wege, JsonElement lernen, JsonElement? erzaehlen = null)
    {
        if (erzaehlen?.GetProperty("spanne") is { } sp) { EngsteVomHoerensagen = sp.GetProperty("engste_vom_hoerensagen").GetDouble(); GlaubtAbVertrauen = sp.GetProperty("passt_nichts_zusammen").GetProperty("glaubt_ihm_ab_vertrauen").GetDouble(); }
        static double[] Stufen(JsonElement e) => new[] { 0, Zahl(e, "1"), Zahl(e, "2"), Zahl(e, "3") };
        SpanneSchwierigkeit = Stufen(wege.GetProperty("spanne_schwierigkeit"));
        SpanneGefahr = Stufen(wege.GetProperty("spanne_gefahr"));
        AnnahmeSchwer = Zahl(wege.GetProperty("grau_annahme"), "schwer"); AnnahmeGefahr = Zahl(wege.GetProperty("grau_annahme"), "gefahr");
        ZuSchwerAb = Zahl(wege, "zu_schwer_ab"); AndereLinieAufschlag = Zahl(wege, "andere_linie_aufschlag"); SpurStundenMal = Zahl(wege, "spur_stunden_mal");
        ErkundenTage = Zahl(wege, "erkunden_tage"); WegbauTageJeStunde = Zahl(wege, "wegbau_tage_je_stunde"); LastenTageJeLager = Zahl(wege, "lasten_tage_je_lager");
        GipfelgangTageExtra = Zahl(wege, "gipfelgang_tage_extra"); SucheFelderJeStunde = Zahl(wege, "suche_felder_je_stunde"); SucheUmkreisMJeTag = Zahl(wege, "suche_umkreis_m_je_tag");
        var g = wege.GetProperty("grau_hoechstens");
        _grauVorsichtig = Zahl(g, "vorsichtig"); _grauNormal = Zahl(g, "normal"); _grauAbenteuer = Zahl(g, "abenteuerlustig");
        g = wege.GetProperty("gewicht_gefahr");
        _gefWaghalsig = Zahl(g, "waghalsig"); _gefNormal = Zahl(g, "normal"); _gefVorsichtig = Zahl(g, "vorsichtig");
        g = wege.GetProperty("nach_abgang");
        _abgang = new[] { "lawine", "serac", "steinschlag", "spalte" }.Select(n => (g.GetProperty(n)[0].GetDouble(), g.GetProperty(n)[1].GetInt32())).ToArray();
        _sucheSicht = Woerter(wege.GetProperty("suche_sicht"));
        _vermisst = Woerter(wege.GetProperty("vermisst_ort"));

        SichtHoechstensM = Zahl(lernen, "sicht_hoechstens_m");
        var n = lernen.GetProperty("nebenbei_schwierigkeit");
        _nebenbei = new[] { Zahl(n, "andere"), Zahl(n, "mag_neue_routen"), Zahl(n, "sucher") };
        n = lernen.GetProperty("nebenbei_gefahr");
        GefahrNah = Zahl(n, "nah_bis_300_m"); GefahrOhneFernglas = Zahl(n, "ohne_fernglas"); GefahrMitFernglas = Zahl(n, "mit_fernglas");
        GefahrVomBild = Zahl(lernen.GetProperty("bild"), "gefahr_erkennen");
        _risiko = new Tabelle(lernen.GetProperty("risikoeinschaetzung"));
        _orientierungMal = new Tabelle(lernen.GetProperty("orientierung_spanne_mal"));
        _risikoMal = new Tabelle(lernen.GetProperty("risiko_spanne_mal"));
        _zuschauen = lernen.GetProperty("zuschauen_tage").EnumerateObject().Where(p => p.Name != "_").Select(p => (int.Parse(p.Name, System.Globalization.CultureInfo.InvariantCulture), p.Value.GetInt32())).OrderBy(x => x.Item1).ToArray();
        var gr = lernen.GetProperty("griffe");
        _griffeAb = gr.GetProperty("ab_wert").GetInt32();
        _formen = gr.GetProperty("formen").EnumerateArray().Select(e => e.GetString()!).ToHashSet(StringComparer.Ordinal);
        var s = gr.GetProperty("sichtbar_bis_haken");
        _sichtbarBisHaken = new[] { s.GetProperty("bild").GetInt32(), s.GetProperty("fernglas").GetInt32(), s.GetProperty("daneben").GetInt32() };
        _nachSteilheit = new Tabelle(gr.GetProperty("nach_steilheit"));
        _ohneRiss = Woerter(gr.GetProperty("ohne_sichtbaren_riss"));
    }

    private static double Zahl(JsonElement e, string name) => e.GetProperty(name).GetDouble();
    private static Dictionary<string, double> Woerter(JsonElement e) =>
        e.EnumerateObject().Where(p => p.Value.ValueKind == JsonValueKind.Number).ToDictionary(p => p.Name, p => p.Value.GetDouble(), StringComparer.Ordinal);

    /// <summary>So viel Unbekanntes nimmt er auf einer Linie hin (P168).</summary>
    public double GrauHoechstens(Blick b) => b.Hat(Zug.Vorsichtig) ? _grauVorsichtig : b.Hat(Zug.Abenteuerlustig) ? _grauAbenteuer : _grauNormal;
    /// <summary>Wie viel Umweg ihm weniger Gefahr wert ist.</summary>
    public double GewichtGefahr(Blick b) => b.Hat(Zug.Waghalsig) ? _gefWaghalsig : b.Hat(Zug.Vorsichtig) ? _gefVorsichtig : _gefNormal;
    public (double Zuschlag, int Tage) NachAbgang(Abgang a) => _abgang[(int)a];
    public double SucheSicht(string wetter) => _sucheSicht[wetter];
    public double VermisstOrt(string was) => _vermisst[was];

    /// <summary>Anteil der sichtbaren Felder, von denen er im Vorbeigehen die Schwierigkeit mitnimmt.</summary>
    public double Nebenbei(Neugier n) => _nebenbei[(int)n];
    /// <summary>Wie viele Gefahrenstellen er erkennt, wenn er sie gut sehen kann (P104).</summary>
    public double Erkennt(double risiko) => _risiko[risiko];

    /// <summary>
    /// So weit liegt er bei der Schwierigkeit höchstens daneben. Vom Bild hängt es an der Orientierung, mit dem Fernglas ist es für alle gleich (P221).
    /// </summary>
    public double Spanne(int stufe, double orientierung) => SpanneSchwierigkeit[stufe] * (stufe == 1 ? _orientierungMal[orientierung] : 1);
    /// <summary>So viele Stufen liegt er höchstens daneben, wie oft etwas kommt, mit Risikoeinschätzung (P221).</summary>
    public double SpanneHaeufigkeit(int stufe, double risiko) => SpanneGefahr[stufe] * _risikoMal[risiko];

    /// <summary>Länger zuschauen bringt nichts Neues.</summary>
    public int ZuschauenBis => _zuschauen[^1].Ab;
    /// <summary>Nach so vielen Tagen Zuschauen liegt er höchstens so viele Stufen daneben.</summary>
    public int Zuschauen(int tage)
    {
        int r = _zuschauen[0].Daneben;
        foreach (var (ab, d) in _zuschauen) if (tage >= ab) r = d;
        return r;
    }

    /// <summary>Sieht man von hier, ob es Griffe gibt (P224)?</summary>
    public bool SiehtGriffe(string form, int haken, Sehweise woher) => woher == Sehweise.Daneben || (_formen.Contains(form) && haken > 0 && haken <= _sichtbarBisHaken[(int)woher]);

    /// <summary>Mitte der Schätzung. Leichtes und Sichtbares liegt um den wahren Wert, Schweres ohne sichtbaren Riss schätzt man nur nach Steilheit und Form (P224).</summary>
    public double SchaetztSchwere(int wert, double steil, string form, int haken, Sehweise woher)
    {
        if (wert < _griffeAb || SiehtGriffe(form, haken, woher)) return wert;
        return Math.Min(10.0, _nachSteilheit[steil] + (_ohneRiss.TryGetValue(form, out double z) ? z : _ohneRiss["sonst"]));
    }
}
