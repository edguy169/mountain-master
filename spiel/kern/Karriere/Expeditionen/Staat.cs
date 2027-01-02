using System.Text.Json;
using MountainMaster.Kern.Karriere.Planung;

namespace MountainMaster.Kern.Karriere.Expeditionen;

// Ostblock und China: Der Staat plant, der Pass entscheidet, und manche bleiben im Westen (P83, P187, P279). Dazu, was am 1. Januar 1963 schon lief (P230)
public sealed partial class Expeditionsthema
{
    /// <summary>Die zehn Besten aus Polen und der Tschechoslowakei am 1. Januar.</summary>
    private readonly SortedSet<int> _pass = new();
    private static readonly string[] Union = { "Sowjetunion" };

    private void VerbindeStaat() { Faellig("expeditionen/staat_raus", _ => StaatWirftRaus(true)); Faellig("expeditionen/staat_neu", _ => StaatsfragenNeu(true)); Faellig("expeditionen/staat_fragt", v => StaatFragtJeden((int)v.Zahl)); K.Fragen.BeiAntwort("expeditionen/staat", (q, wahl) => { if (wahl == 1 && Geplant((int)q.Zahl) is { } f && f.Leute.Contains(K.Spieler)) Weigert(f, K.Spieler); }); Auf<VomBergZurueck>(m => BleibenSie(m.Fahrt)); Auf<Verletzt>(m => { if (m.Wer == K.Spieler) StaatsfragenNeu(); }); K.Fragen.BeiAntwort("expeditionen/westen", (q, wahl) => { if (wahl == 0 && K.SpielerLebt) BleibtImWesten(K.Spieler, q.Angabe); }); }

    // ---- Gefragt wird jeder, auch im Kader (WM-FUNDE, S F4) -------------------------------------------------------------------------------------------------

