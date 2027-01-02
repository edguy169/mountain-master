using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Gefahren;
using MountainMaster.Kern.Welt;
using MountainMaster.Tests;
using MountainMaster.Tests.Welt;
using static MountainMaster.Tests.Bewegung.BewegungHilfe;

namespace MountainMaster.Tests.Bewegung;

/// <summary>FIX-1: Zu jedem Fund aus RED-C und RED-K eine Prüfung, die ihn bemerkt. Am Anfang jeder Prüfung steht, welcher es ist.</summary>
public static class FixTests
{
    private static Geher[] Zwei(int koennen, Weltjahr j) => new[] { Mensch(koennen, j), Mensch(koennen, j) };
    private static bool Heil(Wetterlage w) => !w.Dunkel && !w.Schlimm && !w.SchlechteSicht && w.Grad > 2;

    [Pruefung("gegend")]
    public static void A1_Ein_Stein_trifft_nur_einmal()
    {
        var u = BewegungHilfe.Unterwegs(Ort.Eiger, 1966, 5); var g = u.Rechnung.G; var w = new Zufall("einmal"); int treffer = 0, doppelt = 0;
        var felder = Enumerable.Range(0, g.N).OrderByDescending(i => g.Stein[i]).Take(10).Concat(Enumerable.Range(0, g.N).OrderByDescending(i => g.Serac[i]).Take(6)).ToArray();
        foreach (int f in felder)
            for (var tag = new DateOnly(1966, 6, 1); tag < new DateOnly(1966, 8, 20); tag = tag.AddDays(1))
            {
                var leute = Zwei(5, u.Welt.Jahr); var e = u.Warte(leute, f, tag, 6, 12, w);
                if (e.Ausgang != Ausgang.Unfall) continue;
                var was = e.Stuecke.SelectMany(s => s.Unfaelle).Where(x => x.Folge >= Unfallfolge.Schwer).Select(x => x.Ursache).First(); if (was is not (Unfallursache.Steinschlag or Unfallursache.Eisschlag)) continue;
                treffer++;
                // Sie bleiben, wo sie sind, und es geht genau dann weiter, als es passierte. Auch bei verschobener Uhr (nach Mitternacht gerechnet)
                if (u.Warte(leute, f, tag, 6 + e.Stunden, 1e-6, w).Ausgang == Ausgang.Unfall || u.Warte(leute, f, tag.AddDays(-1), 30 + e.Stunden, 1e-6, w).Ausgang == Ausgang.Unfall) doppelt++;
            }
        Console.WriteLine($"       {treffer} schwere Treffer, {doppelt} davon gleich noch einmal"); Ist.Wahr(treffer > 50, "genug Treffer"); Ist.Gleich(0, doppelt, "derselbe Stein trifft nicht zweimal");
    }

    [Pruefung("gegend")]
    public static void A1_Derselbe_Wurf_auch_wenn_die_Gefahr_sich_aendert()
    {
        // Geht eine Lawine ab, sinkt die Gefahr mitten in der Stunde. Dieselbe Lawine darf dann nicht später in der Stunde noch einmal kommen
        var u = BewegungHilfe.Unterwegs(Ort.Eiger, 1966, 5); var g = u.Rechnung.G; var tag = new DateOnly(1966, 7, 10); int f = Enumerable.Range(0, g.N).OrderByDescending(i => g.Stein[i]).First(); var wer = new[] { 501, 502, 503, 504, 505, 506, 507, 508 };
        List<(double, Einschlag, int)> A(double uhr, double h) { var l = new List<(double, Einschlag, int)>(); u.Gefahren.Einschlaege(f, tag, uhr, h, wer, l); return l; }
        for (int d = 0; d < 60; d++, tag = tag.AddDays(1))
        {
            var vorher = A(0, 24); var oben = Zwei(5, u.Welt.Jahr); var hoch = Feld(g, x => g.Z[x] > g.Z[f] + 20 && g.Z[x] < g.Z[f] + 150 && Math.Abs(g.X[x] - g.X[f]) + Math.Abs(g.Y[x] - g.Y[f]) < 60);
            u.Gefahren.Kletternde.Klettert(oben, new[] { hoch }, tag, 0, 24); var mit = A(0, 24); u.Gefahren.Kletternde.Klettert(oben, Array.Empty<int>(), tag, 0, 0);
            foreach (var x in vorher) Ist.Wahr(mit.Any(y => y.Item2 == x.Item2 && y.Item3 == x.Item3 && Math.Abs(y.Item1 - x.Item1) < 1e-9), "derselbe Stein kommt zur selben Minute, auch wenn sonst mehr kommt");
        }
    }

    [Pruefung("gegend")]
    public static void K2_Allein_mit_Seil()
    {
        var u = OhneHaken(Ort.Eiger, 1966); var g = u.Rechnung.G; int f = Feld(g, i => g.Fels[i] == 6 && g.Eis[i] == 0 && g.Haken[i] == 2 && g.Fest[i] == 1 && g.Grat[i] == 0); var st = An(g, f); var j = u.Welt.Jahr; var er = new[] { Mensch(6, j) }; var zwei = Zwei(6, j);
        var (tag, uhr) = Zeit(u.Rechnung.V, f, Heil, 1966, 9, 10, new[] { 11.0 });
        var mit = u.Plane(er, st, new Vorgehen { Seil = Seilart.Gesichert }, tag, uhr); var ohne = u.Plane(er, st, new Vorgehen { Seil = Seilart.OhneSeil }, tag, uhr); var paar = u.Plane(zwei, st, new Vorgehen { Seil = Seilart.Gesichert }, tag, uhr);
        Ist.Wahr(mit.Geht && ohne.Geht, "beides geht"); Ist.Wahr(mit.Leute[0].Ausgang.Schlimm < ohne.Leute[0].Ausgang.Schlimm * .5, "das Seil hält auch einen allein"); Ist.Wahr(ohne.Leute[0].Ausgang.Schlimm > .99, "ohne Seil bleibt es ohne Sicherung");
        Nahe(paar.Leute[0].Klappt, mit.Leute[0].Klappt, 1e-9, "dieselbe Chance wie der Vorsteiger zu zweit"); Nahe(paar.Stunden, mit.Stunden, 1e-9, "dieselbe Zeit wie zu zweit"); Ist.Wahr(mit.Leute[0].Ausgang.Absturz >= paar.Leute[0].Ausgang.Absturz - 1e-12, "kein Partner, der am Ende noch hält");
        // Er braucht dafür Seil und Felssicherung
        var arm = Mensch(6, j); arm.Ausstattung[Teil.Felssicherung] = null; Ist.Gleich(Hindernis.KeineSicherung, u.Plane(new[] { arm }, st, new Vorgehen(), tag, uhr).Hindernis, "ohne Felssicherung nicht"); arm.Ausstattung[Teil.Seil] = null; Ist.Gleich(Hindernis.KeinSeil, u.Plane(new[] { arm }, st, new Vorgehen(), tag, uhr).Hindernis, "ohne Seil nicht"); Ist.Wahr(u.Plane(new[] { arm }, st, new Vorgehen { Seil = Seilart.OhneSeil }, tag, uhr).Geht, "ohne Seil geht nur ohne Sicherung");
        // Mit Haken klettern darf er auch
        int schwer = Feld(g, i => g.Fels[i] >= 7 && g.Eis[i] == 0 && g.Haken[i] is 1 or 2); var haken = u.Plane(er, An(g, schwer), new Vorgehen { MitHaken = true }, tag, uhr); Ist.Gleich(Hindernis.Keins, haken.Hindernis, "allein mit Haken"); Ist.Wahr(haken.Leute[0].Klappt > u.Plane(er, An(g, schwer), new Vorgehen(), tag, uhr).Leute[0].Klappt, "mit Haken klappt es öfter");
        // Gewürfelt kommt dasselbe heraus, und das Stück sagt, dass er gesichert war und nie bloß dastand
        var wurf = new Zufall("allein"); int schlimm = 0; const int n = 30000; er[0].Zuletzt = null; var a = u.Frage(er, st, new Vorgehen(), tag, uhr, null, null, 200); Stueck? stueck = null;
        for (int i = 0; i < n; i++)
        {
            var lauf = new Stellenlauf(); Ergebnis e;
            do { Heile(er, j); e = u.Versuche(er, st, new Vorgehen(), tag, uhr, wurf, lauf); stueck = e.Stuecke[0]; if (stueck.Unfaelle.Any(x => x.Folge >= Unfallfolge.Schwer)) { schlimm++; break; } } while (e.Ausgang != Ausgang.Geschafft);
        }
        Nahe(a.JeKletterer[0].Sturz, schlimm / (double)n, 4 * Math.Sqrt(a.JeKletterer[0].Sturz / n) + a.JeKletterer[0].Sturz * .06, "schwer verletzt oder tot"); Ist.Wahr(stueck!.Gesichert && stueck.StehtStunden == 0, "gesichert und immer in Bewegung");
    }

