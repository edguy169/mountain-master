using System.Text.Json.Nodes;

namespace MountainMaster.Kern.Karriere.Beziehungen;

/// <summary>Mit wem jemand lebt, und was noch kommt. Alle Tage als Nummer, 0 heißt nie.</summary>
internal sealed class Leben
{
    public Familienstand Stand;
    /// <summary>Nummer des Partners, 0 wenn er nur ein Name ist oder es keinen gibt.</summary>
    public int Partner;
    public bool PartnerFrau, WohntMit, ArbeitetWieder;
    /// <summary>Geburtstage der Kinder, die nach einer Trennung nicht bei ihm leben. Kinder aus einer neuen Partnerschaft zählen davon unberührt.</summary>
    public readonly HashSet<int> Fort = new();
    /// <summary>Ein Kind ist unterwegs, aber nicht vom jetzigen Partner: Nummer des Vaters, -1 wenn er nur ein Name ist oder nicht mehr lebt, 0 sonst.</summary>
    public int KindVon;
    public string Beruf = "";
    public int Seit, Heirat;
    public readonly List<int> Kinder = new();
    // Was der Lebenslauf noch vorhat
    public int WirdZusammen, WirdHeiraten, WirdGetrennt, WirdNeu;
    public readonly List<int> WirdKind = new();
    public long Vormerkung;
    /// <summary>Erst ab diesem Tag klettert sie nach einem Kind wieder.</summary>
    public int Pause;

    /// <summary>Wie lange er in den letzten zwölf Monaten ohne den Partner weg war: Tag der Heimkehr und Tage.</summary>
    public readonly List<int> Weg = new();
    public bool Allein => Stand is Familienstand.Allein or Familienstand.Getrennt;
    public bool HatPartner => Stand == Familienstand.Verheiratet || Stand == Familienstand.Zusammen && WohntMit;

    public JsonNode Schreibe()
    {
        var a = new JsonArray((int)Stand + (PartnerFrau ? 8 : 0) + (WohntMit ? 16 : 0) + (ArbeitetWieder ? 32 : 0), Partner, Beruf, Seit, Heirat, Liste(Kinder), WirdZusammen, WirdHeiraten, WirdGetrennt, WirdNeu, Liste(WirdKind), Vormerkung, Pause, Liste(Weg), Liste(Fort.Order().ToList()), KindVon);
        while (a.Count > 1 && (a[^1] is JsonArray { Count: 0 } || a[^1] is JsonValue v && (v.TryGetValue(out string? s) ? s.Length == 0 : v.ToJsonString() == "0"))) a.RemoveAt(a.Count - 1);
        return a;
    }
    private static JsonArray Liste(List<int> l) => new(l.Select(x => (JsonNode?)x).ToArray());
    public static Leben Lies(JsonNode n)
    {
        var a = n.AsArray(); int Z(int i) => i < a.Count ? a[i]!.GetValue<int>() : 0; int f = Z(0);
        var l = new Leben { Stand = (Familienstand)(f & 7), PartnerFrau = (f & 8) != 0, WohntMit = (f & 16) != 0, ArbeitetWieder = (f & 32) != 0, Partner = Z(1), Beruf = a.Count > 2 ? a[2]!.GetValue<string>() : "", Seit = Z(3), Heirat = Z(4),
            WirdZusammen = Z(6), WirdHeiraten = Z(7), WirdGetrennt = Z(8), WirdNeu = Z(9), Vormerkung = a.Count > 11 ? a[11]!.GetValue<long>() : 0, Pause = Z(12) };
        if (a.Count > 5) l.Kinder.AddRange(a[5]!.AsArray().Select(x => x!.GetValue<int>())); if (a.Count > 10) l.WirdKind.AddRange(a[10]!.AsArray().Select(x => x!.GetValue<int>()));
        if (a.Count > 13) l.Weg.AddRange(a[13]!.AsArray().Select(x => x!.GetValue<int>()));
        if (a.Count > 14) l.Fort.UnionWith(a[14]!.AsArray().Select(x => x!.GetValue<int>())); else if ((f & 64) != 0) l.Fort.UnionWith(l.Kinder);       // ältere Stände kannten nur alle oder keins
        l.KindVon = Z(15); return l;
    }
}

// Das Privatleben der anderen (P196, P272): einmal ausgewürfelt, danach läuft es mit dem Alter ab. Kletterpaare gelten nach denselben Regeln wie der Partner des Spielers
public sealed partial class Beziehungsthema
{
    private Angaben<Leben> _leben = null!;
    private const double Jahr = 365.25;

