using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Seiten;
using static MountainMaster.Tests.SeitenTests;

namespace MountainMaster.Tests;

/// <summary>Speichern, Laden und Beenden aus Sicht des Spielers. Jede Prüfung war vor der Behebung der Funde aus RED-C und RED-K rot.</summary>
public static class SpielstandSeitenTests
{
    /// <summary>Durchklicken bis zum Losgehen. Tour 0 ist El Capitan bis zur ersten Szene am Berg, Tour 2 eine Expedition am Eiger bis ins Basislager.</summary>
    internal static string GeheLos(Spieler s, int tour, bool endgueltig = false)
    {
        s.Sende("start", "neue_tour");
        WaehleTod(s, endgueltig);
        if (tour == 2) { s.Sende("ziel", "zeile_aendern", Pfeil("gebiet")); WaehleExpedition(s); }
        s.Sende("ziel", "weiter"); if (tour == 2) while (s.Werte("team")["leute"]!.AsArray().Count < 6) s.Sende("team", "gewuerfelt");
        s.Sende("team", "weiter");
        if (tour != 2) KleineSeitenTests.Gut(s); string seite = s.Sende("packliste", "los")["seite"]!.GetValue<string>();
        return tour == 0 && seite == "expedition" ? s.Sende("expedition", "jetzt", new JsonObject { ["nr"] = 0, ["knopf"] = 0 })["seite"]!.GetValue<string>() : seite;
    }
    internal static void WaehleExpedition(Spieler s) { for (int i = 0; i < 8 && Zeile(s, "stil") != "Camps and fixed ropes"; i++) s.Sende("ziel", "zeile_aendern", Pfeil("stil")); Ist.Gleich("Camps and fixed ropes", Zeile(s, "stil"), "eine Expedition mit eigenen Lagern"); }
    /// <summary>Teilt den ersten Menschen der ersten Gruppe für etwas ein, das im Lager geht.</summary>
    internal static void TeileEin(Spieler s)
    {
        s.Sende("expedition", "aendern", new JsonObject { ["gruppe"] = 0 }); var w = s.Werte("morgen"); s.Sende("morgen", "person", new JsonObject { ["id"] = w["leute"]!.AsArray()[^1]!["id"]!.DeepClone() }); w = s.Werte("morgen"); s.Sende("morgen", "aufgabe", new JsonObject { ["id"] = w["im_lager"]![0]!["id"]!.DeepClone() }); s.Sende("morgen", "fertig");
    }

    private static JsonObject Pfeil(string zeile, int richtung = 1) => new() { ["zeile"] = zeile, ["richtung"] = richtung };
    private static string Zeile(Spieler s, string id) => s.Werte("ziel")["zeilen"]!.AsArray().Single(z => z!["id"]!.GetValue<string>() == id)!["wert"]!.GetValue<string>();
    private static bool Endgueltig(Spieler s) => Zeile(s, "tod").StartsWith("Final", StringComparison.Ordinal);
    internal static void WaehleTod(Spieler s, bool endgueltig) { if (Endgueltig(s) != endgueltig) s.Sende("ziel", "zeile_aendern", Pfeil("tod")); }
    /// <summary>Der Ordner lässt sich ab jetzt nicht mehr beschreiben, dort liegt eine Datei mit seinem Namen.</summary>
    private static void Sperre(string ordner) { if (Directory.Exists(ordner)) Directory.Delete(ordner, true); File.WriteAllText(ordner, "x"); }
    private static JsonObject Nr(int nr) => new() { ["nr"] = nr };
    private static JsonNode Datei(string ordner) => JsonNode.Parse(File.ReadAllText(SpielstandDatei.Pfad(ordner, SpielstandDatei.Erste)))!;

    // ---- A2 -----------------------------------------------------------------------------------------------------------------

    [Pruefung]
    public static void Aus_den_Einstellungen_gespeichert_ist_die_Tour_nach_dem_Laden_wieder_da()
    {
        foreach (int gebiet in new[] { 0, 2 })
            foreach (bool beenden in new[] { false, true })
            {
                string ordner = NeuerOrdner();
                try
                {
                    string seite, vorher;
                    using (var s = new Spieler(ordner, 7))
                    {
                        seite = GeheLos(s, gebiet, beenden);
                        vorher = s.Werte(seite).ToJsonString();
                        s.Sende(seite, "menue");
                        s.Sende("menue", "einstellungen");
                        s.Werte("einstellungen");
                        if (beenden) s.Kern.Beende();
                        else { s.Sende("einstellungen", "menue"); s.Sende("menue", "speichern"); }
                    }
                    using var n = new Spieler(ordner, 99);
                    Ist.Gleich(seite, n.Sende("start", "laden")["seite"]!.GetValue<string>(), "Laden zeigt die Tour und nicht die Einstellungen");
                    Ist.Gleich(vorher, n.Werte(seite).ToJsonString(), "mit denselben Werten");
                    n.Sende(seite, "menue");
                    n.Sende("menue", "einstellungen");
                    n.Werte("einstellungen");
                    Ist.Gleich(seite, n.Sende("einstellungen", "zurueck")["seite"]!.GetValue<string>(), "Zurück aus den Einstellungen führt in die Tour");
                }
                finally { Ort.Aufraeumen(ordner); }
            }
    }

    [Pruefung]
    public static void Ein_alter_Spielstand_mit_den_Einstellungen_als_Seite_fuehrt_in_die_Tour()
    {
        using var s = new Spieler(null, 7);
        foreach (string gespeichert in new[] { "einstellungen", "start", "ziel", "team", "heimat", "gibt_es_nicht" })
        {
            string seite = GeheLos(s, 2);
            var stand = s.Kern.Speicherstand();
            stand.Stand["seite"] = gespeichert;
            using var n = new Spieler(null, 9);
            n.Kern.Uebernehme(stand);
            Ist.Gleich(seite, n.Kern.Ablauf.Seite, $"gespeichert auf der Seite {gespeichert}, die Tour läuft");
            Ist.Gleich(seite, n.Kern.Ablauf.VorDenEinstellungen, "auch Zurück aus den Einstellungen führt dorthin");
        }
    }

