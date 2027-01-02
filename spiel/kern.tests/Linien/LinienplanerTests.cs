using System.Diagnostics;
using MountainMaster.Kern;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Linien;
using MountainMaster.Kern.Welt;
using MountainMaster.Tests.Bewegung;
using MountainMaster.Tests.Welt;
using Linie = MountainMaster.Kern.Linien.Linie;

namespace MountainMaster.Tests.Linien;

/// <summary>Der Planer für neue Linien (S4.3, P136, P333, P168).</summary>
public static class LinienplanerTests
{
    private sealed record Lage(WeltAmBerg Welt, Gelaende G, Linienplaner Plan, int Start, int Gipfel);
    private static readonly Dictionary<(string, int), Lage> Lagen = new();

    private static Lage Am(string gegend, int jahr = 1966)
    {
        if (Lagen.TryGetValue((gegend, jahr), out var l)) return l;
        var w = BewegungHilfe.Welt(gegend, jahr, 1); var g = w.Gelaende;
        var p = new Linienplaner(w, BewegungHilfe.Regeln, new Linienregeln(JahrTests.Daten["linien"]), new Linienbuch(g));
        bool eiger = gegend == Ort.Eiger;
        var ab = g.Orte.First(o => eiger ? o.Name.StartsWith("Kleine Scheidegg") : o.Name == "Camp 4");
        p.Bild.Bereite();          // wie im Spiel beim Öffnen des Berges
        return Lagen[(gegend, jahr)] = new(w, g, p, ab.Feld >= 0 ? ab.Feld : g.FelderInDerNaehe(ab.X, ab.Y, 200)[0], g.Orte.First(o => o.Art == "gipfel" && o.Name == (eiger ? "Eiger" : "El Capitan")).Feld);
    }
    private static Route Route(Gelaende g, string name) => g.Routen.First(r => r.Felder.Length > 1 && r.Name.Contains(name));
    /// <summary>Er hat sich von hier aus mit dem Fernglas umgesehen.</summary>
    private static EigeneKarte Geschaut(Lage l, string wer, in Plankopf k, params int[] von)
    {
        var karte = new EigeneKarte(l.G.Berg, wer, l.Welt.Szene);
        foreach (int f in von.Length == 0 ? new[] { l.Start } : von) l.Welt.Lernen.Fernglas(karte, k.Blick, f, 1, true);
        return karte;
    }

    [Pruefung]
    public static void Ohne_Haken_findet_er_dasselbe_wie_die_Wegsuche()
    {
        foreach (string gegend in new[] { Ort.Yosemite, Ort.Eiger })
        {
            var l = Am(gegend);
            foreach (var zug in new[] { Zug.Keiner, Zug.Vorsichtig, Zug.Abenteuerlustig })
            {
                var kopf = new Plankopf(new Blick(6, 6, 5, 5, zug));
                var karte = Geschaut(l, "gleich|" + zug, kopf);
                var soll = l.Welt.Wegsuche.Wege(karte, kopf.Blick, l.Start, l.Gipfel);
                var ist = l.Plan.Vorschlaege(karte, kopf, new[] { l.Start }, new[] { l.Gipfel });
                Ist.Gleich(soll.Count, ist.Count, "gleich viele Linien");
                for (int i = 0; i < soll.Count; i++)
                {
                    Ist.Folge(soll[i].Felder, ist[i].Linie.Felder, "dieselben Felder");
                    BewegungHilfe.Nahe(soll[i].Gefahr, ist[i].Meinung.Gefahr, 1e-9, "dieselbe Gefahr"); BewegungHilfe.Nahe(soll[i].Grau, ist[i].Meinung.Unbekannt, 1e-9, "gleich viel unbekannt");
                }
            }
        }
    }

