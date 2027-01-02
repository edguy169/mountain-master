using System.Reflection;
using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Tests.Notfall;

namespace MountainMaster.Tests;

/// <summary>STABIL: Fehler, die feste Prüfungen bisher nur durch Zufall trafen.</summary>
public static class StabilTests
{
    private const BindingFlags Alles = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
    private static object? Rufe(object o, string name, params object?[] a) => (o.GetType().GetMethod(name, Alles) ?? throw new PruefungFehlt(name + " gibt es nicht")).Invoke(o, a);

    /// <summary>
    /// Während der kleinen Zwischenfrage (Seil noch holen oder kappen) gespeichert und geladen: Früher stand danach die Lage der Zwischenfrage als Anlass im Spiel,
    /// und die nächste Wahl am Berg stürzte in <c>Entscheidung.Stimme</c> ab. Auch ein Spielstand von damals muss weiterlaufen.
    /// </summary>
    [Pruefung]
    public static void Nach_dem_Laden_bei_der_kleinen_Zwischenfrage_geht_die_Tour_weiter()
    {
        foreach (bool alterStand in new[] { false, true })
        {
            using var l = NotfalltourTests.Eiger(1990, 2, weise: Spielweise.Selbst);
            var t = l.Tour; for (int i = 0; i < 20 && t.Frage is { } f; i++) t.Antworte(f.Rat.Nr);
            var klein = typeof(Bergtour).Assembly.GetType("MountainMaster.Kern.Entscheiden.Kleinfrage", true)!;
            typeof(Berggruppe).GetField("Klein", Alles)?.SetValue(l.Gruppe, Activator.CreateInstance(klein, Alles, null, new object[] { true, l.Gruppe.Leute[1].Nummer, 1, 1.0 }, null));
            Rufe(t, "StelleFrageWieder"); Ist.Wahr(t.Frage?.Lage == Lagenart.Zwischenfall, "die Zwischenfrage steht da");
            var stand = (JsonObject)JsonNode.Parse(t.Speichern().ToJsonString())!;
            if (alterStand) { var g = stand["gruppen"]![0]!; g["frage"] = 1; g["zahlen"]![0] = (int)Lagenart.Zwischenfall; }
            var neu = (Bergtour)Rufe(l.Kern, "LadeNahe", stand)!;
            Rufe(neu, "StelleFrageWieder"); Ist.Wahr(neu.Frage?.Lage == Lagenart.Zwischenfall, "nach dem Laden steht dieselbe Frage da");
            neu.Antworte(1);
            for (int i = 0; i < 200 && (neu.Frage is not null || neu.Schritt() || neu.Frage is not null); i++) if (neu.Frage is { } f) { Ist.Wahr(f.Lage != Lagenart.Zwischenfall, "die Frage kommt nicht noch einmal"); neu.Antworte(f.Rat.Nr); }
        }
    }

    /// <summary>Wird bei offener Zwischenfrage die Last abgenommen oder der Weg durch den Hang geändert, darf aus ihr keine Wahl am Berg werden.</summary>
    [Pruefung]
    public static void Eine_zurueckgenommene_Zwischenfrage_wird_wieder_dieselbe()
    {
        using var l = NotfalltourTests.Eiger(1990, 2, weise: Spielweise.Selbst);
        var t = l.Tour; for (int i = 0; i < 20 && t.Frage is { } f; i++) t.Antworte(f.Rat.Nr);
        var klein = typeof(Bergtour).Assembly.GetType("MountainMaster.Kern.Entscheiden.Kleinfrage", true)!;
        typeof(Berggruppe).GetField("Klein", Alles)!.SetValue(l.Gruppe, Activator.CreateInstance(klein, Alles, null, new object[] { true, l.Gruppe.Leute[1].Nummer, 1, 1.0 }, null));
        Rufe(t, "StelleFrageWieder"); Rufe(t, "FrageZurueck", l.Gruppe); Ist.Wahr(t.Frage is null, "zurückgenommen");
        t.Schritt(); Ist.Wahr(t.Frage?.Lage == Lagenart.Zwischenfall, "sie kommt wieder"); t.Antworte(1);
        for (int i = 0; i < 200 && (t.Frage is not null || t.Schritt() || t.Frage is not null); i++) if (t.Frage is { } f) { Ist.Wahr(f.Lage != Lagenart.Zwischenfall, "und nicht noch einmal"); t.Antworte(f.Rat.Nr); }
    }
}