    // ---- A4 und K6 ------------------------------------------------------------------------------------------------------------

    /// <summary>Der Spielstand so, wie er aus der Datei kommt.</summary>
    private static Spielstand AusDatei(Spielkern k) => System.Text.Json.JsonSerializer.Deserialize<Spielstand>(Bild(k))!;

    /// <summary>Alles, was den Spielstand ausmacht, dazu die Dinge, die beim Laden ausgetauscht werden.</summary>
    private static string Bild(Spielkern k) => SpielstandDatei.AlsText(k.Speicherstand());

    /// <summary>Beide Bilder gleich? Sonst steht in der Meldung nur die Stelle, an der sie auseinandergehen.</summary>
    private static void GleichesBild(string erwartet, string ist, string text)
    {
        // Die Prüfsumme steht vorn und ist immer mit anders, gesucht wird, was dahintersteckt
        if (erwartet != ist) { static string Ohne(string t) => System.Text.RegularExpressions.Regex.Replace(t, "\"summe\":\"[0-9A-F]+\"", "\"summe\":\"\""); var (a, b) = (Ohne(erwartet), Ohne(ist)); if (a != b) (erwartet, ist) = (a, b); }
        int i = 0;
        while (i < erwartet.Length && i < ist.Length && erwartet[i] == ist[i]) i++;
        if (erwartet != ist) throw new PruefungFehlt($"{text}, ab Stelle {i} erwartet '{erwartet[Math.Max(0, i - 60)..Math.Min(erwartet.Length, i + 60)]}', gefunden '{ist[Math.Max(0, i - 60)..Math.Min(ist.Length, i + 60)]}'");
    }

    [Pruefung]
    public static void Geht_das_Laden_nicht_laeuft_das_alte_Spiel_unveraendert_weiter()
    {
        using var alt = new Spieler(null, 7);
        var k = alt.Kern;
        k.Betrete(Ort.Eiger);
        k.BaueWelt(1975, 5);
        Teams.Mitkletterer(k.Anlage, k.Kartei, k.Wuerfel, 3);
        var mitKoerper = k.Speicherstand();
        mitKoerper.Stand["koerper"] = JsonNode.Parse("{\"1\":{\"energie\":41}}");
        k.Uebernehme(mitKoerper);
        k.Lagerbuch.Baue(Enumerable.Range(0, k.Gelaende!.N).First(f => k.Gelaende.Lager[f] >= 2), 1, new DateOnly(1975, 5, 1), 2);
        GeheLos(alt, 2);
        string vorher = Bild(k);
        var (welt, gelaende, unterwegs, lager, seite) = (k.Welt, k.Gelaende, k.Unterwegs, k.Lagerbuch, k.Ablauf.Seite);

        using var andere = new Spieler(null, 8);
        andere.Kern.Betrete(Ort.Yosemite);
        andere.Kern.BaueWelt(1990, 6);
        Teams.Mitkletterer(andere.Kern.Anlage, andere.Kern.Kartei, andere.Kern.Wuerfel, 5);
        var gut = AusDatei(andere.Kern);

        var schaeden = new (string Name, Action<JsonObject, Spielstand> Tun)[]
        {
            ("Welt", (o, _) => o["welt"] = new JsonObject { ["gegend"] = "gibt_es_nicht" }),
            ("Bewegung", (o, _) => o["bewegung"] = new JsonObject { ["fixseile"] = 5 }),
            ("Lager", (o, _) => o["lager"] = new JsonObject { ["liste"] = 5 }),
            ("Linien", (o, _) => o["linien"] = new JsonObject { ["liste"] = 5, ["naechste"] = "x" }),
            ("Kletterer", (o, _) => o["kletterer"]!["liste"]![4]!["geb"] = "gestern"),
            ("Körper", (o, _) => o["koerper"] = new JsonObject { ["77"] = new JsonObject() }),
            ("Werte der Seiten", (o, _) => o["werte"] = new JsonObject { ["vorher"] = 5, ["tour"] = 5 }),
            ("Werte mit einer Gegend, die es nicht gibt", (o, _) => o["werte"]!["vorher"] = new JsonObject { ["Gebiet"] = "mond", ["Teams"] = new JsonArray(new JsonObject { ["Leute"] = new JsonArray(1) }) }),
            ("laufende Tour ist eine Zahl", (o, _) => o["werte"]!["tour"] = 5),
            ("Tour mit Leuten, die es nicht gibt", (o, _) => { o["werte"]!["vorher"] = new JsonObject { ["Teams"] = new JsonArray(new JsonObject { ["Leute"] = new JsonArray(777) }) }; o["werte"]!["tour"]!["Laeuft"] = true; }),
            ("Seite ist eine Zahl", (o, _) => o["seite"] = 5),
            ("Würfel ohne Art", (_, s) => s.Wuerfel = s.Wuerfel! with { Art = null! }),
            ("Zähler des Würfels 700", (_, s) => s.Wuerfel = s.Wuerfel! with { Pos = 700 }),
        };
        foreach (var (name, tun) in schaeden)
        {
            var s = new Spielstand { Wuerfel = gut.Wuerfel, Stand = gut.Stand.DeepClone().AsObject() };
            tun(s.Stand, s);
            Ist.Wirft<SpielstandException>(() => k.Uebernehme(s), name + " wird mit einem verständlichen Satz gemeldet");
            Ist.Wahr(ReferenceEquals(welt, k.Welt) && ReferenceEquals(gelaende, k.Gelaende) && ReferenceEquals(unterwegs, k.Unterwegs) && ReferenceEquals(lager, k.Lagerbuch), name + ", Welt, Gelände, Wege und Lager sind noch dieselben");
            Ist.Gleich(seite, k.Ablauf.Seite, name + ", dieselbe Seite");
            Ist.Wahr(vorher == Bild(k), name + ", das alte Spiel ist unverändert");
        }
        Ist.Wahr(k.Gelaende!.Route("ROUTE_EIGER_WEST_FLANK") is not null && k.Expedition is not null, "und die alte Gegend lässt sich noch benutzen");
        k.Uebernehme(gut);
        GleichesBild(Bild(andere.Kern), Bild(k), "ein heiler Stand lässt sich danach laden");
    }