    [Pruefung]
    public static void Aus_dem_Strich_wird_eine_Kette_und_Luecken_sind_markiert()
    {
        var l = Am(Ort.Yosemite); var r = l.G.Routen.First(x => x.Felder.Length > 25 && x.Wand == "e01elcap" && x.Felder.Distinct().Count() == x.Felder.Length); var kopf = new Plankopf(new Blick(7, 5, 6, 6), 6, true); var karte = Geschaut(l, "strich", kopf);
        Linie Zieh(IReadOnlyList<int> s, Linie? davor = null) => l.Plan.AusStrich(s, karte, kopf, 4, 0, davor)!;

        var ganz = Zieh(r.Felder);
        Ist.Folge(r.Felder, ganz.Felder, "liegt alles aneinander, bleibt der Strich, wie er ist"); Ist.Gleich(1, ganz.Stuecke().Count, "nichts ergänzt"); Ist.Gleich(4, ganz.Von, "von wem");
        var zittern = r.Felder.SelectMany((f, i) => i % 5 == 2 ? new[] { f, r.Felder[i - 1], f, -1, f } : new[] { f }).ToArray();
        Ist.Folge(r.Felder, Zieh(zittern).Felder, "ein zitternder Strich ergibt dieselbe Linie");

        var loch = Zieh(r.Felder[..12].Concat(r.Felder[18..]).ToArray());
        Ist.Folge(r.Felder[..12], loch.Felder.Take(12).ToArray(), "vor der Lücke wie gezogen");
        Ist.Folge(r.Felder[18..], loch.Felder.Skip(loch.Anzahl - (r.Felder.Length - 18)).ToArray(), "danach auch");
        var st = loch.Stuecke().Where(s => s.Merkmal == Stueckmerkmal.Ergaenzt).ToArray();
        Ist.Wahr(st.Length == 1 && st[0].Von == 12 && st[0].Bis == loch.Anzahl - (r.Felder.Length - 18) - 1, "genau die Lücke ist markiert");
        Ist.Wahr(loch.Felder.Skip(st[0].Von).Take(st[0].Anzahl).All(f => Math.Abs(l.G.X[f] - l.G.X[r.Felder[15]]) < 500), "gefüllt wird in der Nähe und nicht außen herum");

        // Feld für Feld, zurück und in zwei Strichen
        var a = Zieh(r.Felder[..5]); var b = l.Plan.Tippe(a, r.Felder[5], karte, kopf)!;
        Ist.Folge(r.Felder[..6], b.Felder, "ein Feld weiter"); Ist.Folge(a.Felder, l.Plan.Zuruecknehmen(b)!.Felder, "und zurück");
        var c = l.Plan.Tippe(a, r.Felder[9], karte, kopf)!; Ist.Wahr(c.Anzahl > 6 && c.Ergaenzt(5) && !c.Ergaenzt(c.Anzahl - 1), "weiter weg füllt er"); Ist.Folge(a.Felder, l.Plan.Zuruecknehmen(c)!.Felder, "zurück geht das ganze ergänzte Stück");
        Ist.Folge(r.Felder, Zieh(r.Felder[20..], Zieh(r.Felder[..20])).Felder, "zwei Striche hintereinander sind eine Linie");
        Ist.Wahr(l.Plan.AusStrich(new[] { -1, r.Felder[0], r.Felder[0] }, karte, kopf) is null, "ein Feld ist keine Linie");
    }

    [Pruefung]
    public static void Ueber_einen_Gipfel_und_zurueck_bleibt_erhalten()
    {
        var l = Am(Ort.Eiger); var kopf = new Plankopf(new Blick(6, 6)); var karte = Geschaut(l, "zurueck", kopf); var r = l.G.Routen.First(x => x.Felder.Length > 20 && x.Felder.Contains(l.Gipfel) && x.LeichtesterWeg);
        int g = Array.IndexOf(r.Felder, l.Gipfel); var hin = r.Felder[Math.Max(0, g - 10)..(g + 1)]; var strich = hin.Concat(hin.Reverse().Skip(1)).ToArray();
        Ist.Folge(strich, l.Plan.AusStrich(strich, karte, kopf)!.Felder, "hinauf und auf demselben Weg hinunter");
    }

