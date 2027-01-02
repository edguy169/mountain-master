using MountainMaster.Kern.Entscheiden;

namespace MountainMaster.Kern.Karriere.Planung;

// Was der Spieler davon merkt: seine Figur schlägt vor und sagt ihre Meinung, entscheiden tut er. Alles kommt als normale Frage auf die Seite Home (P216, P217, P226, P280, P298)
public sealed partial class Planungsthema
{
    private void VerbindeSpieler()
    {
        Faellig("planung/spieler", _ => { if (_kopf.GetValueOrDefault(K.Spieler) is not null && K.SpielerLebt) { FrageNachTraum(K.Spieler); SchlagVor(K.Spieler); } }); Faellig("planung/vorschlag", _ => SchlagVor(K.Spieler));
        K.Fragen.BeiAntwort("planung/traum", (f, wahl) => { var nr = f.Angabe.Split('\n'); if (wahl < nr.Length) { var x = nr[wahl].Split(':', 2); SetzeTraum(K.Spieler, new Vorsatz(int.Parse(x[0], System.Globalization.CultureInfo.InvariantCulture), x[1])); } });
        K.Fragen.BeiAntwort("planung/noch", (f, wahl) => { if (wahl == 0 || !_kopf.TryGetValue(K.Spieler, out var k)) return; GibtAuf(K.Spieler, k); if (f.Antworten[wahl].Schluessel != "karriere_planung.noch_nein") FrageNachTraum(K.Spieler, f.Angabe is "kind" or "unglueck" or "schaden"); });
        K.Fragen.BeiAntwort("planung/schneller", (f, wahl) => { if (!_kopf.TryGetValue(K.Spieler, out var k) || k.Traum is not { } t) return; if (wahl == 2) { NimmTraum(K.Spieler, k, null); Melde(new TraumGeaendert(K.Spieler, t.Vorsatz, null)); FrageNachTraum(K.Spieler); } else { Streiche(_alsErster, t.Berg, K.Spieler); t.EigeneArt = wahl == 1 ? EigeneArt(K.Spieler, t.Berg) : 3; } });
        K.Fragen.BeiAntwort("planung/tour", (f, wahl) => { var l = f.Angabe.Split('\n'); if (wahl > l.Length) FahrHeim(K.Spieler); else if (wahl < l.Length && _kopf.ContainsKey(K.Spieler)) { if (Plane(K.Spieler, Lies(l[wahl])) is null) Merke(K.Heute.AddDays(1), "planung/vorschlag", K.Spieler); } else Merke(K.Heute.AddDays(60), "planung/vorschlag", K.Spieler); });
        K.Fragen.BeiAntwort("planung/weiter", (f, wahl) => { if (K.Fahrten.Finde((int)f.Zahl) is not { Stand: Fahrtstand.Rueckreise } alt) return; bool etwas = f.Angabe.Length > 0; if (wahl == (etwas ? 1 : 0)) { Bleibe(alt, K.Spieler); return; } if (!etwas || wahl != 0) { K.Zeit.WillHeim(alt); return; } var v = Lies(f.Angabe); if (BesteWahl(K.Spieler, v.Ziel, v.Route) is { } x) Weiter(alt, x, v.Ab, v.Tage, K.Spieler); });
        K.Fragen.BeiAntwort("planung/weiter_mit", (f, wahl) => { if (K.Fahrten.Finde((int)f.Zahl) is not { } alt) return; if (wahl == 1 && alt.Stand == Fahrtstand.Rueckreise) { Bleibe(alt, K.Spieler); return; } if (wahl == 2 && alt.Stand == Fahrtstand.Rueckreise) { K.Zeit.WillHeim(alt); return; } if (wahl != 0 || K.Fahrten.Finde(int.Parse(f.Angabe, System.Globalization.CultureInfo.InvariantCulture)) is not { Stand: Fahrtstand.Geplant } neu || !K.Fahrten.Dazu(neu, K.Spieler)) return; Teilnehmer(neu); SpartDieHeimreise(K.Spieler, alt, neu.Nr, neu.Ziel, neu.Abreise); });
        Auf<BleibtDort>(m => { K.Zeit.BleibeBei(m.Wer, m.Fahrt.Ziel); if (K.Zeit.HeimfahrtGezahlt(m.Fahrt, m.Wer) is > 0 and var heim) K.Geld.Bekomme(m.Wer, heim, Einnahme.Zurueck);      // die Heimfahrt hat er vor der Reise schon bezahlt, außer jemand anders hat sie bezahlt
             if (!RechnetSchonAb(m.Wer)) Merke(m.Fahrt.Rueckkehr > K.Heute ? m.Fahrt.Rueckkehr : K.Heute, "planung/dort", m.Wer); if (SelbstDran(m.Wer)) Merke(K.Heute.AddDays(1), "planung/vorschlag", m.Wer); else DenktNach(m.Wer, 1); });
        VerbindeMeldungen();
        Faellig("planung/dort", v => WocheDort(v.Wer));
        K.Fragen.BeiAntwort("planung/zweiter", (f, wahl) => { if (!_kopf.TryGetValue(f.Von, out var k) || k.Plaene.FirstOrDefault(p => p.Nr == f.Zahl) is not { Fahrt: 0 } p) return; if (wahl == 0 && K.SpielerLebt && Datum(p.Ab) > K.Heute) { var weg = K.Zeit.Reise(f.Von, p.Ziel, Datum(p.Ab)); MachtFrei(Datum(p.Ab), Datum(p.Ab + weg.TageHin + p.Tage + weg.TageZurueck)); } if (wahl != 0 || !K.SpielerLebt || Datum(p.Ab) <= K.Heute || K.Fahrten.Plane(new Fahrtplan(Kennung, Art(R.Berg(p.Ziel)), p.Ziel, p.Route, f.Von, new[] { f.Von, K.Spieler }, Datum(p.Ab), p.Tage)).Fahrt is not { } neu) { k.Plaene.Remove(p); Melde(new Abgesagt(K.Spieler, f.Von, p.Ziel, Neingrund.AnderePlaene)); return; } p.Fahrt = neu.Nr; Notiere(neu, p.Nr, p.Art); Melde(new Zugesagt(K.Spieler, f.Von, p.Ziel)); });
        // Ein fester Partner im Wochenplan (P85): Er kommt jede Woche mit in den Klettergarten, solange er kann und mag
        K.Kalender.Biete("seilpartner", t => { if (!int.TryParse(t.Angabe, out int x) || !K.Bestand.Lebt(x)) return; if (FehltWeil(x, t.Wer) is { } grund) { if (t.Wer == K.Spieler) SagtAb(x, grund); return; } K.Leute.Klettergarten(t.Wer, Faehigkeit.Fels, t.Anteil); K.Beziehungen.LerntKennen(t.Wer, x, Kennenlernort.Klettergarten); });
    }

