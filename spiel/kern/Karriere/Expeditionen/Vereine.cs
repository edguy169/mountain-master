using System.Globalization;
using System.Text.Json.Nodes;

namespace MountainMaster.Kern.Karriere.Expeditionen;

// Vereine, wer sie leitet und wie er sich schlägt (P147, P275 bis P277, P287)
public sealed partial class Expeditionsthema
{
    private sealed class Vereinsstand
    {
        public string Id = "", Ziel = "", Route = "", Weg = "", Erkundet = ""; public int Chef, Zweiter, Fahrt, Versuche, Ab, Art; public bool Neu, Ruht, Pruefen, Wartet; public double Ansehen;
        public JsonNode Schreibe() => new JsonArray(Id, Ziel, Route, Weg, Chef, Zweiter, Fahrt, Versuche, Ab, Art, (Neu ? 1 : 0) + (Ruht ? 2 : 0) + (Pruefen ? 4 : 0) + (Wartet ? 8 : 0), Ansehen, Erkundet);
        public static Vereinsstand Lies(JsonNode n) { string S(int i) => n[i]!.GetValue<string>(); int I(int i) => n[i]!.GetValue<int>(); int b = I(10); return new() { Id = S(0), Ziel = S(1), Route = S(2), Weg = S(3), Chef = I(4), Zweiter = I(5), Fahrt = I(6), Versuche = I(7), Ab = I(8), Art = I(9), Neu = (b & 1) != 0, Ruht = (b & 2) != 0, Pruefen = (b & 4) != 0, Wartet = (b & 8) != 0, Ansehen = n[11]!.GetValue<double>(), Erkundet = n.AsArray().Count > 12 ? S(12) : "" }; }
    }
    private readonly SortedDictionary<string, Vereinsstand> _vereine = new(StringComparer.Ordinal);
    /// <summary>Die Punkte der letzten drei Touren je Leiter, die neueste zuletzt.</summary>
    private readonly SortedDictionary<int, List<int>> _bilanz = new();
    /// <summary>Alle Organisatoren und alle Gäste mit Geld, damit niemand alle Leute durchgehen muss.</summary>
    private readonly SortedSet<int> _orgas = new(), _gaeste = new();
    private Dictionary<string, Geldgeber>? _geber; private int _geberJahr;
    private Geldgeber? Geber(string id) { if (_geber is null || _geberJahr != K.Heute.Year) { _geber = K.Geld.AlleGeber(K.Heute.Year).Where(g => g.Art is Geberart.Verein or Geberart.Staat).ToDictionary(g => g.Kennung, StringComparer.Ordinal); _geberJahr = K.Heute.Year; } return _geber.GetValueOrDefault(id); }

    private void VerbindeVereine()
    {
        Faellig("expeditionen/anfang", _ => Anfang()); Faellig("expeditionen/januar", _ => Januar()); Faellig("expeditionen/stelle_frei", v => { if (_vereine.TryGetValue(v.Angabe, out var x) && x.Chef == 0) SucheChef(x, v.Wer); }); Faellig("expeditionen/verein", v => EsGehtLos(v.Angabe, (int)v.Zahl)); Auf<JahrBeginnt>(_ => Merke(K.Heute.AddDays(1), "expeditionen/januar"));
        Auf<Gestorben>(m => { _orgas.Remove(m.Wer); _gaeste.Remove(m.Wer); _bilanz.Remove(m.Wer); GibtAb(m.Wer); OhneOrganisator(m.Wer, true); }); Auf<KarriereGeaendert>(m => { if (m.Neu == Karrierestand.Rente) { _orgas.Remove(m.Wer); _gaeste.Remove(m.Wer); GibtAb(m.Wer); OhneOrganisator(m.Wer, false); } }); Auf<WillAufhoeren>(m => GibtAb(m.Wer));
        Auf<FahrtVorbei>(m => { foreach (var v in _vereine.Values) if (v.Fahrt == m.Fahrt.Nr) v.Fahrt = 0; });
        K.Fragen.BeiAntwort("expeditionen/stelle", (q, wahl) => { if (_vereine.TryGetValue(q.Angabe, out var v)) { if (wahl == 0) SetzeChef(v, K.Spieler, false); else { v.Wartet = false; SucheChef(v, K.Spieler); } } });
    }

