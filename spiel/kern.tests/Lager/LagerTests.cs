using System.Diagnostics;
using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Welt;
using MountainMaster.Tests.Welt;
using static MountainMaster.Tests.KoerperHilfe;

namespace MountainMaster.Tests;

/// <summary>S3.6: Zelt, Biwak, Hängematte, Lager bauen und im Sturm verlieren, was wo liegt, Planer und Packliste. Feste Lagen wie im Konzept.</summary>
public static class LagerTests
{
    private static Lagerregeln L => KletterHilfe.Kern.Lagerregeln;
    private static Lagerplaner P => KletterHilfe.Kern.Lagerplaner;

    private static WeltAmBerg Welt(int jahr, long saat, string gegend = Ort.Eiger) => new(JahrTests.Daten, Probenhilfe.Gelaende(gegend), jahr, saat);
    private static Lagerbuch Buch(WeltAmBerg w) => new(w, L, .04);

    // ---- Bauen und schlafen --------------------------------------------------------------------------------------------------------------------

    [Pruefung]
    public static void Wo_man_was_aufbauen_kann()
    {
        List<Bauplatz> M(int lager, double steil, bool firn = false, bool eis = false, bool fels = false, int risse = 1, double schnee = 0) => L.Moeglich(lager, steil, firn, eis, fels, risse, schnee);
        Bauplatz? Hat(List<Bauplatz> l, Unterkunft u) => l.Any(x => x.Was == u) ? l.First(x => x.Was == u) : null;
        Ist.Wahr(Hat(M(3, 5, true), Unterkunft.Zelt) is { Mehrere: true, Stufe: false, Stunden: 1 }, "guter Platz auf Firn, mehrere Zelte, 1 Stunde"); Ist.Wahr(Hat(M(2, 10, true), Unterkunft.Zelt) is { Mehrere: false, Stufe: false }, "enger Platz, ein kleines Zelt");
        Ist.Wahr(Hat(M(0, 45, true), Unterkunft.Zelt) is { Stufe: true, Stunden: 2.5 }, "im steilen Schnee gräbt man eine Stufe, 2,5 Stunden"); Ist.Wahr(Hat(M(0, 50, eis: true), Unterkunft.Zelt) is { Stufe: true, Stunden: 4 }, "im steilen Eis 4 Stunden"); Ist.Wahr(Hat(M(1, 40, fels: true), Unterkunft.Zelt) is null, "auf einer schrägen Platte geht kein Zelt");
        Ist.Wahr(Hat(M(0, 45, true), Unterkunft.Schneehoehle) is not null && Hat(M(0, 45, eis: true), Unterkunft.Schneehoehle) is null, "Schneehöhle nur mit genug Schnee");
        Ist.Wahr(Hat(M(0, 59, fels: true), Unterkunft.Haengematte) is null && Hat(M(0, 60, fels: true), Unterkunft.Haengematte) is { Stunden: .5, Bohrhaken: 0 }, "Hängematte ab 60 Grad, 30 Minuten"); Ist.Wahr(Hat(M(0, 69, fels: true), Unterkunft.Portaledge) is null && Hat(M(0, 70, fels: true), Unterkunft.Portaledge) is { Stunden: 1 }, "Portaledge ab 70 Grad, 1 Stunde");
        var glatt = Hat(M(0, 80, fels: true, risse: 3), Unterkunft.Haengematte)!.Value; Ist.Gleich(2, glatt.Bohrhaken, "wo keine Haken halten, zwei Bohrhaken"); Nah(.5 + 80 / 60.0, glatt.Stunden, .001, "je 40 Minuten"); Ist.Gleich(0, L.Moeglich(0, 80, false, false, true, 3, 0, true).First(x => x.Was == Unterkunft.Haengematte).Bohrhaken, "sie bleiben stecken und helfen allen danach");
        Ist.Wahr(Hat(M(0, 45, fels: true), Unterkunft.Biwaksack) is { Liegen: false } && Hat(M(1, 45, fels: true), Unterkunft.Biwaksack) is { Liegen: true }, "Biwaksack überall, liegen ab ein paar flachen Metern");
        var zelt = Hat(M(3, 5, true), Unterkunft.Zelt)!.Value; Nah(1.5, L.Baustunden(zelt, 2, 7100, false), 1e-9, "über 7.000 m anderthalbmal"); Nah(1.5, L.Baustunden(zelt, 2, 7100, true), 1e-9, "im Sturm auch, aber nicht doppelt"); Nah(2, L.Baustunden(zelt, 1, 5000, false), 1e-9, "allein doppelt so lang"); Nah(.5, L.Baustunden(zelt, 2, 5000, false, 5, true), 1e-9, "flachgelegt steht es halb so schnell");
        foreach (var (u, h) in new[] { (2, 5), (5, 3), (8, 2) }) Nah(h, L.Baustunden(Hat(M(0, 45, true), Unterkunft.Schneehoehle)!.Value, 1, 5000, false, u), 1e-9, $"Schneehöhle mit Überleben {u}");
        Ist.Gleich(40, L.Huettenplaetze(null, false, false), "Hütte ohne Angabe"); Ist.Gleich(10, L.Huettenplaetze(null, true, false), "Biwakschachtel"); Ist.Gleich(10, L.Huettenplaetze(120, false, true), "im Winter nur der kleine Raum");
    }

    [Pruefung]
    public static void Eine_Schneehoehle_kann_misslingen()
    {
        var hoehle = new Bauplatz(Unterkunft.Schneehoehle, 3); var r = new Zufall(5); const int n = 20000;
        foreach (var (u, chance, stunden) in new[] { (1, .6, 5.0), (2, .6, 5), (3, .6 + .25 / 3, 5 - 2 / 3.0), (5, .85, 3), (6, .9, 3 - 1 / 3.0), (8, 1, 2), (10, 1, 2) })
        {
            Nah(chance, L.SchneehoehleKlappt(u), 1e-9, $"Chance mit Überleben {u}"); int steht = 0;
            for (int i = 0; i < n; i++) { var (h, ok) = L.Baue(hoehle, 2, 5000, false, u, r); if (ok) steht++; Nah(stunden, h, 1e-9, ok ? "Zeit" : "misslungen, die Zeit ist trotzdem weg"); }
            Nah(chance, steht / (double)n, chance < 1 ? .012 : 0, $"gewürfelt mit Überleben {u}");
        }
        // Alles andere steht immer und verbraucht keinen Wurf
        var (a, b) = (new Zufall(9), new Zufall(9)); foreach (var u in Enum.GetValues<Unterkunft>().Where(x => x != Unterkunft.Schneehoehle)) Ist.Wahr(L.Baue(new Bauplatz(u, 1), 2, 5000, true, 1, a).Steht, $"{u} steht immer"); Ist.Gleich(b.Random(), a.Random(), "kein Wurf verbraucht");
        Ist.Wahr(KletterHilfe.Kern.Texte.Schluessel.Contains(Lagertexte.SchneehoehleMisslungen), "Text dazu");
    }

