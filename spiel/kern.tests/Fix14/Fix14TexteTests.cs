using System.Text.RegularExpressions;
using MountainMaster.Kern;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Szenen;
using MountainMaster.Kern.Welt;
using MountainMaster.Tests.Szenen;

namespace MountainMaster.Tests.Fix14;

/// <summary>FIX-14 Teil D: Sätze, Knöpfe und Namen passen zur Lage. Jede Gruppe aus BERICHT_REDPROTO.md hat hier eine feste Prüfung. Alle waren auf dem Stand vorher rot (78b4e896).</summary>
public static class Fix14TexteTests
{
    private static IEnumerable<Satz> Alle(Szene s) => s.Ergebnis.Concat(s.Jetzt).Concat(s.Gesagt);
    private static Lazy<List<(string Tour, Szene S, string Text, Satz Satz, List<string> Wetter, string Zeit, bool VorherVerlust)>> _saetze = new(() => Lies(false)), _not = new(() => Lies(true));

    /// <summary>Viele ganze Touren, jeder Satz mit dem Wetter und der Tageszeit, die in der Kopfzeile darüber stehen.</summary>
    private static List<(string, Szene, string, Satz, List<string>, string, bool)> Lies(bool not)
    {
        var l = new List<(string, Szene, string, Satz, List<string>, string, bool)>();
        for (int nr = 0; nr < 32; nr++)
        {
            var t = Szenentouren.Alle[nr % 4]; if (Ort.Karte(t.Gegend) is null) continue; using var k = Szenentouren.Kern(t, 900 + nr, Spielweise.Selbst, 1 + nr % 3, Math.Max(2, t.Stufe - nr % 5), kippt: nr % 4 < 2); var f = k.Szenen!; bool verlust = false;
            void Sieh(Szene s)
            {
                var w = f.Erzaehler.Berglage(s.Feld, s.Tag, s.Uhr); foreach (var x in Alle(s)) l.Add((t.Name + " " + nr, s, f.Text(x), x, w.Wetter!.ToList(), w.Zeit!, verlust)); if (Alle(s).Any(x => x.Kennung is "berg.tot" or "berg.absturz" or "berg.zurueckgelassen")) verlust = true;
            }
            if (not && nr % 3 == 2) { int szene = 0; Szenentouren.Lauf(k, null, s => { Sieh(s); if (++szene == 3 + nr % 4 && k.Bergtour!.Gruppen[0].Leute.Count > 1) { Stirbt(k.Koerperregeln, k.Bergtour.Gruppen[0].Leute[1].Koerper); verlust = true; } }); }
            else if (not) Szenentouren.MitBeinbruch(k, nr % 3 == 0 ? 0 : 1, 4 + nr % 5, null, Sieh); else Szenentouren.Lauf(k, null, Sieh);
        }
        return l;
    }
    private static void Stirbt(Koerperregeln r, Koerper k) { var m = typeof(Koerperregeln).GetMethods(System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Static).First(x => x.Name == "Stirbt" && x.GetParameters().Length == 3); m.Invoke(m.IsStatic ? null : r, new object?[] { k, Todesursache.Kaelte, null }); }
    private static void Leer(IEnumerable<string> falsch, string was) { var l = falsch.Distinct().ToList(); Ist.Wahr(l.Count == 0, $"{was}, {l.Count} mal: " + string.Join(" / ", l.Take(8))); }

    // ---- Sätze passen nicht zu Wetter, Ort, Zeit oder Zustand --------------------------------------------------------------------------------------------

