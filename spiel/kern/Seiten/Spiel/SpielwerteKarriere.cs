using System.Text.Json.Nodes;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Fern;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Seiten.Karriere;
using MountainMaster.Kern.Welt;
using Bergstil = MountainMaster.Kern.Leiten.Expeditionsart;
using Teil = MountainMaster.Kern.Bewegung.Teil;

namespace MountainMaster.Kern.Seiten.Spiel;

// Der Weg vom Leben zuhause an den Berg und zurück (WM-SEITEN B, Anfragen 1, 19, 36, 76, 77, 79). Am Berg gelten dieselben Seiten und dieselben Rechnungen wie bei der einzelnen Tour,
// hier steht nur, woher Berg, Route, Leute und Ausrüstung kommen und was danach zurück in die Welt geht
public sealed partial class Spielwerte
{
    /// <summary>Die laufende Karriere, solange diese Seiten zu einer ihrer Fahrten gehören oder man von zuhause aus einen Berg ansieht.</summary>
    private Karrierewelt? Kw => _z.Fahrt != 0 ? _kern.Karrierewelt : null;
    private bool InKarriere => Kw is not null;
    /// <summary>Zuhause sieht man sich einen Berg nur an, um etwas zu planen.</summary>
    private const int NurAnsehen = -1;
    private Fahrt? MeineFahrt => Kw is { } k && k.SpielerAmBerg is { } f && f.Nr == _z.Fahrt ? f : null;
    private Seitenthema? Th => _kern.Karrierewelt?.Seiten as Seitenthema;
    private Fernregeln? _fernregeln; private Fernregeln FernR => _fernregeln ??= new Fernregeln(_kern.Karriereregeln.Daten["fern"]);

    /// <summary>Ist die eigene Figur mit dieser Fahrt gerade auf den Seiten am Berg?</summary>
    public int Karrierefahrt => Kw is null ? 0 : _z.Fahrt;

    // ---- Was die Karte sagt ------------------------------------------------------------------------------------------------------------------

    private Reisegebiet? _gegend; private Gelaende? _gegendVon;
    /// <summary>Die Gegend, wie diese Welt sie kennt: alle Ziele der Karte und auch die Routen, die erst in dieser Karriere dazukamen.</summary>
    private Reisegebiet Karrieregebiet()
    {
        var bisher = _ziele!.Gebiete.FirstOrDefault(x => x.Karte == _z.Gebiet); if (_kern.Gelaende is not { } g || g.Ordner != _z.Gebiet) return bisher ?? throw new FormatException("gebiet");
        if (_gegend is not null && ReferenceEquals(_gegendVon, g)) return _gegend; var regeln = _kern.Karriereregeln;
        var berge = regeln.Berge.Alle.Select(b => (b, r: g.RoutenAmZiel(b.Id).Select(i => g.Routen[i]).ToArray())).Where(x => x.r.Length > 0 || x.b.Id == _z.Berg).Select(x => new Reiseberg(x.b.Id, x.b.Name, x.b.Hoehe, x.r, false) { Breite = x.b.Breite }).OrderByDescending(b => b.Hoehe).ToArray();
        _gegendVon = g; return _gegend = new Reisegebiet(_z.Gebiet, bisher?.Name ?? "", bisher?.Kartenname ?? regeln.Berge[_z.Berg].Gebietsname, bisher?.Region ?? "", Weltjahr.Erstes, berge);
    }
    /// <summary>Was man in dieser Welt heute kennt, auch was erst in ihr geklettert wurde.</summary>
    private IReadOnlyList<Route> Weltrouten(Reiseberg b, bool hinunter = false) => _kern.Welt is not { } w ? Reiseziele.Bekannte(b, _z.Jahr, hinunter) : b.Routen.Where(r => (w.Jahr.Kennt(r.Nr) || r.NurHier && r.Jahr <= w.Jahr.Jahr) && Reiseziele.Waehlbar(r, hinunter)).OrderBy(r => r.Jahr ?? int.MaxValue).ThenBy(r => r.Nr).ToArray();
    /// <summary>Die bekannten Routen, in der Karriere die dieser Welt, sonst die aus den Büchern.</summary>
    /// <summary>Die reinen Abstiege, die man kennt. Hinauf stehen sie nicht zur Wahl.</summary>
    private IReadOnlyList<Route> Hinunter(Reiseberg b) => InKarriere ? Weltrouten(b, true) : Reiseziele.Bekannte(b, _z.Jahr, true);
    private IReadOnlyList<Route> Bekannte(Reiseberg b) => InKarriere ? Weltrouten(b) : Reiseziele.Bekannte(b, _z.Jahr);

    // ---- Zuhause eine Route aussuchen oder malen -----------------------------------------------------------------------------------------------

    private Zustand? _vorAnsehen; private string _ansehenVon = "";
    /// <summary>Wer wissen will, was man sich in der 3D-Ansicht ausgesucht hat: eine Route der Karte oder eine eigene Linie, null ohne Wahl.</summary>
    private Action<(string Ziel, string Route, Planlinie? Linie)?>? _nachAnsehen;

