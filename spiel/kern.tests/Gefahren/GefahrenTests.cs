using System.Diagnostics;
using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Gefahren;
using MountainMaster.Kern.Welt;
using MountainMaster.Tests.Bewegung;
using MountainMaster.Tests.Welt;
using static MountainMaster.Tests.Bewegung.BewegungHilfe;

namespace MountainMaster.Tests.Gefahren;

/// <summary>S3.5: Lawinen, Eisschlag, Steinschlag, Spalten, Wechten und Blitz gegen die Tabellen aus P72, P101 bis P104 und P111 bis P114.</summary>
public static class GefahrenTests
{
    private static Gefahrenregeln R => BewegungHilfe.Gefahren;
    private static double Eins(double x) => 1 / x;

    [Pruefung("gegend")]
    public static void Lawinen()
    {
        // Je Querung eines Hangs von 280 m, und wie oft eine von selbst kommt
        foreach (var (stufe, loest, selbst) in new[] { (Lawinenstufe.Ruhig, 100000, 100000), (Lawinenstufe.Maessig, 20000, 10000), (Lawinenstufe.Gross, 1000, 1000), (Lawinenstufe.SehrGross, 200, 100) })
        {
            Nahe(Eins(loest), R.LoestAus(stufe, 37, 280, false), 1e-9, $"{stufe} ausgelöst"); Nahe(Eins(selbst), R.VonSelbst(stufe), 1e-9, $"{stufe} von selbst");
            foreach (var (grad, mal) in new[] { (25, 0.0), (32, .25), (37, 1), (45, 2), (55, .5) }) Nahe(mal * Eins(loest), R.LoestAus(stufe, grad, 280, false), 1e-9, $"{grad} Grad");
        }
        // Überleben, wenn zwei oder einer sofort graben, flach und tief
        var t = new Treffer(R);
        foreach (var (geraet, zwei, einer) in new[] { ((string?)null, new[] { .27, .07 }, new[] { .20, .06 }), (Geraet(1980), new[] { .70, .29 }, new[] { .50, .24 }), (Geraet(2000), new[] { .91, .50 }, new[] { .78, .31 }) })
            for (int i = 0; i < 2; i++)
            {
                // Aus flachem Schnee kommt einer von zehn auch allein frei
                Nahe(zwei[i], t.Ueberlebt(i == 0 ? Verschuettung.Flach : Verschuettung.Tief, 2, geraet), .015, $"zwei graben mit {geraet ?? "Stangen"}, {i}"); Nahe(einer[i], t.Ueberlebt(i == 0 ? Verschuettung.Flach : Verschuettung.Tief, 1, geraet), .015, $"einer gräbt mit {geraet ?? "Stangen"}, {i}");
            }
        Nahe(.1, t.Ueberlebt(Verschuettung.Flach, 0, null), 1e-9, "allein aus flachem Schnee"); Nahe(0, t.Ueberlebt(Verschuettung.Tief, 0, null), 1e-9, "allein aus tiefem nie"); Nahe(1, t.Ueberlebt(Verschuettung.Teilweise, 0, null), 0, "teilweise verschüttet kommt man allein frei");
        Ist.Wahr(t.Ueberlebt(Verschuettung.Flach, 2, Geraet(2000), 60) < .25, "kommt die Hilfe erst nach einer Stunde, ist es zu spät");
        var w = new Zufall("lawine"); int n = 40000; var lage = new int[4]; int leicht = 0, schwer = 0, tot = 0, wand = 0;
        for (int i = 0; i < n; i++) { var l = t.WirfLawine(false, w); lage[(int)l.Lage]++; if (l.Folge == Unfallfolge.Leicht) leicht++; if (l.Folge == Unfallfolge.Schwer) schwer++; if (l.Folge == Unfallfolge.Tot) tot++; if (t.WirfLawine(true, w).Folge == Unfallfolge.Tot) wand++; }
        foreach (var (soll, ist, was) in new[] { (.5, lage[0], "obenauf"), (.27, lage[1], "teilweise"), (.13, lage[2], "flach"), (.10, lage[3], "tief"), (.30, leicht, "leicht verletzt"), (.10, schwer, "schwer verletzt"), (.05, tot, "tot"), }) Nahe(soll, ist / (double)n, .01, was);
        Ist.Wahr(wand / (double)n is > .89 and < .92, "über eine Felswand sterben neun von zehn");
        static string Geraet(int jahr) => BewegungHilfe.Unterwegs(Ort.Eiger, jahr).Welt.Ausruestung is var a && jahr == 1980 ? Ausstattung.Neueste(BewegungHilfe.Unterwegs(Ort.Eiger, 1982).Welt.Jahr, Alles)[Teil.Suchgeraet]!.Modell.Id : Ausstattung.Neueste(BewegungHilfe.Unterwegs(Ort.Eiger, 2005).Welt.Jahr, Alles)[Teil.Suchgeraet]!.Modell.Id;
    }