    private string? FehltWeil(int x, int wer) => !K.Leute.KannKlettern(x) ? "krank" : K.Fahrten.Laufende(x) is not null ? "unterwegs" : K.Beziehungen.Sympathie(x, wer) < 40 ? "mag_nicht" : null;
    /// <summary>ANNAHME: Wer fehlt, steht mit Grund im Tagebuch, aber nicht jede Woche neu, erst nach vier Wochen wieder.</summary>
    private void SagtAb(int x, string grund)
    {
        string key = "karriere_planung.seilpartner_fehlt_" + grund;
        if (K.Beziehungen.Tagebuch.Any(z => z.Wer == x && z.Text.Schluessel == key && z.Tag > K.Heute.AddDays(-28))) return;
        K.Beziehungen.Notiere(x, TextRef.Von(key, ("wer", K.Bestand[x].Name)));
    }
    public bool FragtSeilpartner(int x)
    {
        bool ja = K.Beziehungen.Sympathie(x, K.Spieler) >= 40;
        K.Beziehungen.Notiere(x, TextRef.Von(ja ? "karriere_planung.seilpartner_ja" : "karriere_planung.seilpartner_nein", ("wer", K.Bestand[x].Name)));
        return ja;
    }

    /// <summary>Ein Text in einem Text. Er geht als Schlüssel mit und wird erst beim Zeigen zu Worten (REDWM 77).</summary>
    private static string T(TextRef t) => Ruhm.Ruhmtexte.Verpackt(t);
    private TextRef Zielname(Vorsatz v) => v.Berg.Length > 0 && R.Ziel(v.Nr).Suche.Berge.Length != 1 ? TextRef.Von("karriere_planung.ziel_mit_berg", ("ziel", T(Planungstexte.ZielMitBerg(v.Nr))), ("berg", K.Regeln.Berge[v.Berg].Name)) : Planungstexte.Ziel(v.Nr);
    private string Routenname(string ziel, string route) => Route(ziel, route) is { Route.Name.Length: > 0 } r ? K.Regeln.Berge[ziel].Name + ", " + (K.Ruhm.Routenname(ziel, r.Route.Id) is { Length: > 0 } hier ? hier : K.Kern.Werte?.Routenname(r.Route.Id, K.Zeit.KarteVon(ziel)) is { Length: > 0 } n ? n : r.Route.Jahr < Startregeln.ErstesJahr ? K.Kern.Bergnamen.Buchname(r.Route.Name, K.Kern.Texte.Sprache == Texte.Grundsprache) : r.Route.Name) : K.Regeln.Berge[ziel].Name;

    // ---- Der Traum --------------------------------------------------------------------------------------------------------------------------------

    /// <param name="ungefaehrlich">Nur Träume, deren Gefahr er noch in Kauf nimmt (P269).</param>
    private void FrageNachTraum(int wer, bool ungefaehrlich = false)
    {
        var l = ungefaehrlich ? Ungefaehrliche(wer) : Traumvorschlaege(wer); if (l.Count == 0 || !K.SpielerLebt) return; K.Fragen.Stelle("planung/traum", TextRef.Von("karriere_planung.frage_traum"), l.Select(Zielname).Append(TextRef.Von("karriere_planung.ohne_traum")).ToArray(), 0, l.Count, K.Heute.AddDays(30), 0, 0, string.Join('\n', l.Select(v => v.Nr.ToString(System.Globalization.CultureInfo.InvariantCulture) + ":" + v.Berg)));
    }

    private IReadOnlyList<Vorsatz> Ungefaehrliche(int wer) => !_kopf.TryGetValue(wer, out var k) ? Array.Empty<Vorsatz>() : Traumvorschlaege(wer).Where(v => TraumGefahr(wer, k, Fasse(wer, k, R.Ziel(v.Nr), v.Berg)) <= Grenze(wer, Wesen(wer), Zielgewicht.Traum)).ToArray();

    public void SetzeTraum(int wer, Vorsatz? traum)
    {
        if (!_kopf.TryGetValue(wer, out var k) || !K.Bestand.Lebt(wer) || traum is not null && !R.GibtZiel(traum.Nr)) return; var alt = k.Traum; var neu = traum is null ? null : Fasse(wer, k, R.Ziel(traum.Nr), traum.Berg.Length > 0 ? traum.Berg : FesterBerg(wer, R.Ziel(traum.Nr), 0));
        // Wechseln heißt aufgeben, außer der neue Traum ist größer (P216)
        if (alt is not null && (neu is null || neu.Schritte <= SchritteZu(wer, k, alt))) Enttaeuscht(wer, R.VerfassungAufgeben); NimmTraum(wer, k, neu); Melde(new TraumGeaendert(wer, alt?.Vorsatz, neu?.Vorsatz));
    }

