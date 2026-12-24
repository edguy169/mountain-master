using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Abenteuer;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Notfall;
using MountainMaster.Kern.Wert;

namespace MountainMaster.Tests.Abenteuer;

/// <summary>Die Abenteuer ohne Klettern (P46, P331, P339, P344, Auftrag S8.1). Die Karten liegen in mountain-master-maps, ohne sie fallen die meisten Prüfungen aus.</summary>
public static class AbenteuerTests
{
    private const string Suedpol = "ADV_ANTARCTICA_SOUTH_POLE_SKI_TO_THE_SOUTH_POLE", Taklamakan = "ADV_ASIA_TAKLAMAKAN_TAKLAMAKAN_DESERT_CROSSING", Amazonas = "ADV_SOUTH_AMERICA_AMAZON_BASIN_AMAZON_JUNGLE_TRAVERSE", Groenland = "ADV_ARCTIC_GREENLAND_ICE_SHEET_GREENLAND_EAST_WEST_CROSSING", Tenere = "ADV_AFRICA_TENERE_TENERE_CROSSING";
    private static Spielkern Neu(long saat = 3) { var k = KletterHilfe.Neu(saat); Abenteuerlauf.BrauchtKarten(k); return k; }

    [Pruefung] public static void Jede_Zahl_aus_P344_steht_in_den_Daten()
    {
        using var k = KletterHilfe.Neu(); var r = k.Abenteuerregeln; Ist.Gleich(20, r.Alle.Count, "zwanzig Abenteuer"); Ist.Wahr(r.Gestrichen.Count == 1 && !r.Gibt(r.Gestrichen.First()), "der Amazonas auf dem Fluss ist gestrichen");
        Ist.Gleich(8.0, r.GehenStunden, "Stunden am Tag"); Ist.Gleich(7, r.PauseAlle, "jeder siebte Tag Pause"); Ist.Gleich(3.0, r.SchlittenMal, "Schlitten"); Ist.Gleich(5.0, r.WasserKg, "Wasser"); Ist.Gleich(150.0, r.KamelKg, "Kamel"); Ist.Gleich(7, r.DorfAlle, "Dorf"); Ist.Wahr(Math.Abs(r.SkiSpalten - 1.0 / 3) < .001, "auf Ski ein Drittel so oft in die Spalte");
        var a = r.Angabe(Suedpol); Ist.Gleich(100.0, a.Berg, "Bergwert Südpol"); Ist.Gleich(100.0, r.Angabe("ADV_AFRICA_SAHARA_SAHARA_DESERT_TRAVERSE").BrunnenKm, "Brunnen etwa alle 100 km"); Ist.Gleich(200.0, r.Angabe(Taklamakan).BrunnenKm, "in der Taklamakan alle 200"); Ist.Gleich(200.0, r.Angabe(Tenere).BrunnenKm, "in der Ténéré alle 200");
        Ist.Gleich(100.0, k.Wertregeln.AngabeZu(Suedpol)!.Ruhm, "auch die Massivliste nennt den festen Wert"); Ist.Wahr(k.Wertregeln.AngabeZu(r.Gestrichen.First()) is null, "das gestrichene Abenteuer gibt es auch dort nicht");
        // Packeis und Dschungel
        var bw = k.Abenteuerumfeld.Bw; Ist.Gleich(2.0, bw.BodenMal(0, Untergrund.Packeis, 0, false), "Packeis dauert doppelt so lang"); Ist.Gleich(4.0, bw.BodenMal(0, Untergrund.Dschungel, 0, false), "Dschungel dauert viermal so lang");
        var m = Abenteuerlauf.Team(k, 5, 1, 1963)[0].Koerper; double Je(Untergrund b) => k.Koerperregeln.Kosten(m, new Stueck { Kletterer = 1, Tag = new(1963, 6, 1), Uhr = 8, Stunden = 1, FeldVon = -1, FeldBis = -1, HoeheVon = 500, HoeheBis = 500, Art = Stueckart.Gehen, Boden = b }, false); double weg = Je(Untergrund.Fest); Ist.Wahr(Je(Untergrund.Packeis) > Je(Untergrund.Dschungel) && Je(Untergrund.Dschungel) >= weg, "Packeis kostet mehr Kraft als Dschungel, Dschungel mehr als ein Weg"); Ist.Wahr(Math.Abs(Je(Untergrund.Packeis) / Je(Untergrund.Dschungel) - 1.5) < 1e-6, "9 gegen 6");
    }

