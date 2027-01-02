using System.Text.Json.Nodes;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Leiten;

namespace MountainMaster.Kern.Karriere.Beziehungen;

/// <summary>
/// Thema 3, Beziehungen (WM2.1, WM2.2, WM5.5, WM5.6, WM4.5): wer wem vertraut und wen mag, Freunde und Rivalen, Familie, Mentor und was man sich erzählt.
/// Am Berg rechnet der Kern dort, nach jeder Tour kommt das Ergebnis hierher (P130). Hier ist, was alle Teile brauchen, der Rest steht in eigenen Dateien.
/// Niemand geht ständig alle durch: Es ändert sich etwas nach einer Tour, am Geburtstag oder an einem vorgemerkten Tag. Ärger vergeht von selbst, das wird beim Nachschauen gerechnet.
/// </summary>
public sealed partial class Beziehungsthema : Thema, IBeziehungen
{
    public override string Kennung => "beziehungen";
    public override int Version => 1;

    private Beziehungsdaten D = null!;
    private Leute.Leuteregeln Leuteregeln => _leuteregeln ??= Leute.Leuteregeln.Von(K.Regeln, K.Kern.Anlage);
    private Leute.Leuteregeln? _leuteregeln;
    private Angaben<Adressbuch> _kennt = null!;
    private Angaben<Niederlagen> _verlor = null!;
    private Angaben<Rufstand> _ruf = null!;
    private readonly Dictionary<(int A, int B), Paar> _paare = new();
    private int Tag => K.Heute.DayNumber;

    protected override void Verbinde()
    {
        D = Beziehungsdaten.Von(K.Regeln, K.Kern.Anlage);
        _kennt = NeueAngaben("kennt", (Adressbuch b) => b.Schreibe(), Adressbuch.Lies);
        _verlor = NeueAngaben("verlor", (Niederlagen n) => n.Schreibe(), Niederlagen.Lies);
        _ruf = NeueAngaben("ruf", (Rufstand r) => r.Schreibe(), Rufstand.Lies);
        VerbindeLawine();
        // Erst am Tag danach, denn heute fragen die anderen Themen noch nach ihm
        Auf<Gestorben>(m => { VomOrt(m.Wer, Wer(m.Wer).Heimat); _camper.Remove(m.Wer); Merke(K.Heute.AddDays(1), "beziehungen/vergessen", m.Wer, 0, "", true); });
        Auf<Umgezogen>(m => { VomOrt(m.Wer, m.Von); ZumOrt(m.Wer); });
        Faellig("beziehungen/vergessen", v => Vergiss(v.Wer));
        Auf<KindKlettert>(m => { SindVerwandt(m.Wer, m.Elternteil); foreach (int e in K.Leute.Eltern(m.Wer)) SindVerwandt(m.Wer, e); });
        VerbindeTouren();
        VerbindeKennen();
        VerbindeStreit();
        VerbindePrivatleben();
        VerbindeMentor();
        VerbindeTricks(); VerbindeBekannte(); VerbindeBeben();
    }

    protected override void NeueWelt() => Paare1963();

    protected override void Kommt(Mensch p) { ZumOrt(p.Nummer); KommtPrivat(p); }

    public bool FaengtPrivatNeuAn(int wer) => _leben.Finde(wer) is { Partner: 0 } l && (l.Stand is Familienstand.Zusammen or Familienstand.Verheiratet || l.Kinder.Count > 0);