    [Pruefung]
    public static void Eisschlag_und_Steinschlag()
    {
        var t = new Treffer(R);
        foreach (var (grad, tot) in new[] { (25, .63), (35, .76), (45, .92) }) { var s = t.Serac(grad); Nahe(tot, s.Tot, .006, $"Eisschlag bei {grad} Grad"); Nahe(1, s.Tot + s.Schwer + s.Leicht, 1e-9, "wen es trifft, der ist verletzt"); }
        var st = t.Stein(); Nahe(.4, st.Tot, 1e-9, "Stein tödlich"); Nahe(.2, st.Schwer, 1e-9, "ein Drittel der anderen schwer"); Nahe(.4, st.Leicht, 1e-9, "zwei Drittel leicht");
        Nahe(.85, t.WechteVonOben(45, true).Tot, 1e-9, "eine große Wechte zählt wie der Rand"); Nahe(.425, t.WechteVonOben(45, false).Tot, 1e-9, "eine mittlere halb so tödlich");
    }

    [Pruefung("gegend")]
    public static void Spalten()
    {
        var u = BewegungHilfe.Unterwegs(Ort.Eiger, 1963); var regeln = u.Welt.Regeln;
        foreach (var (stufe, werte) in new[] { (1, new[] { 33333, 43333, 50000, 60000, 66667 }), (2, new[] { 10000, 15000, 18000, 24667, 30000 }), (3, new[] { 3333, 5667, 7667, 13667, 22333 }) })
            for (int i = 0; i < 5; i++) { double soll = werte[i], ist = 1 / R.Spalte(stufe, i == 0 ? 0 : regeln.Erkennt(new[] { 0, 3, 5, 8, 10 }[i])); Ist.Wahr(Math.Abs(ist / soll - 1) < .04, $"Spalten Stufe {stufe}: 1 zu {soll}, gefunden 1 zu {ist:0}"); }
        // An einem echten Feld zählen Uhrzeit, Spur und Sicht
        var g = u.Rechnung.G; int f = Feld(g, i => g.Spalten[i] == 2); var v = u.Rechnung.V; var tag = new DateOnly(1963, 7, 1); double uhr = 14; while (!v.Schnee(tag, uhr).Weich(f) || v.Um(f, tag, uhr).Gefroren) tag = tag.AddDays(1);
        var hell = v.Um(f, tag, uhr) with { Dunkel = false, Nebel = false }; double je = u.Gefahren.SpalteJe100(f, hell, tag, uhr, 5, false);
        Nahe(2 / 18000.0, je, 2 / 18000.0 * .04, "nachmittags doppelt"); Nahe(je / 2, u.Gefahren.SpalteJe100(f, hell, tag, uhr, 5, true), 1e-9, "in der Spur die Hälfte"); Ist.Wahr(u.Gefahren.SpalteJe100(f, hell with { Nebel = true }, tag, uhr, 5, false) > je * 1.2, "im Nebel erkennt man weniger");
        // Wie schlimm der Sturz ist
        foreach (var (m, tot, schwer, leicht) in new[] { (5, .01, .03, .18), (8, .02, .05, .30), (15, .06, .12, .42), (30, .25, .35, .32) }) { var s = R.Spaltensturz(m); Nahe(tot, s.Tot, 1e-9, $"{m} m tot"); Nahe(schwer, s.Schwer, 1e-9, "schwer"); Nahe(leicht, s.Leicht, 1e-9, "leicht"); }
        var t = new Treffer(R); var w = new Zufall("spalte"); int n = 30000, acht = 0, fuenfzehn = 0;
        for (int i = 0; i < n; i++) { double m = t.WirfSpalte(1, w).Meter; if (m == 8) acht++; if (m == 15) fuenfzehn++; }
        Nahe(.5, acht / (double)n, .01, "ohne Seil die Hälfte 8 Meter"); Nahe(.35, fuenfzehn / (double)n, .01, "35 % 15 Meter");
        foreach (var (leute, haelt) in new[] { (2, .7), (3, .9), (4, .98), (6, .98) }) { int h = 0, mit = 0; for (int i = 0; i < n; i++) { var s = t.WirfSpalte(leute, w); if (s.Gehalten) h++; if (s.PartnerMit) mit++; } Nahe(haelt, h / (double)n, .01, $"{leute} am Seil"); Nahe(leute == 2 ? .15 : 0, mit / (double)n, .01, "der einzelne Partner liegt in der Hälfte der Fälle mit drin"); }
    }

