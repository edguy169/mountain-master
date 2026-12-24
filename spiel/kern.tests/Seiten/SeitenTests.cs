using System.Diagnostics;
using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Seiten;

namespace MountainMaster.Tests;

/// <summary>Die Seiten mit ihren Beispielwerten (S6): jede Auswahl wirkt, nichts bricht ab, keine Datei wird beim Klicken angefasst, Speichern und Laden ergibt dasselbe.</summary>
public static class SeitenTests
{
    internal sealed class Spieler : IDisposable
    {
        public readonly Spielkern Kern;
        public readonly List<JsonObject> Antworten = new();
        public Spieler(string? ordner = null, long start = 1)
        {
            Kern = new Spielkern(Ort.Wurzel(), start, null, ordner);
            Kern.Starte();
            Kern.Bruecke.AnOberflaeche += t => Antworten.Add(JsonNode.Parse(t)!.AsObject());
        }
        public JsonObject Sende(string seite, string art, JsonObject? daten = null)
        {
            Antworten.Clear();
            Kern.Bruecke.VonOberflaeche(Bruecke.Nachricht(seite, art, daten ?? new JsonObject()));
            var f = Antworten.FirstOrDefault(a => a["seite"]!.GetValue<string>() == Bruecke.FehlerSeite);
            Ist.Wahr(f is null, $"{seite}/{art} {daten?.ToJsonString()} geht nicht: {f?["daten"]?["grund"]}");
            return Antworten.Count == 0 ? new JsonObject() : Antworten[^1]["daten"]!.AsObject();
        }
        public JsonObject Werte(string seite) => Sende(seite, "start_fragen");
        public void Dispose() => Kern.Dispose();
    }

    internal static string NeuerOrdner() => Path.Combine(Path.GetTempPath(), "mm_seiten_" + Guid.NewGuid().ToString("N")[..8]);

    /// <summary>Denkt sich für eine Angabe etwas aus, das eine Oberfläche schicken könnte, manchmal auch Unsinn.</summary>
    internal static JsonNode Wert(Angabe a, JsonObject werte, Random r) => a.Name switch
    {
        "richtung" => r.Next(2) == 0 ? -1 : 1,
        "zeile" => werte["zeilen"] is JsonArray z && z.Count > 0 && r.Next(20) > 0 ? z[r.Next(z.Count)]!["id"]!.GetValue<string>() : new[] { "berg", "route", "gibt_es_nicht" }[r.Next(3)],
        "id" when werte["faehigkeiten"] is JsonArray f => f[r.Next(f.Count)]!["id"]!.GetValue<string>(),
        "id" when werte["gruppen"] is JsonArray g && g[r.Next(g.Count)]!["eigenschaften"] is JsonArray e && e.Count > 0 && e[0] is JsonObject => e[r.Next(e.Count)]!["id"]!.GetValue<string>(),
        _ => a.Typ switch { Typ.Zahl => r.Next(-1, 6), Typ.Wahrheit => r.Next(2) == 0, _ => new[] { "", "x", "Łucja <b>", new string('a', 500) }[r.Next(4)] },
    };

