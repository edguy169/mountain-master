namespace MountainMaster.Kern.Karriere.Ruhm;

/// <summary>Die Texte des Themas. Ein Wert darin kann selbst ein Text sein, etwa ein Land, dann beginnt er mit @. Den fertigen Satz macht <see cref="Satz"/>.</summary>
public static class Ruhmtexte
{
    public static TextRef Von(string name, params (string, object)[] werte) => TextRef.Von(name, werte);
    /// <summary>Der Name einer Stufe oder Art, zum Beispiel <c>Szenestufe.Star</c> oder <c>Chronikart.NeueRoute</c>.</summary>
    public static TextRef Name(Enum art) => Von(art switch
    {
        Szenestufe => "karriere_ruhm.szenestufe_", Bekanntheit => "karriere_ruhm.bekanntheit_", Einstellung => "karriere_ruhm.einstellung_", Karrierestand => "karriere_ruhm.karrierestand_", Chronikart => "karriere_ruhm.chronikart_", Leistungsart => "karriere_ruhm.leistungsart_",
        Tourausgang => "karriere_ruhm.tourausgang_", Chronikrolle => "karriere_ruhm.chronikrolle_", Ehrenart => "karriere_ruhm.ehrenart_", Vermarktung => "karriere_ruhm.vermarktung_", _ => throw new ArgumentException("Dafür gibt es keinen Namen: " + art.GetType().Name),
    } + art.ToString().ToLowerInvariant());
    /// <summary>Der Name eines Sammelziels, Kennung wie in <see cref="Sammelstand"/>.</summary>
    public static TextRef Liste(string id) => Von("karriere_ruhm.liste_" + id);
    public static string Schluessel(string schluessel) => "@" + schluessel;
    /// <summary>Ein Land mit seinem deutschen Namen aus daten/genehmigungen.json.</summary>
    public static string Land(string deutsch) => Schluessel("karriere_ruhm.land_" + deutsch.ToLowerInvariant().Replace("ö", "oe").Replace("ä", "ae").Replace("ü", "ue"));
    /// <summary>Ein ganzer Satz mit eigenen Werten, der in einem anderen steht.</summary>
    public static string Verpackt(TextRef t) => "@" + t.Schluessel + string.Concat(t.Werte.Select(w => $"|{w.Key}={w.Value}"));
    public static string Satz(Texte t, TextRef r)
    {
        if (r.Werte.Values.All(w => !w.StartsWith('@'))) return t.Hole(r).TrimEnd();
        return t.Hole(new TextRef(r.Schluessel, r.Werte.ToDictionary(w => w.Key, w => w.Value.StartsWith('@') ? Innen(w.Value[1..].Split('|')) : w.Value))).TrimEnd();
        string Innen(string[] teile) => t.Hole(new TextRef(teile[0], teile.Skip(1).Select(x => x.Split('=', 2)).ToDictionary(x => x[0], x => x[1])));
    }
}
