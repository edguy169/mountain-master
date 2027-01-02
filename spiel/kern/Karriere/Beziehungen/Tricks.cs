using System.Text.Json;
using System.Text.Json.Nodes;
using MountainMaster.Kern.Leiten;

namespace MountainMaster.Kern.Karriere.Beziehungen;

internal sealed partial class Beziehungsdaten
{
    private readonly double[] _trickSchwere = new double[4]; private double _anstand; private double _jeFuenf; private Dictionary<UInt128, double> _anstandMal = null!, _versuchungMal = null!;
    private double _gross, _traum, _rivale;
    public Erzaehlregeln Erzaehlen { get; private set; } = null!;
    public (UInt128 Sofort, double Sympathie, int Alter) Auspacken { get; private set; }
    public double GegenDieArt { get; private set; }

    private readonly double[] _erkennt = new double[11];
    /// <summary>Wie oft jemand mit dieser Risikoeinschätzung etwas durchschaut. Zwischen den Stufen der Tabelle wird gleichmäßig weitergezählt.</summary>
    public double Erkennt(int risiko) => _erkennt[Math.Clamp(risiko, 0, 10)];

    private void LiesTricks(JsonElement d)
    {
        var stufen = _r.Daten["wissen_lernen"].GetProperty("risikoeinschaetzung").EnumerateObject().Select(p => (Ab: int.Parse(p.Name, System.Globalization.CultureInfo.InvariantCulture), Wert: p.Value.GetDouble())).OrderBy(p => p.Ab).ToArray();
        for (int i = 0; i <= 10; i++) { var u = stufen.Last(s => s.Ab <= i); var o = stufen.First(s => s.Ab >= i); _erkennt[i] = o.Ab == u.Ab ? u.Wert : u.Wert + (o.Wert - u.Wert) * (i - u.Ab) / (o.Ab - u.Ab); }
        Erzaehlen = new Erzaehlregeln(d);
        var t = d.GetProperty("trickst"); var a = t.GetProperty("anstand"); var v = t.GetProperty("versuchung"); var s = t.GetProperty("schwere");
        (_anstand, _jeFuenf, _gross, _traum, _rivale) = (Z(a, "immer"), Z(a, "sympathie_je_5_ueber_50"), Z(v, "gross"), Z(v, "traum"), Z(v, "rivale_will_dasselbe"));
        _anstandMal = a.EnumerateObject().Where(p => _nachName.ContainsKey(p.Name)).ToDictionary(p => Bit(p.Name), p => p.Value.GetDouble()); _versuchungMal = v.EnumerateObject().Where(p => _nachName.ContainsKey(p.Name)).ToDictionary(p => Bit(p.Name), p => p.Value.GetDouble());
        (_trickSchwere[0], _trickSchwere[1], _trickSchwere[2], _trickSchwere[3]) = (Z(s, "plan verheimlichen"), Z(s, "falsches erzählen"), Z(s, "gegen die absprache"), Z(s, "opfer beschuldigen"));
        var p2 = d.GetProperty("auspacken"); Auspacken = (Maske(p2.GetProperty("sofort")), Z(p2, "spaeter_sympathie_unter"), G(p2, "spaeter_ab_alter")); GegenDieArt = Z(d.GetProperty("spieler"), "gegen_die_eigene_art_kostet_verfassung");
    }

    /// <summary>Er macht es, wenn die Versuchung größer ist als sein Anstand und die Schwere zusammen (Vorlage tricks_probe). Ohne großes Ziel gibt es nichts, wofür es sich lohnt.</summary>
    public bool Trickst(UInt128 z, Trick was, double sympathie, bool gross, bool traum, bool andererWillEs)
    {
        double a = _anstand + (sympathie - 50) / 5 * _jeFuenf, v = (traum ? _traum : gross ? _gross : 0) + (andererWillEs ? _rivale : 0);
        foreach (var (b, x) in _anstandMal) if ((z & b) != 0) a += x; foreach (var (b, x) in _versuchungMal) if ((z & b) != 0) v += x;
        return v > a + _trickSchwere[(int)was];
    }
}

/// <summary>Ein Trick, von dem noch nicht jeder weiß.</summary>
internal sealed record Geheimnis(int Taeter, int Opfer, Trick Was, int Fahrt, int Seit, bool FastTot, double Mal, string Ziel, int[] Mitwisser, int[] Glaeubige);

// Unfaire Tricks und Geschichten (P238, P239, P240)
public sealed partial class Beziehungsthema
{
    private readonly List<Geheimnis> _geheim = new();
    /// <summary>Wer weiß, dass jemand an einem Berg etwas vorhat, weil der ihn danach gefragt hat: Wer, Wessen Plan, Ziel, Tag.</summary>
    private readonly List<(int Wer, int Wessen, string Ziel, int Am)> _kenntPlan = new();
    private int _fragtWieder;

    private void VerbindeTricks()
    {
        Auf<JahrBeginnt>(_ => MitwisserReden());
        Auf<ZielGesetzt>(m => { if (m.Ziel.Berg.Length > 0) FragtDenSpieler(m.Wer, m.Ziel.Berg); });
        Auf<FahrtGeplant>(m => { if (K.SpielerLebt && m.Fahrt.Leiter == K.Spieler) WasHastDuVor(m.Fahrt); else if (!IstSpieler(m.Fahrt.Leiter)) FragenSichGegenseitig(m.Fahrt); });
        Auf<FahrtVorbei>(m => { if (K.SpielerLebt && m.Fahrt.Leute.Contains(K.Spieler)) Bericht(m.Fahrt); FalschesFaelltAuf(m.Fahrt); LawineVorbei(m.Fahrt); });
        Frage("fragt_nach_berg", (f, w) => { ErzaehltDenBerg(f.Von, f.Angabe, w); });
        Frage("was_vor", (f, w) => { if (w == 0) WeissPlan(f.Von, K.Spieler, f.Angabe); else if (w == 2) { GegenDieArt(Trick.FalschesErzaehlen, f.Von, f.Angabe); Geheim(new(K.Spieler, f.Von, Trick.FalschesErzaehlen, (int)f.Zahl, Tag, false, .5, "", Array.Empty<int>(), Array.Empty<int>())); } });
        Frage("bericht", (f, w) => { if (w == 0 && f.Von != 0 && Lebt(f.Von)) Redet(f.Von); if (w == 2 && f.Von != 0) Beschuldige(K.Spieler, f.Von, (int)f.Zahl); if (w == 3 && f.Von != 0) WirftUeberlebenVor(K.Spieler, f.Von, (int)f.Zahl); });
        Frage("zur_rede", (f, w) => StehtRede(f.Angabe, w));
        Frage("opfer", (f, w) => Wehrt(f.Von, w));
    }

