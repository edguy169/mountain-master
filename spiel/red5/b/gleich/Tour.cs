// Punkt 5: dieselbe Tour, dieselbe Saat, dieselben Leute. Einmal ist der erste der Spieler, einmal nicht.
// Aufbau wie in kern.tests/Entscheiden/Umkehrtouren.Lauf.
using MountainMaster.Kern;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Gefahren;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Welt;
using MountainMaster.Tests;
using MountainMaster.Tests.Bewegung;
using MountainMaster.Tests.Entscheiden;

public static class TourGleich
{
    public sealed record Ende(bool Oben, int Tote, double Stunden, string Stand, string Faeden, int Biwaks, int Fragen, int Notfragen, string Ereignisse);

    public static Mitglied AlsSpieler(Mitglied m, bool sp) => new(m.Geher, m.Wesen) { Karte = m.Karte, Blick = m.Blick, Gemuet = m.Gemuet, Spieler = sp, Ziel = m.Ziel, Rationen = m.Rationen, Familie = m.Familie, Vertraut = m.Vertraut, Mag = m.Mag, Steht = m.Steht, Flaschenplan = m.Flaschenplan, FlascheAbM = m.FlascheAbM };

    public static Action<Mitglied, Berggruppe, Gelaende> Vorher, Nachher;
    public static bool BrillenWeg; public static long[] Blind = new long[2], Gewarnt = new long[2];
    public static Ende Eine(Umkehrtouren.Fall f, int nr, int stufe, int anzahl, bool spieler, Spielweise weise, TextWriter spur = null)
    {
        var t = f.Tour; var welt = BewegungHilfe.Welt(t.Gegend, t.Jahr, 7000 + nr); var w = new Zufall($"gleich|{t.Name}|{nr}|{stufe}"); var u = Unterwegs.Baue(MountainMaster.Tests.Welt.JahrTests.Daten, welt); var g = welt.Gelaende;
        var leute = Umkehrtouren.Leute(f, welt, stufe, w, anzahl); var r = BewegungHilfe.Regeln;
        leute[0] = AlsSpieler(leute[0], spieler);
        if (BrillenWeg) leute[0].Koerper.GetType().GetProperty("BrilleWeg", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).SetValue(leute[0].Koerper, true);
        var tag = new DateOnly(t.Jahr, t.Monate.Von, 1).AddDays((int)(w.Random() * (new DateOnly(t.Jahr, t.Monate.Bis, 28).DayNumber - new DateOnly(t.Jahr, t.Monate.Von, 1).DayNumber))); var ziel = g.Route(t.Auf)!;
        while (!Wetter.GuterTag(welt.Wetter.Tag(welt.Zone, g.Z[ziel.Felder[^1]], tag))) tag = tag.AddDays(1);
        Func<int, bool> steht = welt.Jahr.Steht;
        var v = new Vorausschau(u, KoerperHilfe.Regeln, new Lagerregeln(MountainMaster.Tests.Welt.JahrTests.Daten["lager"]), new Entscheidungsregeln(MountainMaster.Tests.Welt.JahrTests.Daten["entscheiden_am_berg"]));
        var tour = new Bergtour(v, Umkehrtouren.E.Value, Umkehrtouren.G.Value, Umkehrtouren.L.Value, new Tourverlauf { Gegend = t.Gegend, Beginn = tag, BeginnUhr = t.Start, Ausgangspunkt = ziel.Felder[0], Ziellinie = t.Auf }, new Zufall($"tour|{t.Name}|{nr}|{stufe}"));
        tour.Spielweise = weise;
        var gr = new Berggruppe { Auf = Weg.Auf(g, ziel, r, false, steht), Ab = Weg.Auf(g, g.Route(t.Ab)!, r, true, steht), Beginn = tag.ToDateTime(TimeOnly.MinValue).AddHours(t.Start), Nachziehen = t.Wand };
        gr.Leute.AddRange(leute); Vorher?.Invoke(leute[0], gr, g); tour.Beginne(gr);
        int n = 0, fragen = 0, not = 0, gemeldet = 0; var erg = new List<string>();
        while (true)
        {
            if (++n > 40000) throw new Exception("hoert nicht auf");
            if (tour.Frage is { } q) { fragen++; spur?.WriteLine($"  FRAGE {q.Lage} rat {q.Rat.Nr}"); tour.Antworte(q.Rat.Nr); }
            else if (tour.Notfrage is { } nf) { not++; spur?.WriteLine($"  NOTFRAGE rat {nf.Rat}"); tour.AntworteNotfall(nf.Rat); }
            else if (!tour.Schritt()) { if (tour.Frage is null && tour.Notfrage is null) break; }
            for (; gemeldet < tour.Ereignisse.Count; gemeldet++) { var e = tour.Ereignisse[gemeldet]; erg.Add(e.Kennung); spur?.WriteLine($"{e.Tag:dd.MM.} {e.Uhr,5:0.0} {g.Z[e.Feld],5:0} m {e.Kennung,-26} {string.Join(",", e.Beteiligte)}"); }
        }
        Nachher?.Invoke(leute[0], gr, g);
        if (BrillenWeg) { int i = spieler ? 0 : 1; int nrm = leute[0].Nummer; lock (Blind) { if (leute[0].Koerper.Leiden.Any(x => x.Art.ToString() == "Schneeblindheit") || tour.Meldungen.Any(x => x.ToString().Contains("Schneeblind") && x.ToString().Contains($"= {nrm},"))) Blind[i]++; if (tour.Ereignisse.Any(e => e.Kennung == "berg.sonne_auf_schnee")) Gewarnt[i]++; } }
        return new Ende(tour.Gruppen.Any(x => x.WarOben), leute.Count(l => !l.Lebt), (tour.Gruppen.Max(x => x.Jetzt) - gr.Beginn).TotalHours, string.Join("/", tour.Gruppen.Select(x => x.Stand.ToString()).Order()),
            string.Join(",", leute.Where(l => !l.Lebt).Select(l => l.Koerper.Ursache)), erg.Count(x => x.StartsWith("berg.biwak")), fragen, not, string.Join(" ", erg));
    }

