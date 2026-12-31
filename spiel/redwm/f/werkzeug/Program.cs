using System.Diagnostics;
using Redwm;

switch (args[0])
{
    case "spiele": Befehle.Spiele(int.Parse(args[1]), int.Parse(args[2]), int.Parse(args[3]), int.Parse(args[4])); break;
    default: Befehle.Weitere(args); break;
}

namespace Redwm
{
    public static partial class Befehle
    {
        /// <summary>spiele ab sekunden leute bisJahr: Karrieren mit dem Zufallsspieler, zählt Aktionen und Fehler.</summary>
        public static void Spiele(int ab, int sekunden, int leute, int jahr)
        {
            var uhr = Stopwatch.StartNew(); var gemacht = new SortedDictionary<string, int>(); var ging = new SortedDictionary<string, int>(); var fehler = new SortedDictionary<string, string>(); int spiele = 0, jahre = 0;
            for (int s = ab; uhr.Elapsed.TotalSeconds < sekunden; s++)
            {
                FragtSeiten.AmBerg = s % 3 == 0;
                Welt w = null;
                try { w = Welt.Neu(s, leute, s % 2 == 0, 18 + s % 6); spiele++; while (w.K.Heute.Year <= jahr && uhr.Elapsed.TotalSeconds < sekunden) w.Bis(new DateOnly(w.K.Heute.Year + 1, 1, 1)); }
                catch (Exception x) { if (w is null) Console.WriteLine("Aufbau: " + x); else w.Melde("abbruch", x); }
                if (w is null) continue;
                jahre += w.K.Heute.Year - 1963;
                foreach (var (a, n) in w.Gemacht) gemacht[a] = gemacht.GetValueOrDefault(a) + n;
                foreach (var (a, n) in w.Ging) ging[a] = ging.GetValueOrDefault(a) + n;
                foreach (var (a, t) in w.Fehler) fehler.TryAdd(a, t);
                Console.WriteLine($"Saat {s} bis {w.K.Heute} leben {w.K.Bestand.AnzahlLebende} ({uhr.Elapsed.TotalSeconds:0} s)");
            }
            Console.WriteLine($"FERTIG {spiele} Karrieren, {jahre} Spieljahre");
            foreach (var (a, n) in gemacht) Console.WriteLine($"  {a}: {ging.GetValueOrDefault(a)} von {n}");
            foreach (var t in fehler.Values) Console.WriteLine("FEHLER " + t);
        }
    }
}
