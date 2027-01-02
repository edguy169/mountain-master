using System.Diagnostics;
using System.Text.Json;
using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Tests.Welt;

/// <summary>S1.5, Schnee, Lawinenstufe, weich und hart, Spuren.</summary>
public static class SchneeTests
{
    public static Schnee Neu(long saat, string zone = "BERNESE_ALPS", double? wind = null, bool? sued = null, string gegend = Ort.Eiger) =>
        new(Probenhilfe.Gelaende(gegend), new Wetter(JahrTests.Daten["wetter"], saat), zone, JahrTests.Daten["schnee"], wind, sued);

    private static int Nr(int j, int m, int t) => Wetter.TagNr(new DateOnly(j, m, t));
    private const int N = 0, O = 2, S = 4, W = 6;

    /// <summary>Derselbe Schnee, aber wirklich jeden Tag seit dem Beginn der Welt gerechnet, ohne begrenzten Rückblick.</summary>
    private static Schnee JedenTag(long saat, string zone)
    {
        var o = JsonNode.Parse(JahrTests.Daten["schnee"].GetRawText())!;
        o["rueckblick"]!["block_tage"] = 30000;
        return new Schnee(Probenhilfe.Gelaende(Ort.Eiger), new Wetter(JahrTests.Daten["wetter"], saat), zone, JsonSerializer.SerializeToElement(o));
    }

    [Pruefung]
    public static void Spaeter_hinkommen_ergibt_dasselbe_wie_jeden_Tag_rechnen()
    {
        double weit = 0;
        foreach (var (zone, stufe) in new[] { ("BERNESE_ALPS", 11), ("KHUMBU_MAHALANGUR_HIMAL", 27) })
        {
            var da = Neu(3, zone); var immer = JedenTag(3, zone);
            var tage = Enumerable.Range(0, 800).Select(t => (Da: da.Werte(stufe, t, 13.5), Immer: immer.Werte(stufe, t, 13.5))).ToArray();
            foreach (var (a, b) in tage) for (int i = 0; i < a.Length; i++) weit = Math.Max(weit, Math.Abs(a[i] - b[i]));
            foreach (int t in new[] { 799, 0, 411, 59, 60, 30, 721 })       // wer nur an diesem Tag kommt, in beliebiger Reihenfolge
                Ist.Folge(tage[t].Da, Neu(3, zone).Werte(stufe, t, 13.5), $"{zone}, Tag {t}, erst jetzt hingekommen, Bit für Bit gleich");
        }
        Console.WriteLine($"       begrenzter Rückblick gegen jeden Tag seit Weltbeginn: höchstens {weit:0.0000} cm verschieden");
        Ist.Wahr(weit < .01, $"kein Unterschied zu jedem Tag gerechnet, gefunden {weit} cm");
    }

    [Pruefung("gegend")]
    public static void Das_Jahr_2019_rechnet_nicht_laenger_als_1963_und_liest_keine_Datei()
    {
        var g = Probenhilfe.Gelaende(Ort.Eiger);
        Neu(1).Lage(new DateOnly(1970, 1, 1), 12).Cm(0);
        var gezaehlt = new List<long>();
        foreach (int j in new[] { 1963, 2019, 1963, 2019 })
        {
            var s = Neu(5);
            s.Lage(new DateOnly(2020, 12, 1), 12).Cm(0);                        // die Wetterphasen der ganzen Welt entstehen einmal, das ist S1.3
            long vorher = s.Gerechnet;
            int tag = Nr(j, 7, 1) / 30 * 30 + 29;                               // der ungünstigste Tag, vor dem am meisten zu rechnen ist
            var uhr = Stopwatch.StartNew();
            for (int st = 3; st <= 13; st++) s.Werte(st, tag, 12);
            double z = uhr.Elapsed.TotalSeconds;
            gezaehlt.Add(s.Gerechnet - vorher);
            Console.WriteLine($"       {j}: elf Höhenstufen in {z * 1000:0} ms, {gezaehlt[^1]} Schritte");
            Ist.Wahr(z < Grenzen.KlickSekunden, "schneller als ein Klick");
        }
        Ist.Wahr(gezaehlt.Distinct().Count() == 1, "2019 werden genau so viele Schritte gerechnet wie 1963");
        var w = Neu(5); long n = 0;
        GelaendeTests.OhneDateien("Schnee", () => { var l = w.Lage(new DateOnly(1968, 2, 3), 11); for (int f = 0; f < g.N; f += 50) n += (int)l.Stufe(f) + (int)l.Lawinenstufe(f) + (l.Weich(f) ? 1 : 0); });
        long gerechnet = w.Gerechnet;
        w.Lage(new DateOnly(1968, 2, 3), 15).Cm(0);
        Ist.Gleich(gerechnet, w.Gerechnet, "zur nächsten Stunde wird nichts neu gerechnet");
        var u = Stopwatch.StartNew();
        var alle = w.Lage(new DateOnly(1968, 2, 3), 12);
        for (int f = 0; f < g.N; f++) n += (int)alle.Stufe(f) + (int)alle.Lawinenstufe(f) + (alle.Weich(f) ? 1 : 0);
        Console.WriteLine($"       alle {g.N} Felder am Eiger nachgeschlagen: {u.Elapsed.TotalSeconds:0.000} s");
    }