    [Pruefung]
    public static void Markiert_werden_die_schwersten_und_die_gefaehrlichsten_Stellen()
    {
        var l = Am(Ort.Eiger); var kopf = new Plankopf(new Blick(6, 6, 6, 6), 6, true); var karte = Geschaut(l, "stellen", kopf); var linie = Linie.Aus(Route(l.G, "Heckmair"));
        var m = l.Plan.Markiere(linie, karte, kopf); var bild = l.Plan.Bild;
        foreach (var art in new[] { Markierungsart.Schwer, Markierungsart.Gefahr })
        {
            var x = m.Where(s => s.Art == art).ToArray();
            Ist.Wahr(x.Length is >= 1 and <= 3, "eine bis drei je Art");
            double Schlimm(int f) => art == Markierungsart.Schwer ? bild.Drueber(f) : bild.Gefahr[f];
            Ist.Gleich(linie.Felder.Where(f => !bild.Grau[f]).Max(Schlimm), Schlimm(x[0].Feld), "die erste ist die schlimmste");
            for (int i = 1; i < x.Length; i++) Ist.Wahr(Schlimm(x[i].Feld) <= Schlimm(x[i - 1].Feld), "der Reihe nach");
            Ist.Wahr(x.SelectMany(s => Enumerable.Range(s.Von, s.Bis - s.Von + 1)).GroupBy(i => i).All(z => z.Count() == 1), "keine überlappt");
        }
        Ist.Wahr(m.All(s => !karte.Grau(s.Feld)), "was er nie sah, steht nicht als schwer da, sondern als unbekannt");
        // Die Stelle hängt an dem, der fragt: Für den Felsmann ist das Eis schwer, für den Eisgeher der Fels
        var fels = new Plankopf(new Blick(9, 3)); var eis = new Plankopf(new Blick(3, 9));
        int f1 = l.Plan.Markiere(linie, karte, fels)[0].Feld, f2 = l.Plan.Markiere(linie, karte, eis)[0].Feld;
        Ist.Wahr(l.G.Eis[f1] > l.G.Fels[f1] && l.G.Fels[f2] >= l.G.Eis[f2], "jeder hat seine schwerste Stelle");
    }

    [Pruefung]
    public static void Umwege_fuehren_ueber_Bekanntes_und_sind_wirklich_besser()
    {
        var l = Am(Ort.Eiger); var g = l.G; int zahl = 0, mitUmweg = 0; double laengste = 0;
        foreach (string name in new[] { "Heckmair", "Westflanke", "Mittellegi", "Südgrat" })
            foreach (bool gut in new[] { true, false })
            {
                var kopf = new Plankopf(new Blick(6, 6, 6, 6), 6, true); var karte = Geschaut(l, "umweg|" + name + gut, kopf); var linie = Linie.Aus(Route(g, name));
                if (gut) karte.Lerne(linie.Felder.SelectMany(f => g.FelderInDerNaehe(g.X[f], g.Y[f], 200)).Distinct(), 2);
                foreach (var s in l.Plan.Markiere(linie, karte, kopf))
                {
                    var uhr = Stopwatch.StartNew(); var u = l.Plan.Umwege(linie, s, karte, kopf); laengste = Math.Max(laengste, uhr.Elapsed.TotalSeconds); zahl++; if (u.Count > 0) mitUmweg++;
                    Ist.Wahr(u.Count <= 2, "höchstens zwei");
                    double Schlimm(int f) => s.Art == Markierungsart.Schwer ? l.Plan.Bild.Drueber(f) : l.Plan.Bild.Gefahr[f];
                    foreach (var x in u)
                    {
                        Ist.Wahr(x.Felder.All(f => !karte.Grau(f)), "nur über Felder, die er kennt"); Ist.Wahr(x.Felder.All(f => linie.Platz(f) >= 0 || Schlimm(f) <= Schlimm(s.Feld) - .5 + 1e-9), "leichter oder sicherer");
                        Ist.Wahr(x.Von <= s.Von && x.Bis >= s.Bis && Enumerable.Range(s.Von, s.Bis - s.Von + 1).All(i => x.Linie.Platz(linie.Felder[i]) < 0), "die Stelle ist umgangen");
                        Ist.Gleich(linie.Start, x.Linie.Start, "gleicher Anfang"); Ist.Gleich(linie.Ziel, x.Linie.Ziel, "gleiches Ziel"); Ist.Gleich(x.Linie.Anzahl, x.Linie.Felder.Distinct().Count(), "kein Feld zweimal");
                        Ist.Wahr(x.Saetze.Count >= 1, "er sagt etwas dazu");
                    }
                    if (u.Count == 2) { var neu = u[1].Felder.Where(f => linie.Platz(f) < 0).ToArray(); Ist.Wahr(neu.Count(u[0].Felder.Contains) <= .7 * neu.Length, "zwei verschiedene"); }
                }
            }
        Ist.Wahr(mitUmweg >= zahl / 4, $"wo er sich auskennt, findet er oft einen ({mitUmweg} von {zahl})");
        Ist.Wahr(laengste <= .2, $"ein Umweg dauert höchstens 0,2 Sekunden ({laengste:0.000})");
        var steil = Linie.Aus(Route(g, "Heckmair")); Ist.Gleich(0, l.Plan.Umwege(steil, new Markierung(steil.Anzahl - 1, steil.Anzahl - 1, steil.Ziel, Markierungsart.Schwer, 9), new EigeneKarte(g.Berg, "x", l.Welt.Szene), new Plankopf(new Blick())).Count, "um den Gipfel herum führt keiner");
    }

