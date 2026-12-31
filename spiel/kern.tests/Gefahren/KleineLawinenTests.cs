using MountainMaster.Kern;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Gefahren;
using MountainMaster.Kern.Welt;
using MountainMaster.Tests.Bewegung;
using MountainMaster.Tests.Welt;

namespace MountainMaster.Tests.Gefahren;

/// <summary>Kleine Lawinen (LAWINEN L4).</summary>
public static class KleineLawinenTests
{
    /// <summary>Für die Konsole: wie viele es auf einer Karte je Tag sind, alle und die auf Hängen einer Himmelsrichtung nahe einer Route. Befehl: kleine.</summary>
    public static void Zaehle(string gegend, string route, int jahr, int vonMonat, int bisMonat, TextWriter aus)
    {
        var uhr = System.Diagnostics.Stopwatch.StartNew(); var w = new WeltAmBerg(JahrTests.Daten, Probenhilfe.Gelaende(gegend), jahr, 1); var u = Unterwegs.Baue(JahrTests.Daten, w); var g = w.Gelaende; var k = u.Gefahren.Kleine; var r = g.Routen.First(x => x.Id.Contains(route) && x.Felder.Length > 1); var weg = r.Felder.Distinct().ToArray();
        k.Tag(new DateOnly(jahr, vonMonat, 1)); aus.WriteLine($"{g.Ordner}: {g.N} Felder, Karte der Linien in {uhr.ElapsedMilliseconds} ms"); uhr.Restart();
        double Weit(int f) => weg.Min(x => Math.Sqrt(Math.Pow((double)g.X[x] - g.X[f], 2) + Math.Pow((double)g.Y[x] - g.Y[f], 2))); var nah = new Dictionary<uint, bool>(); for (int f = 0; f < g.N; f++) if (g.LawinenHang[f] is not 0 and var h && !nah.ContainsKey(h)) nah[h] = Weit(f) < 2500;
        var alle = new List<int>(); var flanke = new List<int>(); int tage = 0, treffer = 0; var stunden = new int[24]; var lang = new List<int>(); for (var t = new DateOnly(jahr, vonMonat, 1); t < new DateOnly(jahr, bisMonat, 1).AddMonths(1); t = t.AddDays(1)) { tage++; var l = k.Tag(t); alle.Add(l.Count); flanke.Add(l.Count(x => nah[x.Hang])); foreach (var x in l) { stunden[(int)x.Uhr]++; lang.Add(x.Felder.Count); if (x.Felder.Any(weg.Contains)) treffer++; } }
        aus.WriteLine($"   Hänge {nah.Count}, nahe der Route {nah.Values.Count(x => x)}; je Tag auf der ganzen Karte {alle.Average():0.0} (höchstens {alle.Max()}), nahe der Route {flanke.Average():0.0}, Tage ohne eine {100.0 * flanke.Count(x => x == 0) / tage:0} %, Tage mit 1 bis 6 {100.0 * flanke.Count(x => x is >= 1 and <= 6) / tage:0} %, höchstens {flanke.Max()}; über die Route laufen {treffer} in {tage} Tagen; Felder je Lawine {(lang.Count == 0 ? 0 : lang.Average()):0.0}; Stunden {string.Join(" ", stunden)}; {uhr.ElapsedMilliseconds} ms");
    }

