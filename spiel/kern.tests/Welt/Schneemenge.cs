using System.Text.Json;
using System.Text.Json.Nodes;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Tests.Welt;

/// <summary>LAWINEN L2: Fällt mit den großen Schneefällen im Mittel genauso viel Schnee wie vorher, nur seltener und auf einmal mehr? Befehl: schneemenge.</summary>
public static class Schneemenge
{
    /// <summary>Dieselben Daten ohne die großen Schneefälle: jede Phase gibt gleich viel und nichts fällt aus.</summary>
    private static readonly Lazy<JsonElement> Frueher = new(() =>
    {
        var d = JsonNode.Parse(JahrTests.Daten["wetter"].GetRawText())!; var f = d["niederschlag"]!["schneefall"]!; foreach (string art in new[] { "schlecht", "sturm" }) foreach (string was in new[] { "menge_mal", "chance_mal" }) f[art]![was] = new JsonArray(1, 1, 1);
        foreach (var z in d["zonen"]!.AsObject()) z.Value!.AsObject().Remove("schneefall_mal"); return JsonDocument.Parse(d.ToJsonString()).RootElement;
    });
    public sealed record Bild(double CmImMonat, double TageMitSchnee, double Pause, double TageInPausen, double Uebliche, double Zehnjahre);
    /// <param name="monate">0 bis 11, leer für das ganze Jahr.</param>
    public static Bild Miss(Wetter w, string zone, double hoehe, int jahre, params int[] monate)
    {
        double cm = 0, nass = 0, tage = 0, pausen = 0, zahl = 0, lang = 0; var groesste = new List<double>();
        for (int j = 0; j < jahre; j++)
        {
            int pause = 0; double max = 0; var letzte = new int[3]; void Ende() { if (pause == 0) return; pausen += pause; zahl++; if (pause >= 5) lang += pause; pause = 0; }
            for (var t = new DateOnly(1963 + j, 1, 1); t.Year == 1963 + j; t = t.AddDays(1))
            {
                if (monate.Length > 0 && !monate.Contains(t.Month - 1)) continue; int s = 0; for (int i = 0; i < 3; i++) s += w.Schritt(zone, hoehe, t, i).SchneeCm;
                tage++; cm += s; letzte[t.DayNumber % 3] = s; max = Math.Max(max, letzte.Sum()); if (s > 0) { nass++; Ende(); } else pause++;
            }
            Ende(); groesste.Add(max);
        }
        groesste.Sort(); return new(cm / tage * 30.4, 100 * nass / tage, pausen / Math.Max(1, zahl), 100 * lang / tage, groesste[jahre / 2], groesste[(int)(jahre * .9)]);
    }
    private static double Hoehe(Wetter w, string z) => w.Zone(z).HoeheBezug is > 3000 and var h ? h : 5000;

    public static void Tabelle(TextWriter aus)
    {
        var alt = new Wetter(Frueher.Value, 1); var neu = new Wetter(JahrTests.Daten["wetter"], 1); aus.WriteLine("Ort: Schnee im Monat | Tage mit Schnee % | Pause im Mittel | Tage in Pausen ab 5 Tagen % | größter Fall in 3 Tagen, übliche Saison | alle 10 Jahre");
        foreach (var (name, zone, h, m) in new[] { ("Baltoro 7.000", "BALTORO_MUZTAGH", 7000, new[] { 5, 6, 7 }), ("Khumbu 7.000", "KHUMBU_MAHALANGUR_HIMAL", 7000, new[] { 3, 4 }), ("Manaslu 6.500", "MANASLU_HIMAL", 6500, new[] { 8 }), ("Berner Alpen 3.500", "BERNESE_ALPS", 3500, new[] { 11, 0, 1 }), ("Alaska 5.000", "ALASKA_RANGE", 5000, new[] { 4, 5 }) })
        { if (!neu.Zonen.Contains(zone)) { aus.WriteLine(name + ": Zone fehlt"); continue; } var (a, n) = (Miss(alt, zone, h, 40, m), Miss(neu, zone, h, 40, m)); aus.WriteLine($"{name}: {a.CmImMonat:0}, {n.CmImMonat:0} | {a.TageMitSchnee:0}, {n.TageMitSchnee:0} | {a.Pause:0.0}, {n.Pause:0.0} | {a.TageInPausen:0}, {n.TageInPausen:0} | {a.Uebliche:0}, {n.Uebliche:0} | {a.Zehnjahre:0}, {n.Zehnjahre:0}"); }
    }
    /// <summary>Je Zone das Verhältnis neu zu vorher, über mehrere Welten.</summary>
    public static void Zonen(int welten, TextWriter aus)
    {
        var alle = JahrTests.Daten["wetter"].GetProperty("zonen").EnumerateObject().Select(z => z.Name).ToArray(); var r = new (double V, double Eins)[alle.Length];
        Parallel.For(0, alle.Length, i => { double a = 0, n = 0, eins = 0; for (int s = 1; s <= welten; s++) { var alt = new Wetter(Frueher.Value, s); var neu = new Wetter(JahrTests.Daten["wetter"], s); double h = Hoehe(neu, alle[i]), x = Miss(alt, alle[i], h, 40).CmImMonat, y = Miss(neu, alle[i], h, 40).CmImMonat; a += x; n += y; if (s == 1) eins = y / x; } r[i] = (n / a, eins); });
        for (int i = 0; i < alle.Length; i++) aus.WriteLine($"ZONE {alle[i]} {r[i].V:0.000} {r[i].Eins:0.000}");
    }

