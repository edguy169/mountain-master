using System.Diagnostics;
using System.Text.Json;
using System.Text.RegularExpressions;
using MountainMaster.Kern;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Szenen;
using MountainMaster.Kern.Welt;
using Bergereignis = MountainMaster.Kern.Entscheiden.Bergereignis;

namespace MountainMaster.Tests.Szenen;

/// <summary>S5.1: Aus einer Tour wird eine Folge von Szenen, die man lesen kann.</summary>
public static class SzenenTests
{
    private static readonly Regex Platzhalter = new(@"\{\w+\}|\[[a-z_]+\.[a-z0-9_]+\]", RegexOptions.Compiled);
    private static void Sauber(string text, string wo) { var m = Platzhalter.Match(text); Ist.Wahr(!m.Success, $"kein Platzhalter {wo}: {m.Value} in {text[Math.Max(0, m.Index - 60)..Math.Min(text.Length, m.Index + 60)]}"); Ist.Wahr(!text.Contains("  ?") && !text.Contains(" ? "), "kein unbekannter Name"); }

    [Pruefung("test")]
    public static void Ganze_Touren_laufen_als_Text_durch()
    {
        int szenen = 0, fragen = 0, touren = 0; double laengste = 0; var kam = new SortedDictionary<string, int>(); var ausgaenge = new SortedDictionary<string, int>();
        foreach (var t in Szenentouren.Alle)
        {
            if (Ort.Karte(t.Gegend) is null) { Console.WriteLine($"       {t.Name}: die Karte liegt hier nicht, ausgelassen"); continue; } int n0 = szenen, f0 = fragen, t0 = touren;
            for (int i = 0; i < (int.TryParse(Environment.GetEnvironmentVariable("MM_SZENEN"), out int mehr) ? mehr : 12); i++)
            {
                using var k = Szenentouren.Kern(t, 100 + i, (Spielweise)(i % 4 == 2 ? 1 : i % 4 == 3 ? 2 : 0), 1 + (i + 1) % 4, t.Stufe - i % 3); if (i % 5 == 4) k.Texte.WaehleSprache("de"); var f = k.Szenen!; var uhr = new Stopwatch(); var letzte = new List<string>();
                long gelesen = Dateizugriff.Gelesen, geschrieben = Dateizugriff.Geschrieben; Szene? s; int zaehler = 0;
                while (true)
                {
                    uhr.Restart(); s = f.Weiter(); laengste = Math.Max(laengste, uhr.Elapsed.TotalSeconds); if (s is null) break; Ist.Wahr(++zaehler < 800, t.Name + " hört nicht auf"); Ist.Wahr(ReferenceEquals(s, f.Offen), "sie ist offen"); if (s.Wahlen.Any(w => w.Geht)) f.Waehle(i % 3 == 2 ? Letzter(s) : Szenentouren.Rat(s));
                    if (f.Spielweise == Spielweise.BeiGefahr) Ist.Wahr(s.Wahlen.Count > 0 || f.ZuEnde, "gehalten wird nur mit einer Frage"); Ist.Wahr(f.Spielweise != Spielweise.Ueberspringen, "beim Überspringen kommt nichts");
                }
                Ist.Gleich(gelesen, Dateizugriff.Gelesen, "unterwegs wird nichts gelesen"); Ist.Gleich(geschrieben, Dateizugriff.Geschrieben, "und nichts geschrieben"); Ist.Wahr(k.Bergtour!.Fertig, "die Tour ist zu Ende gerechnet");
                foreach (var x in f.Tagebuch)
                {
                    var saetze = x.Saetze.ToArray(); Ist.Wahr(saetze.Length is >= 1 and <= 4, $"höchstens vier Sätze, nicht {saetze.Length}"); Sauber(f.Kopf(x), t.Name);
                    foreach (var y in saetze) { string text = f.Text(y); Sauber(text, t.Name + " " + y.Schluessel); Ist.Wahr(char.IsUpper(text.First(char.IsLetterOrDigit)) || char.IsDigit(text[0]), "großer Anfang: " + text); Ist.Wahr(!letzte.TakeLast(12).Contains(y.Schluessel), $"kein Satz kurz hintereinander zweimal: {y.Schluessel} in {t.Name} {i}"); letzte.Add(y.Schluessel); if (y.Kennung.Length > 0) kam[y.Kennung.Replace("berg.", "")] = kam.GetValueOrDefault(y.Kennung.Replace("berg.", "")) + 1; }
                    foreach (var w in x.Wahlen) { Sauber(f.Text(w), t.Name); if (w.Meinung is { } m) Sauber(k.Texte.Hole(m), t.Name); if (w.Grund is { } g) Sauber(k.Texte.Hole(g), t.Name); }
                    Ist.Gleich(x.Wahlen.Count(w => w.Geht), x.Wahlen.Where(w => w.Geht).Select(f.Text).Distinct().Count(), "jeder Knopf sagt etwas anderes: " + string.Join(" | ", x.Wahlen.Select(f.Text))); if (x.Wahlen.Count > 0) { fragen++; Ist.Wahr(x.Wahlen.Count(w => w.Rat) == 1, "ein Rat"); } szenen++;
                }
                var bericht = f.Bericht(); foreach (var z in bericht) { Sauber(k.Texte.Hole(z.Name), t.Name); Sauber(k.Texte.Hole(z.Wert), t.Name); Ist.Wahr(k.Texte.Hole(z.Wert).Length > 0, "jede Zeile sagt etwas"); } Ist.Wahr(new[] { "ausgang", "dauer", "gipfel", "verletzt", "linie" }.All(a => bericht.Any(z => z.Art == a || a == "gipfel" && z.Art == "hoechster")), "Ausgang, Dauer, Linie, Gipfel und Verletzungen stehen drin");
                for (int z = 0; z < f.Tagebuch.Count; z++) { var zeile = f.Zeile(z); Sauber(zeile.Satz + zeile.Ort + zeile.Uhr + zeile.Wahl + zeile.Ergebnis, t.Name); } touren++; string aus = k.Texte.HoleIn(true, bericht[0].Wert.Schluessel); ausgaenge[aus] = ausgaenge.GetValueOrDefault(aus) + 1; Ist.Gleich(0, k.Texte.Fehlende.Count, "kein Text fehlt: " + string.Join(", ", k.Texte.Fehlende));
            }
            Console.WriteLine($"       {t.Name}: je Tour {(szenen - n0) / (double)(touren - t0):0} Szenen, davon {(fragen - f0) / (double)(touren - t0):0} mit Frage");
        }
        Console.WriteLine($"       längste Wartezeit {laengste:0.00} s"); Console.WriteLine("       " + string.Join(", ", ausgaenge.Select(x => $"{x.Key}: {x.Value}"))); Console.WriteLine($"       {kam.Count} Arten: " + string.Join(", ", kam.Select(x => $"{x.Key} {x.Value}")));
    }
    /// <summary>Einer, der immer den letzten Knopf drückt, der geht.</summary>
    private static int Letzter(Szene s) { for (int i = s.Wahlen.Count - 1; i >= 0; i--) if (s.Wahlen[i].Geht && s.Wahlen[i].Art != Was.Umkehren) return i; return Szenentouren.Rat(s); }