    [Pruefung("gegend")]
    public static void Aus_der_Spalte_kommen()
    {
        // Allein und ohne Seil, 1963, alle Fähigkeiten gleich: erst einen Ausgang suchen, dann bis zu viermal klettern
        // ANNAHME EICHEN-F: Gerade Eisgeräte kosten bei Eiswert 6 nur noch 1 Punkt. Damit kommen 5 und 7 öfter aus der Spalte. Bis dahin Konzept 5: 48 / 40 / 20, 7: 71 / 56 / 29. Frage im Bericht
        var u = BewegungHilfe.Unterwegs(Ort.Eiger, 1963); var b = new Spaltenbergung(R, Regeln); var t = new Treffer(R); var w = new Zufall("heraus"); const int n = 30000; var zeilen = new List<string>(); var weit = new List<string>();
        foreach (var (k, soll) in new[] { (3, new[] { .31, .20, .07 }), (5, new[] { .54, .43, .20 }), (7, new[] { .80, .68, .31 }), (9, new[] { .86, .75, .44 }) })
        {
            var er = Mensch(k, u.Welt.Jahr); var ist = new double[3];
            for (int m = 0; m < 3; m++)
            {
                double tiefe = new[] { 8.0, 15, 30 }[m]; int heraus = 0; var s = R.Spaltensturz(tiefe);
                for (int i = 0; i < n; i++)
                {
                    var geht = Treffer.Wirf(s.Tot, s.Schwer, s.Leicht, w); if (geht == Unfallfolge.Tot) continue;
                    if (w.Random() < b.Aussicht(Spaltenweg.Ausgang, er, null, tiefe, geht)!.Value.Chance) { heraus++; continue; }
                    int wand = b.WirfWand(w);
                    for (int v = 0; v < 4 && geht < Unfallfolge.Schwer; v++) { if (w.Random() < b.Aussicht(Spaltenweg.Hinausklettern, er, null, tiefe, geht, wand, v)!.Value.Chance) { heraus++; break; } var neu = b.WirfZurueck(tiefe, w); if (neu > geht) geht = neu; }
                }
                ist[m] = heraus / (double)n; if (Math.Abs(ist[m] - soll[m]) > .08) weit.Add($"{k}, {tiefe} m: {ist[m]:0.00} statt {soll[m]:0.00}");
            }
            zeilen.Add($"{k}: " + string.Join(" / ", ist.Select((x, i) => $"{x * 100:0} ({soll[i] * 100:0})")));
        }
        Console.WriteLine("       aus der Spalte, 8 / 15 / 30 m, in Klammern das Konzept: " + string.Join(", ", zeilen));
        Ist.Wahr(weit.Count == 0, string.Join("; ", weit));
        var zwei = Mensch(5, u.Welt.Jahr); Nahe(1, b.Aussicht(Spaltenweg.MehrereZiehen, zwei, zwei, 8, Unfallfolge.Schwer)!.Value.Chance, 0, "zwei ziehen ihn immer"); Nahe(.85, b.Aussicht(Spaltenweg.PartnerZieht, zwei, zwei, 8, Unfallfolge.Heil)!.Value.Chance, .001, "ein Partner mit 5 zieht wie an Wert 5"); Ist.Wahr(b.Aussicht(Spaltenweg.SelbstAmSeil, zwei, null, 8, Unfallfolge.Schwer) is null, "schwer verletzt steigt keiner am Seil hoch");
    }

