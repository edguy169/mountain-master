using System.Reflection;

namespace Red5F;

/// <summary>Lasten ins Lager: je Sorte muss vorher gleich nachher (Lager plus Depot) sein.</summary>
public static class BilanzTest
{
    const BindingFlags I = BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance;
    public static void Bringe(int spiel, int faelle)
    {
        bool fertig = false;
        Laeufe.Expedition(spiel, (k, wo) =>
        {
            if (fertig) return; var X = k.Expedition!; if (X.Lager.Count < 3) return; fertig = true;
            var bringe = X.GetType().GetMethod("Bringe", I)!; var r = new Random(5);
            var l0 = X.Lager[0]; var l = X.Lager[1];
            int falsch = 0, weg = 0; string bsp = "";
            (double M, double R, double F) Summe() => (X.Lager.Sum(a => a.MaterialKg + a.Depot.MaterialKg), X.Lager.Sum(a => a.Rationen + a.Depot.Rationen), X.Lager.Sum(a => a.Flaschen + a.Depot.Flaschen));
            for (int f = 0; f < faelle; f++)
            {
                Laeufe.Setze(l0, "MaterialKg", r.Next(3) * 300.0); Laeufe.Setze(l0, "Rationen", r.Next(3) * 170.0); Laeufe.Setze(l0, "Flaschen", r.Next(3) * 13.0);
                Laeufe.Setze(l, "MaterialKg", r.Next(3) * 7.0); Laeufe.Setze(l, "Rationen", r.Next(3) * 5.0); Laeufe.Setze(l, "Flaschen", r.Next(3) * 1.0);
                Laeufe.Setze(l, "Depot", (r.Next(3) * 11.0, r.Next(3) * 9.0, r.Next(3) * 2.0));
                var v = Summe(); double kg = new[] { 0.0, 0.001, 5, 20, 60, 500 }[r.Next(6)], los = new[] { 0.001, 5.0, 40, 100, 600 }[r.Next(5)]; if (kg > los) (kg, los) = (los, kg);
                bringe.Invoke(X, new object[] { 1, kg, 0, los });
                var n = Summe(); bool neg = X.Lager.Any(a => a.MaterialKg < -1e-6 || a.Rationen < -1e-6 || a.Flaschen < -1e-6 || a.Depot.MaterialKg < -1e-6 || a.Depot.Rationen < -1e-6 || a.Depot.Flaschen < -1e-6);
                bool gleich = Math.Abs(v.M - n.M) < 1e-6 && Math.Abs(v.R - n.R) < 1e-6 && Math.Abs(v.F - n.F) < 1e-6;
                if (!gleich || neg) { falsch++; if (n.M <= v.M + 1e-6 && n.R <= v.R + 1e-6 && n.F <= v.F + 1e-6) weg++; bsp = $"kg {kg}, los {los}: Material {v.M:0.##} -> {n.M:0.##}, Essen {v.R:0.##} -> {n.R:0.##}, Flaschen {v.F:0.##} -> {n.F:0.##}{(neg ? ", etwas wird negativ" : "")}"; }
            }
            Console.WriteLine($"Bringe: {faelle} Fälle, Summe je Sorte stimmt nicht in {falsch} (davon nur weniger: {weg}). Beispiel: {bsp}");
        });
    }
}
