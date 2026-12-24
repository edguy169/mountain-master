using System.Text.Json;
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
                foreach (var x in t.Gruppen) if (x.Stand == Gruppenstand.Unten && x.Leute.Count > 0) Ist.Gleich(auf.Stellen[0].FeldVon, x.Feld, $"{r.Id}: wieder am Ausgangspunkt"); if (t.Ereignisse.Any(e => e.Kennung == "berg.rueckweg")) zurueck++; k.BeendeTour();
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
        int da = 0; for (int nr = 0; nr < 6; nr++)
        {
            var l = Umkehrtouren.Lauf(Umkehrtouren.Alle[1], nr, 6); if (l.Stand != Gruppenstand.Unten || !l.Gruppe.WarOben) continue; da++; var e = l.Tour.Ereignisse; int weg = e.FindIndex(x => x.Kennung == "berg.rueckweg"), ende = e.FindIndex(x => x.Kennung == "berg.zurueck"); Ist.Wahr(weg >= 0 && ende > weg, "erst der Weg zurück, dann das Ende"); Ist.Gleich(1, e.Count(x => x.Kennung == "berg.rueckweg"), "ein einziges Ereignis");
            double h = (e[ende].Tag.DayNumber - e[weg].Tag.DayNumber) * 24 + e[ende].Uhr - e[weg].Uhr; Ist.Wahr(h is > .4 and < 30, $"es kostet Zeit: {h:0.0} h"); Ist.Gleich(start, l.Gruppe.Feld, "wieder am Einstieg"); Ist.Gleich(start, e[ende].Feld, "dort endet sie");
        }
        Ist.Wahr(da >= 3, "genug Touren"); var w = Umkehrtouren.Lauf(Umkehrtouren.Alle[3], 1, 4); Ist.Wahr(w.Tour.Ereignisse.All(x => x.Kennung != "berg.rueckweg"), "wer auf derselben Seite herunterkommt, ist gleich da");
    }

    /// <summary>Nachts wacht man in der Hälfte der Fälle rechtzeitig auf, mit leichtem Schlaf in 60 %, mit tiefem in 39 % (P15). Wer weiterschläft, gräbt keinen aus.</summary>
    [Pruefung]
    public static void Leichter_und_tiefer_Schlaf_in_der_Lawine()
    {
        var kern = KletterHilfe.Kern; Kletterer P(string? zug) { var k = new Kletterer { Nummer = 1, Geburtstag = new DateOnly(1940, 1, 1), Koennen = Enumerable.Repeat((byte)5, 10).ToArray() }; if (zug is not null) k.Eigenschaften.Add(kern.Eigenschaften.Finde(zug)!.Nr); return k; }
        double W(string? zug) { var k = P(zug); return new Koerper(k, kern.Koerperregeln).WachtRechtzeitigAuf; }
        Bewegung.BewegungHilfe.Nahe(.5, W(null), 1e-9, "normal"); Bewegung.BewegungHilfe.Nahe(.6, W("light_sleeper"), 1e-9, "leicht"); Bewegung.BewegungHilfe.Nahe(.39, W("heavy_sleeper"), 1e-9, "tief");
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
}
