using System.Diagnostics;
using MountainMaster.Kern;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Linien;
using MountainMaster.Kern.Welt;
using MountainMaster.Kern.Wert;
using MountainMaster.Tests.Bewegung;
using MountainMaster.Tests.Welt;
using Linie = MountainMaster.Kern.Linien.Linie;

namespace MountainMaster.Tests.Wert;

/// <summary>Vom Tourverlauf zum Wert (S4.5): feste Touren an Eiger und El Capitan, und derselbe Berg als Everest verkleidet, solange es dessen Karte nicht gibt.</summary>
public static class TourwertungTests
{
    private const string Nordwand = "ROUTE_EIGER_NORTH_FACE_HECKMAIR_ROUTE_1938_ROUTE", Westflanke = "MM_NEU_EIGER_LEICHTESTER_WEG", Nose = "ROUTE_EL_CAPITAN_THE_NOSE", Salathe = "ROUTE_EL_CAPITAN_SALATH_WALL";
    private static readonly Dictionary<string, Unterwegs> Fertig = new();

    internal sealed class Buehne
    {
        public readonly Unterwegs U; public readonly Gelaende G; public readonly Tourwertung W; public readonly Linienbuch Linien; public readonly HashSet<int> Frauen = new(); public Wertregeln R => W.Regeln;
        public Buehne(string gegend, int jahr, string? gipfel = null, Bergangabe? alsob = null)
        {
            U = Fertig.TryGetValue(gegend + jahr, out var u) ? u : Fertig[gegend + jahr] = BewegungHilfe.Unterwegs(gegend, jahr); G = U.Welt.Gelaende; Linien = new Linienbuch(G);
            var l = new Linienregeln(JahrTests.Daten["linien"]); var r = WertTests.R.Value; int ort = gipfel is null ? -1 : Ort(gipfel);
            W = new Tourwertung(U, r, new Rekordbuch(U.Welt, r, new Steckregeln(JahrTests.Daten["haken"], JahrTests.Daten["wie_viel_los"]), l, o => o == ort ? alsob : null), new Tourgefahr(U, r, KoerperHilfe.Regeln), l, Frauen.Contains, Linien.Finde);
        }
        public int Ort(string name) => G.Orte.First(o => o.Art == "gipfel" && o.Name == name).Nr;
    }

    /// <summary>Schreibt eine Tour mit, so wie es S4 am Berg tut.</summary>
    internal sealed class Schreiber
    {
        public readonly Tourverlauf V; private readonly Buehne _b; private DateOnly _tag; private double _uhr = 4;
        public Schreiber(Buehne b, DateOnly tag, bool expedition, string? ziel, string? linie, params (int Wer, Tourrolle Rolle)[] leute)
        {
            _b = b; _tag = tag; V = new Tourverlauf { Gegend = b.G.Ordner, Beginn = tag, BeginnUhr = 4, Ausgangspunkt = 0, Expedition = expedition, Zielgipfel = ziel is null ? null : b.Ort(ziel), Ziellinie = linie };
            foreach (var (w, r) in leute) V.Teilnehmer.Add(new(w, r));
        }
        public Schreiber Klettere(IReadOnlyList<int> felder, int[] leute, Fortbewegung art = Fortbewegung.Frei, bool ab = false, string? linie = null, Func<Tourstueck, Tourstueck>? anders = null, double stunden = .5, int hoechstens = int.MaxValue)
        {
            foreach (var st in Kern.Bewegung.Weg.Ueber(_b.G, felder, _b.U.Regeln).Stellen.Take(hoechstens))
            {
                var s = new Tourstueck { Leute = leute, Tag = _tag, Uhr = _uhr, Stunden = stunden, Felder = st.Glieder.Select(g => g.Feld).ToArray(), Art = st.Klettern ? art : Fortbewegung.Gehen, Wert = st.Wert, Abwaerts = ab, Linie = linie, HoechsterPunkt = st.Glieder.Max(g => _b.G.Z[g.Feld]), Seil = Seilart.Gesichert };
                V.Stuecke.Add(anders is null ? s : anders(s)); (_tag, _uhr) = Verhaeltnisse.Zeit(_tag, _uhr + stunden);
            }
            return this;
        }
        public Schreiber Route(string id, int[] leute, Fortbewegung art = Fortbewegung.Frei, bool ab = false, Func<Tourstueck, Tourstueck>? anders = null, double stunden = .5) { var f = _b.G.Route(id)!.Felder; return Klettere(ab ? f.Reverse().ToArray() : f, leute, art, ab, id, anders, stunden); }
        public Schreiber Oben(string gipfel, int[] leute, int? chef = null) { int o = _b.Ort(gipfel); V.Gipfel.Add(new(o, _b.G.Orte[o].Feld, _tag, _uhr, leute, chef)); (_tag, _uhr) = Verhaeltnisse.Zeit(_tag, _uhr + .1); return this; }
        public Schreiber Rast(int[] leute, bool unten, bool biwak = false, int feld = 0, double stunden = 10) { var (t, u) = Verhaeltnisse.Zeit(_tag, _uhr + stunden); V.Rasten.Add(new(leute, feld, _tag, _uhr, t, u, unten, biwak)); (_tag, _uhr) = (t, u); return this; }
    }
    private static readonly int[] Zwei = { 1, 2 };
    private static (int, Tourrolle)[] Freunde => new[] { (1, Tourrolle.Teilnehmer), (2, Tourrolle.Teilnehmer) };
    private static bool Hat(Leistung l, Rekordart a, Rekordstufe s) => l.Gipfel.Any(g => g.Rekorde.Any(r => r.Art == a && r.Stufe == s));

