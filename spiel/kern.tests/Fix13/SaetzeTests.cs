using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Seiten;
using MountainMaster.Kern.Szenen;
using MountainMaster.Tests.Szenen;
using MountainMaster.Tests.Abenteuer;

namespace MountainMaster.Tests;

/// <summary>FIX-13 Teil C, was falsch, gar nicht oder ohne Namen dastand.</summary>
public static class SaetzeTests
{
    private static string S(JsonNode? n) => n?.GetValue<string>() ?? "";
    private static string Hier(GanzeTour t) => t.Drueber ?? t.Seite;
    private static void Los(GanzeTour t) { t.Klick("los"); for (int i = 0; i < 3 && Hier(t) == Seitennamen.Frage; i++) { var a = t.Werte["antworten"]!.AsArray(); t.Klick("antwort", ("nr", a.Count > 2 ? 1 : 0)); } }

    /// <summary>Routenseite, Packseite und die erste Frage am Berg nennen dieselbe Zahl.</summary>
    [Pruefung] public static void F75_Die_Naechte_sind_ueberall_gleich()
    {
        var fehler = new List<string>(); int n = 0;
        const string Eiger = "massiv_06_eiger_moench_jungfrau", Nordwand = "OBJ_ALPS_BERNESE_ALPS_EIGER"; var plaene = new[] { Spieltest.Plaene["nose_haken"], Spieltest.Plaene["nose_haken"] with { Route = "East Ledges" }, Spieltest.Plaene["everest"] with { Leute = 2, Jahr = 1990, Monat = 5 }, new(Eiger, Nordwand, "1938", 1985, 7, "", false, 2), new(Eiger, Nordwand, "", 1985, 7, "", false, 2) };
        foreach (var p in plaene)
        {
            using var t = new GanzeTour(5); Spieltest.StelleEin(t, p with { Stil = "Alpine style" }); string plan = p.Berg[^8..] + " " + p.Route; var w = t.Kern.Werte; var uhr = System.Diagnostics.Stopwatch.StartNew(); int? route = w.Naechteplan(w.GeplanteRoute); long ms = uhr.ElapsedMilliseconds; Los(t); if (t.Kern.Bergtour is null) { fehler.Add(plan + ": " + t.Werte.ToJsonString()[..300]); continue; }
            int berg = -1; double st = 0; t.Klick("jetzt", ("nr", 0), ("knopf", 0)); for (int i = 0; i < 60 && berg < 0; i++) { if (Hier(t) != Seitennamen.AmBerg) break; if (i > 0) t.Klick("wahl", ("nr", t.Werte["wahl"]!.AsArray().First(x => x!["geht"]!.GetValue<bool>())!["nr"]!.DeepClone())); if (t.Kern.Bergtour.Frage is { } f && f.Moeglich.FirstOrDefault(m => m.Art == Was.Weiter) is { } m) (berg, st) = (m.Naechte, m.Stunden); }
            Console.WriteLine($"       {plan}: Routenseite {route} ({ms} ms), am Berg {berg}, {st:0} Stunden"); n++; if (route is { } r && berg >= 0 && Math.Abs(r - berg) > Math.Max(1, berg / 10)) fehler.Add($"{plan}: {r} und {berg}");
        }
        Ist.Wahr(n > 1 && fehler.Count == 0, string.Join(" / ", fehler));
    }

    private static Spieltest.Plan Eiger => new("massiv_06_eiger_moench_jungfrau", "OBJ_ALPS_BERNESE_ALPS_EIGER", "", 1985, 7, "Alpine style", false, 2);
    private static string Zeile(JsonObject w, string name) => S(w["zeilen"]!.AsArray().FirstOrDefault(z => S(z!["name"]) == name)?["wert"]);
    private static void Offen(GanzeTour t) { if (t.Werte["laedt"]!.GetValue<bool>()) t.Berg("offen", ("ordner", ""), ("stand", "")); }
    private static void Naechste(GanzeTour t) => t.Klick("wahl", ("nr", t.Werte["wahl"]!.AsArray().First(x => x!["geht"]!.GetValue<bool>())!["nr"]!.DeepClone()));

