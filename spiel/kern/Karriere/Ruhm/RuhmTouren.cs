using MountainMaster.Kern.Karriere.Fern;
using MountainMaster.Kern.Wert;

namespace MountainMaster.Kern.Karriere.Ruhm;

// Eine Tour ist zu Ende: Sie kommt in die Chronik, und jeder bekommt, was sie ihm bringt (P32, P189 bis P191)
public sealed partial class Ruhmthema
{
    /// <summary>Neue Routen, die schon geklettert sind, deren Team aber noch nicht zurück ist.</summary>
    private readonly SortedDictionary<string, RouteEroeffnet> _neu = new(StringComparer.Ordinal);
    private readonly SortedDictionary<string, DateOnly> _neuAm = new(StringComparer.Ordinal);
    /// <summary>Was eine ferne Tour kurz vor ihrer Rückkehr noch gesagt hat. Beides kommt im selben Schritt, gespeichert wird es nie.</summary>
    private readonly Dictionary<int, FerneTourVorbei> _fern = new(); private readonly HashSet<int> _fertig = new();
    /// <summary>Fahrten, auf denen jemand schwer verletzt wurde.</summary>
    private readonly SortedSet<int> _drama = new();
    private int _dramaAb;
    /// <summary>Wer auf einer Fahrt gerettet wurde, die noch nicht in der Chronik steht. Am eigenen Berg kann dazwischen gespeichert werden, und es kann mehrere Rettungen geben (REDWM 8).</summary>
    private readonly SortedDictionary<int, (int[] Gerettet, int[] Retter)> _rettung = new();

    private void VerbindeTouren()
    {
        _dramaAb = R.D.GetProperty("fern").GetProperty("drama_schwere").GetInt32();
        Auf<RouteEroeffnet>(m => { if (!RouteBekannt(m.Ziel, m.Route)) { _neu.TryAdd(m.Route, m); _neuAm.TryAdd(m.Route, m.Tag); } });
        Auf<FerneTourVorbei>(m => _fern[m.Fahrt.Nr] = m); Auf<RettungAmBerg>(m => { var (g, r) = _rettung.GetValueOrDefault(m.Fahrt.Nr, (Array.Empty<int>(), Array.Empty<int>())); _rettung[m.Fahrt.Nr] = (g.Union(m.Gerettet).Order().ToArray(), r.Union(m.Retter).Order().ToArray()); }); Auf<FahrtVorbei>(m => _rettung.Remove(m.Fahrt.Nr));
        Auf<Verletzt>(m => { if (m.Schwere >= _dramaAb && K.Fahrten.Laufende(m.Wer) is { Stand: Fahrtstand.AmBerg } f) _drama.Add(f.Nr); });
        Auf<Gefuehrt>(NachFuehrung);
        // Mit Gipfel kommt zuerst Gipfel, dann VomBergZurueck. Beides ist dieselbe Tour
        Auf<Gipfel>(m => { if (_fertig.Add(m.Fahrt.Nr)) Bekannt(m.Fahrt, m.Ergebnis); });
        Auf<VomBergZurueck>(m => { if (!_fertig.Remove(m.Fahrt.Nr)) Bekannt(m.Fahrt, m.Ergebnis); });
    }

    /// <summary>
    /// Eine übersprungene Führung zählt wie eine gespielte: Ansehen gibt es für jede Route nur beim ersten Mal (P90, Anfrage 114). ANNAHME: Sie kommen oben an, auf dem leichtesten bekannten Weg, denn darauf führt er auch beim Spielen.
    /// </summary>
    private void NachFuehrung(Gefuehrt m)
    {
        if (m.Fuehrung.Skikurs || K.Seiten.GefuehrtAm == m.Fuehrung.Von || !K.Bestand.Lebt(m.Wer)) return; string ziel = m.Fuehrung.Ziel;
        if (K.Fern.Routen(ziel).Where(r => r.Bekannt && !r.InDerWand && !r.OhneGipfel).OrderBy(r => Math.Max(r.Fels, r.Eis)).ThenBy(r => r.Id, StringComparer.Ordinal).FirstOrDefault()?.Id is not { } route || TourenVon(m.Wer).Any(t => t.Ziel == ziel && t.Route == route && t.Oben.Contains(m.Wer))) return;
        TraegtNach(new Fahrt { Von = "fuehrung", Art = Fahrtart.Tour, Ziel = ziel, Route = route, Leiter = m.Wer, LeuteListe = new List<int> { m.Wer }, Abreise = K.Heute, BergAb = K.Heute, BergBis = K.Heute, Rueckkehr = K.Heute, Stand = Fahrtstand.Vorbei }, new Bergergebnis(new[] { m.Wer }, K.Heute, route));
    }

