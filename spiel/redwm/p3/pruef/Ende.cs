using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Geld;
namespace Pruef;

// Erst wild spielen, dann aufhoeren, danach nur warten: was taucht nach 1 Tag, 1 Monat, 5 Jahren wieder auf?
public static class Ende
{
    public static void Lauf()
    {
        int faelle = 0; var funde = new SortedDictionary<string, (int, string)>();
        void Fund(string w, string d) { var a = funde.GetValueOrDefault(w); funde[w] = (a.Item1 + 1, a.Item2 ?? d); }
        string[] leben = { "profi", "leiter", "reich", "alt" };
        for (long saat = Start.Zahl("--ab", 1); saat < Start.Zahl("--ab", 1) + Start.Zahl("--zahl", 8); saat++)
        {
            var l = leben[saat % 4]; var k = Bau.Neu(saat, 120, l); var r = new Random((int)saat); int ich = k.Spieler;
            try
            {
                int wochen = 20 + r.Next(100);
                for (int w = 0; w < wochen && k.SpielerLebt; w++) { Affe.Woche(k, r, l); k.Weiter(7); }
                for (int w = 0; w < 100 && k.SpielerLebt && !k.Ruhm.HoereAuf(); w++) k.Weiter(7);
                if (!k.SpielerLebt || k.Ruhm.Stand(ich) != Karrierestand.Rente) continue;
                faelle++; var ab = k.Heute; var gesehen = new HashSet<string>(); foreach (var q in k.Fragen.Offen) Fund("offen beim Aufhoeren: " + q.Art, $"saat {saat} Zahl {q.Zahl}");
                while (k.SpielerLebt && k.Heute < ab.AddYears(5))
                {
                    foreach (var q in k.Fragen.Offen.ToArray())
                    {
                        if (q.Art.StartsWith("expeditionen/") || q.Art.StartsWith("planung/") || q.Art.StartsWith("ruhm/")) Fund("Frage nach dem Aufhoeren: " + q.Art, $"saat {saat} {(k.Heute.DayNumber - ab.DayNumber)} Tage danach");
                        k.Fragen.Beantworte(q.Nr, Start.Opt("--ohne") != null ? q.OhneAntwort : q.Vorschlag);
                    }
                    var vor = k.Heute; k.Weiter(1); if (k.Heute == vor) continue;
                    foreach (var f in k.Fahrten.Alle) if (f.Leute.Contains(ich) && f.Stand is Fahrtstand.Hinreise or Fahrtstand.AmBerg && gesehen.Add("h" + f.Nr)) Fund("FAEHRT NACH DEM AUFHOEREN LOS", $"saat {saat} Fahrt {f.Nr} {f.Art} {f.Ziel} {(k.Heute.DayNumber - ab.DayNumber)} Tage danach");
                    foreach (var f in k.Fahrten.Alle) if (gesehen.Contains("f" + f.Nr) && gesehen.Add("s" + f.Nr + f.Stand + f.Leute.Contains(ich) + f.Abreise)) Console.WriteLine($"  saat {saat} Fahrt {f.Nr} {k.Heute:yyyy-MM-dd} {f.Stand} ich dabei {f.Leute.Contains(ich)} Abreise {f.Abreise:yyyy-MM-dd}");
                    foreach (var f in k.Fahrten.Von(ich)) if (gesehen.Add("f" + f.Nr)) Fund($"wieder in einer Fahrt ({f.Art})", $"saat {saat} Fahrt {f.Nr} von {f.Von} Leiter ich {f.Leiter == ich} {f.Stand} nach {k.Heute.DayNumber - ab.DayNumber} Tagen");
                    if (k.Fahrten.Laufende(ich) is { } lf && gesehen.Add("l" + lf.Nr)) Fund("NACH DEM AUFHOEREN UNTERWEGS: " + lf.Art, $"saat {saat} Fahrt {lf.Nr} {lf.Stand} nach {k.Heute.DayNumber - ab.DayNumber} Tagen");
                    if (k.Expeditionen.Organisiert(ich) && gesehen.Add("o")) Fund("organisiert noch", $"saat {saat} nach {k.Heute.DayNumber - ab.DayNumber} Tagen");
                    if (k.Heute.Day == 1)
                    {
                        int v = k.Planung.Vorschlaege(ich, 3).Count; if (v > 0 && gesehen.Add("v")) Fund("Tourvorschlaege fuer den, der aufgehoert hat", $"saat {saat} {v} Stueck nach {k.Heute.DayNumber - ab.DayNumber} Tagen");
                        var j = k.Planung.Jahresplan(ich).ToArray(); if (j.Length > 0 && k.Heute > ab.AddYears(1) && gesehen.Add("j")) Fund("Jahresplan ein Jahr danach", $"saat {saat} {string.Join(",", j.Select(x => x.Art + " " + x.FahrtNr))}");
                        foreach (var vt in k.Geld.Vertraege(ich)) if (gesehen.Add("vt" + vt.Nr) && k.Heute > ab.AddDays(40)) Fund("Vertrag nach dem Aufhoeren", $"saat {saat} {vt} nach {k.Heute.DayNumber - ab.DayNumber} Tagen");
                    }
                }
            }
            catch (Exception e) { Affe.Fehler("ende saat " + saat, e); }
        }
        Console.WriteLine($"faelle {faelle}");
        foreach (var (w, (n, d)) in funde) Console.WriteLine($"{n,4}x {w} | {d}");
        foreach (var (w, (n, d)) in Affe.Abstuerze) Console.WriteLine($"{n,4}x ABSTURZ {w}\n{d.Substring(0, Math.Min(600, d.Length))}");
    }
}
