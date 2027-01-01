using System.Diagnostics;
using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Tests.Karriere;

int Z(int i, int d) => args.Length > i ? int.Parse(args[i]) : d;
switch (args[0])
{
    case "leben": Leben.Lauf(Z(1, 150), Z(2, 1), Z(3, 5), Enum.Parse<Art>(args.Length > 4 ? args[4] : "Spieler")); break;
    case "lauf": Lauf.Zeige(Z(1, 150), Z(2, 1), Z(3, 3), Enum.Parse<Art>(args[4])); break;
    case "geld": Geldlauf.Zeige(Z(1, 150), Z(2, 1), Z(3, 3), Enum.Parse<Art>(args[4])); break;
    case "viele": Viele.Lauf(Z(1, 150), Z(2, 1), Z(3, 4), Z(4, 10)); break;
    case "kili": Kili.Zeige(Z(1, 150), Z(2, 1), Z(3, 1995)); break;
    case "kredit": Kreditprobe.Zeige(Z(1, 150), Z(2, 1)); break;
    case "erwischt": Erwischtprobe.Zeige(Z(1, 150), Z(2, 1)); break;
    case "lang": Lang.Lauf(Z(1, 200), Z(2, 1), Z(3, 2000)); break;
  case "laden": Laden.Zeige(Z(1, 150), Z(2, 1), Z(3, 1968), Z(4, 5)); break;
  case "leer": Leer.Zeige(Z(1, 150), Z(2, 1), Z(3, 1964)); break;
  case "mitbringen": Mitbringen.Zeige(Z(1, 150), Z(2, 1)); break;
  case "grund": Grund.Zeige(Z(1, 150), Z(2, 1)); break;
  case "lawine": Lawine.Lauf(Z(1, 200), Z(2, 1), Z(3, 1970)); break;
  case "drittel": Drittel.Lauf(Z(1, 200), Z(2, 1), Z(3, 1975)); break;
    case "zufall": Zufallsspiel.Lauf(Z(1, 150), Z(2, 1), Z(3, 1985), args.Length > 4); break;
    case "welt":
    {
        var k = Weltprobe.Neu(Z(1, 300), Z(2, 1), mitSpieler: true);
        var uhr = Stopwatch.StartNew();
        for (int j = 1963; j < 1963 + Z(3, 5); j++) { Weltprobe.Laufe(k, new DateOnly(j + 1, 1, 1)); Console.WriteLine($"{j + 1}: {uhr.Elapsed.TotalSeconds:0.0}s, Lebende {k.Bestand.AnzahlLebende}, Spieler lebt {k.SpielerLebt}, Konto {(k.SpielerLebt ? k.Geld.Konto(k.Spieler) : 0):0}"); }
        break;
    }
    // vergleich <artA> <artB> <leute> <saat> <jahre>: monatlich dieselbe Figur vergleichen, je Feld der erste Unterschied
    case "vergleich":
    {
        var a = Enum.Parse<Art>(args[1]); var b = Enum.Parse<Art>(args[2]); int leute = Z(3, 150), saat = Z(4, 1), jahre = Z(5, 5);
        var (ka, xa) = Gleich.Welt(a, leute, saat); var (kb, xb) = Gleich.Welt(b, leute, saat);
        var erst = new Dictionary<string, string>(); var fragen = new Dictionary<string, int>();
        for (var t = new DateOnly(1963, 1, 2); t <= new DateOnly(1963 + jahre, 1, 1); t = t.AddDays(t.Day == 2 && t.Month == 1 && t.Year == 1963 ? 30 : 0).AddMonths(1))
        {
            Gleich.Bis(ka, t, fragen); Gleich.Bis(kb, t, fragen);
            var va = Gleich.Blick(ka, xa); var vb = Gleich.Blick(kb, xb);
            for (int i = 0; i < va.Count; i++) if (va[i].Wert != vb[i].Wert && !erst.ContainsKey(va[i].Feld)) erst[va[i].Feld] = $"{t:yyyy-MM}: {a} = {Anfang(va[i].Wert, vb[i].Wert)} | {b} = {Anfang(vb[i].Wert, va[i].Wert)}";
        }
        Console.WriteLine($"Saat {saat}, {leute} Leute, {jahre} Jahre, Figur {ka.Bestand[xa].Name}");
        foreach (var e in erst.OrderBy(x => x.Value)) Console.WriteLine($"  {e.Key}: {e.Value}");
        Console.WriteLine("  Ende " + a + ": " + string.Join(", ", Gleich.Blick(ka, xa).Where(w => w.Feld is "lebt" or "Konto" or "Beruf" or "Ansehen" or "Partner" or "Kinder").Select(w => w.Feld + " " + w.Wert)) + $", Touren {ka.Ruhm.TourenVon(xa).Count}");
        Console.WriteLine("  Ende " + b + ": " + string.Join(", ", Gleich.Blick(kb, xb).Where(w => w.Feld is "lebt" or "Konto" or "Beruf" or "Ansehen" or "Partner" or "Kinder").Select(w => w.Feld + " " + w.Wert)) + $", Touren {kb.Ruhm.TourenVon(xb).Count}");
        if (fragen.Count > 0) Console.WriteLine("  Fragen: " + string.Join(", ", fragen.OrderByDescending(f => f.Value).Select(f => $"{f.Key} {f.Value}")));
        break;
    }
}
static string Anfang(string s, string o) { if (s.Length <= 60) return s; int i = 0; while (i < s.Length && i < o.Length && s[i] == o[i]) i++; int v = Math.Max(0, i - 20); return "…" + s.Substring(v, Math.Min(70, s.Length - v)); }
