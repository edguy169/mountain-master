using System.Text.Json;
using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Notfall;
using MountainMaster.Kern.Welt;
using MountainMaster.Tests.Entscheiden;
using MountainMaster.Tests.Welt;

namespace MountainMaster.Tests.Notfall;

/// <summary>S4.4b: Was unterwegs auffällt, wird gemeldet, und die Tour endet erst wieder am Ausgangspunkt.</summary>
public static class EreignisTests
{
    /// <summary>Viele Touren auf ganz verschiedenen Routen, Jahren und Monaten. Gezählt wird, welche Ereignisse dabei vorkommen.</summary>
    [Pruefung("test")]
    public static void Viele_verschiedene_Touren_melden_was_passiert()
    {
        var zahl = new SortedDictionary<string, int>(StringComparer.Ordinal); int touren = 0, zurueck = 0; double laengste = 0; var uhr = System.Diagnostics.Stopwatch.StartNew(); var w = new Zufall("ereignisse");
        foreach (var (gegend, saat, jahr) in new[] { (Ort.Eiger, 1, 1966), (Ort.Eiger, 2, 1985), (Ort.Eiger, 3, 2005), (Ort.Yosemite, 4, 1966), (Ort.Yosemite, 5, 1990) })
        {
            using var k = KletterHilfe.Neu(saat); Ist.Wahr(k.Betrete(gegend).Ok, "Gegend"); k.BaueWelt(jahr, saat); var g = k.Gelaende!; var routen = g.Routen.Where(r => r.Felder.Length > 20 && k.Welt!.Jahr.Routen[r.Nr] == Routenstand.Bekannt && !r.Id.Contains("ABSTIEG")).ToArray();
            for (int i = 0; i < 50; i++)
            {
                var r = routen[(int)w.RandInt(0, routen.Length - 1)]; var ab = g.Routen.Where(x => x.Felder.Length > 1 && x.Felder[^1] == r.Felder[^1] && k.Welt!.Jahr.Routen[x.Nr] == Routenstand.Bekannt).OrderBy(x => Math.Max(x.WertFels, x.WertEis)).First(); var auf = Weg.Auf(g, r, k.Unterwegs.Regeln, false, k.Welt!.Jahr.Steht);
                var tag = new DateTime(jahr, 1, 5).AddDays(w.RandInt(0, 350)); int n = (int)w.RandInt(1, 3), stufe = Math.Clamp(Math.Max(r.WertFels, r.WertEis) + (int)w.RandInt(-1, 1), 4, 8); var gr = new Berggruppe { Auf = auf, Ab = Weg.Auf(g, ab, k.Unterwegs.Regeln, true, k.Welt.Jahr.Steht), Beginn = tag.AddHours(5), Funk = jahr > 2000 };
                for (int j = 0; j < n; j++) { var p = k.NeuerKletterer(new Vorlage(gegend == Ort.Eiger ? Schwerpunkt.EisMixed : Schwerpunkt.FelsBigWall, (Vorlagenstufe)stufe), jahr).Fertig(k.Kartei, k.Wuerfel); var m = k.Mitglied(p.Nummer, Ausstattung.Neueste(k.Welt.Jahr, Teil.Seil, Teil.Steigeisen, Teil.Pickel, Teil.Eisgeraete, Teil.Helm, Teil.Felssicherung, Teil.Trittleitern, "biwaksack", "schlafsack"), 7.5); gr.Leute.Add(new Mitglied(m.Geher, m.Wesen) { Karte = m.Karte, Blick = m.Blick, Ziel = Zielgewicht.Traum, Rationen = 5, Spieler = j == 0 }); }
                var t = k.NeueTour(new Tourverlauf { Gegend = gegend, Beginn = DateOnly.FromDateTime(tag), BeginnUhr = 5, Ausgangspunkt = auf.Stellen[0].FeldVon }); t.Spielweise = Spielweise.Ueberspringen; double vorher = uhr.Elapsed.TotalSeconds; t.Beginne(gr); int schritte = 0; while (t.Schritt()) Ist.Wahr(++schritte < 20000, "hört auf"); laengste = Math.Max(laengste, uhr.Elapsed.TotalSeconds - vorher); touren++;
                foreach (var kennung in t.Ereignisse.Select(e => e.Kennung).Distinct()) zahl[kennung] = zahl.GetValueOrDefault(kennung) + 1;
                foreach (var x in t.Gruppen) if (x.Stand == Gruppenstand.Unten && x.Leute.Count > 0) Ist.Wahr(x.Feld == auf.Stellen[0].FeldVon || Abstiegssuche.Talorte(g).Contains(x.Feld), $"{r.Id}: wieder am Ausgangspunkt oder unten im Tal, gefunden Feld {x.Feld}"); if (t.Ereignisse.Any(e => e.Kennung == "berg.rueckweg")) zurueck++; k.BeendeTour();
            }
        }
        Console.WriteLine($"       {touren} Touren in {uhr.Elapsed.TotalSeconds:0} s, die längste {laengste:0.0} s, {zurueck} mit eigenem Weg zurück"); Console.WriteLine("       " + string.Join(", ", zahl.OrderByDescending(x => x.Value).Select(x => $"{x.Key[5..]} {x.Value}")));
    }

