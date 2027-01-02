using MountainMaster.Kern;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Gefahren;
using MountainMaster.Kern.Welt;
using MountainMaster.Tests.Welt;
using static MountainMaster.Tests.Bewegung.BewegungHilfe;

namespace MountainMaster.Tests.Bewegung;

/// <summary>S3.2: Seil, Sicherung, Stürze, Fixseile und Abseilen gegen die Tabellen aus P37, P99, P124, P125 und P2.</summary>
public static class SicherungTests
{
    private static Geraet Seil(Unterwegs u, int jahr, Geraetezustand z = Geraetezustand.Gut) => new(u.Welt.Ausruestung.Modell("seil_" + jahr), z);
    private static readonly Gefahrenregeln Ruhig = Probetouren.OhneGefahren;

    /// <summary>Unterwegs ohne Gefahren von außen, damit nur Klettern und Stürze zählen.</summary>
    private static Unterwegs NurKlettern(string gegend, int jahr)
    {
        var welt = BewegungHilfe.Welt(gegend, jahr, 1); var r = new Stellenrechnung(Regeln, new Verhaeltnisse(welt, Regeln));
        return new Unterwegs(new Gefahrenlage(r, Ruhig), r, JahrTests.Daten["entscheiden_am_berg"]);
    }

    [Pruefung("gegend")]
    public static void So_oft_stirbt_der_Vorsteiger_im_festen_Fels()
    {
        // Tabelle bei P124. Teile je Seillänge: 30 Minuten geteilt durch die Zeit je Teil, dünne Risse 1,5-mal, kaum Risse 3-mal
        var u = NurKlettern(Ort.Yosemite, 1963);
        foreach (var (jahr, minuten, haelt, tot) in new[] {
            (1963, 5.0, new[] { .70, .45, .15 }, new[] { .05, .17, .63 }), (1980, 3.0, new[] { .90, .70, .30 }, new[] { .007, .024, .32 }), (2000, 2.0, new[] { .95, .80, .40 }, new[] { .003, .008, .15 }) })
            for (int riss = 0; riss < 3; riss++)
            {
                int n = (int)(30 / (minuten * new[] { 1, 1.5, 3 }[riss]) + 1e-9); double h = haelt[riss];
                double ist = u.Sicherung.Faellt(new Zwischensicherung(n, h, 1 - (1 - h) * (1 - h), 0), Seil(u, jahr), 5).TotGesamt;
                Nahe(tot[riss], ist, Math.Max(.0008, tot[riss] * .08), $"{jahr}, Risse {riss + 1}, {n} Teile");
            }
        // Dasselbe mit einem echten Vorsteiger an einem echten Feld
        var g = u.Rechnung.G; int f = Feld(g, i => g.Fels[i] is >= 5 and <= 8 && g.Eis[i] == 0 && g.Haken[i] == 1 && g.Fest[i] == 0); var leute = new[] { Mensch(6, u.Welt.Jahr), Mensch(5, u.Welt.Jahr) }; var tag = new DateOnly(1963, 10, 1);
        Zwischensicherung Legt(double summe, Gangart gang = Gangart.Normal) => u.Sicherung.Legt(leute, leute[0], new Punktstand(summe, f, summe, double.NaN), tag, 10, gang, null);
        Ist.Gleich(6, Legt(1).Teile, "normal 30 Minuten, sechs Haken"); Ist.Gleich(3, Legt(2).Teile, "leicht 15 Minuten"); Ist.Gleich(12, Legt(0).Teile, "schwer 60 Minuten"); Ist.Gleich(8, Legt(1, Gangart.Schnell).Teile * 2, "schnell zählt wie waghalsig, 21 Minuten");
        Ist.Gleich(7, Legt(1, Gangart.Vorsichtig).Teile, "vorsichtig 39 Minuten"); Nahe(-.25, Legt(2).StundenDazu, 1e-9, "eine Viertelstunde gespart"); Nahe(.5, Legt(0).StundenDazu, 1e-9, "eine halbe Stunde mehr"); Nahe(.70, Legt(1).Haelt, 1e-9, "Haken in guten Rissen");
        Ist.Wahr(u.Sicherung.Faellt(Legt(0), Seil(u, 1963), 5).TotGesamt < u.Sicherung.Faellt(Legt(2), Seil(u, 1963), 5).TotGesamt, "wer mehr legt, stürzt sicherer");
        // Wer sich irrt, sichert zu wenig
        Ist.Gleich(3, u.Sicherung.Legt(leute, leute[0], new Punktstand(0, f, 0, double.NaN), tag, 10, Gangart.Normal, 2).Teile, "er hält sie für leicht und legt nur drei");
        double gut = u.Sicherung.Faellt(Legt(1), Seil(u, 1963), 5).TotGesamt; Ist.Wahr(u.Sicherung.Faellt(Legt(1), Seil(u, 1963, Geraetezustand.Angeschlagen), 5).TotGesamt > gut, "ein angeschlagenes Seil reißt manchmal");
        Ist.Wahr(u.Sicherung.Faellt(Legt(1), Seil(u, 1963), 9).TotGesamt < gut, "ein starker Partner hält, wenn alles reißt");
        foreach (int n in new[] { 0, 1, 6, 20 }) { var s = u.Sicherung.Faellt(new Zwischensicherung(n, .45, .7, 0), Seil(u, 1963), 7); Nahe(1, s.Heil + s.Leicht + s.Schwer + s.Tot + s.Absturz, 1e-9, "alle Ausgänge zusammen"); }
    }