    [Pruefung]
    public static void Nordwand_zu_zweit_ist_ein_ganz_normaler_Erfolg()
    {
        var b = new Buehne(Ort.Eiger, 1966); var s = new Schreiber(b, new(1966, 7, 20), false, "Eiger", Nordwand, Freunde).Route(Nordwand, Zwei).Oben("Eiger", Zwei).Route(Westflanke, Zwei, ab: true);
        var e = b.W.Rechne(s.V); var l = e.Leute[0].Leistungen.Single(); var g = l.Gipfel.Single();
        Ist.Gleich(Nordwand, g.Weg, "die Route wird an den Feldern erkannt"); Ist.Wahr(!g.NeueRoute && g.Frei && g.Rekorde.Count == 0, "kein Rekord mehr"); Ist.Gleich(4, l.Rang, "in einem Zug"); Ist.Gleich(1.0, l.RangMal, "in den Alpen kein Zuschlag");
        Ist.Gleich(6 + g.Rechnung.Gefahrstufen, l.Stufe, "Stelle (Eis 6 im Wasserfallkamin, Konzept A1) und Gefahr"); Ist.Wahr(g.Rechnung.Gefahr is > .01 and < .06, "gefährlich auch für gute Leute");
        BewegungHilfe.Nahe(70 * b.R.StufeMal(l.Stufe), e.Leute[0].Ansehen, .01, "Berg mal Stufe"); Ist.Gleich(e.Leute[0].Ansehen, e.Leute[1].Ansehen, "unter Freunden bekommt jeder den ganzen Wert"); Ist.Gleich(0.0, e.Leute[0].Ruhm, "ohne Rekord kein Ruhm");
        var z = Tourbericht.Zeilen(e.Leute[0], b.R); Ist.Wahr(z.Count == 5 && z.Any(x => x.Wert.Schluessel == "wert.stil_alpin") && z.Any(x => x.Wert.Schluessel == "wert.frei"), "fünf Zeilen im Bericht");
    }

    [Pruefung]
    public static void Winter_allein_und_ohne_Seil()
    {
        var b = new Buehne(Ort.Eiger, 1963); var eins = new[] { 1 }; (int, Tourrolle)[] ich = { (1, Tourrolle.Teilnehmer) };
        Leistung L(DateOnly tag, int[] leute, Func<Tourstueck, Tourstueck>? anders = null) => b.W.Rechne(new Schreiber(b, tag, false, "Eiger", Nordwand, leute.Length == 1 ? ich : Freunde).Route(Nordwand, leute, anders: anders).Oben("Eiger", leute).V).Leute[0].Leistungen[0];
        var winter = L(new(1963, 1, 10), Zwei); var sommer = L(new(1963, 7, 10), Zwei);
        Ist.Wahr(Hat(winter, Rekordart.WinterRoute, Rekordstufe.Wiederholung) && winter.Stufe == sommer.Stufe + 1, "1961 war die erste im Winter, das ist die Wiederholung"); Ist.Wahr(!sommer.Gipfel[0].Rekorde.Any(), "im Sommer nichts");
        var allein = L(new(1963, 7, 10), eins); Ist.Wahr(allein.Rang == 5 && allein.RangMal == 1.5 && Hat(allein, Rekordart.RangRoute, Rekordstufe.Erster), "allein war durch die Nordwand noch niemand"); BewegungHilfe.Nahe(1.5, allein.Gipfel[0].RekordeMal, 1e-9, "nur auf der Route neu, mal 1,5");
        var ohne = L(new(1963, 7, 10), eins, s => s with { Seil = Seilart.OhneSeil }); Ist.Wahr(ohne.Rang == 6 && Hat(ohne, Rekordart.RangBerg, Rekordstufe.Erster), "ohne Seil ist ein eigener Rang"); Ist.Wahr(ohne.Gipfel[0].Rechnung.Gefahr >= allein.Gipfel[0].Rechnung.Gefahr, "ohne Seil zählt der Absturz mit");
        var v = new Schreiber(b, new(1963, 7, 10), false, "Eiger", Nordwand, Freunde).Route(Nordwand, eins).Oben("Eiger", eins).V; Ist.Gleich(5, b.W.Rechne(v).Leute[0].Leistungen[0].Rang, "wartet der andere unten, ist er oben trotzdem allein"); Ist.Gleich(Rolle.Unten, b.W.Rechne(v).Leute[1].Rolle, "und der andere war nicht oben");
    }

