using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using MountainMaster.Kern;

namespace MountainMaster.Tests;

/// <summary>Sprachdateien (P330, S0.2): Kein Text steht im Code, alle Texte kommen aus spiel/texte/en.json und de.json, umschaltbar in den Einstellungen.</summary>
public static class TexteTests
{
    private static string Spiel => Ort.Spiel(Ort.Wurzel());

    private static IEnumerable<string> Quellen(string ordner, params string[] endungen) =>
        Directory.EnumerateFiles(ordner, "*", SearchOption.AllDirectories)
            .Where(f => endungen.Contains(Path.GetExtension(f)) && !f.Contains(Path.DirectorySeparatorChar + "obj" + Path.DirectorySeparatorChar) && !f.Contains(Path.DirectorySeparatorChar + "bin" + Path.DirectorySeparatorChar));

    private static (Spielkern Kern, List<JsonObject> Antworten) Neu(string wurzel, string? einstellungen = null)
    {
        var kern = new Spielkern(wurzel, 1, null, einstellungen);
        kern.Starte();
        var antworten = new List<JsonObject>();
        kern.Bruecke.AnOberflaeche += t => antworten.Add(JsonNode.Parse(t)!.AsObject());
        return (kern, antworten);
    }

    private static void Sende(Spielkern k, string seite, string art) =>
        k.Bruecke.VonOberflaeche($"{{\"seite\":\"{seite}\",\"art\":\"{art}\",\"daten\":{{}}}}");

    private static JsonObject Letzte(List<JsonObject> antw, string seite, string art) =>
        antw.Last(a => a["seite"]!.GetValue<string>() == seite && a["art"]!.GetValue<string>() == art)["daten"]!.AsObject();

    private static string TexteOrdner(string wurzel) => Path.Combine(wurzel, "spiel", "texte");

    // ---- Die Dateien ----------------------------------------------------------------------------------------------------

    [Pruefung]
    public static void Die_Sprachdateien_sind_vollstaendig_und_stimmig()
    {
        var (kern, _) = Neu(Ort.Wurzel());
        Ist.Wahr(kern.Bericht.Ok, "keine Fehler beim Start: " + kern.Bericht);
        Ist.Wahr(!kern.Bericht.Meldungen.Any(m => m.Datei.StartsWith("texte/")), "keine Hinweise zu den Sprachdateien (unbekannte Schlüssel, andere Lücken): " + kern.Bericht);
        Ist.Wahr(kern.Texte.Schluessel.Count > 50, "Englisch hat die Texte");
        foreach (var k in kern.Texte.Schluessel)
            Ist.Wahr(Regex.IsMatch(k, @"^[a-z][a-z_0-9]*\.[a-z][a-z_0-9]*$"), "Schlüssel hat die Form seite.name: " + k);
    }

    [Pruefung]
    public static void Fehlt_ein_deutscher_Text_gilt_der_englische()
    {
        var t = Texte.Aus(new Dictionary<string, string> { ["a.eins"] = "One {n}", ["a.zwei"] = "Two", ["a.drei"] = "Three" },
                          new Dictionary<string, string> { ["a.eins"] = "Eins {n}", ["a.zwei"] = "" });
        Ist.Gleich("One 5", t.Hole("a.eins", ("n", 5)), "Englisch ist die Grundsprache");
        Ist.Wahr(t.WaehleSprache("de"), "Deutsch kennt das Spiel");
        Ist.Gleich("Eins 5", t.Hole("a.eins", ("n", 5)), "Deutsch, wo es einen Text gibt (Lücke gefüllt)");
        Ist.Gleich("Two", t.Hole("a.zwei"), "leer heißt noch nicht übersetzt, dann gilt Englisch");
        Ist.Gleich("Three", t.Hole("a.drei"), "fehlt, dann gilt Englisch");
        Ist.Wahr(!t.WaehleSprache("fr"), "eine unbekannte Sprache wird abgelehnt");
        Ist.Gleich("de", t.Sprache, "und die Sprache bleibt, wie sie war");
        Ist.Gleich("[a.vier]", t.Hole("a.vier"), "ein Schlüssel ohne englischen Text fällt sichtbar auf");
        Ist.Folge(new[] { "a.vier" }, t.Fehlende, "und wird gemerkt");
    }