    [Pruefung]
    public static void Klassen_und_Stufen_wie_im_Konzept()
    {
        var s = Neu(1); var g = s.Gelaende;
        Ist.Folge(new[] { 0, 1, 1, 2, 3, 4 }, new[] { 9.9, 10, 29, 30, 70, 110 }.Select(x => (int)s.Stufe(x)).ToArray(), "keiner, knöchel, knie, hüft, brusttief");
        Ist.Folge(new[] { 0, 1, 2, 2, 3 }, new[] { 9.9, 10, 30, 60, 60.1 }.Select(x => (int)s.LawinenstufeBei(x)).ToArray(), "ruhig, mäßig, groß, sehr groß");
        var klassen = Enumerable.Range(0, g.N).Select(s.Klasse).Distinct().Count();
        Console.WriteLine($"       {klassen} Schneeklassen am Eiger statt {g.N} Felder");
        Ist.Wahr(klassen < 15 * 9 * 3 + 1, "wenige Klassen");
        var l = s.Lage(new DateOnly(1966, 1, 20), 12);
        var hang = new Dictionary<uint, double>();
        for (int f = 0; f < g.N; f += 3)
        {
            var k = s.Klasse(f);
            Ist.Wahr(k.Hoehenstufe * 300 <= g.Z[f] && g.Z[f] < k.Hoehenstufe * 300 + 300 && (k.Neigung == Hangneigung.Flach) == g.Steil[f] < 30, "Klasse passt zum Feld");
            Ist.Gleich(l.Cm(k), l.Cm(f), "das Feld schaut nur in seiner Klasse nach");
            if (g.LawinenHang[f] == 0) Ist.Gleich(Lawinenstufe.Ruhig, l.Lawinenstufe(f), "wo kein Lawinenhang ist, geht nichts ab");
            else if (!hang.TryAdd(g.LawinenHang[f], l.Neuschnee(f))) Ist.Gleich(hang[g.LawinenHang[f]], l.Neuschnee(f), "ein Hang ist überall gleich");
        }
    }