    [Pruefung("test")]
    public static void Das_Erzaehlen_aendert_nichts_an_der_Tour()
    {
        for (int i = 0; i < 5; i++)
        {
            using var a = Szenentouren.Kern(Szenentouren.Alle[1 + i % 2], 20 + i, Spielweise.Ueberspringen, 1 + i % 3, szenen: false); using var b = Szenentouren.Kern(Szenentouren.Alle[1 + i % 2], 20 + i, Spielweise.Ueberspringen, 1 + i % 3);
            a.Bergtour!.Laufe(); Ist.Wahr(b.Szenen!.Weiter() is null, "übersprungen kommt nur das Ergebnis"); Ist.Gleich(a.Bergtour.Verlauf.Speichern().ToJsonString(), b.Bergtour!.Verlauf.Speichern().ToJsonString(), "derselbe Verlauf"); Ist.Gleich(a.Wuerfel.Random(), b.Wuerfel.Random(), "der Würfel des Spiels ist nicht berührt");
        }
    }

    [Pruefung("test")]
    public static void Gespeichert_und_geladen_erzaehlt_es_genauso_weiter()
    {
        for (int i = 0; i < 6; i++)
        {
            var t = Szenentouren.Alle[i % 3]; var weise = i == 4 ? Spielweise.BeiGefahr : Spielweise.Selbst; using var a = Szenentouren.Kern(t, 60 + i, weise); int bis = 1 + 2 * i, n = 0; Szene? s = null; while (n++ < bis && a.Szenen!.Weiter() is { } x) { s = x; if (n < bis && x.Wahlen.Any(w => w.Geht)) a.Szenen.Waehle(Szenentouren.Rat(x)); }
            string text = JsonSerializer.Serialize(a.Speicherstand()); using var b = KletterHilfe.Neu(1); Ist.Wahr(b.Betrete(t.Gegend).Ok, "Gegend"); b.Uebernehme(JsonSerializer.Deserialize<Spielstand>(text)!); Ist.Gleich(text, JsonSerializer.Serialize(b.Speicherstand()), "geladen und wieder gespeichert ist dasselbe");
            Ist.Gleich(a.Szenen!.Offen?.Nr, b.Szenen!.Offen?.Nr, "dieselbe Szene ist offen"); if (a.Szenen.Offen is { } offen) { Ist.Gleich(a.Szenen.Kopf(offen) + string.Join(" ", offen.Saetze.Select(a.Szenen.Text)), b.Szenen.Kopf(b.Szenen.Offen!) + string.Join(" ", b.Szenen.Offen!.Saetze.Select(b.Szenen.Text)), "mit demselben Text"); if (offen.Wahlen.Any(w => w.Geht) && offen.Gewaehlt is null) { a.Szenen.Waehle(Szenentouren.Rat(offen)); b.Szenen.Waehle(Szenentouren.Rat(b.Szenen.Offen!)); } }
            Ist.Gleich(Szenentouren.Lauf(a), Szenentouren.Lauf(b), $"{t.Name} geht nach {bis} Szenen genauso weiter");
        }
        // Ein Spielstand von früher hat noch keine Szenen
        using var alt = Szenentouren.Kern(Szenentouren.Alle[2], 3, Spielweise.Selbst); alt.Szenen!.Weiter(); var st = alt.Speicherstand(); st.Stand.Remove("szenen"); st.Stand.Remove(Spielkern.TeileListe); using var neu = KletterHilfe.Neu(1); neu.Betrete(Ort.Eiger); neu.Uebernehme(JsonSerializer.Deserialize<Spielstand>(JsonSerializer.Serialize(st))!); Ist.Wahr(neu.Bergtour is not null && neu.Szenen is null, "die Tour ist da, erzählt wird von vorn"); neu.BeginneSzenen(); Szenentouren.Lauf(neu);
    }

    [Pruefung("test")]
    public static void Staendiges_Speichern_aendert_den_Text_nicht()
    {
        using var a = Szenentouren.Kern(Szenentouren.Alle[1], 31, Spielweise.Selbst); using var b = Szenentouren.Kern(Szenentouren.Alle[1], 31, Spielweise.Selbst); int gespeichert = 0; b.Bergtour!.Speichert = () => { b.Speicherstand(); gespeichert++; };
        Ist.Gleich(Szenentouren.Lauf(a), Szenentouren.Lauf(b, sieh: _ => b.Speicherstand()), "derselbe Text"); Ist.Wahr(gespeichert > 1, "zwischendurch wurde gespeichert");
    }

