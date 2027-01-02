using System.Collections;
using MountainMaster.Kern;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Karriere;
using MountainMaster.Tests.Karriere.Fix11;
using static MountainMaster.Tests.Karriere.Fix11.Innen;

namespace MountainMaster.Tests.Karriere.Beheben;

/// <summary>WM-LÜCKEN Teil C und WM-FUNDE Zeile 4: Ziele aussuchen und umplanen (V F7, V F8, K B27, C8, C18 bis C21).</summary>
public static class FundePlanTests
{
    private const string Eiger = "OBJ_ALPS_BERNESE_ALPS_EIGER", Matterhorn = "OBJ_ALPS_PENNINE_ALPS_VALAIS_ALPS_MATTERHORN";
    private static object? Beste(Karrierewelt k, int wer, string berg, Zielgewicht g) => Rufe(k.Planung, "BesteRoute", wer, berg, g, null, 0, false);
    private static string Route(object? x) => x is null ? "" : Feld<string>(x, "Route");
    private static void Tour(Karrierewelt k, int wer, string ziel, string route, bool oben, int vorTagen) { var l = Feld<IList>(k.Ruhm, "_touren"); var t = new Toureintrag(k.Heute.AddDays(-vorTagen), ziel, route, wer, oben ? new[] { wer } : Array.Empty<int>(), oben ? Array.Empty<int>() : new[] { wer }, Array.Empty<int>(), oben ? Tourausgang.Oben : Tourausgang.Umgekehrt, 1, false, false, false, false, false, 2000, 8, 1); Rufe(k.Ruhm, "MerkeTour", t); }

    [Pruefung]
    public static void F7_am_Matterhorn_geht_er_zuerst_den_Weg_den_er_kann()
    {
        var k = Griffe.Welt(421); int w = k.Freie(1, x => !k.Ruhm.TourenVon(x).Any())[0]; var kl = k.Bestand[w].Kletterer; kl[Faehigkeit.Fels] = 4; kl[Faehigkeit.Eis] = 5; kl[Faehigkeit.Hoehe] = 5; var oben = Feld<List<string>>(Feld<IDictionary>(k.Planung, "_kopf")[w]!, "Oben"); oben.Remove(Matterhorn); var x = Beste(k, w, Matterhorn, Zielgewicht.Normal); var r = k.Fern.Routen(Matterhorn).First(y => y.Id == Route(x)); Console.WriteLine($"  {r.Name} Fels {r.Fels} Eis {r.Eis}"); Ist.Wahr(r.Fels <= 4, "keine Stelle über seinem Können");
        // Wer schon oben war, sucht sich etwas Schwereres
        oben.Add(Matterhorn); double Gefallen(string nr) => (double)Feld<double>(Rufe(k.Planung, "BesteRoute", w, Matterhorn, Zielgewicht.Normal, null, 0, false)!, "Gefallen"); Ist.Wahr(Gefallen("") > 0, "und findet etwas");
    }

    [Pruefung]
    public static void F8_dieselbe_Tour_macht_Pause()
    {
        var k = Griffe.Welt(422); int w = k.Freie(1, x => !k.Ruhm.TourenVon(x).Any())[0]; foreach (var f in Enum.GetValues<Faehigkeit>()) k.Bestand[w].Kletterer[f] = 6; string r = Route(Beste(k, w, Eiger, Zielgewicht.Normal)); Ist.Wahr(r.Length > 0, "eine Route gefällt ihm"); double vorher = Feld<double>(Beste(k, w, Eiger, Zielgewicht.Normal)!, "Gefallen");
        Tour(k, w, Eiger, r, false, 20); Ist.Gleich(r, Route(Beste(k, w, Eiger, Zielgewicht.Normal)), "nach einem Fehlschlag versucht er es wieder"); Tour(k, w, Eiger, r, false, 10); Ist.Wahr(Route(Beste(k, w, Eiger, Zielgewicht.Normal)) != r, "nach zweien nicht mehr");
        int z = k.Freie(4, x => !k.Ruhm.TourenVon(x).Any() && x != w)[0]; foreach (var f in Enum.GetValues<Faehigkeit>()) k.Bestand[z].Kletterer[f] = 6; r = Route(Beste(k, z, Eiger, Zielgewicht.Normal)); vorher = Feld<double>(Beste(k, z, Eiger, Zielgewicht.Normal)!, "Gefallen"); Tour(k, z, Eiger, r, true, 10); var danach = Beste(k, z, Eiger, Zielgewicht.Normal); Ist.Wahr(Route(danach) != r || Feld<double>(danach!, "Gefallen") < vorher / 2, "nach dem Erfolg reizt es ihn kaum noch");
    }

