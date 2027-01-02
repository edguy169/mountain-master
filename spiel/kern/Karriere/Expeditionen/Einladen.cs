using System.Globalization;
using System.Text.Json.Nodes;

namespace MountainMaster.Kern.Karriere.Expeditionen;

// Einladen, verhandeln und zusagen (P84, P149, P232 bis P235)
public sealed partial class Expeditionsthema
{
    /// <summary>Was der Spieler auf eine Einladung sagen kann, in dieser Reihenfolge.</summary>
    private enum Wunsch { Zusagen, Umsonst, Lohn, Gipfel, Basislager, Nein, Rechte }

    private void VerbindeEinladen()
    {
        Faellig("expeditionen/antwort", v => { if (v.Angabe == "ja" && Geplant((int)v.Zahl) is { } f && NochPlatz(f)) K.Fahrten.Dazu(f, v.Wer); }); Faellig("expeditionen/sagt", v => Sagt((int)v.Zahl, v.Wer, v.Angabe)); Faellig("expeditionen/post", v => LeiterSchreibt((int)v.Zahl, Lies(v.Angabe)));
        K.Fragen.BeiAntwort("expeditionen/einladung", (q, wahl) => { if (Geplant((int)q.Zahl) is not { } f || !_exp.TryGetValue(f.Nr, out var x)) return; var l = q.Angabe.Split('\n'); Reagiere(f, x, Lies(l[0]), (Wunsch)int.Parse(l[1 + wahl], CultureInfo.InvariantCulture), l[^1] == "letztes"); });
        K.Fragen.BeiAntwort("expeditionen/gegenangebot", (q, wahl) => { if (Geplant((int)q.Zahl) is not { } f || !_exp.TryGetValue(f.Nr, out var x)) return; NachGegenangebot(f, x, q.Von, Lies(q.Angabe), wahl, q.Antworten.Count); });
        K.Fragen.BeiAntwort("expeditionen/rechte", (q, wahl) =>
        {
            if (Geplant((int)q.Zahl) is not { } f || !_exp.TryGetValue(f.Nr, out var x) || !K.Bestand.Lebt(q.Von) || f.Leute.Contains(q.Von)) return; if (wahl == 0 && !K.Geld.RechteVerkauft(f.Nr)) K.Geld.SetzeRechte(f.Nr, K.Geld.Rechte(f.Nr) - 1);
            else if (K.Planung.Lebenstraum(q.Von)?.Berg != f.Ziel) { SagtWegenRechtenAb(f, q.Von); return; } SagtZuMitSatz(f, x, q.Von, Lies(q.Angabe));
        });
        K.Fragen.BeiAntwort("expeditionen/art", (q, wahl) => { if (Geplant((int)q.Zahl) is not { } f || Firmenfahrt(f.Nr)) return; var a = q.Angabe.Split(' '); if (Stelle((Expeditionsart)int.Parse(a[wahl], CultureInfo.InvariantCulture), f.Leiter, f.Ziel, f.Abreise) is { } plan) { Stelle(f.Nr, plan); FrageWen(f); } });
        K.Fragen.BeiAntwort("expeditionen/wen", (q, wahl) => { if (Geplant((int)q.Zahl) is not { } f || !_exp.TryGetValue(f.Nr, out var x)) return; var l = q.Angabe.Split(' ', StringSplitOptions.RemoveEmptyEntries); if (wahl >= l.Length) return; LadeEin(f.Nr, int.Parse(l[wahl], CultureInfo.InvariantCulture)); FrageWen(f); });
        K.Fragen.BeiAntwort("expeditionen/anschreiben", (q, wahl) => { if (wahl == 3) { if (!FrageEigenesTeam((int)q.Zahl, EigeneFahrt((int)q.Zahl))) Sage(Text("eigenes_team_nein"), 0); } else if (wahl < 3) SchreibeAn((int)q.Zahl, wahl switch { 0 => new Absprache(Beitragsart.Geteilt), 1 => new Absprache(Beitragsart.Gast, R.GastHoechstens, Aufgabe.Gast), _ => new Absprache(Beitragsart.Selbstkosten, 0, Aufgabe.Funk, Hoehengrenze.NurBasislager) }); });
        Auf<GenehmigungEntschieden>(m => { if (m.Erteilt && K.Fahrten.Finde(m.FahrtNr) is { Stand: Fahrtstand.Geplant } f) HoertDavon(f); });
        Auf<FahrtGeplant>(m => { if (m.Fahrt.Art == Fahrtart.Expedition && SelbstDran(m.Fahrt.Leiter) && !Firmenfahrt(m.Fahrt.Nr)) FrageArt(m.Fahrt); });
    }

    private static string Schreibe(Absprache a) => string.Join(',', (int)a.Geld, a.Betrag, (int)a.Aufgabe, (int)a.Hoehe, a.EigenesTeam ? 1 : 0);
    private static Absprache Lies(string s) { var a = s.Split(',').Select(x => int.Parse(x, CultureInfo.InvariantCulture)).ToArray(); return new((Beitragsart)a[0], a[1], (Aufgabe)a[2], (Hoehengrenze)a[3], a[4] != 0); }
    private void Sage(TextRef text, int wer) => K.Halte(Anhaltegrund.Einladung, wer, text);

    // ---- Was üblich ist (P149) -------------------------------------------------------------------------------------------------------------------------

    /// <summary>Freunde teilen, ein Mentor nimmt seinen Schützling umsonst mit, und zahlt ein Verein oder Staat alles, fahren alle frei mit.</summary>
    private Absprache Ueblich(Fahrt f, Expedition x, int wer)
    {
        if (!K.Bestand.Lebt(wer)) return new Absprache(Beitragsart.Geteilt); string beruf = K.Geld.Beruf(wer); var was = beruf == Geld.Berufe.Arzt ? Aufgabe.Arzt : beruf == Geld.Berufe.Kamera ? Aufgabe.Kamera : Aufgabe.Klettern;
        return new Absprache(wer != f.Leiter && K.Beziehungen.Mentor(wer) == f.Leiter || x.Marken.ContainsKey("frei") ? Beitragsart.Eingeladen : x.Geber.Length > 0 ? Beitragsart.Selbstkosten : Beitragsart.Geteilt, 0, was);
    }

