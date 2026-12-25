namespace MountainMaster.Kern.Karriere.Leute;

/// <summary>Was man auf den festen Touren der Reihe nach selbst macht (P188, Spalte „Was man danach einmal gemacht hat").</summary>
public static class Lehrplan
{
    private const string Opa = "opa", Mentor = "mentor", Freund = "freund", Zweiter = "zweiter", Niemand = "";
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
        new("muede", Lektionsort.Hinauf, .55, Opa, new[] { K("pause", "rast:0.3"), Falsch("weiter", "kraft:-15") }, Vorher: "muede", Lernt: L("pause")),
        new("essen", Lektionsort.Hinauf, .55, Opa, new[] { K("essen", "kraft:12") }, Lernt: L("essen")),
        new("trinken", Lektionsort.Hinauf, .55, Opa, new[] { K("trinken", "kraft:12") }, Lernt: L("trinken")),
        new("kraft", Lektionsort.Hinauf, .55, Opa, new[] { K("weiter") }, Zeigt: "seil"),
        new("oben", Lektionsort.Oben, 0, Opa, new[] { K("hinunter"), Falsch("bleiben", "rast:0.3") }),
        new("heim", Lektionsort.Zuhause, 0, Opa, new[] { K("ende") }),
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
    private static readonly Lehrplantour Elf = new("11", "karriere_kindheit.t11_", 11, 8, 11, L(Mentor, Freund), new Lektion[]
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

    private static readonly Dictionary<string, Lehrplantour> Alle = new[] { Sieben, Neun, Elf, Zwoelf, Dreizehn }.ToDictionary(t => t.Id, StringComparer.Ordinal);
    public static IEnumerable<Lehrplantour> Touren => Alle.Values;
    public static Lehrplantour? Hole(string id) => Alle.GetValueOrDefault(id);
}
