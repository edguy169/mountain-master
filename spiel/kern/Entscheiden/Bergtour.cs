using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Gefahren;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Entscheiden;

/// <summary>
/// Eine Tour von unten nach oben und wieder hinunter, Schritt für Schritt (S4.1). Jeder in der Gruppe schätzt nach denselben Regeln, sie einigen sich, teilen sich oder kehren um (P170).
/// Alles, was passiert, steht danach im <see cref="Tourverlauf"/> und in <see cref="Ereignisse"/>. Kommt jemand nicht mehr weiter, geht es mit <see cref="Rettung"/> in kern/Notfall weiter (S4.4).
/// </summary>
public sealed partial class Bergtour
{
    public Vorausschau V { get; }
    public Entscheidung E { get; }
    public Gemuetsregeln Gemuet { get; }
    public Leiterregeln Leiten { get; }
    public Tourverlauf Verlauf { get; }
    public List<Berggruppe> Gruppen { get; } = new();
    /// <summary>Was passiert ist, der Reihe nach. Die Anzeige holt es ab und leert die Liste.</summary>
    public List<Bergereignis> Ereignisse { get; } = new();
    /// <summary>Meldungen der Körper, ebenso zum Abholen.</summary>
    public List<Koerpermeldung> Meldungen { get; } = new();
    public Spielweise Spielweise { get; set; } = Spielweise.Ueberspringen;
    /// <summary>Darauf wartet die Tour gerade. Mit <see cref="Antworte"/> geht es weiter.</summary>
    public Spielerfrage? Frage { get; private set; }
    /// <summary>Sucht einen Umweg um das Stück vor ihnen (S4.3), null wenn es keinen gibt. Gefragt wird erst, wenn sich jemand mit keiner anderen Möglichkeit wohlfühlt. Gibt die ganze Linie samt dem Teil, der schon hinter ihnen liegt, und die Stelle, vor der sie darauf stehen.</summary>
    public Func<Berggruppe, (Weg Weg, int Stelle)?>? Umweg { get; set; }
    /// <summary>Hört eine Route an diesem Feld mitten in der Wand auf (P340)? Ohne Angabe nie.</summary>
    public Func<int, bool>? InDerWand { get; set; }
    /// <summary>Trägt die geplante Linie ein, wenn sie auf keiner Karte steht, und gibt ihre Kennung.</summary>
    public Func<Weg, string?>? Eintragen { get; set; }
    /// <summary>Ausrüstung im Einsatz und in der Nacht nutzt sich ab (P139). Den Würfel dafür hat der Kern.</summary>
    public Action<Geher, IReadOnlyList<Geher>, Stueck>? Nutzt { get; set; }
    public Action<Geher, Unterkunft, DateOnly>? NutztNachts { get; set; }
    /// <summary>Wird nach jeder Entscheidung des Spielers und nach jedem Tag gerufen, damit gespeichert werden kann (P325).</summary>
    public Action? Speichert { get; set; }
    /// <summary>Ein schwerer Tag, an dem Leute zusammenwachsen oder sich zerstreiten (P94). Das gilt auf jeder Tour.</summary>
    public Action<Berggruppe, Tourlage>? SchwererTag { get; set; }
    /// <summary>Ein Tag geht zu Ende, und diese Gruppe war zusammen unterwegs (P130).</summary>
    public Action<Berggruppe>? TagZusammen { get; set; }
    /// <summary>Was zwischen den Leuten auf dieser Tour schon war.</summary>
    public Zusammenhalt Zusammenhalt { get; } = new();
    /// <summary>Wessen Rolle zu dieser Lage passt (P171), dessen Wort zählt mehr (P170). null, wenn es keine Rollen gibt.</summary>
    public Func<Berggruppe, Lagenart, int?>? Rolle { get; set; }
    /// <summary>Ein Rivale ist am selben Berg, oder jemand schaut zu (P170).</summary>
    public bool Rivale { get; set; }
    public bool Zuschauer { get; set; }
    /// <summary>Bringt die Tour einen Rekord? Dann nehmen Wetteifernde mehr in Kauf (P170). Steht beim Losgehen fest.</summary>
    public bool BringtRekord { get; set; }
    /// <summary>Fragt die anderen am Berg: Ist gerade ein Rivale da, und sieht oder hört jemand von außerhalb dieser Gruppe zu?</summary>
    public Func<Bergtour, Berggruppe, bool>? RivaleAmBerg { get; set; }
    public Func<Bergtour, Berggruppe, bool>? SchautZu { get; set; }
    public Func<Bergtour, Berggruppe, bool>? Rekord { get; set; }
    /// <summary>Sind die beiden feste Seilpartner (P130)?</summary>
    public Func<int, int, bool>? Seilpartner { get; set; }
    /// <summary>Alle sind unten, einmal am Ende der Tour.</summary>
    public Action<Bergtour>? ZuEnde { get; set; }
    private bool RivaleDa(Berggruppe g) => Rivale || RivaleAmBerg?.Invoke(this, g) == true;
    /// <summary>Länger dauert keine Tour. Danach stimmt etwas nicht, und sie gilt als festgesetzt.</summary>
    public const int HoechstensTage = 60;