    [Pruefung]
    public static void Eine_Nacht_in_der_Wand()
    {
        (double Energie, double Frost) Nacht(Unterkunft u, bool sack = true, Schlafsack s = Schlafsack.Gut, bool sturm = false, Geraetezustand z = Geraetezustand.Gut, bool kunst = false)
        {
            var (platz, nass) = L.Nacht(u, sack, s, sturm, false, z, kunstfaser: kunst); var k = Neu(5, ("energie", 40));
            Regeln.Schlafe(k, 8, platz, Luft(3000, sturm ? -35 : -5, nass: nass), new Zufall(1)); return (k.Energie - 40, k.FrostFuesse);
        }
        foreach (var (u, e) in new[] { (Unterkunft.ImSeil, 10), (Unterkunft.Biwaksack, 25), (Unterkunft.OhneSchutz, 25), (Unterkunft.Windmauer, 30), (Unterkunft.Haengematte, 30), (Unterkunft.Portaledge, 40), (Unterkunft.PortaledgeSturm, 40), (Unterkunft.Schneehoehle, 40), (Unterkunft.Zelt, 40), (Unterkunft.Huette, 60) }) Nah(e, Nacht(u).Energie, 1e-9, $"Energie, {u}");
        Nah(20, Nacht(Unterkunft.Haengematte, z: Geraetezustand.Angeschlagen).Energie, 1e-9, "angeschlagen 10 weniger"); Nah(30, Nacht(Unterkunft.Zelt, z: Geraetezustand.Kaputt).Energie, 1e-9, "die Reste zählen wie eine Windmauer"); Nah(20, Nacht(Unterkunft.Zelt, s: Schlafsack.Keiner).Energie, 1e-9, "ohne Schlafsack nur die Hälfte");
        double matte = Nacht(Unterkunft.Haengematte, sturm: true).Frost, sack = Nacht(Unterkunft.Biwaksack, sturm: true).Frost, offen = Nacht(Unterkunft.OhneSchutz, false, sturm: true).Frost;
        Nah(48, sack, 1e-9, "Biwaksack im Sturm, eine Zeile wärmer"); Nah(96, matte, 1e-9, "in der Hängematte völlig durchnässt, die Kälte zählt doppelt"); Nah(72, offen, 1e-9, "ohne Schutz"); Nah(0, Nacht(Unterkunft.PortaledgeSturm, sturm: true).Frost, 1e-9, "das Sturmzelt schützt wie ein Zelt"); Nah(48, Nacht(Unterkunft.Haengematte, sturm: true, kunst: true).Frost, 1e-9, "Kunstfaser macht Nässe nichts aus");
        Nah(72, Nacht(Unterkunft.Biwaksack, sturm: true, z: Geraetezustand.Angeschlagen).Frost, 1e-9, "ein angeschlagener Biwaksack hilft im Sturm nicht"); Nah(48, Nacht(Unterkunft.Zelt, sturm: true, z: Geraetezustand.Kaputt).Frost, 1e-9, "die Reste vom Zelt wie ein Biwaksack");
        var voll = L.Nacht(Unterkunft.Huette, false, Schlafsack.Gut, false, false, huetteVoll: true).Platz; Nah(40, Regeln.NachtBringt(Neu(5), 8, voll, Luft(3000), false), 1e-9, "auf dem Hüttenboden wie im Zelt");
    }

    [Pruefung]
    public static void Auch_ohne_Lager_zaehlt_die_Nummer_nach_dem_Laden_weiter()
    {
        // An der Nummer hängen die festen Würfe. Fängt sie wieder bei 1 an, gehen nach dem Laden andere Zelte kaputt
        Spielkern Kern() { var k = KletterHilfe.Neu(5); k.Betrete(Ort.Eiger); k.BaueWelt(1966, 5); return k; }
        var tag = new DateOnly(1966, 1, 10); var kern = Kern(); var g = kern.Gelaende!; var plaetze = Enumerable.Range(0, g.N).Where(f => g.Lager[f] >= 2 && g.Z[f] > 3000).Take(50).ToArray();
        for (int i = 0; i < 3; i++) kern.Lagerbuch.BaueAb(kern.Lagerbuch.Baue(plaetze[i], 1, tag, 2), tag.AddDays(1)); Ist.Gleich(0, kern.Lagerbuch.Alle.Count, "alle abgebaut");
        var geladen = Kern(); geladen.Uebernehme(Spielstand.Von(kern.Wuerfel, JsonNode.Parse(kern.Speicherstand().Stand.ToJsonString())!.AsObject()));
        foreach (var k in new[] { kern, geladen }) { foreach (int f in plaetze) k.Lagerbuch.Baue(f, 1, tag.AddDays(2), 3); k.Lagerbuch.HoleNach(tag.AddDays(42)); }
        Ist.Gleich(kern.Lagerbuch.Speichern().ToJsonString(), geladen.Lagerbuch.Speichern().ToJsonString(), "nach dem Laden genau dieselben Schäden");
        Ist.Wahr(Kern().Speicherstand().Stand["lager"] is null, "wer nie ein Lager gebaut hat, hat auch keins im Spielstand");
    }

    [Pruefung]
    public static void Geschuetzt_ist_der_Platz_hinter_dem_Berg()
    {
        // Eine Ebene auf 3.000 m, auf einer Seite ein 100 m hoher Rücken oder ein Abbruch. In der Karte läuft y nach Süden, Zeile 0 ist also ganz im Norden
        Hoehengitter Karte(Func<int, int, double> z) { var h = new float[41 * 41]; for (int j = 0; j < 41; j++) for (int i = 0; i < 41; i++) h[j * 41 + i] = (float)z(i, j); return new Hoehengitter(25, 41, 41, h); }
        (string Name, int Grad, Func<int, int, bool> Dort)[] seiten = { ("Norden", 0, (_, j) => j < 16), ("Osten", 90, (i, _) => i > 24), ("Süden", 180, (_, j) => j > 24), ("Westen", 270, (i, _) => i < 16), ("Nordwesten", 315, (i, j) => i + j < 34), ("Südwesten", 225, (i, j) => i - j < -6) };
        foreach (var (wo, _, dort) in seiten)
            foreach (var (name, grad, _) in seiten)
            {
                double fern = Math.Abs((grad - seiten.First(s => s.Name == wo).Grad + 540) % 360 - 180);
                if (fern is > 0 and < 135) continue;       // schräg vorbei, das sagt nichts
                Ist.Gleich(fern == 0 ? Windschutz.Geschuetzt : Windschutz.Normal, L.Schutz(Karte((i, j) => dort(i, j) ? 3100 : 3000), grad, 500, 500), $"Rücken im {wo}, Wind aus {name}");
                Ist.Gleich(fern == 0 ? Windschutz.Ausgesetzt : Windschutz.Normal, L.Schutz(Karte((i, j) => dort(i, j) ? 2900 : 3000), grad, 500, 500), $"Abbruch im {wo}, Wind aus {name}");
            }
        // Und in den echten Karten: eine Wand, die nach Norden schaut, hat den Berg im Süden
        var g = Probenhilfe.Gelaende(Ort.Eiger); int gut = 0, falsch = 0;
        for (int f = 0; f < g.N; f++)
            if (g.Steil[f] is > 35 and < 60 && g.Grat[f] == 0 && g.Richtung[f] is < 5 or > 175 and < 255) { if (L.Schutz(g.Hoehen!, 180, g.X[f], g.Y[f]) == Windschutz.Geschuetzt) gut++; if (L.Schutz(g.Hoehen!, 0, g.X[f], g.Y[f]) == Windschutz.Geschuetzt) falsch++; }
        Console.WriteLine($"       Nordhänge am Eiger: bei Südwind {gut} geschützt, bei Nordwind {falsch}"); Ist.Wahr(gut > 20 * falsch, "ein Nordhang ist gegen Südwind geschützt");
    }

