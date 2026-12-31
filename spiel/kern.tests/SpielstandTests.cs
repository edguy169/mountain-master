using System.Text.Json;
using System.Text.Json.Nodes;
using MountainMaster.Kern;

namespace MountainMaster.Tests;

public static class SpielstandTests
{
    private static string Ordner() => Path.Combine(Path.GetTempPath(), "mm_stand_" + Guid.NewGuid().ToString("N")[..10]);

    [Pruefung]
    public static void Speichern_und_Laden_ergibt_genau_denselben_Stand()
    {
        string d = Ordner();
        try
        {
            string pfad = Path.Combine(d, "stand1.json");
            var z = new Zufall(2026);
            for (int i = 0; i < 1234; i++) z.Gauss();
            var stand = new JsonObject { ["tag"] = 12, ["ort"] = "Everest, Südsattel", ["leute"] = new JsonArray("Toni", "Anna") };
            SpielstandDatei.Speichern(pfad, Spielstand.Von(z, stand));
            Ist.Wahr(!File.Exists(pfad + ".neu"), "keine Zwischendatei bleibt liegen");
            var e = SpielstandDatei.Laden(pfad);
            Ist.Gleich(Spielstand.AktuelleVersion, e.GeladeneVersion, "Version");
            Ist.Wahr(e.Sicherung is null, "bei gleicher Version keine Sicherung");
            Ist.Gleich(stand.ToJsonString(), e.Spielstand.Stand.ToJsonString(), "Inhalt");
            var z2 = e.Spielstand.WuerfelWiederherstellen();
            Ist.Gleich(ZufallProbe.ZustandText(z.Zustand), ZufallProbe.ZustandText(z2.Zustand), "Würfelstand gleich");
            for (int i = 0; i < 2000; i++) Ist.Gleich(z.Gauss(), z2.Gauss(), $"Gauß {i} nach dem Laden");
            for (int i = 0; i < 2000; i++) Ist.Gleich(z.RandInt(1, 100), z2.RandInt(1, 100), $"Wurf {i} nach dem Laden");
            Ist.Wahr(e.Sekunden < Grenzen.SpielstandSekunden, "Laden dauerte zu lang");
        }
        finally { Ort.Aufraeumen(d); }
    }

    // Ein "alter Stand" in einer früheren Form: Version 0 nannte den Würfel "w" und hatte "stand" als "daten".
    private static void SchreibeAlten(string pfad, Zufall z)
    {
        var heute = JsonNode.Parse(JsonSerializer.Serialize(Spielstand.Von(z, new JsonObject { ["tag"] = 3 })))!.AsObject();
        var alt = new JsonObject { ["version"] = 0, ["w"] = heute["wuerfel"]!.DeepClone(), ["daten"] = heute["stand"]!.DeepClone() };
        File.WriteAllText(pfad, alt.ToJsonString());
    }

    private static readonly Dictionary<int, Func<JsonObject, JsonObject>> Von0 = new()
    {
        [0] = o => { o["wuerfel"] = o["w"]!.DeepClone(); o.Remove("w"); o["stand"] = o["daten"]!.DeepClone(); o.Remove("daten"); return o; },
    };

    [Pruefung]
    public static void Aelterer_Stand_wird_gesichert_und_Schritt_fuer_Schritt_auf_die_neue_Version_gebracht()
    {
        string d = Ordner();
        try
        {
            Directory.CreateDirectory(d);
            string pfad = Path.Combine(d, "alt.json");
            var z = new Zufall(5);
            for (int i = 0; i < 100; i++) z.Random();
            SchreibeAlten(pfad, z);
            string vorher = File.ReadAllText(pfad);
            var e = SpielstandDatei.Laden(pfad, Von0);
            Ist.Gleich(0, e.GeladeneVersion, "geladene Version");
            Ist.Folge(new[] { 1 }, e.Schritte.ToList(), "Schritte");
            Ist.Wahr(e.Sicherung is not null && File.Exists(e.Sicherung), "Sicherung liegt da");
            Ist.Gleich(vorher, File.ReadAllText(e.Sicherung!), "Sicherung ist der alte Stand, unverändert");
            Ist.Gleich(3, e.Spielstand.Stand["tag"]!.GetValue<int>(), "Inhalt übernommen");
            var z2 = e.Spielstand.WuerfelWiederherstellen();
            Ist.Gleich(z.Random(), z2.Random(), "Würfel macht da weiter, wo er war");
            // die Datei liegt jetzt in der neuen Version und lädt ohne weitere Sicherung
            var e2 = SpielstandDatei.Laden(pfad);
            Ist.Gleich(Spielstand.AktuelleVersion, e2.GeladeneVersion, "Datei ist auf der neuen Version");
            Ist.Wahr(e2.Sicherung is null, "keine zweite Sicherung");
            Ist.Gleich(1, Directory.GetFiles(d, "*.sicherung-*").Length, "genau eine Sicherung");
        }
        finally { Ort.Aufraeumen(d); }
    }