    [Pruefung]
    public static void Jeder_findet_nach_Koennen_Wissen_und_Charakter_andere_Linien()
    {
        var l = Am(Ort.Eiger);
        Linie Erste(Plankopf k, EigeneKarte karte) => l.Plan.Vorschlaege(karte, k, new[] { l.Start }, new[] { l.Gipfel })[0].Linie;
        double Anders(Linie a, Linie b) => Neuheit.Neu(a.Felder.ToHashSet(), b.Felder.ToHashSet());
        var nur = new EigeneKarte(l.G.Berg, "wissen", l.Welt.Szene); var normal = new Plankopf(new Blick(6, 6));
        var bekannt = l.Plan.Vorschlaege(nur, normal, new[] { l.Start }, new[] { l.Gipfel });
        // seit Schritt 4c stehen mehr Routen in der Karte: der zweite Vorschlag darf auch Felder mehrerer bekannter Routen verbinden, neu ist er nicht
        Ist.Wahr(bekannt[0].Route is not null && bekannt.Take(2).All(v => !v.Neu), "wer nur weiß, was alle wissen, schlägt bekannte Routen vor");
        var geschaut = Geschaut(l, "wissen", normal);
        Ist.Wahr(l.Plan.Vorschlaege(geschaut, normal, new[] { l.Start }, new[] { l.Gipfel }).Any(v => v.Neu), "wer hinschaut, findet auch neue");
        double a = Anders(Erste(new Plankopf(new Blick(3, 3, 5, 5, Zug.Vorsichtig)), geschaut), Erste(new Plankopf(new Blick(9, 9, 5, 5, Zug.Waghalsig)), geschaut));
        Ist.Wahr(a > .2, /* seit den breiten Lawinen (KARTEN-S 8) gibt es am Eiger weniger gangbare Wege, 0,27 statt über 0,3 (EICHEN-Q) */ $"die vorsichtige Anfängerin und der waghalsige Könner gehen verschieden ({a:0.00})");
    }

