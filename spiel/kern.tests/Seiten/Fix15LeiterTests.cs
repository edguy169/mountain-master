using System.Linq;
using System.Reflection;
using System.Text.Json.Nodes;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Seiten;

namespace MountainMaster.Tests;

/// <summary>FIX-15 C: Der Leiter wird gefragt.</summary>
public static class Fix15LeiterTests
{
    private static string S(JsonNode? n) => n!.GetValue<string>();
    private static string Hier(GanzeTour t) => t.Drueber ?? t.Seite;
    private static Expedition Ex(GanzeTour t) => t.Kern.Expedition!;
    private static string[] Antworten(GanzeTour t) => t.Werte["antworten"]!.AsArray().Select(S).ToArray();

    /// <summary>Spielt, bis die Seite nach dem Gipfeltag fragt.</summary>
    private static GanzeTour? BisZumGipfeltag()
    {
        foreach (int saat in new[] { 3, 5, 11, 2, 7, 13, 17, 19, 23, 29 })
        {
            var t = Fix13BKnoepfeTests.Everest(saat); Fix13BKnoepfeTests.Setze(Ex(t), "Funk", true);
            for (int i = 0; i < 400 && t.Kern.Expedition is { Stand: Expeditionsstand.Laeuft }; i++)
            {
                // Steht das letzte Lager, schickt der Leiter die Gesunden selbst los
                if (t.Kern.Expedition is { Angriff: null } e && e.NaechstesLager > e.Letztes) e.SchickeZumGipfel(e.Da.Where(l => !l.Hochtraeger && !l.BleibtUnten && !l.WarOben && !l.M.Spieler).Take(4).Select(l => l.Nummer).ToArray());
                if (Hier(t) == Seitennamen.Frage) { if (S(t.Werte["titel"]).StartsWith("Summit", System.StringComparison.Ordinal)) return t; t.Klick("antwort", ("nr", 0)); }
                else if (Hier(t) == Seitennamen.Expedition) t.Klick("vorspulen", ("wie", "tag"));
                else break;
            }
            t.Dispose();
        }
        return null;
    }

    [Pruefung]
    public static void Am_Gipfeltag_wird_der_Leiter_gefragt()
    {
        using var t = BisZumGipfeltag() ?? throw new PruefungFehlt("nie nach dem Gipfeltag gefragt");
        var vorher = S(t.Werte["titel"]); var a = Antworten(t); Console.WriteLine($"       {vorher}: {string.Join(" / ", a)}");
        Ist.Wahr(a.Length >= 3 && a[1].Contains("earlier", System.StringComparison.Ordinal) && a[2].Contains("later", System.StringComparison.Ordinal), "früher oder später");
        t.Klick("antwort", ("nr", 2)); Ist.Wahr(S(t.Werte["titel"]) != vorher, "eine Stunde später steht da: " + S(t.Werte["titel"]));
        if (Antworten(t).Length > 3) { t.Klick("antwort", ("nr", 3)); Ist.Wahr(Antworten(t)[3].Contains("call them down", System.StringComparison.Ordinal), Antworten(t)[3]); }
        t.Lade(); t.Klick("antwort", ("nr", 0)); Ist.Wahr(Hier(t) != Seitennamen.Frage || !S(t.Werte["titel"]).StartsWith("Summit", System.StringComparison.Ordinal), "einmal genügt");
    }

    [Pruefung]
    public static void Beim_beschaedigten_Seil_hat_man_die_Wahl()
    {
        using var t = Fix13BKnoepfeTests.Everest(5); Fix13BKnoepfeTests.Tage(t, 12); var x = Ex(t);
        int k = Enumerable.Range(1, x.Letztes).FirstOrDefault(i => x.Lager[i].Steht); Ist.Wahr(k > 0, "ein Lager steht");
        var gesehen = typeof(Expedition).GetMethod("SeilschadenGesehen", BindingFlags.NonPublic | BindingFlags.Instance) ?? throw new PruefungFehlt("ein Schaden am Seil stellt keine Frage");
        Fix13BKnoepfeTests.Setze(x.Lager[k], "SeileFraglich", true); gesehen.Invoke(x, new object[] { k, x.Da.ToList() });
        Ist.Wahr(x.Seilfrage == k, "es wird gefragt"); var am = typeof(Expedition).GetMethod("AmSeil", BindingFlags.NonPublic | BindingFlags.Instance)!; var wer = x.Da.First();
        var hinauf = new Tagesauftrag(wer.Nummer, Tagwerk.LastenTragen, k - 1, k);
        Ist.Gleich(Tagwerk.LastenTragen, ((Tagesauftrag)am.Invoke(x, new object[] { hinauf })!).Was, "ohne Antwort wie bisher");
        x.AntworteSeil(Seilwahl.ErstFlicken); Ist.Gleich(Tagwerk.SeilePruefen, ((Tagesauftrag)am.Invoke(x, new object[] { hinauf })!).Was, "erst flicken");
        Ist.Wahr(x.Seilfrage is null, "einmal gefragt");
        t.Lade(); Ist.Gleich(Seilwahl.ErstFlicken, Ex(t).Lager[k].Seilwahl, "auch nach dem Laden");
    }
}