    private int Gipfelplaetze(Expedition x) => x.Plan.Art == Expeditionsart.Belagerung ? R.GipfelplaetzeBelagerung : x.Plan.Kletterer;
    /// <summary>Versprochen wird nur, was da ist. Egoistische und Verantwortungslose versprechen auch mehr (P234).</summary>
    private bool VersprichtPlatz(Fahrt f, Expedition x) => x.Abgemacht.Count(a => a.Value.Hoehe == Hoehengrenze.Gipfelteam) < Gipfelplaetze(x) || Ist(f.Leiter, "egoistisch") || Ist(f.Leiter, "verantwortungslos");
    /// <summary>Einen festen Platz verlangt, für wen der Gipfel der Lebenstraum ist, und Ehrgeizige schon bei einem großen Projekt (P232). Unter Freunden will ohnehin jeder hinauf, dort fragt niemand danach.</summary>
    private bool WillGipfel(int wer, Fahrt f) { var (_, g) = K.Planung.WieGross(wer, f.Ziel, f.Route); return g == Zielgroesse.Traum || K.Planung.Lebenstraum(wer)?.Berg == f.Ziel || g == Zielgroesse.Gross && Ist(wer, "ehrgeizig"); }
    private void VersprichPlaetze(Fahrt f, Expedition x) { if (x.Plan.Art != Expeditionsart.Belagerung) return; foreach (int w in f.Leute) if (w != f.Leiter && !SelbstDran(w) && x.Abgemacht[w].Hoehe == Hoehengrenze.Offen && WillGipfel(w, f) && VersprichtPlatz(f, x)) x.Abgemacht[w] = x.Abgemacht[w] with { Hoehe = Hoehengrenze.Gipfelteam }; }

    // ---- Ein besseres Angebot (P233, P234) --------------------------------------------------------------------------------------------------------------

    /// <summary>Braucht der Leiter gerade ihn? Er ist sein Mentor oder enger Freund, oder ohne ihn schafft das Team die schwerste Stelle nicht.</summary>
    private bool WillIhnUnbedingt(int leiter, int wer) => K.Beziehungen.Mentor(wer) == leiter || K.Beziehungen.Sympathie(leiter, wer) >= R.FreundAb && K.Beziehungen.Sympathie(wer, leiter) >= R.FreundAb;

    public Absprache? BesseresAngebot(int leiter, int wer, string ziel, string route, DateOnly ab, DateOnly bis, Neingrund nein, bool gehtNichtOhne)
    {
        if (nein == Neingrund.KeinGeld)
        {
            // Umsonst mit kommt nur, wen der Leiter unbedingt will. Er zahlt dann auch dessen Reise
            if (!gehtNichtOhne && !WillIhnUnbedingt(leiter, wer)) return null; int kostet = Mitnehmen(leiter, wer, ziel, ab, bis); if (!SelbstDran(leiter) && K.Geld.Konto(leiter) - K.Planung.Zurueckgelegt(leiter) < kostet) return null; return K.Planung.WasSagtEr(wer, leiter, ziel, route, ab, bis, 0).Ja ? new Absprache(Beitragsart.Eingeladen) : null;
        }
        if (nein is not (Neingrund.KeineLust or Neingrund.ZuLeicht or Neingrund.ZuGefaehrlich) || !gehtNichtOhne || !K.Planung.HaetteZeit(wer, ab, bis)) return null; if (K.Planung.VerlangtAlsPro(wer, ziel, route, ab, bis) is not { } will) return null;
        // Einen Pro bezahlt ein Leiter nur, wenn er das Geld hat, und nicht mehr als üblich
        if (!SelbstDran(leiter) && (will > R.ProHoechstens || K.Geld.Konto(leiter) - K.Planung.Zurueckgelegt(leiter) < will + Mitnehmen(leiter, wer, ziel, ab, bis))) return null; return new Absprache(Beitragsart.Pro, will);
    }
    /// <summary>Was es kostet, jemanden mitzunehmen, der selbst nichts zahlt: seine Selbstkosten und die Reise.</summary>
    private int Mitnehmen(int leiter, int wer, string ziel, DateOnly ab, DateOnly bis) { var r = K.Zeit.Reise(wer, ziel, ab); return K.Geld.Kosten(leiter, ziel, Fahrtart.Expedition, 1, ab, Math.Max(1, bis.DayNumber - ab.DayNumber - r.TageHin - r.TageZurueck)).Selbstkosten + r.Kosten; }

    // ---- Der Spieler wird eingeladen (P84, P234) ------------------------------------------------------------------------------------------------------------

