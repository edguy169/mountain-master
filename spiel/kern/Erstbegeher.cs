using System.Text.RegularExpressions;

namespace MountainMaster.Kern;

/// <summary>
/// Wer eine Route zuerst gemacht hat. In den Karten stehen dort auf Deutsch auch Tag, Uhrzeit und Anmerkungen. Auf der Seite stehen nur die Namen, das Jahr steht schon davor (WM-NACHFIX, 5B N5).
/// </summary>
public static class Erstbegeher
{
    private const RegexOptions O = RegexOptions.Compiled | RegexOptions.CultureInvariant;
    private static readonly Regex Klammern = new(@"\s*\([^()]*\)", O);
    /// <summary>Ab hier geht es um etwas anderes als die Namen.</summary>
    private static readonly Regex Rest = new(@"(?:\s*[,;:]\s*|\s+)(?:\d|(?:am|im|vom|gegen|bis|nach|ohne|allein|später|danach|zuvor|heute|höchster|abgeschlossen|abgebrochen|Abbruch|Gipfel|Ostgipfel|Ende|Anfang|Mitte|Frühjahr|Sommer|Herbst|Winter|Leiter|Leiterin|Alpinstil|Belagerungsstil|BMC|erste[nr]?|zweite|dritte|dieselbe|die heutige|nur|beide|stieg|leitete|weitere|tags darauf|genannt|Datum|behauptet|erstmals|vermutlich|laut|Erfolg|Namen|Trainer|Höchstpunkt|Partner|erreichten|gescheitert|ausgebaut|Januar|Februar|März|April|Mai|Juni|Juli|August|September|Oktober|November|Dezember)\b).*$|;.*$|(?<=\p{Ll}{3})\.\s.*$", O | RegexOptions.Singleline);
    /// <summary>Hier steht gar kein Name, nur dass man ihn nicht kennt oder woanders nachsehen soll.</summary>
    private static readonly Regex Keiner = new(@"^(?:unbekannt|Unbekannt|nicht|Nicht|wie|siehe|Erstbegeher|Erbauer|Versuch|Datum|Namen?|die Seiten)\b", O);
    private static readonly (Regex Was, string Wird)[] Woerter =
    {
        (new(@"^(?:[\p{L}\-]+ )*?[\p{L}\-]*[Ee]xpedition (?:unter|um|von) ", O), "expedition led by "), (new(@"^(?:[\p{L}\-]+ )*?(?:Gruppe|Mannschaft|Seilschaft|Team) (?:unter|um|von) ", O), "party led by "), (new(@",? [\p{L}\-]+ische [\p{L}\-]*[Ee]xpedition unter ", O), ", expedition led by "), (new(@"\bunter\b", O), "led by"), (new(@"\beinem Träger\b", O), "a porter"), (new(@"\bGefährten\b", O), "companions"), (new(@"\bsen\.", O), "Sr."), (new(@"\bjun\.", O), "Jr."),
        (new(@"\bund Mannschaft\b", O), "and team"), (new(@"\bund andere\b", O), "and others"), (new(@"\bVater und Sohn\b", O), "father and son"), (new(@" (?:mit|und)$", O), ""), (new(@"\bdrei Sherpas\b", O), "three Sherpas"), (new(@"\bsieben Sherpas\b", O), "seven Sherpas"),
        (new(@"\bmit den Führern\b", O), "with guides"), (new(@"\bmit dem Führer\b", O), "with guide"), (new(@"\bund die Sherpas\b|\bmit den Sherpas\b", O), "with the Sherpas"), (new(@"\bund einem Führer\b", O), "and a guide"), (new(@"\bzwei Trägern?\b", O), "two porters"), (new(@"\bmit Trägern\b", O), "with porters"), (new(@"\bmit Führern\b", O), "with guides"),
        (new(@"\bund Begleiter\b", O), "and companions"), (new(@"\bmit Gehilfen\b", O), "with helpers"), (new(@"\bsowie\b", O), "and"), (new(@"\bmit\b", O), "with"), (new(@"\bund\b", O), "and"),
    };
    /// <summary>Kleine Wörter, die in Namen oder im Englischen vorkommen. Steht ein anderes da, ist es ein deutscher Satz, und auf Englisch steht nur das Jahr.</summary>
    private static readonly HashSet<string> Klein = new(StringComparer.Ordinal) { "and", "with", "the", "a", "guide", "guides", "porters", "porter", "two", "expedition", "party", "led", "by", "v", "team", "others", "father", "son", "three", "seven", "junior", "senior", "companions", "helpers", "von", "van", "zu", "der", "den", "de", "di", "da", "do", "dos", "du", "del", "della", "degli", "la", "le", "las", "los", "y", "e", "i", "d", "ter", "ten", "af", "av", "bin" };
    private static readonly Regex Wort = new(@"(?<![\p{L}\-'’.])\p{Ll}[\p{L}]*", O), Deutsch = new(@"(?:ische|isches|ischer|deutsche|Schweizer) |\b(?:Expedition|Gruppe|Partie|Führer|Zehn|Franzosen|Seilschaft|Mitglieder|Vater|Sohn|Brüder|Die|Der|Das|Österreicher|Mannschaft|Wahrscheinlich|Japaner|Amerikaner|Engländer|Polen?|Krasnojarsk|Einheimische[rn]?|Begleitern?)\b", O);

    public static string Namen(string wer, bool englisch)
    {
        wer = Rest.Replace(Klammern.Replace(wer, ""), "").Trim(' ', ',', ';'); if (Keiner.IsMatch(wer)) return ""; if (!englisch) return wer;
        foreach (var (was, wird) in Woerter) wer = was.Replace(wer, wird); return Deutsch.IsMatch(wer) || Wort.Matches(wer).Any(m => !Klein.Contains(m.Value)) ? "" : wer;
    }
}
