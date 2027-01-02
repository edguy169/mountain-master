using System.Diagnostics;
using MountainMaster.Kern;

namespace MountainMaster.Tests;

/// <summary>S2: viele Kletterer. Speicher, Spielstand und Zeit, und dass beim Rechnen keine Datei gebraucht wird.</summary>
public static class MengenTests
{
    private sealed record Messung(int Anzahl, double Erzeugen, long Speicher, long Datei, double Speichern, double Laden, double Koepfe);

    private static Messung Miss(int anzahl)
    {
        var kern = KletterHilfe.Neu(61);
        _ = kern.Anlage;
        long vorher = GC.GetTotalMemory(true);
        var uhr = Stopwatch.StartNew();
        Teams.Mitkletterer(kern.Anlage, kern.Kartei, kern.Wuerfel, anzahl);
        double erzeugen = uhr.Elapsed.TotalSeconds;
        long speicher = GC.GetTotalMemory(true) - vorher;

        uhr.Restart();
        foreach (var k in kern.Kartei.Alle) kern.Bild(k, new DateOnly(1963, 1, 1));
        double koepfe = uhr.Elapsed.TotalSeconds;

        string pfad = Path.Combine(Path.GetTempPath(), $"mm_s2_{anzahl}_{Environment.ProcessId}.json");
        try
        {
            uhr.Restart();
            SpielstandDatei.Speichern(pfad, kern.Speicherstand());
            double speichern = uhr.Elapsed.TotalSeconds;
            long datei = new FileInfo(pfad).Length;
            var neu = KletterHilfe.Neu(1);
            uhr.Restart();
            neu.Uebernehme(SpielstandDatei.Laden(pfad).Spielstand);
            double laden = uhr.Elapsed.TotalSeconds;
            Ist.Gleich(anzahl, neu.Kartei.Anzahl, "alle wieder da");
            return new(anzahl, erzeugen, speicher, datei, speichern, laden, koepfe);
        }
        finally
        {
            File.Delete(pfad);
        }
    }

    // Lädt keine Gegend. Die eigenen Zeiten (Spielstand laden, ein Kopf) prüft sie unten selbst, die ganze Messreihe hat keine Vorgabe (STABIL)
    [Pruefung]
    public static void Speicher_Spielstand_und_Zeit_wachsen_nur_mit_der_Zahl()
    {
        Miss(100);                       // einmal warm laufen
        var m = new[] { Miss(100), Miss(1000), Miss(3000) };
        foreach (var x in m)
            Console.WriteLine($"       {x.Anzahl,5} Kletterer: erzeugen {x.Erzeugen:0.000} s, Speicher {x.Speicher / 1024.0 / 1024:0.00} MB, " +
                $"Spielstand {x.Datei / 1024.0 / 1024:0.00} MB, speichern {x.Speichern:0.000} s, laden {x.Laden:0.000} s, alle Bilder {x.Koepfe:0.000} s");
        double jeKlein = (double)m[1].Datei / m[1].Anzahl, jeGross = (double)m[2].Datei / m[2].Anzahl;
        Ist.Wahr(jeGross < jeKlein * 1.2, "Spielstand je Kletterer bleibt gleich");
        Ist.Wahr(m[2].Speicher / 3000.0 < m[1].Speicher / 1000.0 * 1.4, "Speicher je Kletterer bleibt gleich");
        Ist.Wahr(m[2].Erzeugen < m[1].Erzeugen * 3 * 2 + 0.1, "Zeit zum Erzeugen wächst mit der Zahl");
        Ist.Wahr(m[2].Laden < 10, "Spielstand laden unter 10 Sekunden");
        Ist.Wahr(m[2].Koepfe / 3000 < 0.5, "ein Kopf unter 0,5 Sekunden");
    }

    /// <summary>Die Daten werden in einen Zwischenordner kopiert, geladen und dort gelöscht. Wer danach noch liest, fällt auf.</summary>
    [Pruefung("gegend")]
    public static void Beim_Rechnen_wird_keine_Datei_gelesen_oder_geschrieben()
    {
        string quelle = Path.Combine(Ort.Wurzel(), "daten");
        string ordner = Path.Combine(Path.GetTempPath(), $"mm_s2_daten_{Environment.ProcessId}");
        Directory.CreateDirectory(ordner);
        Anlage anlage;
        try
        {
            foreach (string f in Directory.GetFiles(quelle, "*.json")) File.Copy(f, Path.Combine(ordner, Path.GetFileName(f)), true);
            using var dokumente = new Dokumente(ordner);
            anlage = new Anlage(dokumente.Lies);
            Directory.Delete(ordner, true);
            var kartei = new Kartei();
            var r = new Zufall(5);
            Teams.Mitkletterer(anlage, kartei, r, 500);
            Teams.Gewuerfelt(anlage, kartei, r, Anspruch.Aus(8, 0, 3000), 100);
            foreach (var v in Vorlage.Alle) Teams.AusVorlage(anlage, kartei, r, v);
            var n = NeuerKletterer.Gewuerfelt(anlage, kartei, r);
            n.Fertig(kartei, r);
            foreach (var k in kartei.Alle) anlage.Gesichter.Bild(k, 1985, Array.Empty<string>());
            Ist.Wahr(!Directory.Exists(ordner), "nichts neu angelegt");
        }
        finally
        {
            if (Directory.Exists(ordner)) Directory.Delete(ordner, true);
        }

        // Und im Quelltext des Strangs kommt kein Zugriff auf Dateien vor.
        var verboten = new[] { "File.", "Directory.", "FileStream", "StreamReader", "StreamWriter" };
        foreach (string f in Directory.GetFiles(Path.Combine(Ort.Wurzel(), "spiel", "kern", "Kletterer"), "*.cs"))
            foreach (string v in verboten)
                Ist.Wahr(!File.ReadAllText(f).Contains(v), Path.GetFileName(f) + " greift auf Dateien zu: " + v);
    }

    private sealed class Dokumente(string ordner) : IDisposable
    {
        private readonly Dictionary<string, System.Text.Json.JsonDocument> _d = new(StringComparer.Ordinal);
        public System.Text.Json.JsonElement Lies(string name)
        {
            if (!_d.TryGetValue(name, out var d))
                _d[name] = d = System.Text.Json.JsonDocument.Parse(File.ReadAllBytes(Path.Combine(ordner, name + ".json")));
            return d.RootElement;
        }
        public void Dispose() { foreach (var d in _d.Values) d.Dispose(); }
    }
}
