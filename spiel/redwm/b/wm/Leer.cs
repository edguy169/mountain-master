// Prüfer 4: Zwei Expeditionen wollen denselben Platz. Was bleibt der zweiten, wenn ihr Leiter die Figur ist, und was, wenn er ein anderer ist?
using MountainMaster.Kern.Karriere;
public static class Leer
{
    public static void Zeige(int leute, long saat, int jahr)
    {
        const string ziel = "OBJ_HIMALAYA_KHUMBU_MAHALANGUR_HIMAL_MOUNT_EVEREST", route = "ROUTE_MOUNT_EVEREST_SOUTHEAST_RIDGE_SOUTH_COL";
        foreach (bool spieler in new[] { true, false })
        {
            var (k, ich) = Gleich.Welt(Art.Gefragt, leute, saat);
            Gleich.Bis(k, new DateOnly(jahr - 1, 3, 1), new Dictionary<string, int>());
            var ab = new DateOnly(jahr, 4, 1);
            var frei = Enumerable.Range(1, 400).Where(w => w != ich && k.Bestand.Lebt(w) && k.Leute.KannKlettern(w) && k.Fahrten.Frei(w, ab, ab.AddDays(120))).Take(4).ToArray();
            var thema = typeof(Karrierewelt).GetProperty("Expeditionen", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public)!.GetValue(k)!;
            void Beantrage(Fahrt f) => thema.GetType().GetMethod("Beantrage")!.Invoke(thema, new object[] { f.Nr });
            var erste = k.Fahrten.Plane(new Fahrtplan("expeditionen", Fahrtart.Expedition, ziel, route, frei[0], new[] { frei[0], frei[1] }, ab, 40)).Fahrt!;
            Beantrage(erste);
            Gleich.Bis(k, new DateOnly(jahr - 1, 4, 2), new Dictionary<string, int>());
            foreach (var q in k.Fragen.Offen.ToArray()) k.Fragen.NimmZurueck(q.Nr);
            int leiter = spieler ? ich : frei[2];
            var zweite = k.Fahrten.Plane(new Fahrtplan("expeditionen", Fahrtart.Expedition, ziel, route, leiter, new[] { leiter, frei[3] }, ab, 40)).Fahrt!;
            foreach (var q in k.Fragen.Offen.ToArray()) k.Fragen.NimmZurueck(q.Nr);
            Beantrage(zweite);
            var frage = k.Fragen.Offen.LastOrDefault();
            if (spieler) Console.WriteLine($"    nächster freier Termin laut Spiel: {thema.GetType().GetMethod("NaechsterFreier", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public)!.Invoke(thema, new object[] { zweite, 1 })}");
            Console.WriteLine($"Saat {saat}, zweiter Leiter {(spieler ? "ist die Figur" : "ist ein anderer")}: erste darf los {k.Expeditionen.DarfLos(erste.Nr)}; zweite gleich nach dem Antrag Stand {zweite.Stand}, Abreise {zweite.Abreise}; Frage {frage?.Text.Schluessel}; Wahl: {string.Join(" | ", frage?.Antworten.Select(a => a.Schluessel) ?? Array.Empty<string>())}");
        }
    }
}
