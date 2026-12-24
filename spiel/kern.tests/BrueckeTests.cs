using System.Diagnostics;
using System.Text.Json.Nodes;
using MountainMaster.Kern;

namespace MountainMaster.Tests;

public static class BrueckeTests
{
    private static (Spielkern Kern, List<JsonObject> Antworten) Neu(long start = 1)
    {
        var kern = new Spielkern(Ort.Wurzel(), start);
        var antworten = new List<JsonObject>();
        kern.Bruecke.AnOberflaeche += t => antworten.Add(JsonNode.Parse(t)!.AsObject());
        return (kern, antworten);
    }

    private static string Auswahl(string seite, string art, string daten = "{}") => $"{{\"seite\":\"{seite}\",\"art\":\"{art}\",\"daten\":{daten}}}";

    [Pruefung("klick")]
    public static void Knopf_fragt_den_Kern_nach_einem_Wurf_und_der_Kern_antwortet()
    {
        var (kern, antw) = Neu(1);
        kern.Bruecke.VonOberflaeche(Auswahl("leer", "wuerfeln"));
        Ist.Gleich(1, antw.Count, "eine Antwort");
        Ist.Gleich("leer", antw[0]["seite"]!.GetValue<string>(), "Seite der Antwort");
        Ist.Gleich("wurf", antw[0]["art"]!.GetValue<string>(), "Art der Antwort");
        var d = antw[0]["daten"]!;
        Ist.Gleich(1, d["nr"]!.GetValue<int>(), "laufende Nummer");
        double erwartet = new Zufall(1).Random();
        Ist.Gleich(erwartet, d["wert"]!.GetValue<double>(), "der Wert kommt vom eigenen Würfel (Start 1)");
        int augen = d["augen"]!.GetValue<int>();
        Ist.Wahr(augen is >= 1 and <= 6, "Augen von 1 bis 6");
        kern.Bruecke.VonOberflaeche(Auswahl("leer", "wuerfeln"));
        Ist.Gleich(2, antw[1]["daten"]!["nr"]!.GetValue<int>(), "zweiter Wurf zählt weiter");
    }

    [Pruefung("gegend")]   // lädt die Gegend mit, die Zeit des Klicks misst die Prüfung darunter
    public static void Start_fragen_meldet_was_geladen_wurde()
    {
        var (kern, antw) = Neu();
        kern.Starte(Ort.Yosemite);
        kern.Bruecke.VonOberflaeche(Auswahl("leer", "start_fragen"));
        Ist.Folge(new[] { "texte", "kern_bereit" }, antw.Select(a => a["art"]!.GetValue<string>()).ToList(), "erst die Texte, dann die Meldung");
        var d = antw.Single(a => a["art"]!.GetValue<string>() == "kern_bereit")["daten"]!;
        Ist.Wahr(d["daten_ok"]!.GetValue<bool>(), "Daten in Ordnung: " + kern.Bericht);
        Ist.Gleich(kern.Bericht.DateienGelesen, d["dateien"]!.GetValue<int>(), "Zahl der gelesenen Dateien");
        Ist.Gleich(Datenbestand.Pflicht().Count, kern.Daten!.Anzahl, "Dateien aus daten");
        Ist.Gleich(69056, d["felder"]!.GetValue<int>(), "Felder von Yosemite");
        Ist.Wahr(d["massiv"]!.GetValue<string>().Contains("Yosemite"), "Name des Massivs");
        Ist.Gleich(0, d["meldungen"]!.AsArray().Count, "keine Meldungen");
    }

