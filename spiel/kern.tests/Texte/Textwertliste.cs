using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using MountainMaster.Kern;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Szenen;
using MountainMaster.Tests.Szenen;

namespace MountainMaster.Tests;

/// <summary>
/// Schreibt spiel/TEXTWERTE.md (TEXTWERTE Punkt 8): zu jedem Ereignis am Berg, wann und wie oft es kommt und welche Werte der Text benutzen darf. Gezählt wird in Probetouren, was dort nicht vorkam, steht aus dem Programm dabei.
/// dotnet run -- textwerte --zahl 1000 --tage 6 --nach ../TEXTWERTE.md
/// </summary>
public static class Textwertliste
{
    private sealed class Zaehler { public int Mal; public readonly HashSet<int> Touren = new(), Fahrten = new(); public readonly SortedDictionary<string, Wertzaehler> Werte = new(StringComparer.Ordinal); }
    private sealed class Wertzaehler { public int Mal; public double Ab = double.MaxValue, Bis = double.MinValue; public readonly SortedDictionary<string, int> Worte = new(StringComparer.Ordinal); }
    private static readonly Dictionary<string, Zaehler> Liste = new(StringComparer.Ordinal); private static int _nr; private static bool _fahrt;

    private static readonly NumberFormatInfo De = new() { NumberGroupSeparator = ".", NumberDecimalSeparator = "," };

    private static void Zaehle(Bergereignis e)
    {
        if (!Liste.TryGetValue(e.Kennung, out var z)) Liste[e.Kennung] = z = new(); z.Mal++; (_fahrt ? z.Fahrten : z.Touren).Add(_nr);
        if (e.Angaben is { } a) foreach (var (n, w) in a) { if (!z.Werte.TryGetValue(n, out var v)) z.Werte[n] = v = new(); v.Mal++; if (w is string s) v.Worte[s] = v.Worte.GetValueOrDefault(s) + 1; else { double x = Convert.ToDouble(w, CultureInfo.InvariantCulture); v.Ab = Math.Min(v.Ab, x); v.Bis = Math.Max(v.Bis, x); } }
    }

    // Manche Kennung sucht das Programm erst aus, wenn es den Unfall oder die Krankheit kennt. Links die Ereignisse, rechts, was bei ihnen sein kann
    private static readonly (string Ereignisse, string Werte)[] Ausgesucht =
    {
        ("sturz absturz sturz_gehalten beinahe haken_reisst firn_gefangen fixseil_reisst pendel_angeschlagen wechte_bricht absturz_seilschaft", "grund halt meter folge gehalten seil helm verletzung stufe helfer klettern versuch"),
        ("stein_trifft", "folge seil helm verletzung stufe klettern von losgetreten"), ("eis_trifft blitz steinschlag eisschlag", "folge seil helm verletzung stufe klettern"), ("lawine_trifft kleine_lawine_trifft lawine_obenauf verschuettet", "folge verletzung stufe helfer lage leute groesse ausgeloest vorn"), ("in_der_spalte spalte_gehalten beide_in_der_spalte", "meter folge gehalten seil verletzung stufe helfer"),
        ("kalt erfroren", "stelle_am_koerper stufe verletzung"), ("unterkuehlt durchnaesst hunger durst", "grund stufe verletzung"), ("hitze_krank schneeblind krank kopfweh hoehenkrank oedem besser erschoepft leer wird_schlimmer rippe_vom_husten wunde_entzuendet", "stufe verletzung"), ("tiefer_besser", "meter stufe verletzung"), ("flasche_leer", "flaschen ersatz"),
        ("zurueck_ohne", "zahl um_wen fehlen"), ("verletzt_leicht verletzt_schwer", "stufe kann grund meter seil helm"), ("tot", "sofort grund halt meter seil"), ("seil_klemmt", "folge helfer meter"),
        ("will_weiter will_umkehren will_warten will_biwakieren will_umweg", "grund zahl"), ("wird_zu_heiss weigert_sich", "grund was"), ("panik", "grund klettern um_wen"), ("tour_zu_ende unten_im_tal", "oben alle_gesund tage"),
    };

