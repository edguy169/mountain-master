using System.Text.Json.Nodes;
using MountainMaster.Kern.Seiten;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Tests;

/// <summary>Eine Route malen, wie es der Auftraggeber beim Spielen wollte (SPIELTEST-2, Teil A).</summary>
public static class MalenTests
{
    private static int[] Linie(BergansichtTests.Betrachter b) => b.Kern.Werte.Linien.Entwurf?.Felder ?? Array.Empty<int>();
    private static void Klick(BergansichtTests.Betrachter b, int feld) => b.Sende("berg3d", "feld", new() { ["seite"] = "linie", ["feld"] = feld });

    /// <summary>„Let … finish the line“ geht nach oben: Der Ausstieg liegt höchstens so weit seitlich, wie echte Routen dort abweichen, oder sie sagt, warum sie quert.</summary>
    [Pruefung]
    public static void Fertig_machen_geht_nach_oben()
    {
        foreach (var (gegend, routen) in new[] { (0, new[] { "ROUTE_EL_CAPITAN_THE_NOSE", "ROUTE_EL_CAPITAN_SALATH_WALL", "ROUTE_EL_CAPITAN_ZODIAC" }), (1, new[] { "ROUTE_EIGER_NORTH_FACE_HECKMAIR_ROUTE_1938_ROUTE" }) })
        {
            using var b = new BergansichtTests.Betrachter(); b.Zeile("gebiet", gegend); b.Sende("ziel", "in_3d"); b.Oeffne("route"); b.Sende("route", "zeichnen"); b.Oeffne("linie"); var g = b.Kern.Gelaende!; var a = b.Kern.Ansicht;
            foreach (string id in routen) foreach (double teil in new[] { .25, .5, .75 })
            {
                var r = g.Route(id)!; int netz = b.Kern.Linienplaner.WandDer(r); var wand = r.Felder.Where(f => g.Wand[f] == netz + 1).ToArray(); int hier = wand[(int)(teil * (wand.Length - 1))]; b.Sende("linie", "loeschen");
                foreach (int f in r.Felder.TakeWhile(f => f != hier).Append(hier)) Klick(b, f);
                int bis = Linie(b).Length; b.Sende("linie", "zu_ende"); var l = Linie(b); var seit = a.Seitlich(netz, hier); var ab = a.Abweichungen(netz, hier); var neu = l[bis..]; Ist.Wahr(neu.Length > 0, $"{id} {teil}: er findet etwas"); var drin = neu.Where(f => g.Wand[f] == netz + 1).ToArray(); int aus = drin.Length == 0 ? hier : drin[^1];
                double seitlich = Math.Abs(seit(aus)), weitestes = drin.Select(f => Math.Abs(seit(f))).DefaultIfEmpty(0).Max(); bool quer = b.Hole("linie", "werte")!["meinung"]!.GetValue<string>().Contains("across to the side");
                Console.WriteLine($"       {r.Name}, {teil:0 %}: {g.Z[aus] - g.Z[hier]:0} m hinauf, Ausstieg {seitlich:0} m seitlich, unterwegs höchstens {weitestes:0} m, echte Routen {(ab.Length > 0 ? ab[ab.Length / 2] : -1):0} bis {(ab.Length > 0 ? ab[^1] : -1):0} m, endet auf {g.Z[l[^1]]:0} m{(quer ? ", quert mit Grund" : "")}");
                Ist.Wahr(quer || ab.Length == 0 || seitlich <= ab[^1] + 1, $"{id} {teil}: der Ausstieg liegt nicht weit drüben"); Ist.Wahr(g.Z[l[^1]] > g.Z[hier], "es geht hinauf"); Ist.Wahr(b.Hole("berg3d", "bild")?["linien"]!.AsArray().Any(x => x!["art"]!.GetValue<string>() == "luecke") == true, "was er dazugetan hat, ist gestrichelt");
                b.Oeffne("linie"); Ist.Wahr(!b.Hole("linie", "werte")!["kann_fertig"]!.GetValue<bool>(), $"{id} {teil}: danach ist die Linie fertig");
            }
            // Vorschläge durch dieselbe Wand
            b.Sende("linie", "zurueck"); b.Oeffne("route"); b.Sende("route", "waehlen", new() { ["id"] = routen[0] }); b.Sende("route", "vorschlagen"); b.Oeffne("linie"); int zahl = b.Hole("linie", "werte")!["vorschlaege"]!.AsArray().Count;
            for (int i = 0; i < zahl; i++)
            {
                b.Sende("linie", "vorschlag", new() { ["nr"] = i }); var l = Linie(b); int netz = l.Where(f => g.Wand[f] > 0).GroupBy(f => g.Wand[f] - 1).OrderByDescending(x => x.Count()).Select(x => (int?)x.Key).FirstOrDefault() ?? -1; if (netz < 0) continue; var drin = l.Where(f => g.Wand[f] == netz + 1).ToArray(); if (drin.Length == 0) continue; var seit = a.Seitlich(netz, drin[0]); var ab = a.Abweichungen(netz, drin[0]);
                Console.WriteLine($"       Vorschlag {i + 1}: {g.Z[drin[^1]] - g.Z[drin[0]]:0} m hinauf, Ausstieg {Math.Abs(seit(drin[^1])):0} m seitlich, echte Routen bis {ab.LastOrDefault():0} m"); Ist.Wahr(b.Hole("linie", "werte")!["meinung"]!.GetValue<string>().Contains("across to the side") || ab.Length == 0 || Math.Abs(seit(drin[^1])) <= ab[^1] + 1, "auch ein Vorschlag geht nicht quer durch die Wand");
            }
        }
    }

