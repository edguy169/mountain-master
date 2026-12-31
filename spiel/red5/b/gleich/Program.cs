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
    case "abspur": AbGleich.Spur(args[1], int.Parse(args[2]), int.Parse(args[3]), int.Parse(args[4])); break;
    case "abbrille": AbGleich.Brille(int.Parse(args[1])); break;
    case "expbrille": ExpGleich.Brille(int.Parse(args[1])); break;
    case "abzeit": AbGleich.Zeiten(int.Parse(args[1]), int.Parse(args[2])); break;
    case "tourzeit": TourGleich.Zeiten(int.Parse(args[1]), args.Length > 2 ? args[2] : "", args.Length > 3 ? int.Parse(args[3]) : -1); break;
    case "expdauer": ExpGleich.Dauer(int.Parse(args[1])); break;
    case "teamspur": TeamReihe.Spur(int.Parse(args[1]), args[2], int.Parse(args[3]), int.Parse(args[4])); break;
    case "teamzahl": TeamReihe.Zahl(int.Parse(args[1]), args[2], int.Parse(args[3])); break;
    case "teamspiel": TeamReihe.Spiel(int.Parse(args[1]), args[2], int.Parse(args[3]), int.Parse(args[4])); break;
    case "teamspieler": TeamReihe.Spieler(int.Parse(args[1]), args[2], args.Length > 3 ? double.Parse(args[3], System.Globalization.CultureInfo.InvariantCulture) : 0); break;
    case "teammenue": TeamReihe.Menue(int.Parse(args[1]), args[2]); break;
    case "teamreihe": TeamReihe.Lauf(int.Parse(args[1]), args[2], int.Parse(args[3])); break;
    case "tourreihe": TourGleich.Reihe(int.Parse(args[1])); break;
    case "expreihe": ExpGleich.Reihe(int.Parse(args[1]), int.Parse(args[2])); break;
    case "abreihe": AbGleich.Reihe(int.Parse(args[1]), int.Parse(args[2])); break;
    case "wahlen": Wahlen.Lauf(int.Parse(args[1])); break;
    case "tourwahlen": Tourwahlen.Lauf(int.Parse(args[1])); break;
    case "weisen": Weisen.Lauf(int.Parse(args[1])); break;
    case "expwahlen": Expwahlen.Lauf(int.Parse(args[1])); break;
    case "weisespur": WeiseSpur.Lauf(args[1], int.Parse(args[2])); break;
    case "abent": AbGleich.Lauf(int.Parse(args[1]), int.Parse(args[2]), args.Length > 3 ? args[3] : ""); break;
    case "exp": ExpGleich.Lauf(int.Parse(args[1]), int.Parse(args[2]), int.Parse(args[3])); break;
    case "expspur": { var f = new (int Kl, int Tr, int Ko, bool Fl)[] { (12, 20, 8, true), (8, 4, 6, true), (4, 0, 8, false), (8, 0, 7, true) }[int.Parse(args[1])]; var sp = new StringWriter(); var r = ExpGleich.Eine(null, int.Parse(args[2]), f.Kl, f.Tr, f.Ko, f.Fl, int.Parse(args[3]), sp); Console.Write(sp); Console.WriteLine($"Ende: oben {r.ObenZahl}, Tote {r.Tote}, Stand {r.Stand}, {r.Spur.Split('|')[0]}"); break; }
    case "expdiff": { var f = new (int Kl, int Tr, int Ko, bool Fl)[] { (12, 20, 8, true), (8, 4, 6, true), (4, 0, 8, false), (8, 0, 7, true) }[int.Parse(args[1])]; foreach (int nr in args[3].Split(',').Select(int.Parse)) { var a = ExpGleich.Eine(null, nr, f.Kl, f.Tr, f.Ko, f.Fl, -1); var b = ExpGleich.Eine(null, nr, f.Kl, f.Tr, f.Ko, f.Fl, int.Parse(args[2])); var x = a.Spur.Split(' '); var y = b.Spur.Split(' '); int d = 0; while (d < Math.Min(x.Length, y.Length) && x[d] == y[d]) d++; if (a.Spur != b.Spur) Console.WriteLine($"nr {nr}: erster Unterschied {(d < x.Length ? x[d] : "-")} gegen {(d < y.Length ? y[d] : "-")} | oben {a.ObenZahl}/{b.ObenZahl} tot {a.Tote}/{b.Tote}"); } break; }
    case "expdoppelt": ExpGleich.Doppelt(int.Parse(args[1])); break;
    default: return Weitere.Lauf(args);
}
return 0;
