using System.Text.Json.Nodes;
using MountainMaster.Kern.Karriere.Leute;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Seiten.Spiel;

// Kindheit und Jugend als Tutorial (WM-KIND, P35, P188). Die Geschichte steht im Kern unter Karriere/Leute/Kindheit, hier wird sie zu denselben Seiten wie später
public sealed partial class Spielwerte
{
    private Kindheit? Kind => _kern.Kindheit;
    private Lehrtour? Lehre => Kind?.Lehrtour;
    /// <summary>Läuft gerade eine Lektion am Berg?</summary>
    private Lektion? Lektion => _t.Unterwegs && Lehre?.Jetzt is { Seite.Length: 0 } l ? l : null;
    public bool InKindheit => Kind is not null || _z.Kindheit.Length > 0;

    /// <summary>Gerechnet wird die Welt ab 1963, davor gibt es sie nicht. Eine Tour von 1952 läuft deshalb am selben Tag von 1963, gezeigt wird das richtige Jahr.</summary>
    private int JahreFrueher => Kind is { } k && (Lehre is not null || _z.Kindertour) ? Math.Max(0, Weltjahr.Erstes - (k.Geboren.Year + k.Alter)) : 0;

    // ---- Anfangen ------------------------------------------------------------------------------------------------------------------------------

    /// <summary>Man baut den Jungen, mit dem man anfängt. Dafür gibt es dieselben Seiten wie für jeden neuen Kletterer.</summary>
    public string KindheitBeginnen(bool ganz)
    {
        if (!Bereit) return Seitennamen.Karriere; _kern.RaeumeTourAb(); _kern.Kindheit = null; _kern.Kartei.Leeren(); _t = new Tourstand(); _z = new Zustand { Weltsaat = Saat(), Jahr = Weltjahr.Erstes, EndgueltigerTod = false, Kindheit = ganz ? Kindheitsart.Ganz.ToString() : Kindheitsart.Gleich18.ToString(), Teams = { new TeamStand() } };
        _neu = _kern.NeuerKletterer(_z.Jahr); (_neuNummer, _neuStufe) = (0, 0); if (_neu.Frau) { _neu.Frau = false; _neu.WuerfleAussehen(W); } _neu.Alter = 18; _z.Kindheitsregion = Regionen.Keys.First(); NimmHeimat(Regionen[_z.Kindheitsregion][0]); return Seitennamen.Heimat;
    }
    private IReadOnlyDictionary<string, IReadOnlyList<string>> Regionen => Kindheit.Regionen(_kern);
    private void NimmHeimat(string ort)
    {
        string liste = Neu.Namensliste; var (land, name) = Kindheit.Heimat(_kern, _z.Kindheitsregion, ort); _z.Kindheitsort = ort; Neu.SetzeHeimat(land, name); NachHeimat(liste, true);
    }
    /// <summary>Statt Land, Ort und Alter wählt man eine der sieben Regionen und einen Ort darin (P81).</summary>
    private JsonObject Kinderheimat() => NeuWerte(NeuerSchritt.Heimat, new JsonNode?[] { Zeile("region", "karriere_kindheit.neu_region", T(Regionstext(_z.Kindheitsregion)), Regionen.Count), Zeile("ort", "seite.heimat_ort", Wohnort(_z.Kindheitsort), Regionen[_z.Kindheitsregion].Count) });
    private void KinderheimatAendern(string zeile, int richtung)
    {
        if (zeile == "region") { _z.Kindheitsregion = Naechstes(Regionen.Keys.ToArray(), _z.Kindheitsregion, richtung); NimmHeimat(Regionen[_z.Kindheitsregion][0]); } else if (zeile == "ort") NimmHeimat(Naechstes(Regionen[_z.Kindheitsregion], _z.Kindheitsort, richtung));
    }
    private static string Regionstext(string region) => "karriere_kindheit.region_" + region switch { "Bayern" => "bayern", "Österreich" => "oesterreich", "Schweiz" => "schweiz", "Norditalien" => "norditalien", "Französische Alpen" => "frankreich", "Rockies" => "rockies", _ => "kalifornien" };
    private string Wohnort(string ort) => ort == "Nürnberg" ? T("karriere_kindheit.ort_nuernberg") : Ortsname(ort);

