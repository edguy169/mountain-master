using System.Reflection;
using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Seiten;

namespace MountainMaster.Tests;

/// <summary>FIX-13 Teil B über die echten Knöpfe: was der Spieler auf der Expeditionsseite sieht und drückt.</summary>
public static class Fix13BKnoepfeTests
{
    private const BindingFlags Alles = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;
    private static string S(JsonNode? n) => n!.GetValue<string>();
    private static string Hier(GanzeTour t) => t.Drueber ?? t.Seite;
    internal static void Setze(object o, string was, object? wert) => o.GetType().GetProperty(was, Alles)!.SetValue(o, wert);
    /// <summary>Drückt bei „Was jetzt?“ den ersten Knopf, auf dem eines der Worte steht.</summary>
    internal static bool Druecke(GanzeTour t, params string[] text) { foreach (var j in t.Werte["jetzt"]!.AsArray()) { int n = j!["knoepfe"]!.AsArray().Select(S).ToList().FindIndex(x => text.Any(w => x.Contains(w, StringComparison.OrdinalIgnoreCase))); if (n >= 0) { t.Klick("jetzt", ("nr", j["nr"]!.DeepClone()), ("knopf", n)); return true; } } return false; }
    internal static GanzeTour Everest(int saat, string stil = "Siege", int leute = 6) { var t = new GanzeTour(saat); Spieltest.Stufe = "Elite"; try { Spieltest.StelleEin(t, Spieltest.Plaene["everest"] with { Stil = stil, Leute = leute }); } finally { Spieltest.Stufe = null; } t.Klick("los"); while (Hier(t) == Seitennamen.Frage) t.Klick("antwort", ("nr", 0)); return t; }
    internal static Expedition Ex(GanzeTour t) => t.Kern.Expedition!;
    /// <summary>Lässt Tage vergehen und antwortet auf Fragen mit dem ersten Knopf.</summary>
    internal static void Tage(GanzeTour t, int n) { var bis = Ex(t).Heute.AddDays(n); for (int i = 0; i < 20 * n && t.Kern.Expedition is { } x && x.Heute < bis; i++) { if (Hier(t) == Seitennamen.Frage) t.Klick("antwort", ("nr", 0)); else if (Hier(t) == Seitennamen.Expedition) t.Klick("vorspulen", ("wie", "tag")); else return; } while (Hier(t) == Seitennamen.Frage) t.Klick("antwort", ("nr", 0)); }

    /// <summary>45: Wer nach einer Woche im Basislager die Route wechselt und neu packt, fängt nicht von vorn an.</summary>
    [Pruefung]
    public static void Fund_45_Neu_packen_faengt_nicht_von_vorn_an()
    {
        using var t = Everest(3); Tage(t, 4); for (int i = 0; i < 20 && Ex(t).Da.First(p => p.M.Spieler).Wo > 0; i++) Tage(t, 1); var x = Ex(t); var beginn = x.Beginn; var heute = x.Heute; var da = x.Leute.Count; double essen = x.Lager.Sum(l => l.Rationen); string datum = S(t.Werte["leiste"]!["datum"]);
        int tagNr = x.TagNr; var wo = x.Lager.Where(l => l.Steht).Select(l => l.Feld).ToArray(); t.Klick("plan"); t.Klick("aendern", ("id", "route")); var r = t.Werte["routen"]!.AsArray(); string neu = S(r.First(q => !q!["an"]!.GetValue<bool>())!["id"]); Console.WriteLine("       " + string.Join(" / ", r.Select(q => S(q!["name"])))); t.Klick("waehlen", ("id", neu)); t.Klick("planen"); Ist.Gleich(Seitennamen.Packliste, t.Seite, "mit der neuen Route wird gepackt"); t.Klick("los"); while (Hier(t) == Seitennamen.Frage) t.Klick("antwort", ("nr", 0));
        x = Ex(t); Ist.Gleich(beginn, x.Beginn, "die Expedition hat nicht neu begonnen"); Ist.Gleich(heute, x.Heute, "derselbe Tag"); Ist.Gleich(tagNr, x.TagNr, "die Tage zählen weiter"); Ist.Gleich(da, x.Leute.Count, "dieselben Leute"); Ist.Gleich(datum, S(t.Werte["leiste"]!["datum"]), "und oben steht dasselbe Datum"); Ist.Wahr(x.Lager.Concat(x.Abseits).Sum(l => l.Rationen) <= essen + .01, $"das Gegessene ist nicht wieder da: {essen:0} und {x.Lager.Sum(l => l.Rationen):0}"); Ist.Wahr(wo.All(f => x.Lager.Concat(x.Abseits).Any(l => l.Steht && l.Feld == f)), "aufgebaute Lager stehen noch"); Console.WriteLine($"       Tag {tagNr}, Essen {essen:0} und danach {x.Lager.Concat(x.Abseits).Sum(l => l.Rationen):0}");
    }

