using System.Collections;
using MountainMaster.Kern.Karriere;
namespace Redwm;

public static partial class Befehle
{
    private static object StandVon(Karrierewelt k, int wer) { var a = Feld(Thema(k, "Geld"), "_geld"); return a.GetType().GetProperties(Alles).First(p => p.GetIndexParameters().Length == 1).GetValue(a, new object[] { wer }); }

    /// <summary>Kredit bei der Trennung: Restschuld des Paares vorher und nachher.</summary>
    public static void Trennfund(int saat)
    {
        var w = Welt.Neu(saat, 200);
        FragtSeiten.Fragt = false;
        w.K.Weiter(365 * 6);
        var geld = Thema(w.K, "Geld");
        var leute = w.K.Bestand.Lebende.Select(p => p.Nummer).Where(n => n != w.Ich && w.K.Bestand.Alter(n) >= 30).ToArray();
        int partner = leute.First(n => ((IList)Feld(StandVon(w.K, n), "Kredite")).Count == 0);
        foreach (int vorJahren in new[] { 0, 10, 20 })
        {
            var mein = (IList)Feld(StandVon(w.K, w.Ich), "Kredite"); var seine = (IList)Feld(StandVon(w.K, partner), "Kredite"); mein.Clear(); seine.Clear();
            var k = Activator.CreateInstance(Art("Kredit"), true)!;
            Setze(k, "Betrag", 10000); Setze(k, "Jahre", 25); Setze(k, "Rate", 130); Setze(k, "Seit", w.K.Heute.AddYears(-vorJahren));
            seine.Add(k);
            int vorher = w.K.Geld.Haushalt(partner).Kreditrest + w.K.Geld.Haushalt(w.Ich).Kreditrest;
            Ruf(geld, "Trennen", partner, w.Ich); Ruf(geld, "Trennen", w.Ich, partner);      // wie die zwei Meldungen "Getrennt"
            int a = w.K.Geld.Haushalt(partner).Kreditrest, b = w.K.Geld.Haushalt(w.Ich).Kreditrest;
            Console.WriteLine($"Saat {saat}: Partner hat 10000 M auf 25 Jahre, läuft seit {vorJahren} Jahren. Restschuld vorher zusammen {vorher}. Nach der Trennung Partner {a} + Spieler {b} = {a + b}.");
        }
    }

    /// <summary>Gebuchter Urlaub und Umzug in eine andere Gegend.</summary>
    public static void Urlaubfund(int saat)
    {
        var w = Welt.Neu(saat, 200);
        FragtSeiten.Fragt = false;
        w.K.Weiter(365 * 3);
        while (w.K.Heute.Month != 2) w.K.Weiter(1);
        var geld = Thema(w.K, "Geld"); int jahr = w.K.Heute.Year, gezeigt = 0;
        var orte = w.K.Leute.Wohnorte;
        foreach (var p in w.K.Bestand.Lebende.ToArray())
        {
            int n = p.Nummer;
            if (w.K.Geld.Urlaubsrest(n, jahr) < 15) continue;
            var g = StandVon(w.K, n);
            var frei = (IList)Feld(g, "Frei"); frei.Clear(); ((IDictionary)Feld(g, "UrlaubWeg")).Clear();
            int anspruch = w.K.Geld.Urlaubsrest(n, jahr);
            var ab = new DateOnly(jahr, 6, 1);
            w.K.Geld.NimmFrei(n, ab, ab.AddDays(27));
            int rest1 = w.K.Geld.Urlaubsrest(n, jahr);
            var beruf = (string)Feld(g, "Beruf");
            string nach = orte.FirstOrDefault(o => o == "Hamburg") ?? orte.First();
            var kl = Ruf(geld, "Wer", n); var von = (string)Feld(kl, "Heimat"); if (von == nach) nach = "München";
            w.K.Verteiler.Schritt(() => Ruf(Thema(w.K, "Leute"), "ZiehtUm", n, nach));
            int rest2 = w.K.Geld.Urlaubsrest(n, jahr);
            if ((string)Feld(g, "Beruf") != beruf) continue;
            var ab2 = new DateOnly(jahr, 9, 1);
            w.K.Geld.NimmFrei(n, ab2, ab2.AddDays(27));
            int bezahlt = frei.Cast<object>().Sum(f => ((IEnumerable)Feld(f, "Urlaub")).Cast<(int Jahr, int Tage)>().Where(u => u.Jahr == jahr).Sum(u => u.Tage));
            if (rest1 == rest2) continue;
            Console.WriteLine($"Saat {saat}: Mensch {n} ({beruf}), {von} nach {nach} im Februar {jahr}. Anspruch {anspruch} Tage, nach Juni-Buchung Rest {rest1}, nach dem Umzug Rest {rest2}, nach Buchung im September bezahlte Tage zusammen {bezahlt}.");
            if (++gezeigt == 3) break;
        }
        if (gezeigt == 0) Console.WriteLine("Saat " + saat + ": kein Fall");
    }
}