    /// <summary>Der Junge ist fertig, 1949 geht es los.</summary>
    private string KindheitFertig()
    {
        var n = Neu; var a = new Kindheitsangaben(_z.Kindheitsregion, _z.Kindheitsort, n.Vorname, n.Nachname, n.Aussehen, n.Talent, n.Schwerpunkt, n.Eigenschaften.ToArray(), Saat()); var art = Enum.Parse<Kindheitsart>(_z.Kindheit);
        _neu = null; _z.Kindheit = ""; var k = _kern.BeginneKindheit(a); k.Weg = art; _z.Teams[0].Leute = new List<int> { k.Spieler }; if (art == Kindheitsart.Gleich18) k.BisAchtzehn(); return Seitennamen.Kindheit;
    }

    // ---- Die Geschichte ------------------------------------------------------------------------------------------------------------------------

    public JsonObject Kindheitsseite()
    {
        if (Kind is not { } k) return new JsonObject { ["art"] = "leer", ["titel"] = "", ["zeit"] = "", ["bild"] = "", ["text"] = new JsonArray(), ["antworten"] = new JsonArray(), ["tour"] = false, ["zeilen"] = new JsonArray() };
        var s = k.Jetzt; bool tour = s?.Tour.Length > 0; var text = s?.Text.Select(t => _kern.Texte.Hole(t)).ToList() ?? new(); if (tour) text[^1] = Kindertext(Lehrplan.Hole(s!.Tour)!.Texte + "vor"); var o = new JsonObject
        {
            ["art"] = s is null ? k.Stand == Kindheitsstand.Gestorben ? "tot" : "rueckblick" : "szene", ["titel"] = T("karriere_kindheit.alter", ("alter", k.Alter)), ["zeit"] = s is null ? "" : Fmt.MonatJahr(s.Tag.Month, s.Tag.Year), ["bild"] = s is null ? "ende" : tour ? "tour" : Bildname(s.Kennung), ["text"] = Texteliste(text),
            ["antworten"] = tour ? Texteliste(new[] { T("karriere_kindheit.losgehen"), T("karriere_kindheit.ueberspringen") }) : Texteliste(s?.Antworten.Select(t => _kern.Texte.Hole(t)) ?? new[] { T("karriere_kindheit.zum_start") }), ["tour"] = tour, ["zeilen"] = s is null ? Rueckblick(k) : new JsonArray(),
        };
        return o;
    }
    private static string Bildname(string kennung) => kennung.StartsWith("wie_", StringComparison.Ordinal) || kennung.StartsWith("mit_", StringComparison.Ordinal) ? "plan" : kennung.StartsWith("treffen", StringComparison.Ordinal) ? "treffen" : kennung;
    private JsonArray Rueckblick(Kindheit k) => new();

    /// <summary>Man antwortet auf eine Szene der Geschichte. Gehört eine Tour dazu, heißt die erste Antwort losgehen und die zweite überspringen.</summary>
    public string KindheitAntwort(int nr)
    {
        if (Kind is not { } k) return Seitennamen.Start; if (k.Jetzt is not { } s) { _kern.Kindheit = null; _z = new Zustand(); return Seitennamen.Start; }
        if (s.Tour.Length > 0) { if (nr == 0) return StarteLehrtour(s.Tour); if (nr == 1) k.Antworte(s.Vorschlag); return Seitennamen.Kindheit; }
        if (nr >= 0 && nr < s.Antworten.Count) k.Antworte(nr); return Seitennamen.Kindheit;
    }

    /// <summary>Ein Satz der Kindheit, mit den Namen, die darin vorkommen.</summary>
    private string Kindertext(string schluessel)
    {
        var k = Kind!; string muster = _kern.Texte.HoleIn(true, schluessel); var l = Lehre; string Name(int nr) => nr != 0 && _kern.Kartei.Finde(nr) is { } x ? x.Vorname : ""; var s = k.Jetzt;
        var werte = new (string, Func<object>)[] { ("mentor", () => Name(k.Mentor)), ("freund", () => Name(k.Freund)), ("zweiter", () => k.ZweiterMentor), ("ich", () => Name(k.Spieler)), ("ziel", () => s?.Ziel ?? ""), ("berg", () => _z.Teams.Count > 0 && _z.Gebiet.Length > 0 ? Bergname(Berg) : s?.Ziel ?? "") };
        return T(schluessel, werte.Where(w => muster.Contains("{" + w.Item1 + "}", StringComparison.Ordinal)).Select(w => (w.Item1, w.Item2())).ToArray());
    }

