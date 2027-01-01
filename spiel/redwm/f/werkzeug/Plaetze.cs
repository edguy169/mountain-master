using System.Collections;
using MountainMaster.Kern.Karriere;
namespace Redwm;

public static partial class Befehle
{
    public static void Plaetze(int saat, int sekunden)
    {
        var uhr = System.Diagnostics.Stopwatch.StartNew(); int geprueft = 0; var gesehen = new HashSet<(int, int)>(); var funde = new SortedDictionary<string, (int N, string Bsp)>();
        for (int s = saat; uhr.Elapsed.TotalSeconds < sekunden; s++)
        {
            var w = Welt.Neu(s, 300); FragtSeiten.Fragt = false;
            for (int runde = 0; runde < 400 && uhr.Elapsed.TotalSeconds < sekunden; runde++)
            {
                w.K.Weiter(20);
                var k = w.K; var exp = Thema(k, "Expeditionen"); var e = (IDictionary)Feld(exp, "_exp")!;
                void F(string was, string bsp) { funde.TryGetValue(was, out var v); funde[was] = (v.N + 1, v.Bsp ?? bsp); }
                foreach (var f in k.Fahrten.Alle.Where(f => f.Stand is Fahrtstand.Geplant or Fahrtstand.Hinreise or Fahrtstand.AmBerg && e.Contains(f.Nr) && k.Leute.Startexpedition(f.Nr) is null).ToArray())
                {
                    var x = e[f.Nr]!; var plan = (MountainMaster.Kern.Karriere.Aufstellung)Feld(x, "Plan")!; var unten = ((IEnumerable)Feld(x, "Unten")!).Cast<(int Wer, Aufgabe Posten)>().ToList(); var abg = (IDictionary)Feld(x, "Abgemacht")!;
                    geprueft++;
                    string wo = $"Saat {s} {k.Heute} Fahrt {f.Nr} {f.Stand} {plan.Art}";
                    if (unten.Select(u => u.Wer).Distinct().Count() != unten.Count) F("Basislager: jemand doppelt", wo);
                    if (unten.Any(u => f.Leute.Contains(u.Wer))) F("jemand zugleich im Team und im Basislager", wo);
                    if (unten.Any(u => !k.Bestand.Lebt(u.Wer))) F("Toter im Basislager", wo);
                    int gaeste = unten.Count(u => u.Posten == Aufgabe.Gast); if (gaeste > 2) F("mehr als zwei Gäste", wo + $" Gäste {gaeste}");
                    int chef = (int)Feld(x, "Organisator")!; int posten = unten.Count(u => u.Posten != Aufgabe.Gast && u.Wer != chef); if (posten > plan.Posten) F("mehr Posten besetzt als geplant", wo + $" {posten} von {plan.Posten}: {string.Join(",", unten)}");
                    int eigen = abg.Keys.Cast<int>().Count(n => f.Leute.Contains(n) && (bool)Feld(abg[n]!, "EigenesTeam")!);
                    int team = f.Leute.Count(n => !abg.Contains(n) || Feld(abg[n]!, "Aufgabe")!.ToString() is "Klettern" or "Stellvertreter") - eigen; int max = Math.Max(plan.Kletterer, plan.Gebraucht); if (team > max && f.Art == Fahrtart.Expedition) { F("mehr Leute im Team als Plätze", wo + $" {team} von {plan.Kletterer}/{plan.Gebraucht}, eigene {eigen}"); if (gesehen.Add((s, f.Nr)) && gesehen.Count <= 25) Console.WriteLine($"zuviel {wo} von {f.Von}, Leiter {f.Leiter}, Organisator {chef}, Spieler {k.Spieler}, {f.Art} {plan.Kletterer}/{plan.Gebraucht}, Leute {string.Join(",", f.Leute.Select(n => n + ":" + (abg.Contains(n) ? Feld(abg[n]!, "Geld") + "/" + Feld(abg[n]!, "Aufgabe") : "-")))}"); }
                    if (unten.Any(u => u.Posten != Aufgabe.Gast && u.Posten == Aufgabe.Arzt) && unten.Count(u => u.Posten == Aufgabe.Arzt) > 1) F("zwei Ärzte", wo);
                }
                if (k.Fahrten.Alle.Any(f => f.Leute.Distinct().Count() != f.Leute.Count)) F("jemand doppelt in einer Fahrt", $"Saat {s} {k.Heute}");
            }
        }
        Console.WriteLine($"Zustände geprüft {geprueft}");
        foreach (var f in funde) Console.WriteLine($"{f.Key}: {f.Value.N} mal, z. B. {f.Value.Bsp}");
    }
}