    // Über hunderttausend Würfe sind kein Laden. Die 5 Sekunden gelten nur für das Laden der Gegend und werden hier dafür gemessen (STABIL)
    [Pruefung]
    public static void Gefragt_und_gewuerfelt_passen_zusammen()
    {
        // Dieselbe Stelle sehr oft gewürfelt, bis es klappt oder jemand liegt. Das muss zur Chance ohne Würfeln passen
        var uhr0 = System.Diagnostics.Stopwatch.StartNew(); var u = NurKlettern(Ort.Eiger, 1966); Ist.Wahr(uhr0.Elapsed.TotalSeconds < Grenzen.GegendSekunden, $"Gegend laden {uhr0.Elapsed.TotalSeconds:0.0} s");
        var g = u.Rechnung.G; var wurf = new Zufall("gefragt"); var j = u.Welt.Jahr;
        int f = Feld(g, i => g.Fels[i] == 6 && g.Eis[i] == 0 && g.Haken[i] == 2 && g.Fest[i] == 1 && g.Grat[i] == 0); var st = An(g, f); var beide = new[] { Mensch(6, j), Mensch(6, j) };
        var (tag, uhr) = Zeit(u.Rechnung.V, f, w => !w.Dunkel && !w.Schlimm && w.Grad > 2 && !w.Nebel, 1966, 9, 10, new[] { 11.0 });
        foreach (var (wie, wieviel) in new[] { (new Vorgehen { Seil = Seilart.Gesichert }, 30000), (new Vorgehen { Seil = Seilart.Gleichzeitig }, 30000), (new Vorgehen { Seil = Seilart.OhneSeil }, 30000), (new Vorgehen { Seil = Seilart.Gesichert, Gangart = Gangart.Schnell }, 30000) })
        {
            var leute = wie.Seil == Seilart.OhneSeil ? beide[..1] : beide; int n = leute.Length;      // ohne Seil geht jeder für sich
            foreach (var l in leute) l.Zuletzt = null;
            var a = u.Frage(leute, st, wie, tag, uhr, null, null, 200); Ist.Gleich(Hindernis.Keins, a.Hindernis, "es geht");
            int[] schlimm = new int[2], tot = new int[2]; double stunden = 0;
            for (int i = 0; i < wieviel; i++)
            {
                var lauf = new Stellenlauf();
                while (true)
                {
                    Heile(leute, j);
                    var e = u.Versuche(leute, st, wie, tag, uhr, wurf, lauf); bool aus = false; stunden += e.Stunden;
                    for (int p = 0; p < n; p++) if (e.Stuecke[p].Unfaelle.Any(x => x.Folge >= Unfallfolge.Schwer)) { schlimm[p]++; aus = true; if (e.Stuecke[p].Tot) tot[p]++; }
                    if (aus || e.Ausgang == Ausgang.Geschafft) break;
                }
            }
            for (int p = 0; p < n; p++)
            {
                double soll = a.JeKletterer[p].Sturz, ist = schlimm[p] / (double)wieviel, weit = 4 * Math.Sqrt(soll / wieviel) + soll * .06;
                Nahe(soll, ist, weit, $"{wie.Seil} {wie.Gangart}, Platz {p + 1}: schwer verletzt oder tot"); Nahe(a.JeKletterer[p].Tot, tot[p] / (double)wieviel, weit, "davon tot");
            }
            if (n > 1) Nahe(a.Stunden, stunden / wieviel, a.Stunden * .05, $"{wie.Seil}: Stunden samt Fehlversuchen");
        }
    }

