using System.Collections;
using System.Reflection;
using MountainMaster.Kern.Karriere;
namespace Redwm;

public static partial class Befehle
{
    public static void Rentner(int saat, int jahre)
    {
        const BindingFlags F = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        FragtSeiten.Fragt = false; var w = Welt.Neu(saat, 400); var k = w.K; int ich = w.Ich;
        var ruhm = Thema(k, "Ruhm"); var namen = Feld(ruhm, "_name")!; var finde = namen.GetType().GetMethods().First(m => m.Name == "Finde");
        bool Bald(int x) => finde.Invoke(namen, new object[] { x }) is { } n && (bool)Feld(n, "GehtBald")!;
        for (int j = 1; j <= jahre; j++)
        {
            for (int i = 0; i < 400 && k.Heute.Year < 1963 + j && k.SpielerLebt; i++) { if (k.SpielerAmBerg is not null) k.FolgeDemBerg(k.Heute.AddDays(1)); else k.Weiter(20); }
            var leb = k.Bestand.Lebende.Select(p => p.Nummer).Where(x => x != ich).ToList();
            var bald = leb.Where(Bald).ToList(); var haengt = bald.Where(x => k.Fahrten.Von(x).Count == 0).ToList();
            var rente = leb.Where(x => k.Ruhm.Stand(x) == Karrierestand.Rente).ToList();
            var mitPlan = rente.Where(x => k.Planung.Jahresplan(x).Any(v => v.Ab >= k.Heute)).ToList();
            var aufFahrt = rente.Where(x => k.Fahrten.Von(x).Any(f => f.Stand == Fahrtstand.Geplant)).ToList();
            var ex = mitPlan.FirstOrDefault(); var v0 = ex == 0 ? null : k.Planung.Jahresplan(ex).First(v => v.Ab >= k.Heute);
            Console.WriteLine($"info\tJahr {k.Heute:yyyy}: wartet auf Rente {bald.Count}, davon ohne jede Fahrt {haengt.Count} [{string.Join(",", haengt.Take(4))}]; Rentner {rente.Count}, mit Vorhaben im Jahresplan {mitPlan.Count} ({ex} {v0?.Art} {v0?.Ab:yyyy-MM-dd} Fahrt {v0?.FahrtNr}), auf geplanter Fahrt {aufFahrt.Count}");
        }
        // von Hand: wer wartet, und die letzte Fahrt wird abgesagt
        var gehe = ruhm.GetType().GetMethod("GehtInRente", F)!;
        var wer = k.Bestand.Lebende.Select(p => p.Nummer).Where(x => x != ich && k.Ruhm.Stand(x) == Karrierestand.Aktiv && k.Fahrten.Von(x).Count(f => f.Stand == Fahrtstand.Geplant) > 0 && k.Fahrten.Von(x).All(f => f.Stand == Fahrtstand.Geplant) && !Bald(x) && !k.Leute.HoertNichtAuf(x)).Take(10).ToList();
        foreach (var x in wer) k.Verteiler.Schritt(() => gehe.Invoke(ruhm, new object[] { x }));
        foreach (var x in wer) foreach (var f in k.Fahrten.Von(x).ToArray()) if (f.Stand == Fahrtstand.Geplant) k.Verteiler.Schritt(() => k.Fahrten.SageAb(f, Platzgrund.Wetter));
        int sofort = wer.Count(x => k.Ruhm.Stand(x) == Karrierestand.Aktiv && Bald(x));
        Console.WriteLine($"info\tvon Hand: {wer.Count} wollen aufhören und haben Fahrten, dann alle abgesagt; danach noch aktiv und wartend: {sofort}");
        var start = k.Heute; var neue = new HashSet<int>(); int maxNr = k.Fahrten.Alle.Max(f => f.Nr);
        for (int i = 0; i < 600 && k.Heute < start.AddYears(2) && k.SpielerLebt; i++)
        {
            if (k.SpielerAmBerg is not null) k.FolgeDemBerg(k.Heute.AddDays(1)); else k.Weiter(20);
            foreach (var x in wer) foreach (var f in k.Fahrten.Von(x)) if (f.Nr > maxNr) neue.Add(f.Nr);
        }
        var lebt = wer.Where(x => k.Bestand.Lebt(x)).ToList();
        Console.WriteLine($"info\tzwei Jahre später ({k.Heute:yyyy-MM-dd}): von {lebt.Count} Lebenden {lebt.Count(x => k.Ruhm.Stand(x) == Karrierestand.Aktiv)} noch aktiv, {lebt.Count(x => k.Ruhm.Stand(x) == Karrierestand.Rente)} in Rente, {lebt.Count(x => k.Ruhm.Stand(x) == Karrierestand.Halbrente)} halb; neue Fahrten mit ihnen {neue.Count}");
        foreach (var x in lebt) Console.WriteLine($"person\t{x}\t{k.Ruhm.Stand(x)}\twartet {Bald(x)}\tFahrten jetzt {k.Fahrten.Von(x).Count}\tneue {k.Fahrten.Alle.Count(f => f.Nr > maxNr && f.Leute.Contains(x))}");
    }
}