    [Pruefung]
    public static void Die_Nose_zaehlt_auch_ohne_Gipfel_und_frei_mehr_als_mit_Haken()
    {
        var b = new Buehne(Ort.Yosemite, 1975); Schreiber S(Fortbewegung a) => new Schreiber(b, new(1975, 6, 1), false, "El Capitan", Nose, Freunde).Route(Nose, Zwei, a);
        var haken = b.W.Rechne(S(Fortbewegung.MitHaken).V).Leute[0]; var frei = b.W.Rechne(S(Fortbewegung.Frei).V).Leute[0]; var g = haken.Leistungen[0].Gipfel[0];
        Ist.Wahr(g.Ort == -1 && g.Weg == Nose && g.Berg.Name == "El Capitan" && !g.Frei && g.Rekorde.Count == 0, "am oberen Rand der Wand zu Ende, mit Haken kein Rekord"); BewegungHilfe.Nahe(70 * b.R.StufeMal(g.Stufe), haken.Ansehen, .01, "Berg mal Stufe");
        Ist.Wahr(Hat(frei.Leistungen[0], Rekordart.FreiRoute, Rekordstufe.Erster) && frei.Leistungen[0].Gipfel[0].Rechnung.Stelle == 8, "die erste freie Begehung"); Ist.Wahr(frei.Ansehen > haken.Ansehen, "frei ist mehr wert");
        var einmal = S(Fortbewegung.Frei); int i = einmal.V.Stuecke.FindIndex(x => x.Wert >= 7); einmal.V.Stuecke[i] = einmal.V.Stuecke[i] with { Art = Fortbewegung.MitHaken };
        var x = b.W.Rechne(einmal.V).Leute[0].Leistungen[0]; Ist.Wahr(!x.Gipfel[0].Frei && !Hat(x, Rekordart.FreiRoute, Rekordstufe.Erster) && x.Gipfel[0].Rechnung.Stelle == 8, "einmal hochgezogen ist nicht mehr frei, die übrigen Stellen zählen trotzdem ganz (P47)");
        var halb = new Schreiber(b, new(1975, 6, 1), false, "El Capitan", Nose, Freunde).Klettere(b.G.Route(Nose)!.Felder[..25], Zwei, Fortbewegung.MitHaken, linie: Nose); Ist.Gleich(0.0, b.W.Rechne(halb.V).Leute[0].Ansehen, "auf halber Höhe umgekehrt bringt an einer fertigen Route nichts");
        // Danach ist es eine Wiederholung
        b.W.Merke(S(Fortbewegung.Frei).V); Ist.Wahr(Hat(b.W.Rechne(S(Fortbewegung.Frei).V).Leute[0].Leistungen[0], Rekordart.FreiRoute, Rekordstufe.Wiederholung), "der Nächste ist die erste Wiederholung");
    }

    [Pruefung]
    public static void Neue_Route_erste_Wiederholung_und_danach()
    {
        var b = new Buehne(Ort.Yosemite, 1963); string route = "ROUTE_EL_CAPITAN_THE_SHIELD";       // in echt erst 1972
        Personenwert P(string id) => b.W.Rechne(new Schreiber(b, new(1963, 9, 1), false, "El Capitan", id, Freunde).Route(id, Zwei, Fortbewegung.MitHaken).V).Leute[0];
        var neu = P(route).Leistungen[0]; Ist.Wahr(neu.Gipfel[0].NeueRoute && Hat(neu, Rekordart.Route, Rekordstufe.Erster), "vor 1972 ist sie neu"); BewegungHilfe.Nahe(3, neu.Gipfel[0].RekordeMal, 1e-9, "mal 3, der Zuschlag für frei kommt nicht dazu");
        Ist.Wahr(P(route).Ruhm > 0, "eine neue Route bringt auch Ruhm");
        var v = new Schreiber(b, new(1963, 9, 1), false, "El Capitan", route, Freunde).Route(route, Zwei, Fortbewegung.MitHaken).V; b.W.Merke(v); Ist.Wahr(Hat(P(route).Leistungen[0], Rekordart.Route, Rekordstufe.Wiederholung), "dann die erste Wiederholung"); b.W.Merke(v);
        Ist.Wahr(!P(route).Leistungen[0].Gipfel[0].Rekorde.Any(r => r.Art == Rekordart.Route), "danach zählt nur noch die Schwere");
        Ist.Wahr(!Hat(P(Nose).Leistungen[0], Rekordart.Route, Rekordstufe.Erster) && !P(Nose).Leistungen[0].Gipfel[0].NeueRoute, "die Nose gab es 1963 schon");
        var weg = "MM_NEU_EL_CAPITAN_WANDERWEG"; var w = b.W.Rechne(new Schreiber(b, new(1963, 9, 1), false, "El Capitan", weg, Freunde).Route(weg, Zwei).Oben("El Capitan", Zwei).V).Leute[0]; Ist.Gleich(0.0, w.Ansehen, "der Wanderweg fängt höher an, als der Gipfel liegt, und bringt nichts (P340)");
    }