    /// <summary>Vergleichsfall: eine große Westflanke mit 2.400 Hängen im Sommer. Kleine gehen dort jeden Tag ab, eine richtige höchstens alle paar Wochen.</summary>
    [Pruefung]
    public static void Eine_grosse_Westflanke_im_Sommer()
    {
        var g = Probenhilfe.Gelaende("massiv_03_broad_peak"); var weg = g.Routen.First(x => x.Id.Contains("BROAD_PEAK_LEICHTESTER") && x.Felder.Length > 1).Felder; int mitte = weg[weg.Length / 2]; var schnee = new WeltAmBerg(JahrTests.Daten, g, 1985, 1).Schnee;
        double Weit(int f) => Math.Pow((double)g.X[mitte] - g.X[f], 2) + Math.Pow((double)g.Y[mitte] - g.Y[f], 2); var erstes = new Dictionary<uint, int>(); for (int f = 0; f < g.N; f++) if (g.LawinenHang[f] is not 0 and var h && schnee.Klasse(f).Richtung is 5 or 6 or 7) erstes.TryAdd(g.LawinenHang[f], f);
        erstes.Remove(0); var flanke = erstes.OrderBy(x => Weit(x.Value)).Take(2400).ToDictionary(x => x.Key, x => x.Value); int tage = 0, klein = 0, eins = 0; double richtige = 0;
        foreach (int jahr in new[] { 1965, 1985, 2010 })
        {
            var w = new WeltAmBerg(JahrTests.Daten, g, jahr, 1); var u = Unterwegs.Baue(JahrTests.Daten, w); var k = u.Gefahren.Kleine;
            for (var t = new DateOnly(jahr, 6, 1); t.Month < 9; t = t.AddDays(1))
            {
                tage++; int n = k.Tag(t).Count(x => flanke.ContainsKey(x.Hang)); klein += n; if (n is >= 1 and <= 6) eins++;
                if (t.Day % 5 == 1) foreach (int f in flanke.Values) { var s = w.Schnee.Lage(t, 14); if (s.Cm(f) >= 1) richtige += 5 * u.Gefahren.R.VonSelbst(s.Lawinenstufe(f)) * s.SonneMal(f); }      // jeder fünfte Tag, zur Stunde mit der meisten Sonne
            }
        }
        Console.WriteLine($"       {flanke.Count} Hänge, je Tag {(double)klein / tage:0.0} kleine, an {100.0 * eins / tage:0} % der Tage eine bis sechs, eine richtige alle {tage / richtige:0} Tage");
        Ist.Gleich(2400, flanke.Count, "Hänge"); Ist.Wahr((double)klein / tage is >= 1 and <= 6, "eine bis sechs kleine am Tag"); Ist.Wahr(tage / richtige >= 14, "eine richtige höchstens alle paar Wochen");
    }

    private static Unterwegs Haeufig(string gegend, int jahr, double mal, long saat = 3)
    {
        // Mit eigenen Daten, damit keine andere Prüfung etwas davon merkt
        var d = DatenLader.LadeDaten(Ort.Wurzel(), new LadeBericht()); var u = Unterwegs.Baue(d, BewegungHilfe.Welt(gegend, jahr, saat)); var r = u.Gefahren.R; var k = r.Klein; typeof(Gefahrenregeln).GetField("<Klein>k__BackingField", (System.Reflection.BindingFlags)(-1))!.SetValue(r, k with { Item1 = k.Normal * mal, Item2 = k.Viel * mal }); return u;
    }