    private void VerbindeFamilie()
    {
        _leben = NeueAngaben("leben", (Leben l) => l.Schreibe(), Leben.Lies);
        Faellig("beziehungen/leben", v => { if (_leben.Finde(v.Wer) is { } l && l.Vormerkung == v.Nr) { l.Vormerkung = 0; Weiter(v.Wer, l); } });
        Faellig("beziehungen/unterhalt", v => { if (_leben.Finde(v.Wer) is { Fort.Count: > 0 } l) Unterhalt(v.Wer, l); });
        Auf<WeltSteht>(_ => { foreach (var (a, b) in _ehepaare) Verheiratet1963(a, b); _ehepaare.Clear(); foreach (var p in K.Bestand.Lebende) MeldeKinder(p.Nummer); });
        Auf<PersonDazu>(m => MeldeKinder(m.Wer));
        Auf<Gestorben>(m => PartnerGestorben(m.Wer));
        Auf<FahrtBeginnt>(m => { if (m.Fahrt.Art == Fahrtart.Expedition) BringtPartnerMit(m.Fahrt); });
    }

    // ---- Einmal würfeln -----------------------------------------------------------------------------------------------------------------------------------

    private readonly List<(int A, int B)> _ehepaare = new();

    private void KommtFamilie(Mensch p)
    {
        var k = p.Kletterer; var l = new Leben(); _leben[p.Nummer] = l;
        if (IstSpieler(p.Nummer)) return;       // beim Spieler steht nichts fest (P198)
        int geboren = k.Geburtstag.DayNumber; int AmTag(double alter) => alter <= 0 ? 0 : geboren + (int)Math.Round(alter * Jahr);
        // Wer schon in jungen Jahren mit dem Leiter mitkam, bringt seinen Partner mit, das setzt der, der ihn erfindet
        var x = D.WuerfleLeben(Wuerfel, k.Geburtstag.Year, k.Frau, Beziehungsdaten.Zuege(k), k.Talent, p.Art == Personenart.Kletterer);
        (l.WirdZusammen, l.WirdHeiraten, l.WirdGetrennt) = (AmTag(x.Zusammen), AmTag(x.Heirat), AmTag(x.Getrennt));
        l.WirdKind.AddRange(x.Kinder.Select(AmTag));
        // Was schon vorbei ist, ist schon passiert, davon erfährt niemand mehr etwas
        if (l.WirdZusammen == 0 || l.WirdZusammen > Tag) { MerkeLeben(p.Nummer, l); return; }
        Partnername(p.Nummer, l, l.WirdZusammen); (l.Stand, l.Seit, l.WirdZusammen) = (Familienstand.Zusammen, l.WirdZusammen, 0);
        if (l.WirdHeiraten > 0 && l.WirdHeiraten <= Tag) (l.Stand, l.Heirat, l.WohntMit, l.WirdHeiraten) = (Familienstand.Verheiratet, l.WirdHeiraten, true, 0);
        foreach (int t in l.WirdKind.Where(t => t <= Tag).ToArray()) { l.Kinder.Add(t); l.WirdKind.Remove(t); }
        if (l.WirdGetrennt > 0 && l.WirdGetrennt <= Tag) { int am = l.WirdGetrennt; TrenneName(p.Nummer, l, am); }
        MerkeLeben(p.Nummer, l);
    }

    /// <summary>Der Partner von außerhalb ist nur ein Name, aber er hat einen Beruf (P272) und wohnt vielleicht schon ohne Trauschein mit ihm (P260).</summary>
    private void Partnername(int wer, Leben l, int seit)
    {
        int jahr = DateOnly.FromDayNumber(seit).Year;
        l.Partner = 0; l.PartnerFrau = StehtAuf(wer, true) && (!StehtAuf(wer, false) || !Wer(wer).Frau);
        l.Beruf = D.Beruf(Wuerfel, l.PartnerFrau, jahr);
        l.ArbeitetWieder = Wuerfel.Random() < D.MutterArbeitetWieder(jahr);
        l.WohntMit = Wuerfel.Random() < D.WohntZusammen(jahr);
    }

    /// <summary>Steht er auf Frauen oder auf Männer? Fast immer ist es das andere Geschlecht, bei 4 % das eigene oder beide (P198). Es wird nirgends angezeigt.</summary>
    private bool StehtAuf(int wer, bool frauen)
    {
        bool frau = Wer(wer).Frau; double w = Fest("steht_auf", wer);
        return w >= D.Treffen.Eigene ? frau != frauen : w < D.Treffen.Eigene / 2 || frau == frauen;
    }