    [Pruefung]
    public static void Mehrere_Schritte_laufen_der_Reihe_nach()
    {
        string d = Ordner();
        try
        {
            Directory.CreateDirectory(d);
            string pfad = Path.Combine(d, "alt.json");
            SchreibeAlten(pfad, new Zufall(1));
            var schritte = new Dictionary<int, Func<JsonObject, JsonObject>>(Von0)
            {
                [1] = o => { o["stand"]!["schritt1"] = true; return o; },
                [2] = o => { o["stand"]!["schritt2"] = o["stand"]!["schritt1"] is not null; return o; },
            };
            var e = SpielstandDatei.Laden(pfad, schritte, aktuelleVersion: 3);
            Ist.Folge(new[] { 1, 2, 3 }, e.Schritte.ToList(), "Schritte");
            Ist.Gleich(true, e.Spielstand.Stand["schritt2"]!.GetValue<bool>(), "Schritt 2 sah das Ergebnis von Schritt 1");
            Ist.Gleich(3, e.Spielstand.Version, "neue Version");
        }
        finally { Ort.Aufraeumen(d); }
    }

    [Pruefung]
    public static void Stand_aus_einer_neueren_Version_wird_nicht_angefasst()
    {
        string d = Ordner();
        try
        {
            Directory.CreateDirectory(d);
            string pfad = Path.Combine(d, "neu.json");
            var heute = JsonNode.Parse(JsonSerializer.Serialize(Spielstand.Von(new Zufall(1))))!.AsObject();
            heute["version"] = 99;
            File.WriteAllText(pfad, heute.ToJsonString());
            string vorher = File.ReadAllText(pfad);
            var e = Ist.Wirft<SpielstandException>(() => SpielstandDatei.Laden(pfad), "neuere Version");
            Ist.Gleich("spielstand.zu_neu", e.Schluessel, "Meldung");
            Ist.Gleich(vorher, File.ReadAllText(pfad), "Datei unverändert");
            Ist.Gleich(0, Directory.GetFiles(d, "*.sicherung-*").Length, "keine Sicherung nötig");
        }
        finally { Ort.Aufraeumen(d); }
    }

    [Pruefung]
    public static void Fehlender_oder_kaputter_Schritt_laesst_den_alten_Stand_unveraendert()
    {
        string d = Ordner();
        try
        {
            Directory.CreateDirectory(d);
            string pfad = Path.Combine(d, "alt.json");
            SchreibeAlten(pfad, new Zufall(1));
            string vorher = File.ReadAllText(pfad);
            var e1 = Ist.Wirft<SpielstandException>(() => SpielstandDatei.Laden(pfad, new Dictionary<int, Func<JsonObject, JsonObject>>()), "Schritt fehlt");
            Ist.Gleich("spielstand.schritt_fehlt", e1.Schluessel, "Meldung bei fehlendem Schritt");
            Ist.Gleich(vorher, File.ReadAllText(pfad), "Datei unverändert (fehlender Schritt)");
            var kaputt = new Dictionary<int, Func<JsonObject, JsonObject>> { [0] = _ => throw new InvalidOperationException("Feld fehlt") };
            var e2 = Ist.Wirft<SpielstandException>(() => SpielstandDatei.Laden(pfad, kaputt), "Schritt wirft");
            Ist.Gleich("spielstand.schritt_fehlgeschlagen", e2.Schluessel, "Meldung bei kaputtem Schritt");
            Ist.Gleich(vorher, File.ReadAllText(pfad), "Datei unverändert (kaputter Schritt)");
            Ist.Wahr(Directory.GetFiles(d, "*.sicherung-*").Length >= 1, "Sicherung wurde vorher angelegt");
        }
        finally { Ort.Aufraeumen(d); }
    }

