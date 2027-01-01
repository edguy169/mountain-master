using System.Collections;
using MountainMaster.Kern.Karriere;
namespace Redwm;

public static partial class Befehle
{
    public static void Urlaubstellen(int saat)
    {
        var w = Welt.Neu(saat, 200); FragtSeiten.Fragt = false; w.K.Weiter(365 * 2);
        while (w.K.Heute.Month != 2) w.K.Weiter(1);
        var k = w.K; var geld = Thema(k, "Geld"); int ok = 0, nein = 0; int jahr = k.Heute.Year;
        void P(string name, object soll, object ist) { bool g = Equals(soll, ist); if (g) ok++; else nein++; Console.WriteLine($"{(g ? "stimmt" : "ABWEICHUNG")}\t{name}\tsoll {soll}\tist {ist}"); }
        static int Werktage(DateOnly a, DateOnly b) { int n = 0; for (var t = a; t <= b; t = t.AddDays(1)) if (t.DayOfWeek is not (DayOfWeek.Saturday or DayOfWeek.Sunday)) n++; return n; }
        foreach (int n in new[] { w.Ich, k.Bestand.Lebende.Select(p => p.Nummer).First(x => x != w.Ich && k.Bestand.Alter(x) is > 25 and < 45) })
        {
            string wer = n == w.Ich ? "Spieler" : "anderer"; bool sp = n == w.Ich;
            var g = StandVon(k, n);
            void Neu_() { ((IList)Feld(g, "Frei")).Clear(); ((IDictionary)Feld(g, "UrlaubWeg")).Clear(); ((IList)Feld(g, "Fehlt")).Clear(); Setze(g, "KrankBezahltBis", null); Setze(g, "Beruf", "FACTORY_INDUSTRIAL"); Setze(g, "BerufSeit", new DateOnly(jahr - 5, 1, 1)); Setze(g, "GesperrtBis", null); Setze(g, "Stand", 50000); Setze(g, "Seit", k.Heute); Setze(g, "Summe", 0); Setze(g, "Lernt", ""); }
            Neu_();
            int anspruch = k.Geld.Urlaubsrest(n, jahr); int satzG = 0;
            double satz = (double)Ruf(geld, "Lohnsatz", n, "FACTORY_INDUSTRIAL", g, (string)Ruf(geld, "Land", n));
            var a = new DateOnly(jahr, 6, 1); var b = a.AddDays(9);
            int v = k.Geld.Konto(n); k.Geld.NimmFrei(n, a, b); int wt = Werktage(a, b);
            P($"NimmFrei {wer}: {wt} Werktage vom Anspruch {anspruch}", anspruch - Math.Min(anspruch, wt), k.Geld.Urlaubsrest(n, jahr));
            P($"NimmFrei {wer}: im Anspruch kostet nichts", 0, v - k.Geld.Konto(n));
            int rest = k.Geld.Urlaubsrest(n, jahr);
            k.Geld.NimmFrei(n, a, b);
            P($"NimmFrei {wer}: dieselbe Zeit noch einmal zählt nicht doppelt", rest, k.Geld.Urlaubsrest(n, jahr));
            var c = new DateOnly(jahr, 9, 1); var d = c.AddDays(69); v = k.Geld.Konto(n); k.Geld.NimmFrei(n, c, d);
            int ohne = Werktage(c, d) - rest;
            P($"NimmFrei {wer}: über den Anspruch, Rest null", 0, k.Geld.Urlaubsrest(n, jahr));
            P($"NimmFrei {wer}: {ohne} Tage ohne Lohn (anderer zahlt sofort, Spieler am Monatsende)", sp ? 0 : (int)Math.Round(ohne * satz), v - k.Geld.Konto(n));
            var frei = (IList)Feld(g, "Frei"); v = k.Geld.Konto(n);
            var lang = frei.Cast<object>().First(x => (DateOnly)Feld(x, "Von") == c);
            Ruf(geld, "GibZurueck", n, g, lang);
            P($"Freizeit zurückgeben {wer}: Resttage wieder da", rest, k.Geld.Urlaubsrest(n, jahr));
            P($"Freizeit zurückgeben {wer}: Lohn wieder da", sp ? 0 : (int)Math.Round(ohne * satz), k.Geld.Konto(n) - v);
            // Krank
            Neu_(); var bis = k.Heute.AddDays(21); v = k.Geld.Konto(n); Ruf(geld, "LiegtKrank", n, g, bis);
            int krank = Werktage(k.Heute, bis.AddDays(-1));
            P($"Verletzt {wer}: {krank} Werktage ohne Lohn", (int)Math.Round(krank * satz), v - k.Geld.Konto(n));
            v = k.Geld.Konto(n); Ruf(geld, "LiegtKrank", n, g, bis);
            P($"Verletzt {wer}: derselbe Zeitraum nicht zweimal", 0, v - k.Geld.Konto(n));
            // Zu spät zurück
            Neu_(); var fr = Neu("Freizeit"); Setze(fr, "Von", k.Heute.AddDays(-20)); Setze(fr, "Bis", k.Heute.AddDays(-11)); Setze(fr, "Plan", k.Heute.AddDays(-11)); frei.Add(fr);
            v = k.Geld.Konto(n); Ruf(geld, "Verspaetet", n, g, fr, k.Heute.AddDays(-1), false);
            int spaet = Werktage(k.Heute.AddDays(-10), k.Heute.AddDays(-1));
            P($"Zu spät zurück {wer}: {spaet} Werktage", (int)Math.Round(spaet * satz), v - k.Geld.Konto(n));
            // Berufswechsel: gebuchte Zeit wird neu angemeldet
            Neu_(); k.Geld.NimmFrei(n, a, b);
            Ruf(geld, "SetzeBeruf", n, g, "GENERAL_WORKER", false);
            var neu = frei.Cast<object>().Where(x => (DateOnly)Feld(x, "Von") == a).ToArray();
            P($"Berufswechsel {wer}: Buchung genau einmal da", 1, neu.Length);
            int gezaehlt = neu.SelectMany(x => ((IEnumerable)Feld(x, "Urlaub")).Cast<(int Jahr, int Tage)>()).Sum(u => u.Tage);
            var weg = (IDictionary)Feld(g, "UrlaubWeg");
            P($"Berufswechsel {wer}: gezählte Tage wie gebucht", gezaehlt, weg.Contains(jahr) ? (int)weg[jahr]! : 0);
        }
        Console.WriteLine($"stimmt {ok}, Abweichung {nein}");
    }
}