    /// <summary>Beim Spieler steht nichts fest (P198). Was der alte mit seinem Partner erlebt hat und in seinem Tagebuch steht, geht den neuen nichts an.</summary>
    protected override void SpielerWechselt(int alt, bool kannteWelt)
    {
        Z = new Zweisam(); _tagebuch.Clear(); _fragtWieder = 0; _wieder.Clear(); _wiederAb = 0; _lawinen.Clear();
        // Mit einem Kletterer aus der Welt ist er wirklich zusammen, das bleibt. Ein Partner, der nur ein Name war, und alles, was noch kommen sollte, fällt weg
        if (kannteWelt) { var l = _leben[K.Spieler]; K.Vormerkliste.Streiche(l.Vormerkung); if (l.Partner == 0) { _leben[K.Spieler] = new Leben(); K.Geld.SetzeUnterhalt(K.Spieler, 0, K.Heute); K.Leute.VergissKinder(K.Spieler); } else { (l.Vormerkung, l.WirdZusammen, l.WirdHeiraten, l.WirdGetrennt, l.WirdNeu) = (0, 0, 0, 0, 0); Z.WohntSeit = l.WohntMit ? l.Seit : 0; Z.Ruhig = D.RuhigBis(Zuege(l.Partner)); MerkeLeben(K.Spieler, l); } }
        foreach (string s in new[] { "beziehungen/tag", "beziehungen/urlaub", "beziehungen/versprochen", "beziehungen/daheim", "beziehungen/reise_bald", "beziehungen/termin", "beziehungen/pause", "beziehungen/durchhalten", "beziehungen/zeltplatz", "beziehungen/beben_nachricht" }) K.Vormerkliste.StreicheAlle(s); MerkeSpielertag();
    }

    protected override void Schreibe(JsonObject teil)
    {
        teil["paare"] = new JsonArray(_paare.OrderBy(p => p.Key.A).ThenBy(p => p.Key.B).Select(p => (JsonNode?)p.Value.Schreibe(p.Key.A, p.Key.B)).ToArray());
        if (_start.Count > 0 && _startTag == Tag) teil["von_frueher"] = new JsonArray(_start.Order().SelectMany(x => new JsonNode?[] { x.A, x.B }).ToArray());
        if (_folgen.Count > 0) teil["folgen"] = new JsonArray(_folgen.SelectMany(x => new JsonNode?[] { x.Fahrt, x.Wer, x.Zu, x.V, x.S }).ToArray());
        if (_liessZurueck.Count > 0) teil["liess_zurueck"] = new JsonArray(_liessZurueck.SelectMany(x => new JsonNode?[] { x.Fahrt, x.Von }).ToArray());
        if (_gelerntAm == Tag && _gelernt.Count > 0) teil["gelernt"] = new JsonArray(_gelernt.OrderBy(x => x.Key).Select(x => (JsonNode?)new JsonArray(x.Value.Select(l => (JsonNode?)(int)l.Faehigkeit).Prepend(x.Key).ToArray())).ToArray());
        if (_camper.Count > 0) teil["camper"] = new JsonArray(_camper.Select(x => (JsonNode?)x).ToArray());
        if (_gehoert.Count > 0) teil["gehoert"] = new JsonArray(_gehoert.Select(x => x.Schreibe()).ToArray());
        SchreibeTagebuch(teil); SchreibeLawine(teil);
        SchreibePrivat(teil); if (_wieder.Count > 0) teil["wieder"] = new JsonArray(_wieder.Prepend(_wiederAb).Select(x => (JsonNode?)x).ToArray());
    }

    protected override void Lies(JsonObject teil)
    {
        foreach (var n in teil["paare"]?.AsArray() ?? new JsonArray()) { var (a, b, p) = Paar.Lies(n!); _paare[(a, b)] = p; }
        if (teil["von_frueher"] is JsonArray vf) { _startTag = Tag; foreach (var x in vf.Chunk(2)) _start.Add((x[0]!.GetValue<int>(), x[1]!.GetValue<int>())); }
        foreach (var x in (teil["folgen"]?.AsArray() ?? new JsonArray()).Chunk(5)) _folgen.Add((x[0]!.GetValue<int>(), x[1]!.GetValue<int>(), x[2]!.GetValue<int>(), x[3]!.GetValue<double>(), x[4]!.GetValue<double>()));
        foreach (var x in (teil["liess_zurueck"]?.AsArray() ?? new JsonArray()).Chunk(2)) _liessZurueck.Add((x[0]!.GetValue<int>(), x[1]!.GetValue<int>()));
        foreach (var x in teil["gelernt"]?.AsArray() ?? new JsonArray()) { _gelerntAm = Tag; var z = x!.AsArray().Select(y => y!.GetValue<int>()).ToArray(); _gelernt[z[0]] = z.Skip(1).Select(f => new Fern.Lernstoff((Faehigkeit)f, 0, 0)).ToArray(); }
        foreach (var x in teil["gehoert"]?.AsArray() ?? new JsonArray()) _gehoert.Add(Gehoert.Lies(x!.AsArray()));
        foreach (var x in teil["camper"]?.AsArray() ?? new JsonArray()) _camper.Add(x!.GetValue<int>());
        foreach (var p in K.Bestand.Lebende) ZumOrt(p.Nummer);
        LiesLawine(teil); LiesTagebuch(teil);
        LiesPrivat(teil); if (teil["wieder"] is JsonArray wi) { _wiederAb = wi[0]!.GetValue<int>(); foreach (var x in wi.Skip(1)) _wieder.Add(x!.GetValue<int>()); }
    }