    private readonly Unterwegs _u; private readonly Koerperregeln _k; private readonly Gelaende _g; private readonly WeltAmBerg _welt; private readonly Zufall _w; private readonly Spaltenbergung _bergung;

    public Bergtour(Vorausschau v, Entscheidung e, Gemuetsregeln gemuet, Leiterregeln leiten, Tourverlauf verlauf, Zufall wurf)
    {
        V = v; E = e; Gemuet = gemuet; Leiten = leiten; Verlauf = verlauf; _w = wurf; _u = v.U; _k = v.K; _g = v.U.Rechnung.G; _welt = v.U.Welt; _bergung = new Spaltenbergung(_u.Gefahren.R, _u.Regeln);
    }

    /// <summary>
    /// Wie er ohne Seil klettern darf. „Nie frei allein“ (F25) gilt für alle, nur wer selbst spielt und diesen Stil für sich wählt, darf es trotzdem.
    /// </summary>
    internal static void StelleSeilwahl(Mitglied l, bool frei, Expeditionsart geplant)
    {
        bool ohne = geplant == Expeditionsart.AlleinOhneSeil, nie = l.Wesen.Hat(Wesen.NieFreiAllein) && !(ohne && l.Spieler);
        (l.Geher.NurFrei, l.Geher.NurOhneSeil, l.Geher.NieFreiAllein) = (frei, ohne && !nie, nie);
    }

    public bool Fertig => Gruppen.All(g => g.Stand is not (Gruppenstand.Unterwegs or Gruppenstand.BeiAnderen));

    /// <summary>Eine Gruppe geht los. Vorher wird die ganze Strecke einmal durchgerechnet, danach nur noch nachgesehen.</summary>
    public void Beginne(Berggruppe g)
    {
        if (!g.NurHin && !g.NurHinunter)
        {
            // Was geplant war, steht ab jetzt fest. Umplanen am Berg ändert daran nichts, sonst wäre jede Umkehr eine neue Route (P340)
            Verlauf.Ziellinie ??= g.Auf.Route?.Id ?? (Eintragen is null ? g.Auf.Stellen[0].Linie : Eintragen(g.Auf));
            if (InDerWand?.Invoke(g.Auf.Stellen[^1].FeldBis) == true) g.Ab = g.Auf.Abgeseilt();
        }
        // ANNAHME: Wer allein geht und waghalsig oder furchtlos ist, sagt keinem etwas. Alle anderen tun es, und auf einer Expedition weiß es immer jemand (RETTUNG Punkt 1)
        g.Bescheid ??= Verlauf.Expedition || g.Auftrag || g.Leute.Count != 1 || g.Leute[0].Spieler || !g.Leute[0].Wesen.Hat(Wesen.Waghalsig) && !g.Leute[0].Wesen.Hat(Wesen.Furchtlos);
        g.Nr = Gruppen.Count; g.Weg = g.Auf; g.GesehenUm = g.Beginn; g.Jetzt = g.Beginn; if (g.NurHinunter) { g.Weg = g.Ab; g.Abwaerts = true; } g.TagFertig = DateOnly.FromDateTime(g.Beginn).AddDays(-1); Gruppen.Add(g);          // der Tag vor der Tour zählt nicht, auch wenn sie nachts losgehen
        // Auf einer Expedition kommt die Medizin aus dem Lager, sonst hat jeder eine Einheit dabei. Wer mitten in der Tour zum Helfen geht, hat nur, was noch da ist (FIX-14, Punkt 86)
        if (!Verlauf.Expedition && g.Medizin == 0 && g.Hilfsgang is null) g.Medizin = g.Leute.Count; if (!BringtRekord && Rekord is not null && g.Leute.Any(l => l.Wesen.Hat(Wesen.Wetteifernd))) BringtRekord = Rekord(this, g);
        double hoch = 0; foreach (var s in g.Auf.Stellen) hoch = Math.Max(hoch, _g.Z[s.FeldBis]);
        var gut = V.GuteZeit(g.Beginn, hoch); foreach (var l in g.Leute) StelleSeilwahl(l, g.Frei, Verlauf.Geplant); Plane(g, gut); g.LetztesWetter = Vorausschau.Grob(V.Lage(g.Feld, g.Jetzt)); g.LetzterKoerper = Koerperstand(g); if (!g.Leute.Any(l => l.Spieler)) { PlaneNaechte(g); g.NaechteGeplant = true; } if (g.PacktNochZelt is { } kg && BrauchtZelt(g)) MitZelt(g, kg, gut); PlaneTempo(g); SetzeUmkehrzeit(g);
        foreach (var l in g.Leute) if (Verlauf.Teilnehmer.All(t => t.Kletterer != l.Nummer)) Verlauf.Teilnehmer.Add(new Tourteilnehmer(l.Nummer, ReferenceEquals(l, g.Fuehrer) && g.Auftrag ? Tourrolle.Leiter : !Verlauf.Expedition && l.Wer.Hochtraeger is not null ? Tourrolle.Hochtraeger : Tourrolle.Teilnehmer));
        foreach (var l in g.Leute) if (l.HatLuft && (l.Flaschenplan == Flaschenplan.AmGipfeltag && g.Gipfeltag || l.Flaschenplan == Flaschenplan.AbHoehe && _g.Z[g.Feld] >= l.FlascheAbM)) Flasche(g, l);
        if (Erzaehlt(g) && !g.NurHinunter) g.Gedacht = Gedacht?.Invoke(g);
        if (!g.NurHinunter && g.Leute.Any(l => l.Spieler) && Umkehrwunsch?.Invoke() is not null) SetzeUmkehrzeit(g);
        SchautErst?.Invoke(this, g); if (g.Lebende.Any()) Melde(g, "berg.aufbruch", null, new object[] { OrtAn(g.Feld), Uhr(g) });
    }

