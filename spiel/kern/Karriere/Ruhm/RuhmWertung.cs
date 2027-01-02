using MountainMaster.Kern.Wert;

namespace MountainMaster.Kern.Karriere.Ruhm;

// Was eine Tour in dieser Welt wert ist (P127, P189 bis P191, P316 bis P318, P332). Berg, Stufe, Länge und Zuschläge kommen aus kern/Wert. Was es schon gab, sagt nicht die echte Geschichte, sondern die Chronik dieser Welt
public sealed partial class Ruhmthema
{
    private Wertregeln W => R.Wert;

    // ---- Was es schon gab ------------------------------------------------------------------------------------------------------------------------

    private readonly Dictionary<string, Bisherstand> _berg = new(StringComparer.Ordinal), _route = new(StringComparer.Ordinal);
    /// <summary>Preise, die es in dieser Welt nicht mehr gibt, und je Stil die höchste Stufe der Welt (P127).</summary>
    private readonly SortedSet<string> _preisWeg = new(StringComparer.Ordinal); private readonly SortedDictionary<string, int> _grenze = new(StringComparer.Ordinal);
    private readonly HashSet<string> _frauOben = new(StringComparer.Ordinal), _everestLaender = new(StringComparer.Ordinal); private int _freieWeltweit;

    private const string Everest = "OBJ_HIMALAYA_KHUMBU_MAHALANGUR_HIMAL_MOUNT_EVEREST";
    private static readonly string[] Weltstile = { "allein_winter", "allein", "frei" };

    /// <summary>Der Stand vom 1. Januar 1963, wenn hier seitdem noch niemand war.</summary>
    private Bisherstand AmBerg(string ziel)
    {
        if (_berg.TryGetValue(ziel, out var b)) return b;
        var a = W.AngabeZu(ziel); if (a is null) return _berg[ziel] = new Bisherstand { Begangen = 2, Frei = 2, Winter = 2, OhneFlasche = 2, Rang = 5, MitRang = 2 };
        if (R.Unbestiegen(ziel)) return _berg[ziel] = new Bisherstand { Hoch = new Hochpunkt { Meter = R.VersuchBis1962(ziel) } };
        // In erschlossenen Gebirgen war auf jedem Gipfel schon alles da, auch jemand allein und im Winter (P215)
        if (a.Erschlossen) return _berg[ziel] = new Bisherstand { Begangen = 2, Frei = 2, Winter = 2, OhneFlasche = 2, Rang = 5, MitRang = 2 };
        var erfolge = R.ErfolgeAm[ziel].ToArray(); int menschen = a.Hauptgipfel8000 ? W.MenschenOben(a.Name, Startregeln.ErstesJahr - 1) : 0;
        int n = a.Hauptgipfel8000 ? menschen > 4 ? 2 : 1 : R.Erstbestiegen(ziel) is null || erfolge.Any(e => e.Rekord is "Erste Wiederholung" or "Wiederholung") ? 2 : 1;
        // Allein und im Alpinstil war 1963 noch niemand auf einem Achttausender (erfolge_bis_1962.json). Auf den anderen gilt der zweite als leicht unterwegs, wie im Rekordbuch
        return _berg[ziel] = new Bisherstand
        {
            Begangen = n, Frei = n, Menschen = menschen, Winter = erfolge.Any(e => e.Rekord == "Erste im Winter") ? 1 : 0, OhneFlasche = a.Hauptgipfel8000 && W.PreisGibtEs("achttausender_ohne_flasche", a.Name) || a.Name is "Mount Everest" or "K2" ? 0 : 2,
            Rang = erfolge.Any(e => e.Rekord == "Erste allein") ? 5 : a.Hauptgipfel8000 || n == 1 ? W.RangNeu : W.RangWiederholt, MitRang = n, HochOhne = new Hochpunkt { Meter = a.Name == "Mount Everest" ? 8573 : null },
        };
    }

