using System.Text;
using MountainMaster.Kern;

namespace MountainMaster.Tests;

public static class DatenTests
{
    [Pruefung("gegend")]
    public static void Daten_und_Yosemite_laden_in_hoechstens_fuenf_Sekunden()
    {
        var (daten, massiv, bericht) = DatenLader.LadeGegend(Ort.Wurzel(), Ort.Yosemite);
        using (daten) using (massiv)
        {
            Ist.Wahr(bericht.Ok, "Laden meldet Fehler: " + bericht);
            Ist.Gleich(Datenbestand.Pflicht().Count, daten.Anzahl, "Zahl der Dateien in daten");
            Ist.Wahr(massiv is not null, "Massiv geladen");
            Ist.Gleich(69056, massiv!.N, "Felder");
            Ist.Gleich(71, massiv.Routenzahl, "Routen");
            Ist.Gleich(78, massiv.Ortezahl, "Orte");
            Ist.Gleich(200992, massiv.Nachbarn.Length, "Nachbarpaare");
            Ist.Wahr(massiv.Name.Contains("Yosemite"), "Name");
            Ist.Wahr(bericht.Sekunden <= Grenzen.GegendSekunden, $"Laden dauerte {bericht.Sekunden:0.00} s");
        }
    }

    [Pruefung]
    public static void Felder_lassen_sich_spaltenweise_lesen()
    {
        var (daten, massiv, bericht) = DatenLader.LadeGegend(Ort.Wurzel(), Ort.Yosemite);
        using (daten) using (massiv!)
        {
            var z = massiv!.F4("z");
            var steil = massiv.U1("steil");
            Ist.Gleich(massiv.N, z.Length, "eine Höhe je Feld");
            Ist.Gleich(massiv.N, steil.Length, "eine Steilheit je Feld");
            Ist.Wahr(z.Min() > 1000 && z.Max() < 3500, $"Höhen von {z.Min():0} bis {z.Max():0} m passen zu Yosemite");
            Ist.Wahr(steil.Max() <= 100, "Steilheit in Grad");
            Ist.Wirft<KeyNotFoundException>(() => massiv.F4("gibtsnicht"), "unbekannte Spalte");
            Ist.Wirft<InvalidCastException>(() => massiv.U1("z"), "falsche Art der Spalte");
            Ist.Gleich(0, daten.Anzahl == 0 ? 1 : 0, "daten nicht leer");
            Ist.Wahr(daten["routen"].ValueKind != System.Text.Json.JsonValueKind.Undefined, "daten['routen'] ist lesbar");
        }
    }

    [Pruefung]
    public static void Pflichtliste_passt_zu_den_Dateien_in_daten()
    {
        string ordner = Path.Combine(Ort.Wurzel(), "daten");
        var echt = Directory.GetFiles(ordner, "*.json").Select(f => Path.GetFileNameWithoutExtension(f)!).OrderBy(x => x, StringComparer.Ordinal).ToList();
        var pflicht = Datenbestand.Pflicht().Select(p => p.Name).OrderBy(x => x, StringComparer.Ordinal).ToList();
        var neu = echt.Except(pflicht).ToList();
        var weg = pflicht.Except(echt).ToList();
        Ist.Wahr(neu.Count == 0, "Neue Dateien in daten, bitte in spiel/kern/Daten/daten_pflicht.json eintragen: " + string.Join(", ", neu));
        Ist.Wahr(weg.Count == 0, "In der Pflichtliste, aber nicht in daten: " + string.Join(", ", weg));
    }

    private static LadeBericht Laden(string wurzel)
    {
        var (d, m, b) = DatenLader.LadeGegend(wurzel, Ort.Yosemite);
        DatenLader.LadeGegenden(wurzel, b);
        d.Dispose(); m?.Dispose();
        return b;
    }

    [Pruefung]
    public static void Fehlende_Datei_wird_beim_Start_klar_gemeldet()
    {
        string t = Ort.Kopie(Ort.Wurzel());
        try
        {
            File.Delete(Path.Combine(t, "daten", "wetter.json"));
            File.Delete(Path.Combine(t, "massive", "massiv_09_yosemite", "orte.json"));
            var b = Laden(t);
            Ist.Wahr(!b.Ok, "Laden hätte Fehler melden müssen");
            Ist.Wahr(b.Meldungen.Any(m => m.Datei == "daten/wetter.json" && m.Schluessel == "laden.fehlt"), "daten/wetter.json fehlt wird genannt: " + b);
            Ist.Wahr(b.Meldungen.Any(m => m.Datei == "massive/massiv_09_yosemite/orte.json" && m.Schluessel == "laden.fehlt"), "orte.json fehlt wird genannt: " + b);
        }
        finally { Ort.Aufraeumen(t); }
    }

    [Pruefung]
    public static void Kaputte_Datei_wird_mit_Stelle_gemeldet()
    {
        string t = Ort.Kopie(Ort.Wurzel());
        try
        {
            string p = Path.Combine(t, "daten", "wetter.json");
            byte[] roh = File.ReadAllBytes(p);
            File.WriteAllBytes(p, roh[..(roh.Length / 2)]);                    // mitten abgeschnitten
            File.WriteAllText(Path.Combine(t, "daten", "kuerzel.json"), "");   // leer
            var b = Laden(t);
            var wetter = b.Meldungen.FirstOrDefault(m => m.Datei == "daten/wetter.json");
            Ist.Wahr(wetter is not null && wetter.Schwere == Schwere.Fehler && wetter.Schluessel == "laden.kaputt_stelle", "wetter.json kaputt mit Zeile: " + b);
            Ist.Wahr(b.Meldungen.Any(m => m.Datei == "daten/kuerzel.json" && m.Schluessel == "laden.leer"), "kuerzel.json leer: " + b);
            Ist.Wahr(!b.Ok, "Fehler müssen den Bericht rot machen");
        }
        finally { Ort.Aufraeumen(t); }
    }

