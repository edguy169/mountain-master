using System.Text.Json.Nodes;
using MountainMaster.Kern.Wert;

namespace MountainMaster.Kern.Karriere.Ruhm;

// Die Chronik: jede Tour seit 1963 und jeder Rekord (P32, P211, P337)
public sealed partial class Ruhmthema
{
    private readonly List<Toureintrag> _touren = new(); private readonly List<Chronikeintrag> _chronik = new();
    private readonly Dictionary<string, List<int>> _tourenAm = new(StringComparer.Ordinal), _chronikAm = new(StringComparer.Ordinal); private readonly Dictionary<int, List<int>> _tourenVon = new(), _chronikVon = new();
    private static readonly List<int> Keine = new();
    private static void Dazu<T>(Dictionary<T, List<int>> d, T k, int i) where T : notnull { if (!d.TryGetValue(k, out var l)) d[k] = l = new(); l.Add(i); }

    private List<int> TourenIndex(int wer) => _tourenVon.GetValueOrDefault(wer) ?? Keine;
    public IReadOnlyList<Toureintrag> TourenVon(int wer) => TourenIndex(wer).Select(i => _touren[i]).ToArray();
    public IReadOnlyList<Toureintrag> TourenAm(string ziel) => (_tourenAm.GetValueOrDefault(ziel) ?? Keine).Select(i => _touren[i]).ToArray();
    public int Begehungen(string ziel, string route) => (_tourenAm.GetValueOrDefault(ziel) ?? Keine).Count(i => _touren[i].Route == route && _touren[i].Oben.Count > 0);
    public int ToteAm(string ziel) => R.ToteBis1962(ziel) + (_tourenAm.GetValueOrDefault(ziel) ?? Keine).Sum(i => _touren[i].Tote.Count);
    public int ChronikAnzahl => _touren.Count + _chronik.Count;

    /// <summary>Ein Rekord kommt in die Chronik, und alle erfahren es.</summary>
    private void Rekord(Chronikeintrag e) { MerkeEintrag(e); Melde(new RekordGeschafft(e)); }
    private void MerkeEintrag(Chronikeintrag e)
    {
        _ = _id[e.Ziel]; _ = _id[e.Route]; int i = _chronik.Count; _chronik.Add(e); Dazu(_chronikAm, e.Ziel, i); foreach (int w in e.Wer) Dazu(_chronikVon, w, i);
        if (e.Art == Chronikart.ErsterAusDemLand) { FuelleEverest(); foreach (int w in e.Wer) _everestLaender.Add(Land(w)); } else if (e.Art == Chronikart.ErsteFrei) _freieWeltweit++;
    }

    private void MerkeTour(Toureintrag t)
    {
        _ = _id[t.Ziel]; _ = _id[t.Route]; foreach (string z in t.Weitere) _ = _id[z];       // beim Speichern stehen die Nummern schon fest
        int i = _touren.Count; _touren.Add(t); Dazu(_tourenAm, t.Ziel, i); foreach (int w in t.Oben.Concat(t.Dabei)) Dazu(_tourenVon, w, i);
        var b = AmBerg(t.Ziel); var an = t.Route.Length > 0 ? AufRoute(t.Ziel, t.Route) : null; var alle = t.Oben.Concat(t.Dabei).ToArray(); var ab = W.AngabeZu(t.Ziel); bool gipfel = t.Hoechster >= Math.Round(ab?.Hoehe ?? 0);
        if (t.Ausgang == Tourausgang.Oben)
        {
            if (gipfel) MerkeAlter(t); if (gipfel) b.Dazu(t.Frei, t.Winter, t.Flaschen, t.Art, 0, t.Oben.Count); an?.Dazu(t.Frei, t.Winter, t.Flaschen, t.Art, t.Stunden, t.Oben.Count);
            if (t.Oben.Any(w => K.Bestand[w].Kletterer.Frau)) { if (gipfel) _frauOben.Add(t.Ziel); _frauOben.Add(t.Ziel + "|" + t.Route); }
            return;
        }
        b.Versuche++; if (an is not null) an.Versuche++; if (t.Hoechster <= 0) return;
        if (b.Begangen == 0) b.Hoch.Dazu(t.Hoechster, alle); if (an is { Begangen: 0 }) an.Hoch.Dazu(t.Hoechster, alle);
        if (ab is { Hauptgipfel8000: true }) { if (t.Winter && b.Winter == 0) b.HochWinter.Dazu(t.Hoechster, alle); if (!t.Flaschen && b.OhneFlasche == 0) b.HochOhne.Dazu(t.Hoechster, alle); }
    }