    // ---- Wer trickst (P240) ----------------------------------------------------------------------------------------------------------------------------------

    public bool WuerdeTricksen(int wer, Trick was, int gegen, bool lebenstraum, bool anderer = true, bool gross = true) => !(Liiert(wer, gegen) && K.Bestand[gegen].Art == Personenart.Kletterer) && D.Trickst(Zuege(wer), was, Sympathie(wer, gegen), gross, lebenstraum, anderer);
    /// <summary>Dasselbe für einen bestimmten Berg: Es zählt, wie wichtig der ihm wirklich ist.</summary>
    private bool WuerdeWegen(int wer, Trick was, int gegen, string ziel, bool anderer = true) => WuerdeTricksen(wer, was, gegen, IstTraum(wer, ziel), anderer, K.Planung.WieWichtig(wer, ziel) is var (gipfel, route) && (gipfel >= Entscheiden.Zielgewicht.Gross || route >= Entscheiden.Zielgewicht.Gross));
    private bool IstTraum(int wer, string ziel) => ziel.Length > 0 && K.Planung.Lebenstraum(wer)?.Berg == ziel;

    /// <summary>Seine Figur hat eine Meinung. Tut der Spieler etwas, das sie selbst nie täte, kostet es sie so viel wie ein gescheiterter Lebenstraum.</summary>
    public bool NieMeineArt(Trick was, int gegen, string ziel = "") => !(ziel.Length > 0 ? WuerdeWegen(K.Spieler, was, gegen, ziel) : WuerdeTricksen(K.Spieler, was, gegen, false, true, false));
    /// <summary>1, wenn seine Figur so etwas nie täte. Dann steht es schon bei der Antwort, bevor er sie wählt (P240).</summary>
    private (string, object) Nie(Trick was, int gegen, string ziel) => ("nie", NieMeineArt(was, gegen, ziel) ? 1 : 0);
    private void GegenDieArt(Trick was, int gegen, string ziel)
    {
        int ich = K.Spieler; if (!NieMeineArt(was, gegen, ziel)) return;
        K.Leute.Belastet(ich, D.GegenDieArt); Schreibe(0, TextRef.Von("karriere_beziehungen.nicht_deine_art"));
    }

    // ---- Was man sich über einen Berg erzählt (P238) --------------------------------------------------------------------------------------------------------------

    private void WeissPlan(int wer, int wessen, string ziel)
    {
        if (ziel.Length == 0 || wer == wessen) return;
        _kenntPlan.RemoveAll(x => x.Am < Tag - 365 * 3 || !Lebt(x.Wer) || !Lebt(x.Wessen) || x.Wer == wer && x.Wessen == wessen && x.Ziel == ziel);
        if (_kenntPlan.Count >= 400) _kenntPlan.RemoveAt(0);
        _kenntPlan.Add((wer, wessen, ziel, Tag)); Melde(new PlanVerraten(wessen, wer, ziel));
    }

    /// <summary>Wie genau er eine Linie kennt: 0 genau, 1 ziemlich sicher, 2 grob, 3 kaum, -1 gar nicht.</summary>
    private int Kenntnis(int wer, string ziel, Fernroute r)
    {
        double u = K.Fern.Unbekannt(wer, ziel, r.Id);
        return u <= .05 ? 0 : u <= .35 ? 1 : u <= .7 ? 2 : u < .999 ? 3 : -1;
    }

    public Bergerzaehlung FragtNachBerg(int wer, int gefragt, string ziel, string linie, bool imTausch = false)
    {
        var x = HoertVomBerg(wer, gefragt, ziel, linie, imTausch);
        if (IstSpieler(wer) && Lebt(gefragt)) SchreibeErzaehlt(x, ziel, linie);
        return x;
    }

    /// <summary>Der Spieler sieht nur, was der andere sagt (P240). Passt es gar nicht zur eigenen Schätzung, sagt seine Figur das dazu. Ob es gelogen war, sagt das Spiel nicht.</summary>
    private void SchreibeErzaehlt(Bergerzaehlung x, string ziel, string linie)
    {
        var wer = ("wer", (object)Name(x.Wer)); var berg = ("ziel", (object)(K.Regeln.Berge.Finde(ziel)?.Name ?? ""));
        if (x.Lebensgefaehrlich) Schreibe(x.Wer, TextRef.Von("karriere_beziehungen.berg_toedlich", wer, berg));
        if (x.WieViel != Erzaehlt.Alles || !x.Weiss) { if (!x.Lebensgefaehrlich) Schreibe(x.Wer, TextRef.Von(x.Weiss ? "karriere_beziehungen.berg_sagt_nichts" : "karriere_beziehungen.berg_weiss_nichts", wer, berg)); return; }
        var r = K.Fern.Routen(ziel).First(r => r.Id == linie); int ich = Kenntnis(K.Spieler, ziel, r);
        var eigen = Spanne(K.Spieler, r, linie, ich);
        Schreibe(x.Wer, TextRef.Von(ich >= 0 && (x.Von > eigen.Bis || x.Bis < eigen.Von) ? "karriere_beziehungen.berg_passt_nicht" : "karriere_beziehungen.berg_sagt", wer, berg, ("von", (int)Math.Round(x.Von)), ("bis", (int)Math.Round(x.Bis))));
    }

