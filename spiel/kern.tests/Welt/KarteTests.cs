using System.Diagnostics;
using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Tests.Welt;

/// <summary>S1.4, eigene Karte: Wissen, Spanne und Irrtum, Fernglas, Lernen, Speichern, Tempo.</summary>
public static class KarteTests
{
    private static readonly Dictionary<(string, int), WeltAmBerg> Welten = new();
    private static WeltAmBerg Welt(string gegend, int jahr = 1970)
    {
        if (!Welten.TryGetValue((gegend, jahr), out var w)) Welten[(gegend, jahr)] = w = new WeltAmBerg(JahrTests.Daten, Probenhilfe.Gelaende(gegend), jahr, 5);
        return w;
    }
    private static int Ort_(Gelaende g, string name) => g.Orte.First(o => o.Name.StartsWith(name) && o.Feld >= 0).Feld;

    [Pruefung("gegend")]
    public static void Die_Szene_kennt_Wege_und_Routen_des_Jahres_und_sonst_nichts()
    {
        var g = Probenhilfe.Gelaende(Ort.Yosemite);
        var w = Welt(Ort.Yosemite, 1963);
        var k = w.Karte(1);
        var bekannt = g.Routen.Where(r => w.Jahr.Kennt(r.Nr)).SelectMany(r => r.Felder).ToHashSet();
        var versuch = g.Routen.Where(r => w.Jahr.Routen[r.Nr] == Routenstand.Versuch).SelectMany(r => r.Felder).ToHashSet();
        for (int f = 0; f < g.N; f++) if (g.Art[f] == Gelaende.Wanderweg) bekannt.Add(f);      // Wege der Landkarte kennt jeder (P335)
        for (int f = 0; f < g.N; f++)
        {
            var soll = bekannt.Contains(f) ? Wissensstufe.ZiemlichSicher : versuch.Contains(f) ? Wissensstufe.Unsicher : Wissensstufe.Grau;
            if (k.Schwierigkeit(f) != soll || k.Gefahr(f) != soll) throw new PruefungFehlt($"Feld {f} ist {k.Schwierigkeit(f)} statt {soll}");
        }
        int neu = g.Route("ROUTE_EL_CAPITAN_THE_SHIELD")?.Felder.Count(k.Grau) ?? 0;
        Ist.Wahr(neu > 0, "den Shield (1972) kennt 1963 niemand");
        Ist.Wahr(Welt(Ort.Yosemite, 1980).Karte(1).Schwierigkeit(g.Route("ROUTE_EL_CAPITAN_THE_SHIELD")!.Felder[^1]) == Wissensstufe.ZiemlichSicher, "1980 schon");
    }

