using System.Reflection;
using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
namespace Pruef;

// Fund Frist: Expedition, Spieler leitet. Nur ueber Eingaenge des Kerns: einladen/planen, dann Verschiebe nach vorn.
public static class Frist
{
    public static void Lauf()
    {
        int wenig = 0, zahl = Start.Zahl("--zahl", 20), faelle = 0, absturz = 0, ohne = 0;
        for (long saat = 1; saat <= zahl; saat++)
        {
            var k = Bau.Neu(saat, 120, "leiter"); int ich = k.Spieler;
            var freunde = k.Bestand.Lebende.Select(p => p.Nummer).Where(w => w != ich).Take(2).ToArray();
            // Expedition in zwei Jahren planen, dann auf fuenf Wochen vorziehen
            var pl = k.Fahrten.Plane(new Fahrtplan("planung", Fahrtart.Expedition, k.Regeln.Berge.Alle.First(b => b.Name.Contains("Everest")).Id, "", ich, new[] { ich, freunde[0], freunde[1] }, k.Heute.AddDays(Start.Zahl("--erst", 500)), 40));
            if (pl.Fahrt is null) { ohne++; continue; }
            var f = pl.Fahrt;
            var dict = k.Expeditionen.Von(f.Nr);
            if (dict is null) { ohne++; continue; }
            if (Start.Opt("--raus") != null) foreach (var w in freunde) if (k.Fahrten.Finde(f.Nr) is { Stand: Fahrtstand.Geplant }) k.Fahrten.Heraus(f, w, Ausfallgrund.Abgesagt); if (k.Fahrten.Finde(f.Nr) is null) { ohne++; continue; }
            if (Start.Opt("--erst-spaeter") != null) { k.Fahrten.Verschiebe(f, k.Heute.AddDays(Start.Zahl("--erst-spaeter", 600))); k.Weiter(1); foreach (var q in k.Fragen.Offen.ToArray()) k.Fragen.Beantworte(q.Nr, q.OhneAntwort); }
            k.Fahrten.Verschiebe(f, k.Heute.AddDays(Start.Zahl("--tage", 400)));
            faelle++; if (saat == 1) foreach (var y in k.Expeditionen.Fristen(f.Nr)) Console.WriteLine($"  frist {y.Art} {y.Bis:yyyy-MM-dd} erledigt {y.Erledigt} heute {k.Heute:yyyy-MM-dd} abreise {f.Abreise:yyyy-MM-dd}"); var pp = k.Expeditionen.Von(f.Nr); if (f.Leute.Count < pp.Gebraucht) wenig++; if (saat <= 5) Console.WriteLine($"  saat {saat}: {pp.Art} da {f.Leute.Count} braucht {pp.Gebraucht} leiter {f.Leiter == ich}");
            try { for (int t = 0; t < 420 && k.Fahrten.Finde(f.Nr) is not null; t++) { var vor = k.Heute; for (int i = 0; i < 50 && k.Heute == vor; i++) { foreach (var q in k.Fragen.Offen.ToArray()) k.Fragen.Beantworte(q.Nr, q.Art == "expeditionen/fehlt" ? q.OhneAntwort : q.Vorschlag); k.Weiter(1); } if (k.Fahrten.Finde(f.Nr) is { Stand: Fahrtstand.Geplant } h) foreach (var w in h.Leute.Where(w => w != ich).ToArray()) k.Fahrten.Heraus(h, w, Ausfallgrund.Abgesagt); if (saat == 1 && k.Fahrten.Finde(f.Nr) is { } g && (k.Heute.Day == 1 || k.Fragen.Offen.Any())) Console.WriteLine($"   {k.Heute:yyyy-MM-dd} {g.Stand} ab {g.Abreise:yyyy-MM-dd} leute {g.Leute.Count} braucht {k.Expeditionen.Von(g.Nr)?.Gebraucht} leiter {g.Leiter == ich} fragen {string.Join(",", k.Fragen.Offen.Select(q => q.Art))}"); } }
            catch (Exception e) { absturz++; if (absturz == 1) Console.WriteLine($"saat {saat} {k.Heute:yyyy-MM-dd}: {e.Message}\n{string.Join("\n", e.StackTrace.Split('\n').Take(4))}"); }
        }
        Console.WriteLine($"faelle {faelle} ohne expedition {ohne} abstuerze {absturz} zuwenig {wenig}");
    }
}
