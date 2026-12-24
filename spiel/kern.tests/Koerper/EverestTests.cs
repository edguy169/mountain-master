using MountainMaster.Kern;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Welt;
using static MountainMaster.Tests.KoerperHilfe;

namespace MountainMaster.Tests;

/// <summary>
/// Die Tabelle "Probe am Everest mit Lagern und Nächten" nachgerechnet, ohne die Karte (Auftrag S3, "Realistisch oder nicht").
/// Los geht es auf 6.400 m, ausgeruht und angepasst, mit Nächten auf 7.300 und 7.900 m. Gutes Wetter, fertige Spur, niemand dreht um.
/// Die Gehzeit kommt aus P96 und steht nur für diese Probe hier, im Spiel rechnet sie die Bewegung.
/// </summary>
public static class EverestTests
{
    private static readonly Tabelle ZeitOhne = new(new double[] { 3000, 4000, 5000, 6000, 7000, 8000, 8500, 8850 }, new[] { 1, 1.1, 1.3, 1.6, 2.2, 3.7, 4.9, 5.5 });
    private static readonly Tabelle ZeitMit = new(new double[] { 3000, 4000, 5000, 6000, 7000, 8000, 8500, 8850 }, new[] { 1, 1.1, 1.3, 1.5, 1.7, 2.6, 3.3, 3.7 });

    /// <summary>Stunden für ein kurzes Stück auf festem Firn (P96). Bergab zählt nur die Hälfte von dem, was für die Höhe dazukommt.</summary>
    internal static double Stunden(double wert, double von, double bis, double km, bool flasche)
    {
        double f = (flasche ? ZeitMit : ZeitOhne)[(von + bis) / 2], hm = 150 + 50 * wert;
        if (bis < von) { f = 1 + (f - 1) / 2; hm *= 1.67; }
        double a = Math.Abs(bis - von) / hm, b = km / (3.25 + .25 * wert);
        return (Math.Max(a, b) + Math.Min(a, b) / 2) * f;
    }

    /// <summary>Ein Weg in Stücken von rund 50 Höhenmetern. Gibt die Stunden. Hört auf, wenn die Kraft zu Ende ist.</summary>
    internal static double Weg(Koerper k, double von, double bis, double km, double tagesform, Zufall r, double gefuehlt = -15, Schneestufe schnee = Schneestufe.Keiner, double mal = 1, Untergrund boden = Untergrund.Fest, int reihe = 0)
    {
        int n = Math.Max(1, (int)Math.Round(Math.Abs(bis - von) / 50));
        double t = 0;
        for (int i = 0; i < n && k.Energie > 0 && !k.Tot; i++)
        {
            double a = von + (bis - von) * i / n, b = von + (bis - von) * (i + 1) / n, h = Stunden(k.Koennen(Faehigkeit.Ausdauer), a, b, km / n, k.Flasche) * tagesform * mal;
            int platz = reihe <= 1 ? 1 : i % reihe + 1;
            Regeln.Bewege(k, Gang(h) with { HoeheVon = a, HoeheBis = b, Boden = boden, Schnee = schnee, Art = schnee > 0 ? Stueckart.Spuren : Stueckart.Gehen, PlatzInReihe = platz }, Luft((a + b) / 2, gefuehlt), r);
            t += h;
        }
        return t;
    }

    private static readonly (int Wert, double GipfelOhne, double ZurueckOhne, double ZurueckMit)[] Konzept =
        { (5, 1, 0, 100), (6, 15, 2, 100), (7, 59, 22, 100), (8, 93, 74, 100), (9, 100, 93, 100), (10, 100, 100, 100) };

    /// <summary>Annahme: Ein guter oder schlechter Tag heißt, dass alles so viel kürzer oder länger dauert, jeden Tag neu.</summary>
    internal const double Tagesform = .4;

    internal static (double Gipfel, double Zurueck, double Hinauf) Rechne(int wert, bool flasche, int laeufe, double form = Tagesform, Schneestufe schnee = Schneestufe.Keiner, double mal = 1, Untergrund boden = Untergrund.Fest, int reihe = 0)
    {
        var r = new Zufall(1);
        int oben = 0, heil = 0;
        double stunden = 0;
        var wer = Mensch(6, ausdauer: wert, hoehe: wert);
        for (int i = 0; i < laeufe; i++)
        {
            var k = Neu(wer, ("angepasst", 7000));
            double Form() => r.Triangular(1 - form, 1 + form, 1);
            Weg(k, 6400, 7300, 2.5, Form(), r);
            Schlaf(k, 7300, false);
            if (flasche) { for (int f = 0; f < 10; f++) k.Sauerstoff.Lade(); k.Flasche = true; }
            Weg(k, 7300, 7900, 1.7, Form(), r);
            Schlaf(k, 7900, flasche);
            double heute = Form();
            double t = Weg(k, 7900, 8850, 1.7, heute, r, schnee: schnee, mal: mal, boden: boden, reihe: reihe) / heute;
            if (k.Energie <= 0) continue;
            oben++; stunden += t;
            Weg(k, 8850, 7900, 1.7, heute, r);
            if (k.Energie > 0 && !k.Tot) heil++;
        }
        return (100.0 * oben / laeufe, 100.0 * heil / laeufe, stunden / Math.Max(1, oben));
        void Schlaf(Koerper k, double hoehe, bool mit) { k.Flasche = mit; Regeln.Schlafe(k, 8, ImZelt, Luft(hoehe, -25), r); }
    }