    private Bisherstand AufRoute(string ziel, string route)
    {
        string wo = ziel + "|" + route; if (_route.TryGetValue(wo, out var b)) return b;
        var alt = R.Altrouten(ziel).FirstOrDefault(r => r.Id == route); var fern = alt is null && route.Length > 0 ? K.Fern.Routen(ziel).FirstOrDefault(r => r.Id == route) : null;
        if (route.Length > 0 && alt is null && fern is not { Bekannt: true, Jahr: < Startregeln.ErstesJahr }) return _route[wo] = new Bisherstand();
        var erfolge = route.Length == 0 ? Array.Empty<Alteintrag>() : R.ErfolgeAm[ziel].Where(e => e.Route == route).ToArray(); bool erschlossen = W.AngabeZu(ziel) is not { Erschlossen: false };
        // Schwere Wände sind bis 1962 weder allein noch im Winter gemacht, wenn die Liste nichts anderes sagt (ANNAHME, wie beim_start_offen in erfolge_bis_1962.json)
        bool alles = erschlossen && alt is not { Schwer: true }; int n = alles || erschlossen || erfolge.Any(e => e.Rekord is "Erste Wiederholung" or "Wiederholung") ? 2 : 1; bool allein = alles || erfolge.Any(e => e.Rekord == "Erste allein");
        return _route[wo] = new Bisherstand { Begangen = n, Frei = alt is { Schwer: true } ? 0 : n, ErstMitHaken = alt is { Schwer: true }, Winter = alles ? 2 : erfolge.Any(e => e.Rekord == "Erste im Winter") ? 1 : 0, OhneFlasche = 2, Rang = allein ? 5 : n > 1 ? W.RangWiederholt : W.RangNeu, MitRang = alles ? 2 : allein ? 1 : n };
    }

    /// <summary>Kennt man diese Route in dieser Welt schon?</summary>
    private bool RouteBekannt(string ziel, string route) => AufRoute(ziel, route).Begangen > 0;

    // ---- Rekorde ---------------------------------------------------------------------------------------------------------------------------------

    private static Rekordstufe Stufe(int wieOft) => wieOft == 0 ? Rekordstufe.Erster : wieOft == 1 ? Rekordstufe.Wiederholung : Rekordstufe.Danach;