    /// <summary>Wer sich schon einmal geweigert hat, und in welchem Jahr.</summary>
    private readonly SortedDictionary<int, int> _weigert = new();
    /// <summary>So lange vorher wie bei jeder anderen Tour fragt der Staat, ob jeder fährt.</summary>
    private void StaatFragt(Fahrt f) { int vorher = f.Art == Fahrtart.Expedition ? P.FragtExpedition : P.FragtTour; var tag = f.Abreise.AddDays(-vorher); Merke(tag > K.Heute ? tag : K.Heute, "expeditionen/staat_fragt", 0, f.Nr); }
    private bool GuterGrund(int wer) => K.Leute.KrankBis(wer) is not null || !K.Leute.KannKlettern(wer) || K.Beziehungen.Babypause(wer) is not null;
    private void StaatFragtJeden(int nr)
    {
        if (Geplant(nr) is not { } f) return; foreach (int w in f.Leute.ToArray())
        {
            if (!K.Bestand.Lebt(w) || !StaatPlant(w)) continue;
            if (SelbstDran(w))
            {
                if (FliegtRaus) continue; var bis = K.Heute.AddDays(14); var (wahl, vorschlag) = Staatsantworten(w); K.Fragen.Stelle("expeditionen/staat", Text("frage_staat", ("ziel", Berg(f.Ziel)), ("tag", f.Abreise.Day), ("monat", Monat(f.Abreise)), ("leute", f.Leute.Count)), wahl, vorschlag, 0, bis < f.Abreise ? bis : f.Abreise.AddDays(-1) is var z && z < K.Heute ? K.Heute : z, 0, f.Nr, "", Anhaltegrund.Einladung); if (!K.Vormerkliste.Steht("expeditionen/staat_neu", 0)) Merke(K.Heute.AddDays(1), "expeditionen/staat_neu", 0, 0); continue;
            }
            // Die anderen weigern sich nach derselben Regel: wenn es ihnen zu gefährlich ist, aber nie ein zweites Mal im selben Jahr
            if (!Geweigert(w) && K.Planung.WasSagtEr(w, f.Leiter, f.Ziel, f.Route, f.Abreise, f.Rueckkehr, 0).Nein == Neingrund.ZuGefaehrlich) Weigert(f, w);
        }
    }
    /// <summary>Was auf den Knöpfen steht, gilt für den Tag, an dem man drückt, nicht für den, an dem gefragt wurde (WM-NACHFIX 3, 5B N6).</summary>
    private (TextRef[] Wahl, int Vorschlag) Staatsantworten(int w) { bool grund = GuterGrund(w), schon = Geweigert(w); return (new[] { Text("staat_ja"), grund ? Text("staat_nein_grund") : schon ? Text("staat_nein_raus") : Text("staat_nein", ("m", K.Geld.Lohn(w))) }, grund ? 1 : 0); }
    /// <summary>Jede noch offene Frage bekommt die Antworten, die heute gelten: nach einer Weigerung, einer Verletzung oder zu Neujahr. Eine Frage, um die es nicht mehr geht, verschwindet.</summary>
    private void StaatsfragenNeu(bool morgenWieder = false)
    {
        var offen = K.Fragen.Offen.Where(q => q.Art == "expeditionen/staat").ToArray(); foreach (var q in offen) if (FliegtRaus || Geplant((int)q.Zahl) is not { } f || !f.Leute.Contains(K.Spieler)) K.Fragen.NimmZurueck(q.Nr); else { var (wahl, vorschlag) = Staatsantworten(K.Spieler); K.Fragen.Aendere(q.Nr, wahl, vorschlag); }
        if (morgenWieder && K.Fragen.Offen.Any(q => q.Art == "expeditionen/staat")) Merke(K.Heute.AddDays(1), "expeditionen/staat_neu", 0, 0);
    }
    public void NachDemLaden() { StaatsfragenNeu(); if (K.Fragen.Offen.Any(q => q.Art == "expeditionen/staat") && !K.Vormerkliste.Steht("expeditionen/staat_neu", 0)) Merke(K.Heute.AddDays(1), "expeditionen/staat_neu", 0, 0); }
    /// <summary>Der Rauswurf steht fest, der Spieler ist nur noch nicht wieder zuhause.</summary>
    private bool FliegtRaus => K.Vormerkliste.Steht("expeditionen/staat_raus", 0);
    private bool Geweigert(int wer) => _weigert.TryGetValue(wer, out int j) && j == K.Heute.Year;
    /// <summary>
    /// Er fährt nicht. Mit gutem Grund kostet es nichts (P84, P247). Ohne streicht ihm der Staat einen Monatslohn, und der Nächste aus dem Kader fährt. Beim zweiten Mal im selben Jahr fliegt er aus dem Kader, und das ist das Karriereende (P187, P247).
    /// ANNAHME: Das Konzept kennt nur das Ende. Der Monatslohn beim ersten Mal kommt aus der Entscheidung zu WM-FUNDE, dass Ablehnen möglich ist und etwas kostet.
    /// </summary>
    private void Weigert(Fahrt f, int wer)
    {
        bool grund = GuterGrund(wer), raus = !grund && Geweigert(wer); K.Fahrten.Heraus(f, wer, grund ? Ausfallgrund.Verletzt : Ausfallgrund.Abgesagt);
        if (f.Stand == Fahrtstand.Geplant) foreach (int w in Beste(Herkunft(wer))) if (w != wer && !f.Leute.Contains(w) && !SelbstDran(w) && K.Fahrten.Frei(w, f.Abreise, f.Rueckkehr) && K.Fahrten.Dazu(f, w)) break;
        if (grund) return; _weigert[wer] = K.Heute.Year; if (raus) { if (SelbstDran(wer)) { Sage(Text("staat_raus"), 0); StaatWirftRaus(false); if (FliegtRaus) K.Halte(Anhaltegrund.Termin, 0, Text("staat_raus_unterwegs")); StaatsfragenNeu(); } return; } int m = K.Geld.Lohn(wer); if (m > 0) K.Geld.Muss(wer, m, Zahlgrund.Sonstiges); if (SelbstDran(wer)) { Sage(Text("staat_gestrichen", ("m", m)), 0); StaatsfragenNeu(); }
    }

    /// <summary>Ist er gerade noch unterwegs, gilt es, sobald er zurück ist.</summary>
    private void StaatWirftRaus(bool spaeter)
    {
        if (!K.SpielerLebt || !StaatPlant(K.Spieler)) return;      // wer inzwischen im Westen geblieben ist, gehört zu keinem Kader mehr
        if (K.Ruhm.HoereAuf()) { if (spaeter) K.Halte(Anhaltegrund.Termin, 0, Text("staat_raus")); } else if (K.Fahrten.Laufende(K.Spieler) is not null) Merke(K.Heute.AddDays(1), "expeditionen/staat_raus", 0, 0);
    }

    public bool StaatPlant(int wer) => K.Bestand.Finde(wer) is { } p && Startregeln.Staatskader(p.Kletterer.Land, K.Heute.Year);      // auch wenn der Kader gerade niemanden an der Spitze hat oder ruht (F21)
    public TextRef? DarfSelbstPlanen(int wer, string ziel) => StaatPlant(wer) && !K.Zeit.IstHausberg(wer, ziel) ? TextRef.Von("karriere_expeditionen.staat_plant") : null;
    private Vereinsstand? Kader(int wer) { string id = Verein(wer); return id.Length > 0 && Geber(id)?.Art == Geberart.Staat ? _vereine.GetValueOrDefault(id) : null; }

