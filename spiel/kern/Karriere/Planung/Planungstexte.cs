using System.Globalization;

namespace MountainMaster.Kern.Karriere.Planung;

/// <summary>Die Texte des Themas für die Seiten. Zu jeder Kennung gibt es einen in spiel/texte/karriere_planung.en.json und .de.json, eine Prüfung achtet darauf.</summary>
public static class Planungstexte
{
    /// <summary>Ein Ziel aus daten/ziele.json in Worten.</summary>
    public static TextRef Ziel(int nr) => TextRef.Von("karriere_planung.ziel_" + nr.ToString(CultureInfo.InvariantCulture));
    /// <summary>Ein Ziel, hinter dem gleich sein Berg steht. Der Satz zu einem bestimmten Achttausender nennt sonst ein Beispiel, das fällt dann weg (WM-NACHFIX, 5I N36).</summary>
    public static TextRef ZielMitBerg(int nr, bool frau = false) => nr == EinAchttausender ? TextRef.Von("karriere_planung.ziel_4_mit") : Ziel(nr, frau);
    private const int EinAchttausender = 4;
    /// <summary>Das Ziel eines anderen. Ohne die Angabe ist der Spieler gemeint (TEXTE 3).</summary>
    public static TextRef Ziel(int nr, bool frau) => TextRef.Von("karriere_planung.ziel_" + nr.ToString(CultureInfo.InvariantCulture), ("frau", frau ? 1 : 0));
    public static TextRef Monat(int monat) => TextRef.Von("karriere_planung.monat_" + monat.ToString(CultureInfo.InvariantCulture));
    /// <summary>Warum jemand nicht mitkommt, so wie er es sagen würde.</summary>
    public static TextRef Nein(Neingrund g) => TextRef.Von("karriere_planung.nein_" + Klein(g));
    /// <summary>Warum jemand mitkommt.</summary>
    public static TextRef Ja(Jagrund g) => TextRef.Von("karriere_planung.ja_" + Klein(g));
    /// <summary>Was er dem Spieler antwortet. Warum er absagt, nennt er. Warum er mitkommt, erzählt er dem Leiter erst ab Sympathie 68 (P232).</summary>
    public static TextRef Sagt(Karrierewelt k, Mitkommer m) => !m.Ja ? Nein(m.Nein) : k.Beziehungen.Sympathie(m.Wer, k.Spieler) >= Expeditionen.Expeditionsregeln.Von(k.Regeln).GrundAbSympathie ? Ja(m.Grund) : TextRef.Von("karriere_planung.ja_ohne_grund");
    public static TextRef Von(Zielgroesse g) => TextRef.Von("karriere_planung.groesse_" + Klein(g));
    public static TextRef Von(Bedeutung b) => TextRef.Von("karriere_planung.bedeutung_" + Klein(b));
    public static TextRef Von(Vorhabenart a) => TextRef.Von("karriere_planung.vorhaben_" + Klein(a));
    public static TextRef Von(Zielweg w) => TextRef.Von("karriere_planung.weg_" + Klein(w));
    public static TextRef Von(Versuchsantwort a) => TextRef.Von("karriere_planung.versuch_" + Klein(a));
    public static TextRef Von(Angebotsantwort a) => TextRef.Von("karriere_planung.angebot_" + Klein(a));
    public static TextRef Von(Ansicht a) => TextRef.Von("karriere_planung.ansicht_" + Klein(a));
    /// <summary>Alles, was noch fehlt, jedes in einem Satz.</summary>
    public static IReadOnlyList<TextRef> Von(Fehlt f) => Enum.GetValues<Fehlt>().Where(x => x != Fehlt.Nichts && (f & x) != 0).Select(x => TextRef.Von("karriere_planung.fehlt_" + Klein(x))).ToArray();
    public static TextRef Von(FahrtVerschoben v, string ziel) => TextRef.Von("karriere_planung.verschoben", ("ziel", ziel), ("tag", v.Fahrt.Abreise.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)));
    private static string Klein(Enum e) => e.ToString().ToLowerInvariant();
}