    /// <summary>Alles, was bei den Zuschlägen zählt, für einen Menschen auf einem Gipfel oder am Ende einer Wand. Dieselben Regeln wie im Rekordbuch am Berg, nur mit der Chronik dieser Welt.</summary>
    /// <param name="wer">0, wenn es um keinen bestimmten geht.</param>
    private List<Rekord> Rekorde(Bergangabe berg, string ziel, string route, bool gipfel, bool neu, bool frei, int stelle, bool winter, bool flaschen, int rang, double stunden, int wer)
    {
        var aus = new List<Rekord>(); var b = AmBerg(ziel); var an = AufRoute(ziel, route);
        void Dazu(Rekordart a, Rekordstufe s, double mal) { if (mal != 1) aus.Add(new(a, s, mal)); }
        void Hoeher((Rekordart A, Rekordstufe S, double Mal) x, (Rekordart A, Rekordstufe S, double Mal) y) { var h = y.Mal > x.Mal || y.Mal == x.Mal && y.S < x.S ? y : x; Dazu(h.A, h.S, h.Mal); }
        var r = neu ? Rekordstufe.Erster : Stufe(Math.Max(1, an.Begangen)); var g = gipfel ? Stufe(b.Begangen) : Rekordstufe.Danach;
        var hoechster = new (Rekordart A, Rekordstufe S, double Mal)[] { (Rekordart.Berg, g, gipfel ? W.Berg[(int)g] : 1.0), (Rekordart.Route, r, W.Route[(int)r]), (Rekordart.WenigeOben, Rekordstufe.Wiederholung, gipfel && berg.Hauptgipfel8000 ? W.WenigeOben(b.Menschen) : 1.0) }.MaxBy(x => x.Mal);
        // Erste Frau (P191): mit dem Zuschlag für wenige Leute zählt nur der höhere
        double frau = 1;
        if (wer > 0 && K.Bestand[wer].Kletterer.Frau && b.Begangen > 0) frau = gipfel && berg.Ruhm >= 100 && !berg.Erschlossen && !_frauOben.Contains(ziel) ? W.FrauGipfel : W.FrauWaende.TryGetValue(ziel, out var w) && w.Route == route && !_frauOben.Contains(ziel + "|" + route) ? W.FrauWand : 1;
        if (!(frau > 1 && hoechster.A == Rekordart.WenigeOben && frau >= hoechster.Mal)) { Dazu(hoechster.A, hoechster.S, hoechster.Mal); if (hoechster.A == Rekordart.WenigeOben) frau = 1; }
        Dazu(Rekordart.ErsteFrau, Rekordstufe.Erster, frau);
        if (gipfel && berg.Hoehe >= 8000 && !flaschen) Dazu(Rekordart.OhneSauerstoff, Stufe(b.OhneFlasche), W.OhneSauerstoff[(int)Stufe(b.OhneFlasche)]);
        if (winter)
        {
            var amBerg = (Rekordart.Winter, Stufe(b.Winter), W.WinterMal[(int)Stufe(b.Winter)]); var auf = (Rekordart.WinterRoute, neu ? Rekordstufe.Erster : Stufe(an.Winter), W.WinterRoute[neu ? 0 : (int)Stufe(an.Winter)]);
            if (gipfel) Hoeher(amBerg, auf); else Dazu(auf.Item1, auf.Item2, auf.Item3);
        }
        if (frei && !neu && stelle >= 7 && an.ErstMitHaken && an.Frei <= 1)
        {
            var s = Stufe(an.Frei); var amBerg = gipfel && b.Begangen > 0 && b.Frei <= 1 ? Stufe(b.Frei) : Rekordstufe.Danach;
            Hoeher((Rekordart.FreiRoute, s, W.Frei(s, false, _freieWeltweit)), (Rekordart.FreiBerg, amBerg, amBerg == Rekordstufe.Danach ? 1 : W.Frei(amBerg, true, _freieWeltweit)));
        }
        if (rang >= W.RangRekordAb && b.Begangen > 0)
        {
            Rekordstufe Art(Bisherstand x) => rang > x.Rang ? Rekordstufe.Erster : rang == x.Rang && x.MitRang == 1 ? Rekordstufe.Wiederholung : Rekordstufe.Danach;
            var sb = gipfel ? Art(b) : Rekordstufe.Danach; var sr = neu ? Rekordstufe.Danach : Art(an); Hoeher((Rekordart.RangBerg, sb, W.RangBerg[(int)sb]), (Rekordart.RangRoute, sr, W.RangRoute[(int)sr]));
        }
        if (stunden > 0 && an.BesteZeit is double alt && stunden <= alt * W.ZeitHoechstens) Dazu(Rekordart.Zeit, Rekordstufe.Erster, W.Zeit);
        return aus;
    }

