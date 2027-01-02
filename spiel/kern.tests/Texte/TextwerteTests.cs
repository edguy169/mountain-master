using System.Text.RegularExpressions;
using MountainMaster.Kern;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Seiten;
using MountainMaster.Kern.Szenen;
using MountainMaster.Tests.Karriere.Fix11;
using MountainMaster.Tests.Szenen;

namespace MountainMaster.Tests.Bergsaetze;

/// <summary>TEXTWERTE: Was die Texte am Berg benutzen dürfen, stimmt, ist immer da oder die Fassung kommt nicht. Dieselben Touren enden gleich, das prüft dotnet run -- gleich.</summary>
public static class TextwerteTests
{
    private static readonly Lazy<Spielkern> K = new(() => { var k = new Spielkern(Ort.Wurzel(), 1); k.Starte(); return k; });
    private static readonly Regex Luecke = new(@"\{[^}]*\}", RegexOptions.Compiled);

    /// <summary>Texte nur für eine Prüfung, in einem eigenen Ordner.</summary>
    private static Texte Lade(string berg, string? deutsch = null)
    {
        string o = Path.Combine(Path.GetTempPath(), "mm_werte_" + Guid.NewGuid().ToString("N")[..8]); Directory.CreateDirectory(o);
        try { File.WriteAllText(Path.Combine(o, "en.json"), "{\"a\":\"a\"}"); File.WriteAllText(Path.Combine(o, "de.json"), "{\"a\":\"a\"}"); File.WriteAllText(Path.Combine(o, "abenteuer.en.json"), "{}"); File.WriteAllText(Path.Combine(o, "berg.en.json"), berg); if (deutsch is not null) File.WriteAllText(Path.Combine(o, "berg.de.json"), deutsch); var b = new LadeBericht(); var t = Texte.Lade(o, b); var schlecht = b.Meldungen.Where(m => m.Datei.Contains("berg.") && m.Schluessel != "laden.fehlt").Select(m => m.Schluessel).ToArray(); Ist.Wahr(schlecht.Length == 0, "ohne Meldung geladen: " + string.Join("; ", schlecht)); return t; }
        finally { Directory.Delete(o, true); }
    }
    /// <summary>Gibt dem Spiel für diese Kennungen andere Fassungen.</summary>
    private static void Setze(Spielkern k, string berg)
    {
        var neu = Lade(berg).Berg; foreach (string feld in new[] { "_en", "_de" }) { var von = Innen.Feld<Dictionary<string, string>>(neu, feld); var nach = Innen.Feld<Dictionary<string, string>>(k.Texte.Berg, feld); foreach (var (s, t) in von) nach[s] = t; if (feld == "_de") foreach (string s in Innen.Feld<Dictionary<string, string>>(neu, "_en").Keys) nach.Remove(s); }
        var f = Innen.Feld<Dictionary<string, Bergfassung[]>>(neu, "_fassungen"); var ziel = Innen.Feld<Dictionary<string, Bergfassung[]>>(k.Texte.Berg, "_fassungen"); foreach (var (s, x) in f) ziel[s] = x; var br = Innen.Feld<Dictionary<string, HashSet<string>>>(neu, "_braucht"); var wohin = Innen.Feld<Dictionary<string, HashSet<string>>>(k.Texte.Berg, "_braucht"); foreach (var (s, x) in br) wohin[s] = x;
    }
    private static Bergereignis Neu(string kennung, int tag, double uhr, params int[] leute) => Bergereignis.Neu(kennung, new DateOnly(1970, 7, tag), uhr, 0, leute);

    // ---- Werte und Bedingungen (Punkt 1 und 9) --------------------------------------------------------------------------------------------------------