    private void Plane(Berggruppe g, DateTime gut)
    {
        g.PlanAuf ??= PlanHinauf(g, g.Auf, gut); g.PlanAb ??= PlanHinunter(g, g.Ab, gut); if (Fern is not null) PlaneSpaeter(g, gut); else g.PlanZurueck ??= PlanHinunter(g, g.Umgekehrt ? g.Weg : g.Auf.Zurueck(g.Stelle, _u.Fixseile.Liegt), gut);
        g.Gut = gut;
    }
    /// <summary>Gerechnet wird nur mit denen, die leben (FIX-14, Punkt 87).</summary>
    private static IReadOnlyList<Mitglied> Reihe(Berggruppe g) { var l = g.Lebende.Any() ? g.Lebende.ToList() : g.Leute; return l.Count <= 3 ? l : Langsamste(l); }
    private static IReadOnlyList<Mitglied> Langsamste(IReadOnlyList<Mitglied> wer) => wer.OrderBy(l => l.Koerper.MitAlter(Faehigkeit.Ausdauer)).ToList();
    private Streckenplan PlanHinauf(Berggruppe g, Weg weg, DateTime gut) => Zusammen(Reihe(g), w => V.Strecke(w, weg, gut, false, g.Nachziehen, g.Neuland));
    private Streckenplan PlanHinunter(Berggruppe g, Weg weg, DateTime gut) => Zusammen(Reihe(g), w => V.Strecke(w, weg, gut, true));

    /// <summary>In großen Gruppen klettern mehrere Seile nebeneinander. Geplant wird mit Seilen zu zweit, und es zählt das langsamste.</summary>
    private static Streckenplan Zusammen(IReadOnlyList<Mitglied> leute, Func<IReadOnlyList<Mitglied>, Streckenplan> plan)
    {
        if (leute.Count <= 3) return plan(leute);
        var p = new List<Streckenplan>();
        for (int i = 0; i < leute.Count;) { int n = leute.Count - i == 3 ? 3 : 2; p.Add(plan(leute.Skip(i).Take(n).ToArray())); i += n; }
        int m = p[0].StundenAb.Length; var h = new double[m]; var e = new double[m][];
        for (int i = 0; i < m; i++) { h[i] = p.Max(x => x.StundenAb[i]); e[i] = p.SelectMany(x => x.EnergieAb[i]).ToArray(); }
        return new Streckenplan { Weg = p[0].Weg, Wer = p.SelectMany(x => x.Wer).ToArray(), StundenAb = h, EnergieAb = e };
    }

    // ---- Ablauf ----------------------------------------------------------------------------------------------------------------------------------

    /// <summary>Rechnet bis zum Ende oder bis der Spieler gefragt ist.</summary>
    public void Laufe(int hoechstens = 100000) { while (hoechstens-- > 0 && Schritt()) { } }

    /// <summary>Ist niemand mehr unterwegs, steht das Ende im Verlauf. Das kann auch eine Antwort des Spielers auslösen, nicht nur ein Schritt (FIX-13).</summary>
    private void Abschluss()
    {
        if (Rettung is not null) RaeumeEinsaetzeAuf(); if (Fertig) GibtLastZurueck(Gruppen.SelectMany(x => x.Leute).ToArray(), true); if (Fertig && Rettung is not null) KlaereTote();
        if (Fertig && Verlauf.Ende is null) { var t = Gruppen.Max(x => x.Jetzt); Verlauf.Ende = (DateOnly.FromDateTime(t), t.TimeOfDay.TotalHours); MerkeAusgang(); ZuEnde?.Invoke(this); }
    }

