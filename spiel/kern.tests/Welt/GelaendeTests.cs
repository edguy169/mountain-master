using System.Diagnostics;
using MountainMaster.Kern;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Tests.Welt;

/// <summary>S1.1, Gelände: Laden nach Auswahl, Nachschlagen ohne Suchen, keine Datei während der Rechnung.</summary>
public static class GelaendeTests
{
    private static readonly string[] Beide = { Ort.Yosemite, Ort.Eiger };

    /// <summary>Lässt etwas laufen und prüft, dass dabei keine Datei gelesen oder geschrieben wird. Unter Linux zählt zusätzlich das Betriebssystem mit.</summary>
    public static void OhneDateien(string was, Action tun)
    {
        tun();                                     // einmal vorweg, damit die Übersetzung beim ersten Aufruf nicht mitzählt
        long l = Dateizugriff.Gelesen, s = Dateizugriff.Geschrieben;
        // Das Betriebssystem zählt auch ein paar Zeichen mit, die .NET sich selbst schickt. Wer wirklich eine Datei anfasst, tut es jedes Mal, deshalb reicht ein sauberer Durchgang
        long a, b, c, d; int mal = 0;
        do { (a, b) = Betriebssystem(); tun(); (c, d) = Betriebssystem(); } while ((c - a > Selbst || d != b) && ++mal < 5);
        Ist.Gleich(l, Dateizugriff.Gelesen, was + ", gelesene Dateien während der Rechnung");
        Ist.Gleich(s, Dateizugriff.Geschrieben, was + ", geschriebene Dateien während der Rechnung");
        Ist.Wahr(c - a <= Selbst && d - b == 0, $"{was}, Zugriffe laut Betriebssystem {c - a} gelesen, {d - b} geschrieben");
    }

    private const long Selbst = 4096;              // das Nachsehen selbst liest eine kleine Datei des Betriebssystems

    private static (long Gelesen, long Geschrieben) Betriebssystem()
    {
        if (!File.Exists("/proc/self/io")) return (0, 0);
        var z = File.ReadAllLines("/proc/self/io").Select(x => x.Split(": ")).ToDictionary(x => x[0], x => long.Parse(x[1]));
        return (z["rchar"], z["wchar"]);
    }

    [Pruefung("gegend")]
    public static void Yosemite_betreten() => Betreten(Ort.Yosemite, 70895, 125, 114, 506);

    [Pruefung("gegend")]
    public static void Eiger_betreten() => Betreten(Ort.Eiger, 753495, 212, 406, 0);

    private static void Betreten(string ordner, int felder, int routen, int orte, int netze)
    {
        using var kern = new Spielkern(Ort.Wurzel(), 1);
        kern.Starte();
        Ist.Wahr(kern.Gelaende is null && kern.Massiv is null, "ohne Auswahl ist keine Gegend geladen");
        Ist.Wahr(kern.Bericht.Ok, "Start ohne Fehler: " + kern.Bericht);
        Ist.Wahr(kern.Gegenden.Any(g => g.Ordner == ordner && g.Da && g.Felder == felder), "die Gegend steht zur Auswahl");
        var b = kern.Betrete(ordner);
        Ist.Wahr(b.Ok, "Laden ohne Fehler: " + b);
        var g = kern.Gelaende!;
        Ist.Gleich(ordner, g.Ordner, "geladen wird, was ausgewählt ist");
        Ist.Gleich(felder, g.N, "Felder");
        Ist.Gleich(routen, g.Routen.Count, "Routen");
        Ist.Gleich(orte, g.Orte.Count, "Orte");
        if (netze > 0) Ist.Gleich(netze, g.Wandnetze.Count, "Wandnetze");
        Console.WriteLine($"       {g.Name}: {b.Sekunden:0.00} s, {b.DateienGelesen} Dateien, {b.BytesGelesen / 1048576.0:0} MB, {g.Wandnetze.Count} Wandnetze, Speicher {GC.GetTotalMemory(true) / 1048576.0:0} MB");
        GC.KeepAlive(kern);
    }