    /// <summary>Behalten, etwas anderes suchen oder ganz ohne Traum weitermachen (P216, P248, P269). Eine Halbrente hat der Spieler nicht (P213). War der Traum zu gefährlich, sucht er sich einen ungefährlicheren.</summary>
    private void FrageObNoch(int wer, Vorsatzstand t, string grund, bool zuViel)
    {
        if (K.Fragen.Offen.Any(f => f.Art == "planung/noch")) return; bool weiter = K.Leute.Verfassung(wer) >= 40 && !zuViel, sicherer = grund is "kind" or "unglueck" or "schaden", gibtEs = !sicherer || Ungefaehrliche(wer).Any(v => v.Nr != t.Nr);      // gibt es nichts Ungefährlicheres, steht es nicht zur Wahl
        K.Fragen.Stelle("planung/noch", TextRef.Von("karriere_planung.frage_noch_" + grund, ("ziel", T(Zielname(t.Vorsatz))), ("mal", t.Gescheitert), ("kinder", K.Beziehungen.Kinder(wer))), new[] { TextRef.Von("karriere_planung.noch_ja") }.Concat(sicherer ? gibtEs ? new[] { TextRef.Von("karriere_planung.noch_sicherer") } : Array.Empty<TextRef>() : new[] { TextRef.Von("karriere_planung.noch_neu") }).Append(TextRef.Von("karriere_planung.noch_nein")).ToArray(), weiter ? 0 : 1, 0, K.Heute.AddDays(14), 0, 0, grund);
    }
    private void FrageSchneller(int wer, Vorsatzstand t, Traumweg weg) => K.Fragen.Stelle("planung/schneller", TextRef.Von("karriere_planung.frage_schneller", ("berg", K.Regeln.Berge[t.Berg].Name)), new[] { TextRef.Von("karriere_planung.schneller_trotzdem"), TextRef.Von("karriere_planung.schneller_eigen"), TextRef.Von("karriere_planung.schneller_lassen") }, weg is Traumweg.BleibtEigeneArt or Traumweg.GrossesProjektEigeneArt ? 1 : weg == Traumweg.LaesstEs ? 2 : 0, 0, K.Heute.AddDays(14));

    // ---- Was er als Nächstes tun könnte ----------------------------------------------------------------------------------------------------------------

    // In Kennungen von Bergen kommen auch Leerzeichen und Striche vor, deshalb trennen Tabulator und Zeilenende
    private static string Schreibe(Tourvorschlag t) => string.Join('\t', (int)t.Art, t.Ziel, t.Route, Tag(t.Ab), t.Tage, t.Kosten, string.Join(',', t.Mit));
    private static Tourvorschlag Lies(string s) { var a = s.Split('\t'); int I(int i) => int.Parse(a[i], System.Globalization.CultureInfo.InvariantCulture); return new((Vorhabenart)I(0), a[1], a[2], Datum(I(3)), I(4), I(5), a[6].Length == 0 ? Array.Empty<int>() : a[6].Split(',').Select(x => int.Parse(x, System.Globalization.CultureInfo.InvariantCulture)).ToArray()); }

    /// <summary>Der Reihe nach wie bei allen anderen (P217): zuerst der Traum, dann ein großes Projekt, dann eine Tour im nächsten halben Jahr. Mit Leuten, die Ja sagen würden. Rechnet nur, plant nichts.</summary>
    public IReadOnlyList<Tourvorschlag> Vorschlaege(int wer, int hoechstens = 3)
    {
        if (!_kopf.TryGetValue(wer, out var k) || !K.Leute.KannKlettern(wer) || K.Bestand.Alter(wer) < 15) return Array.Empty<Tourvorschlag>(); var w = Wesen(wer); var kraft = Kraefte(wer); var aus = new List<Tourvorschlag>();
        void Dazu(IEnumerable<Routenwahl> l, Vorhabenart wie, int hoch, int bis) { int mal = 0; foreach (var x0 in l) { var (x, art) = (x0, wie); if (x0.Unbekannt > R.Grau(w) && PlanB(wer, x0.Berg.Id, w) is { } bekannt) (x, art) = (bekannt, Vorhabenart.Erkundung); if (hoch <= 0 || ++mal > 6 || aus.Count >= hoechstens) return; if (aus.Any(a => a.Ziel == x.Berg.Id)) continue; int tage = Bergtage(x.Berg.Id, x.Route); var g = art == Vorhabenart.Traum ? Zielgewicht.Traum : art is Vorhabenart.Projekt or Vorhabenart.Erkundung ? Zielgewicht.Gross : Zielgewicht.Normal; if (Termin(wer, k, x, g, Soll(x.Berg), tage, x.Berg.Expedition || x.Berg.Abenteuer ? 185 : 30, bis, out _) is not { } t) continue; var reise = K.Zeit.Reise(wer, x.Berg.Id, t.Ab); var mit = WerKaemeMit(wer, x.Berg.Id, x.Route, t.Ab, t.Ab.AddDays(tage + reise.TageHin + reise.TageZurueck)).Where(m => m.Ja && GutGenug(wer, m.Wer, x.Berg, x.Blick)).Take(Soll(x.Berg) - 1).Select(m => m.Wer).ToArray(); if (mit.Length == 0 && !R.Hat(w, "mag allein")) continue; aus.Add(new(art, x.Berg.Id, x.Route, t.Ab, tage, Auskunft(wer, x.Berg.Id, x.Route, t.Ab, mit.Length + 1, tage)?.Kosten ?? t.Braucht, mit)); hoch--; } }
        if (k.Traum is { } t && R.Ziel(t.Nr) is { Suche.AmBerg: true } z && TrautSichDran(wer, k, t, z, w)) Dazu(Traumrouten(wer, k, t, z, w), Traumrouten(wer, k, t, z, w).FirstOrDefault() is { } x1 ? TraumOderVorher(z, x1.Berg) : Vorhabenart.Traum, 1, R.VorausJahre * 365); Dazu(Projekte(wer, k, w), Vorhabenart.Projekt, 1, R.VorausJahre * 365); Dazu(Tourziele(wer, k, w, kraft).Take(12).ToArray(), Vorhabenart.Tour, hoechstens, R.NeuNachdenken); return aus;
    }

