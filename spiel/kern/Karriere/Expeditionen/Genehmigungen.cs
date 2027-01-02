using System.Globalization;
using System.Text.Json.Nodes;

namespace MountainMaster.Kern.Karriere.Expeditionen;

// Genehmigungen beantragen, bekommen, umbuchen und verlieren (P12, P75, P185, P247, P288)
public sealed partial class Expeditionsthema
{
    private sealed class Antrag { public int Fahrt, Preis, Gestellt, Von, Bis; public string Land = "", Ziel = ""; public Platzart Platz; public Reisezeit Saison; public bool Erteilt, Umgebucht; /// <summary>Der letzte Tag, an dem sie gilt, 0 für eine ganze Saison.</summary>
        public int Ende; }
    private readonly SortedDictionary<int, Antrag> _antrag = new(); private int _entscheidAm;
    /// <summary>In welchem Land jemand gesperrt ist, bis wann, was er noch zahlen muss und das wievielte Mal.</summary>
    private sealed class Sperre { public string Land = ""; public int Bis, Offen, Mal; }
    private readonly SortedDictionary<int, List<Sperre>> _sperre = new();

    private void VerbindeGenehmigungen()
    {
        Faellig("expeditionen/entscheid", _ => Entscheide()); Faellig("expeditionen/darf", v => DarfErLos((int)v.Zahl));
        Auf<FahrtGeplant>(m => { if (m.Fahrt.Von is "planung" or "expeditionen") MerkeDarf(m.Fahrt); }); K.Fragen.BeiAntwort("expeditionen/umbuchen", (q, wahl) => { if (Geplant((int)q.Zahl) is not { } f || !_antrag.TryGetValue(f.Nr, out var a)) return; if (wahl == 0) { Umbuchen(f, DateOnly.ParseExact(q.Angabe, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture), true); return; } _antrag.Remove(f.Nr); ZahltGebuehr(f, a.Preis); Beantrage(f.Nr); });
        Auf<FahrtVerschoben>(m => { MerkeDarf(m.Fahrt); Umbuchen(m.Fahrt, m.Alt); }); Auf<LeiterWechsel>(m => NeuerLeiter(m.Fahrt)); Auf<KommtDazu>(m => { if (!DarfLos(m.Fahrt.Nr)) MerkeDarf(m.Fahrt); });
        Auf<ReisetageAnders>(m => { if (_antrag.TryGetValue(m.Fahrt.Nr, out var a)) a.Bis = m.Fahrt.Rueckkehr.DayNumber; });
        Auf<FahrtGeplatzt>(m => GebuehrWeg(m.Fahrt));
        // Wer leer ausgeht, hat dieselben Wege wie der Spieler (P288, REDWM 16)
        Auf<GenehmigungEntschieden>(m => { if (!m.Erteilt && Geplant(m.FahrtNr) is { Von: "expeditionen" or "planung" } f && !SelbstDran(f.Leiter)) LeerAusgegangen(f); }); Auf<FahrtVorbei>(m => { _antrag.Remove(m.Fahrt.Nr); _dach.Remove(m.Fahrt.Nr); }); Auf<JahrBeginnt>(_ => { NeueSperren(); ZahltStrafen(); }); Auf<Gestorben>(m => _sperre.Remove(m.Wer));
        K.Fragen.BeiAntwort("expeditionen/antrag", (q, wahl) => { if (Geplant((int)q.Zahl) is { } f) NachAntrag(f, q.Angabe.Split(' ')[wahl]); });
        K.Fragen.BeiAntwort("expeditionen/leer", (q, wahl) => { if (Geplant((int)q.Zahl) is not { } f) return; var a = q.Angabe.Split(' '); if (a[wahl].StartsWith("frei:", StringComparison.Ordinal)) { var ab = DateOnly.FromDayNumber(int.Parse(a[wahl][5..], CultureInfo.InvariantCulture)); if (ab < K.Heute || K.Fahrten.Verschiebe(f, ab).Count > 0) K.Fahrten.SageAb(f, Platzgrund.KeineGenehmigung); } else NachAntrag(f, a[wahl]); });
    }

    /// <summary>Beim Laden und beim Bauen der Welt rechnet das Geld schon, bevor der Ruhm und dieses Thema so weit sind.</summary>
    private bool _da;

    // ---- Fragen --------------------------------------------------------------------------------------------------------------------------------------------

