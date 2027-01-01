using System.Text.RegularExpressions;
using MountainMaster.Kern;
using MountainMaster.Kern.Abenteuer;
using MountainMaster.Kern.Entscheiden;

namespace MountainMaster.Tests.Abenteuer;

/// <summary>Die Sätze der Abenteuer (S8.1b) in spiel/texte/abenteuer.en.json: für jedes Ereignis genug, in der richtigen Form, und in jeder Gegend passt einer.</summary>
public static class AbenteuertexteTests
{
    private static readonly Lazy<Spielkern> K = new(() => { var k = new Spielkern(Ort.Wurzel(), 1); k.Starte(); return k; });
    private static Bergtexte T => K.Value.Texte.Abenteuer;
    private static readonly Regex Luecke = new(@"\{([^}]*)\}", RegexOptions.Compiled);
    private static readonly string[] Gegenden = { "eis", "packeis", "wueste", "dschungel", "land" };
    private static IEnumerable<(string Kennung, Bergfassung F, string Text)> Alle() => T.Kennungen.SelectMany(k => T.Fassungen(k).Select(f => (k, f, T.Englisch(f.Schluessel))));
    private static void Leer(IEnumerable<string> fehler, string was) { var l = fehler.Take(15).ToList(); Ist.Wahr(l.Count == 0, was + ": " + string.Join(" / ", l)); }
    private static string?[] Personen(IReadOnlyList<string> leute) => leute.Contains("wer") ? leute.Contains("wen") ? new[] { "du", "dich", "er" } : new[] { "du", "er" } : leute.Contains("wen") ? new[] { "dich", "er" } : new string?[] { null };
    /// <summary>abenteuer.berg_x gehört zum Ereignis berg.x.</summary>
    private static string VomBerg(string k) => Bergtexte.Vorsilbe + k["abenteuer.berg_".Length..];

    [Pruefung] public static void Jedes_Ereignis_hat_genug_Saetze()
    {
        var fehler = new List<string>(); Ist.Wahr(!K.Value.Bericht.Meldungen.Any(m => m.Datei.Contains("abenteuer.")), "abenteuer.en.json ist ohne Meldung geladen: " + K.Value.Bericht);
        foreach (var a in Abenteuerereignisse.Alle) foreach (string? p in Personen(a.Leute)) { int n = T.Fassungen(a.Kennung).Count(f => f.Person is null || f.Person == p); if (n < (a.Haeufig ? 12 : 4)) fehler.Add($"{a.Kennung} {p} hat nur {n}"); }
        // Bei jeder Begegnung hängt der Satz davon ab, wer es ist
        var g = K.Value.Abenteuerregeln.Gefahr; foreach (var (k, art, soll) in new[] { ("abenteuer.tier", "tiere", 8), ("abenteuer.menschen", "menschen", 8), ("abenteuer.tier_greift_an", "tiere", 3), ("abenteuer.ueberfall", "menschen", 4) })
            foreach (string wer in g.AlleWer.Where(w => (w is "bewaffnete" or "raeuber" or "soldaten") == (art == "menschen") && !(k == "abenteuer.tier_greift_an" && g.Harmlos(w)))) foreach (string? p in Personen(Abenteuerereignisse.Finde(k)!.Leute)) { int n = Abenteuererzaehler.Passende(K.Value, k, new Berglage(p, Allein: false) { Wer = wer, Mit = new[] { "schlitten", "zelt" } }).Count; if (n < soll) fehler.Add($"{k} {wer} {p}: {n}"); }
        Leer(fehler, "Zu wenig Sätze"); Leer(T.Kennungen.Where(k => k.StartsWith("abenteuer.berg_") ? !Bergereignisse.Gibt(VomBerg(k)) : Abenteuerereignisse.Finde(k) is null), "Sätze zu Ereignissen, die es nicht gibt");
    }