    protected override void Kommt(Mensch p) { if (p.Art == Personenart.Organisator || K.Leute.Rolle(p.Nummer) == Leuterolle.Organisator) _orgas.Add(p.Nummer); else if (p.Art == Personenart.Gast) _gaeste.Add(p.Nummer); }

    public IReadOnlyList<Vereinslage> Vereine => _vereine.Values.Where(v => !v.Ruht).Select(v => new Vereinslage(v.Id, v.Chef, v.Ziel, v.Neu, v.Versuche, v.Fahrt, v.Ansehen)).ToArray();
    /// <summary>Der Verein, den er leitet, oder der Kader, zu dem er gehört.</summary>
    public string Verein(int wer) { foreach (var v in _vereine.Values) if (v.Chef == wer || v.Zweiter == wer) return v.Id; if (K.Bestand.Finde(wer) is not { } p || !Startregeln.Staatskader(p.Kletterer.Land, K.Heute.Year)) return ""; string land = Herkunft(wer) == "China" ? "China" : "Russland"; foreach (string id in _vereine.Keys) if (Geber(id) is { Art: Geberart.Staat } g && g.Land == land) return id; return ""; }
    private bool Leitet(int wer) => _vereine.Values.Any(v => v.Chef == wer || v.Zweiter == wer);
    public int Organisator(int fahrtNr) => _exp.GetValueOrDefault(fahrtNr)?.Organisator ?? 0;
    public string GeberVon(int fahrtNr) => _exp.GetValueOrDefault(fahrtNr)?.Geber ?? "";

    // ---- Die Bilanz (P275) ------------------------------------------------------------------------------------------------------------------------------------

    public int Bilanz(int wer) => _bilanz.TryGetValue(wer, out var l) ? l.Sum() : 0;
    public double Zutrauen(int wer) => Bilanz(wer) is var b && b >= R.BilanzBleibt ? 1 : b > R.BilanzRaus ? .5 : 0;
    private void NotiereBilanz(int leiter, int punkte) { if (!_bilanz.TryGetValue(leiter, out var l)) _bilanz[leiter] = l = new(); l.Add(punkte); if (l.Count > R.BilanzTouren) l.RemoveAt(0); foreach (var v in _vereine.Values) if (v.Chef == leiter || v.Zweiter == leiter) v.Pruefen = true; }
    /// <summary>Wer sie auf die Beine gestellt hat, bekommt die Punkte. Hat er selbst geführt, ist es derselbe.</summary>
    private int Verantwortlich(Fahrt f, Expedition x) => x.Organisator > 0 ? x.Organisator : f.Leiter;