    /// <summary>The Nose hinauf und über die East Ledges hinunter: Von dort sind es noch Stunden zu Fuß zurück zum Einstieg (P323).</summary>
    [Pruefung("test")]
    public static void Die_Tour_endet_erst_wieder_am_Ausgangspunkt()
    {
        var g = Bewegung.BewegungHilfe.Welt(Ort.Yosemite, 1975, 1).Gelaende; int unten = g.Route("MM_NEU_EL_CAPITAN_EAST_LEDGES")!.Felder[0], start = g.Route("ROUTE_EL_CAPITAN_THE_NOSE")!.Felder[0]; var f = Fussweg.Suche(g, unten, start)!; Ist.Wahr(f[0] == unten && f[^1] == start, "von dort nach dort"); for (int i = 1; i < f.Length; i++) Ist.Wahr(g.SindNachbarn(f[i - 1], f[i]), "Feld neben Feld");
        double weit = Weg.Ueber(g, f, Bewegung.BewegungHilfe.Regeln).LaengeM; int klettern = f.Count(x => Math.Max(g.Fels[x], g.Eis[x]) >= 3); Console.WriteLine($"       {f.Length} Felder, {weit:0} m, davon {klettern} mit Klettern"); Ist.Wahr(weit is > 1000 and < 9000 && klettern <= 2, "zu Fuß unten herum");
        int da = 0, imTal = 0; for (int nr = 0; nr < 40 && da < 4; nr++)
        {
            var l = Umkehrtouren.Lauf(Umkehrtouren.Alle[1], nr, 6); if (l.Stand != Gruppenstand.Unten || !l.Gruppe.WarOben) continue; da++; var e = l.Tour.Ereignisse; int weg = e.FindIndex(x => x.Kennung == "berg.rueckweg"), ende = e.FindLastIndex(x => x.Kennung is "berg.zurueck" or "berg.unten_im_tal");
            // Endet der Abstieg im Tal, ist die Tour dort zu Ende (FIX-13, Fund 54). Nur wer woanders herauskommt, geht noch zurück
            if (weg < 0) { imTal++; Ist.Wahr(ende >= 0 && Abstiegssuche.Talorte(g).Contains(l.Gruppe.Feld), $"zu Ende unten im Tal, gefunden Feld {l.Gruppe.Feld}"); continue; } Ist.Wahr(ende > weg, "erst der Weg zurück, dann das Ende"); Ist.Gleich(1, e.Count(x => x.Kennung == "berg.rueckweg"), "ein einziges Ereignis");
            double h = (e[ende].Tag.DayNumber - e[weg].Tag.DayNumber) * 24 + e[ende].Uhr - e[weg].Uhr; Ist.Wahr(h is > 0 and < 30, $"es kostet Zeit: {h:0.00} h"); Ist.Wahr(l.Gruppe.Feld == start || Abstiegssuche.Talorte(g).Contains(l.Gruppe.Feld), "am Einstieg oder unten im Tal"); Ist.Gleich(l.Gruppe.Feld, e[ende].Feld, "dort endet sie");
        }
        Ist.Wahr(da >= 3, "genug Touren"); Console.WriteLine($"       {imTal} von {da} enden unten im Tal"); var w = Umkehrtouren.Lauf(Umkehrtouren.Alle[3], 1, 4); Ist.Wahr(w.Tour.Ereignisse.All(x => x.Kennung != "berg.rueckweg"), "wer auf derselben Seite herunterkommt, ist gleich da");
    }

