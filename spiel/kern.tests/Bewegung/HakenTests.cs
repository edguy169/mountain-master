using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Gefahren;
using MountainMaster.Kern.Welt;
using MountainMaster.Tests.Welt;
using static MountainMaster.Tests.Bewegung.BewegungHilfe;

namespace MountainMaster.Tests.Bewegung;

/// <summary>S3.7: welche Haken schon stecken und wie alt sie sind (P337), dazu Steine von oben, Bruchharsch, Randkluft und Wechsel der Sicherung.</summary>
public static class HakenTests
{
    private const string Nose = "ROUTE_EL_CAPITAN_THE_NOSE", Nordwand = "ROUTE_EIGER_NORTH_FACE_HECKMAIR_ROUTE_1938_ROUTE";
    private static readonly Lazy<Steckregeln> S = new(() => new Steckregeln(JahrTests.Daten["haken"], JahrTests.Daten["wie_viel_los"]));
    private static Steckend Stecken(string gegend, int jahr) => BewegungHilfe.Unterwegs(gegend, jahr).Rechnung.Stecken!;
    private static (int Alle, int Gut, int Alt, int Leer) Zaehle(Steckend s, IReadOnlyList<Hakenplatz> p, int jahr) =>
        (p.Count, p.Count(x => s.Zustand(x.Jahr, jahr) == Geraetezustand.Gut), p.Count(x => s.Zustand(x.Jahr, jahr) == Geraetezustand.Angeschlagen), p.Count(x => s.Zustand(x.Jahr, jahr) == Geraetezustand.Kaputt));

    [Pruefung("gegend")]
    public static void The_Nose_1963_1975_und_2026()
    {
        // 2026 gibt es im Spiel nicht (Schluss ist 2020), die Haken lassen sich trotzdem ausrechnen
        var s = Stecken(Ort.Yosemite, 1963); var g = Probenhilfe.Gelaende(Ort.Yosemite); var r = g.Route(Nose)!; double anteil = 0;
        foreach (int jahr in new[] { 1963, 1975, 2026 })
        {
            var p = Stecken(Ort.Yosemite, Math.Min(jahr, 2020)) is var x && jahr <= 2020 ? x.Plaetze(r, jahr) : new Steckend(g, S.Value, Regeln, BewegungHilfe.Unterwegs(Ort.Yosemite, 2020).Welt.Ausruestung, x.Risse, jahr).Plaetze(r, jahr); var z = Zaehle(s, p, jahr);
            Console.WriteLine($"       The Nose {jahr}: {s.SeilschaftenBis(r, jahr - 1):0} Seilschaften vorher, {z.Alle} Plätze, {z.Gut} gut, {z.Alt} angeschlagen, {z.Leer} leer, ältester guter von {p.Where(q => q.Jahr > 0).Min(q => q.Jahr)}");
            if (jahr == 1963) { anteil = z.Gut / (double)z.Alle; Ist.Wahr(anteil is > .15 and < .6, "1963 steckt erst ein Teil"); }
            if (jahr == 1975) Ist.Wahr(z.Gut / (double)z.Alle > .9, "1975 steckt fast überall einer");
            if (jahr == 2026) { Ist.Wahr(z.Gut / (double)z.Alle > .7 && z.Leer == 0, "2026 ist das meiste ersetzt"); Ist.Wahr(p.All(q => q.Jahr == 0 || q.Jahr >= 1970), "von vor 1970 zählt keiner mehr"); }
        }
    }

