using System.Text.Json;
using System.Text.RegularExpressions;
using MountainMaster.Kern;
using MountainMaster.Kern.Entscheiden;

namespace MountainMaster.Tests.Bergsaetze;

/// <summary>Die Texte der Ereignisse am Berg (S5.2, P39, P258). Liste in daten/ereignisliste.json, Sätze in spiel/texte/berg.en.json, Kennungen von S4a in Bergereignis.cs.</summary>
public static class BergtexteTests
{
    private sealed record Eintrag(string Kennung, bool Haeufig, string[] Leute, string[] Werte, string[] Person, string? Nach);

    private static readonly string Wurzel = Ort.Wurzel();
    private static readonly Lazy<Spielkern> K = new(() => { var k = new Spielkern(Wurzel, 1); k.Starte(); return k; });
    private static Bergtexte Berg => K.Value.Texte.Berg;
    private static readonly Lazy<Dictionary<string, Eintrag>> L = new(LiesListe);
    private static readonly Regex Luecke = new(@"\{([^}]*)\}", RegexOptions.Compiled);

    private static Dictionary<string, Eintrag> LiesListe()
    {
        var d = new Dictionary<string, Eintrag>();
        foreach (var e in Json("daten/ereignisliste.json").GetProperty("ereignisse").EnumerateArray())
        {
            if (!e.TryGetProperty("kennung", out var k) || !k.GetString()!.StartsWith("berg.", StringComparison.Ordinal)) continue;
            string[] T(string n) => e.GetProperty(n).EnumerateArray().Select(x => x.GetString()!).ToArray();
            Ist.Wahr(d.TryAdd(k.GetString()!, new(k.GetString()!, e.GetProperty("haeufig").GetBoolean(), T("leute"), T("werte"), T("person"), e.TryGetProperty("unterschieden_nach", out var n) ? n.GetString() : null)), "jede Kennung steht nur einmal in der Liste: " + k);
            Ist.Wahr(T("regel").Length > 0 && e.GetProperty("wann").GetString()!.Length > 0 && e.GetProperty("beispiel").GetString()!.Length > 0, "Regel, Anlass und Beispiel sind ausgefüllt: " + k);
        }
        return d;
    }