    [Pruefung]
    public static void Zwanzigtausend_zufaellige_Klicks_brechen_nichts_ab_und_fassen_keine_Datei_an()
    {
        using var s = new Spieler();
        var r = new Random(5);
        string seite = Seitennamen.Start;
        var werte = s.Werte(seite);
        long gelesen = Dateizugriff.Gelesen, geschrieben = Dateizugriff.Geschrieben;
        var besucht = new HashSet<string>();
        var uhr = new Stopwatch();
        double laengste = 0;
        string laengsteWas = "";
        for (int i = 0; i < 20_000; i++)
        {
            besucht.Add(seite);
            var arten = s.Kern.Bruecke.Seiten.Single(x => x.Name == seite).Auswahlen.Where(a => a.Art is not ("beenden" or "speichern" or "laden")).ToList();
            var art = arten[r.Next(arten.Count)];
            if (art.Art is "neue_tour" && i % 7 != 0 || art.Art is "team_dazu" or "aus_vorlage" or "gewuerfelt" && r.Next(6) > 0) continue;   // sonst wächst das Team ins Uferlose
            var daten = new JsonObject();
            foreach (var a in art.Angaben) daten[a.Name] = Wert(a, werte, r);
            uhr.Restart();
            var antwort = s.Sende(seite, art.Art, daten);
            if (uhr.Elapsed.TotalSeconds > laengste && i > 200) (laengste, laengsteWas) = (uhr.Elapsed.TotalSeconds, seite + "/" + art.Art);
            if (s.Antworten.Count > 0 && s.Antworten[^1]["art"]!.GetValue<string>() == "zeige") { seite = antwort["seite"]!.GetValue<string>(); werte = s.Werte(seite); }
            else if (antwort.Count > 0) werte = antwort;
        }
        Ist.Gleich(gelesen, Dateizugriff.Gelesen, "gelesene Dateien während des Klickens");
        Ist.Gleich(geschrieben, Dateizugriff.Geschrieben, "geschriebene Dateien während des Klickens");
        Ist.Wahr(laengste < Grenzen.KlickSekunden, $"längster Klick {laengste:0.000} s ({laengsteWas}), Grenze {Grenzen.KlickSekunden} s");
        var alle = s.Kern.Bruecke.Seiten.OfType<WerteSeite>().Select(x => x.Name).Where(n => !besucht.Contains(n) && n != Seitennamen.Rueckfrage).ToList();       // die Rückfrage kommt nur mit Spielstand, siehe SpielstandSeitenTests
        Ist.Wahr(alle.Count == 0, "jede Seite ist durch Klicken erreichbar, nicht erreicht: " + string.Join(", ", alle));
        Ist.Wahr(s.Kern.Texte.Fehlende.Count == 0, "jeder Text ist da: " + string.Join(", ", s.Kern.Texte.Fehlende));
    }

    [Pruefung]
    public static void Speichern_und_Laden_mitten_auf_Tour_ergibt_dieselbe_Seite()
    {
        foreach (int gebiet in new[] { 0, 2 })
        {
            string ordner = NeuerOrdner();
            try
            {
                string seite, vorher;
                using (var s = new Spieler(ordner, 7))
                {
                    s.Sende("start", "neue_tour");
                    s.Sende("ziel", "zeile_aendern", new JsonObject { ["zeile"] = "tod", ["richtung"] = 1 });       // sonst speichert das Spiel von selbst
                    for (int i = 0; i < gebiet; i++) s.Sende("ziel", "zeile_aendern", new JsonObject { ["zeile"] = "gebiet", ["richtung"] = 1 });
                    s.Sende("ziel", "weiter");
                    s.Sende("team", "weiter");
                    seite = s.Sende("packliste", "los")["seite"]!.GetValue<string>();
                    Ist.Gleich(gebiet == 2 ? "expedition" : "berg", seite, "erste Seite der Tour");
                    if (gebiet == 2)
                    {
                        s.Sende("expedition", "aendern", new JsonObject { ["gruppe"] = 1 });
                        s.Sende("morgen", "person", new JsonObject { ["id"] = "werner" });
                        s.Sende("morgen", "aufgabe", new JsonObject { ["id"] = "zu_lager1" });
                        s.Sende("morgen", "fertig");
                        Ist.Gleich(3, s.Werte("expedition")["gruppen"]!.AsArray().Count, "Toni geht allein, also drei Seilschaften");
                    }
                    else s.Sende("berg", "wahl", new JsonObject { ["nr"] = 0 });
                    vorher = s.Werte(seite).ToJsonString();
                    s.Sende(seite, "menue");
                    Ist.Wahr(s.Sende("menue", "speichern")["gespeichert"]!.GetValue<bool>(), "gespeichert");
                }
                using var n = new Spieler(ordner, 99);
                Ist.Gleich(seite, n.Sende("start", "laden")["seite"]!.GetValue<string>(), "Laden zeigt die Seite von eben");
                Ist.Gleich(vorher, n.Werte(seite).ToJsonString(), "mit denselben Werten");
            }
            finally { Ort.Aufraeumen(ordner); }
        }
    }