    /// <summary>Ganze Touren, Szene für Szene: 31 (Not ohne nette Begegnung), 80 (Licht), 82 (nie nur ein Zitat), 98 (höchster Punkt), 102 (Ausrüstung), 121 (Abschied von der Gruppe).</summary>
    [Pruefung] public static void F31_F80_F82_F98_F121_Szenen_ganzer_Touren()
    {
        var fehler = new SortedSet<string>(); int szenen = 0, not = 0, rueckweg = 0, zitate = 0, licht = 0;
        for (int nr = 0; nr < 60; nr++)
        {
            using var k = Szenentouren.Kern(Szenentouren.Alle[nr % 4], 400 + nr, Spielweise.Selbst, 1 + nr % 3, 4 + nr % 3); var g = k.Gelaende!; double hoch = 0; var r = k.Szenenregeln; var alleSaetze = k.Texte.Berg;
            void Sieh(Szene s)
            {
                szenen++; hoch = Math.Max(hoch, g.Z[s.Feld]); var da = s.Ergebnis.Concat(s.Jetzt).Concat(s.Gesagt).ToList(); string zeit = k.Szenen!.Erzaehler.Zeitwort(s.Tag, s.Uhr);
                if (s.Notfall) { not++; foreach (var x in da) if (x.Kennung is "berg.andere_gruppe" or "berg.andere_gesehen" or "berg.heiterer_moment" or "berg.ruhiger_moment") fehler.Add($"31: {x.Kennung} im Notfall"); }
                if (s.Gesagt.Any(x => x.Gesprochen)) { zitate++; if (s.Ergebnis.Count + s.Jetzt.Count == 0) fehler.Add($"82: nur ein Zitat, {s.Nr}"); }
                foreach (var x in da) { if (x.Kennung is "berg.wird_dunkel" or "berg.wird_hell") { licht++; if (x.Kennung == "berg.wird_dunkel" ? zeit is "frueh" or "mittag" : zeit is "nacht" or "abend") fehler.Add($"80: {x.Kennung} um {s.Uhr:0}"); } if (x.Kennung == "berg.rueckweg") rueckweg++; }
            }
            Szenentouren.Lauf(k, null, Sieh); var b = k.Szenen!.Bericht().FirstOrDefault(z => z.Name.Schluessel == "szene.bericht_hoechster"); if (b is null) continue; int oben = int.Parse(new string(k.Texte.Hole(b.Wert).Where(char.IsDigit).ToArray())); if (oben < hoch - 1) fehler.Add($"98: {nr} {oben} unter {hoch:0}");
        }
        Console.WriteLine($"       {szenen} Szenen, {not} Notfälle, {zitate} mit Zitat, {licht} über das Licht, {rueckweg} mal der Rückweg"); Ist.Wahr(fehler.Count == 0, string.Join(" / ", fehler.Take(12))); Ist.Wahr(not > 0 && zitate > 0 && licht > 0 && rueckweg > 0, "alles kam vor");
    }

    [Pruefung] public static void F100_F102_Saetze_kennen_die_Ausruestung()
    {
        using var k = KletterHilfe.Neu(1); var mit = k.Texte.Berg.Kennungen.SelectMany(x => k.Texte.Berg.Fassungen(x)).Where(f => f.Worte.Any(w => w.Was == "mit")).ToList(); Ist.Wahr(mit.Count > 20, "so viele Sätze brauchen etwas"); var ohne = new Berglage("du", null, new[] { "gut" }, "morgen", null, true) { Zahl = 1 };
        foreach (var f in mit) Ist.Wahr(!f.Passt(ohne), f.Schluessel + " passt nicht ohne");
        // Allein ohne Seil liest man auf der ganzen Tour keinen Satz, der ein Seil braucht
        var braucht = mit.Where(f => f.Worte.Any(w => w.Was == "mit" && w.Werte.Contains("seil"))).Select(f => f.Schluessel).ToHashSet(); var gelesen = new List<Satz>(); for (int nr = 0; nr < 6; nr++) { using var t = Szenentouren.Kern(Szenentouren.Alle[2], 600 + nr, Spielweise.Selbst, 1, 7); t.Bergtour!.Gruppen[0].Leute[0].Geher.Ausstattung.Verliere(Teil.Seil); Szenentouren.Lauf(t, null, s => gelesen.AddRange(s.Ergebnis.Concat(s.Jetzt).Concat(s.Gesagt))); } Ist.Wahr(gelesen.Count > 3, "gelesen " + gelesen.Count);
        foreach (var s in gelesen) Ist.Wahr(!braucht.Contains(s.Schluessel) && s.Kennung != "berg.ans_seil", "ohne Seil steht da " + s.Schluessel);
    }