    /// <summary>So viele wie in den Daten, an schönen Nachmittagen und nach Neuschnee zehnmal so viele, und sie sammeln sich in Rinnen.</summary>
    [Pruefung]
    public static void So_viele_wie_in_den_Daten_und_sie_sammeln_sich_in_Rinnen()
    {
        var u = BewegungHilfe.Unterwegs(Ort.Eiger, 1966, 3); var g = u.Rechnung.G; var k = u.Gefahren.Kleine; var r = u.Gefahren.R.Klein; double erwartet = 0, wirklich = 0; int tage = 0; var je = new Dictionary<int, int>(); var am = new Dictionary<int, double>(); var anfang = new Dictionary<uint, int>();
        for (int f = 0; f < g.N; f++) if (g.LawinenHang[f] is not 0 and var h && g.Steil[f] >= r.AbGrad && (!anfang.TryGetValue(h, out int b) || g.Steil[f] > g.Steil[b])) anfang[h] = f;
        for (var t = new DateOnly(1966, 1, 5); t.Year == 1966; t = t.AddDays(9))
        {
            tage++; var l = k.Tag(t); wirklich += l.Count; foreach (var x in l)
            {
                Ist.Wahr(x.Uhr is >= 0 and < 24, "am selben Tag"); foreach (int f in x.Felder) je[f] = je.GetValueOrDefault(f) + 1; for (int i = 1; i < x.Felder.Count; i++) Ist.Wahr(g.Z[x.Felder[i]] < g.Z[x.Felder[i - 1]] && g.SindNachbarn(x.Felder[i - 1], x.Felder[i]), "bergab von Feld zu Feld");
                double dx = (double)g.X[x.Felder[^1]] - g.X[x.Felder[0]], dy = (double)g.Y[x.Felder[^1]] - g.Y[x.Felder[0]]; if (x.Felder.Count > 1) Ist.Wahr((g.Z[x.Felder[0]] - g.Z[x.Felder[^1]]) / Math.Sqrt(dx * dx + dy * dy) >= r.Auslauf - 1e-9, "wo es flacher wird, bleibt sie liegen");
            }
            // Die Chance auf dem Feld, wo sie beginnt, zählt den eigenen Hang und alle, die dort durchkommen. Den eigenen hat jeder Hang genau einmal
            foreach (var (h, f) in anfang) { double p = 0; for (int s = 0; s < 24; s++) p += k.JeStunde(f, t, s + .5); am[f] = am.GetValueOrDefault(f) + p; }
        }
        foreach (var (f, p) in am) erwartet += p; double gezaehlt = anfang.Values.Distinct().Sum(f => je.GetValueOrDefault(f)); Console.WriteLine($"       {anfang.Count} Hänge, {wirklich / tage:0.0} am Tag, auf den Feldern, wo eine beginnen kann, {gezaehlt} statt {erwartet:0}"); Ist.Wahr(Math.Abs(gezaehlt / erwartet - 1) < .1, "Würfe und Chance passen zusammen");
        double jeHang = wirklich / tage / anfang.Count; Ist.Wahr(jeHang > r.Normal * .8 && jeHang < r.Viel, $"je Hang und Tag {jeHang:0.00000}"); var winter = new DateOnly(1966, 2, 10); var orte = je.Keys.Select(f => k.JeStunde(f, winter, 3)).Where(x => x > 0).Order().ToArray(); Ist.Wahr(orte[^1] > 6 * orte[orte.Length / 2], $"in Rinnen kommen viel mehr durch als anderswo, {orte[^1] / orte[orte.Length / 2]:0.0}-mal so viele");
    }

    /// <summary>Sie macht den Hang nicht leer, ändert keine Stufe und kommt nach dem Laden wieder genauso. Aus einem leeren Hang kommt nichts.</summary>
    [Pruefung]
    public static void Der_Hang_bleibt_wie_er_ist()
    {
        var a = Haeufig(Ort.Eiger, 1966, 20); var b = Haeufig(Ort.Eiger, 1966, 20); var tag = new DateOnly(1966, 2, 10); string Alle(Unterwegs u, DateOnly t) => string.Join(";", u.Gefahren.Kleine.Tag(t).Select(x => $"{x.Uhr:0.0000} {x.Hang}")); for (int i = 3; i >= 0; i--) b.Gefahren.Kleine.Tag(tag.AddDays(i));
        Ist.Gleich(Alle(a, tag), Alle(b, tag), "egal, was vorher gefragt wurde"); var l = a.Gefahren.Kleine.Tag(tag); Ist.Wahr(l.Count > 10, $"{l.Count} an diesem Tag"); Ist.Wahr(l.All(x => !a.Welt.Schnee.Lage(tag, 23.9).Abgegangen(x.Hang)), "kein Hang ist leer");
        uint hang = l[^1].Hang; a.Welt.Schnee.Abgegangen(hang, tag, 0); Ist.Wahr(a.Gefahren.Kleine.Tag(tag).All(x => x.Hang != hang || a.Welt.Schnee.Lage(tag, x.Uhr).Neuschnee(x.Felder[0]) >= 1), "aus einem leeren Hang kommt erst mit neuem Schnee wieder etwas");
    }