    public void LadeEin(int fahrtNr, int wer) => LadeEinMit(fahrtNr, wer, null);
    public void LadeEin(int fahrtNr, int wer, Absprache angebot) => LadeEinMit(fahrtNr, wer, angebot);
    public Absprache Uebliches(int fahrtNr, int wer) => Geplant(fahrtNr) is { } f && _exp.TryGetValue(fahrtNr, out var x) ? Ueblich(f, x, wer) : new Absprache(Beitragsart.Geteilt);
    public int Proschritt => R.ProMindestens; public int Prohoechstens => R.ProHoechstens; public int Gastbetrag => R.GastHoechstens;
    public int Anteil(int fahrtNr, Absprache a) => Geplant(fahrtNr) is { } f && _exp.TryGetValue(fahrtNr, out var x) ? Zahlt(f, x, a) : 0;
    /// <summary>Versprechen darf er auch mehr Plätze, als es gibt (P234). Einen Posten gibt es nur einmal, und Lohn zahlt nur, wer das Geld hat.</summary>
    public TextRef? HindernisAngebot(int fahrtNr, Absprache a)
    {
        if (Geplant(fahrtNr) is not { } f || !_exp.TryGetValue(fahrtNr, out var x)) return null; if (a.Hoehe == Hoehengrenze.NurBasislager && x.Plan.Posten <= x.Unten.Count) return Text("angebot_kein_posten"); if (a.Geld == Beitragsart.Gast && (x.Plan.Art == Expeditionsart.Alpinstil || x.Abgemacht.Values.Count(y => y.Geld == Beitragsart.Gast) >= R.GaesteHoechstens)) return Text("angebot_kein_gast");
        return a.Geld == Beitragsart.Pro && !LeiterHat(f, x, a.Betrag) ? Text("angebot_kein_geld", ("m", a.Betrag)) : null;
    }
    public TextRef? RechteFest(int fahrtNr) => Geplant(fahrtNr) is not { } f ? Text("rechte_fest_los") : K.Geld.RechteVerkauft(fahrtNr) ? Text("rechte_fest_verkauft") : f.Leute.Count > 1 || _exp.TryGetValue(fahrtNr, out var x) && x.Gefragt.Count > 0 ? Text("rechte_fest_gefragt") : null;
    private void LadeEinMit(int fahrtNr, int wer, Absprache? angebot)
    {
        if (Geplant(fahrtNr) is not { } f || f.Leute.Contains(wer) || !K.Bestand.Lebt(wer)) return; if (!PlatzImTeam(f)) { if (SelbstDran(f.Leiter)) Sage(Text("leer_leute", ("land", Landwort(Regel(f.Leiter, f.Ziel, f.Abreise, f.Leute.Count).Land)), ("ziel", Berg(f.Ziel)), ("zahl", HoechstensLeute(f.Leiter, f.Ziel, f.Abreise))), 0); return; } if (!_exp.TryGetValue(fahrtNr, out var x)) { if (f.Art != Fahrtart.Expedition) { Melde(new Eingeladen(wer, f.Leiter, f.Nr)); K.Planung.Frage(wer, f.Leiter, f.Ziel, f.Abreise, f.Rueckkehr, "expeditionen/antwort", f.Nr); return; } Uebliche(f); x = _exp[fahrtNr]; }
        x.Gefragt.Add(wer); Melde(new Eingeladen(wer, f.Leiter, f.Nr)); if (SelbstDran(wer)) { FrageEinladung(f, x, Ueblich(f, x, wer), false, null); return; }
        // Er überlegt, so lange es üblich ist (P84)
        x.Marken["wartet"] = x.Marken.GetValueOrDefault("wartet") + 1; Merke(K.Heute.AddDays(Ueberlegt(f, wer)), "expeditionen/sagt", wer, f.Nr, angebot is null ? "" : Schreibe(angebot));
    }
    private int Ueberlegt(Fahrt f, int wer) => Math.Clamp(f.Abreise.DayNumber - K.Heute.DayNumber - 1, 0, P.Antwort(Vorhabenart.Projekt, true, K.Heute.Year) * (K.Beziehungen.Kennt(wer, f.Leiter) ? 1 : 2));

    /// <summary>Wie viel er nach dieser Abmachung in die Kasse zahlt.</summary>
    private int Zahlt(Fahrt f, Expedition x, Absprache a)
    {
        if (a.Geld is Beitragsart.Eingeladen or Beitragsart.Pro) return 0; int leute = Math.Max(f.Leute.Count + 1, x.Plan.Gebraucht); var k = K.Geld.Kosten(f.Leiter, f.Ziel, f.Art, leute, f.Abreise, Bergtage(f), x.Plan); int je = (int)Math.Ceiling(k.Summe / (double)leute); return a.Geld switch { Beitragsart.Selbstkosten => Math.Min(je, k.Selbstkosten), Beitragsart.Gast => k.Selbstkosten + a.Betrag, _ => je };
    }
    private TextRef Geldsatz(Fahrt f, Expedition x, Absprache a, int wer) => a.Geld switch { Beitragsart.Eingeladen => Text("geld_frei"), Beitragsart.Pro => Text("geld_pro", ("m", a.Betrag)), _ => K.Zeit.Reise(wer, f.Ziel, f.Abreise).Kosten is var reise && reise > 0 ? Text("geld_teil", ("m", Zahlt(f, x, a)), ("reise", reise)) : Text("geld_teil_ohne_reise", ("m", Zahlt(f, x, a))) };