    /// <summary>FIX-5c, C2, C3 und C5: Über der Auswahl steht nur, was eben gesagt wurde, der Kopf nennt den Ort, von dem der Satz redet, und die Sätze passen zur Tageszeit.</summary>
    [Pruefung("test")]
    public static void Rede_Ort_und_Tageszeit_passen_zur_Szene()
    {
        int rede = 0, orte = 0, dunkel = 0; var falsch = new List<string>();
        foreach (var t in Szenentouren.Alle.Where(t => Ort.Karte(t.Gegend) is not null)) for (int i = 0; i < 6; i++)
        {
            using var k = Szenentouren.Kern(t, 900 + i, Spielweise.Selbst, 2 + i % 2); var f = k.Szenen!;
            Szenentouren.Lauf(k, sieh: s =>
            {
                var um = s.Tag.ToDateTime(TimeOnly.MinValue).AddHours(s.Uhr); string text(Satz x) => $"{t.Name} {900 + i}: {f.Text(x)}";
                foreach (var x in s.Gesagt.Where(x => x.Gesprochen)) { rede++; if ((um - x.Zeit).TotalMinutes > 31) falsch.Add($"{(um - x.Zeit).TotalHours:0.0} h alt, " + text(x)); }
                foreach (var x in s.Saetze.Where(x => x.Kennung == "berg.platz_erreicht" && x.Ort is >= 0)) { orte++; if (x.Ort != s.Ort && !k.Gelaende!.OrteAmFeld(s.Feld).Contains(x.Ort!.Value)) falsch.Add($"im Kopf steht {f.Erzaehler.Ortsname(s.Ort)}, " + text(x)); }
                foreach (var x in s.Saetze.Where(x => x.Kennung == "berg.wird_dunkel" && f.Erzaehler.Zeitwort(x.Tag, x.Um) == "nachmittag")) { dunkel++; if (x.Schluessel is "berg.wird_dunkel_2" or "berg.wird_dunkel_3" or "berg.wird_dunkel_6" or "berg.wird_dunkel_9") falsch.Add($"um {x.Um:0} Uhr, " + text(x)); }
            });
        }
        Console.WriteLine($"       {rede} wörtliche Sätze, {orte} erreichte Orte, {dunkel} mal bald dunkel am Nachmittag"); Ist.Wahr(falsch.Count == 0, $"{falsch.Count} falsche: " + string.Join(" / ", falsch.Take(6))); Ist.Wahr(rede > 20 && orte > 5, "genug, um es zu prüfen");
    }

    /// <summary>FIX-8, Nachtrag: Wer unten wartet oder schaut, bricht danach zur richtigen Zeit auf und nicht, sobald es hell wird. Im Bericht zählt die Dauer erst ab dem Losgehen, das Warten und das Erkunden stehen für sich.</summary>
    [Pruefung]
    public static void Warten_unten_zaehlt_nicht_zur_Tour_und_danach_stimmt_die_Uhr()
    {
        using var k = Szenentouren.Kern(Szenentouren.Alle[2], 5, Spielweise.Ueberspringen); var t = k.Bergtour!; var g = t.Gruppen[0]; double los = g.Beginn.TimeOfDay.TotalHours; var beginn = g.Jetzt; Ist.Wahr(Math.Abs(los - t.V.Hell(beginn).Von.TimeOfDay.TotalHours) > .05, "hell wird es zu einer anderen Zeit");
        t.WarteUnten(g, 8); void Um(int tage, string was) => Ist.Wahr((g.Jetzt - beginn.AddDays(tage)).TotalSeconds is >= 0 and < 1, $"{was}: {g.Jetzt}"); Um(8, "acht Tage später um dieselbe Zeit"); t.WarteUnten(g, 1); Ist.Gleich(t.Verlauf.Unten(DateOnly.FromDateTime(g.Jetzt)), (9, 0), "neun Tage gewartet"); int geschaut = 0;
        for (int i = 0; i < 3; i++) if (t.Spaehe(g).Tage > 0) geschaut++; Ist.Gleich(3, geschaut, "drei Tage mit dem Fernglas"); Um(12, "auch danach stimmt die Uhr"); Ist.Gleich(t.Verlauf.Unten(DateOnly.FromDateTime(g.Jetzt)), (9, 3), "gewartet und geschaut getrennt");
        while (t.Schritt()) { }
        var v = t.Verlauf; Ist.Wahr(v.Los is not null, "sie sind losgegangen"); var (tag, uhr) = v.Los!.Value; Ist.Gleich((9, 3), (v.Unten(tag).Gewartet - (tag.DayNumber - DateOnly.FromDateTime(beginn).DayNumber - 12), v.Unten(tag).Erkundet), "gezählt wird bis zum Losgehen");
        var bericht = k.Szenen!.Bericht(); string Zeile(string art) => k.Texte.Hole(bericht.Single(z => z.Art == art).Wert); int stunden = (int)Math.Round(v.Seit(DateOnly.FromDateTime(g.Jetzt), g.Jetzt.TimeOfDay.TotalHours) - v.Seit(tag, uhr)); Console.WriteLine($"       Dauer {Zeile("dauer")}, unten {Zeile("unten")}, los um {uhr:0.0} Uhr, {stunden} Stunden");
        Ist.Wahr(stunden is > 0 and < 72 && Zeile("dauer").Contains(stunden % 24 == 0 ? $"{stunden / 24}" : $"{stunden % 24}", StringComparison.Ordinal) && !Zeile("dauer").Contains("12", StringComparison.Ordinal), "die Dauer zählt nur die Tour: " + Zeile("dauer")); Ist.Wahr(Zeile("unten").Contains("3 days", StringComparison.Ordinal), "das Erkunden steht daneben: " + Zeile("unten"));
        var neu = MountainMaster.Kern.Leiten.Tourverlauf.Laden(v.Speichern()); Ist.Gleich(v.Unten(tag), neu.Unten(tag), "auch nach dem Laden");
        // Für einen Weg von ein paar Minuten bricht niemand in der Nacht auf (P176)
        foreach (var l in g.Leute) Ist.Wahr(k.Leiterregeln.Aufbruch(l.Jetzt(DateTime.MinValue), .2) is 7 or 7.5, "eine kurze Tour beginnt um 7 Uhr, bei Undisziplinierten eine halbe Stunde später");
    }