    [Pruefung]
    public static void Kaputte_Stände_werden_mit_klarem_Satz_abgewiesen()
    {
        string d = Ordner();
        try
        {
            Directory.CreateDirectory(d);
            string pfad = Path.Combine(d, "x.json");
            Ist.Gleich("spielstand.fehlt", Ist.Wirft<SpielstandException>(() => SpielstandDatei.Laden(pfad), "fehlt").Schluessel, "Datei fehlt");
            File.WriteAllText(pfad, "{\"version\": 1, \"wuerfel\": ");
            Ist.Wahr(Ist.Wirft<SpielstandException>(() => SpielstandDatei.Laden(pfad), "kaputt").Schluessel.StartsWith("spielstand.kaputt"), "abgeschnitten");
            File.WriteAllText(pfad, "{\"wuerfel\": {}}");
            Ist.Gleich("spielstand.ohne_version", Ist.Wirft<SpielstandException>(() => SpielstandDatei.Laden(pfad), "ohne Version").Schluessel, "ohne Version");
            File.WriteAllText(pfad, "{\"version\": 1, \"stand\": {}}");
            Ist.Gleich("spielstand.ohne_wuerfel", Ist.Wirft<SpielstandException>(() => SpielstandDatei.Laden(pfad), "ohne Würfel").Schluessel, "ohne Würfel");
            File.WriteAllText(pfad, "[]");
            Ist.Wahr(Ist.Wirft<SpielstandException>(() => SpielstandDatei.Laden(pfad), "Liste").Schluessel.StartsWith("spielstand.kaputt"), "falsche Form");
        }
        finally { Ort.Aufraeumen(d); }
    }

    [Pruefung("spielstand")]
    public static void Ein_grosser_Spielstand_laedt_in_hoechstens_zehn_Sekunden()
    {
        string d = Ordner();
        try
        {
            string pfad = Path.Combine(d, "gross.json");
            // gut 25 MB Inhalt: 40.000 Leute mit je 40 Werten. Das ist mehr, als ein Prototyp je speichert.
            var z = new Zufall(1);
            var leute = new JsonArray();
            for (int i = 0; i < 40000; i++)
            {
                var o = new JsonObject { ["name"] = $"Person {i}", ["tag"] = i % 400 };
                var w = new JsonArray();
                for (int k = 0; k < 40; k++) w.Add(z.Random());
                o["werte"] = w;
                leute.Add(o);
            }
            SpielstandDatei.Speichern(pfad, Spielstand.Von(z, new JsonObject { ["leute"] = leute }));
            long groesse = new FileInfo(pfad).Length;
            Ist.Wahr(groesse > 20_000_000, $"Testdatei ist nur {groesse / 1048576.0:0.0} MB groß");
            var e = SpielstandDatei.Laden(pfad);
            Ist.Gleich(40000, e.Spielstand.Stand["leute"]!.AsArray().Count, "alle Leute geladen");
            Ist.Wahr(e.Sekunden <= Grenzen.SpielstandSekunden, $"Laden von {groesse / 1048576.0:0.0} MB dauerte {e.Sekunden:0.00} s");
        }
        finally { Ort.Aufraeumen(d); }
    }

    [Pruefung]
    public static void Kern_speichert_und_uebernimmt_den_Wuerfel()
    {
        string d = Ordner();
        try
        {
            using var kern = new Spielkern(Ort.Wurzel(), 77);
            for (int i = 0; i < 50; i++) kern.Wuerfel.Random();
            string pfad = Path.Combine(d, "kern.json");
            SpielstandDatei.Speichern(pfad, kern.Speicherstand());
            double naechste = kern.Wuerfel.Random();
            using var kern2 = new Spielkern(Ort.Wurzel(), 1);
            kern2.Uebernehme(SpielstandDatei.Laden(pfad).Spielstand);
            Ist.Gleich(naechste, kern2.Wuerfel.Random(), "übernommener Würfel macht da weiter");
        }
        finally { Ort.Aufraeumen(d); }
    }
}
