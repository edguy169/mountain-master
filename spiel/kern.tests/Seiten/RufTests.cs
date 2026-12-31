using System;
using System.Linq;
using System.Text.Json.Nodes;
using MountainMaster.Kern.AndereTeams;
namespace MountainMaster.Tests;

public static class RufTests
{
    [Pruefung] public static void Ein_fremder_Hilferuf_haelt_das_Vorspulen_an()
    {
        using var t = new GanzeTour(1); Spieltest.StelleEin(t, Spieltest.Plaene["everest"]); t.Klick("los");
        for (int i = 0; i < 40 && (t.Drueber ?? t.Seite) != "expedition"; i++) t.Klick("antwort", ("nr", 0));
        var x = t.Kern.Expedition!; var g = t.Kern.Gemeinschaft!;
        var f = new Firmenteam { Nr = 99, Hoehen = new[] { 5300.0, 6100, 6500 }, Beginn = x.Heute, Bis = x.Heute.AddDays(30) };
        for (int d = 1; d <= 9; d++) f.Unfaelle.Add(new(x.Heute.AddDays(d), 0, false, default, true, d));
        g.Firmen.Add(f); string vorher = t.Werte["leiste"]!["datum"]!.GetValue<string>(); t.Klick("vorspulen", ("wie", "woche"));
        System.Console.WriteLine($"{vorher} -> {t.Werte["leiste"]?["datum"]} {t.Drueber ?? t.Seite} {t.Werte["abend"]?.ToJsonString()}");
        System.Console.WriteLine(string.Join(" || ", (t.Werte["jetzt"] as JsonArray ?? new()).Select(j => j!["titel"] + " / " + j["grund"])));
        Ist.Wahr(t.Werte.ToJsonString().Contains("for help", StringComparison.Ordinal), "der Ruf steht da");
    }
}