    /// <summary>Trägt die Tour und alles ein, was dabei zum ersten Mal war.</summary>
    private void TrageEin(Fahrt f, string route, DateOnly tag, int[] oben, int[] geheim, int[] tote, int rang, bool winter, bool flaschen, bool frei, bool drama, double hoechster, double stunden, Leistung? l, bool gipfel, RouteEroeffnet? eroeffnet,
        IReadOnlyList<(int Wer, Leistung? Beste, double Ansehen, double Basis, bool Hoch, double Ohne)> wer, Tourstil? tourstil, (int[] Gerettet, int[] Retter)? hilfe, int[] ohneFlasche)
    {
        var neu = new List<Chronikeintrag>(); void Eintrag(Chronikart a, string ziel, string weg, IReadOnlyList<int> leute) { if (neu.All(x => x.Art != a || x.Ziel != ziel)) neu.Add(new Chronikeintrag(tag, a, ziel, weg, leute)); }
        if (eroeffnet is not null && oben.Length > 0) _routennamen[f.Ziel + "|" + route] = eroeffnet.Name;
        if (l is not null)
        {
            foreach (var g in l.Gipfel)
            {
                string z = g.Berg.Id.Length > 0 ? g.Berg.Id : f.Ziel, weg = g.Weg;
                foreach (var r in g.Rekorde.Where(r => r.Stufe == Rekordstufe.Erster && r.Mal > 1))
                    switch (r.Art)
                    {
                        case Rekordart.Berg: Eintrag(Chronikart.Erstbesteigung, z, weg, oben); break;
                        case Rekordart.Route: Eintrag(Chronikart.NeueRoute, z, weg, oben); break;
                        case Rekordart.Winter or Rekordart.WinterRoute: Eintrag(Chronikart.ErsteImWinter, z, weg, oben); break;
                        case Rekordart.OhneSauerstoff: Eintrag(Chronikart.ErsteOhneFlasche, z, weg, ohneFlasche.Length > 0 ? ohneFlasche : oben); break;
                        case Rekordart.FreiRoute or Rekordart.FreiBerg: Eintrag(Chronikart.ErsteFrei, z, weg, oben); break;
                        case Rekordart.RangBerg or Rekordart.RangRoute: if (l.Rang >= 5) Eintrag(Chronikart.ErsterAllein, z, weg, oben); else if (l.Rang == 4 && g.Berg.Hoehe >= W.RangAbM) Eintrag(Chronikart.ErsterAlpinstil, z, weg, oben); break;
                        case Rekordart.Zeit: Eintrag(Chronikart.Schnellste, z, weg, oben); break;
                        case Rekordart.Direttissima: Eintrag(Chronikart.Direttissima, z, weg, oben); break;
                    }
                // Der Berg war noch frei, also ist auch die Route neu und bekommt einen Namen
                if (g.NeueRoute && neu.Any(x => x.Art == Chronikart.Erstbesteigung && x.Ziel == z)) Eintrag(Chronikart.NeueRoute, z, weg, oben);
            }
            if (l.UeberschreitungStufe == Rekordstufe.Erster) Eintrag(Chronikart.Ueberschreitung, f.Ziel, route, oben);
            foreach (var p in l.Preise) NimmPreis(p.Name, l);
            for (int i = 0; i < l.Gipfel.Count; i++) foreach (string stil in Weltstile) if (Stilstufe(l, l.Gipfel[i], stil, winter) is var s && s > _grenze.GetValueOrDefault(stil, W.Weltgrenze(stil, Startregeln.ErstesJahr))) _grenze[stil] = s;
        }
        foreach (var (w, b, _, _, _, _) in wer) if (b is not null && b.Gipfel.FirstOrDefault(g => g.Rekorde.Any(r => r.Art == Rekordart.ErsteFrau)) is { } g) Eintrag(Chronikart.ErsteFrau, g.Berg.Id.Length > 0 ? g.Berg.Id : f.Ziel, route, new[] { w });
        if (gipfel) foreach (var land in oben.Where(w => ErsterAusDemLand(f.Ziel, w)).GroupBy(Land)) neu.Add(new Chronikeintrag(tag, Chronikart.ErsterAusDemLand, f.Ziel, route, land.ToArray()));
        // „So hoch war noch niemand“ gilt nur, solange der Gipfel frei ist. Höher als alle davor auf einer neuen Route eines längst bestiegenen Bergs zählt nur für den Wert (P190, WM-NACHFIX 2)
        if (oben.Length == 0 && AmBerg(f.Ziel).Begangen == 0 && wer.Any(x => x.Hoch && x.Ansehen > 0)) Eintrag(Chronikart.HoechsterPunkt, f.Ziel, route, f.Leute.Order().ToArray());

        var ausgang = oben.Length > 0 ? Tourausgang.Oben : geheim.Length > 0 || f.Leute.All(w => tote.Contains(w)) ? Tourausgang.Verschwunden : Tourausgang.Umgekehrt; double hoch = gipfel ? W.AngabeZu(f.Ziel)!.Hoehe : hoechster;
        var tour = new Toureintrag(tag, f.Ziel, route, f.Leiter, oben, f.Leute.Where(w => !oben.Contains(w)).ToArray(), tote, ausgang, rang, f.Art == Fahrtart.Expedition, winter, flaschen, frei, drama, Math.Round(hoch), Rund(stunden), Rund(l?.Wert(W) ?? 0))
        {
            Gipfelteam = oben.Concat(wer.Where(x => x.Hoch && geheim.Length == 0).Select(x => x.Wer)).Distinct().Order().ToArray(), Hochtraeger = f.Leute.Where(w => K.Bestand[w].Art == Personenart.Hochtraeger).ToArray(), Bohrhaken = tourstil?.Bohrhaken ?? VomSpieler(f),
            Ueberschreitung = l?.UeberschreitungStufe is not null, Weitere = l?.UeberschreitungStufe is null ? Array.Empty<string>() : Kette(l).Where(z => z != f.Ziel).ToArray(), Gerettet = hilfe?.Gerettet ?? Array.Empty<int>(), Retter = hilfe?.Retter ?? Array.Empty<int>(),
        };
        if (gipfel) Altersrekorde(f.Ziel, route, tag, oben, Eintrag); if (l is not null) MerkeUeberschreitung(f.Ziel, route, l); MerkeTour(tour);
        // Bei einer Überschreitung zählt auch jeder weitere Gipfel
        if (l is { Gipfel.Count: > 1 }) foreach (var g in l.Gipfel.Where(g => g.Ort >= 0 && g.Berg.Id.Length > 0 && g.Berg.Id != f.Ziel)) MerkeNebenbei(g.Berg.Id, frei, winter, flaschen, rang, oben.Length);
        foreach (var x in neu) Rekord(x);
        MerkeStoff(f, _touren.Count - 1); neu.AddRange(_listenNeu); _listenNeu.Clear(); TourInDieNews(f, tour, neu, geheim); TourInDiePost(f, tour, neu); FuerEinenToten(tour); ZaehleRettungen(f); NachDerTour(f, oben, drama);
        if (geheim.Length > 0 || tote.Length > 0) Verschwinden(f, route, tag, geheim, tote);
    }

