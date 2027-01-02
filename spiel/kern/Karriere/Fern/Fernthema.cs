using MountainMaster.Kern.Karriere.Zeit;
using System.Text.Json.Nodes;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Karriere.Platzhalter;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Karriere.Fern;

/// <summary>
/// Ferne Touren ohne Karte (WM-E, P345). Kommt eine Fahrt am Berg an, wird sie am Abend mit allen anderen dieses Tages gerechnet, je Karte nebeneinander. Was dabei geschah, erfährt die Welt erst an dem Tag, an dem es geschieht (P116).
/// Gibt es zu einem Ziel noch kein Blatt, antwortet wie bisher der Platzhalter.
/// </summary>
public sealed partial class Fernthema : FernPlatzhalter, IFern
{
    public override int Version => 1;
    /// <summary>So viele Felder aller aufgeschlagenen Blätter bleiben im Speicher, zusammen rund 600 MB. Damit bleiben alle offen, denn ein Blatt aufzuschlagen dauert so lange wie die Tour darauf (FIX-9). ANNAHME</summary>
    private const int OffeneFelder = 1_700_000;
    private Blattregal _regal = null!; private Fernregeln? _regeln; private Wissensregeln? _wissen; private Wetter? _wetter; private readonly Dictionary<string, bool> _wetterDa = new(StringComparer.Ordinal);
    private readonly SortedDictionary<int, Fernfahrt> _fahrten = new(); private readonly SortedDictionary<string, Ferngegend> _gegenden = new(StringComparer.Ordinal); private long _uhr;
    private Fernregeln R => _regeln ??= new Fernregeln(K.Regeln.Daten["fern"]);

    protected override void Verbinde()
    {
        base.Verbinde(); _regal = Blattregal.Von(K.Kern); _koepfe = NeueAngaben<List<(int Route, int Male)>>("sah", l => Bergzustand.Zahlen(l.SelectMany(x => new[] { x.Route, x.Male })), n => Bergzustand.Paare(n.AsArray()).Select(x => (x.Item1, x.Item2)).ToList());
        Faellig("fern/rechnen", _ => RechneNeue()); Faellig("fern/weiter", v => Weiter((int)v.Zahl)); Auf<Gestorben>(m => _koepfe.Entferne(m.Wer));
    }

    // ---- Fragen --------------------------------------------------------------------------------------------------------------------------------------

    public override bool HatBlatt(string ziel) => _regal.KarteVon(ziel) is { } k && InDerWelt(ziel) && WetterDa(k);
    /// <summary>Die Karten, die es beim Start dieser Karriere gab, null in alten Spielständen, bis sie das nächste Mal gespeichert werden.</summary>
    private HashSet<string>? _welt;
    public bool InDerWelt(string ziel) => _welt is null || _regal.KarteVon(ziel) is not { } k || _welt.Contains(k);
    /// <summary>Zu manchen neuen Karten fehlt in daten/wetter.json noch die Gegend. Ohne Wetter kann dort niemand rechnen.</summary>
    private bool WetterDa(string karte) { if (_wetterDa.TryGetValue(karte, out bool da)) return da; _wetter ??= new Wetter(K.Regeln.Daten["wetter"], 0); return _wetterDa[karte] = _regal.Kopf(karte)!.Ziele.Any(z => _wetter.ZoneAmBerg(z) is not null); }

    private Ferngegend Gegend(string karte) { if (!_gegenden.TryGetValue(karte, out var g)) _gegenden[karte] = g = new Ferngegend(karte, new Bergzustand()); g.Zuletzt = ++_uhr; return g; }
    /// <summary>Nur zum Nachschlagen: Eine Karte, an der sich nichts geändert hat, kommt dadurch nicht in den Spielstand.</summary>
    private Etappenblatt Blatt(string karte) => Gegend(karte).Blatt(_regal);
    public IReadOnlyList<double> Hoehen(string ziel, string route) => Felder(ziel, route) is { Count: > 1 } f && Blatt(_regal.KarteVon(ziel)!) is var b ? f.Select(b.Hoehe).ToArray() : Array.Empty<double>();
    public IReadOnlyList<int> Felder(string ziel, string route) => HatBlatt(ziel) && Blatt(_regal.KarteVon(ziel)!).Route(route) is { Felder.Length: > 1 } r ? r.Felder : Array.Empty<int>();
    private Erstbegehung? Begangen(string karte, string route) => _gegenden.TryGetValue(karte, out var g) ? g.Zustand.Begangen.GetValueOrDefault(route) : null;

