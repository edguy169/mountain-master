using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Ruhm;

namespace MountainMaster.Tests.Karriere.Ruhm;

/// <summary>Paket 3: News und Post (WM6.3).</summary>
public static class NewsTests
{
    private static string Satz(Ruhmprobe p, TextRef t) => Ruhmtexte.Satz(p.K.Kern.Texte, t);
    private static void Bis(Ruhmprobe p, int jahr, int monat, int tag) => Weltprobe.Laufe(p.K, new DateOnly(jahr, monat, tag));

    [Pruefung]
    public static void Je_weiter_weg_desto_hoeher_ist_die_Huerde()
    {
        var p = Ruhmprobe.Neu(spieler: true); var k = p.K; int ich = k.Spieler; string land = k.Regeln.LandDeutsch(k.Bestand[ich].Kletterer.Land); var fremde = k.Bestand.Lebende.Where(m => m.Kletterer.Land != k.Bestand[ich].Kletterer.Land && m.Art == Personenart.Kletterer && k.Leute.KannKlettern(m.Nummer) && k.Ruhm.Lebenswerk(m.Nummer) < 800 && !k.Beziehungen.Kennt(ich, m.Nummer)).Select(m => m.Nummer).Take(12).ToArray();
        // Shishapangma zum ersten Mal: Das steht überall. Die Eiger-Nordwand noch einmal: nur, wenn man einen davon kennt
        p.Tour(Ruhmprobe.Shisha, "", fremde[..2], Ruhmprobe.Oben(), Fahrtart.Expedition, 5); p.Tour(Ruhmprobe.Eiger, Ruhmprobe.Heckmair, fremde[2..4], Ruhmprobe.Oben()); p.Mag[(ich, fremde[4])] = 60; p.Tour(Ruhmprobe.Eiger, Ruhmprobe.Heckmair, fremde[4..6], Ruhmprobe.Oben());
        Bis(p, 1963, 2, 2); Ist.Wahr(p.R.Zeitung.All(a => a.Meldungen.All(m => m.Ziel != Ruhmprobe.Shisha)), "aus dem Himalaya dauert es einen Monat länger"); Ist.Gleich(1, p.R.NewsUeber(Ruhmprobe.Eiger).Count, "nur die Tour des Bekannten"); Bis(p, 1963, 3, 2);
        foreach (var a in p.R.Zeitung) foreach (var m in a.Meldungen) Console.WriteLine($"  {a.Monat}/{a.Jahr} {(m.Gross ? "groß" : "klein")} {Satz(p, m.Text)}");
        Ist.Wahr(p.R.NewsUeber(Ruhmprobe.Shisha).Any(m => m.Art == Newsart.Rekord), "die Erstbesteigung steht drin"); Ist.Wahr(p.O.Alle.OfType<ZeitungDa>().Count() == p.R.Zeitung.Count, "jede Ausgabe meldet sich");
        // Dieselben Regeln gelten für ihn selbst
        p.Traum[ich] = new Vorsatz(14, Ruhmprobe.K2); p.Tour(Ruhmprobe.K2, "", p.Leute(2), Ruhmprobe.Oben(flaschen: true), Fahrtart.Expedition, 5); int monat = k.Heute.Month; Bis(p, 1963, monat + 2, 2); Ist.Wahr(p.R.Zeitung[^1].Meldungen[0].Ziel == Ruhmprobe.K2, "das eigene Ziel steht ganz oben"); Ist.Wahr(land.Length > 0, "");
    }