    [Pruefung] public static void F33_Die_Tour_beginnt_mit_dem_Losgehen()
    {
        using var t = new GanzeTour(5); Spieltest.StelleEin(t, Eiger); Los(t); Ist.Wahr(t.Kern.Bergtour!.Verlauf.Aufbruch is null, "noch nicht los"); t.Klick("jetzt", ("nr", 0), ("knopf", 0)); var ab = t.Kern.Bergtour!.Verlauf.Aufbruch; Ist.Wahr(ab is not null, "wer losgehen will, ist losgegangen"); Ist.Gleich(ab, t.Kern.Bergtour.Verlauf.Los, "und ab da zählt die Tour"); t.Lade(); Ist.Gleich(ab, t.Kern.Bergtour!.Verlauf.Aufbruch, "auch nach dem Laden");
    }

    [Pruefung] public static void F46_Jeder_Tod_steht_mit_Tag_Ort_und_Hoehe_da()
    {
        using var s = new SeitenTests.Spieler(); var k = s.Kern; Ist.Wahr(k.Betrete(Ort.Karte(Ort.Eiger)!).Ok, "Karte"); var g = k.Gelaende!; int feld = g.Route("ROUTE_EIGER_NORTH_FACE_HECKMAIR_ROUTE_1938_ROUTE")!.Felder[^1];
        foreach (var u in Enum.GetValues<Todesursache>().Where(u => u != Todesursache.Keine)) { string satz = k.Formate.Todeshergang(new Tourvorfall(1, Vorfallart.Tot, feld, new DateOnly(1985, 7, 4), 14, u)); Ist.Wahr(satz.Contains("July", StringComparison.Ordinal) && satz.Contains(k.Formate.Meter(g.Hoehenangabe(feld)), StringComparison.Ordinal), u + ": " + satz); }
    }

    [Pruefung] public static void F62_Ein_Oedem_heisst_nicht_mehr_ausgeruht()
    {
        using var t = new GanzeTour(5); Spieltest.StelleEin(t, Eiger); Los(t); t.Klick("jetzt", ("nr", 0), ("knopf", 0)); var m = t.Kern.Bergtour!.Gruppen[0].Leute[1]; t.Kern.Koerperregeln.Verletze(m.Koerper, Zustandsart.Knoechel, Stufe.Mittel); t.Kern.Koerperregeln.Verletze(m.Koerper, Zustandsart.Lungenoedem, Stufe.Schwer); t.Zeig(Seitennamen.AmBerg);        // erst unterwegs, sonst bleibt er zu Hause (FIX-14, Fund 3)
        string da = t.Werte["leute"]!.AsArray()[1]!.ToJsonString(); foreach (var z in new[] { Zustandsart.Lungenoedem, Zustandsart.Knoechel }) Ist.Wahr(da.Contains(t.Kern.Texte.Hole(Koerpertexte.Schluessel(z)), StringComparison.Ordinal), z + " steht beim Namen: " + da);
    }