    [Pruefung]
    public static void Spanne_wie_in_der_Tabelle_und_Irrtum_bleibt_gleich()
    {
        var w = Welt(Ort.Yosemite);
        var r = w.Regeln;
        double[] Rund(IEnumerable<double> x) => x.Select(v => Math.Round(v, 1, MidpointRounding.AwayFromZero)).ToArray();
        Ist.Folge(new[] { 1.7, 1.5, 1.3, 1.1 }, Rund(new[] { 3, 5, 8, 10 }.Select(o => r.Spanne(1, o))), "Schwierigkeit vom Bild (P221)");
        Ist.Folge(new[] { 2.5, 2, 1.5, 1 }, Rund(new[] { 3, 5, 8, 10 }.Select(o => r.SpanneHaeufigkeit(1, o))), "Häufigkeit vom Bild (P221)");
        Ist.Folge(new[] { .33, .44, .59, .67 }, new[] { 3, 5, 8, 10 }.Select(o => Math.Round(r.GefahrVomBild * r.Erkennt(o), 2)).ToArray(), "Gefahren erkennen auf dem Bild (P221)");
        Ist.Wahr(r.Spanne(2, 1) == .5 && r.Spanne(2, 10) == .5 && r.Spanne(3, 1) == 0, "Fernglas ein halber Punkt, bekannt genau");

        var g = w.Gelaende;
        var b = new EigeneKarte(g.Berg, "wer");
        var felder = Enumerable.Range(0, g.N).Where(f => g.Art[f] == Gelaende.Klettern && g.Fels[f] is >= 3 and <= 5).Take(4000).ToArray();
        b.Lerne(felder, 1);
        double[] s1 = new double[g.N], s2 = new double[g.N], h = new double[g.N];
        var wer = new Blick(Orientierung: 5);
        b.Schaetze(wer, r, 0, s1, h, w.Feldschaetzung);
        b.Lerne(new[] { felder[^1] + 1 }, 2);                    // etwas anderes dazugelernt
        b.Schaetze(wer, r, 0, s2, h, w.Feldschaetzung);
        double weit = 0;
        foreach (int f in felder) { Ist.Gleich(s1[f], s2[f], "sein Irrtum an einer Stelle bleibt gleich"); weit = Math.Max(weit, Math.Abs(s1[f] - g.Fels[f])); }
        Ist.Wahr(weit is > 1.4 and <= 1.5, $"höchstens 1,5 daneben, gefunden {weit:0.00}");
        b.Schaetze(wer with { Zuege = Zug.Pessimistisch }, r, 0, s2, h, w.Feldschaetzung);
        Ist.Wahr(Math.Abs(felder.Average(f => s2[f] - s1[f]) - .75) < .02, "Pessimisten schätzen um die halbe Spanne schwerer");
        var a = b.Anzeige(felder[0], wer, r, s1);
        Ist.Wahr(a.Stufe == Wissensstufe.Unsicher && a.Bis - a.Von == 3 && a.Von >= 1 && a.Bis <= 10, "vom Bild eine Spanne von 3 Punkten, etwa 4 bis 7");
        b.Lerne(felder, 2);
        b.Schaetze(wer, r, 0, s1, h, w.Feldschaetzung);
        a = b.Anzeige(felder[0], wer, r, s1);
        Ist.Wahr(a.Stufe == Wissensstufe.ZiemlichSicher && a.Bis - a.Von == 1, "mit dem Fernglas eine Spanne von einem Punkt");
        b.Geklettert(felder);
        b.Schaetze(wer, r, 0, s1, h, w.Feldschaetzung);
        a = b.Anzeige(felder[0], wer, r, s1);
        Ist.Wahr(a.Von == a.Bis && a.Von == g.Fels[felder[0]], "selbst geklettert eine Zahl, und die stimmt");
    }

