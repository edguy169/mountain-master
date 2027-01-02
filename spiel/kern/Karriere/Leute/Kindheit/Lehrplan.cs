namespace MountainMaster.Kern.Karriere.Leute;

/// <summary>Was man auf den festen Touren der Reihe nach selbst macht (P188, Spalte „Was man danach einmal gemacht hat").</summary>
public static class Lehrplan
{
    private const string Fuehrer = "fuehrer", Opa = "opa", Mentor = "mentor", Freund = "freund", Zweiter = "zweiter", Niemand = "";
    private static Lehrknopf K(string id, string tut = "", string wenn = "") => new(id, tut, false, wenn);
    /// <summary>Falsch machen ist erlaubt. Man bekommt es gesagt und wählt noch einmal.</summary>
    private static Lehrknopf Falsch(string id, string tut = "") => new(id, tut, true);
    private static string[] L(params string[] x) => x;

    /// <summary>Die erste Tour mit dem Opa: Karte, Tempo, Pause, essen und trinken.</summary>
    private static readonly Lehrplantour Sieben = new("7", "karriere_kindheit.t7_", 7, 7, 12, L(Opa), new Lektion[]
    {
        new("karte", Lektionsort.Unten, 0, Opa, new[] { K("los") }, Zeigt: "ansicht", Lernt: L("karte")),
        new("tempo", Lektionsort.Hinauf, .06, Opa, new[] { K("langsam", "tempo:langsam"), K("normal", "tempo:normal"), K("schnell", "tempo:schnell") }, Lernt: L("kraefte")),
        new("bekannter", Lektionsort.Hinauf, .34, Opa, new[] { K("hallo") }),
        new("muede", Lektionsort.Hinauf, .55, Opa, new[] { K("pause", "rast:0.3"), Falsch("weiter", "kraft:-15"), K("heim", "umkehren marke:umgekehrt") }, Vorher: "muede", Lernt: L("pause")),
        new("essen", Lektionsort.Hinauf, .55, Opa, new[] { K("essen", "kraft:12") }, Lernt: L("essen"), Wenn: "!umgekehrt"),
        new("trinken", Lektionsort.Hinauf, .55, Opa, new[] { K("trinken", "kraft:12") }, Lernt: L("trinken"), Wenn: "!umgekehrt"),
        new("kraft", Lektionsort.Hinauf, .55, Opa, new[] { K("weiter") }, Zeigt: "seil", Wenn: "!umgekehrt"),
        new("oben", Lektionsort.Oben, 0, Opa, new[] { K("hinunter"), Falsch("bleiben", "rast:0.3") }, Wenn: "!umgekehrt"),
        new("heim", Lektionsort.Zuhause, 0, Opa, new[] { K("ende") }, Wenn: "!umgekehrt"),
        new("umgedreht", Lektionsort.Zuhause, 0, Opa, new[] { K("ende") }, Wenn: "umgekehrt"),
    }, Bericht: false);

    /// <summary>Der nächste Klettergarten mit dem Mentor, der Opa schaut zu: anseilen, sichern, klettern, ins Seil fallen, abseilen.</summary>
    private static readonly Lehrplantour Neun = new("9", "karriere_kindheit.t9_", 9, 6, 19, L(Mentor), new Lektion[]
    {
        new("knoten", Lektionsort.Fels, 0, Mentor, new[] { K("achter"), Falsch("schleife") }, Lernt: L("anseilen")),
        new("sichern", Lektionsort.Fels, 0, Mentor, new[] { K("festhalten", "zeit:0.4"), Falsch("umschauen") }, Lernt: L("sichern")),
        new("klettern", Lektionsort.Fels, 0, Mentor, new[] { K("los") }, Lernt: L("klettern")),
        new("sturz", Lektionsort.Hinauf, .3, Mentor, new[] { K("loslassen", "kraft:-6"), Falsch("lieber_nicht") }, Lernt: L("sturz")),
        new("oben", Lektionsort.Oben, 0, Mentor, new[] { K("abseilen") }, Lernt: L("abseilen")),
        new("heim", Lektionsort.Zuhause, 0, Opa, new[] { K("ende") }),
    }, Abseilen: true, Bericht: false);