    private static JsonElement Json(string datei) { using var doc = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(Wurzel, datei))); return doc.RootElement.Clone(); }
    private static string Satz(Bergfassung f) => K.Value.Texte.Hole(f.Schluessel);
    private static IEnumerable<(string Kennung, Bergfassung F, string Text)> Alle() => Berg.Kennungen.SelectMany(k => Berg.Fassungen(k).Select(f => (k, f, Satz(f))));
    private static void Leer(IEnumerable<string> fehler, string was) { var l = fehler.Take(12).ToList(); Ist.Wahr(l.Count == 0, was + ": " + string.Join(" / ", l)); }
    private static IEnumerable<string?> Personen(Eintrag e) => e.Person.Length == 0 ? new string?[] { null } : e.Person;

    /// <summary>Den Text dazu schreibt TEXTE noch, bis dahin erzählt das Spiel davon nichts (TEXTWERTE Punkt 10).</summary>
    private static bool Offen(Eintrag e) => Bergereignisse.NochOhneText.Contains(e.Kennung) && Berg.Fassungen(e.Kennung).Count == 0;

    // ---- Fehlende Texte ------------------------------------------------------------------------------------------------

    [Pruefung]
    public static void Jedes_Ereignis_am_Berg_steht_in_der_Liste_und_hat_Texte()
    {
        Ist.Wahr(K.Value.Bericht.Ok && !K.Value.Bericht.Meldungen.Any(m => m.Datei.Contains("berg.")), "berg.en.json ist ohne Meldung geladen: " + K.Value.Bericht + " " + string.Join("; ", K.Value.Bericht.Meldungen.Where(m => m.Datei.Contains("berg.")).Take(5)));
        Leer(Bergereignisse.Alle.Select(a => a.Kennung).Where(k => Berg.Fassungen(k).Count == 0 && !Bergereignisse.NochOhneText.Contains(k)), "Ereignisse aus Bergereignis.cs ohne Text");
        Leer(Bergereignisse.Alle.Select(a => a.Kennung).Where(k => !L.Value.ContainsKey(k)), "Ereignisse aus Bergereignis.cs, die in daten/ereignisliste.json fehlen");
        Leer(L.Value.Keys.Where(k => Berg.Fassungen(k).Count == 0 && !Bergereignisse.NochOhneText.Contains(k)), "Ereignisse aus daten/ereignisliste.json ohne Text");
        Leer(Berg.Kennungen.Where(k => !L.Value.ContainsKey(k)), "Texte zu Ereignissen, die nicht in der Liste stehen");
        Leer(Berg.Kennungen.Where(k => !Regex.IsMatch(k, @"^berg\.[a-z][a-z_]*$")), "Kennungen mit falscher Form");
    }

    [Pruefung]
    public static void Liste_und_Bergereignis_sagen_dasselbe()
    {
        var fehler = new List<string>();
        foreach (var a in Bergereignisse.Alle)
        {
            if (!L.Value.TryGetValue(a.Kennung, out var e)) continue;
            if (a.Haeufig != e.Haeufig) fehler.Add(a.Kennung + " häufig");
            if (!a.Leute.SequenceEqual(e.Leute)) fehler.Add(a.Kennung + " Leute");
            if (!a.Werte.SequenceEqual(e.Werte)) fehler.Add(a.Kennung + " Werte");
        }
        Leer(fehler, "daten/ereignisliste.json und Bergereignis.cs passen nicht zusammen");
    }

    [Pruefung]
    public static void Haeufige_haben_acht_Fassungen_und_seltene_drei()
    {
        var fehler = new List<string>();
        foreach (var e in L.Value.Values)
            foreach (string? p in Personen(e))
            {
                int n = Berg.Fassungen(e.Kennung).Count(f => f.Person is null || p is null || f.Person == p);
                if (n < (e.Haeufig ? 8 : 3) && !Offen(e)) fehler.Add($"{e.Kennung} {p} hat nur {n}");
            }
        Leer(fehler, "Zu wenig Fassungen");
    }

    /// <summary>Was jede Gruppe im Normalfall dabeihat. Sätze, die davon reden, fallen nur ohne dieses Teil weg (FIX-13, Fund 100).</summary>
    private static readonly string[] Ueblich = { "seil", "zelt", "handschuhe", "kocher" };

    /// <summary>Egal wo, wann und bei welchem Wetter etwas passiert: Es gibt immer genug Fassungen, die dann stimmen.</summary>
    [Pruefung]
    public static void In_jeder_Lage_passen_genug_Fassungen()
    {
        var wetter = new[] { "klar", "trueb", "wind", "sturm", "schneefall", "regen", "nebel", "gewitter" };
        var zeiten = new[] { "nacht", "frueh", "morgen", "mittag", "nachmittag", "abend" };
        var fehler = new SortedSet<string>();
        foreach (var e in L.Value.Values.Where(e => !Offen(e)))
            foreach (string? p in Personen(e))
                foreach (string g in Bausteine())
                    foreach (string w in wetter)
                        foreach (string z in zeiten)
                            for (int i = 0; i < 6; i++)
                            {
                                // Ohne Höhe, Eigenschaften und alles, was nicht jedes Ereignis mitbringt: das ist der ärmste Fall
                                int zahl = i / 2 + 1; var lage = new Berglage(p, g, new[] { w }, z, Allein: zahl == 1, Richtung: (i & 1) == 0 ? "auf" : "ab") { Zahl = zahl, Mit = Ueblich };
                                int n = Berg.Passende(e.Kennung, lage).Count, soll = e.Nach is not null ? 1 : e.Haeufig ? 4 : 2;
                                if (n < soll) fehler.Add($"{e.Kennung} {p} {(zahl == 1 ? "allein" : zahl == 2 ? "zu zweit" : "zu dritt")}, {lage.Richtung}: {n}");
                            }
        // Was sich nur nach etwas Bestimmtem unterscheidet, prüft der nächste Test
        fehler.RemoveWhere(f => L.Value[f.Split(' ')[0]].Nach is not null);
        Leer(fehler, "Zu wenig passende Fassungen");
    }

    /// <summary>FIX-5c, Fund C1: Zu zweit gibt es kein everybody und keine others, zu dritt kein both.</summary>
    [Pruefung]
    public static void Die_Saetze_passen_zur_Zahl_der_Leute()
    {
        var viele = new Regex(@"\b(everybody|everyone|the others|the rest (of you (are|stand|have)|follow|stay|look)|all of (you|us)|you all(?! right))\b", RegexOptions.IgnoreCase); var beide = new Regex(@"\byou( have| had)? both\b|\bwe('ll| are| have)? both\b|\bthe two of you\b", RegexOptions.IgnoreCase);
        // Hier ist gemeint, wer sonst da ist: das ganze Lager, andere Teams, die Leute im Tal, oder nur der Spieler und der, von dem der Satz handelt
        var anders = new[] { "funk_", "warnung_funk", "plan_", "gipfelteam", "nicht_im_gipfelteam", "auftrag", "versprechen_", "ein_hochtraeger", "abbruch", "arzt_rat", "wer_macht_weiter", "posten_frei", "vorbeigelassen", "ueberholt", "engstelle", "konkurrenten", "andere_waren_zuerst", "notruf_", "markante_stelle", "bohrhaken", "wird_hell", "fremder", "heimgehen", "erkundung" };
        var fehler = new List<string>();
        foreach (var (k, f, text) in Alle())
        {
            if (anders.Any(a => k.StartsWith("berg." + a, StringComparison.Ordinal))) continue; string? leute = f.Worte.Where(w => w.Was == "leute").Select(w => w.Werte[0]).FirstOrDefault();
            if (viele.IsMatch(text) && leute != "viele") fehler.Add($"{f.Schluessel} passt erst ab drei Leuten: {text}"); if (beide.IsMatch(text) && leute != "zweit" && f.Person is null) fehler.Add($"{f.Schluessel} passt nur zu zweit: {text}");
        }
        Leer(fehler, "Falsche Zahl der Leute");
        foreach (string s in new[] { "einstieg_10", "neue_stelle_5", "umkehr_10", "wird_dunkel_8", "abstieg_lang_9", "nacht_8", "will_biwakieren_8" }) { var f = Alle().Single(x => x.F.Schluessel == "berg." + s).F; Berglage L(int n) => new(f.Person, Zeit: "nacht", Allein: n == 1, Eigenschaften: new[] { "cautious" }) { Zahl = n }; Ist.Wahr(!f.Passt(L(1)) && !f.Passt(L(2)) && f.Passt(L(3)) && f.Passt(L(4)), s + " erst ab drei"); }
        foreach (string s in new[] { "will_biwakieren_6", "muede_17" }) { var f = Alle().Single(x => x.F.Schluessel == "berg." + s).F; Berglage L(int n) => new(f.Person, Zeit: "abend", Allein: n == 1) { Zahl = n }; Ist.Wahr(f.Passt(L(2)) && !f.Passt(L(3)), s + " nur zu zweit"); }
    }

    /// <summary>FIX-8: Was jemand will oder was sie beschließen, passt zu Wetter, Boden und Tageszeit. Bei 14 Grad und klarem Himmel sagt mittags niemand "I'm not going on in this. Let's dig in."</summary>
    [Pruefung]
    public static void Saetze_der_Entscheidungen_passen_zu_Wetter_Boden_und_Tageszeit()
    {
        string[] mies = { "sturm", "schneefall", "regen", "nebel", "gewitter" }, spaet = { "nachmittag", "abend", "nacht" }, dunkel = { "abend", "nacht" }, kalt = { "frost", "kalt" }, hell = { "frueh", "morgen", "mittag", "nachmittag", "abend" };
        var kennungen = new[] { "will_weiter", "will_umkehren", "will_warten", "will_biwakieren", "will_umweg", "will_haken", "will_seil", "uneinig", "widerspricht", "murrt", "weigert_sich", "einig", "fuehrer_entscheidet", "umkehr", "umkehrzeit", "allein_weiter", "teilt_sich" }.Select(x => "berg." + x).ToArray();
        // Was im Satz steht, und wann es stimmt
        var regeln = new (string Wort, Func<Berglage, bool> Stimmt)[]
        {
            (@"\bdig in\b", l => l.SchneeLiegt && l.Wetter!.Any(mies.Contains)), (@"\bin this\.|\bclear up\b|\bbetter later\b|this weather|until it's over", l => l.Wetter!.Any(mies.Contains)), (@"\btonight\b|for the night|rotten night", l => spaet.Contains(l.Zeit)),
            (@"in the dark\b|getting dark", l => dunkel.Contains(l.Zeit)), (@"\bfreeze\b|gets? cold\b", l => l.Wetter!.Any(kalt.Contains)), (@"\bearly to stop\b|it's early", l => l.Zeit is "morgen" or "mittag"), (@"too late\b", l => l.Zeit is not ("frueh" or "morgen")),
            (@"looks good|I can see|nothing in it that frightens|watching from|small dot|does not look very far", l => l.Wetter!.Contains("gut")), (@"I can see|small dot|does not look very far|nothing in it that frightens", l => hell.Contains(l.Zeit)), (@"snow has closed", l => l.Wetter!.Contains("schneefall")), (@"alone up there", l => l.Richtung == "auf"),
        };
        var alle = Alle().SelectMany(x => x.F.Worte).Where(x => x.Was == "eigenschaft").SelectMany(x => x.Werte).Distinct().ToArray(); var getroffen = new HashSet<string>(); var falsch = new SortedSet<string>();
        foreach (string[] w in new[] { new[] { "klar", "gut" }, new[] { "klar", "gut", "frost" }, new[] { "trueb", "gut" }, new[] { "trueb", "gut", "wind", "frost", "kalt" }, new[] { "trueb", "sturm", "kalt" }, new[] { "schneefall", "frost" }, new[] { "regen" }, new[] { "nebel" }, new[] { "gewitter", "regen" } })
            foreach (string z in new[] { "nacht" }.Concat(hell)) foreach (bool schnee in new[] { true, false }) foreach (string r in new[] { "auf", "ab" }) foreach (string k in kennungen) foreach (string? p in Personen(L.Value[k]))
            {
                var lage = new Berglage(p, null, w, z, null, false, 1970, 3000, r, schnee) { Zahl = 2, Mit = Ueblich }; int n = Berg.Passende(k, lage).Count; if (n < 2 && k != "berg.umkehrzeit") falsch.Add($"{k} {p} {string.Join(" und ", w)}, {z}: nur {n}");
                foreach (var f in Berg.Passende(k, lage with { Eigenschaften = alle, Zahl = 3 })) foreach (var (wort, stimmt) in regeln) if (Regex.IsMatch(Satz(f), wort, RegexOptions.IgnoreCase)) { getroffen.Add(wort); if (!stimmt(lage)) falsch.Add($"{f.Schluessel} bei {string.Join(" und ", w)}, {z}, {(schnee ? "Schnee" : "kein Schnee")}: {Satz(f)}"); }
            }
        Leer(falsch, "Sätze passen nicht zur Lage"); Ist.Gleich(regeln.Length, getroffen.Count, "jede Regel trifft mindestens einen Satz");
    }

    [Pruefung]
    public static void Jeder_Baustein_jede_Verletzung_jedes_Teil_und_jede_Todesursache_hat_Saetze()
    {
        var fehler = new List<string>();
        void Pruefe(string kennung, IEnumerable<string> werte, Func<string, Berglage> lage, int soll)
        {
            foreach (string? p in Personen(L.Value[kennung]))
                foreach (string w in werte)
                {
                    int n = Berg.Passende(kennung, lage(w) with { Person = p, Mit = Ueblich, Zahl = 2, Allein = false, Zeit = "morgen" }).Count;
                    if (n < soll) fehler.Add($"{kennung} {p} {w}: {n}");
                }
        }
        foreach (string r in new[] { "auf", "ab" }) Pruefe("berg.gelaende_neu", Bausteine(), w => new(Gelaende: w, Richtung: r), 1);
        Pruefe("berg.gelaende_neu", Bausteine(), w => new(Gelaende: w, Richtung: "auf"), 3);
        var verletzungen = Enum.GetValues<Zustandsart>().Where(z => z <= Zustandsart.Blitz).Select(z => Koerpertexte.Schluessel(z)["koerper.zustand_".Length..]).ToList();
        Ist.Wahr(verletzungen.Count == 15, "alle Verletzungen");
        Pruefe("berg.verletzt_schwer", verletzungen, w => new(Zustaende: new[] { w }), 2);
        Pruefe("berg.oedem", new[] { "lungenoedem", "hirnoedem" }, w => new(Zustaende: new[] { w }), 3);
        Pruefe("berg.krank", new[] { "durchfall", "hoehenhusten", "lungenentzuendung", "schlaganfall", "herzinfarkt" }, w => new(Zustaende: new[] { w }), 1);
        Pruefe("berg.tot", Enum.GetValues<Todesursache>().Where(t => t != Todesursache.Keine).Select(t => Koerpertexte.Schluessel(t)["koerper.tod_".Length..]), w => new(Ursache: w), 3);
        Pruefe("berg.teil_kaputt", Teile(), w => new(Teil: w), 3);
        Pruefe("berg.teil_verloren", new[] { "hammer", "handschuh", "pickel", "brille" }, w => new(Teil: w), 3);
        Pruefe("berg.biwak_im_seil", new[] { "im_seil", "haengematte", "portaledge", "portaledge_sturm" }, w => new(Unterkunft: w), 2);
        Pruefe("berg.ans_seil", new[] { "allein", "gruppe" }, w => new(Allein: w == "allein"), 3);
        foreach (var e in L.Value.Values.Where(e => e.Nach is not null))
            if (!new[] { "berg.gelaende_neu", "berg.verletzt_schwer", "berg.oedem", "berg.krank", "berg.tot", "berg.teil_kaputt", "berg.teil_verloren", "berg.biwak_im_seil", "berg.markante_stelle", "berg.ans_seil" }.Contains(e.Kennung)) fehler.Add(e.Kennung + " wird hier nicht geprüft");
        Leer(fehler, "Es fehlen Sätze");
    }

    // ---- Platzhalter, Bedingungen, Sätze -------------------------------------------------------------------------------

    /// <summary>Darf diese Lücke in einem Satz stehen? null heißt ja, sonst steht da, was falsch ist. Ob der Wert jedes Mal da ist, prüft das Spiel selbst, sonst passt die Fassung nicht.</summary>
    private static string? Bekannt(string luecke, Eintrag e)
    {
        string n = char.ToLowerInvariant(luecke[0]) + luecke[1..]; if (Kern.Szenen.Ortswendungen.Ist(n)) return null;
        if (Kern.Szenen.Fuerwort.Ist(n)) return Kern.Szenen.Fuerwort.Von(n) is var von && (von is "wer" or "wen" ? e.Leute.Contains(von) : Bergangaben.Namen.TryGetValue(von, out var wer) && wer.Art == Angabeart.Person) ? null : "meint niemanden";
        if (!Bergangaben.Namen.TryGetValue(n, out var was)) return "kennt das Spiel nicht"; return was.Art != Angabeart.Wort || n is "seite" or "gegenueber_richtung" ? null : "ist nur ein Wort zum Aussuchen und kann nicht im Satz stehen";
    }

    [Pruefung]
    public static void Alle_Platzhalter_sind_bekannt()
    {
        var fehler = new List<string>();
        foreach (var (k, f, text) in Alle())
        {
            if (!L.Value.TryGetValue(k, out var e)) continue;
            foreach (string p in Luecke.Matches(text).Select(m => m.Groups[1].Value))
            {
                if (!e.Leute.Contains(p) && !e.Werte.Contains(p)) { if (Bekannt(p, e) is { } warum) fehler.Add($"{f.Schluessel} {{{p}}} {warum}"); }
                else if (p == "wer" && f.Person == "du" || p == "wen" && f.Person == "dich") fehler.Add($"{f.Schluessel} {{{p}}} wäre der Spieler selbst");
                else if (p == "wer" && f.Person is null) fehler.Add($"{f.Schluessel} {{{p}}} ohne Angabe, für wen der Satz ist");
            }
            if (f.Person is not null && !e.Person.Contains(f.Person)) fehler.Add($"{f.Schluessel} Person {f.Person} gibt es bei diesem Ereignis nicht");
            if (text.Count(c => c == '{') != text.Count(c => c == '}') || text.Replace("{", "").Length + Luecke.Matches(text).Count != text.Length) fehler.Add(f.Schluessel + " Klammern");
        }
        Leer(fehler, "Platzhalter");
    }

    [Pruefung]
    public static void Alle_Bedingungen_kennt_das_Spiel()
    {
        var t = K.Value.Texte;
        IEnumerable<string> Hinter(string vorsilbe) => t.Schluessel.Where(k => k.StartsWith(vorsilbe)).Select(k => k[vorsilbe.Length..]);
        var b = Json("daten/ereignisliste.json").GetProperty("am_berg").GetProperty("bedingungen");
        HashSet<string> Worte(string n) => b.GetProperty(n).ValueKind == JsonValueKind.Array ? b.GetProperty(n).EnumerateArray().Select(x => x.GetString()!).ToHashSet() : b.GetProperty(n).EnumerateObject().Select(x => x.Name).ToHashSet();
        var erlaubt = new Dictionary<string, HashSet<string>>
        {
            ["gelaende"] = Bausteine().ToHashSet(), ["boden"] = Worte("boden"), ["wetter"] = Worte("wetter"), ["zeit"] = Worte("zeit"), ["leute"] = Worte("leute"), ["richtung"] = Worte("richtung"),
            ["schnee"] = Worte("schnee"), ["hilfe"] = Worte("hilfe"), ["eigenschaft"] = Hinter("kletterer.eig_").ToHashSet(), ["zustand"] = Hinter("koerper.zustand_").Concat(new[] { "verbunden", "geschient" }).ToHashSet(),
            ["ursache"] = Hinter("koerper.tod_").ToHashSet(), ["unterkunft"] = Hinter("lager.unterkunft_").ToHashSet(), ["teil"] = Teile().Concat(new[] { "hammer", "handschuh", "brille" }).ToHashSet(), ["stelle"] = Stellen(), ["mit"] = new() { "seil", "zelt", "schlitten", "handschuhe", "kocher", "geschlafen", "raeuber_gestern" },
        };
        Leer(Bergtexte.Bedingungen.Where(w => !b.TryGetProperty(w, out _)), "Bedingungen, die in daten/ereignisliste.json nicht erklärt sind");
        var fehler = new List<string>();
        var gemerkt = Alle().Select(x => x.F.Merkt).OfType<string>().Concat(Kern.Szenen.Tourgedaechtnis.VonSelbst).ToHashSet();
        foreach (var (_, f, _) in Alle())
        {
            foreach (var (was, werte) in f.Worte) foreach (string w in werte) if (!erlaubt[was].Contains(w)) fehler.Add($"{f.Schluessel} {was} {w}");
            foreach (var w in f.Wenn) if (!Bergangaben.Namen.TryGetValue(w.Name, out var was)) fehler.Add($"{f.Schluessel} wenn {w.Name}"); else if (was.Art == Angabeart.Person && w.Worte is [Bergangaben.Ich]) { } else if (w.Da is null && (w.Worte is not null) != (was.Art is Angabeart.Wort or Angabeart.Teil or Angabeart.Zustand or Angabeart.Name)) fehler.Add($"{f.Schluessel} wenn {w.Name} ist {was.Art}");
            foreach (var v in f.Vorher) if (v.War.StartsWith("berg.", StringComparison.Ordinal) ? !L.Value.ContainsKey(v.War.Split(':')[0]) : !gemerkt.Contains(v.War)) fehler.Add($"{f.Schluessel} vorher {v.War}");
            if (f.Verlust is { } weg && !Bergtour.Verluste.Contains(weg)) fehler.Add($"{f.Schluessel} verlust {weg}");
            if (f.Person is not (null or "du" or "dich" or "er")) fehler.Add($"{f.Schluessel} Person {f.Person}");
            if (f.JahrAb > int.MinValue && f.JahrAb is < 1964 or > 2020 || f.JahrBis < int.MaxValue && f.JahrBis is < 1963 or > 2019) fehler.Add(f.Schluessel + " Jahr");
            if (f.HoeheAb > int.MinValue && f.HoeheAb is < 1000 or > 8800) fehler.Add(f.Schluessel + " Höhe");
        }
        Leer(fehler, "Unbekannte Bedingungen");
    }

    [Pruefung]
    public static void Kein_Satz_kommt_doppelt_vor()
    {
        var da = new Dictionary<string, string>(); var fehler = new List<string>();
        foreach (var (_, f, text) in Alle())
        {
            string kern = Regex.Replace(Luecke.Replace(text, ""), @"[^a-z]", "", RegexOptions.IgnoreCase).ToLowerInvariant();
            if (!da.TryAdd(kern, f.Schluessel)) fehler.Add($"{f.Schluessel} wie {da[kern]}");
        }
        Leer(fehler, "Doppelte Sätze");
        Ist.Wahr(da.Count > 1000, "mindestens 1.000 Sätze (Konzept, Ereignisse): " + da.Count);
    }

    /// <summary>Kurze ganze Sätze, keine Gedankenstriche, keine Zahlen, und nichts, was verrät, ob es eine Frau oder ein Mann ist.</summary>
    [Pruefung]
    public static void Die_Saetze_haben_die_richtige_Form()
    {
        var fehler = new List<string>();
        foreach (var (_, f, text) in Alle())
        {
            if (Regex.IsMatch(text, @"[0-9–—;:\[\]]")) fehler.Add(f.Schluessel + " Zahl oder Zeichen");
            if (!Regex.IsMatch(text, @"[.!?]""?$") || text != text.Trim() || text.Contains("  ")) fehler.Add(f.Schluessel + " Ende oder Leerzeichen");
            if (text.Length > 190) fehler.Add(f.Schluessel + " zu lang");
            if (Regex.IsMatch(text, @"\b(he|she|him|his|her|hers|himself|herself)\b", RegexOptions.IgnoreCase)) fehler.Add(f.Schluessel + " er oder sie");
        }
        Leer(fehler, "Form der Sätze");
    }

    // ---- Technik -------------------------------------------------------------------------------------------------------

    [Pruefung]
    public static void Das_deutsche_Spiel_zeigt_den_englischen_Satz_bis_es_einen_deutschen_gibt()
    {
        string ordner = Path.Combine(Path.GetTempPath(), "mm_berg_" + Guid.NewGuid().ToString("N")[..8]);
        Directory.CreateDirectory(ordner);
        try
        {
            File.WriteAllText(Path.Combine(ordner, "en.json"), "{\"a.eins\":\"One\"}");
            File.WriteAllText(Path.Combine(ordner, "de.json"), "{\"a.eins\":\"Eins\"}");
            File.WriteAllText(Path.Combine(ordner, "abenteuer.en.json"), "{}");
            File.WriteAllText(Path.Combine(ordner, "berg.en.json"), "{\"berg.a\":{\"1\":{\"zeit\":[\"nacht\"],\"text\":\"Night at {ort}\"},\"2\":\"At {ort}\",\"3\":{\"gibtsnicht\":1,\"text\":\"x\"},\"4\":5}}");
            var b = new LadeBericht(); var t = Texte.Lade(ordner, b); t.WaehleSprache("de");
            Ist.Wahr(b.Ok && b.Meldungen.Count(m => m.Schluessel == "texte.kein_text") == 2, "eine unbekannte Bedingung und ein Eintrag ohne Text werden gemeldet: " + b);
            Ist.Gleich("Eins", t.Hole("a.eins"), "die anderen Texte bleiben, wie sie sind");
            Ist.Gleich("At X", t.Hole("berg.a_2", ("ort", "X")), "ohne deutsche Datei der englische Satz");
            Ist.Gleich("At X", t.Hole("berg.a", ("ort", "X")), "nur die Kennung gibt eine Fassung, die immer stimmt");
            Ist.Gleich(2, t.Berg.Passende("berg.a", new Berglage(Zeit: "nacht")).Count, "nachts passen beide");
            Ist.Gleich(1, t.Berg.Passende("berg.a", new Berglage(Zeit: "morgen")).Count, "morgens nur eine");
            Ist.Gleich("[berg.b]", t.Hole("berg.b"), "was es nicht gibt, fällt auf");
            Ist.Wahr(!t.Schluessel.Any(k => k.StartsWith("berg.")), "die Sätze gehen nicht mit jeder Seite an die Oberfläche");

            File.WriteAllText(Path.Combine(ordner, "berg.de.json"), "{\"berg.a\":{\"1\":\"Nachts, {ort}\",\"2\":\"{wo}\",\"9\":\"y\"}}");
            b = new LadeBericht(); t = Texte.Lade(ordner, b); t.WaehleSprache("de");
            Ist.Gleich("Nachts, X", t.Hole("berg.a_1", ("ort", "X")), "der deutsche Satz");
            Ist.Gleich("At X", t.Hole("berg.a_2", ("ort", "X")), "mit falscher Lücke gilt der englische");
            Ist.Folge(new[] { "texte.kein_text", "texte.kein_text", "texte.luecken", "texte.unbekannter_schluessel" }, b.Meldungen.Where(m => m.Schwere == Schwere.Hinweis).Select(m => m.Schluessel).OrderBy(x => x).ToList(), "Hinweise");

            File.Delete(Path.Combine(ordner, "berg.en.json"));
            b = new LadeBericht(); Texte.Lade(ordner, b);
            Ist.Wahr(!b.Ok && b.Meldungen.Any(m => m.Datei == "texte/berg.en.json" && m.Schluessel == "laden.fehlt"), "fehlt die englische Datei, ist das ein Fehler: " + b);
        }
        finally { Ort.Aufraeumen(ordner); }
    }

    [Pruefung]
    public static void Eine_passende_Fassung_ist_sofort_gefunden_und_liest_keine_Datei()
    {
        _ = Berg.Kennungen.Count;
        var kennungen = Berg.Kennungen.ToArray();
        long vorher = Dateizugriff.Gelesen + Dateizugriff.Geschrieben;
        var uhr = System.Diagnostics.Stopwatch.StartNew();
        int n = 0;
        for (int i = 0; i < 100_000; i++)
            n += Berg.Passende(kennungen[i % kennungen.Length], new Berglage(i % 2 == 0 ? "du" : "er", "Riss", new[] { "klar" }, "morgen", new[] { "stubborn" }, i % 3 == 0, 1975, 2000, "auf")).Count;
        Ist.Wahr(n > 0, "gefunden");
        Ist.Wahr(uhr.Elapsed.TotalSeconds < 2, $"100.000 Ereignisse in {uhr.Elapsed.TotalSeconds:0.00} s");
        Ist.Gleich(vorher, Dateizugriff.Gelesen + Dateizugriff.Geschrieben, "dabei wird keine Datei gelesen oder geschrieben");
    }

    // ---- Was das Spiel kennt -------------------------------------------------------------------------------------------

    private static IEnumerable<string> Karten() => Directory.GetDirectories(Path.Combine(Wurzel, "massive")).Where(d => File.Exists(Path.Combine(d, "felder.json")));

    private static List<string> Bausteine()
    {
        var alle = Karten().Select(d =>
        {
            foreach (string n in new[] { "felder.json", "massiv.json" })
            {
                var e = Json(Path.GetRelativePath(Wurzel, Path.Combine(d, n)));
                if (e.ValueKind == JsonValueKind.Object && e.TryGetProperty("verzeichnis", out var v) && v.TryGetProperty("baustein", out var b)) return b.EnumerateArray().Select(x => x.GetString()!).ToList();
            }
            throw new PruefungFehlt("kein Verzeichnis der Bausteine in " + d);
        }).ToList();
        var liste = alle.SelectMany(x => x).Distinct().ToList();
        Ist.Gleich(20, liste.Count, "20 Geländebausteine");
        return liste;
    }

    private static IEnumerable<string> Teile() => K.Value.Texte.Schluessel.Where(k => k.StartsWith("welt.teil_")).Select(k => k["welt.teil_".Length..]);

    /// <summary>Namen der Orte aus den gebauten Karten. Die Karte vom Everest fehlt noch, dort zählen die Namen aus der Recherche, nach der sie gebaut wird.</summary>
    private static HashSet<string> Stellen()
    {
        var s = new HashSet<string>();
        foreach (string d in Karten()) foreach (var o in Json(Path.GetRelativePath(Wurzel, Path.Combine(d, "orte.json"))).EnumerateArray()) s.Add(o.GetProperty("name").GetString()!);
        foreach (string f in Directory.GetFiles(Path.Combine(Wurzel, "recherche", "massiv_01"), "*MOUNT_EVEREST.json"))
            foreach (var o in Json(Path.GetRelativePath(Wurzel, f)).GetProperty("orte").EnumerateArray()) s.Add(o.GetProperty("name").GetString()!);
        return s;
    }
}
