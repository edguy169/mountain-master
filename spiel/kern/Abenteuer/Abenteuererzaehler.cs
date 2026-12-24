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

    /// <summary>Gibt es für dieses Ereignis überhaupt einen Satz, der auf einem Abenteuer stimmt?</summary>
    public static bool HatSatz(Spielkern k, string kennung) => k.Texte.Berg.Fassungen(kennung).Any(f => Passt(k, f));
    private static bool Passt(Spielkern k, Bergfassung f) => !k.Abenteuerregeln.Bergwort.IsMatch(k.Texte.HoleIn(true, f.Schluessel));

    /// <summary>Der fertige Satz, null wenn es noch keinen gibt.</summary>
    public string? Satz(Abenteuerereignis e)
    {
        var art = e.WieAmBerg ? Entscheiden.Bergereignisse.Hole(e.Kennung) is var b ? (b.Leute, b.Werte) : default : Abenteuerereignisse.Finde(e.Kennung) is { } a ? (a.Leute, a.Werte) : throw new ArgumentException(e.Kennung, nameof(e)); int? wer = null, wen = null; string? ort = null, ursache = null; var werte = new Dictionary<string, string>(StringComparer.Ordinal);
        for (int i = 0; i < art.Leute.Count; i++) { if (art.Leute[i] == "wer") wer = e.Beteiligte[i]; else wen = e.Beteiligte[i]; werte[art.Leute[i]] = Name(e.Beteiligte[i]); }
        for (int i = 0; i < art.Werte.Count; i++) { int z = Convert.ToInt32(e.Werte[i], System.Globalization.CultureInfo.InvariantCulture); if (art.Werte[i] == "ort") { if (z >= 0) werte["ort"] = ort = _t.Karte.Orte[z].Name; } else if (art.Werte[i] == "ursache") ursache = Szenen.Erzaehler.Wort((Todesursache)z); else werte[art.Werte[i]] = z.ToString(System.Globalization.CultureInfo.InvariantCulture); }
        int wieviele = _t.Gruppen[e.Gruppe].Lebende.Count(); var w = _t.Wetter.Am(e.Tag, _t.Karte.Hoehe(e.Km)); var s = w.Schritte[1]; var wetter = new List<string>(); if (s.RegenMm + s.SchneeCm <= 0 && !s.Nebel) wetter.Add(w.Phase == Phase.Gut ? "klar" : "trueb"); if (w.Sturm) wetter.Add("sturm"); else if (s.Wind == Windstufe.Kraeftig) wetter.Add("wind"); if (s.RegenMm > 0) wetter.Add("regen"); if (s.SchneeCm > 0) wetter.Add("schneefall"); if (s.Nebel) wetter.Add("nebel"); if (s.Grad < 0) wetter.Add("frost");
        var boden = _t.Boden(_t.Karte.AbschnittBei(e.Km)); var lage = new Berglage(wer == _spieler && wer is not null ? "du" : wen == _spieler && wen is not null ? "dich" : wer is null && wen is null ? null : "er", null, wetter, w.Dunkel || e.Uhr is < 6 or > 21 ? "nacht" : e.Uhr < 11 ? "morgen" : e.Uhr < 14 ? "mittag" : e.Uhr < 18 ? "nachmittag" : "abend", null, wieviele <= 1, e.Tag.Year, _t.Karte.Hoehe(e.Km), null, boden.Eis, null, null, e.Zustand is { } zu ? new[] { Szenen.Erzaehler.Wort(zu) } : null, null, ursache);
        Bergfassung? best = null; (int, int) wert = default; foreach (var f in _k.Texte.Berg.Passende(e.Kennung, lage))
        {
            string text = _k.Texte.HoleIn(true, f.Schluessel); if (_k.Abenteuerregeln.Bergwort.IsMatch(text) || Luecke.Matches(text).Any(m => m.Groups[1].Value != "uhr" && !werte.ContainsKey(m.Groups[1].Value))) continue; (int, int) x = (-_dran.GetValueOrDefault(f.Schluessel), f.Genau); if (best is null || x.CompareTo(wert) > 0) (best, wert) = (f, x);
        }
        if (best is null) return null; _dran[best.Schluessel] = ++_zahl; string roh = _k.Texte.Hole(best.Schluessel); return Luecke.Replace(roh, m => { string v = m.Groups[1].Value == "uhr" ? $"{(int)e.Uhr:00}:{(int)(e.Uhr % 1 * 60):00}" : werte[m.Groups[1].Value]; return v; });
    }
    private string Name(int nr) => _k.Kartei.Finde(nr)?.Vorname ?? "?";
}
