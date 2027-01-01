using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Geld;
using MountainMaster.Kern.Karriere.Planung;
using MountainMaster.Kern.Karriere.Platzhalter;
using MountainMaster.Tests.Karriere.Geld;

namespace MountainMaster.Tests.Karriere.Planung;

/// <summary>Was einer überhaupt klettert (P350): nicht jeder hat auf alles Lust, auch wenn er es könnte und bezahlen kann.</summary>
public static class PlanungArtTests
{
    private const string Everest = Geldprobe.Everest, ElCapitan = "OBJ_NORTH_AMERICA_WESTERN_CORDILLERA_SIERRA_NEVADA_EL_CAPITAN";
    private static DateOnly T(int j, int m, int t) => new(j, m, t);
    private sealed class Fragt : SeitenPlatzhalter { public override int Version => 1; public override bool FragtSpieler => true; public override bool SpieltAmBerg => false; }
    private static Kletterer Mensch(Spielkern kern, Schwerpunkt s, string land, string ort, int fels, int eis, int hoehe, params string[] wesen)
    {
        var x = Geldprobe.Mensch(kern, land, ort, 28, wesen); for (int i = 0; i < 10; i++) x.Koennen[i] = 8; x[Faehigkeit.Fels] = (byte)fels; x[Faehigkeit.Eis] = (byte)eis; x[Faehigkeit.Hoehe] = (byte)hoehe; x.Schwerpunkt = s; return x;
    }
    private static int Dazu(Karrierewelt k, Schwerpunkt s, string land, string ort, int fels, int eis, int hoehe, params string[] wesen) { var x = Mensch(k.Kern, s, land, ort, fels, eis, hoehe, wesen); k.Bestand.Nimm(x); ((Geldthema)k.Geld).BeginneMit(x.Nummer, Berufe.Reich, 900000); return x.Nummer; }
    private static double Hoch(Karrierewelt k, string ziel) => k.Regeln.Berge.Finde(ziel)?.Hoehe ?? 0;
    private static bool Wand(Karrierewelt k, string ziel, string route) => k.Fern.Routen(ziel).Any(r => r.Id == route && r.Fels >= 6 && r.Hoehenmeter >= 500);

    [Pruefung]
    public static void Ob_ein_Ziel_zu_ihm_passt_wie_in_der_Tabelle()
    {
        var kern = KletterHilfe.Neu(); var r = Planungsregeln.Von(kern.Karriereregeln, kern.Eigenschaften); void P(double soll, Schwerpunkt s, string? w, double hoehe, bool wand, bool eis, string was) => Ist.Gleich(soll, r.PasstZu(r.Art(w is null ? 0 : r.Wort(w), s), hoehe, wand, eis), was); var (alles, fels, hoch) = (Schwerpunkt.Allrounder, Schwerpunkt.FelsBigWall, Schwerpunkt.Hoehe);
        P(1, hoch, null, 8849, false, true, "Talent Höhe am Everest"); P(1, alles, "mag große höhe", 8849, false, true, "mag große Höhe"); P(1, alles, "mag himalaya", 6100, false, true, "mag den Himalaya"); P(0, alles, null, 6000, false, true, "wer beides nicht hat"); P(0, fels, null, 8849, false, true, "Felstalent am Everest"); P(1, fels, null, 5999, false, true, "unter 6.000 m ist es alpin");
        P(1, fels, null, 2307, true, false, "Felstalent am El Capitan"); P(1, alles, "mag bigwall", 2307, true, false, "mag Bigwall"); P(1, alles, "felskletterer", 2307, true, false, "Felskletterer"); P(1, alles, "nur fels", 2307, true, false, "nur Fels"); P(0, hoch, null, 2307, true, false, "Höhentalent am El Capitan");
        P(.5, fels, null, 6286, true, false, "Trango, nur Fels"); P(.5, hoch, null, 6286, true, false, "Trango, nur Höhe"); P(1, fels, "mag große höhe", 6286, true, false, "Trango, beides"); P(0, alles, null, 6286, true, false, "Trango, keins von beiden"); P(0, alles, "nur fels", 4000, false, true, "nur Fels nimmt kein Eis"); P(1, alles, "nur fels", 4000, false, false, "nur Fels nimmt reinen Fels"); P(1, fels, null, 4000, false, true, "alle anderen klettern alpin alles");
    }