    // ---- Verlassene Lager ----------------------------------------------------------------------------------------------------------------------

    [Pruefung]
    public static void Verlassene_Zelte_gehen_so_schnell_kaputt_wie_im_Konzept()
    {
        // Hochlager in einer guten Zeit, rund drei Sturmtage in zwei Wochen, ohne Schnee
        (int Tage, int[] G, int[] N, int[] A)[] soll = { (7, new[] { 90, 10, 0 }, new[] { 76, 21, 3 }, new[] { 54, 35, 11 }), (28, new[] { 46, 39, 15 }, new[] { 32, 38, 31 }, new[] { 8, 22, 70 }), (56, new[] { 5, 32, 63 }, new[] { 5, 17, 78 }, new[] { 1, 3, 96 }) };
        var r = new Zufall(3); const int n = 20000;
        int[] Lauf(Windschutz s, int tage, bool flach = false)
        {
            var z = new int[3];
            for (int i = 0; i < n; i++) { int zu = 0; for (int t = 0; t < tage && zu < 2; t++) if (r.Random() < L.ZeltSchlechter(s, r.Random() < 3 / 14.0 ? Windstufe.Sturm : Windstufe.Leicht, 1963, flach, false)) zu++; z[zu]++; }
            return z.Select(x => (int)Math.Round(100.0 * x / n)).ToArray();
        }
        foreach (var (tage, g, no, a) in soll)
            foreach (var (s, k) in new[] { (Windschutz.Geschuetzt, g), (Windschutz.Normal, no), (Windschutz.Ausgesetzt, a) })
            {
                var x = Lauf(s, tage); Console.WriteLine($"       {s,-10} nach {tage / 7} Wochen gut, angeschlagen, kaputt {string.Join(", ", x)} % (Konzept {string.Join(", ", k)}, dort mit Schneelast)");
                if (s != Windschutz.Geschuetzt && tage < 50 || tage == 7) for (int i = 0; i < 3; i++) Nah(k[i], x[i], 8, $"{s} nach {tage} Tagen");
            }
        foreach (var (s, k) in new[] { (Windschutz.Geschuetzt, 92), (Windschutz.Normal, 81), (Windschutz.Ausgesetzt, 62) }) Nah(k, Lauf(s, 28, true)[0], 5, $"flachgelegt nach 4 Wochen noch gut, {s}");
        Nah(.35 / 5, L.ZeltSchlechter(Windschutz.Ausgesetzt, Windstufe.Sturm, 1963, false, true), 1e-9, "bewohnt ein Fünftel"); Nah(.35 / 5 * .75, L.ZeltSchlechter(Windschutz.Ausgesetzt, Windstufe.Sturm, 1963, false, true, 10), 1e-9, "mit Überleben 10 ein Viertel weniger"); Nah(.7 * .7, L.ZeltSchlechter(Windschutz.Ausgesetzt, Windstufe.Orkan, 1980, false, false), 1e-9, "ab 1980 halten sie besser"); Nah(.003, L.ZeltSchlechter(Windschutz.Ausgesetzt, Windstufe.Kraeftig, 1963, false, false), 1e-9, "jeder andere Tag");
        // K2 im Januar 2021: eine Woche Sturm an einem ausgesetzten Platz, 82 % zerstört. Das Konzept rechnet mit 35 % je Tag
        int kaputt = 0; for (int i = 0; i < n; i++) { int zu = 0; for (int t = 0; t < 7; t++) if (r.Random() < .35) zu++; if (zu >= 2) kaputt++; } Nah(77, 100.0 * kaputt / n, 6, "eine Woche Sturm wie am K2");
    }

    [Pruefung]
    public static void Mit_Ueberleben_reicht_das_Essen_laenger()
    {
        // Startwerte: mit 2 gar nicht, mit 5 um 10 %, mit 8 um 20 % länger, dazwischen gleichmäßig
        foreach (var (u, mal) in new[] { (1, 1.0), (2, 1), (3, 1 + .1 / 3), (5, 1.1), (8, 1.2), (10, 1.2) })
        {
            Nah(mal, L.ReichtMal(u), 1e-9, $"mit Überleben {u}"); Nah(20 / mal, L.Verbrauch(4, 5, 1, u), 1e-9, "so viele Rationen gehen weg"); Nah(10 / mal, L.Verbrauch(4, 5, .5, u), 1e-9, "halbe Rationen halb so viele");
            // Ein Lager mit 60 Rationen für zwei: so viele Tage werden sie satt
            var w = Welt(1966, 3); var b = Buch(w); var tag = new DateOnly(1966, 7, 1); int feld = Enumerable.Range(0, w.Gelaende.N).First(f => w.Gelaende.Lager[f] >= 2 && w.Gelaende.Z[f] > 3200); var l = b.Baue(feld, 1, tag, 1); b.LegeAb(l, new Vorraete { Rationen = 60 }, tag);
            var leute = new[] { Neu(Mensch(3, ueberleben: 1)), Neu(Mensch(3, ueberleben: u)) }; b.ZiehEin(l, tag, leute); int satt = 0; double summe = 0; for (int d = 0; d < 60; d++) { double x = b.Iss(l, tag.AddDays(d), leute, 0); summe += x; if (x >= 1 - 1e-9) satt++; }
            Nah(30 * mal, summe, 1e-6, $"mit {u} reicht es {30 * mal:0.#} Tage, der Beste zählt"); Ist.Wahr(satt >= 30 * mal - 2, "bis kurz vor dem Ende satt"); Nah(0, l.Vorrat.Rationen, 1e-9, "dann ist es leer"); Nah(0, b.Iss(l, tag.AddDays(61), leute, 0), 0, "und es gibt nichts mehr");
        }
        Nah(.5, L.RationJeTag(21, 2, 10), 0, "21 Rationen reichen zu zweit nicht bis einen Tag nach dem Ende"); Nah(1, L.RationJeTag(21, 2, 10, 5), 0, "mit Überleben 5 schon"); Nah(26, P.Rationen(2, 10, .3), 0, "Planer ohne Können"); Nah(24, P.Rationen(2, 10, .3, 5), 0, "mit Können packt er weniger ein");
    }