    // ---- Eine feste Tour --------------------------------------------------------------------------------------------------------------------------------

    /// <summary>Betritt die Karte, stellt alle an den Anfang des Wegs und zeigt die erste Lektion.</summary>
    private string StarteLehrtour(string id, int teil = 0)
    {
        var k = Kind!; if (k.AufDerKarte(id, teil) is not { } wo) return Uebersprungen(); _kern.RaeumeTourAb(); var l = k.BeginneLehrtour(id, teil); var plan = l.Plan;
        var leute = new List<int> { k.Spieler }; leute.AddRange(plan.Mit.Select(l.Wer).Where(n => n != 0));
        _z = new Zustand { Weltsaat = Saat(), Jahr = Weltjahr.Erstes, Monat = plan.Monat, Kinderberg = wo.Berg, Kindertour = true, EndgueltigerTod = false, Bewaehrt = true, Gebiet = wo.Karte, Teams = { new TeamStand { Leute = leute } } };
        if (_ziele!.Gebiete.FirstOrDefault(g => g.Karte == wo.Karte) is not { } gebiet) return Uebersprungen(); var berg = gebiet.Berge.FirstOrDefault(b => wo.Route.Length > 0 ? b.Routen.Any(r => r.Id == wo.Route) : b.Name == wo.Ziel && Routen(b).Count > 0) ?? gebiet.Berge.FirstOrDefault(b => Routen(b).Count > 0) ?? gebiet.Berge[0];
        _z.Berg = berg.Id; _z.Route = berg.Routen.Any(r => r.Id == wo.Route) ? wo.Route : berg.Routen[0].Id; if (wo.Route.Length == 0 && wo.Berg.Length == 0 && berg.Name != wo.Ziel) _z.Kinderberg = wo.Ziel;
        _t = new Tourstand { Laeuft = true, Ich = k.Spieler, Leute = leute, Beginn = new DateOnly(_z.Jahr, plan.Monat, plan.Tag) }; l.Haenge(); if (!Betritt() || Kindertouren.Felder(_kern.Gelaende!, wo) is not { } felder) return Uebersprungen(); l.Haenge();
        if (wo.Route.Length == 0) _z.Linien.Gewaehlt = new Planlinie { Felder = felder, Gegend = wo.Karte, Ziel = _z.Berg, Hoehenmeter = _kern.Gelaende!.Z[felder[^1]] - _kern.Gelaende.Z[felder[0]] };
        foreach (int n in leute) _kern.Ansicht.LerneBilder(n, _z.Berg); StelleLehrtour(plan.Uhr); if (plan.VonDerSeite) { l.Weiter(); return Seitennamen.Expedition; } return LehreLos();
    }
    /// <summary>Alle stehen unten, fertig zum Losgehen. Hinunter geht es auf demselben Weg oder am Seil.</summary>
    private void StelleLehrtour(double uhr)
    {
        var l = Lehre!; var linie = _kern.Ansicht.LinieAus(Planlinie); var auf = linie.Weg(_kern.Gelaende!, _kern.Unterwegs.Regeln, false, _kern.Welt!.Jahr.Steht); var ab = l.Plan.Abseilen ? auf.Abgeseilt() : auf.Hinunter(); var g = _kern.Gelaende!; int gipfel = g.OrteAmFeld(linie.Ziel).FirstOrDefault(o => g.Orte[o].Art == "gipfel", -1);
        var gr = _kern.StelleGruppe(Gepackt(), _t.Ich, auf, ab, _t.Beginn, false, false, true, uhr); var tour = _kern.NeueTour(new Tourverlauf { Gegend = _z.Gebiet, Beginn = _t.Beginn, BeginnUhr = uhr, Ausgangspunkt = linie.Start, Geplant = _z.Stil, FreiGeplant = false, Zielgipfel = gipfel < 0 ? null : gipfel, Ziellinie = linie.Route?.Id });
        l.Haenge(); tour.Beginne(gr); if (l.Plan.Selbst) tour.Spielweise = Entscheiden.Spielweise.Selbst; l.Haenge();
    }
    /// <summary>Was man am Ausgangspunkt einer festen Tour tun kann. Beim Wetterbericht wählt man, wann es losgeht.</summary>
    private List<Ding>? Lehrdinge()
    {
        if (Lehre is not { } l) return null; if (l.Jetzt is not { Seite: Seitennamen.Expedition } s) return new List<Ding> { new(T("seite.spiel_bereit", ("uhr", Fmt.Uhr(Gruppe?.Jetzt.Hour ?? 8))), (T(Untentexte[Los]), LehreLos)) };
        return new List<Ding> { new(Kindertext(l.Text(s.Id + "_frage")), s.Knoepfe.Select(k => (Kindertext(l.Text(s.Id + "_" + k.Id)), (Func<string>)(() => LehreAufSeite(s, k)))).ToArray()) };
    }
    private string LehreAufSeite(Lektion s, Lehrknopf k) { var l = Lehre!; if (k.Id.StartsWith("um", StringComparison.Ordinal)) StelleLehrtour(int.Parse(k.Id[2..], System.Globalization.CultureInfo.InvariantCulture)); l.Nimm(k); return LehreLos(); }
    /// <summary>Der Wetterbericht im Radio stimmt, die Geschichte weiß ja, was kommt. Heute zieht am Nachmittag ein Gewitter auf.</summary>
    private JsonArray Lehrwetter() => Liste(Enumerable.Range(0, 5).Select(i => (JsonNode?)(i == 0 && Lehre!.Plan.Id == "11" ? new JsonObject { ["tag"] = Fmt.Wochentag(Tourtag), ["zeichen"] = Wetterzeichen[2], ["wort"] = T("karriere_kindheit.radio_gewitter"), ["achtung"] = true } : Tagesblick(Tourtag.AddDays(i), i == 1 ? Phase.Schlecht : Phase.Gut))));

