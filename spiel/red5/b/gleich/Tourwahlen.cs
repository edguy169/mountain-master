// Punkt 1: je eine Wahl vor der Tour umstellen, alles andere gleich. Ändert sich der Lauf?
using System.Reflection;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Leiten;
using MountainMaster.Tests.Entscheiden;

public static class Tourwahlen
{
    static void Setze(object o, string feld, object wert)
    {
        const BindingFlags b = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance;
        if (o.GetType().GetProperty(feld, b) is { CanWrite: true } p) p.SetValue(o, wert); else o.GetType().GetField(feld, b)!.SetValue(o, wert);
    }

    public static void Lauf(int zahl)
    {
        var wahlen = new (string Name, Action<Berggruppe> Tu, Spielweise Weise)[] {
            ("nichts (Gegenprobe)", g => { }, Spielweise.Ueberspringen),
            ("zwei Stunden später los", g => Setze(g, "Beginn", g.Beginn.AddHours(2)), Spielweise.Ueberspringen),
            ("halbes Essen", g => { foreach (var l in g.Leute) l.Rationen *= 0.5; }, Spielweise.Ueberspringen),
            ("Zelt anders", g => Setze(g, "ZeltDabei", !g.Zelt), Spielweise.Ueberspringen),
            ("Säcke nachziehen anders", g => g.Nachziehen = !g.Nachziehen, Spielweise.Ueberspringen),
            ("frei klettern anders", g => Setze(g, "_frei", !g.Frei), Spielweise.Ueberspringen),
            ("Flasche immer am Gipfeltag", g => { foreach (var l in g.Leute) l.Flaschenplan = Flaschenplan.AmGipfeltag; }, Spielweise.Ueberspringen),
            ("Spielweise selbst, Antwort wie geraten", g => { }, Spielweise.Selbst),
        };
        var touren = Umkehrtouren.Alle.ToList(); var zaehl = new int[wahlen.Length]; var wo = new HashSet<string>[wahlen.Length]; for (int i = 0; i < wahlen.Length; i++) wo[i] = new(); var oben = new int[wahlen.Length]; var tot = new int[wahlen.Length]; int n = 0, fehler = 0;
        foreach (var f in touren)
            for (int nr = 0; nr < zahl; nr++)
            {
                TourGleich.Ende basis = null;
                for (int i = 0; i < wahlen.Length; i++)
                {
                    var w = wahlen[i]; TourGleich.Vorher = (_, g, _) => w.Tu(g);
                    try { var e = TourGleich.Eine(f, nr, f.Passend, 2, true, w.Weise); if (i == 0) { basis = e; n++; } oben[i] += e.Oben ? 1 : 0; tot[i] += e.Tote; if (basis != null && (e.Ereignisse != basis.Ereignisse || e.Stunden != basis.Stunden || e.Oben != basis.Oben || e.Tote != basis.Tote)) { zaehl[i]++; wo[i].Add(f.Tour.Name); } }
                    catch (Exception ex) { if (fehler++ < 3) Console.WriteLine($"FEHLER {f.Tour.Name} {nr} {w.Name}: {ex.GetBaseException().Message}"); }
                }
            }
        TourGleich.Vorher = null;
        Console.WriteLine($"{touren.Count} Touren, je {zahl} Saaten, {n} Grundläufe, {fehler} Fehler");
        for (int i = 0; i < wahlen.Length; i++) Console.WriteLine($"  {wahlen[i].Name}: anders in {zaehl[i]} ({wo[i].Count} Touren), oben {oben[i]}, Tote {tot[i]}");
    }
}

public static class Weisen
{
    // Dieselbe Figur, dieselbe Saat: ganz überspringen gegen selbst entscheiden mit der geratenen Antwort
    public static void Lauf(int zahl)
    {
        foreach (var f in Umkehrtouren.Alle)
        {
            int oS = 0, oU = 0, tS = 0, tU = 0, anders = 0, fragen = 0; var bsp = new List<int>();
            for (int nr = 0; nr < zahl; nr++)
            {
                var u = TourGleich.Eine(f, nr, f.Passend, 2, true, Spielweise.Ueberspringen); var s = TourGleich.Eine(f, nr, f.Passend, 2, true, Spielweise.Selbst);
                oU += u.Oben ? 1 : 0; oS += s.Oben ? 1 : 0; tU += u.Tote; tS += s.Tote; fragen += s.Fragen; if (u.Oben != s.Oben) { anders++; if (bsp.Count < 4) bsp.Add(nr); }
            }
            Console.WriteLine($"{f.Tour.Name}: oben überspringen {oU}, selbst {oS} von {zahl}; Tote {tU} / {tS}; anderer Ausgang {anders} (Saaten {string.Join(",", bsp)}); Fragen {fragen}");
        }
    }
}