    /// <summary>So schwer hält jemand eine Linie. Wo die Wahrheit in der Spanne liegt, hängt fest an ihm und der Linie.</summary>
    private (double Von, double Bis) Spanne(int wer, Fernroute r, string linie, int breit)
    {
        double von = Math.Max(r.Fels, r.Eis) - breit * Math.Round(Fest("erzaehlt", wer, DateOnly.FromDayNumber(1 + Math.Abs(Kurz(linie)) % 3000000)), 1);
        return (von, von + breit);
    }

    private Bergerzaehlung HoertVomBerg(int wer, int gefragt, string ziel, string linie, bool imTausch)
    {
        var nichts = new Bergerzaehlung(gefragt, false, Erzaehlt.Nichts, 0, 0, false, false);
        if (wer == gefragt || !Lebt(wer) || !Lebt(gefragt) || K.Fern.Routen(ziel).FirstOrDefault(x => x.Id == linie) is not { } r) return nichts;
        WeissPlan(gefragt, wer, ziel);      // wer fragt, verrät sich
        int genau = Kenntnis(gefragt, ziel, r); if (genau < 0) return nichts;
        // Kletterpaare wissen dasselbe, und ein Mentor sagt alles, ehrlich und ganz
        bool ohneGrenze = Liiert(wer, gefragt) || IstMentor(gefragt, wer), will = !K.Ruhm.SchonGeschafft(ziel, linie) && WillEs(gefragt, ziel);
        var x = new Entscheiden.Person { Nummer = gefragt, Wesen = Wesen(gefragt) };
        var viel = ohneGrenze ? Erzaehlt.Alles : D.Erzaehlen.WasErSagt(x, Sympathie(gefragt, wer), will, imTausch);
        bool toedlich = r.Gefahr >= 2;
        bool dort = genau <= 1 || K.Ruhm.TourenVon(gefragt).Any(t => t.Ziel == ziel);
        if (viel != Erzaehlt.Alles) return new(gefragt, true, viel, 0, 0, viel != Erzaehlt.Nichts && toedlich, dort);
        // Er selbst kennt es auf so viele Punkte genau, und jeder erzählt eine Stufe ungenauer
        int breit = ohneGrenze ? genau : Math.Min(3, genau + 1); var spanne = Spanne(gefragt, r, linie, breit);
        if (!ohneGrenze && WuerdeWegen(gefragt, Trick.FalschesErzaehlen, wer, ziel, will))
        {
            spanne = D.Erzaehlen.Gelogen(spanne);
            Geheim(new(gefragt, wer, Trick.FalschesErzaehlen, 0, Tag, false, 1, ziel, Array.Empty<int>(), Array.Empty<int>()));
        }
        return new(gefragt, true, viel, Math.Round(Math.Clamp(spanne.Von, 1, 10), 1), Math.Round(Math.Clamp(spanne.Bis, 1, 10), 1), toedlich, dort);
    }
    private static int Kurz(string s) { unchecked { int h = 17; foreach (char c in s) h = h * 31 + c; return h == int.MinValue ? 0 : h; } }

    public Planauskunft FragtNachPlan(int wer, int gefragt)
    {
        return FragtNachPlan(wer, gefragt, K.Fahrten.Naechste(gefragt));
    }
    private Planauskunft FragtNachPlan(int wer, int gefragt, Fahrt? plan)
    {
        string ziel = plan?.Ziel ?? K.Planung.Ziele(gefragt).FirstOrDefault(z => z.Berg.Length > 0)?.Berg ?? "";
        if (ziel.Length == 0) return new(false, "");
        // Eine erteilte Genehmigung ist öffentlich (P235)
        bool oeffentlich = plan is { } f && K.Expeditionen.Genehmigung(ziel, f.Abreise, f.Leute.Count).Stand == Genehmigungsstand.Noetig && K.Expeditionen.DarfLos(f.Nr), auch = WillEs(wer, ziel);
        if (oeffentlich || !WuerdeWegen(gefragt, Trick.PlanVerheimlichen, wer, ziel, auch)) { WeissPlan(wer, gefragt, ziel); return new(true, ziel); }
        if (!WuerdeWegen(gefragt, Trick.FalschesErzaehlen, wer, ziel, auch)) return new(false, "");
        // Ein anderes Ziel zu nennen zählt als gelogen, sobald es herauskommt, aber nur halb
        var falsch = K.Zeit.Hausberge(gefragt).FirstOrDefault(z => z != ziel) ?? ""; if (falsch.Length == 0) return new(false, "");
        Geheim(new(gefragt, wer, Trick.FalschesErzaehlen, plan?.Nr ?? 0, Tag, false, .5, "", Array.Empty<int>(), Array.Empty<int>()));
        return new(true, falsch);
    }

    /// <summary>
    /// Auch die anderen fragen sich, was sie vorhaben (P240): Will ein Bekannter denselben Berg, fragt er den Leiter, der Rivale zuerst. Der antwortet nach denselben Regeln wie überall, ehrlich, ausweichend oder mit einem falschen Ziel.
    /// </summary>
    private void FragenSichGegenseitig(Fahrt f)
    {
        int l = f.Leiter; if (K.Bestand.Alter(l) < 18 || K.Zeit.IstHausberg(l, f.Ziel) || _kennt.Finde(l) is not { } b) return; int fragt = 0; bool rivale = false;
        foreach (var k in b.Leute)
        {
            int w = k.Wer; if (rivale && w >= fragt || f.Leute.Contains(w) || !Lebt(w) || IstSpieler(w) || Liiert(w, l) || !WillEs(w, f.Ziel) || _kenntPlan.Any(x => x.Wer == w && x.Wessen == l && x.Ziel == f.Ziel)) continue;
            bool r = IstRivale(w, l); if (fragt == 0 || r && !rivale || r == rivale && w < fragt) (fragt, rivale) = (w, r);
        }
        if (fragt != 0) FragtNachPlan(fragt, l, f);
    }