    [Pruefung]
    public static void Huetten_stehen_vom_Baujahr_bis_zum_Abriss()
    {
        var g = Probenhilfe.Gelaende(Ort.Eiger); var huette = g.Orte.First(o => o.Art == "huette" && o.Baujahr is not null); int b = huette.Baujahr!.Value;
        bool[] Steht(Bergort o, params int[] jahre) => jahre.Select(o.StehtIm).ToArray();
        Ist.Folge(new[] { false, true, true }, Steht(huette, b - 1, b, 2020), "ab dem Baujahr"); Ist.Folge(new[] { false, true, true, false, false }, Steht(huette with { Abriss = b + 20 }, b - 1, b, b + 20, b + 21, 2020), "im Jahr des Abrisses noch, danach weg"); Ist.Folge(new[] { true, true, false }, Steht(huette with { Baujahr = null, Abriss = 1970 }, 1963, 1970, 1971), "auch ohne Baujahr");
        // Aus der Karte bis in die Welt: dieselbe Karte, einmal mit Abriss
        string kopie = Ort.Kopie(Ort.Wurzel());
        try
        {
            string orte = Path.Combine(kopie, "massive", Ort.Yosemite, "orte.json"); var liste = JsonNode.Parse(File.ReadAllText(orte))!.AsArray(); liste[0]!["abriss"] = 1980; File.WriteAllText(orte, liste.ToJsonString());
            var karte = new Gelaende(DatenLader.LadeMassiv(kopie, Ort.Yosemite, new LadeBericht())!); Ist.Gleich((int?)1980, karte.Orte[0].Abriss, "aus der Karte gelesen"); Weltjahr Im(int jahr) => new(JahrTests.Daten, new Ausruestung(JahrTests.Daten["ausruestung"]), karte, jahr);
            Ist.Wahr(Im(1980).Steht(0) && !Im(1981).Steht(0) && Im(1981).Steht(1), "in der Welt von 1981 ist sie weg, die anderen nicht");
        }
        finally { Ort.Aufraeumen(kopie); }
    }

    [Pruefung]
    public static void Finden_und_Freilegen()
    {
        Nah(1, L.FindenJeStunde(50, 5, false, false), 0, "bis 50 cm sieht man es sofort"); Nah(1, L.FindenJeStunde(150, 5, false, false), 0, "bis 150 cm Stangen oder Stoff"); Nah(0, L.FindenJeStunde(200, 5, false, false), 0, "tiefer sucht nur, wer den Platz kennt"); Nah(.25, L.FindenJeStunde(200, 5, true, false), 1e-9, "5 % je Punkt Orientierung"); Nah(.45, L.FindenJeStunde(200, 10, true, false), 1e-9, "höchstens 45 %"); Nah(.5, L.FindenJeStunde(200, 5, true, true), 1e-9, "mit Stange doppelt so oft"); Nah(0, L.FindenJeStunde(501, 10, true, true), 0, "über 5 Meter gar nicht mehr");
        Nah(1, L.FreilegenStunden(40, 2, 2, 5000), 1e-9, "30 Minuten je Zelt"); Nah(1, L.FreilegenStunden(120, 2, 2, 5000), 1e-9, "1 Stunde"); Nah(3, L.FreilegenStunden(300, 2, 2, 5000), 1e-9, "1 Stunde je Meter"); Nah(9, L.FreilegenStunden(300, 2, 1, 7500), 1e-9, "allein doppelt, über 7.000 m anderthalbmal"); Ist.Wahr(double.IsInfinity(L.FreilegenStunden(600, 1, 4, 5000)), "über 5 Meter verloren");
        Nah(61, L.EssenHaelt(2000), 0, "Essen unten 2 Monate"); Nah(730, L.EssenHaelt(4000), 0, "ab 3.000 m 2 Jahre"); Ist.Wahr(L.EssenHaelt(5100) > 36500, "über 5.000 m nie"); Nah(1, L.RationJeTag(8, 2, 3), 0, "es reicht bis einen Tag nach dem Ende"); Nah(.5, L.RationJeTag(7, 2, 3), 0, "sonst halbe Rationen"); Nah(0, L.RationJeTag(0, 2, 3), 0, "nichts mehr da");
    }

    [Pruefung]
    public static void Ein_Lager_am_Eiger_im_echten_Wetter()
    {
        var w = Welt(1966, 5); var g = w.Gelaende; var tag = new DateOnly(1966, 2, 20);
        var plaetze = Enumerable.Range(0, g.N).Where(f => g.Lager[f] >= 2 && g.Z[f] > 3000).Take(4000).ToArray();
        var a = Buch(w); var b = Buch(w);
        Console.WriteLine("       Plätze am Eiger ab 3.000 m: " + string.Join(", ", plaetze.GroupBy(a.Schutz).OrderBy(x => x.Key).Select(x => $"{x.Key} {100 * x.Count() / plaetze.Length} %")));
        foreach (Windschutz s in Enum.GetValues<Windschutz>()) Ist.Wahr(plaetze.Any(f => a.Schutz(f) == s), $"{s} kommt vor");
        Ist.Wahr(Enumerable.Range(0, g.N).Where(f => g.Grat[f] != 0).Take(50).All(f => a.Schutz(f) == Windschutz.Ausgesetzt), "Gratfelder sind ausgesetzt");
        var probe = Enum.GetValues<Windschutz>().SelectMany(s => plaetze.Where(f => a.Schutz(f) == s).Take(4)).ToArray();
        foreach (var x in new[] { a, b }) foreach (int f in probe) { var l = x.Baue(f, 1, tag, 3); x.LegeAb(l, new Vorraete { Rationen = 20, Material = 5, Fixseile = 10, Medizin = 2, Flaschen = { 16, 7 } }, tag); }
        // Auf einmal oder Tag für Tag, dasselbe Ergebnis
        for (int d = 1; d <= 70; d++) a.HoleNach(tag.AddDays(d)); b.HoleNach(tag.AddDays(70));
        Ist.Gleich(a.Speichern().ToJsonString(), b.Speichern().ToJsonString(), "nachgeholt kommt dasselbe heraus wie Tag für Tag");
        var c = Buch(w); c.Laden(JsonNode.Parse(b.Speichern().ToJsonString())!.AsObject()); a.HoleNach(tag.AddDays(200)); c.HoleNach(tag.AddDays(200)); Ist.Gleich(a.Speichern().ToJsonString(), c.Speichern().ToJsonString(), "nach dem Laden geht es genauso weiter");
        double Kaputt(Windschutz s) => b.Alle.Where(l => b.Schutz(l.Feld) == s).SelectMany(l => l.Zelte).Average(z => (int)z);
        Console.WriteLine($"       Nach 10 Wochen Winter, Stufen schlechter im Schnitt: geschützt {Kaputt(Windschutz.Geschuetzt):0.0}, normal {Kaputt(Windschutz.Normal):0.0}, ausgesetzt {Kaputt(Windschutz.Ausgesetzt):0.0}. Schnee darauf {b.Alle.Min(l => l.SchneeCm):0} bis {b.Alle.Max(l => l.SchneeCm):0} cm");
        int sturm = Enumerable.Range(0, 70).Count(d => w.Wetter.Tag(w.Zone, 3450, tag.AddDays(d)).Any(x => x.Wind >= Windstufe.Sturm)); Console.WriteLine($"       Sturmtage in dieser Zeit: {sturm}");
        foreach (var (m, name) in new[] { (1, "Januar"), (5, "Mai"), (8, "August") }) Console.WriteLine($"       Sturmtage am Eiger auf 3.450 m im {name}, im Schnitt von 20 Jahren: {Enumerable.Range(1963, 20).Average(j => Enumerable.Range(1, 30).Count(d => w.Wetter.Tag(w.Zone, 3450, new DateOnly(j, m, d)).Any(x => x.Wind >= Windstufe.Sturm))):0.0}, am Everest auf 7.900 m {Enumerable.Range(1963, 20).Average(j => Enumerable.Range(1, 30).Count(d => w.Wetter.Tag("KHUMBU_MAHALANGUR_HIMAL", 7900, new DateOnly(j, m, d)).Any(x => x.Wind >= Windstufe.Sturm))):0.0}");
        Ist.Wahr(b.Alle.All(l => Math.Abs(l.Vorrat.Flaschen[0] - (16 - 70 / 365.0)) < 1e-9), "eine volle Flasche verliert im Jahr ein Teil");
        Ist.Wahr(b.Alle.All(l => l.Vorrat.Rationen <= 20 && (l.BrauchbareZelte == 0 || l.Vorrat.Rationen == 20)), "unter einem heilen Zelt weht nichts davon");
        // Bewohnt räumt jemand den Schnee weg
        var e = Buch(w); var voll = e.Baue(probe[0], 1, tag, 3); var leer = e.Baue(probe[0], 1, tag, 3); e.ZiehEin(voll, tag, new[] { Neu(Mensch(5, ueberleben: 8)) }); e.HoleNach(tag.AddDays(30));
        Nah(0, voll.SchneeCm, 0, "bewohnt liegt kein Schnee darauf"); Ist.Wahr(leer.SchneeCm > 0, "verlassen schon"); Ist.Wahr(voll.KenntPlatz.Contains(1), "wer da war, kennt den Platz");
        // Lawine
        var weg = e.Zerstoere(new[] { probe[0] }, tag.AddDays(30)); Ist.Gleich(2, weg.Count, "beide Lager getroffen"); Ist.Wahr(voll.Weg && voll.Zelte.Count == 0 && voll.Vorrat.Leer, "das Lager ist ganz weg");
        // Flicken
        var f1 = e.Baue(probe[1], 1, tag, 40); e.HoleNach(tag.AddDays(35)); int an = Enumerable.Range(0, 40).FirstOrDefault(i => f1.Zelte[i] == Geraetezustand.Angeschlagen, -1);
        if (an >= 0) { Ist.Wahr(!e.Flicke(f1, an, 2), "Flicken erst ab Überleben 3"); Ist.Wahr(e.Flicke(f1, an, 3) && f1.Zelte[an] == Geraetezustand.Gut, "dann ist es wieder gut"); }
        int ka = Enumerable.Range(0, 40).FirstOrDefault(i => f1.Zelte[i] == Geraetezustand.Kaputt, -1); if (ka >= 0) Ist.Wahr(!e.Flicke(f1, ka, 10), "Kaputtes ist am Berg nicht zu reparieren");
    }