    /// <summary>Kannte man sie schon am 1. Januar 1963?</summary>
    private static bool VonFrueher(Route r) => Weltgeschichte.VonFrueher(r);

    public override IReadOnlyList<Fernroute> Routen(string ziel)
    {
        if (!HatBlatt(ziel)) return base.Routen(ziel); string karte = _regal.KarteVon(ziel)!; if (Gegend(karte).Liste.TryGetValue(ziel, out var fertig)) return fertig; var b = Blatt(karte); var l = new List<Fernroute>(); int linien = b.Routen.Length - b.Linien.Length; var schon = Gegend(karte).Zustand.Begangen;
        for (int i = 0; i < b.Routen.Length; i++)
        {
            var r = b.Routen[i]; if (r.Ziel != ziel || r.Felder.Length < 2 || r.GleichWie is not null || r.NurHinunter) continue; var linie = i >= linien ? b.Linien[i - linien] : null; bool frueher = linie is null && VonFrueher(r); schon.TryGetValue(r.Id, out var e); if (r.Versuch) continue;
            l.Add(new Fernroute(r.Id, e?.Name ?? (frueher ? r.Name : ""), frueher || e is not null, e?.Tag.Year ?? (frueher ? r.Jahr ?? 0 : 0), r.WertFels, r.WertEis, r.Hoehenmeter, linie?.Stunden ?? 0, linie?.InDerWand ?? false, linie?.Gefahr ?? 0, b.OhneGipfel(r.Id)));
        }
        Raeume(); return Gegend(karte).Liste[ziel] = l.OrderBy(r => !r.Bekannt).ToArray();
    }

    // ---- Rechnen -------------------------------------------------------------------------------------------------------------------------------------

    public override void Rechne(Fahrt f) => Rechne(f, null);
    public override void RechneBis(Fahrt f, DateOnly schluss) => Rechne(f, schluss);
    public override bool BrichAb(Fahrt f)
    {
        if (!_fahrten.TryGetValue(f.Nr, out var x)) return false; Fertig(x); var a = x.Aus!; Erfahre(x, a); _fahrten.Remove(f.Nr); KommHeim(x, a, f); return true;
    }

    private void Rechne(Fahrt f, DateOnly? schluss)
    {
        if (Karriereregeln.IstAbenteuer(f.Ziel)) { RechneAbenteuer(f, schluss); return; }
        if (!HatBlatt(f.Ziel) || Waehle(f) is not { } route) { if (schluss is null) base.Rechne(f); return; }
        string karte = _regal.KarteVon(f.Ziel)!; double gehtage = K.Zeit.Reise(f.Leiter, f.Ziel, K.Heute).Gehtage; int hin = (int)Math.Ceiling(gehtage) + (K.Expeditionen.Anmarsch(f.Nr)?.Ruhetage ?? 0) /* Ruhetage auf dem Hinweg gelten für alle */, zurueck = (int)Math.Ceiling(gehtage * R.RueckmarschMal); var ab = K.Heute.AddDays(hin); var bis = f.BergBis.AddDays(-zurueck);
        var b = Blatt(karte); var r = b.Route(route)!; bool gross = f.Art == Fahrtart.Expedition && f.Leute.Count >= R.ExpeditionLeute && b.Hoehe(r.Felder[^1]) >= R.ExpeditionAb && !b.EndetInDerWand(r.Felder[^1]);
        _fahrten[f.Nr] = Neu(f, karte, route, ab, bis < ab ? ab : bis, zurueck, gross, schluss);
        // Ob die Rechnung schon vorgemerkt ist, sagt nur die Merkliste. Wer auf die große Expedition wartet, ist auch unberechnet, und daraus darf niemand schließen, sie komme noch (WM-NACHFIX, 5E N1)
        if (!K.Vormerkliste.KommtHeute("fern/rechnen")) Merke(K.Heute, "fern/rechnen");
    }

