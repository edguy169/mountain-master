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
}