    [Pruefung]
    public static void Nachbarn_gelten_in_beide_Richtungen()
    {
        foreach (string o in Beide)
        {
            var g = Probenhilfe.Gelaende(o);
            var b = g.Berg;
            for (int f = 0; f < g.N; f++)
            {
                if (b.NachbarVon[f] == b.NachbarVon[f + 1]) throw new PruefungFehlt($"Feld {f} hat keinen Nachbarn");
                for (int k = b.NachbarVon[f]; k < b.NachbarVon[f + 1]; k++)
                {
                    int z = b.Schritt(b.Nachbar[k], f);
                    if (z < 0 || g.SchrittHoehe[z] != -g.SchrittHoehe[k] || b.Laenge[z] != b.Laenge[k]) throw new PruefungFehlt($"Schritt {f} nach {b.Nachbar[k]} passt nicht zum Rückweg");
                }
            }
        }
    }

    [Pruefung]
    public static void Routen_sind_Ketten_von_Nachbarn_und_lassen_sich_nachschlagen()
    {
        foreach (string o in Beide)
        {
            var g = Probenhilfe.Gelaende(o);
            foreach (var r in g.Routen)
            {
                Ist.Wahr(ReferenceEquals(r, g.Route(r.Id)), "Route nach Kennung " + r.Id);
                Ist.Wahr(g.RoutenAmZiel(r.Ziel).Contains(r.Nr), "Route am Berg");
                Ist.Gleich(r.OhneLinie, r.Felder.Length == 0, "ohne Linie heißt ohne Felder, " + r.Id);
                for (int i = 0; i < r.Felder.Length; i++)
                {
                    Ist.Wahr(i == 0 || g.SindNachbarn(r.Felder[i - 1], r.Felder[i]) || r.Pendel.Any(p => p.Glied == i - 1), $"{r.Id}, Glied {i} ist Nachbar des vorigen oder kommt nach einem Pendel");
                    Ist.Wahr(g.RoutenAmFeld(r.Felder[i]).Contains(r.Nr), "Feld kennt seine Route");
                    int p = g.PlatzInRoute(r.Nr, r.Felder[i]);
                    Ist.Wahr(p >= 0 && p <= i && r.Felder[p] == r.Felder[i], "Platz in der Kette");
                }
            }
            int leer = Enumerable.Range(0, g.N).First(f => g.RoutenAmFeld(f).Count == 0);
            Ist.Gleich(-1, g.PlatzInRoute(0, leer), "Feld ohne Route");
        }
        var y = Probenhilfe.Gelaende(Ort.Yosemite);
        var nose = y.Route("ROUTE_EL_CAPITAN_THE_NOSE")!;
        Ist.Gleich("Platten und Risse zur Sickle Ledge", y.AbschnittAn(nose.Nr, 0)!.Name, "erster Abschnitt der Nose");
    }

    [Pruefung]
    public static void Wandnetze_und_Felder_passen_zusammen()
    {
        foreach (string o in Beide)
        {
            var g = Probenhilfe.Gelaende(o);
            int daneben = 0, amNetz = 0;
            foreach (var w in g.Wandnetze)
                foreach (int f in w.FeldJePunkt)
                {
                    if (f >= g.N) throw new PruefungFehlt($"Wandnetz {w.Kurz} nennt ein Feld, das es nicht gibt");
                    if (f >= w.FelderVon && f < w.FelderVon + w.Felder) { amNetz++; if (!ReferenceEquals(g.WandVon(f), w)) daneben++; }
                }
            Ist.Wahr(amNetz > 0, "Punkte im Wandnetz");
            Ist.Gleich(0, daneben, $"{o}, Punkte, deren Feld zu einem anderen Wandnetz zählt");
        }
        var cap = Probenhilfe.Gelaende(Ort.Yosemite).WandNachKurz("e01elcap")!;
        Ist.Wahr(cap.FeldAn(-11.1, 1300) >= cap.FelderVon, "am Fuß der Nose steht die Wand");
        Ist.Gleich(-1, cap.FeldAn(99999, 1300), "neben der Wand ist kein Feld");
    }