    /// <summary>Die Route fängt dort an, wo man den ersten Punkt setzt. Den Fußweg vom Lager legt das Spiel dazu, er zählt nicht mit.</summary>
    [Pruefung]
    public static void Einstieg_frei_am_Wandfuss()
    {
        using var b = new BergansichtTests.Betrachter(); b.Sende("ziel", "in_3d"); b.Oeffne("route"); var g = b.Kern.Gelaende!; b.Sende("route", "waehlen", new() { ["id"] = "ROUTE_EL_CAPITAN_THE_NOSE" });
        if (b.Kern.Werte.GeplanteRoute != "ROUTE_EL_CAPITAN_THE_NOSE") b.Sende("route", "waehlen", new() { ["id"] = "ROUTE_EL_CAPITAN_THE_NOSE" });
        b.Oeffne("route"); int lager = b.Hole("berg3d", "bild")!["lager"]!["feld"]!.GetValue<int>(); b.Sende("route", "zeichnen"); b.Oeffne("linie"); var zodiac = g.Route("ROUTE_EL_CAPITAN_ZODIAC")!.Felder;
        Ist.Wahr(lager != zodiac[0], "das Lager steht woanders"); foreach (int f in zodiac) Klick(b, f);
        Ist.Gleich(zodiac[0], Linie(b)[0], "die Linie fängt am Wandfuß an, nicht am Lager"); var werte = b.Hole("linie", "werte")!; Ist.Wahr(werte["zeilen"]!.AsArray().Any(z => z!["name"]!.GetValue<string>() == "Walk to the start"), "der Fußweg steht für sich da");
        var weg = b.Hole("berg3d", "bild")!["linien"]!.AsArray().First(l => l!["art"]!.GetValue<string>() == "fussweg")!; Ist.Gleich(lager, BergansichtTests.Felder(weg["felder"]!)[0], "er ist eingezeichnet und beginnt am Lager");
        var hoch = Linie(b); double auf = 0; for (int i = 1; i < hoch.Length; i++) auf += Math.Max(0, g.Z[hoch[i]] - g.Z[hoch[i - 1]]);
        b.Sende("linie", "planen"); var p = b.Kern.Werte.Linien.Gewaehlt!; Ist.Gleich(lager, p.Felder[0], "los geht es am Lager"); Ist.Gleich(zodiac[0], p.Felder[p.Zustieg], "nach dem Fußweg kommt der Einstieg"); Ist.Wahr(Math.Abs(auf - p.Hoehenmeter) < .5, "die Höhe zählt nur von der Linie");
        Ist.Wahr(p.Felder.Take(p.Zustieg).All(f => Math.Max(g.Fels[f], g.Eis[f]) < 3 || g.Art[f] != Gelaende.Klettern), "auf dem Fußweg klettert man nicht"); Console.WriteLine($"       Fußweg {p.Zustieg} Felder, Route {p.Felder.Length - p.Zustieg} Felder, {p.Hoehenmeter:0} m");
    }