    [Pruefung("gegend")]
    public static void Seilschaften_gegen_die_echten_Zahlen()
    {
        // Eiger-Nordwand: 16 bis Ende 1959, 51 bis Ende 1964. Die Schätzung ohne die belegten Zahlen soll in der Nähe liegen
        var g = Probenhilfe.Gelaende(Ort.Eiger); var r = g.Route(Nordwand)!; double Bis(Route x, int jahr) => 1 + Enumerable.Range(x.Jahr!.Value + 1, jahr - x.Jahr.Value).Sum(y => S.Value.Geschaetzt(x, y));
        var nose = Probenhilfe.Gelaende(Ort.Yosemite).Route(Nose)!; var e = Stecken(Ort.Eiger, 1966); var y = Stecken(Ort.Yosemite, 1975);
        Console.WriteLine($"       Eiger-Nordwand geschätzt {Bis(r, 1959):0} bis 1959 (echt 16), {Bis(r, 1964):0} bis 1964 (echt 51), gerechnet {e.SeilschaftenBis(r, 1965):0} vor 1966. The Nose geschätzt {Bis(nose, 1960):0.0} bis 1960 (echt 2), {Bis(nose, 1962):0} vor 1963, {Bis(nose, 1974):0} vor 1975, {Bis(nose, 2025):0} vor 2026");
        Nahe(16, Bis(r, 1959), 4, "Nordwand bis 1959"); Nahe(51, Bis(r, 1964), 8, "Nordwand bis 1964"); Nahe(51, e.SeilschaftenBis(r, 1964), 1e-6, "belegte Zahlen gehen vor"); Nahe(2, Bis(nose, 1960), 1, "The Nose bis 1960"); Nahe(2, y.SeilschaftenBis(nose, 1960), 1e-9, "auch an The Nose");
        Nahe(19, S.Value.Gruppen(r.Ziel), .5, "Berner Alpen wie im Konzept"); Nahe(6, S.Value.Gruppen(nose.Ziel), .5, "Sierra Nevada wie im Konzept");
    }

    [Pruefung("gegend")]
    public static void Beliebt_und_vierzig_Jahre_niemand()
    {
        var u = BewegungHilfe.Unterwegs(Ort.Yosemite, 2010); var s = u.Rechnung.Stecken!; var g = u.Rechnung.G; var r = g.Route(Nose)!;
        // Beliebt: jedes Jahr zehn Seilschaften. Einsam: zehn im Jahr bis 1970, danach keine
        var voll = Zaehle(s, s.Plaetze(r, 2010, _ => 10, _ => true), 2010); var einsam = s.Plaetze(r, 2010, y => y <= 1970 ? 10 : 0, _ => false); var leer = Zaehle(s, einsam, 2010);
        Console.WriteLine($"       2010 beliebt: {voll.Gut} von {voll.Alle} gut. Seit 1970 niemand: {leer.Gut} gut, {leer.Alt} angeschlagen, {leer.Leer} leer");
        Ist.Wahr(voll.Gut >= voll.Alle * .95, "auf der beliebten Route stecken gute"); Ist.Wahr(leer.Gut == 0 && leer.Alt > leer.Alle * .8, "wo seit 40 Jahren niemand war, ist alles angeschlagen"); Ist.Wahr(Zaehle(s, s.Plaetze(r, 2030, y => y <= 1970 ? 10 : 0, _ => false), 2030).Leer == leer.Alle, "nach 60 Jahren zählt keiner mehr");
        // Glatte Stellen: die erste Seilschaft bohrt, auf beliebten Routen wird ersetzt, auf den anderen bleibt der alte
        var glatt = g.Routen.First(x => x.Jahr is > 1955 and < 1975 && x.Felder.Any(f => s.MitHaken(f) && u.Rechnung.Risse(f) == 4)); int j0 = glatt.Jahr!.Value;
        int[] Bohr(int jahr, Func<int, double> n, bool b) => s.Plaetze(glatt, jahr, n, _ => b).Where(p => p.Glatt).Select(p => p.Jahr).Distinct().ToArray();
        Ist.Folge(new[] { j0 }, Bohr(j0 + 20, _ => 5, true), "nur die erste Seilschaft bohrt"); Ist.Folge(new[] { j0 + 29 }, Bohr(j0 + 40, _ => 5, true), "auf beliebten Routen nach 28 Jahren ersetzt"); Ist.Folge(new[] { j0 }, Bohr(j0 + 40, _ => 1, false), "auf den anderen bleibt der alte"); Ist.Folge(new[] { j0 + 57 }, Bohr(j0 + 60, _ => 1, false), "über 56 Jahre bohrt der Nächste neu"); Ist.Folge(new[] { 0 }, Bohr(j0 + 60, y => y == j0 ? 1 : 0, false), "kommt niemand, ist die Stelle leer");
    }