    private void MerkeLeben(int wer, Leben l)
    {
        if (l.Vormerkung != 0) { K.Vormerkliste.Streiche(l.Vormerkung); l.Vormerkung = 0; }
        int t = 0; void Nimm(int x) { if (x > 0 && (t == 0 || x < t)) t = x; }
        Nimm(l.WirdZusammen); Nimm(l.WirdHeiraten); Nimm(l.WirdGetrennt); Nimm(l.WirdNeu); foreach (int x in l.WirdKind) Nimm(x);
        if (t > 0) l.Vormerkung = Merke(DateOnly.FromDayNumber(Math.Max(Tag + 1, t)), "beziehungen/leben", wer);
    }

    // ---- Es ist so weit ---------------------------------------------------------------------------------------------------------------------------------------

    private void Weiter(int wer, Leben l)
    {
        if (l.WirdZusammen > 0 && l.WirdZusammen <= Tag) { l.WirdZusammen = 0; FindetJemanden(wer, l, true); }
        if (l.WirdNeu > 0 && l.WirdNeu <= Tag) { l.WirdNeu = 0; FindetJemanden(wer, l, false); }
        if (l.WirdHeiraten > 0 && l.WirdHeiraten <= Tag) { l.WirdHeiraten = 0; Heirate(wer, l); }
        foreach (int t in l.WirdKind.Where(t => t <= Tag).ToArray()) { l.WirdKind.Remove(t); BekommtKind(wer, l); }
        if (l.WirdGetrennt > 0 && l.WirdGetrennt <= Tag) { l.WirdGetrennt = 0; if (!l.Allein) Trenne(wer, l); }
        MerkeLeben(wer, l);
    }

    /// <summary>Passt gerade ein enger Freund aus der Szene, wird es in einem von fünf Fällen der (P196), sonst jemand von außerhalb.</summary>
    private void FindetJemanden(int wer, Leben l, bool plan)
    {
        if (!l.Allein) return;
        int bester = 0; double viel = 0;
        foreach (int x in Freunde(wer, Freundschaft.EngerFreund))
            if (!IstSpieler(x) && Passt(wer, x) && Sympathie(wer, x) + Sympathie(x, wer) is var s && s > viel) (bester, viel) = (x, s);
        if (bester != 0 && Wuerfel.Random() < D.Kletterpaar.Chance) { WerdenPaar(wer, bester, plan); return; }
        Partnername(wer, l, Tag); (l.Stand, l.Seit) = (Familienstand.Zusammen, Tag);
        Melde(new Zusammengekommen(wer, 0));
    }

    /// <summary>Beide mögen sich sehr, sind allein, stehen aufeinander, sind nicht verwandt, ungefähr gleich alt und keine Gegensätze (P196).</summary>
    private bool Passt(int a, int b) =>
        _leben.Finde(b) is { Allein: true } && K.Bestand.Alter(b) >= 18 && Sympathie(a, b) >= D.Kletterpaar.Sympathie && Sympathie(b, a) >= D.Kletterpaar.Sympathie && FindePaar(a, b) is not { Familie: true } && Zueinander(a, b)
        && Math.Abs(Wer(a).Geburtstag.DayNumber - Wer(b).Geburtstag.DayNumber) <= D.Kletterpaar.Alter * Jahr && D.Gegensaetze(Zuege(a), Zuege(b)) == 0;
    private bool Zueinander(int a, int b) => StehtAuf(a, Wer(b).Frau) && StehtAuf(b, Wer(a).Frau);

    /// <summary>Ab jetzt haben beide denselben Lebenslauf: die Heirat von dem, bei dem es so weit war, die Kinder nach dem Plan der Frau. Die Trennung wird nicht gewürfelt, sie hängt an ihnen selbst (P265).</summary>
    private void WerdenPaar(int wer, int mit, bool plan)
    {
        var a = _leben[wer]; var b = _leben[mit]; int frau = Wer(wer).Frau ? wer : Wer(mit).Frau ? mit : 0;
        var kinder = frau != 0 && Wer(wer).Frau != Wer(mit).Frau && plan && _leben[frau].KindVon == 0 ? _leben[frau].WirdKind.Where(t => t > Tag + 270).ToArray() : Array.Empty<int>();
        int heirat = plan ? a.WirdHeiraten : 0; bool wohnt = Wuerfel.Random() < D.WohntZusammen(K.Heute.Year);
        foreach (var (l, andere) in new[] { (a, mit), (b, wer) })
        {
            (l.Stand, l.Partner, l.PartnerFrau, l.Seit, l.Beruf, l.WohntMit) = (Familienstand.Zusammen, andere, Wer(andere).Frau, Tag, "", wohnt);
            (l.WirdZusammen, l.WirdHeiraten, l.WirdGetrennt, l.WirdNeu) = (0, 0, 0, 0); if (l.KindVon == 0) l.WirdKind.Clear();
        }
        a.WirdHeiraten = heirat;
        _leben[frau != 0 ? frau : wer].WirdKind.AddRange(kinder);
        K.Kern.Seilpartner.BeginneFest(wer, mit);
        Melde(new Zusammengekommen(wer, mit)); Melde(new Zusammengekommen(mit, wer));
        SchreibePaar(wer, mit, "paar");
        MerkeLeben(mit, b); MerkeLeben(wer, a);
    }

