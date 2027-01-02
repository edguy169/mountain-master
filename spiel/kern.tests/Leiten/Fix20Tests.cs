using System.Text.RegularExpressions;
using MountainMaster.Kern.Leiten;
using MountainMaster.Tests.Eichen;
using MountainMaster.Tests.Seiten;
using MountainMaster.Tests.Welt;

namespace MountainMaster.Tests.Leiten;

/// <summary>FIX-20: Lasten, die in Lager 2 liegen blieben, und der Everest über den Nordsattel.</summary>
public static class Fix20Tests
{
    /// <summary>Über der Höhe, in der man sich erholt, wird keiner mehr ganz ausgeruht. Wer dort genug Kraft hat, trägt trotzdem weiter und zieht weiter hinauf, sonst bleiben die Lasten liegen.</summary>
    [Pruefung]
    public static void Hoch_oben_wird_auch_ohne_Ausruhen_getragen()
    {
        var regeln = new Basislagerregeln(JahrTests.Daten["expedition"]); int getragen = 0, gezogen = 0;
        for (int i = 0; i < 12; i++)
        {
            var (e, berg, _) = ExpeditionTests.Baue(i, 12, 20, basis: 5300, gipfel: 8850);
            while (e.Stand == Expeditionsstand.Laeuft)
            {
                var v = e.Vorschlag();
                foreach (var a in v.Where(a => a.Von > 0 && a.Nach == a.Von + 1))
                {
                    var t = e.Da.First(x => x.Nummer == a.Wer); var k = t.M.Koerper;
                    if (e.Plan.Hoehen[a.Von - 1] <= regeln.ErholungBis || k.Energie >= .88 * k.Obergrenze) continue;
                    if (a.Was == Tagwerk.LastenTragen) getragen++; if (a.Was == Tagwerk.ZumLager) gezogen++;
                }
                e.Tag(v);
            }
        }
        Console.WriteLine($"       hoch oben nicht ausgeruht: {getragen} mal getragen, {gezogen} mal weitergezogen");
        Ist.Wahr(getragen > 0, "Lasten gehen auch von hohen Lagern weiter");
        Ist.Wahr(gezogen > 0, "auch weitergezogen wird von hohen Lagern");
    }

    /// <summary>Am Nordsattel plante der Leiter Zelte so hoch, dass dort nie jemand bauen kann, und fand dann keinen brauchbaren Plan.</summary>
    [Pruefung]
    public static void Ueber_den_Nordsattel_gibt_es_einen_Plan_der_sich_bauen_laesst()
    {
        foreach (string s in new[] { "u", "a", "o" })
        {
            var aus = new StringWriter(); Bergmessung.Spur($"r_everest_nord_{s}", 0, "", 1, aus);
            var m = Regex.Match(aus.ToString(), @"Lager ([\d/]+), Plan \d+ Tage \(Aufbau (\d+)");
            Ist.Wahr(m.Success, $"{s}: ein Plan entsteht");
            var lager = m.Groups[1].Value.Split('/').Select(int.Parse).ToArray(); Console.WriteLine($"       {s}: Lager {m.Groups[1].Value}, Aufbau {m.Groups[2].Value}");
            Ist.Wahr(int.Parse(m.Groups[2].Value) < Aufbauplaner.Nie, $"{s}: die Lager lassen sich bauen");
            Ist.Wahr(lager[^1] < 8450, $"{s}: kein Lager, in das niemand angepasst genug kommt");
        }
    }
}
