using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Seiten;
using static MountainMaster.Tests.SeitenTests;

namespace MountainMaster.Tests.Fix14;

/// <summary>Laden und Speichern aus FIX-14, Punkte 70 bis 83. Jede Prüfung war vor der Behebung rot.</summary>
public static class Fix14SpeichernTests
{
    private static JsonObject O(string k, JsonNode v) => new() { [k] = v };
    /// <summary>Speichern, das Spiel zumachen und in einem neuen wieder laden. Gibt den neuen Spieler, geprüft ist, dass dieselbe Seite dasselbe zeigt.</summary>
    private static Spieler Neu(Spieler s, string ordner, string wo)
    {
        var k = s.Kern; string seite = k.Ablauf.Seite, ueber = k.Ablauf.Offen ?? "", hier = ueber.Length > 0 ? ueber : seite, vorher = s.Werte(hier).ToJsonString(); Ist.Wahr(k.Speichere(), wo + ": gespeichert"); s.Dispose(); var n = new Spieler(ordner, 99);
        Ist.Wahr(n.Kern.LadeStand(n.Kern.Standkennung), wo + ": geladen, " + n.Kern.SpielstandMeldung); Ist.Gleich(seite, n.Kern.Ablauf.Seite, wo + ": dieselbe Seite"); Ist.Gleich(ueber, n.Kern.Ablauf.Offen ?? "", wo + ": dasselbe Fenster darüber"); Ist.Gleich(vorher, n.Werte(hier).ToJsonString(), wo + ": dieselben Werte"); return n;
    }
    private static void Im(Action<string> was) { string ordner = NeuerOrdner(); try { was(ordner); } finally { Ort.Aufraeumen(ordner); } }

    /// <summary>Punkt 70: Auf allen vier Seiten, auf denen man die Figur einer Kindheit anlegt.</summary>
    [Pruefung]
    public static void Beim_Anlegen_der_Kindheitsfigur_geht_Speichern_und_Laden() => Im(ordner =>
    {
        foreach (string art in new[] { "kindheit", "achtzehn" })
        {
            var s = new Spieler(ordner, 7); try
            {
                s.Sende("start", "karriere"); s.Sende("karriere", art); var seiten = new List<string>();
                for (int i = 0; i < 40 && s.Kern.Ablauf.Seite != Seitennamen.Kindheit; i++) { string hier = s.Kern.Ablauf.Seite; if (!seiten.Contains(hier)) { seiten.Add(hier); s = Neu(s, ordner, art + "/" + hier); } s.Sende(hier, s.Werte(hier)["kann_weiter"]!.GetValue<bool>() ? "weiter" : "wuerfeln"); }
                Ist.Gleich(4, seiten.Count, "alle vier Seiten: " + string.Join(", ", seiten)); Ist.Gleich(Seitennamen.Kindheit, s.Kern.Ablauf.Seite, "danach beginnt sie"); s = Neu(s, ordner, "Kindheit");
                // Punkt 78: Zwischen zwei Touren fragt Beenden nach. Punkt 83: In der Liste steht kein falsches Jahr. Punkt 77: Noch einmal speichern bleibt derselbe Spielstand
                Ist.Gleich("", s.Kern.Spielstaende[0].Angaben!.Tag, "kein Rechenjahr in der Liste"); int vorher = s.Kern.Spielstaende.Count; Ist.Wahr(s.Kern.Speichere() && s.Kern.Speichere(), "zweimal gespeichert"); Ist.Gleich(vorher, s.Kern.Spielstaende.Count, "immer noch derselbe Spielstand"); Ist.Wahr(s.Kern.Rueckfrage is null, "ohne Frage");
                if (art == "kindheit") { s.Sende("kindheit", "antwort", O("nr", 0)); Ist.Wahr(!s.Kern.Werte.TourLaeuft && !s.Kern.Beende() && s.Kern.Rueckfrage is { Art: Rueckfragenart.Beenden }, "Beenden fragt nach"); }
            }
            finally { s.Dispose(); }
        }
    });

