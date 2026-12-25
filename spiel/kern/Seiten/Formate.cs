using System.Globalization;

namespace MountainMaster.Kern.Seiten;

/// <summary>Zahlen, Einheiten, Tage und Uhrzeiten als fertiger Text in der gewählten Sprache und den gewählten Einheiten (P330). Muster und Wörter stehen in den Sprachdateien.</summary>
public sealed class Formate
{
    private readonly Spielkern _kern;
    public Formate(Spielkern kern) => _kern = kern;

    private static readonly string[] Monate =
    {
        "seite.fmt_monat_1", "seite.fmt_monat_2", "seite.fmt_monat_3", "seite.fmt_monat_4", "seite.fmt_monat_5", "seite.fmt_monat_6",
        "seite.fmt_monat_7", "seite.fmt_monat_8", "seite.fmt_monat_9", "seite.fmt_monat_10", "seite.fmt_monat_11", "seite.fmt_monat_12",
    };

    private static readonly string[] Tage =
    {
        "seite.fmt_tag_so", "seite.fmt_tag_mo", "seite.fmt_tag_di", "seite.fmt_tag_mi", "seite.fmt_tag_do", "seite.fmt_tag_fr", "seite.fmt_tag_sa",
    };
    private static readonly string[] TageKurz =
    {
        "seite.fmt_kurz_so", "seite.fmt_kurz_mo", "seite.fmt_kurz_di", "seite.fmt_kurz_mi", "seite.fmt_kurz_do", "seite.fmt_kurz_fr", "seite.fmt_kurz_sa",
    };

    /// <summary>So viele Jahre früher spielt es gerade, als gerechnet wird. Nur in der Kindheit (WM-KIND), sonst 0.</summary>
    public Func<int>? JahreFrueher { get; set; }
    private DateOnly Echt(DateOnly t) => JahreFrueher?.Invoke() is > 0 and var n ? t.AddYears(-n) : t;

    private string T(string schluessel, params (string, object)[] werte) => _kern.Texte.Hole(schluessel, werte);
    private bool Fuss => _kern.Einstellungen.Einheiten == Einstellungen.EinheitenFuss;

    /// <summary>Zahl mit den Zeichen der Sprache, 4,550 oder 4.550. Eine Null hinter dem Komma fällt weg.</summary>
    public string Zahl(double wert, int stellen = 0)
    {
        double r = Math.Round(wert, stellen, MidpointRounding.AwayFromZero);   // einmal gerundet, daraus kommen Ziffern und Minus
        string s = Math.Abs(r).ToString("#,0." + new string('#', stellen), CultureInfo.InvariantCulture);
        s = s.Replace(",", "\u0001").Replace(".", T("seite.fmt_komma")).Replace("\u0001", T("seite.fmt_tausender"));
        return r < 0 ? "\u2212" + s : s;
    }

    /// <summary>Höhe oder Strecke, gerechnet wird immer in Metern.</summary>
    public string Meter(double meter) => Fuss ? T("seite.fmt_fuss", ("zahl", Zahl(meter / 0.3048))) : T("seite.fmt_meter", ("zahl", Zahl(meter)));

    /// <summary>Kilometer oder Meilen, nur die Zahl.</summary>
    public double Km(double km) => Fuss ? km / 1.609344 : km;
    public string Strecke(double km) => T(Fuss ? "seite.fmt_meilen" : "seite.fmt_km", ("zahl", Zahl(Km(km), km < 10 ? 1 : 0)));
    /// <summary>12 July 1964</summary>
    public string TagMonatJahr(DateOnly t) => T("seite.fmt_tag_monat_jahr", ("tag", t.Day), ("monat", Monat(t.Month)), ("jahr", t.Year));

    public string Temperatur(double celsius) => Fuss ? T("seite.fmt_fahrenheit", ("zahl", Zahl(celsius * 1.8 + 32))) : T("seite.fmt_celsius", ("zahl", Zahl(celsius)));

    /// <summary>Nur Zahl und Gradzeichen, für die schmale Vorhersage.</summary>
    public string Grad(double celsius) => Zahl(Fuss ? celsius * 1.8 + 32 : celsius) + "°";

    public string Gewicht(double kg) => T("seite.fmt_kg", ("zahl", Zahl(kg, 1)));

    public string Monat(int monat) => T(Monate[monat - 1]);
    public string MonatJahr(int monat, int jahr) => T("seite.fmt_monat_jahr", ("monat", Monat(monat)), ("jahr", jahr));

    /// <summary>Sunday, 12 July 1964</summary>
    public string Tag(DateOnly tag) => Echt(tag) is var t ? T("seite.fmt_tag", ("wochentag", T(Tage[(int)t.DayOfWeek])), ("tag", t.Day), ("monat", Monat(t.Month)), ("jahr", t.Year)) : "";
    /// <summary>17 July</summary>
    public string TagMonat(DateOnly t) => T("seite.fmt_tag_monat", ("tag", t.Day), ("monat", Monat(t.Month)));
    /// <summary>25 to 28 July</summary>
    public string VonBis(DateOnly von, DateOnly bis) => von.Month == bis.Month
        ? T("seite.fmt_von_bis_tag", ("von", von.Day), ("bis", TagMonat(bis)))
        : T("seite.fmt_von_bis", ("von", TagMonat(von)), ("bis", TagMonat(bis)));
    /// <summary>Mon</summary>
    public string Wochentag(DateOnly t) => T(TageKurz[(int)Echt(t).DayOfWeek]);

    /// <summary>Volle Stunde, 4 pm oder 16 Uhr. Auf Englisch zählt man bis zwölf.</summary>
    public string Uhr(int stunde)
    {
        int zahl = _kern.Texte.Sprache == Texte.Grundsprache ? (stunde + 11) % 12 + 1 : stunde;
        return T(stunde < 12 ? "seite.fmt_uhr_vormittag" : "seite.fmt_uhr_nachmittag", ("stunde", zahl));
    }
}