    /// <summary>Bohrhaken auf der Tour, die der Spieler gerade gemacht hat.</summary>
    private double VomSpieler(Fahrt f) => K.Spieler != 0 && f.Leute.Contains(K.Spieler) && K.Seiten.SpieltAmBerg && K.Kern.Bergtour?.Verlauf is { } v ? Math.Round(v.Stuecke.Sum(s => s.Bohrhaken + s.BohrhakenAmStand), 1) : 0;

    /// <summary>Der Jüngste und der Älteste auf jedem berühmten Berg, in Tagen (P32). Folgt aus den Touren und steht deshalb nicht im Spielstand.</summary>
    private readonly Dictionary<string, (int Jung, int Alt)> _alter = new(StringComparer.Ordinal);
    private int AlterAm(int wer, DateOnly tag) => tag.DayNumber - K.Bestand[wer].Kletterer.Geburtstag.DayNumber;
    /// <summary>Altersrekorde bringen keinen Zuschlag (P32). ANNAHME: Es gibt sie auf Bergen, auf denen auch die erste Frau zählt, und der Erste seit 1963 gibt das Alter vor, denn wie alt die Leute davor waren, weiß die Chronik nicht.</summary>
    private void Altersrekorde(string ziel, string route, DateOnly tag, int[] oben, Action<Chronikart, string, string, IReadOnlyList<int>> eintrag)
    {
        if (!MitAlter(ziel) || oben.Length == 0 || !_alter.TryGetValue(ziel, out var bisher)) return; int jung = oben.Min(w => AlterAm(w, tag)), alt = oben.Max(w => AlterAm(w, tag));
        if (jung < bisher.Jung) eintrag(Chronikart.Juengster, ziel, route, oben.Where(w => AlterAm(w, tag) == jung).ToArray()); if (alt > bisher.Alt) eintrag(Chronikart.Aeltester, ziel, route, oben.Where(w => AlterAm(w, tag) == alt).ToArray());
    }
    private bool MitAlter(string ziel) => W.AngabeZu(ziel) is { Ruhm: >= 100, Erschlossen: false };
    private void MerkeAlter(Toureintrag t) { if (t.Oben.Count == 0 || !MitAlter(t.Ziel)) return; int jung = t.Oben.Min(w => AlterAm(w, t.Tag)), alt = t.Oben.Max(w => AlterAm(w, t.Tag)); _alter[t.Ziel] = _alter.TryGetValue(t.Ziel, out var x) ? (Math.Min(jung, x.Jung), Math.Max(alt, x.Alt)) : (jung, alt); }