    /// <summary>Nachts wacht man in der Hälfte der Fälle rechtzeitig auf, mit leichtem Schlaf in 60 %, mit tiefem in 39 % (P15). Wer weiterschläft, gräbt keinen aus.</summary>
    [Pruefung]
    public static void Leichter_und_tiefer_Schlaf_in_der_Lawine()
    {
        var kern = KletterHilfe.Kern; Kletterer P(string? zug) { var k = new Kletterer { Nummer = 1, Geburtstag = new DateOnly(1940, 1, 1), Koennen = Enumerable.Repeat((byte)5, 10).ToArray() }; if (zug is not null) k.Eigenschaften.Add(kern.Eigenschaften.Finde(zug)!.Nr); return k; }
        double W(string? zug) { var k = P(zug); return new Koerper(k, kern.Koerperregeln).WachtRechtzeitigAuf; }
        Bewegung.BewegungHilfe.Nahe(.5, W(null), 1e-9, "normal"); Bewegung.BewegungHilfe.Nahe(.6, W("LIGHT_SLEEPER"), 1e-9, "leicht"); Bewegung.BewegungHilfe.Nahe(.39, W("HEAVY_SLEEPER"), 1e-9, "tief");
        var welt = Bewegung.BewegungHilfe.Welt(Ort.Eiger, 1966, 3); var u = Unterwegs.Baue(JahrTests.Daten, welt); var g = welt.Gelaende; int feld = Enumerable.Range(0, g.N).First(f => g.Lawinen[3][f] > 0 && g.LawinenWand[f] == 0); var tag = new DateOnly(1966, 1, 20); var t = u.Gefahren; double Tot(double wach)
        {
            int tot = 0, n = 6000; var w = new Zufall("schlaf"); for (int i = 0; i < n; i++) { var l = new[] { new Geher(P(null), new Koerper(P(null), kern.Koerperregeln)), new Geher(P(null), new Koerper(P(null), kern.Koerperregeln)) }; var e = u.VonLawineErfasst(l, feld, tag, 2, w, wach >= 1 ? null : _ => wach); foreach (var s in e.Stuecke) foreach (var x in s.Unfaelle) { if (x.Folge == Unfallfolge.Tot) tot++; Ist.Wahr(x.Lage is not null, "wie er liegt, steht dabei"); } } return tot / (2.0 * n);
        }
        double wach = Tot(1), halb = Tot(.5), nie = Tot(0); Console.WriteLine($"       in der Lawine sterben zu zweit {wach * 100:0.0} % wach, {halb * 100:0.0} % normal schlafend, {nie * 100:0.0} % wenn keiner aufwacht"); Ist.Wahr(wach < halb && halb < nie, "wer nicht aufwacht, hilft keinem");
    }