    [Pruefung]
    public static void Neuschnee_setzt_sich_und_der_Wind_traegt_ihn_auf_die_andere_Seite()
    {
        // Wind genau aus Westen: 1,6-mal im Osten, 0,6-mal im Westen, quer dazu wie gefallen
        var w = new Wetter(JahrTests.Daten["wetter"], 6); var s = Neu(6, wind: 270); var g = Neu(6, wind: 90);
        int gesetzt = 0, geweht = 0;
        for (int t = 0; t < 3000; t++)
        {
            var tag = w.Tag("BERNESE_ALPS", s.Mitte(11), Wetter.Weltbeginn.AddDays(t));
            double[] a = s.Werte(11, t, 0), b = s.Werte(11, t, 24), c = g.Werte(11, t, 24);
            for (int d = 0; d < 8; d++) Ist.Wahr(Math.Abs(b[3 * d] - c[3 * ((8 - d) % 8)]) < 1e-9, "dreht der Wind um, liegt der Schnee auf der anderen Seite");
            bool sonne = tag[1].Grad > -10 && !tag[1].Nebel && !tag[1].Bewoelkt && tag[1].SchneeCm + tag[1].RegenMm == 0;          // mit Sonne setzt er sich schneller, das prüft SonneTests (LAWINEN L3)
            bool trocken = !sonne && tag.All(x => x.SchneeCm == 0 && x.RegenMm == 0) && tag[1].Grad <= 0 && tag.All(x => x.Grad > -20);
            bool wind = tag.Any(x => x.Wind >= Windstufe.Kraeftig);
            if (trocken && !wind) { gesetzt++; Ist.Wahr(Math.Abs(b[3 * S] - a[3 * S] * Math.Pow(.5, 1 / 1.5)) < 1e-9, "an einem trockenen kalten Tag setzt er sich"); }
            if (trocken && wind && a[3 * W] > 1)
            {
                geweht++;
                Ist.Wahr(Math.Abs(b[3 * W] - a[3 * W] * Math.Pow(.5, 1 / 1.5) / 2) < 1e-9, "an einem Windtag geht von der Windseite die Hälfte weg");
                Ist.Wahr(Math.Abs(b.Where((_, i) => i % 3 == 0).Sum() - a.Where((_, i) => i % 3 == 0).Sum() * Math.Pow(.5, 1 / 1.5)) < 1e-9, "und kommt drüben an, verschwunden ist nichts");
            }
            if (!sonne && tag[0].SchneeCm > 0 && tag[0].Wind >= Windstufe.Kraeftig && tag[0].Grad >= -20)
            {
                double Neu(int d) => s.Werte(11, t, 8)[3 * d + 2] - Ohne(d);
                double Ohne(int d) { var x = Enumerable.Range(0, 9).Select(i => a[3 * i + 2] * Math.Pow(.5, 1 / 4.5)).ToArray(); double weg = x[7] * .5 * (1 + Math.Sqrt(.5)) / 2 + x[6] * .5 + x[5] * .5 * (1 + Math.Sqrt(.5)) / 2 + (x[0] + x[4]) * .25 + (x[1] + x[3]) * .25 * (1 - Math.Sqrt(.5)); return d == O ? x[2] + weg / (1 + Math.Sqrt(2)) : d == W ? x[6] / 2 : x[d] * .75; }
                Ist.Wahr(Math.Abs(Neu(O) - 1.6 * tag[0].SchneeCm) < 1e-9 && Math.Abs(Neu(W) - .6 * tag[0].SchneeCm) < 1e-9 && Math.Abs(Neu(N) - tag[0].SchneeCm) < 1e-9, "Schnee bei Wind: 1,6-mal, 0,6-mal, quer wie gefallen");
            }
        }
        Ist.Wahr(gesetzt > 60 && geweht > 20, $"{gesetzt} ruhige und {geweht} windige Tage geprüft");
    }

    [Pruefung]
    public static void Weich_nach_Uhrzeit_und_hart_nach_zwei_Stunden_Frost()
    {
        var w = new Wetter(JahrTests.Daten["wetter"], 2); var s = Neu(2, sued: false); var u = Neu(2, sued: true);
        int klar = 0, warm = 0;
        for (int t = 1; t < 1500; t++)
        {
            var tag = w.Tag("BERNESE_ALPS", s.Mitte(9), Wetter.Weltbeginn.AddDays(t));
            bool Weich(int d, double h) => s.Weich(9, d, t, h);
            // Nur klare Frostnächte. Nach einer bewölkten friert es schlecht (FIX-15 B, Fund 8)
            if (tag[0].Grad < 0 && tag[1].Grad > 0 && !(tag[0].Bewoelkt || tag[0].Nebel || tag[0].SchneeCm > 0 || tag[0].RegenMm > 0))
            {
                klar++;
                Ist.Wahr(!Weich(O, 8.9) && Weich(O, 9) && !Weich(S, 11.9) && Weich(S, 12) && !Weich(W, 14.9) && Weich(W, 15) && !Weich(N, 15.9), "Ost ab 9, Süd ab 12, West ab 15 Uhr, Nord am längsten hart");
                Ist.Wahr(u.Weich(9, N, t, 12) && !u.Weich(9, S, t, 15.9) && u.Weich(9, O, t, 9), "auf der Südhalbkugel die Nordhänge statt der Südhänge");
                if (tag[2].Grad < 0) Ist.Wahr(Weich(S, 17.9) && !Weich(S, 18), "nach zwei Stunden Frost wieder hart");
            }
            if (tag[1].Grad < 0) Ist.Wahr(Enumerable.Range(0, 9).All(d => !Weich(d, 15.9)), "bei Frost am Tag wird nichts weich");
            if (tag[0].Grad > 0 && w.Schritt("BERNESE_ALPS", s.Mitte(9), Wetter.Weltbeginn.AddDays(t - 1), 1).Grad > 0 && w.Schritt("BERNESE_ALPS", s.Mitte(9), Wetter.Weltbeginn.AddDays(t - 1), 2).Grad > 0)
            { warm++; Ist.Wahr(Weich(S, 7), "hat es nachts nicht gefroren, ist er schon morgens weich"); }
        }
        Ist.Wahr(klar > 50 && warm > 50, $"{klar} klare Nächte und {warm} warme geprüft");
    }