    [Pruefung]
    public static void Fehlt_ein_Wert_kommt_die_Fassung_nicht()
    {
        var t = Lade("{\"berg.sturz\":{\"1\":\"{wer} falls.\",\"2\":\"{wer} falls {meter}.\",\"3\":{\"wenn\":{\"grund\":[\"haken\",\"fixseil\"]},\"text\":\"a\"},\"4\":{\"wenn\":{\"meter_ab\":10,\"meter_bis\":30},\"text\":\"b\"},\"5\":{\"wenn\":{\"helfer\":false},\"text\":\"c\"},\"6\":{\"wenn\":{\"helfer\":true},\"text\":\"{er_helfer}\"}}}");
        string Nr(params (string, object?)[] w) => string.Join("", t.Berg.Passende("berg.sturz", new Berglage("er") { Angaben = Neu("berg.sturz", 1, 9, 1).Mit(w).Angaben }).Select(f => f.Schluessel[^1]));
        Ist.Gleich("15", Nr(), "ohne Werte"); Ist.Gleich("1245", Nr(("meter", 12.0)), "zwölf Meter"); Ist.Gleich("125", Nr(("meter", 40.0)), "vierzig sind zu viel"); Ist.Gleich("135", Nr(("grund", "haken")), "das Wort stimmt"); Ist.Gleich("15", Nr(("grund", "griff"), ("meter", null)), "ein anderes Wort, null gibt es nicht"); Ist.Gleich("16", Nr(("helfer", 7)), "mit Helfer");
        Ist.Gleich("12", string.Join("", Lade("{\"berg.sturz\":{\"1\":\"{wer} at {wo}\",\"2\":\"{meter} {his}\"}}".Replace(" {his}", ""), "{\"berg.sturz\":{\"1\":\"{Wohin} geht {wer}\",\"2\":\"{meter}\"}}").Berg.Fassungen("berg.sturz").Select(f => f.Schluessel[^1])), "auf Deutsch darf der Ort anders stehen");
    }

    [Pruefung]
    public static void Jeder_Text_benutzt_nur_Werte_die_sein_Ereignis_haben_kann()
    {
        var code = Textwertliste.ImProgramm(); var alle = Bergangaben.Allgemein.ToHashSet(); var falsch = new List<string>(); int mit = 0;
        foreach (string k in K.Value.Texte.Berg.Kennungen) foreach (var f in K.Value.Texte.Berg.Fassungen(k)) foreach (string n in f.Luecken.Concat(f.Wenn.Select(w => w.Name))) { mit++; if (!alle.Contains(n) && !(code.TryGetValue(k, out var c) && c.Contains(n)) && !(Bergereignisse.Hole(k).Werte.Contains(n))) falsch.Add($"{f.Schluessel} {n}"); }
        Console.WriteLine($"       {mit} Werte in den Texten, {code.Count} Ereignisse haben eigene"); Ist.Wahr(falsch.Count == 0, "gibt es dort nicht: " + string.Join(", ", falsch.Take(60))); Ist.Wahr(code.Count > 120, "das Lesen des Quelltexts geht noch");
        foreach (var (k, n) in new[] { ("berg.sturz", "meter"), ("berg.umkehr", "grund"), ("berg.haken_stecken", "jahr"), ("berg.zurueck_ohne", "fehlen"), ("berg.streit", "grund"), ("berg.kalt", "stelle_am_koerper") }) Ist.Wahr(code.GetValueOrDefault(k)?.Contains(n) == true, k + " hat " + n);
    }

    [Pruefung]
    public static void Jeder_Wert_laesst_sich_in_beiden_Sprachen_lesen()
    {
        var k = K.Value; var m = typeof(Erzaehler).GetMethods(System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic).Single(x => x.Name == "Zahlwort"); var fmt = new Formate(k);
        foreach (var (n, (art, was)) in Bergangaben.Namen)
        {
            Ist.Wahr(was.Length > 2 && !was.Contains('–'), n + " ist erklärt"); object? wert = art switch { Angabeart.Zahl or Angabeart.Kilo => 3, Angabeart.Meter or Angabeart.Zentimeter => 120.0, Angabeart.Teil => "pickel", Angabeart.Zustand => "beinbruch", _ => null }; if (wert is null) continue;
            string de = (string)m.Invoke(null, new object[] { k, fmt, n, wert, false })!, en = (string)m.Invoke(null, new object[] { k, fmt, n, wert, true })!; Ist.Wahr(de.Length > 0 && en.Length > 0 && !(de + en).Contains('[') && !(de + en).Contains('{'), $"{n}: {de} / {en}");
        }
        k.Texte.WaehleSprache("de"); try { string Z(string n, object w, bool en) => (string)m.Invoke(null, new object[] { k, fmt, n, w, en })!;
        Ist.Gleich("drei", Z("stunden", 3, false), "kleine Zahlen als Wort"); Ist.Gleich("three", Z("stunden", 3, true), "auch auf Englisch"); Ist.Gleich("14", Z("stunden", 14, false), "große als Ziffern"); Ist.Gleich("links", Z("seite", "links", false), "links"); Ist.Gleich("left", Z("seite", "links", true), "left"); Ist.Gleich("130 m", Z("meter", 127.0, false), "gerundet");
        foreach (string teil in new[] { "atemgeraet", "hammer", "handschuh", "brille", "pickel", "seil" }) Ist.Wahr(!Z("ding", teil, false).Contains('['), teil);
        foreach (var z in Enum.GetValues<Zustandsart>().Where(z => (int)z > 0)) Ist.Wahr(!Z("verletzung", Bergangaben.Zustand(z), false).Contains('['), z.ToString()); } finally { k.Texte.WaehleSprache("en"); }
    }