    // Zwei hohe Berge ueber 4000 m, damit auch die Nachtplanung (BergtourSchlafen.PlaneNaechte) drankommt
    static Umkehrtouren.Fall H(string name, string gegend, string route) => new(new(name, gegend, route, route, 1975, Schwerpunkt.EisMixed, Vorlagenstufe.SehrGut, (7, 8), 3, 16, false), Zielgewicht.Gross, 7, 5, 4);
    static readonly Umkehrtouren.Fall[] Hoch = { H("Matterhorn Nordwand Schmid", "massiv_07_matterhorn", "ROUTE_MATTERHORN_NORTH_FACE_SCHMID_ROUTE"), H("Mont Blanc Peuterey Integral", "massiv_05_mont_blanc", "ROUTE_MONT_BLANC_PEUTEREY_INTEGRAL") };

    public static void Spur(string name, int stufe, int anzahl, int nr)
    {
        var f = Umkehrtouren.Alle.First(x => x.Tour.Name.Contains(name));
        foreach (bool sp in new[] { true, false }) { Console.WriteLine(sp ? "--- einer ist der Spieler" : "--- keiner ist der Spieler"); var e = Eine(f, nr, stufe, anzahl, sp, Spielweise.Ueberspringen, Console.Out); Console.WriteLine($"ENDE oben {e.Oben} Tote {e.Tote} Stunden {e.Stunden:0.0} {e.Stand}"); }
    }

    public static void Brille(int zahl)
    {
        BrillenWeg = true;
        foreach (var f in Hoch.Concat(Umkehrtouren.Alle.Where(x => x.Tour.Name.Contains("Eiger"))))
        {
            Array.Clear(Blind); Array.Clear(Gewarnt); var fehler = 0;
            Parallel.For(0, zahl, new ParallelOptions { MaxDegreeOfParallelism = 2 }, i => { try { Eine(f, i, f.Passend, 2, true, Spielweise.Ueberspringen); Eine(f, i, f.Passend, 2, false, Spielweise.Ueberspringen); } catch { Interlocked.Increment(ref fehler); } });
            Console.WriteLine($"{f.Tour.Name}: erste Figur ohne Brille, {zahl} Touren je Seite, {fehler} Fehler. Als Spieler schneeblind {Blind[0]} (Warnsatz in {Gewarnt[0]}), als anderer schneeblind {Blind[1]}");
        }
    }

    public static void Lauf(int zahl, string nur, Spielweise weise)
    {
        var faelle = Umkehrtouren.Alle.Concat(Umkehrtouren.Patagonien).Concat(Hoch).Where(f => (nur.Length == 0 ? Umkehrtouren.Alle.Contains(f) : f.Tour.Name.Contains(nur))).ToArray();
        foreach (var f in faelle)
            foreach (var (stufe, anzahl) in new[] { (f.Passend, 2), (f.Schwach, 2), (f.Passend, 3) })
            {
                var a = new Ende[zahl]; var b = new Ende[zahl]; var fehler = new List<string>();
                Parallel.For(0, zahl, new ParallelOptions { MaxDegreeOfParallelism = 2 }, i => { try { a[i] = Eine(f, i, stufe, anzahl, true, weise); b[i] = Eine(f, i, stufe, anzahl, false, weise); } catch (Exception e) { lock (fehler) fehler.Add($"nr {i}: {e.Message}"); } });
                var paare = Enumerable.Range(0, zahl).Where(i => a[i] is not null && b[i] is not null).ToArray();
                string Z(Ende[] l) => $"oben {paare.Count(i => l[i].Oben),3}, Tote {paare.Sum(i => l[i].Tote),3}, Stunden Mittel {paare.Average(i => l[i].Stunden),6:0.0}, Biwaks {paare.Sum(i => l[i].Biwaks),3}";
                var anders = paare.Where(i => a[i].Ereignisse != b[i].Ereignisse).ToArray();
                Console.WriteLine($"== {f.Tour.Name}, Stufe {stufe}, {anzahl} Leute, {weise}, {paare.Length} Paare, {fehler.Count} Fehler");
                Console.WriteLine($"   Spieler : {Z(a)}, Fragen {paare.Sum(i => a[i].Fragen)}, Notfragen {paare.Sum(i => a[i].Notfragen)}");
                Console.WriteLine($"   anderer : {Z(b)}");
                Console.WriteLine($"   verschiedener Ablauf in {anders.Length}, davon anderer Ausgang (oben/Tote) {paare.Count(i => a[i].Oben != b[i].Oben || a[i].Tote != b[i].Tote)}; erste: {string.Join(",", anders.Take(8))}");
                foreach (var z in fehler.Take(3)) Console.WriteLine("   " + z);
            }
    }
}
