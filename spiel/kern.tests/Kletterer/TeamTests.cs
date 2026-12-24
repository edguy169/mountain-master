using MountainMaster.Kern;

namespace MountainMaster.Tests;

/// <summary>S2.5: Das gewürfelte Team passt zur Route (P334).</summary>
public static class TeamTests
{
    private const int Leute = 4;

    [Pruefung("gegend")]
    public static void Jede_Route_in_Yosemite_bekommt_ein_passendes_Team() => JedeRoute("massiv_09_yosemite", 71);

    [Pruefung("gegend")]
    public static void Jede_Route_am_Eiger_bekommt_ein_passendes_Team() => JedeRoute("massiv_06_eiger_moench_jungfrau", 67);

    private static void JedeRoute(string gegend, int soViele)
    {
        var kern = KletterHilfe.Neu(71);
        Ist.Wahr(kern.Betrete(gegend).Ok, "Gegend geladen");
        var routen = kern.Gelaende!.Routen;
        Ist.Gleich(soViele, routen.Count, "Routen");
        var ohne = new List<string>();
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
            Ist.Wahr(elite == (a.Schwerste > 7 ? 1 : 0), $"{route.Id}: {elite} Elite bei {a.Schwerste}");
            int soll = Math.Clamp(a.Schwerste, 4, 7);
            Ist.Wahr(werte.Where(w => w != 8).All(w => w == soll), $"{route.Id}: Stufe {string.Join(",", werte)} statt {soll}");
            foreach (var k in team)
            {
                int alter = k.Alter(new DateOnly(1963, 1, 1));
                Ist.Wahr(alter >= (k[a.Faehigkeit] == 8 ? 25 : 20) && alter <= 40, "Alter");
            }
            if (a.Schwerste == 0) ohne.Add(route.Id);
            // Felsleute müssen auch das Eis daneben schaffen (bei Eisleuten steht Fels auf derselben Stufe).
            if (a.Faehigkeit == Faehigkeit.Fels && team.Min(k => (int)k[Faehigkeit.Eis]) < Math.Min(route.WertEis, 5)) zweiteZuSchwer++;
            string art = $"{a.Faehigkeit} {(a.Schwerste > 7 ? "Land vorn + 1 Elite" : ((Vorlagenstufe)soll).ToString())}";
            je[art] = je.GetValueOrDefault(art) + 1;
            kern.Kartei.Leeren();
        }
        Ist.Gleich(0, zweiteZuSchwer, "auch das Eis neben dem Fels ist zu schaffen");
        Console.WriteLine($"    {gegend}: " + string.Join(", ", je.Select(x => $"{x.Key} {x.Value}")));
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
    public static void Die_Nose_mit_Haken_und_frei()
    {
        var kern = KletterHilfe.Neu(72);
        kern.Betrete("massiv_09_yosemite");
        const string nose = "ROUTE_EL_CAPITAN_THE_NOSE";
        Ist.Gleich(6, kern.Anspruch(nose).Schwerste, "mit Haken");
        Ist.Gleich(8, kern.Anspruch(nose, frei: true).Schwerste, "frei");
        Ist.Wahr(kern.Zufallsteam(nose, 3).All(k => k[Faehigkeit.Fels] == 6), "sehr gut");
        Ist.Gleich(1, kern.Zufallsteam(nose, 3, frei: true).Count(k => k[Faehigkeit.Fels] == 8), "frei: ein Elite");
        Ist.Wirft<ArgumentException>(() => kern.Zufallsteam("GIBT_ES_NICHT", 2), "Route unbekannt");
    }
}