    /// <summary>36: Die Frage steht auf der Seite, jede Antwort sagt, was geschieht, und was er drückt, gilt.</summary>
    [Pruefung]
    public static void Fund_36_Frage_und_Antwort()
    {
        using var t = Everest(4); Tage(t, 2); var x = Ex(t); Setze(x, "MitmachFrage", new Mitmachfrage(Mitmachgrund.Todesfall, Mitmachen.MachtMit)); t.Klick("einteilen"); t.Klick("einteilen"); Console.WriteLine("       " + Hier(t)); Ist.Wahr(Druecke(t, "Decide"), "es steht oben"); Ist.Gleich(Seitennamen.Frage, Hier(t), "die Frage"); var a = t.Werte["antworten"]!.AsArray().Select(S).ToArray(); Console.WriteLine($"       {S(t.Werte["titel"])} {string.Join(" / ", a)}"); Ist.Gleich(2, a.Length, "der Leiter macht weiter oder beendet sie");
        t.Klick("antwort", ("nr", 1)); while (Hier(t) == Seitennamen.Frage) t.Klick("antwort", ("nr", 0)); Ist.Wahr(t.Kern.Expedition is not { ZiehtAb: false, Stand: Expeditionsstand.Laeuft }, "sie ist zu Ende");
    }

    /// <summary>37: Ein Knopf beim Team stellt um, wer einteilt.</summary>
    [Pruefung]
    public static void Fund_37_Der_Knopf_zum_Einteilen()
    {
        using var t = Everest(5); Tage(t, 3); var x = Ex(t); Ist.Gleich("Your climber assigns", An(t), "steht da"); t.Klick("einteilen"); Ist.Wahr(x.SelbstEinteilen, "umgestellt"); Ist.Gleich("You assign", An(t), "und steht da"); static string An(GanzeTour g) => S(g.Werte["einteilen"]!.AsArray().Single(x => x!["an"]!.GetValue<bool>())!["name"]); Console.WriteLine("       " + Spieltest.Jetzt(t));
        var wo = x.Da.ToDictionary(p => p.Nummer, p => p.Wo); Tage(t, 2); Ist.Wahr(x.Da.All(p => p.Wo <= wo[p.Nummer]), "ohne Auftrag geht keiner hinauf"); t.Klick("aendern", ("gruppe", t.Werte["gruppen"]!.AsArray()[0]!["nr"]!.DeepClone())); Ist.Gleich(Seitennamen.Morgen, Hier(t), "einteilen kann er selbst"); Ist.Wahr(t.Werte["leute"]!.AsArray().Count > 0, "und sieht, wen er einteilt");
    }