    [Pruefung("gegend")]
    public static void Alter_und_Halt()
    {
        var s = Stecken(Ort.Yosemite, 1975); var g = Probenhilfe.Gelaende(Ort.Yosemite);
        Ist.Gleich(Geraetezustand.Kaputt, s.Zustand(1965, 2026), "einer von 1965 zählt 2026 nicht mehr"); Ist.Gleich(Geraetezustand.Angeschlagen, s.Zustand(1965, 2021), "2021 ist er angeschlagen"); Ist.Gleich(Geraetezustand.Gut, s.Zustand(1965, 1993), "nach 28 Jahren noch gut"); Ist.Gleich(Geraetezustand.Angeschlagen, s.Zustand(1965, 1994), "nach 29 nicht mehr");
        int gut = Feld(g, f => s.Risse(f) == 1), glatt = Feld(g, f => g.Haken[f] == 4);
        Nahe(.70, s.Haelt(gut, 1965), 1e-9, "ein Haken von 1965 hält zu 70 %"); Nahe(.80, s.Haelt(glatt, 1963), 1e-9, "ein Bohrhaken von 1963 zu 80 %"); Nahe(.95, s.Haelt(glatt, 1985), 1e-9, "einer von 1985 zu 95 %");
    }

    [Pruefung("gegend")]
    public static void Was_schon_steckt_aendert_das_Klettern()
    {
        var u = BewegungHilfe.Unterwegs(Ort.Yosemite, 1990); var s = u.Rechnung.Stecken!; var g = u.Rechnung.G; var weg = Weg.Auf(g, g.Route(Nose)!, Regeln); var j = u.Welt.Jahr; var leute = new[] { Mensch(6, j), Mensch(6, j) }; var ohne = OhneHaken(Ort.Yosemite, 1990);
        var (tag, uhr) = Zeit(u.Rechnung.V, weg.Stellen[0].FeldVon, w => !w.Dunkel && !w.SchlechteSicht && w.Grad > 5, 1990, 6, 8, new[] { 10.0 }); var wie = new Vorgehen { MitHaken = true };
        var st = weg.Stellen.First(x => x.Glieder.All(y => s.An(y.Feld) is { Plaetze: > 0 } z && z.Gut == z.Plaetze));
        // Wo schon ein guter Haken steckt, schlägt niemand einen zweiten daneben
        var voll = u.Plane(leute, st, wie, tag, uhr); Nahe(0, voll.HakenVerbraucht, 1e-9, "es bleibt keiner zurück"); Nahe(st.LaengeM / 100 * 2 * Regeln.SummeZeit(voll.Leute[0].Punkte.Summe) * Regeln.LastZeit(0), voll.Stunden, .02, "2 Stunden je 100 Meter"); Ist.Wahr(voll.Leute[0].Punkte.Summe >= 3 - 1e-9, "Wert 3");
        u.Versuche(leute, st, wie, tag, uhr, new Zufall(1)); Ist.Gleich("{}", s.Speichern()["linien"]!.ToJsonString(), "auch nach der echten Tour nicht");
        // Wo nichts steckt, dauert es wie bisher und kostet Haken
        var leer = ohne.Plane(leute, st, wie, tag, uhr); Ist.Wahr(leer.Stunden > voll.Stunden * 1.4 && leer.HakenVerbraucht > 1, $"ohne steckende Haken {leer.Stunden:0.0} statt {voll.Stunden:0.0} Stunden");
        // Frei geklettert hängt er ein, was da ist, und stürzt sicherer
        var a = u.Sicherung.Legt(leute, leute[0], new Punktstand(1, st.FeldVon, 1, double.NaN), tag, uhr, Gangart.Normal); var b = ohne.Sicherung.Legt(leute, leute[0], new Punktstand(1, st.FeldVon, 1, double.NaN), tag, uhr, Gangart.Normal); Ist.Wahr(a.Teile > b.Teile, $"{a.Teile} Teile statt {b.Teile}");
    }