    [Pruefung]
    public static void Auf_dem_Gletscher_ist_ein_Lager_irgendwann_verloren()
    {
        var w = Welt(1966, 5); var g = w.Gelaende; var tag = new DateOnly(1966, 7, 1); var e = Buch(w);
        int bruch = Array.IndexOf(g.Bausteine.ToArray(), "Gletscherbruch"), firn = Array.IndexOf(g.Boeden.ToArray(), "Firn");
        Lager Setze(Func<int, bool> so) { for (int f = 0; f < g.N; f++) if (so(f)) { var l = e.Baue(f, 1, tag, 0); e.LegeAb(l, new Vorraete { Material = 5, Flaschen = { 16 } }, tag); return l; } throw new PruefungFehlt("kein Feld"); }
        var a = Setze(f => g.Baustein[f] == bruch); var b = Setze(f => g.Gletscher[f] != 0 && g.Boden[f] == firn && g.Baustein[f] != bruch); var c = Setze(f => g.Gletscher[f] == 0 && g.Fels[f] > 0 && g.Z[f] > 3000);
        e.HoleNach(tag.AddDays(300)); Ist.Wahr(!a.Weg, "nach zehn Monaten ist alles noch da"); e.HoleNach(tag.AddDays(370)); Ist.Wahr(a.Weg && !b.Weg, "im Eisbruch nach einem Jahr weg"); e.HoleNach(tag.AddDays(1100)); Ist.Wahr(b.Weg && !c.Weg, "auf dem Firngletscher nach drei Jahren, auf Fels bleiben die Reste"); Nah(16 - 1100 / 365.0, c.Vorrat.Flaschen[0], .001, "die Flasche hat drei Teile verloren");
    }

    [Pruefung]
    public static void Vorraete_nehmen_und_ablegen()
    {
        var v = new Vorraete { Rationen = 10, Medizin = 3, Material = 4, Fixseile = 6, FixseileAngeschlagen = 2, Flaschen = { 5, 16, 9 } };
        Nah(10 + 16 + 24 + 18, v.Kg(L, 6, 4), 1e-9, "Gewicht"); var n = v.Nimm(4, 1, 10, 5, 2);
        Nah(4, n.Rationen, 0, "Essen"); Nah(4, n.Material, 0, "mehr als da ist geht nicht"); Nah(1, n.FixseileAngeschlagen, 0, "zuerst die guten Seile"); Ist.Folge(new[] { 16.0, 9 }, n.Flaschen, "die vollsten Flaschen"); Ist.Folge(new[] { 5.0 }, v.Flaschen, "die leerste bleibt"); v.Lege(n); Nah(68, v.Kg(L, 6, 4), 1e-9, "wieder abgelegt fehlt nichts");
        // Südsattel: vier Schlafplätze und drei Tage Essen für vier Leute sind 28 kg, mit acht Flaschen 76
        var s = new Vorraete { Material = 4, Rationen = 12 }; Nah(28, s.Kg(L, 6, 4), 1e-9, "Beispiel Südsattel"); for (int i = 0; i < 8; i++) s.Flaschen.Add(16); Nah(76, s.Kg(L, 6, 4), 1e-9, "mit acht Flaschen");
    }

    // ---- Planer --------------------------------------------------------------------------------------------------------------------------------

    /// <summary>Wie in verfahren/spiel/lagerplan/planer.py: alle 50 m ein guter Platz, außer in den gesperrten Stücken.</summary>
    private static List<double> Lager(double basis, double gipfel, double wert, double gelaende, bool flasche, Lagerzahl zahl, params (double Von, double Bis)[] kein)
    {
        var hoehen = new List<double> { basis }; for (double h = basis + 50; h < gipfel - 50; h += 50) hoehen.Add(h);
        var plaetze = hoehen.Select(h => new Platzangebot(0, h, kein.Any(k => h > k.Von && h < k.Bis) ? 0 : 3, true, true)).ToList();
        double Zeit(double a, double b, double last, bool o2) { double t = 0; for (int i = 0; i < 20; i++) t += EverestTests.Stunden(wert, a + (b - a) * i / 20, a + (b - a) * (i + 1) / 20, 0, o2) / (b < a ? 5 / 3.0 / 1.67 : 1); return t * gelaende * last * 1.15; }
        var l = P.WaehleLager(plaetze, (a, b) => Zeit(hoehen[a], hoehen[b], 1.17, false), a => Zeit(hoehen[a], gipfel, 1, flasche) + Zeit(gipfel, hoehen[a], 1, flasche), zahl)!;
        return l.Select(x => hoehen[x.Platz]).ToList();
    }

