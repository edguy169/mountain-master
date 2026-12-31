using MountainMaster.Kern;
using MountainMaster.Kern.Abenteuer;
using MountainMaster.Tests;
using MountainMaster.Tests.Abenteuer;

// Jede Wahl vor einem Abenteuer einzeln umstellen: gleiche Saat, gleiche Leute. Ändert sie etwas?
static class Wahlen
{
    static readonly string[] Namen = { "ohne Funk", "ohne Schlitten", "ohne Kamele", "halbes Essen", "ohne Nachschub", "Wasser: Umweg", "Wasser: hindurch", "ein anderer führt" };

    static readonly bool Spieler = Environment.GetEnvironmentVariable("SPIELER") == "1";
    public static void Lauf(int saaten)
    {
        using var k0 = KletterHilfe.Neu(7); var anders = new int[Namen.Length]; var ziele = new HashSet<string>[Namen.Length]; var gehtNicht = new int[Namen.Length]; for (int i = 0; i < Namen.Length; i++) ziele[i] = new();
        var sum = new double[Namen.Length + 1, 3]; int n = 0, abenteuer = 0;
        foreach (var a in k0.Abenteuerregeln.Alle)
        {
            abenteuer++;
            for (int nr = 0; nr < saaten; nr++)
            {
                var basis = Einer(a, nr, -1, out double essen); n++; Zaehle(sum, 0, basis);
                for (int w = 0; w < Namen.Length; w++)
                {
                    try { var e = Einer(a, nr, w, out _, essen); Zaehle(sum, w + 1, e); if (e.Weg != basis.Weg) { anders[w]++; ziele[w].Add(a.Ziel); } }
                    catch (ArgumentException) { gehtNicht[w]++; Zaehle(sum, w + 1, basis); }
                }
            }
        }
        Console.WriteLine($"{abenteuer} Abenteuer, je {saaten} Saaten, 4 Leute. Grundlauf: am Ziel {sum[0, 0]}, Tote {sum[0, 1]}, Tage {sum[0, 2]}");
        for (int w = 0; w < Namen.Length; w++) Console.WriteLine($"  {Namen[w]}: anders in {anders[w]} von {n} Läufen ({ziele[w].Count} Abenteuer), nicht möglich {gehtNicht[w]}; am Ziel {sum[w + 1, 0]}, Tote {sum[w + 1, 1]}, Tage {sum[w + 1, 2]}");
    }
    static void Zaehle(double[,] s, int i, (int Ziel, int Tote, int Tage, string Weg) e) { s[i, 0] += e.Ziel; s[i, 1] += e.Tote; s[i, 2] += e.Tage; }
    static (int Ziel, int Tote, int Tage, string Weg) Einer(Abenteuerangabe a, int nr, int w, out double essen, double grund = 0)
    {
        using var k = KletterHilfe.Neu(7); int j = a.VergleichJahr; var team = Abenteuerlauf.Team(k, 5, 4, j, Spieler);
        var los = Abenteuerregeln.Los(a, j).AddDays(nr % 11 - 5);
        var t = k.BeginneAbenteuer(a.Ziel, los, team, leiter: w == 7 ? team[3].Nummer : team[0].Nummer, nachschub: w == 4 ? Array.Empty<int>() : null, kamele: w == 2 ? 0 : null, rationen: w == 3 ? grund * .5 : null, funk: w != 0, saat: 1000 + nr, schlitten: w != 1, wasser: w == 5 ? Wasserwahl.Umweg : w == 6 ? Wasserwahl.Hindurch : Wasserwahl.Fragen);
        essen = t.Gruppen[0].Rationen;
        var sb = new System.Text.StringBuilder(); while (!t.Fertig && t.TagNr < 3000) { if (t.Frage is { } f) t.Antworte(f.Rat); else t.Tag(); if (t.Frage is null && t.Tage.Count > 0) sb.Append($"{t.Tage[^1].Tat}{t.Tage[^1].BisKm:0} "); t.Ereignisse.Clear(); }
        var alle = t.Gruppen.SelectMany(g => g.Leute).ToArray(); var r = (t.AmZiel.Count, alle.Count(l => !l.Lebt), t.TagNr, sb.ToString() + string.Join("/", alle.Select(l => l.Lebt)) + t.AmZiel.Count); k.BeendeAbenteuer(); return r;
    }
}
