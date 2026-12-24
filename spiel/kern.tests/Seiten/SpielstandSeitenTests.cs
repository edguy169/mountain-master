using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Seiten;
using static MountainMaster.Tests.SeitenTests;

namespace MountainMaster.Tests;

/// <summary>Speichern, Laden und Beenden aus Sicht des Spielers. Jede Prüfung war vor der Behebung der Funde aus RED-C und RED-K rot.</summary>
public static class SpielstandSeitenTests
{
    /// <summary>Durchklicken bis zum Losgehen. Gebiet 0 ist die Nose, 2 der Everest.</summary>
    private static string GeheLos(Spieler s, int gebiet)
    {
        s.Sende("start", "neue_tour");
        for (int i = 0; i < gebiet; i++) s.Sende("ziel", "zeile_aendern", new JsonObject { ["zeile"] = "gebiet", ["richtung"] = 1 });
        s.Sende("ziel", "weiter");
        s.Sende("team", "weiter");
        return s.Sende("packliste", "los")["seite"]!.GetValue<string>();
    }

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
                        seite = GeheLos(s, gebiet);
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
    private static string Bild(Spielkern k) => System.Text.Json.JsonSerializer.Serialize(k.Speicherstand());

    [Pruefung]
    public static void Geht_das_Laden_nicht_laeuft_das_alte_Spiel_unveraendert_weiter()
    {
        using var alt = new Spieler(null, 7);
        var k = alt.Kern;
        k.Betrete(Ort.Yosemite);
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
        andere.Kern.Betrete(Ort.Eiger);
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
            ("Werte mit falscher Nummer", (o, _) => o["werte"]!["vorher"]!["Gebiet"] = 99),
            ("laufende Tour ist eine Zahl", (o, _) => o["werte"]!["tour"] = 5),
            ("Tour, die es nicht gibt", (o, _) => { o["werte"]!["tour"]!["Laeuft"] = true; o["werte"]!["tour"]!["Tour"] = "mond"; }),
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
        Ist.Wahr(k.Lagerbuch.Alle.Count == 1 && k.Gelaende!.Route("ROUTE_EL_CAPITAN_THE_NOSE") is not null, "und die alte Gegend lässt sich noch benutzen");
        k.Uebernehme(gut);
        Ist.Gleich(Bild(andere.Kern), Bild(k), "ein heiler Stand lässt sich danach laden");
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
                File.WriteAllText(s.Kern.SpielstandPfad!, inhalt);
                s.Sende("berg", "menue");
                string meldung = s.Sende("menue", "laden")["meldung"]!.GetValue<string>();
                Ist.Wahr(meldung.StartsWith("The saved game ", StringComparison.Ordinal) || meldung.StartsWith("The climbers in the saved game", StringComparison.Ordinal), $"{name}, der Spieler bekommt einen Satz und nicht '{meldung}'");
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
        string wurzel = NeuerOrdner(), datei = Path.Combine(wurzel, "massive", "index.json");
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
        finally { Ort.Aufraeumen(wurzel); }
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
}
