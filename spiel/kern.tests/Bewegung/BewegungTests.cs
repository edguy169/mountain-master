using MountainMaster.Kern;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Welt;
using static MountainMaster.Tests.Bewegung.BewegungHilfe;

namespace MountainMaster.Tests.Bewegung;

/// <summary>S3.1, Gehen und Klettern. Jede Tabelle des Konzepts (P44, P58, P66, P71, P96, P97, Klettern mit Haken), dazu feste Lagen am echten Berg.</summary>
public static class BewegungTests
{
    // ---- Tabellen des Konzepts ---------------------------------------------------------------------------------------------------------------

    [Pruefung]
    public static void Gehzeiten_wie_im_Konzept()
    {
        var r = Regeln;
        // Wert, eben km/h, bergauf m/h, schnell eben, schnell bergauf
        foreach (var (w, e, h, se, sh) in new[] { (3, 4.0, 300.0, 4.0, 300.0), (5, 4.5, 400, 5, 435), (7, 5, 500, 7, 670), (10, 5.75, 650, 13, 1440) })
        {
            double km = 1 / r.GehStunden(w, 1000, 0), hm = 1000 / r.GehStunden(w, 0, 1000);
            Nahe(e, km, .01, $"Wert {w} in der Ebene"); Nahe(h, hm, .1, $"Wert {w} bergauf");
            Nahe(se, km / r.GangartZeit(Gangart.Schnell, w), .4, $"Wert {w} schnell in der Ebene"); Nahe(sh, hm / r.GangartZeit(Gangart.Schnell, w), 10, $"Wert {w} schnell bergauf");
        }
        Nahe(1.67, r.GehStunden(5, 0, 400) / r.GehStunden(5, 0, -400), 1e-9, "bergab das 1,67-fache");
        Nahe(4.6, r.GehStunden(3, 5000, 1200), .05, "Hütte, mit 3 gut 4,5 Stunden"); Nahe(3.55, r.GehStunden(5, 5000, 1200), .05, "mit 5 gut 3,5"); Nahe(2.28, r.GehStunden(10, 5000, 1200), .05, "mit 10 gut 2");
        Nahe(1, r.GehStunden(10, 5000, 1200) * r.GangartZeit(Gangart.Schnell, 10), .05, "wer mit 10 rennt, ist in einer Stunde oben");
        Nahe(500, 650 / r.HoeheMal(5000, false, false), .01, "10 auf 5.000 m bergauf"); Nahe(1.3, r.HoeheMal(6000, false, true), 1e-9, "auf 6.000 m dauert Klettern 1,3-mal so lang"); Nahe(3.7, r.HoeheMal(8850, true, false), 1e-9, "Gipfel des Everest mit Flasche");
        Nahe(1.3, r.BodenMal(2, Untergrund.Fest, Schneestufe.Keiner, false), 1e-9, "Wert 2"); Nahe(1.5, r.BodenMal(0, Untergrund.Blankeis, Schneestufe.Keiner, false), 1e-9, "Blankeis");
        Ist.Folge(new[] { 1, 1.15, 2, 3.5, 6 }, Enum.GetValues<Schneestufe>().Select(s => r.SchneeMal(s, false)).ToArray(), "beim Spuren"); Ist.Folge(new[] { 1, 1, 1.3, 1.5, 1.8 }, Enum.GetValues<Schneestufe>().Select(s => r.SchneeMal(s, true)).ToArray(), "in der Spur");
    }