    /// <summary>
    /// Nach der Tour gibt es Punkte. ANNAHME: Schlecht geführt war es, wenn der Leiter am Berg dafür zu wenig führen kann, denn von einer fernen Tour weiß niemand, wer welchen Fehler gemacht hat. Auf der Karte des Spielers zählt, was dort geschah.
    /// </summary>
    private void BilanzNachTour(Fahrt f, Expedition x, Bergergebnis e)
    {
        int wer = Verantwortlich(f, x); var v = _vereine.Values.FirstOrDefault(y => y.Fahrt == f.Nr); bool geschafft = e.Oben.Count > 0, ganz = geschafft && (v is null || !v.Neu || e.NeueRoute || v.Route.Length > 0 && e.Route == v.Route || !K.Ruhm.SchonGeschafft(f.Ziel)); int tote = f.Leute.Count(w => !K.Bestand.Lebt(w));
        bool schlecht = x.Marken.ContainsKey("schlecht_gefuehrt") || tote > 0 && f.Leute.Contains(f.Leiter) && K.Leute.Koennen(f.Leiter, Faehigkeit.Fuehrung) < P.NoetigeFuehrung(true, x.Plan.Art == Expeditionsart.Belagerung, Wesen(f.Leiter));
        // Wer nur erkundet, wird nicht daran gemessen, ob er oben war. Danach kennen sie den Weg (P231)
        if (v is not null && x.Marken.ContainsKey("erkundung")) { if (tote > 0 && K.Bestand.Lebt(wer)) NotiereBilanz(wer, tote * (schlecht ? R.BilanzSchlecht : R.BilanzTot)); v.Fahrt = 0; return; }
        if (K.Bestand.Lebt(wer)) NotiereBilanz(wer, (ganz ? R.BilanzGeschafft : geschafft ? R.BilanzTeil : R.BilanzNichts) + tote * (schlecht ? R.BilanzSchlecht : R.BilanzTot)); if (v is null) return;
        // Ansehen des Vereins: Es zählt, was die Tour dem gebracht hat, der am meisten davon hat (P278)
        v.Ansehen += f.Leute.Select(w => K.Ruhm.Leistungen(w).Where(l => l.FahrtNr == f.Nr).Sum(l => l.Ansehen)).DefaultIfEmpty(0).Max(); v.Versuche++; v.Fahrt = 0; bool nachwuchs = x.Marken.ContainsKey("nachwuchs"); if (nachwuchs || ganz || v.Versuche >= R.VereinVersuche) { v.Weg = ganz || nachwuchs ? "" : v.Ziel; (v.Ziel, v.Route, v.Versuche, v.Neu) = ("", "", 0, false); }
        if (Geber(v.Id) is { } g && v.Chef > 0 && !_vereine.Values.Any(y => y != v && !y.Ruht && Geber(y.Id)?.Land == g.Land && y.Ansehen >= v.Ansehen) && _vereine.Values.Count(y => !y.Ruht && Geber(y.Id)?.Land == g.Land) > 1) K.Planung.Erreicht(v.Chef, "verein");
    }
    private void VereinsfahrtVorbei(Fahrt f, Platzgrund grund)
    {
        if (_exp.TryGetValue(f.Nr, out var x) && x.Marken.ContainsKey("erkundung")) { foreach (var v in _vereine.Values) if (v.Fahrt == f.Nr) v.Fahrt = 0; return; }
        if (Firmenfahrt(f.Nr)) { FirmaAbgesagt(f, grund); return; } if (x is not null && f.Art == Fahrtart.Expedition && grund == Platzgrund.Abgesagt && K.Bestand.Lebt(Verantwortlich(f, x))) NotiereBilanz(Verantwortlich(f, x), R.BilanzAbgesagt); foreach (var v in _vereine.Values) if (v.Fahrt == f.Nr) { v.Fahrt = 0; if (++v.Versuche >= R.VereinVersuche) { v.Weg = v.Ziel; (v.Ziel, v.Route, v.Versuche, v.Neu) = ("", "", 0, false); } }
    }

    // ---- Am Anfang (P161, P209) ---------------------------------------------------------------------------------------------------------------------------------

    /// <summary>Jeder Verein bekommt seinen Organisator, zuerst die Vorgefertigten, die zu ihm gehören, dann die Gewürfelten aus seinem Land. In einer kleinen Welt bleiben Vereine ohne Organisator leer.</summary>
    private void Anfang()
    {
        if (_vereine.Count > 0) return; var geber = K.Geld.AlleGeber(K.Heute.Year).Where(g => g.Art is Geberart.Verein or Geberart.Staat).ToArray(); foreach (var g in geber) _vereine[g.Kennung] = new Vereinsstand { Id = g.Kennung }; var frei = _orgas.Where(w => K.Leute.Stelle(w) is "verein" or "staat").ToList(); var nach = frei.GroupBy(Name).ToDictionary(x => x.Key, x => x.First(), StringComparer.Ordinal);
        foreach (var (name, gross, ziele, land) in R.Vorgefertigt) if (nach.TryGetValue(name, out int wer) && geber.OrderByDescending(g => g.Name.Contains(name.Split(' ')[^1], StringComparison.Ordinal)).FirstOrDefault(g => g.Art == Geberart.Verein && g.Land == land && g.Gross == gross && g.Ziele == ziele && _vereine[g.Kennung].Chef == 0) is { } da) { _vereine[da.Kennung].Chef = wer; frei.Remove(wer); }
        foreach (var g in geber) { var v = _vereine[g.Kennung]; bool staat = g.Art == Geberart.Staat; int Naechster() { int i = frei.FindIndex(w => K.Leute.Stelle(w) == (staat ? "staat" : "verein") && Passt(w, g)); if (i < 0) return 0; int w = frei[i]; frei.RemoveAt(i); return w; } if (v.Chef == 0) v.Chef = Naechster(); if (staat) v.Zweiter = Naechster(); if (v.Chef == 0) v.Ruht = true; }
        AnfangsZiele(); foreach (var f in K.Fahrten.Alle.Where(f => f.Art == Fahrtart.Expedition).ToArray()) StartfahrtHatVerein(f); Januar();
    }
    /// <summary>Kommt er aus dem Land dieses Vereins? Der Staat Russland ist bis 1989 die ganze Sowjetunion.</summary>
    private bool Passt(int wer, Geldgeber g) => g.Art == Geberart.Staat && g.Land == "Russland" ? Herkunft(wer) == "Sowjetunion" : K.Regeln.LandDeutsch(Wer(wer).Land) == g.Land && (g.Art == Geberart.Staat || !R.Ostblock(Herkunft(wer), K.Heute.Year) || Herkunft(wer) == "Jugoslawien");

