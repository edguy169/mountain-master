// Geld der eigenen Figur: monatlich Konto, Überschuss, Haushalt, beim Spieler dazu alle Buchungen je Jahr.
using MountainMaster.Kern.Karriere;
public static class Geldlauf
{
    public static void Zeige(int leute, long saat, int jahre, Art art)
    {
        var (k, ich) = Gleich.Welt(art, leute, saat);
        var buch = new Dictionary<(int Jahr, string Was), int>(); var schon = new HashSet<object>(ReferenceEqualityComparer.Instance);
        var schon2 = new HashSet<object>(ReferenceEqualityComparer.Instance);
        for (var t = new DateOnly(1963, 1, 2); t <= new DateOnly(1963 + jahre, 1, 1); t = t.AddDays(1))
        {
            Gleich.Bis(k, t);
            foreach (var b in k.Geld.Buchungen(ich)) if (schon.Add(b) && b.Tag.Year == 1964 && b.Tag.Month <= 4) Console.WriteLine($"   Buchung {b}");
            foreach (var b in k.Geld.Buchungen(ich)) if (schon2.Add(b)) buch[(b.Tag.Year, b.Was)] = buch.GetValueOrDefault((b.Tag.Year, b.Was)) + b.Betrag;
            if (t.Day == 1 && t.Month % 3 == 1) Console.WriteLine($"{t:yy-MM} Konto {k.Geld.Konto(ich)} Über {k.Geld.Ueberschuss(ich)} Lohn {k.Geld.Lohn(ich)} {k.Geld.Beruf(ich)} {k.Geld.Haushalt(ich)}");
        }
        foreach (var g in buch.GroupBy(x => x.Key.Jahr)) Console.WriteLine($"{g.Key}: " + string.Join(", ", g.Select(x => $"{x.Key.Was} {x.Value}")) + $" = {g.Sum(x => x.Value)}");
    }
}