    private string Herkunft(int wer) => R.Herkunft(Wer(wer), K.Regeln.LandDeutsch(Wer(wer).Land), K.Heute.Year);
    private Erlaubnisregel Regel(int wer, string ziel, DateOnly tag, int leute, int hochtraeger = 0) => R.Erlaubnis(K.Regeln.Berge[ziel], tag, wer == 0 ? "" : Herkunft(wer), leute, hochtraeger);
    public Genehmigungsauskunft Genehmigung(string ziel, DateOnly tag, int leute) => Als(Regel(0, ziel, tag, leute));
    private static Genehmigungsauskunft Als(Erlaubnisregel r) => new(r.Stand, r.VorlaufMonate, r.Preis, r.Land, r.Wochen);
    /// <summary>Was für diesen Leiter gilt: seine Herkunft, ob er dort gesperrt ist, ob man ihn einlädt und ob der Platz noch frei ist.</summary>
    public Genehmigungsauskunft Genehmigung(int wer, string ziel, DateOnly tag, int leute, int hochtraeger = 0)
    {
        var r = Regel(wer, ziel, tag, leute, hochtraeger); if (_halbe.Count > 0) r = r with { Preis = (int)Math.Round(r.Preis * Gebuehrteil(wer, ziel, tag)) }; if (r.Stand == Genehmigungsstand.Unnoetig && r.Land.Length == 0) return Als(r); if (r.Stand != Genehmigungsstand.Gesperrt && Gesperrt(wer, r.Land, tag) || r.Einladung && !Eingeladen(wer, r.Land, tag)) return Als(r) with { Stand = Genehmigungsstand.Gesperrt };
        return r.Stand == Genehmigungsstand.Noetig && r.Platz != Platzart.Frei && WerHatPlatz(ziel, r, tag, tag.AddDays(90), 0) is not null ? Als(r) with { Stand = Genehmigungsstand.Vergeben } : Als(r);
    }
    /// <summary>In die Sowjetunion darf der Ostblock auf Einladung seiner eigenen Verbände. Sonst lädt man einen Leiter ein, den man dort kennt. ANNAHME: ab dem Ansehen, ab dem auch Fremde im Ausland zuhören (P84). In den Lagern im Pamir nehmen sie ab 1974 jeden auf.</summary>
    private bool Eingeladen(int wer, string land, DateOnly tag) => land == "Sowjetunion" ? tag.Year >= 1974 || R.Ostblock(Herkunft(wer), tag.Year) : !_da || K.Ruhm.Gehoer(wer) >= R.EinladungAb;
    private bool Gesperrt(int wer, string land, DateOnly tag) => _sperre.TryGetValue(wer, out var l) && l.Any(s => s.Land == land && (s.Bis > tag.DayNumber || s.Offen > 0));

    public bool DarfLos(int fahrtNr)
    {
        if (_antrag.TryGetValue(fahrtNr, out var a) && a.Erteilt || _heimlich.ContainsKey(fahrtNr) || DachGilt(fahrtNr) || _exp.TryGetValue(fahrtNr, out var e) && e.Marken.ContainsKey("besuch")) return true; if (K.Fahrten.Finde(fahrtNr) is not { } f) return false; if (K.Leute.Startexpedition(fahrtNr) is { } s && s.Stand != "antrag_laeuft") return true;
        return Regel(f.Leiter, f.Ziel, f.Abreise, f.Leute.Count) is { Stand: Genehmigungsstand.Unnoetig } r && !f.Leute.Any(w => Gesperrt(w, r.Land, f.Abreise)) || Verschlossen(f.Leiter);
    }
    private bool Beantragt(int nr) => _antrag.ContainsKey(nr);

    /// <summary>Wer den Platz an diesem Berg zu dieser Zeit schon hat, nichts, wenn er frei ist.</summary>
    private Antrag? WerHatPlatz(string ziel, Erlaubnisregel r, DateOnly ab, DateOnly bis, int ausser)
    {
        if (r.Platz == Platzart.Frei) return null; int von = ab.DayNumber, zu = bis.DayNumber; var saison = R.Saison(ab); int gebiet = K.Regeln.Berge[ziel].Gebiet; foreach (var a in _antrag.Values)
        {
            if (!a.Erteilt || a.Fahrt == ausser || a.Land != r.Land) continue; bool zugleich = a.Von <= zu && von <= a.Bis;
            if (r.Platz switch { Platzart.BergUndSaison => a.Ziel == ziel && a.Saison == saison && Math.Abs(a.Von - von) < 200, Platzart.Gebirgsgruppe => zugleich && K.Regeln.Berge[a.Ziel].Gebiet == gebiet, Platzart.BergGleichzeitig => zugleich && a.Ziel == ziel, _ => a.Ziel == ziel && Math.Abs(a.Von - von) < 10 }) return a;
        }
        return null;
    }
    /// <summary>Hält dieser Leiter an diesem Berg schon einen Platz? Einen zweiten bekommt er nicht.</summary>
    private bool HatSchon(Fahrt f, Erlaubnisregel r) => r.Platz != Platzart.Frei && _antrag.Values.Any(a => a.Fahrt != f.Nr && a.Ziel == f.Ziel && a.Land == r.Land && K.Fahrten.Finde(a.Fahrt)?.Leiter == f.Leiter);
    /// <summary>Wird ein Antrag für diese Abreise sicher abgelehnt? Zu spät, zu früh, gesperrt, zu viele Leute, nicht eingeladen, oder er hält dort schon einen Platz.</summary>
    private bool KeineChance(Fahrt f, Erlaubnisregel r, DateOnly ab) => r.Stand == Genehmigungsstand.Gesperrt || ab.AddMonths(-r.VorlaufMonate) < K.Heute || ab > K.Heute.AddYears(R.AntragJahre) || f.Leute.Count > r.Hoechstens || ZuLang(f, r) || f.Leute.Any(w => Gesperrt(w, r.Land, ab)) || r.Einladung && !Eingeladen(f.Leiter, r.Land, ab) || HatSchon(f, r);
    /// <summary>Sie gilt nur so viele Wochen ab dem ersten Tag des Anmarschs (P185, REDWM 50).</summary>
    private bool ZuLang(Fahrt f, Erlaubnisregel r) => r.Wochen > 0 && Bergtage(f) > r.Wochen * 7;
    private static int Ende(Fahrt f, Erlaubnisregel r) => r.Wochen > 0 ? f.BergAb.AddDays(r.Wochen * 7 - 1).DayNumber : 0;
    /// <summary>Der nächste Termin, für den er jetzt einen Antrag stellen kann, an dem der Platz frei ist und das Land noch Genehmigungen gibt, in den nächsten drei Jahren.</summary>
    private DateOnly? NaechsterFreier(Fahrt f, int abMonat)
    {
        var gut = K.Zeit.GuteMonate(f.Ziel); int lang = f.Rueckkehr.DayNumber - f.Abreise.DayNumber; for (int m = abMonat; m <= 12 * R.AntragJahre; m++)
        {
            var ab = f.Abreise.AddMonths(m); if (ab > K.Heute.AddYears(R.AntragJahre)) break; if (!gut.Contains(ab.AddDays(30).Month)) continue; var r = Regel(f.Leiter, f.Ziel, ab, f.Leute.Count); if (r.Stand != Genehmigungsstand.Unnoetig && KeineChance(f, r, ab) || WerHatPlatz(f.Ziel, r, ab, ab.AddDays(lang), f.Nr) is not null || f.Leute.Any(w => !K.Fahrten.Frei(w, ab, ab.AddDays(lang), f))) continue; return ab;
        }
        return null;
    }

