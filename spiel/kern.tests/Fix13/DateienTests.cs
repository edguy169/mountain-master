using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Seiten;

namespace MountainMaster.Tests;

/// <summary>FIX-13 Teil C, kaputte Dateien und innere Fehler: 20, 73, 74, 130, 131, 132. Der Ordner des Spiels ist nachgebaut, mit Verweisen auf die echten Dateien.</summary>
public static class DateienTests
{
    private static string S(JsonNode? n) => n?.GetValue<string>() ?? "";
    private static void Kopiere(string von, string nach) { Directory.CreateDirectory(nach); foreach (string f in Directory.GetFiles(von)) File.CreateSymbolicLink(Path.Combine(nach, Path.GetFileName(f)), f); foreach (string d in Directory.GetDirectories(von)) Directory.CreateSymbolicLink(Path.Combine(nach, Path.GetFileName(d)), d); }
    private static void Ersetze(string datei, string inhalt) { File.Delete(datei); File.WriteAllText(datei, inhalt); }
    /// <summary>daten und texte mit einzelnen Dateien, massive mit dem Index und den Ordnern der Karten.</summary>
    private static void Mit(Action<string> kaputt, Action<SeitenTests.Spieler, JsonObject> pruefe)
    {
        string w = Path.Combine(Path.GetTempPath(), "mm_dateien_" + Guid.NewGuid().ToString("N")), echt = Ort.Wurzel();
        try
        {
            Kopiere(Path.Combine(echt, "daten"), Path.Combine(w, "daten")); Kopiere(Path.Combine(echt, "massive"), Path.Combine(w, "massive")); Directory.CreateDirectory(Path.Combine(w, "spiel")); Kopiere(Path.Combine(echt, "spiel", "texte"), Path.Combine(w, "spiel", "texte"));
            kaputt(w); string ordner = SeitenTests.NeuerOrdner(); try { using var s = new SeitenTests.Spieler(ordner, 3, w); pruefe(s, s.Werte("start")); } finally { Ort.Aufraeumen(ordner); }
        }
        finally { foreach (string d in new[] { "massive", "daten" }) if (Directory.Exists(Path.Combine(w, d))) foreach (string x in Directory.GetDirectories(Path.Combine(w, d))) if (new DirectoryInfo(x).LinkTarget is not null) Directory.Delete(x); else Directory.Delete(x, true); if (Directory.Exists(w)) Directory.Delete(w, true); }
    }
    private static string Meldungen(JsonObject start) => string.Join(" | ", start["meldungen"]!.AsArray().Select(S));
    /// <summary>Der Ordner einer Karte, in dem man einzelne Dateien ersetzen darf.</summary>
    private static string Eigener(string w, string karte) { string p = Path.Combine(w, "massive", karte), echt = new DirectoryInfo(p).LinkTarget!; Directory.Delete(p); Kopiere(echt, p); return p; }

    [Pruefung] public static void Heil_steht_nichts_auf_der_Startseite() => Mit(_ => { }, (s, start) => Ist.Gleich("", Meldungen(start), "alles in Ordnung"));