    [Pruefung] public static void F64_F119_In_Fuss_steht_kein_Meter_und_kein_Kilometer()
    {
        using var s = new SeitenTests.Spieler(); var k = s.Kern; k.Einstellungen.Einheiten = Kern.Einstellungen.EinheitenFuss; Abenteuerlauf.BrauchtKarten(k); var karte = k.Abenteuerkarte(k.Abenteuerregeln.Alle.First().Ziel); int mitKm = 0;
        foreach (string x in k.Texte.Abenteuer.Kennungen.SelectMany(n => k.Texte.Abenteuer.Fassungen(n)).Select(f => f.Schluessel)) { string roh = k.Texte.Hole(x); if (!roh.Contains("{km}", StringComparison.Ordinal)) continue; mitKm++; string satz = Kern.Abenteuer.Abenteuererzaehler.Lies(k, karte, new(x, x, new DateOnly(1990, 1, 1), 12, new() { ["km"] = "100", ["ort"] = "0", ["tage"] = "3", ["zahl"] = "3", ["wer"] = "0", ["wen"] = "0", ["hoehe"] = "100" })); Ist.Wahr(!System.Text.RegularExpressions.Regex.IsMatch(satz, @"kilomet|\bkm\b|\b100\b"), x + ": " + satz); }
        Ist.Wahr(mitKm > 0, "es gibt Sätze mit Kilometern"); Ist.Wahr(k.Betrete(Ort.Karte(Ort.Eiger)!).Ok, "Karte"); string fuss = k.Bergnamen.Ort("x", "Lager auf 6800 m", false); Ist.Wahr(!fuss.Contains("6800", StringComparison.Ordinal) && !fuss.EndsWith(" m", StringComparison.Ordinal), fuss);
        k.Einstellungen.Einheiten = "meter"; string meter = k.Bergnamen.Ort("x", "18.000 Fuß Lager", false); Ist.Wahr(!meter.Contains("Fuß", StringComparison.Ordinal) && !meter.Contains("18.000", StringComparison.Ordinal), meter);
        Ist.Gleich("The Nose, free", Kern.Seiten.Spiel.Titel.Englisch("The Nose, frei"), "auch frei ist übersetzt");
        foreach (string name in new[] { "Lager 4 am Südsattel", "Basislager Rongbuk-Gletscher 1924", "Hochlager unter der Wand" }) Ist.Wahr(!System.Text.RegularExpressions.Regex.IsMatch(k.Bergnamen.Ort("x", name, true), "[äöüß]|Lager|lager|unter|Wand"), name + " heißt " + k.Bergnamen.Ort("x", name, true));
    }

    [Pruefung] public static void F77_F127_Wo_und_wann_zeigt_Schwierigkeit_und_Winter()
    {
        using var t = new GanzeTour(5); Spieltest.StelleEin(t, Eiger with { Route = "1938", Monat = 1 }); t.Klick("zurueck"); t.Klick("zurueck"); Ist.Wahr(int.TryParse(Zeile(t.Werte, "Hardest spot"), out int wert) && wert >= 5, "die schwerste Stelle: " + Zeile(t.Werte, "Hardest spot")); Ist.Wahr(Zeile(t.Werte, "Counts as winter").StartsWith("yes", StringComparison.Ordinal), "im Januar: " + Zeile(t.Werte, "Counts as winter"));
        for (int i = 0; i < 6; i++) t.Klick("zeile_aendern", ("zeile", "monat"), ("richtung", 1)); Ist.Gleich("", Zeile(t.Werte, "Counts as winter"), "im Juli steht nichts da");
    }

    /// <summary>Steht im Satz Sturm, steht auch oben Sturm, und umgekehrt heißt Schneefall im Sturm nicht nur Schnee.</summary>
    [Pruefung] public static void F83_Ein_Wort_fuers_Wetter()
    {
        int sturm = 0; for (int nr = 1; nr <= 3; nr++)
        {
            using var t = new GanzeTour(nr); Spieltest.StelleEin(t, Eiger with { Monat = 1 + nr }); Los(t);
            for (int tag = 0; tag < 25 && Hier(t) == Seitennamen.Expedition; tag++)
            {
                string alles = t.Werte.ToJsonString(); var g = t.Kern.Bergtour!.Gruppen[0]; var w = t.Kern.Welt!; var d = DateOnly.FromDateTime(g.Jetzt); if (alles.Contains("A storm is raging", StringComparison.Ordinal)) { sturm++; int ziel = g.Auf.Stellen.Select(s => s.FeldBis).MaxBy(f => t.Kern.Gelaende!.Z[f]); Ist.Wahr(new[] { 6, 8, 9, 12, 15 }.Any(u => w.WetterAn(ziel, d, u) is var x && (x.Phase == Kern.Welt.Phase.Sturm || x.Wind >= Kern.Welt.Windstufe.Sturm)), $"{d} ohne Sturm"); }
                Ist.Wahr(!alles.Contains("\"bad\"", StringComparison.Ordinal), "in der Vorschau steht nicht mehr schlecht"); t.Klick("vorspulen", ("wie", "tag"));
            }
        }
        Console.WriteLine($"       {sturm} Sturmtage"); Ist.Wahr(sturm > 0, "es stürmte");
    }