    // ---- Was am Anfang schon läuft (P230) ------------------------------------------------------------------------------------------------------------------------

    /// <summary>Erkundungen für etwas Großes: Das Ziel steht beim Verein oder Staat danach schon fest.</summary>
    private void AnfangsZiele()
    {
        foreach (var f in K.Fahrten.Alle.Where(f => f.Art == Fahrtart.Expedition).ToArray()) if (K.Leute.Startexpedition(f.Nr) is { } s && s.Nummer < R.Start.GetArrayLength() && R.Start[s.Nummer].TryGetProperty("danach", out _)) { var v = _vereine.Values.FirstOrDefault(y => y.Chef == f.Leiter) ?? _vereine.Values.FirstOrDefault(y => Geber(y.Id) is { Art: Geberart.Staat } g && g.Land == s.Team); if (v is not null) (v.Ziel, v.Route, v.Neu) = (f.Ziel, f.Route, f.Route.Length > 0 && K.Fern.Routen(f.Ziel).Any(r => r.Id == f.Route && !r.Bekannt)); }
    }
    /// <summary>Leitet sie jemand mit einem Verein, gehört sie zu ihm. Klettert er nicht, bleibt er im Basislager, und am Berg führt ein anderer. Ihr Platz am Berg ist vergeben (P185).</summary>
    private void StartfahrtHatVerein(Fahrt f)
    {
        if (K.Leute.Startexpedition(f.Nr) is not { } s) return; if (!_exp.TryGetValue(f.Nr, out var x)) { Uebliche(f); x = _exp[f.Nr]; } int chef = f.Leiter; var v = _vereine.Values.FirstOrDefault(y => y.Chef == chef) ?? _vereine.Values.FirstOrDefault(y => Geber(y.Id) is { Art: Geberart.Staat } g && g.Land == s.Team); if (v is not null) { v.Fahrt = f.Nr; x.Geber = v.Id; x.Organisator = chef; }
        if (f.Stand == Fahrtstand.Geplant && !K.Leute.KannKlettern(chef) && K.Leute.Rolle(chef) == Leuterolle.Organisator && f.Leute.Count > 1) { x.Organisator = chef; if (x.Unten.All(u => u.Wer != chef)) x.Unten.Add((chef, Aufgabe.Funk)); K.Fahrten.Heraus(f, chef, Ausfallgrund.NochUnterwegs); }
        if (f.Stand is Fahrtstand.Geplatzt || _antrag.ContainsKey(f.Nr)) return; if (f.Stand == Fahrtstand.Geplant) StelleAntrag(f); else if (Regel(f.Leiter, f.Ziel, f.Abreise, f.Leute.Count) is { Stand: not Genehmigungsstand.Unnoetig } r) _antrag[f.Nr] = new Antrag { Fahrt = f.Nr, Land = r.Land, Ziel = f.Ziel, Platz = r.Platz, Gestellt = K.Heute.DayNumber, Von = f.Abreise.DayNumber, Bis = f.Rueckkehr.DayNumber, Saison = R.Saison(f.Abreise) }; if (s.Stand != "antrag_laeuft" && _antrag.TryGetValue(f.Nr, out var a)) a.Erteilt = true;
    }

    // ---- Wer leitet (P279) -----------------------------------------------------------------------------------------------------------------------------------------

    /// <summary>Von den beiden leitet der mit der besseren Bilanz, bei gleich viel der mit mehr Führung. Wer zu schlecht abschneidet, wird sofort ersetzt.</summary>
    private void StaatPrueft(Vereinsstand v, Geldgeber g)
    {
        string land = g.Land == "China" ? "CHINESE" : "RUSSIAN"; int Gut(int w) { if (w > 0 && (!K.Bestand.Lebt(w) || !_orgas.Contains(w))) w = 0; if (w > 0 && Bilanz(w) <= R.BilanzRaus) { K.Leute.GibStelle(w, "zusaetzlich"); Melde(new NeuerVereinsleiter(v.Id, 0, w, true)); w = 0; } if (w == 0) w = _orgas.FirstOrDefault(y => y != v.Chef && y != v.Zweiter && K.Bestand.Lebt(y) && K.Leute.Stelle(y) == "staat" && Passt(y, g)); return w > 0 ? w : K.Leute.NeuerOrganisator(land, "staat"); }
        v.Chef = Gut(v.Chef); v.Zweiter = Gut(v.Zweiter); v.Pruefen = false; if (v.Chef > 0 && v.Zweiter > 0 && (Bilanz(v.Zweiter), K.Leute.Koennen(v.Zweiter, Faehigkeit.Fuehrung)).CompareTo((Bilanz(v.Chef), K.Leute.Koennen(v.Chef, Faehigkeit.Fuehrung))) > 0) (v.Chef, v.Zweiter) = (v.Zweiter, v.Chef);
    }

