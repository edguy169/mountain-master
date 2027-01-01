using System.Collections;
using MountainMaster.Kern.Karriere;
namespace Redwm;

public static partial class Befehle
{
    public static void Namensfund(int saat, int runden)
    {
        var w = Welt.Neu(saat, 300); FragtSeiten.Fragt = false;
        for (int r = 0; r < runden; r++) w.K.Weiter(20);
        FragtSeiten.Fragt = true; var ziel = w.K.Heute.AddDays(60); int n = 0;
        while (w.K.Heute < ziel && n++ < 400)
        {
            w.K.Weiter(1);
            foreach (var q in w.K.Fragen.Offen.ToArray())
            {
                if (q.Art == "ruhm/routenname")
                {
                    Console.WriteLine($"{w.K.Heute}: Frage nach dem Routennamen, Angabe {q.Angabe.Replace("\n", " | ")}, Antworten {q.Antworten.Count}: {string.Join(" ; ", q.Antworten.Select(a => a.ToString()))}");
                    var routen = Thema(w.K, "Ruhm"); var k = w.K; var ich = k.Bestand[k.Spieler].Kletterer;
                    Console.WriteLine($"Spieler: Land {ich.Land}, Nachname {ich.Nachname}");
                    var teile = q.Angabe.Split('\n'); var namen = (IDictionary)Feld(routen, "_routennamen")!;
                    var vergeben = namen.Keys.Cast<string>().Where(x => x.StartsWith(teile[0] + "|")).Select(x => (string)namen[x]!).ToList();
                    Console.WriteLine($"an diesem Berg von Kletterern vergebene Namen: {vergeben.Count}: {string.Join(", ", vergeben)}");
                    Console.WriteLine($"Routen an diesem Berg in der Fernansicht: {string.Join(", ", k.Fern.Routen(teile[0]).Select(x => x.Name))}");
                    // der Spieler wählt "andere" dreimal
                    for (int i = 0; i < 3; i++)
                    {
                        var f = w.K.Fragen.Offen.First(x => x.Art == "ruhm/routenname"); w.K.Fragen.Beantworte(f.Nr, 0);
                        var neu = w.K.Fragen.Offen.FirstOrDefault(x => x.Art == "ruhm/routenname");
                        Console.WriteLine($"nach Antwort 1: {(neu is null ? "keine neue Frage" : $"neue Frage mit {neu.Antworten.Count} Antworten, Angabe {neu.Angabe.Replace("\n", " | ")}")}");
                        if (neu is null) break;
                    }
                    return;
                }
                w.K.Fragen.Beantworte(q.Nr, q.Vorschlag);
            }
        }
        Console.WriteLine($"keine Namensfrage bis {w.K.Heute}");
    }
}