    /// <summary>Gewürfelte Partner trauen sich die gewählte Route zu (P334). Vorher sagten sie am El Capitan frei in 8 von 8 Spielen ab.</summary>
    [Pruefung]
    public static void Gewuerfelte_Partner_gehen_mit()
    {
        int spiele = 0, keiner = 0, sagtAb = 0, sorgt = 0; foreach (var p in new Spieltest.Plan[] { new("massiv_09_yosemite", Spieltest.ElCap, "Nose", 1968, 6, "Alpine style", true, 1), new("massiv_09_yosemite", Spieltest.ElCap, "Nose", 1985, 6, "Alpine style", false, 1), new("massiv_06_eiger_moench_jungfrau", "OBJ_ALPS_BERNESE_ALPS_EIGER", "1938", 1975, 7, "Alpine style", false, 1) })
            for (int saat = 1; saat <= 4; saat++)
            {
                using var t = new GanzeTour(saat); Spieltest.StelleEin(t, p, false); while (t.Seite != Seitennamen.Team) t.Klick("zurueck"); t.Klick("team_wuerfeln"); t.Klick("weiter"); t.Klick("los"); spiele++; if (Hier(t) != Seitennamen.Frage) continue; var a = t.Werte["antworten"]!.AsArray().Select(S).ToArray(); if (a.Length == 1) keiner++; else if (a[0].Contains("without")) sagtAb++; else sorgt++;
            }
        Console.WriteLine($"       {spiele} Spiele, {keiner} mal kommt keiner mit, {sagtAb} mal sagt einer ab, {sorgt} mal hat einer nur Sorgen"); Ist.Gleich(0, keiner + sagtAb, "wer für die Route gewürfelt ist, sagt für sie nicht ab");
    }

    /// <summary>26, 27, 65: Ganze Expeditionen mit „bis etwas passiert“. Der Gipfel der anderen hält an, jeder Halt nennt Namen und Lager, und was mit dem eigenen Körper war, steht beim Tag.</summary>
    [Pruefung]
    public static void Fund_26_27_65_Meldungen()
    {
        int gipfel = 0, gemeldet = 0, allgemein = 0, koerper = 0, eigene = 0; var saetze = new SortedDictionary<string, int>(StringComparer.Ordinal); for (int saat = 1; saat <= 4; saat++)
        {
            using var t = Everest(saat, "Siege", 8); var gesehen = new HashSet<int>(); int ab = 0; for (int i = 0; i < 400 && t.Kern.Expedition is { } x && Hier(t) != Seitennamen.Bericht; i++)
            {
                if (Hier(t) == Seitennamen.Frage) { t.Klick("antwort", ("nr", 0)); continue; } if (Hier(t) == Seitennamen.AmBerg) { var w = t.Werte["wahl"]!.AsArray().Where(q => q!["geht"]!.GetValue<bool>()).ToList(); t.Klick("wahl", ("nr", (w.FirstOrDefault(q => S(q!["art"]).Length == 0) ?? w[0])!["nr"]!.DeepClone())); continue; } if (Hier(t) != Seitennamen.Expedition) break;
                if (x.Fragt is not null) { if (!x.KannNochmal || x.TageUebrig < 8) break; x.NochEinVersuch(); } int ich = x.Leute.First(l => l.M.Spieler).Nummer; ab = x.Meldungen.Count; t.Klick("vorspulen", ("wie", "ereignis")); if (Hier(t) != Seitennamen.Expedition || t.Kern.Expedition != x) continue; var titel = t.Werte["jetzt"]!.AsArray().Select(j => S(j!["titel"])).ToArray(); string abend = string.Join(" ", t.Werte["abend"]!.AsArray().Select(S));
                foreach (string s in titel) { if (s is "Someone is sick." or "Someone has died." or "A camp is gone." or "A group is back in base camp." or "Someone has been on the summit.") allgemein++; if (s.Contains("been on the summit", StringComparison.Ordinal)) gemeldet++; if (s.Contains("lace:", StringComparison.Ordinal) || s.Contains("been on", StringComparison.Ordinal) || s.Contains("gone", StringComparison.Ordinal)) saetze[s] = saetze.GetValueOrDefault(s) + 1; }
                if (x.Leute.Where(l => l.WarOben && !l.M.Spieler && gesehen.Add(l.Nummer)).ToArray().Length > 0) gipfel++; var mein = x.Meldungen.Skip(ab).Where(m => m.Kletterer == ich && m.Was != Koerperereignis.Tot).ToArray(); if (mein.Length > 0 && x.Stand == Expeditionsstand.Laeuft && !x.ZiehtAb) { eigene++; if (abend.Contains(t.Kern.Kartei.Finde(ich)!.Vorname, StringComparison.Ordinal)) koerper++; }
            }
        }
        foreach (var (s, n) in saetze.Take(14)) Console.WriteLine($"       {n} mal {s}"); Console.WriteLine($"       {gipfel} Gipfel, {gemeldet} gemeldet, {allgemein} ohne Namen, eigener Körper {koerper} von {eigene}");
        Ist.Gleich(0, allgemein, "jeder Satz nennt, wen oder was"); Ist.Wahr(gemeldet >= gipfel, "jeder Gipfel wird gemeldet"); Ist.Gleich(eigene, koerper, "was mit ihm war, steht da");
    }