    /// <summary>Schlägt zuhause die Karte dieses Bergs auf. Nein, wenn es sie hier nicht gibt.</summary>
    /// <param name="von">Die Seite, auf die es danach zurückgeht.</param>
    public string? KarriereAnsehen(string ziel, string route, Planlinie? linie, string von, Action<(string Ziel, string Route, Planlinie? Linie)?> danach)
    {
        if (!Bereit || _kern.Karrierewelt is not { SpielerLebt: true } k || _t.Laeuft || !k.Zeit.ZeigeBerg(ziel)) return null; _vorAnsehen ??= _z; _ansehenVon = von; _nachAnsehen = danach;
        _z = new Zustand { Fahrt = NurAnsehen, Weltsaat = k.Saat, Gebiet = k.Zeit.KarteVon(ziel), Berg = ziel, Route = route, Jahr = Spieljahr(k), Monat = k.Heute.Month, EndgueltigerTod = false, Teams = { new TeamStand { Leute = { k.Spieler } } } };
        if (linie is not null) _z.Linien.Gewaehlt = linie; if (!Berg.Routen.Any(r => r.Id == _z.Route)) _z.Route = Routen(Berg).FirstOrDefault()?.Id ?? "";
        return _kern.Ansicht.Beginne(linie is null ? _z.Route : "") ?? SchliesseAnsicht(null);
    }
    private static int Spieljahr(Karrierewelt k) => Math.Clamp(k.Heute.Year, Weltjahr.Erstes, Weltjahr.Letztes);
    private string SchliesseAnsicht((string, string, Planlinie?)? gewaehlt)
    {
        if (gewaehlt is (_, _, { } linie)) Miss(linie); var danach = _nachAnsehen; _nachAnsehen = null; _z = _vorAnsehen ?? new Zustand(); _vorAnsehen = null; _gegend = null; _gegendVon = null; _kern.VerlasseBerg(); _kern.Ansicht.Vergiss(); danach?.Invoke(gewaehlt); return _ansehenVon;
    }
    /// <summary>Solange die Karte da ist: Über welche anderen Gipfel geht die Linie, und führt sie gerade durch eine Wand? Davon hängt ab, was die Tour wert ist (P193, P316).</summary>
    private void Miss(Planlinie l)
    {
        if (_kern.Gelaende is not { } g || _kern.Welt is not { } w || l.Felder.Length < 2) return; var gipfel = _kern.Tourwertung.Buch; var oben = new List<string>(); int ziel = l.Felder[^1];
        foreach (int f in l.Felder) foreach (int o in g.OrteAmFeld(f)) if (g.Orte[o].Art == "gipfel" && gipfel.Gipfel(o).Id is { Length: > 0 } id && id != _z.Berg && !oben.Contains(id)) oben.Add(id);
        foreach (int f in l.Felder) if (g.Art[f] == Kern.Welt.Gelaende.Klettern) (l.Fels, l.Eis) = (Math.Max(l.Fels, g.Fels[f]), Math.Max(l.Eis, g.Eis[f])); l.Weitere = oben.ToArray(); var r = new Kern.Linien.Linienregeln(_kern.Daten!["linien"]); l.Gerade = l.Eigene && Kern.Linien.Direttissima.Miss(g, l.Felder.Skip(l.Zustieg).ToArray(), ziel, r) is { Gerade: true } d && !Kern.Linien.Direttissima.SchonGemacht(w, d.Wand, ziel, r);
    }
    /// <summary>Wohin die Knöpfe zum Planen und zurück auf den Seiten Route, Linie und Packliste in der Karriere führen, null wie sonst.</summary>
    public string? KarriereSeite(string von, bool weiter)
    {
        if (!InKarriere || _t.Laeuft) return null;
        if (_z.Fahrt == NurAnsehen) return weiter ? SchliesseAnsicht((_z.Berg, _z.Linien.Gewaehlt is null ? _z.Route : "", _z.Linien.Gewaehlt)) : von == Seitennamen.Linie ? Seitennamen.Route : SchliesseAnsicht(null);
        return von switch { Seitennamen.Route or Seitennamen.Linie when weiter => Seitennamen.Packliste, Seitennamen.Linie => Seitennamen.Route, _ => _z.Fahrt == Fuehrt ? NachFuehrung() : Karriereseitennamen.Reise };
    }

    // ---- Am Berg ankommen ------------------------------------------------------------------------------------------------------------------------

    /// <summary>Warum man heute nicht selbst klettert, leer, wenn alles da ist.</summary>
    public string KarriereHindernis(Fahrt f) => _kern.Karrierewelt is { } w && !w.Zeit.HatKarte(f.Ziel) ? "karte" : "";

    /// <summary>
    /// Vom Ende der Straße an: Karte und Welt werden geladen, und bei einer Expedition beginnt der Anmarsch. Fehlt die Karte, rechnet das Spiel die Tour wie bei allen anderen.
    /// </summary>
    public string KarriereZumBerg()
    {
        if (_kern.Karrierewelt is not { SpielerAmBerg: { } f } k) return Karriereseitennamen.Zuhause; if (KarriereHindernis(f).Length > 0 || !Bereit || !_kern.KarriereBetrittBerg()) { _kern.KarriereBergFern(); return NachDerFahrt(); }
        if (Karriereregeln.IstAbenteuer(f.Ziel)) return NimmAbenteuerfahrt(k, f); NimmFahrt(k, f); if (f.Art == Fahrtart.Expedition && !Firma) _ = _kern.KarriereAnmarsch(_z.ErstAnsehen ? null : _kern.Gelaende!.Z[_kern.Ansicht.LinieAus(Planlinie).Start]); return _kern.Marsch is { Angekommen: false } ? Karriereseitennamen.Reise : AnDenFuss(k, f);
    }
    /// <summary>Der Spieler sieht sich die Fahrt nicht an, das Spiel rechnet sie zu Ende.</summary>
    public string KarriereLaufenLassen() { _kern.KarriereBergFern(); return NachDerFahrt(); }
    /// <summary>Wo man nach der Fahrt landet: unterwegs oder schon zuhause.</summary>
    private string NachDerFahrt() => Karriereende ?? (_kern.Karrierewelt is { Lage: not Lebenslage.Zuhause } ? Karriereseitennamen.Reise : Karriereseitennamen.Zuhause);
    /// <summary>Wer tot ist oder aufgehört hat, sieht den Rückblick.</summary>
    private string? Karriereende => _kern.Karrierewelt is { Spieler: not 0 } k && (!k.SpielerLebt || k.Ruhm.Stand(k.Spieler) == Karrierestand.Rente) ? Karriereseitennamen.Ende : null;