    private void Verheiratet1963(int a, int b)
    {
        var (x, y) = (_leben[a], _leben[b]); var frau = Wer(a).Frau ? x : y; int heirat = x.Heirat > 0 ? x.Heirat : y.Heirat > 0 ? y.Heirat : Tag - 1000; var kinder = GemeinsamMoeglich(frau.Kinder, a, b); var kommt = frau.WirdKind.ToArray();
        foreach (var (l, andere) in new[] { (x, b), (y, a) })
        {
            (l.Stand, l.Partner, l.PartnerFrau, l.Seit, l.Heirat, l.WohntMit, l.Beruf) = (Familienstand.Verheiratet, andere, Wer(andere).Frau, heirat, heirat, true, "");
            (l.WirdZusammen, l.WirdHeiraten, l.WirdGetrennt, l.WirdNeu, l.KindVon) = (0, 0, 0, 0, 0); l.WirdKind.Clear(); l.Fort.Clear(); l.Kinder.Clear(); l.Kinder.AddRange(kinder);
        }
        frau.WirdKind.AddRange(kommt); MerkeLeben(a, x); MerkeLeben(b, y); NimmPaar(a, b).Familie = true;
    }

    /// <summary>Gemeinsame Kinder können nur die sein, bei deren Geburt beide schon erwachsen waren.</summary>
    private int[] GemeinsamMoeglich(IEnumerable<int> kinder, int a, int b) { int ab = Math.Max(Wer(a).Geburtstag.AddYears(18).DayNumber, Wer(b).Geburtstag.AddYears(18).DayNumber); return kinder.Where(t => t >= ab).ToArray(); }

    private void Heirate(int wer, Leben l)
    {
        if (l.Allein || l.Stand == Familienstand.Verheiratet) return;
        (l.Stand, l.Heirat, l.WohntMit) = (Familienstand.Verheiratet, Tag, true); if (l.Partner != 0) NimmPaar(wer, l.Partner).Familie = true;
        Melde(new Geheiratet(wer, l.Partner));
        SchreibePaar(wer, l.Partner, "hochzeit");
        if (l.Partner == 0 || _leben.Finde(l.Partner) is not { } p) return;
        (p.Stand, p.Heirat, p.WohntMit) = (Familienstand.Verheiratet, Tag, true);
        Melde(new Geheiratet(l.Partner, wer));
    }

    private void BekommtKind(int wer, Leben l)
    {
        l.Kinder.Add(Tag); int von = l.KindVon; l.KindVon = 0;
        if (Wer(wer).Frau) l.Pause = K.Heute.AddMonths(D.Geburt.PauseBis).DayNumber;
        int anderer = von > 0 && Lebt(von) ? von : von == 0 ? l.Partner : 0; Melde(new KindGeboren(wer, l.Kinder.Count, false, anderer));
        SchreibePaar(wer, von != 0 ? 0 : l.Partner, "kind");
        if (von != 0)
        {
            // Inzwischen sind sie getrennt oder der Vater ist tot. Das Kind bleibt bei der Mutter (P202)
            if (!Wer(wer).Frau) { l.Fort.Add(Tag); Unterhalt(wer, l); }
            if (von < 0 || _leben.Finde(von) is not { } v || !Lebt(von)) return;
            v.Kinder.Add(Tag); v.Fort.Add(Tag); Melde(new KindGeboren(von, v.Kinder.Count, true, wer)); Unterhalt(von, v); return;
        }
        if (l.Partner == 0 || _leben.Finde(l.Partner) is not { } p) return;
        p.Kinder.Add(Tag); if (Wer(l.Partner).Frau) p.Pause = K.Heute.AddMonths(D.Geburt.PauseBis).DayNumber;
        Melde(new KindGeboren(l.Partner, p.Kinder.Count, true, wer));
    }