    [Pruefung("gegend")]
    public static void B6_C9_C10_Frage_und_Versuch_sagen_dasselbe()
    {
        var u = BewegungHilfe.Unterwegs(Ort.Eiger, 1966); var g = u.Rechnung.G; int f = Feld(g, i => Math.Max(g.Fels[i], g.Eis[i]) == 1 && g.Spalten[i] == 0), k = Feld(g, i => g.Fels[i] == 4 && g.Eis[i] == 0); var st = An(g, f); var tag = new DateOnly(1966, 8, 1); var w = new Zufall(1); var j = u.Welt.Jahr;
        void Gleich(IReadOnlyList<Geher> leute, Hindernis soll, string text) { var a = u.Frage(leute, st, new Vorgehen(), tag, 10); Ist.Gleich(soll, a.Hindernis, text + ", Frage"); Ist.Gleich(soll, u.Versuche(leute, st, new Vorgehen(), tag, 10, w).Hindernis, text + ", Versuch"); Ist.Wahr(double.IsFinite(a.Stunden), "nie unendlich"); }
        var schwer = Zwei(5, j); schwer[0].LastKg = 200; Gleich(schwer, Hindernis.ZuVielLast, "zu viel Last");
        var tot = Zwei(5, j); tot[1] = new Geher(tot[1].Wer, KoerperHilfe.Neu(tot[1].Wer, ("tot", 1)), tot[1].Ausstattung); Gleich(tot, Hindernis.KannNichtMehr, "einer ist tot");
        // Eine leere Gruppe geht nirgends hin, weder zu Fuß noch kletternd
        var leer = Array.Empty<Geher>(); Gleich(leer, Hindernis.KannNichtMehr, "niemand da"); Ist.Gleich(Hindernis.KannNichtMehr, u.Frage(leer, An(g, k), new Vorgehen(), tag, 10).Hindernis, "niemand da, Klettern"); Ist.Gleich(Hindernis.KannNichtMehr, u.Versuche(leer, An(g, k), new Vorgehen(), tag, 10, w).Hindernis, "niemand da, Klettern");
        Ist.Gleich(Hindernis.KannNichtMehr, u.SeileAb(leer, An(g, k), tag, 10, w).Hindernis, "niemand da, Abseilen");
        Ist.Wirft<ArgumentOutOfRangeException>(() => u.Warte(Zwei(5, j), f, tag, 10, -1, w), "die Uhr läuft nicht rückwärts"); Ist.Wirft<ArgumentOutOfRangeException>(() => u.Warte(Zwei(5, j), f, tag, 10, double.NaN, w), "und keine Zahl ist keine Zeit"); Nahe(0, u.Warte(Zwei(5, j), f, tag, 10, 0, w).Stunden, 0, "null Stunden sind erlaubt");
    }

    [Pruefung("gegend")]
    public static void B7_Wer_vorn_geht_und_wen_er_mitreisst()
    {
        var u = BewegungHilfe.Unterwegs(Ort.Eiger, 1966, 1); var g = u.Rechnung.G; var j = u.Welt.Jahr; int f = Feld(g, i => g.Spalten[i] == 3 && g.Randkluft[i] == 0 && Math.Max(g.Fels[i], g.Eis[i]) <= 2 && g.Lawinen[0][i] == 0 && g.LawinenHang[i] == 0 && g.Stein[i] == 0 && g.Serac[i] == 0 && g.Wechte[i] == 0 && g.WechteMittel[i] == 0 && g.WechteGross[i] == 0);
        var gut = Mensch(5, j, (Faehigkeit.Risiko, 9)); var schwach = Mensch(5, j, (Faehigkeit.Risiko, 1));
        var leute = new[] { gut, schwach }; var st = An(g, f, 2000, 0); var (tag, uhr) = Zeit(u.Rechnung.V, f, Heil, 1966, 7, 9, new[] { 10.0 }); var wurf = new Zufall("vorn"); const int n = 60000;
        foreach (int vorn in new[] { 0, 1 })
        {
            var a = u.Frage(leute, st, new Vorgehen(), tag, uhr, vorderster: vorn); var schlimm = new int[2];
            for (int i = 0; i < n; i++) { u.Welt.Spuren.Loesche(new[] { f }); var e = u.Versuche(leute, st, new Vorgehen(), tag, uhr, wurf, null, vorn); for (int k = 0; k < 2; k++) if (e.Stuecke[k].Unfaelle.Any(x => x.Ursache == Unfallursache.Spalte && x.Folge >= Unfallfolge.Schwer)) schlimm[k]++; }
            for (int k = 0; k < 2; k++) { double p = a.JeKletterer[k].Spalte; Console.WriteLine($"       vorn {vorn}, Platz {k}: gefragt {p:0.0000%}, gewürfelt {schlimm[k] / (double)n:0.0000%}"); Ist.Wahr(p > 0, "beide sind in Gefahr"); Nahe(p, schlimm[k] / (double)n, 4 * Math.Sqrt(p / n), $"Spalte, vorn {vorn}, Platz {k}"); }
        }
        Ist.Wahr(u.Frage(leute, st, new Vorgehen(), tag, uhr, vorderster: 1).JeKletterer[1].Spalte > 1.5 * u.Frage(leute, st, new Vorgehen(), tag, uhr).JeKletterer[0].Spalte, "mit dem Schwachen vorn ist es gefährlicher");
    }

    [Pruefung("gegend")]
    public static void B12_Egal_wer_zuerst_gerechnet_wird()
    {
        double Unten(bool obenZuerst)
        {
            var u = BewegungHilfe.Unterwegs(Ort.Eiger, 1966, 5); var g = u.Rechnung.G; var tag = new DateOnly(1966, 8, 1); int f = 0, hoch = 0;
            // Zwei Felder übereinander, unten mit Steinschlag
            for (f = 0; f < g.N; f++) if (g.Stein[f] > 0 && (hoch = Array.FindIndex(g.Nachbarn(f).ToArray(), x => g.Z[x] > g.Z[f] + 20)) >= 0 && g.Richtung[f] != 255) { hoch = g.Nachbarn(f).ToArray()[hoch]; u.Gefahren.Kletternde.Klettert(Zwei(5, u.Welt.Jahr), new[] { hoch }, tag, 9, 1); bool ja = u.Gefahren.Kletternde.Ueber(f, tag, 9.5, null); u.Gefahren.Kletternde.Laden(new JsonArray()); if (ja) break; }
            var unten = Zwei(5, u.Welt.Jahr); var st = An(g, f); if (obenZuerst) u.Gefahren.Kletternde.Klettert(Zwei(5, u.Welt.Jahr), new[] { hoch }, tag, 10, 1);
            double p = u.Frage(unten, st, new Vorgehen(), tag, 10).JeKletterer.Count > 0 ? u.Gefahren.Echt(f, tag, 10, unten.Select(x => x.Wer.Nummer).ToArray(), Kletternde.Zeit(tag, 10)).Stein : -1;
            // Wer schon vorher oben war, zählt aber
            if (obenZuerst) { u.Gefahren.Kletternde.Klettert(Zwei(5, u.Welt.Jahr), new[] { hoch }, tag, 9.5, 1); Nahe(2 * p, u.Gefahren.Echt(f, tag, 10, null, Kletternde.Zeit(tag, 10)).Stein, 1e-12, "wer vorher oben war, tritt Steine los"); }
            return p;
        }
        double a = Unten(true), b = Unten(false); Ist.Wahr(a > 0, "es kommen Steine"); Nahe(a, b, 0, "dieselbe Gefahr");
    }

    [Pruefung("gegend")]
    public static void C1_Lawine_ueber_eine_Wand()
    {
        var t = new Treffer(BewegungHilfe.Gefahren); var w = new Zufall("wand"); const int n = 400000;
        foreach (bool wand in new[] { true, false })
        {
            int tot = 0; for (int i = 0; i < n; i++) { var l = t.WirfLawine(wand, w); if (l.Folge == Unfallfolge.Tot || w.Random() >= t.Ueberlebt(l.Lage, 0, null)) tot++; }
            Nahe(tot / (double)n, t.LawineTot(wand, 0, null), .003, wand ? "über eine Wand" : "ohne Wand");
        }
    }

