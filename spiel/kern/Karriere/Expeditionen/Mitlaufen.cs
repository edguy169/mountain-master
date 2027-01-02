using System.Globalization;
using System.Text.Json.Nodes;
using MountainMaster.Kern.Leiten;

namespace MountainMaster.Kern.Karriere.Expeditionen;

// Ein eigenes Team mit eigenem Plan auf der Genehmigung einer großen Expedition (P235), Vorbild Messner und Habeler 1978
public sealed partial class Expeditionsthema
{
    /// <summary>Was ein Team auf fremder Genehmigung ausgemacht hat, nach der Nummer seiner Fahrt.</summary>
    private readonly SortedDictionary<int, Mitlaufabsprache> _mitlauf = new();
    /// <summary>Was dem Spieler zugesagt ist, der noch keine eigene Fahrt geplant hat, nach der Nummer der großen Expedition.</summary>
    private readonly SortedDictionary<int, Mitlaufabsprache> _zugesagt = new();
    /// <summary>Was am Berg daraus wurde, steht fest, sobald einer sein Wort gebrochen hat oder das Team wieder unten ist.</summary>
    private readonly SortedSet<int> _abgerechnet = new();
    /// <summary>Wer die große Expedition leitet, auch wenn sie schon wieder zuhause ist.</summary>
    private readonly SortedDictionary<int, int> _wirt = new();
    /// <summary>Wer in welchem Zusammenhang gerade an der Abmachung schreibt.</summary>
    private enum Wer_ { SpielerBittet, SpielerAntwortet, SpielerAlsLeiter }

    /// <summary>Bis zu diesem Lager wird Hilfe höchstens ausgemacht. Hat der Berg weniger, gilt das oberste (ZAHLEN_OFFEN).</summary>
    private const int HilfeHoechstens = 4;
    /// <summary>So weit verlangt ein Leiter Hilfe, wenn er selbst vorschlägt, das Beispiel aus P235.</summary>
    private const int HilfeUeblich = 3;

    private void VerbindeMitlaufen()
    {
        K.Fragen.BeiAntwort("expeditionen/mitlauf", (q, wahl) => NachMitlauf(q, wahl)); Faellig("expeditionen/mitlauf_post", v => MitlaufPost((int)v.Zahl, v.Angabe));
        // Verschiebt sich die große Expedition, geht das Team mit ihr, sonst hätte es keine Genehmigung mehr
        Auf<FahrtVerschoben>(m => { if (TeamUnter(m.Fahrt.Nr) is { } f && f.Abreise != m.Fahrt.Abreise) { if (!K.Expeditionen.DarfLos(m.Fahrt.Nr) || K.Fahrten.Verschiebe(f, m.Fahrt.Abreise).Count > 0) K.Fahrten.SageAb(f, Platzgrund.KeineGenehmigung); } });
        Auf<FahrtGeplant>(m => LoeseEin(m.Fahrt)); Auf<LeiterWechsel>(m => { if (TeamBei(m.Fahrt.Nr) is > 0 and var team) _wirt[team] = m.Fahrt.Leiter; });
        Auf<FahrtVorbei>(m => { _mitlauf.Remove(m.Fahrt.Nr); _wirt.Remove(m.Fahrt.Nr); _zugesagt.Remove(m.Fahrt.Nr); _abgerechnet.Remove(m.Fahrt.Nr); }); Auf<FahrtGeplatzt>(m => { _mitlauf.Remove(m.Fahrt.Nr); _wirt.Remove(m.Fahrt.Nr); _zugesagt.Remove(m.Fahrt.Nr); });
    }

    // ---- Nachsehen --------------------------------------------------------------------------------------------------------------------------------------

    /// <summary>Die große Expedition, auf deren Genehmigung diese Fahrt geht, und was ausgemacht ist. null bei allen anderen.</summary>
    public (int Dach, Mitlaufabsprache Was)? Mitlauf(int fahrtNr) => _dach.TryGetValue(fahrtNr, out int g) ? (g, _mitlauf.GetValueOrDefault(fahrtNr) ?? new Mitlaufabsprache(true, 0, Mitbenutzt.NurBasislager, Gipfelvorrang.Offen)) : null;
    /// <summary>Das eigene Team, das bei dieser Expedition mitläuft, 0 wenn keines.</summary>
    public int TeamBei(int dachNr) { foreach (var (f, g) in _dach) if (g == dachNr) return f; return 0; }
    private Fahrt? TeamUnter(int dachNr) => TeamBei(dachNr) is > 0 and var nr ? Geplant(nr) : null;
    /// <summary>Was dem Spieler an diesem Berg zugesagt ist, solange er dafür noch keine Fahrt geplant hat.</summary>
    public (int Dach, Mitlaufabsprache Was)? Zugesagt(string ziel) { foreach (var (nr, was) in _zugesagt) if (Geplant(nr) is { } g && g.Ziel == ziel && !_dach.ContainsValue(nr)) return (nr, was); return null; }
    /// <summary>Ist nichts ausgemacht, entscheidet der Leiter (P236). ANNAHME: Wetteifernde und Egoistische bestehen darauf, zuerst zu gehen, den anderen ist es gleich.</summary>
    public bool BestehtAufErsten(int dachNr) => K.Fahrten.Finde(dachNr) is { } g && K.Bestand.Lebt(g.Leiter) && Stolz(g.Leiter);
    private bool Stolz(int wer) => Ist(wer, "wetteifernd") || Ist(wer, "egoistisch");