    [Pruefung]
    public static void Fernglas_zeigt_nur_was_man_sieht_und_erkennt_Gefahren_nach_Koennen()
    {
        var w = Welt(Ort.Eiger);
        var g = w.Gelaende;
        int platz = Ort_(g, "Kleine Scheidegg");
        var sicht = w.Sicht.Sichtbar(w.Sicht.AugenAuf(platz)).ToDictionary(x => x.Feld, x => x.Entfernung);
        var nordwand = g.Route("ROUTE_EIGER_NORTH_FACE_HECKMAIR_ROUTE_1938_ROUTE")!;
        Ist.Wahr(nordwand.Felder.Count(sicht.ContainsKey) > nordwand.Felder.Length * .5, $"von der Kleinen Scheidegg sieht man die Eiger-Nordwand ({nordwand.Felder.Count(sicht.ContainsKey)} von {nordwand.Felder.Length} Feldern)");
        Ist.Wahr(sicht.Values.All(e => e <= 5000), "höchstens 5 km");
        var sued = g.Orte.First(o => o.Name.StartsWith("Station Eismeer"));
        Ist.Wahr(!sicht.ContainsKey(sued.Feld), "die Südseite nicht");

        foreach (var (risiko, soll) in new[] { (3, 1 / 3.0), (5, 4 / 9.0), (10, 2 / 3.0) })
        {
            int stein = 0, erkannt = 0;
            for (int n = 0; n < 12; n++)
            {
                var k = new EigeneKarte(g.Berg, $"test|{n}");
                Ist.Gleich(0, w.Lernen.Fernglas(k, new Blick(Risiko: risiko), platz, 1, false), "bei Nacht und Nebel nichts");
                Ist.Gleich(sicht.Count, w.Lernen.Fernglas(k, new Blick(Risiko: risiko), platz, 1, true), "Zahl der Felder");
                foreach (var (f, e) in sicht)
                {
                    if (k.Schwierigkeit(f) != Wissensstufe.ZiemlichSicher) throw new PruefungFehlt("gesehen heißt ziemlich sicher");
                    if (e > Lernen.Nah && g.StufeStein[f] > 0) { stein++; if ((k.Uebersehen(f) & Gefahrenart.Steinschlag) == 0) erkannt++; }
                }
            }
            Ist.Wahr(Math.Abs(erkannt / (double)stein - soll) < .02, $"mit Risikoeinschätzung {risiko} erkennt er {erkannt / (double)stein:0.00} statt {soll:0.00}");
        }
        // Lawinen erkennt man als ganzen Hang oder gar nicht
        var einer = new EigeneKarte(g.Berg, "hang");
        w.Lernen.Fernglas(einer, new Blick(), platz, 1, true);
        foreach (var hang in sicht.Where(x => x.Value > Lernen.Nah && g.LawinenHang[x.Key] > 0 && g.StufeLawine[x.Key] > 0).GroupBy(x => g.LawinenHang[x.Key]))
            Ist.Gleich(1, hang.Select(x => einer.Uebersehen(x.Key) & Gefahrenart.Lawine).Distinct().Count(), "ein Hang, ein Wurf");
        // Was er übersieht, hält er für sicherer, als es ist
        double[] s = new double[g.N], h1 = new double[g.N], h2 = new double[g.N];
        var alles = new EigeneKarte(g.Berg, "hang"); alles.Lerne(sicht.Keys, 2);
        einer.Schaetze(new Blick(), w.Regeln, 0, s, h1, w.Feldschaetzung); alles.Schaetze(new Blick(), w.Regeln, 0, s, h2, w.Feldschaetzung);
        Ist.Wahr(sicht.Keys.All(f => h1[f] <= h2[f]) && sicht.Keys.Any(f => h1[f] < h2[f] - 1), "übersehene Gefahr zählt nicht");
    }

    [Pruefung]
    public static void Nebenbei_lernt_der_Sucher_mehr_und_ein_Wurf_gilt_die_ganze_Tour()
    {
        var w = Welt(Ort.Yosemite);
        var g = w.Gelaende;
        int hier = Ort_(g, "Ausstieg der Nose");
        var fern = w.Sicht.Sichtbar(w.Sicht.AugenAuf(hier));
        foreach (var (n, soll) in new[] { (Neugier.Sucher, 2 / 3.0), (Neugier.MagNeueRouten, 1 / 3.0), (Neugier.Andere, 0.0) })
        {
            int zahl = 0;
            for (int i = 0; i < 10; i++)
            {
                var k = new EigeneKarte(g.Berg, $"nebenbei|{i}");
                w.Lernen.Vorbeigehen(k, new Blick(Neugier: n), hier, "tour1", 3, true);
                int a = fern.Count(x => !k.Grau(x.Feld));
                w.Lernen.Vorbeigehen(k, new Blick(Neugier: n), hier, "tour1", 4, true);
                Ist.Gleich(a, fern.Count(x => !k.Grau(x.Feld)), "auf derselben Tour kommt von derselben Stelle nichts dazu");
                zahl += a;
            }
            Ist.Wahr(Math.Abs(zahl / (10.0 * fern.Count) - soll) < .02, $"{n}: {zahl / (10.0 * fern.Count):0.00} statt {soll:0.00}");
        }
        var nacht = new EigeneKarte(g.Berg, "nacht");
        w.Lernen.Vorbeigehen(nacht, new Blick(Neugier: Neugier.Sucher, Risiko: 10), hier, "tour1", 3, false);
        Ist.Wahr(Enumerable.Range(0, g.N).All(f => nacht.Schwierigkeit(f) == 0 && (nacht.Gefahr(f) == 0 || Math.Sqrt(Math.Pow(g.X[f] - g.X[hier], 2) + Math.Pow(g.Y[f] - g.Y[hier], 2)) <= 300)), "bei schlechter Sicht nur, was nah ist");
        var glas = new EigeneKarte(g.Berg, "nebenbei|0");
        w.Lernen.Vorbeigehen(glas, new Blick(Neugier: Neugier.Sucher), hier, "tour1", 3, true, fernglas: true);
        Ist.Wahr(fern.Where(x => !glas.Grau(x.Feld)).All(x => glas.Schwierigkeit(x.Feld) == Wissensstufe.ZiemlichSicher), "Sucher mit Fernglas sind sich ziemlich sicher");
    }