    /// <summary>39: Was im Lager nicht geht, steht grau mit dem Grund da. 92: Gibt es keinen Plan mit Lagern, steht der richtige Grund da. 93: Packseite und Karte zählen dieselben Lager.</summary>
    [Pruefung]
    public static void Fund_39_92_93_Gruende_und_Lagerzahl()
    {
        using (var t = Everest(5)) { Tage(t, 2); t.Klick("aendern", ("gruppe", t.Werte["gruppen"]!.AsArray()[0]!["nr"]!.DeepClone())); var l = t.Werte["im_lager"]!.AsArray(); Ist.Gleich(Expedition.Lagerliste.Count - 1, l.Count, "alle Wahlen stehen da, nur das Buch nicht, das braucht einen Vertrag"); var nein = l.Where(z => S(z!["grund"]).Length > 0).ToArray(); Ist.Wahr(nein.Length > 0, "manches geht nicht"); Console.WriteLine("       " + string.Join(" / ", nein.Select(z => S(z!["name"]) + ": " + S(z["grund"])))); string an = l.Where(z => z!["an"]!.GetValue<bool>()).Select(z => S(z!["id"])).FirstOrDefault() ?? ""; t.Klick("aufgabe", ("id", nein[0]!["id"]!.DeepClone())); Ist.Wahr(!t.Werte["im_lager"]!.AsArray().First(z => S(z!["id"]) == S(nein[0]!["id"]))!["an"]!.GetValue<bool>(), "und lässt sich nicht wählen"); }
        const string Nanga = "massiv_13_nanga_parbat", Berg = "OBJ_HIMALAYA_OUTSIDE_NEPAL_WESTERN_HIMALAYA_NANGA_PARBAT"; if (Ort.Karte(Nanga) is null) return;
        using (var t = new GanzeTour(4)) { Spieltest.Stufe = "Elite"; try { Spieltest.StelleEin(t, new(Nanga, Berg, "Rupal", 1975, 6, "Camps and fixed ropes", false, 2)); } finally { Spieltest.Stufe = null; } t.Klick("los"); Ist.Gleich(Seitennamen.Frage, Hier(t), "hier gibt es keinen Plan mit Lagern"); Ist.Wahr(!S(t.Werte["titel"]).Contains("no place", StringComparison.Ordinal), "und nicht, weil kein Platz wäre: " + S(t.Werte["titel"])); }
        using (var t = new GanzeTour(4)) { Spieltest.Stufe = "Elite"; try { Spieltest.StelleEin(t, new(Nanga, Berg, "Rakhiot", 1975, 6, "Siege", false, 6)); } finally { Spieltest.Stufe = null; } int pack = t.Werte["lager"]!.AsArray().Count; t.Klick("los"); while (Hier(t) == Seitennamen.Frage) t.Klick("antwort", ("nr", 0)); Console.WriteLine($"       auf der Packseite {pack} Lager, am Berg {Ex(t).Letztes}"); Ist.Wahr(Math.Abs(pack - Ex(t).Letztes) <= 1, "dieselbe Zahl"); }
    }