    /// <summary>Das Atemgerät (P170), das halbe Seil (P125) und Haken, die beim Sturz ausreißen (P124).</summary>
    [Pruefung]
    public static void Atemgeraet_halbes_Seil_und_ausgerissene_Haken()
    {
        var r = Umkehrtouren.E.Value.R; Ist.Gleich(.02, r.GeraetKaputt(1979), "bis 1979"); Ist.Gleich(.01, r.GeraetKaputt(1980), "danach"); Ist.Gleich(.1, r.GeraetFlicken, "je Punkt Überleben");
        var welt = Bewegung.BewegungHilfe.Welt(Ort.Eiger, 1966, 3); var u = Unterwegs.Baue(JahrTests.Daten, welt); var l = new[] { Bewegung.BewegungHilfe.Mensch(6, welt.Jahr), Bewegung.BewegungHilfe.Mensch(6, welt.Jahr) }; var st = Weg.Auf(welt.Gelaende, welt.Gelaende.Route(NotfalltourTests.Nordwand)!, u.Regeln).Stellen.First(s => s.Klettern && s.LaengeM > 60); var tag = new DateOnly(1966, 7, 20);
        var ganz = u.FrageAbseilen(l, st, tag, 10); foreach (var x in l) x.Ausstattung[Teil.Seil]!.Halb = true; var halb = u.FrageAbseilen(l, st, tag, 10); Bewegung.BewegungHilfe.Nahe(ganz.Stunden * 2, halb.Stunden, 1e-9, "mit dem halben Seil dauert Abseilen doppelt so lang"); Ist.Wahr(halb.Fehler[0] > ganz.Fehler[0], "und ist gefährlicher");
        var seil = l[0].Ausstattung[Teil.Seil]!; double Riss(double haelt, int teile, Unfallfolge f = Unfallfolge.Heil) => u.Sicherung.WarHakenGerissen(new Zwischensicherung(teile, haelt, .9, 0), seil, 5, f); Ist.Gleich(0.0, Riss(1, 6), "was immer hält, reißt nicht"); Ist.Wahr(Riss(.45, 6) > Riss(.9, 6) && Riss(.9, 6) > 0, "schlechte Haken reißen öfter"); Ist.Wahr(Riss(.7, 6, Unfallfolge.Schwer) > Riss(.7, 6), "wer sich verletzt, dem riss eher einer aus");
    }

    /// <summary>Nach Wochen kommt einer doch noch herunter (P192): Die anderen sind noch da, oder das Lager ist leer.</summary>
    [Pruefung("test")]
    public static void Aufgegeben_und_wieder_am_Ausgangspunkt()
    {
        foreach (var (tage, da) in new[] { (2, true), (9, false) })
        {
            // Zwei sind oben, zwei andere derselben Tour sind längst wieder unten. Dass man die oben aufgegeben hat, steht im Spielstand
            using var a = NotfalltourTests.Eiger(3, 2, 1966, stelle: .4); var weg = Weg.Ueber(a.G, a.Gruppe.Auf.Stellen[0].Glieder.Select(x => x.Feld).Concat(a.Gruppe.Auf.Stellen[1].Glieder.Select(x => x.Feld)).ToArray(), a.Kern.Unterwegs.Regeln); var zweite = new Berggruppe { Auf = weg, Ab = weg.Zurueck(), Beginn = a.Gruppe.Beginn };
            foreach (int _ in new[] { 0, 1 }) { var p = a.Kern.NeuerKletterer(new Vorlage(Schwerpunkt.EisMixed, (Vorlagenstufe)7), 1966).Fertig(a.Kern.Kartei, a.Kern.Wuerfel); zweite.Leute.Add(a.Kern.Mitglied(p.Nummer, Ausstattung.Neueste(a.Kern.Welt!.Jahr, Teil.Seil, Teil.Steigeisen, Teil.Pickel, Teil.Helm), 5)); } a.Tour.Beginne(zweite); while (zweite.Stand == Gruppenstand.Unterwegs && a.Tour.Schritt()) { } Ist.Gleich(Gruppenstand.Unten, zweite.Stand, "die anderen sind unten");
            var o = JsonNode.Parse(JsonSerializer.Serialize(a.Kern.Speicherstand()))!; var gruppe = Finde(o, "gruppen")!.AsArray()[0]!.AsObject(); var jetzt = a.Gruppe.Jetzt; gruppe["suche"] = new JsonObject { ["seit"] = jetzt.AddDays(-tage - 3), ["naechste"] = jetzt, ["runden"] = 4, ["gefunden"] = false, ["aus"] = jetzt.AddDays(-tage) }; string text = o.ToJsonString();
            var k = KletterHilfe.Neu(1); Ist.Wahr(k.Betrete(Ort.Eiger).Ok, "Gegend"); k.Uebernehme(JsonSerializer.Deserialize<Spielstand>(text)!); string zwei = JsonSerializer.Serialize(k.Speicherstand()); using (var c = KletterHilfe.Neu(1)) { Ist.Wahr(c.Betrete(Ort.Eiger).Ok, "Gegend"); c.Uebernehme(JsonSerializer.Deserialize<Spielstand>(zwei)!); Ist.Gleich(zwei, JsonSerializer.Serialize(c.Speicherstand()), "geladen und gespeichert ist dasselbe"); } using var l = new NotfalltourTests.Lage(k, k.Bergtour!, k.Bergtour!.Gruppen[0]); int warten = zweite.Leute[0].Nummer; 
            NotfalltourTests.Laufe(l); Ist.Wahr(l.Gruppe.Lebende.Count() == 2 && l.Gruppe.Stand == Gruppenstand.Unten, "sie kommen herunter: " + NotfalltourTests.Kurz(l)); Ist.Gleich(da ? 2 : 0, l.Hat("berg.noch_jemand_da"), "noch da"); Ist.Gleich(da ? 0 : 2, l.Hat("berg.leeres_lager"), "fort");
            foreach (var e in l.Tour.Ereignisse.Where(e => e.Kennung == "berg.todgeglaubter_zurueck")) Ist.Wahr(da && e.Bemerkt!.Contains(warten) && !e.Bemerkt!.Contains(e.Beteiligte[0]), "das sehen die, die gewartet haben");
        }
    }

