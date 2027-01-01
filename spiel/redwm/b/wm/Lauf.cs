// Was die eigene Figur (oder dieselbe Figur als anderer) nach und nach tut.
using MountainMaster.Kern.Karriere;
public static class Lauf
{
    public static void Zeige(int leute, long saat, int jahre, Art art)
    {
        var (k, ich) = Gleich.Welt(art, leute, saat);
        var fragen = new Dictionary<string, int>(); var gesehen = new Dictionary<int, string>();
        for (var t = new DateOnly(1963, 1, 2); t <= new DateOnly(1963 + jahre, 1, 1); t = t.AddDays(1))
        {
            Gleich.Bis(k, t, fragen);
            foreach (var f in k.Fahrten.Von(ich).ToArray()) { string s = $"{f.Art} {f.Ziel.Replace("OBJ_", "")} {f.Route} Leiter {(f.Leiter == ich ? "ich" : f.Leiter.ToString())} Leute {f.Leute.Count} ab {f.Abreise:yy-MM-dd} von {f.Von}: {f.Stand}"; if (!gesehen.TryGetValue(f.Nr, out var a) || a != s) { Console.WriteLine($"{t:yy-MM-dd} F{f.Nr} {s}"); gesehen[f.Nr] = s; } }
        }
        Console.WriteLine($"Figur {k.Bestand[ich].Name} {k.Bestand[ich].Kletterer.Land}, Ansehen {k.Ruhm.Ansehen(ich):0.0}, Beruf {k.Geld.Beruf(ich)}, Konto {k.Geld.Konto(ich):0}");
        foreach (var x in k.Ruhm.TourenVon(ich)) Console.WriteLine($"  Tour {x.Tag:yy-MM-dd} {x.Ziel.Replace("OBJ_", "")} {x.Route} {x.Ausgang} Oben {x.Oben.Contains(ich)} Art {x.Art} Exp {x.Expedition}");
        Console.WriteLine($"Bedeutung {k.Planung.Bedeutung(ich)}, Ziele {k.Planung.Ziele(ich).Count}, Jahresplan {k.Planung.Jahresplan(ich).Count}, Vorschläge {k.Planung.Vorschlaege(ich).Count}, kann klettern {k.Leute.KannKlettern(ich)}, Vorgemerkt {string.Join(" ", k.Vormerkliste.Fuer(ich).Select(v => v.Art + "@" + v.Tag.ToString("yy-MM-dd")))}");
        Console.WriteLine("Fragen: " + string.Join(", ", fragen.Select(f => $"{f.Key} {f.Value}")));
    }
}