    [Pruefung] public static void F84_Eine_gemerkte_Linie_wird_gemeldet_und_bleibt()
    {
        using var t = new GanzeTour(5); Spieltest.StelleEin(t, Eiger); t.Klick("zurueck"); t.Klick("zurueck"); t.Klick("in_3d"); Offen(t); t.Klick("vorschlagen"); Offen(t); t.Klick("merken"); Ist.Gleich(Seitennamen.Route, t.Seite, "zurück zu den Routen"); Offen(t); Ist.Wahr(S(t.Werte["meldung"]).StartsWith("Saved: ", StringComparison.Ordinal), "gemeldet: " + S(t.Werte["meldung"])); Ist.Gleich(1, t.Werte["gemerkt"]!.AsArray().Count, "und in der Liste");
        t.Klick("zurueck"); t.Klick("weiter"); t.Klick("weiter"); Los(t); t.Klick("menue"); t.Klick("schliessen"); t.Kern.Werte.NeueTour(); t.Kern.Werte.GegendNehmen(Eiger.Karte, Eiger.Berg); Ist.Gleich(1, t.Kern.Werte.Linien.Gemerkt.Count, "auch bei der nächsten Tour");
    }

    /// <summary>Umplanen, nichts ändern, „Take this way“: Die Route heißt wie vorher, und es kostet keine Zeit.</summary>
    [Pruefung] public static void F87_Derselbe_Weg_bleibt_dieselbe_Route()
    {
        foreach (bool frei in new[] { false, true })
        {
            using var t = new GanzeTour(5); Spieltest.StelleEin(t, Spieltest.Plaene["nose2"] with { Stil = "Alpine style", Monat = 6, Frei = frei, Jahr = 1995 }); Los(t); t.Klick("jetzt", ("nr", 0), ("knopf", 0)); for (int i = 0; i < 30 && !(Hier(t) == Seitennamen.AmBerg && t.Werte["umplanen"]!.GetValue<bool>() && t.Kern.Bergtour!.Gruppen[0].Stelle > 0); i++) Naechste(t);
            string wer() { var g = t.Kern.Bergtour!.Gruppen[0]; return $"{t.Kern.Werte.GeplanteRoute} {g.Stelle} {g.Jetzt} {t.Kern.Werte.Tourort!.Linie.Umgeht}"; } string vorher = wer(); t.Klick("umplanen"); Offen(t); if (t.Seite == Seitennamen.Route) { t.Klick("zeichnen"); Offen(t); } t.Klick("planen"); Ist.Gleich(Seitennamen.AmBerg, t.Seite, "wieder am Berg"); Ist.Gleich(vorher, wer(), "nichts hat sich geändert"); Ist.Wahr(t.Kern.Werte.Linien.Gewaehlt is null or { Umgeht.Length: > 0 }, "es ist keine eigene Linie");
        }
    }

    [Pruefung] public static void F88_Laden_fragt_wenn_etwas_verloren_ginge()
    {
        using var t = new GanzeTour(5); Spieltest.StelleEin(t, Eiger); t.Klick("zurueck"); t.Klick("zurueck"); if (!t.Kern.Werte.EndgueltigerTod) { } else t.Klick("zeile_aendern", ("zeile", "tod"), ("richtung", 1)); t.Klick("weiter"); t.Klick("weiter"); Los(t); Ist.Wahr(t.Kern.Speichere(), "gespeichert"); string tag = S(t.Werte["leiste"]!["datum"]);
        t.Klick("vorspulen", ("wie", "tag")); string spaeter = S(t.Werte["leiste"]!["datum"]); Ist.Wahr(tag != spaeter, "ein Tag ist vergangen"); t.Klick("menue"); t.Klick("laden"); Ist.Gleich(Seitennamen.Rueckfrage, t.Drueber ?? "", "erst kommt die Frage"); Ist.Gleich("Load without saving?", S(t.Werte["titel"]), "worum es geht"); t.Klick("antwort", ("nr", 1)); Ist.Wahr(t.Kern.Bergtour!.Gruppen[0].Jetzt.Day != 0 && S(t.Kern.Werte.Leiste(Seitennamen.Expedition)["datum"]) == spaeter, "zurück ändert nichts");
        for (int i = 0; i < 3 && t.Drueber is not null; i++) t.Klick("schliessen"); t.Klick("menue"); t.Klick("laden"); t.Klick("antwort", ("nr", 0)); Ist.Gleich(tag, S(t.Kern.Werte.Leiste(Seitennamen.Expedition)["datum"]), "dann gilt der Spielstand");
    }