    [Pruefung("gegend")]
    public static void Angeschlagene_Haken()
    {
        // Eine eigene Linie von 1970, angesehen 2010: alles 40 Jahre alt
        var u = BewegungHilfe.Unterwegs(Ort.Yosemite, 2010); var g = u.Rechnung.G; var s = u.Rechnung.Stecken!; int f = Feld(g, i => g.Fels[i] >= 4 && g.Eis[i] == 0 && u.Rechnung.Risse(i) == 1 && s.An(i).Plaetze == 0 && g.Fest[i] == 0), glatt = Feld(g, i => g.Fels[i] >= 7 && u.Rechnung.Risse(i) == 4 && s.An(i).Plaetze == 0);
        s.Laden((JsonObject)JsonNode.Parse($"{{\"seit\":1965,\"linien\":{{\"neu\":[[1960,20,20]]}},\"neu\":{{\"neu\":[[{f},40],[{glatt},40]]}}}}")!);
        var x = s.An(f); Ist.Wahr(x is { Plaetze: 20, Gut: 0, Alt: 20 }, $"20 angeschlagene, gefunden {x}"); Nahe(.70 * .6, x.HaltAlt, 1e-9, "sie halten 0,6-mal so oft");
        Nahe(0, s.Brauchbar(f, true).Anteil, 0, "wer Haken dabeihat, schlägt neue"); Nahe(1, s.Brauchbar(f, false).Anteil, 0, "wer keine hat, nutzt die alten"); Nahe(1, s.Brauchbar(glatt, true).Anteil, 0, "alte Bohrhaken nutzt jeder"); Nahe(0, s.Brauchbar(glatt, true, true).Anteil, 0, "außer er bohrt neu");
        var j = u.Welt.Jahr; var (tag, uhr) = Zeit(u.Rechnung.V, f, w => !w.Dunkel && !w.SchlechteSicht && w.Grad > 5, 2010, 6, 8, new[] { 10.0 }); Stelle An2(int feld) => new() { Nr = 0, Glieder = new[] { new Glied(feld, 40, 40) }, LaengeM = 40, Hoehenmeter = 40, Wert = 8, Gefahr = 0, Ort = -1, Minuten = 0, Linie = "neu" };
        var mit = new[] { Mensch(7, j), Mensch(7, j) }; var arm = new[] { Mensch(7, j), Mensch(7, j) }; foreach (var l in arm) l.Ausstattung[Teil.Felssicherung] = null; var wie = new Vorgehen { MitHaken = true };
        var a = u.Plane(mit, An2(f), wie, tag, uhr); var b = u.Plane(arm, An2(f), wie, tag, uhr); Nahe(.8, a.HakenVerbraucht, 1e-9, "neu geschlagen gehen 2 je 100 m verloren"); Nahe(0, b.HakenVerbraucht, 0, "eingehängt keiner"); Ist.Wahr(b.Geht && b.Stunden < a.Stunden, "ohne eigene Haken geht es an den alten, und schneller"); Ist.Wahr(b.Leute[0].Ausgang.Schlimm > a.Leute[0].Ausgang.Schlimm, "aber ein Sturz ist schlimmer");
        var c = u.Plane(mit, An2(glatt), wie, tag, uhr); var d = u.Plane(mit, An2(glatt), wie with { NeuBohren = true }, tag, uhr); Nahe(0, c.Bohrhaken, 0, "an alten Bohrhaken bohrt niemand"); Nahe(40 / 1.8, d.Bohrhaken, 1e-6, "mit Bohrzeug alle neu"); Ist.Wahr(d.Stunden > 10 * c.Stunden, "das dauert");
        u.Versuche(mit, An2(glatt), wie with { NeuBohren = true }, tag, uhr, new Zufall(2)); Ist.Wahr(s.An(glatt).Gut == 20, "danach stecken neue");
    }