    [Pruefung]
    public static void Kletterzeiten_und_Lasten_wie_im_Konzept()
    {
        var r = Regeln;
        Ist.Folge(new double[] { 42, 55, 65, 80, 95, 180, 360 }, Enumerable.Range(3, 7).Select(w => r.KletterMinuten(Seilart.Gesichert, w)).ToArray(), "gesichert");
        Ist.Folge(new double[] { 17, 22, 26, 32, 38, 72, 144 }, Enumerable.Range(3, 7).Select(w => r.KletterMinuten(Seilart.OhneSeil, w)).ToArray(), "ohne Seil");
        foreach (var (s, m) in new[] { (9.0, .7), (7, .7), (5, .8), (3, .9), (2, .95), (1, 1), (0, 1.1), (-1, 1.3), (-2, 1.45), (-3, 1.8), (-4, 2.2) }) Nahe(m, r.SummeZeit(s), 1e-9, $"Zeit bei {s}");
        foreach (var (j, m) in new[] { (1963, 1.3), (1969, 1.3), (1970, 1.15), (1980, 1.05), (1990, 1), (2020, 1) }) Nahe(m, r.JahrMal(j), 1e-9, $"Klettertempo {j}");
        foreach (var (k, tal, s5, s65, s75, s8) in new[] { (3, 22.0, 18.0, 15.0, 13.0, 10.0), (5, 32, 25, 22, 18, 14), (8, 45, 36, 31, 25, 19), (10, 54, 43, 37, 30, 23) })
        {
            Nahe(tal, r.KannTragen(k, 1000, Bewegungsregeln.Lastgelaende.Weg), .55, $"Kraft {k} im Tal");
            foreach (var (h, kg) in new[] { (5000.0, s5), (6500, s65), (7500, s75), (8200, s8) }) Nahe(kg, r.KannTragen(k, h, Bewegungsregeln.Lastgelaende.Schnee), .6, $"Kraft {k} auf {h} m");
        }
        foreach (var (a, m) in new[] { (.25, 1.05), (.5, 1.17), (.75, 1.36), (1, 1.65), (4 / 3.0, 2.2) }) Nahe(m, r.LastZeit(a), 1e-9, "Last und Zeit");
        Ist.Wahr(double.IsInfinity(r.LastZeit(1.4)), "mehr als ein Drittel zu viel geht nicht");
    }

    [Pruefung]
    public static void Chance_an_einer_Stelle_wie_im_Konzept()
    {
        var r = Regeln;
        foreach (var (s, p, q) in new[] { (3.0, 1.0, 0.0), (2, .995, .00015), (1, .97, .0005), (0, .85, .002), (-1, .5, .012), (-2, .15, .04), (-3, .03, .08), (-4, .005, .12) }) { Nahe(p, r.Klappt(s), 1e-9, $"klappt bei {s}"); Nahe(q, r.Sturz(s), 1e-9, $"Sturz bei {s}"); }
        Nahe(.97, 1 - Math.Pow(1 - r.Klappt(-1), 5), .005, "mit fünf Versuchen bei -1"); Nahe(.56, 1 - Math.Pow(1 - r.Klappt(-2), 5), .005, "bei -2"); Nahe(.14, 1 - Math.Pow(1 - r.Klappt(-3), 5), .005, "bei -3");
        // Eine Stelle im 8er mit Fels 7, eingeübt
        foreach (var (e, p) in new[] { (.25, .61), (.5, .70), (.75, .79), (1, .85), (1.5, .93), (2, .97), (2.5, .99) }) Nahe(p, r.Klappt(-1 + e), .006, $"eingeübt {e}");
        foreach (var (k, w, p) in new[] { (8, 9, .03), (9, 9, .15), (10, 9, .5), (8, 10, .001), (9, 10, .005), (10, 10, .03) }) Nahe(p, r.Klappt(k - r.Schwere(w)), 1e-9, $"Können {k} an einer {w}");
        Nahe(1 - .5 * 1.25, r.Klappt(-1, Gangart.Schnell), 1e-9, "schnell passieren Fehler 1,25-mal so oft"); Nahe(1 - .5 * .7, r.Klappt(-1, Gangart.Vorsichtig), 1e-9, "vorsichtig 0,7-mal");
        foreach (var (n, a) in new[] { (10.0, 0.0), (8, .5), (6, 1), (4, 2) }) { Nahe(a, r.NervenAbzug(n, 0), 1e-9, $"Nerven {n} an der Grenze"); Nahe(a * 2 / 3, r.NervenAbzug(n, 1), 1e-9, "ein Punkt besser"); Nahe(0, r.NervenAbzug(n, 3), 1e-9, "drei besser"); }
        // Ein Griff bricht an 800 m Wand: 1 von ... vorsichtig, normal, schnell
        foreach (var (f, v, n, s) in new[] { (0, 31000.0, 6000.0, 2500.0), (1, 6000, 1250, 500), (2, 1250, 250, 100), (3, 300, 60, 25) })
            foreach (var (g, eins) in new[] { (Gangart.Vorsichtig, v), (Gangart.Normal, n), (Gangart.Schnell, s) }) { double p = r.GriffBricht(f, 800) * (1 - r.GriffHaelt(g)); Ist.Wahr(Math.Abs(1 / p / eins - 1) < .12, $"Festigkeit {f}, {g}: 1 von {1 / p:0} statt {eins}"); }
    }