    /// <summary>Weitere Gipfel einer Überschreitung. Sie stehen im Spielstand für sich, denn die Tour nennt nur ihr Ziel.</summary>
    private readonly List<(string Ziel, bool Frei, bool Winter, bool Flaschen, int Rang, int Leute)> _nebenbei = new();
    private void MerkeNebenbei(string ziel, bool frei, bool winter, bool flaschen, int rang, int leute) { _nebenbei.Add((ziel, frei, winter, flaschen, rang, leute)); AmBerg(ziel).Dazu(frei, winter, flaschen, rang, 0, leute); }

    private void NimmPreis(string name, Leistung l)
    {
        _preisWeg.Add(name);
        if (name == "erster_achttausender_ohne_flasche_everest_k2") foreach (var g in l.Gipfel) if (g.Berg.Name is "Mount Everest" or "K2") _preisWeg.Add(g.Berg.Name == "K2" ? "k2_ohne_flasche" : "everest_ohne_flasche");
        if (name.StartsWith("wand_ohne_seil|", StringComparison.Ordinal) && l.Gipfel.Any(g => g.Berg.Ruhm >= 100)) _preisWeg.Add("wand_ohne_seil_erste");
    }

    // ---- Fragen ----------------------------------------------------------------------------------------------------------------------------------------

    public bool SchonGeschafft(string ziel, string route = "") => Karriereregeln.IstAbenteuer(ziel) && K.Kern.Abenteuerregeln.Gibt(ziel) ? K.Kern.Abenteuerbuch.Von(ziel).Begangen > 0 : route.Length == 0 ? AmBerg(ziel).Begangen > 0 : RouteBekannt(ziel, route);
    public IReadOnlyList<Chronikeintrag> ChronikAm(string ziel) => Geschichte(ziel).Concat((_chronikAm.GetValueOrDefault(ziel) ?? Keine).Select(i => _chronik[i]).OrderBy(e => e.Tag)).ToArray();
    public IReadOnlyList<Chronikeintrag> ChronikVon(int wer) => GeschichteVon(wer).Concat((_chronikVon.GetValueOrDefault(wer) ?? Keine).Select(i => _chronik[i]).OrderBy(e => e.Tag)).ToArray();

    public IReadOnlyList<Chronikart> NochOffen(string ziel, string route = "")
    {
        if (W.AngabeZu(ziel) is not { } a || R.Abenteuerstufe(ziel) is not null) return Array.Empty<Chronikart>(); var b = AmBerg(ziel); var l = new List<Chronikart>();
        if (route.Length > 0)
        {
            var an = AufRoute(ziel, route); if (an.Begangen == 0) return new[] { b.Begangen == 0 ? Chronikart.Erstbesteigung : Chronikart.NeueRoute };
            if (an.Winter == 0 && Math.Abs(a.Breite) > 23.5) l.Add(Chronikart.ErsteImWinter); if (an.Rang < 5) l.Add(Chronikart.ErsterAllein); if (an.ErstMitHaken && an.Frei == 0) l.Add(Chronikart.ErsteFrei);
            if (W.FrauWaende.TryGetValue(ziel, out var w) && w.Route == route && !_frauOben.Contains(ziel + "|" + route)) l.Add(Chronikart.ErsteFrau); return l;
        }
        if (b.Begangen == 0) return new[] { Chronikart.Erstbesteigung };
        if (b.Winter == 0 && Math.Abs(a.Breite) > 23.5) l.Add(Chronikart.ErsteImWinter); if (b.Rang < 5) l.Add(Chronikart.ErsterAllein); if (a.Hoehe >= 8000 && b.OhneFlasche == 0) l.Add(Chronikart.ErsteOhneFlasche); if (a.Hoehe >= W.RangAbM && b.Rang < 4) l.Add(Chronikart.ErsterAlpinstil);
        if (a.Ruhm >= 100 && !a.Erschlossen && !_frauOben.Contains(ziel)) l.Add(Chronikart.ErsteFrau); return l;
    }