    /// <summary>Ein Schritt der Gruppe, deren Uhr am weitesten zurück ist. Falsch, wenn die Tour zu Ende ist oder auf den Spieler wartet.</summary>
    public bool Schritt()
    {
        if (Frage is not null || Notfrage is not null) return false; if (Rettung is not null) RaeumeEinsaetzeAuf();
        Berggruppe? g = null; foreach (var x in Gruppen) if (x.Stand == Gruppenstand.Unterwegs && (g is null || x.Jetzt < g.Jetzt)) g = x;
        if (g is null) return false;
        var tag = g.Jetzt.Date; _u.GrabenOffen = Rettung is not null && Fern is null && Regie is null; try { Mach(g); if (g.Unglueck is not null && Notfrage is null && Frage is null) Loese(g); } finally { _u.GrabenOffen = false; } Regie?.Danach(g);
        Abschluss();
        if (Speichert is not null && Frage is null && Notfrage is null && (Fertig || g.Jetzt.Date > tag && Gruppen.All(x => x.Stand != Gruppenstand.Unterwegs || x.Jetzt.Date > tag))) Speichert();
        return Frage is null && Notfrage is null && !Fertig;
    }

    /// <summary>Nach dem Laden: War eine Frage offen, steht sie gleich wieder da, bevor sich sonst etwas ändern kann.
    /// Auch wenn der Spieler bei offener Frage auf „nur wenn es gefährlich wird" umgestellt hat, die Frage steht noch.</summary>
    internal void StelleFrageWieder() { foreach (var g in Gruppen) if (g.Stand == Gruppenstand.Unterwegs && (g.FrageOffen || g.NotfrageOffen || g.Klein is not null)) { Mach(g); return; } }

    /// <summary>Wer nicht oben war, kommt von einer gescheiterten Tour (P297). Eine Erkundung ist keine, und bei einer Expedition zählt nicht die einzelne Etappe.</summary>
    private void MerkeAusgang() { if (Verlauf.Expedition) return; foreach (var g in Gruppen) if (!g.SchautOben && !g.NurHin && !g.NurHinunter) foreach (var l in g.Lebende) l.Koerper.NachScheitern = !g.WarOben; }