    public int? TageNachPlan(Fahrt f)
    {
        if (f.Art != Fahrtart.Expedition || f.Leute.Count < R.ExpeditionLeute || !HatBlatt(f.Ziel) || f.Route.Length == 0) return null; string karte = _regal.KarteVon(f.Ziel)!; var b = Blatt(karte); if (b.Route(f.Route) is not { Felder.Length: > 1 } r || b.Hoehe(r.Felder[^1]) < R.ExpeditionAb || b.EndetInDerWand(r.Felder[^1])) return null;
        var x = Neu(f, karte, f.Route, f.BergAb, f.BergBis, 0, true, null); var g = Gegend(karte); return Lauf(x, true).Auf(g.Eigener(K, _regal, x.Ziel)).TageNachPlan();
    }
    private Fernfahrt Neu(Fahrt f, string karte, string route, DateOnly ab, DateOnly bis, int zurueck, bool gross, DateOnly? schluss)
    {
        var ohne = gross ? K.Expeditionen.WerOhneGeht(f.Leiter, f.Leute, f.Ziel) : Array.Empty<int>(); bool flaschen = gross && (K.Expeditionen.Von(f.Nr) is { } plan ? plan.Flaschen > 0 : ohne.Count < f.Leute.Count);
        var mit = gross ? K.Expeditionen.Mitlauf(f.Nr) : null;
        return new Fernfahrt { Dach = mit?.Dach ?? 0, Ausgemacht = mit?.Was, LeiterZuerst = mit is { } mi && K.Expeditionen.BestehtAufErsten(mi.Dach), HatTeam = gross && K.Expeditionen.TeamBei(f.Nr) > 0, Nr = f.Nr, Karte = karte, Route = route, Ziel = f.Ziel, Leiter = f.Leiter, Leute = f.Leute.ToArray(), Ab = ab, Bis = bis, Rueckweg = zurueck, Expedition = gross, Schluss = schluss, Stil = f.Stil, Krieg = K.Zeit.Sicherheit(f.Ziel, K.Heute) == Unsicherheit.Krieg, Flaschen = flaschen, Ohne = flaschen ? ohne.ToArray() : Array.Empty<int>(), Wetter = gross && K.Expeditionen.Wetterquelle(f.Nr) is var wq && wq == Welt.Wetterquelle.EigenerDienst ? wq : null, Gehoert = K.Expeditionen.GehoertWem(f.Nr), Versprochen = K.Expeditionen.MitGipfelplatz(f).Order().ToArray(), Koerper = Koerper(f.Leute), Geuebt = new(f.Leute.Select(w => (w, E: K.Leute.Eingeuebt(w, route))).Where(x => x.E.Geklettert).ToDictionary(x => x.w, x => x.E.Tage)), Gewicht = Zielwert.Fuer(K, f.Leute, f.Ziel, route) is var gw && gw.Max() > Zielgewicht.Normal ? gw : null };
    }

    /// <summary>Wie es ihnen heute geht, nur wer nicht ganz gesund, jung und in Form ist.</summary>
    private SortedDictionary<int, JsonObject> Koerper(IEnumerable<int> leute) { var l = new SortedDictionary<int, JsonObject>(); foreach (int w in leute) if (K.Bestand.Lebt(w) && K.Leute.KoerperAmBerg(w) is { } k && k.Speichern() is { Count: > 0 } o) l[w] = o; return l; }