    /// <summary>FIX-8: Am El Capitan wollen Leute auch mittags bei schönem Wetter bleiben, weil sie am Ende sind. Dann reden sie nicht vom Wetter und nicht vom Eingraben.</summary>
    [Pruefung]
    public static void Wer_bei_schoenem_Wetter_bleiben_will_redet_nicht_vom_Wetter()
    {
        int schoen = 0, alle = 0; var falsch = new List<string>();
        for (int s = 1; s <= 24; s++)
        {
            using var k = Szenentouren.Kern(Szenentouren.Alle[0], s, Spielweise.Ueberspringen, 2 + s % 2, 4 + s % 2 * 3); var e = k.Szenen!.Erzaehler;
            k.Bergtour!.Nachgesehen += b =>
            {
                for (int i = 0; i < b.Leute.Count; i++)
                {
                    if (b.Moeglich[i][b.Beschluss.Wuensche[i].Nr].Art != Was.Biwak) continue; var g = b.Gruppe; var (tag, uhr) = (DateOnly.FromDateTime(g.Jetzt), g.Jetzt.TimeOfDay.TotalHours); var lage = e.Berglage(g.Feld, tag, uhr, b.Leute[i].Nummer, allein: false) with { Zahl = 2 }; alle++; var w = lage.Wetter!;
                    Ist.Gleich(!w.Any(x => x is "sturm" or "regen" or "schneefall" or "nebel" or "gewitter"), w.Contains("gut"), "gutes Wetter heißt trocken und ruhig"); var da = k.Texte.Berg.Passende("berg.will_biwakieren", lage); Ist.Wahr(da.Count >= 2, "es bleibt etwas zu sagen"); if (!w.Contains("gut")) continue; schoen++;
                    falsch.AddRange(da.Where(x => x.Schluessel is "berg.will_biwakieren_5" or "berg.will_biwakieren_14" || lage.Zeit is "morgen" or "mittag" && x.Schluessel is "berg.will_biwakieren_1" or "berg.will_biwakieren_3" or "berg.will_biwakieren_4" or "berg.will_biwakieren_8").Select(x => $"{uhr:0} Uhr {x.Schluessel}"));
                }
            };
            while (k.Bergtour.Schritt()) { }
        }
        Console.WriteLine($"       {alle} mal wollte jemand bleiben, {schoen} mal davon bei schönem Wetter"); Ist.Wahr(schoen > 5 && falsch.Count == 0, string.Join(" / ", falsch.Take(6)));
    }

    /// <summary>FIX-5c, C4 (K836): Im englischen Text steht keine deutsche Beschreibung, auf keiner Karte, die da ist.</summary>
    [Pruefung]
    public static void Im_englischen_Text_steht_kein_deutscher_Name()
    {
        using var k = KletterHilfe.Neu(1); var n = k.Bergnamen; var deutsch = new System.Text.RegularExpressions.Regex(@"\b(der|dem|den|am|auf|beim|im|mit|über|unter|und|vom|zum|zur|zwischen|Lager|Basislager|Hochlager|Biwak|Fuß|Nordsattel|Südsattel|Südgipfel|Nordgrat|Südwand)\b"); var falsch = new List<string>(); int orte = 0, ohne = 0;
        foreach (string karte in new[] { Ort.Eiger, Ort.Yosemite, Ort.Everest, Ort.WadiRum, "massiv_95_kangchenjunga", "massiv_10_fitz_roy_cerro_torre", "massiv_05_mont_blanc", "massiv_24_grossglockner_zillertal" })
        {
            if (Ort.Karte(karte) is not { } ordner) continue; IEnumerable<System.Text.Json.JsonElement> Liste(string datei) { var d = System.Text.Json.JsonDocument.Parse(File.ReadAllText(Path.Combine(ordner, datei + ".json"))).RootElement; return (d.ValueKind == System.Text.Json.JsonValueKind.Array ? d : d.GetProperty(datei)).EnumerateArray(); }
            foreach (var o in Liste("orte")) { orte++; string name = o.GetProperty("name").GetString()!; if (n.OrtImSatz(karte, name, true) is not { } en) { ohne++; continue; } if (deutsch.IsMatch(en)) falsch.Add($"{karte}: {name} heißt {en}"); }
        }
        Console.WriteLine($"       {orte} Orte, {ohne} davon ohne eigenen Namen"); Ist.Wahr(falsch.Count == 0, $"{falsch.Count} deutsche: " + string.Join(" / ", falsch.Take(10)));
        Ist.Gleich("the South Col", n.OrtImSatz(Ort.Everest, "Südsattel", true), "Südsattel"); Ist.Gleich("the Khumbu Base Camp", n.OrtImSatz(Ort.Everest, "Basislager im Khumbu", true), "Basislager"); Ist.Gleich("Südsattel", n.OrtImSatz(Ort.Everest, "Südsattel", false), "auf Deutsch bleibt er"); Ist.Gleich("the North Ridge", n.OrtImSatz("massiv_95_kangchenjunga", "Nordgrat unter dem Gipfel", true), "auch auf Karten ohne eigene Liste");
    }