    [Pruefung("gegend")]
    public static void Echte_Touren_zaehlen_mit_und_stehen_klein_im_Spielstand()
    {
        var u = BewegungHilfe.Unterwegs(Ort.Yosemite, 1963); var g = u.Rechnung.G; var s = u.Rechnung.Stecken!; var j = u.Welt.Jahr; var w = new Zufall("echt"); var weg = Weg.Auf(g, g.Route(Nose)!, Regeln);
        int Gut(Steckend x) => weg.Stellen.SelectMany(y => y.Glieder).Select(y => y.Feld).Distinct().Sum(f => x.An(f).Gut); int vorher = Gut(s);
        foreach (var st in weg.Stellen) { var leute = new[] { Mensch(9, j), Mensch(9, j) }; var (tag, uhr) = Zeit(u.Rechnung.V, st.FeldVon, x => !x.Dunkel && !x.Schlimm && x.Grad > 5, 1963, 6, 8, new[] { 10.0 }); for (int i = 0; i < 40 && u.Versuche(leute, st, new Vorgehen { MitHaken = true }, tag, uhr, w).Ausgang != Ausgang.Geschafft; i++) ; }
        int nachher = Gut(s); Console.WriteLine($"       The Nose 1963: vor der Tour {vorher} gute Haken, danach {nachher}, Spielstand {s.Speichern().ToJsonString()}"); Ist.Wahr(nachher > vorher && nachher < vorher + 60, "ein paar bleiben stecken");
        // Eine neue Linie über Felder ohne Route: beim ersten Mal leer, danach steckt etwas, und glatte Stellen sind gebohrt
        int a = Feld(g, i => g.Fels[i] >= 7 && u.Rechnung.Risse(i) == 4 && g.RoutenAmFeld(i).Count == 0); var neu = new Stelle { Nr = 0, Glieder = new[] { new Glied(a, 30, 30) }, LaengeM = 30, Hoehenmeter = 30, Wert = 8, Gefahr = 0, Ort = -1, Minuten = 0, Linie = "linie|7" };
        Ist.Gleich(0, s.An(a).Plaetze, "vorher nichts"); var (t1, u1) = Zeit(u.Rechnung.V, a, x => !x.Dunkel && !x.Schlimm && x.Grad > 5, 1963, 6, 8, new[] { 10.0 }); var zwei = new[] { Mensch(9, j), Mensch(9, j) };
        while (u.Versuche(zwei, neu, new Vorgehen { MitHaken = true }, t1, u1, w).Ausgang != Ausgang.Geschafft) ; Ist.Gleich(15, s.An(a).Gut, "nach der Erstbegehung stecken Bohrhaken"); Nahe(0, u.Plane(zwei, neu, new Vorgehen { MitHaken = true }, t1, u1).Bohrhaken, 0, "der Nächste bohrt nicht mehr");
        // Speichern, laden, dasselbe
        var o = s.Speichern(); var n = new Steckend(g, S.Value, Regeln, u.Welt.Ausruestung, u.Rechnung.Risse, 1963); n.Laden((JsonObject)JsonNode.Parse(o.ToJsonString())!); Ist.Gleich(o.ToJsonString(), n.Speichern().ToJsonString(), "Spielstand");
        foreach (var x in weg.Stellen.SelectMany(y => y.Glieder)) Ist.Gleich(s.An(x.Feld), n.An(x.Feld), "nach dem Laden steckt dasselbe"); Ist.Gleich(s.An(a), n.An(a), "auch auf der neuen Linie"); Ist.Wahr(o.ToJsonString().Length < 400, "je Route nur Zahlen");
        // In einer Karriere bleiben sie über die Jahre und altern
        var spaet = new Steckend(g, S.Value, Regeln, u.Welt.Ausruestung, u.Rechnung.Risse, 2005); spaet.Laden((JsonObject)JsonNode.Parse(o.ToJsonString())!); Ist.Wahr(spaet.An(a) is { Gut: 0, Alt: 15 }, "40 Jahre später sind die Bohrhaken alt");
    }