    [Pruefung("gegend")]
    public static void Wechten()
    {
        // Ein Grat mit 1,5 km Wechten, je ein Drittel klein, mittel und groß, ohne Spur
        var u = BewegungHilfe.Unterwegs(Ort.Eiger, 1963);
        foreach (var (risiko, fest, weich, nebel) in new[] { (3, 380, 60, 270), (5, 520, 90, 300), (8, 1050, 180, 350) })
        {
            double P(Wechtenzustand z, bool schlecht) { double s = u.Gefahren.SiehtChance(risiko, schlecht); return Enumerable.Range(1, 3).Sum(g => 5 * (s * R.Wechte(g, z, true) + (1 - s) * R.Wechte(g, z, false))); }
            foreach (var (soll, p, was) in new[] { (fest, P(Wechtenzustand.Fest, false), "morgens gefroren"), (weich, P(Wechtenzustand.Weich, false), "nachmittags weich"), (nebel, P(Wechtenzustand.Fest, true), "morgens im Nebel") }) Ist.Wahr(Math.Abs(1 / p / soll - 1) < .06, $"Risiko {risiko} {was}: 1 zu {soll}, gefunden 1 zu {1 / p:0}");
        }
        Nahe(1 / 100.0, R.WechteBricht(3, Wechtenzustand.Durchgeweicht), 1e-9, "durchgeweicht bricht jeden Tag jede hundertste große"); Nahe(1 / 1000.0, R.WechteBricht(2, Wechtenzustand.Weich), 1e-9, "eine mittlere ein Drittel so oft"); Nahe(0, R.WechteBricht(1, Wechtenzustand.Weich), 0, "kleine zählen nicht");
        // Am Berg: Wer sie lostritt, für den ist sie weg, bis der nächste Sturm eine neue aufbaut. Der Spielstand weiß es
        var g = u.Rechnung.G; var x = u.Gefahren.Wechten; var tag = new DateOnly(1963, 1, 10); int f = Feld(g, i => g.Wechte[i] == 3 && g.Z[i] > 3600 && x.Haengt(i, tag) == 3 && x.Haengt(i, tag.AddDays(1)) == 3 && x.Haengt(i, tag.AddDays(2)) == 3);
        x.Losgetreten(f, tag); Ist.Gleich(0, x.Haengt(f, tag), "losgetreten"); int tage = 0; while (x.Haengt(f, tag.AddDays(tage)) == 0 && tage < 400) tage++; Ist.Wahr(tage is > 0 and < 400, "nach einem Sturm hängt wieder eine"); Console.WriteLine($"       nach {tage} Tagen hängt wieder eine Wechte");
        var y = new Wechten(u.Rechnung.V, R); y.Laden((JsonArray)JsonNode.Parse(x.Speichern().ToJsonString())!); Ist.Gleich(0, y.Haengt(f, tag), "Spielstand"); Ist.Gleich(x.Speichern().ToJsonString(), y.Speichern().ToJsonString(), "Spielstand");
        x.RaeumeAuf(tag.AddDays(500)); Ist.Gleich("[]", x.Speichern().ToJsonString(), "Altes wird vergessen");
    }