    /// <summary>Aus der Fahrt wird, was sonst auf den Seiten Wo und wann und Team gewählt wird.</summary>
    private void NimmFahrt(Karrierewelt k, Fahrt f)
    {
        var leute = f.Leute.Where(w => k.Bestand.Lebt(w) && !f.Geblieben.Contains(w)).OrderBy(w => w == k.Spieler ? 0 : 1).ToList(); var plan = k.Expeditionen.Von(f.Nr); _t = new Tourstand(); _gegend = null; _gegendVon = null;
        var stil = plan is not null && Enum.TryParse<Bergstil>(plan.Art.ToString(), out var s) ? s : leute.Count == 1 ? f.Stil == Kletterstil.OhneSeil ? Bergstil.AlleinOhneSeil : Bergstil.Allein : Bergstil.Alpinstil; if (leute.Count > 1 && stil is Bergstil.Allein or Bergstil.AlleinOhneSeil) stil = Bergstil.Alpinstil;
        _z = new Zustand
        {
            Fahrt = f.Nr, Weltsaat = k.Saat, Gebiet = _kern.Gelaende!.Ordner, Berg = f.Ziel, Route = f.Route, Jahr = Spieljahr(k), Monat = k.Heute.Month, EndgueltigerTod = false, Bewaehrt = true, TeamGesehen = true, Stil = stil, Frei = f.Stil != Kletterstil.Ueblich, Leitet = leute.Contains(f.Leiter) ? f.Leiter : 0,
            Hochtraeger = plan?.HochtraegerZahl ?? 0, Flaschen = plan?.Flaschen > 0 && !k.Expeditionen.WerOhneGeht(f.Leiter, leute, f.Ziel).Contains(k.Spieler), Worum = Worums(k, f), Bescheid = true, Teams = { new TeamStand { Leute = leute } },
        };
        if (k.Expeditionen.Firmenfahrt(f.Nr)) NimmFirma(k, f);
        if (Th?.Linien.GetValueOrDefault(f.Nr) is { } eigen && eigen.Gegend == _z.Gebiet && eigen.Felder.All(x => x >= 0 && x < _kern.Gelaende!.N)) { _z.Linien.Gewaehlt = eigen; return; }
        var routen = Routen(Berg); if (_z.Route.Length > 0 && _kern.Gelaende!.Route(_z.Route) is { Felder.Length: > 1 } r) { if (routen.All(x => x.Id != r.Id)) _z.Linien.Gewaehlt = new Planlinie { Route = r.Id, Gegend = _z.Gebiet, Ziel = _z.Berg, Name = r.Name }; return; }
        // Steht noch keine fest, gilt erst einmal die, die der Figur am besten gefällt. Kennt man hier keine, sieht man sich den Berg erst an
        _z.Route = k.Planung.Routen(k.Spieler, f.Ziel).FirstOrDefault(id => routen.Any(x => x.Id == id)) ?? routen.FirstOrDefault()?.Id ?? ""; _z.ErstAnsehen = _z.Route.Length == 0;
    }
    /// <summary>Führt man hier ein Team von Kunden für eine Firma (P166)?</summary>
    private bool Firma => _z.Fahrt > 0 && _kern.Karrierewelt?.Expeditionen.Firmenfahrt(_z.Fahrt) == true;
    /// <summary>
    /// So viele Kunden und Führer, wie die Tabelle der Firmen für dieses Jahr nennt, die Führer aus Nepal gehen als Hochträger mit. Der Spieler ist einer der Führer aus dem Ausland.
    /// ANNAHMEN: Die Tabelle gilt für den Everest und hier auch an den anderen Bergen. Die anderen Führer können alles so gut, wie es die Firma in der Höhe verlangt.
    /// </summary>
    private void NimmFirma(Karrierewelt k, Fahrt f)
    {
        var g = Firmengroesse(k, f); var w = new Zufall($"{k.Saat}/firma/{f.Nr}"); byte fuehrer = (byte)Math.Round(k.Regeln.Daten["firmen_am_berg"].GetProperty("leiter").GetProperty("westen").GetProperty("hoehe_ab").GetDouble());
        _z.Gaeste.Clear(); for (int i = 1; i < g.Kunden + g.FuehrerAusland; i++) { _z.Teams[0].Leute.Add(AndereTeams.Hobbyleute.Person(_kern.Anlage, _kern.Kartei, w, i < g.FuehrerAusland ? Enumerable.Repeat(fuehrer, Begriffe.AnzahlFaehigkeiten).ToArray() : AndereTeams.Hobbyleute.Koennen(_kern.Teamregeln, w), Spieljahr(k)).Nummer); if (i >= g.FuehrerAusland) _z.Gaeste.Add(_z.Teams[0].Leute[^1]); }
        (_z.Flaschen, _z.Stil, _z.Hochtraeger) = (true, Bergstil.Unterstuetzt, g.FuehrerNepal);
    }
    private AndereTeams.Firmenregeln.Groesse Firmengroesse(Karrierewelt k, Fahrt f) => _kern.Teamregeln.Firmen is var r && r.Wege.FirstOrDefault(x => x.Ziel == f.Ziel && x.Routen.Contains(f.Route)) is { } w ? r.Gruppe(w, k.Heute.Year) : r.Everest(k.Heute.Year, "");

    private static int Worums(Karrierewelt k, Fahrt f)
    {
        var (gipfel, route) = k.Planung.WieWichtig(k.Spieler, f.Ziel, f.Route); bool g = gipfel >= Entscheiden.Zielgewicht.Gross, r = route >= Entscheiden.Zielgewicht.Gross; return g && r ? 2 : r ? 1 : g ? 0 : 3;
    }

    /// <summary>Bei einer Tour geht man die Tage zum Einstieg einfach hinein, auf einer Expedition steht man jetzt im Basislager. Danach wird gepackt.</summary>
    private string AnDenFuss(Karrierewelt k, Fahrt f)
    {
        if (_kern.Marsch is null) { int tage = (int)Math.Ceiling(k.Zeit.Reise(f.Leiter, f.Ziel, f.Abreise).Gehtage); if (tage > 0) k.FolgeDemBerg(k.Heute.AddDays(tage)); } else _kern.KarriereImBasislager();
        (_z.Jahr, _z.Monat) = (Spieljahr(k), k.Heute.Month); if (MeineFahrt is null) return KarriereAbgebrochen(); return KarriereSchritt() ?? (_z.ErstAnsehen ? Karriereseitennamen.Reise : Seitennamen.Packliste);
    }

    // ---- Anmarsch und Rückmarsch -------------------------------------------------------------------------------------------------------------------