    [Pruefung] public static void F20_Ein_kaputtes_Abenteuer_haelt_den_Start_nicht_auf()
    {
        string karte = Directory.GetDirectories(Path.Combine(Ort.Wurzel(), "massive"), "abenteuer_*").Select(d => Path.GetFileName(d)!).FirstOrDefault() ?? "";
        if (karte.Length == 0) { string o = Path.Combine(Path.GetTempPath(), "mm_f20_" + Guid.NewGuid().ToString("N")); try { using var s = new SeitenTests.Spieler(); if (s.Kern.Abenteuerliste.Count == 0) return; Aus(o, s.Kern.Abenteuerliste[0].Pfad); } finally { if (Directory.Exists(o)) Directory.Delete(o, true); } return; }
        foreach (string inhalt in new[] { "{\"ziel\":", "{}", "" }) Mit(w => Ersetze(Path.Combine(Eigener(w, karte), "karte.json"), inhalt), (s, start) => { Ist.Wahr(Meldungen(start).Contains(karte, StringComparison.Ordinal), "die Datei steht da: " + Meldungen(start)); s.Sende("start", "neue_tour"); Ist.Wahr(s.Kern.Werte.Bereit, "und man kann spielen"); });
    }
    /// <summary>Die Liste der Abenteuer allein, mit einer Karte, an der nacheinander alles fehlt.</summary>
    private static void Aus(string o, string quelle)
    {
        string name = Path.GetFileName(quelle); Kopiere(quelle, Path.Combine(o, name)); File.WriteAllText(Path.Combine(o, "index.json"), new JsonArray(new JsonObject { ["art"] = "Abenteuer", ["ordner"] = name }, new JsonObject { ["art"] = "Abenteuer" }, 5).ToJsonString()); string karte = Path.Combine(o, name, "karte.json"), heil = File.ReadAllText(karte); using var s = new SeitenTests.Spieler(); var regeln = s.Kern.Abenteuerregeln;
        int Liste(out string m) { var b = new LadeBericht(); int n = MountainMaster.Kern.Abenteuer.Abenteuerkarte.Liste(new[] { o }, regeln, b).Count; m = string.Join(" | ", b.Meldungen); Ist.Wahr(b.Ok, "spielen geht"); return n; }
        Ist.Gleich(1, Liste(out string m0), m0); foreach (string inhalt in new[] { heil[..(heil.Length / 2)], "{}", "", "[]" }) { Ersetze(karte, inhalt); Ist.Gleich(0, Liste(out string m), "die Karte fehlt in der Auswahl"); Ist.Wahr(m.Contains(name, StringComparison.Ordinal), "und die Datei steht da: " + m); } Ersetze(Path.Combine(o, "index.json"), "[{"); Ist.Gleich(0, Liste(out string mi), ""); Ist.Wahr(mi.Contains("index.json", StringComparison.Ordinal), mi);
    }

    [Pruefung] public static void F74_Eine_kaputte_Karte_wird_gemeldet()
    {
        foreach (var (datei, inhalt) in new[] { ("routen.json", "[{"), ("routen.json", "{}"), ("massiv.json", null) }) Mit(w => { string p = Path.Combine(Eigener(w, "massiv_09_yosemite"), datei); if (inhalt is null) File.Delete(p); else Ersetze(p, inhalt); }, (s, start) => { string m = Meldungen(start); if (inhalt is null && m.Length == 0) return; Ist.Wahr(m.Contains("yosemite", StringComparison.Ordinal) && m.Contains(datei, StringComparison.Ordinal), $"{datei}: {m}"); });
    }

    [Pruefung] public static void F130_Fehlende_und_leere_Texte_werden_gemeldet()
    {
        foreach (string datei in new[] { "de.json", "gegenden.de.json", "gegenden.en.json", "karriere_geld.de.json", "berg.en.json", "abenteuer.en.json", "en.json" }) foreach (bool leer in new[] { false, true })
            Mit(w => { string p = Path.Combine(w, "spiel", "texte", datei); File.Delete(p); if (leer) File.WriteAllText(p, ""); }, (s, start) => Ist.Wahr(Meldungen(start).Contains(datei, StringComparison.Ordinal), $"{datei} {(leer ? "leer" : "fehlt")}: {Meldungen(start)}"));
    }

    [Pruefung] public static void F131_Ein_fehlender_Eintrag_steht_mit_Datei_und_Namen_da()
    {
        int n = 0; foreach (string datei in new[] { "koerper", "bewegung", "entscheiden_am_berg", "wetter", "szenen", "abenteuer", "ausruestung", "planung", "gesichter" })
        {
            string p = Path.Combine(Ort.Wurzel(), "daten", datei + ".json"); if (!File.Exists(p) || JsonNode.Parse(File.ReadAllText(p)) is not JsonObject o) continue; string was = o.Select(x => x.Key).Last(k => k != "hinweis"); o.Remove(was); n++;
            Mit(w => Ersetze(Path.Combine(w, "daten", datei + ".json"), o.ToJsonString()), (s, start) => { string m = Meldungen(start); Ist.Wahr(m.Contains(datei + ".json", StringComparison.Ordinal) && m.Contains(was, StringComparison.Ordinal), $"{datei}/{was}: {m}"); Ist.Wahr(!start["daten_ok"]!.GetValue<bool>(), "so kann man nicht spielen"); s.Sende("start", "neue_tour"); });
        }
        Ist.Wahr(n > 5, "genug Dateien");
    }