    /// <summary>Alle, die für diesen Berg eine Genehmigung haben und noch nicht dort sind. Das ist kein Geheimnis.</summary>
    public IReadOnlyList<Fahrt> Genehmigte(string ziel) => _antrag.Values.Where(a => a.Erteilt && a.Ziel == ziel).Select(a => Geplant(a.Fahrt)).OfType<Fahrt>().OrderBy(f => f.Abreise).ThenBy(f => f.Nr).ToArray();

    /// <summary>Warum man bei dieser Expedition nicht nach einem eigenen Team fragen kann, leer, wenn es geht.</summary>
    /// <param name="eigene">Die eigene geplante Fahrt, 0 wenn es noch keine gibt.</param>
    public string MitlaufHindernis(int dachNr, int wer, int eigene)
    {
        if (Geplant(dachNr) is not { } g || !_antrag.TryGetValue(dachNr, out var a) || !a.Erteilt) return "keine"; if (Verschlossen(g.Leiter)) return "staat"; if (g.Leute.Contains(wer)) return "dabei"; if (_dach.ContainsValue(dachNr)) return "schon"; if (g.Abreise < K.Heute.AddMonths(R.LeuteMonate)) return "spaet";
        var f = eigene > 0 ? Geplant(eigene) : null; if (f is not null && f.Leiter != wer) return "leiter"; int leute = f?.Leute.Count ?? 1; var r = Regel(g.Leiter, g.Ziel, g.Abreise, g.Leute.Count); if (!DeckAb(a, r, f?.Ziel ?? g.Ziel)) return "berg"; if (r.FesteRoute && f is { Route.Length: > 0 } && g.Route.Length > 0 && f.Route != g.Route) return "route";
        if (g.Leute.Count + leute > r.Hoechstens) return "voll"; if (f is not null && !KannMit(f, g)) return "zeit"; if (f is not null && ZuLang(f, r)) return "dauer"; return "";
    }
    /// <summary>Steht dieser Berg auf der Genehmigung? Ihr eigener immer, sonst die kleinen im selben Land und, wo sie fürs ganze Gebiet gilt, alle offenen dort (P185).</summary>
    private bool DeckAb(Antrag a, Erlaubnisregel r, string ziel) { if (a.Ziel == ziel) return true; var b = K.Regeln.Berge[ziel]; return b.Laender.Contains(r.Land) && (b.Hoehe <= R.KleinBis || r.Gebiet && b.Gebiet == K.Regeln.Berge[a.Ziel].Gebiet) && Regel(0, ziel, DateOnly.FromDayNumber(a.Von), 2).Stand != Genehmigungsstand.Gesperrt; }
    /// <summary>Gilt die Genehmigung der großen Expedition auch für diese Fahrt? Berg, Route und Höchstzahl müssen stimmen, auch wenn sich seit der Zusage etwas geändert hat.</summary>
    private bool DachGilt(int fahrtNr)
    {
        if (!_dach.TryGetValue(fahrtNr, out int dach)) return false; if (K.Fahrten.Finde(fahrtNr) is not { Stand: Fahrtstand.Geplant } f || Geplant(dach) is not { } g) return true; if (!_antrag.TryGetValue(dach, out var a) || !a.Erteilt) return false;
        var r = Regel(g.Leiter, g.Ziel, g.Abreise, g.Leute.Count); return DeckAb(a, r, f.Ziel) && RouteErlaubt(fahrtNr, f.Route) && g.Leute.Count + f.Leute.Count <= r.Hoechstens;
    }
    /// <summary>Darf dieses Team auf dieser Route gehen? Wo die Genehmigung nur für eine Route gilt, muss es dieselbe sein wie bei der großen Expedition (P185, P235).</summary>
    public bool RouteErlaubt(int fahrtNr, string route) => !_dach.TryGetValue(fahrtNr, out int dach) || K.Fahrten.Finde(dach) is not { } g || g.Route.Length == 0 || route.Length == 0 || route == g.Route || !Regel(g.Leiter, g.Ziel, g.Abreise, g.Leute.Count).FesteRoute;
    /// <summary>Sie reisen zusammen, sonst nützen sie einander nichts und die Genehmigung gilt nicht. Haben alle aus dem Team dann Zeit?</summary>
    private bool KannMit(Fahrt f, Fahrt g) { int lang = f.Rueckkehr.DayNumber - f.Abreise.DayNumber; return f.Abreise == g.Abreise || f.Leute.All(w => K.Fahrten.Frei(w, g.Abreise, g.Abreise.AddDays(lang), f)); }