    [Pruefung("gegend")]
    public static void Steine_von_oben()
    {
        var u = BewegungHilfe.Unterwegs(Ort.Eiger, 1966); var g = u.Rechnung.G; var weg = Weg.Auf(g, g.Route(Nordwand)!, Regeln); var tag = new DateOnly(1966, 10, 5); var oben = new[] { Mensch(7, u.Welt.Jahr), Mensch(7, u.Welt.Jahr) }; var unten = new[] { Mensch(7, u.Welt.Jahr), Mensch(7, u.Welt.Jahr) };
        // Zwei Stellen übereinander in brüchigem Fels
        int i = Enumerable.Range(1, weg.Stellen.Count - 1).First(k => weg.Stellen[k].Glieder.All(x => g.Fels[x.Feld] > 0 && u.Rechnung.Festigkeit(x.Feld, tag) >= 2) && g.Stein[weg.Stellen[k - 1].FeldVon] > 0); int f = weg.Stellen[i - 1].FeldVon, hoch = weg.Stellen[i].FeldVon; int[] a = unten.Select(l => l.Wer.Nummer).ToArray(), b = oben.Select(l => l.Wer.Nummer).ToArray();
        double vorher = u.Gefahren.Echt(f, tag, 10, a).Stein; var felder = weg.Stellen[i].Glieder.Select(x => x.Feld).ToArray(); u.Gefahren.Kletternde.Klettert(oben, felder, tag, 9.5, 1);
        Nahe(vorher * 2, u.Gefahren.Echt(f, tag, 10, a).Stein, 1e-12, "darunter doppelt"); Nahe(vorher, u.Gefahren.Echt(f, tag, 10.6, a).Stein, 1e-12, "danach wieder normal"); Nahe(u.Gefahren.Echt(hoch, tag, 10.6, b).Stein, u.Gefahren.Echt(hoch, tag, 10, b).Stein, 1e-12, "für die Oberen selbst nicht");
        Nahe(vorher, u.Gefahren.Echt(f, tag, 10, new[] { b[1] }).Stein, 1e-12, "der eigene Partner zählt nicht"); int weit = Feld(g, x => g.Stein[x] > 0 && Math.Abs(g.X[x] - g.X[f]) + Math.Abs(g.Y[x] - g.Y[f]) > 1500); Nahe(u.Gefahren.Echt(weit, tag, 10.6, a).Stein, u.Gefahren.Echt(weit, tag, 10, a).Stein, 1e-12, "woanders am Berg nicht");
        var neu = new Kletternde(g, BewegungHilfe.Gefahren); neu.Laden((JsonArray)JsonNode.Parse(u.Gefahren.Kletternde.Speichern().ToJsonString())!); Ist.Wahr(neu.Ueber(f, tag, 10, a) && !neu.Ueber(f, tag, 11, a), "Spielstand");
        u.Gefahren.Kletternde.Klettert(oben, Array.Empty<int>(), tag, 10, 1); Nahe(vorher, u.Gefahren.Echt(f, tag, 10, a).Stein, 1e-12, "in festem Fels tritt niemand etwas los");
        // Beim echten Klettern wird es von selbst gemerkt
        var (t2, u2) = Zeit(u.Rechnung.V, hoch, w => !w.Dunkel && !w.Schlimm, 1966, 9, 10, new[] { 10.0 }); u.Versuche(oben, weg.Stellen[i], new Vorgehen(), t2, u2, new Zufall(3)); Ist.Wahr(u.Gefahren.Kletternde.Ueber(f, t2, u2 + .1, a), "die Seilschaft oben ist gemeldet");
        // Die Falllinie stimmt: höher in der Gegenrichtung des Gefälles
        int richtig = 0, n = 0; foreach (int x in Enumerable.Range(0, g.N).Where(x => g.Steil[x] is > 45 and < 65 && g.Richtung[x] != 255).Take(3000)) { double w = g.Richtung[x] * 2 * Math.PI / 180; foreach (int y in g.Nachbarn(x)) { if (Math.Abs(g.Z[y] - g.Z[x]) < 5) continue; n++; if (Math.Sign((g.X[y] - g.X[x]) * Math.Sin(w) - (g.Y[y] - g.Y[x]) * Math.Cos(w)) == Math.Sign(g.Z[x] - g.Z[y])) richtig++; } }
        Ist.Wahr(richtig > n * .85, $"Richtung der Falllinie, {richtig} von {n}");
    }

