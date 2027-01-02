using MountainMaster.Kern;

namespace MountainMaster.Tests;

/// <summary>S2.5: Das gewürfelte Team passt zur Route (P334).</summary>
public static class TeamTests
{
    private const int Leute = 4;

    [Pruefung("gegend")]
    public static void Jede_Route_in_Yosemite_bekommt_ein_passendes_Team() => JedeRoute("massiv_09_yosemite", 125);

    // Die 5 Sekunden gelten für das Laden der Gegend und werden in JedeRoute genau dafür gemessen. Die Arbeit an allen Routen danach ist kein Laden (STABIL)
    [Pruefung]
    public static void Jede_Route_am_Eiger_bekommt_ein_passendes_Team() => JedeRoute("massiv_06_eiger_moench_jungfrau", 212);

    private static void JedeRoute(string gegend, int soViele)
    {
        var kern = KletterHilfe.Neu(71);
        var uhr = System.Diagnostics.Stopwatch.StartNew();
        Ist.Wahr(kern.Betrete(gegend).Ok, "Gegend geladen");
        Ist.Wahr(uhr.Elapsed.TotalSeconds < Grenzen.GegendSekunden, $"Gegend laden {uhr.Elapsed.TotalSeconds:0.0} s");
        var routen = kern.Gelaende!.Routen;
        Ist.Gleich(soViele, routen.Count, "Routen");
        var ohne = new List<string>();
        var ohneAbschnitte = new List<string>();
        int zweiteZuSchwer = 0;
        var je = new SortedDictionary<string, int>(StringComparer.Ordinal);
        foreach (var route in routen)
        {
            var a = kern.Anspruch(route.Id);
            bool eisig = route.WertEis > 0 && route.WertEis >= a.Schwerste - 1;
            if (a.Faehigkeit == Faehigkeit.Eis) Ist.Wahr(route.WertEis > 0, route.Id + " Eisleute ohne Eis");
            else Ist.Wahr(a.Faehigkeit == Faehigkeit.Fels && !eisig, route.Id + " Schwerpunkt");
            Ist.Wahr(a.Schwerste <= Math.Max(route.WertFels, route.WertEis), "Haken machen nie schwerer");
            var team = kern.Zufallsteam(route.Id, Leute);
            Ist.Gleich(Leute, team.Count, "so viele");
            foreach (var k in team) Ist.Gleich(a.Schwerpunkt, k.Schwerpunkt, route.Id);
            var werte = team.Select(k => (int)k[a.Faehigkeit]).ToList();
            int elite = werte.Count(w => w == 8);
            // Es ist die niedrigste Stufe, die über die ganze Route reicht. Ohne Verlauf zählt die schwerste Stelle
            bool Reicht(int st) => a.Schwerste - st <= 1 && (route.Felder.Length > 1 ? kern.Passt(route.Id, new Vorlage(a.Schwerpunkt, (Vorlagenstufe)st)) : a.Schwerste <= st);
            int soll = 4; while (soll < 7 && !Reicht(soll)) soll++;
            bool zuSchwer = !Reicht(soll); Ist.Wahr(elite == (zuSchwer ? 1 : 0), $"{route.Id}: {elite} Elite bei {a.Schwerste}");
            if (route.Abschnitte.Length == 0) ohneAbschnitte.Add(route.Id);
            Ist.Wahr(werte.Where(w => w != 8).All(w => w == soll), $"{route.Id}: Stufe {string.Join(",", werte)} statt {soll}");
            foreach (var k in team)
            {
                int alter = k.Alter(new DateOnly(1963, 1, 1));
                Ist.Wahr(alter >= (k[a.Faehigkeit] == 8 ? 25 : 20) && alter <= 40, "Alter");
            }
            if (a.Schwerste == 0) ohne.Add(route.Id);
            // Felsleute müssen auch das Eis daneben schaffen (bei Eisleuten steht Fels auf derselben Stufe).
            if (a.Faehigkeit == Faehigkeit.Fels && team.Min(k => (int)k[Faehigkeit.Eis]) < Math.Min(route.WertEis, 5)) zweiteZuSchwer++;
            string art = $"{a.Faehigkeit} {(zuSchwer ? "Land vorn + 1 Elite" : ((Vorlagenstufe)soll).ToString())}";
            je[art] = je.GetValueOrDefault(art) + 1;
            kern.Kartei.Leeren();
        }
        Ist.Gleich(0, zweiteZuSchwer, "auch das Eis neben dem Fels ist zu schaffen");
        Console.WriteLine($"    {gegend}: " + string.Join(", ", je.Select(x => $"{x.Key} {x.Value}")));
        Console.WriteLine($"    ohne Abschnitte: {ohneAbschnitte.Count} {string.Join(", ", ohneAbschnitte)}");
        Console.WriteLine($"    ohne schwerste Stelle: {(ohne.Count == 0 ? "keine" : string.Join(", ", ohne))}");
    }