    [Pruefung] public static void Alle_zwanzig_Karten_lassen_sich_laden()
    {
        using var k = Neu(); foreach (var (ziel, name, pfad) in k.Abenteuerliste)
        {
            var x = k.Abenteuerkarte(ziel); var a = k.Abenteuerregeln.Angabe(ziel); Ist.Wahr(x.LaengeKm > 10 && x.Name == name, name); Ist.Wahr(x.Orte[0].Art == "start" && x.Orte.Any(o => o.Art == "ziel" && Math.Abs(o.Km - x.LaengeKm) < 1), name + ": Start und Ziel"); Ist.Wahr(Enumerable.Range(1, x.Abschnitte.Count - 1).All(i => Math.Abs(x.Abschnitte[i].Von - x.Abschnitte[i - 1].Bis) < 1e-6), name + ": Abschnitte ohne Lücke");
            foreach (var s in x.Abschnitte) { k.Abenteuerregeln.Boden(a, s.Boden); foreach (var g in s.Gefahren) k.Abenteuerregeln.RegelFuer(g.Art); } foreach (string o in a.Orte) Ist.Wahr(x.Orte.Any(p => p.Name == o), name + ": " + o); Ist.Wahr(k.Notfallregeln.Dienst(k.Notfallregeln.Region(x.Nr), 1963).Region.Length > 0, name + ": Rettung");
            // Das Gelände passt zur Linie
            Ist.Wahr(x.Kacheln > 0, name + ": Gelände"); int da = 0; for (int i = 0; i < x.Nx && da < 3; i++) for (int j = 0; j < x.Ny && da < 3; j++) if (x.Kachel(i, j) is { } t) { da++; Ist.Wahr(t.Hoehen.Length == 65 * 65 && t.Hoehen.All(h => h is > -500 and < 9000) && t.Boden.All(b => b < x.Bodenarten.Count) && t.Spalten.All(b => b <= 3), $"{name}: Kachel {i} {j}"); }
        }
        Ist.Gleich(480.0, k.Abenteuerkarte(Groenland).LaengeKm, "Grönland quer hört vor der Bootsfahrt auf");
    }

    /// <summary>Alle 20 lassen sich starten und beenden, mit Können 5 und 8 (Fertig heißt).</summary>
    [Pruefung] public static void Alle_zwanzig_gehen_bis_zum_Ende()
    {
        using var k = Neu(); foreach (var a in k.Abenteuerregeln.Alle) foreach (int p in new[] { 5, 8 })
        {
            var t = Abenteuerlauf.Starte(k, a.Ziel, p, 4); int vorher = 0; while (!t.Fertig) { t.Tag(); Ist.Wahr(t.Frage is null, "ohne Spieler fragt niemand"); Ist.Gleich(++vorher + 1, t.TagNr, "jeder Tag geht vorbei"); Ist.Wahr(vorher < 2500, a.Kurz + " hört nicht auf"); foreach (var g in t.Gruppen) Ist.Wahr(g.Km >= 0 && g.Km <= t.Karte.LaengeKm + 1e-6 && g.Rationen >= 0 && g.Wasser >= 0, $"{a.Kurz}, Tag {vorher}: Ort und Vorräte"); }
            Ist.Gleich(Abenteuerlauf.Leute, t.Gruppen.Sum(g => g.Leute.Count), a.Kurz + ": niemand geht verloren"); var wert = k.BeendeAbenteuer(); Ist.Gleich(t.AmZiel.Count, wert.Count, a.Kurz + ": wer am Ziel ist, bekommt einen Wert"); Ist.Wahr(k.Abenteuer is null, "danach ist es vorbei");
        }
    }

    [Pruefung] public static void Am_Suedpol_ist_man_nach_sieben_bis_neun_Wochen()
    {
        using var k = Neu(); foreach (var (p, von, bis) in new[] { (5, 49, 65), (8, 40, 65) }) { var e = Enumerable.Range(0, 20).Select(i => Abenteuerlauf.Lauf(k, Suedpol, p, i)).ToArray(); var da = e.Where(x => x.AmZiel > 0).Select(x => x.Tage).Order().ToArray(); Ist.Wahr(da.Length >= 15 && da[da.Length / 2] >= von && da[da.Length / 2] <= bis, $"Können {p}: {da.Length} von 20 am Pol, Mitte {(da.Length > 0 ? da[da.Length / 2] : 0)} Tage"); }
    }

