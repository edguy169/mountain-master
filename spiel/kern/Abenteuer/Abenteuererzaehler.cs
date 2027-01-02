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
        foreach (var f in k.Texte.Berg.Fassungen(kennung)) if (!f.MitOrt && !k.Abenteuerregeln.Bergwort.IsMatch(k.Texte.Berg.Englisch(f.Schluessel))) yield return f;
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
    /// <summary>Dazu, was ihnen auf diesem Abenteuer schon geschah (TEXTWERTE Punkt 4 und 7).</summary>
    public void Erinnere(IEnumerable<Abenteuersatz> saetze) { foreach (var s in saetze) { Erinnere(new[] { s.Schluessel }); Merke(s); } }
    private void Merke(Abenteuersatz s) { double wann = s.Tag.DayNumber * 24 + s.Uhr; int? Wer(string n) => s.Werte.TryGetValue(n, out string? w) ? int.Parse(w, System.Globalization.CultureInfo.InvariantCulture) : null; _war.Merke(s.Kennung, new[] { Wer("wer"), Wer("wen") }.OfType<int>().ToArray(), s.Werte.GetValueOrDefault("verletzung"), wann); if (Fassung(s) is { } f) _war.Gelesen(f, Wer("wer"), wann); }
    private readonly Szenen.Tourgedaechtnis _war = new();
    private Bergfassung? Fassung(Abenteuersatz s) => (s.Schluessel.StartsWith(Bergtexte.Vorsilbe, StringComparison.Ordinal) ? _k.Texte.Berg : _k.Texte.Abenteuer).Fassung(s.Schluessel);
    /// <summary>Was dieser Satz wegnimmt, null, wenn nichts (TEXTWERTE Punkt 6).</summary>
    public string? Verlust(Abenteuersatz s) => Fassung(s)?.Verlust;

    /// <summary>Liest einen Satz vor. In einem englischen Satz heißen die Orte englisch, auch wenn das Spiel auf Deutsch steht und es den Satz noch nicht auf Deutsch gibt.</summary>
    public static string Lies(Spielkern k, Abenteuerkarte karte, Abenteuersatz s)
    {
        string roh = k.Texte.Hole(s.Schluessel); bool englisch = k.Texte.Sprache == Texte.Grundsprache || roh == (s.Schluessel.StartsWith(Bergtexte.Vorsilbe, StringComparison.Ordinal) ? k.Texte.Berg : k.Texte.Abenteuer).Englisch(s.Schluessel);
        if (k.Einstellungen.Einheiten == Einstellungen.EinheitenFuss && s.Werte.TryGetValue("km", out var strecke) && double.TryParse(strecke, System.Globalization.CultureInfo.InvariantCulture, out double km)) roh = Kilometer.Replace(roh, _ => k.Formate.Strecke(km)).Replace("{km}", k.Formate.Zahl(k.Formate.Km(km)));        // Meilen, wenn man sie eingestellt hat (FIX-13, Fund 64)
        return Luecke.Replace(roh, m => m.Groups[1].Value switch { "uhr" => $"{(int)s.Uhr:00}:{(int)(s.Uhr % 1 * 60):00}", "ort" => k.Bergnamen.Ort(karte.Ordner, karte.Orte[int.Parse(s.Werte["ort"], System.Globalization.CultureInfo.InvariantCulture)].Name, englisch), "wer" or "wen" => Ruf(k, int.Parse(s.Werte[m.Groups[1].Value], System.Globalization.CultureInfo.InvariantCulture)), var x => Wert(k, s, x, englisch) });
    }

    /// <summary>Der Vorname, und wenn auf diesem Abenteuer noch jemand so heißt, der ganze (FIX-14, Fund 50).</summary>
    private static string Ruf(Spielkern k, int nr) => k.Kartei.Finde(nr) is not { } wer ? "?" : k.Abenteuer?.Gruppen.SelectMany(g => g.Leute).Any(l => l.Nummer != nr && k.Kartei.Finde(l.Nummer)?.Vorname == wer.Vorname) == true ? wer.Name : wer.Vorname;
    private static string Wert(Spielkern k, Abenteuersatz s, string luecke, bool en)
    {
        string n = Bergtexte.Klein(luecke), t; int Nr(string w) => int.Parse(s.Werte[w], System.Globalization.CultureInfo.InvariantCulture);
        if (Szenen.Fuerwort.Ist(n)) t = Szenen.Fuerwort.Von(n) is var von && s.Werte.ContainsKey(von) ? Szenen.Fuerwort.Hole(n, k.Kartei.Finde(Nr(von))?.Frau == true, en) : "";
        else if ((s.Kennung.StartsWith(Bergtexte.Vorsilbe, StringComparison.Ordinal) ? Entscheiden.Bergereignisse.Hole(s.Kennung).Werte : Abenteuerereignisse.Finde(s.Kennung)?.Werte)?.Contains(n) == true || !Entscheiden.Bergangaben.Namen.TryGetValue(n, out var was)) t = s.Werte[n];
        else if (was.Art == Entscheiden.Angabeart.Person) t = Ruf(k, Nr(n));
        else t = Szenen.Erzaehler.Zahlwort(k, k.Formate, n, double.TryParse(s.Werte[n], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out double z) ? z : s.Werte[n], en) ?? "";
        return luecke.Length > 0 && char.IsUpper(luecke[0]) && t.Length > 0 ? char.ToUpperInvariant(t[0]) + t[1..] : t;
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
        var lage = new Berglage(wer == _spieler && wer is not null ? "du" : wen == _spieler && wen is not null ? "dich" : wer is null && wen is null ? null : "er", null, wetter, w.Dunkel || e.Uhr is < 6 or > 21 ? "nacht" : e.Uhr < 11 ? "morgen" : e.Uhr < 14 ? "mittag" : e.Uhr < 18 ? "nachmittag" : "abend", null, wieviele <= 1, e.Tag.Year, _t.Karte.Hoehe(e.Km), null, boden.Eis, null, null, e.Zustand is { } zu ? new[] { Szenen.Erzaehler.Wort(zu) } : null, null, ursache) { Gegend = Gegend(_t.Angabe, boden), Wer = begegnung, Zahl = wieviele, Mit = Dabei(e, boden), Angaben = Entscheiden.Bergangaben.OhneSelbst(e.Angaben, _spieler, wer, wen), Gedaechtnis = _war, Um = wer, Wann = e.Tag.DayNumber * 24 + e.Uhr, Kann = was => wer is { } p && _t.KannVerlieren(e.Gruppe, p, was) };
        Bergfassung? best = null; (int, int, uint) wert = default; var alle = Passende(_k, e.Kennung, lage).Where(f => !Luecke.Matches(_k.Texte.Hole(f.Schluessel)).Any(m => m.Groups[1].Value != "uhr" && !werte.ContainsKey(m.Groups[1].Value) && !Hat(Bergtexte.Klein(m.Groups[1].Value)))).ToList();
        // Zuerst, was noch nie dran war, dann irgendeiner aus der länger zurückliegenden Hälfte, sonst kämen sie auf einer langen Reise immer in derselben Reihenfolge (TEXTE 2)
        int grenze = alle.Count == 0 ? 0 : alle.Select(f => _dran.GetValueOrDefault(f.Schluessel)).Order().ElementAt((alle.Count - 1) / 2); foreach (var f in alle)
        {
            int dran = _dran.GetValueOrDefault(f.Schluessel); (int, int, uint) x = (dran == 0 ? 2 : dran <= grenze ? 1 : 0, f.Genau - f.Worte.Count(w => w.Was == "leute"), Streu(f.Schluessel, e.Tag.DayNumber)); if (best is null || x.CompareTo(wert) > 0) (best, wert) = (f, x);
        }
        if (best is null) return null; _dran[best.Schluessel] = ++_zahl; if (lage.Angaben is { } an) foreach (string n in best.Luecken.Concat(new[] { "verletzung" })) if (an.TryGetValue(n, out var x) && x is not Entscheiden.Bergangaben.Ich) werte.TryAdd(n, Convert.ToString(x, System.Globalization.CultureInfo.InvariantCulture)!);
        var satz = new Abenteuersatz(e.Kennung, best.Schluessel, e.Tag, e.Uhr, werte, best.Gesprochen); Merke(satz); return satz;
        bool Hat(string n) => Szenen.Fuerwort.Ist(n) ? Szenen.Fuerwort.Von(n) is var von && (werte.ContainsKey(von) || Entscheiden.Bergangaben.Nennbar(lage.Angaben, von)) : Entscheiden.Bergangaben.Nennbar(lage.Angaben, n);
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
