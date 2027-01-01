using System.Text.RegularExpressions;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Abenteuer;

/// <summary>Ein ausgesuchter Satz. Namen und Orte bleiben Nummern, bis ihn <see cref="Abenteuererzaehler.Lies"/> in der eingestellten Sprache vorliest.</summary>
/// <param name="Gesprochen">Das sagt wer wörtlich.</param>
/// <param name="Werte">Was in die Lücken kommt, ort ist die Nummer aus der Karte, wer und wen sind Nummern der Kartei.</param>
public sealed record Abenteuersatz(string Kennung, string Schluessel, DateOnly Tag, double Uhr, Dictionary<string, string> Werte, bool Gesprochen = false);

/// <summary>
/// Sucht zu einem Ereignis den Satz, der passt (P39). Für alles, was es am Berg auch gibt, nimmt er die Sätze vom Berg und lässt die weg, in denen Berg, Wand oder Gipfel vorkommen (daten/abenteuer.json, bergwoerter).
/// </summary>
public sealed class Abenteuererzaehler
{
    private readonly Spielkern _k; private readonly Abenteuer _t; private readonly int _spieler; private readonly Dictionary<string, int> _dran = new(StringComparer.Ordinal); private int _zahl; private static readonly Regex Kilometer = new(@"\{km\} ?(km|Kilometer|kilomet\w+)\b", RegexOptions.Compiled), Luecke = new(@"\{(\w+)\}", RegexOptions.Compiled);
    public Abenteuererzaehler(Spielkern kern, Abenteuer abenteuer, int spieler = 0) { _k = kern; _t = abenteuer; _spieler = spieler; }

    /// <summary>Alle Fassungen, die auf einem Abenteuer stimmen: die eigenen aus abenteuer.en.json und die vom Berg ohne Bergwörter. Eigene für ein Ereignis vom Berg stehen unter abenteuer.berg_ und dem Rest der Kennung.</summary>
    private static IEnumerable<Bergfassung> Fassungen(Spielkern k, string kennung)
    {
        bool berg = kennung.StartsWith(Bergtexte.Vorsilbe, StringComparison.Ordinal); foreach (var f in k.Texte.Abenteuer.Fassungen(berg ? Bergtexte.VorsilbeAbenteuer + "berg_" + kennung[Bergtexte.Vorsilbe.Length..] : kennung)) yield return f; if (!berg) yield break;
        foreach (var f in k.Texte.Berg.Fassungen(kennung)) if (!k.Abenteuerregeln.Bergwort.IsMatch(k.Texte.Berg.Englisch(f.Schluessel))) yield return f;
    }
    /// <summary>Wie viele Fassungen es in dieser Lage gibt.</summary>
    public static IReadOnlyList<Bergfassung> Passende(Spielkern k, string kennung, Berglage lage)
    {
        var l = Fassungen(k, kennung).Where(f => f.Passt(lage)).ToList(); var genau = l.Where(f => f.Worte.Any(w => w.Was is "gegend" or "wer")).ToList(); return kennung.StartsWith(Bergtexte.Vorsilbe, StringComparison.Ordinal) && genau.Count >= 3 ? genau : l;       // in der Wüste gilt der Nebel der Wüste und nicht der vom Berg
    }

    /// <summary>Der fertige Satz, null wenn es keinen gibt.</summary>
    public string? Satz(Abenteuerereignis e) => Waehle(e) is { } s ? Lies(_k, _t.Karte, s) : null;
    /// <summary>Was schon erzählt ist, das Älteste zuerst, damit sich nach dem Laden nichts anders wiederholt.</summary>
    public void Erinnere(IEnumerable<string> schluessel) { foreach (string s in schluessel) _dran[s] = ++_zahl; }