    [Pruefung]
    public static void Eigene_Linie_ist_neu_und_wird_wiedererkannt()
    {
        var b = new Buehne(Ort.Eiger, 1966); var plan = new Linienplaner(b.U.Welt, BewegungHilfe.Regeln, new Linienregeln(JahrTests.Daten["linien"]), b.Linien); var karte = new EigeneKarte(b.G.Berg, "wert", b.U.Welt.Szene); var kopf = new Plankopf(new Blick(8, 8, 8, 8), 8, true);
        int start = b.G.Route(Nordwand)!.Felder[0], gipfel = b.G.Orte[b.Ort("Eiger")].Feld; karte.Lerne(b.G.FelderInDerNaehe(b.G.X[gipfel], b.G.Y[gipfel], 1800), 2);
        var v = plan.Vorschlaege(karte, kopf, new[] { start }, new[] { gipfel }).First(x => x.Neu); var l = b.Linien.Merke(v.Linie);
        Tourverlauf T() => new Schreiber(b, new(1966, 8, 1), false, "Eiger", l.Id, Freunde).Klettere(l.Felder, Zwei, linie: l.Id).Oben("Eiger", Zwei).V;
        var e = b.W.Rechne(T()).Leute[0].Leistungen[0].Gipfel[0]; Ist.Wahr(e.NeueRoute && e.Weg == l.Id && e.Rekorde.Any(r => r.Art == Rekordart.Route && r.Mal == 3), "neu und mal 3");
        b.W.Merke(T()); Ist.Wahr(b.W.Rechne(T()).Leute[0].Leistungen[0].Gipfel[0].Rekorde.Any(r => r.Art == Rekordart.Route && r.Stufe == Rekordstufe.Wiederholung), "danach erste Wiederholung");
        // Beim Planen steht ungefähr dasselbe dabei (P316)
        var frisch = new Buehne(Ort.Eiger, 1966); var s = frisch.W.Schaetze(l, plan.Bild.Lies(karte, kopf), Expeditionsart.Alpinstil, false, false, new(1966, 8, 1))!; Ist.Wahr(s.Gipfel[0].NeueRoute && s.Wert(b.R) > 0, "geschätzt vor dem Losgehen"); Ist.Wahr(Math.Abs(s.Stufe - e.Stufe) <= 2, $"die Stufe stimmt ungefähr ({s.Stufe}, {e.Stufe})");
        Ist.Gleich(s.Stufe + 1, frisch.W.Schaetze(l, plan.Bild, Expeditionsart.Alpinstil, false, false, new(1966, 1, 1))!.Stufe, "im Winter eine Stufe mehr, das sieht er schon beim Planen (P246)");
    }

    [Pruefung]
    public static void Ueberschreitung_in_einem_Zug()
    {
        var b = new Buehne(Ort.Eiger, 1966); var g = b.G; int eiger = g.Orte[b.Ort("Eiger")].Feld, moench = g.Orte[b.Ort("Mönch")].Feld; var suche = new Bergbild(b.U.Welt, BewegungHilfe.Regeln); var alles = new EigeneKarte(g.Berg, "alles"); alles.Lerne(Enumerable.Range(0, g.N), 3);
        var grat = suche.Lies(alles, new Plankopf(new Blick(8, 8), 8)).Suche(new[] { eiger }, new[] { moench }, new Bergbild.Suchart())!;
        Tourverlauf T(bool pause) { var s = new Schreiber(b, new(1966, 7, 20), false, "Mönch", null, Freunde).Route(Westflanke, Zwei).Oben("Eiger", Zwei); if (pause) s.Rast(Zwei, true); return s.Klettere(grat, Zwei).Oben("Mönch", Zwei).V; }
        var zusammen = b.W.Rechne(T(false)).Leute[0]; var l = zusammen.Leistungen.Single(); Ist.Wahr(l.Gipfel.Count == 2 && l.UeberschreitungStufe == Rekordstufe.Danach && l.Ueberschreitung == 1.1, "zwei Gipfel in einem Zug, in den Alpen schon gemacht (P316)");
        BewegungHilfe.Nahe(l.Gipfel.Sum(x => x.Berg.Szene * b.R.StufeMal(x.Stufe) * x.RekordeMal) * 1.1, zusammen.Ansehen, .01, "alles zusammen mal 1,1");
        var einzeln = b.W.Rechne(T(true)).Leute[0]; Ist.Wahr(einzeln.Leistungen.Count == 2 && einzeln.Leistungen.All(x => x.UeberschreitungStufe is null), "wer dazwischen am Ausgangspunkt war, hat zwei Touren gemacht"); Ist.Wahr(einzeln.Ansehen < einzeln.Leistungen.Sum(x => x.Wert(b.R)), "die zweite zählt 5 % weniger");
    }

    /// <summary>Zum Ansehen: was jede Route einer Gegend zwei Freunden bringt, frei und mit Haken. Aufruf mit wert, Gegend und Jahr.</summary>
    public static void Tabelle(string gegend, int jahr, TextWriter aus)
    {
        var b = new Buehne(gegend, jahr);
        foreach (var r in b.G.Routen.Where(r => r.Felder.Length > 1 && !r.Versuch && r.GleichWie is null))
        {
            string berg = b.R.AngabeZu(r.Ziel)!.Name; if (b.G.Orte.All(o => o.Art != "gipfel" || o.Name != berg)) continue;
            Leistung? L(Fortbewegung a) { var s = new Schreiber(b, new(jahr, 7, 20), false, berg, r.Id, Freunde).Route(r.Id, Zwei, a); if (r.Felder.Contains(b.G.Orte[b.Ort(berg)].Feld)) s.Oben(berg, Zwei); return b.W.Rechne(s.V).Beste; }
            string T(Leistung? l) => l is null ? "nichts" : $"Stufe {l.Stufe} ({l.Gipfel[0].Rechnung.Stelle}+{l.Gipfel[0].Rechnung.Gefahrstufen}), Länge {l.Gipfel[0].Laenge:0.##} ({l.Gipfel[0].Hoehenmeter:0} m), Rekorde mal {l.Gipfel[0].RekordeMal:0.##}, Wert {l.Wert(b.R):0}{(l.Gipfel[0].InDerWand ? ", in der Wand" : "")}";
            aus.WriteLine($"{r.Name,-52} {r.Jahr,4}  frei {T(L(Fortbewegung.Frei))}  |  mit Haken {T(L(Fortbewegung.MitHaken))}  |  Gefahr {L(Fortbewegung.Frei)?.Gipfel[0].Rechnung.Gefahr:P1}");
        }
    }