    [Pruefung("gegend")]
    public static void Feste_Wuerfe_und_die_Chance_passen_zusammen()
    {
        var u = BewegungHilfe.Unterwegs(Ort.Eiger, 1966, 5); var zwilling = BewegungHilfe.Unterwegs(Ort.Eiger, 1966, 5); var andere = BewegungHilfe.Unterwegs(Ort.Eiger, 1966, 6); var g = u.Rechnung.G;
        var felder = Enumerable.Range(0, g.N).OrderByDescending(i => g.Stein[i]).Take(12).Concat(Enumerable.Range(0, g.N).OrderByDescending(i => g.Serac[i]).Take(6)).ToArray(); int[] wer = { 7, 8 };
        double erwartet = 0, steine = 0; int serac = 0, stein = 0, gleich = 0, anders = 0; double soll = 0;
        List<(double Nach, Einschlag Was, int Wen)> A(Unterwegs x, int f, DateOnly t, double uhr, double h) { var l = new List<(double, Einschlag, int)>(); x.Gefahren.Einschlaege(f, t, uhr, h, wer, l); return l; }
        for (int d = 0; d < 120; d++)
            foreach (int f in felder)
            {
                var t = new DateOnly(1966, 6, 1).AddDays(d);
                for (int h = 0; h < 24; h++) { var e = u.Gefahren.Echt(f, t, h); erwartet += e.Serac; steine += 2 * e.Stein; }
                var ganz = A(u, f, t, 0, 24); serac += ganz.Count(x => x.Was == Einschlag.Serac); stein += ganz.Count(x => x.Was == Einschlag.Stein);
                var teile = A(u, f, t, 0, 7.3).Concat(A(u, f, t, 7.3, 9.4).Select(x => (x.Item1 + 7.3, x.Item2, x.Item3))).Concat(A(u, f, t, 16.7, 7.3).Select(x => (x.Item1 + 16.7, x.Item2, x.Item3))).ToArray();
                Ist.Gleich(ganz.Count, teile.Length, "egal, wie man den Tag aufteilt"); for (int i = 0; i < teile.Length; i++) Nahe(ganz[i].Nach, teile[i].Item1, 1e-6, "zur selben Minute");
                var z = A(zwilling, f, t, 0, 24); Ist.Folge(ganz, z, "dieselbe Welt würfelt dasselbe"); if (A(andere, f, t, 0, 24).SequenceEqual(ganz)) gleich++; else anders++;
            }
        soll = erwartet; Console.WriteLine($"       in 120 Tagen an {felder.Length} Feldern: {serac} Eisschläge (erwartet {soll:0.0}), {stein} Steintreffer (erwartet {steine:0.0}), in einer anderen Welt anders an {anders} Tagen");
        Ist.Wahr(Math.Abs(serac - soll) < 4 * Math.Sqrt(soll + 1) + 1, "Eisschläge so oft wie die Chance sagt"); Ist.Wahr(Math.Abs(stein - steine) < 4 * Math.Sqrt(steine + 1) + 1, "Steine so oft wie die Chance sagt"); Ist.Wahr(anders > 0, "eine andere Welt würfelt anders");
        // Die Grundgefahr bleibt immer. Gefroren ein Fünftel, je wärmer und sonniger, desto mehr, höchstens doppelt (EICHEN-K Punkt 6)
        int s = felder[0]; var (warm, um) = Zeit(u.Rechnung.V, s, w => !w.Gefroren, 1966, 7, 9, new[] { 2.0 }); var (kalt, uk) = Zeit(u.Rechnung.V, s, w => w.Gefroren, 1966, 1, 4, new[] { 2.0 }); double grund = g.Stein[s] * u.Gefahren.R.SteinKarte, nachts = u.Gefahren.Echt(s, warm, um).Stein;
        Nahe(grund / 5, u.Gefahren.Echt(s, kalt, uk).Stein, 1e-6, "gefroren ein Fünftel"); double mittags = u.Gefahren.Echt(s, warm, 14).Stein; Ist.Wahr(nachts >= grund - 1e-9 && mittags >= nachts - 1e-9 && mittags <= 2 * grund + 1e-9, $"in der Sonne mehr: Grund {grund}, nachts {nachts}, am Nachmittag {mittags}");
        // Blitze nur bei Gewitter auf dem Grat
        int grat = Feld(g, i => g.Grat[i] != 0 && g.Z[i] > 3500), flanke = Feld(g, i => g.Grat[i] == 0 && g.Z[i] is > 3300 and < 3500 && !g.Gipfel.Any(o => g.Orte[o].Feld == i)); var (blitz, ub) = Zeit(u.Rechnung.V, grat, w => w.Gewitter, 1966, 6, 9, Enumerable.Range(0, 24).Select(q => (double)q).ToArray());
        Ist.Wahr(u.Gefahren.Echt(grat, blitz, ub).Blitz > 0 && u.Gefahren.Echt(flanke, blitz, ub).Blitz == 0 && u.Gefahren.Echt(grat, kalt, uk).Blitz == 0, "Blitz nur bei Gewitter auf Grat und Gipfel");
    }