    // ---- B4 -------------------------------------------------------------------------------------------------------------------

    [Pruefung]
    public static void Jede_beschaedigte_Datei_ergibt_einen_Satz_aus_den_Sprachdateien()
    {
        string ordner = NeuerOrdner();
        try
        {
            string heil;
            using (var s = new Spieler(ordner, 7))
            {
                string seite = GeheLos(s, 2);
                s.Kern.Speichere();
                heil = File.ReadAllText(s.Kern.SpielstandPfad!);
            }
            string Mit(Action<JsonObject> tun) { var o = JsonNode.Parse(heil)!.AsObject(); tun(o); return o.ToJsonString(); }
            var dateien = new Dictionary<string, string>
            {
                ["Zähler des Würfels 700"] = Mit(o => o["wuerfel"]!["pos"] = 700),
                ["Würfel ohne Art"] = Mit(o => o["wuerfel"]!.AsObject().Remove("art")),
                ["Würfel mit falscher Art"] = Mit(o => o["wuerfel"]!["art"] = 5),
                ["doppelter Eintrag ganz oben"] = heil.Replace("{\"version\":1,", "{\"version\":1,\"version\":1,"),
                ["doppelter Eintrag im Stand"] = heil.Replace("\"seite\":", "\"seite\":\"x\",\"seite\":"),
                ["laufende Tour ist eine Zahl"] = Mit(o => o["stand"]!["werte"]!["tour"] = 5),
                ["Stand ist eine Zahl"] = Mit(o => o["stand"] = 5),
                ["Stand fehlt ganz"] = Mit(o => o["stand"] = null),
                ["Welt ist eine Zahl"] = Mit(o => o["stand"]!["welt"] = 5),
                ["Kletterer ist eine Zahl"] = Mit(o => o["stand"]!["kletterer"] = 5),
                ["abgeschnitten"] = heil[..(heil.Length / 2)],
                ["leer"] = "",
            };
            foreach (var (name, inhalt) in dateien)
            {
                Ist.Wahr(inhalt != heil, name + " ist wirklich beschädigt");
                using var s = new Spieler(ordner, 1);
                GeheLos(s, 0);
                string vorher = Bild(s.Kern);
                File.WriteAllText(SpielstandDatei.Pfad(ordner, SpielstandDatei.Erste), inhalt); Directory.CreateDirectory(ordner); foreach (string f in Directory.Exists(Path.Combine(ordner, "spielstaende")) ? Directory.GetFiles(Path.Combine(ordner, "spielstaende")) : Array.Empty<string>()) File.Delete(f);
                s.Sende("berg", "menue");
                s.Sende("menue", "laden");        // der einzige in der Liste, die laufende Tour wird vorher gespeichert
                string meldung = s.Werte("menue")["meldung"]!.GetValue<string>();
                Ist.Wahr(meldung.StartsWith("The saved game ", StringComparison.Ordinal) || meldung.StartsWith("The climbers in the saved game", StringComparison.Ordinal) || meldung.StartsWith("There is nothing in this saved game", StringComparison.Ordinal), $"{name}, der Spieler bekommt einen Satz und nicht '{meldung}'");
                Ist.Wahr(vorher == Bild(s.Kern), name + ", das Spiel läuft unverändert weiter");
            }
        }
        finally { Ort.Aufraeumen(ordner); }
    }

    // ---- C5 bis C7 --------------------------------------------------------------------------------------------------------------

    [Pruefung]
    public static void Zahlen_unter_null_behalten_ihr_Minus()
    {
        using var s = new Spieler();
        var f = s.Kern.Formate;
        foreach (var (wert, stellen, text) in new[] { (-.5, 0, "\u22121"), (-.05, 1, "\u22120.1"), (-1.5, 0, "\u22122"), (-2.5, 0, "\u22123"), (-.4, 0, "0"), (-.04, 1, "0"), (.5, 0, "1"), (.05, 1, "0.1"), (0, 0, "0"), (-1234.5, 0, "\u22121,235") })
            Ist.Gleich(text, f.Zahl(wert, stellen), $"{wert} mit {stellen} Stellen");
        for (int i = -4000; i <= 4000; i++)
        {
            double w = i / 80.0;
            string a = f.Zahl(w, 1), b = f.Zahl(-w, 1);
            Ist.Gleich(a.TrimStart('\u2212'), b.TrimStart('\u2212'), $"{w} und das Gegenteil sind gleich groß");
            Ist.Wahr(a == "0" ? b == "0" : a.StartsWith('\u2212') != b.StartsWith('\u2212'), $"von {w} und dem Gegenteil hat genau eins ein Minus, {a} und {b}");
        }
        Ist.Gleich("\u22121 °C", f.Temperatur(-.5), "minus 0,5 Grad");
    }