    /// <summary>
    /// FIX-5c, Fund A1: Am Everest stand mit "you" da, was andere getan haben. Jetzt steht dort nur, wobei der Spieler dabei war. Was andere tun, kommt höchstens als Nachricht mit eigenem Satz, und nur, wenn sie ihn erreicht hat.
    /// Wer dabei war, wird hier aus dem gerechnet, was die Expedition selbst meldet, und nicht so, wie es die Szenen tun.
    /// </summary>
    [Pruefung("test")]
    public static void Eine_Expedition_erzaehlt_nur_was_der_Spieler_erlebt()
    {
        using var k = Leiten.EverestKarte.Kern() ?? throw new PruefungFaelltAus($"die Karte {Ort.Everest} liegt nur in mountain-master-maps und ist hier nicht da"); int erlebt = 0, nachrichten = 0, ohneIhn = 0, uebermittelt = 0; var falsch = new List<string>(); var wege = new SortedDictionary<string, int>(StringComparer.Ordinal);
        for (int nr = 0; nr < 4; nr++)
        {
            var (x, _, _) = Leiten.EverestKarte.Beginne(k, nr * 8, 12, 20, 8, spieler: true); int ich = x.Leute.First(l => l.M.Spieler).Nummer; var ichDort = x.Leute.First(l => l.Nummer == ich); x.Funk = nr != 3; var z = k.BeginneLagerszenen(ich); int tage = 0; var war = new List<Kern.Entscheiden.Bergereignis>();
            while (x.Stand == Kern.Leiten.Expeditionsstand.Laeuft && ++tage < 90)
            {
                k.RechneTag(); var heute = x.Ereignisse.ToArray(); war.AddRange(heute); ohneIhn += heute.Count(e => e.Dazu is { Count: > 0 } d && !d.Contains(ich)); if (z.Tag() is not { } s) continue;
                foreach (var y in s.Saetze)
                {
                    string text = z.Erzaehler.Text(y);
                    if (y.Schluessel.StartsWith("szene.nachricht_", StringComparison.Ordinal))
                    {
                        nachrichten++; string weg = y.Schluessel.Split('_') is var t ? t.First(w => w is "funk" or "erzaehlt" or "sicht") : ""; wege[weg] = wege.GetValueOrDefault(weg) + 1; if (System.Text.RegularExpressions.Regex.IsMatch(text, @"\byou", System.Text.RegularExpressions.RegexOptions.IgnoreCase)) falsch.Add("eine Nachricht mit you: " + text);
                        if (weg == "funk" && !x.Funk) falsch.Add("ohne Funkgerät: " + text); if (weg == "erzaehlt" && x.Leute.First(l => l.Nummer == y.Wer) is var er && (!er.M.Lebt || er.Wo != ichDort.Wo)) falsch.Add("er ist gar nicht da: " + text); if (war.Any(e => e.Kennung == y.Kennung && e.Dazu?.Contains(ich) == true && e.Werte.Count > 0 && y.Ort is { } o && e.Werte[0].Equals(o) && e.Tag == s.Tag)) falsch.Add("das hat er selbst erlebt: " + text); uebermittelt++; continue;
                    }
                    erlebt++; var dazu = heute.Where(e => e.Kennung == y.Kennung && e.Feld == y.Feld && (y.Wer is null || e.Beteiligte.Contains(y.Wer.Value))).ToArray(); if (dazu.Length > 0 && dazu.All(e => e.Dazu is { Count: > 0 } d && !d.Contains(ich) && !e.Beteiligte.Contains(ich))) falsch.Add($"{s.Tag:d. M.}: {text}");
                    // Zelte: Er muss in diesem Lager geschlafen haben
                    if (y.Kennung is "berg.zelt_kaputt" or "berg.zelt_beschaedigt" or "berg.zelt_gesichert" && x.Lager[Math.Min(ichDort.Wo, x.Lager.Count - 1)].Feld != y.Feld) falsch.Add($"{s.Tag:d. M.}: {text}");
                }
            }
            k.BeendeExpedition();
        }
        Console.WriteLine($"       {erlebt} Sätze über Erlebtes, {nachrichten} Nachrichten ({string.Join(", ", wege.Select(w => w.Value + " " + w.Key))}), {ohneIhn} Meldungen ohne ihn"); Ist.Wahr(falsch.Count == 0, $"{falsch.Count} falsche: " + string.Join(" / ", falsch.Take(8))); Ist.Wahr(erlebt > 50 && nachrichten > 5 && ohneIhn > 100, "genug, um es zu prüfen");
    }

    [Pruefung("test")]
    public static void Frag_mich_haelt_an_wenn_es_noetig_ist()
    {
        int fragen = 0, verletzt = 0, umkehr = 0; string allein = "";
        for (int i = 0; i < 10; i++)
        {
            using var k = Szenentouren.Kern(Szenentouren.Alle[1 + i % 2], 200 + i, Spielweise.BeiGefahr, 2, 6 - i % 2); var f = k.Szenen!; while (f.Weiter() is { } s)
            {
                if (s.Wahlen.Count == 0) continue; fragen++; if (k.Bergtour!.Frage is not { } q) { Ist.Wahr(k.Bergtour.Notfrage is not null && s.Notfall, "sonst geht es um jemanden in Not"); f.Waehle(Szenentouren.Rat(s)); continue; } bool wohl = q.Rat.Art == Wunschart.Gern;
                if (wohl) { bool grund = q.Lage is Lagenart.Not or Lagenart.Umkehrzeit or Lagenart.Uneinig || q.Lage == Lagenart.Koerper && q.Gruppe.Lebende.Any(l => l.Jetzt(q.Gruppe.Jetzt).Verletzt > 0) || !q.Moeglich[q.Rat.Nr].ZumZiel; Ist.Wahr(grund, $"fühlt er sich wohl, fragt er nur bei Verletzten, Not oder wenn der Plan nicht mehr geht: {q.Lage} {q.Gruppe.Jetzt:HH:mm} {q.Moeglich[q.Rat.Nr].Art}, {string.Join(" ", q.Moeglich.Select(m => m.Art))}"); if (q.Lage == Lagenart.Koerper) verletzt++; else umkehr++; }
                f.Waehle(Szenentouren.Rat(s));
            }
            allein += string.Join(",", f.Alleingaenge.Select(a => a.Was + " " + a.Grund)) + " "; foreach (var a in f.Alleingaenge) Ist.Wahr(k.Texte.Gibt(a.Grund), "zu jedem Alleingang ein Grund");
        }
        Console.WriteLine($"       {fragen} Fragen in 10 Touren, {verletzt} wegen Verletzten, {umkehr} weil der Plan nicht mehr geht"); Ist.Wahr(fragen > 5 && umkehr > 0, "er fragt");
        // Umschalten geht mitten in der Tour
        using var u = Szenentouren.Kern(Szenentouren.Alle[1], 5, Spielweise.Selbst); var g = u.Szenen!; g.Weiter(); g.BisZumEnde(); Ist.Wahr(g.ZuEnde && g.Tagebuch.Count > 1 && g.Tagebuch.Skip(1).All(s => s.Uebersprungen), "der Rest ist übersprungen, aber nachzulesen"); Ist.Wahr(g.Bericht().Count > 5, "und der Bericht ist da");
    }

    [Pruefung("test")]
    public static void Voreingestellt_ist_bei_leichten_Touren_Frag_mich()
    {
        using var stark = Szenentouren.Kern(Szenentouren.Alle[2], 1, Spielweise.Selbst, 2, 8); using var schwach = Szenentouren.Kern(Szenentouren.Alle[1], 1, Spielweise.Selbst, 2, 5); static Spielweise V(Spielkern k) { var g = k.Bergtour!.Gruppen[0]; return k.Voreinstellung(g.Leute[0], g.Auf, g.Ab, g.Beginn); }
        Ist.Gleich(Spielweise.BeiGefahr, V(stark), "ein sehr Guter an der Westflanke"); Ist.Gleich(Spielweise.Selbst, V(schwach), "ein Mittlerer in der Nordwand");
    }