    private static JsonNode? Finde(JsonNode? n, string name)
    {
        if (n is JsonObject o) { if (o[name] is { } da) return da; foreach (var (_, x) in o) if (Finde(x, name) is { } y) return y; } else if (n is JsonArray a) foreach (var x in a) if (Finde(x, name) is { } y) return y; return null;
    }

    /// <summary>Jede Suchrunde beginnt mit dem Fernglas (P178, P303): Wen man vom Ausgangspunkt aus sieht, den findet man in der ersten Runde bei gutem Wetter.</summary>
    [Pruefung("test")]
    public static void Mit_dem_Fernglas_gefunden()
    {
        int sicht = 0, ersteRunde = 0, sonst = 0, sonstErste = 0; for (int s = 0; s < 24; s++)
        {
            using var l = NotfalltourTests.Eiger(500 + s, 1, 1966, stelle: .1 + .035 * s, zelt: true); NotfalltourTests.Bricht(l, 0, Stufe.SehrSchwer); l.Gruppe.Leute[0].Rationen = 20; int n = 0; while (l.Tour.Schritt() && l.Gruppe.Suche is not { Laeuft: false } && ++n < 3000) { } if (l.Gruppe.Suche is not { } su) continue;
            var welt = l.Kern.Welt!; double weit = welt.Sicht.Entfernung(welt.Sicht.AugenAuf(l.Tour.Verlauf.Ausgangspunkt), l.Gruppe.Feld); bool frei = weit >= 0 && weit <= welt.Regeln.SichtHoechstensM; if (frei) { sicht++; if (su is { Gefunden: true, Runden: 1 }) ersteRunde++; } else { sonst++; if (su is { Gefunden: true, Runden: 1 }) sonstErste++; }
        }
        Console.WriteLine($"       in Sicht {sicht}, davon in der ersten Runde gefunden {ersteRunde}; hinter einem Grat {sonst}, davon {sonstErste}"); Ist.Wahr(sicht >= 8 && ersteRunde * 10 >= sicht * 6, "wer heute noch zu sehen war, wird meistens gleich gefunden, nach P179 zu 77 %");
    }