    [Pruefung("gegend")]
    public static void Was_zwischen_beiden_liegt()
    {
        var u = NurKlettern(Ort.Eiger, 1966); var g = u.Rechnung.G; var s = u.Rechnung; var leute = new[] { Mensch(5, u.Welt.Jahr), Mensch(5, u.Welt.Jahr) }; var tag = new DateOnly(1966, 8, 10);
        double Absturz(int f, double uhr) => u.Sicherung.FaelltGleichzeitig(leute, leute[0], leute[1], f, tag, uhr).Absturz;
        int grat = Feld(g, s.Felsgrat); Nahe(.15, Absturz(grat, 10), .02, "ein Grat mit Zacken hält zu 85 %");
        int glatt = Feld(g, i => g.Fels[i] > 0 && g.Eis[i] == 0 && g.Haken[i] == 4 && !s.Felsgrat(i)); Nahe(.95, Absturz(glatt, 10), .02, "an der glatten Wand reißt er den anderen mit");
        int firn = Feld(g, i => s.IstFirn(i) && !s.Firngrat(i) && g.Fels[i] == 0);
        var weich = new DateOnly(1966, 5, 1); double uw = 13; while (!s.V.Schnee(weich, uw).Weich(firn)) weich = weich.AddDays(1); var (hart, uh) = Zeit(s.V, firn, w => w.Gefroren, 1966, 1, 12);
        double A(DateOnly t, double uhr, bool ohne) { if (ohne) foreach (var l in leute) { l.Ausstattung[Teil.Pickel] = null; l.Ausstattung[Teil.Eisgeraete] = null; } return u.Sicherung.FaelltGleichzeitig(leute, leute[0], leute[1], firn, t, uhr).Absturz; }
        double mitWeich = A(weich, uw, false), mitHart = A(hart, uh, false), ohneWeich = A(weich, uw, true), ohneHart = A(hart, uh, true);
        Nahe(.5, ohneWeich, .101, "im weichen Firn hält der Partner zu 40 bis 60 %"); Nahe(.9, ohneHart, 1e-9, "im harten Firn zu 10 %"); Ist.Wahr(mitWeich < ohneWeich * .6 && mitHart < ohneHart, "mit dem Pickel fängt man sich oft selbst");
        // Unter 50 % ist das Seil schlechter als keins, weil dann zwei sterben
        double zwei = 2 * Absturz(glatt, 10), einer = u.Sicherung.FaelltOhneSeil(leute[0], An(g, glatt), glatt, 1000, tag, 10).TotGesamt; Ist.Wahr(zwei > einer, "an der glatten Wand sterben mit Seil mehr als ohne");
        // Ohne Seil zählt, wie hoch man ist
        var tief = u.Sicherung.FaelltOhneSeil(leute[0], An(g, glatt, 5, 5), glatt, 0, tag, 10); Nahe(1, tief.Leicht, 1e-9, "auf den ersten fünf Metern bloß verletzt"); Nahe(1, u.Sicherung.FaelltOhneSeil(leute[0], An(g, glatt), glatt, 50, tag, 10).Absturz, 1e-9, "weit oben immer tödlich");
        // Der Schwächste zählt, und das Ziehen gibt dem Zweiten einen Punkt, im Quergang nicht
        int wand = Feld(g, i => g.Fels[i] == 5 && g.Eis[i] == 0 && !s.Quergang(i)); int quer = Feld(g, s.Quergang); var (t1, u1) = Zeit(s.V, wand, w => !w.Dunkel && !w.Schlimm && w.Grad > 2, 1966, 7, 9);
        double Zweiter(int f, bool ziehen) => u.Plane(new[] { Mensch(7, u.Welt.Jahr), Mensch(4, u.Welt.Jahr) }, An(g, f), new Vorgehen { Ziehen = ziehen }, t1, u1).Leute[1].Punkte.Summe;
        Nahe(1, Zweiter(wand, true) - Zweiter(wand, false), 1e-9, "Ziehen gibt einen Punkt"); Nahe(0, Zweiter(quer, true) - Zweiter(quer, false), 1e-9, "im Quergang nicht");
    }