    private bool SelbeSaison(Fahrt f, Fahrt g) => R.Saison(f.Abreise) == R.Saison(g.Abreise) && Math.Abs(f.Abreise.DayNumber - g.Abreise.DayNumber) < 200;
    /// <summary>Wer an diesem Berg in dieser Saison eine Genehmigung hat und wen man nach einem Platz für das eigene Team fragen könnte.</summary>
    private Fahrt? WerKoennteMitnehmen(Fahrt f) => Genehmigte(f.Ziel).Where(g => g.Nr != f.Nr && SelbeSaison(f, g) && MitlaufHindernis(g.Nr, f.Leiter, f.Nr).Length == 0).MinBy(g => Math.Abs(g.Abreise.DayNumber - f.Abreise.DayNumber));

    /// <summary>Passt noch jemand auf die Genehmigung? Das eigene Team zählt bei der Höchstzahl mit (P185, P235).</summary>
    private bool NochPlatz(Fahrt f)
    {
        int dach = _dach.GetValueOrDefault(f.Nr); var g = dach > 0 ? K.Fahrten.Finde(dach) : f; int team = TeamBei(g?.Nr ?? 0); if (g is null || team == 0) return true; int andere = (K.Fahrten.Finde(team)?.Leute.Count ?? 0) + g.Leute.Count; return andere < Regel(g.Leiter, g.Ziel, g.Abreise, g.Leute.Count).Hoechstens;
    }

    // ---- Was jeder davon hat (P235) -------------------------------------------------------------------------------------------------------------------------

    /// <summary>Wollen beide dasselbe als Erste schaffen?</summary>
    private bool BeideAlsErste(Fahrt g, string ziel) => g.Ziel == ziel && !K.Ruhm.SchonGeschafft(ziel);

    /// <summary>
    /// Der Leiter überlegt. Er hat etwas davon, wenn ihm Geld fehlt und sie zahlen, wenn ihm jemand für die schwerste Stelle fehlt und sie helfen, oder wenn er den mag, der fragt. Bieten sie nicht, was ihm fehlt, macht er einmal ein Gegenangebot.
    /// </summary>
    /// <returns>Ja, ein Gegenangebot oder nichts von beidem mit dem Grund.</returns>
    private (bool Ja, Mitlaufabsprache? Gegen, string Grund) SagtLeiter(Fahrt g, int fragt, IReadOnlyList<int> leute, string ziel, Mitlaufabsprache a)
    {
        bool rennen = BeideAlsErste(g, ziel), stolz = Stolz(g.Leiter); if (rennen && stolz) return (false, null, "rennen"); var n = K.Planung.WasBringtEigenesTeam(g.Nr, fragt, leute); if (!n.Geld && !n.Koennen && !n.Mag) return (false, null, "nichts");
        var b = a; if (!(n.Mag || n.Geld && a.Geld || n.Koennen && a.HilfeBis > 0)) b = b with { Geld = b.Geld || n.Geld, HilfeBis = !n.Geld && n.Koennen ? HilfeUeblich : b.HilfeBis };
        // Nur wer zurücksteckt, darf mit, wenn beide die Ersten sein wollen. Wetteifernde und Egoistische lassen auch sonst niemandem den Vortritt
        if (rennen && b.Zuerst != Gipfelvorrang.GrosseZuerst) b = b with { Zuerst = Gipfelvorrang.GrosseZuerst }; else if (stolz && b.Zuerst == Gipfelvorrang.TeamZuerst) b = b with { Zuerst = Gipfelvorrang.Offen };
        return b == a ? (true, null, "") : (false, b, "");
    }
    /// <summary>So viel zahlt das Team nach Köpfen von der Gebühr.</summary>
    private int Anteil(Fahrt g, int leute) => (int)Math.Round((_antrag.GetValueOrDefault(g.Nr)?.Preis ?? 0) * leute / (double)Math.Max(1, leute + g.Leute.Count));
    /// <summary>Nimmt das Team an, was der Leiter verlangt? Ohne ihn hat es keine Genehmigung, deshalb sagt es nur nein, wenn es das Geld nicht hat oder wenn beide die Ersten sein wollen und sein Leiter nicht zurücksteckt.</summary>
    private bool NimmtTeamAn(Fahrt f, Fahrt g, Mitlaufabsprache a) => (!a.Geld || Zahlungsfaehig(f, g)) && !(BeideAlsErste(g, f.Ziel) && a.Zuerst != Gipfelvorrang.TeamZuerst && Stolz(f.Leiter));
    private bool Zahlungsfaehig(Fahrt f, Fahrt g) => K.Geld.Konto(f.Leiter) - K.Planung.Zurueckgelegt(f.Leiter) >= Anteil(g, f.Leute.Count) / Math.Max(1, f.Leute.Count);
    /// <summary>Was ein Team von sich aus bietet: Geld, wenn es welches hat, sonst Hilfe. Lager und Seile will jeder, und wer den Gipfel als Erster will, möchte auch vor den anderen gehen.</summary>
    private Mitlaufabsprache Bietet(Fahrt f, Fahrt g) { bool geld = Zahlungsfaehig(f, g); return new(geld, geld ? 0 : HilfeUeblich, Mitbenutzt.Alles, BeideAlsErste(g, f.Ziel) && Ist(f.Leiter, "ehrgeizig") ? Gipfelvorrang.TeamZuerst : Gipfelvorrang.Offen); }