    /// <summary>Wer gesichert ist oder flach steht, erschrickt nur. Ungesichert ab 45 Grad reißt es einen von zehn mit, begraben wird keiner.</summary>
    [Pruefung]
    public static void Nur_wer_ungesichert_im_Steilen_steht_wird_mitgerissen()
    {
        var u = Haeufig(Ort.Eiger, 1990, 1500); var g = u.Rechnung.G; var k = u.Gefahren.Kleine; var st = g.Routen.Where(r => r.Felder.Length > 1 && !r.OhneLinie).SelectMany(r => Weg.Auf(g, r, u.Regeln).Stellen).Where(s => s.Klettern && s.Wert <= 6 && s.Glieder.All(x => g.Steil[x.Feld] >= 45 && k.Kommt(x.Feld))).MaxBy(s => s.Glieder.Sum(x => k.JeStunde(x.Feld, new DateOnly(1990, 6, 10), 14) * x.LaengeM))!;
        var sonnig = Enumerable.Range(0, 80).OrderByDescending(d => st.Glieder.Sum(x => k.JeStunde(x.Feld, new DateOnly(1990, 6, 1).AddDays(d), 16) * x.LaengeM)).Take(8).ToArray(); var w = new Zufall("klein"); (int Getroffen, int Mit, int Leicht) Lauf(bool seil)
        {
            int getroffen = 0, mit = 0, leicht = 0; for (int i = 0; i < (seil ? 3000 : 14000); i++)
            {
                var wer = new Kletterer { Nummer = 1, Geburtstag = new DateOnly(1960, 1, 1), Koennen = Enumerable.Repeat((byte)10, 10).ToArray() }; var ko = new Kern.Koerper(wer, KoerperHilfe.Regeln); KoerperHilfe.Regeln.BeginneTour(ko, w); var ge = new Geher(wer, ko, Ausstattung.Neueste(u.Welt.Jahr, seil ? new[] { Teil.Helm, Teil.Seil, Teil.Felssicherung, Teil.Eisgeraete, Teil.Steigeisen } : new[] { Teil.Helm, Teil.Eisgeraete, Teil.Steigeisen })) { KenntWeg = true, LastKg = 0 };
                var e = u.Versuche(new[] { ge }, st, new Vorgehen { Seil = seil ? Seilart.Gesichert : Seilart.OhneSeil }, new DateOnly(1990, 6, 1).AddDays(sonnig[i % sonnig.Length]), 14 + 4 * w.Random(), w); foreach (var x in e.Stuecke.SelectMany(q => q.Unfaelle)) { if (x.Klein) { getroffen++; Ist.Wahr(x.Lage is null && x.Folge <= Unfallfolge.Leicht, "nie begraben und höchstens leicht verletzt"); if (x.Folge == Unfallfolge.Leicht) leicht++; } if (x.Grund == Sturzgrund.KleineLawine) { getroffen++; mit++; } }
            }
            return (getroffen, mit, leicht);
        }
        var ohne = Lauf(false); var mit = Lauf(true); Console.WriteLine($"       ohne Seil getroffen {ohne.Getroffen}, mitgerissen {ohne.Mit}, leicht verletzt {ohne.Leicht}; am Seil getroffen {mit.Getroffen}, mitgerissen {mit.Mit}, verletzt {mit.Leicht}");
        Ist.Wahr(ohne.Getroffen > 400 && mit.Getroffen > 150, "genug Treffer"); BewegungHilfe.Nahe(.1, (double)ohne.Mit / ohne.Getroffen, .04, "einen von zehn"); BewegungHilfe.Nahe(.018, (double)ohne.Leicht / ohne.Getroffen, .015, "zwei von hundert leicht verletzt"); Ist.Gleich((0, 0), (mit.Mit, mit.Leicht), "am Seil passiert nichts");
    }
}