    private void RechneNeue()
    {
        var neue = _fahrten.Values.Where(x => x.Aus is null && x.Rechnet is null).ToArray(); if (neue.Length == 0) return;
        foreach (var x in neue.OrderBy(x => x.Dach > 0)) if (x.Expedition && !WartetAufDach(x)) Beginne(x);
        // Was die Rechnung von der Welt wissen muss, wird vorher gefragt, danach fragt sie nichts mehr. Dann rechnet jede Karte für sich
        var arbeit = neue.Where(x => !x.Expedition).GroupBy(x => x.Karte).Select(g => (Gegend: Gegend(g.Key), Laeufe: g.Select(x => (Fahrt: x, Lauf: Lauf(x))).ToArray())).OrderByDescending(a => a.Laeufe.Length).ToArray();
        void Karte((Ferngegend Gegend, (Fernfahrt Fahrt, Fernlauf Lauf)[] Laeufe) a) { a.Gegend.HoleSeileNach(K, _regal); foreach (var (x, l) in a.Laeufe) x.Aus = l.Auf(a.Gegend.Kern(K, _regal, x.Ziel)).Tour(); }
        // Die allererste rechnet allein, sie baut die Regeln auf, die danach alle benutzen
        int ab = 0; if (!_warm && arbeit.Length > 0) { Karte(arbeit[0]); _warm = true; ab = 1; } if (arbeit.Length - ab == 1) Karte(arbeit[ab]); else if (arbeit.Length > ab) Parallel.ForEach(arbeit.Skip(ab), Karte);
        foreach (var x in neue) MerkeNaechstes(x); Raeume();
    }
    /// <summary>Ein Team auf fremder Genehmigung rechnet erst, wenn die große Expedition auch da ist, denn es benutzt ihre Lager und Seile (P235). Kommt sie nicht rechtzeitig, beginnt es allein.</summary>
    private bool WartetAufDach(Fernfahrt x) => x.Dach > 0 && x.Aus is null && x.Rechnet is null && !_fahrten.ContainsKey(x.Dach) && K.Fahrten.Finde(x.Dach) is { Stand: Fahrtstand.Geplant or Fahrtstand.Hinreise };
    /// <summary>Eine Expedition dauert Wochen und ist teurer. Sie rechnet auf ihrem eigenen Blatt nebenher und muss erst fertig sein, wenn sie im Basislager ankommt.</summary>
    private void Beginne(Fernfahrt x)
    {
        var g = Gegend(x.Karte); g.HoleSeileNach(K, _regal); var k = g.Eigener(K, _regal, x.Ziel); var lauf = Lauf(x, true).Auf(k); double gehtage = x.Ab.DayNumber - K.Heute.DayNumber; if (x.Dach > 0 && _fahrten.TryGetValue(x.Dach, out var h) && h.Karte == x.Karte) { var (aus, rechnet) = (h.Aus, h.Rechnet); if (aus is not null || rechnet is not null) lauf.Dach = () => aus ?? rechnet!.GetAwaiter().GetResult(); }
        x.Rechnet = Task.Run(() => lauf.Expedition(gehtage) ?? lauf.Tour()!);
    }
    private bool _warm;
    /// <summary>Beste Zeiten in Hundertstelstunden, je Nummer der Route.</summary>
    private readonly SortedDictionary<int, int> _bestzeit = new();
    public override double Bestzeit(string route) => _nummer.TryGetValue(route, out int nr) && _bestzeit.TryGetValue(nr, out int h) ? h / 100.0 : 0;
    public override void MerkeZeit(string route, double stunden) { if (route.Length == 0 || stunden <= 0) return; if (!_nummer.TryGetValue(route, out int nr)) { nr = _nummer[route] = _namen.Count; _namen.Add(route); } int h = Math.Max(1, (int)Math.Round(stunden * 100)); if (!_bestzeit.TryGetValue(nr, out int alt) || h < alt) _bestzeit[nr] = h; }
    private Fernlauf Lauf(Fernfahrt x, bool kopien = false)
    {
        var leute = x.Leute.Select(n => kopien ? K.Bestand[n].Kletterer.Kopie() : K.Bestand[n].Kletterer).ToArray(); var paare = new List<(int, int, double, double)>(); foreach (int a in x.Leute) foreach (int b in x.Leute) if (a != b) paare.Add((a, b, K.Beziehungen.Vertrauen(a, b), K.Beziehungen.Sympathie(a, b)));
        int nr = Nummer(x.Route); var kennt = x.Leute.Where(w => _koepfe.Finde(w) is { } l && l.Any(r => r.Route == nr)).ToHashSet(); return new Fernlauf(x, leute, R, K.Saat, paare, kennt.Contains);
    }
    private void Raeume()
    {
        long felder = 0; foreach (var g in _gegenden.Values) felder += g.Felder; if (felder <= OffeneFelder) return;
        foreach (var g in _gegenden.Values.Where(g => g.Felder > 0).OrderBy(g => g.Zuletzt).ToArray()) { if (felder <= OffeneFelder * .9) return; felder -= g.Felder; g.Schliesse(); }
    }

    // ---- Was die Welt wann erfährt -------------------------------------------------------------------------------------------------------------------