    [Pruefung]
    public static void Neuerungen_kommen_immer_in_die_News()
    {
        var alle = Ruhmregeln.Neuerungen(KletterHilfe.Neu(1).Daten!); Console.WriteLine($"  {alle.Sum(g => g.Count())} Neuerungen mit festem Datum"); Ist.Wahr(alle[1976 * 12].Any(n => n.Art == Newsart.Medizin) && alle[1989 * 12 + 10].Any(n => n.Art == Newsart.Medizin), "Kortison im Januar 1976, das Mittel gegen das Lungenödem im November 1989");
        var p = Ruhmprobe.Neu(spieler: true, leute: 60, geld: true); Bis(p, 1965, 2, 2); var m = p.R.Zeitung.SelectMany(a => a.Meldungen).ToArray(); foreach (var x in m.Where(x => x.Art is Newsart.Land or Newsart.Ausruestung or Newsart.Medizin)) Console.WriteLine("  " + Satz(p, x.Text)); Ist.Wahr(m.Any(x => x.Art == Newsart.Land && x.Text.Werte["land"].EndsWith("nepal", StringComparison.Ordinal)), "Nepal schließt 1965");
        Bis(p, 1970, 2, 2); Ist.Wahr(p.R.Zeitung.SelectMany(a => a.Meldungen).Any(x => x.Art == Newsart.Ausruestung), "neue Ausrüstung im Januar 1970"); foreach (var x in p.R.Zeitung.SelectMany(a => a.Meldungen)) Ist.Wahr(!Satz(p, x.Text).Contains('['), Satz(p, x.Text));
    }

    [Pruefung]
    public static void Wer_am_Berg_ist_liest_die_Zeitung_erst_zuhause()
    {
        var p = Ruhmprobe.Neu(spieler: true); var k = p.K; int ich = k.Spieler; var l = p.Leute(3); p.Traum[ich] = new Vorsatz(14, Ruhmprobe.Eiger); p.Mag[(ich, l[1])] = 80; p.Mag[(l[1], ich)] = 80; p.Tour(Ruhmprobe.Eiger, Ruhmprobe.Heckmair, l[1..], Ruhmprobe.Oben());
        var f = k.Fahrten.Plane(new Fahrtplan("planung", Fahrtart.Tour, Ruhmprobe.Lhotse, "", ich, new[] { ich, l[0] }, k.Heute.AddDays(1), 60)).Fahrt!; Bis(p, 1963, 2, 10); Ist.Gleich(0, p.R.Zeitung.Count, "am Berg gibt es keine Zeitung"); k.Leute.Stirbt(l[1], Todesart.Krankheit); Bis(p, 1963, 2, 20); Ist.Gleich(0, p.R.Post.Count(n => n.Art == Postart.Gestorben), "und auf einer kleinen Tour auch keine Post");
        string s = Weltprobe.Stand(k); p.Lade(); Ist.Gleich(s, Weltprobe.Stand(p.K), "gespeichert"); while (p.K.Fahrten.Finde(f.Nr) is not null) p.K.Weiter(); Ist.Wahr(p.R.Zeitung.Count > 0, "zuhause liegt sie da"); var tot = p.R.Post.Single(n => n.Art == Postart.Gestorben); Console.WriteLine($"  {tot.Tag} {tot.Weg}: {Satz(p, tot.Text)}"); Ist.Wahr(p.O.Alle.OfType<PostDa>().Any(m => m.Nr == tot.Nr), "gemeldet"); p.R.Gelesen(tot.Nr); Ist.Wahr(p.R.Post.Single(n => n.Nr == tot.Nr).Gelesen, "gelesen");
    }

    [Pruefung]
    public static void Freunde_melden_sich_schnell_alte_Bekannte_spaeter_oder_gar_nicht()
    {
        int gleich = 0, spaeter = 0, nie = 0;
        for (int saat = 1; saat <= 6; saat++)
        {
            var p = Ruhmprobe.Neu(spieler: true, saat: saat); int ich = p.K.Spieler; var l = p.Leute(8, null); var heute = p.K.Heute; for (int i = 0; i < 8; i++) p.Mag[(ich, l[i])] = i < 4 ? 75 : 59; foreach (int w in l) p.K.Leute.Stirbt(w, Todesart.Unfall); Bis(p, 1964, 1, 1);
            for (int i = 0; i < 8; i++) { var n = p.R.Post.FirstOrDefault(x => x.Ueber == l[i] && x.Art == Postart.Gestorben); int tage = n is null ? -1 : n.Tag.DayNumber - heute.DayNumber; if (i < 4) { Ist.Wahr(tage is >= 0 and <= 3, $"ein enger Freund, nach {tage} Tagen"); Ist.Gleich(Postweg.Telegramm, n!.Weg, "1963 mit einem Telegramm"); gleich++; } else if (tage < 0) nie++; else { Ist.Wahr(tage >= 14, $"ein Bekannter nach {tage} Tagen"); spaeter++; } }
        }
        Console.WriteLine($"  {gleich} gleich, {spaeter} später, {nie} nie"); Ist.Wahr(spaeter > nie && nie > 0, "manche erfährt man nie");
    }