    // ---- Eine Stelle wird frei (P147, P276, P277) ------------------------------------------------------------------------------------------------------------------

    /// <summary>Wer eine Expedition organisiert hat und tot ist oder aufhört, gibt die Aufgabe an ihren Leiter weiter (REDWM 36). Ist die Expedition schon unterwegs, bringt er sie noch zu Ende, solange er lebt.</summary>
    private void OhneOrganisator(int wer, bool tot) { foreach (var x in _exp.Values) if (x.Organisator == wer && (tot || Geplant(x.Nr) is not null)) { x.Organisator = 0; if (Geplant(x.Nr) is { } f) { x.Unten.RemoveAll(u => u.Wer == wer); if (K.SpielerLebt && f.Leiter == K.Spieler) Sage(Text("organisator_weg", ("wer", Name(wer)), ("ziel", Berg(f.Ziel))), wer); } } }
    private void GibtAb(int wer) { foreach (var v in _vereine.Values) { if (v.Zweiter == wer) v.Zweiter = 0; if (v.Chef != wer) continue; v.Chef = 0; if (Geber(v.Id)?.Art == Geberart.Verein) Merke(K.Heute.AddDays(30), "expeditionen/stelle_frei", 0, 0, v.Id); } }

    private Vereinsstand? MeinAmt(int wer) => K.Bestand.Lebt(wer) ? _vereine.Values.FirstOrDefault(v => v.Chef == wer && Geber(v.Id)?.Art == Geberart.Verein) : null;
    public bool KannAmtAbgeben(int wer) => MeinAmt(wer) is not null;
    /// <summary>Eine Expedition, die er schon leitet, bringt er noch zu Ende. Was er nur organisiert hat, übernimmt ihr Leiter. Offene Fragen des Vereins an ihn fallen weg.</summary>
    public bool GibAmtAb(int wer)
    {
        if (MeinAmt(wer) is not { } v) return false; v.Chef = 0; v.Pruefen = false; K.Leute.GibStelle(wer, "zusaetzlich"); OhneOrganisator(wer, false); foreach (var q in K.Fragen.Offen.Where(q => wer == K.Spieler && q.Art == "expeditionen/auftrag").ToArray()) K.Fragen.NimmZurueck(q.Nr);
        Merke(K.Heute.AddDays(30), "expeditionen/stelle_frei", wer, 0, v.Id); Melde(new NeuerVereinsleiter(v.Id, 0, wer, false)); if (wer == K.Spieler && K.SpielerLebt) Sage(Text("amt_abgegeben", ("verein", Geber(v.Id)?.Name ?? "")), 0); return true;
    }