    /// <summary>Am Berg plant man mit wenigen Wegpunkten: Gefahr steht als Zone da, und um eine Zone geht es links oder rechts herum.</summary>
    [Pruefung]
    public static void Am_Berg_Wegpunkte_und_Zonen()
    {
        using var b = new BergansichtTests.Betrachter(); b.Zeile("gebiet", 2); b.Sende("ziel", "in_3d"); b.Oeffne("route"); var g = b.Kern.Gelaende!; var r = g.Routen.First(x => x.Name.Contains("Südsattel") || x.Name.Contains("South Col")); if (b.Kern.Werte.GeplanteRoute != r.Id) b.Sende("route", "waehlen", new() { ["id"] = r.Id });
        b.Sende("route", "zeichnen"); b.Oeffne("linie"); Ist.Wahr(!b.Hole("linie", "werte")!["genau"]!.GetValue<bool>(), "am Everest plant man mit Wegpunkten"); var uhr = System.Diagnostics.Stopwatch.StartNew();
        foreach (double teil in new[] { 0, .3, .55, .8, 1 }) Klick(b, r.Felder[(int)(teil * (r.Felder.Length - 1))]);
        var l = Linie(b); var bild = b.Hole("berg3d", "bild")!; Ist.Wahr(bild["ringe"]!.AsArray().Count == 0, "keine Ringe um einzelne Felder"); Ist.Gleich(5, bild["punkte"]!.AsArray().Count, "fünf Wegpunkte"); Ist.Wahr(l.Length > 60, "dazwischen hat die Figur den Weg gesucht"); var zonen = bild["zonen"]!.AsArray(); Ist.Wahr(zonen.Count > 0, "es gibt Gefahrenzonen");
        for (int i = 1; i < l.Length; i++) Ist.Wahr(g.SindNachbarn(l[i - 1], l[i]), "gerechnet wird weiter mit Feldern"); Console.WriteLine($"       5 Klicks, {l.Length} Felder in {uhr.ElapsedMilliseconds} ms, {zonen.Count} Zonen: {string.Join(", ", zonen.GroupBy(z => z!["name"]!.GetValue<string>()).Select(x => x.Count() + " " + x.Key))}");
        int mitSeiten = 0; foreach (var z in zonen.Where(z => BergansichtTests.Felder(z!["felder"]!).Intersect(l).Any()).Take(8))
        {
            int nr = z!["nr"]!.GetValue<int>(); var drin = BergansichtTests.Felder(z["felder"]!).ToHashSet(); uhr.Restart(); b.Sende("berg3d", "zone", new() { ["seite"] = "linie", ["nr"] = nr, ["feld"] = z["feld"]!.GetValue<int>() }); var kasten = b.Hole("linie", "werte")!["zone"]!; var wege = kasten["wege"]!.AsArray();
            Console.WriteLine($"       {kasten["titel"]}, {drin.Count} Felder, {l.Count(drin.Contains)} davon auf der Linie, {uhr.ElapsedMilliseconds} ms: {string.Join(" | ", wege.Select(w => w!["text"]))}"); Ist.Wahr(kasten["satz"]!.GetValue<string>().Length > 10, "ein Satz dazu");
            Ist.Wahr(wege.All(w => !w!["text"]!.GetValue<string>().Contains("11,260")), "kein unsinnig langer Umweg"); if (wege.Count == 2 && wege.All(w => w!["nr"]!.GetValue<int>() >= 0) && mitSeiten++ == 0) { b.Sende("linie", "seitenweg", new() { ["nr"] = 0 }); var links = Linie(b); Ist.Wahr(links.Count(drin.Contains) < l.Count(drin.Contains), "links herum geht an der Zone vorbei"); Ist.Gleich(l[^1], links[^1], "und kommt am selben Ziel an"); b.Sende("linie", "loeschen"); foreach (double teil in new[] { 0, .3, .55, .8, 1 }) Klick(b, r.Felder[(int)(teil * (r.Felder.Length - 1))]); Ist.Folge(l, Linie(b), "dieselben Klicks geben dieselbe Linie"); b.Sende("berg3d", "zone", new() { ["seite"] = "linie", ["nr"] = nr, ["feld"] = z["feld"]!.GetValue<int>() }); b.Sende("linie", "seitenweg", new() { ["nr"] = 1 }); Ist.Wahr(!Linie(b).SequenceEqual(links), "rechts herum ist ein anderer Weg"); break; }
            b.Sende("linie", "zone_zu");
        }
        Ist.Wahr(mitSeiten > 0, "um mindestens eine Zone geht es links und rechts herum");
    }

    /// <summary>Jeder Klick bleibt ein Punkt der Linie, und Undo nimmt genau den letzten zurück.</summary>
    [Pruefung]
    public static void Jeder_Klick_zaehlt_und_Undo_nimmt_einen_zurueck()
    {
        using var b = new BergansichtTests.Betrachter(); b.Sende("ziel", "in_3d"); b.Oeffne("route"); b.Sende("route", "zeichnen"); b.Oeffne("linie"); var g = b.Kern.Gelaende!; var r = g.Route("ROUTE_EL_CAPITAN_SALATH_WALL")!.Felder; var stand = new List<int[]>(); int[] klicks = { r[0], r[6], r[13], r[21], r[30] };
        foreach (int f in klicks) { Klick(b, f); stand.Add(Linie(b)); } Ist.Wahr(klicks.All(f => stand[^1].Contains(f)), "die Linie geht durch jeden Klick"); b.Sende("linie", "zu_ende"); Ist.Wahr(Linie(b).Length > stand[^1].Length, "bis oben fertig");
        for (int i = klicks.Length - 1; i >= 1; i--) { b.Sende("linie", "schritt_zurueck"); Ist.Folge(stand[i], Linie(b), $"Undo {klicks.Length - i}"); }
        b.Sende("linie", "schritt_zurueck"); Ist.Gleich(0, Linie(b).Length, "nur der erste Punkt ist noch da"); Klick(b, r[6]); Ist.Folge(stand[1], Linie(b), "von dort geht es weiter");
    }
}