    // ---- Wer jemand ist ----------------------------------------------------------------------------------------------------------------------

    private UInt128 Zuege(int wer) => Beziehungsdaten.Zuege(Wer(wer));
    private Wesen Wesen(int wer) => D.WesenVon(Wer(wer));
    private Kletterer Wer(int nr) => K.Bestand[nr].Kletterer;
    private bool Lebt(int nr) => K.Bestand.Lebt(nr);
    private bool IstSpieler(int nr) => nr == K.Spieler && nr != 0;

    private static (int, int) Zwei(int a, int b) => a < b ? (a, b) : (b, a);
    private Paar? FindePaar(int a, int b) => _paare.GetValueOrDefault(Zwei(a, b));
    private Paar NimmPaar(int a, int b) { var z = Zwei(a, b); return _paare.TryGetValue(z, out var p) ? p : _paare[z] = new Paar(); }

    // ---- Was einer vom anderen hält ----------------------------------------------------------------------------------------------------------

    private Kontakt? Suche(int wer, int zu) => _kennt.Finde(wer)?.Finde(zu);

    /// <summary>Unter 50 steigt Sympathie von selbst wieder, der Abstand halbiert sich jedes Jahr (P130). Beim eigenen Partner nicht (P255).</summary>
    private double Heute(int wer, Kontakt k)
    {
        double ziel = D.Berg.Grundwert - k.Immer;
        return k.Sympathie >= ziel || k.Am >= Tag || Liiert(wer, k.Wer) ? k.Sympathie : Math.Round(ziel - (ziel - k.Sympathie) * D.Berg.Bleibt(Wesen(wer), Tag - k.Am), 2);
    }

    public double Vertrauen(int wer, int zu) => Suche(wer, zu)?.Vertrauen ?? AmAnfang(wer, zu);
    public double Sympathie(int wer, int zu) => Suche(wer, zu) is { } k ? Heute(wer, k) : D.Berg.Grundwert;
    public bool Kennt(int wer, int zu) => Suche(wer, zu) is not null;
    public IReadOnlyList<int> Bekannte(int wer) => _kennt.Finde(wer) is { } b ? b.Leute.Where(k => Lebt(k.Wer)).Select(k => k.Wer).ToArray() : Array.Empty<int>();

    /// <summary>So viel vertraut er einem Fremden: je nach Charakter, und wenn er etwas über ihn gehört hat, nach dessen Ruf (P130, P297).</summary>
    private double AmAnfang(int wer, int zu)
    {
        if (K.Bestand.Finde(wer) is null) return D.Berg.Grundwert;
        double v = D.Berg.Fremden(Wesen(wer));
        return Ruf(zu) is var ruf && ruf != Partnerruf.Keiner && KenntRuf(wer, zu) ? Math.Clamp(v + Rufwert(ruf) - D.Berg.Grundwert, 0, 100) : v;
    }

    public void LerntKennen(int a, int b, Kennenlernort wo)
    {
        if (a == b || Kennt(a, b) && Kennt(b, a) || K.Bestand.Finde(a) is null || K.Bestand.Finde(b) is null) return;
        Trage(a, b); Trage(b, a);
        if (wo == Kennenlernort.VonFrueher) MerkeStart(a, b);
        SchreibeKennenlernen(a, b, wo);
        Melde(new Kennengelernt(a, b, wo));
    }

    private Kontakt Trage(int wer, int zu)
    {
        if (_kennt.Finde(wer) is not { } b) _kennt[wer] = b = new();
        if (b.Finde(zu) is { } da) return da;
        double v = AmAnfang(wer, zu);
        if (b.Leute.Count >= (IstSpieler(wer) ? D.Hoechstens.Spieler : D.Hoechstens.Andere)) MachePlatz(wer, b);
        var k = b.Nimm(zu); (k.Vertrauen, k.Sympathie, k.Am) = (v, D.Berg.Grundwert, Tag);
        return k;
    }