    private void Mach(Berggruppe g)
    {
        var leute = g.Lebende.ToList();
        if (leute.Count == 0) { g.Stand = Gruppenstand.AlleTot; return; }
        if (g.Klein is not null) { StelleKleinfrage(g); return; }
        if (g.Hilfsgang is { Schritt: <= Einsatzschritt.Ausruestung }) { g.NotfrageOffen = false; if (PlaneEinsatz(g)) return; }
        if (g.Hilfsgang is { Sucht: true }) SuchtUnterwegs(g);
        if (g.Unglueck is not null) { g.NotfrageOffen = false; Loese(g); return; }
        if (g.FrageOffen) { g.FrageOffen = g.NeuEntscheiden = false; _wieder = true; Entscheide(g, leute, g.Anlass); _wieder = false; return; }
        if ((g.Jetzt - g.LosAb).TotalDays > HoechstensTage) { g.Stand = Gruppenstand.SitztFest; return; }
        // Einer ist kaum noch ansprechbar: Er wäre fast gestorben, und das trifft die anderen (P54)
        foreach (var l in leute) if (!l.FastTot && l.Koerper.KaumAnsprechbar) { l.FastTot = true; foreach (var o in leute) if (!ReferenceEquals(o, l)) Erlebe(g, o, Erlebnis.FastGestorben, 0, l); }
        if (Rettung is not null && NotfallSchritt(g, leute)) return;
        if (g.Stelle >= g.Weg.Stellen.Count) { Angekommen(g, leute); return; }
        VergleicheMitGedacht(g); foreach (var l in leute) Gemuet.Wirkt(l.Koerper, l.Gemuet, g.Jetzt);
        // Wer gar keine Kraft mehr hat, sinkt zusammen, und alle bleiben bei ihm
        if (leute.Any(l => l.Koerper.Energie <= 1)) { if (++g.Zusammengebrochen > 6) { Hilfe(g, leute.First(l => l.Koerper.Energie <= 1)); return; }
            // Der Spieler wird vor jeder dieser langen Pausen gefragt, statt dass ein Klick zwei Tage kostet
            if (FragtSpieler(leute) && !g.KollapsGefragt) { g.Zusammengebrochen--; g.KollapsGefragt = true; g.NeuEntscheiden = false; Entscheide(g, leute, Lagenart.Koerper); return; } g.KollapsGefragt = false; Ruhe(g, 8, true); return; }
        g.KollapsGefragt = false;
        if (leute.FirstOrDefault(l => l.Hilflos) is { } liegt) { Hilfe(g, liegt); return; }
        if (leute.All(l => l.Koerper.Gehen.Kann != Kann.Selbst)) { Hilfe(g, leute[0]); return; }
        if (Rennt(g, leute)) return;
        // Schreck und Schock: Erst sammeln, dann geht es weiter
        if (!NochInGefahr(g)) HoleNach(g);
        if (leute.Any(l => l.Gemuet.MussStehen(g.Jetzt))) { Ruhe(g, Math.Clamp((leute.Max(l => l.Gemuet.SteigtNichtBis ?? g.Jetzt) - g.Jetzt).TotalHours, .1, 2), false); return; }
        // In Panik kommt niemand allein weiter, auch nicht hinunter (P129). Führt ihn keiner, der ruhig ist, hält er sich fest, bis sie vorbei ist
        if (leute.Any(l => l.Gemuet.InPanik(g.Jetzt) != Stufe.Keine) && leute.All(l => l.Gemuet.InPanik(g.Jetzt) != Stufe.Keine || !l.Koerper.EntscheidetMit)) { Ruhe(g, Math.Clamp((leute.Max(l => l.Gemuet.PanikBis ?? g.Jetzt) - g.Jetzt).TotalHours, .1, 3), false); g.NeuEntscheiden = true; g.Anlass = Lagenart.Koerper; return; }
        Kleinigkeiten(g, leute);
        bool neu = false; foreach (var l in leute) neu |= V.SiehtSichUm(l, g.Weg, g.Stelle, g.Stelle + 12, g.Jetzt);
        if (neu || g.KartenNeu) { if (Fern is { } fern) fern.NeuesWissen(g.Haken); else V.Vergiss(); g.KartenNeu = false; }
        if (g.Verirrt && !g.VerirrtGemerkt && _w.Random() < _welt.Regeln.Erkennt(leute.Max(l => l.Koerper.Koennen(Faehigkeit.Orientierung))))
        {
            g.VerirrtGemerkt = true; g.NeuEntscheiden = true; g.Anlass = Lagenart.Verirrt; Melde(g, g.Abwaerts && !g.Umgekehrt ? "berg.falsch_abgestiegen" : "berg.verirrt", new[] { leute.MaxBy(l => l.Koerper.Koennen(Faehigkeit.Orientierung))!.Nummer });
        }
        foreach (var l in leute) if (!l.Koerper.Flasche && l.HatLuft && _g.Z[g.Feld] >= l.FlascheAbM && (l.Flaschenplan == Flaschenplan.AbHoehe || l.Flaschenplan == Flaschenplan.AmGipfeltag && HeuteHinauf(g))) Flasche(g, l);
        if (Regie is null && Aus(g, leute) && SchicktKrankeHinunter(g, leute)) return; if (Regie is null && Aus(g, leute)) { if (!FragtSpieler(leute)) KehreUm(g, g.Leute.Any(l => !l.Lebt) ? "unfall" : leute.Any(l => l.Koerper.Leiden.Any(x => x.Art == Zustandsart.Lungenentzuendung)) ? "krank" : "vorrat"); else if (!g.AusGefragt) { g.AusGefragt = g.NeuEntscheiden = true; g.Anlass = Lagenart.Koerper; } }
        if (!g.NaechteGeplant && Regie is null && !FragtSpieler(leute)) { g.NaechteGeplant = true; if (!g.Abwaerts) { PlaneNaechte(g); if (g.Nachtplan.Count > 0) SetzeUmkehrzeit(g); } }
        if (SchlaeftHoch(g, leute) || SchlaeftImFels(g, leute)) return;
        if (Anlass(g, leute) is { } lage) { g.NeuEntscheiden = false; Entscheide(g, leute, lage); return; }
        Gehe(g, leute);
    }