    private string LehreLos() { _t.Unterwegs = true; _kern.BeginneSzenen(_t.Ich); Lehre!.Haenge(); return LehreWeiter(); }
    private string LehreWeiter() => Lehre!.Weiter() == Lehrstand.Fertig ? LehreZuEnde() : Seitennamen.AmBerg;
    private string LehreZuEnde()
    {
        if (!Lehre!.Plan.Bericht) return NachLehre(true); if (_t.Laeuft) Beende(); return Seitennamen.Bericht;
    }
    public string NachBericht() { if (Lehre is not null) return NachLehre(true); NeueTour(); return Seitennamen.Ziel; }
    /// <summary>Zurück in die Geschichte.</summary>
    private string NachLehre(bool gegangen) { var k = Kind!; k.NachLehrtour(gegangen); _kern.RaeumeTourAb(); _t = new Tourstand(); _z = new Zustand { Weltsaat = Saat(), Jahr = Weltjahr.Erstes, EndgueltigerTod = false, Teams = { new TeamStand { Leute = new List<int> { k.Spieler } } } }; return Seitennamen.Kindheit; }
    private string Uebersprungen() => NachLehre(false);

    /// <summary>Eine Lektion am Berg, auf derselben Seite wie jede Szene.</summary>
    private JsonObject Lehrszene(Lektion s)
    {
        var l = Lehre!; var g = Gruppe!; bool falsch = l.Folge.Length > 0 && l.Folge.StartsWith(l.Text(s.Id + "_"), StringComparison.Ordinal); string sagt = falsch ? l.Folge : l.Text(s.Id + "_sagt"); var text = new List<string>(); if (l.Folge.Length > 0 && !falsch) text.Add(Kindertext(l.Folge)); text.Add(Kindertext(l.Text(s.Id + "_lage")));
        return new JsonObject
        {
            ["karte"] = true, ["umplanen"] = false, ["spielweise"] = 0, ["notfall"] = s.Notfall, ["titel"] = Kindertext(l.Text(s.Id)), ["text"] = string.Join(' ', text), ["zitate"] = s.Wer.Length > 0 && _kern.Texte.Gibt(sagt) ? Liste(new JsonNode?[] { new JsonObject { ["text"] = T("seite.spiel_zitat", ("text", Kindertext(sagt))), ["gesicht"] = Gesicht(l.Wer(s.Wer)) } }) : new JsonArray(),
            ["wahl"] = Liste(l.Knoepfe.Select((x, i) => (JsonNode?)new JsonObject { ["nr"] = i, ["name"] = Kindertext(l.Text(s.Id + "_" + x.Id)), ["zeit"] = "", ["meinung"] = "", ["art"] = "", ["geht"] = !l.Wartet })), ["leute"] = Liste(g.Leute.Select(m => Mensch(m.Wer, m.Koerper))), ["essen"] = "",
            ["heute"] = Liste((_kern.Szenen?.Heute() ?? Array.Empty<(string, string)>()).Select(h => (JsonNode?)new JsonObject { ["uhr"] = h.Item1, ["text"] = h.Item2 })), ["leiste"] = Leiste(Seitennamen.AmBerg),
        };
    }
    private string LehreWaehle(int nr) => Lehre!.Waehle(nr) ? LehreWeiter() : Seitennamen.AmBerg;

