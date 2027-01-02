using System.Text.Json.Nodes;

namespace MountainMaster.Kern.Seiten.Spiel;

/// <summary>Das Wort neben einem Kopf: zuerst was ihm fehlt, sonst wie müde er ist. Die Farbe dahinter und das Wort entscheidet <see cref="Zustandsbild"/>.</summary>
internal static class Zustandstext
{
    private static JsonObject Z(string text, string art) => new() { ["text"] = text, ["art"] = art };
    private static string T(Texte t, string schluessel) => t.Hole(TextRef.Von(schluessel));

    public static JsonObject Tot(Texte t) => Z(T(t, "seite.spiel_z_tot"), "achtung");

    /// <param name="k">Nichts heißt, ihm fehlt nichts.</param>
    public static JsonObject Von(Texte t, Koerper? k, bool verschweigt = false)
    {
        if (k is null) return Z(T(t, "seite.spiel_z_ausgeruht"), "ok");
        if (k.Tot) return Tot(t);
        // Wer seine Höhenkrankheit verschweigt, dem sieht man sie nicht an, bis es jemand merkt (P175, FIX-15 D)
        if (Zustandsbild.Leiden(k).Where(a => !verschweigt || a != Zustandsart.Hoehenkrankheit).ToArray() is { Length: > 0 } l) return Z(string.Join(", ", l.Select(a => T(t, Koerpertexte.Schluessel(a)))), "achtung");
        return Zustandsbild.Muede(k) switch { Ermuedung.Ausgeruht => Z(T(t, "seite.spiel_z_ausgeruht"), "ok"), Ermuedung.Muede => Z(T(t, "seite.spiel_z_muede"), "ok"), _ => Z(T(t, "seite.spiel_z_erschoepft"), "achtung") };
    }
}
