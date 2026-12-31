using MountainMaster.Kern.Gefahren;

namespace MountainMaster.Kern.Bewegung;

/// <summary>Welcher Text zu welchem Ergebnis gehört. Die Texte selbst stehen in spiel/texte.</summary>
public static class Bewegungstexte
{
    private static readonly string[] Gruende =
    {
        "bewegung.geht", "bewegung.kann_nicht_mehr", "bewegung.nicht_vorsichtig", "bewegung.kein_seil", "bewegung.keine_sicherung", "bewegung.keine_haken",
        "bewegung.kein_fixseil", "bewegung.nicht_gut_genug", "bewegung.zu_viel_last", "bewegung.abseilen_geht_nicht",
    };
    private static readonly string[] Allein =
    {
        "bewegung.allein_geht", "bewegung.allein_weg_suchen", "bewegung.allein_krank", "bewegung.allein_sicht", "bewegung.allein_spalten", "bewegung.allein_unbekannt",
    };
    private static readonly string[] Seile = { "bewegung.ohne_seil", "bewegung.gleichzeitig", "bewegung.gesichert" };
    private static readonly string[] Ausgaenge = { "bewegung.geschafft", "bewegung.fehlversuch", "bewegung.sturz", "bewegung.unfall", "bewegung.nicht_moeglich" };
    private static readonly string[] Unfaelle = { "gefahr.sturz", "gefahr.steinschlag", "gefahr.eisschlag", "gefahr.lawine", "gefahr.spalte", "gefahr.blitz", "gefahr.wasser", "gefahr.angriff" };
    private static readonly string[] Wege = { "gefahr.weg_mehrere", "gefahr.weg_partner", "gefahr.weg_selbst", "gefahr.weg_ausgang", "gefahr.weg_klettern" };

    public static string Schluessel(Hindernis h) => Gruende[(int)h];
    public static string Schluessel(Alleingrund g) => Allein[(int)g];
    public static string Schluessel(Seilart s) => Seile[(int)s];
    public static string Schluessel(Ausgang a) => Ausgaenge[(int)a];
    /// <summary>Ein gehaltener Sturz liest sich anders als ein Absturz.</summary>
    public static string Schluessel(Unfall u) => u.Ursache == Unfallursache.Sturz && u.Gehalten ? "gefahr.sturz_gehalten" : Unfaelle[(int)u.Ursache];
    public static string Schluessel(Spaltenweg w) => Wege[(int)w];
}
