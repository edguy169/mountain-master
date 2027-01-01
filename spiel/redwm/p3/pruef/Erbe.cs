using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Geld;
using MountainMaster.Kern.Karriere.Ruhm;
using MountainMaster.Tests.Karriere;
namespace Pruef;

// Wild spielen, den Spieler sterben lassen, mit neuer Figur oder Kind weiter, dann 1 Tag, 1 Monat, Jahre beobachten.
public static class Erbe
{
    public static void Lauf()
    {
        int faelle = 0, kindfaelle = 0; var funde = new SortedDictionary<string, (int, string)>();
        void Fund(string w, string d) { var a = funde.GetValueOrDefault(w); funde[w] = (a.Item1 + 1, a.Item2 ?? d); }
        string[] leben = { "profi", "familie", "reich", "alt" };
        for (long saat = Start.Zahl("--ab", 1); saat < Start.Zahl("--ab", 1) + Start.Zahl("--zahl", 8); saat++)
        {
            var l = leben[saat % 4]; var k = Bau.Neu(saat, 120, l); var r = new Random((int)saat);
            try
            {
                int wochen = 30 + r.Next(120);
                for (int w = 0; w < wochen && k.SpielerLebt; w++) { Affe.Woche(k, r, l); k.Weiter(7); }
                if (k.SpielerLebt) k.Leute.Stirbt(k.Spieler, Todesart.Krankheit);
                k.Weiter(1); k.Weiter(1);
                if (!Weiterspielen.Geht(k.Kern)) { Fund("Weiterspielen geht nicht", $"saat {saat}"); continue; }
                int alt = k.Spieler; var kinder = k.Ruhm.Nachfolger;
                var altePost = k.Ruhm.Post.Count;
                if (kinder.Count > 0) { k = Weiterspielen.MitKind(k.Kern, kinder[0].Nummer); kindfaelle++; } else k = Weiterspielen.MitNeuem(k.Kern, Weltprobe.Spieler(k.Kern));
                int ich = k.Spieler; faelle++; var ab = k.Heute; var gesehen = new HashSet<string>();
                if (k.Fragen.Offen.Count > 0) Fund("alte Fragen offen: " + string.Join(",", k.Fragen.Offen.Select(q => q.Art)), $"saat {saat}");
                if (k.Fahrten.Von(ich).Count() > 0) Fund("neue Figur schon in Fahrt", $"saat {saat} " + string.Join(",", k.Fahrten.Von(ich).Select(f => f.Von + " " + f.Art)));
                while (k.SpielerLebt && k.Heute < ab.AddYears(Start.Zahl("--jahre", 3)))
                {
                    int t = k.Heute.DayNumber - ab.DayNumber;
                    foreach (var q in k.Fragen.Offen.ToArray())
                    {
                        // Fragen, die eine Nummer des Toten tragen
                        if (q.Zahl == alt) Fund("Frage mit dem alten Spieler: " + q.Art, $"saat {saat} {t} Tage");
                        if (q.Art.StartsWith("expeditionen/") && q.Zahl > 0 && k.Fahrten.Finde((int)q.Zahl) is { } qf && !qf.Leute.Contains(ich) && qf.Leiter != ich) Fund("Frage zu Fahrt ohne mich: " + q.Art, $"saat {saat} {t} Tage Fahrt {qf.Nr} Leiter {qf.Leiter} lebt {k.Bestand.Lebt(qf.Leiter)}");
                        k.Fragen.Beantworte(q.Nr, q.OhneAntwort);
                    }
                    var vor = k.Heute; k.Weiter(1); if (k.Heute == vor) continue;
                    foreach (var f in k.Fahrten.Von(ich)) if (f.Von is not "beruf" && gesehen.Add("f" + f.Nr) && t < 2) Fund($"Fahrt gleich nach Wechsel ({f.Art})", $"saat {saat} {f.Von}");
                    if (k.Lage != Lebenslage.Zuhause && k.Fahrten.Laufende(ich) is null && gesehen.Add("lage")) Fund("Lage nicht Zuhause ohne Fahrt: " + k.Lage, $"saat {saat} {t} Tage");
                    if (k.Heute.Day == 1)
                    {
                        foreach (var p in k.Ruhm.Post) if (gesehen.Add("p" + p.Nr) && p.ToString().Contains($" {alt},")) Fund("Post nennt alten Spieler", $"saat {saat} {p}");
                        foreach (var v in k.Planung.Jahresplan(ich)) if (v.FahrtNr > 0 && k.Fahrten.Finde(v.FahrtNr) is { } jf && !jf.Leute.Contains(ich)) Fund("Jahresplan mit fremder Fahrt", $"saat {saat} {jf.Nr}");
                        if (k.Expeditionen.Organisiert(alt) && gesehen.Add("orgalt")) Fund("Toter Spieler organisiert noch", $"saat {saat} {t} Tage");
                        foreach (var f in k.Fahrten.Alle) { if (f.Stand == Fahrtstand.Geplant && (f.Leute.Contains(alt) || f.Leiter == alt)) Fund("Toter Spieler in geplanter Fahrt", $"saat {saat} {f.Nr}"); if (k.Expeditionen.ImBasislager(f.Nr).Any(u => u.Wer == alt)) Fund("Toter Spieler im Basislager", $"saat {saat}"); if (f.Stand == Fahrtstand.Geplant && k.Expeditionen.Organisator(f.Nr) == alt) Fund("Toter Spieler als Organisator", $"saat {saat} {f.Nr} {f.Art} {f.Von}"); }
                    }
                }
            }
            catch (Exception e) { Affe.Fehler("erbe saat " + saat, e); }
        }
        Console.WriteLine($"faelle {faelle} davon mit Kind {kindfaelle}");
        foreach (var (w, (n, d)) in funde) Console.WriteLine($"{n,4}x {w} | {d}");
        foreach (var (w, (n, d)) in Affe.Abstuerze) Console.WriteLine($"{n,4}x ABSTURZ {w}\n{d.Substring(0, Math.Min(900, d.Length))}");
    }
}