    [Pruefung("gegend")]
    public static void Fixseile_altern_und_reissen()
    {
        var u = NurKlettern(Ort.Eiger, 1963); var g = u.Rechnung.G; var s = u.Rechnung; var x = u.Fixseile; var tag = new DateOnly(1963, 7, 1);
        // Viele Seile an gewöhnlichen Stellen
        var felder = Enumerable.Range(0, g.N).Where(i => g.Fels[i] is 4 or 5 && g.Eis[i] == 0 && g.Steil[i] < 65 && g.Bausteine[g.Baustein[i]] != "Gletscherbruch").Take(4000).ToArray();
        foreach (int f in felder) x.Lege(An(g, f, 50), tag);
        Ist.Gleich(felder.Length, x.Anzahl, "je 50 m ein Stück");
        double Schlecht(int wochen) => felder.Count(f => x.An(An(g, f, 50), tag.AddDays(7 * wochen))[0].Zustand != Geraetezustand.Gut) / (double)felder.Length;
        Nahe(.34, Schlecht(10), .025, "1963 nach zehn Wochen"); Nahe(.88, Schlecht(52), .02, "Seile vom Vorjahr");
        var kaputt = x.Stuecke.Where(z => z.Zustand != Geraetezustand.Gut).ToArray(); Nahe(.5, kaputt.Count(z => z.SchadenSichtbar) / (double)kaputt.Length, .03, "jeder zweite Schaden ist versteckt");
        // Egal, wie oft jemand nachsieht
        var y = new Fixseile(u.Welt, Regeln); foreach (int f in felder) { y.Lege(An(g, f, 50), tag); }
        foreach (int f in felder.Take(300)) { for (int w = 1; w < 52; w += 3) y.An(An(g, f, 50), tag.AddDays(7 * w)); Ist.Gleich(x.An(An(g, f, 50), tag.AddDays(364))[0].Zustand, y.An(An(g, f, 50), tag.AddDays(364))[0].Zustand, "nachsehen ändert nichts"); }
        var z = new Fixseile(u.Welt, Regeln); z.Laden(x.Speichern()); Ist.Gleich(x.Speichern().ToJsonString(), z.Speichern().ToJsonString(), "Spielstand");
        // Wer es merkt
        Nahe(.67, x.BemerktChance(true, 5, false, false), .01, "sichtbar bei 5"); Nahe(0, x.BemerktChance(false, 10, false, false), 0, "verstecktes findet nur, wer prüft"); Nahe(.45, x.BemerktChance(false, 8, true, false), .01, "gezielt bei 8"); Nahe(.225, x.BemerktChance(false, 8, true, true), .01, "im Dunkeln halb so viel");
        Nahe(0, new Fixseilstueck().Reisst(Regeln.Fixseil), 0, "ein gutes reißt nicht"); Nahe(1.0 / 5000, kaputt.First(k => k.Zustand == Geraetezustand.Angeschlagen).Reisst(Regeln.Fixseil), 1e-9, "ein angeschlagenes 1 zu 5.000"); Nahe(1, kaputt.First(k => k.Zustand == Geraetezustand.Kaputt).Reisst(Regeln.Fixseil), 0, "ein kaputtes sofort");
        // Hinaufsteigen am frischen Seil, ohne muss man klettern, und legen dauert länger
        int wo = Feld(g, i => g.Fels[i] == 7 && g.Eis[i] == 0 && g.Steil[i] > 62 && !felder.Contains(i)); var st = An(g, wo); var leute = new[] { Mensch(5, u.Welt.Jahr), Mensch(5, u.Welt.Jahr), Mensch(5, u.Welt.Jahr) };
        var (t, uhr) = Zeit(s.V, wo, w => !w.Dunkel && !w.Schlimm && w.Nass < .1 && w.Grad > 2, 1963, 7, 9);
        Ist.Gleich(Hindernis.KeinFixseil, u.Frage(leute, st, new Vorgehen { AmFixseil = true }, t, uhr).Hindernis, "hier hängt keins");
        x.Lege(st, t); var am = u.Frage(leute, st, new Vorgehen { AmFixseil = true }, t, uhr); Nahe(1, am.Klappt, 1e-9, "am guten Seil kommt jeder hinauf"); Nahe(0, am.JeKletterer[0].Sturz + am.JeKletterer[0].Fixseil, 1e-9, "und stürzt nicht");
        var gut = new[] { Mensch(9, u.Welt.Jahr), Mensch(9, u.Welt.Jahr), Mensch(9, u.Welt.Jahr) }; var lege = u.Plane(gut, st, new Vorgehen { FixseilLegen = true }, t, uhr); Ist.Gleich(Hindernis.Keins, lege.Hindernis, "legen geht"); double legen = lege.Stunden, ohne = u.Plane(gut, st, new Vorgehen(), t, uhr).Stunden; Ist.Wahr(legen > ohne * 1.2, $"Legen dauert länger ({legen:0.0} statt {ohne:0.0} h)");
        x.Loesche(new[] { wo }); Ist.Wahr(!x.Liegt(st), "nach einer Lawine ist es weg");
    }