    /// <summary>Mitten drin gespeichert und geladen geht es genau gleich weiter, auch wenn gerade eine Frage offen ist.</summary>
    [Pruefung] public static void Speichern_und_Laden_aendert_nichts()
    {
        foreach (var (ziel, nr) in new[] { (Suedpol, 1), (Taklamakan, 2), (Amazonas, 3), ("ADV_ARCTIC_NORTH_POLE_SKI_TO_THE_NORTH_POLE", 4), (Groenland, 5) })
        {
            using var a = Neu(11); bool spieler = nr % 2 == 1; Abenteuerlauf.Starte(a, ziel, 5, nr, null, 4, spieler); for (int i = 0; i < 25 + nr; i++) Schritt(a);
            using var b = Neu(99); b.Uebernehme(Hinundher(a.Speicherstand())); Ist.Gleich(Kurz(a), Kurz(b), "gleich nach dem Laden"); for (int i = 0; i < 90 && !a.Abenteuer!.Fertig; i++) { Schritt(a); Schritt(b); Ist.Gleich(Kurz(a), Kurz(b), $"{ziel}, {i + 1} Schritte danach"); }
        }
        static Spielstand Hinundher(Spielstand s) => System.Text.Json.JsonSerializer.Deserialize<Spielstand>(System.Text.Json.JsonSerializer.Serialize(s))!;
        static void Schritt(Spielkern k) { var t = k.Abenteuer!; if (t.Fertig) return; if (t.Frage is { } f) k.BeantworteAbenteuer(f.Rat); else k.AbenteuerTag(); }
        static string Kurz(Spielkern k) { var t = k.Abenteuer!; if (t.Frage is not null) return "Frage " + string.Join(" ", t.Frage.Wahlen.Select(w => $"{w.Tat} {w.Gefahr:0.000}")); return $"{t.Heute} " + t.Speichern().ToJsonString() + string.Join(" ", t.Gruppen.SelectMany(g => g.Leute).Select(l => l.Koerper.Energie + "/" + l.Koerper.Verfassung)) + k.Wuerfel.Kopie().Random(); }
    }

    [Pruefung] public static void Der_Wert_ist_fest_mal_Rekorde()
    {
        using var k = Neu(); var r = k.Wertregeln; var karte = k.Abenteuerkarte(Taklamakan); var a = k.Abenteuerregeln.Angabe(Taklamakan); double stufe = r.StufeMal(a.Stufe); Leistung L(int beg, int allein, int winter, double? zeit, bool solo, bool imWinter, double tage) => Abenteuerwert.Rechne(karte, a, new(beg, allein, winter, zeit), r, solo, imWinter, tage);
        Ist.Gleich(40.0 * stufe * 5, L(0, 0, 0, null, false, false, 60).Wert(r), "Erster mal 5"); Ist.Gleich(40.0 * stufe * 2, L(1, 0, 0, null, false, false, 60).Wert(r), "Zweiter mal 2"); Ist.Gleich(40.0 * stufe, L(2, 0, 0, 50, false, false, 60).Wert(r), "danach mal 1"); Ist.Wahr(Math.Abs(40.0 * stufe * r.Zeit - L(2, 0, 0, 100, false, false, 60).Wert(r)) < 1e-6, "Schnellster"); Ist.Gleich(40.0 * stufe * r.RangBerg[0], L(2, 0, 0, null, true, false, 60).Wert(r), "der Erste allein"); Ist.Gleich(40.0 * stufe * r.WinterMal[0], L(2, 0, 0, null, false, true, 60).Wert(r), "der Erste im Winter");
        // Das Buch merkt sich, was in diesem Spiel geschafft wurde
        var buch = new Abenteuerbuch(k.Abenteuerregeln); Ist.Gleich(0, buch.Von(Taklamakan).Begangen, "1963 ist der Platz frei"); Ist.Wahr(buch.Von(Suedpol).Begangen >= 1, "am Südpol war Amundsen der Erste"); buch.Trage(Taklamakan, true, false, 60); var neu = Abenteuerbuch.Laden(JsonNode.Parse(buch.Speichern().ToJsonString())!.AsObject(), k.Abenteuerregeln); Ist.Gleich(new Abenteuerbuch.Stand(1, 1, 0, 60), neu.Von(Taklamakan), "das Buch steht im Spielstand");
    }

