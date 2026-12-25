using System.Globalization;
using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Geld;

namespace MountainMaster.Tests.Karriere.Geld;

/// <summary>Die Probe am Ende von Thema 6: je ein Lehrer, Arbeiter, Bergführer, Student und Profi aus fünf Ländern, 1963 bis 1983 ohne Spieler. Läuft nur mit MM_GELDPROBE=1, weil sie Minuten dauert.</summary>
public static class Laengsprobe
{
    [Pruefung]
    public static void Fuenfundzwanzig_Leute_von_1963_bis_1983()
    {
        if (Environment.GetEnvironmentVariable("MM_GELDPROBE") is null) throw new PruefungFaelltAus("nur mit MM_GELDPROBE=1");
        var k = Weltprobe.Neu(300);
        var g = (Geldthema)k.Geld;
        var laender = new[] { ("GERMAN", "München"), ("AMERICAN", "Denver"), ("BRITISH", "Sheffield"), ("POLISH", "Krakau"), ("NEPALESE", "Kathmandu") };
        var leute = new List<(int Wer, string Land)>();
        foreach (var (land, ort) in laender)
            foreach (string beruf in new[] { Berufe.Lehrer, Berufe.Fabrik, Berufe.Bergfuehrer, Berufe.Student, Berufe.Profi })
            {
                var m = Geldprobe.Mensch(k.Kern, land, ort, beruf == Berufe.Student ? 19 : 25);
                for (int i = 0; i < 10; i++) m.Koennen[i] = (byte)5;
                k.Bestand.Nimm(m);
                var (von, bis) = g.R.Erspartes(beruf);
                g.BeginneMit(m.Nummer, beruf, (von + bis) / 2);
                leute.Add((m.Nummer, g.R.Land(m, 1963)));
            }
        var pleite = new SortedDictionary<int, List<int>>();
        var wechsel = new SortedDictionary<int, List<string>>();
        var tot = new Dictionary<int, int>();
        k.Verteiler.Hoere<GeldAus>("pruefung", m => { if (!pleite.TryGetValue(m.Wer, out var l)) pleite[m.Wer] = l = new(); if (!l.Contains(m.Tag.Year)) l.Add(m.Tag.Year); });
        k.Verteiler.Hoere<BerufGewechselt>("pruefung", m => { if (!wechsel.TryGetValue(m.Wer, out var l)) wechsel[m.Wer] = l = new(); l.Add($"{m.Tag.Year} {Name(m.Neu)}"); });
        k.Verteiler.Hoere<Gestorben>("pruefung", m => tot[m.Wer] = m.Tag.Year);
        string Name(string b) { k.Kern.Texte.WaehleSprache("de"); return k.Kern.Texte.Hole(Geldtexte.Beruf(b)); }
        var zeilen = leute.ToDictionary(x => x.Wer, x => $"| {x.Land} | {Name(g.Beruf(x.Wer))} |");
        foreach (int jahr in new[] { 1963, 1973, 1983 })
        {
            Weltprobe.Laufe(k, new DateOnly(jahr, jahr == 1963 ? 2 : 12, jahr == 1963 ? 1 : 31));
            foreach (var (w, _) in leute)
                zeilen[w] += tot.ContainsKey(w) ? " tot | | |" : string.Create(CultureInfo.InvariantCulture, $" {g.Lohn(w)} | {g.Konto(w)} | {g.Haushalt(w).Wohnung}{(g.Haushalt(w).Eigen ? " (eigen)" : "")} |");
        }
        foreach (var (w, _) in leute) Console.WriteLine($"{zeilen[w]} {string.Join(", ", wechsel.GetValueOrDefault(w) ?? new())}{(tot.TryGetValue(w, out int j) ? $", tot {j}" : "")} | {(pleite.TryGetValue(w, out var p) ? string.Join(", ", p) : "nie")} |");
        var alle = k.Bestand.Lebende.Where(m => m.Art == Personenart.Kletterer).ToArray();
        Console.WriteLine($"Alle {alle.Length} Kletterer Ende 1983: Schulden {alle.Count(m => g.Konto(m.Nummer) < 0)}, mit Vertrag {alle.Count(m => g.Vertraege(m.Nummer).Count > 0)}, Profis {alle.Count(m => g.Beruf(m.Nummer) == Berufe.Profi)}, eigene Wohnung {alle.Count(m => g.Haushalt(m.Nummer).Eigen)}, Mittelwert Konto {alle.Average(m => g.Konto(m.Nummer)):0}, mittleres Konto {alle.Select(m => g.Konto(m.Nummer)).Order().ElementAt(alle.Length / 2)}");
    }
}