    /// <summary>Der flüchtigste Bekannte fällt heraus, auf beiden Seiten. Wer mit jemandem auf Tour war, verwandt oder befreundet ist, bleibt immer.</summary>
    private void MachePlatz(int wer, Adressbuch b)
    {
        Kontakt? weg = null; double wenig = double.MaxValue;
        foreach (var k in b.Leute)
        {
            if (IstSpieler(k.Wer) || Gebunden(wer, k.Wer) || FindePaar(wer, k.Wer) is { } p && (p.Familie || p.Touren > 0 && p.Stufe > Freundschaft.Bekannter)) continue;
            double wert = Math.Abs(k.Vertrauen - 50) + Math.Abs(Heute(wer, k) - 50) + (FindePaar(wer, k.Wer) is { } q ? 10 * q.Touren : 0);
            if (wert < wenig) (weg, wenig) = (k, wert);
        }
        if (weg is null) return;
        b.Vergiss(weg.Wer); _kennt.Finde(weg.Wer)?.Vergiss(wer); _paare.Remove(Zwei(wer, weg.Wer));
    }

    /// <summary>Er lebt nicht mehr, und alle anderen Themen haben ihre Fragen gestellt.</summary>
    private void Vergiss(int wer)
    {
        if (_kennt.Finde(wer) is { } b) foreach (var k in b.Leute) { _kennt.Finde(k.Wer)?.Vergiss(wer); _paare.Remove(Zwei(wer, k.Wer)); }
        _kennt.Entferne(wer); _verlor.Entferne(wer); _ruf.Entferne(wer); _taten.Entferne(wer);
        VergissPrivat(wer);
    }

    /// <summary>Ändert, was er vom anderen hält. Vertrauen liegt höchstens 30 über der Sympathie.</summary>
    private void Wirkt(int wer, int zu, double vertrauen, double sympathie, double bleibt = 0)
    {
        if (wer == zu || !Lebt(wer) || K.Bestand.Finde(zu) is null) return;
        var k = Trage(wer, zu);
        double alt = Heute(wer, k), s = Math.Round(Math.Clamp(alt + sympathie, 0, 100), 2);
        k.Immer = Math.Round(k.Immer + Math.Max(0, alt - s) * bleibt, 2);
        (k.Vertrauen, k.Sympathie, k.Am) = (Math.Round(D.Berg.Gedeckelt(k.Vertrauen + vertrauen, s), 2), s, Tag);
        if (alt >= D.ZerstrittenUnter && s < D.ZerstrittenUnter) { SchreibeStreit(wer, zu); Melde(new Zerstritten(wer, zu)); }
    }

    public void Aendere(int wer, int zu, double vertrauen, double sympathie)
    {
        if (wer == zu || K.Bestand.Finde(wer) is null || K.Bestand.Finde(zu) is null) return;
        bool start = IstStart(wer, zu);
        var f = start ? null : K.Fahrten.Laufende(wer) is { } x && x.Leute.Contains(zu) ? x : null;
        // Ist durch ihn ein Freund oder Verwandter gestorben, bleibt die Hälfte für immer (P130). So viel verliert nur, wem man daran die Schuld gibt
        bool tot = f is not null && sympathie < 0 && vertrauen <= D.Berg.Werte(Folgeart.SchlechtGefuehrtTot).Vertrauen * D.Berg.DabeiMal && f.Leute.Any(w => !Lebt(w) && StandNahe(wer, w));
        Wirkt(wer, zu, vertrauen, sympathie, tot ? D.Berg.NachTodBleibt : 0);
        if (start) { ZumStart(wer, zu); return; }
        if (sympathie > 0) NimmPaar(wer, zu).Halbe += Math.Max(1, (int)Math.Round(sympathie / D.JeGutemAnlass));
        if (f is not null) MerkeFolge(f, wer, zu, vertrauen, sympathie); else Pruefe(wer, zu);
    }