    [Pruefung]
    public static void Ohne_Seil_an_acht_gleichen_Stellen_wie_im_Konzept()
    {
        // Fels gegenüber der Wand, dann je Grad die Toten in Prozent mit Nerven 8 und 5. Gleich schwer rechnet das Konzept mit Müdigkeit, das prüft der Körper
        var r = Regeln;
        foreach (var (d, soll) in new[] { (1, new[] { (2.0, 5.0), (3, 8), (9, 25), (23, 56) }), (2, new[] { (.3, .4), (.4, .7), (1.2, 2), (3, 6) }) })
            for (int g = 4; g <= 7; g++)
                foreach (var (n, s) in new[] { (8, soll[g - 4].Item1), (5, soll[g - 4].Item2) })
                {
                    double x = d - r.NervenAbzug(n, d), p = r.Klappt(x), q = r.Sturz(x), ab = q + (1 - p - q) * r.AbsturzOhneSeil(g), tot = 100 * (1 - Math.Pow(p / (p + ab), 8));
                    Ist.Wahr(Math.Abs(tot - s) < Math.Max(d == 1 ? .55 : .35, s * .2), $"{d} besser, Grad {g}, Nerven {n}: {tot:0.0} % statt {s} %");
                }
        for (int g = 3; g <= 10; g++) Ist.Gleich(0.0, r.Sturz(3) + 1 - r.Klappt(3), "wer drei Punkte besser ist, macht keinen eigenen Fehler");
    }

    // ---- Feste Lagen am echten Berg -----------------------------------------------------------------------------------------------------------

    private static bool Neutral(Wetterlage w) => !w.SchlechteSicht && !w.Gewitter && w.Nass == 0 && !w.Vereist && w.Grad is > 0 and < 15;

    [Pruefung("gegend")]
    public static void Fels_und_Eis_im_selben_Feld()
    {
        var u = Unterwegs(Ort.Eiger, 2000); var s = u.Rechnung; var g = s.G;
        int f = Feld(g, i => g.Fels[i] >= 3 && g.Eis[i] == 4 && g.Fest[i] < 2);
        var (tag, uhr) = Zeit(s.V, f, w => w is { SchlechteSicht: false, Gewitter: false, Nass: 0, Vereist: false, Grad: > -10 and < 0 }, 2000, 9, 12);
        double Summe(int fels, int eis) => s.Summe(Mensch(5, u.Welt.Jahr, (Faehigkeit.Fels, fels), (Faehigkeit.Eis, eis)), f, tag, uhr).Summe;
        double schnee = s.V.Schnee(tag, uhr).Stufe(f) > Schneestufe.Keiner ? -.5 : 0;
        int wf = g.Fels[f], we = g.Eis[f]; double sf = .9 * (wf + 2) + .5 - wf, se = .85 * (we - 2) + .75 - we + schnee;
        Nahe(2.0 / 3 * Math.Min(sf, se) + Math.Max(sf, se) / 3, Summe(wf + 2, we - 2), 1e-9, "die schwächere Seite zählt zwei Drittel");
        Nahe(.6, Regeln.Klappt(2 / 3.0 * -2 + 2 / 3.0), .05, "Fels 8 und Eis 4 an 6 und 6 klappt rund 60 %"); Nahe(.98, Regeln.Klappt(2 / 3.0 + 2 / 3.0), .01, "Fels 8 und Eis 4 an 6 und 3 klappt 98 %");
        // Zeit: 70 % Fels 5 und 30 % Eis 6 sind gesichert rund 1 Stunde 10
        Nahe(70, .7 * Regeln.KletterMinuten(Seilart.Gesichert, 5) + .3 * Regeln.KletterMinuten(Seilart.Gesichert, 6), 1, "der Anteil zählt bei der Zeit");
    }