    /// <summary>Die großen Preise, die in dieser Welt noch keiner hat (P127, P212, P317).</summary>
    private IReadOnlyList<Preis> Preise(Leistung l, bool winter, bool flaschen)
    {
        var aus = new List<Preis>();
        bool Nimm(string name, double preis) { if (_preisWeg.Contains(name) || aus.Any(p => p.Name == name)) return false; aus.Add(new(name, preis)); return true; }
        foreach (var g in l.Gipfel)
        {
            var a = g.Berg; var b = AmBerg(a.Id);
            if (a.Hauptgipfel8000 && !g.InDerWand && g.Ort != OhneGipfel)
            {
                if (b.Begangen == 0) Nimm("erstbesteigung_achttausender|" + a.Name, W.Preis("erstbesteigung_achttausender").Preis);
                if (!flaschen)
                {
                    if (a.Name is "Mount Everest" or "K2") { if (!Nimm("erster_achttausender_ohne_flasche_everest_k2", W.Preis("erster_achttausender_ohne_flasche_everest_k2").Preis)) { string n = a.Name == "K2" ? "k2_ohne_flasche" : "everest_ohne_flasche"; Nimm(n, W.Preis(n).Preis); } }
                    else if (W.PreisGibtEs("achttausender_ohne_flasche", a.Name)) Nimm("achttausender_ohne_flasche|" + a.Name, W.Preis("achttausender_ohne_flasche", a.Name).Preis);
                }
                if (l.Rang >= 5) { if (a.Name == "Mount Everest") Nimm("everest_allein", W.Preis("everest_allein").Preis); Nimm("achttausender_allein", W.Preis("achttausender_allein").Preis); }
                if (l.Rang == 4) Nimm("achttausender_alpinstil", W.Preis("achttausender_alpinstil").Preis);
                if (winter && b.Winter == 0) { bool letzter = R.Achttausender.All(z => z == a.Id || AmBerg(z).Winter > 0); Nimm("achttausender_winter|" + a.Name, letzter ? W.Preis("letzter_achttausender_winter").Preis : W.Preis("achttausender_winter", a.Name).Preis); }
                if (l.UeberschreitungStufe is not null) Nimm("ueberschreitung_achttausender", W.Preis("ueberschreitung_achttausender").Preis);
            }
            bool wand = l.Preise.FirstOrDefault(p => p.Name.StartsWith("wand_ohne_seil", StringComparison.Ordinal)) is not null && a.Ruhm >= 25;
            // Dass eine Wand groß und schwer genug ist, hat der Kern am Berg gemessen, oder es steht fest: ab Stelle 8 auf mindestens 300 Metern ohne Seil
            wand |= l.Rang == 6 && !g.InDerWand && g.Rechnung.Stelle >= W.WandOhneSeilAbWert && (g.WandM >= 0 ? g.WandM : g.Hoehenmeter) >= W.WandOhneSeilAbM && a.Ruhm >= 25;
            if (wand && !_preisWeg.Contains("wand_ohne_seil|" + a.Name)) wand = Nimm("wand_ohne_seil|" + a.Name, a.Ruhm < 100 ? W.Preis("wand_ohne_seil").Preis : W.Preis(_preisWeg.Contains("wand_ohne_seil_erste") ? "wand_ohne_seil_weltberuehmt" : "wand_ohne_seil_erste").Preis);
            else wand = false;
            if (!wand && !g.InDerWand && a.Ruhm >= W.WeltgrenzeBergwert && a.Hoehe < W.WeltgrenzeUnterM && !aus.Any(p => p.Name.StartsWith("weltgrenze", StringComparison.Ordinal)))
                foreach (string stil in Weltstile)
                    if (Stilstufe(l, g, stil, winter) is var s && s >= W.WeltgrenzeAb && s > _grenze.GetValueOrDefault(stil, W.Weltgrenze(stil, Startregeln.ErstesJahr)) && Nimm($"weltgrenze|{stil}|{s}", W.Preis("weltgrenze").Preis)) break;
        }
        return aus;
    }
    /// <summary>Welche Stufe diese Tour in einem Stil der Weltgrenze hat, 0 wenn sie nicht in diesem Stil war.</summary>
    private static int Stilstufe(Leistung l, Gipfelleistung g, string stil, bool winter) => stil switch { "allein_winter" => l.Rang >= 5 && winter ? g.Stufe : 0, "allein" => l.Rang >= 5 ? g.Stufe : 0, _ => g.Frei ? g.Rechnung.Stelle : 0 };
    /// <summary>Kein Gipfel der Karte, die Route endet vorher. -1 steht am Berg dafür auch.</summary>
    private const int OhneGipfel = -1;

    // ---- Eine ferne Tour (P345) --------------------------------------------------------------------------------------------------------------------