    [Pruefung]
    public static void Deutsch_darf_leer_sein_oder_fehlen()
    {
        string wurzel = Ort.Kopie(Ort.Wurzel());
        try
        {
            string de = Path.Combine(TexteOrdner(wurzel), "de.json");
            foreach (string inhalt in new[] { "{}", "", null! })
            {
                if (inhalt is null) File.Delete(de); else File.WriteAllText(de, inhalt);
                var (kern, _) = Neu(wurzel);
                Ist.Wahr(kern.Bericht.Ok, $"kein Fehler, wenn Deutsch '{inhalt ?? "fehlt"}' ist: " + kern.Bericht);
                kern.Texte.WaehleSprache("de");
                Ist.Gleich("Roll the die", kern.Texte.Hole("leer.wuerfeln"), "dann gilt Englisch");
                Ist.Wahr(kern.Texte.Fehlende.Count == 0, "nichts fehlt");
            }
        }
        finally { Ort.Aufraeumen(wurzel); }
    }

    [Pruefung]
    public static void Fehler_in_den_Sprachdateien_werden_gemeldet()
    {
        string wurzel = Ort.Kopie(Ort.Wurzel());
        try
        {
            string de = Path.Combine(TexteOrdner(wurzel), "de.json");
            File.WriteAllText(de, "{\"leer.wuerfeln\":\"Los\",\"leer.wurf\":\"Wurf {falsch}\",\"gibt.es.nicht\":\"x\",\"allgemein.zurueck\":5}");
            var (kern, _) = Neu(wurzel);
            Ist.Wahr(kern.Bericht.Ok, "nur Hinweise, das Spiel läuft: " + kern.Bericht);
            var schluessel = kern.Bericht.Meldungen.Where(m => m.Datei == "texte/de.json").Select(m => m.Schluessel).OrderBy(x => x).ToList();
            Ist.Folge(new[] { "texte.kein_text", "texte.luecken", "texte.unbekannter_schluessel" }, schluessel, "drei Hinweise");
            kern.Texte.WaehleSprache("de");
            Ist.Gleich("Los", kern.Texte.Hole("leer.wuerfeln"), "der gute Text gilt");
            Ist.Gleich("Roll {nr} gave {augen} (value {wert}).", kern.Texte.Hole("leer.wurf"), "andere Lücken: Englisch gilt");
            Ist.Gleich("Back", kern.Texte.Hole("allgemein.zurueck"), "kein Text: Englisch gilt");

            File.WriteAllText(de, "{kaputt");
            var (k2, _) = Neu(wurzel);
            Ist.Wahr(k2.Bericht.Meldungen.Any(m => m.Datei == "texte/de.json" && m.Schluessel == "laden.kaputt_stelle" && m.Schwere == Schwere.Hinweis), "kaputtes Deutsch ist ein Hinweis: " + k2.Bericht);

            File.Delete(Path.Combine(TexteOrdner(wurzel), "en.json"));
            var (k3, _) = Neu(wurzel);
            Ist.Wahr(!k3.Bericht.Ok && k3.Bericht.Meldungen.Any(m => m.Datei == "texte/en.json" && m.Schluessel == "laden.fehlt" && m.Schwere == Schwere.Fehler), "fehlendes Englisch ist ein Fehler: " + k3.Bericht);
        }
        finally { Ort.Aufraeumen(wurzel); }
    }

    // ---- Umschalten über die Brücke -------------------------------------------------------------------------------------