    private void MerkeNaechstes(Fernfahrt x)
    {
        if (x.Aus is not { } a) { Merke(x.Ab > K.Heute ? x.Ab : K.Heute.AddDays(1), "fern/weiter", 0, x.Nr); return; }
        var tag = x.Bekannt < a.Ereignisse.Count ? a.Ereignisse[x.Bekannt].Tag : x.Daheim; if (tag > x.Daheim) tag = x.Daheim; if (a.Geschafft && a.Gipfeltag is { } g && g > K.Heute && g < tag) tag = g; Merke(tag < K.Heute ? K.Heute : tag, "fern/weiter", 0, x.Nr);
    }

    private void Weiter(int nr)
    {
        if (!_fahrten.TryGetValue(nr, out var x)) return; if (K.Fahrten.Finde(nr) is not { Stand: Fahrtstand.AmBerg } f) { _fahrten.Remove(nr); return; }
        if (x.AufKarte) return; Fertig(x); var a = x.Aus!; Erfahre(x, a);
        if (K.Heute < x.Daheim || x.Bekannt < a.Ereignisse.Count) { MerkeNaechstes(x); return; }
        _fahrten.Remove(nr); KommHeim(x, a, f);
    }

    private void Fertig(Fernfahrt x) { if (x.Aus is not null) return; if (x.Rechnet is null) Beginne(x); x.Aus = x.Rechnet!.GetAwaiter().GetResult(); x.Rechnet = null; }
    /// <summary>Was bis heute geschah, kommt in die Welt.</summary>
    private void Erfahre(Fernfahrt x, Fernausgang a)
    {
        if (!x.Abenteuer && a.Geschafft && a.Gipfeltag is { } g && g <= K.Heute) Eroeffne(x, a, g);
        while (x.Bekannt < a.Ereignisse.Count && a.Ereignisse[x.Bekannt] is var e && e.Tag <= K.Heute)
        {
            x.Bekannt++; if (e.Art != Fernart.Verletzt) { K.Leute.Stirbt(e.Wer, e.Art == Fernart.Tot || AndereDort(x, e.Tag) ? Todesart.AmBerg : Todesart.Verschollen, x.Ziel, (Todesursache)e.Zahl, e.Tag); continue; } if (!K.Bestand.Lebt(e.Wer)) continue;
            int stufe = e.Zahl % 10; Melde(new AmBergVerletzt(e.Wer, (Zustandsart)(e.Zahl / 10), (Stufe)stufe, e.Tage)); if (stufe >= (int)Stufe.Mittel) K.Leute.Verletze(e.Wer, e.Tag.AddDays(e.Tage), stufe);
        }
    }

    /// <summary>Ist an diesem Tag noch ein anderes Team aus der Welt an dem Berg? Dann bleibt niemand unbemerkt (P308).</summary>
    private bool AndereDort(Fernfahrt x, DateOnly tag) => _fahrten.Values.Any(y => y.Nr != x.Nr && y.Ziel == x.Ziel && y.Ab <= tag);

    private void KommHeim(Fernfahrt x, Fernausgang a, Fahrt f)
    {
        if (x.Abenteuer) { K.Kern.KameleVerkaufen(a.Kamele, x.Leute); K.Kern.EssenAbrechnen(x.Ziel, a.EssenMehr, x.Leute); } if (a.Zelt) K.Geld.ZahlenZelt(f); if (x.Dach > 0 && a.Wort > 0) K.Expeditionen.MitlaufErgebnis(f.Nr, a.Wort == 1, a.Wort == 2, false);
        if (a.Lager is not null) { var z = Gegend(x.Karte).Zustand; z.Lager = Bergzustand.LagerPlus(z.Lager, a.Lager, Wetter.TagNr(K.Heute) - R.SeileTage); }
        if (a.Haken is not null || a.Seile is not null) { var g = Gegend(x.Karte); g.Sichere(); g.Zustand.Haken = Bergzustand.HakenPlus(g.Zustand.Haken, a.Haken); g.Zustand.Seile = Bergzustand.SeilePlus(g.Zustand.Seile, a.Seile, Wetter.TagNr(K.Heute) - R.SeileTage); g.Neu(); }
        foreach (var (wer, was) in a.Gelernt) if (was.Length > 0 && K.Bestand.Lebt(wer)) Melde(new AmBergGelernt(wer, was));
        foreach (var (wer, zu, v, s) in a.Folgen) if (K.Bestand.Lebt(wer) && K.Bestand.Lebt(zu)) K.Beziehungen.Aendere(wer, zu, v, s);
        foreach (var (kosten, fuer) in a.Rettung) K.Zeit.Gerettet(f, fuer, kosten); K.Zeit.Anlaesse(f, a.Anlaesse); K.Zeit.Lawinen(f, a.Lawinen);
        if (!x.Abenteuer) foreach (int w in a.SahAlles) if (K.Bestand.Lebt(w)) Sah(w, x.Route); Melde(new FerneTourVorbei(f, a.Hoechster, a.Stunden, a.Versuche, x.Expedition, a.Hochtraegertote, a.Stil));
        bool neu = !x.Abenteuer && a.Geschafft && Begangen(x.Karte, x.Route) is { } e && e.Tag == a.Gipfeltag && e.Leute.Any(a.Durch.Contains); K.Zeit.BeendeBerg(f, new Bergergebnis(a.Oben.Where(f.Leute.Contains).ToArray(), a.Oben.Length > 0 || a.Geschafft ? a.Gipfeltag : null, x.Route, neu, a.Flaschen) { Ohne = a.Ohne });
    }

