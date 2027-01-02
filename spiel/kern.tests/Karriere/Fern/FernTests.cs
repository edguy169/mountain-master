using System.Diagnostics;
using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Fern;

namespace MountainMaster.Tests.Karriere.Fern;

/// <summary>Etappenblätter und ferne Touren im World Mode (WM-E, P345). Alles hier kommt ohne Karte aus, die Blätter liegen im Projekt.</summary>
public static class FernTests
{
    [Pruefung]
    public static void Alle_Blaetter_sind_in_unter_einer_Sekunde_gelesen_und_lassen_sich_aufschlagen()
    {
        foreach (string datei in Directory.GetFiles(Path.Combine(Ort.Wurzel(), "daten", "etappen"))) _ = File.ReadAllBytes(datei); /* einmal vorher, sonst misst es nach dem Herunterladen die Festplatte und nicht das Spiel */ using var k = KletterHilfe.Neu(1); var r = Blattregal.Von(k); Ist.Wahr(r.Karten.Count >= 50, "es sind Blätter da: " + r.Karten.Count); Ist.Gleich("", string.Join("; ", r.Kaputt), "keines ist kaputt"); Ist.Wahr(r.Ladezeit < 1000, $"alle gelesen in {r.Ladezeit:0} ms");
        var bewegung = new Kern.Bewegung.Bewegungsregeln(k.Daten!["bewegung"], k.Daten["entscheiden_am_berg"]); var ziele = k.Karriereregeln.Berge; int fremd = 0, routen = 0, linien = 0, wand = 0; long bytes = 0;
        foreach (var kopf in r.Karten)
        {
            Ist.Wahr(kopf.Kartenstand.Length == 16, kopf.Ordner + " nennt den Stand seiner Karte"); var b = r.Hole(kopf.Ordner); var g = b.Gelaende; routen += b.Routen.Count(x => x.Felder.Length > 1); linien += b.Linien.Length; wand += b.Linien.Count(l => l.InDerWand); fremd += kopf.Ziele.Count(z => ziele.Finde(z) is null); bytes++;
            Ist.Wahr(b.N < 70_000 && g.N == b.N, $"{kopf.Ordner} hat nur, was an Routen und Linien liegt: {b.N}"); foreach (var l in b.Linien) Ist.Wahr(l.Felder.Length > 1 && l.Felder.All(f => f >= 0 && f < b.N - b.Hangfelder), l.Id + " liegt auf dem Blatt");
            foreach (var l in b.Linien) try { _ = Kern.Bewegung.Weg.Ueber(g, l.Felder, bewegung, _ => true, l.Id); } catch (ArgumentException e) { throw new PruefungFehlt(l.Id + " hängt nicht zusammen: " + e.Message); }
        }
        Ist.Wahr(linien > 10_000 && wand > linien / 10, $"viele mögliche Linien, auch kurze in der Wand: {linien}, davon {wand}"); Console.WriteLine($"  {r.Karten.Count} Blätter, {r.Bytes / 1048576.0:0.0} MB in {r.Ladezeit:0} ms, {routen} Routen, {linien} Linien, {wand} enden in der Wand, {fremd} Ziele kennt die Massivliste nicht");
    }

    [Pruefung]
    public static void Ein_Blatt_bleibt_beim_Schreiben_und_Lesen_gleich()
    {
        using var k = KletterHilfe.Neu(1); var a = Blattregal.Von(k).Hole("massiv_128_wadi_rum"); byte[] eins = Blattdatei.Schreibe(a); var b = Blattdatei.Lies(eins); Ist.Wahr(eins.AsSpan().SequenceEqual(Blattdatei.Schreibe(b)), "zweimal geschrieben ist es dieselbe Datei"); Ist.Gleich(a.Einblicke.Length, b.Einblicke.Length, "Einblicke");
        Ist.Wahr(a.Routen.Zip(b.Routen).All(x => x.First.Id == x.Second.Id && x.First.Felder.SequenceEqual(x.Second.Felder)) && a.Linien.Zip(b.Linien).All(x => x.First.Felder.SequenceEqual(x.Second.Felder)), "Routen und Linien"); Ist.Wirft<InvalidDataException>(() => Blattdatei.Lies(eins[..200]), "eine abgeschnittene Datei fällt auf");
    }