    [Pruefung]
    public static void Ein_Toter_auf_der_eigenen_Tour_gibt_einmal_eine_Szene()
    {
        var p = Ruhmprobe.Neu(spieler: true); var k = p.K; int ich = k.Spieler; var l = p.Leute(2); p.VorDemEnde = f => k.Leute.Stirbt(l[0], Todesart.AmBerg, f.Ziel, Todesursache.Lawine); p.Tour(Ruhmprobe.Eiger, Ruhmprobe.Heckmair, new[] { ich, l[0], l[1] }, _ => Bergergebnis.Umgekehrt);
        var frage = k.Fragen.Offen.Single(f => f.Art == "ruhm/abschied"); Console.WriteLine("  " + Satz(p, frage.Text) + " " + string.Join(" / ", frage.Antworten.Select(a => Satz(p, a)))); k.Fragen.Beantworte(frage.Nr, 1); p.VorDemEnde = null; p.Tour(Ruhmprobe.Eiger, "", new[] { ich, p.Leute(1)[0] }, Ruhmprobe.Oben()); Ist.Wahr(k.Rueckblick.Zeilen.Any(z => z.Text.Schluessel == "karriere_ruhm.tour_fuer"), "die nächste Tour war für ihn");
        Ist.Wahr(!p.R.Post.Any(n => n.Art == Postart.Gestorben), "wer dabei war, bekommt keinen Brief darüber");
    }

    /// <summary>Anfrage 61: Hochzeit, Kinder, Streit und wen ein Toter zurücklässt.</summary>
    [Pruefung]
    public static void Auch_das_Leben_steht_in_der_Zeitung()
    {
        var p = Ruhmprobe.Neu(spieler: true, saat: 3); var k = p.K; int ich = k.Spieler; var l = p.Leute(6); foreach (int w in l) p.Mag[(ich, w)] = 80; (p.Partner[l[0]], p.Partner[l[1]]) = (l[1], l[0]); p.Kinder[l[0]] = new[] { new DateOnly(1960, 3, 1), new DateOnly(1962, 3, 1), new DateOnly(1940, 1, 1) };
        k.Verteiler.Melde(new Geheiratet(l[0], l[1])); k.Verteiler.Melde(new Geheiratet(l[1], l[0])); k.Verteiler.Melde(new KindGeboren(l[0], 3)); k.Verteiler.Melde(new KindGeboren(l[1], 3, true)); k.Verteiler.Melde(new TrickAufgeflogen(l[2], ich, Trick.OpferBeschuldigen, 0)); p.Kinder[l[3]] = new[] { new DateOnly(1961, 1, 1) }; k.Leute.Stirbt(l[3], Todesart.Unfall);
        // Am Berg: Das Team kommt erst nach dem Laden zurück, die Familie steht trotzdem dabei
        p.VorDemEnde = f => k.Leute.Stirbt(l[0], Todesart.AmBerg, f.Ziel, Todesursache.Lawine); p.Tour(Ruhmprobe.Eiger, Ruhmprobe.Heckmair, new[] { l[0], l[4] }, _ => Bergergebnis.Umgekehrt); Bis(p, 1963, 3, 2); var news = k.Ruhm.Zeitung.SelectMany(z => z.Meldungen).ToArray(); k.Kern.Texte.WaehleSprache("de"); foreach (var n in news) Console.WriteLine("  " + Satz(p, n.Text)); foreach (var n in p.R.Post) Console.WriteLine("  Post: " + Satz(p, n.Text));
        Ist.Gleich(1, news.Count(n => n.Text.Schluessel.EndsWith("news_hochzeit")), "eine Hochzeit"); Ist.Gleich(1, news.Count(n => n.Text.Schluessel.EndsWith("news_kind_geboren")), "ein Kind"); Ist.Gleich(1, news.Count(n => n.Art == Newsart.Streit), "ein Streit"); Ist.Wahr(news.Any(n => Satz(p, n.Text).EndsWith("Zurück bleibt ein Kind.")), "Nachruf mit Kind"); Ist.Wahr(news.Any(n => n.Wer.Contains(l[0]) && Satz(p, n.Text).EndsWith("und 2 Kinder.")), "der Tote am Berg mit Familie, das große Kind zählt nicht");
        Ist.Wahr(p.R.Post.Any(n => n.Art == Postart.Streit) && p.R.Post.Count(n => n.Art == Postart.Privat) == 2, "Post von Freunden");
    }