    /// <summary>Wer selbst dort war oder erfährt, wohin der andere wirklich gefahren ist, merkt die Lüge.</summary>
    private void FalschesFaelltAuf(Fahrt f)
    {
        foreach (var g in _geheim.Where(g => g.Was == Trick.FalschesErzaehlen && (g.Ziel.Length > 0 && g.Ziel == f.Ziel && f.Leute.Contains(g.Opfer) || g.Fahrt == f.Nr && g.Fahrt != 0)).ToArray()) FliegtAuf(g);
    }

    // ---- Der Spieler wird gefragt (P240) ------------------------------------------------------------------------------------------------------------------------------------

    /// <summary>Ein Bekannter hat dort etwas vor, und der Spieler weiß etwas darüber. ANNAHME: Höchstens einmal im Monat, sonst nervt es.</summary>
    private void FragtDenSpieler(int wer, string ziel)
    {
        if (!K.SpielerLebt || IstSpieler(wer) || Tag < _fragtWieder || K.Bestand.Alter(K.Spieler) < 18 || !Kennt(wer, K.Spieler) || Liiert(wer, K.Spieler) || K.Regeln.Berge.Finde(ziel) is not { } b) return;
        if (!K.Ruhm.ChronikVon(K.Spieler).Any(e => e.Ziel == ziel) && !K.Fern.Routen(ziel).Any(r => !r.Bekannt && Kenntnis(K.Spieler, ziel, r) is >= 0 and <= 2)) return;
        _fragtWieder = Tag + 30; WeissPlan(K.Spieler, wer, ziel);
        bool luegt = WuerdeWegen(K.Spieler, Trick.FalschesErzaehlen, wer, ziel, WillEs(K.Spieler, ziel));
        Fragt("fragt_nach_berg", TextRef.Von("karriere_beziehungen.frage_nach_berg", ("wer", Name(wer)), ("ziel", b.Name)), new[] { TextRef.Von("karriere_beziehungen.antwort_erzaehlt_alles"), TextRef.Von("karriere_beziehungen.antwort_nur_gefahren"), TextRef.Von("karriere_beziehungen.antwort_erzaehlt_nichts"), TextRef.Von("karriere_beziehungen.antwort_schwerer_als_wahr", Nie(Trick.FalschesErzaehlen, wer, ziel)), TextRef.Von("karriere_beziehungen.antwort_leichter_als_wahr", Nie(Trick.FalschesErzaehlen, wer, ziel)), TextRef.Von("karriere_beziehungen.antwort_nur_im_tausch", ("wer", Name(wer))) },
            luegt ? 3 : Sympathie(K.Spieler, wer) >= D.Berg.Grundwert ? 0 : 1, 2, K.Heute.AddDays(14), wer, 0, ziel, Anhaltegrund.Einladung);
    }
    private void ErzaehltDenBerg(int wer, string ziel, int wahl)
    {
        if (!Lebt(wer)) return;
        if (wahl == 5 && !Tauscht(wer, ziel)) return;
        if (wahl is 0 or 5) { var (v, s, _) = D.Berg.Werte(Folgeart.Geredet); Wirkt(wer, K.Spieler, v, s); Pruefe(wer, K.Spieler); return; }
        // Vor den Gefahren warnen ist weniger als alles sagen, aber mehr als gar nichts
        if (wahl == 1) { Wirkt(wer, K.Spieler, D.Berg.Werte(Folgeart.Geredet).Vertrauen, 0); return; }
        if (wahl < 3) return;
        GegenDieArt(Trick.FalschesErzaehlen, wer, ziel); Geheim(new(K.Spieler, wer, Trick.FalschesErzaehlen, 0, Tag, false, wahl == 4 ? 1 : .5, ziel, Array.Empty<int>(), Array.Empty<int>()));      // zu leicht dargestellt ist gefährlich, zu schwer nur ärgerlich
    }

    /// <summary>Er erzählt nur, wenn er dafür etwas über ein eigenes Ziel erfährt (P238). Hat der andere nichts zu bieten, wird nichts daraus.</summary>
    private bool Tauscht(int wer, string nicht)
    {
        int ich = K.Spieler;
        foreach (string z in K.Planung.Ziele(ich).Select(x => x.Berg).Prepend(K.Planung.Lebenstraum(ich)?.Berg ?? "").Where(b => b.Length > 0 && b != nicht).Distinct())
            if (K.Fern.Routen(z).FirstOrDefault(r => Kenntnis(ich, z, r) is not 0 && Kenntnis(wer, z, r) is >= 0 and <= 2) is { } r) { FragtNachBerg(ich, wer, z, r.Id, true); return true; }
        Schreibe(wer, TextRef.Von("karriere_beziehungen.tausch_nichts", ("wer", Name(wer)))); return false;
    }

    /// <summary>Jemand, der dasselbe will, fragt, was er vorhat. Geht nur, solange die Genehmigung nicht erteilt ist, denn die ist öffentlich.</summary>
    private void WasHastDuVor(Fahrt f)
    {
        if (Tag < _fragtWieder || K.Bestand.Alter(K.Spieler) < 18 || K.Expeditionen.Genehmigung(f.Ziel, f.Abreise, f.Leute.Count).Stand == Genehmigungsstand.Noetig && K.Expeditionen.DarfLos(f.Nr)) return;
        int wer = Bekannte(K.Spieler).Where(w => !f.Leute.Contains(w) && !Liiert(w, K.Spieler) && WillEs(w, f.Ziel)).OrderByDescending(w => IstRivale(w, K.Spieler)).ThenBy(w => w).FirstOrDefault();
        if (wer == 0) return;
        _fragtWieder = Tag + 30;
        Fragt("was_vor", TextRef.Von("karriere_beziehungen.frage_was_vor", ("wer", Name(wer))), new[] { TextRef.Von("karriere_beziehungen.antwort_sagt_plan"), TextRef.Von("karriere_beziehungen.antwort_weicht_aus"), TextRef.Von("karriere_beziehungen.antwort_nennt_anderes", Nie(Trick.FalschesErzaehlen, wer, f.Ziel)) }, WuerdeWegen(K.Spieler, Trick.PlanVerheimlichen, wer, f.Ziel) ? 1 : 0, 1, Frist(f.Abreise, 14), wer, f.Nr, f.Ziel, Anhaltegrund.Einladung);
    }

