using System.Collections;
using System.Reflection;
using MountainMaster.Kern.Karriere;
namespace Redwm;

public static partial class Befehle
{
    // Listen, die im Reihenlauf leer blieben, von Hand hergestellt
    public static void Gezielt(int saat)
    {
        const BindingFlags F = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        FragtSeiten.Fragt = false; var w = Welt.Neu(saat, 400); var k = w.K; int ich = w.Ich;
        for (int i = 0; i < 2000 && k.Heute < new DateOnly(1968, 1, 10) && k.SpielerLebt; i++) { if (k.SpielerAmBerg is not null) k.FolgeDemBerg(k.Heute.AddDays(1)); else k.Weiter(20); }
        var ruhm = Thema(k, "Ruhm"); var gehe = ruhm.GetType().GetMethod("GehtInRente", F)!; var bez = Thema(k, "Beziehungen"); var plan = Thema(k, "Planung");
        void Stirb(int x) => k.Verteiler.Schritt(() => k.Leute.Stirbt(x, Todesart.Krankheit));
        void Hoert(int x) { foreach (var f in k.Fahrten.Von(x).ToArray()) if (f.Stand == Fahrtstand.Geplant) k.Verteiler.Schritt(() => k.Fahrten.Heraus(f, x, Ausfallgrund.Abgesagt)); k.Verteiler.Schritt(() => gehe.Invoke(ruhm, new object[] { x })); }
        var leb = k.Bestand.Lebende.Select(p => p.Nummer).Where(x => x != ich).ToList();

        // 1. Rivalen: zehn Paare von Hand, dann stirbt der eine Rivale, der andere hört auf
        var frei = leb.Where(x => k.Bestand.Alter(x) >= 18 && k.Ruhm.Stand(x) == Karrierestand.Aktiv).Take(30).ToList();
        for (int i = 0; i < 10; i++) for (int j = 0; j < 8; j++) { k.Verteiler.Schritt(() => k.Beziehungen.VerliertGegen(frei[i], frei[10 + i], Enum.GetValues<Verlorenart>()[j % Enum.GetValues<Verlorenart>().Length], true)); }
        int vorher = Enumerable.Range(0, 10).Count(i => k.Beziehungen.Rivalen(frei[i]).Contains(frei[10 + i]));
        for (int i = 0; i < 5; i++) Stirb(frei[10 + i]); for (int i = 5; i < 10; i++) Hoert(frei[10 + i]);
        Console.WriteLine($"info\tRivalen: {vorher} von 10 Paaren hergestellt; danach tote Rivalen noch in der Liste {Enumerable.Range(0, 5).Count(i => k.Beziehungen.Rivalen(frei[i]).Contains(frei[10 + i]))} von 5, aufgehörte noch in der Liste {Enumerable.Range(5, 5).Count(i => k.Beziehungen.Rivalen(frei[i]).Contains(frei[10 + i]))} von 5 (aufgehört wirklich: {Enumerable.Range(5, 5).Count(i => k.Ruhm.Stand(frei[10 + i]) == Karrierestand.Rente)})");

        // 2. Wen fragen: mit echten Zielen aus geplanten Fahrten
        var tot = leb.Where((_, i) => i % 7 == 0).Take(30).ToList(); foreach (var x in tot) Stirb(x);
        var aus = leb.Where((x, i) => i % 7 == 3 && k.Bestand.Lebt(x) && k.Ruhm.Stand(x) == Karrierestand.Aktiv).Take(30).ToList(); foreach (var x in aus) Hoert(x);
        var rente = k.Bestand.Lebende.Select(p => p.Nummer).Where(x => k.Ruhm.Stand(x) == Karrierestand.Rente).ToHashSet();
        var fragen = plan.GetType().GetMethod("WenFragen", F)!;
        int rufe = 0, namen = 0, t = 0, r = 0;
        foreach (var f in k.Fahrten.Alle.Where(f => f.Stand == Fahrtstand.Geplant && f.Route.Length > 0).Take(40))
        {
            var l = (IReadOnlyList<int>)fragen.Invoke(plan, new object[] { f.Leiter, f.Ziel, f.Route, f.Abreise, f.Rueckkehr, 60 })!;
            rufe++; namen += l.Count; t += l.Count(x => !k.Bestand.Lebt(x)); r += l.Count(x => rente.Contains(x));
        }
        Console.WriteLine($"info\tWenFragen: {rufe} Aufrufe, {namen} Namen, davon tot {t}, aufgehört {r}");

        // 3. Basislager: einer von unten stirbt, einer vom Team stirbt
        int exp = 0, unten = 0, vorherUnten = 0, totUnten = 0, totImTeam = 0; var dran = new HashSet<int>();
        for (int i = 0; i < 700 && exp < 8 && k.SpielerLebt; i++)
        {
            if (k.SpielerAmBerg is not null) k.FolgeDemBerg(k.Heute.AddDays(1)); else k.Weiter(3);
            foreach (var f in k.Fahrten.Alle.Where(f => f.Art == Fahrtart.Expedition && f.Stand == Fahrtstand.AmBerg && !dran.Contains(f.Nr)).ToArray())
            {
                var u = k.Expeditionen.ImBasislager(f.Nr); var opfer = u.Select(p => p.Wer).Where(x => x != ich && k.Bestand.Lebt(x)).Take(1).ToList();
                if (opfer.Count == 0 || exp >= 8) continue; dran.Add(f.Nr); vorherUnten += u.Count;
                foreach (var x in opfer) Stirb(x);
                var nach = k.Expeditionen.ImBasislager(f.Nr); exp++; unten += nach.Count; totUnten += nach.Count(p => !k.Bestand.Lebt(p.Wer)); totImTeam += f.Leute.Count(x => !k.Bestand.Lebt(x));
            }
        }
        Console.WriteLine($"info\tBasislager: {exp} laufende Expeditionen, je einer unten gestorben, vorher {vorherUnten} unten, danach {unten}, davon tot {totUnten}; Tote im Team {totImTeam}");

        // 4. Nachfolger: drei Kinder des Spielers, eins davon ist schon ein Mensch in der Welt und stirbt
        var kinder = (IList)Feld(ruhm, "_kinder")!; var art = kinder.GetType().GetGenericArguments()[0];
        var lebend = k.Bestand.Lebende.Select(p => p.Nummer).First(x => x != ich && k.Bestand.Alter(x) < 30); var gestorben = k.Bestand.Alle.Select(p => p.Nummer).First(x => !k.Bestand.Lebt(x));
        foreach (var (nr, j, wer) in new[] { (1, 25, gestorben), (2, 20, lebend), (3, 10, 0), (4, 18, 0) }) kinder.Add(Activator.CreateInstance(art, nr, k.Heute.AddYears(-j).DayNumber, wer));
        k.Verteiler.Schritt(() => { var m = ruhm.GetType().GetMethods(F).First(m => m.Name == "Wechsle"); m.Invoke(ruhm, new object[] { ich, Karrierestand.Rente }); });
        Console.WriteLine($"info\tNachfolger nach Karriereende des Spielers (Kind 1 tot, Kind 2 lebt 20, Kind 3 ist 10, Kind 4 ist genau 18): {string.Join(", ", k.Ruhm.Nachfolger.Select(n => $"Kind {n.Nummer} ({n.Alter})"))}");
    }
}