    // ---- Das Jahr des Staats (P83) -----------------------------------------------------------------------------------------------------------------------------------

    private void StaatImJanuar()
    {
        int jahr = K.Heute.Year; _pass.Clear(); if (jahr <= I(R.Staat.GetProperty("pass"), "bis")) foreach (string land in new[] { "Polen", "Tschechoslowakei" }) _pass.UnionWith(Beste(land).Take(I(R.Staat.GetProperty("pass"), "beste_zahl")));
        foreach (var v in _vereine.Values.ToArray())
        {
            if (v.Ruht || v.Chef == 0 || Geber(v.Id) is not { Art: Geberart.Staat } g) continue; if (g.Land == "China") { ChinasJahr(v, g, jahr); continue; } Besuche(v, g, jahr); SommerInDerUnion(v, g, jahr);
            var a = R.Staat.GetProperty("sowjetunion_ausland"); if (jahr < I(a, "ab") || (jahr - I(a, "ab")) % I(a, "alle_jahre") != 0 || v.Fahrt != 0) continue;
            // Im Ausland sucht sie sich ihr Ziel wie ein Verein für Höhe und Neues (P250)
            var wie = g with { Ziele = Foerderziel.Hoehe | Foerderziel.Neues }; if (v.Ziel.Length == 0 || ImOstblock(v.Ziel) || !NochZuHaben(v, wie)) { Zielsuche(v, wie); if (v.Ziel.Length > 0 && ImOstblock(v.Ziel)) v.Ziel = ""; } if (v.Ziel.Length > 0) PlaneVerein(v, wie);
        }
    }
    /// <summary>Die Leute aus diesem Land, die noch klettern, nach Können und dann nach Ansehen.</summary>
    private int[] Beste(string land) => Leute(land).Where(w => K.Bestand.Alter(w) >= 18 && K.Leute.KannKlettern(w) && K.Leute.Rolle(w) == Leuterolle.Kletterer && K.Ruhm.PlantNochNeues(w)).OrderByDescending(w => Math.Round(Kann(w))).ThenByDescending(K.Ruhm.Ansehen).ThenBy(w => w).ToArray();
    private IEnumerable<int> Leute(string land) => land switch { "Tschechoslowakei" => K.Planung.Landsleute("Tschechien").Concat(K.Planung.Landsleute("Slowakei")), "DDR" => K.Planung.Landsleute("Deutschland").Where(w => Herkunft(w) == "DDR"), "Deutschland" => K.Planung.Landsleute(land).Where(w => Herkunft(w) != "DDR"), _ => K.Planung.Landsleute(land) };
    private double Kann(int w) => Math.Max(K.Leute.Koennen(w, Faehigkeit.Fels), K.Leute.Koennen(w, Faehigkeit.Eis)); private static DateOnly Am(int jahr, JsonElement e) => new(jahr, e[0].GetInt32(), e[1].GetInt32());

    /// <summary>
    /// Sommerlager und Meisterschaft (P83). Im Lager gehen Gruppen zu viert bis sechst bis zu vier Touren, die Starken im Pamir oder Tien Shan. ANNAHME: Dort dauert eine Tour Wochen, deshalb ist es dort eine. Zur Meisterschaft gehen die acht Besten an eine neue Route oder einen unbestiegenen Gipfel.
    /// </summary>
    private void SommerInDerUnion(Vereinsstand v, Geldgeber g, int jahr)
    {
        var alle = Beste("Sowjetunion"); var l = R.Staat.GetProperty("sommerlager"); int hoch = I(l, "ab_koennen_hoch"), touren = I(l, "touren"), tage = I(l, "tage"); var von = Am(jahr, l.GetProperty("von")); int gross = (l.GetProperty("gruppe")[0].GetInt32() + l.GetProperty("gruppe")[1].GetInt32()) / 2, klein = l.GetProperty("gruppe")[0].GetInt32();
        foreach (var (stark, wo) in new[] { (true, Gebiete("Pamir", "Tien Shan")), (false, Gebiete("Kaukasus")) }) foreach (var gruppe in alle.Where(w => Kann(w) >= hoch == stark).Chunk(gross)) { if (gruppe.Length < klein) continue; var ab = von; var bis = von.AddDays(tage); string zuletzt = ""; for (int i = 0; i < touren; i++) { if (Staatstour(gruppe, wo, ab, bis, false, zuletzt) is not { } f) break; zuletzt = f.Ziel; ab = f.Rueckkehr; } }
        var m = R.Staat.GetProperty("meisterschaft"); var start = Am(jahr, m.GetProperty("von")); var acht = alle.Where(w => K.Fahrten.Frei(w, start, start.AddDays(I(m, "tage")))).Take(I(m, "leute")).ToArray(); if (acht.Length >= klein) Staatstour(acht, Gebiete("Kaukasus", "Pamir", "Tien Shan"), start, start.AddDays(I(m, "tage") + 14), true, "");
    }
    private HashSet<int> Gebiete(params string[] namen) => namen.SelectMany(n => R.Staat.GetProperty("gebiete").GetProperty(n).EnumerateArray().Select(x => x.GetInt32())).ToHashSet();