    /// <summary>67: Im Alpinstil darf man bis zu zwei Hochträger mitnehmen, wo es welche gibt. Sie gehen mit, tragen mit, und die Tour zählt danach als unterstützt.</summary>
    [Pruefung]
    public static void Fund_67_Alpinstil_mit_Hochtraegern()
    {
        const string Imja = "massiv_01_everest"; using (var t = new GanzeTour(3))
        {
            t.Klick("neue_tour"); t.Klick("gegend"); t.Klick("nehmen", ("gegend", Imja), ("berg", "OBJ_HIMALAYA_KHUMBU_MAHALANGUR_HIMAL_IMJA_TSE")); for (int i = 0; i < 9 && Spieltest.Zeile(t, "stil") != "Alpine style"; i++) t.Klick("zeile_aendern", ("zeile", "stil"), ("richtung", 1)); Ist.Gleich("0", Spieltest.Zeile(t, "traeger"), "zuerst keine"); var werte = new List<string>(); for (int i = 0; i < 3; i++) { werte.Add(Spieltest.Zeile(t, "traeger")); t.Klick("zeile_aendern", ("zeile", "traeger"), ("richtung", 1)); } Ist.Folge(new[] { "0", "1", "2" }, werte, "höchstens zwei"); t.Klick("zeile_aendern", ("zeile", "traeger"), ("richtung", -1));
            Ist.Gleich("2", Spieltest.Zeile(t, "traeger"), "zwei"); t.Klick("weiter"); t.Klick("weiter"); t.Klick("los"); while (Hier(t) == Seitennamen.Frage) { var a = t.Werte["antworten"]!.AsArray().Select(S).ToList(); if (a.Count == 1) break; t.Klick("antwort", ("nr", 0)); }
            if (t.Kern.Bergtour is not { } tour) { Console.WriteLine("       " + S(t.Werte["titel"])); Ist.Wahr(false, "die Tour beginnt"); return; } var g = tour.Gruppen[0]; int ht = g.Leute.Count(l => l.Wer.Hochtraeger is not null); Ist.Gleich(2, ht, "zwei Hochträger gehen mit"); Ist.Gleich(2, tour.Verlauf.Hochtraeger, "und stehen als Hochträger in der Tour"); Ist.Wahr(g.Leute.All(l => Math.Abs(l.Geher.LastKg - g.Leute[0].Geher.LastKg) < 1e-6), "alle tragen gleich viel"); Console.WriteLine($"       {g.Leute.Count} Leute, jeder {g.Leute[0].Geher.LastKg:0.0} kg");
            t.Lade(); Ist.Gleich(2, t.Kern.Bergtour!.Gruppen[0].Leute.Count(l => l.Wer.Hochtraeger is not null), "auch nach dem Laden");
            for (int i = 0; i < 1500 && Hier(t) != Seitennamen.Bericht; i++) { if (Hier(t) == Seitennamen.Frage) t.Klick("antwort", ("nr", 0)); else if (Hier(t) == Seitennamen.AmBerg) { var w = t.Werte["wahl"]!.AsArray().Where(q => q!["geht"]!.GetValue<bool>()).ToList(); t.Klick("wahl", ("nr", (w.FirstOrDefault(q => S(q!["art"]).Length == 0) ?? w[0])!["nr"]!.DeepClone())); } else if (!Druecke(t, "Go home", "Set out")) t.Klick("vorspulen", ("wie", "tag")); }
            Ist.Gleich(Seitennamen.Bericht, Hier(t), "die Tour geht bis zum Bericht"); string bericht = string.Join("; ", t.Werte["zeilen"]!.AsArray().Select(z => $"{z!["name"]}: {z["wert"]}")); Console.WriteLine("       " + bericht[..Math.Min(600, bericht.Length)]);
        }
        using (var t = new GanzeTour(3)) { t.Klick("neue_tour"); t.Klick("gegend"); t.Klick("nehmen", ("gegend", "massiv_09_yosemite"), ("berg", Spieltest.ElCap)); Ist.Wahr(t.Werte["zeilen"]!.AsArray().All(z => S(z!["id"]) != "traeger"), "wo es keine gibt, fehlt die Zeile"); }
    }