    /// <summary>Dürfen dort noch mehr Leute mit? Manche Länder und die Trekkingberge haben eine Höchstzahl (REDWM 57).</summary>
    public bool PlatzImTeam(Fahrt f) => _heimlich.ContainsKey(f.Nr) || K.Leute.Startexpedition(f.Nr) is not null || f.Leute.Count < HoechstensLeute(f.Leiter, f.Ziel, f.Abreise) && NochPlatz(f);
    /// <summary>Der letzte Tag, an dem sie gilt, auch für ein eigenes Team auf fremder Genehmigung. null für eine ganze Saison oder ohne eine (WM-FUNDE 1).</summary>
    public DateOnly? GiltBis(int fahrtNr) => !_heimlich.ContainsKey(fahrtNr) && _antrag.TryGetValue(Mitlauf(fahrtNr)?.Dach ?? fahrtNr, out var a) && a.Ende > 0 ? DateOnly.FromDayNumber(a.Ende) : null;
    public int HoechstensLeute(int leiter, string ziel, DateOnly tag) => Regel(leiter, ziel, tag, 1).Hoechstens;
    /// <summary>Braucht man hier einen Bergführer, und es ist keiner dabei (REDWM 49)?</summary>
    public bool FuehrerFehlt(string ziel, DateOnly tag, IEnumerable<int> leute) => Regel(0, ziel, tag, 1).Fuehrer && !leute.Any(w => K.Bestand.Lebt(w) && K.Geld.Beruf(w) == Geld.Berufe.Bergfuehrer);

    // ---- Beantragen (P185, P288) ------------------------------------------------------------------------------------------------------------------------------

    public void Beantrage(int fahrtNr)
    {
        if (Geplant(fahrtNr) is not { } f || _antrag.ContainsKey(fahrtNr) || DarfLos(fahrtNr)) return;
        // Hat ihm schon jemand einen Platz zugesagt, geht er auf dessen Genehmigung. Gefragt wird nur, wenn das nicht passt (WM-NACHFIX N25)
        if (SelbstDran(f.Leiter)) LoeseEin(f); if (DarfLos(fahrtNr)) return;
        // Der Spieler entscheidet selbst, ob er den Antrag stellt oder es ohne versucht
        if (SelbstDran(f.Leiter)) { FrageAntrag(f); return; } StelleAntrag(f);
    }
    private void StelleAntrag(Fahrt f)
    {
        var r = Regel(f.Leiter, f.Ziel, f.Abreise, f.Leute.Count, Von(f.Nr)?.HochtraegerZahl ?? 0); if (r.Stand == Genehmigungsstand.Unnoetig) return; bool start = K.Leute.Startexpedition(f.Nr) is not null;
        // Andere planen von sich aus nicht länger, als sie gilt
        if (!start && !SelbstDran(f.Leiter) && ZuLang(f, r)) K.Fahrten.Verschiebe(f, f.Abreise, r.Wochen * 7);
        // Zu spät, zu früh, gesperrt, zu viele Leute, nicht eingeladen, oder er hält dort schon einen Platz: Dann gibt es keine
        if (!start && KeineChance(f, r, f.Abreise)) { Abgelehnt(f); return; }
        // Reicht das Geld nicht für die Gebühr, fragt er zuerst einen, der schon eine hat (P235)
        if (!start && !SelbstDran(f.Leiter) && !KannGebuehr(f, r) && FragtBeiAnderen(f)) return;
        _antrag[f.Nr] = new Antrag { Fahrt = f.Nr, Land = r.Land, Ziel = f.Ziel, Preis = (int)Math.Round(r.Preis * Gebuehrteil(Verantwortlich(f), f.Ziel, f.Abreise)), Platz = r.Platz, Gestellt = K.Heute.DayNumber, Von = f.Abreise.DayNumber, Bis = f.Rueckkehr.DayNumber, Saison = R.Saison(f.Abreise), Ende = Ende(f, r) }; if (_exp.TryGetValue(f.Nr, out var x)) x.Marken["antrag"] = 1;
        // Entschieden wird am Ende des Monats, über alle Anträge aus diesem Monat
        var ende = new DateOnly(K.Heute.Year, K.Heute.Month, 1).AddMonths(1); if (_entscheidAm != ende.DayNumber) { _entscheidAm = ende.DayNumber; Merke(ende, "expeditionen/entscheid"); }
    }
    private void Entscheide()
    {
        // Wer zuerst kommt, bekommt den Platz. Im selben Monat gehen Staat und Verein vor, danach zählt das höhere Ansehen des Leiters
        int Vor(Fahrt f) => _exp.TryGetValue(f.Nr, out var x) && x.Geber.Length > 0 || Verschlossen(f.Leiter) ? 0 : 1; var neu = _antrag.Values.Where(a => !a.Erteilt).Select(a => (A: a, F: Geplant(a.Fahrt)!)).Where(x => x.F is not null).OrderBy(x => Vor(x.F)).ThenByDescending(x => K.Ruhm.Ansehen(x.F.Leiter)).ThenBy(x => x.A.Fahrt).ToArray();
        foreach (var (a, f) in neu)
        {
            var r = Regel(f.Leiter, f.Ziel, f.Abreise, f.Leute.Count, Von(f.Nr)?.HochtraegerZahl ?? 0); bool start = K.Leute.Startexpedition(f.Nr) is not null; if (!start && (r.Stand == Genehmigungsstand.Gesperrt || WerHatPlatz(f.Ziel, r with { Platz = a.Platz }, f.Abreise, f.Rueckkehr, f.Nr) is not null)) { _antrag.Remove(f.Nr); Abgelehnt(f); continue; }
            a.Erteilt = true; Melde(new GenehmigungEntschieden(f.Nr, true)); if (_exp.TryGetValue(f.Nr, out var x)) Melde(new ExpeditionAngekuendigt(f.Nr, x.Geber)); if (f.Leute.Contains(K.Spieler) && K.SpielerLebt) Sage(Text(a.Preis > 0 ? "antrag_ja" : "antrag_ja_frei", ("land", Landwort(a.Land)), ("ziel", Berg(f.Ziel)), ("monat", Monat(f.Abreise)), ("jahr", f.Abreise.Year), ("m", a.Preis)), f.Leiter);
        }
    }
    /// <summary>Hat der Leiter seinen Teil der Gebühr? Alle zahlen gleich viel, wenn niemand anders zahlt.</summary>
    private bool KannGebuehr(Fahrt f, Erlaubnisregel r) => r.Preis <= 0 || GeberVon(f.Nr).Length > 0 || K.Geld.Konto(f.Leiter) - K.Planung.Zurueckgelegt(f.Leiter) >= r.Preis / (double)Math.Max(1, f.Leute.Count);
    private static string Landwort(string land) => Ruhm.Ruhmtexte.Land(land);
    private void Abgelehnt(Fahrt f, bool schonGesagt = false)
    {
        if (!SelbstDran(f.Leiter)) { if (!schonGesagt && f.Leute.Contains(K.Spieler) && K.SpielerLebt) Sage(Text("antrag_nein", ("wer", Name(f.Leiter)), ("ziel", Berg(f.Ziel))), f.Leiter); Melde(new GenehmigungEntschieden(f.Nr, false)); return; }
        FrageLeer(f);
    }

