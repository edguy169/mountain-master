using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
namespace Pruef;

// Der Organisator einer geplanten Expedition stirbt. Wer organisiert sie danach?
public static class Orga
{
    public static void Lauf()
    {
        int faelle = 0, bleibt = 0, gefahren = 0, tot_am_start = 0, bilanz = 0;
        for (long saat = Start.Zahl("--ab", 1); saat < Start.Zahl("--ab", 1) + Start.Zahl("--zahl", 6); saat++)
        {
            var k = Bau.Neu(saat, 200, "leiter");
            var gehabt = new HashSet<int>();
            var offen = new Dictionary<int, int>(); var vorher = new Dictionary<int, HashSet<int>>();
            while (k.Heute.Year < Start.Zahl("--bis", 1968))
            {
                var vor = k.Heute;
                for (int i = 0; i < 50 && k.Heute == vor; i++) { foreach (var q in k.Fragen.Offen.ToArray()) k.Fragen.Beantworte(q.Nr, q.Vorschlag); k.Weiter(7); }
                if (k.Heute == vor) break;
                foreach (var f in k.Fahrten.Alle.ToArray())
                {
                    if (f.Art != Fahrtart.Expedition) continue;
                    int o = k.Expeditionen.Organisator(f.Nr);
                    if (offen.TryGetValue(f.Nr, out var tot) && f.Stand == Fahrtstand.AmBerg) { gefahren++; if (o == tot) { tot_am_start++; int neu = f.Leute.Concat(k.Expeditionen.ImBasislager(f.Nr).Select(u => u.Wer)).Distinct().Count(w => w != tot && k.Beziehungen.Kennt(w, tot) && !vorher[tot].Contains(w)); if (neu > 0) { bilanz++; if (bilanz <= 3) Console.WriteLine($"  Fahrt {f.Nr}: {neu} Leute kennen den Toten {tot} erst seit nach seinem Tod"); } } offen.Remove(f.Nr); }
                    if (f.Stand == Fahrtstand.Geplant && o > 0 && o != k.Spieler && !f.Leute.Contains(o) && k.Bestand.Lebt(o) && gehabt.Add(f.Nr))
                    {
                        var ab = f.Abreise; k.Leute.Stirbt(o, Todesart.Krankheit); k.Weiter(1); vorher[o] = k.Bestand.Lebende.Select(p => p.Nummer).Where(w => k.Beziehungen.Kennt(w, o)).ToHashSet();
                        faelle++; if (k.Expeditionen.Organisator(f.Nr) == o && k.Fahrten.Finde(f.Nr) is { Stand: Fahrtstand.Geplant }) { bleibt++; offen[f.Nr] = o; if (faelle <= 3) Console.WriteLine($"  saat {saat} {k.Heute:yyyy-MM-dd} Fahrt {f.Nr} {f.Ziel} Abreise {ab:yyyy-MM-dd} Organisator {o} tot"); }
                    }
                }
            }
        }
        Console.WriteLine($"faelle {faelle} toter Organisator bleibt {bleibt} spaeter am Berg {gefahren} davon noch mit totem Organisator {tot_am_start} Fahrten mit neuer Bekanntschaft zum Toten {bilanz}");
    }
}