    // ---- Andere fragen einander und den Spieler ---------------------------------------------------------------------------------------------------------------

    /// <summary>Wer selbst keine Genehmigung bekommt, fragt den, der eine hat. Gibt ja, wenn es geklappt hat oder der Spieler erst noch antworten muss.</summary>
    private bool FragtBeiAnderen(Fahrt f)
    {
        if (f.Art != Fahrtart.Expedition || _dach.ContainsValue(f.Nr) || !K.Bestand.Lebt(f.Leiter) || Verschlossen(f.Leiter) || GeberVon(f.Nr).Length > 0) return false;
        foreach (var g in Genehmigte(f.Ziel).Where(g => g.Nr != f.Nr && SelbeSaison(f, g) && !(_exp.TryGetValue(f.Nr, out var schon) && schon.Marken.ContainsKey("team_" + g.Nr.ToString(CultureInfo.InvariantCulture)))).OrderBy(g => Math.Abs(g.Abreise.DayNumber - f.Abreise.DayNumber)).ThenBy(g => g.Nr))
        {
            if (MitlaufHindernis(g.Nr, f.Leiter, f.Nr).Length > 0) continue; var a = Bietet(f, g); if (_exp.TryGetValue(f.Nr, out var x)) x.Marken["team_" + g.Nr.ToString(CultureInfo.InvariantCulture)] = 1;          // jeden fragt er nur einmal
            if (SelbstDran(g.Leiter)) { FrageMitlauf(Wer_.SpielerAlsLeiter, g, f.Nr, a, a, false, Text("mitlauf_fragt", ("wer", Name(f.Leiter)), ("ziel", Berg(f.Ziel)), ("leute", f.Leute.Count))); return true; }
            var (ja, gegen, _) = SagtLeiter(g, f.Leiter, f.Leute, f.Ziel, a); if (!ja && gegen is { } b && NimmtTeamAn(f, g, b)) (ja, a) = (true, b); if (!ja) continue; UnterDach(f, g, a); Melde(new GenehmigungEntschieden(f.Nr, true)); return true;
        }
        return false;
    }

    // ---- Der Spieler macht etwas aus -----------------------------------------------------------------------------------------------------------------------------

    /// <summary>Der Spieler fragt von sich aus, ob er mit eigenem Team mitkann. Er sieht, was er bietet und was er dafür will, und ändert es, bis es passt.</summary>
    public bool FrageEigenesTeam(int dachNr, int eigene)
    {
        if (!K.SpielerLebt || Geplant(dachNr) is not { } g || MitlaufHindernis(dachNr, K.Spieler, eigene).Length > 0 || MitlaufAntwortBis(dachNr) is not null || K.Fragen.Offen.Any(q => q.Art == "expeditionen/mitlauf" && q.Zahl == dachNr)) return false;
        var a = new Mitlaufabsprache(true, 0, Mitbenutzt.Alles, Gipfelvorrang.Offen); FrageMitlauf(Wer_.SpielerBittet, g, eigene, a, a, false, Text("mitlauf_bitte", ("wer", Name(g.Leiter)), ("ziel", Berg(g.Ziel)), ("monat", Monat(g.Abreise)), ("jahr", g.Abreise.Year))); return true;
    }