    /// <summary>Was von einer Tour bekannt ist, bevor sie gewertet wird.</summary>
    private sealed record Tourangaben(string Ziel, string Route, bool Gipfel, bool Neu, DateOnly Tag, bool Winter, bool Flaschen, int Rang, bool Frei, double Stunden, Tourstil? Stil = null, int Fels = 0, int Eis = 0, double Hoehenmeter = 0);

    /// <summary>
    /// Rechnet eine Tour, die der Kern am Berg nicht genau gewertet hat, mit den Angaben der Route. ANNAHME: die Gefahr nach Höhe und alten Toten, mit Haken zählt eine Stelle höchstens als 6 (daten/ruhm.json, fern).
    /// </summary>
    private Leistung? Schaetze(Tourangaben t, int wer)
    {
        if (W.AngabeZu(t.Ziel) is not { } berg) return null; var d = R.D.GetProperty("fern"); var fern = t.Route.Length > 0 ? K.Fern.Routen(t.Ziel).FirstOrDefault(r => r.Id == t.Route) : null; bool abenteuer = R.Abenteuerstufe(t.Ziel) is not null;
        // Ein Abenteuer ohne Klettern: fester Wert mal Rekorde, genau wie im einzelnen Spiel. Gezählt wird, was in dieser Welt schon geschafft ist (P339, P344)
        if (abenteuer && K.Kern.Abenteuerregeln.Gibt(t.Ziel)) return Kern.Abenteuer.Abenteuerwert.Rechne(K.Kern.Abenteuerweg(t.Ziel), K.Kern.Abenteuerregeln.Angabe(t.Ziel), K.Kern.Abenteuerbuch.Von(t.Ziel), W, t.Rang >= 5, t.Winter, t.Stunden > 0 ? t.Stunden / 24 : double.MaxValue);
        int fels = fern?.Fels ?? t.Fels, eis = fern?.Eis ?? t.Eis, mitHaken = Math.Min(fels, d.GetProperty("mit_haken_wert").GetInt32()), stelle = Math.Max(t.Frei ? fels : mitHaken, eis); if (fels + eis == 0) stelle = Math.Max(stelle, berg.Hoehe >= 7000 ? 4 : 3);
        int gefahr = berg.Hauptgipfel8000 ? d.GetProperty("gefahr_8000").GetInt32() : berg.Hoehe >= 7000 ? d.GetProperty("gefahr_7000").GetInt32() : 0;
        if (stelle >= d.GetProperty("schwer_ab").GetInt32() && R.ToteBis1962(t.Ziel) >= 10) gefahr = Math.Max(gefahr, d.GetProperty("gefahr_toter_berg").GetInt32()); if (fern?.Gefahr is > 0 and var g) gefahr = Math.Max(gefahr, W.GeschaetzteGefahrStufen(g));
        var b = AmBerg(t.Ziel); bool erster = t.Neu || t.Gipfel && b.Begangen == 0;
        var rechnung = new Stufenrechnung(stelle, W.HoeheStufen(berg.Hoehe, t.Flaschen), gefahr, 0, t.Winter ? W.WinterStufen(berg.Hoehe) : 0, erster && Math.Max(b.Begangen == 0 ? b.Versuche : 0, AufRoute(t.Ziel, t.Route).Versuche) >= W.GescheitertAb ? W.Gescheitert : 0, 0);
        if (R.Abenteuerstufe(t.Ziel) is int fest) rechnung = new Stufenrechnung(fest, 0, 0, 0, 0, 0, 0);       // ein Abenteuer hat eine feste Stufe (P344)
        double hoch = fern?.Hoehenmeter ?? t.Hoehenmeter; var rekorde = Rekorde(berg, t.Ziel, t.Route, t.Gipfel, t.Neu && !abenteuer, t.Frei, stelle, t.Winter && !abenteuer, t.Flaschen, abenteuer ? 0 : t.Rang, t.Stunden, wer);
        if (t.Neu && t.Gipfel && !abenteuer && t.Stil is { Gerade: true } && !SchonGerade(t.Ziel, t.Route)) rekorde.Add(new(Rekordart.Direttissima, Rekordstufe.Erster, W.Direttissima));
        var gipfel = new Gipfelleistung(berg, t.Gipfel ? 0 : OhneGipfel, t.Route, t.Neu, t.Frei, rechnung, rekorde) { Hoehenmeter = hoch, InDerWand = !t.Gipfel, Laenge = t.Gipfel && b.Begangen == 0 || hoch <= 0 ? 1 : W.Laenge(hoch) };
        var alle = new List<Gipfelleistung> { gipfel }; double ueber = 1; Rekordstufe? stufe = null;
        if (t.Gipfel && !abenteuer && t.Stil is { } stil)
        {
            // Die anderen Gipfel im selben Zug zählen mit, und alles zusammen bekommt den Zuschlag (P316)
            string vorher = ""; var wieOft = new List<int>();
            foreach (string id in stil.Weitere.Reverse().Prepend(t.Ziel))
            {
                if (vorher.Length > 0) wieOft.Add(Verbunden(vorher, id, stil.Verbindung)); vorher = id; if (id == t.Ziel || W.AngabeZu(id) is not { } x) continue;
                var r = Rekorde(x, id, "", true, false, t.Frei, stil.Verbindung, t.Winter, t.Flaschen, t.Rang, 0, wer); r.RemoveAll(y => y.Art is Rekordart.Route or Rekordart.WinterRoute or Rekordart.RangRoute);
                alle.Add(new Gipfelleistung(x, 0, "", false, t.Frei, new Stufenrechnung(stil.Verbindung, W.HoeheStufen(x.Hoehe, t.Flaschen), 0, 0, t.Winter ? W.WinterStufen(x.Hoehe) : 0, 0, 0), r) { Laenge = 1 });
            }
            if (wieOft.Count > 0) (stufe, ueber) = Ueberschreitung(wieOft); else if (stil.AndereSeite && berg.Hoehe >= W.UeberEinBergAb) (stufe, ueber) = Ueberschreitung(new[] { Verbunden(t.Ziel, "", 0) });
        }
        var l = new Leistung(alle, t.Rang, abenteuer ? 1 : W.RangMal(t.Rang, alle.Max(x => x.Berg.Hoehe)), ueber, stufe, Array.Empty<Preis>(), t.Stunden);
        return abenteuer ? l : l with { Preise = Preise(l, t.Winter, t.Flaschen) };
    }

