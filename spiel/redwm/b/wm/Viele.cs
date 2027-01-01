// Dieselbe Figur zehn Jahre lang als Spieler und als anderer, eine Zeile je Saat.
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern;
public static class Viele
{
    public static void Lauf(int leute, int vonSaat, int bisSaat, int jahre)
    {
        string[] laender = { "GERMAN", "AMERICAN", "AUSTRIAN", "BRITISH", "ITALIAN", "SWISS", "FRENCH", "JAPANESE" };
        for (int s = vonSaat; s <= bisSaat; s++)
        {
            Environment.SetEnvironmentVariable("WM_LAND", laender[(s - 1) % laender.Length]);
            foreach (var art in new[] { Art.Spieler, Art.Anderer })
            {
                var (k, ich) = Gleich.Welt(art, leute, s);
                var fragen = new Dictionary<string, int>(); int monate = 0, schuld = 0, sparsam = 0;
                for (var t = new DateOnly(1963, 1, 2); t <= new DateOnly(1963 + jahre, 1, 1); t = t.AddMonths(1))
                { Gleich.Bis(k, t, fragen); if (!k.Bestand.Lebt(ich)) break; monate++; if (k.Geld.Konto(ich) < 0) schuld++; if (k.Geld.Haushalt(ich).Lebensart == MountainMaster.Kern.Karriere.Lebensart.Sparsam) sparsam++; }
                var p = k.Bestand[ich]; bool lebt = k.Bestand.Lebt(ich);
                var touren = k.Ruhm.TourenVon(ich);
                Console.WriteLine($"{s};{laender[(s - 1) % laender.Length]};{art};lebt={lebt};monate={monate};schuldmonate={schuld};sparsam={sparsam};konto={(lebt ? k.Geld.Konto(ich) : 0)};beruf={(lebt ? k.Geld.Beruf(ich) : "")};touren={touren.Count};oben={touren.Count(x => x.Oben.Contains(ich))};exp={touren.Count(x => x.Expedition)};koennen={(lebt ? Enumerable.Range(0, 10).Sum(i => p.Kletterer[(Faehigkeit)i]) : 0)};partner={(lebt ? k.Beziehungen.PartnerNummer(ich) : 0)};kinder={(lebt ? k.Beziehungen.Kinder(ich) : 0)};ansehen={k.Ruhm.Ansehen(ich):0.0};ruhm={k.Ruhm.Ruhm(ich):0.0};chronik={k.Ruhm.ChronikVon(ich).Count};bekannte={k.Beziehungen.Bekannte(ich).Count}");
            }
        }
    }
}