    [Pruefung("gegend")]
    public static void Wetter_Licht_Last_und_Ausruestung_aendern_die_Summe()
    {
        var u = Unterwegs(Ort.Eiger, 1966); var s = u.Rechnung; var g = s.G; var v = s.V;
        // fester Fels, an dem im Halbjahr jedes gesuchte Wetter vorkommt (welches Feld das ist, hängt von der Karte ab)
        bool Kommt(int f, Func<Wetterlage, bool> so) { try { Zeit(v, f, so, 1966, 6, 12); return true; } catch (PruefungFehlt) { return false; } }
        int fels = Feld(g, i => g.Fels[i] == 5 && g.Eis[i] == 0 && g.Fest[i] == 0 && g.Z[i] > 2000 && Kommt(i, w => w is { Schlimm: false, AmMann: <= Windstufe.Leicht, Dunkel: false, Nass: 1, Vereist: false, Grad: > -20 })
            && Kommt(i, w => w is { Schlimm: false, AmMann: <= Windstufe.Leicht, Dunkel: false, Vereist: true, Grad: > -20 }) && Kommt(i, w => w is { AmMann: Windstufe.Sturm, Dunkel: false, Nass: 0, Vereist: false, Grad: > -20 })), eis = Feld(g, i => g.Eis[i] >= 5 && g.Fels[i] == 0 && g.Z[i] > 3000 || g.Eis[i] == 5 && g.Z[i] > 3000), firn = Feld(g, i => s.IstFirn(i) && g.Eis[i] == 3 && g.Steil[i] >= 40 && g.Fels[i] == 0);
        var wer = Mensch(6, u.Welt.Jahr);
        double S(int f, Func<Wetterlage, bool> so, Geher? w = null, double last = 0, double[]? uhren = null) { var (t, h) = Zeit(v, f, so, 1966, 6, 12, uhren); return s.Summe(w ?? wer, f, t, h, lastAnteil: last).Summe; }
        double n = S(fels, Neutral);
        Nahe(1, n, 1e-9, "6 gegen 5, neutral");
        Nahe(n - .5, S(fels, Neutral, last: .8), 1e-9, "schwerer Rucksack");
        Nahe(n - 1.5, S(fels, w => w is { AmMann: Windstufe.Sturm, Dunkel: false, Nass: 0, Vereist: false, Grad: > -20 }), 1e-9, "Sturm");
        var fremd = Mensch(6, u.Welt.Jahr); fremd.KenntWeg = false;
        bool Nacht(Wetterlage w) => w is { Dunkel: true, Schlimm: false, AmMann: <= Windstufe.Leicht, Nass: 0, Vereist: false, Grad: > -20 };
        Nahe(n - .5, S(fels, Nacht), 1e-9, "dunkel auf bekannter Route"); Nahe(n - 1, S(fels, Nacht, fremd), 1e-9, "dunkel und unbekannt");
        Nahe(n - 1.4, S(fels, w => w is { Schlimm: false, AmMann: <= Windstufe.Leicht, Dunkel: false, Nass: 1, Vereist: false, Grad: > -20 }), 1e-9, "nass");
        Nahe(2.0 / 3 * 0 + 1.0 / 3, S(fels, w => w is { Schlimm: false, AmMann: <= Windstufe.Leicht, Dunkel: false, Vereist: true, Grad: > -20 }), 1e-9, "vereist wird es zu Fels mit Eis: im Fels einen Punkt weniger, und das Eiskönnen zählt mit");
        var ohne = Mensch(6, u.Welt.Jahr); ohne.Ausstattung[Teil.Steigeisen] = null;
        bool Kalt(Wetterlage w) => w is { SchlechteSicht: false, Schlimm: false, AmMann: <= Windstufe.Leicht, Vereist: false, Nass: 0, Grad: > -20 and < 0 };
        Nahe(4.5, S(firn, Kalt) - S(firn, Kalt, ohne), 1e-9, "ohne Steigeisen ab 35 Grad 4 Punkte weniger, und der gute Tritt im harten Firn fällt auch weg");
        // Gerade Eisgeräte von 1963 gegen gebogene ab 1970
        var neu = Mensch(6, u.Welt.Jahr); neu.Ausstattung[Teil.Eisgeraete] = new Geraet(u.Welt.Ausruestung.Modell("eis_1970"));
        var (t1, h1) = Zeit(v, eis, Kalt, 1966, 6, 12); var alt1 = s.Summe(wer, eis, t1, h1); var neu1 = s.Summe(neu, eis, t1, h1);
        Nahe(1, neu1.Eis - alt1.Eis, 1e-9, "gerade Eisgeräte kosten an Eiswert 5 einen Punkt");
        double Std(Geher w, Punktstand x) => s.KletterStunden(w, An(g, eis), x with { Summe = 1 }, Seilart.Gesichert, t1, h1);
        Ist.Wahr(Std(wer, alt1) > Std(neu, neu1) * 1.5, "und dauern dreimal so lang im Eis");
        // Eingeübt: bis Grad 6 höchstens ein halber Punkt
        var geuebt = Mensch(6, u.Welt.Jahr); geuebt.Eingeuebt = 2.5; Nahe(n + .5, S(fels, Neutral, geuebt), 1e-9, "Üben bringt bis Grad 6 höchstens 0,5");
    }