    /// <summary>In der Einladung stehen Leiter, Ziel, Zeitraum, Stil, Rolle, Geld, Rechte und wer noch mitkommt.</summary>
    private void FrageEinladung(Fahrt f, Expedition x, Absprache a, bool letztes, TextRef? vorher)
    {
        int ich = K.Spieler; var m = K.Planung.WasSagtEr(ich, f.Leiter, f.Ziel, f.Route, f.Abreise, f.Rueckkehr, Zahlt(f, x, a)); var rechte = K.Geld.Rechte(f.Nr); string mit = string.Join(", ", f.Leute.Where(w => w != f.Leiter).Take(4).Select(Name));
        string satz = string.Join('\n', new[] { vorher, Text("einladung", ("wer", Name(f.Leiter)), ("ziel", Berg(f.Ziel)), ("monat", Monat(f.Abreise)), ("jahr", f.Abreise.Year), ("tage", f.Rueckkehr.DayNumber - f.Abreise.DayNumber)), Text("stil_" + (int)x.Plan.Art, ("leute", Math.Max(x.Plan.Kletterer, f.Leute.Count + 1)), ("traeger", x.Plan.HochtraegerZahl)), mit.Length > 0 ? Text("mit_dabei", ("mit", mit), ("leute", mit.Split(", ").Length)) : null, Geldsatz(f, x, a, ich),
            a.Hoehe == Hoehengrenze.Gipfelteam ? Text("hoehe_gipfel") : a.Hoehe == Hoehengrenze.NurBasislager ? Text("hoehe_unten") : null, a.Aufgabe == Aufgabe.Klettern ? null : Text("aufgabe_" + (int)a.Aufgabe), rechte == Rechtestufe.JederAlles ? null : Text("rechte_" + (int)rechte) }.OfType<TextRef>().Select(T));
        // Verlangen kann er nur, was der Leiter gerade auch geben könnte. Sonst wäre jede Forderung dieselbe Absage
        var l = new List<(Wunsch W, TextRef T)> { (Wunsch.Zusagen, Zusage(Text("sagt_zu"), Text("sagt_zu_unterwegs"), was => Text("sagt_zu_absagen", ("was", was)), f.Abreise, f.Rueckkehr)) }; if (!letztes) foreach (var (w, t) in new[] { (Wunsch.Umsonst, Text("will_umsonst")), (Wunsch.Lohn, Text("will_lohn", ("m", Forderung(f)))), (Wunsch.Gipfel, Text("will_gipfel")), (Wunsch.Basislager, Text("will_unten")), (Wunsch.Rechte, Text("will_rechte")) }) if ((w == Wunsch.Rechte ? rechte != Rechtestufe.JederAlles : Neu(a, w)) && Gibt(f, x, a, w).Gibt) l.Add((w, t));
        l.Add((Wunsch.Nein, m.Ja ? Text("sagt_ab") : Text("sagt_ab_weil", ("grund", T(Planung.Planungstexte.Nein(m.Nein)))))); K.Fragen.Stelle("expeditionen/einladung", TextRef.Von("karriere_expeditionen.satz", ("satz", satz)), l.Select(y => y.T).ToArray(), m.Ja ? 0 : l.Count - 1, l.Count - 1, K.Heute.AddDays(Ueberlegt(f, ich)), f.Leiter, f.Nr, string.Join('\n', new[] { Schreibe(a) }.Concat(l.Select(y => ((int)y.W).ToString(CultureInfo.InvariantCulture))).Append(letztes ? "letztes" : "erstes")), Anhaltegrund.Einladung);
    }
    /// <summary>Hat er da schon etwas vor, steht gleich dabei, was er dafür absagt. Ist er dann noch unterwegs, steht das da (REDWM 21).</summary>
    private TextRef Zusage(TextRef einfach, TextRef unterwegs, Func<string, TextRef> absagen, DateOnly von, DateOnly bis) => K.Planung.WasFaelltWeg(von, bis) switch { null => unterwegs, { Count: 0 } => einfach, var l => absagen(string.Join(", ", l.Select(f => Berg(f.Ziel)))) };
    /// <summary>Was seine Figur verlangen würde. Kann sie es sich nicht vorstellen, ist es der Lohn, der ihr entgeht.</summary>
    private int Forderung(Fahrt f) => Math.Max(R.ProMindestens, K.Planung.VerlangtAlsPro(K.Spieler, f.Ziel, f.Route, f.Abreise, f.Rueckkehr) ?? (int)Math.Round(K.Geld.Lohn(K.Spieler) * (f.Rueckkehr.DayNumber - f.Abreise.DayNumber) / 30.4));

    /// <summary>Steht das nicht ohnehin schon im Angebot?</summary>
    private static bool Neu(Absprache a, Wunsch w) => w switch { Wunsch.Umsonst => a.Geld is not (Beitragsart.Eingeladen or Beitragsart.Pro), Wunsch.Lohn => a.Geld != Beitragsart.Pro, Wunsch.Gipfel => a.Hoehe != Hoehengrenze.Gipfelteam, _ => a.Hoehe != Hoehengrenze.NurBasislager };
    /// <summary>Lässt sich der Leiter darauf ein, und wie sieht die Abmachung dann aus?</summary>
    private (bool Gibt, Absprache Neu) Gibt(Fahrt f, Expedition x, Absprache a, Wunsch w)
    {
        int ich = K.Spieler;
        bool braucht = f.Leute.Count < x.Plan.Gebraucht || BesterFuerDieStelle(f, ich), will = WillIhnUnbedingt(f.Leiter, ich); bool gibt; var neu = a;
        switch (w)
        {
            case Wunsch.Umsonst: neu = a with { Geld = Beitragsart.Eingeladen, Betrag = 0 }; gibt = (braucht || will) && LeiterHat(f, x, Mitnehmen(f.Leiter, ich, f.Ziel, f.Abreise, f.Rueckkehr)); break;
            case Wunsch.Lohn: int m = Forderung(f); neu = a with { Geld = Beitragsart.Pro, Betrag = m }; gibt = braucht && m <= R.ProHoechstens && LeiterHat(f, x, m + Mitnehmen(f.Leiter, ich, f.Ziel, f.Abreise, f.Rueckkehr)); break;
            case Wunsch.Gipfel: neu = a with { Hoehe = Hoehengrenze.Gipfelteam }; gibt = VersprichtPlatz(f, x); break;
            // Nachgeben kann er, wenn er ihn für die schwerste Stelle braucht oder ab Sympathie 68, und nur, solange nichts verkauft ist (P294)
            case Wunsch.Rechte: gibt = !K.Geld.RechteVerkauft(f.Nr) && (BesterFuerDieStelle(f, ich) || K.Beziehungen.Sympathie(f.Leiter, ich) >= R.GrundAbSympathie); break;
            default: neu = a with { Hoehe = Hoehengrenze.NurBasislager, Aufgabe = FreierPosten(x, ich) ?? Aufgabe.Beobachter }; gibt = x.Plan.Posten > x.Unten.Count || will; break;
        }
        return (gibt, neu);
    }

    /// <summary>Der Spieler hat geantwortet. Ein Gegenangebot je Seite, danach heißt es ja oder nein.</summary>
    private void Reagiere(Fahrt f, Expedition x, Absprache a, Wunsch w, bool letztes)
    {
        int ich = K.Spieler; if (w == Wunsch.Nein) { Melde(new Abgesagt(ich, f.Leiter, f.Ziel, Neingrund.AnderePlaene)); return; } if (w == Wunsch.Zusagen) { SagtZu(f, x, ich, a); return; }
        var (gibt, neu) = Gibt(f, x, a, w);      // in der Zwischenzeit kann ein anderer den Platz bekommen haben
        if (gibt && w == Wunsch.Rechte && K.Geld.Rechte(f.Nr) is > Rechtestufe.JederAlles and var bisher) K.Geld.SetzeRechte(f.Nr, bisher - 1);
        FrageEinladung(f, x, gibt ? neu : a, true, Text(gibt ? "leiter_ja" : w == Wunsch.Gipfel ? "leiter_nein_gipfel" : w == Wunsch.Basislager ? "leiter_nein_unten" : WarumNicht(f, x, w), ("wer", Name(f.Leiter))));
    }
    /// <summary>Er soll nichts zahlen oder sogar Lohn bekommen, und der Leiter will nicht. Das Team ist komplett, er verlangt zu viel, oder es ist kein Geld da (REDWM 62).</summary>
    private string WarumNicht(Fahrt f, Expedition x, Wunsch w)
    {
        bool braucht = f.Leute.Count < x.Plan.Gebraucht || BesterFuerDieStelle(f, K.Spieler); if (!braucht && (w == Wunsch.Lohn || !WillIhnUnbedingt(f.Leiter, K.Spieler))) return "leiter_nein_braucht_nicht"; return w == Wunsch.Lohn && Forderung(f) > R.ProHoechstens ? "leiter_nein_zuviel" : "leiter_nein_geld";
    }
    /// <summary>Kommt das Team ohne ihn an der schwersten Stelle nicht weiter?</summary>
    private bool BesterFuerDieStelle(Fahrt f, int wer) { double Gut(int w) => Math.Max(K.Leute.Koennen(w, Faehigkeit.Fels), K.Leute.Koennen(w, Faehigkeit.Eis)); double h = Gut(wer); return f.Leute.All(w => Gut(w) < h); }
    private bool LeiterHat(Fahrt f, Expedition x, int m) => (x.Geber.Length > 0 ? K.Geld.Geberkasse(x.Geber) : K.Geld.Konto(f.Leiter) - K.Planung.Zurueckgelegt(f.Leiter)) >= m;