    [Pruefung]
    public static void Spuren_verwehen_und_schneien_zu_wie_in_der_Tabelle()
    {
        var daten = JahrTests.Daten["schnee"].GetProperty("spur").GetProperty("wind_cm_am_tag").EnumerateArray().Select(x => x.GetDouble()).ToArray();
        Ist.Folge(new double[] { 0, 1, 5, 15, 15 }, daten, "windstill nichts, leicht 1, kräftig 5, Sturm 15 cm am Tag");
        var g = Probenhilfe.Gelaende(Ort.Eiger); var wetter = new Wetter(JahrTests.Daten["wetter"], 8); var s = Neu(8); var spuren = new Spuren(s);
        int feld = Enumerable.Range(0, g.N).First(f => s.Klasse(f) == new Schneeklasse(10, S, Hangneigung.Mittel));
        int gefunden = 0, dauer = 0; double laenge = 0;
        for (int t = 0; t < 2000; t += 7)
        {
            var tag = Wetter.Weltbeginn.AddDays(t);
            spuren.Tritt(feld, tag, 10);
            Ist.Wahr(spuren.Stand(feld, tag, 10) == Spurstand.Gut && spuren.NeuerSchnee(feld, tag, 10) == 0, "frisch getreten");
            Ist.Wahr(spuren.NeuerSchnee(feld, tag.AddDays(-1), 10) is null, "vorher war da keine");
            double vorher = 0; int d = 0;
            while (spuren.NeuerSchnee(feld, tag.AddDays(++d), 10) is double n)
            {
                Ist.Wahr(n >= vorher && spuren.Stand(feld, tag.AddDays(d), 10) == (n < 10 ? Spurstand.Gut : Spurstand.ZuAhnen), "bis 10 cm gut zu sehen, bis 30 zu ahnen");
                vorher = n;
            }
            Ist.Wahr(d <= 42, "nach sechs Wochen ist jede weg");
            dauer = Math.Max(dauer, d); laenge += d; gefunden++;
            var drei = wetter.Tag("BERNESE_ALPS", s.Mitte(10), tag);
            if (drei[1].SchneeCm == 0 && drei[1].Wind == Windstufe.Sturm) Ist.Wahr(Math.Abs(spuren.NeuerSchnee(feld, tag, 16)!.Value - 15 / 24.0 * 6) < 1e-9, "Sturm ohne Schneefall");
        }
        Console.WriteLine($"       auf 3150 m hält eine Spur im Mittel {laenge / gefunden:0} Tage, höchstens {dauer}");
        Ist.Wahr(spuren.Anzahl == 1, "Nachfragen löscht nichts");
        spuren.RaeumeAuf(Wetter.Weltbeginn.AddDays(2200), 0);
        Ist.Gleich(0, spuren.Anzahl, "beim Aufräumen wird gelöscht, was weg ist");
        spuren.Tritt(new[] { feld, feld + 1 }, new DateOnly(1970, 1, 1), 5); spuren.Loesche(new[] { feld });
        Ist.Wahr(spuren.Anzahl == 1 && spuren.Stand(feld, new DateOnly(1970, 1, 1), 5) == Spurstand.Keine, "eine Lawine nimmt sie mit");
    }