    [Pruefung]
    public static void Zu_leicht_zu_schwer_hoher_Berg_und_eigene_Wahl()
    {
        var alle = (Vorlagenstufe s) => Enumerable.Repeat(s, 3).ToArray();
        Ist.Folge(alle(Vorlagenstufe.Amateur), Teamwahl.Stufen(Anspruch.Aus(0, 0, 3000), 3), "ohne schwere Stelle");
        Ist.Folge(alle(Vorlagenstufe.Amateur), Teamwahl.Stufen(Anspruch.Aus(2, 0, 3000), 3), "zu leicht");
        Ist.Folge(alle(Vorlagenstufe.ImLandVorn), Teamwahl.Stufen(Anspruch.Aus(7, 0, 3000), 3), "gerade noch ohne Elite");
        foreach (int schwer in new[] { 8, 9, 10 })
            Ist.Folge(new[] { Vorlagenstufe.Elite, Vorlagenstufe.ImLandVorn, Vorlagenstufe.ImLandVorn }, Teamwahl.Stufen(Anspruch.Aus(0, schwer, 3000), 3), "zu schwer");
        Ist.Folge(alle(Vorlagenstufe.Elite), Teamwahl.Stufen(Anspruch.Aus(2, 0, 3000), 3, Vorlagenstufe.Elite), "die eigene Wahl gilt");
        Ist.Folge(alle(Vorlagenstufe.Amateur), Teamwahl.Stufen(Anspruch.Aus(9, 0, 3000), 3, Vorlagenstufe.Amateur), "die eigene Wahl gilt");
        Ist.Gleich(0, Teamwahl.Stufen(Anspruch.Aus(9, 0, 3000), 0).Length, "niemand");

        var everest = Anspruch.Aus(5, 5, 8849);
        Ist.Gleich(Schwerpunkt.Hoehe, everest.Schwerpunkt, "am hohen Berg zählt die Höhe");
        Ist.Folge(alle(Vorlagenstufe.GuterAmateur), Teamwahl.Stufen(everest, 3), "Höhe 5");
        Ist.Gleich(Schwerpunkt.EisMixed, Anspruch.Aus(5, 5, 4000).Schwerpunkt, "Gleichstand Eis");
        Ist.Gleich(Schwerpunkt.EisMixed, Anspruch.Aus(5, 4, 4000).Schwerpunkt, "Felsleute hätten im Eis nur 3");
        Ist.Gleich(Schwerpunkt.FelsBigWall, Anspruch.Aus(5, 3, 4000).Schwerpunkt, "3 im Eis schaffen Felsleute");
    }