    /// <summary>Welche Werte das Programm einem Ereignis mitgeben kann, aus dem Quelltext gelesen. Das fängt auch, was in den Probetouren nie vorkam.</summary>
    public static Dictionary<string, SortedSet<string>> ImProgramm()
    {
        var alles = new[] { "Entscheiden", "Notfall", "Teams", "Leiten", "Szenen", "Abenteuer", "Seiten/Spiel" }.SelectMany(o => Directory.GetFiles(Path.Combine(Ort.Wurzel(), "spiel", "kern", o), "*.cs", SearchOption.AllDirectories)).Select(File.ReadAllText).ToArray();
        var name = new Regex(@"\(""([a-z_]+)"", "); var hilfen = new Dictionary<string, SortedSet<string>>(StringComparer.Ordinal); var r = new Dictionary<string, SortedSet<string>>(StringComparer.Ordinal);
        foreach (string s in alles) foreach (Match m in Regex.Matches(s, @"\(string,? ?\w*, object\?(?: \w+)?\)\[\] (\w+)\(")) { var l = hilfen.TryGetValue(m.Groups[1].Value, out var da) ? da : hilfen[m.Groups[1].Value] = new(StringComparer.Ordinal); foreach (Match n in name.Matches(Rumpf(s, m.Index))) if (Bergangaben.Namen.ContainsKey(n.Groups[1].Value)) l.Add(n.Groups[1].Value); }
        // Manche Kennung sucht das Programm erst aus, die Werte hängen dann an der Hilfe, die für alle gilt
        foreach (var (namen, werte) in Ausgesucht) foreach (string n in namen.Split(' ')) { if (!r.TryGetValue("berg." + n, out var l)) r["berg." + n] = l = new(StringComparer.Ordinal); l.UnionWith(werte.Split(' ')); }
        foreach (string s in alles) foreach (Match m in Regex.Matches(s, @"""(berg\.[a-z_]+)"""))
        {
            // In einer Auswahl (kennung => neue Werte) gehört nur die eine Liste dahinter dazu
            if (Regex.Match(s[m.Index..Math.Min(s.Length, m.Index + 1500)], @"^(?:""berg\.[a-z_]+""(?: or )?)+ => new \(string, object\?\)\[\] \{(.*?)\}(?:, ""berg|, _)", RegexOptions.Singleline) is { Success: true } wahl) { if (!r.TryGetValue(m.Groups[1].Value, out var eins)) r[m.Groups[1].Value] = eins = new(StringComparer.Ordinal); foreach (Match n in name.Matches(wahl.Groups[1].Value)) if (Bergangaben.Namen.ContainsKey(n.Groups[1].Value)) eins.Add(n.Groups[1].Value); continue; }
            string satz = Anweisung(s, m.Index); if (!satz.Contains(".Mit(", StringComparison.Ordinal) && !satz.Contains("(\"", StringComparison.Ordinal)) continue; if (!r.TryGetValue(m.Groups[1].Value, out var l)) r[m.Groups[1].Value] = l = new(StringComparer.Ordinal);
            foreach (Match n in name.Matches(satz)) if (Bergangaben.Namen.ContainsKey(n.Groups[1].Value)) l.Add(n.Groups[1].Value); foreach (var (h, werte) in hilfen) if (Regex.IsMatch(satz, $@"\b{h}\(")) l.UnionWith(werte);
        }
        return r;
        static string Rumpf(string s, int ab) { int e = s.IndexOf("\n    }", ab, StringComparison.Ordinal), f = s.IndexOf(";\n", ab, StringComparison.Ordinal); int kurz = s.IndexOf("=>", ab, StringComparison.Ordinal), lang = s.IndexOf('{', ab); return s[ab..(kurz >= 0 && (lang < 0 || kurz < lang) ? f : e < 0 ? s.Length : e)]; }
        static string Anweisung(string s, int ab) { int tiefe = 0; bool text = false; for (int i = ab; i < s.Length; i++) { char c = s[i]; if (c == '"' && s[i - 1] != '\\') text = !text; if (text) continue; if (c is '(' or '{') tiefe++; if (c is ')' or '}') tiefe--; if (c == ';' && tiefe <= 0 || tiefe < -2) return s[ab..i]; } return s[ab..]; }
    }

