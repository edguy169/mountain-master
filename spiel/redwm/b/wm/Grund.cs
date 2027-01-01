// Art 18: Welchen Grund nennt das Spiel, wenn es eine Genehmigung sicher nicht gibt?
using System.Collections;
using System.Reflection;
using MountainMaster.Kern.Karriere;
public static class Grund
{
    const BindingFlags F = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;
    public static void Zeige(int leute, long saat)
    {
        foreach (string fall in new[] { "Leiter gesperrt", "Begleiter gesperrt", "nichts davon" })
        {
            var (k, ich) = Gleich.Welt(Art.Gefragt, leute, saat);
            Gleich.Bis(k, new DateOnly(1963, 3, 1), new Dictionary<string, int>());
            var ziel = "OBJ_HIMALAYA_KHUMBU_MAHALANGUR_HIMAL_MOUNT_EVEREST";
            
            var ab = fall.StartsWith("mehr") ? k.Heute.AddYears(4) : k.Heute.AddDays(400);
            Fahrt? f = null;
            foreach (int monat in new[] { 4, 9, 10, 5, 8 })
            {
                f = k.Planung.Plane(ich, new Tourvorschlag(Vorhabenart.Projekt, ziel, "", new DateOnly(ab.Year, monat, 1), 50, 0, Array.Empty<int>()));
                if (f is not null) break;
            }
            if (f is null) { Console.WriteLine($"{fall}: keine Fahrt angelegt (lebt {k.SpielerLebt}, heute {k.Heute})"); continue; }
            var anderer = k.Bestand.Alle.First(p => p.Art == Personenart.Kletterer && p.Nummer != ich && k.Bestand.Lebt(p.Nummer) && k.Fahrten.Von(p.Nummer).Count == 0).Nummer;
            typeof(Karrierewelt).Assembly.GetType("MountainMaster.Kern.Karriere.Fahrten")!.GetMethod("Dazu", F)!.Invoke(k.Fahrten, new object[] { f, anderer });
            var thema = typeof(Karrierewelt).GetProperty("Expeditionen", F)!.GetValue(k)!;
            if (fall.EndsWith("gesperrt"))
            {
                int wer = fall.StartsWith("Leiter") ? ich : anderer;
                var sperre = (IDictionary)thema.GetType().GetField("_sperre", F)!.GetValue(thema)!;
                var listentyp = thema.GetType().GetField("_sperre", F)!.FieldType.GetGenericArguments()[1];
                var s = Activator.CreateInstance(listentyp.GetGenericArguments()[0], true)!;
                var ty = s.GetType();
                void Setze(string n, object v) { var feld = ty.GetField(n, F); if (feld != null) feld.SetValue(s, v); else ty.GetProperty(n, F)!.SetValue(s, v); }
                Setze("Land", "Nepal"); Setze("Bis", ab.AddYears(5).DayNumber);
                var liste = (IList)Activator.CreateInstance(listentyp)!; liste.Add(s); sperre[wer] = liste;
            }
            foreach (var q in k.Fragen.Offen.ToArray()) k.Fragen.NimmZurueck(q.Nr);
            thema.GetType().GetMethod("FrageAntrag", F)!.Invoke(thema, new object[] { f });
            var frage = k.Fragen.Offen.LastOrDefault();
            Console.WriteLine($"{fall}: Abreise {f.Abreise}, heute {k.Heute}, Leute {f.Leute.Count}; Frage {frage?.Art}, Text {frage?.Text.Schluessel}; Wahl: {string.Join(" | ", frage?.Antworten.Select(a => a.Schluessel) ?? Array.Empty<string>())}");
        }
    }
}