    // ---- Orte (Punkt 3) -------------------------------------------------------------------------------------------------------------------------------

    [Pruefung]
    public static void Orte_stehen_richtig_im_Satz()
    {
        var w = K.Value.Ortswendungen; string O(string name, string form, bool en = false) { foreach (var (karte, n) in w.Orte) if (n == name) return w.Ort(karte, n, form, en)!; return "fehlt " + name; }
        foreach (var (name, form, soll) in new[] { ("Rottalsattel", "wo", "am Rottalsattel"), ("Rottalsattel", "darunter", "unter dem Rottalsattel"), ("Dolt Tower", "wo", "auf dem Dolt Tower"), ("Dolt Tower", "von_wo", "vom Dolt Tower"), ("Great Roof", "wohin", "zum Great Roof"), ("Great Roof", "darueber", "über dem Great Roof") }) Ist.Gleich(soll, O(name, form), name);
        Ist.Gleich("auf dem Gletscher", w.Gelaende("Flacher Gletscher", "wo", false)!, "Geländeart"); Ist.Gleich("on the glacier", w.Gelaende("Flacher Gletscher", "wo", true)!, "Geländeart auf Englisch");
        var falsch = new List<string>(); foreach (string g in Bausteine()) foreach (bool en in new[] { true, false }) foreach (string f in Ortswendungen.Formen) { string? s = w.Gelaende(g, f, en); if (s is null || s.Length < 4) falsch.Add($"{g} {f}"); else if (!en && Regex.IsMatch(s, @"\b(in|an|von|zu) dem\b|\b(zu|von) die\b|\bin der (Gletscher|Grat|Riss)\b")) falsch.Add(s); }
        Ist.Wahr(falsch.Count == 0, string.Join(" / ", falsch.Take(10)));
    }
    private static string[] Bausteine() => K.Value.Ortswendungen.Gelaendearten.ToArray();

    [Pruefung]
    public static void Er_und_sie()
    {
        Ist.Gleich("ihr", Fuerwort.Hole("ihm", true, false), "ihr"); Ist.Gleich("her", Fuerwort.Hole("ihm_wen", true, true), "her"); Ist.Gleich("seinen", Fuerwort.Hole("seinen_helfer", false, false), "seinen"); Ist.Gleich("wer", Fuerwort.Von("er"), "ohne Zusatz der, um den es geht"); Ist.Gleich("helfer", Fuerwort.Von("er_helfer"), "der Helfer"); Ist.Wahr(!Fuerwort.Ist("erst") && !Fuerwort.Ist("wer"), "andere Wörter nicht");
    }

    // ---- Merken, einmal je Tour (Punkt 4 und 5) --------------------------------------------------------------------------------------------------------