    [Pruefung]
    public static void Mit_Haken_geht_mehr_und_die_Meinung_passt()
    {
        var l = Am(Ort.Yosemite); var nose = Route(l.G, "Nose"); var linie = Linie.Aus(nose); var karte = new EigeneKarte(l.G.Berg, "haken", l.Welt.Szene);
        var ohne = new Plankopf(new Blick(5, 4, 5, 8), 6); var mit = ohne with { Haken = true };
        var half = Linie.Aus(Route(l.G, "Regular Northwest")); var m1 = l.Plan.Beurteile(half, karte, ohne); var m2 = l.Plan.Beurteile(half, karte, mit);      // gute Risse
        Ist.Gleich(Zutrauen.ZuSchwer, m1.Zutrauen, "frei ist die Nordwestwand des Half Dome zu schwer"); Ist.Wahr(m2.Zutrauen != Zutrauen.ZuSchwer && m2.MitHaken && m2.Schwerste < m1.Schwerste, "mit Haken zählt der Hakenwert (P325)");
        Ist.Wahr(m1.Saetze.Any(s => s.Schluessel == "linie.zu_schwer") && m2.Saetze.Any(s => s.Schluessel == "linie.mit_haken"), "das sagt er auch");
        int netz = nose.Felder.Where(f => l.G.Wand[f] > 0).GroupBy(f => l.G.Wand[f] - 1).OrderByDescending(x => x.Count()).First().Key;
        ohne = ohne with { Blick = new Blick(3, 4, 5, 8) }; mit = ohne with { Haken = true };
        Ist.Wahr(l.Plan.DurchDieWand(karte, ohne, netz, l.Start, l.Gipfel).All(v => !v.Meinung.TrautSich), "ohne Haken weiß er 1966 keinen Weg durch die Wand, höchstens durch Unbekanntes");
        var durch = l.Plan.DurchDieWand(karte, mit, netz, l.Start, l.Gipfel);
        Ist.Wahr(durch.Count >= 2 && durch.Any(v => v.Meinung.Zutrauen != Zutrauen.ZuSchwer && v.Meinung.Unbekannt < .2), "mit Haken schon");      // seit Schritt 4d ist ihm vom leichtesten Weg etwas mehr als 15 % unbekannt, TrautSich gilt deshalb erst nach dem Erkunden
        foreach (var v in durch) { Ist.Gleich(l.Start, v.Linie.Start, "vom Ausgangspunkt"); Ist.Gleich(l.Gipfel, v.Linie.Ziel, "bis zum Gipfel"); Ist.Wahr(v.Linie.Felder.Count(f => l.G.Wand[f] == netz + 1) >= 10, "durch die Wand"); }
        double std = l.Plan.Beurteile(linie, karte, mit).Stunden; Ist.Wahr(std is > 30 and < 90, $"The Nose dauert mit Haken mehrere Tage ({std:0} Stunden)");
        var leer = new EigeneKarte(l.G.Berg, "leer"); var m3 = l.Plan.Beurteile(linie, leer, mit);
        Ist.Wahr(m3.Unbekannt == 1 && !m3.TrautSich && m3.Saetze[0].Schluessel == "linie.zu_unbekannt", "wer nichts weiß, will erst mehr sehen");
    }

    [Pruefung]
    public static void Erkunden_bringt_das_Unbekannte_ans_Licht()
    {
        var l = Am(Ort.Eiger); var kopf = new Plankopf(new Blick(6, 6, 6, 6), 6); var karte = new EigeneKarte(l.G.Berg, "erkunden", l.Welt.Szene);
        var linie = Linie.Aus(Route(l.G, "Polnische")); int vorher = linie.Unbekannte(karte);
        var uhr = Stopwatch.StartNew(); var p = l.Plan.WoErkunden(linie, karte, kopf, l.Start); double s = uhr.Elapsed.TotalSeconds;
        Ist.Wahr(p.Count >= 1 && p[0].Sieht > 0 && p[0].Unbekannt == linie.Felder.Where(karte.Grau).Distinct().Count(), "es gibt einen Aussichtsplatz");
        Ist.Wahr(p.All(x => x.Tage <= 3), "höchstens drei Tage (P171)"); Ist.Wahr(s <= 1, $"schnell genug ({s:0.00} s)");
        int nachher = l.Plan.Erkunde(linie, karte, kopf, p[0].Feld, 1, true);
        Ist.Wahr(nachher <= vorher - p[0].Sieht, "danach kennt er, was man von dort sieht");
        Ist.Gleich(vorher, l.Plan.Erkunde(linie, new EigeneKarte(l.G.Berg, "nebel", l.Welt.Szene), kopf, p[0].Feld, 1, false), "bei Nebel bringt es nichts");
        karte.Lerne(linie.Felder, 1); Ist.Gleich(0, l.Plan.WoErkunden(linie, karte, kopf, l.Start).Count, "ist nichts unbekannt, muss keiner los");
    }