    private static Bergangabe Everest => WertTests.R.Value.Angabe("Mount Everest", 8849);

    [Pruefung]
    public static void Expedition_verteilt_nach_Rolle_und_zaehlt_die_Hochtraeger()
    {
        var b = new Buehne(Ort.Eiger, 1963, "Eiger", Everest); (int, Tourrolle)[] team = { (1, Tourrolle.Leiter), (2, Tourrolle.Teilnehmer), (3, Tourrolle.Teilnehmer), (4, Tourrolle.Teilnehmer), (5, Tourrolle.Hochtraeger), (6, Tourrolle.Traeger) }; int[] oben = { 2, 3 };
        Tourverlauf T(int chef, int[] auf, bool flasche = true, int traeger = 1) { var t = team.Concat(Enumerable.Range(10, Math.Max(0, traeger - 1)).Select(n => (n, Tourrolle.Hochtraeger))).ToArray(); var s = new Schreiber(b, new(1963, 5, 1), true, "Eiger", Westflanke, t); foreach (var x in t.Where(x => x.Item2 == Tourrolle.Hochtraeger).Take(traeger)) s.Klettere(b.G.Route(Westflanke)!.Felder[..10], new[] { x.Item1 }); return s.Rast(auf, true).Route(Westflanke, auf, anders: p => flasche ? p with { MitFlasche = auf } : p).Oben("Eiger", auf, chef).V; }
        var e = b.W.Rechne(T(2, oben)); var l = e.Beste!; Ist.Gleich(2, l.Rang, "ein Hochträger über dem Basislager heißt unterstützt"); Ist.Wahr(Hat(l, Rekordart.WenigeOben, Rekordstufe.Wiederholung), "1963 waren erst neun Menschen oben (P318)"); Ist.Gleich(1.05, l.RangMal, "Zuschlag am hohen Berg");
        Ist.Gleich(1, l.Gipfel[0].Rechnung.Hoehe, "mit Flasche eine Stufe"); double w = l.Wert(b.R); foreach (var (wer, a) in new[] { (1, .25), (2, .8), (3, .4), (4, .1), (5, 0), (6, 0) }) BewegungHilfe.Nahe(w * a, e.Von(wer)!.Ansehen, .01, "Anteil von " + wer);
        Ist.Gleich(1, b.W.Rechne(T(2, oben, traeger: 13)).Beste!.Rang, "mit dreizehn ist es eine Belagerung"); var allein = b.W.Rechne(T(9, new[] { 3 })); Ist.Gleich(Rolle.Chef, allein.Von(3)!.Rolle, "wer allein oben ankommt, ist sein eigener Gipfelchef");
        Ist.Gleich(Rolle.LeiterUndChef, b.W.Rechne(T(1, new[] { 1, 2 })).Von(1)!.Rolle, "der Leiter führt selbst"); Ist.Gleich(Rolle.Oben, b.W.Rechne(T(2, new[] { 1, 2 })).Von(1)!.Rolle, "oder lässt sich hinaufführen, dann zählt er wie ein Teilnehmer");
        var ohne = b.W.Rechne(T(2, oben, false)).Beste!; Ist.Wahr(ohne.Gipfel[0].Rechnung.Hoehe == 3 && Hat(ohne, Rekordart.OhneSauerstoff, Rekordstufe.Erster) && ohne.Preise.Single() is { Name: "erster_achttausender_ohne_flasche_everest_k2", Wert: 25000 }, "der Erste ohne Sauerstoff");
        b.W.Merke(T(2, oben, false)); Ist.Wahr(b.W.Rechne(T(2, oben, false)).Beste!.Preise.Count == 0, "den Preis gibt es nur einmal"); Ist.Wahr(new Buehne(Ort.Eiger, 1979, "Eiger", Everest) is var c && c.W.Rechne(T(2, oben, false)).Beste!.Preise.Count == 0, "und nach 1978 gar nicht mehr");
    }