    [Pruefung]
    public static void Keiner_plant_von_sich_aus_etwas_Grosses_in_fremder_Art()
    {
        var k = Weltprobe.Neu(120); var fels = new List<int>(); var hoch = new List<int>(); for (int i = 0; i < 12; i++) { fels.Add(Dazu(k, Schwerpunkt.FelsBigWall, "GERMAN", "München", 9, 8, 9, "mag neue Routen", "mag berühmte Ziele", "ehrgeizig")); hoch.Add(Dazu(k, Schwerpunkt.Hoehe, "GERMAN", "München", 9, 8, 9, "mag neue Routen", "mag berühmte Ziele", "ehrgeizig")); }
        int traum = Dazu(k, Schwerpunkt.FelsBigWall, "GERMAN", "München", 9, 8, 9, "ehrgeizig"); k.Planung.SetzeTraum(traum, new Vorsatz(1, Everest)); foreach (int f in fels) k.Planung.SetzeTraum(f, null);
        var falsch = new List<string>(); int hohe = 0, touren = 0, felsprojekte = 0; bool zumTraum = false; void Sieh(int w)
        {
            foreach (var v in k.Planung.Jahresplan(w)) { zumTraum |= w == traum && Hoch(k, v.Ziel) >= 6000; if (fels.Contains(w) && v.Art == Vorhabenart.Projekt) felsprojekte++; if (hoch.Contains(w) && Hoch(k, v.Ziel) >= 6000) hohe++; if (v.Ziel.Length == 0) continue; bool traumhoch = k.Planung.Lebenstraum(w) is { } t && (t.Berg.Length == 0 || Hoch(k, t.Berg) >= 6000);
                if (fels.Contains(w) && Hoch(k, v.Ziel) >= 8000 && !traumhoch) falsch.Add($"Fels {v.Art} {v.Ziel}"); if (hoch.Contains(w) && v.Art is Vorhabenart.Projekt && v.Ziel == ElCapitan && Wand(k, v.Ziel, v.Route)) falsch.Add($"Höhe {v.Art} {v.Route}"); }
            if (hoch.Contains(w)) foreach (var m in k.Planung.Merkliste(w)) if (m.Ziel == ElCapitan && Wand(k, m.Ziel, m.Route)) falsch.Add("Merkliste " + m.Route);
        }
        k.Verteiler.Hoere<FahrtBeginnt>("pruefung", m => { if (fels.Contains(m.Fahrt.Leiter) || hoch.Contains(m.Fahrt.Leiter)) touren++; }); for (var bis = T(1963, 2, 1); bis < T(1966, 1, 1); bis = bis.AddMonths(1)) { Weltprobe.Laufe(k, bis); foreach (int w in fels.Concat(hoch).Append(traum)) if (k.Bestand.Lebt(w)) Sieh(w); }
        Console.WriteLine($"  Felskletterer mit {felsprojekte} Projekten, Höhenbergsteiger {hohe} mal über 6.000 m, {touren} Fahrten in drei Jahren"); Ist.Wahr(falsch.Count == 0, string.Join(", ", falsch.Distinct().Take(5))); Ist.Wahr(felsprojekte > 0 && hohe > 0 && touren > 24 * 3 * 2, "jeder findet genug in seiner Art"); Ist.Wahr(zumTraum, "wer vom Everest träumt, plant auch dort");
    }

    [Pruefung]
    public static void Grosse_Waende_in_grosser_Hoehe_verlangen_Koennen_in_beidem()
    {
        var k = Weltprobe.Neu(40); var ziele = k.Regeln.Berge.Alle.Where(b => b.Hoehe is >= 6000 and < 7000 && k.Fern.HatBlatt(b.Id)).SelectMany(b => k.Fern.Routen(b.Id).Where(r => r.Bekannt && r.Fels is >= 6 and <= 8 && r.Hoehenmeter >= 500).Select(r => (b.Id, Route: r.Id))).ToArray(); Console.WriteLine($"  {ziele.Length} bekannte große Wände ab 6.000 m"); if (ziele.Length == 0) { ziele = k.Regeln.Berge.Alle.Where(b => b.Hoehe is >= 6000 and < 7000 && k.Fern.HatBlatt(b.Id)).SelectMany(b => k.Fern.Routen(b.Id).Where(r => r.Fels is >= 6 and <= 8 && r.Hoehenmeter >= 500).Select(r => (b.Id, Route: r.Id))).ToArray(); }
        Ist.Wahr(ziele.Length > 0, "es gibt solche Wände"); int Geht(Schwerpunkt s, int fels, int eis, int hoehe) { int w = Dazu(k, s, "GERMAN", "München", fels, eis, hoehe, "waghalsig"); return ziele.Take(10).Count(z => (k.Planung.Auskunft(w, z.Id, z.Route, T(1964, 5, 1), 4)!.Fehlt & Fehlt.Koennen) == 0); }
        int beide = Geht(Schwerpunkt.FelsBigWall, 10, 10, 10), hoehenmann = Geht(Schwerpunkt.Hoehe, 10, 10, 10), ohneHoehe = Geht(Schwerpunkt.FelsBigWall, 10, 10, 1), ohneFels = Geht(Schwerpunkt.Hoehe, 2, 10, 10); Console.WriteLine($"  Können in beidem {beide} und {hoehenmann}, ohne Höhe {ohneHoehe}, ohne Fels {ohneFels}"); Ist.Wahr(beide > 0 && beide == hoehenmann, "wer beides kann, darf, egal was ihm liegt"); Ist.Wahr(ohneHoehe == 0 && ohneFels == 0, "wem eins fehlt, der kann es nicht");
    }