    /// <summary>Punkte dafür, ob ein Kletterer der Typ für einen Organisator ist (P277). Wer zu Panik neigt, wird es nie.</summary>
    private int Typ(int wer) { var w = Wesen(wer); if (R.TypNie.Any(z => P.Hat(w, z))) return -100; return R.TypPlus2.Count(z => P.Hat(w, z)) * 2 + R.TypPlus.Count(z => P.Hat(w, z)) - R.TypMinus.Count(z => P.Hat(w, z)) + (K.Planung.Bedeutung(wer) == Bedeutung.Lebensinhalt ? 1 : 0); }
    public bool WirdGrosserLeiter(int wer) => K.Ruhm.Stand(wer) == Karrierestand.Halbrente && K.Leute.Rolle(wer) == Leuterolle.Kletterer && K.Leute.Koennen(wer, Faehigkeit.Fuehrung) >= P.NoetigeFuehrung(true, false, Wesen(wer)) && Typ(wer) >= 1;

    /// <summary>Wer für diese Stelle infrage kommt, der Beste zuerst: passt er zum Schwerpunkt, dann Führung, Bilanz und Ansehen.</summary>
    private int[] Kandidaten(Geldgeber g, int ausser)
    {
        bool Frei(int w) => w != ausser && K.Bestand.Lebt(w) && !Leitet(w) && Passt(w, g); var l = _orgas.Where(w => Frei(w) && K.Leute.Rolle(w) == Leuterolle.Organisator && K.Leute.Stelle(w) != "staat").ToList();
        foreach (int w in K.Planung.Landsleute(g.Land)) if (Frei(w) && !l.Contains(w) && K.Leute.Rolle(w) == Leuterolle.Kletterer && K.Bestand[w].Art == Personenart.Kletterer && (w == K.Spieler || K.Ruhm.Stand(w) is Karrierestand.Halbrente or Karrierestand.Rente) && K.Leute.Koennen(w, Faehigkeit.Fuehrung) >= R.StelleFuehrung && K.Bestand.Alter(w) <= R.StelleAlter && K.Bestand.Alter(w) >= 18) l.Add(w);
        return l.OrderByDescending(w => PasstZum(w, g.Ziele)).ThenByDescending(w => Math.Round(K.Leute.Koennen(w, Faehigkeit.Fuehrung))).ThenByDescending(Bilanz).ThenByDescending(K.Ruhm.Ansehen).ThenBy(w => w).ToArray();
    }
    private bool PasstZum(int wer, Foerderziel ziele) { foreach (var z in Enum.GetValues<Foerderziel>()) if (z != 0 && (ziele & z) != 0 && K.Geld.Passt(wer, z)) return true; return false; }
    /// <summary>Sagt er zu? Organisatoren immer, ein Kletterer nur, wenn er der Typ dafür ist und sein Partner nicht dagegen ist (P255).</summary>
    private bool NimmtStelle(int wer) => K.Leute.Rolle(wer) == Leuterolle.Organisator || Typ(wer) >= R.TypBraucht && K.Beziehungen.WasSagtDieFamilie(wer, "", K.Heute.AddDays(180), K.Heute.AddDays(270)) != Familienantwort.Streit;

    /// <summary>Sucht einen neuen Leiter. Gefragt werden höchstens drei, danach holt der Verein jemand Neuen (P161).</summary>
    /// <param name="besserAls">Nur, wer besser ist als dieser: passt, führt mindestens so gut und hat eine bessere Bilanz (P276).</param>
    private void SucheChef(Vereinsstand v, int ausser = 0, int besserAls = 0)
    {
        if (Geber(v.Id) is not { } g || v.Wartet) return; var l = Kandidaten(g, ausser); if (besserAls > 0) l = l.Where(w => PasstZum(w, g.Ziele) && K.Leute.Koennen(w, Faehigkeit.Fuehrung) >= K.Leute.Koennen(besserAls, Faehigkeit.Fuehrung) && Bilanz(w) > Bilanz(besserAls)).ToArray();
        foreach (int w in l.Take(R.StelleFragen))
        {
            if (w == K.Spieler && SelbstDran(w)) { FrageStelle(v, g, besserAls); return; } if (NimmtStelle(w)) { SetzeChef(v, w, false); return; }
        }
        if (besserAls == 0 && v.Chef == 0) { int neu = K.Leute.NeuerOrganisator(Landeskennung(g.Land), "verein"); if (neu > 0) SetzeChef(v, neu, false); }
    }
    private string Landeskennung(string deutsch) => R.Laender.First(l => K.Regeln.LandDeutsch(l) == deutsch);
    private void FrageStelle(Vereinsstand v, Geldgeber g, int statt) { v.Wartet = true; K.Fragen.Stelle("expeditionen/stelle", Text(statt > 0 ? "frage_stelle_statt" : "frage_stelle", ("verein", g.Name), ("wer", statt > 0 ? Name(statt) : "")), new[] { Text("stelle_ja"), Text("stelle_nein") }, Typ(K.Spieler) >= R.TypBraucht ? 0 : 1, 1, K.Heute.AddDays(30), 0, 0, v.Id, Anhaltegrund.Einladung); }