    /// <summary>Nach einer Tour, auf der etwas passiert ist, erzählt jeder seine Fassung. Nur beschuldigen kann man, wer dabei war.</summary>
    private void Bericht(Fahrt f)
    {
        if (LawineErzaehlen(f)) return; var andere = f.Leute.Where(w => !IstSpieler(w)).ToArray(); if (andere.Length == 0 || !K.SpielerLebt) return;
        bool tot = andere.Any(w => !Lebt(w)), verletzt = f.Leute.Any(w => Lebt(w) && K.Leute.KrankBis(w) is { } b && b.DayNumber - Tag > 28); int streit = andere.Where(Lebt).Where(w => Kennt(w, K.Spieler) && Sympathie(w, K.Spieler) < 40).OrderBy(w => Sympathie(w, K.Spieler)).FirstOrDefault();
        int wen = streit != 0 ? streit : andere.Where(Lebt).OrderBy(w => Sympathie(K.Spieler, w)).ThenBy(w => w).FirstOrDefault();
        if (!tot && !verletzt && streit == 0 || wen == 0) return;
        Fragt("bericht", TextRef.Von("karriere_beziehungen.frage_bericht", ("ziel", K.Regeln.Berge[f.Ziel].Name)), new[] { TextRef.Von("karriere_beziehungen.antwort_wie_es_war"), TextRef.Von("karriere_beziehungen.antwort_laesst_weg"), TextRef.Von("karriere_beziehungen.antwort_gibt_schuld", ("wer", Name(wen)), Nie(Trick.OpferBeschuldigen, wen, f.Ziel)) }.Concat(tot ? new[] { TextRef.Von("karriere_beziehungen.antwort_wirft_vor", ("wer", Name(wen))) } : Array.Empty<TextRef>()).ToArray(), 0, 1, K.Heute.AddDays(14), wen, f.Nr, "", Anhaltegrund.Einladung);
    }

    // ---- Dem Opfer die Schuld geben (P239) -------------------------------------------------------------------------------------------------------------------------------------------

    /// <summary>Nach einem Unglück gibt mancher dem Opfer die Schuld. Glauben tut es, wer ihm mehr vertraut als dem anderen (P130).</summary>
    private void Beschuldige(int taeter, int opfer, int fahrt, IReadOnlyList<int>? dabei = null, bool alleWissen = false)
    {
        if (!Lebt(taeter) || K.Bestand.Finde(opfer) is null || taeter == opfer) return;
        dabei ??= K.Fahrten.Finde(fahrt)?.Leute ?? Array.Empty<int>();
        if (IstSpieler(taeter)) GegenDieArt(Trick.OpferBeschuldigen, opfer, K.Fahrten.Finde(fahrt)?.Ziel ?? "");
        var (v, s, _) = D.Berg.Werte(Folgeart.EgoistischGehandelt); var glaubt = new List<int>();
        foreach (int x in Bekannte(taeter))
        {
            if (x == opfer || dabei.Contains(x) || !Kennt(x, opfer) || Vertrauen(x, taeter) < D.Berg.UnschuldigAb || Vertrauen(x, taeter) <= Vertrauen(x, opfer)) continue;
            Wirkt(x, opfer, v * D.Berg.GehoertMal, s * D.Berg.GehoertMal); glaubt.Add(x);
        }
        if (Lebt(opfer)) { Wirkt(opfer, taeter, v, s); if (IstSpieler(opfer)) { string ort = K.Fahrten.Finde(fahrt)?.Ziel ?? ""; FrageMit("schuld", TextRef.Von("karriere_beziehungen.frage_schuld", ("wer", Name(taeter)), ("ziel", ort.Length > 0 ? K.Regeln.Berge[ort].Name : ""), ("glauben", glaubt.Count)), new[] { "widerspricht", "schweigt", "macht_oeffentlich" }, "widerspricht", "schweigt", 14, taeter, fahrt); } }
        RufVon(opfer).Egoistisch.Add(Tag);
        // Wer dabei war, erkennt es, so gut wie er Gefahren einschätzt (P130)
        var weiss = dabei.Where(w => w != taeter && w != opfer && Lebt(w) && (alleWissen || Wuerfel.Random() < Erkennt(w))).ToArray();
        MerkeTrick(taeter, opfer, Trick.OpferBeschuldigen, weiss, fahrt, glaubt.ToArray(), false);
    }
    /// <summary>Mit Risikoeinschätzung 3 die Hälfte der Fälle, mit 5 zwei Drittel, mit 8 fast neun Zehntel und ab 10 immer. Es ist dieselbe Tabelle wie beim Erkennen von Gefahren.</summary>
    private double Erkennt(int wer) => D.Erkennt(Wer(wer)[Faehigkeit.Risiko]);