    [Pruefung]
    public static void Am_hohen_Berg_zaehlen_Fixseile_Alleingang_Winter_und_die_andere_Seite()
    {
        var b = new Buehne(Ort.Eiger, 1970, "Eiger", Everest); Leistung L(Tourverlauf v) => b.W.Rechne(v).Beste!; DateOnly mai = new(1970, 5, 1);
        Schreiber S(params int[] leute) => new(b, mai, true, "Eiger", Westflanke, leute.Select((n, i) => (n, i == 0 ? Tourrolle.Leiter : Tourrolle.Teilnehmer)).ToArray());
        var fremd = L(S(1, 2).Route(Westflanke, Zwei, Fortbewegung.AmFixseil, anders: p => p.Art == Fortbewegung.AmFixseil ? p with { Fixseil = Fixseilherkunft.Fremdes } : p).Oben("Eiger", Zwei, 1).V); var frei = L(S(1, 2).Route(Westflanke, Zwei).Oben("Eiger", Zwei, 1).V);
        Ist.Wahr(fremd.Rang == 1 && fremd.Stufe == frei.Stufe - 1, "an fremden Fixseilen eine Stufe weniger und Rang 1"); Ist.Wahr(frei.Rang == 4 && frei.Preise.Any(p => p.Name == "achttausender_alpinstil"), "in einem Zug ist es Alpinstil, 1970 als Erste");
        var eigenes = L(S(1, 2).Route(Westflanke, Zwei, anders: p => p with { FixseilGelegt = 2 }).Rast(Zwei, true).Route(Westflanke, Zwei, Fortbewegung.AmFixseil, anders: p => p.Art == Fortbewegung.AmFixseil ? p with { Fixseil = Fixseilherkunft.Eigenes } : p).Oben("Eiger", Zwei, 1).V);
        Ist.Wahr(eigenes.Rang == 3 && eigenes.Gipfel[0].Rechnung.Stelle == 3 && eigenes.Gipfel[0].Frei, "eigene Fixseile heißen selbstständig, die Stelle zählt wie beim Legen");
        var lager = L(S(1, 2).Klettere(b.G.Route(Westflanke)!.Felder[..20], Zwei).Rast(Zwei, false, feld: b.G.Route(Westflanke)!.Felder[19]).Klettere(b.G.Route(Westflanke)!.Felder[..20].Reverse().ToArray(), Zwei, ab: true).Rast(Zwei, true).Route(Westflanke, Zwei).Oben("Eiger", Zwei, 1).V); Ist.Gleich(3, lager.Rang, "ein vorbereitetes Lager auch");
        var allein = L(S(1).Route(Westflanke, new[] { 1 }).Oben("Eiger", new[] { 1 }).V); Ist.Wahr(allein.Rang == 5 && allein.Preise.Any(p => p is { Name: "everest_allein", Wert: 15000 }) && allein.Preise.Any(p => p is { Name: "achttausender_allein", Wert: 5000 }), "allein, dafür gibt es zwei Preise");
        var winter = L(new Schreiber(b, new(1970, 1, 5), true, "Eiger", Westflanke, (1, Tourrolle.Leiter), (2, Tourrolle.Teilnehmer)).Route(Westflanke, Zwei).Oben("Eiger", Zwei, 1).V); Ist.Wahr(winter.Stufe == frei.Stufe + 2 && Hat(winter, Rekordart.Winter, Rekordstufe.Erster) && winter.Preise.Any(p => p is { Name: "achttausender_winter|Mount Everest", Wert: 1500 }), "der erste Winter, über 8.000 m zwei Stufen");
        Leistung Drueber(Buehne x, string ab) => x.W.Rechne(new Schreiber(x, new(x.U.Welt.Jahr.Jahr, 5, 1), true, "Eiger", Nordwand, (1, Tourrolle.Leiter), (2, Tourrolle.Teilnehmer)).Route(Nordwand, Zwei).Oben("Eiger", Zwei, 1).Route(ab, Zwei, ab: true).V).Beste!;
        Ist.Wahr(Drueber(b, Nordwand).UeberschreitungStufe is null, "auf derselben Seite hinunter ist keine Überschreitung"); var ue = Drueber(new Buehne(Ort.Eiger, 1963, "Eiger", Everest), Westflanke); Ist.Wahr(ue.UeberschreitungStufe == Rekordstufe.Erster && ue.Preise.Any(p => p.Name == "ueberschreitung_achttausender"), "auf der anderen Seite schon, 1963 als Erste");
        Ist.Wahr(new Buehne(Ort.Eiger, 1966) is var eiger && Drueber(eiger, Westflanke).UeberschreitungStufe is null, "in den Alpen ist es keine, da geht jeder auf dem leichten Weg hinunter");
    }

    /// <summary>FIX-5c, Fund A2: Anfang 1963 galt jeder Gipfel der Everest-Karte als bestiegen.</summary>
    [Pruefung]
    public static void Am_Everest_sind_1963_die_richtigen_Gipfel_noch_frei()
    {
        if (Ort.Karte(Ort.Everest) is null) throw new PruefungFaelltAus("die Karte vom Everest liegt nur in mountain-master-maps und ist hier nicht da");
        var b = new Buehne(Ort.Everest, 1963); var buch = b.W.Buch; int N(Rekordbuch x, string name) => x.AmBerg(b.Ort(name)).Begangen;
        foreach (string frei in new[] { "Lhotse Shar", "Lhotse Middle", "Cholatse", "Taboche", "Lobuche East", "Peak 41" }) Ist.Gleich(0, N(buch, frei), frei + " ist Anfang 1963 noch frei");
        foreach (string schon in new[] { "Mount Everest", "Lhotse", "Ama Dablam", "Nuptse", "Pumori" }) Ist.Wahr(N(buch, schon) > 0, schon + " ist Anfang 1963 bestiegen");
        var gipfel = b.G.Orte.Where(o => o.Art == "gipfel").ToArray(); Ist.Gleich((143, 131), (gipfel.Length, gipfel.Count(o => buch.AmBerg(o.Nr).Begangen == 0)), "Gipfel und davon frei, wie in erstbesteigungen.json");
        Ist.Wahr(gipfel.All(o => !buch.Gipfel(o.Nr).Erschlossen), "kein Gipfel am Everest liegt in einem erschlossenen Gebirge"); Ist.Wahr(b.G.RoutenAmZiel(buch.Gipfel(b.Ort("Taboche")).Id).All(nr => buch.AnRoute(b.G.Routen[nr].Id).Begangen == 0), "eine Route ohne Jahr macht einen freien Gipfel nicht bestiegen");
        // Mit den Jahren kommen die Erstbesteigungen dazu: Taboche 1974, Cholatse 1982
        Rekordbuch Im(int jahr) => new Buehne(Ort.Everest, jahr).W.Buch; var j74 = Im(1974); var j75 = Im(1975); Ist.Wahr(N(j74, "Taboche") == 0 && N(j75, "Taboche") > 0 && N(j75, "Cholatse") == 0, "im Jahr nach der ersten Besteigung ist er nicht mehr frei");
    }