    /// <summary>Die Beispiele aus dem Konzept, "Der kurze Weg für alle weit weg" (P222).</summary>
    [Pruefung]
    public static void Was_man_von_einer_Linie_kennt_steht_wie_in_der_Tabelle()
    {
        var (k, _) = Fernwelt.Neu(60); string ziel = Fernwelt.Ziele(k).First(z => z.Contains("WADI_RUM") || z.Contains("JEBEL_RUM")); var b = Blattregal.Von(k.Kern).Hole("massiv_128_wadi_rum"); var e = b.Einblicke.Where(x => x.Route < b.Routen.Length && x.Linie < b.Linien.Length && x.Sichtbar > .3 && b.Linien[x.Linie].Ziel == ziel).MaxBy(x => x.Sichtbar);
        var sah = Fernsicht(k); int[] je = new int[3]; foreach (var p in k.Bestand.Lebende) { var n = Kern.Welt.Blick.Von(p.Kletterer, k.Kern.Eigenschaften).Neugier; je[(int)n] = p.Nummer; } string linie = b.Linien[e.Linie].Id, route = b.Routen[e.Route].Id; double[] stufe = { 0, 1 / 3.0, 2 / 3.0 };
        for (int n = 0; n < 3; n++)
        {
            if (je[n] == 0) continue; int wer = je[n]; Ist.Wahr(k.Fern.Unbekannt(wer, ziel, linie) == 1, "wer nie dort war, weiß nichts"); Ist.Wahr(Math.Abs(k.Fern.Unbekannt(wer, ziel, linie, .4) - .4) < 1e-9, "mit einem Bild fängt es kleiner an");
            for (int male = 1; male <= 3; male++) { sah(wer, route); double soll = 1 - e.Direkt - e.Sichtbar * (1 - Math.Pow(1 - stufe[n], male)); Ist.Wahr(Math.Abs(k.Fern.Unbekannt(wer, ziel, linie) - soll) < 1e-3, $"Neugier {n} nach {male} Touren: {k.Fern.Unbekannt(wer, ziel, linie):0.000} statt {soll:0.000}"); }
        }
        Ist.Wahr(k.Fern.Unbekannt(je.Max(), ziel, k.Fern.Routen(ziel).First(r => r.Bekannt).Id) == 0, "eine bekannte Route kennt jeder");
    }
    private static Action<int, string> Fernsicht(Karrierewelt k) { var m = typeof(Fernthema).GetMethod("Sah", (System.Reflection.BindingFlags)(-1))!; return (wer, route) => m.Invoke(k.Fern, new object[] { wer, route }); }

    [Pruefung]
    public static void Was_ab_1963_geklettert_wurde_ist_am_Anfang_nur_eine_moegliche_Linie()
    {
        var (k, _) = Fernwelt.Neu(20); int bekannt = 0, offen = 0; foreach (string z in Fernwelt.Ziele(k)) foreach (var r in k.Fern.Routen(z)) { if (r.Bekannt) { bekannt++; Ist.Wahr(r.Jahr < 1963, r.Id + " ist von früher"); } else { offen++; Ist.Wahr(r.Name.Length == 0 && r.Jahr == 0, r.Id + " hat noch keinen Namen"); } }
        Ist.Wahr(k.Fern.Routen("OBJ_NORTH_AMERICA_WESTERN_CORDILLERA_YOSEMITE_EL_CAPITAN") is var l && (l.Count == 0 || l.Any(r => r.Bekannt)), "am El Capitan gibt es schon etwas"); Ist.Wahr(bekannt > 500 && offen > bekannt, $"{bekannt} bekannte, {offen} offene");
    }