    /// <summary>34, 35, 45: Was ein Satz vom Wetter und von der Tageszeit sagt, stimmt dort, wo er steht.</summary>
    [Pruefung("test")]
    public static void F34_F35_F45_Saetze_passen_zu_Wetter_und_Tageszeit()
    {
        var regeln = new (string Wort, Func<List<string>, string, bool> Stimmt)[]
        {
            (@"^It rains\.|^It(?: is|'s) raining|^It starts to rain|^Rain\.|^The rain's|^You eat with your hood up", (w, _) => w.Contains("regen")), (@"begins to snow|^Snow is falling|^It's snowing|It snows as if", (w, _) => w.Contains("schneefall")), (@"The wind has gone|The wind drops|Not a breath of wind", (w, _) => !w.Contains("wind") && !w.Contains("sturm")),
            (@"^It gets light|^It's getting light|light enough now to put the lamp away", (_, z) => z is "nacht" or "frueh" or "morgen"), (@"^There's a thunderstorm|^It's thundering|^The thunder rolls", (w, _) => w.Contains("gewitter")), (@"^The first flakes|^Snow is settling|^Wet snow", (w, _) => w.Contains("schneefall")),
            (@"It's a clear night|^The stars go out|^The sky's clear|^The sun touches|^The moon comes", (w, _) => w.Contains("klar")), (@"^The wind gets up|^It's blowing now", (w, _) => w.Contains("wind") || w.Contains("sturm")), (@"^Fog comes up|^The fog is here|^In the fog", (w, _) => w.Contains("nebel")),
            (@"Blue from one end|Good weather at last|The sky opens", (w, _) => w.Contains("klar")), (@"good morning", (_, z) => z is "nacht" or "frueh" or "morgen"), (@"Everything is frozen in place|frozen like concrete", (w, _) => w.Contains("frost") && !w.Contains("regen")), (@"The storm is over|The storm has", (w, _) => !w.Contains("sturm")),
        };
        var falsch = new List<string>(); int n = 0; foreach (var x in _saetze.Value.Concat(_not.Value)) foreach (var (wort, stimmt) in regeln) if (Regex.IsMatch(x.Text, wort, RegexOptions.IgnoreCase)) { n++; if (!stimmt(x.Wetter, x.Zeit)) falsch.Add($"{x.Tour}, {string.Join("+", x.Wetter)}, {x.Zeit}: {x.Text}"); }
        // Jeder Satz neben seiner eigenen Bedingung, und zwar in dem Augenblick, in dem er dasteht, nicht nur, als er ausgesucht wurde
        var berg = KletterHilfe.Neu(1); int mit = 0; foreach (var x in _saetze.Value.Concat(_not.Value)) if (x.Satz.Kennung.Length > 0 && !berg.Szenenregeln.IstNotfall(x.Satz.Kennung) && berg.Texte.Berg.Fassungen(x.Satz.Kennung).FirstOrDefault(q => q.Schluessel == x.Satz.Schluessel) is { } f) foreach (var (was, werte) in f.Worte) if (was is "wetter" or "zeit") { mit++; if (x.Satz.Zeit < x.S.Tag.ToDateTime(TimeOnly.MinValue).AddHours(x.S.Uhr - .4) && !(was == "zeit" ? werte.Contains(x.Zeit) : werte.Any(x.Wetter.Contains))) falsch.Add($"{x.Tour}, jetzt {string.Join("+", x.Wetter)}, {x.Zeit}, Satz von {x.Satz.Um:0} Uhr: {x.Text}"); }
        Console.WriteLine($"       {n} Sätze über das Wetter, {mit} Bedingungen für Wetter oder Tageszeit in {_saetze.Value.Count + _not.Value.Count} Sätzen"); Ist.Wahr(n > 3 && mit > 60, "genug davon"); Leer(falsch, "passt nicht");
    }

    /// <summary>37: Ist jemand tot oder zurückgelassen, kommt nichts Heiteres mehr. Dazu Fund 1 von Prüfer 8: Neben einer Notlage steht nichts vom Gehen, vom Gipfel oder vom schönen Wetter.</summary>
    [Pruefung("test")]
    public static void F37_Nach_einem_Verlust_und_in_der_Not_nichts_Heiteres()
    {
        var heiter = new Regex(@"good thing about being alone|find your own speed|Good weather at last|sold each other a horse|it will get better every time", RegexOptions.IgnoreCase); var falsch = new List<string>(); int not = 0, danach = 0;
        foreach (var x in _saetze.Value.Concat(_not.Value)) { if (x.VorherVerlust) { danach++; if (heiter.IsMatch(x.Text) || x.Satz.Kennung is "berg.heiterer_moment" or "berg.ruhiger_moment") falsch.Add(x.Tour + " nach dem Verlust: " + x.Text); } if (x.S.Wahlen.Any(w => w.Hilfe is not null)) { not++; if (x.Satz.Kennung is "berg.gipfel_nah" or "berg.leicht_voran" or "berg.wird_leichter" or "berg.wetter_besser" or "berg.gelaende_neu" or "berg.rast" or "berg.heiterer_moment") falsch.Add(x.Tour + " in der Not: " + x.Text); } }
        Console.WriteLine($"       {not} Sätze neben einer Notlage, {danach} nach einem Verlust"); Ist.Wahr(not > 20, "genug davon"); Leer(falsch, "passt nicht");
    }

    /// <summary>40: Mit dem eigenen Tod endet das Tagebuch.</summary>
    [Pruefung("test")]
    public static void F40_Nach_dem_eigenen_Tod_schreibt_niemand_weiter()
    {
        if (Leiten.EverestKarte.Kern() is not { } k) throw new PruefungFaelltAus("die Karte liegt hier nicht"); using var _ = k; int nachher = 0, gestorben = 0;
        for (int nr = 0; nr < 2; nr++)
        {
            var (x, _, _) = Leiten.EverestKarte.Beginne(k, nr * 8, 8, 8, 8, spieler: true); var ich = x.Leute.First(l => l.M.Spieler); var z = k.BeginneLagerszenen(ich.Nummer); int tot = -1;
            for (int tag = 0; tag < 40 && x.Stand == Kern.Leiten.Expeditionsstand.Laeuft; tag++) { if (tag == 12 + nr) { Stirbt(k.Koerperregeln, ich.M.Koerper); gestorben++; tot = tag; } k.RechneTag(); int vor = z.Tagebuch.Count; z.Tag(); if (tot >= 0 && tag > tot + 1) nachher += z.Tagebuch.Count - vor; }
            k.BeendeExpedition();
        }
        Ist.Gleich(2, gestorben, "beide Male gestorben"); Ist.Gleich(0, nachher, "Einträge nach dem eigenen Tod");
    }