    [Pruefung]
    public static void Direttissima_ist_nur_was_gerade_hinaufgeht()
    {
        var l = Am(Ort.Eiger); var r = l.Plan.Regeln;
        Geradheit M(string n) => Direttissima.Miss(l.G, Route(l.G, n).Felder, l.Gipfel, r);
        Ist.Wahr(!M("Heckmair").Gerade, "die Route von 1938 weicht weit aus"); Ist.Wahr(!M("Westflanke").Gerade, "die Westflanke auch");
        Ist.Wahr(M("Heckmair").AbweichungM > M("Harlin").AbweichungM, "die Direttissima von 1966 ist gerader"); Ist.Wahr(M("Japaner").Gerade, "die Japaner von 1969 gingen gerade hinauf");
        Ist.Wahr(!Direttissima.SchonGemacht(l.Welt, M("Heckmair").Wand, l.Gipfel, r), "Anfang 1966 gab es in der Nordwand noch keine"); Ist.Wahr(Direttissima.SchonGemacht(BewegungHilfe.Welt(Ort.Eiger, 1970, 1), M("Heckmair").Wand, l.Gipfel, r), "1970 schon");
    }

    /// <summary>KARTEN-S 5: Ein Grat ist keine Wand (Merkliste 52), und eine Route, deren Verlauf niemand kennt, sperrt keine.</summary>
    [Pruefung]
    public static void Grate_und_Routen_mit_unbekanntem_Verlauf_sind_keine_Direttissima()
    {
        static (Spielkern K, WeltAmBerg W, Func<string, string, Geradheit> M, Linienregeln R)? Auf(string karte)
        {
            if (Ort.Karte(karte) is null) return null;
            var k = new Spielkern(Ort.Wurzel(), 1); k.Starte(karte); var w = k.BaueWelt(2020, 1); var g = w.Gelaende; var r = k.Linienplaner.Regeln;
            return (k, w, (id, gipfel) => Direttissima.Miss(g, g.Routen.First(x => x.Id == id).Felder, g.Orte.First(o => o.Art == "gipfel" && o.Name == gipfel).Feld, r), r);
        }
        int da = 0;
        void Gilt(string karte, string gipfel, string id, bool soll) { if (Auf(karte) is not { } a) return; da++; using var _ = a.K as IDisposable; Ist.Gleich(soll, a.M(id, gipfel).Gerade, id); }
        Gilt(Ort.Eiger, "Eiger", "ROUTE_EIGER_NORTH_FACE_JAPANESE_DIRETTISSIMA", true);
        Gilt(Ort.Eiger, "Eiger", "ROUTE_EIGER_MITTELLEGI_RIDGE_EIGER_TRAVERSE", false);
        Gilt("massiv_24_grossglockner_zillertal", "Großglockner", "ROUTE_GROSSGLOCKNER_ST_DLGRAT", false);
        Gilt("massiv_199_fenriskjeften", "Ulvetanna", "MM_NEU_ULVETANNA_SUEDGRAT", false);
        Gilt("massiv_08_tre_cime", "Tre Cime di Lavaredo", "ROUTE_TRE_CIME_DI_LAVAREDO_CIMA_OVEST_HASSE_BRANDLER", true);
        Ist.Wahr(da >= 2, "am Eiger geht es immer");

        var y = Auf(Ort.Yosemite)!.Value; var yg = y.W.Gelaende; int sentinel = yg.Orte.First(o => o.Art == "gipfel" && o.Name == "Sentinel Rock").Feld;
        var west = yg.Routen.First(x => x.Id == "ROUTE_SENTINEL_ROCK_WEST_FACE"); var westwand = y.M(west.Id, "Sentinel Rock"); var steck = y.M("ROUTE_SENTINEL_ROCK_STECKSALATH", "Sentinel Rock");
        Ist.Wahr(west.VerlaufUnbekannt && westwand.Gerade && y.W.Jahr.Kennt(west.Nr), "die Westwand ist gerade eingezeichnet und bekannt, ihren Verlauf kennt niemand");
        Ist.Wahr(!Direttissima.SchonGemacht(y.W, westwand.Wand, sentinel, y.R), "sie sperrt ihre Wand nicht");
        Ist.Wahr(steck.Gerade && Direttissima.SchonGemacht(y.W, steck.Wand, sentinel, y.R), "die Nordwand ist mit Steck-Salathé vergeben");
    }