    /// <summary>Etwas schwerer, mit Opa, Mentor und Freund: Wetterbericht, früh los, Gewitter, umkehren.</summary>
    private static readonly Lehrplantour Elf = new("11", "karriere_kindheit.t11_", 11, 8, 11, L(Mentor, Freund, Opa), new Lektion[]
    {
        new("wetter", Lektionsort.Unten, 0, Opa, new[] { K("um5"), K("um7"), K("um9") }, Zeigt: "wetter", Seite: "expedition", Lernt: L("wetter", "frueh_los")),
        new("rast", Lektionsort.Hinauf, .38, Freund, new[] { K("pause", "rast:0.4 kraft:15"), K("weiter") }, Vorher: "muede"),
        new("wolken", Lektionsort.Hinauf, .66, Mentor, new[] { K("umkehren", "umkehren marke:umgekehrt"), K("weiter", "gewitter:0.2") }, Lernt: L("umkehren")),
        new("donner", Lektionsort.Hinauf, .76, Mentor, new[] { K("umkehren", "umkehren"), Falsch("gipfel", "gewitter:0 zeit:0.2 kraft:-8") }, Wenn: "!umgekehrt", Vorher: "gewitter:0", Notfall: true),
        new("trocken", Lektionsort.Zuhause, 0, Mentor, new[] { K("ende") }, Wenn: "umgekehrt"),
        new("nass", Lektionsort.Zuhause, 0, Mentor, new[] { K("ende") }, Wenn: "!umgekehrt"),
    }, VonDerSeite: true);

    /// <summary>Die erste Wand mit dem Mentor: frei und mit Haken, Standplatz, Steinschlag, zurück am Seil.</summary>
    private static readonly Lehrplantour Zwoelf = new("12", "karriere_kindheit.t12_", 12, 7, 6, L(Mentor), new Lektion[]
    {
        new("frei", Lektionsort.Unten, 0, Mentor, new[] { K("versuchen", "kraft:-8 zeit:0.3") }),
        new("haken", Lektionsort.Unten, 0, Mentor, new[] { K("leiter", "kraft:-5 zeit:0.7") }, Lernt: L("frei_oder_haken")),
        new("vergleich", Lektionsort.Unten, 0, Mentor, new[] { K("einsteigen") }, Tabelle: true),
        new("stand", Lektionsort.Fels, .12, Mentor, new[] { K("zwei", "zeit:0.2"), Falsch("einer") }, Lernt: L("standplatz")),
        new("steine", Lektionsort.Fels, .45, Mentor, new[] { K("wand"), Falsch("hochschauen") }, Lernt: L("steinschlag"), Notfall: true),
        new("oben", Lektionsort.Oben, 0, Mentor, new[] { K("abseilen"), Falsch("abklettern") }, Lernt: L("rueckzug")),
        new("heim", Lektionsort.Zuhause, 0, Mentor, new[] { K("ende") }),
    }, Abseilen: true, Uhr: 6);

    /// <summary>Nur in Kalifornien und vor dem Eis: ein Riss am Tahquitz, den man mit Haken und Trittleiter hochsteigt (P188).</summary>
    private static readonly Lehrplantour DreizehnHaken = new("13h", "karriere_kindheit.t13h_", 13, 4, 12, L(Mentor), new Lektion[]
    {
        new("haken", Lektionsort.Fels, .15, Mentor, new[] { K("klang", "zeit:0.2"), Falsch("halb") }, Lernt: L("haken_schlagen")),
        new("leiter", Lektionsort.Fels, .45, Mentor, new[] { K("steigen", "kraft:-5 zeit:0.4"), Falsch("ziehen") }),
        new("heraus", Lektionsort.Fels, .7, Mentor, new[] { K("mit", "kraft:-3 zeit:0.3"), Falsch("lassen") }),
        new("oben", Lektionsort.Oben, 0, Mentor, new[] { K("abseilen") }),
        new("heim", Lektionsort.Zuhause, 0, Mentor, new[] { K("ende") }),
    }, Abseilen: true, Bericht: false, Uhr: 8);