    [Pruefung] public static void F120_Einzahl_und_Mehrzahl()
    {
        using var s = new SeitenTests.Spieler(); var t = s.Kern.Texte; foreach (string k in t.Schluessel.Where(k => k.EndsWith(Texte.Einzahl, StringComparison.Ordinal) && t.Gibt(k[..^4]))) { string was = t.Hole(k[..^4]).Contains("{zahl}", StringComparison.Ordinal) ? "zahl" : t.Hole(k[..^4]).Contains("{stunden}", StringComparison.Ordinal) ? "stunden" : ""; if (was.Length == 0) continue; Ist.Gleich(t.Hole(k, (was, 1)), t.Hole(k[..^4], (was, 1)), k); Ist.Wahr(t.Hole(k[..^4], (was, 2)) != t.Hole(k, (was, 2)), k + " nur bei eins"); }
    }

    [Pruefung] public static void F34_F126_Abenteuer_hoechstens_vier_Saetze_und_der_Weg_bleibt_im_Bericht()
    {
        int seiten = 0; for (int nr = 1; nr <= 4; nr++)
        {
            using var t = new GanzeTour(nr); t.Klick("neue_tour"); t.Klick("zeile_aendern", ("zeile", "art"), ("richtung", 1)); for (int i = 1; i < nr; i++) t.Klick("wuerfeln"); t.Klick("weiter"); t.Klick("team_wuerfeln"); t.Klick("weiter"); t.Klick("los"); var r = new Random(nr);
            for (int i = 0; i < 900 && Hier(t) != Seitennamen.Bericht; i++)
            {
                if (Hier(t) == Seitennamen.Frage) { t.Klick("antwort", ("nr", 0)); continue; } seiten++; var l = t.Werte["text"]!.AsArray().Select(x => x!.ToJsonString()).Concat(t.Werte["zitate"]!.AsArray().Select(x => S(x!["text"]))).ToList(); Ist.Wahr(l.Count <= 4, $"{l.Count} Sätze an einem Tag"); Ist.Gleich(l.Count, l.Distinct().Count(), "nichts doppelt");
                var wahl = t.Werte["wahl"]!.AsArray(); if (wahl.Count > 0) t.Klick("wahl", ("nr", wahl[0]!["nr"]!.DeepClone())); else t.Klick("weiter", ("wie", "ereignis"));
            }
            Ist.Gleich(Seitennamen.Bericht, Hier(t), "am Ende der Bericht"); Ist.Wahr(t.Werte["relief"]!["gegangen"]!.AsArray().Count > 0, "auf der Karte ist zu sehen, wie weit sie kamen");
        }
        Console.WriteLine($"       {seiten} Seiten gelesen");
    }

    /// <summary>Wer trotz der Warnung ohne Essen losfährt, liest am Ausgangspunkt, was fehlt.</summary>
    [Pruefung] public static void F32_F124_Was_fehlt_steht_am_Start_und_Tragtiere_gibt_es_nicht()
    {
        using var t = new GanzeTour(5); Spieltest.StelleEin(t, Eiger); Ist.Wahr(!t.Werte.ToJsonString().Contains("yak", StringComparison.OrdinalIgnoreCase) && (t.Werte["tiere"] is not JsonArray { Count: > 0 }), "keine Tragtiere");
        for (int wer = 0; wer < 2; wer++) { var teile = t.Werte["spalten"]!.AsArray()[wer]!["teile"]!.AsArray(); int n = teile.ToList().FindIndex(x => S(x!["name"]).StartsWith("Food", StringComparison.Ordinal)); Ist.Wahr(n >= 0, "Essen ist gepackt"); t.Klick("verschieben", ("von", wer), ("teil", n), ("nach", 2)); }
        t.Klick("los"); for (int i = 0; i < 3 && Hier(t) == Seitennamen.Frage; i++) { var a = t.Werte["antworten"]!.AsArray(); t.Klick("antwort", ("nr", 0)); } if (t.Seite == Seitennamen.Packliste) t.Klick("los"); string da = t.Werte["jetzt"]!.ToJsonString(); Ist.Wahr(da.Contains("something is missing", StringComparison.Ordinal), "es steht da: " + da[..Math.Min(300, da.Length)]);
    }
}