    /// <summary>KARTEN-S 5: Klar jüngere Hütten stehen erst ab ihrem Baujahr (Merkliste 51), alte ohne Baujahr immer.</summary>
    [Pruefung]
    public static void Juengere_Huetten_stehen_erst_ab_ihrem_Baujahr()
    {
        const string karte = "massiv_78_kanadische_rockies_mount_assiniboine"; if (Ort.Karte(karte) is null) throw new PruefungFaelltAus("die Karte ist hier nicht da");
        var k = new Spielkern(Ort.Wurzel(), 1); k.Starte(karte); var hind = k.BaueWelt(1970, 1).Gelaende.Orte.First(o => o.Name == "R.C. Hind Hut");
        Ist.Wahr(!hind.StehtIm(1963) && !k.BaueWelt(1970, 1).Jahr.Steht(hind.Nr) && k.BaueWelt(1971, 1).Jahr.Steht(hind.Nr), "die Hütte von 1971");
    }

    /// <summary>FIX-8: Vorschläge suchen nicht mehr jedes Mal den halben Berg ab. Es müssen Feld für Feld dieselben Wege herauskommen wie mit der einfachen Suche, durch Wände und zu Gipfeln, bei viel und wenig Grau, auch wenn schon Linien weg sind.</summary>
    [Pruefung]
    public static void Die_schnelle_Suche_findet_genau_dieselben_Wege()
    {
        foreach (string gegend in new[] { Ort.Yosemite, Ort.Eiger, Ort.Everest, Ort.WadiRum }.Where(x => Ort.Karte(x) is not null))
        {
            var w = BewegungHilfe.Welt(gegend, 1985, 1); var (suchen, schlicht, schnell) = Vergleiche(new Bergbild(w, BewegungHilfe.Regeln), w, 6, 4);
            Console.WriteLine($"       {gegend}: {suchen} Suchen gleich, {schlicht:0.0} s mit der einfachen, {schnell:0.0} s mit der schnellen"); Ist.Wahr(suchen > 100, "genug verglichen");
        }
    }