    public static void Lauf(int zahl, int fahrten, string nach, TextWriter aus)
    {
        Lagewerte.Alles = true; Lagewerte.Zaehle = Zaehle; var uhr = System.Diagnostics.Stopwatch.StartNew(); var arten = Szenentouren.Alle.Where(t => Ort.Karte(t.Gegend) is not null).ToArray();
        for (_nr = 0; _nr < zahl; _nr++)
        {
            var t = arten[_nr % arten.Length]; try { using var k = Szenentouren.Kern(t, 7000 + _nr, _nr % 5 == 0 ? Spielweise.Selbst : Spielweise.Ueberspringen, 1 + _nr / 4 % 4, Math.Max(1, t.Stufe - _nr % 5)); Szenentouren.Lauf(k); } catch (PruefungFehlt e) { aus.WriteLine($"Tour {_nr}: {e.Message}"); }
            if (_nr % 100 == 99) aus.WriteLine($"{_nr + 1} Touren, {uhr.Elapsed.TotalSeconds:0} s");
        }
        _fahrt = true; if (fahrten > 0 && Leiten.EverestKarte.Kern() is { } ek) using (ek) for (_nr = 0; _nr < fahrten; _nr++)
        {
            var (x, _, _) = Leiten.EverestKarte.Beginne(ek, _nr * 8, 4 + _nr % 3 * 4, _nr % 4 * 8, 5 + _nr % 5, spieler: true); int ich = x.Leute.First(l => l.M.Spieler).Nummer; x.Funk = _nr % 3 != 2; var z = ek.BeginneLagerszenen(ich); int tage = 0; while (x.Stand == Kern.Leiten.Expeditionsstand.Laeuft && ++tage < 90) { ek.RechneTag(); z.Tag(); } ek.BeendeExpedition();
        }
        Lagewerte.Alles = false; Lagewerte.Zaehle = null; File.WriteAllText(nach, Schreibe(zahl, fahrten)); aus.WriteLine($"{Liste.Count} Ereignisse, {uhr.Elapsed.TotalSeconds:0} s");
    }