    [Pruefung] public static void Vorraete_reichen_bis_zum_naechsten_Nachschub()
    {
        using var k = Neu(); var t = Abenteuerlauf.Starte(k, Suedpol, 5, 0); var g = t.Gruppen[0]; var erster = t.Karte.Orte.First(o => g.Nachschub.Contains(o.Nr)); Ist.Wahr(t.EssenTage(g) > t.TageBis(g, erster.Km) && t.EssenTage(g) < 2 * t.TageBis(g, erster.Km) + 3, "Essen bis zum ersten Lager und etwas mehr"); Ist.Gleich(0, g.Kamele, "am Südpol gibt es keine Kamele"); Ist.Gleich(0.0, g.Wasser, "im Schnee trägt niemand Wasser");
        t = Abenteuerlauf.Starte(k, Taklamakan, 5, 0); g = t.Gruppen[0]; Ist.Wahr(g.Kamele > 0 && t.LastKg(g) <= 1e-6, "die Kamele tragen alles"); Ist.Wahr(t.WasserTage(g) > t.TageBis(g, 200), "Wasser bis zum ersten Brunnen");
        // Ohne bestellten Nachschub müssen sie mehr mitnehmen
        var los = Abenteuerregeln.Los(k.Abenteuerregeln.Angabe(Suedpol), 1990); double Mit(int[]? wo) => k.BeginneAbenteuer(Suedpol, los, Abenteuerlauf.Team(k, 8, 4, 1990), nachschub: wo, saat: 1).Gruppen[0].Rationen; Ist.Wahr(Mit(Array.Empty<int>()) > 2 * Mit(null), "ohne Nachschub geht viel mehr mit"); Ist.Wirft<ArgumentException>(() => Mit(new[] { 0 }), "am Start kann man nichts bestellen");
        // Vor den Flügen gibt es keinen Nachschub
        Ist.Gleich(0, Kern.Abenteuer.Abenteuer.Bestellbar(k.Abenteuerkarte(Suedpol), 1930).Count(), "1930 fliegt niemand etwas hin"); Ist.Wahr(k.AbenteuerAb(Suedpol, 1963) is > 1963, "1963 kommt niemand an die Küste geflogen");
    }

    /// <summary>Eine Gruppe aus dem Nichts, mit so wenig Essen, dass sie umkehren oder Hilfe rufen muss.</summary>
    [Pruefung] public static void Wer_nichts_mehr_hat_gibt_auf()
    {
        using var k = Neu(); var los = Abenteuerregeln.Los(k.Abenteuerregeln.Angabe(Groenland), 1963); int auf = 0; for (int i = 0; i < 10; i++) { var t = k.BeginneAbenteuer(Groenland, los, Abenteuerlauf.Team(k, 6, 3, 1963), rationen: 21, saat: i + 1); bool gewarnt = false, umgekehrt = false; while (!t.Fertig) { t.Tag(); gewarnt |= t.Ereignisse.Any(e => e.Kennung is "berg.vorrat_knapp" or "berg.halbe_rationen"); umgekehrt |= t.Ereignisse.Any(e => e.Kennung == "abenteuer.aufgeben"); t.Ereignisse.Clear(); } Ist.Wahr(gewarnt, "sie merken, dass es nicht reicht"); if (umgekehrt) auf++; }
        Ist.Wahr(auf >= 8, $"mit Essen für 7 Tage kehren fast alle um, {auf} von 10");
    }

    /// <summary>Spalten nach P112 und P113: Am Seil hält die Gruppe fast immer, allein fällt man und muss selbst heraus.</summary>
    [Pruefung] public static void In_der_Spalte_hilft_das_Seil()
    {
        using var k = Neu(); const string ziel = "ADV_NORTH_AMERICA_ALASKA_YUKON_ALASKA_YUKON_WILDERNESS_TRAVERSE"; (int Gehalten, int Gefallen, int Tot, int Raus) Lauf(int leute) { int g = 0, f = 0, tot = 0, raus = 0; for (int i = 0; i < 1500; i++) { var t = Abenteuerlauf.Starte(k, ziel, 5, i, null, leute); while (!t.Fertig) { t.Tag(); foreach (var e in t.Ereignisse) { if (e.Kennung == "berg.spalte_gehalten") g++; if (e.Kennung == "berg.in_der_spalte") f++; if (e.Kennung == "berg.aus_der_spalte") raus++; if (e.Kennung == "berg.tot" && Convert.ToInt32(e.Werte[0]) == (int)Todesursache.Spalte) tot++; } t.Ereignisse.Clear(); } } return (g, f, tot, raus); }
        var allein = Lauf(1); var vier = Lauf(4); Ist.Wahr(allein.Gehalten == 0 && allein.Gefallen > 5, $"allein hält einen niemand, {allein}"); Ist.Wahr(vier.Gehalten + vier.Gefallen > 5 && vier.Gehalten > 2 * vier.Gefallen, $"zu viert hält das Seil, {vier}"); Ist.Wahr(vier.Raus >= vier.Gehalten, $"wer gehalten wird, kommt heraus, {vier}"); Ist.Wahr(allein.Raus < allein.Gefallen, $"allein kommt nicht jeder heraus, {allein}");
    }