    /// <summary>Er sieht Land, Preis und wann die Antwort kommt. Ist es zu spät oder zu, steht das dabei, und er hat die Wahl aus P288 und P281.</summary>
    private void FrageAntrag(Fahrt f)
    {
        var r = Regel(f.Leiter, f.Ziel, f.Abreise, f.Leute.Count, Von(f.Nr)?.HochtraegerZahl ?? 0); if (KeineChance(f, r, f.Abreise) || WerHatPlatz(f.Ziel, r, f.Abreise, f.Rueckkehr, f.Nr) is not null) { FrageLeer(f); return; }
        // Hat schon jemand eine, kann er auch den fragen, statt selbst zu zahlen (P235)
        var l = new List<(string A, TextRef T)> { ("antrag", Text("beantragen")), ("heimlich", Ohne(f)) }; if (r.Preis > 0 && WerKoennteMitnehmen(f) is { } g) l.Add(("team", Text("fragt_leiter", ("wer", Name(g.Leiter))))); l.Add(("ab", Text("fehlt_absagen")));
        K.Fragen.Stelle("expeditionen/antrag", Text(r.Preis > 0 ? "frage_antrag" : "frage_antrag_frei", ("ziel", Berg(f.Ziel)), ("land", Landwort(r.Land)), ("m", r.Preis), ("monate", r.VorlaufMonate)), l.Select(y => y.T).ToArray(), 0, 0, Spaetestens(f, r), 0, f.Nr, string.Join(' ', l.Select(y => y.A)));
    }
    private DateOnly Spaetestens(Fahrt f, Erlaubnisregel r) { var bis = f.Abreise.AddMonths(-r.VorlaufMonate); var bald = K.Heute.AddDays(14); return bis < bald ? bis < K.Heute ? K.Heute : bis : bald; }
    /// <summary>Dieselbe Rechnung wie am Berg: mit den anderen Expeditionen, die dann dort sind, mit seinem eigenen Anteil an der Strafe und mit der Sperre, die ihn selbst trifft (REDWM 59, 60).</summary>
    private TextRef Ohne(Fahrt f)
    {
        var wo = Wo(f.Leiter, f.Ziel, f.Abreise); int wer = f.Leiter, strafe = (int)Math.Ceiling(Expeditionsregeln.Geldstrafe(Gebuehr(f), f.Abreise.Year) / (double)Math.Max(1, f.Leute.Count)), jahre = _sperre.TryGetValue(wer, out var s) && s.Any(x => x.Land == Strafland(f, wo) && x.Mal > 0) ? R.SperreNochEinmal : R.SperreJahre;
        return Text(strafe > 0 ? wo == Heimlichkeit.Grenze ? "ohne_gehen_haft" : "ohne_gehen" : "ohne_gehen_frei", ("prozent", (int)Math.Round(100 * R.Erwischt(wo, AndereDort(f), (Von(f.Nr)?.HochtraegerZahl ?? 0) > 0))), ("m", strafe), ("jahre", jahre), ("tage", R.HaftTage));
    }
    /// <summary>So viele andere Expeditionen sind an seinem ersten Tag am Berg voraussichtlich auch dort.</summary>
    private int AndereDort(Fahrt f) => K.Fahrten.Alle.Count(x => x.Nr != f.Nr && x.Ziel == f.Ziel && x.Art == Fahrtart.Expedition && x.Stand != Fahrtstand.Rueckreise && x.BergAb <= f.BergAb && f.BergAb <= x.BergBis);
    private void FrageLeer(Fahrt f)
    {
        var r = Regel(f.Leiter, f.Ziel, f.Abreise, f.Leute.Count); var l = new List<(string A, TextRef T)>(); if (NaechsterFreier(f, 1) is { } frei) l.Add(("frei:" + frei.DayNumber.ToString(CultureInfo.InvariantCulture), Text("naechster_termin", ("monat", Monat(frei)), ("jahr", frei.Year)))); var hat = WerHatPlatz(f.Ziel, r, f.Abreise, f.Rueckkehr, f.Nr); if (WerKoennteMitnehmen(f) is { } g) l.Add(("team", Text("fragt_leiter", ("wer", Name(g.Leiter))))); l.Add(("heimlich", Ohne(f))); l.Add(("ab", Text("fehlt_absagen")));
        if (ZuLang(f, r)) l.Insert(0, ("kuerzer", Text("kuerzer_bleiben", ("wochen", r.Wochen)))); int begleiter = f.Leute.FirstOrDefault(w => w != f.Leiter && Gesperrt(w, r.Land, f.Abreise)); if (begleiter != 0) l.Insert(0, ("ohne:" + begleiter.ToString(CultureInfo.InvariantCulture), Text("ohne_ihn", ("wer", Name(begleiter)))));
        string warum = HatSchon(f, r) ? "leer_schon" : hat is not null ? "leer_vergeben" : Gesperrt(f.Leiter, r.Land, f.Abreise) ? "leer_strafe" : r.Stand == Genehmigungsstand.Gesperrt ? "leer_zu" : r.Einladung && !Eingeladen(f.Leiter, r.Land, f.Abreise) ? "leer_einladung" : begleiter != 0 ? "leer_begleiter" : f.Leute.Count > r.Hoechstens ? "leer_leute" : ZuLang(f, r) ? "leer_dauer" : f.Abreise > K.Heute.AddYears(R.AntragJahre) ? "leer_frueh" : "leer_spaet"; int ab = l.Count - 1; K.Fragen.Stelle("expeditionen/leer", Text(warum, ("ziel", Berg(f.Ziel)), ("land", Landwort(r.Land)), ("monate", r.VorlaufMonate), ("zahl", r.Hoechstens), ("wochen", r.Wochen), ("wer", begleiter == 0 ? "" : Name(begleiter)), ("jahre", R.AntragJahre)), l.Select(y => y.T).ToArray(), l[0].A is "team" or "heimlich" or "ab" ? ab : 0, ab, K.Heute.AddDays(14), 0, f.Nr, string.Join(' ', l.Select(y => y.A)));
    }
    private void NachAntrag(Fahrt f, string was)
    {
        if (DarfLos(f.Nr)) return;      // inzwischen hat er eine
        if (was.StartsWith("ohne:", StringComparison.Ordinal)) { K.Fahrten.Heraus(f, int.Parse(was[5..], CultureInfo.InvariantCulture), Ausfallgrund.DarfNicht); if (f.Stand == Fahrtstand.Geplant) Beantrage(f.Nr); return; }
        switch (was)
        {
            case "kuerzer": if (Regel(f.Leiter, f.Ziel, f.Abreise, f.Leute.Count).Wochen is > 0 and var wochen) K.Fahrten.Verschiebe(f, f.Abreise, wochen * 7); Beantrage(f.Nr); break;
            case "antrag": StelleAntrag(f); break; case "heimlich": GehtHeimlich(f); break; case "ab": K.Fahrten.SageAb(f, Platzgrund.KeineGenehmigung); break;
            case "team":
                // Er fragt den, der den Platz hat, ob sein eigenes Team mitkann (P235)
                if (WerKoennteMitnehmen(f) is not { } g || !FrageEigenesTeam(g.Nr, f.Nr)) { Sage(Text("eigenes_team_nein"), 0); FrageLeer2(f); } break;
        }
    }
    /// <summary>Auch das ging nicht. Jetzt bleiben nur noch ein anderer Termin, ohne Genehmigung oder absagen.</summary>
    private void FrageLeer2(Fahrt f)
    {
        var l = new List<(string A, TextRef T)>(); if (NaechsterFreier(f, 1) is { } frei) l.Add(("frei:" + frei.DayNumber.ToString(CultureInfo.InvariantCulture), Text("naechster_termin", ("monat", Monat(frei)), ("jahr", frei.Year)))); l.Add(("heimlich", Ohne(f))); l.Add(("ab", Text("fehlt_absagen"))); K.Fragen.Stelle("expeditionen/leer", Text("leer_vergeben", ("ziel", Berg(f.Ziel))), l.Select(y => y.T).ToArray(), 0, l.Count - 1, K.Heute.AddDays(14), 0, f.Nr, string.Join(' ', l.Select(y => y.A)));
    }
    /// <summary>
    /// Ein anderer Leiter hat keine Genehmigung bekommen. Zuerst fragt er den, der den Platz hat, ob sein Team mitkann (P235), denn so kann er gleich in dieser Saison fahren (ANNAHME). Sonst der nächste freie Termin, für den er einen Antrag stellen kann, dann heimlich, wenn er der Typ dafür ist. Sonst sagt er ab und sucht sich ein anderes Ziel (P288).
    /// </summary>
    private void LeerAusgegangen(Fahrt f)
    {
        if (FragtBeiAnderen(f)) return; if (NaechsterFreier(f, 1) is { } frei && K.Planung.VerschiebeAuf(f.Nr, frei)) return;
        if (!(_exp.TryGetValue(f.Nr, out var x) && x.Geber.Length > 0) && !f.Leute.Contains(K.Spieler) && MachtHeimlich(f.Leiter, f.Ziel, f.Abreise, true)) { GehtHeimlich(f); return; } K.Fahrten.SageAb(f, Platzgrund.KeineGenehmigung);
    }