    // ---- Überschreitungen und gerade Linien (P193, P316) -----------------------------------------------------------------------------------------------

    /// <summary>Wie oft in dieser Welt schon jemand in einem Zug von einem Gipfel zum anderen kam, bei einem einzelnen Berg ab 7.000 m steht der zweite leer. Und die Wände, durch die es schon eine Direttissima gibt.</summary>
    private readonly SortedDictionary<string, int> _verbindung = new(StringComparer.Ordinal); private readonly SortedSet<string> _gerade = new(StringComparer.Ordinal);
    private static string Kante(string a, string b) => b.Length == 0 ? a + "|" : string.CompareOrdinal(a, b) <= 0 ? a + "|" + b : b + "|" + a;
    /// <summary>In erschlossenen Gebirgen gilt eine Verbindung bis Wert 6 als gemacht, wie im Rekordbuch am Berg.</summary>
    private int Verbunden(string a, string b, int schwerste) => _verbindung.TryGetValue(Kante(a, b), out int n) ? n : b.Length > 0 && W.AngabeZu(a) is { Erschlossen: true } && W.AngabeZu(b) is { Erschlossen: true } && schwerste <= W.VerbindungBis ? 2 : 0;
    /// <summary>Neu ist sie, wenn mindestens die Hälfte der Verbindungen noch niemand in einem Zug gemacht hat.</summary>
    private (Rekordstufe, double) Ueberschreitung(IReadOnlyList<int> wieOft) { double ab = W.UeberNeuAb * wieOft.Count; return wieOft.Count(n => n == 0) >= ab ? (Rekordstufe.Erster, W.UeberErster) : wieOft.Count(n => n <= 1) >= ab ? (Rekordstufe.Wiederholung, W.UeberWieder) : (Rekordstufe.Danach, W.UeberDanach); }
    /// <summary>ANNAHME: Eine Wand ist eine Seite des Bergs. So nennen sie die Karte und die fernen Touren gleich.</summary>
    private string Wand(string ziel, string route) => ziel + "|" + K.Fern.SeiteVon(ziel, route);
    private IReadOnlyList<string> Kette(Leistung l) => l.Gipfel.Where(g => g.Ort >= 0 && g.Berg.Id.Length > 0).Select(g => g.Berg.Id).ToArray();
    private void MerkeUeberschreitung(string ziel, string route, Leistung l)
    {
        if (l.Gipfel.Any(g => g.Rekorde.Any(r => r.Art == Rekordart.Direttissima))) _gerade.Add(Wand(ziel, route)); if (l.UeberschreitungStufe is null) return; var k = Kette(l); if (k.Count == 1) { string e = Kante(k[0], ""); _verbindung[e] = Verbunden(k[0], "", 0) + 1; }
        for (int i = 1; i < k.Count; i++) _verbindung[Kante(k[i - 1], k[i])] = Verbunden(k[i - 1], k[i], l.Gipfel[i].Rechnung.Stelle) + 1;
    }