    /// <summary>Der Spieler wird gefragt, wenn sich etwas ändert, und seine Wahl gilt, wenn er leitet.</summary>
    [Pruefung] public static void Der_Spieler_entscheidet()
    {
        using var k = Neu(); var a = k.Abenteuerregeln.Angabe(Groenland); var leute = Abenteuerlauf.Team(k, 6, 3, 1963, true); var t = k.BeginneAbenteuer(Groenland, Abenteuerregeln.Los(a, 1963), leute, leute[0].Nummer, rationen: 24, saat: 2); while (t.Frage is null && !t.Fertig) t.Tag(); var f = t.Frage ?? throw new PruefungFehlt("nach einer Woche ohne genug Essen muss eine Frage kommen");
        Ist.Wahr(f.Wahlen.Any(w => w.Tat == Abenteuertat.Weiter) && f.Wahlen.Any(w => w.Tat == Abenteuertat.Umkehren) && f.Rat >= 0 && f.Rat < f.Wahlen.Count, "weiter und umkehren stehen zur Wahl"); Ist.Wirft<InvalidOperationException>(() => t.Tag(), "erst antworten"); t.Antworte(f.Wahlen.ToList().FindIndex(w => w.Tat == Abenteuertat.Umkehren)); Ist.Wahr(t.Gruppen.First(g => g.Leute.Any(l => l.Spieler)).GibtAuf, "er kehrt um");
        t = k.BeginneAbenteuer(Groenland, Abenteuerregeln.Los(a, 1963), leute = Abenteuerlauf.Team(k, 6, 3, 1963, true), leute[0].Nummer, saat: 2); t.Tag(); double km = t.Gruppen[0].Km; t.Tag(Abenteuertat.Pause); Ist.Gleich(km, t.Gruppen[0].Km, "eine Pause auf Wunsch"); t.Tag(Abenteuertat.Umkehren); var ich = t.Gruppen.First(g => g.Leute.Any(l => l.Spieler)); Ist.Wahr(ich.GibtAuf, $"umkehren geht jederzeit, {t.Gruppen.Count} Gruppen, {ich.Heute}, {string.Join(" ", t.Ereignisse.TakeLast(6).Select(e => e.Kennung))}");
    }

    [Pruefung] public static void Rettung_gibt_es_nur_mit_Funk_und_wo_jemand_fliegt()
    {
        using var k = Neu(); var a = k.Abenteuerregeln.Angabe(Amazonas); bool Holt(int jahr, bool funk) { var t = k.BeginneAbenteuer(Amazonas, Abenteuerregeln.Los(a, jahr), Abenteuerlauf.Team(k, 5, 2, jahr), funk: funk, saat: 1); return t.KannRufen(t.Gruppen[0], false); } Ist.Wahr(!Holt(1963, true) && Holt(2008, true) && !Holt(2008, false), "1963 fliegt niemand, 2008 nur, wenn man rufen kann");
    }

    [Pruefung] public static void Jedes_Ereignis_steht_in_einer_Liste()
    {
        using var k = Neu(); var da = new SortedSet<string>(StringComparer.Ordinal); foreach (var a in k.Abenteuerregeln.Alle) for (int i = 0; i < 6; i++) { var t = Abenteuerlauf.Starte(k, a.Ziel, 4 + i % 3 * 2, i, i < 3 ? 1963 : null, 1 + i % 4); while (!t.Fertig) { t.Tag(); foreach (var e in t.Ereignisse) { da.Add(e.Kennung); Ist.Wahr(e.WieAmBerg ? Bergereignisse.Gibt(e.Kennung) : Abenteuerereignisse.Finde(e.Kennung) is not null, e.Kennung); } t.Ereignisse.Clear(); } }
        Ist.Wahr(da.Count > 40, $"nur {da.Count} verschiedene Ereignisse");
        // Der Erzähler macht aus jedem einen Satz ohne offene Lücken oder sagt, dass keiner da ist
        var x = Abenteuerlauf.Starte(k, Taklamakan, 5, 3); var sagt = new Abenteuererzaehler(k, x, x.Gruppen[0].Leiter); int saetze = 0; while (!x.Fertig) { x.Tag(); foreach (var e in x.Ereignisse) if (sagt.Satz(e) is { } satz) { saetze++; Ist.Wahr(satz.Length > 5 && !satz.Contains('{') && !k.Abenteuerregeln.Bergwort.IsMatch(satz), satz); } x.Ereignisse.Clear(); } Ist.Wahr(saetze > 3, "die Sätze vom Berg werden benutzt");
    }
}