    /// <summary>Die anderen haben dieselben Lagen: Ging etwas schief und will einer den Berg unbedingt, schiebt er es vielleicht auf den, mit dem er sich gestritten hat.</summary>
    private void NachTourTricks(Fahrt f, int[] da)
    {
        if (da.Length < 2 || !f.Leute.Any(w => !Lebt(w)) && !_folgen.Any(x => x.Fahrt == f.Nr && x.S <= D.Entschuldigung.Streit)) return;
        bool tot = f.Leute.Any(w => !Lebt(w));
        foreach (int w in da)
        {
            if (IstSpieler(w)) continue;
            int gegen = _folgen.Where(x => x.Fahrt == f.Nr && x.Zu == w && x.S <= D.Entschuldigung.Streit).OrderBy(x => x.S).Select(x => x.Wer).FirstOrDefault(); if (gegen == 0) continue;
            if (WuerdeWegen(w, Trick.OpferBeschuldigen, gegen, f.Ziel, WillEs(gegen, f.Ziel))) Beschuldige(w, gegen, f.Nr, f.Leute);
            // ANNAHME: Den falschen Vorwurf machen Streitlustige. Ihm ist die Nacht oben egal, er sieht nur die Flaschen
            else if (tot && (Wesen(w) & Entscheiden.Wesen.Streitlustig) != 0) WirftUeberlebenVor(w, gegen, f.Nr);
        }
    }

    /// <summary>Er hält einem Überlebenden vor, dass er Flaschen, Essen oder ein fremdes Zelt benutzt hat. Das ist nie ein Vorwurf (P239): Alle, die ihn kennen, denken danach schlechter über den, der ihn macht, als hätte er egoistisch gehandelt.</summary>
    private void WirftUeberlebenVor(int wer, int wem, int fahrt)
    {
        if (!Lebt(wer) || !Lebt(wem)) return; var (v, s, _) = D.Berg.Werte(Folgeart.EgoistischGehandelt); foreach (int x in Bekannte(wer)) if (Lebt(x)) Wirkt(x, wer, v, s); if (!Kennt(wem, wer)) Wirkt(wem, wer, v, s);
        var r = RufVon(wer); r.Egoistisch.Add(Tag); Vergesse(r); var werte = new (string, object)[] { ("wer", Name(wer)), ("wem", Name(wem)), ("ziel", K.Fahrten.Finde(fahrt) is { } f ? K.Regeln.Berge[f.Ziel].Name : "") };
        if (IstSpieler(wer)) Schreibe(wem, TextRef.Von("karriere_beziehungen.vorwurf_von_dir", werte)); else if (IstSpieler(wem)) Schreibe(wer, TextRef.Von("karriere_beziehungen.vorwurf_an_dich", werte));
    }

    public bool RedetSofort(int wer) => Lebt(wer) && (Zuege(wer) & D.Auspacken.Sofort) != 0;
    public void VerraetPlan(int wer, int wessen, string ziel) => WeissPlan(wer, wessen, ziel);
    public void BrichtAbsprache(int wer, int gegen, int fahrtNr, double mal = 1)
    {
        if (!Lebt(wer) || !Lebt(gegen) || wer == gegen) return; var g = new Geheimnis(wer, gegen, Trick.GegenDieAbsprache, fahrtNr, Tag, false, mal, "", K.Fahrten.Finde(fahrtNr)?.Leute.Where(x => x != wer && x != gegen && Lebt(x)).Order().ToArray() ?? Keine, Keine); Geheim(g); FliegtAuf(g);
    }

    // ---- Wie es herauskommt (P239) ---------------------------------------------------------------------------------------------------------------------------------------------------

    private void Geheim(Geheimnis g) { if (_geheim.Count >= 500) _geheim.RemoveAt(0); _geheim.Add(g); }

    public void MerkeTrick(int wer, int gegen, Trick was, IReadOnlyList<int> mitwisser, int fahrtNr = 0, bool fastGestorben = false) => MerkeTrick(wer, gegen, was, mitwisser, fahrtNr, Array.Empty<int>(), fastGestorben);
    private void MerkeTrick(int wer, int gegen, Trick was, IReadOnlyList<int> mitwisser, int fahrtNr, int[] glaeubige, bool fastTot)
    {
        var g = new Geheimnis(wer, gegen, was, fahrtNr, Tag, fastTot, 1, "", mitwisser.Where(x => x != wer && x != gegen).Order().ToArray(), glaeubige);
        Geheim(g);
        // Treue, Verantwortungsbewusste und Mitfühlende sagen es gleich nach der Rückkehr
        // Auf einer Tour ohne Genehmigung sagen es nur die gleich, die nicht dabei waren. Wer mit oben war, müsste die Tour verraten (P283)
        var dabei = fahrtNr != 0 ? K.Expeditionen.WarHeimlichDabei(fahrtNr) : null;
        foreach (int m in g.Mitwisser) if (!IstSpieler(m) && RedetSofort(m) && dabei?.Contains(m) != true) { FliegtAuf(g); return; }
        if (g.Mitwisser.Contains(K.Spieler) && K.SpielerLebt) FragtMitwisser(g);
    }

    /// <summary>Alle anderen schweigen, bis sie den Täter nicht mehr leiden können oder sechzig werden. Geprüft jedes Jahr am 1. Januar.</summary>
    private void MitwisserReden()
    {
        foreach (var g in _geheim.ToArray())
        {
            if (!Lebt(g.Taeter)) { _geheim.Remove(g); continue; }
            var still = g.Fahrt != 0 ? K.Expeditionen.WarHeimlichDabei(g.Fahrt) : null;      // wer mit oben war, schweigt, solange die Tour geheim ist (P283)
            foreach (int m in g.Mitwisser) if (Lebt(m) && !IstSpieler(m) && still?.Contains(m) != true && Redet(m, g.Taeter)) { FliegtAuf(g); break; }
        }
    }

    private bool Redet(int m, int taeter) => (Zuege(m) & D.Auspacken.Sofort) != 0 || Sympathie(m, taeter) < D.Auspacken.Sympathie || K.Bestand.Alter(m) >= D.Auspacken.Alter;