    [Pruefung("gegend")]
    public static void Bruchharsch_Randkluft_und_Wechsel_der_Sicherung()
    {
        var u = BewegungHilfe.Unterwegs(Ort.Eiger, 1966); var g = u.Rechnung.G; var r = u.Rechnung; var v = r.V;
        // Ein Südhang im Firn an einem Sommertag: morgens fest, dann Bruchharsch, dann weich
        int f = Feld(g, x => r.IstFirn(x) && Math.Max(g.Fels[x], g.Eis[x]) < 3 && g.Richtung[x] is > 80 and < 100 && g.Steil[x] is > 15 and < 35 && g.Z[x] is > 3100 and < 3500); var tag = new DateOnly(1966, 7, 1);
        while (!(v.Schnee(tag, 13).Weich(f) && !v.Schnee(tag, 7).Weich(f) && v.Schnee(tag, 7).Stufe(f) == Schneestufe.Keiner)) tag = tag.AddDays(1);
        var folge = Enumerable.Range(6, 9).Select(h => (H: h, B: r.Boden(f, tag, h), W: v.Schnee(tag, h).Weich(f))).ToArray(); Console.WriteLine($"       Südhang am {tag:dd.MM.}: " + string.Join(", ", folge.Select(x => $"{x.H} Uhr {(x.W ? "weich" : x.B == Untergrund.Bruchharsch ? "Bruchharsch" : "hart")}")));
        int weich = folge.First(x => x.W).H; Ist.Gleich(Untergrund.Bruchharsch, folge.First(x => x.H == weich - 1).B, "in der Stunde davor Bruchharsch"); Ist.Gleich(Untergrund.Fest, folge.First(x => x.H == weich - 2).B, "vorher fest"); Ist.Gleich(1, folge.Count(x => x.B == Untergrund.Bruchharsch), "nur eine Stunde");
        var er = Mensch(5, u.Welt.Jahr); var st = An(g, f, 100, 40); Nahe(1.5, r.GehStunden(er, st, tag, weich - 1) / r.GehStunden(er, st, tag, weich - 2), .01, "1,5-mal so lang");
        Ist.Gleich(Untergrund.Bruchharsch, u.Versuche(new[] { er }, st, new Vorgehen(), tag, weich - 1, new Zufall(1)).Stuecke[0].Boden, "steht im Stück, der Körper rechnet damit");
        // Randkluft wie eine Stelle mit wenigen Spalten, egal wie viele Meter
        int k = Feld(g, x => g.Randkluft[x] != 0 && g.Spalten[x] == 0), eine = Feld(g, x => g.Spalten[x] == 1 && g.Randkluft[x] == 0); var hell = Wetterlage.Schoen; Nahe(1 / 10000.0 * (v.Schnee(tag, 7).Weich(k) ? 2 : 1), u.Gefahren.SpalteJe100(k, hell, tag, 7, 0, false), 1e-9, "wie wenige Spalten");
        Nahe(1, u.Gefahren.SpaltenM(An(g, k, 10), 0), 1e-9, "zehn Meter Randkluft zählen wie eine Stelle"); Nahe(.1, u.Gefahren.SpaltenM(An(g, eine, 10), 0), 1e-9, "zehn Meter mit Spalten nicht");
        // Wechsel der Sicherung 5 Minuten, aber nur beim Wechseln
        int fels = Feld(g, x => g.Fels[x] == 4 && g.Eis[x] == 0); var zwei = new[] { Mensch(7, u.Welt.Jahr), Mensch(7, u.Welt.Jahr) }; double H(Seilart? zuletzt, Seilart jetzt) { foreach (var l in zwei) l.Zuletzt = zuletzt; return u.Plane(zwei, An(g, fels), new Vorgehen { Seil = jetzt }, tag, 11).Stunden; }
        Nahe(5 / 60.0, H(Seilart.Gleichzeitig, Seilart.Gesichert) - H(Seilart.Gesichert, Seilart.Gesichert), 1e-9, "wechseln kostet 5 Minuten"); Nahe(H(null, Seilart.Gesichert), H(Seilart.Gesichert, Seilart.Gesichert), 1e-9, "am Anfang nichts");
    }
}
