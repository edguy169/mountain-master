using System.Text.RegularExpressions;

namespace MountainMaster.Kern;

/// <summary>
/// Der Artikel vor einem Berg (Auftraggeber, 01.01.2027): „the Eiger“, aber „Everest“, und auf Deutsch „am Eiger“, „an der Jungfrau“. In den Texten steht hinter der Lücke, was gebraucht wird, etwa {ziel!the} oder {ziel!zu}.
/// Auf Englisch haben nur wenige Berge einen, meistens die aus den Alpen, auf Deutsch fast alle. Was kein Berg ist, etwa eine Durchquerung, bekommt keinen.
/// </summary>
public static class Bergartikel
{
    private const RegexOptions O = RegexOptions.CultureInvariant;
    private static readonly Regex Keiner = new(@"^((The|La|Le|Les|El|Il|Lo|Los|Las|Ski|Solo|Unsupported|Full) |L['’])\S| (und|and) (?=\p{Lu}\S+( \p{Lu}\S+)*$)|\b(Crossing|Traverse|Expedition|Recreation|objectives|area|Rim)\b|[,.]|^(Grönland|Südgeorgien|Alaska|New Zealand's)\b", O);
    /// <summary>Die Orte der Abenteuer ohne Klettern: die Gobi, aber der Südpol.</summary>
    private static readonly Regex Abenteuerin = new(@"^(Sahara|Ténéré|Gobi|Taklamakan|Wüste Thar|Antarktis|Südinsel)\b", O), Abenteuereis = new(@"^(Südliches|Nördliches) Inlandeis", O), AbenteuerEnglisch = new(@"^(Ténéré|Gobi|Taklamakan|Thar Desert|South Pole|North Pole|Jostedalsbreen|(Southern|Northern) Patagonian Icefield)$", O);
    /// <summary>Ein Abenteuer, das nach einem Weg heißt: auf der Tour „Grönland längs“. In einer Wüste ist man, nicht an ihr (NACHSCHUB).</summary>
    private static readonly Regex Wegname = new(@"^(Grönland (quer|längs)|Alaska bis Yukon|Amazonas zu Fuß|Grand Canyon hin und zurück|Südgeorgien auf |(Sahara|Antarktis) von |Südliches Inlandeis längs$)", O), Wueste = new(@"^(Ténéré|Gobi|Taklamakan|Wüste Thar)$", O);
    private static readonly Regex Englisch = new(@"^(Aiguilles?|Dent|Grand|Grandes?|Petite?s?|Barre|Dômes?|Pique|Pointe|Pigne|Rocher|Tre Cime|Cinque Torri|Campanile|Crozzon|Crast'|Cimon|Cuerno|Mallos|Tofana|Tour|Old Man|Pic du|Pic Luigi|Torre (Trieste|Central|Sur|Norte))\b"
        + @"|(?i:horn|spitzen?|wand|wände|kogel|kofel|kopf|stock|stöcke|stuhl|stein|hütl|nadeln?|fluh|mies|glockner|venediger|priel|kugel|bank|kirchl|feiler|wanner|kalter|könig|gall|türme|turm|turms|Höhe|höhe|zinnen?|Halt|Flue|Spitze|Turm|Mandl|Dachstein|Möseler)$"
        + @"|\b(Alps|Mountains|Highlands|Pyrenees|Dolomites|Tatras|Carpathians|Rockies|Andes|Cascades)$|^(Eiger|Jungfrau|Mönch|Ortler|Dom|Liskamm|Alphubel|Watzmann|Olperer|Similaun|Nordend|Trugberg|Marmolada|Maladeta|Totem Pole|Nameless Tower|Muztagh Tower|Great Trango Tower|Leaning Tower|Lotus Flower Tower|Stawamus Chief|Marble Wall|Painted Wall|Escalès Wall|Vajolet Towers|Early Winters Spires|Serra Peaks|Scott Island towers|Meteora Towers|Moose's Tooth|Giant's Castle)$", O);
    private static readonly Regex Mehrere = new(@"^(Grandes Jorasses|Petites|Aiguilles|Dômes|Tre|Cinque|Mallos|Drei|Nideggener)\b|(?i:Towers|Spires|Peaks|Dihedrals|spitzen|stöcke|türme|wände|berge|hörner|zinnen|nadeln)$", O);
    private static readonly Regex Weiblich = new(@"^(Aiguille|Dent|Grande|Petite|Barre|Pique|Pointe|Pigne|Aguja|Punta|Cima|Tofana|Crast'|Tour|Annapurna|Nanda|Ama|Marmolada|Maladeta|Bellavista|Santa|Jungfrau|Vysoká|Škrlatica|Zamarła|Jastrabia|Uschba|Ushba)\b|(?i:spitze|wand|Wall|nadel|fluh|Flue|kugel|bank|Halt|höhe|Höhe|zinne|Zinne|mies|Palisade|Pyramid|Column|Citadel)$", O);
    private static readonly Regex Saechlich = new(@"(?i:horn|hütl|kirchl|mandl|nordend|joch|eck|massif|massiv)$", O), Eigenschaft = new(@"^(Groß|Klein|Hoh|Hinter|Vorder|Mittler|Ober|Unter|Westlich|Östlich|Nördlich|Südlich)(er|es|e) (?=\p{Lu})", O);