    /// <summary>Punkt 79 und Prüfer 9, Fund 57: Vor und auf der Tour kommt jede Seite so wieder, wie sie war, auch die gewählte Route.</summary>
    [Pruefung]
    public static void Auf_jeder_Seite_gespeichert_steht_man_nach_dem_Laden_wieder_dort() => Im(ordner =>
    {
        var s = new Spieler(ordner, 7); try
        {
            var da = new List<string>(); void Hier(string wo) { s = Neu(s, ordner, wo); da.Add(wo); }
            s.Sende("start", "neue_tour"); SpielstandSeitenTests.WaehleTod(s, false); Hier("Ziel"); s.Sende("ziel", "gegend"); Hier("Gegend"); s.Sende("gegend", "schliessen"); s.Sende("ziel", "in_3d"); Warte(s); var liste = s.Werte("route")["routen"]!.AsArray(); string id = liste.First(r => !r!["an"]!.GetValue<bool>())!["id"]!.GetValue<string>(); s.Sende("route", "waehlen", O("id", id));
            Ist.Wahr(s.Kern.Speichere(), "auf der Routenseite gespeichert"); s.Dispose(); s = new Spieler(ordner, 99); Ist.Wahr(s.Kern.LadeStand(s.Kern.Standkennung), "geladen"); Ist.Gleich(Seitennamen.Route, s.Kern.Ablauf.Seite, "die Routenseite"); Warte(s); var nachher = s.Werte("route"); Ist.Gleich(id, nachher["routen"]!.AsArray().FirstOrDefault(r => r!["an"]!.GetValue<bool>())?["id"]?.GetValue<string>() ?? "keine", "dieselbe Route ist gewählt"); Ist.Wahr(nachher["planen"]!.GetValue<string>().Length > 0, "mit dem Knopf zum Planen");
            s.Sende("route", "zurueck"); s.Sende("ziel", "weiter"); Hier("Team"); s.Sende("team", "neu"); Hier("Heimat"); while (s.Kern.Ablauf.Seite != Seitennamen.Team) { string h = s.Kern.Ablauf.Seite; if (h != "heimat" && !da.Contains(h)) Hier(h); s.Sende(h, s.Werte(h)["kann_weiter"]!.GetValue<bool>() ? "weiter" : "wuerfeln"); }
            s.Sende("team", "weiter"); Hier("Packliste");
            s.Dispose(); s = new Spieler(ordner, 7); SpielstandSeitenTests.GeheLos(s, 2); Hier("Expedition"); s.Sende("expedition", "plan"); Hier("Planung"); if (s.Werte("planung")["rollen"] is not null) { } s.Sende("planung", "seite", O("id", "expedition"));
            s.Sende("expedition", "vorraete"); Hier("Vorräte"); s.Sende("blatt", "schliessen"); s.Sende("expedition", "aendern", O("gruppe", 0)); Hier("Morgen"); s.Sende("morgen", "schliessen");
            Console.WriteLine("  " + string.Join(", ", da)); Ist.Wahr(da.Count >= 12, "genug Seiten");
        }
        finally { s.Dispose(); }
    });
    private static void Warte(Spieler s) { string hier = s.Kern.Ablauf.Seite; s.Werte(hier); s.Kern.Bruecke.VonOberflaeche(Bruecke.Nachricht("berg3d", "offen", new() { ["seite"] = hier, ["ordner"] = "", ["stand"] = "" })); Ist.Wahr(s.Kern.Ansicht.Frage is { } q && s.Kern.Ansicht.Offen(q), "die Karte ist offen"); }

    /// <summary>Punkt 72: Gemerkt heißt gespeichert, auch bevor die Tour begonnen hat.</summary>
    [Pruefung]
    public static void Eine_gemerkte_Linie_ist_nach_dem_Neustart_noch_da() => Im(ordner =>
    {
        using (var s = new Spieler(ordner, 7)) { s.Sende("start", "neue_tour"); s.Sende("ziel", "in_3d"); Warte(s); s.Sende("route", "vorschlagen"); Warte(s); if (s.Werte("linie")["vorschlaege"]!.AsArray().Count > 0) s.Sende("linie", "vorschlag", O("nr", 0)); s.Sende("linie", "merken"); Ist.Gleich(1, s.Kern.Werte.Linien.Gemerkt.Count, "gemerkt"); Ist.Wahr(s.Werte("route")["meldung"]!.GetValue<string>().Length > 0, "die Seite bestätigt es"); }
        using var n = new Spieler(ordner, 99); Ist.Wahr(n.Kern.KannLaden, "es gibt einen Spielstand"); n.Sende("start", "laden"); Ist.Gleich(1, n.Kern.Werte.Linien.Gemerkt.Count, "die Linie ist noch da");
    });