    /// <summary>Seltenes, das man herbeiführen muss: Höhenmedizin, Hubschrauber bei Nacht, keine Hilfe, ein Toter von früher, eine Höhle im Schnee, das Atemgerät.</summary>
    [Pruefung("test")]
    public static void Seltenes_wird_gemeldet()
    {
        using (var l = NotfalltourTests.Eiger(11, 3, 1995, stelle: .6)) { l.Gruppe.Medizin = 5; var alt = l.Gruppe.Leute[1]; l.Gruppe.Leute[1] = new Mitglied(new Geher(alt.Wer, Koerper.Laden(new JsonObject { ["oedem_m"] = (double)l.G.Z[l.Gruppe.Feld], ["angepasst"] = 3000.0, ["leiden"] = new JsonArray((JsonNode)new JsonArray("Hirnoedem", 3, 1.0, 90.0, 0.0, 0, 0.0, 0)) }, alt.Wer, l.Kern.Koerperregeln), alt.Geher.Ausstattung), Wesen.Keines) { Karte = alt.Karte, Blick = alt.Blick, Rationen = 4, Steht = _ => Naehe.Team }; NotfalltourTests.Bricht(l, 1, Stufe.SehrSchwer); NotfalltourTests.Laufe(l); Ist.Wahr(l.Hat("berg.medizin") >= 1 && l.Gruppe.Medizin < 5, "Medizin gegen das Ödem: " + string.Join(" ", l.Tour.Ereignisse.Select(e => e.Kennung[5..]).Distinct())); }
        using (var l = NotfalltourTests.Eiger(12, 2, 1966, stelle: .5)) { l.Tour.Rettung = new Notfalldienst(l.Kern.Notfallregeln, l.Kern.Notfallregeln.Dienst("Tibet", 1966)); l.Tour.Rettung.Andere.Add(new Niemand()); l.Gruppe.Funk = true; NotfalltourTests.Bricht(l, 1, Stufe.SehrSchwer); NotfalltourTests.Laufe(l); Ist.Gleich(1, l.Hat("berg.keine_hilfe"), "von außen kommt keiner"); }
        int wartet = 0, da = 0, hielt = 0; for (int s = 0; s < 6; s++) { using var l = NotfalltourTests.Eiger(60 + s, 2, 1995, stelle: .5, funk: true, schoen: s % 2 == 0); l.Tour.Rettung!.Andere.Add(new Niemand()); NotfalltourTests.Bricht(l, 1, Stufe.SehrSchwer); NotfalltourTests.Laufe(l); wartet += l.Hat("berg.hubschrauber_wartet"); da += l.Hat("berg.hubschrauber_da"); hielt += l.Hat("berg.haelt_durch"); Ist.Wahr(l.Hat("berg.hubschrauber_wartet") <= 1, "nur einmal gesagt"); }
        Ist.Wahr(da >= 3, $"der Hubschrauber kommt {da}, wartet {wartet}, hält durch {hielt}");
        // Ein Toter von vor drei Jahren liegt auf dem Weg
        using (var l = NotfalltourTests.Eiger(13, 2, 1985, stelle: .2)) { int feld = l.Gruppe.Auf.Stellen[l.Gruppe.Stelle + 6].FeldBis; bool einmal = false; ToterAmBerg T(int jahre) => new() { Nummer = 999, Gegend = Ort.Eiger, Feld = feld, Tag = DateOnly.FromDateTime(l.Gruppe.Jetzt).AddYears(-jahre), Ursache = Todesursache.Sturz, ZuletztFeld = feld, ZuletztTag = DateOnly.FromDateTime(l.Gruppe.Jetzt).AddYears(-jahre), HoechsterGesehenM = 3000, HoechsterWirklichM = 3000 }; foreach (int jahre in new[] { 3, 0 }) { einmal = false; l.Tour.Rettung = new Notfalldienst(l.Kern.Notfallregeln, l.Kern.Notfallregeln.Dienst("Alpen", 1985)) { Vorbei = (_, f) => { if (einmal) return Array.Empty<ToterAmBerg>(); einmal = true; return new[] { T(jahre) }; } }; for (int i = 0; i < 40 && !einmal; i++) l.Tour.Schritt(); } Ist.Wahr(l.Hat("berg.toter_gefunden") == 1 && l.Hat("berg.gefunden_tot") == 1, "wer schon lange dort liegt, den kennt keiner mehr"); }
    }
    private sealed class Niemand : INotfallhelfer { public bool HatFunk => true; public IEnumerable<Nothelfer> Helfer(Bergtour tour, Berggruppe ausserDieser, DateTime jetzt) => Array.Empty<Nothelfer>(); public Mitglied? Finde(int nummer) => null; }