    /// <summary>Was die Tour ohne Rekorde und Preise wert wäre, so zählt sie bei den Sammelzielen.</summary>
    private double OhneRekorde(Leistung l) => l.Gipfel.Max(g => g.Berg.Szene * W.StufeMal(g.Stufe) * g.Laenge) * l.RangMal;

    // ---- Eine Tour, die der Kern am Berg gewertet hat -------------------------------------------------------------------------------------------------

    private static readonly HashSet<Rekordart> AusDerChronik = new() { Rekordart.Berg, Rekordart.Route, Rekordart.WenigeOben, Rekordart.OhneSauerstoff, Rekordart.Winter, Rekordart.WinterRoute, Rekordart.RangBerg, Rekordart.RangRoute, Rekordart.ErsteFrau, Rekordart.FreiRoute, Rekordart.FreiBerg };

    /// <summary>
    /// Der Kern misst Stufe, Länge und Stil genau, kennt aber nur die echte Geschichte. Was hier wirklich zum ersten Mal war, sagt die Chronik dieser Welt (Anfragen 3 und 12). Weiß der Kern es selbst, kommt dasselbe heraus.
    /// </summary>
    private Leistung NachDerChronik(Leistung l, bool winter, bool flaschen, double stunden, int wer)
    {
        var gipfel = l.Gipfel.Select((g, i) =>
        {
            if (g.Berg.Id.Length == 0 || R.Abenteuerstufe(g.Berg.Id) is not null) return g;
            bool neu = i == 0 && (g.NeueRoute ? !RouteBekannt(g.Berg.Id, g.Weg) : !g.Weg.StartsWith("neu|", StringComparison.Ordinal) && !RouteBekannt(g.Berg.Id, g.Weg) && _neu.ContainsKey(g.Weg));
            var rekorde = Rekorde(g.Berg, g.Berg.Id, g.Weg, g.Ort >= 0, neu, g.Frei, g.Rechnung.Stelle, winter && !g.Rekorde.All(x => x.Art != Rekordart.Winter && x.Art != Rekordart.WinterRoute) || g.Rechnung.Winter > 0, flaschen, l.Rang, i == 0 ? stunden : 0, wer);
            // Bei einer Überschreitung ist der Weg zum nächsten Gipfel keine eigene Route
            if (i > 0) rekorde.RemoveAll(x => x.Art is Rekordart.Route or Rekordart.WinterRoute or Rekordart.RangRoute);
            return g with { Rekorde = rekorde.Where(x => x.Art != Rekordart.Zeit || g.Rekorde.All(y => y.Art != Rekordart.Zeit)).Concat(g.Rekorde.Where(x => !AusDerChronik.Contains(x.Art))).ToArray(), Laenge = g.Ort >= 0 && AmBerg(g.Berg.Id).Begangen == 0 ? 1 : g.Laenge };
        }).ToArray();
        if (gipfel.Length > 0 && gipfel[0].Berg.Id.Length > 0 && _gerade.Contains(Wand(gipfel[0].Berg.Id, gipfel[0].Weg))) gipfel[0] = gipfel[0] with { Rekorde = gipfel[0].Rekorde.Where(r => r.Art != Rekordart.Direttissima).ToArray() };
        var neu = l with { Gipfel = gipfel }; if (l.UeberschreitungStufe is not null && Kette(neu) is { Count: > 0 } kette) { var (stufe, ueber) = Ueberschreitung(kette.Count == 1 ? new[] { Verbunden(kette[0], "", 0) } : Enumerable.Range(1, kette.Count - 1).Select(i => Verbunden(kette[i - 1], kette[i], l.Gipfel[i].Rechnung.Stelle)).ToArray()); neu = neu with { UeberschreitungStufe = stufe, Ueberschreitung = ueber }; }
        return neu with { Preise = Preise(neu, winter, flaschen) };
    }