    [Pruefung]
    public static void Speichern_und_Laden_ergibt_dieselbe_Seite_mit_denselben_Werten()
    {
        string ordner = NeuerOrdner();
        try
        {
            string vorher;
            using (var s = new Spieler(ordner, 7))
            {
                Ist.Wahr(!s.Werte("start")["kann_laden"]!.GetValue<bool>(), "am Anfang gibt es nichts zu laden");
                s.Sende("start", "neue_tour");
                s.Sende("ziel", "wuerfeln");
                s.Sende("ziel", "weiter");
                s.Sende("team", "gewuerfelt");
                s.Sende("team", "neu");
                s.Sende("heimat", "weiter");
                s.Sende("aussehen", "wuerfeln");
                vorher = s.Werte("aussehen").ToJsonString();
                s.Sende("aussehen", "menue");
                Ist.Wahr(s.Sende("menue", "speichern")["gespeichert"]!.GetValue<bool>(), "gespeichert");
                Ist.Wahr(s.Sende("menue", "laden")["seite"]!.GetValue<string>() == "aussehen", "Laden zeigt die Seite von eben");
            }
            using var n = new Spieler(ordner, 99);
            Ist.Wahr(n.Werte("start")["kann_laden"]!.GetValue<bool>(), "nach dem Neustart lässt sich laden");
            Ist.Gleich("aussehen", n.Sende("start", "laden")["seite"]!.GetValue<string>(), "mitten beim neuen Kletterer geht es weiter");
            Ist.Gleich(vorher, n.Werte("aussehen").ToJsonString(), "mit denselben Werten");
            n.Sende("aussehen", "wuerfeln");
            using var m = new Spieler(ordner, 3);
            m.Sende("start", "laden");
            m.Sende("aussehen", "wuerfeln");
            Ist.Gleich(n.Werte("aussehen").ToJsonString(), m.Werte("aussehen").ToJsonString(), "und demselben Würfel");
        }
        finally { Ort.Aufraeumen(ordner); }
    }

    [Pruefung]
    public static void Ein_gezeichneter_Kopf_wird_gemerkt_und_nur_beim_Speichern_geschrieben()
    {
        string ordner = NeuerOrdner();
        try
        {
            string datei = Path.Combine(ordner, Kopfspeicher.Dateiname);
            using (var s = new Spieler(ordner))
            {
                var kopf = s.Werte("team")["leute"]![0]!["gesicht"]!;
                string k = kopf["schluessel"]!.GetValue<string>();
                Ist.Gleich("", s.Sende("gesicht", "holen", new JsonObject { ["schluessel"] = k })["bild"]!.GetValue<string>(), "noch nicht gezeichnet");
                s.Sende("gesicht", "gezeichnet", new JsonObject { ["schluessel"] = k, ["bild"] = "data:image/jpeg;base64,AAAA", ["ms"] = 100 });
                s.Sende("gesicht", "gezeichnet", new JsonObject { ["schluessel"] = "boese", ["bild"] = "https://irgendwo", ["ms"] = 100 });
                Ist.Gleich(1, s.Kern.Koepfe.Anzahl, "nur echte Bilder werden gemerkt");
                Ist.Wahr(!File.Exists(datei), "vor dem Speichern steht keine Datei da");
                Ist.Gleich(k, s.Werte("team")["leute"]![0]!["gesicht"]!["schluessel"]!.GetValue<string>(), "derselbe Mensch hat denselben Schlüssel");
                s.Sende("menue", "speichern");
                Ist.Wahr(File.Exists(datei), "nach dem Speichern schon");
            }
            using var n = new Spieler(ordner);
            Ist.Gleich(1, n.Kern.Koepfe.Anzahl, "nach dem Neustart noch da");
            for (int i = 0; i < 1000; i++) n.Kern.Koepfe.Merke("k" + i, "data:image/jpeg;base64,AAAA");
            Ist.Gleich(Kopfspeicher.Hoechstens, n.Kern.Koepfe.Anzahl, "der Speicher wächst nicht über seine Grenze");
            File.WriteAllText(datei, "{kaputt");
            using var m = new Spieler(ordner);
            Ist.Gleich(0, m.Kern.Koepfe.Anzahl, "eine kaputte Datei stört nicht");
        }
        finally { Ort.Aufraeumen(ordner); }
    }