    private void Aendere(int wer, int zu, Folgeart was, double mal = 1)
    {
        var (v, s, denkt) = D.Berg.Werte(was);
        if (denkt != Beziehungsregeln.Denkt.Zu) Aendere(wer, zu, v * mal * D.Berg.Mal(was, Wesen(wer)), s * mal * D.Berg.Mal(was, Wesen(wer)));
        if (denkt != Beziehungsregeln.Denkt.Wer) Aendere(zu, wer, v * mal * D.Berg.Mal(was, Wesen(zu)), s * mal * D.Berg.Mal(was, Wesen(zu)));
    }

    // ---- Freund, enger Freund, bester Freund (P130) ----------------------------------------------------------------------------------------------

    /// <summary>Schaut nach, ob sich ihre Freundschaft geändert hat.</summary>
    private void Pruefe(int a, int b)
    {
        if (FindePaar(a, b) is not { } p) return;
        double v = (Vertrauen(a, b) + Vertrauen(b, a)) / 2, s = (Sympathie(a, b) + Sympathie(b, a)) / 2;
        var alt = p.Stufe; var neu = Freundschaft.Bekannter;
        for (int i = D.Stufen.Length - 1; i >= 0 && neu == Freundschaft.Bekannter; i--)
        {
            var r = D.Stufen[i]; var stufe = (Freundschaft)(i + 2);
            bool bleibt = alt >= stufe && v >= r.EndetV && s >= r.EndetS;
            bool wird = v >= r.Vertrauen && s >= r.Sympathie && p.Erlebt >= r.Erlebt && p.Touren >= r.Projekte && p.Gute >= r.Gute && p.Letzte - p.Erste >= r.Jahre * 365;
            if (bleibt || wird) neu = stufe;
        }
        if (neu == alt) return;
        p.Stufe = neu;
        SchreibeFreundschaft(a, b, alt, neu);
        Melde(new FreundschaftGeaendert(a, b, alt, neu));
        if (alt >= Freundschaft.Freund && neu == Freundschaft.Bekannter) Melde(new Zerstritten(a, b));
    }

    public Verhaeltnis WieStehen(int wer, int zu)
    {
        var p = FindePaar(wer, zu);
        bool seil = p is not null && p.AmSeil >= D.Seilpartner.Touren && p.Touren >= D.Seilpartner.Projekte || K.Kern.Seilpartner.Fest(wer, zu);
        return new(!Kennt(wer, zu) ? Freundschaft.Fremd : p?.Stufe ?? Freundschaft.Bekannter, p?.Familie ?? false, seil, p is not null && p.Touren >= D.Teamkollege.Projekte && p.Letzte - p.Erste >= D.Teamkollege.Jahre * 365,
            IstRivale(wer, zu), Liiert(wer, zu), IstMentor(zu, wer), IstMentor(wer, zu), p?.Touren ?? 0);
    }

    public IReadOnlyList<int> Freunde(int wer, Freundschaft ab = Freundschaft.Freund) =>
        _kennt.Finde(wer) is { } b ? b.Leute.Where(k => Lebt(k.Wer) && (ab <= Freundschaft.Bekannter || Stufe(wer, k.Wer) >= ab)).Select(k => k.Wer).ToArray() : Array.Empty<int>();
    private Freundschaft Stufe(int a, int b) => FindePaar(a, b)?.Stufe ?? (Kennt(a, b) ? Freundschaft.Bekannter : Freundschaft.Fremd);
    /// <summary>Enge Freunde, Familie und der Partner reagieren auch auf das, was sie nur hören (P130).</summary>
    /// <summary>War der Tote für ihn ein Freund, sein Partner oder ein Verwandter?</summary>
    private bool StandNahe(int wer, int toter) => wer != toter && (Nahe(wer, toter) || K.Leute.Eltern(wer).Contains(toter) || K.Leute.Eltern(toter).Contains(wer) || FindePaar(wer, toter) is { Stufe: >= Freundschaft.Freund } || _kennt.Finde(wer)?.Leute.Any(k => k.Wer == toter && k.Sympathie >= D.Stufen[0].Sympathie) == true);
    private bool Nahe(int a, int b) => FindePaar(a, b) is { } p && (p.Familie || p.Stufe >= Freundschaft.EngerFreund) || Liiert(a, b);

    public void SindVerwandt(int a, int b) { if (a != b) NimmPaar(a, b).Familie = true; }

    // ---- Am Anfang (P203, P204) --------------------------------------------------------------------------------------------------------------------