    [Pruefung("gegend")]
    public static void C3_Dauer_im_Mittel()
    {
        var welt = BewegungHilfe.Welt(Ort.Eiger, 1966, 1); var rechne = new Stellenrechnung(Regeln, new Verhaeltnisse(welt, Regeln)); var u = new Unterwegs(new Gefahrenlage(rechne, Probetouren.OhneGefahren), rechne, JahrTests.Daten["entscheiden_am_berg"]);
        var g = u.Rechnung.G; var j = u.Welt.Jahr; var wurf = new Zufall("dauer"); int f = Feld(g, i => g.Fels[i] == 6 && g.Eis[i] == 0 && g.Haken[i] == 2 && g.Fest[i] == 1 && g.Grat[i] == 0); var st = An(g, f);
        var (tag, uhr) = Zeit(u.Rechnung.V, f, Heil, 1966, 9, 10, new[] { 11.0 });
        // Risiko 7: gefragt wird ohne das Urteil, gewürfelt stürzt, wer die Gefahr falsch einschätzt, öfter (EICHEN-E). Gemessen wird deshalb mit richtigem Urteil
        Geher M(int koennen) => Mensch(koennen, j, (Faehigkeit.Risiko, 7)); Geher[] Paar(int koennen) => new[] { M(koennen), M(koennen) };
        foreach (var (wie, wer) in new[] { (new Vorgehen(), Paar(4)), (new Vorgehen { Seil = Seilart.OhneSeil }, Paar(4)), (new Vorgehen { Seil = Seilart.OhneSeil }, new[] { M(5) }), (new Vorgehen { Seil = Seilart.Gleichzeitig }, Paar(5)) })
        {
            foreach (var l in wer) l.Zuletzt = wie.Seil; var a = u.Frage(wer, st, wie, tag, uhr); double summe = 0; const int n = 20000;
            for (int i = 0; i < n; i++)
            {
                var lauf = new Stellenlauf();
                for (int v = 0; v < 5; v++) { Heile(wer, j); var e = u.Versuche(wer, st, wie, tag, uhr, wurf, lauf); summe += e.Stunden; if (e.Ausgang == Ausgang.Geschafft || e.Stuecke.Any(s => s.Unfaelle.Any(x => x.Folge >= Unfallfolge.Schwer))) break; }
            }
            Console.WriteLine($"       {wie.Seil}, {wer.Length} Leute, klappt {a.Klappt:0%}: gefragt {a.Stunden:0.00} h, gewürfelt {summe / n:0.00} h"); Nahe(summe / n, a.Stunden, a.Stunden * .05, "Dauer im Mittel");
        }
    }

    [Pruefung("gegend")]
    public static void C4_Stunde_fuer_Stunde()
    {
        // 37 Stunden mit Haken ab 11 Uhr. Die Steine kommen am Nachmittag öfter und in der Nacht seltener
        var u = BewegungHilfe.Unterwegs(Ort.Eiger, 1966, 3); var g = u.Rechnung.G; int f = Feld(g, i => g.Stein[i] > 0 && Math.Max(g.Fels[i], g.Eis[i]) <= 2 && g.Lawinen[0][i] == 0 && g.LawinenHang[i] == 0 && g.Spalten[i] == 0); var leute = Zwei(5, u.Welt.Jahr); var tag = new DateOnly(1966, 7, 20); var st = An(g, f, 60000, 0);
        var a = u.Frage(leute, st, new Vorgehen(), tag, 11); double nichts = 1, augen = u.Gefahren.Augen(Gefahrensorte.Stein, leute.Max(l => l.Koennen(Faehigkeit.Risiko))); var s = u.Treffer.Stein();       // wie beim Würfeln, wer Steinschlag erkennt, weicht aus (FIX-12)
        for (double t = 11; t < 11 + a.Stunden - 1e-9;) { double e = Math.Min(11 + a.Stunden, Math.Floor(t + 1e-9) + 1); nichts *= 1 - u.Gefahren.Echt(f, tag, t).Stein * augen * (e - t) * (s.Tot + s.Schwer); t = e; }
        Ist.Wahr(a.Stunden > 12, "es dauert über die Nacht"); Nahe(1 - nichts, a.JeKletterer[0].Stein, 1e-9, "jede Stunde zählt für sich"); Ist.Wahr(Math.Abs(a.JeKletterer[0].Stein / (u.Gefahren.Echt(f, tag, 3).Stein * a.Stunden * (s.Tot + s.Schwer)) - 1) > .1, "das ist nicht eine Nachtstunde mal alle");
    }

    [Pruefung("gegend")]
    public static void C11_Hoehe_des_Felds()
    {
        var u = BewegungHilfe.Unterwegs(Ort.Eiger, 1966, 1); var g = u.Rechnung.G; var weg = Weg.Auf(g, g.Route("ROUTE_EIGER_WEST_FLANK")!, u.Regeln); var leute = Zwei(8, u.Welt.Jahr); var w = new Zufall("hoehe"); var tag = new DateOnly(1966, 8, 5); int da = 0;
        foreach (var st in weg.Stellen)
        {
            if (st.Klettern) continue; var e = u.Versuche(leute, st, new Vorgehen(), tag, 8, w); if (e.Ausgang == Ausgang.NichtMoeglich) continue; da++;
            foreach (var s in e.Stuecke) { Nahe(g.Z[s.FeldBis], s.HoeheBis, 0, "Höhe am Ende"); Nahe(g.Z[s.FeldVon], s.HoeheVon, 0, "Höhe am Anfang"); }
        }
        Ist.Wahr(da > 10, "genug Stellen");
    }

    [Pruefung]
    public static void B1_Eigene_Haken_auf_Routen_die_es_noch_nicht_gibt()
    {
        foreach (var (gegend, jahr) in new[] { (Ort.Yosemite, 1963), (Ort.Yosemite, 1975), (Ort.Eiger, 1963), (Ort.Eiger, 1975) })
        {
            int routen = 0; var g0 = Probenhilfe.Gelaende(gegend);
            foreach (var r in g0.Routen)
            {
                if (r.OhneLinie || r.Felder.Length < 2) continue;
                var u = BewegungHilfe.Unterwegs(gegend, jahr); var g = u.Rechnung.G; var stecken = u.Rechnung.Stecken!; var weg = Weg.Auf(g, g.Route(r.Id)!, u.Regeln);
                if (weg.Stellen.FirstOrDefault(x => x.Klettern && x.Glieder.Any(y => stecken.MitHaken(y.Feld) && u.Rechnung.Risse(y.Feld) != 4)) is not { } st) continue;
                routen++; var felder = weg.Stellen.SelectMany(x => x.Glieder).Select(x => x.Feld).Distinct().ToArray(); int Gut() => felder.Sum(f => stecken.An(f).Gut); int plaetze = stecken.Plaetze(g.Route(r.Id)!, jahr).Count(x => !x.Glatt && !x.Sicherung);
                if (plaetze == 0) continue;
                stecken.Setzt(st, 500, 0); Ist.Wahr(felder.Any(f => stecken.An(f) is { Gut: > 0, Bohrhaken: false }), $"{gegend} {jahr}, {r.Id}: die eigenen Haken stecken");
                // Und nach dem Laden auch
                if (routen % 5 != 1) continue;
                int vorher = Gut(); var neu = BewegungHilfe.Unterwegs(gegend, jahr).Rechnung.Stecken!; neu.Laden((JsonObject)JsonNode.Parse(stecken.Speichern().ToJsonString())!); Ist.Gleich(vorher, felder.Sum(f => neu.An(f).Gut), "nach dem Laden gleich");
            }
            Ist.Wahr(routen > 10, "genug Routen");
        }
    }

    [Pruefung("gegend")]
    public static void B3_Nach_dem_Laden_steckt_genau_gleich_viel()
    {
        var u = BewegungHilfe.Unterwegs(Ort.Yosemite, 1963); var g = u.Rechnung.G; var weg = Weg.Auf(g, g.Route("ROUTE_EL_CAPITAN_THE_NOSE")!, u.Regeln); var st = weg.Stellen.First(x => x.Klettern); var stecken = u.Rechnung.Stecken!; var felder = weg.Stellen.SelectMany(x => x.Glieder).Select(x => x.Feld).Distinct().ToArray();
        foreach (double n in new[] { 8.99954, 53.99998, 1.99982, 0.9996, .33333333 })
        {
            stecken.Setzt(st, n, n / 3); var neu = BewegungHilfe.Unterwegs(Ort.Yosemite, 1963).Rechnung.Stecken!; string stand = stecken.Speichern().ToJsonString(); neu.Laden((JsonObject)JsonNode.Parse(stand)!);
            Ist.Gleich(felder.Sum(f => stecken.An(f).Gut), felder.Sum(f => neu.An(f).Gut), "gleich viele Haken"); Ist.Gleich(stand, neu.Speichern().ToJsonString(), "derselbe Spielstand");
        }
    }