    [Pruefung("test")]
    public static void Jedes_Ereignis_hat_seinen_Platz_und_einen_Satz()
    {
        using var k = Szenentouren.Kern(Szenentouren.Alle[1], 1, Spielweise.Selbst, 3); var r = k.Szenenregeln; var fehlt = Bergereignisse.Alle.Where(a => !r.Kennt(a.Kennung)).Select(a => a.Kennung).ToArray(); if (fehlt.Length > 0) Console.WriteLine("       HINWEIS, neu und noch ohne Platz in daten/szenen.json: " + string.Join(", ", fehlt)); foreach (var n in new[] { "berg.tot", "berg.sturz", "berg.neue_stelle" }) Ist.Wahr(r.Kennt(n), n + " hat einen Platz");
        var g = k.Bergtour!.Gruppen[0]; int ich = g.Leute[0].Nummer, b = g.Leute[1].Nummer, c = g.Leute[2].Nummer; var ohne = new List<string>(); var tag = DateOnly.FromDateTime(g.Beginn);
        foreach (var a in Bergereignisse.Alle)
        {
            var werte = a.Werte.Select(w => w switch { "ort" => (object)0, "uhr" => 14.2, "linie" => "ROUTE_EIGER_NORTH_FACE_HECKMAIR_ROUTE_1938_ROUTE", "teil" => "pickel", "ursache" => Todesursache.Sturz, "verletzung" => Zustandsart.Beinbruch, _ => 2 }).ToArray(); int gut = 0; var arten = a.Leute.Count == 0 ? new[] { Array.Empty<int>() } : a.Leute.Count == 1 ? new[] { new[] { ich }, new[] { b } } : new[] { new[] { ich, b }, new[] { b, ich }, new[] { b, c } };
            foreach (var leute in arten) foreach (string richtung in new[] { "auf", "ab" }) if (k.Szenen!.Erzaehler.Finde(Bergereignis.Neu(a.Kennung, tag, 14, g.Feld, leute, werte), false, richtung, Array.Empty<Satz>(), true, false, "beinbruch", "biwaksack") is { } s) { gut++; Sauber(k.Szenen.Text(s), a.Kennung); }
            if (gut == 0) ohne.Add(a.Kennung);
        }
        Console.WriteLine($"       ohne Satz in dieser Lage: {string.Join(", ", ohne)}"); Ist.Wahr(ohne.All(x => x is "berg.gelaende_neu" or "berg.ans_seil" or "berg.oedem" or "berg.krank" or "berg.biwak_im_seil" or "berg.fremder_in_not" || Bergereignisse.NochOhneText.Contains(x)), "nur, wo der Satz an der Lage hängt");
    }

    [Pruefung("test")]
    public static void Namen_Orte_und_Uhrzeiten_stimmen()
    {
        using var k = Szenentouren.Kern(Szenentouren.Alle[1], 1, Spielweise.Selbst, 3); var e = k.Szenen!.Erzaehler; var g = k.Bergtour!.Gruppen[0]; var l = g.Leute.Select(x => x.Wer).ToArray(); var G = k.Gelaende!; int O(string n) => G.Orte.First(o => o.Name.StartsWith(n)).Nr;
        l[0].Vorname = "Toni"; l[1].Vorname = "Max"; l[2].Vorname = "Max"; Ist.Gleich("Toni", e.Name(l[0].Nummer), "Vorname"); Ist.Gleich("Max " + l[1].Nachname, e.Name(l[1].Nummer), "zwei mit demselben Vornamen heißen ganz"); Ist.Gleich("the White Spider", e.Ortsname(O("Spinne")), "englischer Name"); Ist.Gleich("the Swallow's Nest", e.Ortsname(O("Schwalbennest")), "ohne Klammer");
        Ist.Gleich("6 am", e.Uhr(5.6), "gerundet"); Ist.Gleich("12 am", e.Uhr(23.7), "Mitternacht"); Ist.Gleich("12 pm", e.Uhr(12.2), "Mittag"); { string linie = e.Linienname(G.Route("ROUTE_EIGER_NORTH_FACE_HECKMAIR_ROUTE_1938_ROUTE")!.Id); Ist.Wahr(linie.StartsWith("the 1938 ") && linie.EndsWith(" Route"), "Route: " + linie); } int feld = G.Route("ROUTE_EIGER_NORTH_FACE_HECKMAIR_ROUTE_1938_ROUTE")!.Felder[0]; Ist.Enthaelt(e.Ortsname(-1 - feld), "a spot at ", "ohne Namen mit Höhe");
        var tag = DateOnly.FromDateTime(g.Beginn); var s = new Satz("berg.markante_stelle", "berg.markante_stelle_2", tag, 14, feld, Ort: O("Spinne")); Ist.Wahr(e.Text(s).StartsWith("The White Spider. "), "am Satzanfang groß: " + e.Text(s));
        k.Texte.WaehleSprache("de"); Ist.Gleich("6 Uhr", e.Uhr(5.6), "auf Deutsch"); Ist.Gleich("Spinne", e.Ortsname(O("Spinne")), "der Name aus der Karte"); Ist.Wahr(e.Text(s).StartsWith("Spinne. "), "der deutsche Satz mit dem Namen aus der Karte"); Ist.Wahr(e.Text(new Satz("berg.umkehrzeit", "berg.umkehrzeit_2", tag, 14, feld, Uhr: 14.1)).StartsWith("14 Uhr"), "und die deutsche Uhrzeit");
    }