    [Pruefung]
    public static void Ein_Text_kann_auf_etwas_von_vorher_zurueckkommen()
    {
        var t = Lade("{\"berg.muede\":{\"1\":{\"vorher\":\"berg.sturz\",\"text\":\"a\"},\"2\":{\"vorher\":{\"war\":\"berg.sturz\",\"derselbe\":true},\"text\":\"b\"},\"3\":{\"vorher\":{\"war\":\"berg.sturz\",\"stunden_ab\":5,\"stunden_bis\":30},\"text\":\"c\"},\"4\":{\"vorher\":{\"war\":\"berg.sturz\",\"nicht\":true},\"text\":\"d\"},\"5\":{\"vorher\":\"lied\",\"text\":\"e\"},\"6\":{\"merkt\":\"lied\",\"einmal\":\"lied\",\"text\":\"f\"},\"7\":{\"vorher\":\"berg.verletzt_leicht:knie\",\"text\":\"g\"}}}");
        var g = new Tourgedaechtnis(); string Nr(Tourgedaechtnis x, int wer, int tag, double uhr) => string.Join("", t.Berg.Passende("berg.muede", new Berglage("er") { Gedaechtnis = x, Um = wer, Wann = new DateOnly(1970, 7, tag).DayNumber * 24 + uhr }).Select(f => f.Schluessel[^1]));
        void Merke(Bergereignis e) => Innen.Rufe(g, "Merke", e);
        Ist.Gleich("46", Nr(g, 5, 1, 9), "noch war nichts"); Merke(Neu("berg.sturz", 1, 10, 5)); Ist.Gleich("6", Nr(g, 5, 1, 10), "was gerade geschieht, ist noch nicht vorher, aber es ist geschehen"); Ist.Gleich("126", Nr(g, 5, 1, 12), "derselbe, vor zwei Stunden"); Ist.Gleich("16", Nr(g, 6, 1, 12), "ein anderer"); Ist.Gleich("1236", Nr(g, 5, 2, 9), "am nächsten Tag"); Ist.Gleich("126", Nr(g, 5, 4, 9), "lange her");
        Merke(Bergereignis.Neu("berg.verletzt_leicht", new DateOnly(1970, 7, 1), 11, 0, new[] { 5 }, new object[] { Zustandsart.Knie })); Innen.Rufe(g, "Gelesen", t.Berg.Fassung("berg.muede_6")!, (int?)5, new DateOnly(1970, 7, 1).DayNumber * 24.0 + 11); Ist.Gleich("1257", Nr(g, 5, 1, 12), "einmal erzählt kommt es nicht wieder, aber ein anderer Text kann darauf zurückkommen");
        var neu = new Tourgedaechtnis(); Innen.Rufe(neu, "Laden", System.Text.Json.Nodes.JsonNode.Parse(((System.Text.Json.Nodes.JsonObject)Innen.Rufe(g, "Speichern")!).ToJsonString())); foreach (int tag in new[] { 1, 2, 4 }) foreach (int wer in new[] { 5, 6 }) Ist.Gleich(Nr(g, wer, tag, 13), Nr(neu, wer, tag, 13), "gespeichert und geladen");
    }

    // ---- Auf einer ganzen Tour -------------------------------------------------------------------------------------------------------------------------

