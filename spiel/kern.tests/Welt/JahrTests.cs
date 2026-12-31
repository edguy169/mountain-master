using MountainMaster.Kern;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Tests.Welt;

/// <summary>S1.2, Jahr und Stand der Welt.</summary>
public static class JahrTests
{
    private static readonly Lazy<(Datenbestand Daten, Ausruestung Aus)> Alles = new(() =>
    {
        var d = DatenLader.LadeDaten(Ort.Wurzel(), new LadeBericht());
        return (d, new Ausruestung(d["ausruestung"]));
    });
    public static Datenbestand Daten => Alles.Value.Daten;
    public static Weltjahr Jahr(string gegend, int jahr) => new(Daten, Alles.Value.Aus, Probenhilfe.Gelaende(gegend), jahr);

    [Pruefung("gegend")]   // lädt beim ersten Mal die Gegend mit
    public static void Jahr_1963_am_El_Capitan()
    {
        var g = Probenhilfe.Gelaende(Ort.Yosemite);
        var w = Jahr(Ort.Yosemite, 1963);
        bool Kennt(string id) => w.Kennt(g.Route(id)!.Nr);
        Ist.Wahr(Kennt("ROUTE_EL_CAPITAN_THE_NOSE") && Kennt("ROUTE_EL_CAPITAN_DIHEDRAL_WALL"), "Nose 1958 und Dihedral Wall 1962 sind bekannt");
        int cap = w.BekannteRouten(g.Route("ROUTE_EL_CAPITAN_THE_NOSE")!.Ziel).Count();
        Ist.Wahr(cap is >= 3 and <= 6, $"1963 kennt man nur wenige Routen am El Capitan, gefunden {cap}");
        Ist.Wahr(Jahr(Ort.Yosemite, 2020).BekannteRouten(g.Route("ROUTE_EL_CAPITAN_THE_NOSE")!.Ziel).Count() > 20, "2020 viele");
        Ist.Wahr(w.Hochtraeger(g.Routen[0].Ziel) is null, "keine Hochträger im Yosemite-Tal");
        Ist.Gleich("fels_1963", w.Neuestes("felssicherung")!.Id, "1963 gibt es nur Haken");
        Ist.Wahr(w.Neuestes("suchgeraet") is null, "noch kein Suchgerät");
        Ist.Gleich(6.0, w.SauerstoffflascheKg, "schwere Flaschen");
        Ist.Wahr(!w.MittelGegenHirnoedem && !w.MittelGegenLungenoedem, "noch keine Höhenmedizin");
        Ist.Wahr(w.ErfolgeBis1962.Any(e => e.Route == "ROUTE_EL_CAPITAN_THE_NOSE" && e.Jahr == 1960), "die Wiederholung der Nose von 1960 steht im Stand von 1962");
        Ist.Wahr(Math.Abs(w.AnteilBilder(g.Routen[0].Ziel) - .8) < 1e-12, "Bilder von 80 % der Bergseiten");
    }

    [Pruefung]
    public static void Bekannt_wird_nie_wieder_unbekannt_und_Ungeklaertes_steht_in_der_Liste()
    {
        foreach (string o in new[] { Ort.Yosemite, Ort.Eiger })
        {
            var g = Probenhilfe.Gelaende(o);
            Weltjahr? vorher = null;
            for (int j = Weltjahr.Erstes; j <= Weltjahr.Letztes; j++)
            {
                var w = Jahr(o, j);
                foreach (var r in g.Routen)
                {
                    if (vorher is not null) Ist.Wahr(vorher.Routen[r.Nr] == Routenstand.NochNicht || vorher.Routen[r.Nr] == w.Routen[r.Nr], $"{r.Id} ändert sich {j} rückwärts");
                    bool offen = r.Jahr is null && r.Vor1963 is not true && !(r.LeichtesterWeg && r.Vor1963 is null);
                    Ist.Gleich(offen, w.UngeklaerteRouten.Contains(r.Nr), r.Id + " in der Liste der ungeklärten");
                    if (r.Vor1963 is true) Ist.Wahr(w.Routen[r.Nr] is Routenstand.Bekannt or Routenstand.Versuch, r.Id + " gab es vor 1963");
                }
                foreach (var (teil, modelle) in w.Modelle) Ist.Wahr(modelle.Count > 0 || (teil == "suchgeraet" && j < 1980), $"{teil} gibt es {j}");
                vorher = w;
            }
            Console.WriteLine($"       {g.Name}, ungeklärt: {string.Join(", ", vorher!.UngeklaerteRouten.Select(i => g.Routen[i].Id))}");
            Console.WriteLine($"       {g.Name}, Hütten ohne Baujahr: {string.Join(", ", vorher.UnterkunftOhneBaujahr.Select(i => g.Orte[i].Name))}");
        }
        Ist.Wirft<ArgumentOutOfRangeException>(() => Jahr(Ort.Yosemite, 1962), "vor 1963");
        Ist.Wirft<ArgumentOutOfRangeException>(() => Jahr(Ort.Yosemite, 2021), "nach 2020");
    }