    [Pruefung]
    public static void B27_geht_beides_verschiebt_er_das_Kleinere()
    {
        var k = Griffe.Welt(423, 150); while (k.Heute.Month != 5) { k.Weiter(1); foreach (var q in k.Fragen.Offen.ToArray()) k.Fragen.Beantworte(q.Nr, q.OhneAntwort); } var l = k.Bestand.Alle.Where(p => p.Art == Personenart.Kletterer && p.Lebt && p.Nummer != k.Spieler && !k.ImKader(p.Nummer) && k.Fahrten.Laufende(p.Nummer) is null && k.Leute.KannKlettern(p.Nummer) && k.Beziehungen.Kinder(p.Nummer) == 0 && !k.Beziehungen.HatPartner(p.Nummer) && k.Planung.Bedeutung(p.Nummer) == Bedeutung.Lebensinhalt).Select(p => p.Nummer).Take(2).ToArray(); int wer = l[0]; var alt = k.Fahrt(Eiger, 30, 4, Fahrtart.Tour, wer, wer, l[1]); var von = alt.Abreise; var bis = von.AddDays(10);
        var neu = (DateOnly?)Rufe(k.Planung, "GehtBeides", wer, alt, (DateOnly?)bis); Console.WriteLine($"  statt {von} am {neu}"); Ist.Wahr(neu > bis, "sie passt danach"); Feld<Dictionary<(int, int), DateOnly>>(k.Planung, "_rueckt")[(wer, alt.Nr)] = neu!.Value; Tue(k, k.Planung, "SpringtAb", wer, alt); Ist.Gleich(Fahrtstand.Geplant, alt.Stand, "nichts fällt aus"); Ist.Gleich(neu, alt.Abreise, "sie rückt nach hinten"); Ist.Wahr(alt.Leute.Contains(l[1]), "und der andere ist noch dabei");
        Ist.Gleich(null, (DateOnly?)Rufe(k.Planung, "GehtBeides", l[1], alt, (DateOnly?)alt.Rueckkehr), "eine fremde Tour verschiebt er nicht");
    }

    [Pruefung]
    public static void C18_aus_hundert_neuen_Routen_werden_weniger()
    {
        var k = Griffe.Welt(424); int w = k.Freie(1, x => !k.Ruhm.ChronikVon(x).Any())[0]; var kopf = Feld<IDictionary>(k.Planung, "_kopf")[w]!; Setze(kopf, "Stufe", 10); int Zahl() => Feld<int>(Rufe(k.Planung, "Fasse", w, kopf, Rufe(Feld<object>(k.Planung, "R"), "Ziel", 39), "")!, "Zahl"); Ist.Gleich(25, Zahl(), "ohne eine eigene neue Route, auch wenn er schwer klettert"); for (int i = 0; i < 13; i++) Rufe(k.Ruhm, "MerkeEintrag", new Chronikeintrag(k.Heute, Chronikart.NeueRoute, Eiger, "probe" + i, new[] { w })); Ist.Gleich(50, Zahl(), "mit 13"); for (int i = 13; i < 30; i++) Rufe(k.Ruhm, "MerkeEintrag", new Chronikeintrag(k.Heute, Chronikart.NeueRoute, Eiger, "probe" + i, new[] { w })); Ist.Gleich(100, Zahl(), "mit 30");
    }

    [Pruefung]
    public static void C19_nach_der_ersten_neuen_Route_achtet_der_Spieler_auf_neue_Linien()
    {
        var k = Griffe.Welt(425); int ich = k.Spieler; var e = k.Kern.Eigenschaften.Finde("NEW_ROUTES")!; k.Bestand[ich].Kletterer.Eigenschaften.Remove(e.Nr); var vorher = Kern.Welt.Blick.Von(k.Bestand[ich].Kletterer, k.Kern.Eigenschaften).Neugier; Ist.Gleich(Kern.Welt.Neugier.Andere, vorher, "vorher nicht");
        Tue(k, k.Ruhm, "Melde", new RekordGeschafft(new Chronikeintrag(k.Heute, Chronikart.NeueRoute, Eiger, "probe", new[] { ich }))); Ist.Wahr(Kern.Welt.Blick.Von(k.Bestand[ich].Kletterer, k.Kern.Eigenschaften).Neugier != Kern.Welt.Neugier.Andere, "jetzt schon"); Ist.Wahr(k.Tagebuch().Contains("karriere_planung.mag_neue_routen"), "und es steht da");
    }

    [Pruefung]
    public static void C20_wer_Gefahren_schlecht_erkennt_haelt_eine_neue_Linie_fuer_sicherer()
    {
        var k = Griffe.Welt(426); int w = k.Freie(1)[0]; var kopf = Feld<IDictionary>(k.Planung, "_kopf")[w]!; object Sieht(byte risiko) { k.Bestand[w].Kletterer[Faehigkeit.Risiko] = risiko; var m = k.Planung.GetType().GetMethod("Sieht", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!; return m.Invoke(k.Planung, new[] { w, kopf, Rufe(k.Planung, "Wesen", w), Rufe(k.Planung, "Kraefte", w) })!; } Ist.Wahr(Feld<double>(Sieht(3), "SiehtGefahr") is > .45 and < .55, "mit 3 die Hälfte"); Ist.Gleich(1.0, Feld<double>(Sieht(10), "SiehtGefahr"), "mit 10 alles");
    }
}