    /// <summary>Im Jahr fällt überall so viel wie vorher, an weniger Tagen, und die großen Fälle sind größer.</summary>
    [Pruefung]
    public static void Gleich_viel_Schnee_aber_in_wenigen_grossen_Faellen()
    {
        var alt = new Wetter(Frueher.Value, 1); var neu = new Wetter(JahrTests.Daten["wetter"], 1);
        foreach (string z in new[] { "BALTORO_MUZTAGH", "KHUMBU_MAHALANGUR_HIMAL", "BERNESE_ALPS", "ALASKA_RANGE", "CHALTEN_MASSIF" })
        {
            double h = Hoehe(neu, z); var (a, n) = (Miss(alt, z, h, 40), Miss(neu, z, h, 40)); Ist.Wahr(Math.Abs(n.CmImMonat / a.CmImMonat - 1) < .1, $"{z}: {a.CmImMonat:0.0} cm im Monat, jetzt {n.CmImMonat:0.0}"); Ist.Wahr(n.TageMitSchnee < a.TageMitSchnee * .92, $"{z}: Schnee an {a.TageMitSchnee:0} %, jetzt {n.TageMitSchnee:0} % der Tage"); Ist.Wahr(n.Zehnjahre > a.Zehnjahre * 1.25, $"{z}: größter Fall in drei Tagen {a.Zehnjahre:0}, jetzt {n.Zehnjahre:0} cm");
        }
    }

    /// <summary>Nur der Schnee ändert sich. Wind, Temperatur, Regen und Gewitter bleiben Schritt für Schritt dieselben, und wo er ausfällt, ist es grau und trocken.</summary>
    [Pruefung]
    public static void Alles_ausser_dem_Schnee_bleibt_wie_es_war()
    {
        var alt = new Wetter(Frueher.Value, 5); var neu = new Wetter(JahrTests.Daten["wetter"], 5); int aus = 0, mehr = 0, weniger = 0;
        foreach (var (z, h) in new[] { ("BERNESE_ALPS", 3000), ("KHUMBU_MAHALANGUR_HIMAL", 6000), ("YOSEMITE_VALLEY", 2000) }) for (int d = 0; d < 1500; d++) for (int s = 0; s < 3; s++)
        {
            var t = Wetter.Weltbeginn.AddDays(d); var (a, n) = (alt.Schritt(z, h, t, s), neu.Schritt(z, h, t, s)); Ist.Gleich(a with { SchneeCm = 0, Bewoelkt = false }, n with { SchneeCm = 0, Bewoelkt = false }, $"{z} {t} {s}"); if (n.Bewoelkt) { aus++; Ist.Wahr(n.SchneeCm == 0 && n.RegenMm == 0 && !n.Nebel && !n.Gewitter && n.Phase != Phase.Gut, "grau und trocken"); }
            if (a.Phase == Phase.Gut || a.Gewitter) Ist.Gleich(a.SchneeCm, n.SchneeCm, "leichter Schnee in guten Phasen und Gewitter bleiben"); if (n.SchneeCm > a.SchneeCm) mehr++; if (n.SchneeCm < a.SchneeCm) weniger++;
        }
        Ist.Wahr(aus > 200 && mehr > 100 && weniger > 200, $"{aus} mal fällt er aus, {mehr} mal mehr, {weniger} mal weniger");
    }
}