    /// <summary>44: Am Einstieg stehen sie nur am Fuß der Kletterei, nicht mitten auf einem Gehweg.</summary>
    [Pruefung("test")]
    public static void F44_Der_Einstieg_ist_am_Fuss_der_Kletterei()
    {
        var falsch = new List<string>(); int mal = 0; foreach (var x in _saetze.Value.Where(x => x.Satz.Kennung == "berg.einstieg")) { mal++; if (x.Tour.StartsWith("westflanke") && x.S.Uhr > 9) falsch.Add($"{x.Tour} um {x.S.Uhr:0}: {x.Text}"); }
        Ist.Wahr(mal > 3, "es gab Einstiege"); Leer(falsch, "kein Einstieg"); foreach (var t in _saetze.Value.Where(x => x.Satz.Kennung == "berg.einstieg").GroupBy(x => x.Tour)) Ist.Wahr(t.Select(x => x.S.Nr).Distinct().Count() == 1, t.Key + ": nur einmal");
    }

    // ---- Knöpfe und Karten -------------------------------------------------------------------------------------------------------------------------------

    /// <summary>30, 31, 62: Kein Knopf steht zweimal da, „wohl“ steht nicht unter jeder Antwort, und biwakiert wird nicht am Vormittag.</summary>
    [Pruefung("test")]
    public static void F30_F31_F62_Knoepfe_sagen_etwas()
    {
        var falsch = new List<string>(); int karten = 0; var k = new Lazy<Spielkern>(() => KletterHilfe.Neu(1));
        foreach (var g in _saetze.Value.Concat(_not.Value).GroupBy(x => (x.Tour, x.S)))
        {
            var s = g.Key.S; var w = s.Wahlen.Where(x => x.Geht).ToArray(); if (w.Length == 0) continue; karten++; foreach (var d in w.GroupBy(x => x.Was).Where(d => d.Count() > 1)) falsch.Add($"{g.Key.Tour}: zweimal {d.Key}");
            if (w.All(x => x.Meinung is "entscheiden.meinung_wohl")) falsch.Add($"{g.Key.Tour}: nur wohl"); if (s.Uhr is >= 5 and < 14 && g.First().Zeit is "morgen" or "mittag" && w.Any(x => x.Was == "entscheiden.was_biwak")) falsch.Add($"{g.Key.Tour}: Biwak um {s.Uhr:0}");
        }
        Console.WriteLine($"       {karten} Karten"); Leer(falsch, "Knöpfe");
    }

    // ---- Bericht -----------------------------------------------------------------------------------------------------------------------------------------

    /// <summary>10, 47, 63: Die Überschrift behauptet nicht, alles sei selbst entschieden, Tote stehen in einer Zeile, und „von hier ging es nicht weiter“ ist keine Entscheidung.</summary>
    [Pruefung("test")]
    public static void F10_F47_F63_Der_Bericht_sagt_was_war()
    {
        var t = KletterHilfe.Neu(1).Texte; t.WaehleSprache("de"); Ist.Wahr(!t.Hole("szene.bericht_warum").Contains("selbst entschieden"), "die Überschrift: " + t.Hole("szene.bericht_warum")); int tote = 0;
        for (int nr = 0; nr < 12; nr++)
        {
            var art = Szenentouren.Alle[nr % 2 == 0 ? 0 : 1]; if (Ort.Karte(art.Gegend) is null) continue; using var k = Szenentouren.Kern(art, 1300 + nr, Spielweise.Ueberspringen, 3, 2); Szenentouren.Lauf(k); var v = k.Bergtour!.Verlauf;
            foreach (var l in k.Bergtour.Gruppen[0].Leute.Skip(1).Where(l => !v.Tote.Contains(l.Nummer)).ToArray()) v.Vorfaelle.Add(new Kern.Leiten.Tourvorfall(l.Nummer, Kern.Leiten.Vorfallart.Tot, v.Ausgangspunkt, v.Beginn, 12, Todesursache.Kaelte));
            var b = k.Szenen!.Bericht(); int zeilen = b.Count(z => z.Art == "tot"); tote += v.Tote.Count() > 1 ? 1 : 0; Ist.Wahr(zeilen <= 1, $"{nr}: {zeilen} Zeilen Tote"); Ist.Wahr(!b.Any(z => z.Art == "warum" && k.Texte.Hole(z.Wert).Contains(k.Texte.Hole("szene.grund_kein_weg"))), nr + ": kein Weg weiter ist keine Entscheidung");
        }
        Ist.Wahr(tote > 4, "es gab Touren mit mehreren Toten");
    }

