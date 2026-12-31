using System.Text;
using MountainMaster.Kern;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Welt;
using MountainMaster.Tests;
using MountainMaster.Tests.Bewegung;
using MountainMaster.Tests.Entscheiden;

Console.OutputEncoding = Encoding.UTF8;
#if STELLEN
foreach (var x in (Environment.GetEnvironmentVariable("AUS") ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries)) if (x == "alle") for (int i = 1; i < 200; i++) MountainMaster.Kern.__S.Aus.Add(i); else MountainMaster.Kern.__S.Aus.Add(int.Parse(x));
AppDomain.CurrentDomain.ProcessExit += (_, _) => { if (Environment.GetEnvironmentVariable("STELLEN_AUS") is { } f) File.WriteAllText(f, string.Join("\n", MountainMaster.Kern.__S.Wahr.Select((n, i) => $"{i}\t{n}").Where(z => !z.EndsWith("\t0")))); };
#endif
switch (args[0])
{
    case "tour": TourGleich.Lauf(int.Parse(args[1]), args.Length > 2 ? args[2] : "", args.Length > 3 ? (Spielweise)int.Parse(args[3]) : Spielweise.Ueberspringen); break;
    case "spur": TourGleich.Spur(args[1], int.Parse(args[2]), int.Parse(args[3]), int.Parse(args[4])); break;
    case "brille": TourGleich.Brille(int.Parse(args[1])); break;
    default: return Weitere.Lauf(args);
}
return 0;