    [Pruefung("gegend")]
    public static void Die_genannten_Routen()
    {
        var kern = KletterHilfe.Neu(72); var anders = new List<string>();
        void Gegend(string name) => Ist.Wahr(kern.Betrete(name).Ok, name);
        // Werte im Schwerpunkt je Person, die stärkste zuerst.
        void Soll(string route, Faehigkeit f, int[] werte, string text)
        {
            var team = kern.Zufallsteam(route, 3);
            var b = kern.Planblick(route, new Vorlage(kern.Anspruch(route).Schwerpunkt, (Vorlagenstufe)Math.Clamp((int)team[^1][f], 4, 7))); Console.WriteLine($"       {text}: {string.Join(" ", team.Select(k => (int)k[f]))}, Gefahr {b.Gefahr:0}, Sturz {b.Sturz * 100:0.00} %"); if (!werte.SequenceEqual(team.Select(k => (int)k[f]))) anders.Add(text);
            kern.Kartei.Leeren();
        }

        Gegend("massiv_09_yosemite");
        const string nose = "ROUTE_EL_CAPITAN_THE_NOSE";
        // Seit Schritt 4d hat die Nose mit Haken keine Stelle über 6 mehr. Das Können liegt höchstens einen Punkt darunter (L5)
        Soll(nose, Faehigkeit.Fels, new[] { 5, 5, 5 }, "Nose");
        Soll("ROUTE_EL_CAPITAN_SALATH_WALL", Faehigkeit.Fels, new[] { 5, 5, 5 }, "Salathé Wall");
        Soll("ROUTE_HALF_DOME_SNAKE_DIKE", Faehigkeit.Fels, new[] { 5, 5, 5 }, "Snake Dike");
        Ist.Gleich(8, kern.Anspruch(nose, frei: true).Schwerste, "Nose frei");
        Ist.Wahr(kern.Zufallsteam(nose, 3, frei: true).All(k => k[Faehigkeit.Fels] >= 7), "frei: mindestens im Land vorn");      // höchstens einen Punkt unter der 8
        Ist.Wirft<ArgumentException>(() => kern.Zufallsteam("GIBT_ES_NICHT", 2), "Route unbekannt");

        Gegend("massiv_06_eiger_moench_jungfrau");
        Soll("ROUTE_EIGER_NORTH_FACE_HECKMAIR_ROUTE_1938_ROUTE", Faehigkeit.Eis, new[] { 6, 6, 6 }, "Heckmair");
        Soll("ROUTE_EIGER_NORTH_FACE_JAPANESE_DIRETTISSIMA", Faehigkeit.Fels, new[] { 7, 7, 7 }, "Japaner Direttissima");      // 1,04 % Sturz. Seit die Gefahr gleichmäßig steigt (EICHEN-B), macht der Schritt über 1 % keinen Sprung mehr, und Können 7 reicht
        Soll("ROUTE_EIGER_WEST_FLANK", Faehigkeit.Eis, new[] { 4, 4, 4 }, "Westflanke");
        /* Seit KARTEN-S 11 (Schneemenge je Monat, Reichweite der Wechten, steile Felder) braucht der Grat wieder Können 5 (STABIL) */ Soll("ROUTE_EIGER_MITTELLEGI_RIDGE_EIGER_TRAVERSE", Faehigkeit.Fels, new[] { 5, 5, 5 }, "Mittellegigrat");      // Seit FIX-12 schätzen sie die Gefahr so, wie danach gewürfelt wird: Wer mit Können 4 auch Absturzstellen schlechter erkennt, stürzt öfter als die 1,05 %, die er vorher zu sehen bekam. Damit fühlt er sich dort nicht mehr wohl. Ohne diesen Blick käme weiter 4 heraus (LAWINEN). Davor: Fels 4 und Eis 2 (Konzept A1). Ohne die Zacken ist der Grat 1.750 statt 1.963 m lang. Seit EICHEN-D hängen am Großen Turm die festen Seile aus der Karte, damit reicht Können 4 wieder
        Ist.Wahr(anders.Count == 0, "anders als erwartet: " + string.Join(", ", anders));
    }
}