    private void SetzeChef(Vereinsstand v, int wer, bool musste)
    {
        int alt = v.Chef; v.Wartet = false; v.Chef = wer; v.Pruefen = false; _orgas.Add(wer); K.Leute.GibStelle(wer, Geber(v.Id)?.Art == Geberart.Staat ? "staat" : "verein"); if (wer == K.Spieler) _orgas.Remove(wer); if (alt > 0) WirdFrei(alt, v); Melde(new NeuerVereinsleiter(v.Id, wer, alt, musste)); if (wer == K.Spieler && v.Fahrt == 0) Zielwahl(v);
    }
    private void WirdFrei(int alt, Vereinsstand v) { K.Leute.GibStelle(alt, "zusaetzlich"); if (alt == K.Spieler && K.SpielerLebt) Sage(Text("stelle_weg", ("verein", Geber(v.Id)?.Name ?? "")), 0); }

    /// <summary>Im Januar nach jeder Tour: Bleibt er, geht er, wenn ein Besserer zusagt, oder muss er gehen (P276)? Für den Staat gilt nur das Letzte (P279).</summary>
    private void PruefeChef(Vereinsstand v, Geldgeber g)
    {
        if (g.Art == Geberart.Staat) { StaatPrueft(v, g); return; } if (v.Chef > 0 && !K.Bestand.Lebt(v.Chef)) v.Chef = 0; if (v.Chef == 0) { SucheChef(v); return; } if (!v.Pruefen) return; v.Pruefen = false; int b = Bilanz(v.Chef); if (b >= R.BilanzBleibt) return;
        if (b > R.BilanzRaus) { SucheChef(v, v.Chef, v.Chef); return; } int alt = v.Chef; v.Chef = 0; WirdFrei(alt, v); Melde(new NeuerVereinsleiter(v.Id, 0, alt, true)); SucheChef(v, alt);
    }

    private void SchreibeVereine(JsonObject teil)
    {
        teil["vereine"] = new JsonArray(_vereine.Values.Select(v => (JsonNode?)v.Schreibe()).ToArray()); teil["bilanz"] = new JsonArray(_bilanz.Select(b => (JsonNode?)new JsonArray(b.Value.Prepend(b.Key).Select(z => (JsonNode?)z).ToArray())).ToArray()); teil["orgas"] = new JsonArray(_orgas.Select(w => (JsonNode?)w).ToArray()); teil["gaeste"] = new JsonArray(_gaeste.Select(w => (JsonNode?)w).ToArray()); if (_pass.Count > 0) teil["pass"] = new JsonArray(_pass.Select(p => (JsonNode?)p).ToArray());
    }
    private void LiesVereine(JsonObject teil)
    {
        _vereine.Clear(); _bilanz.Clear(); _orgas.Clear(); _gaeste.Clear(); _pass.Clear(); foreach (var n in teil["vereine"]!.AsArray()) { var v = Vereinsstand.Lies(n!); _vereine[v.Id] = v; } foreach (var n in teil["bilanz"]!.AsArray()) { var z = n!.AsArray().Select(y => y!.GetValue<int>()).ToArray(); _bilanz[z[0]] = z[1..].ToList(); } foreach (var n in teil["orgas"]!.AsArray()) _orgas.Add(n!.GetValue<int>()); foreach (var n in teil["gaeste"]!.AsArray()) _gaeste.Add(n!.GetValue<int>()); foreach (var n in teil["pass"]?.AsArray() ?? new JsonArray()) _pass.Add(n!.GetValue<int>());
    }
}