    [Pruefung("gegend")]   // startet den Kern mit Laden der Gegend
    public static void Die_Sprache_laesst_sich_umschalten_und_bleibt_gemerkt()
    {
        string wurzel = Ort.Wurzel();
        string ordner = Path.Combine(Path.GetTempPath(), "mm_einst_" + Guid.NewGuid().ToString("N")[..8]);
        try
        {
            var (kern, antw) = Neu(wurzel, ordner);
            Sende(kern, "einstellungen", "start_fragen");
            Ist.Gleich("en", Letzte(antw, "einstellungen", "texte")["sprache"]!.GetValue<string>(), "Start auf Englisch");
            Ist.Gleich("Settings", Letzte(antw, "einstellungen", "texte")["texte"]!["einstellungen.titel"]!.GetValue<string>(), "englischer Titel");
            Ist.Gleich("English", Letzte(antw, "einstellungen", "einstellungen")["sprache_name"]!.GetValue<string>(), "Name der Sprache");

            antw.Clear();
            Sende(kern, "einstellungen", "sprache_naechste");
            Ist.Folge(new[] { "texte", "einstellungen" }, antw.Select(a => a["art"]!.GetValue<string>()).ToList(), "Texte und Einstellungen kommen neu");
            var texte = Letzte(antw, "einstellungen", "texte");
            Ist.Gleich("de", texte["sprache"]!.GetValue<string>(), "jetzt Deutsch");
            Ist.Gleich("Einstellungen", texte["texte"]!["einstellungen.titel"]!.GetValue<string>(), "deutscher Titel");
            Ist.Gleich("Zurück", texte["texte"]!["allgemein.zurueck"]!.GetValue<string>(), "allgemeine Texte sind dabei");
            Ist.Gleich("Deutsch", Letzte(antw, "einstellungen", "einstellungen")["sprache_name"]!.GetValue<string>(), "Name der Sprache");
            Ist.Wahr(File.Exists(Path.Combine(ordner, Einstellungen.Dateiname)), "die Wahl wird gespeichert");

            // Zurück zur leeren Seite, dort gilt jetzt Deutsch
            antw.Clear();
            Sende(kern, "einstellungen", "zurueck");
            Ist.Gleich("leer", Letzte(antw, "einstellungen", "zeige")["seite"]!.GetValue<string>(), "Zurück zeigt die leere Seite");
            Sende(kern, "leer", "start_fragen");
            Ist.Gleich("Würfeln", Letzte(antw, "leer", "texte")["texte"]!["leer.wuerfeln"]!.GetValue<string>(), "Knopf auf Deutsch");
            Ist.Wahr(Letzte(antw, "leer", "texte")["texte"]!.AsObject().All(p => !p.Key.StartsWith("einstellungen.")), "Texte anderer Seiten kommen nicht mit");

            // Neuer Start, die Wahl gilt noch
            var (neu, antw2) = Neu(wurzel, ordner);
            Ist.Gleich("de", neu.Texte.Sprache, "nach dem Neustart noch Deutsch");
            Sende(neu, "einstellungen", "sprache_vorher");
            Ist.Gleich("en", Letzte(antw2, "einstellungen", "texte")["sprache"]!.GetValue<string>(), "Pfeil links geht zurück auf Englisch");
            Sende(neu, "einstellungen", "sprache_vorher");
            Ist.Gleich("de", Letzte(antw2, "einstellungen", "texte")["sprache"]!.GetValue<string>(), "und im Kreis weiter");
        }
        finally { Ort.Aufraeumen(ordner); }
    }

    [Pruefung]
    public static void Kaputte_Einstellungen_gelten_nicht_und_stoeren_nicht()
    {
        string ordner = Path.Combine(Path.GetTempPath(), "mm_einst_" + Guid.NewGuid().ToString("N")[..8]);
        try
        {
            Directory.CreateDirectory(ordner);
            File.WriteAllText(Path.Combine(ordner, Einstellungen.Dateiname), "{\"sprache\":\"klingonisch\"");
            var (kern, _) = Neu(Ort.Wurzel(), ordner);
            Ist.Gleich("en", kern.Texte.Sprache, "Englisch bleibt");
            Ist.Wahr(kern.Bericht.Ok && kern.Bericht.Meldungen.Any(m => m.Datei == "einstellungen.json"), "nur ein Hinweis: " + kern.Bericht);
            File.WriteAllText(Path.Combine(ordner, Einstellungen.Dateiname), "{\"sprache\":\"klingonisch\"}");
            var (k2, _) = Neu(Ort.Wurzel(), ordner);
            Ist.Gleich("en", k2.Texte.Sprache, "eine unbekannte Sprache wird nicht übernommen");
        }
        finally { Ort.Aufraeumen(ordner); }
    }