public static class WeiseSpur
{
    public static void Lauf(string name, int nr)
    {
        var f = Umkehrtouren.Alle.First(x => x.Tour.Name.Contains(name));
        var a = new StringWriter(); var b = new StringWriter();
        var u = TourGleich.Eine(f, nr, f.Passend, 2, true, Spielweise.Ueberspringen, a); var s = TourGleich.Eine(f, nr, f.Passend, 2, true, Spielweise.Selbst, b);
        var x = a.ToString().Split('\n'); var y = b.ToString().Split('\n').Where(z => !z.TrimStart().StartsWith("FRAGE") && !z.TrimStart().StartsWith("NOTFRAGE")).ToArray(); var roh = b.ToString().Split('\n');
        int i = 0; while (i < x.Length && i < y.Length && x[i] == y[i]) i++;
        Console.WriteLine($"überspringen oben {u.Oben} Tote {u.Tote} Std {u.Stunden:0.0}; selbst oben {s.Oben} Tote {s.Tote} Std {s.Stunden:0.0}; erster Unterschied Zeile {i}");
        Console.WriteLine("--- überspringen"); foreach (var z in x.Skip(Math.Max(0, i - 4)).Take(14)) Console.WriteLine(z);
        Console.WriteLine("--- selbst"); int j = i == 0 ? 0 : Array.IndexOf(roh, y[i - 1]); foreach (var z in roh.Skip(Math.Max(0, j - 3)).Take(18)) Console.WriteLine(z);
    }
}

// Punkt 1, Expedition: Flaschen und Träger einzeln umstellen
public static class Expwahlen
{
    public static void Lauf(int zahl)
    {
        int platz = int.TryParse(Environment.GetEnvironmentVariable("PLATZ"), out var pl) ? pl : 1;
        var traeger = (Environment.GetEnvironmentVariable("TRAEGER") ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToArray();
        var v = traeger.Length > 0 ? traeger.Select(x => (Name: $"{x} Träger", Traeger: x, Flaschen: true)).ToArray()
            : new (string Name, int Traeger, bool Flaschen)[] { ("Grundlauf (4 Träger, Flaschen)", 4, true), ("ohne Flaschen", 4, false) };
        var spuren = new string[v.Length, zahl]; var oben = new int[v.Length]; var tot = new int[v.Length]; var tage = new int[v.Length]; var da = new int[v.Length]; var staende = new SortedDictionary<string, int>[v.Length];
        for (int i = 0; i < v.Length; i++)
            for (int nr = 0; nr < zahl; nr++)
            {
                var e = ExpGleich.Eine(null, nr, 8, v[i].Traeger, 7, v[i].Flaschen, platz); if (e is null) continue;
                spuren[i, nr] = e.Spur.Split('|')[1]; da[i]++; if (nr < 1) Console.WriteLine($"  {v[i].Name} {nr}: {e.Spur.Split('|')[0]} Stand {e.Stand} Leute {e.Leute} Tage {e.Tage} oben {e.ObenZahl}"); oben[i] += e.ObenZahl; tot[i] += e.Tote; tage[i] += e.Tage; (staende[i] ??= new()).TryGetValue(e.Stand, out var c); staende[i][e.Stand] = c + 1;
            }
        for (int i = 0; i < v.Length; i++) { int anders = 0; for (int nr = 0; nr < zahl; nr++) if (spuren[i, nr] != spuren[0, nr]) anders++; Console.WriteLine($"{v[i].Name}: {da[i]} Läufe, anders als Grundlauf {anders}, Leute oben {oben[i]}, Tote {tot[i]}, Tage {tage[i]}, Ende {string.Join(" ", staende[i].Select(x => x.Key + " " + x.Value))}"); }
    }
}
