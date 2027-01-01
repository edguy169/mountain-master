using System.Collections;
using System.Reflection;
using MountainMaster.Kern.Karriere;
namespace Redwm;

public static partial class Befehle
{
    // Wer aufhören will: plant er noch Neues, und was passiert, wenn die letzte Fahrt ausfällt?
    public static void Rentner2(int saat, int modus)
    {
        const BindingFlags F = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        FragtSeiten.Fragt = false; var w = Welt.Neu(saat, 400); var k = w.K; int ich = w.Ich;
        var ruhm = Thema(k, "Ruhm"); var namen = Feld(ruhm, "_name")!; var finde = namen.GetType().GetMethods().First(m => m.Name == "Finde");
        bool Bald(int x) => finde.Invoke(namen, new object[] { x }) is { } n && (bool)Feld(n, "GehtBald")!;
        var gehe = ruhm.GetType().GetMethod("GehtInRente", F)!;
        for (int i = 0; i < 400 && k.Heute.Year < 1968 && k.SpielerLebt; i++) { if (k.SpielerAmBerg is not null) k.FolgeDemBerg(k.Heute.AddDays(1)); else k.Weiter(20); }
        var wer = k.Bestand.Lebende.Select(p => p.Nummer).Where(x => x != ich && k.Ruhm.Stand(x) == Karrierestand.Aktiv && !Bald(x) && !k.Leute.HoertNichtAuf(x) && k.Fahrten.Von(x).Count(f => f.Stand == Fahrtstand.Geplant) is > 0 && k.Fahrten.Von(x).All(f => f.Stand == Fahrtstand.Geplant)).Take(10).ToList();
        var alt = wer.ToDictionary(x => x, x => k.Fahrten.Von(x).Select(f => f.Nr).ToList());
        var start = k.Heute; int maxNr = k.Fahrten.Alle.Max(f => f.Nr);
        foreach (var x in wer) k.Verteiler.Schritt(() => gehe.Invoke(ruhm, new object[] { x }));
        if (modus == 1) foreach (var x in wer) foreach (var f in k.Fahrten.Von(x).ToArray()) if (f.Stand == Fahrtstand.Geplant) k.Verteiler.Schritt(() => k.Fahrten.SageAb(f, Platzgrund.Wetter));
        var erste = new Dictionary<int, string>(); var spaete = new HashSet<(int, int)>(); var jp = wer.ToDictionary(x => x, x => k.Planung.Jahresplan(x).Where(v => v.Ab >= k.Heute).Select(v => v.Ziel).ToHashSet()); var rente = new Dictionary<int, DateOnly>();
        for (int i = 0; i < 1500 && k.Heute < start.AddYears(3) && k.SpielerLebt; i++)
        {
            if (k.SpielerAmBerg is not null) k.FolgeDemBerg(k.Heute.AddDays(1)); else k.Weiter(5);
            foreach (var x in wer)
            {
                if (!rente.ContainsKey(x) && k.Bestand.Lebt(x) && k.Ruhm.Stand(x) == Karrierestand.Rente) rente[x] = k.Heute;
                foreach (var f in k.Fahrten.Von(x)) if (f.Nr > maxNr && f.Leiter == x && !rente.ContainsKey(x) && k.Heute > start.AddDays(365) && !jp[x].Contains(f.Ziel)) spaete.Add((x, f.Nr));
                foreach (var f in k.Fahrten.Von(x)) if (f.Nr > maxNr && !rente.ContainsKey(x) && !erste.ContainsKey(x)) erste[x] = $"Fahrt {f.Nr} {f.Art} {f.Ziel} Abreise {f.Abreise:yyyy-MM-dd}, Leiter {f.Leiter}, gesehen {k.Heute:yyyy-MM-dd}";
            }
        }
        var spaet = rente.Where(p => (p.Value.DayNumber - start.DayNumber) > 400).Count();
        Console.WriteLine($"info\tEntschluss {start:yyyy-MM-dd}, {wer.Count} Leute, {(modus == 1 ? "alte Fahrten abgesagt" : "alte Fahrten laufen")}; neue Fahrt vor der Rente bei {erste.Count}; Rente erst nach über 400 Tagen bei {spaet}; nach 3 Jahren noch nicht in Rente {wer.Count(x => k.Bestand.Lebt(x) && !rente.ContainsKey(x))}");
        Console.WriteLine($"info\tmehr als ein Jahr nach dem Entschluss selbst neu angesetzt (Ziel stand beim Entschluss nicht im Jahresplan): {spaete.Count} Fahrten von {spaete.Select(p => p.Item1).Distinct().Count()} Leuten");
        foreach (var x in wer) Console.WriteLine($"person\t{x}\talte {alt[x].Count}\tRente {(rente.TryGetValue(x, out var d) ? d.ToString("yyyy-MM-dd") : k.Bestand.Lebt(x) ? "nein" : "tot")}\t{erste.GetValueOrDefault(x, "keine neue")}");
    }
}