    [Pruefung]
    public static void Klettern_Zuschauen_Bilder_und_Erzaehlen()
    {
        var w = Welt(Ort.Yosemite);
        var g = w.Gelaende;
        var nose = g.Route("ROUTE_EL_CAPITAN_THE_NOSE")!;
        var k = new EigeneKarte(g.Berg, "k");
        w.Lernen.Geklettert(k, new Blick(Risiko: 10), nose.Felder, "t|1");
        foreach (int f in nose.Felder)
        {
            Ist.Gleich(Wissensstufe.Bekannt, k.Schwierigkeit(f), "selbst geklettert ist bekannt");
            Ist.Gleich(Gefahrenart.Keine, k.Uebersehen(f), "mit Risikoeinschätzung 10 entgeht ihm aus der Nähe nichts");
            Ist.Wahr(k.Gefahr(f) == Wissensstufe.ZiemlichSicher, "wie oft etwas kommt, weiß er davon noch nicht");
            foreach (int n in g.Nachbarn(f)) Ist.Gleich(Wissensstufe.Bekannt, k.Schwierigkeit(n), "direkt daneben auch");
        }
        var zweiter = new EigeneKarte(g.Berg, "z");
        zweiter.ErzaehltVon(k);
        Ist.Wahr(nose.Felder.All(f => zweiter.Schwierigkeit(f) == Wissensstufe.ZiemlichSicher && zweiter.KenntGriffe(f) && zweiter.Gefahr(f) == Wissensstufe.Unsicher), "erzählt ist eine Stufe schlechter, und die Griffe kennt er von dem, der oben war");

        // Zuschauen: erst 2, nach 2 Tagen 1, nach 14 Tagen 0 Stufen daneben, danach ist auch das Übersehene klar
        int platz = Ort_(g, "Camp 4");
        var z = new EigeneKarte(g.Berg, "zu");
        w.Lernen.Fernglas(z, new Blick(Risiko: 3), platz, 1, true);
        var steine = w.Sicht.Sichtbar(w.Sicht.AugenAuf(platz)).Where(x => g.StufeStein[x.Feld] > 0).Select(x => x.Feld).ToArray();
        Ist.Wahr(steine.Length > 20 && steine.Any(f => z.Uebersehen(f) != 0), "vom Camp 4 aus sieht man Steinschlag, und einiges übersieht er");
        w.Lernen.Zuschauen(z, platz, 13, true);
        Ist.Wahr(steine.All(f => z.Gefahr(f) == Wissensstufe.ZiemlichSicher), "nach 13 Tagen noch nicht genau");
        w.Lernen.Zuschauen(z, platz, 1, true);
        Ist.Wahr(steine.All(f => z.Gefahr(f) == Wissensstufe.Bekannt && z.Uebersehen(f) == 0) && z.Zugeschaut(platz) == 14, "nach 14 Tagen weiß er es");
        Ist.Wahr(steine.All(f => z.Schwierigkeit(f) != Wissensstufe.Bekannt), "die Schwierigkeit lernt man davon nicht");

        // Bilder: je Bergseite, so wie man sie vom besten Platz sieht
        var rs = w.Routensicht;
        var seiten = rs.GibtBild(w.Jahr.AnteilBilder(nose.Ziel));
        Ist.Wahr(seiten.Count > 0 && seiten.Count < rs.Reihe.Length, "1970 gibt es nicht von jeder Seite ein Bild");
        var bild = new EigeneKarte(g.Berg, "b");
        var felder = rs.BildFelder(seiten[0]);
        var zeigt = rs.Bild(seiten[0]);
        Ist.Wahr(Enumerable.Range(0, zeigt.Length).Where(i => zeigt[i]).All(i => felder.Contains(rs.Felder[i])), "das ganze Bild enthält alles, was die Probe mit Python von den Routen darauf sieht");
        w.Lernen.Bild(bild, new Blick(), felder, "s");
        Ist.Wahr(felder.All(f => bild.Schwierigkeit(f) == Wissensstufe.Unsicher), "vom Bild ist alles unsicher");
        var freund = rs.VonRoute(nose.Nr);
        Ist.Wahr(freund.Count > 100, "ein Freund, der auf der Nose war, hat Bilder von allem, was man dort sieht");
        // Schweres ohne sichtbaren Riss schätzt er nach Steilheit und Form (P224)
        int glatt = felder.First(f => g.Art[f] == Gelaende.Klettern && g.Fels[f] >= 8 && !bild.KenntGriffe(f));
        Ist.Wahr(w.Feldschaetzung.Mitte(glatt, Sehweise.Bild) != g.Fels[glatt] || g.Steil[glatt] > 80, "ob da Griffe sind, sieht er von hier nicht");
    }