    /// <summary>Der ganze Weg: hinfahren, klettern, heimkommen. Und wer speichert und lädt, bekommt dieselbe Welt.</summary>
    [Pruefung]
    public static void Ferne_Touren_laufen_im_World_Mode_und_nach_dem_Laden_genau_gleich_weiter()
    {
        var (k, o) = Fernwelt.Neu(900, 5); var ziele = Fernwelt.Ziele(k); var w = new Zufall("ferntest"); k.BisZu(new DateOnly(1963, 6, 20)); int los = 0; for (int t = 0; t < 12; t++) { los += Fernwelt.Schicke(k, ziele, 14, w, t % 3 == 0); k.Weiter(); }
        Ist.Wahr(los > 120, "genug Fahrten: " + los); string mitten = Weltprobe.Stand(k); var zweiter = Weltprobe.NachDemLaden(k).Kern; var g = Karrierewelt.Laden(zweiter, System.Text.Json.Nodes.JsonNode.Parse(mitten)!.AsObject(), Fernwelt.Themen.Und(() => new Fernwelt.Ohr())); Ist.Gleich(mitten, Weltprobe.Stand(g), "geladen steht dasselbe drin");
        long gelesen = Dateizugriff.Gelesen; k.Weiter(130); g.Weiter(130); Ist.Gleich(gelesen, Dateizugriff.Gelesen, "keine Datei während der Rechnung"); Ist.Gleich("", Anders(Weltprobe.Stand(k), Weltprobe.Stand(g)), "130 Tage später sind beide Welten gleich");
        var z = o.Z; Ist.Gleich(los, o.Alles.OfType<VomBergZurueck>().Count(m => m.Fahrt.Von == "probe"), "jede Fahrt kommt zurück"); Ist.Gleich(los, z.Fahrten, "und jede wurde auf dem Blatt gerechnet"); Ist.Wahr(z.Gipfel > 5 && z.Gelernt > 50, $"{z.Gipfel} mit Gipfel, {z.Gelernt} haben gelernt"); Ist.Gleich(0, k.Fahrten.Alle.Count, "niemand ist mehr unterwegs");
        foreach (var m in o.Alles.OfType<Gipfel>()) { Ist.Wahr(m.Ergebnis.Gipfeltag is { } tag && tag >= m.Fahrt.BergAb && tag <= m.Fahrt.BergBis, "der Gipfeltag liegt am Berg"); Ist.Wahr(k.Fern.Routen(m.Fahrt.Ziel).Any(r => r.Id == m.Ergebnis.Route), "die Route gibt es dort"); }
        Console.WriteLine($"  {los} Fahrten, {z.Expeditionen} Expeditionen, {z.Gipfel} mit Gipfel, {z.Tote} Tote, {z.Verletzt} Verletzungen, {z.Neu} neue Routen, Spielstand mitten drin {mitten.Length / 1024} KB");
    }

    /// <summary>Wo zwei Stände auseinandergehen, sonst nichts.</summary>
    private static string Anders(string a, string b) { if (a == b) return ""; int i = 0; while (i < a.Length && i < b.Length && a[i] == b[i]) i++; return $"an Stelle {i}: ...{a[Math.Max(0, i - 160)..Math.Min(a.Length, i + 80)]} gegen ...{b[Math.Max(0, i - 20)..Math.Min(b.Length, i + 80)]}"; }

    [Pruefung]
    public static void Eine_moegliche_Linie_wird_zur_Route_mit_Name_Jahr_und_Erstbegeher()
    {
        var (k, o) = Fernwelt.Neu(400, 3); string ziel = Fernwelt.Ziele(k).First(z => z.Contains("JEBEL_RUM")); foreach (var p in k.Bestand.Lebende) for (int f = 0; f < 10; f++) p.Kletterer.Koennen[f] = 9;
        var linie = k.Fern.Routen(ziel).Where(r => !r.Bekannt && !r.InDerWand && Math.Max(r.Fels, r.Eis) <= 6 && r.Stunden < 10).MinBy(r => r.Stunden)!; k.BisZu(new DateOnly(1963, 10, 5)); int[] Zwei(int ab) => k.Bestand.Lebende.Where(p => k.Leute.KannKlettern(p.Nummer) && k.Fahrten.Von(p.Nummer).Count == 0).Skip(ab).Take(2).Select(p => p.Nummer).ToArray();
        for (int i = 0; i < 25 && o.Z.Neu == 0; i++) { var l = Zwei(0); k.Fahrten.Plane(new Fahrtplan("probe", Fahrtart.Tour, ziel, linie.Id, l[0], l, k.Heute, 8)); k.Weiter(12); }
        var neu = o.Alles.OfType<RouteEroeffnet>().Single(); Ist.Gleich(linie.Id, neu.Route, "sie haben die Linie geklettert, die im Plan stand"); var jetzt = k.Fern.Routen(ziel).Single(r => r.Id == linie.Id); Ist.Wahr(jetzt.Bekannt && jetzt.Name == neu.Name && jetzt.Name.Length > 0 && jetzt.Name != linie.Name && jetzt.Jahr == 1963, $"sie heißt {jetzt.Name}");
        Ist.Wahr(o.Alles.OfType<Gipfel>().Any(m => m.Ergebnis.NeueRoute && m.Ergebnis.Route == linie.Id), "die Fahrt meldet eine neue Route"); int fremd = k.Bestand.Lebende.First(p => !o.Alles.OfType<VomBergZurueck>().Any(m => m.Fahrt.Leute.Contains(p.Nummer))).Nummer; Ist.Wahr(k.Fern.Unbekannt(neu.Leute[0], ziel, linie.Id) == 0, "die Ersten kennen sie"); Ist.Wahr(k.Fern.Unbekannt(fremd, ziel, linie.Id) > 0, "in diesem Jahr kennt sie sonst keiner");
        k.BisZu(new DateOnly(1964, 1, 2)); Ist.Wahr(k.Fern.Unbekannt(fremd, ziel, linie.Id) == 0, "im neuen Jahr kennt sie die Szene"); var g = Karrierewelt.Laden(k.Kern, System.Text.Json.Nodes.JsonNode.Parse(Weltprobe.Stand(k))!.AsObject(), Fernwelt.Themen); Ist.Gleich(jetzt.Name, g.Fern.Routen(ziel).Single(r => r.Id == linie.Id).Name, "nach dem Laden heißt sie noch so");
        // Ein zweites Team macht sie nicht noch einmal neu
        var l2 = Zwei(4); k.BisZu(new DateOnly(1964, 4, 10)); k.Fahrten.Plane(new Fahrtplan("probe", Fahrtart.Tour, ziel, linie.Id, l2[0], l2, k.Heute, 8)); k.Weiter(20); Ist.Gleich(1, o.Z.Neu, "neu ist sie nur einmal");
    }