    /// <summary>Geht die eigene Expedition gerade hinein oder heraus?</summary>
    public Marsch? Karrieremarsch => InKarriere && !_t.Laeuft && _t.Bericht is null ? _kern.Marsch : null;
    /// <summary>Weiter auf dem Marsch, bis etwas zu entscheiden ist, höchstens so viele Tage.</summary>
    public string KarriereMarschiere(int tage, Marschtag? wahl = null)
    {
        if (Karrieremarsch is not { } m || Kw is not { } k) return NachDerFahrt(); int meldungen = m.Meldungen.Count;
        for (int i = 0; i < tage && !m.Angekommen && m.Frage is null; i++) { _kern.KarriereMarschTag(wahl); if (KarriereSchritt() is { } etwas) return etwas; if (m.Meldungen.Count > meldungen && i + 1 < tage) break; }
        return m.Angekommen ? MarschAmZiel(k, m) : Karriereseitennamen.Reise;
    }
    public string KarriereMarschantwort(int nr) { if (Karrieremarsch is { Frage: { } q } && nr >= 0 && nr < q.Wahlen.Count) _kern.BeantworteMarschfrage(q.Wahlen[nr]); return Karriereseitennamen.Reise; }
    private string MarschAmZiel(Karrierewelt k, Marsch m)
    {
        if (m.Heimwaerts) return KarriereZurueck(); if (MeineFahrt is not { } f) return KarriereAbgebrochen();
        // Wer unterwegs aufgeben musste, gestorben ist oder verletzt ankommt, klettert nicht mehr mit. Im Basislager einer Expedition erholt er sich (FIX-14, Punkte 1 bis 3)
        foreach (var l in m.Leute.Where(l => !l.M.Lebt || l.Aufgegeben || !MitLagern && l.Nummer != k.Spieler && Kern.Notfall.Rueckkehr.Von(l.M.Koerper) != Kern.Notfall.Verbleib.Bereit)) _z.Teams[0].Leute.Remove(l.Nummer); if (!m.Leute.Any(l => l.Nummer == k.Spieler && l.M.Lebt && !l.Aufgegeben) || _z.Teams[0].Leute.Count == 0) { _kern.KarriereImBasislager(); return KarriereFertig(Bergergebnis.Umgekehrt); }
        if (_z.Teams[0].Leute.Count > 1 && _z.Stil is Bergstil.Allein or Bergstil.AlleinOhneSeil) _z.Stil = Bergstil.Alpinstil; return AnDenFuss(k, f);
    }

    // ---- Losgehen ------------------------------------------------------------------------------------------------------------------------------------

    /// <summary>Dasselbe wie bei der einzelnen Tour, nur sind die Leute schon da, die Welt läuft weiter, und die anderen am Berg sind die aus der Welt.</summary>
    private string KarriereLos()
    {
        var k = Kw!; Packe(); var f = MeineFahrt; if (f is null && _z.Fahrt != Fuehrt || _kern.Welt is null || _z.Packliste is null) return NachDerFahrt(); HalteFreieLinie(); if (Einwand_vor_dem_Start()) return Seitennamen.Frage;
        bool lager = MitLagern && !_z.ErstAnsehen; _t = new Tourstand { Laeuft = true, Ich = k.Spieler, Leute = _z.Teams[0].Leute.ToList(), Beginn = k.Heute, Expedition = lager, OhneRoute = _z.ErstAnsehen }; foreach (int n in _t.Leute) _kern.Ansicht.LerneBilder(n, _z.Berg);
        // Wer bis ins Basislager geflogen ist, ist noch so wenig an die Höhe gewöhnt wie zuhause (P73, § 61.5.5)
        var ungewohnt = f is not null && k.Zeit.InsLagerGeflogen(f) ? _t.Leute.ToDictionary(n => n, n => _kern.Koerper(n).Anpassung) : null;
        if (lager) { if (f is null || !StarteKarriereexpedition(k, f)) { _t = new Tourstand { Frage = KeineLager }; return Seitennamen.Frage; } }
        else { bool marsch = _kern.Marsch is not null; if (marsch) _kern.BeendeMarsch(); StelleTour(k.Heute, !marsch); }
        if (ungewohnt is not null) foreach (var (n, hoehe) in ungewohnt) _kern.Koerper(n).Anpassung = Math.Min(hoehe, _kern.Koerper(n).Anpassung);
        _kern.BeginneMitAnderen(k.Heute); if (f is not null) _kern.KarriereBetrittBerg(); return KannWerVor();
    }
    private bool StarteKarriereexpedition(Karrierewelt k, Fahrt f)
    {
        var linie = _kern.Ansicht.LinieAus(Planlinie); var g = _kern.Gelaende!; var tag = k.Heute; var packs = Gepackt(); var aufstellung = k.Expeditionen.Von(f.Nr); var marsch = _kern.Marsch is { Angekommen: true, Heimwaerts: false } m ? m : null; _kern.LandDerSeite = _kern.Seitenland(_z.Berg, linie.Start, linie.Ziel);
        List<Entscheiden.Mitglied> leute; if (marsch is null) { KommtAn(packs, linie.Start, tag); leute = packs.Select(p => _kern.MitgliedMit(p, p.Wer == _t.Ich)).ToList(); }
        else
        {
            // Sie sind vom Anmarsch schon an die Höhe gewöhnt und behalten ihren Körper, im Rucksack ist, was gepackt ist
            leute = marsch.Leute.Where(l => packs.Any(p => p.Wer == l.Nummer)).Select(l => l.M).ToList(); foreach (var l in leute) { var p = packs.First(x => x.Wer == l.Nummer); var hat = l.Geher.Ausstattung; foreach (var (teil, _) in hat.Alle.ToArray()) hat[teil] = null; foreach (var (teil, geraet) in p.Ausstattung.Alle) hat[teil] = geraet; l.Geher.LastKg = p.Kg; l.Rationen = p.Rationen; }
        }
        var ht = Heuere(linie.Start, tag, _kern.LandDerSeite);
        var alle = leute.Concat(ht).ToArray(); var nummern = ht.Select(h => h.Nummer).ToHashSet(); int leitet = leute.Any(l => l.Nummer == _z.Leitet) ? _z.Leitet : _t.Ich; var (flaschen, ohne) = WerOhne(leitet, alle, nummern, linie, tag); if (_kern.PlaneExpedition(leitet, alle, nummern, linie, tag, flaschen, nurDieExpedition: k.Expeditionen.GehoertWem(f.Nr) == Leiten.Traegerschaft.Auftraggeber, ohne: ohne, gaeste: _z.Gaeste) is not { } plan) { _kern.EntlasseHochtraeger(nummern); return false; }
        // So lange, wie sie für den Berg geplant haben, mindestens aber wie bei der einzelnen Tour der Plan des Leiters und die Hälfte dazu. Danach richtet sich auch das Essen
        int tage = Expeditionstage(plan.Plan.Tage, tag);
        var wem = k.Expeditionen.GehoertWem(f.Nr); var platz = k.Expeditionen.MitGipfelplatz(f); var gaeste = _z.Gaeste.ToHashSet();
        if (marsch is null) _kern.BeginneExpedition(plan, alle, nummern, leitet, tag, tage, gehoert: wem, gaeste: gaeste, versprochen: platz); else _kern.BeginneNachAnmarsch(plan, ht, tage, marsch.Gehtage, gehoert: wem, gaeste: gaeste, versprochen: platz);
        Ex!.Quelle = k.Expeditionen.Wetterquelle(f.Nr); Ex!.GiltBis = k.Expeditionen.GiltBis(f.Nr); _ = Ex!.Rollen; Ex!.Frei = _z.Frei; Mich.M.Ziel = Wichtigkeit; Ex!.Gewichte = Gewichte; _kern.BeginneLagerszenen(_t.Ich); return true;
    }