    // ---- Allein, Namen, Sprache --------------------------------------------------------------------------------------------------------------------------

    /// <summary>13: Wer allein ist, liest nichts von euch.</summary>
    [Pruefung("test")]
    public static void F13_Allein_heisst_du_und_nicht_ihr()
    {
        var falsch = new List<string>(); int n = 0; var mehrere = new Regex(@"\b(each other|both of you|one another|the two of you|everybody|all of you|yourselves)\b", RegexOptions.IgnoreCase); var ihr = new Regex(@"\b([Ii]hr|[Ee]uch|[Ee]ure[mnrs]?)\b");
        for (int nr = 0; nr < 12; nr++)
        {
            var t = Szenentouren.Alle[nr % 4]; if (Ort.Karte(t.Gegend) is null) continue; using var k = Szenentouren.Kern(t, 1500 + nr, Spielweise.Selbst, 1, t.Stufe - nr % 3); var f = k.Szenen!;
            void Sieh(Szene s) { foreach (var x in Alle(s)) { n++; string en = f.Text(x); if (mehrere.IsMatch(en)) falsch.Add(en); if (x.Kennung.Length == 0) { k.Texte.WaehleSprache("de"); string de = f.Text(x); k.Texte.WaehleSprache("en"); if (ihr.IsMatch(de)) falsch.Add(de); } } }
            if (nr % 2 == 0) Szenentouren.Lauf(k, null, Sieh); else Szenentouren.MitBeinbruch(k, 0, 3, null, Sieh);
            k.Texte.WaehleSprache("de"); var aus = f.Bericht().First(z => z.Art == "ausgang"); string a = k.Texte.Hole(aus.Wert); if (ihr.IsMatch(a)) falsch.Add(a);
        }
        Ist.Wahr(n > 100, "genug Sätze"); Leer(falsch, "allein");
    }

    /// <summary>50: Heißen zwei gleich, steht überall der ganze Name. 59: kein doppelter Name. 53: kein halb übersetzter Ort.</summary>
    [Pruefung]
    public static void F50_F53_F59_Namen()
    {
        Ist.Gleich("Normal Route", Kern.Seiten.Spiel.Titel.Englisch("Leichtester Weg: Normalweg"), "der doppelte Name"); var halb = new SortedSet<string>(StringComparer.Ordinal); int orte = 0, deutsch = 0, gleich = 0; var woerter = new Regex(@"\b(der|die|das|des|dem|den|vom|am|im|auf|unter|über|bei|und|mit|von|zum|zur)\b", RegexOptions.Compiled);
        var Zahlen = new Regex(@"[\d.,]+ ?(Fuß|m)\b"); var k = KletterHilfe.Neu(1); foreach (string d in Karten.Ordner(Ort.Wurzel()).SelectMany(Directory.GetDirectories))
        {
            string f = Path.Combine(d, "orte.json"); if (!File.Exists(f)) f = Directory.GetFiles(d, "orte.json", SearchOption.AllDirectories).FirstOrDefault() ?? ""; if (f.Length == 0) continue; using var j = System.Text.Json.JsonDocument.Parse(File.ReadAllBytes(f)); var liste = j.RootElement.ValueKind == System.Text.Json.JsonValueKind.Array ? j.RootElement : j.RootElement.EnumerateObject().Select(x => x.Value).FirstOrDefault(x => x.ValueKind == System.Text.Json.JsonValueKind.Array); if (liste.ValueKind != System.Text.Json.JsonValueKind.Array) continue;
            foreach (var o in liste.EnumerateArray()) if (o.TryGetProperty("name", out var n) && n.GetString() is { Length: > 0 } name) { orte++; string kurz = Bergnamen.Kurz(name), en = k.Bergnamen.Ort("keine", name, true); if (!woerter.IsMatch(kurz)) continue; deutsch++; if (en == kurz || en == k.Bergnamen.Menschen(kurz) || Zahlen.Replace(en, "") == Zahlen.Replace(kurz, "")) gleich++; else if (woerter.IsMatch(en)) halb.Add(kurz + " = " + en); }
        }
        Console.WriteLine($"       {orte} Orte, {deutsch} mit deutschen Wörtern, davon {gleich} unverändert, {halb.Count} halb"); Ist.Wahr(halb.Count == 0, "halb deutsch: " + string.Join(" / ", halb.Take(10)));
    }
}