    [Pruefung]
    public static void Alle_Texte_gibt_es_auf_Englisch_und_Deutsch()
    {
        var kern = KletterHilfe.Neu(1); string wurzel = Path.Combine(kern.Wurzel, "spiel", "texte"); if (!Directory.Exists(wurzel)) wurzel = Directory.GetDirectories(kern.Wurzel, "texte", SearchOption.AllDirectories).First();
        Dictionary<string, string> Lies(string s) => System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, string>>(File.ReadAllText(Path.Combine(wurzel, $"karriere_ruhm.{s}.json")))!; var en = Lies("en"); var de = Lies("de"); Ist.Gleich(string.Join(",", en.Keys.Order()), string.Join(",", de.Keys.Order()), "beide Sprachen");
        foreach (string t in en.Values.Concat(de.Values)) Ist.Wahr(!t.Contains('–') && !t.Contains('—'), t);
        // Jede Kennung im Code hat einen Text
        string quellen = Path.Combine(kern.Wurzel, "spiel", "kern", "Karriere", "Ruhm"); if (!Directory.Exists(quellen)) return; foreach (string datei in Directory.GetFiles(quellen, "*.cs")) foreach (System.Text.RegularExpressions.Match m in System.Text.RegularExpressions.Regex.Matches(File.ReadAllText(datei), "Ruhmtexte\\.Von\\(\"karriere_ruhm\\.([a-z_0-9]+)\"[,)]")) Ist.Wahr(en.ContainsKey("karriere_ruhm." + m.Groups[1].Value), m.Groups[1].Value);
        foreach (var a in Enum.GetValues<Chronikart>().Where(a => a is not Chronikart.Sammelziel)) Ist.Wahr(en.ContainsKey("karriere_ruhm.news_" + a.ToString().ToLowerInvariant()), a.ToString()); foreach (var l in Ruhmregeln.Von(new Karriereregeln(kern.Daten!), kern.Wertregeln).Listen) Ist.Wahr(en.ContainsKey("karriere_ruhm.news_liste_" + l.Id) && en.ContainsKey("karriere_ruhm.liste_" + l.Id), l.Id);
        foreach (var t in new[] { typeof(Szenestufe), typeof(Bekanntheit), typeof(Einstellung), typeof(Karrierestand), typeof(Chronikart), typeof(Leistungsart), typeof(Tourausgang), typeof(Ehrenart), typeof(Vermarktung) }) foreach (Enum e in Enum.GetValues(t)) Ist.Wahr(en.ContainsKey(Ruhmtexte.Name(e).Schluessel), t.Name + " " + e);
        foreach (string f in new[] { "buch", "film" }) for (int i = 1; i <= 6; i++) Ist.Wahr(en.ContainsKey($"karriere_ruhm.{f}_titel_{i}"), f + i);
        foreach (var n in Ruhmregeln.Neuerungen(kern.Daten!).SelectMany(g => g)) { Ist.Wahr(en.ContainsKey(n.Text), n.Text); if (n.Land.Length > 0) Ist.Wahr(en.ContainsKey(Ruhmtexte.Land(n.Land)[1..]), n.Land); }
    }