    // ---- Neue Routen (P222, P345) --------------------------------------------------------------------------------------------------------------------

    /// <summary>Hat sie noch niemand geklettert, gehört sie ihnen. Kommt keiner von ihnen lebend herunter, erfährt es niemand. ANNAHME</summary>
    private void Eroeffne(Fernfahrt x, Fernausgang a, DateOnly tag)
    {
        var g = Gegend(x.Karte); if (g.Zustand.Begangen.ContainsKey(x.Route) || g.Blatt(_regal).Route(x.Route) is not { } r || r.Vor1963 is true || r.Jahr < Startregeln.ErstesJahr || VonFrueher(r)) return;
        if (a.Durch.All(w => a.Ereignisse.Any(e => e.Wer == w && e.Art != Fernart.Verletzt))) return; TrageEin(g, x.Route, x.Ziel, NameFuer(g, x.Ziel, x.Route, Routen(x.Ziel).FirstOrDefault(y => y.Id == x.Route), a.Durch, x.Leiter, a.Ereignisse.Where(e => e.Art == Fernart.Tot).Select(e => e.Wer)), tag, a.Durch);
    }
    private void TrageEin(Ferngegend g, string route, string ziel, string name, DateOnly tag, int[] leute)
    {
        // Das offene Blatt weiß noch nichts von dieser Route. Bliebe es liegen, ginge die Welt nach dem Laden anders weiter (RED3-C, A1)
        g.Schliesse(); g.Liste.Remove(ziel); g.Zustand.Begangen[route] = new Erstbegehung(route, ziel, name, tag, leute, string.Join(", ", leute.Take(4).Select(w => K.Bestand.Finde(w)?.Name ?? ""))); Melde(new RouteEroeffnet(ziel, route, name, leute, tag));
    }
    /// <summary>Wie sie heißt, sagt dasselbe Namenssystem wie beim Spieler (<see cref="Linien.Routennamen"/>). Ist jeder Name am Berg schon weg, bekommt er eine Nummer.</summary>
    private string NameFuer(Ferngegend g, string ziel, string route, Fernroute? r, int[] leute, int leiter, IEnumerable<int> tote)
    {
        string Nach(int w) => K.Bestand[w].Kletterer.Nachname is { Length: > 0 } n ? n : K.Bestand[w].Kletterer.Vorname; int erster = leute.Contains(leiter) ? leiter : leute[0]; var ich = K.Bestand[erster].Kletterer; var da = g.Zustand.Begangen.Values.Where(b => b.Ziel == ziel).Select(b => b.Name).Concat(g.Blatt(_regal).Routen.Where(x => x.Ziel == ziel).Select(x => x.Name)).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var x = new Linien.Namenslage(ich.Land, K.Heute.Year, SeiteVon(ziel, route), r is { InDerWand: true } ? "wand" : "route", ich.Schwerpunkt == Schwerpunkt.FelsBigWall && r is { InDerWand: true }, Nach(erster), leute.Where(w => w != erster).Select(Nach).ToArray(), tote.Where(w => w != erster).Select(Nach).ToArray(), "", Eigenschaften: ich.Eigenschaften.Select(e => K.Kern.Eigenschaften[e].Code).ToHashSet());
        if (Linien.Routennamen.Vorschlaege(x, (long)(Fest("routenname/" + route, erster, K.Heute) * 1e9), 1, da.Contains) is { Count: > 0 } l) return l[0];
        string name = Nach(erster); for (int i = 2; ; i++) if (K.Kern.Texte.HoleIn(true, "karriere_fern.route_nummer", ("name", name), ("nummer", i)) is var n && !da.Contains(n)) return n;
    }

