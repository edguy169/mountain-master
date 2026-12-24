using System.Diagnostics;
using MountainMaster.Kern;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Tests.Welt;

/// <summary>S1.3, Wetter, Vorhersage und Tageslicht.</summary>
public static class WetterTests
{
    private static Wetter Neu(long saat = 1) => new(JahrTests.Daten["wetter"], saat);
    private static Vorhersage Bericht(Wetter w) => new(w, JahrTests.Daten["werte_nach_jahr"]);
    private const string Eiger = "BERNESE_ALPS", Everest = "KHUMBU_MAHALANGUR_HIMAL";

    [Pruefung]
    public static void Dieselbe_Welt_hat_immer_dasselbe_Wetter_egal_in_welcher_Reihenfolge_man_fragt()
    {
        var a = Neu(9); var b = Neu(9);
        var tage = Enumerable.Range(0, 400).Select(i => new DateOnly(1975, 1, 1).AddDays(i)).ToArray();
        var vor = tage.Select(t => a.Schritt(Eiger, 3967, t, 1)).ToArray();
        var zurueck = tage.Reverse().Select(t => b.Schritt(Eiger, 3967, t, 1)).Reverse().ToArray();
        Ist.Folge(vor, zurueck, "vorwärts und rückwärts gefragt");
        Ist.Wahr(!vor.SequenceEqual(tage.Select(t => Neu(10).Schritt(Eiger, 3967, t, 1))), "eine andere Welt hat anderes Wetter");
    }

    [Pruefung]
    public static void Nachbarzonen_haben_dieselben_Phasen()
    {
        var w = Neu();
        for (int i = 0; i < 300; i++)
        {
            var t = new DateOnly(1966, 1, 1).AddDays(i);
            Ist.Gleich(w.PhaseAn(Eiger, t, 1), w.PhaseAn("PENNINE_ALPS_VALAIS_ALPS", t, 1), "Eiger und Matterhorn liegen in derselben Großwetterlage");
        }
    }

    [Pruefung]
    public static void Tageslicht_wie_im_Konzept()
    {
        var w = Neu();
        static string Uhr(double h) { int m = (int)Math.Round(h * 60); return $"{m / 60}:{m % 60:00}"; }
        var e = w.Hell(Everest, new DateOnly(1963, 5, 21))!.Value;
        Ist.Wahr(Math.Abs(e.Von - 4.75) < .1 && Math.Abs(e.Bis - 19.25) < .1, $"Everest im Mai von 4:45 bis 19:15, gerechnet {Uhr(e.Von)} bis {Uhr(e.Bis)}");
        var d = w.Hell(Eiger, new DateOnly(1963, 12, 21))!.Value;
        Ist.Wahr(Math.Abs(d.Von - 7) < .25 && Math.Abs(d.Bis - 17) < .25, $"Eiger im Dezember von 7 bis 17 Uhr, gerechnet {Uhr(d.Von)} bis {Uhr(d.Bis)}");
        Ist.Gleich<(double, double)?>((0, 24), w.Hell("ALASKA_RANGE", new DateOnly(1963, 6, 21)), "am Denali wird es im Juni nie dunkel");
        Ist.Wahr(w.Dunkel(Eiger, new DateOnly(1963, 12, 21), 6) && !w.Dunkel(Eiger, new DateOnly(1963, 12, 21), 12), "morgens dunkel, mittags hell");
    }

    [Pruefung]
    public static void Vorhersage_stimmt_so_oft_wie_im_Konzept()
    {
        var w = Neu(4);
        var v = Bericht(w);
        const int n = 6000;
        foreach (var (jahr, quelle, risiko, voraus, soll) in new[] { (1963, Wetterquelle.Radio, 5.0, 2, .71), (1963, Wetterquelle.Radio, 5.0, 12, .41), (2020, Wetterquelle.Radio, 5.0, 5, .80), (1963, Wetterquelle.EigenerDienst, 5.0, 3, .79),
                     (1990, Wetterquelle.NurHimmel, 5.0, 1, .55), (1963, Wetterquelle.Radio, 8.0, 1, .77), (1963, Wetterquelle.Radio, 8.0, 9, .52), (1965, Wetterquelle.Radio, 5.0, 1, .71 + .04 * 2 / 7), (2020, Wetterquelle.EigenerDienst, 9.0, 1, .94) })
        {
            Ist.Wahr(Math.Abs(v.Trefferchance(Eiger, jahr, voraus, quelle, risiko) - soll) < 1e-9, $"Chance {jahr} {quelle} {voraus} Tage voraus");
            int richtig = 0;
            var start = new DateOnly(jahr, 1, 1);
            for (int i = 0; i < n; i++)
            {
                var heute = start.AddDays(i % 340);
                string zone = i / 340 % 2 == 0 ? Eiger : "PENNINE_ALPS_VALAIS_ALPS";
                var ws = i / 680 == 0 ? (w, v) : Andere(i / 680);
                if (ws.v.Fuer(zone, heute, voraus, quelle, risiko)[voraus] == ws.v.Tagesphase(zone, heute.AddDays(voraus))) richtig++;
            }
            Ist.Wahr(Math.Abs(richtig / (double)n - soll) < .025, $"{jahr} {quelle} {voraus} Tage voraus: {richtig / (double)n:0.000} statt {soll:0.000}");
        }
        Ist.Wahr(Math.Abs(v.Trefferchance(Everest, 1963, 2, Wetterquelle.Radio, 5) - .65) < 1e-9, "am Everest 6 Punkte weniger");
        Ist.Wahr(Math.Abs(v.Trefferchance("ELLSWORTH_MOUNTAINS", 1963, 2, Wetterquelle.Radio, 5) - .63) < 1e-9, "in der Antarktis 8 Punkte weniger");
        Ist.Wahr(Math.Abs(v.Kosten(Wetterquelle.EigenerDienst, 1980) - 6.1) < 1e-9 && v.Kosten(Wetterquelle.NurHimmel, 1980) == 0, "Kosten am Tag");
        Ist.Folge(new[] { 1.0, 1, 2, 4, 4 }, new[] { 1, 3, 5, 8, 10 }.Select(x => v.MerktUmschwungStunden(x)).ToArray(), "Umschwung merken");
    }