    // ---- Packen mit dem, was sie besitzen (Anfrage 36) --------------------------------------------------------------------------------------------------

    /// <summary>Was jeder besitzt und zum Berg mitgenommen hat. Mehr gibt es dort nicht.</summary>
    private Dictionary<int, Ausstattung> Besitz() => _z.Teams[0].Leute.ToDictionary(w => w, w => Firma ? w == Kw!.Spieler ? Kw.Geld.FuerDenBerg(w) : Ausstattung.Neueste(_kern.Welt!.Jahr, _kern.Lagerplaner.Packliste.Markt.Teile.Select(t => t.Id).ToArray()) : _z.Fahrt == Fuehrt ? w == Kw!.Spieler ? Kw.Geld.FuerDenBerg(w) : Ausstattung.Neueste(_kern.Welt!.Jahr, Kundensachen) : _kern.AusstattungAusDerWelt(w) ?? new Ausstattung());
    /// <summary>ANNAHME: Kunden bringen für sich selbst alles mit, das gemeinsame Material stellt der Bergführer, bei einer Firma die Firma.</summary>
    private string[] Kundensachen => _kern.Lagerplaner.Packliste.Markt.Teile.Where(t => t.FuerJeden && t.Id != Teil.Seil).Select(t => t.Id).ToArray();
    /// <summary>
    /// Derselbe Bedarf wie sonst, aber genommen wird, was die Leute wirklich haben, am liebsten vom Besitzer selbst getragen. Was keiner hat, fehlt, und die Packliste sagt es.
    /// </summary>
    private void PackeEigenes(Packergebnis p, List<List<Packstueck>> packs, List<Packstueck> gemeinsam, List<Packstueck> bleibt)
    {
        var leute = _z.Teams[0].Leute; var besitz = Besitz(); var markt = _kern.Lagerplaner.Packliste.Markt;
        foreach (var z in p.Zeilen.Where(z => !z.FuerHochtraeger))
        {
            if (z.Modell is null) { var x = new Packstueck { Teil = z.Teil, Menge = z.Menge, Kg = z.Kg }; if (MitLagern && z.Teil != Kern.Packliste.Abseilhaken) bleibt.Add(x); else gemeinsam.Add(x); continue; }
            var hat = Enumerable.Range(0, leute.Count).Where(i => besitz[leute[i]].Hat(z.Teil)).ToList(); bool jeder = markt.Teil(z.Teil).FuerJeden && z.Teil != Teil.Seil;
            // Gemeinsames Material nimmt man in der besten Ausführung, und wer schon viel trägt, zuletzt
            if (!jeder) hat = hat.OrderBy(i => besitz[leute[i]][z.Teil]!.Zustand).ThenByDescending(i => besitz[leute[i]][z.Teil]!.Modell.KaufbarAb).ThenBy(i => packs[i].Sum(y => y.Kg)).ToList();
            foreach (int i in hat.Take(z.Menge)) { var m = besitz[leute[i]][z.Teil]!; packs[i].Add(new Packstueck { Teil = z.Teil, Modell = m.Modell.Id, Kg = m.Modell.Kg, Wessen = leute[i] }); }
        }
    }
    private Geraet EigenesTeil(Packstueck x, Dictionary<int, Ausstattung> besitz, Modell sonst) => x.Wessen != 0 && besitz.GetValueOrDefault(x.Wessen)?[x.Teil] is { } g && g.Modell.Id == x.Modell ? new Geraet(g.Modell, g.Zustand) { Gekauft = g.Gekauft, Halb = g.Halb } : new Geraet(sonst) { Gekauft = _z.Jahr };
    /// <summary>Wer etwas für einen anderen getragen hat, gibt es zurück. War es weg, fehlt es dem, dem es gehört.</summary>
    private void GibZurueck()
    {
        if (_z.Packliste is not { } packs) return; var leute = _z.Gepackte; var da = (_kern.Expedition?.Leute.Select(l => l.M) ?? _kern.Bergtour?.Gruppen.SelectMany(g => g.Leute) ?? Array.Empty<Entscheiden.Mitglied>()).DistinctBy(l => l.Nummer).ToDictionary(l => l.Nummer, l => l.Geher.Ausstattung);
        for (int i = 0; i < Math.Min(leute.Count, packs.Count - 1); i++) foreach (var x in packs[i].Where(x => x.Wessen != 0 && x.Wessen != leute[i]))
        {
            if (!da.TryGetValue(leute[i], out var traeger) || !da.TryGetValue(x.Wessen, out var besitzer)) continue;
            if (traeger.Alle.FirstOrDefault(y => y.Teil == x.Teil).Geraet is { } g) { if (besitzer.Alle.All(y => y.Teil != x.Teil)) besitzer[x.Teil] = g; traeger[x.Teil] = null; } else if (traeger.Verloren.Contains(x.Teil)) { traeger.Vergiss(x.Teil); besitzer.MerkeVerloren(x.Teil); }
        }
    }

    // ---- Was zwischendurch kommt ------------------------------------------------------------------------------------------------------------------------