    /// <summary>Bücher und Filme eines Monats stehen in einer Zeile, ein Bestseller hat seine eigene. Das gilt auch für das Buch des Spielers.</summary>
    [Pruefung]
    public static void Neue_Buecher_und_Filme_eines_Monats_stehen_in_einer_Zeile()
    {
        string[] Zeilen(Ruhmprobe p, params (string Was, int Wer, string Ziel)[] werke)
        {
            foreach (var (was, wer, ziel) in werke) Fix11.Innen.Tue(p.K, p.R, "Melden", Newsart.Buch, Ruhmtexte.Von("karriere_ruhm.news_" + was, ("wer", p.K.Bestand[wer].Name), ("ziel", ziel)), ziel, new[] { wer }, 50000.0, true); int n = p.R.Zeitung.Count; var d = p.K.Heute.AddMonths(2); Bis(p, d.Year, d.Month, 2); return p.R.Zeitung.Skip(n).SelectMany(a => a.Meldungen).Where(m => m.Text.Schluessel.Contains("_buch", StringComparison.Ordinal) || m.Text.Schluessel.Contains("_film", StringComparison.Ordinal) || m.Text.Schluessel.Contains("news_neue_", StringComparison.Ordinal)).Select(m => m.Text.Schluessel[(m.Text.Schluessel.IndexOf('.') + 1)..] + ":" + Satz(p, m.Text)).ToArray();
        }
        var p = Ruhmprobe.Neu(spieler: true); int ich = p.K.Spieler; var l = p.K.Bestand.Lebende.Where(m => m.Nummer != ich && m.Art == Personenart.Kletterer).Select(m => m.Nummer).Take(4).ToArray();
        var z = Zeilen(p, ("buch", l[0], Ruhmprobe.Everest), ("buch", ich, Ruhmprobe.K2), ("film", l[1], Ruhmprobe.Lhotse), ("buch_bestseller", l[2], Ruhmprobe.Shisha)); foreach (string x in z) Console.WriteLine("  " + x);
        Ist.Gleich(2, z.Length, "eine Zeile für alle und eine für den Bestseller"); string zusammen = z.Single(x => x.StartsWith("news_neue_buecher_filme:", StringComparison.Ordinal)); foreach (int wer in new[] { l[0], ich, l[1] }) Ist.Wahr(zusammen.Contains(p.K.Bestand[wer].Name, StringComparison.Ordinal), p.K.Bestand[wer].Name + " steht darin"); Ist.Wahr(!zusammen.Contains(p.K.Bestand[l[2]].Name, StringComparison.Ordinal), "der Bestseller nicht");
        foreach (string berg in new[] { Ruhmprobe.Everest, Ruhmprobe.K2, Ruhmprobe.Lhotse, Ruhmprobe.Shisha }) Ist.Wahr(p.R.NewsUeber(berg).Any(m => m.Art == Newsart.Buch), "zu jedem Berg wird die Zeile gefunden"); Ist.Wahr(p.R.NewsUeber(Ruhmprobe.K2).Any(m => m.Wer.Contains(ich)), "auch die eigene");
        Ist.Wahr(Zeilen(p, ("buch", l[0], Ruhmprobe.Everest), ("buch", l[1], Ruhmprobe.K2)).Single().StartsWith("news_neue_buecher:", StringComparison.Ordinal), "nur Bücher"); Ist.Wahr(Zeilen(p, ("film", l[0], Ruhmprobe.Everest), ("film", l[1], Ruhmprobe.K2)).Single().StartsWith("news_neue_filme:", StringComparison.Ordinal), "nur Filme"); Ist.Wahr(Zeilen(p, ("buch", l[3], Ruhmprobe.Everest)).Single().StartsWith("news_buch:", StringComparison.Ordinal), "eines allein bleibt, wie es war");
        var n = Karrierewelt.Laden(p.K.Kern, System.Text.Json.Nodes.JsonNode.Parse(Weltprobe.Stand(p.K))!.AsObject(), p.Themen); Ist.Gleich(Weltprobe.Stand(p.K), Weltprobe.Stand(n), "gespeichert und geladen"); Ist.Gleich(p.R.NewsUeber(Ruhmprobe.Lhotse).Count, n.Ruhm.NewsUeber(Ruhmprobe.Lhotse).Count, "und zu jedem Berg noch gefunden");
    }
}
