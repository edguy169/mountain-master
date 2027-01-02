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

    // ---- FIX-W: gemessene Temperatur, Sturm und Wind ----------------------------------------------------------------------------------

    /// <summary>Wind bis zum Ende zählt am ganzen Tag, die Temperatur um die Mittagszeit. Zehn Jahre, damit der Zufall klein bleibt.</summary>
    private static (double Mittag, double Mittel, double Sturm, double Ab60, double Wind) Klima(string zone, double hoehe, int jahre, params int[] monate)
    {
        var w = Neu(11); int n = 0, s = 0, v60 = 0; double t = 0, m = 0, v = 0;
        for (var d = new DateOnly(1963, 1, 1); d.Year < 1963 + jahre; d = d.AddDays(1))
        {
            if (!monate.Contains(d.Month)) continue;
            var x = w.Tag(zone, hoehe, d); n++; t += x[1].Grad; m += x.Average(y => y.Grad); v += x.Average(y => y.WindKmh);
            if (x.Any(y => y.WindKmh >= 60)) v60++;
            if (x.Any(y => y.WindKmh >= 60 || y.Phase == Phase.Sturm)) s++;
        }
        return (t / n, m / n, (double)s / n, (double)v60 / n, v / n);
    }

    [Pruefung]
    public static void An_den_Polen_und_auf_Inlandeis_so_kalt_wie_gemessen()
    {
        foreach (var (was, zone, hoehe, monate, von, bis) in new[]
        {
            ("Nordpol im März und April", "NORTH_POLE", 0.0, new[] { 3, 4 }, -28.0, -21.0), ("Südpol im November und Dezember", "SOUTH_POLE", 2835, new[] { 11, 12 }, -34, -28), ("Südpol im Juli", "SOUTH_POLE", 2835, new[] { 7 }, -63, -56),
            ("Grönland, Summit im Juli", "GREENLAND_ICE_SHEET", 3207, new[] { 7 }, -13, -7), ("Grönland, Summit im Januar", "GREENLAND_ICE_SHEET", 3207, new[] { 1 }, -43, -36), ("Alert im Januar", "ELLESMERE_ISLAND", 65, new[] { 1 }, -32, -26),
            ("Gipfel des Mount Vinson im Dezember und Januar", "ELLSWORTH_MOUNTAINS", 4892, new[] { 12, 1 }, -33, -24), ("Gipfel des Denali im Juni", "ALASKA_RANGE", 6190, new[] { 6 }, -28, -18),
        })
        {
            double t = Klima(zone, hoehe, 10, monate).Mittel;
            Ist.Wahr(t > von && t < bis, $"{was}: {t:0.0} Grad, gemessen zwischen {von} und {bis}");
        }
        Ist.Wahr(Klima("NORTH_POLE", 0, 10, 3, 4).Mittag < -15, "auch mittags bleibt es am Nordpol im Frühling kalt");
        Ist.Wahr(Klima("GREENLAND_ICE_SHEET", 2607, 10, 5, 6, 7).Mittag < 0, "in der Mitte Grönlands taut es mittags im Mittel nicht");
    }

    [Pruefung]
    public static void Vom_Eis_auf_den_Berg_ohne_Sprung()
    {
        var w = Neu(3);
        foreach (string zone in w.Zonen.Where(z => w.Zone(z).Boden is not null))
            foreach (int monat in new[] { 1, 4, 7, 10 })
                for (double h = 0; h < 6000; h += 25)
                {
                    double a = w.Schritt(zone, h, new DateOnly(1970, monat, 14), 2).Grad, b = w.Schritt(zone, h + 25, new DateOnly(1970, monat, 14), 2).Grad;
                    Ist.Wahr(Math.Abs(a - b) < 1.2, $"{zone} im Monat {monat} zwischen {h} und {h + 25} m springt es von {a} auf {b} Grad");
                }
    }

    [Pruefung]
    public static void Patagonien_stuermt_mehr_als_die_Haelfte_der_Tage_mit_kurzen_Fenstern()
    {
        foreach (var (zone, hoehe) in new[] { ("CHALTEN_MASSIF", 2730.0), ("SOUTHERN_PATAGONIAN_ICEFIELD", 1850), ("NORTHERN_PATAGONIAN_ICEFIELD", 1450), ("TORRES_DEL_PAINE", 2600), ("CORDILLERA_DARWIN", 2370) })
        {
            double s = Klima(zone, hoehe, 10, 11, 12, 1, 2).Sturm;
            Ist.Wahr(s > .5 && s < .75, $"{zone}: Sturm an {s:P0} der Tage im Sommer, gemessen rund 60 %");
            Ist.Wahr(Neu().Zone(zone).FensterTage.Max() < 3, "die Fenster bleiben kurz");
        }
    }

    [Pruefung]
    public static void Sturm_und_Wind_passen_in_jeder_Zone_zur_Messung()
    {
        var zonen = JahrTests.Daten["wetter"].GetProperty("zonen"); var w = Neu(); int n = 0; double summe = 0;
        foreach (var p in zonen.EnumerateObject())
        {
            if (p.Value.GetProperty("breite").GetDouble() is > -22 and < 22) continue;       // in den Tropen heißt Sturm Gewitter
            var me = p.Value.GetProperty("messung"); double soll = me.GetProperty("sturmtage").EnumerateArray().Average(x => x.GetDouble()), wind = me.GetProperty("wind_kmh").EnumerateArray().Average(x => x.GetDouble());
            var k = Klima(p.Name, me.GetProperty("hoehe").GetDouble(), 4, Enumerable.Range(1, 12).ToArray());
            Ist.Wahr(Math.Abs(k.Sturm - soll) < .25, $"{p.Name}: Sturm an {k.Sturm:P0} der Tage, gemessen {soll:P0}");
            Ist.Wahr(k.Wind < wind * 1.7 + 5 && k.Wind > wind * .6 - 5, $"{p.Name}: im Mittel {k.Wind:0} km/h, gemessen {wind:0}");
            // Orkney liegt am weitesten daneben, es teilt sich die Stürme mit den schottischen Bergen
            summe += Math.Abs(k.Sturm - soll); n++;
        }
        Ist.Wahr(summe / n < .06, $"im Mittel {summe / n:P1} daneben");
    }

    [Pruefung]
    public static void Am_Eiger_gibt_es_auch_im_Sommer_ab_und_zu_einen_Sturmtag()
    {
        double sommer = Klima(Eiger, 3450, 30, 5, 6, 7, 8).Ab60 * 30.7, winter = Klima(Eiger, 3450, 30, 12, 1, 2).Ab60 * 30;
        Ist.Wahr(sommer > .3 && sommer < 2.5, $"{sommer:0.0} Tage im Monat ab 60 km/h, am Jungfraujoch gemessen 1,1");
        Ist.Wahr(winter > 4 && winter < 9, $"im Winter {winter:0.0}, am Jungfraujoch gemessen 6,5");
    }

    /// <summary>Im Monsun gibt es in Nepal fast jeden Tag Niederschlag, in Kathmandu im Juli an 96 % der Tage. Die Menge im Monat ist dieselbe wie ohne die neue Regel, und außerhalb des Monsuns ändert sich nichts (W2).</summary>
    [Pruefung]
    public static void Im_Monsun_schneit_es_in_Nepal_fast_jeden_Tag()
    {
        var ohne = System.Text.Json.Nodes.JsonNode.Parse(JahrTests.Daten["wetter"].GetRawText())!; foreach (var z in ohne["zonen"]!.AsObject()) z.Value!.AsObject().Remove("monsun"); var alt = System.Text.Json.JsonSerializer.SerializeToElement(ohne);
        (double Tage, double Menge) Juli(System.Text.Json.JsonElement d, string zone, int monat) { int n = 0, nass = 0; double summe = 0; for (int s = 1; s <= 4; s++) { var w = new Wetter(d, s); for (int j = 1963; j < 1975; j++) for (var t = new DateOnly(j, monat, 1); t.Month == monat; t = t.AddDays(1)) { double x = w.Tag(zone, 6500, t).Sum(q => q.RegenMm + q.SchneeCm); n++; summe += x; if (x > 0) nass++; } } return ((double)nass / n, summe / n * 30); }
        foreach (string zone in new[] { Everest, "ANNAPURNA_HIMAL", "KANGCHENJUNGA_HIMAL", "BHUTAN_HIMALAYA" })
        {
            var neu = Juli(JahrTests.Daten["wetter"], zone, 7); var vor = Juli(alt, zone, 7); Console.WriteLine($"       {zone} im Juli: an {vor.Tage:P0} der Tage {vor.Menge:0} cm, jetzt an {neu.Tage:P0} {neu.Menge:0} cm");
            Ist.Wahr(neu.Tage is > .86 and < .99, $"{zone}: Niederschlag an {neu.Tage:P0} der Tage");       // seit LAWINEN L2 fällt in schwachen Phasen manchmal nichts, vorher waren es über 92 %
            Ist.Wahr(Math.Abs(neu.Menge - vor.Menge) <= Math.Max(12, .10 * vor.Menge), $"{zone}: {neu.Menge:0} statt {vor.Menge:0} cm"); Ist.Gleich(Juli(alt, zone, 4), Juli(JahrTests.Daten["wetter"], zone, 4), "im April wie vorher"); Ist.Gleich(Juli(alt, zone, 10), Juli(JahrTests.Daten["wetter"], zone, 10), "im Oktober auch");
        }
        var e = Neu(); int gut = 0, trocken = 0; for (var t = new DateOnly(1966, 7, 1); t.Month < 9; t = t.AddDays(1)) if (Enumerable.Range(0, 3).All(s => e.PhaseAn(Everest, t, s).Art == Phase.Gut)) { gut++; if (e.Schritt(Everest, 6500, t, 0).SchneeCm == 0) trocken++; } Ist.Wahr(gut > 5 && gut == trocken, "in guten Phasen ist die Nacht bis 8 Uhr trocken");
    }

    /// <summary>WETTER Punkt 2: Im Monsun regnet es aus warmer Luft. Auf 4.435 m an der Annapurna fällt wie gemessen mehr Regen als Schnee (Putkonen 2004: 1.408 mm Schnee, 2.089 mm Regen), über 5.880 m nur Schnee, und außerhalb des Monsuns ändert sich nichts.</summary>
    [Pruefung]
    public static void Im_Himalaya_regnet_es_unten_und_schneit_oben()
    {
        var w = new Wetter(JahrTests.Daten["wetter"], 3); (double Schnee, double Regen) Jahr(string zone, double h) { double s = 0, r = 0; for (int d = 0; d < 365 * 8; d++) foreach (var x in w.Tag(zone, h, Wetter.Weltbeginn.AddDays(d))) { s += x.SchneeCm / 8.0; r += x.RegenMm / 8.0; } return (s, r); }
        var unten = Jahr("ANNAPURNA_HIMAL", 4435); var oben = Jahr("ANNAPURNA_HIMAL", 6070); double anteil = unten.Schnee / (unten.Schnee + unten.Regen); Console.WriteLine($"       Annapurna auf 4.435 m im Jahr {unten.Schnee:0} mm als Schnee und {unten.Regen:0} mm Regen");
        Ist.Wahr(anteil is > .28 and < .52, $"Schneeanteil auf 4.435 m {anteil:P0}, gemessen 40 %"); Ist.Gleich(0.0, oben.Regen, "über 5.880 m plus minus 190 m fällt nur Schnee"); Ist.Wahr(oben.Schnee > 1000, "und davon viel");
        var vorher = System.Text.Json.Nodes.JsonNode.Parse(JahrTests.Daten["wetter"].GetRawText())!; var l = vorher["temperatur"]!["luftwechsel"]!; l["monsun"] = 1; l["tropen"] = 1; var alt = new Wetter(System.Text.Json.JsonSerializer.SerializeToElement(vorher), 3);
        foreach (var (zone, h, von, bis) in new[] { ("ANNAPURNA_HIMAL", 4435.0, 1, 5), (Everest, 8000.0, 1, 5), ("BALTORO_MUZTAGH", 6500.0, 1, 12), ("BERNESE_ALPS", 2500.0, 1, 12) })
            for (var t = new DateOnly(1965, von, 1); t.Year == 1965 && t.Month <= bis; t = t.AddDays(1)) for (int s = 0; s < 3; s++) Ist.Gleich(alt.Schritt(zone, h, t, s), w.Schritt(zone, h, t, s), $"{zone} am {t:dd.MM.} wie vorher");
    }

    /// <summary>
    /// WETTER Punkt 4: Der Wind an K2, Everest und Fitz Roy. Die Messung ist ein Tagesmittel in freier Luft, am Berg kommt davon oben rund 85 % an (werkzeug/wettermessung.py, geeicht an 14 Bergstationen), und im Spiel gilt der Wind von acht Stunden.
    /// Im Spiel liegt er deshalb überall rund ein Zehntel über dem gemessenen Tagesmittel. K2 und Patagonien fallen dabei nicht heraus.
    /// </summary>
    [Pruefung]
    public static void Wind_am_K2_und_in_Patagonien_passt_zu_den_anderen_Gegenden()
    {
        var w = Neu(); double Monat(string zone, double h, int monat) { double s = 0; int n = 0; for (int j = 1963; j < 1983; j++) for (var t = new DateOnly(j, monat, 1); t.Month == monat; t = t.AddDays(1)) foreach (var x in w.Tag(zone, h, t)) { s += x.WindKmh; n++; } return s / n; }
        foreach (var (name, zone, h, monat, frei) in new[] { ("K2", "BALTORO_MUZTAGH", 8611.0, 1, 97.0), ("K2", "BALTORO_MUZTAGH", 8611.0, 7, 54.0), ("Everest", Everest, 8849.0, 1, 151.0), ("Everest", Everest, 8849.0, 5, 58.0) })
        { double ist = Monat(zone, h, monat), soll = frei * .85; Console.WriteLine($"       {name} im Monat {monat}: {ist:0} km/h, am Berg erwartet {soll:0}"); Ist.Wahr(ist / soll is > .75 and < 1.3, $"{name} im Monat {monat}: {ist:0} statt {soll:0} km/h"); }
        var l = new List<(string Zone, double Mal)>(); foreach (var z in JahrTests.Daten["wetter"].GetProperty("zonen").EnumerateObject()) if (Math.Abs(z.Value.GetProperty("breite").GetDouble()) >= 35 && z.Value.TryGetProperty("messung", out var m)) { double ist = 0, soll = 0; for (int i = 1; i <= 12; i += 3) { ist += Monat(z.Name, m.GetProperty("hoehe").GetDouble(), i); soll += m.GetProperty("wind_kmh")[i - 1].GetDouble(); } l.Add((z.Name, ist / soll)); }
        double mitte = l.Select(x => x.Mal).Order().ElementAt(l.Count / 2), pata = l.First(x => x.Zone == "CHALTEN_MASSIF").Mal; Console.WriteLine($"       Wind im Spiel zum gemessenen Tagesmittel: Mitte aller {l.Count} Gegenden {mitte:0.00}, Fitz Roy {pata:0.00}"); Ist.Wahr(mitte is > 1 and < 1.2, $"Mitte {mitte:0.00}"); Ist.Wahr(Math.Abs(pata - mitte) < .15, $"Fitz Roy {pata:0.00}");
    }

    /// <summary>Im Sommer dauert ein Teil des Regens nur zwei bis drei Stunden. Davor und danach ist es trocken, die Menge und die Regentage bleiben (B5).</summary>
    [Pruefung]
    public static void Kurze_Schauer_im_Sommer()
    {
        var w = Neu(); int kurz = 0, lang = 0, winter = 0, gewitter = 0; for (int j = 1963; j < 1983; j++) for (var t = new DateOnly(j, 1, 1); t.Year == j; t = t.AddDays(1)) for (int s = 0; s < 3; s++)
        {
            var x = w.Schritt(Eiger, 2000, t, s); if (x.RegenMm == 0) { Ist.Wahr(!x.Kurz, "Schauer nur, wo es regnet"); continue; } if (x.Gewitter) { gewitter++; Ist.Wahr(x.Kurz, "Gewitterregen ist immer kurz"); } else if (t.Month is >= 6 and <= 8) { if (x.Kurz) kurz++; else lang++; if (x.Kurz) Ist.Wahr(x.Phase != Phase.Sturm, "im Sturm regnet es durch"); } else if (x.Kurz) winter++; if (!x.Kurz) continue;
            Ist.Wahr(x.NassBis - x.NassVon is 2 or 3 && x.NassBis <= 8, $"{x.NassBis - x.NassVon} Stunden"); int nass = Enumerable.Range(0, 8).Count(h => w.Um(Eiger, 2000, t, s * 8 + h + .5).RegenMm > 0); Ist.Gleich(x.NassBis - x.NassVon, nass, "nur so lange regnet es"); Ist.Gleich(x.RegenMm, w.Um(Eiger, 2000, t, s * 8 + x.NassVon).RegenMm, "mit derselben Menge");
            for (int h = 0; h < 8; h++) Ist.Gleich(h >= x.NassVon && h < x.NassBis, Umgebung.Aus(w, Eiger, 2000, t, s * 8 + h + .5).Himmel == Himmel.Regen, "und nur dann wird man nass");
        }
        Console.WriteLine($"       Eiger auf 2.000 m, Juni bis August ohne Gewitter: {kurz} kurze Schauer, {lang} mal acht Stunden, dazu {gewitter} Gewitterregen"); Ist.Wahr(Math.Abs((double)kurz / (kurz + lang) - .48) < .06, "rund die Hälfte"); Ist.Gleich(0, winter, "im Herbst, Winter und Frühling nur bei Gewitter");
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
        Ist.Gleich("YOSEMITE_VALLEY", w.ZoneVon(Probenhilfe.Gelaende(Ort.Yosemite)), "Yosemite");
        Ist.Gleich(Eiger, w.ZoneVon(Probenhilfe.Gelaende(Ort.Eiger)), "Eiger");
    }
}