    /// <summary>Ein Satz für das, was gerade ausgemacht wird.</summary>
    /// <param name="sie">Spricht man über ein anderes Team und nicht über das eigene?</param>
    private TextRef[] Saetze(Fahrt g, int teamleute, Mitlaufabsprache a, bool sie)
    {
        string w = sie ? "sie_" : "wir_"; return new[] { a.Geld ? Text("mitlauf_" + w + "geld", ("m", Anteil(g, teamleute))) : null, a.HilfeBis > 0 ? Text("mitlauf_" + w + "hilfe", ("lager", a.HilfeBis)) : null, a is { Geld: false, HilfeBis: 0 } ? Text("mitlauf_" + w + "nichts") : null, Text("mitlauf_" + w + "was_" + (int)a.Was), Text("mitlauf_" + w + "zuerst_" + (int)a.Zuerst) }.OfType<TextRef>().ToArray();
    }
    private string Satz(Fahrt g, int teamleute, Mitlaufabsprache a, bool sie) => string.Join('\n', Saetze(g, teamleute, a, sie).Select(T));
    /// <summary>Was ausgemacht ist, für die Seiten.</summary>
    public IReadOnlyList<string> Mitlaufzeilen(int dachNr, int teamleute, Mitlaufabsprache a, bool sie) => K.Fahrten.Finde(dachNr) is { } g ? Saetze(g, teamleute, a, sie).Select(x => K.Kern.Texte.Hole(x)).ToArray() : Array.Empty<string>();

    /// <param name="ihres">Was auf dem Tisch liegt. Steht etwas anderes da, ist es ein Gegenangebot.</param>
    /// <param name="letztes">Jetzt heißt es nur noch ja oder nein.</param>
    private void FrageMitlauf(Wer_ rolle, Fahrt g, int team, Mitlaufabsprache ihres, Mitlaufabsprache a, bool letztes, TextRef worum)
    {
        bool sie = rolle == Wer_.SpielerAlsLeiter; int leute = team > 0 ? K.Fahrten.Finde(team)?.Leute.Count ?? 1 : 1; var l = new List<(string Was, TextRef T)>();
        if (rolle == Wer_.SpielerBittet) l.Add(("senden", Text("mitlauf_senden"))); else if (a == ihres) l.Add(("ja", Text("einverstanden"))); else l.Add(("senden", Text("mitlauf_gegen")));
        if (!letztes)
        {
            string w = sie ? "sie_" : "wir_"; l.Add(("geld", Text("mitlauf_aendert_" + w + (a.Geld ? "ohne_geld" : "geld")))); int mehr = a.HilfeBis % (HilfeHoechstens + 1) + 1; if (mehr <= HilfeHoechstens) l.Add(("mehr", Text("mitlauf_aendert_" + w + "hilfe", ("lager", mehr)))); if (a.HilfeBis > 0) l.Add(("ohne", Text("mitlauf_aendert_" + w + "ohne_hilfe")));
            l.Add(("was", Text("mitlauf_aendert_" + w + "was_" + ((int)a.Was + 1) % 3))); l.Add(("zuerst", Text("mitlauf_aendert_" + w + "zuerst_" + ((int)a.Zuerst + 1) % 3)));
        }
        l.Add(("nein", Text(rolle == Wer_.SpielerBittet ? "nicht_schreiben" : "dann_nicht")));
        K.Fragen.Stelle("expeditionen/mitlauf", TextRef.Von("karriere_expeditionen.satz", ("satz", T(worum) + "\n" + Satz(g, leute, a, sie))), l.Select(x => x.T).ToArray(), 0, l.Count - 1, K.Heute.AddDays(14), sie ? K.Fahrten.Finde(team)?.Leiter ?? 0 : g.Leiter, g.Nr, string.Join('\n', ((int)rolle).ToString(CultureInfo.InvariantCulture), team.ToString(CultureInfo.InvariantCulture), Z(ihres), Z(a), letztes ? "letztes" : "erstes", string.Join(' ', l.Select(x => x.Was))), Anhaltegrund.Einladung);
    }
    private static string Z(Mitlaufabsprache a) => string.Join(',', a.Zahlen); private static Mitlaufabsprache VonZ(string s) => Mitlaufabsprache.Aus(s.Split(',').Select(x => int.Parse(x, CultureInfo.InvariantCulture)).ToArray());