    /// <summary>Sucht zu einigen Bergen und durch einige Wände viele Linien auf beide Arten.</summary>
    internal static (int Suchen, double Schlicht, double Schnell) Vergleiche(Bergbild bild, WeltAmBerg w, int berge, int waende)
    {
        var g = w.Gelaende; int zahl = 0; var a = new Stopwatch(); var b = new Stopwatch(); bild.Bereite();
        var paare = g.Routen.Where(r => r.Felder.Length > 1 && !r.Versuch).GroupBy(r => r.Ziel).OrderByDescending(x => x.Count()).ThenBy(x => x.Key, StringComparer.Ordinal).Take(berge)
            .Select(x => (x.Select(r => r.Felder[0]).Distinct().ToArray(), x.Select(r => r.Felder[^1]).Distinct().ToArray(), (Func<int, bool>?)null)).ToList();
        foreach (var n in g.Wandnetze.OrderByDescending(n => n.FeldJePunkt.Length).Take(waende)) if (Linienplaner.Rand(g, n.Nr, .1) is { Unten.Length: > 0, Oben.Length: > 0 } r) paare.Add((r.Unten, r.Oben, f => g.Wand[f] == n.Nr + 1));
        for (int i = 0; i < paare.Count; i++)
        {
            var (starts, ziele, darf) = paare[i]; var kopf = new Plankopf(new Blick(4 + i % 5, 5 + i % 4, 5, 5, i % 3 == 1 ? Zug.Vorsichtig : Zug.Keiner), 6, i % 2 == 0); var karte = new EigeneKarte(g.Berg, "reihe" + i, w.Szene);
            if (i % 4 != 3) w.Lernen.Fernglas(karte, kopf.Blick, starts[0], 1, true); if (i % 4 == 2) foreach (int z in ziele.Take(5)) w.Lernen.Fernglas(karte, kopf.Blick, z, 1, true);
            bild.Lies(karte, kopf); bild.OhneAufschlag(); var reihe = new Suchreihe(bild, starts, ziele, darf);
            for (int versuch = 0; versuch < 6; versuch++)
            {
                int[]? beste = null;
                foreach (int extra in new[] { 0, 1, 3, 10, 40 }.Take(versuch % 3 == 2 ? 5 : 2 + i % 3))
                {
                    a.Start(); var soll = bild.Suche(starts, ziele, new Bergbild.Suchart { Pendeln = true, GrauExtra = extra, Darf = darf }); a.Stop(); b.Start(); var ist = reihe.Suche(extra); b.Stop(); Ist.Gleich(soll is null, ist is null, "ein Weg oder keiner"); if (soll is null) break;
                    if (!soll.SequenceEqual(ist!)) Ist.Wahr(false, $"{g.Ordner}, Nummer {i}, Versuch {versuch}, Grau {extra}: {soll.Length} und {ist!.Length} Felder"); beste = soll; zahl++;
                }
                if (beste is null) break; reihe.Verteuere(beste, w.Regeln.AndereLinieAufschlag);
            }
        }
        bild.OhneAufschlag(); return (zahl, a.Elapsed.TotalSeconds, b.Elapsed.TotalSeconds);
    }

    [Pruefung]
    public static void Suchen_ist_schnell_und_liest_keine_Datei()
    {
        using var kern = new Spielkern(Ort.Wurzel(), 3); kern.Starte(Ort.Eiger); var w = kern.BaueWelt(1966, 1); var plan = kern.Linienplaner;
        var l = Am(Ort.Eiger); var kopf = new Plankopf(new Blick(7, 7, 6, 6), 7, true); var karte = w.Karte(1); w.Lernen.Fernglas(karte, kopf.Blick, l.Start, 1, true); plan.Bild.Lies(karte, kopf);
        long vorher = Dateizugriff.Gelesen + Dateizugriff.Geschrieben; double laengste = 0;
        for (int i = 0; i < 5; i++)
        {
            var uhr = Stopwatch.StartNew(); var v = plan.Vorschlaege(karte, kopf, new[] { l.Start }, new[] { l.Gipfel }); laengste = Math.Max(laengste, uhr.Elapsed.TotalSeconds);
            Ist.Wahr(v.Count is 2 or 3, "zwei oder drei Vorschläge");
            foreach (var x in v) plan.Markiere(x.Linie, karte, kopf);
        }
        Ist.Wahr(laengste <= 1, $"höchstens eine Sekunde ({laengste:0.00})"); Ist.Gleich(vorher, Dateizugriff.Gelesen + Dateizugriff.Geschrieben, "keine Datei gelesen oder geschrieben");
        var gewaehlt = kern.Linienbuch.Merke(plan.Vorschlaege(karte, kopf, new[] { l.Start }, new[] { l.Gipfel })[0].Linie);
        var stand = kern.Speicherstand(); using var neu = new Spielkern(Ort.Wurzel(), 1); neu.Starte(); neu.Uebernehme(stand);
        Ist.Folge(gewaehlt.Felder, neu.Linienbuch.Finde(gewaehlt.Id)!.Felder, "die gewählte Linie steht im Spielstand, die anderen nicht"); Ist.Gleich(1, neu.Linienbuch.Alle.Count, "nur eine");
    }
}
