using System.Text.Json.Nodes;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Seiten;
using MountainMaster.Tests.Rettung;
using static MountainMaster.Tests.Fix14.Notprobe14;

namespace MountainMaster.Tests.Fix15;

/// <summary>FIX-15 Teil B: Was auf Touren beim Spieler nicht ankam.</summary>
public static class TourenFix15Tests
{
    private static Spieltest.Plan Wand(int leute, string stufe) => new("massiv_09_yosemite", Spieltest.ElCap, "Nose", 1975, 6, "Alpine style", false, leute, stufe);
    /// <summary>Ein Schritt über die Knöpfe. Falsch, wenn die Tour vorbei ist.</summary>
    private static bool Geh(GanzeTour t)
    {
        if (Hier(t) == Seitennamen.AmBerg) t.Klick("wahl", ("nr", Wahl(t)[0].Nr)); else if (Hier(t) == Seitennamen.Frage) t.Klick("antwort", ("nr", 0)); else if (Hier(t) == Seitennamen.Expedition && (t.Werte["jetzt"] as JsonArray)?.FirstOrDefault(x => x!["knoepfe"]!.AsArray().Count > 0) is { } j) t.Klick("jetzt", ("nr", j["nr"]!.DeepClone()), ("knopf", 0)); else return false; return true;
    }
    private static int An(GanzeTour t) => Array.FindIndex(t.Werte["vorn"]!.AsArray().ToArray(), x => x!["an"]!.GetValue<bool>());

    /// <summary>Fund 26: Der Spieler sagt, wer vorsteigt, auch nach einem Fehlversuch. Ohne Wahl bleibt es beim Besten. Der Gewählte steigt dann wirklich vor, auch nach dem Laden.</summary>
    [Pruefung]
    public static void Der_Spieler_waehlt_wer_vorsteigt()
    {
        int gewaehlt = 0, wirklich = 0, nachFehl = 0, grau = 0;
        foreach (var (leute, stufe) in new[] { (2, "Strong"), (3, "Strong"), (2, "Elite") }) for (int nr = 1; nr <= 6 && (gewaehlt < 6 || wirklich < 3 || nachFehl < 1); nr++)
        {
            using var t = new GanzeTour(nr); Spieltest.Stufe = stufe; try { Spieltest.StelleEin(t, Wand(leute, stufe)); } finally { Spieltest.Stufe = null; } t.Klick("los"); if (Hier(t) == Seitennamen.Frage) t.Klick("antwort", ("nr", 0));
            for (int n = 0; n < 150 && Hier(t) != "bericht"; n++)
            {
                if (Hier(t) == Seitennamen.AmBerg && t.Werte["vorn"]!.AsArray() is { Count: > 1 } v)
                {
                    grau += v.Count(x => !x!["geht"]!.GetValue<bool>()); int vorher = An(t), neu = Array.FindIndex(v.ToArray(), x => x!["geht"]!.GetValue<bool>() && !x["an"]!.GetValue<bool>()); Ist.Wahr(vorher >= 0, "einer ist vorgeschlagen");
                    if (neu >= 0)
                    {
                        bool gescheitert = t.Kern.Bergtour!.Frage?.Lage == Lagenart.Gescheitert; var wer = t.Kern.Bergtour.Vorsteigen[neu].Nummer; string vor = t.Werte.ToJsonString(); t.Klick("vorn", ("nr", neu)); Ist.Gleich(Seitennamen.AmBerg, Hier(t), "man bleibt bei der Frage"); Ist.Gleich(neu, An(t), "der Gewählte steht an"); gewaehlt++; if (gescheitert) nachFehl++;
                        t.Lade(); Ist.Gleich(neu, An(t), "auch nach dem Laden");
                        // Beim nächsten Weiter klettert er an dieser Stelle wirklich vorn
                        int knopf = Array.FindIndex(t.Werte["wahl"]!.AsArray().ToArray(), w => w!["geht"]!.GetValue<bool>() && w["name"]!.GetValue<string>() is "Go on" or "Carry on" or "Try again"); if (knopf >= 0)
                        {
                            var wo = t.Kern.Bergtour!.VorsteigenAn!.Value; int? vorn = null; t.Kern.Bergtour.StiegVor = (an, x) => { if (an == wo) vorn ??= x; }; t.Klick("wahl", ("nr", t.Werte["wahl"]![knopf]!["nr"]!.GetValue<int>()));
                            if (vorn is not null) { Ist.Gleich(wer, vorn.Value, "er steigt vor"); wirklich++; }
                            continue;
                        }
                    }
                }
                if (!Geh(t)) break;
            }
        }
        Console.WriteLine($"       {gewaehlt} mal gewählt, {nachFehl} nach einem Fehlversuch, {wirklich} mal nachgesehen, {grau} mal wollte einer nicht"); Ist.Wahr(gewaehlt >= 3 && wirklich >= 1 && nachFehl >= 1, "die Wahl kommt vor, auch nach einem Fehlversuch");
    }
}