    /// <summary>Steht im Plan keine Route, die es hier gibt, nehmen sie eine bekannte, die gut zu ihnen passt. ANNAHME, das richtige Aussuchen macht das Thema Planung (P219, P220).</summary>
    private string? Waehle(Fahrt f)
    {
        var alle = Routen(f.Ziel); if (f.Route.Length > 0 && alle.Any(r => r.Id == f.Route)) return f.Route; var bekannt = alle.Where(r => r.Bekannt).ToArray(); if (bekannt.Length == 0) bekannt = alle.Where(r => !r.InDerWand).ToArray(); if (bekannt.Length == 0) return null;
        double Mitte(Faehigkeit x) { var l = f.Leute.Select(w => K.Leute.Koennen(w, x)).ToArray(); return (l.Max() + l.Min()) / 2; } double fels = Mitte(Faehigkeit.Fels), eis = Mitte(Faehigkeit.Eis); double Luft(Fernroute r) => Math.Min(fels - r.Fels, eis - r.Eis); var geht = bekannt.Where(r => Luft(r) >= R.Reserve).ToArray(); if (geht.Length == 0) return bekannt.MaxBy(Luft)!.Id;
        var gewicht = geht.Select(r => 1 / (1 + Luft(r))).ToArray(); double wurf = Fest("route", f.Nr, K.Heute) * gewicht.Sum(); for (int i = 0; i < geht.Length; i++) if ((wurf -= gewicht[i]) < 0) return geht[i].Id; return geht[^1].Id;
    }

    // ---- Spielstand ----------------------------------------------------------------------------------------------------------------------------------

    protected override void Schreibe(JsonObject teil)
    {
        teil["fahrten"] = new JsonArray(_fahrten.Values.Select(x => (JsonNode?)x.Speichern()).ToArray()); var o = new JsonObject(); foreach (var g in _gegenden.Values) { g.Sichere(); if (!g.Zustand.Leer) o[g.Karte] = g.Zustand.Speichern(); } teil["berge"] = o; teil["welt"] = new JsonArray((_welt ?? _regal.Karten.Select(x => x.Ordner)).Order(StringComparer.Ordinal).Select(x => (JsonNode?)x).ToArray()); if (_bestzeit.Count > 0) teil["bestzeit"] = Bergzustand.Zahlen(_bestzeit.SelectMany(b => new[] { b.Key, b.Value })); if (_namen.Count > 0) teil["namen"] = new JsonArray(_namen.Select(n => (JsonNode?)n).ToArray());
    }
    protected override void Lies(JsonObject teil)
    {
        _welt = teil["welt"]?.AsArray().Select(x => x!.GetValue<string>()).ToHashSet(StringComparer.Ordinal); _fahrten.Clear(); foreach (var n in teil["fahrten"]!.AsArray()) { var x = Fernfahrt.Laden(n!.AsObject()); _fahrten[x.Nr] = x; } _gegenden.Clear(); foreach (var (karte, z) in teil["berge"]!.AsObject()) _gegenden[karte] = new Ferngegend(karte, Bergzustand.Laden(z!.AsObject()));
        _bestzeit.Clear(); if (teil["bestzeit"] is JsonArray bz) foreach (var (nr, h) in Bergzustand.Paare(bz)) _bestzeit[nr] = h;
        _namen.Clear(); _nummer.Clear(); foreach (var n in teil["namen"]?.AsArray() ?? new JsonArray()) { _nummer[n!.GetValue<string>()] = _namen.Count; _namen.Add(n.GetValue<string>()); }
    }
    /// <summary>Ein Spielstand von vor den Etappenblättern: Fahrten, die der Platzhalter angefangen hat, fangen am Fuß des Bergs noch einmal an.</summary>
    protected override void Nachtragen() { foreach (var f in K.Fahrten.Alle.Where(f => f.Stand == Fahrtstand.AmBerg && f != K.SpielerAmBerg).ToArray()) Rechne(f); }
}