    [Pruefung]
    public static void Ein_abgegangener_Hang_ist_leer_bis_neuer_Schnee_kommt()
    {
        var g = Probenhilfe.Gelaende(Ort.Eiger); var s = Neu(4); var frei = Neu(4);
        int feld = Enumerable.Range(0, g.N).First(f => g.LawinenHang[f] != 0 && s.Klasse(f) is { Hoehenstufe: 11, Richtung: O or 3 });
        var start = Enumerable.Range(0, 2000).Select(t => Wetter.Weltbeginn.AddDays(t)).First(t => frei.Lage(t, 12).Lawinenstufe(feld) >= Lawinenstufe.Gross);
        s.Abgegangen(g.LawinenHang[feld], start, 12);
        Ist.Gleich(frei.Lage(start, 11).Neuschnee(feld), s.Lage(start, 11).Neuschnee(feld), "vorher ist alles wie immer");
        var l = s.Lage(start, 12);
        Ist.Wahr(l.Neuschnee(feld) == 0 && l.Cm(feld) == 0 && l.Lawinenstufe(feld) == Lawinenstufe.Ruhig, "leer und ruhig");
        for (int h = 0; h < 40 * 24; h += 5)
        {
            var t = start.AddDays((12 + h) / 24); double st = (12 + h) % 24;
            Ist.Wahr(s.Lage(t, st).Neuschnee(feld) <= frei.Lage(t, st).Neuschnee(feld) + 1e-9, "nie mehr als an einem Hang, der nicht abging");
        }
        Ist.Wahr(Math.Abs(s.Lage(start.AddDays(44), 12).Neuschnee(feld) - frei.Lage(start.AddDays(44), 12).Neuschnee(feld)) < .01, "nach sechs Wochen kein Unterschied mehr");
        Ist.Wirft<ArgumentException>(() => s.Abgegangen(uint.MaxValue, start, 12), "einen Hang, den es nicht gibt");
    }

    [Pruefung]
    public static void Fels_wird_nach_Frost_und_Tauen_bis_zum_Herbst_bruechiger()
    {
        var g = Probenhilfe.Gelaende(Ort.Eiger); var s = Neu(4);
        int feld = Enumerable.Range(0, g.N).First(f => s.Klasse(f).Hoehenstufe == 10);
        Ist.Wahr(!s.FelsBruechiger(feld, new DateOnly(1965, 2, 28)) && s.FelsBruechiger(feld, new DateOnly(1965, 8, 31)) && !s.FelsBruechiger(feld, new DateOnly(1965, 9, 1)), "im Winter nicht, im August ja, im Herbst nicht mehr");
        bool war = false;
        for (var t = new DateOnly(1965, 3, 1); t < new DateOnly(1965, 9, 1); t = t.AddDays(1)) { bool b = s.FelsBruechiger(feld, t); Ist.Wahr(b || !war, "es geht vor dem Herbst nicht zurück"); war = b; }
        Ist.Gleich(s.FelsBruechiger(feld, new DateOnly(1965, 4, 1)), Neu(4).FelsBruechiger(feld, new DateOnly(1965, 4, 1)), "die Reihenfolge der Fragen ist egal");
    }

    [Pruefung]
    public static void Spuren_und_abgegangene_Haenge_stehen_im_Spielstand()
    {
        var g = Probenhilfe.Gelaende(Ort.Eiger);
        var w = new WeltAmBerg(JahrTests.Daten, g, 1966, 12);
        var tag = new DateOnly(1966, 1, 9);
        var weg = g.Routen.First(r => r.Id == "ROUTE_EIGER_WEST_FLANK").Felder;
        for (int i = 0; i < weg.Length; i++) w.Spuren.Tritt(weg[i], tag, 6 + i * .02);
        uint hang = g.LawinenHang.First(h => h != 0);
        w.Schnee.Abgegangen(hang, tag, 8);
        var o = w.Speichern(); string text = o.ToJsonString();
        var v = WeltAmBerg.Laden(JsonNode.Parse(text)!.AsObject(), JahrTests.Daten, g);
        Ist.Gleich(text, v.Speichern().ToJsonString(), "nochmal gespeichert dasselbe");
        foreach (int f in weg) Ist.Gleich(w.Spuren.NeuerSchnee(f, tag.AddDays(2), 9), v.Spuren.NeuerSchnee(f, tag.AddDays(2), 9), "die Spur ist nach dem Laden gleich frisch");
        int im = Array.IndexOf(g.LawinenHang, hang);
        for (int d = 0; d < 20; d++) Ist.Gleich(w.Schnee.Lage(tag.AddDays(d), 9).Cm(im), v.Schnee.Lage(tag.AddDays(d), 9).Cm(im), "der Hang ist nach dem Laden gleich voll");
        o.Remove("spuren"); o.Remove("abgegangen");
        Ist.Gleich(0, WeltAmBerg.Laden(JsonNode.Parse(o.ToJsonString())!.AsObject(), JahrTests.Daten, g).Spuren.Anzahl, "ältere Spielstände ohne Spuren gehen auch");
        w.Spuren.Tritt(Enumerable.Range(0, 20000), tag, 10);
        Console.WriteLine($"       {weg.Length} Felder Spur {v.Spuren.Speichern().Length} Zeichen, 20.000 Felder {w.Spuren.Speichern().Length / 1024.0:0.0} KB");
        Ist.Wahr(!w.Speichern().ContainsKey("schnee"), "der Schnee selbst wird nie gespeichert");
    }

