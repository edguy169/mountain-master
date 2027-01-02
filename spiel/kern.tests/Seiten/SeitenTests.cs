using System.Diagnostics;
using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Seiten;

namespace MountainMaster.Tests;

/// <summary>Die Seiten mit den Werten aus dem Kern (S6): jede Auswahl wirkt, nichts bricht ab, keine Datei wird beim Klicken angefasst, Speichern und Laden ergibt dasselbe.</summary>
public static class SeitenTests
{
    internal sealed class Spieler : IDisposable
    {
        public readonly Spielkern Kern;
        public readonly List<JsonObject> Antworten = new();
        public Spieler(string? ordner = null, long start = 1, string? wurzel = null)
        {
            Kern = new Spielkern(wurzel ?? Ort.Wurzel(), start, null, ordner);
            Kern.Starte();
            Kern.Bruecke.AnOberflaeche += t => Antworten.Add(JsonNode.Parse(t)!.AsObject());
        }
        public JsonObject Sende(string seite, string art, JsonObject? daten = null)
        {
            Antworten.Clear();
            Kern.Bruecke.VonOberflaeche(Bruecke.Nachricht(seite, art, daten ?? new JsonObject()));
            var f = Antworten.FirstOrDefault(a => a["seite"]!.GetValue<string>() == Bruecke.FehlerSeite);
            Ist.Wahr(!Antworten.Any(a => a.ToJsonString().Contains("\\u0001", StringComparison.Ordinal)), $"{seite}/{art}: ein festgehaltener Satz wurde nicht gelesen");
            Ist.Wahr(f is null, $"{seite}/{art} {daten?.ToJsonString()} geht nicht: {f?["daten"]?["grund"]}");
            return (Antworten.LastOrDefault(a => a["seite"]!.GetValue<string>() == seite && seite != Seitennamen.Berg3D) ?? Antworten.LastOrDefault())?["daten"]!.AsObject() ?? new JsonObject();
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
        "id" when werte["staende"] is JsonArray { Count: > 0 } s && r.Next(5) > 0 => s[r.Next(s.Count)]!["id"]!.GetValue<string>(),
        "id" when werte["faehigkeiten"] is JsonArray { Count: > 0 } f => f[r.Next(f.Count)]!["id"]!.GetValue<string>(),
        "id" when werte["gruppen"] is JsonArray { Count: > 0 } g && g[r.Next(g.Count)]!["eigenschaften"] is JsonArray e && e.Count > 0 && e[0] is JsonObject => e[r.Next(e.Count)]!["id"]!.GetValue<string>(),
        "id" when werte["termine"] is not null && werte["zeilen"] is JsonArray z && z.Count > 0 && r.Next(5) > 0 => z[r.Next(z.Count)]!["id"]!.GetValue<string>(),
        "gegend" when werte["gegenden"] is JsonArray w && r.Next(10) > 0 => w[r.Next(w.Count)]!["id"]!.GetValue<string>(),
        _ => a.Typ switch { Typ.Zahl => r.Next(-1, 6), Typ.Wahrheit => r.Next(2) == 0, _ => new[] { "", "x", "Łucja <b>", new string('a', 500) }[r.Next(4)] },
    };

    internal static string Gegend(Spieler s) => (s.Kern.Gelaende?.Ordner ?? "") + "|" + s.Kern.Abenteuerordner;
    /// <summary>So lange darf ein Klick dauern: am Berg und im Lager vergeht Zeit im Spiel, da ist es die nächste Szene.</summary>
    internal static double Grenze(string seite, string art, bool betreten) => betreten ? Grenzen.GegendSekunden : seite is Seitennamen.AmBerg or Seitennamen.Expedition or Seitennamen.Frage or Seitennamen.Abenteuer || art is "los" ? Grenzen.SzeneSekunden : Grenzen.KlickSekunden;

    // ---- Alle Karten zur Auswahl (S6, Nachtrag) -----------------------------------------------------------------------------------------------------

    [Pruefung]
    public static void Alle_Karten_stehen_zur_Wahl_mit_Namen_in_beiden_Sprachen()
    {
        var uhr = System.Diagnostics.Stopwatch.StartNew(); long vor = GC.GetTotalMemory(true); using var s = new Spieler(); double start = uhr.Elapsed.TotalSeconds; long mb = (GC.GetTotalMemory(true) - vor) / 1048576;
        var z = new MountainMaster.Kern.Seiten.Spiel.Reiseziele(Ort.Wurzel(), s.Kern.Daten!); var da = Karten.Ordner(Ort.Wurzel()).SelectMany(o => Directory.GetDirectories(o, "massiv_*")).Where(o => File.Exists(Path.Combine(o, "routen.json"))).Select(o => Path.GetFileName(o)!).ToHashSet();
        Console.WriteLine($"       {da.Count} Karten, {z.Gebiete.Count} zur Wahl, {z.Gebiete.Sum(g => g.Berge.Count)} Berge, erster Start {start:0.0} s, {mb} MB; ohne bekannte Route: {string.Join(", ", da.Except(z.Gebiete.Select(g => g.Karte)))}");
        Ist.Gleich("massiv_09_yosemite", z.Gebiete[0].Karte, "die erste Gegend ist das Yosemite Valley");
        foreach (var g in z.Gebiete) { Ist.Wahr(g.Region.Length > 0 && s.Kern.Texte.Gibt("gegenden.region_" + g.Region), $"{g.Karte} liegt in einem Teil der Welt"); Ist.Wahr(s.Kern.Texte.Gibt(g.Name), $"{g.Karte} hat einen Namen"); }
    }