    private void SagtZu(Fahrt f, Expedition x, int wer, Absprache a)
    {
        if (f.Leute.Contains(wer)) return; if (SelbstDran(wer) && PlatzImTeam(f)) K.Planung.MachtFrei(f.Abreise, f.Rueckkehr); if (!K.Fahrten.Dazu(f, wer)) { if (SelbstDran(wer)) Sage(Text(PlatzImTeam(f) ? "geht_nicht_unterwegs" : "geht_nicht_voll", ("ziel", Berg(f.Ziel))), f.Leiter); else if (SelbstDran(f.Leiter)) Sage(Text(PlatzImTeam(f) ? "kommt_nicht" : "geht_nicht_voll", ("ziel", Berg(f.Ziel)), ("wer", Name(wer)), ("grund", T(Planung.Planungstexte.Nein(Neingrund.AnderePlaene)))), wer); Melde(new Abgesagt(wer, f.Leiter, f.Ziel, Neingrund.AnderePlaene)); return; } Vereinbare(f, x, wer, a); Melde(new Zugesagt(wer, f.Leiter, f.Ziel)); if (wer != f.Leiter && !K.Beziehungen.Kennt(wer, f.Leiter)) K.Beziehungen.LerntKennen(wer, f.Leiter, Kennenlernort.UeberFreunde);
    }

    // ---- Der Spieler lädt ein (P84, P243) ---------------------------------------------------------------------------------------------------------------------

    /// <summary>Wie soll sie gehen? Er sieht jede Art mit Leuten, Hochträgern und Kosten, und seine Figur sagt, welche sie nähme.</summary>
    private void FrageArt(Fahrt f)
    {
        int ich = f.Leiter; int tage = Bergtage(f); var l = Kleiner.Select(a => Stelle(a, ich, f.Ziel, f.Abreise)).OfType<Aufstellung>().Where(p => p.Art != Expeditionsart.Belagerung || K.Regeln.Berge[f.Ziel].Hoehe >= 8000).ToArray(); if (l.Length < 2) { FrageWen(f); return; } int Kopf(Aufstellung p) => (int)Math.Ceiling(K.Geld.Kosten(ich, f.Ziel, f.Art, p.Kletterer, f.Abreise, tage, p).Summe / (double)p.Kletterer);
        double da = Math.Max(0, K.Geld.Konto(ich) - K.Planung.Zurueckgelegt(ich)) + Math.Max(0, K.Geld.Ueberschuss(ich)) * 12.0 * R.LagernJahre; var rat = WieGehtEr(ich, f.Ziel, f.Abreise, tage, da); int vor = rat is null ? l.Length - 1 : Math.Max(0, Array.FindIndex(l, p => p.Art == rat.Art));
        K.Fragen.Stelle("expeditionen/art", Text("frage_art", ("ziel", Berg(f.Ziel)), ("monat", Monat(f.Abreise)), ("jahr", f.Abreise.Year)), l.Select(p => Text("art_" + (int)p.Art, ("leute", p.Kletterer), ("traeger", p.HochtraegerZahl), ("posten", p.Posten), ("m", Kopf(p)))).ToArray(), vor, vor, K.Heute.AddDays(14), 0, f.Nr, string.Join(' ', l.Select(p => (int)p.Art)));
    }
    /// <summary>Solange Plätze frei sind, schlägt seine Figur drei Leute vor. Er sucht sich einen aus oder lässt es.</summary>
    private void FrageWen(Fahrt f)
    {
        if (Firmenfahrt(f.Nr) || !_exp.TryGetValue(f.Nr, out var x) || f.Leute.Count + x.Marken.GetValueOrDefault("wartet") >= x.Plan.Kletterer || K.Fragen.Offen.Any(q => q.Art == "expeditionen/wen" && q.Zahl == f.Nr)) return; var l = K.Planung.WenFragen(f.Leiter, f.Ziel, f.Route, f.Abreise, f.Rueckkehr).Where(w => !f.Leute.Contains(w) && !x.Gefragt.Contains(w)).Take(3).ToArray(); if (l.Length == 0) return;
        K.Fragen.Stelle("expeditionen/wen", Text("frage_wen", ("ziel", Berg(f.Ziel)), ("frei", x.Plan.Kletterer - f.Leute.Count)), l.Select(w => Text("frag_ihn", ("wer", Name(w)), ("fels", K.Beziehungen.Schaetzt(f.Leiter, w, Faehigkeit.Fels).Mitte), ("eis", K.Beziehungen.Schaetzt(f.Leiter, w, Faehigkeit.Eis).Mitte), ("hoehe", K.Beziehungen.Schaetzt(f.Leiter, w, Faehigkeit.Hoehe).Mitte))).Append(Text("niemand_mehr")).ToArray(), 0, l.Length, K.Heute.AddDays(14), 0, f.Nr, string.Join(' ', l));
    }