    /// <summary>
    /// Sie trennen sich. Die Kinder bleiben bei der Mutter, der Vater zahlt (P202). Beim Spieler bleiben sie bei dem, der zuletzt mehr zuhause war. Die Hälfte findet später noch einmal jemanden.
    /// </summary>
    private void Trenne(int wer, Leben l, bool? kinderBeiIhm = null)
    {
        int partner = l.Partner; var p = partner != 0 ? _leben.Finde(partner) : null; bool haushalt = l.HatPartner;
        bool bleiben = kinderBeiIhm ?? (Wer(wer).Frau || p is null && !l.PartnerFrau);
        int[] gemeinsam = p is not null ? l.Kinder.Intersect(p.Kinder).ToArray() : l.Kinder.Where(t => t >= l.Seit).ToArray();      // Kinder aus einer früheren Partnerschaft bleiben, wo sie sind
        Ende(wer, l, bleiben ? Keins : gemeinsam, p is not null ? partner : -1); if (p is not null) Ende(partner, p, bleiben ? gemeinsam : Keins, wer);
        // Ein gemeinsames Konto gibt es nur, wenn sie zusammengewohnt haben
        if (haushalt || l.Kinder.Count > 0) { Melde(new Getrennt(wer, p is null ? 0 : partner)); if (p is not null) Melde(new Getrennt(partner, wer)); }
        Unterhalt(wer, l); if (p is not null) Unterhalt(partner, p);
        SchreibePaar(wer, partner, "getrennt");
    }
    private static readonly int[] Keins = Array.Empty<int>();
    /// <summary>Ist schon ein Kind unterwegs, kommt es trotzdem.</summary>
    private void NurNochSchwanger(Leben l, int seit, int vater) { l.WirdKind.RemoveAll(t => t > DateOnly.FromDayNumber(seit).AddMonths(D.Geburt.Monate).DayNumber); l.KindVon = l.WirdKind.Count > 0 ? l.KindVon != 0 ? l.KindVon : vater : 0; }
    private void Ende(int wer, Leben l, int[] kinderFort, int partner, bool tot = false)
    {
        int ex = l.Partner; IReadOnlyList<int> nicht = Keins; if (ex != 0) { nicht = KommtNichtMehrMit(wer, ex); if (!tot && FindePaar(wer, ex) is { Familie: true } p && !K.Leute.Eltern(wer).Contains(ex) && !K.Leute.Eltern(ex).Contains(wer)) p.Familie = false; }
        Melde(new PartnerWeg(wer, ex, tot, nicht));
        (l.Stand, l.Partner, l.WohntMit, l.Beruf, l.Seit, l.Heirat) = (Familienstand.Getrennt, 0, false, "", Tag, 0);
        l.Fort.UnionWith(kinderFort.Where(Klein));
        (l.WirdHeiraten, l.WirdGetrennt, l.WirdZusammen) = (0, 0, 0); NurNochSchwanger(l, Tag, partner);
        if (!IstSpieler(wer) && Wuerfel.Random() < D.NochEinmal) l.WirdNeu = Tag + (int)(D.NeuNach(Wuerfel, K.Heute.Year) * Jahr);
        MerkeLeben(wer, l);
    }
    /// <summary>Dasselbe für einen, der schon getrennt in die Welt kommt.</summary>
    private void TrenneName(int wer, Leben l, int am)
    {
        bool weg = !Wer(wer).Frau; (l.Stand, l.Partner, l.WohntMit, l.Beruf, l.Seit, l.WirdGetrennt, l.Heirat) = (Familienstand.Getrennt, 0, false, "", am, 0, 0); NurNochSchwanger(l, am, -1);
        if (weg) l.Fort.UnionWith(l.Kinder.Where(Klein));
        if (Wuerfel.Random() >= D.NochEinmal) return;
        l.WirdNeu = am + (int)(D.NeuNach(Wuerfel, DateOnly.FromDayNumber(am).Year) * Jahr);
        if (l.WirdNeu > Tag) return;
        Partnername(wer, l, l.WirdNeu); (l.Stand, l.Seit, l.WirdNeu) = (Familienstand.Zusammen, l.WirdNeu, 0);
    }