    [Pruefung("gegend")]
    public static void Tiefer_Schnee_und_Spur_am_Gletscher()
    {
        var u = Unterwegs(Ort.Eiger, 1968, 4); var s = u.Rechnung; var g = s.G; var v = s.V; var leute = new[] { Mensch(5, u.Welt.Jahr), Mensch(5, u.Welt.Jahr) };
        int f = Feld(g, i => s.IstFirn(i) && Math.Max(g.Fels[i], g.Eis[i]) < 3 && g.Steil[i] is > 10 and < 25 && g.Z[i] > 3300 && g.Spalten[i] == 0 && g.Serac[i] == 0);
        var st = An(g, f, 200, 50); (DateOnly T, double H)? tief = null;
        for (var t = new DateOnly(1968, 1, 1); tief is null; t = t.AddDays(1)) if (v.Schnee(t, 10).Stufe(f) == Schneestufe.Knietief && v.Um(f, t, 10).AmMann <= Windstufe.Leicht && v.Um(f, t, 12).AmMann <= Windstufe.Leicht) tief = (t, 10);
        var (tag, uhr) = tief!.Value;
        double ohne = Regeln.GehStunden(5, 200, 50) * Regeln.BodenMal(s.Schwerster(f), Untergrund.Fest, Schneestufe.Keiner, false) * Regeln.HoeheMal(g.Z[f], false, false);
        Nahe(2, s.GehStunden(leute[0], st, tag, uhr) / ohne, 1e-9, "knietief dauert das Spuren doppelt so lang");
        var e = u.Versuche(leute, st, new Vorgehen(), tag, uhr, new Zufall(1), vorderster: 1);
        Ist.Gleich(Ausgang.Geschafft, e.Ausgang, "Gehen klappt immer");
        Ist.Wahr(e.Stuecke.All(x => x is { Art: Stueckart.Spuren, Schnee: Schneestufe.Knietief, FertigeSpur: false }), "beide spuren knietief");
        Ist.Folge(new[] { 2, 1 }, e.Stuecke.Select(x => x.PlatzInReihe).ToArray(), "der Zweite geht vorn");
        var e2 = u.Versuche(leute, st, new Vorgehen(), tag, uhr + e.Stunden, new Zufall(1));
        Ist.Wahr(e2.Stuecke[0] is { Art: Stueckart.Gehen, FertigeSpur: true, Schnee: Schneestufe.Knietief }, "danach liegt eine fertige Spur"); Nahe(1.3 / 2, e2.Stunden / e.Stunden, .02, "darin geht es 1,3-mal so lang wie ohne Schnee");
    }