    /// <summary>Punkte 80 und 81: Jeder Schaden bekommt einen Satz ohne Worte des Rechners, und nur wenn ein Spiel läuft, heißt es, dass es so bleibt.</summary>
    [Pruefung]
    public static void Meldungen_beim_Laden_und_Speichern_sind_Saetze_fuer_Menschen() => Im(ordner =>
    {
        string pfad; using (var s = new Spieler(ordner, 7)) { SpielstandSeitenTests.GeheLos(s, 2); Ist.Wahr(s.Kern.Speichere(), "gespeichert"); pfad = s.Kern.Standpfad!; }
        string ganz = File.ReadAllText(pfad); var ohne = JsonNode.Parse(ganz)!.AsObject(); ohne["stand"] = new JsonObject(); ohne.Remove("summe"); var teil = JsonNode.Parse(ganz)!.AsObject(); teil["stand"]!.AsObject().Remove(teil["stand"]!["teile"]!.AsArray()[2]!.GetValue<string>()); teil.Remove("summe"); var falsch = JsonNode.Parse(ganz)!.AsObject(); falsch["stand"]!["werte"]!["vorher"]!["Teams"] = 5; falsch.Remove("summe");
        foreach (string sprache in new[] { "en", "de" }) foreach (var (was, text) in new[] { ("halb", ganz[..(ganz.Length / 2)]), ("ohne Inhalt", ohne.ToJsonString()), ("ein Teil fehlt", teil.ToJsonString()), ("falsche Form", falsch.ToJsonString()), ("kein Spielstand", "[1]") })
        {
            File.WriteAllText(pfad, text); using var n = new Spieler(ordner, 99); n.Kern.Texte.WaehleSprache(sprache); var w = n.Sende("start", "laden"); w = n.Werte("start"); string m = string.Join(" | ", w["meldungen"]!.AsArray().Select(x => x!.GetValue<string>())); if (!n.Kern.KannLaden) continue; Console.WriteLine($"  {was}: {m}");
            Ist.Gleich(Seitennamen.Start, n.Kern.Ablauf.Seite, was + ": man bleibt auf der Startseite"); Ist.Wahr(m.Length > 0, was + ": mit einem Satz"); Ist.Wahr(!m.Contains('(') && !m.Contains('{') && !m.Contains("Byte") && !m.Contains("line ") && !m.Contains("stays") && !m.Contains("bleibt"), was + ": ohne Worte des Rechners, " + m);
            n.Kern.Texte.WaehleSprache("en"); SpielstandSeitenTests.GeheLos(n, 2); n.Kern.Texte.WaehleSprache(sprache); Ist.Wahr(!n.Kern.LadeStand(n.Kern.Spielstaende.Last().Kennung), "auch aus dem Spiel geht es nicht"); Ist.Wahr(n.Kern.SpielstandMeldung.Contains(sprache == "en" ? "stays as it is" : "bleibt, wie es ist"), "jetzt läuft eines: " + n.Kern.SpielstandMeldung); foreach (var x in n.Kern.Spielstaende.Where(x => x.Kennung != SpielstandDatei.Erste).ToArray()) File.Delete(SpielstandDatei.Pfad(ordner, x.Kennung));
        }
    });

    /// <summary>Punkt 81: Auch kaputte Einstellungen melden sich mit einem eigenen Satz.</summary>
    [Pruefung]
    public static void Kaputte_Einstellungen_melden_sich_ohne_Rechnertext() => Im(ordner =>
    {
        Directory.CreateDirectory(ordner); File.WriteAllText(Path.Combine(ordner, Einstellungen.Dateiname), "{ \"sprache\": "); using var s = new Spieler(ordner, 7); string m = s.Werte("start")["meldungen"]!.ToJsonString(); Console.WriteLine("  " + m); Ist.Wahr(m.Contains("settings") && !m.Contains("JSON") && !m.Contains("line "), m);
    });

    /// <summary>Punkte 73, 75 und 76: Was nur kurz gilt, steht trotzdem in der Datei.</summary>
    [Pruefung]
    public static void Antwort_beim_Versorgen_Sturmnacht_und_Grund_ohne_Plan_werden_mitgespeichert()
    {
        var innen = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static;
        foreach (bool? antwort in new bool?[] { null, true, false }) { var n = new MountainMaster.Kern.Notfall.Notlage { Wer = 3, Seit = new DateTime(1970, 7, 1) }; var f = n.GetType().GetField("Versorgt1", innen)!; f.SetValue(n, antwort); var o = JsonNode.Parse(((JsonObject)n.GetType().GetMethod("Speichern", innen)!.Invoke(n, null)!).ToJsonString()); var da = n.GetType().GetMethod("Laden", innen)!.Invoke(null, new object?[] { o }); Ist.Gleich(antwort, (bool?)f.GetValue(da), "die Antwort beim Versorgen"); }
        using var s = new Spieler(null, 7); SpielstandSeitenTests.GeheLos(s, 2); var p = typeof(MountainMaster.Kern.Leiten.Expedition).GetProperty("Sturmnacht")!; p.SetValue(s.Kern.Expedition!, (0, 1, 2, 1)); var kp = typeof(Spielkern).GetProperty("KeinPlan")!; kp.SetValue(s.Kern, Planhindernis.ZuWeit);
        var stand = s.Kern.Speicherstand(); using var z = new Spieler(null, 8); z.Kern.Uebernehme(stand); Ist.Gleich("(0, 1, 2, 1)", p.GetValue(z.Kern.Expedition!)?.ToString() ?? "nichts", "die Sturmnacht"); Ist.Gleich(Planhindernis.ZuWeit, z.Kern.KeinPlan, "warum es keinen Plan gab");
    }
}