    /// <summary>Der Eingeladene antwortet: Ja, Nein, oder er will etwas dafür.</summary>
    private void Sagt(int nr, int wer, string angebot = "")
    {
        if (Geplant(nr) is not { } f || !_exp.TryGetValue(nr, out var x)) return; x.Marken["wartet"] = Math.Max(0, x.Marken.GetValueOrDefault("wartet") - 1); if (f.Leute.Contains(wer) || !K.Bestand.Lebt(wer)) return; bool mitBedingung = angebot.Length > 0; var a = mitBedingung ? Lies(angebot) : Ueblich(f, x, wer); var m = K.Planung.WasSagtEr(wer, f.Leiter, f.Ziel, f.Route, f.Abreise, f.Rueckkehr, Zahlt(f, x, a)); bool ich = SelbstDran(f.Leiter);
        // Für Geld macht er es, wenn es ihm reicht (P233). Will er hinauf, bleibt er nicht unten
        if (!m.Ja && a.Geld == Beitragsart.Pro && m.Nein is Neingrund.KeineLust or Neingrund.ZuLeicht or Neingrund.ZuGefaehrlich && K.Planung.HaetteZeit(wer, f.Abreise, f.Rueckkehr) && K.Planung.EchterPreis(wer, f.Ziel, f.Route, f.Abreise, f.Rueckkehr) <= a.Betrag) m = new Mitkommer(wer, true, Neingrund.Keiner, Jagrund.Keiner);
        if (m.Ja && a.Hoehe == Hoehengrenze.NurBasislager && WillGipfel(wer, f)) m = new Mitkommer(wer, false, Neingrund.KeineLust, Jagrund.Keiner);
        if (m.Ja)
        {
            if (a.Hoehe == Hoehengrenze.Offen && x.Plan.Art == Expeditionsart.Belagerung && WillGipfel(wer, f)) { a = a with { Hoehe = Hoehengrenze.Gipfelteam }; if (ich) { FrageGegenangebot(f, x, wer, a); return; } if (!VersprichtPlatz(f, x)) a = a with { Hoehe = Hoehengrenze.Offen }; }
            if (RechtePassen(f, wer, a)) SagtZuMitSatz(f, x, wer, a); return;
        }
        if (BesseresAngebot(f.Leiter, wer, f.Ziel, f.Route, f.Abreise, f.Rueckkehr, m.Nein, ich || f.Leute.Count < x.Plan.Gebraucht) is { } b) { if (ich) FrageGegenangebot(f, x, wer, b); else SagtZu(f, x, wer, b); return; }
        Melde(new Abgesagt(wer, f.Leiter, f.Ziel, m.Nein)); if (ich) { Sage(Text("kommt_nicht", ("wer", Name(wer)), ("grund", T(Planung.Planungstexte.Nein(m.Nein)))), wer); FrageWen(f); }
    }
    private void SagtZuMitSatz(Fahrt f, Expedition x, int wer, Absprache a) { SagtZu(f, x, wer, a); if (SelbstDran(f.Leiter)) { if (f.Leute.Contains(wer)) Sage(Text("kommt_mit", ("wer", Name(wer)), ("ziel", Berg(f.Ziel))), wer); FrageWen(f); } }
    private void SagtWegenRechtenAb(Fahrt f, int wer) { Melde(new Abgesagt(wer, f.Leiter, f.Ziel, Neingrund.KeineRechte)); if (!SelbstDran(f.Leiter)) return; Sage(Text("kommt_nicht", ("wer", Name(wer)), ("grund", T(Planung.Planungstexte.Nein(Neingrund.KeineRechte)))), wer); FrageWen(f); }
    /// <summary>Stolze, Ehrgeizige und wer davon lebt, verhandeln einmal über die Rechte nach (P294). Gibt der Leiter nach, gilt es für alle. Bleibt er hart, kommt nur, für wen es der Lebenstraum ist.</summary>
    private bool RechtePassen(Fahrt f, int wer, Absprache a)
    {
        if (!K.Geld.WillMehrRechte(f.Nr, wer)) return true; bool traum = K.Planung.Lebenstraum(wer)?.Berg == f.Ziel, braucht = BesterFuerDieStelle(f, wer);
        if (SelbstDran(f.Leiter))
        {
            if (K.Geld.RechteVerkauft(f.Nr)) { if (traum) return true; SagtWegenRechtenAb(f, wer); return false; } bool gaebe = braucht || K.Beziehungen.Sympathie(f.Leiter, wer) >= R.GrundAbSympathie;
            K.Fragen.Stelle("expeditionen/rechte", Text("frage_rechte_" + (int)K.Geld.Rechte(f.Nr), ("wer", Name(wer)), ("ziel", Berg(f.Ziel))), new[] { Text("rechte_nachgeben"), Text("rechte_bleiben") }, gaebe ? 0 : 1, 1, K.Heute.AddDays(14), wer, f.Nr, Schreibe(a), Anhaltegrund.Einladung); return false;
        }
        var s = K.Geld.VerhandeltRechte(f.Nr, wer, braucht, traum); if (s is null) { SagtWegenRechtenAb(f, wer); return false; } if (s < K.Geld.Rechte(f.Nr)) K.Geld.SetzeRechte(f.Nr, s.Value); return true;
    }
    private void FrageGegenangebot(Fahrt f, Expedition x, int wer, Absprache a)
    {
        // Ab Sympathie 68 merkt man, dass er blufft (P234)
        bool blufft = a.Geld == Beitragsart.Pro && K.Beziehungen.Sympathie(f.Leiter, wer) >= R.GrundAbSympathie && K.Planung.EchterPreis(wer, f.Ziel, f.Route, f.Abreise, f.Rueckkehr) < a.Betrag; var text = a.Geld == Beitragsart.Pro ? Text(blufft ? "will_geld_blufft" : "will_geld", ("wer", Name(wer)), ("m", a.Betrag)) : a.Geld == Beitragsart.Eingeladen ? Text("hat_kein_geld", ("wer", Name(wer)), ("m", Mitnehmen(f.Leiter, wer, f.Ziel, f.Abreise, f.Rueckkehr))) : Text("will_platz", ("wer", Name(wer)), ("frei", Math.Max(0, Gipfelplaetze(x) - x.Abgemacht.Count(y => y.Value.Hoehe == Hoehengrenze.Gipfelteam))));
        var l = new List<TextRef> { Text("einverstanden") }; if (a.Geld == Beitragsart.Pro) { if (a.Betrag / 2 > 0) l.Add(Text("biete_haelfte", ("m", a.Betrag / 2))); } else if (a.Hoehe == Hoehengrenze.Gipfelteam) l.Add(Text("ohne_platz")); l.Add(Text("dann_nicht")); K.Fragen.Stelle("expeditionen/gegenangebot", text, l, 0, l.Count - 1, K.Heute.AddDays(14), wer, f.Nr, Schreibe(a), Anhaltegrund.Einladung);
    }
    private void NachGegenangebot(Fahrt f, Expedition x, int wer, Absprache a, int wahl, int wahlen)
    {
        if (!K.Bestand.Lebt(wer)) return; bool ja = wahl == 0; if (wahl == 1 && wahlen == 3)
        {
            // Unter seinem echten Preis sagt er nein, darüber am Ende ja. Ohne festen Platz kommt nur mit, für wen es nicht der Lebenstraum ist
            if (a.Geld == Beitragsart.Pro) { ja = K.Planung.EchterPreis(wer, f.Ziel, f.Route, f.Abreise, f.Rueckkehr) <= a.Betrag / 2; a = a with { Betrag = a.Betrag / 2 }; } else { ja = K.Planung.Lebenstraum(wer)?.Berg != f.Ziel; a = a with { Hoehe = Hoehengrenze.Offen }; }
            Sage(Text(ja ? "nimmt_an" : "nimmt_nicht_an", ("wer", Name(wer))), wer);
        }
        if (ja) SagtZu(f, x, wer, a); else Melde(new Abgesagt(wer, f.Leiter, f.Ziel, Neingrund.KeinGeld)); FrageWen(f);
    }