    [Pruefung("gegend")]
    public static void C2_Frisch_ausgebessert_ist_gut()
    {
        var u = BewegungHilfe.Unterwegs(Ort.Eiger, 1966); var g = u.Rechnung.G; var weg = Weg.Auf(g, g.Route("ROUTE_EIGER_WEST_FLANK")!, u.Regeln); var tag = new DateOnly(1966, 1, 5); int schlecht = 0, alle = 0;
        foreach (var st in weg.Stellen) u.Fixseile.Lege(st, tag);
        var heute = tag.AddDays(210); foreach (var st in weg.Stellen) u.Fixseile.BessereAus(st, heute);
        foreach (var st in weg.Stellen) foreach (var s in u.Fixseile.An(st, heute)) { alle++; if (s.Zustand != Geraetezustand.Gut) schlecht++; }
        Ist.Wahr(alle > 30, "genug Seile"); Ist.Gleich(0, schlecht, "frisch ausgebessert"); foreach (var st in weg.Stellen) u.Fixseile.An(st, heute.AddDays(400)); Ist.Wahr(u.Fixseile.Stuecke.Any(s => s.Zustand != Geraetezustand.Gut), "danach altern sie weiter");
    }

    /// <summary>Ein Lawinenhang mit viel frischem Schnee an einem Wintertag am Eiger.</summary>
    private static (uint Hang, int Feld, DateOnly Tag) VollerHang(Unterwegs u, double cm = 40, Func<uint, bool>? passt = null)
    {
        var g = u.Rechnung.G;
        for (var t = new DateOnly(1966, 1, 5); ; t = t.AddDays(1)) for (int f = 0; f < g.N; f += 37) if (g.LawinenHang[f] != 0 && passt?.Invoke(g.LawinenHang[f]) != false && u.Rechnung.V.Schnee(t, 10).Neuschnee(f) >= cm) return (g.LawinenHang[f], f, t);
    }

    [Pruefung("gegend")]
    public static void B9_Nach_der_Lawine_ist_der_Hang_sofort_leer()
    {
        var u = BewegungHilfe.Unterwegs(Ort.Eiger, 1966); var v = u.Rechnung.V; var (hang, f, tag) = VollerHang(u); double voll = v.Schnee(tag, 10.5).Neuschnee(f);
        u.Welt.Schnee.Abgegangen(hang, tag, 10 + 40 / 60.0);
        Nahe(voll, v.Schnee(tag, 10.5).Neuschnee(f), 1e-9, "vorher ist er voll"); Ist.Wahr(v.Schnee(tag, 10.7).Neuschnee(f) < .5, "danach sofort leer"); Ist.Wahr(v.Schnee(tag, 10.99).Neuschnee(f) < .5, "die ganze Stunde lang"); Ist.Wahr(v.Schnee(tag, 11.01).Neuschnee(f) < 3, "und danach auch"); Nahe(voll, v.Schnee(tag, 10.5).Neuschnee(f), 1e-9, "wer nach vorher fragt, bekommt vorher");
        // Ein zweites Mal derselbe Hang, ohne und mit einer Frage dazwischen
        double Zweimal(bool fragen)
        {
            var w = BewegungHilfe.Unterwegs(Ort.Eiger, 1966); var x = w.Rechnung.V; var t = tag.AddDays(5); w.Welt.Schnee.Abgegangen(hang, tag, 8); x.Schnee(t, 12.2).Neuschnee(f); w.Welt.Schnee.Abgegangen(hang, t, 10); if (fragen) x.Schnee(t, 15).Neuschnee(f); return x.Schnee(t, 12.2).Neuschnee(f);
        }
        Nahe(Zweimal(true), Zweimal(false), 0, "eine Frage dazwischen ändert nichts");
    }

    [Pruefung("gegend")]
    public static void B11_Eine_kurze_Warnung_loescht_keine_lange()
    {
        var w = BewegungHilfe.Welt(Ort.Yosemite, 1963, 1); double[] s = new double[w.Gelaende.N], g = new double[w.Gelaende.N]; var feld = new[] { 100 };
        EigeneKarte Karte(string wer) { var k = new EigeneKarte(w.Gelaende.Berg, wer); k.Lerne(feld, 2); return k; }
        double Gef(EigeneKarte k, int tag) { k.Schaetze(new Blick(), w.Regeln, tag, s, g); return g[100]; }
        double ohne = Gef(Karte("a"), 1);
        var a = Karte("a"); a.Passiert(feld, 100, Abgang.Serac, w.Regeln); a.Passiert(feld, 110, Abgang.Steinschlag, w.Regeln);
        foreach (int t in new[] { 112, 125, 3000 }) Nahe(Math.Min(10, ohne + 3), Gef(a, t), 1e-9, "nach einem Serac drei Stufen für immer");
        var b = Karte("a"); b.Passiert(feld, 100, Abgang.Spalte, w.Regeln); b.Passiert(feld, 110, Abgang.Lawine, w.Regeln); double stark = Gef(b, 111);
        Nahe(Math.Min(10, ohne + 2), Gef(b, 3000), 1e-9, "eine Spalte für immer zwei"); Ist.Wahr(stark >= Gef(b, 3000), "solange beide gelten, zählt die stärkere");
        // Nach dem Laden und beim Erzählen genauso
        var c = EigeneKarte.Laden((JsonObject)JsonNode.Parse(b.Speichern().ToJsonString())!, w.Gelaende.Berg, b.Szene); foreach (int t in new[] { 111, 3000 }) Nahe(Gef(b, t), Gef(c, t), 0, "nach dem Laden");
        var d = Karte("a"); d.Passiert(feld, 110, Abgang.Serac, w.Regeln); var e = Karte("a"); e.Passiert(feld, 120, Abgang.Steinschlag, w.Regeln); d.ErzaehltVon(e); Nahe(Math.Min(10, ohne + 3), Gef(d, 3000), 1e-9, "auch Erzähltes löscht nichts");
    }

    [Pruefung("gegend")]
    public static void K25_So_oft_erkennt_man_eine_Gefahr()
    {
        var r = BewegungHilfe.Welt(Ort.Eiger, 1966, 1).Regeln;
        foreach (var (k, p) in new[] { (1, .20), (2, .35), (3, .50), (5, .6667), (8, .89), (9, .95), (10, 1.0) }) Nahe(p, r.Erkennt(k), 1e-9, $"Risikoeinschätzung {k}");
    }

    [Pruefung("gegend")]
    public static void K8_Ein_leerer_Hang_ist_ruhig()
    {
        var u = BewegungHilfe.Unterwegs(Ort.Eiger, 1966); var g = u.Rechnung.G; var ge = u.Gefahren;
        // Seit den neuen Karten (WETTER 3) hat nicht mehr jeder Hang ein Feld, das nur er trifft
        bool Allein(uint h, int i) => g.LawinenHang[i] == h && g.Lawinen[2][i] == 1 && g.Lawinen[3][i] == 1;
        var mit = new HashSet<uint>(); for (int i = 0; i < g.N; i++) if (g.LawinenHang[i] != 0 && Allein(g.LawinenHang[i], i)) mit.Add(g.LawinenHang[i]);
        var (hang, _, tag) = VollerHang(u, passt: mit.Contains);
        // Ein Feld in diesem Hang, das nur er trifft
        int f = Feld(g, i => Allein(hang, i)); double vorher = ge.LawinenJeTag(f, tag, 10); Ist.Wahr(vorher > 1e-6, "vorher kommt manchmal eine");
        u.Welt.Schnee.Abgegangen(hang, tag, 11); Nahe(vorher, ge.LawinenJeTag(f, tag, 10), 1e-15, "bis dahin wie immer"); double danach = ge.LawinenJeTag(f, tag, 12); Ist.Wahr(danach < vorher / 50, $"danach ist er ruhig (vorher {vorher}, danach {danach})");
        // Mit neuem Schnee kommt die Gefahr wieder, aber nie mehr als ohne den Abgang
        var frisch = BewegungHilfe.Unterwegs(Ort.Eiger, 1966).Gefahren; bool wieder = false;
        for (int d = 1; d < 60; d++) { double a = ge.LawinenJeTag(f, tag.AddDays(d), 12), b = frisch.LawinenJeTag(f, tag.AddDays(d), 12); Ist.Wahr(a <= b + 1e-15, "nie gefährlicher als ohne Abgang"); wieder |= a > danach * 5; }
        Ist.Wahr(wieder, "mit neuem Schnee kommt sie wieder");
        // Trifft einen eine Lawine von oben, ist danach der Hang leer, aus dem sie kam
        int unten = Feld(g, i => g.LawinenHang[i] == 0 && g.Lawinen[0][i] > 0 && i % 50 == 0 && ge.Haenge.Ueber(i).Any(h => ge.Haenge.Trifft(h, i, Lawinenstufe.Ruhig))); uint woher = ge.Hang(unten, tag, 12); Ist.Wahr(woher != 0, "ein Hang darüber war es"); Ist.Gleich(woher, ge.Hang(unten, tag, 12.4), "in derselben Stunde immer derselbe");
    }