    private static string Schreibe(int zahl, int fahrten)
    {
        var s = new StringBuilder(); var code = ImProgramm(); var de = De; var allgemein = Bergangaben.Allgemein.ToHashSet(StringComparer.Ordinal);
        s.AppendLine("# Welche Werte die Texte am Berg benutzen dürfen").AppendLine().AppendLine($"Aus dem Programm erzeugt mit `dotnet run -- textwerte`, nicht von Hand ändern. Gezählt in {zahl.ToString("#,0", de)} Touren (Nose, Eiger Nordwand, Eiger Westflanke, Jebel Rum, eine bis vier Personen) und {fahrten} Expeditionen am Everest.").AppendLine();
        s.AppendLine("**So benutzt man sie**").AppendLine();
        s.AppendLine("- Im Satz in geschweiften Klammern: `{meter}`, `{helfer}`, `{wo}`. Ein Wort (Art Wort) steht nie im Satz, es sucht nur die Fassung aus.");
        s.AppendLine("- Als Bedingung: `\"wenn\": {\"grund\": \"wetter\", \"meter_ab\": 10}`. Die Regeln dazu stehen in `daten/ereignisliste.json` unter bedingungen.");
        s.AppendLine("- Fehlt ein Wert, kommt die Fassung einfach nicht. Es bleibt nie eine Lücke leer. Zu jedem Ereignis muss es deshalb Fassungen geben, die ohne Werte auskommen, außer er ist immer da.");
        s.AppendLine("- `{er}`, `{ihn}`, `{sein}` und so weiter richten sich nach Mann oder Frau. `{er_helfer}` meint den Helfer.");
        s.AppendLine("- Orte: `{wo}`, `{wohin}`, `{von_wo}`, `{darueber}`, `{darunter}`, dazu `{naechster_…}`, `{letzter_…}`, `{ziel_…}`, `{gegenueber_…}`, `{wohin_ort_…}`, `{von_ort_…}` mit name, den, wo, wohin, von_wo, darueber, darunter.").AppendLine();
        s.AppendLine("## Was die Werte heißen").AppendLine().AppendLine("| Wert | Art | Bedeutung | Bei jedem Ereignis |").AppendLine("|---|---|---|---|");
        foreach (var (n, (art, was)) in Bergangaben.Namen.OrderBy(x => x.Key, StringComparer.Ordinal)) s.AppendLine($"| `{n}` | {art} | {was} | {(allgemein.Contains(n) ? "ja, soweit es ihn dort gibt" : "")} |");
        s.AppendLine().AppendLine("## Die Werte, die es überall gibt").AppendLine().AppendLine("Wie oft sie da waren, über alle Ereignisse zusammen.").AppendLine().AppendLine("| Wert | Da in | Wörter oder Zahlen |").AppendLine("|---|---|---|");
        int alle = Liste.Values.Sum(z => z.Mal); foreach (string n in Bergangaben.Allgemein) { var v = new Wertzaehler(); foreach (var z in Liste.Values) if (z.Werte.TryGetValue(n, out var x)) { v.Mal += x.Mal; v.Ab = Math.Min(v.Ab, x.Ab); v.Bis = Math.Max(v.Bis, x.Bis); foreach (var (w, m) in x.Worte) v.Worte[w] = v.Worte.GetValueOrDefault(w) + m; } s.AppendLine($"| `{n}` | {(alle == 0 ? 0 : v.Mal == alle ? 100 : Math.Min(99, 100.0 * v.Mal / alle)):0} % | {Was(n, v, 24)} |"); }
        s.AppendLine().AppendLine("## Die Ereignisse").AppendLine().AppendLine("Hier stehen die Werte, die dieses Ereignis zusätzlich hat oder genauer meint als sonst (`leute` beim Pendeln sind die, die schon drüben sind). Je 1.000 Touren heißt, in so vielen von 1.000 Touren kam es mindestens einmal. Ein Strich heißt, in den Probetouren kam es nicht vor, die Werte stehen dann aus dem Programm da, ohne Wörter.").AppendLine();
        foreach (var gruppe in Bergereignisse.Alle.GroupBy(a => a.Gruppe))
        {
            s.AppendLine($"### {gruppe.Key}").AppendLine().AppendLine("| Ereignis | Wann es kommt | Je 1.000 Touren | Je 100 Expeditionen | Immer da | Kann fehlen |").AppendLine("|---|---|---|---|---|---|");
            foreach (var a in gruppe)
            {
                var z = Liste.GetValueOrDefault(a.Kennung); var eigen = new SortedSet<string>(StringComparer.Ordinal); if (z is not null) eigen.UnionWith(z.Werte.Keys); if (code.TryGetValue(a.Kennung, out var c)) eigen.UnionWith(c); eigen.RemoveWhere(n => allgemein.Contains(n) && !(c?.Contains(n) == true));
                var fest = a.Leute.Concat(a.Werte).Select(x => $"{{{x}}}"); var immer = z is null ? new List<string>() : eigen.Where(n => z.Werte.TryGetValue(n, out var v) && v.Mal == z.Mal && z.Mal >= 5).ToList(); string Zeig(string n) => $"`{n}`" + (z?.Werte.GetValueOrDefault(n) is { } v ? " (" + Was(n, v, 14) + ")" : "");
                s.AppendLine($"| `{a.Kennung[5..]}` | {a.Anlass} | {(z is null || z.Touren.Count == 0 ? "–" : z.Touren.Count * 1000.0 / zahl >= 1 ? (z.Touren.Count * 1000.0 / zahl).ToString("0", de) : "unter 1")} | {(z is null || z.Fahrten.Count == 0 ? "–" : (z.Fahrten.Count * 100.0 / fahrten).ToString("0", de))} | {string.Join(", ", fest.Concat(immer.Select(Zeig)))} | {string.Join(", ", eigen.Except(immer).Select(Zeig))} |");
            }
            s.AppendLine();
        }
        return s.ToString().Replace("\r", "");
    }
    private static string Was(string name, Wertzaehler v, int hoechstens)
    {
        if (v.Worte.Count > 0) return string.Join(", ", v.Worte.OrderByDescending(x => x.Value).Take(hoechstens).Select(x => x.Key)) + (v.Worte.Count > hoechstens ? " und mehr" : ""); if (v.Ab > v.Bis) return "";
        var art = Bergangaben.Namen.TryGetValue(name, out var x) ? x.Art : Angabeart.Zahl; if (art is Angabeart.Person) return "Name"; if (art is Angabeart.Ort) return "Ort"; string Z(double d) => Math.Round(d, d < 10 && d != Math.Floor(d) ? 1 : 0).ToString(De); return v.Ab == v.Bis ? Z(v.Ab) : Z(v.Ab) + " bis " + Z(v.Bis);
    }
}