    /// <summary>
    /// Nach jedem Klick am Berg: Die Welt zieht bis zu diesem Tag nach (Anfrage 1). Gibt die Seite, die dann kommen muss, sonst nichts. Solange man in der Wand ist, wartet alles, bis man wieder unten steht.
    /// </summary>
    public string? KarriereSchritt()
    {
        if (_z.Fahrt == 0 && !_t.Laeuft && _kern.Karrierewelt is { SpielerLebt: true } zuhause) return Karriereseitennamen.Gehoert(_kern.Ablauf.Seite) && Th is { } da && (da.Vorfall is not null || zuhause.Fragen.Offen.Any(f => !da.Gezeigt.Contains(f.Nr))) ? Karriereseitennamen.Frage : null;
        // Die Kunden haben nur so lange Zeit, wie die Führung dauert. Wer dann noch unten wartet, geht heim
        if (_z.Fahrt == Fuehrt) return _t.Laeuft && !_t.Unterwegs && Tourtag >= _t.Beginn.AddDays(_z.Fuehrungstage) ? NachHause() : null;
        if (Kw is not { } k || _z.Fahrt <= 0) return null; if (_t.Laeuft || _kern.Marsch is not null) _kern.KarriereFolgtDemBerg(); if (_t.Unterwegs || _t.Bericht is not null) return null; if (k.SpielerAmBerg?.Nr != _z.Fahrt) return KarriereAbgebrochen();
        if (Th is not { } th) return null; if (th.Heim == _z.Fahrt) { th.Heim = 0; return KarriereKehrtUm(); } return th.Vorfall is not null || k.Fragen.Offen.Any(f => !th.Gezeigt.Contains(f.Nr)) ? Karriereseitennamen.Frage : null;
    }
    /// <summary>Der Spieler will heim, so weit er auch ist: aus dem Basislager wird abgebaut, vom Anmarsch geht es denselben Weg zurück.</summary>
    private string KarriereKehrtUm()
    {
        if (_t.Laeuft) { if (_t.Expedition && Ex is { } x) { x.FahrHeim(); return NachTag(); } return NachHause(); }
        if (_kern.Marsch is { Heimwaerts: true }) return Karriereseitennamen.Reise; int zurueck = _kern.Marsch is { } m ? (int)Math.Ceiling(m.Fort * FernR.RueckmarschMal) : Rueckweg(); if (zurueck > 0 && Kw is { SpielerAmBerg: not null } k) k.FolgeDemBerg(k.Heute.AddDays(zurueck)); return KarriereFertig(Bergergebnis.Umgekehrt);
    }
    /// <summary>Erwischt, überfallen oder entführt: Die Reise ist hier zu Ende (Anfragen 19 und 77). Was bis heute geschafft war, gilt.</summary>
    public string KarriereVorfallVorbei()
    {
        if (Th is not { Vorfall: { } v } th) return Kw is null ? NachDerFahrt() : TourSeiteKarriere; th.Vorfall = null; if (v.Art == Zwischenfallart.Raub) return TourSeiteKarriere; var e = Karriereergebnis(); return KarriereFertig(e);
    }
    /// <summary>Wohin es nach einem Blatt zurückgeht.</summary>
    public string TourSeiteKarriere => _t.Laeuft ? TourSeite : _t.Bericht is not null ? Seitennamen.Bericht : InKarriere && IstAbenteuer ? Seitennamen.Proviant : InKarriere && _kern.Ablauf.Seite is Seitennamen.Packliste or Seitennamen.Route or Seitennamen.Linie ? _kern.Ablauf.Seite : NachDerFahrt();
    /// <summary>Die Fahrt ist schon zu Ende, ohne dass diese Seiten es beendet haben.</summary>
    private string KarriereAbgebrochen() { Raeume(); return NachDerFahrt(); }
    private void Raeume() { bool fahrt = _z.Fahrt > 0; var fremd = _kern.Karrierewelt is { } w && _z.Fahrt > 0 && Firma ? _z.Teams[0].Leute.Concat(_t.Leute).Distinct().Where(x => w.Bestand.Finde(x) is null).ToArray() : Array.Empty<int>(); _z = new Zustand(); _t = new Tourstand(); _gegend = null; _gegendVon = null; if (_kern.Karrierewelt?.SpielerAmBerg is null) { _kern.RaeumeTourAb(); _kern.VerlasseBerg(); } foreach (int x in fremd) if (_kern.Kartei.Finde(x) is { } kunde) _kern.Kartei.Entferne(kunde);
        // Fremde am Berg, von denen im Bericht die Rede war, blieben bis hierher. Wer eine Frage offen hat, etwa ein entdeckter Hochträger, bleibt noch
        if (fahrt && _kern.Karrierewelt is { SpielerAmBerg: null } kw && _kern.Gemeinschaft is null && kw.Fragen.Offen.All(q => q.Art != "expeditionen/hochtraeger")) foreach (var x in _kern.Kartei.Alle.Where(x => x.Hochtraeger is null && kw.Bestand.Finde(x.Nummer) is null).ToArray()) _kern.Kartei.Entferne(x);
    }

    // ---- Zurück in die Welt -----------------------------------------------------------------------------------------------------------------------------

    private int Rueckweg() => MeineFahrt is { } f ? (int)Math.Ceiling(Kw!.Zeit.Reise(f.Leiter, f.Ziel, f.Abreise).Gehtage * FernR.RueckmarschMal) : 0;

    /// <summary>Der Bericht ist gelesen. Eine Expedition geht zu Fuß zurück zur Straße, von einer Tour geht man die Tage einfach hinaus.</summary>
    private string NachKarrieretour()
    {
        if (IstAbenteuer) return NachAbenteuer(); HebeBerichtAuf(); if (_z.Fahrt == Fuehrt) return NachFuehrung(); if (MeineFahrt is not { } f) return KarriereAbgebrochen(); _kern.KarriereNachspiel(); var e = Karriereergebnis(); _z.Taufname = _t.Bericht is { Erste: true, Linie.Name: { Length: > 0 } n } ? n : "";
        bool lebt = !_kern.Koerper(_t.Ich).Tot; if (lebt && f.Art == Fahrtart.Expedition && !Firma && _t.Expedition && _kern.Expedition is not null && _kern.KarriereRueckmarsch() is { } m) { _z.Ergebnis = new Zwischenergebnis { Oben = e.Oben.ToList(), Gipfeltag = e.Gipfeltag, Route = e.Route, NeueRoute = e.NeueRoute, Flaschen = e.Flaschen, Ohne = e.Ohne.ToList(), Durch = e.Durch.ToList() }; _t = new Tourstand(); return m.Angekommen ? KarriereZurueck() : Karriereseitennamen.Reise; }
        if (Rueckweg() is > 0 and var tage && lebt) Kw!.FolgeDemBerg(Kw.Heute.AddDays(tage)); return KarriereFertig(e);
    }
    /// <summary>Der Bericht und das Tagebuch der Tour kommen in den Lebenslauf, dort liest man sie später nach.</summary>
    private void HebeBerichtAuf()
    {
        if (_t.Bericht is not { } b || Kw is null || Th is not { } th || _t.Abenteuer is not null) return; SchreibeFest();
        th.HebeAuf(new(_t.Ich, _z.Berg, _t.Beginn.DayNumber, Math.Max(b.Tag.DayNumber, _t.Beginn.DayNumber), _t.Zeilen!.Select(z => new[] { z[0], z[1] }).ToArray(), NachTagen(_t.Tagebuch).Select(g => (Fmt.Fest(() => Fmt.Tag(g.Key)), g.OrderBy(z => z.Uhr).Select(z => new[] { Fmt.Fest(() => Fmt.Uhr(z.Uhr)), z.Text }).ToArray())).ToArray()));
    }
    private string KarriereZurueck() { var e = _z.Ergebnis is { } x ? new Bergergebnis(x.Oben, x.Gipfeltag, x.Route, x.NeueRoute, x.Flaschen) { Ohne = x.Ohne, Durch = x.Durch } : Bergergebnis.Umgekehrt; return KarriereFertig(e); }

