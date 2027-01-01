using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Ruhm;
using MountainMaster.Kern.Seiten.Karriere;
using MountainMaster.Tests.Karriere.Ereignisse;

namespace MountainMaster.Tests.Karriere.Beheben;

/// <summary>Von 1963 bis 2000, mit Speichern und Laden zwischendurch. Stirbt die Figur, geht es mit jemand Neuem in derselben Welt weiter. MM_BIS setzt ein anderes Ende.</summary>
public static class LangeKarriereTests
{
    [Pruefung]
    public static void Von_1963_bis_2000_mit_Speichern_und_Laden()
    {
        int bis = int.TryParse(Environment.GetEnvironmentVariable("MM_BIS"), out int b) ? b : 2000, saat = int.TryParse(Environment.GetEnvironmentVariable("MM_SAAT"), out int s) ? s : 5; var k = Ereignisprobe.Anfang(saat, 60); var z = new Random(saat); int figuren = 1, geladen = 0, fragen = 0, jahr = k.Heute.Year; var uhr = System.Diagnostics.Stopwatch.StartNew();
        while (k.Heute < new DateOnly(bis, 1, 1))
        {
            Tag(k, z, ref fragen);
            if (!k.SpielerLebt || k.Ruhm.Stand(k.Spieler) == Karrierestand.Rente) { k = Weiterspielen.MitNeuem(k.Kern, NeuerKletterer.Gewuerfelt(k.Kern.Anlage, k.Kern.Kartei, k.Kern.Wuerfel, Math.Min(k.Heute.Year, 2000)).Fertig(k.Kern.Kartei, k.Kern.Wuerfel)); figuren++; }
            // Halbjährlich gespeichert und geladen, mitten in allem, was gerade läuft. Danach geht es mit dem geladenen Spiel weiter
            if (k.Heute.Day != 17 || k.Heute.Month is not (3 or 9)) continue; var neu = Ereignisprobe.Kopie(k); Ist.Gleich(Weltprobe.Stand(k), Weltprobe.Stand(neu), $"{k.Heute} geladen ist gleich gespeichert"); k = neu; geladen++;
            if (k.Heute.Year != jahr) { jahr = k.Heute.Year; if (jahr % 5 == 0) Console.WriteLine($"  {jahr}: {uhr.Elapsed.TotalSeconds:0} s, Figur {figuren}, {k.Bestand.Alter(k.Spieler)} Jahre, Konto {k.Geld.Konto(k.Spieler)}, {k.Ruhm.TourenVon(k.Spieler).Count()} Touren, {k.Beziehungen.Freunde(k.Spieler).Count} Freunde"); }
        }
        Console.WriteLine($"  {geladen} mal geladen, {figuren} Figuren, {fragen} Fragen"); Ist.Wahr(geladen >= 2 * (bis - 1963) - 1, "oft genug geladen");
    }
    private static void Tag(Karrierewelt k, Random z, ref int fragen)
    {
        k.Weiter(1); foreach (var f in k.Fragen.Offen.ToArray()) if (k.SpielerLebt && k.Fragen.Finde(f.Nr) is not null) { fragen++; k.Fragen.Beantworte(f.Nr, z.Next(4) == 0 ? z.Next(f.Antworten.Count) : f.Vorschlag); }
        if (k.SpielerLebt && k.Lage == Lebenslage.Zuhause && z.Next(12) == 0) Ereignisprobe.Druecke(k, z); if (k.Rueckblick.Zeilen.Count > 0) k.Rueckblick.Gelesen();
    }
}
