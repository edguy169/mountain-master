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
    /// <summary>Eine geführte Übungstour. Ihr Weg ist nicht die eigene Linie, und niemand ist dort der Erste (FIX-14, Punkt 105). Nur mit 18 sucht man sich wirklich eine neue Route.</summary>
    public bool Uebungstour => Lehre is { Plan.Id: not "18" };
    public string Uebungsziel => Bergname(Berg);
    /// <summary>Läuft gerade eine Lektion am Berg?</summary>
    private Lektion? Lektion => _t.Unterwegs && Lehre?.Jetzt is { Seite.Length: 0 } l ? l : null;
    public bool InKindheit => Kind is not null || _z.Kindheit.Length > 0;

    /// <summary>Gerechnet wird die Welt ab 1963, davor gibt es sie nicht. Eine Tour von 1952 läuft deshalb am selben Tag von 1963, gezeigt wird das richtige Jahr.</summary>
    private int JahreFrueher => Kind is { } k && (Lehre is not null || _z.Kindertour) ? Math.Max(0, Weltjahr.Erstes - (k.Geboren.Year + k.Alter)) : 0;

    // ---- Anfangen ------------------------------------------------------------------------------------------------------------------------------

    /// <summary>Man baut den Jungen, mit dem man anfängt. Dafür gibt es dieselben Seiten wie für jeden neuen Kletterer.</summary>
    public string KindheitVomStart() { var seite = KindheitBeginnen(true); _z.OhneWelt = true; return seite; }
    public string KindheitBeginnen(bool ganz)
    {
        if (!Bereit) return Seitennamen.Karriere; _kern.RaeumeTourAb(); _kern.Kindheit = null; _kern.Kartei.Leeren(); _t = new Tourstand(); _z = new Zustand { Weltsaat = Saat(), Jahr = Weltjahr.Erstes, EndgueltigerTod = false, Kindheit = ganz ? Kindheitsart.Ganz.ToString() : Kindheitsart.Gleich18.ToString(), Teams = { new TeamStand() } };
        _neu = _kern.NeuerKletterer(_z.Jahr); (_neuNummer, _neuStufe, _nameSelbst) = (0, 0, false); if (_neu.Frau) { _neu.Frau = false; _neu.WuerfleAussehen(W); } _neu.Alter = 18; _z.Kindheitsregion = Regionen.Keys.First(); NimmHeimat(Regionen[_z.Kindheitsregion][0]); return Seitennamen.Heimat;
    }
    private IReadOnlyDictionary<string, IReadOnlyList<string>>? _regionen;
    /// <summary>Die Regionen und Wohnorte, deren Karten auf diesem Rechner liegen. Wer nur einen Teil der Karten hat, soll keine Kindheit anfangen, in der später ein Berg fehlt. Fehlt überall etwas, stehen alle da, und das Laden meldet die fehlende Karte.</summary>
    private IReadOnlyDictionary<string, IReadOnlyList<string>> Regionen
    {
        get
        {
            if (_regionen is not null) return _regionen; var alle = Kindheit.Regionen(_kern); var d = _kern.Karriereregeln.Daten["kindheit"]; var da = new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal);
            bool Liegt(string karte) => File.Exists(Path.Combine(Karten.Pfad(_kern.Wurzel, karte), "massiv.json")); string Karte(System.Text.Json.JsonElement x) => x.GetProperty("karte").GetString()!;
            foreach (var (region, orte) in alle)
            {
                if (!d.GetProperty("touren_auf_den_karten").GetProperty(region).EnumerateObject().All(t => Liegt(Karte(t.Value))) || !d.GetProperty("neue_route").GetProperty(region).EnumerateObject().Where(x => x.Value.ValueKind == System.Text.Json.JsonValueKind.Array).SelectMany(x => x.Value.EnumerateArray()).All(x => Liegt(x[0].GetString()!))) continue;
                var hier = orte.Where(o => !d.GetProperty("klettergaerten").TryGetProperty(o, out var kg) || Liegt(Karte(kg))).ToArray(); if (hier.Length > 0) da[region] = hier;
            }
            return _regionen = da.Count > 0 ? da : alle;
        }
    }
    private void NimmHeimat(string ort)
    {
        string liste = Neu.Namensliste; var (land, name) = Kindheit.Heimat(_kern, _z.Kindheitsregion, ort); _z.Kindheitsort = ort; Neu.SetzeHeimat(land, name); NachHeimat(liste, true);
    }
    /// <summary>Statt Land, Ort und Alter wählt man eine der sieben Regionen und einen Ort darin (P81).</summary>
    private JsonObject Kinderheimat() => NeuWerte(NeuerSchritt.Heimat, new JsonNode?[] { Zeile("region", "karriere_kindheit.neu_region", T(Regionstext(_z.Kindheitsregion)), Regionen.Keys.Select(r => T(Regionstext(r))), Stelle(Regionen.Keys.ToArray(), _z.Kindheitsregion)), Zeile("ort", "seite.heimat_ort", Wohnort(_z.Kindheitsort), Regionen[_z.Kindheitsregion].Select(Wohnort), Stelle(Regionen[_z.Kindheitsregion], _z.Kindheitsort)) }, true);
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
        _neu = null; _z.Kindheit = ""; var k = _kern.BeginneKindheit(a); k.Weg = art; k.OhneWelt = _z.OhneWelt; _z.Teams[0].Leute = new List<int> { k.Spieler }; if (art == Kindheitsart.Gleich18) k.BisAchtzehn(); return Seitennamen.Kindheit;
    }

    // ---- Die Geschichte ------------------------------------------------------------------------------------------------------------------------

    public JsonObject Kindheitsseite()
    {
        if (Kind is not { } k) return new JsonObject { ["art"] = "leer", ["titel"] = "", ["zeit"] = "", ["bild"] = "", ["text"] = new JsonArray(), ["antworten"] = new JsonArray(), ["tour"] = false, ["zeilen"] = new JsonArray(), ["plan"] = new JsonArray(), ["zum_plan"] = "", ["eigene"] = "", ["geht"] = true, ["grund"] = "" };
        if (PlanOffen(k)) return Wochenplanseite(k); if (k.Jetzt is null) return Schlussseite(k); if (_z.Kinderwarnung) return Warnseite(k);
        var s = k.Jetzt; bool tour = s?.Tour.Length > 0; var text = s?.Text.Select(t => _kern.Texte.Hole(t)).ToList() ?? new(); if (tour) text[^1] = Kindertext(Lehrplan.Hole(k.Plan(s!.Tour, 0))!.Texte + "vor"); var o = new JsonObject
        {
            ["art"] = s is null ? k.Stand == Kindheitsstand.Gestorben ? "tot" : "rueckblick" : "szene", ["titel"] = T("karriere_kindheit.alter", ("alter", k.Alter)), ["zeit"] = s is null ? "" : Fmt.MonatJahr(tour ? Lehrplan.Hole(k.Plan(s.Tour, 0))!.Monat : s.Tag.Month, s.Tag.Year), ["bild"] = s is null ? "ende" : tour ? "tour" : Bildname(s.Kennung), ["text"] = Texteliste(text),
            ["antworten"] = tour ? Texteliste(new[] { T("karriere_kindheit.losgehen"), T("karriere_kindheit.ueberspringen") }) : Texteliste(s?.Antworten.Select(t => _kern.Texte.Hole(t)) ?? new[] { T("karriere_kindheit.zum_start") }), ["tour"] = tour, ["zeilen"] = new JsonArray(), ["plan"] = new JsonArray(), ["zum_plan"] = s is not null && k.Alter < 18 && k.Gelernt.Contains("wochenplan") ? T("karriere_kindheit.plan_aendern") : "", ["eigene"] = KannEigene(k) ? T("karriere_kindheit.eigene_planen") : "", ["geht"] = true, ["grund"] = "",
        };
        return o;
    }
    /// <summary>Vor der gefährlichsten Wahl sagt der Mentor, was er davon hält, und man antwortet noch einmal (FIX-15, F05).</summary>
    private JsonObject Warnseite(Kindheit k) => new()
    {
        ["art"] = "szene", ["titel"] = T("karriere_kindheit.alter", ("alter", k.Alter)), ["zeit"] = Fmt.MonatJahr(k.Jetzt!.Tag.Month, k.Jetzt.Tag.Year), ["bild"] = "plan", ["text"] = Texteliste(new[] { T("karriere_kindheit.warnung_allein", ("mentor", K(k.Mentor).Vorname)) }),
        ["antworten"] = Texteliste(new[] { T("karriere_kindheit.warnung_bleiben"), T("karriere_kindheit.warnung_neu") }), ["tour"] = false, ["zeilen"] = new JsonArray(), ["plan"] = new JsonArray(), ["zum_plan"] = "", ["eigene"] = "", ["geht"] = true, ["grund"] = "",
    };
    private static string Bildname(string kennung) => kennung.StartsWith("wie_", StringComparison.Ordinal) || kennung.StartsWith("mit_", StringComparison.Ordinal) ? "plan" : kennung.StartsWith("treffen", StringComparison.Ordinal) ? "treffen" : kennung is "band" or "wand" or "eis" or "hoch" or "gross" ? "tour" : kennung;

    // ---- Der Wochenplan ab 13 (P77, P188) ----------------------------------------------------------------------------------------------------------

    private static readonly string[] Trainingsarten = { "fels", "eis", "ausdauer", "kraft" };
    private bool PlanOffen(Kindheit k) => k.Jetzt is { } s && (s.Kennung == "wochenplan" || _z.Kinderplan);
    /// <summary>Man verteilt die freien Tage im Monat mit den Pfeilen. Was übrig bleibt, ist Erholung.</summary>
    private JsonObject Wochenplanseite(Kindheit k)
    {
        bool erste = k.Jetzt!.Kennung == "wochenplan"; int rest = Planrest(k); var zeilen = Trainingsarten.Select((a, i) => (JsonNode?)Zeile(a, "karriere_kindheit.plan_" + a, Plantage((int)k.Training[i]))).Append(Zeile("rest", "karriere_kindheit.plan_erholung", Plantage(rest), 0));
        if (k.Freund != 0) zeilen = zeilen.Append(Zeile("freund", "karriere_kindheit.plan_freund", T(k.FreundTrainiertMit ? "karriere_kindheit.plan_mit" : "karriere_kindheit.plan_ohne", ("freund", K(k.Freund).Vorname))));
        return new JsonObject
        {
            ["art"] = "szene", ["titel"] = T("karriere_kindheit.alter", ("alter", k.Alter)), ["zeit"] = Fmt.MonatJahr(k.Jetzt.Tag.Month, k.Jetzt.Tag.Year), ["bild"] = "wochenplan", ["text"] = Texteliste(erste ? k.Jetzt.Text.Select(t => _kern.Texte.Hole(t)).Append(T("karriere_kindheit.plan_hilfe", ("tage", k.FreieTageImMonat))) : new[] { T("karriere_kindheit.plan_hilfe", ("tage", k.FreieTageImMonat)) }),
            ["antworten"] = Texteliste(new[] { T("karriere_kindheit.plan_fertig") }), ["tour"] = false, ["zeilen"] = new JsonArray(), ["plan"] = Liste(zeilen), ["zum_plan"] = "", ["eigene"] = "", ["geht"] = !erste || rest < k.FreieTageImMonat, ["grund"] = !erste || rest < k.FreieTageImMonat ? "" : T("karriere_kindheit.plan_erst"),
        };
    }
    private int Planrest(Kindheit k) => k.FreieTageImMonat - (int)k.Training.Sum();
    private string Plantage(int n) => T(n == 1 ? "karriere_kindheit.plan_ein_tag" : "karriere_kindheit.plan_tage", ("zahl", n));
    public void PlanAendern(string zeile, int richtung)
    {
        if (Kind is { Freund: not 0 } f && PlanOffen(f) && zeile == "freund") { f.FreundTrainiertMit = !f.FreundTrainiertMit; return; }
        if (Kind is not { } k || !PlanOffen(k) || Array.IndexOf(Trainingsarten, zeile) is not (>= 0 and var i)) return; var t = k.Training.ToArray(); int neu = (int)t[i] + Math.Sign(richtung); if (neu < 0 || neu > (int)t[i] && Planrest(k) == 0) return; t[i] = neu; k.SetzeTraining(t[0], t[1], t[2], t[3]);
    }
    public void PlanOeffnen() { if (Kind is { Jetzt: not null } k && k.Gelernt.Contains("wochenplan")) _z.Kinderplan = true; }
    private string PlanFertig(Kindheit k)
    {
        if (k.Jetzt!.Kennung != "wochenplan") { _z.Kinderplan = false; return Seitennamen.Kindheit; } if (Planrest(k) == k.FreieTageImMonat) return Seitennamen.Kindheit; double tage = k.Training.Sum(); k.Antworte(tage <= 4 ? 0 : tage <= 9 ? 1 : 2); return Seitennamen.Kindheit;
    }

    /// <summary>Man antwortet auf eine Szene der Geschichte. Gehört eine Tour dazu, heißt die erste Antwort losgehen und die zweite überspringen.</summary>
    public string KindheitAntwort(int nr)
    {
        if (Kind is not { } k) return Seitennamen.Start; if (k.Jetzt is not { } s) { if (k.Stand == Kindheitsstand.Fertig && k.NeueRoute == 0) { if (nr == 0) return StarteNeueRoute(); k.NeueRoute = 1; return Seitennamen.Kindheit; } if (k.Stand == Kindheitsstand.Fertig && (WeltOffen || !k.OhneWelt)) return NachDerKindheit(); return KindheitVorbei(k); }
        if (PlanOffen(k)) return PlanFertig(k); if (s.Tour.Length > 0) { if (nr == 0) return StarteLehrtour(s.Tour); if (nr == 1) k.Antworte(s.Vorschlag); return Seitennamen.Kindheit; }
        if (_z.Kinderwarnung) { if (nr == 0) { _z.Kinderwarnung = false; k.Antworte(s.Antworten.Count - 1); } else if (nr == 1) { _z.Kinderwarnung = false; k.NochmalUeberlegen(); } return Seitennamen.Kindheit; }
        if (nr >= 0 && nr < s.Antworten.Count) { if (k.VorherWarnen(nr)) _z.Kinderwarnung = true; else k.Antworte(nr); } return Seitennamen.Kindheit;
    }

    /// <summary>Ohne World Mode endet sie auf der Startseite. Lebt er, darf er in Einzeltouren mit.</summary>
    private string KindheitVorbei(Kindheit k)
    {
        int ich = k.Spieler, alter = k.Alter; _kern.Kindheit = null; _z = new Zustand();
        if (_kern.Kartei.Finde(ich) is { } er && !_kern.Koerper(ich).Tot) { _z.Kindkletterer = ich; _z.Jahr = er.Geburtstag.Year + alter; NeueTour(); }
        return Seitennamen.Start;
    }

    /// <summary>Ein Satz der Kindheit, mit den Namen, die darin vorkommen.</summary>
    private string Kindertext(string schluessel)
    {
        // Hat es mit 16 nicht geklappt, kommt man mit 17 noch einmal dorthin und hört nicht wörtlich dasselbe (FIX-14, Punkt 107)
        var k = Kind!; if (k.Alter > 16 && schluessel.Contains(".t16_", StringComparison.Ordinal) && _kern.Texte.Gibt(schluessel + "_wieder")) schluessel += "_wieder"; string muster = _kern.Texte.HoleIn(true, schluessel); var l = Lehre; string Name(int nr) => nr != 0 && _kern.Kartei.Finde(nr) is { } x ? x.Vorname : ""; var s = k.Jetzt;
        var werte = new (string, Func<object>)[] { ("mentor", () => Name(k.Mentor)), ("freund", () => Name(k.Freund)), ("zweiter", () => l is null ? k.ZweiterMentor : k.ZweiterMentor[(k.ZweiterMentor.IndexOf(' ') + 1)..]), ("ich", () => Name(k.Spieler)), ("fuehrer", () => l is null ? "" : K(l.Wer("fuehrer")).Vorname), ("ziel", () => s?.Ziel ?? ""), ("berg", () => _z.Teams.Count > 0 && _z.Gebiet.Length > 0 ? Bergname(Berg) : s?.Ziel ?? "") };
        return T(schluessel, werte.Where(w => (muster.Contains("{" + w.Item1 + "}", StringComparison.Ordinal) || muster.Contains("{" + w.Item1 + "!", StringComparison.Ordinal))).Select(w => (w.Item1, w.Item2())).ToArray());
    }

    // ---- Eine feste Tour --------------------------------------------------------------------------------------------------------------------------------

    /// <summary>Betritt die Karte, stellt alle an den Anfang des Wegs und zeigt die erste Lektion.</summary>
    private string StarteLehrtour(string id, int teil = 0)
    {
        if (id == "18") return StarteNeueRoute();         var k = Kind!; if ((Lehrplan.Hole(id)!.Planen ? new Kindertour("", "", "", "", 0, "") : k.AufDerKarte(id, teil)) is not { } wo) return Uebersprungen(); _kern.RaeumeTourAb(); var l = k.BeginneLehrtour(id, teil); var plan = l.Plan;
        var leute = new List<int> { k.Spieler }; leute.AddRange(plan.Mit.Where(m => m != "freund" || k.FreundKommtMit(id)).Select(l.Wer).Where(n => n != 0)); if (id == "16" && PruefungsRoute(wo.Karte, k) is { } pr) wo = wo with { Route = pr };
        if (plan.Planen) return KinderPlane(leute);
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
        var l = Lehre!; var linie = _kern.Ansicht.LinieAus(Planlinie); var auf = linie.Weg(_kern.Gelaende!, _kern.Unterwegs.Regeln, false, _kern.Welt!.Jahr.Steht); var ab = l.Plan.Abseilen ? auf.Abgeseilt() : auf.Hinunter(); var g = _kern.Gelaende!; int gipfel = _kern.GipfelVon(auf);
        var gr = _kern.StelleGruppe(Gepackt(), _t.Ich, auf, ab, _t.Beginn, false, false, true, uhr); var tour = _kern.NeueTour(new Tourverlauf { Gegend = _z.Gebiet, Beginn = _t.Beginn, BeginnUhr = uhr, Ausgangspunkt = linie.Start, Geplant = _z.Stil, FreiGeplant = false, Zielgipfel = gipfel < 0 ? null : gipfel, Ziellinie = linie.Route?.Id });
        l.Haenge(); tour.Beginne(gr); if (l.Plan.Selbst) tour.Spielweise = Entscheiden.Spielweise.Selbst; l.Haenge();
    }
    /// <summary>Was man am Ausgangspunkt einer festen Tour tun kann. Beim Wetterbericht wählt man, wann es losgeht.</summary>
    private List<Ding>? Lehrdinge()
    {
        if (Lehre is not { } l) return null; if (l.Jetzt is not { Seite: Seitennamen.Expedition } s) return new List<Ding> { new(T("seite.spiel_bereit", ("uhr", Fmt.Uhr(Gruppe?.Jetzt.Hour ?? 8))), (T(Untentexte[Los]), LehreLos)) };
        return new List<Ding> { new(Kindertext(l.Text(s.Id + "_frage")), l.Knoepfe.Select(k => (Kindertext(l.Text(s.Id + "_" + k.Id)), (Func<string>)(() => LehreAufSeite(s, k)))).ToArray()) };
    }
    private string LehreAufSeite(Lektion s, Lehrknopf k) { var l = Lehre!; if (k.Id.StartsWith("um", StringComparison.Ordinal)) StelleLehrtour(int.Parse(k.Id[2..], System.Globalization.CultureInfo.InvariantCulture)); l.Nimm(k); return ReferenceEquals(l.Jetzt, s) ? Seitennamen.Expedition : LehreLos(); }
    /// <summary>Der Wetterbericht im Radio stimmt, die Geschichte weiß ja, was kommt. Heute zieht am Nachmittag ein Gewitter auf.</summary>
    private JsonArray Lehrwetter() => Liste(Enumerable.Range(0, 5).Select(i => (JsonNode?)(i == 0 && Lehre!.Plan.Id == "11" ? new JsonObject { ["tag"] = Fmt.Wochentag(Tourtag), ["zeichen"] = Wetterzeichen[2], ["wort"] = T("karriere_kindheit.radio_gewitter"), ["achtung"] = true } : Tagesblick(Tourtag.AddDays(i), i == 1 ? Phase.Schlecht : Phase.Gut))));

    private string LehreLos() { _t.Unterwegs = true; _kern.BeginneSzenen(_t.Ich); Lehre!.Haenge(); return LehreWeiter(); }
    // ---- Mit 14 sucht man selbst aus und packt selbst ------------------------------------------------------------------------------------------------

    /// <summary>Vor dem Losgehen auf einer Tour, die man selbst plant.</summary>
    private bool Kinderplanung => Lehre is { Plan.Planen: true } && !_t.Laeuft && _t.Bericht is null;
    private HashSet<string>? _kinderwahl; private string _kinderwahlFuer = "";
    /// <summary>Kennungen der Routen, die mit 14 zur Wahl stehen, sonst nichts.</summary>
    private HashSet<string>? Kinderwahl { get { if (Lehre is not { Plan.Planen: true }) return null; if (_kinderwahlFuer != Kind!.Region) (_kinderwahl, _kinderwahlFuer) = (Kind.ZurAuswahl.Select(x => x.Route).ToHashSet(StringComparer.Ordinal), Kind.Region); return _kinderwahl; } }
    public bool DarfWaehlen(string karte, string route) => Kinderwahl is { } w ? w.Contains(route) : !Eigen || Gebiet.Berge.SelectMany(b => b.Routen).FirstOrDefault(r => r.Id == route) is not { } x || GabEs(x);
    /// <summary>Sie bleiben über Nacht draußen, auch wenn es ein schneller Tag schaffen würde.</summary>
    private int Kindernaechte => Lehre is { Plan.Planen: true } ? 1 : 0;

    private string KinderPlane(List<int> leute)
    {
        var l = Lehre!; var (karte, route) = Kind!.ZurAuswahl[0]; var gebiet = _ziele!.Gebiete.FirstOrDefault(g => g.Karte == karte); if (gebiet?.Berge.FirstOrDefault(b => b.Routen.Any(r => r.Id == route)) is not { } berg) return Uebersprungen();
        _z = new Zustand { Weltsaat = Saat(), Jahr = Weltjahr.Erstes, Monat = l.Plan.Monat, Kindertour = true, EndgueltigerTod = false, Bewaehrt = true, Gebiet = karte, Berg = berg.Id, Route = route, Teams = { new TeamStand { Leute = leute } } }; _t = new Tourstand(); l.HaengeWetter(); l.Weiter(); return Seitennamen.Ziel;
    }
    private const double PruefungHoch = 450;
    /// <summary>Die Route des zweiten Mentors: ihre schwerste Stelle ist einen Punkt schwerer als das, was man kann, und an einem Tag zu schaffen.</summary>
    private string? PruefungsRoute(string karte, Kindheit k)
    {
        int soll = k.Pruefungsschwere, jahr = k.Geboren.Year + k.Alter; if (_ziele!.Gebiete.FirstOrDefault(g => g.Karte == karte) is not { } gebiet) return null; double Hoch(Route r) => r.Linie[^1].Z - r.Linie[0].Z;
        return gebiet.Berge.SelectMany(b => Reiseziele.Bekannte(b, _z.Jahr).Where(r => r.Linie.Length > 1 && r.Jahr is { } j && j <= jahr && Hoch(r) is >= 200 and <= 1000).Select(r => (r.Id, Schwer: Anspruch.Aus(r, b.Hoehe, false).Schwerste, Hoch: Hoch(r)))).OrderBy(x => Math.Abs(x.Schwer - soll) * 1000 + Math.Abs(x.Hoch - PruefungHoch)).ThenBy(x => x.Id, StringComparer.Ordinal).Select(x => x.Id).FirstOrDefault();
    }
    private JsonObject Kinderziel()
    {
        var b = Berg; var zeilen = new List<JsonNode?>(); if (Gebiete.Count > 1) zeilen.Add(Zeile("gebiet", "seite.ziel_gebiet", Gebietsname(Gebiet), Gebiete.Count)); zeilen.Add(Bergzeile(b, Berge(Gebiet))); zeilen.Add(Routenzeile(false));
        if (Zielroute is { } r) { zeilen.Add(Zeile("", "seite.route_schwerste", Fmt.Zahl(Anspruch.Aus(r, b.Hoehe, false).Schwerste), 0)); zeilen.Add(Zeile("", "seite.linie_hoehe", Fmt.Meter(r.Linie.Length > 1 ? r.Linie[^1].Z - r.Linie[0].Z : 0), 0)); }
        return new JsonObject { ["zeilen"] = Liste(zeilen), ["titel"] = Titel, ["zeit"] = Fmt.MonatJahr(_z.Monat, _z.Jahr - JahreFrueher), ["bild"] = Bilder.GetValueOrDefault(b.Id, ""), ["profil"] = Profil(Zielroute ?? Routen(b)[0]), ["karte"] = true, ["abenteuer"] = false, ["relief"] = new JsonObject() };
    }
    /// <summary>Beim Planen geht es dort weiter, wo man war. War die Tour schon zu Ende, geht es in der Geschichte weiter, den Bericht hat man gesehen.</summary>
    public string KinderNachLaden(string gespeichert) => NeueLinie ? Seitennamen.Linie : Kinderplanung ? gespeichert is Seitennamen.Packliste ? gespeichert : Seitennamen.Ziel : (Lehre is not null || Eigen) && _t.Bericht is not null ? Seitennamen.Bericht : Eigen ? gespeichert is Seitennamen.Packliste ? gespeichert : Seitennamen.Ziel : Seitennamen.Kindheit;
    public string? KinderSeite(string von, bool weiter)
    {
        if (NeueLinie) return weiter ? NeueRouteLos() : BrichAb(); if (!Kinderplanung) return EigeneSeite(von, weiter); if (weiter) { Lehre!.Getan("ziel"); Lehre.Getan("wandziel"); return Seitennamen.Packliste; } if (von == Seitennamen.Packliste) return Seitennamen.Ziel;
        return BrichAb();
    }
    private string BrichAb() { Kind!.BrichLehrtourAb(); EigeneZu(); return Seitennamen.Kindheit; }
    /// <summary>Fertig gepackt. Vorher muss man selbst einmal etwas umgepackt haben.</summary>
    private string KinderLos()
    {
        var l = Lehre!; if (l.Jetzt is { Id: "packen" }) return Seitennamen.Packliste; if (!Betritt()) return Uebersprungen(); Packe(); var leute = _z.Teams[0].Leute.ToList(); _t = new Tourstand { Laeuft = true, Ich = Kind!.Spieler, Leute = leute, Beginn = new DateOnly(_z.Jahr, l.Plan.Monat, l.Plan.Tag) }; l.HaengeWetter();
        foreach (int n in leute) _kern.Ansicht.LerneBilder(n, _z.Berg); StelleLehrtour(l.Plan.Uhr); return Seitennamen.Expedition;
    }

    private string LehreWeiter() => Lehre!.Weiter() == Lehrstand.Fertig ? LehreZuEnde() : Lehre.Jetzt is { Seite.Length: > 0 } s ? s.Seite : Seitennamen.AmBerg;
    private string LehreZuEnde()
    {
        if (Lehre is { Plan.Id: "17" }) return StarteLehrtour("17", 1);                  // nach dem leichten Berg gleich zum großen Ziel
        if (Lehre is { Plan.Id: "13h" }) return StarteLehrtour("13", 1);                 // in Kalifornien nach dem Riss noch das Eis
        if (!Lehre!.Plan.Bericht) return NachLehre(true); if (_t.Laeuft) Beende(); return Seitennamen.Bericht;
    }
    public string NachBericht() { if (InKarriere) return NachKarrieretour(); if (Lehre is not null) return NachLehre(true); if (Eigen) return EigeneFertig(); NeueTour(); return Seitennamen.Ziel; }
    /// <summary>Zurück in die Geschichte.</summary>
    private string NachLehre(bool gegangen) { var k = Kind!; if (Lehre is { Plan.Id: "18" } l18) { k.NeueRoute = 2; if (gegangen) k.NeueRouteAusgang = _t.Ergebnis is { Tot: true } ? "tot" : l18.Hat("oben") ? "oben" : "nicht"; } k.NachLehrtour(gegangen); _kern.RaeumeTourAb(); _t = new Tourstand(); _z = new Zustand { Weltsaat = Saat(), Jahr = Weltjahr.Erstes, EndgueltigerTod = false, Teams = { new TeamStand { Leute = new List<int> { k.Spieler } } } }; return Seitennamen.Kindheit; }
    private string Uebersprungen() => NachLehre(false);

    /// <summary>Eine Lektion am Berg, auf derselben Seite wie jede Szene.</summary>
    private JsonObject Lehrszene(Lektion s)
    {
        var l = Lehre!; var g = Gruppe!; bool falsch = l.Folge.Length > 0 && l.Folge.StartsWith(l.Text(s.Id + "_"), StringComparison.Ordinal); string sagt = falsch ? l.Folge : l.Text(s.Id + "_sagt"); var text = new List<string>(); if (l.Folge.Length > 0 && !falsch) text.Add(Kindertext(l.Folge)); text.Add(Kindertext(l.Text(s.Id + "_lage")));
        // Gehen sie im Dunkeln, steht es da (FIX-14, Punkt 69)
        if (g.Stand == Entscheiden.Gruppenstand.Unterwegs && g.Stelle > 0 && !s.Id.Contains("nacht", StringComparison.Ordinal) && _kern.Vorausschau.Lage(g.Feld, g.Jetzt).Dunkel) text.Add(T("szene.mit_lampe"));
        return new JsonObject
        {
            ["karte"] = true, ["tabletten"] = new JsonArray(), ["tempo"] = new JsonArray(), ["vorn"] = new JsonArray(), ["sicherung"] = new JsonArray(), ["hinweise"] = new JsonArray(), ["umplanen"] = false, ["hinunter"] = false, ["spielweise"] = 0, ["notfall"] = s.Notfall, ["ziel"] = "", ["abbrechen"] = false, ["auftrag"] = "", ["titel"] = Kindertext(l.Text(s.Id)), ["text"] = string.Join(' ', text), ["zitate"] = s.Wer.Length > 0 && _kern.Texte.Gibt(sagt) ? Liste(new JsonNode?[] { new JsonObject { ["text"] = T("seite.spiel_zitat", ("text", Kindertext(sagt))), ["gesicht"] = Gesicht(l.Wer(s.Wer)) } }) : new JsonArray(), ["abstand"] = new JsonArray(),
            ["wahl"] = Liste(l.Knoepfe.Select((x, i) => (JsonNode?)new JsonObject { ["nr"] = i, ["name"] = Kindertext(l.Text(s.Id + "_" + x.Id)), ["zeit"] = "", ["meinung"] = "", ["art"] = "", ["geht"] = !l.Wartet })), ["leute"] = Liste(g.Leute.Select(m => Mensch(m.Wer, m.Koerper))), ["bis_ziel"] = "", ["essen"] = "",
            ["heute"] = Liste(l.Erlebt.Where(e => e.Wann.Date == g.Jetzt.Date && _kern.Texte.Gibt(l.Text(e.Id))).Select(e => (JsonNode?)new JsonObject { ["uhr"] = Fmt.Uhr(e.Wann.Hour), ["text"] = Kindertext(l.Text(e.Id)) })), ["leiste"] = Leiste(Seitennamen.AmBerg),
        };
    }
    /// <summary>Das Tagebuch einer festen Tour erzählt, was man selbst gemacht hat.</summary>
    private IEnumerable<Tagebucheintrag> Lehrtagebuch(Lehrtour l) => l.Erlebt.Where(e => _kern.Texte.Gibt(l.Text(e.Id))).Select(e => new Tagebucheintrag(DateOnly.FromDateTime(e.Wann), e.Wann.Hour, Kindertext(l.Text(e.Id)) + (e.Folge.Length > 0 ? ". " + Kindertext(e.Folge) : "")));
    private string LehreWaehle(int nr)
    {
        // Den Weg neu zeichnen geschieht auf der Karte. Die Lektion ist erst vorbei, wenn die neue Linie steht
        if (Lehre is { } l && nr >= 0 && nr < l.Knoepfe.Count && l.Knoepfe[nr].Tut == "seite:linie") { if (!l.Hat("band")) { l.Getan(l.Jetzt!.Id); return LehreWeiter(); } _kern.Ansicht.Dann(_kern.Ansicht.BeginneUmplanen); return Seitennamen.Linie; }
        return LehreGewaehlt(nr);
    }
    private bool Zeichnet => Lehre is { Jetzt.Id: "band" };
    private string LehreGewaehlt(int nr) => Lehre!.Waehle(nr) ? LehreWeiter() : Seitennamen.AmBerg;

    // ---- Was der Mentor dazu sagt und worauf er zeigt ----------------------------------------------------------------------------------------------------

    /// <summary>Was auf den Seiten einer Tour noch nicht dran war und deshalb fehlt, je nach Alter. Mit 14 ist alles offen.</summary>
    private const int Nie = 99;      // auf festen Touren gar nicht, auf den eigenen wieder
    private static readonly (string Was, int Ab, string Seite, string Art)[] Freigaben =
    {
        ("nav", 11, Seitennamen.AmBerg, "seite"), ("nav", 11, Seitennamen.Expedition, "seite"), ("umschalter", Nie, Seitennamen.AmBerg, "spielweise"), ("umplanen", 14, Seitennamen.AmBerg, "umplanen"), ("rucksaecke", 12, Seitennamen.AmBerg, "rucksaecke"), ("ganze_tour", 9, Seitennamen.AmBerg, "ganze_tour"), ("ich", 9, Seitennamen.AmBerg, "ich"),
        ("heute", 9, "", ""), ("spulen", Nie, Seitennamen.Expedition, "vorspulen"), ("vorraete", 12, Seitennamen.Expedition, "vorraete"), ("plan", Nie, Seitennamen.Expedition, "plan"), ("planung", Nie, Seitennamen.Planung, "aendern"), ("absagen", Nie, Seitennamen.Planung, "absagen"),
        ("wuerfeln", Nie, Seitennamen.Ziel, "wuerfeln"), ("gegend", Nie, Seitennamen.Ziel, "gegend"), ("neue_linie", Nie, Seitennamen.Route, "zeichnen"), ("neue_linie", Nie, Seitennamen.Route, "vorschlagen"), ("neue_linie", Nie, Seitennamen.Route, "weiter"), ("merken", Nie, Seitennamen.Linie, "merken"),
    };
    private int Freigegeben => Lehre?.Plan.Alter ?? int.MaxValue;
    /// <summary>Nein für einen Knopf, der auf dieser Tour noch nicht dran ist.</summary>
    public bool Freigabe(string seite, string art) => Lehre is null ? !Eigen || EigenErlaubt(seite, art) : Freigaben.All(f => f.Seite != seite || f.Art != art || f.Ab <= Freigegeben);

    /// <summary>Was über der Seite liegt: worauf der Mentor zeigt, was er sagt, wenn es keine Szene ist, und was noch fehlt. Leer ohne feste Tour.</summary>
    public JsonObject? Lehrblatt(string seite)
    {
        if (Lehre is null && Eigenblatt(seite) is { } eigen) return eigen; if (Lehre is not { } l || Seitennamen.Ueber.Contains(seite) || !Seitennamen.AufTour.Contains(seite) && seite != Seitennamen.Packliste && seite != Seitennamen.Ziel && seite != Seitennamen.Linie && seite != Seitennamen.Route) return null; if (seite == Seitennamen.Linie && Zeichnet) return Linienblatt(l); if (seite == Seitennamen.Linie && NeueLinie) return Neulinienblatt(l); var s = l.Jetzt; bool hier = s is not null && (s.Seite.Length == 0 ? Seitennamen.AmBerg : s.Seite) == seite; bool amBerg = hier && s!.Seite.Length == 0; string sagt = !hier ? "" : l.Folge.StartsWith(l.Text(s!.Id + "_"), StringComparison.Ordinal) ? l.Folge : l.Text(s.Id + "_sagt");
        return new JsonObject
        {
            ["aktiv"] = true, ["zeigt"] = !hier ? "" : s!.Zeigt.Length > 0 && !(s.Zeigt == "ansicht" && !l.Wartet) ? s.Zeigt : amBerg ? l.Knoepfe.Count == 1 ? "wahl0" : "antworten" : "", ["wartet"] = hier && l.Wartet, ["text"] = hier && !amBerg ? Kindertext(sagt) : "", ["name"] = hier && !amBerg && l.Wer(s!.Wer) is > 0 and var w ? s.Wer == "opa" ? T("karriere_kindheit.opa") : K(w).Vorname : "", ["gesicht"] = hier && !amBerg ? Gesicht(l.Wer(s!.Wer)) : new JsonObject(),
            ["fehlt"] = Texteliste(Freigaben.Where(f => f.Ab > Freigegeben).Select(f => f.Was).Distinct()), ["ueberspringen"] = T("karriere_kindheit.ueberspringen"), ["tabelle"] = hier && s!.Tabelle ? Liste(Enumerable.Range(0, 4).Select(z => (JsonNode?)Texteliste(Enumerable.Range(0, 3).Select(x => z + x == 0 ? "" : Kindertext(l.Text($"tab_{z}{x}")))))) : new JsonArray(),
        };
    }
    /// <summary>Was der Mentor beim Zeichnen sagt: erst das alte Stück weg, dann selbst weiterzeichnen, dann fertig machen lassen.</summary>
    private JsonObject Linienblatt(Lehrtour l)
    {
        var a = _kern.Ansicht; bool alt = true, fertig = false, selbst = false, schwer = false; if (a.Frage is { } q && a.Offen(q)) (alt, fertig, selbst, schwer) = (a.UeberAbbruch(q), a.IstFertig(q), a.Weitergezeichnet(q), a.UnnoetigSchwer(q)); var (was, zeigt) = alt ? ("weg", "loeschen") : schwer ? ("schwer", "undo") : fertig ? ("nehmen", "planen") : selbst ? ("fertig", "fertig") : ("zeichnen", "ansicht");
        return new JsonObject
        {
            ["aktiv"] = true, ["zeigt"] = zeigt, ["wartet"] = false, ["text"] = Kindertext(l.Text("linie_" + was)), ["name"] = K(Kind!.Mentor).Vorname, ["gesicht"] = Gesicht(Kind.Mentor), ["fehlt"] = Texteliste(Freigaben.Where(f => f.Ab > Freigegeben).Select(f => f.Was).Distinct()), ["ueberspringen"] = T("karriere_kindheit.ueberspringen"), ["tabelle"] = new JsonArray(),
        };
    }
    /// <summary>Man hat die Karte gedreht.</summary>
    public void KarteGedreht() => Lehre?.Getan("gedreht");
    public string LehreUeberspringen() => Lehre is null ? _kern.Ablauf.Seite : Uebersprungen();
}