    /// <summary>Hat sich etwas geändert, worüber sie reden müssen (P170, Alle Lagen am Berg)? null heißt, es geht weiter wie ausgemacht.</summary>
    private Lagenart? Anlass(Berggruppe g, List<Mitglied> leute)
    {
        var st = g.Weg.Stellen[g.Stelle]; var wetter = Vorausschau.Grob(V.Lage(st.FeldVon, g.Jetzt)); int koerper = Koerperstand(g); var auf = g.Abwaerts ? Lagenart.Abstieg : Lagenart.NeueStelle;
        bool anders = wetter != g.LetztesWetter, schlechter = koerper > g.LetzterKoerper; if (anders) MeldeWetter(g, wetter);
        g.LetztesWetter = wetter; g.LetzterKoerper = koerper;
        if (g.NeuEntscheiden) return g.Anlass;
        if (!g.Abwaerts && !g.UmkehrGefragt && g.Umkehrzeit is { } u && g.Jetzt >= u.AddHours(-FruehereUmkehr(g)) && !DarfDraussenBleiben(g, leute) && !ObenDrueberKuerzer(g)) { g.UmkehrGefragt = true; Melde(g, "berg.umkehrzeit", new[] { (g.Fuehrer ?? leute[0]).Nummer }, new object[] { u.TimeOfDay.TotalHours }); return Lagenart.Umkehrzeit; }
        if (schlechter) return Lagenart.Koerper;
        // Wird ihnen gerade klar, dass es so nicht mehr reicht, reden sie (EICHEN-L)
        bool knapp = leute.Any(l => ReichtNicht(g, l)); if (knapp && !g.ZuLangsam) { g.ZuLangsam = true; Melde(g, "berg.zu_langsam", new[] { (g.Fuehrer ?? leute[0]).Nummer }).Mit(("tage", Esstage(leute)), ("tage_weg", (int)Math.Ceiling(Rest(g) * Geschaetzt(g, g.Fuehrer ?? leute[0]) / 24))); return Lagenart.Koerper; }
        // Meldet ihr Bericht schlechtes Wetter, bevor sie wieder unten wären, reden sie auch (EICHEN-L)
        bool kommt = leute.Any(l => WetterKommt(g, l)); if (kommt && !g.WetterGewarnt) { g.WetterGewarnt = true; Melde(g, "berg.wetter_angesagt", new[] { (g.Fuehrer ?? leute[0]).Nummer }).Mit(("tage", SturmIn(g, leute)), ("bericht", Quelle(g) != Wetterquelle.NurHimmel), ("radio", Quelle(g) == Wetterquelle.Radio), ("tage_weg", (int)Math.Ceiling(Rest(g) * Geschaetzt(g, g.Fuehrer ?? leute[0]) / 24))); return Lagenart.Wetter; }
        if (!kommt) g.WetterGewarnt = false;
        if (anders) return Lagenart.Wetter;
        // Es wird dunkel, bevor sie über die nächste Stelle sind
        var (_, dunkel) = V.Hell(g.Jetzt);
        if (g.DunkelGefragt.Date != dunkel.Date && g.Jetzt < dunkel && V.Stelle(Erstes(g, leute), st, g.Technik, g.Jetzt, g.Abwaerts, null, g.Nachziehen, g.Neuland) is { } b && g.Jetzt.AddHours(b.Stunden) > dunkel) { g.DunkelGefragt = dunkel; return Lagenart.Wetter; }
        if (g.Stelle == g.GefragtAn) return null;
        // Es wird schwerer, und der Beste ist dort weniger als drei Punkte besser
        if (st.Klettern && (g.Stelle == 0 || st.Wert > g.Weg.Stellen[g.Stelle - 1].Wert))
        {
            var (tag, uhr) = Vorausschau.Zeit(g.Jetzt); double beste = leute.Max(l => _u.Rechnung.Summe(l.Geher, st, tag, uhr, g.Abwaerts).Summe);
            if (beste < 3) return auf;
        }
        return null;
    }

    /// <summary>Eine Zahl, die steigt, wenn es jemandem schlechter geht: müder (45, 25, 10), kranker, kälter oder neu verletzt.</summary>
    private static int Koerperstand(Berggruppe g)
    {
        int s = 0; foreach (var l in g.Leute) { if (!l.Lebt) { s += 20; continue; } var k = l.Koerper; s += k.Energie >= 45 ? 0 : k.Energie >= 25 ? 1 : k.Energie >= 10 ? 2 : 3; s += (int)k.Wie(Zustandsart.Unterkuehlung) + (int)k.Wie(Zustandsart.Hoehenkrankheit); foreach (var x in k.Leiden) if (x.Art != Zustandsart.Panik) s += (int)x.Stufe; else if (l.Gemuet.Panik != Stufe.Keine) s++; }
        return s;
    }

    private static IReadOnlyList<Mitglied> Erstes(Berggruppe g, List<Mitglied> leute) { foreach (var s in g.Seile) if (!s.Drueber && s.Leute.Any(l => l.Lebt)) return s.Leute.Where(l => l.Lebt).ToArray(); return leute.Count <= 3 ? leute : leute.Take(2).ToArray(); }

    private void Hilfe(Berggruppe g, Mitglied wer, Kern.Notfall.Notart art = Kern.Notfall.Notart.Liegt) { if (Rettung is not null) { BeginneNot(g, wer, art); return; } Melde(g, "berg.braucht_hilfe", new[] { wer.Nummer }); g.Hilflos = wer.Nummer; g.Stand = Gruppenstand.BrauchtHilfe; }

    /// <summary>Ist heute der Gipfeltag? Es geht hinauf, kein Lager ist mehr geplant, und bis oben ist es nicht weiter als ein langer Tag. Auf einer Expedition sagt es der Auftrag (FIX-13, Fund 40).</summary>
    private bool HeuteHinauf(Berggruppe g) => g.Gipfeltag || !Verlauf.Expedition && !g.Abwaerts && !g.NurHin && !g.Nachtplan.Any(n => n.Key > g.Stelle && n.Value > 0) && g.PlanAuf is { } p && p.StundenAb[Math.Min(g.Stelle, p.StundenAb.Length - 1)] <= E.R.Tempo.BergtagStunden;
    private void Flasche(Berggruppe g, Mitglied l) { l.Koerper.Flasche = true; Melde(g, "berg.flasche_an", new[] { l.Nummer }).Mit(("flaschen", l.Koerper.Sauerstoff.Teile.Count(t => t > 0))); Atemgeraet(g, l); }