    // ---- Höher als alle davor (P190) --------------------------------------------------------------------------------------------------------------------

    /// <summary>Wie viel ein Gescheiterter bekommt, bevor es im Team geteilt wird. Dieselbe Tabelle wie am Berg.</summary>
    /// <param name="anteil">Wie weit er kam, 0 bis 1 vom Basislager oder Einstieg bis oben.</param>
    internal static double Hoehenanteil(Wertregeln w, double voll, double anteil, double? bisher) => anteil >= 1 || anteil <= bisher ? 0 : anteil >= .9 ? voll * w.LetztesZehntel : anteil >= 2 / 3.0 ? voll * w.LetztesDrittel : bisher is not null ? voll * w.Darunter : 0;

    private double Hoechster(Tourangaben t, double hoechster, int wer)
    {
        if (hoechster <= 0 || W.AngabeZu(t.Ziel) is not { } berg || R.Abenteuerstufe(t.Ziel) is not null) return 0; var b = AmBerg(t.Ziel); var fern = t.Route.Length > 0 ? K.Fern.Routen(t.Ziel).FirstOrDefault(r => r.Id == t.Route) : null;
        double oben = berg.Hoehe, unten = oben - (fern?.Hoehenmeter is > 0 and var hm ? hm : 1500), beste = 0; bool neueRoute = t.Route.Length > 0 && !RouteBekannt(t.Ziel, t.Route);
        void Pruefe(Tourangaben wie, Hochpunkt h)
        {
            if (Schaetze(wie, 0) is not { } l) return; double? bisher = h.Andere(wer) is double x ? (x - unten) / (oben - unten) : null;
            beste = Math.Max(beste, Hoehenanteil(W, l.OhnePreise(W), (hoechster - unten) / (oben - unten), bisher));
        }
        if (b.Begangen == 0) Pruefe(t with { Gipfel = true, Neu = true }, b.Hoch); else if (neueRoute) Pruefe(t with { Gipfel = true, Neu = true }, AufRoute(t.Ziel, t.Route).Hoch);
        if (berg.Hauptgipfel8000 && b.Begangen > 0) { if (t.Winter && b.Winter == 0) Pruefe(t with { Gipfel = true }, b.HochWinter); if (!t.Flaschen && b.OhneFlasche == 0) Pruefe(t with { Gipfel = true }, b.HochOhne); }
        return beste;
    }
}