    private sealed record Anteilig(Rolle Rolle, double Mal);

    /// <summary>War die Tour ohne Genehmigung und keiner erzählt davon, erfährt es niemand. Erzählen sie es später, zählt sie dann (P283).</summary>
    private void Bekannt(Fahrt f, Bergergebnis e) { if (K.Expeditionen.Schweigt(f.Nr)) { _fern.Remove(f.Nr); _drama.Remove(f.Nr); return; } TourZuEnde(f, e); }
    public void TraegtNach(Fahrt f, Bergergebnis e) => TourZuEnde(f, e);
    private void TourZuEnde(Fahrt f, Bergergebnis e)
    {
        _fern.Remove(f.Nr, out var fern); bool drama = _drama.Remove(f.Nr); if (f.Art == Fahrtart.Klettergarten || W.AngabeZu(f.Ziel) is not { } berg) return;
        string route = e.Route.Length > 0 ? e.Route : f.Route; var tote = f.Leute.Where(w => !K.Bestand.Lebt(w)).ToArray(); bool wertung = e.Wertung is { Leute.Count: > 0 };
        drama |= tote.Length > 0 || fern?.HochtraegerTot > 0; (int[] Gerettet, int[] Retter)? hilfe = _rettung.Remove(f.Nr, out var wen) ? wen : null;
        // Wer eine Route geklettert ist, die in der Wand endet, war auf keinem Gipfel, hat sie aber geschafft
        _neu.TryGetValue(route, out var eroeffnet); var durch = e.Oben.Count > 0 ? e.Oben.Order().ToArray() : e.Gipfeltag is null ? Array.Empty<int>() : (eroeffnet is not null && eroeffnet.Leute.Any(f.Leute.Contains) ? eroeffnet.Leute.Where(f.Leute.Contains) : f.Leute.Where(K.Bestand.Lebt)).Order().ToArray();
        bool gipfel = e.Oben.Count > 0; var tag = e.Gipfeltag ?? K.Heute; var bergstand = AmBerg(f.Ziel);
        // Kommt keiner von ihnen lebend herunter, erfährt es niemand (P308)
        bool verschwunden = durch.Length > 0 && durch.All(w => !K.Bestand.Lebt(w)); int[] geheim = verschwunden ? durch : Array.Empty<int>(); if (verschwunden) (durch, gipfel) = (Array.Empty<int>(), false);
        bool abenteuer = Karriereregeln.IstAbenteuer(f.Ziel); int tage = Math.Max(1, tag.DayNumber - f.BergAb.DayNumber + 1);      // im Winter war ein Abenteuer nur, wenn auch der Anfang im Winter lag
        bool winter = W.IstWinter(tag, berg.Breite) && (!abenteuer || W.IstWinter(f.BergAb, berg.Breite)), neueRoute = route.Length > 0 && !RouteBekannt(f.Ziel, route) && (eroeffnet is null || eroeffnet.Leute.Any(f.Leute.Contains)), unbestiegen = R.Unbestiegen(f.Ziel) && (_chronikAm.GetValueOrDefault(f.Ziel) ?? Keine).All(i => _chronik[i].Art != Chronikart.Erstbesteigung);
        // War ein anderes Team vor ihnen oben und ist nur noch nicht zurück, sind sie nicht die Ersten
        bool zuSpaet = gipfel && unbestiegen && _neu.Values.Any(x => x.Ziel == f.Ziel && x.Am < tag && !x.Leute.Any(f.Leute.Contains) && !EndetInDerWand(x.Ziel, x.Route));
        // Beide Teams hielten sich für die Ersten, das bleibt umstritten (P51, P130)
        if (zuSpaet) foreach (int w in durch) foreach (int x in _neu.Values.Where(x => x.Ziel == f.Ziel && x.Am < tag).SelectMany(x => x.Leute).Where(K.Bestand.Lebt).Distinct().Order().ToArray()) if (K.Bestand.Lebt(w) && w != x && K.Beziehungen.Kennt(w, x)) K.Beziehungen.VerliertGegen(w, x, Verlorenart.Umstritten);
        int rang = Rang(f, e, fern), stelle = K.Fern.Routen(f.Ziel).FirstOrDefault(r => r.Id == route)?.Fels ?? 0; bool frei = wertung ? e.Wertung!.Beste?.Gipfel.All(g => g.Frei) ?? true : fern?.Stil is { } st ? st.Frei : durch.Length > 0 && durch.Max(w => K.Leute.Koennen(w, Faehigkeit.Fels, stelle)) >= stelle;
        var angaben = new Tourangaben(f.Ziel, route, gipfel, neueRoute && durch.Length > 0, tag, winter, !e.EinerOhne, rang, frei, abenteuer ? tage * 24 : fern?.Stunden ?? 0, fern?.Stil); double hoechster = Math.Max(fern?.Hoechster ?? 0, gipfel ? berg.Hoehe : 0);
        if (geheim.Length > 0) hoechster = Math.Min(hoechster, berg.Hoehe * .9);       // gesehen hat sie nur jemand weiter unten

        int vorher = bergstand.Begangen; if (gipfel && unbestiegen) bergstand.Begangen = zuSpaet ? Math.Max(1, vorher) : 0;
        // Erst alles rechnen, dann eintragen, sonst wäre der Zweite im Team schon eine Wiederholung
        var ergebnis = new List<(int Wer, Leistung? Beste, double Ansehen, double Basis, bool Hoch, double Ohne)>();
        if (wertung) foreach (var p in e.Wertung!.Leute.Where(p => p.Rolle != Rolle.NichtImTeam && f.Leute.Contains(p.Kletterer))) ergebnis.Add(VomKern(p, winter, !e.OhneFlasche(p.Kletterer), drama));
        else
        {
            var beste = durch.Length > 0 ? Schaetze(angaben, 0) : null;
            foreach (int w in f.Leute)
            {
                var a = WelcheRolle(f, w, durch, route); if (beste is null) { double h = Hoechster(angaben with { Flaschen = !e.OhneFlasche(w) }, hoechster, w); ergebnis.Add((w, null, h * (a.Rolle == Wert.Rolle.LeiterUnten || a.Rolle == Wert.Rolle.Unten ? HochRolle(f, w) : a.Mal), drama && K.Bestand.Lebt(w) ? berg.Ruhm * W.Drama : 0, true, 0)); continue; }
                bool oben = durch.Contains(w); var l = oben ? Schaetze(angaben with { Flaschen = !e.OhneFlasche(w) }, w)! : beste; ergebnis.Add((w, oben ? l : null, l.Wert(W) * a.Mal, l.RuhmPunkte(W, drama, oben && gipfel && ErsterAusDemLand(f.Ziel, w)) * a.Mal, false, oben ? OhneRekorde(l) * a.Mal : 0));
            }
        }
        bergstand.Begangen = vorher; var beleg = ergebnis.Select(x => x.Beste).OfType<Leistung>().OrderByDescending(l => l.Wert(W)).FirstOrDefault();
        foreach (var (w, l, ansehen, basis, hoch, ohne) in ergebnis) Bekommt(f, w, l, route, ansehen, basis, hoch, ohne, winter, !e.OhneFlasche(w), rang, tag);
        TrageEin(f, route, tag, durch, geheim, tote, rang, winter, !e.EinerOhne, frei, drama, hoechster, fern?.Stunden ?? beleg?.Stunden ?? 0, beleg, gipfel, eroeffnet, ergebnis, fern?.Stil, hilfe, durch.Where(e.OhneFlasche).ToArray());
        if (abenteuer && gipfel && K.Kern.Abenteuerregeln.Gibt(f.Ziel)) K.Kern.Abenteuerbuch.Trage(f.Ziel, f.Leute.Count == 1, winter, tage);
        if (eroeffnet is not null && eroeffnet.Leute.Any(f.Leute.Contains)) { _neu.Remove(route); _neuAm.Remove(route); }
        if (route.Length > 0) Suchen(f, route);
    }