    /// <summary>Liest einen Satz vor. In einem englischen Satz heißen die Orte englisch, auch wenn das Spiel auf Deutsch steht und es den Satz noch nicht auf Deutsch gibt.</summary>
    public static string Lies(Spielkern k, Abenteuerkarte karte, Abenteuersatz s)
    {
        string roh = k.Texte.Hole(s.Schluessel); bool englisch = k.Texte.Sprache == Texte.Grundsprache || roh == (s.Schluessel.StartsWith(Bergtexte.Vorsilbe, StringComparison.Ordinal) ? k.Texte.Berg : k.Texte.Abenteuer).Englisch(s.Schluessel);
        if (k.Einstellungen.Einheiten == Einstellungen.EinheitenFuss && s.Werte.TryGetValue("km", out var strecke) && double.TryParse(strecke, System.Globalization.CultureInfo.InvariantCulture, out double km)) roh = Kilometer.Replace(roh, _ => k.Formate.Strecke(km)).Replace("{km}", k.Formate.Zahl(k.Formate.Km(km)));        // Meilen, wenn man sie eingestellt hat (FIX-13, Fund 64)
        return Luecke.Replace(roh, m => m.Groups[1].Value switch { "uhr" => $"{(int)s.Uhr:00}:{(int)(s.Uhr % 1 * 60):00}", "ort" => k.Bergnamen.Ort(karte.Ordner, karte.Orte[int.Parse(s.Werte["ort"], System.Globalization.CultureInfo.InvariantCulture)].Name, englisch), "wer" or "wen" => k.Kartei.Finde(int.Parse(s.Werte[m.Groups[1].Value], System.Globalization.CultureInfo.InvariantCulture))?.Vorname ?? "?", var x => s.Werte[x] });
    }

    /// <summary>Beschreibt der Name einen Weg und keinen Ort, etwa „Anstieg zur Wasserscheide“? So etwas steht über der Seite, aber nie im Satz an der Stelle eines Orts (FIX-14, Punkt 54).</summary>
    public static bool IstWeg(string name) => Wege.IsMatch(name);
    private static readonly System.Text.RegularExpressions.Regex Wege = new(@"^(Anstieg|Aufstieg|Abstieg|Anmarsch|Rückmarsch|Querung|Überquerung|Umgehung|Umweg|Weg|Etappe|Durchquerung)\b|^(Über|Durch|Entlang|Hinauf|Hinunter|Von|Vom|Nach|Zum|Zur) ", System.Text.RegularExpressions.RegexOptions.CultureInvariant);