    /// <summary>Eis mit dem Mentor: Steigeisen, am Seil über den Gletscher, der Mentor bricht ein, der Lawinenhang.</summary>
    private static readonly Lehrplantour Dreizehn = new("13", "karriere_kindheit.t13_", 13, 6, 28, L(Mentor), new Lektion[]
    {
        new("steigeisen", Lektionsort.Eis, 0, Mentor, new[] { K("anziehen", "zeit:0.2"), Falsch("ohne", "kraft:-4") }, Lernt: L("steigeisen")),
        new("seil", Lektionsort.Eis, 0, Mentor, new[] { K("abstand"), Falsch("nebeneinander") }, Lernt: L("gletscher")),
        new("spalte", Lektionsort.Eis, .3, Niemand, new[] { K("halten", "kraft:-12") }, Notfall: true),
        new("rettung", Lektionsort.Eis, .3, Mentor, new[] { K("flaschenzug", "kraft:-10 zeit:1"), Falsch("ziehen", "kraft:-8 zeit:0.2") }, Lernt: L("spalte"), Notfall: true),
        new("lawine", Lektionsort.Hinauf, .72, Mentor, new[] { K("umgehen", "zeit:0.4"), Falsch("queren") }, Lernt: L("lawinenhang")),
        new("oben", Lektionsort.Oben, 0, Mentor, new[] { K("hinunter") }),
        new("heim", Lektionsort.Zuhause, 0, Mentor, new[] { K("ende") }),
    }, Uhr: 5);

    /// <summary>Zwei Tage mit Mentor und Freund, und man führt selbst: Ziel, Packliste, Vorstieg, Nacht draußen, Nebel, das Band ist weg, die Hand vom Freund. In Kalifornien ist es eine Nacht in der Wand mit Säcken.</summary>
    private static readonly Lehrplantour Vierzehn = new("14", "karriere_kindheit.t14_", 14, 7, 18, L(Mentor, Freund), new Lektion[]
    {
        new("ziel", Lektionsort.Unten, 0, Mentor, Array.Empty<Lehrknopf>(), Zeigt: "weiter", Seite: "ziel", Lernt: L("route"), Wenn: "!wand"),
        new("wandziel", Lektionsort.Unten, 0, Mentor, Array.Empty<Lehrknopf>(), Zeigt: "weiter", Seite: "ziel", Lernt: L("route"), Wenn: "wand"),
        new("packen", Lektionsort.Unten, 0, Mentor, Array.Empty<Lehrknopf>(), Zeigt: "spalten", Seite: "packliste", Lernt: L("packliste")),
        new("los", Lektionsort.Unten, 0, Mentor, new[] { K("los") }, Zeigt: "jetzt", Seite: "expedition"),
        new("nacht", Lektionsort.Hinauf, .3, Freund, new[] { K("biwak", "nacht"), Falsch("weiter", "zeit:0.3") }, Vorher: "abend", Lernt: L("nacht"), Wenn: "!wand"),
        new("saecke", Lektionsort.Hinauf, .15, Mentor, new[] { K("nachziehen", "saecke zeit:0.5"), Falsch("tragen", "kraft:-8") }, Lernt: L("saecke"), Wenn: "wand"),
        new("wandnacht", Lektionsort.Hinauf, .3, Mentor, new[] { K("anbinden", "nacht"), Falsch("ohne") }, Vorher: "abend", Lernt: L("nacht"), Wenn: "wand"),
        new("nebel", Lektionsort.Hinauf, .38, Freund, new[] { K("karte", "zeit:0.5"), Falsch("gerade", "zeit:0.5 kraft:-5") }, Vorher: "nebel:1", Lernt: L("nebel")),
        new("vorstieg", Lektionsort.Fels, .4, Mentor, new[] { K("ich"), Falsch("mentor") }, Lernt: L("vorstieg"), Spaetestens: .58),
        new("hand", Lektionsort.Hinauf, .6, Freund, new[] { K("verbinden", "verbinden zeit:0.3"), Falsch("weiter") }, Vorher: "wunde band", Lernt: L("verletzten_versorgen"), Notfall: true),
        // Ob es hier ein Stück gibt, um das man außen herumkommt, steht schon fest, wenn der Fels kommt. Gibt es keines, hält das Band, und der Mentor sagt, was man sonst getan hätte (FIX-14 E)
        new("band", Lektionsort.Hinauf, .6, Mentor, new[] { K("zeichnen", "seite:linie"), K("umkehren", "umkehren marke:umgekehrt") }, Wenn: "band", Lernt: L("route_aendern")),
        new("band_haelt", Lektionsort.Hinauf, .6, Mentor, new[] { K("weiter") }, Wenn: "!band", Lernt: L("route_aendern")),
        new("oben", Lektionsort.Oben, 0, Freund, new[] { K("hinunter") }, Wenn: "!umgekehrt"),
        new("heim", Lektionsort.Zuhause, 0, Mentor, new[] { K("ende") }),
    }, VonDerSeite: true, Planen: true, Uhr: 12);