    public TextRef WarumVorschlag(int wer, Tourvorschlag v)
    {
        string s = v.Art switch { Vorhabenart.Traum => "traum", Vorhabenart.Projekt => "projekt", Vorhabenart.Erkundung => "erkundung", _ => "" }; if (s.Length == 0 && _kopf.TryGetValue(wer, out var k))
            s = k.Merkliste.Any(m => m.Ziel == v.Ziel) ? "merkliste" : k.Kleine.Any(z => z.Berg == v.Ziel) ? "ziel" : WasSagtEr(wer, wer, v.Ziel, v.Route, v.Ab, v.Ab.AddDays(v.Tage), Art(R.Berg(v.Ziel)), v.Mit.Count + 1, false) is { Ja: true, Grund: Jagrund.Mag } ? "mag" : K.Zeit.IstHausberg(wer, v.Ziel) ? "nah" : "";
        return TextRef.Von("karriere_planung.warum_" + (s.Length == 0 ? "passt" : s));
    }

    public void SchlagVor(int wer)
    {
        // Im Staatskader schlägt niemand etwas vor, der Staat setzt an (P187)
        if (!SelbstDran(wer) || !K.SpielerLebt || K.Expeditionen.StaatPlant(wer) || K.Fragen.Offen.Any(f => f.Art == "planung/tour")) return;
        // Im Krankenhaus und auf dem Heimweg fragt das niemand, und heimfahren kann er dort auch nicht (5I N37)
        if ((K.Zeit.ImKrankenhaus(wer) ?? K.Zeit.HeimAm(wer)) is { } bis) { Merke((bis > K.Heute ? bis : K.Heute).AddDays(1), "planung/vorschlag", wer); return; } var l = Vorschlaege(wer); if (l.Count == 0) { Merke(K.Heute.AddDays(30), "planung/vorschlag", wer); return; } var t = l.Select(v => TextRef.Von(v.Mit.Count > 0 ? "karriere_planung.vorschlag_mit" : "karriere_planung.vorschlag", ("tour", Routenname(v.Ziel, v.Route)), ("monat", T(Planungstexte.Monat(v.Ab.Month))), ("tage", v.Tage), ("kosten", v.Kosten), ("wer", string.Join(", ", v.Mit.Take(3).Select(m => K.Bestand[m].Name))), ("was", v.Art == Vorhabenart.Erkundung ? T(TextRef.Von("karriere_planung.zusatz", ("was", T(Planungstexte.Von(v.Art))))) : "")));
        K.Fragen.Stelle("planung/tour", TextRef.Von(l[0].Art switch { Vorhabenart.Traum => "karriere_planung.frage_tour_traum", Vorhabenart.Projekt => "karriere_planung.frage_tour_gross", _ => "karriere_planung.frage_tour" }), t.Append(TextRef.Von("karriere_planung.selbst_planen")).Concat(K.Zeit.WohntBei(wer).Length > 0 ? new[] { K.Zeit.Heimweg(wer).Kosten is > 0 and var heim ? TextRef.Von("karriere_planung.heimfahren", ("kosten", heim)) : TextRef.Von("karriere_planung.heimfahren_umsonst") } : Array.Empty<TextRef>()).ToArray(), 0, l.Count, K.Heute.AddDays(14), 0, 0, string.Join('\n', l.Select(Schreibe)));
    }

    private Routenwahl? BesteWahl(int wer, string ziel, string route) { if (_kopf.GetValueOrDefault(wer) is not { } k || R.Finde(ziel) is not { } b || Route(ziel, route) is not { } r) return null; var kraft = Kraefte(wer); var (n, g) = WieGross(k, b, r, false, false, null, Arten(wer, k)); return new Routenwahl(b, r, Luft(kraft, b, r.Route), 0, 1, 0, n, g, false, false); }

    public Fahrt? Plane(int wer, Tourvorschlag t, bool ohneHeimreise = false)
    {
        if (!_kopf.TryGetValue(wer, out var k) || !K.Bestand.Lebt(wer) || t.Ab < K.Heute || R.Finde(t.Ziel) is not { } b || !KommtHin(b, t.Ab)) return null; if (K.Expeditionen.DarfSelbstPlanen(wer, t.Ziel) is { } verbot) { if (SelbstDran(wer)) K.Halte(Anhaltegrund.Termin, 0, verbot); return null; } var r = K.Zeit.Reise(wer, t.Ziel, t.Ab); var bis = t.Ab.AddDays(r.TageHin + t.Tage + r.TageZurueck);
        // Beim Fragen hört man die Antwort. Wer Nein sagt, fährt nicht mit
        int hoechstens = K.Expeditionen.HoechstensLeute(wer, t.Ziel, t.Ab); var team = new List<int> { wer }; var spaeter = new List<(int Wer, Mitkommer Ja)>(); foreach (int x in t.Mit.Distinct()) { if (x == wer || !K.Bestand.Lebt(x)) continue; if (team.Count >= hoechstens) { if (SelbstDran(wer)) K.Beziehungen.Notiere(0, TextRef.Von("karriere_planung.team_voll", ("ziel", b.Info.Name), ("zahl", hoechstens))); break; } var m = WasSagtEr(x, wer, t.Ziel, t.Route, t.Ab, bis, Art(b), t.Mit.Count + 1, true); if (m.Ja) team.Add(x); if (m.Ja && SelbstDran(wer)) spaeter.Add((x, m)); else SagtObErMitkommt(wer, x, t.Ziel, m); Melde(m.Ja ? new Zugesagt(x, wer, t.Ziel) : new Abgesagt(x, wer, t.Ziel, m.Nein)); }
        var e = K.Fahrten.Plane(new Fahrtplan(Kennung, Art(b), t.Ziel, t.Route, wer, team, t.Ab, Math.Max(1, t.Tage)) { OhneHeimreise = ohneHeimreise, OhneNachschub = SelbstDran(wer) ? !K.Zeit.NachschubImEntwurf(t.Ziel) : null }); if (e.Fahrt is not { } f) return null; foreach (var (x, _) in spaeter) Merke(K.Heute.AddDays(Antwortet(Art(b), t.Ab, bis, wer, x)), ZusageArt, x, f.Nr); Notiere(f, 0, t.Art); Beitraege(f); return f;
    }