/// <summary>LAWINEN L3: Die Sonne setzt den Schnee schneller, und am ersten schönen Tag nach Schneefall geht mehr ab.</summary>
public static class SonneTests
{
    private const int Sued = 4, Nord = 0;
    [Pruefung]
    public static void In_der_Sonne_setzt_sich_der_Schnee_schneller()
    {
        // Ohne Wind, Tauen und neuen Schnee zählt nur das Setzen. Solche Tage gibt es genug
        var b = Bewegung.BewegungHilfe.Welt(Ort.Eiger, 1966, 3); var s = b.Schnee; int sonne = 0, grau = 0, kalt = 0;
        foreach (int stufe in new[] { 8, 11, 13, 20 }) for (int d = 900; d < 2700; d++)
        {
            var t = Wetter.Weltbeginn.AddDays(d); var w = b.Wetter.Tag(b.Zone, s.Mitte(stufe), t); if (w.Any(x => x.SchneeCm > 0 || x.RegenMm > 0 || x.Wind >= Windstufe.Kraeftig) || w[1].Grad > 0) continue; var (vor, nach) = (s.Werte(stufe, d, 0), s.Werte(stufe, d + 1, 0)); if (vor[3 * Sued] < 1 || vor[3 * Nord] < 1) continue;
            double sued = nach[3 * Sued] / vor[3 * Sued], nord = nach[3 * Nord] / vor[3 * Nord], anderthalb = Math.Pow(.5, 1 / 1.5); Bewegung.BewegungHilfe.Nahe(anderthalb, nord, 1e-6, "im Schatten anderthalb Tage");
            bool scheint = w[1].Grad > -10 && !w[1].Nebel && !w[1].Bewoelkt; Bewegung.BewegungHilfe.Nahe(scheint ? .5 : anderthalb, sued, 1e-6, $"Südhang, {w[1]}"); if (scheint) sonne++; else if (w[1].Grad <= -10) kalt++; else grau++;
            if (w.All(x => x.Grad < -20)) Bewegung.BewegungHilfe.Nahe(Math.Pow(.5, 1 / 3.0), nach[3 * Sued + 2] / vor[3 * Sued + 2], 1e-6, "in großer Kälte drei Tage für Lawinen");
        }
        Ist.Wahr(sonne > 30 && kalt > 30 && grau > 3, $"genug Tage: Sonne {sonne}, kalt {kalt}, grau {grau}");
    }

    [Pruefung]
    public static void Am_ersten_sonnigen_Tag_nach_Schneefall_geht_dreimal_so_viel_ab()
    {
        var b = Bewegung.BewegungHilfe.Welt(Ort.Eiger, 1966, 3); var s = b.Schnee; int erste = 0, normal = 0, st = 11; int ersteGestern = -9;
        for (int d = 900; d < 2700; d++)
        {
            var t = Wetter.Weltbeginn.AddDays(d); var tage = Enumerable.Range(0, 15).Select(i => b.Wetter.Tag(b.Zone, s.Mitte(st), t.AddDays(-i))).ToArray(); bool Schoen(Wetterschritt[] w) => w[1].Grad > -10 && !w[1].Nebel && !w[1].Bewoelkt && w[1].SchneeCm + w[1].RegenMm == 0;
            double neu = tage[0][0].SchneeCm; for (int i = 1; i < 15; i++) { neu += tage[i][2].SchneeCm; if (Schoen(tage[i])) break; neu += tage[i][0].SchneeCm + tage[i][1].SchneeCm; }
            bool erster = Schoen(tage[0]) && neu >= 10; if (erster) erste++; else normal++; var (_, dunkel) = b.Wetter.Hell(b.Zone, t)!.Value;
            foreach (double h in new[] { 0, 5, 11.9, 12, 14, 23.5 }) Ist.Gleich(erster && h >= 12 && h < dunkel ? 3.0 : 1.0, s.SonneMal(st, Sued, d, h), $"{t} {h} Uhr, neu {neu}"); Ist.Gleich(1.0, s.SonneMal(st, Nord, d, 14), "im Schatten nie"); if (erster) { Ist.Wahr(d - ersteGestern > 1 || tage[0][0].SchneeCm + tage[1][2].SchneeCm >= 10, "am Tag danach nicht mehr"); ersteGestern = d; }
        }
        Ist.Wahr(erste is > 40 and < 900, $"{erste} erste sonnige Tage, {normal} andere");
    }