    /// <summary>Der erste hohe Berg mit Mentor und Freund: wo man schläft, Kopfweh, warten oder weiter, und dass nur Absteigen hilft.</summary>
    private static readonly Lehrplantour Fuenfzehn = new("15", "karriere_kindheit.t15_", 15, 5, 28, L(Mentor, Freund), new Lektion[]
    {
        new("schlafen", Lektionsort.Unten, 0, Mentor, new[] { K("unten"), K("oben") }, Zeigt: "jetzt", Seite: "expedition", Lernt: L("tief_schlafen")),
        new("nacht_unten", Lektionsort.Unten, 0, Freund, new[] { K("schlafen", "nacht") }, Wenn: "schlafen_unten", Vorher: "abend"),
        new("nacht_oben", Lektionsort.Hinauf, .3, Freund, new[] { K("schlafen", "nacht") }, Wenn: "schlafen_oben", Vorher: "abend"),
        new("kopfweh", Lektionsort.Hinauf, .32, Mentor, new[] { K("hoehe"), Falsch("erkaeltung"), Falsch("hunger") }, Vorher: "kopfweh", Lernt: L("langsam_hoch")),
        new("warten", Lektionsort.Hinauf, .32, Mentor, new[] { K("warten", "ruhetag marke:gewartet"), K("weiter", "kraft:-10"), K("absteigen", "umkehren marke:umgekehrt") }, Lernt: L("trinken")),
        new("besser", Lektionsort.Hinauf, .5, Freund, new[] { K("langsam", "zeit:0.4"), Falsch("rennen", "kraft:-12") }, Wenn: "gewartet"),
        new("schlimmer", Lektionsort.Hinauf, .62, Mentor, new[] { K("absteigen", "umkehren marke:umgekehrt"), Falsch("weiter", "zeit:0.2") }, Wenn: "!gewartet", Lernt: L("absteigen"), Notfall: true, Vorher: "schlimmer"),
        new("oben", Lektionsort.Oben, 0, Mentor, new[] { K("hinunter"), Falsch("bleiben") }, Wenn: "!umgekehrt", Lernt: L("absteigen")),
        new("gipfel", Lektionsort.Zuhause, 0, Mentor, new[] { K("ende") }, Wenn: "!umgekehrt"),
        new("heim", Lektionsort.Zuhause, 0, Mentor, new[] { K("ende") }, Wenn: "umgekehrt"),
    }, VonDerSeite: true, Uhr: 13);

    /// <summary>Die Prüfung mit einem der Besten auf seiner Route: an der schwersten Stelle vorsteigen oder ehrlich nein sagen, bis zu fünf Versuche.</summary>
    private static readonly Lehrplantour Sechzehn = new("16", "karriere_kindheit.t16_", 16, 7, 9, L(Zweiter, Freund), new Lektion[]
    {
        new("treffen", Lektionsort.Unten, 0, Zweiter, new[] { K("mit") }),
        new("wand", Lektionsort.Hinauf, .2, Zweiter, new[] { K("nachsteigen", "kraft:-4") }),
        new("stelle", Lektionsort.Schwerste, .3, Zweiter, new[] { new Lehrknopf("versuchen", "versuch", Wenn: "!probiert"), new Lehrknopf("nochmal", "versuch", Wenn: "probiert"), new Lehrknopf("nein", "marke:geprueft marke:geschafft marke:ehrlich", Wenn: "!probiert"), new Lehrknopf("aufgeben", "marke:geprueft", Wenn: "probiert") }, Notfall: true),
        new("geschafft", Lektionsort.Hinauf, .3, Zweiter, new[] { K("weiter") }, Wenn: "gestiegen"),
        new("ehrlich", Lektionsort.Hinauf, .3, Zweiter, new[] { K("weiter") }, Wenn: "ehrlich"),
        new("gescheitert", Lektionsort.Hinauf, .3, Zweiter, new[] { K("umkehren", "umkehren") }, Wenn: "!geschafft"),
        new("oben", Lektionsort.Oben, 0, Zweiter, new[] { K("hinunter") }, Wenn: "geschafft"),
        new("heim", Lektionsort.Zuhause, 0, Zweiter, new[] { K("ende") }, Wenn: "geschafft"),
        new("heim_nicht", Lektionsort.Zuhause, 0, Zweiter, new[] { K("ende") }, Wenn: "!geschafft"),
    }, Uhr: 6);