    [Pruefung]
    public static void Der_Planer_sucht_die_Lager_aus()
    {
        // Die Vorlage kennt die Regel mit den 60 % nicht. Mit Tempo 3 und 7 läge am Everest der beste Platz mit 6.700 m zu tief, deshalb geht es hier gleich über 7.200 m, und ein Lager fällt weg
        (string Name, double B, double G, double Ge, bool O2, (double, double)[] Kein, (double W, double[] Soll)[] L)[] berge =
        {
            ("Everest", 5300, 8850, 1.3, true, new[] { (5500.0, 5950.0), (6700, 7200) }, new[] { (3.0, new double[] { 5950, 6500, 7200, 7550, 7850, 8100, 8300 }), (5, new double[] { 6150, 6700, 7300, 7750, 8100 }), (7, new double[] { 6350, 7450, 7950 }), (9, new double[] { 6550, 7400 }) }),
            ("Nanga Parbat", 4250, 8125, 1.4, false, Array.Empty<(double, double)>(), new[] { (3.0, new double[] { 5000, 5650, 6200, 6700, 7100, 7450, 7750 }), (5, new double[] { 5250, 6050, 6700, 7250 }), (9, new double[] { 5700, 6750 }) }),
            ("7.000er", 4600, 7200, 1.3, false, Array.Empty<(double, double)>(), new[] { (5.0, new double[] { 5600, 6400 }), (7, new double[] { 5800 }), (9, Array.Empty<double>()) }),
            ("Mont Blanc ab Tal", 1000, 4808, 1.1, false, Array.Empty<(double, double)>(), new[] { (5.0, new double[] { 2600 }), (9, Array.Empty<double>()) }),
            ("Viertausender ab Hütte", 2900, 4200, 1.6, false, Array.Empty<(double, double)>(), new[] { (3.0, Array.Empty<double>()), (5, Array.Empty<double>()) }),
        };
        foreach (var (name, b, g, ge, o2, kein, liste) in berge) foreach (var (w, soll) in liste)
        {
            var ist = Lager(b, g, w, ge, o2, Lagerzahl.Normal, kein); Console.WriteLine($"       {name}, Tempo {w}: {string.Join(", ", ist)} (erwartet {string.Join(", ", soll)})");
            Ist.Gleich(soll.Length, ist.Count, $"{name}, Zahl der Lager mit Tempo {w}"); for (int i = 0; i < soll.Length; i++) Nah(soll[i], ist[i], 50, $"{name}, Lager {i + 1}");
        }
        int Zahl(Lagerzahl z) => Lager(4250, 8125, 5, 1.4, false, z).Count; Ist.Wahr(Zahl(Lagerzahl.Viele) > Zahl(Lagerzahl.Normal) && Zahl(Lagerzahl.Normal) > Zahl(Lagerzahl.Wenige), "viele, normal und wenige Lager");
        // Kein guter Platz: ein enger oder eine Stufe, sonst geht es nicht. Einen Lawinenhang nimmt er nie
        Platzangebot[] eng = { new(0, 4000, 3, true), new(1, 4500, 2, true), new(2, 5000, 3, false), new(3, 5200, 0, true) };
        var e = P.WaehleLager(eng, (a, c) => (c - a) * 2, a => a == 0 ? 20 : 10)!; Ist.Gleich(new Geplant(1, 2, true), e[0], "der enge Platz, nicht der Lawinenhang"); Ist.Wahr(P.WaehleLager(new[] { eng[0], eng[2] }, (a, c) => 2, a => 20) is null, "ohne sicheren Platz kein Plan");
        // Der beste gute Platz liegt zu tief, dann darf die Etappe neun Stunden dauern
        Platzangebot[] tief = { new(0, 4000, 3, true), new(1, 4200, 3, true), new(2, 5000, 1, true), new(3, 5300, 3, true) };
        Ist.Gleich(3, P.WaehleLager(tief, (a, c) => a == 0 ? new[] { 0, 1.5, 6, 8.5 }[c] : 3, a => a == 0 ? 20 : 10)![0].Platz, "bis neun Stunden zum guten Platz");
        // Lager 1 nur so weit, wie die Träger mit Last an einem Tag hin und zurück kommen. Schaffen sie keinen Platz, zählt es nicht, und für die Lager darüber nie
        Platzangebot[] eis = { new(0, 5340, 3, true), new(1, 6170, 1, true, true), new(2, 6280, 2, true), new(3, 6460, 3, true), new(4, 7400, 3, true) }; double Weit(int a, int c) => (c - a) * 2;
        Ist.Gleich(3, P.WaehleLager(eis, Weit, a => a < 4 ? 20 : 10)![0].Platz, "ohne Träger der gute Platz"); var mit = P.WaehleLager(eis, Weit, a => a < 4 ? 20 : 10, anEinemTag: (_, i) => i <= 2)!; Ist.Gleich(2, mit[0].Platz, "mit Last an einem Tag hin und zurück"); Ist.Gleich(4, mit[1].Platz, "darüber wie immer"); Ist.Gleich(3, P.WaehleLager(eis, Weit, a => a < 4 ? 20 : 10, anEinemTag: (_, _) => false)![0].Platz, "schafft es keiner, wie bisher");
        // Welcher Plan (P174, FIX-17: so wenige Lager wie nötig), Zahlen aus der Tabelle für den Everest
        (int, double)[] vier = { (3, 60), (4, 62), (5, 80), (6, 101), (8, 132) }, gross = { (3, 43), (4, 37), (5, 35), (6, 38), (8, 42) };
        Ist.Gleich(3, vier[P.WaehlePlan(vier, Reserve.Normal)].Item1, "so wenige wie nötig"); Ist.Gleich(4, gross[P.WaehlePlan(gross, Reserve.Normal)].Item1, "mit drei braucht das große Team zu lange, also sind vier nötig"); Ist.Gleich(3, gross[P.WaehlePlan(gross, Reserve.Knapp)].Item1, "Mutige gleich wenige"); Ist.Gleich(8, gross[P.WaehlePlan(gross, Reserve.MitSpielraum)].Item1, "Vorsichtige lassen sich Zeit");
    }