    private static readonly Dictionary<int, (Wetter w, Vorhersage v)> Welten = new();
    private static (Wetter w, Vorhersage v) Andere(int i)
    {
        if (!Welten.TryGetValue(i, out var x)) { var w = Neu(1000 + i); Welten[i] = x = (w, Bericht(w)); }
        return x;
    }

    [Pruefung]
    public static void Falsche_Vorhersage_nennt_nur_die_Nachbarphase_und_bleibt_beim_Neuladen_gleich()
    {
        var w = Neu(4);
        var v = Bericht(w);
        int gut = 0, sturm = 0;
        for (int i = 0; i < 3000; i++)
        {
            var heute = new DateOnly(1963, 1, 1).AddDays(i);
            var f = v.Fuer(Eiger, heute, 14, Wetterquelle.NurHimmel, 5);
            Ist.Folge(f, Bericht(Neu(4)).Fuer(Eiger, heute, 14, Wetterquelle.NurHimmel, 5), "neu geladen dasselbe");
            Ist.Gleich(v.Tagesphase(Eiger, heute), f[0], "heute sieht man es");
            for (int d = 1; d <= 14; d++)
            {
                var echt = v.Tagesphase(Eiger, heute.AddDays(d));
                Ist.Wahr(Math.Abs((int)echt - (int)f[d]) <= 1, "nur die Nachbarphase");
                if (echt == Phase.Schlecht && f[d] == Phase.Gut) gut++;
                if (echt == Phase.Schlecht && f[d] == Phase.Sturm) sturm++;
            }
            if (i % 100 != 0) i += 40;
        }
        Ist.Wahr(gut > 0 && sturm > 0, "statt schlecht kommt gut oder Sturm");
    }

    [Pruefung]
    public static void Umschwung_ist_das_Ende_der_Phase()
    {
        var w = Neu(2);
        var t = new DateOnly(1970, 7, 3);
        for (int i = 0; i < 200; i++)
        {
            var tag = t.AddDays(i);
            var jetzt = w.PhaseAn(Eiger, tag, 1);          // Schritt 1 beginnt um 8 Uhr
            var (h, danach) = w.Umschwung(Eiger, tag, 8);
            Ist.Wahr(h > 0 && Math.Abs(Wetter.TagNr(tag) + (8 + h) / 24 - jetzt.Bis) < 1e-6, "bis zum Ende der laufenden Phase");
            Ist.Wahr((jetzt.Art == Phase.Gut) != (danach == Phase.Gut), "auf gut folgt schlecht oder Sturm und umgekehrt");
        }
    }

    private const double Klick = .2;               // Sekunden, P324

    [Pruefung]
    public static void Alte_Woche_so_schnell_wie_junge_und_ohne_Dateien()
    {
        var w = Neu(3);
        var v = Bericht(w);
        void Woche(int jahr)
        {
            for (int d = 0; d < 7; d++)
            {
                var t = new DateOnly(jahr, 6, 1).AddDays(d);
                for (int h = 2000; h <= 8000; h += 300) w.Tag(Everest, h, t);
                v.Fuer(Everest, t, 14, Wetterquelle.Radio, 6);
                w.Hell(Everest, t);
            }
        }
        GelaendeTests.OhneDateien("Wetter einer Woche", () => { Woche(1963); Woche(2019); });
        // Rechnet nebenher ein anderes Programm, wird eine einzelne Messung langsam. Deshalb abwechselnd und mehrmals messen, es zählt die schnellste
        double Zeit(int jahr) { var u = Stopwatch.StartNew(); Woche(jahr); return u.Elapsed.TotalSeconds; }
        double jung = 9, alt = 9;
        for (int i = 0; i < 60 && (i < 5 || alt >= jung * 1.6 + .002 || alt >= Klick); i++) { jung = Math.Min(jung, Zeit(1963)); alt = Math.Min(alt, Zeit(2019)); }
        Console.WriteLine($"       eine Woche mit 21 Höhen: 1963 {jung * 1000:0.0} ms, 2019 {alt * 1000:0.0} ms");
        Ist.Wahr(alt < jung * 1.6 + .002, "die alte Woche ist nicht langsamer"); Ist.Wahr(jung < Klick && alt < Klick, "eine Woche geht in einem Klick");
    }

    [Pruefung]
    public static void Runden_wie_Python()
    {
        foreach (var (x, y) in new[] { (.25, .2), (.75, .8), (-.25, -.2), (.35, .3), (1.05, 1.1), (-3.05, -3.0), (2.675, 2.7), (-27.95, -27.9), (0, 0), (12.349999999999, 12.3) })
            Ist.Gleich(y, Wetter.AufZehntel(x), $"round({x}, 1)");
    }

    [Pruefung]
    public static void Jede_Gegend_kennt_ihre_Zone()
    {
        var w = Neu();
        Ist.Gleich("CALIFORNIA_SIERRA_NEVADA", w.ZoneVon(Probenhilfe.Gelaende(Ort.Yosemite)), "Yosemite");
        Ist.Gleich(Eiger, w.ZoneVon(Probenhilfe.Gelaende(Ort.Eiger)), "Eiger");
    }
}