    /// <summary>Alle neuen Möglichkeiten auf einmal: Werte, Orte, er und sie, vorher, einmal. In keinem Satz bleibt eine Lücke, und nach dem Laden geht es gleich weiter.</summary>
    [Pruefung("test")]
    public static void Neue_Texte_laufen_auf_ganzen_Touren()
    {
        const string neu = "{\"berg.neue_stelle\":{\"1\":{\"person\":\"du\",\"text\":\"PLACE {wo}. {Wohin}, {darueber}. {meter}, {wert}.\"},\"2\":{\"person\":\"er\",\"text\":\"PLACE {wer} {wo}, {er} {ihn} {sein}. {naechster_wo}.\"},\"3\":{\"text\":\"PLAIN {wo}.\"},\"4\":{\"einmal\":true,\"text\":\"ONCE {hoehe}.\"},\"5\":{\"vorher\":\"berg.neue_stelle\",\"text\":\"AGAIN {leute} {unterwegs}.\"},\"6\":\"PLAIN two {ziel_name}.\",\"7\":\"PLAIN three.\"},\"berg.gipfel\":{\"1\":\"TOP {leute} {ort} {uhr} {wo}.\",\"2\":\"TOP two {meter_hinunter}.\"}}";
        int saetze = 0, einmal = 0; var arten = new SortedSet<string>(); var falsch = new List<string>();
        foreach (var t in Szenentouren.Alle.Where(t => t.Name is "nose" or "westflanke" && Ort.Karte(t.Gegend) is not null)) for (int nr = 0; nr < 10; nr++) foreach (string sprache in new[] { "en", "de" })
        {
            using var k = Szenentouren.Kern(t, 30 + nr, Spielweise.Selbst, 2); Setze(k, neu); k.Texte.WaehleSprache(sprache); int hier = 0;
            Szenentouren.Lauf(k, null, s => { foreach (var x in s.Ergebnis.Concat(s.Jetzt).Concat(s.Gesagt)) { string text = k.Szenen!.Text(x); saetze++; if (Luecke.IsMatch(text) || text.Contains("  ")) falsch.Add(text); if (x.Kennung == "berg.neue_stelle") { arten.Add(text.Split(' ')[0]); if (text.StartsWith("ONCE")) hier++; } } });
            if (hier > 1) falsch.Add($"{t.Name} {nr}: {hier} mal statt einmal"); einmal += hier;
        }
        Console.WriteLine($"       {saetze} Sätze, darunter {string.Join(", ", arten)}"); Ist.Wahr(falsch.Count == 0, string.Join(" / ", falsch.Take(8))); Ist.Wahr(einmal > 0 && arten.Contains("PLACE") && arten.Contains("AGAIN"), "die neuen kamen vor");
    }

    /// <summary>Was ein Text wegnimmt, ist danach wirklich weg, und wer es nicht mehr hat, verliert es nicht noch einmal (Punkt 6).</summary>
    [Pruefung("test")]
    public static void Ein_Text_nimmt_wirklich_etwas_weg()
    {
        if (Ort.Karte(Szenentouren.Alle[1].Gegend) is null) throw new PruefungFaelltAus("die Karte liegt hier nicht"); int verloren = 0, gegessen = 0;
        foreach (string was in new[] { "hammer", "essen" }) for (int nr = 0; nr < 3; nr++)
        {
            using var k = Szenentouren.Kern(Szenentouren.Alle[1], 50 + nr, Spielweise.Selbst, 2); Setze(k, $"{{\"berg.neue_stelle\":{{\"1\":{{\"einmal\":true,\"verlust\":\"{was}\",\"text\":\"LOST\"}},\"2\":\"PLAIN\",\"3\":\"PLAIN two\",\"4\":\"PLAIN three\"}}}}"); var g = k.Bergtour!.Gruppen[0]; double? davor = null; int kam = 0; var tour = k.Bergtour;
            double Da() => tour.Gruppen.SelectMany(x => x.Leute).Distinct().Sum(l => was == "essen" ? l.Rationen : l.Geher.Ausstattung.Hat(Kern.Bewegung.Teil.Felssicherung) ? 1 : 0); double vor = Da();
            var f = k.Szenen!; while (f.Weiter() is { } s) { if (davor is null && s.Ergebnis.Concat(s.Jetzt).Concat(s.Gesagt).Any(x => f.Text(x) == "LOST")) { davor = vor; kam++; Ist.Gleich(was == "essen" ? vor - .25 : vor - 1, Da(), was + " ist weg, sobald es dasteht"); } if (s.Wahlen.Any(w => w.Geht)) f.Waehle(Szenentouren.Rat(s)); vor = Da(); if (kam > 0) break; }
            if (was == "essen") gegessen += kam; else verloren += kam;
        }
        Ist.Wahr(verloren > 0 && gegessen > 0, $"Hammer {verloren}, Essen {gegessen}");
    }