    [Pruefung]
    public static void Was_nicht_auf_der_Liste_steht_wird_abgewiesen_und_nicht_ausgefuehrt()
    {
        var (kern, antw) = Neu();
        string[] schlecht =
        {
            "kein json",
            "[1,2]",
            "{\"seite\":\"leer\",\"art\":\"wuerfeln\"}",                                   // daten fehlt
            "{\"seite\":\"leer\",\"art\":\"wuerfeln\",\"daten\":[]}",                      // daten ist keine Liste von Angaben
            "{\"seite\":\"leer\",\"art\":\"wuerfeln\",\"daten\":{},\"extra\":1}",          // fremdes Feld in der Nachricht
            "{\"seite\":\"leer\",\"art\":\"wuerfeln\",\"daten\":{\"plus\":1}}",            // fremde Angabe
            "{\"seite\":\"gibtsnicht\",\"art\":\"wuerfeln\",\"daten\":{}}",                // Seite unbekannt
            "{\"seite\":\"leer\",\"art\":\"wurf\",\"daten\":{}}",                           // das liefert nur der Kern, die Seite darf es nicht schicken
            "{\"seite\":\"leer\",\"art\":\"gibtsnicht\",\"daten\":{}}",                    // Art unbekannt
            "{\"seite\":\"bruecke\",\"art\":\"fehler\",\"daten\":{\"grund\":\"a\",\"seite\":\"b\",\"art\":\"c\"}}", // auch die Fehlerseite nimmt nichts an
            "{\"seite\":1,\"art\":\"wuerfeln\",\"daten\":{}}",
        };
        foreach (string s in schlecht)
        {
            antw.Clear();
            kern.Bruecke.VonOberflaeche(s);
            Ist.Gleich(1, antw.Count, $"genau eine Antwort auf: {s}");
            Ist.Gleich("bruecke", antw[0]["seite"]!.GetValue<string>(), $"Fehlerseite bei: {s}");
            Ist.Gleich("fehler", antw[0]["art"]!.GetValue<string>(), $"Fehlerart bei: {s}");
            Ist.Wahr(antw[0]["daten"]!["grund"]!.GetValue<string>().Length > 5, $"Grund steht da bei: {s}");
        }
        // nichts davon hat gewürfelt
        antw.Clear();
        kern.Bruecke.VonOberflaeche(Auswahl("leer", "wuerfeln"));
        Ist.Gleich(1, antw[0]["daten"]!["nr"]!.GetValue<int>(), "kein abgewiesener Aufruf hat gewürfelt");
        // zu große Nachricht
        antw.Clear();
        kern.Bruecke.VonOberflaeche(Auswahl("leer", "wuerfeln", "{\"x\":\"" + new string('a', Bruecke.MaxNachrichtBytes) + "\"}"));
        Ist.Gleich("fehler", antw.Single()["art"]!.GetValue<string>(), "zu große Nachricht");
    }

    [Pruefung]
    public static void Der_Kern_darf_nur_senden_was_auf_der_Liste_steht()
    {
        var (kern, _) = Neu();
        Ist.Wirft<InvalidOperationException>(() => kern.Bruecke.Senden("leer", "gibtsnicht", new JsonObject()), "unbekannte Art");
        Ist.Wirft<InvalidOperationException>(() => kern.Bruecke.Senden("nirgends", "wurf", new JsonObject()), "unbekannte Seite");
        Ist.Wirft<InvalidOperationException>(() => kern.Bruecke.Senden("leer", "wurf", new JsonObject { ["nr"] = 1, ["wert"] = 0.5 }), "Angabe fehlt");
        Ist.Wirft<InvalidOperationException>(() => kern.Bruecke.Senden("leer", "wurf", new JsonObject { ["nr"] = 1, ["wert"] = "0.5", ["augen"] = 3 }), "falsche Art der Angabe");
        Ist.Wirft<InvalidOperationException>(() => kern.Bruecke.Senden("leer", "wurf", new JsonObject { ["nr"] = 1, ["wert"] = 0.5, ["augen"] = 3, ["mehr"] = 1 }), "überzählige Angabe");
    }

    [Pruefung]
    public static void Seiten_lassen_sich_nicht_doppelt_anmelden()
    {
        var (kern, _) = Neu();
        Ist.Wirft<InvalidOperationException>(() => kern.Bruecke.Registriere(new MountainMaster.Kern.Seiten.LeereSeite(kern)), "doppelte Seite");
    }

    [Pruefung]
    public static void BRUECKE_md_nennt_jede_Seite_und_jede_Nachricht_des_Kerns()
    {
        var (kern, _) = Neu();
        string md = File.ReadAllText(Path.Combine(Ort.Spiel(Ort.Wurzel()), "BRUECKE.md"));
        string soll = kern.Bruecke.Beschreibung().ReplaceLineEndings("\n").TrimEnd();
        Ist.Wahr(md.ReplaceLineEndings("\n").Contains(soll, StringComparison.Ordinal),
            "spiel/BRUECKE.md stimmt nicht mehr mit den Listen im Kern überein. Den Abschnitt 'Die Listen' neu schreiben (kern.tests bruecke-liste)");
    }

    [Pruefung("klick")]
    public static void Eine_Nachricht_hin_und_zurueck_braucht_weniger_als_den_Klick()
    {
        var (kern, antw) = Neu();
        double schlimmste = 0;
        for (int i = 0; i < 2000; i++)
        {
            var uhr = Stopwatch.StartNew();
            kern.Bruecke.VonOberflaeche(Auswahl("leer", "wuerfeln"));
            uhr.Stop();
            schlimmste = Math.Max(schlimmste, uhr.Elapsed.TotalSeconds);
        }
        Ist.Gleich(2000, antw.Count, "alle beantwortet");
        Ist.Wahr(schlimmste < Grenzen.KlickSekunden, $"langsamste Nachricht {schlimmste:0.0000} s, Grenze {Grenzen.KlickSekunden} s");
    }
}