    private bool EndetInDerWand(string ziel, string route) => K.Fern.Routen(ziel).FirstOrDefault(r => r.Id == route) is { InDerWand: true } or { OhneGipfel: true };

    /// <summary>Welcher Rang es war (P126). Der Kern hat ihn genau. Bei fernen Touren sagt die Aufstellung, wie viele Hochträger dabei waren. ANNAHME: Ein kleines Team geht in einem Zug.</summary>
    private int Rang(Fahrt f, Bergergebnis e, FerneTourVorbei? fern)
    {
        if (e.Wertung?.Beste is { } b) return b.Rang; if (K.Expeditionen.Firmenfahrt(f.Nr)) return 1; /* er führt ein großes Team von Kunden mit Trägern und Flaschen, allein ist er dort nicht (WM-NACHFIX) */ if (f.Leute.Count == 1) return fern?.Stil is { OhneSeil: true } ? 6 : 5; if (!(fern?.Expedition ?? f.Art == Fahrtart.Expedition && f.Leute.Count > 2)) return 4;
        int traeger = K.Expeditionen.Von(f.Nr)?.HochtraegerZahl ?? Spielkern.Hochtraegerwunsch((int)Math.Round(f.Leute.Count * Hochtraeger)).Sum(); return traeger >= W.BelagerungAb ? 1 : traeger > 0 ? 2 : 3;
    }
    private double Hochtraeger => _hochtraeger ??= K.Regeln.Daten["fern"].GetProperty("expedition").GetProperty("hochtraeger_je_kletterer").GetDouble(); private double? _hochtraeger;