    // ---- Was mit der Genehmigung passiert -------------------------------------------------------------------------------------------------------------------------

    private void MerkeDarf(Fahrt f) { if (f.Stand == Fahrtstand.Geplant && !Firmenfahrt(f.Nr) && !DarfLos(f.Nr)) { var tag = f.Abreise.AddDays(-1); Merke(tag > K.Heute ? tag : K.Heute, "expeditionen/darf", 0, f.Nr); } }
    /// <summary>Ohne Genehmigung fährt auch der Sturste nicht, außer er versucht es heimlich (P247, P281).</summary>
    private void DarfErLos(int nr) { if (Geplant(nr) is { } f && f.Abreise <= K.Heute.AddDays(1) && !DarfLos(nr)) K.Fahrten.SageAb(f, Platzgrund.KeineGenehmigung); }

    private bool GeberZahltFuer(Fahrt f, int m) => _exp.TryGetValue(f.Nr, out var x) && x.Geber.Length > 0 && K.Geld.GeberZahlt(x.Geber, f.Nr, m);
    private void ZahltGebuehr(Fahrt f, int m) { if (m > 0 && !GeberZahltFuer(f, m) && K.Bestand.Lebt(f.Leiter) && !Verschlossen(f.Leiter)) K.Geld.Muss(f.Leiter, m, Zahlgrund.Genehmigung); }
    /// <summary>Wird die Fahrt abgesagt, ist die Gebühr weg. Vor dem Zahltag hat sie der Leiter ausgelegt.</summary>
    private void GebuehrWeg(Fahrt f) { if (_dach.Remove(f.Nr, out int dach) && _antrag.TryGetValue(dach, out var ihre)) K.Geld.SetzeKosten(dach, Zahlgrund.Genehmigung, ihre.Preis); /* kommt das Team nicht, zahlt die große Expedition wieder alles */ foreach (int nr in _dach.Where(d => d.Value == f.Nr).Select(d => d.Key).ToArray()) { _dach.Remove(nr); if (Geplant(nr) is { } mit) K.Fahrten.SageAb(mit, Platzgrund.KeineGenehmigung); } if (_antrag.Remove(f.Nr, out var a) && a.Erteilt && K.Geld.Zahltag(f) > K.Heute && K.Leute.Startexpedition(f.Nr) is null) ZahltGebuehr(f, a.Preis); _heimlich.Remove(f.Nr); }