    private const string ZusageArt = "planung/sagt_zu";
    /// <summary>So lange dauert eine Antwort (P84): fürs Wochenende einen Tag, für eine Tour drei, für eine Expedition zwei Wochen, seit es Mails gibt drei Tage. Kennt man sich nur über einen Bekannten, doppelt so lange. Bis zur Abreise ist sie da.</summary>
    private int Antwortet(Fahrtart art, DateOnly von, DateOnly bis, int fragt, int wer) => Math.Clamp(Tag(von) - HeuteNr - 1, 0, R.Antwort(Tag(bis) - Tag(von) <= 3 ? Vorhabenart.Wochenende : Vorhabenart.Tour, art == Fahrtart.Expedition, K.Heute.Year) * (fragt != 0 && !K.Beziehungen.Kennt(wer, fragt) ? 2 : 1));
    public DateOnly? AntwortAm(int fahrtNr, int wer) => K.Vormerkliste.Fuer(wer).Where(v => v.Art == ZusageArt && v.Zahl == fahrtNr).Select(v => (DateOnly?)v.Tag).FirstOrDefault();
    public DateOnly FragenBis(string ziel, DateOnly von, DateOnly bis) => R.FragenBis(von, Tag(bis) - Tag(von), R.Finde(ziel) is { Expedition: true });
    private void SagtZu(int wer, int fahrtNr) { if (K.Bestand.Lebt(wer) && K.Fahrten.Finde(fahrtNr) is { } f && f.Leute.Contains(wer)) SagtObErMitkommt(f.Leiter, wer, f.Ziel, new Mitkommer(wer, true, Neingrund.Keiner, Jagrund.Keiner)); }

    /// <summary>Dieselbe Regel wie später am Berg: Auf einer Expedition muss einer die Seile legen können, also einen Punkt besser sein als die schwerste Stelle, auf einer Tour darf sie für den Besten höchstens so viel zu schwer sein wie im Gipfelteam. Fels geht auch mit Haken (WM-FUNDE 3, S F14).</summary>
    public bool KannVor(IEnumerable<int> leute, string ziel, string route)
    {
        if (Route(ziel, route)?.Route is not { } r) return true; var da = leute.Where(K.Bestand.Lebt).ToArray(); if (da.Length == 0) return true; bool exped = R.Berg(ziel).Expedition; double dazu = exped ? 1 : -K.Kern.Expeditionsplaner.Gipfel.HoechstensZuSchwer; var h = Hakenregeln;
        double Haken(int w) => h.Fels * K.Leute.Koennen(w, Faehigkeit.Fels) + h.Risiko * K.Leute.Koennen(w, Faehigkeit.Risiko) + h.Ausdauer * K.Leute.Koennen(w, Faehigkeit.Ausdauer); double leicht = Enumerable.Range(0, 5).Min(h.Wert);
        return (r.Fels < 3 || da.Any(w => Kraefte(w).FelsFuer(r.Fels) >= r.Fels + dazu || Haken(w) >= Math.Min(r.Fels, leicht) + dazu)) && (r.Eis < 3 || da.Any(w => Kraefte(w).EisFuer(r.Eis) >= r.Eis + dazu));
    }
    private Bewegung.Hakenregeln Hakenregeln { get { var d = K.Regeln.Daten; return d.Einmal(() => new Bewegung.Bewegungsregeln(d["bewegung"], d["entscheiden_am_berg"])).Haken; } }

    public IReadOnlyList<Zielwahl> AlleTraeume(int wer)
    {
        if (_kopf.GetValueOrDefault(wer) is not { } k) return Array.Empty<Zielwahl>(); var w = Wesen(wer); var gruppen = R.Ziele.Select(z => z.Gruppe).Distinct().ToList();
        return R.Ziele.Where(z => z.Traum == 1).Select(z => new Zielwahl(gruppen.IndexOf(z.Gruppe) + 1, new Vorsatz(z.Nr, FesterBerg(wer, z, 0)), TraeumtDavon(wer, z, w, k))).Select(x => x.Geht ? x : x with { Grund = "karriere_vorhaben.traum_" + Traumgrund(wer, R.Ziel(x.Ziel.Nr), w, k) }).ToArray();
    }