    /// <summary>Später zeigt sich, ob die Warnung stimmte (TEXTLISTE Teil C und D). Je Tour höchstens einmal.</summary>
    [Pruefung("test")]
    public static void Spaeter_zeigt_sich_wer_recht_hatte()
    {
        var kam = new SortedDictionary<string, int>(); var falsch = new List<string>(); Lagewerte.Zaehle = e => { if (e.Kennung is "berg.recht_behalten" or "berg.warnung_uebergangen" or "berg.umkehr_war_richtig" or "berg.schmelze_beginnt") lock (kam) kam[e.Kennung] = kam.GetValueOrDefault(e.Kennung) + 1; };
        try
        {
            for (int nr = 0; nr < 24; nr++)
            {
                var t = Szenentouren.Alle[nr % 2]; if (Ort.Karte(t.Gegend) is null) continue; using var k = Szenentouren.Kern(t, 2100 + nr, Spielweise.Selbst, 2 + nr % 2, 3, kippt: true); var f = k.Szenen!; int vorher = kam.GetValueOrDefault("berg.recht_behalten"), n = 0;
                // Er geht immer weiter, bis es nicht mehr anders geht
                while (f.Weiter() is { } s && ++n < 3000) if (s.Wahlen.Any(w => w.Geht)) { int i = s.Wahlen.ToList().FindIndex(w => w.Geht && w.Hilfe is null && w.Art is Was.Weiter or Was.Haken or Was.Schnell); f.Waehle(n < 30 && i >= 0 && s.Wahlen[i].Geht ? i : Szenentouren.Rat(s)); }
                if (kam.GetValueOrDefault("berg.recht_behalten") - vorher > 1) falsch.Add(nr + " mehr als einmal");
            }
        }
        finally { Lagewerte.Zaehle = null; }
        Console.WriteLine("       " + string.Join(", ", kam.Select(x => x.Value + " " + x.Key))); Ist.Wahr(falsch.Count == 0, string.Join(" / ", falsch)); Ist.Wahr(kam.ContainsKey("berg.warnung_uebergangen") && kam.ContainsKey("berg.recht_behalten"), "beides kam vor");
    }

    /// <summary>Im Lager und auf Abenteuern gilt dasselbe wie auf der Tour: Werte, er und sie, vorher, einmal und Verluste (Punkt 7).</summary>
    [Pruefung("test")]
    public static void Lager_und_Abenteuer_koennen_dasselbe()
    {
        if (Leiten.EverestKarte.Kern() is not { } k) throw new PruefungFaelltAus("die Karte liegt hier nicht"); using (k)
        {
            Setze(k, "{\"berg.auftrag\":{\"1\":{\"person\":\"dich\",\"text\":\"JOB {wer}, {er}. {tag}.\"},\"2\":{\"person\":\"dich\",\"wenn\":{\"arbeit\":\"lasten_tragen\"},\"text\":\"LOADS to {zu_lager}, camp {lager}.\"},\"3\":{\"person\":\"dich\",\"verlust\":\"handschuh\",\"text\":\"GLOVE\"},\"4\":{\"person\":\"dich\",\"vorher\":\"berg.auftrag\",\"text\":\"AGAIN\"},\"5\":\"PLAIN\"}}"); var kam = new SortedSet<string>(); var falsch = new List<string>();
            int handschuh = 0; for (int nr = 8; nr < 13 && !(kam.Contains("JOB") && kam.Contains("LOADS") && kam.Contains("AGAIN") && handschuh > 0); nr++)
            {
            var (x, _, _) = Leiten.EverestKarte.Beginne(k, nr, 12, 20, 8, spieler: true); var ich = x.Leute.First(l => l.M.Spieler); var z = k.BeginneLagerszenen(ich.Nummer); for (int tag = 0; x.Stand == Kern.Leiten.Expeditionsstand.Laeuft && tag < 70; tag++) { k.RechneTag(); if (z.Tag() is not { } s) continue; foreach (var y in s.Saetze) { string t = z.Erzaehler.Text(y); if (Luecke.IsMatch(t)) falsch.Add(t); if (y.Kennung == "berg.auftrag") kam.Add(t.Split(' ', ',')[0]); if (t == "GLOVE") { handschuh++; Ist.Wahr(x.Von(y.Wer!.Value).M.Koerper.HandschuhWeg, "der Handschuh ist weg"); } } }
            k.BeendeExpedition();
            }
            Console.WriteLine($"       im Lager {string.Join(", ", kam)}"); Ist.Wahr(falsch.Count == 0, string.Join(" / ", falsch.Take(5))); Ist.Wahr(kam.Contains("JOB") && kam.Contains("LOADS") && kam.Contains("AGAIN") && handschuh is > 0, "alles kam vor: " + string.Join(", ", kam));
        }
        using var a = KletterHilfe.Neu(3); Setze(a, "{\"berg.murrt\":{\"1\":\"{wer} {er}\"},\"berg.erschoepft\":{\"1\":\"DAY {tag} {essen_tage}\",\"2\":{\"einmal\":true,\"text\":\"ONCE {leute}\"},\"3\":{\"vorher\":{\"war\":\"berg.erschoepft\",\"derselbe\":true},\"text\":\"AGAIN\"},\"4\":\"{wo}\"}}"); var art = Kern.Abenteuer.Abenteuererzaehler.Passende(a, "berg.erschoepft", new Berglage("er")); Ist.Gleich(0, art.Count, "ohne Werte keine davon, und Orte vom Berg gibt es dort nie");
        Ist.Gleich(2, Kern.Abenteuer.Abenteuererzaehler.Passende(a, "berg.erschoepft", new Berglage("er") { Angaben = Neu("berg.erschoepft", 1, 9, 1).Mit(("tag", 3), ("essen_tage", 4), ("leute", 2)).Angaben, Gedaechtnis = new Tourgedaechtnis() }).Count, "mit Werten schon");
    }