    [Pruefung]
    public static void Hoehe_allein_ist_kein_Schritt_nach_oben()
    {
        var k = Weltprobe.Neu(40); int fels = Dazu(k, Schwerpunkt.FelsBigWall, "GERMAN", "München", 6, 5, 2), hoch = Dazu(k, Schwerpunkt.Hoehe, "GERMAN", "München", 6, 5, 2), traum = Dazu(k, Schwerpunkt.FelsBigWall, "GERMAN", "München", 6, 5, 2); foreach (int w in new[] { fels, hoch }) k.Planung.SetzeTraum(w, null); k.Planung.SetzeTraum(traum, new Vorsatz(1, Everest));
        int a = k.Planung.WieGross(fels, Everest).Schritte, b = k.Planung.WieGross(hoch, Everest).Schritte, c = k.Planung.WieGross(traum, Everest).Schritte; Ist.Wahr(a < b && b == c, $"Schritte zum Everest: Fels {a}, Höhe {b}, Fels mit dem Everest als Traum {c}");
    }

    [Pruefung]
    public static void Eine_Einladung_in_fremde_Art_zaehlt_als_etwas_das_er_nicht_mag()       // P298
    {
        var k = Weltprobe.Neu(40); int fragt = Dazu(k, Schwerpunkt.Hoehe, "GERMAN", "München", 9, 9, 9), fels = Dazu(k, Schwerpunkt.FelsBigWall, "GERMAN", "München", 9, 9, 9, "mag berühmte Ziele", "mag angesehene Ziele", "waghalsig"), hoch = Dazu(k, Schwerpunkt.Hoehe, "GERMAN", "München", 9, 9, 9, "mag berühmte Ziele", "mag angesehene Ziele", "waghalsig"); foreach (int w in new[] { fels, hoch }) { k.Beziehungen.LerntKennen(fragt, w, Kennenlernort.Klettergarten); k.Planung.SetzeTraum(w, null); }
        int ja = 0, felsJa = 0; foreach (var berg in k.Regeln.Berge.Alle.Where(x => x.Hoehe >= 6000 && k.Fern.HatBlatt(x.Id))) { var l = k.Planung.WerKaemeMit(fragt, berg.Id, "", T(1965, 7, 1), T(1965, 9, 1)); var (a, b) = (l.First(m => m.Wer == fels), l.First(m => m.Wer == hoch)); if (b is not { Ja: true, Grund: Jagrund.Mag }) continue; ja++; Ist.Wahr(a.Grund != Jagrund.Mag || Wand(k, berg.Id, k.Fern.Routen(berg.Id).Where(r => r.Bekannt).MinBy(r => Math.Max(r.Fels, r.Eis))!.Id), "der Felskletterer mag das nicht: " + berg.Name); if (a.Ja) felsJa++; }
        Console.WriteLine($"  Der Höhenbergsteiger kommt bei {ja} Bergen mit, weil er sie mag, der Felskletterer bei {felsJa} davon"); Ist.Wahr(ja > 3 && felsJa < ja, "der Höhenbergsteiger hat Lust, der Felskletterer seltener");
    }

    [Pruefung]
    public static void Dem_Spieler_schlaegt_seine_Figur_vor_was_passt_und_verbietet_nichts()
    {
        var kern = KletterHilfe.Neu(3); kern.Texte.WaehleSprache("de"); var x = Mensch(kern, Schwerpunkt.FelsBigWall, "GERMAN", "München", 9, 8, 9, "ehrgeizig"); var k = kern.BeginneKarriere(new Karriereangaben(150, x.Nummer, 3, Themenwahl.Echt.Statt("seiten", () => new Fragt()))); int ich = x.Nummer; ((Geldthema)k.Geld).BeginneMit(ich, Berufe.Reich, 900000); k.Planung.SetzeTraum(ich, null);
        for (int i = 0; i < 4; i++) k.Beziehungen.LerntKennen(ich, Dazu(k, Schwerpunkt.Allrounder, "GERMAN", "München", 8, 8, 8, "abenteuerlustig"), Kennenlernort.Klettergarten); int zahl = 0; for (var bis = T(1963, 2, 1); bis < T(1963, 12, 1); bis = bis.AddMonths(1)) { while (k.Heute < bis) k.Weiter(1); foreach (var f in k.Fragen.Offen.ToArray()) k.Fragen.Beantworte(f.Nr, f.Antworten.Count - 1); foreach (var v in k.Planung.Vorschlaege(ich)) { zahl++; Ist.Wahr(Hoch(k, v.Ziel) < 6000 || Wand(k, v.Ziel, v.Route), "schlägt vor: " + v.Ziel); } }
        Ist.Wahr(zahl > 0, "sie schlägt etwas vor"); var route = k.Planung.Routen(ich, Everest).FirstOrDefault() ?? ""; Ist.Wahr(route.Length > 0, "am Everest zeigt sie trotzdem Routen"); Ist.Wahr(k.Planung.Plane(ich, new Tourvorschlag(Vorhabenart.Projekt, Everest, route, k.Heute.AddYears(1), 60, 0, Array.Empty<int>())) is not null, "auf den Everest darf er trotzdem");
    }
}