    [Pruefung("gegend")]
    public static void Was_einer_davon_weiss()
    {
        var u = BewegungHilfe.Unterwegs(Ort.Eiger, 1966, 5); var g = u.Rechnung.G; var tag = new DateOnly(1966, 8, 10); var er = Mensch(5, u.Welt.Jahr); int f = Enumerable.Range(0, g.N).OrderByDescending(i => g.Stein[i]).First();
        var karte = new EigeneKarte(g.Berg, "er"); Nahe(0, u.Gefahren.Gesehen(f, tag, 10, er, karte).Stein, 0, "wer den Berg nicht kennt, sieht nichts"); karte.Geklettert(new[] { f });
        Ist.Wahr(u.Gefahren.Gesehen(f, tag, 10, er, karte).Stein == u.Gefahren.Echt(f, tag, 10).Stein, "wer dort war, weiß es"); var st = An(g, f); var zwei = new[] { er, Mensch(5, u.Welt.Jahr) };
        if (g.Fels[f] < 3 && g.Eis[f] < 3) st = new Stelle { Nr = 0, Glieder = new[] { new Glied(f, 100, 50) }, LaengeM = 100, Hoehenmeter = 50, Wert = 2, Gefahr = 0, Ort = -1, Minuten = 0 };
        var echt = u.Frage(zwei, st, new Vorgehen(), tag, 10); var blind = u.Frage(zwei, st, new Vorgehen(), tag, 10, null, new EigeneKarte(g.Berg, "blind")); Ist.Wahr(echt.JeKletterer[0].Stein > 0 && blind.JeKletterer[0].Stein == 0, "eine nicht erkannte Gefahr zählt für ihn nicht");
        // Am Seil sieht er die Wechte entweder oder nicht, den ganzen Tag gleich
        int gesehen = 0, n = 0; foreach (int i in Enumerable.Range(0, g.N).Where(i => g.Wechte[i] > 0).Take(4000)) { n++; bool a = u.Gefahren.SiehtWechte(er, i, tag, false); if (a) gesehen++; Ist.Gleich(a, u.Gefahren.SiehtWechte(er, i, tag, false), "bleibt so"); }
        if (n > 200) Nahe(u.Gefahren.SiehtChance(5, false), gesehen / (double)n, .1, "so oft, wie es die Risikoeinschätzung sagt");
    }
}