    /// <summary>Die Gefahr am Feld und die schnelle Rechnung für ferne Touren kennen dasselbe.</summary>
    [Pruefung]
    public static void Die_Gefahr_am_Hang_ist_dann_dreimal_so_gross()
    {
        var u = Bewegung.BewegungHilfe.Unterwegs(Ort.Eiger, 1966, 3); var g = u.Rechnung.G; var s = u.Welt.Schnee; var ge = u.Gefahren; int f = Enumerable.Range(0, g.N).First(i => g.LawinenHang[i] is not 0 and var h && ge.Haenge.Richtung(h) == Sued && g.Z[i] is > 3000 and < 3600 && g.Steil[i] is > 35 and < 45 && g.LawinenRichtung[i] == 1 << Sued && g.Lawinen.All(l => l[i] > 0)); int n = 0;
        for (int d = 900; d < 2700 && n < 5; d++)
        {
            var t = Wetter.Weltbeginn.AddDays(d); if (u.Rechnung.V.Schnee(t, 13).SonneMal(f) != 3 || u.Rechnung.V.Schnee(t, 13).SonneMal(s.Hoehenstufe(g.Z[f]), Sued) != 3 || u.Rechnung.V.Schnee(t, 10).SonneMal(f) != 1) continue; var stufen = new[] { 10.0, 13 }.Select(h => u.Rechnung.V.Schnee(t, h).Lawinenstufe(f)).ToArray(); double vor = ge.LoestAus(f, t, 10, 100, false), nach = ge.LoestAus(f, t, 13, 100, false); if (vor <= 0 || stufen[0] != stufen[1]) continue; int hs = s.Hoehenstufe(g.Z[f]); if (s.LawinenstufeBei(u.Rechnung.V.Schnee(t, 10).Neuschnee(hs, Sued)) != s.LawinenstufeBei(u.Rechnung.V.Schnee(t, 13).Neuschnee(hs, Sued))) continue; n++; Bewegung.BewegungHilfe.Nahe(3, nach / vor, 1e-9, "auslösen");
            Ist.Wahr(ge.LawinenJeTag(f, t, 13) > ge.LawinenJeTag(f, t, 10) * 1.2, $"von selbst {ge.LawinenJeTag(f, t, 10)} {ge.LawinenJeTag(f, t, 13)}"); Ist.Wahr(ge.Echt(f, t, 13).Lawine <= ge.Hoechstens(f, MountainMaster.Kern.Gefahren.Einschlag.Lawine), "nie über der Obergrenze");
        }
        Ist.Gleich(5, n, "fünf solche Tage");
    }

    /// <summary>Liegt vor ihnen viel frischer Schnee, können sie warten, bis er sich setzt. Manche tun es, und wo wenig liegt, fragt niemand danach.</summary>
    [Pruefung]
    public static void Vor_frischem_Schnee_wird_gewartet()
    {
        var w = Warten((3, 6), 40, 7); var v = Warten((3, 6), 50, 7, 25); Console.WriteLine($"       wie im Spiel {w}, mit fünfundzwanzigmal so gefährlichen Hängen {v} (möglich, gewartet, trotzdem weiter)"); Ist.Wahr(w.Gab > 0 && w.Weiter > w.Tat, "wo wenig droht, gehen sie weiter"); Ist.Wahr(v.Tat >= 2, "wo viel droht, warten manche, bis er sich gesetzt hat");
    }
    public static (int Gab, int Tat, int Weiter) Warten((int, int) monate, int touren, int stufe = 5, double gefahr = 1)
    {
        int gab = 0, tat = 0, hin = 0; double[]? loest = null, echt = null; void Mal(MountainMaster.Kern.Bewegung.Unterwegs u) { if (loest is not null) return; loest = (double[])typeof(MountainMaster.Kern.Gefahren.Gefahrenregeln).GetField("_loest", (System.Reflection.BindingFlags)(-1))!.GetValue(u.Gefahren.R)!; echt = (double[])loest.Clone(); for (int i = 0; i < loest.Length; i++) loest[i] *= gefahr; }
        try {
        var f = Entscheiden.Umkehrtouren.Alle.First(x => x.Tour.Name.Contains("Westflanke")); f = f with { Tour = f.Tour with { Monate = monate }, Rationen = 5 };
        for (int nr = 0; nr < touren; nr++) Entscheiden.Umkehrtouren.Lauf(f, nr, stufe, null, b => { if (!b.Moeglich[0].Any(m => m.SchneeSetztSich)) return; gab++; var plan = b.Moeglich[0][b.Beschluss.Plan]; if (plan.SchneeSetztSich) { tat++; Ist.Wahr(plan.Schritt is > 0 and < 80, "bis zu drei Tage"); } else if (plan.Art is MountainMaster.Kern.Entscheiden.Was.Weiter or MountainMaster.Kern.Entscheiden.Was.Schnell) hin++; }, Mal);
        } finally { if (loest is not null) echt!.CopyTo(loest, 0); }
        return (gab, tat, hin);
    }
}