    [Pruefung]
    public static void Eiger_im_Januar_Mai_und_August()
    {
        // Alle Stürme aus 57 Jahren und drei Welten: gleich danach und eine Woche später
        Console.WriteLine("       lockerer Schnee in cm im Mittel, dahinter Lawinenstufen in Prozent (ruhig, mäßig, groß, sehr groß)");
        var mittel = new Dictionary<(int, int, string, int), double>();
        foreach (int stufe in new[] { 7, 10, 12 })
            foreach (int monat in new[] { 1, 5, 8 })
            {
                var danach = new List<double[]>(); var woche = new List<double[]>(); var sonst = new List<double[]>();
                foreach (long saat in new long[] { 1, 2, 3 })
                {
                    var wetter = new Wetter(JahrTests.Daten["wetter"], saat); var s = Neu(saat);
                    for (int j = 1963; j < 2020; j++)
                        for (int t = 1; t <= 28; t++)
                        {
                            var tag = new DateOnly(j, monat, t);
                            sonst.Add(s.Werte(stufe, Wetter.TagNr(tag), 12));
                            if (wetter.PhaseAn("BERNESE_ALPS", tag, 2).Art != Phase.Sturm || wetter.PhaseAn("BERNESE_ALPS", tag.AddDays(1), 0).Art == Phase.Sturm) continue;
                            danach.Add(s.Werte(stufe, Wetter.TagNr(tag) + 1, 0)); woche.Add(s.Werte(stufe, Wetter.TagNr(tag) + 8, 0));
                        }
                }
                var sch = Neu(1);
                foreach (var (was, l) in new[] { ("nach dem Sturm", danach), ("Woche später", woche), ("alle Tage", sonst) })
                {
                    string Seite(string n, int d)
                    {
                        var st = new int[4]; foreach (var x in l) st[(int)sch.LawinenstufeBei(x[3 * d + 2])]++;
                        mittel[(stufe, monat, was, d)] = l.Average(x => x[3 * d]);
                        return $"{n} {l.Average(x => x[3 * d]),4:0.0} (bis {l.Max(x => x[3 * d]),3:0}) {string.Join("/", st.Select(x => Math.Round(100.0 * x / l.Count))),-11}";
                    }
                    Console.WriteLine($"       {sch.Mitte(stufe),4} m, {monat}. Monat, {was,-14} {l.Count,4} mal: {Seite("Nord", N)} {Seite("Ost", O)} {Seite("Süd", S)} {Seite("West", W)}");
                }
                if (stufe > 7) Ist.Wahr(mittel[(stufe, monat, "nach dem Sturm", O)] > 1.5 * mittel[(stufe, monat, "Woche später", O)], "eine Woche später liegt deutlich weniger lockerer Schnee");
                Ist.Wahr(mittel[(stufe, monat, "nach dem Sturm", O)] >= mittel[(stufe, monat, "nach dem Sturm", W)], "auf der windabgewandten Seite liegt mehr");
            }
        Ist.Wahr(mittel[(7, 8, "alle Tage", N)] < .5 && mittel[(7, 1, "alle Tage", N)] > mittel[(7, 8, "alle Tage", N)], "auf 2250 m liegt im August nichts, im Januar etwas");
    }
}
