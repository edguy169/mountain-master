using MountainMaster.Kern.Karriere;
namespace Pruef;

// Lohn im Monat eines Jobwechsels (Art 11)
public static class Lohnp
{
    public static void Lauf()
    {
        int tag = Start.Zahl("--tag", 25);
        foreach (int wechsel in new[] { 0, 1 })
        {
            var k = Bau.Neu(Start.Zahl("--ab", 1), 60, "profi"); int ich = k.Spieler;
            while (!(k.Heute.Day == tag && k.Heute.Month == 6)) k.Weiter(1);
            string alt = k.Geld.Beruf(ich); string neu = "";
            if (wechsel == 1) foreach (var b in new[] { "PART_TIME_11", "PART_TIME_16", "GENERAL_WORKER", "FACTORY_INDUSTRIAL" }) if (b != alt) { bool ok = false; Bau.Schritt(k, () => { try { ok = k.Geld.WechsleBeruf(ich, b); } catch { } }); if (ok) { neu = b; break; } }
            var wann = k.Heute; while (k.Heute.Month == 6) k.Weiter(1);
            var lohn = k.Geld.Buchungen(ich).Where(x => x.Tag == k.Heute && x.Was == "Lohn").Sum(x => x.Betrag);
            Console.WriteLine($"{(wechsel == 1 ? "mit Wechsel" : "ohne Wechsel")}: am {wann} von {alt} auf {neu}, Lohnbuchung {k.Heute} = {lohn}, jetzt Beruf {k.Geld.Beruf(ich)}");
        }
    }
}