    public Tourauskunft? Auskunft(int wer, string ziel, string route, DateOnly ab, int leute = 2, int bergtage = 0)
    {
        if (!_kopf.TryGetValue(wer, out var k) || !K.Bestand.Lebt(wer) || R.Finde(ziel) is not { } b) return null; var w = Wesen(wer); var kraft = Kraefte(wer); if (route.Length == 0) route = Routen(wer, ziel).FirstOrDefault() ?? LeichtesteRoute(ziel)?.Route.Id ?? ""; var r = Route(ziel, route); bool winter = Winter(b, ab.AddDays(5)); double luft = b.Abenteuer ? LuftAbenteuer(wer, b) : r is null ? 0 : Luft(kraft, b, r.Route), offen = r is null ? 0 : Unbekannt(wer, w, b, r.Route); var (n, g) = WieGross(k, b, r, winter, leute == 1, null, Arten(wer, k)); var gewicht = Gewicht(wer, ziel, route);
        var sicher = K.Zeit.Sicherheit(ziel, ab); double gefahr = b.Abenteuer ? GefahrAbenteuer(wer, b, ab, leute == 1) : R.Gefahr(luft, b.Hoehe, kraft.Hoehe, r is { Route.Bekannt: false }, r?.Route.Gefahr ?? 0, winter, leute == 1, sicher == Unsicherheit.Krieg), grenze = b.Abenteuer ? GrenzeAbenteuer(wer, w, gewicht) : Grenze(wer, w, gewicht, r is { Route.Bekannt: false }); int tage = bergtage > 0 ? bergtage : Bergtage(ziel, route); var reise = K.Zeit.Reise(wer, ziel, ab); var bis = ab.AddDays(reise.TageHin + tage + reise.TageZurueck); var art = Art(b); var m = Geld(wer, ziel, art, leute, ab, tage, gewicht == Zielgewicht.Traum, 0, null, art == Fahrtart.Expedition ? K.Expeditionen.Ueblich(leute) : null, -1, route); var fehlt = Fehlt.Nichts;
        if (luft < 0) fehlt |= Fehlt.Koennen; if (!m.Ja) fehlt |= Fehlt.Geld; if (!K.Fahrten.Frei(wer, ab, bis) || !DarfFehlen(wer, ab, bis.AddDays(-1), gewicht)) fehlt |= Fehlt.Zeit; if (b.Expedition && leute < 3 || leute < 1) fehlt |= Fehlt.Leute; if (K.Expeditionen.Zusage(wer, ziel, route, ab, leute, tage) is { Grund: "" }) { } else if (!Darf(wer, b, ab) || K.Expeditionen.Genehmigung(wer, ziel, ab, leute) is { Stand: Genehmigungsstand.Noetig } ge && ab.AddMonths(-ge.VorlaufMonate) < K.Heute) fehlt |= Fehlt.Genehmigung; double fuehrung = K.Leute.Koennen(wer, Faehigkeit.Fuehrung), noetig = R.NoetigeFuehrung(b.Expedition, false, w); if (fuehrung < noetig) fehlt |= Fehlt.Fuehrung;
        if (offen > R.Grau(w)) fehlt |= Fehlt.Wissen; if (K.Leute.KrankBis(wer) >= ab) fehlt |= Fehlt.Gesundheit; if (sicher >= Unsicherheit.Unsicher) fehlt |= Fehlt.Sicherheit; if (!K.Zeit.GuteMonate(ziel).Contains((b.Abenteuer ? ab.AddDays(reise.TageHin) : ab.AddDays(tage / 2)).Month)) fehlt |= Fehlt.Jahreszeit; if (b.Hoehe >= 8000 && winter && WasDenktEr(wer, Kopfblock.AchttausenderImWinter, b.Hoehe) == Ansicht.GehtNicht) fehlt |= Fehlt.Glaube;
        // Selbst planen oder mitgehen (P241): Mitgehen kostet nur, was er extra verursacht, und die Reise
        double spart = Math.Max(0, K.Geld.Ueberschuss(wer)) * 12 * R.SparenMal; int traut = R.TrautSich(w), selbstkosten = K.Geld.Kosten(wer, ziel, art, leute, ab, tage).Selbstkosten + reise.Kosten + K.Geld.FehlendeAusruestung(wer, ziel, art); double da = Math.Max(0, K.Geld.Konto(wer) - Zurueckgelegt(wer)); double selbst = R.Jahre(m.Braucht, da, spart, n, traut), mit = R.Jahre(selbstkosten, da, spart, n, traut);
        return new Tourauskunft(ziel, route, n, g, luft, offen, gefahr, grenze, tage, m.Braucht, m.Da, fehlt, b.Expedition ? R.Weg(fuehrung < noetig ? null : selbst, mit, w, k.Merkliste.Any(x => x.Route == route), fuehrung < noetig + 1) : Zielweg.Selbst, fuehrung < noetig ? 99 : selbst, mit);
    }

    // ---- Unterwegs und Einladungen ----------------------------------------------------------------------------------------------------------------------