    /// <summary>
    /// Ein anderer leitet. Die Genehmigung bleibt beim Team, außer er selbst bekäme hier keine, weil er gesperrt ist oder das Land für ihn zu ist. War bisher keine nötig und er braucht eine, muss er sie jetzt beantragen (REDWM 19).
    /// </summary>
    private void NeuerLeiter(Fahrt f)
    {
        if (f.Stand != Fahrtstand.Geplant || _heimlich.ContainsKey(f.Nr) || _dach.ContainsKey(f.Nr)) return; if (_antrag.TryGetValue(f.Nr, out var a) && Genehmigung(f.Leiter, f.Ziel, f.Abreise, f.Leute.Count).Stand == Genehmigungsstand.Gesperrt) { _antrag.Remove(f.Nr); if (a.Erteilt) ZahltGebuehr(f, a.Preis); Abgelehnt(f); MerkeDarf(f); return; }
        if (a is null && !DarfLos(f.Nr)) { MerkeDarf(f); Beantrage(f.Nr); }
    }
    /// <summary>
    /// Umbuchen (P247): Für die Hälfte der Gebühr gilt sie ein Jahr später, einmal, wenn der Platz dann frei ist und das Land noch welche gibt. Sonst muss er neu beantragen und voll zahlen.
    /// </summary>
    private void Umbuchen(Fahrt f, DateOnly alt, bool gefragt = false)
    {
        if (!_antrag.TryGetValue(f.Nr, out var a)) { if (f.Stand == Fahrtstand.Geplant && !DarfLos(f.Nr) && f.Von is "planung" or "expeditionen") Beantrage(f.Nr); return; } var r = Regel(f.Leiter, f.Ziel, f.Abreise, f.Leute.Count, Von(f.Nr)?.HochtraegerZahl ?? 0); if (r.Stand == Genehmigungsstand.Unnoetig) { _antrag.Remove(f.Nr); return; }
        void Neu() { (a.Von, a.Bis, a.Saison, a.Platz, a.Ende) = (f.Abreise.DayNumber, f.Rueckkehr.DayNumber, R.Saison(f.Abreise), r.Platz, Ende(f, r)); }
        if (!a.Erteilt) { Neu(); return; } var (geht, kosten) = Umbuchbar(f, a, f.Abreise, f.Rueckkehr); if (geht && kosten == 0) { Neu(); return; }
        // Der Spieler wählt selbst, ob er zahlt oder sie verfallen lässt (P247). Ohne Antwort gilt sie weiter
        if (geht && !gefragt && SelbstDran(f.Leiter)) { var bis = K.Heute.AddDays(14); K.Fragen.Stelle("expeditionen/umbuchen", Text("frage_umbuchen", ("ziel", Berg(f.Ziel)), ("jahr", f.Abreise.Year), ("m", kosten), ("ganz", a.Preis)), new[] { Text("umbuchen_ja", ("m", kosten)), Text("umbuchen_nein") }, 0, 0, bis < f.Abreise ? bis : f.Abreise.AddDays(-1), 0, f.Nr, alt.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture)); return; }
        if (geht) { a.Umgebucht = true; Neu(); ZahltGebuehr(f, kosten); if (f.Leiter == K.Spieler && K.SpielerLebt) Sage(Text("umgebucht", ("ziel", Berg(f.Ziel)), ("jahr", f.Abreise.Year), ("m", kosten)), 0); return; }
        _antrag.Remove(f.Nr); ZahltGebuehr(f, a.Preis); Beantrage(f.Nr);
    }
    /// <summary>Gilt eine erteilte Genehmigung auch an diesen Tagen, und was kostet das? In derselben Saison desselben Jahres gilt sie einfach weiter, dafür muss niemand umbuchen.</summary>
    private (bool Geht, int Kosten) Umbuchbar(Fahrt f, Antrag a, DateOnly ab, DateOnly bis)
    {
        var r = Regel(f.Leiter, f.Ziel, ab, f.Leute.Count, Von(f.Nr)?.HochtraegerZahl ?? 0); if (r.Stand != Genehmigungsstand.Noetig || r.Land != a.Land || WerHatPlatz(f.Ziel, r, ab, bis, f.Nr) is not null) return (false, a.Preis);
        if (ab.Year == DateOnly.FromDayNumber(a.Von).Year && R.Saison(ab) == a.Saison) return (true, 0); return (!a.Umgebucht, a.Umgebucht ? a.Preis : (int)Math.Round(a.Preis * R.UmbuchenAnteil));
    }
    public Umbuchung? WennVerschoben(int fahrtNr, DateOnly ab) => Geplant(fahrtNr) is { } f && _antrag.TryGetValue(fahrtNr, out var a) && a.Erteilt && Umbuchbar(f, a, ab, ab.AddDays(f.Rueckkehr.DayNumber - f.Abreise.DayNumber)) is var (geht, kosten) && !(geht && kosten == 0) ? new Umbuchung(geht, kosten) : null;

    /// <summary>Eine neue Sperre gilt ab dem 1. Januar. Genehmigungen dafür verfallen, die Gebühr kommt zurück. Wer schon am Berg ist, darf zu Ende klettern (P75).</summary>
    private void NeueSperren() { foreach (var a in _antrag.Values.ToArray()) if (Geplant(a.Fahrt) is { } f && Regel(f.Leiter, f.Ziel, f.Abreise, f.Leute.Count).Stand == Genehmigungsstand.Gesperrt) { _antrag.Remove(f.Nr); K.Geld.GebuehrZurueck(f.Nr, a.Erteilt ? a.Preis : 0, a.Umgebucht && a.Erteilt ? (int)Math.Round(a.Preis * R.UmbuchenAnteil) : 0); if (f.Leute.Contains(K.Spieler) && K.SpielerLebt) Sage(Text("neue_sperre", ("land", Landwort(a.Land)), ("ziel", Berg(f.Ziel))), f.Leiter); Abgelehnt(f, true); } }

    // ---- Vor Ort umschreiben lassen (P185) ---------------------------------------------------------------------------------------------------------------------------

    /// <summary>Geht am eigenen Berg nichts mehr, kann man ab 1980 einen anderen im selben Land beantragen. Das Amt braucht drei Tage, mit Funk einen mehr, ohne Funk so viele, wie der Anmarsch dauert.</summary>
    public Umschreibung Umschreiben(int fahrtNr, string ziel)
    {
        if (K.Fahrten.Finde(fahrtNr) is not { } f || !_antrag.TryGetValue(fahrtNr, out var a) || !a.Erteilt || K.Heute.Year < R.Umschreiben.Ab) return new(false, 0, 0); var alt = Regel(f.Leiter, f.Ziel, K.Heute, f.Leute.Count); var r = Regel(f.Leiter, ziel, K.Heute, f.Leute.Count, Von(fahrtNr)?.HochtraegerZahl ?? 0);
        if (r.Land != a.Land || r.Einladung || alt.Gebiet || r.Stand != Genehmigungsstand.Noetig || r.Platz != Platzart.Frei && WerHatPlatz(ziel, r, K.Heute, f.Rueckkehr, fahrtNr) is not null) return new(false, 0, 0); int tage = R.Umschreiben.Amt + (f.Leute.Count >= K.Kern.Basislagerregeln.FunkAbLeuten ? R.Umschreiben.Funk : (int)Math.Ceiling(K.Zeit.Anmarsch(f.Ziel, K.Heute.Year).Gehtage)); return new(true, tage, Math.Max(0, r.Preis - a.Preis));
    }
    public bool SchreibeUm(int fahrtNr, string ziel) { if (Umschreiben(fahrtNr, ziel) is not { Geht: true } u) return false; var f = K.Fahrten.Finde(fahrtNr)!; ZahltGebuehr(f, u.Aufpreis); (_antrag[fahrtNr].Ziel, _antrag[fahrtNr].Preis) = (ziel, _antrag[fahrtNr].Preis + u.Aufpreis); if (f.Leute.Contains(K.Spieler) && K.SpielerLebt) Sage(Text("umgeschrieben", ("ziel", Berg(ziel)), ("tage", u.Tage)), 0); return true; }

    // ---- Gleich weiter zum Nachbarberg (P226, P281) --------------------------------------------------------------------------------------------------------------------

    /// <summary>Er ist schon dort und will an einen Berg in der Nähe. Dafür braucht er keine Genehmigung, lässt seine umschreiben, oder er geht heimlich.</summary>
    public Weiterweg VonHierAus(int fahrtNr, int wer, string ziel, DateOnly ab)
    {
        var r = Regel(wer, ziel, ab, 2); var hier = K.Regeln.Berge[ziel]; if (Gesperrt(wer, r.Land, ab)) return Weiterweg.Nein; if (r.Stand == Genehmigungsstand.Unnoetig || Verschlossen(wer)) return Weiterweg.Frei; bool hat = _antrag.TryGetValue(fahrtNr, out var a) && a.Erteilt && a.Land == r.Land && (a.Ende == 0 || ab.DayNumber < a.Ende);      // sie endet trotzdem am alten Datum
        // Kleine Berge im selben Land sind bei jeder Genehmigung dabei, und wo sie fürs ganze Gebiet gilt, alle offenen in dieser Gegend
        if (r.Stand == Genehmigungsstand.Noetig) { if (hat && (hier.Hoehe <= R.KleinBis || r.Gebiet && K.Regeln.Berge[a!.Ziel].Gebiet == hier.Gebiet || a!.Ziel == ziel)) return Weiterweg.Frei; if (r.VorlaufMonate == 0 && r.Platz == Platzart.Frei && !r.Einladung) return Weiterweg.Frei; if (hat && Umschreiben(fahrtNr, ziel).Geht) return Weiterweg.Umschreiben; }
        return !SelbstDran(wer) && MachtHeimlich(wer, ziel, ab, true) ? Weiterweg.Heimlich : Weiterweg.Nein;
    }
    /// <summary>Er zieht wirklich weiter. Die alte Genehmigung geht mit, oder er hat keine.</summary>
    public void GehtWeiter(int alt, int neu, Weiterweg wie)
    {
        if (K.Fahrten.Finde(neu) is not { } f) return; if (wie == Weiterweg.Heimlich) { GehtHeimlich(f); return; } if (wie == Weiterweg.Umschreiben) SchreibeUm(alt, f.Ziel);
        if (_antrag.TryGetValue(alt, out var a)) { _antrag[neu] = new Antrag { Fahrt = neu, Preis = 0, Gestellt = a.Gestellt, Von = f.Abreise.DayNumber, Bis = f.Rueckkehr.DayNumber, Land = a.Land, Ziel = f.Ziel, Platz = a.Platz, Saison = a.Saison, Erteilt = true, Umgebucht = true, Ende = a.Ende }; K.Geld.SetzeKosten(neu, Zahlgrund.Genehmigung, 0); }
    }

    private void SchreibeGenehmigungen(JsonObject teil)
    {
        teil["entscheid"] = _entscheidAm; teil["antraege"] = new JsonArray(_antrag.Values.Select(a => (JsonNode?)new JsonArray(a.Fahrt, a.Preis, a.Gestellt, a.Von, a.Bis, a.Land, a.Ziel, (int)a.Platz, (int)a.Saison, (a.Erteilt ? 1 : 0) + (a.Umgebucht ? 2 : 0), a.Ende)).ToArray());
        if (_sperre.Count > 0) teil["sperren"] = new JsonArray(_sperre.SelectMany(x => x.Value.Select(s => (JsonNode?)new JsonArray(x.Key, s.Land, s.Bis, s.Offen, s.Mal))).ToArray()); SchreibeHeimlich(teil);
    }
    private void LiesGenehmigungen(JsonObject teil)
    {
        _antrag.Clear(); _sperre.Clear(); _entscheidAm = teil["entscheid"]!.GetValue<int>(); int I(JsonNode? n) => n!.GetValue<int>(); foreach (var a in teil["antraege"]!.AsArray()) _antrag[I(a![0])] = new Antrag { Fahrt = I(a[0]), Preis = I(a[1]), Gestellt = I(a[2]), Von = I(a[3]), Bis = I(a[4]), Land = a[5]!.GetValue<string>(), Ziel = a[6]!.GetValue<string>(), Platz = (Platzart)I(a[7]), Saison = (Reisezeit)I(a[8]), Erteilt = (I(a[9]) & 1) != 0, Umgebucht = (I(a[9]) & 2) != 0, Ende = a.AsArray().Count > 10 ? I(a[10]) : 0 };
        foreach (var s in teil["sperren"]?.AsArray() ?? new JsonArray()) { if (!_sperre.TryGetValue(I(s![0]), out var l)) _sperre[I(s[0])] = l = new(); l.Add(new Sperre { Land = s[1]!.GetValue<string>(), Bis = I(s[2]), Offen = I(s[3]), Mal = I(s[4]) }); } LiesHeimlich(teil);
    }
}