    private void NachMitlauf(Karrierefrage q, int wahl)
    {
        var s = q.Angabe.Split('\n'); var rolle = (Wer_)int.Parse(s[0], CultureInfo.InvariantCulture); int team = int.Parse(s[1], CultureInfo.InvariantCulture); var ihres = VonZ(s[2]); var a = VonZ(s[3]); bool letztes = s[4] == "letztes"; string was = s[5].Split(' ')[wahl]; var f = team > 0 ? Geplant(team) : null;
        if (Geplant((int)q.Zahl) is not { } g || team > 0 && f is null) return; int fragt = rolle == Wer_.SpielerAlsLeiter ? f!.Leiter : K.Spieler;
        Mitlaufabsprache? neu = was switch { "geld" => a with { Geld = !a.Geld }, "mehr" => a with { HilfeBis = a.HilfeBis % (HilfeHoechstens + 1) + 1 }, "ohne" => a with { HilfeBis = 0 }, "was" => a with { Was = (Mitbenutzt)(((int)a.Was + 1) % 3) }, "zuerst" => a with { Zuerst = (Gipfelvorrang)(((int)a.Zuerst + 1) % 3) }, _ => null };
        if (neu is { } n) { FrageMitlauf(rolle, g, team, ihres, n, letztes, Text("mitlauf_bisher", ("wer", Name(rolle == Wer_.SpielerAlsLeiter ? fragt : g.Leiter)))); return; }
        if (MitlaufHindernis(g.Nr, fragt, team) is { Length: > 0 } grund) { if (was != "nein") Sage(Text("mitlauf_geht_nicht_" + grund, ("wer", Name(g.Leiter)), ("ziel", Berg(g.Ziel))), g.Leiter); Ohne_(rolle, f); return; }
        switch (rolle)
        {
            case Wer_.SpielerAlsLeiter:
                bool gilt = was == "ja" || was == "senden" && NimmtTeamAn(f!, g, a); if (was == "senden") Sage(Text(gilt ? "nimmt_an" : "nimmt_nicht_an", ("wer", Name(fragt))), fragt); if (!gilt) { Ohne_(rolle, f); return; } UnterDach(f!, g, a); Melde(new GenehmigungEntschieden(f!.Nr, true)); return;
            case Wer_.SpielerBittet when was == "senden": Merke(K.Heute.AddDays(Ueberlegt(g, K.Spieler)), "expeditionen/mitlauf_post", K.Spieler, g.Nr, $"{team}\n{Z(a)}\n1"); return;
            case Wer_.SpielerAntwortet when was == "ja": Gilt(g, f, a); return;
            case Wer_.SpielerAntwortet when was == "senden": Merke(K.Heute.AddDays(Ueberlegt(g, K.Spieler)), "expeditionen/mitlauf_post", K.Spieler, g.Nr, $"{team}\n{Z(a)}\n2"); return;
            default: Ohne_(rolle, f); return;
        }
    }
    /// <summary>Daraus wird nichts. Ein Team ohne Genehmigung braucht jetzt einen anderen Weg.</summary>
    private void Ohne_(Wer_ rolle, Fahrt? f) { if (f is null || DarfLos(f.Nr)) return; if (rolle == Wer_.SpielerAlsLeiter) LeerAusgegangen(f); else if (!K.Fragen.Offen.Any(q => q.Zahl == f.Nr && q.Art is "expeditionen/leer" or "expeditionen/antrag") && !Beantragt(f.Nr)) FrageLeer2(f); }

    /// <summary>Der Leiter hat geantwortet. Beim zweiten Mal heißt es ja oder nein.</summary>
    private void MitlaufPost(int nr, string angabe)
    {
        var s = angabe.Split('\n'); int team = int.Parse(s[0], CultureInfo.InvariantCulture); var a = VonZ(s[1]); bool zweites = s[2] == "2"; var f = team > 0 ? Geplant(team) : null; if (!K.SpielerLebt || team > 0 && f is null) return; if (Geplant(nr) is not { } g) { Ohne_(Wer_.SpielerBittet, f); return; }
        string grund = MitlaufHindernis(nr, K.Spieler, team); if (grund.Length > 0) { Sage(Text("mitlauf_geht_nicht_" + grund, ("wer", Name(g.Leiter)), ("ziel", Berg(g.Ziel))), g.Leiter); Ohne_(Wer_.SpielerBittet, f); return; }
        var (ja, gegen, warum) = SagtLeiter(g, K.Spieler, f?.Leute ?? new[] { K.Spieler }, f?.Ziel ?? g.Ziel, a); if (ja) { Gilt(g, f, a); return; }
        if (gegen is { } b && !zweites) { FrageMitlauf(Wer_.SpielerAntwortet, g, team, b, b, false, Text("mitlauf_leiter_will", ("wer", Name(g.Leiter)))); return; }
        Sage(Text("mitlauf_nein_" + (warum.Length > 0 ? warum : "bleibt"), ("wer", Name(g.Leiter)), ("ziel", Berg(g.Ziel))), g.Leiter); Ohne_(Wer_.SpielerBittet, f);
    }