    private static readonly int[] Keine = Array.Empty<int>();
    private void FliegtAuf(Geheimnis g)
    {
        if (!_geheim.Remove(g) || !Lebt(g.Taeter)) return;
        Melde(new TrickAufgeflogen(g.Taeter, g.Opfer, g.Was, g.Fahrt));
        if (IstSpieler(g.Taeter) && Lebt(g.Opfer))
        {
            Fragt("zur_rede", TextRef.Von("karriere_beziehungen.frage_zur_rede_" + g.Was.ToString().ToLowerInvariant(), ("wer", Name(g.Opfer))), new[] { "karriere_beziehungen.antwort_gibt_zu", "karriere_beziehungen.antwort_streitet_ab", "karriere_beziehungen.antwort_schiebt_weiter" }.Take(g.Mitwisser.Any(Lebt) ? 3 : 2).Select(a => TextRef.Von(a)).ToArray(), 0, 1, K.Heute.AddDays(14), g.Opfer, 0, g.Opfer + "|" + (int)g.Was + "|" + (g.FastTot ? 1 : 0) + "|" + g.Mal.ToString(System.Globalization.CultureInfo.InvariantCulture) + "|" + g.Fahrt + "|" + string.Join(",", g.Glaeubige) + "|" + string.Join(",", g.Mitwisser) + "|" + g.Seit);
            return;
        }
        Folge(g, 1); LawineKommtHeraus(g);
        if (!IstSpieler(g.Opfer)) return;
        Fragt("opfer", TextRef.Von(g.Was == Trick.OpferBeschuldigen ? "karriere_beziehungen.frage_opfer_beschuldigt" : g.Was == Trick.FalschesErzaehlen ? "karriere_beziehungen.frage_opfer_belogen" : "karriere_beziehungen.frage_opfer_absprache", ("wer", Name(g.Taeter))), new[] { TextRef.Von("karriere_beziehungen.antwort_schweigt"), TextRef.Von("karriere_beziehungen.antwort_stellt_zur_rede"), TextRef.Von("karriere_beziehungen.antwort_macht_oeffentlich") }, 1, 0, K.Heute.AddDays(14), g.Taeter);
    }

    /// <summary>Falsches erzählt zählt wie egoistisch gehandelt, eine gebrochene Absprache wie ein gebrochenes Wort, und wäre dabei jemand fast gestorben, noch viel mehr.</summary>
    private void Folge(Geheimnis g, double mal)
    {
        if (Lebt(g.Opfer))
        {
            if (g.Was == Trick.GegenDieAbsprache && !g.FastTot) HaeltWort(g.Taeter, g.Opfer, false, g.Fahrt, mal * g.Mal);
            else { var (v, s, _) = D.Berg.Werte(g.FastTot ? Folgeart.SchlechtGefuehrtFastTot : Folgeart.EgoistischGehandelt); Aendere(g.Opfer, g.Taeter, v * mal * g.Mal, s * mal * g.Mal); }
        }
        if (g.Mal >= 1) { var r = RufVon(g.Taeter); if (g.Was != Trick.GegenDieAbsprache || g.FastTot) r.Egoistisch.Add(Tag); Vergesse(r); }
        if (g.Was != Trick.OpferBeschuldigen) return;
        // Das Opfer verliert den schlechten Ruf, und wer es geglaubt hat, ändert seine Meinung
        if (_ruf.Finde(g.Opfer) is { } o) o.Egoistisch.Remove(g.Seit);
        var (v2, s2, _) = D.Berg.Werte(Folgeart.EgoistischGehandelt);
        foreach (int x in g.Glaeubige) if (Lebt(x)) { if (Lebt(g.Opfer)) Wirkt(x, g.Opfer, -v2 * D.Berg.GehoertMal, -s2 * D.Berg.GehoertMal); Wirkt(x, g.Taeter, v2 * D.Berg.GehoertMal, s2 * D.Berg.GehoertMal); }
    }

    /// <summary>Jemand stellt den Spieler zur Rede: zugeben und entschuldigen, abstreiten oder die Schuld weitergeben.</summary>
    private void StehtRede(string angabe, int wahl)
    {
        var t = angabe.Split('|'); int[] L(string x) => x.Length == 0 ? Keine : x.Split(',').Select(y => int.Parse(y, System.Globalization.CultureInfo.InvariantCulture)).ToArray(); int Zahl(int i) => int.Parse(t[i], System.Globalization.CultureInfo.InvariantCulture);
        int ich = K.Spieler; var g = new Geheimnis(ich, Zahl(0), (Trick)Zahl(1), Zahl(4), t.Length > 7 ? Zahl(7) : Tag, Zahl(2) != 0, double.Parse(t[3], System.Globalization.CultureInfo.InvariantCulture), "", L(t[6]), L(t[5]));
        if (!Lebt(g.Opfer)) { Folge(g, 1); LawineKommtHeraus(g); return; }
        if (wahl == 0) { Folge(g, 1); LawineKommtHeraus(g); Entschuldige(ich, g.Opfer); return; }
        // Ab Vertrauen 50 hält er ihn für unschuldig (P130). Glaubt er es nicht, kommt das Leugnen noch dazu
        if (Vertrauen(g.Opfer, ich) >= D.Berg.UnschuldigAb) { if (wahl == 2 && g.Mitwisser.FirstOrDefault(Lebt) is var m and > 0) { var (v, s, _) = D.Berg.Werte(Folgeart.EgoistischGehandelt); Wirkt(g.Opfer, m, v, s); }
            // Wem man nicht glaubt, der sagt es kein zweites Mal. Nur wer noch schweigt, kann es später noch verraten
            var still = g.Mitwisser.Where(x => !Redet(x, ich)).ToArray(); if (still.Length > 0) Geheim(g with { Mitwisser = still }); Schreibe(g.Opfer, TextRef.Von("karriere_beziehungen.glaubt_dir", ("wer", Name(g.Opfer)))); return; }
        Folge(g, 1); LawineKommtHeraus(g); var (v3, s3, _) = D.Berg.Werte(Folgeart.EgoistischGehandelt); Wirkt(g.Opfer, ich, v3, s3); if (wahl == 2 && g.Mitwisser.FirstOrDefault(Lebt) is var bock and > 0) Wirkt(bock, ich, v3, s3); Schreibe(g.Opfer, TextRef.Von("karriere_beziehungen.glaubt_dir_nicht", ("wer", Name(g.Opfer))));
    }

