using System.Text.RegularExpressions;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Abenteuer;

/// <summary>
/// Sucht zu einem Ereignis den Satz, der passt (P39). Für alles, was es am Berg auch gibt, nimmt er die Sätze vom Berg und lässt die weg, in denen Berg, Wand oder Gipfel vorkommen (daten/abenteuer.json, bergwoerter).
/// </summary>
public sealed class Abenteuererzaehler
{
    private readonly Spielkern _k; private readonly Abenteuer _t; private readonly int _spieler; private readonly Dictionary<string, int> _dran = new(StringComparer.Ordinal); private int _zahl; private static readonly Regex Luecke = new(@"\{(\w+)\}", RegexOptions.Compiled);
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
    public string? Satz(Abenteuerereignis e)
    {
        var art = e.WieAmBerg ? Entscheiden.Bergereignisse.Hole(e.Kennung) is var b ? (b.Leute, b.Werte) : default : Abenteuerereignisse.Finde(e.Kennung) is { } a ? (a.Leute, a.Werte) : throw new ArgumentException(e.Kennung, nameof(e)); int? wer = null, wen = null; string? ursache = null, begegnung = null; var werte = new Dictionary<string, string>(StringComparer.Ordinal);
        for (int i = 0; i < art.Leute.Count; i++) { if (art.Leute[i] == "wer") wer = e.Beteiligte[i]; else wen = e.Beteiligte[i]; werte[art.Leute[i]] = Name(e.Beteiligte[i]); }
        for (int i = 0; i < art.Werte.Count; i++) { if (art.Werte[i] == "begegnung") { begegnung = (string)e.Werte[i]; continue; } int z = Convert.ToInt32(e.Werte[i], System.Globalization.CultureInfo.InvariantCulture); if (art.Werte[i] == "ort") { if (z >= 0) werte["ort"] = _t.Karte.Orte[z].Name; } else if (art.Werte[i] == "ursache") ursache = Szenen.Erzaehler.Wort((Todesursache)z); else werte[art.Werte[i]] = z.ToString(System.Globalization.CultureInfo.InvariantCulture); }
        int wieviele = _t.Gruppen[e.Gruppe].Lebende.Count(); var boden = _t.Boden(_t.Karte.AbschnittBei(e.Km)); var w = _t.Wetter.Am(e.Tag, _t.Karte.Hoehe(e.Km), boden.Boden == Untergrund.Dschungel); var s = w.Schritte[1]; var wetter = new List<string>(); if (s.RegenMm + s.SchneeCm <= 0 && !s.Nebel) wetter.Add(w.Phase == Phase.Gut ? "klar" : "trueb"); if (w.Sturm) wetter.Add("sturm"); else if (s.Wind == Windstufe.Kraeftig) wetter.Add("wind"); if (s.RegenMm > 0) wetter.Add("regen"); if (s.SchneeCm > 0) wetter.Add("schneefall"); if (s.Nebel) wetter.Add("nebel"); if (s.Grad < 0) wetter.Add("frost");
        var lage = new Berglage(wer == _spieler && wer is not null ? "du" : wen == _spieler && wen is not null ? "dich" : wer is null && wen is null ? null : "er", null, wetter, w.Dunkel || e.Uhr is < 6 or > 21 ? "nacht" : e.Uhr < 11 ? "morgen" : e.Uhr < 14 ? "mittag" : e.Uhr < 18 ? "nachmittag" : "abend", null, wieviele <= 1, e.Tag.Year, _t.Karte.Hoehe(e.Km), null, boden.Eis, null, null, e.Zustand is { } zu ? new[] { Szenen.Erzaehler.Wort(zu) } : null, null, ursache) { Gegend = Gegend(_t.Angabe, boden), Wer = begegnung };
        Bergfassung? best = null; (int, int, uint) wert = default; foreach (var f in Passende(_k, e.Kennung, lage))
        {
            if (Luecke.Matches(_k.Texte.Hole(f.Schluessel)).Any(m => m.Groups[1].Value != "uhr" && !werte.ContainsKey(m.Groups[1].Value))) continue; (int, int, uint) x = (-_dran.GetValueOrDefault(f.Schluessel), f.Genau - f.Worte.Count(w => w.Was == "leute"), Streu(f.Schluessel, e.Tag.DayNumber)); if (best is null || x.CompareTo(wert) > 0) (best, wert) = (f, x);
        }
        if (best is null) return null; _dran[best.Schluessel] = ++_zahl; string roh = _k.Texte.Hole(best.Schluessel); return Luecke.Replace(roh, m => m.Groups[1].Value == "uhr" ? $"{(int)e.Uhr:00}:{(int)(e.Uhr % 1 * 60):00}" : werte[m.Groups[1].Value]);
    }
    /// <summary>Unter gleich guten Sätzen entscheidet der Tag, damit nicht jedes Abenteuer mit demselben anfängt.</summary>
    private static uint Streu(string s, int tag) { uint h = 2166136261 ^ (uint)tag; foreach (char c in s) h = unchecked((h ^ c) * 16777619); return h; }
    /// <summary>Das Wort für die Gegend, nach dem sich Sätze unterscheiden.</summary>
    public static string Gegend(Abenteuerangabe a, Bodenart b) => b.Boden == Untergrund.Packeis ? "packeis" : b.Boden == Untergrund.Dschungel ? "dschungel" : b.Eis ? "eis" : a.Art == Abenteuerart.Wueste ? "wueste" : "land";
    private string Name(int nr) => _k.Kartei.Finde(nr)?.Vorname ?? "?";
}