    [Pruefung]
    public static void Was_in_den_Lagern_liegen_muss()
    {
        // Vier Lager am Everest 1963, 12 Kletterer und 20 Hochträger, zwei Gipfelgruppen zu zweit, noch ohne Reserve
        var b = P.Bedarf(4, 1, 32, 2, 4, true, 0, 6);
        Ist.Gleich(10, b[0].Leute, "unter dem großen Lager höchstens 10"); Nah(60, b[0].Kg, 1e-9, "Zelte und je zwei Tage"); Ist.Gleich(18, b[1].Leute, "großes Lager, 55 % des Teams"); Nah(18 * 19 + 40, b[1].Kg, 1e-9, "je 15 Tage und 40 kg Seile");
        Ist.Gleich(6, b[2].Leute, "darüber ein Viertel, höchstens 6"); Nah(6 * 7 + 15 + 12, b[2].Kg, 1e-9, "je drei Tage, Seile und zwei Flaschen"); Ist.Gleich(4, b[3].Leute, "letztes Lager, Gipfelgruppe und Helfer"); Nah(4 * 7 + 10 + (4 * 3 + 4) * 6, b[3].Kg, 1e-9, "mit drei Flaschen je Gipfelmann und vier für die Helfer");
        Nah(b[1].Kg + b[2].Kg + b[3].Kg, b[0].Durch, 1e-9, "durch das unterste muss alles hindurch"); Nah(b[0].Kg * 1.3, P.Bedarf(4, 1, 32, 2, 4, true, .3, 6)[0].Kg, 1e-9, "die Reserve gilt für alles gleich"); Nah(0, P.Bedarf(4, 1, 32, 2, 4, false, 0, 6).Sum(x => x.Flaschen), 0, "ohne Flaschen keine");
        // Zwei Gipfelleute und zwei Helfer am Everest: 21 Flaschen, knapp 18, mit Spielraum 25 (P176)
        double steigen = (16.4 * 16 - 8 * 8) / 3; Ist.Folge(new[] { 18, 21, 25 }, new[] { Reserve.Knapp, Reserve.Normal, Reserve.MitSpielraum }.Select(r => P.Flaschen(steigen, 8, P.ReserveAnteil(r))).ToList(), "Flaschen");
        Nah(.15, P.ReserveAnteil(Reserve.Normal, true), 1e-9, "Sture rechnen mit der halben Reserve"); Nah(Math.Exp(.35), P.Irrtum(2, 1), 1e-9, "mit Führung 2 bis 35 % daneben"); Nah(1 / Math.Exp(.03), P.Irrtum(10, -1), 1e-9, "mit 10 nur 3 %"); Nah(8, P.Rationen(2, 3, .3), 1e-9, "zwei Leute, drei Tage, normale Reserve");
        Platzangebot[] pl = { new(0, 5300, 3, true), new(1, 6000, 3, true), new(2, 6400, 3, true, Steil: true), new(3, 7300, 2, true), new(4, 7900, 3, true) }; Ist.Gleich(1, P.GrossesLager(new Geplant[] { new(1, 5, false), new(2, 5, false), new(3, 6, true), new(4, 5, false) }, pl), "das letzte gute, bevor es steil wird");
    }

    [Pruefung]
    public static void Packliste_fuer_echte_Wege_und_verteilt_auf_die_Rucksaecke()
    {
        var packen = P.Packliste; var g = Probenhilfe.Gelaende(Ort.Yosemite); Packfeld[] Weg(string n) => LagerProbe.Kette(g, g.Routen.First(r => r.Name == n)); var ab = Weg("East Ledges");
        var nose = packen.Baue(Weg("The Nose"), ab, new[] { (7.0, 4.0), (7, 4) }, 1963); Nah(958, nose.Preis, 1e-9, "The Nose 1963 zu zweit"); Nah(22, nose.Kg, .5, "Gewicht");
        var fix = packen.Baue(Weg("The Nose"), ab, Enumerable.Repeat((7.0, 4.0), 4).ToArray(), 1963, Stil.Selbststaendig); Nah(4283, fix.Preis, 1e-9, "zu viert mit Fixseilen"); Ist.Gleich(19, fix[Packliste.Fixseil]!.Menge, "19 Stück, die Nose ist ohne Zacken 1.075 statt 1.126 m lang");
        var solo = packen.Baue(Weg("Freerider"), ab, new[] { (10.0, 4.0) }, 2017, Stil.AlleinOhneSeil); Nah(163, solo.Preis, 1e-9, "Freerider allein ohne Seil");      // seit KARTEN-S 6,1 statt 5,6 Stunden, deshalb ist ein Biwaksack dabei
        double essen = P.Rationen(2, nose.Naechte + 1, .3); var last = packen.Verteile(nose, essen, 1, new[] { 20.0, 14 }, out double bleibt); Nah(nose.Kg + essen, last.Sum() + bleibt, .15, "nichts geht verloren"); Ist.Wahr(last[0] > last[1], "der Stärkere trägt mehr"); Nah(last[0] / 20, last[1] / 14, .12, "im Verhältnis zur Kraft gleich viel"); Nah(0, bleibt, 1e-9, "alles passt hinein");
        packen.Verteile(nose, 60, 1, new[] { 20.0, 14 }, out bleibt); Ist.Wahr(bleibt > 0, "was nicht mehr hineinpasst, bleibt da");
        // Am echten Weg mit dem Gelände des Eigers: Westflanke im Sommer braucht Pickel, die Nordwand mehr
        var u = BewegungUnterwegs(); var ge = u.Rechnung.G; Packergebnis Pack(string route, Stil s = Stil.Alpinstil) { var w = MountainMaster.Kern.Bewegung.Weg.Ueber(ge, ge.Route(route)!.Felder, u.Regeln); var f = Packliste.Felder(w, u.Rechnung, new DateOnly(1966, 8, 1)); return packen.Baue(f, f.Reverse().ToArray(), new[] { (6.0, 6.0), (6, 6) }, 1966, s); }
        var west = Pack("ROUTE_EIGER_WEST_FLANK"); var nord = Pack(ge.Routen.First(r => r.Ziel.Contains("EIGER") && r.Name.Contains("Heckmair")).Id);
        Console.WriteLine($"       Eiger 1966 zu zweit: Westflanke {west.Stunden:0} h, {west.Naechte} Nächte, {west.Kg:0.0} kg. Heckmair-Route {nord.Stunden:0} h, {nord.Naechte} Nächte, {nord.Kg:0.0} kg");
        Ist.Wahr(west["pickel"] is not null && west["helm"] is not null, "Pickel und Helm an der Westflanke"); Ist.Wahr(nord["seil"] is not null && nord["steigeisen"] is not null && nord["felssicherung"] is not null && nord.Naechte > west.Naechte, "die Nordwand braucht Seil, Eisen, Haken und Nächte");
    }
    private static Unterwegs BewegungUnterwegs() => Unterwegs.Baue(JahrTests.Daten, Welt(1966, 5));

    // ---- Spielstand, Tempo, Dateien ------------------------------------------------------------------------------------------------------------