    [Pruefung]
    public static void K8_Die_Bahn_passt_zur_Karte()
    {
        // In der Karte steht je Feld nur die Zahl der Hänge. Die nachgerechneten Bahnen müssen dazu passen
        foreach (string gegend in new[] { Ort.Eiger, Ort.Yosemite })
        {
            var u = BewegungHilfe.Unterwegs(gegend, 1966); var g = u.Rechnung.G; var h = u.Gefahren.Haenge; var w = new Zufall("bahn"); int da = 0, gefunden = 0; double summe = 0, karte = 0;
            for (int i = 0; i < 400000 && da < 300; i++)
            {
                int f = (int)w.RandInt(0, g.N - 1); if (g.Lawinen[3][f] == 0 || g.LawinenHang[f] != 0) continue;
                da++; var l = h.Ueber(f).Where(x => h.Trifft(x, f, Lawinenstufe.SehrGross)).ToArray(); if (l.Length > 0) gefunden++; summe += l.Length; karte += g.Lawinen[3][f];
            }
            Console.WriteLine($"       {gegend}: {da} Felder unter Hängen, bei {gefunden / (double)Math.Max(1, da):0%} ein Hang gefunden, im Schnitt {summe / Math.Max(1, da):0.0}, laut Karte {karte / Math.Max(1, da):0.0}");
            if (da > 100) Ist.Wahr(gefunden > da * .8, "fast überall findet sich der Hang");
        }
    }

    private static Lagerbuch Lager(Unterwegs u) { var b = new Lagerbuch(u.Welt, new Lagerregeln(JahrTests.Daten["lager"]), .04); u.Lager = () => b; return b; }

    [Pruefung("gegend")]
    public static void B8_Die_Lawine_reisst_das_Lager_mit()
    {
        var u = BewegungHilfe.Unterwegs(Ort.Eiger, 1966); var g = u.Rechnung.G; var buch = Lager(u); var (hang, f, tag) = VollerHang(u); var st = An(g, f, 280, 0); var w = new Zufall("lager");
        var hier = buch.Baue(f, 1, tag.AddDays(-2), 2); int daneben = Feld(g, i => g.LawinenHang[i] == hang && i != f), fern = Feld(g, i => g.Lawinen[3][i] == 0 && g.Serac[i] == 0); var auch = buch.Baue(daneben, 2, tag.AddDays(-2), 1); var weit = buch.Baue(fern, 3, tag.AddDays(-2), 1); u.Fixseile.Lege(An(g, daneben), tag.AddDays(-1));
        bool abgegangen = false;
        for (int i = 0; i < 200000 && !abgegangen; i++) { var leute = Zwei(5, u.Welt.Jahr); var e = u.Versuche(leute, st, new Vorgehen(), tag, 10, w); Ist.Wahr(e.Ausgang != Ausgang.NichtMoeglich, "sie gehen dort"); abgegangen = e.Stuecke.Any(s => s.Unfaelle.Any(x => x.Ursache == Unfallursache.Lawine)); if (!abgegangen) Ist.Wahr(!hier.Weg, "ohne Lawine steht es"); }
        Ist.Wahr(abgegangen, "sie lösen eine aus"); Ist.Wahr(hier.Weg, "das Lager am selben Platz ist weg"); Ist.Wahr(auch.Weg, "und das im selben Hang auch"); Ist.Gleich(0, u.Fixseile.Anzahl, "samt den Seilen"); Ist.Wahr(!weit.Weg, "eins woanders steht noch");
        // Der Rechenkern verbindet beides von selbst
        using var kern = new Spielkern(Ort.Wurzel(), 5); kern.Starte(); kern.Betrete(Ort.Yosemite); kern.BaueWelt(1975); Ist.Wahr(ReferenceEquals(kern.Unterwegs.Lager!(), kern.Lagerbuch), "im Spiel hängt es zusammen");
    }

    [Pruefung("gegend")]
    public static void K7_Lager_ohne_Leute_trifft_es_auch()
    {
        // Lager unter Seracs und in Lawinenbahnen, niemand da. Einen Winter lang Tag für Tag, und noch einmal in Stücken
        (Unterwegs U, Lagerbuch B, List<Bergereignis> E) Winter(double[] teile)
        {
            var u = BewegungHilfe.Unterwegs(Ort.Eiger, 1966); var g = u.Rechnung.G; var b = Lager(u); var tag = new DateOnly(1966, 1, 1);
            foreach (int f in Enumerable.Range(0, g.N).OrderByDescending(i => g.Serac[i]).Take(25).Concat(Enumerable.Range(0, g.N).OrderByDescending(i => g.Lawinen[1][i]).Take(25))) { b.Baue(f, 1, tag, 1); u.Fixseile.Lege(An(g, f), tag); }
            for (int i = 0; i < 40; i++) b.Baue(Feld(g, x => x > i * 1000 && g.Serac[x] == 0 && g.Lawinen[3][x] == 0 && g.Stein[x] == 0 && g.WechteMittel[x] == 0 && g.WechteGross[x] == 0), 2, tag, 1);
            var e = new List<Bergereignis>(); for (int d = 0; d < 90; d++) { double ab = 0; foreach (double h in teile) { e.AddRange(u.AmBerg(tag.AddDays(d), ab, h)); ab += h; } } return (u, b, e);
        }
        var a = Winter(new[] { 24.0 }); var c = Winter(new[] { 5.3, 2.7, 9, 7 }); int weg = a.B.Alle.Count(l => l.Weg);
        Console.WriteLine($"       {weg} von 50 gefährdeten Lagern weg, {a.E.Count} Ereignisse: {string.Join(", ", a.E.GroupBy(x => x.Was).Select(x => $"{x.Key} {x.Count()}"))}"); Ist.Wahr(weg > 5, "es trifft auch leere Lager"); Ist.Wahr(a.B.Alle.Where(l => l.Besitzer == 2).All(l => !l.Weg), "wo nichts herunterkommt, passiert nichts"); Ist.Wahr(a.E.Sum(x => x.Seile) > 5, "und ihre Fixseile");
        Ist.Folge(a.E.Select(x => (x.Tag, Math.Round(x.Uhr, 6), x.Feld, x.Was, x.Seile, x.Lager.Count)).ToArray(), c.E.Select(x => (x.Tag, Math.Round(x.Uhr, 6), x.Feld, x.Was, x.Seile, x.Lager.Count)).ToArray(), "egal, wie man den Tag aufteilt");
        // Wer zur selben Zeit dort ist, erlebt dasselbe
        var eis = a.E.First(x => x.Was == Einschlag.Serac); var v = BewegungHilfe.Unterwegs(Ort.Eiger, 1966); var buch = Lager(v); var lager = buch.Baue(eis.Feld, 1, eis.Tag.AddDays(-1), 1); var r = v.Warte(Zwei(5, v.Welt.Jahr), eis.Feld, eis.Tag, eis.Uhr - .4, .8, new Zufall(3));
        Ist.Wahr(r.Stuecke.SelectMany(s => s.Unfaelle).Any(x => x.Ursache == Unfallursache.Eisschlag && Math.Abs(x.Stunde - .4) < 1e-6), "derselbe Eisschlag trifft auch die Leute"); Ist.Wahr(lager.Weg, "und das Lager, in dem sie sitzen");
    }

    [Pruefung("gegend")]
    public static void K12_Fixseile_reissen_im_Steinschlag_und_liegen_unter_Schnee()
    {
        var u = BewegungHilfe.Unterwegs(Ort.Eiger, 1966); var g = u.Rechnung.G; var tag = new DateOnly(1966, 6, 1); int f = Enumerable.Range(0, g.N).OrderByDescending(i => g.Lawinen[3][i] == 0 && g.Serac[i] == 0 ? g.Stein[i] : 0).First(); var st = An(g, f, 100); int gelegt = u.Fixseile.Lege(st, tag), steine = 0;
        for (int d = 0; d < 400 && u.Fixseile.Anzahl > 0; d++) steine += u.AmBerg(tag.AddDays(d), 0, 24).Count(x => x.Was == Einschlag.Stein && x.Seile == 1);
        Ist.Gleich(gelegt, steine, "jeder Treffer reißt ein Stück ab"); Ist.Wahr(!u.Fixseile.Liegt(st), "danach hängt dort keins mehr");
        // Viel Neuschnee begräbt sie. Wer als Erster kommt, gräbt sie aus, danach geht es wie vorher, auch nach dem Laden
        var (_, hf, voll) = VollerHang(u, 45); int firn = Feld(g, i => u.Rechnung.IstFirn(i) && Math.Max(g.Fels[i], g.Eis[i]) == 3 && u.Rechnung.V.Schnee(voll, 10).Cm(i) >= 35); var hang = An(g, firn); var leute = Zwei(7, u.Welt.Jahr); var am = new Vorgehen { AmFixseil = true }; var w = new Zufall("graben");
        u.Fixseile.Lege(hang, voll.AddDays(-20)); double unter = u.Plane(leute, hang, am, voll, 10).Stunden; u.Fixseile.Lege(hang, voll); double frei = u.Plane(leute, hang, am, voll, 10).Stunden; Nahe(frei * (1 + 1.8 * .5), unter, 1e-9, "Ausgraben dauert halb so lang wie neu legen");
        u.Fixseile.Lege(hang, voll.AddDays(-20)); while (u.Versuche(leute, hang, am, voll, 10, w).Ausgang != Ausgang.Geschafft) leute = Zwei(7, u.Welt.Jahr); Nahe(frei, u.Plane(leute, hang, am, voll, 15).Stunden, frei * .3, "ausgegraben");
        var neu = BewegungHilfe.Unterwegs(Ort.Eiger, 1966); neu.Fixseile.Laden((JsonObject)JsonNode.Parse(u.Fixseile.Speichern().ToJsonString())!); Nahe(u.Plane(leute, hang, am, voll, 15).Stunden, neu.Plane(leute, hang, am, voll, 15).Stunden, 1e-9, "auch nach dem Laden");
        // Ältere Spielstände ohne diese Angabe
        var alt = (JsonObject)JsonNode.Parse(u.Fixseile.Speichern().ToJsonString())!; foreach (var x in alt["stuecke"]!.AsArray()) x!.AsArray().RemoveAt(6); neu.Fixseile.Laden(alt); Ist.Gleich(u.Fixseile.Anzahl, neu.Fixseile.Anzahl, "alte Stände");
    }

