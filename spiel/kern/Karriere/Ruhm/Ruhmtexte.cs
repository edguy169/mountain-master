namespace MountainMaster.Kern.Karriere.Ruhm;

/// <summary>Die Texte des Themas. Ein Wert darin kann selbst ein Text sein, etwa ein Land, dann beginnt er mit @. Den fertigen Satz macht <see cref="Satz"/>.</summary>
public static class Ruhmtexte
{
    public static TextRef Von(string name, params (string, object)[] werte) => TextRef.Von("karriere_ruhm." + name, werte);
    /// <summary>Der Name einer Stufe oder Art, zum Beispiel <c>Szenestufe.Star</c> oder <c>Chronikart.NeueRoute</c>.</summary>
    public static TextRef Name(Enum art) => Von(art.GetType().Name.ToLowerInvariant() + "_" + art.ToString().ToLowerInvariant());
    public static string Schluessel(string schluessel) => "@" + schluessel;
    /// <summary>Ein Land mit seinem deutschen Namen aus daten/genehmigungen.json.</summary>
    public static string Land(string deutsch) => Schluessel("karriere_ruhm.land_" + deutsch.ToLowerInvariant().Replace("ö", "oe").Replace("ä", "ae").Replace("ü", "ue"));
    public static string Satz(Texte t, TextRef r) => t.Hole(r.Werte.Values.All(w => !w.StartsWith('@')) ? r : new TextRef(r.Schluessel, r.Werte.ToDictionary(w => w.Key, w => w.Value.StartsWith('@') ? t.Hole(TextRef.Von(w.Value[1..])) : w.Value)));
}
