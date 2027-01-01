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
    public static string Land(string deutsch) => Schluessel("karriere_ruhm.land_" + deutsch.ToLowerInvariant().Replace("ö", "oe").Replace("ä", "ae").Replace("ü", "ue").Replace("ß", "ss"));
    /// <summary>Der Name einer Gegend. In den Daten steht er deutsch, für die, die auf Englisch anders heißen, gibt es einen Text.</summary>
    public static string Gebiet(Texte t, Berginfo b) { string s = "karriere_ruhm.gebiet_" + b.Gebiet.ToString(System.Globalization.CultureInfo.InvariantCulture); return t.Gibt(s) ? Schluessel(s) : b.Gebietsname; }
    /// <summary>Ein ganzer Satz mit eigenen Werten, der in einem anderen steht.</summary>
    public static string Verpackt(TextRef t) => "@" + t.Schluessel + string.Concat(t.Werte.Select(w => $"|{w.Key}={w.Value}"));
    public static string Satz(Texte t, TextRef r)
    {
        return t.Hole(r).TrimEnd();
    }
}
