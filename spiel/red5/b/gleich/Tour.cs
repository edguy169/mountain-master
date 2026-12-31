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
    public static bool BrillenWeg, Umgedreht; public static int Meldungszahl, Rueckwaerts, TourenMitRueck, Rueck1, Touren1; public static HashSet<string> Ohne = new(); public static Dictionary<string, (int Zahl, double Max, string Beispiel)> Arten = new(); public static long[] Blind = new long[2], Gewarnt = new long[2];
    public static Ende Eine(Umkehrtouren.Fall f, int nr, int stufe, int anzahl, bool spieler, Spielweise weise, TextWriter spur = null)
    {
        var t = f.Tour; var welt = BewegungHilfe.Welt(t.Gegend, t.Jahr, 7000 + nr); var w = new Zufall($"gleich|{t.Name}|{nr}|{stufe}"); var u = Unterwegs.Baue(MountainMaster.Tests.Welt.JahrTests.Daten, welt); var g = welt.Gelaende;
        var leute = Umkehrtouren.Leute(f, welt, stufe, w, anzahl); var r = BewegungHilfe.Regeln;
        if (Umgedreht) Array.Reverse(leute);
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
            if (tour.Frage is { } q) { fragen++; spur?.WriteLine($"  FRAGE {q.Lage} rat {q.Rat.Nr}"); int um = -1; if (Environment.GetEnvironmentVariable("UMKEHR") == "1" && q.Lage == Lagenart.Umkehrzeit) for (int k = 0; k < q.Moeglich.Count; k++) if (q.Moeglich[k].Art == Was.Umkehren) um = k; tour.Antworte(um >= 0 ? um : q.Rat.Nr); }
            else if (tour.Notfrage is { } nf) { not++; spur?.WriteLine($"  NOTFRAGE rat {nf.Rat}"); tour.AntworteNotfall(nf.Rat); }
            else if (!tour.Schritt()) { if (tour.Frage is null && tour.Notfrage is null) break; }
            for (; gemeldet < tour.Ereignisse.Count; gemeldet++) { var e = tour.Ereignisse[gemeldet]; erg.Add(e.Kennung); spur?.WriteLine($"{e.Tag:dd.MM.} {e.Uhr,5:0.0} {g.Z[e.Feld],5:0} m {e.Kennung,-26} {string.Join(",", e.Beteiligte)}"); }
        }
        Nachher?.Invoke(leute[0], gr, g);
        { int rueck = 0; DateTime vor = new DateTime(1800, 1, 1); string vorK = ""; foreach (var e in tour.Ereignisse) { if (e.Tag.Year < 1900) { if (Ohne.Add(e.Kennung)) Console.WriteLine($"OHNE ZEIT {e.Kennung} Tag {e.Tag:yyyy-MM-dd} Uhr {e.Uhr}"); continue; } if (!(e.Uhr > -1000 && e.Uhr < 1000)) { if (Ohne.Add(e.Kennung)) Console.WriteLine($"OHNE ZEIT {e.Kennung} Tag {e.Tag:yyyy-MM-dd} Uhr {e.Uhr}"); continue; } var um = e.Tag.ToDateTime(TimeOnly.MinValue).AddHours(e.Uhr); Meldungszahl++; if (um < vor.AddMinutes(-1)) { rueck++; var key = vorK + " > " + e.Kennung; var w0 = Arten.GetValueOrDefault(key); Arten[key] = (w0.Zahl + 1, Math.Max(w0.Max, (vor - um).TotalHours), w0.Beispiel ?? $"{f.Tour.Name} Saat {nr} Stufe {stufe} Leute {anzahl}: {vor:dd.MM. HH:mm} dann {um:dd.MM. HH:mm}"); } vor = um; vorK = e.Kennung; } Rueckwaerts += rueck; if (rueck > 0) TourenMitRueck++; if (rueck > 0 && tour.Gruppen.Count == 1) { Rueck1 += rueck; Touren1++; } if (Environment.GetEnvironmentVariable("ZEIGE") == $"{nr}|{stufe}|{anzahl}|{f.Tour.Name}" && !Umgedreht) foreach (var e in tour.Ereignisse) Console.WriteLine($"    {e.Tag:dd.MM.} {e.Uhr,5:0.00} {e.Kennung} {string.Join(",", e.Beteiligte)}"); }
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

    // Die angezeigte Zeit bis zum Ziel (wie Szenenfolge.BisZiel) gegen die Zeit, bis wirklich einer oben ist
    public static void Zeiten(int zahl, string nur = "", int nurNr = -1)
    {
        var alle = new List<double>();
        foreach (var f in Umkehrtouren.Alle.Concat(Hoch).Where(f => f.Tour.Name.Contains(nur)))
        {
            var q = new List<double>(); var roh = ""; int fehler = 0, umkehr = 0, touren = 0;
            foreach (var (stufe, anzahl) in new[] { (f.Passend, 2), (f.Passend, 3) })
                for (int nr = 0; nr < zahl; nr++)
                {
                    if (nurNr >= 0 && (nr != nurNr || anzahl != 2)) continue;
                    try
                    {
                        var t = f.Tour; var welt = BewegungHilfe.Welt(t.Gegend, t.Jahr, 7000 + nr); var w = new Zufall($"gleich|{t.Name}|{nr}|{stufe}"); var u = Unterwegs.Baue(MountainMaster.Tests.Welt.JahrTests.Daten, welt); var g = welt.Gelaende;
                        var leute = Umkehrtouren.Leute(f, welt, stufe, w, anzahl); leute[0] = AlsSpieler(leute[0], true);
                        var tag = new DateOnly(t.Jahr, t.Monate.Von, 1).AddDays((int)(w.Random() * (new DateOnly(t.Jahr, t.Monate.Bis, 28).DayNumber - new DateOnly(t.Jahr, t.Monate.Von, 1).DayNumber))); var ziel = g.Route(t.Auf)!;
                        while (!Wetter.GuterTag(welt.Wetter.Tag(welt.Zone, g.Z[ziel.Felder[^1]], tag))) tag = tag.AddDays(1);
                        var v = new Vorausschau(u, KoerperHilfe.Regeln, new Lagerregeln(MountainMaster.Tests.Welt.JahrTests.Daten["lager"]), new Entscheidungsregeln(MountainMaster.Tests.Welt.JahrTests.Daten["entscheiden_am_berg"]));
                        var tour = new Bergtour(v, Umkehrtouren.E.Value, Umkehrtouren.G.Value, Umkehrtouren.L.Value, new Tourverlauf { Gegend = t.Gegend, Beginn = tag, BeginnUhr = t.Start, Ausgangspunkt = ziel.Felder[0], Ziellinie = t.Auf }, new Zufall($"tour|{t.Name}|{nr}|{stufe}"));
                        tour.Spielweise = Spielweise.Selbst;
                        var gr = new Berggruppe { Auf = Weg.Auf(g, ziel, BewegungHilfe.Regeln, false, welt.Jahr.Steht), Ab = Weg.Auf(g, g.Route(t.Ab)!, BewegungHilfe.Regeln, true, welt.Jahr.Steht), Beginn = tag.ToDateTime(TimeOnly.MinValue).AddHours(t.Start), Nachziehen = t.Wand };
                        gr.Leute.AddRange(leute); tour.Beginne(gr); var gefragt = new List<(double Std, DateTime Um)>(); DateTime? oben = null; int n = 0, gem = 0;
                        while (true)
                        {
                            if (++n > 40000) throw new Exception("hoert nicht auf");
                            if (tour.Frage is { } fr) { var hin = fr.Moeglich.Where(m => m.ZumZiel && !m.Allein).ToArray(); if (!fr.Gruppe.Abwaerts && hin.Length > 0) { var gl = hin.Where(m => m.Art is not (Was.Biwak or Was.Pause or Was.Warten or Was.Bleiben)).ToArray(); if (nurNr >= 0) { var mm = (gl.Length > 0 ? gl : hin).MinBy(m => m.Stunden); Console.WriteLine($"FRAGE {fr.Gruppe.Jetzt:dd.MM. HH:mm} {fr.Lage}: beste {mm.Art} {mm.Stunden:0.0} h, Naechte {mm.Naechte}, Rat {fr.Moeglich[fr.Rat.Nr].Art}"); } gefragt.Add(((gl.Length > 0 ? gl : hin).Min(m => m.Stunden), fr.Gruppe.Jetzt)); } tour.Antworte(fr.Rat.Nr); }
                            else if (tour.Notfrage is { } nf) tour.AntworteNotfall(nf.Rat);
                            else if (!tour.Schritt()) { if (tour.Frage is null && tour.Notfrage is null) break; }
                            if (nurNr >= 0) { for (; gem < tour.Ereignisse.Count; gem++) { var e = tour.Ereignisse[gem]; Console.WriteLine($"{e.Tag:dd.MM.} {e.Uhr,5:0.0} {e.Kennung}"); } }
                            if (oben is null && tour.Gruppen.Any(x => x.WarOben)) oben = tour.Gruppen.Where(x => x.WarOben).Min(x => x.ObenUm);
                        }
                        touren++; if (oben is null) { if (gefragt.Count > 0) umkehr++; continue; }
                        foreach (var (std, um) in gefragt) if (std > .5 && um < oben) { double echt = (oben.Value - um).TotalHours; q.Add(echt / std); alle.Add(echt / std); if (roh.Length == 0) roh = $"Beispiel Saat {nr} Stufe {stufe} Leute {anzahl}: angezeigt {std:0.0} h, echt {echt:0.0} h"; }
                    }
                    catch (Exception ex) { if (fehler++ == 0) Console.WriteLine($"FEHLER {ex.GetType().Name} {ex.Message}"); }
                }
            q.Sort(); Console.WriteLine($"{f.Tour.Name}: Touren {touren}, ohne Gipfel {umkehr}, Fragen {q.Count}" + (q.Count > 0 ? $", echt/angezeigt Mitte {q[q.Count / 2]:0.00}, ein Zehntel unter {q[q.Count / 10]:0.00}, ein Zehntel über {q[q.Count * 9 / 10]:0.00}; {roh}" : "") + (fehler > 0 ? $", Fehler {fehler}" : "")); Console.Out.Flush();
        }
        alle.Sort(); Console.WriteLine($"GESAMT: {alle.Count} Fragen, Mitte {alle[alle.Count / 2]:0.00}, ein Zehntel unter {alle[alle.Count / 10]:0.00}, ein Zehntel über {alle[alle.Count * 9 / 10]:0.00}");
    }
    public static void Reihe(int zahl)
    {
        var s = new double[2, 4]; int n = 0;
        foreach (var f in Umkehrtouren.Alle.Concat(Hoch).Where(f => Environment.GetEnvironmentVariable("NUR") is not { } nur || f.Tour.Name.Contains(nur)))
        {
            var z = new double[2, 4];
            foreach (var (stufe, anzahl) in new[] { (f.Passend, 2), (f.Passend, 3), (f.Schwach, 2) })
                for (int nr = 0; nr < zahl; nr++)
                {
                    try
                    {
                        var e = new Ende[2]; for (int i = 0; i < 2; i++) { Umgedreht = i == 1; e[i] = Eine(f, nr, stufe, anzahl, false, Spielweise.Ueberspringen); }
                        for (int i = 0; i < 2; i++) { z[i, 0] += e[i].Oben ? 1 : 0; z[i, 1] += e[i].Tote; z[i, 2] += e[i].Stunden; z[i, 3] += e[0].Ereignisse == e[i].Ereignisse ? 1 : 0; }
                        n++;
                    }
                    catch (Exception ex) { Console.WriteLine($"FEHLER {f.Tour.Name} {nr} {ex.GetType().Name} {ex.Message}"); }
                    finally { Umgedreht = false; }
                }
            for (int i = 0; i < 2; i++) for (int j = 0; j < 4; j++) s[i, j] += z[i, j];
            Console.WriteLine($"{f.Tour.Name}: oben {z[0, 0]}/{z[1, 0]}, Tote {z[0, 1]}/{z[1, 1]}, Stunden {z[0, 2]:0}/{z[1, 2]:0}, gleicher Verlauf {z[1, 3]}"); Console.Out.Flush();
        }
        foreach (var p in Arten.OrderByDescending(p => p.Value.Zahl).Take(12)) Console.WriteLine($"  {p.Key}: {p.Value.Zahl} mal, bis {p.Value.Max:0.0} h, z. B. {p.Value.Beispiel}");
        Console.WriteLine($"Meldungen {Meldungszahl}, davon mit früherer Uhrzeit als die davor {Rueckwaerts}, Touren damit {TourenMitRueck} (davon mit nur einer Gruppe: {Rueck1} Meldungen in {Touren1} Touren)");
        Console.WriteLine($"GESAMT {n} Paare: oben {s[0, 0]}/{s[1, 0]}, Tote {s[0, 1]}/{s[1, 1]}, Stunden {s[0, 2]:0}/{s[1, 2]:0}, gleicher Verlauf {s[1, 3]}");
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