    /// <summary>Was der Kletterer des Spielers selbst sagt oder will, hat der Spieler gerade gewählt. Davon wird nichts erzählt.</summary>
    private static readonly string[] Selbst = { "murrt", "weigert_sich", "widerspricht", "andere_steigt_vor" };

    /// <summary>In jeder Lage, die auf Probetouren und einer Expedition wirklich vorkommt, passt mindestens eine Fassung (Punkt 9).</summary>
    [Pruefung("test")]
    public static void In_jeder_vorkommenden_Lage_passt_ein_Text()
    {
        var ohne = new SortedDictionary<string, string>(StringComparer.Ordinal); Erzaehler.OhneSatz = (e, l) => { if (!Bergereignisse.NochOhneText.Contains(e.Kennung) && !(l.Person == "du" && Selbst.Contains(e.Kennung[5..]))) lock (ohne) ohne.TryAdd(e.Kennung, $"{l.Person} {l.Gelaende} {string.Join("+", l.Wetter ?? Array.Empty<string>())} {l.Zeit} {l.Zahl}"); };
        try
        {
            foreach (var t in Szenentouren.Alle.Where(t => Ort.Karte(t.Gegend) is not null)) for (int nr = 0; nr < 8; nr++) { using var k = Szenentouren.Kern(t, 200 + nr, nr % 2 == 0 ? Spielweise.Selbst : Spielweise.Ueberspringen, 1 + nr % 4, Math.Max(1, t.Stufe - nr % 5)); Szenentouren.Lauf(k); }
            if (Leiten.EverestKarte.Kern() is { } ek) using (ek) { var (x, _, _) = Leiten.EverestKarte.Beginne(ek, 8, 12, 20, 8, spieler: true); var z = ek.BeginneLagerszenen(x.Leute.First(l => l.M.Spieler).Nummer); for (int tag = 0; x.Stand == Kern.Leiten.Expeditionsstand.Laeuft && tag < 90; tag++) { ek.RechneTag(); z.Tag(); } }
        }
        finally { Erzaehler.OhneSatz = null; }
        Ist.Wahr(ohne.Count == 0, "ohne einen Satz: " + string.Join(" / ", ohne.Take(12).Select(x => x.Key + " (" + x.Value + ")")));
    }

    // ---- Das Verzeichnis (Punkt 8) --------------------------------------------------------------------------------------------------------------------

    [Pruefung]
    public static void Das_Verzeichnis_ist_vollstaendig()
    {
        string s = File.ReadAllText(Path.Combine(Ort.Wurzel(), "spiel", "TEXTWERTE.md")); var fehlt = Bergereignisse.Alle.Select(a => a.Kennung[5..]).Concat(Bergangaben.Namen.Keys).Where(n => !s.Contains($"| `{n}` |", StringComparison.Ordinal)).ToArray();
        Ist.Wahr(fehlt.Length == 0, "fehlt in spiel/TEXTWERTE.md, neu erzeugen mit dotnet run -- textwerte: " + string.Join(", ", fehlt.Take(12)));
    }
}
