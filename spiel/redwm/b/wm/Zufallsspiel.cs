// Viele Lebensläufe: jede Frage zufällig beantwortet, mit und ohne Kindheit.
using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Leute;
public static class Zufallsspiel
{
    static readonly string[] Laender = { "GERMAN", "AMERICAN", "AUSTRIAN", "BRITISH", "ITALIAN", "SWISS", "FRENCH", "JAPANESE", "POLISH", "CHINESE", "INDIAN", "CANADIAN" };
    public static void Lauf(int leute, long saat, int bisJahr, bool kindheit)
    {
        var w = new Random((int)saat); var uhr = System.Diagnostics.Stopwatch.StartNew();
        var kern = MountainMaster.Tests.KletterHilfe.Neu(saat);
        var themen = Themenwahl.Echt.Statt("seiten", () => new FragSeiten());
        Karrierewelt k;
        if (kindheit)
        {
            var region = Kindheit.Regionen(kern).Keys.ElementAt(w.Next(Kindheit.Regionen(kern).Count));
            var muster = kern.NeuerKletterer().Fertig(kern.Kartei, kern.Wuerfel);
            var kind = kern.BeginneKindheit(new Kindheitsangaben(region, Kindheit.Regionen(kern)[region][0], "Max", "Muster", kern.NeuerKletterer().Aussehen, Talentstufe.Elite, Schwerpunkt.FelsBigWall,
                muster.Eigenschaften.Select(e => kern.Eigenschaften[e].Code).ToArray(), saat));
            while (kind.Jetzt is { } s) kind.Antworte(w.Next(s.Antworten.Count));
            Console.WriteLine($"Kindheit: {kind.Stand}");
            if (kind.Stand != Kindheitsstand.Fertig) return;
            k = kern.KarriereNachKindheit(new Karriereangaben(leute, 0, saat, themen));
        }
        else
        {
            Environment.SetEnvironmentVariable("WM_LAND", Laender[saat % Laender.Length]);
            Environment.SetEnvironmentVariable("WM_ALTER", (18 + saat % 6).ToString());
            Environment.SetEnvironmentVariable("WM_FRAU", (saat % 3 == 0) ? "1" : "0");
            k = kern.BeginneKarriere(new Karriereangaben(leute, Figur.Neu(kern), saat, themen));
        }
        var fragen = new Dictionary<string, int>();
        for (int j = k.Heute.Year + 1; j <= bisJahr && uhr.Elapsed.TotalMinutes < 17; j++)
        {
            var ziel = new DateOnly(j, 1, 1); int stillstand = 0;
            while (k.Heute < ziel)
            {
                var vorher = k.Heute; k.BisZu(k.Heute.AddDays(1));
                foreach (var f in k.Fragen.Offen.ToArray()) { fragen[f.Art] = fragen.GetValueOrDefault(f.Art) + 1; k.Fragen.Beantworte(f.Nr, w.Next(f.Antworten.Count)); }
                stillstand = k.Heute == vorher ? stillstand + 1 : 0;
                if (stillstand > 50) { Console.WriteLine($"steht am {k.Heute}, Spieler lebt {k.SpielerLebt}"); goto ende; }
            }
        }
        ende:
        Console.WriteLine($"Saat {saat}, bis {k.Heute}, Spieler lebt {k.SpielerLebt}, {uhr.Elapsed.TotalSeconds:0}s, Fragen {fragen.Values.Sum()} in {fragen.Count} Arten");
        foreach (var f in fragen.OrderBy(x => x.Key)) Console.WriteLine($"  {f.Key} {f.Value}");
    }
}