    /// <summary>Was die Tour gebracht hat, in der Form, die die Welt versteht. Gerechnet hat es der Kern am Berg.</summary>
    private Bergergebnis Karriereergebnis()
    {
        string berg = _z.Berg; var dabei = MeineFahrt is { } f ? f.Leute.ToHashSet() : _z.Fahrt == Fuehrt ? new HashSet<int> { Kw!.Spieler } : null; if (dabei is null) return Bergergebnis.Umgekehrt; string route = ""; if (!_t.OhneRoute && !_z.ErstAnsehen) route = Gewaehlte is { Eigene: false } l ? l.Route : Gewaehlte.Umgeht.Length > 0 ? Gewaehlte.Umgeht : Gewaehlte.GleichWie;
        bool Neu(string id) => id.Length > 0 && Kw!.Fern.Routen(berg).FirstOrDefault(r => r.Id == id) is null or { Bekannt: false };
        if (_t.Expedition && _kern.Expedition is { } x)
        {
            var durch = x.Leute.Where(l => l.WarOben && !l.Hochtraeger && dabei.Contains(l.Nummer)).Select(l => l.Nummer).Order().ToArray(); if (durch.Length == 0) return new Bergergebnis(Array.Empty<int>(), null, route); if (route.Length == 0) route = Eigenlinie();
            return new Bergergebnis(x.Berg.OhneGipfel ? Array.Empty<int>() : durch, x.Gipfel.Count > 0 ? x.Gipfel.Min(p => p.Tag) : Kw!.Heute, route, Neu(route), x.Plan.Flaschen) { Ohne = x.Plan.Ohne.ToArray(), Durch = durch };
        }
        if (_kern.Bergtour is not { } t || t.Verlauf.Stuecke.Count == 0) return new Bergergebnis(Array.Empty<int>(), null, route);      /* auch wer früh umkehrt, war auf der zuletzt gewählten Route (WM-FUNDE, S F24) */ var v = t.Verlauf; int ziel = _t.OhneRoute ? -1 : _kern.Ansicht.LinieAus(Planlinie).Ziel; var bis = v.Stuecke.Where(s => s.Geschafft && !s.Abwaerts && s.Felder.Length > 0 && s.Felder[^1] == ziel).ToArray();
        var oben = v.Gipfel.SelectMany(p => p.Leute).Where(dabei.Contains).Distinct().Order().ToArray(); DateOnly? tag = oben.Length > 0 ? v.Gipfel.Min(p => p.Tag) : bis.Length > 0 ? bis.Min(s => s.Tag) : null; if (tag is null) return new Bergergebnis(oben, null, route, false, v.Stuecke.Any(s => s.MitFlasche.Length > 0), Wertung(v)) { Ohne = Ohne() };
        if (route.Length == 0) route = v.Ziellinie ?? ""; return new Bergergebnis(oben, tag, route, bis.Length > 0 && Neu(route), v.Stuecke.Any(s => s.MitFlasche.Length > 0), Wertung(v)) { Ohne = Ohne(), Durch = bis.SelectMany(s => s.Leute).Where(dabei.Contains).Distinct().Order().ToArray() }; int[] Ohne() => dabei.Where(n => !v.Stuecke.Any(s => s.MitFlasche.Contains(n))).ToArray();
    }
    private Wert.Tourergebnis? Wertung(Tourverlauf v) { var w = _kern.TourwertungFuer(n => _kern.Kartei.Finde(n)?.Frau == true).Rechne(v); return w.Leute.Count > 0 && w.Beste is not null ? w : null; }
    /// <summary>Unter welcher Kennung eine eigene Linie im Linienbuch steht. Auf einer Expedition trägt sie erst das Ende ein.</summary>
    private string Eigenlinie() { var l = _kern.Ansicht.LinieAus(Planlinie); return _kern.Linienbuch.Finde(l.Id)?.Id ?? _kern.Linienbuch.Merke(l).Id; }

    private string KarriereFertig(Bergergebnis e)
    {
        var k = Kw!; var (ziel, name) = (_z.Berg, _z.Taufname); GibZurueck(); if (_kern.Marsch is { Heimwaerts: true }) _kern.KarriereVomRueckmarsch(e); else { if (_kern.Marsch is not null) _kern.BeendeMarsch(); _kern.KarriereVomBerg(e); }
        Tauft(k, ziel, e.Route, name); Raeume(); return NachDerFahrt();
    }
    /// <summary>Den Namen hat man seiner Route schon auf dem Bericht gegeben, dann fragt die Welt nicht noch einmal.</summary>
    private static void Tauft(Karrierewelt k, string ziel, string route, string name)
    {
        if (name.Length == 0 || route.Length == 0) return; foreach (var f in k.Fragen.Offen.Where(f => f.Art == "ruhm/routenname" && f.Angabe.StartsWith(ziel + "\n" + route + "\n", StringComparison.Ordinal)).ToArray()) k.Fragen.NimmZurueck(f.Nr); k.Ruhm.NenneRoute(ziel, route, name);
    }

    // ---- Führungen (P90, Anfrage 42) --------------------------------------------------------------------------------------------------------------------