    /// <summary>Mit einer Expedition geht derselbe Leiter nicht zweimal im selben Jahr an denselben Berg, auch der Staat schickt ihn nicht (BERICHT_WM_EXPEDITIONEN Frage 4).</summary>
    private bool NochmalImJahr(int leiter, string ziel, DateOnly ab) => K.Planung.DiesesJahrDort(leiter, ziel, ab.Year) || K.Fahrten.Von(leiter).Any(f => f.Ziel == ziel && f.Leiter == leiter && f.Abreise.Year == ab.Year);

    /// <summary>Eine Tour, die der Staat ansetzt. Keiner klettert mehr als einen Grad schwerer, als in seinem Tourenbuch steht (P83).</summary>
    private Fahrt? Staatstour(int[] gruppe, HashSet<int> wo, DateOnly ab, DateOnly bis, bool neu, string ausser)
    {
        int darf = gruppe.Min(K.Planung.SchwersteTour) + 1, leiter = gruppe.OrderByDescending(w => K.Leute.Koennen(w, Faehigkeit.Fuehrung)).ThenBy(w => w).First(); double kann = gruppe.Max(Kann), hoehe = gruppe.Min(w => K.Leute.Koennen(w, Faehigkeit.Hoehe)); (double Wert, string Ziel, string Route, int Tage, Fahrtart Art) best = (double.MinValue, "", "", 0, Fahrtart.Tour);
        foreach (var b in P.Berge)
        {
            if (!wo.Contains(b.Info.Gebiet) || b.Abenteuer || b.Id == ausser || b.Expedition && NochmalImJahr(leiter, b.Id, ab) || !K.Fern.HatBlatt(b.Id) || b.Hoehe >= 6000 && hoehe < P.HoeheBraucht(b.Hoehe) - 1) continue; bool frei = !K.Ruhm.SchonGeschafft(b.Id); int reise = -1; foreach (var r in K.Fern.Routen(b.Id))
            {
                if (r.InDerWand || neu && r.Bekannt && !frei || !neu && !r.Bekannt) continue; int stufe = Math.Max(r.Fels, r.Eis); if (stufe > darf || stufe > kann) continue; int tage = K.Planung.Bergtage(b.Id, r.Id); if (reise < 0) reise = K.Zeit.Reise(leiter, b.Id, ab) is var x ? x.TageHin + x.TageZurueck : 0; if (ab.AddDays(tage + reise) > bis.AddDays(b.Expedition ? 14 : 0)) continue; double wert = stufe + Fest("staatstour", leiter * 4096 + b.Nr, ab) * 2; if (wert > best.Wert) best = (wert, b.Id, r.Id, tage, b.Expedition ? Fahrtart.Expedition : Fahrtart.Tour);
            }
        }
        if (best.Ziel.Length == 0) return null; var e = K.Fahrten.Plane(new Fahrtplan(Kennung, best.Art, best.Ziel, best.Route, leiter, gruppe, ab, best.Tage)); if (e.Fahrt is null && gruppe.Except(e.Verhindert).ToArray() is { Length: >= 3 } rest) { gruppe = rest; e = K.Fahrten.Plane(new Fahrtplan(Kennung, best.Art, best.Ziel, best.Route, gruppe.Contains(leiter) ? leiter : gruppe.OrderByDescending(w => K.Leute.Koennen(w, Faehigkeit.Fuehrung)).ThenBy(w => w).First(), gruppe, ab, best.Tage)); } if (e.Fahrt is not { } f) return null; if (gruppe.Contains(K.Spieler) && K.SpielerLebt) Sage(Text(neu ? "staat_meisterschaft" : "staat_lager", ("ziel", Berg(best.Ziel)), ("tag", ab.Day), ("monat", Monat(ab)), ("leute", gruppe.Length)), 0); StaatFragt(f); return f;
    }