    [Pruefung] public static void F132_Nicht_gespeicherte_Einstellungen_stehen_da()
    {
        string ordner = SeitenTests.NeuerOrdner(); try { using var s = new SeitenTests.Spieler(ordner, 3); s.Sende("einstellungen", "start_fragen"); Ist.Gleich("", S(s.Werte("einstellungen")["meldung"]), "es ging"); Directory.CreateDirectory(Path.Combine(ordner, "einstellungen.json.neu")); s.Sende("einstellungen", "zeile_aendern", new JsonObject { ["zeile"] = "einheiten", ["richtung"] = 1 }); Ist.Wahr(S(s.Werte("einstellungen")["meldung"]).Contains("could not be saved", StringComparison.Ordinal), "der Spieler erfährt es"); Directory.Delete(Path.Combine(ordner, "einstellungen.json.neu")); s.Sende("einstellungen", "zeile_aendern", new JsonObject { ["zeile"] = "einheiten", ["richtung"] = 1 }); Ist.Gleich("", S(s.Werte("einstellungen")["meldung"]), "danach ist es weg"); } finally { Ort.Aufraeumen(ordner); }
    }

    /// <summary>Eine Seite, bei der mitten im Klick etwas schiefgeht: Der Monat ist schon neu, dann fehlt etwas.</summary>
    private sealed class KaputteSeite : WerteSeite
    {
        public KaputteSeite(Spielkern kern) : base(kern, "kaputt", "Probe", new Angabe("monat", Typ.Text, "der Monat")) => Auswahl("klick", "geht schief", _ => { W.ZielAendern("monat", 1); throw new KeyNotFoundException("Probe"); });
        protected override JsonObject Werte() => new() { ["monat"] = Spieltestzeile(W.Ziel(), "monat") };
        private static string Spieltestzeile(JsonObject z, string id) => S(z["zeilen"]!.AsArray().First(x => S(x!["id"]) == id)!["wert"]);
    }
    [Pruefung] public static void F73_Ein_innerer_Fehler_gibt_einen_Satz_und_laesst_alles_wie_es_war()
    {
        var kern = new Spielkern(Ort.Wurzel(), 5); kern.Bruecke.Registriere(new KaputteSeite(kern)); kern.Starte(); var post = new List<JsonObject>(); kern.Bruecke.AnOberflaeche += t => post.Add(JsonNode.Parse(t)!.AsObject()); void Sende(string seite, string art) { post.Clear(); kern.Bruecke.VonOberflaeche(Bruecke.Nachricht(seite, art, new JsonObject())); }
        Sende("start", "neue_tour"); Sende("kaputt", "start_fragen"); string vorher = S(post.Last(x => S(x["art"]) == "werte")["daten"]!["monat"]); Sende("kaputt", "klick");
        var f = post.Single(x => S(x["seite"]) == Bruecke.FehlerSeite)["daten"]!; Ist.Wahr(S(f["text"]).StartsWith("That did not work", StringComparison.Ordinal), "ein kurzer Satz"); Ist.Wahr(S(f["grund"]).Contains("Probe", StringComparison.Ordinal) && !S(f["text"]).Contains("Probe", StringComparison.Ordinal), "der Grund steht nur im Protokoll"); Ist.Gleich(vorher, S(post.Last(x => S(x["art"]) == "werte")["daten"]!["monat"]), "die alte Wahl steht wieder da");
    }
}