    private static Geher Zustand(Weltjahr j, int koennen, params (string, double)[] stand) { var m = Mensch(koennen, j); return new Geher(m.Wer, KoerperHilfe.Neu(m.Wer, stand), m.Ausstattung); }

    [Pruefung("gegend")]
    public static void K9_Stuetzen()
    {
        var u = BewegungHilfe.Unterwegs(Ort.Eiger, 1966); var g = u.Rechnung.G; var j = u.Welt.Jahr; int flach = Feld(g, i => g.Fels[i] == 0 && g.Eis[i] == 0 && g.Spalten[i] == 0 && g.LawinenHang[i] == 0 && g.Lawinen[3][i] == 0 && g.Stein[i] == 0 && g.Serac[i] == 0), eins = Feld(g, i => Math.Max(g.Fels[i], g.Eis[i]) == 1); var tag = new DateOnly(1966, 7, 20); var w = new Zufall("stuetzen");
        Geher Benommen() { var x = Zustand(j, 5, ("kalt", 20)); for (double v = 20; x.Koerper.Gehen.Kann != Kann.NurGestuetzt && v < 100; v += 2) x = Zustand(j, 5, ("kalt", v)); return x; }
        var krank = Benommen(); Ist.Gleich(Kann.NurGestuetzt, krank.Koerper.Gehen.Kann, "er kann nur gestützt gehen"); var stark = Mensch(8, j); var schwach = Mensch(4, j); var st = An(g, flach, 100, 0);
        // Allein geht es nicht, mit einem Helfer schon
        Ist.Gleich(Hindernis.KannNichtMehr, u.Versuche(new[] { krank }, st, new Vorgehen(), tag, 10, w).Hindernis, "allein nicht"); var drei = new[] { schwach, krank, stark }; var e = u.Versuche(drei, st, new Vorgehen(), tag, 10, w); Ist.Gleich(Ausgang.Geschafft, e.Ausgang, "gestützt geht es");
        Ist.Wahr(e.Stuecke[1].WirdGestuetzt && e.Stuecke[2].Stuetzt && !e.Stuecke[0].Stuetzt, "der Kräftigste hält ihn"); Ist.Wahr(e.Stuecke[2].LastAnteil >= 1, "und zahlt wie mit voller Last"); Nahe(0, e.Stuecke[0].LastAnteil, 0, "der Dritte nicht");
        Ist.Wahr(KoerperHilfe.Regeln.Kosten(stark.Koerper, e.Stuecke[2]) > KoerperHilfe.Regeln.Kosten(stark.Koerper, e.Stuecke[2] with { LastAnteil = 0 }) * 1.2, "das kostet ihn Energie");
        double allein = Math.Max(u.Rechnung.GehStunden(krank, st, tag, 10), u.Rechnung.GehStunden(stark, st, tag, 10)); Nahe(Math.Max(2 * allein, u.Rechnung.GehStunden(schwach, st, tag, 10)), e.Stunden, 1e-9, "beide doppelt so lang"); Nahe(e.Stunden, u.Frage(drei, st, new Vorgehen(), tag, 10).Stunden, 1e-9, "die Abfrage sagt dasselbe");
        // Ab Wert 1 geht es nicht mehr, und jeder braucht seinen eigenen Helfer
        Ist.Gleich(Hindernis.KannNichtMehr, u.Versuche(drei, An(g, eins, 100, 0), new Vorgehen(), tag, 10, w).Hindernis, "ab Wert 1 nicht"); Ist.Gleich(Hindernis.KannNichtMehr, u.Versuche(new[] { krank, Benommen(), stark }, st, new Vorgehen(), tag, 10, w).Hindernis, "zwei Helfer für zwei");
    }

    [Pruefung("gegend")]
    public static void K10_Etwas_faellt_herunter()
    {
        var welt = BewegungHilfe.Welt(Ort.Eiger, 1966, 1); var rechne = new Stellenrechnung(Regeln, new Verhaeltnisse(welt, Regeln)); var u = new Unterwegs(new Gefahrenlage(rechne, Probetouren.OhneGefahren), rechne, JahrTests.Daten["entscheiden_am_berg"]); var g = rechne.G; var j = u.Welt.Jahr; var w = new Zufall("verliert");
        int fels = Feld(g, i => g.Fels[i] == 8 && g.Eis[i] == 0 && g.Haken[i] == 2), eis = Feld(g, i => g.Eis[i] == 4 && g.Fels[i] == 0); const int n = 20000;
        (Dictionary<string, int> Was, int Fehl) Zaehle(int feld, int koennen, params (string, double)[] stand)
        {
            var (tag, uhr) = Zeit(rechne.V, feld, Heil, 1966, 6, 10, new[] { 11.0 }); var was = new Dictionary<string, int>(); int fehl = 0; var leute = new[] { Zustand(j, koennen, stand), Zustand(j, koennen, stand) }; var st = An(g, feld);
            for (int i = 0; i < n; i++) { Heile(leute, j); var e = u.Versuche(leute, st, new Vorgehen(), tag, uhr, w); fehl += e.Stuecke.Count(s => s.Fehlversuche > 0 && !s.Tot); foreach (var s in e.Stuecke) if (s.Verloren is { } v) { Ist.Wahr(s.Fehlversuche > 0, "nur nach einem Fehlversuch"); was[v] = was.GetValueOrDefault(v) + 1; } }
            return (was, fehl);
        }
        void Oft(int feld, double soll, string anderes, params (string, double)[] stand)
        {
            var (was, fehl) = Zaehle(feld, 3, stand); double oft = was.Values.Sum() / (double)fehl; Console.WriteLine($"       {fehl} Fehlversuche, {oft:0.0%} verloren: {string.Join(", ", was.Select(x => x.Key + " " + x.Value))}"); Ist.Wahr(fehl > 5000, "genug Fehlversuche"); Nahe(soll, oft, 5 * Math.Sqrt(soll / fehl), "so oft"); Ist.Wahr(was.Keys.OrderBy(x => x).SequenceEqual((feld == eis ? new[] { Teil.Handschuh, Teil.Brille, anderes } : new[] { Teil.Handschuh, anderes }).OrderBy(x => x)), "was man in der Hand hat, auf Eis auch die Brille"); Nahe(feld == eis ? 1 / 3.0 : .5, was[anderes] / (double)was.Values.Sum(), .12, "beides gleich oft");
        }
        double taub = 0; for (double v = 1; v < 400 && taub == 0; v += 1) if (Zustand(j, 5, ("haende", v)).Koerper.TaubeHaende) taub = v; Ist.Wahr(taub > 0, "taube Hände");
        Oft(fels, .02, Teil.Hammer); Oft(eis, .02, Teil.Pickel); Oft(fels, .05, Teil.Hammer, ("haende", taub));
        // Was weg ist, fehlt
        var a = Mensch(5, j); a.Ausstattung.Verliere(Teil.Pickel); Ist.Wahr(!a.Ausstattung.Hat(Teil.Pickel) && a.Ausstattung.Verloren.Contains(Teil.Pickel), "der Pickel fehlt");
    }