    /// <summary>SPIELTEST-2, Punkt 19: Auch auf der Seite der Expedition steht, wie viele Leute von Firmen in der Nähe sind und wo.</summary>
    [Pruefung]
    public static void Leute_von_Firmen_stehen_auf_der_Seite()
    {
        using var t = new GanzeTour(3); Spieltest.Stufe = "Elite"; try { Spieltest.StelleEin(t, Spieltest.Plaene["everest"] with { Stil = "Siege", Leute = 6, Jahr = 2005 }); } finally { Spieltest.Stufe = null; } t.Klick("los"); while (Hier(t) == Seitennamen.Frage) t.Klick("antwort", ("nr", 0));
        var gesehen = new HashSet<string>(); for (int i = 0; i < 12 && t.Kern.Expedition is not null; i++) { Tage(t, 1); if (Hier(t) == Seitennamen.Expedition) foreach (var a in t.Werte["andere"]!.AsArray()) gesehen.Add(S(a!["name"]) + ", " + S(a["wert"])); }
        Console.WriteLine("       " + string.Join(" / ", gesehen.Take(8))); Ist.Wahr(gesehen.Any(g => g.Contains("guiding companies", StringComparison.Ordinal)), "Leute von Firmen sind zu sehen");
    }

    /// <summary>Merkliste 53: Lager heißen nach ihrer Nummer in der Expedition und dem, was dort ist, auf der Seite, auf der Karte, auf der Packseite und in den Sätzen.</summary>
    [Pruefung]
    public static void Merkliste_53_Namen_der_Lager()
    {
        foreach (bool everest in new[] { true, false })
        {
            using var t = new GanzeTour(3); Spieltest.Stufe = "Elite"; string pack; try { Spieltest.StelleEin(t, everest ? Spieltest.Plaene["everest"] with { Leute = 8 } : Spieltest.Plaene["nose2"]); } finally { Spieltest.Stufe = null; } pack = string.Join(" / ", t.Werte["lager"]!.AsArray().Select(l => S(l!["name"]))); t.Klick("los"); while (Hier(t) == Seitennamen.Frage) t.Klick("antwort", ("nr", 0));
            var saetze = new HashSet<string>(); for (int i = 0; i < (everest ? 14 : 1); i++) { Tage(t, 1); if (t.Kern.Expedition is null || Hier(t) != Seitennamen.Expedition) break; foreach (var z in t.Werte["abend"]!.AsArray()) saetze.Add(S(z)); }
            if (Hier(t) != Seitennamen.Expedition) { Console.WriteLine("       " + Hier(t)); Ist.Wahr(!everest, "auf der Expeditionsseite"); continue; } string seite = string.Join(" / ", (t.Werte["berg"]!["lager"] as JsonArray ?? new JsonArray()).Select(l => S(l!["name"]))), wand = t.Werte["berg"]!["wand"] is JsonObject w && w["plaetze"] is JsonArray pl ? string.Join(" / ", pl.Select(x => S(x!["name"]))) : ""; Console.WriteLine($"       {pack}\n       {seite}\n       {wand}"); foreach (string s in saetze.Take(8)) Console.WriteLine("       . " + s);
            Ist.Wahr(System.Text.RegularExpressions.Regex.IsMatch(seite + wand, "Camp \\d, (on|at|in|below|above|under)"), "Lager sagen, wo sie sind"); Ist.Wahr(seite.Length == 0 || seite.Contains("Camp 1", StringComparison.Ordinal), "von unten nach oben gezählt"); string alles = pack + seite + wand + string.Concat(saetze); Ist.Wahr(!alles.Contains(Texte.Beisatz) && !alles.Contains(",,", StringComparison.Ordinal) && !alles.Contains(", .", StringComparison.Ordinal), "ohne Reste"); foreach (string s in saetze.Where(s => s.EndsWith(" is up now.", StringComparison.Ordinal) && s.Count(c => c == ',') > 0)) Ist.Wahr(s.Contains(", is up", StringComparison.Ordinal), "mit Komma: " + s);
        }
        Ist.Gleich("Camp 2, below the chimney, is gone.", Texte.MitKomma("Camp 2, below the chimney" + Texte.Beisatz + " is gone."), "mitten im Satz"); Ist.Gleich("to Camp 2, below the chimney.", Texte.MitKomma("to Camp 2, below the chimney" + Texte.Beisatz + "."), "am Ende");
    }
}