    // ---- Wer wie viel bekommt (P189) -------------------------------------------------------------------------------------------------------------

    /// <summary>Eine Expedition hat immer einen Leiter. Geht er selbst nicht mit hinauf, führt oben, wer am besten führen kann. Unter Freunden bekommt jeder, der oben war, alles, nur wer mit seinem Mentor dessen Route geht, ist Teilnehmer.</summary>
    private Anteilig WelcheRolle(Fahrt f, int wer, int[] oben, string route)
    {
        bool exp = f.Art == Fahrtart.Expedition, da = oben.Contains(wer), leiter = f.Leiter == wer;
        if (!da) return exp && leiter ? new(Wert.Rolle.LeiterUnten, W.LeiterUnten) : new(Wert.Rolle.Unten, W.Unten);
        if (!exp) { int m = K.Beziehungen.Mentor(wer) ?? 0; return m != 0 && oben.Contains(m) && HatGemacht(m, f.Ziel, route) ? new(Wert.Rolle.Oben, W.Oben) : new(Wert.Rolle.OhneChefOben, W.OhneChef); }
        if (leiter) return new(Wert.Rolle.LeiterUndChef, W.LeiterUndChef);
        return !oben.Contains(f.Leiter) && Gipfelchef(oben) == wer ? new(Wert.Rolle.Chef, W.Chef) : new(Wert.Rolle.Oben, W.Oben);
    }
    private int Gipfelchef(int[] oben) => oben.OrderByDescending(w => K.Bestand[w].Kletterer[Faehigkeit.Fuehrung]).ThenBy(w => w).First();
    /// <summary>Wie hoch jeder Einzelne kam, sagt eine ferne Tour nicht. ANNAHME: Der Leiter und alle anderen waren zusammen am höchsten Punkt.</summary>
    private double HochRolle(Fahrt f, int wer) => f.Art != Fahrtart.Expedition ? W.OhneChef : f.Leiter == wer ? W.LeiterUndChef : W.Oben;

    private bool ErsterAusDemLand(string ziel, int wer) { if (ziel != Everest) return false; FuelleEverest(); return !_everestLaender.Contains(Land(wer)); }
    private void FuelleEverest() { if (_everestLaender.Count == 0) foreach (var l in R.D.GetProperty("geschichte").GetProperty("everest_laender").EnumerateArray()) _everestLaender.Add(l.GetString()!); }

    /// <summary>Aus der genauen Wertung des Kerns, mit der Chronik dieser Welt statt der echten Geschichte.</summary>
    private (int, Leistung?, double, double, bool, double) VomKern(Personenwert p, bool winter, bool flaschen, bool drama)
    {
        int w = p.Kletterer; if (p.Leistungen.Count == 0) return (w, null, p.Ansehen, p.Ruhm / W.NurSchlagzeile, p.HoechsterPunkt, 0);
        bool oben = p.Rolle is Wert.Rolle.LeiterUndChef or Wert.Rolle.Chef or Wert.Rolle.Oben or Wert.Rolle.OhneChefOben;
        var neu = p.Leistungen.Select(l => NachDerChronik(l, winter, flaschen, l.Stunden, oben ? w : 0)).OrderByDescending(l => l.Wert(W)).ToArray(); double ansehen = 0, basis = 0, alt = 0, mal = 1;
        foreach (var l in neu) { ansehen += l.Wert(W) * p.Anteil * mal; mal *= W.WeitereMal; basis += l.RuhmPunkte(W, drama, oben && l.Gipfel.Any(g => g.Ort >= 0 && ErsterAusDemLand(g.Berg.Id, w))) * p.Anteil; } foreach (var l in p.Leistungen) alt += l.RuhmPunkte(W, drama) * p.Anteil;
        // Wer für tot gehalten wurde und zurückkam, hat vom Kern dafür etwas Eigenes bekommen
        double extra = p.Ruhm / W.NurSchlagzeile - alt; if (extra >= W.TotGeglaubt * .99) { basis += extra; Totgeglaubt(w); } return (w, oben ? neu[0] : null, ansehen, basis, false, oben ? OhneRekorde(neu[0]) * p.Anteil : 0);
    }

