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

    private string T(string schluessel, params (string, object)[] werte) => _kern.Texte.Hole(schluessel, werte);
    private bool Fuss => _kern.Einstellungen.Einheiten == Einstellungen.EinheitenFuss;

    /// <summary>Zahl mit den Zeichen der Sprache, 4,550 oder 4.550. Eine Null hinter dem Komma fällt weg.</summary>
    public string Zahl(double wert, int stellen = 0)
    {
        string s = Math.Abs(Math.Round(wert, stellen, MidpointRounding.AwayFromZero)).ToString("#,0." + new string('#', stellen), CultureInfo.InvariantCulture);
        s = s.Replace(",", "\u0001").Replace(".", T("seite.fmt_komma")).Replace("\u0001", T("seite.fmt_tausender"));
        return Math.Round(wert, stellen) < 0 ? "\u2212" + s : s;
    }

    /// <summary>Höhe oder Strecke, gerechnet wird immer in Metern.</summary>
    public string Meter(double meter) => Fuss ? T("seite.fmt_fuss", ("zahl", Zahl(meter / 0.3048))) : T("seite.fmt_meter", ("zahl", Zahl(meter)));

    public string Temperatur(double celsius) => Fuss ? T("seite.fmt_fahrenheit", ("zahl", Zahl(celsius * 1.8 + 32))) : T("seite.fmt_celsius", ("zahl", Zahl(celsius)));

    /// <summary>Nur Zahl und Gradzeichen, für die schmale Vorhersage.</summary>
    public string Grad(double celsius) => Zahl(Fuss ? celsius * 1.8 + 32 : celsius) + "°";

    public string Gewicht(double kg) => T("seite.fmt_kg", ("zahl", Zahl(kg, 1)));

    public string Monat(int monat) => T(Monate[monat - 1]);
    public string MonatJahr(int monat, int jahr) => T("seite.fmt_monat_jahr", ("monat", Monat(monat)), ("jahr", jahr));
}
