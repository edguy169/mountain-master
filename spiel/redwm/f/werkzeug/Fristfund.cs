using MountainMaster.Kern.Karriere;
namespace Redwm;

public static partial class Befehle
{
    /// <summary>Alle ums Jahr verschobenen, noch unbezahlten Fahrten einer Welt: was passiert am alten Zahltag?</summary>
    public static void Fristfund(int saat, int jahre)
    {
        var w = Welt.Neu(saat, 400);
        FragtSeiten.Fragt = false;
        w.K.Weiter(365);
        var ab = new Dictionary<int, DateOnly>(); var offen = new Dictionary<int, (DateOnly alt, int[] leute, int leiter)>();
        int verschoben = 0, unbezahlt = 0, frueh = 0, raus = 0, geplatzt = 0; var bsp = new List<string>();
        var uhr = System.Diagnostics.Stopwatch.StartNew();
        for (int tag = 0; tag < 365 * jahre && uhr.Elapsed.TotalSeconds < 420; tag++)
        {
            w.K.Weiter(1);
            foreach (var f in w.K.Fahrten.Alle)
            {
                if (ab.TryGetValue(f.Nr, out var a) && f.Abreise >= a.AddDays(360) && f.Stand == Fahrtstand.Geplant)
                {
                    verschoben++;
                    var altZahl = w.K.Geld.Zahltag(f).AddYears(-1);
                    if (!w.K.Geld.IstBezahlt(f.Nr) && altZahl > w.K.Heute) { unbezahlt++; offen[f.Nr] = (altZahl, f.Leute.ToArray(), f.Leiter); }
                }
                ab[f.Nr] = f.Abreise;
                if (offen.TryGetValue(f.Nr, out var o) && w.K.Heute >= o.alt.AddDays(2))
                {
                    offen.Remove(f.Nr);
                    bool bez = w.K.Geld.IstBezahlt(f.Nr); var weg = o.leute.Where(n => !f.Leute.Contains(n) && w.K.Bestand.Lebt(n)).ToArray();
                    if (bez) frueh++; if (weg.Length > 0) raus++; if (f.Stand == Fahrtstand.Geplatzt) geplatzt++;
                    if (bsp.Count < 6 && (bez || weg.Length > 0)) bsp.Add($"Fahrt {f.Nr} Abreise {f.Abreise}, alter Zahltag {o.alt}: kassiert {bez}, {weg.Length} raus{(weg.Contains(o.leiter) ? " darunter der Leiter" : "")}, Stand {f.Stand}");
                }
            }
        }
        Console.WriteLine($"Saat {saat} bis {w.K.Heute}: verschoben {verschoben}, davon unbezahlt mit altem Zahltag noch vor sich {unbezahlt}; am alten Zahltag kassiert {frueh}, Leute heraus {raus}, Fahrt geplatzt {geplatzt}");
        foreach (var b in bsp) Console.WriteLine("  " + b);
    }
}