    /// <summary>Weiterziehen, bleiben oder heimfahren (P226). In der Nähe ohne ein Ziel gibt es nichts zu fragen.</summary>
    private void FrageWeiter(Fahrt f, (Routenwahl Wahl, DateOnly Ab, int Tage, int Kosten)? was)
    {
        int ich = K.Spieler; if (f.Geblieben.Contains(ich) || ImKader(ich) || was is null && K.Zeit.IstHausberg(ich, f.Ziel)) return; if (f.OhneHeimreise && f.Leiter == ich && was is null) { Bleibe(f, ich); return; } int leben = (int)R.UnterwegsImMonat(R.Berg(f.Ziel).Info.Laender[0], K.Heute.Year);
        var bleiben = Bleiben(f.Ziel, leben); var heim = TextRef.Von("karriere_planung.weiter_nein"); int sonst = f.OhneHeimreise && f.Leiter == ich ? 0 : 1;
        if (was is not var (x, ab, tage, kosten)) { K.Fragen.Stelle("planung/weiter", TextRef.Von("karriere_planung.frage_bleiben"), new[] { bleiben, heim }, sonst, sonst, K.Heute.AddDays(3), 0, f.Nr); return; }
        K.Fragen.Stelle("planung/weiter", TextRef.Von("karriere_planung.frage_weiter", ("tour", Routenname(x.Berg.Id, x.Route)), ("tage", tage), ("kosten", kosten)), new[] { TextRef.Von("karriere_planung.weiter_ja"), bleiben, heim }, 0, sonst + 1, Datum(Math.Max(HeuteNr, Math.Min(Tag(ab) - 1, HeuteNr + 3))), 0, f.Nr, Schreibe(new Tourvorschlag(Vorhabenart.Tour, x.Berg.Id, x.Route, ab, tage, kosten, Array.Empty<int>())));
    }
    /// <summary>Über das Meer kann man nicht heimtrampen, das sagt die Figur gleich dazu (P226).</summary>
    private TextRef Bleiben(string ziel, int leben) => K.Zeit.HeimUebersMeer(ziel) is { } heim ? TextRef.Von("karriere_planung.weiter_bleiben_meer", ("kosten", leben), ("heim", heim)) : TextRef.Von("karriere_planung.weiter_bleiben", ("kosten", leben));
    private void FrageObMitWeiter(Fahrt alt, Fahrt neu)
    {
        int ich = K.Spieler; var m = WasSagtEr(ich, neu.Leiter, neu.Ziel, neu.Route, neu.Abreise, neu.Rueckkehr, neu.Art, neu.Leute.Count + 1, false); int tage = Tag(neu.BergBis) - Tag(neu.BergAb) + 1, leben = (int)R.UnterwegsImMonat(R.Berg(alt.Ziel).Info.Laender[0], K.Heute.Year);
        K.Fragen.Stelle("planung/weiter_mit", TextRef.Von("karriere_planung.frage_weiter_mit", ("wer", K.Bestand[neu.Leiter].Name), ("tour", Routenname(neu.Ziel, neu.Route)), ("tage", tage)), new[] { TextRef.Von("karriere_planung.weiter_mit_ja"), Bleiben(alt.Ziel, leben), TextRef.Von("karriere_planung.weiter_nein") }, m.Ja ? 0 : 2, 2, Datum(Math.Max(HeuteNr, Math.Min(Tag(neu.Abreise) - 1, HeuteNr + 3))), neu.Leiter, alt.Nr, neu.Nr.ToString(System.Globalization.CultureInfo.InvariantCulture), Anhaltegrund.Einladung);
    }

    // ---- Dort bleiben (P226, Anfrage 65) ----------------------------------------------------------------------------------------------------------------

    public int LebenDort(string ziel) => (int)R.UnterwegsImMonat(R.Berg(ziel).Info.Laender[0], K.Heute.Year);
    private void Bleibe(Fahrt f, int wer) { if (f.Stand == Fahrtstand.Rueckreise) K.Fahrten.BleibtDort(f, wer); }
    /// <summary>Eine Woche in der Fremde: ein Zimmer und sparsames Leben, und wer einen Job hat, fehlt weiter unbezahlt. Ist das Geld weg, fährt er heim.</summary>
    private void WocheDort(int wer)
    {
        string ziel = K.Zeit.WohntBei(wer); if (ziel.Length == 0 || !K.Bestand.Lebt(wer) || RechnetSchonAb(wer)) return; Merke(K.Heute.AddDays(7), "planung/dort", wer); if (K.Fahrten.Laufende(wer) is not null) return;
        int vorher = K.Geld.Konto(wer), imMonat = LebenDort(ziel); K.Geld.Muss(wer, (int)Math.Round(R.UnterwegsImMonat(R.Berg(ziel).Info.Laender[0], K.Heute.Year) * 7 / 30.4), Zahlgrund.Wohnen); K.Geld.NimmFrei(wer, K.Heute, K.Heute.AddDays(6)); if (K.Geld.Konto(wer) <= 0) { if (SelbstDran(wer)) K.Halte(Anhaltegrund.GeldAus, wer, TextRef.Von("karriere_planung.geld_weg_heim")); FahrHeim(wer); return; }
        // Über das Meer kann er nicht trampen, davor warnt die Figur, solange das Geld noch für die Heimreise und einen Monat reicht (P226)
        if (SelbstDran(wer) && K.Zeit.HeimUebersMeer(ziel) is { } heim && vorher >= heim + imMonat && K.Geld.Konto(wer) < heim + imMonat) K.Halte(Anhaltegrund.GeldAus, wer, TextRef.Von("karriere_planung.geld_knapp_meer", ("kosten", heim)));
        // Die anderen bleiben nur, solange sie noch können, das Geld reicht und sie etwas in der Gegend vorhaben. Hat er sich nach einer Woche nichts ausgesucht, geht er heim
        if (SelbstDran(wer) || !_kopf.TryGetValue(wer, out var k)) return; var plan = K.Fahrten.Naechste(wer); if (plan is null && k.Plaene.Count == 0 || !BleibtGern(wer, k, ziel)) FahrHeim(wer);
    }
    /// <summary>Je Person läuft nur eine Wochenabrechnung. Ältere Spielstände haben mehrere, sie sterben so ab bis auf eine (WM-NACHFIX, 5B N3).</summary>
    private bool RechnetSchonAb(int wer) => K.Vormerkliste.Steht("planung/dort", wer);
    public void FahrHeim(int wer) { if (K.Zeit.WohntBei(wer).Length == 0 || K.Zeit.ImKrankenhaus(wer) is not null || K.Vormerkliste.Fuer(wer).Any(v => v.Art == "zeit/heim")) return; int kosten = K.Zeit.Heimweg(wer).Kosten; if (kosten > 0) K.Geld.Muss(wer, kosten, Zahlgrund.Reise); K.Zeit.FahrHeim(wer); }
    private void MeldeKonkurrenz(Fahrt eigene, Fahrt andere) => K.Halte(Anhaltegrund.Einladung, andere.Leiter, TextRef.Von("karriere_planung.konkurrenz", ("wer", K.Bestand[andere.Leiter].Name), ("berg", K.Regeln.Berge[eigene.Ziel].Name)));
    private void MeldeSchnellere(Fahrt eigene, Fahrt erste) => K.Halte(Anhaltegrund.Einladung, erste.Leiter, TextRef.Von("karriere_planung.schon_oben", ("wer", K.Bestand[erste.Leiter].Name), ("berg", K.Regeln.Berge[eigene.Ziel].Name)));