    private void Angekommen(Berggruppe g, List<Mitglied> leute)
    {
        if (g.Hilfsgang is { Von: >= 0 }) { KommtAn(g); return; }
        int feld = g.Weg.Stellen[^1].FeldBis; var (tag, uhr) = Vorausschau.Zeit(g.Jetzt);
        if (g.NurHin && !g.Abwaerts || g.NurHinunter) { g.Stand = Gruppenstand.AmZiel; if (!g.Abwaerts) g.ObenUm = g.Jetzt; Melde(g, "berg.lager_erreicht", null, new object[] { OrtAn(feld), Uhr(g) }); foreach (var l in leute) Gemuet.InSicherheit(l.Koerper, l.Gemuet, g.Jetzt); return; }
        if (g.Abwaerts)
        {
            GehenZurueck(g, leute); leute = g.Lebende.ToList(); if (leute.Count == 0) { g.Stand = Gruppenstand.AlleTot; return; } if (Rueckweg(feld) is { } heim) feld = g.Daheim = heim.Stellen[^1].FeldBis;
            g.Stand = Gruppenstand.Unten; Melde(g, "berg.zurueck", null, new object[] { OrtAn(feld) }).Mit(Ende(g)); if (g.GlaubtenSeit is { } seit) KommtWieder(g, seit);
            foreach (var l in leute)
            {
                Gemuet.InSicherheit(l.Koerper, l.Gemuet, g.Jetzt); Gemuet.Erlebt(l.Koerper, l.Gemuet, l.Wesen, Erlebnis.SicherZurueck, g.Jetzt, _w, sicher: true);
                if (!g.WarOben) Gemuet.Erlebt(l.Koerper, l.Gemuet, l.Wesen, Erlebnis.ZielNichtGeschafft, g.Jetzt, _w, (int)l.Ziel, sicher: true);
                Gemuet.NachTour(l.Gemuet, l.Wesen, l.Ziel >= Zielgewicht.Gross);
            }
            return;
        }
        g.ObenUm = g.Jetzt; int ort = Gipfelstueck.Hier(_g, feld); if (ort < 0 && !g.SeiltAb && Verlauf.Zielgipfel is int zg && Gipfelstueck.Gleich(_g, feld, zg)) ort = zg;
        if (ort >= 0) Verlauf.Gipfel.Add(new Gipfelgang(ort, feld, tag, uhr, leute.Select(l => l.Nummer).ToArray(), g.Fuehrer?.Nummer));
        bool wand = g.SeiltAb; if (g.Werktag) Melde(g, "berg.arbeit_getan"); else Melde(g, wand ? "berg.route_zu_ende" : ort < 0 ? "berg.route_fertig" : "berg.gipfel", null, new object[] { ort >= 0 ? ort : OrtAn(feld), Uhr(g) });
        foreach (var l in leute) Gemuet.Erlebt(l.Koerper, l.Gemuet, l.Wesen, Erlebnis.ZielGeschafft, g.Jetzt, _w, (int)l.Ziel);
        // Bleiben kostet nur Zeit, sie gehen gleich hinunter (P170)
        g.Abwaerts = true; g.Weg = g.Ab; g.Stelle = 0; g.Seile.Clear(); g.Technik = Technik.Ueblich; g.NeuEntscheiden = true; g.Anlass = Lagenart.Gipfel; g.GefragtAn = -1;
        if (wand) Melde(g, "berg.abseilen"); else Melde(g, "berg.abstieg_beginnt", null, new object[] { OrtAn(feld), Uhr(g) });
        if (ort >= 0 && NaechsterGipfel(g.Ab, 0, ort) is >= 0 and var weiter) Melde(g, "berg.ueberschreitung", null, new object[] { weiter });
        if (g.SchautOben) Spaehe(g);
    }

    // ---- Umkehrzeit (P177) ------------------------------------------------------------------------------------------------------------------------