    // ---- Was der Mentor dazu sagt und worauf er zeigt ----------------------------------------------------------------------------------------------------

    /// <summary>Was auf den Seiten einer Tour noch nicht dran war und deshalb fehlt, je nach Alter. Mit 14 ist alles offen.</summary>
    private static readonly (string Was, int Ab, string Seite, string Art)[] Freigaben =
    {
        ("nav", 11, Seitennamen.AmBerg, "seite"), ("nav", 11, Seitennamen.Expedition, "seite"), ("umschalter", 14, Seitennamen.AmBerg, "spielweise"), ("umplanen", 14, Seitennamen.AmBerg, "umplanen"), ("rucksaecke", 12, Seitennamen.AmBerg, "rucksaecke"), ("ganze_tour", 9, Seitennamen.AmBerg, "ganze_tour"), ("ich", 9, Seitennamen.AmBerg, "ich"),
        ("heute", 9, "", ""), ("spulen", 14, Seitennamen.Expedition, "vorspulen"), ("vorraete", 12, Seitennamen.Expedition, "vorraete"), ("plan", 14, Seitennamen.Expedition, "plan"), ("planung", 14, Seitennamen.Planung, "aendern"), ("absagen", 14, Seitennamen.Planung, "absagen"),
    };
    private int Freigegeben => Lehre?.Plan.Alter ?? int.MaxValue;
    /// <summary>Nein für einen Knopf, der auf dieser Tour noch nicht dran ist.</summary>
    public bool Freigabe(string seite, string art) => Lehre is null || Freigaben.All(f => f.Seite != seite || f.Art != art || f.Ab <= Freigegeben);

    /// <summary>Was über der Seite liegt: worauf der Mentor zeigt, was er sagt, wenn es keine Szene ist, und was noch fehlt. Leer ohne feste Tour.</summary>
    public JsonObject? Lehrblatt(string seite)
    {
        if (Lehre is not { } l || Seitennamen.Ueber.Contains(seite) || !Seitennamen.AufTour.Contains(seite) && seite != Seitennamen.Packliste && seite != Seitennamen.Ziel && seite != Seitennamen.Linie) return null; var s = l.Jetzt; bool hier = s is not null && (s.Seite.Length == 0 ? Seitennamen.AmBerg : s.Seite) == seite; bool amBerg = hier && s!.Seite.Length == 0; string sagt = hier ? l.Text(s!.Id + "_sagt") : "";
        return new JsonObject
        {
            ["aktiv"] = true, ["zeigt"] = !hier ? "" : s!.Zeigt.Length > 0 && !(s.Zeigt == "ansicht" && !l.Wartet) ? s.Zeigt : amBerg ? l.Knoepfe.Count == 1 ? "wahl0" : "antworten" : "", ["wartet"] = hier && l.Wartet, ["text"] = hier && !amBerg ? Kindertext(sagt) : "", ["name"] = hier && !amBerg && l.Wer(s!.Wer) is > 0 and var w ? K(w).Vorname : "", ["gesicht"] = hier && !amBerg ? Gesicht(l.Wer(s!.Wer)) : new JsonObject(),
            ["fehlt"] = Texteliste(Freigaben.Where(f => f.Ab > Freigegeben).Select(f => f.Was).Distinct()), ["ueberspringen"] = T("karriere_kindheit.ueberspringen"), ["tabelle"] = hier && s!.Tabelle ? Liste(Enumerable.Range(0, 4).Select(z => (JsonNode?)Texteliste(Enumerable.Range(0, 3).Select(x => z + x == 0 ? "" : Kindertext(l.Text($"tab_{z}{x}")))))) : new JsonArray(),
        };
    }
    /// <summary>Man hat die Karte gedreht.</summary>
    public void KarteGedreht() => Lehre?.Getan("gedreht");
    public string LehreUeberspringen() => Lehre is null ? _kern.Ablauf.Seite : Uebersprungen();
}