    /// <summary>Es ist ausgemacht. Ohne eigene Fahrt plant der Spieler sie jetzt, und sie geht dann auf dieser Genehmigung.</summary>
    private void Gilt(Fahrt g, Fahrt? f, Mitlaufabsprache a)
    {
        if (f is null) { _zugesagt[g.Nr] = a; Sage(Text("mitlauf_ja_plane", ("wer", Name(g.Leiter)), ("ziel", Berg(g.Ziel)), ("monat", Monat(g.Abreise)), ("jahr", g.Abreise.Year)), g.Leiter); return; }
        UnterDach(f, g, a); Sage(Text("eigenes_team_ja", ("wer", Name(g.Leiter)), ("ziel", Berg(f.Ziel)), ("monat", Monat(f.Abreise)), ("jahr", f.Abreise.Year)), g.Leiter);
    }
    /// <summary>Plant der Spieler eine Fahrt zu einem Berg, an dem ihm jemand zugesagt hat, geht sie auf dessen Genehmigung.</summary>
    private void LoeseEin(Fahrt f)
    {
        if (f.Art != Fahrtart.Expedition || f.Leiter != K.Spieler || f.Stand != Fahrtstand.Geplant || Zugesagt(f.Ziel) is not { } z || Geplant(z.Dach) is not { } g || !SelbeSaison(f, g)) return; string grund = MitlaufHindernis(g.Nr, K.Spieler, f.Nr);
        // Passt etwas nicht, bleibt die Zusage stehen, und er erfährt, woran es liegt (WM-NACHFIX N25)
        if (grund.Length > 0 && !(grund == "spaet" && Passt(f, g))) { Sage(Text("mitlauf_geht_nicht_" + grund, ("wer", Name(g.Leiter)), ("ziel", Berg(g.Ziel))), g.Leiter); return; }
        _zugesagt.Remove(g.Nr); UnterDach(f, g, z.Was);
    }
    public Zusageauskunft? Zusage(int wer, string ziel, string route, DateOnly ab, int leute, int bergtage)
    {
        if (wer != K.Spieler || Zugesagt(ziel) is not { } z || Geplant(z.Dach) is not { } g || !_antrag.TryGetValue(g.Nr, out var a) || R.Saison(ab) != R.Saison(g.Abreise) || Math.Abs(ab.DayNumber - g.Abreise.DayNumber) >= 200) return null; var r = Regel(g.Leiter, g.Ziel, g.Abreise, g.Leute.Count);
        string grund = !DeckAb(a, r, ziel) ? "berg" : r.FesteRoute && route.Length > 0 && g.Route.Length > 0 && route != g.Route ? "route" : g.Leute.Count + leute > r.Hoechstens ? "voll" : r.Wochen > 0 && bergtage > r.Wochen * 7 ? "dauer" : ""; return new(g.Nr, g.Leiter, g.Abreise, z.Was.Geld ? Anteil(g, leute) : 0, grund);
    }
    public DateOnly? MitlaufAntwortBis(int dachNr) => K.Spieler == 0 ? null : K.Vormerkliste.Fuer(K.Spieler).Where(v => v.Art == "expeditionen/mitlauf_post" && v.Zahl == dachNr).Select(v => (DateOnly?)v.Tag).FirstOrDefault();
    /// <summary>Zugesagt ist zugesagt, auch wenn die Frist zum Fragen inzwischen vorbei ist. Platz, Zeit und Berg müssen trotzdem stimmen.</summary>
    private bool Passt(Fahrt f, Fahrt g) => _antrag.TryGetValue(g.Nr, out var a) && Regel(g.Leiter, g.Ziel, g.Abreise, g.Leute.Count) is var r && DeckAb(a, r, f.Ziel) && g.Leute.Count + f.Leute.Count <= r.Hoechstens && KannMit(f, g) && !ZuLang(f, r) && !_dach.ContainsValue(g.Nr) && !(r.FesteRoute && f.Route.Length > 0 && g.Route.Length > 0 && f.Route != g.Route);

