using System.Reflection;
using MountainMaster.Kern;
using MountainMaster.Kern.Seiten;

namespace Red5F;

/// <summary>Dieselbe Kindheit zweimal: am Stück und mit Speichern und Laden zwischendurch. Nach jedem Klick muss dasselbe dastehen.</summary>
public static class KGleich
{
    static readonly string[] Regionen = { "Schweiz", "Österreich", "Französische Alpen" };
    static KindheitLauf Neu(int nr) => new(nr, nr % 3 != 2) { Stark = nr % 2 == 0 };
    static string Bild(KindheitLauf t) => (t.Drueber ?? t.Seite) + " " + t.Werte.ToJsonString();

    public static void Lauf(int ab, int zahl, int sekunden, int jeder)
    {
        var uhr = System.Diagnostics.Stopwatch.StartNew(); var lade = typeof(KindheitLauf).GetMethod("Lade", BindingFlags.NonPublic | BindingFlags.Instance)!;
        int spiele = 0, ladungen = 0, klicks = 0, abweichend = 0;
        for (int nr = ab; nr < ab + zahl && uhr.Elapsed.TotalSeconds < sekunden; nr++)
        {
            var a = new List<string>(); string endeA = "", endeB = ""; string zuletzt = ""; var alle = new List<int>();
            using (var t = Neu(nr))
            {
                t.Halt = (_, _) => a.Add(Bild(t));
                try { t.Spiele(Regionen[nr % 3], 0, nr % 5 != 4); } catch (Exception e) { endeA = Graph.Kurz((e.InnerException ?? e).Message, 300); Console.WriteLine($"ABBRUCH ohne Laden {nr}: {endeA}\n  Weg: {(t.Weg.Length > 700 ? t.Weg[^700..] : t.Weg)}"); }
            }
            bool gemeldet = false, imLaden = false; int i = 0; var r = new Random(nr * 31 + 5);
            using (var t = Neu(nr))
            {
                t.Halt = (k, _) =>
                {
                    if (imLaden) return;
                    if (gemeldet) { i++; return; }
                    string jetzt = Bild(t);
                    if (i < a.Count && a[i] != jetzt) { gemeldet = true; abweichend++; Console.WriteLine($"ABWEICHUNG {nr} [Ladungen {string.Join(",", alle)}], Klick {i}, zuletzt geladen nach {zuletzt}: {Stelle(a[i], jetzt)}"); }
                    else if (r.Next(jeder) == 0 && (t.Drueber is null || t.Drueber == Seitennamen.Frage))
                    {
                        ladungen++; alle.Add(i); string seite = t.Drueber ?? t.Seite; zuletzt = $"Klick {i} auf {seite}";
                        imLaden = true;
                        try { lade.Invoke(t, null); }
                        catch (TargetInvocationException e) { if (e.InnerException!.Message.Contains("OutOfMemory")) { Console.WriteLine($"SPEICHER {nr} {zuletzt}"); } gemeldet = true; abweichend++; Console.WriteLine($"LADEN {nr}, {zuletzt}: {Graph.Kurz(e.InnerException!.Message, 300)}"); }
                        imLaden = false;
                        if (seite is "linie" or "bericht") gemeldet = true;
                    }
                    i++; klicks++;
                };
                try { t.Spiele(Regionen[nr % 3], 0, nr % 5 != 4); } catch (Exception e) { endeB = Graph.Kurz((e.InnerException ?? e).Message, 300); }
            }
            if (!gemeldet && endeA != endeB) { abweichend++; Console.WriteLine($"ENDE {nr}: ohne Laden '{endeA}', mit Laden '{endeB}'"); }
            spiele++;
            Console.Error.WriteLine($"{nr} fertig, {spiele} Spiele, {klicks} Klicks, {ladungen} Ladungen, {abweichend} abweichend, {uhr.Elapsed.TotalSeconds:F0} s");
        }
        Console.WriteLine($"FERTIG ab {ab}: {spiele} Spiele, {klicks} Klicks, {ladungen} Ladungen, {abweichend} abweichend");
    }

    public static void Titel(int nr, string ladenListe, int von, int bis)
    {
        var lade = typeof(KindheitLauf).GetMethod("Lade", BindingFlags.NonPublic | BindingFlags.Instance)!;
        foreach (bool mit in new[] { false, true })
        {
            Console.WriteLine(mit ? $"--- mit Laden nach Klick {ladenListe}" : "--- ohne Laden");
            using var t = Neu(nr); int i = 0; bool innen = false;
            t.Halt = (k, _) =>
            {
                if (innen) return;
                if (mit && ladenListe.Split(',').Contains(i.ToString())) { innen = true; try { lade.Invoke(t, null); } catch (System.Reflection.TargetInvocationException e) { Console.WriteLine("Laden: " + Graph.Kurz(e.InnerException!.Message, 300)); } innen = false; }
                if (i >= von && i <= bis) Console.WriteLine($"{i} {t.Drueber ?? t.Seite}: {t.Werte["titel"]} | {Graph.Kurz(t.Werte["text"]?.ToJsonString() ?? "", 60)} | {t.Werte["leiste"]?["datum"]} {t.Werte["leiste"]?["uhr"]} | letzter Klick {(t.Gemacht.Count > 0 ? t.Gemacht[^1] : "")}");
                if (i++ == bis) throw new InvalidOperationException("Ende");
            };
            try { t.Spiele(Regionen[nr % 3], 0, nr % 5 != 4); } catch (Exception e) { Console.WriteLine(Graph.Kurz((e.InnerException ?? e).Message, 200)); }
        }
    }

    public static void Unterschied(int nr, int laden, int stopp)
    {
        var lade = typeof(KindheitLauf).GetMethod("Lade", BindingFlags.NonPublic | BindingFlags.Instance)!;
        var t = new KindheitLauf[2];
        for (int m = 0; m < 2; m++)
        {
            t[m] = Neu(nr); var x = t[m]; int i = 0; bool innen = false; bool mit = m == 1;
            x.Halt = (_, _) => { if (innen) return; if (mit && i == laden) { innen = true; try { lade.Invoke(x, null); } catch (TargetInvocationException e) { Console.WriteLine(Graph.Kurz(e.InnerException!.Message, 300)); } innen = false; } if (i++ == stopp) throw new InvalidOperationException("Ende"); };
            try { x.Spiele(Regionen[nr % 3], 0, nr % 5 != 4); } catch { }
        }
        Console.WriteLine($"{t[0].Hier2} / {t[1].Hier2}");
        Graph.Grenze = 6000;
        foreach (var u in Graph.Vergleiche(t[0].Kern, t[1].Kern)) Console.WriteLine($"{u.Feld}\t{u.Pfad}\t{Graph.Kurz(u.Vorher, 90)}  ->  {Graph.Kurz(u.Nachher, 90)}");
    }

    static string Stelle(string x, string y)
    {
        int i = 0; while (i < Math.Min(x.Length, y.Length) && x[i] == y[i]) i++;
        return $"ohne Laden '{x[Math.Max(0, i - 120)..Math.Min(x.Length, i + 120)]}' / mit Laden '{y[Math.Max(0, i - 120)..Math.Min(y.Length, i + 120)]}'";
    }
}
