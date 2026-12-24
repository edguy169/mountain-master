using System.Text.Json;
using MountainMaster.Kern.Bewegung;

namespace MountainMaster.Kern.Linien;

/// <summary>Alle Zahlen aus daten/linien.json, einmal gelesen.</summary>
public sealed class Linienregeln
{
    /// <summary>Ab diesem Anteil neuer Felder ist eine Linie neu (P136).</summary>
    public readonly double NeuAb;
    public readonly double KorridorMal, KorridorPlusM, ZuSchwerMal;
    public readonly int StellenJeArt;
    public readonly double StelleM, SchwerAb, SchwerAbstand, GefahrAb, GefahrAbstand;
    public readonly int Umwege;
    public readonly double[] FensterM;
    public readonly double UmwegMal, UmMindestens, GleichBis;
    public readonly double SchwerBis, GefahrGrossAb, GefahrRuhigBis, StundenAmTag;
    public readonly double DirektWandAbM, DirektAbweichung, DirektBohrhaken, GipfelNahM, GipfelNahTiefer;
    public readonly int ErkundenLeute, ErkundenTage, Plaetze;
    public readonly double KastenM, WandAnteil;
    public readonly double EndeDarueberM, EndeUmkreisM, KurzMindestensM; public readonly int AbseilenRissBis;

    public Linienregeln(JsonElement d)
    {
        static double Z(JsonElement e, string n) => e.GetProperty(n).GetDouble();
        NeuAb = Z(d, "neu_ab_anteil");
        var l = d.GetProperty("luecke"); KorridorMal = Z(l, "korridor_mal"); KorridorPlusM = Z(l, "korridor_plus_m"); ZuSchwerMal = Z(l, "zu_schwer_mal");
        var s = d.GetProperty("stellen"); StellenJeArt = (int)Z(s, "je_art"); StelleM = Z(s, "laenge_m"); SchwerAb = Z(s, "schwer_ab"); SchwerAbstand = Z(s, "schwer_abstand"); GefahrAb = Z(s, "gefahr_ab"); GefahrAbstand = Z(s, "gefahr_abstand");
        var u = d.GetProperty("umweg"); Umwege = (int)Z(u, "hoechstens"); FensterM = Bewegungsregeln.L(u, "fenster_m"); UmwegMal = Z(u, "hoechstens_mal"); UmMindestens = Z(u, "um_mindestens"); GleichBis = Z(u, "gleich_bis");
        var m = d.GetProperty("meinung"); SchwerBis = Z(m, "schwer_bis"); GefahrGrossAb = Z(m, "gefahr_gross_ab"); GefahrRuhigBis = Z(m, "gefahr_ruhig_bis"); StundenAmTag = Z(m, "stunden_am_tag");
        var r = d.GetProperty("direttissima"); DirektWandAbM = Z(r, "wand_ab_m"); DirektAbweichung = Z(r, "abweichung_anteil"); DirektBohrhaken = Z(r, "bohrhaken_je_100_m"); GipfelNahM = Z(r, "gipfel_nah_m"); GipfelNahTiefer = Z(r, "gipfel_nah_tiefer_m");
        var n = d.GetProperty("ende"); EndeDarueberM = Z(n, "darueber_m"); EndeUmkreisM = Z(n, "umkreis_m"); AbseilenRissBis = (int)Z(n, "abseilen_riss_bis"); KurzMindestensM = Z(d.GetProperty("kurz"), "mindestens_m");
        WandAnteil = Z(d.GetProperty("wand"), "unten_oben_anteil");
        var e = d.GetProperty("erkunden"); ErkundenLeute = (int)Z(e, "leute"); ErkundenTage = (int)Z(e, "tage"); KastenM = Z(e, "kasten_m"); Plaetze = (int)Z(e, "plaetze");
    }
}