    /// <summary>Auch die Ereignisse vom Berg haben überall mindestens zwei Sätze, in denen kein Berg vorkommt, bei Tag, bei Nacht und allein.</summary>
    [Pruefung] public static void In_jeder_Gegend_passen_mindestens_zwei()
    {
        using var k = KletterHilfe.Neu(5); Abenteuerlauf.BrauchtKarten(k); var fehler = new SortedSet<string>(StringComparer.Ordinal); var da = new HashSet<(string, string, bool, string, string)>(); int nr = 0;
        foreach (var a in k.Abenteuerregeln.Alle) for (int i = 0; i < 12; i++)
        {
            var t = Abenteuerlauf.Starte(k, a.Ziel, 3 + i % 3 * 2, i, i % 2 == 0 ? 1963 : null, 1 + i % 4); while (!t.Fertig)
            {
                t.Tag(); foreach (var e in t.Ereignisse)
                {
                    string gegend = Abenteuererzaehler.Gegend(a, t.Boden(t.Karte.AbschnittBei(e.Km))); bool allein = t.Gruppen[e.Gruppe].Lebende.Count() <= 1; string ursache = e.Kennung == "berg.tot" ? Koerpertexte.Schluessel((Todesursache)Convert.ToInt32(e.Werte[0]))["koerper.tod_".Length..] : "", zustand = e.Zustand is { } z ? Koerpertexte.Schluessel(z)["koerper.zustand_".Length..] : ""; if (!da.Add((e.Kennung, gegend, allein, ursache, zustand))) continue; nr++;
                    foreach (string? p in Personen(e.WieAmBerg ? Bergereignisse.Hole(e.Kennung).Leute : Abenteuerereignisse.Finde(e.Kennung)!.Leute).Where(p => !e.WieAmBerg || k.Texte.Berg.Fassungen(e.Kennung).Any(f => f.Person is null || f.Person == p))) foreach (string zeit in new[] { "mittag", "nacht" })
                    {
                        var lage = new Berglage(p, null, Array.Empty<string>(), zeit, null, allein, 1990, 500, null, gegend is "eis" or "packeis", null, null, zustand == "" ? null : new[] { zustand }, null, ursache == "" ? null : ursache) { Gegend = gegend, Wer = e.Kennung is "abenteuer.tier" or "abenteuer.tier_greift_an" or "abenteuer.menschen" or "abenteuer.ueberfall" ? (string)e.Werte[0] : null, Zahl = allein ? 1 : 2, Mit = new[] { "zelt", "handschuhe", "schlitten" } };
                        int n = Abenteuererzaehler.Passende(k, e.Kennung, lage).Count; if (n < (zustand != "" ? 1 : 2)) fehler.Add($"{e.Kennung} {p} {gegend} {(allein ? "allein" : "")} {ursache}{zustand}: {n}");
                    }
                }
                t.Ereignisse.Clear();
            }
        }
        Ist.Wahr(nr > 200, "viele verschiedene Lagen, " + nr); Leer(fehler, "Zu wenig passende Sätze");
    }

    [Pruefung] public static void In_der_Wueste_ist_der_Nebel_ein_anderer()
    {
        var k = K.Value; foreach (string was in new[] { "berg.nebel", "berg.hitze", "berg.zelt_kaputt", "berg.zelt_beschaedigt", "berg.sturm_vorbei" }) { var l = Abenteuererzaehler.Passende(k, was, new Berglage(null, Zeit: "mittag", Allein: false) { Gegend = "wueste" }); Ist.Wahr(l.Count >= 4 && l.All(f => f.Worte.Any(w => w.Was == "gegend")), was + " hat in der Wüste eigene Sätze"); }
        var eis = Abenteuererzaehler.Passende(k, "berg.nebel", new Berglage(null, Zeit: "mittag", Allein: false) { Gegend = "eis" }); Ist.Wahr(eis.Count >= 4 && eis.All(f => !k.Abenteuerregeln.Bergwort.IsMatch(k.Texte.Berg.Englisch(f.Schluessel))), "auf dem Eis gilt der Nebel vom Berg, aber ohne Bergwörter");
    }