    [Pruefung("gegend")]
    public static void K13_Weiches_Eis_und_blankes_Eis()
    {
        var u = BewegungHilfe.Unterwegs(Ort.Eiger, 1975); var g = u.Rechnung.G; var v = u.Rechnung.V; var j = u.Welt.Jahr; var leute = Zwei(6, j); int eis = Feld(g, i => u.Rechnung.IstEis(i) && g.Eis[i] == 5 && g.Fels[i] == 0);
        double Haelt(Func<Wetterlage, bool> so) { var (t, h) = Zeit(v, eis, so, 1975); return u.Sicherung.Legt(leute, leute[0], new Punktstand(1, eis, double.NaN, 1), t, h, Gangart.Normal).Haelt; }
        double kalt = Haelt(w => w.Grad < -2), warm = Haelt(w => w.Grad > 1); Nahe(.95, kalt, 1e-9, "im kalten Eis 95 von 100"); Nahe(.95 * .6, warm, 1e-9, "im weichen nur 0,6-mal so oft");
        // Firn unter der Schneegrenze, auf dem kein Schnee mehr liegt, ist blank und kostet einen Punkt
        int firn = Feld(g, i => u.Rechnung.IstFirn(i) && g.Eis[i] == 4 && g.Fels[i] == 0 && g.Z[i] < v.Schneegrenze(8) - 50); var wer = Mensch(6, j); DateOnly blank = default; for (var t = new DateOnly(1975, 8, 1); t.Month < 10; t = t.AddDays(1)) if (v.Schnee(t, 3).Stufe(firn) == Schneestufe.Keiner && v.Um(firn, t, 3) is { Gefroren: true, Schlimm: false, Grad: > -20 }) { blank = t; break; }
        Ist.Wahr(blank != default, "so ein Tag kommt vor"); Ist.Wahr(v.Ausgeapert(firn, blank, 3) && !u.Rechnung.NochFirn(firn, blank, 3), "ausgeapert"); Ist.Gleich(Untergrund.Blankeis, u.Rechnung.Boden(firn, blank, 3), "auch für die Füße"); Ist.Wahr(!v.Ausgeapert(firn, new DateOnly(1975, 2, 1), 3), "im Winter nicht");
        double soll = u.Regeln.KoennenEis.Eis * wer.Koennen(Faehigkeit.Eis, 4) + u.Regeln.KoennenEis.Kraft * wer.Koennen(Faehigkeit.Kraft, 4) - u.Regeln.Schwere(4); wer.KenntWeg = true; var x = u.Rechnung.Summe(wer, firn, blank, 3); Nahe(soll - 1, x.Eis, 1e-9, "ein Punkt weniger");
        Nahe(0, u.Sicherung.FaengtSich(wer, firn, blank, 3), 0, "auf blankem Eis fängt sich keiner");
    }

    [Pruefung("gegend")]
    public static void K17_Eine_Route_einueben()
    {
        var u = OhneHaken(Ort.Yosemite, 1975); var g = u.Rechnung.G; var p = u.Regeln.Punkte; var j = u.Welt.Jahr;
        foreach (var (e, soll) in new[] { (new Einuebung(0), 0.0), (new Einuebung(0, false, true), .25), (new Einuebung(0, true), .5), (new Einuebung(7), .75), (new Einuebung(30), 1), (new Einuebung(91), 1.5), (new Einuebung(365), 2), (new Einuebung(1095), 2.5), (new Einuebung(5000), 2.5), (new Einuebung(18.5), .875) }) Nahe(soll, p.Geuebt(e), .0001, $"{e}");
        int acht = Feld(g, i => g.Fels[i] == 8 && g.Eis[i] == 0), sechs = Feld(g, i => g.Fels[i] == 6 && g.Eis[i] == 0); var tag = new DateOnly(1975, 7, 10); var er = Mensch(7, j); Stelle In(int f, string route) => new() { Nr = 0, Glieder = new[] { new Glied(f, 100, 100) }, LaengeM = 100, Hoehenmeter = 100, Wert = g.Fels[f], Gefahr = 0, Ort = -1, Minuten = 0, Linie = route };
        double vorher = u.Rechnung.Summe(er, In(acht, "A"), tag, 11).Summe, leicht = u.Rechnung.Summe(er, In(sechs, "A"), tag, 11).Summe; er.Geuebt["A"] = new Einuebung(365);
        Nahe(vorher + 2, u.Rechnung.Summe(er, In(acht, "A"), tag, 11).Summe, 1e-9, "ein Jahr geübt, zwei Punkte"); Nahe(vorher, u.Rechnung.Summe(er, In(acht, "B"), tag, 11).Summe, 1e-9, "auf einer anderen Route nichts"); Nahe(leicht + .5, u.Rechnung.Summe(er, In(sechs, "A"), tag, 11).Summe, 1e-9, "bis Grad 6 höchstens ein halber"); er.Geuebt.Clear();
        // Die Tabelle: eine Stelle im 8er mit Fels 7 klappt am Seil in 50 %, eingeübt in 97 %
        double Klappt(Einuebung e) { er.Geuebt["A"] = e; return u.Plane(new[] { er, Mensch(7, j) }, In(acht, "A"), new Vorgehen(), tag, 11).Leute[0].Klappt; }
        if (Math.Abs(vorher + 1) < 1e-9) { Nahe(.5, Klappt(new Einuebung(0)), .01, "nie gesehen"); Nahe(.70, Klappt(new Einuebung(0, true)), .02, "einmal geklettert"); Nahe(.85, Klappt(new Einuebung(30)), .02, "ein Monat"); Nahe(.97, Klappt(new Einuebung(365)), .02, "ein Jahr"); }
        else throw new PruefungFehlt($"die Stelle soll einen Punkt zu schwer sein, ist {vorher}");
    }

    [Pruefung("gegend")]
    public static void K18_Fels_und_Eis_im_Jahr()
    {
        var u = BewegungHilfe.Unterwegs(Ort.Eiger, 1966); var g = u.Rechnung.G; var v = u.Rechnung.V; var r = u.Regeln.Eisanteil; Nahe(.6, r.Anteil(.3, 1), 1e-4, "aus 30 werden im Winter 60 Prozent"); Nahe(.3, r.Anteil(.3, 0), 0, "im Sommer wie in der Karte"); Nahe(0, r.Anteil(.3, -1), 0, "im trockenen August reiner Fels");
        int f = Enumerable.Range(0, g.N).Where(i => g.Fels[i] >= 3 && g.Eis[i] >= 3 && g.AnteilEis[i] is >= 20 and <= 60).MinBy(i => g.Z[i]); double karte = g.AnteilEis[f] / 100.0, winter = v.Eisanteil(f, new DateOnly(1966, 1, 20), 12); Ist.Wahr(winter > karte + .1, $"im Januar mehr Eis ({karte:0.00}, {winter:0.00})");
        DateOnly trocken = default; for (var t = new DateOnly(1966, 7, 1); t.Month < 9; t = t.AddDays(1)) if (v.Eisanteil(f, t, 12) == 0) { trocken = t; break; }
        Ist.Wahr(trocken != default, "im Sommer ist es einmal reiner Fels"); var wer = Mensch(6, u.Welt.Jahr); wer.Ausstattung[Teil.Steigeisen] = null; var x = u.Rechnung.Summe(wer, f, trocken, 12); Ist.Wahr(double.IsNaN(x.Eis) && x.Summe == x.Fels || v.Um(f, trocken, 12).Vereist, "dann zählt nur der Fels, und ohne Steigeisen fehlt nichts");
        for (var t = new DateOnly(1966, 1, 1); t.Year == 1966; t = t.AddDays(3)) { double a = v.Eisanteil(f, t, 12); Ist.Wahr(a is >= 0 and <= .8, "immer ein Anteil"); }
    }