    // ---- Einen Leiter anschreiben (P235) ------------------------------------------------------------------------------------------------------------------------

    /// <summary>Eine Genehmigung ist kein Geheimnis. Will der Spieler auf diesen Berg, erfährt er davon und kann den Leiter anschreiben.</summary>
    private void HoertDavon(Fahrt f)
    {
        if (!K.SpielerLebt || !SelbstDran(K.Spieler) || f.Leute.Contains(K.Spieler) || _dach.ContainsKey(f.Nr) || !_exp.TryGetValue(f.Nr, out var x) || x.Gefragt.Contains(K.Spieler) || Verschlossen(f.Leiter) || !WillDorthin(K.Spieler, f.Ziel) || f.Abreise < K.Heute.AddMonths(R.LeuteMonate) || !K.Fahrten.Frei(K.Spieler, f.Abreise, f.Rueckkehr) || K.Fragen.Offen.Any(q => q.Art == "expeditionen/anschreiben")) return;
        x.Gefragt.Add(K.Spieler); K.Fragen.Stelle("expeditionen/anschreiben", Text("frage_anschreiben", ("wer", Name(f.Leiter)), ("ziel", Berg(f.Ziel)), ("monat", Monat(f.Abreise)), ("jahr", f.Abreise.Year)), new[] { Text("als_teilnehmer"), Text("als_gast", ("m", R.GastHoechstens)), Text("als_helfer"), Text("eigenes_team"), Text("nicht_schreiben") }, 0, 4, K.Heute.AddDays(30), f.Leiter, f.Nr);
    }
    /// <summary>Expeditionen der Sowjetunion bis 1989 und Chinas kann man nicht anschreiben (P83).</summary>
    private bool Verschlossen(int leiter) => Startregeln.Staatskader(Wer(leiter).Land, K.Heute.Year);
    private bool WillDorthin(int wer, string ziel) => K.Planung.Lebenstraum(wer)?.Berg == ziel || K.Planung.Ziele(wer).Any(z => z.Berg == ziel);

    public void SchreibeAn(int fahrtNr, Absprache wunsch) { if (Geplant(fahrtNr) is { } f && _exp.ContainsKey(fahrtNr) && !f.Leute.Contains(K.Spieler) && !Verschlossen(f.Leiter)) Merke(K.Heute.AddDays(Ueberlegt(f, K.Spieler)), "expeditionen/post", K.Spieler, fahrtNr, Schreibe(wunsch)); }
    /// <summary>Der Leiter antwortet. Er nimmt einen, wenn Platz ist und er etwas davon hat: Geld, jemanden für die schwerste Stelle oder einen freien Posten.</summary>
    private void LeiterSchreibt(int nr, Absprache a)
    {
        if (!K.SpielerLebt || Geplant(nr) is not { } f || !_exp.TryGetValue(nr, out var x) || f.Leute.Contains(K.Spieler)) return; int ich = K.Spieler; bool platz = f.Leute.Count < x.Plan.Kletterer || x.Plan.Art == Expeditionsart.Belagerung && f.Leute.Count < R.BelagerungBis; bool gut = K.Planung.WenFragen(f.Leiter, f.Ziel, f.Route, f.Abreise, f.Rueckkehr, 200).Contains(ich) || Reicht(f, ich);
        if (a.EigenesTeam) { MitlaufPost(nr, $"0\n{Z(new Leiten.Mitlaufabsprache(true, 0, Leiten.Mitbenutzt.Alles, Leiten.Gipfelvorrang.Offen))}\n1"); return; }          // so stand es in älteren Spielständen
        bool ja = a.Hoehe == Hoehengrenze.NurBasislager ? x.Plan.Posten > x.Unten.Count : a.Geld == Beitragsart.Gast ? x.Abgemacht.Values.Count(y => y.Geld == Beitragsart.Gast) < R.GaesteHoechstens && x.Plan.Art != Expeditionsart.Alpinstil : platz && gut;
        if (!ja) { Sage(Text(platz || a.Geld == Beitragsart.Gast ? "leiter_nein_koennen" : "leiter_nein_voll", ("wer", Name(f.Leiter)), ("ziel", Berg(f.Ziel))), f.Leiter); return; }
        if (a.Geld == Beitragsart.Geteilt) a = Ueblich(f, x, ich); if (a.Hoehe == Hoehengrenze.NurBasislager && FreierPosten(x, ich) is { } p) a = a with { Aufgabe = p }; FrageEinladung(f, x, a, true, Text("leiter_ja", ("wer", Name(f.Leiter))));
    }
    /// <summary>So weit nimmt ihn der Leiter mit: die Höhe muss er vertragen, und keine Stelle darf mehr als zwei Punkte zu schwer sein (P170).</summary>
    private bool Reicht(Fahrt f, int wer) { var r = K.Fern.Routen(f.Ziel).FirstOrDefault(y => y.Id == f.Route); return (r is null || Math.Min(K.Leute.Koennen(wer, Faehigkeit.Fels) - r.Fels, K.Leute.Koennen(wer, Faehigkeit.Eis) - r.Eis) >= -2) && K.Leute.Koennen(wer, Faehigkeit.Hoehe) >= P.HoeheBraucht(K.Regeln.Berge[f.Ziel].Hoehe) - 1; }