    [Pruefung]
    public static void Nach_einem_Abgang_haelt_er_die_Stelle_eine_Zeit_lang_fuer_gefaehrlicher()
    {
        var w = Welt(Ort.Yosemite);
        var k = new EigeneKarte(w.Gelaende.Berg, "abgang");
        double[] s = new double[w.Gelaende.N], g = new double[w.Gelaende.N];
        double Gef(int tag) { k.Schaetze(new Blick(), w.Regeln, tag, s, g); return g[100]; }
        k.Lerne(new[] { 100 }, 2);
        double vorher = Gef(10);
        k.Passiert(new[] { 100 }, 10, Abgang.Steinschlag, w.Regeln);
        Ist.Wahr(Math.Abs(Gef(24) - Math.Min(10, vorher + 2)) < 1e-9 && Gef(25) == vorher, "nach Steinschlag zwei Stufen, zwei Wochen lang");
        k.Passiert(new[] { 100 }, 10, Abgang.Serac, w.Regeln);
        Ist.Wahr(Math.Abs(Gef(2000) - Math.Min(10, vorher + 3)) < 1e-9, "nach einem Serac drei Stufen, für immer");
    }

    [Pruefung]
    public static void Speichern_und_Laden_ergibt_dieselbe_Karte_und_bleibt_klein()
    {
        using var kern = new Spielkern(Ort.Wurzel(), 77);
        kern.Starte();
        kern.Betrete(Ort.Yosemite);
        var w = kern.BaueWelt(1975);
        var g = w.Gelaende;
        int platz = Ort_(g, "Camp 4");
        Ist.Wahr(w.Karte(1).Speichern().Count == 1, "wer nur weiß, was alle wissen, braucht im Spielstand nichts außer seiner Kennung");
        var z = new Zufall(1);
        for (int nr = 1; nr <= 12; nr++)
        {
            var k = w.Karte(nr);
            var b = new Blick(Risiko: 3 + nr % 6, Neugier: (Neugier)(nr % 3));
            w.Lernen.Fernglas(k, b, platz, 1, true);
            for (int i = 0; i < 20; i++) { var r = g.Routen[(int)z.RandInt(0, g.Routen.Count - 1)]; w.Lernen.Geklettert(k, b, r.Felder, $"t|{i}"); w.Lernen.Vorbeigehen(k, b, r.Felder[r.Felder.Length / 2], "t", i, true); }
            w.Lernen.Zuschauen(k, platz, nr, true);
            k.Erfaehrt(Wegsuche.Lager(platz), Wegsuche.Steht, 3, "Funk", platz);
            k.Passiert(new[] { 10, 11, 12 }, 4, Abgang.Lawine, w.Regeln);
            k.Abgesucht.Add(7);
        }
        string pfad = Path.Combine(Path.GetTempPath(), "mm_welt_" + Guid.NewGuid().ToString("N")[..8] + ".json");
        try
        {
            SpielstandDatei.Speichern(pfad, kern.Speicherstand());
            double kb = new FileInfo(pfad).Length / 1024.0;
            using var neu = new Spielkern(Ort.Wurzel(), 1);
            neu.Starte();
            neu.Uebernehme(SpielstandDatei.Laden(pfad).Spielstand);
            var v = neu.Welt!;
            Ist.Wahr(v.Jahr.Jahr == 1975 && v.Gelaende.Ordner == Ort.Yosemite && v.Wetter.Saat == w.Wetter.Saat, "Jahr, Gegend und Welt");
            double[] s1 = new double[g.N], g1 = new double[g.N], s2 = new double[g.N], g2 = new double[g.N];
            for (int nr = 1; nr <= 12; nr++)
            {
                w.Karte(nr).Schaetze(new Blick(), w.Regeln, 5, s1, g1, w.Feldschaetzung);
                v.Karte(nr).Schaetze(new Blick(), v.Regeln, 5, s2, g2, v.Feldschaetzung);
                Ist.Wahr(s1.AsSpan().SequenceEqual(s2) && g1.AsSpan().SequenceEqual(g2), $"Kletterer {nr} schätzt nach dem Laden genauso");
                Ist.Gleich(w.Karte(nr).Speichern().ToJsonString(), v.Karte(nr).Speichern().ToJsonString(), "nochmal gespeichert dasselbe");
                Ist.Wahr(v.Karte(nr).Zugeschaut(platz) == nr && v.Karte(nr).Abgesucht.Contains(7) && v.Karte(nr).Staende[Wegsuche.Lager(platz)].Von == "Funk", "Stände, Suche und Zuschauen");
            }
            Console.WriteLine($"       Spielstand mit zwölf Kletterern, die viel gesehen haben: {kb:0} KB, je Feld und Kletterer {kb * 1024 / 12 / g.N:0.00} Byte");
            Ist.Wahr(kb * 1024 / 12 / g.N < .5, "der Spielstand bleibt klein");
            var o = kern.Speicherstand().Stand;
            o["welt"]!["felder"] = 5;
            var kaputt = kern.Speicherstand().Stand;
            kaputt["welt"]!["karten"]!["3"]!["felder"] = "kein Wissen";
            Ist.Gleich("spielstand.kaputt", Ist.Wirft<SpielstandException>(() => neu.Uebernehme(Spielstand.Von(new Zufall(1), kaputt)), "kaputtes Wissen").Schluessel, "kaputter Stand wird gemeldet");
            Ist.Gleich("welt.karte_passt_nicht", Ist.Wirft<SpielstandException>(() => neu.Uebernehme(Spielstand.Von(new Zufall(1), o)), "andere Karte").Schluessel, "geänderte Karte wird gemeldet");
        }
        finally { File.Delete(pfad); }
    }