    /// <summary>China geht immer an seinen höchsten unbestiegenen Berg, danach an den Everest von Norden. Wie oft, hängt vom Jahrzehnt ab, in der Kulturrevolution gar nicht.</summary>
    private void ChinasJahr(Vereinsstand v, Geldgeber g, int jahr)
    {
        if (v.Fahrt != 0) return; foreach (var z in R.Staat.GetProperty("china").EnumerateArray())
        {
            if (jahr < z[0].GetInt32() || jahr > z[1].GetInt32() || (jahr - z[0].GetInt32()) % z[2].GetInt32() != 0) continue; int zahl = z[3].GetInt32(); var l = P.Berge.Where(b => b.Info.Laender.Contains("China") && b.Expedition && !b.Abenteuer && K.Fern.HatBlatt(b.Id) && !K.Ruhm.SchonGeschafft(b.Id)).OrderByDescending(b => b.Id == v.Ziel).ThenByDescending(b => b.Hoehe).Select(b => b.Id).Append(P.Berge.First(b => b.Info.Name == "Mount Everest").Id).Take(zahl).ToArray();
            foreach (string ziel in l) { v.Ziel = ziel; if (Freier(v.Chef, ziel, 10, 60, K.Heute.AddMonths(2)) is { } ab && StaatFaehrt(v, g, ab) is null) v.Ziel = ""; } return;
        }
    }
    private Fahrt? StaatFaehrt(Vereinsstand v, Geldgeber g, DateOnly ab)
    {
        var b = P.Berg(v.Ziel); bool china = g.Land == "China"; int von = R.Staat.GetProperty("china_leute")[0].GetInt32(), bis = R.Staat.GetProperty("china_leute")[1].GetInt32(); string route = v.Route.Length > 0 && K.Fern.Routen(b.Id).Any(r => r.Id == v.Route) ? v.Route : china && b.Info.Name == "Mount Everest" ? K.Fern.Routen(b.Id).Where(r => r.Bekannt && !r.InDerWand && K.Fern.SeiteVon(b.Id, r.Id).StartsWith("n", StringComparison.Ordinal)).OrderBy(r => Math.Max(r.Fels, r.Eis)).FirstOrDefault()?.Id ?? Vereinsroute(b, false, 0) : Vereinsroute(b, v.Neu, 0); if (route.Length == 0) route = Vereinsroute(b, true, 0);
        var plan = Arten(v.Chef, b.Id).Select(a => Stelle(a, v.Chef, b.Id, ab)).OfType<Aufstellung>().FirstOrDefault(); if (plan is null) return null; int soll = china ? von + (int)Wuerfel.RandRange(bis - von + 1) : plan.Kletterer; plan = plan with { Kletterer = Math.Max(plan.Kletterer, soll) }; if (Erkundet(v, g, b, K.Geld.Kosten(v.Chef, b.Id, Fahrtart.Expedition, plan.Kletterer, ab, K.Planung.Bergtage(b.Id, route), plan).Summe, ab, Beste(china ? "China" : "Sowjetunion"), false)) return K.Fahrten.Finde(v.Fahrt); var f = StelleAuf(v.Chef, g, b.Id, route, ab, plan, plan.Kletterer, Beste(china ? "China" : "Sowjetunion"), false); if (f is not null) v.Fahrt = f.Nr; return f;
    }

    // ---- Gruppen auf Besuch (P83) --------------------------------------------------------------------------------------------------------------------------------------