    // ---- Spielstand ------------------------------------------------------------------------------------------------------------------------------------

    private static JsonArray Zahlen(IEnumerable<int> x) => new(x.Select(i => (JsonNode?)i).ToArray());
    private static int[] Zahlen(JsonNode? a) => a?.AsArray().Select(x => x!.GetValue<int>()).ToArray() ?? Array.Empty<int>();

    private void SchreibeChronik(JsonObject teil)
    {
        teil["touren"] = new JsonArray(_touren.Select(t => (JsonNode?)new JsonArray(new JsonNode?[] { t.Tag.DayNumber, _id.Finde(t.Ziel), _id.Finde(t.Route), t.Leiter, (int)t.Ausgang * 10 + t.Art, (t.Expedition ? 1 : 0) | (t.Winter ? 2 : 0) | (t.Flaschen ? 4 : 0) | (t.Frei ? 8 : 0) | (t.Drama ? 16 : 0), (int)t.Hoechster, t.Stunden, t.Wert }
            .Concat(new JsonNode?[] { t.Oben.Count, t.Dabei.Count }).Concat(t.Oben.Concat(t.Dabei).Concat(t.Tote).Select(w => (JsonNode?)w)).ToArray())).ToArray());
        // Was nur bei wenigen dabeisteht, bekommt eine eigene Liste
        teil["mehr"] = new JsonArray(_touren.Select((t, i) => (T: t, I: i)).Where(x => x.T.Gipfelteam.Count > 0 && !x.T.Gipfelteam.SequenceEqual(x.T.Oben) || x.T.Hochtraeger.Count + x.T.Gerettet.Count + x.T.Retter.Count > 0 || x.T.Bohrhaken > 0 || x.T.Ueberschreitung)
            .Select(x => (JsonNode?)new JsonArray(x.I, Zahlen(x.T.Gipfelteam), Zahlen(x.T.Hochtraeger), x.T.Bohrhaken, x.T.Ueberschreitung ? 1 : 0, Zahlen(x.T.Weitere.Select(_id.Finde)), Zahlen(x.T.Gerettet), Zahlen(x.T.Retter))).ToArray());
        var ueber = new JsonObject(); foreach (var (kv, n) in _verbindung) ueber[kv] = n; teil["ueber"] = ueber; teil["gerade"] = new JsonArray(_gerade.Select(g => (JsonNode?)g).ToArray());
        teil["chronik"] = new JsonArray(_chronik.Select(e => (JsonNode?)new JsonArray(e.Tag.DayNumber, (int)e.Art, _id[e.Ziel], _id[e.Route], Zahlen(e.Wer), e.Name)).ToArray());
        teil["neu"] = new JsonArray(_neu.Values.Select(m => (JsonNode?)new JsonArray(m.Ziel, m.Route, m.Name, Zahlen(m.Leute), m.Am.DayNumber, _neuAm[m.Route].DayNumber)).ToArray());
        if (_rettung.Count > 0) teil["rettung"] = new JsonArray(_rettung.Select(r => (JsonNode?)new JsonArray(r.Key, Zahlen(r.Value.Gerettet), Zahlen(r.Value.Retter))).ToArray());
        teil["drama"] = Zahlen(_drama); teil["preise"] = new JsonArray(_preisWeg.Select(p => (JsonNode?)p).ToArray());
        foreach (var (name, d) in new[] { ("grenze", _grenze), ("listen", _listenVoll), ("zeiten", _listenZeit) }) { var o = new JsonObject(); foreach (var (k, v) in d) o[k] = v; teil[name] = o; }
        teil["nebenbei"] = new JsonArray(_nebenbei.Select(n => (JsonNode?)new JsonArray(n.Ziel, n.Frei, n.Winter, n.Flaschen, n.Rang, n.Leute)).ToArray());
        var namen = new JsonObject(); foreach (var (k, v) in _routennamen) namen[k] = v; teil["namen"] = namen; SchreibeVermisste(teil); SchreibeStellen(teil); SchreibeNews(teil); SchreibePost(teil); SchreibeEreignisse(teil); SchreibeEhrung(teil); SchreibeRueckblick(teil); SchreibeVermarktung(teil); SchreibePrivat(teil);
    }