    /// <summary>Hat er diese Route schon einmal gemacht, auch vor 1963?</summary>
    private bool HatGemacht(int wer, string ziel, string route) => TourenIndex(wer).Any(i => _touren[i] is var t && t.Ziel == ziel && t.Route == route && t.Oben.Contains(wer)) || route.Length > 0 && _id.Finde(route) is > 0 and var nr && _name.Finde(wer) is { } n && n.Taten.Any(t => t.Was == nr);
    private bool FreiGemacht(int wer, string ziel, string route) => TourenIndex(wer).Any(i => _touren[i] is var t && t.Ziel == ziel && t.Route == route && t.Frei && t.Oben.Contains(wer));

    private void Bekommt(Fahrt f, int wer, Leistung? l, string route, double ansehen, double basis, bool hoch, double ohne, bool winter, bool flaschen, int rang, DateOnly tag)
    {
        if (_name.Finde(wer) is not { } n) return; double schlagzeile = W.NurSchlagzeile; string was = route.Length > 0 ? route : "berg|" + f.Ziel;
        if (hoch)
        {
            // Nur der beste eigene Versuch zählt, und wer es später schafft, bei dem zählt nur noch der Erfolg
            if (ansehen > 0 || basis > 0) Zaehle(wer, "versuch|" + f.Ziel, f.Ziel, ansehen, basis, schlagzeile, f.Nr, true); return;
        }
        if (l is null) { if (ansehen > 0 || basis > 0) Zaehle(wer, "team|" + was, f.Ziel, ansehen, basis, schlagzeile, f.Nr, true); return; }
        if (_id.Finde("versuch|" + f.Ziel) is > 0 and var v && n.Taten.FirstOrDefault(t => t.Was == v) is { } alt) { Aktuell(wer); n.Taten.Remove(alt); NeuesWerk(n); }
        // Dieselbe Route noch einmal bringt nur etwas mit einem neuen Rekord, oder wenn er sie diesmal frei statt mit Haken schafft
        bool nochmal = HatGemacht(wer, f.Ziel, route), rekord = l.Gipfel.Any(g => g.HatRekord) || l.Preise.Count > 0, jetztFrei = nochmal && l.Gipfel.All(g => g.Frei) && !FreiGemacht(wer, f.Ziel, route);
        if (!nochmal || jetztFrei) Zaehle(wer, was, f.Ziel, ansehen, basis, schlagzeile, f.Nr, true); else if (rekord) Zaehle(wer, was, f.Ziel, ansehen, basis, schlagzeile, f.Nr, false); else if (basis > 0) Zaehle(wer, "drama|" + f.Nr, f.Ziel, 0, basis, schlagzeile, f.Nr, true);
        int stil = (flaschen ? 0 : 1) | (winter ? 2 : 0) | (rang >= 5 ? 4 : 0) | (rang == 4 ? 8 : 0); var listen = l.Gipfel.Where(g => g.Ort >= 0 || g.InDerWand).Select(g => g.Berg.Id).Append(f.Ziel).Distinct().SelectMany(z => Sammle(n, z, route, ohne, stil, tag)).Distinct().ToArray();
        foreach (var liste in listen) PruefeListe(wer, n, liste, f.Nr);
    }

    // ---- Sammelziele (P127) ------------------------------------------------------------------------------------------------------------------------