    /// <summary>Kletterer aus dem Ostblock kommen jeden Sommer, der Westen alle zwei Jahre auf Einladung, und im Jahr danach fahren die Besten der Sowjetunion zum Gegenbesuch. Eingeladene zahlen dort nichts (ANNAHME, das Konzept sagt nur, dass sie eingeladen sind).</summary>
    private void Besuche(Vereinsstand v, Geldgeber g, int jahr)
    {
        var o = R.Staat.GetProperty("ostblock_gruppen"); if (jahr <= I(o, "bis")) foreach (string land in new[] { "Polen", "Tschechoslowakei", "DDR" }) foreach (string wo in jahr >= I(o, "zwei_ab") ? new[] { "Kaukasus", "Pamir" } : new[] { jahr % 2 == 1 ? "Kaukasus" : "Pamir" }) Gruppe(Beste(land), I(o, "leute"), Gebiete(wo), null, Am(jahr, o.GetProperty("von")), I(o, "tage"));
        var w = R.Staat.GetProperty("westgruppe"); var jahre = w.GetProperty("jahre"); string[] Laender(int j) => jahre.TryGetProperty(j.ToString(System.Globalization.CultureInfo.InvariantCulture), out var l) ? l.EnumerateArray().Select(x => x.GetString()!).ToArray() : Array.Empty<string>();
        if (Laender(jahr) is { Length: > 0 } west) Gruppe(west.SelectMany(Leute).Where(x => K.Leute.KannKlettern(x) && K.Leute.Rolle(x) == Leuterolle.Kletterer).OrderByDescending(K.Ruhm.Ansehen).ThenBy(x => x).ToArray(), I(w, "leute"), Gebiete("Pamir"), null, Am(jahr, o.GetProperty("von")), I(o, "tage"));
        var b = R.Staat.GetProperty("gegenbesuch"); var hin = Laender(jahr - 1); if (jahr >= 1975 && jahr <= I(o, "bis") && (jahr - 1975) % I(b, "alle_jahre") == 0) { string wohin = b.GetProperty("ab_1975")[(jahr - 1975) / I(b, "alle_jahre") % 2].GetString()!; hin = wohin == "Alpen" ? new[] { b.GetProperty("alpenland_annahme")[jahr / 4 % 4].GetString()! } : new[] { wohin }; }
        if (hin.Length > 0) Gruppe(Beste("Sowjetunion").Take(I(b, "von_den_besten")).ToArray(), I(b, "leute"), null, hin[jahr % hin.Length], Am(jahr, b.GetProperty("von")), I(b, "tage"));
    }
    private void Gruppe(int[] wen, int leute, HashSet<int>? wo, string? land, DateOnly ab, int tage)
    {
        var frei = wen.Where(w => K.Fahrten.Frei(w, ab.AddDays(-5), ab.AddDays(tage + 5))).ToArray(); if (frei.Length < 3) return; int kennt = frei.OrderByDescending(w => K.Leute.Koennen(w, Faehigkeit.Fuehrung)).ThenBy(w => w).First(); var team = new List<int> { kennt }; bool spieler = false; foreach (int w in frei) { if (team.Count >= leute) break; if (w == kennt || K.Beziehungen.Babypause(w) is not null || K.Beziehungen.WasSagtDieFamilie(w, "", ab, ab.AddDays(tage)) == Familienantwort.Streit) continue; if (w == K.Spieler && SelbstDran(w) && !StaatPlant(w)) { spieler = true; continue; } team.Add(w); } if (kennt == K.Spieler || team.Count < 3) return;
        double kann = team.Select(Kann).Order().ElementAt(team.Count / 2), hoehe = team.Min(w => K.Leute.Koennen(w, Faehigkeit.Hoehe)); (double Wert, Bergblick? Berg, string Route) best = (0, null, ""); foreach (var b in P.Berge) { if (b.Abenteuer || (wo is not null ? !wo.Contains(b.Info.Gebiet) : !b.Info.Laender.Contains(land!) || b.Expedition) || !K.Fern.HatBlatt(b.Id) || b.Hoehe >= 6000 && hoehe < P.HoeheBraucht(b.Hoehe) - 1) continue; foreach (var r in K.Fern.Routen(b.Id)) if (r.Bekannt && !r.InDerWand && Math.Max(r.Fels, r.Eis) is var s && s <= kann && (b.Wert + 1) * (1 + s) * (.5 + Fest("besuch", b.Nr, ab)) is var x && x > best.Wert) best = (x, b, r.Id); }
        if (best.Berg is not { } ziel) return; var los = ab.AddDays(-K.Zeit.Reise(kennt, ziel.Id, ab).TageHin); if (los <= K.Heute || K.Fahrten.Plane(new Fahrtplan(Kennung, ziel.Expedition ? Fahrtart.Expedition : Fahrtart.Tour, ziel.Id, best.Route, kennt, team, los, tage)).Fahrt is not { } f) return;
        var e = _exp[f.Nr] = new Expedition { Nr = f.Nr, Plan = new Aufstellung(Expeditionsart.Selbststaendig, leute, 3, 0, new int[4], 0) }; e.Marken["frei"] = e.Marken["besuch"] = 1; Trage(f, e.Plan, null); foreach (int w in team) { e.Abgemacht[w] = new Absprache(Beitragsart.Eingeladen); K.Geld.SetzeBeitrag(f.Nr, w, Beitragsart.Eingeladen); } for (int i = 1; i < team.Count; i++) if (!K.Beziehungen.Kennt(kennt, team[i])) K.Beziehungen.LerntKennen(kennt, team[i], Kennenlernort.Verein); if (spieler && K.SpielerLebt && f.Leute.Count < leute) LadeEin(f.Nr, K.Spieler); else if (team.Contains(K.Spieler)) Sage(Text("staat_besuch", ("ziel", Berg(ziel.Id)), ("tag", los.Day), ("monat", Monat(los)), ("leute", team.Count)), 0); if (team.Any(StaatPlant)) StaatFragt(f);
    }