    /// <summary>Die große Tour mit dem zweiten Mentor. Zuerst ein leichter hoher Berg, damit man sich gewöhnt.</summary>
    private static readonly Lehrplantour Siebzehn = new("17", "karriere_kindheit.t17_", 17, 7, 20, L(Zweiter, Freund), new Lektion[]
    {
        new("plan", Lektionsort.Unten, 0, Zweiter, new[] { K("gewoehnen"), Falsch("gleich") }, Zeigt: "jetzt", Seite: "expedition", Lernt: L("gewoehnen_planen")),
        new("gehen", Lektionsort.Hinauf, .35, Zweiter, new[] { K("langsam", "kraft:4"), Falsch("schnell", "kraft:-8") }),
        new("oben", Lektionsort.Oben, 0, Zweiter, new[] { K("hinunter") }),
        new("abend", Lektionsort.Zuhause, 0, Zweiter, new[] { K("weiter") }),
    }, VonDerSeite: true, Bericht: false, Uhr: 6);

    /// <summary>Danach das eigentliche Ziel, mehrere Tage am Stück.</summary>
    private static readonly Lehrplantour SiebzehnGross = new("17b", "karriere_kindheit.t17b_", 17, 7, 22, L(Zweiter, Freund), new Lektion[]
    {
        new("anfang", Lektionsort.Unten, 0, Zweiter, new[] { K("ruhig"), Falsch("gleich") }, Zeigt: "jetzt", Seite: "expedition", Lernt: L("gewoehnen_planen")),
        new("nacht", Lektionsort.Hinauf, .2, Zweiter, new[] { K("schlafen", "nacht") }, Vorher: "abend"),
        new("fuehren", Lektionsort.Fels, .25, Zweiter, new[] { K("vorsteigen", "kraft:-6"), K("nachsteigen") }, Spaetestens: .5),
        new("schwer", Lektionsort.Schwerste, .3, Zweiter, new[] { K("sichern", "kraft:-8 zeit:0.3"), Falsch("beeilen") }, Notfall: true),
        new("biwak", Lektionsort.Hinauf, .7, Zweiter, new[] { K("bleiben", "nacht"), Falsch("weiter", "zeit:0.3 kraft:-6") }, Vorher: "abend", Lernt: L("mehrere_tage")),
        new("oben", Lektionsort.Oben, 0, Zweiter, new[] { K("hinunter") }),
        new("heim", Lektionsort.Zuhause, 0, Zweiter, new[] { K("ende") }),
    }, VonDerSeite: true, Uhr: 12);

    /// <summary>Mit 18 die erste neue Route: mit dem Mentor die Wand ansehen, die Linie wählen oder zeichnen und sie im Sommer gehen. Ab hier gelten die normalen Regeln.</summary>
    private static readonly Lehrplantour Achtzehn = new("18", "karriere_kindheit.t18_", 18, 7, 1, L(Fuehrer, Freund), new Lektion[]
    {
        new("linie", Lektionsort.Unten, 0, Fuehrer, Array.Empty<Lehrknopf>(), Seite: "linie", Lernt: L("neue_route")),
        new("los", Lektionsort.Unten, 0, Fuehrer, new[] { K("los") }, Zeigt: "jetzt", Seite: "expedition"),
        new("neuland", Lektionsort.Hinauf, .3, Fuehrer, new[] { K("weiter") }),
        new("oben", Lektionsort.Oben, 0, Fuehrer, new[] { K("hinunter", "marke:oben") }),
        new("heim", Lektionsort.Zuhause, 0, Fuehrer, new[] { K("ende") }, Wenn: "oben"),
        new("heim_nicht", Lektionsort.Zuhause, 0, Fuehrer, new[] { K("ende") }, Wenn: "!oben"),
    }, VonDerSeite: true, Frei: true);

    private static readonly Dictionary<string, Lehrplantour> Alle = new[] { Achtzehn,  Sieben, Neun, Elf, Zwoelf, DreizehnHaken, Dreizehn, Vierzehn, Fuenfzehn, Sechzehn, Siebzehn, SiebzehnGross }.ToDictionary(t => t.Id, StringComparer.Ordinal);
    public static IEnumerable<Lehrplantour> Touren => Alle.Values;
    public static Lehrplantour? Hole(string id) => Alle.GetValueOrDefault(id);
}
