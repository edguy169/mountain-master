// Weitere Proben. "lernen zahl": Lernt die Figur beim Klettern die Stellen direkt neben der Route (Konzept P221, "Sofort Bekannt")?
using MountainMaster.Kern;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Welt;
using MountainMaster.Tests.Entscheiden;

public static class Weitere
{
    public static int Lauf(string[] a)
    {
        if (a[0] == "aus")
        {
            // BergtourSchlafen.Aus: Kommentar sagt "Der Spieler entscheidet das selbst". Spielweise Selbst, alle mit zu wenig Essen: wird er gefragt, bevor die Gruppe umkehrt?
            foreach (var f in Umkehrtouren.Alle)
            {
                int zahlA = int.Parse(a[1]), umgekehrt = 0, ohneFrage = 0;
                for (int i = 0; i < zahlA; i++)
                {
                    TourGleich.Vorher = (m, gr, g) => { foreach (var l in gr.Leute) l.Rationen = 0.5; };
                    var w = new StringWriter(); TourGleich.Eine(f, i, f.Passend, 2, true, Spielweise.Selbst, w);
                    var z = w.ToString().Split('\n').ToList(); int u = z.FindIndex(x => x.Contains("berg.umkehr") || x.Contains("berg.dreht_um"));
                    if (u >= 0) { umgekehrt++; if (!z.Take(u).Any(x => x.Contains("FRAGE"))) ohneFrage++; if (i == 0) Console.WriteLine(string.Join("\n", z.Take(u + 2).TakeLast(6))); }
                }
                Console.WriteLine($"{f.Tour.Name}: {zahlA} Touren als Spieler (Selbst), {umgekehrt} mit Umkehr, davon {ohneFrage} ohne eine einzige Frage davor");
            }
            return 0;
        }
        if (a[0] != "lernen") { Console.WriteLine("unbekannt"); return 2; }
        int zahl = int.Parse(a[1]);
        foreach (var f in Umkehrtouren.Alle)
        {
            var route = new HashSet<int>(); var daneben = new HashSet<int>(); long vr = 0, vd = 0, nr = 0, nd = 0, ng = 0, ar = 0, ad = 0, oben = 0;
            for (int i = 0; i < zahl; i++)
            {
                TourGleich.Vorher = (m, gr, g) =>
                {
                    route.Clear(); daneben.Clear(); foreach (var s in gr.Auf.Stellen) foreach (var x in s.Glieder) route.Add(x.Feld);
                    foreach (int x in route) foreach (int n in g.Nachbarn(x)) if (!route.Contains(n)) daneben.Add(n);
                    vr += route.Count(x => (int)m.Karte!.Schwierigkeit(x) == 3); vd += daneben.Count(x => (int)m.Karte!.Schwierigkeit(x) == 3); ar += route.Count; ad += daneben.Count;
                };
                TourGleich.Nachher = (m, gr, g) => { nr += route.Count(x => (int)m.Karte!.Schwierigkeit(x) == 3); nd += daneben.Count(x => (int)m.Karte!.Schwierigkeit(x) == 3); ng += daneben.Count(x => (int)m.Karte!.Schwierigkeit(x) > 0); if (gr.WarOben) oben++; };
                TourGleich.Eine(f, i, f.Passend, 2, true, Spielweise.Ueberspringen);
            }
            Console.WriteLine($"{f.Tour.Name}: {zahl} Touren, {oben} Mal oben. Felder der Route bekannt vorher {100.0 * vr / ar:0} %, nachher {100.0 * nr / ar:0} %. Felder direkt daneben bekannt vorher {100.0 * vd / ad:0} %, nachher {100.0 * nd / ad:0} %, daneben irgendetwas bekannt {100.0 * ng / ad:0} %");
        }
        return 0;
    }
}