    private void LiesChronik(JsonObject teil)
    {
        foreach (var (k, v) in teil["ueber"]?.AsObject() ?? new JsonObject()) _verbindung[k] = v!.GetValue<int>(); foreach (var g in teil["gerade"]?.AsArray() ?? new JsonArray()) _gerade.Add(g!.GetValue<string>());
        var mehr = (teil["mehr"]?.AsArray() ?? new JsonArray()).ToDictionary(m => m![0]!.GetValue<int>(), m => m!.AsArray());
        foreach (var n in teil["touren"]!.AsArray())
        {
            var a = n!.AsArray(); int I(int i) => a[i]!.GetValue<int>(); string S(int i) => _id[I(i)]; int art = I(4), was = I(5), oben = I(9), dabei = I(10); var wer = a.Skip(11).Select(x => x!.GetValue<int>()).ToArray();
            var t = new Toureintrag(DateOnly.FromDayNumber(I(0)), S(1), S(2), I(3), wer[..oben], wer[oben..(oben + dabei)], wer[(oben + dabei)..], (Tourausgang)(art / 10), art % 10, (was & 1) != 0, (was & 2) != 0, (was & 4) != 0, (was & 8) != 0, (was & 16) != 0, I(6), a[7]!.GetValue<double>(), a[8]!.GetValue<double>());
            t = mehr.TryGetValue(_touren.Count, out var m) ? t with { Gipfelteam = Zahlen(m[1]), Hochtraeger = Zahlen(m[2]), Bohrhaken = m[3]!.GetValue<double>(), Ueberschreitung = m[4]!.GetValue<int>() == 1, Weitere = Zahlen(m[5]).Select(z => _id[z]).ToArray(), Gerettet = Zahlen(m[6]), Retter = Zahlen(m[7]) } : t with { Gipfelteam = t.Oben };
            // Dieselbe Reihenfolge wie im Spiel, danach steht an jedem Berg wieder dasselbe
            MerkeTour(t);
        }
        foreach (var n in teil["nebenbei"]!.AsArray()) MerkeNebenbei(n![0]!.GetValue<string>(), n[1]!.GetValue<bool>(), n[2]!.GetValue<bool>(), n[3]!.GetValue<bool>(), n[4]!.GetValue<int>(), n[5]!.GetValue<int>());
        foreach (var n in teil["chronik"]!.AsArray()) MerkeEintrag(new Chronikeintrag(DateOnly.FromDayNumber(n![0]!.GetValue<int>()), (Chronikart)n[1]!.GetValue<int>(), _id[n[2]!.GetValue<int>()], _id[n[3]!.GetValue<int>()], Zahlen(n[4]), n[5]!.GetValue<string>()));
        foreach (var n in teil["neu"]!.AsArray()) { var m = new RouteEroeffnet(n![0]!.GetValue<string>(), n[1]!.GetValue<string>(), n[2]!.GetValue<string>(), Zahlen(n[3]), DateOnly.FromDayNumber(n[4]!.GetValue<int>())); _neu[m.Route] = m; _neuAm[m.Route] = DateOnly.FromDayNumber(n[5]!.GetValue<int>()); }
        foreach (var r in teil["rettung"]?.AsArray() ?? new JsonArray()) _rettung[r![0]!.GetValue<int>()] = (Zahlen(r[1]), Zahlen(r[2]));
        foreach (int nr in Zahlen(teil["drama"])) _drama.Add(nr); foreach (var p in teil["preise"]!.AsArray()) _preisWeg.Add(p!.GetValue<string>());
        foreach (var (name, d) in new[] { ("grenze", _grenze), ("listen", _listenVoll), ("zeiten", _listenZeit) }) foreach (var (k, v) in teil[name]!.AsObject()) d[k] = v!.GetValue<int>();
        foreach (var (k, v) in teil["namen"]!.AsObject()) _routennamen[k] = v!.GetValue<string>(); LiesVermisste(teil); LiesStellen(teil); LiesNews(teil); LiesPost(teil); LiesEreignisse(teil); LiesEhrung(teil); LiesRueckblick(teil); LiesVermarktung(teil); LiesPrivat(teil);
    }
}