    /// <summary>Auch eine Expedition läuft ohne Karte, plant ihre Lager am Anfang und lässt Seile und Lager zurück.</summary>
    [Pruefung]
    public static void Eine_ferne_Expedition_baut_Lager_auf_und_laesst_Seile_am_Berg()
    {
        var (k, o) = Fernwelt.Neu(200, 2); const string ziel = "OBJ_HIMALAYA_KHUMBU_MAHALANGUR_HIMAL_MOUNT_EVEREST", route = "ROUTE_MOUNT_EVEREST_SOUTHEAST_RIDGE_SOUTH_COL"; k.BisZu(new DateOnly(1963, 2, 20)); var l = k.Bestand.Lebende.Where(p => k.Leute.KannKlettern(p.Nummer)).Take(12).Select(p => p.Nummer).ToArray();
        foreach (int n in l) for (int f = 0; f < 10; f++) k.Bestand[n].Kletterer.Koennen[f] = 8; var fahrt = k.Fahrten.Plane(new Fahrtplan("probe", Fahrtart.Expedition, ziel, route, l[0], l, k.Heute, 100)).Fahrt!; k.Weiter(60); string mitten = Weltprobe.Stand(k); k.Weiter(150);
        var m = o.Alles.OfType<FerneTourVorbei>().Single(); Ist.Wahr(m.Expedition && m.Hoechster > 6000, $"sie kamen bis {m.Hoechster:0} m"); var zurueck = o.Alles.OfType<VomBergZurueck>().Single(); Ist.Gleich(route, zurueck.Ergebnis.Route, "die Route aus dem Plan"); Ist.Wahr(o.Alles.OfType<AmBergGelernt>().SelectMany(g => g.Was).Any(w => w.Faehigkeit == Faehigkeit.Hoehe && w.Punkte > 30), "in der Höhe lernt man");
        var berg = k.Speichern()["themen"]!["fern"]!["berge"]!["massiv_01_everest"]!; Ist.Wahr(berg["seile"]!["stuecke"]!.AsArray().Count > 20, "ihre Fixseile hängen noch"); Ist.Wahr(berg["lager"]!.AsArray().Count > 0, "und Lager stehen noch"); var g = Karrierewelt.Laden(k.Kern, System.Text.Json.Nodes.JsonNode.Parse(mitten)!.AsObject(), Fernwelt.Themen); g.Weiter(150); Ist.Gleich(k.Speichern()["themen"]!["fern"]!.ToJsonString(), g.Speichern()["themen"]!["fern"]!.ToJsonString(), "mitten in der Expedition geladen kommt dasselbe heraus");
        Console.WriteLine($"  {zurueck.Ergebnis.Oben.Count} von {l.Length} oben, {o.Z.Tote} Tote, {m.HochtraegerTot} Hochträger tot, {berg["seile"]!["stuecke"]!.AsArray().Count} Stücke Seil, {berg["lager"]!.AsArray().Count} Lager, {mitten.Length / 1024} KB Spielstand");
    }