    private static readonly Regex MehrereImDativ = new(@"((?i:stöcke|türme|wände|berge|hörner))$", O);
    private static readonly Regex Zwischen = new(@" (mit|und|am) (?=\p{Lu})", O);
    /// <summary>Der Name, wie er nach dem Wort steht, das in der Lücke verlangt ist.</summary>
    /// <param name="wie">the auf Englisch. Auf Deutsch der Fall (der, den, dem) oder das Wort davor (zu, bei, an, von).</param>
    public static string Mit(string name, string wie)
    {
        if (name.IndexOf(" (", StringComparison.Ordinal) is > 0 and var zusatz) name = name[..zusatz]; if (wie == "the") name = Zwischen.Replace(name, m => m.Value switch { " mit " => " with ", " und " => " and ", _ => " on " });      // der Zusatz in Klammern steht nicht mitten im Satz (TEXTE 3)
        // „Grand Capucin, Voie des Suisses“ heißt im Satz „zum Grand Capucin, Voie des Suisses“, und geht der Satz weiter, kommt dahinter ein Komma (TEXTE 3)
        if (name.IndexOf(", ", StringComparison.Ordinal) is > 0 and var route && !name[..route].Contains('.')) return Mit(name[..route], wie) + name[route..] + Texte.Beisatz;
        int ende = name.IndexOfAny(new[] { '(', '/' }); string kern = (ende > 0 ? name[..ende] : name).Trim(); if (wie == "the" && kern.StartsWith("the ", StringComparison.Ordinal)) return name;      // der Artikel steht schon dabei
        bool ohne = kern.Length == 0 || Keiner.IsMatch(kern); if (wie == "the") return !ohne && (Englisch.IsMatch(kern) || AbenteuerEnglisch.IsMatch(kern)) ? "the " + name : name;
        if (Wegname.IsMatch(kern) && wie switch { "an" or "bei" => "auf der Tour ", "zu" => "auf die Tour ", "von" => "von der Tour ", "der" or "den" => "die Tour ", "dem" => "der Tour ", _ => null } is { } tour) return tour + name; if (wie == "an" && Wueste.IsMatch(kern)) wie = "in";
        string davor = wie is "der" or "den" or "dem" ? "" : wie; if (ohne) return davor.Length > 0 ? davor + " " + name : name;
        bool viele = Mehrere.IsMatch(kern), frau = !viele && (Weiblich.IsMatch(kern) || Abenteuerin.IsMatch(kern)), ding = !viele && !frau && (Saechlich.IsMatch(kern) || Abenteuereis.IsMatch(kern)); char fall = wie == "der" ? 'n' : wie == "den" ? 'a' : 'd';
        // „Großer Priel“ heißt im Satz „der Große Priel“ oder „am Großen Priel“
        name = Eigenschaft.Replace(name, m => m.Groups[1].Value + (fall == 'd' || viele || fall == 'a' && !frau && !ding ? "en " : "e "), 1);
        if (viele && fall == 'd') name = MehrereImDativ.Replace(name, "$1n");      // „an den Wendenstöcken“
        string artikel = viele ? fall == 'd' ? "den" : "die" : frau ? fall == 'd' ? "der" : "die" : ding ? fall == 'd' ? "dem" : "das" : fall == 'n' ? "der" : fall == 'a' ? "den" : "dem";
        string zusammen = (davor, artikel) switch { ("", _) => artikel, ("zu", "dem") => "zum", ("zu", "der") => "zur", ("bei", "dem") => "beim", ("an", "dem") => "am", ("von", "dem") => "vom", _ => davor + " " + artikel }; return zusammen + " " + name;
    }

    /// <summary>„in der Schweiz“, „in den USA“, „in Frankreich“. Das Land kommt mit seinem Artikel an.</summary>
    public static string InLand(string land) => land.StartsWith("die ", StringComparison.Ordinal) ? (land.EndsWith("USA", StringComparison.Ordinal) ? "in den " : "in der ") + land[4..] : "in " + land;
}