    // ---- Der Pass (P83) ---------------------------------------------------------------------------------------------------------------------------------------------------

    private bool ImOstblock(string ziel) => K.Regeln.Berge[ziel].Laender.Any(l => Expeditionsregeln.Damals(l, 1980) is var d && (d == "Sowjetunion" || d is "Polen" or "Slowakei" or "Tschechien" or "Bulgarien" or "Rumänien"));
    /// <summary>
    /// Selbst hinausfahren kann man nur mit einer der wenigen Expeditionen, die das Land im Jahr erlaubt. Lädt jemand aus dem Westen ein, wird der Pass einmal geprüft, und die zehn Besten bekommen ihn viel eher. Aus der DDR darf bis 1989 niemand hinaus, in die Sowjetunion und nach China lässt der Staat nur, wen er selbst schickt.
    /// </summary>
    public bool PassKlappt(int wer, int fragt, string ziel, DateOnly von)
    {
        var p = R.Staat.GetProperty("pass"); if (von.Year > I(p, "bis")) return true; string land = Herkunft(wer); if (land is not ("Polen" or "Tschechoslowakei" or "DDR") || ImOstblock(ziel)) return true; if (land == "DDR") return false; int[] jahre = p.GetProperty("jahre").EnumerateArray().Select(x => x.GetInt32()).ToArray(); int i = Math.Max(0, Array.FindLastIndex(jahre, j => j <= von.Year));
        if (wer != fragt && Herkunft(fragt) == land) return true; if (wer != fragt) return Fest("pass", wer, von) < p.GetProperty(land).GetProperty(_pass.Contains(wer) ? "beste" : "andere")[i].GetDouble();
        if (!P.Berg(ziel).Expedition) return false; double imJahr = R.Staat.GetProperty("westen_im_jahr").GetProperty(land)[i].GetDouble(); int alle = imJahr >= 1 ? 1 : (int)Math.Round(1 / imJahr); if (von.Year % alle != 0) return false; int schon = 0; foreach (int nr in _exp.Keys) if (K.Fahrten.Finde(nr) is { } f && f.Abreise.Year == von.Year && f.Leiter != wer && f.Art == Fahrtart.Expedition && !ImOstblock(f.Ziel) && Herkunft(f.Leiter) == land) schon++; return schon < Math.Max(1, (int)imJahr);
    }

    // ---- Im Westen bleiben (P187) -----------------------------------------------------------------------------------------------------------------------------------------

    /// <summary>Wer gerade in einem westlichen Land ist, kann einfach nicht heimfahren. Der Spieler entscheidet selbst, die anderen riskieren es selten und nie mit Partner oder Kindern.</summary>
    private void BleibenSie(Fahrt f)
    {
        var d = R.Staat.GetProperty("im_westen_bleiben"); if (K.Heute.Year > I(d, "bis")) return; if (d.GetProperty("laender").EnumerateArray().Select(x => x.GetString()!).FirstOrDefault(l => K.Regeln.Berge[f.Ziel].Laender.Contains(l)) is not { } land) return;
        foreach (int w in f.Leute) { if (!K.Bestand.Lebt(w) || Herkunft(w) is not ("Sowjetunion" or "Polen" or "Tschechoslowakei" or "DDR")) continue; if (w == K.Spieler && SelbstDran(w)) { K.Fragen.Stelle("expeditionen/westen", Text("frage_westen", ("land", Ruhm.Ruhmtexte.Land(land))), new[] { Text("westen_bleiben"), Text("westen_heim") }, 1, 1, K.Heute.AddDays(1), 0, f.Nr, land); continue; } if (K.Beziehungen.HatPartner(w) || K.Beziehungen.Kinder(w) > 0) continue; double mal = Ist(w, "waghalsig") || Ist(w, "abenteuerlustig") ? d.GetProperty("mutig_mal").GetDouble() : Ist(w, "vorsichtig") ? d.GetProperty("vorsichtig_mal").GetDouble() : 1; if (Fest("westen", w, K.Heute) < d.GetProperty("anteil").GetDouble() * mal) BleibtImWesten(w, land); }
    }
    /// <summary>Danach wohnt er dort, und es gelten die Regeln dieses Landes. Er fängt als Hilfsarbeiter an, und sein Geld zuhause ist weg.</summary>
    private void BleibtImWesten(int wer, string land) { if (!K.Leute.ZiehtInsLand(wer, Landeskennung(land))) return; K.Geld.BeginneMit(wer, Geld.Berufe.Hilfsarbeit, 0); Melde(new ImWestenGeblieben(wer, land)); }
}