    [Pruefung]
    public static void Tausende_zufaellige_Klicks_brechen_nichts_ab_und_fassen_keine_Datei_an()
    {
        using var s = new Spieler();
        var r = new Random(5);
        string seite = Seitennamen.Start;
        var werte = s.Werte(seite);
        long geschrieben = Dateizugriff.Geschrieben; int betreten = 0;
        var besucht = new HashSet<string>();
        var uhr = new Stopwatch();
        var zuLange = new List<string>(); var gesamt = Stopwatch.StartNew();
        /* Rückfrage und Spielstandliste kommen nur mit Spielständen, und diese Prüfung schreibt keine */
        static bool Zaehlt(string n) => n is not (Seitennamen.Rueckfrage or Seitennamen.Rollen or Seitennamen.Karriere or Seitennamen.Kindheit or Seitennamen.Morgen or Seitennamen.Staende); int seiten = s.Kern.Bruecke.Seiten.OfType<WerteSeite>().Count(x => Zaehlt(x.Name)); for (int i = 0; (i < 30_000 || besucht.Count(Zaehlt) < seiten) && gesamt.Elapsed.TotalSeconds < 300; i++)
        {
            besucht.Add(seite);
            var arten = s.Kern.Bruecke.Seiten.Single(x => x.Name == seite).Auswahlen.Where(a => a.Art is not ("beenden" or "speichern" or "laden" or "karriere" or "kindheit")).ToList();
            var art = arten[r.Next(arten.Count)];
            if (art.Art is "neue_tour" && i % 7 != 0 || art.Art is "team_dazu" or "aus_vorlage" or "gewuerfelt" && r.Next(6) > 0) continue;   // sonst wächst das Team ins Uferlose
            var daten = new JsonObject();
            foreach (var a in art.Angaben) daten[a.Name] = Wert(a, werte, r);
            long gelesen = Dateizugriff.Gelesen; string wo = Gegend(s); uhr.Restart();
            var antwort = s.Sende(seite, art.Art, daten); double t = uhr.Elapsed.TotalSeconds;
            if (s.Antworten.Count > 0 && s.Antworten[^1]["art"]!.GetValue<string>() == "zeige") { seite = antwort["seite"]!.GetValue<string>(); werte = s.Werte(seite); }
            else if (antwort.Count > 0) werte = antwort;
            // Eine Gegend zu betreten liest ihre Karte, sonst fasst kein Klick eine Datei an (P324)
            bool neu = Gegend(s) != wo; if (neu) betreten++; else Ist.Gleich(gelesen, Dateizugriff.Gelesen, $"gelesene Dateien bei {seite}/{art.Art}"); if (t > Grenze(seite, art.Art, neu)) zuLange.Add($"{seite}/{art.Art} {t:0.00} s");
        }
        Ist.Gleich(geschrieben, Dateizugriff.Geschrieben, "geschriebene Dateien während des Klickens");
        Console.WriteLine($"       {zuLange.Count} Klicks über der Grenze {string.Join(", ", zuLange.Take(5))}, {betreten} mal eine Gegend betreten, {gesamt.Elapsed.TotalSeconds:0} s"); Ist.Wahr(zuLange.Count <= 5, "zu lange: " + string.Join(", ", zuLange.Take(12)));
        var alle = s.Kern.Bruecke.Seiten.OfType<WerteSeite>().Select(x => x.Name).Where(n => !besucht.Contains(n) && Zaehlt(n)).ToList();       // die Rückfrage kommt nur mit Spielstand, siehe SpielstandSeitenTests, die Rollen ab vier Leuten, siehe NachtraegeTests, und die Kindheit spielt KindheitSeitenTests, „morgen“ liegt tief in einer Expedition und wird zufällig nicht sicher getroffen, siehe SpielstandSeitenTests (EICHEN-G)
        Ist.Wahr(alle.Count == 0, "jede Seite ist durch Klicken erreichbar, nicht erreicht: " + string.Join(", ", alle));
        Ist.Wahr(s.Kern.Texte.Fehlende.Count == 0, "jeder Text ist da: " + string.Join(", ", s.Kern.Texte.Fehlende));
    }

    [Pruefung]
    public static void Speichern_und_Laden_mitten_auf_Tour_ergibt_dieselbe_Seite()
    {
        foreach (int tour in new[] { 0, 2 })
        {
            string ordner = NeuerOrdner();
            try
            {
                string seite, vorher;
                using (var s = new Spieler(ordner, 7))
                {
                    seite = SpielstandSeitenTests.GeheLos(s, tour);
                    Ist.Gleich(tour == 2 ? "expedition" : "berg", seite, "erste Seite der Tour");
                    if (tour == 2) { int vor = s.Werte("expedition")["gruppen"]!.AsArray().Count; SpielstandSeitenTests.TeileEin(s); Ist.Wahr(s.Werte("expedition")["gruppen"]!.AsArray().Count >= vor, "einer macht etwas anderes"); }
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
                s.Sende("start", "neue_tour"); var kopf = s.Werte("team")["leute"]![0]!["gesicht"]!;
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