    /// <summary>So lange darf er überlegen (P84): fürs Wochenende einen Tag, für eine Tour drei, für eine Expedition zwei Wochen. Seit es Mails gibt, geht alles schneller. Kennen sie sich nur über einen Bekannten, dauert es doppelt so lange.</summary>
    private int Antwortfrist(Fahrtart art, DateOnly von, DateOnly bis, int fragt) => Math.Clamp(Tag(von) - HeuteNr - 1, 0, R.Antwort(Tag(bis) - Tag(von) <= 3 ? Vorhabenart.Wochenende : Vorhabenart.Tour, art == Fahrtart.Expedition, K.Heute.Year) * (fragt != 0 && !K.Beziehungen.Kennt(K.Spieler, fragt) ? 2 : 1));
    private static string MitkommenText(bool team, int kosten) => team ? kosten > 0 ? "karriere_planung.frage_mitkommen_team" : "karriere_planung.frage_mitkommen_team_umsonst" : kosten > 0 ? "karriere_planung.frage_mitkommen" : "karriere_planung.frage_mitkommen_umsonst";
    private void FrageSpieler(int wer, int fragt, string ziel, string route, DateOnly von, DateOnly bis, Fahrtart art, int leute, string antwort, long zahl, Mitkommer m)
    {
        var f = K.Fahrten.Finde((int)zahl); int frist = Antwortfrist(art, von, bis, fragt), kosten = Braucht(wer, ziel, art, leute, von, Math.Max(1, Tag(bis) - Tag(von) - 2 * K.Zeit.Reise(wer, ziel, von).TageHin)); string mit = f is null ? "" : string.Join(", ", f.Leute.Where(x => x != fragt).Take(4).Select(x => K.Bestand[x].Name));
        var text = TextRef.Von(MitkommenText(mit.Length > 0, kosten), ("wer", K.Bestand[fragt].Name), ("ziel", Routenname(ziel, route)), ("monat", T(Planungstexte.Monat(von.Month))), ("tage", Tag(bis) - Tag(von)), ("kosten", kosten), ("mit", mit), ("leute", mit.Length == 0 ? 0 : mit.Split(", ").Length)); var nein = m.Ja ? TextRef.Von("karriere_planung.antwort_nein") : TextRef.Von("karriere_planung.antwort_nein_weil", ("grund", T(Planungstexte.Nein(m.Nein))));
        K.Fragen.Stelle("planung/mitkommen", text, new[] { Zusagen(von, bis), nein }, m.Ja ? 0 : 1, 1, K.Heute.AddDays(frist), fragt, zahl, ziel + "|" + antwort, Anhaltegrund.Einladung);
    }
    /// <summary>Hat er da schon etwas vor, steht gleich dabei, was er dafür absagt.</summary>
    private TextRef Zusagen(DateOnly von, DateOnly bis) => ImWeg(K.Spieler, von, bis) is { Length: > 0 } alt ? TextRef.Von("karriere_planung.antwort_ja_absagen", ("was", string.Join(", ", alt.Select(f => K.Regeln.Berge[f.Ziel].Name)))) : TextRef.Von("karriere_planung.antwort_ja");
    /// <summary>Einem Bekannten fehlt nur noch ein zweiter Mann, und das wäre der Spieler.</summary>
    private void FrageObZweiter(int wer, Planstand p, DateOnly ab, DateOnly bis)
    {
        var m = WasSagtEr(K.Spieler, wer, p.Ziel, p.Route, ab, bis, Fahrtart.Tour, 2, true); if (m.Nein == Neingrund.AnderePlaene) m = TrotzPlan(K.Spieler, wer, p.Ziel, p.Route, ab, bis, Fahrtart.Tour, 2); if (m.Nein is Neingrund.Verletzt or Neingrund.DarfNicht || ImWeg(K.Spieler, ab, bis) is null || Tag(ab) - HeuteNr < 2) { _kopf[wer].Plaene.Remove(p); return; }
        var nein = m.Ja ? TextRef.Von("karriere_planung.antwort_nein") : TextRef.Von("karriere_planung.antwort_nein_weil", ("grund", T(Planungstexte.Nein(m.Nein)))); int kostet = Braucht(K.Spieler, p.Ziel, Fahrtart.Tour, 2, ab, p.Tage); K.Fragen.Stelle("planung/zweiter", TextRef.Von(MitkommenText(false, kostet), ("wer", K.Bestand[wer].Name), ("ziel", Routenname(p.Ziel, p.Route)), ("monat", T(Planungstexte.Monat(ab.Month))), ("tage", Tag(bis) - Tag(ab)), ("kosten", kostet), ("mit", "")), new[] { Zusagen(ab, bis), nein }, m.Ja ? 0 : 1, 1, K.Heute.AddDays(Antwortfrist(Fahrtart.Tour, ab, bis, wer)), wer, p.Nr, "", Anhaltegrund.Einladung);
    }
}