    [Pruefung("gegend")]
    public static void Welt_bauen_dauert_nicht_lang()
    {
        foreach (string o in new[] { Ort.Yosemite, Ort.Eiger })
        {
            var g = Probenhilfe.Gelaende(o);
            var u = Stopwatch.StartNew();
            var w = new WeltAmBerg(JahrTests.Daten, g, 1990, 3);
            Console.WriteLine($"       Welt {g.Name} bauen {u.Elapsed.TotalSeconds:0.00} s");
            u.Restart();
            var rs = w.Routensicht;
            double sicht = u.Elapsed.TotalSeconds;
            u.Restart();
            var v = new Vorrat(rs, w.Jahr.AnteilBilder(g.Routen[0].Ziel), w.Regeln);
            Console.WriteLine($"       Sicht von {rs.Routen.Length} Routen auf {rs.Felder.Length} Felder {sicht:0.00} s, Vorrat {u.Elapsed.TotalSeconds:0.00} s, {rs.Reihe.Length} Bergseiten");
            Ist.Wahr(v.Offen.All(x => x is >= 0 and <= 1), "Anteile");
        }
    }

    [Pruefung]
    public static void Planen_und_Lernen_am_Eiger_schnell_genug_und_ohne_Dateien()
    {
        var w = Welt(Ort.Eiger, 1970);
        var g = w.Gelaende;
        int unten = Ort_(g, "Station Eigergletscher"), oben = g.Orte.First(o => o.Name == "Eiger" && o.Art == "gipfel").Feld;
        var leute = Enumerable.Range(1, 6).Select(n => (Nr: n, Blick: new Blick(Fels: 5 + n % 4, Eis: 5 + n % 3, Risiko: 4 + n, Neugier: (Neugier)(n % 3), Zuege: n == 2 ? Zug.Vorsichtig : n == 3 ? Zug.Abenteuerlustig : Zug.Keiner))).ToArray();
        void Messe(string was, double grenze, Action tun)
        {
            GelaendeTests.OhneDateien(was, tun);
            var u = Stopwatch.StartNew(); tun(); double t = u.Elapsed.TotalSeconds;
            Console.WriteLine($"       {was}: {t:0.000} s (Grenze {grenze} s)");
            Ist.Wahr(t <= grenze, $"{was} dauert {t:0.00} s");
        }
        foreach (var (nr, b) in leute) w.Lernen.Fernglas(w.Karte(nr), b, unten, 1, true);
        var linien = w.Wegsuche.Wege(w.Karte(1), leute[0].Blick, unten, oben);
        Ist.Wahr(linien.Count > 0 && linien[0].Felder[0] == unten && linien[0].Felder[^1] == oben, "ein Weg von der Station Eigergletscher zum Gipfel");
        Console.WriteLine("       " + string.Join(" | ", linien.Select(l => $"{l.Felder.Length} Felder, {l.Stunden:0.0} h, schwerste {l.Schwerste:0.0}, grau {100 * l.Grau:0} %, {(l.Geht ? "geht" : "zu viel unbekannt")}")));
        Messe("drei Linien auf den Eiger vorschlagen", Grenzen.SzeneSekunden, () => w.Wegsuche.Wege(w.Karte(1), leute[0].Blick, unten, oben));
        var plan = linien[0].Felder;
        Messe("sechs Leute überlegen unterwegs weiter, Umweg oder zurück", Grenzen.SzeneSekunden, () => { foreach (var (nr, b) in leute) w.Wegsuche.Unterwegs(w.Karte(nr), b, plan[plan.Length / 2], oben, unten, plan[(plan.Length / 2)..], x => x * .001, 5); });
        int tag = 10;
        Messe("sechs Leute lernen nebenbei nach einem Abschnitt", Grenzen.SzeneSekunden, () => { tag++; foreach (var (nr, b) in leute) w.Lernen.Vorbeigehen(w.Karte(nr), b, plan[plan.Length / 2], "tour" + tag, tag, true); });
        Messe("einer schaut mit dem Fernglas", Grenzen.KlickSekunden, () => w.Lernen.Fernglas(w.Karte(1), leute[0].Blick, unten, tag, true));
        Messe("alle Karten für die Anzeige schätzen", Grenzen.SzeneSekunden, () => { foreach (var (nr, b) in leute) w.Wegsuche.Lies(w.Karte(nr), b, tag); });
    }
}