    /// <summary>Eigene Fahrten, die auf der Genehmigung einer anderen Expedition mitlaufen (P235).</summary>
    private readonly SortedDictionary<int, int> _dach = new();
    /// <summary>Die eigene geplante Fahrt des Spielers zu diesem Berg in derselben Saison, für die er noch keine Genehmigung hat, 0 wenn es keine gibt.</summary>
    public int EigeneFahrt(int dachNr) => Geplant(dachNr) is { } g ? K.Fahrten.Von(K.Spieler).FirstOrDefault(f => f.Stand == Fahrtstand.Geplant && f.Art == Fahrtart.Expedition && f.Leiter == K.Spieler && f.Ziel == g.Ziel && f.Nr != dachNr && SelbeSaison(f, g) && !DarfLos(f.Nr))?.Nr ?? 0 : 0;

    // ---- Nach dem Berg: Hat der Leiter gehalten, was er versprach (P234)? -----------------------------------------------------------------------------------------

    private void NachDemBerg(Fahrt f, Expedition x, Bergergebnis e)
    {
        if (Firmenfahrt(f.Nr)) return; if (e.Oben.Count > 0 && f.Art == Fahrtart.Expedition) _zuletzt[f.Ziel] = x.Plan.Art; BilanzNachTour(f, x, e); if (e.Oben.Count == 0) return;
        foreach (var (w, a) in x.Abgemacht)
        {
            if (w == f.Leiter || a.Hoehe != Hoehengrenze.Gipfelteam || !K.Bestand.Lebt(w) || !K.Bestand.Lebt(f.Leiter)) continue; if (e.Oben.Contains(w)) { K.Beziehungen.HaeltWort(f.Leiter, w, true, f.Nr); continue; }
            // Andere waren oben, er nicht. Ein guter Grund ist nur, dass er krank, verletzt oder zu schwach war. ANNAHME: War er gesund, hielt ihn der Leiter für zu schwach
            double mal = SiehtEsEin(w, f, x.Verletzt.GetValueOrDefault(w, -1)) ? 0 : x.Abgemacht.Count(y => y.Value.Hoehe == Hoehengrenze.Gipfelteam) > Gipfelplaetze(x) ? 1 : R.VersprechenHalb; if (mal > 0) K.Beziehungen.BrichtAbsprache(f.Leiter, w, f.Nr, mal);
            if (w == K.Spieler) Sage(Text(mal > 0 ? "platz_verloren" : "platz_verloren_grund", ("wer", Name(f.Leiter)), ("ziel", Berg(f.Ziel)), ("oben", string.Join(", ", e.Oben.Take(3).Select(Name))), ("leute", Math.Min(3, e.Oben.Count()))), f.Leiter); K.Beziehungen.VerliertGegen(w, e.Oben[0], mal > 0 ? Verlorenart.Unfair : Verlorenart.Fair);
        }
    }
    private bool SiehtEsEin(int wer, Fahrt f, int verletzt)
    {
        if (verletzt >= (int)global::MountainMaster.Kern.Stufe.Schwer) return true; bool schwierig = Ist(wer, "stur") || Ist(wer, "stolz") || Ist(wer, "egoistisch"), traum = K.Planung.Lebenstraum(wer)?.Berg == f.Ziel; return verletzt == (int)global::MountainMaster.Kern.Stufe.Mittel ? !(schwierig && traum) : K.Beziehungen.Vertrauen(wer, f.Leiter) >= R.VersprechenVertrauen && !schwierig && !traum;
    }

    private void SchreibeEinladen(JsonObject teil)
    {
        if (_weigert.Count > 0) teil["weigert"] = new JsonArray(_weigert.Select(z => (JsonNode?)new JsonArray(z.Key, z.Value)).ToArray());
        if (_firmaPause.Count > 0) teil["firmapause"] = new JsonArray(_firmaPause.Select(z => (JsonNode?)new JsonArray(z.Key, z.Value)).ToArray());
        teil["zuletzt"] = new JsonArray(_zuletzt.Select(z => (JsonNode?)new JsonArray(z.Key, (int)z.Value)).ToArray()); if (_dach.Count > 0) teil["dach"] = new JsonArray(_dach.SelectMany(d => new JsonNode?[] { d.Key, d.Value }).ToArray()); SchreibeMitlaufen(teil);
    }
    private void LiesEinladen(JsonObject teil)
    {
        _weigert.Clear(); foreach (var z in teil["weigert"]?.AsArray() ?? new JsonArray()) _weigert[z![0]!.GetValue<int>()] = z[1]!.GetValue<int>();
        _firmaPause.Clear(); foreach (var z in teil["firmapause"]?.AsArray() ?? new JsonArray()) _firmaPause[z![0]!.GetValue<int>()] = z[1]!.GetValue<int>();
        _zuletzt.Clear(); _dach.Clear(); foreach (var z in teil["zuletzt"]!.AsArray()) _zuletzt[z![0]!.GetValue<string>()] = (Expeditionsart)z[1]!.GetValue<int>(); foreach (var d in (teil["dach"]?.AsArray() ?? new JsonArray()).Chunk(2)) _dach[d[0]!.GetValue<int>()] = d[1]!.GetValue<int>(); LiesMitlaufen(teil);
    }
}
