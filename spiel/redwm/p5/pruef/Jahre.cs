using MountainMaster.Tests.Eichen;
namespace Pruef;

// Richtungstest "spätere Jahre": dieselben Leute, dieselbe Route, nur das Jahr anders.
public static class Jahre
{
    public static void Lauf()
    {
        using var haupt = Bergmessung.Haupt(); int zahl = Start.Zahl("--zahl", 2000); int ab = Start.Zahl("--ab", 0);
        if (Start.A.Contains("--art")) { foreach (var name in Start.Opt("--nur", "nordwand7").Split(',')) foreach (var art in Start.Opt("--arten", "waghalsig,gewoehnlich").Split(',')) { var l = Bergmessung.Miss(haupt, Messberge.Alle(name).First() with { Art = art, Route = Start.Opt("--route") ?? Messberge.Alle(name).First().Route }, zahl, 50, ab); var los = l.Where(t => t.Los).ToArray(); int leute = los.Sum(t => t.Leute), alle = los.Sum(t => t.Leute + t.Traeger), tot = los.Sum(t => t.Tote.Count); Console.WriteLine($"ART {name} {art,-12} touren {l.Length} ab {ab} leute oben {100.0 * los.Sum(t => t.LeuteOben) / leute:0.0} tote {100.0 * tot / alle:0.00} ({tot} von {alle}) stunden {los.Average(t => t.Ganz):0.0} auf {los.Where(t => t.Oben).Select(t => t.Auf).DefaultIfEmpty().Average():0.0} " + string.Join(", ", los.SelectMany(t => t.Tote).GroupBy(t => t.Woran + (t.Hinunter ? " ab" : " auf")).OrderByDescending(g => g.Count()).Take(6).Select(g => $"{g.Key} {100.0 * g.Count() / alle:0.00}"))); GC.Collect(); } return; }
        foreach (var name in Start.Opt("--nur", "nordwand7").Split(','))
        {
            var b0 = Messberge.Alle(name).First();
            foreach (var j in Start.Opt("--jahre", "1965,1978,1995,2015").Split(',').Select(int.Parse))
            {
                var l = Bergmessung.Miss(haupt, b0 with { Jahr = j }, zahl); var los = l.Where(t => t.Los).ToArray(); int leute = los.Sum(t => t.Leute), alle = los.Sum(t => t.Leute + t.Traeger); int tot = los.Sum(t => t.Tote.Count);
                Console.WriteLine($"JAHR {name,-10} {j} los {100.0 * los.Length / l.Length,3:0} oben {100.0 * los.Count(t => t.Oben) / Math.Max(1, los.Length),3:0} leute {100.0 * los.Sum(t => t.LeuteOben) / Math.Max(1, leute),3:0} tote {100.0 * tot / Math.Max(1, alle),6:0.00} ({tot} von {alle})  {string.Join(" ", los.SelectMany(t => t.Tote).GroupBy(t => t.Woran).OrderByDescending(g => g.Count()).Take(3).Select(g => g.Key + " " + g.Count()))}"); GC.Collect();
            }
        }
    }
}