    /// <summary>Nach einem kurzen Schauer trocknet der Fels schon wieder, bevor die acht Stunden um sind, und zwei Schauer hintereinander sind kein Dauerregen (B5).</summary>
    [Pruefung("gegend")]
    public static void Nach_einem_Schauer_trocknet_es_gleich_wieder()
    {
        var u = Unterwegs(Ort.Eiger, 1966); var v = u.Rechnung.V; var g = u.Rechnung.G; int f = Feld(g, i => g.Z[i] is > 1900 and < 2100), st = u.Welt.Schnee.Hoehenstufe(g.Z[f]), n = 0;
        for (var t = new DateOnly(1966, 6, 1); t < new DateOnly(1984, 9, 1); t = t.AddDays(1)) for (int s = 0; s < 3; s++)
        {
            int nr = Wetter.TagNr(t) * 3 + s; var w = v.Schritt(st, nr); if (!w.Kurz || w.RegenMm == 0 || w.NassVon == 0 || w.NassBis > 6 || Enumerable.Range(1, 21).Any(i => v.Schritt(st, nr - i).RegenMm > 0) || v.Schritt(st, nr + 1).RegenMm > 0) continue; n++; Wetterlage Um(double h) => v.Um(f, t, s * 8 + h);
            Ist.Gleich(0.0, Um(w.NassVon - .5).Nass, "davor trocken"); Ist.Wahr(Um(w.NassVon + .5) is { Nass: 1, Niederschlag: true }, "im Schauer ganz nass"); Ist.Wahr(!Um(w.NassBis + .5).Niederschlag, "danach regnet es nicht mehr"); double a = Um(w.NassBis + .5).Nass, b = Um(w.NassBis + 1.5).Nass, c = Um(8.5).Nass; Ist.Wahr(a < 1 && b < a && c <= b, $"und trocknet: {a:0.00}, {b:0.00}, {c:0.00}");
        }
        Console.WriteLine($"       {n} einzelne Schauer nachgesehen"); Ist.Wahr(n > 5, "kommt vor");
    }

    /// <summary>Die Schneegrenze für harten Firn folgt derselben Temperatur wie das Wetter, auch wo die Werte am Boden gemessen sind (FIX-7). Ohne gemessene Werte kommt dasselbe heraus wie vorher.</summary>
    [Pruefung]
    public static void Schneegrenze_nach_der_Temperatur_im_Wetter()
    {
        var w = new Wetter(MountainMaster.Tests.Welt.JahrTests.Daten["wetter"], 1);
        foreach (var (zone, karte) in new[] { ("BERNESE_ALPS", 2900.0), ("YOSEMITE_VALLEY", 0), ("KHUMBU_MAHALANGUR_HIMAL", 5700), ("ALASKA_RANGE", 2100), ("CHALTEN_MASSIF", 1200), ("ELLSWORTH_MOUNTAINS", 0) })
        {
            var r = Verhaeltnisse.Schneegrenzen(karte, (h, m) => w.Monatsmittel(zone, h, m)); double soll = karte > 0 ? Enumerable.Range(1, 12).Max(m => w.Monatsmittel(zone, karte, m)) : 0; Console.WriteLine($"       {zone}: " + string.Join(", ", r.Select(x => $"{x:0}"))); if (karte > 0) Nahe(karte, r.Max(), .5, zone + ": im wärmsten Monat die der Karte");
            for (int m = 1; m <= 12; m++) { Nahe(soll, w.Monatsmittel(zone, r[m - 1], m), .05, $"{zone}, Monat {m}: dort ist es so warm wie im Sommer an der Schneegrenze"); foreach (int h in new[] { 100, 500, 1500 }) Ist.Wahr(w.Monatsmittel(zone, r[m - 1] + h, m) < soll, "darüber ist es überall kälter"); }
            if (w.Zone(zone).Boden is null) for (int m = 1; m <= 12; m++) Nahe(r.Max() - (Enumerable.Range(1, 12).Max(i => w.Monatsmittel(zone, 5500, i)) - w.Monatsmittel(zone, 5500, m)) / 6.5 * 1000, r[m - 1], .5, zone + ": wie vorher");
        }
    }