    [Pruefung]
    public static void Leichtester_Weg_und_ueblicher_Abstieg_sind_bekannt_sobald_der_Berg_bestiegen_ist()
    {
        foreach (string o in new[] { Ort.Yosemite, Ort.Eiger })
        {
            var g = Probenhilfe.Gelaende(o);
            foreach (var r in g.Routen.Where(r => r.LeichtesterWeg))
                Console.WriteLine($"       {r.Id} ({r.Name}), Jahr {r.Jahr?.ToString() ?? (r.Vor1963 is true ? "vor 1963" : "fehlt")}, bekannt ab {Enumerable.Range(1963, 58).First(j => Jahr(o, j).Kennt(r.Nr))}");
        }
        var y = Probenhilfe.Gelaende(Ort.Yosemite); var e = Probenhilfe.Gelaende(Ort.Eiger); var w = Jahr(Ort.Yosemite, 1963);
        foreach (string id in new[] { "EL_CAPITAN_EAST_LEDGES", "EL_CAPITAN_WANDERWEG", "LEANING_TOWER_ABSTIEG", "MIDDLE_CATHEDRAL_KAT_WALK", "SENTINEL_ROCK_ABSTIEGSRINNE", "WASHINGTON_COLUMN_NORTH_DOME_GULLY" })
            Ist.Wahr(w.Kennt(y.Route("MM_NEU_" + id)!.Nr), id + " kennt 1963 jeder, auch ohne Jahr in den Daten");
        int watkins = y.Route("MM_NEU_MOUNT_WATKINS_NORDRUECKEN")!.Nr;
        Ist.Wahr(y.Routen[watkins].Jahr == 1900 && w.Kennt(watkins), "auf den Mount Watkins kommt man zu Fuß, das kennt 1963 jeder (Schlussprüfung der Routen, 25.12.2026)");
        Ist.Wahr(!e.Route("ROUTE_MOENCH_EAST_RIDGE_NORTHEAST_ARM")!.LeichtesterWeg && !y.Route("ROUTE_EL_CAPITAN_THE_NOSE")!.LeichtesterWeg, "andere Routen zählen nicht dazu");
        // seit Schritt 4c stehen alle Routen der 23 Berge in der Karte, deshalb aus den Daten abgeleitet statt als Liste
        Ist.Folge(e.Routen.Where(r => r.Jahr is null && r.Vor1963 is not true && !r.LeichtesterWeg).Select(r => r.Id).Order(StringComparer.Ordinal).ToArray(),
            Jahr(Ort.Eiger, 2020).UngeklaerteRouten.Select(i => e.Routen[i].Id).Order(StringComparer.Ordinal).ToArray(), "die übrigen ohne Jahr bleiben unbekannt");
        Ist.Wahr(Jahr(Ort.Eiger, 1963).Kennt(e.Route("ROUTE_JUNGFRAU_EAST_FACE_RUBI_ROUTE")!.Nr), "die Rubi-Route hat jetzt ein Jahr (1935) und ist bekannt");
        Ist.Gleich(0, w.UngeklaerteRouten.Count(), "in Yosemite bleibt keine offen");
    }

    [Pruefung]
    public static void Karte_und_Stand_von_1962_widersprechen_sich_nicht()
    {
        foreach (string o in new[] { Ort.Yosemite, Ort.Eiger })
        {
            var g = Probenhilfe.Gelaende(o);
            foreach (var e in Jahr(o, 1963).ErfolgeBis1962.Where(e => e.Route is not null && e.Rekord == "Neue Route"))
            {
                var r = g.Route(e.Route!);
                Ist.Wahr(r is not null && Weltjahr.StandVon(r, 1963) == Routenstand.Bekannt, $"{e.Route} steht im Stand von 1962 und ist 1963 bekannt");
                if (r!.Jahr != e.Jahr) Console.WriteLine($"       {e.Route}: Karte {r.Jahr}, Stand von 1962 sagt {e.Jahr}");
            }
        }
    }

    [Pruefung]
    public static void Orte_und_Hochtraeger_nach_Jahr()
    {
        var g = Probenhilfe.Gelaende(Ort.Eiger);
        var moench = g.Orte.First(p => p.Name == "Mönchsjochhütte");
        Ist.Wahr(!Jahr(Ort.Eiger, 1978).Steht(moench.Nr) && Jahr(Ort.Eiger, 1979).Steht(moench.Nr), "die Mönchsjochhütte steht ab 1979");
        Ist.Wahr(Jahr(Ort.Eiger, 1963).Hochtraeger("OBJ_ALPS_BERNESE_ALPS_EIGER") is null, "keine Hochträger am Eiger");
        var w = Jahr(Ort.Yosemite, 1966);
        Ist.Gleich(new Hochtraegerstand("Himalaya", 64, 17), w.Hochtraeger("OBJ_HIMALAYA_KHUMBU_MAHALANGUR_HIMAL_MOUNT_EVEREST", "Nepal"), "1966 zwischen 1963 und 1970");
        Ist.Gleich(new Hochtraegerstand("China", 4, 0), w.Hochtraeger("OBJ_HIMALAYA_KHUMBU_MAHALANGUR_HIMAL_MOUNT_EVEREST", "China"), "von Norden zählt China");
        Ist.Wahr(w.Hochtraeger("OBJ_EAST_AFRICA_KILIMANJARO_MASSIF_KILIMANJARO", "Tansania") is null, "in Afrika nur Träger, keine Hochträger");
    }
}