    /// <summary>
    /// Jeder bekommt eine, sobald er heute noch hinkommt, auch am Gipfeltag nach einem Biwak (EICHEN-H): die Dunkelheit minus Abstieg mit Reserve.
    /// </summary>
    /// <summary>Die Uhrzeit, zu der der Spieler umkehren will, null heißt: wie bisher (FIX-15, F16).</summary>
    public Func<int?>? Umkehrwunsch { get; init; }
    /// <summary>Er hat mitten in der Tour eine andere Umkehrzeit gewählt.</summary>
    public void NimmUmkehrwunsch()
    {
        foreach (var g in Gruppen.Where(g => !g.Abwaerts && g.Leute.Any(l => l.Spieler))) SetzeUmkehrzeit(g);
    }
    private void SetzeUmkehrzeit(Berggruppe g)
    {
        g.Umkehrzeit = null; g.UmkehrGefragt = false; if (g.Abwaerts || g.Nachtplan.Any(n => n.Key > g.Stelle && n.Value > 0)) return;          // vor einem geplanten Lager ist heute nicht Gipfeltag
        // Wer selbst eine Zeit ausgemacht hat, bei dem gilt sie
        if (g.Leute.Any(l => l.Spieler) && Umkehrwunsch?.Invoke() is { } h) { var wunsch = g.Jetzt.Date.AddHours(h); if (wunsch > g.Jetzt) g.Umkehrzeit = wunsch; return; }
        var (_, dunkel) = V.Hell(g.Jetzt); double roh = g.PlanAuf!.StundenAb[g.Stelle], hin = Vorsichtig(roh), ab = Vorsichtig(g.PlanAb!.Stunden); if (g.Jetzt.AddHours(roh) > dunkel) return;          // heute kommen sie noch nicht hin, sie schlafen vorher
        // Passt der ganze Abstieg nicht mehr in den Tag, schlafen sie danach, aber nicht höher als heute früh
        if (g.Jetzt.AddHours(hin + ab) > dunkel) ab = Math.Min(ab, hin);
        var p = Planer(g).Jetzt(g.Jetzt); var t = g.Jetzt.Date.AddHours(Leiten.Umkehrzeit(p, (dunkel - g.Jetzt.Date).TotalHours, ab)); if (t > g.Jetzt.AddHours(roh / 2)) g.Umkehrzeit = t;
    }
    /// <summary>
    /// Umgekehrt wird zur ausgemachten Zeit, um vor der Dunkelheit zurück zu sein (P177). Dauert der Weg zurück länger als oben drüber und den üblichen Abstieg hinunter, etwa kurz unter dem Ausstieg einer großen Wand, hilft das nicht, und die Zeit gilt nicht (EICHEN-G). ANNAHME
    /// </summary>
    private bool ObenDrueberKuerzer(Berggruppe g)
    {
        if (g.PlanZurueck is not { } z || g.PlanAuf is not { } auf || g.PlanAb is not { } ab) return false; int an = g.Auf.Stellen.Count - g.Stelle;
        return an >= 0 && an < z.StundenAb.Length && z.StundenAb[an] > auf.StundenAb[g.Stelle] + ab.Stunden;
    }
    // ANNAHME (EICHEN-H): Lange Tage schätzen sie vorsichtiger. Jede Stunde über acht rechnen sie mit Rasten, Suchen und Müdigkeit um drei Zehntel länger
    private const double LangerTag = 8, LangerTagMehr = .3;
    private static double Vorsichtig(double stunden) => stunden + Math.Max(0, stunden - LangerTag) * LangerTagMehr;
    private static Mitglied Planer(Berggruppe g) { if (g.Fuehrer is { Lebt: true } f) return f; Mitglied? b = null; foreach (var l in g.Lebende) if (b is null || l.Wer[Faehigkeit.Fuehrung] > b.Wer[Faehigkeit.Fuehrung]) b = l; return b ?? g.Leute[0]; }

    // ---- Melden ------------------------------------------------------------------------------------------------------------------------------------

    internal Bergereignis Melde(Berggruppe g, string kennung, IReadOnlyList<int>? wer = null, IReadOnlyList<object>? werte = null, IReadOnlyList<int>? dazu = null, int? feld = null)
    {
        var (tag, uhr) = Vorausschau.Zeit(g.Jetzt); var e = Bergereignis.Neu(kennung, tag, uhr, feld ?? g.Feld, wer, werte, dazu, g.Leute.Select(l => l.Nummer).ToArray()); Ereignisse.Add(e); return e;
    }
    private static object Uhr(Berggruppe g) => g.Jetzt.TimeOfDay.TotalHours;
    /// <summary>Nummer des Orts an diesem Feld, sonst -1 minus Feld, dann nennt die Anzeige die Höhe.</summary>
    private object OrtAn(int feld) { var o = _g.OrteAmFeld(feld); return o.Count > 0 ? o[0] : -1 - feld; }

    private void MeldeWetter(Berggruppe g, Bergwetter w)
    {
        var l = V.Lage(g.Feld, g.Jetzt); if (w is Bergwetter.Nebel or Bergwetter.WindNebel && g.LetztesWetter is Bergwetter.Nebel or Bergwetter.WindNebel) return;          // nur der Wind ist anders, der Nebel bleibt
        Melde(g, w switch { Bergwetter.Gewitter => "berg.gewitter", Bergwetter.Sturm => "berg.sturm", Bergwetter.Schnee or Bergwetter.WindSchnee => l.Grad > 1 ? "berg.regen" : "berg.schneefall", Bergwetter.Nebel or Bergwetter.WindNebel => "berg.nebel", Bergwetter.Wind => g.LetztesWetter == Bergwetter.Gut ? "berg.wind" : "berg.wetter_besser", _ => "berg.wetter_besser" });
    }
}