    /// <summary>Die Führung von heute, selbst gespielt. Es gibt dafür keine Fahrt: Man ist in der Nähe, der Wochenplan zahlt den Lohn, und die Kunden stehen nur für diese Tour in der Kartei.</summary>
    private const int Fuehrt = -2;
    public string? KarriereFuehre(Fuehrung f)
    {
        if (!Bereit || _kern.Karrierewelt is not { SpielerLebt: true, Lage: Lebenslage.Zuhause } k || f.Skikurs || _t.Laeuft || !k.Zeit.ZeigeBerg(f.Ziel)) return null; int ich = k.Spieler;
        var w = new Zufall($"{k.Saat}/fuehrung/{ich}/{f.Von.DayNumber}"); var leute = new List<int> { ich }; var wieDort = new Zufall($"{k.Saat}/geld/kunden/{ich}/{f.Von.DayNumber}");
        foreach (string name in f.Kunden)
        {
            // Dieselben Kunden, die auf Home stehen. Der Name verrät, ob es eine Frau ist, das Gesicht muss dazu passen
            _ = wieDort.RandRange(1L << 31); bool frau = wieDort.Random() < .25; Kletterer m; for (int i = 0; ; i++) { var kann = AndereTeams.Hobbyleute.Koennen(_kern.Teamregeln, w); kann[(int)Faehigkeit.Fels] = kann[(int)Faehigkeit.Eis] = (byte)f.KundenKoennen; m = AndereTeams.Hobbyleute.Person(_kern.Anlage, _kern.Kartei, w, kann, k.Heute.Year); if (m.Frau == frau || i > 60) break; _kern.Kartei.Entferne(m); }
            int leer = name.LastIndexOf(' '); (m.Vorname, m.Nachname) = leer > 0 ? (name[..leer], name[(leer + 1)..]) : (name, ""); leute.Add(m.Nummer);
        }
       
        _kern.KoerperAusDerWelt(new[] { ich }); _t = new Tourstand(); _gegend = null; _gegendVon = null; _z = new Zustand { Fahrt = Fuehrt, Fuehrung = f.Von, Fuehrungstage = f.Tage, Weltsaat = k.Saat, Gebiet = _kern.Gelaende!.Ordner, Berg = f.Ziel, Jahr = Spieljahr(k), Monat = k.Heute.Month, EndgueltigerTod = false, Bewaehrt = true, TeamGesehen = true, Stil = Bergstil.Alpinstil, Worum = 3, Teams = { new TeamStand { Leute = leute } } };
        // Kunden wollen auf den leichtesten Weg, den jeder kennt
        var routen = Routen(Berg); string? route = k.Fern.Routen(f.Ziel).Where(r => r.Bekannt && !r.InDerWand && !r.OhneGipfel && routen.Any(x => x.Id == r.Id)).OrderBy(r => Math.Max(r.Fels, r.Eis)).ThenBy(r => r.Id, StringComparer.Ordinal).FirstOrDefault()?.Id ?? routen.FirstOrDefault()?.Id; if (route is null) { Raeume(); return null; } _z.Route = route; return Seitennamen.Packliste;
    }
    /// <summary>Wieder unten. Die Tage vergehen jetzt auch zuhause, damit der Lohn und alles andere stimmt. Gelernt wird wie sonst im Beruf, Ansehen gibt es für jede Route nur beim ersten Mal (P90).</summary>
    private string NachFuehrung()
    {
        var k = Kw!; int ich = k.Spieler; var koerper = _kern.Koerper(ich); var ziel = _z.Berg; int tage = _t.Bericht is { } b ? Math.Max(1, b.Tag.DayNumber - k.Heute.DayNumber + 1) : 0; var t = _kern.Bergtour; var e = t is null || _t.Bericht is null ? Bergergebnis.Umgekehrt : Karriereergebnis();
        bool kannte = e.Route.Length > 0 && k.Ruhm.TourenVon(ich).Any(x => x.Ziel == ziel && x.Route == e.Route && x.Oben.Contains(ich)); var meins = t?.Gruppen.SelectMany(g => g.Leute).FirstOrDefault(l => l.Nummer == ich)?.Geher.Ausstattung;
        int tote = t?.Gruppen.SelectMany(g => g.Leute).Where(l => l.Nummer != ich && !l.Lebt).DistinctBy(l => l.Nummer).Count() ?? 0;
        k.Verteiler.Schritt(() =>
        {
            k.Leute.VomBerg(ich, koerper, ziel); if (meins is not null && k.Bestand.Lebt(ich)) k.Geld.NachDerTour(ich, meins);
            if (e.Oben.Contains(ich) && !kannte) k.Ruhm.TraegtNach(new Fahrt { Von = "fuehrung", Art = Fahrtart.Tour, Ziel = ziel, Route = e.Route, Leiter = ich, LeuteListe = new List<int> { ich }, Abreise = k.Heute, BergAb = k.Heute, BergBis = k.Heute, Rueckkehr = k.Heute, Stand = Fahrtstand.Vorbei }, e);
        });
        if (Th is { } th) th.GefuehrtAm = _z.Fuehrung; _kern.Einsaetze.Clear(); _kern.BeendeMitAnderen(); _kern.BeendeTour(); foreach (int w in _z.Teams[0].Leute.Where(w => w != ich).ToArray()) if (_kern.Kartei.Finde(w) is { } kunde) _kern.Kartei.Entferne(kunde); Raeume(); if (tage > 0 && k.SpielerLebt) k.Weiter(tage); if (tote > 0 && k.Bestand.Lebt(ich)) k.Verteiler.Schritt(() => k.Beziehungen.KundenTot(ich, tote, ziel)); return NachDerFahrt();
    }

    // ---- Laden --------------------------------------------------------------------------------------------------------------------------------------------

    /// <summary>Wo es nach dem Laden einer Karriere weitergeht, wenn gerade keine Tour läuft.</summary>
    public string KarriereNachLaden(string gespeichert)
    {
        if (_t.Bericht is not null) return Seitennamen.Bericht; if (InKarriere && _z.Fahrt > 0 && gespeichert is Seitennamen.Packliste or Seitennamen.Proviant) return gespeichert; if (FuerKarriere && gespeichert is Seitennamen.Heimat or Seitennamen.Aussehen or Seitennamen.Talent or Seitennamen.Charakter) return gespeichert; if (Karriereende is { } ende) return ende; var k = _kern.Karrierewelt!; return k.Lage == Lebenslage.Zuhause ? gespeichert == Karriereseitennamen.Alle || Karriereseitennamen.Menue.Contains(gespeichert) ? gespeichert : Karriereseitennamen.Zuhause : Karriereseitennamen.Reise;
    }
}

/// <summary>Was oben herauskam, solange die Expedition noch auf dem Rückmarsch ist.</summary>
public sealed class Zwischenergebnis { public List<int> Oben { get; set; } = new(); public DateOnly? Gipfeltag { get; set; } public string Route { get; set; } = ""; public bool NeueRoute { get; set; } public bool Flaschen { get; set; } public List<int> Ohne { get; set; } = new(); public List<int> Durch { get; set; } = new(); }