    [Pruefung]
    public static void In_der_Naehe_findet_dasselbe_wie_alles_durchsehen()
    {
        foreach (string o in Beide)
        {
            var g = Probenhilfe.Gelaende(o);
            var z = new Zufall(3);
            for (int n = 0; n < 40; n++)
            {
                int f = (int)z.RandInt(0, g.N - 1);
                double x = g.X[f], y = g.Y[f], r = z.Uniform(1, 900), weit = r * 10;
                var soll = Enumerable.Range(0, g.N).Where(i => { double a = g.X[i] - x, b = g.Y[i] - y; return a * a + b * b <= r * r; }).ToList();
                Ist.Folge(soll, g.FelderInDerNaehe(x, y, r), "Felder in der Nähe");
                var orte = g.OrteInDerNaehe(x, y, weit);
                Ist.Gleich(g.Orte.Count(p => p.Art != "verweis" && Math.Pow((float)p.X - x, 2) + Math.Pow((float)p.Y - y, 2) <= weit * weit), orte.Count, "Orte in der Nähe");
            }
        }
        var e = Probenhilfe.Gelaende(Ort.Eiger);
        var eiger = e.Orte.First(p => p.Name == "Eiger" && p.Art == "gipfel");
        Ist.Gleich(eiger.Nr, e.OrteInDerNaehe(eiger.X, eiger.Y, 2000)[0], "der nächste Ort zuerst");
        Ist.Wahr(e.OrteAmFeld(eiger.Feld).Contains(eiger.Nr), "Ort nach Feld");
    }

    [Pruefung("klick")]
    public static void Tausende_Fragen_kosten_nichts_und_lesen_keine_Datei()
    {
        var g = Probenhilfe.Gelaende(Ort.Eiger);
        long summe = 0;
        OhneDateien("Nachschlagen", () =>
        {
            var z = new Zufall(1);
            for (int i = 0; i < 20000; i++)
            {
                int f = (int)z.RandInt(0, g.N - 1);
                foreach (int n in g.Nachbarn(f)) summe += n;
                summe += g.RoutenAmFeld(f).Count + g.OrteAmFeld(f).Count + (g.WandVon(f)?.Nr ?? 0);
                if (i % 20 == 0) summe += g.OrteInDerNaehe(g.X[f], g.Y[f], 3000).Count + g.FelderInDerNaehe(g.X[f], g.Y[f], 300).Count;
            }
        });
        Ist.Wahr(summe > 0, "es kam etwas heraus");
    }

    [Pruefung]
    public static void Im_Kern_liest_nur_wer_darf()
    {
        // Dateien liest und schreibt nur, was beim Start, beim Betreten einer Gegend und beim Speichern läuft
        var darf = new[] { "Daten/Dateizugriff.cs", "Daten/DatenLader.cs", "Daten/Massiv.cs", "Spielstand/SpielstandDatei.cs", "Einstellungen.cs", "Texte.cs" };
        string kern = Path.Combine(Ort.Spiel(Ort.Wurzel()), "kern", "Welt");
        foreach (string f in Directory.GetFiles(kern, "*.cs", SearchOption.AllDirectories))
        {
            string t = File.ReadAllText(f);
            foreach (string w in new[] { "File.", "FileStream", "Directory.", "StreamReader", "StreamWriter", "Console." })
                Ist.Wahr(!t.Contains(w), $"{Path.GetFileName(f)} benutzt {w}, das dürfen nur {string.Join(", ", darf)}");
        }
    }
}