    /// <summary>So viele Kinder sind noch keine achtzehn, für jedes davon zahlt, wer sie nicht bei sich hat. An jedem 18. Geburtstag wird es weniger.</summary>
    private void Unterhalt(int wer, Leben l)
    {
        l.Fort.RemoveWhere(t => !Klein(t)); if (l.Fort.Count == 0) return;
        var klein = l.Fort.Select(t => DateOnly.FromDayNumber(t).AddYears(D.Geburt.KindBis)).Where(t => t > K.Heute).ToArray();
        K.Geld.SetzeUnterhalt(wer, klein.Length, klein.Max());
        if (klein.Length > 1) Merke(klein.Min(), "beziehungen/unterhalt", wer);
    }

    private bool Klein(int geboren) => geboren > K.Heute.AddYears(-D.Geburt.KindBis).DayNumber;
    /// <summary>Kinder unter achtzehn, die bei ihm leben.</summary>
    private int KinderDaheim(Leben l) { int n = 0, ab = K.Heute.AddYears(-D.Geburt.KindBis).DayNumber; foreach (int t in l.Kinder) if (t > ab && !l.Fort.Contains(t)) n++; return n; }
    /// <summary>So alt ist das jüngste, das bei ihm lebt.</summary>
    private int Juengstes(Leben l) { int j = 0; foreach (int t in l.Kinder) if (t > j && !l.Fort.Contains(t)) j = t; return j == 0 ? 99 : (int)((Tag - j) / Jahr); }

    /// <summary>Ist einer von beiden gestorben, ist der andere wieder allein. Den Schmerz rechnet Thema 2 (P54).</summary>
    private void PartnerGestorben(int wer)
    {
        if (_leben.Finde(wer) is not { Partner: > 0 and var x } || _leben.Finde(x) is not { } l || l.Partner != wer) return;
        Ende(x, l, Keins, -1, true); l.Stand = Familienstand.Allein;
        if (IstSpieler(x)) SpielerIstWitwer(wer);
    }

    /// <summary>Kinder, die es schon gibt, wenn jemand in die Welt kommt. Mit 18 klettern sie vielleicht selbst (P197).</summary>
    private void MeldeKinder(int wer)
    {
        if (_leben.Finde(wer) is not { Kinder.Count: > 0 } l) return;
        // Klettern beide, zählt das Kind nur einmal, bei der Mutter
        if (l.Partner != 0 && !Wer(wer).Frau && Lebt(l.Partner)) return;
        for (int i = 0; i < l.Kinder.Count; i++) K.Leute.MerkeKind(wer, i + 1, DateOnly.FromDayNumber(l.Kinder[i]), l.Partner != 0 && _leben.Finde(l.Partner)?.Kinder.Contains(l.Kinder[i]) == true ? l.Partner : 0);
    }

    // ---- Kletterpaare, einmal im Jahr und nach jeder gemeinsamen Tour (P196, P265) --------------------------------------------------------------------------------------

    private void PruefeKletterpaar(int wer)
    {
        if (_leben.Finde(wer) is not { Partner: > 0 } l || l.Allein || IstSpieler(wer) || IstSpieler(l.Partner) || wer > l.Partner && Lebt(l.Partner) || !Lebt(l.Partner)) return;
        foreach (var (a, b) in new[] { (wer, l.Partner), (l.Partner, wer) })
        {
            double punkt = D.Punkt(Zuege(a), l.Heirat > 0 ? DateOnly.FromDayNumber(l.Heirat).Year : null, KinderDaheim(l) > 0);
            if (Wuerfel.Random() >= D.Geht(punkt - Sympathie(a, b), true)) continue;
            Trenne(a, _leben[a]); return;
        }
    }

    // ---- Der Leiter bringt seinen Partner mit (P256) ---------------------------------------------------------------------------------------------------------------------

    private readonly Dictionary<int, int> _begleiter = new();
    /// <summary>Sie sind nicht mehr zusammen, oder der Partner ist tot. Er kommt auf keine Fahrt mehr mit, die noch nicht begonnen hat, und was der Spieler dafür bezahlt hat, kommt zurück (REDWM 31).</summary>
    private IReadOnlyList<int> KommtNichtMehrMit(int wer, int ex)
    {
        var weg = new List<int>();
        foreach (int nr in _begleiter.Where(x => x.Value == ex || x.Value == wer).Select(x => x.Key).Order().ToArray())
        {
            if (K.Fahrten.Finde(nr) is { Stand: not Fahrtstand.Geplant }) continue; _begleiter.Remove(nr); weg.Add(nr); if (IstSpieler(wer) && K.SpielerLebt && Z.Bezahlt.Remove(nr, out int geld)) K.Geld.Bekomme(wer, geld, Einnahme.Zurueck);
        }
        return weg;
    }