    [Pruefung]
    public static void Falsche_Form_einer_Datei_wird_gemeldet()
    {
        string t = Ort.Kopie(Ort.Wurzel());
        try
        {
            // eine Pflichtdatei, die ein Objekt sein soll, wird zur Liste
            var pflicht = Datenbestand.Pflicht().First(p => !p.IstListe);
            File.WriteAllText(Path.Combine(t, "daten", pflicht.Name + ".json"), "[1,2]");
            var b = Laden(t);
            Ist.Wahr(b.Meldungen.Any(m => m.Datei == $"daten/{pflicht.Name}.json" && m.Schluessel.StartsWith("laden.falsche_form")), "falsche Form gemeldet: " + b);
        }
        finally { Ort.Aufraeumen(t); }
    }

    [Pruefung]
    public static void Neue_Datei_in_daten_wird_gelesen_und_als_Hinweis_gemeldet()
    {
        string t = Ort.Kopie(Ort.Wurzel());
        try
        {
            File.WriteAllText(Path.Combine(t, "daten", "ganz_neu.json"), "{\"a\":1}");
            var (d, m, b) = DatenLader.LadeGegend(t, Ort.Yosemite);
            using (d) using (m)
            {
                Ist.Wahr(b.Ok, "neue Datei ist kein Fehler: " + b);
                Ist.Wahr(d.Hat("ganz_neu"), "wird gelesen");
                Ist.Wahr(b.Meldungen.Any(x => x.Schwere == Schwere.Hinweis && x.Datei == "daten/ganz_neu.json"), "Hinweis darauf");
            }
        }
        finally { Ort.Aufraeumen(t); }
    }

    [Pruefung]
    public static void Fehlende_Ordner_geben_eine_klare_Meldung()
    {
        string t = Path.Combine(Path.GetTempPath(), "mm_leer_" + Guid.NewGuid().ToString("N")[..8]);
        Directory.CreateDirectory(t);
        try
        {
            var b = Laden(t);
            Ist.Wahr(b.Meldungen.Any(m => m.Datei == "daten" && m.Schluessel == "laden.ordner_fehlt"), "daten fehlt: " + b);
            Ist.Wahr(b.Meldungen.Any(m => m.Datei == "massive/index.json" && m.Schluessel == "laden.index_fehlt"), "index fehlt: " + b);
        }
        finally { Ort.Aufraeumen(t); }
    }

    [Pruefung]
    public static void Kaputtes_Massiv_wird_gemeldet()
    {
        string t = Ort.Kopie(Ort.Wurzel());
        try
        {
            string m = Path.Combine(t, "massive", "massiv_09_yosemite");
            byte[] fb = File.ReadAllBytes(Path.Combine(m, "felder.bin"));
            File.WriteAllBytes(Path.Combine(m, "felder.bin"), fb[..(fb.Length / 3)]);                     // zu kurz
            byte[] nb = File.ReadAllBytes(Path.Combine(m, "nachbarn.bin"));
            File.WriteAllBytes(Path.Combine(m, "nachbarn.bin"), nb[..(nb.Length - 12)]);                  // ein Paar fehlt
            string kopf = File.ReadAllText(Path.Combine(m, "massiv.json"));
            File.WriteAllText(Path.Combine(m, "massiv.json"), kopf.Replace("\"routen\": 71", "\"routen\": 70"));
            var b = Laden(t);
            Ist.Wahr(b.Meldungen.Any(x => x.Datei == "massive/massiv_09_yosemite/felder.bin" && x.Schluessel == "massiv.bin_zu_kurz"), "felder.bin zu kurz: " + b);
            Ist.Wahr(b.Meldungen.Any(x => x.Datei == "massive/massiv_09_yosemite/nachbarn.bin" && x.Schluessel == "massiv.nachbarn_laenge"), "nachbarn.bin falsche Länge: " + b);
            Ist.Wahr(b.Meldungen.Any(x => x.Datei == "massive/massiv_09_yosemite/routen.json" && x.Schluessel == "massiv.routenzahl" && x.Text.Werte["hat"] == "71"), "Routenzahl passt nicht: " + b);
        }
        finally { Ort.Aufraeumen(t); }
    }

    [Pruefung]
    public static void Feld_das_es_nicht_gibt_wird_gemeldet()
    {
        string t = Ort.Kopie(Ort.Wurzel());
        try
        {
            string m = Path.Combine(t, "massive", "massiv_09_yosemite");
            string o = File.ReadAllText(Path.Combine(m, "orte.json"));
            // der erste Ort bekommt ein Feld weit hinter dem Ende
            int i = o.IndexOf("\"feld\": ", StringComparison.Ordinal);
            Ist.Wahr(i > 0, "orte.json hat ein Feld (Annahme des Tests)");
            int ende = o.IndexOfAny(new[] { ',', '}' }, i);
            File.WriteAllText(Path.Combine(m, "orte.json"), o[..(i + 8)] + "99999999" + o[ende..]);
            var b = Laden(t);
            Ist.Wahr(b.Meldungen.Any(x => x.Datei.EndsWith("orte.json") && x.Schluessel == "massiv.ort_ziel"), "Ort mit falschem Feld: " + b);
        }
        finally { Ort.Aufraeumen(t); }
    }
}