    /// <summary>Neue Linien: Vom Tal aus sah manches leichter oder schwerer aus, und wo gar nichts hält, geht es nicht weiter (P110, P136).</summary>
    [Pruefung("test")]
    public static void Neue_Linien_sind_anders_als_gedacht()
    {
        var zahl = new SortedDictionary<string, int>(StringComparer.Ordinal); int touren = 0; foreach (var (gegend, jahr) in new[] { (Ort.Eiger, 1966), (Ort.Yosemite, 1966) })
        {
            using var k = KletterHilfe.Neu(9); Ist.Wahr(k.Betrete(gegend).Ok, "Gegend"); k.BaueWelt(jahr, 9); var g = k.Gelaende!; var unbekannt = g.Routen.Where(r => r.Felder.Length > 15 && k.Welt!.Jahr.Routen[r.Nr] == Routenstand.NochNicht && Math.Max(r.WertFels, r.WertEis) >= 4).OrderBy(r => r.Nr).Take(14).ToArray();
            foreach (var r in unbekannt)
            {
                var tag = new DateTime(jahr, 7, 10); var auf = Weg.Ueber(g, r.Felder, k.Unterwegs.Regeln, k.Welt!.Jahr.Steht, "linie|" + r.Nr); var gr = new Berggruppe { Auf = auf, Ab = auf.Zurueck(), Beginn = tag.AddHours(5), Neuland = true }; int koennen = Math.Clamp(Math.Max(r.WertFels, r.WertEis) + 1, 4, 8);
                for (int j = 0; j < 2; j++) { var p = k.NeuerKletterer(new Vorlage(gegend == Ort.Eiger ? Schwerpunkt.EisMixed : Schwerpunkt.FelsBigWall, (Vorlagenstufe)koennen), jahr).Fertig(k.Kartei, k.Wuerfel); var m = k.Mitglied(p.Nummer, Ausstattung.Neueste(k.Welt.Jahr, Teil.Seil, Teil.Steigeisen, Teil.Pickel, Teil.Eisgeraete, Teil.Helm, Teil.Felssicherung, Teil.Trittleitern, "biwaksack", "schlafsack"), 7.5); k.Welt.Lernen.Bild(m.Karte!, m.Blick, r.Felder, "wand"); gr.Leute.Add(new Mitglied(m.Geher, m.Wesen) { Karte = m.Karte, Blick = m.Blick, Ziel = Zielgewicht.Traum, Rationen = 5, Spieler = j == 0 }); }
                var t = k.NeueTour(new Tourverlauf { Gegend = gegend, Beginn = DateOnly.FromDateTime(tag), BeginnUhr = 5, Ausgangspunkt = auf.Stellen[0].FeldVon }); t.Spielweise = Spielweise.Ueberspringen; t.Beginne(gr); int n = 0; while (t.Schritt()) Ist.Wahr(++n < 20000, "hört auf"); touren++; foreach (var e in t.Ereignisse.Select(e => e.Kennung).Distinct()) zahl[e] = zahl.GetValueOrDefault(e) + 1; k.BeendeTour();
            }
        }
        int Z(string s) => zahl.GetValueOrDefault("berg." + s); Console.WriteLine($"       {touren} neue Linien: schwerer als gedacht {Z("stelle_schwerer_als_gedacht")}, leichter {Z("stelle_leichter_als_gedacht")}, Sackgasse {Z("sackgasse")}, Bohrhaken {Z("bohrhaken")}, gezogen {Z("ziehen")}, Umweg {Z("umweg")}, kein Zurück {Z("kein_zurueck")}"); Ist.Wahr(Z("stelle_schwerer_als_gedacht") > 0 && Z("stelle_leichter_als_gedacht") > 0, "beides kommt vor");
    }
}