    /// <summary>Sucht den Satz aus und merkt ihn sich, null wenn es keinen gibt.</summary>
    public Abenteuersatz? Waehle(Abenteuerereignis e)
    {
        var art = e.WieAmBerg ? Entscheiden.Bergereignisse.Hole(e.Kennung) is var b ? (b.Leute, b.Werte) : default : Abenteuerereignisse.Finde(e.Kennung) is { } a ? (a.Leute, a.Werte) : throw new ArgumentException(e.Kennung, nameof(e)); int? wer = null, wen = null; string? ursache = null, begegnung = null; var werte = new Dictionary<string, string>(StringComparer.Ordinal);
        for (int i = 0; i < art.Leute.Count; i++) { if (art.Leute[i] == "wer") wer = e.Beteiligte[i]; else wen = e.Beteiligte[i]; werte[art.Leute[i]] = e.Beteiligte[i].ToString(System.Globalization.CultureInfo.InvariantCulture); }
        for (int i = 0; i < art.Werte.Count; i++) { if (art.Werte[i] == "begegnung") { begegnung = (string)e.Werte[i]; continue; } int z = Convert.ToInt32(e.Werte[i], System.Globalization.CultureInfo.InvariantCulture); if (art.Werte[i] == "ort") { if (z >= 0 && !IstWeg(_t.Karte.Orte[z].Name)) werte["ort"] = z.ToString(System.Globalization.CultureInfo.InvariantCulture); } else if (art.Werte[i] == "ursache") ursache = Szenen.Erzaehler.Wort((Todesursache)z); else werte[art.Werte[i]] = z.ToString(System.Globalization.CultureInfo.InvariantCulture); }
        int wieviele = _t.Gruppen[e.Gruppe].Lebende.Count(); var boden = _t.Boden(_t.Karte.AbschnittBei(e.Km)); var w = _t.Wetter.Am(e.Tag, _t.Karte.Hoehe(e.Km), boden.Boden == Untergrund.Dschungel); var s = w.Schritte[1]; var wetter = new List<string>(); if (s.RegenMm + s.SchneeCm <= 0 && !s.Nebel) wetter.Add(w.Phase == Phase.Gut ? "klar" : "trueb"); if (w.Sturm) wetter.Add("sturm"); else if (s.Wind == Windstufe.Kraeftig) wetter.Add("wind"); if (s.RegenMm > 0) wetter.Add("regen"); if (s.SchneeCm > 0) wetter.Add("schneefall"); if (s.Nebel) wetter.Add("nebel"); if (s.Grad < 0) wetter.Add("frost");
        var lage = new Berglage(wer == _spieler && wer is not null ? "du" : wen == _spieler && wen is not null ? "dich" : wer is null && wen is null ? null : "er", null, wetter, w.Dunkel || e.Uhr is < 6 or > 21 ? "nacht" : e.Uhr < 11 ? "morgen" : e.Uhr < 14 ? "mittag" : e.Uhr < 18 ? "nachmittag" : "abend", null, wieviele <= 1, e.Tag.Year, _t.Karte.Hoehe(e.Km), null, boden.Eis, null, null, e.Zustand is { } zu ? new[] { Szenen.Erzaehler.Wort(zu) } : null, null, ursache) { Gegend = Gegend(_t.Angabe, boden), Wer = begegnung, Zahl = wieviele, Mit = Dabei(e, boden) };
        Bergfassung? best = null; (int, int, uint) wert = default; foreach (var f in Passende(_k, e.Kennung, lage))
        {
            if (Luecke.Matches(_k.Texte.Hole(f.Schluessel)).Any(m => m.Groups[1].Value != "uhr" && !werte.ContainsKey(m.Groups[1].Value))) continue; (int, int, uint) x = (-_dran.GetValueOrDefault(f.Schluessel), f.Genau - f.Worte.Count(w => w.Was == "leute"), Streu(f.Schluessel, e.Tag.DayNumber)); if (best is null || x.CompareTo(wert) > 0) (best, wert) = (f, x);
        }
        if (best is null) return null; _dran[best.Schluessel] = ++_zahl; return new(e.Kennung, best.Schluessel, e.Tag, e.Uhr, werte, best.Gesprochen);
    }
    /// <summary>Was sie dabeihaben und was gerade war, für die Bedingung „mit“ (FIX-13, Fund 102). Morgens sind sie immer eben erst aufgestanden.</summary>
    private List<string> Dabei(Abenteuerereignis e, Bodenart boden)
    {
        var l = new List<string>(5); var g = _t.Gruppen[e.Gruppe]; if (_t.Schlitten && boden.Eis) l.Add("schlitten"); if (g.Zelte.Count > 0) l.Add("zelt"); if (boden.Eis) l.Add("handschuhe"); if (_t.MitSeil) l.Add("seil"); if (e.Uhr is >= 4 and < 10) l.Add("geschlafen");
        if (g.Raeuber is { } tag && e.Tag.DayNumber - tag == 1) l.Add("raeuber_gestern"); return l;
    }
    /// <summary>Unter gleich guten Sätzen entscheidet der Tag, damit nicht jedes Abenteuer mit demselben anfängt.</summary>
    private static uint Streu(string s, int tag) { uint h = 2166136261 ^ (uint)tag; foreach (char c in s) h = unchecked((h ^ c) * 16777619); return h; }
    /// <summary>Das Wort für die Gegend, nach dem sich Sätze unterscheiden.</summary>
    public static string Gegend(Abenteuerangabe a, Bodenart b) => b.Boden == Untergrund.Packeis ? "packeis" : b.Boden == Untergrund.Dschungel ? "dschungel" : b.Eis ? "eis" : a.Art == Abenteuerart.Wueste ? "wueste" : "land";
}