    [Pruefung]
    public static void Eine_gesperrte_Liste_der_Gegenden_wird_gemeldet()
    {
        string wurzel = NeuerOrdner(), datei = Path.Combine(wurzel, "massive", "index.json"); string? karten = Environment.GetEnvironmentVariable("MM_KARTEN"); Environment.SetEnvironmentVariable("MM_KARTEN", null);        // sonst kommen die Gegenden aus dem Kartenprojekt dazu
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(datei)!);
            File.WriteAllText(datei, "[{\"ordner\":\"x\"}]");
            using var sperre = new FileStream(datei, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
            var b = new LadeBericht();
            Ist.Gleich(0, DatenLader.LadeGegenden(wurzel, b).Count, "keine Gegend");
            Ist.Wahr(b.Meldungen.Any(m => m.Datei == "massive/index.json" && m.Schluessel == "laden.nicht_lesbar" && m.Schwere == Schwere.Fehler), "gesperrte Datei wird gemeldet: " + b);
            using var kern = new Spielkern(wurzel, 1, Path.Combine(Ort.Spiel(Ort.Wurzel()), "texte"));
            kern.Starte();      // bricht nicht ab
            Ist.Wahr(kern.Bericht.Meldungen.Any(m => m.Datei == "massive/index.json"), "auch beim Start");
        }
        finally { Environment.SetEnvironmentVariable("MM_KARTEN", karten); Ort.Aufraeumen(wurzel); }
    }

    [Pruefung]
    public static void Leeres_oder_fehlendes_Englisch_wird_gemeldet_und_die_Meldung_ist_lesbar()
    {
        string echt = Path.Combine(Ort.Spiel(Ort.Wurzel()), "texte");
        foreach (var (inhalt, schluessel) in new (string?, string)[] { ("", "laden.leer"), ("{}", "laden.leer"), ("  ", ""), (null, "laden.fehlt"), ("{kaputt", ""), ("[]", "laden.falsche_form_objekt") })
        {
            string ordner = NeuerOrdner();
            try
            {
                Directory.CreateDirectory(ordner);
                foreach (string f in Directory.GetFiles(echt)) File.Copy(f, Path.Combine(ordner, Path.GetFileName(f)));
                if (inhalt is null) File.Delete(Path.Combine(ordner, "en.json")); else File.WriteAllText(Path.Combine(ordner, "en.json"), inhalt);
                using var kern = new Spielkern(Ort.Wurzel(), 1, ordner);
                kern.Starte();
                Ist.Wahr(!kern.Bericht.Ok && kern.Bericht.Meldungen.Any(m => m.Datei == "texte/en.json" && m.Schwere == Schwere.Fehler && (schluessel.Length == 0 || m.Schluessel == schluessel)), $"Englisch '{inhalt ?? "fehlt"}' wird als Fehler gemeldet: {kern.Bericht}");
                JsonObject? antwort = null;
                kern.Bruecke.AnOberflaeche += t => antwort = JsonNode.Parse(t)!["daten"]!.AsObject();
                kern.Bruecke.VonOberflaeche(Bruecke.Nachricht("start", "start_fragen", new JsonObject()));
                Ist.Wahr(!antwort!["daten_ok"]!.GetValue<bool>(), "die Startseite sagt, dass etwas fehlt");
                Ist.Wahr(antwort["meldungen"]!.AsArray().Any(m => m!.GetValue<string>().StartsWith("Fehler bei texte/en.json. Die Datei ", StringComparison.Ordinal)), "in einem lesbaren Satz, zur Not auf Deutsch: " + antwort["meldungen"]);
            }
            finally { Ort.Aufraeumen(ordner); }
        }
    }

    // ---- K5, zwei Modi (P22, P325) ------------------------------------------------------------------------------------------------

    [Pruefung]
    public static void Vor_der_Tour_waehlt_man_ob_der_Tod_endgueltig_ist()
    {
        using var s = new Spieler();
        s.Sende("start", "neue_tour");
        bool a = Endgueltig(s);
        s.Sende("ziel", "zeile_aendern", Pfeil("tod"));
        Ist.Wahr(Endgueltig(s) != a, "ein Klick wechselt");
        s.Sende("ziel", "wuerfeln");
        Ist.Wahr(Endgueltig(s) != a, "eine gewürfelte Tour ändert es nicht");
        s.Sende("ziel", "zeile_aendern", Pfeil("tod", -1));
        Ist.Gleich(a, Endgueltig(s), "und zurück");
        WaehleTod(s, true);
        Ist.Wahr(s.Kern.Werte.EndgueltigerTod, "der Kern weiß es auch");
    }

    [Pruefung]
    public static void Mit_endgueltigem_Tod_speichert_das_Spiel_nach_jeder_Entscheidung_und_jedem_Tag_von_selbst()
    {
        string ordner = NeuerOrdner();
        try
        {
            using var s = new Spieler(ordner, 7);
            s.Sende("start", "neue_tour");
            WaehleTod(s, true);
            s.Sende("ziel", "zeile_aendern", Pfeil("gebiet")); WaehleExpedition(s);
            s.Sende("ziel", "weiter"); while (s.Werte("team")["leute"]!.AsArray().Count < 6) s.Sende("team", "gewuerfelt");
            s.Sende("team", "weiter");
            Ist.Wahr(!File.Exists(s.Kern.SpielstandPfad!), "vor der Tour wird nichts von selbst gespeichert");
            KleineSeitenTests.Gut(s); s.Sende("packliste", "los");
            void Gespeichert(string was)
            {
                Ist.Wahr(File.Exists(s.Kern.SpielstandPfad!), was + " ist gespeichert");
                GleichesBild(JsonNode.Parse(Bild(s.Kern))!.ToJsonString(), Datei(ordner).ToJsonString(), was + ", in der Datei steht genau dieser Stand, auch der Würfel");
            }
            Gespeichert("das Losgehen");
            s.Sende("expedition", "jetzt", new JsonObject { ["nr"] = 0, ["knopf"] = 1 }); Gespeichert("eine Entscheidung unter Was jetzt");
            TeileEin(s); Gespeichert("wer heute was macht");
            s.Sende("expedition", "vorspulen", new JsonObject { ["wie"] = "tag" }); Gespeichert("ein Tag");
            s.Sende("expedition", "vorspulen", new JsonObject { ["wie"] = "ereignis" }); Gespeichert("bis etwas passiert");
            s.Sende("expedition", "seite", new JsonObject { ["id"] = "planung" }); s.Sende("planung", "absagen"); s.Sende("frage", "antwort", Nr(1)); Gespeichert("eine Antwort"); s.Sende("planung", "zurueck");
            s.Sende("expedition", "menue");
            var m = s.Werte("menue");
            Ist.Wahr(m["von_selbst"]!.GetValue<bool>() && !m["kann_laden"]!.GetValue<bool>() && !m["kann_speichern"]!.GetValue<bool>(), "im Menü kann man weder speichern noch laden, das Spiel macht es von selbst");
            string vorher = Bild(s.Kern);
            File.WriteAllText(s.Kern.SpielstandPfad!, vorher.Replace("\"Jahr\":19", "\"Jahr\":18"));
            s.Sende("menue", "laden");
            Ist.Gleich(vorher, Bild(s.Kern), "auch eine Nachricht am Menü vorbei lädt nichts");
            int zu = 0;
            s.Kern.BeendenGewuenscht += () => zu++;
            s.Sende("menue", "beenden");
            Ist.Gleich(1, zu, "Beenden geht ohne Frage");
            Gespeichert("das Ende");
        }
        finally { Ort.Aufraeumen(ordner); }
    }

    [Pruefung]
    public static void Mit_endgueltigem_Tod_bleibt_auch_das_Ende_der_Tour_und_eine_offene_Frage_bestehen()
    {
        string ordner = NeuerOrdner();
        try
        {
            using (var s = new Spieler(ordner, 7))
            {
                GeheLos(s, 2, true);
                s.Sende("expedition", "vorspulen", new JsonObject { ["wie"] = "tag" }); s.Sende("expedition", "seite", new JsonObject { ["id"] = "planung" }); s.Sende("planung", "absagen");
                s.Werte("frage"); s.Kern.Beende();
            }
            using (var s = new Spieler(ordner, 8))
            {
                s.Sende("start", "laden");
                Ist.Folge(new[] { "planung nein", "frage ja" }, s.Antworten.Select(a => a["daten"]!["seite"]!.GetValue<string>() + (a["daten"]!["ueber"]!.GetValue<bool>() ? " ja" : " nein")).ToList(), "wer mitten in einer Frage aufhört, bekommt sie wieder gestellt");
                s.Werte("planung"); s.Werte("frage");
                s.Sende("frage", "antwort", Nr(1));
                s.Sende("planung", "absagen");
                Ist.Gleich("bericht", s.Sende("frage", "antwort", Nr(0))["seite"]!.GetValue<string>(), "Tour abgebrochen");
            }
            using var n = new Spieler(ordner, 9);
            Ist.Gleich("bericht", n.Sende("start", "laden")["seite"]!.GetValue<string>(), "nach dem Ende gibt es kein Zurück in die Tour");
            Ist.Gleich(1, n.Antworten.Count, "und keine Frage mehr");
        }
        finally { Ort.Aufraeumen(ordner); }
    }

    [Pruefung]
    public static void Im_anderen_Modus_speichert_nur_der_Spieler_und_Beenden_fragt()
    {
        string ordner = NeuerOrdner();
        try
        {
            using var s = new Spieler(ordner, 7);
            int zu = 0;
            s.Kern.BeendenGewuenscht += () => zu++;
            GeheLos(s, 2);
            s.Sende("expedition", "vorspulen", new JsonObject { ["wie"] = "tag" });
            Ist.Wahr(!File.Exists(s.Kern.SpielstandPfad!), "nichts von selbst");
            s.Sende("expedition", "menue");
            var m = s.Werte("menue");
            Ist.Wahr(!m["von_selbst"]!.GetValue<bool>() && m["kann_speichern"]!.GetValue<bool>(), "speichern geht jederzeit");
            Ist.Gleich("rueckfrage", s.Sende("menue", "beenden")["seite"]!.GetValue<string>(), "Beenden fragt, ob gespeichert werden soll");
            var f = s.Werte("rueckfrage");
            Ist.Gleich(3, f["antworten"]!.AsArray().Count, "speichern, nicht speichern, zurück");
            Ist.Wahr(zu == 0 && !File.Exists(s.Kern.SpielstandPfad!), "bis dahin passiert nichts");
            Ist.Gleich("expedition", s.Sende("rueckfrage", "antwort", Nr(2))["seite"]!.GetValue<string>(), "Zurück führt in die Tour");
            s.Sende("expedition", "menue"); s.Sende("menue", "speichern"); s.Sende("menue", "beenden");
            Ist.Gleich(1, zu, "gerade gespeichert, dann fragt es nicht noch einmal");
            string gespeichert = File.ReadAllText(s.Kern.SpielstandPfad!);

            using var ohne = new Spieler(ordner, 8);
            ohne.Kern.BeendenGewuenscht += () => zu++;
            ohne.Sende("start", "laden");
            ohne.Sende("expedition", "vorspulen", new JsonObject { ["wie"] = "tag" });
            ohne.Sende("expedition", "menue"); ohne.Sende("menue", "beenden"); ohne.Sende("rueckfrage", "antwort", Nr(1));
            Ist.Gleich(2, zu, "beendet ohne zu speichern");
            Ist.Gleich(gespeichert, File.ReadAllText(s.Kern.SpielstandPfad!), "der alte Spielstand ist nicht überschrieben");

            using var mit = new Spieler(ordner, 9);
            mit.Kern.BeendenGewuenscht += () => zu++;
            mit.Sende("start", "laden");
            mit.Sende("expedition", "vorspulen", new JsonObject { ["wie"] = "tag" });
            mit.Sende("expedition", "menue"); mit.Sende("menue", "beenden"); mit.Sende("rueckfrage", "antwort", Nr(0));
            Ist.Gleich(3, zu, "gespeichert und beendet");
            Ist.Wahr(gespeichert != File.ReadAllText(s.Kern.SpielstandPfad!), "jetzt steht der neue Stand da");
        }
        finally { Ort.Aufraeumen(ordner); }
    }

    [Pruefung]
    public static void Jede_Tour_hat_ihren_Spielstand_und_keine_geht_verloren()
    {
        string ordner = NeuerOrdner();
        try
        {
            using (var s = new Spieler(ordner, 7)) GeheLos(s, 2, true);
            string erste = Datei(ordner).ToJsonString(), zweite;
            using (var s = new Spieler(ordner, 8))
            {
                Ist.Gleich("expedition", GeheLos(s, 2, true), "eine neue Tour geht einfach los"); zweite = s.Kern.Standkennung; Ist.Wahr(zweite != SpielstandDatei.Erste, "und hat ihren eigenen Spielstand");
                s.Sende("expedition", "vorspulen", new JsonObject { ["wie"] = "tag" }); Ist.Wahr(s.Antworten.All(a => a["daten"]!["seite"]?.GetValue<string>() != "rueckfrage"), "gefragt wird nichts"); Ist.Gleich(erste, Datei(ordner).ToJsonString(), "die alte Tour ist unberührt");
            }
            using (var s = new Spieler(ordner, 8))
            {
                Ist.Gleich("staende", s.Sende("start", "laden")["seite"]!.GetValue<string>(), "bei zweien kommt die Liste"); var l = s.Werte("staende")["staende"]!.AsArray(); Ist.Gleich(2, l.Count, "beide stehen da"); Ist.Gleich(zweite, l[0]!["id"]!.GetValue<string>(), "der zuletzt gespeicherte oben");
                Ist.Wahr(l.All(x => x!["geht"]!.GetValue<bool>() && !x["kopie"]!.GetValue<bool>() && x["name"]!.GetValue<string>().Length > 0 && x["wo"]!.GetValue<string>().Length > 0), "mit Namen und Berg, kopieren geht mit endgültigem Tod nicht: " + l.ToJsonString());
                s.Sende("staende", "laden", new JsonObject { ["id"] = SpielstandDatei.Erste }); Ist.Wahr(s.Kern.Werte.TourLaeuft && s.Kern.Standkennung == SpielstandDatei.Erste, "die erste läuft weiter"); l = s.Werte("staende")["staende"]!.AsArray(); Ist.Wahr(l.Single(x => x!["jetzt"]!.GetValue<bool>())!["grund"]!.GetValue<string>().Length > 0, "die laufende lässt sich mit endgültigem Tod nicht noch einmal laden");
                s.Sende("staende", "laden", new JsonObject { ["id"] = zweite }); Ist.Gleich(zweite, s.Kern.Standkennung, "und von der einen geht es gleich in die andere");
            }
            using var frei = new Spieler(ordner, 9);
            Ist.Gleich("expedition", GeheLos(frei, 2), "im freien Modus speichert das Losgehen nichts, also auch keine Frage");
        }
        finally { Ort.Aufraeumen(ordner); }
    }

    /// <summary>Wild klicken mit Speichern, Laden, Beenden und Neustart. Mit endgültigem Tod steht nach jedem Klick, der etwas entscheidet, der neueste Stand in der Datei.</summary>
    [Pruefung]
    public static void Zufaellige_Klicks_mit_Spielstand_verlieren_nie_etwas()
    {
        string ordner = NeuerOrdner();
        try
        {
            var r = new Random(11);
            int neustarts = 0, geladen = 0, vonSelbst = 0, fragen = 0;
            var s = new Spieler(ordner, 7); string zuletzt = "";
            bool zu = false;
            void Hoere() { zu = false; s.Kern.BeendenGewuenscht += () => zu = true; }
            Hoere();
            string seite = "start"; var werte = s.Werte(seite);
            var zuLange = new List<string>(); var gesamt = System.Diagnostics.Stopwatch.StartNew();
            for (int i = 0; i < 12000 && gesamt.Elapsed.TotalSeconds < 300; i++)
            {
                var arten = s.Kern.Bruecke.Seiten.Single(x => x.Name == seite).Auswahlen.Where(a => a.Art != "karriere").ToList();
                var art = arten[r.Next(arten.Count)];
                if (art.Art == "zeile_waehlen" || art.Art is "team_dazu" or "aus_vorlage" or "gewuerfelt" or "zurueck" or "neu" && r.Next(6) > 0 || seite == "start" && art.Art is "beenden" && r.Next(10) > 0) continue;
                if (seite == "ziel" && r.Next(3) == 0) WaehleTod(s, r.Next(2) == 0);
                Ist.Wahr(!s.Kern.SpeichertVonSelbst || File.Exists(s.Kern.SpielstandPfad!), "es speichert von selbst, aber die Datei fehlt nach" + zuletzt); zuletzt = (zuletzt + $" {seite}/{art.Art}")[Math.Max(0, zuletzt.Length - 260)..]; bool liefVorher = s.Kern.SpeichertVonSelbst; string kennung = s.Kern.Standkennung;
                string vorher = liefVorher ? Bild(s.Kern) : "", datei = liefVorher ? File.ReadAllText(s.Kern.SpielstandPfad!) : "";
                var daten = new JsonObject();
                foreach (var a in art.Angaben) daten[a.Name] = SeitenTests.Wert(a, werte, r);
                string gegend = SeitenTests.Gegend(s); var uhr = System.Diagnostics.Stopwatch.StartNew();
                var antwort = s.Sende(seite, art.Art, daten); double t = uhr.Elapsed.TotalSeconds;
                if (art.Art != "laden" && t > SeitenTests.Grenze(seite, art.Art, gegend != SeitenTests.Gegend(s))) zuLange.Add($"{seite}/{art.Art} {t:0.00} s");
                if (liefVorher && art.Art == "laden" && kennung == s.Kern.Standkennung) GleichesBild(vorher, Bild(s.Kern), "mit endgültigem Tod lädt nichts");
                if (art.Art == "laden" && !liefVorher) geladen++;
                if (s.Kern.SpeichertVonSelbst && art.Art is "wahl" or "vorspulen" or "fertig" or "los")
                {
                    vonSelbst++;
                    GleichesBild(JsonNode.Parse(Bild(s.Kern))!.ToJsonString(), JsonNode.Parse(File.ReadAllText(s.Kern.SpielstandPfad!))!.ToJsonString(), $"nach {seite}/{art.Art} steht der neueste Stand in der Datei");
                }
                if (zu)
                {
                    neustarts++;
                    string ende = Bild(s.Kern); bool lief = s.Kern.SpeichertVonSelbst; string wo = JsonNode.Parse(ende)!["stand"]!["seite"]!.GetValue<string>();
                    s.Dispose(); s = new Spieler(ordner, i); Hoere();
                    seite = "start"; werte = s.Werte(seite);
                    if (!lief) continue;
                    if (s.Sende("start", "laden")["seite"]?.GetValue<string>() == "staende") s.Sende("staende", "laden", new JsonObject { ["id"] = s.Kern.Spielstaende[0].Kennung });
                    GleichesBild(ende, Bild(s.Kern), "nach dem Neustart geht es genau da weiter");
                    seite = s.Antworten[^1]["daten"]!["seite"]!.GetValue<string>(); werte = s.Werte(seite);
                    Ist.Wahr(seite == "frage" || seite == wo, $"auf derselben Seite, {seite} statt {wo}");
                    continue;
                }
                if (s.Antworten.Count > 0 && s.Antworten[^1]["art"]!.GetValue<string>() == "zeige") { seite = antwort["seite"]!.GetValue<string>(); werte = s.Werte(seite); if (seite == "rueckfrage") fragen++; }
                else if (antwort.Count > 0) werte = antwort;
            }
            Console.WriteLine($"       {zuLange.Count} Klicks über der Grenze {string.Join(", ", zuLange.Take(5))}, {neustarts} Neustarts, {geladen} mal geladen, {vonSelbst} mal von selbst gespeichert, {fragen} Fragen, {gesamt.Elapsed.TotalSeconds:0} s");
            Ist.Wahr(neustarts > 5 && geladen > 5 && vonSelbst > 20 && fragen > 0, "alles kam wirklich vor");
            Ist.Wahr(zuLange.Count <= 5, "zu lange: " + string.Join(", ", zuLange.Take(12)));
            s.Dispose();
        }
        finally { Ort.Aufraeumen(ordner); }
    }

    [Pruefung]
    public static void Das_Speichern_nach_einer_Entscheidung_haelt_niemanden_auf()
    {
        string ordner = NeuerOrdner();
        try
        {
            using var s = new Spieler(ordner, 7);
            var k = s.Kern;
            GeheLos(s, 0, true);
            Teams.Mitkletterer(k.Anlage, k.Kartei, k.Wuerfel, 1000);
            foreach (int f in Enumerable.Range(0, k.Gelaende!.N).Where(f => k.Gelaende.Lager[f] >= 2).Take(50)) k.Lagerbuch.Baue(f, 1, new DateOnly(1966, 2, 1), 2);
            long gelesen = Dateizugriff.Gelesen, geschrieben = Dateizugriff.Geschrieben;
            var zeiten = new List<double>();
            for (int i = 0; i < 20; i++)
            {
                var uhr = System.Diagnostics.Stopwatch.StartNew();
                Ist.Wahr(k.NachEntscheidung(), "gespeichert");
                zeiten.Add(uhr.Elapsed.TotalSeconds);
            }
            zeiten.Sort();
            Console.WriteLine($"       1.000 Kletterer und 50 Lager, {new FileInfo(k.SpielstandPfad!).Length / 1024} KB, Mitte {zeiten[10] * 1000:0} ms, längste {zeiten[^1] * 1000:0} ms");
            Ist.Wahr(zeiten[10] < Grenzen.KlickSekunden, "in der Mitte unter 0,2 s");
            Ist.Gleich(gelesen, Dateizugriff.Gelesen, "nichts gelesen");
            Ist.Gleich(geschrieben + 20, Dateizugriff.Geschrieben, "je Entscheidung genau eine Datei geschrieben");
        }
        finally { Ort.Aufraeumen(ordner); }
    }

    // ---- B5 ------------------------------------------------------------------------------------------------------------------------

    [Pruefung]
    public static void Geht_das_Speichern_nicht_schliesst_das_Spiel_nicht_einfach()
    {
        string ordner = NeuerOrdner();
        try
        {
            using var s = new Spieler(ordner, 7);
            int zu = 0;
            s.Kern.BeendenGewuenscht += () => zu++;
            GeheLos(s, 0, true);
            Sperre(ordner);
            Ist.Gleich("rueckfrage", (s.Sende("berg", "wahl", Nr(0))["seite"] ?? "")!.GetValue<string>(), "nach einer Entscheidung sagt das Spiel, dass es nicht speichern konnte");
            var f = s.Werte("rueckfrage");
            Ist.Wahr(f["text"]!.GetValue<string>().StartsWith("The game could not be saved. Perhaps", StringComparison.Ordinal) || f["titel"]!.GetValue<string>().StartsWith("The game could not be saved", StringComparison.Ordinal), "mit dem Grund: " + f.ToJsonString());
            Ist.Gleich("berg", s.Sende("rueckfrage", "antwort", Nr(1))["seite"]!.GetValue<string>(), "weiterspielen geht");
            s.Sende("berg", "wahl", Nr(0));
            Ist.Wahr(s.Antworten.All(a => a["daten"]!["seite"]!.GetValue<string>() != "rueckfrage"), "und es fragt nicht nach jedem Klick wieder");
            s.Sende("berg", "menue");
            Ist.Gleich("rueckfrage", (s.Sende("menue", "beenden")["seite"] ?? "")!.GetValue<string>(), "Beenden sagt es und fragt");
            Ist.Gleich(0, zu, "das Fenster bleibt offen");
            Ist.Gleich("rueckfrage", s.Sende("rueckfrage", "antwort", Nr(0))["seite"]!.GetValue<string>(), "noch einmal versuchen geht wieder nicht");
            File.Delete(ordner);
            s.Sende("rueckfrage", "antwort", Nr(0));
            Ist.Wahr(zu == 1 && File.Exists(s.Kern.SpielstandPfad!), "jetzt geht es, gespeichert und zu");

            using var t = new Spieler(ordner, 8);
            t.Kern.BeendenGewuenscht += () => zu++;
            t.Sende("start", "laden");
            Sperre(ordner);
            t.Sende("berg", "menue"); t.Sende("menue", "beenden"); t.Sende("rueckfrage", "antwort", Nr(1));
            Ist.Gleich(2, zu, "ohne Speichern beenden geht auch, aber nur wenn man es sagt");
        }
        finally { if (File.Exists(ordner)) File.Delete(ordner); Ort.Aufraeumen(ordner); }
    }

    [Pruefung]
    public static void Das_Kreuz_am_Fenster_fragt_genauso_und_sperrt_nie_jemanden_ein()
    {
        string ordner = NeuerOrdner();
        try
        {
            using var s = new Spieler(ordner, 7);
            GeheLos(s, 2);
            s.Antworten.Clear();
            Ist.Wahr(!s.Kern.FensterSchliesst(), "das Fenster bleibt offen");
            Ist.Gleich("rueckfrage", s.Antworten.Single()["daten"]!["seite"]!.GetValue<string>(), "und zeigt die Frage");
            Ist.Wahr(s.Kern.FensterSchliesst(), "hat die Oberfläche die Frage nie gezeigt, ist sie wohl abgestürzt, dann geht es zu");
            using var t = new Spieler(ordner, 7);
            GeheLos(t, 2);
            t.Kern.FensterSchliesst(); t.Werte("rueckfrage");
            Ist.Wahr(!t.Kern.FensterSchliesst(), "ist die Frage zu sehen, muss man sie beantworten");
            Ist.Wahr(t.Kern.FensterSchliesst(sofort: true), "wird Windows heruntergefahren, geht es ohne Frage zu");
            Ist.Wahr(!File.Exists(t.Kern.SpielstandPfad!), "ohne den Spielstand zu überschreiben");
            using var e = new Spieler(ordner, 7);
            GeheLos(e, 2, true);
            File.Delete(e.Kern.SpielstandPfad!);
            Ist.Wahr(e.Kern.FensterSchliesst(sofort: true) && File.Exists(e.Kern.SpielstandPfad!), "mit endgültigem Tod wird auch dann gespeichert");
        }
        finally { Ort.Aufraeumen(ordner); }
    }

    // ---- K14, Seil und Frei (P126) --------------------------------------------------------------------------------------------

    /// <summary>„Go“ auf der Seite der Expedition führt in die Szenen und nicht gleich ans Ende des Tages. Wer einmal „Only danger“ gewählt hat, behält es für die nächsten Etappen.</summary>
    [Pruefung]
    public static void Etappen_einer_Expedition_spielt_man_selbst()
    {
        // Verunglückt er schon am ersten Tag oder muss er länger ruhen, zählt der nächste Anlauf
        int gespielt = 0; for (long start = 1; start <= 5 && gespielt < 2; start++) gespielt = Etappenprobe(start); Ist.Gleich(2, gespielt, "zwei Etappen gespielt");
    }
    private static int Etappenprobe(long start)
    {
        using var s = new Spieler(null, start); GeheLos(s, 2); int gespielt = 0; JsonObject Nr0(int k = 0) => new() { ["nr"] = 0, ["knopf"] = k };
        for (int tag = 0; tag < 12 && gespielt < 2 && s.Werte("expedition") is { } e && s.Kern.Ablauf.Seite == "expedition"; tag++)
        {
            int ich = e["gruppen"]!.AsArray().ToList().FindIndex(g => g!["nr"]!.GetValue<int>() == 0); s.Sende("expedition", "aendern", new JsonObject { ["gruppe"] = Math.Max(0, ich) }); var am = s.Werte("morgen")["am_berg"]!.AsArray();
            if (am.Count == 0) { s.Sende("morgen", "schliessen"); s.Sende("expedition", "vorspulen", new JsonObject { ["wie"] = "tag" }); continue; }
            if (!am[0]!["an"]!.GetValue<bool>()) s.Sende("morgen", "aufgabe", new JsonObject { ["id"] = am[0]!["id"]!.DeepClone() }); s.Sende("morgen", "fertig"); var j = s.Werte("expedition")["jetzt"]!.AsArray(); if (j.Count == 0 || j[0]!["knoepfe"]!.AsArray().Count < 2) { s.Sende("expedition", "vorspulen", new JsonObject { ["wie"] = "tag" }); continue; }
            Ist.Gleich("berg", s.Sende("expedition", "jetzt", Nr0())["seite"]!.GetValue<string>(), $"Tag {tag}: Losgehen führt an den Berg"); gespielt++;
            if (gespielt == 1) s.Sende("berg", "spielweise", Nr(1)); else Ist.Gleich(1, s.Werte("berg")["spielweise"]!.GetValue<int>(), "Only danger gilt auch für die nächste Etappe");
            for (int i = 0; i < 200 && s.Kern.Ablauf.Seite == "berg"; i++) { var w = s.Werte("berg")["wahl"]!.AsArray().First(x => x!["geht"]!.GetValue<bool>())!; s.Sende("berg", "wahl", new JsonObject { ["nr"] = w["nr"]!.DeepClone() }); }
        }
        return gespielt;
    }

    [Pruefung]
    public static void Stil_Seil_und_Frei_waehlt_man_vor_der_Tour()
    {
        using var s = new Spieler();
        s.Sende("start", "neue_tour"); void Klick(string id) => s.Sende("ziel", "zeile_aendern", Pfeil(id));
        while (Zeile(s, "stil") != "Alpine style") Klick("stil");
        string frei = Zeile(s, "frei"); Klick("frei"); Ist.Wahr(Zeile(s, "frei") != frei, "frei geht in jedem Stil");
        Klick("solo"); Klick("freisolo"); Ist.Gleich("Yes", Zeile(s, "freisolo"), "der Schalter ist an"); Ist.Wahr(s.Kern.Werte.Ziel()["zeilen"]!.AsArray().All(z => z!["id"]!.GetValue<string>() != "frei"), "allein ohne Seil ist immer frei, danach fragt keiner");
        Ist.Gleich(1, s.Werte("team")["leute"]!.AsArray().Count, "allein heißt, nur man selbst");
        for (int i = 0; i < 200; i++)
        {
            s.Sende("ziel", i % 3 == 0 ? "wuerfeln" : "zeile_aendern", i % 3 == 0 ? null : Pfeil(new[] { "berg", "stil", "gebiet", "frei" }[i % 4])); bool allein = s.Kern.Werte.Ziel()["zeilen"]!.AsArray().Any(z => z!["id"]!.GetValue<string>() == "freisolo");
            Ist.Wahr(!allein || s.Kern.Werte.Team()["leute"]!.AsArray().Count == 1, $"nach Schritt {i} ist Solo auch allein");
        }
        var stand = s.Werte("ziel").ToJsonString();
        using var n = new Spieler();
        n.Kern.Uebernehme(AusDatei(s.Kern));
        Ist.Gleich(stand, n.Werte("ziel").ToJsonString(), "alles steht im Spielstand");
    }
}