    /// <summary>FIX-5c: Berühmtheit und Erstbesteigung kommen je Ziel aus den Listen, auch für die Nebengipfel in Alaska.</summary>
    [Pruefung]
    public static void Freie_Gipfel_und_Beruehmtheit_kommen_aus_den_Listen()
    {
        var r = WertTests.R.Value; int frei = 0;
        foreach (var x in JahrTests.Daten["erstbesteigungen"].GetProperty("ziele").EnumerateArray()) { string id = x.GetProperty("ziel").GetString()!; if (r.AngabeZu(id) is not { } a) continue; Ist.Gleich(x.GetProperty("frei_ende_1962").GetBoolean(), a.FreiEnde1962 == true, id); Ist.Wahr(a.FreiEnde1962 != true || !a.Erschlossen, id + " war frei und kann nicht erschlossen sein"); if (a.FreiEnde1962 == true) frei++; }
        Ist.Wahr(frei > 650, $"{frei} freie Gipfel");
        foreach (var x in JahrTests.Daten["bergwerte"].GetProperty("ziele").EnumerateArray()) if (r.AngabeZu(x.GetProperty("ziel").GetString()!) is { } a) Ist.Gleich((x.GetProperty("bergwert").GetDouble(), x.GetProperty("ansehen").GetDouble()), (a.Ruhm, a.Szene), a.Id);
        Ist.Wahr(r.Angabe("Punkt 6.543", 6543, "OBJ_HIMALAYA_KHUMBU_MAHALANGUR_HIMAL_AMA_DABLAM") is { FreiEnde1962: true, Erschlossen: false }, "ein neuer Nebengipfel im Himalaya ist frei, bevor er in der Liste steht"); Ist.Wahr(r.Angabe("Punkt 2.962", 2962, "OBJ_ALPS_BERNESE_ALPS_BIETSCHHORN") is { FreiEnde1962: not true, Erschlossen: true }, "in den Alpen nicht");
    }

    [Pruefung]
    public static void Hoeher_als_alle_davor()
    {
        var w = new Buehne(Ort.Eiger, 1963).W; Ist.Wahr(Math.Abs(w.Anteilig(7000, .933, .8) - 1750) < .01 && w.Anteilig(900, .05, null) == 0 && w.Anteilig(900, .7, .8) == 0 && Math.Abs(w.Anteilig(900, .5, .4) - 27) < .01 && Math.Abs(w.Anteilig(900, .7, null) - 90) < .01, "Tabelle P190");
        var frei = new Bergangabe("", "Unbestiegen", 7500, 25, 50, false, false, false, 30); var b = new Buehne(Ort.Eiger, 1963, "Eiger", frei with { Hoehe = 3967 });
        Tourverlauf T(int stellen) => new Schreiber(b, new(1963, 7, 1), true, "Eiger", Westflanke, (1, Tourrolle.Leiter), (2, Tourrolle.Teilnehmer), (3, Tourrolle.Teilnehmer)).Klettere(b.G.Route(Westflanke)!.Felder, new[] { 2 }, linie: Westflanke, hoechstens: stellen).V;
        int alle = Kern.Bewegung.Weg.Auf(b.G, b.G.Route(Westflanke)!, b.U.Regeln).Stellen.Count; var e = b.W.Rechne(T(alle - 1));
        Ist.Wahr(e.Beste is null && e.Von(2) is { HoechsterPunkt: true, Ansehen: > 0 } && e.Von(3)!.Ansehen > 0 && e.Von(3)!.Ansehen < e.Von(2)!.Ansehen, "knapp unter dem Gipfel bringt etwas, dem am höchsten am meisten"); Ist.Gleich(0.0, b.W.Rechne(T(3)).Von(2)!.Ansehen, "ganz unten nichts");
        Ist.Gleich(0.0, new Buehne(Ort.Eiger, 1963).W.Rechne(T(alle - 1)).Von(2)!.Ansehen, "auf einem Berg, auf dem schon alle waren, auch nichts");
    }