    [Pruefung]
    public static void Wie_viele_schaffen_den_Everest_vom_Suedsattel()
    {
        Console.WriteLine("       Everest, Ausdauer und Höhe je gleich. In Klammern das Konzept, in Prozent, ! heißt mehr als 10 daneben");
        Console.WriteLine("       Wert | ohne Flasche am Gipfel | ohne Flasche heil zurück | mit Flasche heil zurück | Stunden hinauf ohne und mit");
        double vorher = -1;
        foreach (var (w, g, z, zm) in Konzept)
        {
            var (o, h, t) = Rechne(w, false, 3000);
            var (_, hm, tm) = Rechne(w, true, 3000);
            Console.WriteLine($"       {w,4} | {o,5:0} ({g,3}) {Weit(o, g)} | {h,5:0} ({z,3}) {Weit(h, z)} | {hm,5:0} ({zm,3}) {Weit(hm, zm)} | {t:0.0} und {tm:0.0}");
            Ist.Wahr(h >= vorher, "wer stärker ist, kommt öfter heil zurück");
            Ist.Wahr(hm >= 95, "mit Flasche kommt fast jeder zurück");
            if (w <= 6) Ist.Wahr(h <= 10, "ohne Flasche kommt mit 6 und weniger fast keiner zurück");
            if (w == 7) Ist.Wahr(h < 50, "mit 7 stirbt der größte Teil, wenn er nicht umkehrt");
            if (w >= 9) Ist.Wahr(h > 85, "mit 9 hat man eine sehr gute Chance");
            if (w == 9) { Nah(8, t, .3, "Stunden ohne Flasche mit 9"); Nah(5.5, tm, .3, "Stunden mit Flasche mit 9"); }
            if (w == 5) { Nah(11.7, t == 0 ? 11.7 : t, .5, "Stunden ohne Flasche mit 5"); Nah(8, tm, .3, "Stunden mit Flasche mit 5"); }
            vorher = h;
        }
        static string Weit(double ist, double soll) => Math.Abs(ist - soll) > 10 ? "!" : " ";
    }

    [Pruefung]
    public static void Was_der_Boden_am_Gipfeltag_ausmacht()
    {
        (string Name, Schneestufe Schnee, double Mal, Untergrund Boden, int Reihe, int[] Soll)[] boden =
        {
            ("Fester Firn oder fertige Spur", Schneestufe.Keiner, 1, Untergrund.Fest, 0, new[] { 74, 93, 100 }),
            ("Knöcheltief, zu viert abwechselnd", Schneestufe.Knoecheltief, 1.15, Untergrund.Fest, 4, new[] { 38, 78, 99 }),
            ("Knöcheltief, zu zweit abwechselnd", Schneestufe.Knoecheltief, 1.15, Untergrund.Fest, 2, new[] { 27, 65, 97 }),
            ("Knöcheltief, allein gespurt", Schneestufe.Knoecheltief, 1.15, Untergrund.Fest, 1, new[] { 20, 56, 95 }),
            ("Bruchharsch", Schneestufe.Keiner, 1.5, Untergrund.Bruchharsch, 0, new[] { 0, 2, 60 }),
            ("Knietief, allein gespurt", Schneestufe.Knietief, 2, Untergrund.Fest, 1, new[] { 0, 0, 2 }),
        };
        Console.WriteLine("       Boden am Gipfeltag | 8 ohne Flasche heil | 9 ohne Flasche heil | 5 mit Flasche heil, in Klammern das Konzept");
        double[]? vorher = null;
        foreach (var (name, schnee, mal, b, reihe, soll) in boden)
        {
            var x = new[] { Rechne(8, false, 1500, Tagesform, schnee, mal, b, reihe).Zurueck, Rechne(9, false, 1500, Tagesform, schnee, mal, b, reihe).Zurueck, Rechne(5, true, 1500, Tagesform, schnee, mal, b, reihe).Zurueck };
            Console.WriteLine($"       {name,-36} | {x[0],4:0} ({soll[0]}) | {x[1],4:0} ({soll[1]}) | {x[2],4:0} ({soll[2]})");
            for (int i = 0; i < 3 && vorher is not null; i++) Ist.Wahr(x[i] <= vorher[i] + 2, name + " ist schwerer als der Boden davor");
            vorher = x;
        }
        Ist.Wahr(vorher![0] < 5 && vorher[1] < 5, "im Knietiefen kommt ohne Flasche auch der Beste nicht durch");
    }
}