    [Pruefung("test")]
    public static void Tagebuch_und_Heute()
    {
        using var k = Szenentouren.Kern(Szenentouren.Alle[1], 2, Spielweise.Selbst); var f = k.Szenen!; Ist.Wirft<InvalidOperationException>(() => f.Waehle(0), "noch ist nichts zu wählen"); var s = f.Weiter()!; Ist.Wahr(s.Wahlen.Count > 1, "am Einstieg kommt eine Frage"); Ist.Wirft<InvalidOperationException>(() => f.Weiter(), "erst wählen, dann weiter"); Ist.Wirft<ArgumentOutOfRangeException>(() => f.Waehle(99), "diesen Knopf gibt es nicht");
        int knopf = Szenentouren.Rat(s); f.Waehle(knopf); Ist.Gleich(knopf, s.Gewaehlt, "gemerkt"); var zweite = f.Weiter(); var z = f.Zeile(0); Ist.Gleich(k.Texte.Hole(s.Wahlen[knopf].Was), z.Wahl, "die Wahl steht im Tagebuch"); Ist.Wahr(z.Ergebnis is { Length: > 0 }, "und was daraus wurde"); Ist.Wahr(f.Heute().Count is 1, "heute war erst eine Szene");
        if (zweite is { Gewaehlt: null } && zweite.Wahlen.Any(w => w.Geht)) f.Waehle(Szenentouren.Rat(zweite)); Szenentouren.Lauf(k); Ist.Wahr(f.Heute().Count <= 3, "höchstens drei"); for (int i = 1; i < f.Tagebuch.Count; i++) Ist.Wahr(f.Tagebuch[i].Zeit >= f.Tagebuch[i - 1].Zeit, "die Zeit geht nur vorwärts"); Ist.Wahr(f.Tagebuch.Select((x, i) => (x, i)).All(x => x.x.Nr == x.i), "durchnummeriert"); Ist.Wahr(k.Bergtour!.Verlauf.Stuecke.Count > 0, "die gegangene Linie ist da");
    }

    [Pruefung("test")]
    public static void Gleich_schwere_Stellen_fragen_nur_einmal()
    {
        int gefragt = 0, stellen = 0, roh = 0;
        for (int i = 0; i < 12; i++)
        {
            using var k = Szenentouren.Kern(Szenentouren.Alle[0], 300 + i, Spielweise.Selbst); var f = k.Szenen!; (int Wert, bool Ab, double Gefahr, Was Was)? z = null; var g = k.Bergtour!.Gruppen[0]; stellen += g.Auf.Stellen.Count(s => s.Klettern);
            while (f.Weiter() is { } s)
            {
                if (s.Wahlen.Count == 0) continue; gefragt++; if (k.Bergtour.Frage is not { } q) { f.Waehle(Szenentouren.Rat(s)); z = null; continue; } int nr = Szenentouren.Rat(s), tour = s.Wahlen[nr].Nr;
                if (z is { } v && q.Lage == Lagenart.NeueStelle && v.Ab == q.Gruppe.Abwaerts && q.Gruppe.Naechste.Wert <= v.Wert && q.Gruppe.Seile.All(x => x.Fehlversuche == 0) && !s.Notfall && s.Ort < 0) { int gleich = Enumerable.Range(0, q.Moeglich.Count).FirstOrDefault(j => q.Moeglich[j].Art == v.Was, -1); Ist.Wahr(gleich < 0 || q.Gefahr[gleich] > v.Gefahr + 5, "bei gleich schweren Stellen wird nicht noch einmal gefragt"); }
                z = q.Moeglich[tour].Art is Was.Weiter or Was.Haken or Was.Schnell or Was.Abstieg ? (q.Gruppe.Naechste.Wert, q.Gruppe.Abwaerts, q.Gefahr[tour], q.Moeglich[tour].Art) : null; f.Waehle(nr);
            }
        }
        // Zum Vergleich: So oft würde die Tour ohne die Regeln für Szenen fragen
        for (int i = 0; i < 12; i++) { using var k = Szenentouren.Kern(Szenentouren.Alle[0], 300 + i, Spielweise.Selbst, szenen: false); var t = k.Bergtour!; while (!t.Fertig) if (t.Frage is { } q) { roh++; t.Antworte(q.Rat.Nr); } else if (t.Notfrage is { } not) { roh++; t.AntworteNotfall(not.Rat); } else t.Schritt(); }
        Console.WriteLine($"       The Nose: {stellen / 12} Kletterstellen, {gefragt / 12.0:0.0} Fragen je Tour, ohne die Regeln wären es {roh / 12.0:0.0}"); Ist.Wahr(gefragt < roh * .75, "deutlich weniger Fragen");
    }

    [Pruefung("test")]
    public static void Im_Notfall_wird_gefragt_und_erzaehlt()
    {
        int fragen = 0, touren = 0; var kam = new SortedSet<string>();
        for (int i = 0; i < 14; i++)
        {
            var t = Szenentouren.Alle[1 + i % 2]; using var k = Szenentouren.Kern(t, 400 + i, i % 5 == 4 ? Spielweise.BeiGefahr : Spielweise.Selbst, 2 + i % 2); var f = k.Szenen!; bool probe = false;
            string text = Szenentouren.MitBeinbruch(k, i % 4 == 3 ? 0 : 1, 2 + i % 3, sieh: s =>
            {
                Ist.Wahr(s.Saetze.Count() is >= 1 and <= 4, "höchstens vier Sätze"); foreach (var x in s.Saetze) kam.Add(x.Kennung.Length > 0 ? x.Kennung : x.Schluessel); if (s.Wahlen.All(w => w.Hilfe is null)) return; fragen++; Ist.Wahr(s.Notfall && s.Wahlen.Count(w => w.Rat) == 1, "roter Streifen und ein Rat");
                if (probe) return; probe = true; string stand = JsonSerializer.Serialize(k.Speicherstand()); using var b = KletterHilfe.Neu(1); b.Betrete(t.Gegend); b.Uebernehme(JsonSerializer.Deserialize<Spielstand>(stand)!); var o = b.Szenen!.Offen!; Ist.Gleich(string.Join("|", s.Wahlen.Select(f.Text)), string.Join("|", o.Wahlen.Select(b.Szenen.Text)), "nach dem Laden dieselbe Frage"); b.Szenen.Waehle(Szenentouren.Rat(o)); Szenentouren.Lauf(b);
            });
            Sauber(text, t.Name); touren++; Ist.Wahr(f.ZuEnde, "zu Ende");
        }
        Console.WriteLine($"       {touren} Touren mit Beinbruch, {fragen} Fragen dazu: " + string.Join(", ", kam.Where(x => x.StartsWith("notfall.") || Bergereignisse.Alle.Any(a => a.Kennung == x && a.Gruppe == Ereignisgruppe.Not)))); Ist.Wahr(fragen >= 3, "der Spieler entscheidet, was er tut");
    }