    [Pruefung("gegend")]   // startet den Kern mit Laden der Gegend
    public static void Meldungen_beim_Laden_stehen_in_der_gewaehlten_Sprache()
    {
        string wurzel = Ort.Kopie(Ort.Wurzel());
        try
        {
            File.Delete(Path.Combine(wurzel, "daten", "wetter.json"));
            var (kern, antw) = Neu(wurzel);
            Sende(kern, "leer", "start_fragen");
            var m = Letzte(antw, "leer", "kern_bereit")["meldungen"]!.AsArray().Select(x => x!.GetValue<string>()).ToList();
            Ist.Folge(new[] { "Error with daten/wetter.json. The file is missing." }, m, "englische Meldung");
            kern.Texte.WaehleSprache("de");
            antw.Clear();
            Sende(kern, "leer", "start_fragen");
            m = Letzte(antw, "leer", "kern_bereit")["meldungen"]!.AsArray().Select(x => x!.GetValue<string>()).ToList();
            Ist.Folge(new[] { "Fehler bei daten/wetter.json. Die Datei fehlt." }, m, "deutsche Meldung");
        }
        finally { Ort.Aufraeumen(wurzel); }
    }

    [Pruefung]
    public static void Jede_Seite_schickt_alle_ihre_Texte()
    {
        var (kern, _) = Neu(Ort.Wurzel());
        foreach (var seite in kern.Bruecke.Seiten.Where(s => s.Name != Bruecke.FehlerSeite))
        {
            Ist.Wahr(seite.Liefert.Any(a => a.Art == "texte"), $"Seite {seite.Name} liefert texte");
            var texte = kern.Texte.FuerSeite(seite.Name);
            var erwartet = kern.Texte.Schluessel.Where(k => k.StartsWith(seite.Name + ".") || k.StartsWith("allgemein.")).OrderBy(k => k).ToList();
            Ist.Wahr(erwartet.Count > 0, $"Seite {seite.Name} hat Texte");
            Ist.Folge(erwartet, texte.Select(p => p.Key).ToList(), $"Seite {seite.Name} bekommt ihre und die allgemeinen Texte");
        }
    }

    // ---- Kein Text im Code ----------------------------------------------------------------------------------------------

    private static readonly Regex Schluessel = new("\"([a-z][a-z_0-9]*\\.[a-z][a-z_0-9]*)\"", RegexOptions.Compiled);
    private static readonly string[] Dateiendungen = { "json", "bin", "cs", "md", "txt", "neu", "html", "js", "css", "local" };
    private static readonly Regex ZweiWorte = new(@"[A-Za-zÄÖÜäöüß]{2,}[ ]+[A-Za-zÄÖÜäöüß]{2,}", RegexOptions.Compiled);

    private static IEnumerable<string> SchluesselIn(string text, Regex muster) =>
        muster.Matches(text).Select(m => m.Groups[1].Value).Where(k => !Dateiendungen.Contains(k[(k.LastIndexOf('.') + 1)..]));

    private static string OhneKommentare(string text) =>
        Regex.Replace(Regex.Replace(text, @"/\*.*?\*/", "", RegexOptions.Singleline), @"(^|[^:""'])//[^\n]*", "$1");

    private static HashSet<string> Verwendete()
    {
        var s = new HashSet<string>();
        foreach (string f in Quellen(Path.Combine(Spiel, "kern"), ".cs").Concat(Quellen(Path.Combine(Spiel, "fenster"), ".cs")))
            foreach (string k in SchluesselIn(OhneKommentare(File.ReadAllText(f)), Schluessel)) s.Add(k);
        foreach (string f in Quellen(Path.Combine(Spiel, "oberflaeche"), ".js"))
            foreach (string k in SchluesselIn(OhneKommentare(File.ReadAllText(f)), new Regex("'([a-z][a-z_0-9]*\\.[a-z][a-z_0-9]*)'")))
                s.Add(k);
        foreach (string f in Quellen(Path.Combine(Spiel, "oberflaeche"), ".html"))
            foreach (Match m in Regex.Matches(File.ReadAllText(f), @"data-t(?:-alt|-label)?=""([^""]+)"""))
                s.Add(m.Groups[1].Value);
        return s;
    }