    [Pruefung]
    public static void Erste_Frau_und_Drama()
    {
        var b = new Buehne(Ort.Eiger, 1963); b.Frauen.Add(2); var v = new Schreiber(b, new(1963, 7, 20), false, "Eiger", Nordwand, Freunde).Route(Nordwand, Zwei).Oben("Eiger", Zwei).V; var e = b.W.Rechne(v);
        BewegungHilfe.Nahe(e.Von(1)!.Ansehen * 1.5, e.Von(2)!.Ansehen, .01, "erste Frau in der Eiger-Nordwand, in der Szene mal 1,5"); BewegungHilfe.Nahe(100 * 5 * .1, e.Von(2)!.Ruhm, .01, "draußen mal 5"); Ist.Gleich(0.0, e.Von(1)!.Ruhm, "ihr Partner hat davon nichts");
        var c = new Buehne(Ort.Eiger, 1966); c.Frauen.Add(2); var v2 = new Schreiber(c, new(1966, 7, 20), false, "Eiger", Nordwand, Freunde).Route(Nordwand, Zwei).Oben("Eiger", Zwei).V; Ist.Gleich(c.W.Rechne(v2).Von(1)!.Ansehen, c.W.Rechne(v2).Von(2)!.Ansehen, "nach 1964 nicht mehr");
        v2.Vorfaelle.Add(new(1, Vorfallart.Tot, 0, new(1966, 7, 21), 5)); BewegungHilfe.Nahe(100 * 2 * .1, c.W.Rechne(v2).Von(2)!.Ruhm, .01, "ein Unglück bringt Schlagzeilen"); BewegungHilfe.Nahe(70 * c.R.StufeMal(c.W.Rechne(v2).Beste!.Stufe), c.W.Rechne(v2).Von(1)!.Ansehen, .01, "wer oben war und stirbt, behält sein Ansehen");
        // Für tot gehalten und zurück: feste 300 statt Berg mal 2, nur für ihn (S4.4b)
        var d = new Buehne(Ort.Eiger, 1966); var v3 = new Schreiber(d, new(1966, 7, 20), false, "Eiger", Nordwand, Freunde).Route(Nordwand, Zwei).Oben("Eiger", Zwei).V; double ohne = d.W.Rechne(v3).Von(2)!.Ruhm, partner = d.W.Rechne(v3).Von(1)!.Ruhm;
        v3.Vorfaelle.Add(new(2, Vorfallart.Vermisst, 0, new(1966, 7, 23), 5)); BewegungHilfe.Nahe(ohne + 300 * .1, d.W.Rechne(v3).Von(2)!.Ruhm, .01, "alle hielten ihn für tot, und er kommt zurück"); Ist.Gleich(partner, d.W.Rechne(v3).Von(1)!.Ruhm, "sein Partner hat davon nichts");
        v3.Vorfaelle.Add(new(2, Vorfallart.Gerettet, 0, new(1966, 7, 24), 5)); BewegungHilfe.Nahe(ohne + 300 * .1, d.W.Rechne(v3).Von(2)!.Ruhm, .01, "statt Berg mal 2, nicht dazu"); v3.Vorfaelle.Add(new(2, Vorfallart.Tot, 0, new(1966, 7, 22), 5)); Ist.Wahr(d.W.Rechne(v3).Von(2)!.Ruhm < 300 * .1, "wer wirklich tot ist, kommt nicht zurück");
    }

    [Pruefung]
    public static void Rechnen_ist_schnell_liest_keine_Datei_und_steht_nicht_im_Spielstand()
    {
        using var kern = new Spielkern(Ort.Wurzel(), 5); kern.Starte(Ort.Eiger); kern.BaueWelt(1966, 1); for (int i = 0; i < 40; i++) kern.Kartei.Nimm(new Kletterer { Vorname = "P" + i, Nachname = "Probe" }); var w = kern.Tourwertung; var b = new Buehne(Ort.Eiger, 1966);
        Tourverlauf T(int leute) { var alle = kern.Kartei.Alle.Take(leute).Select(k => k.Nummer).ToArray(); var s = new Schreiber(b, new(1966, 7, 20), false, "Eiger", Nordwand, alle.Select(n => (n, Tourrolle.Teilnehmer)).ToArray()); foreach (var p in alle.Chunk(2)) s.Route(Nordwand, p).Oben("Eiger", p); return s.V; }
        var wenig = T(4); var viel = T(40); w.Rechne(wenig); int vorherLang = kern.Speicherstand().Stand.ToJsonString().Length; long vorher = Dateizugriff.Gelesen + Dateizugriff.Geschrieben;
        double Miss(Tourverlauf v) { double x = double.PositiveInfinity; for (int i = 0; i < 5; i++) { var uhr = Stopwatch.StartNew(); w.Rechne(v); x = Math.Min(x, uhr.Elapsed.TotalSeconds); } return x; }
        double t4 = Miss(wenig), t40 = Miss(viel); Ist.Wahr(t40 <= .2, $"vierzig Leute in {t40 * 1000:0} ms"); Ist.Wahr(t40 / 40 <= 4 * t4 / 4 + .001, $"je Kopf gleich ({t4 * 250:0.0} und {t40 * 25:0.0} ms)");
        Ist.Gleich(vorher, Dateizugriff.Gelesen + Dateizugriff.Geschrieben, "keine Datei"); Ist.Gleich(vorherLang, kern.Speicherstand().Stand.ToJsonString().Length, "im Spielstand steht nichts davon");
    }
}