    [Pruefung]
    public static void Einheiten_und_Sprache_wirken_auf_die_fertigen_Zahlen()
    {
        using var s = new Spieler();
        var f = s.Kern.Formate;
        Ist.Gleich("4,550 m", f.Meter(4550), "Meter");
        Ist.Gleich("\u22122 °C", f.Temperatur(-2), "Celsius mit echtem Minus");
        Ist.Gleich("3.5 kg", f.Gewicht(3.5), "eine Stelle");
        Ist.Gleich("1 kg", f.Gewicht(1.0), "ohne Null hinter dem Komma");
        s.Kern.Texte.WaehleSprache("de");
        Ist.Gleich("4.550 m", f.Meter(4550), "deutscher Punkt");
        Ist.Gleich("3,5 kg", f.Gewicht(3.5), "deutsches Komma");
        s.Kern.Einstellungen.Einheiten = Einstellungen.EinheitenFuss;
        Ist.Gleich("14.928 Fuß", f.Meter(4550), "Fuß");
        Ist.Gleich("28 °F", f.Temperatur(-2), "Fahrenheit");
    }

    [Pruefung]
    public static void Der_Zeichner_im_Spiel_ist_derselbe_wie_die_Vorlage()
    {
        string wurzel = Ort.Wurzel(), vorlage = Path.Combine(wurzel, "oberflaeche", "gesichter", "live"), spiel = Path.Combine(Ort.Spiel(wurzel), "oberflaeche", "gesicht");
        foreach (string n in new[] { "kopf.js", "licht.js", "druck.js" })
            Ist.Gleich(File.ReadAllText(Path.Combine(vorlage, n)).ReplaceLineEndings("\n"), File.ReadAllText(Path.Combine(spiel, n)).ReplaceLineEndings("\n").Replace("../fremd/three.js", "./three.js"),
                $"{n} weicht ab, die Datei aus oberflaeche/gesichter/live nach spiel/oberflaeche/gesicht kopieren und dort three.js auf ../fremd/three.js zeigen lassen");
        Ist.Wahr(File.ReadAllBytes(Path.Combine(vorlage, "kopf.bin.gz")).AsSpan().SequenceEqual(File.ReadAllBytes(Path.Combine(spiel, "kopf.bin.gz"))), "kopf.bin.gz weicht ab");
    }

    [Pruefung]
    public static void Die_Oberflaeche_holt_nichts_aus_dem_Internet()
    {
        foreach (string f in Directory.GetFiles(Path.Combine(Ort.Spiel(Ort.Wurzel()), "oberflaeche"), "*.*", SearchOption.AllDirectories).Where(f => Path.GetExtension(f) is ".js" or ".css" or ".html" && Path.GetFileName(Path.GetDirectoryName(f)) is not ("fremd" or "bin" or "obj")))
            foreach (string z in File.ReadAllLines(f))
                Ist.Wahr(!(z.Contains("http://") || z.Contains("https://")) || z.Contains("http://www.w3.org/2000/svg"), $"{Path.GetFileName(f)} nennt eine Adresse im Netz: {z.Trim()[..Math.Min(80, z.Trim().Length)]}");
    }
}