    [Pruefung("test")]
    public static void Mit_anderen_Teams_am_Berg()
    {
        var kam = new SortedDictionary<string, int>(); int fragen = 0;
        for (int i = 0; i < 6; i++)
        {
            using var k = Szenentouren.Kern(Szenentouren.Alle[i % 2 == 0 ? 2 : 0] with { Jahr = 1995 }, 500 + i, i == 3 ? Spielweise.Ueberspringen : Spielweise.Selbst); k.BeginneMitAnderen(DateOnly.FromDateTime(k.Bergtour!.Gruppen[0].Beginn)); string text = Szenentouren.Lauf(k, sieh: s => { if (s.Wahlen.Any(w => w.Ja is not null)) fragen++; foreach (var x in s.Saetze) if (x.Kennung.Length > 0 && x.Kennung.StartsWith("berg.") && Bergereignisse.Hole(x.Kennung).Gruppe == Ereignisgruppe.Andere) kam[x.Kennung[5..]] = kam.GetValueOrDefault(x.Kennung[5..]) + 1; }); Sauber(text, "mit anderen"); Ist.Wahr(k.Szenen!.ZuEnde && k.Bergtour.Fertig, "zu Ende");
        }
        Console.WriteLine($"       {fragen} Fragen anderer Teams, " + string.Join(", ", kam.Select(x => $"{x.Key} {x.Value}")));
    }

    [Pruefung("test")]
    public static void Die_Tage_einer_Expedition_werden_erzaehlt()
    {
        using var k = KletterHilfe.Neu(3); Ist.Wahr(k.Betrete(Ort.Eiger).Ok, "Gegend"); k.BaueWelt(1970, 3); var tag = new DateOnly(1970, 7, 1); const string guggi = "ROUTE_JUNGFRAU_GUGGI_ROUTE"; var route = k.Gelaende!.Route(guggi) ?? k.Gelaende.Routen.First(r => r.Id.Contains("GUGGI") && r.Felder.Length > 1);
        var l = Enumerable.Range(0, 6).Select(i => { var p = k.NeuerKletterer(new Vorlage(Schwerpunkt.EisMixed, Vorlagenstufe.SehrGut), 1970).Fertig(k.Kartei, k.Wuerfel); var m = k.Mitglied(p.Nummer, Ausstattung.Neueste(k.Welt!.Jahr, Teil.Seil, Teil.Steigeisen, Teil.Pickel, Teil.Eisgeraete, Teil.Helm, Teil.Felssicherung, "biwaksack", "schlafsack"), 10); m.Ziel = Zielgewicht.Gross; return new Mitglied(m.Geher, m.Wesen) { Karte = m.Karte, Blick = m.Blick, Ziel = m.Ziel, Spieler = i == 1 }; }).ToArray();
        var ht = new HashSet<int>(); var v = k.PlaneExpedition(l[0].Nummer, l, ht, Kern.Linien.Linie.Aus(route), tag) ?? throw new PruefungFehlt("kein Plan"); var x = k.BeginneExpedition(v, l, ht, l[0].Nummer, tag, 40, 2); var z = k.BeginneLagerszenen(l[1].Nummer); int tage = 0, szenen = 0; var letzte = new List<string>();
        while (x.Stand == Kern.Leiten.Expeditionsstand.Laeuft && ++tage < 60)
        {
            k.RechneTag(); if (z.Tag() is not { } s) continue; szenen++; Ist.Wahr(s.Saetze.Count() is >= 1 and <= 4, "höchstens vier Sätze"); foreach (var y in s.Saetze) { Sauber(z.Erzaehler.Text(y), y.Kennung); Ist.Wahr(!letzte.TakeLast(12).Contains(y.Schluessel), "keiner kurz hintereinander zweimal"); letzte.Add(y.Schluessel); } if (tage <= 8) Console.WriteLine($"       {s.Tag:d. M.} {z.Erzaehler.Ortsname(s.Ort)}. {string.Join(" ", s.Saetze.Select(z.Erzaehler.Text))}");
            if (tage == 5) { string stand = JsonSerializer.Serialize(k.Speicherstand()); using var b = KletterHilfe.Neu(1); b.Betrete(Ort.Eiger); b.Uebernehme(JsonSerializer.Deserialize<Spielstand>(stand)!); Ist.Gleich(z.Tagebuch.Count, b.Lagerszenen!.Tagebuch.Count, "das Tagebuch ist wieder da"); }
        }
        Console.WriteLine($"       {tage} Tage, {szenen} mit etwas zu erzählen"); Ist.Wahr(szenen > 2, "es gibt etwas zu erzählen");
    }

    [Pruefung("test")]
    public static void Frag_mich_haelt_an_wenn_sich_jemand_verletzt()
    {
        int gefragt = 0, ohne = 0;
        for (int i = 0; i < 10; i++)
            foreach (bool verletzt in new[] { false, true })
            {
                using var k = Szenentouren.Kern(Szenentouren.Alle[2], 700 + i, Spielweise.BeiGefahr, 2, 8); var f = k.Szenen!; var g = k.Bergtour!.Gruppen[0]; bool schon = false; if (verletzt) k.Bergtour.Nachgesehen += _ => { if (!schon && g.Stelle > 2) { schon = true; k.Koerperregeln.Verletze(g.Leute[1].Koerper, Zustandsart.Prellung, Stufe.Leicht); } };
                while (f.Weiter() is { } s) { if (s.Wahlen.Count == 0) continue; if (k.Bergtour.Frage is { Lage: Lagenart.Koerper, Rat.Art: Wunschart.Gern }) { if (verletzt) gefragt++; else if (!g.Leute.Any(l => l.Koerper.Leiden.Any(x => x.Art <= Zustandsart.Blitz))) ohne++; }          // manche verletzen sich auf der Tour von selbst
                    f.Waehle(Szenentouren.Rat(s)); }
            }
        Console.WriteLine($"       {gefragt} Fragen, weil sich jemand verletzt hat, {ohne} ohne Verletzung"); Ist.Wahr(gefragt >= 2 && ohne == 0, "nach einer Verletzung wird gefragt, auch wenn sich der Kletterer wohlfühlt");
    }
}