    private void Wehrt(int taeter, int wahl)
    {
        if (!Lebt(taeter) || wahl == 0) return; int ich = K.Spieler;
        if (wahl == 1) { if (Beziehungsregeln.EntschuldigtSich(Wesen(taeter), Sympathie(taeter, ich)) && Vertrauen(ich, taeter) >= D.Entschuldigung.Ab) Versoehnen(taeter, ich); else Schreibe(taeter, TextRef.Von("karriere_beziehungen.streitet_ab", ("wer", Name(taeter)))); return; }
        // Öffentlich: Wer dem Spieler mehr glaubt, denkt danach schlechter über ihn, und der Täter ist sauer
        var (v, s, _) = D.Berg.Werte(Folgeart.EgoistischGehandelt); foreach (int x in Bekannte(ich)) if (x != taeter && Kennt(x, taeter) && Vertrauen(x, ich) > Vertrauen(x, taeter)) Wirkt(x, taeter, v * D.Berg.GehoertMal, s * D.Berg.GehoertMal);
        RufVon(taeter).Egoistisch.Add(Tag); Wirkt(taeter, ich, 0, s);
    }
    /// <summary>Weiß der Spieler etwas über einen anderen, entscheidet er selbst, ob er schweigt.</summary>
    private void FragtMitwisser(Geheimnis g) => Schreibe(g.Taeter, TextRef.Von("karriere_beziehungen.du_weisst_es", ("wer", Name(g.Taeter)), ("opfer", Name(g.Opfer))));

    public void ErzaehltUeber(int wer, int an, int ueber, bool wahr)
    {
        if (!Lebt(wer) || !Lebt(an) || !Kennt(an, ueber) || an == ueber || Liiert(wer, an) && !wahr) return;
        var g = _geheim.Find(x => x.Taeter == ueber && x.Mitwisser.Contains(wer)); if (wahr && g is not null) { FliegtAuf(g); return; }
        if (!wahr && IstSpieler(wer)) GegenDieArt(Trick.OpferBeschuldigen, ueber, "");
        if (Vertrauen(an, wer) <= Vertrauen(an, ueber)) { if (!wahr) Wirkt(an, wer, D.Berg.Werte(Folgeart.EgoistischGehandelt).Vertrauen, D.Berg.Werte(Folgeart.EgoistischGehandelt).Sympathie); return; }
        var (v, s, _) = D.Berg.Werte(Folgeart.EgoistischGehandelt); Wirkt(an, ueber, v * D.Berg.GehoertMal, s * D.Berg.GehoertMal);
        if (!wahr) Geheim(new(wer, ueber, Trick.OpferBeschuldigen, 0, Tag, false, 1, "", new[] { an }, new[] { an }));
    }

    /// <summary>Wer einem den Plan gezeigt bekam und dann selbst hinfuhr, hat unfair gewonnen (P51). Stritten zwei Teams dort, wer zuerst darf, ist es umstritten.</summary>
    private Verlorenart WieGewonnen(int verlierer, int sieger, string ziel) => _kenntPlan.Any(x => x.Wer == sieger && x.Wessen == verlierer && x.Ziel == ziel) ? Verlorenart.Unfair : _streitAm.Contains(ziel) ? Verlorenart.Umstritten : Verlorenart.Fair;
    private readonly SortedSet<string> _streitAm = new(StringComparer.Ordinal);

    private void SchreibeTricks(JsonObject teil)
    {
        static JsonArray Liste(int[] l) => new(l.Select(x => (JsonNode?)x).ToArray());
        if (_geheim.Count > 0) teil["geheim"] = new JsonArray(_geheim.Select(g => (JsonNode?)new JsonArray(g.Taeter, g.Opfer, (int)g.Was, g.Fahrt, g.Seit, g.FastTot ? 1 : 0, g.Mal, g.Ziel, Liste(g.Mitwisser), Liste(g.Glaeubige))).ToArray());
        if (_kenntPlan.Count > 0) teil["plaene"] = new JsonArray(_kenntPlan.SelectMany(x => new JsonNode?[] { x.Wer, x.Wessen, x.Ziel, x.Am }).ToArray());
        if (_streitAm.Count > 0) teil["streit_am"] = new JsonArray(_streitAm.Select(x => (JsonNode?)x).ToArray());
        if (_fragtWieder > 0) teil["fragt_wieder"] = _fragtWieder;
    }
    private void LiesTricks(JsonObject teil)
    {
        static int[] L(JsonNode n) => n.AsArray().Select(x => x!.GetValue<int>()).ToArray();
        foreach (var n in teil["geheim"]?.AsArray() ?? new JsonArray()) { int I(int i) => n![i]!.GetValue<int>(); _geheim.Add(new(I(0), I(1), (Trick)I(2), I(3), I(4), I(5) != 0, n![6]!.GetValue<double>(), n[7]!.GetValue<string>(), L(n[8]!), L(n[9]!))); }
        foreach (var x in (teil["plaene"]?.AsArray() ?? new JsonArray()).Chunk(4)) _kenntPlan.Add((x[0]!.GetValue<int>(), x[1]!.GetValue<int>(), x[2]!.GetValue<string>(), x[3]!.GetValue<int>()));
        foreach (var x in teil["streit_am"]?.AsArray() ?? new JsonArray()) _streitAm.Add(x!.GetValue<string>());
        _fragtWieder = teil["fragt_wieder"]?.GetValue<int>() ?? 0;
    }
}