    [Pruefung] public static void Die_Saetze_haben_die_richtige_Form()
    {
        var fehler = new List<string>(); var da = new Dictionary<string, string>(); var wer = K.Value.Abenteuerregeln.Gefahr.AlleWer;
        foreach (var (k, f, text) in Alle())
        {
            var (leute, werte) = k.StartsWith("abenteuer.berg_") ? (Bergereignisse.Hole(VomBerg(k)).Leute, Bergereignisse.Hole(VomBerg(k)).Werte) : (Abenteuerereignisse.Finde(k)!.Leute, Abenteuerereignisse.Finde(k)!.Werte);
            foreach (string p in Luecke.Matches(text).Select(m => m.Groups[1].Value)) { if (p == "begegnung" || !leute.Contains(p) && !werte.Contains(p) && !(Kern.Szenen.Fuerwort.Ist(p.ToLowerInvariant()) && leute.Contains(Kern.Szenen.Fuerwort.Von(p.ToLowerInvariant())))) fehler.Add($"{f.Schluessel} {{{p}}} liefert das Ereignis nicht"); else if (p == "wer" && (f.Person is null or "du") || p == "wen" && (f.Person is null or "dich")) fehler.Add($"{f.Schluessel} {{{p}}} ohne Person"); }
            if (f.Person is not null && !Personen(leute).Contains(f.Person)) fehler.Add(f.Schluessel + " Person " + f.Person); foreach (var (was, w) in f.Worte) if (was == "gegend" && w.Any(x => !Gegenden.Contains(x)) || was == "wer" && w.Any(x => !wer.Contains(x))) fehler.Add($"{f.Schluessel} {was} {string.Join(",", w)}");
            if (Regex.IsMatch(text, @"[0-9–—;:\[\]]") || text.Count(c => c == '{') != Luecke.Matches(text).Count) fehler.Add(f.Schluessel + " Zahl oder Zeichen"); if (!Regex.IsMatch(text, @"[.!?]""?$") || text != text.Trim() || text.Contains("  ")) fehler.Add(f.Schluessel + " Ende oder Leerzeichen"); if (text.Length > 190) fehler.Add(f.Schluessel + " zu lang"); if (Regex.IsMatch(text, @"\b(he|she|him|his|her|hers|himself|herself)\b", RegexOptions.IgnoreCase)) fehler.Add(f.Schluessel + " er oder sie");
        }
        foreach (var (s, text) in Alle().Select(x => (x.F.Schluessel, x.Text)).Concat(K.Value.Texte.Berg.Kennungen.SelectMany(k => K.Value.Texte.Berg.Fassungen(k)).Select(f => (f.Schluessel, K.Value.Texte.Berg.Englisch(f.Schluessel))))) { string kern = Regex.Replace(Luecke.Replace(text, ""), "[^a-z]", "", RegexOptions.IgnoreCase).ToLowerInvariant(); if (!da.TryAdd(kern, s)) fehler.Add($"{s} wie {da[kern]}"); }
        Leer(fehler, "Form der Sätze");
    }

    /// <summary>Auf einem langen Weg kommt jeder Satz dran, bevor sich einer wiederholt, und jedes Ereignis bekommt einen.</summary>
    [Pruefung] public static void Jedes_Ereignis_bekommt_einen_Satz()
    {
        using var k = KletterHilfe.Neu(5); Abenteuerlauf.BrauchtKarten(k); var ohne = new SortedSet<string>(StringComparer.Ordinal); foreach (var a in k.Abenteuerregeln.Alle) for (int i = 0; i < 4; i++)
        {
            var t = Abenteuerlauf.Starte(k, a.Ziel, 4 + i % 2 * 3, i, i < 2 ? 1963 : null, 1 + i, i % 2 == 1); var sagt = new Abenteuererzaehler(k, t, t.Gruppen[0].Leiter); string? davor = null; while (!t.Fertig) { if (t.Frage is { } f) t.Antworte(f.Rat); else t.Tag(); foreach (var e in t.Ereignisse) { if (sagt.Satz(e) is not { } s) { ohne.Add(e.Kennung); continue; } Ist.Wahr(s.Length > 5 && !s.Contains('{') && !s.StartsWith('['), s); if (e.Kennung.StartsWith("abenteuer.tag_")) { Ist.Wahr(s != davor, "zweimal nacheinander: " + s); davor = s; } } t.Ereignisse.Clear(); }
        }
        Leer(ohne, "Ereignisse ohne Satz");
    }
}
