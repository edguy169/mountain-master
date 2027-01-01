using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
namespace Pruef;

// Gezielt Partner, Freund, Mentor, Leiter, Mitfahrer sterben lassen, dann pruefen, ob sie wieder auftauchen (Post, Fragen, Vorschlaege, Fahrten).
public static class Tote
{
    public static void Lauf()
    {
        var funde = new SortedDictionary<string, (int, string)>(); var arten = new SortedDictionary<string, int>(); var uhr = System.Diagnostics.Stopwatch.StartNew();
        void Fund(string w, string d) { var a = funde.GetValueOrDefault(w); funde[w] = (a.Item1 + 1, a.Item2 ?? d); }
        string[] leben = { "familie", "profi", "leiter", "reich" };
        for (long saat = Start.Zahl("--ab", 1); saat < Start.Zahl("--ab", 1) + Start.Zahl("--zahl", 4) && uhr.Elapsed.TotalMinutes < 8.5; saat++)
        {
            var l = leben[saat % 4]; var k = Bau.Neu(saat, 120, l); var r = new Random((int)saat); var tot = new Dictionary<int, (DateOnly Tag, string Wer)>(); var gesehen = new HashSet<string>(); var p = new Pruefer(k, saat);
            try
            {
                for (int w = 0; w < Start.Zahl("--wochen", 250) && k.SpielerLebt && uhr.Elapsed.TotalMinutes < 8.5; w++)
                {
                    Affe.Woche(k, r, l); if (!k.SpielerLebt) break;
                    if (w % 5 == 4)
                    {
                        int ich = k.Spieler; var kand = new List<(int, string)>();
                        int pa = k.Beziehungen.PartnerNummer(ich); if (pa > 0) kand.Add((pa, "partner"));
                        foreach (var x in k.Beziehungen.Freunde(ich).Take(2)) kand.Add((x, "freund"));
                        foreach (var x in k.Beziehungen.Mentoren(ich).Take(1)) kand.Add((x, "mentor"));
                        foreach (var f in k.Fahrten.Von(ich).Where(f => f.Leiter != ich).Take(2)) kand.Add((f.Leiter, "leiter"));
                        foreach (var f in k.Fahrten.Von(ich).Take(2)) foreach (var x in f.Leute.Where(x => x != ich).Take(1)) kand.Add((x, "mitfahrer"));
                        kand = kand.Where(c => c.Item1 > 0 && k.Bestand.Lebt(c.Item1)).ToList();
                        if (kand.Count > 0) { var (x, art) = kand[r.Next(kand.Count)]; k.Leute.Stirbt(x, r.Next(2) == 0 ? Todesart.Krankheit : Todesart.Verschollen); tot[x] = (k.Heute, art); arten[art] = arten.GetValueOrDefault(art) + 1; }
                    }
                    for (int t = 0; t < 7; t++)
                    {
                        var vor = k.Heute; k.Weiter(1); if (k.Heute == vor) continue; p.Tag(); if (!k.SpielerLebt) break;
                        foreach (var q in k.Fragen.Offen) if (tot.TryGetValue(q.Von, out var d) && gesehen.Add("q" + q.Nr)) Fund($"Frage VON einem Toten: {q.Art} ({d.Wer})", $"saat {saat} {k.Heute:yyyy-MM-dd} tot seit {d.Tag:yyyy-MM-dd} nr {q.Von}");
                        foreach (var n in k.Ruhm.Post) if (tot.TryGetValue(n.VonWem, out var d) && n.Tag > d.Tag.AddDays(30) && gesehen.Add("p" + n.Nr)) Fund($"Post von einem Toten: {n.Art} ({d.Wer})", $"saat {saat} {n.Tag:yyyy-MM-dd} tot seit {d.Tag:yyyy-MM-dd} {n.Text}");
                        if (k.Heute.Day == 15) { int ich = k.Spieler; foreach (var (x, d) in tot) { if (k.Beziehungen.PartnerNummer(ich) == x) Fund($"Toter ist noch Partner ({d.Wer})", $"saat {saat}"); foreach (var m in k.Beziehungen.Mentoren(ich)) if (m == x && gesehen.Add("m" + x)) Fund($"Toter bleibt in Mentoren ({d.Wer})", $"saat {saat} {k.Heute:yyyy-MM-dd}"); foreach (var m in k.Beziehungen.Freunde(ich)) if (m == x && gesehen.Add("f" + x)) Fund($"Toter bleibt in Freunde ({d.Wer})", $"saat {saat}"); foreach (var m in k.Beziehungen.Rivalen(ich)) if (m == x && gesehen.Add("r" + x)) Fund($"Toter bleibt Rivale ({d.Wer})", $"saat {saat}"); foreach (var m in k.Beziehungen.Schuetzlinge(ich)) if (m == x && gesehen.Add("s" + x)) Fund($"Toter bleibt Schuetzling ({d.Wer})", $"saat {saat}"); } }
                    }
                }
            }
            catch (Exception e) { Affe.Fehler("tote saat " + saat, e); }
            Console.WriteLine($"saat {saat} bis {k.Heute:yyyy-MM-dd} tote {tot.Count}");
        }
        Console.WriteLine("ARTEN " + string.Join(", ", arten.Select(x => x.Key + "=" + x.Value)));
        foreach (var (w, (n, d)) in funde) Console.WriteLine($"{n,4}x {w} | {d}");
        Pruefer.Ausgabe();
        foreach (var (w, (n, d)) in Affe.Abstuerze) Console.WriteLine($"{n}x ABSTURZ {w}");
    }
}
