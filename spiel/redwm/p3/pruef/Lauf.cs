using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Ruhm;
using MountainMaster.Tests.Karriere;
namespace Pruef;

public static class Lauf
{
    // welt: viele Karrieren, jede Woche klickt der Spieler, nach jedem Tag die festen Summen
    public static void Welt()
    {
        int ab = Start.Zahl("--ab", 1), zahl = Start.Zahl("--zahl", 1), bis = Start.Zahl("--bis", 1975), leute = Start.Zahl("--leute", 200);
        var gesamt = System.Diagnostics.Stopwatch.StartNew(); int maxMin = Start.Zahl("--min", 9);
        for (long saat = ab; saat < ab + zahl && gesamt.Elapsed.TotalMinutes < maxMin; saat++)
        {
            string leben = Bau.Leben[saat % Bau.Leben.Length];
            var r = new Random((int)saat); var k = Bau.Neu(saat, leute, leben); var p = new Pruefer(k, saat); int figuren = 1, tage = 0; var uhr = System.Diagnostics.Stopwatch.StartNew();
            try
            {
                while (k.Heute.Year < bis && gesamt.Elapsed.TotalMinutes < maxMin)
                {
                    Affe.Woche(k, r, leben);
                    for (int t = 0; t < 7; t++) { var vorher = k.Heute; for (int i = 0; i < 50 && k.Heute == vorher; i++) k.Weiter(1); tage++; p.Tag(); }
                    if (Weiterspielen.Geht(k.Kern))
                    {
                        var kinder = k.Ruhm.Nachfolger; string wie; p.VorWechsel(); int alt = k.Spieler;
                        if (kinder.Count > 0 && r.Next(3) > 0) { var n = kinder[r.Next(kinder.Count)]; k = Weiterspielen.MitKind(k.Kern, n.Nummer); wie = "kind"; }
                        else { var neu = Weltprobe.Spieler(k.Kern); k = Weiterspielen.MitNeuem(k.Kern, neu); wie = "neu"; }
                        figuren++; Affe.Getan["weiterspielen " + wie] = Affe.Getan.GetValueOrDefault("weiterspielen " + wie) + 1; p.Neu(k); p.NachWechsel(alt, wie);
                    }
                }
            }
            catch (Exception e) { Affe.Fehler("LAUF saat " + saat, e); }
            Console.WriteLine($"saat {saat} {leben}: bis {k.Heute:yyyy-MM-dd}, {tage} Tage, {figuren} Figuren, {uhr.Elapsed.TotalSeconds:0} s");
        }
        Pruefer.Ausgabe();
        Console.WriteLine("GETAN " + string.Join(", ", Affe.Getan.Select(x => x.Key + "=" + x.Value)));
        foreach (var a in Affe.Abstuerze) Console.WriteLine($"ABSTURZ {a.Value.Zahl}x {a.Key}");
        foreach (var a in Affe.Abstuerze.Where(a => a.Key.StartsWith("LAUF")).Take(3)) Console.WriteLine(a.Value.Erstes);
    }
}