    /// <summary>
    /// Bei 2 % der Expeditionen kommt der Partner des Leiters mit ins Basislager. Dann wird aus dem Namen ein richtiger Mensch, der danach in der Welt bleibt. Ein Kind unter 6 Jahren hält ihn zuhause.
    /// ANNAHME: Er steht nicht auf der Liste der Fahrt, denn dort klettern alle. Einen Posten im Basislager gibt es erst mit Thema 5.
    /// </summary>
    private void BringtPartnerMit(Fahrt f)
    {
        if (IstSpieler(f.Leiter) || _leben.Finde(f.Leiter) is not { } l || l.Allein || l.Partner != 0 || Juengstes(l) < 6 || Wuerfel.Random() >= D.BegleitetLeiter) return;
        int wer = Erfinde(f.Leiter, l.PartnerFrau, l.Beruf);
        l.Partner = wer; var p = _leben[wer];
        (p.Stand, p.Partner, p.PartnerFrau, p.WohntMit, p.Seit, p.Heirat) = (l.Stand, f.Leiter, Wer(f.Leiter).Frau, l.WohntMit, l.Seit, l.Heirat); p.Kinder.AddRange(GemeinsamMoeglich(l.Kinder, wer, f.Leiter)); p.Fort.UnionWith(p.Kinder.Where(l.Fort.Contains));
        // ANNAHME: Der Partner eines NPCs mag ihn mit 80 (P196)
        LerntKennen(wer, f.Leiter, Kennenlernort.UeberFreunde); Setze(wer, f.Leiter, 80, 80); Setze(f.Leiter, wer, 80, 80);
        // Der alte Lebenslauf gilt für beide weiter, die Trennung hängt jetzt an ihnen selbst
        l.WirdGetrennt = 0; MerkeLeben(f.Leiter, l);
        _begleiter[f.Nr] = wer;
    }

    /// <summary>
    /// Erfindet jemanden von außerhalb der Szene, der zu ihm passt: Alter, Beruf, Charakter und kaum Erfahrung am Berg (P198).
    /// </summary>
    private int Erfinde(int fuer, bool frau, string beruf = "")
    {
        var er = Wer(fuer); var kern = K.Kern; var a = kern.Anlage; int alter = Math.Max(18, er.Alter(K.Heute) + (int)Wuerfel.RandInt(-D.Altersabstand, D.Altersabstand));
        var n = new NeuerKletterer(a, kern.Kartei, K.Heute.Year) { Frau = frau, Alter = alter };
        string land = K.Leute.Wohnland(fuer) is { Length: > 0 } w && a.Namen.GibtOrt(w, er.Heimat) ? w : er.Land, ort = a.Namen.GibtOrt(land, er.Heimat) ? er.Heimat : a.Namen.Orte(land).First();
        n.SetzeHeimat(land, ort); string vor = "", nach = "";
        for (int v = 0; vor.Length == 0; v++) if (n.WuerfleName(Wuerfel)) (vor, nach) = (n.Vorname.Trim(), n.Nachname.Trim()); else if (v > 40) throw new NamenAusgegangen(n.Namensliste); else if (v > 20) n.SetzeHeimat(land, a.Namen.Orte(land).First());
        n.WuerfleAussehen(Wuerfel);
        bool sportlich = Wuerfel.Random() < D.Sportlich; string region = Startregeln.TalentRegion(land, n.Namensliste); var feld = a.Eigenschaften.WuerfleSchwerpunkt(Wuerfel, region);
        var werte = Enumerable.Repeat((byte)1, Begriffe.AnzahlFaehigkeiten).ToArray();
        if (sportlich) foreach (var f in new[] { Faehigkeit.Ausdauer, Faehigkeit.Kraft }) werte[(int)f] = (byte)Wuerfel.RandInt(2, 3);
        var talent = Wuerfel.Random() < .5 ? Talentstufe.Normal : sportlich ? Talentstufe.Gut : Talentstufe.Niedrig;
        var eig = D.Charakter(Wuerfel, region, feld, sportlich);
        var geboren = K.Heute.AddYears(-alter).AddDays(-(int)Wuerfel.RandRange(365));
        var k = new Leute.Wuerfler(a, kern.Kartei, Leuteregeln).Lege(n, K.Heute.Year, vor, nach, geboren, talent, feld, werte, eig);
        k.Heimat = er.Heimat;
        if (beruf.Length == 0) beruf = D.Beruf(Wuerfel, frau, K.Heute.Year);
        K.Bestand.Nimm(k, Personenart.Angehoeriger);
        var l = _leben[k.Nummer]; l.WirdKind.Clear(); (l.Stand, l.Partner, l.Beruf, l.WohntMit, l.WirdZusammen, l.WirdHeiraten, l.WirdGetrennt, l.WirdNeu, l.KindVon, l.Heirat, l.Seit) = (Familienstand.Allein, 0, "", false, 0, 0, 0, 0, 0, 0, 0); l.Kinder.Clear(); l.Fort.Clear(); MerkeLeben(k.Nummer, l);
        K.Geld.BeginneMit(k.Nummer, beruf, 0);
        return k.Nummer;
    }