    [Pruefung]
    public static void Jeder_Schluessel_im_Code_hat_einen_englischen_Text_und_jeder_Text_wird_gebraucht()
    {
        var (kern, _) = Neu(Ort.Wurzel());
        var verwendet = Verwendete();
        var fehlt = verwendet.Where(k => !kern.Texte.Gibt(k)).OrderBy(k => k).ToList();
        Ist.Wahr(fehlt.Count == 0, "Schlüssel im Code ohne englischen Text: " + string.Join(", ", fehlt));
        var unbenutzt = kern.Texte.Schluessel.Where(k => !verwendet.Contains(k)).OrderBy(k => k).ToList();
        Ist.Wahr(unbenutzt.Count == 0, "Texte, die niemand braucht: " + string.Join(", ", unbenutzt));
        Ist.Wahr(kern.Texte.Fehlende.Count == 0, "kein Schlüssel fehlte beim Start: " + string.Join(", ", kern.Texte.Fehlende));
    }

    [Pruefung]
    public static void In_der_Oberflaeche_steht_kein_Text()
    {
        string ober = Path.Combine(Spiel, "oberflaeche");
        foreach (string f in Quellen(ober, ".html"))
        {
            string h = File.ReadAllText(f);
            h = Regex.Replace(h, @"<!--.*?-->|<script.*?</script>|<style.*?</style>", "", RegexOptions.Singleline);
            string sichtbar = Regex.Replace(h, @"<[^>]*>", "").Trim();
            Ist.Wahr(sichtbar.Length == 0, $"{Path.GetFileName(f)} enthält Text: {sichtbar[..Math.Min(sichtbar.Length, 60)]}");
            foreach (Match m in Regex.Matches(h, @"(?<![-\w])(alt|title|aria-label|placeholder)=""([^""]+)"""))
                Ist.Wahr(false, $"{Path.GetFileName(f)}: Attribut {m.Groups[1].Value} hat Text '{m.Groups[2].Value}', dafür gibt es data-t-alt und data-t-label");
        }
        foreach (string f in Quellen(ober, ".js"))
        {
            string code = OhneKommentare(File.ReadAllText(f)).Replace("'use strict'", "");
            foreach (Match m in Regex.Matches(code, @"'([^'\n]*)'|""([^""\n]*)""|`([^`]*)`"))
            {
                string wert = m.Value;
                Ist.Wahr(!ZweiWorte.IsMatch(wert), $"{Path.GetFileName(f)} enthält Text: {wert}");
            }
        }
    }

    [Pruefung]
    public static void Im_Kern_stehen_keine_Texte_fuer_den_Spieler()
    {
        string kern = Path.Combine(Spiel, "kern");
        // Diese Dateien bauen Texte, die der Spieler sieht. Beschreibungen für Entwickler (Seiten, Brücke, Prüfprotokolle) sind kein Spieltext.
        var dateien = new List<string> { "Spielkern.cs", "Einstellungen.cs", "Texte.cs", "Daten/DatenLader.cs", "Daten/Massiv.cs", "Spielstand/SpielstandDatei.cs", "Spielstand/Spielstand.cs" };
        foreach (string d in dateien)
        {
            foreach (var (zeile, nr) in OhneKommentare(File.ReadAllText(Path.Combine(kern, d))).Split('\n').Select((z, i) => (z, i + 1)))
            {
                if (zeile.Contains("throw new KeyNotFoundException") || zeile.Contains("throw new InvalidCastException")) continue;   // Fehler für Programmierer, der Spieler sieht sie nie
                foreach (Match m in Regex.Matches(zeile, @"\$?""([^""\\]|\\.)*"""))
                    Ist.Wahr(!ZweiWorte.IsMatch(m.Value), $"{d} Zeile {nr} enthält Text: {m.Value}");
            }
        }
        foreach (string f in Directory.GetFiles(Path.Combine(kern, "Seiten"), "*.cs"))
            foreach (Match m in Regex.Matches(OhneKommentare(File.ReadAllText(f)), @"\]\s*=\s*\$?""[^""]*[A-Za-z]+ [A-Za-z]+[^""]*"""))
                Ist.Wahr(false, $"{Path.GetFileName(f)} schickt einen festen Text an die Oberfläche: {m.Value}");
    }
}
