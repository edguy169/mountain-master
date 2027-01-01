using System.Reflection;
using MountainMaster.Kern.Karriere;
namespace Redwm;

public static partial class Befehle
{
    public static void Gezielt2(int saat)
    {
        const BindingFlags F = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
        FragtSeiten.Fragt = false; var w = Welt.Neu(saat, 400); var k = w.K; int ich = w.Ich;
        for (int i = 0; i < 2000 && k.Heute < new DateOnly(1968, 1, 10) && k.SpielerLebt; i++) { if (k.SpielerAmBerg is not null) k.FolgeDemBerg(k.Heute.AddDays(1)); else k.Weiter(20); }
        var exp = Thema(k, "Expeditionen"); var trifft = exp.GetType().GetMethod("Trifft", F)!;
        int fahrten = 0, rufe = 0, namen = 0, tote = 0, gestorben = 0;
        var offen = k.Fahrten.Alle.Where(f => f.Stand == Fahrtstand.Geplant && f.Art == Fahrtart.Expedition && f.Leute.Count > 1).Take(30).ToArray();
        foreach (var f in offen)
        {
            var x = f.Leute.FirstOrDefault(p => p != ich && p != f.Leiter && k.Bestand.Lebt(p)); if (x == 0) continue;
            // Der Tote bleibt fuer die Probe in der Teamliste, dazu wird er ohne Meldung als tot gefuehrt
            var m = k.Bestand[x]; var tag = typeof(Mensch).GetProperty("Todestag")!; tag.SetValue(m, k.Heute); gestorben++; fahrten++;
            for (var d = f.BergAb; d <= f.BergBis; d = d.AddDays(1)) foreach (var stark in new[] { false, true }) { var l = (int[])trifft.Invoke(exp, new object[] { f, d, stark })!; rufe++; namen += l.Length; tote += l.Count(p => p == x); }
            tag.SetValue(m, null);
        }
        Console.WriteLine($"info\tBeben: {fahrten} Expeditionen mit je einem Toten im Team, {rufe} Aufrufe, {namen} Betroffene, davon der Tote {tote}");

        // Spieler stirbt, seine Freunde auch zur Haelfte: wen nimmt der Nachfolger mit?
        var freunde = typeof(MountainMaster.Kern.Karriere.Ruhm.Weiterspielen).GetMethod("Freunde", F)!;
        var nahe = k.Beziehungen.Bekannte(ich).Concat(k.Bestand.Lebende.Select(p => p.Nummer)).Distinct().Where(x => x != ich).Take(20).ToList();
        foreach (var x in nahe) { k.Verteiler.Schritt(() => k.Beziehungen.LerntKennen(ich, x, Kennenlernort.Tour)); }
        foreach (var x in k.Beziehungen.Bekannte(ich).Where((_, i) => i % 2 == 0).ToArray()) k.Verteiler.Schritt(() => k.Leute.Stirbt(x, Todesart.Krankheit));
        var lebend = (int[])freunde.Invoke(null, new object[] { k, ich })!; int vorherTot = k.Bestand.Alle.Count(p => !k.Bestand.Lebt(p.Nummer));
        k.Verteiler.Schritt(() => k.Leute.Stirbt(ich, Todesart.Krankheit));
        var nachTod = (int[])freunde.Invoke(null, new object[] { k, ich })!;
        Console.WriteLine($"info\tFreunde fuer den Nachfolger: Spieler lebt: {lebend.Length}, davon tot {lebend.Count(x => !k.Bestand.Lebt(x))}; Spieler tot: {nachTod.Length}, davon tot {nachTod.Count(x => !k.Bestand.Lebt(x))}; Tote in der Welt {vorherTot}");
    }
}