    [Pruefung("gegend")]
    public static void K19_K21_Notbehelf_fehlende_Teile_und_guter_Firn()
    {
        var u = BewegungHilfe.Unterwegs(Ort.Eiger, 1966); var g = u.Rechnung.G; var v = u.Rechnung.V; var j = u.Welt.Jahr; int eis = Feld(g, i => u.Rechnung.IstEis(i) && g.Eis[i] == 4 && g.Fels[i] == 0 && g.Steil[i] >= 40), firn = Feld(g, i => u.Rechnung.IstFirn(i) && g.Eis[i] == 4 && g.Fels[i] == 0 && g.Steil[i] >= 40 && g.Z[i] > v.Schneegrenze(7) + 100);
        bool Kalt(Wetterlage w) => w is { SchlechteSicht: false, Schlimm: false, Vereist: false, Grad: > -20 and < -1 }; var (tag, uhr) = Zeit(v, eis, Kalt, 1966); double S(Geher x) => u.Rechnung.Summe(x, eis, tag, uhr).Summe; double heil = S(Mensch(6, j));
        Geher Ohne(string teil, string wie, int ueberleben) { var x = Mensch(6, j, (Faehigkeit.Ueberleben, ueberleben)); if (wie == "kaputt") x.Ausstattung[teil]!.Zustand = Geraetezustand.Kaputt; else if (wie == "verloren") x.Ausstattung.Verliere(teil); else x.Ausstattung[teil] = null; if (teil == Teil.Pickel) x.Ausstattung[Teil.Eisgeraete] = null; return x; }
        Nahe(heil - 2.25, S(Ohne(Teil.Pickel, "nie gehabt", 6)), 1e-9, "Pickel nicht dabei"); Nahe(heil - 1, S(Ohne(Teil.Pickel, "kaputt", 6)), 1e-9, "Pickel kaputt, mit Notbehelf"); Nahe(heil - 1, S(Ohne(Teil.Pickel, "verloren", 6)), 1e-9, "verloren, mit Notbehelf"); Nahe(heil - 2.25, S(Ohne(Teil.Pickel, "kaputt", 2)), 1e-9, "wer das nicht kann");
        Nahe(heil - 1, S(Ohne(Teil.Steigeisen, "kaputt", 6)), 1e-9, "Riemen am Steigeisen"); Nahe(heil - 4, S(Ohne(Teil.Steigeisen, "verloren", 6)), 1e-9, "weg ist weg");
        // Ein Handschuh fehlt bei Frost auch im Fels
        int fels = Feld(g, i => g.Fels[i] == 5 && g.Eis[i] == 0); var (t2, u2) = Zeit(v, fels, w => Kalt(w) && w.Nass == 0, 1966, 1, 12); var a = Mensch(6, j); double mit = u.Rechnung.Summe(a, fels, t2, u2).Summe; a.Koerper.HandschuhWeg = true; Nahe(mit - 1, u.Rechnung.Summe(a, fels, t2, u2).Summe, 1e-9, "mit einem Socken über der Hand"); var b = Mensch(6, j, (Faehigkeit.Ueberleben, 1)); b.Koerper.HandschuhWeg = true; Nahe(mit - 2.25, u.Rechnung.Summe(b, fels, t2, u2).Summe, 1e-9, "ohne Notbehelf");
        // K21: harter Firn, in dem die Tritte halten
        bool gut = false, normal = false; var c = Mensch(6, j); double soll = u.Regeln.KoennenEis.Eis * 6 + u.Regeln.KoennenEis.Kraft * 6 - 4;
        for (var t = new DateOnly(1966, 5, 1); t.Month < 10; t = t.AddDays(1)) foreach (double h in new[] { 7.0, 10, 13 })
        {
            var w = v.Um(firn, t, h); var schnee = v.Schnee(t, h); if (w.SchlechteSicht || w.Schlimm || w.Grad <= -20 || schnee.Weich(firn) || schnee.Stufe(firn) != Schneestufe.Keiner || v.Bruchharsch(firn, t, h)) continue; double s = u.Rechnung.Summe(c, firn, t, h).Eis;
            if (w.Gefroren) { gut = true; Nahe(soll + .5, s, 1e-9, "gefroren halten die Tritte"); Nahe(soll + 1, u.Rechnung.Summe(c, firn, t, h, spur: true).Eis, 1e-9, "in Stufen zählen die Stufen"); } else { normal = true; Nahe(soll, s, 1e-9, "sonst kostet harter Firn nichts"); }
        }
        Ist.Wahr(gut, "guter Firn kommt vor"); Console.WriteLine($"       harter Firn ohne Frost kam {(normal ? "vor" : "nicht vor")}");
    }

    // ---- Lücken aus RED-C, Punkt 9 -----------------------------------------------------------------------------------------------------------

    [Pruefung("gegend")]
    public static void Luecke_Unterwegs_nachts_verirrt_man_sich_oefter()
    {
        var u = BewegungHilfe.Unterwegs(Ort.Eiger, 1966); var j = u.Welt.Jahr; var l = Zwei(5, j); foreach (var x in l) x.KenntWeg = false; var tag = Wetterlage.Schoen; var d = JahrTests.Daten["entscheiden_am_berg"].GetProperty("verirren"); double P(Wetterlage w, Gangart g = Gangart.Normal) => u.VerfehltChance(l, w, g); double Z(string n) => d.GetProperty(n).GetDouble();
        Nahe(Z("je_stelle_bei_orientierung_5"), P(tag), 1e-12, "am Tag"); Nahe(P(tag) * Z("nachts_mal"), P(tag with { Dunkel = true }), 1e-12, "nachts"); Ist.Wahr(Z("nachts_mal") > 1, "nachts öfter"); Nahe(P(tag) * Z("schnell_mal"), P(tag, Gangart.Schnell), 1e-12, "schnell");
        l[0].KenntWeg = true; Nahe(0, P(tag), 0, "wer den Weg kennt, bei Tag nie"); Ist.Wahr(P(tag with { Dunkel = true }) > 0, "nachts auch der");
    }

    [Pruefung("gegend")]
    public static void Luecke_Unterwegs_einzeln_queren_hilft()
    {
        var u = BewegungHilfe.Unterwegs(Ort.Eiger, 1966); var g = u.Rechnung.G; var (hang, _, tag) = VollerHang(u); int f = Enumerable.Range(0, g.N).Where(i => g.LawinenHang[i] != 0 && g.LawinenWand[i] == 0 && Math.Max(g.Fels[i], g.Eis[i]) <= 2 && g.Spalten[i] == 0 && g.Stein[i] == 0 && g.Serac[i] == 0 && g.Wechte[i] == 0 && u.Rechnung.V.Schnee(tag, 10).Neuschnee(i) >= 40).Take(300).MaxBy(i => u.Gefahren.Echt(i, tag, 10).LawineLoesen); var st = An(g, f, 280, 0); var leute = Zwei(5, u.Welt.Jahr); var a = u.Frage(leute, st, new Vorgehen(), tag, 10); var b = u.Frage(leute, st, new Vorgehen { Abstand = Abstand.Einzeln }, tag, 10);
        // Zusammen liegen beide darunter, einzeln kann der andere graben
        Ist.Wahr(b.JeKletterer[0].Tot < a.JeKletterer[0].Tot * .95, $"weniger tot ({a.JeKletterer[0].Tot:0.00000}, einzeln {b.JeKletterer[0].Tot:0.00000})"); Ist.Wahr(b.Stunden > a.Stunden * 1.5, "dafür dauert es länger");
        var t = u.Treffer; Ist.Wahr(t.LawineTot(false, 1, null) < t.LawineTot(false, 0, null) - .01, "ein Helfer rettet manchen");
    }

    [Pruefung("gegend")]
    public static void Luecke_UnterwegsWurf_das_Seil_leidet_im_Sturz()
    {
        var welt = BewegungHilfe.Welt(Ort.Eiger, 1966, 1); var rechne = new Stellenrechnung(Regeln, new Verhaeltnisse(welt, Regeln)); var u = new Unterwegs(new Gefahrenlage(rechne, Probetouren.OhneGefahren), rechne, JahrTests.Daten["entscheiden_am_berg"]); var g = rechne.G; var j = u.Welt.Jahr; int f = Feld(g, i => g.Fels[i] == 8 && g.Eis[i] == 0 && g.Haken[i] == 2); var (tag, uhr) = Zeit(rechne.V, f, Heil, 1966, 6, 10, new[] { 11.0 }); var leute = Zwei(5, j); var st = An(g, f); var w = new Zufall("leidet"); int gehalten = 0, leidet = 0;
        for (int i = 0; i < 60000; i++) { Heile(leute, j); var e = u.Versuche(leute, st, new Vorgehen(), tag, uhr, w); if (!e.Stuecke.Any(s => s.Sturz is { Gehalten: true }) || e.Stuecke.Any(s => s.Sturz is { Gehalten: false })) { Ist.Wahr(leute.All(l => l.Ausstattung[Teil.Seil]?.Zustand == Geraetezustand.Gut), "ohne Sturz bleibt es gut"); continue; } gehalten++; if (leute.Any(l => l.Ausstattung[Teil.Seil]?.Zustand != Geraetezustand.Gut)) leidet++; }
        Ist.Wahr(gehalten > 1000, "genug Stürze"); Nahe(Regeln.Sichern.SeilLeidet, leidet / (double)gehalten, 4 * Math.Sqrt(.1 * .9 / gehalten), "nach jedem zehnten Sturz ist es schlechter");
    }

    [Pruefung("gegend")]
    public static void Luecke_Lernen_bei_schlechter_Sicht_erkennt_man_beim_Klettern_halb_so_viel()
    {
        var w = BewegungHilfe.Welt(Ort.Eiger, 1966, 1); var g = w.Gelaende; var felder = Enumerable.Range(0, g.N).Where(f => g.StufeStein[f] > 0).Take(4000).ToArray(); var er = new Blick(Risiko: 5);
        double Erkannt(bool sicht) { var k = new EigeneKarte(g.Berg, "sicht"); w.Lernen.Geklettert(k, er, felder, "tour", sicht); return felder.Count(f => (k.Uebersehen(f) & Gefahrenart.Steinschlag) == 0) / (double)felder.Length; }
        double gut = Erkannt(true), schlecht = Erkannt(false), soll = w.Regeln.GefahrNah * w.Regeln.Erkennt(5); Nahe(soll, gut, .03, "bei guter Sicht"); Nahe(soll / 2, schlecht, .03, "bei schlechter halb so oft");
    }
}