    /// <summary>Wen jemand heute von früher mitbringt. Der wird nicht nach und nach zum Freund, sondern ist es schon.</summary>
    private readonly HashSet<(int A, int B)> _start = new();
    private int _startTag;
    private void MerkeStart(int a, int b) { if (_startTag != Tag) { _start.Clear(); _startTag = Tag; } _start.Add(Zwei(a, b)); }
    private bool IstStart(int a, int b) => _startTag == Tag && _start.Contains(Zwei(a, b));

    /// <summary>Jedes Paar bekommt genau die Mindestzahl an Erlebnissen für seine Stufe (P204).</summary>
    private void ZumStart(int a, int b)
    {
        if (!Kennt(a, b) || !Kennt(b, a)) return;
        double v = (Vertrauen(a, b) + Vertrauen(b, a)) / 2, s = (Sympathie(a, b) + Sympathie(b, a)) / 2;
        for (int i = D.Stufen.Length - 1; i >= 0; i--)
        {
            var r = D.Stufen[i];
            if (v < r.Vertrauen || s < r.Sympathie) continue;
            var p = NimmPaar(a, b);
            (p.Stufe, p.Touren, p.Halbe, p.Letzte, p.Erste) = ((Freundschaft)(i + 2), r.StartTouren, r.StartGute * 2, Tag, Tag - r.Jahre * 366);
            bool eng = p.Stufe >= Freundschaft.EngerFreund;
            if (eng) p.AmSeil = r.StartTouren;
            // Den Partner kennt man wie nach drei Touren, die Truppe wie nach einer, Bekannte gar nicht (P305)
            p.Kam = 0; for (int f = 0; f < Begriffe.AnzahlFaehigkeiten; f++) p.KommtVor(f, eng ? D.KenntZumStart.Partner : D.KenntZumStart.Truppe);
            return;
        }
    }

    /// <summary>Wer sich 1963 schon kennt (P203, P209).</summary>
    private void Paare1963()
    {
        var nr = new Dictionary<string, int>(StringComparer.Ordinal);
        foreach (var p in K.Bestand.Lebende) nr.TryAdd(p.Name, p.Nummer);
        foreach (var p in K.Regeln.Daten["beziehungen_1963"].GetProperty("paare").EnumerateArray())
        {
            if (!nr.TryGetValue(p.GetProperty("a").GetString()!, out int a) || !nr.TryGetValue(p.GetProperty("b").GetString()!, out int b)) continue;
            LerntKennen(a, b, Kennenlernort.VonFrueher);
            var ab = Beziehungsdaten.Zwei(p.GetProperty("a_zu_b")); var ba = Beziehungsdaten.Zwei(p.GetProperty("b_zu_a"));
            Setze(a, b, ab.V, ab.S); Setze(b, a, ba.V, ba.S);
            string was = p.GetProperty("was").GetString()!;
            if (was.Contains("Brüder", StringComparison.Ordinal) || was.Contains("Onkel", StringComparison.Ordinal) || was.Contains("Familie", StringComparison.Ordinal) || was.Contains("Cousin", StringComparison.Ordinal) || was.Contains("Vater", StringComparison.Ordinal)) SindVerwandt(a, b);
            if (was.Contains("Ehepaar", StringComparison.Ordinal)) _ehepaare.Add((a, b));
            if (was.Contains("Rivalen", StringComparison.Ordinal)) { Verlust(a, b, D.Rivale.Ab); Verlust(b, a, D.Rivale.Ab); }
            ZumStart(a, b);
            // ANNAHME: Wer 1963 beiderseits eng befreundet ist (Vertrauen und Sympathie ab 70, wie ein fester Partner nach P204), gilt gleich als fester Seilpartner
            if (Math.Min(Math.Min(ab.V, ab.S), Math.Min(ba.V, ba.S)) < Leuteregeln.Partner.V) continue;
            K.Kern.Seilpartner.BeginneFest(a, b); NimmPaar(a, b).AmSeil = Math.Max(NimmPaar(a, b).AmSeil, D.Seilpartner.Touren);
        }
    }
    private void Setze(int wer, int zu, double v, double s) { var k = Trage(wer, zu); (k.Vertrauen, k.Sympathie, k.Am) = (v, s, Tag); }

    public void ZeitZusammen(int wer, double tage) => K.Leute.Erholt(wer, tage);
}
