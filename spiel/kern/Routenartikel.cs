using System.Text.RegularExpressions;

namespace MountainMaster.Kern;

/// <summary>Ein Routenname mitten im Satz: für die Vaudrin-Route, for the Vaudrin Route. Eigennamen ohne Gattungswort bleiben ohne Artikel (WM-NACHFIX, 5I N12).</summary>
public static class Routenartikel
{
    private const RegexOptions O = RegexOptions.Compiled | RegexOptions.CultureInvariant;
    private static readonly Regex Englisch = new(@"\b(?:Route|Ridge|Face|Wall|Pillar|Flank|Buttress|Spur|Couloir|Gully|Chimney|Crack|Corner|Direttissima|Traverse|Path|Trail|Glacier|Rib|Edge|Arête|Slab|Slabs|Way|Normal Route.*|Direct)$", O);
    private static readonly Regex Die = new(@"(?:route|führe|wand|flanke|kante|rinne|rippe|direttissima|verschneidung|überschreitung|platte|schlucht|normalroute)$", O | RegexOptions.IgnoreCase), Den = new(@"(?:grat|pfeiler|weg|steig|sporn|kamin|riss|gletscher|rücken|aufstieg)$", O | RegexOptions.IgnoreCase), Das = new(@"couloir$", O | RegexOptions.IgnoreCase);

    /// <summary>Im Deutschen im vierten Fall, also nach für, über und auf.</summary>
    public static string Mit(string name, bool englisch)
    {
        string kopf = Regex.Split(name, @"[,(:]| (?:vom|von|über|ab|am|zum|zur|durch|from|via|over|by|to|of|on|with|up) ")[0].TrimEnd(); if (kopf.Length == 0) return name;
        if (englisch) return kopf.StartsWith("the ", StringComparison.OrdinalIgnoreCase) || !Englisch.IsMatch(kopf) ? name : "the " + name;
        if (Regex.IsMatch(kopf, "^(?:der|die|das|den) ", RegexOptions.IgnoreCase)) return name; string letztes = kopf.Split(' ')[^1]; return Die.IsMatch(letztes) ? "die " + name : Den.IsMatch(letztes) ? "den " + name : Das.IsMatch(letztes) ? "das " + name : name;
    }
}
