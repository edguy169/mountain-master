using System.Diagnostics;
using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;

namespace MountainMaster.Tests.Karriere;

/// <summary>Was jede Prüfung im World Mode braucht: eine Welt bauen, laufen lassen, speichern und nachmessen.</summary>
public static class Weltprobe
{
    /// <summary>Eine neue Welt in einem eigenen Kern. Ohne Angabe sind alle Themen echt. Wer nur sein eigenes prüfen will, gibt <c>Themenwahl.Nur("geld")</c>.</summary>
    public static Karrierewelt Neu(int leute = 200, long saat = 1, Themenwahl? themen = null, bool mitSpieler = false)
    {
        var kern = KletterHilfe.Neu(saat);
        int ich = mitSpieler ? Spieler(kern).Nummer : 0;
        return kern.BeginneKarriere(new Karriereangaben(leute, ich, saat, themen));
    }

    /// <summary>Die eigene Figur: ein gewürfelter Kletterer.</summary>
    public static Kletterer Spieler(Spielkern kern) => kern.NeuerKletterer().Fertig(kern.Kartei, kern.Wuerfel);

    /// <summary>Der ganze Teil des World Mode im Spielstand als Text. Zwei Welten sind gleich, wenn dieser Text gleich ist.</summary>
    public static string Stand(Karrierewelt k) => k.Speichern().ToJsonString();

    /// <summary>Speichert den ganzen Kern und lädt ihn in einen frischen, so wie es das Spiel macht.</summary>
    public static Karrierewelt NachDemLaden(Karrierewelt k)
    {
        string pfad = Path.Combine(Path.GetTempPath(), "mm_karriere_" + Guid.NewGuid().ToString("N") + ".json");
        try
        {
            SpielstandDatei.Speichern(pfad, k.Kern.Speicherstand());
            var neu = KletterHilfe.Neu(99);
            neu.Uebernehme(SpielstandDatei.Laden(pfad).Spielstand);
            return neu.Karrierewelt ?? throw new PruefungFehlt("nach dem Laden läuft keine Karriere mehr");
        }
        finally { File.Delete(pfad); }
    }

    /// <summary>Lädt nur den World Mode neu, mit der angegebenen Wahl der Themen. Der Kern bleibt derselbe.</summary>
    public static Karrierewelt NeuGeladen(Karrierewelt k, Themenwahl? themen = null) =>
        Karrierewelt.Laden(k.Kern, System.Text.Json.Nodes.JsonNode.Parse(Stand(k))!.AsObject(), themen);

    /// <summary>Lässt die Welt bis zu diesem Tag laufen, gibt die Sekunden.</summary>
    public static double Laufe(Karrierewelt k, DateOnly bis)
    {
        var uhr = Stopwatch.StartNew();
        while (k.Heute < bis) k.BisZu(bis);
        return uhr.Elapsed.TotalSeconds;
    }

    /// <summary>Welches Thema in dieser Zeit wie viel gebraucht hat, die fünf langsamsten Anlässe.</summary>
    public static string Zeiten(Karrierewelt k) =>
        string.Join(", ", k.Messung.Zeiten.Take(5).Select(z => string.Create(System.Globalization.CultureInfo.InvariantCulture, $"{z.Thema} bei {z.Was} {z.Ms:0.0} ms ({z.Mal} mal)")));

    /// <summary>Zwei Spielwochen, eine ruhige im Winter und eine im Hochsommer, in Sekunden, dazu wie viele Leute im Hochsommer unterwegs sind (Plan v5, Tempo der Welt). Rechnet die Zeit dazwischen auch, misst sie aber nicht.</summary>
    public static (double Ruhig, double Sommer, int Unterwegs, string Langsam) ZweiWochen(Karrierewelt k, int jahr)
    {
        Laufe(k, new DateOnly(jahr, 1, 21));
        k.Messung.Leeren(); k.Messung.An = true;
        double ruhig = Laufe(k, new DateOnly(jahr, 1, 28));
        k.Messung.An = false;
        Laufe(k, new DateOnly(jahr, 7, 22));
        k.Messung.An = true;
        double sommer = Laufe(k, new DateOnly(jahr, 7, 29));
        k.Messung.An = false;
        return (ruhig, sommer, k.Fahrten.Alle.Where(f => f.Laeuft).Sum(f => f.Leute.Count), Zeiten(k));
    }
}