    /// <summary>Nach der Expedition kennt ihn das ganze Team. Aus Abenteuerlustigen, die sportlich sind, wird manchmal ein richtiger Kletterer. ANNAHME</summary>
    private void BegleiterZurueck(Fahrt f, int[] da)
    {
        if (!_begleiter.Remove(f.Nr, out int wer) || !Lebt(wer)) return;
        foreach (int w in da) LerntKennen(wer, w, Kennenlernort.Tour);
        if (K.Bestand[wer].Art == Personenart.Angehoeriger && Wer(wer)[Faehigkeit.Ausdauer] >= 2 && (Zuege(wer) & D.Kletterfreudig) != 0) K.Bestand.Wechsle(wer, Personenart.Kletterer);
    }

    // ---- Fragen der anderen ------------------------------------------------------------------------------------------------------------------------------------------------

    public Familienstand Stand(int wer) => _leben.Finde(wer)?.Stand ?? Familienstand.Allein;
    public bool HatPartner(int wer) => _leben.Finde(wer) is { HatPartner: true };
    public int PartnerNummer(int wer) => _leben.Finde(wer) is { Allein: false } l ? l.Partner : 0;
    public int Kinder(int wer) => _leben.Finde(wer) is { } l ? KinderDaheim(l) : 0;
    public IReadOnlyList<DateOnly> KinderVon(int wer) => _leben.Finde(wer) is { } l ? l.Kinder.Select(DateOnly.FromDayNumber).ToArray() : Array.Empty<DateOnly>();
    /// <summary>Lebt er mit genau diesem zusammen oder ist fest mit ihm zusammen?</summary>
    private bool Liiert(int a, int b) => a != 0 && b != 0 && _leben.Finde(a) is { Allein: false } l && l.Partner == b;

    /// <summary>
    /// Was der Partner verdient (P272). Ohne Kinder den vollen Lohn, im ersten Jahr mit Kind nichts, danach halb oder gar nicht, bis das jüngste 14 ist.
    /// </summary>
    public Partnerarbeit? Partnerarbeit(int wer)
    {
        if (_leben.Finde(wer) is not { HatPartner: true } l) return null;
        if (IstSpieler(wer)) return SpielerPartnerarbeit(l);
        if (l.Partner != 0 && K.Bestand[l.Partner].Art != Personenart.Angehoeriger) return new("", 0);       // er verdient selbst, und sein Konto führt Thema 6
        string beruf = l.Partner != 0 ? K.Geld.Beruf(l.Partner) : l.Beruf;
        // ANNAHME: Ist die Kletterin selbst die Mutter, verdient ihr Mann weiter voll
        if (Wer(wer).Frau || Kinder(wer) == 0) return new(beruf, 1);
        int j = Juengstes(l);
        return new(beruf, j < 1 ? 0 : !l.ArbeitetWieder ? 0 : j >= D.Mutterlohn.VollAb ? 1 : D.Mutterlohn.Halb);
    }

    public bool DarfUeben(int wer, bool leicht) => Babypause(wer) is not { } ende || leicht && K.Heute >= ende.AddMonths(D.Geburt.Leicht - D.Geburt.PauseBis);
    /// <summary>Sobald sie es weiß, also ab dem zweiten Monat, bis ein Jahr nach der Geburt (P201). Bei anderen steht der Tag der Geburt schon im Lebenslauf.</summary>
    public DateOnly? Babypause(int wer)
    {
        if (_leben.Finde(wer) is not { } l || !Wer(wer).Frau) return null;
        if (l.Pause > Tag) return DateOnly.FromDayNumber(l.Pause);
        foreach (int t in l.WirdKind) if (t > Tag && t - Tag <= (D.Geburt.Monate - D.Geburt.PauseAb + 1) * 30.44) return DateOnly.FromDayNumber(t).AddMonths(D.Geburt.PauseBis);
        return null;
    }
}