    [Pruefung("gegend")]
    public static void Abseilen()
    {
        var u = NurKlettern(Ort.Eiger, 1963); var g = u.Rechnung.G; int f = Feld(g, i => g.Fels[i] == 5 && g.Eis[i] == 0 && g.Fest[i] == 0); var st = An(g, f, 1000);
        Geher[] Zwei(double energie) => Enumerable.Range(0, 2).Select(_ => { var m = Mensch(5, u.Welt.Jahr); return energie >= 100 ? m : new Geher(m.Wer, KoerperHilfe.Neu(m.Wer, ("energie", energie)), m.Ausstattung); }).ToArray();
        var (t, uhr) = Zeit(u.Rechnung.V, f, w => !w.Dunkel && !w.Schlimm && w.Grad > 2, 1963, 9, 10); var frisch = u.FrageAbseilen(Zwei(100), st, t, uhr);
        Nahe(20.0 / 3, frisch.Stunden, 1e-9, "20 Seillängen je 20 Minuten"); Nahe(20, frisch.Haken, 1e-9, "je Seillänge ein Haken"); Nahe(0, u.FrageAbseilen(Zwei(100), st, t, uhr, true).Haken, 0, "wo ein Stand steckt, keiner"); Nahe(1 / 2500.0, frisch.Fehler[0], 1e-6, "ausgeruht 1 zu 2.500"); Nahe(1 - Math.Pow(.98, 20), frisch.Klemmt, 1e-9, "klemmt 2 % je Seillänge");
        var (t2, uhr2) = Zeit(u.Rechnung.V, f, w => w.Dunkel && w.Sturm, 1963, 1, 12, new[] { 2.0, 22 }); Nahe(1 / 125.0, u.FrageAbseilen(Zwei(20), st, t2, uhr2).Fehler[0], 1e-4, "müde bei Nacht und Sturm 1 zu 125");
        Ist.Gleich(Hindernis.KeinSeil, u.SeileAb(Zwei(100).Select(m => { m.Ausstattung[Teil.Seil] = null; return m; }).ToArray(), st, t, uhr, new Zufall("a")).Hindernis, "ohne Seil geht es nicht");
        var e = u.SeileAb(Zwei(100), st, t, uhr, new Zufall("a")); Ist.Gleich(Stueckart.Abseilen, e.Stuecke[0].Art, "Art"); Nahe(e.Stunden / 2, e.Stuecke[0].StehtStunden, 1e-9, "die halbe Zeit steht jeder");
    }