    [Pruefung]
    public static void Hochtraeger_bekommen_ihre_Ausruestung()
    {
        // Muster vom Everest wie in verfahren/spiel/packliste.py, das Konzept nennt 12.304 M, 34 Stück Fixseil und 307 kg für 12 Kletterer und 20 Hochträger (P140)
        Packfeld E(int steil, double hoehe, int fels = 0, int eis = 0, int spalten = 0, bool law = false) => new(steil, hoehe, fels, eis, 0, 0, spalten, 0, law, true);
        var everest = Enumerable.Repeat(E(25, 120, eis: 3, spalten: 3), 5).Concat(Enumerable.Repeat(E(10, 60, spalten: 1), 4)).Concat(Enumerable.Repeat(E(42, 100, eis: 3, law: true), 11)).Concat(Enumerable.Repeat(E(35, 90, eis: 2), 8)).Append(E(50, 15, 4, 3)).ToArray();
        var leute = Enumerable.Repeat((5.0, 5.0), 12).ToArray(); var mit = P.Packliste.Baue(everest, everest, leute, 1963, Stil.Belagerung, lagerAusMaterial: true, hochtraeger: 20);
        Nah(12844, mit.Preis, 1e-9, "Preis");          // seit 28.12.2026 kommen Trittleitern mit, sobald Kletterfels am Weg liegt (vorher 12.304)
        Ist.Gleich(34, mit[Packliste.Fixseil]!.Menge, "Fixseile"); Nah(325, mit.Kg, 1, "Gewicht, 307 plus 3 mal 6 kg Trittleitern"); Ist.Gleich(16, mit[Teil.Seil]!.Menge, "ein Seil je Zweierseilschaft, auch bei den Hochträgern");
        var traeger = mit.Zeilen.Where(z => z.FuerHochtraeger).ToArray(); Ist.Folge(new[] { Teil.Steigeisen, Teil.Pickel, Teil.Helm, Teil.Steigklemmen, Packliste.Biwaksack }, traeger.Select(z => z.Teil).ToArray(), "Steigeisen, Pickel, Helm, Steigklemmen und Biwaksack"); Ist.Wahr(traeger.All(z => z.Menge == 20 && !z.Reserve), "für jeden eins"); Nah(200 * 20, traeger.Sum(z => z.Preis), 1e-9, "200 M je Hochträger");
        // The Nose zu viert: mit zwei Hochträgern 400 M mehr und ein Seil für die beiden, auch wenn die Route weder Steigeisen noch Pickel braucht
        var g = Probenhilfe.Gelaende(Ort.Yosemite); Packfeld[] Weg(string n) => LagerProbe.Kette(g, g.Routen.First(r => r.Name == n)); var vier = Enumerable.Repeat((7.0, 4.0), 4).ToArray(); var ohne = P.Packliste.Baue(Weg("The Nose"), Weg("East Ledges"), vier, 1963, Stil.Unterstuetzt); var zwei = P.Packliste.Baue(Weg("The Nose"), Weg("East Ledges"), vier, 1963, Stil.Unterstuetzt, hochtraeger: 2);
        Nah(400 + 90, zwei.Preis - ohne.Preis, 1e-9, "Ausrüstung und Seil für zwei"); Ist.Wahr(zwei[Teil.Steigeisen] is null, "die Kletterer brauchen dort keine Steigeisen");
        double[] Last(Packergebnis p) => P.Packliste.Verteile(p, 0, 1, new[] { 40.0, 40, 40, 40 }, out _); Nah(Last(ohne).Sum() + 3.5, Last(zwei).Sum(), .11, "was die Hochträger anhaben, trägt niemand sonst");
        Ist.Wahr(KletterHilfe.Kern.Texte.Gibt("lager.grund_hochtraeger"), "Text dazu");
    }

    [Pruefung]
    public static void Lager_im_Spielstand_und_Tempo()
    {
        var kern = KletterHilfe.Neu(5); kern.Betrete(Ort.Eiger); kern.BaueWelt(1966, 5); var g = kern.Gelaende!; var tag = new DateOnly(1966, 2, 1);
        Teams.Mitkletterer(kern.Anlage, kern.Kartei, kern.Wuerfel, 100); var felder = Enumerable.Range(0, g.N).Where(f => g.Lager[f] >= 2 && g.Z[f] > 2800).Where((_, i) => i % 50 == 0).Take(50).ToArray();
        kern.Lagerbuch.Baue(felder[0], 1, tag, 1); kern.Lagerbuch.HoleNach(tag.AddDays(60));            // warm laufen, das Wetter ist dann gerechnet
        long gelesen = Dateizugriff.Gelesen, geschrieben = Dateizugriff.Geschrieben;
        double Miss(int lager)
        {
            double beste = double.MaxValue;
            for (int i = 0; i < 3; i++) { var b = new Lagerbuch(kern.Welt!, kern.Lagerregeln, .04); foreach (int f in felder.Take(lager)) b.LegeAb(b.Baue(f, 1, tag, 3), new Vorraete { Rationen = 20, Fixseile = 5, Flaschen = { 16 } }, tag); var u = Stopwatch.StartNew(); b.HoleNach(tag.AddDays(30)); beste = Math.Min(beste, u.Elapsed.TotalSeconds / 30); }
            return beste;
        }
        Miss(50); double a = Miss(1), c = Miss(10), d = Miss(50); Console.WriteLine($"       Ein Tag für die Lager: 1 Lager (2 Leute) {a * 1000:0.000} ms, 10 Lager (20 Leute) {c * 1000:0.000} ms, 50 Lager (100 Leute) {d * 1000:0.000} ms");
        Ist.Wahr(d < c * 5 * 1.8 + .0005, "die Zeit wächst nur mit der Zahl der Lager"); Ist.Wahr(d < .05, "50 Lager unter 0,05 s"); Ist.Gleich(gelesen, Dateizugriff.Gelesen, "keine Datei gelesen"); Ist.Gleich(geschrieben, Dateizugriff.Geschrieben, "keine Datei geschrieben");
        var l = kern.Lagerbuch.Baue(felder[1], 7, tag, 2, new[] { 3, 4 }); kern.Lagerbuch.LegeAb(l, new Vorraete { Rationen = 12.5, Medizin = 2, Flaschen = { 16, 4.5 } }, tag); l.Stange = true; kern.Lagerbuch.ZiehEin(l, tag.AddDays(3), new[] { kern.Koerper(5) });
        var stand = JsonNode.Parse(kern.Speicherstand().Stand.ToJsonString())!.AsObject(); var neu = KletterHilfe.Neu(1); neu.Uebernehme(Spielstand.Von(kern.Wuerfel, stand));
        Ist.Gleich(kern.Lagerbuch.Speichern().ToJsonString(), neu.Lagerbuch.Speichern().ToJsonString(), "alle Lager sind nach dem Laden wieder da"); Ist.Folge(new[] { 3, 4, 5 }, neu.Lagerbuch[l.Nr].KenntPlatz.ToList(), "und wer den Platz kennt");
        kern.Lagerbuch.HoleNach(tag.AddDays(90)); neu.Lagerbuch.HoleNach(tag.AddDays(90)); Ist.Gleich(kern.Lagerbuch.Speichern().ToJsonString(), neu.Lagerbuch.Speichern().ToJsonString(), "und es geht genauso weiter");
        int vor = kern.Lagerbuch.Speichern().ToJsonString().Length; kern.Lagerbuch.HoleNach(tag.AddDays(400)); Ist.Wahr(kern.Lagerbuch.Speichern().ToJsonString().Length < vor * 1.3, "der Spielstand wächst nicht mit den Tagen");
        stand["lager"]!["liste"]![0]!["feld"] = 99999999; Ist.Wirft<SpielstandException>(() => neu.Uebernehme(Spielstand.Von(kern.Wuerfel, stand)), "ein kaputter Eintrag wird gemeldet"); stand.Remove("lager"); stand.Remove(Spielkern.TeileListe); neu.Uebernehme(Spielstand.Von(kern.Wuerfel, stand)); Ist.Gleich(0, neu.Lagerbuch.Alle.Count, "ein älterer Spielstand hat keine Lager");
        foreach (string k in Enum.GetValues<Unterkunft>().Select(Lagertexte.Schluessel).Concat(Enum.GetValues<Windschutz>().Select(Lagertexte.Schluessel)).Concat(Enum.GetValues<Geraetezustand>().Select(Lagertexte.Schluessel)).Concat(Enum.GetValues<Lagerzahl>().Select(Lagertexte.Schluessel)).Concat(Enum.GetValues<Reserve>().Select(Lagertexte.Schluessel))) Ist.Wahr(kern.Texte.Gibt(k), "Text fehlt: " + k);
    }
}