    [Pruefung("gegend")]
    public static void Fester_Schnee_je_Monat()
    {
        var u = Unterwegs(Ort.Eiger, 1966); var v = u.Rechnung.V; var g = u.Rechnung.G;
        Console.WriteLine("       Schneegrenze am Eiger je Monat: " + string.Join(", ", Enumerable.Range(1, 12).Select(m => $"{v.Schneegrenze(m):0}")));
        Console.WriteLine("       im Yosemite-Tal: " + string.Join(", ", Verhaeltnisse.Schneegrenzen(9999, (hoehe, monat) => u.Welt.Wetter.Monatsmittel("YOSEMITE_VALLEY", hoehe, monat)).Select(x => $"{x:0}")));
        Nahe(g.Schneegrenze, Enumerable.Range(1, 12).Max(v.Schneegrenze), 40, "im Sommer die Schneegrenze der Karte");
        Ist.Wahr(v.Schneegrenze(1) < v.Schneegrenze(4) && v.Schneegrenze(4) < v.Schneegrenze(7), "im Winter tiefer");
        int f = Feld(g, i => u.Rechnung.G.Boeden[g.Boden[i]] == "Geröll" && g.Z[i] is > 2300 and < 2700 && g.Fels[i] == 0 && g.Steil[i] < 40);
        Ist.Gleich(Untergrund.Schutt, u.Rechnung.Boden(f, new DateOnly(1966, 8, 1), 3), "im August Schutt"); Ist.Gleich(Untergrund.Fest, u.Rechnung.Boden(f, new DateOnly(1966, 2, 1), 3), "im Februar harter Firn");
    }

    [Pruefung("gegend")]
    public static void Klettern_mit_Haken_am_El_Capitan()
    {
        var u = OhneHaken(Ort.Yosemite, 1963); var s = u.Rechnung; var g = s.G; var j = u.Welt.Jahr;
        int gut = Feld(g, i => g.Fels[i] == 8 && g.Haken[i] == 1 && g.Fest[i] == 0), glatt = Feld(g, i => g.Fels[i] >= 9 && g.Haken[i] == 4 && g.Fest[i] == 0);
        var (tag, uhr) = Zeit(s.V, gut, Neutral, 1963, 4, 11); var leute = new[] { Mensch(6, j), Mensch(6, j) };
        var frei = s.Summe(leute[0], gut, tag, uhr); var mit = s.MitHaken(leute[0], An(g, gut), tag, uhr);
        Nahe(-2, frei.Summe, 1e-9, "frei zwei Punkte zu schwer"); Nahe(2, mit.Summe, 1e-9, "mit Haken Wert 4"); Ist.Wahr(s.HakenErlaubt(frei) && !s.HakenErlaubt(frei with { Summe = 0 }), "Haken nimmt man, wenn es frei nur zu 50 % klappt");
        double Std(int f, int jahr) => s.HakenStunden(leute[0], An(g, f), new Punktstand(1, f, 1, double.NaN), new Geraet(u.Welt.Ausruestung.Modell("fels_" + jahr)), leute[0].Ausstattung[Teil.Trittleitern]!);
        Nahe(6, Std(gut, 1963), 1e-9, "gute Risse 6 Stunden"); Nahe(6 * .85, Std(gut, 1970), 1e-9, "Klemmkeile 15 % kürzer"); Nahe(6 * .65, Std(gut, 1980), 1e-9, "Klemmgeräte 35 %");
        Nahe(37, Std(glatt, 1963), 1e-9, "nur Bohrhaken 37 Stunden");
        var ohne = leute.Select(l => { var m = Mensch(6, j); m.Ausstattung[Teil.Trittleitern] = null; return m; }).ToArray();
        Ist.Gleich(Hindernis.KeineHaken, u.Plane(ohne, An(g, gut), new Vorgehen { MitHaken = true }, tag, uhr).Hindernis, "ohne Trittleitern geht es nur frei");
        var plan = u.Plane(leute, An(g, gut), new Vorgehen { MitHaken = true, Nachziehen = true }, tag, uhr);
        Nahe(6 * .95 * 1.5, plan.Stunden, 1e-9, "Säcke nachziehen kostet die Hälfte dazu"); Nahe(5, plan.HakenVerbraucht, 1e-9, "1963 gehen fünf Haken je 100 m verloren"); Ist.Wahr(!plan.Leute[1].Wuerfelt, "der Zweite steigt an Steigklemmen nach");
    }
}