    [Pruefung]
    public static void Seile_und_Wechten_im_Spielstand()
    {
        using var kern = new Spielkern(Ort.Wurzel(), 5); kern.Starte(); kern.Betrete(Ort.Yosemite); kern.BaueWelt(1975);
        var g = kern.Unterwegs.Rechnung.G; var weg = Weg.Auf(g, g.Route("ROUTE_EL_CAPITAN_THE_NOSE")!, Regeln); var tag = new DateOnly(1975, 6, 1);
        int n = weg.Stellen.Take(4).Sum(s => kern.Unterwegs.Fixseile.Lege(s, tag)); foreach (var s in weg.Stellen.Take(4)) kern.Unterwegs.Fixseile.An(s, tag.AddDays(200)); kern.Unterwegs.Gefahren.Wechten.Losgetreten(77, tag);
        string pfad = Path.Combine(Path.GetTempPath(), "mm_seile_" + Guid.NewGuid().ToString("N")[..8] + ".json");
        try
        {
            SpielstandDatei.Speichern(pfad, kern.Speicherstand()); using var neu = new Spielkern(Ort.Wurzel(), 1); neu.Starte(); neu.Uebernehme(SpielstandDatei.Laden(pfad).Spielstand);
            Ist.Gleich(n, neu.Unterwegs.Fixseile.Anzahl, "so viele Stücke wie vorher"); Ist.Gleich(kern.Unterwegs.Fixseile.Speichern().ToJsonString(), neu.Unterwegs.Fixseile.Speichern().ToJsonString(), "dieselben Seile"); Ist.Gleich(kern.Unterwegs.Gefahren.Wechten.Speichern().ToJsonString(), neu.Unterwegs.Gefahren.Wechten.Speichern().ToJsonString(), "dieselben Wechten");
            foreach (var s in weg.Stellen.Take(4)) Ist.Folge(kern.Unterwegs.Fixseile.An(s, tag.AddDays(400)).Select(x => x.Zustand).ToArray(), neu.Unterwegs.Fixseile.An(s, tag.AddDays(400)).Select(x => x.Zustand).ToArray(), "sie altern nach dem Laden gleich weiter");
            var kaputt = kern.Speicherstand().Stand; kaputt["bewegung"]!["fixseile"]!["stuecke"]![0]![1] = 99999999; Ist.Gleich("spielstand.kaputt", Ist.Wirft<SpielstandException>(() => neu.Uebernehme(Spielstand.Von(new Zufall(1), kaputt)), "kaputt").Schluessel, "ein kaputter Stand wird gemeldet");
            var alt = kern.Speicherstand().Stand; alt.Remove("bewegung"); alt.Remove(Spielkern.TeileListe); neu.Uebernehme(Spielstand.Von(new Zufall(1), alt)); Ist.Gleich(0, neu.Unterwegs.Fixseile.Anzahl, "ältere Spielstände haben noch keine Seile");
        }
        finally { File.Delete(pfad); }
    }
}