    /// <summary>Merkt sich seine beste Tour auf diesen Berg, wenn er in einer Liste steht. Gibt die Listen, in denen sich etwas getan hat.</summary>
    private IEnumerable<Sammelliste> Sammle(Name n, string ziel, string route, double wert, int stil, DateOnly tag)
    {
        List<Sammelliste>? aus = null;
        foreach (var l in R.ListenMit[ziel])
        {
            if (l.Ziele.First(z => z.Ziel == ziel).Routen is { } r && !r.Contains(route)) continue; int nr = _id[l.Id + "|" + ziel]; n.Sammelt.TryGetValue(nr, out var alt);
            var neu = new Sammeltour(Math.Max(alt.Wert, Rund(wert)), alt.Stil | stil, alt.Tag == 0 ? tag.DayNumber : alt.Tag); if (neu == alt) continue; n.Sammelt[nr] = neu; (aus ??= new()).Add(l);
        }
        return aus ?? Enumerable.Empty<Sammelliste>();
    }

    /// <summary>Listen, die auf dieser Tour voll wurden.</summary>
    private readonly List<Chronikeintrag> _listenNeu = new();
    private static readonly int[] Stile = { 1, 2, 4, 8 };
    /// <summary>So viele haben eine Liste schon voll, je Liste und Stil. Und die schnellste Zeit in Tagen.</summary>
    private readonly SortedDictionary<string, int> _listenVoll = new(StringComparer.Ordinal), _listenZeit = new(StringComparer.Ordinal);

    private void PruefeListe(int wer, Name n, Sammelliste l, int fahrt)
    {
        var touren = new List<Sammeltour>(); foreach (var (ziel, _) in l.Ziele) { if (_id.Finde(l.Id + "|" + ziel) is not (> 0 and var nr) || !n.Sammelt.TryGetValue(nr, out var t)) return; touren.Add(t); }
        int voll = _id["voll|" + l.Id], bisher = l.SchonVor1963 + _listenVoll.GetValueOrDefault(l.Id); double faktor = 1, preis = 0; bool erstesMal = n.Voll.Add(voll);
        if (erstesMal) { faktor = R.SammelFaktor[Math.Min(2, bisher)]; if (bisher < l.Preise.Count) preis += l.Preise[bisher]; _listenVoll[l.Id] = _listenVoll.GetValueOrDefault(l.Id) + 1; }
        foreach (int stil in Stile)
        {
            if (touren.Any(t => (t.Stil & stil) == 0)) continue; string wie = l.Id + "|" + stil; if (!n.Voll.Add(_id["voll|" + wie])) continue; int schon = _listenVoll.GetValueOrDefault(wie);
            faktor = Math.Max(faktor, R.SammelStil[Math.Min(2, schon)]); if (stil == 2 && schon == 0) preis += l.PreisWinter; _listenVoll[wie] = schon + 1;
        }
        int dauer = touren.Max(t => t.Tag) - touren.Min(t => t.Tag); if (erstesMal) { if (_listenZeit.TryGetValue(l.Id, out int alt)) faktor = Math.Max(faktor, dauer * 2 <= alt ? R.HalbeZeit : dauer <= alt * R.SchnellerAb ? R.Schneller : 1); if (!_listenZeit.TryGetValue(l.Id, out int z) || dauer < z) _listenZeit[l.Id] = dauer; }
        double wert = touren.Sum(t => t.Wert) * Math.Min(R.SammelHoechstens, R.SammelJeBerg * l.Ziele.Count), basis = faktor > 1 ? l.Ziele.Sum(z => W.AngabeZu(z.Ziel)?.Ruhm ?? 0) * faktor + preis * W.RuhmPreise : 0;
        Zaehle(wer, "liste|" + l.Id, "", wert * faktor + preis, basis, W.NurSchlagzeile, fahrt, true);
        if (erstesMal || faktor > 1) { var e = new Chronikeintrag(K.Heute, Chronikart.Sammelziel, "", l.Id, new[] { wer }); Rekord(e); _listenNeu.Add(e); }
    }

    public IReadOnlyList<Sammelstand> Sammlungen(int wer)
    {
        if (_name.Finde(wer) is not { } n) return Array.Empty<Sammelstand>(); var aus = new List<Sammelstand>();
        foreach (var l in R.Listen) { var fehlt = l.Ziele.Where(z => _id.Finde(l.Id + "|" + z.Ziel) is not (> 0 and var nr) || !n.Sammelt.ContainsKey(nr)).Select(z => z.Ziel).ToArray(); if (fehlt.Length < l.Ziele.Count) aus.Add(new(l.Id, l.Ziele.Count - fehlt.Length, l.Ziele.Count, fehlt)); }
        return aus;
    }
}