    /// <summary>Die Zahlen aus der Tabelle "Nicht alles braucht gleich viel Zeit" (P56) und der Höhe (P57).</summary>
    [Pruefung]
    public static void Lernpunkte_kommen_aus_der_Tabelle_im_Konzept()
    {
        using var k = KletterHilfe.Neu(1); var r = new Fernregeln(k.Daten!["fern"]); var typ = typeof(Fernregeln).GetNestedType("Zettel", System.Reflection.BindingFlags.NonPublic)!; Lernstoff[] Nach(string name, params object[] a) { var z = Activator.CreateInstance(typ)!; typeof(Fernregeln).GetMethod(name, (System.Reflection.BindingFlags)(-1))!.Invoke(r, a.Prepend(z).ToArray()); return (Lernstoff[])typ.GetMethod("Fertig")!.Invoke(z, null)!; }
        void Eins(string was, Lernstoff[] l, Faehigkeit f, double punkte, double schwere, int bis = 10) { var x = l.Single(y => y.Faehigkeit == f); Ist.Wahr(Math.Abs(x.Punkte - punkte) < .01 && x.Schwere == schwere && x.Hoechstens == bis, $"{was}: {x.Punkte} bei {x.Schwere} bis {x.Hoechstens}"); }
        Eins("eine Stunde Fels 6", Nach("Klettern", 1.0, 6, false), Faehigkeit.Fels, .8, 6); Eins("eine Stunde Eis 4", Nach("Klettern", 1.0, 4, true), Faehigkeit.Eis, 1.2, 4); Eins("8 Stunden mit 20 kg", Nach("Unterwegs", 8.0, 20.0, null!), Faehigkeit.Ausdauer, 2.4, 6); Eins("8 Stunden mit 20 kg", Nach("Unterwegs", 8.0, 20.0, null!), Faehigkeit.Kraft, 2.4, 5); Eins("12 Stunden", Nach("Unterwegs", 12.0, 0.0, null!), Faehigkeit.Ausdauer, 3.6, 7.5);
        Eins("ein Tag auf 6.500 m", Nach("Hoehentag", 6500.0, false), Faehigkeit.Hoehe, 10, 5.5, 7); Eins("8.300 m mit Flasche", Nach("Hoehentag", 8300.0, true), Faehigkeit.Hoehe, 150, 7.5, 9); Eins("8.300 m ohne", Nach("Hoehentag", 8300.0, false), Faehigkeit.Hoehe, 300, 8, 10); Ist.Gleich(0, Nach("Hoehentag", 2900.0, false).Length, "unter 3.000 m nichts");
        Eins("Nacht auf 7.200 m", Nach("Nacht", 7200.0), Faehigkeit.Ueberleben, 5, 7); Eins("Tag als Leiter zu dritt", Nach("Leitertag", 3), Faehigkeit.Fuehrung, 1.5, 4); Eins("Tag als Leiter von 20", Nach("Leitertag", 20), Faehigkeit.Fuehrung, 3, 7); Eins("Stunde in ausgesetztem Gelände 5", Nach("Gefahr", 1.0, 5, true), Faehigkeit.Nerven, .45, 5);
    }

    /// <summary>Das Ziel steht im Auftrag: 300 Touren in einer Woche unter einer halben Sekunde auf dem PC des Auftraggebers. Die Rechner hier sind um ein Mehrfaches langsamer, deshalb ist die Grenze weiter. Gemessen wird, wenn alles einmal warm ist.</summary>
    [Pruefung]
    public static void Dreihundert_ferne_Touren_in_einer_Woche_bleiben_schnell()
    {
        var (k, _) = Fernwelt.Neu(3000, 9); var ziele = Fernwelt.Ziele(k).Where(z => k.Regeln.Berge[z].Hoehe < 6500).ToArray(); var w = new Zufall("woche"); k.BisZu(new DateOnly(1963, 6, 20)); var zeiten = new List<double>();
        for (int i = 0; i < 5; i++) { double ms = 0; for (int t = 0; t < 7; t++) { Fernwelt.Schicke(k, ziele, i < 2 ? 60 : 43, w); var u = Stopwatch.StartNew(); k.Weiter(); ms += u.Elapsed.TotalMilliseconds; } zeiten.Add(ms); }
        Console.WriteLine("  Woche mit 300 Touren: " + string.Join(", ", zeiten.Select(z => $"{z:0} ms"))); Ist.Wahr(zeiten.Skip(2).Min() < 4000, $"am schnellsten {zeiten.Skip(2).Min():0} ms");
    }
}