    private void UnterDach(Fahrt f, Fahrt g, Mitlaufabsprache a)
    {
        _dach[f.Nr] = g.Nr; _mitlauf[f.Nr] = a; _wirt[f.Nr] = g.Leiter; int teil = a.Geld ? Anteil(g, f.Leute.Count) : 0; K.Geld.SetzeKosten(f.Nr, Zahlgrund.Genehmigung, teil); K.Geld.SetzeKosten(g.Nr, Zahlgrund.Genehmigung, (_antrag.GetValueOrDefault(g.Nr)?.Preis ?? 0) - teil);
        foreach (var q in K.Fragen.Offen.Where(q => q.Zahl == f.Nr && q.Art is "expeditionen/leer" or "expeditionen/antrag").ToArray()) K.Fragen.NimmZurueck(q.Nr);      // die Genehmigung ist da, die Frage danach hat sich erledigt
        if (!K.Beziehungen.Kennt(f.Leiter, g.Leiter)) K.Beziehungen.LerntKennen(f.Leiter, g.Leiter, Kennenlernort.UeberFreunde);
        if (f.Abreise != g.Abreise) K.Fahrten.Verschiebe(f, g.Abreise);
        if (f.Route.Length == 0 && f.Ziel == g.Ziel && g.Route.Length > 0) K.Fahrten.SetzeZiel(f, f.Ziel, g.Route);
    }

    // ---- Was am Berg daraus wurde -----------------------------------------------------------------------------------------------------------------------------------

    /// <summary>Jemand hat sein Wort gebrochen, oder die Fahrt ist vorbei. Abgerechnet wird jede Abmachung nur einmal.</summary>
    /// <param name="erfuellt">Die ausgemachte Hilfe ist getan, oder es war keine ausgemacht.</param>
    public void MitlaufErgebnis(int fahrtNr, bool erfuellt, bool teamBrach, bool grosseBrach)
    {
        if (Mitlauf(fahrtNr) is not { } m || K.Fahrten.Finde(fahrtNr) is not { } f || !teamBrach && !grosseBrach && !erfuellt) return; var g = K.Fahrten.Finde(m.Dach); int wirt = g?.Leiter ?? _wirt.GetValueOrDefault(fahrtNr); if (wirt == 0 || !K.Bestand.Lebt(f.Leiter) || !K.Bestand.Lebt(wirt) || !_abgerechnet.Add(fahrtNr)) return;
        if (teamBrach || erfuellt) K.Beziehungen.HaeltWort(f.Leiter, wirt, !teamBrach, f.Nr); if (grosseBrach) K.Beziehungen.HaeltWort(wirt, f.Leiter, false, m.Dach);
        if (!K.SpielerLebt) return; if (f.Leute.Contains(K.Spieler)) { if (teamBrach) Sage(Text("mitlauf_gebrochen", ("wer", Name(wirt))), wirt); if (grosseBrach) Sage(Text("mitlauf_sie_zuerst", ("wer", Name(wirt))), wirt); } else if (g?.Leute.Contains(K.Spieler) == true && teamBrach) Sage(Text("mitlauf_sie_gebrochen", ("wer", Name(f.Leiter))), f.Leiter);
    }

    private void SchreibeMitlaufen(JsonObject teil)
    {
        JsonArray A(SortedDictionary<int, Mitlaufabsprache> d) => new(d.Select(x => (JsonNode?)new JsonArray(x.Value.Zahlen.Prepend(x.Key).Select(y => (JsonNode?)JsonValue.Create(y)).ToArray())).ToArray());
        if (_mitlauf.Count > 0) teil["mitlauf"] = A(_mitlauf); if (_zugesagt.Count > 0) teil["zugesagt"] = A(_zugesagt); if (_abgerechnet.Count > 0) teil["abgerechnet"] = new JsonArray(_abgerechnet.Select(x => (JsonNode?)x).ToArray()); if (_wirt.Count > 0) teil["wirt"] = new JsonArray(_wirt.SelectMany(x => new JsonNode?[] { x.Key, x.Value }).ToArray());
    }
    private void LiesMitlaufen(JsonObject teil)
    {
        _mitlauf.Clear(); _zugesagt.Clear(); _abgerechnet.Clear(); void L(string name, SortedDictionary<int, Mitlaufabsprache> d) { foreach (var x in teil[name]?.AsArray() ?? new JsonArray()) { var z = x!.AsArray().Select(y => y!.GetValue<int>()).ToArray(); d[z[0]] = Mitlaufabsprache.Aus(z[1..]); } } L("mitlauf", _mitlauf); _wirt.Clear(); foreach (var x in (teil["wirt"]?.AsArray() ?? new JsonArray()).Chunk(2)) _wirt[x[0]!.GetValue<int>()] = x[1]!.GetValue<int>(); L("zugesagt", _zugesagt); foreach (var x in teil["abgerechnet"]?.AsArray() ?? new JsonArray()) _abgerechnet.Add(x!.GetValue<int>());
        // Ein älterer Spielstand hat nur die Zusage, dass man mitkann
        foreach (var d in teil["angebot"]?.AsArray() ?? new JsonArray()) _zugesagt[d![1]!.GetValue<int>()] = new Mitlaufabsprache(true, 0, Mitbenutzt.Alles, Gipfelvorrang.Offen);
    }
}
